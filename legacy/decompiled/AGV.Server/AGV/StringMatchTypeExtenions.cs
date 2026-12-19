using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AGV;

public static class StringMatchTypeExtenions
{
	private static readonly Regex TimeRegex = new Regex("\\d{14}");

	private static readonly Regex NowRegex = new Regex("[{]now([+-]\\d+)?[}]");

	public static bool IsMatch(this string source, string value, StringMatchType stringMatchType)
	{
		switch (stringMatchType)
		{
		case StringMatchType.Equals:
			return source == value;
		case StringMatchType.StartsWith:
			return source.StartsWith(value);
		case StringMatchType.EndsWith:
			return source.EndsWith(value);
		case StringMatchType.BiggerThan:
			return source.CompareTo(value) > 0;
		case StringMatchType.SmallerThan:
			return source.CompareTo(value) < 0;
		case StringMatchType.NumericBiggerThan:
		{
			double result3;
			double result4;
			return double.TryParse(source, out result3) && double.TryParse(value, out result4) && result3 > result4;
		}
		case StringMatchType.NumericSmallerThan:
		{
			double result;
			double result2;
			return double.TryParse(source, out result) && double.TryParse(value, out result2) && result < result2;
		}
		case StringMatchType.Regex:
			return Regex.IsMatch(source, value);
		case StringMatchType.SplitBySemicolon:
		case StringMatchType.IncludingSplitBySemicolon:
			return GetSplits(source, ';').Contains(value);
		case StringMatchType.SplitByComma:
		case StringMatchType.IncludingSplitByComma:
			return GetSplits(source, ',').Contains(value);
		case StringMatchType.IncludedSplitBySemicolon:
			return GetSplits(value, ';').Contains(source);
		case StringMatchType.IncludedSplitByComma:
			return GetSplits(value, ',').Contains(source);
		case StringMatchType.EarlyThan:
		{
			DateTime time3;
			DateTime time4;
			return TryGetTime(source, out time3) && TryGetTime(value, out time4) && time3 < time4;
		}
		case StringMatchType.LaterThan:
		{
			DateTime time;
			DateTime time2;
			return TryGetTime(source, out time) && TryGetTime(value, out time2) && time > time2;
		}
		default:
			return false;
		}
	}

	private static bool TryGetTime(string value, out DateTime time)
	{
		if (TimeRegex.IsMatch(value))
		{
			if (DateTime.TryParseExact(value, "yyyyMMddHHmmss", null, DateTimeStyles.None, out time))
			{
				return true;
			}
			return false;
		}
		if (NowRegex.IsMatch(value))
		{
			Match match = NowRegex.Match(value);
			if (match.Groups[1].Value.Length == 0)
			{
				time = DateTime.Now;
				return true;
			}
			time = DateTime.Now.AddSeconds(int.Parse(match.Groups[1].Value));
			return true;
		}
		time = DateTime.MinValue;
		return false;
	}

	internal static IEnumerable<string> GetSplits(string source, char spliter)
	{
		if (source == null)
		{
			yield break;
		}
		StringBuilder result = new StringBuilder();
		foreach (char item in source)
		{
			if (item == spliter)
			{
				if (result.Length > 0)
				{
					yield return result.ToString();
					result = new StringBuilder();
				}
			}
			else
			{
				result.Append(item);
			}
		}
		if (result.Length > 0)
		{
			yield return result.ToString();
		}
	}
}
