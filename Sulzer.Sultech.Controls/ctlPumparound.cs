using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlPumparound : UserControl
	{
		private IContainer components;

		[AccessedThroughProperty("txtKReqPerKCalc")]
		private Label _txtKReqPerKCalc;

		[AccessedThroughProperty("txtKCalc")]
		private Label _txtKCalc;

		[AccessedThroughProperty("txtKReq")]
		private Label _txtKReq;

		[AccessedThroughProperty("lblKReqPerKCalc")]
		private Label _lblKReqPerKCalc;

		[AccessedThroughProperty("lblKReaKCalcUnit")]
		private Label _lblKReaKCalcUnit;

		[AccessedThroughProperty("lblKCalc")]
		private Label _lblKCalc;

		[AccessedThroughProperty("lblKReq")]
		private Label _lblKReq;

		[AccessedThroughProperty("fraOutput")]
		private GroupBox _fraOutput;

		[AccessedThroughProperty("txtBottomSectionNumber")]
		private TextBox _txtBottomSectionNumber;

		[AccessedThroughProperty("txtTopSectionNumber")]
		private TextBox _txtTopSectionNumber;

		[AccessedThroughProperty("txtDuty")]
		private TextBox _txtDuty;

		[AccessedThroughProperty("txtLiquidBottomTemperature")]
		private TextBox _txtLiquidBottomTemperature;

		[AccessedThroughProperty("txtLiquidTopTemperature")]
		private TextBox _txtLiquidTopTemperature;

		[AccessedThroughProperty("txtGasBottomTemperature")]
		private TextBox _txtGasBottomTemperature;

		[AccessedThroughProperty("txtGasTopTemperature")]
		private TextBox _txtGasTopTemperature;

		[AccessedThroughProperty("lblSection")]
		private Label _lblSection;

		[AccessedThroughProperty("lblDuty")]
		private Label _lblDuty;

		[AccessedThroughProperty("lblLiquid")]
		private Label _lblLiquid;

		[AccessedThroughProperty("lblGas")]
		private Label _lblGas;

		[AccessedThroughProperty("lblTemperature")]
		private Label _lblTemperature;

		[AccessedThroughProperty("lblBottom")]
		private Label _lblBottom;

		[AccessedThroughProperty("lblTop")]
		private Label _lblTop;

		[AccessedThroughProperty("fraInput")]
		private GroupBox _fraInput;

		[AccessedThroughProperty("lblPumparoundNumber")]
		private Label _lblPumparoundNumber;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("ErrorProvider2")]
		private ErrorProvider _ErrorProvider2;

		public string PumparoundId;

		private CPumparound mPumparound;

		private CPumparoundResult mPumparoundResult;

		private CIntegerValue mPumparoundNumber;

		private IErrorHandlerStrategy mErrorHandler;

		private IErrorHandlerStrategy mErrorHandlerResults;

		private CUnitTypeModel mUnitTypeModuel;

		private CIntegerGuiValue mPumparoundNumberGui;

		private CGUIValue mGasTopTemperatureGui;

		private CGUIValue mGasBottomTemperatureGui;

		private CGUIValue mLiquidTopTemperatureGui;

		private CGUIValue mLiquidBottomTemperatureGui;

		private CGUIValue mDutyGui;

		private CIntegerGuiValue mTopSectionNumberGui;

		private CIntegerGuiValue mBottomSectionNumberGui;

		private CGUIValue mKReqGui;

		private CGUIValue mKCalcGui;

		private CGUIValue mKReqPerKCalcGui;

		internal virtual Label txtKReqPerKCalc
		{
			get
			{
				return _txtKReqPerKCalc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtKReqPerKCalc = value;
			}
		}

		internal virtual Label txtKCalc
		{
			get
			{
				return _txtKCalc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtKCalc = value;
			}
		}

		internal virtual Label txtKReq
		{
			get
			{
				return _txtKReq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtKReq = value;
			}
		}

		internal virtual Label lblKReqPerKCalc
		{
			get
			{
				return _lblKReqPerKCalc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblKReqPerKCalc = value;
			}
		}

		internal virtual Label lblKReaKCalcUnit
		{
			get
			{
				return _lblKReaKCalcUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblKReaKCalcUnit = value;
			}
		}

		internal virtual Label lblKCalc
		{
			get
			{
				return _lblKCalc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblKCalc = value;
			}
		}

		internal virtual Label lblKReq
		{
			get
			{
				return _lblKReq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblKReq = value;
			}
		}

		internal virtual GroupBox fraOutput
		{
			get
			{
				return _fraOutput;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraOutput = value;
			}
		}

		internal virtual TextBox txtBottomSectionNumber
		{
			get
			{
				return _txtBottomSectionNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBottomSectionNumber = value;
			}
		}

		internal virtual TextBox txtTopSectionNumber
		{
			get
			{
				return _txtTopSectionNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTopSectionNumber = value;
			}
		}

		internal virtual TextBox txtDuty
		{
			get
			{
				return _txtDuty;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDuty = value;
			}
		}

		internal virtual TextBox txtLiquidBottomTemperature
		{
			get
			{
				return _txtLiquidBottomTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLiquidBottomTemperature = value;
			}
		}

		internal virtual TextBox txtLiquidTopTemperature
		{
			get
			{
				return _txtLiquidTopTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLiquidTopTemperature = value;
			}
		}

		internal virtual TextBox txtGasBottomTemperature
		{
			get
			{
				return _txtGasBottomTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtGasBottomTemperature = value;
			}
		}

		internal virtual TextBox txtGasTopTemperature
		{
			get
			{
				return _txtGasTopTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtGasTopTemperature = value;
			}
		}

		internal virtual Label lblSection
		{
			get
			{
				return _lblSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSection = value;
			}
		}

		internal virtual Label lblDuty
		{
			get
			{
				return _lblDuty;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDuty = value;
			}
		}

		internal virtual Label lblLiquid
		{
			get
			{
				return _lblLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquid = value;
			}
		}

		internal virtual Label lblGas
		{
			get
			{
				return _lblGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGas = value;
			}
		}

		internal virtual Label lblTemperature
		{
			get
			{
				return _lblTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTemperature = value;
			}
		}

		internal virtual Label lblBottom
		{
			get
			{
				return _lblBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBottom = value;
			}
		}

		internal virtual Label lblTop
		{
			get
			{
				return _lblTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTop = value;
			}
		}

		internal virtual GroupBox fraInput
		{
			get
			{
				return _fraInput;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraInput = value;
			}
		}

		internal virtual Label lblPumparoundNumber
		{
			get
			{
				return _lblPumparoundNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPumparoundNumber = value;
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

		internal virtual ErrorProvider ErrorProvider2
		{
			get
			{
				return _ErrorProvider2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ErrorProvider2 = value;
			}
		}

		public CIntegerValue PumparoundNumber => mPumparoundNumber;

		private ctlControlList MyParent => FormAccess.FormPumparound().ctlPumparoundList;

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				UserControl_Terminate();
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.fraOutput = new System.Windows.Forms.GroupBox();
			this.txtKReqPerKCalc = new System.Windows.Forms.Label();
			this.txtKCalc = new System.Windows.Forms.Label();
			this.txtKReq = new System.Windows.Forms.Label();
			this.lblKReqPerKCalc = new System.Windows.Forms.Label();
			this.lblKReaKCalcUnit = new System.Windows.Forms.Label();
			this.lblKCalc = new System.Windows.Forms.Label();
			this.lblKReq = new System.Windows.Forms.Label();
			this.fraInput = new System.Windows.Forms.GroupBox();
			this.txtBottomSectionNumber = new System.Windows.Forms.TextBox();
			this.txtTopSectionNumber = new System.Windows.Forms.TextBox();
			this.txtDuty = new System.Windows.Forms.TextBox();
			this.txtLiquidBottomTemperature = new System.Windows.Forms.TextBox();
			this.txtLiquidTopTemperature = new System.Windows.Forms.TextBox();
			this.txtGasBottomTemperature = new System.Windows.Forms.TextBox();
			this.txtGasTopTemperature = new System.Windows.Forms.TextBox();
			this.lblSection = new System.Windows.Forms.Label();
			this.lblDuty = new System.Windows.Forms.Label();
			this.lblLiquid = new System.Windows.Forms.Label();
			this.lblGas = new System.Windows.Forms.Label();
			this.lblTemperature = new System.Windows.Forms.Label();
			this.lblBottom = new System.Windows.Forms.Label();
			this.lblTop = new System.Windows.Forms.Label();
			this.lblPumparoundNumber = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.ErrorProvider2 = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraOutput.SuspendLayout();
			this.fraInput.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ErrorProvider2).BeginInit();
			this.SuspendLayout();
			this.fraOutput.BackColor = System.Drawing.SystemColors.Control;
			this.fraOutput.Controls.Add(this.txtKReqPerKCalc);
			this.fraOutput.Controls.Add(this.txtKCalc);
			this.fraOutput.Controls.Add(this.txtKReq);
			this.fraOutput.Controls.Add(this.lblKReqPerKCalc);
			this.fraOutput.Controls.Add(this.lblKReaKCalcUnit);
			this.fraOutput.Controls.Add(this.lblKCalc);
			this.fraOutput.Controls.Add(this.lblKReq);
			this.fraOutput.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.fraOutput.Location = new System.Drawing.Point(312, 0));
			this.fraOutput.Name = "fraOutput";
			System.Windows.Forms.Padding padding2 = (this.fraOutput.Padding = new System.Windows.Forms.Padding(0));
			this.fraOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.fraOutput.Size = new System.Drawing.Size(233, 113));
			this.fraOutput.TabIndex = 15;
			this.fraOutput.TabStop = false;
			this.txtKReqPerKCalc.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtKReqPerKCalc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKReqPerKCalc.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtKReqPerKCalc.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtKReqPerKCalc.Location = new System.Drawing.Point(160, 64));
			this.txtKReqPerKCalc.Name = "txtKReqPerKCalc";
			this.txtKReqPerKCalc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtKReqPerKCalc.Size = new System.Drawing.Size(50, 21));
			this.txtKReqPerKCalc.TabIndex = 23;
			this.txtKCalc.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtKCalc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKCalc.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtKCalc.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtKCalc.Location = new System.Drawing.Point(88, 64));
			this.txtKCalc.Name = "txtKCalc";
			this.txtKCalc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtKCalc.Size = new System.Drawing.Size(50, 21));
			this.txtKCalc.TabIndex = 22;
			this.txtKReq.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtKReq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKReq.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtKReq.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtKReq.Location = new System.Drawing.Point(16, 64));
			this.txtKReq.Name = "txtKReq";
			this.txtKReq.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtKReq.Size = new System.Drawing.Size(50, 21));
			this.txtKReq.TabIndex = 21;
			this.lblKReqPerKCalc.AutoSize = true;
			this.lblKReqPerKCalc.BackColor = System.Drawing.SystemColors.Control;
			this.lblKReqPerKCalc.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblKReqPerKCalc.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblKReqPerKCalc.Location = new System.Drawing.Point(160, 16));
			this.lblKReqPerKCalc.Name = "lblKReqPerKCalc";
			this.lblKReqPerKCalc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblKReqPerKCalc.Size = new System.Drawing.Size(65, 13));
			this.lblKReqPerKCalc.TabIndex = 20;
			this.lblKReqPerKCalc.Text = "kreq / kcalc";
			this.lblKReaKCalcUnit.AutoSize = true;
			this.lblKReaKCalcUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblKReaKCalcUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblKReaKCalcUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblKReaKCalcUnit.Location = new System.Drawing.Point(16, 32));
			this.lblKReaKCalcUnit.Name = "lblKReaKCalcUnit";
			this.lblKReaKCalcUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblKReaKCalcUnit.Size = new System.Drawing.Size(53, 13));
			this.lblKReaKCalcUnit.TabIndex = 19;
			this.lblKReaKCalcUnit.Text = "[W/m3°k]";
			this.lblKReaKCalcUnit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblKCalc.AutoSize = true;
			this.lblKCalc.BackColor = System.Drawing.SystemColors.Control;
			this.lblKCalc.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblKCalc.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblKCalc.Location = new System.Drawing.Point(88, 16));
			this.lblKCalc.Name = "lblKCalc";
			this.lblKCalc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblKCalc.Size = new System.Drawing.Size(33, 13));
			this.lblKCalc.TabIndex = 18;
			this.lblKCalc.Text = "kcalc";
			this.lblKCalc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblKReq.AutoSize = true;
			this.lblKReq.BackColor = System.Drawing.SystemColors.Control;
			this.lblKReq.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblKReq.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblKReq.Location = new System.Drawing.Point(16, 16));
			this.lblKReq.Name = "lblKReq";
			this.lblKReq.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblKReq.Size = new System.Drawing.Size(28, 13));
			this.lblKReq.TabIndex = 17;
			this.lblKReq.Text = "kreq";
			this.lblKReq.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.fraInput.BackColor = System.Drawing.SystemColors.Control;
			this.fraInput.Controls.Add(this.txtBottomSectionNumber);
			this.fraInput.Controls.Add(this.txtTopSectionNumber);
			this.fraInput.Controls.Add(this.txtDuty);
			this.fraInput.Controls.Add(this.txtLiquidBottomTemperature);
			this.fraInput.Controls.Add(this.txtLiquidTopTemperature);
			this.fraInput.Controls.Add(this.txtGasBottomTemperature);
			this.fraInput.Controls.Add(this.txtGasTopTemperature);
			this.fraInput.Controls.Add(this.lblSection);
			this.fraInput.Controls.Add(this.lblDuty);
			this.fraInput.Controls.Add(this.lblLiquid);
			this.fraInput.Controls.Add(this.lblGas);
			this.fraInput.Controls.Add(this.lblTemperature);
			this.fraInput.Controls.Add(this.lblBottom);
			this.fraInput.Controls.Add(this.lblTop);
			this.fraInput.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraInput.Location = new System.Drawing.Point(40, 0));
			this.fraInput.Name = "fraInput";
			padding2 = (this.fraInput.Padding = new System.Windows.Forms.Padding(0));
			this.fraInput.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraInput.Size = new System.Drawing.Size(265, 113));
			this.fraInput.TabIndex = 1;
			this.fraInput.TabStop = false;
			this.txtBottomSectionNumber.AcceptsReturn = true;
			this.txtBottomSectionNumber.BackColor = System.Drawing.SystemColors.Window;
			this.txtBottomSectionNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBottomSectionNumber.ForeColor = System.Drawing.SystemColors.WindowText;
			this.txtBottomSectionNumber.ImeMode = System.Windows.Forms.ImeMode.Off;
			point2 = (this.txtBottomSectionNumber.Location = new System.Drawing.Point(48, 80));
			this.txtBottomSectionNumber.MaxLength = 2;
			this.txtBottomSectionNumber.Name = "txtBottomSectionNumber";
			this.txtBottomSectionNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBottomSectionNumber.Size = new System.Drawing.Size(25, 20));
			this.txtBottomSectionNumber.TabIndex = 3;
			this.txtTopSectionNumber.AcceptsReturn = true;
			this.txtTopSectionNumber.BackColor = System.Drawing.SystemColors.Window;
			this.txtTopSectionNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTopSectionNumber.ForeColor = System.Drawing.SystemColors.WindowText;
			this.txtTopSectionNumber.ImeMode = System.Windows.Forms.ImeMode.Off;
			point2 = (this.txtTopSectionNumber.Location = new System.Drawing.Point(48, 56));
			this.txtTopSectionNumber.MaxLength = 2;
			this.txtTopSectionNumber.Name = "txtTopSectionNumber";
			this.txtTopSectionNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTopSectionNumber.Size = new System.Drawing.Size(25, 20));
			this.txtTopSectionNumber.TabIndex = 2;
			this.txtDuty.AcceptsReturn = true;
			this.txtDuty.BackColor = System.Drawing.SystemColors.Window;
			this.txtDuty.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDuty.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDuty.Location = new System.Drawing.Point(192, 64));
			this.txtDuty.MaxLength = 9;
			this.txtDuty.Name = "txtDuty";
			this.txtDuty.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDuty.Size = new System.Drawing.Size(50, 20));
			this.txtDuty.TabIndex = 8;
			this.txtLiquidBottomTemperature.AcceptsReturn = true;
			this.txtLiquidBottomTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidBottomTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidBottomTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidBottomTemperature.Location = new System.Drawing.Point(136, 80));
			this.txtLiquidBottomTemperature.MaxLength = 9;
			this.txtLiquidBottomTemperature.Name = "txtLiquidBottomTemperature";
			this.txtLiquidBottomTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidBottomTemperature.Size = new System.Drawing.Size(50, 20));
			this.txtLiquidBottomTemperature.TabIndex = 7;
			this.txtLiquidTopTemperature.AcceptsReturn = true;
			this.txtLiquidTopTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidTopTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidTopTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidTopTemperature.Location = new System.Drawing.Point(136, 56));
			this.txtLiquidTopTemperature.MaxLength = 9;
			this.txtLiquidTopTemperature.Name = "txtLiquidTopTemperature";
			this.txtLiquidTopTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidTopTemperature.Size = new System.Drawing.Size(50, 20));
			this.txtLiquidTopTemperature.TabIndex = 6;
			this.txtGasBottomTemperature.AcceptsReturn = true;
			this.txtGasBottomTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasBottomTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasBottomTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasBottomTemperature.Location = new System.Drawing.Point(80, 80));
			this.txtGasBottomTemperature.MaxLength = 9;
			this.txtGasBottomTemperature.Name = "txtGasBottomTemperature";
			this.txtGasBottomTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasBottomTemperature.Size = new System.Drawing.Size(50, 20));
			this.txtGasBottomTemperature.TabIndex = 5;
			this.txtGasTopTemperature.AcceptsReturn = true;
			this.txtGasTopTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasTopTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasTopTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasTopTemperature.Location = new System.Drawing.Point(80, 56));
			this.txtGasTopTemperature.MaxLength = 9;
			this.txtGasTopTemperature.Name = "txtGasTopTemperature";
			this.txtGasTopTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasTopTemperature.Size = new System.Drawing.Size(50, 20));
			this.txtGasTopTemperature.TabIndex = 4;
			this.lblSection.AutoSize = true;
			this.lblSection.BackColor = System.Drawing.SystemColors.Control;
			this.lblSection.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSection.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSection.Location = new System.Drawing.Point(48, 40));
			this.lblSection.Name = "lblSection";
			this.lblSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSection.Size = new System.Drawing.Size(26, 13));
			this.lblSection.TabIndex = 16;
			this.lblSection.Text = "Sec";
			this.lblDuty.AutoSize = true;
			this.lblDuty.BackColor = System.Drawing.SystemColors.Control;
			this.lblDuty.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDuty.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDuty.Location = new System.Drawing.Point(192, 16));
			this.lblDuty.Name = "lblDuty";
			this.lblDuty.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDuty.Size = new System.Drawing.Size(55, 13));
			this.lblDuty.TabIndex = 14;
			this.lblDuty.Text = "Duty [kW]";
			this.lblLiquid.AutoSize = true;
			this.lblLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquid.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblLiquid.Location = new System.Drawing.Point(136, 40));
			this.lblLiquid.Name = "lblLiquid";
			this.lblLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquid.Size = new System.Drawing.Size(35, 13));
			this.lblLiquid.TabIndex = 13;
			this.lblLiquid.Text = "Liquid";
			this.lblLiquid.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblGas.AutoSize = true;
			this.lblGas.BackColor = System.Drawing.SystemColors.Control;
			this.lblGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGas.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblGas.Location = new System.Drawing.Point(80, 40));
			this.lblGas.Name = "lblGas";
			this.lblGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGas.Size = new System.Drawing.Size(26, 13));
			this.lblGas.TabIndex = 12;
			this.lblGas.Text = "Gas";
			this.lblGas.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblTemperature.AutoSize = true;
			this.lblTemperature.BackColor = System.Drawing.SystemColors.Control;
			this.lblTemperature.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTemperature.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTemperature.Location = new System.Drawing.Point(80, 16));
			this.lblTemperature.Name = "lblTemperature";
			this.lblTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTemperature.Size = new System.Drawing.Size(87, 13));
			this.lblTemperature.TabIndex = 11;
			this.lblTemperature.Text = "Temperature [°C]";
			this.lblTemperature.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblBottom.AutoSize = true;
			this.lblBottom.BackColor = System.Drawing.SystemColors.Control;
			this.lblBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBottom.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBottom.Location = new System.Drawing.Point(4, 80));
			this.lblBottom.Name = "lblBottom";
			this.lblBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBottom.Size = new System.Drawing.Size(40, 13));
			this.lblBottom.TabIndex = 10;
			this.lblBottom.Text = "Bottom";
			this.lblBottom.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblTop.AutoSize = true;
			this.lblTop.BackColor = System.Drawing.SystemColors.Control;
			this.lblTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTop.Location = new System.Drawing.Point(4, 56));
			this.lblTop.Name = "lblTop";
			this.lblTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTop.Size = new System.Drawing.Size(26, 13));
			this.lblTop.TabIndex = 9;
			this.lblTop.Text = "Top";
			this.lblTop.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblPumparoundNumber.BackColor = System.Drawing.SystemColors.Control;
			this.lblPumparoundNumber.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblPumparoundNumber.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPumparoundNumber.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPumparoundNumber.Location = new System.Drawing.Point(8, 24));
			this.lblPumparoundNumber.Name = "lblPumparoundNumber";
			this.lblPumparoundNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPumparoundNumber.Size = new System.Drawing.Size(17, 27));
			this.lblPumparoundNumber.TabIndex = 0;
			this.lblPumparoundNumber.Text = "1";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.ErrorProvider2.BlinkRate = 0;
			this.ErrorProvider2.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.ErrorProvider2.ContainerControl = this;
			this.Controls.Add(this.fraOutput);
			this.Controls.Add(this.fraInput);
			this.Controls.Add(this.lblPumparoundNumber);
			this.Name = "ctlPumparound";
			size2 = (this.Size = new System.Drawing.Size(559, 125));
			this.fraOutput.ResumeLayout(false);
			this.fraOutput.PerformLayout();
			this.fraInput.ResumeLayout(false);
			this.fraInput.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ErrorProvider2).EndInit();
			this.ResumeLayout(false);
		}

		public ctlPumparound()
		{
			base.Disposed += ctlPumparound_Disposed;
			base.Enter += ctlPumparound_Enter;
			base.Leave += ctlPumparound_Leave;
			InitializeComponent();
			UserControl_Initialize();
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mPumparoundNumberGui = new CIntegerGuiValue();
			mPumparoundNumberGui.Init(mPumparoundNumber, mErrorHandler).ConnectLabel(lblPumparoundNumber, aUserCanChange: false, delegate
			{
				lblPumparoundNumber_Change();
			});
			mGasTopTemperatureGui = new CGUIValue();
			mGasTopTemperatureGui.Init(mPumparound.GasTopTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasTopTemperature, txtGasTopTemperature_Leave).ConnectUnitTypeLabel(lblTemperature);
			mGasBottomTemperatureGui = new CGUIValue();
			mGasBottomTemperatureGui.Init(mPumparound.GasBottomTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasBottomTemperature, txtGasBottomTemperature_Leave);
			mLiquidTopTemperatureGui = new CGUIValue();
			mLiquidTopTemperatureGui.Init(mPumparound.LiquidTopTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidTopTemperature, txtLiquidTopTemperature_Leave);
			mLiquidBottomTemperatureGui = new CGUIValue();
			mLiquidBottomTemperatureGui.Init(mPumparound.LiquidBottomTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidBottomTemperature, txtLiquidBottomTemperature_Leave);
			mDutyGui = new CGUIValue();
			mDutyGui.Init(mPumparound.Duty, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDuty, txtDuty_Leave).ConnectUnitTypeLabel(lblDuty);
			mTopSectionNumberGui = new CIntegerGuiValue();
			mTopSectionNumberGui.Init(mPumparound.TopSectionNumber, mErrorHandler).ConnectTextBox(txtTopSectionNumber, txtTopSectionNumber_Leave);
			mBottomSectionNumberGui = new CIntegerGuiValue();
			mBottomSectionNumberGui.Init(mPumparound.BottomSectionNumber, mErrorHandler).ConnectTextBox(txtBottomSectionNumber, txtBottomSectionNumber_Leave);
			mKReqGui = new CGUIValue();
			mKReqGui.Init(mPumparoundResult.KReq, mErrorHandlerResults, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtKReq).ConnectUnitTypeLabel(lblKReaKCalcUnit);
			mKCalcGui = new CGUIValue();
			mKCalcGui.Init(mPumparoundResult.KCalc, mErrorHandlerResults, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtKCalc);
			mKReqPerKCalcGui = new CGUIValue();
			mKReqPerKCalcGui.Init(mPumparoundResult.KReqPerKCalc, mErrorHandlerResults, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtKReqPerKCalc);
			if (mUnitTypeModuel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				lblKReaKCalcUnit.Text = "[BTU/ft^3*h*°F]";
			}
			else
			{
				lblKReaKCalcUnit.Text = "[W/m^3*K]";
			}
		}

		private void fraInput_Click()
		{
			Focus();
		}

		private void fraOutput_Click()
		{
			Focus();
		}

		private void lblPumparoundNumber_Change()
		{
			double num = mdlSupport.TextWidth(lblPumparoundNumber.Text, Font, CreateGraphics());
			lblPumparoundNumber.Width = checked((int)Math.Round(num + 14.0));
		}

		private void txtBottomSectionNumber_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtDuty_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtGasBottomTemperature_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtGasTopTemperature_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidBottomTemperature_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidTopTemperature_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtTopSectionNumber_Leave(object eventSender, EventArgs eventArgs)
		{
			if ((Operators.CompareString(txtBottomSectionNumber.Text, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(txtTopSectionNumber.Text, string.Empty, TextCompare: false) != 0) & (Conversion.Val(txtBottomSectionNumber.Text) < Conversion.Val(txtTopSectionNumber.Text)))
			{
				mPumparound.BottomSectionNumber.set_RawValue(aForceThrough: false, checked((short)Math.Round(Conversion.Val(txtTopSectionNumber.Text))));
			}
			DoCalculation();
		}

		private void DoCalculation()
		{
			mErrorHandler.ResetErrors(new Control[7] { txtTopSectionNumber, txtBottomSectionNumber, txtDuty, txtLiquidTopTemperature, txtLiquidBottomTemperature, txtGasTopTemperature, txtGasBottomTemperature });
			mErrorHandlerResults.ResetErrors(new Control[3] { lblKReq, lblKCalc, lblKReqPerKCalc });
			DoCalculate();
		}

		private void DoCalculate()
		{
			mdlPumparound.CalculatePumparound(mPumparound, mPumparoundResult);
		}

		private void ctlPumparound_Disposed(object sender, EventArgs e)
		{
		}

		private void ctlPumparound_Enter(object eventSender, EventArgs eventArgs)
		{
			if (MyParent != null)
			{
				MyParent.SetCurrentControl(this);
			}
			lblPumparoundNumber.BackColor = Color.Yellow;
		}

		public void Init(CPumparound aPumparound, CPumparoundResult aPumparoundResult)
		{
			mPumparound = aPumparound;
			mPumparoundResult = aPumparoundResult;
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, ErrorProvider2);
			mErrorHandlerResults = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, ErrorProvider2);
			InitComponent();
		}

		private void UserControl_Initialize()
		{
			mUnitTypeModuel = mdlSulcolGlobals.UnitTypeModel;
			mPumparoundNumber = new CIntegerValue();
		}

		private void ctlPumparound_Leave(object eventSender, EventArgs eventArgs)
		{
			lblPumparoundNumber.BackColor = ColorTranslator.FromOle(-2147483633);
			DoCalculation();
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mPumparoundNumberGui);
			mPumparoundNumberGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasTopTemperatureGui);
			mGasTopTemperatureGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasBottomTemperatureGui);
			mGasBottomTemperatureGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidTopTemperatureGui);
			mLiquidTopTemperatureGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidBottomTemperatureGui);
			mLiquidBottomTemperatureGui = null;
			ClassExtensions.DisposeIfNotNothing(mDutyGui);
			mDutyGui = null;
			ClassExtensions.DisposeIfNotNothing(mTopSectionNumberGui);
			mTopSectionNumberGui = null;
			ClassExtensions.DisposeIfNotNothing(mBottomSectionNumberGui);
			mBottomSectionNumberGui = null;
			ClassExtensions.DisposeIfNotNothing(mKReqGui);
			mKReqGui = null;
			ClassExtensions.DisposeIfNotNothing(mKCalcGui);
			mKCalcGui = null;
			ClassExtensions.DisposeIfNotNothing(mKReqPerKCalcGui);
			mKReqPerKCalcGui = null;
		}

		private void UserControl_Terminate()
		{
			DisposeGuiValues();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			ClassExtensions.DisposeIfNotNothing(mErrorHandlerResults);
			mErrorHandlerResults = null;
		}
	}
}
