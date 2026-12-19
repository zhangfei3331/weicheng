using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using hNVhfoNY7cpAMwaF6Si;

namespace aR3nbf8dQp2feLmk31;

internal class lSfgApatkdxsVcGcrktoFd : Form
{
	private Container components;

	public ProgressBar progressBar1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public lSfgApatkdxsVcGcrktoFd()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		((Form)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeComponent()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		ResourceManager resourceManager = new ResourceManager(typeof(lSfgApatkdxsVcGcrktoFd));
		progressBar1 = new ProgressBar();
		((Control)this).SuspendLayout();
		((Control)progressBar1).Dock = (DockStyle)5;
		((Control)progressBar1).Location = new Point(0, 0);
		((Control)progressBar1).Name = "progressBar1";
		((Control)progressBar1).Size = new Size(123, 10);
		((Control)progressBar1).TabIndex = 0;
		progressBar1.Value = 65;
		((Form)this).AutoScaleBaseSize = new Size(5, 13);
		((Form)this).ClientSize = new Size(123, 10);
		((Control)this).Controls.Add((Control)(object)progressBar1);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).Icon = (Icon)resourceManager.GetObject("$this.Icon");
		((Control)this).Name = "LoadingForm";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "loading...";
		((Form)this).TopMost = true;
		((Control)this).ResumeLayout(false);
	}
}
