using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class MockAGVParameter : IAGVParameter
{
	[CompilerGenerated]
	private DateTime Iavj0uqf2e;

	[CompilerGenerated]
	private double PtCjrQKPTr;

	[CompilerGenerated]
	private double l72joPcnXG;

	[CompilerGenerated]
	private bool zmtjDZSvYn;

	[CompilerGenerated]
	private bool yUbj4AbgeL;

	[CompilerGenerated]
	private double axOjhUV4YI;

	[CompilerGenerated]
	private double vvXjW4WRZU;

	[CompilerGenerated]
	private double VThjYVFKsl;

	[CompilerGenerated]
	private double T5ZjgK16wA;

	[CompilerGenerated]
	private double Hsfjfo4gNr;

	[CompilerGenerated]
	private LaserState vWFjagqjEL;

	[CompilerGenerated]
	private LaserState BGdjpXtWx5;

	[CompilerGenerated]
	private LaserState Eo3jmH2yZe;

	[CompilerGenerated]
	private LaserState zyfjQnxIMo;

	[CompilerGenerated]
	private Posture ewmjGWYbKo;

	[CompilerGenerated]
	private Posture BcQjvCJERC;

	[CompilerGenerated]
	private bool? wafjMmTpMl;

	[CompilerGenerated]
	private bool PX0jsvKfRa;

	public DateTime Time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Iavj0uqf2e;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Iavj0uqf2e = iavj0uqf2e;
		}
	}

	public Posture Posture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.Posture;
		}
	}

	public Posture Odometer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.Odometer;
		}
	}

	public Posture ArmPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.ArmPosture;
		}
	}

	public double SteeringAngle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PtCjrQKPTr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PtCjrQKPTr = ptCjrQKPTr;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return l72joPcnXG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			l72joPcnXG = num;
		}
	}

	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!ArmButtom)
			{
				return Predefine.MoseQkpfFD().TopLength;
			}
			return Predefine.MoseQkpfFD().LSP3SeeDF();
		}
	}

	public bool ArmTop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zmtjDZSvYn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zmtjDZSvYn = flag;
		}
	}

	public bool ArmButtom
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yUbj4AbgeL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yUbj4AbgeL = flag;
		}
	}

	public double LiftX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return axOjhUV4YI;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			axOjhUV4YI = num;
		}
	}

	public double LiftY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vvXjW4WRZU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vvXjW4WRZU = num;
		}
	}

	public double LiftHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VThjYVFKsl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VThjYVFKsl = vThjYVFKsl;
		}
	}

	public double LiftC
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return T5ZjgK16wA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			T5ZjgK16wA = t5ZjgK16wA;
		}
	}

	public double LiftP
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Hsfjfo4gNr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Hsfjfo4gNr = hsfjfo4gNr;
		}
	}

	public Posture PalletPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ewmjGWYbKo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ewmjGWYbKo = posture;
		}
	}

	public bool? CarryGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wafjMmTpMl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wafjMmTpMl = flag;
		}
	}

	public bool TouchGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PX0jsvKfRa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PX0jsvKfRa = pX0jsvKfRa;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockAGVParameter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double vl7jt6bSQK()
	{
		return double.NaN;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public LaserState u1sjBixyg5()
	{
		return vWFjagqjEL;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void XNujwRGPAE(LaserState P_0)
	{
		vWFjagqjEL = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public LaserState CcOj3Y5Yjn()
	{
		return BGdjpXtWx5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void ghUjO9HNQk(LaserState P_0)
	{
		BGdjpXtWx5 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public LaserState KiDjqTf8QP()
	{
		return Eo3jmH2yZe;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void UkrjlEbbM1(LaserState P_0)
	{
		Eo3jmH2yZe = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public LaserState b55jJHAEl5()
	{
		return zyfjQnxIMo;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void wFHj2Ub5Jp(LaserState P_0)
	{
		zyfjQnxIMo = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Posture Qvcj9ASbFZ()
	{
		return BcQjvCJERC;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void oGvjXmCOOR(Posture P_0)
	{
		BcQjvCJERC = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UpdateCarryGoods(bool P_0)
	{
		CarryGoods = P_0;
	}
}
