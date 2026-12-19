using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace UjCxkCV8YfHmh9A9Rn;

internal class sHpke4O2VnurDBnGxl
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module AoCNgnkZyK;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void gpW7uTZZBobXL(int typemdt)
	{
		Type type = AoCNgnkZyK.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)AoCNgnkZyK.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public sHpke4O2VnurDBnGxl()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static sHpke4O2VnurDBnGxl()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		AoCNgnkZyK = typeof(sHpke4O2VnurDBnGxl).Assembly.ManifestModule;
	}
}
