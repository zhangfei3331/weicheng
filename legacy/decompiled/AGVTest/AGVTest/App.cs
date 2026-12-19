using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using AGV.Data;
using log4net.Config;

namespace AGVTest;

public class App : Application
{
	private bool EauYfqiHR;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnStartup(StartupEventArgs e)
	{
		XmlConfigurator.Configure(new FileInfo(Configurable.SearchConfigFile("AGV.log.config")));
		AppDomain.CurrentDomain.UnhandledException += LBbM18YnK;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LBbM18YnK(object P_0, UnhandledExceptionEventArgs P_1)
	{
		File.AppendAllText("AgvTest.err", P_1.ExceptionObject.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!EauYfqiHR)
		{
			EauYfqiHR = true;
			((Application)this).StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
			Uri uri = new Uri("/AGVTest;component/app.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[STAThread]
	[DebuggerNonUserCode]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		((Application)app).Run();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public App()
	{
		((Application)this)._002Ector();
	}
}
