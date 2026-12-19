using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Device.Sensor;

internal class AutoExpo
{
	[DllImport("AutoExpoSimple.dll", EntryPoint = "_ImageAverage@12")]
	public unsafe static extern double aQ3rFQSSX(byte* P_0, int P_1, int P_2);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public unsafe static double JWdRdBRnU(byte[] P_0, int P_1, int P_2)
	{
		double result;
		fixed (byte* ptr = &P_0.ToArray()[0])
		{
			result = aQ3rFQSSX(ptr, P_1, P_2);
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoExpo()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
