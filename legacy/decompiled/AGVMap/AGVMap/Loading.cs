using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class Loading : Window, IComponentConnector
{
	internal Image image;

	internal Label label;

	private bool HVgbGOHqZp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Loading()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Window)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!HVgbGOHqZp)
		{
			HVgbGOHqZp = true;
			Uri uri = new Uri("/AGVMap;component/window/loading.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			image = (Image)target;
			break;
		case 2:
			label = (Label)target;
			break;
		default:
			HVgbGOHqZp = true;
			break;
		}
	}
}
