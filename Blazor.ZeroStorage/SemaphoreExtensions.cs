namespace Blazor.ZeroStorage;

/// <summary>A disposable wrapper for <see cref="SemaphoreSlim"/> that releases the semaphore when disposed.</summary>
/// <param name="semaphore">The semaphore to wrap.</param>
internal readonly struct DisposableSemaphore(SemaphoreSlim semaphore) : IDisposable
{
	/// <inheritdoc />
	public void Dispose() => semaphore.Release();
}

/// <summary>
/// 	Extension methods for <see cref="SemaphoreSlim"/> to acquire a lock that is automatically released when disposed.
/// </summary>
internal static class SemaphoreExtensions
{
	/// <summary>
	/// 	Asynchronously acquires the semaphore and returns a <see cref="DisposableSemaphore"/> that will release it when disposed.
	/// </summary>
	/// <param name="semaphore">The semaphore to acquire.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>A <see cref="DisposableSemaphore"/> that will release the semaphore when disposed.</returns>
	public static async Task<DisposableSemaphore> LockAsync(this SemaphoreSlim semaphore, CancellationToken cancellationToken = default)
	{
		await semaphore.WaitAsync(cancellationToken);
		return new DisposableSemaphore(semaphore);
	}
}