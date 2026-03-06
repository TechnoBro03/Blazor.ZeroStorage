# ZeroStorage Class

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

A secure, zero-storage, zero-knowledge encrypted storage solution for Blazor applications.

```csharp
public sealed class ZeroStorage : IAsyncDisposable
```
> Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object?view=net-10.0) -> [ZeroStorage](#zerostorage-class)\
> Implements [IAsyncDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.iasyncdisposable)

## Properties

| **Name** | **Description** |
|---|---|
| [IsUnlocked](/docs/ZeroStorage/IsUnlocked.md) | Indicates whether ZeroStorage is currently unlocked. |
| [UniformPadding](/docs/ZeroStorage/UniformPadding.md) | Gets or sets the uniform padding size to use for all stored values. |

## Methods

| **Name** | **Description** |
|---|---|
| [CreateAsync(string, CancellationToken)](/docs/ZeroStorage/CreateAsync.md) | Creates a new passkey with the specified name. |
| [UnlockAsync(bool, CancellationToken)](/docs/ZeroStorage/UnlockAsync.md) | Unlocks ZeroStorage by retrieving a passkey and deriving the encryption key. |
| [LockAsync(CancellationToken)](/docs/ZeroStorage/LockAsync.md) | Locks ZeroStorage by clearing the derived encryption key from memory. |
| [ExportRecoveryKeyAsync(CancellationToken)](/docs/ZeroStorage/ExportRecoveryKeyAsync.md) | Exports the current recovery key for ZeroStorage as a Base58-encoded string. |
| [ImportRecoveryKeyAsync(string, CancellationToken)](/docs/ZeroStorage/ImportRecoveryKeyAsync.md) | Imports a Base58-encoded recovery key to unlock ZeroStorage. |
| [SetAsync\<T\>(string, T, CancellationToken)](/docs/ZeroStorage/SetAsync.md) | Stores a value associated with the specified key. |
| [GetAsync\<T\>(string, CancellationToken)](/docs/ZeroStorage/GetAsync.md) | Retrieves a value associated with the specified key. |
| [DeleteAsync(string, CancellationToken)](/docs/ZeroStorage/DeleteAsync.md) | Deletes the value associated with the specified key. |
| [DisposeAsync()](/docs/ZeroStorage/DisposeAsync.md) | Disposes the [ZeroStorage](/docs/ZeroStorage/ZeroStorage.md) instance by locking and releasing any resources. |

## Events

| **Name** | **Description** |
|---|---|
| [OnStateChanged](/docs/ZeroStorage/OnStateChanged.md) | An event that is triggered whenever the lock state changes (locked/unlocked). |