using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor.Filter;

public class MedianAverageFilter : FilterBase
{
	[CompilerGenerated]
	private int G2Iqe9I2mH;

	[CompilerGenerated]
	private int SCnqxOprVR;

	private Queue<int> HC5qGsqUaA;

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return G2Iqe9I2mH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			G2Iqe9I2mH = value;
		}
	}

	[XmlAttribute]
	public int RemoveCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SCnqxOprVR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SCnqxOprVR = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MedianAverageFilter()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		HC5qGsqUaA = new Queue<int>();
		base._002Ector();
		Count = 20;
		RemoveCount = 4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Filtering(int value)
	{
		int num = Count - 2 * RemoveCount;
		if (num == 0)
		{
			return value;
		}
		if (HC5qGsqUaA.Count == Count)
		{
			HC5qGsqUaA.Dequeue();
		}
		HC5qGsqUaA.Enqueue(value);
		int[] array = HC5qGsqUaA.ToArray();
		Array.Sort(array);
		int num2 = 0;
		for (int i = RemoveCount; i < Count - RemoveCount && i >= 0 && i < array.Count(); i++)
		{
			num2 += array[i];
		}
		return num2 / num;
	}
}
