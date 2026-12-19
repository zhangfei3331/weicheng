using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using AGV.Sensor;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.SencerControl;

internal class BitsSencerFactory
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public CheckBox chk;

		public IBitDisplaySensor sencer;

		public int index;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass12_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddCheckBox_003Eb__0()
		{
			((ToggleButton)chk).IsChecked = (sencer as ISwitchSensor).OnOrOff(index);
		}
	}

	private Grid uFucTNgk7;

	public bool vLnUY87nf;

	private List<CheckBox> F1WtyjE31;

	private Dictionary<string, string> BeiCZYxo0;

	private Dictionary<string, string> LJ80f6K4E;

	private Dictionary<CheckBox, string> IilvvmvN6;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BitsSencerFactory(Grid P_0)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		vLnUY87nf = true;
		F1WtyjE31 = new List<CheckBox>();
		BeiCZYxo0 = new Dictionary<string, string>
		{
			{ "货叉上限位", "貨叉上限位" },
			{ "货叉下限位", "貨叉下限位" },
			{ "货叉上升", "貨叉上升" },
			{ "货叉下降", "貨叉下降" },
			{ "货叉前移", "貨叉前移" },
			{ "货叉左移", "貨叉左移" },
			{ "货叉右移", "貨叉右移" },
			{ "货叉后移", "貨叉後移" },
			{ "货叉张开", "貨叉張開" },
			{ "货叉松开", "貨叉鬆開" },
			{ "货叉合拢", "貨叉合攏" },
			{ "货叉夹紧", "貨叉夾緊" },
			{ "货叉俯仰", "貨叉俯仰" },
			{ "货叉前倾", "貨叉前傾" },
			{ "货叉慢速前移", "貨叉慢速前移" },
			{ "货叉慢速后移", "貨叉慢速後移" },
			{ "GPIO下发", "GPIO下發" },
			{ "跳闸", "跳閘" },
			{ "上视补光灯", "上視補光燈" },
			{ "下视补光灯", "下視補光燈" },
			{ "下视相机", "下視相機" },
			{ "上视相机", "上視相機" },
			{ "其他相机", "其它相機" },
			{ "抱闸", "抱閘" },
			{ "喇叭", "喇叭" },
			{ "蜂鸣器", "蜂鳴器" },
			{ "原车电源", "原車電源" },
			{ "充电使能", "充電使能" },
			{ "泵电机使能", "泵電機使能" },
			{ "手柄使能", "手柄使能" },
			{ "上视相机同步", "上視相機同步" },
			{ "全部驱动器使能", "全部驅動器使能" },
			{ "红灯", "紅燈" },
			{ "黄灯", "黃燈" },
			{ "左绿灯", "左綠燈" },
			{ "左黄灯", "左黃燈" },
			{ "左红灯", "左紅燈" },
			{ "右绿灯", "右綠燈" },
			{ "右黄灯", "右黃燈" },
			{ "右红灯", "右紅燈" },
			{ "后激光1", "後激光1" },
			{ "后激光2", "後激光2" },
			{ "后激光3", "後激光3" },
			{ "后激光4", "後激光4" },
			{ "后激光5", "後激光5" },
			{ "喇叭声音1", "喇叭聲音1" },
			{ "喇叭声音2", "喇叭聲音2" },
			{ "喇叭声音3", "喇叭聲音3" },
			{ "喇叭声音4", "喇叭聲音4" },
			{ "喇叭声音5", "喇叭聲音5" },
			{ "铺路灯", "鋪路燈" },
			{ "安全锁定复位", "Safe Lock" },
			{ "舵角零位", "Zero Angle" },
			{ "高度编码器重置", "HeightCoderReset" },
			{ "舵角编码器重置", "StreeingCoderReset" },
			{ "步进电机重置", "MotorReset" },
			{ "底层停车恢复", "LowLayerStopReset" },
			{ "正在充电", "Charging" },
			{ "照明灯", "Floodlight" },
			{ "刹车灯", "BrakeLight" },
			{ "电量灯黄", "BatteryLightY" },
			{ "电量灯红", "BatteryLightR" },
			{ "左转向灯", "LampForTurningLeft" },
			{ "右转向灯", "LampForTurningLeft" },
			{ "驱动器断电", "TorqueOffGPIO" },
			{ "全车断电", "Shutdown" },
			{ "禁用激光", "DisableLaser" },
			{ "驻车", "Parking" },
			{ "屏蔽装载错误", "MuteLoadError" },
			{ "自动重启许可", "DisableAutoRestart" },
			{ "复位按钮灯", "LightReset" },
			{ "急停", "Stop" },
			{ "暂停", "Pause" },
			{ "复位", "Reset" },
			{ "左货叉碰撞", "LeftBackCollision" },
			{ "左货叉障碍物", "LeftBackObstacle" },
			{ "右货叉障碍物", "RightBackObstacle" },
			{ "右货叉碰撞", "RightBackCollision" },
			{ "下货叉左后避障开关", "DownLeftBackObstacle" },
			{ "下货叉左后碰撞开关", "DownLeftBackCollision" },
			{ "下货叉右后避障开关", "DownRightBackObstacle" },
			{ "高处障碍物1", "OverheadObstacle1" },
			{ "高处障碍物2", "OverheadObstacle2" },
			{ "左货叉下压检查", "LeftForkConstriction" },
			{ "右货叉下压检查", "RightForkConstriction" },
			{ "左货叉2下压检查", "LeftFork2Constriction" },
			{ "右货叉2下压检查", "RightFork2Constriction" },
			{ "手柄货叉上升", "HandleLiftUp" },
			{ "手柄货叉下降", "HandleLiftDown" },
			{ "手柄货叉左移", "HandleLiftLeft" },
			{ "手柄货叉右移", "HandleLiftRight" },
			{ "手柄货叉前移", "HandleLiftForward" },
			{ "手柄货叉后移", "HandleLiftBackward" },
			{ "手柄货叉前倾", "HandleLiftForerake" },
			{ "手柄货叉后倾", "HandleLiftForerake" },
			{ "手柄运动慢速", "HandleSpeedSlow" },
			{ "手柄运动中速", "HandleSpeedMedium" },
			{ "手柄运动快速", "HandleSpeedFast" },
			{ "手柄喇叭", "HandleHorn" },
			{ "强制移动", "ForceMove" },
			{ "钥匙开关", "Key" },
			{ "遥控暂停", "RemotePause" },
			{ "遥控继续", "RemoteContinue" },
			{ "继续", "Continue" },
			{ "重试", "Retry" },
			{ "车前碰撞", "FowardCollision" },
			{ "车左侧碰撞", "LeftCollision" },
			{ "车右侧碰撞", "RightCollision" },
			{ "踏板", "StandBoard" },
			{ "左激光短距离", "LaserLeftClose" },
			{ "左激光中距离", "LaserLeftMedium" },
			{ "左激光远距离", "LaserLeftFar" },
			{ "左激光短故障", "LaserLeftBreakdown" },
			{ "右激光短距离", "LaserRightClose" },
			{ "右激光中距离", "LaserRightMedium" },
			{ "右激光远距离", "LaserRightFar" },
			{ "右激光短故障", "LaserRightBreakdown" },
			{ "前激光短距离", "LaserFrontClose" },
			{ "前激光中距离", "LaserFrontMedium" },
			{ "前激光远距离", "LaserFrontFar" },
			{ "前激光短故障", "LaserFrontBreakdown" },
			{ "后激光短距离", "LaserBackClose" },
			{ "后激光中距离", "LaserBackMedium" },
			{ "后激光远距离", "LaserBackFar" },
			{ "后激光短故障", "LaserBackBreakdown" },
			{ "货叉物料检测开关左内", "LiftLaserLeftInner" },
			{ "货叉物料检测开关左外", "LiftLaserLeftOuter" },
			{ "货叉物料检测开关右内", "LiftLaserRightInner" },
			{ "货叉物料检测开关右外", "LiftLaserRightOuter" },
			{ "接触到货物", "TouchGoods" },
			{ "接触到货物2", "TouchGoods2" },
			{ "接触到货物1", "TouchGoods1" },
			{ "错误的倾角", "WrongForkObliquity" },
			{ "舵角编码器未初始化", "SteeringCoderError" },
			{ "步进电机未初始化", "MotorError" },
			{ "高度编码器异常", "HeightCoderError" },
			{ "底层停车", "LowLayerStop" },
			{ "左边超声波", "LeftUltrasonic" },
			{ "左边超声波2", "LeftUltrasonic2" },
			{ "右边超声波", "RightUltrasonic" },
			{ "右边超声波2", "RightUltrasonic2" },
			{ "手柄拉下", "HandlePull" },
			{ "货叉高度触发器", "LiftHeightTrigger" },
			{ "货叉在顶部", "HandleMoveUpward" },
			{ "货叉在底部", "HandleMoveDownward" },
			{ "货叉在前", "HandleMoveForward" },
			{ "货叉在后", "HandleMoveBackward" },
			{ "手动模式", "ManualMode" },
			{ "自动模式", "AutoMode" },
			{ "货物超高检测1", "GoodsHeight1" },
			{ "货物超高检测2", "GoodsHeight2" },
			{ "货物超宽检测1", "GoodsWidth1" },
			{ "货物超宽检测2", "GoodsWidth2" },
			{ "地面检测1", "Ground1" },
			{ "地面检测2", "Ground2" },
			{ "原车断电", "TorqueOff" },
			{ "原车抱闸状态", "BrakeStatus" },
			{ "充电确认", "ChargeStopped" },
			{ "通讯异常", "CommunicationError" },
			{ "手柄在位", "HandleEnable" },
			{ "手动充电", "Charging" }
		};
		LJ80f6K4E = new Dictionary<string, string>
		{
			{ "货叉上限位", "LiftUpPoint" },
			{ "货叉下限位", "LiftDownPoint" },
			{ "货叉上升", "LiftUp" },
			{ "货叉下降", "LiftDown" },
			{ "货叉前移", "ForkForward" },
			{ "货叉左移", "ForkLeftwards" },
			{ "货叉右移", "ForkRightwards" },
			{ "货叉后移", "ForkBackward" },
			{ "货叉张开", "ForkRelease" },
			{ "货叉松开", "HandleLiftRelease" },
			{ "货叉合拢", "ForkClamp" },
			{ "货叉夹紧", "HandleLiftClamp" },
			{ "货叉俯仰", "ForkPitchUpwards" },
			{ "货叉前倾", "ForkPitchDownwards" },
			{ "货叉慢速前移", "ForkForwardSlowly" },
			{ "货叉慢速后移", "ForkBackwardSlowly" },
			{ "GPIO下发", "GPIO" },
			{ "跳闸", "SkipBreak" },
			{ "上视补光灯", "CameraLedUp" },
			{ "下视补光灯", "CameraLedDown" },
			{ "下视相机", "CameraOutputDown" },
			{ "上视相机", "CameraOutputUp" },
			{ "其他相机", "CameraOutputOther" },
			{ "抱闸", "Brake" },
			{ "喇叭", "Horn" },
			{ "蜂鸣器", "Speaker" },
			{ "原车电源", "Fan" },
			{ "充电使能", "ChargingEnable" },
			{ "泵电机使能", "PumpEnable" },
			{ "手柄使能", "HandleEnable" },
			{ "上视相机同步", "UpCameral" },
			{ "全部驱动器使能", "DriversEnable" },
			{ "红灯", "Red Led" },
			{ "黄灯", "Yellow Led" },
			{ "左绿灯", "LightLeftG" },
			{ "左黄灯", "LightLeftY" },
			{ "左红灯", "LightLeftR" },
			{ "右绿灯", "LightRightG" },
			{ "右黄灯", "LightRightY" },
			{ "右红灯", "LightRightR" },
			{ "前激光1", "LaserFront1" },
			{ "前激光2", "LaserFront2" },
			{ "前激光3", "LaserFront3" },
			{ "前激光4", "LaserFront4" },
			{ "左激光1", "LaserLeft1" },
			{ "左激光2", "LaserLeft2" },
			{ "左激光3", "LaserLeft3" },
			{ "左激光4", "LaserLeft4" },
			{ "左激光5", "LaserLeft5" },
			{ "右激光1", "LaserRight1" },
			{ "右激光2", "LaserRight2" },
			{ "右激光3", "LaserRight3" },
			{ "右激光4", "LaserRight4" },
			{ "右激光5", "LaserRight5" },
			{ "后激光1", "LaserBack1" },
			{ "后激光2", "LaserBack2" },
			{ "后激光3", "LaserBack3" },
			{ "后激光4", "LaserBack4" },
			{ "后激光5", "LaserBack5" },
			{ "喇叭声音1", "PlaySound1" },
			{ "喇叭声音2", "PlaySound2" },
			{ "喇叭声音3", "PlaySound3" },
			{ "喇叭声音4", "PlaySound4" },
			{ "喇叭声音5", "PlaySound5" },
			{ "铺路灯", "Load Led" },
			{ "安全锁定复位", "Safe Lock" },
			{ "舵角零位", "Zero Angle" },
			{ "高度编码器重置", "HeightCoderReset" },
			{ "舵角编码器重置", "StreeingCoderReset" },
			{ "步进电机重置", "MotorReset" },
			{ "底层停车恢复", "LowLayerStopReset" },
			{ "正在充电", "Charging" },
			{ "照明灯", "Floodlight" },
			{ "刹车灯", "BrakeLight" },
			{ "电量灯黄", "BatteryLightY" },
			{ "电量灯红", "BatteryLightR" },
			{ "左转向灯", "LampForTurningLeft" },
			{ "右转向灯", "LampForTurningLeft" },
			{ "驱动器断电", "TorqueOffGPIO" },
			{ "全车断电", "Shutdown" },
			{ "禁用激光", "DisableLaser" },
			{ "驻车", "Parking" },
			{ "屏蔽装载错误", "MuteLoadError" },
			{ "自动重启许可", "DisableAutoRestart" },
			{ "复位按钮灯", "LightReset" },
			{ "急停", "Stop" },
			{ "暂停", "Pause" },
			{ "复位", "Reset" },
			{ "左货叉碰撞", "LeftBackCollision" },
			{ "左货叉障碍物", "LeftBackObstacle" },
			{ "右货叉障碍物", "RightBackObstacle" },
			{ "右货叉碰撞", "RightBackCollision" },
			{ "下货叉左后避障开关", "DownLeftBackObstacle" },
			{ "下货叉左后碰撞开关", "DownLeftBackCollision" },
			{ "下货叉右后避障开关", "DownRightBackObstacle" },
			{ "高处障碍物1", "OverheadObstacle1" },
			{ "高处障碍物2", "OverheadObstacle2" },
			{ "左货叉下压检查", "LeftForkConstriction" },
			{ "右货叉下压检查", "RightForkConstriction" },
			{ "左货叉2下压检查", "LeftFork2Constriction" },
			{ "右货叉2下压检查", "RightFork2Constriction" },
			{ "手柄货叉上升", "HandleLiftUp" },
			{ "手柄货叉下降", "HandleLiftDown" },
			{ "手柄货叉左移", "HandleLiftLeft" },
			{ "手柄货叉右移", "HandleLiftRight" },
			{ "手柄货叉前移", "HandleLiftForward" },
			{ "手柄货叉后移", "HandleLiftBackward" },
			{ "手柄货叉前倾", "HandleLiftForerake" },
			{ "手柄货叉后倾", "HandleLiftForerake" },
			{ "手柄运动慢速", "HandleSpeedSlow" },
			{ "手柄运动中速", "HandleSpeedMedium" },
			{ "手柄运动快速", "HandleSpeedFast" },
			{ "手柄喇叭", "HandleHorn" },
			{ "强制移动", "ForceMove" },
			{ "钥匙开关", "Key" },
			{ "遥控暂停", "RemotePause" },
			{ "遥控继续", "RemoteContinue" },
			{ "继续", "Continue" },
			{ "重试", "Retry" },
			{ "车前碰撞", "FowardCollision" },
			{ "车左侧碰撞", "LeftCollision" },
			{ "车右侧碰撞", "RightCollision" },
			{ "踏板", "StandBoard" },
			{ "左激光短距离", "LaserLeftClose" },
			{ "左激光中距离", "LaserLeftMedium" },
			{ "左激光远距离", "LaserLeftFar" },
			{ "左激光短故障", "LaserLeftBreakdown" },
			{ "右激光短距离", "LaserRightClose" },
			{ "右激光中距离", "LaserRightMedium" },
			{ "右激光远距离", "LaserRightFar" },
			{ "右激光短故障", "LaserRightBreakdown" },
			{ "前激光短距离", "LaserFrontClose" },
			{ "前激光中距离", "LaserFrontMedium" },
			{ "前激光远距离", "LaserFrontFar" },
			{ "前激光短故障", "LaserFrontBreakdown" },
			{ "后激光短距离", "LaserBackClose" },
			{ "后激光中距离", "LaserBackMedium" },
			{ "后激光远距离", "LaserBackFar" },
			{ "后激光短故障", "LaserBackBreakdown" },
			{ "货叉物料检测开关左内", "LiftLaserLeftInner" },
			{ "货叉物料检测开关左外", "LiftLaserLeftOuter" },
			{ "货叉物料检测开关右内", "LiftLaserRightInner" },
			{ "货叉物料检测开关右外", "LiftLaserRightOuter" },
			{ "接触到货物", "TouchGoods" },
			{ "接触到货物2", "TouchGoods2" },
			{ "接触到货物1", "TouchGoods1" },
			{ "错误的倾角", "WrongForkObliquity" },
			{ "舵角编码器未初始化", "SteeringCoderError" },
			{ "步进电机未初始化", "MotorError" },
			{ "高度编码器异常", "HeightCoderError" },
			{ "底层停车", "LowLayerStop" },
			{ "左边超声波", "LeftUltrasonic" },
			{ "左边超声波2", "LeftUltrasonic2" },
			{ "右边超声波", "RightUltrasonic" },
			{ "右边超声波2", "RightUltrasonic2" },
			{ "手柄拉下", "HandlePull" },
			{ "货叉高度触发器", "LiftHeightTrigger" },
			{ "货叉在顶部", "HandleMoveUpward" },
			{ "货叉在底部", "HandleMoveDownward" },
			{ "货叉在前", "HandleMoveForward" },
			{ "货叉在后", "HandleMoveBackward" },
			{ "手动模式", "ManualMode" },
			{ "自动模式", "AutoMode" },
			{ "货物超高检测1", "GoodsHeight1" },
			{ "货物超高检测2", "GoodsHeight2" },
			{ "货物超宽检测1", "GoodsWidth1" },
			{ "货物超宽检测2", "GoodsWidth2" },
			{ "地面检测1", "Ground1" },
			{ "地面检测2", "Ground2" },
			{ "原车断电", "TorqueOff" },
			{ "原车抱闸状态", "BrakeStatus" },
			{ "充电确认", "ChargeStopped" },
			{ "通讯异常", "CommunicationError" },
			{ "手柄在位", "HandleEnable" },
			{ "手动充电", "Charging" }
		};
		IilvvmvN6 = new Dictionary<CheckBox, string>();
		base._002Ector();
		uFucTNgk7 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Action W2r5bqVS2(IBitDisplaySensor P_0)
	{
		Action action = null;
		if (P_0.BitDisplays != null)
		{
			foreach (BitDisplay bitDisplay in P_0.BitDisplays)
			{
				action = (Action)Delegate.Combine(action, vGB9WK09A(P_0, bitDisplay.Index, bitDisplay.Row, bitDisplay.Column, bitDisplay.Text));
			}
		}
		return action;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void uE0sqtjAi(int P_0)
	{
		switch (P_0)
		{
		case 1:
			F1WtyjE31.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (CheckBox val) =>
			{
				((ContentControl)val).Content = (LJ80f6K4E.ContainsKey(((FrameworkElement)val).Tag.ToString()) ? LJ80f6K4E[((FrameworkElement)val).Tag.ToString()] : ((ContentControl)val).Content);
			});
			return;
		case 2:
			F1WtyjE31.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (CheckBox val) =>
			{
				((ContentControl)val).Content = (BeiCZYxo0.ContainsKey(((FrameworkElement)val).Tag.ToString()) ? BeiCZYxo0[((FrameworkElement)val).Tag.ToString()] : ((ContentControl)val).Content);
			});
			return;
		}
		F1WtyjE31.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (CheckBox val) =>
		{
			((ContentControl)val).Content = IilvvmvN6[val];
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Action vGB9WK09A(IBitDisplaySensor P_0, int P_1, int P_2, int P_3, string P_4)
	{
		ryhOxkf8X(P_2);
		fyqfO8CnU(P_3);
		return (Action)Delegate.Combine(null, RSAnZwKSn(P_0, P_1, P_2, P_3, P_4));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ryhOxkf8X(int P_0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		while (P_0 + 1 > uFucTNgk7.RowDefinitions.Count)
		{
			RowDefinition val = new RowDefinition
			{
				Height = new GridLength(0.0, (GridUnitType)0)
			};
			uFucTNgk7.RowDefinitions.Add(val);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fyqfO8CnU(int P_0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		while (P_0 + 1 > uFucTNgk7.ColumnDefinitions.Count)
		{
			ColumnDefinition val = new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			};
			uFucTNgk7.ColumnDefinitions.Add(val);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Action RSAnZwKSn(IBitDisplaySensor P_0, int P_1, int P_2, int P_3, string P_4)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals16.sencer = P_0;
		int num = 0;
		if (P_2 == 0)
		{
			num = 50;
		}
		if (vLnUY87nf)
		{
			CS_0024_003C_003E8__locals16.chk = new CheckBox
			{
				Foreground = (Brush)new SolidColorBrush(Colors.White),
				BorderThickness = new Thickness(0.0, 0.0, 0.0, 2.0),
				Margin = new Thickness(10.0, (double)num, 10.0, 10.0),
				VerticalAlignment = (VerticalAlignment)1,
				FontSize = 20.0
			};
		}
		else
		{
			CS_0024_003C_003E8__locals16.chk = new CheckBox();
		}
		((ContentControl)CS_0024_003C_003E8__locals16.chk).Content = P_4;
		((FrameworkElement)CS_0024_003C_003E8__locals16.chk).Tag = P_4;
		Grid.SetRow((UIElement)(object)CS_0024_003C_003E8__locals16.chk, P_2);
		Grid.SetColumn((UIElement)(object)CS_0024_003C_003E8__locals16.chk, P_3);
		((Panel)uFucTNgk7).Children.Add((UIElement)(object)CS_0024_003C_003E8__locals16.chk);
		CS_0024_003C_003E8__locals16.index = P_1;
		if (!F1WtyjE31.Contains(CS_0024_003C_003E8__locals16.chk))
		{
			F1WtyjE31.Add(CS_0024_003C_003E8__locals16.chk);
		}
		if (!IilvvmvN6.ContainsKey(CS_0024_003C_003E8__locals16.chk))
		{
			IilvvmvN6.Add(CS_0024_003C_003E8__locals16.chk, P_4);
		}
		return [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			((ToggleButton)CS_0024_003C_003E8__locals16.chk).IsChecked = (CS_0024_003C_003E8__locals16.sencer as ISwitchSensor).OnOrOff(CS_0024_003C_003E8__locals16.index);
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void uXRo1IRGd(CheckBox P_0)
	{
		((ContentControl)P_0).Content = (LJ80f6K4E.ContainsKey(((FrameworkElement)P_0).Tag.ToString()) ? LJ80f6K4E[((FrameworkElement)P_0).Tag.ToString()] : ((ContentControl)P_0).Content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void pgfiF441j(CheckBox P_0)
	{
		((ContentControl)P_0).Content = (BeiCZYxo0.ContainsKey(((FrameworkElement)P_0).Tag.ToString()) ? BeiCZYxo0[((FrameworkElement)P_0).Tag.ToString()] : ((ContentControl)P_0).Content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void zKkJKMhla(CheckBox P_0)
	{
		((ContentControl)P_0).Content = IilvvmvN6[P_0];
	}
}
