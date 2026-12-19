using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class RobotShape : Canvas, IComponentConnector
{
	private DispatcherTimer SUdjqrBbge;

	[CompilerGenerated]
	private RotateTransform GWIjIOOElH;

	[CompilerGenerated]
	private RotateTransform OQ7jejB8Lo;

	public static readonly Size Size;

	private int VQnjsWDJdu;

	[CompilerGenerated]
	private bool gZOjD531sg;

	internal Rectangle steering;

	internal TextBlock tbName;

	private bool wvFjzdrncT;

	public RotateTransform CarRotateTransform
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GWIjIOOElH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			GWIjIOOElH = value;
		}
	}

	public RotateTransform SteeringRotateTransform
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OQ7jejB8Lo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			OQ7jejB8Lo = value;
		}
	}

	public Vector Center
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			return new Vector(1685.0, 395.0);
		}
	}

	public bool CarryGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gZOjD531sg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gZOjD531sg = value;
		}
	}

	public string Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return tbName.Text;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			tbName.Text = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RobotShape()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Canvas)this)._002Ector();
		InitializeComponent();
		SUdjqrBbge = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(0.5)
		};
		SUdjqrBbge.Tick += aTQjrcupuy;
		CarRotateTransform = new RotateTransform();
		RotateTransform carRotateTransform = CarRotateTransform;
		Vector center = Center;
		carRotateTransform.CenterX = ((Vector)(ref center)).X;
		RotateTransform carRotateTransform2 = CarRotateTransform;
		center = Center;
		carRotateTransform2.CenterY = ((Vector)(ref center)).Y;
		((UIElement)this).RenderTransform = (Transform)(object)CarRotateTransform;
		SteeringRotateTransform = new RotateTransform();
		SteeringRotateTransform.CenterX = 125.0;
		SteeringRotateTransform.CenterY = 50.0;
		((UIElement)steering).RenderTransform = (Transform)(object)SteeringRotateTransform;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void aTQjrcupuy(object P_0, EventArgs P_1)
	{
		tbName.Background = (Brush)(object)((VQnjsWDJdu++ % 2 == 0) ? Brushes.Red : Brushes.Transparent);
		if (VQnjsWDJdu == 4)
		{
			SUdjqrBbge.IsEnabled = false;
			VQnjsWDJdu = 0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void HighLigth()
	{
		SUdjqrBbge.IsEnabled = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetLiftHeight(double liftHeight)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!wvFjzdrncT)
		{
			wvFjzdrncT = true;
			Uri uri = new Uri("/AGVMap;component/window/robotshape.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			steering = (Rectangle)target;
			break;
		case 2:
			tbName = (TextBlock)target;
			break;
		default:
			wvFjzdrncT = true;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RobotShape()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		Size = new Size(2346.0, 790.0);
	}
}
