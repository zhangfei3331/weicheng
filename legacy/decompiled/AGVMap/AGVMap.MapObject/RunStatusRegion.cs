using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.RunStatus;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public abstract class RunStatusRegion : SpecialRegion
{
	[CompilerGenerated]
	private List<RunStatusType> GcZmAut9Fm;

	[CompilerGenerated]
	private BooleanState w9fmYvctc1;

	[CompilerGenerated]
	private BooleanState XS4mrFUE8D;

	[CompilerGenerated]
	private double Tn5mvZKtGH;

	[CompilerGenerated]
	private double RrbmcVnYIR;

	[XmlElement("RunStatusType")]
	public List<RunStatusType> RunStatusTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GcZmAut9Fm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GcZmAut9Fm = value;
		}
	}

	[XmlAttribute]
	public BooleanState Forward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return w9fmYvctc1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			w9fmYvctc1 = value;
		}
	}

	[XmlAttribute]
	public BooleanState Top
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XS4mrFUE8D;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XS4mrFUE8D = value;
		}
	}

	[XmlAttribute]
	public double StartRadian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Tn5mvZKtGH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Tn5mvZKtGH = value;
		}
	}

	[XmlAttribute]
	public double EndRadian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RrbmcVnYIR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RrbmcVnYIR = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RunStatusRegion(SpecialRegionType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(type);
	}
}
