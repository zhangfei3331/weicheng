using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.PostureAnalyser;
using AGV.Sensor;
using cfaTb23rbqVS2TE0qt;
using log4net;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal abstract class Correction
{
	private static readonly int[] B7p6L6BNEx;

	private static readonly int[] Oyg6PjU3Lv;

	public static readonly byte[] yRy6K27iC5;

	[CompilerGenerated]
	private bool PIY63phtnR;

	[CompilerGenerated]
	private bool rLd6yACykG;

	[CompilerGenerated]
	private bool U6y6wREC0R;

	[CompilerGenerated]
	private Dictionary<string, LaserDistance> URh6h90NxD;

	[CompilerGenerated]
	private Image Mrl6YjkkEk;

	[CompilerGenerated]
	private bool erT6ZWf8Tl;

	[CompilerGenerated]
	private int ED76AO1FV9;

	[CompilerGenerated]
	private Image YLj6qZkpCY;

	[CompilerGenerated]
	private bool JYk6M6btIy;

	[CompilerGenerated]
	private int VbY62kLxqd;

	[CompilerGenerated]
	private MagneticSensor F2R6dWYxjA;

	[CompilerGenerated]
	private RFID RWu6T8Wvpo;

	public static double[] lUF6Df2RXv;

	private marker[] Dmm6SawTOI;

	private marker[] Niv65Vu6Ma;

	private static ILog u876stfwPF;

	protected Image UpImage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YLj6qZkpCY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			YLj6qZkpCY = yLj6qZkpCY;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool FXxrUpEQ5E()
	{
		return PIY63phtnR;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void xebrtsbcrd(bool P_0)
	{
		PIY63phtnR = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool yW3r0CuELW()
	{
		return rLd6yACykG;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void CW8rvNpL1T(bool P_0)
	{
		rLd6yACykG = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool kn9rRXVDvJ()
	{
		return U6y6wREC0R;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void GSerxLMIvc(bool P_0)
	{
		U6y6wREC0R = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected Dictionary<string, LaserDistance> Jopr7rv8bl()
	{
		return URh6h90NxD;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void emZr1cGrqw(Dictionary<string, LaserDistance> P_0)
	{
		URh6h90NxD = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected Image aldrFd6a2I()
	{
		return Mrl6YjkkEk;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void uMOrHNHZVq(Image P_0)
	{
		Mrl6YjkkEk = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected bool WtKre2yJmq()
	{
		return erT6ZWf8Tl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected void gjfrpF9lbR(bool P_0)
	{
		erT6ZWf8Tl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected int rXIratsAEx()
	{
		return ED76AO1FV9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected void r2mrWVGsJt(int P_0)
	{
		ED76AO1FV9 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected bool GBJr45Aoe5()
	{
		return JYk6M6btIy;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected void HRCrz4Qv6Q(bool P_0)
	{
		JYk6M6btIy = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected int jV16rw504G()
	{
		return VbY62kLxqd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected void iRe66oWS6c(int P_0)
	{
		VbY62kLxqd = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected MagneticSensor nHQ6g1KU2Z()
	{
		return F2R6dWYxjA;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void pv66XiKH4I(MagneticSensor P_0)
	{
		F2R6dWYxjA = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected RFID uJO6mpweBt()
	{
		return RWu6T8Wvpo;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void V646lSWwEN(RFID P_0)
	{
		RWu6T8Wvpo = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Correction()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
		UpImage = SencerManager.Manager.Devices.OfType<Image>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (Image item) =>
		{
			return item.Function == CameraFunctionType.U;
		});
		uMOrHNHZVq(SencerManager.Manager.Devices.OfType<Image>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (Image item) =>
		{
			return item.Function == CameraFunctionType.D;
		}));
		pv66XiKH4I(SencerManager.Manager.Devices.OfType<MagneticSensor>().FirstOrDefault());
		V646lSWwEN(SencerManager.Manager.Devices.OfType<RFID>().FirstOrDefault());
		emZr1cGrqw(SencerManager.Manager.Devices.OfType<LaserDistance>().ToDictionary([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function;
		}));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool KBvrdBoXVE(bool P_0, int P_1, out string P_2)
	{
		marker[] array = (P_0 ? Dmm6SawTOI : Niv65Vu6Ma);
		for (int i = 0; i < array.Length; i++)
		{
			marker marker = array[i];
			if (marker.markId == P_1)
			{
				P_2 = marker.District;
				return true;
			}
		}
		P_2 = "";
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config(IDictionary<string, string> P_0)
	{
		LyjPostureAnalyserMethod.r7TgBOkLq1(out var flag, out var num, out var flag2, out var num2, out var _, out Dmm6SawTOI, out Niv65Vu6Ma);
		xebrtsbcrd(flag);
		CW8rvNpL1T(flag2);
		GSerxLMIvc(kn9rRXVDvJ());
		r2mrWVGsJt(num);
		iRe66oWS6c(num2);
		if (!FXxrUpEQ5E())
		{
			uMOrHNHZVq(null);
			Dmm6SawTOI = new marker[0];
		}
		if (!yW3r0CuELW())
		{
			UpImage = null;
			Niv65Vu6Ma = new marker[0];
		}
		xPprcqLELj("CorrectionBase.ConfigType:", (FXxrUpEQ5E() ? "D" : "") + (yW3r0CuELW() ? "U" : ""));
		if (FXxrUpEQ5E() && aldrFd6a2I() != null)
		{
			W9WrJrHd2V($"CorrectionBase DownCamera Configed in {rXIratsAEx()}");
		}
		if (yW3r0CuELW() && UpImage != null)
		{
			W9WrJrHd2V($"CorrectionBase UpCamera Configed in {jV16rw504G()}");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] GX5rTskx3k(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		double[] result = iB2c83FAVO(P_0, P_1, out P_2, out P_3, out P_4);
		YHWri8CnPM();
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] dRVrDN7LMP(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		double[] result = iB2c83FAVO(P_0, P_1, out P_2, out P_3, out P_4);
		YHWri8CnPM();
		return result;
	}

	protected abstract double[] iB2c83FAVO(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4);

	protected abstract double[] iB2c83FAVO(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] NfXrSF9X4o(bool P_0, Image P_1)
	{
		if (P_0 && P_1 != null && P_1.NewData)
		{
			return P_1.Data;
		}
		return yRy6K27iC5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double[] LPhr5M8t7I(out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_0, out ImageDataAndTimeStamp P_1, out ImageDataAndTimeStamp P_2)
	{
		P_0 = default(LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l);
		P_1 = null;
		P_2 = null;
		return lUF6Df2RXv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double[] cKlrsSS6Nr(out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_0, out ImageDataAndTimeStamp P_1, out ImageDataAndTimeStamp P_2)
	{
		P_0 = default(dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C);
		P_1 = null;
		P_2 = null;
		return lUF6Df2RXv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected int[] SDer9sYNME()
	{
		if (kn9rRXVDvJ() && Jopr7rv8bl().Count > 0)
		{
			int[] array = new int[4];
			array[2] = Jopr7rv8bl()["LF"].Value;
			array[3] = Jopr7rv8bl()["RF"].Value;
			array[0] = Jopr7rv8bl()["LB"].Value;
			array[1] = Jopr7rv8bl()["RB"].Value;
			return array;
		}
		return Oyg6PjU3Lv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected int[] SHOrOLrZ39()
	{
		if (nHQ6g1KU2Z() != null)
		{
			return nHQ6g1KU2Z().MagneticData.ToArray();
		}
		return B7p6L6BNEx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected long mRxrfol5S3()
	{
		if (uJO6mpweBt() != null)
		{
			return uJO6mpweBt().Id;
		}
		return 0L;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe static double[] oAHrnXrUxP(LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_0, byte[] P_1, byte[] P_2, int[] P_3, int[] P_4, long P_5, out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_6)
	{
		P_6 = default(LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l);
		LyjPostureAnalyserMethod.ba2ITMpONHZVq61Iwc ba2ITMpONHZVq61Iwc = new LyjPostureAnalyserMethod.ba2ITMpONHZVq61Iwc
		{
			h1Kmmkvl4P = P_0
		};
		if (P_3.Length == 4)
		{
			ba2ITMpONHZVq61Iwc.POOmKDmhJk = true;
			ba2ITMpONHZVq61Iwc.LAhmwvs7AX = P_3[2];
			ba2ITMpONHZVq61Iwc.Qx4mhhhJZ6 = P_3[3];
			ba2ITMpONHZVq61Iwc.jFZm3Qd0Q9 = P_3[0];
			ba2ITMpONHZVq61Iwc.TXhmyryDHf = P_3[1];
		}
		fixed (byte* vKMmPb535f = &P_1[0])
		{
			fixed (byte* tQwmG02sa = &P_2[0])
			{
				fixed (int* bbemA9DQvn = &P_4[0])
				{
					ba2ITMpONHZVq61Iwc.StjmLI1jLb = P_1.Length > 1;
					ba2ITMpONHZVq61Iwc.vKMmPb535f = vKMmPb535f;
					ba2ITMpONHZVq61Iwc.Q8Pmlk4vZd = P_2.Length > 1;
					ba2ITMpONHZVq61Iwc.tQwmG02sa1 = tQwmG02sa;
					ba2ITMpONHZVq61Iwc.hjSmYp9Np5 = P_4.Length > 1;
					ba2ITMpONHZVq61Iwc.PtumZ5oP9P = P_4.Length;
					ba2ITMpONHZVq61Iwc.BbemA9DQvn = bbemA9DQvn;
					ba2ITMpONHZVq61Iwc.l53mqgYdip = P_5;
					if (LyjPostureAnalyserMethod.GpPBQXlmNB(ba2ITMpONHZVq61Iwc, ref P_6))
					{
						return new double[3]
						{
							P_6.DMsmMDwGqv.x,
							P_6.DMsmMDwGqv.y,
							P_6.DMsmMDwGqv.theta
						};
					}
					return lUF6Df2RXv;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe static double[] RdyrorHPfo(LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_0, byte[] P_1, byte[] P_2, int[] P_3, int[] P_4, long P_5, out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_6)
	{
		P_6 = default(dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C);
		LyjPostureAnalyserMethod.ba2ITMpONHZVq61Iwc ba2ITMpONHZVq61Iwc = new LyjPostureAnalyserMethod.ba2ITMpONHZVq61Iwc
		{
			h1Kmmkvl4P = P_0
		};
		if (P_3.Length == 4)
		{
			ba2ITMpONHZVq61Iwc.POOmKDmhJk = true;
			ba2ITMpONHZVq61Iwc.LAhmwvs7AX = P_3[2];
			ba2ITMpONHZVq61Iwc.Qx4mhhhJZ6 = P_3[3];
			ba2ITMpONHZVq61Iwc.jFZm3Qd0Q9 = P_3[0];
			ba2ITMpONHZVq61Iwc.TXhmyryDHf = P_3[1];
		}
		fixed (byte* vKMmPb535f = &P_1.ToArray()[0])
		{
			fixed (byte* tQwmG02sa = &P_2.ToArray()[0])
			{
				fixed (int* bbemA9DQvn = &P_4[0])
				{
					ba2ITMpONHZVq61Iwc.StjmLI1jLb = P_1.Length > 1;
					ba2ITMpONHZVq61Iwc.vKMmPb535f = vKMmPb535f;
					ba2ITMpONHZVq61Iwc.Q8Pmlk4vZd = P_2.Length > 1;
					ba2ITMpONHZVq61Iwc.tQwmG02sa1 = tQwmG02sa;
					ba2ITMpONHZVq61Iwc.hjSmYp9Np5 = P_4.Length > 1;
					ba2ITMpONHZVq61Iwc.PtumZ5oP9P = P_4.Length;
					ba2ITMpONHZVq61Iwc.BbemA9DQvn = bbemA9DQvn;
					ba2ITMpONHZVq61Iwc.l53mqgYdip = P_5;
					LyjPostureAnalyserMethod.kbEB4QSitD(ba2ITMpONHZVq61Iwc, ref P_6);
					return lUF6Df2RXv;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Reset()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void YHWri8CnPM()
	{
		List<OutputCode> list = new List<OutputCode>();
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraOutputDown,
			IsEnabled = WtKre2yJmq()
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraOutputUp,
			IsEnabled = GBJr45Aoe5()
		});
		ActuatorManager.Manager.MakeOutput(list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void W9WrJrHd2V(string P_0)
	{
		ILog logger = LogManager.GetLogger("Function");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void xPprcqLELj(string P_0, object P_1)
	{
		ILog logger = LogManager.GetLogger("Function");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0 + P_1.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Correction()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		B7p6L6BNEx = new int[1];
		Oyg6PjU3Lv = new int[1];
		yRy6K27iC5 = new byte[1];
		lUF6Df2RXv = new double[3] { 0.0, 0.0, 100000.0 };
		u876stfwPF = LogManager.GetLogger("AGV");
	}
}
