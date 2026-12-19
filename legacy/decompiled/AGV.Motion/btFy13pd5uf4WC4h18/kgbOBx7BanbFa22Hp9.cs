using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using cJxwT5Abi5ieaPFhYb;

namespace btFy13pd5uf4WC4h18;

internal class kgbOBx7BanbFa22Hp9
{
	internal class e6n0ejBIUP7FlAAGH4 : Attribute
	{
		internal class zcty0k3N9IXxl9ukmD<T>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public zcty0k3N9IXxl9ukmD()
			{
				VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[e6n0ejBIUP7FlAAGH4(typeof(zcty0k3N9IXxl9ukmD<object>[]))]
		public e6n0ejBIUP7FlAAGH4(object P_0)
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
		}
	}

	internal class mX5TgU2XyqskVSIvZp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (P4Y0EqEQ3Z(Convert.ToBase64String(HFTWXQDf6q.GetName().GetPublicKeyToken()), " ") != "  ")
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
		internal static string P4Y0EqEQ3Z(string P_0, string P_1)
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
			byte[] iV = L4h818p6n(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = hHpd90tFy();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public mX5TgU2XyqskVSIvZp()
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint x9sntTdHHfjBTD0RRb(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr UHZkqqEE9b4i25jSGW();

	internal struct KwtUps8tElfujnPScH
	{
		internal bool fVV08Qgyut;

		internal byte[] NWE04v1tMt;
	}

	[Flags]
	private enum CZYQDol83sqHmWPvfc
	{

	}

	private static bool ogYbz8vgjf;

	private static IntPtr Q8IWwryOCG;

	private static object EVMW77RJoj;

	private static int[] TniWcONhc7;

	private static SortedList RsNWBMNjyy;

	private static int xuQWCcq9DC;

	internal static x9sntTdHHfjBTD0RRb wNs00NSNU4;

	internal static x9sntTdHHfjBTD0RRb ac80OR2c1l;

	private static bool pZVWRHwYBY;

	private static IntPtr tBaWqqfEvG;

	private static bool B5dWJKNHSk;

	private static long uFbWavnN0O;

	private static byte[] XecWblCCOh;

	private static byte[] wuZWW7I9PC;

	private static long HtqWpnZWPx;

	private static bool JPLW6i1clc;

	private static IntPtr EvmWFuSo9s;

	private static Assembly HFTWXQDf6q;

	private static bool AqoWnItqRT;

	[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
	private static bool hNJWMD7KEw;

	private static int EUuWvQJhJO;

	private static int JXpW2cWZln;

	private static bool LhNWd02u25;

	private static int D5aWQQgWOY;

	internal static Hashtable yIq0dLwqw2;

	private static byte[] H8MWlV4Tsv;

	private static uint[] bhFW3sbsFK;

	private static byte[] IdBWEmw2ik;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static kgbOBx7BanbFa22Hp9()
	{
		ogYbz8vgjf = false;
		HFTWXQDf6q = typeof(kgbOBx7BanbFa22Hp9).Assembly;
		bhFW3sbsFK = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		B5dWJKNHSk = false;
		LhNWd02u25 = false;
		IdBWEmw2ik = new byte[0];
		H8MWlV4Tsv = new byte[0];
		XecWblCCOh = new byte[0];
		wuZWW7I9PC = new byte[0];
		EvmWFuSo9s = IntPtr.Zero;
		Q8IWwryOCG = IntPtr.Zero;
		EVMW77RJoj = new string[0];
		TniWcONhc7 = new int[0];
		D5aWQQgWOY = 1;
		AqoWnItqRT = false;
		RsNWBMNjyy = new SortedList();
		xuQWCcq9DC = 0;
		HtqWpnZWPx = 0L;
		wNs00NSNU4 = null;
		ac80OR2c1l = null;
		uFbWavnN0O = 0L;
		JXpW2cWZln = 0;
		pZVWRHwYBY = false;
		JPLW6i1clc = false;
		EUuWvQJhJO = 0;
		tBaWqqfEvG = IntPtr.Zero;
		hNJWMD7KEw = false;
		yIq0dLwqw2 = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void iUpQP7p2lFLc5()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] jFTO0IAwg(byte[] P_0)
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
			URFb09vkrT(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			URFb09vkrT(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			URFb09vkrT(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			URFb09vkrT(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			URFb09vkrT(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			URFb09vkrT(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			URFb09vkrT(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			URFb09vkrT(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			URFb09vkrT(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			URFb09vkrT(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			URFb09vkrT(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			URFb09vkrT(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			URFb09vkrT(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			URFb09vkrT(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			URFb09vkrT(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			URFb09vkrT(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			oL1bgh0bCG(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			oL1bgh0bCG(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			oL1bgh0bCG(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			oL1bgh0bCG(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			oL1bgh0bCG(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			oL1bgh0bCG(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			oL1bgh0bCG(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			oL1bgh0bCG(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			oL1bgh0bCG(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			oL1bgh0bCG(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			oL1bgh0bCG(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			oL1bgh0bCG(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			oL1bgh0bCG(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			oL1bgh0bCG(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			oL1bgh0bCG(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			oL1bgh0bCG(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			oXYbTvqJkL(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			oXYbTvqJkL(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			oXYbTvqJkL(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			oXYbTvqJkL(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			oXYbTvqJkL(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			oXYbTvqJkL(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			oXYbTvqJkL(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			oXYbTvqJkL(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			oXYbTvqJkL(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			oXYbTvqJkL(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			oXYbTvqJkL(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			oXYbTvqJkL(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			oXYbTvqJkL(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			oXYbTvqJkL(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			oXYbTvqJkL(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			oXYbTvqJkL(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			cg7bUOX82T(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			cg7bUOX82T(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			cg7bUOX82T(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			cg7bUOX82T(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			cg7bUOX82T(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			cg7bUOX82T(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			cg7bUOX82T(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			cg7bUOX82T(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			cg7bUOX82T(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			cg7bUOX82T(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			cg7bUOX82T(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			cg7bUOX82T(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			cg7bUOX82T(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			cg7bUOX82T(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			cg7bUOX82T(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			cg7bUOX82T(ref num8, num9, num10, num7, 9u, 21, 64u, array);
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
	private static void URFb09vkrT(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + XxobDKYX0C(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + bhFW3sbsFK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void oL1bgh0bCG(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + XxobDKYX0C(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + bhFW3sbsFK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void oXYbTvqJkL(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + XxobDKYX0C(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + bhFW3sbsFK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void cg7bUOX82T(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + XxobDKYX0C(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + bhFW3sbsFK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint XxobDKYX0C(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool oBa2nbFa2()
	{
		if (!B5dWJKNHSk)
		{
			a3dE5uf4W();
			B5dWJKNHSk = true;
		}
		return LhNWd02u25;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm hHpd90tFy()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (oBa2nbFa2())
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
	internal static void a3dE5uf4W()
	{
		try
		{
			LhNWd02u25 = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] L4h818p6n(byte[] P_0)
	{
		if (!oBa2nbFa2())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return jFTO0IAwg(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint dhUbPieOVW(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
	internal static string ol99ukmDA(int P_0)
	{
		int num = 282;
		if (isrqlucrMWPNq1y6Sd())
		{
			goto IL_1520;
		}
		goto IL_2aba;
		IL_2aba:
		byte[] array = default(byte[]);
		int num25 = default(int);
		byte[] array3 = default(byte[]);
		byte[] array5 = default(byte[]);
		byte[] array2 = default(byte[]);
		int num10 = default(int);
		int num8 = default(int);
		int num9;
		uint num5 = default(uint);
		byte[] array6 = default(byte[]);
		BinaryReader binaryReader = default(BinaryReader);
		int num7 = default(int);
		int num3 = default(int);
		int num13 = default(int);
		uint num19 = default(uint);
		CryptoStream cryptoStream = default(CryptoStream);
		uint num14 = default(uint);
		int num20 = default(int);
		int num17 = default(int);
		int num4 = default(int);
		ICryptoTransform transform = default(ICryptoTransform);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		byte[] array7 = default(byte[]);
		uint num26 = default(uint);
		byte[] array4 = default(byte[]);
		MemoryStream memoryStream = default(MemoryStream);
		uint num21 = default(uint);
		uint num15 = default(uint);
		int num16 = default(int);
		uint num11 = default(uint);
		uint num6 = default(uint);
		int num12 = default(int);
		int num22 = default(int);
		int num18 = default(int);
		int num23 = default(int);
		int num24 = default(int);
		while (true)
		{
			IL_2aba_2:
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 153:
					break;
				case 96:
					goto IL_003e;
				case 46:
					goto IL_0056;
				case 302:
					goto IL_0075;
				case 240:
					array[9] = 89;
					num = 353;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 9;
				case 104:
				case 363:
					if (num25 >= array3.Length)
					{
						num = 200;
						if (rfJws6xIKZcYfx0UjT())
						{
							goto IL_2aba_2;
						}
						goto case 89;
					}
					array5[num25] ^= array3[num25];
					num2 = 115;
					continue;
				case 89:
					array2[14] = 116;
					num2 = 33;
					continue;
				case 24:
					array[19] = (byte)num10;
					num = 326;
					goto IL_2aba_2;
				case 68:
					array[3] = (byte)num10;
					num = 97;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 146;
				case 231:
					array2[10] = (byte)num8;
					num = 71;
					goto IL_2aba_2;
				case 414:
					num10 = 26 + 103;
					num9 = 236;
					goto IL_2ab6;
				case 351:
					array[20] = 117;
					num2 = 41;
					continue;
				case 339:
					num8 = 209 + 13;
					num = 111;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 113;
				case 113:
					num5 = 0u;
					num = 130;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 290;
				case 86:
					array6 = (byte[])WUqQ42qOooXL7MD1av(binaryReader, (int)dBRAeJJt2YnE2iFwxD(IobWPYdLYGMEa4mxh7(binaryReader)));
					num9 = 133;
					goto IL_2ab6;
				case 105:
					array[23] = (byte)num10;
					num9 = 149;
					goto IL_2ab6;
				case 314:
					array[0] = (byte)num10;
					num2 = 53;
					continue;
				case 34:
					array[4] = (byte)num7;
					num = 255;
					goto IL_2aba_2;
				case 269:
					array2[13] = (byte)num3;
					num9 = 415;
					goto IL_2ab6;
				case 0:
					array5 = array;
					num9 = 336;
					goto IL_2ab6;
				case 268:
					num10 = 44 + 100;
					num = 287;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 91;
				case 91:
					if (num13 > 0)
					{
						num = 76;
						goto IL_2aba_2;
					}
					goto IL_35ed;
				case 162:
					num7 = 200 - 86;
					num = 3;
					goto IL_2aba_2;
				case 37:
				{
					uint num27 = num19;
					uint num28 = num19;
					uint num29 = 1449805954u;
					uint num30 = 1328427951u;
					uint num31 = 318272171u;
					uint num32 = 678084608u;
					uint num33 = 1067233455u;
					uint num34 = ((num29 << 8) | (num29 >> 24)) ^ num31;
					uint num35 = num34 & 0xF0F0F0F;
					num34 &= 0xF0F0F0F0u;
					num29 = (num34 >> 4) | (num35 << 4);
					if ((double)num32 == 0.0)
					{
						num32--;
					}
					uint num36 = (uint)((double)num30 / (double)num32 + (double)num32);
					num32 = (uint)((double)((uint)((double)num30 / 1883232818.0) ^ num36) + (double)num30);
					if ((double)num30 == 0.0)
					{
						num30--;
					}
					uint num37 = (uint)((double)num29 / (double)num30 + (double)num30);
					num30 = (uint)((uint)((int)(-21616 - num29) * (int)num37) + -21616);
					if ((double)num31 == 0.0)
					{
						num31--;
					}
					uint num38 = (uint)(1610515793.0 / (double)num31 + (double)num31);
					num31 = (1605182283 - num29) * num38 + 1605182283;
					ulong num39 = 1088278075uL;
					num39 |= 1;
					num33 = (uint)(num33 * num33 % num39);
					num28 ^= num28 << 7;
					num28 += num30;
					num28 ^= num28 >> 9;
					num28 += num31;
					num28 ^= num28 << 5;
					num28 += num33;
					num28 = (((num29 << 9) + num32) ^ num30) + num28;
					num19 = num27 + (uint)(double)num28;
					num = 42;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 265;
				}
				case 265:
					rOtIpxZErAmMEIcm0c(cryptoStream, array6, 0, array6.Length);
					num = 284;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 41;
				case 401:
					num8 = 19 + 103;
					num2 = 300;
					continue;
				case 274:
					array[30] = 114;
					num9 = 118;
					goto IL_2ab6;
				case 365:
					array[10] = (byte)num7;
					num2 = 129;
					continue;
				case 164:
					array2[10] = (byte)num8;
					num2 = 110;
					continue;
				case 391:
					num14 <<= 8;
					num = 329;
					goto IL_2aba_2;
				case 245:
					array[19] = 150;
					num9 = 48;
					goto IL_2ab6;
				case 370:
					num20 = num17 * 4;
					num2 = 151;
					continue;
				case 71:
					array2[11] = 157;
					num9 = 292;
					goto IL_2ab6;
				case 309:
					array[22] = 160;
					num = 60;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 145;
				case 145:
					num4 = E865FrOhJrkwqrKaik(XecWblCCOh, P_0);
					num9 = 426;
					goto IL_2ab6;
				case 44:
					array2[0] = 38;
					num = 394;
					goto IL_2aba_2;
				case 221:
					array2[9] = (byte)num3;
					num = 345;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 312;
				case 62:
					num14 = 0u;
					num = 85;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 346;
				case 346:
					array[23] = 117;
					num9 = 134;
					goto IL_2ab6;
				case 398:
					array[31] = (byte)num7;
					num9 = 355;
					goto IL_2ab6;
				case 403:
					array[17] = 158;
					num9 = 222;
					goto IL_2ab6;
				case 193:
					array[21] = 158;
					num = 46;
					goto IL_2aba_2;
				case 136:
					num7 = 146 - 48;
					num = 117;
					goto IL_2aba_2;
				case 108:
					array[29] = 156;
					num = 364;
					goto IL_2aba_2;
				case 418:
					array[8] = (byte)num7;
					num9 = 124;
					goto IL_2ab6;
				case 248:
					num8 = 54 + 1;
					num9 = 101;
					goto IL_2ab6;
				case 226:
					array[22] = (byte)num10;
					num9 = 346;
					goto IL_2ab6;
				case 129:
					num10 = 82 + 56;
					num9 = 306;
					goto IL_2ab6;
				case 56:
					array[17] = (byte)num10;
					num9 = 170;
					goto IL_2ab6;
				case 379:
					num3 = 35 + 14;
					num = 269;
					goto IL_2aba_2;
				case 223:
					num7 = 233 - 77;
					num2 = 180;
					continue;
				case 142:
					num10 = 109 + 19;
					num = 314;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 139;
				case 80:
					array[6] = 188;
					num = 227;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 261;
				case 92:
					array[24] = 197;
					num9 = 411;
					goto IL_2ab6;
				case 337:
					array[17] = (byte)num7;
					num = 281;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 141;
				case 141:
					num3 = 145 - 48;
					num = 420;
					goto IL_2aba_2;
				case 389:
					array[13] = 99;
					num9 = 100;
					goto IL_2ab6;
				case 186:
					array[18] = 164;
					num9 = 83;
					goto IL_2ab6;
				case 147:
					array2[14] = 158;
					num9 = 9;
					goto IL_2ab6;
				case 259:
					array[18] = 108;
					num = 186;
					goto IL_2aba_2;
				case 18:
					array[17] = (byte)num10;
					num = 414;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 227;
				case 227:
					num10 = 20 + 101;
					num2 = 331;
					continue;
				case 171:
					num10 = 207 - 85;
					num2 = 226;
					continue;
				case 312:
					array2[6] = (byte)num8;
					num2 = 66;
					continue;
				case 121:
					array2[2] = 155;
					num9 = 424;
					goto IL_2ab6;
				case 181:
				case 298:
					num19 = num5;
					num2 = 195;
					continue;
				case 341:
					array2[1] = (byte)num8;
					num9 = 116;
					goto IL_2ab6;
				case 73:
					num10 = 78 + 101;
					num2 = 148;
					continue;
				case 275:
					num7 = 103 + 76;
					num = 294;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 373;
				case 336:
					array2 = new byte[16];
					num9 = 320;
					goto IL_2ab6;
				case 100:
					num10 = 130 - 43;
					num9 = 264;
					goto IL_2ab6;
				case 308:
					array2[7] = (byte)num3;
					num2 = 396;
					continue;
				case 198:
					transform = (ICryptoTransform)tZpXVrYyqj5qCZE15K(symmetricAlgorithm, array5, array3);
					num2 = 247;
					continue;
				case 190:
					num8 = 24 + 89;
					num = 20;
					goto IL_2aba_2;
				case 55:
					array7[num20 + 3] = (byte)((num26 & 0xFF000000u) >> 24);
					num2 = 78;
					continue;
				case 287:
					array[22] = (byte)num10;
					num = 64;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 110;
				case 110:
					num3 = 82 + 56;
					num = 218;
					goto IL_2aba_2;
				case 387:
					array7[num20 + 2] = (byte)((num26 & 0xFF0000) >> 16);
					num9 = 55;
					goto IL_2ab6;
				case 340:
					array2[7] = 123;
					num9 = 350;
					goto IL_2ab6;
				case 117:
					array[31] = (byte)num7;
					num = 2;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 348;
				case 348:
					array[30] = 107;
					num9 = 177;
					goto IL_2ab6;
				case 237:
					array[16] = 72;
					num = 17;
					goto IL_2aba_2;
				case 323:
					goto IL_0b90;
				case 361:
					array[26] = 156;
					num2 = 380;
					continue;
				case 159:
					array3[13] = array4[6];
					num9 = 258;
					goto IL_2ab6;
				case 297:
					array2[14] = 118;
					num9 = 81;
					goto IL_2ab6;
				case 376:
					num10 = 54 + 72;
					num = 234;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 236;
				case 51:
					array[12] = (byte)num10;
					num2 = 206;
					continue;
				case 286:
					array7[num20] = (byte)(num26 & 0xFF);
					num2 = 29;
					continue;
				case 101:
					array2[9] = (byte)num8;
					num9 = 219;
					goto IL_2ab6;
				case 342:
					num7 = 217 - 72;
					num2 = 21;
					continue;
				case 50:
					num7 = 180 - 60;
					num2 = 208;
					continue;
				case 242:
					num8 = 19 + 94;
					num2 = 178;
					continue;
				case 119:
					array3[7] = array4[3];
					num2 = 421;
					continue;
				case 273:
					array[6] = (byte)num10;
					num9 = 356;
					goto IL_2ab6;
				case 1:
					EFL4CmXrTWedg61KD0(memoryStream);
					num2 = 184;
					continue;
				case 239:
					array[5] = (byte)num10;
					num = 43;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 22;
				case 22:
					array[8] = (byte)num7;
					num = 217;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 69;
				case 305:
					LT0A2aP3nCD35GsFv3(IobWPYdLYGMEa4mxh7(binaryReader), 0L);
					num = 86;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 244;
				case 244:
					array[20] = 149;
					num2 = 351;
					continue;
				case 304:
					num7 = 8 + 71;
					num = 163;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 161;
				case 161:
					array2[8] = (byte)num8;
					num = 378;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 121;
				case 222:
					num10 = 87 + 94;
					num = 18;
					goto IL_2aba_2;
				case 64:
					array[22] = 158;
					num9 = 309;
					goto IL_2ab6;
				case 249:
					num3 = 204 - 68;
					num2 = 386;
					continue;
				case 282:
					if (XecWblCCOh.Length == 0)
					{
						num2 = 395;
						continue;
					}
					goto case 145;
				case 98:
					num10 = 162 - 54;
					num = 51;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 409;
				case 409:
					num3 = 101 + 12;
					num9 = 374;
					goto IL_2ab6;
				case 52:
					num21 = num5 ^ num14;
					num9 = 291;
					goto IL_2ab6;
				case 133:
					J0H1IuVwt0O2sH7cpC(binaryReader);
					num2 = 168;
					continue;
				case 261:
					num8 = 63 + 77;
					num = 250;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 343;
				case 283:
					num8 = 126 - 42;
					num = 155;
					goto IL_2aba_2;
				case 307:
					num7 = 101 + 86;
					num = 270;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 212;
				case 212:
					array[28] = 44;
					num = 194;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 334;
				case 334:
					array[10] = (byte)num10;
					num = 333;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 243;
				case 28:
					array[15] = 32;
					num2 = 271;
					continue;
				case 402:
					array2[13] = 131;
					num9 = 379;
					goto IL_2ab6;
				case 166:
					array2[4] = (byte)num8;
					num9 = 349;
					goto IL_2ab6;
				case 48:
					num10 = 19 + 18;
					num2 = 24;
					continue;
				case 423:
					array[10] = 122;
					num2 = 241;
					continue;
				case 360:
					array[7] = 85;
					isrqlucrMWPNq1y6Sd();
					if (rfJws6xIKZcYfx0UjT())
					{
						num9 = 213;
						goto IL_2ab6;
					}
					num = 47;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 174;
				case 194:
					array[29] = 49;
					num2 = 422;
					continue;
				case 253:
					num7 = 144 - 48;
					num = 369;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 203;
				case 203:
					array2[6] = 119;
					num9 = 409;
					goto IL_2ab6;
				case 408:
					array6 = XecWblCCOh;
					num = 35;
					goto IL_2aba_2;
				case 280:
					array[19] = (byte)num7;
					num = 244;
					goto IL_2aba_2;
				case 120:
					array2[1] = (byte)num3;
					num9 = 352;
					goto IL_2ab6;
				case 139:
					array[24] = (byte)num7;
					num9 = 338;
					goto IL_2ab6;
				case 355:
					num10 = 130 + 121;
					num9 = 167;
					goto IL_2ab6;
				case 187:
					num3 = 104 + 45;
					num = 201;
					goto IL_2aba_2;
				case 206:
					array[12] = 121;
					num2 = 375;
					continue;
				case 264:
					array[14] = (byte)num10;
					num9 = 366;
					goto IL_2ab6;
				case 293:
					array[1] = 134;
					num = 50;
					goto IL_2aba_2;
				case 271:
					num10 = 161 - 53;
					num9 = 153;
					goto IL_2ab6;
				case 79:
					num15 = (uint)num20;
					num = 367;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 19;
				case 19:
					array[27] = 66;
					num = 162;
					goto IL_2aba_2;
				case 333:
					num7 = 99 + 49;
					num9 = 365;
					goto IL_2ab6;
				case 125:
					num10 = 160 - 75;
					num2 = 87;
					continue;
				case 81:
					num8 = 115 + 61;
					num2 = 72;
					continue;
				case 256:
					num3 = 20 + 14;
					num = 13;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 358;
				case 358:
					array[11] = (byte)num10;
					num9 = 98;
					goto IL_2ab6;
				case 214:
					num10 = 127 - 124;
					num = 358;
					goto IL_2aba_2;
				case 327:
					num10 = 164 - 54;
					num = 263;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 303;
				case 303:
					num8 = 87 + 117;
					num9 = 410;
					goto IL_2ab6;
				case 111:
					array2[2] = (byte)num8;
					num9 = 242;
					goto IL_2ab6;
				case 241:
					num10 = 121 + 99;
					num = 334;
					goto IL_2aba_2;
				case 382:
					array2[8] = (byte)num8;
					num9 = 179;
					goto IL_2ab6;
				case 369:
					array[15] = (byte)num7;
					num = 228;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 397;
				case 397:
					num3 = 218 - 72;
					num9 = 120;
					goto IL_2ab6;
				case 38:
					num10 = 123 + 91;
					num9 = 273;
					goto IL_2ab6;
				case 84:
					array[5] = (byte)num10;
					num = 412;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 2;
				case 2:
					array[31] = 152;
					num2 = 202;
					continue;
				case 134:
					num10 = 93 + 19;
					num2 = 105;
					continue;
				case 75:
					num10 = 68 + 73;
					num2 = 191;
					continue;
				case 41:
					num7 = 2 + 8;
					num9 = 31;
					goto IL_2ab6;
				case 163:
					array[1] = (byte)num7;
					num = 296;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 338;
				case 338:
					num7 = 61 + 98;
					num9 = 354;
					goto IL_2ab6;
				case 356:
					num10 = 145 + 66;
					num9 = 267;
					goto IL_2ab6;
				case 393:
					num10 = 206 - 68;
					num = 68;
					goto IL_2aba_2;
				case 252:
					num7 = 250 - 83;
					num2 = 34;
					continue;
				case 69:
					num8 = 157 - 52;
					num = 96;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 269;
				case 224:
					num8 = 139 - 46;
					num = 102;
					goto IL_2aba_2;
				case 332:
					array2[2] = (byte)num3;
					num2 = 339;
					continue;
				case 63:
					num3 = 237 - 79;
					num = 385;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 292;
				case 292:
					array2[11] = 174;
					num = 235;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 29;
				case 29:
					array7[num20 + 1] = (byte)((num26 & 0xFF00) >> 8);
					num2 = 387;
					continue;
				case 263:
					array[21] = (byte)num10;
					num9 = 193;
					goto IL_2ab6;
				case 40:
					num8 = 169 - 56;
					num = 328;
					goto IL_2aba_2;
				case 65:
				case 213:
					goto end_IL_2abe;
				case 45:
					array3[5] = array4[2];
					num = 119;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 329;
				case 329:
					num14 |= array6[^(1 + num16)];
					num = 144;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 228;
				case 228:
					num10 = 7 + 95;
					num9 = 106;
					goto IL_2ab6;
				case 83:
					num7 = 34 + 89;
					num2 = 82;
					continue;
				case 23:
					array[25] = 79;
					num9 = 335;
					goto IL_2ab6;
				case 202:
					num7 = 249 - 83;
					num2 = 398;
					continue;
				case 400:
					array2[12] = 72;
					num2 = 74;
					continue;
				case 412:
					num7 = 178 - 59;
					num9 = 315;
					goto IL_2ab6;
				case 3:
					array[27] = (byte)num7;
					num9 = 112;
					goto IL_2ab6;
				case 66:
					num8 = 107 + 121;
					num = 238;
					goto IL_2aba_2;
				case 289:
					array[14] = 72;
					num2 = 275;
					continue;
				case 220:
					num8 = 251 - 83;
					num = 413;
					goto IL_2aba_2;
				case 313:
					XecWblCCOh = (byte[])adZqfFjnOEbGXOIfCP(memoryStream);
					num9 = 1;
					goto IL_2ab6;
				case 300:
					array2[15] = (byte)num8;
					num2 = 172;
					continue;
				case 26:
					num7 = 233 - 77;
					num = 139;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 353;
				case 353:
					array[9] = 146;
					num = 423;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 410;
				case 410:
					array2[8] = (byte)num8;
					num9 = 277;
					goto IL_2ab6;
				case 328:
					array2[9] = (byte)num8;
					num = 248;
					goto IL_2aba_2;
				case 319:
					num7 = 246 - 82;
					num = 185;
					goto IL_2aba_2;
				case 366:
					num10 = 32 + 78;
					num9 = 49;
					goto IL_2ab6;
				case 233:
					num11 <<= 8;
					num = 88;
					goto IL_2aba_2;
				case 359:
					array2[1] = 138;
					num9 = 397;
					goto IL_2ab6;
				case 195:
					num5 = 0u;
					num2 = 37;
					continue;
				case 295:
					array[28] = (byte)num7;
					num = 384;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 90;
				case 90:
					num6 = (uint)((array5[num15 + 3] << 24) | (array5[num15 + 2] << 16) | (array5[num15 + 1] << 8) | array5[num15]);
					num9 = 189;
					goto IL_2ab6;
				case 229:
					if (array4 != null)
					{
						num2 = 406;
						continue;
					}
					goto case 257;
				case 281:
					num7 = 115 + 61;
					num2 = 150;
					continue;
				case 368:
					array[4] = 55;
					num9 = 342;
					goto IL_2ab6;
				case 276:
					num12++;
					num = 27;
					goto IL_2aba_2;
				case 30:
					array[7] = (byte)num10;
					num = 243;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 124;
				case 124:
					array[8] = 165;
					num9 = 376;
					goto IL_2ab6;
				case 381:
					array4 = (byte[])y9YupLFSSM16HNPiqj(WJWpAlLuwWU0ZwHfxH(HFTWXQDf6q));
					num = 229;
					goto IL_2aba_2;
				case 234:
					array[8] = (byte)num10;
					num9 = 140;
					goto IL_2ab6;
				case 291:
					num12 = 0;
					num = 10;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 399;
				case 399:
					XecWblCCOh = array7;
					num2 = 145;
					continue;
				case 78:
				case 137:
					num17++;
					num = 204;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 111;
				case 425:
					array[3] = 78;
					num9 = 368;
					goto IL_2ab6;
				case 197:
					array2[6] = 0;
					num = 69;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 88;
				case 88:
					num22 += 8;
					num2 = 103;
					continue;
				case 165:
					array2[11] = 78;
					num = 254;
					goto IL_2aba_2;
				case 406:
					if (array4.Length > 0)
					{
						num2 = 59;
						continue;
					}
					goto case 257;
				case 335:
					array[25] = 168;
					num = 125;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 254;
				case 254:
					array2[12] = 110;
					num = 400;
					goto IL_2aba_2;
				case 344:
					array[24] = (byte)num7;
					num9 = 92;
					goto IL_2ab6;
				case 4:
					array2[11] = (byte)num3;
					num = 165;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 70;
				case 77:
					cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
					num9 = 265;
					goto IL_2ab6;
				case 225:
					num10 = 89 + 14;
					num2 = 262;
					continue;
				case 106:
					array[15] = (byte)num10;
					num = 392;
					goto IL_2aba_2;
				case 267:
					array[6] = (byte)num10;
					num2 = 377;
					continue;
				case 36:
				case 204:
					if (num17 < num18)
					{
						num23 = num17 % num24;
						num = 370;
						if (true)
						{
							goto IL_2aba_2;
						}
						goto case 268;
					}
					num2 = 399;
					continue;
				case 243:
					num10 = 82 - 80;
					num = 192;
					goto IL_2aba_2;
				case 279:
					array[18] = 42;
					num = 245;
					goto IL_2aba_2;
				case 208:
					array[1] = (byte)num7;
					num = 304;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 94;
				case 94:
					num17 = 0;
					num = 36;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 44;
				case 386:
					array2[3] = (byte)num3;
					num9 = 57;
					goto IL_2ab6;
				case 364:
					num7 = 218 - 106;
					num2 = 232;
					continue;
				case 154:
					array[8] = 155;
					num = 371;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 331;
				case 331:
					array[6] = (byte)num10;
					num9 = 38;
					goto IL_2ab6;
				case 177:
					num7 = 131 - 43;
					num = 330;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 388;
				case 388:
					array2[5] = 144;
					num = 63;
					goto IL_2aba_2;
				case 422:
					array[29] = 153;
					num2 = 108;
					continue;
				case 123:
					num8 = 75 - 62;
					num9 = 301;
					goto IL_2ab6;
				case 395:
					binaryReader = new BinaryReader((Stream)VpUfqyHKOJAtiEyoo2(HFTWXQDf6q, "JPmo6VyAjmZyN4sBpS.hqZEYidEe7vF7q54QG"));
					num9 = 305;
					goto IL_2ab6;
				case 211:
					array[2] = (byte)num10;
					num2 = 127;
					continue;
				case 306:
					array[11] = (byte)num10;
					num = 319;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 218;
				case 218:
					array2[10] = (byte)num3;
					num = 311;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 320;
				case 320:
					array2[0] = 98;
					num2 = 405;
					continue;
				case 420:
					array2[0] = (byte)num3;
					num = 44;
					goto IL_2aba_2;
				case 21:
					array[4] = (byte)num7;
					num = 39;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 278;
				case 278:
					array2[2] = 160;
					num2 = 121;
					continue;
				case 5:
				case 318:
					if (num16 >= num13)
					{
						num = 298;
						if (true)
						{
							goto IL_2aba_2;
						}
						goto case 157;
					}
					if (num16 <= 0)
					{
						goto case 329;
					}
					num9 = 391;
					goto IL_2ab6;
				case 157:
					DBdf8p9lY6byoudL2h(array3);
					num = 381;
					goto IL_2aba_2;
				case 417:
					array[16] = 156;
					num9 = 237;
					goto IL_2ab6;
				case 362:
					array[20] = 58;
					num2 = 327;
					continue;
				case 191:
					array[3] = (byte)num10;
					num = 393;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 115;
				case 115:
					num25++;
					num9 = 363;
					goto IL_2ab6;
				case 375:
					array[12] = 179;
					num = 25;
					goto IL_2aba_2;
				case 176:
					VpSuIhRPjIJeppKuIP(symmetricAlgorithm, CipherMode.CBC);
					num2 = 198;
					continue;
				case 210:
					array[0] = 196;
					num = 285;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 207;
				case 207:
					array[30] = (byte)num10;
					num = 136;
					goto IL_2aba_2;
				case 128:
					num8 = 117 + 66;
					num9 = 382;
					goto IL_2ab6;
				case 255:
					array[4] = 194;
					num2 = 132;
					continue;
				case 126:
					array2[1] = 115;
					num2 = 359;
					continue;
				case 325:
					num3 = 49 + 42;
					num = 308;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 6;
				case 6:
					num7 = 140 - 46;
					num9 = 160;
					goto IL_2ab6;
				case 277:
					num3 = 199 - 66;
					num9 = 11;
					goto IL_2ab6;
				case 257:
					num25 = 0;
					num = 104;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 158;
				case 138:
					num10 = 80 - 36;
					num2 = 114;
					continue;
				case 127:
					array[2] = 52;
					num = 223;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 82;
				case 82:
					array[18] = (byte)num7;
					num = 279;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 201;
				case 201:
					array2[3] = (byte)num3;
					num2 = 249;
					continue;
				case 102:
					array2[6] = (byte)num8;
					num9 = 156;
					goto IL_2ab6;
				case 8:
					array[4] = (byte)num7;
					num = 225;
					goto IL_2aba_2;
				case 424:
					array2[2] = 217;
					num = 324;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 32;
				case 294:
					array[14] = (byte)num7;
					num9 = 316;
					goto IL_2ab6;
				case 311:
					num8 = 73 + 116;
					num = 231;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 260;
				case 260:
					array2[4] = 138;
					num = 215;
					goto IL_2aba_2;
				case 236:
					array[17] = (byte)num10;
					num2 = 259;
					continue;
				case 349:
					array2[5] = 141;
					num = 220;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 87;
				case 87:
					array[25] = (byte)num10;
					num9 = 6;
					goto IL_2ab6;
				case 421:
					array3[9] = array4[4];
					num = 216;
					goto IL_2aba_2;
				case 405:
					num8 = 32 + 30;
					num = 12;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 49;
				case 49:
					array[14] = (byte)num10;
					num9 = 289;
					goto IL_2ab6;
				case 76:
					num14 = 0u;
					num9 = 373;
					goto IL_2ab6;
				case 345:
					array2[9] = 52;
					num = 40;
					goto IL_2aba_2;
				case 112:
					array[28] = 130;
					num2 = 54;
					continue;
				case 39:
					num7 = 191 - 63;
					num2 = 8;
					continue;
				case 343:
					num22 = 0;
					num2 = 16;
					continue;
				case 140:
					array[9] = 108;
					num2 = 240;
					continue;
				case 352:
					array2[1] = 207;
					num2 = 272;
					continue;
				case 238:
					array2[6] = (byte)num8;
					num = 203;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 172;
				case 172:
					array2[15] = 40;
					num2 = 416;
					continue;
				case 415:
					array2[13] = 116;
					num = 89;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 135;
				case 135:
					array[13] = (byte)num7;
					num9 = 299;
					goto IL_2ab6;
				case 149:
					array[23] = 216;
					num = 138;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 314;
				case 59:
					array3[1] = array4[0];
					num2 = 143;
					continue;
				case 20:
					array2[4] = (byte)num8;
					num2 = 260;
					continue;
				case 301:
					array2[15] = (byte)num8;
					num2 = 347;
					continue;
				case 317:
					array[8] = (byte)num7;
					num9 = 99;
					goto IL_2ab6;
				case 284:
					PfZsDxmSctkPB6IIWl(cryptoStream);
					num = 313;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 132;
				case 413:
					array2[5] = (byte)num8;
					num2 = 388;
					continue;
				case 15:
					array2[7] = (byte)num8;
					num9 = 67;
					goto IL_2ab6;
				case 199:
					num24 = array5.Length / 4;
					num2 = 113;
					continue;
				case 32:
					array7 = new byte[array6.Length];
					num2 = 199;
					continue;
				case 246:
					num16 = 0;
					num2 = 5;
					continue;
				case 25:
					num7 = 250 - 83;
					num2 = 135;
					continue;
				case 184:
					EFL4CmXrTWedg61KD0(cryptoStream);
					num = 408;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 251;
				case 251:
					num10 = 177 - 59;
					num2 = 169;
					continue;
				case 168:
					array = new byte[32];
					num2 = 107;
					continue;
				case 9:
					num3 = 78 + 87;
					num = 390;
					goto IL_2aba_2;
				case 114:
					array[23] = (byte)num10;
					num9 = 14;
					goto IL_2ab6;
				case 152:
					num15 = 0u;
					num = 94;
					goto IL_2aba_2;
				case 173:
					num10 = 232 - 77;
					num = 211;
					goto IL_2aba_2;
				case 262:
					array[4] = (byte)num10;
					num9 = 252;
					goto IL_2ab6;
				case 72:
					array2[14] = (byte)num8;
					num = 147;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 223;
				case 35:
					num13 = array6.Length % 4;
					num2 = 288;
					continue;
				case 288:
					num18 = array6.Length / 4;
					num2 = 32;
					continue;
				case 58:
					num10 = 176 - 58;
					num2 = 30;
					continue;
				case 146:
					array[5] = (byte)num10;
					num9 = 307;
					goto IL_2ab6;
				case 54:
					num7 = 85 + 4;
					num = 295;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 247;
				case 188:
					array2[13] = (byte)num3;
					num9 = 402;
					goto IL_2ab6;
				case 266:
					array[15] = 110;
					num9 = 28;
					goto IL_2ab6;
				case 396:
					num8 = 84 + 121;
					num = 15;
					goto IL_2aba_2;
				case 131:
					array2[0] = 144;
					num2 = 256;
					continue;
				case 175:
					num10 = 110 + 60;
					num = 230;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 350;
				case 95:
					array2[3] = (byte)num8;
					num2 = 190;
					continue;
				case 182:
					array2[7] = 134;
					num2 = 325;
					continue;
				case 347:
					array3 = array2;
					num2 = 157;
					continue;
				case 330:
					array[30] = (byte)num7;
					num9 = 274;
					goto IL_2ab6;
				case 230:
					array[1] = (byte)num10;
					num2 = 293;
					continue;
				case 383:
					num18++;
					num = 152;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 83;
				case 192:
					array[7] = (byte)num10;
					num9 = 154;
					goto IL_2ab6;
				case 321:
					array[20] = 85;
					num2 = 362;
					continue;
				case 299:
					array[13] = 120;
					num9 = 389;
					goto IL_2ab6;
				case 151:
					num15 = (uint)(num23 * 4);
					num2 = 90;
					continue;
				case 60:
					array[22] = 176;
					num = 171;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 103;
				case 103:
					array7[num20 + num12] = (byte)((num21 & num11) >> num22);
					num = 276;
					goto IL_2aba_2;
				case 93:
					array2[7] = (byte)num3;
					num9 = 182;
					goto IL_2ab6;
				case 185:
					array[11] = (byte)num7;
					num2 = 214;
					continue;
				case 85:
					if (num13 <= 0)
					{
						goto case 152;
					}
					num9 = 383;
					goto IL_2ab6;
				case 179:
					array2[8] = 128;
					num = 303;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 290;
				case 290:
					array2[5] = 161;
					num = 224;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 117;
				case 74:
					num8 = 76 + 25;
					num = 7;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 150;
				case 150:
					array[17] = (byte)num7;
					num2 = 403;
					continue;
				case 53:
					num7 = 124 + 16;
					num9 = 419;
					goto IL_2ab6;
				case 270:
					array[6] = (byte)num7;
					num = 80;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 164;
				case 107:
					array[0] = 140;
					num2 = 302;
					continue;
				case 372:
					array2[13] = 101;
					num = 109;
					goto IL_2aba_2;
				case 377:
					array[7] = 168;
					num2 = 360;
					continue;
				case 407:
					array[2] = 190;
					num = 173;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 12;
				case 12:
					array2[0] = (byte)num8;
					num9 = 131;
					goto IL_2ab6;
				case 371:
					num7 = 81 + 1;
					num = 22;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 310;
				case 310:
					num3 = 86 + 11;
					num2 = 4;
					continue;
				case 411:
					num7 = 37 + 118;
					num = 205;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 219;
				case 219:
					array2[9] = 33;
					num = 158;
					goto IL_2aba_2;
				case 97:
					array[3] = 149;
					num9 = 425;
					goto IL_2ab6;
				case 42:
					num5 = num19;
					num = 209;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 66;
				case 99:
					num7 = 113 + 64;
					num9 = 418;
					goto IL_2ab6;
				case 315:
					array[5] = (byte)num7;
					num = 61;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 169;
				case 169:
					array[27] = (byte)num10;
					num9 = 19;
					goto IL_2ab6;
				case 380:
					array[26] = 195;
					num = 251;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 16;
				case 16:
					if (num17 == num18 - 1)
					{
						num2 = 91;
						continue;
					}
					goto IL_35ed;
				case 196:
					num10 = 202 - 67;
					num2 = 84;
					continue;
				case 215:
					num8 = 134 + 60;
					num = 166;
					goto IL_2aba_2;
				case 57:
					num8 = 94 - 70;
					num9 = 95;
					goto IL_2ab6;
				case 33:
					array2[14] = 157;
					num = 297;
					goto IL_2aba_2;
				case 144:
					num16++;
					num = 318;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 150;
				case 390:
					array2[14] = (byte)num3;
					num2 = 401;
					continue;
				case 367:
					num14 = (uint)((array6[num15 + 3] << 24) | (array6[num15 + 2] << 16) | (array6[num15 + 1] << 8) | array6[num15]);
					num = 181;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 235;
				case 235:
					array2[11] = 138;
					num = 261;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 180;
				case 180:
					array[3] = (byte)num7;
					num = 75;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 392;
				case 392:
					array[15] = 61;
					num2 = 266;
					continue;
				case 167:
					array[31] = (byte)num10;
					goto case 0;
				default:
					num9 = 0;
					goto IL_2ab6;
				case 357:
					array[24] = 79;
					num = 23;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 296;
				case 296:
					array[1] = 215;
					num = 407;
					goto IL_2aba_2;
				case 324:
					num3 = 196 - 65;
					num9 = 332;
					goto IL_2ab6;
				case 47:
				case 322:
					num3 = 22 + 68;
					num9 = 188;
					goto IL_2ab6;
				case 109:
					array2[13] = 177;
					goto case 47;
				case 174:
					array2[12] = 97;
					num2 = 372;
					continue;
				case 155:
					array2[12] = (byte)num8;
					num9 = 174;
					goto IL_2ab6;
				case 11:
					array2[9] = (byte)num3;
					num = 122;
					goto IL_2aba_2;
				case 404:
					array2[1] = (byte)num8;
					num = 126;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 67;
				case 67:
					num8 = 93 + 81;
					num = 161;
					goto IL_2aba_2;
				case 216:
					array3[11] = array4[5];
					num9 = 159;
					goto IL_2ab6;
				case 70:
					num10 = 190 - 86;
					num = 146;
					goto IL_2aba_2;
				case 326:
					num7 = 150 - 27;
					num2 = 280;
					continue;
				case 170:
					num7 = 32 + 49;
					num2 = 337;
					continue;
				case 118:
					num10 = 44 + 96;
					num9 = 207;
					goto IL_2ab6;
				case 385:
					array2[5] = (byte)num3;
					num2 = 290;
					continue;
				case 116:
					num8 = 187 - 62;
					num9 = 404;
					goto IL_2ab6;
				case 205:
					array[24] = (byte)num7;
					num2 = 26;
					continue;
				case 156:
					num8 = 77 + 101;
					num = 312;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 272;
				case 272:
					array2[2] = 59;
					num2 = 278;
					continue;
				case 419:
					array[1] = (byte)num7;
					num9 = 175;
					goto IL_2ab6;
				case 285:
					array[0] = 34;
					num2 = 142;
					continue;
				case 10:
				case 27:
					if (num12 < num13)
					{
						if (num12 > 0)
						{
							num = 233;
							if (true)
							{
								goto IL_2aba_2;
							}
							goto case 211;
						}
						goto case 103;
					}
					num = 137;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 394;
				case 394:
					num8 = 16 + 7;
					num9 = 341;
					goto IL_2ab6;
				case 373:
					num5 += num6;
					num9 = 246;
					goto IL_2ab6;
				case 130:
					num6 = 0u;
					num = 62;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 354;
				case 354:
					array[24] = (byte)num7;
					num = 357;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 353;
				case 189:
					num11 = 255u;
					num = 343;
					goto IL_2aba_2;
				case 132:
					num10 = 226 - 75;
					num2 = 239;
					continue;
				case 316:
					array[15] = 93;
					num = 253;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 160;
				case 160:
					array[26] = (byte)num7;
					num2 = 361;
					continue;
				case 378:
					array2[8] = 154;
					num2 = 128;
					continue;
				case 158:
					num8 = 121 + 49;
					num = 164;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 416;
				case 416:
					array2[15] = 141;
					num2 = 123;
					continue;
				case 7:
					array2[12] = (byte)num8;
					num = 283;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 374;
				case 374:
					array2[6] = (byte)num3;
					num2 = 197;
					continue;
				case 250:
					array2[11] = (byte)num8;
					num9 = 310;
					goto IL_2ab6;
				case 143:
					array3[3] = array4[1];
					num = 45;
					goto IL_2aba_2;
				case 122:
					num3 = 129 - 43;
					num2 = 221;
					continue;
				case 232:
					array[29] = (byte)num7;
					num = 348;
					goto IL_2aba_2;
				case 17:
					num10 = 227 - 75;
					num2 = 56;
					continue;
				case 217:
					num7 = 112 + 117;
					num = 317;
					if (0 == 0)
					{
						goto IL_2aba_2;
					}
					goto case 350;
				case 350:
					num3 = 127 - 42;
					num = 93;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 111;
				case 258:
					array3[15] = array4[7];
					num = 257;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 13;
				case 13:
					array2[0] = (byte)num3;
					num = 141;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 148;
				case 148:
					array[21] = (byte)num10;
					num9 = 268;
					goto IL_2ab6;
				case 43:
					array[5] = 214;
					num9 = 196;
					goto IL_2ab6;
				case 61:
					array[5] = 217;
					num = 70;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 291;
				case 178:
					array2[3] = (byte)num8;
					num = 187;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 14;
				case 14:
					num7 = 61 + 48;
					num2 = 344;
					continue;
				case 31:
					array[20] = (byte)num7;
					num2 = 321;
					continue;
				case 209:
					goto IL_3754;
				case 384:
					array[28] = 106;
					num = 212;
					if (!isrqlucrMWPNq1y6Sd())
					{
						goto IL_2aba_2;
					}
					goto case 200;
				case 200:
					if (P_0 != -1)
					{
						goto case 35;
					}
					num = 183;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 426;
				case 426:
					try
					{
						return (string)U6M3Eu6YyfZPnxWevU(mfPYoqKBoukLqM1OsW(), XecWblCCOh, P_0 + 4, num4);
					}
					catch
					{
					}
					return "";
				case 183:
					symmetricAlgorithm = (SymmetricAlgorithm)RcSCELkIKOWJFFb96K();
					num = 176;
					if (true)
					{
						goto IL_2aba_2;
					}
					goto case 281;
				case 247:
					{
						memoryStream = new MemoryStream();
						num2 = 77;
						continue;
					}
					IL_35ed:
					num5 += num6;
					num = 79;
					if (rfJws6xIKZcYfx0UjT())
					{
						goto IL_2aba_2;
					}
					goto case 17;
				}
				array[16] = (byte)num10;
				num9 = 417;
				goto IL_2ab6;
				IL_3754:
				if (num17 == num18 - 1)
				{
					num2 = 323;
					continue;
				}
				goto IL_0a55;
				IL_003e:
				array2[7] = (byte)num8;
				num9 = 340;
				goto IL_2ab6;
				IL_0b90:
				if (num13 <= 0)
				{
					goto IL_0a55;
				}
				num9 = 52;
				goto IL_2ab6;
				IL_0056:
				array[21] = 106;
				num9 = 73;
				goto IL_2ab6;
				IL_0a55:
				num26 = num5 ^ num14;
				num9 = 286;
				goto IL_2ab6;
				IL_0075:
				array[0] = 118;
				num = 210;
				goto IL_2aba_2;
				continue;
				end_IL_2abe:
				break;
			}
			break;
		}
		goto IL_1520;
		IL_2ab6:
		num = num9;
		goto IL_2aba;
		IL_1520:
		array[7] = 134;
		num9 = 58;
		goto IL_2ab6;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
	internal static string A5TugUXyq(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int dqAb1qjt9Q()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void g0jbYVcFAk()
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
	private static Delegate Iq2btRtXqN(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Brl5TS23a(object P_0)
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
	[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
	private static byte[] IfgbxZfi1o(string P_0)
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
	[e6n0ejBIUP7FlAAGH4(typeof(e6n0ejBIUP7FlAAGH4.zcty0k3N9IXxl9ukmD<object>[]))]
	private static byte[] Pklbi6QiOZ(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = hHpd90tFy();
		symmetricAlgorithm.Key = new byte[32]
		{
			78, 38, 216, 90, 117, 40, 245, 219, 119, 184,
			233, 238, 76, 244, 73, 223, 69, 37, 74, 204,
			246, 190, 117, 223, 59, 66, 157, 8, 85, 204,
			234, 178
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			200, 212, 133, 12, 59, 110, 180, 203, 146, 152,
			161, 51, 77, 200, 64, 193
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] J2Mb9uhWW3()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] kx3b4na9gs()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] omdbmQMfE5()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] jVSbZPRqjd()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] wJfbV5gnSQ()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] w3AbLATUaO()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] UWmehmKtk()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] ijqb0ABkx()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] x2nasDp9d()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] IdsjjcYpS()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public kgbOBx7BanbFa22Hp9()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object VpUfqyHKOJAtiEyoo2(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object IobWPYdLYGMEa4mxh7(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void LT0A2aP3nCD35GsFv3(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long dBRAeJJt2YnE2iFwxD(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object WUqQ42qOooXL7MD1av(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void J0H1IuVwt0O2sH7cpC(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void DBdf8p9lY6byoudL2h(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object WJWpAlLuwWU0ZwHfxH(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object y9YupLFSSM16HNPiqj(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object RcSCELkIKOWJFFb96K()
	{
		return hHpd90tFy();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void VpSuIhRPjIJeppKuIP(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object tZpXVrYyqj5qCZE15K(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void rOtIpxZErAmMEIcm0c(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void PfZsDxmSctkPB6IIWl(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object adZqfFjnOEbGXOIfCP(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void EFL4CmXrTWedg61KD0(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int E865FrOhJrkwqrKaik(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object mfPYoqKBoukLqM1OsW()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object U6M3Eu6YyfZPnxWevU(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool rfJws6xIKZcYfx0UjT()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool isrqlucrMWPNq1y6Sd()
	{
		return false;
	}
}
