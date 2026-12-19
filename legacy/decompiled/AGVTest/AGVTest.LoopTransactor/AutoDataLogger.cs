using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV;
using AGV.Actuator;
using AGV.Collections;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace AGVTest.LoopTransactor;

internal class AutoDataLogger : ILoopTransactor
{
	private string FpStTXbFpn;

	private Gyroscope HButAIyJOc;

	private CachedExecuter<string> IH7tW67ri1;

	[CompilerGenerated]
	private IAGVParameter GjwtakCtSo;

	[CompilerGenerated]
	private TransactorState MkCtQ0cwMq;

	public IAGVParameter AGV
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GjwtakCtSo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GjwtakCtSo = gjwtakCtSo;
		}
	}

	public TransactorState State
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MkCtQ0cwMq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			MkCtQ0cwMq = mkCtQ0cwMq;
		}
	}

	public bool Enable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
	}

	public string Text
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "数据自动采集";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoDataLogger()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
		HButAIyJOc = global::AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> Transact()
	{
		if (State == TransactorState.Runsing)
		{
			StringBuilder stringBuilder = new StringBuilder();
			IH7tW67ri1.Add(stringBuilder.ToString());
		}
		return Enumerable.Empty<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Start()
	{
		if (State != TransactorState.Runsing)
		{
			Reset();
			FpStTXbFpn = DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
			IH7tW67ri1 = new CachedExecuter<string>(GKRt7mgUhB, 200);
			State = TransactorState.Runsing;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GKRt7mgUhB(IEnumerable<string> P_0)
	{
		File.AppendAllLines(FpStTXbFpn, P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Stop()
	{
		State = TransactorState.Unstarted;
		if (IH7tW67ri1 != null)
		{
			IH7tW67ri1.Execute();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		State = TransactorState.Unstarted;
	}
}
