using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

public class ToolTipHelper3D
{
	protected readonly ToolTip _toolTip;

	protected readonly System.Timers.Timer _timer;

	public object ToolTipContent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((ContentControl)_toolTip).Content;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((ContentControl)_toolTip).Content = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ToolTipHelper3D()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		_toolTip = new ToolTip();
		_timer = new System.Timers.Timer
		{
			AutoReset = false
		};
		_timer.Elapsed += ShowToolTip;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OnMouseEnter(object sender, RoutedEventArgs e)
	{
		_timer.Interval = ToolTipService.GetInitialShowDelay((DependencyObject)(object)Application.Current.MainWindow);
		_timer.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void ShowToolTip(object sender, ElapsedEventArgs e)
	{
		_timer.Stop();
		if (_toolTip == null)
		{
			return;
		}
		((DispatcherObject)_toolTip).Dispatcher.Invoke((Action)([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			_toolTip.IsOpen = true;
		}));
		Thread.Sleep(10000);
		((DispatcherObject)_toolTip).Dispatcher.Invoke((Action)([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			_toolTip.IsOpen = false;
		}));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OnMouseLeave(object sender, RoutedEventArgs e)
	{
		_timer.Stop();
		if (_toolTip != null)
		{
			_toolTip.IsOpen = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void w0CHDGYlfe()
	{
		_toolTip.IsOpen = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void uyRHzfGaX7()
	{
		_toolTip.IsOpen = false;
	}
}
