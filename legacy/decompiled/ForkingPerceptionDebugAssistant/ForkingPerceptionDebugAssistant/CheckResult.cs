using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct CheckResult
{
	[FieldOffset(0)]
	public Pose2D goal;

	[FieldOffset(20)]
	public Pose2D nearPose;

	[FieldOffset(40)]
	public STATE state;

	[FieldOffset(44)]
	public float angle;

	[FieldOffset(48)]
	public int cardID;

	[FieldOffset(52)]
	public int width;

	[FieldOffset(56)]
	public int height;

	[FieldOffset(60)]
	public int hole_size;

	[FieldOffset(64)]
	public int pallet_size;

	[FieldOffset(68)]
	public unsafe int* holes;

	[FieldOffset(72)]
	public unsafe int* pallets;
}
