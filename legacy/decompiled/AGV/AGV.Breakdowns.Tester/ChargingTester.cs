using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Breakdowns.Tester;

public class ChargingTester : SwitchTesterBase
{
	[CompilerGenerated]
	private int JX1Gm3xYCw;

	private IBatteryManager J5mGQbPIV4;

	private DateTime lJ4GGqry6Y;

	private bool VpwGvSEE9K;

	private double swOGMgPlgC;

	private ILog cZFGs9r6dG;

	[XmlAttribute]
	public int Seconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JX1Gm3xYCw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JX1Gm3xYCw = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ChargingTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		cZFGs9r6dG = LogManager.GetLogger("AGV");
		base._002Ector();
		J5mGQbPIV4 = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		IBreakdown result = null;
		if (J5mGQbPIV4.Charging && !VpwGvSEE9K)
		{
			lJ4GGqry6Y = DateTime.Now;
			swOGMgPlgC = J5mGQbPIV4.BatteryPercentage;
			cZFGs9r6dG.Debug($"start charging:{J5mGQbPIV4.BatteryPercentage}");
		}
		if (J5mGQbPIV4.Charging)
		{
			if (base.Switch.ChargingSlow)
			{
				result = ErrorCodeDictionary.Dictionary.LookUp(35651645);
				cZFGs9r6dG.Debug($"charing error:{J5mGQbPIV4.BatteryPercentage}");
				VpwGvSEE9K = J5mGQbPIV4.Charging;
				return result;
			}
			if ((DateTime.Now - lJ4GGqry6Y).TotalSeconds > (double)Seconds)
			{
				if ((double)J5mGQbPIV4.BatteryPercentage <= swOGMgPlgC && !J5mGQbPIV4.IsAlmostFull)
				{
					result = ErrorCodeDictionary.Dictionary.LookUp(35651629);
					ChargingManager.Manger.tryForceStop();
					cZFGs9r6dG.Debug($"charing error:{J5mGQbPIV4.BatteryPercentage}");
				}
				lJ4GGqry6Y = DateTime.Now;
				swOGMgPlgC = J5mGQbPIV4.BatteryPercentage;
			}
		}
		VpwGvSEE9K = J5mGQbPIV4.Charging;
		return result;
	}
}
