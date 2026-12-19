using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using AGV.Actuator;
using AGV.i18n;
using ExdH0YjEWlhtWMuY6m;

namespace AGVTest.OutputControl;

internal class ItemsActuatorFactory
{
	private Grid uJyYIfQIlb;

	private List<Label> xUbYvKLQjB;

	private Dictionary<string, string> y4jY3g6lp4;

	private Dictionary<string, string> WlxYrx8MAD;

	private Dictionary<Label, string> KvRYmgrRMP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ItemsActuatorFactory(Grid P_0)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		xUbYvKLQjB = new List<Label>();
		y4jY3g6lp4 = new Dictionary<string, string>
		{
			{ "行走执行器", "Mover" },
			{ "转向执行器", "Steering" },
			{ "货叉上下控制量", "Lift" }
		};
		WlxYrx8MAD = new Dictionary<string, string>
		{
			{ "行走执行器", "行走執行器" },
			{ "转向执行器", "轉向執行器" },
			{ "货叉上下控制量", "貨叉上下控制量" }
		};
		KvRYmgrRMP = new Dictionary<Label, string>();
		base._002Ector();
		uJyYIfQIlb = P_0;
		uJyYIfQIlb.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0, (GridUnitType)0)
		});
		uJyYIfQIlb.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		uJyYIfQIlb.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(100.0)
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Dictionary<Slider, IItemDevice> bskMBEnEyW(IEnumerable<IItemDevice> P_0)
	{
		int num = 0;
		Dictionary<Slider, IItemDevice> dictionary = new Dictionary<Slider, IItemDevice>();
		foreach (IItemDevice item in P_0.Where([MethodImpl(MethodImplOptions.NoInlining)] (IItemDevice item) =>
		{
			return item.DisplayEnable;
		}))
		{
			KeyValuePair<Slider, IItemDevice> keyValuePair = PZMMz8tMFn(num, item);
			dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			num++;
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private KeyValuePair<Slider, IItemDevice> PZMMz8tMFn(int P_0, IItemDevice P_1)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		uJyYIfQIlb.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(0.0, (GridUnitType)0)
		});
		h0YYMPqsTD(P_0, P_1);
		return rPGYKHiy1x(P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private KeyValuePair<Slider, IItemDevice> rPGYKHiy1x(int P_0, IItemDevice P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		TextBox val = new TextBox
		{
			Text = P_1.DefaultControl.ToString(),
			IsReadOnly = true
		};
		Slider val2 = new Slider
		{
			Maximum = P_1.MaxControl,
			Minimum = P_1.MinControl,
			Value = P_1.DefaultControl,
			Interval = 1,
			SmallChange = 1.0,
			IsSnapToTickEnabled = true
		};
		Binding val3 = new Binding();
		val3.Source = val;
		val3.Path = new PropertyPath("Text", new object[0]);
		((FrameworkElement)val2).SetBinding(RangeBase.ValueProperty, (BindingBase)(object)val3);
		Grid.SetRow((UIElement)(object)val2, P_0);
		Grid.SetColumn((UIElement)(object)val2, 1);
		((Panel)uJyYIfQIlb).Children.Add((UIElement)(object)val2);
		Grid.SetRow((UIElement)(object)val, P_0);
		Grid.SetColumn((UIElement)(object)val, 2);
		((Panel)uJyYIfQIlb).Children.Add((UIElement)(object)val);
		return new KeyValuePair<Slider, IItemDevice>(val2, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void h0YYMPqsTD(int P_0, IItemDevice P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		Label val = new Label
		{
			Content = P_1.DisplayName
		};
		xUbYvKLQjB.Add(val);
		KvRYmgrRMP.Add(val, P_1.DisplayName);
		Grid.SetRow((UIElement)(object)val, P_0);
		Grid.SetColumn((UIElement)(object)val, 0);
		((Panel)uJyYIfQIlb).Children.Add((UIElement)(object)val);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void sFiYYMUJbt(Language P_0)
	{
		switch (P_0)
		{
		case Language.Chinese:
			xUbYvKLQjB.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
			{
				((ContentControl)val).Content = KvRYmgrRMP[val];
			});
			return;
		case Language.English:
			xUbYvKLQjB.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
			{
				((ContentControl)val).Content = (y4jY3g6lp4.ContainsKey(((ContentControl)val).Content.ToString()) ? y4jY3g6lp4[((ContentControl)val).Content.ToString()] : ((ContentControl)val).Content);
			});
			return;
		case Language.TC:
			xUbYvKLQjB.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
			{
				((ContentControl)val).Content = (WlxYrx8MAD.ContainsKey(((ContentControl)val).Content.ToString()) ? y4jY3g6lp4[((ContentControl)val).Content.ToString()] : ((ContentControl)val).Content);
			});
			return;
		}
		xUbYvKLQjB.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (Label val) =>
		{
			((ContentControl)val).Content = KvRYmgrRMP[val];
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void fwTYtxEcbw(Label P_0)
	{
		((ContentControl)P_0).Content = KvRYmgrRMP[P_0];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void fZuY2TrTjp(Label P_0)
	{
		((ContentControl)P_0).Content = (y4jY3g6lp4.ContainsKey(((ContentControl)P_0).Content.ToString()) ? y4jY3g6lp4[((ContentControl)P_0).Content.ToString()] : ((ContentControl)P_0).Content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void VIBY8WKK6C(Label P_0)
	{
		((ContentControl)P_0).Content = (WlxYrx8MAD.ContainsKey(((ContentControl)P_0).Content.ToString()) ? y4jY3g6lp4[((ContentControl)P_0).Content.ToString()] : ((ContentControl)P_0).Content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void oRjYydS3u6(Label P_0)
	{
		((ContentControl)P_0).Content = KvRYmgrRMP[P_0];
	}
}
