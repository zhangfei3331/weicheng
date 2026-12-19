using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using AGV.Data;
using AGV.Messages;
using PZh88eUeAbENlEPFQrT;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class MockCenter
{
	[CompilerGenerated]
	private MockAGVParameter u8Rjd7NFLe;

	[CompilerGenerated]
	private MockMotionControl qYIjIq22uW;

	[CompilerGenerated]
	private MockPostureAnalyser wlEjzaDe1l;

	private static readonly MockConfigurable WGkBTiseqy;

	private tsLLpcURFFgZsgRbfTc p5PBU0XLan;

	private MockLiftTransactor p6RBAwSZbD;

	public MockMotionControl MotionControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qYIjIq22uW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qYIjIq22uW = mockMotionControl;
		}
	}

	public MockPostureAnalyser PostureAnalyser
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wlEjzaDe1l;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wlEjzaDe1l = mockPostureAnalyser;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MockAGVParameter QkTjuXmJLf()
	{
		return u8Rjd7NFLe;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void uKJjcQxjCa(MockAGVParameter P_0)
	{
		u8Rjd7NFLe = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MockCenter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		if (File.Exists("config\\mock.config"))
		{
			string file = Configurable.SearchConfigFile("mock.config");
			WGkBTiseqy = new MockConfigurable();
			WGkBTiseqy.LoadConfigFile(file);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockCenter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		uKJjcQxjCa(new MockAGVParameter());
		MotionControl = new MockMotionControl();
		PostureAnalyser = new MockPostureAnalyser();
		MotionControl.lQmwE1rpis(KQXjCBV2aI);
		PostureAnalyser.ArmPosture = WGkBTiseqy.OriginalPosture;
		tsLLpcURFFgZsgRbfTc tsLLpcURFFgZsgRbfTc = new tsLLpcURFFgZsgRbfTc(QkTjuXmJLf(), MotionControl, PostureAnalyser);
		tsLLpcURFFgZsgRbfTc.kHGBn6ds4n(WGkBTiseqy);
		p5PBU0XLan = tsLLpcURFFgZsgRbfTc;
		MockLiftTransactor mockLiftTransactor = new MockLiftTransactor(QkTjuXmJLf(), MotionControl);
		mockLiftTransactor.uLsBhpQ5fW(WGkBTiseqy);
		p6RBAwSZbD = mockLiftTransactor;
		QkTjuXmJLf().ArmTop = false;
		QkTjuXmJLf().ArmButtom = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MessageHelper X4aj1098xX()
	{
		MockDataAdapter mockDataAdapter = new MockDataAdapter();
		mockDataAdapter.LVWBvKX0b1(TimeSpan.FromMilliseconds(10.0));
		mockDataAdapter.bkRB1FjvA6(WGkBTiseqy);
		mockDataAdapter.vtGBmAYIAw(WGkBTiseqy.MessageData);
		return new MessageHelper(mockDataAdapter, 15, WGkBTiseqy.MessageData.Length)
		{
			CRCEnable = false
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void EncjE5k1lp()
	{
		Application.Current.MainWindow.WindowStyle = (WindowStyle)1;
		Application.Current.MainWindow.Title = App.AGV.ygfbPDXtbV().cCnQ3NI6ZO();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool kZCj7KQNs1()
	{
		return File.Exists("config\\mock.config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KQXjCBV2aI(object P_0, EventArgs P_1)
	{
		p5PBU0XLan.uSMBVabh6i();
		p6RBAwSZbD.i9xBXHCOFV();
	}
}
