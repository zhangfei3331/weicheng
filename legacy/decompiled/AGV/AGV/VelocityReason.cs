using System.Runtime.CompilerServices;
using XSG2XZvnYr9JGfk2nT;

namespace AGV;

internal static class VelocityReason
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string PdlHs280nV(this KWfQeLGPsL366ktBZq P_0)
	{
		return P_0 switch
		{
			(KWfQeLGPsL366ktBZq)1 => "中控限速", 
			(KWfQeLGPsL366ktBZq)2 => "管制区域", 
			(KWfQeLGPsL366ktBZq)3 => "货叉障碍物", 
			(KWfQeLGPsL366ktBZq)4 => "近距激光", 
			(KWfQeLGPsL366ktBZq)5 => "中距激光", 
			(KWfQeLGPsL366ktBZq)6 => "远距激光", 
			KWfQeLGPsL366ktBZq.Kinect => "Kinect", 
			KWfQeLGPsL366ktBZq.KeepStill => "KeepStill", 
			(KWfQeLGPsL366ktBZq)9 => "用户限速", 
			(KWfQeLGPsL366ktBZq)10 => "货叉高度限速", 
			(KWfQeLGPsL366ktBZq)11 => "区域限速", 
			(KWfQeLGPsL366ktBZq)12 => "后货叉检测", 
			(KWfQeLGPsL366ktBZq)13 => "取货限速", 
			(KWfQeLGPsL366ktBZq)14 => "超声波", 
			(KWfQeLGPsL366ktBZq)15 => "货叉障碍物", 
			(KWfQeLGPsL366ktBZq)17 => "高处障碍物", 
			(KWfQeLGPsL366ktBZq)16 => "安全限制", 
			(KWfQeLGPsL366ktBZq)18 => "安全距离检测", 
			KWfQeLGPsL366ktBZq.Start => "启动限速", 
			(KWfQeLGPsL366ktBZq)21 => "维护模式限速", 
			(KWfQeLGPsL366ktBZq)22 => "手柄未下压", 
			(KWfQeLGPsL366ktBZq)19 => "后端激光", 
			_ => "", 
		};
	}
}
