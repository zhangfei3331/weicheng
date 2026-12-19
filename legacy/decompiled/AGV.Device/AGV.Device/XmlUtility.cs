using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace AGV.Device;

internal static class XmlUtility
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void DZE1XubRe(XmlDocument P_0)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		byte[] bytes = Encoding.Unicode.GetBytes("VisionNav2018041");
		rijndaelManaged.Key = bytes;
		try
		{
			XmlNode obj = P_0.GetElementsByTagName("EncryptedData")[0];
			XmlElement val = (XmlElement)(object)((obj is XmlElement) ? obj : null);
			if (val != null)
			{
				EncryptedData val2 = new EncryptedData();
				((EncryptedType)val2).LoadXml(val);
				EncryptedXml val3 = new EncryptedXml();
				byte[] array = val3.DecryptData(val2, (SymmetricAlgorithm)rijndaelManaged);
				val3.ReplaceData(val, array);
			}
		}
		finally
		{
			rijndaelManaged?.Clear();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object VMQhTDuqx(this XmlSerializer P_0, string P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		val.Load(P_1);
		DZE1XubRe(val);
		XmlReader val2 = XmlReader.Create((TextReader)new StringReader(((XmlNode)val).InnerXml));
		return P_0.Deserialize(val2);
	}
}
