using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Paths;

public class PathManager : IPathManager
{
	[CompilerGenerated]
	private sealed class _003CGetPaths_003Ed__6 : IEnumerable<Path>, IEnumerable, IEnumerator<Path>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private Path _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<int> pathNos;

		public IEnumerable<int> _003C_003E3__pathNos;

		public PathManager _003C_003E4__this;

		private IEnumerator<int> _003C_003E7__wrap1;

		Path IEnumerator<Path>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003CGetPaths_003Ed__6(int _003C_003E1__state)
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				PathManager pathManager = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = pathNos.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					int current = _003C_003E7__wrap1.Current;
					if (current != 0)
					{
						_003C_003E2__current = pathManager.Find(current);
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<Path> IEnumerable<Path>.GetEnumerator()
		{
			_003CGetPaths_003Ed__6 _003CGetPaths_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetPaths_003Ed__ = this;
			}
			else
			{
				_003CGetPaths_003Ed__ = new _003CGetPaths_003Ed__6(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetPaths_003Ed__.pathNos = _003C_003E3__pathNos;
			return _003CGetPaths_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Path>)this).GetEnumerator();
		}
	}

	private Dictionary<int, Path> C5CrqwRuof;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathManager()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		C5CrqwRuof = new Dictionary<int, Path>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path Find(int no)
	{
		if (C5CrqwRuof.ContainsKey(no))
		{
			return C5CrqwRuof[no];
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Contains(int no)
	{
		return C5CrqwRuof.ContainsKey(no);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path Build(IEnumerable<int> pathNos)
	{
		return z6xrOKTUt2(toorVqDnu4(pathNos));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Path z6xrOKTUt2(IEnumerable<Path> P_0)
	{
		foreach (Path item in P_0)
		{
			if (item == null)
			{
				return null;
			}
		}
		return new Path(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IEnumerable<Path> toorVqDnu4(IEnumerable<int> P_0)
	{
		return new _003CGetPaths_003Ed__6(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__pathNos = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Check(IEnumerable<int> pathNos)
	{
		return pathNos.All([MethodImpl(MethodImplOptions.NoInlining)] (int P_0) =>
		{
			return C5CrqwRuof.ContainsKey(P_0) || P_0 == 0;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Load(string file)
	{
		Dictionary<int, Path> value = Kf3rgvDoIt(file);
		Interlocked.Exchange(ref C5CrqwRuof, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Dictionary<int, Path> Kf3rgvDoIt(string P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		Dictionary<int, Path> dictionary = new Dictionary<int, Path>();
		string innerXml = File.ReadAllText(P_0);
		foreach (XmlNode childNode in ((XmlNode)new XmlDocument
		{
			InnerXml = innerXml
		}.DocumentElement).ChildNodes)
		{
			XmlNode val = childNode;
			if (val.Name == "Path")
			{
				Tuple<int, Path> tuple = BCBrxRnDqk((XmlElement)(object)((val is XmlElement) ? val : null));
				dictionary.Add(tuple.Item1, tuple.Item2);
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Load(IEnumerable<string> files)
	{
		Dictionary<int, Path> dictionary = new Dictionary<int, Path>();
		foreach (string file in files)
		{
			foreach (KeyValuePair<int, Path> item in Kf3rgvDoIt(file))
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		Interlocked.Exchange(ref C5CrqwRuof, dictionary);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Tuple<int, Path> BCBrxRnDqk(XmlElement P_0)
	{
		int item = int.Parse(P_0.GetAttribute("No"));
		Path item2 = Path.Parse(P_0.GetAttribute("Detail"));
		return Tuple.Create(item, item2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool OYMrY1DvuL(int P_0)
	{
		if (!C5CrqwRuof.ContainsKey(P_0))
		{
			return P_0 == 0;
		}
		return true;
	}
}
