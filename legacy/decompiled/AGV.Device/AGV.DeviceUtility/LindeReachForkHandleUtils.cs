using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class LindeReachForkHandleUtils : DeviceUtilityBase, IForkHandleUtils
{
	private HandleDevice Dw4QURJUEg;

	private HandleDevice Mi7QcnJlPF;

	private HandleDevice rTyQqrlyTZ;

	private HandleDevice HtrQPvJ6SM;

	private HandleDevice NEQQQRwbkY;

	[CompilerGenerated]
	private string FfwQSyMert;

	private SwitchSencer YFJQmX0fWI;

	[XmlAttribute]
	public string Functions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FfwQSyMert;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FfwQSyMert = value;
		}
	}

	public ForkChannel ForkChannel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (ebsPGjHiFb() != 0.0)
			{
				return ForkChannel.Z;
			}
			if (x3BPe8lvfd() != 0.0)
			{
				return ForkChannel.Y;
			}
			if (qAnPLCI4AM() != 0.0)
			{
				return ForkChannel.X;
			}
			if (r8fQNSYuCt() != 0.0)
			{
				return ForkChannel.P;
			}
			if (pjaQ3on52q() != 0.0)
			{
				return ForkChannel.C;
			}
			return ForkChannel.Undefined;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ForkChannel switch
			{
				ForkChannel.Undefined => 0.0, 
				ForkChannel.Z => ebsPGjHiFb(), 
				ForkChannel.Y => x3BPe8lvfd(), 
				ForkChannel.X => qAnPLCI4AM(), 
				ForkChannel.P => r8fQNSYuCt(), 
				ForkChannel.C => pjaQ3on52q(), 
				_ => 0.0, 
			};
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LindeReachForkHandleUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		YFJQmX0fWI = SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		Dw4QURJUEg = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.X;
		});
		Mi7QcnJlPF = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Y;
		});
		rTyQqrlyTZ = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		HtrQPvJ6SM = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.P;
		});
		NEQQQRwbkY = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.C;
		});
		if (Dw4QURJUEg == null)
		{
			if (Functions.Contains("X"))
			{
				if (YFJQmX0fWI.SwitchSencerValue.HandleLiftForward == -1 || YFJQmX0fWI.SwitchSencerValue.HandleLiftBackward == -1)
				{
					throw new ArgumentNullException("未正确配置货叉前后移手柄输入");
				}
			}
			else
			{
				Dw4QURJUEg = new HandleDevice();
			}
		}
		if (Mi7QcnJlPF == null)
		{
			if (Functions.Contains("Y"))
			{
				if (YFJQmX0fWI.SwitchSencerValue.HandleLiftLeft == -1 || YFJQmX0fWI.SwitchSencerValue.HandleLiftRight == -1)
				{
					throw new ArgumentNullException("未正确配置货叉横移手柄输入");
				}
			}
			else
			{
				Mi7QcnJlPF = new HandleDevice();
			}
		}
		if (rTyQqrlyTZ == null)
		{
			if (Functions.Contains("Z"))
			{
				if (YFJQmX0fWI.SwitchSencerValue.HandleLiftUp == -1 || YFJQmX0fWI.SwitchSencerValue.HandleLiftDown == -1)
				{
					throw new ArgumentNullException("未正确配置货叉升降手柄输入");
				}
			}
			else
			{
				rTyQqrlyTZ = new HandleDevice();
			}
		}
		if (HtrQPvJ6SM == null)
		{
			if (Functions.Contains("P"))
			{
				if (YFJQmX0fWI.SwitchSencerValue.HandleLiftForerake == -1 || YFJQmX0fWI.SwitchSencerValue.HandleLiftRetroversion == -1)
				{
					throw new ArgumentNullException("未正确配置货叉俯仰手柄输入");
				}
			}
			else
			{
				HtrQPvJ6SM = new HandleDevice();
			}
		}
		if (NEQQQRwbkY != null)
		{
			return;
		}
		if (Functions.Contains("C"))
		{
			if (YFJQmX0fWI.SwitchSencerValue.HandleLiftRelease == -1 || YFJQmX0fWI.SwitchSencerValue.HandleLiftClamp == -1)
			{
				throw new ArgumentNullException("未正确配置货叉俯仰手柄输入");
			}
		}
		else
		{
			NEQQQRwbkY = new HandleDevice();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private double qAnPLCI4AM()
	{
		if (Dw4QURJUEg == null)
		{
			if (YFJQmX0fWI.HandleLiftForward)
			{
				return 0.2;
			}
			if (YFJQmX0fWI.HandleLiftBackward)
			{
				return -0.2;
			}
			return 0.0;
		}
		return Dw4QURJUEg.Velocity;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private double x3BPe8lvfd()
	{
		if (Mi7QcnJlPF == null)
		{
			if (YFJQmX0fWI.HandleLiftLeft)
			{
				return 0.1;
			}
			if (YFJQmX0fWI.HandleLiftRight)
			{
				return -0.1;
			}
			return 0.0;
		}
		return Mi7QcnJlPF.Velocity;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private double ebsPGjHiFb()
	{
		if (rTyQqrlyTZ == null)
		{
			if (YFJQmX0fWI.HandleLiftUp)
			{
				return 0.3;
			}
			if (YFJQmX0fWI.HandleLiftDown)
			{
				return -0.3;
			}
			return 0.0;
		}
		return rTyQqrlyTZ.Velocity;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private double r8fQNSYuCt()
	{
		if (HtrQPvJ6SM == null)
		{
			if (YFJQmX0fWI.HandleLiftRetroversion)
			{
				return 0.1;
			}
			if (YFJQmX0fWI.HandleLiftForerake)
			{
				return -0.1;
			}
			return 0.0;
		}
		return HtrQPvJ6SM.Velocity;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private double pjaQ3on52q()
	{
		if (NEQQQRwbkY == null)
		{
			if (YFJQmX0fWI.HandleLiftRelease)
			{
				return 0.1;
			}
			if (YFJQmX0fWI.HandleLiftClamp)
			{
				return -0.1;
			}
			return 0.0;
		}
		return NEQQQRwbkY.Velocity;
	}
}
