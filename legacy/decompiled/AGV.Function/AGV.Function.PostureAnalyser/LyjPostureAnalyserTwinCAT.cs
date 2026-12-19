using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.PostureAnalyser;
using AGV.Sensor;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class LyjPostureAnalyserTwinCAT : PostureAnalyserBase
{
	private Correction MuJB9Dh7Um;

	private LocalSencer OIEBOxxhon;

	private ILocalActuator Y2EBfs0KFY;

	private int NxcBnVuFwR;

	private double[] MptBodh25Z;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LyjPostureAnalyserTwinCAT()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		MptBodh25Z = Correction.lUF6Df2RXv;
		base._002Ector();
		PostureAnalyserBase.LogInformation("Creeat LyjPostureAnalyserTwinCAT");
		OIEBOxxhon = SencerManager.Manager.Devices.OfType<LocalSencer>().First();
		Y2EBfs0KFY = ActuatorManager.Manager.Devices.OfType<ILocalActuator>().First();
		base.Initialized = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Reset()
	{
		base.Reset();
		Y2EBfs0KFY.ResetLocal();
		NxcBnVuFwR = 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config(IDictionary<string, string> P_0)
	{
		base.Config(P_0);
		Y2EBfs0KFY.LoadParam();
		MuJB9Dh7Um = new CorrectionWithDataSynchronization_2();
		MuJB9Dh7Um.Config(P_0);
		Y2EBfs0KFY.LoadRecord();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Stop()
	{
		base.Stop();
		OIEBOxxhon.SaveRecord();
		LyjPostureAnalyserMethod.q4sgrHLkW2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override int RefreshCore(ref int P_0, DateTime P_1, IAGVParameter P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		if (NxcBnVuFwR > 0)
		{
			NxcBnVuFwR--;
			LyjPostureAnalyserMethod.RnrBzfoEYP();
		}
		Y2EBfs0KFY.pos_world_odo = new robotPos
		{
			x = MptBodh25Z[0],
			y = MptBodh25Z[1],
			theta = MptBodh25Z[2]
		};
		if (P_2 != null)
		{
			Y2EBfs0KFY.AGVLenght = P_2.Length * 1000.0;
		}
		P_0 = OIEBOxxhon.loop_stamp;
		base.Posture = OIEBOxxhon.Posture;
		base.ArmPosture = OIEBOxxhon.ArmPosture;
		base.Odometer = OIEBOxxhon.Odometer;
		base.Reliability = OIEBOxxhon.Reliability;
		LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd eGrqwbehdGrd2ykldd = Yj8Bs7Cvyy();
		MptBodh25Z = MuJB9Dh7Um.GX5rTskx3k(P_1, eGrqwbehdGrd2ykldd, out var pack, out P_3, out P_4);
		if (!base.Initialized && IsWorldOdometerValid(MptBodh25Z))
		{
			base.Initialized = true;
		}
		TransactMarker(new MarkerDetectedInformation(pack));
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd Yj8Bs7Cvyy()
	{
		return new LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd
		{
			KbsNz4K31k = OIEBOxxhon.bIsGlobalPosValid,
			Tlnm6EgIHC = OIEBOxxhon.dDistFromLast,
			CDfmXAo6Bp = OIEBOxxhon.dTotalAngle,
			qyGmB9VNBe = OIEBOxxhon.dTotalDistance,
			YKNNQRSAfM = OIEBOxxhon.loop_stamp,
			B78mg6Ncon = OIEBOxxhon.nTotalCountedLoop,
			XGYN4FddI7 = OIEBOxxhon.pos_odo_base,
			QrhmrxKMb1 = OIEBOxxhon.pos_world_directional,
			RMLmkV3kcq = OIEBOxxhon.pos_world_rudder
		};
	}
}
