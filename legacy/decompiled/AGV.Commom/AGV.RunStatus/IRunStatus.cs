namespace AGV.RunStatus;

public interface IRunStatus
{
	RunStatusType RunStatusType { get; }

	string Information { get; }

	IRunStatus Interrupt();

	IRunStatus TransForm();

	bool TryComplete();
}
