namespace Blazor.ZeroStorage.Cryptography;

using System.Security.Cryptography;
using Microsoft.JSInterop;

/// <summary>An implementation of <see cref="ICryptography"/> using JavaScript Crypto interop calls.</summary>
/// <param name="JS">The JavaScript runtime to use for interop calls.</param>
internal sealed class WebCrypto(IJSRuntime JS) : ICryptography
{
	/// <summary>A lazy-initialized task that loads the JavaScript module.</summary>
	private readonly Lazy<Task<IJSObjectReference>> _moduleTask = new(() =>
		JS.InvokeAsync<IJSObjectReference>("import", "./_content/Blazor.ZeroStorage/webCrypto.js").AsTask());

	/// <inheritdoc />
	/// <remarks>
	/// 	Uses AES-GCM with a 12-byte random IV for encryption and decryption.
	/// 	The encrypted data format is [IV][Cipher text], where the IV is prefixed to the cipher text for use in decryption.
	/// </remarks>
	public async Task<byte[]> EncryptAsync(byte[] data, byte[] key, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			return await module.InvokeAsync<byte[]>("encrypt", cancellationToken, data, key);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new CryptographicException("An error occurred during encryption.", ex);
		}
	}

	/// <inheritdoc />
	/// <remarks>
	/// 	Expects the encrypted data format to be [IV][Cipher text], where the IV is prefixed to the cipher text.
	/// 	The method extracts the IV and cipher text, then uses AES-GCM for decryption.
	/// </remarks>
	public async Task<byte[]> DecryptAsync(byte[] data, byte[] key, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			return await module.InvokeAsync<byte[]>("decrypt", cancellationToken, data, key);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new CryptographicException("An error occurred during decryption.", ex);
		}
	}

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (_moduleTask.IsValueCreated)
		{
			var module = await _moduleTask.Value;
			await module.DisposeAsync();
		}
	}
}