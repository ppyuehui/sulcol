using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlDrawoffs : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("ctrlBlend")]
		private ctrlBlend _ctrlBlend;

		[AccessedThroughProperty("cboDrawoffGas")]
		private ComboBox _cboDrawoffGas;

		[AccessedThroughProperty("cboDrawoffLiquid")]
		private ComboBox _cboDrawoffLiquid;

		[AccessedThroughProperty("lblDrawoffLiquidDiam")]
		private Label _lblDrawoffLiquidDiam;

		[AccessedThroughProperty("lblDrawoffGasDiam")]
		private Label _lblDrawoffGasDiam;

		[AccessedThroughProperty("lblDrawoffDiameter")]
		private Label _lblDrawoffDiameter;

		[AccessedThroughProperty("LabelGas")]
		private Label _LabelGas;

		[AccessedThroughProperty("Label61")]
		private Label _Label61;

		[AccessedThroughProperty("fraDrawoffs")]
		private Panel _fraDrawoffs;

		[AccessedThroughProperty("txtLiquidSideStreamDensity")]
		private TextBox _txtLiquidSideStreamDensity;

		[AccessedThroughProperty("txtLiquidSideStreamRate")]
		private TextBox _txtLiquidSideStreamRate;

		[AccessedThroughProperty("_cmdOk_2")]
		private Button __cmdOk_2;

		[AccessedThroughProperty("lblLiquidSideStreamDensity")]
		private Label _lblLiquidSideStreamDensity;

		[AccessedThroughProperty("lblLiquidSideStreamRate")]
		private Label _lblLiquidSideStreamRate;

		[AccessedThroughProperty("fraLiquidDrawoff")]
		private GroupBox _fraLiquidDrawoff;

		[AccessedThroughProperty("txtVapourSideStreamDensity")]
		private TextBox _txtVapourSideStreamDensity;

		[AccessedThroughProperty("txtVapourSideStreamRate")]
		private TextBox _txtVapourSideStreamRate;

		[AccessedThroughProperty("_cmdOk_3")]
		private Button __cmdOk_3;

		[AccessedThroughProperty("lblVapourSideStreamRate")]
		private Label _lblVapourSideStreamRate;

		[AccessedThroughProperty("lblVapourSideStreamDensity")]
		private Label _lblVapourSideStreamDensity;

		[AccessedThroughProperty("fraGasDrawoff")]
		private GroupBox _fraGasDrawoff;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		private CSection mSection;

		private InternalBase mDrawoffGasInternal;

		private InternalBase mDrawoffLiquidInternal;

		private CDrawoffGas mDrawoffGas;

		private CDrawoffLiquid mDrawoffLiquid;

		private CStringValue mDistributorType;

		[AccessedThroughProperty("mCollectorType")]
		private CStringValue _mCollectorType;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		[AccessedThroughProperty("mTraySpacing")]
		private CValue _mTraySpacing;

		[AccessedThroughProperty("mDrawoffGasTypeGui")]
		private CStringGuiValue _mDrawoffGasTypeGui;

		[AccessedThroughProperty("mDrawoffLiquidTypeGui")]
		private CStringGuiValue _mDrawoffLiquidTypeGui;

		[AccessedThroughProperty("mDrawoffGasDiamGui")]
		private CGUIValue _mDrawoffGasDiamGui;

		[AccessedThroughProperty("mDrawoffLiquidDiamGui")]
		private CGUIValue _mDrawoffLiquidDiamGui;

		private CGUIValue mLiquidDrawoffRateGui;

		private CGUIValue mLiquidDrawOffDensityGui;

		private CGUIValue mVapourDrawoffRateGui;

		private CGUIValue mVapourDrawoffDensityGui;

		private IErrorHandlerStrategy mErrorHandler;

		internal virtual ctrlBlend ctrlBlend
		{
			get
			{
				return _ctrlBlend;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctrlBlend = value;
			}
		}

		internal virtual ComboBox cboDrawoffGas
		{
			get
			{
				return _cboDrawoffGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboDrawoffGas = value;
			}
		}

		internal virtual ComboBox cboDrawoffLiquid
		{
			get
			{
				return _cboDrawoffLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboDrawoffLiquid = value;
			}
		}

		internal virtual Label lblDrawoffLiquidDiam
		{
			get
			{
				return _lblDrawoffLiquidDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawoffLiquidDiam = value;
			}
		}

		internal virtual Label lblDrawoffGasDiam
		{
			get
			{
				return _lblDrawoffGasDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawoffGasDiam = value;
			}
		}

		internal virtual Label lblDrawoffDiameter
		{
			get
			{
				return _lblDrawoffDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawoffDiameter = value;
			}
		}

		internal virtual Label LabelGas
		{
			get
			{
				return _LabelGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelGas = value;
			}
		}

		internal virtual Label Label61
		{
			get
			{
				return _Label61;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label61 = value;
			}
		}

		internal virtual Panel fraDrawoffs
		{
			get
			{
				return _fraDrawoffs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDrawoffs = value;
			}
		}

		internal virtual TextBox txtLiquidSideStreamDensity
		{
			get
			{
				return _txtLiquidSideStreamDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidsidestreamDensity_DoubleClick;
				if (_txtLiquidSideStreamDensity != null)
				{
					_txtLiquidSideStreamDensity.DoubleClick -= value2;
				}
				_txtLiquidSideStreamDensity = value;
				if (_txtLiquidSideStreamDensity != null)
				{
					_txtLiquidSideStreamDensity.DoubleClick += value2;
				}
			}
		}

		internal virtual TextBox txtLiquidSideStreamRate
		{
			get
			{
				return _txtLiquidSideStreamRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidsidestreamRate_DoubleClick;
				if (_txtLiquidSideStreamRate != null)
				{
					_txtLiquidSideStreamRate.DoubleClick -= value2;
				}
				_txtLiquidSideStreamRate = value;
				if (_txtLiquidSideStreamRate != null)
				{
					_txtLiquidSideStreamRate.DoubleClick += value2;
				}
			}
		}

		internal virtual Button _cmdOk_2
		{
			get
			{
				return __cmdOk_2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (__cmdOk_2 != null)
				{
					__cmdOk_2.Click -= value2;
				}
				__cmdOk_2 = value;
				if (__cmdOk_2 != null)
				{
					__cmdOk_2.Click += value2;
				}
			}
		}

		internal virtual Label lblLiquidSideStreamDensity
		{
			get
			{
				return _lblLiquidSideStreamDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidSideStreamDensity = value;
			}
		}

		internal virtual Label lblLiquidSideStreamRate
		{
			get
			{
				return _lblLiquidSideStreamRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidSideStreamRate = value;
			}
		}

		internal virtual GroupBox fraLiquidDrawoff
		{
			get
			{
				return _fraLiquidDrawoff;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraLiquidDrawoff = value;
			}
		}

		internal virtual TextBox txtVapourSideStreamDensity
		{
			get
			{
				return _txtVapourSideStreamDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtVapoursidestreamDensity_DoubleClick;
				if (_txtVapourSideStreamDensity != null)
				{
					_txtVapourSideStreamDensity.DoubleClick -= value2;
				}
				_txtVapourSideStreamDensity = value;
				if (_txtVapourSideStreamDensity != null)
				{
					_txtVapourSideStreamDensity.DoubleClick += value2;
				}
			}
		}

		internal virtual TextBox txtVapourSideStreamRate
		{
			get
			{
				return _txtVapourSideStreamRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtVapourSidestreamRate_DoubleClick;
				if (_txtVapourSideStreamRate != null)
				{
					_txtVapourSideStreamRate.DoubleClick -= value2;
				}
				_txtVapourSideStreamRate = value;
				if (_txtVapourSideStreamRate != null)
				{
					_txtVapourSideStreamRate.DoubleClick += value2;
				}
			}
		}

		internal virtual Button _cmdOk_3
		{
			get
			{
				return __cmdOk_3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (__cmdOk_3 != null)
				{
					__cmdOk_3.Click -= value2;
				}
				__cmdOk_3 = value;
				if (__cmdOk_3 != null)
				{
					__cmdOk_3.Click += value2;
				}
			}
		}

		internal virtual Label lblVapourSideStreamRate
		{
			get
			{
				return _lblVapourSideStreamRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVapourSideStreamRate = value;
			}
		}

		internal virtual Label lblVapourSideStreamDensity
		{
			get
			{
				return _lblVapourSideStreamDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVapourSideStreamDensity = value;
			}
		}

		internal virtual GroupBox fraGasDrawoff
		{
			get
			{
				return _fraGasDrawoff;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraGasDrawoff = value;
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

		private virtual CStringValue mCollectorType
		{
			get
			{
				return _mCollectorType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringValue.ChangedEventHandler obj = mCollectorType_Changed;
				if (_mCollectorType != null)
				{
					_mCollectorType.Changed -= obj;
				}
				_mCollectorType = value;
				if (_mCollectorType != null)
				{
					_mCollectorType.Changed += obj;
				}
			}
		}

		private virtual CValue mDiameter
		{
			get
			{
				return _mDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mDiameter_Changed;
				if (_mDiameter != null)
				{
					_mDiameter.Changed -= obj;
				}
				_mDiameter = value;
				if (_mDiameter != null)
				{
					_mDiameter.Changed += obj;
				}
			}
		}

		private virtual CValue mTraySpacing
		{
			get
			{
				return _mTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mDiameter_Changed;
				if (_mTraySpacing != null)
				{
					_mTraySpacing.Changed -= obj;
				}
				_mTraySpacing = value;
				if (_mTraySpacing != null)
				{
					_mTraySpacing.Changed += obj;
				}
			}
		}

		private virtual CStringGuiValue mDrawoffGasTypeGui
		{
			get
			{
				return _mDrawoffGasTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mDrawoffGasTypeGui_Click;
				if (_mDrawoffGasTypeGui != null)
				{
					_mDrawoffGasTypeGui.Click -= obj;
				}
				_mDrawoffGasTypeGui = value;
				if (_mDrawoffGasTypeGui != null)
				{
					_mDrawoffGasTypeGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mDrawoffLiquidTypeGui
		{
			get
			{
				return _mDrawoffLiquidTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mDrawoffLiquidTypeGui_Click;
				if (_mDrawoffLiquidTypeGui != null)
				{
					_mDrawoffLiquidTypeGui.Click -= obj;
				}
				_mDrawoffLiquidTypeGui = value;
				if (_mDrawoffLiquidTypeGui != null)
				{
					_mDrawoffLiquidTypeGui.Click += obj;
				}
			}
		}

		private virtual CGUIValue mDrawoffGasDiamGui
		{
			get
			{
				return _mDrawoffGasDiamGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mDrawoffGasDiamGui_CalculationRequired;
				if (_mDrawoffGasDiamGui != null)
				{
					_mDrawoffGasDiamGui.CalculationRequired -= obj;
				}
				_mDrawoffGasDiamGui = value;
				if (_mDrawoffGasDiamGui != null)
				{
					_mDrawoffGasDiamGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mDrawoffLiquidDiamGui
		{
			get
			{
				return _mDrawoffLiquidDiamGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mDrawoffLiquidDiamGui_CalculationRequired;
				if (_mDrawoffLiquidDiamGui != null)
				{
					_mDrawoffLiquidDiamGui.CalculationRequired -= obj;
				}
				_mDrawoffLiquidDiamGui = value;
				if (_mDrawoffLiquidDiamGui != null)
				{
					_mDrawoffLiquidDiamGui.CalculationRequired += obj;
				}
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
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.ctrlBlend = new Sulzer.Sultech.Controls.ctrlBlend();
			this.fraDrawoffs = new System.Windows.Forms.Panel();
			this.cboDrawoffGas = new System.Windows.Forms.ComboBox();
			this.cboDrawoffLiquid = new System.Windows.Forms.ComboBox();
			this.lblDrawoffLiquidDiam = new System.Windows.Forms.Label();
			this.lblDrawoffGasDiam = new System.Windows.Forms.Label();
			this.lblDrawoffDiameter = new System.Windows.Forms.Label();
			this.LabelGas = new System.Windows.Forms.Label();
			this.Label61 = new System.Windows.Forms.Label();
			this.fraLiquidDrawoff = new System.Windows.Forms.GroupBox();
			this.txtLiquidSideStreamDensity = new System.Windows.Forms.TextBox();
			this.txtLiquidSideStreamRate = new System.Windows.Forms.TextBox();
			this._cmdOk_2 = new System.Windows.Forms.Button();
			this.lblLiquidSideStreamDensity = new System.Windows.Forms.Label();
			this.lblLiquidSideStreamRate = new System.Windows.Forms.Label();
			this.fraGasDrawoff = new System.Windows.Forms.GroupBox();
			this.txtVapourSideStreamDensity = new System.Windows.Forms.TextBox();
			this.txtVapourSideStreamRate = new System.Windows.Forms.TextBox();
			this._cmdOk_3 = new System.Windows.Forms.Button();
			this.lblVapourSideStreamRate = new System.Windows.Forms.Label();
			this.lblVapourSideStreamDensity = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraDrawoffs.SuspendLayout();
			this.fraLiquidDrawoff.SuspendLayout();
			this.fraGasDrawoff.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.ctrlBlend.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			System.Drawing.Point point2 = (this.ctrlBlend.Location = new System.Drawing.Point(96, 95));
			this.ctrlBlend.Name = "ctrlBlend";
			System.Drawing.Size size2 = (this.ctrlBlend.Size = new System.Drawing.Size(57, 18));
			this.ctrlBlend.TabIndex = 17;
			this.fraDrawoffs.BackColor = System.Drawing.SystemColors.Control;
			this.fraDrawoffs.Controls.Add(this.cboDrawoffGas);
			this.fraDrawoffs.Controls.Add(this.cboDrawoffLiquid);
			this.fraDrawoffs.Controls.Add(this.lblDrawoffLiquidDiam);
			this.fraDrawoffs.Controls.Add(this.lblDrawoffGasDiam);
			this.fraDrawoffs.Controls.Add(this.lblDrawoffDiameter);
			this.fraDrawoffs.Controls.Add(this.LabelGas);
			this.fraDrawoffs.Controls.Add(this.Label61);
			this.fraDrawoffs.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraDrawoffs.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraDrawoffs.Location = new System.Drawing.Point(0, 0));
			this.fraDrawoffs.Name = "fraDrawoffs";
			this.fraDrawoffs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraDrawoffs.Size = new System.Drawing.Size(153, 89));
			this.fraDrawoffs.TabIndex = 0;
			this.fraDrawoffs.Text = "Streams";
			this.cboDrawoffGas.BackColor = System.Drawing.SystemColors.Window;
			this.cboDrawoffGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDrawoffGas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDrawoffGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDrawoffGas.Location = new System.Drawing.Point(34, 16));
			this.cboDrawoffGas.Name = "cboDrawoffGas";
			this.cboDrawoffGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDrawoffGas.Size = new System.Drawing.Size(74, 21));
			this.cboDrawoffGas.TabIndex = 1;
			this.cboDrawoffLiquid.BackColor = System.Drawing.SystemColors.Window;
			this.cboDrawoffLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDrawoffLiquid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDrawoffLiquid.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDrawoffLiquid.Location = new System.Drawing.Point(34, 40));
			this.cboDrawoffLiquid.Name = "cboDrawoffLiquid";
			this.cboDrawoffLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDrawoffLiquid.Size = new System.Drawing.Size(74, 21));
			this.cboDrawoffLiquid.TabIndex = 2;
			this.lblDrawoffLiquidDiam.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDrawoffLiquidDiam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDrawoffLiquidDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawoffLiquidDiam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDrawoffLiquidDiam.Location = new System.Drawing.Point(112, 42));
			this.lblDrawoffLiquidDiam.Name = "lblDrawoffLiquidDiam";
			this.lblDrawoffLiquidDiam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawoffLiquidDiam.Size = new System.Drawing.Size(37, 17));
			this.lblDrawoffLiquidDiam.TabIndex = 20;
			this.lblDrawoffLiquidDiam.Text = "0";
			this.lblDrawoffGasDiam.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDrawoffGasDiam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDrawoffGasDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawoffGasDiam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDrawoffGasDiam.Location = new System.Drawing.Point(112, 18));
			this.lblDrawoffGasDiam.Name = "lblDrawoffGasDiam";
			this.lblDrawoffGasDiam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawoffGasDiam.Size = new System.Drawing.Size(37, 17));
			this.lblDrawoffGasDiam.TabIndex = 19;
			this.lblDrawoffGasDiam.Text = "0";
			this.lblDrawoffDiameter.AutoSize = true;
			this.lblDrawoffDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblDrawoffDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawoffDiameter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDrawoffDiameter.Location = new System.Drawing.Point(101, 0));
			this.lblDrawoffDiameter.Name = "lblDrawoffDiameter";
			this.lblDrawoffDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawoffDiameter.Size = new System.Drawing.Size(49, 13));
			this.lblDrawoffDiameter.TabIndex = 18;
			this.lblDrawoffDiameter.Text = "Diam [...]";
			this.LabelGas.AutoSize = true;
			this.LabelGas.BackColor = System.Drawing.SystemColors.Control;
			this.LabelGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelGas.Location = new System.Drawing.Point(1, 19));
			this.LabelGas.Name = "LabelGas";
			this.LabelGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelGas.Size = new System.Drawing.Size(26, 13));
			this.LabelGas.TabIndex = 4;
			this.LabelGas.Text = "Gas";
			this.Label61.AutoSize = true;
			this.Label61.BackColor = System.Drawing.SystemColors.Control;
			this.Label61.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label61.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label61.Location = new System.Drawing.Point(1, 43));
			this.Label61.Name = "Label61";
			this.Label61.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label61.Size = new System.Drawing.Size(35, 13));
			this.Label61.TabIndex = 3;
			this.Label61.Text = "Liquid";
			this.fraLiquidDrawoff.BackColor = System.Drawing.SystemColors.Control;
			this.fraLiquidDrawoff.Controls.Add(this.txtLiquidSideStreamDensity);
			this.fraLiquidDrawoff.Controls.Add(this.txtLiquidSideStreamRate);
			this.fraLiquidDrawoff.Controls.Add(this._cmdOk_2);
			this.fraLiquidDrawoff.Controls.Add(this.lblLiquidSideStreamDensity);
			this.fraLiquidDrawoff.Controls.Add(this.lblLiquidSideStreamRate);
			this.fraLiquidDrawoff.Enabled = false;
			this.fraLiquidDrawoff.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraLiquidDrawoff.Location = new System.Drawing.Point(176, 8));
			this.fraLiquidDrawoff.Name = "fraLiquidDrawoff";
			System.Windows.Forms.Padding padding2 = (this.fraLiquidDrawoff.Padding = new System.Windows.Forms.Padding(0));
			this.fraLiquidDrawoff.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraLiquidDrawoff.Size = new System.Drawing.Size(203, 105));
			this.fraLiquidDrawoff.TabIndex = 11;
			this.fraLiquidDrawoff.TabStop = false;
			this.fraLiquidDrawoff.Text = "Liquid draw off";
			this.txtLiquidSideStreamDensity.AcceptsReturn = true;
			this.txtLiquidSideStreamDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidSideStreamDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidSideStreamDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidSideStreamDensity.Location = new System.Drawing.Point(108, 40));
			this.txtLiquidSideStreamDensity.MaxLength = 0;
			this.txtLiquidSideStreamDensity.Name = "txtLiquidSideStreamDensity";
			this.txtLiquidSideStreamDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidSideStreamDensity.Size = new System.Drawing.Size(73, 20));
			this.txtLiquidSideStreamDensity.TabIndex = 13;
			this.txtLiquidSideStreamDensity.Text = "0";
			this.txtLiquidSideStreamRate.AcceptsReturn = true;
			this.txtLiquidSideStreamRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidSideStreamRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidSideStreamRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidSideStreamRate.Location = new System.Drawing.Point(108, 16));
			this.txtLiquidSideStreamRate.MaxLength = 0;
			this.txtLiquidSideStreamRate.Name = "txtLiquidSideStreamRate";
			this.txtLiquidSideStreamRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidSideStreamRate.Size = new System.Drawing.Size(73, 20));
			this.txtLiquidSideStreamRate.TabIndex = 12;
			this.txtLiquidSideStreamRate.Text = "0";
			this._cmdOk_2.BackColor = System.Drawing.SystemColors.Control;
			this._cmdOk_2.Cursor = System.Windows.Forms.Cursors.Default;
			this._cmdOk_2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this._cmdOk_2.Location = new System.Drawing.Point(124, 72));
			this._cmdOk_2.Name = "_cmdOk_2";
			this._cmdOk_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._cmdOk_2.Size = new System.Drawing.Size(57, 25));
			this._cmdOk_2.TabIndex = 14;
			this._cmdOk_2.Text = "OK";
			this._cmdOk_2.UseVisualStyleBackColor = false;
			this.lblLiquidSideStreamDensity.AutoSize = true;
			this.lblLiquidSideStreamDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidSideStreamDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidSideStreamDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidSideStreamDensity.Location = new System.Drawing.Point(3, 43));
			this.lblLiquidSideStreamDensity.Name = "lblLiquidSideStreamDensity";
			this.lblLiquidSideStreamDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidSideStreamDensity.Size = new System.Drawing.Size(80, 13));
			this.lblLiquidSideStreamDensity.TabIndex = 16;
			this.lblLiquidSideStreamDensity.Text = "RhoSL [kg/m3]";
			this.lblLiquidSideStreamRate.AutoSize = true;
			this.lblLiquidSideStreamRate.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidSideStreamRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidSideStreamRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidSideStreamRate.Location = new System.Drawing.Point(3, 19));
			this.lblLiquidSideStreamRate.Name = "lblLiquidSideStreamRate";
			this.lblLiquidSideStreamRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidSideStreamRate.Size = new System.Drawing.Size(71, 13));
			this.lblLiquidSideStreamRate.TabIndex = 15;
			this.lblLiquidSideStreamRate.Text = "SLmax [kg/h]";
			this.fraGasDrawoff.BackColor = System.Drawing.SystemColors.Control;
			this.fraGasDrawoff.Controls.Add(this.txtVapourSideStreamDensity);
			this.fraGasDrawoff.Controls.Add(this.txtVapourSideStreamRate);
			this.fraGasDrawoff.Controls.Add(this._cmdOk_3);
			this.fraGasDrawoff.Controls.Add(this.lblVapourSideStreamRate);
			this.fraGasDrawoff.Controls.Add(this.lblVapourSideStreamDensity);
			this.fraGasDrawoff.Enabled = false;
			this.fraGasDrawoff.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraGasDrawoff.Location = new System.Drawing.Point(392, 8));
			this.fraGasDrawoff.Name = "fraGasDrawoff";
			padding2 = (this.fraGasDrawoff.Padding = new System.Windows.Forms.Padding(0));
			this.fraGasDrawoff.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraGasDrawoff.Size = new System.Drawing.Size(203, 105));
			this.fraGasDrawoff.TabIndex = 5;
			this.fraGasDrawoff.TabStop = false;
			this.fraGasDrawoff.Text = "Gas draw off";
			this.txtVapourSideStreamDensity.AcceptsReturn = true;
			this.txtVapourSideStreamDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtVapourSideStreamDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtVapourSideStreamDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtVapourSideStreamDensity.Location = new System.Drawing.Point(108, 40));
			this.txtVapourSideStreamDensity.MaxLength = 0;
			this.txtVapourSideStreamDensity.Multiline = true;
			this.txtVapourSideStreamDensity.Name = "txtVapourSideStreamDensity";
			this.txtVapourSideStreamDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtVapourSideStreamDensity.Size = new System.Drawing.Size(73, 21));
			this.txtVapourSideStreamDensity.TabIndex = 7;
			this.txtVapourSideStreamRate.AcceptsReturn = true;
			this.txtVapourSideStreamRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtVapourSideStreamRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtVapourSideStreamRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtVapourSideStreamRate.Location = new System.Drawing.Point(108, 16));
			this.txtVapourSideStreamRate.MaxLength = 0;
			this.txtVapourSideStreamRate.Multiline = true;
			this.txtVapourSideStreamRate.Name = "txtVapourSideStreamRate";
			this.txtVapourSideStreamRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtVapourSideStreamRate.Size = new System.Drawing.Size(73, 21));
			this.txtVapourSideStreamRate.TabIndex = 6;
			this._cmdOk_3.BackColor = System.Drawing.SystemColors.Control;
			this._cmdOk_3.Cursor = System.Windows.Forms.Cursors.Default;
			this._cmdOk_3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this._cmdOk_3.Location = new System.Drawing.Point(124, 72));
			this._cmdOk_3.Name = "_cmdOk_3";
			this._cmdOk_3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._cmdOk_3.Size = new System.Drawing.Size(57, 25));
			this._cmdOk_3.TabIndex = 8;
			this._cmdOk_3.Text = "OK";
			this._cmdOk_3.UseVisualStyleBackColor = false;
			this.lblVapourSideStreamRate.AutoSize = true;
			this.lblVapourSideStreamRate.BackColor = System.Drawing.Color.Transparent;
			this.lblVapourSideStreamRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVapourSideStreamRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVapourSideStreamRate.Location = new System.Drawing.Point(3, 19));
			this.lblVapourSideStreamRate.Name = "lblVapourSideStreamRate";
			this.lblVapourSideStreamRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVapourSideStreamRate.Size = new System.Drawing.Size(73, 13));
			this.lblVapourSideStreamRate.TabIndex = 10;
			this.lblVapourSideStreamRate.Text = "SGmax [kg/h]";
			this.lblVapourSideStreamDensity.AutoSize = true;
			this.lblVapourSideStreamDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblVapourSideStreamDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVapourSideStreamDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVapourSideStreamDensity.Location = new System.Drawing.Point(3, 43));
			this.lblVapourSideStreamDensity.Name = "lblVapourSideStreamDensity";
			this.lblVapourSideStreamDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVapourSideStreamDensity.Size = new System.Drawing.Size(82, 13));
			this.lblVapourSideStreamDensity.TabIndex = 9;
			this.lblVapourSideStreamDensity.Text = "RhoSG [kg/m3]";
			this.epError.ContainerControl = this;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.ctrlBlend);
			this.Controls.Add(this.fraDrawoffs);
			this.Controls.Add(this.fraLiquidDrawoff);
			this.Controls.Add(this.fraGasDrawoff);
			this.Name = "ctlDrawoffs";
			size2 = (this.Size = new System.Drawing.Size(598, 124));
			this.fraDrawoffs.ResumeLayout(false);
			this.fraDrawoffs.PerformLayout();
			this.fraLiquidDrawoff.ResumeLayout(false);
			this.fraLiquidDrawoff.PerformLayout();
			this.fraGasDrawoff.ResumeLayout(false);
			this.fraGasDrawoff.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public ctlDrawoffs()
		{
			base.Disposed += ctlDrawoffs_Disposed;
			mLiquidDrawoffRateGui = new CGUIValue();
			mLiquidDrawOffDensityGui = new CGUIValue();
			mVapourDrawoffRateGui = new CGUIValue();
			mVapourDrawoffDensityGui = new CGUIValue();
			InitializeComponent();
		}

		public void Init(CSection aSection)
		{
			DisposeGuiValues();
			mSection = aSection;
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				mDiameter = mSection.GeometryData.Diameter;
				mTraySpacing = mSection.TrayGeometryData.TraySpacing;
			}
			mDrawoffGasTypeGui = new CStringGuiValue();
			mDrawoffLiquidTypeGui = new CStringGuiValue();
			mDrawoffGasDiamGui = new CGUIValue();
			mDrawoffLiquidDiamGui = new CGUIValue();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			ResetErrors();
			mDrawoffGasInternal = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(6)];
			mDrawoffGas = (CDrawoffGas)mDrawoffGasInternal;
			mDrawoffLiquidInternal = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(7)];
			mDrawoffLiquid = (CDrawoffLiquid)mDrawoffLiquidInternal;
			mDistributorType = (CStringValue)NewLateBinding.LateGet(aSection.SectionInternals.Internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null);
			mCollectorType = (CStringValue)NewLateBinding.LateGet(aSection.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null);
			InitComponent();
		}

		private void InitComponent()
		{
			mDrawoffGasTypeGui = new CStringGuiValue();
			mDrawoffLiquidTypeGui = new CStringGuiValue();
			mLiquidDrawoffRateGui = new CGUIValue();
			mLiquidDrawOffDensityGui = new CGUIValue();
			mVapourDrawoffRateGui = new CGUIValue();
			mVapourDrawoffDensityGui = new CGUIValue();
			FillCombos();
			mDrawoffGasTypeGui.Init(mDrawoffGasInternal.InternalType, mErrorHandler).ConnectComboBox(cboDrawoffGas);
			mDrawoffLiquidTypeGui.Init(mDrawoffLiquidInternal.InternalType, mErrorHandler).ConnectComboBox(cboDrawoffLiquid);
			mDrawoffGasDiamGui.Init(mDrawoffGas.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDrawoffGasDiam, aUserCanChange: true).ConnectUnitTypeLabel(lblDrawoffDiameter);
			mDrawoffLiquidDiamGui.Init(mDrawoffLiquid.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDrawoffLiquidDiam, aUserCanChange: true);
			mLiquidDrawoffRateGui.Init(mDrawoffLiquid.LiquidDrawoffRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidSideStreamRate, txtLiquidSideStreamRate_Leave).ConnectUnitTypeLabel(lblLiquidSideStreamRate);
			mLiquidDrawOffDensityGui.Init(mDrawoffLiquid.LiquidDrawoffDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidSideStreamDensity, txtLiquidSideStreamDensity_Leave).ConnectUnitTypeLabel(lblLiquidSideStreamDensity);
			mVapourDrawoffRateGui.Init(mDrawoffGas.GasDrawoffRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtVapourSideStreamRate, txtVapourSideStreamRate_Leave).ConnectUnitTypeLabel(lblVapourSideStreamRate);
			mVapourDrawoffDensityGui.Init(mDrawoffGas.GasDrawoffDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtVapourSideStreamDensity, txtVapourSideStreamDensity_Leave).ConnectUnitTypeLabel(lblVapourSideStreamDensity);
			SetControlsEnabled();
		}

		private void FillCombos()
		{
			FillGasDrawoffTypeCombo();
			FillLiquidDrawoffTypeCombo();
		}

		private void FillGasDrawoffTypeCombo()
		{
			cboDrawoffGas.Items.Clear();
			checked
			{
				switch (mSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
				{
					short num = 0;
					do
					{
						cboDrawoffGas.Items.Add(mdlSulcolGlobals.gasdroff_type[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 2);
					break;
				}
				case CSection.eSectionType.stTRAY:
					cboDrawoffGas.Items.Add("NONE");
					cboDrawoffGas.Items.Add("GO");
					cboDrawoffGas.Items.Add("GOG");
					break;
				}
				mDrawoffGasTypeGui.ReInit();
			}
		}

		private void FillLiquidDrawoffTypeCombo()
		{
			cboDrawoffLiquid.Items.Clear();
			checked
			{
				switch (mSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
				{
					short num = 0;
					do
					{
						cboDrawoffLiquid.Items.Add(mdlSulcolGlobals.liqdroff_type[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 2);
					break;
				}
				case CSection.eSectionType.stTRAY:
					cboDrawoffLiquid.Items.Add("NONE");
					if ((Operators.CompareString(mCollectorType.ValueAsString, "DC", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(mCollectorType.ValueAsString, 5), "False", TextCompare: false) == 0))
					{
						cboDrawoffLiquid.Items.Add("DC Trap");
					}
					else if ((Operators.CompareString(Strings.Left(mCollectorType.ValueAsString, 2), "SG", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(mCollectorType.ValueAsString, 2), "SK", TextCompare: false) == 0))
					{
						cboDrawoffLiquid.Items.Add("Total");
						cboDrawoffLiquid.Items.Add("Partial");
					}
					break;
				}
				if (mDrawoffLiquidTypeGui != null)
				{
					mDrawoffLiquidTypeGui.ReInit();
				}
			}
		}

		private void SetControlsEnabled()
		{
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				if (mSection.IsLast())
				{
					cboDrawoffGas.Enabled = false;
					cboDrawoffGas.BackColor = SystemColors.GrayText;
					lblDrawoffGasDiam.Enabled = false;
				}
				else
				{
					cboDrawoffGas.Enabled = true;
					cboDrawoffGas.BackColor = Color.White;
					lblDrawoffGasDiam.Enabled = true;
				}
				return;
			}
			InternalBase internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(1)];
			if (mSection.IsLast())
			{
				cboDrawoffGas.Enabled = false;
				cboDrawoffGas.BackColor = SystemColors.GrayText;
				lblDrawoffGasDiam.Enabled = false;
				if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) == 0)
				{
					cboDrawoffLiquid.Enabled = false;
					cboDrawoffLiquid.BackColor = SystemColors.GrayText;
					lblDrawoffLiquidDiam.Enabled = false;
				}
				else
				{
					cboDrawoffLiquid.Enabled = true;
					cboDrawoffLiquid.BackColor = Color.White;
					lblDrawoffLiquidDiam.Enabled = true;
				}
			}
			else
			{
				cboDrawoffGas.Enabled = true;
				cboDrawoffGas.BackColor = Color.White;
				lblDrawoffGasDiam.Enabled = true;
				cboDrawoffLiquid.Enabled = true;
				cboDrawoffLiquid.BackColor = Color.White;
				lblDrawoffLiquidDiam.Enabled = true;
			}
			if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				mDrawoffLiquidInternal.InternalType.RawValue = "NONE";
			}
		}

		public void MakeRecommendation(CInternalVars iv)
		{
			if (iv.maxsec == 1 && Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				iv.liqdroff_type_f = "NONE";
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				iv.liqdroff_diam_f = 0.0;
			}
			if (Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				iv.gasdroff_diam_f = 0.0;
			}
		}

		private void DoCalculate()
		{
			if (mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				mdlInternalsCalc.CalculateInternals(mSection);
				switch (mSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
					mDrawoffGas.CalculateNozzleDiameter(mSection, aOldCalculation: true);
					mDrawoffLiquid.CalculateNozzleDiameter(mSection, aOldCalculation: true);
					break;
				case CSection.eSectionType.stTRAY:
					mDrawoffGas.CalculateNozzleDiameter(mSection);
					mDrawoffLiquid.CalculateNozzleDiameter(mSection);
					break;
				}
			}
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
			ctrlBlend.BlendOut();
		}

		private void SetRecommendedValue(TextBox aTextBox, double aNewValue, CValue aValue)
		{
			if (aNewValue != 0.0 && aValue.SI == 0.0)
			{
				aValue.SI = aNewValue;
				TextBox textBox = aTextBox;
				ToolTip1.SetToolTip(aTextBox, "Recommended: " + aValue.ValueAsString);
				textBox = null;
			}
		}

		private void mCollectorType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			SetControlsEnabled();
			FillLiquidDrawoffTypeCombo();
		}

		private void mDiameter_Changed(object aSender, EventArgs aEventArgs)
		{
			DoCalculation();
		}

		private void mDrawoffGasDiamGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mDrawoffGasTypeGui_Click()
		{
			if (Operators.CompareString(cboDrawoffGas.Text, "NONE", TextCompare: false) == 0)
			{
				mDrawoffGas.NozzleDiameter.US = 0.0;
				mDrawoffGas.GasDrawoffRate.US = 0.0;
				mVapourDrawoffRateGui.ForceGuiElementChange();
				mDrawoffGas.GasDrawoffDensity.US = 0.0;
				mVapourDrawoffDensityGui.ForceGuiElementChange();
				ctrlBlend.BlendOut();
			}
			else
			{
				ctrlBlend.BlendIn(fraGasDrawoff, fraDrawoffs, 4, ctrlBlend.eBlendInMethod.bimBottomRightToTopLeft);
			}
			mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, checked((short)mSection.SectionNumber));
			DoCalculation();
		}

		private void mDrawoffLiquidDiamGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mDrawoffLiquidTypeGui_Click()
		{
			if (Operators.CompareString(cboDrawoffLiquid.Text, "NONE", TextCompare: false) == 0)
			{
				mDrawoffLiquid.NozzleDiameter.US = 0.0;
				mDrawoffLiquid.LiquidDrawoffRate.US = 0.0;
				mLiquidDrawoffRateGui.ForceGuiElementChange();
				mDrawoffLiquid.LiquidDrawoffDensity.US = 0.0;
				mLiquidDrawOffDensityGui.ForceGuiElementChange();
				ctrlBlend.BlendOut();
			}
			else
			{
				ctrlBlend.BlendIn(fraLiquidDrawoff, fraDrawoffs, 4, ctrlBlend.eBlendInMethod.bimBottomRightToTopLeft);
			}
			mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, checked((short)mSection.SectionNumber));
			DoCalculation();
		}

		private void DoCalculation()
		{
			ValidateInput();
			DoCalculate();
			ValidateInput();
		}

		private void ResetErrors()
		{
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetErrors(new Control[6] { cboDrawoffLiquid, cboDrawoffGas, txtLiquidSideStreamRate, txtLiquidSideStreamDensity, txtVapourSideStreamRate, txtVapourSideStreamDensity });
			}
		}

		private void txtLiquidSideStreamDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidSideStreamRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtVapourSideStreamRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtVapourSideStreamDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidsidestreamRate_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			CInternalVars internalVars = mSection.GetInternalVars();
			if (Operators.CompareString(cboDrawoffLiquid.Text, "NONE", TextCompare: false) != 0)
			{
				if (Operators.CompareString(cboDrawoffLiquid.Text, "Total", TextCompare: false) == 0)
				{
					mDrawoffLiquid.LiquidDrawoffRate.SetUnifiedValue(internalVars.lbf);
				}
				else
				{
					mDrawoffLiquid.LiquidDrawoffRate.SetUnifiedValue(internalVars.lbf - internalVars.NextSec().ltf);
				}
				if (mDrawoffLiquid.LiquidDrawoffRate.get_UnifiedValue(aForceThrough: false) < 0.0)
				{
					mDrawoffLiquid.LiquidDrawoffRate.WarningMessage = mdlSulcolGlobals.note[92];
				}
				mDrawoffLiquid.LiquidDrawoffDensity.SetUnifiedValue(internalVars.rolbf);
			}
			DoCalculation();
		}

		private void txtVapoursidestreamDensity_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			txtVapourSidestreamRate_DoubleClick(txtVapourSideStreamRate, new EventArgs());
		}

		private void txtVapourSidestreamRate_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			CInternalVars internalVars = mSection.GetInternalVars();
			if (Operators.CompareString(cboDrawoffGas.Text, "NONE", TextCompare: false) != 0)
			{
				mDrawoffGas.GasDrawoffRate.SetUnifiedValue(internalVars.NextSec().gtf - internalVars.gbf);
				if (mDrawoffGas.GasDrawoffRate.get_UnifiedValue(aForceThrough: false) < 0.0)
				{
					mDrawoffGas.GasDrawoffRate.WarningMessage = mdlSulcolGlobals.note[105];
				}
				mDrawoffGas.GasDrawoffDensity.SetUnifiedValue(internalVars.rogbf);
			}
			DoCalculation();
		}

		private void txtLiquidsidestreamDensity_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			txtLiquidsidestreamRate_DoubleClick(txtLiquidSideStreamRate, new EventArgs());
		}

		private void ValidateInput()
		{
			ResetErrors();
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				string rawValue = mDrawoffGasInternal.InternalType.RawValue;
				if (Operators.CompareString(rawValue, "GO", TextCompare: false) == 0 && ((mDrawoffGas.NozzleDiameter.SI > 0.1 * mSection.TrayGeometryData.TraySpacing.SI) | (mSection.TrayGeometryData.Diameter.SI > 2500.0)))
				{
					mDrawoffGasInternal.InternalType.WarningMessage = "Use GOG!";
				}
			}
		}

		public void DoDisposing()
		{
			DisposeGuiValues();
			mDiameter = null;
			mTraySpacing = null;
			mDrawoffGasInternal = null;
			mDrawoffLiquidInternal = null;
			mDrawoffGas = null;
			mDrawoffLiquid = null;
			mDistributorType = null;
			mCollectorType = null;
			mErrorHandler = null;
			mSection = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mDrawoffGasTypeGui);
			mDrawoffGasTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffLiquidTypeGui);
			mDrawoffLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffGasDiamGui);
			mDrawoffGasDiamGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffLiquidDiamGui);
			mDrawoffLiquidDiamGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawoffRateGui);
			mLiquidDrawoffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawOffDensityGui);
			mLiquidDrawOffDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mVapourDrawoffRateGui);
			mVapourDrawoffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mVapourDrawoffDensityGui);
			mVapourDrawoffDensityGui = null;
		}

		private void ctlDrawoffs_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
