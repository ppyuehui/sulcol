using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.My.Resources;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmAbout : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cmdDisclaimer")]
		private Button _cmdDisclaimer;

		[AccessedThroughProperty("picIcon")]
		private PictureBox _picIcon;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("lblDescription")]
		private Label _lblDescription;

		[AccessedThroughProperty("lblTitle")]
		private Label _lblTitle;

		[AccessedThroughProperty("lblVersion")]
		private Label _lblVersion;

		[AccessedThroughProperty("lblDisclaimer")]
		private Label _lblDisclaimer;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		public virtual Button cmdDisclaimer
		{
			get
			{
				return _cmdDisclaimer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDisclaimer_Click;
				if (_cmdDisclaimer != null)
				{
					_cmdDisclaimer.Click -= value2;
				}
				_cmdDisclaimer = value;
				if (_cmdDisclaimer != null)
				{
					_cmdDisclaimer.Click += value2;
				}
			}
		}

		public virtual PictureBox picIcon
		{
			get
			{
				return _picIcon;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = picIcon_DoubleClick;
				if (_picIcon != null)
				{
					_picIcon.DoubleClick -= value2;
				}
				_picIcon = value;
				if (_picIcon != null)
				{
					_picIcon.DoubleClick += value2;
				}
			}
		}

		public virtual Button cmdOK
		{
			get
			{
				return _cmdOK;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOK != null)
				{
					_cmdOK.Click -= value2;
				}
				_cmdOK = value;
				if (_cmdOK != null)
				{
					_cmdOK.Click += value2;
				}
			}
		}

		public virtual Label lblDescription
		{
			get
			{
				return _lblDescription;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDescription = value;
			}
		}

		public virtual Label lblTitle
		{
			get
			{
				return _lblTitle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTitle = value;
			}
		}

		public virtual Label lblVersion
		{
			get
			{
				return _lblVersion;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVersion = value;
			}
		}

		public virtual Label lblDisclaimer
		{
			get
			{
				return _lblDisclaimer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDisclaimer = value;
			}
		}

		internal virtual HelpProvider HelpProvider
		{
			get
			{
				return _HelpProvider;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_HelpProvider = value;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmAbout));
			this.cmdDisclaimer = new System.Windows.Forms.Button();
			this.picIcon = new System.Windows.Forms.PictureBox();
			this.cmdOK = new System.Windows.Forms.Button();
			this.lblDescription = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblVersion = new System.Windows.Forms.Label();
			this.lblDisclaimer = new System.Windows.Forms.Label();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.picIcon).BeginInit();
			this.SuspendLayout();
			this.cmdDisclaimer.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDisclaimer.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDisclaimer.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdDisclaimer.Location = new System.Drawing.Point(286, 178));
			this.cmdDisclaimer.Name = "cmdDisclaimer";
			this.cmdDisclaimer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdDisclaimer.Size = new System.Drawing.Size(84, 23));
			this.cmdDisclaimer.TabIndex = 6;
			this.cmdDisclaimer.Text = "Disclaimer";
			this.cmdDisclaimer.UseVisualStyleBackColor = false;
			this.picIcon.BackColor = System.Drawing.SystemColors.Control;
			this.picIcon.Cursor = System.Windows.Forms.Cursors.Default;
			this.picIcon.ForeColor = System.Drawing.SystemColors.WindowText;
			this.picIcon.Image = (System.Drawing.Image)resources.GetObject("picIcon.Image");
			point2 = (this.picIcon.Location = new System.Drawing.Point(16, 16));
			this.picIcon.Name = "picIcon";
			this.picIcon.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.picIcon.Size = new System.Drawing.Size(32, 32));
			this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.picIcon.TabIndex = 1;
			this.picIcon.TabStop = false;
			this.cmdOK.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOK.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(286, 208));
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOK.Size = new System.Drawing.Size(84, 23));
			this.cmdOK.TabIndex = 0;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = false;
			this.lblDescription.BackColor = System.Drawing.SystemColors.Control;
			this.lblDescription.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDescription.ForeColor = System.Drawing.Color.Black;
			point2 = (this.lblDescription.Location = new System.Drawing.Point(70, 75));
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDescription.Size = new System.Drawing.Size(259, 78));
			this.lblDescription.TabIndex = 2;
			this.lblDescription.Text = "App Description";
			this.lblTitle.BackColor = System.Drawing.SystemColors.Control;
			this.lblTitle.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTitle.ForeColor = System.Drawing.Color.Black;
			point2 = (this.lblTitle.Location = new System.Drawing.Point(70, 16));
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTitle.Size = new System.Drawing.Size(259, 32));
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Application Title";
			this.lblVersion.BackColor = System.Drawing.SystemColors.Control;
			this.lblVersion.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVersion.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblVersion.Location = new System.Drawing.Point(70, 52));
			this.lblVersion.Name = "lblVersion";
			this.lblVersion.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVersion.Size = new System.Drawing.Size(259, 15));
			this.lblVersion.TabIndex = 5;
			this.lblVersion.Text = "Version";
			this.lblDisclaimer.BackColor = System.Drawing.SystemColors.Control;
			this.lblDisclaimer.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDisclaimer.ForeColor = System.Drawing.Color.Black;
			point2 = (this.lblDisclaimer.Location = new System.Drawing.Point(17, 175));
			this.lblDisclaimer.Name = "lblDisclaimer";
			this.lblDisclaimer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDisclaimer.Size = new System.Drawing.Size(258, 23));
			this.lblDisclaimer.TabIndex = 3;
			this.lblDisclaimer.Text = "Warning: ...";
			this.AcceptButton = this.cmdOK;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdOK;
			size2 = (this.ClientSize = new System.Drawing.Size(382, 238));
			this.Controls.Add(this.cmdDisclaimer);
			this.Controls.Add(this.picIcon);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.lblDescription);
			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.lblVersion);
			this.Controls.Add(this.lblDisclaimer);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(156, 129));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmAbout";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "About MyApp";
			((System.ComponentModel.ISupportInitialize)this.picIcon).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void cmdDisclaimer_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormDisclaimer().Show();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		private void picIcon_DoubleClick(object eventSender, EventArgs eventArgs)
		{
		}

		public frmAbout()
		{
			base.FormClosing += frmAbout_FormClosing;
			base.Load += frmAbout_Load;
			InitializeComponent();
			Text = "About " + mdlGLOBAL.APPLICATION_TITLE + " " + mdlGLOBAL.APPLICATION_VERSION_LONG;
			lblVersion.Text = "Revision " + mdlGLOBAL.APPLICATION_VERSION_LONG;
			lblTitle.Text = mdlGLOBAL.APPLICATION_TITLE;
			lblDescription.Text = "Design-Tool to develop columns with packings and trays.";
			lblDisclaimer.Text = "© by Sulzer Chemtech " + Strings.Format(DateAndTime.Now, "yyyy");
			Icon = Icon.FromHandle(Resources.Sulcol.GetHicon());
			picIcon.BackgroundImage = Resources.Sulcol;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		private void frmAbout_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void frmAbout_Load(object sender, EventArgs e)
		{
			checked
			{
				Top = (int)Math.Round((double)Parent.Height / 2.0 - (double)Height);
				Left = (int)Math.Round((double)Parent.Width / 2.0 - (double)Width / 2.0);
			}
		}
	}
}
