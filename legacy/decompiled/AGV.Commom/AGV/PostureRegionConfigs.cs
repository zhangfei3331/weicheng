using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

public class PostureRegionConfigs<T> where T : IPostureRegionConfigItem, new()
{
	[CompilerGenerated]
	private sealed class _003CGetValues_003Ed__11 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public PostureRegionConfigs<T> _003C_003E4__this;

		private Posture posture;

		public Posture _003C_003E3__posture;

		private List<Tuple<PostureRegion, T>>.Enumerator _003C_003E7__wrap1;

		T IEnumerator<T>.Current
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
		public _003CGetValues_003Ed__11(int _003C_003E1__state)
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
				PostureRegionConfigs<T> postureRegionConfigs = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = postureRegionConfigs.pX9ErXPFh.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					Tuple<PostureRegion, T> current = _003C_003E7__wrap1.Current;
					if (current.Item1.Contains(posture))
					{
						_003C_003E2__current = current.Item2;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(List<Tuple<PostureRegion, T>>.Enumerator);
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
			((IDisposable)_003C_003E7__wrap1/*cast due to .constrained prefix*/).Dispose();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			_003CGetValues_003Ed__11 _003CGetValues_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetValues_003Ed__ = this;
			}
			else
			{
				_003CGetValues_003Ed__ = new _003CGetValues_003Ed__11(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetValues_003Ed__.posture = _003C_003E3__posture;
			return _003CGetValues_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetValues_003Ed__12 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public PostureRegionConfigs<T> _003C_003E4__this;

		private Posture posture;

		public Posture _003C_003E3__posture;

		private Predicate<T> predicate;

		public Predicate<T> _003C_003E3__predicate;

		private List<Tuple<PostureRegion, T>>.Enumerator _003C_003E7__wrap1;

		T IEnumerator<T>.Current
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
		public _003CGetValues_003Ed__12(int _003C_003E1__state)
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
				PostureRegionConfigs<T> postureRegionConfigs = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = postureRegionConfigs.pX9ErXPFh.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					Tuple<PostureRegion, T> current = _003C_003E7__wrap1.Current;
					if (current.Item1.Contains(posture) && predicate(current.Item2))
					{
						_003C_003E2__current = current.Item2;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(List<Tuple<PostureRegion, T>>.Enumerator);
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
			((IDisposable)_003C_003E7__wrap1/*cast due to .constrained prefix*/).Dispose();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			_003CGetValues_003Ed__12 _003CGetValues_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetValues_003Ed__ = this;
			}
			else
			{
				_003CGetValues_003Ed__ = new _003CGetValues_003Ed__12(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetValues_003Ed__.posture = _003C_003E3__posture;
			_003CGetValues_003Ed__.predicate = _003C_003E3__predicate;
			return _003CGetValues_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}
	}

	private List<Tuple<PostureRegion, T>> pX9ErXPFh;

	[CompilerGenerated]
	private T QJ5SuHq7n;

	public T First
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QJ5SuHq7n;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			QJ5SuHq7n = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureRegionConfigs()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		pX9ErXPFh = new List<Tuple<PostureRegion, T>>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureRegionConfigs(string file)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector();
		Load(file);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Load(string file)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (!File.Exists(file))
		{
			return;
		}
		XmlDocument val = new XmlDocument();
		val.Load(file);
		foreach (XmlElement item2 in val.DocumentElement.GetElementsByTagName("Config"))
		{
			XmlElement val2 = item2;
			string value = Y2I8eEOuC(val2, "位置范围");
			string text = Y2I8eEOuC(val2, "弧度范围");
			T val3 = new T();
			val3.Load(val2);
			if (First == null)
			{
				First = val3;
			}
			if (string.IsNullOrEmpty(value))
			{
				value = "-1e6,-1e6;1e6,-1e6;1e6,1e6;-1e6,1e6";
			}
			double theataStart;
			double theataEnd;
			if (string.IsNullOrEmpty(text))
			{
				theataStart = -4.0;
				theataEnd = 4.0;
			}
			else
			{
				string[] array = text.Split(new char[1] { ',' });
				theataStart = double.Parse(array[0]);
				theataEnd = double.Parse(array[1]);
			}
			PostureRegion item = new PostureRegion(Region.Parse(value), theataStart, theataEnd);
			pX9ErXPFh.Add(Tuple.Create(item, val3));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string Y2I8eEOuC(XmlElement P_0, string P_1)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.HasAttribute(P_1))
		{
			return P_0.GetAttribute(P_1);
		}
		IEnumerator enumerator = P_0.GetElementsByTagName(P_1).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return ((XmlNode)(XmlElement)enumerator.Current).InnerText;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetValue(Posture posture, out T value)
	{
		foreach (Tuple<PostureRegion, T> item in pX9ErXPFh)
		{
			if (item.Item1.Contains(posture))
			{
				value = item.Item2;
				return true;
			}
		}
		value = default(T);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetValue(Posture posture, Predicate<T> predicate, out T value)
	{
		foreach (Tuple<PostureRegion, T> item in pX9ErXPFh)
		{
			if (item.Item1.Contains(posture) && predicate(item.Item2))
			{
				value = item.Item2;
				return true;
			}
		}
		value = default(T);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<T> GetValues(Posture posture)
	{
		return new _003CGetValues_003Ed__11(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__posture = posture
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<T> GetValues(Posture posture, Predicate<T> predicate)
	{
		return new _003CGetValues_003Ed__12(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__posture = posture,
			_003C_003E3__predicate = predicate
		};
	}
}
