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

public class StringItemControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ItemStringProperty;

	public static readonly DependencyProperty ValueStringProperty;

	internal StringItemControl uc;

	private bool A2hlpIktrb;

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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StringItemControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!A2hlpIktrb)
		{
			A2hlpIktrb = true;
			Uri uri = new Uri("/AGV;component/ui/controls/listboxitemcontrols/stringitemcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			uc = (StringItemControl)target;
		}
		else
		{
			A2hlpIktrb = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static StringItemControl()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ItemStringProperty = DependencyProperty.Register("ItemString", typeof(string), typeof(StringItemControl), (PropertyMetadata)new UIPropertyMetadata((object)"NULL"));
		ValueStringProperty = DependencyProperty.Register("ValueString", typeof(string), typeof(StringItemControl), (PropertyMetadata)new UIPropertyMetadata((object)""));
	}
}
