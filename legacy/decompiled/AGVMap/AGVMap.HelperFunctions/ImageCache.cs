using System;
using System.Collections.Concurrent;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

public class ImageCache
{
	public static readonly string FolderName;

	private static readonly ConcurrentDictionary<string, BitmapImage> JtmHsun2ax;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static BitmapImage GetImageByName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		return JtmHsun2ax.GetOrAdd(name, (Func<string, BitmapImage>)y0iHeDAoC5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static BitmapImage y0iHeDAoC5(string P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		return new BitmapImage(new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FolderName, P_0), UriKind.Absolute));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageCache()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ImageCache()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		FolderName = "Image";
		JtmHsun2ax = new ConcurrentDictionary<string, BitmapImage>();
	}
}
