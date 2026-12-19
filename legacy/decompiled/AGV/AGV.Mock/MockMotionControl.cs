using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Actuator;
using AGV.Paths;
using AGV.RunStatus;
using FqjEL4trGdXtWx5Wo3H;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using zy72Pct6nXGrmtZSvYn;

namespace AGV.Mock;

internal class MockMotionControl : WK16wAt0psfo4gNrXWF
{
	[CompilerGenerated]
	private EventHandler zSPwcn0tIk;

	[CompilerGenerated]
	private bool LB0wKV4jpg;

	[CompilerGenerated]
	private double heowVCmnhV;

	[CompilerGenerated]
	private double YGEwStbsgu;

	[CompilerGenerated]
	private Path gaxwF4YEYO;

	[CompilerGenerated]
	private Path jA0wniisVS;

	[CompilerGenerated]
	private Path ePXw7d5aEv;

	[CompilerGenerated]
	private bool nJZwZAnQvH;

	[CompilerGenerated]
	private bool Df8wdkgnDb;

	[CompilerGenerated]
	private bbpavutXqf2eCtCQKPT fVhwIfo7cp;

	[CompilerGenerated]
	private ForkChannel cMwwzaF6Si;

	[CompilerGenerated]
	private double lG3yTWSESJ;

	[CompilerGenerated]
	private double wedyUJnAA8;

	[CompilerGenerated]
	private bool hdUyAovEuf;

	private bool PATy8LeMkT;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gaxwF4YEYO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gaxwF4YEYO = path;
		}
	}

	public Path CtrlPath
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jA0wniisVS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jA0wniisVS = path;
		}
	}

	public double MaxLiftVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wedyUJnAA8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wedyUJnAA8 = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void lQmwE1rpis(EventHandler P_0)
	{
		EventHandler eventHandler = zSPwcn0tIk;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref zSPwcn0tIk, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void DdcwC5hk1x(EventHandler P_0)
	{
		EventHandler eventHandler = zSPwcn0tIk;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref zSPwcn0tIk, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool AFEwO0dQYh()
	{
		return LB0wKV4jpg;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void h6IwkQanG9(bool P_0)
	{
		LB0wKV4jpg = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double aTDwlapHfY()
	{
		return heowVCmnhV;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void Mipw5WHhKE(double P_0)
	{
		heowVCmnhV = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double uAZw2TpMgC()
	{
		return YGEwStbsgu;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void M0xwPrGYVk(double P_0)
	{
		YGEwStbsgu = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Path hHZVQvR3oCy()
	{
		return ePXw7d5aEv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void Ye0wLorUNj(Path P_0)
	{
		ePXw7d5aEv = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool R44wx9rUw8()
	{
		return nJZwZAnQvH;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void JWhw0xXMfD(bool P_0)
	{
		nJZwZAnQvH = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool ArCwoNfAbb()
	{
		return Df8wdkgnDb;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void mgAwDhQT2X(bool P_0)
	{
		Df8wdkgnDb = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bbpavutXqf2eCtCQKPT hxbwhbXqZw()
	{
		return fVhwIfo7cp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void K9TwWRp30N(bbpavutXqf2eCtCQKPT P_0)
	{
		fVhwIfo7cp = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public ForkChannel GLXwgRSw82()
	{
		return cMwwzaF6Si;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void RauwfY0WeC(ForkChannel P_0)
	{
		cMwwzaF6Si = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double hbJwp8mLK8()
	{
		return lG3yTWSESJ;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void xRCwmZvB0V(double P_0)
	{
		lG3yTWSESJ = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool IKOwMAw8Il()
	{
		return hdUyAovEuf;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void I8DwsfDcdP(bool P_0)
	{
		hdUyAovEuf = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double PZXVQrqcJZT()
	{
		return aTDwlapHfY();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> NnxVQ3f0xS1(RunStatusType P_0, IAGVParameter P_1, double P_2)
	{
		M0xwPrGYVk(P_2);
		if (zSPwcn0tIk != null)
		{
			zSPwcn0tIk(this, EventArgs.Empty);
		}
		return Enumerable.Empty<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool kpdVQO8OJnc(Path P_0, bool P_1, bool P_2, oODdJQAmG2np1Pp7FaA P_3 = oODdJQAmG2np1Pp7FaA.None, double P_4 = 0.0, double P_5 = 0.0)
	{
		JWhw0xXMfD(_0020: true);
		Path = P_0;
		h6IwkQanG9(_0020: false);
		if (P_0 == null)
		{
			Mipw5WHhKE(100000.0);
		}
		else
		{
			Mipw5WHhKE(P_0.Length);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GqDVQcf2wfg()
	{
		return PATy8LeMkT;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void XuTVQiHktyq(Path P_0, Path P_1, bool P_2)
	{
		CtrlPath = P_0;
		Ye0wLorUNj(P_1);
		PATy8LeMkT = P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool KFBVQYww5A2()
	{
		return ArCwoNfAbb();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool dE4VQkGFY7K()
	{
		return AFEwO0dQYh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UrqVQDCM6p1(bbpavutXqf2eCtCQKPT P_0)
	{
		mgAwDhQT2X(_0020: false);
		I8DwsfDcdP(_0020: true);
		K9TwWRp30N(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UrqVQDCM6p1(ForkChannel P_0, double P_1, double P_2, bool P_3)
	{
		mgAwDhQT2X(_0020: false);
		I8DwsfDcdP(_0020: true);
		RauwfY0WeC(P_0);
		MaxLiftVelocity = P_2;
		xRCwmZvB0V(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockMotionControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
