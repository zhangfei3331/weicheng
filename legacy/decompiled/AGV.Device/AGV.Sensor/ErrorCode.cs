using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class ErrorCode : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private string dBT3YneO2T;

	[CompilerGenerated]
	private bool FnV3I72yXo;

	[XmlAttribute]
	public string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dBT3YneO2T;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dBT3YneO2T = value;
		}
	}

	public int Number
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.ByteData.ReadInt32(0);
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "错误码";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Convert.ToString(Number, 16);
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
			return FnV3I72yXo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FnV3I72yXo = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ErrorCode()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		DisplayEnable = true;
	}
}
