using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

public class SensorControl : UserControl, IComponentConnector
{
	internal ScrollViewer scrollViewerSensorSettings;

	internal Grid testGrid;

	internal Grid gridSensors;

	private bool mgtqbkfTXU;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SensorControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!mgtqbkfTXU)
		{
			mgtqbkfTXU = true;
			Uri uri = new Uri("/AGV;component/ui/controls/sensorcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate IFNqeaWspu(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			scrollViewerSensorSettings = (ScrollViewer)target;
			break;
		case 2:
			testGrid = (Grid)target;
			break;
		case 3:
			gridSensors = (Grid)target;
			break;
		default:
			mgtqbkfTXU = true;
			break;
		}
	}
}
