using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmInfoTag : Form
	{
		private IContainer components;

		[AccessedThroughProperty("tmrHide")]
		private Timer _tmrHide;

		[AccessedThroughProperty("lblText")]
		private Label _lblText;

		public virtual Timer tmrHide
		{
			get
			{
				return _tmrHide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = tmrHide_Tick;
				if (_tmrHide != null)
				{
					_tmrHide.Tick -= value2;
				}
				_tmrHide = value;
				if (_tmrHide != null)
				{
					_tmrHide.Tick += value2;
				}
			}
		}

		public virtual Label lblText
		{
			get
			{
				return _lblText;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblText = value;
			}
		}

		public string TextToShow
		{
			set
			{
				lblText.Text = value;
				DoResize();
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.tmrHide = new System.Windows.Forms.Timer(this.components);
			this.lblText = new System.Windows.Forms.Label();
			this.SuspendLayout();
			this.tmrHide.Enabled = true;
			this.tmrHide.Interval = 800;
			this.lblText.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblText.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblText.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.lblText.Location = new System.Drawing.Point(0, 0));
			this.lblText.Name = "lblText";
			this.lblText.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.lblText.Size = new System.Drawing.Size(121, 17));
			this.lblText.TabIndex = 0;
			this.lblText.Text = "Label1";
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			size2 = (this.ClientSize = new System.Drawing.Size(312, 105));
			this.Controls.Add(this.lblText);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmInfoTag";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Form1";
			this.ResumeLayout(false);
		}

		public void DoOnPaint(string aText)
		{
			tmrHide.Enabled = false;
			tmrHide.Enabled = true;
			TextToShow = aText;
			Left = checked(Cursor.Position.X + 10);
			Top = Cursor.Position.Y;
			Show();
		}

		private void DoResize()
		{
			double num = mdlSupport.TextWidth(lblText.Text, Font, CreateGraphics());
			lblText.Width = checked((int)Math.Round(num + 5.0));
			Width = lblText.Width;
			Height = lblText.Height;
		}

		private void tmrHide_Tick(object eventSender, EventArgs eventArgs)
		{
			Hide();
			tmrHide.Enabled = false;
		}

		public frmInfoTag()
		{
			base.FormClosing += frmInfoTag_FormClosing;
			InitializeComponent();
			BackColor = Color.PaleGoldenrod;
			Label label = lblText;
			label.BackColor = Color.PaleGoldenrod;
			label.Top = 0;
			label.Left = 0;
			label.BorderStyle = BorderStyle.Fixed3D;
			label = null;
			TextToShow = "Info";
			tmrHide.Interval = 1500;
		}

		private void frmInfoTag_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}
	}
}
