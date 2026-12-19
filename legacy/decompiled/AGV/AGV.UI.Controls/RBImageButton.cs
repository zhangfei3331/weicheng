using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

public class RBImageButton : Button
{
	public static readonly DependencyProperty ImagePathProperty;

	public static readonly DependencyProperty ImagePathEnterProperty;

	public string ImagePath
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(ImagePathProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(ImagePathProperty, (object)value);
		}
	}

	public string ImagePathEnter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (string)((DependencyObject)this).GetValue(ImagePathEnterProperty);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(ImagePathEnterProperty, (object)value);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RBImageButton()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ImagePathProperty = DependencyProperty.Register("ImagePath", typeof(string), typeof(RBImageButton), (PropertyMetadata)new FrameworkPropertyMetadata((object)"", (FrameworkPropertyMetadataOptions)16, new PropertyChangedCallback(KHRqRv8VRt)));
		ImagePathEnterProperty = DependencyProperty.Register("ImagePathEnter", typeof(string), typeof(RBImageButton), (PropertyMetadata)new FrameworkPropertyMetadata((object)"", (FrameworkPropertyMetadataOptions)16, new PropertyChangedCallback(KHRqRv8VRt)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RBImageButton), (PropertyMetadata)new FrameworkPropertyMetadata((object)typeof(RBImageButton)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void KHRqRv8VRt(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		try
		{
			Application.GetResourceStream(new Uri("pack://application:,,," + (string)((DependencyPropertyChangedEventArgs)(ref P_1)).NewValue));
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message + ex.StackTrace);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RBImageButton()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((Button)this)._002Ector();
	}
}
