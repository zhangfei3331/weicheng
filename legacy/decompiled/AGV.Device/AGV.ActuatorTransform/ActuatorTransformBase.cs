using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using vtkmKOytRNBvqhRD8P;

namespace AGV.ActuatorTransform;

public abstract class ActuatorTransformBase : IActuatorTransform
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public OutputCode outputCode;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass0_0()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CCanTransform_003Eb__0(OutputType item)
		{
			return item == outputCode.OutputType;
		}
	}

	protected internal abstract IEnumerable<OutputType> OutputTypes { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CanTransform(OutputCode outputCode)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals3.outputCode = outputCode;
		if (OutputTypes.Any([MethodImpl(MethodImplOptions.NoInlining)] (OutputType item) =>
		{
			return item == CS_0024_003C_003E8__locals3.outputCode.OutputType;
		}))
		{
			return CanTransformCore(CS_0024_003C_003E8__locals3.outputCode);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal virtual bool CanTransformCore(OutputCode outputCode)
	{
		return true;
	}

	public abstract IEnumerable<OutputCode> Transform(OutputCode outputCode);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Refresh()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ActuatorTransformBase()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
