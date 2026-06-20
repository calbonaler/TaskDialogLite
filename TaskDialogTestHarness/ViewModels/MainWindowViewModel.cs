using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TaskDialogLite;
using TaskDialogTestHarness.Utils;

namespace TaskDialogTestHarness.ViewModels;

[ObservableRecipient]
public partial class MainWindowViewModel : ObservableValidator
{
	public MainWindowViewModel()
	{
		Messenger = WeakReferenceMessenger.Default;
		Buttons.CollectionChanged += (s, ev) =>
		{
			if (ev.Action != NotifyCollectionChangedAction.Move)
			{
				ValidateProperty(Buttons, nameof(Buttons));
				AddableCommonButtons.Clear();
				foreach (var button in TaskDialogCommonButtonViewModel.All)
				{
					if (!Buttons.Contains(button))
						AddableCommonButtons.Add(button);
				}
				OnPropertyChanged(nameof(CanAddCommonButton));
				AddCommonButtonCommand.NotifyCanExecuteChanged();
			}
		};
		Buttons.ItemPropertyChanged += (s, ev) =>
		{
			if (ev.PropertyName == nameof(HasErrors))
				ValidateProperty(Buttons, nameof(Buttons));
		};
		AddCommonButton(TaskDialogCommonButtonViewModel.All[0]);
	}

	public static IReadOnlyList<TaskDialogIcon> AllIcons { get; } = [
		TaskDialogIcon.None,
		TaskDialogIcon.Information,
		TaskDialogIcon.Warning,
		TaskDialogIcon.Error,
	];
	public ObservableCollection<TaskDialogCommonButtonViewModel> AddableCommonButtons { get; } = [];

	[ObservableProperty]
	public partial string Title { get; set; } = string.Empty;
	[ObservableProperty]
	public partial TaskDialogIcon Icon { get; set; }
	[ObservableProperty]
	public partial string HeaderText { get; set; } = string.Empty;
	[ObservableProperty]
	public partial string Text { get; set; } = string.Empty;
	[NestedValidation]
	[CollectionRequired]
	public PropertyChangedObservableCollection<TaskDialogButtonViewModel> Buttons { get; } = [];
	[ObservableProperty]
	public partial TaskDialogButtonViewModel? DefaultButton { get; set; }
	[ObservableProperty]
	public partial bool AllowCloseWithoutCancelButton { get; set; }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.PropertyName == nameof(HasErrors))
		{
			OnPropertyChanged(nameof(CanShow));
			ShowCommand.NotifyCanExecuteChanged();
		}
	}

	public bool CanAddCommonButton => AddableCommonButtons.Count > 0;
	[RelayCommand]
	public void AddCustomButton() => Buttons.Add(new TaskDialogCustomButtonViewModel());
	[RelayCommand(CanExecute = nameof(CanAddCommonButton))]
	public void AddCommonButton(TaskDialogCommonButtonViewModel commonButton) => Buttons.Add(commonButton);
	[RelayCommand]
	public void RemoveButton(TaskDialogButtonViewModel button) => Buttons.Remove(button);
	public bool CanShow => !HasErrors;
	[RelayCommand(CanExecute = nameof(CanShow))]
	public void Show()
	{
		var buttons = Buttons.Select(x => x.ToModel()).ToImmutableArray();
		_ = Messenger.Send(new ShowTaskDialogMessage()
		{
			Dialog = new()
			{
				Title = Title,
				Icon = Icon,
				HeaderText = HeaderText,
				Text = Text,
				Buttons = buttons,
				DefaultButton = DefaultButton is not null ? buttons[Buttons.IndexOf(DefaultButton)] : null,
				AllowCloseWithoutCancelButton = AllowCloseWithoutCancelButton,
			}
		});
	}
}

public abstract partial class TaskDialogButtonViewModel : ObservableValidator
{
	public abstract TaskDialogButton ToModel();
}

public partial class TaskDialogCommonButtonViewModel(TaskDialogButton button) : TaskDialogButtonViewModel
{
	public string Name => Button.ToString();
	public TaskDialogButton Button { get; } = button;
	public override TaskDialogButton ToModel() => Button;
	public static IReadOnlyList<TaskDialogCommonButtonViewModel> All { get; } = [
		new(TaskDialogButton.OK),
		new(TaskDialogButton.Cancel),
		new(TaskDialogButton.Close),
	];
}

public partial class TaskDialogCustomButtonViewModel : TaskDialogButtonViewModel
{
	public TaskDialogCustomButtonViewModel() => Text = string.Empty;
	[Required]
	[NotifyDataErrorInfo]
	[ObservableProperty]
	public partial string Text { get; set; }
	public override TaskDialogButton ToModel() => new(Text);
}
