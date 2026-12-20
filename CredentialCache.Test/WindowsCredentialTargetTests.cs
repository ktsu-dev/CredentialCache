// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Test;

using ktsu.CredentialCache.Storage;

/// <summary>
/// Pins how Windows Credential Manager target names are built and read back. A service name may
/// contain <c>:</c>, and a store for <c>MyApp</c> used to enumerate, load and delete the credentials
/// of <c>MyApp:Dev</c> (ktsu-dev/CredentialCache#176).
/// </summary>
[TestClass]
public sealed class WindowsCredentialTargetTests
{
	private const string Persona = "0f8fad5b-d9cb-469f-a165-70867728950e";

	[TestMethod]
	public void BuildsServiceColonPersona()
	{
		Assert.IsTrue(WindowsCredentialTarget.TryBuild("MyApp", Persona, out string? target));
		Assert.AreEqual($"MyApp:{Persona}", target);
	}

	[TestMethod]
	public void ReadsBackItsOwnPersona()
	{
		Assert.IsTrue(WindowsCredentialTarget.TryParsePersona("MyApp", $"MyApp:{Persona}", out string? persona));
		Assert.AreEqual(Persona, persona);
	}

	[TestMethod]
	public void ALongerServiceKeepsItsOwnPersonas()
	{
		Assert.IsTrue(WindowsCredentialTarget.TryParsePersona("MyApp:Dev", $"MyApp:Dev:{Persona}", out string? persona));
		Assert.AreEqual(Persona, persona);
	}

	[TestMethod]
	public void DoesNotEnumerateAnotherServicesCredentialAsItsOwn()
	{
		Assert.IsFalse(WindowsCredentialTarget.TryParsePersona("MyApp", $"MyApp:Dev:{Persona}", out string? persona));
		Assert.IsNull(persona);
	}

	[TestMethod]
	public void CannotNameAnotherServicesCredentialThroughAPersona()
	{
		// TryLoad and Remove of the persona "Dev:{guid}" would otherwise target MyApp:Dev:{guid}.
		Assert.IsFalse(WindowsCredentialTarget.TryBuild("MyApp", $"Dev:{Persona}", out string? target));
		Assert.IsNull(target);
	}

	[TestMethod]
	public void IgnoresTargetsThatOnlyShareAPrefix()
	{
		Assert.IsFalse(WindowsCredentialTarget.TryParsePersona("MyApp", $"MyAppX:{Persona}", out _));
		Assert.IsFalse(WindowsCredentialTarget.TryParsePersona("MyApp", "MyApp:", out _));
		Assert.IsFalse(WindowsCredentialTarget.TryParsePersona("MyApp", "MyApp", out _));
		Assert.IsFalse(WindowsCredentialTarget.TryParsePersona("MyApp", null, out _));
	}

	[TestMethod]
	public void RefusesAnEmptyPersona() => Assert.IsFalse(WindowsCredentialTarget.TryBuild("MyApp", string.Empty, out _));
}
