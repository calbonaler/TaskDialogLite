using System;
using System.Runtime.InteropServices;

namespace TaskDialogLite;

static unsafe partial class NativeMethods
{
	[LibraryImport("comctl32.dll")]
	public static partial int TaskDialogIndirect(NativeTaskDialogConfig* pTaskConfig, int* pnButton, int* pnRadioButton, int* pfVerificationFlagChecked);
	public static nint TaskDialogErrorIcon => unchecked((ushort)-2);
	public static nint TaskDialogWarningIcon => unchecked((ushort)-1);
	public static nint TaskDialogInformationIcon => unchecked((ushort)-3);
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
unsafe struct NativeTaskDialogConfig
{
	public uint Size;
	public nint ParentWindowHandle;
	public nint InstanceHandle;
	public NativeTaskDialogFlags Flags;
	public NativeTaskDialogCommonButtons CommonButtons;
	public char* WindowTitle;
	public nint MainIcon;
	public char* MainInstruction;
	public char* Content;
	public uint ButtonCount;
	public NativeTaskDialogButton* Buttons;
	public int DefaultButtonId;
	public uint RadioButtonCount;
	public NativeTaskDialogButton* RadioButtons;
	public int DefaultRadioButtonId;
	public char* VerificationText;
	public char* ExpandedInformation;
	public char* ExpandedControlText;
	public char* CollapsedControlText;
	public nint FooterIcon;
	public char* Footer;
	public nint Callback;
	public nint CallbackData;
	public uint ClientWidth;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
unsafe struct NativeTaskDialogButton
{
	public int Id;
	public char* Text;
}

[Flags]
enum NativeTaskDialogCommonButtons
{
#pragma warning disable format
	OK     = 0x0001,
	Cancel = 0x0008,
	Close  = 0x0020,
#pragma warning restore format
}

[Flags]
enum NativeTaskDialogFlags
{
#pragma warning disable format
	AllowDialogCancellation  = 0x0008,
	PositionRelativeToWindow = 0x1000,
#pragma warning restore format
}

enum NativeDialogResult
{
	OK = 1,
	Cancel = 2,
	Close = 8,
}
