using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class SimpleHandleSteering : SimpleDataSensor, IItemsDisplay, IHandleSteering
{
	[CompilerGenerated]
	private int M2xqARnJdS;

	[XmlAttribute]
	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return M2xqARnJdS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			M2xqARnJdS = value;
		}
	}

	[XmlIgnore]
	public override int Zero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Middle;
		}
	}

	public double Radian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			double realValue = base.RealValue;
			if (realValue > Math.PI / 2.0)
			{
				return Math.PI / 2.0;
			}
			if (realValue < -Math.PI / 2.0)
			{
				return -Math.PI / 2.0;
			}
			return realValue;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "手柄转向弧度";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SimpleHandleSteering()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}
}
