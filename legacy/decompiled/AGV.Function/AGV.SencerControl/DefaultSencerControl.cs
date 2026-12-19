using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using AGV.Actuator;
using AGV.Function.SencerControl;
using AGV.Sensor;
using AGV.ViewModel;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.SencerControl;

public class DefaultSencerControl : UserControl, ISencerControl, IComponentConnector
{
	private Action Hm2dJarXv;

	public bool AGV;

	public string Test;

	private ItemsSencerFactory QuyTBMHwP;

	private BitsSencerFactory lhtDnaAgX;

	internal Grid gdDataSencer;

	internal CheckBox test;

	private bool yn4SaBfaT;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultSencerControl(bool agv = true)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		Test = "test";
		((UserControl)this)._002Ector();
		InitializeComponent();
		IoViewModel ioViewModel = (IoViewModel)(((FrameworkElement)this).DataContext = new IoViewModel());
		AGV = agv;
		ioViewModel.HasLiftZ = agv;
		Hm2dJarXv = (Action)Delegate.Combine(Hm2dJarXv, (Action)([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
		}));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetLanguage(int language)
	{
		QuyTBMHwP?.Mytlvb0cI(language);
		lhtDnaAgX?.uE0sqtjAi(language);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RKP22R6aF(object P_0, RoutedEventArgs P_1)
	{
		QuyTBMHwP = new ItemsSencerFactory(gdDataSencer);
		QuyTBMHwP.PLEgRcJ18(2);
		List<IItemsDisplay> list = new List<IItemsDisplay>();
		QuyTBMHwP.puwwuyWJg = AGV;
		list.AddRange(SencerManager.Manager.Devices.OfType<IItemsDisplay>());
		list.AddRange(ActuatorManager.Manager.Devices.OfType<IItemsDisplay>());
		Hm2dJarXv = (Action)Delegate.Combine(Hm2dJarXv, QuyTBMHwP.mv7XcRoqm(list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh()
	{
		Hm2dJarXv();
		(((FrameworkElement)this).DataContext as IoViewModel)?.JNyRDuamx();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!yn4SaBfaT)
		{
			yn4SaBfaT = true;
			Uri uri = new Uri("/AGV.Function;component/sencercontrol/defaultsencercontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((FrameworkElement)(Grid)target).Loaded += new RoutedEventHandler(RKP22R6aF);
			break;
		case 2:
			gdDataSencer = (Grid)target;
			break;
		case 3:
			test = (CheckBox)target;
			break;
		default:
			yn4SaBfaT = true;
			break;
		}
	}
}
