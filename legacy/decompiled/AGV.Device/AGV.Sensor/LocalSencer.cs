using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class LocalSencer : DataSensor
{
	private struct SBTk6XL3nfrygvkagi
	{
		public int aHr4UXctuq;

		public double piE4cEfjrS;

		public double SYo4qOLBmw;

		public double Dpe4PNiItG;

		public bool BMA4Q3Y1YC;

		public double Rnk4SWxyfC;

		public double FwN4mCqGKI;

		public double zc74jpqHLr;

		public double bDL4ZZLoi7;

		public double DDs44uJf3Y;

		public double xmo4T44Hpo;

		public double Liq4VZyq5s;

		public double eOy4DruQyR;

		public int L1J49GSABI;

		public double QqM422JNjL;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] ROi4FBHoQo;
	}

	private SBTk6XL3nfrygvkagi GQkyKVyrdS;

	public Posture Posture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new Posture(GQkyKVyrdS.Rnk4SWxyfC / 1000.0, GQkyKVyrdS.FwN4mCqGKI / 1000.0, GQkyKVyrdS.zc74jpqHLr);
		}
	}

	public Posture ArmPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new Posture(GQkyKVyrdS.bDL4ZZLoi7 / 1000.0, GQkyKVyrdS.DDs44uJf3Y / 1000.0, GQkyKVyrdS.xmo4T44Hpo);
		}
	}

	public Posture Odometer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new Posture(GQkyKVyrdS.piE4cEfjrS / 1000.0, GQkyKVyrdS.SYo4qOLBmw / 1000.0, GQkyKVyrdS.Dpe4PNiItG);
		}
	}

	public double Reliability
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.Liq4VZyq5s;
		}
	}

	public bool bIsGlobalPosValid
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.BMA4Q3Y1YC;
		}
	}

	public int loop_stamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.aHr4UXctuq;
		}
	}

	public double dDistFromLast
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.Liq4VZyq5s;
		}
	}

	public double dTotalAngle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.QqM422JNjL;
		}
	}

	public double dTotalDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.eOy4DruQyR;
		}
	}

	public int nTotalCountedLoop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GQkyKVyrdS.L1J49GSABI;
		}
	}

	public robotPos pos_odo_base
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new robotPos
			{
				x = GQkyKVyrdS.piE4cEfjrS,
				y = GQkyKVyrdS.SYo4qOLBmw,
				theta = GQkyKVyrdS.Dpe4PNiItG
			};
		}
	}

	public robotPos pos_world_directional
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new robotPos
			{
				x = GQkyKVyrdS.bDL4ZZLoi7,
				y = GQkyKVyrdS.DDs44uJf3Y,
				theta = GQkyKVyrdS.xmo4T44Hpo
			};
		}
	}

	public robotPos pos_world_rudder
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new robotPos
			{
				x = GQkyKVyrdS.Rnk4SWxyfC,
				y = GQkyKVyrdS.FwN4mCqGKI,
				theta = GQkyKVyrdS.zc74jpqHLr
			};
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LocalSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(248);
		if (Marshal.SizeOf((object)GQkyKVyrdS) != base.DataLength)
		{
			throw new ArgumentNullException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		base.Refresh(data, dataSpan);
		IntPtr intPtr = Marshal.AllocHGlobal(base.DataLength);
		Marshal.Copy(base.Data, 0, intPtr, base.Data.Length);
		GQkyKVyrdS = (SBTk6XL3nfrygvkagi)Marshal.PtrToStructure(intPtr, typeof(SBTk6XL3nfrygvkagi));
		Marshal.FreeHGlobal(intPtr);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SaveRecord()
	{
		int num = 0;
		for (int i = 0; i < GQkyKVyrdS.ROi4FBHoQo.Length; i++)
		{
			if (GQkyKVyrdS.ROi4FBHoQo[i] == 0)
			{
				num = i;
				break;
			}
		}
		byte[] array = new byte[num];
		Array.ConstrainedCopy(GQkyKVyrdS.ROi4FBHoQo, 0, array, 0, array.Length);
		File.WriteAllBytes("record.yml", array);
	}
}
