using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Paths;

public static class IPathManagerExtensions
{
	[CompilerGenerated]
	private sealed class _003CGetPathNos_003Ed__2 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string pathNos;

		public string _003C_003E3__pathNos;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		int IEnumerator<int>.Current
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
		public _003CGetPathNos_003Ed__2(int _003C_003E1__state)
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
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				pathNos = pathNos.TrimEnd(',', ';');
				_003C_003E7__wrap1 = pathNos.Split(',', ';');
				_003C_003E7__wrap2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E7__wrap2++;
				break;
			}
			if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
			{
				string s = _003C_003E7__wrap1[_003C_003E7__wrap2];
				_003C_003E2__current = int.Parse(s);
				_003C_003E1__state = 1;
				return true;
			}
			_003C_003E7__wrap1 = null;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			_003CGetPathNos_003Ed__2 _003CGetPathNos_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetPathNos_003Ed__ = this;
			}
			else
			{
				_003CGetPathNos_003Ed__ = new _003CGetPathNos_003Ed__2(0);
			}
			_003CGetPathNos_003Ed__.pathNos = _003C_003E3__pathNos;
			return _003CGetPathNos_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<int>)this).GetEnumerator();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path Build(this IPathManager pathManager, string pathNos)
	{
		return pathManager.Build(JFxwd9VGD(pathNos));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Check(this IPathManager pathManager, string pathNos)
	{
		return pathManager.Check(JFxwd9VGD(pathNos));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<int> JFxwd9VGD(string P_0)
	{
		return new _003CGetPathNos_003Ed__2(-2)
		{
			_003C_003E3__pathNos = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Contains(this IPathManager pathManager, string pathNo)
	{
		if (int.TryParse(pathNo, out var result))
		{
			return pathManager.Contains(result);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path Find(this IPathManager pathManager, string pathNo)
	{
		if (int.TryParse(pathNo, out var result))
		{
			return pathManager.Find(result);
		}
		return null;
	}
}
