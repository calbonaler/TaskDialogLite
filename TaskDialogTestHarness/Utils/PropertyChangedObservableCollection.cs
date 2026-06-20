using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace TaskDialogTestHarness.Utils;

public class PropertyChangedObservableCollection<T> : ObservableCollection<T> where T : INotifyPropertyChanged
{
	protected override void ClearItems()
	{
		CheckReentrancy();
		foreach (var item in Items)
			item.PropertyChanged -= OnItemPropertyChanged;
		base.ClearItems();
	}
	protected override void RemoveItem(int index)
	{
		var item = Items[index];
		base.RemoveItem(index);
		item.PropertyChanged -= OnItemPropertyChanged;
	}
	protected override void InsertItem(int index, T item)
	{
		base.InsertItem(index, item);
		item.PropertyChanged += OnItemPropertyChanged;
	}
	protected override void SetItem(int index, T item)
	{
		var oldItem = Items[index];
		base.SetItem(index, item);
		oldItem.PropertyChanged -= OnItemPropertyChanged;
		item.PropertyChanged += OnItemPropertyChanged;
	}

	void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e) => OnItemPropertyChanged(new(sender, e.PropertyName));
	protected virtual void OnItemPropertyChanged(CollectionItemPropertyChangedEventArgs e) => ItemPropertyChanged?.Invoke(this, e);
	public event EventHandler<CollectionItemPropertyChangedEventArgs>? ItemPropertyChanged;
}

public class CollectionItemPropertyChangedEventArgs(object? originalSender, string? propertyName) : EventArgs
{
	public object? OriginalSender { get; } = originalSender;
	public string? PropertyName { get; } = propertyName;
}
