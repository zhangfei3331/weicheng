using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using ExdH0YjEWlhtWMuY6m;

namespace ljmUXlAPAE5k3wKPqe;

internal class JQG4NnTD8bkLrErPkE
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module BCqtXKYNSl;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void N0hF2400mmunC(int typemdt)
	{
		Type type = BCqtXKYNSl.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)BCqtXKYNSl.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public JQG4NnTD8bkLrErPkE()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static JQG4NnTD8bkLrErPkE()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		BCqtXKYNSl = typeof(JQG4NnTD8bkLrErPkE).Assembly.ManifestModule;
	}
}
