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
using System.Windows.Threading;
using AGV.Multilingual;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Windows;

public class UnlockWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass7_0()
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
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass8_0()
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

	private int Kq1kHMfbIe;

	private DispatcherTimer ufwkjqGsLH;

	private LoggerHelper htikBGVJ0N;

	internal Border TitleBorder;

	internal Button btnOk;

	internal Button btnCancel;

	internal TextBox textBox;

	internal TextBox textpsd;

	internal PasswordBox passwordbox;

	private bool vuukw2yV9C;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public UnlockWindow()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Kq1kHMfbIe = 10;
		ufwkjqGsLH = new DispatcherTimer();
		htikBGVJ0N = new LoggerHelper();
		((Window)this)._002Ector();
		InitializeComponent();
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		textBox.Text = multilingualHelper.GetLanguageValueByKey("是否需要临时关闭安全激光防护（持续时间为") + LaserHelper.AGn89vT00x().ToString("F0") + multilingualHelper.GetLanguageValueByKey("秒）？请确保已完全了解您的操作将带来的后果。");
		Kq1kHMfbIe = 10;
		ufwkjqGsLH.Interval = TimeSpan.FromSeconds(1.0);
		ufwkjqGsLH.Tick += pdYkRM1qdT;
		ufwkjqGsLH.Start();
		((UIElement)TitleBorder).MouseDown += new MouseButtonEventHandler(o4lkNxwcAV);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void o4lkNxwcAV(object P_0, MouseButtonEventArgs P_1)
	{
		((Window)this).DragMove();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnClosing(CancelEventArgs e)
	{
		((Window)this).OnClosing(e);
		ufwkjqGsLH.Stop();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pdYkRM1qdT(object P_0, EventArgs P_1)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		Kq1kHMfbIe--;
		((ContentControl)btnCancel).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("NoBtn") + "(" + Kq1kHMfbIe + "s)";
		if (Kq1kHMfbIe < 0)
		{
			((UIElement)btnCancel).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hSKke4J1bG(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		htikBGVJ0N.VhwtkQJJgi("UnlockWindow", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (passwordbox.Password == Predefine.MoseQkpfFD().MaintenancePsw)
		{
			ufwkjqGsLH.Stop();
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nlkkbFRrMk(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		htikBGVJ0N.VhwtkQJJgi("UnlockWindow", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		ufwkjqGsLH.Stop();
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!vuukw2yV9C)
		{
			vuukw2yV9C = true;
			Uri uri = new Uri("/AGV;component/ui/windows/unlockwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			TitleBorder = (Border)target;
			break;
		case 2:
			btnOk = (Button)target;
			((ButtonBase)btnOk).Click += new RoutedEventHandler(hSKke4J1bG);
			break;
		case 3:
			btnCancel = (Button)target;
			((ButtonBase)btnCancel).Click += new RoutedEventHandler(nlkkbFRrMk);
			break;
		case 4:
			textBox = (TextBox)target;
			break;
		case 5:
			textpsd = (TextBox)target;
			break;
		case 6:
			passwordbox = (PasswordBox)target;
			break;
		default:
			vuukw2yV9C = true;
			break;
		}
	}
}
