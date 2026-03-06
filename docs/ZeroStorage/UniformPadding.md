# ZeroStorage.UniformPadding Property

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Gets or sets the uniform padding size to use for all stored values.

```csharp
public int UniformPadding { get; set; }
```

## Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32?view=net-10.0)\
The uniform padding size to use for all stored values.

## Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception?view=net-10.0)\
Thrown when the padding size is set to a value less than 0.

## Remarks

When set to a value greater than 0, all stored values will be padded to the set uniform size. This can help obscure the true size of stored values and provide better security against size-based attacks. However, it will also increase storage usage and may impact performance.

Storing values larger than the uniform padding size will throw an [ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception?view=net-10.0) when attempting to store the value.