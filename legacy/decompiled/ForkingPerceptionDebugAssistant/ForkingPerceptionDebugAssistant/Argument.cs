using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

[StructLayout(LayoutKind.Explicit)]
public struct Argument
{
	[FieldOffset(0)]
	public byte key0;

	[FieldOffset(1)]
	public byte key1;

	[FieldOffset(2)]
	public byte key2;

	[FieldOffset(3)]
	public byte key3;

	[FieldOffset(4)]
	public byte key4;

	[FieldOffset(5)]
	public byte key5;

	[FieldOffset(6)]
	public byte key6;

	[FieldOffset(7)]
	public byte key7;

	[FieldOffset(8)]
	public byte key8;

	[FieldOffset(9)]
	public byte key9;

	[FieldOffset(10)]
	public byte key10;

	[FieldOffset(11)]
	public byte key11;

	[FieldOffset(12)]
	public byte key12;

	[FieldOffset(13)]
	public byte key13;

	[FieldOffset(14)]
	public byte key14;

	[FieldOffset(15)]
	public byte key15;

	[FieldOffset(16)]
	public float value;
}
