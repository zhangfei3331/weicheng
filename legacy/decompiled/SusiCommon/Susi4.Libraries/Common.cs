using System;
using System.Text;

namespace Susi4.Libraries;

public class Common
{
	public static bool IsHex(char c)
	{
		if (char.IsDigit(c) || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))
		{
			return true;
		}
		return false;
	}

	public static byte[] StringToByteArray(string str)
	{
		int startIndex = 0;
		try
		{
			str = str.Trim();
			while (str.IndexOf("  ", startIndex) >= 0)
			{
				str = str.Replace("  ", " ");
			}
			string[] array = str.Split(new char[1] { ' ' });
			byte[] array2 = new byte[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				uint num = Convert.ToUInt32(array[i], 16);
				if (num > 255)
				{
					return new byte[0];
				}
				array2[i] = (byte)num;
			}
			return array2;
		}
		catch
		{
			return new byte[0];
		}
	}

	public static string ByteArrayToHexString(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append($"{bytes[i]:X2} ");
		}
		return stringBuilder.ToString().TrimEnd(new char[0]);
	}
}
