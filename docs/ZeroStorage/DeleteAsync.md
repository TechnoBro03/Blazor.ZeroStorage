# ZeroStorage.DeleteAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Deletes the value associated with the specified key.

```csharp
public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
```

## Parameters

**key** [String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)\
The key associated with the value to delete.

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task?view=net-10.0)\
A task that completes when the value associated with the specified key has been deleted.

## Exceptions

[UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception?view=net-10.0)\
ZeroStorage is locked.

[IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception?view=net-10.0)\
An error occurred while deleting the value.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).