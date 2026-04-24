namespace Blazor.ZeroStorage;

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;

using Blazor.ZeroStorage.Storage;
using Blazor.ZeroStorage.Cryptography;
using Blazor.ZeroStorage.Passkey;
using System.Security.Cryptography;

/// <summary>A secure, zero-storage, zero-knowledge encrypted storage solution for Blazor applications.</summary>
public sealed class ZeroStorage : IDisposable, IAsyncDisposable
{
	#region Constructors
	/// <summary>Initializes a new instance of the <see cref="ZeroStorage"/> class with the specified dependencies.</summary>
	/// <param name="storage">The storage instance to use.</param>
	/// <param name="crypto">The cryptography instance to use.</param>
	/// <param name="passkey">The passkey instance to use.</param>
	internal ZeroStorage(IStorage storage, ICryptography crypto, IPasskey passkey)
	{
		_storage = storage;
		_crypto = crypto;
		_passkey = passkey;
	}
	#endregion Constructors

	#region Methods
	/// <summary>Creates a new passkey with the specified name.</summary>
	/// <param name="name">The name to associate with the new passkey.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <remarks>
	/// 	This will immediately prompt the user to create a new passkey.
	/// 	Passkeys created with the same name will create unique credentials, so there is no risk of overwriting existing passkeys by using the same name.
	/// </remarks>
	/// <returns>A task that will complete with a result of `true` if the operation completed successfully, or `false` if the operation was cancelled.</returns>
	/// <exception cref="InvalidOperationException">An error occurred during the passkey creation process.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task<bool> CreateAsync(string name, CancellationToken cancellationToken = default)
	{
		string? id = await _passkey.CreateAsync(name, cancellationToken);
		return id is not null;
	}

	/// <summary>Unlocks ZeroStorage by retrieving a passkey and deriving the encryption key.</summary>
	/// <param name="autofill">Whether to allow the browser to autofill a passkey when using an input field with <c>autocomplete="username webauthn"</c>.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <remarks>
	/// 	This will prompt the user to select and unlock a passkey credential using the WebAuthn API.
	/// 	The derived encryption key will be stored in memory and used for all subsequent operations until the ZeroStorage is locked.
	/// 	When autofill is enabled, this call will wait until the user interacts with an appropriate input field or
	/// 	until the operation is cancelled.
	/// </remarks>
	/// <returns>A task that will complete with the result of `true` if the operation completed successfully, or `false` if the operation was cancelled.</returns>
	/// <exception cref="InvalidOperationException">An error occurred during the passkey retrieval process.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task<bool> UnlockAsync(bool autofill = false, CancellationToken cancellationToken = default)
	{
		// Call this outside of the lock to allow the operation to be aborted correctly.
		var key = await _passkey.GetAsync(StableSalt, autofill, cancellationToken);

		using var _ = await _lock.LockAsync(cancellationToken);
		Key = key;
		return IsUnlocked;
	}

	/// <summary>Locks ZeroStorage by clearing the derived encryption key from memory.</summary>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <remarks>
	/// 	After calling this method, ZeroStorage will be locked and the derived encryption key will be cleared from memory.
	/// 	Any subsequent operations that require the encryption key will throw an <see cref="UnauthorizedAccessException"/> until unlocked again.
	/// </remarks>
	/// <returns>A task that will complete when ZeroStorage has been locked.</returns>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task LockAsync(CancellationToken cancellationToken = default)
	{
		using var _ = await _lock.LockAsync(cancellationToken);
		Key = null;
	}

	/// <summary>Exports the current recovery key for ZeroStorage as a Base58-encoded string.</summary>
	/// <returns>A task that will complete with the Base58-encoded recovery key.</returns>
	/// <exception cref="UnauthorizedAccessException">ZeroStorage is locked.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task<string> ExportRecoveryKeyAsync(CancellationToken cancellationToken = default)
	{
		using var _ = await _lock.LockAsync(cancellationToken);
		if (!IsUnlocked) throw new UnauthorizedAccessException("ZeroStorage is locked.");

		return Convert.ToBase58String(Key);
	}

	/// <summary>Imports a Base58-encoded recovery key to unlock ZeroStorage.</summary>
	/// <param name="recoveryKey">The Base58-encoded recovery key to use.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <remarks>
	/// 	This method only verifies the provided recovery key format and does <b>NOT</b> check the validity of the key.
	/// 	If a correctly formatted key is provided, but it does not match any previously generated key, ZeroStorage will
	/// 	unlock successfully and all operations will function, but no previous data will be accessible.
	/// </remarks>
	/// <returns>A task that will complete when ZeroStorage has been unlocked.</returns>
	/// <exception cref="FormatException">The provided recovery key is not in the correct Base58 format.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task ImportRecoveryKeyAsync(string recoveryKey, CancellationToken cancellationToken = default)
	{
		var key = Convert.FromBase58String(recoveryKey);
		if (key.Length != 32) throw new FormatException("Invalid recovery key format.");

		using var _ = await _lock.LockAsync(cancellationToken);
		Key = key;
	}

	/// <summary>Stores a value associated with the specified key.</summary>
	/// <param name="key">The key to associate with the stored value.</param>
	/// <param name="value">The value to store. This value will be serialized to JSON and encrypted before being stored.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that will complete when the value has been set for the specified key.</returns>
	/// <exception cref="UnauthorizedAccessException">ZeroStorage is locked.</exception>
	/// <exception cref="ArgumentException">The values size exceeds the specified uniform padding size.</exception>
	/// <exception cref="IOException">An error occurred in the storage operation.</exception>
	/// <exception cref="CryptographicException">An error occurred in the cryptography operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default)
	{
		using var _ = await _lock.LockAsync(cancellationToken);
		if (!IsUnlocked) throw new UnauthorizedAccessException("ZeroStorage is locked.");

		var valueBytes = JsonSerializer.SerializeToUtf8Bytes(value);
		var padded = UniformPadding > 0 ? ICryptography.Pad(valueBytes, UniformPadding) : valueBytes;

		var itemKey = ICryptography.GetHkdf(Key, key);
		valueBytes = await _crypto.EncryptAsync(padded, itemKey, cancellationToken);

		var hashedKey = Convert.ToBase64String(ICryptography.GetHmac(Key, key));
		await _storage.SetAsync(DbStore, hashedKey, valueBytes, cancellationToken);
	}

	/// <summary>Retrieves a value associated with the specified key.</summary>
	/// <param name="key">The key associated with the value to retrieve.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that completes with the retrieved value associated with the specified key, or null if no value is associated with the key.</returns>
	/// <exception cref="UnauthorizedAccessException">ZeroStorage is locked.</exception>
	/// <exception cref="ArgumentException">The values size exceeds the specified uniform padding size.</exception>
	/// <exception cref="IOException">An error occurred in the storage operation.</exception>
	/// <exception cref="CryptographicException">An error occurred in the cryptography operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
	{
		using var _ = await _lock.LockAsync(cancellationToken);
		if (!IsUnlocked) throw new UnauthorizedAccessException("ZeroStorage is locked.");

		string hashedKey = Convert.ToBase64String(ICryptography.GetHmac(Key, key));
		var bytes = await _storage.GetAsync<byte[]>(DbStore, hashedKey, cancellationToken);
		if (bytes is null) return default;

		var itemKey = ICryptography.GetHkdf(Key, key);
		bytes = await _crypto.DecryptAsync(bytes, itemKey, cancellationToken);

		var unpadded = UniformPadding > 0 ? ICryptography.Unpad(bytes) : bytes;
		return JsonSerializer.Deserialize<T>(unpadded);
	}

	/// <summary>Deletes the value associated with the specified key.</summary>
	/// <param name="key">The key associated with the value to delete.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>A task that completes when the value associated with the specified key has been deleted.</returns>
	/// <exception cref="UnauthorizedAccessException">ZeroStorage is locked.</exception>
	/// <exception cref="IOException">An error occurred in the storage operation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
	{
		using var _ = await _lock.LockAsync(cancellationToken);
		if (!IsUnlocked) throw new UnauthorizedAccessException("ZeroStorage is locked.");

		string hashedKey = Convert.ToBase64String(ICryptography.GetHmac(Key, key));
		await _storage.DeleteAsync(DbStore, hashedKey, cancellationToken);
	}

	private int _disposed;

	/// <inheritdoc />
	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
		Key = null;
		_lock?.Dispose();
	}

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0) return;

		try
		{
			if (_crypto is not null) await _crypto.DisposeAsync().ConfigureAwait(false);
			if (_storage is not null) await _storage.DisposeAsync().ConfigureAwait(false);
			if (_passkey is not null) await _passkey.DisposeAsync().ConfigureAwait(false);
		}
		finally
		{
			Key = null;
			_lock.Dispose();
		}
	}
	#endregion Methods

	#region Properties
	/// <summary>Indicates whether ZeroStorage is currently unlocked.</summary>
	/// <returns><c>true</c> if ZeroStorage is currently unlocked; otherwise, <c>false</c>.</returns>
	[MemberNotNullWhen(true, nameof(Key))]
	public bool IsUnlocked => Key is not null;

	/// <summary>Gets or sets the uniform padding size to use for all stored values.</summary>
	/// <remarks>
	/// 	When set to a value greater than 0, all stored values will be padded to the set uniform size.
	/// 	This can help obscure the true size of stored values and provide better security against size-based attacks.
	/// 	However, it will also increase storage usage and may impact performance.
	/// 	Storing a value larger than the specified uniform padding size will throw an <see cref="ArgumentException"/>.
	/// </remarks>
	/// <exception cref="ArgumentOutOfRangeException">The uniform padding size cannot be negative.</exception>
	public int UniformPadding
	{
		get;
		set
		{
			ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(UniformPadding));
			field = value;
		}
	}

	/// <summary>Gets or sets the current encryption key.</summary>
	private byte[]? Key
	{
		get;
		set
		{
			bool stateChanged = (field is null) != (value is null);
			field = value;
			if (stateChanged) _ = Task.Run(() => OnStateChanged?.Invoke());
		}
	}
	#endregion Properties

	#region Events
	/// <summary>An event that is triggered whenever the lock state changes (locked/unlocked).</summary>
	public event Action? OnStateChanged;
	#endregion Events

	/// <summary>A semaphore used to synchronize access to internal state.</summary>
	private readonly SemaphoreSlim _lock = new(1, 1);

	#region Services
	/// <summary>The injected <see cref="ICryptography"/> instance.</summary>
	private readonly ICryptography _crypto;

	/// <summary>The injected <see cref="IPasskey"/> instance.</summary>
	private readonly IPasskey _passkey;

	/// <summary>The inject <see cref="IStorage"/> instance.</summary>
	private readonly IStorage _storage;
	#endregion Services

	#region Constants
	/// <summary>Internal constant for the database name used in storage operations.</summary>
	internal const string DbName = "ZeroStorageDb";

	/// <summary>Internal constant for the database version used in storage operations.</summary>
	internal const int DbVersion = 1;

	/// <summary>Internal constant for the object store name used in storage operations.</summary>
	internal const string DbStore = "Store";

	/// <summary>Internal constant for the stable salt used in passkey operations.</summary>
	private static readonly byte[] StableSalt = Encoding.UTF8.GetBytes("Blazor.ZeroStorage.StableSalt");
	#endregion Constants
}
