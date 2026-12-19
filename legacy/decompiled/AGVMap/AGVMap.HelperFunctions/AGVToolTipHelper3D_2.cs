using System;
using System.Runtime.CompilerServices;
using System.Timers;
using System.Windows;
using System.Windows.Threading;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

public class AGVToolTipHelper3D_2 : ToolTipHelper3D
{
	private static bool CacHAWcsf0;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new void OnMouseEnter(object sender, RoutedEventArgs e)
	{
		if (!CacHAWcsf0)
		{
			base.OnMouseEnter(sender, e);
			CacHAWcsf0 = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void jMpHtscY9o(object P_0, ElapsedEventArgs P_1)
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
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new void OnMouseLeave(object sender, RoutedEventArgs e)
	{
		if (CacHAWcsf0)
		{
			base.OnMouseLeave(sender, e);
			CacHAWcsf0 = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVToolTipHelper3D_2()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void O7oHnyWwH0()
	{
		_toolTip.IsOpen = true;
	}
}
