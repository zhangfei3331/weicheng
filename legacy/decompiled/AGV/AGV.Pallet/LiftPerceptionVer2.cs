using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.DeviceUtility;
using AGV.ErrorCode;
using AGV.Geometry;
using BwgPTRUIC699GDxxQlq;
using DdkPQRUrVx8D3EAbk3P;
using F9KB2NUSoVWOhWQ1qTU;
using GMGXqPUu2A6opyeDrP6;
using MyTLUWUsxXmGnjAX6up;
using Oh0gD0Uf99aA4RNLRnE;
using SkVrtRUDyXgHLq3mD6S;
using TIBGjjUZIGFlr70yxmr;
using UGUyyeAiNJHOt8wabxg;
using W6K9nBUEwR7PaZQQGjo;
using W6PRBNUpnyZqijG0HwO;
using YDyXfHUY6ja8Xf9FNCD;
using aOQmUWU27avAeEhtCaK;
using hNVhfoNY7cpAMwaF6Si;
using jHcJtfAAMWxYBmxd1xQ;
using jthtLWUQLZgK3rC6ydD;
using log4net;
using rJfFupUvWL8CeqwxNFC;
using zTnRymUhupQ5BX0pfFG;

namespace AGV.Pallet;

internal class LiftPerceptionVer2 : PerceptionBase, I0c5BKU0buoi1GnCCgu, LElDxDUat41b1jx5Tp4, Pohew9UJiMhyOZrIVRS, G9Kxl5UgoGnvT00xyGo, tlvPcuUmGSwsnZAA3bN, tTiWrnU4hD61SkyNiYD, dZYoGQUMWRQX69ajyXf, YRW4CDU1LO9a911fvvw, P9FB9PUGSwdSUwoP5ji, u8l70xUokT0og36hK34, OFh99rUWnMFTHtfYveI, JiRuQvUCC3pFQaOLq0u
{
	private ILog CJwyDJRrIL;

	private IForkDisplacementUtils iLey4X9M7d;

	private int SUgyhNAh22;

	private kOqlxcAUh6V48o7q7pR pkayWKlEJ7;

	private int hxEyY7Dxkd;

	private int DGYygxhbaw;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LiftPerceptionVer2()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		CJwyDJRrIL = LogManager.GetLogger("AGV");
		base._002Ector();
		iLey4X9M7d = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IForkDisplacementUtils>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		int num = ForkingPerceptionMethod.MhbyfbKZEI(new HyYZKiA8qX6rlcnkFcv
		{
			Lvj3JVfAhD = (float)Predefine.MoseQkpfFD().ForkLength * 1000f,
			RQs32JJH2G = (float)Predefine.MoseQkpfFD().ForkThickness * 1000f,
			rvw3PfmlGu = (float)Predefine.MoseQkpfFD().ForkWidth * 1000f,
			K6b39i0ELv = (float)Predefine.MoseQkpfFD().ForkDistance * 1000f,
			j8h3Xo5UFF = (float)Predefine.KxHeEslDxB().PalletHeightDifference * 1000f
		});
		if (num != 0)
		{
			new ArgumentException("感知模块装载异常，请检查相关配置文件,报错信息：" + ErrorCodeDictionary.Dictionary.LookUpInfo(num));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void LogError()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool IsCompleted()
	{
		return s7xyrmkmrT(pkayWKlEJ7);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool s7xyrmkmrT(kOqlxcAUh6V48o7q7pR P_0)
	{
		return P_0.hnE3B05fd7 != STATE.MaterialCheckNow && P_0.hnE3B05fd7 != STATE.CardAndHeightCheckNow && P_0.hnE3B05fd7 != STATE.AcrossHeightCheckNow && P_0.hnE3B05fd7 != STATE.ReflectCheckNow && P_0.hnE3B05fd7 != STATE.AcrossDistanceCheckNow && P_0.hnE3B05fd7 != STATE.SpaceCheckNow && P_0.hnE3B05fd7 != STATE.CardCheckNow && P_0.hnE3B05fd7 != STATE.AcrossCheckNow && P_0.hnE3B05fd7 != STATE.ChangeMoudleNow && P_0.hnE3B05fd7 != STATE.Initial && P_0.hnE3B05fd7 != STATE.Idle;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Reset()
	{
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.IDLE);
		pkayWKlEJ7 = new kOqlxcAUh6V48o7q7pR
		{
			hnE3B05fd7 = STATE.Idle
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe override void RefreshWithLaserData()
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(hxEyY7Dxkd);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		if (s7xyrmkmrT(kOqlxcAUh6V48o7q7pR))
		{
			pkayWKlEJ7 = kOqlxcAUh6V48o7q7pR;
		}
		if (CJwyDJRrIL.IsDebugEnabled && IsCompleted())
		{
			CJwyDJRrIL.Debug("LiftPerceptionVer2.Refresh," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
			if (hxEyY7Dxkd == -1)
			{
				CJwyDJRrIL.Debug("LiftPerceptionVer2" + ":" + "cardId," + kOqlxcAUh6V48o7q7pR.qxv3y2BGyM);
			}
			string text = "";
			string text2 = "";
			for (int i = 0; i < kOqlxcAUh6V48o7q7pR.VXC3qxDpiK; i++)
			{
				text = text + kOqlxcAUh6V48o7q7pR.Mtm35ODfpm[i] + ",";
			}
			for (int j = 0; j < kOqlxcAUh6V48o7q7pR.Y2Q3kxZ3pb; j++)
			{
				text2 = text2 + kOqlxcAUh6V48o7q7pR.Oo73l49FC5[j] + ",";
			}
			CJwyDJRrIL.Debug("pallets:" + text + " holes:" + text2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void gbbVQJOsgjt(Posture P_0, double P_1, int P_2)
	{
		ResetPostureMask();
		SetupExpectedTargetPosture(P_0, P_1);
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.DETECT_CARD);
		hxEyY7Dxkd = P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void pPdVQsMjgAd()
	{
		ResetPostureMask();
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.DETECT_ACROSS);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HOqVQtZUW54(out ggjFDfUVdG53gBm95wm P_0)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		if (!IsCompleted())
		{
			P_0 = (ggjFDfUVdG53gBm95wm)0;
			return false;
		}
		CJwyDJRrIL.Debug("LiftPerceptionVer2.TryGetStateForDetectRackExist," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
		if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.FindCrossGirder)
		{
			P_0 = (ggjFDfUVdG53gBm95wm)4;
		}
		else
		{
			P_0 = (ggjFDfUVdG53gBm95wm)0;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void VcfVQRjVoOt()
	{
		ResetPostureMask("XT");
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.DETECT_ACROSS);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ggjFDfUVdG53gBm95wm KJ5VQ8KMLME(double P_0)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		ggjFDfUVdG53gBm95wm result;
		if (!s7xyrmkmrT(kOqlxcAUh6V48o7q7pR))
		{
			result = (ggjFDfUVdG53gBm95wm)0;
		}
		else
		{
			CJwyDJRrIL.Debug("LiftPerceptionVer2.DetectRack," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
			if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.FindCrossGirder)
			{
				result = (ggjFDfUVdG53gBm95wm)4;
				if ((double)Math.Abs(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q) < Predefine.KxHeEslDxB().PutAdaptionTThres)
				{
					kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q = 0f;
				}
				UpdatePostures(new Posture((double)kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000.0, 0.0, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q), "XT");
				if (base.RelativeTargetPosture.HasValue)
				{
					App.AGV.kpDb49tlZJ().PalletPosture = base.RelativeTargetPosture.Value;
				}
			}
			else
			{
				result = (ggjFDfUVdG53gBm95wm)0;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ggjFDfUVdG53gBm95wm ugCVQdNIV7Q()
	{
		ggjFDfUVdG53gBm95wm ggjFDfUVdG53gBm95wm = (ggjFDfUVdG53gBm95wm)0;
		if (pkayWKlEJ7.hnE3B05fd7 == STATE.FindCard)
		{
			ggjFDfUVdG53gBm95wm |= (ggjFDfUVdG53gBm95wm)2;
			J9uP2BU72uto6RGLUEG qPv3HZTAHJ = pkayWKlEJ7.QPv3HZTAHJ;
			if ((double)Math.Abs(qPv3HZTAHJ.ayTy7owI9x) < Predefine.KxHeEslDxB().ToleranceOfY * 1000.0 && (double)Math.Abs(qPv3HZTAHJ.idsyZHKl0Q) < Predefine.KxHeEslDxB().ToleranceOfTheta)
			{
				ggjFDfUVdG53gBm95wm |= (ggjFDfUVdG53gBm95wm)1;
			}
			CJwyDJRrIL.Debug("LiftPerceptionVer2.GetStateForDetectGet," + Convert.ToString((int)pkayWKlEJ7.hnE3B05fd7, 16) + ";" + pkayWKlEJ7.QPv3HZTAHJ.ziNynx882Z + "," + pkayWKlEJ7.QPv3HZTAHJ.ayTy7owI9x + "," + pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
			if (Math.Abs((double)pkayWKlEJ7.QPv3HZTAHJ.ayTy7owI9x / 1000.0) < Predefine.KxHeEslDxB().GetAdaptionYThres)
			{
				pkayWKlEJ7.QPv3HZTAHJ.ayTy7owI9x = 0f;
			}
			if ((double)Math.Abs(pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q) < Predefine.KxHeEslDxB().GetAdaptionTThres)
			{
				pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q = 0f;
			}
			App.AGV.kpDb49tlZJ().PalletPosture = new Posture(pkayWKlEJ7.QPv3HZTAHJ.ziNynx882Z / 1000f, pkayWKlEJ7.QPv3HZTAHJ.ayTy7owI9x / 1000f, pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
			SUgyhNAh22 = pkayWKlEJ7.qxv3y2BGyM;
			Transform2D transform2D = new Transform2D((double)pkayWKlEJ7.QPv3HZTAHJ.ziNynx882Z / 1000.0, (double)pkayWKlEJ7.QPv3HZTAHJ.ayTy7owI9x / 1000.0, pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
			UpdatePostures(transform2D.ToPosture(), "XYT");
		}
		else if (pkayWKlEJ7.hnE3B05fd7 == STATE.GoodsNoGoal)
		{
			ggjFDfUVdG53gBm95wm = (ggjFDfUVdG53gBm95wm)2;
		}
		return ggjFDfUVdG53gBm95wm;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ggjFDfUVdG53gBm95wm ylpyoGOHIH()
	{
		if (pkayWKlEJ7.hnE3B05fd7 == STATE.FindCrossGirder && (double)Math.Abs(pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q) < Predefine.KxHeEslDxB().ToleranceOfTheta)
		{
			return (ggjFDfUVdG53gBm95wm)1;
		}
		return (ggjFDfUVdG53gBm95wm)0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.IDLE);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture enHVQlWK6HA()
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(0);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		return new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture Cs5VQH4oFNx()
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(0);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		return new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void qawVQUZ0dhP(out double P_0)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.lTqyslXT0v(0);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		P_0 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.zcxydyTPGy;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ULvVQEo7eHt(int P_0)
	{
		ResetPostureMask();
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.DETECT_CARD);
		hxEyY7Dxkd = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int BMXVQS5cPtZ()
	{
		return SUgyhNAh22;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void D99VQwalNuf()
	{
		ForkingPerceptionMethod.GfoyaDwgll(MODE.MS_DETECT_ACROSS_DISTANCE, -1f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public STATE i6YVQoRLvTm(out double P_0)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.V3cy1ewIZH(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		App.AGV.kpDb49tlZJ().PalletPosture = new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
		P_0 = (float)kOqlxcAUh6V48o7q7pR.yJW3jxK3xI.zcxydyTPGy / 1000f;
		if (CJwyDJRrIL.IsDebugEnabled)
		{
			CJwyDJRrIL.Debug("LiftPerceptionVer2.DetectRackWhileUnloading," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q + "," + kOqlxcAUh6V48o7q7pR.g9o3OQA3qd + "," + kOqlxcAUh6V48o7q7pR.yJW3jxK3xI.zcxydyTPGy);
		}
		return kOqlxcAUh6V48o7q7pR.hnE3B05fd7;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void JY9VQ07awXV(Posture P_0, double P_1, double P_2)
	{
		ResetPostureMask();
		SetupExpectedTargetPosture(P_0, P_1);
		ForkingPerceptionMethod.GfoyaDwgll(MODE.MS_DETECT_CARD, (float)P_2 * 1000f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool? vyYVQMXBwnG(out double P_0, out double P_1, out double P_2, out double P_3)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.V3cy1ewIZH(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.FindCard)
		{
			App.AGV.kpDb49tlZJ().PalletPosture = new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
			if (CJwyDJRrIL.IsDebugEnabled)
			{
				CJwyDJRrIL.Debug("LiftPerceptionVer2.RefreshDataForPalletPosition," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q + "," + kOqlxcAUh6V48o7q7pR.g9o3OQA3qd);
			}
			P_0 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f;
			P_1 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f;
			P_2 = (float)kOqlxcAUh6V48o7q7pR.g9o3OQA3qd / 1000f;
			P_3 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q;
			new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
			Transform2D transform2D = new Transform2D((double)kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000.0, (double)kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000.0, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
			UpdatePostures(transform2D.ToPosture(), "XYT");
			return true;
		}
		P_0 = 0.0;
		P_1 = 0.0;
		P_2 = 0.0;
		P_3 = 0.0;
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void xLGVQ2lgtc8(double P_0)
	{
		ForkingPerceptionMethod.GfoyaDwgll(MODE.MS_DETECT_ACROSS_HEIGHT, (float)P_0 * 1000f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool? o12VQZWAfOo(float P_0, out double P_1, out double P_2, out double P_3, out double P_4)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.V3cy1ewIZH(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		App.AGV.kpDb49tlZJ().PalletPosture = new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
		if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.FindCrossGirder)
		{
			if (CJwyDJRrIL.IsDebugEnabled)
			{
				CJwyDJRrIL.Debug("LiftPerceptionVer2.RefreshDataForRackPerceptionWhileLifting," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q + "," + kOqlxcAUh6V48o7q7pR.g9o3OQA3qd);
			}
			P_1 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f;
			P_2 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f;
			P_3 = (float)kOqlxcAUh6V48o7q7pR.g9o3OQA3qd / 1000f;
			P_4 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q;
			return true;
		}
		P_1 = 0.0;
		P_2 = 0.0;
		P_3 = 0.0;
		P_4 = 0.0;
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void BuVVQgJNik0()
	{
		ForkingPerceptionMethod.GfoyaDwgll(MODE.MS_DETECT_GOODS_HEIGHT, -1000f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool AcaVQBWhISe(out double P_0, out double P_1)
	{
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = ForkingPerceptionMethod.V3cy1ewIZH(-1);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		App.AGV.kpDb49tlZJ().PalletPosture = new Posture(kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z / 1000f, kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f, pkayWKlEJ7.QPv3HZTAHJ.idsyZHKl0Q);
		if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.HaveSpace)
		{
			if (CJwyDJRrIL.IsDebugEnabled)
			{
				CJwyDJRrIL.Debug("LiftPerceptionVer2.RefreshDataForGoodsHeightPerceptionWhileLifting," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q + "," + kOqlxcAUh6V48o7q7pR.g9o3OQA3qd);
			}
			P_1 = kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000f;
			P_0 = (float)kOqlxcAUh6V48o7q7pR.g9o3OQA3qd / 1000f;
			return true;
		}
		P_1 = 0.0;
		P_0 = 0.0;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void EV8VQNGEMw8(Posture P_0, double P_1, int P_2)
	{
		ResetPostureMask();
		SetupExpectedTargetPosture(P_0, P_1);
		ForkingPerceptionMethod.fpvyQD2KKE(MODE.DETECT_SPACE);
		DGYygxhbaw = P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool NqGVQWRX8Me(double P_0, out ggjFDfUVdG53gBm95wm P_1, out double P_2)
	{
		FT4HQuUddhodCb6TIsk fT4HQuUddhodCb6TIsk = ForkingPerceptionMethod.RPjyvkN6va();
		fT4HQuUddhodCb6TIsk.EO93Tprbi9 = (short)(P_0 * 1000.0);
		CJwyDJRrIL.Debug("checkdist:" + fT4HQuUddhodCb6TIsk.EO93Tprbi9);
		kOqlxcAUh6V48o7q7pR kOqlxcAUh6V48o7q7pR = default(kOqlxcAUh6V48o7q7pR);
		ForkingPerceptionMethod.GCVypYHyyk(fT4HQuUddhodCb6TIsk, ref kOqlxcAUh6V48o7q7pR, DGYygxhbaw);
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7));
		if (s7xyrmkmrT(kOqlxcAUh6V48o7q7pR))
		{
			if (kOqlxcAUh6V48o7q7pR.hnE3B05fd7 == STATE.HaveSpace)
			{
				P_1 = (ggjFDfUVdG53gBm95wm)1;
			}
			else
			{
				P_1 = (ggjFDfUVdG53gBm95wm)2;
			}
			P_2 = (double)kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x / 1000.0;
			if (Math.Abs(P_2) > Predefine.KxHeEslDxB().ToleranceOfY)
			{
				P_1 = (ggjFDfUVdG53gBm95wm)0;
			}
			if (P_1 == (ggjFDfUVdG53gBm95wm)1)
			{
				if (Math.Abs(P_2) < Predefine.KxHeEslDxB().PutAdaptionYThres)
				{
					P_2 = 0.0;
				}
				UpdatePostures(new Posture(0.0, P_2, 0.0), "Y");
				if (base.RelativeTargetPosture.HasValue)
				{
					App.AGV.kpDb49tlZJ().PalletPosture = base.RelativeTargetPosture.Value;
				}
			}
			CJwyDJRrIL.Debug("LiftPerceptionVer2.TryGetStateForDetectPut," + Convert.ToString((int)kOqlxcAUh6V48o7q7pR.hnE3B05fd7, 16) + ";" + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ziNynx882Z + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.ayTy7owI9x + "," + kOqlxcAUh6V48o7q7pR.QPv3HZTAHJ.idsyZHKl0Q);
			return true;
		}
		P_1 = (ggjFDfUVdG53gBm95wm)0;
		P_2 = double.NaN;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void muTVQ4Aewmt(double P_0)
	{
		UpdatePostures(new Posture(0.0, 0.0, P_0), "T");
	}
}
