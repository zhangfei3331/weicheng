using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using dtCjvoCGUMc5cFjWcM;

namespace JKdtVtpN2TWeGOKlWt;

internal class Gj7LFaq4h4D5Ftob8o
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module ctuJ2Udha;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void kamy7xqq0h7Na(int typemdt)
	{
		Type type = ctuJ2Udha.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)ctuJ2Udha.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Gj7LFaq4h4D5Ftob8o()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Gj7LFaq4h4D5Ftob8o()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		ctuJ2Udha = typeof(Gj7LFaq4h4D5Ftob8o).Assembly.ManifestModule;
	}
}
