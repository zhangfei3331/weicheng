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

namespace AGV.UI.Controls.ListBoxItemControls;

public class EditableNumericItemControl : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass27_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnDecrease_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass28_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnIncrease_Click_003Eb__0()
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

	public static readonly DependencyProperty CurrentValueProperty;

	public static readonly DependencyProperty FormatProperty;

	private double mLalDfrymh;

	private double GdXl4GDy5I;

	private double oaMlh0fULG;

	internal EditableNumericItemControl uc;

	internal Button btnDecrease;

	internal Button btnIncrease;

	private bool Ni6lWx3F7o;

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

	public double CurrentValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (double)((DependencyObject)this).GetValue(CurrentValueProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(CurrentValueProperty, (object)value);
		}
	}

	public string Format
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(FormatProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(FormatProperty, (object)value);
		}
	}

	public double Increasement
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mLalDfrymh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			mLalDfrymh = value;
		}
	}

	public double Max
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GdXl4GDy5I;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			GdXl4GDy5I = value;
		}
	}

	public double Min
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return oaMlh0fULG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			oaMlh0fULG = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditableNumericItemControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		mLalDfrymh = 1.0;
		GdXl4GDy5I = 10.0;
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Increase()
	{
		CurrentValue = Math.Min(Max, CurrentValue + Increasement);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Decrease()
	{
		CurrentValue = Math.Max(Min, CurrentValue - Increasement);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rVllr9IGw9(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		new LoggerHelper().VhwtkQJJgi("EditableNumericItemControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		Decrease();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tQgloXYWs2(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		new LoggerHelper().VhwtkQJJgi("EditableNumericItemControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		Increase();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!Ni6lWx3F7o)
		{
			Ni6lWx3F7o = true;
			Uri uri = new Uri("/AGV;component/ui/controls/listboxitemcontrols/editablenumericitemcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			uc = (EditableNumericItemControl)target;
			break;
		case 2:
			btnDecrease = (Button)target;
			((ButtonBase)btnDecrease).Click += new RoutedEventHandler(rVllr9IGw9);
			break;
		case 3:
			btnIncrease = (Button)target;
			((ButtonBase)btnIncrease).Click += new RoutedEventHandler(tQgloXYWs2);
			break;
		default:
			Ni6lWx3F7o = true;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static EditableNumericItemControl()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ItemStringProperty = DependencyProperty.Register("ItemString", typeof(string), typeof(EditableNumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"NULL"));
		CurrentValueProperty = DependencyProperty.Register("CurrentValue", typeof(double), typeof(EditableNumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)0.0));
		FormatProperty = DependencyProperty.Register("Format", typeof(string), typeof(EditableNumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"F0"));
	}
}
