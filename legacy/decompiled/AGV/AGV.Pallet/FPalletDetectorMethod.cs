using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AGV.Data;
using dHYapuAqVlsRwg7Ltur;

namespace AGV.Pallet;

internal static class FPalletDetectorMethod
{
	[StructLayout(LayoutKind.Explicit)]
	public struct d0weNJNiNhBk0eS0A2Q
	{
		[FieldOffset(0)]
		public int JKOMxdSJQ4;

		[FieldOffset(4)]
		public unsafe double* AYcM0BCr0O;

		[FieldOffset(8)]
		public unsafe double* XUsMr27yui;

		[FieldOffset(12)]
		public unsafe robotPos* VC8MokApfH;

		[FieldOffset(16)]
		public robotPos D92MDoNpf1;

		[FieldOffset(40)]
		public hMH694AkmSDimDNwtT0 HDyM4B11ir;

		[FieldOffset(44)]
		public unsafe double* BjnMhrQLAx;

		[FieldOffset(48)]
		public double GXaMWXeZVZ;

		[FieldOffset(56)]
		public bool etkMYnfxEM;

		[FieldOffset(57)]
		public bool FEAMggZ0Ia;
	}

	public struct kHG6dsNt4nAuGtvaChL
	{
		public robotPos tu3MfpYKAd;

		public int eNDMa82O4Q;

		public int sLYMpOFWED;

		public int qXiMmjSosh;

		public double YT6MQU1rLf;

		public double jdfMG2NUWe;

		public double Tk6Mv9PAfi;
	}

	[DllImport("PalletDetector.dll", EntryPoint = "_LoadParameters@4")]
	private static extern bool Rj6OKrrbVa(ref d0weNJNiNhBk0eS0A2Q P_0);

	[DllImport("PalletDetector.dll", EntryPoint = "_Reset@0")]
	public static extern void Reset();

	[DllImport("PalletDetector.dll", EntryPoint = "_RefreshData@4")]
	public static extern void NhqOVhNyCN(ref kHG6dsNt4nAuGtvaChL P_0);

	[DllImport("PalletDetector.dll", EntryPoint = "_DoPalletPoseDetection@12")]
	public static extern bool S76OSBcfrg(ref double P_0, ref double P_1, ref double P_2);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static void LUiOFhkDuI()
	{
		FPalletDetectorConfig fPalletDetectorConfig = FPalletDetectorConfig.fum30CHrG8(Configurable.SearchConfigFile("FPalletDetector"));
		double* ptr = stackalloc double[fPalletDetectorConfig.w2H3obWAKm.Length];
		uS7OnUkFHd(fPalletDetectorConfig.w2H3obWAKm, ptr);
		double* ptr2 = stackalloc double[fPalletDetectorConfig.blm3DGCl6N.Length];
		uS7OnUkFHd(fPalletDetectorConfig.blm3DGCl6N, ptr2);
		robotPos* ptr3 = stackalloc robotPos[fPalletDetectorConfig.gkJ34dt4fg.Length];
		eRsO7IkjVV(fPalletDetectorConfig.gkJ34dt4fg, ptr3);
		d0weNJNiNhBk0eS0A2Q d0weNJNiNhBk0eS0A2Q = new d0weNJNiNhBk0eS0A2Q
		{
			JKOMxdSJQ4 = fPalletDetectorConfig.yQh3rK8vhV,
			AYcM0BCr0O = ptr,
			XUsMr27yui = ptr2,
			VC8MokApfH = ptr3,
			D92MDoNpf1 = fPalletDetectorConfig.lQ73hsBjKQ,
			HDyM4B11ir = (hMH694AkmSDimDNwtT0)fPalletDetectorConfig.HwU3WSLH0j,
			GXaMWXeZVZ = fPalletDetectorConfig.bYl3gprgsh,
			etkMYnfxEM = fPalletDetectorConfig.JDb3fE7InR,
			FEAMggZ0Ia = fPalletDetectorConfig.hcM3aGbvnf
		};
		Rj6OKrrbVa(ref d0weNJNiNhBk0eS0A2Q);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static void uS7OnUkFHd(double[] P_0, double* P_1)
	{
		foreach (double num in P_0)
		{
			*P_1 = num;
			P_1++;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static void eRsO7IkjVV(robotPos[] P_0, robotPos* P_1)
	{
		foreach (robotPos robotPos in P_0)
		{
			*P_1 = robotPos;
			P_1++;
		}
	}
}
