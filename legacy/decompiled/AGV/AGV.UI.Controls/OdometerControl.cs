using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using AGV.UI.Controls.ListBoxItemControls;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

public class OdometerControl : UserControl, IComponentConnector
{
	private DispatcherTimer t9iqYIruqP;

	[CompilerGenerated]
	private double f9Eqg4LxaA;

	[CompilerGenerated]
	private double KVnqffUU2H;

	internal ListBox listBox;

	internal NumericItemControl itemToltalDistance;

	internal NumericItemControl itemReliability;

	private bool vmIqaa4HCv;

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return f9Eqg4LxaA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			f9Eqg4LxaA = value;
		}
	}

	public double All
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KVnqffUU2H;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			KVnqffUU2H = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OdometerControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		t9iqYIruqP = new DispatcherTimer();
		((UserControl)this)._002Ector();
		InitializeComponent();
		if (!DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this))
		{
			t9iqYIruqP.Interval = TimeSpan.FromSeconds(1.0);
			t9iqYIruqP.Tick += Ve0qDGlf2b;
			t9iqYIruqP.Start();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Ve0qDGlf2b(object P_0, EventArgs P_1)
	{
		itemToltalDistance.CurrentValue = App.AGV.U9ib5y2E4Z().yK7VQ7LNoPS();
		itemReliability.CurrentValue = App.AGV.PostureAnalyser.Reliability;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!vmIqaa4HCv)
		{
			vmIqaa4HCv = true;
			Uri uri = new Uri("/AGV;component/ui/controls/odometercontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate Ctdq4aEXPi(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			listBox = (ListBox)target;
			break;
		case 2:
			itemToltalDistance = (NumericItemControl)target;
			break;
		case 3:
			itemReliability = (NumericItemControl)target;
			break;
		default:
			vmIqaa4HCv = true;
			break;
		}
	}
}
