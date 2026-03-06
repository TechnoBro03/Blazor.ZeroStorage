# ZeroStorage.ExportRecoveryKeyAsync Method

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

Exports the current recovery key for ZeroStorage as a Base58-encoded string.

```csharp
public Task<string> ExportRecoveryKeyAsync(CancellationToken cancellationToken = default)
```

## Parameters

**cancellationToken** [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0)\
The [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0) token to observe.

## Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1?view=net-10.0)<[String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0)>\
A task that will complete with the Base58-encoded recovery key.

## Exceptions

[InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception?view=net-10.0)\
ZeroStorage is locked.

[OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception?view=net-10.0)\
The operation was canceled via the provided [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-10.0).