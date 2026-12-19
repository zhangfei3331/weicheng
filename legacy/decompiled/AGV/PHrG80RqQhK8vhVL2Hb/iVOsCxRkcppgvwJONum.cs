using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using BfdOmhNvsFIckYxyvoL;
using DeCkYJN6ITre9bbJ8mL;
using License;
using Microsoft.Win32;
using aR3nbf8dQp2feLmk31;
using hNVhfoNY7cpAMwaF6Si;
using iRHJGdR9sLB3UhhojZu;

namespace PHrG80RqQhK8vhVL2Hb;

internal class iVOsCxRkcppgvwJONum : LicenseProvider
{
	internal sealed class DAKmAlRlmGCl6NekJdt
	{
		private uint BkFdrlKAj0;

		private uint kYhdohSSb1;

		private uint h4idDtoSqC;

		private uint emhd4JmmZ0;

		private uint fZVdh7WMMP;

		private int J6UdWdFDj9;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public DAKmAlRlmGCl6NekJdt()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			J6UdWdFDj9 = 32;
			base._002Ector();
			m8ld2AxuOR(Environment.TickCount);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public DAKmAlRlmGCl6NekJdt(int P_0)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			J6UdWdFDj9 = 32;
			base._002Ector();
			m8ld2AxuOR(P_0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void m8ld2AxuOR(int P_0)
		{
			BkFdrlKAj0 = (uint)P_0;
			kYhdohSSb1 = 842502087u;
			h4idDtoSqC = 3579807591u;
			emhd4JmmZ0 = 273326509u;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public uint flCdPwgnar()
		{
			uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
			BkFdrlKAj0 = kYhdohSSb1;
			kYhdohSSb1 = h4idDtoSqC;
			h4idDtoSqC = emhd4JmmZ0;
			return emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int RPOd9ycNSv()
		{
			uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
			BkFdrlKAj0 = kYhdohSSb1;
			kYhdohSSb1 = h4idDtoSqC;
			h4idDtoSqC = emhd4JmmZ0;
			return (int)(0x7FFFFFFF & (emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8))));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int HAKdXDwAmn(int P_0)
		{
			if (P_0 < 0)
			{
				throw new ArgumentOutOfRangeException("upperBound", P_0, "upperBound must be >=0");
			}
			uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
			BkFdrlKAj0 = kYhdohSSb1;
			kYhdohSSb1 = h4idDtoSqC;
			h4idDtoSqC = emhd4JmmZ0;
			return (int)(4.656612873077393E-10 * (double)(int)(0x7FFFFFFF & (emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8)))) * (double)P_0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int AFUd63cRn3(int P_0, int P_1)
		{
			if (P_0 > P_1)
			{
				throw new ArgumentOutOfRangeException("upperBound", P_1, "upperBound must be >=lowerBound");
			}
			uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
			BkFdrlKAj0 = kYhdohSSb1;
			kYhdohSSb1 = h4idDtoSqC;
			h4idDtoSqC = emhd4JmmZ0;
			int num2 = P_1 - P_0;
			if (num2 < 0)
			{
				return P_0 + (int)(2.3283064365386963E-10 * (double)(emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8))) * (double)((long)P_1 - (long)P_0));
			}
			return P_0 + (int)(4.656612873077393E-10 * (double)(int)(0x7FFFFFFF & (emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8)))) * (double)num2);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public double XyHdLle96d()
		{
			uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
			BkFdrlKAj0 = kYhdohSSb1;
			kYhdohSSb1 = h4idDtoSqC;
			h4idDtoSqC = emhd4JmmZ0;
			return 4.656612873077393E-10 * (double)(int)(0x7FFFFFFF & (emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8))));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void WIXdxVivNo(byte[] P_0)
		{
			uint num = BkFdrlKAj0;
			uint num2 = kYhdohSSb1;
			uint num3 = h4idDtoSqC;
			uint num4 = emhd4JmmZ0;
			int num5 = 0;
			while (num5 < P_0.Length - 3)
			{
				uint num6 = num ^ (num << 11);
				num = num2;
				num2 = num3;
				num3 = num4;
				num4 = num4 ^ (num4 >> 19) ^ (num6 ^ (num6 >> 8));
				P_0[num5++] = (byte)(num4 & 0xFF);
				P_0[num5++] = (byte)((num4 & 0xFF00) >> 8);
				P_0[num5++] = (byte)((num4 & 0xFF0000) >> 16);
				P_0[num5++] = (byte)((num4 & 0xFF000000u) >> 24);
			}
			if (num5 < P_0.Length)
			{
				uint num6 = num ^ (num << 11);
				num = num2;
				num2 = num3;
				num3 = num4;
				num4 = num4 ^ (num4 >> 19) ^ (num6 ^ (num6 >> 8));
				P_0[num5++] = (byte)(num4 & 0xFF);
				if (num5 < P_0.Length)
				{
					P_0[num5++] = (byte)((num4 & 0xFF00) >> 8);
					if (num5 < P_0.Length)
					{
						P_0[num5++] = (byte)((num4 & 0xFF0000) >> 16);
						if (num5 < P_0.Length)
						{
							P_0[num5] = (byte)((num4 & 0xFF000000u) >> 24);
						}
					}
				}
			}
			BkFdrlKAj0 = num;
			kYhdohSSb1 = num2;
			h4idDtoSqC = num3;
			emhd4JmmZ0 = num4;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool P0Md0mIPQi()
		{
			if (J6UdWdFDj9 == 32)
			{
				uint num = BkFdrlKAj0 ^ (BkFdrlKAj0 << 11);
				BkFdrlKAj0 = kYhdohSSb1;
				kYhdohSSb1 = h4idDtoSqC;
				h4idDtoSqC = emhd4JmmZ0;
				fZVdh7WMMP = (emhd4JmmZ0 = emhd4JmmZ0 ^ (emhd4JmmZ0 >> 19) ^ (num ^ (num >> 8)));
				J6UdWdFDj9 = 1;
				return (fZVdh7WMMP & 1) == 1;
			}
			J6UdWdFDj9++;
			return ((fZVdh7WMMP >>= 1) & 1) == 1;
		}
	}

	[LicenseProvider(typeof(iVOsCxRkcppgvwJONum))]
	private class BfgwQ7R5sBjKQpwUSLH
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void xS6dYsxNkw()
		{
			LicenseManager.Validate(typeof(iVOsCxRkcppgvwJONum));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public BfgwQ7R5sBjKQpwUSLH()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class yjrdOSRJFE7MUYlprgs : System.ComponentModel.License
	{
		private object ox1dg6lvNV;

		private string igjdfnCorm;

		public override string LicenseKey
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				return igjdfnCorm;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public yjrdOSRJFE7MUYlprgs(object P_0, string P_1)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			ox1dg6lvNV = P_0;
			igjdfnCorm = P_1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override void Dispose()
		{
		}
	}

	private class CQDbE7R2InRecMGbvnf
	{
		internal static Timer esqdpnUFet;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CQDbE7R2InRecMGbvnf()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			esqdpnUFet = new Timer(K8TdarkpXQ, null, 90000, 30000);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void K8TdarkpXQ(object P_0)
		{
			esqdpnUFet.Dispose();
			try
			{
				Eg6nnTmVUE(EqNn7Xb8IQ(), 1);
			}
			catch
			{
			}
		}
	}

	internal static RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX KGeZ7JjGUf;

	private Timer JxPZZ1iRiF;

	private Timer SxSZdfiAVI;

	private Type oMFZIFiToV;

	private RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX vBgZzw5HBg;

	private static int NGGdTn0sg9;

	private static int SkJdUn89rC;

	private static int FN6dAJOQIU;

	private static int pKxd863DTq;

	private static string iRAdiqXSMr;

	private static string ztRdtC0s4K;

	private static string aXpdNMyFyB;

	private static string KL0dRv8aMw;

	private static string L2CdecFYOM;

	private static string sVmdbYFmee;

	private static string ej4dHH73PQ;

	private static string xMJdj08gIZ;

	private static int bgBdBH5pxo;

	private static int HpjdwGF8GF;

	private static string wvrdy3ylTJ;

	private static DateTime uved3TZkvr;

	private static DateTime KrxdOjGkHP;

	private static bool S35dk3xL3Y;

	private static bool q4Ydq49pif;

	private static bool kRwdlN0qSx;

	private static CQDbE7R2InRecMGbvnf vtVd5w5gZP;

	private static byte[] YLndJEEIRK;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool facnmA6wsM(RegistryKey P_0, string P_1)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(P_1);
		LiBnQS0yRP(P_0, registryKey);
		registryKey.Close();
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LiBnQS0yRP(RegistryKey P_0, RegistryKey P_1)
	{
		string[] valueNames = P_0.GetValueNames();
		foreach (string name in valueNames)
		{
			object value = P_0.GetValue(name);
			P_1.SetValue(name, value);
		}
		string[] subKeyNames = P_0.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			RegistryKey registryKey = P_0.OpenSubKey(text, writable: false);
			RegistryKey registryKey2 = P_1.CreateSubKey(text);
			LiBnQS0yRP(registryKey, registryKey2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void eqOnGk0CYx(RegistryKey P_0, string P_1)
	{
		string text = "";
		string[] valueNames = P_0.GetValueNames();
		foreach (string text2 in valueNames)
		{
			string text3 = P_0.GetValue(text2).ToString();
			if (text.Length > 0)
			{
				text += "|";
			}
			text = text + text2 + "|" + text3;
		}
		RXUkhqNGvOkyhdNo2dh rXUkhqNGvOkyhdNo2dh = new RXUkhqNGvOkyhdNo2dh();
		rXUkhqNGvOkyhdNo2dh.SFACUYjIFs(text, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Rvmnvw3OdB(string P_0, string P_1)
	{
		RXUkhqNGvOkyhdNo2dh rXUkhqNGvOkyhdNo2dh = new RXUkhqNGvOkyhdNo2dh();
		string text = rXUkhqNGvOkyhdNo2dh.lv3CABgmrs(P_0);
		string[] array = text.Split(new char[1] { '|' });
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(P_1);
		for (int i = 0; i < array.Length / 2; i++)
		{
			registryKey.SetValue(array[i * 2], array[i * 2 + 1]);
		}
		registryKey.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override System.ComponentModel.License GetLicense(LicenseContext P_0, Type P_1, object P_2, bool P_3)
	{
		return i5jnMYEAW8(new byte[0]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal System.ComponentModel.License i5jnMYEAW8(byte[] P_0)
	{
		//IL_1baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b53: Unknown result type (might be due to invalid IL or missing references)
		int num = 14;
		int num53 = default(int);
		bool flag2 = default(bool);
		lSfgApatkdxsVcGcrktoFd lSfgApatkdxsVcGcrktoFd = default(lSfgApatkdxsVcGcrktoFd);
		RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX = default(RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX);
		int num43 = default(int);
		string text2 = default(string);
		string text3 = default(string);
		RegistryKey localMachine = default(RegistryKey);
		RegistryKey registryKey = default(RegistryKey);
		RegistryKey currentUser = default(RegistryKey);
		RegistryKey registryKey2 = default(RegistryKey);
		string text7 = default(string);
		RegistryKey registryKey3 = default(RegistryKey);
		RegistryKey currentUser2 = default(RegistryKey);
		string text9 = default(string);
		string[] array8 = default(string[]);
		RegistryKey registryKey9 = default(RegistryKey);
		RegistryKey registryKey15 = default(RegistryKey);
		string[] array10 = default(string[]);
		bool flag = default(bool);
		RegistryKey registryKey19 = default(RegistryKey);
		string[] array12 = default(string[]);
		string[] array14 = default(string[]);
		RegistryKey registryKey25 = default(RegistryKey);
		RegistryKey registryKey29 = default(RegistryKey);
		string[] array16 = default(string[]);
		string[] array18 = default(string[]);
		RegistryKey registryKey33 = default(RegistryKey);
		string text43 = default(string);
		string text44 = default(string);
		RegistryKey registryKey34 = default(RegistryKey);
		RegistryKey currentUser21 = default(RegistryKey);
		while (true)
		{
			int num104;
			switch (num)
			{
			case 10:
				if (S35dk3xL3Y)
				{
					num = 17;
					break;
				}
				goto case 1;
			case 8:
				num53 = 0;
				num104 = 13;
				if (false)
				{
					goto case 7;
				}
				goto IL_007a;
			case 7:
				if (flag2)
				{
					num = 10;
					break;
				}
				goto case 1;
			case 4:
			case 12:
				if (S35dk3xL3Y)
				{
					num104 = 6;
					goto IL_007a;
				}
				goto IL_01e1;
			default:
				num = 1;
				break;
			case 19:
			{
				bool flag4 = false;
				num104 = 21;
				goto IL_007a;
			}
			case 16:
				if (!flag2)
				{
					UxUZnbpqBs();
					num104 = (F7kZFdhVaI() ? 12 : 0);
					goto IL_007a;
				}
				goto IL_01e1;
			case 5:
			{
				int num22 = 0;
				num104 = 2;
				if (0 == 0)
				{
					goto IL_007a;
				}
				goto case 14;
			}
			case 14:
				try
				{
					dtfnZItRSq(_0020: true);
				}
				catch
				{
				}
				flag2 = false;
				num104 = 15;
				goto IL_007a;
			case 13:
			{
				int num21 = 0;
				num104 = 19;
				goto IL_007a;
			}
			case 11:
				lSfgApatkdxsVcGcrktoFd = null;
				num = 18;
				break;
			case 1:
				S35dk3xL3Y = true;
				num104 = 11;
				if (!UxUZnbpqBs())
				{
					goto IL_007a;
				}
				goto case 18;
			case 15:
				if (P_0.Length > 0)
				{
					num = 3;
					break;
				}
				goto case 16;
			case 2:
			{
				int num23 = 0;
				num104 = 20;
				goto IL_007a;
			}
			case 6:
				return new yjrdOSRJFE7MUYlprgs(this, "");
			case 3:
				flag2 = true;
				num = 16;
				break;
			case 18:
				try
				{
					lSfgApatkdxsVcGcrktoFd = new lSfgApatkdxsVcGcrktoFd();
				}
				catch
				{
				}
				cho5UFROF9sLAwOFtlX = null;
				num104 = 5;
				goto IL_007a;
			case 20:
				num43 = 0;
				num = 8;
				break;
			case 21:
				try
				{
					DateTime dateTime = new DateTime(lJfnzeFXiC().Year, lJfnzeFXiC().Month, lJfnzeFXiC().Day);
					oMFZIFiToV = mDv7T5S7Rv(typeof(rFohpatkdxsVcxLfJKhM7).TypeHandle);
					string text = (string)HAo7UE7j8C();
					if (T1c7AL1acx(wvrdy3ylTJ) > 0)
					{
						text = wvrdy3ylTJ;
					}
					wvrdy3ylTJ = text;
					new RXUkhqNGvOkyhdNo2dh();
					cho5UFROF9sLAwOFtlX = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
					BinaryReader binaryReader = new BinaryReader((Stream)QtA78VSLTq(mDv7T5S7Rv(typeof(ASV3aLNXXRSw82cauY0).TypeHandle).Assembly, "eYIZ98peeL8o0Yf9do.V7pbTPhdSQWnqd67Nm"));
					b1j7tbIys3(rjg7inCXDc(binaryReader), 0L);
					byte[] array = new byte[0];
					byte[] array2 = (byte[])nAJ7Rlfn71(binaryReader, (int)YhU7NyIBMK(rjg7inCXDc(binaryReader)));
					byte[] array3 = new byte[32];
					int num2 = 53 + 112;
					array3[0] = (byte)num2;
					num2 = 192 - 64;
					array3[0] = (byte)num2;
					array3[0] = 102;
					array3[1] = 82;
					array3[1] = 157;
					array3[1] = 115;
					array3[1] = 201;
					array3[2] = 176;
					array3[2] = 86;
					num2 = 220 - 73;
					array3[2] = (byte)num2;
					array3[2] = 30;
					array3[2] = 92;
					array3[2] = 90;
					num2 = 83 + 115;
					array3[3] = (byte)num2;
					num2 = 225 - 75;
					array3[3] = (byte)num2;
					array3[3] = 162;
					array3[3] = 117;
					num2 = 153 - 89;
					array3[3] = (byte)num2;
					num2 = 217 - 72;
					array3[4] = (byte)num2;
					num2 = 30 + 115;
					array3[4] = (byte)num2;
					array3[4] = 132;
					array3[4] = 22;
					num2 = 45 + 75;
					array3[5] = (byte)num2;
					num2 = 90 + 53;
					array3[5] = (byte)num2;
					num2 = 11 + 105;
					array3[5] = (byte)num2;
					num2 = 244 - 81;
					array3[5] = (byte)num2;
					num2 = 155 + 17;
					array3[5] = (byte)num2;
					num2 = 83 + 44;
					array3[6] = (byte)num2;
					num2 = 31 + 16;
					array3[6] = (byte)num2;
					num2 = 34 + 43;
					array3[6] = (byte)num2;
					num2 = 121 - 106;
					array3[6] = (byte)num2;
					num2 = 133 - 44;
					array3[7] = (byte)num2;
					array3[7] = 136;
					num2 = 159 - 53;
					array3[7] = (byte)num2;
					array3[7] = 96;
					num2 = 231 - 107;
					array3[7] = (byte)num2;
					array3[8] = 162;
					num2 = 196 - 65;
					array3[8] = (byte)num2;
					array3[8] = 29;
					num2 = 28 + 55;
					array3[8] = (byte)num2;
					num2 = 205 - 111;
					array3[8] = (byte)num2;
					array3[9] = 155;
					array3[9] = 112;
					array3[9] = 175;
					array3[9] = 181;
					array3[9] = 124;
					array3[9] = 61;
					num2 = 106 + 64;
					array3[10] = (byte)num2;
					array3[10] = 138;
					num2 = 222 - 74;
					array3[10] = (byte)num2;
					num2 = 23 + 80;
					array3[10] = (byte)num2;
					array3[10] = 97;
					num2 = 210 - 70;
					array3[11] = (byte)num2;
					array3[11] = 125;
					num2 = 76 + 55;
					array3[11] = (byte)num2;
					num2 = 192 - 64;
					array3[12] = (byte)num2;
					num2 = 206 - 68;
					array3[12] = (byte)num2;
					array3[12] = 12;
					array3[12] = 131;
					num2 = 196 + 32;
					array3[12] = (byte)num2;
					array3[13] = 154;
					array3[13] = 151;
					array3[13] = 164;
					num2 = 211 - 70;
					array3[14] = (byte)num2;
					array3[14] = 178;
					array3[14] = 184;
					num2 = 62 + 49;
					array3[14] = (byte)num2;
					array3[14] = 204;
					num2 = 134 + 117;
					array3[14] = (byte)num2;
					array3[15] = 206;
					array3[15] = 64;
					num2 = 65 + 72;
					array3[15] = (byte)num2;
					array3[16] = 117;
					num2 = 179 - 59;
					array3[16] = (byte)num2;
					num2 = 94 + 70;
					array3[16] = (byte)num2;
					num2 = 251 - 83;
					array3[16] = (byte)num2;
					num2 = 49 + 95;
					array3[16] = (byte)num2;
					array3[17] = 113;
					array3[17] = 67;
					array3[17] = 225;
					num2 = 173 - 57;
					array3[17] = (byte)num2;
					num2 = 66 + 120;
					array3[17] = (byte)num2;
					num2 = 173 - 105;
					array3[17] = (byte)num2;
					num2 = 155 - 51;
					array3[18] = (byte)num2;
					array3[18] = 86;
					num2 = 118 + 11;
					array3[18] = (byte)num2;
					num2 = 208 - 69;
					array3[19] = (byte)num2;
					num2 = 78 + 73;
					array3[19] = (byte)num2;
					array3[19] = 151;
					num2 = 29 + 109;
					array3[20] = (byte)num2;
					num2 = 80 + 11;
					array3[20] = (byte)num2;
					array3[20] = 149;
					num2 = 62 + 89;
					array3[20] = (byte)num2;
					array3[20] = 186;
					array3[21] = 166;
					array3[21] = 95;
					array3[21] = 224;
					array3[22] = 154;
					num2 = 19 + 69;
					array3[22] = (byte)num2;
					num2 = 26 + 111;
					array3[22] = (byte)num2;
					array3[23] = 96;
					num2 = 11 + 93;
					array3[23] = (byte)num2;
					array3[23] = 249;
					num2 = 186 - 62;
					array3[24] = (byte)num2;
					array3[24] = 101;
					array3[24] = 114;
					num2 = 242 - 80;
					array3[24] = (byte)num2;
					num2 = 166 + 40;
					array3[24] = (byte)num2;
					num2 = 199 - 66;
					array3[25] = (byte)num2;
					num2 = 179 - 59;
					array3[25] = (byte)num2;
					array3[25] = 96;
					array3[25] = 126;
					array3[25] = 101;
					num2 = 252 - 84;
					array3[26] = (byte)num2;
					array3[26] = 114;
					array3[26] = 88;
					array3[26] = 101;
					array3[26] = 171;
					num2 = 134 - 102;
					array3[26] = (byte)num2;
					array3[27] = 152;
					array3[27] = 157;
					array3[27] = 91;
					num2 = 199 - 66;
					array3[27] = (byte)num2;
					num2 = 88 + 116;
					array3[27] = (byte)num2;
					num2 = 101 + 118;
					array3[27] = (byte)num2;
					array3[28] = 52;
					array3[28] = 91;
					num2 = 236 - 78;
					array3[28] = (byte)num2;
					array3[28] = 102;
					num2 = 111 + 92;
					array3[28] = (byte)num2;
					array3[29] = 145;
					array3[29] = 36;
					num2 = 53 + 43;
					array3[29] = (byte)num2;
					num2 = 127 - 42;
					array3[29] = (byte)num2;
					num2 = 193 - 64;
					array3[29] = (byte)num2;
					num2 = 126 + 111;
					array3[29] = (byte)num2;
					array3[30] = 89;
					array3[30] = 190;
					num2 = 67 + 3;
					array3[30] = (byte)num2;
					array3[30] = 113;
					num2 = 101 + 6;
					array3[30] = (byte)num2;
					num2 = 116 - 79;
					array3[30] = (byte)num2;
					num2 = 223 - 74;
					array3[31] = (byte)num2;
					num2 = 218 - 72;
					array3[31] = (byte)num2;
					array3[31] = 110;
					array3[31] = 155;
					array3[31] = 152;
					array3[31] = 35;
					byte[] array4 = array3;
					byte[] array5 = new byte[16];
					int num3 = 113 + 53;
					array5[0] = (byte)num3;
					array5[0] = 70;
					num3 = 173 - 57;
					array5[0] = (byte)num3;
					array5[0] = 134;
					array5[0] = 79;
					int num4 = 112 + 100;
					array5[1] = (byte)num4;
					num4 = 209 - 69;
					array5[1] = (byte)num4;
					array5[1] = 147;
					num3 = 77 + 76;
					array5[1] = (byte)num3;
					num4 = 141 + 10;
					array5[1] = (byte)num4;
					array5[2] = 208;
					array5[2] = 164;
					array5[2] = 140;
					array5[3] = 164;
					num4 = 60 + 21;
					array5[3] = (byte)num4;
					array5[3] = 156;
					num4 = 0 + 25;
					array5[3] = (byte)num4;
					num4 = 113 - 12;
					array5[3] = (byte)num4;
					array5[4] = 112;
					array5[4] = 56;
					array5[4] = 161;
					num4 = 125 + 63;
					array5[4] = (byte)num4;
					array5[5] = 219;
					num3 = 206 - 68;
					array5[5] = (byte)num3;
					array5[5] = 165;
					array5[5] = 144;
					array5[5] = 242;
					num4 = 234 - 78;
					array5[6] = (byte)num4;
					array5[6] = 152;
					num4 = 40 + 24;
					array5[6] = (byte)num4;
					num4 = 149 + 69;
					array5[6] = (byte)num4;
					array5[7] = 123;
					array5[7] = 128;
					array5[7] = 113;
					array5[7] = 94;
					array5[7] = 135;
					array5[7] = 228;
					array5[8] = 151;
					array5[8] = 138;
					num4 = 235 - 78;
					array5[8] = (byte)num4;
					array5[8] = 4;
					num3 = 133 - 44;
					array5[9] = (byte)num3;
					num3 = 141 - 47;
					array5[9] = (byte)num3;
					num3 = 98 + 109;
					array5[9] = (byte)num3;
					array5[9] = 196;
					array5[9] = 135;
					array5[9] = 249;
					num3 = 14 + 53;
					array5[10] = (byte)num3;
					num4 = 39 + 80;
					array5[10] = (byte)num4;
					array5[10] = 106;
					num3 = 76 + 74;
					array5[10] = (byte)num3;
					num4 = 91 + 50;
					array5[10] = (byte)num4;
					num3 = 141 - 68;
					array5[10] = (byte)num3;
					array5[11] = 159;
					array5[11] = 171;
					array5[11] = 184;
					num4 = 204 - 68;
					array5[12] = (byte)num4;
					array5[12] = 114;
					array5[12] = 217;
					array5[13] = 156;
					num4 = 156 - 52;
					array5[13] = (byte)num4;
					array5[13] = 164;
					num4 = 13 + 77;
					array5[13] = (byte)num4;
					array5[13] = 21;
					num4 = 188 - 62;
					array5[14] = (byte)num4;
					array5[14] = 166;
					num4 = 167 - 55;
					array5[14] = (byte)num4;
					num4 = 108 - 85;
					array5[14] = (byte)num4;
					num3 = 43 + 52;
					array5[15] = (byte)num3;
					num3 = 243 - 81;
					array5[15] = (byte)num3;
					array5[15] = 250;
					byte[] array6 = array5;
					SymmetricAlgorithm symmetricAlgorithm = (SymmetricAlgorithm)nuD7eyqaAH();
					mbY7bWD9cS(symmetricAlgorithm, CipherMode.CBC);
					ICryptoTransform transform = (ICryptoTransform)eWp7HL0132(symmetricAlgorithm, array4, array6);
					MemoryStream memoryStream = new MemoryStream();
					CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
					GNu7jWNJ0s(cryptoStream, array2, 0, array2.Length);
					yPu7Brbijq(cryptoStream);
					array = (byte[])C7s7wnletP(memoryStream);
					JDY7ynAVQ6(memoryStream);
					JDY7ynAVQ6(cryptoStream);
					mVn73q7RVg(binaryReader);
					jgH7Omf3O2(cho5UFROF9sLAwOFtlX, array);
					try
					{
						int num5;
						if (T1c7AL1acx(cho5UFROF9sLAwOFtlX.pcLnybexTh) > 0)
						{
							num5 = 0;
							if (!UxUZnbpqBs())
							{
								goto IL_191b;
							}
							goto IL_194c;
						}
						oMFZIFiToV = mDv7T5S7Rv(typeof(rFohpatkdxsVcxLfJKhM7).TypeHandle);
						goto end_IL_18d2;
						IL_194c:
						oMFZIFiToV = mDv7T5S7Rv(typeof(rFohpatkdxsVcxLfJKhM7).TypeHandle);
						num5 = 5;
						goto IL_191b;
						IL_191b:
						while (true)
						{
							switch (num5)
							{
							case 1:
							case 4:
								if (x2I7l3a7Di(oMFZIFiToV, null))
								{
									break;
								}
								goto end_IL_191b;
							case 0:
								oMFZIFiToV = aA77qnkHmF(GJc7kpNn4G(this).Assembly, cho5UFROF9sLAwOFtlX.pcLnybexTh, _0020: false);
								UxUZnbpqBs();
								if (!F7kZFdhVaI())
								{
									num5 = 3;
									continue;
								}
								num5 = 4;
								if (0 == 0)
								{
									continue;
								}
								goto end_IL_191b;
							case 5:
								goto end_IL_191b;
							}
							goto IL_194c;
							continue;
							end_IL_191b:
							break;
						}
						end_IL_18d2:;
					}
					catch
					{
					}
					if (KGeZ7JjGUf != null && KGeZ7JjGUf.aaaFm8ZVvX != null && LHA754FQN3(KGeZ7JjGUf.aaaFm8ZVvX) != null)
					{
						am17J5p7SK(LHA754FQN3(KGeZ7JjGUf.aaaFm8ZVvX));
					}
					KGeZ7JjGUf = cho5UFROF9sLAwOFtlX;
					NGGdTn0sg9 = cho5UFROF9sLAwOFtlX.MXPneVeslw;
					SkJdUn89rC = cho5UFROF9sLAwOFtlX.NpnnbnL52a;
					FN6dAJOQIU = cho5UFROF9sLAwOFtlX.xewni3AUVU;
					if (KGeZ7JjGUf.hy9FU5376v)
					{
						try
						{
							if (!flag2)
							{
								SrT72wRgMO();
								yEd7PNXsYr();
							}
						}
						catch
						{
						}
					}
					if (cho5UFROF9sLAwOFtlX.Qi0SS84XGq)
					{
						try
						{
							int num6;
							int num7;
							if (!flag2)
							{
								GSJ79swJXF(lSfgApatkdxsVcGcrktoFd);
								F7kZFdhVaI();
								if (!UxUZnbpqBs())
								{
									num6 = 2;
									goto IL_1ab1;
								}
								num7 = 3;
								goto IL_1ab5;
							}
							goto end_IL_1a74;
							IL_1ab1:
							num7 = num6;
							goto IL_1ab5;
							IL_1ab5:
							switch (num7)
							{
							case 0:
							case 2:
								xMv7Xl2U7M(lSfgApatkdxsVcGcrktoFd);
								goto default;
							default:
								do
								{
									xMv7Xl2U7M(lSfgApatkdxsVcGcrktoFd.progressBar1);
									num6 = 4;
								}
								while (!F7kZFdhVaI());
								break;
							case 4:
								yEd7PNXsYr();
								goto end_IL_1a74;
							}
							goto IL_1ab1;
							end_IL_1a74:;
						}
						catch
						{
						}
					}
					try
					{
						if (!flag2 && cTT7xossBy(zw17LaM63W(l3n76Jli9i(HAo7UE7j8C()), "\\lkasedfjsedfuwemnbsfdcgwaeiu")))
						{
							B6v7DcUQBB(Ss57oaqwvP(C6Y70ISca9(), eGj7rMhIbw(cho5UFROF9sLAwOFtlX.A0eFvG9KEg)));
						}
					}
					catch
					{
					}
					if (!cho5UFROF9sLAwOFtlX.Dj8na2nsXt && !flag2)
					{
						try
						{
							if (cho5UFROF9sLAwOFtlX.Qi0SS84XGq)
							{
								try
								{
									if (!flag2)
									{
										VMm74BlGGO(lSfgApatkdxsVcGcrktoFd);
									}
								}
								catch
								{
								}
							}
							rFohpatkdxsVcxLfJKhM7 rFohpatkdxsVcxLfJKhM = new rFohpatkdxsVcxLfJKhM7();
							Q697hKkhwh(rFohpatkdxsVcxLfJKhM);
							if (cho5UFROF9sLAwOFtlX.Qi0SS84XGq)
							{
								try
								{
									int num8;
									int num9;
									if (!flag2)
									{
										GSJ79swJXF(lSfgApatkdxsVcGcrktoFd);
										_ = 0;
										if (F7kZFdhVaI())
										{
											num8 = 3;
											goto IL_1bfe;
										}
										num9 = 2;
										goto IL_1bfa;
									}
									goto end_IL_1bc1;
									IL_1bfe:
									switch (num8)
									{
									case 0:
									case 3:
										xMv7Xl2U7M(lSfgApatkdxsVcGcrktoFd);
										goto default;
									default:
										xMv7Xl2U7M(lSfgApatkdxsVcGcrktoFd.progressBar1);
										num9 = 4;
										if (true)
										{
											break;
										}
										goto case 4;
									case 4:
										yEd7PNXsYr();
										goto end_IL_1bc1;
									}
									goto IL_1bfa;
									IL_1bfa:
									num8 = num9;
									goto IL_1bfe;
									end_IL_1bc1:;
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					bool flag3 = false;
					bool flag4 = false;
					if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3 || cho5UFROF9sLAwOFtlX.foNFnqT7Qb || cho5UFROF9sLAwOFtlX.zXTnA19qm9 || !cho5UFROF9sLAwOFtlX.yHIFuxSHMY || cho5UFROF9sLAwOFtlX.D6VFayGWKR)
					{
						flag3 = true;
					}
					else
					{
						flag4 = true;
					}
					if (flag3)
					{
						try
						{
							if (!shK7YeJvp7(zw17LaM63W(FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData), "\\Isolated Storage")))
							{
								KcP7gv3PUB(zw17LaM63W(FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData), "\\Isolated Storage"));
							}
						}
						catch
						{
						}
						if (!flag2 || (flag2 && P_0.Length == 1))
						{
							try
							{
								flag4 = uULnSH6ufg(cho5UFROF9sLAwOFtlX);
							}
							catch
							{
							}
							ArrayList arrayList = new ArrayList();
							try
							{
								if (shK7YeJvp7(cpV7aDE4Ys(wiR7fORN8G())))
								{
									SHe7pevRQr(arrayList, cpV7aDE4Ys(wiR7fORN8G()));
								}
							}
							catch
							{
							}
							try
							{
								if (shK7YeJvp7(FPx7QnEPDe(W4D7mJJotn(wiR7fORN8G()))))
								{
									SHe7pevRQr(arrayList, FPx7QnEPDe(W4D7mJJotn(wiR7fORN8G())));
								}
							}
							catch
							{
							}
							try
							{
								if (jBX7GEUV7R(wiR7fORN8G(), "DataDirectory") != null)
								{
									UxUZnbpqBs();
									int num10;
									if (F7kZFdhVaI())
									{
										num10 = 2;
									}
									else
									{
										num10 = 3;
										if (!F7kZFdhVaI())
										{
											goto IL_1e48;
										}
									}
									int num11 = num10;
									while (true)
									{
										switch (num11)
										{
										default:
											if (shK7YeJvp7(text2))
											{
												goto IL_1de3;
											}
											goto end_IL_1e16;
										case 0:
										case 2:
											text2 = jBX7GEUV7R(wiR7fORN8G(), "DataDirectory").ToString();
											goto default;
										case 4:
											break;
										}
										goto IL_1e48;
										IL_1de3:
										num11 = 4;
										continue;
										end_IL_1e16:
										break;
									}
								}
								goto end_IL_1da8;
								IL_1e48:
								SHe7pevRQr(arrayList, zw17LaM63W(text2, "\\"));
								end_IL_1da8:;
							}
							catch
							{
							}
							try
							{
								int num12;
								int num13;
								if (jBX7GEUV7R(wiR7fORN8G(), "PRIVATE_BINPATH") != null)
								{
									_ = 1;
									if (!UxUZnbpqBs())
									{
										num12 = 3;
										goto IL_1eb9;
									}
									num13 = 2;
									goto IL_1ec1;
								}
								goto end_IL_1e6d;
								IL_1eb9:
								int num14 = num12;
								num13 = num14;
								goto IL_1ec1;
								IL_1ec1:
								switch (num13)
								{
								case 0:
								case 3:
									text3 = jBX7GEUV7R(wiR7fORN8G(), "PRIVATE_BINPATH").ToString();
									goto default;
								default:
									if (shK7YeJvp7(text3))
									{
										num12 = 4;
										break;
									}
									goto end_IL_1e6d;
								case 4:
									SHe7pevRQr(arrayList, zw17LaM63W(text3, "\\"));
									goto end_IL_1e6d;
								}
								goto IL_1eb9;
								end_IL_1e6d:;
							}
							catch
							{
							}
							for (int i = 0; i < C1y7MVnJxn(arrayList); i++)
							{
								try
								{
									if (!flag4)
									{
										flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)z1A7vdrxYH(arrayList, i));
									}
								}
								catch
								{
								}
							}
							try
							{
								if (!flag4)
								{
									flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)l3n76Jli9i(text));
								}
							}
							catch
							{
							}
							try
							{
								if (!flag4)
								{
									flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)FjQ7W4QXC5(Environment.SpecialFolder.ApplicationData));
								}
							}
							catch
							{
							}
							try
							{
								if (!flag4 && T1c7AL1acx(ENQ7stAhmZ(mDv7T5S7Rv(typeof(iVOsCxRkcppgvwJONum).TypeHandle).Assembly)) > 0)
								{
									flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)l3n76Jli9i(ENQ7stAhmZ(mDv7T5S7Rv(typeof(iVOsCxRkcppgvwJONum).TypeHandle).Assembly)));
								}
							}
							catch
							{
							}
							try
							{
								if (!flag4)
								{
									flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)l3n76Jli9i(FjQ7W4QXC5(Environment.SpecialFolder.System)));
								}
							}
							catch
							{
							}
							try
							{
								if (!flag4)
								{
									flag4 = BwlnVkFwxm(cho5UFROF9sLAwOFtlX, (string)FjQ7W4QXC5(Environment.SpecialFolder.System));
								}
							}
							catch
							{
							}
						}
					}
					if (flag2 && P_0.Length > 1)
					{
						flag3 = true;
						flag4 = false;
						flag4 = DVfnKDx1Um(cho5UFROF9sLAwOFtlX, P_0);
						if (!flag4)
						{
							return new yjrdOSRJFE7MUYlprgs(this, "");
						}
						if (JxPZZ1iRiF != null)
						{
							try
							{
								eam71y4ImO(JxPZZ1iRiF);
							}
							catch
							{
							}
							JxPZZ1iRiF = null;
						}
						if (SxSZdfiAVI != null)
						{
							try
							{
								eam71y4ImO(SxSZdfiAVI);
							}
							catch
							{
							}
							SxSZdfiAVI = null;
						}
					}
					RbJ7EhFI6m();
					if (flag3 && flag4)
					{
						try
						{
							string text4 = "Software\\CLASSES\\CLSID\\";
							string text5 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
							_ = 1;
							int num15;
							if (!UxUZnbpqBs())
							{
								num15 = 3;
								goto IL_219d;
							}
							int num16 = 2;
							goto IL_2199;
							IL_2199:
							num15 = num16;
							goto IL_219d;
							IL_219d:
							while (true)
							{
								switch (num15)
								{
								case 0:
								case 3:
									localMachine = Registry.LocalMachine;
									goto case 1;
								case 4:
									if (registryKey != null)
									{
										num16 = 5;
										break;
									}
									goto end_IL_219d;
								case 1:
								case 2:
									registryKey = (RegistryKey)WWQ7KUiJek(localMachine, He97cAMYH5(text4, text5, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
									goto case 4;
								default:
									goto IL_21ba;
								case 5:
									flag4 = false;
									goto end_IL_219d;
								}
								goto IL_2199;
								IL_21ba:
								num15 = 4;
								continue;
								end_IL_219d:
								break;
							}
						}
						catch
						{
						}
						try
						{
							string text6;
							int num17;
							int num18;
							if (flag4)
							{
								text6 = "Software\\CLASSES\\CLSID\\";
								F7kZFdhVaI();
								if (!UxUZnbpqBs())
								{
									num17 = 3;
									goto IL_2219;
								}
								num18 = 5;
								goto IL_2215;
							}
							goto end_IL_21d7;
							IL_2219:
							while (true)
							{
								switch (num17)
								{
								case 1:
								case 5:
									currentUser = Registry.CurrentUser;
									goto case 2;
								default:
									num18 = 2;
									break;
								case 4:
									if (registryKey2 != null)
									{
										num17 = 6;
										continue;
									}
									goto end_IL_2219;
								case 0:
								case 3:
									text7 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
									goto case 1;
								case 2:
									registryKey2 = (RegistryKey)WWQ7KUiJek(currentUser, He97cAMYH5(text6, text7, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
									num17 = 4;
									continue;
								case 6:
									flag4 = false;
									goto end_IL_2219;
								}
								goto IL_2215;
								continue;
								end_IL_2219:
								break;
							}
							goto end_IL_21d7;
							IL_2215:
							num17 = num18;
							goto IL_2219;
							end_IL_21d7:;
						}
						catch
						{
						}
						try
						{
							string text8;
							int num19;
							if (flag4)
							{
								text8 = "Software\\CLASSES\\CID\\";
								F7kZFdhVaI();
								if (!UxUZnbpqBs())
								{
									num19 = 5;
									if (1 == 0)
									{
										goto IL_22e5;
									}
								}
								else
								{
									num19 = 1;
									if (!F7kZFdhVaI())
									{
										goto IL_232c;
									}
								}
								goto IL_2368;
							}
							goto end_IL_22b7;
							IL_22e5:
							registryKey3 = (RegistryKey)WWQ7KUiJek(currentUser2, He97cAMYH5(text8, text9, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
							goto IL_232c;
							IL_2368:
							while (true)
							{
								int num20 = num19;
								while (true)
								{
									switch (num20)
									{
									case 2:
										break;
									case 1:
									case 3:
										goto IL_232c;
									case 0:
									case 5:
										text9 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
										num20 = 4;
										continue;
									case 4:
										currentUser2 = Registry.CurrentUser;
										break;
									default:
										goto IL_238d;
									case 6:
										flag4 = false;
										goto end_IL_22b7;
									}
									break;
								}
								break;
								IL_238d:
								num19 = 2;
							}
							goto IL_22e5;
							IL_232c:
							if (registryKey3 != null)
							{
								num19 = 6;
								goto IL_2368;
							}
							end_IL_22b7:;
						}
						catch
						{
						}
					}
					bool flag5 = true;
					bool flag6 = true;
					bool flag7 = true;
					int num21 = 0;
					int num22 = 0;
					int num23 = 0;
					bool flag8 = false;
					bool flag9 = false;
					if (flag3 && flag4)
					{
						bgBdBH5pxo = int.MaxValue;
						string text10 = (string)xwd7SrXLUx(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX));
						if (!vBgZzw5HBg.zohnLgnWoq)
						{
							XPk7Ffdh32(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX, vBgZzw5HBg.XYMnxi2bDi);
						}
						if (vBgZzw5HBg.lGTnWCJnEW)
						{
							num21 = vBgZzw5HBg.oMwng8u5lL;
							if (vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Trial_Days)
							{
								try
								{
									string text11 = "Software\\CLASSES\\CID\\";
									string text12 = "Software\\CLASSES\\CLSID\\";
									RegistryKey currentUser3 = Registry.CurrentUser;
									RegistryKey registryKey4 = null;
									try
									{
										registryKey4 = (RegistryKey)WWQ7KUiJek(currentUser3, text11, _0020: false);
									}
									catch
									{
										registryKey4 = null;
									}
									DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt = new DAKmAlRlmGCl6NekJdt();
									int num24 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt, 24);
									string[] array7 = new string[0];
									int num25 = 0;
									if (registryKey4 != null)
									{
										array7 = (string[])dmS77jMGQ9(registryKey4);
										num25 = array7.Length;
									}
									int num26 = 25;
									if (registryKey4 == null)
									{
										num24 = 0;
										num26 = 1;
									}
									if (num25 < 3)
									{
										num24 = 0;
										num26 = 1;
									}
									for (int j = 0; j < num26; j++)
									{
										if (j == num24)
										{
											if (T1c7AL1acx(iRAdiqXSMr) == 0)
											{
												iRAdiqXSMr = (string)Oto7Z7V6UU();
											}
											string text13 = "{B1159E65-821C3-21C5-CE21-34A484D54444}\\";
											RegistryKey currentUser4 = Registry.CurrentUser;
											RegistryKey registryKey5 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											if (registryKey5 == null)
											{
												RegistryKey registryKey6 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text12, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												if (registryKey6 != null)
												{
													facnmA6wsM(registryKey6, (string)He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													registryKey5 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												}
											}
											if (registryKey5 == null)
											{
												if (cTT7xossBy(UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text13)
												})))
												{
													Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text13)
													}), (string)He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												}
												else
												{
													try
													{
														currentUser4 = Registry.LocalMachine;
														registryKey5 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text11, text13, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
														int num27 = 0;
														while (true)
														{
															int num29;
															int num28;
															switch (num27)
															{
															case 6:
																break;
															default:
																_ = 0;
																if (F7kZFdhVaI())
																{
																	num29 = 2;
																	goto IL_2701;
																}
																num28 = 1;
																goto IL_26fd;
															case 1:
															case 5:
																if (registryKey5 != null)
																{
																	num29 = 8;
																	goto IL_2701;
																}
																break;
															case 4:
																facnmA6wsM(registryKey5, (string)He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
																num27 = 6;
																continue;
															case 7:
																registryKey5 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
																goto case 1;
															case 2:
															case 3:
																currentUser4 = Registry.CurrentUser;
																num29 = 7;
																if (!UxUZnbpqBs())
																{
																	goto IL_2701;
																}
																goto case 4;
															case 0:
																if (registryKey5 == null)
																{
																	text13 = (string)He97cAMYH5("{", ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)), "}\\");
																	goto default;
																}
																num28 = 4;
																goto IL_26fd;
															case 8:
																{
																	facnmA6wsM(registryKey5, (string)He97cAMYH5(text11, "{B1159E65-821C3-21C5-CE21-34A484D54444}\\", ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
																	break;
																}
																IL_26fd:
																num29 = num28;
																goto IL_2701;
																IL_2701:
																num27 = num29;
																continue;
															}
															break;
														}
													}
													catch
													{
														text13 = (string)He97cAMYH5("{", ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)), "}\\");
														currentUser4 = Registry.CurrentUser;
														registryKey5 = (RegistryKey)WWQ7KUiJek(currentUser4, He97cAMYH5(text11, text13, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
														if (registryKey5 != null)
														{
															facnmA6wsM(registryKey5, (string)He97cAMYH5(text11, "{B1159E65-821C3-21C5-CE21-34A484D54444}\\", ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
														}
													}
												}
											}
											string text14 = "{B1159E65-821C3-21C5-CE21-34A484D54444}\\";
											RegistryKey currentUser5 = Registry.CurrentUser;
											RegistryKey registryKey7 = (RegistryKey)WWQ7KUiJek(currentUser5, He97cAMYH5(text11, text14, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
											if (registryKey7 == null)
											{
												RegistryKey registryKey8 = (RegistryKey)WWQ7KUiJek(currentUser5, He97cAMYH5(text12, text14, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												if (registryKey8 != null)
												{
													facnmA6wsM(registryKey8, (string)He97cAMYH5(text11, text14, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													registryKey7 = (RegistryKey)WWQ7KUiJek(currentUser5, He97cAMYH5(text11, text14, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
												}
											}
											if (registryKey7 != null)
											{
												try
												{
													int num30;
													if (nfU7zfhDtn(registryKey7, "3") == null)
													{
														_ = 1;
														num30 = (UxUZnbpqBs() ? 3 : 2);
														goto IL_29d2;
													}
													if (T1c7AL1acx(nfU7zfhDtn(registryKey7, "3").ToString()) == 0)
													{
														int num31 = 4;
														num30 = num31;
														goto IL_29d2;
													}
													goto end_IL_2980;
													IL_29d2:
													switch (num30)
													{
													case 0:
													case 2:
														HbCZU8RhN9(registryKey7, "3", ziZZT2CI8c("10000000"));
														break;
													case 3:
														break;
													case 4:
														HbCZU8RhN9(registryKey7, "3", ziZZT2CI8c("10000000"));
														break;
													}
													end_IL_2980:;
												}
												catch
												{
												}
												string text15 = (string)nfU7zfhDtn(registryKey7, "1");
												DateTime value = IuEZArbHAo(text15);
												int num32 = GOeZibcpkj(fdkZ80EJ62((string)nfU7zfhDtn(registryKey7, "3"))) - 10000000;
												decimal num33 = rYIZNa7mkg(nDFZtkmcTe(dateTime.Subtract(value).Days));
												num22 = rwIZRUdVIM(num33) + num32;
												if (bIiZeDdpts(num33, 0m))
												{
													xYIZbC6jGa(dateTime);
													ziZZT2CI8c((10000000 + num22).ToString());
													HbCZU8RhN9(registryKey7, "1", xYIZbC6jGa(dateTime));
													HbCZU8RhN9(registryKey7, "3", ziZZT2CI8c((10000000 + num22).ToString()));
													value = dateTime;
												}
												num23 = num21 - num22;
												num22++;
												if (num22 > num21)
												{
													flag5 = false;
													num23 = 0;
												}
												bgBdBH5pxo = num23;
												facnmA6wsM(registryKey7, (string)UOe7d5YrBG(new string[5]
												{
													text11,
													"{",
													(string)ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)),
													"}\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))
												}));
												eqOnGk0CYx(registryKey7, (string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text14)
												}));
											}
											else
											{
												currentUser5 = Registry.CurrentUser;
												registryKey7 = (RegistryKey)xsaZHROCTh(currentUser5, He97cAMYH5(text11, text14, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												xYIZbC6jGa(dateTime);
												HbCZU8RhN9(registryKey7, "0", xYIZbC6jGa(dateTime));
												HbCZU8RhN9(registryKey7, "1", xYIZbC6jGa(dateTime));
												HbCZU8RhN9(registryKey7, "3", ziZZT2CI8c("10000000"));
												num22 = 1;
												num23 = (bgBdBH5pxo = num21);
												facnmA6wsM(registryKey7, (string)UOe7d5YrBG(new string[5]
												{
													text11,
													"{",
													(string)ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)),
													"}\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))
												}));
												eqOnGk0CYx(registryKey7, (string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text14)
												}));
											}
											continue;
										}
										try
										{
											int num34 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt, num25 - 1);
											int num35 = 4;
											while (true)
											{
												IL_2d75:
												int num36 = num35;
												while (true)
												{
													int num37 = num36;
													while (true)
													{
														switch (num37)
														{
														case 2:
														case 5:
															array8 = (string[])esTZwDn2Jq(registryKey9);
															goto case 3;
														default:
															num37 = 3;
															continue;
														case 4:
															registryKey9 = (RegistryKey)EIQZjGmMVq(registryKey4, array7[num34]);
															UxUZnbpqBs();
															if (F7kZFdhVaI())
															{
																num37 = 6;
																continue;
															}
															num36 = 5;
															if (F7kZFdhVaI())
															{
																goto end_IL_2d7d;
															}
															goto case 0;
														case 0:
															nfU7zfhDtn(registryKey9, array8[0]);
															num35 = 7;
															break;
														case 3:
															if (array8.Length > 1)
															{
																num35 = 0;
																break;
															}
															goto case 7;
														case 1:
														case 6:
															if (e49ZBGMmeV(registryKey9) > 0)
															{
																goto case 2;
															}
															goto case 7;
														case 7:
															prLZy5YcCV(registryKey9);
															goto end_IL_2d79;
														}
														goto IL_2d75;
														continue;
														end_IL_2d7d:
														break;
													}
													continue;
													end_IL_2d79:
													break;
												}
												break;
											}
										}
										catch
										{
										}
									}
								}
								catch
								{
								}
							}
						}
						if (vBgZzw5HBg.Cpln4TGmTE)
						{
							try
							{
								string text16 = "Software\\CLASSES\\CID\\";
								string text17 = "Software\\CLASSES\\CLSID\\";
								RegistryKey currentUser6 = Registry.CurrentUser;
								RegistryKey registryKey10 = null;
								try
								{
									registryKey10 = (RegistryKey)WWQ7KUiJek(currentUser6, text16, _0020: false);
								}
								catch
								{
									registryKey10 = null;
								}
								DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt2 = new DAKmAlRlmGCl6NekJdt();
								int num38 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt2, 24);
								string[] array9 = new string[0];
								int num39 = 0;
								if (registryKey10 != null)
								{
									array9 = (string[])dmS77jMGQ9(registryKey10);
									num39 = array9.Length;
								}
								int num40 = 25;
								if (registryKey10 == null)
								{
									num38 = 0;
									num40 = 1;
								}
								if (num39 < 3)
								{
									num38 = 0;
									num40 = 1;
								}
								for (int k = 0; k < num40; k++)
								{
									if (k == num38)
									{
										string text18 = "{A3358E75-826A3-31A5-2C1E-14A484D53571}\\";
										RegistryKey currentUser7 = Registry.CurrentUser;
										RegistryKey registryKey11 = (RegistryKey)WWQ7KUiJek(currentUser7, He97cAMYH5(text16, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
										if (registryKey11 == null)
										{
											RegistryKey registryKey12 = (RegistryKey)WWQ7KUiJek(currentUser7, He97cAMYH5(text17, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											if (registryKey12 != null)
											{
												facnmA6wsM(registryKey12, (string)He97cAMYH5(text16, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												registryKey11 = (RegistryKey)WWQ7KUiJek(currentUser7, He97cAMYH5(text16, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											}
										}
										if (registryKey11 == null)
										{
											if (cTT7xossBy(UOe7d5YrBG(new string[5]
											{
												(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
												"\\Isolated Storage\\",
												(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
												"\\",
												(string)ikM7VSuMw2(text18)
											})))
											{
												Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text18)
												}), (string)He97cAMYH5(text16, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
											}
											else
											{
												try
												{
													currentUser7 = Registry.LocalMachine;
													registryKey11 = (RegistryKey)WWQ7KUiJek(currentUser7, He97cAMYH5(text16, text18, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
													F7kZFdhVaI();
													int num42;
													if (!UxUZnbpqBs())
													{
														int num41 = 2;
														num42 = num41;
													}
													else
													{
														num42 = 3;
													}
													switch (num42)
													{
													case 0:
													case 2:
														if (registryKey11 != null)
														{
															break;
														}
														goto end_IL_30ac;
													}
													facnmA6wsM(registryKey11, (string)He97cAMYH5(text16, text18, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													end_IL_30ac:;
												}
												catch
												{
												}
											}
										}
										string text19 = "{A3358E75-826A3-31A5-2C1E-14A484D53571}\\";
										RegistryKey currentUser8 = Registry.CurrentUser;
										RegistryKey registryKey13 = (RegistryKey)WWQ7KUiJek(currentUser8, He97cAMYH5(text16, text19, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
										if (registryKey13 == null)
										{
											RegistryKey registryKey14 = (RegistryKey)WWQ7KUiJek(currentUser8, He97cAMYH5(text17, text19, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											if (registryKey14 != null)
											{
												facnmA6wsM(registryKey14, (string)He97cAMYH5(text16, text19, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												registryKey13 = (RegistryKey)WWQ7KUiJek(currentUser8, He97cAMYH5(text16, text19, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
											}
										}
										if (registryKey13 == null)
										{
											currentUser8 = Registry.CurrentUser;
											registryKey13 = (RegistryKey)xsaZHROCTh(currentUser8, He97cAMYH5(text16, text19, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
											HbCZU8RhN9(registryKey13, "2", xYIZbC6jGa(dateTime));
											DateTime dateTime2 = lJfnzeFXiC();
											if (WUjZ3k02Ov(dateTime2, vBgZzw5HBg.vSNnhKXyt5) >= 0)
											{
												flag6 = false;
												num43 = 0;
												if (bgBdBH5pxo == int.MaxValue)
												{
													bgBdBH5pxo = 0;
												}
												else if (!cho5UFROF9sLAwOFtlX.cutFceAUre)
												{
													bgBdBH5pxo = 0;
												}
											}
											else
											{
												TimeSpan timeSpan = vBgZzw5HBg.vSNnhKXyt5.Subtract(lJfnzeFXiC());
												num43 = timeSpan.Days;
												if (bgBdBH5pxo == int.MaxValue)
												{
													bgBdBH5pxo = timeSpan.Days;
												}
												else if (cho5UFROF9sLAwOFtlX.cutFceAUre)
												{
													if (timeSpan.Days > bgBdBH5pxo)
													{
														bgBdBH5pxo = timeSpan.Days;
													}
												}
												else if (timeSpan.Days < bgBdBH5pxo)
												{
													bgBdBH5pxo = timeSpan.Days;
												}
											}
											eqOnGk0CYx(registryKey13, (string)UOe7d5YrBG(new string[5]
											{
												(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
												"\\Isolated Storage\\",
												(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
												"\\",
												(string)ikM7VSuMw2(text19)
											}));
											continue;
										}
										string text20 = (string)nfU7zfhDtn(registryKey13, "2");
										DateTime dateTime3 = IuEZArbHAo(text20);
										if (WUjZ3k02Ov(dateTime, dateTime3) >= 0)
										{
											HbCZU8RhN9(registryKey13, "2", xYIZbC6jGa(dateTime));
											dateTime3 = dateTime;
										}
										if (WUjZ3k02Ov(dateTime3, vBgZzw5HBg.vSNnhKXyt5) >= 0)
										{
											flag6 = false;
											num43 = 0;
											if (bgBdBH5pxo == int.MaxValue)
											{
												bgBdBH5pxo = 0;
											}
											else if (!cho5UFROF9sLAwOFtlX.cutFceAUre)
											{
												bgBdBH5pxo = 0;
											}
										}
										else
										{
											TimeSpan timeSpan2 = vBgZzw5HBg.vSNnhKXyt5.Subtract(lJfnzeFXiC());
											num43 = timeSpan2.Days;
											if (bgBdBH5pxo == int.MaxValue)
											{
												bgBdBH5pxo = timeSpan2.Days;
											}
											else if (cho5UFROF9sLAwOFtlX.cutFceAUre)
											{
												if (timeSpan2.Days > bgBdBH5pxo)
												{
													bgBdBH5pxo = timeSpan2.Days;
												}
											}
											else if (timeSpan2.Days < bgBdBH5pxo)
											{
												bgBdBH5pxo = timeSpan2.Days;
											}
										}
										eqOnGk0CYx(registryKey13, (string)UOe7d5YrBG(new string[5]
										{
											(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
											"\\Isolated Storage\\",
											(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
											"\\",
											(string)ikM7VSuMw2(text19)
										}));
										continue;
									}
									try
									{
										int num44 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt2, num39 - 1);
										int num45 = 6;
										while (true)
										{
											IL_35c3:
											int num46 = num45;
											while (true)
											{
												IL_35c7:
												int num47 = num46;
												while (true)
												{
													switch (num47)
													{
													case 5:
														if (e49ZBGMmeV(registryKey15) > 0)
														{
															goto IL_3554;
														}
														goto case 7;
													default:
														if (array10.Length > 1)
														{
															goto end_IL_35cb;
														}
														goto case 7;
													case 6:
														break;
													case 4:
														goto IL_359a;
													case 1:
													case 2:
														array10 = (string[])esTZwDn2Jq(registryKey15);
														goto default;
													case 7:
														prLZy5YcCV(registryKey15);
														goto end_IL_35c7;
													}
													registryKey15 = (RegistryKey)EIQZjGmMVq(registryKey10, array9[num44]);
													num46 = 5;
													goto IL_35c7;
													IL_359a:
													nfU7zfhDtn(registryKey15, array10[0]);
													num47 = 7;
													continue;
													IL_3554:
													_ = 1;
													if (UxUZnbpqBs())
													{
														num46 = 0;
														if (!F7kZFdhVaI())
														{
															goto IL_359a;
														}
														goto IL_35c7;
													}
													goto IL_355f;
													continue;
													end_IL_35cb:
													break;
												}
												num45 = 4;
												goto IL_35c3;
												IL_355f:
												num45 = 1;
												goto IL_35c3;
												continue;
												end_IL_35c7:
												break;
											}
											break;
										}
									}
									catch
									{
									}
								}
							}
							catch
							{
							}
							if ((!flag2 || (flag2 && !flag)) && vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Trial_Days)
							{
								try
								{
									eam71y4ImO(SxSZdfiAVI);
								}
								catch
								{
								}
								try
								{
									int year = lJfnzeFXiC().Year;
									int month = lJfnzeFXiC().Month;
									DateTime dateTime4 = lJfnzeFXiC();
									uved3TZkvr = new DateTime(year, month, dateTime4.Day);
									F7kZFdhVaI();
									int num48 = (UxUZnbpqBs() ? 3 : 2);
									while (true)
									{
										int num49;
										switch (num48)
										{
										case 0:
										case 2:
											dateTime4 = lJfnzeFXiC();
											goto default;
										default:
										{
											int year2 = dateTime4.Year;
											int month2 = lJfnzeFXiC().Month;
											dateTime4 = lJfnzeFXiC();
											KrxdOjGkHP = new DateTime(year2, month2, dateTime4.Day);
											num49 = 4;
											if (true)
											{
												goto IL_36e7;
											}
											break;
										}
										case 4:
											break;
										}
										break;
										IL_36e7:
										num48 = num49;
									}
									SxSZdfiAVI = new Timer(vq3n1XCIBP, null, 60000, 60000);
								}
								catch
								{
								}
							}
						}
						if (vBgZzw5HBg.y16n6PFQ7p)
						{
							try
							{
								string text21 = "Software\\CLASSES\\CID\\";
								string text22 = "Software\\CLASSES\\CLSID\\";
								RegistryKey currentUser9 = Registry.CurrentUser;
								RegistryKey registryKey16 = null;
								try
								{
									registryKey16 = (RegistryKey)WWQ7KUiJek(currentUser9, text21, _0020: false);
								}
								catch
								{
									registryKey16 = null;
								}
								DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt3 = new DAKmAlRlmGCl6NekJdt();
								int num50 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt3, 24);
								string[] array11 = new string[0];
								int num51 = 0;
								if (registryKey16 != null)
								{
									array11 = (string[])dmS77jMGQ9(registryKey16);
									num51 = array11.Length;
								}
								int num52 = 25;
								if (registryKey16 == null)
								{
									num50 = 0;
									num52 = 1;
								}
								if (num51 < 3)
								{
									num50 = 0;
									num52 = 1;
								}
								for (int l = 0; l < num52; l++)
								{
									if (l == num50)
									{
										string text23 = "{D3558E25-821F3-72C3-8A52-54A482A54739}\\";
										RegistryKey currentUser10 = Registry.CurrentUser;
										RegistryKey registryKey17 = (RegistryKey)WWQ7KUiJek(currentUser10, He97cAMYH5(text21, text23, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
										if (registryKey17 == null)
										{
											if (cTT7xossBy(UOe7d5YrBG(new string[5]
											{
												(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
												"\\Isolated Storage\\",
												(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
												"\\",
												(string)ikM7VSuMw2(text23)
											})))
											{
												Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text23)
												}), (string)He97cAMYH5(text21, text23, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
											}
											else
											{
												try
												{
													currentUser10 = Registry.LocalMachine;
													registryKey17 = (RegistryKey)WWQ7KUiJek(currentUser10, He97cAMYH5(text21, text23, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
													F7kZFdhVaI();
													switch (UxUZnbpqBs() ? 3 : 2)
													{
													case 0:
													case 2:
														if (registryKey17 != null)
														{
															break;
														}
														goto end_IL_3947;
													}
													facnmA6wsM(registryKey17, (string)He97cAMYH5(text21, text23, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													end_IL_3947:;
												}
												catch
												{
												}
											}
										}
										string text24 = "{D3558E25-821F3-72C3-8A52-54A482A54739}\\";
										RegistryKey currentUser11 = Registry.CurrentUser;
										RegistryKey registryKey18 = (RegistryKey)WWQ7KUiJek(currentUser11, He97cAMYH5(text21, text24, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
										bool flag10 = false;
										if (registryKey18 == null)
										{
											flag10 = true;
											registryKey18 = (RegistryKey)WWQ7KUiJek(currentUser11, He97cAMYH5(text22, text24, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
										}
										if (registryKey18 == null)
										{
											currentUser11 = Registry.CurrentUser;
											registryKey18 = (RegistryKey)xsaZHROCTh(currentUser11, He97cAMYH5(text21, text24, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
											HbCZU8RhN9(registryKey18, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
											if (vBgZzw5HBg.zohnLgnWoq)
											{
												flag8 = true;
											}
											if (pKxd863DTq > vBgZzw5HBg.RyanHOA63p)
											{
												flag7 = false;
												pKxd863DTq = vBgZzw5HBg.RyanHOA63p + 1;
												num53 = 0;
											}
											else
											{
												num53 = vBgZzw5HBg.RyanHOA63p - pKxd863DTq;
											}
											eqOnGk0CYx(registryKey18, (string)UOe7d5YrBG(new string[5]
											{
												(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
												"\\Isolated Storage\\",
												(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
												"\\",
												(string)ikM7VSuMw2(text24)
											}));
											continue;
										}
										string text25 = (string)nfU7zfhDtn(registryKey18, "2");
										pKxd863DTq = GOeZibcpkj(fdkZ80EJ62(text25));
										if (flag10)
										{
											currentUser11 = Registry.CurrentUser;
											registryKey18 = (RegistryKey)xsaZHROCTh(currentUser11, He97cAMYH5(text21, text24, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
											HbCZU8RhN9(registryKey18, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
										}
										if (vBgZzw5HBg.zohnLgnWoq)
										{
											flag8 = true;
										}
										pKxd863DTq++;
										HbCZU8RhN9(registryKey18, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
										if (pKxd863DTq > vBgZzw5HBg.RyanHOA63p)
										{
											flag7 = false;
											pKxd863DTq = vBgZzw5HBg.RyanHOA63p + 1;
											num53 = 0;
										}
										else
										{
											num53 = vBgZzw5HBg.RyanHOA63p - pKxd863DTq;
										}
										eqOnGk0CYx(registryKey18, (string)UOe7d5YrBG(new string[5]
										{
											(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
											"\\Isolated Storage\\",
											(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
											"\\",
											(string)ikM7VSuMw2(text24)
										}));
										continue;
									}
									try
									{
										int num54 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt3, num51 - 1);
										F7kZFdhVaI();
										int num55;
										if (!UxUZnbpqBs())
										{
											num55 = 6;
										}
										else
										{
											num55 = 4;
											if (false)
											{
												goto IL_3d70;
											}
										}
										goto IL_3d32;
										IL_3db2:
										prLZy5YcCV(registryKey19);
										goto end_IL_3cd9;
										IL_3d70:
										int num56;
										if (array12.Length > 1)
										{
											num56 = 2;
											goto IL_3d2e;
										}
										goto IL_3db2;
										IL_3d32:
										int num57 = num55;
										while (true)
										{
											switch (num57)
											{
											case 5:
												if (e49ZBGMmeV(registryKey19) > 0)
												{
													num57 = 1;
													continue;
												}
												goto IL_3db2;
											case 1:
												array12 = (string[])esTZwDn2Jq(registryKey19);
												break;
											case 0:
											case 6:
												goto IL_3d84;
											case 2:
												goto IL_3d9c;
											case 7:
												goto IL_3db2;
											}
											break;
										}
										goto IL_3d70;
										IL_3d84:
										registryKey19 = (RegistryKey)EIQZjGmMVq(registryKey16, array11[num54]);
										num56 = 5;
										goto IL_3d2e;
										IL_3d2e:
										num55 = num56;
										goto IL_3d32;
										IL_3d9c:
										nfU7zfhDtn(registryKey19, array12[0]);
										num56 = 7;
										goto IL_3d2e;
										end_IL_3cd9:;
									}
									catch
									{
									}
								}
							}
							catch (Exception)
							{
							}
						}
						if (KGeZ7JjGUf.cutFceAUre)
						{
							bool flag11 = true;
							if (vBgZzw5HBg.lGTnWCJnEW)
							{
								flag11 = false;
							}
							if (vBgZzw5HBg.Cpln4TGmTE)
							{
								flag11 = false;
							}
							if (vBgZzw5HBg.y16n6PFQ7p)
							{
								flag11 = false;
							}
							if (vBgZzw5HBg.lGTnWCJnEW && flag5)
							{
								flag11 = true;
							}
							if (vBgZzw5HBg.Cpln4TGmTE && flag6)
							{
								flag11 = true;
							}
							if (vBgZzw5HBg.y16n6PFQ7p && flag7)
							{
								flag11 = true;
							}
							if (!flag11)
							{
								flag4 = false;
								flag9 = true;
							}
						}
						else
						{
							bool flag12 = true;
							if (vBgZzw5HBg.lGTnWCJnEW && !flag5)
							{
								flag12 = false;
							}
							if (vBgZzw5HBg.Cpln4TGmTE && !flag6)
							{
								flag12 = false;
							}
							if (vBgZzw5HBg.y16n6PFQ7p && !flag7)
							{
								flag12 = false;
							}
							if (!flag12)
							{
								flag4 = false;
								flag9 = true;
							}
						}
						XPk7Ffdh32(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX, eGj7rMhIbw(text10));
						if (flag4 && vBgZzw5HBg.lGTnWCJnEW && (!flag2 || (flag2 && !flag)))
						{
							if (vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Runtime_Minutes)
							{
								try
								{
									eam71y4ImO(JxPZZ1iRiF);
								}
								catch
								{
								}
								JxPZZ1iRiF = new Timer(thSnsTtGjI, null, num21 * 60000, num21 * 60000);
							}
							if (vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Trial_Days)
							{
								try
								{
									eam71y4ImO(SxSZdfiAVI);
								}
								catch
								{
								}
								try
								{
									int year3 = lJfnzeFXiC().Year;
									int month3 = lJfnzeFXiC().Month;
									DateTime dateTime4 = lJfnzeFXiC();
									uved3TZkvr = new DateTime(year3, month3, dateTime4.Day);
									UxUZnbpqBs();
									int num58 = ((!F7kZFdhVaI()) ? 2 : 3);
									while (true)
									{
										int num59;
										switch (num58)
										{
										default:
										{
											int year4 = dateTime4.Year;
											int month4 = lJfnzeFXiC().Month;
											dateTime4 = lJfnzeFXiC();
											KrxdOjGkHP = new DateTime(year4, month4, dateTime4.Day);
											num59 = 4;
											if (true)
											{
												goto IL_404e;
											}
											goto case 0;
										}
										case 0:
										case 3:
											dateTime4 = lJfnzeFXiC();
											goto default;
										case 4:
											SxSZdfiAVI = new Timer(vq3n1XCIBP, null, 60000, 60000);
											break;
										}
										break;
										IL_404e:
										num58 = num59;
									}
								}
								catch
								{
								}
							}
						}
					}
					bool flag13 = true;
					if (flag3)
					{
						if ((flag4 || (flag9 && !cho5UFROF9sLAwOFtlX.yHIFuxSHMY)) && vBgZzw5HBg != null)
						{
							cho5UFROF9sLAwOFtlX.dTPnU3Lot8 = vBgZzw5HBg.dTPnU3Lot8;
							cho5UFROF9sLAwOFtlX.DGxFIMIkZU = vBgZzw5HBg.DGxFIMIkZU;
							cho5UFROF9sLAwOFtlX.EnbFzDUQin = vBgZzw5HBg.EnbFzDUQin;
							cho5UFROF9sLAwOFtlX.MEmnT6j0EK = vBgZzw5HBg.MEmnT6j0EK;
							cho5UFROF9sLAwOFtlX.YrvFdAMWN9 = vBgZzw5HBg.VHrnrCgCLS;
							cho5UFROF9sLAwOFtlX.VHrnrCgCLS = vBgZzw5HBg.VHrnrCgCLS;
							cho5UFROF9sLAwOFtlX.wyanD3grGI = vBgZzw5HBg.wyanD3grGI;
							cho5UFROF9sLAwOFtlX.MXPneVeslw = vBgZzw5HBg.oMwng8u5lL;
							cho5UFROF9sLAwOFtlX.oMwng8u5lL = vBgZzw5HBg.oMwng8u5lL;
							num21 = vBgZzw5HBg.oMwng8u5lL;
							NGGdTn0sg9 = vBgZzw5HBg.oMwng8u5lL;
							cho5UFROF9sLAwOFtlX.yC6nNVy9C3 = vBgZzw5HBg.lGTnWCJnEW;
							cho5UFROF9sLAwOFtlX.lGTnWCJnEW = vBgZzw5HBg.lGTnWCJnEW;
							cho5UFROF9sLAwOFtlX.sWRnR4B97W = vBgZzw5HBg.VNHnYJ2hc1;
							cho5UFROF9sLAwOFtlX.VNHnYJ2hc1 = vBgZzw5HBg.VNHnYJ2hc1;
							cho5UFROF9sLAwOFtlX.foNFnqT7Qb = vBgZzw5HBg.Cpln4TGmTE;
							cho5UFROF9sLAwOFtlX.Cpln4TGmTE = vBgZzw5HBg.Cpln4TGmTE;
							cho5UFROF9sLAwOFtlX.OupF7JYZK4 = vBgZzw5HBg.vSNnhKXyt5;
							cho5UFROF9sLAwOFtlX.vSNnhKXyt5 = vBgZzw5HBg.vSNnhKXyt5;
							cho5UFROF9sLAwOFtlX.zXTnA19qm9 = vBgZzw5HBg.y16n6PFQ7p;
							cho5UFROF9sLAwOFtlX.y16n6PFQ7p = vBgZzw5HBg.y16n6PFQ7p;
							cho5UFROF9sLAwOFtlX.RyanHOA63p = vBgZzw5HBg.RyanHOA63p;
							cho5UFROF9sLAwOFtlX.NpnnbnL52a = vBgZzw5HBg.RyanHOA63p;
							SkJdUn89rC = vBgZzw5HBg.RyanHOA63p;
							cho5UFROF9sLAwOFtlX.yBCn8T5BwI = vBgZzw5HBg.Ydgn09qts4;
							cho5UFROF9sLAwOFtlX.Ydgn09qts4 = vBgZzw5HBg.Ydgn09qts4;
							cho5UFROF9sLAwOFtlX.SkDnjJZlVe = vBgZzw5HBg.SkDnjJZlVe;
							cho5UFROF9sLAwOFtlX.xewni3AUVU = vBgZzw5HBg.SkDnjJZlVe;
							FN6dAJOQIU = vBgZzw5HBg.SkDnjJZlVe;
						}
						if (!flag4 && (!flag9 || cho5UFROF9sLAwOFtlX.yHIFuxSHMY))
						{
							flag5 = true;
							flag6 = true;
							flag7 = true;
							num21 = 0;
							num22 = 0;
							num23 = 0;
							pKxd863DTq = 1;
							bgBdBH5pxo = int.MaxValue;
							xwd7SrXLUx(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX));
							if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3)
							{
								num21 = cho5UFROF9sLAwOFtlX.MXPneVeslw;
								if (cho5UFROF9sLAwOFtlX.sWRnR4B97W == VKejWURPpCLXOI9Vvt6.Trial_Days)
								{
									try
									{
										string text26 = "Software\\CLASSES\\CID\\";
										string text27 = "Software\\CLASSES\\CLSID\\";
										RegistryKey currentUser12 = Registry.CurrentUser;
										RegistryKey registryKey20 = null;
										try
										{
											registryKey20 = (RegistryKey)WWQ7KUiJek(currentUser12, text26, _0020: false);
										}
										catch
										{
											registryKey20 = null;
										}
										DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt4 = new DAKmAlRlmGCl6NekJdt();
										int num60 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt4, 24);
										string[] array13 = new string[0];
										int num61 = 0;
										if (registryKey20 != null)
										{
											array13 = (string[])dmS77jMGQ9(registryKey20);
											num61 = array13.Length;
										}
										int num62 = 25;
										if (registryKey20 == null)
										{
											num60 = 0;
											num62 = 1;
										}
										if (num61 < 3)
										{
											num60 = 0;
											num62 = 1;
										}
										for (int m = 0; m < num62; m++)
										{
											if (m == num60)
											{
												if (T1c7AL1acx(iRAdiqXSMr) == 0)
												{
													iRAdiqXSMr = (string)Oto7Z7V6UU();
												}
												string text28 = "{B1159E65-821C3-21C5-CE21-34A484D54444}\\";
												RegistryKey currentUser13 = Registry.CurrentUser;
												RegistryKey registryKey21 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												if (registryKey21 == null)
												{
													RegistryKey registryKey22 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text27, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
													if (registryKey22 != null)
													{
														facnmA6wsM(registryKey22, (string)He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
														registryKey21 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
													}
												}
												if (registryKey21 == null)
												{
													if (cTT7xossBy(UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text28)
													})))
													{
														Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
														{
															(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
															"\\Isolated Storage\\",
															(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
															"\\",
															(string)ikM7VSuMw2(text28)
														}), (string)He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													}
													else
													{
														try
														{
															currentUser13 = Registry.LocalMachine;
															registryKey21 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text26, text28, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
															int num63 = 7;
															while (true)
															{
																IL_46a4:
																int num64 = num63;
																while (true)
																{
																	IL_46a8:
																	int num65 = num64;
																	while (true)
																	{
																		switch (num65)
																		{
																		case 1:
																			registryKey21 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
																			goto case 2;
																		case 7:
																			if (registryKey21 != null)
																			{
																				num65 = 4;
																				continue;
																			}
																			text28 = (string)He97cAMYH5("{", ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)), "}\\");
																			goto default;
																		case 0:
																		case 3:
																			currentUser13 = Registry.CurrentUser;
																			num63 = 1;
																			break;
																		case 4:
																			facnmA6wsM(registryKey21, (string)He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
																			num65 = 6;
																			continue;
																		case 2:
																		case 5:
																			if (registryKey21 != null)
																			{
																				num65 = 8;
																				continue;
																			}
																			goto end_IL_46ac;
																		case 6:
																			goto end_IL_46ac;
																		default:
																			_ = 1;
																			if (UxUZnbpqBs())
																			{
																				num63 = 2;
																				break;
																			}
																			num64 = 0;
																			if (F7kZFdhVaI())
																			{
																				goto IL_46a8;
																			}
																			goto case 0;
																		case 8:
																			facnmA6wsM(registryKey21, (string)He97cAMYH5(text26, "{B1159E65-821C3-21C5-CE21-34A484D54444}\\", ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
																			goto end_IL_46ac;
																		}
																		goto IL_46a4;
																		continue;
																		end_IL_46ac:
																		break;
																	}
																	break;
																}
																break;
															}
														}
														catch
														{
															text28 = (string)He97cAMYH5("{", ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)), "}\\");
															currentUser13 = Registry.CurrentUser;
															registryKey21 = (RegistryKey)WWQ7KUiJek(currentUser13, He97cAMYH5(text26, text28, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
															if (registryKey21 != null)
															{
																facnmA6wsM(registryKey21, (string)He97cAMYH5(text26, "{B1159E65-821C3-21C5-CE21-34A484D54444}\\", ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
															}
														}
													}
												}
												string text29 = "{B1159E65-821C3-21C5-CE21-34A484D54444}\\";
												RegistryKey currentUser14 = Registry.CurrentUser;
												RegistryKey registryKey23 = (RegistryKey)WWQ7KUiJek(currentUser14, He97cAMYH5(text26, text29, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
												if (registryKey23 == null)
												{
													RegistryKey registryKey24 = (RegistryKey)WWQ7KUiJek(currentUser14, He97cAMYH5(text27, text29, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
													if (registryKey24 != null)
													{
														facnmA6wsM(registryKey24, (string)He97cAMYH5(text26, text29, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
														registryKey23 = (RegistryKey)WWQ7KUiJek(currentUser14, He97cAMYH5(text26, text29, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
													}
												}
												if (registryKey23 != null)
												{
													try
													{
														int num66;
														if (nfU7zfhDtn(registryKey23, "3") == null)
														{
															UxUZnbpqBs();
															num66 = ((!F7kZFdhVaI()) ? 3 : 2);
															goto IL_48d7;
														}
														if (T1c7AL1acx(nfU7zfhDtn(registryKey23, "3").ToString()) == 0)
														{
															int num67 = 4;
															if (0 == 0)
															{
																num66 = num67;
																goto IL_48d7;
															}
															goto IL_4930;
														}
														goto end_IL_4881;
														IL_4930:
														HbCZU8RhN9(registryKey23, "3", ziZZT2CI8c("10000000"));
														goto end_IL_4881;
														IL_48d7:
														switch (num66)
														{
														case 0:
														case 2:
															HbCZU8RhN9(registryKey23, "3", ziZZT2CI8c("10000000"));
															goto end_IL_4881;
														default:
															goto end_IL_4881;
														case 3:
															goto end_IL_4881;
														case 4:
															break;
														}
														goto IL_4930;
														end_IL_4881:;
													}
													catch
													{
													}
													string text30 = (string)nfU7zfhDtn(registryKey23, "1");
													DateTime value2 = IuEZArbHAo(text30);
													int num68 = GOeZibcpkj(fdkZ80EJ62((string)nfU7zfhDtn(registryKey23, "3"))) - 10000000;
													decimal num69 = rYIZNa7mkg(nDFZtkmcTe(dateTime.Subtract(value2).Days));
													num22 = rwIZRUdVIM(num69) + num68;
													if (bIiZeDdpts(num69, 0m))
													{
														xYIZbC6jGa(dateTime);
														ziZZT2CI8c((10000000 + num22).ToString());
														HbCZU8RhN9(registryKey23, "1", xYIZbC6jGa(dateTime));
														HbCZU8RhN9(registryKey23, "3", ziZZT2CI8c((10000000 + num22).ToString()));
														value2 = dateTime;
													}
													num23 = num21 - num22;
													num22++;
													if (num22 > num21)
													{
														flag5 = false;
														num23 = 0;
													}
													bgBdBH5pxo = num23;
													facnmA6wsM(registryKey23, (string)UOe7d5YrBG(new string[5]
													{
														text26,
														"{",
														(string)ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)),
														"}\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))
													}));
													eqOnGk0CYx(registryKey23, (string)UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text29)
													}));
												}
												else
												{
													currentUser14 = Registry.CurrentUser;
													registryKey23 = (RegistryKey)xsaZHROCTh(currentUser14, He97cAMYH5(text26, text29, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													xYIZbC6jGa(dateTime);
													HbCZU8RhN9(registryKey23, "0", xYIZbC6jGa(dateTime));
													HbCZU8RhN9(registryKey23, "1", xYIZbC6jGa(dateTime));
													HbCZU8RhN9(registryKey23, "3", ziZZT2CI8c("10000000"));
													num22 = 1;
													num23 = (bgBdBH5pxo = num21);
													facnmA6wsM(registryKey23, (string)UOe7d5YrBG(new string[5]
													{
														text26,
														"{",
														(string)ikM7VSuMw2(kTE7IH5sVM(iRAdiqXSMr)),
														"}\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))
													}));
													eqOnGk0CYx(registryKey23, (string)UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text29)
													}));
												}
												continue;
											}
											try
											{
												int num70 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt4, num61 - 1);
												int num71 = 5;
												while (true)
												{
													int num72;
													int num73;
													switch (num71)
													{
													case 3:
														array14 = (string[])esTZwDn2Jq(registryKey25);
														goto case 2;
													default:
														num72 = 2;
														goto IL_4c7f;
													case 0:
													case 1:
														if (e49ZBGMmeV(registryKey25) <= 0)
														{
															break;
														}
														num72 = 3;
														goto IL_4c7f;
													case 2:
														if (array14.Length <= 1)
														{
															break;
														}
														goto case 4;
													case 4:
													case 6:
														nfU7zfhDtn(registryKey25, array14[0]);
														num72 = 7;
														goto IL_4c7f;
													case 5:
														registryKey25 = (RegistryKey)EIQZjGmMVq(registryKey20, array13[num70]);
														F7kZFdhVaI();
														if (UxUZnbpqBs())
														{
															num72 = 6;
															goto IL_4c7f;
														}
														num73 = 0;
														if (!UxUZnbpqBs())
														{
															goto IL_4c83;
														}
														break;
													case 7:
														break;
														IL_4c7f:
														num73 = num72;
														goto IL_4c83;
													}
													break;
													IL_4c83:
													num71 = num73;
												}
												prLZy5YcCV(registryKey25);
											}
											catch
											{
											}
										}
									}
									catch
									{
									}
								}
							}
							if (cho5UFROF9sLAwOFtlX.foNFnqT7Qb)
							{
								try
								{
									string text31 = "Software\\CLASSES\\CID\\";
									string text32 = "Software\\CLASSES\\CLSID\\";
									RegistryKey currentUser15 = Registry.CurrentUser;
									RegistryKey registryKey26 = null;
									try
									{
										registryKey26 = (RegistryKey)WWQ7KUiJek(currentUser15, text31, _0020: false);
									}
									catch
									{
										registryKey26 = null;
									}
									DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt5 = new DAKmAlRlmGCl6NekJdt();
									int num74 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt5, 24);
									string[] array15 = new string[0];
									int num75 = 0;
									if (registryKey26 != null)
									{
										array15 = (string[])dmS77jMGQ9(registryKey26);
										num75 = array15.Length;
									}
									int num76 = 25;
									if (registryKey26 == null)
									{
										num74 = 0;
										num76 = 1;
									}
									if (num75 < 3)
									{
										num74 = 0;
										num76 = 1;
									}
									for (int n = 0; n < num76; n++)
									{
										if (n == num74)
										{
											string text33 = "{A3358E75-826A3-31A5-2C1E-14A484D53571}\\";
											RegistryKey currentUser16 = Registry.CurrentUser;
											RegistryKey registryKey27 = (RegistryKey)WWQ7KUiJek(currentUser16, He97cAMYH5(text31, text33, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											if (registryKey27 == null)
											{
												if (cTT7xossBy(UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text33)
												})))
												{
													Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text33)
													}), (string)He97cAMYH5(text31, text33, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												}
												else
												{
													try
													{
														currentUser16 = Registry.LocalMachine;
														registryKey27 = (RegistryKey)WWQ7KUiJek(currentUser16, He97cAMYH5(text31, text33, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
														_ = 1;
														int num77;
														if (!UxUZnbpqBs())
														{
															num77 = 2;
															if (false)
															{
																goto IL_4f6b;
															}
														}
														else
														{
															num77 = 3;
															if (!F7kZFdhVaI())
															{
																goto IL_4fb2;
															}
														}
														switch (num77)
														{
														case 0:
														case 2:
															break;
														default:
															goto IL_4fb2;
														}
														goto IL_4f6b;
														IL_4fb2:
														facnmA6wsM(registryKey27, (string)He97cAMYH5(text31, text33, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
														goto end_IL_4f25;
														IL_4f6b:
														if (registryKey27 != null)
														{
															goto IL_4fb2;
														}
														end_IL_4f25:;
													}
													catch
													{
													}
												}
											}
											string text34 = "{A3358E75-826A3-31A5-2C1E-14A484D53571}\\";
											RegistryKey currentUser17 = Registry.CurrentUser;
											RegistryKey registryKey28 = (RegistryKey)WWQ7KUiJek(currentUser17, He97cAMYH5(text31, text34, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
											bool flag14 = false;
											if (registryKey28 == null)
											{
												flag14 = true;
												registryKey28 = (RegistryKey)WWQ7KUiJek(currentUser17, He97cAMYH5(text32, text34, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
											}
											if (registryKey28 == null)
											{
												currentUser17 = Registry.CurrentUser;
												registryKey28 = (RegistryKey)xsaZHROCTh(currentUser17, He97cAMYH5(text31, text34, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												HbCZU8RhN9(registryKey28, "2", xYIZbC6jGa(dateTime));
												DateTime dateTime5 = lJfnzeFXiC();
												if (WUjZ3k02Ov(dateTime5, cho5UFROF9sLAwOFtlX.OupF7JYZK4) >= 0)
												{
													flag6 = false;
													num43 = 0;
													if (bgBdBH5pxo == int.MaxValue)
													{
														bgBdBH5pxo = 0;
													}
													else if (!cho5UFROF9sLAwOFtlX.cutFceAUre)
													{
														bgBdBH5pxo = 0;
													}
												}
												else
												{
													TimeSpan timeSpan3 = cho5UFROF9sLAwOFtlX.OupF7JYZK4.Subtract(lJfnzeFXiC());
													num43 = timeSpan3.Days;
													if (bgBdBH5pxo == int.MaxValue)
													{
														bgBdBH5pxo = timeSpan3.Days;
													}
													else if (cho5UFROF9sLAwOFtlX.cutFceAUre)
													{
														if (timeSpan3.Days > bgBdBH5pxo)
														{
															bgBdBH5pxo = timeSpan3.Days;
														}
													}
													else if (timeSpan3.Days < bgBdBH5pxo)
													{
														bgBdBH5pxo = timeSpan3.Days;
													}
												}
												eqOnGk0CYx(registryKey28, (string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text34)
												}));
												continue;
											}
											string text35 = (string)nfU7zfhDtn(registryKey28, "2");
											DateTime dateTime6 = IuEZArbHAo(text35);
											if (flag14)
											{
												currentUser17 = Registry.CurrentUser;
												registryKey28 = (RegistryKey)xsaZHROCTh(currentUser17, He97cAMYH5(text31, text34, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
												HbCZU8RhN9(registryKey28, "2", xYIZbC6jGa(dateTime6));
											}
											if (WUjZ3k02Ov(dateTime, dateTime6) >= 0)
											{
												HbCZU8RhN9(registryKey28, "2", xYIZbC6jGa(dateTime));
												dateTime6 = dateTime;
											}
											if (WUjZ3k02Ov(dateTime6, cho5UFROF9sLAwOFtlX.OupF7JYZK4) >= 0)
											{
												flag6 = false;
												num43 = 0;
												if (bgBdBH5pxo == int.MaxValue)
												{
													bgBdBH5pxo = 0;
												}
												else if (!cho5UFROF9sLAwOFtlX.cutFceAUre)
												{
													bgBdBH5pxo = 0;
												}
											}
											else
											{
												TimeSpan timeSpan4 = cho5UFROF9sLAwOFtlX.OupF7JYZK4.Subtract(lJfnzeFXiC());
												num43 = timeSpan4.Days;
												if (bgBdBH5pxo == int.MaxValue)
												{
													bgBdBH5pxo = timeSpan4.Days;
												}
												else if (cho5UFROF9sLAwOFtlX.cutFceAUre)
												{
													if (timeSpan4.Days > bgBdBH5pxo)
													{
														bgBdBH5pxo = timeSpan4.Days;
													}
												}
												else if (timeSpan4.Days < bgBdBH5pxo)
												{
													bgBdBH5pxo = timeSpan4.Days;
												}
											}
											eqOnGk0CYx(registryKey28, (string)UOe7d5YrBG(new string[5]
											{
												(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
												"\\Isolated Storage\\",
												(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
												"\\",
												(string)ikM7VSuMw2(text34)
											}));
											continue;
										}
										try
										{
											int num78 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt5, num75 - 1);
											int num79 = 5;
											while (true)
											{
												switch (num79)
												{
												case 4:
													nfU7zfhDtn(registryKey29, array16[0]);
													num79 = 7;
													continue;
												case 0:
												case 1:
													if (e49ZBGMmeV(registryKey29) <= 0)
													{
														break;
													}
													goto case 2;
												case 2:
												case 3:
													array16 = (string[])esTZwDn2Jq(registryKey29);
													goto case 6;
												default:
												{
													int num80 = 6;
													num79 = num80;
													continue;
												}
												case 5:
													registryKey29 = (RegistryKey)EIQZjGmMVq(registryKey26, array15[num78]);
													UxUZnbpqBs();
													num79 = ((!F7kZFdhVaI()) ? 3 : 0);
													continue;
												case 6:
													if (array16.Length > 1)
													{
														num79 = 4;
														continue;
													}
													break;
												case 7:
													break;
												}
												break;
											}
											prLZy5YcCV(registryKey29);
										}
										catch
										{
										}
									}
								}
								catch (Exception)
								{
								}
								if ((!flag2 || (flag2 && !flag)) && vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Trial_Days)
								{
									try
									{
										eam71y4ImO(SxSZdfiAVI);
									}
									catch
									{
									}
									try
									{
										int year5 = lJfnzeFXiC().Year;
										int month5 = lJfnzeFXiC().Month;
										DateTime dateTime4 = lJfnzeFXiC();
										uved3TZkvr = new DateTime(year5, month5, dateTime4.Day);
										F7kZFdhVaI();
										int num81;
										if (!UxUZnbpqBs())
										{
											num81 = 3;
											goto IL_5588;
										}
										int num82 = 2;
										goto IL_5584;
										IL_5584:
										num81 = num82;
										goto IL_5588;
										IL_5588:
										switch (num81)
										{
										default:
										{
											int year6 = dateTime4.Year;
											int month6 = lJfnzeFXiC().Month;
											dateTime4 = lJfnzeFXiC();
											KrxdOjGkHP = new DateTime(year6, month6, dateTime4.Day);
											num82 = 4;
											if (!UxUZnbpqBs())
											{
												break;
											}
											goto case 0;
										}
										case 0:
										case 3:
											dateTime4 = lJfnzeFXiC();
											goto default;
										case 4:
											SxSZdfiAVI = new Timer(vq3n1XCIBP, null, 60000, 60000);
											goto end_IL_54e1;
										}
										goto IL_5584;
										end_IL_54e1:;
									}
									catch
									{
									}
								}
							}
							if (cho5UFROF9sLAwOFtlX.zXTnA19qm9)
							{
								if (!q4Ydq49pif)
								{
									q4Ydq49pif = true;
									try
									{
										string text36 = "Software\\CLASSES\\CID\\";
										string text37 = "Software\\CLASSES\\CLSID\\";
										RegistryKey currentUser18 = Registry.CurrentUser;
										RegistryKey registryKey30 = null;
										try
										{
											registryKey30 = (RegistryKey)WWQ7KUiJek(currentUser18, text36, _0020: false);
										}
										catch
										{
											registryKey30 = null;
										}
										DAKmAlRlmGCl6NekJdt dAKmAlRlmGCl6NekJdt6 = new DAKmAlRlmGCl6NekJdt();
										int num83 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt6, 24);
										string[] array17 = new string[0];
										int num84 = 0;
										if (registryKey30 != null)
										{
											array17 = (string[])dmS77jMGQ9(registryKey30);
											num84 = array17.Length;
										}
										int num85 = 25;
										if (registryKey30 == null)
										{
											num83 = 0;
											num85 = 1;
										}
										if (num84 < 3)
										{
											num83 = 0;
											num85 = 1;
										}
										for (int num86 = 0; num86 < num85; num86++)
										{
											if (num86 == num83)
											{
												string text38 = "{D3558E25-821F3-72C3-8A52-54A482A54739}\\";
												RegistryKey currentUser19 = Registry.CurrentUser;
												RegistryKey registryKey31 = (RegistryKey)WWQ7KUiJek(currentUser19, He97cAMYH5(text36, text38, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												if (registryKey31 == null)
												{
													if (cTT7xossBy(UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text38)
													})))
													{
														Rvmnvw3OdB((string)UOe7d5YrBG(new string[5]
														{
															(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
															"\\Isolated Storage\\",
															(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
															"\\",
															(string)ikM7VSuMw2(text38)
														}), (string)He97cAMYH5(text36, text38, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													}
													else
													{
														try
														{
															currentUser19 = Registry.LocalMachine;
															registryKey31 = (RegistryKey)WWQ7KUiJek(currentUser19, He97cAMYH5(text36, text38, EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))), _0020: false);
															F7kZFdhVaI();
															switch (UxUZnbpqBs() ? 3 : 2)
															{
															case 0:
															case 2:
																if (registryKey31 != null)
																{
																	break;
																}
																goto end_IL_57b8;
															}
															facnmA6wsM(registryKey31, (string)He97cAMYH5(text36, text38, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
															end_IL_57b8:;
														}
														catch
														{
														}
													}
												}
												string text39 = "{D3558E25-821F3-72C3-8A52-54A482A54739}\\";
												RegistryKey currentUser20 = Registry.CurrentUser;
												RegistryKey registryKey32 = (RegistryKey)WWQ7KUiJek(currentUser20, He97cAMYH5(text36, text39, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: true);
												bool flag15 = false;
												if (registryKey32 == null)
												{
													flag15 = true;
													registryKey32 = (RegistryKey)WWQ7KUiJek(currentUser20, He97cAMYH5(text37, text39, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												}
												if (registryKey32 == null)
												{
													currentUser20 = Registry.CurrentUser;
													registryKey32 = (RegistryKey)xsaZHROCTh(currentUser20, He97cAMYH5(text36, text39, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													HbCZU8RhN9(registryKey32, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
													if (pKxd863DTq > cho5UFROF9sLAwOFtlX.NpnnbnL52a)
													{
														flag7 = false;
														pKxd863DTq = cho5UFROF9sLAwOFtlX.NpnnbnL52a + 1;
														num53 = 0;
													}
													else
													{
														num53 = cho5UFROF9sLAwOFtlX.NpnnbnL52a - pKxd863DTq;
													}
													eqOnGk0CYx(registryKey32, (string)UOe7d5YrBG(new string[5]
													{
														(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
														"\\Isolated Storage\\",
														(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
														"\\",
														(string)ikM7VSuMw2(text39)
													}));
													continue;
												}
												string text40 = (string)nfU7zfhDtn(registryKey32, "2");
												pKxd863DTq = GOeZibcpkj(fdkZ80EJ62(text40));
												if (flag15)
												{
													currentUser20 = Registry.CurrentUser;
													registryKey32 = (RegistryKey)xsaZHROCTh(currentUser20, He97cAMYH5(text36, text39, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))));
													HbCZU8RhN9(registryKey32, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
												}
												if (!flag8)
												{
													pKxd863DTq++;
													HbCZU8RhN9(registryKey32, "2", ziZZT2CI8c(pKxd863DTq.ToString()));
												}
												if (pKxd863DTq > cho5UFROF9sLAwOFtlX.NpnnbnL52a)
												{
													flag7 = false;
													pKxd863DTq = cho5UFROF9sLAwOFtlX.NpnnbnL52a + 1;
													num53 = 0;
												}
												else
												{
													num53 = cho5UFROF9sLAwOFtlX.NpnnbnL52a - pKxd863DTq;
												}
												eqOnGk0CYx(registryKey32, (string)UOe7d5YrBG(new string[5]
												{
													(string)FjQ7W4QXC5(Environment.SpecialFolder.CommonApplicationData),
													"\\Isolated Storage\\",
													(string)ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX))),
													"\\",
													(string)ikM7VSuMw2(text39)
												}));
												continue;
											}
											try
											{
												int num87 = rEd7nIEeWm(dAKmAlRlmGCl6NekJdt6, num84 - 1);
												int num88 = 4;
												while (true)
												{
													int num89;
													switch (num88)
													{
													case 2:
													case 5:
														array18 = (string[])esTZwDn2Jq(registryKey33);
														goto case 6;
													default:
														num89 = 6;
														goto IL_5b39;
													case 4:
														registryKey33 = (RegistryKey)WWQ7KUiJek(registryKey30, array17[num87], _0020: false);
														_ = 0;
														num88 = ((!F7kZFdhVaI()) ? 5 : 3);
														continue;
													case 1:
													case 3:
														if (e49ZBGMmeV(registryKey33) <= 0)
														{
															break;
														}
														goto case 2;
													case 0:
														nfU7zfhDtn(registryKey33, array18[0]);
														num89 = 7;
														if (!UxUZnbpqBs())
														{
															goto IL_5b39;
														}
														goto case 6;
													case 6:
														if (array18.Length <= 1)
														{
															break;
														}
														num89 = 0;
														if (false)
														{
															break;
														}
														goto IL_5b39;
													case 7:
														break;
														IL_5b39:
														num88 = num89;
														continue;
													}
													break;
												}
												prLZy5YcCV(registryKey33);
											}
											catch
											{
											}
										}
									}
									catch
									{
									}
								}
								else
								{
									try
									{
										string text41 = "Software\\CLASSES\\CID\\";
										string text42 = "Software\\CLASSES\\CLSID\\";
										int num90 = 5;
										if (false)
										{
											goto IL_5c44;
										}
										goto IL_5d41;
										IL_5c44:
										pKxd863DTq = cho5UFROF9sLAwOFtlX.NpnnbnL52a + 1;
										int num91 = 6;
										goto IL_5d3d;
										IL_5d3d:
										num90 = num91;
										goto IL_5d41;
										IL_5d41:
										while (true)
										{
											switch (num90)
											{
											case 10:
											case 12:
												break;
											case 11:
												goto IL_5c5c;
											case 0:
											case 1:
												goto IL_5c77;
											case 6:
												num53 = 0;
												num90 = 14;
												continue;
											case 5:
												text43 = "{D3558E25-821F3-72C3-8A52-54A482A54739}\\";
												UxUZnbpqBs();
												if (F7kZFdhVaI())
												{
													num91 = 0;
													goto IL_5d3d;
												}
												num90 = 12;
												if (F7kZFdhVaI())
												{
													continue;
												}
												goto case 3;
											case 2:
												text44 = (string)nfU7zfhDtn(registryKey34, "2");
												num91 = 3;
												goto IL_5d3d;
											case 7:
												registryKey34 = (RegistryKey)WWQ7KUiJek(currentUser21, He97cAMYH5(text41, text43, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												num91 = 8;
												goto IL_5d3d;
											case 3:
												pKxd863DTq = GOeZibcpkj(fdkZ80EJ62(text44));
												num90 = 11;
												if (true)
												{
													continue;
												}
												goto case 9;
											case 9:
												if (registryKey34 != null)
												{
													goto case 2;
												}
												goto end_IL_5c25;
											default:
												num90 = 2;
												if (0 == 0)
												{
													continue;
												}
												goto case 8;
											case 8:
												if (registryKey34 != null)
												{
													goto case 9;
												}
												num90 = 4;
												if (true)
												{
													continue;
												}
												goto case 13;
											case 13:
												flag7 = false;
												break;
											case 4:
												registryKey34 = (RegistryKey)WWQ7KUiJek(currentUser21, He97cAMYH5(text42, text43, ikM7VSuMw2(EZb7uuKPbc(Hk17CvYR8I(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX)))), _0020: false);
												num91 = 9;
												goto IL_5d3d;
											case 14:
												goto end_IL_5c25;
											}
											break;
											IL_5c77:
											currentUser21 = Registry.CurrentUser;
											num91 = 7;
											goto IL_5d3d;
										}
										goto IL_5c44;
										IL_5c5c:
										if (pKxd863DTq > cho5UFROF9sLAwOFtlX.NpnnbnL52a)
										{
											num91 = 13;
											goto IL_5d3d;
										}
										num53 = cho5UFROF9sLAwOFtlX.NpnnbnL52a - pKxd863DTq;
										end_IL_5c25:;
									}
									catch
									{
									}
								}
							}
							if (KGeZ7JjGUf.cutFceAUre)
							{
								if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3)
								{
									flag13 = false;
								}
								if (cho5UFROF9sLAwOFtlX.foNFnqT7Qb)
								{
									flag13 = false;
								}
								if (cho5UFROF9sLAwOFtlX.zXTnA19qm9)
								{
									flag13 = false;
								}
								if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3 && flag5)
								{
									flag13 = true;
								}
								if (cho5UFROF9sLAwOFtlX.foNFnqT7Qb && flag6)
								{
									flag13 = true;
								}
								if (cho5UFROF9sLAwOFtlX.zXTnA19qm9 && flag7)
								{
									flag13 = true;
								}
							}
							else
							{
								if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3 && !flag5)
								{
									flag13 = false;
								}
								if (cho5UFROF9sLAwOFtlX.foNFnqT7Qb && !flag6)
								{
									flag13 = false;
								}
								if (cho5UFROF9sLAwOFtlX.zXTnA19qm9 && !flag7)
								{
									flag13 = false;
								}
							}
						}
						if (flag9 && !cho5UFROF9sLAwOFtlX.yHIFuxSHMY)
						{
							flag13 = false;
						}
					}
					if (cho5UFROF9sLAwOFtlX.yBCn8T5BwI)
					{
						string text45 = (string)XLmZk3Q8L9(aMwZOalUDi());
						Process[] array19 = (Process[])NpeZqvHGNw(text45);
						if (array19.Length > cho5UFROF9sLAwOFtlX.xewni3AUVU)
						{
							try
							{
								if (cho5UFROF9sLAwOFtlX.N3CFFwxBUW)
								{
									if (cho5UFROF9sLAwOFtlX.Qi0SS84XGq)
									{
										try
										{
											if (!flag2)
											{
												JhYZlhOoRI(lSfgApatkdxsVcGcrktoFd);
											}
										}
										catch
										{
										}
									}
									ConstructorInfo constructor = oMFZIFiToV.GetConstructor(new Type[0]);
									object target = HqWZ5kkQpr(constructor, new object[0]);
									oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
									oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
									oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
									string uOGnPep0WD = cho5UFROF9sLAwOFtlX.uOGnPep0WD;
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[current_minutes_days]", num22.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[expdate_days_left]", num43.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[minutes_days_left]", num23.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[uses_left]", num53.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[max_minutes_days]", num21.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[max_uses]", SkJdUn89rC.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[max_processes]", FN6dAJOQIU.ToString());
									uOGnPep0WD = (string)BomZJ7MlUF(uOGnPep0WD, "[current_uses]", pKxd863DTq.ToString());
									oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { uOGnPep0WD });
									try
									{
										oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target, new object[0]);
									}
									catch
									{
									}
								}
								Eg6nnTmVUE(EqNn7Xb8IQ(), 1);
								return new yjrdOSRJFE7MUYlprgs(this, "");
							}
							catch
							{
							}
						}
					}
					if (cho5UFROF9sLAwOFtlX.Qi0SS84XGq)
					{
						try
						{
							if (!flag2)
							{
								JhYZlhOoRI(lSfgApatkdxsVcGcrktoFd);
							}
						}
						catch
						{
						}
					}
					hF1Z27vQTW(flag4);
					if (cho5UFROF9sLAwOFtlX.YQ5FhTge0U)
					{
						Oto7Z7V6UU();
						LZFZ9PhtsX(RLSZPpVKQe(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU));
					}
					try
					{
						H2MZXYOr0j(cho5UFROF9sLAwOFtlX.wyanD3grGI);
					}
					catch
					{
					}
					if (vBgZzw5HBg != null)
					{
						DcVZLvPTIm(NgqZ6DRl3y());
						IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)ItlZxbqE2x(vBgZzw5HBg.CEmnf2JgIw);
						while (zN9ZDhct6M(dictionaryEnumerator))
						{
							TgsZoy7r4A(NgqZ6DRl3y(), p0lZ0DYvus(dictionaryEnumerator).ToString(), KfWZrA1iCH(dictionaryEnumerator).ToString());
						}
					}
					n44Z4EVlfY(cho5UFROF9sLAwOFtlX.yC6nNVy9C3);
					keDZh31bOm(cho5UFROF9sLAwOFtlX.MXPneVeslw);
					if (cho5UFROF9sLAwOFtlX.sWRnR4B97W == VKejWURPpCLXOI9Vvt6.Trial_Days)
					{
						syrZWkLh6d(VKejWURPpCLXOI9Vvt6.Trial_Days);
						GScZYe49HZ(num22);
					}
					else
					{
						syrZWkLh6d(VKejWURPpCLXOI9Vvt6.Runtime_Minutes);
						GScZYe49HZ(0);
					}
					try
					{
						UfeZgtrNOT(cho5UFROF9sLAwOFtlX.YrvFdAMWN9);
						_ = 1;
						switch (UxUZnbpqBs() ? 3 : 2)
						{
						case 0:
						case 2:
							FLqZfmGAvK(cho5UFROF9sLAwOFtlX.foNFnqT7Qb);
							break;
						}
						weIZaN5OCH(cho5UFROF9sLAwOFtlX.OupF7JYZK4);
					}
					catch
					{
					}
					try
					{
						cufZpTUWsd(cho5UFROF9sLAwOFtlX.zXTnA19qm9);
						F7kZFdhVaI();
						int num92;
						if (!UxUZnbpqBs())
						{
							num92 = 2;
							if (!F7kZFdhVaI())
							{
								goto IL_6380;
							}
						}
						else
						{
							num92 = 3;
						}
						switch (num92)
						{
						case 0:
						case 2:
							OTEZmy8STt(cho5UFROF9sLAwOFtlX.NpnnbnL52a);
							break;
						}
						goto IL_6380;
						IL_6380:
						I32ZQGRKat(pKxd863DTq);
					}
					catch
					{
					}
					try
					{
						fDNZGqBygK(cho5UFROF9sLAwOFtlX.yBCn8T5BwI);
						FCGZv3xZeP(cho5UFROF9sLAwOFtlX.xewni3AUVU);
					}
					catch
					{
					}
					try
					{
						fbBZM1xbXh(YLndJEEIRK);
					}
					catch
					{
					}
					bool flag16 = false;
					if (!flag4 && !flag9 && !cho5UFROF9sLAwOFtlX.yHIFuxSHMY)
					{
						try
						{
							if (KGeZ7JjGUf.oQ8FVGYndE)
							{
								if (KGeZ7JjGUf.siLnBvWZ9O && P_0.Length == 1 && vtVd5w5gZP == null)
								{
									vtVd5w5gZP = new CQDbE7R2InRecMGbvnf();
								}
								flag16 = true;
								ConstructorInfo constructor2 = oMFZIFiToV.GetConstructor(new Type[0]);
								object target2 = HqWZ5kkQpr(constructor2, new object[0]);
								oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target2, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
								oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target2, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
								oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target2, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
								string rqLn52aiA = cho5UFROF9sLAwOFtlX.rqLn52aiA8;
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[current_minutes_days]", num22.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[minutes_days_left]", num23.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[expdate_days_left]", num43.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[uses_left]", num53.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[max_minutes_days]", num21.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[max_uses]", SkJdUn89rC.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[max_processes]", FN6dAJOQIU.ToString());
								rqLn52aiA = (string)BomZJ7MlUF(rqLn52aiA, "[current_uses]", pKxd863DTq.ToString());
								oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target2, new object[1] { rqLn52aiA });
								try
								{
									oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target2, new object[0]);
								}
								catch
								{
								}
							}
							if (T1c7AL1acx(cho5UFROF9sLAwOFtlX.acGFZJkZX9) > 0)
							{
								string text46 = (string)CbQZsVF97N(cho5UFROF9sLAwOFtlX.acGFZJkZX9);
								string text47 = "";
								try
								{
									int num93 = YRDZEPYUgQ(by5Z1rUPPi(text46), ".EXE ");
									UxUZnbpqBs();
									int num94;
									if (F7kZFdhVaI())
									{
										num94 = 3;
									}
									else
									{
										num94 = 2;
										if (false)
										{
											goto IL_66a9;
										}
									}
									goto IL_6677;
									IL_66a9:
									text47 = (string)CbQZsVF97N(R3YZCwn7ef(text46, num93 + 5));
									num94 = 4;
									goto IL_6677;
									IL_6677:
									switch (num94)
									{
									case 0:
									case 3:
										if (num93 > 0)
										{
											break;
										}
										goto end_IL_6633;
									case 4:
										text46 = (string)CbQZsVF97N(zA6ZuPa6yP(text46, 0, num93 + 5));
										goto end_IL_6633;
									}
									goto IL_66a9;
									end_IL_6633:;
								}
								catch
								{
								}
								try
								{
									int num95;
									if (cTT7xossBy(HJTZcpEkbW(text46)))
									{
										_ = 1;
										if (!UxUZnbpqBs())
										{
											num95 = 2;
										}
										else
										{
											int num96 = 3;
											num95 = num96;
										}
										goto IL_672e;
									}
									if (cTT7xossBy(He97cAMYH5(l3n76Jli9i(HAo7UE7j8C()), "\\", xZ5ZKa9g0c(text46))))
									{
										num95 = 4;
										goto IL_672e;
									}
									goto end_IL_66ec;
									IL_672e:
									switch (num95)
									{
									case 0:
									case 2:
										text46 = (string)HJTZcpEkbW(text46);
										break;
									case 3:
										break;
									case 4:
										text46 = (string)He97cAMYH5(l3n76Jli9i(HAo7UE7j8C()), "\\", xZ5ZKa9g0c(text46));
										break;
									}
									end_IL_66ec:;
								}
								catch
								{
								}
								try
								{
									int num97;
									if (T1c7AL1acx(text47) == 0)
									{
										_ = 0;
										if (F7kZFdhVaI())
										{
											num97 = 2;
											goto IL_67f6;
										}
										num97 = 3;
										if (0 == 0)
										{
											goto IL_67f6;
										}
									}
									else
									{
										h2jZSe8Jq4(text46, text47);
									}
									goto end_IL_67ba;
									IL_67f6:
									switch (num97)
									{
									case 0:
									case 2:
										nhOZVjoWxm(text46);
										break;
									case 3:
										break;
									}
									end_IL_67ba:;
								}
								catch
								{
								}
							}
							Eg6nnTmVUE(EqNn7Xb8IQ(), 1);
							return new yjrdOSRJFE7MUYlprgs(this, "");
						}
						catch
						{
						}
					}
					if (cho5UFROF9sLAwOFtlX.foNFnqT7Qb && !flag13 && !flag6)
					{
						try
						{
							if (KGeZ7JjGUf.lkEnkclQJs && !flag16)
							{
								flag16 = true;
								ConstructorInfo constructor3 = oMFZIFiToV.GetConstructor(new Type[0]);
								object target3 = HqWZ5kkQpr(constructor3, new object[0]);
								oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target3, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
								oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target3, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
								oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target3, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
								string wgcnqBy8wZ = cho5UFROF9sLAwOFtlX.wgcnqBy8wZ;
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[current_minutes_days]", num22.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[minutes_days_left]", num23.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[expdate_days_left]", num43.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[uses_left]", num53.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[max_minutes_days]", num21.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[max_uses]", SkJdUn89rC.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[max_processes]", FN6dAJOQIU.ToString());
								wgcnqBy8wZ = (string)BomZJ7MlUF(wgcnqBy8wZ, "[current_uses]", pKxd863DTq.ToString());
								oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target3, new object[1] { wgcnqBy8wZ });
								try
								{
									oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target3, new object[0]);
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					if (cho5UFROF9sLAwOFtlX.yC6nNVy9C3 && !flag13 && !flag5)
					{
						if (!cho5UFROF9sLAwOFtlX.yC6nNVy9C3 || cho5UFROF9sLAwOFtlX.sWRnR4B97W != VKejWURPpCLXOI9Vvt6.Runtime_Minutes)
						{
							try
							{
								if (KGeZ7JjGUf.r6hn3LRn7c && !flag16)
								{
									flag16 = true;
									ConstructorInfo constructor4 = oMFZIFiToV.GetConstructor(new Type[0]);
									object target4 = HqWZ5kkQpr(constructor4, new object[0]);
									oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target4, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
									oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target4, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
									oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target4, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
									string vm0nJBFmnW = cho5UFROF9sLAwOFtlX.Vm0nJBFmnW;
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[current_minutes_days]", num22.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[minutes_days_left]", num23.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[expdate_days_left]", num43.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[uses_left]", num53.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[max_minutes_days]", num21.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[max_uses]", SkJdUn89rC.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[max_processes]", FN6dAJOQIU.ToString());
									vm0nJBFmnW = (string)BomZJ7MlUF(vm0nJBFmnW, "[current_uses]", pKxd863DTq.ToString());
									oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target4, new object[1] { vm0nJBFmnW });
									try
									{
										oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target4, new object[0]);
									}
									catch
									{
									}
								}
							}
							catch
							{
							}
						}
						else
						{
							flag13 = true;
						}
					}
					if (cho5UFROF9sLAwOFtlX.vfonO4RmeB && !flag13 && !flag7)
					{
						try
						{
							if (KGeZ7JjGUf.vfonO4RmeB && !flag16)
							{
								flag16 = true;
								if (!kRwdlN0qSx)
								{
									kRwdlN0qSx = true;
									ConstructorInfo constructor5 = oMFZIFiToV.GetConstructor(new Type[0]);
									object target5 = HqWZ5kkQpr(constructor5, new object[0]);
									oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target5, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
									oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target5, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
									oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target5, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
									string rsNn23JuQ = cho5UFROF9sLAwOFtlX.rsNn23JuQ0;
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[current_minutes_days]", num22.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[minutes_days_left]", num23.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[expdate_days_left]", num43.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[uses_left]", num53.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[max_minutes_days]", num21.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[max_uses]", SkJdUn89rC.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[max_processes]", FN6dAJOQIU.ToString());
									rsNn23JuQ = (string)BomZJ7MlUF(rsNn23JuQ, "[current_uses]", pKxd863DTq.ToString());
									oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target5, new object[1] { rsNn23JuQ });
									try
									{
										oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target5, new object[0]);
									}
									catch
									{
									}
								}
							}
						}
						catch
						{
						}
					}
					if (!flag4 && cho5UFROF9sLAwOFtlX.G52FKFju2c && (cho5UFROF9sLAwOFtlX.foNFnqT7Qb || cho5UFROF9sLAwOFtlX.yC6nNVy9C3 || cho5UFROF9sLAwOFtlX.zXTnA19qm9 || cho5UFROF9sLAwOFtlX.YrvFdAMWN9 || !cho5UFROF9sLAwOFtlX.yHIFuxSHMY))
					{
						try
						{
							bool flag17 = true;
							if (KGeZ7JjGUf.rCxntfAM26 != -1 && bgBdBH5pxo > KGeZ7JjGUf.rCxntfAM26)
							{
								flag17 = false;
							}
							if (flag17 && !flag16)
							{
								flag16 = true;
								if (!flag2)
								{
									ConstructorInfo constructor6 = oMFZIFiToV.GetConstructor(new Type[0]);
									object target6 = HqWZ5kkQpr(constructor6, new object[0]);
									oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target6, new object[1] { cho5UFROF9sLAwOFtlX.vLYnwvkxLS });
									oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target6, new object[1] { cho5UFROF9sLAwOFtlX.VNan9a4fi0 });
									oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target6, new object[1] { cho5UFROF9sLAwOFtlX.xAXnXmGuSu });
									string uQTnljDqyL = cho5UFROF9sLAwOFtlX.UQTnljDqyL;
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[current_minutes_days]", num22.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[minutes_days_left]", num23.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[expdate_days_left]", num43.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[uses_left]", num53.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[max_minutes_days]", num21.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[max_uses]", SkJdUn89rC.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[max_processes]", FN6dAJOQIU.ToString());
									uQTnljDqyL = (string)BomZJ7MlUF(uQTnljDqyL, "[current_uses]", pKxd863DTq.ToString());
									oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target6, new object[1] { uQTnljDqyL });
									try
									{
										oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target6, new object[0]);
									}
									catch
									{
									}
								}
							}
						}
						catch (Exception)
						{
						}
					}
					if (!flag4 && cho5UFROF9sLAwOFtlX.yC6nNVy9C3 && (!flag2 || (flag2 && !flag)))
					{
						if (cho5UFROF9sLAwOFtlX.sWRnR4B97W == VKejWURPpCLXOI9Vvt6.Runtime_Minutes)
						{
							try
							{
								eam71y4ImO(JxPZZ1iRiF);
							}
							catch
							{
							}
							JxPZZ1iRiF = new Timer(thSnsTtGjI, null, num21 * 60000, num21 * 60000);
						}
						if (vBgZzw5HBg.VNHnYJ2hc1 == VKejWURPpCLXOI9Vvt6.Trial_Days)
						{
							try
							{
								eam71y4ImO(SxSZdfiAVI);
							}
							catch
							{
							}
							try
							{
								int year7 = lJfnzeFXiC().Year;
								int month7 = lJfnzeFXiC().Month;
								DateTime dateTime4 = lJfnzeFXiC();
								uved3TZkvr = new DateTime(year7, month7, dateTime4.Day);
								_ = 1;
								int num98;
								if (!UxUZnbpqBs())
								{
									num98 = 3;
									if (1 == 0)
									{
										goto IL_7234;
									}
								}
								else
								{
									num98 = 2;
								}
								goto IL_7249;
								IL_7249:
								switch (num98)
								{
								case 0:
								case 3:
									break;
								default:
									goto IL_7276;
								case 4:
									SxSZdfiAVI = new Timer(vq3n1XCIBP, null, 60000, 60000);
									goto end_IL_71e5;
								}
								goto IL_7234;
								IL_7276:
								do
								{
									int year8 = dateTime4.Year;
									int month8 = lJfnzeFXiC().Month;
									dateTime4 = lJfnzeFXiC();
									KrxdOjGkHP = new DateTime(year8, month8, dateTime4.Day);
									num98 = 4;
								}
								while (UxUZnbpqBs());
								goto IL_7249;
								IL_7234:
								dateTime4 = lJfnzeFXiC();
								goto IL_7276;
								end_IL_71e5:;
							}
							catch
							{
							}
						}
					}
					if (!flag13)
					{
						if (T1c7AL1acx(cho5UFROF9sLAwOFtlX.acGFZJkZX9) > 0)
						{
							string text48 = (string)CbQZsVF97N(cho5UFROF9sLAwOFtlX.acGFZJkZX9);
							string text49 = "";
							try
							{
								int num99 = YRDZEPYUgQ(by5Z1rUPPi(text48), ".EXE ");
								_ = 1;
								int num100;
								if (!UxUZnbpqBs())
								{
									num100 = 2;
									goto IL_737b;
								}
								int num101 = 3;
								goto IL_7373;
								IL_7373:
								int num102 = num101;
								num100 = num102;
								goto IL_737b;
								IL_737b:
								switch (num100)
								{
								default:
									text49 = (string)CbQZsVF97N(R3YZCwn7ef(text48, num99 + 5));
									num101 = 4;
									break;
								case 0:
								case 2:
									if (num99 > 0)
									{
										goto default;
									}
									goto end_IL_731b;
								case 4:
									text48 = (string)CbQZsVF97N(zA6ZuPa6yP(text48, 0, num99 + 5));
									goto end_IL_731b;
								}
								goto IL_7373;
								end_IL_731b:;
							}
							catch
							{
							}
							try
							{
								int num103;
								if (cTT7xossBy(HJTZcpEkbW(text48)))
								{
									_ = 1;
									num103 = (UxUZnbpqBs() ? 3 : 2);
									goto IL_7409;
								}
								if (cTT7xossBy(He97cAMYH5(l3n76Jli9i(HAo7UE7j8C()), "\\", xZ5ZKa9g0c(text48))))
								{
									num103 = 4;
									goto IL_7409;
								}
								goto end_IL_73c7;
								IL_7409:
								switch (num103)
								{
								case 0:
								case 2:
									text48 = (string)HJTZcpEkbW(text48);
									break;
								case 3:
									break;
								case 4:
									text48 = (string)He97cAMYH5(l3n76Jli9i(HAo7UE7j8C()), "\\", xZ5ZKa9g0c(text48));
									break;
								}
								end_IL_73c7:;
							}
							catch
							{
							}
							try
							{
								if (T1c7AL1acx(text49) == 0)
								{
									_ = 0;
									switch ((!F7kZFdhVaI()) ? 3 : 2)
									{
									case 0:
									case 2:
										nhOZVjoWxm(text48);
										break;
									case 3:
										break;
									}
								}
								else
								{
									h2jZSe8Jq4(text48, text49);
								}
							}
							catch
							{
							}
						}
						if (cho5UFROF9sLAwOFtlX.siLnBvWZ9O)
						{
							Eg6nnTmVUE(EqNn7Xb8IQ(), 1);
							return new yjrdOSRJFE7MUYlprgs(this, "");
						}
					}
				}
				catch (Exception ex4)
				{
					if (cho5UFROF9sLAwOFtlX != null && cho5UFROF9sLAwOFtlX.aaaFm8ZVvX != null && LHA754FQN3(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX) != null)
					{
						am17J5p7SK(LHA754FQN3(cho5UFROF9sLAwOFtlX.aaaFm8ZVvX));
					}
					throw ex4;
				}
				return new yjrdOSRJFE7MUYlprgs(this, "");
			case 0:
			case 9:
				Q51nIHGJLE();
				goto case 1;
			case 17:
				{
					flag = IlcndQkuv3();
					goto case 0;
				}
				IL_01e1:
				flag = false;
				num104 = 7;
				goto IL_007a;
				IL_007a:
				num = num104;
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void thSnsTtGjI(object P_0)
	{
		try
		{
			JxPZZ1iRiF.Dispose();
		}
		catch
		{
		}
		if (KGeZ7JjGUf.siLnBvWZ9O && vtVd5w5gZP == null)
		{
			vtVd5w5gZP = new CQDbE7R2InRecMGbvnf();
		}
		try
		{
			if (KGeZ7JjGUf.r6hn3LRn7c)
			{
				ConstructorInfo constructor = oMFZIFiToV.GetConstructor(new Type[0]);
				object target = constructor.Invoke(new object[0]);
				oMFZIFiToV.InvokeMember("MessageBoxCaption", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { KGeZ7JjGUf.vLYnwvkxLS });
				oMFZIFiToV.InvokeMember("MessageBoxGradientBegin", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { KGeZ7JjGUf.VNan9a4fi0 });
				oMFZIFiToV.InvokeMember("MessageBoxGradientEnd", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { KGeZ7JjGUf.xAXnXmGuSu });
				string vm0nJBFmnW = KGeZ7JjGUf.Vm0nJBFmnW;
				vm0nJBFmnW = vm0nJBFmnW.Replace("[current_minutes_days]", NGGdTn0sg9.ToString());
				vm0nJBFmnW = vm0nJBFmnW.Replace("[max_minutes_days]", NGGdTn0sg9.ToString());
				vm0nJBFmnW = vm0nJBFmnW.Replace("[max_uses]", SkJdUn89rC.ToString());
				vm0nJBFmnW = vm0nJBFmnW.Replace("[max_processes]", FN6dAJOQIU.ToString());
				vm0nJBFmnW = vm0nJBFmnW.Replace("[current_uses]", pKxd863DTq.ToString());
				oMFZIFiToV.InvokeMember("MessageBoxText", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty, null, target, new object[1] { vm0nJBFmnW });
				try
				{
					oMFZIFiToV.InvokeMember("ShowDialog", BindingFlags.InvokeMethod, null, target, new object[0]);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		if (KGeZ7JjGUf.acGFZJkZX9.Length > 0)
		{
			string text = KGeZ7JjGUf.acGFZJkZX9.Trim();
			string text2 = "";
			try
			{
				int num = text.ToUpper().IndexOf(".EXE ");
				if (num > 0)
				{
					text2 = text.Substring(num + 5).Trim();
					text = text.Substring(0, num + 5).Trim();
				}
			}
			catch
			{
			}
			try
			{
				if (File.Exists(Path.GetFullPath(text)))
				{
					text = Path.GetFullPath(text);
				}
				else if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + Path.GetFileName(text)))
				{
					text = Path.GetDirectoryName(Application.ExecutablePath) + "\\" + Path.GetFileName(text);
				}
			}
			catch
			{
			}
			try
			{
				if (text2.Length == 0)
				{
					Process.Start(text);
				}
				else
				{
					Process.Start(text, text2);
				}
			}
			catch
			{
			}
		}
		if (KGeZ7JjGUf.siLnBvWZ9O)
		{
			Eg6nnTmVUE(EqNn7Xb8IQ(), 1);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vq3n1XCIBP(object P_0)
	{
		if (KrxdOjGkHP != new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day))
		{
			KrxdOjGkHP = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
			new iVOsCxRkcppgvwJONum().i5jnMYEAW8(new byte[1] { 1 });
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool jiVnEYc8BZ(string P_0, string P_1)
	{
		if (RXUkhqNGvOkyhdNo2dh.n8YCu0Ocy7(P_0, KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()).ToString() == P_1.ToString())
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool rcmnClVEjw(string P_0)
	{
		RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.bHfKYvUJ59();
		try
		{
			string text = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
			string text2 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text3 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text4 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text5 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text6 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text7 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
			string text8 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
			if (text8 == "{nohid-22222-10001-00000}")
			{
				text8 = text6;
			}
			string[] array = RXUkhqNGvOkyhdNo2dh.BiHCKS0Fta(P_0, KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()).Split(new char[1] { '|' });
			string text9 = array[1];
			string text10 = array[0] + array[2] + array[0] + array[2];
			bool flag = false;
			if (text9 == text || text9 == text2 || text9 == text3 || text9 == text4 || text9 == text5 || text9 == text6 || text9 == text7 || text9 == text8)
			{
				try
				{
					string text11 = "Software\\CLASSES\\CLSID\\";
					RegistryKey localMachine = Registry.LocalMachine;
					RegistryKey registryKey = localMachine.OpenSubKey(text11 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\", writable: false);
					if (registryKey != null)
					{
						flag = true;
					}
				}
				catch
				{
				}
				try
				{
					string text12 = "Software\\CLASSES\\CLSID\\";
					RegistryKey currentUser = Registry.CurrentUser;
					RegistryKey registryKey2 = currentUser.OpenSubKey(text12 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\", writable: false);
					if (registryKey2 != null)
					{
						flag = true;
					}
				}
				catch
				{
				}
				try
				{
					string text13 = "Software\\CLASSES\\CID\\";
					RegistryKey currentUser2 = Registry.CurrentUser;
					RegistryKey registryKey3 = currentUser2.OpenSubKey(text13 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\", writable: false);
					if (registryKey3 != null)
					{
						flag = true;
					}
				}
				catch
				{
				}
				try
				{
					string text14 = RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.YbDC3NKcLt("{O33BAC75-826F8-31C4-2C1E-14A484D53587}" + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()) + text9 + text10));
					if (Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Isolated Storage\\" + text14))
					{
						flag = true;
					}
				}
				catch
				{
				}
				if (flag)
				{
					return false;
				}
				try
				{
					string text15 = "Software\\CLASSES\\CLSID\\";
					RegistryKey localMachine2 = Registry.LocalMachine;
					localMachine2.CreateSubKey(text15 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\");
					localMachine2.Close();
				}
				catch
				{
				}
				try
				{
					string text16 = "Software\\CLASSES\\CLSID\\";
					RegistryKey currentUser3 = Registry.CurrentUser;
					currentUser3.CreateSubKey(text16 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\");
					currentUser3.Close();
				}
				catch
				{
				}
				try
				{
					string text17 = "Software\\CLASSES\\CID\\";
					RegistryKey currentUser4 = Registry.CurrentUser;
					currentUser4.CreateSubKey(text17 + "{" + text10 + "-826F8-31C4-2C1E-14A4" + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(text9) + "}\\");
					currentUser4.Close();
				}
				catch
				{
				}
				try
				{
					string text18 = RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.YbDC3NKcLt("{O33BAC75-826F8-31C4-2C1E-14A484D53587}" + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()) + text9 + text10));
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Isolated Storage\\" + text18);
				}
				catch
				{
				}
				try
				{
					string text19 = "Software\\CLASSES\\CLSID\\";
					string text20 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
					RegistryKey localMachine3 = Registry.LocalMachine;
					localMachine3.DeleteSubKey(text19 + text20 + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()), throwOnMissingSubKey: false);
				}
				catch
				{
				}
				try
				{
					string text21 = "Software\\CLASSES\\CLSID\\";
					string text22 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
					RegistryKey currentUser5 = Registry.CurrentUser;
					currentUser5.DeleteSubKey(text21 + text22 + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2())), throwOnMissingSubKey: false);
				}
				catch
				{
				}
				try
				{
					string text23 = "Software\\CLASSES\\CID\\";
					string text24 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
					RegistryKey currentUser6 = Registry.CurrentUser;
					currentUser6.DeleteSubKey(text23 + text24 + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2())), throwOnMissingSubKey: false);
				}
				catch
				{
				}
				try
				{
					string text25 = RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.YbDC3NKcLt("{Y3358E75-826A3-31A5-2C1E-14A484D53571}" + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2())));
					Directory.Delete(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Isolated Storage\\" + text25);
				}
				catch
				{
				}
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void R4tnuUl151(byte[] P_0)
	{
		wvrdy3ylTJ.ToString();
		new iVOsCxRkcppgvwJONum().i5jnMYEAW8(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string DJnncSbdNr()
	{
		string result = "";
		RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.bHfKYvUJ59();
		try
		{
			try
			{
				string text = "Software\\CLASSES\\CLSID\\";
				string text2 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
				RegistryKey localMachine = Registry.LocalMachine;
				localMachine.CreateSubKey(text + text2 + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2()));
			}
			catch
			{
			}
			try
			{
				string text3 = "Software\\CLASSES\\CID\\";
				string text4 = "{Y3358E75-826A3-31A5-2C1E-14A484D53571}\\";
				RegistryKey currentUser = Registry.CurrentUser;
				currentUser.CreateSubKey(text3 + text4 + RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2())));
			}
			catch
			{
			}
			try
			{
				string text5 = RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB(RXUkhqNGvOkyhdNo2dh.YbDC3NKcLt("{Y3358E75-826A3-31A5-2C1E-14A484D53571}" + RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK(KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2())));
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Isolated Storage\\" + text5);
			}
			catch
			{
			}
			try
			{
				string text6 = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(KGeZ7JjGUf.dTPnU3Lot8, KGeZ7JjGUf.EnbFzDUQin, KGeZ7JjGUf.MEmnT6j0EK, KGeZ7JjGUf.DGxFIMIkZU);
				result = RXUkhqNGvOkyhdNo2dh.n8YCu0Ocy7(text6, KGeZ7JjGUf.aaaFm8ZVvX.tmapPgbym2());
			}
			catch
			{
			}
		}
		catch
		{
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool DVfnKDx1Um(RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX P_0, byte[] P_1)
	{
		try
		{
			RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
			cho5UFROF9sLAwOFtlX.bqRScq1pEk(P_1, P_0.iLsS76ltss, P_0);
			bool flag = true;
			for (int i = 0; i < cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length; i++)
			{
				if (cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2()[i] != P_0.aaaFm8ZVvX.tmapPgbym2()[i])
				{
					flag = false;
				}
			}
			if (cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length < 32)
			{
				flag = false;
			}
			if (!flag)
			{
				cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
				return false;
			}
			if (cho5UFROF9sLAwOFtlX.VHrnrCgCLS)
			{
				iRAdiqXSMr = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
				ztRdtC0s4K = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				aXpdNMyFyB = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				KL0dRv8aMw = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				L2CdecFYOM = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				sVmdbYFmee = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				ej4dHH73PQ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
				xMJdj08gIZ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
				if (xMJdj08gIZ == "{nohid-22222-10001-00000}")
				{
					xMJdj08gIZ = sVmdbYFmee;
				}
				if (cho5UFROF9sLAwOFtlX.MN3noJPayh == null)
				{
					if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
					{
						if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
						{
							if (vBgZzw5HBg != null)
							{
								vBgZzw5HBg.r9hS0HTiT4();
							}
							vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
							try
							{
								YLndJEEIRK = P_1;
							}
							catch
							{
							}
							return true;
						}
						cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
						return false;
					}
					cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
					return false;
				}
				if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
				{
					if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
					{
						if (vBgZzw5HBg != null)
						{
							vBgZzw5HBg.r9hS0HTiT4();
						}
						vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
						try
						{
							YLndJEEIRK = P_1;
						}
						catch
						{
						}
						return true;
					}
					cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
					return false;
				}
				RXUkhqNGvOkyhdNo2dh.aPGyXIR88gCnauC251E aPGyXIR88gCnauC251E = RXUkhqNGvOkyhdNo2dh.RLSCvfoIVG();
				if (aPGyXIR88gCnauC251E.FZVBOdAhQa().Count != cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().Count)
				{
					cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
					return false;
				}
				for (int j = 0; j < aPGyXIR88gCnauC251E.FZVBOdAhQa().Count; j++)
				{
					RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv = aPGyXIR88gCnauC251E.FZVBOdAhQa().gx33I0bUfd(j);
					RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv2 = cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().gx33I0bUfd(j);
					if (y5fd7nRH6UXZRdylxv.Fip3lZe4g2() != y5fd7nRH6UXZRdylxv2.Fip3lZe4g2())
					{
						cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
						return false;
					}
					if (y5fd7nRH6UXZRdylxv.Name.Trim().ToString() != y5fd7nRH6UXZRdylxv2.Name.Trim().ToString())
					{
						cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
						return false;
					}
					for (int k = 0; k < y5fd7nRH6UXZRdylxv.Fip3lZe4g2(); k++)
					{
						if (y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
							.ToString() != y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
							.ToString())
						{
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
					}
				}
			}
			if (vBgZzw5HBg != null)
			{
				vBgZzw5HBg.r9hS0HTiT4();
			}
			vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
			try
			{
				YLndJEEIRK = P_1;
			}
			catch
			{
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool BwlnVkFwxm(RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX P_0, string P_1)
	{
		if (P_0.bIEFGZCK27.Length > 0 && P_0.bIEFGZCK27.IndexOf("*") < 0)
		{
			if (File.Exists(P_1 + "\\" + P_0.bIEFGZCK27))
			{
				try
				{
					RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
					cho5UFROF9sLAwOFtlX.OwfSuIXhT7(P_1 + "\\" + P_0.bIEFGZCK27, P_0.iLsS76ltss, P_0);
					bool flag = true;
					for (int i = 0; i < cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length; i++)
					{
						if (cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2()[i] != P_0.aaaFm8ZVvX.tmapPgbym2()[i])
						{
							flag = false;
						}
					}
					if (cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length < 32)
					{
						flag = false;
					}
					if (!flag)
					{
						cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
						return false;
					}
					if (cho5UFROF9sLAwOFtlX.VHrnrCgCLS)
					{
						iRAdiqXSMr = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
						ztRdtC0s4K = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						aXpdNMyFyB = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						KL0dRv8aMw = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						L2CdecFYOM = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						sVmdbYFmee = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						ej4dHH73PQ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						xMJdj08gIZ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
						if (xMJdj08gIZ == "{nohid-22222-10001-00000}")
						{
							xMJdj08gIZ = sVmdbYFmee;
						}
						if (cho5UFROF9sLAwOFtlX.MN3noJPayh == null)
						{
							if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
							{
								if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
								{
									if (vBgZzw5HBg != null)
									{
										vBgZzw5HBg.r9hS0HTiT4();
									}
									vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
									try
									{
										YLndJEEIRK = UiqnFyfk7D(P_1 + "\\" + P_0.bIEFGZCK27);
									}
									catch
									{
									}
									return true;
								}
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
						{
							if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
							{
								if (vBgZzw5HBg != null)
								{
									vBgZzw5HBg.r9hS0HTiT4();
								}
								vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
								try
								{
									YLndJEEIRK = UiqnFyfk7D(P_1 + "\\" + P_0.bIEFGZCK27);
								}
								catch
								{
								}
								return true;
							}
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						RXUkhqNGvOkyhdNo2dh.aPGyXIR88gCnauC251E aPGyXIR88gCnauC251E = RXUkhqNGvOkyhdNo2dh.RLSCvfoIVG();
						if (aPGyXIR88gCnauC251E.FZVBOdAhQa().Count != cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().Count)
						{
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						for (int j = 0; j < aPGyXIR88gCnauC251E.FZVBOdAhQa().Count; j++)
						{
							RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv = aPGyXIR88gCnauC251E.FZVBOdAhQa().gx33I0bUfd(j);
							RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv2 = cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().gx33I0bUfd(j);
							if (y5fd7nRH6UXZRdylxv.Fip3lZe4g2() != y5fd7nRH6UXZRdylxv2.Fip3lZe4g2())
							{
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							if (y5fd7nRH6UXZRdylxv.Name.Trim().ToString() != y5fd7nRH6UXZRdylxv2.Name.Trim().ToString())
							{
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							for (int k = 0; k < y5fd7nRH6UXZRdylxv.Fip3lZe4g2(); k++)
							{
								if (y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
									.ToString() != y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
									.ToString())
								{
									cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
									return false;
								}
							}
						}
					}
					if (vBgZzw5HBg != null)
					{
						vBgZzw5HBg.r9hS0HTiT4();
					}
					vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
					try
					{
						YLndJEEIRK = UiqnFyfk7D(P_1 + "\\" + P_0.bIEFGZCK27);
					}
					catch
					{
					}
					return true;
				}
				catch
				{
					return false;
				}
			}
			return false;
		}
		string searchPattern = "*.license";
		if (P_0.bIEFGZCK27.Length > 0)
		{
			searchPattern = P_0.bIEFGZCK27;
		}
		string[] files = Directory.GetFiles(P_1, searchPattern);
		for (int l = 0; l < files.Length; l++)
		{
			try
			{
				RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX2 = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
				cho5UFROF9sLAwOFtlX2.OwfSuIXhT7(files[l], P_0.iLsS76ltss, P_0);
				bool flag2 = true;
				for (int m = 0; m < cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2().Length; m++)
				{
					if (P_0.aaaFm8ZVvX.tmapPgbym2()[m] != cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2()[m])
					{
						flag2 = false;
					}
				}
				if (cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2().Length < 32)
				{
					flag2 = false;
				}
				if (!flag2)
				{
					cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
					continue;
				}
				if (cho5UFROF9sLAwOFtlX2.VHrnrCgCLS)
				{
					iRAdiqXSMr = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
					ztRdtC0s4K = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					aXpdNMyFyB = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					KL0dRv8aMw = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					L2CdecFYOM = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					sVmdbYFmee = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					ej4dHH73PQ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					xMJdj08gIZ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
					if (xMJdj08gIZ == "{nohid-22222-10001-00000}")
					{
						xMJdj08gIZ = sVmdbYFmee;
					}
					if (cho5UFROF9sLAwOFtlX2.MN3noJPayh == null)
					{
						if (cho5UFROF9sLAwOFtlX2.wyanD3grGI.Length > 0)
						{
							if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX2.wyanD3grGI, cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString())
							{
								if (vBgZzw5HBg != null)
								{
									vBgZzw5HBg.r9hS0HTiT4();
								}
								vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
								try
								{
									YLndJEEIRK = UiqnFyfk7D(files[l]);
								}
								catch
								{
								}
								return true;
							}
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					if (cho5UFROF9sLAwOFtlX2.wyanD3grGI.Length > 0)
					{
						if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX2.wyanD3grGI, cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString())
						{
							if (vBgZzw5HBg != null)
							{
								vBgZzw5HBg.r9hS0HTiT4();
							}
							vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
							try
							{
								YLndJEEIRK = UiqnFyfk7D(files[l]);
							}
							catch
							{
							}
							return true;
						}
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					RXUkhqNGvOkyhdNo2dh.aPGyXIR88gCnauC251E aPGyXIR88gCnauC251E2 = RXUkhqNGvOkyhdNo2dh.RLSCvfoIVG();
					if (aPGyXIR88gCnauC251E2.FZVBOdAhQa().Count != cho5UFROF9sLAwOFtlX2.MN3noJPayh.FZVBOdAhQa().Count)
					{
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					for (int n = 0; n < aPGyXIR88gCnauC251E2.FZVBOdAhQa().Count; n++)
					{
						RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv3 = aPGyXIR88gCnauC251E2.FZVBOdAhQa().gx33I0bUfd(n);
						RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv4 = cho5UFROF9sLAwOFtlX2.MN3noJPayh.FZVBOdAhQa().gx33I0bUfd(n);
						if (y5fd7nRH6UXZRdylxv3.Fip3lZe4g2() != y5fd7nRH6UXZRdylxv4.Fip3lZe4g2())
						{
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						if (y5fd7nRH6UXZRdylxv3.Name.Trim().ToString() != y5fd7nRH6UXZRdylxv4.Name.Trim().ToString())
						{
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						for (int num = 0; num < y5fd7nRH6UXZRdylxv3.Fip3lZe4g2(); num++)
						{
							if (y5fd7nRH6UXZRdylxv3.NcqVpM5Btr(num).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv4.NcqVpM5Btr(num).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv3.NcqVpM5Btr(num).Do9B9SMV5a().Trim()
								.ToString() != y5fd7nRH6UXZRdylxv4.NcqVpM5Btr(num).Do9B9SMV5a().Trim()
								.ToString())
							{
								cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
								return false;
							}
						}
					}
				}
				if (vBgZzw5HBg != null)
				{
					vBgZzw5HBg.r9hS0HTiT4();
				}
				vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
				try
				{
					YLndJEEIRK = UiqnFyfk7D(files[l]);
				}
				catch
				{
				}
				return true;
			}
			catch
			{
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool uULnSH6ufg(RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX P_0)
	{
		if (P_0.bIEFGZCK27.Length > 0 && P_0.bIEFGZCK27.IndexOf("*") < 0)
		{
			if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + P_0.bIEFGZCK27))
			{
				try
				{
					RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
					cho5UFROF9sLAwOFtlX.OwfSuIXhT7(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + P_0.bIEFGZCK27, P_0.iLsS76ltss, P_0);
					bool flag = true;
					for (int i = 0; i < cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length; i++)
					{
						if (P_0.aaaFm8ZVvX.tmapPgbym2()[i] != cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2()[i])
						{
							flag = false;
						}
					}
					if (cho5UFROF9sLAwOFtlX.aaaFm8ZVvX.tmapPgbym2().Length < 32)
					{
						flag = false;
					}
					if (!flag)
					{
						cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
						return false;
					}
					if (cho5UFROF9sLAwOFtlX.VHrnrCgCLS)
					{
						iRAdiqXSMr = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
						ztRdtC0s4K = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						aXpdNMyFyB = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						KL0dRv8aMw = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						L2CdecFYOM = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						sVmdbYFmee = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						ej4dHH73PQ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU);
						xMJdj08gIZ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
						if (xMJdj08gIZ == "{nohid-22222-10001-00000}")
						{
							xMJdj08gIZ = sVmdbYFmee;
						}
						if (cho5UFROF9sLAwOFtlX.MN3noJPayh == null)
						{
							if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
							{
								if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
								{
									if (vBgZzw5HBg != null)
									{
										vBgZzw5HBg.r9hS0HTiT4();
									}
									vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
									try
									{
										YLndJEEIRK = UiqnFyfk7D(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + P_0.bIEFGZCK27);
									}
									catch
									{
									}
									return true;
								}
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						if (cho5UFROF9sLAwOFtlX.wyanD3grGI.Length > 0)
						{
							if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX.wyanD3grGI, cho5UFROF9sLAwOFtlX.dTPnU3Lot8, cho5UFROF9sLAwOFtlX.EnbFzDUQin, cho5UFROF9sLAwOFtlX.MEmnT6j0EK, cho5UFROF9sLAwOFtlX.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX.wyanD3grGI.ToString())
							{
								if (vBgZzw5HBg != null)
								{
									vBgZzw5HBg.r9hS0HTiT4();
								}
								vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
								try
								{
									YLndJEEIRK = UiqnFyfk7D(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + P_0.bIEFGZCK27);
								}
								catch
								{
								}
								return true;
							}
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						RXUkhqNGvOkyhdNo2dh.aPGyXIR88gCnauC251E aPGyXIR88gCnauC251E = RXUkhqNGvOkyhdNo2dh.RLSCvfoIVG();
						if (aPGyXIR88gCnauC251E.FZVBOdAhQa().Count != cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().Count)
						{
							cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
							return false;
						}
						for (int j = 0; j < aPGyXIR88gCnauC251E.FZVBOdAhQa().Count; j++)
						{
							RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv = aPGyXIR88gCnauC251E.FZVBOdAhQa().gx33I0bUfd(j);
							RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv2 = cho5UFROF9sLAwOFtlX.MN3noJPayh.FZVBOdAhQa().gx33I0bUfd(j);
							if (y5fd7nRH6UXZRdylxv.Fip3lZe4g2() != y5fd7nRH6UXZRdylxv2.Fip3lZe4g2())
							{
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							if (y5fd7nRH6UXZRdylxv.Name.Trim().ToString() != y5fd7nRH6UXZRdylxv2.Name.Trim().ToString())
							{
								cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
								return false;
							}
							for (int k = 0; k < y5fd7nRH6UXZRdylxv.Fip3lZe4g2(); k++)
							{
								if (y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
									.ToString() != y5fd7nRH6UXZRdylxv2.NcqVpM5Btr(k).Do9B9SMV5a().Trim()
									.ToString())
								{
									cho5UFROF9sLAwOFtlX.r9hS0HTiT4();
									return false;
								}
							}
						}
					}
					if (vBgZzw5HBg != null)
					{
						vBgZzw5HBg.r9hS0HTiT4();
					}
					vBgZzw5HBg = cho5UFROF9sLAwOFtlX;
					try
					{
						YLndJEEIRK = UiqnFyfk7D(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + P_0.bIEFGZCK27);
					}
					catch
					{
					}
					return true;
				}
				catch
				{
					return false;
				}
			}
			return false;
		}
		string searchPattern = "*.license";
		if (P_0.bIEFGZCK27.Length > 0)
		{
			searchPattern = P_0.bIEFGZCK27;
		}
		string[] files = Directory.GetFiles(Path.GetDirectoryName(Application.ExecutablePath), searchPattern);
		for (int l = 0; l < files.Length; l++)
		{
			try
			{
				RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX cho5UFROF9sLAwOFtlX2 = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
				cho5UFROF9sLAwOFtlX2.OwfSuIXhT7(files[l], P_0.iLsS76ltss, P_0);
				bool flag2 = true;
				for (int m = 0; m < cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2().Length; m++)
				{
					if (P_0.aaaFm8ZVvX.tmapPgbym2()[m] != cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2()[m])
					{
						flag2 = false;
					}
				}
				if (cho5UFROF9sLAwOFtlX2.aaaFm8ZVvX.tmapPgbym2().Length < 32)
				{
					flag2 = false;
				}
				if (!flag2)
				{
					cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
					continue;
				}
				if (cho5UFROF9sLAwOFtlX2.VHrnrCgCLS)
				{
					iRAdiqXSMr = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
					ztRdtC0s4K = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.OHku61TYww(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					aXpdNMyFyB = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.LdwuLYCnT5(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					KL0dRv8aMw = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.jyDuxUMdRt(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					L2CdecFYOM = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.Fwwu09EBcW(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					sVmdbYFmee = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					ej4dHH73PQ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.thourf2dhP(cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU);
					xMJdj08gIZ = RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.PvFuXVsuV3();
					if (xMJdj08gIZ == "{nohid-22222-10001-00000}")
					{
						xMJdj08gIZ = sVmdbYFmee;
					}
					if (cho5UFROF9sLAwOFtlX2.MN3noJPayh == null)
					{
						if (cho5UFROF9sLAwOFtlX2.wyanD3grGI.Length > 0)
						{
							if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX2.wyanD3grGI, cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString())
							{
								if (vBgZzw5HBg != null)
								{
									vBgZzw5HBg.r9hS0HTiT4();
								}
								vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
								try
								{
									YLndJEEIRK = UiqnFyfk7D(files[l]);
								}
								catch
								{
								}
								return true;
							}
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					if (cho5UFROF9sLAwOFtlX2.wyanD3grGI.Length > 0)
					{
						if (RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.x2AuWtV9KA(cho5UFROF9sLAwOFtlX2.wyanD3grGI, cho5UFROF9sLAwOFtlX2.dTPnU3Lot8, cho5UFROF9sLAwOFtlX2.EnbFzDUQin, cho5UFROF9sLAwOFtlX2.MEmnT6j0EK, cho5UFROF9sLAwOFtlX2.DGxFIMIkZU) || iRAdiqXSMr.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ztRdtC0s4K.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || aXpdNMyFyB.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || KL0dRv8aMw.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || L2CdecFYOM.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || sVmdbYFmee.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || ej4dHH73PQ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString() || xMJdj08gIZ.ToString() == cho5UFROF9sLAwOFtlX2.wyanD3grGI.ToString())
						{
							if (vBgZzw5HBg != null)
							{
								vBgZzw5HBg.r9hS0HTiT4();
							}
							vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
							try
							{
								YLndJEEIRK = UiqnFyfk7D(files[l]);
							}
							catch
							{
							}
							return true;
						}
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					RXUkhqNGvOkyhdNo2dh.aPGyXIR88gCnauC251E aPGyXIR88gCnauC251E2 = RXUkhqNGvOkyhdNo2dh.RLSCvfoIVG();
					if (aPGyXIR88gCnauC251E2.FZVBOdAhQa().Count != cho5UFROF9sLAwOFtlX2.MN3noJPayh.FZVBOdAhQa().Count)
					{
						cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
						return false;
					}
					for (int n = 0; n < aPGyXIR88gCnauC251E2.FZVBOdAhQa().Count; n++)
					{
						RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv3 = aPGyXIR88gCnauC251E2.FZVBOdAhQa().gx33I0bUfd(n);
						RXUkhqNGvOkyhdNo2dh.y5fd7nRH6UXZRdylxv2 y5fd7nRH6UXZRdylxv4 = cho5UFROF9sLAwOFtlX2.MN3noJPayh.FZVBOdAhQa().gx33I0bUfd(n);
						if (y5fd7nRH6UXZRdylxv3.Fip3lZe4g2() != y5fd7nRH6UXZRdylxv4.Fip3lZe4g2())
						{
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						if (y5fd7nRH6UXZRdylxv3.Name.Trim().ToString() != y5fd7nRH6UXZRdylxv4.Name.Trim().ToString())
						{
							cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
							return false;
						}
						for (int num = 0; num < y5fd7nRH6UXZRdylxv3.Fip3lZe4g2(); num++)
						{
							if (y5fd7nRH6UXZRdylxv3.NcqVpM5Btr(num).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv4.NcqVpM5Btr(num).Do9B9SMV5a() != null && y5fd7nRH6UXZRdylxv3.NcqVpM5Btr(num).Do9B9SMV5a().Trim()
								.ToString() != y5fd7nRH6UXZRdylxv4.NcqVpM5Btr(num).Do9B9SMV5a().Trim()
								.ToString())
							{
								cho5UFROF9sLAwOFtlX2.r9hS0HTiT4();
								return false;
							}
						}
					}
				}
				if (vBgZzw5HBg != null)
				{
					vBgZzw5HBg.r9hS0HTiT4();
				}
				vBgZzw5HBg = cho5UFROF9sLAwOFtlX2;
				try
				{
					YLndJEEIRK = UiqnFyfk7D(files[l]);
				}
				catch
				{
				}
				return true;
			}
			catch
			{
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] UiqnFyfk7D(string P_0)
	{
		FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, array.Length);
		fileStream.Close();
		return array;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "TerminateProcess", SetLastError = true)]
	internal static extern bool Eg6nnTmVUE(IntPtr P_0, int P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetCurrentProcess", SetLastError = true)]
	internal static extern IntPtr EqNn7Xb8IQ();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public iVOsCxRkcppgvwJONum()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		vBgZzw5HBg = new RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static iVOsCxRkcppgvwJONum()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		KGeZ7JjGUf = null;
		NGGdTn0sg9 = 0;
		SkJdUn89rC = 1;
		FN6dAJOQIU = 1;
		pKxd863DTq = 1;
		iRAdiqXSMr = "";
		ztRdtC0s4K = "";
		aXpdNMyFyB = "";
		KL0dRv8aMw = "";
		L2CdecFYOM = "";
		sVmdbYFmee = "";
		ej4dHH73PQ = "";
		xMJdj08gIZ = "";
		bgBdBH5pxo = int.MaxValue;
		HpjdwGF8GF = 0;
		wvrdy3ylTJ = "";
		uved3TZkvr = DateTime.Now;
		KrxdOjGkHP = DateTime.Now;
		S35dk3xL3Y = false;
		q4Ydq49pif = false;
		kRwdlN0qSx = false;
		vtVd5w5gZP = null;
		YLndJEEIRK = new byte[0];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void dtfnZItRSq(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool IlcndQkuv3()
	{
		return Status.dV3dEQ7LX4();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Q51nIHGJLE()
	{
		Status.TendmDGIUv();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static DateTime lJfnzeFXiC()
	{
		return DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Type mDv7T5S7Rv(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object HAo7UE7j8C()
	{
		return Application.ExecutablePath;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int T1c7AL1acx(object P_0)
	{
		return ((string)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object QtA78VSLTq(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object rjg7inCXDc(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void b1j7tbIys3(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long YhU7NyIBMK(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nAJ7Rlfn71(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nuD7eyqaAH()
	{
		return ASV3aLNXXRSw82cauY0.O0T1aEiYRH();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void mbY7bWD9cS(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object eWp7HL0132(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void GNu7jWNJ0s(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yPu7Brbijq(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object C7s7wnletP(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void JDY7ynAVQ6(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void mVn73q7RVg(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void jgH7Omf3O2(object P_0, object P_1)
	{
		((RXUkhqNGvOkyhdNo2dh.cho5UFROF9sLAwOFtlX)P_0).NKqSM9iF9y((byte[])P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Type GJc7kpNn4G(object P_0)
	{
		return P_0.GetType();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Type aA77qnkHmF(object P_0, object P_1, bool P_2)
	{
		return ((Assembly)P_0).GetType((string)P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool x2I7l3a7Di(Type P_0, Type P_1)
	{
		return P_0 == P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object LHA754FQN3(object P_0)
	{
		return ((RXUkhqNGvOkyhdNo2dh.W8WE3MNz7H4nem4edTP)P_0).tNKpSNevYR();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void am17J5p7SK(object P_0)
	{
		((AsymmetricAlgorithm)P_0).Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SrT72wRgMO()
	{
		Application.EnableVisualStyles();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yEd7PNXsYr()
	{
		Application.DoEvents();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void GSJ79swJXF(object P_0)
	{
		((Control)P_0).Show();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void xMv7Xl2U7M(object P_0)
	{
		((Control)P_0).Invalidate();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object l3n76Jli9i(object P_0)
	{
		return Path.GetDirectoryName((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object zw17LaM63W(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool cTT7xossBy(object P_0)
	{
		return File.Exists((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object C6Y70ISca9()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object eGj7rMhIbw(object P_0)
	{
		return Convert.FromBase64String((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Ss57oaqwvP(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static DialogResult B6v7DcUQBB(object P_0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return MessageBox.Show((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void VMm74BlGGO(object P_0)
	{
		((Control)P_0).Hide();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static DialogResult Q697hKkhwh(object P_0)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return ((Form)P_0).ShowDialog();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FjQ7W4QXC5(Environment.SpecialFolder P_0)
	{
		return Environment.GetFolderPath(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool shK7YeJvp7(object P_0)
	{
		return Directory.Exists((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object KcP7gv3PUB(object P_0)
	{
		return Directory.CreateDirectory((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object wiR7fORN8G()
	{
		return AppDomain.CurrentDomain;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object cpV7aDE4Ys(object P_0)
	{
		return ((AppDomain)P_0).BaseDirectory;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int SHe7pevRQr(object P_0, object P_1)
	{
		return ((ArrayList)P_0).Add(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object W4D7mJJotn(object P_0)
	{
		return ((AppDomain)P_0).SetupInformation;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FPx7QnEPDe(object P_0)
	{
		return ((AppDomainSetup)P_0).PrivateBinPath;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object jBX7GEUV7R(object P_0, object P_1)
	{
		return ((AppDomain)P_0).GetData((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object z1A7vdrxYH(object P_0, int P_1)
	{
		return ((ArrayList)P_0)[P_1];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int C1y7MVnJxn(object P_0)
	{
		return ((ArrayList)P_0).Count;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ENQ7stAhmZ(object P_0)
	{
		return ((Assembly)P_0).Location;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void eam71y4ImO(object P_0)
	{
		((Timer)P_0).Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void RbJ7EhFI6m()
	{
		RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.bHfKYvUJ59();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Hk17CvYR8I(object P_0)
	{
		return ((RXUkhqNGvOkyhdNo2dh.W8WE3MNz7H4nem4edTP)P_0).tmapPgbym2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object EZb7uuKPbc(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.bQXCCVlMJK((byte[])P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object He97cAMYH5(object P_0, object P_1, object P_2)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object WWQ7KUiJek(object P_0, object P_1, bool P_2)
	{
		return ((RegistryKey)P_0).OpenSubKey((string)P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ikM7VSuMw2(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.YSswFsRTWPtFVNJP0ft.q0HKaSIykB((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object xwd7SrXLUx(object P_0)
	{
		return Convert.ToBase64String((byte[])P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void XPk7Ffdh32(object P_0, object P_1)
	{
		((RXUkhqNGvOkyhdNo2dh.W8WE3MNz7H4nem4edTP)P_0).LgxpW1XyvH((byte[])P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int rEd7nIEeWm(object P_0, int P_1)
	{
		return ((DAKmAlRlmGCl6NekJdt)P_0).HAKdXDwAmn(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object dmS77jMGQ9(object P_0)
	{
		return ((RegistryKey)P_0).GetSubKeyNames();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Oto7Z7V6UU()
	{
		return RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.y9SugM81XO();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object UOe7d5YrBG(object P_0)
	{
		return string.Concat((string?[])P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object kTE7IH5sVM(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.YbDC3NKcLt((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nfU7zfhDtn(object P_0, object P_1)
	{
		return ((RegistryKey)P_0).GetValue((string?)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ziZZT2CI8c(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.YRyCVU9aGB((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void HbCZU8RhN9(object P_0, object P_1, object P_2)
	{
		((RegistryKey)P_0).SetValue((string?)P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static DateTime IuEZArbHAo(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.DqDC1m6nIH((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object fdkZ80EJ62(object P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.VpuCSiRwij((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int GOeZibcpkj(object P_0)
	{
		return Convert.ToInt32((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int nDFZtkmcTe(int P_0)
	{
		return Math.Abs(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static decimal rYIZNa7mkg(int P_0)
	{
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int rwIZRUdVIM(decimal P_0)
	{
		return (int)P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool bIiZeDdpts(decimal P_0, decimal P_1)
	{
		return P_0 > P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object xYIZbC6jGa(DateTime P_0)
	{
		return RXUkhqNGvOkyhdNo2dh.qO8CsHqsoK(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object xsaZHROCTh(object P_0, object P_1)
	{
		return ((RegistryKey)P_0).CreateSubKey((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object EIQZjGmMVq(object P_0, object P_1)
	{
		return ((RegistryKey)P_0).OpenSubKey((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int e49ZBGMmeV(object P_0)
	{
		return ((RegistryKey)P_0).ValueCount;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object esTZwDn2Jq(object P_0)
	{
		return ((RegistryKey)P_0).GetValueNames();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void prLZy5YcCV(object P_0)
	{
		((RegistryKey)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int WUjZ3k02Ov(DateTime P_0, DateTime P_1)
	{
		return DateTime.Compare(P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object aMwZOalUDi()
	{
		return Process.GetCurrentProcess();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object XLmZk3Q8L9(object P_0)
	{
		return ((Process)P_0).ProcessName;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object NpeZqvHGNw(object P_0)
	{
		return Process.GetProcessesByName((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void JhYZlhOoRI(object P_0)
	{
		((Form)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object HqWZ5kkQpr(object P_0, object P_1)
	{
		return ((ConstructorInfo)P_0).Invoke((object?[]?)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object BomZJ7MlUF(object P_0, object P_1, object P_2)
	{
		return ((string)P_0).Replace((string)P_1, (string?)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void hF1Z27vQTW(bool P_0)
	{
		Status.F6ndC6aYjh(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object RLSZPpVKQe(bool P_0, bool P_1, bool P_2, bool P_3)
	{
		return RXUkhqNGvOkyhdNo2dh.XUAylUNMk0n6o4DgruM.xnUuogVkt5(P_0, P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void LZFZ9PhtsX(object P_0)
	{
		Status.MI1dKkyK2H((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void H2MZXYOr0j(object P_0)
	{
		Status.License_HardwareID = (string)P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object NgqZ6DRl3y()
	{
		return Status.LkSI4LQIdl();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void DcVZLvPTIm(object P_0)
	{
		((SortedList)P_0).Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ItlZxbqE2x(object P_0)
	{
		return ((Hashtable)P_0).GetEnumerator();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object p0lZ0DYvus(object P_0)
	{
		return ((IDictionaryEnumerator)P_0).Key;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object KfWZrA1iCH(object P_0)
	{
		return ((IDictionaryEnumerator)P_0).Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void TgsZoy7r4A(object P_0, object P_1, object P_2)
	{
		((SortedList)P_0).Add(P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool zN9ZDhct6M(object P_0)
	{
		return ((IEnumerator)P_0).MoveNext();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void n44Z4EVlfY(bool P_0)
	{
		Status.LDDd7iWwsj(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void keDZh31bOm(int P_0)
	{
		Status.vIqIHnpWL0(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void syrZWkLh6d(VKejWURPpCLXOI9Vvt6 P_0)
	{
		Status.GxEIX7JE3M(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void GScZYe49HZ(int P_0)
	{
		Status.DPSIwBIanH(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void UfeZgtrNOT(bool P_0)
	{
		Status.HfDIRTllVL(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void FLqZfmGAvK(bool P_0)
	{
		Status.AjOdIMnH6k(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void weIZaN5OCH(DateTime P_0)
	{
		Status.Uy3Io1N6mH(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void cufZpTUWsd(bool P_0)
	{
		Status.eB6IUidduU(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void OTEZmy8STt(int P_0)
	{
		Status.ihMIlhHjjq(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void I32ZQGRKat(int P_0)
	{
		Status.eRKIOJdh5P(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void fDNZGqBygK(bool P_0)
	{
		Status.KSvIicWyNr(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void FCGZv3xZeP(int P_0)
	{
		Status.wrFI29DlO9(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void fbBZM1xbXh(object P_0)
	{
		Status.UZGIxTHpKv((byte[])P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object CbQZsVF97N(object P_0)
	{
		return ((string)P_0).Trim();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object by5Z1rUPPi(object P_0)
	{
		return ((string)P_0).ToUpper();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int YRDZEPYUgQ(object P_0, object P_1)
	{
		return ((string)P_0).IndexOf((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object R3YZCwn7ef(object P_0, int P_1)
	{
		return ((string)P_0).Substring(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object zA6ZuPa6yP(object P_0, int P_1, int P_2)
	{
		return ((string)P_0).Substring(P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object HJTZcpEkbW(object P_0)
	{
		return Path.GetFullPath((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object xZ5ZKa9g0c(object P_0)
	{
		return Path.GetFileName((string?)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nhOZVjoWxm(object P_0)
	{
		return Process.Start((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object h2jZSe8Jq4(object P_0, object P_1)
	{
		return Process.Start((string)P_0, (string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool F7kZFdhVaI()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool UxUZnbpqBs()
	{
		return false;
	}
}
