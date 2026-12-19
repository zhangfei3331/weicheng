using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class LithiumBatteryManager : DeviceUtilityBase, IBatteryManager
{
	[CompilerGenerated]
	private bool M4vPvBx2a9;

	[CompilerGenerated]
	private bool x4jPWnJ0iV;

	[CompilerGenerated]
	private float WJ8P09jKCY;

	[CompilerGenerated]
	private bool l7yPCMMHN1;

	private IBatterySencer I0XPtr0ivr;

	[CompilerGenerated]
	private double FCTP63fbEl;

	[CompilerGenerated]
	private double LUVPOc9Ojw;

	[CompilerGenerated]
	private double eZIPYwhbv9;

	[CompilerGenerated]
	private double eK1PIU93uB;

	[XmlIgnore]
	public bool IsLow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return M4vPvBx2a9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			M4vPvBx2a9 = value;
		}
	}

	[XmlIgnore]
	public bool IsRatherLow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return x4jPWnJ0iV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			x4jPWnJ0iV = value;
		}
	}

	[XmlIgnore]
	public bool IsAlmostFull
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (double)BatteryPercentage > AlmostFullPercentage;
		}
	}

	[XmlIgnore]
	public float BatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WJ8P09jKCY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			WJ8P09jKCY = value;
		}
	}

	[XmlIgnore]
	public bool Charging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return l7yPCMMHN1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			l7yPCMMHN1 = value;
		}
	}

	[XmlAttribute]
	public double LowBatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FCTP63fbEl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FCTP63fbEl = value;
		}
	}

	[XmlAttribute]
	public double RatherLowBatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LUVPOc9Ojw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LUVPOc9Ojw = value;
		}
	}

	[XmlAttribute]
	public double FullBatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eZIPYwhbv9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eZIPYwhbv9 = value;
		}
	}

	[XmlAttribute]
	public double AlmostFullPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eK1PIU93uB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eK1PIU93uB = value;
		}
	}

	[XmlIgnore]
	public bool IsFull
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (double)BatteryPercentage >= FullBatteryPercentage;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LithiumBatteryManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		I0XPtr0ivr = SencerManager.Manager.Devices.OfType<IBatterySencer>().First();
		SencerManager.Manager.DataRefreshed += RCcPrAwqY1;
		RatherLowBatteryPercentage = 0.25;
		LowBatteryPercentage = 0.3;
		AlmostFullPercentage = 0.7;
		FullBatteryPercentage = 1.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RCcPrAwqY1(object P_0, EventArgs P_1)
	{
		BatteryPercentage = I0XPtr0ivr.BatteryPercentage;
		if (Charging)
		{
			IsRatherLow = false;
			if ((double)I0XPtr0ivr.BatteryPercentage > LowBatteryPercentage)
			{
				IsLow = false;
			}
		}
		else if ((double)I0XPtr0ivr.BatteryPercentage < LowBatteryPercentage && (double)I0XPtr0ivr.BatteryPercentage > RatherLowBatteryPercentage)
		{
			IsLow = true;
			IsRatherLow = false;
		}
		else if ((double)I0XPtr0ivr.BatteryPercentage < RatherLowBatteryPercentage)
		{
			IsRatherLow = true;
			IsLow = true;
		}
		else
		{
			IsLow = false;
			IsRatherLow = false;
		}
	}
}
