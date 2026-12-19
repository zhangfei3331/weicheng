using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class DataIndexReturn : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private bool Y1yLpC5Bx;

	public int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ReadInt32();
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "返回消息编号";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Value.ToString();
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 1;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Y1yLpC5Bx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Y1yLpC5Bx = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataIndexReturn()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		DisplayEnable = true;
	}
}
