using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.SencerControl;

internal class ItemsSencerFactory
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public IItemsDisplay sencer;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass15_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_1
	{
		public TextBox tb;

		public int ii;

		public _003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass15_1()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddItems_003Eb__0()
		{
			tb.Text = CS_0024_003C_003E8__locals1.sencer.Items[ii];
		}
	}

	private Grid OMAyY2hKC;

	public bool puwwuyWJg;

	private int zC4hec7n2;

	private int UBbYrnSno;

	private List<Label> jBUZDOIV9;

	private Dictionary<string, string> NwEAvBXoD;

	private Dictionary<string, string> rREqHfUQt;

	private Dictionary<Label, string> D11MiMFjG;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ItemsSencerFactory(Grid P_0)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		puwwuyWJg = true;
		jBUZDOIV9 = new List<Label>();
		NwEAvBXoD = new Dictionary<string, string>
		{
			{ "行走执行器", "行走執行器" },
			{ "货叉高度DT35", "貨叉高度DT35" },
			{ "转向执行器", "轉向執行器" },
			{ "货叉上下控制量", "貨叉上下控制量" },
			{ "陀螺仪", "陀螺儀" },
			{ "转向角度反馈", "轉向角度反饋" },
			{ "左右行走编码器", "左右行走編碼器" },
			{ "行走编码器", "行走編碼器" },
			{ "手柄转向弧度", "手柄轉向弧度" },
			{ "手柄行驶速度", "手柄行駛速度" },
			{ "手柄货叉前后", "手柄貨叉前後" },
			{ "手柄货叉左右", "手柄貨叉左右" },
			{ "手柄货叉上下", "手柄貨叉上下" },
			{ "手柄货叉俯仰", "手柄貨叉俯仰" },
			{ "返回消息编号", "返回消息編號" },
			{ "消息编号", "消息編號" },
			{ "下发序号", "下發序號" },
			{ "Basler相机", "Basler相機" },
			{ "电流", "電流" },
			{ "电压", "電壓" },
			{ "电量", "電量" },
			{ "错误码", "錯誤碼" },
			{ "上视图像", "上視圖像" },
			{ "上视编码", "上視編碼" },
			{ "上视图像编码", "上視圖像編碼" },
			{ "货叉高度传感器", "貨叉高度傳感器" }
		};
		rREqHfUQt = new Dictionary<string, string>
		{
			{ "行走执行器", "Mover" },
			{ "货叉高度DT35", "LiftHeightDT35" },
			{ "转向执行器", "Steering" },
			{ "货叉上下控制量", "Lift" },
			{ "陀螺仪", "Gyroscope" },
			{ "转向角度反馈", "IncrementalSteeringCoder" },
			{ "左右行走编码器", "HolzerCoder" },
			{ "行走编码器", "HolzerCoder" },
			{ "手柄转向弧度", "SimpleHandleSteering" },
			{ "手柄行驶速度", "HandleV" },
			{ "手柄货叉前后", "HandleFB" },
			{ "手柄货叉左右", "HandleLR" },
			{ "手柄货叉上下", "HandleUD" },
			{ "手柄货叉俯仰", "HandleAngle" },
			{ "返回消息编号", "ResponseMessageSn" },
			{ "消息编号", "MessageSn" },
			{ "下发序号", "SN" },
			{ "Basler相机", "Basler" },
			{ "电流", "Current" },
			{ "电压", "Voltage" },
			{ "电量", "Battery" },
			{ "错误码", "ErrorCode" },
			{ "上视图像", "UpImage" },
			{ "上视编码", "UpCode" },
			{ "上视图像编码", "UpID" },
			{ "货叉高度传感器", "LiftHightSensor" }
		};
		D11MiMFjG = new Dictionary<Label, string>();
		base._002Ector();
		OMAyY2hKC = P_0;
		zC4hec7n2 = 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void PLEgRcJ18(int P_0)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		zC4hec7n2 = P_0;
		while (P_0 * 2 > OMAyY2hKC.ColumnDefinitions.Count)
		{
			ColumnDefinition val = new ColumnDefinition
			{
				Width = new GridLength(0.0, (GridUnitType)0)
			};
			OMAyY2hKC.ColumnDefinitions.Add(val);
			ColumnDefinition val2 = new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			};
			OMAyY2hKC.ColumnDefinitions.Add(val2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Action mv7XcRoqm(IEnumerable<IItemsDisplay> P_0)
	{
		Action action = null;
		foreach (IItemsDisplay item in P_0.Where([MethodImpl(MethodImplOptions.NoInlining)] (IItemsDisplay item) =>
		{
			return item.DisplayEnable;
		}))
		{
			action = (Action)Delegate.Combine(action, TaLNupKXY(UBbYrnSno, item));
			UBbYrnSno++;
		}
		return action;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Action TaLNupKXY(int P_0, IItemsDisplay P_1)
	{
		uG3mIKopZ(P_0);
		yeYGGt0pG(P_0, P_1);
		return (Action)Delegate.Combine(null, PvILLZksD(P_0, P_1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uG3mIKopZ(int P_0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		while (P_0 / zC4hec7n2 + 1 > OMAyY2hKC.RowDefinitions.Count)
		{
			RowDefinition val = new RowDefinition
			{
				Height = new GridLength(0.0, (GridUnitType)0)
			};
			OMAyY2hKC.RowDefinitions.Add(val);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Mytlvb0cI(int P_0)
	{
		switch (P_0)
		{
		case 1:
			jBUZDOIV9.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
			{
				((ContentControl)val).Content = (rREqHfUQt.ContainsKey(((FrameworkElement)val).Tag.ToString()) ? rREqHfUQt[((FrameworkElement)val).Tag.ToString()] : ((FrameworkElement)val).Tag.ToString());
			});
			return;
		case 2:
			jBUZDOIV9.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
			{
				((ContentControl)val).Content = (NwEAvBXoD.ContainsKey(((FrameworkElement)val).Tag.ToString()) ? NwEAvBXoD[((FrameworkElement)val).Tag.ToString()] : ((ContentControl)val).Content.ToString());
			});
			return;
		}
		jBUZDOIV9.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
		{
			((ContentControl)val).Content = D11MiMFjG[val];
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void yeYGGt0pG(int P_0, IItemsDisplay P_1)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		int num = 20;
		if (P_0 % zC4hec7n2 == 0)
		{
			num = 0;
		}
		Label val;
		if (puwwuyWJg)
		{
			val = new Label
			{
				Content = P_1.DisplayName,
				HorizontalContentAlignment = (HorizontalAlignment)0,
				FontSize = 20.0,
				Foreground = (Brush)new SolidColorBrush(Colors.White),
				Margin = new Thickness((double)num, 0.0, 0.0, 10.0),
				Tag = P_1.DisplayName
			};
			if (!jBUZDOIV9.Contains(val))
			{
				jBUZDOIV9.Add(val);
			}
			if (!D11MiMFjG.ContainsKey(val))
			{
				D11MiMFjG.Add(val, P_1.DisplayName);
			}
		}
		else
		{
			val = new Label
			{
				Content = P_1.DisplayName,
				Tag = P_1.DisplayName
			};
			if (!jBUZDOIV9.Contains(val))
			{
				jBUZDOIV9.Add(val);
			}
			if (!D11MiMFjG.ContainsKey(val))
			{
				D11MiMFjG.Add(val, P_1.DisplayName);
			}
		}
		Grid.SetRow((UIElement)(object)val, P_0 / zC4hec7n2);
		Grid.SetColumn((UIElement)(object)val, P_0 % zC4hec7n2 * 2);
		((Panel)OMAyY2hKC).Children.Add((UIElement)(object)val);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Action PvILLZksD(int P_0, IItemsDisplay P_1)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		_003C_003Ec__DisplayClass15_0 _003C_003Ec__DisplayClass15_ = new _003C_003Ec__DisplayClass15_0();
		_003C_003Ec__DisplayClass15_.sencer = P_1;
		Action action = null;
		Grid val = new Grid();
		for (int i = 0; i < _003C_003Ec__DisplayClass15_.sencer.ItemsCount; i++)
		{
			_003C_003Ec__DisplayClass15_1 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass15_1();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = _003C_003Ec__DisplayClass15_;
			ColumnDefinition val2 = new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			};
			val.ColumnDefinitions.Add(val2);
			if (puwwuyWJg)
			{
				CS_0024_003C_003E8__locals10.tb = new TextBox
				{
					Background = null,
					Foreground = (Brush)new SolidColorBrush(Colors.White),
					BorderThickness = new Thickness(0.0, 0.0, 0.0, 2.0),
					Margin = new Thickness(10.0, 5.0, 10.0, 5.0),
					VerticalAlignment = (VerticalAlignment)1,
					FontSize = 20.0
				};
			}
			else
			{
				CS_0024_003C_003E8__locals10.tb = new TextBox();
			}
			CS_0024_003C_003E8__locals10.ii = i;
			Grid.SetColumn((UIElement)(object)CS_0024_003C_003E8__locals10.tb, CS_0024_003C_003E8__locals10.ii);
			action = (Action)Delegate.Combine(action, (Action)([MethodImpl(MethodImplOptions.NoInlining)] () =>
			{
				CS_0024_003C_003E8__locals10.tb.Text = CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.sencer.Items[CS_0024_003C_003E8__locals10.ii];
			}));
			((Panel)val).Children.Add((UIElement)(object)CS_0024_003C_003E8__locals10.tb);
		}
		Grid.SetRow((UIElement)(object)val, P_0 / zC4hec7n2);
		Grid.SetColumn((UIElement)(object)val, P_0 % zC4hec7n2 * 2 + 1);
		((Panel)OMAyY2hKC).Children.Add((UIElement)(object)val);
		return action;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void QFBPQbfRg(Label P_0)
	{
		((ContentControl)P_0).Content = (rREqHfUQt.ContainsKey(((FrameworkElement)P_0).Tag.ToString()) ? rREqHfUQt[((FrameworkElement)P_0).Tag.ToString()] : ((FrameworkElement)P_0).Tag.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void VtaKjl5wt(Label P_0)
	{
		((ContentControl)P_0).Content = (NwEAvBXoD.ContainsKey(((FrameworkElement)P_0).Tag.ToString()) ? NwEAvBXoD[((FrameworkElement)P_0).Tag.ToString()] : ((ContentControl)P_0).Content.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void F373G11As(Label P_0)
	{
		((ContentControl)P_0).Content = D11MiMFjG[P_0];
	}
}
