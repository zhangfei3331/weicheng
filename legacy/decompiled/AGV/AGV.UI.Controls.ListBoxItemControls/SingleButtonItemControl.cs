using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls.ListBoxItemControls;

public class SingleButtonItemControl : UserControl, IComponentConnector
{
	public delegate void ButtonClickedHandler();

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass17_0()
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

	public static readonly DependencyProperty ItemStringProperty;

	public static readonly DependencyProperty ValueStringProperty;

	public static readonly DependencyProperty ButtonStringProperty;

	[CompilerGenerated]
	private ButtonClickedHandler lVUlf4j7KB;

	internal SingleButtonItemControl uc;

	private bool LxplaUOZnY;

	public string ItemString
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(ItemStringProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(ItemStringProperty, (object)value);
		}
	}

	public string ValueString
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueStringProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(ValueStringProperty, (object)value);
		}
	}

	public string ButtonString
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(ButtonStringProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(ButtonStringProperty, (object)value);
		}
	}

	public event ButtonClickedHandler ButtonClicked
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			ButtonClickedHandler buttonClickedHandler = lVUlf4j7KB;
			ButtonClickedHandler buttonClickedHandler2;
			do
			{
				buttonClickedHandler2 = buttonClickedHandler;
				ButtonClickedHandler value2 = (ButtonClickedHandler)Delegate.Combine(buttonClickedHandler2, value);
				buttonClickedHandler = Interlocked.CompareExchange(ref lVUlf4j7KB, value2, buttonClickedHandler2);
			}
			while ((object)buttonClickedHandler != buttonClickedHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			ButtonClickedHandler buttonClickedHandler = lVUlf4j7KB;
			ButtonClickedHandler buttonClickedHandler2;
			do
			{
				buttonClickedHandler2 = buttonClickedHandler;
				ButtonClickedHandler value2 = (ButtonClickedHandler)Delegate.Remove(buttonClickedHandler2, value);
				buttonClickedHandler = Interlocked.CompareExchange(ref lVUlf4j7KB, value2, buttonClickedHandler2);
			}
			while ((object)buttonClickedHandler != buttonClickedHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SingleButtonItemControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zZHlg2xLnx(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		if (lVUlf4j7KB == null)
		{
			return;
		}
		new LoggerHelper().VhwtkQJJgi("SingleButtonItemControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		lVUlf4j7KB();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!LxplaUOZnY)
		{
			LxplaUOZnY = true;
			Uri uri = new Uri("/AGV;component/ui/controls/listboxitemcontrols/singlebuttonitemcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			uc = (SingleButtonItemControl)target;
			break;
		case 2:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(zZHlg2xLnx);
			break;
		default:
			LxplaUOZnY = true;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SingleButtonItemControl()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ItemStringProperty = DependencyProperty.Register("ItemString", typeof(string), typeof(SingleButtonItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"NULL"));
		ValueStringProperty = DependencyProperty.Register("ValueString", typeof(string), typeof(SingleButtonItemControl), (PropertyMetadata)new UIPropertyMetadata((object)""));
		ButtonStringProperty = DependencyProperty.Register("ButtonString", typeof(string), typeof(SingleButtonItemControl), (PropertyMetadata)new UIPropertyMetadata((object)""));
	}
}
