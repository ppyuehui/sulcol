using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmCalculateGasFraction : Form
	{
		private IContainer components;

		[AccessedThroughProperty("txtRingPipeTemperature")]
		private TextBox _txtRingPipeTemperature;

		[AccessedThroughProperty("txtPressureAtBoilingPoint")]
		private TextBox _txtPressureAtBoilingPoint;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdAccept")]
		private Button _cmdAccept;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("txtFlashmFoG")]
		private Label _txtFlashmFoG;

		[AccessedThroughProperty("lblFlashmFoG")]
		private Label _lblFlashmFoG;

		[AccessedThroughProperty("lblFeedLiquidTemperature")]
		private Label _lblFeedLiquidTemperature;

		[AccessedThroughProperty("lblFeedLiquidPressure")]
		private Label _lblFeedLiquidPressure;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CFeedLiquid mLiquidFeed;

		private CGUIValue mPressureAtBoilingPointGui;

		private CGUIValue mRingPipeTemperature;

		private double mGasFraction;

		private IErrorHandlerStrategy mErrorHandler;

		public virtual TextBox txtRingPipeTemperature
		{
			get
			{
				return _txtRingPipeTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtRingPipeTemperature = value;
			}
		}

		public virtual TextBox txtPressureAtBoilingPoint
		{
			get
			{
				return _txtPressureAtBoilingPoint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtPressureAtBoilingPoint = value;
			}
		}

		public virtual Button cmdCancel
		{
			get
			{
				return _cmdCancel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCancel_Click;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click -= value2;
				}
				_cmdCancel = value;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click += value2;
				}
			}
		}

		public virtual Button cmdAccept
		{
			get
			{
				return _cmdAccept;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAccept_Click;
				if (_cmdAccept != null)
				{
					_cmdAccept.Click -= value2;
				}
				_cmdAccept = value;
				if (_cmdAccept != null)
				{
					_cmdAccept.Click += value2;
				}
			}
		}

		public virtual Label Label1
		{
			get
			{
				return _Label1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label1 = value;
			}
		}

		public virtual Label txtFlashmFoG
		{
			get
			{
				return _txtFlashmFoG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlashmFoG = value;
			}
		}

		public virtual Label lblFlashmFoG
		{
			get
			{
				return _lblFlashmFoG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlashmFoG = value;
			}
		}

		public virtual Label lblFeedLiquidTemperature
		{
			get
			{
				return _lblFeedLiquidTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidTemperature = value;
			}
		}

		public virtual Label lblFeedLiquidPressure
		{
			get
			{
				return _lblFeedLiquidPressure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidPressure = value;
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

		public double GasFraction => mGasFraction;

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
			this.txtRingPipeTemperature = new System.Windows.Forms.TextBox();
			this.txtPressureAtBoilingPoint = new System.Windows.Forms.TextBox();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdAccept = new System.Windows.Forms.Button();
			this.Label1 = new System.Windows.Forms.Label();
			this.txtFlashmFoG = new System.Windows.Forms.Label();
			this.lblFlashmFoG = new System.Windows.Forms.Label();
			this.lblFeedLiquidTemperature = new System.Windows.Forms.Label();
			this.lblFeedLiquidPressure = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.txtRingPipeTemperature.AcceptsReturn = true;
			this.txtRingPipeTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtRingPipeTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRingPipeTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtRingPipeTemperature.Location = new System.Drawing.Point(91, 48));
			this.txtRingPipeTemperature.MaxLength = 0;
			this.txtRingPipeTemperature.Name = "txtRingPipeTemperature";
			this.txtRingPipeTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtRingPipeTemperature.Size = new System.Drawing.Size(73, 20));
			this.txtRingPipeTemperature.TabIndex = 3;
			this.txtRingPipeTemperature.Text = "0";
			this.txtPressureAtBoilingPoint.AcceptsReturn = true;
			this.txtPressureAtBoilingPoint.BackColor = System.Drawing.SystemColors.Window;
			this.txtPressureAtBoilingPoint.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtPressureAtBoilingPoint.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtPressureAtBoilingPoint.Location = new System.Drawing.Point(91, 72));
			this.txtPressureAtBoilingPoint.MaxLength = 0;
			this.txtPressureAtBoilingPoint.Name = "txtPressureAtBoilingPoint";
			this.txtPressureAtBoilingPoint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtPressureAtBoilingPoint.Size = new System.Drawing.Size(73, 20));
			this.txtPressureAtBoilingPoint.TabIndex = 2;
			this.txtPressureAtBoilingPoint.Text = "0";
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(16, 128));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(73, 25));
			this.cmdCancel.TabIndex = 1;
			this.cmdCancel.Text = "&Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdAccept.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAccept.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAccept.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAccept.Location = new System.Drawing.Point(96, 128));
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAccept.Size = new System.Drawing.Size(73, 25));
			this.cmdAccept.TabIndex = 0;
			this.cmdAccept.Text = "&Accept";
			this.cmdAccept.UseVisualStyleBackColor = false;
			this.Label1.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(0, 8));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(177, 33));
			this.Label1.TabIndex = 9;
			this.Label1.Text = " Calculation not yet available!   But the values will be saved.";
			this.txtFlashmFoG.BackColor = System.Drawing.SystemColors.Control;
			this.txtFlashmFoG.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.txtFlashmFoG.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtFlashmFoG.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.txtFlashmFoG.Location = new System.Drawing.Point(91, 96));
			this.txtFlashmFoG.Name = "txtFlashmFoG";
			this.txtFlashmFoG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlashmFoG.Size = new System.Drawing.Size(73, 21));
			this.txtFlashmFoG.TabIndex = 7;
			this.lblFlashmFoG.AutoSize = true;
			this.lblFlashmFoG.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlashmFoG.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlashmFoG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlashmFoG.Location = new System.Drawing.Point(13, 96));
			this.lblFlashmFoG.Name = "lblFlashmFoG";
			this.lblFlashmFoG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlashmFoG.Size = new System.Drawing.Size(80, 13));
			this.lblFlashmFoG.TabIndex = 6;
			this.lblFlashmFoG.Text = "Flash mFoG [%]";
			this.lblFlashmFoG.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFeedLiquidTemperature.AutoSize = true;
			this.lblFeedLiquidTemperature.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedLiquidTemperature.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedLiquidTemperature.Location = new System.Drawing.Point(40, 52));
			this.lblFeedLiquidTemperature.Name = "lblFeedLiquidTemperature";
			this.lblFeedLiquidTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidTemperature.Size = new System.Drawing.Size(53, 13));
			this.lblFeedLiquidTemperature.TabIndex = 5;
			this.lblFeedLiquidTemperature.Text = "Temp. [C]";
			this.lblFeedLiquidTemperature.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFeedLiquidPressure.AutoSize = true;
			this.lblFeedLiquidPressure.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedLiquidPressure.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidPressure.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedLiquidPressure.Location = new System.Drawing.Point(32, 75));
			this.lblFeedLiquidPressure.Name = "lblFeedLiquidPressure";
			this.lblFeedLiquidPressure.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidPressure.Size = new System.Drawing.Size(61, 13));
			this.lblFeedLiquidPressure.TabIndex = 4;
			this.lblFeedLiquidPressure.Text = "pboil [mbar]";
			this.lblFeedLiquidPressure.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(177, 162));
			this.ControlBox = false;
			this.Controls.Add(this.txtRingPipeTemperature);
			this.Controls.Add(this.txtPressureAtBoilingPoint);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdAccept);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.txtFlashmFoG);
			this.Controls.Add(this.lblFlashmFoG);
			this.Controls.Add(this.lblFeedLiquidTemperature);
			this.Controls.Add(this.lblFeedLiquidPressure);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmCalculateGasFraction";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.Text = "Calc Flash mFoG";
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void cmdAccept_Click(object eventSender, EventArgs eventArgs)
		{
			Hide();
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			mGasFraction = 0.0;
			Hide();
		}

		public void Init(CFeedLiquid aLiquidFeed)
		{
			mLiquidFeed = aLiquidFeed;
			mRingPipeTemperature = new CGUIValue();
			mRingPipeTemperature.Init(mLiquidFeed.RingPipeTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRingPipeTemperature).ConnectUnitTypeLabel(lblFeedLiquidTemperature);
			mPressureAtBoilingPointGui = new CGUIValue();
			mPressureAtBoilingPointGui.Init(mLiquidFeed.PressureAtBoilingPoint, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtPressureAtBoilingPoint).ConnectUnitTypeLabel(lblFeedLiquidPressure);
		}

		public frmCalculateGasFraction()
		{
			base.Disposed += frmCalculateGasFraction_Disposed;
			base.FormClosing += frmCalculateGasFraction_FormClosing;
			InitializeComponent();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		private void frmCalculateGasFraction_Disposed(object sender, EventArgs e)
		{
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void frmCalculateGasFraction_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}
	}
}
