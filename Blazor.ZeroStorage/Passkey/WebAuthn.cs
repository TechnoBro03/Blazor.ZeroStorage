namespace Blazor.ZeroStorage.Passkey;

using System.Security.Authentication;
using Microsoft.JSInterop;

/// <summary>An implementation of <see cref="IPasskey"/> using JavaScript WebAuthn interop calls.</summary>
/// <param name="JS">The JavaScript runtime to use for interop calls.</param>
internal sealed class WebAuthn(IJSRuntime JS) : IPasskey
{
	/// <summary>A lazy-initialized task that loads the JavaScript module.</summary>
	private readonly Lazy<Task<IJSObjectReference>> _moduleTask = new(() =>
		JS.InvokeAsync<IJSObjectReference>("import", "./_content/Blazor.ZeroStorage/webAuthn.js").AsTask());

	/// <inheritdoc />
	/// <remarks>
	/// 	Uses the Web Authentication API (WebAuthn) to create and retrieve passkey credentials.
	/// 	The created passkey credentials are stored in the browser and can be used for authentication and key derivation.
	/// 	The GetAsync method can use conditional mediation to allow for autofill in supported browsers.
	/// </remarks>
	public async Task<string?> CreateAsync(string name, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			return await module.InvokeAsync<string?>("create", cancellationToken, name);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new InvalidOperationException("An error occurred during passkey creation.", ex);
		}
	}

	/// <inheritdoc />
	/// <remarks>
	/// 	Uses the Web Authentication API (WebAuthn) to retrieve a passkey credential and derive a 256-bit key from
	/// 	it using the provided stable salt.
	/// </remarks>
	public async Task<byte[]?> GetAsync(byte[] stableSalt, bool autofill = false, CancellationToken cancellationToken = default)
	{
		try
		{
			var module = await _moduleTask.Value;
			string mediation = autofill ? "conditional" : "required";
			return await module.InvokeAsync<byte[]?>("get", cancellationToken, stableSalt, mediation);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new InvalidOperationException("An error occurred during passkey retrieval or key derivation.", ex);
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