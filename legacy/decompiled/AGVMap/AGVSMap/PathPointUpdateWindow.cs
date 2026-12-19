using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using g5L695wqDfUkqbXGhN;

namespace AGVSMap;

public class PathPointUpdateWindow : Window, IComponentConnector
{
	public bool IsStart;

	public bool IsEnd;

	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBox txtPoint;

	internal Button btnPointEnter;

	internal Button btnPointCancel;

	internal Button asstart;

	internal Button asend;

	internal TextBlock textBlock;

	internal CheckBox editallrelated;

	internal TextBlock txtPointId;

	private bool kkXHUVUnZ;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathPointUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void d6rbF1cJN(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tnumi3Pjn(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JiZOyWBU6(object P_0, RoutedEventArgs P_1)
	{
		IsStart = true;
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YkJjPIk7m(object P_0, RoutedEventArgs P_1)
	{
		IsEnd = true;
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!kkXHUVUnZ)
		{
			kkXHUVUnZ = true;
			Uri uri = new Uri("/AGVMap;component/window/pathpointupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			textBlock1 = (TextBlock)target;
			break;
		case 2:
			textBlock2 = (TextBlock)target;
			break;
		case 3:
			txtPoint = (TextBox)target;
			break;
		case 4:
			btnPointEnter = (Button)target;
			((ButtonBase)btnPointEnter).Click += new RoutedEventHandler(d6rbF1cJN);
			break;
		case 5:
			btnPointCancel = (Button)target;
			((ButtonBase)btnPointCancel).Click += new RoutedEventHandler(tnumi3Pjn);
			break;
		case 6:
			asstart = (Button)target;
			((ButtonBase)asstart).Click += new RoutedEventHandler(JiZOyWBU6);
			break;
		case 7:
			asend = (Button)target;
			((ButtonBase)asend).Click += new RoutedEventHandler(YkJjPIk7m);
			break;
		case 8:
			textBlock = (TextBlock)target;
			break;
		case 9:
			editallrelated = (CheckBox)target;
			break;
		case 10:
			txtPointId = (TextBlock)target;
			break;
		default:
			kkXHUVUnZ = true;
			break;
		}
	}
}
