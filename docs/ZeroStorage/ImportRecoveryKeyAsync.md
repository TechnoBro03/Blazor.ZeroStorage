# ZeroStorage.ImportRecoveryKeyAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Imports a Base58-encoded recovery key to unlock ZeroStorage.

```csharp
public Task ImportRecoveryKeyAsync(string recoveryKey, CancellationToken cancellationToken = default)
```

## Parameters

**recoveryKey** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)\
The Base58-encoded recovery key to use.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task?view=net-10.0)\
A task that will complete when ZeroStorage has been unlocked.

## Exceptions

[FormatException](https://learn.microsoft.com/en-us/dotnet/api/system.formatexception?view=net-10.0)\
The provided recovery key is not in the correct Base58 format.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).

## Remarks

This method only verifies the provided recovery key format and does **NOT** check the validity of the key.\
If a correctly formatted key is provided, but it does not match any previously generated key, ZeroStorage will unlock successfully and all operations will function, but no pre-existing data will be accessible.