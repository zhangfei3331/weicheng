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

public class PolygonBaseUpdateWindow : Window, IComponentConnector
{
	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBlock textBlock4;

	internal Button btnParkEnter;

	internal Button btnParkCancel;

	internal TextBox txtwidthratio;

	internal TextBox txtheightratio;

	internal TextBox txtxshift;

	internal TextBox txtyshift;

	internal TextBlock textBlock;

	private bool VQvbsm1XBu;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PolygonBaseUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GJCbqvA0gp(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void w3wbIJHApf(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nTtbe4PsnR(object P_0, KeyEventArgs P_1)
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
		if (!VQvbsm1XBu)
		{
			VQvbsm1XBu = true;
			Uri uri = new Uri("/AGVMap;component/window/polygonbaseupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(PolygonBaseUpdateWindow)target).KeyDown += new KeyEventHandler(nTtbe4PsnR);
			break;
		case 2:
			textBlock1 = (TextBlock)target;
			break;
		case 3:
			textBlock2 = (TextBlock)target;
			break;
		case 4:
			textBlock4 = (TextBlock)target;
			break;
		case 5:
			btnParkEnter = (Button)target;
			((ButtonBase)btnParkEnter).Click += new RoutedEventHandler(GJCbqvA0gp);
			break;
		case 6:
			btnParkCancel = (Button)target;
			((ButtonBase)btnParkCancel).Click += new RoutedEventHandler(w3wbIJHApf);
			break;
		case 7:
			txtwidthratio = (TextBox)target;
			break;
		case 8:
			txtheightratio = (TextBox)target;
			break;
		case 9:
			txtxshift = (TextBox)target;
			break;
		case 10:
			txtyshift = (TextBox)target;
			break;
		case 11:
			textBlock = (TextBlock)target;
			break;
		default:
			VQvbsm1XBu = true;
			break;
		}
	}
}
