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
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class ParkUpdateWindow : Window, IComponentConnector
{
	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBlock textBlock3;

	internal TextBlock textBlock4;

	internal Button btnParkEnter;

	internal Button btnParkCancel;

	internal TextBox txtParkPosition;

	internal TextBox txtParkAngle;

	internal TextBox txtParkHeight;

	internal TextBox txtParkWidth;

	internal TextBlock textBlock;

	internal TextBlock textBlock5;

	internal RadioButton mode_singledir;

	internal RadioButton mode_dualdir;

	internal RadioButton mode_4dir;

	private bool cORmb3ANCg;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ParkUpdateWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ParkUpdateWindow(MapPoint position, double width, double height, double angle, Park.ParkMode mode)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
		txtParkPosition.Text = Convert.ToString(position.X) + ", " + Convert.ToString(position.Y);
		txtParkHeight.Text = Convert.ToString(height);
		txtParkWidth.Text = Convert.ToString(width);
		txtParkAngle.Text = angle.Rad2Angle().ToString("F3");
		switch (mode)
		{
		case Park.ParkMode.SingleDirection:
			((ToggleButton)mode_singledir).IsChecked = true;
			break;
		case Park.ParkMode.DualDirection:
			((ToggleButton)mode_dualdir).IsChecked = true;
			break;
		default:
			((ToggleButton)mode_4dir).IsChecked = true;
			break;
		}
		FocusManager.SetFocusedElement((DependencyObject)(object)this, (IInputElement)(object)txtParkAngle);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void OhobDd7sPn(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HNlbzHAbyV(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Xa7m6UdvjN(object P_0, KeyEventArgs P_1)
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
		if (!cORmb3ANCg)
		{
			cORmb3ANCg = true;
			Uri uri = new Uri("/AGVMap;component/window/parkupdatewindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(ParkUpdateWindow)target).KeyDown += new KeyEventHandler(Xa7m6UdvjN);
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
			btnParkEnter = (Button)target;
			((ButtonBase)btnParkEnter).Click += new RoutedEventHandler(OhobDd7sPn);
			break;
		case 7:
			btnParkCancel = (Button)target;
			((ButtonBase)btnParkCancel).Click += new RoutedEventHandler(HNlbzHAbyV);
			break;
		case 8:
			txtParkPosition = (TextBox)target;
			break;
		case 9:
			txtParkAngle = (TextBox)target;
			break;
		case 10:
			txtParkHeight = (TextBox)target;
			break;
		case 11:
			txtParkWidth = (TextBox)target;
			break;
		case 12:
			textBlock = (TextBlock)target;
			break;
		case 13:
			textBlock5 = (TextBlock)target;
			break;
		case 14:
			mode_singledir = (RadioButton)target;
			break;
		case 15:
			mode_dualdir = (RadioButton)target;
			break;
		case 16:
			mode_4dir = (RadioButton)target;
			break;
		default:
			cORmb3ANCg = true;
			break;
		}
	}
}
