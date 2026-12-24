// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Storage;

/// <summary>
/// Refuses a persona or service name that a platform store could not keep apart from another.
/// </summary>
/// <remarks>
/// Every native store hands these names to C APIs. Linux's libsecret takes them as NUL-terminated
/// UTF-8, so <c>"alice\0mallory"</c> is truncated to <c>"alice"</c>; Windows' Credential Manager
/// takes them as NUL-terminated UTF-16; and encoding a lone surrogate as UTF-8 writes U+FFFD in its
/// place, so <c>"u\uD800"</c> and <c>"u\uDC00"</c> become one name. Two personas that compare
/// unequal would then read, overwrite and delete one stored secret (ktsu-dev/CredentialCache#199).
/// Checked on every store, the in-memory one included, so code tested against it fails the way it
/// would in production.
/// </remarks>
internal static class StoreKey
{
	/// <summary>
	/// Throws <see cref="ArgumentException"/> when <paramref name="value"/> contains a NUL character
	/// or a lone surrogate. The message does not repeat the value.
	/// </summary>
	/// <param name="value">The persona or service name.</param>
	/// <param name="paramName">The name of the parameter that supplied it.</param>
	internal static void ThrowIfUnstorable(string value, string paramName)
	{
		if (value.Contains('\0', StringComparison.Ordinal))
		{
			throw new ArgumentException(
				"The value contains a NUL character. Platform credential stores end a name at the first NUL, so it would share a stored entry with the text before it.",
				paramName);
		}

		if (!WellFormedTextConverterFactory.IsWellFormed(value))
		{
			throw new ArgumentException(
				"The value contains a lone surrogate, which is not well-formed UTF-16. Platform credential stores would store U+FFFD in its place, so it would share a stored entry with other names.",
				paramName);
		}
	}

	/// <inheritdoc cref="ThrowIfUnstorable(string, string)"/>
	internal static void ThrowIfUnstorable(PersonaGUID persona, string paramName)
	{
		ArgumentNullException.ThrowIfNull(persona, paramName);
		ThrowIfUnstorable(persona.ToString(), paramName);
	}
}
