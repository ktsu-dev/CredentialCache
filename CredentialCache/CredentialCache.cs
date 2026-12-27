// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache;

using System.Collections.Concurrent;
using ktsu.CredentialCache.Storage;
using ktsu.Semantics.Strings;

/// <summary>
/// Represents a globally unique identifier for a persona.
/// </summary>
public sealed record class PersonaGUID : SemanticString<PersonaGUID> { }

/// <summary>
/// Caches <see cref="Credential"/> instances in memory and persists each one through
/// an <see cref="ICredentialStore"/>. The default store routes to the platform-native
/// secret manager:
/// <list type="bullet">
///   <item><description>Windows Credential Manager on Windows</description></item>
///   <item><description>Keychain on macOS</description></item>
///   <item><description>libsecret (Secret Service) on Linux</description></item>
/// </list>
/// </summary>
public sealed class CredentialCache : IDisposable
{
	private static readonly Lock _instanceLock = new();
	private static CredentialCache? _instance;
	private static ICredentialStore? _configuredStore;

	/// <summary>
	/// The number of locks mutations of one persona are striped across. A power of two,
	/// so <see cref="LockFor"/> can mask rather than divide.
	/// </summary>
	private const int PersonaLockStripes = 64;

	private readonly ConcurrentDictionary<PersonaGUID, Credential> _credentials = new();
	private readonly ConcurrentDictionary<Type, ICredentialFactory> _factories = new();
	private readonly Lock[] _personaLocks = CreatePersonaLocks();

	/// <summary>
	/// Nonzero once <see cref="DisposeCore"/> has begun. An <see cref="int"/> rather than a
	/// <see cref="bool"/> so it can be set with <see cref="Interlocked"/> and read with
	/// <see cref="Volatile"/>: other threads must see it promptly.
	/// </summary>
	private int _disposed;

	/// <summary>
	/// Set on the cache <see cref="Instance"/> builds, so a caller's <see cref="Dispose"/> of
	/// the shared singleton cannot break it for every other component in the process.
	/// </summary>
	private bool _isSingleton;

	/// <summary>
	/// Creates a new credential cache backed by <paramref name="store"/>.
	/// </summary>
	/// <param name="store">The store responsible for persistence. Must not be null.</param>
	public CredentialCache(ICredentialStore store)
	{
		ArgumentNullException.ThrowIfNull(store);
		Store = store;
	}

	/// <summary>
	/// Gets the process-wide singleton instance, constructed on first access.
	/// </summary>
	/// <remarks>
	/// <para>
	/// To override the backing store call <see cref="ConfigureStore"/> before
	/// touching this property. The first access constructs the singleton; later
	/// reconfiguration requires <see cref="ResetSingletonForTesting"/>.
	/// </para>
	/// <para>
	/// The singleton is shared by the whole process, so calling <see cref="Dispose"/> on it
	/// (for example through <c>using var cache = CredentialCache.Instance;</c>) does nothing:
	/// it stays usable and keeps serving what it has cached. Only
	/// <see cref="ResetSingletonForTesting"/> disposes it.
	/// </para>
	/// </remarks>
	public static CredentialCache Instance
	{
		get
		{
			lock (_instanceLock)
			{
				if (_instance is null)
				{
					ICredentialStore store = _configuredStore ?? CredentialStoreFactory.CreateDefault();
					_instance = new CredentialCache(store) { _isSingleton = true };
				}
				return _instance;
			}
		}
	}

	/// <summary>
	/// Gets the backing store used by this instance.
	/// </summary>
	public ICredentialStore Store { get; }

	/// <summary>
	/// Configures the <see cref="ICredentialStore"/> used by the singleton
	/// <see cref="Instance"/>. Must be called before the singleton is first accessed.
	/// </summary>
	/// <param name="store">The store to use.</param>
	/// <exception cref="InvalidOperationException">
	/// Thrown when the singleton has already been constructed.
	/// </exception>
	public static void ConfigureStore(ICredentialStore store)
	{
		ArgumentNullException.ThrowIfNull(store);
		lock (_instanceLock)
		{
			if (_instance is not null)
			{
				throw new InvalidOperationException(
					$"Cannot configure store after {nameof(Instance)} has been constructed. " +
					$"Call {nameof(ConfigureStore)} before first access, or " +
					$"{nameof(ResetSingletonForTesting)} to reset (tests only).");
			}
			_configuredStore = store;
		}
	}

	/// <summary>
	/// Resets the singleton state so a subsequent <see cref="Instance"/> access constructs
	/// a fresh cache. Intended for test isolation only.
	/// </summary>
	public static void ResetSingletonForTesting()
	{
		lock (_instanceLock)
		{
			_instance?.DisposeCore();
			_instance = null;
			_configuredStore = null;
		}
	}

	/// <summary>
	/// Creates a fresh <see cref="PersonaGUID"/>.
	/// </summary>
	public static PersonaGUID CreatePersonaGUID() =>
		SemanticString<PersonaGUID>.Create(Guid.NewGuid().ToString());

	private static Lock[] CreatePersonaLocks()
	{
		Lock[] locks = new Lock[PersonaLockStripes];
		for (int i = 0; i < locks.Length; i++)
		{
			locks[i] = new Lock();
		}
		return locks;
	}

	/// <summary>
	/// Returns the lock guarding mutations of <paramref name="persona"/>'s cache entry
	/// and store entry as one unit.
	/// </summary>
	/// <remarks>
	/// Striped rather than one lock per persona: a per-persona dictionary of locks would
	/// grow for the lifetime of the process with nothing to key its eviction on. Two
	/// personas landing on the same stripe serialize when they need not, which costs
	/// contention and never correctness.
	/// </remarks>
	private Lock LockFor(PersonaGUID persona) =>
		_personaLocks[(uint)persona.GetHashCode() & (PersonaLockStripes - 1)];

	/// <summary>
	/// Attempts to retrieve the credential associated with <paramref name="persona"/>,
	/// loading it from the backing store if it has not yet been cached in memory.
	/// </summary>
	/// <remarks>
	/// A cache hit is answered without taking a lock. Populating the cache from the store
	/// is not, because it is a mutation of the same pair of state a concurrent
	/// <see cref="Remove"/> is retiring: loading a credential and then caching it either
	/// side of a removal would put back exactly what the removal took out.
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// <paramref name="persona"/> contains a NUL character or a lone surrogate, which a platform store
	/// would truncate or replace, so it would share a stored entry with another persona.
	/// </exception>
	public bool TryGet(PersonaGUID persona, out Credential? credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		ThrowIfDisposed();

		if (_credentials.TryGetValue(persona, out credential))
		{
			return true;
		}

		lock (LockFor(persona))
		{
			// Checked again under the lock: Dispose takes every persona lock before clearing,
			// so a call that gets here after Dispose began must neither touch the store nor
			// put a credential back into the cache Dispose is emptying.
			ThrowIfDisposed();

			if (_credentials.TryGetValue(persona, out credential))
			{
				return true;
			}

			if (Store.TryLoad(persona, out Credential? loaded) && loaded is not null)
			{
				credential = _credentials.GetOrAdd(persona, loaded);
				return true;
			}
		}

		credential = null;
		return false;
	}

	/// <summary>
	/// Adds or replaces the credential for <paramref name="persona"/> and persists it.
	/// </summary>
	/// <remarks>
	/// The credential is persisted before the in-memory cache is updated, so a store
	/// that throws leaves the cache untouched rather than serving a credential that
	/// was never written to the backing store. Both writes happen under the persona's
	/// lock, so a concurrent <see cref="Remove"/> of the same persona cannot land
	/// between them.
	/// </remarks>
	/// <exception cref="CredentialStoreException">
	/// <paramref name="credential"/> is a type defined outside this library that was never
	/// registered with <see cref="CredentialSerialization.RegisterDerivedType{T}(string)"/>. The
	/// cache and the store are left unchanged.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="credential"/> has a non-nullable property set to <c>null</c>, so no
	/// serializing store could read it back, or a value holding a lone surrogate, which a
	/// serializing store would persist as U+FFFD. Also thrown when <paramref name="persona"/> contains a
	/// NUL character or a lone surrogate, which a platform store would truncate or replace. The cache
	/// and the store are left unchanged, whichever store is configured.
	/// </exception>
	public void AddOrReplace(PersonaGUID persona, Credential credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		ArgumentNullException.ThrowIfNull(credential);
		ThrowIfDisposed();

		// Checked here rather than left to the store, so every store refuses the same credentials.
		// The in-memory store never serializes, and it accepted unregistered types and null
		// non-nullable properties that every platform store rejects.
		CredentialSerialization.ThrowIfNotSerializable(credential);

		lock (LockFor(persona))
		{
			ThrowIfDisposed();
			Store.Save(persona, credential);
			_credentials[persona] = credential;
		}
	}

	/// <summary>
	/// Removes the credential associated with <paramref name="persona"/> from both
	/// the in-memory cache and the backing store.
	/// </summary>
	/// <remarks>
	/// Both removals happen under the persona's lock, and the store is cleared first, so
	/// this mirrors <see cref="AddOrReplace"/>'s store-then-cache order rather than
	/// inverting it. Without the lock a concurrent <see cref="AddOrReplace"/> could
	/// persist and cache a new credential between the two halves of this method, which
	/// then deleted the newly persisted entry and left the new credential readable from
	/// memory alone — a removal reporting success while the credential stayed usable.
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// <paramref name="persona"/> contains a NUL character or a lone surrogate, which a platform store
	/// would truncate or replace, so it would share a stored entry with another persona.
	/// </exception>
	public bool Remove(PersonaGUID persona)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		ThrowIfDisposed();

		lock (LockFor(persona))
		{
			ThrowIfDisposed();
			bool removedFromStore = Store.Remove(persona);
			bool removedInMemory = _credentials.TryRemove(persona, out _);
			return removedInMemory || removedFromStore;
		}
	}

	/// <summary>
	/// Registers a factory for credentials of type <typeparamref name="T"/>.
	/// </summary>
	public void RegisterCredentialFactory<T>(ICredentialFactory<T> factory) where T : Credential
	{
		ArgumentNullException.ThrowIfNull(factory);
		ThrowIfDisposed();
		_factories[typeof(T)] = factory;
	}

	/// <summary>
	/// Unregisters any factory previously registered for type <typeparamref name="T"/>.
	/// </summary>
	public void UnregisterCredentialFactory<T>() where T : Credential
	{
		ThrowIfDisposed();
		_factories.TryRemove(typeof(T), out _);
	}

	/// <summary>
	/// Attempts to create a credential of type <typeparamref name="T"/> using a previously
	/// registered factory.
	/// </summary>
	public bool TryCreate<T>(out Credential? credential) where T : Credential
	{
		ThrowIfDisposed();
		if (_factories.TryGetValue(typeof(T), out ICredentialFactory? factory) && factory is ICredentialFactory<T> typed)
		{
			credential = typed.Create();
			return true;
		}
		credential = null;
		return false;
	}

	private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

	/// <summary>
	/// Releases the in-memory state. Stored credentials remain in the backing
	/// store; nothing is persisted or deleted at dispose-time because every
	/// mutation is already flushed eagerly in <see cref="AddOrReplace"/>.
	/// </summary>
	/// <remarks>
	/// Does nothing when called on the process-wide <see cref="Instance"/>, which other
	/// components may still be using; see <see cref="Instance"/>. A cache created with
	/// <see cref="CredentialCache(ICredentialStore)"/> is disposed as usual.
	/// <para>
	/// A <see cref="TryGet"/>, <see cref="AddOrReplace"/> or <see cref="Remove"/> already inside
	/// the backing store when this is called finishes first, and this waits for it. Once this
	/// returns, the cache holds no credential and no further store call will start.
	/// </para>
	/// </remarks>
	public void Dispose()
	{
		if (_isSingleton)
		{
			return;
		}

		DisposeCore();
	}

	/// <summary>
	/// Gets the number of credentials held in memory. For tests.
	/// </summary>
	internal int CachedCredentialCount => _credentials.Count;

	private void DisposeCore()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}

		// Every persona lock, taken in index order so two threads taking several of them can
		// never deadlock, drains the mutations already inside the store. Each one re-checks
		// the flag under its lock, so none that starts after this point reaches the store or
		// writes to the cache, and the clear below is the last word.
		int held = 0;
		try
		{
			for (; held < _personaLocks.Length; held++)
			{
				_personaLocks[held].Enter();
			}

			_credentials.Clear();
			_factories.Clear();
		}
		finally
		{
			while (held > 0)
			{
				_personaLocks[--held].Exit();
			}
		}
	}
}
