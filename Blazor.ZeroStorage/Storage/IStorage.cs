namespace Blazor.ZeroStorage.Storage;

/// <summary>Provides methods for storing and retrieving data.</summary>
internal interface IStorage : IAsyncDisposable
{
	/// <summary>Inserts or updates a record at the specified partition and key with the provided record.</summary>
	/// <typeparam name="T">The type of the record to store. This type should be serializable to JSON.</typeparam>
	/// <param name="partition">The partition or object store name to use for the record.</param>
	/// <param name="key">The key to use for storing the record in the database.</param>
	/// <param name="record">The record to store in the database.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that will complete when the value has been set for the specified key.</returns>
	/// <exception cref="IOException">An error occurs during the storage operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task SetAsync<T>(string partition, string key, T record, CancellationToken cancellationToken = default);

	/// <summary>Retrieves a record from the specified partition and key.</summary>
	/// <typeparam name="T">The type of the record to retrieve. This type should be serializable to JSON.</typeparam>
	/// <param name="partition">The partition or object store name to use for the record.</param>
	/// <param name="key">The key of the record to retrieve.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that completes with the retrieved value associated with the specified key, or null if no value is associated with the key.</returns>
	/// <exception cref="IOException">An error occurs during the storage operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<T?> GetAsync<T>(string partition, string key, CancellationToken cancellationToken = default);

	/// <summary>Deletes a record from the specified partition and key.</summary>
	/// <param name="partition">The partition or object store name to use for the record.</param>
	/// <param name="key">The key of the record to delete.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that will complete when the value associated with the specified key has been deleted.</returns>
	/// <exception cref="IOException">An error occurs during the storage operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task DeleteAsync(string partition, string key, CancellationToken cancellationToken = default);
}
