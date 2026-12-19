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

namespace AGVMap;

public class PathArcUpdateWindow : Window, IComponentConnector
{
	internal TextBlock textBlock1;

	internal Button btnParkEnter;

	internal Button btnParkCancel;

	internal TextBox txtradius;

	internal TextBlock textBlock;

	internal CheckBox changeallarcrelated;

	private bool Q3GbwQhBQN;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathArcUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void R3kbZPb25f(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LqHbfaxGab(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void o3bbU2UQdR(object P_0, KeyEventArgs P_1)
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
		if (!Q3GbwQhBQN)
		{
			Q3GbwQhBQN = true;
			Uri uri = new Uri("/AGVMap;component/window/patharcupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(PathArcUpdateWindow)target).KeyDown += new KeyEventHandler(o3bbU2UQdR);
			break;
		case 2:
			textBlock1 = (TextBlock)target;
			break;
		case 3:
			btnParkEnter = (Button)target;
			((ButtonBase)btnParkEnter).Click += new RoutedEventHandler(R3kbZPb25f);
			break;
		case 4:
			btnParkCancel = (Button)target;
			((ButtonBase)btnParkCancel).Click += new RoutedEventHandler(LqHbfaxGab);
			break;
		case 5:
			txtradius = (TextBox)target;
			break;
		case 6:
			textBlock = (TextBlock)target;
			break;
		case 7:
			changeallarcrelated = (CheckBox)target;
			break;
		default:
			Q3GbwQhBQN = true;
			break;
		}
	}
}
