using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml;
using AGV.Actuator;
using AGV.DeviceUtility;
using AGV.Geometry;
using AGV.RunStatus;
using AGV.Sensor;
using AGV.Settings;
using XSG2XZvnYr9JGfk2nT;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

public class SafetyHelper
{
	private class SafetyHelper_nested : RunStatusCondition
	{
		[CompilerGenerated]
		private bool asPMXb4qlG;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool wXqM292EuT()
		{
			return asPMXb4qlG;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void MTcMP2vMwf(bool P_0)
		{
			asPMXb4qlG = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			MTcMP2vMwf(this.GetBooleanFromSubElements(P_0, "不可自启"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SafetyHelper_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private Dictionary<int, double> FCtHY6hWQS;

	private DateTime wncHgwN9oR;

	private DateTime me7HfI0qEf;

	private Point eafHagGYY4;

	private bool xp0HpktfXV;

	private SwitchSencer TpbHmTyc4D;

	private LightControl osrHQRP1t2;

	private static readonly PostureRegionConfigs<SafetyHelper_nested> O9bHG1f8hJ;

	private static readonly PostureRegionConfigs<SafetyLaserSetting> M0fHvaUbsF;

	private Queue<Point> YnKHMLYdPM;

	public double ControlledVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			VelocityControlLevel velocityControlLevel = AGV.Sensor.SencerManager.Manager.Devices.OfType<VelocityControlLevel>().FirstOrDefault();
			if (velocityControlLevel == null)
			{
				return 2.0;
			}
			if (FCtHY6hWQS.TryGetValue(velocityControlLevel.VelocityLevel, out var value))
			{
				return value;
			}
			return 0.25;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SafetyHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		FCtHY6hWQS = new Dictionary<int, double>();
		wncHgwN9oR = DateTime.Now;
		me7HfI0qEf = DateTime.Now;
		YnKHMLYdPM = new Queue<Point>();
		base._002Ector();
		TpbHmTyc4D = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		osrHQRP1t2 = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<LightControl>().First();
		FCtHY6hWQS.Add(1, 0.0);
		FCtHY6hWQS.Add(2, 0.25);
		FCtHY6hWQS.Add(3, 0.6);
		FCtHY6hWQS.Add(4, 1.1);
		FCtHY6hWQS.Add(5, 1.5);
		FCtHY6hWQS.Add(6, 2.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LoopInit()
	{
		F9AHWmcdHe(new OutputCode
		{
			OutputType = OutputType.Parking,
			Value = 1.0
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void refresh()
	{
		YjAHornIXI();
		VVXHDYBAOv();
		PBDH4otLxa();
		c9fHhI8xvu();
		if (LaserHelper.xDt8x41b1j())
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.DisableLaser,
				IsEnabled = true
			});
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.LowLayerStopReset,
				IsEnabled = true
			});
			osrHQRP1t2.DisableLaser();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YjAHornIXI()
	{
		DateTime now = DateTime.Now;
		if (App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(eafHagGYY4) > 0.01 && App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto)
		{
			wncHgwN9oR = now;
			YnKHMLYdPM.Enqueue(App.AGV.kpDb49tlZJ().ArmPosture.GetPosition());
			if ((double)YnKHMLYdPM.Count > Predefine.MoseQkpfFD().LastPosCount)
			{
				eafHagGYY4 = YnKHMLYdPM.Dequeue();
			}
		}
		else
		{
			me7HfI0qEf = now;
		}
		TimeSpan timeSpan = now - wncHgwN9oR;
		if (!xp0HpktfXV && timeSpan.TotalSeconds > 10.0)
		{
			xp0HpktfXV = true;
		}
		TimeSpan timeSpan2 = now - me7HfI0qEf;
		if (xp0HpktfXV)
		{
			if (timeSpan2.TotalSeconds > 3.0)
			{
				xp0HpktfXV = false;
			}
			else if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto)
			{
				App.AGV.OdPeFi3U7S(0.25, KWfQeLGPsL366ktBZq.Start);
			}
		}
		App.AGV.OdPeFi3U7S(ControlledVelocity, (KWfQeLGPsL366ktBZq)16);
		bool flag = App.AGV.KNRbkBLh4g() is MaintenanceStatus;
		if (LaserHelper.UTH85tfYve())
		{
			if (flag && (LaserHelper.xDt8x41b1j() || TpbHmTyc4D.ForceMove))
			{
				App.AGV.OdPeFi3U7S(0.25, (KWfQeLGPsL366ktBZq)16);
			}
			else
			{
				App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)4);
			}
		}
		LaserHelper.p3m8yD6SPT();
		if (flag)
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().kcIUYUQXsl(), (KWfQeLGPsL366ktBZq)21);
		}
		if (TpbHmTyc4D.LowLayerStop)
		{
			if (flag && TpbHmTyc4D.ForceMove)
			{
				App.AGV.OdPeFi3U7S(0.25, (KWfQeLGPsL366ktBZq)16);
			}
			else
			{
				App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)16);
			}
		}
		if (TpbHmTyc4D.CollisionHappening)
		{
			if (TpbHmTyc4D.ForceMove && flag)
			{
				App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForSecurity, (KWfQeLGPsL366ktBZq)16);
			}
			else
			{
				App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)16);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VVXHDYBAOv()
	{
		if (App.AGV.KNRbkBLh4g() is MaintenanceStatus && TpbHmTyc4D.HandleEnable)
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.Parking,
				Value = 0.0
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PBDH4otLxa()
	{
		if (O9bHG1f8hJ.GhwejCucwC(out var safetyHelper_nested))
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.DisableAutoRestart,
				IsEnabled = safetyHelper_nested.wXqM292EuT()
			});
		}
		else
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.DisableAutoRestart,
				IsEnabled = false
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void c9fHhI8xvu()
	{
		if (M0fHvaUbsF.GhwejCucwC(out var safetyLaserSetting) && safetyLaserSetting.MuteLaser)
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.DisableLaser,
				IsEnabled = safetyLaserSetting.MuteLaser
			});
			osrHQRP1t2.DisableLaser();
			if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto)
			{
				App.AGV.OdPeFi3U7S(0.25, (KWfQeLGPsL366ktBZq)19);
			}
		}
		else
		{
			F9AHWmcdHe(new OutputCode
			{
				OutputType = OutputType.DisableLaser,
				IsEnabled = false
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F9AHWmcdHe(OutputCode P_0)
	{
		List<OutputCode> list = new List<OutputCode>();
		list.Add(P_0);
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SafetyHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		O9bHG1f8hJ = new PostureRegionConfigs<SafetyHelper_nested>("config\\不可自启区域.config");
		M0fHvaUbsF = new PostureRegionConfigs<SafetyLaserSetting>("config\\SafetyLaser.config");
	}
}
