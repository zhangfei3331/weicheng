using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public static class MapObjectArrayExtension
{
	[CompilerGenerated]
	private sealed class _003CArrayCore_003Ed__2 : IEnumerable<MapObjectBase>, IEnumerable, IEnumerator<MapObjectBase>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private MapObjectBase _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MapObjectBase mapObject;

		public MapObjectBase _003C_003E3__mapObject;

		private int startId;

		public int _003C_003E3__startId;

		private double horizontalDistance;

		public double _003C_003E3__horizontalDistance;

		private double verticalDistance;

		public double _003C_003E3__verticalDistance;

		private int horizontalCount;

		public int _003C_003E3__horizontalCount;

		private int verticalCount;

		public int _003C_003E3__verticalCount;

		private int _003Ci_003E5__2;

		private int _003Cj_003E5__3;

		MapObjectBase IEnumerator<MapObjectBase>.Current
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
		public _003CArrayCore_003Ed__2(int _003C_003E1__state)
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00b9;
			}
			_003C_003E1__state = -1;
			_003Ci_003E5__2 = 0;
			goto IL_00ea;
			IL_00b9:
			_003Cj_003E5__3++;
			goto IL_00c9;
			IL_00c9:
			if (_003Cj_003E5__3 < horizontalCount)
			{
				if (_003Ci_003E5__2 != 0 || _003Cj_003E5__3 != 0)
				{
					IDrawObject drawObject = mapObject.Clone(startId++);
					drawObject.Move(new Point(horizontalDistance * (double)_003Cj_003E5__3, verticalDistance * (double)_003Ci_003E5__2));
					_003C_003E2__current = drawObject as MapObjectBase;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00b9;
			}
			_003Ci_003E5__2++;
			goto IL_00ea;
			IL_00ea:
			if (_003Ci_003E5__2 < verticalCount)
			{
				_003Cj_003E5__3 = 0;
				goto IL_00c9;
			}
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
		IEnumerator<MapObjectBase> IEnumerable<MapObjectBase>.GetEnumerator()
		{
			_003CArrayCore_003Ed__2 _003CArrayCore_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CArrayCore_003Ed__ = this;
			}
			else
			{
				_003CArrayCore_003Ed__ = new _003CArrayCore_003Ed__2(0);
			}
			_003CArrayCore_003Ed__.mapObject = _003C_003E3__mapObject;
			_003CArrayCore_003Ed__.startId = _003C_003E3__startId;
			_003CArrayCore_003Ed__.verticalDistance = _003C_003E3__verticalDistance;
			_003CArrayCore_003Ed__.verticalCount = _003C_003E3__verticalCount;
			_003CArrayCore_003Ed__.horizontalDistance = _003C_003E3__horizontalDistance;
			_003CArrayCore_003Ed__.horizontalCount = _003C_003E3__horizontalCount;
			return _003CArrayCore_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<MapObjectBase>)this).GetEnumerator();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<MapObjectBase> ArrayAndAdd(this MapObjectBase mapObject, int startId, double verticalDistance, int verticalCount, double horizontalDistance, int horizontalCount)
	{
		List<MapObjectBase> list = new List<MapObjectBase>();
		list.AddRange(yfgbjtUKfJ(mapObject, startId, verticalDistance, verticalCount, horizontalDistance, horizontalCount));
		foreach (MapObjectBase item in list)
		{
			mapObject.MapLayer.MapObjects.Add(item);
			item.ForcedRefresh();
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<MapObjectBase> ArrayAndAdd(this IEnumerable<MapObjectBase> mapObjects, int startId, double verticalDistance, int verticalCount, double horizontalDistance, int horizontalCount)
	{
		MapObjectBase mapObjectBase = mapObjects.First();
		List<MapObjectBase> list = new List<MapObjectBase>();
		int num = startId;
		foreach (MapObjectBase mapObject in mapObjects)
		{
			list.AddRange(yfgbjtUKfJ(mapObject, num, verticalDistance, verticalCount, horizontalDistance, horizontalCount));
			num = startId + list.Count;
		}
		foreach (MapObjectBase item in list)
		{
			mapObjectBase.MapLayer.MapObjects.Add(item);
			item.ForcedRefresh();
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CArrayCore_003Ed__2))]
	private static IEnumerable<MapObjectBase> yfgbjtUKfJ(MapObjectBase P_0, int P_1, double P_2, int P_3, double P_4, int P_5)
	{
		return new _003CArrayCore_003Ed__2(-2)
		{
			_003C_003E3__mapObject = P_0,
			_003C_003E3__startId = P_1,
			_003C_003E3__verticalDistance = P_2,
			_003C_003E3__verticalCount = P_3,
			_003C_003E3__horizontalDistance = P_4,
			_003C_003E3__horizontalCount = P_5
		};
	}
}
