using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using ExdH0YjEWlhtWMuY6m;

namespace mUAaNha6TF6pnUtDRS;

internal class V7ECKZWNPoqY4so9Yt
{
	internal class IBeGMYQ3h6xquPGsKB : Attribute
	{
		internal class kFjlpuLKqcylQm1HRv<WIc8tPi0v0vFSNrdrH>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public kFjlpuLKqcylQm1HRv()
			{
				K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[IBeGMYQ3h6xquPGsKB(typeof(kFjlpuLKqcylQm1HRv<object>[]))]
		public IBeGMYQ3h6xquPGsKB(object P_0)
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}
	}

	internal class Iy4ImhUmITA9tVfbxB
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (mZ52uvBDQc(Convert.ToBase64String(pGd2muaMBw.GetName().GetPublicKeyToken()), " ") != "  ")
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
		internal static string mZ52uvBDQc(string P_0, string P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(P_0);
			byte[] array = bytes;
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = WlKtSdgH7k(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = irft5Tv8JX();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Iy4ImhUmITA9tVfbxB()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint Iuwr6oJC7A19CkTewG(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr blphd5R33q8Fb1P2fw();

	internal struct fvavard8huW1BwKIBd
	{
		internal bool hfN2n5VxwS;

		internal byte[] yjx2H93ocp;
	}

	[Flags]
	private enum Q2j8jobKpVjwS1F5TW
	{

	}

	private static Assembly pGd2muaMBw;

	private static bool t9Y2EmoESd;

	private static byte[] Vp52F2bYfx;

	private static byte[] S0y2fuv3be;

	private static int I9c24GFssG;

	private static bool yc62TP37cy;

	private static int vCm2WbPtqR;

	internal static Iuwr6oJC7A19CkTewG p602QyXc57;

	private static int dnn2UunVA6;

	private static bool ySP2J1SjYc;

	private static bool GDQ2Ra8pcW;

	private static int[] FGN272nCfg;

	private static IntPtr B7B2bLeo7K;

	private static IntPtr eaS2wi0tTU;

	private static int vn12dhwJFX;

	private static uint[] LxI2NlAM0j;

	private static IntPtr xlg2DFWRAj;

	private static byte[] FlT2h6AU52;

	private static object b182oCynaB;

	internal static Iuwr6oJC7A19CkTewG Cju2L97ySf;

	private static bool hqg2PTjl8C;

	private static bool wtx2rEc6xR;

	private static SortedList E022ARSdU7;

	private static byte[] SPa2CIbiGY;

	private static long iGs2aZpING;

	[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
	private static bool xNl2ecPwam;

	internal static Hashtable zTY2j14sky;

	private static long x5Q2ijhPQS;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static V7ECKZWNPoqY4so9Yt()
	{
		wtx2rEc6xR = false;
		pGd2muaMBw = typeof(V7ECKZWNPoqY4so9Yt).Assembly;
		LxI2NlAM0j = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		t9Y2EmoESd = false;
		hqg2PTjl8C = false;
		Vp52F2bYfx = new byte[0];
		S0y2fuv3be = new byte[0];
		FlT2h6AU52 = new byte[0];
		SPa2CIbiGY = new byte[0];
		eaS2wi0tTU = IntPtr.Zero;
		xlg2DFWRAj = IntPtr.Zero;
		b182oCynaB = new string[0];
		FGN272nCfg = new int[0];
		I9c24GFssG = 1;
		yc62TP37cy = false;
		E022ARSdU7 = new SortedList();
		vCm2WbPtqR = 0;
		iGs2aZpING = 0L;
		p602QyXc57 = null;
		Cju2L97ySf = null;
		x5Q2ijhPQS = 0L;
		dnn2UunVA6 = 0;
		ySP2J1SjYc = false;
		GDQ2Ra8pcW = false;
		vn12dhwJFX = 0;
		B7B2bLeo7K = IntPtr.Zero;
		xNl2ecPwam = false;
		zTY2j14sky = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void qH8F240paHWto()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] iYZt9vUmx0(byte[] P_0)
	{
		uint[] array = new uint[16];
		int num = 448 - P_0.Length * 8 % 512;
		uint num2 = (uint)((num + 512) % 512);
		if (num2 == 0)
		{
			num2 = 512u;
		}
		uint num3 = (uint)(P_0.Length + num2 / 8 + 8);
		ulong num4 = (ulong)P_0.Length * 8uL;
		byte[] array2 = new byte[num3];
		for (int i = 0; i < P_0.Length; i++)
		{
			array2[i] = P_0[i];
		}
		array2[P_0.Length] |= 128;
		for (int num5 = 8; num5 > 0; num5--)
		{
			array2[num3 - num5] = (byte)((num4 >> (8 - num5) * 8) & 0xFF);
		}
		uint num6 = (uint)(array2.Length * 8) / 32u;
		uint num7 = 1732584193u;
		uint num8 = 4023233417u;
		uint num9 = 2562383102u;
		uint num10 = 271733878u;
		for (uint num11 = 0u; num11 < num6 / 16; num11++)
		{
			uint num12 = num11 << 6;
			for (uint num13 = 0u; num13 < 61; num13 += 4)
			{
				array[num13 >> 2] = (uint)((array2[num12 + (num13 + 3)] << 24) | (array2[num12 + (num13 + 2)] << 16) | (array2[num12 + (num13 + 1)] << 8) | array2[num12 + num13]);
			}
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			uint num17 = num10;
			tRytOHQab9(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			tRytOHQab9(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			tRytOHQab9(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			tRytOHQab9(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			tRytOHQab9(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			tRytOHQab9(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			tRytOHQab9(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			tRytOHQab9(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			tRytOHQab9(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			tRytOHQab9(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			tRytOHQab9(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			tRytOHQab9(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			tRytOHQab9(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			tRytOHQab9(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			tRytOHQab9(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			tRytOHQab9(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			Rt3tGJBAmv(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			Rt3tGJBAmv(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			Rt3tGJBAmv(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			Rt3tGJBAmv(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			Rt3tGJBAmv(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			Rt3tGJBAmv(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			Rt3tGJBAmv(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			Rt3tGJBAmv(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			Rt3tGJBAmv(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			Rt3tGJBAmv(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			Rt3tGJBAmv(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			Rt3tGJBAmv(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			Rt3tGJBAmv(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			Rt3tGJBAmv(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			Rt3tGJBAmv(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			Rt3tGJBAmv(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			pKEt1uw88U(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			pKEt1uw88U(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			pKEt1uw88U(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			pKEt1uw88U(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			pKEt1uw88U(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			pKEt1uw88U(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			pKEt1uw88U(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			pKEt1uw88U(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			pKEt1uw88U(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			pKEt1uw88U(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			pKEt1uw88U(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			pKEt1uw88U(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			pKEt1uw88U(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			pKEt1uw88U(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			pKEt1uw88U(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			pKEt1uw88U(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			kIdt0xOYHw(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			kIdt0xOYHw(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			kIdt0xOYHw(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			kIdt0xOYHw(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			kIdt0xOYHw(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			kIdt0xOYHw(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			kIdt0xOYHw(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			kIdt0xOYHw(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			kIdt0xOYHw(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			kIdt0xOYHw(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			kIdt0xOYHw(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			kIdt0xOYHw(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			kIdt0xOYHw(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			kIdt0xOYHw(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			kIdt0xOYHw(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			kIdt0xOYHw(ref num8, num9, num10, num7, 9u, 21, 64u, array);
			num7 += num14;
			num8 += num15;
			num9 += num16;
			num10 += num17;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num10), 0, array3, 12, 4);
		return array3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void tRytOHQab9(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + SpVt6xF9MG(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + LxI2NlAM0j[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Rt3tGJBAmv(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + SpVt6xF9MG(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + LxI2NlAM0j[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void pKEt1uw88U(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + SpVt6xF9MG(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + LxI2NlAM0j[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void kIdt0xOYHw(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + SpVt6xF9MG(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + LxI2NlAM0j[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint SpVt6xF9MG(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool qjEtqabXbt()
	{
		if (!t9Y2EmoESd)
		{
			nCttVv66bI();
			t9Y2EmoESd = true;
		}
		return hqg2PTjl8C;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm irft5Tv8JX()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (qjEtqabXbt())
		{
			return new AesCryptoServiceProvider();
		}
		try
		{
			return new RijndaelManaged();
		}
		catch
		{
			return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void nCttVv66bI()
	{
		try
		{
			hqg2PTjl8C = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] WlKtSdgH7k(byte[] P_0)
	{
		if (!qjEtqabXbt())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return iYZt9vUmx0(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint vZMtpJUO1y(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
	internal static string NYCtkYmMYg(int P_0)
	{
		int num = 403;
		if (!YaiwWyGXrbq7Hci7MU())
		{
			goto IL_1647;
		}
		goto IL_353b;
		IL_1647:
		byte[] array = default(byte[]);
		int num6 = default(int);
		byte[] array2 = default(byte[]);
		byte[] array4 = default(byte[]);
		byte[] array3 = default(byte[]);
		int num7 = default(int);
		uint num17 = default(uint);
		int num32 = default(int);
		int num8 = default(int);
		int num9 = default(int);
		int num13 = default(int);
		int num14 = default(int);
		int num4 = default(int);
		int num12 = default(int);
		BinaryReader binaryReader = default(BinaryReader);
		uint num20 = default(uint);
		uint num35 = default(uint);
		byte[] array5 = default(byte[]);
		int num15 = default(int);
		uint num21 = default(uint);
		uint num33 = default(uint);
		int num10 = default(int);
		byte[] array6 = default(byte[]);
		uint num16 = default(uint);
		CryptoStream cryptoStream = default(CryptoStream);
		byte[] array7 = default(byte[]);
		uint num34 = default(uint);
		int num31 = default(int);
		int num18 = default(int);
		MemoryStream memoryStream = default(MemoryStream);
		int num11 = default(int);
		ICryptoTransform transform = default(ICryptoTransform);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		int num3 = default(int);
		uint num19 = default(uint);
		while (true)
		{
			IL_1647_2:
			int num2 = num;
			while (true)
			{
				int num5;
				switch (num2)
				{
				case 33:
					array[16] = 101;
					num = 234;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 214;
				case 214:
					num6 = 88 + 23;
					num = 182;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 32;
				case 32:
					array2[4] = 106;
					num5 = 281;
					goto IL_1643;
				case 148:
					array[3] = 112;
					num5 = 390;
					goto IL_1643;
				case 132:
					array[13] = (byte)num6;
					num2 = 267;
					continue;
				case 26:
					array[4] = 8;
					num5 = 199;
					goto IL_1643;
				case 312:
					array4[13] = array3[6];
					num2 = 316;
					continue;
				case 396:
					array[30] = (byte)num6;
					num = 129;
					goto IL_1647_2;
				case 340:
					num7 = 248 - 82;
					num = 66;
					goto IL_1647_2;
				case 35:
					num17 <<= 8;
					num = 117;
					goto IL_1647_2;
				case 359:
					num32++;
					num2 = 98;
					continue;
				case 229:
					array2[1] = 35;
					num = 60;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 276;
				case 276:
				case 397:
					if (num8 >= num9)
					{
						num2 = 324;
						continue;
					}
					num13 = num8 % num14;
					goto case 220;
				case 27:
					array[13] = (byte)num6;
					num = 222;
					goto IL_1647_2;
				case 374:
					array[20] = (byte)num4;
					num = 113;
					goto IL_1647_2;
				case 135:
					array[28] = (byte)num4;
					num2 = 80;
					continue;
				case 92:
					num6 = 81 - 73;
					num5 = 216;
					goto IL_1643;
				case 419:
					num4 = 161 - 79;
					num = 248;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 212;
				case 212:
					array[12] = 17;
					num2 = 237;
					continue;
				case 343:
					array[19] = (byte)num6;
					num = 166;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 412;
				case 412:
					num6 = 96 + 49;
					num5 = 396;
					goto IL_1643;
				case 99:
					num7 = 103 + 100;
					num = 394;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 361;
				case 361:
					if (num12 > 0)
					{
						num2 = 82;
						continue;
					}
					goto case 170;
				case 201:
					array[6] = 156;
					num5 = 192;
					goto IL_1643;
				case 228:
					binaryReader = new BinaryReader((Stream)YwsWCMaNrlFEF9EsdI(pGd2muaMBw, "bqGulXOUWa2bmxAmeP.IeW4YR0vE06fmH3jL4"));
					num = 378;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 178;
				case 178:
					array[25] = 128;
					num5 = 140;
					goto IL_1643;
				case 257:
					array2[5] = 130;
					num = 2;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 261;
				case 309:
					array[22] = 163;
					num2 = 52;
					continue;
				case 110:
					num4 = 222 - 74;
					num2 = 149;
					continue;
				case 125:
					num6 = 30 - 16;
					num5 = 219;
					goto IL_1643;
				case 330:
					num4 = 126 - 42;
					num2 = 83;
					continue;
				case 113:
					array[20] = 122;
					num = 346;
					goto IL_1647_2;
				case 133:
					array[3] = 129;
					num2 = 407;
					continue;
				case 98:
				case 292:
					if (num32 >= num12)
					{
						num = 274;
						if (0 == 0)
						{
							goto IL_1647_2;
						}
						goto case 244;
					}
					if (num32 > 0)
					{
						num = 277;
						goto IL_1647_2;
					}
					goto case 414;
				case 244:
					if (num12 > 0)
					{
						num = 112;
						goto IL_1647_2;
					}
					goto IL_0996;
				case 307:
					array[10] = 55;
					num2 = 368;
					continue;
				case 107:
					num4 = 108 + 41;
					num5 = 352;
					goto IL_1643;
				case 384:
					array2[4] = 157;
					num = 89;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 61;
				case 61:
					array[26] = 153;
					num = 323;
					goto IL_1647_2;
				case 398:
					array[23] = 176;
					num2 = 264;
					continue;
				case 383:
					array2[3] = (byte)num7;
					num = 304;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 66;
				case 66:
					array2[0] = (byte)num7;
					num5 = 318;
					goto IL_1643;
				case 19:
					array2[5] = 158;
					num5 = 273;
					goto IL_1643;
				case 11:
					iYSCmclpjDH3R1FqGU(binaryReader);
					num = 365;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 8;
				case 8:
				case 58:
					num8++;
					num = 276;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 65;
				case 323:
					num4 = 187 - 62;
					num5 = 206;
					goto IL_1643;
				case 128:
					num20 = 0u;
					num5 = 115;
					goto IL_1643;
				case 251:
					array2[1] = (byte)num7;
					num2 = 405;
					continue;
				case 74:
					array[11] = 148;
					num5 = 391;
					goto IL_1643;
				case 394:
					array2[8] = (byte)num7;
					num = 335;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 393;
				case 393:
					array3 = (byte[])l6hyWIeyLHbpQFB7qT(o1fNfHjljlrJyR2prY(pGd2muaMBw));
					num5 = 0;
					goto IL_1643;
				case 41:
					array[0] = (byte)num4;
					num = 254;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 207;
				case 207:
					num4 = 102 + 31;
					num5 = 385;
					goto IL_1643;
				case 291:
					num4 = 116 - 73;
					num = 81;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 85;
				case 171:
					array[31] = (byte)num4;
					num2 = 286;
					continue;
				case 52:
					num6 = 128 - 42;
					num = 293;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 278;
				case 184:
					array2[13] = 143;
					num = 51;
					goto IL_1647_2;
				case 267:
					array[14] = 164;
					num2 = 142;
					continue;
				case 243:
					array2[0] = 252;
					num = 90;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 205;
				case 234:
					num6 = 169 - 56;
					num2 = 258;
					continue;
				case 204:
					num4 = 175 - 58;
					num5 = 302;
					goto IL_1643;
				case 418:
					num4 = 192 - 64;
					num5 = 371;
					goto IL_1643;
				case 25:
					num35 = 0u;
					num = 198;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 45;
				case 45:
					yMZIoQ5ulOmaJeg5Wu(array4);
					num5 = 393;
					goto IL_1643;
				case 264:
					num4 = 144 - 48;
					num = 409;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 172;
				case 172:
					array[0] = (byte)num4;
					num = 134;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 410;
				case 410:
					array[29] = 132;
					num = 408;
					goto IL_1647_2;
				case 283:
					array2[10] = 134;
					num2 = 260;
					continue;
				case 193:
					array[27] = 116;
					num2 = 269;
					continue;
				case 237:
					array[13] = 86;
					num2 = 326;
					continue;
				case 366:
					num4 = 201 - 67;
					num = 188;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 353;
				case 353:
					num6 = 165 - 55;
					num2 = 343;
					continue;
				case 36:
					array5[num15 + 1] = (byte)((num21 & 0xFF00) >> 8);
					num2 = 7;
					continue;
				case 422:
					array[21] = (byte)num4;
					num = 230;
					goto IL_1647_2;
				case 240:
					num4 = 79 + 113;
					num = 34;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 268;
				case 268:
					array[0] = (byte)num6;
					num5 = 325;
					goto IL_1643;
				case 249:
					break;
				case 375:
					num4 = 212 - 70;
					num = 247;
					goto IL_1647_2;
				case 9:
					array[21] = (byte)num4;
					num = 72;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 174;
				case 174:
					array2[14] = (byte)num7;
					num5 = 322;
					goto IL_1643;
				case 198:
					num33 = 0u;
					num = 361;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 65;
				case 65:
					num6 = 34 + 17;
					num = 27;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 165;
				case 165:
					array2[10] = 228;
					num2 = 131;
					continue;
				case 181:
					array[31] = (byte)num6;
					num = 107;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 305;
				case 305:
					array[27] = 134;
					num5 = 193;
					goto IL_1643;
				case 332:
					array[26] = (byte)num4;
					num = 62;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 116;
				case 116:
					array[31] = 198;
					num = 406;
					goto IL_1647_2;
				case 363:
					array[21] = 162;
					num5 = 5;
					goto IL_1643;
				case 22:
					num7 = 136 - 79;
					num = 87;
					goto IL_1647_2;
				case 70:
					array[20] = (byte)num6;
					num5 = 125;
					goto IL_1643;
				case 167:
					array[12] = 155;
					num2 = 1;
					continue;
				case 91:
					num6 = 206 - 68;
					num5 = 152;
					goto IL_1643;
				case 147:
					array2[2] = (byte)num10;
					num2 = 265;
					continue;
				case 334:
					num4 = 94 + 122;
					num5 = 67;
					goto IL_1643;
				case 222:
					num4 = 116 + 79;
					num = 209;
					goto IL_1647_2;
				case 345:
					num7 = 132 - 28;
					num = 236;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 391;
				case 391:
					array[12] = 162;
					num2 = 167;
					continue;
				case 57:
					array[0] = (byte)num6;
					num = 207;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 294;
				case 294:
					array2[14] = 144;
					num5 = 386;
					goto IL_1643;
				case 50:
					num7 = 158 - 52;
					num = 174;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 306;
				case 318:
					array2[0] = 64;
					num = 243;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 144;
				case 408:
					array[29] = 134;
					num = 418;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 286;
				case 286:
					array6 = array;
					num = 376;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 143;
				case 143:
					array2[7] = 226;
					num5 = 122;
					goto IL_1643;
				case 112:
					num16 = num20 ^ num33;
					num2 = 139;
					continue;
				case 186:
					num10 = 76 + 116;
					num2 = 387;
					continue;
				case 51:
					array2[13] = 237;
					num5 = 194;
					goto IL_1643;
				case 1:
					do
					{
						array[12] = 113;
						num = 262;
					}
					while (YaiwWyGXrbq7Hci7MU());
					goto IL_1647_2;
				case 388:
					DEGmh3rd92Es0vcuk6(cryptoStream, array7, 0, array7.Length);
					num = 278;
					goto IL_1647_2;
				case 17:
					num7 = 245 - 81;
					num = 21;
					goto IL_1647_2;
				case 170:
					num34 = 0u;
					num = 136;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 61;
				case 223:
					array[17] = 112;
					num = 238;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 331;
				case 331:
					array[10] = (byte)num4;
					num = 307;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 59;
				case 297:
					array[16] = 128;
					num5 = 411;
					goto IL_1643;
				case 202:
					array[9] = 65;
					num = 249;
					goto IL_1647_2;
				case 347:
					array[7] = (byte)num4;
					num = 168;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 48;
				case 48:
					array7 = (byte[])xVasxCVGjII2LUJg9W(binaryReader, (int)xDdn90ffRCHLvSwWMk(MVrPv4JkknKJqnV3BZ(binaryReader)));
					num = 11;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 5;
				case 5:
					num4 = 152 - 50;
					num = 9;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 237;
				case 300:
					array4[11] = array3[5];
					num = 312;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 59;
				case 93:
					array2[11] = (byte)num7;
					num = 310;
					goto IL_1647_2;
				case 209:
					array[13] = (byte)num4;
					num2 = 95;
					continue;
				case 196:
					num31++;
					num2 = 303;
					continue;
				case 69:
					num18 = 0;
					num2 = 298;
					continue;
				case 67:
					array[23] = (byte)num4;
					num = 404;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 126;
				case 126:
					array[8] = (byte)num6;
					num = 301;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 132;
				case 308:
					num4 = 108 + 52;
					num = 347;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 168;
				case 168:
					array[7] = 47;
					num = 20;
					goto IL_1647_2;
				case 117:
					num18 += 8;
					num5 = 163;
					goto IL_1643;
				case 256:
					array[2] = 94;
					num5 = 53;
					goto IL_1643;
				case 138:
					if (num12 <= 0)
					{
						goto IL_0e71;
					}
					num = 242;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 336;
				case 336:
					num9 = array7.Length / 4;
					num2 = 211;
					continue;
				case 217:
					num4 = 39 + 102;
					num = 171;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 34;
				case 34:
					array[11] = (byte)num4;
					num = 74;
					goto IL_1647_2;
				case 355:
					array2[12] = (byte)num10;
					num2 = 22;
					continue;
				case 38:
					array2[9] = 20;
					num = 55;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 23;
				case 23:
					array2[15] = 54;
					num2 = 6;
					continue;
				case 250:
					num4 = 52 + 72;
					num = 109;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 173;
				case 173:
					array4[9] = array3[4];
					num5 = 300;
					goto IL_1643;
				case 421:
					array[2] = (byte)num4;
					num = 256;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 97;
				case 97:
					num20 += num35;
					num = 320;
					goto IL_1647_2;
				case 73:
					array[15] = 129;
					num = 183;
					goto IL_1647_2;
				case 151:
					array[9] = 131;
					num = 202;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 285;
				case 197:
					array[3] = 168;
					num = 133;
					goto IL_1647_2;
				case 329:
					array2[6] = 125;
					num2 = 345;
					continue;
				case 210:
					array[15] = (byte)num4;
					num5 = 73;
					goto IL_1643;
				case 306:
					num10 = 97 + 110;
					num5 = 295;
					goto IL_1643;
				case 365:
					array = new byte[32];
					num5 = 118;
					goto IL_1643;
				case 137:
					array[19] = (byte)num6;
					num5 = 252;
					goto IL_1643;
				case 3:
					num4 = 140 + 79;
					num = 327;
					goto IL_1647_2;
				case 230:
					array[21] = 92;
					num = 363;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 362;
				case 362:
					array[22] = (byte)num6;
					num2 = 226;
					continue;
				case 399:
					num6 = 84 + 108;
					num5 = 150;
					goto IL_1643;
				case 246:
					num34 = (uint)(num13 * 4);
					num = 46;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 2;
				case 2:
					num7 = 134 - 124;
					num5 = 15;
					goto IL_1643;
				case 81:
					array[14] = (byte)num4;
					num = 195;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 211;
				case 211:
					array5 = new byte[array7.Length];
					num = 372;
					goto IL_1647_2;
				case 205:
					num6 = 140 - 46;
					num = 189;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 166;
				case 166:
					num6 = 87 + 66;
					num5 = 235;
					goto IL_1643;
				case 310:
					array2[12] = 55;
					num5 = 24;
					goto IL_1643;
				case 177:
					num6 = 131 - 43;
					num = 395;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 327;
				case 327:
					array[30] = (byte)num4;
					num2 = 153;
					continue;
				case 409:
					array[23] = (byte)num4;
					num2 = 104;
					continue;
				case 407:
					num4 = 99 - 4;
					num = 145;
					goto IL_1647_2;
				case 278:
					pvS6j00t8WgBj79n6S(cryptoStream);
					num = 259;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 152;
				case 152:
					array[30] = (byte)num6;
					num5 = 3;
					goto IL_1643;
				case 245:
					array[1] = 35;
					num = 282;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 341;
				case 341:
					num4 = 100 + 119;
					num = 37;
					goto IL_1647_2;
				case 68:
					array[21] = (byte)num6;
					num5 = 101;
					goto IL_1643;
				case 188:
					array[1] = (byte)num4;
					num = 146;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 357;
				case 357:
					array[8] = (byte)num6;
					num = 151;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 206;
				case 206:
					array[26] = (byte)num4;
					num = 215;
					goto IL_1647_2;
				case 224:
					array2[14] = (byte)num7;
					num = 261;
					goto IL_1647_2;
				case 356:
					array4[1] = array3[0];
					num2 = 288;
					continue;
				case 162:
					kCHw9HQgeb8j97CgXB(cryptoStream);
					num = 233;
					goto IL_1647_2;
				case 281:
					num7 = 83 + 42;
					num = 86;
					goto IL_1647_2;
				case 213:
					if (P_0 == -1)
					{
						num5 = 43;
						goto IL_1643;
					}
					goto case 360;
				case 47:
					num10 = 176 - 58;
					num2 = 289;
					continue;
				case 411:
					array[16] = 109;
					num = 223;
					goto IL_1647_2;
				case 53:
					array[2] = 99;
					num2 = 157;
					continue;
				case 106:
					array[5] = 129;
					num2 = 341;
					continue;
				case 238:
					array[17] = 168;
					num5 = 401;
					goto IL_1643;
				case 95:
					num6 = 148 - 118;
					num = 132;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 375;
				case 200:
					num17 = 255u;
					num = 69;
					goto IL_1647_2;
				case 326:
					array[13] = 141;
					num5 = 330;
					goto IL_1643;
				case 141:
					num4 = 26 + 111;
					num = 332;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 312;
				case 335:
					num10 = 106 + 2;
					num2 = 239;
					continue;
				case 158:
					array2[9] = (byte)num7;
					num = 40;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 67;
				case 30:
					array2[14] = (byte)num10;
					num5 = 186;
					goto IL_1643;
				case 221:
					array2[2] = 201;
					num2 = 314;
					continue;
				case 102:
					num7 = 103 + 47;
					num = 271;
					goto IL_1647_2;
				case 191:
					array2[9] = (byte)num7;
					num = 38;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 80;
				case 80:
					num6 = 69 + 93;
					goto case 164;
				default:
					num5 = 164;
					goto IL_1643;
				case 360:
					num12 = array7.Length % 4;
					num = 336;
					goto IL_1647_2;
				case 406:
					num6 = 92 + 58;
					num5 = 181;
					goto IL_1643;
				case 322:
					num7 = 126 - 42;
					num2 = 224;
					continue;
				case 156:
					array[11] = (byte)num4;
					num5 = 177;
					goto IL_1643;
				case 258:
					array[16] = (byte)num6;
					num5 = 402;
					goto IL_1643;
				case 83:
					array[13] = (byte)num4;
					num = 65;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 38;
				case 401:
					num4 = 54 + 50;
					num = 180;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 215;
				case 215:
					array[26] = 110;
					num = 76;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 266;
				case 266:
					num4 = 128 - 42;
					num5 = 284;
					goto IL_1643;
				case 82:
					num9++;
					num5 = 170;
					goto IL_1643;
				case 85:
					array2[14] = (byte)num10;
					num5 = 50;
					goto IL_1643;
				case 304:
					array2[3] = 99;
					num2 = 337;
					continue;
				case 342:
					num7 = 167 - 55;
					num5 = 317;
					goto IL_1643;
				case 101:
					num4 = 26 + 119;
					num2 = 130;
					continue;
				case 42:
					kCHw9HQgeb8j97CgXB(memoryStream);
					num5 = 162;
					goto IL_1643;
				case 395:
					array[11] = (byte)num6;
					num2 = 420;
					continue;
				case 18:
					num4 = 139 - 46;
					num = 59;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 368;
				case 368:
					num4 = 39 + 100;
					num5 = 108;
					goto IL_1643;
				case 339:
					array[30] = 196;
					num2 = 412;
					continue;
				case 219:
					array[20] = (byte)num6;
					num = 114;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 290;
				case 290:
					array2[2] = 51;
					num2 = 221;
					continue;
				case 208:
					array4[5] = array3[2];
					num5 = 31;
					goto IL_1643;
				case 153:
					array[31] = 45;
					num = 116;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 403;
				case 403:
					if (FlT2h6AU52.Length == 0)
					{
						num = 228;
						if (0 == 0)
						{
							goto IL_1647_2;
						}
						goto case 24;
					}
					goto case 270;
				case 24:
					array2[12] = 181;
					num = 159;
					goto IL_1647_2;
				case 354:
					array2[1] = (byte)num10;
					num5 = 78;
					goto IL_1643;
				case 12:
					num6 = 214 - 71;
					num5 = 126;
					goto IL_1643;
				case 289:
					array2[4] = (byte)num10;
					num = 384;
					goto IL_1647_2;
				case 414:
					num33 |= array7[^(1 + num32)];
					num5 = 359;
					goto IL_1643;
				case 40:
					num7 = 100 + 112;
					num5 = 191;
					goto IL_1643;
				case 320:
					num32 = 0;
					num5 = 292;
					goto IL_1643;
				case 150:
					array[0] = (byte)num6;
					num = 176;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 349;
				case 349:
					array[2] = (byte)num6;
					num5 = 375;
					goto IL_1643;
				case 254:
					array[1] = 132;
					num5 = 245;
					goto IL_1643;
				case 373:
					array[15] = (byte)num6;
					num = 33;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 139;
				case 139:
					num11 = 0;
					num = 39;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 387;
				case 100:
					array2[8] = 140;
					num = 99;
					goto IL_1647_2;
				case 160:
					array[27] = 102;
					num5 = 358;
					goto IL_1643;
				case 28:
					array2[3] = (byte)num10;
					num2 = 71;
					continue;
				case 233:
					array7 = FlT2h6AU52;
					num2 = 360;
					continue;
				case 236:
					array2[6] = (byte)num7;
					num5 = 306;
					goto IL_1643;
				case 239:
					array2[9] = (byte)num10;
					num = 13;
					goto IL_1647_2;
				case 10:
					num4 = 50 + 103;
					num2 = 351;
					continue;
				case 277:
					num33 <<= 8;
					num = 414;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 248;
				case 248:
					array[5] = (byte)num4;
					num5 = 255;
					goto IL_1643;
				case 319:
					array[7] = 161;
					num2 = 161;
					continue;
				case 325:
					num6 = 219 - 73;
					num2 = 57;
					continue;
				case 76:
					array[26] = 146;
					num = 141;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 285;
				case 285:
					array2[0] = (byte)num7;
					num = 280;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 272;
				case 272:
					num4 = 20 + 38;
					num = 210;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 169;
				case 179:
					array[15] = (byte)num6;
					num2 = 272;
					continue;
				case 136:
					num8 = 0;
					num = 397;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 333;
				case 333:
					num20 = 0u;
					num2 = 25;
					continue;
				case 60:
					num10 = 174 + 80;
					num = 354;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 217;
				case 351:
					array[1] = (byte)num4;
					num2 = 205;
					continue;
				case 144:
					num4 = 39 + 35;
					num2 = 344;
					continue;
				case 348:
					num6 = 134 - 44;
					num = 362;
					goto IL_1647_2;
				case 241:
					num31 = 0;
					num = 16;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 255;
				case 255:
					num6 = 175 - 58;
					num5 = 84;
					goto IL_1643;
				case 175:
					array[23] = (byte)num6;
					num2 = 398;
					continue;
				case 311:
					array[22] = (byte)num4;
					num = 321;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 79;
				case 79:
					num4 = 179 + 72;
					num5 = 135;
					goto IL_1643;
				case 109:
					array[18] = (byte)num4;
					num2 = 214;
					continue;
				case 315:
					array[3] = (byte)num6;
					num2 = 197;
					continue;
				case 146:
					array[1] = 85;
					num5 = 10;
					goto IL_1643;
				case 247:
					array[3] = (byte)num4;
					num = 148;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 64;
				case 64:
					num6 = 20 + 43;
					num2 = 175;
					continue;
				case 301:
					num6 = 164 + 2;
					num2 = 357;
					continue;
				case 379:
					num11++;
					num5 = 96;
					goto IL_1643;
				case 218:
					array[25] = 92;
					num = 178;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 314;
				case 314:
					num10 = 75 + 17;
					num = 28;
					goto IL_1647_2;
				case 77:
				case 190:
					array[9] = 173;
					num = 382;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 225;
				case 225:
					num4 = 172 - 57;
					num = 156;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 236;
				case 62:
					array[27] = 146;
					num5 = 305;
					goto IL_1643;
				case 88:
					num7 = 127 + 101;
					num5 = 93;
					goto IL_1643;
				case 56:
					num6 = 135 + 40;
					num = 373;
					goto IL_1647_2;
				case 159:
					num7 = 208 - 69;
					num2 = 423;
					continue;
				case 195:
					num6 = 173 - 57;
					num5 = 179;
					goto IL_1643;
				case 189:
					array[2] = (byte)num6;
					num = 18;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 371;
				case 371:
					array[29] = (byte)num4;
					num = 92;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 391;
				case 260:
					array2[10] = 57;
					num = 187;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 104;
				case 194:
					array2[14] = 112;
					num = 294;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 389;
				case 142:
					array[14] = 94;
					num = 204;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 168;
				case 111:
					array2[10] = (byte)num7;
					num5 = 328;
					goto IL_1643;
				case 86:
					array2[4] = (byte)num7;
					num = 47;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 287;
				case 287:
					array2[12] = 19;
					num = 369;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 216;
				case 216:
					array[29] = (byte)num6;
					num = 339;
					goto IL_1647_2;
				case 346:
					num6 = 200 - 66;
					num = 70;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 400;
				case 400:
					cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
					num2 = 388;
					continue;
				case 46:
					num35 = (uint)((array6[num34 + 3] << 24) | (array6[num34 + 2] << 16) | (array6[num34 + 1] << 8) | array6[num34]);
					num5 = 200;
					goto IL_1643;
				case 114:
					num4 = 33 + 67;
					num = 422;
					goto IL_1647_2;
				case 417:
					num33 = (uint)((array7[num34 + 3] << 24) | (array7[num34 + 2] << 16) | (array7[num34 + 1] << 8) | array7[num34]);
					num = 416;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 339;
				case 382:
					num4 = 230 - 76;
					num5 = 331;
					goto IL_1643;
				case 226:
					num4 = 98 + 79;
					num5 = 311;
					goto IL_1643;
				case 358:
					array[28] = 166;
					num2 = 389;
					continue;
				case 176:
					num4 = 135 - 114;
					num = 41;
					goto IL_1647_2;
				case 21:
					array2[13] = (byte)num7;
					num = 184;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 273;
				case 273:
					num7 = 4 + 124;
					num = 275;
					goto IL_1647_2;
				case 259:
					FlT2h6AU52 = (byte[])HV69EjMvX2WPG0sumM(memoryStream);
					num = 42;
					goto IL_1647_2;
				case 413:
					array[16] = (byte)num4;
					num = 297;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 182;
				case 182:
					array[18] = (byte)num6;
					num = 123;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 20;
				case 20:
					array[8] = 159;
					num = 12;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 140;
				case 140:
					array[25] = 11;
					num = 61;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 155;
				case 155:
					array[19] = (byte)num6;
					num2 = 266;
					continue;
				case 103:
					num4 = 17 + 77;
					num2 = 421;
					continue;
				case 344:
					array[24] = (byte)num4;
					num = 227;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 402;
				case 402:
					num4 = 140 - 46;
					num = 413;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 84;
				case 84:
					array[6] = (byte)num6;
					num2 = 185;
					continue;
				case 123:
					array[18] = 180;
					num5 = 392;
					goto IL_1643;
				case 134:
					num6 = 106 + 12;
					num = 268;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 321;
				case 321:
					array[22] = 161;
					num5 = 64;
					goto IL_1643;
				case 120:
					array[6] = 153;
					num2 = 338;
					continue;
				case 54:
					num4 = 121 + 91;
					num = 374;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 183;
				case 183:
					array[15] = 167;
					num = 56;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 103;
				case 89:
					array2[5] = 205;
					num = 19;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 75;
				case 75:
					array5[num15] = (byte)(num21 & 0xFF);
					num5 = 36;
					goto IL_1643;
				case 293:
					array[22] = (byte)num6;
					num2 = 348;
					continue;
				case 262:
					num4 = 245 - 81;
					num = 377;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 390;
				case 390:
					num6 = 190 - 63;
					num2 = 315;
					continue;
				case 104:
					array[23] = 132;
					num2 = 334;
					continue;
				case 7:
					array5[num15 + 2] = (byte)((num21 & 0xFF0000) >> 16);
					num = 232;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 305;
				case 161:
					array[7] = 212;
					num = 308;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 231;
				case 231:
					array2[11] = 66;
					num = 88;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 263;
				case 271:
					array2[6] = (byte)num7;
					num5 = 329;
					goto IL_1643;
				case 164:
					array[29] = (byte)num6;
					num = 110;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 253;
				case 253:
					num7 = 209 - 69;
					num = 158;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 279;
				case 367:
					array2[15] = 139;
					num = 23;
					goto IL_1647_2;
				case 185:
					array[6] = 140;
					num5 = 120;
					goto IL_1643;
				case 242:
					num33 = 0u;
					num5 = 97;
					goto IL_1643;
				case 203:
					array[6] = (byte)num6;
					num = 201;
					goto IL_1647_2;
				case 121:
					UxVjQ3UZgGVJE0tmFU(symmetricAlgorithm, CipherMode.CBC);
					num = 296;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 192;
				case 192:
					num4 = 47 + 90;
					num2 = 44;
					continue;
				case 16:
				case 303:
					if (num31 >= array4.Length)
					{
						num = 213;
						goto IL_1647_2;
					}
					array6[num31] ^= array4[num31];
					num = 196;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 415;
				case 377:
					array[12] = (byte)num4;
					num = 212;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 364;
				case 364:
					num6 = 65 + 62;
					num5 = 63;
					goto IL_1643;
				case 385:
					array[0] = (byte)num4;
					num = 399;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 154;
				case 154:
					if (array3.Length > 0)
					{
						num2 = 356;
						continue;
					}
					goto case 241;
				case 180:
					array[17] = (byte)num4;
					num = 350;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 285;
				case 372:
					num14 = array6.Length / 4;
					num5 = 333;
					goto IL_1643;
				case 6:
					array4 = array2;
					num2 = 45;
					continue;
				case 302:
					array[14] = (byte)num4;
					num = 291;
					goto IL_1647_2;
				case 378:
					AmSc7DxdSTkl6koL7j(MVrPv4JkknKJqnV3BZ(binaryReader), 0L);
					num = 48;
					goto IL_1647_2;
				case 108:
					array[10] = (byte)num4;
					num = 415;
					goto IL_1647_2;
				case 127:
					array[24] = (byte)num4;
					num = 364;
					goto IL_1647_2;
				case 122:
					array2[7] = 185;
					num = 119;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 356;
				case 87:
					array2[12] = (byte)num7;
					num5 = 17;
					goto IL_1643;
				case 296:
					transform = (ICryptoTransform)f73QpRpqPEri4EP4Yt(symmetricAlgorithm, array6, array4);
					num2 = 279;
					continue;
				case 420:
					array[11] = 102;
					num = 240;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 252;
				case 252:
					array[19] = 214;
					num2 = 353;
					continue;
				case 404:
					array[23] = 13;
					num = 144;
					goto IL_1647_2;
				case 328:
					array2[10] = 157;
					num = 283;
					goto IL_1647_2;
				case 270:
					num3 = wfLxich891eC4YvyyA(FlT2h6AU52, P_0);
					num = 424;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 49;
				case 49:
					array2[9] = (byte)num7;
					num5 = 342;
					goto IL_1643;
				case 15:
					array2[5] = (byte)num7;
					num5 = 102;
					goto IL_1643;
				case 220:
				case 381:
					num15 = num8 * 4;
					num = 246;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 387;
				case 387:
					array2[15] = (byte)num10;
					num5 = 380;
					goto IL_1643;
				case 317:
					goto end_IL_164b;
				case 295:
					array2[7] = (byte)num10;
					num5 = 143;
					goto IL_1643;
				case 119:
					array2[8] = 117;
					num = 100;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 116;
				case 392:
					num6 = 229 - 76;
					num5 = 155;
					goto IL_1643;
				case 145:
					array[3] = (byte)num4;
					num5 = 26;
					goto IL_1643;
				case 376:
					array2 = new byte[16];
					num = 29;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 199;
				case 199:
					array[4] = 208;
					num2 = 263;
					continue;
				case 31:
					array4[7] = array3[3];
					num5 = 173;
					goto IL_1643;
				case 44:
					array[7] = (byte)num4;
					num = 319;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 275;
				case 275:
					array2[5] = (byte)num7;
					num = 257;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 4;
				case 4:
					array2[15] = 112;
					num = 367;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 369;
				case 369:
					num10 = 153 - 51;
					num5 = 355;
					goto IL_1643;
				case 280:
					array2[0] = 53;
					num2 = 340;
					continue;
				case 169:
					num34 = (uint)num15;
					num2 = 417;
					continue;
				case 284:
					array[19] = (byte)num4;
					num2 = 124;
					continue;
				case 265:
					array2[2] = 83;
					num5 = 290;
					goto IL_1643;
				case 71:
					num7 = 245 - 81;
					num = 383;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 115;
				case 115:
				{
					uint num22 = num19;
					uint num23 = num19;
					uint num24 = 680967144u;
					uint num25 = 1158585948u;
					uint num26 = 205836230u;
					uint num27 = 1298991661u;
					uint num28 = 1955688236u;
					num25 = 47123 * (num25 & 0xFFFF) + (num25 >> 16);
					num27 = 38537 * (num27 & 0xFFFF) - (num27 >> 16);
					num24 = 61675 * num24 + num26;
					num26 = num25 + 1050410182 - num24;
					num24 -= num27;
					num25 = (num27 + 1886436617) ^ 0x7B0F8C7C;
					uint num29 = ((num28 << 6) | (num28 >> 26)) ^ num27;
					uint num30 = num29 & 0xF0F0F0F;
					num29 &= 0xF0F0F0F0u;
					num28 = (num29 >> 4) | (num30 << 4);
					num23 ^= num23 << 11;
					num23 += num24;
					num23 ^= num23 >> 1;
					num23 += num25;
					num23 ^= num23 << 6;
					num23 += num28;
					num23 = (((num25 << 12) - num25) ^ num25) + num23;
					num19 = num22 + (uint)(double)num23;
					num = 299;
					goto IL_1647_2;
				}
				case 352:
					array[31] = (byte)num4;
					num = 217;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 227;
				case 227:
					num4 = 252 - 84;
					num5 = 127;
					goto IL_1643;
				case 261:
					num10 = 178 + 34;
					num = 30;
					goto IL_1647_2;
				case 94:
					array[5] = 140;
					num2 = 106;
					continue;
				case 423:
					array2[12] = (byte)num7;
					num2 = 287;
					continue;
				case 129:
					array[30] = 122;
					num = 91;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 232;
				case 232:
					array5[num15 + 3] = (byte)((num21 & 0xFF000000u) >> 24);
					num = 58;
					goto IL_1647_2;
				case 274:
				case 416:
					num19 = num20;
					num = 128;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 299;
				case 299:
					num20 = num19;
					num5 = 313;
					goto IL_1643;
				case 313:
					if (num8 != num9 - 1)
					{
						goto IL_0996;
					}
					num5 = 244;
					goto IL_1643;
				case 131:
					array2[11] = 104;
					num5 = 231;
					goto IL_1643;
				case 78:
					num10 = 97 + 73;
					num = 147;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 39;
				case 39:
				case 96:
					if (num11 < num12)
					{
						if (num11 > 0)
						{
							num = 35;
							goto IL_1647_2;
						}
						goto case 163;
					}
					num5 = 8;
					goto IL_1643;
				case 187:
					array2[10] = 106;
					num5 = 165;
					goto IL_1643;
				case 386:
					num10 = 4 + 51;
					num2 = 85;
					continue;
				case 14:
					array[27] = 19;
					num = 160;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 145;
				case 90:
					num7 = 119 + 114;
					num5 = 251;
					goto IL_1643;
				case 72:
					num6 = 96 + 2;
					num2 = 68;
					continue;
				case 350:
					array[17] = 234;
					num = 250;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 411;
				case 105:
					array[22] = 118;
					num2 = 309;
					continue;
				case 316:
					array4[15] = array3[7];
					num = 241;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 324;
				case 324:
					FlT2h6AU52 = array5;
					num5 = 270;
					goto IL_1643;
				case 37:
					array[5] = (byte)num4;
					num5 = 419;
					goto IL_1643;
				case 288:
					array4[3] = array3[1];
					num = 208;
					goto IL_1647_2;
				case 55:
					num7 = 52 + 4;
					num = 111;
					goto IL_1647_2;
				case 149:
					array[29] = (byte)num4;
					num2 = 410;
					continue;
				case 157:
					goto IL_353b;
				case 269:
					array[27] = 138;
					num = 14;
					goto IL_1647_2;
				case 63:
					array[24] = (byte)num6;
					num5 = 218;
					goto IL_1643;
				case 235:
					array[19] = (byte)num6;
					num5 = 54;
					goto IL_1643;
				case 130:
					array[21] = (byte)num4;
					num2 = 105;
					continue;
				case 405:
					array2[1] = 132;
					num = 229;
					goto IL_1647_2;
				case 337:
					array2[3] = 122;
					num = 32;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 298;
				case 298:
					if (num8 != num9 - 1)
					{
						goto IL_0e71;
					}
					num = 138;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 0;
				case 0:
					if (array3 != null)
					{
						num5 = 154;
						goto IL_1643;
					}
					goto case 241;
				case 29:
					num7 = 117 + 59;
					num = 285;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 338;
				case 338:
					num6 = 235 - 78;
					num2 = 203;
					continue;
				case 59:
					array[2] = (byte)num4;
					num = 103;
					if (0 == 0)
					{
						goto IL_1647_2;
					}
					goto case 380;
				case 380:
					array2[15] = 121;
					num2 = 4;
					continue;
				case 124:
					num6 = 47 + 64;
					num5 = 137;
					goto IL_1643;
				case 263:
					array[4] = 155;
					num = 370;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 370;
				case 370:
					array[4] = 200;
					num5 = 94;
					goto IL_1643;
				case 163:
					array5[num15 + num11] = (byte)((num16 & num17) >> num18);
					num = 379;
					if (!YaiwWyGXrbq7Hci7MU())
					{
						goto IL_1647_2;
					}
					goto case 13;
				case 13:
					num7 = 174 - 58;
					num5 = 49;
					goto IL_1643;
				case 415:
					array[11] = 136;
					num2 = 225;
					continue;
				case 389:
					array[28] = 88;
					num = 79;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 118;
				case 118:
					num4 = 247 - 82;
					num = 172;
					goto IL_1647_2;
				case 282:
					array[1] = 132;
					num5 = 366;
					goto IL_1643;
				case 424:
					try
					{
						return (string)JgRu2NoIx072OUKtwa(cJ1BF5Z3NhnfEMGP2j(), FlT2h6AU52, P_0 + 4, num3);
					}
					catch
					{
					}
					return "";
				case 43:
					symmetricAlgorithm = (SymmetricAlgorithm)DLmSYMBL8pQkU1H3SG();
					num2 = 121;
					continue;
				case 279:
					{
						memoryStream = new MemoryStream();
						num = 400;
						if (cY652HR8TgOFnJLmMR())
						{
							goto IL_1647_2;
						}
						goto case 121;
					}
					IL_1643:
					num = num5;
					goto IL_1647_2;
					IL_0e71:
					num20 += num35;
					num = 169;
					if (true)
					{
						goto IL_1647_2;
					}
					goto case 67;
					IL_0996:
					num21 = num20 ^ num33;
					num = 75;
					if (cY652HR8TgOFnJLmMR())
					{
						goto IL_1647_2;
					}
					goto case 181;
				}
				array[9] = 105;
				_ = 0;
				num2 = ((!cY652HR8TgOFnJLmMR()) ? 220 : 190);
				continue;
				end_IL_164b:
				break;
			}
			break;
		}
		goto IL_2f07;
		IL_353b:
		num6 = 113 - 32;
		num = 349;
		if (!YaiwWyGXrbq7Hci7MU())
		{
			goto IL_1647;
		}
		goto IL_2f07;
		IL_2f07:
		array2[9] = (byte)num7;
		num = 253;
		goto IL_1647;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
	internal static string coMtlqGIkY(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int ijvtZah3HA()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void tovtxCaZxT()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Delegate SWDtcKmOeT(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object sL1tsgck5M(object P_0)
	{
		try
		{
			if (File.Exists(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "")))
			{
				return ((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "");
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
					.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
	private static byte[] lcXtBGirSN(string P_0)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		long length = fileStream.Length;
		int num2 = (int)length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = fileStream.Read(array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IBeGMYQ3h6xquPGsKB(typeof(IBeGMYQ3h6xquPGsKB.kFjlpuLKqcylQm1HRv<object>[]))]
	private static byte[] oqmtzhc765(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = irft5Tv8JX();
		symmetricAlgorithm.Key = new byte[32]
		{
			138, 214, 17, 187, 115, 132, 54, 86, 47, 116,
			41, 67, 251, 186, 102, 14, 54, 237, 229, 199,
			51, 142, 225, 27, 62, 14, 119, 238, 246, 0,
			184, 219
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			121, 99, 54, 188, 156, 221, 18, 124, 169, 53,
			6, 130, 243, 127, 247, 104
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] uKf2KDbR8H()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] miW2MvtiU7()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] rAW2YPXZ3A()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] n402tL2XYs()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] u7h22U2Ahf()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] lO328venlR()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] aFh2yvLroQ()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] Eal2IlvPWn()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] j7u2v5pYsS()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] pqc23LjHRn()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public V7ECKZWNPoqY4so9Yt()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object YwsWCMaNrlFEF9EsdI(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object MVrPv4JkknKJqnV3BZ(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void AmSc7DxdSTkl6koL7j(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long xDdn90ffRCHLvSwWMk(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object xVasxCVGjII2LUJg9W(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void iYSCmclpjDH3R1FqGU(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yMZIoQ5ulOmaJeg5Wu(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object o1fNfHjljlrJyR2prY(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object l6hyWIeyLHbpQFB7qT(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object DLmSYMBL8pQkU1H3SG()
	{
		return irft5Tv8JX();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void UxVjQ3UZgGVJE0tmFU(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object f73QpRpqPEri4EP4Yt(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void DEGmh3rd92Es0vcuk6(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void pvS6j00t8WgBj79n6S(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object HV69EjMvX2WPG0sumM(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void kCHw9HQgeb8j97CgXB(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int wfLxich891eC4YvyyA(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object cJ1BF5Z3NhnfEMGP2j()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object JgRu2NoIx072OUKtwa(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool cY652HR8TgOFnJLmMR()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool YaiwWyGXrbq7Hci7MU()
	{
		return false;
	}
}
