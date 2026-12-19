using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Actuator;
using AGV.Pallet;
using AGV.Sensor;
using d9AIPZABwDrr7NJMIx4;
using hNVhfoNY7cpAMwaF6Si;

namespace JjtguDAeQB3bJFln42I;

internal class rDXjSLARxnYmDdCnsmG : wBrLFEAjQdnR7NTQ2UG
{
	private LaserDistance usL36AwOFt;

	private LaserDistance qXb3LVOsCx;

	private LaserDistance Rpp3xgvwJO;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public rDXjSLARxnYmDdCnsmG()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		FPalletDetectorMethod.LUiOFhkDuI();
		usL36AwOFt = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function == "LB";
		});
		qXb3LVOsCx = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function == "FB";
		});
		Rpp3xgvwJO = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function == "LR" || item.Function == "RB";
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool RGAVQ9ibi8w()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool yhDVQ1V6YWw()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> Refresh(IAGVParameter agv)
	{
		FPalletDetectorMethod.kHG6dsNt4nAuGtvaChL kHG6dsNt4nAuGtvaChL = new FPalletDetectorMethod.kHG6dsNt4nAuGtvaChL
		{
			tu3MfpYKAd = new robotPos(agv.Odometer)
		};
		if (!double.IsNaN(agv.LiftX))
		{
			kHG6dsNt4nAuGtvaChL.YT6MQU1rLf = agv.LiftX * 1000.0;
		}
		if (!double.IsNaN(agv.LiftY))
		{
			kHG6dsNt4nAuGtvaChL.jdfMG2NUWe = agv.LiftY * 1000.0;
		}
		if (!double.IsNaN(agv.LiftHeight))
		{
			kHG6dsNt4nAuGtvaChL.Tk6Mv9PAfi = agv.LiftHeight * 1000.0;
		}
		if (usL36AwOFt != null)
		{
			kHG6dsNt4nAuGtvaChL.eNDMa82O4Q = usL36AwOFt.Value;
		}
		if (qXb3LVOsCx != null)
		{
			kHG6dsNt4nAuGtvaChL.qXiMmjSosh = qXb3LVOsCx.Value;
		}
		if (Rpp3xgvwJO != null)
		{
			kHG6dsNt4nAuGtvaChL.sLYMpOFWED = Rpp3xgvwJO.Value;
		}
		FPalletDetectorMethod.NhqOVhNyCN(ref kHG6dsNt4nAuGtvaChL);
		return Enumerable.Empty<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		FPalletDetectorMethod.Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture Stop(IAGVParameter P_0)
	{
		double x = 0.0;
		double y = 0.0;
		double theata = 0.0;
		FPalletDetectorMethod.S76OSBcfrg(ref x, ref y, ref theata);
		return new Posture(x, y, theata);
	}
}
