using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;

namespace AGV.Breakdowns.Tester;

public class DiagnosisBreakdownTester : BreakdownTester
{
	private static IEnumerable<int> xoFGpfyNmV;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Test(IEnumerable<int> errorCode)
	{
		Interlocked.Exchange(ref xoFGpfyNmV, errorCode);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		IEnumerable<int> enumerable = xoFGpfyNmV;
		if (enumerable == null)
		{
			return null;
		}
		if (enumerable.Count() == 0)
		{
			return null;
		}
		enumerable.OrderByDescending([MethodImpl(MethodImplOptions.NoInlining)] (int o) =>
		{
			return syZerytofnxIMotwmWY.STamAlNruF(o);
		});
		int num = enumerable.First();
		return new Breakdown(num, syZerytofnxIMotwmWY.STamAlNruF(num));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DiagnosisBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
