using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace hXqZwGN99TRp30NfQln;

internal class chQT2XNPfd8VtMFrbxb
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module z7a1orLyLp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void e0LES133blNZI(int typemdt)
	{
		Type type = z7a1orLyLp.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)z7a1orLyLp.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public chQT2XNPfd8VtMFrbxb()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static chQT2XNPfd8VtMFrbxb()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		z7a1orLyLp = typeof(chQT2XNPfd8VtMFrbxb).Assembly.ManifestModule;
	}
}
