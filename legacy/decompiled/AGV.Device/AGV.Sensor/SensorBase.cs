using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Data;
using Newtonsoft.Json;
using log4net;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class SensorBase : ISensor
{
	[CompilerGenerated]
	private static bool SIgylf6Ony;

	[CompilerGenerated]
	private byte[] J4AyESumS8;

	[CompilerGenerated]
	private int VKtyoswRSr;

	private IByteData xvPysRC13D;

	[CompilerGenerated]
	private EventHandler<DeviceFaultEventArgs> LJPyi51V0R;

	[JsonIgnore]
	public static bool LittleEndian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SIgylf6Ony;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SIgylf6Ony = value;
		}
	}

	[XmlIgnore]
	[JsonIgnore]
	public byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return J4AyESumS8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			J4AyESumS8 = value;
		}
	}

	[XmlIgnore]
	[JsonIgnore]
	public int DataLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VKtyoswRSr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			VKtyoswRSr = value;
		}
	}

	protected IByteData ByteData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (xvPysRC13D == null)
			{
				xvPysRC13D = UgryOsZ5IH();
			}
			return xvPysRC13D;
		}
	}

	public event EventHandler<DeviceFaultEventArgs> FaultHappened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceFaultEventArgs> eventHandler = LJPyi51V0R;
			EventHandler<DeviceFaultEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceFaultEventArgs> value2 = (EventHandler<DeviceFaultEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref LJPyi51V0R, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceFaultEventArgs> eventHandler = LJPyi51V0R;
			EventHandler<DeviceFaultEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceFaultEventArgs> value2 = (EventHandler<DeviceFaultEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref LJPyi51V0R, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetData(byte[] data)
	{
		Data = data;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IByteData UgryOsZ5IH()
	{
		if (LittleEndian)
		{
			return new LittleEndingByteData(Data);
		}
		return new BigEndingByteData(Data);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected SensorBase(int length)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		DataLength = length;
		Data = new byte[length];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void ResetDataLength(int dataLength)
	{
		DataLength = dataLength;
		Data = new byte[dataLength];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnFaultHappened(Exception e)
	{
		if (LJPyi51V0R != null)
		{
			LJPyi51V0R(this, new DeviceFaultEventArgs(e));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void LogInformation(string information)
	{
		ILog logger = LogManager.GetLogger("Device");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(information);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void LogInformation(string information1, object information2)
	{
		ILog logger = LogManager.GetLogger("Device");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(information1 + ":" + information2.ToString());
		}
	}
}
