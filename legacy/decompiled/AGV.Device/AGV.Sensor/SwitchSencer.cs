using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class SwitchSencer : DataSensor, IBitDisplaySensor, ISwitchSensor
{
	private static readonly int sSKUhem1B2;

	[CompilerGenerated]
	private SwitchSencerValue JHMUA4JKSv;

	[CompilerGenerated]
	private List<BitDisplay> bAYUnuUhnr;

	[CompilerGenerated]
	private int zCoUuKc4l7;

	[XmlAttribute]
	public int LowLayerStopDelay;

	private bool pcTUd1LisW;

	private Queue<byte[]> CCXUfnE6lp;

	private int RYPUrnjZrA;

	[XmlElement]
	public SwitchSencerValue SwitchSencerValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JHMUA4JKSv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JHMUA4JKSv = value;
		}
	}

	[XmlArray("BitDisplays")]
	[XmlArrayItem("BitDisplay")]
	public List<BitDisplay> BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bAYUnuUhnr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bAYUnuUhnr = value;
		}
	}

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zCoUuKc4l7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zCoUuKc4l7 = value;
		}
	}

	public double SignOfHandleMoveVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			bool bitState = GetBitState(SwitchSencerValue.HandleMoveForward);
			bool bitState2 = GetBitState(SwitchSencerValue.HandleMoveBackward);
			if (bitState && !bitState2)
			{
				return 1.0;
			}
			if (!bitState && bitState2)
			{
				return -1.0;
			}
			return 0.0;
		}
	}

	public double SignOfHandleLiftVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			bool bitState = GetBitState(SwitchSencerValue.HandleMoveUpward);
			bool bitState2 = GetBitState(SwitchSencerValue.HandleMoveDownward);
			if (bitState && !bitState2)
			{
				return 1.0;
			}
			if (!bitState && bitState2)
			{
				return -1.0;
			}
			return 0.0;
		}
	}

	public bool ManualMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.ManualMode);
		}
	}

	public bool MaintenanceMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.MaintenanceMode);
		}
	}

	public bool AutoMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.AutoMode);
		}
	}

	public bool ForkAtTop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftTop);
		}
	}

	public bool ForkAtBottom
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftButtom);
		}
	}

	public bool FowardCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.FowardCollision);
		}
	}

	public bool LeftCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LeftCollision);
		}
	}

	public bool RightCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.RightCollision);
		}
	}

	public bool SmokeDetected
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.SmokeDetected);
		}
	}

	public bool SafetySeat
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.SafetySeat);
		}
	}

	public bool LightCurtain
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LightCurtain);
		}
	}

	public bool StandBoard
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.StandBoard);
		}
	}

	public bool Floodlight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Floodlight);
		}
	}

	public bool Continue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.Continue))
			{
				return GetBitState(SwitchSencerValue.RemoteContinue);
			}
			return true;
		}
	}

	public bool Retry
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Retry);
		}
	}

	public bool Pause
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.Pause))
			{
				return GetBitState(SwitchSencerValue.RemotePause);
			}
			return true;
		}
	}

	public bool Reset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Reset);
		}
	}

	public bool Key
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Key);
		}
	}

	public bool Stop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Stop);
		}
	}

	public bool StopReset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (GetBitState(SwitchSencerValue.Stop))
			{
				return !pcTUd1LisW;
			}
			return false;
		}
	}

	public bool LeftBackCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LeftBackCollision);
		}
	}

	public bool RightBackCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.RightBackCollision);
		}
	}

	public bool RightBackObstacle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.RightBackObstacle);
		}
	}

	public bool LeftBackObstacle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LeftBackObstacle);
		}
	}

	public LaserState LaserBackState
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BxbUwVlNAO(SwitchSencerValue.LaserBackClose, SwitchSencerValue.LaserBackMedium, SwitchSencerValue.LaserBackFar, SwitchSencerValue.LaserBackBreakdown);
		}
	}

	public LaserState LaserFrontState
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BxbUwVlNAO(SwitchSencerValue.LaserFrontClose, SwitchSencerValue.LaserFrontMedium, SwitchSencerValue.LaserFrontFar, SwitchSencerValue.LaserFrontBreakdown);
		}
	}

	public LaserState LaserLeftState
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BxbUwVlNAO(SwitchSencerValue.LaserLeftClose, SwitchSencerValue.LaserLeftMedium, SwitchSencerValue.LaserLeftFar, SwitchSencerValue.LaserLeftBreakdown);
		}
	}

	public LaserState LaserRightState
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BxbUwVlNAO(SwitchSencerValue.LaserRightClose, SwitchSencerValue.LaserRightMedium, SwitchSencerValue.LaserRightFar, SwitchSencerValue.LaserRightBreakdown);
		}
	}

	public bool DownLeftBackCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.DownLeftBackCollision);
		}
	}

	public bool DownRightBackCollision
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.DownRightBackCollision);
		}
	}

	public bool DownRightBackObstacle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.DownRightBackObstacle);
		}
	}

	public bool DownLeftBackObstacle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.DownLeftBackObstacle);
		}
	}

	public bool OverheadObstacle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.OverheadObstacle1))
			{
				return GetBitState(SwitchSencerValue.OverheadObstacle2);
			}
			return true;
		}
	}

	public bool HandleLiftDown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftDown);
		}
	}

	public bool HandleLiftUp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftUp);
		}
	}

	public bool HandleLiftLeft
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftLeft);
		}
	}

	public bool HandleLiftRight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftRight);
		}
	}

	public bool HandleLiftForward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftForward);
		}
	}

	public bool HandleLiftBackward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftBackward);
		}
	}

	public bool HandleLiftForerake
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftForerake);
		}
	}

	public bool HandleLiftRetroversion
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftRetroversion);
		}
	}

	public bool HandleLiftClamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftClamp);
		}
	}

	public bool HandleLiftRelease
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleLiftRelease);
		}
	}

	public bool HandleHorn
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleHorn);
		}
	}

	public bool ForceMove
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.ForceMove);
		}
	}

	public bool HeightCoderError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HeightCoderError);
		}
	}

	public bool MotorError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.MotorError);
		}
	}

	public bool SteeringCoderError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.SteeringCoderError);
		}
	}

	public bool LowLayerStop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (RYPUrnjZrA > 0)
			{
				return true;
			}
			return GetBitState(SwitchSencerValue.LowLayerStop);
		}
	}

	public bool LiftLaserLeftInner
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftLaserLeftInner);
		}
	}

	public bool LiftLaserLeftOuter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftLaserLeftOuter);
		}
	}

	public bool LiftLaserRightInner
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftLaserRightInner);
		}
	}

	public bool LiftLaserRightOuter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftLaserRightOuter);
		}
	}

	public bool HandleEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.HandleEnable);
		}
	}

	public bool? ForkConstricted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (SwitchSencerValue.LeftForkConstriction == -1 && SwitchSencerValue.RightForkConstriction == -1)
			{
				return null;
			}
			if (SwitchSencerValue.RightFork2Constriction != -1 && SwitchSencerValue.LeftFork2Constriction != -1)
			{
				return GetBitState(SwitchSencerValue.LeftForkConstriction) || GetBitState(SwitchSencerValue.RightForkConstriction) || GetBitState(SwitchSencerValue.RightFork2Constriction) || GetBitState(SwitchSencerValue.LeftFork2Constriction);
			}
			return GetBitState(SwitchSencerValue.LeftForkConstriction) || GetBitState(SwitchSencerValue.RightForkConstriction);
		}
	}

	public bool CollisionHappening
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!FowardCollision && !DownLeftBackCollision && !DownRightBackCollision && !LeftBackCollision)
			{
				return RightBackCollision;
			}
			return true;
		}
	}

	public bool? ForkWellConstricted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (SwitchSencerValue.LeftForkConstriction == -1 || SwitchSencerValue.RightForkConstriction == -1)
			{
				return null;
			}
			if (SwitchSencerValue.RightFork2Constriction != -1 && SwitchSencerValue.LeftFork2Constriction != -1)
			{
				return GetBitState(SwitchSencerValue.LeftForkConstriction) && GetBitState(SwitchSencerValue.RightForkConstriction) && GetBitState(SwitchSencerValue.RightFork2Constriction) && GetBitState(SwitchSencerValue.LeftFork2Constriction);
			}
			return GetBitState(SwitchSencerValue.LeftForkConstriction) && GetBitState(SwitchSencerValue.RightForkConstriction);
		}
	}

	public bool Overheight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.GoodsHeight1))
			{
				return GetBitState(SwitchSencerValue.GoodsHeight2);
			}
			return true;
		}
	}

	public bool Overwidth
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.GoodsWidth1))
			{
				return GetBitState(SwitchSencerValue.GoodsWidth2);
			}
			return true;
		}
	}

	public bool TouchGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.TouchGoods) && !GetBitState(SwitchSencerValue.TouchGoods1))
			{
				return GetBitState(SwitchSencerValue.TouchGoods2);
			}
			return true;
		}
	}

	public bool TouchGoodsAll
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if ((!GetBitState(SwitchSencerValue.TouchGoods) || !GetBitState(SwitchSencerValue.TouchGoods1)) && (!GetBitState(SwitchSencerValue.TouchGoods2) || !GetBitState(SwitchSencerValue.TouchGoods1)))
			{
				if (GetBitState(SwitchSencerValue.TouchGoods2))
				{
					return GetBitState(SwitchSencerValue.TouchGoods);
				}
				return false;
			}
			return true;
		}
	}

	public bool WrongForkObliquity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.WrongForkObliquity);
		}
	}

	public bool LeftUltrasonic
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.LeftUltrasonic))
			{
				return GetBitState(SwitchSencerValue.LeftUltrasonic2);
			}
			return true;
		}
	}

	public bool RightUltrasonic
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!GetBitState(SwitchSencerValue.RightUltrasonic))
			{
				return GetBitState(SwitchSencerValue.RightUltrasonic2);
			}
			return true;
		}
	}

	public bool LampForTurningLeft
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LampForTurningLeft);
		}
	}

	public bool LampForTurningRight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LampForTurningRight);
		}
	}

	public bool TorqueOff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.TorqueOff);
		}
	}

	public bool LiftHeightTrigger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.LiftHeightTrigger);
		}
	}

	public bool BrakeStatus
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.BrakeStatus);
		}
	}

	public bool ChargeStopped
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.ChargeStopped);
		}
	}

	public bool Charging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.Charging);
		}
	}

	public bool CommunicationError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.CommunicationError);
		}
	}

	IEnumerable<BitDisplay> IBitDisplaySensor.BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BitDisplays;
		}
	}

	public bool ChargingSlow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.ChargingSlow);
		}
	}

	public bool InChargingArea
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetBitState(SwitchSencerValue.InChargingArea);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SwitchSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		CCXUfnE6lp = new Queue<byte[]>();
		base._002Ector(sSKUhem1B2);
		Length = sSKUhem1B2;
		LowLayerStopDelay = 200;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		pcTUd1LisW = Stop;
		base.Refresh(data, dataSpan);
		CCXUfnE6lp.Enqueue(base.Data.ToArray());
		if (CCXUfnE6lp.Count > 3)
		{
			CCXUfnE6lp.Dequeue();
		}
		if (GetBitState(SwitchSencerValue.LowLayerStop))
		{
			RYPUrnjZrA = LowLayerStopDelay;
		}
		RYPUrnjZrA--;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
		SwitchSencerValue.CheckDataLength(base.DataLength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LaserState BxbUwVlNAO(int P_0, int P_1, int P_2, int P_3)
	{
		LaserState laserState = LaserState.Close | LaserState.Medium | LaserState.Far | LaserState.Breakdown;
		foreach (byte[] item in CCXUfnE6lp)
		{
			laserState &= ixjU10j9IP(item, P_0, P_1, P_2, P_3);
		}
		return laserState;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static LaserState ixjU10j9IP(byte[] P_0, int P_1, int P_2, int P_3, int P_4)
	{
		LaserState laserState = LaserState.None;
		if (DataSensor.GetBitState(P_0, P_1))
		{
			laserState |= LaserState.Close;
		}
		if (DataSensor.GetBitState(P_0, P_2))
		{
			laserState |= LaserState.Medium;
		}
		if (DataSensor.GetBitState(P_0, P_3))
		{
			laserState |= LaserState.Far;
		}
		if (DataSensor.GetBitState(P_0, P_4))
		{
			laserState |= LaserState.Breakdown;
		}
		return laserState;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OnOrOff(int index)
	{
		return GetBitState(index);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SwitchSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		sSKUhem1B2 = 2;
	}
}
