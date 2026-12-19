using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using g5L695wqDfUkqbXGhN;

namespace AGVSMap;

public class PropertyUpdateWindow : Window, IComponentConnector
{
	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBlock txtPointId;

	internal TextBox txtPoint;

	internal Button btnPointEnter;

	internal Button btnPointCancel;

	private bool HufutwiiA;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PropertyUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void XcMSEROf2(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zCs4XF2kn(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YhwJatNmY(object P_0, KeyEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)P_1.Key == 6)
		{
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!HufutwiiA)
		{
			HufutwiiA = true;
			Uri uri = new Uri("/AGVMap;component/window/propertyupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(PropertyUpdateWindow)target).KeyDown += new KeyEventHandler(YhwJatNmY);
			break;
		case 2:
			textBlock1 = (TextBlock)target;
			break;
		case 3:
			textBlock2 = (TextBlock)target;
			break;
		case 4:
			txtPointId = (TextBlock)target;
			break;
		case 5:
			txtPoint = (TextBox)target;
			break;
		case 6:
			btnPointEnter = (Button)target;
			((ButtonBase)btnPointEnter).Click += new RoutedEventHandler(XcMSEROf2);
			break;
		case 7:
			btnPointCancel = (Button)target;
			((ButtonBase)btnPointCancel).Click += new RoutedEventHandler(zCs4XF2kn);
			break;
		default:
			HufutwiiA = true;
			break;
		}
	}
}
