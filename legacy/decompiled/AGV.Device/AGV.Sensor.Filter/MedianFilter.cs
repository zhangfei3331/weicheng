using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor.Filter;

public class MedianFilter : FilterBase
{
	[CompilerGenerated]
	private int Gphqz8Zh5x;

	private Queue<int> i4bPNQaNhb;

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Gphqz8Zh5x;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Gphqz8Zh5x = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MedianFilter()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		i4bPNQaNhb = new Queue<int>();
		base._002Ector();
		Count = 11;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Filtering(int value)
	{
		i4bPNQaNhb.Enqueue(value);
		if (i4bPNQaNhb.Count <= Count)
		{
			return value;
		}
		i4bPNQaNhb.Dequeue();
		int[] array = i4bPNQaNhb.ToArray();
		Array.Sort(array);
		if (Count % 2 == 1)
		{
			return array[Count / 2];
		}
		return (array[Count / 2] + array[Count / 2 - 1]) / 2;
	}
}
