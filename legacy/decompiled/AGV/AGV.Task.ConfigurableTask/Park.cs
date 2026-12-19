using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.ConfigurableTask;

[Serializable]
public class Park
{
	[XmlAttribute]
	public string Name;

	[XmlAttribute]
	public string Function;

	[XmlAttribute]
	public string Method;

	[XmlElement(ElementName = "Param")]
	public List<TaskParkParam> parkParams;

	[XmlIgnore]
	public string key
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Name + Function + Method;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Park()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		parkParams = new List<TaskParkParam>();
		base._002Ector();
	}
}
