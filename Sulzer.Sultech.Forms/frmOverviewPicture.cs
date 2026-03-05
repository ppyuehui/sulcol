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
	public class frmOverviewPicture : Form
	{
		private IContainer components;

		[AccessedThroughProperty("picSketch")]
		private PictureBox _picSketch;

		[AccessedThroughProperty("pnlControls")]
		private Panel _pnlControls;

		[AccessedThroughProperty("btnClose")]
		private Button _btnClose;

		internal virtual PictureBox picSketch
		{
			get
			{
				return _picSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_picSketch = value;
			}
		}

		internal virtual Panel pnlControls
		{
			get
			{
				return _pnlControls;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlControls = value;
			}
		}

		internal virtual Button btnClose
		{
			get
			{
				return _btnClose;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = CloseWindow;
				if (_btnClose != null)
				{
					_btnClose.Click -= value2;
				}
				_btnClose = value;
				if (_btnClose != null)
				{
					_btnClose.Click += value2;
				}
			}
		}

		public frmOverviewPicture()
		{
			InitializeComponent();
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.picSketch = new System.Windows.Forms.PictureBox();
			this.pnlControls = new System.Windows.Forms.Panel();
			this.btnClose = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.picSketch).BeginInit();
			this.pnlControls.SuspendLayout();
			this.SuspendLayout();
			this.picSketch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.picSketch.Dock = System.Windows.Forms.DockStyle.Fill;
			System.Drawing.Point point2 = (this.picSketch.Location = new System.Drawing.Point(0, 0));
			this.picSketch.Name = "picSketch";
			System.Drawing.Size size2 = (this.picSketch.Size = new System.Drawing.Size(292, 343));
			this.picSketch.TabIndex = 4;
			this.picSketch.TabStop = false;
			this.pnlControls.Controls.Add(this.btnClose);
			this.pnlControls.Dock = System.Windows.Forms.DockStyle.Bottom;
			point2 = (this.pnlControls.Location = new System.Drawing.Point(0, 343));
			this.pnlControls.Name = "pnlControls";
			size2 = (this.pnlControls.Size = new System.Drawing.Size(292, 29));
			this.pnlControls.TabIndex = 3;
			this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			point2 = (this.btnClose.Location = new System.Drawing.Point(214, 3));
			this.btnClose.Name = "btnClose";
			size2 = (this.btnClose.Size = new System.Drawing.Size(75, 23));
			this.btnClose.TabIndex = 0;
			this.btnClose.Text = "Close";
			this.btnClose.UseVisualStyleBackColor = true;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			size2 = (this.ClientSize = new System.Drawing.Size(292, 372));
			this.Controls.Add(this.picSketch);
			this.Controls.Add(this.pnlControls);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmOverviewPicture";
			this.ShowIcon = false;
			this.Text = "Overview";
			((System.ComponentModel.ISupportInitialize)this.picSketch).EndInit();
			this.pnlControls.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		private void CloseWindow(object sender, EventArgs e)
		{
			Close();
		}
	}
}
