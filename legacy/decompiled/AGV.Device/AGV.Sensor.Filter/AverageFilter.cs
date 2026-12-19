using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor.Filter;

public class AverageFilter : FilterBase
{
	[CompilerGenerated]
	private int GgAq579WLy;

	private Queue<int> mviqLQ7I5c;

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GgAq579WLy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GgAq579WLy = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private AverageFilter()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		mviqLQ7I5c = new Queue<int>();
		base._002Ector();
		Count = 10;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Filtering(int value)
	{
		if (mviqLQ7I5c.Count > Count)
		{
			mviqLQ7I5c.Dequeue();
		}
		mviqLQ7I5c.Enqueue(value);
		if (mviqLQ7I5c.Count == 0)
		{
			return value;
		}
		return (int)mviqLQ7I5c.Average();
	}
}
