using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using AGV.Messages;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace AGV;

public class SencerManager : AGV.Sensor.SencerManager
{
	[CompilerGenerated]
	private static AGV.Sensor.SencerManager tT90fUBjB;

	[CompilerGenerated]
	private static AGV.Sensor.SencerManager KCD6wP8AA;

	public static AGV.Sensor.SencerManager Main
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tT90fUBjB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tT90fUBjB = value;
		}
	}

	public static AGV.Sensor.SencerManager Aid
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KCD6wP8AA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			KCD6wP8AA = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void InitializeManager()
	{
		if (AGV.Sensor.SencerManager.Manager == null)
		{
			AGV.Sensor.SencerManager.Manager = new SencerManager();
			AGV.Sensor.SencerManager.Manager.Initialize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		List<SensorBase> list = new List<SensorBase>();
		Main = new SencerManagerFromXml
		{
			ConfigFile = AGV.Sensor.SencerManager.MainConfigFile
		};
		Main.Initialize();
		list.AddRange(Main.Devices);
		if (File.Exists(AGV.Sensor.SencerManager.AidConfigFile))
		{
			Aid = new SencerManagerFromXml
			{
				ConfigFile = AGV.Sensor.SencerManager.AidConfigFile
			};
			Aid.Initialize();
			list.AddRange(Aid.Devices);
		}
		base.Devices = list.AsReadOnly();
		base.FrameLength = Main.FrameLength;
		base.DataSpan = Main.DataSpan;
		base.Timeout = Main.Timeout;
		base.DataAdapter = Main.DataAdapter;
		base.Frequency = Main.Frequency;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(Message message)
	{
		Main.Refresh(message);
		base.LastDataTime = Main.LastDataTime;
		OnDataRefreshed();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SencerManager()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
	}
}
