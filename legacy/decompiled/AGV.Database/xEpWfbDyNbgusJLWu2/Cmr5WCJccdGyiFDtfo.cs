using System.Runtime.CompilerServices;
using System.Text;

namespace xEpWfbDyNbgusJLWu2;

internal static class Cmr5WCJccdGyiFDtfo
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void nxbqRAh1e(this StringBuilder P_0, string P_1)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		for (int i = 0; i < P_1.Length && i < P_0.Length; i++)
		{
			if (P_0[P_0.Length - 1 - i] != P_1[P_1.Length - 1 - i])
			{
				return;
			}
		}
		P_0.Length -= P_1.Length;
	}
}
