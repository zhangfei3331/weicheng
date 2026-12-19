using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.ActuatorTransform;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class ActuatorManagerFromXml : ActuatorManager
{
	[CompilerGenerated]
	private string ej1Zcyc6DO;

	public string ConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ej1Zcyc6DO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ej1Zcyc6DO = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ActuatorManagerFromXml()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Initialize()
	{
		ActuatorConfigs actuatorConfigs = ActuatorConfigs.LoadFile(ConfigFile);
		ActuatorBase.LittleEndian = actuatorConfigs.LittleEndian;
		ActuatorBase[] devices = actuatorConfigs.Devices;
		base.ActuatorTransforms = actuatorConfigs.Transforms;
		ActuatorBase[] array = devices;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Config();
		}
		foreach (ActuatorTransformBase transform in actuatorConfigs.Transforms)
		{
			transform.Config();
		}
		Load(devices);
		int num = devices.Sum([MethodImpl(MethodImplOptions.NoInlining)] (ActuatorBase item) =>
		{
			return item.DataLength;
		});
		if (num != actuatorConfigs.Length)
		{
			throw new Exception($"Invalid actuators Length :{num.ToString()} with  actuator count:{actuatorConfigs.Length.ToString()}");
		}
		if (actuatorConfigs.TransformsCount != actuatorConfigs.Transforms.Count)
		{
			throw new Exception("Invalid actuator transforms count:" + actuatorConfigs.Transforms.Count);
		}
		base.Devices = Array.AsReadOnly(devices);
		base.BoardName = actuatorConfigs.BoardName;
		base.FrameLength = actuatorConfigs.Length;
		base.Data = new byte[base.FrameLength];
		base.Transacter = new Dictionary<OutputType, IActuator>();
		foreach (IActuator device in base.Devices)
		{
			foreach (OutputType outputType in device.OutputTypes)
			{
				base.Transacter.Add(outputType, device);
			}
		}
	}
}
