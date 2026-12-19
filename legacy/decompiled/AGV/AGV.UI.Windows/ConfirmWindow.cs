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
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Windows;

public class ConfirmWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass4_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnOk_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnCancel_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	private LoggerHelper yivkkeyF40;

	internal Border TitleBorder;

	internal Button btnOk;

	internal Button btnCancel;

	internal TextBox textBox;

	private bool cBqkq0bWbP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ConfirmWindow()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		yivkkeyF40 = new LoggerHelper();
		((Window)this)._002Ector();
		InitializeComponent();
		((UIElement)TitleBorder).MouseDown += new MouseButtonEventHandler(pEAkyLqElf);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pEAkyLqElf(object P_0, MouseButtonEventArgs P_1)
	{
		((Window)this).DragMove();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnClosing(CancelEventArgs e)
	{
		((Window)this).OnClosing(e);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rnxk3ISHGc(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		yivkkeyF40.VhwtkQJJgi("ConfirmWindow", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ImXkOOqkMi(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		yivkkeyF40.VhwtkQJJgi("ConfirmWindow", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!cBqkq0bWbP)
		{
			cBqkq0bWbP = true;
			Uri uri = new Uri("/AGV;component/ui/windows/confirmwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			TitleBorder = (Border)target;
			break;
		case 2:
			btnOk = (Button)target;
			((ButtonBase)btnOk).Click += new RoutedEventHandler(rnxk3ISHGc);
			break;
		case 3:
			btnCancel = (Button)target;
			((ButtonBase)btnCancel).Click += new RoutedEventHandler(ImXkOOqkMi);
			break;
		case 4:
			textBox = (TextBox)target;
			break;
		default:
			cBqkq0bWbP = true;
			break;
		}
	}
}
