using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using AGV.RunStatus;
using AGV.Task;
using AGV.UI.Controls.ListBoxItemControls;
using Microsoft.Win32;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.UI.Controls;

public class TaskControl : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnList_Click_003Eb__0()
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass6_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnPageUp_Click_003Eb__0()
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass7_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnPageDown_Click_003Eb__0()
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

	private DispatcherTimer BIrl2BSdPC;

	private LoggerHelper aI0lPExVr1;

	internal ListBox listBox;

	internal StringItemControl itemPosture;

	internal StringItemControl itemArmPosture;

	internal Button btnList;

	internal ScrollViewer svPathDetail;

	internal TextBlock txtPathDetail;

	internal DockPanel panelPageUpDown;

	internal Button btnPageUp;

	internal Button btnPageDown;

	private bool R7Pl974v2F;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		BIrl2BSdPC = new DispatcherTimer();
		aI0lPExVr1 = new LoggerHelper();
		((UserControl)this)._002Ector();
		InitializeComponent();
		if (!DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this))
		{
			BIrl2BSdPC.Interval = TimeSpan.FromSeconds(0.1);
			BIrl2BSdPC.Tick += caplkgsWKZ;
			BIrl2BSdPC.Start();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void caplkgsWKZ(object P_0, EventArgs P_1)
	{
		itemPosture.ValueString = App.AGV.kpDb49tlZJ().Posture.ToString();
		itemArmPosture.ValueString = App.AGV.kpDb49tlZJ().ArmPosture.ToString();
		OJ7UTQAdFESyZ2y2uSi oJ7UTQAdFESyZ2y2uSi = App.AGV.UeHb8KbKyi() as OJ7UTQAdFESyZ2y2uSi;
		if (oJ7UTQAdFESyZ2y2uSi == null)
		{
			oJ7UTQAdFESyZ2y2uSi = App.AGV.MJWbihxvDx() as OJ7UTQAdFESyZ2y2uSi;
		}
		if (oJ7UTQAdFESyZ2y2uSi != null)
		{
			if (oJ7UTQAdFESyZ2y2uSi.Path != null)
			{
				txtPathDetail.Text = oJ7UTQAdFESyZ2y2uSi.Path.ToString();
			}
			else
			{
				txtPathDetail.Text = "";
			}
			if (svPathDetail.ExtentHeight > svPathDetail.ViewportHeight)
			{
				((UIElement)panelPageUpDown).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)panelPageUpDown).Visibility = (Visibility)2;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool LoadTasks(string taskFile)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		List<z3BhX8A7cWWMh32cd5Y> list = new List<z3BhX8A7cWWMh32cd5Y>();
		try
		{
			foreach (z3BhX8A7cWWMh32cd5Y item in TaskFactory.bN79wk2fBf(File.ReadAllText(taskFile)))
			{
				if (item == null)
				{
					return false;
				}
				list.Add(item);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "任务创建失败");
			return false;
		}
		foreach (z3BhX8A7cWWMh32cd5Y item2 in list)
		{
			RunStatusCenter.Center.BvEarJck7S(item2);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Ggblq81eM4(object P_0, RoutedEventArgs P_1)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		aI0lPExVr1.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val2 = (Button)((obj is Button) ? obj : null);
			return (val2 != null) ? ((ContentControl)val2).Content.ToString() : "";
		});
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).CheckFileExists = true;
		((FileDialog)val).Filter = "*.tkl|*.tkl";
		if (((CommonDialog)val).ShowDialog() == true)
		{
			LoadTasks(((FileDialog)val).FileName);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LZDllDSAB4(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		aI0lPExVr1.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		svPathDetail.PageUp();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TGHl54BJBt(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		aI0lPExVr1.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		svPathDetail.PageDown();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!R7Pl974v2F)
		{
			R7Pl974v2F = true;
			Uri uri = new Uri("/AGV;component/ui/controls/taskcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate oZ8lJlAJy1(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			listBox = (ListBox)target;
			break;
		case 2:
			itemPosture = (StringItemControl)target;
			break;
		case 3:
			itemArmPosture = (StringItemControl)target;
			break;
		case 4:
			btnList = (Button)target;
			((ButtonBase)btnList).Click += new RoutedEventHandler(Ggblq81eM4);
			break;
		case 5:
			svPathDetail = (ScrollViewer)target;
			break;
		case 6:
			txtPathDetail = (TextBlock)target;
			break;
		case 7:
			panelPageUpDown = (DockPanel)target;
			break;
		case 8:
			btnPageUp = (Button)target;
			((ButtonBase)btnPageUp).Click += new RoutedEventHandler(LZDllDSAB4);
			break;
		case 9:
			btnPageDown = (Button)target;
			((ButtonBase)btnPageDown).Click += new RoutedEventHandler(TGHl54BJBt);
			break;
		default:
			R7Pl974v2F = true;
			break;
		}
	}
}
