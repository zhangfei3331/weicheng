using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using ExdH0YjEWlhtWMuY6m;

namespace agv_fx4._5.AGVTest;

internal class ActuatorManager : AGV.Actuator.ActuatorManager
{
	[CompilerGenerated]
	private static AGV.Actuator.ActuatorManager NYkrTR8qd;

	[CompilerGenerated]
	private static AGV.Actuator.ActuatorManager NugmFTigv;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CF4tJmMVh()
	{
		if (AGV.Actuator.ActuatorManager.Manager == null)
		{
			AGV.Actuator.ActuatorManager.Manager = new ActuatorManager();
			AGV.Actuator.ActuatorManager.Manager.Initialize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static AGV.Actuator.ActuatorManager DFM21tAlo()
	{
		return NYkrTR8qd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void FxT8R12eP(AGV.Actuator.ActuatorManager P_0)
	{
		NYkrTR8qd = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static AGV.Actuator.ActuatorManager EQnI7bBmP()
	{
		return NugmFTigv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void tJcvmHQ8r(AGV.Actuator.ActuatorManager P_0)
	{
		NugmFTigv = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		List<IActuator> list = new List<IActuator>();
		FxT8R12eP(new ActuatorManagerFromXml
		{
			ConfigFile = AGV.Actuator.ActuatorManager.MainConfigFile
		});
		DFM21tAlo().Initialize();
		list.AddRange(DFM21tAlo().Devices);
		if (File.Exists(AGV.Actuator.ActuatorManager.AidConfigFile))
		{
			tJcvmHQ8r(new ActuatorManagerFromXml
			{
				ConfigFile = AGV.Actuator.ActuatorManager.AidConfigFile
			});
			EQnI7bBmP().Initialize();
			list.AddRange(EQnI7bBmP().Devices);
		}
		base.Devices = list.AsReadOnly();
		base.BoardName = DFM21tAlo().BoardName;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void MakeOutput(IEnumerable<OutputCode> P_0)
	{
		DFM21tAlo().MakeOutput(P_0);
		if (EQnI7bBmP() != null)
		{
			EQnI7bBmP().MakeOutput(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		DFM21tAlo().Action();
		if (EQnI7bBmP() != null)
		{
			EQnI7bBmP().Action();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ActuatorManager()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
	}
}
