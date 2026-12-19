using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using AGV.OutputControl;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace agv_fx4._5.AGVTest;

internal class ManualDataLogger
{
	private Gyroscope moqlY4so9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManualDataLogger()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
		moqlY4so9 = SencerManager.Manager.Devices.OfType<Gyroscope>().FirstOrDefault();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void T7cqb3VCG(Key P_0, IOutputControl P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)P_0 == 93)
		{
			ErO5GD7K9();
			xG4VNnD8b();
			TLrSErPkE(P_1);
			ljmgUXlPA(P_1);
			EZ7kECKZN(P_1);
			l5kp3wKPq();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ErO5GD7K9()
	{
		if (moqlY4so9 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(moqlY4so9.LongDegree.ToString());
			File.AppendAllText("Gyroscope.txt", stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xG4VNnD8b()
	{
		if (moqlY4so9 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(moqlY4so9.GetZeroDrift());
			stringBuilder.AppendLine();
			File.AppendAllText("ZeroDrift.txt", stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TLrSErPkE(IOutputControl P_0)
	{
		if (SencerManager.Manager.Devices.OfType<IVelocityDevice>().Any())
		{
			IVelocityDevice velocityDevice = SencerManager.Manager.Devices.OfType<IVelocityDevice>().Last();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(P_0.VelocityControl);
			stringBuilder.Append(",");
			stringBuilder.AppendLine(velocityDevice.Velocity.ToString("F3"));
			File.AppendAllText("VelocityControl.txt", stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ljmgUXlPA(IOutputControl P_0)
	{
		if (SencerManager.Manager.Devices.OfType<ISteeringCoder>().Any())
		{
			ISteeringCoder steeringCoder = SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(P_0.SteeringControl);
			stringBuilder.Append(",");
			stringBuilder.AppendLine(steeringCoder.Radian.ToString("F3"));
			File.AppendAllText("SteeringControl.txt", stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void l5kp3wKPq()
	{
		if (SencerManager.Manager.Devices.OfType<WeightSensor>().Any())
		{
			StringBuilder stringBuilder = new StringBuilder();
			WeightSensor weightSensor = SencerManager.Manager.Devices.OfType<WeightSensor>().First();
			stringBuilder.Append(weightSensor.Value);
			stringBuilder.Append(",");
			stringBuilder.AppendLine(weightSensor.Weight.ToString("F1"));
			File.AppendAllText("WeightSencer.txt", stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EZ7kECKZN(IOutputControl P_0)
	{
		if (!SencerManager.Manager.Devices.OfType<IDistanceSensor>().Any([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == "Z";
		}))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		ForkDisplacementSencer forkDisplacementSencer = SencerManager.Manager.Devices.OfType<ForkDisplacementSencer>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDisplacementSencer item) =>
		{
			return item.Function == "Z";
		});
		IDistanceSensor distanceSensor = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == "Y";
		});
		IDistanceSensor distanceSensor2 = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == "X";
		});
		IDistanceSensor distanceSensor3 = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == "P";
		});
		stringBuilder.Append(P_0.LiftControl);
		stringBuilder.Append(",H,");
		stringBuilder.Append(forkDisplacementSencer.Velocity.ToString("F3"));
		if (distanceSensor2 != null)
		{
			stringBuilder.Append(",LX,");
			stringBuilder.Append(distanceSensor2.Distance.ToString("F3"));
		}
		if (distanceSensor != null)
		{
			stringBuilder.Append(",LY,");
			stringBuilder.Append(distanceSensor.Distance.ToString("F3"));
		}
		if (distanceSensor3 != null)
		{
			stringBuilder.Append(",LT,");
			stringBuilder.Append(distanceSensor3.Distance.ToString("F3"));
		}
		stringBuilder.AppendLine();
		File.AppendAllText("LiftControl.txt", stringBuilder.ToString());
	}
}
