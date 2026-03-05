using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmDisclaimer : Form
	{
		private IContainer components;

		[AccessedThroughProperty("Command2")]
		private Button _Command2;

		[AccessedThroughProperty("Command1")]
		private Button _Command1;

		[AccessedThroughProperty("Text1")]
		private TextBox _Text1;

		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		public bool agreed;

		public virtual Button Command2
		{
			get
			{
				return _Command2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Command2_Click;
				if (_Command2 != null)
				{
					_Command2.Click -= value2;
				}
				_Command2 = value;
				if (_Command2 != null)
				{
					_Command2.Click += value2;
				}
			}
		}

		public virtual Button Command1
		{
			get
			{
				return _Command1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Command1_Click;
				if (_Command1 != null)
				{
					_Command1.Click -= value2;
				}
				_Command1 = value;
				if (_Command1 != null)
				{
					_Command1.Click += value2;
				}
			}
		}

		public virtual TextBox Text1
		{
			get
			{
				return _Text1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Text1 = value;
			}
		}

		internal virtual Panel Panel1
		{
			get
			{
				return _Panel1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Panel1 = value;
			}
		}

		public frmDisclaimer()
		{
			base.FormClosing += frmDisclaimer_FormClosing;
			base.Load += frmDisclaimer_Load;
			InitializeComponent();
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

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmDisclaimer));
			this.Command2 = new System.Windows.Forms.Button();
			this.Command1 = new System.Windows.Forms.Button();
			this.Text1 = new System.Windows.Forms.TextBox();
			this.Panel1 = new System.Windows.Forms.Panel();
			this.Panel1.SuspendLayout();
			this.SuspendLayout();
			this.Command2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.Command2.BackColor = System.Drawing.SystemColors.Control;
			this.Command2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Command2.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.Command2.Location = new System.Drawing.Point(412, 7));
			this.Command2.Name = "Command2";
			this.Command2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.Command2.Size = new System.Drawing.Size(112, 22));
			this.Command2.TabIndex = 1;
			this.Command2.Text = "&Quit";
			this.Command2.UseVisualStyleBackColor = false;
			this.Command1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.Command1.BackColor = System.Drawing.SystemColors.Control;
			this.Command1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Command1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Command1.Location = new System.Drawing.Point(294, 7));
			this.Command1.Name = "Command1";
			this.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Command1.Size = new System.Drawing.Size(112, 22));
			this.Command1.TabIndex = 0;
			this.Command1.Text = "I &agree";
			this.Command1.UseVisualStyleBackColor = false;
			this.Text1.AcceptsReturn = true;
			this.Text1.BackColor = System.Drawing.Color.White;
			this.Text1.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.Text1.Dock = System.Windows.Forms.DockStyle.Top;
			this.Text1.ForeColor = System.Drawing.Color.Red;
			point2 = (this.Text1.Location = new System.Drawing.Point(0, 0));
			this.Text1.MaxLength = 0;
			this.Text1.Multiline = true;
			this.Text1.Name = "Text1";
			this.Text1.ReadOnly = true;
			this.Text1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.Text1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			size2 = (this.Text1.Size = new System.Drawing.Size(536, 338));
			this.Text1.TabIndex = 2;
			this.Text1.TabStop = false;
			this.Text1.Text = resources.GetString("Text1.Text");
			this.Panel1.Controls.Add(this.Command2);
			this.Panel1.Controls.Add(this.Command1);
			this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.Panel1.Location = new System.Drawing.Point(0, 338));
			this.Panel1.Name = "Panel1";
			size2 = (this.Panel1.Size = new System.Drawing.Size(536, 32));
			this.Panel1.TabIndex = 3;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(536, 370));
			this.ControlBox = false;
			this.Controls.Add(this.Panel1);
			this.Controls.Add(this.Text1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			point2 = (this.Location = new System.Drawing.Point(164, 173));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmDisclaimer";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Disclaimer";
			this.TopMost = true;
			this.Panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void Command1_Click(object eventSender, EventArgs eventArgs)
		{
			agreed = true;
			Close();
		}

		private void Command2_Click(object eventSender, EventArgs eventArgs)
		{
			agreed = false;
			Close();
		}

		private void frmDisclaimer_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void frmDisclaimer_Load(object sender, EventArgs e)
		{
		}
	}
}
