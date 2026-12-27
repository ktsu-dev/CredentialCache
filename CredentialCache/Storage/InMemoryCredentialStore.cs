// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

using System.Collections.Concurrent;

/// <summary>
/// A non-persistent credential store backed by an in-memory dictionary. Intended for
/// tests and applications that explicitly opt out of platform-level persistence.
/// </summary>
public sealed class InMemoryCredentialStore : ISearchableCredentialStore
{
	private readonly ConcurrentDictionary<PersonaGUID, Credential> _items = new();

	/// <inheritdoc/>
	public string Name => "InMemory";

	/// <inheritdoc/>
	public bool TryLoad(PersonaGUID persona, out Credential? credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		return _items.TryGetValue(persona, out credential);
	}

	/// <inheritdoc/>
	public void Save(PersonaGUID persona, Credential credential)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		ArgumentNullException.ThrowIfNull(credential);

		// Refuse what a platform store could not serialize, so code tested against this store
		// sees the same failure it would in production.
		CredentialSerialization.ThrowIfNotSerializable(credential);
		_items[persona] = credential;
	}

	/// <inheritdoc/>
	public bool Remove(PersonaGUID persona)
	{
		ArgumentNullException.ThrowIfNull(persona);
		StoreKey.ThrowIfUnstorable(persona, nameof(persona));
		return _items.TryRemove(persona, out _);
	}

	/// <inheritdoc/>
	public IEnumerable<PersonaGUID> EnumerateKeys() => [.. _items.Keys];
}
