using System.Runtime.CompilerServices;
using System.Xml;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Settings;

internal class SafetyLaserSetting : RunStatusCondition
{
	[CompilerGenerated]
	private bool Ij5aOxbXB7;

	public bool MuteLaser
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ij5aOxbXB7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ij5aOxbXB7 = ij5aOxbXB;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void LoadSpecial(XmlElement P_0)
	{
		MuteLaser = this.GetBooleanFromSubElements(P_0, "MuteLaser");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SafetyLaserSetting()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
