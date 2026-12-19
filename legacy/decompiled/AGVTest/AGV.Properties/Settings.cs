using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExdH0YjEWlhtWMuY6m;

namespace AGV.Properties;

[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.8.1.0")]
[CompilerGenerated]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance;

	public static Settings Default
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return defaultInstance;
		}
	}

	[DefaultSettingValue("0")]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public int ProgramType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)((SettingsBase)this)["ProgramType"];
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("com1@115200")]
	public string DataAdapter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((SettingsBase)this)["DataAdapter"];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Settings()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((ApplicationSettingsBase)this)._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Settings()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());
	}
}
