using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class GPIOSwitchSencer : DataSensor, IBitDisplaySensor, ISwitchSensor
{
	[CompilerGenerated]
	private SwitchSencerValue agoBDuUiw;

	[CompilerGenerated]
	private List<BitDisplay> o2AeX0Mb4;

	[XmlElement]
	public SwitchSencerValue SwitchSencerValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return agoBDuUiw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			agoBDuUiw = value;
		}
	}

	[XmlArrayItem("BitDisplay")]
	[XmlArray("BitDisplays")]
	public List<BitDisplay> BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return o2AeX0Mb4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			o2AeX0Mb4 = value;
		}
	}

	public bool TorqueOff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GPIO.GetValue((uint)SwitchSencerValue.TorqueOff);
		}
	}

	IEnumerable<BitDisplay> IBitDisplaySensor.BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BitDisplays;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GPIOSwitchSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OnOrOff(int bitIndex)
	{
		return GPIO.GetValue((uint)bitIndex);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		GPIO.Refresh(Write: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		GPIO.Config();
		SensorBase.LogInformation("Config GPIO");
		PropertyInfo[] properties = SwitchSencerValue.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType == typeof(int))
			{
				int num = (int)propertyInfo.GetValue(SwitchSencerValue, null);
				if (num >= 0)
				{
					GPIO.SetDirection((uint)num, Write: false);
					SensorBase.LogInformation("设置GPIO读写方向成功:读取端口" + num);
				}
			}
		}
	}
}
