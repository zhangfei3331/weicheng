using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.PostureAnalyser;
using AGV.Sensor;
using cfaTb23rbqVS2TE0qt;
using j2R6aFPCm2JarXvHuy;
using log4net;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class BosthPostureAnalysery : PostureAnalyserBase
{
	private Correction HMtr3m6Y4m;

	private ISteeringCoder Eu5ry9APuT;

	private WheelCoder q4Orwn8ZrO;

	private DataIndex RR1rh5PA6n;

	private VelocitySensor alarYI5bb1;

	private bool sJFrZ0Zeia;

	private bool RKFrAjI8R0;

	private ILog lrvrqTiMfe;

	private double[] zp8rMIs3Hi;

	private dMHwPyKhtnaAgX9n4a.WZrOeRU15PA6nklaI5 FLEr2S7KNP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BosthPostureAnalysery()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		lrvrqTiMfe = LogManager.GetLogger("AGV");
		zp8rMIs3Hi = Correction.lUF6Df2RXv;
		base._002Ector();
		PostureAnalyserBase.LogInformation("Creeat BosePostureAnalyser");
		RR1rh5PA6n = SencerManager.Manager.Devices.OfType<DataIndex>().FirstOrDefault();
		Eu5ry9APuT = SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		q4Orwn8ZrO = SencerManager.Manager.Devices.OfType<WheelCoder>().FirstOrDefault();
		alarYI5bb1 = SencerManager.Manager.Devices.OfType<VelocitySensor>().FirstOrDefault();
		HMtr3m6Y4m = new CorrectionWithDataSynchronization_2();
		base.Initialized = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Reset()
	{
		base.Reset();
		sJFrZ0Zeia = true;
		base.Initialized = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Stop()
	{
		base.Stop();
		LyjPostureAnalyserMethod.ppmgX6a3uV();
		try
		{
			lrvrqTiMfe.Debug("Begin BosthPostureAnalyserMethod.stopLocal()");
			int num = dMHwPyKhtnaAgX9n4a.Ag9rgyV6au();
			if (num != 0)
			{
				error_codes_.Add(num);
			}
			lrvrqTiMfe.Debug("End BosthPostureAnalyserMethod.stopLocal()");
		}
		catch (Exception ex)
		{
			lrvrqTiMfe.Error(ex.Message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config(IDictionary<string, string> P_0)
	{
		base.Config(P_0);
		int item = LyjPostureAnalyserMethod.lDeg6vwHFk(P_0);
		HMtr3m6Y4m.Config(P_0);
		if (!error_codes_.Contains(item))
		{
			error_codes_.Add(item);
		}
		item = LyjPostureAnalyserMethod.zfXggGVp6V();
		if (!error_codes_.Contains(item))
		{
			error_codes_.Add(item);
		}
		try
		{
			int num = dMHwPyKhtnaAgX9n4a.aK8rByi2Ch("config\\LocalParam.config");
			if (num == 0)
			{
				dMHwPyKhtnaAgX9n4a.ycErrsFsO3();
				KEHfUQLtJ11iMFjGIK.JtRb9Cmgu("config\\FusionParam.config");
			}
			else
			{
				lrvrqTiMfe.Error("BosthPostureAnalyserMethod.initLocal failed." + num);
				error_codes_.Add(num);
			}
		}
		catch (Exception ex)
		{
			lrvrqTiMfe.Error("Config Error:" + ex.Message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnMarkerDetcted(bool P_0, int P_1)
	{
		base.OnMarkerDetcted(P_0, P_1);
		if (HMtr3m6Y4m.KBvrdBoXVE(P_0, P_1, out var district))
		{
			UpdateDistrict(district);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	internal dMHwPyKhtnaAgX9n4a.WZrOeRU15PA6nklaI5 RhLrLT6lfb()
	{
		return FLEr2S7KNP;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	internal void I40rPMNpFo(dMHwPyKhtnaAgX9n4a.WZrOeRU15PA6nklaI5 P_0)
	{
		RKFrAjI8R0 = true;
		FLEr2S7KNP = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override int RefreshCore(ref int P_0, DateTime P_1, IAGVParameter P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		P_3 = null;
		P_4 = null;
		if (RKFrAjI8R0)
		{
			KEHfUQLtJ11iMFjGIK.lOH4meLPq(FLEr2S7KNP);
		}
		if (sJFrZ0Zeia)
		{
			sJFrZ0Zeia = false;
			HMtr3m6Y4m.Reset();
			LyjPostureAnalyserMethod.LyABavi5jD();
			KEHfUQLtJ11iMFjGIK.uTE8InMOY();
			return 1;
		}
		LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd eGrqwbehdGrd2ykldd = default(LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd);
		LyjPostureAnalyserMethod.AIyeQ7Iuoprv8blXmZ aIyeQ7Iuoprv8blXmZ = new LyjPostureAnalyserMethod.AIyeQ7Iuoprv8blXmZ
		{
			cmvNHNKT2U = RR1rh5PA6n.Value,
			RLpNVBJrMj = Eu5ry9APuT.Value,
			LfGNWHRJOL = P_2.Length * 1000.0,
			brRN84xJek = new robotPos
			{
				x = zp8rMIs3Hi[0],
				y = zp8rMIs3Hi[1],
				theta = zp8rMIs3Hi[2]
			}
		};
		if (q4Orwn8ZrO != null)
		{
			aIyeQ7Iuoprv8blXmZ.R27NIJoveh = (ushort)q4Orwn8ZrO.Left;
			aIyeQ7Iuoprv8blXmZ.SHxNel87iI = (ushort)q4Orwn8ZrO.Right;
		}
		if (alarYI5bb1 != null)
		{
			aIyeQ7Iuoprv8blXmZ.y9jNp8S39f = (ushort)alarYI5bb1.Value;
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
		HMtr3m6Y4m.dRVrDN7LMP(P_1, eGrqwbehdGrd2ykldd, out var aUxPedEyrHPfo4HW8C, out P_3, out P_4);
		P_0 = RR1rh5PA6n.Value;
		dMHwPyKhtnaAgX9n4a.AXF9X4uoEPhM8t7IBK aXF9X4uoEPhM8t7IBK = g4BrGtwgNH(otArNB47fM(P_1), eGrqwbehdGrd2ykldd);
		dMHwPyKhtnaAgX9n4a.FMAr6BUIWl(aXF9X4uoEPhM8t7IBK);
		KEHfUQLtJ11iMFjGIK.xiHWxFfGY(aXF9X4uoEPhM8t7IBK);
		dMHwPyKhtnaAgX9n4a.qG0rXv9Ykk(out var aUxPedEyrHPfo4HW8C2);
		KEHfUQLtJ11iMFjGIK.lSxzTNcYO(aUxPedEyrHPfo4HW8C2);
		KEHfUQLtJ11iMFjGIK.lSxzTNcYO(aUxPedEyrHPfo4HW8C);
		dMHwPyKhtnaAgX9n4a.irZ39wxRxol5S3YAHX irZ39wxRxol5S3YAHX;
		int num = KEHfUQLtJ11iMFjGIK.pwDrkfHWBg(out irZ39wxRxol5S3YAHX);
		if (num == 0 && irZ39wxRxol5S3YAHX.g0FXvvSjR7 == (dMHwPyKhtnaAgX9n4a.g6Y4mccu59APuTA4On)2)
		{
			LogManager.GetLogger("AGV").Info("_worldOdometer[2] theta:" + zp8rMIs3Hi[2]);
			LogManager.GetLogger("AGV").Info("_worldOdometer[1] y:" + zp8rMIs3Hi[1]);
			LogManager.GetLogger("AGV").Info("_worldOdometer[0] x:" + zp8rMIs3Hi[0]);
			P_0 = RR1rh5PA6n.Value;
			zp8rMIs3Hi[0] = irZ39wxRxol5S3YAHX.EFeXue4Yjp.Xcyg8OUmW7.piRgVOkUxi * 1000.0;
			zp8rMIs3Hi[1] = irZ39wxRxol5S3YAHX.EFeXue4Yjp.Xcyg8OUmW7.kAPgayI3eD * 1000.0;
			zp8rMIs3Hi[2] = YV7rmKSwuI(irZ39wxRxol5S3YAHX);
		}
		if (num != 0)
		{
			error_codes_.Add(num);
		}
		if (!base.Initialized && IsWorldOdometerValid(zp8rMIs3Hi))
		{
			base.Initialized = true;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static long otArNB47fM(DateTime P_0)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
		return (P_0.Ticks - dateTime.Ticks) / 10;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	internal static double YV7rmKSwuI(dMHwPyKhtnaAgX9n4a.irZ39wxRxol5S3YAHX P_0)
	{
		return MatrixHelper.CalcTheta(P_0.EFeXue4Yjp.As3gbv1cxx.pwRgIoJaUc, P_0.EFeXue4Yjp.As3gbv1cxx.PKGgeXWa5l, P_0.EFeXue4Yjp.As3gbv1cxx.vCRgpYKxl0, P_0.EFeXue4Yjp.As3gbv1cxx.ixegHNkALt);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	internal static dMHwPyKhtnaAgX9n4a.Vb1MJFt0ZeiaIKFjI8 jP1rlI6jgT(double P_0)
	{
		dMHwPyKhtnaAgX9n4a.Vb1MJFt0ZeiaIKFjI8 result = new dMHwPyKhtnaAgX9n4a.Vb1MJFt0ZeiaIKFjI8
		{
			pwRgIoJaUc = 0.0,
			PKGgeXWa5l = 0.0,
			vCRgpYKxl0 = Math.Sin(P_0 / 2.0),
			ixegHNkALt = Math.Cos(P_0 / 2.0)
		};
		LogManager.GetLogger("AGV").Info("quaternion.w:" + result.ixegHNkALt);
		LogManager.GetLogger("AGV").Info("quaternion.z:" + result.vCRgpYKxl0);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private dMHwPyKhtnaAgX9n4a.AXF9X4uoEPhM8t7IBK g4BrGtwgNH(long P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1)
	{
		return new dMHwPyKhtnaAgX9n4a.AXF9X4uoEPhM8t7IBK
		{
			fikXk05cf7 = P_0,
			BN1XgjMCW8 = new dMHwPyKhtnaAgX9n4a.GX5skxv3kgRVN7LMP7
			{
				oUCgzkP7yg = new dMHwPyKhtnaAgX9n4a.K0yrvTCiMfeOp8Is3H
				{
					piRgVOkUxi = 0.0,
					kAPgayI3eD = 0.0,
					HnwgWJwxD9 = 0.0
				},
				HkUg4Q5QaY = new dMHwPyKhtnaAgX9n4a.K0yrvTCiMfeOp8Is3H
				{
					piRgVOkUxi = 0.0,
					kAPgayI3eD = 0.0,
					HnwgWJwxD9 = 0.0
				},
				WtbgQxjGWQ = new dMHwPyKhtnaAgX9n4a.Vb1MJFt0ZeiaIKFjI8
				{
					pwRgIoJaUc = 0.0,
					PKGgeXWa5l = 0.0,
					vCRgpYKxl0 = 0.0,
					ixegHNkALt = 0.0
				}
			},
			IdcX6QYpNw = P_1.qyGmB9VNBe,
			SQxXBAndm0 = P_1.CDfmXAo6Bp,
			g38XrlDQ3S = new dMHwPyKhtnaAgX9n4a.CtLES70KNPRBvBoXVE
			{
				As3gbv1cxx = jP1rlI6jgT(base.Odometer.Theata),
				Xcyg8OUmW7 = new dMHwPyKhtnaAgX9n4a.K0yrvTCiMfeOp8Is3H
				{
					piRgVOkUxi = base.Odometer.X,
					kAPgayI3eD = base.Odometer.Y,
					HnwgWJwxD9 = 0.0
				}
			}
		};
	}
}
