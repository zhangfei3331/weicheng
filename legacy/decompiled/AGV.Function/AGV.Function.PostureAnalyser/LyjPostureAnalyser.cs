using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.PostureAnalyser;
using AGV.Sensor;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class LyjPostureAnalyser : PostureAnalyserBase
{
	private Correction FGQB7PLUEL;

	private ISteeringCoder YGZB1cht0N;

	private WheelCoder cYBBj1SnNK;

	private DataIndex krWBFZaGon;

	private VelocitySensor o7aBHqmZBZ;

	private bool r06BI2rnxd;

	private double[] YXBBereSxP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LyjPostureAnalyser()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		YXBBereSxP = Correction.lUF6Df2RXv;
		base._002Ector();
		PostureAnalyserBase.LogInformation("Create LyjPostureAnalyser");
		krWBFZaGon = SencerManager.Manager.Devices.OfType<DataIndex>().FirstOrDefault();
		YGZB1cht0N = SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		cYBBj1SnNK = SencerManager.Manager.Devices.OfType<WheelCoder>().FirstOrDefault();
		o7aBHqmZBZ = SencerManager.Manager.Devices.OfType<VelocitySensor>().FirstOrDefault();
		FGQB7PLUEL = new CorrectionWithDataSynchronization_2();
		base.Initialized = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Reset()
	{
		base.Reset();
		r06BI2rnxd = true;
		base.Initialized = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config(IDictionary<string, string> P_0)
	{
		base.Config(P_0);
		int item = LyjPostureAnalyserMethod.lDeg6vwHFk(P_0);
		if (!error_codes_.Contains(item))
		{
			error_codes_.Add(item);
		}
		FGQB7PLUEL.Config(P_0);
		item = LyjPostureAnalyserMethod.zfXggGVp6V();
		if (!error_codes_.Contains(item))
		{
			error_codes_.Add(item);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Stop()
	{
		base.Stop();
		LyjPostureAnalyserMethod.ppmgX6a3uV();
		LyjPostureAnalyserMethod.q4sgrHLkW2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override int RefreshCore(ref int P_0, DateTime P_1, IAGVParameter P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		if (r06BI2rnxd)
		{
			r06BI2rnxd = false;
			FGQB7PLUEL.Reset();
			LyjPostureAnalyserMethod.LyABavi5jD();
			LyjPostureAnalyserMethod.RnrBzfoEYP();
			P_0 = krWBFZaGon.Value;
			P_3 = null;
			P_4 = null;
			YXBBereSxP = Correction.lUF6Df2RXv;
			return 1;
		}
		LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd eGrqwbehdGrd2ykldd = default(LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd);
		LyjPostureAnalyserMethod.AIyeQ7Iuoprv8blXmZ aIyeQ7Iuoprv8blXmZ = new LyjPostureAnalyserMethod.AIyeQ7Iuoprv8blXmZ
		{
			cmvNHNKT2U = krWBFZaGon.Value,
			RLpNVBJrMj = YGZB1cht0N.Value,
			LfGNWHRJOL = P_2.Length * 1000.0,
			brRN84xJek = new robotPos
			{
				x = YXBBereSxP[0],
				y = YXBBereSxP[1],
				theta = YXBBereSxP[2]
			}
		};
		if (cYBBj1SnNK != null)
		{
			aIyeQ7Iuoprv8blXmZ.R27NIJoveh = (ushort)cYBBj1SnNK.Left;
			aIyeQ7Iuoprv8blXmZ.SHxNel87iI = (ushort)cYBBj1SnNK.Right;
		}
		if (o7aBHqmZBZ != null)
		{
			aIyeQ7Iuoprv8blXmZ.y9jNp8S39f = (ushort)o7aBHqmZBZ.Value;
		}
		if (base._gyroscope != null)
		{
			aIyeQ7Iuoprv8blXmZ.UgPNaQBSFK = base._gyroscope.Degree;
		}
		int result = LyjPostureAnalyserMethod.hvbBpXg3jo(aIyeQ7Iuoprv8blXmZ, ref eGrqwbehdGrd2ykldd);
		base.Posture = GetPosture(eGrqwbehdGrd2ykldd.RMLmkV3kcq);
		base.Odometer = GetPosture(eGrqwbehdGrd2ykldd.XGYN4FddI7);
		base.ArmPosture = GetPosture(eGrqwbehdGrd2ykldd.QrhmrxKMb1);
		base.Reliability = eGrqwbehdGrd2ykldd.Tlnm6EgIHC;
		YXBBereSxP = FGQB7PLUEL.GX5rTskx3k(P_1, eGrqwbehdGrd2ykldd, out var pack, out P_3, out P_4);
		P_0 = krWBFZaGon.Value;
		if (!base.Initialized && IsWorldOdometerValid(YXBBereSxP))
		{
			base.Initialized = true;
		}
		TransactMarker(new MarkerDetectedInformation(pack));
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnMarkerDetcted(bool P_0, int P_1)
	{
		base.OnMarkerDetcted(P_0, P_1);
		if (FGQB7PLUEL.KBvrdBoXVE(P_0, P_1, out var district))
		{
			UpdateDistrict(district);
		}
	}
}
