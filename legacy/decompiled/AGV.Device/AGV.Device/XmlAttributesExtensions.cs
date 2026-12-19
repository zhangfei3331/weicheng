using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace AGV.Device;

internal static class XmlAttributesExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void nljAG5kT9(this XmlAttributes P_0, Assembly P_1, Type P_2)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		Type[] exportedTypes = P_1.GetExportedTypes();
		foreach (Type type in exportedTypes)
		{
			if (!type.IsAbstract && type.IsSubclassOf(P_2))
			{
				P_0.XmlElements.Add(new XmlElementAttribute
				{
					IsNullable = true,
					ElementName = type.Name,
					Type = type
				});
			}
		}
	}
}
