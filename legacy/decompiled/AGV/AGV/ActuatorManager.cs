using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

internal class ActuatorManager : AGV.Actuator.ActuatorManager
{
	[CompilerGenerated]
	private static AGV.Actuator.ActuatorManager vt1egBy0R;

	[CompilerGenerated]
	private static AGV.Actuator.ActuatorManager CkBbxOVKd;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void POJUyRy5m()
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
	public static AGV.Actuator.ActuatorManager i68AhLs2y()
	{
		return vt1egBy0R;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void c538ei9vi(AGV.Actuator.ActuatorManager P_0)
	{
		vt1egBy0R = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static AGV.Actuator.ActuatorManager yD5trLgmM()
	{
		return CkBbxOVKd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void QUONApfJR(AGV.Actuator.ActuatorManager P_0)
	{
		CkBbxOVKd = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		List<IActuator> list = new List<IActuator>();
		c538ei9vi(new ActuatorManagerFromXml
		{
			ConfigFile = AGV.Actuator.ActuatorManager.MainConfigFile
		});
		i68AhLs2y().Initialize();
		list.AddRange(i68AhLs2y().Devices);
		if (File.Exists(AGV.Actuator.ActuatorManager.AidConfigFile))
		{
			QUONApfJR(new ActuatorManagerFromXml
			{
				ConfigFile = AGV.Actuator.ActuatorManager.AidConfigFile
			});
			yD5trLgmM().Initialize();
			list.AddRange(yD5trLgmM().Devices);
		}
		base.Devices = list.AsReadOnly();
		base.BoardName = i68AhLs2y().BoardName;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void MakeOutput(IEnumerable<OutputCode> P_0)
	{
		i68AhLs2y().MakeOutput(P_0);
		if (yD5trLgmM() != null)
		{
			yD5trLgmM().MakeOutput(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		i68AhLs2y().Action();
		if (yD5trLgmM() != null)
		{
			yD5trLgmM().Action();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ActuatorManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
