using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using AGV.Multilingual;
using AGV.UI.Controls.ListBoxItemControls;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.UI.Controls;

public class StatusControl : UserControl, IComponentConnector
{
	private DispatcherTimer zpUl37rojB;

	internal NumericItemControl itemSteeringAngle;

	internal NumericItemControl itemVelocity;

	internal StringItemControl itemLaserChannel;

	internal StringItemControl itemVelocityLimit;

	internal StringItemControl itemVelocityReason;

	internal StringItemControl itemPalletPosture;

	internal StringItemControl itemRearLaserChannel;

	private bool tWDlOAO3yT;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StatusControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		zpUl37rojB = new DispatcherTimer();
		((UserControl)this)._002Ector();
		InitializeComponent();
		if (!DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this))
		{
			zpUl37rojB.Interval = TimeSpan.FromSeconds(0.1);
			zpUl37rojB.Tick += t36lBKO998;
			zpUl37rojB.Start();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void t36lBKO998(object P_0, EventArgs P_1)
	{
		Ijjlwvl3SP();
		LogManager.GetLogger("Laser").Info(App.AGV.KCDbYm0r8u().X4BHXlvdQW());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Ijjlwvl3SP()
	{
		itemSteeringAngle.CurrentValue = App.AGV.kpDb49tlZJ().SteeringAngle;
		itemVelocity.CurrentValue = Math.Abs(App.AGV.kpDb49tlZJ().Velocity);
		itemPalletPosture.ValueString = App.AGV.kpDb49tlZJ().PalletPosture.ToString();
		itemLaserChannel.ValueString = App.AGV.KCDbYm0r8u().X4BHXlvdQW();
		itemRearLaserChannel.ValueString = App.AGV.gXsba3nkvJ().Wc0t5vrXZR();
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		if (App.AGV.eiMbbiUOyH() == 2.5)
		{
			itemVelocityLimit.ValueString = 2.5.ToString();
			itemVelocityReason.ValueString = multilingualHelper.GetLanguageValueByKey("无限速");
		}
		else
		{
			itemVelocityLimit.ValueString = App.AGV.eiMbbiUOyH().ToString("F3");
			itemVelocityReason.ValueString = multilingualHelper.GetLanguageValueByKey(App.AGV.D0tbBhStQb().PdlHs280nV());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!tWDlOAO3yT)
		{
			tWDlOAO3yT = true;
			Uri uri = new Uri("/AGV;component/ui/controls/statuscontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate Cs0ly7gas4(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			itemSteeringAngle = (NumericItemControl)target;
			break;
		case 2:
			itemVelocity = (NumericItemControl)target;
			break;
		case 3:
			itemLaserChannel = (StringItemControl)target;
			break;
		case 4:
			itemVelocityLimit = (StringItemControl)target;
			break;
		case 5:
			itemVelocityReason = (StringItemControl)target;
			break;
		case 6:
			itemPalletPosture = (StringItemControl)target;
			break;
		case 7:
			itemRearLaserChannel = (StringItemControl)target;
			break;
		default:
			tWDlOAO3yT = true;
			break;
		}
	}
}
