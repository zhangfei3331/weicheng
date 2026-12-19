using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Sensor;
using d9AIPZABwDrr7NJMIx4;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Pallet;

internal class FPalletDetectorForCarry : wBrLFEAjQdnR7NTQ2UG
{
	private LaserDistance xoyOZxaWW2;

	private LaserDistance CqFOduFTil;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FPalletDetectorForCarry()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		FPalletDetectorMethod.LUiOFhkDuI();
		xoyOZxaWW2 = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().First([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function == "REL";
		});
		CqFOduFTil = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().First([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function == "LEL";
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
		if (xoyOZxaWW2 != null)
		{
			kHG6dsNt4nAuGtvaChL.eNDMa82O4Q = xoyOZxaWW2.Value;
		}
		if (CqFOduFTil != null)
		{
			kHG6dsNt4nAuGtvaChL.sLYMpOFWED = CqFOduFTil.Value;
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
