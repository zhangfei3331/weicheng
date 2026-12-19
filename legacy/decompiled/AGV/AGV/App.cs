using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using AGV.Breakdowns;
using AGV.Data;
using AGV.DeviceUtility;
using AGV.Mock;
using AGV.Pallet;
using AGV.UI.Windows;
using PHrG80RqQhK8vhVL2Hb;
using log4net;
using log4net.Config;
using oPyacQt9i3JJMUWGP3Z;

namespace AGV;

[LicenseProvider(typeof(iVOsCxRkcppgvwJONum))]
public class App : Application
{
	[CompilerGenerated]
	private static AutomatedGuidedVehicle OhYeDjyuiY;

	private FileStream FhEe47qjnO;

	private bool vjDehfU0cR;

	internal static AutomatedGuidedVehicle AGV
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OhYeDjyuiY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			OhYeDjyuiY = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public App()
	{
		((Application)this)._002Ector();
		AppDomain.CurrentDomain.UnhandledException += IecexPUVT8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnStartup(StartupEventArgs e)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!MockCenter.kZCj7KQNs1() && !wmae0HZ5cC())
		{
			Environment.Exit(0);
		}
		string environmentVariable = Environment.GetEnvironmentVariable("Path");
		environmentVariable += ";C:\\opencv";
		Environment.SetEnvironmentVariable("Path", environmentVariable);
		FileInfo fileInfo = new FileInfo(Configurable.SearchConfigFile("AGV.log.config"));
		if (fileInfo.Exists)
		{
			XmlConfigurator.Configure(fileInfo);
		}
		Predefine.GqyemNZD0v();
		Directory.CreateDirectory("log");
		SencerManager.z6xHwwyKlm();
		ActuatorManager.POJUyRy5m();
		DeviceUtilityManager.Initialize();
		TbFZOGtPvmCOORegdAb.Initialize();
		AGVMessageHelper.Initialize();
		if (Predefine.MoseQkpfFD().ShowManualBtn && !DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IForkHandleUtils>().Any())
		{
			MessageBox.Show("未配置手柄，可能无法在半自动模式下控制车辆", "警告");
		}
		BreakdownManager.bJ4QVIOVoc();
		if (LiftPerceptionFunction.LiftPerception == null)
		{
			throw new ArgumentNullException("LiftPerception");
		}
		AGV = new AutomatedGuidedVehicle();
		AGV.Snse71nuic();
		((Application)this).MainWindow = (Window)(object)new UserWindow();
		((Application)this).MainWindow.Show();
		if (MockCenter.kZCj7KQNs1())
		{
			MockCenter.EncjE5k1lp();
		}
		((Application)this).OnStartup(e);
		EBSeLCYa2j();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void EBSeLCYa2j()
	{
		string productVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion;
		LogManager.GetLogger("AGV").Info("Version：" + productVersion);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IecexPUVT8(object P_0, UnhandledExceptionEventArgs P_1)
	{
		string text;
		if (P_1.ExceptionObject is Exception)
		{
			List<Exception> list = new List<Exception>();
			StringBuilder stringBuilder = new StringBuilder();
			for (Exception ex = P_1.ExceptionObject as Exception; ex != null; ex = ex.InnerException)
			{
				list.Add(ex);
			}
			list.Reverse();
			foreach (Exception item in list)
			{
				stringBuilder.AppendLine(item.Message);
				stringBuilder.AppendLine(item.StackTrace);
				if (item is ReflectionTypeLoadException)
				{
					Exception[] loaderExceptions = (item as ReflectionTypeLoadException).LoaderExceptions;
					foreach (Exception ex2 in loaderExceptions)
					{
						stringBuilder.AppendLine(ex2.Message);
					}
				}
			}
			text = stringBuilder.ToString();
		}
		else
		{
			text = P_1.ExceptionObject.ToString();
		}
		File.AppendAllLines("AGV.err", new string[4]
		{
			DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
			P_1.IsTerminating ? "Terminating" : "Not Terminating",
			text,
			""
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool wmae0HZ5cC()
	{
		try
		{
			FhEe47qjnO = new FileStream("AGV.lock", FileMode.Create, FileAccess.Write, FileShare.None);
			return true;
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!vjDehfU0cR)
		{
			vjDehfU0cR = true;
			Uri uri = new Uri("/AGV;component/app.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[STAThread]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public static void Main()
	{
		LicenseManager.Validate(typeof(App));
		App app = new App();
		app.InitializeComponent();
		((Application)app).Run();
	}
}
