// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CredentialCache.Test;

using ktsu.CredentialCache.Storage;

/// <summary>
/// An <see cref="ICredentialStore"/> whose first <see cref="TryLoad"/> or <see cref="Save"/>
/// parks until <see cref="Release"/>, so a test can call <see cref="CredentialCache.Dispose"/>
/// while a cache operation is inside the store.
/// </summary>
internal sealed class GateCredentialStore : ICredentialStore, IDisposable
{
	private readonly InMemoryCredentialStore _inner = new();
	private readonly ManualResetEventSlim _release = new(false);
	private int _parked;

	/// <inheritdoc/>
	public string Name => "Gate";

	/// <summary>
	/// Gets an event signalled once a thread is parked inside the store.
	/// </summary>
	public ManualResetEventSlim Entered { get; } = new(false);

	/// <summary>
	/// Lets the parked call continue.
	/// </summary>
	public void Release() => _release.Set();

	/// <summary>
	/// Writes <paramref name="credential"/> to the backing store without parking.
	/// </summary>
	public void Seed(PersonaGUID persona, Credential credential) => _inner.Save(persona, credential);

	/// <inheritdoc/>
	public bool TryLoad(PersonaGUID persona, out Credential? credential)
	{
		Park();
		return _inner.TryLoad(persona, out credential);
	}

	/// <inheritdoc/>
	public void Save(PersonaGUID persona, Credential credential)
	{
		Park();
		_inner.Save(persona, credential);
	}

	/// <inheritdoc/>
	public bool Remove(PersonaGUID persona) => _inner.Remove(persona);

	private void Park()
	{
		if (Interlocked.Increment(ref _parked) == 1)
		{
			Entered.Set();
			// Bounded, so a regression that deadlocks fails the test instead of hanging it.
			_release.Wait(TimeSpan.FromSeconds(30));
		}
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		Entered.Dispose();
		_release.Dispose();
	}
}

[TestClass]
public class DisposeRaceTests
{
	private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

	[TestMethod]
	[DataRow(true, DisplayName = "TryGet loading from the store")]
	[DataRow(false, DisplayName = "AddOrReplace saving to the store")]
	public void DisposeDuringAStoreCallLeavesTheCacheEmpty(bool tryGet)
	{
		using GateCredentialStore store = new();
		using CredentialCache cache = new(store);
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();
		if (tryGet)
		{
			store.Seed(persona, new CredentialWithNothing());
		}

		Task operation = Task.Run(() =>
		{
			if (tryGet)
			{
				cache.TryGet(persona, out _);
			}
			else
			{
				cache.AddOrReplace(persona, new CredentialWithNothing());
			}
		});
		Assert.IsTrue(store.Entered.Wait(Timeout), "The operation never reached the store.");

		Task disposal = Task.Run(cache.Dispose);

		// Dispose has begun once the cache refuses new calls. Release the store only then,
		// so the parked operation finishes after Dispose has started.
		Assert.IsTrue(
			SpinWait.SpinUntil(() => IsDisposed(cache), Timeout),
			"Dispose never marked the cache disposed.");
		store.Release();

		Assert.IsTrue(Task.WaitAll([operation, disposal], Timeout), "The operation and Dispose did not both finish.");
		Assert.AreEqual(
			0,
			cache.CachedCredentialCount,
			"A disposed cache must hold no credential, but the operation that was inside the store "
			+ "when Dispose ran put one back.");
	}

	[TestMethod]
	public void DisposeWaitsForAStoreCallAlreadyInProgress()
	{
		using GateCredentialStore store = new();
		using CredentialCache cache = new(store);
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();

		Task operation = Task.Run(() => cache.AddOrReplace(persona, new CredentialWithNothing()));
		Assert.IsTrue(store.Entered.Wait(Timeout), "The operation never reached the store.");

		Task disposal = Task.Run(cache.Dispose);
		Assert.IsFalse(
			disposal.Wait(TimeSpan.FromMilliseconds(200)),
			"Dispose returned while a store call was still in progress.");

		store.Release();
		Assert.IsTrue(Task.WaitAll([operation, disposal], Timeout), "The operation and Dispose did not both finish.");
		Assert.AreEqual(0, cache.CachedCredentialCount);
	}

	[TestMethod]
	public void CallsAfterDisposeThrow()
	{
		using GateCredentialStore store = new();
		CredentialCache cache = new(store);
		PersonaGUID persona = CredentialCache.CreatePersonaGUID();
		cache.Dispose();
		cache.Dispose();

		Assert.ThrowsExactly<ObjectDisposedException>(() => cache.TryGet(persona, out _));
		Assert.ThrowsExactly<ObjectDisposedException>(() => cache.AddOrReplace(persona, new CredentialWithNothing()));
		Assert.ThrowsExactly<ObjectDisposedException>(() => cache.Remove(persona));
	}

	private static bool IsDisposed(CredentialCache cache)
	{
		try
		{
			cache.UnregisterCredentialFactory<CredentialWithNothing>();
			return false;
		}
		catch (ObjectDisposedException)
		{
			return true;
		}
	}
}
