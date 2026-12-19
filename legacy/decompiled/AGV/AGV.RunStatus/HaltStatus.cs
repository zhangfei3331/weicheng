using System;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Multilingual;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class HaltStatus : RunStatusBase
{
	private int iXaakdbqhn;

	public override string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(MultilingualHelper.CreateInstance().GetLanguageValueByKey("正在关机!"));
			return stringBuilder.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HaltStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Halt);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		RunStatusBase.LightControl.Halt();
		MakeOutput(new OutputCode
		{
			OutputType = OutputType.PlaySound,
			Value = 0.0
		});
		if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.05)
		{
			if (iXaakdbqhn++ > 50)
			{
				return true;
			}
		}
		else
		{
			iXaakdbqhn = 0;
		}
		return false;
	}
}
