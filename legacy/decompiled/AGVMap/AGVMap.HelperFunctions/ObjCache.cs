using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using HelixToolkit.Wpf.SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

public class ObjCache
{
	public static readonly string FolderName;

	private static readonly ConcurrentDictionary<string, Element3DCollection> cCcHI7tZmF;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Element3DCollection GetObjByName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		return cCcHI7tZmF.GetOrAdd(name, O85HqF3NHH);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Element3DCollection O85HqF3NHH(string P_0)
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FolderName, P_0);
		List<Object3D> list = new ObjReader().Read(path);
		Element3DCollection element3DCollection = new Element3DCollection();
		foreach (Object3D item2 in list)
		{
			MeshGeometryModel3D item = new MeshGeometryModel3D
			{
				Geometry = item2.Geometry,
				Material = item2.Material
			};
			element3DCollection.Add(item);
		}
		return element3DCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ObjCache()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ObjCache()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		FolderName = "Image";
		cCcHI7tZmF = new ConcurrentDictionary<string, Element3DCollection>();
	}
}
