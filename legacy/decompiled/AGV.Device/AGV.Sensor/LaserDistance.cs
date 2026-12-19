using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class LaserDistance : SimpleDataSensor, IItemsDisplay, IDistanceSensor
{
	public const string LeftLaserAtEndOfLift = "LEL";

	public const string RightLaserAtEndOfLift = "REL";

	public const string LeftLaserForLiftHeight = "LH";

	public const string RightLaserForLiftHeight = "RH";

	public const string MiddleLaserAtStartOfLift = "MSL";

	public const string FrontAtRight = "RF";

	public const string FrontAtLeft = "LF";

	[CompilerGenerated]
	private string V1syr0LdAR;

	[CompilerGenerated]
	private Priority y9ryREBrN4;

	[XmlAttribute]
	public string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return V1syr0LdAR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			V1syr0LdAR = value;
		}
	}

	[XmlAttribute]
	public Priority Priority
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return y9ryREBrN4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			y9ryREBrN4 = value;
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
				"LEL" => "叉尾左测距", 
				"REL" => "叉尾右测距", 
				"LH" => "货叉高度DT35", 
				"RH" => "右货叉高度测量", 
				"MSL" => "货叉根部测距", 
				"RF" => "车前右方测距", 
				"LF" => "车前左方测距", 
				"Z" => "高度激光", 
				"LC" => "夹抱左激光", 
				"RC" => "夹抱右激光", 
				_ => "未知激光", 
			};
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserDistance()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		Priority = Priority.Secondary;
	}
}
