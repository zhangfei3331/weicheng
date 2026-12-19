using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Windows;

public class BatteryDisplayControl : UserControl, IComponentConnector
{
	private DispatcherTimer nNRkTZdkJw;

	private int F9CkUXkHFP;

	private LinearGradientBrush zETkAZka36;

	private LinearGradientBrush vkBk8XtNQ1;

	private double fl0kidQ5Xm;

	internal Rectangle rectRemainedBattery;

	internal Label labelBattery;

	private bool f4VktJCt21;

	public double BatteryEnergyPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			fl0kidQ5Xm = ((value > 0.15) ? value : 0.15);
			((ContentControl)labelBattery).Content = value.ToString("0%");
			((FrameworkElement)rectRemainedBattery).Width = ((FrameworkElement)this).Width * value * 124.0 / 148.0;
			if (Math.Abs(value) <= 0.3)
			{
				((Shape)rectRemainedBattery).Fill = (Brush)(object)vkBk8XtNQ1;
			}
			else
			{
				((Shape)rectRemainedBattery).Fill = (Brush)(object)zETkAZka36;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BatteryDisplayControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
		nNRkTZdkJw = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(0.5),
			IsEnabled = true
		};
		nNRkTZdkJw.Tick += etDOzHvNBA;
		zETkAZka36 = new LinearGradientBrush();
		((GradientBrush)zETkAZka36).GradientStops.Add(new GradientStop(Colors.Black, 0.0));
		((GradientBrush)zETkAZka36).GradientStops.Add(new GradientStop(Colors.Green, 1.0));
		vkBk8XtNQ1 = new LinearGradientBrush();
		((GradientBrush)vkBk8XtNQ1).GradientStops.Add(new GradientStop(Colors.Black, 0.0));
		((GradientBrush)vkBk8XtNQ1).GradientStops.Add(new GradientStop(Colors.Red, 1.0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void etDOzHvNBA(object P_0, EventArgs P_1)
	{
		if (fl0kidQ5Xm < 0.3)
		{
			((UIElement)rectRemainedBattery).Visibility = (Visibility)(F9CkUXkHFP++ % 2 == 0);
		}
		else
		{
			((UIElement)rectRemainedBattery).Visibility = (Visibility)0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!f4VktJCt21)
		{
			f4VktJCt21 = true;
			Uri uri = new Uri("/AGV;component/ui/windows/batterydisplaycontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			rectRemainedBattery = (Rectangle)target;
			break;
		case 2:
			labelBattery = (Label)target;
			break;
		default:
			f4VktJCt21 = true;
			break;
		}
	}
}
