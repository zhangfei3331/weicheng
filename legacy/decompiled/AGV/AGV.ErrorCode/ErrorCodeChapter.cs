using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Breakdowns;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;

namespace AGV.ErrorCode;

public class ErrorCodeChapter
{
	[XmlAttribute]
	public ModuleCode ModuleCode;

	[XmlElement(ElementName = "ErrorCodeItem")]
	public List<ErrorCodeItem> ErrorCodeItems;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IBreakdown LookUp(int error_code)
	{
		foreach (ErrorCodeItem errorCodeItem in ErrorCodeItems)
		{
			if (errorCodeItem.Code == error_code)
			{
				return errorCodeItem.CreateBreakdown();
			}
		}
		return CreateUnknowBreakdown("", error_code);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookUpInfo(int error_code)
	{
		foreach (ErrorCodeItem errorCodeItem in ErrorCodeItems)
		{
			if (errorCodeItem.Code == error_code)
			{
				return errorCodeItem.Information;
			}
		}
		return "未定义的错误码:" + Convert.ToString(error_code, 16);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IBreakdown LookUp(string name)
	{
		foreach (ErrorCodeItem errorCodeItem in ErrorCodeItems)
		{
			if (errorCodeItem.Name == name)
			{
				return errorCodeItem.CreateBreakdown();
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IBreakdown CreateUnknowBreakdown(string name, int errorcode)
	{
		return new Breakdown(errorcode, syZerytofnxIMotwmWY.STamAlNruF(errorcode), "未定义的错误码:" + Convert.ToString(errorcode, 16) + " " + name);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ErrorCodeChapter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ErrorCodeItems = new List<ErrorCodeItem>();
		base._002Ector();
	}
}
