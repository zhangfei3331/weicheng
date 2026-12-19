using System.Runtime.CompilerServices;

namespace AGV.RunStatus;

public static class RunStatusTypeTools
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetDescription(this RunStatusType type)
	{
		return type switch
		{
			RunStatusType.Prepare => "初始化状态", 
			RunStatusType.StandBy => "待命状态", 
			RunStatusType.Auto => "自动运行状态", 
			RunStatusType.Adjust => "定位矫正状态", 
			RunStatusType.Manual => "维护模式", 
			RunStatusType.Breakdown => "异常状态", 
			RunStatusType.Sleep => "睡眠模式", 
			RunStatusType.Halt => "关机模式", 
			RunStatusType.ManualSelfVerify => "人工自检", 
			RunStatusType.PowerOnSelfVerify => "开机自检", 
			_ => "未知", 
		};
	}
}
