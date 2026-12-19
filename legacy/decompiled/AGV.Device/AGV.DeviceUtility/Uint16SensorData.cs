using System.Runtime.CompilerServices;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class Uint16SensorData : SensorDataBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string GetString(byte[] data)
	{
		int num = 0;
		return ((!SensorBase.LittleEndian) ? ((data[base.Offset + 1] << 8) + data[base.Offset]) : ((data[base.Offset] << 8) + data[base.Offset + 1])).ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Uint16SensorData()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
