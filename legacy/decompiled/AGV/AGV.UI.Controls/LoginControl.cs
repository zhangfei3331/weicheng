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

public class LoginControl : UserControl, IComponentConnector
{
	public delegate bool LoginHandler(string userName, string password);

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
		internal string _003CButton_Click_003Eb__0()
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
		internal string _003CbtnDelete_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass6_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnLogin_Click_003Eb__0()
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

	public LoginHandler Login;

	private LoggerHelper hE4qrZJLUB;

	internal TextBox txtUserName;

	internal PasswordBox pbxPassword;

	internal Popup popupFailed;

	private bool scMqoJH9Sd;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LoginControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		hE4qrZJLUB = new LoggerHelper();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JpyqLA3Pha(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals3.sender = P_0;
		hE4qrZJLUB.VhwtkQJJgi("LoginControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj3 = CS_0024_003C_003E8__locals3.sender;
			Button val2 = (Button)((obj3 is Button) ? obj3 : null);
			return (val2 != null) ? ((ContentControl)val2).Content.ToString() : "";
		});
		PasswordBox obj = pbxPassword;
		_003F val = obj;
		string password = obj.Password;
		object obj2 = CS_0024_003C_003E8__locals3.sender;
		((PasswordBox)val).Password = password + ((ContentControl)((obj2 is Button) ? obj2 : null)).Content.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void C0vqxD8Esu(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		hE4qrZJLUB.VhwtkQJJgi("LoginControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (pbxPassword.Password.Length > 0)
		{
			pbxPassword.Password = pbxPassword.Password.Remove(pbxPassword.Password.Length - 1);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void wWLq094kMD(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		hE4qrZJLUB.VhwtkQJJgi("LoginControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (Login != null && !Login(txtUserName.Text, pbxPassword.Password))
		{
			popupFailed.IsOpen = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!scMqoJH9Sd)
		{
			scMqoJH9Sd = true;
			Uri uri = new Uri("/AGV;component/ui/controls/logincontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			txtUserName = (TextBox)target;
			break;
		case 2:
			pbxPassword = (PasswordBox)target;
			break;
		case 3:
			popupFailed = (Popup)target;
			break;
		case 4:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 5:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 6:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 7:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 8:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 9:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 10:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 11:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 12:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 13:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(C0vqxD8Esu);
			break;
		case 14:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JpyqLA3Pha);
			break;
		case 15:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(wWLq094kMD);
			break;
		default:
			scMqoJH9Sd = true;
			break;
		}
	}
}
