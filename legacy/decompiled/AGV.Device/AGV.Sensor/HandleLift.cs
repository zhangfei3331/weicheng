using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HandleLift : HandleDevice
{
	[CompilerGenerated]
	private int aodJPTSCE0;

	[XmlAttribute]
	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aodJPTSCE0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aodJPTSCE0 = value;
		}
	}

	[XmlIgnore]
	public override int Zero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LiftStill;
		}
	}

	[XmlIgnore]
	public override ForkChannel Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ForkChannel.Z;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HandleLift()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.MaxVelocity = 0.15;
		base.MinVelocity = -0.15;
	}
}
