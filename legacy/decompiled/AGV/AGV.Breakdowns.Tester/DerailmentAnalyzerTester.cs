using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Geometry;
using AGV.Paths;
using AGV.Task;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.Breakdowns.Tester;

public class DerailmentAnalyzerTester : BreakdownTester
{
	private IList<Path> N7Mv5WTKRA;

	private PathFinder JehvJJpJet;

	[CompilerGenerated]
	private double UCPv2eOnpF;

	[CompilerGenerated]
	private double mCgvPCJ9Tm;

	[XmlAttribute]
	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UCPv2eOnpF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UCPv2eOnpF = value;
		}
	}

	[XmlAttribute]
	public double Radian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mCgvPCJ9Tm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mCgvPCJ9Tm = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DerailmentAnalyzerTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Distance = 0.3;
		Radian = 0.4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		JehvJJpJet = new PathFinder(Distance, (Radian)Radian);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx();
		if (z3BhX8A7cWWMh32cd5Y == null || (z3BhX8A7cWWMh32cd5Y as TaskBase).adU2GG0Fps())
		{
			return null;
		}
		if (z3BhX8A7cWWMh32cd5Y is OJ7UTQAdFESyZ2y2uSi { Path: not null } oJ7UTQAdFESyZ2y2uSi)
		{
			N7Mv5WTKRA = oJ7UTQAdFESyZ2y2uSi.XNPVQTDWy54;
			if (!iSkvqcAJgC())
			{
				return new Breakdown(36700187, Emergency.Alarm);
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool iSkvqcAJgC()
	{
		Posture armPosture = App.AGV.kpDb49tlZJ().ArmPosture;
		foreach (Path item in N7Mv5WTKRA)
		{
			if (Rrmvla7Jp0(item, armPosture))
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Rrmvla7Jp0(Path P_0, Posture P_1)
	{
		if (!P_0.Forward)
		{
			P_1 = new Posture(P_1.X, P_1.Y, P_1.Theata + Math.PI);
		}
		if (!JehvJJpJet.FindPosition(P_1, 0.0, P_0).Any())
		{
			return JehvJJpJet.CloseEnd(P_1, 0.0, P_0);
		}
		return true;
	}
}
