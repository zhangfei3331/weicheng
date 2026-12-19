using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class AddAGVModelLaserRegion : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public ushort regionID;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass7_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetRegionFromCurrentListString_003Eb__0(AGVModelLaserRegion o)
		{
			return o.ObjectId == regionID;
		}
	}

	private AGVModel GALbxS8uc8;

	public bool IsDelete;

	internal ComboBox drawmode;

	internal TextBlock textBlock1;

	internal TextBlock textBlock2;

	internal TextBlock textBlock3;

	internal TextBlock textAGV;

	internal TextBox txtAGVmodelLaserRegionId;

	internal TextBox txtAGVmodelLaserRegionName;

	internal TextBox txtAGVmodelLaserRegionPtArray;

	internal Button btnAGVmodelAdd;

	internal Button btnAGVmodelCancel;

	internal TextBlock textBlock4;

	internal TextBox txtstartpoint;

	internal TextBlock textBlock;

	internal ComboBox currentlist;

	internal Button deleteregion;

	internal CheckBox UseInRunSpace;

	internal CheckBox UseInCrash;

	private bool zKrbMtO61C;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AddAGVModelLaserRegion(AGVModel agv)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
		((Selector)drawmode).SelectedIndex = 0;
		foreach (AGVModelLaserRegion item in agv.LaserRegion)
		{
			((ItemsControl)currentlist).Items.Add((object)(item.Name + "(ID:" + item.ObjectId + ")"));
		}
		if (agv.LaserRegion.Any())
		{
			txtAGVmodelLaserRegionId.Text = (agv.LaserRegion.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVModelLaserRegion o) =>
			{
				return o.ObjectId;
			}).Last().ObjectId + 1).ToString();
		}
		GALbxS8uc8 = agv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void i5Sbdi65u7(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void D72bBJYkqO(object P_0, RoutedEventArgs P_1)
	{
		((Window)this).DialogResult = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WaLblfVdiW(object P_0, SelectionChangedEventArgs P_1)
	{
		((UIElement)txtAGVmodelLaserRegionId).IsEnabled = true;
		((UIElement)txtAGVmodelLaserRegionPtArray).IsEnabled = true;
		((UIElement)txtAGVmodelLaserRegionName).IsEnabled = true;
		((UIElement)txtstartpoint).IsEnabled = true;
		switch (((Selector)drawmode).SelectedIndex)
		{
		case 0:
			textAGV.Text = "坐标点";
			((UIElement)textBlock4).Visibility = (Visibility)1;
			((UIElement)txtstartpoint).Visibility = (Visibility)1;
			break;
		case 1:
			textAGV.Text = "边长、角度";
			((UIElement)textBlock4).Visibility = (Visibility)0;
			((UIElement)txtstartpoint).Visibility = (Visibility)0;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LLubykMt8d(object P_0, KeyEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)P_1.Key == 6)
		{
			((Window)this).DialogResult = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModelLaserRegion GetRegionFromCurrentListString()
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass7_0();
		string text = ((Selector)currentlist).SelectedItem.ToString();
		int num = text.IndexOf(':');
		CS_0024_003C_003E8__locals2.regionID = Convert.ToUInt16(text.Substring(num + 1).Replace(")", ""));
		return GALbxS8uc8.LaserRegion.Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVModelLaserRegion o) =>
		{
			return o.ObjectId == CS_0024_003C_003E8__locals2.regionID;
		}).First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MV1bFQl3e7(object P_0, SelectionChangedEventArgs P_1)
	{
		if (((Selector)currentlist).SelectedIndex <= 0)
		{
			return;
		}
		AGVModelLaserRegion regionFromCurrentListString = GetRegionFromCurrentListString();
		txtAGVmodelLaserRegionId.Text = regionFromCurrentListString.ObjectId.ToString();
		txtAGVmodelLaserRegionName.Text = regionFromCurrentListString.Name;
		if (regionFromCurrentListString.IsRunSpace)
		{
			((ToggleButton)UseInRunSpace).IsChecked = true;
		}
		else
		{
			((ToggleButton)UseInRunSpace).IsChecked = false;
		}
		if (regionFromCurrentListString.IsTouchDetect)
		{
			((ToggleButton)UseInCrash).IsChecked = true;
		}
		else
		{
			((ToggleButton)UseInCrash).IsChecked = false;
		}
		string text = "";
		foreach (MapPoint point in regionFromCurrentListString.Points)
		{
			text = text + point.ToString() + "\r\n";
		}
		txtAGVmodelLaserRegionPtArray.Text = text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Tc5bNNC0n0(object P_0, RoutedEventArgs P_1)
	{
		IsDelete = true;
		((Window)this).DialogResult = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!zKrbMtO61C)
		{
			zKrbMtO61C = true;
			Uri uri = new Uri("/AGVMap;component/window/addagvmodellaserregion.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(AddAGVModelLaserRegion)target).KeyDown += new KeyEventHandler(LLubykMt8d);
			break;
		case 2:
			drawmode = (ComboBox)target;
			((Selector)drawmode).SelectionChanged += new SelectionChangedEventHandler(WaLblfVdiW);
			break;
		case 3:
			textBlock1 = (TextBlock)target;
			break;
		case 4:
			textBlock2 = (TextBlock)target;
			break;
		case 5:
			textBlock3 = (TextBlock)target;
			break;
		case 6:
			textAGV = (TextBlock)target;
			break;
		case 7:
			txtAGVmodelLaserRegionId = (TextBox)target;
			break;
		case 8:
			txtAGVmodelLaserRegionName = (TextBox)target;
			break;
		case 9:
			txtAGVmodelLaserRegionPtArray = (TextBox)target;
			break;
		case 10:
			btnAGVmodelAdd = (Button)target;
			((ButtonBase)btnAGVmodelAdd).Click += new RoutedEventHandler(i5Sbdi65u7);
			break;
		case 11:
			btnAGVmodelCancel = (Button)target;
			((ButtonBase)btnAGVmodelCancel).Click += new RoutedEventHandler(D72bBJYkqO);
			break;
		case 12:
			textBlock4 = (TextBlock)target;
			break;
		case 13:
			txtstartpoint = (TextBox)target;
			break;
		case 14:
			textBlock = (TextBlock)target;
			break;
		case 15:
			currentlist = (ComboBox)target;
			((Selector)currentlist).SelectionChanged += new SelectionChangedEventHandler(MV1bFQl3e7);
			break;
		case 16:
			deleteregion = (Button)target;
			((ButtonBase)deleteregion).Click += new RoutedEventHandler(Tc5bNNC0n0);
			break;
		case 17:
			UseInRunSpace = (CheckBox)target;
			break;
		case 18:
			UseInCrash = (CheckBox)target;
			break;
		default:
			zKrbMtO61C = true;
			break;
		}
	}
}
