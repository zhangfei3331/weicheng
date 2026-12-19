using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class TextUpdateWindow : Window, IComponentConnector
{
	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBlock textBlock3;

	internal TextBlock textBlock4;

	internal Button btnTextEnter;

	internal Button btnTextCancel;

	internal TextBox txtTextPosition;

	internal TextBox txtTextAngle;

	internal TextBox txtTextSize;

	internal TextBox txtTextString;

	internal TextBlock textBlock3_Copy;

	internal Button btnColor;

	private bool xSFmuGdhvr;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TextUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void j2lmHIMMZT(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void XplmS1umbl(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vYym4AqPix(object P_0, KeyEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)P_1.Key == 6)
		{
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tcHmJqa9Ca(object P_0, RoutedEventArgs P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		ColorDialog val = new ColorDialog();
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			Color color = val.Color;
			Color val2 = Color.FromRgb(color.R, color.G, color.B);
			((Control)btnColor).Background = (Brush)new SolidColorBrush(val2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!xSFmuGdhvr)
		{
			xSFmuGdhvr = true;
			Uri uri = new Uri("/AGVMap;component/window/textupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(TextUpdateWindow)target).KeyDown += new KeyEventHandler(vYym4AqPix);
			break;
		case 2:
			textBlock1 = (TextBlock)target;
			break;
		case 3:
			textBlock2 = (TextBlock)target;
			break;
		case 4:
			textBlock3 = (TextBlock)target;
			break;
		case 5:
			textBlock4 = (TextBlock)target;
			break;
		case 6:
			btnTextEnter = (Button)target;
			((ButtonBase)btnTextEnter).Click += new RoutedEventHandler(j2lmHIMMZT);
			break;
		case 7:
			btnTextCancel = (Button)target;
			((ButtonBase)btnTextCancel).Click += new RoutedEventHandler(XplmS1umbl);
			break;
		case 8:
			txtTextPosition = (TextBox)target;
			break;
		case 9:
			txtTextAngle = (TextBox)target;
			break;
		case 10:
			txtTextSize = (TextBox)target;
			break;
		case 11:
			txtTextString = (TextBox)target;
			break;
		case 12:
			textBlock3_Copy = (TextBlock)target;
			break;
		case 13:
			btnColor = (Button)target;
			((ButtonBase)btnColor).Click += new RoutedEventHandler(tcHmJqa9Ca);
			break;
		default:
			xSFmuGdhvr = true;
			break;
		}
	}
}
