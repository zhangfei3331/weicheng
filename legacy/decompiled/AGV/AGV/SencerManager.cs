using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Messages;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV;

internal class SencerManager : AGV.Sensor.SencerManager
{
	private DataIndex FnYHJJR2i5;

	[CompilerGenerated]
	private static AGV.Sensor.SencerManager HIXH2Ztpj9;

	[CompilerGenerated]
	private static AGV.Sensor.SencerManager X8nHPRNo1p;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void z6xHwwyKlm()
	{
		if (AGV.Sensor.SencerManager.Manager == null)
		{
			AGV.Sensor.SencerManager.Manager = new SencerManager();
			AGV.Sensor.SencerManager.Manager.Initialize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static AGV.Sensor.SencerManager VC2H3ryp6k()
	{
		return HIXH2Ztpj9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void A9YHOvPFV6(AGV.Sensor.SencerManager P_0)
	{
		HIXH2Ztpj9 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static AGV.Sensor.SencerManager HRWHqyCYmF()
	{
		return X8nHPRNo1p;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void HJRHlBDqNA(AGV.Sensor.SencerManager P_0)
	{
		X8nHPRNo1p = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		List<SensorBase> list = new List<SensorBase>();
		A9YHOvPFV6(new SencerManagerFromXml
		{
			ConfigFile = AGV.Sensor.SencerManager.MainConfigFile
		});
		VC2H3ryp6k().Initialize();
		list.AddRange(VC2H3ryp6k().Devices);
		if (File.Exists(AGV.Sensor.SencerManager.AidConfigFile))
		{
			HJRHlBDqNA(new SencerManagerFromXml
			{
				ConfigFile = AGV.Sensor.SencerManager.AidConfigFile
			});
			HRWHqyCYmF().Initialize();
			list.AddRange(HRWHqyCYmF().Devices);
		}
		base.Devices = list.AsReadOnly();
		base.FrameLength = VC2H3ryp6k().FrameLength;
		base.DataSpan = VC2H3ryp6k().DataSpan;
		base.Timeout = VC2H3ryp6k().Timeout;
		base.DataAdapter = VC2H3ryp6k().DataAdapter;
		base.Frequency = VC2H3ryp6k().Frequency;
		FnYHJJR2i5 = list.OfType<DataIndex>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(Message message)
	{
		VC2H3ryp6k().Refresh(message);
		base.LastDataTime = VC2H3ryp6k().LastDataTime;
		base.LastData = VC2H3ryp6k().LastData;
		OnDataRefreshed();
		if (FnYHJJR2i5 != null && FnYHJJR2i5.ChangeCount != 0 && FnYHJJR2i5.ChangeCount != 1)
		{
			UUkHy4lutK("SkipFramesConut:" + FnYHJJR2i5.ChangeCount);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UUkHy4lutK(string P_0)
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (logger.IsWarnEnabled)
		{
			logger.Warn(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SencerManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
