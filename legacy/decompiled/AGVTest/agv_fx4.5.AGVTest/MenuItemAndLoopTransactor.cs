using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AGV;
using AGV.i18n;
using ExdH0YjEWlhtWMuY6m;

namespace agv_fx4._5.AGVTest;

internal class MenuItemAndLoopTransactor
{
	private ILoopTransactor Yb4jdDUvN;

	[CompilerGenerated]
	private MenuItem r9huHeeyX;

	private Brush YWon1baWB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MenuItem I5Jd67BXp()
	{
		return r9huHeeyX;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void tIrbh4jfZ(MenuItem P_0)
	{
		r9huHeeyX = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MenuItemAndLoopTransactor(ILoopTransactor P_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		base._002Ector();
		Yb4jdDUvN = P_0;
		tIrbh4jfZ(new MenuItem
		{
			Header = MultilingualHelper.CreateInstance().GetLanguageValueByKey(P_0.Text),
			IsEnabled = P_0.Enable,
			Visibility = (Visibility)0,
			Tag = P_0.Text
		});
		I5Jd67BXp().Click += new RoutedEventHandler(L8tJPJrMc);
		YWon1baWB = ((Control)I5Jd67BXp()).Foreground;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void L8tJPJrMc(object P_0, RoutedEventArgs P_1)
	{
		Yb4jdDUvN.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void QOvRFcixK()
	{
		((Control)I5Jd67BXp()).Foreground = (Brush)((Yb4jdDUvN.State == TransactorState.Runsing) ? ((object)Brushes.Green) : ((object)YWon1baWB));
	}
}
