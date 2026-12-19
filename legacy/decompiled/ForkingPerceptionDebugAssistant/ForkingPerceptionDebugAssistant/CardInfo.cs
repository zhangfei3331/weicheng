using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct CardInfo
{
	[FieldOffset(0)]
	public short card_id;

	[FieldOffset(2)]
	public short min_size_of_potsize;

	[FieldOffset(4)]
	public short max_size_of_potsize;

	[FieldOffset(6)]
	public short pallet_number;

	[FieldOffset(8)]
	public unsafe int* templt;

	[FieldOffset(12)]
	public short pallet_width;

	[FieldOffset(14)]
	public short card_length;

	[FieldOffset(16)]
	public short card_width;

	[FieldOffset(18)]
	public short expand_cross_dist;

	[FieldOffset(20)]
	public short expand_lengthways_dist;

	[FieldOffset(22)]
	public short dist_both_cross_and_pallet;
}
