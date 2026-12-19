using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using AGV.Data;
using AGV.Geometry;
using AGV.Paths;
using AGV.RunStatus;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using hNVhfoNY7cpAMwaF6Si;
using m3Ql6etsDTmHbl1VM0j;

namespace AGV.ControlCenter;

internal abstract class RegionControlBase : dgVeKktMM6KMHdLnV4m
{
	[CompilerGenerated]
	private sealed class _003CFindRegions_003Ed__12 : IEnumerable<ControlRegion>, IEnumerable, IEnumerator<ControlRegion>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ControlRegion _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public RegionControlBase _003C_003E4__this;

		private Posture armPosture;

		public Posture _003C_003E3__armPosture;

		private string district;

		public string _003C_003E3__district;

		private Region _003Cregion_003E5__2;

		private SortedSet<ControlRegion>.Enumerator _003C_003E7__wrap2;

		ControlRegion IEnumerator<ControlRegion>.Current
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
		public _003CFindRegions_003Ed__12(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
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
				RegionControlBase regionControlBase = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cregion_003E5__2 = regionControlBase.NjwmSthUCZ.GetBorder(armPosture);
					_003C_003E7__wrap2 = regionControlBase.kIcmCUjW41().GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap2.MoveNext())
				{
					ControlRegion current = _003C_003E7__wrap2.Current;
					if (current.DoIntersect(_003Cregion_003E5__2, district))
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap2 = default(SortedSet<ControlRegion>.Enumerator);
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
			((IDisposable)_003C_003E7__wrap2/*cast due to .constrained prefix*/).Dispose();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<ControlRegion> IEnumerable<ControlRegion>.GetEnumerator()
		{
			_003CFindRegions_003Ed__12 _003CFindRegions_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFindRegions_003Ed__ = this;
			}
			else
			{
				_003CFindRegions_003Ed__ = new _003CFindRegions_003Ed__12(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CFindRegions_003Ed__.armPosture = _003C_003E3__armPosture;
			_003CFindRegions_003Ed__.district = _003C_003E3__district;
			return _003CFindRegions_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ControlRegion>)this).GetEnumerator();
		}
	}

	private TcpListener ie5mcM5k1c;

	private SortedSet<ControlRegion> WIEmK9Q4YR;

	private FileChangeWatch giemVODydu;

	private AGVBorderHelper NjwmSthUCZ;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	protected SortedSet<ControlRegion> kIcmCUjW41()
	{
		return WIEmK9Q4YR;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RegionControlBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		F2Om1EDuBm();
		giemVODydu = new FileChangeWatch("config\\ControlRegions.config", F2Om1EDuBm);
		NjwmSthUCZ = new AGVBorderHelper(Predefine.MoseQkpfFD().AGVSize, Predefine.MoseQkpfFD().RudderPosition);
		try
		{
			ie5mcM5k1c = new TcpListener(IPAddress.Any, 6542);
			ie5mcM5k1c.Start();
			ie5mcM5k1c.BeginAcceptSocket(zB6mvdhGbJ, ie5mcM5k1c);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zB6mvdhGbJ(IAsyncResult P_0)
	{
		try
		{
			TcpListener tcpListener = (TcpListener)P_0.AsyncState;
			Socket socket = tcpListener.EndAcceptSocket(P_0);
			byte[] array = mqPmMM75Ip();
			if (array != null && array.Length != 0)
			{
				socket.BeginSend(array, 0, array.Length, SocketFlags.None, QPamsx4vyO, socket);
				tcpListener.BeginAcceptSocket(zB6mvdhGbJ, tcpListener);
			}
			else
			{
				socket.Close();
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] mqPmMM75Ip()
	{
		Posture armPosture = App.AGV.kpDb49tlZJ().ArmPosture;
		string s = new JObject
		{
			{
				"agv",
				App.AGV.ygfbPDXtbV().cCnQ3NI6ZO()
			},
			{
				"posture",
				armPosture.ToString()
			},
			{
				"region",
				NjwmSthUCZ.GetBorder(armPosture).ToString()
			},
			{
				"id",
				new JArray(an6VVsotLWx())
			}
		}.ToString(Formatting.None);
		return Encoding.ASCII.GetBytes(s);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QPamsx4vyO(IAsyncResult P_0)
	{
		Socket socket = P_0.AsyncState as Socket;
		try
		{
			if (socket.EndSend(P_0) > 0)
			{
				Thread.Sleep(500);
				byte[] array = mqPmMM75Ip();
				socket.BeginSend(array, 0, array.Length, SocketFlags.None, QPamsx4vyO, socket);
				return;
			}
		}
		catch
		{
		}
		socket.Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F2Om1EDuBm()
	{
		SortedSet<ControlRegion> sortedSet = new SortedSet<ControlRegion>();
		if (File.Exists("config\\ControlRegions.config"))
		{
			foreach (ControlRegion item in ControlRegion.Load("config\\ControlRegions.config"))
			{
				sortedSet.Add(item);
			}
		}
		Interlocked.Exchange(ref WIEmK9Q4YR, sortedSet);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CFindRegions_003Ed__12))]
	protected IEnumerable<ControlRegion> h1VmEKSUh4(Posture P_0, string P_1)
	{
		return new _003CFindRegions_003Ed__12(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__armPosture = P_0,
			_003C_003E3__district = P_1
		};
	}

	public abstract double WTtVVNudeUx(Posture P_0, string P_1, AGV.Paths.Path P_2);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Refresh(RunStatusType runStatusType, Posture armPosture, string district)
	{
	}

	public abstract void Refresh(IEnumerable<int> regionIds);

	public abstract IEnumerable<int> an6VVsotLWx();
}
