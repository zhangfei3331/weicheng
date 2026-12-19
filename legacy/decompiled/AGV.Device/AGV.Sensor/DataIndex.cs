using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class DataIndex : DataSensor, IItemsDisplay
{
	protected int _last;

	[CompilerGenerated]
	private bool L4gy5N2VYo;

	public virtual int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ReadInt32();
		}
	}

	public int ChangeCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value - _last;
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "消息编号";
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
			return L4gy5N2VYo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			L4gy5N2VYo = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataIndex()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		_last = Value;
		base.Refresh(data, dataSpan);
	}
}
