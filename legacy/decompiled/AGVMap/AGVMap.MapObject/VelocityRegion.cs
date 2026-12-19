using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class VelocityRegion : RunStatusRegion
{
	[CompilerGenerated]
	private double ht2mqtms56;

	[XmlAttribute]
	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ht2mqtms56;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ht2mqtms56 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocityRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(SpecialRegionType.速度管制区域);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return new VelocityRegion();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Export(IEnumerable<VelocityRegion> regions, string file)
	{
	}
}
