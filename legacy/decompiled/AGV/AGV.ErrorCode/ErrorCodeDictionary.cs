using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Breakdowns;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;

namespace AGV.ErrorCode;

public class ErrorCodeDictionary
{
	[XmlElement(ElementName = "Module")]
	public List<ErrorCodeChapter> Modules;

	private static readonly string qxomTdauWo;

	private static ErrorCodeDictionary MwgmUu5RL5;

	public static ErrorCodeDictionary Dictionary
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (MwgmUu5RL5 == null)
			{
				MwgmUu5RL5 = new ErrorCodeDictionary();
				MwgmUu5RL5.Init();
			}
			return MwgmUu5RL5;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ErrorCodeDictionary()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Modules = new List<ErrorCodeChapter>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Init()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		try
		{
			MwgmUu5RL5 = (ErrorCodeDictionary)XmlUtility.MSxHEX1eKj(new XmlSerializer(typeof(ErrorCodeDictionary)), qxomTdauWo);
		}
		catch (Exception ex)
		{
			throw new ArgumentNullException(ex.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookUpInfo(int error_code)
	{
		foreach (ErrorCodeChapter module in Modules)
		{
			if (module.ModuleCode == syZerytofnxIMotwmWY.pvqm8I6Wje(error_code))
			{
				return module.LookUpInfo(error_code);
			}
		}
		return "未定义的错误码:" + Convert.ToString(error_code, 16);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IBreakdown LookUp(int error_code)
	{
		if (error_code < 16777216)
		{
			return null;
		}
		foreach (ErrorCodeChapter module in Modules)
		{
			if (module.ModuleCode == syZerytofnxIMotwmWY.pvqm8I6Wje(error_code))
			{
				return module.LookUp(error_code);
			}
		}
		return ErrorCodeChapter.CreateUnknowBreakdown("未定义错误码", error_code);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IBreakdown LookUp(string error_name)
	{
		foreach (ErrorCodeChapter module in Modules)
		{
			IBreakdown breakdown = module.LookUp(error_name);
			if (breakdown != null)
			{
				return breakdown;
			}
		}
		return ErrorCodeChapter.CreateUnknowBreakdown(error_name, 37748736);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ErrorCodeDictionary()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		qxomTdauWo = "Config\\ErrorCode.Config";
	}
}
