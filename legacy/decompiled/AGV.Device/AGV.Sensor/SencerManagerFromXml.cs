using System;
using System.Linq;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class SencerManagerFromXml : SencerManager
{
	[CompilerGenerated]
	private string yEjUS3jvff;

	private SencerConfigs tNnUmvkMGQ;

	public string ConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yEjUS3jvff;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yEjUS3jvff = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SencerManagerFromXml()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		try
		{
			tNnUmvkMGQ = SencerConfigs.LoadFile(ConfigFile);
			SensorBase[] all = tNnUmvkMGQ.All;
			SensorBase.LittleEndian = tNnUmvkMGQ.LittleEndian;
			SensorBase[] array = all;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Config();
			}
			int num = 0;
			foreach (DataSensor item in all.OfType<DataSensor>())
			{
				num += item.SetOffset(num);
			}
			Load(all);
			int num2 = all.OfType<DataSensor>().Sum([MethodImpl(MethodImplOptions.NoInlining)] (DataSensor item) =>
			{
				return item.DataLength;
			});
			if (num2 != tNnUmvkMGQ.Length)
			{
				throw new ArgumentException("Invalid Sencers Length: " + num2);
			}
			base.DataAdapter = tNnUmvkMGQ.DataAdapter;
			base.Frequency = tNnUmvkMGQ.Frequency;
			base.Timeout = tNnUmvkMGQ.Timeout;
			base.FrameLength = tNnUmvkMGQ.Length;
			base.DataSpan = TimeSpan.FromMilliseconds(1000.0 / (double)tNnUmvkMGQ.Frequency);
			base.Devices = Array.AsReadOnly(all);
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("Invalid Sencers Config", innerException);
		}
	}
}
