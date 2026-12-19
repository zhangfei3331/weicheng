using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace iKo4cQtDCJERC6afmTp;

internal class syZerytofnxIMotwmWY
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Emergency STamAlNruF(int P_0)
	{
		int num = (P_0 >> 20) & 0xF;
		if (num > 4 || num < 1)
		{
			return Emergency.Unknown;
		}
		return (Emergency)num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleCode pvqm8I6Wje(int P_0)
	{
		return (ModuleCode)(P_0 >> 24);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public syZerytofnxIMotwmWY()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
