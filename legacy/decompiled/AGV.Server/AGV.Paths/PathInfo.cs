using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml;
using AGV.Geometry;

namespace AGV.Paths;

[DebuggerStepThrough]
public class PathInfo
{
	private string _no;

	private IList<int> _nos;

	public string No => _no;

	public string District { get; private set; }

	public Posture Start { get; private set; }

	public Posture End { get; private set; }

	public Path Path { get; private set; }

	public bool Forword { get; private set; }

	public double Length { get; private set; }

	public PathInfo(int no, Path path, string district)
		: this(new int[1] { no }, district)
	{
		Path = path;
		ISegment segment = Path.Segments.First();
		Start = new Posture(segment.Start.X, segment.Start.Y, segment.StartDirection.Value);
		ISegment segment2 = Path.Segments.Last();
		End = new Posture(segment2.End.X, segment2.End.Y, segment2.EndDirection.Value);
		Length = path.Length;
		Forword = path.Forward;
		if (!Forword)
		{
			Start = Start.Negative();
			End = End.Negative();
		}
	}

	private PathInfo(IList<int> nos, string district)
	{
		_nos = nos;
		_no = string.Join(",", nos.Select((int item) => item.ToString()));
		District = district;
	}

	public PathInfo(IEnumerable<PathInfo> paths)
		: this(GetAllPathNos(paths), paths.First().District)
	{
		Start = paths.First().Start;
		End = paths.Last().End;
		Forword = paths.First().Forword;
		Length = paths.Sum((PathInfo item) => item.Length);
	}

	private static List<int> GetAllPathNos(IEnumerable<PathInfo> paths)
	{
		List<int> list = new List<int>();
		foreach (PathInfo path in paths)
		{
			list.AddRange(path._nos);
		}
		return list;
	}

	public override string ToString()
	{
		return No;
	}

	public static IEnumerable<PathInfo> Load(string district, string file)
	{
		XmlDocument doc = new XmlDocument();
		doc.Load(file);
		XmlElement root = doc.DocumentElement;
		foreach (XmlElement childNode in ((XmlNode)root).ChildNodes)
		{
			XmlElement item = childNode;
			string name = ((XmlNode)item).Name;
			if (name == "Path")
			{
				string no = item.GetAttribute("No");
				yield return new PathInfo(path: Path.Parse(item.GetAttribute("Detail")), no: int.Parse(no), district: district);
			}
		}
	}

	public bool StartsWith(PathInfo path)
	{
		if (path == null)
		{
			return false;
		}
		if (_nos.Count < path._nos.Count)
		{
			return false;
		}
		for (int i = 0; i < path._nos.Count; i++)
		{
			if (_nos[i] != path._nos[i])
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<int> GetPathNos()
	{
		foreach (int no in _nos)
		{
			yield return no;
		}
	}
}
