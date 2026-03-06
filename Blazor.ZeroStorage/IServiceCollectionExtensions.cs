namespace Blazor.ZeroStorage;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

using Blazor.ZeroStorage.Cryptography;
using Blazor.ZeroStorage.Passkey;
using Blazor.ZeroStorage.Storage;

/// <summary>Extension methods for adding ZeroStorage services to the service collection.</summary>
public static class IServiceCollectionExtensions
{
	/// <summary>Adds ZeroStorage services to the service collection.</summary>
	/// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
	/// <returns>The <see cref="IServiceCollection"/> with the ZeroStorage services added.</returns>
	public static IServiceCollection AddZeroStorage(this IServiceCollection services)
	{
		services.AddScoped<ICryptography, WebCrypto>();
		services.AddScoped<IPasskey, WebAuthn>();

		services.AddScoped<IStorage, IndexedDb>(sp =>
		{
			var js = sp.GetRequiredService<IJSRuntime>();
			return new IndexedDb(js, ZeroStorage.DbName, ZeroStorage.DbVersion, [ZeroStorage.DbStore]);
		});

		services.AddScoped(sp =>
		{
			var crypto = sp.GetRequiredService<ICryptography>();
			var passkey = sp.GetRequiredService<IPasskey>();
			var storage = sp.GetRequiredService<IStorage>();
			return new ZeroStorage(storage, crypto, passkey);
		});

		return services;
	}
}