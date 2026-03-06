# ZeroStorage.LockAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Locks ZeroStorage by clearing the derived encryption key from memory.

```csharp
public Task LockAsync(CancellationToken cancellationToken = default)
```

## Parameters

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task?view=net-10.0)\
A task that will complete when ZeroStorage has been locked.

## Exceptions

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).

## Remarks

After calling this method, ZeroStorage will be locked and the derived encryption key will be cleared from memory.\
Any subsequent operations that require the encryption key will throw an [UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception?view=net-10.0) until unlocked again.