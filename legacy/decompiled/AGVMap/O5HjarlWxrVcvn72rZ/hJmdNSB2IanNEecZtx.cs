using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using g5L695wqDfUkqbXGhN;

namespace O5HjarlWxrVcvn72rZ;

internal class hJmdNSB2IanNEecZtx
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module NXESUmupit;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void OKS8PO22rG9rv(int typemdt)
	{
		Type type = NXESUmupit.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)NXESUmupit.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public hJmdNSB2IanNEecZtx()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static hJmdNSB2IanNEecZtx()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		NXESUmupit = typeof(hJmdNSB2IanNEecZtx).Assembly.ManifestModule;
	}
}
