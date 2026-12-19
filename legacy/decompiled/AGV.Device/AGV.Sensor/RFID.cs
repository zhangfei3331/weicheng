using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class RFID : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private bool sCZJqPcURO;

	public long Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (long)(((ulong)base.Data[0] << 24) + ((ulong)base.Data[1] << 16) + ((ulong)base.Data[2] << 8) + base.Data[3]);
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "RFID";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Id.ToString();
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
			return sCZJqPcURO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sCZJqPcURO = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RFID()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		DisplayEnable = true;
	}
}
