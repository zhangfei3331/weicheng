using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Data;
using Newtonsoft.Json;
using log4net;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public abstract class ActuatorBase : IActuator
{
	[CompilerGenerated]
	private static bool HWZmSmrGvV;

	private IByteData f5pmm8d4NE;

	[CompilerGenerated]
	private byte[] fgHmjHrQ3p;

	[CompilerGenerated]
	private int BxQmZ1A8R0;

	public static bool LittleEndian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HWZmSmrGvV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HWZmSmrGvV = value;
		}
	}

	protected IByteData ByteData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (f5pmm8d4NE == null)
			{
				f5pmm8d4NE = ROMmqQ1nwd();
			}
			return f5pmm8d4NE;
		}
	}

	[XmlIgnore]
	[JsonIgnore]
	protected byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fgHmjHrQ3p;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			fgHmjHrQ3p = value;
		}
	}

	public abstract IEnumerable<OutputType> OutputTypes { get; }

	[XmlIgnore]
	public int DataLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BxQmZ1A8R0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			BxQmZ1A8R0 = value;
		}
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
	private IByteData ROMmqQ1nwd()
	{
		if (LittleEndian)
		{
			return new LittleEndingByteData(Data);
		}
		return new BigEndingByteData(Data);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ActuatorBase(int length)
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
		f5pmm8d4NE = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual int CopyTo(byte[] data, int offset)
	{
		Array.Copy(Data, 0, data, offset, DataLength);
		return DataLength;
	}

	public abstract bool Apply(OutputCode outputCode);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Clear()
	{
		for (int i = 0; i < DataLength; i++)
		{
			Data[i] = 0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
		Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Action()
	{
	}
}
