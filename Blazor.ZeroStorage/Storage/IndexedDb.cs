namespace Blazor.ZeroStorage.Storage;

using Microsoft.JSInterop;

/// <summary>An implementation of <see cref="IStorage"/> using JavaScript IndexedDB interop calls.</summary>
/// <param name="JS">The JavaScript runtime to use for interop calls.</param>
/// <param name="dbName">The name of the IndexedDB database to use for storage.</param>
/// <param name="version">The version of the IndexedDB database to use for storage. This should be incremented if the database schema changes.</param>
/// <param name="stores">The collection of object store names to use in the IndexedDB database.</param>
internal sealed class IndexedDb(IJSRuntime JS, string dbName, int version, ICollection<string> stores) : IStorage
{
	/// <summary>A lazy-initialized task that loads the JavaScript module and opens a IndexedDB connection.</summary>
	/// <remarks>An error thrown in either operation will be caught by the other methods and rethrown as a <see cref="IOException"/>.</remarks>
	private readonly Lazy<Task<IJSObjectReference>> _moduleTask = new(async () =>
	{
		var module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Blazor.ZeroStorage/indexedDb.js");
		await module.InvokeVoidAsync("open", dbName, version, stores);
		return module;
	});

	/// <inheritdoc />
	public async Task SetAsync<T>(string partition, string key, T record, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			await module.InvokeVoidAsync("put", cancellationToken, dbName, partition, key, record);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new IOException("An error occurred during storage insertion or update.", ex);
		}
	}

	/// <inheritdoc />
	public async Task<T?> GetAsync<T>(string partition, string key, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			return await module.InvokeAsync<T?>("get", cancellationToken, dbName, partition, key);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new IOException("An error occurred during storage retrieval.", ex);
		}
	}

	/// <inheritdoc />
	public async Task DeleteAsync(string partition, string key, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			await module.InvokeVoidAsync("remove", cancellationToken, dbName, partition, key);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new IOException("An error occurred during storage deletion.", ex);
		}
	}

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (_moduleTask.IsValueCreated)
		{
			var module = await _moduleTask.Value;
			await module.InvokeVoidAsync("close", dbName);
			await module.DisposeAsync();
		}
	}
}