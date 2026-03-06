# ZeroStorage.SetAsync

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Stores a value associated with the specified key.

```csharp
public Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default)
```

## Type Parameters

**T**\
The type of the value to set. This can be any type that is serializable by [JsonSerializer](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializer?view=net-10.0).

## Parameters

**key** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)\
The key to associate with the value.

**value** T\
The value to set for the specified key.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task?view=net-10.0)\
A task that will complete when the value has been set for the specified key.

## Exceptions

[UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception?view=net-10.0)\
ZeroStorage is locked.

[IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception?view=net-10.0)\
An error occurred while storing the value.

[CryptographicException](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicexception?view=net-10.0)\
An error occurred during encryption.

[ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception?view=net-10.0)\
The size of the value exceeds the specified uniform padding size.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).