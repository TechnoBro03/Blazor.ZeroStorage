# Convert.FromBase58String Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ConvertExtensions.cs](/Blazor.ZeroStorage/ConvertExtensions.cs)

Converts a [Base58](https://en.wikipedia.org/wiki/Base58) string to a byte array.

```csharp
public static byte[] FromBase58String(string value)
```

## Parameters

**value** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)\
The [Base58](https://en.wikipedia.org/wiki/Base58) string to convert.

## Returns

[Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte)[]\
The byte array represented by the [Base58](https://en.wikipedia.org/wiki/Base58) string.

## Exceptions

[FormatException](https://learn.microsoft.com/en-us/dotnet/api/system.formatexception)\
The **value** parameter is not a valid [Base58](https://en.wikipedia.org/wiki/Base58) string.

## Examples

```csharp
using Blazor.ZeroStorage;

public class Example
{
	public static void Main()
	{
		string base58 = "72k1xXWG59fYdzSNoA";
		byte[] utf8 = Convert.FromBase58String(base58);

		string result = System.Text.Encoding.UTF8.GetString(utf8);
		Console.WriteLine(result);

		// Output:
		// Hello, World!
	}
}
```