using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.RunStatus;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Breakdowns.Tester;

public class HeightCheckBreakdown : BreakdownTester
{
	[CompilerGenerated]
	private double GrFv00FjvY;

	[CompilerGenerated]
	private int G0wvrg1qLg;

	private IDistanceSensor AVevowVGDQ;

	private IDistanceSensor nwovDposQr;

	private int aO2v4VceQn;

	[XmlAttribute]
	public double Allowance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GrFv00FjvY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GrFv00FjvY = value;
		}
	}

	[XmlAttribute]
	public int BreakdownThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return G0wvrg1qLg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			G0wvrg1qLg = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HeightCheckBreakdown()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Allowance = 0.06;
		BreakdownThreshold = 10;
		nwovDposQr = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return (item.Function == "Z" || item.Function == "LH" || item.Function == "RH") && item.Priority == Priority.Secondary;
		});
		AVevowVGDQ = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return (item.Function == "Z" || item.Function == "LH" || item.Function == "RH") && item.Priority == Priority.Primary;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto && nwovDposQr != null && AVevowVGDQ != null)
		{
			if (Math.Abs(nwovDposQr.Distance - AVevowVGDQ.Distance) > Allowance)
			{
				ILog logger = LogManager.GetLogger("AGV");
				if (logger.IsDebugEnabled)
				{
					logger.Debug("高度校验失败，激光高度为：" + nwovDposQr.Distance + " 高度编码器高度为：" + AVevowVGDQ.Distance);
				}
				if (aO2v4VceQn > BreakdownThreshold)
				{
					aO2v4VceQn = 0;
					return new Breakdown(37748753, Emergency.Unrecoverable);
				}
				aO2v4VceQn++;
				return null;
			}
			aO2v4VceQn = 0;
		}
		return null;
	}
}
