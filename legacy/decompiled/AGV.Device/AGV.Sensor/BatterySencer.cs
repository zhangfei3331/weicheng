using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class BatterySencer : DataSensor, IItemsDisplay, IBatterySencer
{
	[CompilerGenerated]
	private bool S6s3tDdKtU;

	public float BatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (float)(Value / 5 * 5) / 100f;
		}
	}

	public int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.ByteData.ReadInt16(0);
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "电量";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Value.ToString();
			array[1] = BatteryPercentage.ToString("P0");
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
			return S6s3tDdKtU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			S6s3tDdKtU = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BatterySencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(2);
		DisplayEnable = true;
	}
}
