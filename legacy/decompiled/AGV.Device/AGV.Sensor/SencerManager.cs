using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Data;
using AGV.Messages;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class SencerManager : ISensorManager
{
	[CompilerGenerated]
	private static string fR3yxuwxYw;

	[CompilerGenerated]
	private static string V1wyGybZDE;

	[CompilerGenerated]
	private static ISensorManager vk7yzp7j5C;

	[CompilerGenerated]
	private IList<SensorBase> mvCUNWCyoQ;

	[CompilerGenerated]
	private DateTime pXhUJNWFRy;

	[CompilerGenerated]
	private byte[] W8cU3K8M43;

	[CompilerGenerated]
	private TimeSpan rQeUynFe87;

	[CompilerGenerated]
	private int WQRUUhmVGA;

	[CompilerGenerated]
	private int wZbUc0tgVb;

	[CompilerGenerated]
	private int stQUqDFsgY;

	[CompilerGenerated]
	private string IUdUPXXcqs;

	[CompilerGenerated]
	private EventHandler OG4UQeU5mI;

	protected static string MainConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fR3yxuwxYw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			fR3yxuwxYw = value;
		}
	}

	protected static string AidConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return V1wyGybZDE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			V1wyGybZDE = value;
		}
	}

	public static ISensorManager Manager
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vk7yzp7j5C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			vk7yzp7j5C = value;
		}
	}

	public IList<SensorBase> Devices
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mvCUNWCyoQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			mvCUNWCyoQ = value;
		}
	}

	public DateTime LastDataTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pXhUJNWFRy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			pXhUJNWFRy = value;
		}
	}

	public byte[] LastData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return W8cU3K8M43;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			W8cU3K8M43 = value;
		}
	}

	public TimeSpan DataSpan
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rQeUynFe87;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			rQeUynFe87 = value;
		}
	}

	public int Frequency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WQRUUhmVGA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			WQRUUhmVGA = value;
		}
	}

	public int FrameLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wZbUc0tgVb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			wZbUc0tgVb = value;
		}
	}

	public int Timeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return stQUqDFsgY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			stQUqDFsgY = value;
		}
	}

	public string DataAdapter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return IUdUPXXcqs;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			IUdUPXXcqs = value;
		}
	}

	public event EventHandler DataRefreshed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = OG4UQeU5mI;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref OG4UQeU5mI, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = OG4UQeU5mI;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref OG4UQeU5mI, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SencerManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		ShsyL370u5();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ShsyL370u5()
	{
		MainConfigFile = Configurable.SearchConfigFile("Sencers");
		AidConfigFile = Configurable.SearchConfigFile("AidSencers");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected SencerManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	public abstract void Initialize();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void Load(IEnumerable<ISensor> sencers)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Refresh(Message message)
	{
		LastDataTime = message.DataTime;
		LastData = message.Data;
		foreach (DataSensor item in Devices.OfType<DataSensor>())
		{
			item.Refresh(message.Data, DataSpan);
		}
		OnDataRefreshed();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnDataRefreshed()
	{
		if (OG4UQeU5mI != null)
		{
			OG4UQeU5mI(this, EventArgs.Empty);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		foreach (SensorBase device in Devices)
		{
			device.Close();
		}
	}
}
