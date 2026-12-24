// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Refuses to write a string, or a value written as its string form, that is not well-formed
/// UTF-16, and otherwise defers to <paramref name="inner"/> for the types it handles.
/// </summary>
/// <remarks>
/// <see cref="Utf8JsonWriter"/> silently writes U+FFFD in place of a lone surrogate. For a credential
/// that would persist a different secret from the one the caller saved, and the cache would keep
/// returning the original until the process restarts. Refusing it at save time is the only point
/// where the caller can still do something about it.
/// </remarks>
/// <param name="inner">The factory for the types written as their string form.</param>
internal sealed class WellFormedTextConverterFactory(JsonConverterFactory inner) : JsonConverterFactory
{
	/// <inheritdoc/>
	public override bool CanConvert(Type typeToConvert) =>
		typeToConvert == typeof(string)
		|| typeToConvert == typeof(char)
		|| typeToConvert == typeof(char[])
		|| typeToConvert == typeof(Memory<char>)
		|| typeToConvert == typeof(ReadOnlyMemory<char>)
		|| IsCharCollection(typeToConvert)
		|| inner.CanConvert(typeToConvert);

	/// <summary>
	/// Whether <paramref name="type"/> is a <c>char</c> collection other than <c>char[]</c> that is
	/// written as one string: <see cref="List{T}"/> of <c>char</c>, any <see cref="IEnumerable{T}"/>
	/// of <c>char</c> it implements (such as <see cref="IList{T}"/> or <see cref="IReadOnlyList{T}"/>),
	/// or <see cref="ImmutableArray{T}"/> of <c>char</c>.
	/// </summary>
	/// <remarks>
	/// System.Text.Json writes each element of these on its own, so the halves of an emoji were
	/// refused as lone surrogates (ktsu-dev/CredentialCache#231).
	/// </remarks>
	internal static bool IsCharCollection(Type type) =>
		type == typeof(ImmutableArray<char>)
		|| (type != typeof(string)
			&& typeof(IEnumerable<char>).IsAssignableFrom(type)
			&& type.IsAssignableFrom(typeof(List<char>)));

	/// <inheritdoc/>
	public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		if (typeToConvert == typeof(string))
		{
			return new WellFormedStringConverter();
		}

		// System.Text.Json writes each char of these as its own JSON string, so the two halves of
		// an emoji are written alone and each stored as U+FFFD. They are written as one string
		// instead, which also keeps the payload small for size-capped stores.
		if (typeToConvert == typeof(char))
		{
			return new WellFormedCharConverter();
		}

		if (typeToConvert == typeof(char[]))
		{
			return new WellFormedCharArrayConverter();
		}

		if (typeToConvert == typeof(Memory<char>))
		{
			return new WellFormedCharMemoryConverter();
		}

		if (typeToConvert == typeof(ReadOnlyMemory<char>))
		{
			return new WellFormedReadOnlyCharMemoryConverter();
		}

		if (typeToConvert == typeof(ImmutableArray<char>))
		{
			return new WellFormedImmutableCharArrayConverter();
		}

		if (IsCharCollection(typeToConvert))
		{
			return (JsonConverter)Activator.CreateInstance(typeof(WellFormedCharCollectionConverter<>).MakeGenericType(typeToConvert))!;
		}

		JsonConverter? converter = inner.CreateConverter(typeToConvert, options);
		return converter is null
			? null
			: (JsonConverter)Activator.CreateInstance(typeof(WellFormedConverter<>).MakeGenericType(typeToConvert), converter)!;
	}

	/// <summary>
	/// Throws <see cref="JsonException"/> when <paramref name="value"/> holds a lone surrogate. The
	/// message does not quote the value, which is usually a secret.
	/// </summary>
	internal static void ThrowIfIllFormed(string? value)
	{
		if (value is not null)
		{
			ThrowIfIllFormed(value.AsSpan());
		}
	}

	/// <inheritdoc cref="ThrowIfIllFormed(string?)"/>
	internal static void ThrowIfIllFormed(ReadOnlySpan<char> value)
	{
		if (!IsWellFormed(value))
		{
			throw new JsonException(
				"A value contains a lone surrogate, which is not well-formed UTF-16. Saving it would store U+FFFD in its place, a different value from the one given.");
		}
	}

	/// <summary>
	/// Whether every surrogate in <paramref name="value"/> is half of a high-low pair.
	/// </summary>
	internal static bool IsWellFormed(ReadOnlySpan<char> value)
	{
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			if (char.IsHighSurrogate(c) && i + 1 < value.Length && char.IsLowSurrogate(value[i + 1]))
			{
				i++;
			}
			else if (char.IsSurrogate(c))
			{
				return false;
			}
		}

		return true;
	}

	private sealed class WellFormedStringConverter : JsonConverter<string>
	{
		public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			reader.GetString();

		public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value);
			writer.WriteStringValue(value);
		}

		public override string ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			reader.GetString()!;

		public override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] string value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value);
			writer.WritePropertyName(value);
		}
	}

	/// <summary>
	/// Reads the chars written as one JSON string, or as the array of one-char strings
	/// System.Text.Json wrote before, so credentials already stored that way still load.
	/// </summary>
	private static char[] ReadChars(ref Utf8JsonReader reader)
	{
		if (reader.TokenType == JsonTokenType.String)
		{
			int maxLength = reader.HasValueSequence ? checked((int)reader.ValueSequence.Length) : reader.ValueSpan.Length;
			char[] buffer = new char[maxLength];
			int written = reader.CopyString(buffer);
			if (written == buffer.Length)
			{
				return buffer;
			}

			char[] chars = buffer.AsSpan(0, written).ToArray();
			Array.Clear(buffer);
			return chars;
		}

		if (reader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException($"Expected a string or an array of strings, not {reader.TokenType}.");
		}

		List<char> read = [];
		while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
		{
			read.Add(ReadChar(ref reader));
		}

		char[] result = [.. read];
		for (int i = 0; i < read.Count; i++)
		{
			read[i] = '\0';
		}

		return result;
	}

	private static char ReadChar(ref Utf8JsonReader reader)
	{
		if (reader.TokenType != JsonTokenType.String)
		{
			throw new JsonException($"Expected a one-character string, not {reader.TokenType}.");
		}

		// One char is at most six bytes of JSON, as a \uXXXX escape.
		long maxLength = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
		Span<char> buffer = stackalloc char[6];
		if (maxLength > buffer.Length || reader.CopyString(buffer) != 1)
		{
			throw new JsonException("Expected a one-character string.");
		}

		return buffer[0];
	}

	private sealed class WellFormedCharConverter : JsonConverter<char>
	{
		public override char Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			ReadChar(ref reader);

		public override void Write(Utf8JsonWriter writer, char value, JsonSerializerOptions options)
		{
			// A single char cannot hold a supplementary character, so any surrogate is a lone one.
			ThrowIfIllFormed([value]);
			writer.WriteStringValue([value]);
		}
	}

	private sealed class WellFormedCharArrayConverter : JsonConverter<char[]>
	{
		public override char[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			ReadChars(ref reader);

		public override void Write(Utf8JsonWriter writer, char[] value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value);
			writer.WriteStringValue(value);
		}
	}

	private sealed class WellFormedCharMemoryConverter : JsonConverter<Memory<char>>
	{
		public override Memory<char> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			ReadChars(ref reader);

		public override void Write(Utf8JsonWriter writer, Memory<char> value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value.Span);
			writer.WriteStringValue(value.Span);
		}
	}

	private sealed class WellFormedReadOnlyCharMemoryConverter : JsonConverter<ReadOnlyMemory<char>>
	{
		public override ReadOnlyMemory<char> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			ReadChars(ref reader);

		public override void Write(Utf8JsonWriter writer, ReadOnlyMemory<char> value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value.Span);
			writer.WriteStringValue(value.Span);
		}
	}

	/// <summary>
	/// Writes <paramref name="value"/> as one JSON string, refusing it when it holds a lone surrogate.
	/// The copy it is gathered into is cleared afterwards, since it is usually a secret.
	/// </summary>
	private static void WriteChars(Utf8JsonWriter writer, IEnumerable<char> value)
	{
		int count = value.TryGetNonEnumeratedCount(out int known) ? known : 16;
		char[] buffer = ArrayPool<char>.Shared.Rent(Math.Max(count, 1));
		try
		{
			int written = 0;
			foreach (char c in value)
			{
				if (written == buffer.Length)
				{
					char[] larger = ArrayPool<char>.Shared.Rent(buffer.Length * 2);
					buffer.AsSpan(0, written).CopyTo(larger);
					Array.Clear(buffer);
					ArrayPool<char>.Shared.Return(buffer);
					buffer = larger;
				}

				buffer[written++] = c;
			}

			ReadOnlySpan<char> chars = buffer.AsSpan(0, written);
			ThrowIfIllFormed(chars);
			writer.WriteStringValue(chars);
		}
		finally
		{
			Array.Clear(buffer);
			ArrayPool<char>.Shared.Return(buffer);
		}
	}

	/// <summary>
	/// Writes a <see cref="List{T}"/> of <c>char</c>, or an interface it implements, as one string, and
	/// reads it back as a <see cref="List{T}"/>, so a loaded collection can still be changed.
	/// </summary>
	private sealed class WellFormedCharCollectionConverter<T> : JsonConverter<T>
		where T : IEnumerable<char>
	{
		public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			char[] chars = ReadChars(ref reader);
			List<char> list = [.. chars];
			Array.Clear(chars);
			return (T)(object)list;
		}

		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
			WriteChars(writer, value);
	}

	private sealed class WellFormedImmutableCharArrayConverter : JsonConverter<ImmutableArray<char>>
	{
		public override ImmutableArray<char> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			char[] chars = ReadChars(ref reader);
			ImmutableArray<char> result = [.. chars];
			Array.Clear(chars);
			return result;
		}

		public override void Write(Utf8JsonWriter writer, ImmutableArray<char> value, JsonSerializerOptions options)
		{
			ReadOnlySpan<char> chars = value.IsDefault ? [] : value.AsSpan();
			ThrowIfIllFormed(chars);
			writer.WriteStringValue(chars);
		}
	}

	private sealed class WellFormedConverter<T>(JsonConverter<T> converter) : JsonConverter<T>
	{
		public override bool HandleNull => converter.HandleNull;

		public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			converter.Read(ref reader, typeToConvert, options);

		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value?.ToString());
			converter.Write(writer, value, options);
		}

		public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			converter.ReadAsPropertyName(ref reader, typeToConvert, options);

		public override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
		{
			ThrowIfIllFormed(value.ToString());
			converter.WriteAsPropertyName(writer, value, options);
		}
	}
}
