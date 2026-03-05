using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlStreamsNew : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdDrawoffType")]
		private Button _cmdDrawoffType;

		[AccessedThroughProperty("cmdFeedType")]
		private Button _cmdFeedType;

		[AccessedThroughProperty("ctlDrawoffs")]
		private ctlDrawoffs _ctlDrawoffs;

		[AccessedThroughProperty("Frame1")]
		private GroupBox _Frame1;

		[AccessedThroughProperty("ctlFeeds")]
		private ctlFeeds _ctlFeeds;

		[AccessedThroughProperty("lblFeed")]
		private Label _lblFeed;

		[AccessedThroughProperty("lblDrawoff")]
		private Label _lblDrawoff;

		[AccessedThroughProperty("fraStreams")]
		private GroupBox _fraStreams;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		internal virtual Button cmdDrawoffType
		{
			get
			{
				return _cmdDrawoffType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDrawoffType_Click;
				if (_cmdDrawoffType != null)
				{
					_cmdDrawoffType.Click -= value2;
				}
				_cmdDrawoffType = value;
				if (_cmdDrawoffType != null)
				{
					_cmdDrawoffType.Click += value2;
				}
			}
		}

		internal virtual Button cmdFeedType
		{
			get
			{
				return _cmdFeedType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdFeedType_Click;
				if (_cmdFeedType != null)
				{
					_cmdFeedType.Click -= value2;
				}
				_cmdFeedType = value;
				if (_cmdFeedType != null)
				{
					_cmdFeedType.Click += value2;
				}
			}
		}

		internal virtual ctlDrawoffs ctlDrawoffs
		{
			get
			{
				return _ctlDrawoffs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlDrawoffs = value;
			}
		}

		internal virtual GroupBox Frame1
		{
			get
			{
				return _Frame1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame1 = value;
			}
		}

		internal virtual ctlFeeds ctlFeeds
		{
			get
			{
				return _ctlFeeds;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlFeeds = value;
			}
		}

		internal virtual Label lblFeed
		{
			get
			{
				return _lblFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeed = value;
			}
		}

		internal virtual Label lblDrawoff
		{
			get
			{
				return _lblDrawoff;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawoff = value;
			}
		}

		internal virtual GroupBox fraStreams
		{
			get
			{
				return _fraStreams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraStreams = value;
			}
		}

		internal virtual ErrorProvider epError
		{
			get
			{
				return _epError;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epError = value;
			}
		}

		internal virtual ErrorProvider epWarning
		{
			get
			{
				return _epWarning;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epWarning = value;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.ctlStreamsNew));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdDrawoffType = new System.Windows.Forms.Button();
			this.cmdFeedType = new System.Windows.Forms.Button();
			this.fraStreams = new System.Windows.Forms.GroupBox();
			this.ctlDrawoffs = new Sulzer.Sultech.Controls.ctlDrawoffs();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.ctlFeeds = new Sulzer.Sultech.Controls.ctlFeeds();
			this.lblFeed = new System.Windows.Forms.Label();
			this.lblDrawoff = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraStreams.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdDrawoffType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDrawoffType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDrawoffType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdDrawoffType.Image = (System.Drawing.Image)resources.GetObject("cmdDrawoffType.Image");
			System.Drawing.Point point2 = (this.cmdDrawoffType.Location = new System.Drawing.Point(136, 106));
			this.cmdDrawoffType.Name = "cmdDrawoffType";
			this.cmdDrawoffType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdDrawoffType.Size = new System.Drawing.Size(24, 24));
			this.cmdDrawoffType.TabIndex = 7;
			this.cmdDrawoffType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdDrawoffType, "DrawOff Pictures");
			this.cmdDrawoffType.UseVisualStyleBackColor = false;
			this.cmdFeedType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdFeedType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdFeedType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdFeedType.Image = (System.Drawing.Image)resources.GetObject("cmdFeedType.Image");
			point2 = (this.cmdFeedType.Location = new System.Drawing.Point(136, 10));
			this.cmdFeedType.Name = "cmdFeedType";
			this.cmdFeedType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdFeedType.Size = new System.Drawing.Size(24, 24));
			this.cmdFeedType.TabIndex = 6;
			this.cmdFeedType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdFeedType, "Feed Pictures");
			this.cmdFeedType.UseVisualStyleBackColor = false;
			this.fraStreams.BackColor = System.Drawing.SystemColors.Control;
			this.fraStreams.Controls.Add(this.cmdDrawoffType);
			this.fraStreams.Controls.Add(this.cmdFeedType);
			this.fraStreams.Controls.Add(this.ctlDrawoffs);
			this.fraStreams.Controls.Add(this.Frame1);
			this.fraStreams.Controls.Add(this.ctlFeeds);
			this.fraStreams.Controls.Add(this.lblFeed);
			this.fraStreams.Controls.Add(this.lblDrawoff);
			this.fraStreams.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraStreams.Location = new System.Drawing.Point(0, 0));
			this.fraStreams.Name = "fraStreams";
			System.Windows.Forms.Padding padding2 = (this.fraStreams.Padding = new System.Windows.Forms.Padding(0));
			this.fraStreams.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraStreams.Size = new System.Drawing.Size(169, 209));
			this.fraStreams.TabIndex = 0;
			this.fraStreams.TabStop = false;
			this.fraStreams.Text = "Streams";
			point2 = (this.ctlDrawoffs.Location = new System.Drawing.Point(8, 133));
			this.ctlDrawoffs.Name = "ctlDrawoffs";
			size2 = (this.ctlDrawoffs.Size = new System.Drawing.Size(153, 65));
			this.ctlDrawoffs.TabIndex = 3;
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(0, 104));
			this.Frame1.Name = "Frame1";
			padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(169, 2));
			this.Frame1.TabIndex = 1;
			this.Frame1.TabStop = false;
			point2 = (this.ctlFeeds.Location = new System.Drawing.Point(8, 37));
			this.ctlFeeds.Name = "ctlFeeds";
			size2 = (this.ctlFeeds.Size = new System.Drawing.Size(153, 65));
			this.ctlFeeds.TabIndex = 2;
			this.lblFeed.AutoSize = true;
			this.lblFeed.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.lblFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFeed.Location = new System.Drawing.Point(8, 16));
			this.lblFeed.Name = "lblFeed";
			this.lblFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeed.Size = new System.Drawing.Size(31, 13));
			this.lblFeed.TabIndex = 5;
			this.lblFeed.Text = "Feed";
			this.lblDrawoff.AutoSize = true;
			this.lblDrawoff.BackColor = System.Drawing.SystemColors.Control;
			this.lblDrawoff.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawoff.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			this.lblDrawoff.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDrawoff.Location = new System.Drawing.Point(8, 112));
			this.lblDrawoff.Name = "lblDrawoff";
			this.lblDrawoff.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawoff.Size = new System.Drawing.Size(46, 13));
			this.lblDrawoff.TabIndex = 4;
			this.lblDrawoff.Text = "DrawOff";
			this.epError.ContainerControl = this;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.fraStreams);
			this.Name = "ctlStreamsNew";
			size2 = (this.Size = new System.Drawing.Size(175, 212));
			this.fraStreams.ResumeLayout(false);
			this.fraStreams.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		[DebuggerNonUserCode]
		public ctlStreamsNew()
		{
			base.Disposed += ctlStreamsNew_Disposed;
			InitializeComponent();
		}

		public void Init(CSection aSection)
		{
			ctlFeeds.Init(aSection);
			ctlDrawoffs.Init(aSection);
			cmdDrawoffType.Visible = aSection.SectionType == CSection.eSectionType.stTRAY;
			cmdFeedType.Visible = aSection.SectionType == CSection.eSectionType.stTRAY;
		}

		public void MakeRecommendation(CInternalVars iv)
		{
			ctlFeeds.MakeRecommendation(iv);
			ctlDrawoffs.MakeRecommendation(iv);
		}

		private void cmdDrawoffType_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.ShowHelp("Tray Drawoff Systems");
		}

		private void cmdFeedType_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.ShowHelp("Tray Feed Systems");
		}

		private void ctlStreamsNew_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}

		private void DoDisposing()
		{
		}
	}
}
