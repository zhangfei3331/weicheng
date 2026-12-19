using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.RunStatus;
using AGV.Sensor;
using XSG2XZvnYr9JGfk2nT;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

internal class LaserHelper
{
	private static bool jG08oHwOPl;

	private static DateTime KPc8DuGSws;

	private static bool VZA84A3bNj;

	private static double seconds;

	private static IRunStatus eht8hLWLZg;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void p3m8yD6SPT()
	{
		if (Tky8ONiYDr())
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForLaserFar, (KWfQeLGPsL366ktBZq)6);
		}
		if (rBX8q0pfFG())
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForLaserMedium, (KWfQeLGPsL366ktBZq)5);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool Tky8ONiYDr()
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (!switchSencer.LaserLeftState.HasFlag(LaserState.Far) && !switchSencer.LaserRightState.HasFlag(LaserState.Far) && !switchSencer.LaserFrontState.HasFlag(LaserState.Far))
		{
			return switchSencer.LaserBackState.HasFlag(LaserState.Far);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool rBX8q0pfFG()
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (!switchSencer.LaserLeftState.HasFlag(LaserState.Medium) && !switchSencer.LaserRightState.HasFlag(LaserState.Medium) && !switchSencer.LaserFrontState.HasFlag(LaserState.Medium))
		{
			return switchSencer.LaserBackState.HasFlag(LaserState.Medium);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool UTH85tfYve()
	{
		if (jG08oHwOPl)
		{
			return true;
		}
		jG08oHwOPl = ja882Xf9FN();
		return jG08oHwOPl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool ja882Xf9FN()
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (!switchSencer.LaserLeftState.HasFlag(LaserState.Close) && !switchSencer.LaserRightState.HasFlag(LaserState.Close) && !switchSencer.LaserFrontState.HasFlag(LaserState.Close))
		{
			return switchSencer.LaserBackState.HasFlag(LaserState.Close);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void dWr83nhD61()
	{
		jG08oHwOPl = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static double AGn89vT00x()
	{
		if (App.AGV.KNRbkBLh4g() is AutoStatus)
		{
			return 15.0;
		}
		return 60.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool y9986aA4RN()
	{
		if (ja882Xf9FN() && xDt8x41b1j())
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool xDt8x41b1j()
	{
		if (App.AGV.KNRbkBLh4g() != eht8hLWLZg)
		{
			VZA84A3bNj = false;
		}
		else if (VZA84A3bNj)
		{
			if (seconds > AGn89vT00x())
			{
				seconds = AGn89vT00x();
			}
			TimeSpan timeSpan = DateTime.Now - KPc8DuGSws;
			if (timeSpan.TotalSeconds > seconds)
			{
				VZA84A3bNj = false;
			}
			else
			{
				int num = (int)(seconds - timeSpan.TotalSeconds);
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652105, Emergency.Warning, "近距防护屏蔽中，还剩" + num + "秒钟"));
			}
		}
		return VZA84A3bNj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static void x5T80p476P(bool P_0)
	{
		if (P_0)
		{
			VZA84A3bNj = true;
			eht8hLWLZg = App.AGV.KNRbkBLh4g();
			seconds = AGn89vT00x();
			KPc8DuGSws = DateTime.Now;
		}
		else
		{
			VZA84A3bNj = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
