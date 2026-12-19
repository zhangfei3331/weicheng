using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace W08bI2iQLEa6at2X4b;

internal class DTgnsXO0MIUPIr5u40
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module zmj0LmQ6D;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void wIHQP7ppP0bsB(int typemdt)
	{
		Type type = zmj0LmQ6D.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)zmj0LmQ6D.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DTgnsXO0MIUPIr5u40()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DTgnsXO0MIUPIr5u40()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		zmj0LmQ6D = typeof(DTgnsXO0MIUPIr5u40).Assembly.ManifestModule;
	}
}
