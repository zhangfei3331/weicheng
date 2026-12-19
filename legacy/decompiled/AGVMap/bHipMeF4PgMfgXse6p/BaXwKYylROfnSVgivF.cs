using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using g5L695wqDfUkqbXGhN;

namespace bHipMeF4PgMfgXse6p;

internal class BaXwKYylROfnSVgivF
{
	internal class pAT5NYNENus1BYEtQQ : Attribute
	{
		internal class uZVn9yxarPUhKPkBfA<cvSHHfM375Soy5f6cf>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public uZVn9yxarPUhKPkBfA()
			{
				pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[pAT5NYNENus1BYEtQQ(typeof(uZVn9yxarPUhKPkBfA<object>[]))]
		public pAT5NYNENus1BYEtQQ(object P_0)
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}
	}

	internal class vgwPouGoE65OhArPJv
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (rF648ncPBH(Convert.ToBase64String(S8F4bAey6y.GetName().GetPublicKeyToken()), " ") != "  ")
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
		internal static string rF648ncPBH(string P_0, string P_1)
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
			byte[] iV = v5BSTEnInX(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = KfUSabEe9A();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public vgwPouGoE65OhArPJv()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint urbXJOK60WOPl1pcUA(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr O6fdQv8yKhU6Wa8yfZ();

	internal struct lDgaGRZMtdN71YVP0W
	{
		internal bool U0T4Z3Ex3V;

		internal byte[] bHr4fR9EFp;
	}

	[Flags]
	private enum yvedqBfUc3VbTCY2XN
	{

	}

	private static bool kEP46wrfQt;

	private static IntPtr H5S4utrpHF;

	private static int zta42M5Q0g;

	private static SortedList CZm4RaIEEy;

	internal static urbXJOK60WOPl1pcUA S5i4BEG2RJ;

	private static int FWp4yuKqq9;

	private static bool oh24FMpQti;

	internal static Hashtable PGD4KJ0XFu;

	private static int[] rWk4V0H2PC;

	private static bool tSM4joqlPy;

	private static Assembly S8F4bAey6y;

	private static byte[] bWf44DldXK;

	private static int qgL4xC88w1;

	private static bool atx4Ob3u7E;

	[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
	private static bool HkW4GtOFbl;

	private static object iJJ43PjwoN;

	private static uint[] eRU4mu3ee1;

	private static int dvB4gIGAAX;

	internal static urbXJOK60WOPl1pcUA HNi4d3yFLJ;

	private static bool F9W45YNeO5;

	private static long U824o029gl;

	private static byte[] nel4S9Yyay;

	private static byte[] Dmh4J4mgxi;

	private static long TdV4le92yb;

	private static IntPtr IpN4WXeyZN;

	private static bool qQQ4N5bpKG;

	private static byte[] etO4H2xVBR;

	private static IntPtr OKs4M2c6YO;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static BaXwKYylROfnSVgivF()
	{
		kEP46wrfQt = false;
		S8F4bAey6y = typeof(BaXwKYylROfnSVgivF).Assembly;
		eRU4mu3ee1 = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		atx4Ob3u7E = false;
		tSM4joqlPy = false;
		etO4H2xVBR = new byte[0];
		nel4S9Yyay = new byte[0];
		bWf44DldXK = new byte[0];
		Dmh4J4mgxi = new byte[0];
		H5S4utrpHF = IntPtr.Zero;
		IpN4WXeyZN = IntPtr.Zero;
		iJJ43PjwoN = new string[0];
		rWk4V0H2PC = new int[0];
		zta42M5Q0g = 1;
		F9W45YNeO5 = false;
		CZm4RaIEEy = new SortedList();
		dvB4gIGAAX = 0;
		U824o029gl = 0L;
		HNi4d3yFLJ = null;
		S5i4BEG2RJ = null;
		TdV4le92yb = 0L;
		FWp4yuKqq9 = 0;
		oh24FMpQti = false;
		qQQ4N5bpKG = false;
		qgL4xC88w1 = 0;
		OKs4M2c6YO = IntPtr.Zero;
		HkW4GtOFbl = false;
		PGD4KJ0XFu = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void o5N8PO2isdV8x()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] AdfSwWSglP(byte[] P_0)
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
			tIiS9QxWNy(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			tIiS9QxWNy(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			tIiS9QxWNy(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			tIiS9QxWNy(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			tIiS9QxWNy(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			tIiS9QxWNy(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			tIiS9QxWNy(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			tIiS9QxWNy(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			tIiS9QxWNy(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			tIiS9QxWNy(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			tIiS9QxWNy(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			tIiS9QxWNy(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			tIiS9QxWNy(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			tIiS9QxWNy(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			tIiS9QxWNy(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			tIiS9QxWNy(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			E58SLe6PuM(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			E58SLe6PuM(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			E58SLe6PuM(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			E58SLe6PuM(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			E58SLe6PuM(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			E58SLe6PuM(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			E58SLe6PuM(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			E58SLe6PuM(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			E58SLe6PuM(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			E58SLe6PuM(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			E58SLe6PuM(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			E58SLe6PuM(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			E58SLe6PuM(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			E58SLe6PuM(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			E58SLe6PuM(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			E58SLe6PuM(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			yDHShTujv1(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			yDHShTujv1(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			yDHShTujv1(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			yDHShTujv1(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			yDHShTujv1(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			yDHShTujv1(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			yDHShTujv1(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			yDHShTujv1(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			yDHShTujv1(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			yDHShTujv1(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			yDHShTujv1(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			yDHShTujv1(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			yDHShTujv1(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			yDHShTujv1(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			yDHShTujv1(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			yDHShTujv1(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			g9DSXCU7FU(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			g9DSXCU7FU(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			g9DSXCU7FU(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			g9DSXCU7FU(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			g9DSXCU7FU(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			g9DSXCU7FU(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			g9DSXCU7FU(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			g9DSXCU7FU(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			g9DSXCU7FU(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			g9DSXCU7FU(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			g9DSXCU7FU(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			g9DSXCU7FU(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			g9DSXCU7FU(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			g9DSXCU7FU(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			g9DSXCU7FU(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			g9DSXCU7FU(ref num8, num9, num10, num7, 9u, 21, 64u, array);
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
	private static void tIiS9QxWNy(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + qXaSi4Geqq(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + eRU4mu3ee1[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void E58SLe6PuM(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + qXaSi4Geqq(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + eRU4mu3ee1[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void yDHShTujv1(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + qXaSi4Geqq(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + eRU4mu3ee1[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void g9DSXCU7FU(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + qXaSi4Geqq(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + eRU4mu3ee1[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint qXaSi4Geqq(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool YK1SPeLWPi()
	{
		if (!atx4Ob3u7E)
		{
			vJSS1J8dcb();
			atx4Ob3u7E = true;
		}
		return tSM4joqlPy;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm KfUSabEe9A()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (YK1SPeLWPi())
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
	internal static void vJSS1J8dcb()
	{
		try
		{
			tSM4joqlPy = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] v5BSTEnInX(byte[] P_0)
	{
		if (!YK1SPeLWPi())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return AdfSwWSglP(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint EZVSk7alqq(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
	internal static string LseSQpkvjJ(int P_0)
	{
		int num = 408;
		byte[] array3 = default(byte[]);
		int num5 = default(int);
		byte[] array = default(byte[]);
		byte[] array2 = default(byte[]);
		int num36 = default(int);
		byte[] array7 = default(byte[]);
		byte[] array4 = default(byte[]);
		uint num20 = default(uint);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		int num26 = default(int);
		byte[] array5 = default(byte[]);
		BinaryReader binaryReader = default(BinaryReader);
		int num31 = default(int);
		int num22 = default(int);
		uint num25 = default(uint);
		CryptoStream cryptoStream = default(CryptoStream);
		uint num37 = default(uint);
		int num34 = default(int);
		int num35 = default(int);
		uint num27 = default(uint);
		int num23 = default(int);
		byte[] array6 = default(byte[]);
		uint num32 = default(uint);
		uint num21 = default(uint);
		int num33 = default(int);
		uint num29 = default(uint);
		int num24 = default(int);
		int num28 = default(int);
		MemoryStream memoryStream = default(MemoryStream);
		uint num7 = default(uint);
		ICryptoTransform transform = default(ICryptoTransform);
		int num4 = default(int);
		int num30 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_1f40:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 28:
						break;
					case 397:
						array3 = new byte[32];
						num2 = 162;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 103;
					case 103:
						num5 = 137 - 27;
						num3 = 187;
						continue;
					case 43:
						goto IL_0071;
					case 277:
						goto IL_0090;
					case 254:
						array[3] = array2[1];
						num3 = 53;
						continue;
					case 383:
						goto IL_00c1;
					case 317:
						goto IL_00f6;
					case 337:
						num5 = 182 - 124;
						num3 = 258;
						continue;
					case 197:
						num5 = 112 + 109;
						num2 = 49;
						goto IL_1f40;
					case 287:
						num36 = array7.Length / 4;
						num3 = 405;
						continue;
					case 49:
						array3[5] = (byte)num5;
						num2 = 305;
						goto IL_1f40;
					case 161:
						array3[4] = 55;
						num2 = 83;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 216;
					case 370:
						num5 = 70 + 113;
						num2 = 70;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 251;
					case 251:
						array4[5] = 60;
						num2 = 158;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 162;
					case 162:
						num5 = 177 - 59;
						num2 = 63;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 405;
					case 405:
						num20 = 0u;
						num = 181;
						goto end_IL_1f40;
					case 86:
						array4[7] = 116;
						num = 371;
						goto end_IL_1f40;
					case 148:
						array3[9] = (byte)num5;
						num2 = 327;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 102;
					case 102:
						num5 = 33 + 50;
						num3 = 148;
						continue;
					case 94:
						array3[21] = (byte)num5;
						num3 = 28;
						continue;
					case 55:
						num5 = 60 + 53;
						num2 = 250;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 54;
					case 54:
						num5 = 108 + 34;
						num = 110;
						goto end_IL_1f40;
					case 5:
						yygS7JaSr99OQx9ipG(symmetricAlgorithm, CipherMode.CBC);
						num2 = 297;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 154;
					case 154:
						array3[24] = 168;
						num2 = 186;
						goto IL_1f40;
					case 306:
						num26++;
						num2 = 182;
						goto IL_1f40;
					case 106:
						array5 = (byte[])S5YVayKKop9Gn86BtS(binaryReader, (int)BLxIxWSIEOlfniPLbc(UIqksekkRO6YBVJgjx(binaryReader)));
						num = 389;
						goto end_IL_1f40;
					case 1:
						array[15] = array2[7];
						num3 = 118;
						continue;
					case 354:
						array3[17] = (byte)num5;
						num2 = 341;
						goto IL_1f40;
					case 37:
						num31 = array5.Length % 4;
						num2 = 107;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 146;
					case 146:
						array3[26] = (byte)num5;
						num2 = 11;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 138;
					case 138:
					case 156:
						num5 = 140 - 46;
						num3 = 343;
						continue;
					case 143:
						array4[5] = (byte)num22;
						num3 = 232;
						continue;
					case 262:
						array3[12] = (byte)num5;
						num = 386;
						goto end_IL_1f40;
					case 365:
						array3[2] = 162;
						num2 = 194;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 251;
					case 91:
						array4[15] = 143;
						num = 326;
						goto end_IL_1f40;
					case 68:
						array = array4;
						num = 380;
						goto end_IL_1f40;
					case 342:
						array4 = new byte[16];
						num2 = 301;
						goto IL_1f40;
					case 158:
						num22 = 219 - 73;
						num2 = 84;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 120;
					case 27:
						num25 <<= 8;
						num2 = 286;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 212;
					case 212:
						num5 = 175 - 58;
						num2 = 240;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 304;
					case 304:
						num5 = 254 - 84;
						num2 = 30;
						goto IL_1f40;
					case 289:
						array4[2] = (byte)num22;
						num2 = 4;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 270;
					case 270:
						qpx6vlegHfnt3XViwG(cryptoStream, array5, 0, array5.Length);
						num3 = 78;
						continue;
					case 285:
						array4[15] = 126;
						num = 367;
						goto end_IL_1f40;
					case 211:
						array3[1] = 117;
						num2 = 224;
						goto IL_1f40;
					case 170:
						array4[12] = (byte)num22;
						num2 = 191;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 73;
					case 73:
						array3[31] = 184;
						num = 57;
						goto end_IL_1f40;
					case 75:
						num5 = 136 - 104;
						num3 = 330;
						continue;
					case 403:
						array3[14] = 148;
						num2 = 212;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 294;
					case 294:
						array3[11] = (byte)num5;
						num2 = 166;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 53;
					case 53:
						array[5] = array2[2];
						num = 123;
						goto end_IL_1f40;
					case 195:
						num22 = 165 - 47;
						num2 = 381;
						goto IL_1f40;
					case 338:
						array4[4] = (byte)num22;
						num2 = 165;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 318;
					case 332:
						array4[6] = 155;
						num2 = 180;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 348;
					case 348:
						num37 = num20 ^ num25;
						num2 = 399;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 268;
					case 268:
						num5 = 136 - 45;
						num3 = 90;
						continue;
					case 116:
						array3[26] = (byte)num5;
						num = 33;
						goto end_IL_1f40;
					case 14:
						num22 = 220 - 73;
						num3 = 143;
						continue;
					case 233:
						array3[17] = 210;
						num = 8;
						goto end_IL_1f40;
					case 19:
						array3[16] = 221;
						num2 = 236;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 335;
					case 335:
						array4[11] = (byte)num22;
						num3 = 23;
						continue;
					case 336:
						array3[29] = (byte)num5;
						num2 = 214;
						goto IL_1f40;
					case 13:
						array3[15] = (byte)num5;
						num = 388;
						goto end_IL_1f40;
					case 386:
						num5 = 58 + 45;
						num2 = 394;
						goto IL_1f40;
					case 198:
						array3[10] = 95;
						num = 359;
						goto end_IL_1f40;
					case 299:
						array4[10] = (byte)num22;
						num2 = 376;
						goto IL_1f40;
					case 7:
						array3[11] = (byte)num5;
						num3 = 153;
						continue;
					case 406:
						array4[5] = 108;
						num = 14;
						goto end_IL_1f40;
					case 393:
						num5 = 104 + 79;
						num3 = 296;
						continue;
					case 34:
						array[9] = array2[4];
						num2 = 80;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 213;
					case 213:
						array3[3] = (byte)num5;
						num = 9;
						goto end_IL_1f40;
					case 187:
						array3[13] = (byte)num5;
						num3 = 159;
						continue;
					case 351:
						num34++;
						num = 216;
						goto end_IL_1f40;
					case 119:
						array3[23] = (byte)num5;
						num = 243;
						goto end_IL_1f40;
					case 358:
						array3[15] = 116;
						num2 = 82;
						goto IL_1f40;
					case 368:
						num22 = 170 - 56;
						num = 338;
						goto end_IL_1f40;
					case 88:
						array3[17] = (byte)num5;
						num3 = 233;
						continue;
					case 330:
						array3[24] = (byte)num5;
						num2 = 256;
						goto IL_1f40;
					case 108:
						array4[9] = 118;
						num2 = 229;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 65;
					case 65:
						array3[25] = (byte)num5;
						num3 = 395;
						continue;
					case 95:
						num5 = 118 + 20;
						num2 = 125;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 209;
					case 229:
						num22 = 22 + 33;
						num3 = 299;
						continue;
					case 81:
						array3[7] = 112;
						num2 = 280;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 83;
					case 83:
						array3[4] = 7;
						num2 = 304;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 297;
					case 31:
						array3[9] = 154;
						num3 = 102;
						continue;
					case 77:
						array3[20] = 188;
						goto case 138;
					case 300:
						array3[16] = 114;
						num2 = 79;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 35;
					case 35:
						num34 = 0;
						num3 = 244;
						continue;
					case 32:
						array4[11] = (byte)num22;
						num = 43;
						goto end_IL_1f40;
					case 98:
						array3[2] = (byte)num5;
						num3 = 365;
						continue;
					case 381:
						array4[15] = (byte)num22;
						num2 = 68;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 173;
					case 45:
						num22 = 223 - 74;
						num2 = 61;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 321;
					case 321:
						num22 = 123 + 2;
						num2 = 193;
						goto IL_1f40;
					case 204:
						if (num31 > 0)
						{
							num = 306;
							goto end_IL_1f40;
						}
						goto case 182;
					case 298:
						num5 = 187 + 47;
						num2 = 17;
						goto IL_1f40;
					case 10:
						array3[20] = (byte)num5;
						num3 = 273;
						continue;
					case 136:
						num35 = 0;
						num3 = 369;
						continue;
					case 216:
					case 244:
						if (num34 >= num31)
						{
							goto IL_0b7b;
						}
						if (num34 > 0)
						{
							goto IL_01c7;
						}
						goto case 286;
					case 58:
						num27 = (uint)num23;
						num2 = 269;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 356;
					case 356:
						array3[21] = 91;
						num3 = 346;
						continue;
					case 366:
						array3[0] = (byte)num5;
						num2 = 164;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 390;
					case 97:
						num5 = 8 + 85;
						num2 = 13;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 239;
					case 239:
						array3[14] = 79;
						num = 333;
						goto end_IL_1f40;
					case 225:
						array3[12] = (byte)num5;
						num3 = 401;
						continue;
					case 240:
						array3[14] = (byte)num5;
						num2 = 239;
						goto IL_1f40;
					case 142:
						num22 = 135 - 45;
						num = 315;
						goto end_IL_1f40;
					case 176:
						array6[num23 + 1] = (byte)((num32 & 0xFF00) >> 8);
						num = 355;
						goto end_IL_1f40;
					case 331:
						array3[29] = (byte)num5;
						num2 = 120;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 9;
					case 9:
						array3[3] = 213;
						num = 52;
						goto end_IL_1f40;
					case 303:
						num22 = 168 + 67;
						num3 = 291;
						continue;
					case 177:
						num5 = 56 + 86;
						num2 = 208;
						goto IL_1f40;
					case 109:
						array3[23] = 35;
						num2 = 192;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 243;
					case 243:
						num5 = 117 + 6;
						num2 = 215;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 386;
					case 183:
						array3[5] = (byte)num5;
						num = 197;
						goto end_IL_1f40;
					case 349:
						if (P_0 != -1)
						{
							goto case 37;
						}
						num2 = 361;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 181;
					case 181:
						num21 = 0u;
						num3 = 76;
						continue;
					case 192:
						num5 = 125 + 35;
						num3 = 209;
						continue;
					case 208:
						array3[31] = (byte)num5;
						num3 = 238;
						continue;
					case 249:
						Gaks5QQbMhPDMR4wnm(cryptoStream);
						num2 = 145;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 98;
					case 261:
						num22 = 208 - 69;
						num2 = 188;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 393;
					case 281:
						array3[19] = (byte)num5;
						num3 = 393;
						continue;
					case 134:
						array6[num23 + num33] = (byte)((num37 & num29) >> num35);
						num = 18;
						goto end_IL_1f40;
					case 376:
						num22 = 226 - 75;
						num2 = 174;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 253;
					case 114:
						array4[3] = 47;
						num2 = 113;
						goto IL_1f40;
					case 346:
						num5 = 139 - 46;
						num3 = 259;
						continue;
					case 152:
						num5 = 194 - 108;
						num2 = 146;
						goto IL_1f40;
					case 402:
						array3[29] = (byte)num5;
						num2 = 363;
						goto IL_1f40;
					case 221:
						array4[12] = (byte)num22;
						num2 = 384;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 218;
					case 218:
						num5 = 219 - 73;
						num = 130;
						goto end_IL_1f40;
					case 292:
						num5 = 118 + 83;
						num3 = 121;
						continue;
					case 23:
						array4[11] = 89;
						num = 261;
						goto end_IL_1f40;
					case 228:
						num22 = 162 - 54;
						num2 = 32;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 47;
					case 355:
						array6[num23 + 2] = (byte)((num32 & 0xFF0000) >> 16);
						num2 = 62;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 248;
					case 248:
						array4[6] = 95;
						num3 = 175;
						continue;
					case 241:
						array3[12] = 121;
						num = 282;
						goto end_IL_1f40;
					case 326:
						array4[15] = 130;
						num = 195;
						goto end_IL_1f40;
					case 79:
						array3[16] = 117;
						num3 = 19;
						continue;
					case 92:
					case 167:
						if (num24 >= num26)
						{
							num2 = 185;
							if (jbiqW1NwYKDd8rVks4())
							{
								goto IL_1f40;
							}
							goto case 15;
						}
						num28 = num24 % num36;
						num2 = 22;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 350;
					case 194:
						array3[3] = 53;
						num3 = 201;
						continue;
					case 282:
						num5 = 223 - 74;
						num3 = 219;
						continue;
					case 159:
						num5 = 72 + 71;
						num2 = 67;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 219;
					case 310:
						array3[20] = (byte)num5;
						num = 12;
						goto end_IL_1f40;
					case 290:
						array3[20] = (byte)num5;
						num2 = 77;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 60;
					case 60:
						num5 = 190 - 63;
						num = 290;
						goto end_IL_1f40;
					case 258:
						array3[18] = (byte)num5;
						num3 = 339;
						continue;
					case 46:
						array2 = (byte[])eDH2uIp08iPjup1Eij(fKVyQ8VY6gORrW92ua(S8F4bAey6y));
						num2 = 207;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 151;
					case 151:
						array3[6] = 99;
						num = 190;
						goto end_IL_1f40;
					case 315:
						array4[8] = (byte)num22;
						num3 = 303;
						continue;
					case 209:
						array3[23] = (byte)num5;
						num2 = 71;
						goto IL_1f40;
					case 24:
						array3[6] = (byte)num5;
						num2 = 151;
						goto IL_1f40;
					case 128:
						num22 = 11 + 103;
						num = 59;
						goto end_IL_1f40;
					case 214:
						num5 = 81 + 4;
						num2 = 402;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 378;
					case 112:
						array6 = new byte[array5.Length];
						num3 = 287;
						continue;
					case 21:
						array4[12] = (byte)num22;
						num3 = 140;
						continue;
					case 387:
						array4[1] = 114;
						num3 = 345;
						continue;
					case 266:
						num35 += 8;
						num3 = 134;
						continue;
					case 196:
						num5 = 103 + 115;
						num = 183;
						goto end_IL_1f40;
					case 345:
						array4[1] = 117;
						num2 = 205;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 163;
					case 160:
						array4[9] = (byte)num22;
						num2 = 108;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 26;
					case 325:
						array3[31] = (byte)num5;
						num = 73;
						goto end_IL_1f40;
					case 223:
						array4[10] = 68;
						num = 409;
						goto end_IL_1f40;
					case 17:
						array3[27] = (byte)num5;
						num3 = 218;
						continue;
					case 263:
						Gaks5QQbMhPDMR4wnm(memoryStream);
						num = 249;
						goto end_IL_1f40;
					case 155:
						bWf44DldXK = (byte[])IFUENqPsM8pX13C8HT(memoryStream);
						num = 263;
						goto end_IL_1f40;
					case 220:
						num5 = 19 + 90;
						num = 253;
						goto end_IL_1f40;
					case 87:
						array3[11] = (byte)num5;
						num2 = 41;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 389;
					case 389:
						bwZfVU3AoiA7xt7U4D(binaryReader);
						num2 = 397;
						goto IL_1f40;
					case 133:
						array3[28] = 224;
						num2 = 247;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 309;
					case 309:
						array3[10] = 161;
						num3 = 54;
						continue;
					case 99:
						num22 = 52 - 22;
						num2 = 206;
						goto IL_1f40;
					case 219:
						array3[12] = (byte)num5;
						num2 = 149;
						goto IL_1f40;
					case 42:
						num22 = 181 - 60;
						num = 396;
						goto end_IL_1f40;
					case 322:
						array3[18] = 134;
						num3 = 337;
						continue;
					case 253:
						array3[5] = (byte)num5;
						num = 196;
						goto end_IL_1f40;
					case 57:
						array7 = array3;
						num = 342;
						goto end_IL_1f40;
					case 363:
						num5 = 131 - 43;
						num3 = 331;
						continue;
					case 47:
						array3[19] = 247;
						num2 = 60;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 141;
					case 141:
						array3[16] = (byte)num5;
						num2 = 340;
						goto IL_1f40;
					case 3:
						array3[9] = 22;
						num3 = 309;
						continue;
					case 150:
						array4[7] = 46;
						num3 = 275;
						continue;
					case 139:
						num5 = 124 + 52;
						num = 310;
						goto end_IL_1f40;
					case 327:
						array3[9] = 130;
						num = 3;
						goto end_IL_1f40;
					case 245:
						num5 = 195 - 65;
						num = 173;
						goto end_IL_1f40;
					case 67:
						array3[14] = (byte)num5;
						num2 = 403;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 293;
					case 293:
						array3[31] = 128;
						num2 = 391;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 215;
					case 215:
						array3[23] = (byte)num5;
						num2 = 109;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 334;
					case 334:
						array3[0] = 19;
						num = 122;
						goto end_IL_1f40;
					case 255:
						num5 = 155 - 51;
						num2 = 65;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 20;
					case 20:
						num29 = 255u;
						num3 = 136;
						continue;
					case 15:
						num5 = 173 - 57;
						num2 = 336;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 291;
					case 291:
						array4[8] = (byte)num22;
						num2 = 404;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 251;
					case 70:
						array3[16] = (byte)num5;
						num = 300;
						goto end_IL_1f40;
					case 140:
						num22 = 45 + 8;
						num2 = 170;
						goto IL_1f40;
					case 82:
						array3[15] = 113;
						num = 370;
						goto end_IL_1f40;
					case 179:
						if (array2.Length > 0)
						{
							num2 = 226;
							if (!WLwWUNZeoXB1VhHF43())
							{
								goto IL_1f40;
							}
							goto case 261;
						}
						goto case 118;
					case 52:
						array3[4] = 201;
						num = 161;
						goto end_IL_1f40;
					case 115:
					case 311:
						num7 = num20;
						num2 = 51;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 203;
					case 203:
						num22 = 46 + 124;
						num2 = 307;
						goto IL_1f40;
					case 324:
						num5 = 126 - 42;
						num3 = 111;
						continue;
					case 175:
						array4[6] = 227;
						num2 = 39;
						goto IL_1f40;
					case 193:
						array4[9] = (byte)num22;
						num = 126;
						goto end_IL_1f40;
					case 184:
						array[13] = array2[6];
						num2 = 1;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 340;
					case 384:
						num22 = 223 - 74;
						num2 = 235;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 296;
					case 296:
						array3[19] = (byte)num5;
						num2 = 320;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 329;
					case 329:
						array3[1] = (byte)num5;
						num = 211;
						goto end_IL_1f40;
					case 107:
						num26 = array5.Length / 4;
						num2 = 112;
						goto IL_1f40;
					case 149:
						num5 = 91 - 76;
						num = 225;
						goto end_IL_1f40;
					case 237:
						array3[21] = 119;
						num2 = 356;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 330;
					case 217:
						array3[0] = (byte)num5;
						num2 = 334;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 212;
					case 18:
						num33++;
						num2 = 318;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 367;
					case 367:
						num22 = 131 - 43;
						num3 = 0;
						continue;
					case 178:
						array3[30] = (byte)num5;
						num2 = 66;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 408;
					case 408:
						if (bWf44DldXK.Length == 0)
						{
							num3 = 252;
							continue;
						}
						goto case 29;
					case 130:
						array3[28] = (byte)num5;
						num2 = 231;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 231;
					case 231:
						num5 = 236 - 78;
						num = 378;
						goto end_IL_1f40;
					case 392:
						array3[13] = 134;
						num2 = 103;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 256;
					case 256:
						array3[25] = 78;
						num = 255;
						goto end_IL_1f40;
					case 395:
						num5 = 130 + 24;
						num2 = 16;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 399;
					case 399:
						num33 = 0;
						num = 385;
						goto end_IL_1f40;
					case 372:
						array3[1] = 21;
						num = 95;
						goto end_IL_1f40;
					case 230:
						array3[30] = 116;
						num2 = 265;
						goto IL_1f40;
					case 62:
						array6[num23 + 3] = (byte)((num32 & 0xFF000000u) >> 24);
						num2 = 189;
						goto IL_1f40;
					case 113:
						array4[3] = 6;
						num2 = 368;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 50;
					case 50:
						array3[29] = 19;
						num = 6;
						goto end_IL_1f40;
					case 164:
						array3[0] = 123;
						num = 278;
						goto end_IL_1f40;
					case 124:
						num22 = 53 + 95;
						num2 = 72;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 274;
					case 274:
						num5 = 196 - 65;
						num2 = 312;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 285;
					case 63:
						array3[0] = (byte)num5;
						num2 = 276;
						goto IL_1f40;
					case 269:
						num25 = (uint)((array5[num27 + 3] << 24) | (array5[num27 + 2] << 16) | (array5[num27 + 1] << 8) | array5[num27]);
						num2 = 115;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 242;
					case 48:
						array3[8] = (byte)num5;
						num2 = 362;
						goto IL_1f40;
					case 172:
						array4[7] = (byte)num22;
						num2 = 86;
						goto IL_1f40;
					case 314:
						num22 = 142 - 47;
						num2 = 335;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 137;
					case 202:
						array3[9] = 106;
						num2 = 26;
						goto IL_1f40;
					case 132:
						array4[1] = 207;
						num = 390;
						goto end_IL_1f40;
					case 267:
						num5 = 105 + 63;
						num3 = 98;
						continue;
					case 353:
						array4[14] = 159;
						num2 = 373;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 319;
					case 344:
						array4[15] = (byte)num22;
						num3 = 91;
						continue;
					case 163:
						array3[19] = (byte)num5;
						num2 = 47;
						goto IL_1f40;
					case 279:
						cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
						num2 = 270;
						goto IL_1f40;
					case 352:
						array3[27] = 122;
						num = 298;
						goto end_IL_1f40;
					case 78:
						xjh4vthSSgyHYqlK9s(cryptoStream);
						num = 155;
						goto end_IL_1f40;
					case 210:
						num20 = num7;
						num2 = 350;
						goto IL_1f40;
					case 339:
						num5 = 180 - 60;
						num3 = 281;
						continue;
					case 252:
						binaryReader = new BinaryReader((Stream)vcwGhru3h87iypPmIv(S8F4bAey6y, "1fdylN9D17sMgnWIM1.LFAh7ukm4ZyGwvxFnF"));
						num3 = 319;
						continue;
					case 242:
						array4[14] = (byte)num22;
						num2 = 117;
						goto IL_1f40;
					case 185:
						bWf44DldXK = array6;
						num3 = 29;
						continue;
					case 259:
						array3[21] = (byte)num5;
						num = 347;
						goto end_IL_1f40;
					case 265:
						array3[30] = 230;
						num2 = 293;
						goto IL_1f40;
					case 51:
						num20 = 0u;
						num = 2;
						goto end_IL_1f40;
					case 312:
						array3[7] = (byte)num5;
						num2 = 81;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 84;
					case 84:
						array4[6] = (byte)num22;
						num3 = 332;
						continue;
					case 305:
						num5 = 208 - 69;
						num3 = 24;
						continue;
					case 38:
						array3[8] = 114;
						num = 364;
						goto end_IL_1f40;
					case 341:
						array3[17] = 78;
						num2 = 25;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 255;
					case 111:
						array3[13] = (byte)num5;
						num2 = 392;
						goto IL_1f40;
					case 278:
						num5 = 43 + 102;
						num2 = 217;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 90;
					case 90:
						array3[28] = (byte)num5;
						num2 = 133;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 157;
					case 157:
						num5 = 121 + 34;
						num2 = 213;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 343;
					case 343:
						array3[20] = (byte)num5;
						num2 = 139;
						goto IL_1f40;
					case 328:
						array4[13] = 95;
						num = 99;
						goto end_IL_1f40;
					case 272:
						goto IL_1dfd;
					case 207:
						if (array2 != null)
						{
							num = 179;
							goto end_IL_1f40;
						}
						goto case 118;
					case 40:
						if (num31 <= 0)
						{
							goto IL_096e;
						}
						num2 = 348;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 318;
					case 318:
					case 385:
						if (num33 < num31)
						{
							if (num33 > 0)
							{
								num2 = 227;
								if (0 == 0)
								{
									goto IL_1f40;
								}
								goto case 332;
							}
							goto case 134;
						}
						num2 = 382;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 238;
					case 238:
						num5 = 66 + 99;
						num2 = 325;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 115;
					case 135:
						num22 = 97 + 103;
						num2 = 289;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 308;
					case 308:
						array3[22] = 44;
						num3 = 129;
						continue;
					case 89:
						num25 = 0u;
						num3 = 271;
						continue;
					case 29:
						num4 = Pmm9CwMUxuQVWAY53K(bWf44DldXK, P_0);
						num3 = 410;
						continue;
					case 260:
						num5 = 49 + 114;
						num2 = 116;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 340;
					case 340:
						num5 = 27 + 81;
						num2 = 354;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 375;
					case 375:
						array3[29] = (byte)num5;
						goto case 50;
					default:
						num2 = 50;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 131;
					case 131:
						array3[22] = 125;
						num3 = 308;
						continue;
					case 404:
						array4[9] = 124;
						num3 = 321;
						continue;
					case 74:
						array3[8] = (byte)num5;
						num3 = 292;
						continue;
					case 96:
						array4[11] = (byte)num22;
						num3 = 314;
						continue;
					case 120:
						num5 = 14 + 39;
						num2 = 375;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 339;
					case 121:
						array3[8] = (byte)num5;
						num = 264;
						goto end_IL_1f40;
					case 191:
						num22 = 140 + 32;
						num2 = 221;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 71;
					case 71:
						array3[24] = 31;
						num2 = 154;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 284;
					case 284:
						array4[4] = 65;
						num3 = 406;
						continue;
					case 359:
						num5 = 56 - 12;
						num = 69;
						goto end_IL_1f40;
					case 126:
						num22 = 53 + 63;
						num2 = 160;
						goto IL_1f40;
					case 264:
						num5 = 195 - 65;
						num = 48;
						goto end_IL_1f40;
					case 118:
						num30 = 0;
						num2 = 246;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 95;
					case 171:
					case 246:
						goto end_IL_1f44;
					case 125:
						array3[2] = (byte)num5;
						num = 267;
						goto end_IL_1f40;
					case 147:
						array3[7] = 212;
						num2 = 38;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 11;
					case 11:
						num5 = 79 + 1;
						num = 169;
						goto end_IL_1f40;
					case 145:
						array5 = bWf44DldXK;
						num = 37;
						goto end_IL_1f40;
					case 137:
						array4[4] = (byte)num22;
						num2 = 42;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 301;
					case 301:
						array4[0] = 118;
						num2 = 45;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 295;
					case 295:
						num22 = 160 - 53;
						num = 96;
						goto end_IL_1f40;
					case 4:
						num22 = 100 - 20;
						num3 = 360;
						continue;
					case 100:
						array4[3] = 168;
						num2 = 114;
						goto IL_1f40;
					case 6:
						num5 = 204 - 68;
						num2 = 178;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 286;
					case 286:
						num25 |= array5[^(1 + num34)];
						num3 = 351;
						continue;
					case 66:
						array3[30] = 223;
						num2 = 230;
						goto IL_1f40;
					case 280:
						array3[7] = 94;
						num = 147;
						goto end_IL_1f40;
					case 297:
						transform = (ICryptoTransform)hDE8I2BGllqSyZFuGS(symmetricAlgorithm, array7, array);
						num = 168;
						goto end_IL_1f40;
					case 374:
						array4[14] = 133;
						num2 = 124;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 93;
					case 93:
						array3[28] = 126;
						num2 = 268;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 165;
					case 165:
						num22 = 203 - 67;
						num2 = 137;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 4;
					case 302:
						num22 = 226 - 75;
						num2 = 344;
						goto IL_1f40;
					case 25:
						num5 = 107 + 43;
						num3 = 88;
						continue;
					case 173:
						array3[22] = (byte)num5;
						num2 = 131;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 319;
					case 319:
						iagff28oRrxDYZrFkt(UIqksekkRO6YBVJgjx(binaryReader), 0L);
						num3 = 106;
						continue;
					case 127:
						array4[0] = 27;
						num3 = 36;
						continue;
					case 357:
						num5 = 163 - 54;
						num2 = 366;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 206;
					case 206:
						array4[13] = (byte)num22;
						num3 = 353;
						continue;
					case 288:
						array3[24] = 137;
						num = 75;
						goto end_IL_1f40;
					case 396:
						array4[4] = (byte)num22;
						num2 = 284;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 320;
					case 320:
						num5 = 86 + 79;
						num = 163;
						goto end_IL_1f40;
					case 59:
						array4[8] = (byte)num22;
						num2 = 142;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 234;
					case 234:
						num30++;
						num3 = 171;
						continue;
					case 227:
						num29 <<= 8;
						num2 = 266;
						goto IL_1f40;
					case 190:
						array3[6] = 99;
						num = 274;
						goto end_IL_1f40;
					case 364:
						num5 = 10 + 88;
						num2 = 74;
						goto IL_1f40;
					case 186:
						array3[24] = 150;
						num = 288;
						goto end_IL_1f40;
					case 201:
						array3[3] = 74;
						num = 55;
						goto end_IL_1f40;
					case 350:
						if (num24 == num26 - 1)
						{
							num2 = 40;
							goto IL_1f40;
						}
						goto IL_096e;
					case 407:
						array3[18] = (byte)num5;
						num3 = 200;
						continue;
					case 401:
						array3[13] = 104;
						num2 = 324;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 117;
					case 117:
						num22 = 239 - 79;
						num = 316;
						goto end_IL_1f40;
					case 398:
						array3[27] = (byte)num5;
						num2 = 352;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 85;
					case 85:
						num22 = 99 + 113;
						num2 = 21;
						goto IL_1f40;
					case 30:
						array3[5] = (byte)num5;
						num2 = 220;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 157;
					case 273:
						array3[20] = 107;
						num2 = 237;
						goto IL_1f40;
					case 69:
						array3[10] = (byte)num5;
						num2 = 104;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 153;
					case 153:
						num5 = 228 - 76;
						num = 262;
						goto end_IL_1f40;
					case 61:
						array4[0] = (byte)num22;
						num = 127;
						goto end_IL_1f40;
					case 224:
						num5 = 28 + 118;
						num = 323;
						goto end_IL_1f40;
					case 362:
						array3[8] = 90;
						num3 = 202;
						continue;
					case 72:
						array4[14] = (byte)num22;
						num = 277;
						goto end_IL_1f40;
					case 380:
						P7gcKrYU9BiUKC9j81(array);
						num2 = 46;
						goto IL_1f40;
					case 26:
						array3[9] = 128;
						num = 31;
						goto end_IL_1f40;
					case 129:
						num5 = 188 - 62;
						num3 = 119;
						continue;
					case 250:
						array3[3] = (byte)num5;
						num2 = 157;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 283;
					case 283:
						array3[22] = 165;
						num = 245;
						goto end_IL_1f40;
					case 307:
						array4[5] = (byte)num22;
						num3 = 251;
						continue;
					case 313:
						num5 = 232 - 77;
						num2 = 398;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 163;
					case 104:
						num5 = 220 - 73;
						num2 = 294;
						goto IL_1f40;
					case 409:
						num22 = 96 + 41;
						num2 = 56;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 141;
					case 169:
						array3[27] = (byte)num5;
						num = 313;
						goto end_IL_1f40;
					case 101:
						array4[5] = 55;
						num = 203;
						goto end_IL_1f40;
					case 41:
						num5 = 123 - 115;
						num3 = 7;
						continue;
					case 373:
						num22 = 48 + 21;
						num2 = 242;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 332;
					case 174:
						array4[10] = (byte)num22;
						num2 = 223;
						goto IL_1f40;
					case 247:
						array3[28] = 10;
						num3 = 15;
						continue;
					case 257:
						array4[1] = (byte)num22;
						num2 = 132;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 14;
					case 235:
						array4[13] = (byte)num22;
						num3 = 328;
						continue;
					case 12:
						num5 = 90 + 124;
						num = 10;
						goto end_IL_1f40;
					case 226:
						array[1] = array2[0];
						num3 = 254;
						continue;
					case 236:
						num5 = 127 + 18;
						num2 = 141;
						if (jbiqW1NwYKDd8rVks4())
						{
							goto IL_1f40;
						}
						goto case 144;
					case 144:
						num24 = 0;
						num = 92;
						goto end_IL_1f40;
					case 276:
						array3[0] = 149;
						num3 = 357;
						continue;
					case 377:
						array4[1] = (byte)num22;
						num2 = 387;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 361;
					case 371:
						array4[7] = 154;
						num = 150;
						goto end_IL_1f40;
					case 123:
						array[7] = array2[3];
						num2 = 34;
						goto IL_1f40;
					case 394:
						array3[12] = (byte)num5;
						num = 241;
						goto end_IL_1f40;
					case 222:
						num5 = 137 - 45;
						num2 = 407;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 379;
					case 379:
						num27 = (uint)(num28 * 4);
						num = 383;
						goto end_IL_1f40;
					case 33:
						array3[26] = 162;
						num = 152;
						goto end_IL_1f40;
					case 360:
						array4[2] = (byte)num22;
						num3 = 100;
						continue;
					case 188:
						array4[11] = (byte)num22;
						num3 = 228;
						continue;
					case 232:
						array4[5] = 146;
						num2 = 101;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 363;
					case 199:
						array4[6] = (byte)num22;
						num = 248;
						goto end_IL_1f40;
					case 205:
						num22 = 4 + 76;
						num2 = 257;
						goto IL_1f40;
					case 180:
						num22 = 196 - 65;
						num2 = 199;
						goto IL_1f40;
					case 316:
						array4[14] = (byte)num22;
						num2 = 374;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 262;
					case 166:
						num5 = 149 - 49;
						num2 = 87;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 64;
					case 64:
					case 105:
						array3[15] = (byte)num5;
						num = 358;
						goto end_IL_1f40;
					case 56:
						array4[10] = (byte)num22;
						num3 = 295;
						continue;
					case 400:
						array4[8] = (byte)num22;
						num = 128;
						goto end_IL_1f40;
					case 8:
						array3[18] = 104;
						num3 = 222;
						continue;
					case 369:
						if (num24 != num26 - 1)
						{
							goto IL_1e72;
						}
						num2 = 272;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 189;
					case 189:
					case 382:
						num24++;
						num = 167;
						goto end_IL_1f40;
					case 323:
						array3[1] = (byte)num5;
						num2 = 372;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 138;
					case 36:
						num22 = 22 + 56;
						num = 377;
						goto end_IL_1f40;
					case 388:
						goto IL_31ee;
					case 76:
						num25 = 0u;
						num = 204;
						goto end_IL_1f40;
					case 22:
						num23 = num24 * 4;
						num3 = 379;
						continue;
					case 0:
						array4[15] = (byte)num22;
						num = 302;
						goto end_IL_1f40;
					case 39:
						num22 = 24 + 75;
						num3 = 172;
						continue;
					case 390:
						array4[2] = 61;
						num2 = 135;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 391;
					case 391:
						array3[31] = 132;
						num2 = 177;
						goto IL_1f40;
					case 347:
						array3[21] = 101;
						num2 = 44;
						goto IL_1f40;
					case 333:
						array3[15] = 109;
						num2 = 97;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 182;
					case 182:
						num27 = 0u;
						num3 = 144;
						continue;
					case 122:
						num5 = 129 - 43;
						num3 = 329;
						continue;
					case 110:
						array3[10] = (byte)num5;
						num2 = 198;
						goto IL_1f40;
					case 200:
						array3[18] = 112;
						num3 = 322;
						continue;
					case 378:
						array3[28] = (byte)num5;
						num3 = 93;
						continue;
					case 275:
						num22 = 14 + 63;
						num = 400;
						goto end_IL_1f40;
					case 16:
						array3[25] = (byte)num5;
						num = 260;
						goto end_IL_1f40;
					case 271:
						num20 += num21;
						num2 = 35;
						if (!WLwWUNZeoXB1VhHF43())
						{
							goto IL_1f40;
						}
						goto case 363;
					case 2:
					{
						uint num6 = num7;
						uint num8 = num7;
						uint num9 = 2054530674u;
						uint num10 = 962775699u;
						uint num11 = 159569972u;
						uint num12 = 1557346043u;
						uint num13 = 1859603092u;
						uint num14 = ((num9 << 8) | (num9 >> 24)) ^ num11;
						uint num15 = num14 & 0xF0F0F0F;
						num14 &= 0xF0F0F0F0u;
						num9 = (num14 >> 4) | (num15 << 4);
						if ((double)num12 == 0.0)
						{
							num12--;
						}
						uint num16 = (uint)((double)num10 / (double)num12 + (double)num12);
						num12 = (uint)((double)((uint)((double)num10 / 1883232818.0) ^ num16) + (double)num10);
						if ((double)num10 == 0.0)
						{
							num10--;
						}
						uint num17 = (uint)((double)num9 / (double)num10 + (double)num10);
						num10 = (uint)((uint)((int)(-21616 - num9) * (int)num17) + -21616);
						if ((double)num11 == 0.0)
						{
							num11--;
						}
						uint num18 = (uint)(1610515793.0 / (double)num11 + (double)num11);
						num11 = (1605182283 - num9) * num18 + 1605182283;
						ulong num19 = 1088278075uL;
						num19 |= 1;
						num13 = (uint)(num13 * num13 % num19);
						num8 ^= num8 << 7;
						num8 += num10;
						num8 ^= num8 >> 9;
						num8 += num11;
						num8 ^= num8 << 5;
						num8 += num13;
						num8 = (((num9 << 9) + num12) ^ num10) + num8;
						num7 = num6 + (uint)(double)num8;
						num2 = 210;
						goto IL_1f40;
					}
					case 44:
						num5 = 11 + 19;
						num2 = 94;
						if (0 == 0)
						{
							goto IL_1f40;
						}
						goto case 80;
					case 80:
						array[11] = array2[5];
						num2 = 184;
						goto IL_1f40;
					case 410:
						try
						{
							return (string)UGE37wnk6fexYqXKn2(dF4lhbw8RF5tDHAvrU(), bWf44DldXK, P_0 + 4, num4);
						}
						catch
						{
						}
						return "";
					case 168:
						memoryStream = new MemoryStream();
						num2 = 279;
						if (true)
						{
							goto IL_1f40;
						}
						goto case 195;
					case 361:
						{
							symmetricAlgorithm = (SymmetricAlgorithm)AI6PrC0hn4BB0RHmxr();
							num2 = 5;
							if (!WLwWUNZeoXB1VhHF43())
							{
								goto IL_1f40;
							}
							goto case 121;
						}
						IL_096e:
						num32 = num20 ^ num25;
						num3 = 317;
						continue;
					}
					array3[21] = 57;
					num2 = 283;
					goto IL_1f40;
					IL_31ee:
					num5 = 82 + 48;
					_ = 0;
					if (!jbiqW1NwYKDd8rVks4())
					{
						num = 156;
						goto end_IL_1f40;
					}
					num3 = 64;
					continue;
					IL_0090:
					array4[14] = 60;
					num = 285;
					goto end_IL_1f40;
					IL_0071:
					array4[11] = 32;
					num = 85;
					goto end_IL_1f40;
					IL_1dfd:
					if (num31 > 0)
					{
						num = 89;
						goto end_IL_1f40;
					}
					goto IL_1e72;
					IL_00c1:
					num21 = (uint)((array7[num27 + 3] << 24) | (array7[num27 + 2] << 16) | (array7[num27 + 1] << 8) | array7[num27]);
					num = 20;
					goto end_IL_1f40;
					IL_1e72:
					num20 += num21;
					num = 58;
					goto end_IL_1f40;
					IL_0b7b:
					num = 311;
					goto end_IL_1f40;
					IL_01c7:
					num = 27;
					goto end_IL_1f40;
					IL_00f6:
					array6[num23] = (byte)(num32 & 0xFF);
					num = 176;
					goto end_IL_1f40;
					continue;
					end_IL_1f44:
					break;
				}
				if (num30 < array.Length)
				{
					array7[num30] ^= array[num30];
					num = 234;
				}
				else
				{
					num = 349;
				}
				break;
				continue;
				end_IL_1f40:
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
	internal static string qtKSCDN7YZ(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int yY0S00dnG5()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void QrrSEBToIn()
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
	private static Delegate q3HSpV1UJL(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nSYStypauw(object P_0)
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
	[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
	private static byte[] DlgSnk1cyk(string P_0)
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
	[pAT5NYNENus1BYEtQQ(typeof(pAT5NYNENus1BYEtQQ.uZVn9yxarPUhKPkBfA<object>[]))]
	private static byte[] b1CSAV9AYT(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = KfUSabEe9A();
		symmetricAlgorithm.Key = new byte[32]
		{
			142, 181, 227, 49, 10, 190, 38, 18, 55, 9,
			163, 128, 130, 251, 220, 17, 192, 189, 65, 87,
			117, 83, 177, 219, 230, 173, 95, 110, 200, 150,
			233, 119
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			54, 71, 219, 227, 186, 50, 142, 75, 37, 205,
			47, 101, 168, 106, 44, 121
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] rN9SYYgDV6()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] dCNSr0vkwJ()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] HxOSvwUV5q()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] O3GScG8cJu()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] v60Sq7rEQn()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] z6uSIi362Z()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] MZgSe2Jbtu()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] ysFSsuBiuV()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] XC7SD3EPAV()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] fX3SzT3X9X()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BaXwKYylROfnSVgivF()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object vcwGhru3h87iypPmIv(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object UIqksekkRO6YBVJgjx(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void iagff28oRrxDYZrFkt(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long BLxIxWSIEOlfniPLbc(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object S5YVayKKop9Gn86BtS(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void bwZfVU3AoiA7xt7U4D(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void P7gcKrYU9BiUKC9j81(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object fKVyQ8VY6gORrW92ua(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object eDH2uIp08iPjup1Eij(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object AI6PrC0hn4BB0RHmxr()
	{
		return KfUSabEe9A();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yygS7JaSr99OQx9ipG(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object hDE8I2BGllqSyZFuGS(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void qpx6vlegHfnt3XViwG(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void xjh4vthSSgyHYqlK9s(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object IFUENqPsM8pX13C8HT(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Gaks5QQbMhPDMR4wnm(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int Pmm9CwMUxuQVWAY53K(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object dF4lhbw8RF5tDHAvrU()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object UGE37wnk6fexYqXKn2(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool jbiqW1NwYKDd8rVks4()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool WLwWUNZeoXB1VhHF43()
	{
		return false;
	}
}
