using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using QJ5uHq37n5BYdxhaCa;

namespace rUrBVhxfXkK97eLUob;

internal class iXROjZg53WhYo6Evl1
{
	internal class o54DLTYcOeH0IpiVMf : Attribute
	{
		internal class LvjnQJqkAd9ZFTCW4M<lRA6ZUbn9F1oN91a0B>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public LvjnQJqkAd9ZFTCW4M()
			{
				KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
				base._002Ector();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[o54DLTYcOeH0IpiVMf(typeof(LvjnQJqkAd9ZFTCW4M<object>[]))]
		public o54DLTYcOeH0IpiVMf(object P_0)
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}
	}

	internal class QxY5cuAZYYLfM4KVOj
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (NKfONyS8Dw(Convert.ToBase64String(GsfNf4Ks2U.GetName().GetPublicKeyToken()), " ") != "  ")
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
		internal static string NKfONyS8Dw(string P_0, string P_1)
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
			byte[] iV = nCoNMWH1VM(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = j1KN0Q9FLs();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public QxY5cuAZYYLfM4KVOj()
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint yXGHlIQeJOF2PiU0nI(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr MrPgDy45x26fiHLlow();

	internal struct IsIDGS0oOWVG6pV84M
	{
		internal bool tnGOOeaDcA;

		internal byte[] AIhOVn5IQw;
	}

	[Flags]
	private enum TF9HJgjDAQY92IeEOu
	{

	}

	private static bool twANp7qaU6;

	private static uint[] XunNidkuZ5;

	private static byte[] uW9NFSN0ms;

	private static byte[] PHyNCscJB2;

	private static IntPtr lSRNw32Gjc;

	private static bool M99NGaTb4k;

	internal static yXGHlIQeJOF2PiU0nI L7pN1OpJuQ;

	private static long seMNHkWTP2;

	private static object vn6NkJJQog;

	private static bool ywdN5LQP3a;

	internal static Hashtable ucgOe7VIgZ;

	private static SortedList wCvNdJdAqT;

	private static Assembly GsfNf4Ks2U;

	private static int[] iSjNmZRBki;

	private static int I3XNBs3nBY;

	private static int HtfNDoZsJx;

	private static bool RXXNWnr39F;

	private static int FVVNzYZTDM;

	private static bool FpYN9kOy0s;

	private static bool QLDN7iba69;

	private static int BPLNvjfEbj;

	private static IntPtr tNONIQ0Pk4;

	private static byte[] PbVNnUQHtK;

	private static byte[] LJcNRW49FT;

	private static IntPtr B10Oy5NgiJ;

	[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
	private static bool AF7OrRbBZK;

	private static long QNXNlwKku5;

	internal static yXGHlIQeJOF2PiU0nI Ej7NTWBif9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static iXROjZg53WhYo6Evl1()
	{
		twANp7qaU6 = false;
		GsfNf4Ks2U = typeof(iXROjZg53WhYo6Evl1).Assembly;
		XunNidkuZ5 = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		ywdN5LQP3a = false;
		QLDN7iba69 = false;
		uW9NFSN0ms = new byte[0];
		LJcNRW49FT = new byte[0];
		PHyNCscJB2 = new byte[0];
		PbVNnUQHtK = new byte[0];
		tNONIQ0Pk4 = IntPtr.Zero;
		lSRNw32Gjc = IntPtr.Zero;
		vn6NkJJQog = new string[0];
		iSjNmZRBki = new int[0];
		BPLNvjfEbj = 1;
		M99NGaTb4k = false;
		wCvNdJdAqT = new SortedList();
		HtfNDoZsJx = 0;
		QNXNlwKku5 = 0L;
		L7pN1OpJuQ = null;
		Ej7NTWBif9 = null;
		seMNHkWTP2 = 0L;
		I3XNBs3nBY = 0;
		RXXNWnr39F = false;
		FpYN9kOy0s = false;
		FVVNzYZTDM = 0;
		B10Oy5NgiJ = IntPtr.Zero;
		AF7OrRbBZK = false;
		ucgOe7VIgZ = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QF37uTZNGLxne()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] BuVNx86uof(byte[] P_0)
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
			n6xNYAaZ8A(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			n6xNYAaZ8A(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			n6xNYAaZ8A(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			n6xNYAaZ8A(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			n6xNYAaZ8A(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			n6xNYAaZ8A(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			n6xNYAaZ8A(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			n6xNYAaZ8A(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			n6xNYAaZ8A(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			n6xNYAaZ8A(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			n6xNYAaZ8A(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			n6xNYAaZ8A(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			n6xNYAaZ8A(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			n6xNYAaZ8A(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			n6xNYAaZ8A(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			n6xNYAaZ8A(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			v4gNq8OtJM(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			v4gNq8OtJM(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			v4gNq8OtJM(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			v4gNq8OtJM(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			v4gNq8OtJM(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			v4gNq8OtJM(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			v4gNq8OtJM(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			v4gNq8OtJM(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			v4gNq8OtJM(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			v4gNq8OtJM(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			v4gNq8OtJM(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			v4gNq8OtJM(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			v4gNq8OtJM(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			v4gNq8OtJM(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			v4gNq8OtJM(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			v4gNq8OtJM(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			fZdNbOX4vW(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			fZdNbOX4vW(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			fZdNbOX4vW(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			fZdNbOX4vW(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			fZdNbOX4vW(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			fZdNbOX4vW(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			fZdNbOX4vW(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			fZdNbOX4vW(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			fZdNbOX4vW(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			fZdNbOX4vW(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			fZdNbOX4vW(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			fZdNbOX4vW(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			fZdNbOX4vW(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			fZdNbOX4vW(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			fZdNbOX4vW(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			fZdNbOX4vW(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			YnXNARtiPp(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			YnXNARtiPp(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			YnXNARtiPp(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			YnXNARtiPp(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			YnXNARtiPp(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			YnXNARtiPp(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			YnXNARtiPp(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			YnXNARtiPp(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			YnXNARtiPp(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			YnXNARtiPp(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			YnXNARtiPp(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			YnXNARtiPp(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			YnXNARtiPp(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			YnXNARtiPp(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			YnXNARtiPp(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			YnXNARtiPp(ref num8, num9, num10, num7, 9u, 21, 64u, array);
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
	private static void n6xNYAaZ8A(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + eqxNQ0hwBp(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + XunNidkuZ5[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void v4gNq8OtJM(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + eqxNQ0hwBp(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + XunNidkuZ5[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void fZdNbOX4vW(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + eqxNQ0hwBp(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + XunNidkuZ5[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void YnXNARtiPp(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + eqxNQ0hwBp(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + XunNidkuZ5[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint eqxNQ0hwBp(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool FhON4vjoXI()
	{
		if (!ywdN5LQP3a)
		{
			VTFNjoBWDO();
			ywdN5LQP3a = true;
		}
		return QLDN7iba69;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm j1KN0Q9FLs()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (FhON4vjoXI())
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
	internal static void VTFNjoBWDO()
	{
		try
		{
			QLDN7iba69 = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] nCoNMWH1VM(byte[] P_0)
	{
		if (!FhON4vjoXI())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return BuVNx86uof(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint FOsNUD73j5(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
	internal static string uiJN6IevEO(int P_0)
	{
		int num = 405;
		if (!Te7kbvFWM4B90oXyKx())
		{
			goto IL_0021;
		}
		goto IL_25bf;
		IL_1cd6:
		int num2 = default(int);
		byte[] array = default(byte[]);
		byte[] array2 = default(byte[]);
		int num3;
		if (num2 < array.Length)
		{
			array2[num2] ^= array[num2];
			num3 = 123;
			goto IL_25bb;
		}
		num = 430;
		goto IL_25bf;
		IL_1512:
		byte[] array3 = default(byte[]);
		int num5 = default(int);
		uint num4 = num4 | array3[^(1 + num5)];
		int num6 = 239;
		goto IL_25c3;
		IL_25bb:
		num = num3;
		goto IL_25bf;
		IL_0021:
		int num7 = default(int);
		if (num5 >= num7)
		{
			num3 = 45;
		}
		else
		{
			if (num5 <= 0)
			{
				goto IL_1512;
			}
			num3 = 140;
		}
		goto IL_25bb;
		IL_25bf:
		num6 = num;
		goto IL_25c3;
		IL_25c3:
		byte[] array4 = default(byte[]);
		int num9 = default(int);
		int num21 = default(int);
		byte[] array5 = default(byte[]);
		uint num22 = default(uint);
		int num10 = default(int);
		int num23 = default(int);
		int num13 = default(int);
		uint num14 = default(uint);
		byte[] array7 = default(byte[]);
		int num15 = default(int);
		uint num16 = default(uint);
		int num8 = default(int);
		int num19 = default(int);
		uint num17 = default(uint);
		uint num20 = default(uint);
		int num18 = default(int);
		CryptoStream cryptoStream = default(CryptoStream);
		byte[] array6 = default(byte[]);
		BinaryReader binaryReader = default(BinaryReader);
		ICryptoTransform transform = default(ICryptoTransform);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		MemoryStream memoryStream = default(MemoryStream);
		uint num11 = default(uint);
		uint num12 = default(uint);
		int num24 = default(int);
		while (true)
		{
			switch (num6)
			{
			case 158:
			case 227:
				break;
			case 380:
				array4[7] = (byte)num9;
				num = 108;
				if (false)
				{
					goto case 17;
				}
				goto IL_25bf;
			case 17:
				num9 = 56 - 26;
				num = 286;
				if (1 == 0)
				{
					goto case 187;
				}
				goto IL_25bf;
			case 187:
				num21 = array2.Length / 4;
				num6 = 59;
				continue;
			case 76:
				num9 = 171 - 57;
				num = 385;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 138;
				}
				goto IL_25bf;
			case 138:
				num9 = 209 - 87;
				num = 21;
				goto IL_25bf;
			case 431:
				array5[10] = 187;
				num6 = 34;
				continue;
			case 240:
				goto IL_00df;
			case 393:
				array4[23] = 251;
				num6 = 253;
				continue;
			case 424:
				num9 = 148 - 49;
				num = 380;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 37;
				}
				goto IL_25bf;
			case 279:
				num9 = 160 - 53;
				num6 = 326;
				continue;
			case 391:
				array4[11] = (byte)num9;
				num6 = 276;
				continue;
			case 299:
				array4[17] = 117;
				num3 = 219;
				goto IL_25bb;
			case 126:
			{
				uint num25 = num22;
				uint num26 = num22;
				uint num27 = 2054530674u;
				uint num28 = 962775699u;
				uint num29 = 159569972u;
				uint num30 = 1557346043u;
				uint num31 = 1859603092u;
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
				num22 = num25 + (uint)(double)num26;
				num = 365;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 267;
				}
				goto IL_25bf;
			}
			case 267:
				array4[25] = (byte)num9;
				num6 = 238;
				continue;
			case 260:
				YZuAAUqsTHHZV8FN99(array);
				num = 92;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 35;
				}
				goto IL_25bf;
			case 35:
				array4[30] = 47;
				num3 = 387;
				goto IL_25bb;
			case 25:
				array5[8] = (byte)num10;
				num = 268;
				if (1 == 0)
				{
					goto case 345;
				}
				goto IL_25bf;
			case 345:
				num10 = 162 - 54;
				num6 = 25;
				continue;
			case 167:
				array5[8] = (byte)num10;
				num = 345;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 107;
				}
				goto IL_25bf;
			case 107:
				array5[10] = (byte)num10;
				num3 = 27;
				goto IL_25bb;
			case 413:
				num9 = 254 - 84;
				num3 = 392;
				goto IL_25bb;
			case 298:
				array4[2] = (byte)num9;
				num = 210;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 33;
				}
				goto IL_25bf;
			case 33:
				array4[26] = (byte)num9;
				num3 = 249;
				goto IL_25bb;
			case 318:
				num9 = 166 - 55;
				num6 = 410;
				continue;
			case 67:
				num23++;
				num3 = 320;
				goto IL_25bb;
			case 19:
				num13 = 0;
				num = 328;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 388;
				}
				goto IL_25bf;
			case 388:
				array4[0] = (byte)num9;
				num = 141;
				goto IL_25bf;
			case 381:
				array4[9] = (byte)num9;
				num = 76;
				goto IL_25bf;
			case 256:
				array5[1] = 116;
				num3 = 159;
				goto IL_25bb;
			case 365:
				num14 = num22;
				num6 = 36;
				continue;
			case 325:
				num10 = 143 - 44;
				num = 353;
				goto IL_25bf;
			case 392:
				array4[24] = (byte)num9;
				num = 197;
				goto IL_25bf;
			case 42:
				num9 = 84 + 65;
				num6 = 396;
				continue;
			case 401:
				array4[30] = 109;
				num6 = 164;
				continue;
			case 153:
				array4[27] = (byte)num9;
				num = 337;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 39;
				}
				goto IL_25bf;
			case 141:
				array4[1] = 158;
				num3 = 333;
				goto IL_25bb;
			case 124:
				array5[4] = (byte)num10;
				num = 283;
				goto IL_25bf;
			case 170:
				num9 = 111 + 61;
				num = 66;
				goto IL_25bf;
			case 389:
				array4[9] = 130;
				num = 434;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 86;
			case 113:
				array4[17] = (byte)num9;
				num = 412;
				goto IL_25bf;
			case 0:
				array4[26] = 115;
				num3 = 264;
				goto IL_25bb;
			case 68:
				num9 = 107 + 92;
				num6 = 381;
				continue;
			case 211:
				array4[12] = 88;
				num = 318;
				if (1 == 0)
				{
					goto case 2;
				}
				goto IL_25bf;
			case 2:
				num9 = 115 + 99;
				_ = 1;
				num6 = (CNkrhiQfMiZYlmPXym() ? 331 : 378);
				continue;
			case 60:
				array4[31] = 148;
				num3 = 138;
				goto IL_25bb;
			case 434:
				array4[9] = 125;
				num = 68;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 145;
				}
				goto IL_25bf;
			case 54:
				array5[7] = (byte)num10;
				num6 = 232;
				continue;
			case 344:
				num10 = 36 + 56;
				num = 43;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 105;
				}
				goto IL_25bf;
			case 400:
				array4[22] = 117;
				num6 = 100;
				continue;
			case 157:
				num10 = 84 + 57;
				num = 376;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 56;
				}
				goto IL_25bf;
			case 120:
				array5[6] = (byte)num10;
				num = 142;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 249;
				}
				goto IL_25bf;
			case 249:
				num9 = 133 - 44;
				num3 = 102;
				goto IL_25bb;
			case 250:
				array4[8] = (byte)num9;
				num6 = 201;
				continue;
			case 175:
				num4 = 0u;
				num3 = 134;
				goto IL_25bb;
			case 215:
				num10 = 191 - 112;
				num = 304;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 262;
				}
				goto IL_25bf;
			case 262:
				array4[26] = (byte)num9;
				num3 = 81;
				goto IL_25bb;
			case 245:
				array4[24] = 22;
				num6 = 402;
				continue;
			case 99:
				num9 = 93 + 94;
				num = 321;
				goto IL_25bf;
			case 191:
				array4[0] = 119;
				num = 305;
				if (1 == 0)
				{
					goto case 58;
				}
				goto IL_25bf;
			case 58:
				array2 = array4;
				num = 364;
				goto IL_25bf;
			case 34:
				array5[11] = 130;
				num = 154;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 245;
				}
				goto IL_25bf;
			case 288:
				array5[4] = (byte)num10;
				num = 9;
				if (1 == 0)
				{
					goto case 205;
				}
				goto IL_25bf;
			case 205:
				num10 = 121 + 43;
				num6 = 37;
				continue;
			case 49:
				num10 = 86 + 107;
				num6 = 241;
				continue;
			case 29:
				array7[num15 + 2] = (byte)((num16 & 0xFF0000) >> 16);
				num = 181;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 38;
				}
				goto IL_25bf;
			case 38:
				num8 = CObWoxhSuU3rtRQYpb(PHyNCscJB2, P_0);
				num3 = 436;
				goto IL_25bb;
			case 78:
				num10 = 95 + 55;
				num3 = 4;
				goto IL_25bb;
			case 258:
				num10 = 214 - 71;
				num = 358;
				goto IL_25bf;
			case 172:
				num9 = 43 - 30;
				num = 284;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 338;
				}
				goto IL_25bf;
			case 338:
				array5[13] = 100;
				num = 53;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 418;
				}
				goto IL_25bf;
			case 418:
				num10 = 83 + 53;
				num = 14;
				if (false)
				{
					goto case 109;
				}
				goto IL_25bf;
			case 109:
				array7[num15 + num19] = (byte)((num17 & num20) >> num18);
				num = 399;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 346;
				}
				goto IL_25bf;
			case 396:
				array4[4] = (byte)num9;
				num6 = 416;
				continue;
			case 317:
				array4[25] = (byte)num9;
				num3 = 300;
				goto IL_25bb;
			case 80:
				dSErH0ilFV7Memc8Bq(cryptoStream);
				num = 121;
				if (1 == 0)
				{
					goto case 222;
				}
				goto IL_25bf;
			case 222:
			case 331:
				array4[30] = 126;
				num = 35;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 385;
				}
				goto IL_25bf;
			case 292:
				num9 = 196 + 34;
				num = 166;
				goto IL_25bf;
			case 248:
				array4[27] = 222;
				num = 207;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 426;
				}
				goto IL_25bf;
			case 214:
				array4[15] = 62;
				num = 213;
				goto IL_25bf;
			case 435:
				num9 = 180 - 60;
				num3 = 394;
				goto IL_25bb;
			case 106:
				array4[30] = 136;
				num6 = 218;
				continue;
			case 356:
				num9 = 232 - 77;
				num6 = 91;
				continue;
			case 326:
				array4[8] = (byte)num9;
				num = 356;
				if (false)
				{
					goto case 426;
				}
				goto IL_25bf;
			case 426:
				array4[30] = (byte)num9;
				goto case 222;
			case 5:
				num15 = num13 * 4;
				num3 = 128;
				goto IL_25bb;
			case 218:
				num9 = 121 + 123;
				num = 426;
				if (1 == 0)
				{
					goto case 247;
				}
				goto IL_25bf;
			case 247:
				num9 = 215 - 71;
				num = 71;
				goto IL_25bf;
			case 278:
				array5[14] = (byte)num10;
				num = 203;
				if (false)
				{
					goto case 142;
				}
				goto IL_25bf;
			case 142:
				num10 = 83 + 3;
				num6 = 54;
				continue;
			case 112:
				array4[15] = (byte)num9;
				num6 = 2;
				continue;
			case 330:
				array4[30] = (byte)num9;
				num6 = 106;
				continue;
			case 368:
				array5[13] = (byte)num10;
				num = 294;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 422;
			case 169:
				array5[9] = (byte)num10;
				num = 282;
				if (1 == 0)
				{
					goto case 287;
				}
				goto IL_25bf;
			case 287:
				num10 = 179 - 59;
				num = 167;
				goto IL_25bf;
			case 66:
				array4[13] = (byte)num9;
				num6 = 290;
				continue;
			case 203:
				num10 = 93 + 94;
				num6 = 327;
				continue;
			case 162:
				num23 = array3.Length / 4;
				num = 79;
				if (false)
				{
					goto case 56;
				}
				goto IL_25bf;
			case 56:
				array4[13] = (byte)num9;
				num = 99;
				if (!CNkrhiQfMiZYlmPXym())
				{
					goto IL_25bf;
				}
				goto case 307;
			case 79:
				array7 = new byte[array3.Length];
				num = 187;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 242;
				}
				goto IL_25bf;
			case 102:
				array4[26] = (byte)num9;
				num3 = 369;
				goto IL_25bb;
			case 28:
				num10 = 91 + 67;
				num6 = 289;
				continue;
			case 148:
				num20 = 255u;
				num6 = 351;
				continue;
			case 46:
				array5[2] = (byte)num10;
				num3 = 398;
				goto IL_25bb;
			case 363:
				array4[6] = (byte)num9;
				num3 = 244;
				goto IL_25bb;
			case 284:
				array4[7] = (byte)num9;
				num3 = 235;
				goto IL_25bb;
			case 282:
				array5[9] = 104;
				num3 = 325;
				goto IL_25bb;
			case 310:
				num9 = 121 + 43;
				num = 74;
				if (false)
				{
					goto case 192;
				}
				goto IL_25bf;
			case 192:
				array[15] = array6[7];
				num6 = 3;
				continue;
			case 180:
				num9 = 165 - 46;
				num = 243;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 186;
				}
				goto IL_25bf;
			case 186:
				num7 = array3.Length % 4;
				num3 = 162;
				goto IL_25bb;
			case 32:
				num9 = 78 + 98;
				num = 281;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 172;
				}
				goto IL_25bf;
			case 13:
				array5[12] = (byte)num10;
				num = 185;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 273;
				}
				goto IL_25bf;
			case 273:
				num10 = 111 + 61;
				num = 39;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 394;
				}
				goto IL_25bf;
			case 3:
				num2 = 0;
				num6 = 163;
				continue;
			case 306:
				if (num13 != num23 - 1)
				{
					goto IL_1407;
				}
				num3 = 261;
				goto IL_25bb;
			case 209:
				array4[16] = 185;
				num = 291;
				goto IL_25bf;
			case 43:
				array5[2] = (byte)num10;
				num = 93;
				goto IL_25bf;
			case 281:
				array4[23] = (byte)num9;
				num6 = 414;
				continue;
			case 253:
				array4[24] = 160;
				num = 413;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 292;
				}
				goto IL_25bf;
			case 77:
				array4[17] = (byte)num9;
				num6 = 299;
				continue;
			case 219:
				num9 = 98 - 22;
				num3 = 360;
				goto IL_25bb;
			case 59:
				num14 = 0u;
				num6 = 41;
				continue;
			case 63:
				num9 = 225 - 75;
				num = 83;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 294;
				}
				goto IL_25bf;
			case 294:
				num10 = 31 + 39;
				num6 = 90;
				continue;
			case 425:
				array4[0] = 120;
				num3 = 297;
				goto IL_25bb;
			case 213:
				num9 = 87 + 93;
				num3 = 112;
				goto IL_25bb;
			case 405:
				if (PHyNCscJB2.Length != 0)
				{
					goto case 38;
				}
				num3 = 231;
				goto IL_25bb;
			case 36:
				if (num13 == num23 - 1)
				{
					num6 = 377;
					continue;
				}
				goto IL_1a16;
			case 9:
				array5[4] = 88;
				num = 149;
				goto IL_25bf;
			case 223:
				num9 = 134 - 44;
				num6 = 301;
				continue;
			case 419:
				num9 = 169 - 56;
				num = 153;
				goto IL_25bf;
			case 271:
				num19 = 0;
				num6 = 255;
				continue;
			case 75:
				array4[1] = (byte)num9;
				num = 86;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 354;
			case 231:
				binaryReader = new BinaryReader((Stream)bYhvNImJDimNQCEsoL(GsfNf4Ks2U, "K1xmh3RF0Kg7hI6SmM.9eCIZ4GRJKRSdvJV6X"));
				num = 372;
				if (false)
				{
					goto case 30;
				}
				goto IL_25bf;
			case 30:
			case 45:
				num22 = num14;
				num = 94;
				if (!CNkrhiQfMiZYlmPXym())
				{
					goto IL_25bf;
				}
				goto case 221;
			case 428:
				num10 = 115 + 45;
				num6 = 236;
				continue;
			case 360:
				array4[17] = (byte)num9;
				num3 = 223;
				goto IL_25bb;
			case 369:
				array4[26] = 28;
				num = 371;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 403;
			case 390:
				xo4YVRKo4X0WmLB7uQ(cryptoStream, array3, 0, array3.Length);
				num6 = 80;
				continue;
			case 242:
				num10 = 190 - 63;
				num = 107;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 283;
			case 347:
				array4[12] = 70;
				num = 355;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 345;
				}
				goto IL_25bf;
			case 375:
				num9 = 229 - 76;
				num6 = 339;
				continue;
			case 10:
				array4[3] = (byte)num9;
				num = 409;
				goto IL_25bf;
			case 349:
				num9 = 127 - 42;
				num = 20;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 64;
				}
				goto IL_25bf;
			case 64:
				array5[0] = 232;
				num = 28;
				goto IL_25bf;
			case 364:
				array5 = new byte[16];
				num6 = 44;
				continue;
			case 352:
				array4[14] = 89;
				num3 = 303;
				goto IL_25bb;
			case 421:
				array5[13] = 181;
				num = 374;
				goto IL_25bf;
			case 105:
				num9 = 180 - 60;
				num = 277;
				goto IL_25bf;
			case 268:
				array5[8] = 207;
				num = 259;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 166;
				}
				goto IL_25bf;
			case 166:
				array4[1] = (byte)num9;
				num6 = 386;
				continue;
			case 383:
				num9 = 222 - 74;
				num = 433;
				goto IL_25bf;
			case 44:
				num10 = 157 - 52;
				num = 322;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 217;
				}
				goto IL_25bf;
			case 217:
				array5[5] = 111;
				num6 = 336;
				continue;
			case 132:
				num9 = 138 + 22;
				num = 298;
				if (1 == 0)
				{
					goto case 30;
				}
				goto IL_25bf;
			case 301:
				array4[18] = (byte)num9;
				num3 = 18;
				goto IL_25bb;
			case 207:
				num9 = 144 - 48;
				num3 = 429;
				goto IL_25bb;
			case 212:
				array4[29] = 217;
				num = 401;
				goto IL_25bf;
			case 185:
				num10 = 81 - 75;
				num = 334;
				if (false)
				{
					goto case 286;
				}
				goto IL_25bf;
			case 286:
				array4[13] = (byte)num9;
				num6 = 63;
				continue;
			case 71:
				array4[5] = (byte)num9;
				num3 = 145;
				goto IL_25bb;
			case 333:
				num9 = 83 + 69;
				num = 75;
				if (1 == 0)
				{
					goto case 302;
				}
				goto IL_25bf;
			case 302:
				transform = (ICryptoTransform)BY0n2ruIVHNVA1PNY9(symmetricAlgorithm, array2, array);
				num3 = 204;
				goto IL_25bb;
			case 190:
				array4[12] = 174;
				num = 216;
				goto IL_25bf;
			case 176:
				goto IL_1512;
			case 210:
				array4[3] = 57;
				num6 = 84;
				continue;
			case 152:
				array4[20] = 95;
				num6 = 221;
				continue;
			case 303:
				num9 = 114 - 76;
				num6 = 266;
				continue;
			case 341:
				array4[19] = 133;
				num = 234;
				goto IL_25bf;
			case 337:
				array4[27] = 169;
				num = 200;
				if (1 == 0)
				{
					goto case 348;
				}
				goto IL_25bf;
			case 348:
				array4[8] = 137;
				num3 = 296;
				goto IL_25bb;
			case 12:
				num10 = 85 - 42;
				num = 367;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 128;
				}
				goto IL_25bf;
			case 23:
				num10 = 156 - 52;
				num = 46;
				if (false)
				{
					goto case 266;
				}
				goto IL_25bf;
			case 266:
				array4[14] = (byte)num9;
				num3 = 139;
				goto IL_25bb;
			case 39:
				array5[14] = (byte)num10;
				num = 177;
				goto IL_25bf;
			case 417:
				num10 = 232 - 77;
				num3 = 69;
				goto IL_25bb;
			case 394:
				array4[11] = (byte)num9;
				num = 312;
				if (false)
				{
					goto case 94;
				}
				goto IL_25bf;
			case 94:
				num14 = 0u;
				num3 = 126;
				goto IL_25bb;
			case 313:
				array5[13] = (byte)num10;
				num = 421;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 136;
				}
				goto IL_25bf;
			case 136:
				array[13] = array6[6];
				num3 = 192;
				goto IL_25bb;
			case 404:
				num9 = 173 + 40;
				num6 = 357;
				continue;
			case 342:
				num10 = 125 - 41;
				num3 = 278;
				goto IL_25bb;
			case 114:
				array5[3] = (byte)num10;
				num6 = 104;
				continue;
			case 129:
				if (num7 > 0)
				{
					num = 67;
					if (1 == 0)
					{
						goto case 193;
					}
					goto IL_25bf;
				}
				goto case 320;
			case 193:
				num9 = 146 - 48;
				num = 324;
				if (1 == 0)
				{
					goto case 31;
				}
				goto IL_25bf;
			case 31:
				array4[7] = (byte)num9;
				num = 172;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 379;
				}
				goto IL_25bf;
			case 379:
				cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				num3 = 390;
				goto IL_25bb;
			case 261:
				if (num7 <= 0)
				{
					goto IL_1407;
				}
				num = 175;
				if (false)
				{
					goto case 91;
				}
				goto IL_25bf;
			case 91:
				array4[8] = (byte)num9;
				num = 265;
				if (false)
				{
					goto case 101;
				}
				goto IL_25bf;
			case 101:
				array5[12] = 113;
				num = 228;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 379;
				}
				goto IL_25bf;
			case 208:
				array5[4] = (byte)num10;
				num3 = 137;
				goto IL_25bb;
			case 290:
				array4[13] = 164;
				num6 = 17;
				continue;
			case 251:
				array4[23] = (byte)num9;
				num6 = 51;
				continue;
			case 367:
				array5[11] = (byte)num10;
				num = 156;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 21;
				}
				goto IL_25bf;
			case 21:
				array4[31] = (byte)num9;
				num3 = 58;
				goto IL_25bb;
			case 395:
				array4[7] = (byte)num9;
				num3 = 117;
				goto IL_25bb;
			case 224:
				array4[4] = (byte)num9;
				num = 105;
				if (false)
				{
					goto case 116;
				}
				goto IL_25bf;
			case 116:
				array5[11] = (byte)num10;
				num6 = 12;
				continue;
			case 386:
				array4[2] = 65;
				num = 310;
				goto IL_25bf;
			case 173:
				num9 = 114 + 97;
				num3 = 95;
				goto IL_25bb;
			case 89:
				array[9] = array6[4];
				num3 = 130;
				goto IL_25bb;
			case 371:
				array4[27] = 180;
				num6 = 419;
				continue;
			case 315:
				array4[3] = 102;
				num = 407;
				goto IL_25bf;
			case 139:
				array4[15] = 95;
				num = 214;
				goto IL_25bf;
			case 246:
				array4[16] = (byte)num9;
				num = 62;
				if (false)
				{
					goto case 174;
				}
				goto IL_25bf;
			case 174:
				array[1] = array6[0];
				num6 = 240;
				continue;
			case 229:
				array4[6] = (byte)num9;
				num = 98;
				if (false)
				{
					goto case 41;
				}
				goto IL_25bf;
			case 41:
				num11 = 0u;
				num6 = 85;
				continue;
			case 372:
				Xff8hveP4qWpIABMBG(QvbRWIgCKS2JRvenlc(binaryReader), 0L);
				num = 362;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 397;
			case 4:
				array5[2] = (byte)num10;
				num6 = 23;
				continue;
			case 128:
				num12 = (uint)(num24 * 4);
				num = 127;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 256;
				}
				goto IL_25bf;
			case 206:
				array5[5] = 152;
				num3 = 217;
				goto IL_25bb;
			case 239:
				num5++;
				num = 158;
				if (1 == 0)
				{
					goto case 179;
				}
				goto IL_25bf;
			case 179:
				ims6471BnZ9Zt4oa0K(memoryStream);
				num3 = 97;
				goto IL_25bb;
			case 316:
				num10 = 169 + 81;
				num3 = 120;
				goto IL_25bb;
			case 409:
				array4[4] = 88;
				num6 = 226;
				continue;
			case 151:
				array4[18] = (byte)num9;
				num = 173;
				if (false)
				{
					goto case 295;
				}
				goto IL_25bf;
			case 295:
				num9 = 71 + 30;
				num6 = 307;
				continue;
			case 165:
				array4[24] = 94;
				num6 = 375;
				continue;
			case 149:
				num10 = 241 - 80;
				num = 124;
				goto IL_25bf;
			case 118:
			case 378:
				array4[16] = (byte)num9;
				num = 209;
				goto IL_25bf;
			case 353:
				array5[9] = (byte)num10;
				num = 242;
				goto IL_25bf;
			case 329:
				array5[7] = (byte)num10;
				num = 72;
				goto IL_25bf;
			case 147:
				num10 = 99 + 92;
				num = 237;
				if (false)
				{
					goto case 133;
				}
				goto IL_25bf;
			case 133:
				array = array5;
				num3 = 260;
				goto IL_25bb;
			case 202:
				array5[3] = 86;
				num3 = 65;
				goto IL_25bb;
			case 121:
				PHyNCscJB2 = (byte[])d2a80b8hOnS6YNb2vM(memoryStream);
				num3 = 179;
				goto IL_25bb;
			case 408:
				array4[5] = (byte)num9;
				num6 = 247;
				continue;
			case 144:
				num10 = 152 - 50;
				num = 270;
				goto IL_25bf;
			case 276:
				array4[12] = 170;
				num6 = 211;
				continue;
			case 90:
				array5[13] = (byte)num10;
				num = 338;
				if (false)
				{
					goto case 430;
				}
				goto IL_25bf;
			case 430:
				if (P_0 != -1)
				{
					goto case 186;
				}
				num = 125;
				goto IL_25bf;
			case 234:
				array4[20] = 53;
				num6 = 52;
				continue;
			case 130:
				array[11] = array6[5];
				num = 136;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 93;
				}
				goto IL_25bf;
			case 50:
			case 163:
				goto IL_1cd6;
			case 232:
				num10 = 133 - 44;
				num3 = 329;
				goto IL_25bb;
			case 123:
				num2++;
				num6 = 50;
				continue;
			case 259:
				num10 = 52 + 97;
				num3 = 169;
				goto IL_25bb;
			case 198:
				num12 = (uint)num15;
				num6 = 16;
				continue;
			case 199:
				array5[15] = 199;
				num6 = 135;
				continue;
			case 350:
				array4[31] = 104;
				num3 = 60;
				goto IL_25bb;
			case 359:
				num9 = 147 - 49;
				num = 246;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 179;
				}
				goto IL_25bf;
			case 362:
				array3 = (byte[])QPm2ZOC70WE2f67bvA(binaryReader, (int)UZZBnmPsHsBpf8bQXW(QvbRWIgCKS2JRvenlc(binaryReader)));
				num = 82;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 48;
				}
				goto IL_25bf;
			case 48:
				array5[3] = (byte)num10;
				num = 257;
				if (1 == 0)
				{
					goto case 135;
				}
				goto IL_25bf;
			case 135:
				num10 = 77 + 90;
				num = 403;
				if (1 == 0)
				{
					goto case 319;
				}
				goto IL_25bf;
			case 319:
				num9 = 242 - 80;
				num6 = 113;
				continue;
			case 40:
				array5[6] = 154;
				num = 366;
				goto IL_25bf;
			case 181:
				array7[num15 + 3] = (byte)((num16 & 0xFF000000u) >> 24);
				num3 = 122;
				goto IL_25bb;
			case 373:
				array4[8] = (byte)num9;
				num6 = 348;
				continue;
			case 177:
				num10 = 117 + 115;
				num = 11;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 362;
				}
				goto IL_25bf;
			case 336:
				num10 = 140 + 97;
				num3 = 382;
				goto IL_25bb;
			case 194:
				array4[21] = (byte)num9;
				num3 = 96;
				goto IL_25bb;
			case 324:
				array4[22] = (byte)num9;
				num = 195;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 309;
				}
				goto IL_25bf;
			case 309:
				num9 = 145 + 21;
				num3 = 10;
				goto IL_25bb;
			case 407:
				array4[3] = 166;
				num = 309;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 178;
				}
				goto IL_25bf;
			case 178:
				array7[num15 + 1] = (byte)((num16 & 0xFF00) >> 8);
				num3 = 29;
				goto IL_25bb;
			case 402:
				num9 = 21 + 105;
				num6 = 317;
				continue;
			case 1:
				array4[22] = (byte)num9;
				num3 = 400;
				goto IL_25bb;
			case 93:
				num10 = 72 + 20;
				num6 = 422;
				continue;
			case 171:
				array4[21] = (byte)num9;
				num6 = 119;
				continue;
			case 96:
				array4[21] = 185;
				num = 193;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 279;
				}
				goto IL_25bf;
			case 357:
				array4[22] = (byte)num9;
				num = 427;
				goto IL_25bf;
			case 321:
				array4[13] = (byte)num9;
				num6 = 170;
				continue;
			case 62:
				array4[16] = 113;
				num = 161;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 216;
				}
				goto IL_25bf;
			case 216:
				num9 = 48 + 0;
				num = 56;
				if (false)
				{
					goto case 37;
				}
				goto IL_25bf;
			case 37:
				array5[2] = (byte)num10;
				num = 344;
				if (1 == 0)
				{
					goto case 233;
				}
				goto IL_25bf;
			case 233:
				array4[28] = 92;
				num = 131;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 379;
				}
				goto IL_25bf;
			case 108:
				num9 = 105 + 71;
				num3 = 395;
				goto IL_25bb;
			case 411:
				array4[2] = 95;
				num = 132;
				if (1 == 0)
				{
					goto case 423;
				}
				goto IL_25bf;
			case 423:
				array5[1] = (byte)num10;
				num6 = 428;
				continue;
			case 182:
			case 255:
				if (num19 >= num7)
				{
					num6 = 415;
					continue;
				}
				if (num19 <= 0)
				{
					goto case 109;
				}
				num = 274;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 201;
			case 241:
				array5[10] = (byte)num10;
				num6 = 431;
				continue;
			case 420:
				num9 = 32 + 31;
				num6 = 267;
				continue;
			case 385:
				array4[10] = (byte)num9;
				num6 = 254;
				continue;
			case 226:
				num9 = 111 + 58;
				num3 = 224;
				goto IL_25bb;
			case 74:
				array4[2] = (byte)num9;
				num6 = 70;
				continue;
			case 73:
				array4[26] = (byte)num9;
				num = 323;
				if (1 == 0)
				{
					goto case 358;
				}
				goto IL_25bf;
			case 358:
				array5[1] = (byte)num10;
				num = 110;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 373;
				}
				goto IL_25bf;
			case 11:
				array5[14] = (byte)num10;
				num3 = 144;
				goto IL_25bb;
			case 346:
				num9 = 113 + 23;
				num3 = 251;
				goto IL_25bb;
			case 322:
				array5[0] = (byte)num10;
				num = 150;
				if (false)
				{
					goto case 22;
				}
				goto IL_25bf;
			case 22:
				array[5] = array6[2];
				num = 340;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 225;
				}
				goto IL_25bf;
			case 225:
				array4 = new byte[32];
				num3 = 191;
				goto IL_25bb;
			case 334:
				array5[12] = (byte)num10;
				num3 = 406;
				goto IL_25bb;
			case 366:
				array5[6] = 135;
				num6 = 316;
				continue;
			case 355:
				array4[12] = 208;
				num = 190;
				if (false)
				{
					goto case 427;
				}
				goto IL_25bf;
			case 427:
				array4[23] = 120;
				num3 = 32;
				goto IL_25bb;
			case 84:
				array4[3] = 164;
				num3 = 146;
				goto IL_25bb;
			case 412:
				num9 = 134 - 44;
				num3 = 77;
				goto IL_25bb;
			case 27:
				array5[10] = 107;
				num = 417;
				goto IL_25bf;
			case 308:
				array4[31] = 162;
				num3 = 350;
				goto IL_25bb;
			case 111:
				array5[1] = (byte)num10;
				num3 = 256;
				goto IL_25bb;
			case 100:
				num9 = 243 - 81;
				num = 343;
				if (1 == 0)
				{
					goto case 16;
				}
				goto IL_25bf;
			case 16:
				num4 = (uint)((array3[num12 + 3] << 24) | (array3[num12 + 2] << 16) | (array3[num12 + 1] << 8) | array3[num12]);
				num = 30;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 357;
				}
				goto IL_25bf;
			case 280:
				num9 = 144 - 48;
				num = 47;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 215;
				}
				goto IL_25bf;
			case 53:
				num10 = 141 - 47;
				num = 313;
				if (1 == 0)
				{
					goto case 339;
				}
				goto IL_25bf;
			case 339:
				array4[24] = (byte)num9;
				num3 = 245;
				goto IL_25bb;
			case 235:
				num9 = 171 - 57;
				num6 = 250;
				continue;
			case 285:
				num5 = 0;
				num = 227;
				if (1 == 0)
				{
					goto case 82;
				}
				goto IL_25bf;
			case 82:
				rZIkyQcl648SqWBHbs(binaryReader);
				num6 = 225;
				continue;
			case 343:
				array4[22] = (byte)num9;
				num3 = 404;
				goto IL_25bb;
			case 323:
				num9 = 248 - 82;
				num = 262;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 280;
				}
				goto IL_25bf;
			case 274:
				num20 <<= 8;
				num3 = 252;
				goto IL_25bb;
			case 410:
				array4[12] = (byte)num9;
				num6 = 347;
				continue;
			case 57:
				if (array6 != null)
				{
					num6 = 26;
					continue;
				}
				goto case 3;
			case 340:
				array[7] = array6[3];
				num6 = 89;
				continue;
			case 293:
				array4[6] = (byte)num9;
				num3 = 314;
				goto IL_25bb;
			case 145:
				array4[5] = 173;
				num = 115;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 15;
				}
				goto IL_25bf;
			case 15:
				array5[10] = (byte)num10;
				num = 49;
				goto IL_25bf;
			case 228:
				array5[12] = 122;
				num6 = 418;
				continue;
			case 154:
				array5[11] = 114;
				num6 = 147;
				continue;
			case 230:
				array4[11] = 106;
				num3 = 361;
				goto IL_25bb;
			case 164:
				num9 = 155 - 51;
				goto case 330;
			default:
				num6 = 330;
				continue;
			case 270:
				array5[15] = (byte)num10;
				num6 = 199;
				continue;
			case 335:
				array5[8] = 146;
				num6 = 287;
				continue;
			case 265:
				num9 = 31 + 112;
				num = 373;
				goto IL_25bf;
			case 320:
				num12 = 0u;
				num6 = 19;
				continue;
			case 269:
				array4[19] = 77;
				num = 341;
				goto IL_25bf;
			case 146:
				array4[3] = 82;
				num = 315;
				if (true)
				{
					goto IL_25bf;
				}
				goto case 51;
			case 51:
				num9 = 78 + 96;
				num6 = 183;
				continue;
			case 200:
				array4[27] = 136;
				num = 248;
				goto IL_25bf;
			case 252:
				num18 += 8;
				num = 109;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 432;
			case 432:
				array4[16] = (byte)num9;
				num = 359;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 77;
				}
				goto IL_25bf;
			case 52:
				num9 = 143 - 47;
				num = 143;
				if (true)
				{
					goto IL_25bf;
				}
				goto case 85;
			case 85:
				num4 = 0u;
				num3 = 129;
				goto IL_25bb;
			case 236:
				array5[1] = (byte)num10;
				num = 205;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 293;
				}
				goto IL_25bf;
			case 184:
				array5[14] = (byte)num10;
				num3 = 342;
				goto IL_25bb;
			case 238:
				num9 = 107 + 84;
				num6 = 55;
				continue;
			case 300:
				num9 = 80 + 21;
				num3 = 397;
				goto IL_25bb;
			case 277:
				array4[4] = (byte)num9;
				num = 383;
				goto IL_25bf;
			case 272:
				array3 = PHyNCscJB2;
				num3 = 186;
				goto IL_25bb;
			case 387:
				array4[31] = 81;
				num6 = 155;
				continue;
			case 55:
				array4[25] = (byte)num9;
				num = 0;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 81;
			case 81:
				num9 = 130 - 43;
				num = 33;
				goto IL_25bf;
			case 65:
				array5[3] = 108;
				num6 = 24;
				continue;
			case 201:
				array4[8] = 127;
				num6 = 279;
				continue;
			case 399:
				num19++;
				num3 = 182;
				goto IL_25bb;
			case 14:
				array5[12] = (byte)num10;
				num3 = 370;
				goto IL_25bb;
			case 398:
				array5[2] = 116;
				num = 202;
				goto IL_25bf;
			case 406:
				num10 = 177 - 59;
				num = 368;
				if (true)
				{
					goto IL_25bf;
				}
				goto case 131;
			case 131:
				array4[29] = 88;
				num6 = 88;
				continue;
			case 83:
				array4[14] = (byte)num9;
				num3 = 352;
				goto IL_25bb;
			case 103:
				array4[19] = 150;
				num6 = 269;
				continue;
			case 140:
				num4 <<= 8;
				num = 176;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 183;
			case 183:
				array4[23] = (byte)num9;
				num = 393;
				goto IL_25bf;
			case 351:
				num18 = 0;
				num = 306;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 70;
			case 70:
				array4[2] = 109;
				num = 411;
				goto IL_25bf;
			case 307:
				array4[28] = (byte)num9;
				num6 = 233;
				continue;
			case 98:
				array4[6] = 86;
				num = 87;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 20;
			case 20:
				array4[25] = (byte)num9;
				num6 = 420;
				continue;
			case 24:
				num10 = 176 - 58;
				num = 114;
				goto IL_25bf;
			case 311:
				array4[5] = (byte)num9;
				num3 = 384;
				goto IL_25bb;
			case 88:
				array4[29] = 44;
				num6 = 212;
				continue;
			case 197:
				array4[24] = 165;
				num = 165;
				if (!CNkrhiQfMiZYlmPXym())
				{
					goto IL_25bf;
				}
				goto case 243;
			case 304:
				array5[4] = (byte)num10;
				num3 = 206;
				goto IL_25bb;
			case 377:
				if (num7 <= 0)
				{
					goto IL_1a16;
				}
				num = 189;
				goto IL_25bf;
			case 189:
				num17 = num14 ^ num4;
				num6 = 271;
				continue;
			case 188:
				gknLUVdUuVOXO2Nbjo(symmetricAlgorithm, CipherMode.CBC);
				num6 = 302;
				continue;
			case 263:
				num10 = 157 - 52;
				num = 15;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 242;
				}
				goto IL_25bf;
			case 220:
				array4[21] = 80;
				num6 = 280;
				continue;
			case 296:
				array4[9] = 168;
				num = 389;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 143;
			case 143:
				array4[20] = (byte)num9;
				num = 152;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 87;
			case 87:
				array4[6] = 75;
				num3 = 196;
				goto IL_25bb;
			case 168:
				num10 = 171 - 57;
				num6 = 116;
				continue;
			case 7:
				array7[num15] = (byte)(num16 & 0xFF);
				num = 178;
				if (true)
				{
					goto IL_25bf;
				}
				goto case 289;
			case 289:
				array5[1] = (byte)num10;
				num3 = 258;
				goto IL_25bb;
			case 422:
				array5[2] = (byte)num10;
				num6 = 78;
				continue;
			case 254:
				array4[10] = 113;
				num6 = 180;
				continue;
			case 47:
				array4[21] = (byte)num9;
				num6 = 6;
				continue;
			case 403:
				array5[15] = (byte)num10;
				num3 = 133;
				goto IL_25bb;
			case 6:
				num9 = 155 - 51;
				num3 = 171;
				goto IL_25bb;
			case 374:
				num10 = 92 + 19;
				num6 = 184;
				continue;
			case 237:
				array5[11] = (byte)num10;
				num = 168;
				goto IL_25bf;
			case 104:
				num10 = 169 - 49;
				num = 48;
				goto IL_25bf;
			case 26:
				if (array6.Length <= 0)
				{
					goto case 3;
				}
				num3 = 174;
				goto IL_25bb;
			case 119:
				num9 = 242 - 80;
				num = 194;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 59;
				}
				goto IL_25bf;
			case 195:
				array4[22] = 139;
				num = 61;
				goto IL_25bf;
			case 156:
				num10 = 46 + 104;
				num6 = 354;
				continue;
			case 297:
				num9 = 70 + 91;
				num6 = 388;
				continue;
			case 150:
				array5[0] = 95;
				num = 157;
				goto IL_25bf;
			case 354:
				array5[12] = (byte)num10;
				num3 = 101;
				goto IL_25bb;
			case 275:
			case 328:
				goto IL_343e;
			case 327:
				array5[14] = (byte)num10;
				num6 = 273;
				continue;
			case 332:
				array4[7] = (byte)num9;
				num6 = 424;
				continue;
			case 244:
				num9 = 178 - 59;
				num = 229;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 221;
			case 221:
				array4[21] = 145;
				num3 = 220;
				goto IL_25bb;
			case 312:
				num9 = 161 - 67;
				num6 = 391;
				continue;
			case 117:
				num9 = 226 - 75;
				num = 31;
				if (0 == 0)
				{
					goto IL_25bf;
				}
				goto case 115;
			case 115:
				num9 = 119 + 82;
				num = 311;
				if (!CNkrhiQfMiZYlmPXym())
				{
					goto IL_25bf;
				}
				goto case 8;
			case 8:
				array4[11] = 132;
				num6 = 230;
				continue;
			case 243:
				array4[10] = (byte)num9;
				num3 = 8;
				goto IL_25bb;
			case 257:
				num10 = 146 - 48;
				num3 = 288;
				goto IL_25bb;
			case 433:
				array4[4] = (byte)num9;
				num6 = 42;
				continue;
			case 283:
				num10 = 148 - 49;
				num6 = 208;
				continue;
			case 18:
				num9 = 99 + 39;
				num = 151;
				goto IL_25bf;
			case 314:
				num9 = 191 - 63;
				num6 = 332;
				continue;
			case 134:
				num14 += num11;
				num3 = 285;
				goto IL_25bb;
			case 160:
				PHyNCscJB2 = array7;
				num6 = 38;
				continue;
			case 397:
				array4[25] = (byte)num9;
				num3 = 349;
				goto IL_25bb;
			case 155:
				array4[31] = 146;
				num = 308;
				goto IL_25bf;
			case 92:
				array6 = (byte[])ERR31lw7WrrSeFeGTc(vcyGIjLwXIZplk30g8(GsfNf4Ks2U));
				num3 = 57;
				goto IL_25bb;
			case 196:
				num9 = 172 + 57;
				num6 = 293;
				continue;
			case 97:
				ims6471BnZ9Zt4oa0K(cryptoStream);
				num3 = 272;
				goto IL_25bb;
			case 159:
				num10 = 34 + 26;
				num = 423;
				if (Te7kbvFWM4B90oXyKx())
				{
					goto IL_25bf;
				}
				goto case 98;
			case 122:
			case 415:
				num13++;
				num = 275;
				if (!CNkrhiQfMiZYlmPXym())
				{
					goto IL_25bf;
				}
				goto case 69;
			case 69:
				array5[10] = (byte)num10;
				num6 = 263;
				continue;
			case 72:
				array5[7] = 212;
				num6 = 335;
				continue;
			case 127:
				num11 = (uint)((array2[num12 + 3] << 24) | (array2[num12 + 2] << 16) | (array2[num12 + 1] << 8) | array2[num12]);
				num6 = 148;
				continue;
			case 264:
				num9 = 78 + 32;
				num = 73;
				if (!Te7kbvFWM4B90oXyKx())
				{
					goto case 138;
				}
				goto IL_25bf;
			case 384:
				num9 = 176 - 58;
				num = 363;
				goto IL_25bf;
			case 291:
				num9 = 159 - 53;
				num = 432;
				if (true)
				{
					goto IL_25bf;
				}
				goto case 95;
			case 95:
				array4[18] = (byte)num9;
				num = 103;
				if (CNkrhiQfMiZYlmPXym())
				{
					goto case 1;
				}
				goto IL_25bf;
			case 86:
				array4[1] = 116;
				num = 292;
				goto IL_25bf;
			case 429:
				array4[28] = (byte)num9;
				num3 = 295;
				goto IL_25bb;
			case 61:
				num9 = 165 - 55;
				num6 = 1;
				continue;
			case 137:
				array5[4] = 120;
				num3 = 215;
				goto IL_25bb;
			case 376:
				array5[0] = (byte)num10;
				num = 64;
				goto IL_25bf;
			case 110:
				num10 = 197 - 65;
				num3 = 111;
				goto IL_25bb;
			case 370:
				num10 = 195 - 65;
				num6 = 13;
				continue;
			case 414:
				array4[23] = 92;
				num = 346;
				goto IL_25bf;
			case 161:
				array4[16] = 159;
				num6 = 319;
				continue;
			case 382:
				array5[5] = (byte)num10;
				num3 = 40;
				goto IL_25bb;
			case 361:
				array4[11] = 174;
				num6 = 435;
				continue;
			case 416:
				num9 = 15 + 63;
				num3 = 408;
				goto IL_25bb;
			case 305:
				array4[0] = 189;
				num6 = 425;
				continue;
			case 436:
				try
				{
					return (string)gu1g3m0uGhnahKLn6V(N5B7xMRFKNklG9bihT(), PHyNCscJB2, P_0 + 4, num8);
				}
				catch
				{
				}
				return "";
			case 125:
				symmetricAlgorithm = (SymmetricAlgorithm)mDlfSLYpoEbNooKcJ0();
				num6 = 188;
				continue;
			case 204:
				{
					memoryStream = new MemoryStream();
					num6 = 379;
					continue;
				}
				IL_1a16:
				num16 = num14 ^ num4;
				num = 7;
				if (1 == 0)
				{
					goto case 128;
				}
				goto IL_25bf;
				IL_1407:
				num14 += num11;
				num3 = 198;
				goto IL_25bb;
			}
			break;
			IL_343e:
			if (num13 < num23)
			{
				num24 = num13 % num21;
				num6 = 5;
				continue;
			}
			num3 = 160;
			goto IL_25bb;
			IL_00df:
			array[3] = array6[1];
			num3 = 22;
			goto IL_25bb;
		}
		goto IL_0021;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
	internal static string tTENLof8FG(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int EChNXkyfgL()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void hTwNcqm6Rd()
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
	private static Delegate RxZNspW9nH(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object z58NPMy2H9(object P_0)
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
	[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
	private static byte[] wvNNtJMmYy(string P_0)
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
	[o54DLTYcOeH0IpiVMf(typeof(o54DLTYcOeH0IpiVMf.LvjnQJqkAd9ZFTCW4M<object>[]))]
	private static byte[] zd6NoVsOWq(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = j1KN0Q9FLs();
		symmetricAlgorithm.Key = new byte[32]
		{
			79, 56, 228, 14, 122, 59, 125, 197, 139, 128,
			26, 58, 93, 222, 52, 113, 75, 140, 132, 154,
			75, 138, 52, 167, 80, 39, 224, 57, 149, 245,
			12, 106
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			191, 122, 181, 80, 61, 3, 113, 23, 24, 167,
			31, 214, 89, 11, 151, 244
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] X1MNuyJSQr()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] rcxNKCYecj()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] pduNh6D3JR()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] nBbNa9PAJQ()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] YWEN2q97BA()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] MyCN8I22UI()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] kXjNZU6NMD()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] LsRNEe5Ijd()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] Y0KNSUTT8p()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] tbHNJeL36e()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public iXROjZg53WhYo6Evl1()
	{
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object bYhvNImJDimNQCEsoL(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object QvbRWIgCKS2JRvenlc(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Xff8hveP4qWpIABMBG(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long UZZBnmPsHsBpf8bQXW(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object QPm2ZOC70WE2f67bvA(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void rZIkyQcl648SqWBHbs(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void YZuAAUqsTHHZV8FN99(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object vcyGIjLwXIZplk30g8(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ERR31lw7WrrSeFeGTc(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object mDlfSLYpoEbNooKcJ0()
	{
		return j1KN0Q9FLs();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void gknLUVdUuVOXO2Nbjo(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object BY0n2ruIVHNVA1PNY9(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void xo4YVRKo4X0WmLB7uQ(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void dSErH0ilFV7Memc8Bq(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object d2a80b8hOnS6YNb2vM(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ims6471BnZ9Zt4oa0K(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int CObWoxhSuU3rtRQYpb(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object N5B7xMRFKNklG9bihT()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object gu1g3m0uGhnahKLn6V(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool Te7kbvFWM4B90oXyKx()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool CNkrhiQfMiZYlmPXym()
	{
		return false;
	}
}
