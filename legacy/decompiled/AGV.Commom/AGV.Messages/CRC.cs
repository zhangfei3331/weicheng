using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AGV.Messages;

[DebuggerStepThrough]
public static class CRC
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ushort Calculate(byte[] buffer, int offset, int length)
	{
		ushort num = ushort.MaxValue;
		ushort num2 = 33800;
		for (ushort num3 = 0; num3 < length; num3++)
		{
			num ^= buffer[offset + num3];
			for (ushort num4 = 0; num4 < 8; num4++)
			{
				num = (((num & 1) != 1) ? ((ushort)(num >> 1)) : ((ushort)((num >> 1) ^ num2)));
			}
		}
		return num;
	}
}
