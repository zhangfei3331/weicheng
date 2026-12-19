using System.Collections.Generic;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class DeviceUtilityManager
{
	[CompilerGenerated]
	private string PKuPgyNJNF;

	[CompilerGenerated]
	private List<DeviceUtilityBase> CL9PaM2c27;

	public string ConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PKuPgyNJNF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PKuPgyNJNF = value;
		}
	}

	public List<DeviceUtilityBase> Utilities
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CL9PaM2c27;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			CL9PaM2c27 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeviceUtilityManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		Utilities = new List<DeviceUtilityBase>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
		DeviceUtilitiesConfig deviceUtilitiesConfig = DeviceUtilitiesConfig.LoadFile(ConfigFile);
		Utilities.AddRange(deviceUtilitiesConfig.All);
		foreach (DeviceUtilityBase utility in Utilities)
		{
			utility.Config();
		}
	}
}
