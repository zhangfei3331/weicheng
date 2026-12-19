using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Q3mq8YKQpIp3u0fq7F;

namespace AUWgHDWZvfKCbPDWdB;

internal class J1Lmn660WAadQ3lwrd
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module M3uL8MFpG;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void BkWYdnssxIflR(int typemdt)
	{
		Type type = M3uL8MFpG.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)M3uL8MFpG.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public J1Lmn660WAadQ3lwrd()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static J1Lmn660WAadQ3lwrd()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		M3uL8MFpG = typeof(J1Lmn660WAadQ3lwrd).Assembly.ManifestModule;
	}
}
