using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.Multilingual;
using AGV.PrepareStatusTransactor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class PrepareStatus : RunStatusBase
{
	private AGV.PrepareStatusTransactor.PrepareStatusTransactor SWCpRqKa0t;

	[CompilerGenerated]
	private bool rixpeK9RqY;

	public override string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (SWCpRqKa0t.Confirmed)
			{
				stringBuilder.AppendLine(MultilingualHelper.CreateInstance().GetLanguageValueByKey("设备正在初始化,如长时间无法初始化，请单击复位按钮"));
			}
			else
			{
				stringBuilder.AppendLine(MultilingualHelper.CreateInstance().GetLanguageValueByKey("请单击初始化按钮"));
			}
			stringBuilder.AppendLine(SWCpRqKa0t.Information);
			stringBuilder.Append(base.Information);
			return stringBuilder.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PrepareStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Prepare);
		SWCpRqKa0t = AGV.PrepareStatusTransactor.PrepareStatusTransactor.Create(AGV.Actuator.ActuatorManager.Manager.BoardName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> vaDp8AW6AP()
	{
		return SWCpRqKa0t.GetSpecificOutputCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (RunStatusCenter.Center.Halt)
		{
			return new HaltStatus();
		}
		if (SWCpRqKa0t.Initialize())
		{
			return new StandByStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		if (base.Switch.Stop || base.Switch.LowLayerStop || BreakdownManager.LalQzPqFBI().RTJGilorjP().Count() > 0)
		{
			RunStatusBase.LightControl.ResetBreakdown();
		}
		RunStatusBase.LightControl.StandBy();
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool wuLpi1PC5n()
	{
		return rixpeK9RqY;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void OEMpt6k7j1(bool P_0)
	{
		rixpeK9RqY = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Confirm()
	{
		SWCpRqKa0t.Confirm();
	}
}
