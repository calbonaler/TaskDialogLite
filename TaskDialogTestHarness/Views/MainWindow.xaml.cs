using System;
using System.Windows;
using System.Windows.Interop;
using CommunityToolkit.Mvvm.Messaging;
using TaskDialogLite;
using TaskDialogTestHarness.ViewModels;

namespace TaskDialogTestHarness.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
	public MainWindow()
	{
		InitializeComponent();
		WeakReferenceMessenger.Default.Register(this, (MessageHandler<object, ShowTaskDialogMessage>)((r, m) =>
		{
			var ownerHandle = new WindowInteropHelper(this).Handle;
			try
			{
				var selectedButton = m.Dialog.Show(ownerHandle);
				_ = new TaskDialog()
				{
					Title = "Result",
					HeaderText = $"Button '{selectedButton}' is selected.",
					Icon = TaskDialogIcon.Information,
					Buttons = [TaskDialogButton.Close],
				}.Show(ownerHandle);
			}
			catch (Exception ex)
			{
				_ = new TaskDialog()
				{
					Title = "Error",
					HeaderText = "An error occurred while showing the task dialog.",
					Text = ex.GetType().Name + ": " + ex.Message,
					Icon = TaskDialogIcon.Error,
					Buttons = [TaskDialogButton.Close],
				}.Show(ownerHandle);
				return;
			}
		}));
	}
}