using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using Microsoft.Xaml.Behaviors;

namespace TaskDialogTestHarness.Views;

[ContentProperty(nameof(Menu))]
public class DropDownButtonBehavior : Behavior<ToggleButton>
{
	public static readonly DependencyProperty MenuProperty =
		DependencyProperty.Register(nameof(Menu), typeof(ContextMenu), typeof(DropDownButtonBehavior),
			new PropertyMetadata((s, ev) => ((DropDownButtonBehavior)s).OnMenuChanged((ContextMenu?)ev.OldValue, (ContextMenu?)ev.NewValue)));

	public ContextMenu? Menu
	{
		get => (ContextMenu?)GetValue(MenuProperty);
		set => SetValue(MenuProperty, value);
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		OnMenuChanged(null, Menu);
	}
	protected override void OnDetaching()
	{
		OnMenuChanged(Menu, null);
		base.OnDetaching();
	}
	void OnMenuChanged(ContextMenu? oldValue, ContextMenu? newValue)
	{
		if (AssociatedObject is null) return;
		if (oldValue is not null)
		{
			oldValue.PlacementTarget = null;
			AssociatedObject.ClearValue(ToggleButton.IsCheckedProperty);
		}
		if (newValue is not null)
		{
			_ = AssociatedObject.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(ContextMenu.IsOpen)) { Source = newValue });
			newValue.PlacementTarget = AssociatedObject;
		}
	}
}
