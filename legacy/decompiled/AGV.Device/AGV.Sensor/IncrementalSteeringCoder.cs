using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class IncrementalSteeringCoder : DataSensor, ISteeringCoder, IItemsDisplay
{
	private int FUZquBDp3Q;

	[CompilerGenerated]
	private int JSsqdmyDl1;

	[CompilerGenerated]
	private bool RLNqfRtdjW;

	[CompilerGenerated]
	private double ty9qrdWNp4;

	[CompilerGenerated]
	private string BIMqRCDGGe;

	[CompilerGenerated]
	private bool FCBqKZqHBJ;

	[XmlAttribute]
	public int SteeringZero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JSsqdmyDl1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JSsqdmyDl1 = value;
		}
	}

	[XmlAttribute]
	public bool IsInt32
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RLNqfRtdjW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RLNqfRtdjW = value;
		}
	}

	[XmlAttribute]
	public double Magnification
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ty9qrdWNp4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ty9qrdWNp4 = value;
		}
	}

	public int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (IsInt32)
			{
				return base.ByteData.ReadInt32(0);
			}
			return base.ByteData.ReadInt16(0);
		}
	}

	public double LastRadian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ruWqn0MkRe(FUZquBDp3Q);
		}
	}

	public double Radian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ruWqn0MkRe(Value);
		}
	}

	public int Change
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value - FUZquBDp3Q;
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BIMqRCDGGe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BIMqRCDGGe = value;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FCBqKZqHBJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FCBqKZqHBJ = value;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Value.ToString();
			array[1] = Radian.ToString("F3");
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IncrementalSteeringCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(2);
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		if (IsInt32)
		{
			ResetDataLength(4);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		FUZquBDp3Q = Value;
		base.Refresh(data, dataSpan);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double ruWqn0MkRe(int P_0)
	{
		return (double)(P_0 - SteeringZero) * Magnification;
	}
}
