using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using hNVhfoNY7cpAMwaF6Si;

namespace DeCkYJN6ITre9bbJ8mL;

internal class ASV3aLNXXRSw82cauY0
{
	internal class R8LRCZNLvB0VbSKiZni : Attribute
	{
		internal class OuLdHVNxZojURfD75hc<IKOAw8N0Ilm8DfDcdPo>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public OuLdHVNxZojURfD75hc()
			{
				Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[R8LRCZNLvB0VbSKiZni(typeof(OuLdHVNxZojURfD75hc<object>[]))]
		public R8LRCZNLvB0VbSKiZni(object P_0)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	internal class QKDFgwNrkwQm1rpisWd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (tZrEx2gcHY(Convert.ToBase64String(F2AEUAMnjd.GetName().GetPublicKeyToken()), " ") != "  ")
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
		internal static string tZrEx2gcHY(string P_0, string P_1)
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
			byte[] iV = Tuf1mTn3GJ(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = O0T1aEiYRH();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public QKDFgwNrkwQm1rpisWd()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint R5hk1xNo6qsjyckZrSP(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr V0tIkMNDB0V4jpgeeoC();

	internal struct InhVIGN4Etbsgueax4Y
	{
		internal bool CSdE0ZrqFi;

		internal byte[] RtRErV67nt;
	}

	[Flags]
	private enum OYOjA0NhiisVStPXd5a
	{

	}

	private static Assembly F2AEUAMnjd;

	private static bool KbLEij8gg5;

	private static object IE9Ej2UQAC;

	private static int[] LGPEBmuAW6;

	private static bool XqpEyvDBtD;

	private static int uHOEOPRaB7;

	private static IntPtr i9MEXkygHp;

	private static byte[] zmXENHHCb7;

	private static uint[] WH3EAqIGqf;

	private static byte[] ycfEtcYIIx;

	private static int GGZEwqYFjy;

	private static bool OsZEPHKsZI;

	private static int XMdEJjBnfW;

	private static long adrEkvaVU2;

	private static SortedList SvYE3Y6CLN;

	private static byte[] q9CER6FGy5;

	internal static R5hk1xNo6qsjyckZrSP HTEEl5R2le;

	private static bool WoEE2gGXhS;

	private static IntPtr bJVEbmnxKN;

	private static IntPtr qjuEHUwh9s;

	private static bool paWE8xS7ne;

	private static bool iUsETFEV3j;

	private static long b05E5qxnoX;

	internal static Hashtable jhMELfPC4B;

	[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
	private static bool RbxE6HJ5Ur;

	private static int WfgE9YlHxN;

	private static byte[] JJUEeTiSSS;

	internal static R5hk1xNo6qsjyckZrSP RmwEqUXTyj;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ASV3aLNXXRSw82cauY0()
	{
		iUsETFEV3j = false;
		F2AEUAMnjd = typeof(ASV3aLNXXRSw82cauY0).Assembly;
		WH3EAqIGqf = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		paWE8xS7ne = false;
		KbLEij8gg5 = false;
		ycfEtcYIIx = new byte[0];
		zmXENHHCb7 = new byte[0];
		q9CER6FGy5 = new byte[0];
		JJUEeTiSSS = new byte[0];
		bJVEbmnxKN = IntPtr.Zero;
		qjuEHUwh9s = IntPtr.Zero;
		IE9Ej2UQAC = new string[0];
		LGPEBmuAW6 = new int[0];
		GGZEwqYFjy = 1;
		XqpEyvDBtD = false;
		SvYE3Y6CLN = new SortedList();
		uHOEOPRaB7 = 0;
		adrEkvaVU2 = 0L;
		RmwEqUXTyj = null;
		HTEEl5R2le = null;
		b05E5qxnoX = 0L;
		XMdEJjBnfW = 0;
		WoEE2gGXhS = false;
		OsZEPHKsZI = false;
		WfgE9YlHxN = 0;
		i9MEXkygHp = IntPtr.Zero;
		RbxE6HJ5Ur = false;
		jhMELfPC4B = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dpGES13iOdobV()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] UMK1Dxi3LR(byte[] P_0)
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
			QCX141Hgh0(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			QCX141Hgh0(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			QCX141Hgh0(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			QCX141Hgh0(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			QCX141Hgh0(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			QCX141Hgh0(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			QCX141Hgh0(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			QCX141Hgh0(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			QCX141Hgh0(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			QCX141Hgh0(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			QCX141Hgh0(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			QCX141Hgh0(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			QCX141Hgh0(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			QCX141Hgh0(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			QCX141Hgh0(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			QCX141Hgh0(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			DXe1hKBONl(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			DXe1hKBONl(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			DXe1hKBONl(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			DXe1hKBONl(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			DXe1hKBONl(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			DXe1hKBONl(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			DXe1hKBONl(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			DXe1hKBONl(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			DXe1hKBONl(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			DXe1hKBONl(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			DXe1hKBONl(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			DXe1hKBONl(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			DXe1hKBONl(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			DXe1hKBONl(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			DXe1hKBONl(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			DXe1hKBONl(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			YhG1WeR4c9(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			YhG1WeR4c9(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			YhG1WeR4c9(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			YhG1WeR4c9(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			YhG1WeR4c9(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			YhG1WeR4c9(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			YhG1WeR4c9(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			YhG1WeR4c9(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			YhG1WeR4c9(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			YhG1WeR4c9(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			YhG1WeR4c9(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			YhG1WeR4c9(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			YhG1WeR4c9(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			YhG1WeR4c9(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			YhG1WeR4c9(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			YhG1WeR4c9(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			HOy1YEq2W3(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			HOy1YEq2W3(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			HOy1YEq2W3(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			HOy1YEq2W3(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			HOy1YEq2W3(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			HOy1YEq2W3(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			HOy1YEq2W3(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			HOy1YEq2W3(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			HOy1YEq2W3(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			HOy1YEq2W3(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			HOy1YEq2W3(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			HOy1YEq2W3(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			HOy1YEq2W3(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			HOy1YEq2W3(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			HOy1YEq2W3(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			HOy1YEq2W3(ref num8, num9, num10, num7, 9u, 21, 64u, array);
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
	private static void QCX141Hgh0(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + jwd1g2DBdP(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + WH3EAqIGqf[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void DXe1hKBONl(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + jwd1g2DBdP(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + WH3EAqIGqf[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void YhG1WeR4c9(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + jwd1g2DBdP(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + WH3EAqIGqf[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void HOy1YEq2W3(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + jwd1g2DBdP(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + WH3EAqIGqf[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint jwd1g2DBdP(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool UQT1fQfLGf()
	{
		if (!paWE8xS7ne)
		{
			dWi1pJTZZN();
			paWE8xS7ne = true;
		}
		return KbLEij8gg5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm O0T1aEiYRH()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (UQT1fQfLGf())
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
	internal static void dWi1pJTZZN()
	{
		try
		{
			KbLEij8gg5 = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] Tuf1mTn3GJ(byte[] P_0)
	{
		if (!UQT1fQfLGf())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return UMK1Dxi3LR(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint mCl1GBjETl(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
	internal static string anZ1vwQ14U(int P_0)
	{
		int num = 0;
		int num6 = default(int);
		uint num16 = default(uint);
		byte[] array = default(byte[]);
		int num5 = default(int);
		uint num24 = default(uint);
		byte[] array5 = default(byte[]);
		byte[] array2 = default(byte[]);
		int num7 = default(int);
		MemoryStream memoryStream = default(MemoryStream);
		uint num11 = default(uint);
		byte[] array6 = default(byte[]);
		int num22 = default(int);
		BinaryReader binaryReader = default(BinaryReader);
		ICryptoTransform transform = default(ICryptoTransform);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		byte[] array3 = default(byte[]);
		uint num15 = default(uint);
		int num21 = default(int);
		CryptoStream cryptoStream = default(CryptoStream);
		byte[] array4 = default(byte[]);
		int num13 = default(int);
		int num14 = default(int);
		int num4 = default(int);
		byte[] array7 = default(byte[]);
		int num19 = default(int);
		uint num20 = default(uint);
		uint num10 = default(uint);
		uint num23 = default(uint);
		int num18 = default(int);
		int num8 = default(int);
		uint num38 = default(uint);
		int num17 = default(int);
		int num9 = default(int);
		int num12 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 286:
						num6 = 164 - 59;
						num2 = 322;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 5;
					case 198:
						break;
					case 374:
						goto IL_0051;
					case 358:
						num16 = 0u;
						num = 316;
						goto end_IL_1605;
					case 200:
						array[27] = (byte)num5;
						num = 6;
						goto end_IL_1605;
					case 289:
					{
						uint num25 = num24;
						uint num26 = num24;
						uint num27 = 637027325u;
						uint num28 = 1205625648u;
						uint num29 = 2072356599u;
						uint num30 = 645010802u;
						uint num31 = 1597626600u;
						uint num32 = ((num27 << 8) | (num27 >> 24)) ^ num29;
						uint num33 = num32 & 0xF0F0F0F;
						num32 &= 0xF0F0F0F0u;
						num27 = (num32 >> 4) | (num33 << 4);
						if ((double)num30 == 0.0)
						{
							num30--;
						}
						uint num34 = (uint)((double)num28 / (double)num30 + (double)num30);
						num30 = (uint)((double)((uint)((double)num28 / 1883232818.0) ^ num34) + (double)num28);
						if ((double)num28 == 0.0)
						{
							num28--;
						}
						uint num35 = (uint)((double)num27 / (double)num28 + (double)num28);
						num28 = (uint)((uint)((int)(-21616 - num27) * (int)num35) + -21616);
						if ((double)num29 == 0.0)
						{
							num29--;
						}
						uint num36 = (uint)(1610515793.0 / (double)num29 + (double)num29);
						num29 = (1605182283 - num27) * num36 + 1605182283;
						ulong num37 = 1088278075uL;
						num37 |= 1;
						num31 = (uint)(num31 * num31 % num37);
						num26 ^= num26 << 7;
						num26 += num28;
						num26 ^= num26 >> 9;
						num26 += num29;
						num26 ^= num26 << 5;
						num26 += num31;
						num26 = (((num27 << 9) + num30) ^ num28) + num26;
						num24 = num25 + (uint)(double)num26;
						num2 = 201;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 157;
					}
					case 157:
					case 241:
						array[22] = 141;
						num3 = 312;
						continue;
					case 167:
					case 233:
						goto IL_02d5;
					case 30:
						array[18] = 75;
						num2 = 104;
						goto end_IL_1609;
					case 350:
						array[16] = 166;
						num2 = 64;
						goto end_IL_1609;
					case 49:
						array5 = (byte[])fMhFXrpR9r2tQw2gow(o1jsiaeivwwQFHRIEB(F2AEUAMnjd));
						num2 = 74;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 126;
					case 126:
						array2[14] = 101;
						num2 = 39;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 84;
					case 84:
						num7 = 87 + 10;
						num = 105;
						goto end_IL_1605;
					case 312:
						num5 = 189 - 63;
						num = 174;
						goto end_IL_1605;
					case 70:
						array2[5] = 92;
						num2 = 125;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 185;
					case 185:
						array[11] = 227;
						num3 = 419;
						continue;
					case 273:
						array[7] = (byte)num7;
						num2 = 321;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 266;
					case 266:
						array[3] = (byte)num5;
						num2 = 418;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 136;
					case 136:
						array[22] = (byte)num7;
						num3 = 376;
						continue;
					case 411:
						array2[5] = (byte)num6;
						num3 = 210;
						continue;
					case 304:
						array[19] = (byte)num7;
						num2 = 65;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 223;
					case 223:
						array[14] = (byte)num7;
						num3 = 275;
						continue;
					case 133:
						q9CER6FGy5 = (byte[])pdYfjCOTRcNuhWNqZR(memoryStream);
						num3 = 12;
						continue;
					case 244:
						array[7] = (byte)num5;
						num3 = 308;
						continue;
					case 346:
						array[2] = (byte)num7;
						num3 = 297;
						continue;
					case 278:
						array2[7] = 31;
						num2 = 260;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 46;
					case 46:
						num7 = 88 + 34;
						num2 = 208;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 197;
					case 197:
						array[26] = (byte)num5;
						num2 = 396;
						goto end_IL_1609;
					case 186:
						array[20] = (byte)num5;
						num3 = 170;
						continue;
					case 319:
						num11 = (uint)((array6[num16 + 3] << 24) | (array6[num16 + 2] << 16) | (array6[num16 + 1] << 8) | array6[num16]);
						num = 63;
						goto end_IL_1605;
					case 149:
						array2[3] = (byte)num6;
						num2 = 331;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 392;
					case 392:
						array[30] = (byte)num7;
						num = 106;
						goto end_IL_1605;
					case 406:
						array2[11] = 140;
						num2 = 226;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 24;
					case 24:
						if (num22 > 0)
						{
							num = 287;
							goto end_IL_1605;
						}
						goto case 358;
					case 256:
						array2[10] = (byte)num6;
						num3 = 375;
						continue;
					case 35:
						array[23] = 149;
						num2 = 114;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 312;
					case 329:
						num5 = 148 - 49;
						num2 = 83;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 160;
					case 160:
						binaryReader = new BinaryReader((Stream)VAVSM4uNbS3NMFnPEh(F2AEUAMnjd, "0Pio32kZD50pgjxUvM.tmxdHG87mZJ4wLAD8s"));
						num3 = 236;
						continue;
					case 108:
						array[9] = (byte)num5;
						num2 = 25;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 36;
					case 254:
						transform = (ICryptoTransform)yE9SSDy9expetDPvE8(symmetricAlgorithm, array6, array3);
						num2 = 154;
						goto end_IL_1609;
					case 338:
						array[9] = 160;
						num = 138;
						goto end_IL_1605;
					case 257:
						z7i4TF85AH2o7ijNyU(array3);
						num3 = 49;
						continue;
					case 425:
						array2[10] = (byte)num6;
						num3 = 153;
						continue;
					case 20:
						array2[12] = 129;
						num3 = 119;
						continue;
					case 32:
						array[15] = (byte)num7;
						num2 = 268;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 390;
					case 390:
						num15 = 0u;
						num2 = 24;
						goto end_IL_1609;
					case 68:
						num6 = 173 + 54;
						num2 = 279;
						goto end_IL_1609;
					case 103:
						array2[13] = (byte)num6;
						num = 68;
						goto end_IL_1605;
					case 423:
						num5 = 156 - 52;
						num3 = 426;
						continue;
					case 221:
						num6 = 158 - 52;
						num2 = 218;
						goto end_IL_1609;
					case 104:
						array[18] = 138;
						num2 = 371;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 208;
					case 208:
						array[21] = (byte)num7;
						num = 187;
						goto end_IL_1605;
					case 97:
						array[13] = 36;
						num3 = 250;
						continue;
					case 196:
						array[16] = (byte)num5;
						num = 315;
						goto end_IL_1605;
					case 48:
						if (num22 > 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_11f0;
					case 139:
						array[18] = 198;
						num2 = 19;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 229;
					case 207:
						num6 = 226 - 75;
						num2 = 122;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 40;
					case 40:
						num5 = 195 - 65;
						num2 = 161;
						goto end_IL_1609;
					case 299:
						num21++;
						num3 = 146;
						continue;
					case 270:
						array[2] = (byte)num5;
						num2 = 212;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 286;
					case 384:
						array[21] = (byte)num7;
						num2 = 50;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 123;
					case 123:
						num7 = 47 + 114;
						num = 98;
						goto end_IL_1605;
					case 320:
						ml1k1rgCUafEwiPeI9(cryptoStream, array4, 0, array4.Length);
						num2 = 90;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 229;
					case 229:
						num7 = 89 + 117;
						num = 22;
						goto end_IL_1605;
					case 309:
						goto IL_0961;
					case 155:
						array[24] = (byte)num5;
						num2 = 285;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 283;
					case 54:
						if (num13 == num14 - 1)
						{
							num2 = 48;
							if (true)
							{
								goto end_IL_1609;
							}
							goto case 75;
						}
						goto IL_11f0;
					case 75:
						array[30] = (byte)num5;
						num2 = 40;
						goto end_IL_1609;
					case 140:
						array2[15] = 86;
						num3 = 368;
						continue;
					case 226:
						num6 = 154 - 51;
						num3 = 129;
						continue;
					case 264:
						num5 = 227 - 75;
						num = 67;
						goto end_IL_1605;
					case 379:
						num4 = JoCTZZssgMPjLQF0bd(q9CER6FGy5, P_0);
						num2 = 427;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 61;
					case 61:
						num11 = 0u;
						num3 = 390;
						continue;
					case 187:
						num7 = 78 + 25;
						num2 = 384;
						goto end_IL_1609;
					case 122:
						array2[8] = (byte)num6;
						num2 = 349;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 163;
					case 163:
						array7 = new byte[array4.Length];
						num = 294;
						goto end_IL_1605;
					case 144:
						array2[11] = 212;
						num2 = 222;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 91;
					case 91:
						array2[15] = 88;
						num2 = 140;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 191;
					case 191:
						num7 = 136 + 76;
						num3 = 326;
						continue;
					case 220:
						array[3] = 90;
						num2 = 147;
						goto end_IL_1609;
					case 391:
						array2[4] = (byte)num6;
						num3 = 70;
						continue;
					case 189:
						num7 = 135 - 45;
						num2 = 304;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 253;
					case 253:
						array[8] = 160;
						num = 263;
						goto end_IL_1605;
					case 386:
						array3[11] = array5[5];
						num2 = 158;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 95;
					case 95:
						array2[12] = 96;
						num = 99;
						goto end_IL_1605;
					case 80:
						array2[4] = (byte)num6;
						num3 = 245;
						continue;
					case 106:
						array[31] = 160;
						num = 261;
						goto end_IL_1605;
					case 6:
						num7 = 107 + 32;
						num2 = 179;
						goto end_IL_1609;
					case 100:
						num6 = 248 - 82;
						num2 = 243;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 325;
					case 325:
						array[2] = (byte)num7;
						num3 = 14;
						continue;
					case 305:
						array3[15] = array5[7];
						num = 111;
						goto end_IL_1605;
					case 150:
						num7 = 76 - 76;
						num2 = 32;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 291;
					case 291:
						num6 = 23 + 69;
						num2 = 2;
						goto end_IL_1609;
					case 246:
						array3[1] = array5[0];
						num2 = 403;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 0;
					case 0:
						if (q9CER6FGy5.Length == 0)
						{
							num3 = 160;
							continue;
						}
						goto case 379;
					case 3:
						array[31] = 216;
						num3 = 269;
						continue;
					case 399:
						array[16] = (byte)num5;
						num2 = 350;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 234;
					case 234:
						num5 = 113 + 106;
						num2 = 47;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 31;
					case 31:
						array[9] = (byte)num5;
						num2 = 352;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 416;
					case 416:
						array2[2] = 164;
						num = 221;
						goto end_IL_1605;
					case 277:
						F1YAhQSTvh9bc6gBeU(cryptoStream);
						num = 177;
						goto end_IL_1605;
					case 407:
						array7[num19] = (byte)(num20 & 0xFF);
						num = 272;
						goto end_IL_1605;
					case 182:
					case 365:
						num24 = num10;
						num = 113;
						goto end_IL_1605;
					case 63:
						num23 = 255u;
						num3 = 351;
						continue;
					case 397:
						num16 = (uint)num19;
						num3 = 109;
						continue;
					case 345:
						array[11] = 87;
						num2 = 185;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 339;
					case 339:
						array2[8] = (byte)num6;
						num2 = 203;
						goto end_IL_1609;
					case 130:
						array2[3] = 158;
						num = 282;
						goto end_IL_1605;
					case 298:
						array[15] = 108;
						num = 267;
						goto end_IL_1605;
					case 279:
						array2[13] = (byte)num6;
						num3 = 126;
						continue;
					case 170:
						array[20] = 241;
						num = 77;
						goto end_IL_1605;
					case 332:
						array2[1] = 138;
						num2 = 134;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 202;
					case 202:
						num7 = 41 + 26;
						num2 = 336;
						goto end_IL_1609;
					case 409:
						array7[num19 + 2] = (byte)((num20 & 0xFF0000) >> 16);
						num2 = 242;
						goto end_IL_1609;
					case 335:
						array[16] = (byte)num7;
						num2 = 123;
						goto end_IL_1609;
					case 65:
						array[19] = 152;
						num2 = 395;
						goto end_IL_1609;
					case 341:
						array[2] = (byte)num7;
						num2 = 417;
						goto end_IL_1609;
					case 274:
						array[6] = (byte)num7;
						num2 = 271;
						goto end_IL_1609;
					case 230:
						array2[11] = (byte)num6;
						num2 = 406;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 267;
					case 267:
						num7 = 96 + 44;
						num2 = 378;
						goto end_IL_1609;
					case 326:
						array[26] = (byte)num7;
						num2 = 181;
						goto end_IL_1609;
					case 47:
						array[12] = (byte)num5;
						num3 = 306;
						continue;
					case 42:
						num7 = 151 - 50;
						num3 = 136;
						continue;
					case 74:
						if (array5 != null)
						{
							num2 = 78;
							if (true)
							{
								goto end_IL_1609;
							}
							goto case 176;
						}
						goto case 111;
					case 176:
						array2[0] = (byte)num6;
						num = 276;
						goto end_IL_1605;
					case 23:
						array[8] = 76;
						num3 = 253;
						continue;
					case 356:
						array[12] = 157;
						num2 = 141;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 194;
					case 194:
						array[13] = 106;
						num2 = 231;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 101;
					case 101:
						num7 = 83 + 8;
						num = 38;
						goto end_IL_1605;
					case 56:
						array[11] = 128;
						num2 = 69;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 138;
					case 138:
						num5 = 195 - 65;
						num = 31;
						goto end_IL_1605;
					case 214:
						array2[2] = (byte)num6;
						num3 = 373;
						continue;
					case 164:
						num5 = 193 + 18;
						num2 = 344;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 154;
					case 259:
						array2[8] = 10;
						num = 421;
						goto end_IL_1605;
					case 272:
						array7[num19 + 1] = (byte)((num20 & 0xFF00) >> 8);
						num2 = 409;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 382;
					case 16:
						num16 = (uint)(num18 * 4);
						num2 = 319;
						goto end_IL_1609;
					case 116:
						if (P_0 == -1)
						{
							num2 = 412;
							if (0 == 0)
							{
								goto end_IL_1609;
							}
							goto case 301;
						}
						goto case 62;
					case 301:
						array2[1] = (byte)num6;
						num3 = 332;
						continue;
					case 83:
						array[29] = (byte)num5;
						num2 = 382;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 92;
					case 92:
						num7 = 135 + 18;
						num = 392;
						goto end_IL_1605;
					case 158:
						array3[13] = array5[6];
						num3 = 305;
						continue;
					case 413:
						num7 = 187 - 62;
						num = 273;
						goto end_IL_1605;
					case 45:
						array[26] = (byte)num5;
						num3 = 364;
						continue;
					case 248:
						num8++;
						num3 = 247;
						continue;
					case 227:
						array[14] = (byte)num5;
						num2 = 281;
						goto end_IL_1609;
					case 43:
						array2[2] = (byte)num6;
						num3 = 416;
						continue;
					case 405:
						num19 = num13 * 4;
						num = 16;
						goto end_IL_1605;
					case 275:
						array[14] = 29;
						num2 = 298;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 342;
					case 342:
						array[25] = 148;
						num3 = 264;
						continue;
					case 188:
						array2[11] = 134;
						num3 = 302;
						continue;
					case 156:
						num5 = 65 + 10;
						num = 380;
						goto end_IL_1605;
					case 99:
						array2[12] = 183;
						num = 291;
						goto end_IL_1605;
					case 179:
						array[27] = (byte)num7;
						num2 = 202;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 328;
					case 328:
						array[0] = 144;
						num2 = 398;
						goto end_IL_1609;
					case 292:
						array[22] = (byte)num7;
						num2 = 35;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 262;
					case 262:
						array[10] = (byte)num7;
						num = 423;
						goto end_IL_1605;
					case 410:
						num7 = 113 - 76;
						num2 = 311;
						goto end_IL_1609;
					case 88:
						array2[9] = (byte)num6;
						num3 = 100;
						continue;
					case 288:
						array[28] = 224;
						num3 = 410;
						continue;
					case 398:
						array[0] = 113;
						num2 = 82;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 159;
					case 159:
						num21 = 0;
						num = 76;
						goto end_IL_1605;
					case 420:
						array[20] = 107;
						num2 = 402;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 102;
					case 102:
						array[7] = (byte)num7;
						num = 23;
						goto end_IL_1605;
					case 201:
						num10 = num24;
						num3 = 54;
						continue;
					case 79:
						num5 = 93 - 11;
						num = 199;
						goto end_IL_1605;
					case 373:
						num6 = 150 - 50;
						num3 = 149;
						continue;
					case 271:
						array[6] = 101;
						num2 = 29;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 295;
					case 295:
						array[5] = (byte)num7;
						num = 389;
						goto end_IL_1605;
					case 11:
						num6 = 146 + 87;
						num2 = 339;
						goto end_IL_1609;
					case 311:
						array[28] = (byte)num7;
						num = 195;
						goto end_IL_1605;
					case 396:
						num5 = 14 + 104;
						num = 45;
						goto end_IL_1605;
					case 124:
						num5 = 102 + 82;
						num = 59;
						goto end_IL_1605;
					case 293:
						num5 = 182 - 60;
						num3 = 197;
						continue;
					case 314:
						num5 = 98 + 86;
						num2 = 387;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 157;
					case 4:
						num5 = 197 - 65;
						num3 = 290;
						continue;
					case 15:
						array[20] = 146;
						num3 = 420;
						continue;
					case 141:
						array[12] = 88;
						num3 = 194;
						continue;
					case 55:
						num5 = 251 - 83;
						num2 = 34;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 318;
					case 318:
						array[29] = 78;
						goto case 329;
					default:
						num2 = 329;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 72;
					case 72:
						num23 <<= 8;
						num = 96;
						goto end_IL_1605;
					case 415:
						array2[6] = (byte)num6;
						num2 = 278;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 165;
					case 334:
						array2[9] = (byte)num6;
						num3 = 8;
						continue;
					case 382:
						array[29] = 163;
						num2 = 215;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 60;
					case 60:
					case 178:
						num13++;
						num3 = 53;
						continue;
					case 174:
						array[22] = (byte)num5;
						num3 = 26;
						continue;
					case 128:
						num6 = 25 + 34;
						num = 385;
						goto end_IL_1605;
					case 362:
						array2[9] = (byte)num6;
						num3 = 44;
						continue;
					case 67:
						array[25] = (byte)num5;
						num2 = 124;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 89;
					case 324:
						array = new byte[32];
						num = 55;
						goto end_IL_1605;
					case 376:
						num7 = 148 + 18;
						num = 292;
						goto end_IL_1605;
					case 385:
						array2[1] = (byte)num6;
						num2 = 337;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 100;
					case 263:
						array[8] = 12;
						num3 = 166;
						continue;
					case 377:
						array[23] = 117;
						num = 229;
						goto end_IL_1605;
					case 165:
						array2[14] = 243;
						num2 = 91;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 41;
					case 41:
						num6 = 17 + 59;
						num3 = 224;
						continue;
					case 82:
						num7 = 149 - 49;
						num2 = 117;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 158;
					case 360:
						array[4] = 15;
						num2 = 190;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 243;
					case 243:
						array2[9] = (byte)num6;
						num = 13;
						goto end_IL_1605;
					case 112:
						UCoEpKWKNA27wk1fPm(binaryReader);
						num = 324;
						goto end_IL_1605;
					case 26:
						array[22] = 168;
						num3 = 42;
						continue;
					case 71:
						num6 = 104 - 67;
						num2 = 411;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 302;
					case 302:
						num6 = 237 - 79;
						num = 230;
						goto end_IL_1605;
					case 181:
						array[27] = 167;
						num = 307;
						goto end_IL_1605;
					case 330:
						num7 = 118 + 20;
						num2 = 325;
						goto end_IL_1609;
					case 180:
						array[4] = (byte)num7;
						num2 = 424;
						goto end_IL_1609;
					case 337:
						num6 = 184 - 61;
						num3 = 301;
						continue;
					case 89:
						num6 = 241 - 80;
						num3 = 103;
						continue;
					case 418:
						num7 = 32 + 24;
						num = 383;
						goto end_IL_1605;
					case 17:
						array[16] = (byte)num7;
						num = 355;
						goto end_IL_1605;
					case 76:
					case 146:
						if (num21 >= num22)
						{
							num2 = 365;
							if (sDX1A5NaEAWVmaJpKx())
							{
								goto end_IL_1609;
							}
							goto case 143;
						}
						if (num21 > 0)
						{
							num3 = 81;
							continue;
						}
						goto IL_0961;
					case 143:
						num7 = 135 - 45;
						num3 = 239;
						continue;
					case 148:
						array[29] = 122;
						num2 = 132;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 153;
					case 153:
						num6 = 37 + 68;
						num3 = 171;
						continue;
					case 10:
						num5 = 168 - 56;
						num2 = 152;
						goto end_IL_1609;
					case 383:
						array[3] = (byte)num7;
						num2 = 220;
						goto end_IL_1609;
					case 199:
						array[17] = (byte)num5;
						num = 30;
						goto end_IL_1605;
					case 421:
						num6 = 188 - 62;
						num = 127;
						goto end_IL_1605;
					case 105:
						array[17] = (byte)num7;
						num3 = 156;
						continue;
					case 367:
						q9CER6FGy5 = array7;
						num2 = 379;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 313;
					case 313:
						num6 = 129 - 44;
						num2 = 214;
						goto end_IL_1609;
					case 217:
						array2[6] = 142;
						num2 = 422;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 29;
					case 29:
						array[6] = 69;
						num2 = 51;
						goto end_IL_1609;
					case 357:
						array2[6] = (byte)num6;
						num2 = 237;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 322;
					case 322:
						array2[1] = (byte)num6;
						num = 206;
						goto end_IL_1605;
					case 316:
						num13 = 0;
						num2 = 162;
						goto end_IL_1609;
					case 403:
						array3[3] = array5[1];
						num3 = 374;
						continue;
					case 125:
						num6 = 69 + 57;
						num3 = 296;
						continue;
					case 166:
						num5 = 13 + 28;
						num2 = 108;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 38;
					case 38:
						array[0] = (byte)num7;
						num2 = 328;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 424;
					case 424:
						num5 = 90 - 4;
						num2 = 172;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 252;
					case 252:
						num15 = 0u;
						num = 192;
						goto end_IL_1605;
					case 132:
						num5 = 91 + 33;
						num3 = 75;
						continue;
					case 381:
						num7 = 144 - 48;
						num3 = 346;
						continue;
					case 1:
						array[7] = 105;
						num = 33;
						goto end_IL_1605;
					case 78:
						if (array5.Length > 0)
						{
							num2 = 246;
							goto end_IL_1609;
						}
						goto case 111;
					case 27:
						num5 = 151 - 50;
						num2 = 200;
						goto end_IL_1609;
					case 50:
						num5 = 28 - 22;
						num3 = 333;
						continue;
					case 113:
						num10 = 0u;
						num = 289;
						goto end_IL_1605;
					case 134:
						num6 = 164 - 54;
						num3 = 300;
						continue;
					case 66:
						array2[2] = 94;
						num3 = 251;
						continue;
					case 280:
						num7 = 201 - 105;
						num2 = 295;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 87;
					case 87:
						array2[3] = (byte)num6;
						num2 = 9;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 98;
					case 98:
						array[17] = (byte)num7;
						num = 228;
						goto end_IL_1605;
					case 206:
						num6 = 124 + 88;
						num2 = 43;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 331;
					case 331:
						num6 = 180 - 60;
						num3 = 7;
						continue;
					case 36:
						array2[0] = 124;
						num3 = 142;
						continue;
					case 387:
						array[24] = (byte)num5;
						num2 = 85;
						goto end_IL_1609;
					case 145:
						array2[4] = (byte)num6;
						num2 = 370;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 268;
					case 268:
						num5 = 90 + 32;
						num2 = 196;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 171;
					case 171:
						array2[10] = (byte)num6;
						num = 118;
						goto end_IL_1605;
					case 21:
						array[14] = 162;
						num3 = 310;
						continue;
					case 308:
						array[7] = 39;
						num3 = 1;
						continue;
					case 9:
						array2[3] = 171;
						num2 = 361;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 209;
					case 209:
						array2[3] = (byte)num6;
						num2 = 219;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 12;
					case 12:
						F1YAhQSTvh9bc6gBeU(memoryStream);
						num3 = 277;
						continue;
					case 242:
						array7[num19 + 3] = (byte)((num20 & 0xFF000000u) >> 24);
						num3 = 178;
						continue;
					case 52:
						array3[7] = array5[3];
						num = 168;
						goto end_IL_1605;
					case 57:
						XxngMjT50G2VbGvDT5(symmetricAlgorithm, CipherMode.CBC);
						num = 254;
						goto end_IL_1605;
					case 120:
						array[17] = (byte)num7;
						num = 84;
						goto end_IL_1605;
					case 169:
						num7 = 72 + 77;
						num2 = 86;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 205;
					case 205:
						array[24] = (byte)num5;
						num2 = 204;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 210;
					case 210:
						num6 = 53 + 22;
						num3 = 357;
						continue;
					case 282:
						num6 = 79 + 43;
						num3 = 209;
						continue;
					case 287:
						num14++;
						num2 = 358;
						goto end_IL_1609;
					case 115:
						num5 = 252 - 84;
						num2 = 343;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 251;
					case 251:
						array2[2] = 134;
						num2 = 313;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 183;
					case 183:
						array[12] = (byte)num7;
						num3 = 388;
						continue;
					case 218:
						array2[2] = (byte)num6;
						num2 = 66;
						goto end_IL_1609;
					case 290:
						array[30] = (byte)num5;
						num3 = 143;
						continue;
					case 114:
						array[23] = 123;
						num = 323;
						goto end_IL_1605;
					case 340:
						array[26] = 170;
						num2 = 258;
						goto end_IL_1609;
					case 402:
						array[20] = 150;
						num3 = 400;
						continue;
					case 151:
						array2 = new byte[16];
						num2 = 36;
						goto end_IL_1609;
					case 276:
						array2[0] = 23;
						num2 = 128;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 19;
					case 19:
						array[19] = 118;
						num3 = 189;
						continue;
					case 414:
						array[7] = (byte)num7;
						num2 = 413;
						goto end_IL_1609;
					case 5:
						num38 = num10 ^ num15;
						num2 = 232;
						goto end_IL_1609;
					case 142:
						num6 = 245 - 81;
						num2 = 176;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 283;
					case 283:
						num5 = 110 + 123;
						num2 = 205;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 306;
					case 306:
						array[12] = 108;
						num2 = 356;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 392;
					case 22:
						array[24] = (byte)num7;
						num2 = 225;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 121;
					case 121:
						array2[7] = 23;
						num = 207;
						goto end_IL_1605;
					case 212:
						num5 = 4 + 42;
						num = 266;
						goto end_IL_1605;
					case 347:
						array[5] = (byte)num5;
						num2 = 280;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 296;
					case 296:
						array2[5] = (byte)num6;
						num3 = 71;
						continue;
					case 53:
					case 162:
						if (num13 >= num14)
						{
							num2 = 367;
							if (sDX1A5NaEAWVmaJpKx())
							{
								goto end_IL_1609;
							}
							goto case 211;
						}
						num18 = num13 % num17;
						num = 405;
						goto end_IL_1605;
					case 211:
						array2[15] = 208;
						num2 = 265;
						goto end_IL_1609;
					case 321:
						num7 = 82 + 89;
						num2 = 102;
						goto end_IL_1609;
					case 64:
						num7 = 56 + 68;
						num = 17;
						goto end_IL_1605;
					case 39:
						array2[14] = 151;
						num3 = 165;
						continue;
					case 323:
						array[23] = 136;
						num2 = 115;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 2;
					case 2:
						array2[13] = (byte)num6;
						num = 89;
						goto end_IL_1605;
					case 235:
						array[25] = 11;
						num2 = 293;
						goto end_IL_1609;
					case 258:
						array[26] = 124;
						num3 = 191;
						continue;
					case 73:
						array[14] = (byte)num7;
						num = 21;
						goto end_IL_1605;
					case 366:
						num5 = 81 + 75;
						num = 347;
						goto end_IL_1605;
					case 344:
						array[19] = (byte)num5;
						num2 = 15;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 204;
					case 204:
						num5 = 228 - 76;
						num3 = 173;
						continue;
					case 352:
						array[9] = 27;
						num = 135;
						goto end_IL_1605;
					case 14:
						array[2] = 169;
						num2 = 401;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 34;
					case 34:
						array[0] = (byte)num5;
						num = 101;
						goto end_IL_1605;
					case 380:
						array[17] = (byte)num5;
						num3 = 79;
						continue;
					case 294:
						num17 = array6.Length / 4;
						num = 137;
						goto end_IL_1605;
					case 317:
						num6 = 85 - 53;
						num3 = 334;
						continue;
					case 109:
						num15 = (uint)((array4[num16 + 3] << 24) | (array4[num16 + 2] << 16) | (array4[num16 + 1] << 8) | array4[num16]);
						num2 = 182;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 297;
					case 297:
						num7 = 230 - 76;
						num = 341;
						goto end_IL_1605;
					case 426:
						array[10] = (byte)num5;
						num2 = 110;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 119;
					case 119:
						array2[12] = 126;
						num = 95;
						goto end_IL_1605;
					case 81:
						num15 <<= 8;
						num2 = 309;
						goto end_IL_1609;
					case 307:
						array[27] = 55;
						num2 = 27;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 111;
					case 111:
						num9 = 0;
						num = 167;
						goto end_IL_1605;
					case 172:
						array[4] = (byte)num5;
						num2 = 107;
						goto end_IL_1609;
					case 62:
						num22 = array4.Length % 4;
						num = 363;
						goto end_IL_1605;
					case 281:
						array[14] = 130;
						num3 = 369;
						continue;
					case 333:
						array[21] = (byte)num5;
						num2 = 10;
						goto end_IL_1609;
					case 51:
						num5 = 91 + 82;
						num2 = 244;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 347;
					case 371:
						array[18] = 98;
						num = 139;
						goto end_IL_1605;
					case 401:
						array[2] = 84;
						num = 381;
						goto end_IL_1605;
					case 216:
						array2[8] = (byte)num6;
						num3 = 259;
						continue;
					case 389:
						num7 = 135 - 45;
						num = 274;
						goto end_IL_1605;
					case 225:
						num5 = 10 + 69;
						num = 155;
						goto end_IL_1605;
					case 315:
						num5 = 77 + 85;
						num = 399;
						goto end_IL_1605;
					case 417:
						num5 = 18 - 10;
						num = 270;
						goto end_IL_1605;
					case 135:
						num7 = 42 + 41;
						num2 = 262;
						goto end_IL_1609;
					case 363:
						num14 = array4.Length / 4;
						num = 163;
						goto end_IL_1605;
					case 177:
						array4 = q9CER6FGy5;
						num2 = 62;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 203;
					case 203:
						num6 = 105 + 88;
						num2 = 362;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 338;
					case 28:
						if (num13 != num14 - 1)
						{
							goto IL_04d3;
						}
						num2 = 198;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 77;
					case 77:
						array[21] = 105;
						num3 = 284;
						continue;
					case 370:
						num6 = 139 - 15;
						num = 391;
						goto end_IL_1605;
					case 351:
						num12 = 0;
						num2 = 28;
						goto end_IL_1609;
					case 25:
						array[9] = 104;
						num3 = 338;
						continue;
					case 219:
						num6 = 113 + 46;
						num2 = 87;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 238;
					case 238:
						num7 = 115 - 46;
						num3 = 131;
						continue;
					case 152:
						array[22] = (byte)num5;
						goto case 157;
					case 90:
						o4rrn0tHKthp4SqwRc(cryptoStream);
						num2 = 133;
						goto end_IL_1609;
					case 137:
						num10 = 0u;
						num3 = 61;
						continue;
					case 94:
						num5 = 87 + 81;
						wxCPdtZsQwnpRRxyVU();
						if (!sDX1A5NaEAWVmaJpKx())
						{
							num2 = 241;
							goto end_IL_1609;
						}
						num2 = 353;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 395;
					case 395:
						num5 = 31 + 119;
						num = 240;
						goto end_IL_1605;
					case 7:
						array2[3] = (byte)num6;
						num2 = 130;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 243;
					case 245:
						num6 = 161 - 53;
						num3 = 145;
						continue;
					case 96:
						num12 += 8;
						num = 58;
						goto end_IL_1605;
					case 343:
						array[23] = (byte)num5;
						num2 = 377;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 131;
					case 131:
						array[3] = (byte)num7;
						num2 = 360;
						goto end_IL_1609;
					case 285:
						array[24] = 101;
						num2 = 314;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 206;
					case 93:
						array[30] = 188;
						num2 = 4;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 375;
					case 375:
						array2[10] = 148;
						num = 188;
						goto end_IL_1605;
					case 110:
						array[10] = 216;
						num = 56;
						goto end_IL_1605;
					case 18:
					case 353:
						array[1] = (byte)num5;
						num3 = 354;
						continue;
					case 86:
						array[1] = (byte)num7;
						num = 193;
						goto end_IL_1605;
					case 161:
						array[30] = (byte)num5;
						num2 = 93;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 125;
					case 240:
						array[19] = (byte)num5;
						num = 164;
						goto end_IL_1605;
					case 213:
						array[5] = 243;
						num2 = 394;
						goto end_IL_1609;
					case 364:
						array[26] = 116;
						num = 340;
						goto end_IL_1605;
					case 44:
						array2[9] = 141;
						num2 = 255;
						goto end_IL_1609;
					case 300:
						array2[1] = (byte)num6;
						num3 = 41;
						continue;
					case 192:
						num10 += num11;
						num2 = 159;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 404;
					case 404:
						num6 = 85 + 67;
						num2 = 425;
						goto end_IL_1609;
					case 269:
						array6 = array;
						num2 = 151;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 193;
					case 193:
						array[1] = 30;
						num2 = 94;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 237;
					case 237:
						array2[6] = 104;
						num2 = 217;
						goto end_IL_1609;
					case 107:
						array[5] = 161;
						num3 = 213;
						continue;
					case 59:
						array[25] = (byte)num5;
						num2 = 175;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 224;
					case 224:
						array2[1] = (byte)num6;
						num = 286;
						goto end_IL_1605;
					case 408:
						num9++;
						num2 = 233;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 282;
					case 400:
						num5 = 154 - 51;
						num2 = 186;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 168;
					case 168:
						array3[9] = array5[4];
						num3 = 386;
						continue;
					case 249:
						array2[12] = (byte)num6;
						num3 = 20;
						continue;
					case 85:
						array[24] = 106;
						num2 = 283;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 190;
					case 190:
						num7 = 254 - 84;
						num2 = 180;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 170;
					case 69:
						array[11] = 84;
						num = 37;
						goto end_IL_1605;
					case 232:
						num8 = 0;
						num = 359;
						goto end_IL_1605;
					case 368:
						array2[15] = 160;
						num2 = 211;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 405;
					case 118:
						num6 = 239 - 79;
						num2 = 256;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 317;
					case 58:
						goto IL_32ba;
					case 261:
						num5 = 197 - 65;
						num3 = 372;
						continue;
					case 284:
						array[21] = 150;
						num2 = 46;
						goto end_IL_1609;
					case 250:
						num5 = 157 - 52;
						num3 = 227;
						continue;
					case 215:
						array[29] = 87;
						num3 = 148;
						continue;
					case 303:
						cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
						num = 320;
						goto end_IL_1605;
					case 393:
						array4 = (byte[])OR49hMLtfHG03SKjJq(binaryReader, (int)Kf2R9h7PDpkCesETfh(AZnxyOBnvN8nSSq7e4(binaryReader)));
						num2 = 112;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 114;
					case 369:
						num7 = 71 + 60;
						num3 = 73;
						continue;
					case 127:
						array2[8] = (byte)num6;
						num = 11;
						goto end_IL_1605;
					case 8:
						array2[10] = 131;
						num = 404;
						goto end_IL_1605;
					case 422:
						num6 = 116 - 27;
						num2 = 415;
						goto end_IL_1609;
					case 184:
						array2[7] = (byte)num6;
						num = 121;
						goto end_IL_1605;
					case 349:
						num6 = 120 + 37;
						num2 = 216;
						goto end_IL_1609;
					case 33:
						num7 = 188 - 62;
						num = 414;
						goto end_IL_1605;
					case 13:
						array2[9] = 96;
						num3 = 317;
						continue;
					case 236:
						jKJakk90NYnOXFOwln(AZnxyOBnvN8nSSq7e4(binaryReader), 0L);
						num3 = 393;
						continue;
					case 336:
						array[28] = (byte)num7;
						num = 288;
						goto end_IL_1605;
					case 175:
						array[25] = 110;
						num = 235;
						goto end_IL_1605;
					case 327:
						array[3] = (byte)num5;
						num2 = 238;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 265;
					case 265:
						array3 = array2;
						num2 = 257;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 117;
					case 117:
						array[1] = (byte)num7;
						num2 = 169;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 195;
					case 195:
						num5 = 190 - 63;
						num = 348;
						goto end_IL_1605;
					case 354:
						array[1] = 205;
						num2 = 330;
						if (true)
						{
							goto end_IL_1609;
						}
						goto case 231;
					case 231:
						array[13] = 206;
						num3 = 97;
						continue;
					case 310:
						num7 = 250 - 83;
						num = 223;
						goto end_IL_1605;
					case 255:
						num6 = 219 - 73;
						num2 = 88;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 64;
					case 173:
						array[25] = (byte)num5;
						num3 = 342;
						continue;
					case 247:
					case 359:
						goto IL_35d7;
					case 355:
						num7 = 232 - 124;
						num3 = 335;
						continue;
					case 222:
						num6 = 120 + 113;
						num2 = 249;
						if (!wxCPdtZsQwnpRRxyVU())
						{
							goto end_IL_1609;
						}
						goto case 333;
					case 147:
						num5 = 251 - 83;
						num2 = 327;
						goto end_IL_1609;
					case 37:
						array[11] = 162;
						num3 = 345;
						continue;
					case 372:
						array[31] = (byte)num5;
						num3 = 3;
						continue;
					case 228:
						num7 = 30 + 29;
						num2 = 120;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 217;
					case 239:
						array[30] = (byte)num7;
						num2 = 92;
						if (sDX1A5NaEAWVmaJpKx())
						{
							goto end_IL_1609;
						}
						goto case 348;
					case 348:
						array[29] = (byte)num5;
						num = 318;
						goto end_IL_1605;
					case 378:
						array[15] = (byte)num7;
						num = 150;
						goto end_IL_1605;
					case 388:
						array[12] = 89;
						num3 = 234;
						continue;
					case 394:
						array[5] = 99;
						num = 366;
						goto end_IL_1605;
					case 419:
						num7 = 63 + 64;
						num3 = 183;
						continue;
					case 361:
						num6 = 207 - 69;
						num2 = 80;
						goto end_IL_1609;
					case 260:
						num6 = 166 - 55;
						num = 184;
						goto end_IL_1605;
					case 129:
						array2[11] = (byte)num6;
						num2 = 144;
						goto end_IL_1609;
					case 427:
						try
						{
							return (string)g1fViAApPrqN8HidJA(hxEORAoDrE2iiomk9q(), q9CER6FGy5, P_0 + 4, num4);
						}
						catch
						{
						}
						return "";
					case 154:
						memoryStream = new MemoryStream();
						num2 = 303;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 259;
					case 412:
						{
							symmetricAlgorithm = (SymmetricAlgorithm)NgaKgc5JI7qAkmv8RE();
							num3 = 57;
							continue;
						}
						IL_11f0:
						num20 = num10 ^ num15;
						num2 = 407;
						if (0 == 0)
						{
							goto end_IL_1609;
						}
						goto case 45;
					}
					if (num22 > 0)
					{
						num3 = 252;
						continue;
					}
					goto IL_04d3;
					IL_35d7:
					if (num8 < num22)
					{
						if (num8 > 0)
						{
							num2 = 72;
							break;
						}
						goto IL_32ba;
					}
					num3 = 60;
					continue;
					IL_04d3:
					num10 += num11;
					num3 = 397;
					continue;
					IL_0051:
					array3[5] = array5[2];
					num = 52;
					goto end_IL_1605;
					IL_02d5:
					if (num9 >= array3.Length)
					{
						num = 116;
						goto end_IL_1605;
					}
					array6[num9] ^= array3[num9];
					num3 = 408;
					continue;
					IL_32ba:
					array7[num19 + num8] = (byte)((num38 & num23) >> num12);
					num3 = 248;
					continue;
					IL_0961:
					num15 |= array4[^(1 + num21)];
					num3 = 299;
					continue;
					end_IL_1609:
					break;
				}
				continue;
				end_IL_1605:
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
	internal static string WVL1M8DkCe(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int mKs1svJoc5()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Ix111hQhO7()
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
	private static Delegate IIv1E6ddxc(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object woZ1CpjsO5(object P_0)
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
	[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
	private static byte[] BGP1uVL4Yv(string P_0)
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
	[R8LRCZNLvB0VbSKiZni(typeof(R8LRCZNLvB0VbSKiZni.OuLdHVNxZojURfD75hc<object>[]))]
	private static byte[] SOS1cVFJqS(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = O0T1aEiYRH();
		symmetricAlgorithm.Key = new byte[32]
		{
			80, 205, 144, 69, 90, 111, 60, 227, 8, 234,
			76, 51, 136, 158, 76, 229, 43, 45, 8, 4,
			195, 12, 66, 245, 7, 144, 251, 3, 161, 238,
			12, 42
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			103, 122, 40, 161, 103, 192, 230, 97, 160, 43,
			242, 157, 88, 141, 233, 151
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] vZ21KcvmyW()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] MTO1VVaFxh()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] p6Z1SsygFt()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] C1I1FgUc65()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] vbs1n1yxDS()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] DSm17xV7nM()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] k7D1Z0P0eJ()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] lMg1dAZX4A()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] wCm1IY826e()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] s1G1zljmZ1()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ASV3aLNXXRSw82cauY0()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object VAVSM4uNbS3NMFnPEh(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object AZnxyOBnvN8nSSq7e4(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void jKJakk90NYnOXFOwln(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long Kf2R9h7PDpkCesETfh(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object OR49hMLtfHG03SKjJq(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void UCoEpKWKNA27wk1fPm(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void z7i4TF85AH2o7ijNyU(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object o1jsiaeivwwQFHRIEB(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object fMhFXrpR9r2tQw2gow(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object NgaKgc5JI7qAkmv8RE()
	{
		return O0T1aEiYRH();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void XxngMjT50G2VbGvDT5(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object yE9SSDy9expetDPvE8(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ml1k1rgCUafEwiPeI9(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void o4rrn0tHKthp4SqwRc(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object pdYfjCOTRcNuhWNqZR(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void F1YAhQSTvh9bc6gBeU(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int JoCTZZssgMPjLQF0bd(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object hxEORAoDrE2iiomk9q()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object g1fViAApPrqN8HidJA(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool sDX1A5NaEAWVmaJpKx()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool wxCPdtZsQwnpRRxyVU()
	{
		return false;
	}
}
