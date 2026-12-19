using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class NullActuator : VirtualActuatorBase
{
	private static readonly int xh5Zy7jn30;

	[CompilerGenerated]
	private int ULEZUupbtp;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ULEZUupbtp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ULEZUupbtp = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NullActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(xh5Zy7jn30);
		Length = xh5Zy7jn30;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static NullActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		xh5Zy7jn30 = 1;
	}
}
