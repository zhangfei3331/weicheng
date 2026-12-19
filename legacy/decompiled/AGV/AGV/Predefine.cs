using System.Runtime.CompilerServices;
using AGV.Data;

namespace AGV;

internal static class Predefine
{
	public const double MaxVelocity = 2.5;

	[CompilerGenerated]
	private static BasicConfigurable c74eK8CYjO;

	[CompilerGenerated]
	private static LiftConfigurable hdveVxyTiI;

	[CompilerGenerated]
	private static PerceptionConfigurable OVBeS3hBYY;

	public static AGVType AGVType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MoseQkpfFD().AGVType;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static BasicConfigurable MoseQkpfFD()
	{
		return c74eK8CYjO;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void eveeGnWyqp(BasicConfigurable P_0)
	{
		c74eK8CYjO = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static LiftConfigurable NH9eMEIqNh()
	{
		return hdveVxyTiI;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void qQfes0q9Bk(LiftConfigurable P_0)
	{
		hdveVxyTiI = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static PerceptionConfigurable KxHeEslDxB()
	{
		return OVBeS3hBYY;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void oBeeCIEXQI(PerceptionConfigurable P_0)
	{
		OVBeS3hBYY = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void GqyemNZD0v()
	{
		string file = Configurable.SearchConfigFile("agv.config");
		eveeGnWyqp(new BasicConfigurable());
		MoseQkpfFD().LoadConfigFile(file);
		if (AGVType == AGVType.Storage || AGVType == AGVType.Reach || AGVType == AGVType.CounterBalanced || AGVType == AGVType.Clamped)
		{
			qQfes0q9Bk(new LiftConfigurable());
			NH9eMEIqNh().LoadConfigFile(file);
		}
		string file2 = Configurable.SearchConfigFile("Perception.config");
		oBeeCIEXQI(new PerceptionConfigurable());
		KxHeEslDxB().LoadConfigFile(file2);
	}
}
