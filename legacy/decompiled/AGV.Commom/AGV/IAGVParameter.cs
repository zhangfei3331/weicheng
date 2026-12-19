using System;

namespace AGV;

public interface IAGVParameter
{
	DateTime Time { get; }

	Posture Posture { get; }

	Posture Odometer { get; }

	Posture ArmPosture { get; }

	double SteeringAngle { get; }

	double Velocity { get; }

	double Length { get; }

	bool ArmButtom { get; }

	bool ArmTop { get; }

	double LiftX { get; }

	double LiftY { get; }

	double LiftHeight { get; }

	double LiftC { get; }

	double LiftP { get; }

	Posture PalletPosture { get; set; }

	bool? CarryGoods { get; }

	bool TouchGoods { get; }

	void UpdateCarryGoods(bool carryGoods);
}
