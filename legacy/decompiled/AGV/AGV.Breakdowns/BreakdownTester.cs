using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns;

public abstract class BreakdownTester : IBreakdownTester
{
	[CompilerGenerated]
	private bool yxlQKj4Ypu;

	[XmlAttribute]
	public virtual bool Enable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yxlQKj4Ypu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yxlQKj4Ypu = value;
		}
	}

	public abstract IBreakdown Test();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected BreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
