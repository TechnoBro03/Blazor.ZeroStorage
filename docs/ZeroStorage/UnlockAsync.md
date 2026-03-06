# ZeroStorage.UnlockAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Unlocks ZeroStorage by retrieving a passkey and deriving the encryption key.

```csharp
public Task<bool> UnlockAsync(bool autofill = false, CancellationToken cancellationToken = default)
```

## Parameters

**autofill** [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean?view=net-10.0)\
Whether to allow the browser to autofill a passkey when using an input field with `autocomplete="username webauthn"`.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1?view=net-10.0)<[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean?view=net-10.0)>\
A task that will complete with the result of `true` if the operation completed successfully, or `false` if the operation was cancelled.

## Exceptions

[InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception?view=net-10.0)\
An error occurred during the passkey retrieval or key derivation process.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).

## Remarks

This will prompt the user to select and unlock a passkey.\
The derived encryption key will be stored in memory and used for all subsequent operations until ZeroStroage is locked.

When **autofill** is enabled, this call will wait until the user interacts with an appropriate input field or until the operation is cancelled.