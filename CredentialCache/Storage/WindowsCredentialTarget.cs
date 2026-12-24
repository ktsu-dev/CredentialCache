// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

/// <summary>
/// Builds and parses the Credential Manager target names <see cref="WindowsCredentialStore"/> uses,
/// <c>{servicePrefix}:{persona}</c>. Kept free of native calls so the rules can be tested on any
/// platform.
/// </summary>
/// <remarks>
/// A service name may itself contain <c>:</c>, so <c>MyApp:Dev:{persona}</c> also starts with
/// <c>MyApp:</c>. A store for <c>MyApp</c> would otherwise enumerate that credential as persona
/// <c>Dev:{persona}</c> and then load or delete it, reaching into the other service's credentials.
/// A persona therefore never contains <c>:</c>: everything after the last colon of a target is the
/// persona, and its service is everything before it. Personas made by
/// <see cref="CredentialCache.CreatePersonaGUID"/> are GUIDs, which never contain one.
/// </remarks>
internal static class WindowsCredentialTarget
{
	internal const char Separator = ':';

	/// <summary>
	/// Builds the target name for <paramref name="persona"/> under <paramref name="servicePrefix"/>.
	/// </summary>
	/// <param name="servicePrefix">The store's service name.</param>
	/// <param name="persona">The persona.</param>
	/// <param name="target">The target name, or <see langword="null"/> when there is none.</param>
	/// <returns>
	/// <see langword="false"/> when <paramref name="persona"/> is empty or contains <c>:</c>, because its
	/// target would name a credential that belongs to another service.
	/// </returns>
	internal static bool TryBuild(string servicePrefix, string persona, out string? target)
	{
		if (string.IsNullOrEmpty(persona) || persona.Contains(Separator, StringComparison.Ordinal))
		{
			target = null;
			return false;
		}

		target = $"{servicePrefix}{Separator}{persona}";
		return true;
	}

	/// <summary>
	/// Reads the persona out of a target name, if the target belongs to <paramref name="servicePrefix"/>.
	/// </summary>
	/// <param name="servicePrefix">The store's service name.</param>
	/// <param name="target">A target name Credential Manager returned.</param>
	/// <param name="persona">The persona, or <see langword="null"/> when the target is not this service's.</param>
	/// <returns>
	/// <see langword="true"/> only when the target is exactly <c>{servicePrefix}:{persona}</c> with a
	/// non-empty persona that contains no <c>:</c>.
	/// </returns>
	internal static bool TryParsePersona(string servicePrefix, string? target, out string? persona)
	{
		persona = null;
		if (target is null
			|| target.Length <= servicePrefix.Length + 1
			|| !target.StartsWith(servicePrefix, StringComparison.Ordinal)
			|| target[servicePrefix.Length] != Separator)
		{
			return false;
		}

		string remainder = target[(servicePrefix.Length + 1)..];
		if (remainder.Contains(Separator, StringComparison.Ordinal))
		{
			return false;
		}

		persona = remainder;
		return true;
	}
}
