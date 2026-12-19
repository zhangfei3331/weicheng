using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using AGV.Actuator;
using AGV.UI.Controls.ListBoxItemControls;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

public class VelocitySettingControl : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass1_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnSetting_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	internal ListBox listBox;

	internal EditableNumericItemControl itemMaxForwardVelocity;

	internal EditableNumericItemControl itemMaxBackwardVelocity;

	internal EditableNumericItemControl itemMaxLiftVelocityX;

	internal EditableNumericItemControl itemMaxLiftVelocityC;

	internal EditableNumericItemControl itemMaxLiftVelocityP;

	internal EditableNumericItemControl itemMaxLiftVelocity;

	internal EditableNumericItemControl itemMaxLiftVelocityY;

	internal EditableNumericItemControl itemMaxLiftVelocityZ;

	internal Button btnSetting;

	private bool JmGl0njRof;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocitySettingControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((UserControl)this)._002Ector();
		InitializeComponent();
		if (DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this))
		{
			return;
		}
		itemMaxForwardVelocity.Max = Predefine.MoseQkpfFD().MaxForwardVelocity;
		itemMaxBackwardVelocity.Max = Predefine.MoseQkpfFD().MaxBackwardVelocity;
		itemMaxForwardVelocity.CurrentValue = Predefine.MoseQkpfFD().MaxForwardVelocity;
		itemMaxBackwardVelocity.CurrentValue = Predefine.MoseQkpfFD().MaxBackwardVelocity;
		((UIElement)itemMaxLiftVelocity).Visibility = (Visibility)2;
		if (Predefine.NH9eMEIqNh() == null)
		{
			return;
		}
		AGV.Actuator.ActuatorManager.Manager.Devices.OfType<ForkDevice>().ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice P_0) =>
		{
			switch (P_0.Function)
			{
			case ForkChannel.C:
				((UIElement)itemMaxLiftVelocityC).Visibility = (Visibility)0;
				itemMaxLiftVelocityC.Max = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
				itemMaxLiftVelocityC.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
				break;
			case ForkChannel.P:
				((UIElement)itemMaxLiftVelocityP).Visibility = (Visibility)0;
				itemMaxLiftVelocityP.Max = Predefine.NH9eMEIqNh().VelocityOfLiftP;
				itemMaxLiftVelocityP.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftP;
				break;
			case ForkChannel.X:
				((UIElement)itemMaxLiftVelocityX).Visibility = (Visibility)0;
				itemMaxLiftVelocityX.Max = Predefine.NH9eMEIqNh().VelocityOfLiftX;
				itemMaxLiftVelocityX.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftX;
				break;
			case ForkChannel.Y:
				((UIElement)itemMaxLiftVelocityY).Visibility = (Visibility)0;
				itemMaxLiftVelocityY.Max = Predefine.NH9eMEIqNh().VelocityOfLiftY;
				itemMaxLiftVelocityY.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftY;
				break;
			case ForkChannel.Z:
				((UIElement)itemMaxLiftVelocityZ).Visibility = (Visibility)0;
				itemMaxLiftVelocityZ.Max = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
				itemMaxLiftVelocityZ.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
				break;
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void q7XlXUPm01(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		new LoggerHelper().VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		Predefine.MoseQkpfFD().XnYUor9JGf(itemMaxForwardVelocity.CurrentValue);
		Predefine.MoseQkpfFD().Iq9UhV0xek(itemMaxBackwardVelocity.CurrentValue);
		Predefine.MoseQkpfFD().bPsUgCYIdP(itemMaxForwardVelocity.CurrentValue);
		if (Predefine.NH9eMEIqNh() != null)
		{
			Predefine.NH9eMEIqNh().ot8i9wabxg(itemMaxLiftVelocityZ.CurrentValue);
			Predefine.NH9eMEIqNh().phriLlKDgH(itemMaxLiftVelocityX.CurrentValue);
			Predefine.NH9eMEIqNh().xnYirmDdCn(itemMaxLiftVelocityY.CurrentValue);
			Predefine.NH9eMEIqNh().V42i4IY14M(itemMaxLiftVelocityC.CurrentValue);
			Predefine.NH9eMEIqNh().InGiYWg88C(itemMaxLiftVelocityP.CurrentValue);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xPyl60Nsev(object P_0, DragEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!JmGl0njRof)
		{
			JmGl0njRof = true;
			Uri uri = new Uri("/AGV;component/ui/controls/velocitysettingcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate YXrlLw7Ewq(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			listBox = (ListBox)target;
			break;
		case 2:
			itemMaxForwardVelocity = (EditableNumericItemControl)target;
			break;
		case 3:
			itemMaxBackwardVelocity = (EditableNumericItemControl)target;
			break;
		case 4:
			itemMaxLiftVelocityX = (EditableNumericItemControl)target;
			break;
		case 5:
			itemMaxLiftVelocityC = (EditableNumericItemControl)target;
			break;
		case 6:
			itemMaxLiftVelocityP = (EditableNumericItemControl)target;
			break;
		case 7:
			itemMaxLiftVelocity = (EditableNumericItemControl)target;
			break;
		case 8:
			itemMaxLiftVelocityY = (EditableNumericItemControl)target;
			break;
		case 9:
			itemMaxLiftVelocityZ = (EditableNumericItemControl)target;
			break;
		case 10:
			btnSetting = (Button)target;
			((ButtonBase)btnSetting).Click += new RoutedEventHandler(q7XlXUPm01);
			break;
		default:
			JmGl0njRof = true;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void PmhlxwFYjQ(ForkDevice P_0)
	{
		switch (P_0.Function)
		{
		case ForkChannel.C:
			((UIElement)itemMaxLiftVelocityC).Visibility = (Visibility)0;
			itemMaxLiftVelocityC.Max = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
			itemMaxLiftVelocityC.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
			break;
		case ForkChannel.P:
			((UIElement)itemMaxLiftVelocityP).Visibility = (Visibility)0;
			itemMaxLiftVelocityP.Max = Predefine.NH9eMEIqNh().VelocityOfLiftP;
			itemMaxLiftVelocityP.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftP;
			break;
		case ForkChannel.X:
			((UIElement)itemMaxLiftVelocityX).Visibility = (Visibility)0;
			itemMaxLiftVelocityX.Max = Predefine.NH9eMEIqNh().VelocityOfLiftX;
			itemMaxLiftVelocityX.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftX;
			break;
		case ForkChannel.Y:
			((UIElement)itemMaxLiftVelocityY).Visibility = (Visibility)0;
			itemMaxLiftVelocityY.Max = Predefine.NH9eMEIqNh().VelocityOfLiftY;
			itemMaxLiftVelocityY.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftY;
			break;
		case ForkChannel.Z:
			((UIElement)itemMaxLiftVelocityZ).Visibility = (Visibility)0;
			itemMaxLiftVelocityZ.Max = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
			itemMaxLiftVelocityZ.CurrentValue = Predefine.NH9eMEIqNh().VelocityOfLiftZ;
			break;
		}
	}
}
