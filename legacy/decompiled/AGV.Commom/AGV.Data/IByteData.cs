namespace AGV.Data;

public interface IByteData
{
	bool IsLittleEndian { get; }

	byte this[int index] { get; set; }

	long ReadInt64(int offset);

	int ReadInt32(int offset);

	short ReadInt16(int offset);

	float ReadSingle(int offset);

	double ReadDouble(int offset);

	int Write(int offset, bool value);

	int Write(int offset, byte value);

	int Write(int offset, long value);

	int Write(int offset, int value);

	int Write(int offset, short value);

	int Write(int offset, float value);

	int Write(int offset, double value);
}
