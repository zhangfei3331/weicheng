using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using hNVhfoNY7cpAMwaF6Si;

namespace aR3nbf8dQp2feLmk31;

internal class rFohpatkdxsVcxLfJKhM7 : Form
{
	internal class XMZl3WR0YWyru8rMr5V : Panel
	{
		private Color RBFzRRLO4f;

		private Color mwhzeIOgUA;

		private bool cHOzb41Orn;

		private bool bIxzHQwR3p;

		private bool mZYzj8pIQR;

		private bool fVVzBdpFsI;

		private bool w6fzwfVqa2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public Color qtU8shOZTV()
		{
			return RBFzRRLO4f;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void QNU8GKX4E1(Color P_0)
		{
			RBFzRRLO4f = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public bool CYe41bb2V7()
		{
			return w6fzwfVqa2;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void xv940XmWND(bool P_0)
		{
			w6fzwfVqa2 = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public bool uGQ4itngpM()
		{
			return cHOzb41Orn;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void nIK47xpaOw(bool P_0)
		{
			cHOzb41Orn = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public bool lLs4BTq7S1()
		{
			return mZYzj8pIQR;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void KZW43Wjro4(bool P_0)
		{
			mZYzj8pIQR = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public bool rV34dAIA0o()
		{
			return fVVzBdpFsI;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void gUh4EEv7fv(bool P_0)
		{
			fVVzBdpFsI = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public bool hKS44KR5oo()
		{
			return bIxzHQwR3p;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void swl4D0oefa(bool P_0)
		{
			bIxzHQwR3p = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public Color ONL498VoBw()
		{
			return mwhzeIOgUA;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		public void dQ44uIB83e(Color P_0)
		{
			mwhzeIOgUA = P_0;
			((Control)this).Invalidate();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public XMZl3WR0YWyru8rMr5V()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			((Panel)this)._002Ector();
			((Control)this).SetStyle((ControlStyles)16, true);
			((Control)this).SetStyle((ControlStyles)65536, true);
			((Control)this).SetStyle((ControlStyles)8192, true);
			((Control)this).SetStyle((ControlStyles)2, true);
			((Control)this).SetStyle((ControlStyles)1, true);
			RBFzRRLO4f = SystemColors.ActiveCaption;
			mwhzeIOgUA = SystemColors.Control;
			cHOzb41Orn = true;
			bIxzHQwR3p = true;
			mZYzj8pIQR = false;
			w6fzwfVqa2 = false;
			fVVzBdpFsI = true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void OnPaint(PaintEventArgs P_0)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected O, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			Color rBFzRRLO4f = RBFzRRLO4f;
			Color rBFzRRLO4f2 = mwhzeIOgUA;
			LinearGradientMode val = ((!cHOzb41Orn) ? ((LinearGradientMode)1) : ((LinearGradientMode)0));
			if (!bIxzHQwR3p)
			{
				rBFzRRLO4f = mwhzeIOgUA;
				rBFzRRLO4f2 = RBFzRRLO4f;
			}
			if (mZYzj8pIQR)
			{
				val = ((!fVVzBdpFsI) ? ((LinearGradientMode)3) : ((LinearGradientMode)2));
			}
			if (((Control)this).Width > 0 && ((Control)this).Height > 0)
			{
				Rectangle rectangle = new Rectangle(0, 0, ((Control)this).Width, ((Control)this).Height);
				LinearGradientBrush val2 = new LinearGradientBrush(rectangle, rBFzRRLO4f, rBFzRRLO4f2, val);
				if (!w6fzwfVqa2)
				{
					P_0.Graphics.FillRectangle((Brush)(object)val2, rectangle);
				}
				else
				{
					val2.SetSigmaBellShape(0.7f);
					P_0.Graphics.FillRectangle((Brush)(object)val2, rectangle);
				}
				new SolidBrush(((Control)this).ForeColor);
			}
		}
	}

	private Container components;

	private XMZl3WR0YWyru8rMr5V panel1;

	private Button button1;

	private Label label1;

	private Label label2;

	public string Snag_Caption
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((Control)label1).Text;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((Control)label1).Text = value;
		}
	}

	public string MessageBoxCaption
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((Control)label1).Text;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((Control)label1).Text = value;
		}
	}

	public string Snag_Text
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((Control)label2).Text;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((Control)label2).Text = value;
		}
	}

	public string MessageBoxText
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((Control)label2).Text;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((Control)label2).Text = value;
		}
	}

	public Color Gradient_Begin
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return panel1.qtU8shOZTV();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			panel1.QNU8GKX4E1(value);
		}
	}

	public Color MessageBoxGradientBegin
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return panel1.qtU8shOZTV();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			panel1.QNU8GKX4E1(value);
		}
	}

	public Color MessageBoxGradientEnd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return panel1.ONL498VoBw();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			panel1.dQ44uIB83e(value);
		}
	}

	public Color Gradient_End
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return panel1.ONL498VoBw();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			panel1.dQ44uIB83e(value);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public rFohpatkdxsVcxLfJKhM7()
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
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		panel1 = new XMZl3WR0YWyru8rMr5V();
		label2 = new Label();
		label1 = new Label();
		button1 = new Button();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		panel1.QNU8GKX4E1(Color.White);
		((Control)panel1).Controls.Add((Control)(object)label2);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)button1);
		panel1.KZW43Wjro4(_0020: false);
		panel1.gUh4EEv7fv(_0020: true);
		((Control)panel1).Dock = (DockStyle)5;
		panel1.dQ44uIB83e(Color.FromArgb(157, 211, 252));
		panel1.nIK47xpaOw(_0020: true);
		panel1.swl4D0oefa(_0020: true);
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		panel1.xv940XmWND(_0020: false);
		((Control)panel1).Size = new Size(282, 154);
		((Control)panel1).TabIndex = 0;
		((Control)label2).Anchor = (AnchorStyles)15;
		((Control)label2).BackColor = Color.Transparent;
		((Control)label2).Location = new Point(8, 32);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(268, 88);
		((Control)label2).TabIndex = 2;
		((Control)label2).Text = "This assembly is protected by an unregistered version of Eziriz's \".NET Reactor\"!";
		((Control)label1).Anchor = (AnchorStyles)13;
		((Control)label1).BackColor = Color.Transparent;
		((Control)label1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label1).Location = new Point(0, 8);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(280, 16);
		((Control)label1).TabIndex = 1;
		((Control)label1).Text = "EZIRIZ .NET Reactor !";
		label1.TextAlign = (ContentAlignment)2;
		((Control)button1).Anchor = (AnchorStyles)11;
		((Control)button1).BackColor = SystemColors.Control;
		((Control)button1).Location = new Point(200, 127);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(75, 20);
		((Control)button1).TabIndex = 0;
		((Control)button1).Text = "OK";
		((ButtonBase)button1).UseVisualStyleBackColor = false;
		((Control)button1).Click += button1_Click;
		((Form)this).AutoScaleBaseSize = new Size(5, 13);
		((Form)this).ClientSize = new Size(282, 154);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Control)this).Name = "rFohpatkdxsVcxLfJKhM7";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).TopMost = true;
		((Control)panel1).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void button1_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}
}
