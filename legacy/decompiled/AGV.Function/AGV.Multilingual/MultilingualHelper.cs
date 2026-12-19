using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Multilingual;

public class MultilingualHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string requestedCulture;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDynamicSwitchingLanguage_003Eb__0(ResourceDictionary d)
		{
			return d.Source.OriginalString.Equals(requestedCulture);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public string requestedCulture;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass6_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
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
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetLanguageValueByKey_003Eb__0(ResourceDictionary d)
		{
			return d.Source.OriginalString.Equals(requestedCulture);
		}
	}

	private static MultilingualHelper yFWpFVHHN;

	public static int CurrentLanguage;

	private static List<ResourceDictionary> wTTVPYEGD;

	private static readonly Dictionary<Language, string> bmBaYadAm;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MultilingualHelper()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		yFWpFVHHN = null;
		CurrentLanguage = 0;
		wTTVPYEGD = new List<ResourceDictionary>();
		bmBaYadAm = new Dictionary<Language, string>
		{
			{
				Language.Chinese,
				"UI/ResourceDictionarys/zh-cn.xaml"
			},
			{
				Language.English,
				"UI/ResourceDictionarys/en-us.xaml"
			},
			{
				Language.TC,
				"UI/ResourceDictionarys/zh-tc.xaml"
			}
		};
		yFWpFVHHN = new MultilingualHelper();
		if (wTTVPYEGD.Count != 0)
		{
			return;
		}
		foreach (ResourceDictionary mergedDictionary in Application.Current.Resources.MergedDictionaries)
		{
			wTTVPYEGD.Add(mergedDictionary);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MultilingualHelper CreateInstance()
	{
		return yFWpFVHHN;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DynamicSwitchingLanguage(Language language)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass5_0();
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			CurrentLanguage = (int)language;
			if (bmBaYadAm.ContainsKey(language))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = bmBaYadAm[language];
			}
			ResourceDictionary item = ((IEnumerable<ResourceDictionary>)wTTVPYEGD).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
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
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass6_0();
			CurrentLanguage = language;
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			Language currentLanguage = (Language)CurrentLanguage;
			if (bmBaYadAm.ContainsKey(currentLanguage))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = bmBaYadAm[currentLanguage];
			}
			ResourceDictionary item = ((IEnumerable<ResourceDictionary>)wTTVPYEGD).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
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
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		string result = key;
		try
		{
			_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
			CS_0024_003C_003E8__locals3.requestedCulture = "UI/ResourceDictionarys/zh-cn.xaml";
			Language currentLanguage = (Language)CurrentLanguage;
			if (bmBaYadAm.ContainsKey(currentLanguage))
			{
				CS_0024_003C_003E8__locals3.requestedCulture = bmBaYadAm[currentLanguage];
			}
			ResourceDictionary val = ((IEnumerable<ResourceDictionary>)wTTVPYEGD).FirstOrDefault((Func<ResourceDictionary, bool>)([MethodImpl(MethodImplOptions.NoInlining)] (ResourceDictionary d) =>
			{
				return d.Source.OriginalString.Equals(CS_0024_003C_003E8__locals3.requestedCulture);
			}));
			foreach (object key2 in val.Keys)
			{
				if (key2.ToString() == key)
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
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
