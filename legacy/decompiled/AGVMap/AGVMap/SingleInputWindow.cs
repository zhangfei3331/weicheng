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

public class SingleInputWindow : Window, IComponentConnector
{
	internal TextBlock tbTitle;

	internal TextBox input;

	private bool lu4mjkNEd3;

	public string RawValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return input.Text;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SingleInputWindow()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SingleInputWindow(string title, string default_value = "")
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
		tbTitle.Text = title;
		input.Text = default_value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hn1mmDwbS1(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ks5mO9kD9b(object P_0, KeyEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)P_1.Key == 6)
		{
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetInput(string title, string defaultValue, out string input)
	{
		SingleInputWindow singleInputWindow = new SingleInputWindow(title, defaultValue);
		if (((Window)singleInputWindow).ShowDialog() == true)
		{
			input = singleInputWindow.RawValue;
			return true;
		}
		input = "";
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetInput(string title, double defaultValue, out double input)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetInput(title, defaultValue.ToString(), out string s))
		{
			if (double.TryParse(s, out input))
			{
				return true;
			}
			MessageBox.Show("数据输入格式错误", "错误");
		}
		input = 0.0;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetInput(string title, int defaultValue, out int input)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetInput(title, defaultValue.ToString(), out string s))
		{
			if (int.TryParse(s, out input))
			{
				return true;
			}
			MessageBox.Show("数据输入格式错误", "错误");
		}
		input = 0;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetInput(string title, string defaultValue, out MapPoint input)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetInput(title, defaultValue, out string value))
		{
			try
			{
				input = MapPoint.Parse(value);
			}
			catch
			{
				MessageBox.Show("数据输入格式错误", "错误");
			}
		}
		input = default(MapPoint);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetDistrict(out string district)
	{
		return TryGetInput("请输入地区信息", "01", out district);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!lu4mjkNEd3)
		{
			lu4mjkNEd3 = true;
			Uri uri = new Uri("/AGVMap;component/window/singleinputwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(SingleInputWindow)target).KeyDown += new KeyEventHandler(ks5mO9kD9b);
			break;
		case 2:
			tbTitle = (TextBlock)target;
			break;
		case 3:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(hn1mmDwbS1);
			break;
		case 4:
			input = (TextBox)target;
			break;
		default:
			lu4mjkNEd3 = true;
			break;
		}
	}
}
