using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class WheelCoder : DataSensor, IVelocityDevice, IItemsDisplay
{
	[CompilerGenerated]
	private bool QV3q2SZQYw;

	[CompilerGenerated]
	private double ibWqFQoBo6;

	[CompilerGenerated]
	private double YJvq8SoO2q;

	[CompilerGenerated]
	private double B0wqpYQMUY;

	private readonly WheelHelper zlxqMc1hZk;

	private double sLtq7k5W8G;

	private double opBqX4YQrm;

	private TimeSpan Lgvqky28MU;

	private int qmZqHPeCi2;

	[CompilerGenerated]
	private bool zyAqg94sfh;

	[XmlAttribute]
	public bool RightFirst
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QV3q2SZQYw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QV3q2SZQYw = value;
		}
	}

	[XmlAttribute]
	public double LeftScale
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ibWqFQoBo6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ibWqFQoBo6 = value;
		}
	}

	[XmlAttribute]
	public double RightScale
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YJvq8SoO2q;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			YJvq8SoO2q = value;
		}
	}

	[XmlAttribute]
	public double WheelBase
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return B0wqpYQMUY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			B0wqpYQMUY = value;
		}
	}

	[XmlAttribute]
	public double Magnification
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return zlxqMc1hZk.uckq0VL0ey();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			zlxqMc1hZk.EToqCuf9M8(value);
		}
	}

	public double LeftDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return sLtq7k5W8G;
		}
	}

	public double RightDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return opBqX4YQrm;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return RightDistance * RightScale + LeftDistance * LeftScale;
		}
	}

	public int Left
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (ushort)ReadInt16(RightFirst ? 6 : 2);
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (ushort)ReadInt16(RightFirst ? 2 : 6);
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Distance == 0.0)
			{
				return 0.0;
			}
			return Distance / Lgvqky28MU.TotalSeconds / (double)qmZqHPeCi2;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "左右行走编码器";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Left.ToString();
			array[1] = Right.ToString();
			array[2] = Velocity.ToString("F3");
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 3;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zyAqg94sfh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zyAqg94sfh = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WheelCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		qmZqHPeCi2 = 1;
		base._002Ector(8);
		zlxqMc1hZk = new WheelHelper();
		LeftScale = double.NaN;
		RightScale = double.NaN;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		if (double.IsNaN(LeftScale) || double.IsNaN(RightScale) || Math.Abs(1.0 - Math.Abs(LeftScale) - Math.Abs(RightScale)) > 1E-05)
		{
			throw new ArgumentException("Invalid WheelCoder Scale");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		base.Refresh(data, dataSpan);
		Lgvqky28MU = dataSpan;
		zlxqMc1hZk.kZ8qbEJk5O(Left, Right, out sLtq7k5W8G, out opBqX4YQrm);
		DataIndex dataIndex = SencerManager.Manager.Devices.OfType<DataIndex>().FirstOrDefault();
		if (dataIndex != null && dataIndex.ChangeCount != 0 && dataIndex.ChangeCount != 1)
		{
			qmZqHPeCi2 = dataIndex.ChangeCount;
		}
		else
		{
			qmZqHPeCi2 = 1;
		}
	}
}
