using AGV.RunStatus;

namespace AGV.Motion;

public struct StructMovingParameters
{
	public RunStatusType RunStatus;

	public Posture AGVPosture;

	public Posture ArmPosture;

	public double Length;

	public bool Brake;

	public bool ForkStop;

	public double VelocityMax;

	public double SteeringAngle;

	public double Velocity;

	public bool ArmButtom;

	public bool ArmTop;

	public double HandleVelocity;

	public double HandleAngle;

	public ForkChannel HandleForkChannel;

	public double HandleLiftVelocity;

	public double LiftPositionForX;

	public double LiftPositionForY;

	public double LiftPositionForZ;

	public double LiftPositionForTilt;

	public double LiftPositionForC;

	public Posture TargetPosture;

	public bool AdaptiveMode;

	public Posture OdoArmPosture;

	public double AdaptiveOffset;

	public bool BrakeStatus;

	public bool RelativeAdaptiveMode;

	public string RelativeAdaptiveMask;

	public Posture RelativeTargetPosture;
}
