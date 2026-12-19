using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using System.Xml.Serialization;
using AGV.Actuator;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class WatchDogTester : BreakdownTester
{
	private GPIOSwitchActuator pkPGohJtnu;

	private DispatcherTimer lIQGDLhKQt;

	private int Bx7G4gJDiR;

	[CompilerGenerated]
	private int ld6GhXaDcE;

	[CompilerGenerated]
	private int DUVGW9n5iN;

	[CompilerGenerated]
	private int n4bGY9mROf;

	private AGV.Sensor.DataIndex xJAGgIYbqN;

	private int CAsGftZx68;

	private int V08Gah640U;

	[XmlAttribute]
	public int Interval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ld6GhXaDcE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ld6GhXaDcE = value;
		}
	}

	[XmlAttribute]
	public int CountThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DUVGW9n5iN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DUVGW9n5iN = value;
		}
	}

	[XmlAttribute]
	public int HoldingWarningCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return n4bGY9mROf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			n4bGY9mROf = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WatchDogTester()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		pkPGohJtnu = AGV.Actuator.ActuatorManager.Manager.Devices.OfType<GPIOSwitchActuator>().FirstOrDefault();
		lIQGDLhKQt = new DispatcherTimer();
		base._002Ector();
		Interval = 100;
		CountThreshold = 5;
		HoldingWarningCount = 100;
		xJAGgIYbqN = AGV.Sensor.SencerManager.Manager.Devices.OfType<AGV.Sensor.DataIndex>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	~WatchDogTester()
	{
		try
		{
			lIQGDLhKQt.Stop();
		}
		finally
		{
			base.Finalize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		lIQGDLhKQt.Stop();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		lIQGDLhKQt.Interval = TimeSpan.FromMilliseconds(Interval);
		lIQGDLhKQt.Tick += FekGrBMLVn;
		lIQGDLhKQt.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void FekGrBMLVn(object P_0, EventArgs P_1)
	{
		if (Bx7G4gJDiR > CountThreshold)
		{
			if (pkPGohJtnu != null)
			{
				pkPGohJtnu.TorqueOff(enable: true);
				pkPGohJtnu.Action();
			}
		}
		else
		{
			Interlocked.Add(ref Bx7G4gJDiR, 1);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		int num = ((xJAGgIYbqN == null || V08Gah640U != xJAGgIYbqN.Value) ? Interlocked.Exchange(ref Bx7G4gJDiR, 0) : Bx7G4gJDiR);
		V08Gah640U = xJAGgIYbqN.Value;
		if (num > CountThreshold)
		{
			CAsGftZx68 = HoldingWarningCount;
		}
		if (CAsGftZx68 > 0)
		{
			CAsGftZx68--;
			List<OutputCode> list = new List<OutputCode>();
			list.Insert(0, new OutputCode
			{
				OutputType = OutputType.TorqueOffGPIO,
				IsEnabled = true
			});
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
			return new Breakdown(36700186, Emergency.Warning);
		}
		return null;
	}
}
