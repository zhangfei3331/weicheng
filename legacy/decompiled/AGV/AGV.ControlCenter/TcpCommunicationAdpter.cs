using System.Runtime.CompilerServices;
using AGV.Communication;
using AGV.Communication.Link;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

internal class TcpCommunicationAdpter : CommunicationAdpterBase
{
	private LinkTcpClient f1vm4YooX0;

	private int c6nmhg8Trn;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TcpCommunicationAdpter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		CommunicationBase.MessageBufferLength = 4096;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TcpCommunicationAdpter(string P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		string[] array = P_0.Split(new char[1] { ':' });
		f1vm4YooX0 = new LinkTcpClient(array[0], int.Parse(array[1]));
		f1vm4YooX0.MessageReceived += KsgmDZoQSB;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KsgmDZoQSB(object P_0, CommunicateMessageEventArgs P_1)
	{
		vxamOQitxI(P_1.Message.Content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Nw4VVdR4TkH(byte[] P_0, int P_1, int P_2)
	{
		if (!f1vm4YooX0.Send(P_0, P_1, P_2) && c6nmhg8Trn++ > 10)
		{
			f1vm4YooX0.Reopen();
			c6nmhg8Trn = 0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
		f1vm4YooX0.Open();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		f1vm4YooX0.Close();
	}
}
