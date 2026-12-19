using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VelocityControlLevel : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private string jhY3MQaIpt;

	[CompilerGenerated]
	private bool oGQ37DfWT0;

	[XmlAttribute]
	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jhY3MQaIpt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jhY3MQaIpt = value;
		}
	}

	public int VelocityLevel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.ByteData[0] & 0xF;
		}
	}

	public int AccLevel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (base.ByteData[0] >> 4) & 0xF;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = VelocityLevel.ToString();
			array[1] = AccLevel.ToString();
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 2;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oGQ37DfWT0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oGQ37DfWT0 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocityControlLevel()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(1);
		DisplayName = "限速等级";
		DisplayEnable = true;
	}
}
