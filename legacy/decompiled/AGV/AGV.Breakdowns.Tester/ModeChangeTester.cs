using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Breakdowns.Tester;

public class ModeChangeTester : SwitchTesterBase
{
	private ILog Xj1GxY7lVQ;

	private int oiKG0DAcW0;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (oiKG0DAcW0 == -1)
		{
			oiKG0DAcW0 = O59GLdFgf4();
		}
		int num = O59GLdFgf4();
		if (num != oiKG0DAcW0)
		{
			if (base.Switch.MaintenanceMode)
			{
				Xj1GxY7lVQ.Debug("change to MaintenanceMode");
			}
			else if (base.Switch.AutoMode)
			{
				Xj1GxY7lVQ.Debug("change to AutoMode");
			}
			else if (base.Switch.ManualMode)
			{
				Xj1GxY7lVQ.Debug("change to ManualMode");
			}
			oiKG0DAcW0 = num;
			return new Breakdown(37748784, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int O59GLdFgf4()
	{
		int num = 0;
		if (base.Switch.MaintenanceMode)
		{
			num++;
		}
		if (base.Switch.AutoMode)
		{
			num += 2;
		}
		if (base.Switch.ManualMode)
		{
			num += 4;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ModeChangeTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Xj1GxY7lVQ = LogManager.GetLogger("AGV");
		oiKG0DAcW0 = -1;
		base._002Ector();
	}
}
