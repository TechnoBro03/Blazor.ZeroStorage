# ZeroStorage.OnStateChanged Event

## Definition

> Namespace: Blazor.ZeroStorage\
> Source: [ZeroStorage.cs](/Blazor.ZeroStorage/ZeroStorage.cs)

An event that is triggered whenever the lock state changes (locked/unlocked).

```csharp
public event Action? OnStateChanged;
```

## Examples

```csharp
public partial class Home
{
	[Inject]
	private IZeroStorage Storage { get; set; } = null!;

	protected override void OnInitialized()
	{
		// Subscribe to the OnStateChanged event to update the UI when the lock state changes
		Storage.OnStateChanged += StateHasChanged;
	}
}
```