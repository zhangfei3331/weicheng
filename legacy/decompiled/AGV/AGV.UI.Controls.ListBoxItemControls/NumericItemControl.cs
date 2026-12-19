using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls.ListBoxItemControls;

public class NumericItemControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ItemStringProperty;

	public static readonly DependencyProperty CurrentValueProperty;

	public static readonly DependencyProperty FormatProperty;

	internal NumericItemControl uc;

	private bool soalYxwHlF;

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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NumericItemControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!soalYxwHlF)
		{
			soalYxwHlF = true;
			Uri uri = new Uri("/AGV;component/ui/controls/listboxitemcontrols/numericitemcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			uc = (NumericItemControl)target;
		}
		else
		{
			soalYxwHlF = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static NumericItemControl()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ItemStringProperty = DependencyProperty.Register("ItemString", typeof(string), typeof(NumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"NULL"));
		CurrentValueProperty = DependencyProperty.Register("CurrentValue", typeof(double), typeof(NumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)0.0));
		FormatProperty = DependencyProperty.Register("Format", typeof(string), typeof(NumericItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"F0"));
	}
}
