using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using ExdH0YjEWlhtWMuY6m;

namespace AGV.i18n;

public class MultilingualHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string requestedCulture;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDynamicSwitchingLanguage_003Eb__0(ResourceDictionary d)
		{
			return d.Source.OriginalString.Equals(requestedCulture);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public string requestedCulture;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass7_0()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDynamicSwitchingLanguage_003Eb__0(ResourceDictionary d)
		{
			return d.Source.OriginalString.Equals(requestedCulture);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public string requestedCulture;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass8_0()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetLanguageValueByKey_003Eb__0(ResourceDictionary d)
		{
			return d.Source.OriginalString.Equals(requestedCulture);
		}
	}

	private static MultilingualHelper gwbtuA5qXp;

	public static int CurrentLanguage;

	private static List<ResourceDictionary> A7Etnwwv4M;

	private Dictionary<Language, string> aG6tHdf9jt;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MultilingualHelper()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		gwbtuA5qXp = null;
		CurrentLanguage = 0;
		A7Etnwwv4M = new List<ResourceDictionary>();
		gwbtuA5qXp = new MultilingualHelper();
		if (A7Etnwwv4M.Count != 0)
		{
			return;
		}
		foreach (ResourceDictionary mergedDictionary in Application.Current.Resources.MergedDictionaries)
		{
			A7Etnwwv4M.Add(mergedDictionary);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MultilingualHelper CreateInstance()
	{
		return gwbtuA5qXp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DynamicSwitchingLanguage(Language language)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass5_0();
			CurrentLanguage = (int)language;
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			if (aG6tHdf9jt.ContainsKey(language))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = aG6tHdf9jt[language];
			}
			ResourceDictionary item = ((IEnumerable<ResourceDictionary>)A7Etnwwv4M).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
			{
				return d.Source.OriginalString.Equals(CS_0024_003C_003E8__locals3.requestedCulture);
			}));
			Application.Current.Resources.MergedDictionaries.Remove(item);
			Application.Current.Resources.MergedDictionaries.Add(item);
		}
		catch (Exception ex)
		{
			MessageBox.Show($"多语言切换异常：{ex.Message}");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DynamicSwitchingLanguage(int language)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
			CurrentLanguage = language;
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			if (aG6tHdf9jt.ContainsKey((Language)language))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = aG6tHdf9jt[(Language)language];
			}
			ResourceDictionary item = ((IEnumerable<ResourceDictionary>)A7Etnwwv4M).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
			{
				return d.Source.OriginalString.Equals(CS_0024_003C_003E8__locals3.requestedCulture);
			}));
			Application.Current.Resources.MergedDictionaries.Remove(item);
			Application.Current.Resources.MergedDictionaries.Add(item);
		}
		catch (Exception ex)
		{
			MessageBox.Show($"多语言切换异常：{ex.Message}");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetLanguageValueByKey(string key)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		string result = key;
		try
		{
			_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass8_0();
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			if (aG6tHdf9jt.ContainsKey((Language)CurrentLanguage))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = aG6tHdf9jt[(Language)CurrentLanguage];
			}
			ResourceDictionary val = ((IEnumerable<ResourceDictionary>)A7Etnwwv4M).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
			{
				return d.Source.OriginalString.Equals(CS_0024_003C_003E8__locals3.requestedCulture);
			}));
			foreach (object key2 in val.Keys)
			{
				if (key2.ToString().ToLower() == key.ToLower())
				{
					result = val[(object)key2.ToString()].ToString();
					break;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show($"根据Key获取资源文件值异常：{ex.Message}");
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MultilingualHelper()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		aG6tHdf9jt = new Dictionary<Language, string>
		{
			{
				Language.Chinese,
				"UI/ResourceDictionarys/zh-cn.xaml"
			},
			{
				Language.TC,
				"UI/ResourceDictionarys/zh-tc.xaml"
			},
			{
				Language.English,
				"UI/ResourceDictionarys/en-us.xaml"
			}
		};
		base._002Ector();
	}
}
