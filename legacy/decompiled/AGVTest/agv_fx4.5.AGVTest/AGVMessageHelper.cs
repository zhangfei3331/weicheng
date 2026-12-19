using System.Runtime.CompilerServices;
using AGV.Data;
using AGV.Messages;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace agv_fx4._5.AGVTest;

internal class AGVMessageHelper : MessageHelper
{
	[CompilerGenerated]
	private MessageLogger KsKBBNFjl;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MessageLogger NTFx6pnUt()
	{
		return KsKBBNFjl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void qRScXBeGM(MessageLogger P_0)
	{
		KsKBBNFjl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVMessageHelper(ISensorManager P_0)
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector(DataAdapterBase.CreateDataAdapter(P_0.DataAdapter), P_0.Timeout, P_0.FrameLength);
		base.CacheCount = 4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVMessageHelper(DataAdapterBase P_0, ISensorManager P_1)
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector(P_0, P_1.Timeout, P_1.FrameLength);
		base.CacheCount = 4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override bool CheckMessage(byte[] P_0, int P_1)
	{
		if (P_0 == null || P_1 + base.MessageLength > P_0.Length || P_0[P_1] != 170 || P_0[P_1 + base.MessageLength - 1] != 85)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void WriteMessage(byte[] P_0, int P_1, int P_2)
	{
		base.WriteMessage(P_0, P_1, P_2);
		Message message = new Message(P_0);
		if (NTFx6pnUt() != null)
		{
			NTFx6pnUt().gIrX3U5I5(message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnMessageReceive(Message P_0)
	{
		base.OnMessageReceive(P_0);
		if (NTFx6pnUt() != null)
		{
			NTFx6pnUt().gIrX3U5I5(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ctPZUAaNh(byte[] P_0, int P_1, int P_2)
	{
	}
}
