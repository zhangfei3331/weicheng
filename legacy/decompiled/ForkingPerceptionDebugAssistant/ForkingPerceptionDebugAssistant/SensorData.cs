using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct SensorData
{
	[FieldOffset(0)]
	public long time;

	[FieldOffset(8)]
	public short checkDist;

	[FieldOffset(10)]
	public short laserPotsSize;

	[FieldOffset(12)]
	public unsafe Pose2D* laser;

	[FieldOffset(16)]
	public Odom odom;

	[FieldOffset(40)]
	public float fork_X_Value;

	[FieldOffset(44)]
	public float fork_Y_Value;

	[FieldOffset(48)]
	public float fork_Z_Value;

	[FieldOffset(52)]
	public int reserve;
}
