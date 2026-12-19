namespace AGV.Data;

public interface IDataAdapter
{
	bool IsOpened { get; }

	int Read(byte[] buffer, int offset, int count);

	bool Write(byte[] buffer);

	bool Write(byte[] buffer, int offset, int count);

	void Close();

	void Open();
}
