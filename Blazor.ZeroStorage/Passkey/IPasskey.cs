namespace Blazor.ZeroStorage.Passkey;

using System.Security.Authentication;

/// <summary>Provides methods for creating and retrieving passkey credentials.</summary>
internal interface IPasskey : IAsyncDisposable
{
	/// <summary>Creates a new passkey credential with the given name.</summary>
	/// <param name="name">The name of the credential to create.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>The ID of the created passkey, or <c>null</c> if creation was cancelled.</returns>
	/// <exception cref="InvalidOperationException">An error occurs during passkey creation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<string?> CreateAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>Gets a derived key from a registered passkey.</summary>
	/// <param name="stableSalt">The stable salt to use for deriving the key.</param>
	/// <param name="autofill">Whether to use conditional mediation for the credential request.</param>
	/// <param name="cancellationToken">The CancellationToken token to observe.</param>
	/// <returns>The derived key, or <c>null</c> if the operation was cancelled.</returns>
	/// <exception cref="InvalidOperationException">An error occurs during passkey retrieval or key derivation.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<byte[]?> GetAsync(byte[] stableSalt, bool autofill = false, CancellationToken cancellationToken = default);
}
