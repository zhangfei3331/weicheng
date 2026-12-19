using System;
using System.Runtime.CompilerServices;
using System.Threading;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public abstract class DeviceUtilityBase
{
	[CompilerGenerated]
	private EventHandler<DeviceFaultEventArgs> kJDPMWyO2l;

	public event EventHandler<DeviceFaultEventArgs> Fault
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceFaultEventArgs> eventHandler = kJDPMWyO2l;
			EventHandler<DeviceFaultEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceFaultEventArgs> value2 = (EventHandler<DeviceFaultEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref kJDPMWyO2l, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceFaultEventArgs> eventHandler = kJDPMWyO2l;
			EventHandler<DeviceFaultEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceFaultEventArgs> value2 = (EventHandler<DeviceFaultEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref kJDPMWyO2l, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeviceUtilityBase()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Colse()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnFault(Exception exception)
	{
		if (kJDPMWyO2l != null)
		{
			kJDPMWyO2l(this, new DeviceFaultEventArgs(exception));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnFault(string message)
	{
		if (kJDPMWyO2l != null)
		{
			kJDPMWyO2l(this, new DeviceFaultEventArgs(message));
		}
	}
}
