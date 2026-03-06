# ZeroStorage.GetAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Retrieves a value associated with the specified key.

```csharp
public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
```

## Type Parameters

**T**\
The type of the value to retrieve. This can be any type that is serializable by [JsonSerializer](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializer?view=net-10.0).

## Parameters

**key** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)\
The key associated with the value to retrieve.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1?view=net-10.0)\<T?>\
A task that completes with the retrieved value associated with the specified key, or null if no value is associated with the key.

## Exceptions

[UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception?view=net-10.0)\
ZeroStorage is locked.

[ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception?view=net-10.0)\
The value's size exceeds the specified uniform padding size.

[IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception?view=net-10.0)\
An error occurred while retrieving the value.

[CryptographicException](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicexception?view=net-10.0)\
An error occurred during decryption.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).