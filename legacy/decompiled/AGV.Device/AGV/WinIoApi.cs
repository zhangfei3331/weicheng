using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using log4net;
using vtkmKOytRNBvqhRD8P;

namespace AGV;

public static class WinIoApi
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate bool InitializeWinIoType();

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate bool SetPortValType(ushort PortAddr, uint PortVal, ushort Size);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate bool ShutdownWinIoType();

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public unsafe delegate bool GetPortValType(ushort PortAddr, uint* pPortVal, ushort Size);

	private static IntPtr F3a2ZnsiM;

	private static bool F8ZFPaE0g;

	private static ushort KnM8XpUbc;

	private static Dictionary<uint, uint> ip0pPmQ0c;

	private static Dictionary<uint, uint> nhpM7bsL9;

	private static Dictionary<uint, uint> Hrj7lvvom;

	private static Dictionary<uint, ushort> pRJX4yi0g;

	private static Dictionary<uint, ushort> nddkeu8Yn;

	private static uint FOVH5RrNs;

	private static readonly uint bTJgOTifp;

	private static readonly uint IU2aGCgbq;

	private static readonly uint s4IwROcUx;

	[DllImport("kernel32.dll")]
	public static extern IntPtr LoadLibrary(string DllName);

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetProcAddress(IntPtr hModule, string ProcName);

	[DllImport("kernel32.dll")]
	public static extern bool FreeLibrary(IntPtr hModule);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Config()
	{
		if (!F8ZFPaE0g)
		{
			XYy4fZ9Gd();
			F8ZFPaE0g = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetDirection(uint id, bool write)
	{
		uint num = (write ? s4IwROcUx : FOVH5RrNs);
		if (!pRJX4yi0g.ContainsKey(id))
		{
			j7l98ohkf("未扫描到GPIO口:" + id);
		}
		if (Hrj7lvvom.ContainsKey(id) && Hrj7lvvom[id] != num)
		{
			j7l98ohkf("GPIO口:" + id + "已用做其他用途");
		}
		Hrj7lvvom.Add(id, num);
		ip0pPmQ0c.Add(id, IU2aGCgbq);
		nhpM7bsL9.Add(id, IU2aGCgbq);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Refresh(bool write)
	{
		int num = ((!write) ? 1 : 0);
		foreach (KeyValuePair<uint, uint> item in Hrj7lvvom)
		{
			if (write && item.Value == num)
			{
				acaDIq2fs(item.Key, ip0pPmQ0c[item.Key]);
				nhpM7bsL9[item.Key] = ip0pPmQ0c[item.Key];
			}
			if (!write && item.Value == num)
			{
				uint value = WWrTkb8Eh(item.Key);
				ip0pPmQ0c[item.Key] = value;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetValue(uint id, bool value)
	{
		if (ip0pPmQ0c.ContainsKey(id) && Hrj7lvvom.ContainsKey(id) && Hrj7lvvom[id] == IU2aGCgbq)
		{
			ip0pPmQ0c[id] = (value ? bTJgOTifp : IU2aGCgbq);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetWriteValue(uint id)
	{
		if (ip0pPmQ0c.ContainsKey(id))
		{
			return false;
		}
		if (!Hrj7lvvom.ContainsKey(id) || Hrj7lvvom[id] != IU2aGCgbq)
		{
			return false;
		}
		return nhpM7bsL9[id] == bTJgOTifp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetInputValue(uint id)
	{
		if (ip0pPmQ0c.ContainsKey(id))
		{
			return false;
		}
		if (!Hrj7lvvom.ContainsKey(id) || Hrj7lvvom[id] != bTJgOTifp)
		{
			return false;
		}
		return nhpM7bsL9[id] == bTJgOTifp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void XYy4fZ9Gd()
	{
		F3a2ZnsiM = LoadLibrary("WinIo32.dll");
		if (F3a2ZnsiM == IntPtr.Zero)
		{
			j7l98ohkf("找不到WinIo32.dll");
		}
		IntPtr procAddress = GetProcAddress(F3a2ZnsiM, "InitializeWinIo");
		if (procAddress != IntPtr.Zero && !((InitializeWinIoType)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(InitializeWinIoType)))())
		{
			j7l98ohkf("Error returned from InitializeWinIo.\nMake sure you are running with administrative privileges and that the WinIo library files are located in the same directory as your executable file.");
			FreeLibrary(F3a2ZnsiM);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint WWrTkb8Eh(uint P_0)
	{
		if (!pRJX4yi0g.ContainsKey(P_0))
		{
			j7l98ohkf($"Error when get port value {P_0}");
			return 0u;
		}
		if ((L1TVH0hew() & pRJX4yi0g[P_0]) == 0)
		{
			return IU2aGCgbq;
		}
		return bTJgOTifp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private unsafe static uint L1TVH0hew()
	{
		IntPtr procAddress = GetProcAddress(F3a2ZnsiM, "GetPortVal");
		if (procAddress != IntPtr.Zero)
		{
			uint result = 0u;
			((GetPortValType)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(GetPortValType)))(KnM8XpUbc, &result, 1);
			return result;
		}
		j7l98ohkf("Error returned from GetPortVal");
		return 0u;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void acaDIq2fs(uint P_0, uint P_1)
	{
		if (!nddkeu8Yn.ContainsKey(P_0))
		{
			j7l98ohkf($"Input Gpio  can not find the pin index {P_0}.");
			return;
		}
		IntPtr procAddress = GetProcAddress(F3a2ZnsiM, "SetPortVal");
		if (procAddress != IntPtr.Zero)
		{
			SetPortValType obj = (SetPortValType)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(SetPortValType));
			uint num = L1TVH0hew();
			bool num2 = obj(PortVal: (P_1 == bTJgOTifp) ? ((num & nddkeu8Yn[P_0]) | pRJX4yi0g[P_0]) : ((num & nddkeu8Yn[P_0]) | IU2aGCgbq), PortAddr: KnM8XpUbc, Size: 1);
			nhpM7bsL9[P_1] = ip0pPmQ0c[P_1];
			if (!num2)
			{
				j7l98ohkf($"Error returned from SetPortVal {P_0}");
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void shutdownWinIo()
	{
		IntPtr procAddress = GetProcAddress(F3a2ZnsiM, "ShutdownWinIo");
		if (procAddress != IntPtr.Zero)
		{
			((ShutdownWinIoType)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(ShutdownWinIoType)))();
			FreeLibrary(F3a2ZnsiM);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void j7l98ohkf(string P_0)
	{
		ILog logger = LogManager.GetLogger("Device");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static WinIoApi()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		F8ZFPaE0g = false;
		KnM8XpUbc = 2566;
		ip0pPmQ0c = new Dictionary<uint, uint>();
		nhpM7bsL9 = new Dictionary<uint, uint>();
		Hrj7lvvom = new Dictionary<uint, uint>();
		pRJX4yi0g = new Dictionary<uint, ushort>
		{
			{ 0u, 1 },
			{ 1u, 2 },
			{ 2u, 4 },
			{ 3u, 8 },
			{ 4u, 16 },
			{ 5u, 32 },
			{ 6u, 64 },
			{ 7u, 128 }
		};
		nddkeu8Yn = new Dictionary<uint, ushort>
		{
			{ 0u, 254 },
			{ 1u, 253 },
			{ 2u, 251 },
			{ 3u, 247 }
		};
		FOVH5RrNs = 1u;
		bTJgOTifp = 1u;
		IU2aGCgbq = 0u;
		s4IwROcUx = 0u;
	}
}
