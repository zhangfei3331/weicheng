using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AGV.Geometry;

namespace AGV.Paths;

public abstract class PathProvider : IPathProvider, ICloneable
{
	private PathFinder _finder;

	private ICollection<int> _forbidden = new int[0];

	public double DistanceAllowance { get; set; }

	public double RadianAllowance { get; set; }

	protected Dictionary<string, PathInfo> PathInfos { get; private set; }

	protected List<Relation> Relations { get; private set; }

	protected List<Port> Ports { get; private set; }

	public ICollection<int> Forbidden
	{
		get
		{
			return _forbidden;
		}
		set
		{
			if (value == null)
			{
				_forbidden = new int[0];
			}
			else
			{
				_forbidden = value;
			}
		}
	}

	protected PathProvider()
	{
		PathInfos = new Dictionary<string, PathInfo>();
		_finder = new PathFinder(0.2, (Radian)0.2);
		DistanceAllowance = 0.1;
		RadianAllowance = 0.1;
		Relations = new List<Relation>();
		Ports = new List<Port>();
	}

	protected PathProvider(PathProvider provider)
	{
		PathInfos = provider.PathInfos;
		_finder = provider._finder;
		DistanceAllowance = provider.DistanceAllowance;
		RadianAllowance = provider.RadianAllowance;
		Relations = provider.Relations;
		Ports = provider.Ports;
	}

	protected void LoadPaths(string district, string file)
	{
		IEnumerable<PathInfo> enumerable = PathInfo.Load(district, file);
		foreach (PathInfo item in enumerable)
		{
			PathInfos.Add(item.No, item);
		}
	}

	protected void LoadRelations(string file)
	{
		IEnumerable<Relation> collection = Relation.FromXml(file);
		Relations.AddRange(collection);
	}

	protected void LoadPorts(string file)
	{
		foreach (Port item in Port.LoadPorts(file))
		{
			if (!Ports.Contains(item))
			{
				Ports.Add(item);
			}
		}
	}

	public abstract List<PathInfo> GetPaths(Posture source, bool? sourceForward, Posture target, bool? targetForward, string district);

	public IEnumerable<PathInfo> GetPathsBackToStorageBin(string parkId, string function)
	{
		IEnumerable<Relation> relations = Relations.Where((Relation relation) => relation.ParkId == parkId && (relation.Function == function || (string.IsNullOrWhiteSpace(relation.Function) && string.IsNullOrWhiteSpace(function))));
		foreach (Relation item in relations)
		{
			PathInfo path = GetPathInfo(item.PathNo);
			if (path != null && !path.Forword && !ContainsForbidden(path))
			{
				yield return path;
			}
		}
	}

	public abstract IEnumerable<List<PathInfo>> GetWaysBetweenDistrict(Posture sourcePosture, string sourceDistrict, string targetDistrict);

	public bool OnPath(Path path, string pathRegion, Posture armPosture, string district)
	{
		if (pathRegion == district)
		{
			if (path.Forward)
			{
				if (_finder.FindPosition(armPosture, 0.0, path).Any())
				{
					return true;
				}
			}
			else if (_finder.FindPosition(GetBackwardPosture(armPosture), 0.0, path).Any())
			{
				return true;
			}
			if (_finder.CloseEnd(armPosture, 0.0, path))
			{
				return DirectionClose(armPosture.Theata + (path.Forward ? 0.0 : Math.PI), path.Segments.Last().EndDirection.Value);
			}
		}
		return false;
	}

	private Posture GetBackwardPosture(Posture armPosture)
	{
		return new Posture(armPosture.X, armPosture.Y, armPosture.Theata + Math.PI);
	}

	private bool DirectionClose(double a, double b)
	{
		double num = Math.Abs(((Radian)(a - b)).Value);
		return num < RadianAllowance;
	}

	protected bool IsClose(Posture a, Posture b)
	{
		return Math.Abs(a.X - b.X) < DistanceAllowance && Math.Abs(a.Y - b.Y) < DistanceAllowance && DirectionClose(a.Theata, b.Theata);
	}

	[DebuggerStepThrough]
	public PathInfo GetPathInfo(string pathNo)
	{
		if (string.IsNullOrEmpty(pathNo))
		{
			return null;
		}
		if (!pathNo.Contains(","))
		{
			if (PathInfos.ContainsKey(pathNo))
			{
				return PathInfos[pathNo];
			}
			return null;
		}
		string[] array = pathNo.Split(new char[1] { ',' });
		List<PathInfo> list = new List<PathInfo>();
		string[] array2 = array;
		foreach (string pathNo2 in array2)
		{
			PathInfo pathInfo = GetPathInfo(pathNo2);
			if (pathInfo == null)
			{
				return null;
			}
			list.Add(pathInfo);
		}
		if (list.Any())
		{
			return new PathInfo(list);
		}
		return null;
	}

	public IEnumerable<PathInfo> GetPaths(Posture posture, string district)
	{
		foreach (PathInfo item in PathInfos.Values)
		{
			if (!ContainsForbidden(item) && OnPath(item.Path, item.District, posture, district))
			{
				yield return item;
			}
		}
	}

	public abstract string GetPortDeviceId(string sourceDistrict, string targetDistrict, Posture posture);

	public abstract object Clone();

	protected bool ContainsForbidden(PathInfo pathInfo)
	{
		return pathInfo.GetPathNos().Any((int item) => Forbidden.Contains(item));
	}

	public IEnumerable<PathInfo> GetAllPaths()
	{
		return PathInfos.Values;
	}

	public abstract bool TryGetForwardPath(Posture source, string district, double length, out PathInfo pathInfo, out string message);
}
