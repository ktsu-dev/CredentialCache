// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Test;

using System.Diagnostics.CodeAnalysis;
using ktsu.CredentialCache.Storage;

/// <summary>
/// Tests that a credential holding its secret as <c>char</c>s (a <c>char[]</c> it can zero, a
/// <see cref="Memory{T}"/> of them, or a single <c>char</c>) saves and loads the same text as a
/// <c>string</c> would. System.Text.Json writes each <c>char</c> as its own JSON string, so the two
/// halves of an emoji used to be written alone and stored as U+FFFD (ktsu-dev/CredentialCache#228).
/// </summary>
[TestClass]
public class CharTextTests
{
	[SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "A char[] is the shape under test: a secret the caller can zero.")]
	public sealed class CharCredential : Credential
	{
		public char[] Password { get; init; } = [];

		public char[]? Optional { get; init; }

		public ReadOnlyMemory<char> ReadOnly { get; init; }

		public Memory<char> Writable { get; init; }

		public char Initial { get; init; } = 'a';
	}

	[ClassInitialize]
	public static void RegisterType(TestContext context)
	{
		_ = context;
		CredentialSerialization.RegisterDerivedType<CharCredential>("Test.CharCredential");
	}

	private const string Supplementary = "pass\U0001F600-\U00020000";

	private static CharCredential RoundTrip(CharCredential credential) =>
		Assert.IsInstanceOfType<CharCredential>(CredentialSerialization.Deserialize(CredentialSerialization.Serialize(credential)));

	[TestMethod]
	public void SupplementaryCharactersInACharArrayRoundTrip()
	{
		CharCredential loaded = RoundTrip(new CharCredential { Password = Supplementary.ToCharArray(), Optional = Supplementary.ToCharArray() });

		Assert.AreEqual(Supplementary, new string(loaded.Password));
		Assert.AreEqual(Supplementary, new string(loaded.Optional!));
	}

	[TestMethod]
	public void SupplementaryCharactersInMemoryOfCharRoundTrip()
	{
		CharCredential loaded = RoundTrip(new CharCredential
		{
			ReadOnly = Supplementary.AsMemory(),
			Writable = Supplementary.ToCharArray(),
		});

		Assert.AreEqual(Supplementary, new string(loaded.ReadOnly.Span));
		Assert.AreEqual(Supplementary, new string(loaded.Writable.Span));
	}

	[TestMethod]
	public void SupplementaryCharactersRoundTripThroughACache()
	{
		RawBlobCredentialStore store = new();
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();
		using (CredentialCache writer = new(store))
		{
			writer.AddOrReplace(persona, new CharCredential { Password = Supplementary.ToCharArray() });
		}

		using CredentialCache reader = new(store);
		Assert.IsTrue(reader.TryGet(persona, out Credential? loaded));
		Assert.AreEqual(Supplementary, new string(Assert.IsInstanceOfType<CharCredential>(loaded).Password));
	}

	[TestMethod]
	public void EmptyAndNullCharArraysRoundTrip()
	{
		CharCredential loaded = RoundTrip(new CharCredential { Password = [], Optional = null });

		Assert.IsEmpty(loaded.Password);
		Assert.IsNull(loaded.Optional);
	}

	[TestMethod]
	public void ALoneSurrogateInACharArrayIsRefused()
	{
		foreach (string text in new[] { "abc\uD800def", "\uDC00", "x\uDE00\uD83D" })
		{
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCredential { Password = text.ToCharArray() }));
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCredential { ReadOnly = text.AsMemory() }));
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCredential { Writable = text.ToCharArray() }));
		}
	}

	[TestMethod]
	public void ASurrogateInACharIsRefused()
	{
		Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCredential { Initial = '\uD800' }));
		Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCredential { Initial = '\uDC00' }));
		Assert.AreEqual('\u00E9', RoundTrip(new CharCredential { Initial = '\u00E9' }).Initial);
	}

	[TestMethod]
	public void AddOrReplaceRefusesALoneSurrogateInACharArrayAndStoresNothing()
	{
		RawBlobCredentialStore store = new();
		using CredentialCache cache = new(store);
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();

		Assert.ThrowsExactly<ArgumentException>(() => cache.AddOrReplace(persona, new CharCredential { Password = "abc\uD800".ToCharArray() }));

		Assert.IsEmpty(store.Blobs);
		Assert.IsFalse(cache.TryGet(persona, out _));
	}

	[TestMethod]
	public void ACharArrayStoredAsAnArrayOfStringsStillLoads()
	{
		const string json = """{"$type":"Test.CharCredential","Password":["p","a","s","s"],"Optional":["x"],"ReadOnly":["r"],"Writable":["w"]}""";

		CharCredential loaded = Assert.IsInstanceOfType<CharCredential>(CredentialSerialization.DeserializeFromString(json));

		Assert.AreEqual("pass", new string(loaded.Password));
		Assert.AreEqual("x", new string(loaded.Optional!));
		Assert.AreEqual("r", new string(loaded.ReadOnly.Span));
		Assert.AreEqual("w", new string(loaded.Writable.Span));
	}

	[TestMethod]
	public void ACharArrayIsWrittenAsOneString()
	{
		string json = CredentialSerialization.SerializeToString(new CharCredential { Password = "pass".ToCharArray() });

		Assert.Contains("\"Password\":\"pass\"", json);
	}
}
