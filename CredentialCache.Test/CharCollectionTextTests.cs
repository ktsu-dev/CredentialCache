// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Test;

using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using ktsu.CredentialCache.Storage;

/// <summary>
/// Tests that a credential holding its secret in a <c>char</c> collection other than <c>char[]</c>
/// (a <see cref="List{T}"/>, one of the interfaces it implements, or an
/// <see cref="ImmutableArray{T}"/>) saves and loads a supplementary character. System.Text.Json
/// writes each <c>char</c> of such a collection on its own, so the two halves of an emoji were
/// refused as lone surrogates (ktsu-dev/CredentialCache#231).
/// </summary>
[TestClass]
public class CharCollectionTextTests
{
	[SuppressMessage("Design", "CA1002:Do not expose generic lists", Justification = "A List<char> is the shape under test: a secret declared as one.")]
	public sealed class CharCollectionCredential : Credential
	{
		public List<char> List { get; init; } = [];

		public List<char>? OptionalList { get; init; }

		public IEnumerable<char> Enumerable { get; init; } = [];

		public IList<char> IList { get; init; } = [];

		public ICollection<char> ICollection { get; init; } = [];

		public IReadOnlyList<char> ReadOnlyList { get; init; } = [];

		public IReadOnlyCollection<char> ReadOnlyCollection { get; init; } = [];

		public ImmutableArray<char> Immutable { get; init; } = [];
	}

	[ClassInitialize]
	public static void RegisterType(TestContext context)
	{
		_ = context;
		CredentialSerialization.RegisterDerivedType<CharCollectionCredential>("Test.CharCollectionCredential");
	}

	private const string Supplementary = "pw\U0001F600-\U00020000";

	private static CharCollectionCredential RoundTrip(CharCollectionCredential credential) =>
		Assert.IsInstanceOfType<CharCollectionCredential>(CredentialSerialization.Deserialize(CredentialSerialization.Serialize(credential)));

	private static CharCollectionCredential AllHolding(string text) => new()
	{
		List = [.. text],
		OptionalList = [.. text],
		Enumerable = [.. text],
		IList = [.. text],
		ICollection = [.. text],
		ReadOnlyList = [.. text],
		ReadOnlyCollection = [.. text],
		Immutable = [.. text],
	};

	[TestMethod]
	public void SupplementaryCharactersInCharCollectionsRoundTrip()
	{
		CharCollectionCredential loaded = RoundTrip(AllHolding(Supplementary));

		Assert.AreEqual(Supplementary, new string([.. loaded.List]));
		Assert.AreEqual(Supplementary, new string([.. loaded.OptionalList!]));
		Assert.AreEqual(Supplementary, new string([.. loaded.Enumerable]));
		Assert.AreEqual(Supplementary, new string([.. loaded.IList]));
		Assert.AreEqual(Supplementary, new string([.. loaded.ICollection]));
		Assert.AreEqual(Supplementary, new string([.. loaded.ReadOnlyList]));
		Assert.AreEqual(Supplementary, new string([.. loaded.ReadOnlyCollection]));
		Assert.AreEqual(Supplementary, new string([.. loaded.Immutable]));
	}

	[TestMethod]
	public void SupplementaryCharactersInAListRoundTripThroughACache()
	{
		RawBlobCredentialStore store = new();
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();
		using (CredentialCache writer = new(store))
		{
			writer.AddOrReplace(persona, new CharCollectionCredential { List = [.. Supplementary] });
		}

		using CredentialCache reader = new(store);
		Assert.IsTrue(reader.TryGet(persona, out Credential? loaded));
		Assert.AreEqual(Supplementary, new string([.. Assert.IsInstanceOfType<CharCollectionCredential>(loaded).List]));
	}

	private static IEnumerable<char> Yield(string text)
	{
		foreach (char c in text)
		{
			yield return c;
		}
	}

	[TestMethod]
	public void ALongSequenceOfUnknownLengthRoundTrips()
	{
		string text = string.Concat(Enumerable.Repeat(Supplementary, 20));

		CharCollectionCredential loaded = RoundTrip(new CharCollectionCredential { Enumerable = Yield(text) });

		Assert.AreEqual(text, new string([.. loaded.Enumerable]));
	}

	[TestMethod]
	public void ALoadedListCanBeChanged()
	{
		CharCollectionCredential loaded = RoundTrip(new CharCollectionCredential { List = [.. "ab"], IList = [.. "ab"], ICollection = [.. "ab"] });

		loaded.List.Add('c');
		loaded.IList.Add('c');
		loaded.ICollection.Add('c');

		Assert.AreEqual("abc", new string([.. loaded.List]));
		Assert.AreEqual("abc", new string([.. loaded.IList]));
		Assert.AreEqual("abc", new string([.. loaded.ICollection]));
	}

	[TestMethod]
	public void CharCollectionsAreWrittenAsOneString()
	{
		string json = CredentialSerialization.SerializeToString(new CharCollectionCredential { List = [.. "pass"], Enumerable = [.. "word"] });

		Assert.Contains("\"List\":\"pass\"", json);
		Assert.Contains("\"Enumerable\":\"word\"", json);
	}

	[TestMethod]
	public void EmptyAndNullCharCollectionsRoundTrip()
	{
		CharCollectionCredential loaded = RoundTrip(new CharCollectionCredential());

		Assert.IsEmpty(loaded.List);
		Assert.IsNull(loaded.OptionalList);
		Assert.IsEmpty(loaded.Enumerable);
		Assert.IsEmpty(loaded.Immutable);
	}

	[TestMethod]
	public void CharCollectionsStoredAsAnArrayOfStringsStillLoad()
	{
		const string json = """
			{"$type":"Test.CharCollectionCredential","List":["p","a","s","s"],"OptionalList":["o"],"Enumerable":["e"],"IList":["i"],"ICollection":["c"],"ReadOnlyList":["r"],"ReadOnlyCollection":["q"],"Immutable":["m"]}
			""";

		CharCollectionCredential loaded = Assert.IsInstanceOfType<CharCollectionCredential>(CredentialSerialization.DeserializeFromString(json));

		Assert.AreEqual("pass", new string([.. loaded.List]));
		Assert.AreEqual("o", new string([.. loaded.OptionalList!]));
		Assert.AreEqual("e", new string([.. loaded.Enumerable]));
		Assert.AreEqual("i", new string([.. loaded.IList]));
		Assert.AreEqual("c", new string([.. loaded.ICollection]));
		Assert.AreEqual("r", new string([.. loaded.ReadOnlyList]));
		Assert.AreEqual("q", new string([.. loaded.ReadOnlyCollection]));
		Assert.AreEqual("m", new string([.. loaded.Immutable]));
	}

	[TestMethod]
	public void ALoneSurrogateInACharCollectionIsRefused()
	{
		foreach (string text in new[] { "abc\uD800def", "\uDC00", "x\uDE00\uD83D" })
		{
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCollectionCredential { List = [.. text] }));
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCollectionCredential { Enumerable = [.. text] }));
			Assert.ThrowsExactly<ArgumentException>(() => CredentialSerialization.Serialize(new CharCollectionCredential { Immutable = [.. text] }));
		}
	}
}
