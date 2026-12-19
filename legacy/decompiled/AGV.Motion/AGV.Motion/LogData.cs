using System;
using System.Runtime.CompilerServices;
using System.Text;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class LogData
{
	public DateTime time_;

	public object[] objs_;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LogData(DateTime time, params object[] objs)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
		time_ = time;
		objs_ = objs;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(",Time, ");
		stringBuilder.Append(time_.ToString("HH:mm:ss.fff"));
		stringBuilder.Append(",");
		object[] array = objs_;
		foreach (object obj in array)
		{
			stringBuilder.Append(obj.ToString());
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString();
	}
}
