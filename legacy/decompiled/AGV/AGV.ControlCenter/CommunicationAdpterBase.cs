using System;
using System.Runtime.CompilerServices;
using System.Threading;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

internal abstract class CommunicationAdpterBase
{
	[CompilerGenerated]
	private DateTime Aa6mPV4c35;

	[CompilerGenerated]
	private EventHandler<MessageEventArgs> R5Tm9qsKNh;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicationAdpterBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		kiFmq1F24g(DateTime.Now);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public DateTime VPpmkcoCm2()
	{
		return Aa6mPV4c35;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void kiFmq1F24g(DateTime P_0)
	{
		Aa6mPV4c35 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void jREm5NmKB9(EventHandler<MessageEventArgs> P_0)
	{
		EventHandler<MessageEventArgs> eventHandler = R5Tm9qsKNh;
		EventHandler<MessageEventArgs> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<MessageEventArgs> value = (EventHandler<MessageEventArgs>)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref R5Tm9qsKNh, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void gLNmJjYK2P(EventHandler<MessageEventArgs> P_0)
	{
		EventHandler<MessageEventArgs> eventHandler = R5Tm9qsKNh;
		EventHandler<MessageEventArgs> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<MessageEventArgs> value = (EventHandler<MessageEventArgs>)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref R5Tm9qsKNh, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void vxamOQitxI(byte[] P_0)
	{
		kiFmq1F24g(DateTime.Now);
		if (R5Tm9qsKNh != null)
		{
			R5Tm9qsKNh(this, new MessageEventArgs(P_0));
		}
	}

	public abstract void Nw4VVdR4TkH(byte[] P_0, int P_1, int P_2);

	public abstract void Open();

	public abstract void Close();
}
