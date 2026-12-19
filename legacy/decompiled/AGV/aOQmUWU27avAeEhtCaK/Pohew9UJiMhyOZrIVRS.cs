using AGV;

namespace aOQmUWU27avAeEhtCaK;

internal interface Pohew9UJiMhyOZrIVRS
{
	Posture? ExpectedTargetOdoPosture { get; }

	Posture? TargetOdoPosture { get; }

	Posture? RelativeTargetPosture { get; }

	Posture RelativeEndPosture { get; }

	string DetectPostureMask { get; }

	void Config();

	void Reset();

	bool IsCompleted();

	void Close();

	void RefreshWithLaserData();

	void LogError();

	void ResetPostureMask(string P_0 = "XYZT");

	void ResetPostureMaskExcept(string P_0);

	void SetupExpectedTargetPosture(Posture P_0, double P_1);

	bool IsPerceptionResultValid();

	bool UpdatePostures(Posture P_0, string P_1);
}
