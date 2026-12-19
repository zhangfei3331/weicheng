using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Data;
using AGV.Messages;
using AGV.Mock;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV;

internal class AGVMessageHelper : MessageHelper
{
	[CompilerGenerated]
	private bool w3HHBWJhp3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Initialize()
	{
		MessageHelper messageHelper;
		if (MockCenter.kZCj7KQNs1())
		{
			messageHelper = MockCenter.X4aj1098xX();
		}
		else
		{
			AGVMessageHelper aGVMessageHelper = new AGVMessageHelper(SencerManager.VC2H3ryp6k());
			aGVMessageHelper.l7uHH3vN1R(_0020: true);
			messageHelper = aGVMessageHelper;
			messageHelper.CacheCount = 4;
			if (SencerManager.HRWHqyCYmF() != null && ActuatorManager.yD5trLgmM() != null)
			{
				AGVMessageHelper aGVMessageHelper2 = new AGVMessageHelper(SencerManager.HRWHqyCYmF());
				aGVMessageHelper2.l7uHH3vN1R(_0020: false);
				AGVMessageHelper aGVMessageHelper3 = aGVMessageHelper2;
				aGVMessageHelper3.CacheMessage = false;
				aGVMessageHelper3.CacheCount = 4;
				ActuatorManager.yD5trLgmM().MessageHelper = aGVMessageHelper3;
				aGVMessageHelper3.MessageReceived += [MethodImpl(MethodImplOptions.NoInlining)] (object sender, MessageReceivedEventArgs e) =>
				{
					SencerManager.HRWHqyCYmF().Refresh(e.Message);
				};
			}
		}
		ActuatorManager.i68AhLs2y().MessageHelper = messageHelper;
		AGV.Actuator.ActuatorManager.Manager.MessageHelper = messageHelper;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private bool VwsHbsTos0()
	{
		return w3HHBWJhp3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void l7uHH3vN1R(bool P_0)
	{
		w3HHBWJhp3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVMessageHelper(ISensorManager P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(DataAdapterBase.CreateDataAdapter(P_0.DataAdapter), (P_0.Timeout < 15) ? 15 : P_0.Timeout, P_0.FrameLength);
		base.HeaderLength = P_0.Devices.OfType<AGV.Sensor.DataHeader>().First().Length;
		base.TailLength = P_0.Devices.OfType<AGV.Sensor.DataTail>().First().Length;
		base.CRCEnable = P_0.Devices.OfType<AGV.Sensor.DataCRC>().Any();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnMessageReceive(Message P_0)
	{
		base.OnMessageReceive(P_0);
		if (VwsHbsTos0())
		{
			gXUHehw7El(_0020: true, P_0.DataTime, P_0.Data);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void WriteMessage(byte[] P_0, int P_1, int P_2)
	{
		base.WriteMessage(P_0, P_1, P_2);
		if (VwsHbsTos0())
		{
			gXUHehw7El(_0020: false, DateTime.Now, P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gXUHehw7El(bool P_0, DateTime P_1, byte[] P_2)
	{
		ILog logger = LogManager.GetLogger("Message");
		if (logger.IsDebugEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(P_1.ToString("HH:mm:ss.fff "));
			stringBuilder.Append(P_0 ? "R " : "S ");
			stringBuilder.Append(BitConverter.ToString(P_2));
			logger.Debug(stringBuilder);
		}
	}
}
