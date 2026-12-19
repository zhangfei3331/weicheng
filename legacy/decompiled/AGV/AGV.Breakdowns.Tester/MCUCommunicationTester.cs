using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Actuator;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Breakdowns.Tester;

public class MCUCommunicationTester : BreakdownTester
{
	private DataIndexReturn sygvUaySJY;

	private AGV.Actuator.DataIndex I9ivAHURdf;

	[CompilerGenerated]
	private int tSAv8ipKjw;

	[CompilerGenerated]
	private int pqoviSutv7;

	[CompilerGenerated]
	private int KvXvtYLm6A;

	[CompilerGenerated]
	private int abvvNoBHB8;

	private int eAkvRuy9y2;

	private int WgsvevG0WO;

	private int Nd4vbOAqMk;

	[XmlAttribute]
	public int Threshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tSAv8ipKjw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tSAv8ipKjw = value;
		}
	}

	[XmlAttribute]
	public int StopCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pqoviSutv7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			pqoviSutv7 = value;
		}
	}

	[XmlAttribute]
	public int SkipCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KvXvtYLm6A;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KvXvtYLm6A = value;
		}
	}

	[XmlAttribute]
	public int HoldingWarningCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return abvvNoBHB8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			abvvNoBHB8 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MCUCommunicationTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		sygvUaySJY = AGV.Sensor.SencerManager.Manager.Devices.OfType<DataIndexReturn>().FirstOrDefault();
		I9ivAHURdf = AGV.Actuator.ActuatorManager.Manager.Devices.OfType<AGV.Actuator.DataIndex>().FirstOrDefault();
		Threshold = 10;
		StopCount = 50;
		SkipCount = 50;
		HoldingWarningCount = 100;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (sygvUaySJY == null || I9ivAHURdf == null)
		{
			eAkvRuy9y2 = 0;
			return null;
		}
		if (WgsvevG0WO < SkipCount)
		{
			WgsvevG0WO++;
			eAkvRuy9y2 = 0;
			return null;
		}
		int value = I9ivAHURdf.Index - sygvUaySJY.Value;
		if (Math.Abs(value) > Threshold)
		{
			eAkvRuy9y2++;
			ILog logger = LogManager.GetLogger("AGV");
			if (logger.IsDebugEnabled)
			{
				logger.Debug("Diff:" + value + " Count:" + eAkvRuy9y2);
			}
			if (eAkvRuy9y2 >= StopCount)
			{
				eAkvRuy9y2 = StopCount;
				Nd4vbOAqMk = HoldingWarningCount;
			}
		}
		else
		{
			eAkvRuy9y2 = 0;
		}
		if (Nd4vbOAqMk > 0)
		{
			Nd4vbOAqMk--;
			List<OutputCode> list = new List<OutputCode>();
			list.Insert(0, new OutputCode
			{
				OutputType = OutputType.TorqueOffGPIO,
				IsEnabled = true
			});
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
			return new Breakdown(36700164, Emergency.Alarm);
		}
		if (eAkvRuy9y2 > 0)
		{
			return new Breakdown(35652108, Emergency.Warning);
		}
		return null;
	}
}
