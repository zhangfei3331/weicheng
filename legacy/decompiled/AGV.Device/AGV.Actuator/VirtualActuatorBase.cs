using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class VirtualActuatorBase : ActuatorBase
{
	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Enumerable.Empty<OutputType>();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VirtualActuatorBase(int length)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		return false;
	}
}
