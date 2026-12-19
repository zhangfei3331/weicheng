using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using As8DsSUnII35Q2cBfj0;
using BwgPTRUIC699GDxxQlq;
using CJKkg9ATl2gTrttmT7B;
using UGUyyeAiNJHOt8wabxg;
using hNVhfoNY7cpAMwaF6Si;
using jHcJtfAAMWxYBmxd1xQ;

namespace AGV.Pallet;

internal class ForkingPerceptionMethod
{
	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_loadParames@20")]
	public static extern int MhbyfbKZEI(HyYZKiA8qX6rlcnkFcv P_0);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_config@4")]
	public static extern bool config(int mode);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_moveAndScanConfig@8")]
	public static extern bool GfoyaDwgll(MODE P_0, float P_1);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendData@64")]
	public static extern void GCVypYHyyk(FT4HQuUddhodCb6TIsk P_0, ref kOqlxcAUh6V48o7q7pR P_1, int P_2);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendDataForMoveScan@80")]
	public unsafe static extern void KgrymWds2Y(FT4HQuUddhodCb6TIsk P_0, ref kOqlxcAUh6V48o7q7pR P_1, int P_2, byte* P_3, ref int P_4, Argument* P_5, ref int P_6);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void fpvyQD2KKE(MODE P_0)
	{
		config((int)P_0);
	}

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendDataForSafetyCheck@4")]
	public static extern int mxDyG8kwWS(P4GiMLUz7a7hHXqfkwX P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static FT4HQuUddhodCb6TIsk RPjyvkN6va(float P_0 = float.NaN)
	{
		if (float.IsNaN(P_0))
		{
			return new FT4HQuUddhodCb6TIsk
			{
				P25yz1E6mi = 0L,
				EO93Tprbi9 = 0,
				vYT38tH1Jw = new T5ji97UFUysua3pr6Dv
				{
					tISyVswFsW = App.AGV.PostureAnalyser.Odometer.X * 1000.0,
					ttFySVNJP0 = App.AGV.PostureAnalyser.Odometer.Y * 1000.0,
					GtryFJlWye = App.AGV.PostureAnalyser.Odometer.Theata
				},
				KFC3iN1asW = L2pyMGWrUh(App.AGV.kpDb49tlZJ().LiftX),
				jIq3t2H892 = L2pyMGWrUh(App.AGV.kpDb49tlZJ().LiftY),
				ab43NIGBoc = L2pyMGWrUh(App.AGV.kpDb49tlZJ().LiftHeight),
				isq3U7skYZ = 0
			};
		}
		return new FT4HQuUddhodCb6TIsk
		{
			P25yz1E6mi = 0L,
			EO93Tprbi9 = 0,
			vYT38tH1Jw = new T5ji97UFUysua3pr6Dv
			{
				tISyVswFsW = App.AGV.PostureAnalyser.Odometer.X * 1000.0,
				ttFySVNJP0 = App.AGV.PostureAnalyser.Odometer.Y * 1000.0,
				GtryFJlWye = App.AGV.PostureAnalyser.Odometer.Theata
			},
			KFC3iN1asW = L2pyMGWrUh(App.AGV.kpDb49tlZJ().LiftX),
			jIq3t2H892 = L2pyMGWrUh(App.AGV.kpDb49tlZJ().LiftY),
			ab43NIGBoc = L2pyMGWrUh(P_0),
			isq3U7skYZ = 0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static float L2pyMGWrUh(double P_0)
	{
		if (double.IsNaN(P_0))
		{
			return 0f;
		}
		return (float)P_0 * 1000f;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static kOqlxcAUh6V48o7q7pR lTqyslXT0v(int P_0)
	{
		int* mtm35ODfpm = stackalloc int[10];
		int* oo73l49FC = stackalloc int[10];
		FT4HQuUddhodCb6TIsk fT4HQuUddhodCb6TIsk = RPjyvkN6va();
		kOqlxcAUh6V48o7q7pR result = new kOqlxcAUh6V48o7q7pR
		{
			Mtm35ODfpm = mtm35ODfpm,
			Oo73l49FC5 = oo73l49FC
		};
		GCVypYHyyk(fT4HQuUddhodCb6TIsk, ref result, P_0);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static kOqlxcAUh6V48o7q7pR V3cy1ewIZH(int P_0)
	{
		int* mtm35ODfpm = stackalloc int[10];
		int* oo73l49FC = stackalloc int[10];
		int num = 20;
		Argument* ptr = stackalloc Argument[num];
		int num2 = 20;
		byte* ptr2 = stackalloc byte[(int)(uint)num2];
		FT4HQuUddhodCb6TIsk fT4HQuUddhodCb6TIsk = RPjyvkN6va();
		kOqlxcAUh6V48o7q7pR result = new kOqlxcAUh6V48o7q7pR
		{
			Mtm35ODfpm = mtm35ODfpm,
			Oo73l49FC5 = oo73l49FC
		};
		KgrymWds2Y(fT4HQuUddhodCb6TIsk, ref result, P_0, ptr2, ref num2, ptr, ref num);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string XviyE3FQ0j(Argument P_0)
	{
		return new string(new char[16]
		{
			(char)P_0.key0,
			(char)P_0.key1,
			(char)P_0.key2,
			(char)P_0.key3,
			(char)P_0.key4,
			(char)P_0.key5,
			(char)P_0.key6,
			(char)P_0.key7,
			(char)P_0.key8,
			(char)P_0.key9,
			(char)P_0.key10,
			(char)P_0.key11,
			(char)P_0.key12,
			(char)P_0.key13,
			(char)P_0.key14,
			(char)P_0.key15
		}.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (char item) =>
		{
			return item != '\0';
		}).ToArray());
	}

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendDataForSafetyCheck@4")]
	public static extern int WDEyCkKS8v(int P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForkingPerceptionMethod()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
