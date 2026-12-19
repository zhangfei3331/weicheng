using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Communication;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

internal class PortCommunicationAdpter : CommunicationAdpterBase
{
	private SerialPort gJnm0ukEVh;

	private Thread CHymrx3lda;

	private bool Oq6moGI0O1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PortCommunicationAdpter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		CommunicationBase.MessageBufferLength = 4096;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PortCommunicationAdpter(string P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		gJnm0ukEVh = new SerialPort(P_0);
		gJnm0ukEVh.BaudRate = 115200;
		gJnm0ukEVh.DataBits = 8;
		gJnm0ukEVh.Parity = (Parity)0;
		gJnm0ukEVh.StopBits = (StopBits)1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Nw4VVdR4TkH(byte[] P_0, int P_1, int P_2)
	{
		gJnm0ukEVh.Write(P_0, P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
		gJnm0ukEVh.Open();
		CHymrx3lda = new Thread(xaamxxxsiY);
		CHymrx3lda.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xaamxxxsiY(object P_0)
	{
		int num = 0;
		while (!Oq6moGI0O1)
		{
			if (gJnm0ukEVh.BytesToRead > 0)
			{
				if (num != gJnm0ukEVh.BytesToRead)
				{
					num = gJnm0ukEVh.BytesToRead;
				}
				else
				{
					byte[] array = new byte[gJnm0ukEVh.BytesToRead];
					gJnm0ukEVh.Read(array, 0, array.Length);
					num = 0;
					vxamOQitxI(array);
				}
			}
			else
			{
				num = 0;
			}
			Thread.Sleep(100);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		Oq6moGI0O1 = true;
		CHymrx3lda.Join();
		gJnm0ukEVh.Close();
	}
}
