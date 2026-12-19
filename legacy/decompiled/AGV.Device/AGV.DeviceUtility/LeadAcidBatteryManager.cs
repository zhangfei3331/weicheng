using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class LeadAcidBatteryManager : DeviceUtilityBase, IBatteryManager
{
	[CompilerGenerated]
	private double oMkPS6qHjB;

	[CompilerGenerated]
	private double HhgPmiQD3l;

	[CompilerGenerated]
	private int LIwPjg0Mtk;

	[CompilerGenerated]
	private string eQZPZrQ1Y3;

	[CompilerGenerated]
	private bool qk9P40t1cK;

	[CompilerGenerated]
	private bool GRaPTajgO5;

	[CompilerGenerated]
	private float QktPVeDl3b;

	[CompilerGenerated]
	private bool tGFPDQIsnf;

	[CompilerGenerated]
	private bool RLFP9TTZ2d;

	private double[] AtCP2mHh8y;

	private IVoltageDevice DtSPFRn5O1;

	private int n1EP8CJFdp;

	private int svDPpsQiFL;

	[XmlAttribute]
	public double LowVoltage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oMkPS6qHjB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oMkPS6qHjB = value;
		}
	}

	[XmlAttribute]
	public double RatherLowVoltage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HhgPmiQD3l;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HhgPmiQD3l = value;
		}
	}

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LIwPjg0Mtk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LIwPjg0Mtk = value;
		}
	}

	[XmlAttribute]
	public string BatteryPolynomial
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eQZPZrQ1Y3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eQZPZrQ1Y3 = value;
		}
	}

	[XmlIgnore]
	public bool IsLow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qk9P40t1cK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			qk9P40t1cK = value;
		}
	}

	[XmlIgnore]
	public bool IsRatherLow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GRaPTajgO5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			GRaPTajgO5 = value;
		}
	}

	[XmlIgnore]
	public bool IsAlmostFull
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (double)BatteryPercentage > 0.7;
		}
	}

	[XmlIgnore]
	public float BatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QktPVeDl3b;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			QktPVeDl3b = value;
		}
	}

	[XmlIgnore]
	public bool Charging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tGFPDQIsnf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tGFPDQIsnf = value;
		}
	}

	[XmlIgnore]
	public bool IsFull
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RLFP9TTZ2d;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RLFP9TTZ2d = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LeadAcidBatteryManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		DtSPFRn5O1 = SencerManager.Manager.Devices.OfType<IVoltageDevice>().First();
		SencerManager.Manager.DataRefreshed += KjKPUVLTg1;
		Count = 3000;
		LowVoltage = 22.9;
		RatherLowVoltage = 22.4;
		BatteryPercentage = 1f;
		IsFull = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		AtCP2mHh8y = BatteryPolynomial.Split(new char[1] { ',' }).Select([MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
		{
			return double.Parse(item);
		}).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KjKPUVLTg1(object P_0, EventArgs P_1)
	{
		if (DtSPFRn5O1.Voltage < RatherLowVoltage)
		{
			if (svDPpsQiFL < Count)
			{
				svDPpsQiFL++;
			}
			else
			{
				IsRatherLow = true;
			}
		}
		else
		{
			svDPpsQiFL = 0;
		}
		if (DtSPFRn5O1.Voltage < LowVoltage)
		{
			if (n1EP8CJFdp < Count)
			{
				n1EP8CJFdp++;
			}
			else
			{
				IsLow = true;
			}
		}
		else
		{
			n1EP8CJFdp = 0;
		}
		if (IsRatherLow)
		{
			BatteryPercentage = 0.2f;
			return;
		}
		if (IsLow)
		{
			BatteryPercentage = 0.25f;
			return;
		}
		float num = zZtPc4ayWj();
		if (num < BatteryPercentage)
		{
			BatteryPercentage = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private float zZtPc4ayWj()
	{
		float num = (float)PolyHelper.TA8jvUIXx(DtSPFRn5O1.Voltage, AtCP2mHh8y);
		if (num > 1f)
		{
			return 1f;
		}
		if ((double)num < 0.3)
		{
			return 0.3f;
		}
		return num;
	}
}
