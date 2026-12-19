using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

public class ChargingManager
{
	private enum jvA6HdNUQ1RcLycD1Ka
	{
		None
	}

	private jvA6HdNUQ1RcLycD1Ka bcV8AIOnMN;

	[CompilerGenerated]
	private IBatteryManager uQ188mGDP5;

	private SwitchSencer qv18i1MbxH;

	private static ChargingManager Onn8tgeKYY;

	private DateTime? SPm8N0c5BK;

	[CompilerGenerated]
	private bool iuo8Ri1GnC;

	public bool toCharge_;

	private int Pgu8eWdkPQ;

	private int gVx8b8D3EA;

	public static ChargingManager Manger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Onn8tgeKYY == null)
			{
				Onn8tgeKYY = new ChargingManager();
			}
			return Onn8tgeKYY;
		}
	}

	public bool IsStopCharging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iuo8Ri1GnC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iuo8Ri1GnC = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private IBatteryManager gGgAzS2PG0()
	{
		return uQ188mGDP5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void g7F8TSb6yX(IBatteryManager value)
	{
		uQ188mGDP5 = value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ChargingManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		IsStopCharging = false;
		qv18i1MbxH = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		g7F8TSb6yX(DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().First());
		Pgu8eWdkPQ = 1500;
		if (Predefine.MoseQkpfFD().IsWifiCharging)
		{
			Pgu8eWdkPQ = 600;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tryStop()
	{
		toCharge_ = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tryForceStop()
	{
		tryStop();
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		SPm8N0c5BK = null;
		IsStopCharging = false;
		bcV8AIOnMN = jvA6HdNUQ1RcLycD1Ka.None;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tryCharge()
	{
		if (!SPm8N0c5BK.HasValue)
		{
			SPm8N0c5BK = DateTime.Now;
		}
		if (Predefine.MoseQkpfFD().ChargingEnable && ((DateTime.Now - SPm8N0c5BK.Value).TotalSeconds > 3.0 || qv18i1MbxH.InChargingArea) && JaWAIisyvB(qv18i1MbxH.InChargingArea))
		{
			if (Predefine.MoseQkpfFD().StopChargingIfFull)
			{
				if (gGgAzS2PG0().IsFull)
				{
					toCharge_ = false;
				}
				if (!gGgAzS2PG0().IsAlmostFull)
				{
					if (Predefine.MoseQkpfFD().IsWifiCharging)
					{
						kQaAdZinqU();
					}
					toCharge_ = true;
				}
			}
			else
			{
				if (Predefine.MoseQkpfFD().IsWifiCharging)
				{
					kQaAdZinqU();
				}
				toCharge_ = true;
			}
		}
		else
		{
			toCharge_ = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void kQaAdZinqU()
	{
		MakeOutput((new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = OutputType.ChargingPile,
				IsEnabled = true,
				Value = Predefine.MoseQkpfFD().ChargingPile
			}
		})[0]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh()
	{
		if (bcV8AIOnMN != (jvA6HdNUQ1RcLycD1Ka)2)
		{
			gVx8b8D3EA = Pgu8eWdkPQ;
		}
		switch (bcV8AIOnMN)
		{
		case jvA6HdNUQ1RcLycD1Ka.None:
			if (toCharge_)
			{
				gGgAzS2PG0().Charging = true;
				bcV8AIOnMN = (jvA6HdNUQ1RcLycD1Ka)1;
			}
			break;
		case (jvA6HdNUQ1RcLycD1Ka)1:
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.Charging,
				IsEnabled = true
			});
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.TorqueOff,
				IsEnabled = true
			});
			if (!toCharge_)
			{
				bcV8AIOnMN = (jvA6HdNUQ1RcLycD1Ka)2;
				IsStopCharging = true;
				SPm8N0c5BK = null;
			}
			break;
		case (jvA6HdNUQ1RcLycD1Ka)2:
			if (qv18i1MbxH.ChargeStopped)
			{
				gVx8b8D3EA--;
				if (gVx8b8D3EA <= 0)
				{
					MakeOutput(new OutputCode
					{
						OutputType = OutputType.TorqueOff,
						IsEnabled = false
					});
					IsStopCharging = false;
					gGgAzS2PG0().Charging = false;
					bcV8AIOnMN = jvA6HdNUQ1RcLycD1Ka.None;
				}
			}
			else if (!Predefine.MoseQkpfFD().IsWifiCharging)
			{
				gVx8b8D3EA--;
				if (gVx8b8D3EA <= 0)
				{
					IsStopCharging = false;
					gGgAzS2PG0().Charging = false;
					bcV8AIOnMN = jvA6HdNUQ1RcLycD1Ka.None;
				}
			}
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void MakeOutput(OutputCode outputCode)
	{
		OutputCode[] outputCodes = new OutputCode[1] { outputCode };
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool JaWAIisyvB(bool P_0)
	{
		Posture[] array = Predefine.MoseQkpfFD().ChargingPosture;
		foreach (Posture posture in array)
		{
			double num = (P_0 ? 0.3 : 0.1);
			if (posture.GetPosition().DistanceFrom(App.AGV.PostureAnalyser.ArmPosture.GetPosition()) < num)
			{
				return true;
			}
		}
		return false;
	}
}
