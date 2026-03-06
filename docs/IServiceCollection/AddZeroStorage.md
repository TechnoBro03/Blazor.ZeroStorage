# IServiceCollectionExtensions.AddZeroStorage

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [IServiceCollectionExtensions.cs](/Blazor.ZeroStorage/IServiceCollectionExtensions.cs)

Registers ZeroStorage services with the default services.

```csharp
public static IServiceCollection AddZeroStorage(this IServiceCollection services)
```

## Parameters

**services** [IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)\
The service collection to add the services to.

## Returns

[IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)\
The service collection with the services added.

## Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)\
The **services** parameter is null.

## Examples

```csharp
using Blazor.ZeroStorage;

public class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebAssemblyHostBuilder.CreateDefault(args);
		builder.RootComponents.Add<App>("#app");
		builder.RootComponents.Add<HeadOutlet>("head::after");

		builder.Services.AddZeroStorage();

		await builder.Build().RunAsync();
	}
}
```