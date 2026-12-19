using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class MagneticSensor : DataSensor
{
	[CompilerGenerated]
	private int FrOJlB0151;

	[XmlAttribute]
	public int SencerCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FrOJlB0151;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FrOJlB0151 = value;
		}
	}

	public int[] MagneticData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			int[] array = new int[SencerCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = base.ByteData.ReadInt16(i * 2);
			}
			return array;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MagneticSensor()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		SencerCount = 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(SencerCount * 2);
	}
}
