using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class ForkDisplacementSencer : SimpleDataSensor, IDistanceSensor
{
	[CompilerGenerated]
	private Priority QoHxamRW5;

	[CompilerGenerated]
	private string j14GTgYbe;

	[XmlAttribute]
	public Priority Priority
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QoHxamRW5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QoHxamRW5 = value;
		}
	}

	[XmlAttribute]
	public virtual string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return j14GTgYbe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			j14GTgYbe = value;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.RealValue;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Function switch
			{
				"X" => "货叉纵向传感器", 
				"Y" => "货叉横向传感器", 
				"Z" => "货叉高度传感器", 
				"P" => "货叉倾角传感器", 
				"C" => "夹抱传感器", 
				"LC" => "夹抱左传感器", 
				"RC" => "右夹抱传感器", 
				_ => throw new NotSupportedException(Function.ToString()), 
			};
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.RealValueChangeRate;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForkDisplacementSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
