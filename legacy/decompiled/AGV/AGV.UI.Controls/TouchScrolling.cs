using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Controls;

internal class TouchScrolling : DependencyObject
{
	internal class TouchScrolling_nested
	{
		[CompilerGenerated]
		private double JCwMVTHRov;

		[CompilerGenerated]
		private double HhaMSnNclJ;

		[CompilerGenerated]
		private Point L5uMFWxCaL;

		public Point Point
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				return L5uMFWxCaL;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				L5uMFWxCaL = l5uMFWxCaL;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double zqlMMnVlA4()
		{
			return JCwMVTHRov;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void oYuMsY6IQZ(double P_0)
		{
			JCwMVTHRov = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double kH6MEyLNPA()
		{
			return HhaMSnNclJ;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void BebMCxAgvg(double P_0)
		{
			HhaMSnNclJ = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TouchScrolling_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	public static readonly DependencyProperty EADq5Ppbab;

	private static Dictionary<object, TouchScrolling_nested> UnBqJFq9Lv;

	public bool IsEnabled
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (bool)((DependencyObject)this).GetValue(EADq5Ppbab);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((DependencyObject)this).SetValue(EADq5Ppbab, (object)flag);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool zOnqHRqO6h(DependencyObject P_0)
	{
		return (bool)P_0.GetValue(EADq5Ppbab);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void o6rqjFTONi(DependencyObject P_0, bool P_1)
	{
		P_0.SetValue(EADq5Ppbab, (object)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void kgKqBDoVw4(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		ScrollViewer val = (ScrollViewer)(object)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			if ((bool)((DependencyPropertyChangedEventArgs)(ref P_1)).NewValue)
			{
				((FrameworkElement)val).Loaded += new RoutedEventHandler(GYnq3t7GH4);
			}
			else
			{
				bPEqw6hwrE(val, new RoutedEventArgs());
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void bPEqw6hwrE(object P_0, RoutedEventArgs P_1)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ScrollViewer val = (ScrollViewer)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			UnBqJFq9Lv.Remove(P_0);
			((FrameworkElement)val).Loaded -= new RoutedEventHandler(GYnq3t7GH4);
			((FrameworkElement)val).Unloaded -= new RoutedEventHandler(bPEqw6hwrE);
			((UIElement)val).PreviewMouseLeftButtonDown -= new MouseButtonEventHandler(ST3qyHmagJ);
			((UIElement)val).PreviewMouseMove -= new MouseEventHandler(TBJqkVKbdN);
			((UIElement)val).PreviewMouseLeftButtonUp -= new MouseButtonEventHandler(kEqqO80NyO);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ST3qyHmagJ(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ScrollViewer val = (ScrollViewer)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			Dictionary<object, TouchScrolling_nested> unBqJFq9Lv = UnBqJFq9Lv;
			TouchScrolling_nested touchScrolling_nested = new TouchScrolling_nested();
			touchScrolling_nested.oYuMsY6IQZ(val.VerticalOffset);
			touchScrolling_nested.BebMCxAgvg(val.HorizontalOffset);
			touchScrolling_nested.Point = ((MouseEventArgs)P_1).GetPosition((IInputElement)(object)val);
			unBqJFq9Lv[P_0] = touchScrolling_nested;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void GYnq3t7GH4(object P_0, RoutedEventArgs P_1)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ScrollViewer val = (ScrollViewer)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			((FrameworkElement)val).Unloaded += new RoutedEventHandler(bPEqw6hwrE);
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(ST3qyHmagJ);
			((UIElement)val).PreviewMouseMove += new MouseEventHandler(TBJqkVKbdN);
			((UIElement)val).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(kEqqO80NyO);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void kEqqO80NyO(object P_0, MouseButtonEventArgs P_1)
	{
		ScrollViewer val = (ScrollViewer)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			((UIElement)val).ReleaseMouseCapture();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void TBJqkVKbdN(object P_0, MouseEventArgs P_1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!UnBqJFq9Lv.ContainsKey(P_0))
		{
			return;
		}
		if ((int)P_1.LeftButton != 1)
		{
			UnBqJFq9Lv.Remove(P_0);
			return;
		}
		ScrollViewer val = (ScrollViewer)((P_0 is ScrollViewer) ? P_0 : null);
		if (val != null)
		{
			TouchScrolling_nested touchScrolling_nested = UnBqJFq9Lv[P_0];
			Point position = P_1.GetPosition((IInputElement)(object)val);
			double y = ((Point)(ref position)).Y;
			Point val2 = touchScrolling_nested.Point;
			double num = y - ((Point)(ref val2)).Y;
			double x = ((Point)(ref position)).X;
			val2 = touchScrolling_nested.Point;
			double num2 = x - ((Point)(ref val2)).X;
			if (Math.Abs(num) > 5.0)
			{
				((UIElement)val).CaptureMouse();
			}
			if (Math.Abs(num2) > 5.0)
			{
				((UIElement)val).CaptureMouse();
			}
			val.ScrollToVerticalOffset(touchScrolling_nested.zqlMMnVlA4() - num);
			val.ScrollToHorizontalOffset(touchScrolling_nested.kH6MEyLNPA() - num2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TouchScrolling()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((DependencyObject)this)._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TouchScrolling()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		EADq5Ppbab = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(TouchScrolling), (PropertyMetadata)new UIPropertyMetadata((object)false, new PropertyChangedCallback(kgKqBDoVw4)));
		UnBqJFq9Lv = new Dictionary<object, TouchScrolling_nested>();
	}
}
