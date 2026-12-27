// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using ktsu.Semantics.Strings;

/// <summary>
/// A credential store backed by Windows Credential Manager (advapi32). Each
/// <see cref="PersonaGUID"/> is stored as a generic credential whose target name is
/// <c>{ServicePrefix}:{persona}</c> and whose <c>CredentialBlob</c> is the UTF-8 JSON
/// representation of the <see cref="Credential"/>.
/// </summary>
[SupportedOSPlatform("windows")]
internal sealed class WindowsCredentialStore : ISearchableCredentialStore
{
	internal const string DefaultServicePrefix = "ktsu.CredentialCache";

	private readonly string _servicePrefix;

	public WindowsCredentialStore(string servicePrefix = DefaultServicePrefix)
	{
		ArgumentException.ThrowIfNullOrEmpty(servicePrefix);
		StoreKey.ThrowIfUnstorable(servicePrefix, nameof(servicePrefix));
		_servicePrefix = servicePrefix;
	}

	/// <inheritdoc/>
	public string Name => "Windows Credential Manager";

	/// <summary>
	/// Builds the target name for <paramref name="persona"/>, or returns <see langword="null"/> for a
	/// persona containing <c>:</c>, whose target would belong to another service. See
	/// <see cref="WindowsCredentialTarget"/>.
	/// </summary>
	private string? TargetFor(PersonaGUID persona) =>
		WindowsCredentialTarget.TryBuild(_servicePrefix, persona.WeakString, out string? target) ? target : null;

	/// <inheritdoc/>
	public bool TryLoad(PersonaGUID persona, out Credential? credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		credential = null;

		if (TargetFor(persona) is not string target)
		{
			return false;
		}

		if (!NativeMethods.CredRead(target, NativeMethods.CRED_TYPE_GENERIC, 0, out nint handle))
		{
			int err = Marshal.GetLastWin32Error();
			if (err == NativeMethods.ERROR_NOT_FOUND)
			{
				return false;
			}
			throw new CredentialStoreException($"CredRead failed for '{persona}'.", new Win32Exception(err));
		}

		try
		{
			NativeMethods.CREDENTIAL cred = Marshal.PtrToStructure<NativeMethods.CREDENTIAL>(handle);
			if (cred.CredentialBlob == IntPtr.Zero || cred.CredentialBlobSize == 0)
			{
				return false;
			}

			// CredFree releases the block without scrubbing it, so the plaintext blob inside it
			// is zeroed here first, along with the managed copy it was read into.
			credential = NativeSecretBuffer.ReadCredentialAndZero(cred.CredentialBlob, cred.CredentialBlobSize);
			return credential is not null;
		}
		finally
		{
			NativeMethods.CredFree(handle);
		}
	}

	/// <inheritdoc/>
	public void Save(PersonaGUID persona, Credential credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		ArgumentNullException.ThrowIfNull(credential);
		string target = TargetFor(persona)
			?? throw new ArgumentException($"A persona stored in {Name} cannot contain '{WindowsCredentialTarget.Separator}'.", nameof(persona));

		// CopyWithinLimit zeroes the serialized bytes on every path, the over-limit rejection
		// included. The unmanaged copy handed to CredWriteW is plaintext too; NativeSecretBuffer
		// zeroes it before freeing it, which Marshal.FreeHGlobal alone does not.
		using NativeSecretBuffer nativeBlob = NativeSecretBuffer.CopyWithinLimit(
			CredentialSerialization.Serialize(credential),
			NativeMethods.CRED_MAX_CREDENTIAL_BLOB_SIZE,
			Name);

		NativeMethods.CREDENTIAL native = new()
		{
			Type = NativeMethods.CRED_TYPE_GENERIC,
			TargetName = target,
			CredentialBlob = nativeBlob.Pointer,
			CredentialBlobSize = nativeBlob.Length,
			Persist = NativeMethods.CRED_PERSIST_LOCAL_MACHINE,
			UserName = Environment.UserName,
		};

		if (!NativeMethods.CredWrite(ref native, 0))
		{
			int err = Marshal.GetLastWin32Error();
			throw new CredentialStoreException($"CredWrite failed for '{persona}'.", new Win32Exception(err));
		}
	}

	/// <inheritdoc/>
	public bool Remove(PersonaGUID persona)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		if (TargetFor(persona) is not string target)
		{
			return false;
		}

		if (NativeMethods.CredDelete(target, NativeMethods.CRED_TYPE_GENERIC, 0))
		{
			return true;
		}
		int err = Marshal.GetLastWin32Error();
		if (err == NativeMethods.ERROR_NOT_FOUND)
		{
			return false;
		}
		throw new CredentialStoreException($"CredDelete failed for '{persona}'.", new Win32Exception(err));
	}

	/// <inheritdoc/>
	public IEnumerable<PersonaGUID> EnumerateKeys()
	{
		string filter = $"{_servicePrefix}:*";
		if (!NativeMethods.CredEnumerate(filter, 0, out int count, out IntPtr credentialsPtr))
		{
			int err = Marshal.GetLastWin32Error();
			if (err == NativeMethods.ERROR_NOT_FOUND)
			{
				return [];
			}
			throw new CredentialStoreException("CredEnumerate failed.", new Win32Exception(err));
		}

		try
		{
			List<PersonaGUID> keys = new(count);
			int ptrSize = Marshal.SizeOf<IntPtr>();

			for (int i = 0; i < count; i++)
			{
				IntPtr credPtr = Marshal.ReadIntPtr(credentialsPtr, i * ptrSize);
				NativeMethods.CREDENTIAL native = Marshal.PtrToStructure<NativeMethods.CREDENTIAL>(credPtr);
				// The filter also matches a service whose name extends this one past a colon, such
				// as "MyApp:Dev" for "MyApp"; TryParsePersona leaves those out.
				if (WindowsCredentialTarget.TryParsePersona(_servicePrefix, native.TargetName, out string? personaText))
				{
					keys.Add(SemanticString<PersonaGUID>.Create(personaText!));
				}
			}
			return keys;
		}
		finally
		{
			NativeMethods.CredFree(credentialsPtr);
		}
	}

	private static class NativeMethods
	{
		internal const int CRED_TYPE_GENERIC = 1;
		internal const int CRED_PERSIST_LOCAL_MACHINE = 2;
		internal const int ERROR_NOT_FOUND = 1168;
		internal const int CRED_MAX_CREDENTIAL_BLOB_SIZE = 5 * 512;

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct CREDENTIAL
		{
			public int Flags;
			public int Type;
			[MarshalAs(UnmanagedType.LPWStr)] public string TargetName;
			[MarshalAs(UnmanagedType.LPWStr)] public string? Comment;
			public long LastWritten;
			public int CredentialBlobSize;
			public IntPtr CredentialBlob;
			public int Persist;
			public int AttributeCount;
			public IntPtr Attributes;
			[MarshalAs(UnmanagedType.LPWStr)] public string? TargetAlias;
			[MarshalAs(UnmanagedType.LPWStr)] public string? UserName;
		}

		[DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CredRead(string target, int type, int reservedFlag, out IntPtr credentialPtr);

		[DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CredWrite([In] ref CREDENTIAL credential, [In] uint flags);

		[DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CredDelete(string target, int type, int reservedFlag);

		[DllImport("advapi32.dll", EntryPoint = "CredEnumerateW", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CredEnumerate(string? filter, int flag, out int count, out IntPtr credentialsPtr);

		[DllImport("advapi32.dll")]
		internal static extern void CredFree([In] IntPtr cred);
	}
}
