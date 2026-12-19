using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

public class BreakdownsControl : UserControl, IComponentConnector
{
	internal ScrollViewer svBreaks;

	internal TextBlock txtBreaks;

	internal Button btnRefresh;

	private bool DZFq60etyM;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BreakdownsControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lrkq23QxvF(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UwIqPr2T0V(Func<string, bool> P_0)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uIAq9D8VPP(object P_0, RoutedEventArgs P_1)
	{
		svBreaks.PageUp();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void f1UqX75veY(object P_0, RoutedEventArgs P_1)
	{
		svBreaks.PageDown();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!DZFq60etyM)
		{
			DZFq60etyM = true;
			Uri uri = new Uri("/AGV;component/ui/controls/breakcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			svBreaks = (ScrollViewer)target;
			break;
		case 2:
			txtBreaks = (TextBlock)target;
			break;
		case 3:
			btnRefresh = (Button)target;
			((ButtonBase)btnRefresh).Click += new RoutedEventHandler(lrkq23QxvF);
			break;
		default:
			DZFq60etyM = true;
			break;
		}
	}
}
