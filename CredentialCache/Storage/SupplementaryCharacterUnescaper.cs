// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Rewrites the <c>\uXXXX\uXXXX</c> escape of a well-formed surrogate pair in serialized JSON as
/// that character's raw four UTF-8 bytes.
/// </summary>
/// <remarks>
/// <see cref="JavaScriptEncoder.UnsafeRelaxedJsonEscaping"/> only allows Basic Multilingual Plane
/// ranges, so it writes every supplementary character (an emoji, CJK Extension B) as a surrogate
/// pair escape: twelve bytes where UTF-8 needs four. That tripled such a secret's size against
/// Windows Credential Manager's 2560-byte blob cap. Quotes, backslashes, control characters and
/// lone surrogates stay escaped, and a reader accepts either form, so blobs written before this
/// still load. A custom <see cref="JavaScriptEncoder"/> could do the same, but its overridable
/// members take pointers, which this avoids.
/// </remarks>
internal static class SupplementaryCharacterUnescaper
{
	private const int EscapeLength = 6;
	private const int PairEscapeLength = EscapeLength * 2;

	/// <summary>
	/// Returns <paramref name="utf8Json"/> with every surrogate pair escape written raw. When it
	/// holds none, <paramref name="utf8Json"/> itself is returned; otherwise a new array is, and
	/// <paramref name="utf8Json"/> is zeroed, so no plaintext copy is left behind.
	/// </summary>
	internal static byte[] Unescape(byte[] utf8Json)
	{
		int read = 0;
		int written = 0;
		bool changed = false;
		Span<byte> json = utf8Json;

		while (read < json.Length)
		{
			if (json[read] != (byte)'\\')
			{
				json[written++] = json[read++];
				continue;
			}

			if (TryReadSurrogatePair(json[read..], out Rune rune))
			{
				written += rune.EncodeToUtf8(json[written..]);
				read += PairEscapeLength;
				changed = true;
				continue;
			}

			// Any other escape is copied whole, so the 'u' of an escaped backslash followed by
			// literal text is never mistaken for the start of a \u escape.
			int length = read + 1 < json.Length && json[read + 1] == (byte)'u' ? EscapeLength : 2;
			int end = Math.Min(read + length, json.Length);
			json[read..end].CopyTo(json[written..]);
			written += end - read;
			read = end;
		}

		if (!changed)
		{
			return utf8Json;
		}

		byte[] result = json[..written].ToArray();
		CredentialSerialization.Zero(utf8Json);
		return result;
	}

	/// <summary>
	/// Whether <paramref name="text"/> starts with a high surrogate escape followed by a low
	/// surrogate escape, and if so the character the pair encodes.
	/// </summary>
	private static bool TryReadSurrogatePair(ReadOnlySpan<byte> text, out Rune rune)
	{
		rune = default;
		if (text.Length < PairEscapeLength
			|| !TryReadEscapedChar(text[..EscapeLength], out char high)
			|| !TryReadEscapedChar(text[EscapeLength..PairEscapeLength], out char low)
			|| !char.IsHighSurrogate(high)
			|| !char.IsLowSurrogate(low))
		{
			return false;
		}

		rune = new Rune(high, low);
		return true;
	}

	private static bool TryReadEscapedChar(ReadOnlySpan<byte> escape, out char value)
	{
		value = default;
		if (escape[0] != (byte)'\\' || escape[1] != (byte)'u'
			|| !ushort.TryParse(escape[2..], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ushort code))
		{
			return false;
		}

		value = (char)code;
		return true;
	}
}
