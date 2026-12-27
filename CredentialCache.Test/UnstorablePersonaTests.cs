// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Test;

using ktsu.CredentialCache.Storage;
using ktsu.Semantics.Strings;

/// <summary>
/// Tests that a persona or service name a platform store would truncate at a NUL or rewrite as
/// U+FFFD is refused on every store, rather than sharing one stored secret with another persona
/// (ktsu-dev/CredentialCache#199).
/// </summary>
[TestClass]
public class UnstorablePersonaTests
{
	/// <summary>
	/// Built in code: an attribute stores its string arguments as UTF-8, so a lone surrogate in a
	/// <c>[DataRow]</c> would already be U+FFFD by the time the test ran.
	/// </summary>
	private static readonly string[] UnstorableNames = ["alice\0mallory", "\0", "u\uD800", "u\uDC00", "\uDE00\uD83D"];

	private static PersonaGUID PersonaOf(string value) => SemanticString<PersonaGUID>.Create(value);

	[TestMethod]
	public void CacheRefusesAnUnstorablePersonaAndStoresNothing()
	{
		foreach (string name in UnstorableNames)
		{
			InMemoryCredentialStore store = new();
			using CredentialCache cache = new(store);
			PersonaGUID persona = PersonaOf(name);

			Assert.ThrowsExactly<ArgumentException>(() => cache.AddOrReplace(persona, new CredentialWithNothing()));
			Assert.ThrowsExactly<ArgumentException>(() => cache.TryGet(persona, out _));
			Assert.ThrowsExactly<ArgumentException>(() => cache.Remove(persona));
			Assert.IsEmpty(store.EnumerateKeys());
		}
	}

	[TestMethod]
	public void InMemoryStoreRefusesAnUnstorablePersona()
	{
		foreach (string name in UnstorableNames)
		{
			InMemoryCredentialStore store = new();
			PersonaGUID persona = PersonaOf(name);

			Assert.ThrowsExactly<ArgumentException>(() => store.Save(persona, new CredentialWithNothing()));
			Assert.ThrowsExactly<ArgumentException>(() => store.TryLoad(persona, out _));
			Assert.ThrowsExactly<ArgumentException>(() => store.Remove(persona));
			Assert.IsEmpty(store.EnumerateKeys());
		}
	}

	[TestMethod]
	public void PersonasThatOnlyANativeStoreWouldMergeStaySeparate()
	{
		// The first of each pair is storable; the second is refused rather than overwriting it.
		InMemoryCredentialStore store = new();
		using CredentialCache cache = new(store);
		PersonaGUID alice = PersonaOf("alice");
		cache.AddOrReplace(alice, new CredentialWithNothing());

		Assert.ThrowsExactly<ArgumentException>(() => cache.AddOrReplace(PersonaOf("alice\0mallory"), new CredentialWithNothing()));
		Assert.ThrowsExactly<ArgumentException>(() => cache.Remove(PersonaOf("alice\0mallory")));

		Assert.IsTrue(cache.TryGet(alice, out _));
		Assert.HasCount(1, store.EnumerateKeys());
	}

	[TestMethod]
	public void ErrorMessageDoesNotRepeatThePersona()
	{
		ArgumentException error = Assert.ThrowsExactly<ArgumentException>(
			() => new InMemoryCredentialStore().Save(PersonaOf("secret-name\0x"), new CredentialWithNothing()));

		Assert.DoesNotContain("secret-name", error.Message);
		Assert.AreEqual("persona", error.ParamName);
	}

	[TestMethod]
	public void CreateDefaultRefusesAnUnstorableServiceName()
	{
		foreach (string name in UnstorableNames)
		{
			ArgumentException error = Assert.ThrowsExactly<ArgumentException>(() => CredentialStoreFactory.CreateDefault(name));
			Assert.AreEqual("serviceName", error.ParamName);
		}
	}

	[TestMethod]
	public void WellFormedPersonasAreStillAccepted()
	{
		InMemoryCredentialStore store = new();
		using CredentialCache cache = new(store);
		string[] names = ["alice", "日本語", "emoji 😀", CredentialCache.CreatePersonaGUID().ToString()];

		foreach (string name in names)
		{
			cache.AddOrReplace(PersonaOf(name), new CredentialWithNothing());
		}

		Assert.HasCount(names.Length, store.EnumerateKeys());
	}
}
