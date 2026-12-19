using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using AGV.Actuator;
using AGV.i18n;
using ExdH0YjEWlhtWMuY6m;

namespace AGVTest.OutputControl;

internal class BitActuatorFactory
{
	private Grid EnYMetuUDV;

	private int LeAMjjFbmZ;

	private Dictionary<CheckBox, string> U9eMuSAXls;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BitActuatorFactory(Grid P_0)
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		LeAMjjFbmZ = 4;
		U9eMuSAXls = new Dictionary<CheckBox, string>();
		base._002Ector();
		EnYMetuUDV = P_0;
		YbZMRZ3CYA(4);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void YbZMRZ3CYA(int P_0)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (P_0 > 0)
		{
			LeAMjjFbmZ = P_0;
		}
		EnYMetuUDV.ColumnDefinitions.Clear();
		for (int i = 0; i < LeAMjjFbmZ; i++)
		{
			EnYMetuUDV.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Dictionary<CheckBox, OutputType> p9pMdRWMUw(IEnumerable<IBitActuator> P_0)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		Dictionary<CheckBox, OutputType> dictionary = new Dictionary<CheckBox, OutputType>();
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		int num = 0;
		foreach (IBitActuator item in P_0)
		{
			PropertyInfo[] properties = item.OutputSwitchValue.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if ((int)propertyInfo.GetValue(item.OutputSwitchValue, null) >= 0 && Enum.TryParse<OutputType>(propertyInfo.Name, out var result))
				{
					if (num % LeAMjjFbmZ == 0)
					{
						EnYMetuUDV.RowDefinitions.Add(new RowDefinition
						{
							Height = new GridLength((double)(num / LeAMjjFbmZ), (GridUnitType)0)
						});
					}
					CheckBox val = new CheckBox
					{
						Content = multilingualHelper.GetLanguageValueByKey(propertyInfo.Name)
					};
					if (!U9eMuSAXls.ContainsKey(val))
					{
						U9eMuSAXls.Add(val, propertyInfo.Name);
					}
					Grid.SetRow((UIElement)(object)val, num / LeAMjjFbmZ);
					Grid.SetColumn((UIElement)(object)val, num % LeAMjjFbmZ);
					((Panel)EnYMetuUDV).Children.Add((UIElement)(object)val);
					dictionary.Add(val, result);
					num++;
				}
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void jTHMbR5Hfo()
	{
		foreach (KeyValuePair<CheckBox, string> u9eMuSAXl in U9eMuSAXls)
		{
			((ContentControl)u9eMuSAXl.Key).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey(u9eMuSAXl.Value);
		}
	}
}
