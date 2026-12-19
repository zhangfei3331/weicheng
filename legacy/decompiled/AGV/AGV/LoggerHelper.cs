using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV;

internal class LoggerHelper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public void VhwtkQJJgi(string P_0, Func<string> P_1)
	{
		H9vtq0adZ1($"{P_0}: {P_1()} click");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void H9vtq0adZ1(string P_0)
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LoggerHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
