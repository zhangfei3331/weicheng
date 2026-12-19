using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class ChangenodecoordWindow : Window, IComponentConnector
{
	internal TextBlock textBlock;

	internal TextBlock textBlock1;

	internal TextBox xcoord;

	internal TextBox ycoord;

	private bool hwbbLQugBs;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ChangenodecoordWindow(MapPoint pt)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
		xcoord.Text = pt.X.ToString("F3");
		ycoord.Text = pt.Y.ToString("F3");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ChangenodecoordWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dOgb9CfxO0(object P_0, KeyEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)P_1.Key == 6)
		{
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!hwbbLQugBs)
		{
			hwbbLQugBs = true;
			Uri uri = new Uri("/AGVMap;component/window/changenodecoordwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(ChangenodecoordWindow)target).KeyDown += new KeyEventHandler(dOgb9CfxO0);
			break;
		case 2:
			textBlock = (TextBlock)target;
			break;
		case 3:
			textBlock1 = (TextBlock)target;
			break;
		case 4:
			xcoord = (TextBox)target;
			break;
		case 5:
			ycoord = (TextBox)target;
			break;
		default:
			hwbbLQugBs = true;
			break;
		}
	}
}
