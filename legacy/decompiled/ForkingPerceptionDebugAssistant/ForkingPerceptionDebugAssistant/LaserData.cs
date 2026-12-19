using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct LaserData
{
	[FieldOffset(0)]
	public short laserPotsSize;

	[FieldOffset(4)]
	public unsafe Pose2D* laser;
}
