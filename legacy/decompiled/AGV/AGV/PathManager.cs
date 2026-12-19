using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Data;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

internal class PathManager : AGV.Paths.PathManager
{
	private static readonly Lazy<PathManager> iKieabMMyN;

	private List<FileChangeWatch> JYQepdnQ0g;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static PathManager afDegGdtNy()
	{
		return iKieabMMyN.Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private PathManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		JYQepdnQ0g = new List<FileChangeWatch>();
		string[] array = Predefine.MoseQkpfFD().Paths;
		for (int i = 0; i < array.Length; i++)
		{
			FileChangeWatch item = new FileChangeWatch(array[i], [MethodImpl(MethodImplOptions.NoInlining)] () =>
			{
				FYZeWs8isZ();
			});
			JYQepdnQ0g.Add(item);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool FYZeWs8isZ()
	{
		try
		{
			Load(Predefine.MoseQkpfFD().Paths);
			return true;
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PathManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		iKieabMMyN = new Lazy<PathManager>([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			return new PathManager();
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void NLXeY3EwrI()
	{
		FYZeWs8isZ();
	}
}
