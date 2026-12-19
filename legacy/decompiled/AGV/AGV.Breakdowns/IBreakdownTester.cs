namespace AGV.Breakdowns;

public interface IBreakdownTester
{
	bool Enable { get; }

	IBreakdown Test();

	void Config();

	void Close();
}
