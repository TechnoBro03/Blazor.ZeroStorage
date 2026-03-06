namespace Blazor.ZeroStorage.Cryptography;

using System.Security.Cryptography;
using System.Text;

/// <summary>Provides basic cryptographic operations using the Web Crypto API.</summary>
internal interface ICryptography : IAsyncDisposable
{
	/// <summary>Encrypts the given data using the provided key.</summary>
	/// <param name="data">The data to encrypt.</param>
	/// <param name="key">The key to use for encryption.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>The encrypted data.</returns>
	/// <exception cref="CryptographicException">An error occurs during encryption.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<byte[]> EncryptAsync(byte[] data, byte[] key, CancellationToken cancellationToken = default);

	/// <summary>Decrypts the given encrypted data using the provided key.</summary>
	/// <param name="data">The encrypted data to decrypt.</param>
	/// <param name="key">The key to use for decryption.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>The decrypted data.</returns>
	/// <exception cref="CryptographicException">An error occurs during decryption.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<byte[]> DecryptAsync(byte[] data, byte[] key, CancellationToken cancellationToken = default);

	/// <summary>Gets the HMAC-SHA256 hash of the given key and value.</summary>
	/// <param name="key">The key to use for hashing.</param>
	/// <param name="value">The value to use for hashing.</param>
	/// <returns>The HMAC-SHA256 hash of the key and value.</returns>
	/// <exception cref="ArgumentNullException">Thrown if the key is null.</exception>
	/// <exception cref="ArgumentException">Thrown if the value is null or empty.</exception>
	public static byte[] GetHmac(byte[] key, string value)
	{
		ArgumentNullException.ThrowIfNull(key);
		ArgumentException.ThrowIfNullOrEmpty(value);

		var valueBytes = Encoding.UTF8.GetBytes(value);
		return HMACSHA256.HashData(key, valueBytes);
	}

	/// <summary>Gets the HKDF-SHA256 derived key for the given key and value.</summary>
	/// <param name="key">The key to use for deriving the key.</param>
	/// <param name="value">The value to use for deriving the key.</param>
	/// <returns>The HKDF-SHA256 derived key for the given key and value.</returns>
	/// <exception cref="ArgumentNullException">Thrown if the key is null.</exception>
	/// <exception cref="ArgumentException">Thrown if the value is null or empty.</exception>
	public static byte[] GetHkdf(byte[] key, string value)
	{
		ArgumentNullException.ThrowIfNull(key);
		ArgumentException.ThrowIfNullOrEmpty(value);

		var valueBytes = Encoding.UTF8.GetBytes(value);
		return HKDF.DeriveKey(HashAlgorithmName.SHA256, key, 32, info: valueBytes);
	}

	/// <summary>Pads the given value to a uniform size using zero padding.</summary>
	/// <param name="value">The value to pad.</param>
	/// <param name="size">The uniform size to pad the value to.</param>
	/// <returns>The padded value.</returns>
	/// <exception cref="ArgumentException">The value is larger than the specified size.</exception>
	public static byte[] Pad(byte[] value, int size)
	{
		if (value.Length > size)
			throw new ArgumentException($"Value size {value.Length} exceeds the specified size of {size}.", nameof(value));

		byte[] padded = new byte[sizeof(int) + size];
		BitConverter.TryWriteBytes(padded, value.Length);
		Array.Copy(value, 0, padded, sizeof(int), value.Length);
		return padded;
	}

	/// <summary>Unpads the given padded value to retrieve the original value.</summary>
	/// <param name="value">The padded value to unpad.</param>
	/// <returns>The original unpadded value.</returns>
	/// <exception cref="ArgumentException">The padded value is too short to contain length information or if the original length is invalid.</exception>
	public static byte[] Unpad(byte[] value)
	{
		if (value.Length < sizeof(int))
			throw new ArgumentException("Padded value is too short to contain length information.", nameof(value));

		int originalLength = BitConverter.ToInt32(value, 0);
		if ((uint)originalLength > value.Length - sizeof(int))
			throw new ArgumentException("Invalid original length in padded value.", nameof(value));

		byte[] unpadded = new byte[originalLength];
		Array.Copy(value, sizeof(int), unpadded, 0, originalLength);
		return unpadded;
	}
}
