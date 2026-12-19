using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using dtCjvoCGUMc5cFjWcM;

namespace NJhfDE2ucl6It4Dgia;

internal class dtggXFT8lfobaKamqf
{
	internal class WB3WPFXJv37FUwaUlu : Attribute
	{
		internal class E79Pl27VTupur457CO<Q6omtdOlKsCeGhcoUf>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public E79Pl27VTupur457CO()
			{
				SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[WB3WPFXJv37FUwaUlu(typeof(E79Pl27VTupur457CO<object>[]))]
		public WB3WPFXJv37FUwaUlu(object P_0)
		{
			SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
			base._002Ector();
		}
	}

	internal class Mcnj2b8qe2EAjHFkrY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (VL7WRMxXmY(Convert.ToBase64String(DKbWINucQP.GetName().GetPublicKeyToken()), HyNWOyy27P(108)) != HyNWOyy27P(174))
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
		internal static string VL7WRMxXmY(string P_0, string P_1)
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
			byte[] iV = ahTW2Fd4bf(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = goVWpmjOcc();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Mcnj2b8qe2EAjHFkrY()
		{
			SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint fc212NEbAxrOthPm0B(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr nW4xoVvn5xpsMJ2G48();

	internal struct S4Q5mXaeC4Eg9DxLon
	{
		internal bool h6fWZXCGwX;

		internal byte[] u9DWUgWkn5;
	}

	[Flags]
	private enum jVs1rpNNKrN5n9iIHj
	{

	}

	private static Assembly DKbWINucQP;

	private static bool fB9WAjhB3H;

	private static byte[] cC6Wr7DA8F;

	private static byte[] EvcWMuM7E5;

	private static long em3Wc4Ye6s;

	internal static fc212NEbAxrOthPm0B n2gW0xsHgn;

	internal static fc212NEbAxrOthPm0B IKxWgcHPEZ;

	private static IntPtr MZRWemZg7M;

	private static object brwWmVTGmQ;

	private static int oMtWYn3hRv;

	private static byte[] MYCWuaNcnM;

	private static int BweWFEhq2p;

	private static IntPtr miJWdw2ymH;

	private static SortedList QnFWGfnPBI;

	private static bool mpdWQ4ldUe;

	private static uint[] oqIWoHIg7q;

	private static int V6EWkcEFjy;

	private static long j1FWhRGrN3;

	private static bool aesWbbmcLM;

	private static bool HwuW6udFWU;

	[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
	private static bool ylXWlJjeCD;

	private static bool rIlWPhHprh;

	private static int[] cvmWnxlQJ0;

	private static bool bF9W1N4X7h;

	private static IntPtr etLWB4EZ7v;

	internal static Hashtable pH8WV5ls4V;

	private static int AUYWDZFBFK;

	private static byte[] w60WfGF0yp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static dtggXFT8lfobaKamqf()
	{
		bF9W1N4X7h = false;
		DKbWINucQP = typeof(dtggXFT8lfobaKamqf).Assembly;
		oqIWoHIg7q = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		HwuW6udFWU = false;
		fB9WAjhB3H = false;
		w60WfGF0yp = new byte[0];
		MYCWuaNcnM = new byte[0];
		cC6Wr7DA8F = new byte[0];
		EvcWMuM7E5 = new byte[0];
		miJWdw2ymH = IntPtr.Zero;
		etLWB4EZ7v = IntPtr.Zero;
		brwWmVTGmQ = new string[0];
		cvmWnxlQJ0 = new int[0];
		AUYWDZFBFK = 1;
		aesWbbmcLM = false;
		QnFWGfnPBI = new SortedList();
		V6EWkcEFjy = 0;
		em3Wc4Ye6s = 0L;
		n2gW0xsHgn = null;
		IKxWgcHPEZ = null;
		j1FWhRGrN3 = 0L;
		oMtWYn3hRv = 0;
		mpdWQ4ldUe = false;
		rIlWPhHprh = false;
		BweWFEhq2p = 0;
		MZRWemZg7M = IntPtr.Zero;
		ylXWlJjeCD = false;
		pH8WV5ls4V = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cRty7xqNPK7W8()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] gKBKJNXa5(byte[] P_0)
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
			KGkzh08xc(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			KGkzh08xc(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			KGkzh08xc(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			KGkzh08xc(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			KGkzh08xc(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			KGkzh08xc(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			KGkzh08xc(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			KGkzh08xc(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			KGkzh08xc(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			KGkzh08xc(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			KGkzh08xc(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			KGkzh08xc(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			KGkzh08xc(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			KGkzh08xc(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			KGkzh08xc(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			KGkzh08xc(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			YXFW4mUcH6(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			YXFW4mUcH6(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			YXFW4mUcH6(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			YXFW4mUcH6(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			YXFW4mUcH6(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			YXFW4mUcH6(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			YXFW4mUcH6(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			YXFW4mUcH6(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			YXFW4mUcH6(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			YXFW4mUcH6(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			YXFW4mUcH6(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			YXFW4mUcH6(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			YXFW4mUcH6(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			YXFW4mUcH6(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			YXFW4mUcH6(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			YXFW4mUcH6(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			ep4WWWswrI(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			ep4WWWswrI(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			ep4WWWswrI(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			ep4WWWswrI(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			ep4WWWswrI(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			ep4WWWswrI(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			ep4WWWswrI(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			ep4WWWswrI(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			ep4WWWswrI(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			ep4WWWswrI(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			ep4WWWswrI(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			ep4WWWswrI(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			ep4WWWswrI(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			ep4WWWswrI(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			ep4WWWswrI(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			ep4WWWswrI(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			gdeWLayo1V(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			gdeWLayo1V(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			gdeWLayo1V(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			gdeWLayo1V(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			gdeWLayo1V(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			gdeWLayo1V(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			gdeWLayo1V(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			gdeWLayo1V(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			gdeWLayo1V(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			gdeWLayo1V(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			gdeWLayo1V(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			gdeWLayo1V(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			gdeWLayo1V(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			gdeWLayo1V(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			gdeWLayo1V(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			gdeWLayo1V(ref num8, num9, num10, num7, 9u, 21, 64u, array);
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
	private static void KGkzh08xc(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + wZ3WjACIdO(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + oqIWoHIg7q[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void YXFW4mUcH6(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + wZ3WjACIdO(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + oqIWoHIg7q[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ep4WWWswrI(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + wZ3WjACIdO(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + oqIWoHIg7q[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void gdeWLayo1V(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + wZ3WjACIdO(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + oqIWoHIg7q[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint wZ3WjACIdO(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool MCIWqjcIbp()
	{
		if (!HwuW6udFWU)
		{
			yvXWTyf00V();
			HwuW6udFWU = true;
		}
		return fB9WAjhB3H;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm goVWpmjOcc()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (MCIWqjcIbp())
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
	internal static void yvXWTyf00V()
	{
		try
		{
			fB9WAjhB3H = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] ahTW2Fd4bf(byte[] P_0)
	{
		if (!MCIWqjcIbp())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return gKBKJNXa5(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint tZAW740Bk9(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
	internal static string HyNWOyy27P(int P_0)
	{
		int num = 251;
		CryptoStream cryptoStream = default(CryptoStream);
		MemoryStream memoryStream = default(MemoryStream);
		ICryptoTransform transform = default(ICryptoTransform);
		int num7 = default(int);
		byte[] array = default(byte[]);
		int num5 = default(int);
		byte[] array2 = default(byte[]);
		int num10 = default(int);
		byte[] array4 = default(byte[]);
		int num15 = default(int);
		int num32 = default(int);
		byte[] array6 = default(byte[]);
		int num21 = default(int);
		uint num18 = default(uint);
		byte[] array7 = default(byte[]);
		byte[] array3 = default(byte[]);
		int num11 = default(int);
		uint num12 = default(uint);
		int num8 = default(int);
		uint num14 = default(uint);
		int num33 = default(int);
		uint num23 = default(uint);
		uint num17 = default(uint);
		BinaryReader binaryReader = default(BinaryReader);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		int num16 = default(int);
		int num9 = default(int);
		uint num20 = default(uint);
		uint num6 = default(uint);
		int num19 = default(int);
		uint num13 = default(uint);
		byte[] array5 = default(byte[]);
		int num4 = default(int);
		while (true)
		{
			int num3;
			int num2;
			switch (num)
			{
			case 415:
				cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				num = 121;
				break;
			case 87:
				num7 = 215 - 71;
				num = 129;
				break;
			case 189:
				array[12] = (byte)num5;
				num3 = 339;
				goto IL_1223;
			case 60:
				num7 = 63 + 18;
				num2 = 429;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 264;
				}
				goto IL_1227;
			case 264:
				num5 = 70 + 58;
				num2 = 384;
				goto IL_1227;
			case 376:
				array2[0] = (byte)num7;
				num = 269;
				break;
			case 406:
				num5 = 68 + 90;
				num3 = 88;
				goto IL_1223;
			case 402:
				num10++;
				num = 234;
				break;
			case 14:
				array[1] = 105;
				num3 = 392;
				goto IL_1223;
			case 281:
				num5 = 13 + 18;
				num2 = 100;
				if (false)
				{
					goto case 0;
				}
				goto IL_1227;
			case 0:
				num5 = 64 + 15;
				num2 = 13;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 321;
				}
				goto IL_1227;
			case 100:
				array[10] = (byte)num5;
				num3 = 301;
				goto IL_1223;
			case 362:
				array[2] = (byte)num5;
				num = 44;
				break;
			case 262:
				array[7] = (byte)num5;
				num2 = 246;
				if (false)
				{
					goto case 275;
				}
				goto IL_1227;
			case 275:
				num5 = 4 + 96;
				num2 = 127;
				goto IL_1227;
			case 425:
				array[7] = (byte)num5;
				num3 = 410;
				goto IL_1223;
			case 306:
				num5 = 180 - 60;
				num3 = 398;
				goto IL_1223;
			case 216:
				num7 = 49 + 31;
				num3 = 47;
				goto IL_1223;
			case 271:
				array[0] = (byte)num5;
				num3 = 342;
				goto IL_1223;
			case 177:
				num7 = 96 + 72;
				num2 = 349;
				if (false)
				{
					goto case 367;
				}
				goto IL_1227;
			case 367:
				array[13] = 112;
				num2 = 268;
				if (false)
				{
					goto case 380;
				}
				goto IL_1227;
			case 380:
				num7 = 220 - 73;
				num2 = 188;
				goto IL_1227;
			case 13:
				array[24] = (byte)num5;
				num3 = 324;
				goto IL_1223;
			case 126:
				array[0] = (byte)num5;
				num = 369;
				break;
			case 103:
				array2[11] = (byte)num7;
				num = 274;
				break;
			case 401:
				array[6] = (byte)num5;
				num2 = 99;
				goto IL_1227;
			case 192:
				array[22] = 61;
				num2 = 317;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 417;
				}
				goto IL_1227;
			case 417:
				array[8] = (byte)num5;
				num3 = 150;
				goto IL_1223;
			case 187:
				array2[15] = (byte)num7;
				num2 = 176;
				if (1 == 0)
				{
					goto case 210;
				}
				goto IL_1227;
			case 210:
				array4 = cC6Wr7DA8F;
				num2 = 245;
				if (false)
				{
					goto case 150;
				}
				goto IL_1227;
			case 150:
				num5 = 214 - 71;
				num = 199;
				break;
			case 198:
				array[29] = (byte)num5;
				num3 = 71;
				goto IL_1223;
			case 393:
				num15 = 0;
				num3 = 266;
				goto IL_1223;
			case 36:
				num32 += 8;
				num = 1;
				break;
			case 29:
				num5 = 106 + 37;
				num2 = 117;
				goto IL_1227;
			case 84:
				Jd66WxQwgWuMILkho0(array6);
				num3 = 387;
				goto IL_1223;
			case 285:
				array[20] = 106;
				num2 = 338;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 419;
				}
				goto IL_1227;
			case 419:
				num21++;
				num = 146;
				break;
			case 118:
				num18 |= array4[^(1 + num10)];
				num2 = 402;
				goto IL_1227;
			case 366:
				array2[12] = 143;
				num3 = 197;
				goto IL_1223;
			case 387:
				array7 = (byte[])pNBk6CcgOkgtw2e62W(AeHhrSSW5OH2kjEy3s(DKbWINucQP));
				num2 = 408;
				goto IL_1227;
			case 144:
				array3[num11] = (byte)(num12 & 0xFF);
				num2 = 390;
				if (false)
				{
					goto case 179;
				}
				goto IL_1227;
			case 179:
				array[28] = (byte)num5;
				num2 = 59;
				if (false)
				{
					goto case 404;
				}
				goto IL_1227;
			case 404:
				array2[7] = 95;
				_ = 1;
				if (!F9gmFKKWeKICJIargx())
				{
					num = 343;
					break;
				}
				num2 = 182;
				goto IL_1227;
			case 420:
				num5 = 186 + 4;
				num3 = 407;
				goto IL_1223;
			case 391:
				array[23] = 112;
				num = 363;
				break;
			case 96:
				array[18] = (byte)num5;
				num2 = 41;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 72;
			case 73:
				num7 = 155 - 35;
				num2 = 116;
				goto IL_1227;
			case 316:
				num5 = 173 - 57;
				num2 = 190;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 327;
				}
				goto IL_1227;
			case 389:
				num18 <<= 8;
				num2 = 118;
				if (1 == 0)
				{
					goto case 429;
				}
				goto IL_1227;
			case 429:
				array2[9] = (byte)num7;
				num2 = 177;
				goto IL_1227;
			case 134:
				array[9] = (byte)num5;
				num = 110;
				break;
			case 65:
				array[2] = 58;
				num3 = 370;
				goto IL_1223;
			case 294:
				array6[15] = array7[7];
				num3 = 227;
				goto IL_1223;
			case 411:
				num5 = 157 - 52;
				num2 = 262;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 290;
				}
				goto IL_1227;
			case 290:
				array[14] = (byte)num5;
				num = 142;
				break;
			case 359:
				num5 = 173 - 57;
				num2 = 374;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 49;
				}
				goto IL_1227;
			case 49:
				num5 = 6 + 112;
				num2 = 52;
				goto IL_1227;
			case 154:
				array2[9] = (byte)num7;
				num2 = 365;
				goto IL_1227;
			case 372:
				array[27] = 112;
				num2 = 159;
				goto IL_1227;
			case 10:
				array2[13] = (byte)num7;
				num2 = 380;
				if (false)
				{
					goto case 109;
				}
				goto IL_1227;
			case 109:
				array6[5] = array7[2];
				num = 232;
				break;
			case 320:
				num5 = 165 - 55;
				num2 = 240;
				goto IL_1227;
			case 181:
				array6[9] = array7[4];
				num2 = 17;
				if (1 == 0)
				{
					goto case 26;
				}
				goto IL_1227;
			case 26:
				num5 = 223 - 74;
				num2 = 32;
				goto IL_1227;
			case 221:
				array2[3] = (byte)num7;
				num2 = 124;
				if (false)
				{
					goto case 145;
				}
				goto IL_1227;
			case 145:
				array2[7] = 163;
				num3 = 217;
				goto IL_1223;
			case 28:
				num5 = 64 + 62;
				num2 = 331;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 338;
				}
				goto IL_1227;
			case 245:
				num8 = array4.Length % 4;
				num = 18;
				break;
			case 131:
				array2[10] = (byte)num7;
				num2 = 24;
				if (1 == 0)
				{
					goto case 136;
				}
				goto IL_1227;
			case 136:
				num7 = 128 - 106;
				num2 = 10;
				if (false)
				{
					goto case 203;
				}
				goto IL_1227;
			case 203:
				num14 = (uint)(num33 * 4);
				num2 = 162;
				if (1 == 0)
				{
					goto case 5;
				}
				goto IL_1227;
			case 5:
				array[6] = (byte)num5;
				num2 = 98;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 272;
			case 377:
				num5 = 114 + 114;
				num = 79;
				break;
			case 164:
				array2[1] = (byte)num7;
				num3 = 87;
				goto IL_1223;
			case 239:
				array[22] = 151;
				num2 = 361;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 175;
			case 424:
				array[18] = (byte)num5;
				num = 165;
				break;
			case 128:
				array[10] = (byte)num5;
				num3 = 330;
				goto IL_1223;
			case 168:
			case 263:
				num23 = num17;
				num = 94;
				break;
			case 321:
				OcZU9al9ga5byjllAp(GkJ8ZLpYY7nZijxF2T(binaryReader), 0L);
				num2 = 141;
				goto IL_1227;
			case 357:
				num5 = 174 - 58;
				num3 = 427;
				goto IL_1223;
			case 68:
				num7 = 119 + 49;
				num3 = 319;
				goto IL_1223;
			case 219:
				array[16] = 220;
				num = 214;
				break;
			case 200:
				RcDeprOXshu5mmGl62(symmetricAlgorithm, CipherMode.CBC);
				num2 = 174;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 35;
				}
				goto IL_1227;
			case 276:
			case 343:
				num7 = 141 - 47;
				num2 = 172;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 161;
			case 141:
				array4 = (byte[])FDuMWZYLQIRqg3AxJ9(binaryReader, (int)b3c23EUbDSXhk3G0XL(GkJ8ZLpYY7nZijxF2T(binaryReader)));
				num3 = 328;
				goto IL_1223;
			case 338:
				array[20] = 131;
				num = 183;
				break;
			case 337:
				num10 = 0;
				num = 201;
				break;
			case 18:
				num16 = array4.Length / 4;
				num3 = 252;
				goto IL_1223;
			case 153:
				num11 = num15 * 4;
				num3 = 203;
				goto IL_1223;
			case 295:
				num17 = 0u;
				num = 244;
				break;
			case 57:
				num5 = 214 + 11;
				num = 208;
				break;
			case 165:
				num5 = 188 - 62;
				num2 = 96;
				goto IL_1227;
			case 122:
				array[3] = 114;
				num2 = 340;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 79;
				}
				goto IL_1227;
			case 9:
				num5 = 89 + 57;
				num3 = 226;
				goto IL_1223;
			case 416:
				num7 = 11 + 122;
				num = 386;
				break;
			case 101:
				array[31] = (byte)num5;
				num3 = 9;
				goto IL_1223;
			case 291:
				array[28] = 43;
				num3 = 320;
				goto IL_1223;
			case 319:
				array2[2] = (byte)num7;
				num = 334;
				break;
			case 130:
				num5 = 118 + 110;
				num2 = 383;
				goto IL_1227;
			case 119:
				array[23] = 73;
				num2 = 359;
				if (false)
				{
					goto case 269;
				}
				goto IL_1227;
			case 269:
				array2[0] = 101;
				num = 107;
				break;
			case 261:
				array[29] = 16;
				num = 46;
				break;
			case 327:
				array2[1] = (byte)num7;
				num = 403;
				break;
			case 61:
				array2[11] = 101;
				num2 = 366;
				if (false)
				{
					goto case 79;
				}
				goto IL_1227;
			case 79:
				array[17] = (byte)num5;
				num3 = 323;
				goto IL_1223;
			case 92:
				array2[6] = (byte)num7;
				num2 = 186;
				goto IL_1227;
			case 22:
				array2[9] = (byte)num7;
				num = 40;
				break;
			case 299:
				array2[1] = (byte)num7;
				num3 = 68;
				goto IL_1223;
			case 1:
				array3[num11 + num9] = (byte)((num20 & num6) >> num32);
				num2 = 175;
				goto IL_1227;
			case 410:
				num5 = 52 + 12;
				num2 = 417;
				goto IL_1227;
			case 344:
				num18 = 0u;
				num3 = 139;
				goto IL_1223;
			case 240:
				array[28] = (byte)num5;
				num2 = 12;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 169;
				}
				goto IL_1227;
			case 169:
				array[30] = (byte)num5;
				num2 = 394;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 25;
				}
				goto IL_1227;
			case 25:
				num7 = 227 - 75;
				num2 = 421;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 172;
				}
				goto IL_1227;
			case 172:
				array2[7] = (byte)num7;
				num2 = 220;
				goto IL_1227;
			case 202:
				array[10] = (byte)num5;
				num3 = 281;
				goto IL_1223;
			case 19:
				num17 = num23;
				num3 = 230;
				goto IL_1223;
			case 427:
				array[5] = (byte)num5;
				num3 = 89;
				goto IL_1223;
			case 371:
				num18 = 0u;
				num3 = 255;
				goto IL_1223;
			case 127:
				array[21] = (byte)num5;
				num3 = 130;
				goto IL_1223;
			case 227:
				num21 = 0;
				num2 = 64;
				if (1 == 0)
				{
					goto case 148;
				}
				goto IL_1227;
			case 148:
				num5 = 139 - 46;
				num = 111;
				break;
			case 94:
				num17 = 0u;
				num2 = 345;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 274;
			case 157:
				num7 = 185 - 61;
				num = 27;
				break;
			case 95:
				array2[15] = (byte)num7;
				num2 = 305;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 233;
				}
				goto IL_1227;
			case 233:
				array2[11] = (byte)num7;
				num2 = 416;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 258;
			case 139:
				if (num8 > 0)
				{
					num = 312;
					break;
				}
				goto case 258;
			case 243:
				array[11] = (byte)num5;
				num = 313;
				break;
			case 80:
				num5 = 101 + 46;
				num3 = 424;
				goto IL_1223;
			case 107:
				num7 = 90 + 54;
				num2 = 193;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 30;
				}
				goto IL_1227;
			case 266:
			case 347:
				if (num15 >= num16)
				{
					num3 = 296;
					goto IL_1223;
				}
				num33 = num15 % num19;
				num = 153;
				break;
			case 421:
				array2[3] = (byte)num7;
				num = 358;
				break;
			case 310:
				array[9] = 108;
				num = 161;
				break;
			case 301:
				array[10] = 253;
				num = 379;
				break;
			case 349:
				array2[9] = (byte)num7;
				num3 = 368;
				goto IL_1223;
			case 41:
				array[18] = 110;
				num2 = 148;
				goto IL_1227;
			case 364:
				num5 = 143 - 47;
				num3 = 126;
				goto IL_1223;
			case 138:
				array[21] = (byte)num5;
				num = 275;
				break;
			case 260:
				array[24] = (byte)num5;
				num2 = 241;
				if (1 == 0)
				{
					goto case 288;
				}
				goto IL_1227;
			case 288:
				array[12] = 94;
				num = 26;
				break;
			case 228:
				array[6] = (byte)num5;
				num2 = 49;
				if (false)
				{
					goto case 374;
				}
				goto IL_1227;
			case 374:
				array[23] = (byte)num5;
				num = 336;
				break;
			case 111:
				array[18] = (byte)num5;
				num3 = 212;
				goto IL_1223;
			case 224:
				array[2] = 125;
				num3 = 249;
				goto IL_1223;
			case 394:
				num5 = 106 + 18;
				num = 250;
				break;
			case 363:
				num5 = 133 - 44;
				num2 = 286;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 330;
				}
				goto IL_1227;
			case 330:
				num5 = 78 + 96;
				num3 = 202;
				goto IL_1223;
			case 178:
				array2[3] = (byte)num7;
				num = 156;
				break;
			case 353:
				num7 = 44 + 10;
				num2 = 278;
				goto IL_1227;
			case 414:
				array[22] = 156;
				num3 = 192;
				goto IL_1223;
			case 166:
				YASLjGRtMTQsHOyqRM(cryptoStream);
				num2 = 77;
				goto IL_1227;
			case 196:
				if (num8 > 0)
				{
					num2 = 371;
					goto IL_1227;
				}
				goto IL_3027;
			case 193:
				array2[0] = (byte)num7;
				num2 = 16;
				goto IL_1227;
			case 215:
				num5 = 240 - 80;
				num2 = 280;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 207;
				}
				goto IL_1227;
			case 207:
				num7 = 83 + 85;
				num3 = 184;
				goto IL_1223;
			case 106:
				array[24] = (byte)num5;
				num2 = 0;
				if (1 == 0)
				{
					goto case 171;
				}
				goto IL_1227;
			case 171:
				num5 = 194 - 64;
				num3 = 228;
				goto IL_1223;
			case 254:
				array2[5] = 44;
				num2 = 329;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 35;
				}
				goto IL_1227;
			case 35:
				array2[11] = 139;
				num3 = 39;
				goto IL_1223;
			case 188:
				array2[14] = (byte)num7;
				num2 = 33;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 91;
			case 418:
				num7 = 214 - 71;
				num = 85;
				break;
			case 140:
				array2[2] = (byte)num7;
				num = 346;
				break;
			case 256:
				num7 = 138 - 46;
				num3 = 236;
				goto IL_1223;
			case 238:
				array2[13] = 110;
				num2 = 381;
				if (false)
				{
					goto case 30;
				}
				goto IL_1227;
			case 30:
				array2[6] = (byte)num7;
				num2 = 404;
				if (1 == 0)
				{
					goto case 255;
				}
				goto IL_1227;
			case 255:
				num17 += num13;
				num2 = 337;
				if (1 == 0)
				{
					goto case 114;
				}
				goto IL_1227;
			case 114:
				array[30] = (byte)num5;
				goto case 194;
			default:
				num = 194;
				break;
			case 161:
				array[9] = 187;
				num3 = 351;
				goto IL_1223;
			case 398:
				array[12] = (byte)num5;
				num = 120;
				break;
			case 346:
				array2[3] = 91;
				num2 = 25;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 8;
			case 8:
				array[30] = 166;
				num2 = 76;
				goto IL_1227;
			case 329:
				array2[6] = 88;
				num2 = 353;
				goto IL_1227;
			case 180:
				array[28] = (byte)num5;
				num3 = 291;
				goto IL_1223;
			case 335:
				array[26] = (byte)num5;
				num = 375;
				break;
			case 293:
				array[17] = (byte)num5;
				num3 = 137;
				goto IL_1223;
			case 270:
				array[7] = 163;
				num2 = 411;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 206;
			case 206:
				yIA66qkBTPtKtsvAVY(memoryStream);
				num2 = 308;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 412;
			case 412:
				num5 = 48 + 20;
				num = 48;
				break;
			case 251:
				if (cC6Wr7DA8F.Length == 0)
				{
					num3 = 135;
					goto IL_1223;
				}
				goto case 298;
			case 348:
				num5 = 51 + 118;
				num3 = 259;
				goto IL_1223;
			case 399:
				num5 = 68 + 70;
				num = 113;
				break;
			case 184:
				array2[8] = (byte)num7;
				num3 = 157;
				goto IL_1223;
			case 311:
				array[10] = (byte)num5;
				num2 = 325;
				goto IL_1227;
			case 274:
				num7 = 168 - 56;
				num2 = 233;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 27;
			case 56:
				array[13] = 25;
				num2 = 167;
				goto IL_1227;
			case 159:
				num5 = 193 - 64;
				num = 179;
				break;
			case 355:
				num6 = 255u;
				num3 = 309;
				goto IL_1223;
			case 205:
				array[15] = (byte)num5;
				num3 = 43;
				goto IL_1223;
			case 160:
				num9 = 0;
				num2 = 158;
				if (true)
				{
					goto IL_1227;
				}
				goto case 12;
			case 12:
				array[28] = 100;
				num = 261;
				break;
			case 383:
				array[21] = (byte)num5;
				num2 = 155;
				goto IL_1227;
			case 33:
				array2[14] = 151;
				num2 = 70;
				if (true)
				{
					goto IL_1227;
				}
				goto case 176;
			case 176:
				array6 = array2;
				num2 = 84;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 6;
			case 6:
				array2[4] = 137;
				num = 53;
				break;
			case 403:
				array2[1] = 146;
				num3 = 216;
				goto IL_1223;
			case 308:
				yIA66qkBTPtKtsvAVY(cryptoStream);
				num = 210;
				break;
			case 194:
				num5 = 54 + 78;
				num = 169;
				break;
			case 396:
				array2[13] = (byte)num7;
				num2 = 418;
				goto IL_1227;
			case 302:
				if (P_0 != -1)
				{
					goto case 245;
				}
				num2 = 147;
				goto IL_1227;
			case 17:
				array6[11] = array7[5];
				num3 = 185;
				goto IL_1223;
			case 259:
				array[3] = (byte)num5;
				num2 = 122;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 121;
			case 121:
				m3IiwfLHkFZntNWsVQ(cryptoStream, array4, 0, array4.Length);
				num2 = 166;
				goto IL_1227;
			case 247:
			case 428:
				num15++;
				num2 = 347;
				goto IL_1227;
			case 175:
				num9++;
				num2 = 352;
				goto IL_1227;
			case 381:
				array2[13] = 96;
				num2 = 333;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 77;
			case 77:
				cC6Wr7DA8F = (byte[])DZFPdrTXW36yL0XtyB(memoryStream);
				num3 = 206;
				goto IL_1223;
			case 182:
			case 279:
				array2[7] = (byte)num7;
				num2 = 145;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 253;
			case 253:
				num7 = 41 + 81;
				num3 = 396;
				goto IL_1223;
			case 133:
				array3[num11 + 2] = (byte)((num12 & 0xFF0000) >> 16);
				num3 = 170;
				goto IL_1223;
			case 223:
				array[31] = (byte)num5;
				num3 = 204;
				goto IL_1223;
			case 190:
				array[16] = (byte)num5;
				num3 = 412;
				goto IL_1223;
			case 351:
				num5 = 14 + 63;
				num = 134;
				break;
			case 309:
				num32 = 0;
				num3 = 287;
				goto IL_1223;
			case 135:
				binaryReader = new BinaryReader((Stream)PnsakZevff81d0fUhT(DKbWINucQP, "PnkWCcgRGgPgK1eoOi.wRWuPDryUWC1qbicyM"));
				num3 = 321;
				goto IL_1223;
			case 3:
				array2[15] = 158;
				num = 31;
				break;
			case 24:
				array2[10] = 138;
				num = 257;
				break;
			case 292:
				array2[4] = 99;
				num = 6;
				break;
			case 64:
			case 146:
				if (num21 >= array6.Length)
				{
					num3 = 302;
					goto IL_1223;
				}
				array5[num21] ^= array6[num21];
				num2 = 419;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 345;
			case 76:
				num5 = 193 - 64;
				num = 114;
				break;
			case 81:
				num14 = (uint)num11;
				num2 = 397;
				if (true)
				{
					goto IL_1227;
				}
				goto case 244;
			case 244:
				num13 = 0u;
				num3 = 344;
				goto IL_1223;
			case 324:
				num5 = 69 - 50;
				num2 = 265;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 7;
			case 7:
				num5 = 204 - 100;
				num = 223;
				break;
			case 71:
				array[30] = 156;
				num2 = 29;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 273;
			case 191:
				array2[12] = (byte)num7;
				num2 = 163;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 97;
			case 97:
				array[14] = 168;
				num2 = 38;
				goto IL_1227;
			case 328:
				XSqm2ZPjLJnVUxljD8(binaryReader);
				num3 = 42;
				goto IL_1223;
			case 156:
				num7 = 202 + 32;
				num = 221;
				break;
			case 72:
				num7 = 143 - 47;
				num = 376;
				break;
			case 390:
				array3[num11 + 1] = (byte)((num12 & 0xFF00) >> 8);
				num = 133;
				break;
			case 78:
				array[29] = (byte)num5;
				num = 229;
				break;
			case 345:
			{
				uint num22 = num23;
				uint num24 = num23;
				uint num25 = 1692872191u;
				uint num26 = 520494956u;
				uint num27 = 1845275662u;
				uint num28 = 1082776617u;
				uint num29 = 773034782u;
				num26 = 47123 * (num26 & 0xFFFF) + (num26 >> 16);
				num28 = 38537 * (num28 & 0xFFFF) - (num28 >> 16);
				num25 = 61675 * num25 + num27;
				num27 = num26 + 1050410182 - num25;
				num25 -= num28;
				num26 = (num28 + 1886436617) ^ 0x7B0F8C7C;
				uint num30 = ((num29 << 6) | (num29 >> 26)) ^ num28;
				uint num31 = num30 & 0xF0F0F0F;
				num30 &= 0xF0F0F0F0u;
				num29 = (num30 >> 4) | (num31 << 4);
				num24 ^= num24 << 11;
				num24 += num25;
				num24 ^= num24 >> 1;
				num24 += num26;
				num24 ^= num24 << 6;
				num24 += num29;
				num24 = (((num26 << 12) - num26) ^ num26) + num24;
				num23 = num22 + (uint)(double)num24;
				num = 19;
				break;
			}
			case 369:
				array[0] = 101;
				num3 = 409;
				goto IL_1223;
			case 325:
				num5 = 79 + 65;
				num2 = 218;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 384;
			case 379:
				num5 = 134 - 44;
				num = 243;
				break;
			case 54:
				num5 = 96 + 72;
				num2 = 311;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 37;
			case 116:
				array2[8] = (byte)num7;
				num2 = 55;
				goto IL_1227;
			case 82:
				num5 = 152 - 37;
				num = 332;
				break;
			case 341:
				array2[6] = 123;
				num3 = 143;
				goto IL_1223;
			case 32:
				array[13] = (byte)num5;
				num = 367;
				break;
			case 185:
				array6[13] = array7[6];
				num = 294;
				break;
			case 69:
				num20 = num17 ^ num18;
				num3 = 160;
				goto IL_1223;
			case 39:
				num7 = 134 - 44;
				num3 = 103;
				goto IL_1223;
			case 287:
				if (num15 == num16 - 1)
				{
					num2 = 196;
					goto IL_1227;
				}
				goto IL_3027;
			case 312:
				num16++;
				num2 = 258;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 211;
			case 211:
				num5 = 32 + 122;
				num = 205;
				break;
			case 208:
				array[11] = (byte)num5;
				num2 = 306;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 311;
			case 21:
				array[5] = 187;
				num2 = 297;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 44;
			case 44:
				num5 = 79 + 71;
				num = 360;
				break;
			case 356:
				array[1] = (byte)num5;
				num3 = 14;
				goto IL_1223;
			case 63:
				array[1] = 111;
				num3 = 248;
				goto IL_1223;
			case 90:
				array2[12] = (byte)num7;
				num = 253;
				break;
			case 334:
				num7 = 242 - 80;
				num2 = 4;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 213;
			case 213:
				array[21] = 171;
				num2 = 28;
				goto IL_1227;
			case 272:
				array[15] = (byte)num5;
				num = 152;
				break;
			case 326:
				num5 = 213 - 71;
				num2 = 128;
				goto IL_1227;
			case 75:
				array6[3] = array7[1];
				num3 = 109;
				goto IL_1223;
			case 152:
				array[15] = 96;
				num3 = 378;
				goto IL_1223;
			case 93:
				num5 = 122 + 63;
				num = 293;
				break;
			case 47:
				array2[1] = (byte)num7;
				num2 = 405;
				if (true)
				{
					goto IL_1227;
				}
				goto case 303;
			case 303:
				num19 = array5.Length / 4;
				num2 = 295;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 125;
			case 125:
				array[2] = (byte)num5;
				num3 = 348;
				goto IL_1223;
			case 257:
				array2[10] = 233;
				num2 = 256;
				goto IL_1227;
			case 365:
				array2[9] = 215;
				num3 = 284;
				goto IL_1223;
			case 242:
				num7 = 85 + 70;
				num2 = 164;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 397;
			case 397:
				num18 = (uint)((array4[num14 + 3] << 24) | (array4[num14 + 2] << 16) | (array4[num14 + 1] << 8) | array4[num14]);
				num2 = 168;
				goto IL_1227;
			case 123:
				array[3] = 178;
				num = 318;
				break;
			case 332:
				array[25] = (byte)num5;
				num2 = 83;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 392;
			case 392:
				num5 = 2 + 103;
				num3 = 195;
				goto IL_1223;
			case 115:
				array[27] = 177;
				num = 399;
				break;
			case 186:
				array2[6] = 118;
				num2 = 341;
				if (true)
				{
					goto IL_1227;
				}
				goto case 229;
			case 229:
				num5 = 195 - 97;
				num3 = 198;
				goto IL_1223;
			case 336:
				array[23] = 32;
				num = 132;
				break;
			case 132:
				num5 = 38 + 18;
				num3 = 260;
				goto IL_1223;
			case 46:
				num5 = 174 - 58;
				num = 78;
				break;
			case 112:
				array[6] = (byte)num5;
				num2 = 171;
				if (true)
				{
					goto IL_1227;
				}
				goto case 149;
			case 149:
				num5 = 149 + 52;
				num2 = 290;
				goto IL_1227;
			case 142:
				num5 = 201 - 67;
				num3 = 272;
				goto IL_1223;
			case 34:
				array[16] = 64;
				num = 237;
				break;
			case 241:
				array[24] = 145;
				num2 = 235;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 59;
			case 59:
				num5 = 16 + 7;
				num = 180;
				break;
			case 113:
				array[27] = (byte)num5;
				num2 = 372;
				goto IL_1227;
			case 373:
				array6[1] = array7[0];
				num2 = 75;
				goto IL_1227;
			case 422:
				num5 = 111 - 43;
				num2 = 382;
				goto IL_1227;
			case 51:
				array[15] = 114;
				num3 = 211;
				goto IL_1223;
			case 66:
				array[1] = 132;
				num3 = 224;
				goto IL_1223;
			case 162:
				num13 = (uint)((array5[num14 + 3] << 24) | (array5[num14 + 2] << 16) | (array5[num14 + 1] << 8) | array5[num14]);
				num2 = 355;
				if (true)
				{
					goto IL_1227;
				}
				goto case 230;
			case 230:
				if (num15 == num16 - 1)
				{
					num3 = 350;
					goto IL_1223;
				}
				goto IL_2a93;
			case 129:
				array2[1] = (byte)num7;
				num2 = 315;
				goto IL_1227;
			case 235:
				num5 = 192 - 64;
				num = 106;
				break;
			case 91:
				array[15] = (byte)num5;
				num2 = 219;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 204;
			case 204:
				array5 = array;
				num2 = 423;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 344;
				}
				goto IL_1227;
			case 170:
				array3[num11 + 3] = (byte)((num12 & 0xFF000000u) >> 24);
				num2 = 428;
				if (true)
				{
					goto IL_1227;
				}
				goto case 218;
			case 218:
				array[10] = (byte)num5;
				num2 = 326;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 232;
			case 232:
				array6[7] = array7[3];
				num3 = 181;
				goto IL_1223;
			case 42:
				array = new byte[32];
				num2 = 364;
				if (true)
				{
					goto IL_1227;
				}
				goto case 197;
			case 197:
				num7 = 175 - 58;
				num2 = 191;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 201;
				}
				goto IL_1227;
			case 426:
				array[6] = (byte)num5;
				num = 300;
				break;
			case 400:
				array2[8] = 150;
				num3 = 74;
				goto IL_1223;
			case 284:
				num7 = 213 - 71;
				num = 131;
				break;
			case 236:
				array2[11] = (byte)num7;
				num = 35;
				break;
			case 280:
				array[26] = (byte)num5;
				num2 = 225;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 163;
			case 231:
				array2[4] = (byte)num7;
				num3 = 292;
				goto IL_1223;
			case 265:
				array[24] = (byte)num5;
				num2 = 62;
				if (true)
				{
					goto IL_1227;
				}
				goto case 37;
			case 37:
				array[25] = (byte)num5;
				num2 = 406;
				goto IL_1227;
			case 340:
				array[3] = 137;
				num3 = 123;
				goto IL_1223;
			case 158:
			case 352:
				if (num9 >= num8)
				{
					num2 = 247;
				}
				else
				{
					if (num9 <= 0)
					{
						goto case 1;
					}
					num2 = 50;
				}
				goto IL_1227;
			case 83:
				num5 = 67 + 32;
				num = 335;
				break;
			case 67:
				num7 = 126 - 42;
				num2 = 11;
				goto IL_1227;
			case 38:
				num5 = 106 + 65;
				num2 = 277;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 273;
			case 273:
				array[4] = 128;
				num2 = 413;
				if (true)
				{
					goto IL_1227;
				}
				goto case 16;
			case 16:
				array2[0] = 184;
				num = 242;
				break;
			case 195:
				array[1] = (byte)num5;
				num3 = 66;
				goto IL_1223;
			case 99:
				array[7] = 141;
				num3 = 270;
				goto IL_1223;
			case 89:
				array[5] = 104;
				num3 = 21;
				goto IL_1223;
			case 199:
				array[8] = (byte)num5;
				num3 = 264;
				goto IL_1223;
			case 248:
				num5 = 32 + 76;
				num = 356;
				break;
			case 388:
				array2[14] = 71;
				num2 = 283;
				if (true)
				{
					goto IL_1227;
				}
				goto case 333;
			case 333:
				array2[13] = 127;
				num3 = 136;
				goto IL_1223;
			case 360:
				array[2] = (byte)num5;
				num2 = 65;
				goto IL_1227;
			case 48:
				array[16] = (byte)num5;
				num3 = 34;
				goto IL_1223;
			case 11:
				array2[15] = (byte)num7;
				num3 = 3;
				goto IL_1223;
			case 408:
				if (array7 == null)
				{
					goto case 227;
				}
				num2 = 45;
				if (true)
				{
					goto IL_1227;
				}
				goto case 40;
			case 40:
				array2[9] = 146;
				num2 = 60;
				if (true)
				{
					goto IL_1227;
				}
				goto case 405;
			case 405:
				num7 = 73 - 2;
				num2 = 299;
				if (true)
				{
					goto IL_1227;
				}
				goto case 384;
			case 384:
				array[8] = (byte)num5;
				num3 = 310;
				goto IL_1223;
			case 137:
				array[17] = 89;
				num = 377;
				break;
			case 297:
				num5 = 178 - 59;
				num3 = 112;
				goto IL_1223;
			case 258:
				num14 = 0u;
				num3 = 393;
				goto IL_1223;
			case 226:
				array[31] = (byte)num5;
				num3 = 7;
				goto IL_1223;
			case 386:
				array2[11] = (byte)num7;
				num = 61;
				break;
			case 2:
				array[0] = 82;
				num = 422;
				break;
			case 110:
				array[9] = 225;
				num = 54;
				break;
			case 296:
				cC6Wr7DA8F = array3;
				num2 = 298;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 237;
			case 237:
				array[17] = 170;
				num = 93;
				break;
			case 31:
				num7 = 3 + 97;
				num2 = 95;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 45;
			case 45:
				if (array7.Length > 0)
				{
					num = 373;
					break;
				}
				goto case 227;
			case 222:
				num5 = 221 - 73;
				num2 = 138;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 141;
				}
				goto IL_1227;
			case 85:
				array2[13] = (byte)num7;
				num = 238;
				break;
			case 350:
				if (num8 > 0)
				{
					num3 = 69;
					goto IL_1223;
				}
				goto IL_2a93;
			case 315:
				num7 = 187 - 62;
				num3 = 327;
				goto IL_1223;
			case 108:
				array[16] = (byte)num5;
				num2 = 316;
				goto IL_1227;
			case 289:
				array[23] = (byte)num5;
				num3 = 391;
				goto IL_1223;
			case 143:
				num7 = 124 + 76;
				num2 = 30;
				if (true)
				{
					goto IL_1227;
				}
				goto case 58;
			case 58:
				array2[5] = 180;
				num2 = 267;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 378;
			case 378:
				array[15] = 71;
				num2 = 51;
				if (true)
				{
					goto IL_1227;
				}
				goto case 282;
			case 282:
				array[19] = 130;
				num3 = 209;
				goto IL_1223;
			case 163:
				num7 = 154 + 94;
				num2 = 90;
				goto IL_1227;
			case 361:
				array[22] = 118;
				num3 = 414;
				goto IL_1223;
			case 313:
				array[11] = 112;
				num2 = 57;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 201;
			case 201:
			case 234:
				if (num10 < num8)
				{
					if (num10 > 0)
					{
						num = 389;
						break;
					}
					goto case 118;
				}
				num2 = 263;
				if (true)
				{
					goto IL_1227;
				}
				goto case 249;
			case 249:
				num5 = 26 + 96;
				num2 = 362;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 15;
			case 15:
				array[0] = (byte)num5;
				num = 2;
				break;
			case 413:
				array[4] = 137;
				num2 = 357;
				goto IL_1227;
			case 70:
				num7 = 144 - 48;
				num3 = 314;
				goto IL_1223;
			case 304:
				num7 = 59 - 26;
				num2 = 140;
				goto IL_1227;
			case 62:
				num5 = 63 + 54;
				num = 37;
				break;
			case 4:
				array2[2] = (byte)num7;
				num3 = 304;
				goto IL_1223;
			case 167:
				array[14] = 106;
				num3 = 97;
				goto IL_1223;
			case 174:
				transform = (ICryptoTransform)ivc6qxykCSKkUmBkxn(symmetricAlgorithm, array5, array6);
				num = 104;
				break;
			case 86:
				array2[5] = 126;
				num2 = 58;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 222;
			case 298:
				num4 = JJLJu0ZHpPu6UFl9XE(cC6Wr7DA8F, P_0);
				num = 430;
				break;
			case 322:
				array2[15] = (byte)num7;
				num2 = 67;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 300;
			case 300:
				num5 = 178 - 59;
				num3 = 5;
				goto IL_1223;
			case 268:
				array[13] = 103;
				num = 56;
				break;
			case 52:
				array[6] = (byte)num5;
				num2 = 307;
				goto IL_1227;
			case 342:
				num5 = 34 + 121;
				num = 15;
				break;
			case 102:
				array[18] = (byte)num5;
				num3 = 80;
				goto IL_1223;
			case 423:
				array2 = new byte[16];
				num = 72;
				break;
			case 277:
				array[14] = (byte)num5;
				num = 149;
				break;
			case 286:
				array[23] = (byte)num5;
				num2 = 119;
				if (!F9gmFKKWeKICJIargx())
				{
					goto IL_1227;
				}
				goto case 24;
			case 368:
				num7 = 208 - 69;
				num = 154;
				break;
			case 339:
				num5 = 188 - 62;
				num2 = 385;
				goto IL_1227;
			case 225:
				array[26] = 126;
				num2 = 115;
				goto IL_1227;
			case 173:
				array[4] = (byte)num5;
				num2 = 273;
				if (true)
				{
					goto IL_1227;
				}
				goto case 252;
			case 252:
				array3 = new byte[array4.Length];
				num2 = 303;
				if (true)
				{
					goto IL_1227;
				}
				goto case 212;
			case 212:
				array[18] = 55;
				num3 = 282;
				goto IL_1223;
			case 323:
				num5 = 241 - 80;
				num2 = 102;
				goto IL_1227;
			case 283:
				array2[14] = 18;
				num = 23;
				break;
			case 307:
				num5 = 57 + 101;
				num2 = 426;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 318;
			case 318:
				num5 = 61 + 19;
				num2 = 173;
				if (true)
				{
					goto IL_1227;
				}
				goto case 55;
			case 55:
				num7 = 244 - 81;
				num = 22;
				break;
			case 382:
				array[0] = (byte)num5;
				num2 = 63;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 407;
			case 407:
				array[19] = (byte)num5;
				num2 = 285;
				goto IL_1227;
			case 214:
				num5 = 3 + 97;
				num2 = 108;
				goto IL_1227;
			case 331:
				array[21] = (byte)num5;
				num3 = 239;
				goto IL_1223;
			case 151:
				num7 = 165 - 55;
				num = 322;
				break;
			case 43:
				num5 = 71 - 43;
				num2 = 91;
				if (true)
				{
					goto IL_1227;
				}
				goto case 267;
			case 267:
				array2[5] = 30;
				num = 254;
				break;
			case 354:
				num5 = 129 - 43;
				num3 = 101;
				goto IL_1223;
			case 317:
				num5 = 213 - 71;
				num2 = 289;
				goto IL_1227;
			case 375:
				array[26] = 72;
				num3 = 215;
				goto IL_1223;
			case 358:
				num7 = 38 + 71;
				num2 = 178;
				goto IL_1227;
			case 385:
				array[12] = (byte)num5;
				num2 = 288;
				if (true)
				{
					goto IL_1227;
				}
				goto case 105;
			case 105:
				array2[7] = (byte)num7;
				num3 = 400;
				goto IL_1223;
			case 217:
				num7 = 90 - 30;
				num2 = 105;
				goto IL_1227;
			case 88:
				array[25] = (byte)num5;
				num = 82;
				break;
			case 209:
				array[19] = 92;
				num2 = 420;
				if (F9gmFKKWeKICJIargx())
				{
					goto case 200;
				}
				goto IL_1227;
			case 220:
				num7 = 211 - 70;
				goto case 182;
			case 155:
				num5 = 148 - 49;
				num = 395;
				break;
			case 27:
				array2[8] = (byte)num7;
				num3 = 73;
				goto IL_1223;
			case 117:
				array[30] = (byte)num5;
				num2 = 8;
				if (true)
				{
					goto IL_1227;
				}
				goto case 20;
			case 20:
				num7 = 48 + 67;
				num2 = 92;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 124;
			case 124:
				num7 = 118 + 50;
				num = 231;
				break;
			case 395:
				array[21] = (byte)num5;
				num2 = 213;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 39;
			case 183:
				array[20] = 188;
				num2 = 222;
				goto IL_1227;
			case 250:
				array[31] = (byte)num5;
				num2 = 354;
				goto IL_1227;
			case 314:
				array2[14] = (byte)num7;
				num2 = 388;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 120;
			case 120:
				num5 = 192 - 64;
				num2 = 189;
				if (!qXReM640TUDRUdSgy7())
				{
					goto case 57;
				}
				goto IL_1227;
			case 23:
				array2[15] = 82;
				num2 = 151;
				if (0 == 0)
				{
					goto IL_1227;
				}
				goto case 74;
			case 74:
				array2[8] = 120;
				num2 = 207;
				if (true)
				{
					goto IL_1227;
				}
				goto case 305;
			case 305:
				num7 = 131 + 47;
				num = 187;
				break;
			case 409:
				num5 = 219 - 73;
				num2 = 271;
				if (qXReM640TUDRUdSgy7())
				{
					goto IL_1227;
				}
				goto case 246;
			case 246:
				num5 = 138 + 95;
				num = 425;
				break;
			case 98:
				num5 = 124 + 10;
				num2 = 401;
				goto IL_1227;
			case 278:
				array2[6] = (byte)num7;
				num2 = 20;
				goto IL_1227;
			case 370:
				num5 = 122 - 4;
				num3 = 125;
				goto IL_1223;
			case 53:
				array2[4] = 27;
				num3 = 86;
				goto IL_1223;
			case 50:
				num6 <<= 8;
				num2 = 36;
				goto IL_1227;
			case 430:
				try
				{
					return (string)tLREI13qD6eH2F1DZr(LkEXpHNrj9a03ZRI1e(), cC6Wr7DA8F, P_0 + 4, num4);
				}
				catch
				{
				}
				return "";
			case 104:
				memoryStream = new MemoryStream();
				num3 = 415;
				goto IL_1223;
			case 147:
				{
					symmetricAlgorithm = (SymmetricAlgorithm)gnJdMm7v9iN1or90LG();
					num2 = 200;
					goto IL_1227;
				}
				IL_2a93:
				num12 = num17 ^ num18;
				num3 = 144;
				goto IL_1223;
				IL_3027:
				num17 += num13;
				num2 = 81;
				if (1 == 0)
				{
					goto case 266;
				}
				goto IL_1227;
				IL_1223:
				num2 = num3;
				goto IL_1227;
				IL_1227:
				num = num2;
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
	internal static string slTW8KrtlU(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int LHfWEOfsN3()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void HJEWvhDOBZ()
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
	private static Delegate I4XWabrQ7Z(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Rq0WN1kLCe(object P_0)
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
	[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
	private static byte[] rt7Wx5qt4G(string P_0)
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
	[WB3WPFXJv37FUwaUlu(typeof(WB3WPFXJv37FUwaUlu.E79Pl27VTupur457CO<object>[]))]
	private static byte[] RbjWCjW6fT(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = goVWpmjOcc();
		symmetricAlgorithm.Key = new byte[32]
		{
			136, 176, 208, 89, 32, 230, 233, 241, 35, 11,
			202, 95, 0, 182, 229, 61, 220, 95, 82, 5,
			7, 18, 149, 84, 44, 234, 24, 152, 169, 166,
			175, 109
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			135, 70, 98, 64, 20, 13, 158, 27, 54, 176,
			87, 251, 125, 176, 8, 191
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] oYhW39FWS4()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] aS1WSR7KpO()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] UYbWtYOoo2()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] t9WWHHA7BP()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] IPYWyJ8tak()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] KKKW5e52IH()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] UGcWwlNMYp()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] IMDWiMabxE()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] jANW9UCxv6()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] oWxWsSBPEn()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public dtggXFT8lfobaKamqf()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object PnsakZevff81d0fUhT(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object GkJ8ZLpYY7nZijxF2T(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void OcZU9al9ga5byjllAp(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long b3c23EUbDSXhk3G0XL(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FDuMWZYLQIRqg3AxJ9(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void XSqm2ZPjLJnVUxljD8(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Jd66WxQwgWuMILkho0(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object AeHhrSSW5OH2kjEy3s(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object pNBk6CcgOkgtw2e62W(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object gnJdMm7v9iN1or90LG()
	{
		return goVWpmjOcc();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void RcDeprOXshu5mmGl62(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ivc6qxykCSKkUmBkxn(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void m3IiwfLHkFZntNWsVQ(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void YASLjGRtMTQsHOyqRM(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object DZFPdrTXW36yL0XtyB(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yIA66qkBTPtKtsvAVY(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int JJLJu0ZHpPu6UFl9XE(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object LkEXpHNrj9a03ZRI1e()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object tLREI13qD6eH2F1DZr(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool qXReM640TUDRUdSgy7()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool F9gmFKKWeKICJIargx()
	{
		return false;
	}
}
