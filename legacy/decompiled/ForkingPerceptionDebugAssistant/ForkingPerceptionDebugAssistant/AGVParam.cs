using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct AGVParam
{
	[FieldOffset(0)]
	public float fork_length;

	[FieldOffset(4)]
	public float fork_thickness;

	[FieldOffset(8)]
	public float fork_width;

	[FieldOffset(12)]
	public float both_fork_dist;

	[FieldOffset(16)]
	public float pallet_height_difference;
}
