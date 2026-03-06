# ZeroStorage.CreateAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Creates a new passkey with the specified name.

```csharp
public Task<bool> CreateAsync(string name, CancellationToken cancellationToken = default)
```

## Parameters

**name** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)\
The name to associate with the new passkey.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean?view=net-10.0)\
A task that will complete with a result of `true` if the operation completed successfully, or `false` if the operation was cancelled.

## Exceptions

[InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception?view=net-10.0)\
An error occurred during the passkey creation process.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).

## Remarks

This will immediately prompt the user to create a new passkey.\
Passkeys created with the same name will create unique credentials, so there is no risk of overwriting existing passkeys by using the same name.
