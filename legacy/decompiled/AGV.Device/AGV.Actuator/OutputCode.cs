using System.Diagnostics;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

[DebuggerDisplay("{OutputType}({Value})")]
public class OutputCode
{
	[CompilerGenerated]
	private OutputType WpamUlXrSV;

	[CompilerGenerated]
	private double ABmmcjE2OO;

	public OutputType OutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WpamUlXrSV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			WpamUlXrSV = value;
		}
	}

	public double Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ABmmcjE2OO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ABmmcjE2OO = value;
		}
	}

	public bool IsEnabled
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value != 0.0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			Value = (value ? 1 : 0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Enable()
	{
		Value = 1.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Disable()
	{
		Value = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OutputCode()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
