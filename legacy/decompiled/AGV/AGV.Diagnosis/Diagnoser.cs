using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Diagnosis;

public static class Diagnoser
{
	private struct HHfYMiNkpWHhKExtl7b
	{
		public int V1v1iVji7C;

		public double h2S1tdZHRK;

		public double KG71NI5GAB;

		public double UI01RjgaZa;

		public double nhw1embu68;

		public double Gim1bBl5UO;

		public int thj1HhM4jq;

		public double DmT1jybJtC;

		public double wwJ1Bk97dB;

		public double Ohi1wNXfl2;

		public double htX1ycXKyK;
	}

	private struct LD69AZNqTpMgCs0xrGY
	{
		public int dmT13fkYQB;

		public ushort zKW1ONtIkr;

		public ushort vYp1khJgVf;

		public ushort irR1qxg9vt;

		public int aDd1lgNOG1;

		public int VK615cg7LF;

		public int VRN1J5FxJo;

		public double zN912sGw1Q;
	}

	private struct TkAfqcNl9gT6jc68yGX
	{
		public int FhF1PLBtuY;

		public unsafe int* tYb19wUeLW;
	}

	private static readonly int Gr6merW70K;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Initialize()
	{
		HHfYMiNkpWHhKExtl7b hHfYMiNkpWHhKExtl7b = new HHfYMiNkpWHhKExtl7b
		{
			Ohi1wNXfl2 = 100.0,
			V1v1iVji7C = Gr6merW70K,
			thj1HhM4jq = AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First().SteeringZero,
			h2S1tdZHRK = AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First().Magnification
		};
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().Any())
		{
			hHfYMiNkpWHhKExtl7b.nhw1embu68 = AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().First().Magnification;
		}
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<HolzerCoder>().Any())
		{
			hHfYMiNkpWHhKExtl7b.UI01RjgaZa = AGV.Sensor.SencerManager.Manager.Devices.OfType<HolzerCoder>().First().Magnification * 1000.0;
		}
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().Any())
		{
			hHfYMiNkpWHhKExtl7b.KG71NI5GAB = AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().Magnification * 1000.0;
			hHfYMiNkpWHhKExtl7b.DmT1jybJtC = AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().LeftScale;
			hHfYMiNkpWHhKExtl7b.wwJ1Bk97dB = AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().RightScale;
			hHfYMiNkpWHhKExtl7b.htX1ycXKyK = AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().WheelBase * 1000.0;
		}
		lyYmtYfUJU(hHfYMiNkpWHhKExtl7b);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Reset()
	{
		mGEmNvL0wQ();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static IEnumerable<int> Diagnose()
	{
		LD69AZNqTpMgCs0xrGY lD69AZNqTpMgCs0xrGY = new LD69AZNqTpMgCs0xrGY
		{
			dmT13fkYQB = AGV.Sensor.SencerManager.Manager.Devices.OfType<DataIndex>().First().Value,
			zN912sGw1Q = App.AGV.kpDb49tlZJ().Length * 1000.0,
			aDd1lgNOG1 = AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First().Value
		};
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().Any())
		{
			lD69AZNqTpMgCs0xrGY.VK615cg7LF = AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().First().Value;
		}
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<HolzerCoder>().Any())
		{
			lD69AZNqTpMgCs0xrGY.irR1qxg9vt = (ushort)AGV.Sensor.SencerManager.Manager.Devices.OfType<HolzerCoder>().First().Value;
		}
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().Any())
		{
			lD69AZNqTpMgCs0xrGY.zKW1ONtIkr = (ushort)AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().Left;
			lD69AZNqTpMgCs0xrGY.vYp1khJgVf = (ushort)AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First().Right;
		}
		int* tYb19wUeLW = stackalloc int[Gr6merW70K];
		TkAfqcNl9gT6jc68yGX tkAfqcNl9gT6jc68yGX = new TkAfqcNl9gT6jc68yGX
		{
			FhF1PLBtuY = Gr6merW70K,
			tYb19wUeLW = tYb19wUeLW
		};
		nOJmRUSGGJ(lD69AZNqTpMgCs0xrGY, ref tkAfqcNl9gT6jc68yGX);
		if (tkAfqcNl9gT6jc68yGX.FhF1PLBtuY != 0)
		{
			int[] array = new int[tkAfqcNl9gT6jc68yGX.FhF1PLBtuY];
			for (int i = 0; i < tkAfqcNl9gT6jc68yGX.FhF1PLBtuY; i++)
			{
				array[i] = tkAfqcNl9gT6jc68yGX.tYb19wUeLW[i];
			}
			return array;
		}
		return Enumerable.Empty<int>();
	}

	[DllImport("Diagnoser.dll", EntryPoint = "_loadParams@88")]
	private static extern bool lyYmtYfUJU(HHfYMiNkpWHhKExtl7b P_0);

	[DllImport("Diagnoser.dll", EntryPoint = "_reset@0")]
	private static extern bool mGEmNvL0wQ();

	[DllImport("Diagnoser.dll", EntryPoint = "_diagnose@36")]
	private static extern bool nOJmRUSGGJ(LD69AZNqTpMgCs0xrGY P_0, ref TkAfqcNl9gT6jc68yGX P_1);

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Diagnoser()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Gr6merW70K = 5;
	}
}
