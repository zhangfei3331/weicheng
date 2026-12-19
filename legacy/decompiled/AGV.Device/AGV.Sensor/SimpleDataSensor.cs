using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor.Filter;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class SimpleDataSensor : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private FilterBase JyJ3AH9yqL;

	[CompilerGenerated]
	private bool KoY3nJwcTg;

	[CompilerGenerated]
	private bool Ijk3u8TXnL;

	[CompilerGenerated]
	private double sTJ3dNErXw;

	[CompilerGenerated]
	private int Ij13f4jZH8;

	[CompilerGenerated]
	private int vFj3rNm5bH;

	[CompilerGenerated]
	private int P3X3RNVh7R;

	[CompilerGenerated]
	private double dbs3KxDwjk;

	[CompilerGenerated]
	private TimeSpan be93bcRyvP;

	[CompilerGenerated]
	private int PN63v9tvDs;

	private bool wAW3WNr3Wt;

	[CompilerGenerated]
	private string u3x30VAqmG;

	[CompilerGenerated]
	private bool IOF3CeXQb2;

	[XmlElement("LowpassFilter", typeof(LowpassFilter))]
	[XmlElement("AverageFilter", typeof(AverageFilter))]
	[XmlElement("MedianAverageFilter", typeof(MedianAverageFilter))]
	[XmlElement("MedianFilter", typeof(MedianFilter))]
	public FilterBase Filter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JyJ3AH9yqL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JyJ3AH9yqL = value;
		}
	}

	[XmlAttribute]
	public bool Signed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KoY3nJwcTg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KoY3nJwcTg = value;
		}
	}

	[XmlAttribute]
	public bool Is32Bit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ijk3u8TXnL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ijk3u8TXnL = value;
		}
	}

	[XmlAttribute]
	public double Magnification
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sTJ3dNErXw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sTJ3dNErXw = value;
		}
	}

	[XmlAttribute]
	public virtual int Zero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ij13f4jZH8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ij13f4jZH8 = value;
		}
	}

	[XmlAttribute]
	public int DeadValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vFj3rNm5bH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vFj3rNm5bH = value;
		}
	}

	[XmlIgnore]
	public int LastValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return P3X3RNVh7R;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			P3X3RNVh7R = value;
		}
	}

	[XmlIgnore]
	public double LastRealValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dbs3KxDwjk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			dbs3KxDwjk = value;
		}
	}

	[XmlIgnore]
	protected TimeSpan DataSpan
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return be93bcRyvP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			be93bcRyvP = value;
		}
	}

	[XmlIgnore]
	public virtual int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PN63v9tvDs;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			PN63v9tvDs = value;
		}
	}

	protected double RealValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			int value = Value - Zero;
			if (Math.Abs(value) > DeadValue)
			{
				return (double)(Math.Sign(value) * (Math.Abs(value) - DeadValue)) * Magnification;
			}
			return 0.0;
		}
	}

	public double RealValueChange
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return RealValue - LastRealValue;
		}
	}

	public double RealValueChangeRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (DataSpan.TotalSeconds == 0.0)
			{
				return 0.0;
			}
			return RealValueChange / DataSpan.TotalSeconds;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Value.ToString();
			array[1] = RealValue.ToString("F3");
			array[2] = RealValueChangeRate.ToString("F2");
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
	public virtual string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return u3x30VAqmG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			u3x30VAqmG = value;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return IOF3CeXQb2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			IOF3CeXQb2 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SimpleDataSensor()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		wAW3WNr3Wt = true;
		base._002Ector(2);
		DeadValue = 0;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		if (Is32Bit)
		{
			ResetDataLength(4);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		LastValue = Value;
		LastRealValue = RealValue;
		base.Refresh(data, dataSpan);
		DataSpan = dataSpan;
		if (Filter != null)
		{
			Value = Filter.Filtering(GLS3gCS1QY());
		}
		else
		{
			Value = GLS3gCS1QY();
		}
		if (wAW3WNr3Wt)
		{
			wAW3WNr3Wt = false;
			LastValue = Value;
			LastRealValue = RealValue;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GLS3gCS1QY()
	{
		if (Is32Bit)
		{
			return base.ByteData.ReadInt32(0);
		}
		short num = base.ByteData.ReadInt16(0);
		if (Signed)
		{
			return num;
		}
		return (ushort)num;
	}
}
