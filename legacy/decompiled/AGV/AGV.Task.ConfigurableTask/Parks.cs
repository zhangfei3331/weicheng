using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.ConfigurableTask;

[Serializable]
public class Parks
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string key;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CFind_003Eb__0(Park x)
		{
			return x.key == key;
		}
	}

	[XmlElement(ElementName = "Park")]
	public List<Park> ParkList;

	private static Parks h4raBX6no4;

	private static readonly string LRyaw3aJuM;

	public static Parks ParkConfig
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (h4raBX6no4 == null)
			{
				h4raBX6no4 = new Parks();
				h4raBX6no4.UV8ajCv9P9();
			}
			return h4raBX6no4;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Parks()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ParkList = new List<Park>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Park Find(string key)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.key = key;
		return ParkList.Find([MethodImpl(MethodImplOptions.NoInlining)] (Park x) =>
		{
			return x.key == CS_0024_003C_003E8__locals2.key;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UV8ajCv9P9()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		try
		{
			h4raBX6no4 = (Parks)XmlUtility.MSxHEX1eKj(new XmlSerializer(typeof(Parks)), LRyaw3aJuM);
		}
		catch (Exception ex)
		{
			throw new ArgumentNullException(ex.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Parks()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		LRyaw3aJuM = "Config\\ParkParams.Config";
	}
}
