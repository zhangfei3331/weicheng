using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using z1FV94rNLjZkpCYuYk6;

namespace KM2mVGWsJt9TqP58Jl;

internal class WRckX4aV71gqXItsAE
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module hvWmOZq7Dv;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void rW7KkoYYtJ1mj(int typemdt)
	{
		Type type = hvWmOZq7Dv.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)hvWmOZq7Dv.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WRckX4aV71gqXItsAE()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static WRckX4aV71gqXItsAE()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		hvWmOZq7Dv = typeof(WRckX4aV71gqXItsAE).Assembly.ManifestModule;
	}
}
