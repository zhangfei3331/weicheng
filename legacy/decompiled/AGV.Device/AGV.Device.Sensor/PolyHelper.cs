using System.Runtime.CompilerServices;

namespace AGV.Device.Sensor;

internal static class PolyHelper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double TA8jvUIXx(double P_0, double[] P_1)
	{
		double num = 0.0;
		double num2 = 1.0;
		for (int num3 = P_1.Length - 1; num3 >= 0; num3--)
		{
			num += num2 * P_1[num3];
			num2 *= P_0;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double[] f4CZuIL3O(string P_0)
	{
		string[] array = P_0.TrimEnd(new char[1] { ',' }).Split(new char[1] { ',' });
		double[] array2 = new double[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = double.Parse(array[i]);
		}
		return array2;
	}
}
