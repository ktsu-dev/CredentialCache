# ktsu.CredentialCache

> A cross-platform credential cache for .NET that stores secrets in the host's native keyring.

[![License](https://img.shields.io/github/license/ktsu-dev/CredentialCache.svg?label=License&logo=nuget)](LICENSE.md)
[![NuGet Version](https://img.shields.io/nuget/v/ktsu.CredentialCache?label=Stable&logo=nuget)](https://nuget.org/packages/ktsu.CredentialCache)
[![NuGet Version](https://img.shields.io/nuget/vpre/ktsu.CredentialCache?label=Latest&logo=nuget)](https://nuget.org/packages/ktsu.CredentialCache)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ktsu.CredentialCache?label=Downloads&logo=nuget)](https://nuget.org/packages/ktsu.CredentialCache)
[![GitHub commit activity](https://img.shields.io/github/commit-activity/m/ktsu-dev/CredentialCache?label=Commits&logo=github)](https://github.com/ktsu-dev/CredentialCache/commits/main)
[![GitHub contributors](https://img.shields.io/github/contributors/ktsu-dev/CredentialCache?label=Contributors&logo=github)](https://github.com/ktsu-dev/CredentialCache/graphs/contributors)
[![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/ktsu-dev/CredentialCache/dotnet.yml?branch=main&label=Build&logo=github)](https://github.com/ktsu-dev/CredentialCache/actions)

## Overview

CredentialCache keeps credentials in memory for fast lookup during the lifetime of a process and persists each one through an `ICredentialStore` whose default implementation delegates to the platform-native secret manager:

| Platform | Backing store | Native API |
|----------|--------------|-----|
| Windows  | Credential Manager | `advapi32` &mdash; `CredReadW` / `CredWriteW` / `CredDeleteW` / `CredEnumerateW` |
| macOS    | Keychain Services | `Security.framework` &mdash; `SecKeychainAddGenericPassword` and friends |
| Linux    | freedesktop.org Secret Service | `libsecret-1.so.0` &mdash; `secret_password_store_sync` / `lookup_sync` / `clear_sync` |
| Other / opt-out | None | `InMemoryCredentialStore` |

Each persona's credential is stored as its own entry in the OS keyring scoped by a `service` name &mdash; the library never writes a plaintext blob to disk.

## Installation

```bash
dotnet add package ktsu.CredentialCache
```

Requires .NET 9 or .NET 10.

### Linux runtime prerequisites

The Linux store requires `libsecret` and a running Secret Service implementation (gnome-keyring, KWallet's secret-service bridge, KeePassXC, &hellip;). On Debian/Ubuntu:

```bash
sudo apt-get install libsecret-1-0 gnome-keyring
```

On headless or CI hosts you'll typically need a session bus and an unlocked keyring &mdash; see the `cross-platform.yml` workflow in this repo for the `dbus-run-session` + `gnome-keyring-daemon` incantation. If a Secret Service isn't available in your deployment, fall back to `InMemoryCredentialStore` (or roll your own `ICredentialStore`).

## Quick start

```csharp
using ktsu.CredentialCache;
using ktsu.CredentialCache.Storage;
using ktsu.Semantics.Strings;

// Pick the platform-native store explicitly...
ICredentialStore store = CredentialStoreFactory.CreateDefault("MyApp");
using CredentialCache cache = new(store);

// ...or just use the singleton, which calls CreateDefault() on first access.
CredentialCache singleton = CredentialCache.Instance;

PersonaGUID persona = CredentialCache.CreatePersonaGUID();

cache.AddOrReplace(persona, new CredentialWithUsernamePassword
{
    Username = SemanticString<CredentialUsername>.Create("alice"),
    Password = SemanticString<CredentialPassword>.Create("hunter2"),
});

if (cache.TryGet(persona, out Credential? stored)
    && stored is CredentialWithUsernamePassword creds)
{
    Console.WriteLine($"Hello, {creds.Username}");
}

cache.Remove(persona);
```

### Pick your own service name

`CredentialStoreFactory.CreateDefault(serviceName)` scopes entries by a logical service name (defaults to `"ktsu.CredentialCache"`). If two applications share a host, pass per-app names so their keyring entries don't collide.

## Credential types

The library ships with three concrete `Credential` subclasses:

| Type | Use it for |
|------|-----------|
| `CredentialWithNothing` | Sentinel for "no credential required" |
| `CredentialWithToken` | Opaque bearer or API token |
| `CredentialWithUsernamePassword` | Classic username + password pair |

### Adding your own credential type

`Credential` is a polymorphic abstract class round-tripped through `System.Text.Json`. A subclass defined outside the library has to be registered once, at start-up, before a credential of that type is saved or loaded:

```csharp
// 1. Add the subclass.
public sealed class CredentialWithCertificate : Credential
{
    public string Thumbprint { get; init; } = "";
}

// 2. Register it. The discriminator is written into every stored credential of this type and
//    identifies it when one is read back, so keep it stable once credentials have been saved.
CredentialSerialization.RegisterDerivedType<CredentialWithCertificate>("MyApp.CredentialWithCertificate");

// 3. Optional: register a factory so TryCreate<T> works.
public sealed class CertificateFactory : ICredentialFactory<CredentialWithCertificate>
{
    public CredentialWithCertificate Create() => new();
}
cache.RegisterCredentialFactory(new CertificateFactory());
```

If a subclass uses `SemanticString<T>` properties, they round-trip through `ktsu.RoundTripStringJsonConverter` automatically.

`AddOrReplace` refuses a subclass that was never registered with a `CredentialStoreException` naming the type, and leaves the cache and the store unchanged. It does this for every store, `InMemoryCredentialStore` included, so a test that uses the in-memory store fails the same way production would. Calling `Save` on a store directly refuses it the same way, with the same exception and message, from the in-memory store and each platform store. So do `CredentialSerialization.Serialize` and `SerializeToString`, which means a custom store built on them refuses it too.

## Customising the backing store

`ICredentialStore` is a small CRUD interface (`TryLoad` / `Save` / `Remove`). Bring your own implementation when you need a different backend (HashiCorp Vault, an encrypted file, a test double):

```csharp
public sealed class MyCustomStore : ICredentialStore { /* ... */ }

ICredentialStore store = new MyCustomStore();
CredentialCache.ConfigureStore(store); // must be called before first Instance access
```

For unit tests, use the in-memory store and skip the singleton entirely:

```csharp
using CredentialCache cache = new(new InMemoryCredentialStore());
```

### Enumerating stored personas

`ICredentialStore` deliberately has no `EnumerateKeys` method, because macOS Keychain and libsecret require substantially more native marshalling for enumeration than the simple key-value ops. The optional `ISearchableCredentialStore` interface adds it, and only the Windows and in-memory stores implement it:

```csharp
if (cache.Store is ISearchableCredentialStore searchable)
{
    foreach (PersonaGUID key in searchable.EnumerateKeys())
    {
        // ...
    }
}
else
{
    // Track persona GUIDs yourself on macOS / Linux.
}
```

## Platform notes

- **Windows Credential Manager** caps the credential blob at 2560 bytes (`5 * 512`). The cap counts the serialized credential, which is UTF-8 JSON, so a non-ASCII character takes two to four bytes of it. Credentials larger than that throw `CredentialStoreException` &mdash; split or compress before storing.
- **Windows Credential Manager** stores each persona under the target `{serviceName}:{persona}`. A service name may contain `:` (`MyApp:Dev` is separate from `MyApp`), so a persona may not: `Save` refuses one with `ArgumentException`, and `TryLoad` and `Remove` report it as not found. Personas from `CreatePersonaGUID()` are GUIDs and never contain one.
- **Every store** refuses a persona or service name that contains a NUL character or a lone surrogate, with `ArgumentException`. The native APIs end a name at the first NUL and store U+FFFD for a lone surrogate, so `"alice\0mallory"` would otherwise read, overwrite and delete `"alice"`'s secret. `InMemoryCredentialStore` refuses the same names, so tests see what production would.
- **macOS** uses the user's default login keychain. The first access from an application prompts the user for permission, as with any keychain client.
- **Linux** requires `libsecret-1` plus an active Secret Service. Headless CI agents typically have neither &mdash; use `InMemoryCredentialStore` there, or set up `dbus-run-session` + `gnome-keyring-daemon` as the `cross-platform.yml` workflow does.
- All native calls happen on the thread the API is invoked from. The library's in-memory cache is thread-safe (`ConcurrentDictionary`); the native APIs themselves are documented as thread-safe by their respective platform owners, but blocking calls (especially libsecret) are not cheap &mdash; treat `Save` / `Remove` as I/O, not as cheap accessors.
- `AddOrReplace`, `Remove`, and the store-loading half of `TryGet` each update the cache *and* the store, so they hold a lock on the persona for the duration rather than relying on the dictionary alone. Concurrent calls for the same persona therefore run one at a time and the two always end up agreeing; concurrent calls for different personas are unaffected. Because that lock is held across a store call, a `Remove` and an `AddOrReplace` racing on one persona serialize at the speed of the native store &mdash; another reason to treat them as I/O.
- All three native stores handle plaintext on the same terms: every copy the library owns is a byte array or an unmanaged buffer that is overwritten with zeros before it is released, and no secret is ever routed through a managed `string`, which is immutable and so cannot be scrubbed at all. A credential you hold yourself is a different matter &mdash; anything you read out of `TryGet` is an ordinary object on the managed heap and its lifetime is yours.

## API summary

### `CredentialCache`

| Member | Description |
|--------|-------------|
| `CredentialCache(ICredentialStore store)` | Construct an instance with an explicit store. |
| `static Instance` | Process-wide singleton (lazy, thread-safe). |
| `Store` | The backing store passed to the constructor. |
| `static ConfigureStore(ICredentialStore)` | Override the singleton's store. Must precede first `Instance` access. |
| `static ResetSingletonForTesting()` | Dispose the singleton and clear configuration. Tests only. |
| `static CreatePersonaGUID()` | Allocates a new `PersonaGUID`. |
| `TryGet(persona, out cred)` | Memory-cache lookup with fall-through to the backing store. |
| `AddOrReplace(persona, cred)` | Persists eagerly through the store. |
| `Remove(persona)` | Deletes from both the in-memory cache and the store. |
| `RegisterCredentialFactory<T>(factory)` | Optional factory hook used by `TryCreate<T>`. |
| `TryCreate<T>(out cred)` | Constructs a credential via a registered factory. |
| `Dispose()` | Releases in-memory state. The OS store is left untouched. |

### `ICredentialStore`

| Member | Description |
|--------|-------------|
| `Name` | Diagnostic identifier (e.g. `"Windows Credential Manager"`, `"macOS Keychain"`, `"Linux libsecret (Secret Service)"`, `"InMemory"`). |
| `TryLoad(persona, out cred)` | Load a single credential. |
| `Save(persona, cred)` | Persist or overwrite a single credential. |
| `Remove(persona)` | Delete a single credential. |

### `ISearchableCredentialStore : ICredentialStore`

| Member | Description |
|--------|-------------|
| `EnumerateKeys()` | Enumerate every persona key currently persisted (Windows, in-memory). |

## Don't dispose the singleton

`CredentialCache.Instance` returns a process-wide singleton. Calling `Dispose()` on it (e.g. via `using var c = CredentialCache.Instance;`) puts the singleton in a disposed state and the next consumer in the process gets `ObjectDisposedException`. If you need disposal semantics, construct your own instance with `new CredentialCache(store)`.

## License

MIT &mdash; see [LICENSE.md](LICENSE.md).
