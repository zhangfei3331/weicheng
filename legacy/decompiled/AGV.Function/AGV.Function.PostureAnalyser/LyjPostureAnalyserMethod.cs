using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using AGV.Data;
using AGV.PostureAnalyser;
using AGV.Sensor;
using SLPq3S9xTNcYOZwDfH;
using cfaTb23rbqVS2TE0qt;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class LyjPostureAnalyserMethod
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct tTvGR4j8ZI9W3CuELW
	{
		[FieldOffset(0)]
		public unsafe double* Y6tNlhZplb;

		[FieldOffset(4)]
		public unsafe double* Q7DNGTr159;

		[FieldOffset(8)]
		public unsafe double* kKvNLY5w9o;

		[FieldOffset(12)]
		public unsafe double* gDwNP4ShJx;

		[FieldOffset(16)]
		public uint stGNKLOsog;

		[FieldOffset(20)]
		public unsafe QnMOYYscuLERB1yOHm* DYLN3jq0lH;

		[FieldOffset(24)]
		public int GtPNyScEq2;

		[FieldOffset(28)]
		public int rewNwSDidS;

		[FieldOffset(32)]
		public bool uuONhtq87a;

		[FieldOffset(33)]
		public bool yghNYW2Q34;

		[FieldOffset(34)]
		public bool ElfNZFcgJ0;

		[FieldOffset(40)]
		public double UyvNAcj9dM;

		[FieldOffset(48)]
		public double KamNqAxmlo;

		[FieldOffset(56)]
		public double rRINM8u6Uo;
	}

	internal struct CW8NpLF1TrojfrnghK
	{
		public bool twUN24WeCo;

		public tTvGR4j8ZI9W3CuELW IFhNdm5XTG;

		public bool vB4NTdJHfU;

		public tTvGR4j8ZI9W3CuELW CjqNDwkVGb;

		public bool a5YNSlNMRu;

		public unsafe double* bAXN5vewS0;

		public unsafe double* H1FNsoB55e;

		public unsafe robotPos* esmN98aV0I;

		public uint LGGNO9EaME;

		public unsafe double* GpvNfYLF5J;

		public unsafe double* Tt8NnPkpV9;

		public unsafe robotPos* Jj5No1PifY;

		public bool gjBNiItilH;

		public double GLVNJfHeet;

		public double yncNco24RY;
	}

	internal struct B9XVDvHJCSeLMIvcZP
	{
		public double se5NU4TQq7;

		public double H3pNtUOqeL;

		public double G9bNCFDUXk;

		public double rnsN0SEiok;

		public int XmSNvXEY9g;

		public double UZhNuf9WDx;

		public double XySNRUdaP5;

		public double MMFNxNhHfy;

		public double wq3NEFOh2Q;

		public double UPlN71cvMv;

		public double BTiN15wpeD;

		public double EY1NjJQDfX;

		public int mSLNFVdots;
	}

	internal struct AIyeQ7Iuoprv8blXmZ
	{
		public int cmvNHNKT2U;

		public ushort R27NIJoveh;

		public ushort SHxNel87iI;

		public ushort y9jNp8S39f;

		public int RLpNVBJrMj;

		public int UgPNaQBSFK;

		public double LfGNWHRJOL;

		public bool dF5Nb0jv7S;

		public robotPos brRN84xJek;
	}

	internal struct EGrqwbehdGrd2ykldd
	{
		public int YKNNQRSAfM;

		public robotPos XGYN4FddI7;

		public bool KbsNz4K31k;

		public robotPos RMLmkV3kcq;

		public robotPos QrhmrxKMb1;

		public double Tlnm6EgIHC;

		public double qyGmB9VNBe;

		public int B78mg6Ncon;

		public double CDfmXAo6Bp;

		public robotPos I26mN4tv9L;
	}

	internal struct ba2ITMpONHZVq61Iwc
	{
		public EGrqwbehdGrd2ykldd h1Kmmkvl4P;

		public bool Q8Pmlk4vZd;

		public unsafe byte* tQwmG02sa1;

		public bool StjmLI1jLb;

		public unsafe byte* vKMmPb535f;

		public bool POOmKDmhJk;

		public int jFZm3Qd0Q9;

		public int TXhmyryDHf;

		public int LAhmwvs7AX;

		public int Qx4mhhhJZ6;

		public bool hjSmYp9Np5;

		public int PtumZ5oP9P;

		public unsafe int* BbemA9DQvn;

		public long l53mqgYdip;
	}

	[StructLayout(LayoutKind.Explicit)]
	internal struct Uay8tKV2yJmqmjfF9l
	{
		[FieldOffset(0)]
		public robotPos DMsmMDwGqv;

		[FieldOffset(24)]
		public int Cltm2Lk5lP;

		[FieldOffset(28)]
		public int UNQmdYmi5p;

		[FieldOffset(32)]
		public bool dpkmTXSEmy;

		[FieldOffset(33)]
		public bool SZomD8UroM;

		[FieldOffset(36)]
		public int Y6XmSWdy3k;

		[FieldOffset(40)]
		public int zaWm5Ne2PS;

		[FieldOffset(44)]
		public bool gtamsVf5PK;

		[FieldOffset(45)]
		public bool D61m9Lsfep;
	}

	[DllImport("LRealTimeCore.dll", EntryPoint = "_DoLocal@68")]
	public static extern int hvbBpXg3jo(AIyeQ7Iuoprv8blXmZ P_0, ref EGrqwbehdGrd2ykldd P_1);

	[DllImport("LRealTimeCore.dll", EntryPoint = "_LoadRecord@4")]
	private static extern int xAUBVKqThR(string P_0);

	[DllImport("LRealTimeCore.dll", EntryPoint = "_ResetLocal@0")]
	public static extern int LyABavi5jD();

	[DllImport("LRealTimeCore.dll", EntryPoint = "_ResetLocalAll@0")]
	public static extern int aq2BWkpDKE();

	[DllImport("LRealTimeCore.dll", EntryPoint = "_SaveRecord@8")]
	private unsafe static extern void f2FBbve0CU(byte* P_0, ref int P_1);

	[DllImport("LRealTimeCore.dll", EntryPoint = "_SetParam@104")]
	private static extern int YXRB80Q2hn(B9XVDvHJCSeLMIvcZP P_0);

	[DllImport("LCorrection.dll", EntryPoint = "_DoCorrection@204")]
	public static extern bool GpPBQXlmNB(ba2ITMpONHZVq61Iwc P_0, ref Uay8tKV2yJmqmjfF9l P_1);

	[DllImport("LCorrection.dll", EntryPoint = "DoCorrectionVer5")]
	public static extern bool kbEB4QSitD(ba2ITMpONHZVq61Iwc P_0, ref dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_1);

	[DllImport("LCorrection.dll", EntryPoint = "_ResetCorrection@0")]
	public static extern void RnrBzfoEYP();

	[DllImport("LCorrection.dll", EntryPoint = "_LoadParameters@200")]
	public static extern void RlsgkKi1Rr(CW8NpLF1TrojfrnghK P_0);

	[DllImport("LCorrection.dll", EntryPoint = "_StopCorrection@0")]
	public static extern void q4sgrHLkW2();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int lDeg6vwHFk(IDictionary<string, string> P_0)
	{
		return YXRB80Q2hn(z1NgLuodkq(P_0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static void r7TgBOkLq1(out bool P_0, out int P_1, out bool P_2, out int P_3, out bool P_4, out marker[] P_5, out marker[] P_6)
	{
		CW8NpLF1TrojfrnghK cW8NpLF1TrojfrnghK = default(CW8NpLF1TrojfrnghK);
		LCorrectionParameter lCorrectionParameter = LCorrectionParameter.LoadXml(Configurable.SearchConfigFile("CorrectionParameter"), out P_5, out P_6);
		cW8NpLF1TrojfrnghK.twUN24WeCo = lCorrectionParameter.bDownCamera;
		cW8NpLF1TrojfrnghK.IFhNdm5XTG = StugGXjaH0(lCorrectionParameter.downParamPack);
		double[] array = n6OgPUBQeF(lCorrectionParameter.downParamPack.distortion);
		double* ptr = stackalloc double[array.Length];
		TnqgNLlh8V(array, ptr);
		cW8NpLF1TrojfrnghK.IFhNdm5XTG.Q7DNGTr159 = ptr;
		double[] array2 = n6OgPUBQeF(lCorrectionParameter.downParamPack.intrinsic);
		double* ptr2 = stackalloc double[array2.Length];
		TnqgNLlh8V(array2, ptr2);
		cW8NpLF1TrojfrnghK.IFhNdm5XTG.Y6tNlhZplb = ptr2;
		double[] array3 = n6OgPUBQeF(lCorrectionParameter.downParamPack.T_base_cam);
		double* ptr3 = stackalloc double[array3.Length];
		TnqgNLlh8V(array3, ptr3);
		cW8NpLF1TrojfrnghK.IFhNdm5XTG.gDwNP4ShJx = ptr3;
		double[] array4 = n6OgPUBQeF(lCorrectionParameter.downParamPack.T_cam3d_cam2d);
		double* ptr4 = stackalloc double[array4.Length];
		TnqgNLlh8V(array4, ptr4);
		cW8NpLF1TrojfrnghK.IFhNdm5XTG.kKvNLY5w9o = ptr4;
		QnMOYYscuLERB1yOHm* ptr5 = stackalloc QnMOYYscuLERB1yOHm[lCorrectionParameter.downParamPack.KvUgKiwJTR.Length];
		xM3gm3bnDe(lCorrectionParameter.downParamPack.KvUgKiwJTR, ptr5);
		cW8NpLF1TrojfrnghK.IFhNdm5XTG.DYLN3jq0lH = ptr5;
		cW8NpLF1TrojfrnghK.vB4NTdJHfU = lCorrectionParameter.bUpCamera;
		cW8NpLF1TrojfrnghK.CjqNDwkVGb = StugGXjaH0(lCorrectionParameter.upParamPack);
		double[] array5 = n6OgPUBQeF(lCorrectionParameter.upParamPack.distortion);
		double* ptr6 = stackalloc double[array5.Length];
		TnqgNLlh8V(array5, ptr6);
		cW8NpLF1TrojfrnghK.CjqNDwkVGb.Q7DNGTr159 = ptr6;
		double[] array6 = n6OgPUBQeF(lCorrectionParameter.upParamPack.intrinsic);
		double* ptr7 = stackalloc double[array6.Length];
		TnqgNLlh8V(array6, ptr7);
		cW8NpLF1TrojfrnghK.CjqNDwkVGb.Y6tNlhZplb = ptr7;
		double[] array7 = n6OgPUBQeF(lCorrectionParameter.upParamPack.T_base_cam);
		double* ptr8 = stackalloc double[array7.Length];
		TnqgNLlh8V(array7, ptr8);
		cW8NpLF1TrojfrnghK.CjqNDwkVGb.gDwNP4ShJx = ptr8;
		double[] array8 = n6OgPUBQeF(lCorrectionParameter.upParamPack.T_cam3d_cam2d);
		double* ptr9 = stackalloc double[array8.Length];
		TnqgNLlh8V(array8, ptr9);
		cW8NpLF1TrojfrnghK.CjqNDwkVGb.kKvNLY5w9o = ptr9;
		QnMOYYscuLERB1yOHm* ptr10 = stackalloc QnMOYYscuLERB1yOHm[lCorrectionParameter.upParamPack.KvUgKiwJTR.Length];
		xM3gm3bnDe(lCorrectionParameter.upParamPack.KvUgKiwJTR, ptr10);
		cW8NpLF1TrojfrnghK.CjqNDwkVGb.DYLN3jq0lH = ptr10;
		cW8NpLF1TrojfrnghK.a5YNSlNMRu = lCorrectionParameter.bNarrowPass;
		double[] array9 = n6OgPUBQeF(lCorrectionParameter.dCnt2Dis);
		double* ptr11 = stackalloc double[array9.Length];
		TnqgNLlh8V(array9, ptr11);
		cW8NpLF1TrojfrnghK.bAXN5vewS0 = ptr11;
		double[] array10 = n6OgPUBQeF(lCorrectionParameter.dIntercept);
		double* ptr12 = stackalloc double[array10.Length];
		TnqgNLlh8V(array10, ptr12);
		cW8NpLF1TrojfrnghK.H1FNsoB55e = ptr12;
		robotPos* ptr13 = stackalloc robotPos[lCorrectionParameter.pos_laser_base.Length];
		xvlglPuspv(lCorrectionParameter.pos_laser_base, ptr13);
		cW8NpLF1TrojfrnghK.esmN98aV0I = ptr13;
		cW8NpLF1TrojfrnghK.LGGNO9EaME = (uint)lCorrectionParameter.narrowPass_pos.Length;
		double* ptr14 = stackalloc double[lCorrectionParameter.narrowPass_width.Length];
		TnqgNLlh8V(lCorrectionParameter.narrowPass_width, ptr14);
		cW8NpLF1TrojfrnghK.GpvNfYLF5J = ptr14;
		double* ptr15 = stackalloc double[lCorrectionParameter.narrowPass_length.Length];
		TnqgNLlh8V(lCorrectionParameter.narrowPass_length, ptr15);
		cW8NpLF1TrojfrnghK.Tt8NnPkpV9 = ptr15;
		robotPos* ptr16 = stackalloc robotPos[lCorrectionParameter.narrowPass_pos.Length];
		xvlglPuspv(lCorrectionParameter.narrowPass_pos, ptr16);
		cW8NpLF1TrojfrnghK.Jj5No1PifY = ptr16;
		cW8NpLF1TrojfrnghK.gjBNiItilH = lCorrectionParameter.bKalmanFilter;
		cW8NpLF1TrojfrnghK.GLVNJfHeet = lCorrectionParameter.dErrorOfCompass;
		cW8NpLF1TrojfrnghK.yncNco24RY = lCorrectionParameter.dFreq;
		RlsgkKi1Rr(cW8NpLF1TrojfrnghK);
		P_0 = cW8NpLF1TrojfrnghK.twUN24WeCo;
		P_1 = (int)cW8NpLF1TrojfrnghK.IFhNdm5XTG.UyvNAcj9dM;
		P_2 = cW8NpLF1TrojfrnghK.vB4NTdJHfU;
		P_3 = (int)cW8NpLF1TrojfrnghK.CjqNDwkVGb.UyvNAcj9dM;
		P_4 = cW8NpLF1TrojfrnghK.a5YNSlNMRu;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int zfXggGVp6V()
	{
		if (File.Exists("record.yml"))
		{
			int result = xAUBVKqThR(File.ReadAllText("record.yml"));
			File.Delete("record.yml");
			return result;
		}
		return 88080647;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static void ppmgX6a3uV()
	{
		byte[] array = new byte[256];
		int count = array.Length;
		fixed (byte* ptr = array)
		{
			f2FBbve0CU(ptr, ref count);
		}
		string contents = Encoding.ASCII.GetString(array, 0, count);
		File.WriteAllText("record.yml", contents);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static void TnqgNLlh8V(double[] P_0, double* P_1)
	{
		foreach (double num in P_0)
		{
			*P_1 = num;
			P_1++;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static void xM3gm3bnDe(QnMOYYscuLERB1yOHm[] P_0, QnMOYYscuLERB1yOHm* P_1)
	{
		foreach (QnMOYYscuLERB1yOHm qnMOYYscuLERB1yOHm in P_0)
		{
			*P_1 = qnMOYYscuLERB1yOHm;
			P_1++;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static void xvlglPuspv(robotPos[] P_0, robotPos* P_1)
	{
		foreach (robotPos robotPos in P_0)
		{
			*P_1 = robotPos;
			P_1++;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static tTvGR4j8ZI9W3CuELW StugGXjaH0(LVisionParameter P_0)
	{
		tTvGR4j8ZI9W3CuELW result = new tTvGR4j8ZI9W3CuELW
		{
			ElfNZFcgJ0 = P_0.bDraw,
			yghNYW2Q34 = P_0.bCalibration,
			uuONhtq87a = P_0.bEnableLowCost,
			UyvNAcj9dM = P_0.dFreq,
			rewNwSDidS = P_0.image_height,
			GtPNyScEq2 = P_0.image_width,
			stGNKLOsog = (uint)P_0.KvUgKiwJTR.Length,
			rRINM8u6Uo = P_0.fov_height,
			KamNqAxmlo = P_0.fov_width
		};
		if (result.rRINM8u6Uo == 0.0)
		{
			throw new ArgumentException("fov_height must not be 0", "fov_height");
		}
		if (result.KamNqAxmlo == 0.0)
		{
			throw new ArgumentException("fov_width must not be 0", "fov_width");
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static B9XVDvHJCSeLMIvcZP z1NgLuodkq(IDictionary<string, string> P_0)
	{
		B9XVDvHJCSeLMIvcZP result = new B9XVDvHJCSeLMIvcZP
		{
			wq3NEFOh2Q = SencerManager.Manager.Frequency
		};
		ISteeringCoder steeringCoder = SencerManager.Manager.Devices.OfType<ISteeringCoder>().FirstOrDefault();
		if (steeringCoder != null)
		{
			result.se5NU4TQq7 = steeringCoder.Magnification;
			result.XmSNvXEY9g = steeringCoder.SteeringZero;
		}
		WheelCoder wheelCoder = SencerManager.Manager.Devices.OfType<WheelCoder>().FirstOrDefault();
		if (wheelCoder != null)
		{
			result.H3pNtUOqeL = wheelCoder.Magnification * 1000.0;
			result.XySNRUdaP5 = wheelCoder.LeftScale;
			result.MMFNxNhHfy = wheelCoder.RightScale;
			result.UZhNuf9WDx = wheelCoder.WheelBase * 1000.0;
		}
		VelocitySensor velocitySensor = SencerManager.Manager.Devices.OfType<VelocitySensor>().FirstOrDefault();
		if (velocitySensor != null)
		{
			result.G9bNCFDUXk = velocitySensor.Magnification * 1000.0;
		}
		Gyroscope gyroscope = SencerManager.Manager.Devices.OfType<Gyroscope>().Where([MethodImpl(MethodImplOptions.NoInlining)] (Gyroscope x) =>
		{
			return x.Function == GyroscopeFunction.Z;
		}).FirstOrDefault();
		if (gyroscope != null)
		{
			result.rnsN0SEiok = gyroscope.Magnification;
		}
		if (P_0.ContainsKey("AngleCorrection1"))
		{
			result.UPlN71cvMv = double.Parse(P_0["AngleCorrection1"]);
		}
		if (P_0.ContainsKey("AngleCorrection2"))
		{
			result.BTiN15wpeD = double.Parse(P_0["AngleCorrection2"]);
		}
		if (P_0.ContainsKey("TruckType"))
		{
			result.mSLNFVdots = int.Parse(P_0["TruckType"]);
		}
		if (P_0.ContainsKey("RudderShiftY"))
		{
			result.EY1NjJQDfX = int.Parse(P_0["RudderShiftY"]);
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double[] n6OgPUBQeF(string P_0)
	{
		return P_0.Split(new char[1] { ',' }).Select([MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
		{
			return double.Parse(item);
		}).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LyjPostureAnalyserMethod()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
