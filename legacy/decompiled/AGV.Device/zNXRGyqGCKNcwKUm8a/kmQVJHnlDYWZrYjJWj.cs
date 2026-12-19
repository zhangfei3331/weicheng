using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace zNXRGyqGCKNcwKUm8a;

internal class kmQVJHnlDYWZrYjJWj
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module Guk4gew6xy;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void jooPTVCCrAsU8(int typemdt)
	{
		Type type = Guk4gew6xy.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)Guk4gew6xy.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public kmQVJHnlDYWZrYjJWj()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static kmQVJHnlDYWZrYjJWj()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		Guk4gew6xy = typeof(kmQVJHnlDYWZrYjJWj).Assembly.ManifestModule;
	}
}
