using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Susi4.APIs;
using log4net;
using vtkmKOytRNBvqhRD8P;

namespace AGV;

public static class GPIO
{
	private class GPIO_nested
	{
		public uint fx6ZhC6WXh;

		public uint bivZAfV8oZ;

		public uint xbsZnegIVI;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public GPIO_nested(uint P_0)
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			fx6ZhC6WXh = P_0;
			bivZAfV8oZ = 0u;
			xbsZnegIVI = 0u;
		}
	}

	private class jiPJbIKeKIJirnXGYK
	{
		public uint kvjZf06KTd;

		private string N9vZrZbCWH;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public string kG3ZuQH1vI()
		{
			return N9vZrZbCWH;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public jiPJbIKeKIJirnXGYK(uint P_0)
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			N9vZrZbCWH = "";
			base._002Ector();
			kvjZf06KTd = P_0;
			uint pBufLen = 32u;
			StringBuilder stringBuilder = new StringBuilder((int)pBufLen);
			if (SusiBoard.SusiBoardGetStringA(SusiBoard.SUSI_ID_MAPPING_GET_NAME_GPIO(kvjZf06KTd), stringBuilder, ref pBufLen) == 0)
			{
				N9vZrZbCWH = stringBuilder.ToString();
			}
		}
	}

	private static bool X6kc1aIUy;

	private static Dictionary<uint, uint> GOPqEhlDb;

	private static Dictionary<uint, uint> LMTPCgkvf;

	private static Dictionary<uint, uint> Eo5QBevAe;

	private static List<GPIO_nested> qDdSJKPll;

	private static Dictionary<uint, jiPJbIKeKIJirnXGYK> bINmt7dqy;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Config()
	{
		if (!X6kc1aIUy)
		{
			I8M3lGNN8();
			v9OylbfZQ();
			CS2Uln3gn();
			X6kc1aIUy = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Refresh(bool Write)
	{
		uint num = ((!Write) ? 1u : 0u);
		foreach (KeyValuePair<uint, uint> item in GOPqEhlDb)
		{
			if (Write && item.Value == num)
			{
				uint num2 = SusiGPIO.SusiGPIOSetLevel(item.Key, 1u, LMTPCgkvf[item.Key]);
				Eo5QBevAe[item.Key] = LMTPCgkvf[item.Key];
				if (num2 != 0)
				{
					y6xJAJFgF("无法设置GPIO电平");
				}
			}
			if (!Write && item.Value == num)
			{
				uint pLevel;
				uint num3 = SusiGPIO.SusiGPIOGetLevel(item.Key, 1u, out pLevel);
				LMTPCgkvf[item.Key] = pLevel;
				if (num3 != 0)
				{
					y6xJAJFgF("无法读取GPIO电平");
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void y6xJAJFgF(string P_0)
	{
		ILog logger = LogManager.GetLogger("Device");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetDirection(uint id, bool Write)
	{
		uint num = ((!Write) ? 1u : 0u);
		if (!bINmt7dqy.ContainsKey(id))
		{
			y6xJAJFgF("未扫描到GPIO口:" + id);
		}
		if (GOPqEhlDb.ContainsKey(id) && GOPqEhlDb[id] != num)
		{
			y6xJAJFgF("GPIO口:" + id + "已用做其他用途");
		}
		if (SusiGPIO.SusiGPIOSetDirection(id, 1u, num) != 0)
		{
			y6xJAJFgF("无法设置GPIO读写方向");
		}
		GOPqEhlDb.Add(id, num);
		LMTPCgkvf.Add(id, 0u);
		Eo5QBevAe.Add(id, 0u);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetValue(uint id)
	{
		if (!LMTPCgkvf.ContainsKey(id))
		{
			return false;
		}
		if (!GOPqEhlDb.ContainsKey(id) || GOPqEhlDb[id] != 1)
		{
			return false;
		}
		return LMTPCgkvf[id] == 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetWriteValue(uint id)
	{
		if (!LMTPCgkvf.ContainsKey(id))
		{
			return false;
		}
		if (!GOPqEhlDb.ContainsKey(id) || GOPqEhlDb[id] != 0)
		{
			return false;
		}
		return Eo5QBevAe[id] == 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetValue(uint id, bool value)
	{
		if (LMTPCgkvf.ContainsKey(id) && GOPqEhlDb.ContainsKey(id) && GOPqEhlDb[id] == 0)
		{
			LMTPCgkvf[id] = (value ? 1u : 0u);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void I8M3lGNN8()
	{
		try
		{
			if (SusiLib.SusiLibInitialize() != 0)
			{
				_ = -2;
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void v9OylbfZQ()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		y6xJAJFgF("扫描GPIO");
		for (int i = 0; i < 4; i++)
		{
			GPIO_nested gPIO_nested = new GPIO_nested(SusiGPIO.SUSI_ID_GPIO_BANK((uint)i));
			if (SusiGPIO.SusiGPIOGetCaps(gPIO_nested.fx6ZhC6WXh, 0u, out gPIO_nested.bivZAfV8oZ) == 0 && SusiGPIO.SusiGPIOGetCaps(gPIO_nested.fx6ZhC6WXh, 1u, out gPIO_nested.xbsZnegIVI) == 0)
			{
				qDdSJKPll.Add(gPIO_nested);
				y6xJAJFgF("扫描到GPIO Bank:" + gPIO_nested.fx6ZhC6WXh);
			}
		}
		if (qDdSJKPll.Count == 0)
		{
			MessageBox.Show("未扫描到GPIO设备，请检查", "警告");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CS2Uln3gn()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < qDdSJKPll.Count; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				uint num = (uint)(1 << j);
				if ((qDdSJKPll[i].bivZAfV8oZ & num) != 0 || (qDdSJKPll[i].xbsZnegIVI & num) != 0)
				{
					jiPJbIKeKIJirnXGYK jiPJbIKeKIJirnXGYK = new jiPJbIKeKIJirnXGYK((uint)((i << 5) + j));
					bINmt7dqy.Add(jiPJbIKeKIJirnXGYK.kvjZf06KTd, jiPJbIKeKIJirnXGYK);
					y6xJAJFgF("扫描到GPIO口" + jiPJbIKeKIJirnXGYK.kvjZf06KTd);
				}
			}
		}
		if (qDdSJKPll.Count != 0 && qDdSJKPll.Count == 0)
		{
			MessageBox.Show("未扫描到GPIO端口，请检查", "警告");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GPIO()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		X6kc1aIUy = false;
		GOPqEhlDb = new Dictionary<uint, uint>();
		LMTPCgkvf = new Dictionary<uint, uint>();
		Eo5QBevAe = new Dictionary<uint, uint>();
		qDdSJKPll = new List<GPIO_nested>();
		bINmt7dqy = new Dictionary<uint, jiPJbIKeKIJirnXGYK>();
	}
}
