# Convert.ToBase58String Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ConvertExtensions.cs](/Blazor.ZeroStorage/ConvertExtensions.cs)

Converts a byte array to a [Base58](https://en.wikipedia.org/wiki/Base58) string.

```csharp
public static string ToBase58String(byte[] value)
```

## Parameters

**value** [Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte)[]\
The byte array to convert.

## Returns

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)\
The [Base58](https://en.wikipedia.org/wiki/Base58) string representation of the byte array.

## Examples

```csharp
using Blazor.ZeroStorage;

public class Example
{
	public static void Main()
	{
		string value = "Hello, World!";
		byte[] utf8 = System.Text.Encoding.UTF8.GetBytes(value);

		string base58 = Convert.ToBase58String(utf8);
		Console.WriteLine(base58);

		// Output:
		// 72k1xXWG59fYdzSNoA
	}
}
```