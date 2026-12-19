using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor.Filter;

public class LowpassFilter : FilterBase
{
	[CompilerGenerated]
	private int mnYqB468oL;

	public double _last;

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mnYqB468oL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mnYqB468oL = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Filtering(int value)
	{
		if (Count == 0)
		{
			return value;
		}
		_last = _last * (double)(Count - 1) / (double)Count + 1.0 / (double)Count * (double)value;
		return (int)_last;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LowpassFilter()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
