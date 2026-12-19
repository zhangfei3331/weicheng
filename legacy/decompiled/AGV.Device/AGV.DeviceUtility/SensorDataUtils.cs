using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class SensorDataUtils : DeviceUtilityBase
{
	[CompilerGenerated]
	private List<SensorDataBase> r44Q91RMVs;

	private string PgcQ2sBKDq;

	private List<string> lVuQFW9A9x;

	private bool r1IQ8AxkR0;

	[XmlElement("Uint16SensorData", typeof(Uint16SensorData))]
	public List<SensorDataBase> Sensors
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return r44Q91RMVs;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			r44Q91RMVs = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SensorDataUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		lVuQFW9A9x = new List<string>();
		base._002Ector();
		PgcQ2sBKDq = "log\\SensorData_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		foreach (SensorDataBase sensor in Sensors)
		{
			sensor.Config();
		}
		SencerManager.Manager.DataRefreshed += OGXQV3nrEl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void OGXQV3nrEl(object P_0, EventArgs P_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SencerManager.Manager.LastDataTime.ToString("HH:mm:ss.fff"));
		stringBuilder.Append(",");
		foreach (SensorDataBase sensor in Sensors)
		{
			stringBuilder.Append(sensor.GetString(SencerManager.Manager.LastData));
			stringBuilder.Append(",");
		}
		lVuQFW9A9x.Add(stringBuilder.ToString());
		if (lVuQFW9A9x.Count > 200 && !r1IQ8AxkR0)
		{
			r1IQ8AxkR0 = true;
			List<string> state = Interlocked.Exchange(ref lVuQFW9A9x, new List<string>());
			ThreadPool.QueueUserWorkItem(ArjQD3qS1A, state);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ArjQD3qS1A(object P_0)
	{
		List<string> contents = P_0 as List<string>;
		File.AppendAllLines(PgcQ2sBKDq, contents);
		r1IQ8AxkR0 = false;
	}
}
