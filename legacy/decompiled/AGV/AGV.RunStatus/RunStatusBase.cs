using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.DeviceUtility;
using AGV.Multilingual;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

public abstract class RunStatusBase : IRunStatus
{
	[CompilerGenerated]
	private static LightControl uuMp3iA6eT;

	[CompilerGenerated]
	private SwitchSencer FTCpOBW0IP;

	[CompilerGenerated]
	private IBatteryManager qNlpk7ftEX;

	[CompilerGenerated]
	private RunStatusType kO1pqrEO8D;

	private static OutputType LWBplmF4Uo;

	[CompilerGenerated]
	private int WLDp5b9L0q;

	public static LightControl LightControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return uuMp3iA6eT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			uuMp3iA6eT = value;
		}
	}

	protected SwitchSencer Switch
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FTCpOBW0IP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			FTCpOBW0IP = value;
		}
	}

	protected IBatteryManager Battery
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qNlpk7ftEX;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			qNlpk7ftEX = value;
		}
	}

	public virtual string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return RunStatusType.GetDescription();
		}
	}

	public RunStatusType RunStatusType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return kO1pqrEO8D;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			kO1pqrEO8D = value;
		}
	}

	public virtual string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (IBreakdown item in BreakdownManager.LalQzPqFBI().cx3GAKdZaV().OrderByDescending([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown o) =>
			{
				return o.Emergency;
			}))
			{
				string value = MultilingualHelper.CreateInstance().GetLanguageValueByKey("信息码：0x") + Convert.ToString(item.EventCode, 16) + "   " + MultilingualHelper.CreateInstance().GetLanguageValueByKey(" 提示：") + MultilingualHelper.CreateInstance().GetLanguageValueByKey(item.Information);
				stringBuilder.AppendLine(value);
				if ((int)item.Emergency > num)
				{
					num = (int)item.Emergency;
				}
			}
			ErrorLevel = num;
			return stringBuilder.ToString();
		}
	}

	public int ErrorLevel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WLDp5b9L0q;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			WLDp5b9L0q = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RunStatusBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		LWBplmF4Uo = OutputType.BatteryLightG;
		cbOpba9qSN();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void cbOpba9qSN()
	{
		LightControl = new LightControl();
		LightControl.Config();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected RunStatusBase(RunStatusType runStatusType)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		RunStatusType = runStatusType;
		Switch = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		Battery = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().First();
	}

	public abstract IRunStatus Interrupt();

	public abstract IRunStatus TransForm();

	public abstract bool TryComplete();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool BreakdownHappened()
	{
		return BreakdownManager.LalQzPqFBI().cx3GAKdZaV().Count([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
		{
			return item.Emergency > Emergency.Alarm;
		}) > 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool AlarmHappened()
	{
		return BreakdownManager.LalQzPqFBI().cx3GAKdZaV().Count([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
		{
			return item.Emergency == Emergency.Alarm;
		}) > 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected IRunStatus InterruptByBreakdown()
	{
		if (BreakdownHappened())
		{
			return new BreakdownStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetBatteryLight()
	{
		if (RunStatusType == RunStatusType.Prepare || RunStatusType == RunStatusType.StandBy || RunStatusType == RunStatusType.Breakdown)
		{
			if (Battery.IsAlmostFull)
			{
				LWBplmF4Uo = OutputType.BatteryLightG;
			}
			else if (Battery.IsLow)
			{
				LWBplmF4Uo = OutputType.BatteryLightR;
			}
			else
			{
				LWBplmF4Uo = OutputType.BatteryLightY;
			}
		}
		MakeOutput(new OutputCode
		{
			OutputType = LWBplmF4Uo,
			IsEnabled = true
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void MakeOutput(OutputCode outputCode)
	{
		OutputCode[] outputCodes = new OutputCode[1] { outputCode };
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}
}
