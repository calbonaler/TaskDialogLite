using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace TaskDialogLite;

public sealed class TaskDialog
{
	const int MinimumCustomButtonId = 100;

	public string? Title { get; init; }
	public TaskDialogIcon Icon
	{
		get;
		init
		{
			if (!Enum.IsDefined(value)) throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(TaskDialogIcon));
			field = value;
		}
	}
	public string? HeaderText { get; init; }
	public string? Text { get; init; }
	public IReadOnlyList<TaskDialogButton> Buttons
	{
		get;
		init
		{
			var buttons = value.ToArray();
			if (buttons.Length == 0)
				throw new ArgumentException("No buttons registered.", nameof(value));
			var dupButton = buttons.GroupBy(x => x).FirstOrDefault(x => x.Skip(1).Any())?.Key;
			if (dupButton != null)
				throw new ArgumentException($"Duplicate buttons registered ({dupButton}).", nameof(value));
			field = buttons;
		}
	} = [TaskDialogButton.OK];
	public TaskDialogButton? DefaultButton { get; init; }
	public bool AllowCloseWithoutCancelButton { get; init; }

	public unsafe TaskDialogButton Show(nint ownerWindowHandle)
	{
		if (DefaultButton is not null && !Buttons.Contains(DefaultButton))
			throw new InvalidOperationException($"{nameof(DefaultButton)} is not defined in {nameof(Buttons)}.");
		var buttonIds = new Dictionary<int, TaskDialogButton>();
		var config = new NativeTaskDialogConfig();
		var customButtons = new List<TaskDialogButton>();
		foreach (var button in Buttons)
		{
			int buttonId;
			NativeTaskDialogCommonButtons commonButtons;
			if (button == TaskDialogButton.OK)
				(buttonId, commonButtons) = ((int)NativeDialogResult.OK, NativeTaskDialogCommonButtons.OK);
			else if (button == TaskDialogButton.Cancel)
				(buttonId, commonButtons) = ((int)NativeDialogResult.Cancel, NativeTaskDialogCommonButtons.Cancel);
			else if (button == TaskDialogButton.Close)
				(buttonId, commonButtons) = ((int)NativeDialogResult.Close, NativeTaskDialogCommonButtons.Close);
			else
			{
				(buttonId, commonButtons) = (MinimumCustomButtonId + customButtons.Count, 0);
				customButtons.Add(button);
			}
			config.CommonButtons |= commonButtons;
			if (button == DefaultButton) config.DefaultButtonId = buttonId;
			buttonIds[buttonId] = button;
		}
		int selectedButtonId;
		fixed (char* pWindowTitle = Title)
		fixed (char* pMainInstruction = HeaderText)
		fixed (char* pContent = Text)
		fixed (NativeTaskDialogButton* pButtons = new NativeTaskDialogButton[customButtons.Count])
		fixed (char* pCharBuffer = string.Join("\0", customButtons.Select(x => x.Text)))
		{
			var ptr = pCharBuffer;
			for (var i = 0; i < customButtons.Count; i++)
			{
				pButtons[i] = new() { Id = MinimumCustomButtonId + i, Text = ptr };
				ptr += customButtons[i].Text.Length + 1;
			}
			Debug.Assert(ptr - pCharBuffer == customButtons.Sum(x => x.Text.Length + 1));
			config.Size = (uint)sizeof(NativeTaskDialogConfig);
			config.ParentWindowHandle = ownerWindowHandle;
			config.Flags = NativeTaskDialogFlags.PositionRelativeToWindow
				| (AllowCloseWithoutCancelButton ? NativeTaskDialogFlags.AllowDialogCancellation : 0);
			config.WindowTitle = pWindowTitle;
			config.MainIcon = Icon switch
			{
				TaskDialogIcon.Error => NativeMethods.TaskDialogErrorIcon,
				TaskDialogIcon.Warning => NativeMethods.TaskDialogWarningIcon,
				TaskDialogIcon.Information => NativeMethods.TaskDialogInformationIcon,
				_ => 0,
			};
			config.MainInstruction = pMainInstruction;
			config.Content = pContent;
			config.ButtonCount = (uint)customButtons.Count;
			config.Buttons = pButtons;
			Marshal.ThrowExceptionForHR(NativeMethods.TaskDialogIndirect(&config, &selectedButtonId, null, null));
		}
		return buttonIds.TryGetValue(selectedButtonId, out var selectedButton) ? selectedButton : TaskDialogButton.Cancel;
	}
}

public sealed class TaskDialogButton
{
	public TaskDialogButton(string text)
	{
		ArgumentException.ThrowIfNullOrEmpty(text);
		Text = text;
	}
	public string Text { get; }
	public override string ToString() => Text;

	public static TaskDialogButton OK { get; } = new(nameof(OK));
	public static TaskDialogButton Cancel { get; } = new(nameof(Cancel));
	public static TaskDialogButton Close { get; } = new(nameof(Close));
}

public enum TaskDialogIcon
{
	None,
	Error,
	Warning,
	Information,
}
