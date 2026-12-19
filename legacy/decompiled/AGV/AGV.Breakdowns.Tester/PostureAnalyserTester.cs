using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.PostureAnalyser;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class PostureAnalyserTester : BreakdownTester
{
	[CompilerGenerated]
	private double tfavLh1IFa;

	[CompilerGenerated]
	private double UmQvxXdH69;

	[XmlAttribute]
	public double Reliability
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tfavLh1IFa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tfavLh1IFa = value;
		}
	}

	[XmlAttribute]
	public double UninitializedReliability
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UmQvxXdH69;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UmQvxXdH69 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private PostureAnalyserTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		UninitializedReliability = 5000.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (App.AGV.PostureAnalyser is PostureAnalyserBase { Initialized: false } postureAnalyserBase && postureAnalyserBase.Reliability > UninitializedReliability)
		{
			return new Breakdown(87032322, Emergency.Alarm);
		}
		if (App.AGV.PostureAnalyser.Reliability > Reliability)
		{
			return new Breakdown(36700180, Emergency.Alarm);
		}
		return null;
	}
}
