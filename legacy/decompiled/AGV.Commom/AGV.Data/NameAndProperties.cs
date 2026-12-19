using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class NameAndProperties
{
	private static Regex n4KeEKtCGJ;

	private Dictionary<string, string> kqieSaJvDD;

	[CompilerGenerated]
	private string vZTeJaAhh7;

	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vZTeJaAhh7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			vZTeJaAhh7 = value;
		}
	}

	public string this[string propertyName]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return kqieSaJvDD[propertyName];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NameAndProperties(string value)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		kqieSaJvDD = new Dictionary<string, string>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ContainsProperty(string propertyName)
	{
		return kqieSaJvDD.ContainsKey(propertyName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static NameAndProperties()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		n4KeEKtCGJ = new Regex("([^@=;,]*)@(?:([^,;=]+=[^,;=]+)[;,])*([^,;=]+=[^,;=]+)?", RegexOptions.Compiled);
	}
}
