using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlCollector : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("chkFalseDC")]
		private CheckBox _chkFalseDC;

		[AccessedThroughProperty("ctrlBlend")]
		private ctrlBlend _ctrlBlend;

		[AccessedThroughProperty("optClose")]
		private RadioButton _optClose;

		[AccessedThroughProperty("optOpen")]
		private RadioButton _optOpen;

		[AccessedThroughProperty("Frame1")]
		private Panel _Frame1;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("cboSKType")]
		private ComboBox _cboSKType;

		[AccessedThroughProperty("txtResidenceTime")]
		private TextBox _txtResidenceTime;

		[AccessedThroughProperty("txtNoOfBeams")]
		private TextBox _txtNoOfBeams;

		[AccessedThroughProperty("txtBeamHeight")]
		private TextBox _txtBeamHeight;

		[AccessedThroughProperty("lblNoOfBL")]
		private Label _lblNoOfBL;

		[AccessedThroughProperty("lblHeightOfBL")]
		private Label _lblHeightOfBL;

		[AccessedThroughProperty("fraSKT")]
		private GroupBox _fraSKT;

		[AccessedThroughProperty("txtFreeArea")]
		private TextBox _txtFreeArea;

		[AccessedThroughProperty("lblSKType")]
		private Label _lblSKType;

		[AccessedThroughProperty("LabelChimneyText")]
		private Label _LabelChimneyText;

		[AccessedThroughProperty("lblResidenceTime")]
		private Label _lblResidenceTime;

		[AccessedThroughProperty("lblChimneyHat")]
		private Label _lblChimneyHat;

		[AccessedThroughProperty("lblFreeArea")]
		private Label _lblFreeArea;

		[AccessedThroughProperty("fraSK")]
		private GroupBox _fraSK;

		[AccessedThroughProperty("cmdCollectorType")]
		private Button _cmdCollectorType;

		[AccessedThroughProperty("chkHasManhole")]
		private CheckBox _chkHasManhole;

		[AccessedThroughProperty("cboInternalType")]
		private ComboBox _cboInternalType;

		[AccessedThroughProperty("cboMaterial")]
		private ComboBox _cboMaterial;

		[AccessedThroughProperty("chkSupply")]
		private CheckBox _chkSupply;

		[AccessedThroughProperty("txtHeight")]
		private Label _txtHeight;

		[AccessedThroughProperty("txtWeight")]
		private Label _txtWeight;

		[AccessedThroughProperty("txtHoldup")]
		private Label _txtHoldup;

		[AccessedThroughProperty("txtCostFactor")]
		private Label _txtCostFactor;

		[AccessedThroughProperty("LabelType")]
		private Label _LabelType;

		[AccessedThroughProperty("lblMaterial")]
		private Label _lblMaterial;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblWeight")]
		private Label _lblWeight;

		[AccessedThroughProperty("lblHoldup")]
		private Label _lblHoldup;

		[AccessedThroughProperty("lblCostFactor")]
		private Label _lblCostFactor;

		[AccessedThroughProperty("lblDp")]
		private Label _lblDp;

		[AccessedThroughProperty("txtDp")]
		private Label _txtDp;

		[AccessedThroughProperty("fraCollector")]
		private GroupBox _fraCollector;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		private Dictionary<string, string> mCollectorDictionary;

		private CSection mSection;

		private InternalBase mInternal;

		private _IInternalResult mInternalResult;

		private CCollector mCollector;

		private CCollectorResult mCollectorResult;

		[AccessedThroughProperty("mInternalTypeGui")]
		private CStringGuiValue _mInternalTypeGui;

		private CStringGuiValue mMaterialGui;

		private CGUIValue mWeightGui;

		[AccessedThroughProperty("mHeightGui")]
		private CGUIValue _mHeightGui;

		private CGUIValue mCostfactorGui;

		private CGUIValue mHoldUpGui;

		private CGUIValue mDpGui;

		private CStringGuiValue mSKTypeGui;

		private CStringGuiValue mChimneyHatGui;

		private CGUIValue mResidenceTimeGui;

		private CGUIValue mFreeAreaGui;

		private CBoolGuiValue mSupplyGui;

		private CGUIValue mHeightOfBL;

		private CIntegerGuiValue mNoOfBL;

		private CBoolGuiValue mHasManhole;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		[AccessedThroughProperty("mNumberOfPasses")]
		private CIntegerValue _mNumberOfPasses;

		[AccessedThroughProperty("mMaterialProvider")]
		private CMaterialProvider _mMaterialProvider;

		private bool mInitializing;

		internal virtual CheckBox chkFalseDC
		{
			get
			{
				return _chkFalseDC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkFalseDC = value;
			}
		}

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

		internal virtual RadioButton optClose
		{
			get
			{
				return _optClose;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optClose_CheckedChanged;
				if (_optClose != null)
				{
					_optClose.CheckedChanged -= value2;
				}
				_optClose = value;
				if (_optClose != null)
				{
					_optClose.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton optOpen
		{
			get
			{
				return _optOpen;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optOpen_CheckedChanged;
				if (_optOpen != null)
				{
					_optOpen.CheckedChanged -= value2;
				}
				_optOpen = value;
				if (_optOpen != null)
				{
					_optOpen.CheckedChanged += value2;
				}
			}
		}

		internal virtual Panel Frame1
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

		internal virtual Button cmdOK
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

		internal virtual ComboBox cboSKType
		{
			get
			{
				return _cboSKType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSKType = value;
			}
		}

		internal virtual TextBox txtResidenceTime
		{
			get
			{
				return _txtResidenceTime;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtResidenceTime = value;
			}
		}

		internal virtual TextBox txtNoOfBeams
		{
			get
			{
				return _txtNoOfBeams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtNoOfBeams_DoubleClick;
				if (_txtNoOfBeams != null)
				{
					_txtNoOfBeams.DoubleClick -= value2;
				}
				_txtNoOfBeams = value;
				if (_txtNoOfBeams != null)
				{
					_txtNoOfBeams.DoubleClick += value2;
				}
			}
		}

		internal virtual TextBox txtBeamHeight
		{
			get
			{
				return _txtBeamHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBeamHeight = value;
			}
		}

		internal virtual Label lblNoOfBL
		{
			get
			{
				return _lblNoOfBL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNoOfBL = value;
			}
		}

		internal virtual Label lblHeightOfBL
		{
			get
			{
				return _lblHeightOfBL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeightOfBL = value;
			}
		}

		internal virtual GroupBox fraSKT
		{
			get
			{
				return _fraSKT;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraSKT = value;
			}
		}

		internal virtual TextBox txtFreeArea
		{
			get
			{
				return _txtFreeArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFreeArea = value;
			}
		}

		internal virtual Label lblSKType
		{
			get
			{
				return _lblSKType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSKType = value;
			}
		}

		internal virtual Label LabelChimneyText
		{
			get
			{
				return _LabelChimneyText;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelChimneyText = value;
			}
		}

		internal virtual Label lblResidenceTime
		{
			get
			{
				return _lblResidenceTime;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblResidenceTime = value;
			}
		}

		internal virtual Label lblChimneyHat
		{
			get
			{
				return _lblChimneyHat;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblChimneyHat = value;
			}
		}

		internal virtual Label lblFreeArea
		{
			get
			{
				return _lblFreeArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFreeArea = value;
			}
		}

		internal virtual GroupBox fraSK
		{
			get
			{
				return _fraSK;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraSK = value;
			}
		}

		internal virtual Button cmdCollectorType
		{
			get
			{
				return _cmdCollectorType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCollectorType_Click;
				if (_cmdCollectorType != null)
				{
					_cmdCollectorType.Click -= value2;
				}
				_cmdCollectorType = value;
				if (_cmdCollectorType != null)
				{
					_cmdCollectorType.Click += value2;
				}
			}
		}

		internal virtual CheckBox chkHasManhole
		{
			get
			{
				return _chkHasManhole;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkHasManhole = value;
			}
		}

		internal virtual ComboBox cboInternalType
		{
			get
			{
				return _cboInternalType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboInternalType = value;
			}
		}

		internal virtual ComboBox cboMaterial
		{
			get
			{
				return _cboMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboMaterial = value;
			}
		}

		internal virtual CheckBox chkSupply
		{
			get
			{
				return _chkSupply;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkSupply = value;
			}
		}

		internal virtual Label txtHeight
		{
			get
			{
				return _txtHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtHeight = value;
			}
		}

		internal virtual Label txtWeight
		{
			get
			{
				return _txtWeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtWeight = value;
			}
		}

		internal virtual Label txtHoldup
		{
			get
			{
				return _txtHoldup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtHoldup = value;
			}
		}

		internal virtual Label txtCostFactor
		{
			get
			{
				return _txtCostFactor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCostFactor = value;
			}
		}

		internal virtual Label LabelType
		{
			get
			{
				return _LabelType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelType = value;
			}
		}

		internal virtual Label lblMaterial
		{
			get
			{
				return _lblMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMaterial = value;
			}
		}

		internal virtual Label lblHeight
		{
			get
			{
				return _lblHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeight = value;
			}
		}

		internal virtual Label lblWeight
		{
			get
			{
				return _lblWeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeight = value;
			}
		}

		internal virtual Label lblHoldup
		{
			get
			{
				return _lblHoldup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHoldup = value;
			}
		}

		internal virtual Label lblCostFactor
		{
			get
			{
				return _lblCostFactor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCostFactor = value;
			}
		}

		internal virtual Label lblDp
		{
			get
			{
				return _lblDp;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDp = value;
			}
		}

		internal virtual Label txtDp
		{
			get
			{
				return _txtDp;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDp = value;
			}
		}

		internal virtual GroupBox fraCollector
		{
			get
			{
				return _fraCollector;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCollector = value;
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

		private virtual CStringGuiValue mInternalTypeGui
		{
			get
			{
				return _mInternalTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mInternalTypeGui_Click;
				if (_mInternalTypeGui != null)
				{
					_mInternalTypeGui.Click -= obj;
				}
				_mInternalTypeGui = value;
				if (_mInternalTypeGui != null)
				{
					_mInternalTypeGui.Click += obj;
				}
			}
		}

		private virtual CGUIValue mHeightGui
		{
			get
			{
				return _mHeightGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mHeightGui_CalculationRequired;
				if (_mHeightGui != null)
				{
					_mHeightGui.CalculationRequired -= obj;
				}
				_mHeightGui = value;
				if (_mHeightGui != null)
				{
					_mHeightGui.CalculationRequired += obj;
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

		private virtual CIntegerValue mNumberOfPasses
		{
			get
			{
				return _mNumberOfPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mNumberOfPasses_Changed;
				if (_mNumberOfPasses != null)
				{
					_mNumberOfPasses.Changed -= obj;
				}
				_mNumberOfPasses = value;
				if (_mNumberOfPasses != null)
				{
					_mNumberOfPasses.Changed += obj;
				}
			}
		}

		private virtual CMaterialProvider mMaterialProvider
		{
			get
			{
				return _mMaterialProvider;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CMaterialProvider.ModeChangedEventHandler obj = mMaterialProvider_ModeChanged;
				if (_mMaterialProvider != null)
				{
					_mMaterialProvider.ModeChanged -= obj;
				}
				_mMaterialProvider = value;
				if (_mMaterialProvider != null)
				{
					_mMaterialProvider.ModeChanged += obj;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.ctlCollector));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdCollectorType = new System.Windows.Forms.Button();
			this.chkFalseDC = new System.Windows.Forms.CheckBox();
			this.ctrlBlend = new Sulzer.Sultech.Controls.ctrlBlend();
			this.fraSK = new System.Windows.Forms.GroupBox();
			this.Frame1 = new System.Windows.Forms.Panel();
			this.optClose = new System.Windows.Forms.RadioButton();
			this.optOpen = new System.Windows.Forms.RadioButton();
			this.cmdOK = new System.Windows.Forms.Button();
			this.cboSKType = new System.Windows.Forms.ComboBox();
			this.txtResidenceTime = new System.Windows.Forms.TextBox();
			this.fraSKT = new System.Windows.Forms.GroupBox();
			this.txtNoOfBeams = new System.Windows.Forms.TextBox();
			this.txtBeamHeight = new System.Windows.Forms.TextBox();
			this.lblNoOfBL = new System.Windows.Forms.Label();
			this.lblHeightOfBL = new System.Windows.Forms.Label();
			this.txtFreeArea = new System.Windows.Forms.TextBox();
			this.lblSKType = new System.Windows.Forms.Label();
			this.LabelChimneyText = new System.Windows.Forms.Label();
			this.lblResidenceTime = new System.Windows.Forms.Label();
			this.lblChimneyHat = new System.Windows.Forms.Label();
			this.lblFreeArea = new System.Windows.Forms.Label();
			this.fraCollector = new System.Windows.Forms.GroupBox();
			this.chkHasManhole = new System.Windows.Forms.CheckBox();
			this.cboInternalType = new System.Windows.Forms.ComboBox();
			this.cboMaterial = new System.Windows.Forms.ComboBox();
			this.chkSupply = new System.Windows.Forms.CheckBox();
			this.txtHeight = new System.Windows.Forms.Label();
			this.txtWeight = new System.Windows.Forms.Label();
			this.txtHoldup = new System.Windows.Forms.Label();
			this.txtCostFactor = new System.Windows.Forms.Label();
			this.LabelType = new System.Windows.Forms.Label();
			this.lblMaterial = new System.Windows.Forms.Label();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblWeight = new System.Windows.Forms.Label();
			this.lblHoldup = new System.Windows.Forms.Label();
			this.lblCostFactor = new System.Windows.Forms.Label();
			this.lblDp = new System.Windows.Forms.Label();
			this.txtDp = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraSK.SuspendLayout();
			this.Frame1.SuspendLayout();
			this.fraSKT.SuspendLayout();
			this.fraCollector.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdCollectorType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCollectorType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCollectorType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdCollectorType.Image = (System.Drawing.Image)resources.GetObject("cmdCollectorType.Image");
			System.Drawing.Point point2 = (this.cmdCollectorType.Location = new System.Drawing.Point(122, 14));
			this.cmdCollectorType.Name = "cmdCollectorType";
			this.cmdCollectorType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdCollectorType.Size = new System.Drawing.Size(24, 24));
			this.cmdCollectorType.TabIndex = 37;
			this.cmdCollectorType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdCollectorType, "Collector Pictures");
			this.cmdCollectorType.UseVisualStyleBackColor = false;
			this.chkFalseDC.AutoSize = true;
			this.chkFalseDC.BackColor = System.Drawing.SystemColors.Control;
			this.chkFalseDC.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkFalseDC.Checked = true;
			this.chkFalseDC.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkFalseDC.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkFalseDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkFalseDC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkFalseDC.Location = new System.Drawing.Point(4, 166));
			this.chkFalseDC.Name = "chkFalseDC";
			this.chkFalseDC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkFalseDC.Size = new System.Drawing.Size(66, 17));
			this.chkFalseDC.TabIndex = 36;
			this.chkFalseDC.TabStop = false;
			this.chkFalseDC.Text = "False DC";
			this.chkFalseDC.UseVisualStyleBackColor = false;
			this.chkFalseDC.Visible = false;
			this.ctrlBlend.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			point2 = (this.ctrlBlend.Location = new System.Drawing.Point(81, 215));
			this.ctrlBlend.Name = "ctrlBlend";
			size2 = (this.ctrlBlend.Size = new System.Drawing.Size(65, 15));
			this.ctrlBlend.TabIndex = 33;
			this.fraSK.BackColor = System.Drawing.SystemColors.Control;
			this.fraSK.Controls.Add(this.Frame1);
			this.fraSK.Controls.Add(this.cmdOK);
			this.fraSK.Controls.Add(this.cboSKType);
			this.fraSK.Controls.Add(this.txtResidenceTime);
			this.fraSK.Controls.Add(this.fraSKT);
			this.fraSK.Controls.Add(this.txtFreeArea);
			this.fraSK.Controls.Add(this.lblSKType);
			this.fraSK.Controls.Add(this.LabelChimneyText);
			this.fraSK.Controls.Add(this.lblResidenceTime);
			this.fraSK.Controls.Add(this.lblChimneyHat);
			this.fraSK.Controls.Add(this.lblFreeArea);
			this.fraSK.Enabled = false;
			this.fraSK.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.fraSK.Location = new System.Drawing.Point(155, 0));
			this.fraSK.Name = "fraSK";
			System.Windows.Forms.Padding padding2 = (this.fraSK.Padding = new System.Windows.Forms.Padding(0));
			this.fraSK.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraSK.Size = new System.Drawing.Size(249, 209));
			this.fraSK.TabIndex = 25;
			this.fraSK.TabStop = false;
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.Controls.Add(this.optClose);
			this.Frame1.Controls.Add(this.optOpen);
			this.Frame1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(90, 61));
			this.Frame1.Name = "Frame1";
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(137, 17));
			this.Frame1.TabIndex = 5;
			this.Frame1.Text = "Frame1";
			this.optClose.BackColor = System.Drawing.SystemColors.Control;
			this.optClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.optClose.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optClose.Location = new System.Drawing.Point(56, 0));
			this.optClose.Name = "optClose";
			this.optClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optClose.Size = new System.Drawing.Size(65, 17));
			this.optClose.TabIndex = 7;
			this.optClose.TabStop = true;
			this.optClose.Text = "close";
			this.optClose.UseVisualStyleBackColor = false;
			this.optOpen.BackColor = System.Drawing.SystemColors.Control;
			this.optOpen.Cursor = System.Windows.Forms.Cursors.Default;
			this.optOpen.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optOpen.Location = new System.Drawing.Point(0, 0));
			this.optOpen.Name = "optOpen";
			this.optOpen.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optOpen.Size = new System.Drawing.Size(65, 17));
			this.optOpen.TabIndex = 6;
			this.optOpen.TabStop = true;
			this.optOpen.Text = "open";
			this.optOpen.UseVisualStyleBackColor = false;
			this.cmdOK.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOK.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(184, 173));
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOK.Size = new System.Drawing.Size(59, 25));
			this.cmdOK.TabIndex = 12;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = false;
			this.cboSKType.BackColor = System.Drawing.SystemColors.Window;
			this.cboSKType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSKType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSKType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSKType.Location = new System.Drawing.Point(88, 37));
			this.cboSKType.Name = "cboSKType";
			this.cboSKType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSKType.Size = new System.Drawing.Size(74, 21));
			this.cboSKType.TabIndex = 4;
			this.txtResidenceTime.AcceptsReturn = true;
			this.txtResidenceTime.BackColor = System.Drawing.SystemColors.Window;
			this.txtResidenceTime.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtResidenceTime.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtResidenceTime.Location = new System.Drawing.Point(112, 85));
			this.txtResidenceTime.MaxLength = 0;
			this.txtResidenceTime.Multiline = true;
			this.txtResidenceTime.Name = "txtResidenceTime";
			this.txtResidenceTime.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtResidenceTime.Size = new System.Drawing.Size(49, 20));
			this.txtResidenceTime.TabIndex = 8;
			this.fraSKT.BackColor = System.Drawing.SystemColors.Control;
			this.fraSKT.Controls.Add(this.txtNoOfBeams);
			this.fraSKT.Controls.Add(this.txtBeamHeight);
			this.fraSKT.Controls.Add(this.lblNoOfBL);
			this.fraSKT.Controls.Add(this.lblHeightOfBL);
			this.fraSKT.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraSKT.Location = new System.Drawing.Point(9, 133));
			this.fraSKT.Name = "fraSKT";
			padding2 = (this.fraSKT.Padding = new System.Windows.Forms.Padding(0));
			this.fraSKT.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraSKT.Size = new System.Drawing.Size(165, 65));
			this.fraSKT.TabIndex = 26;
			this.fraSKT.TabStop = false;
			this.fraSKT.Text = "SKT";
			this.fraSKT.Visible = false;
			this.txtNoOfBeams.AcceptsReturn = true;
			this.txtNoOfBeams.BackColor = System.Drawing.SystemColors.Window;
			this.txtNoOfBeams.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNoOfBeams.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNoOfBeams.Location = new System.Drawing.Point(104, 40));
			this.txtNoOfBeams.MaxLength = 0;
			this.txtNoOfBeams.Name = "txtNoOfBeams";
			this.txtNoOfBeams.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNoOfBeams.Size = new System.Drawing.Size(49, 20));
			this.txtNoOfBeams.TabIndex = 11;
			this.txtBeamHeight.AcceptsReturn = true;
			this.txtBeamHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtBeamHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBeamHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBeamHeight.Location = new System.Drawing.Point(104, 16));
			this.txtBeamHeight.MaxLength = 0;
			this.txtBeamHeight.Name = "txtBeamHeight";
			this.txtBeamHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBeamHeight.Size = new System.Drawing.Size(49, 20));
			this.txtBeamHeight.TabIndex = 10;
			this.lblNoOfBL.AutoSize = true;
			this.lblNoOfBL.BackColor = System.Drawing.SystemColors.Control;
			this.lblNoOfBL.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNoOfBL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNoOfBL.Location = new System.Drawing.Point(2, 40));
			this.lblNoOfBL.Name = "lblNoOfBL";
			this.lblNoOfBL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNoOfBL.Size = new System.Drawing.Size(52, 13));
			this.lblNoOfBL.TabIndex = 27;
			this.lblNoOfBL.Text = "No. of BL";
			this.lblNoOfBL.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblHeightOfBL.AutoSize = true;
			this.lblHeightOfBL.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeightOfBL.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeightOfBL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeightOfBL.Location = new System.Drawing.Point(2, 16));
			this.lblHeightOfBL.Name = "lblHeightOfBL";
			this.lblHeightOfBL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeightOfBL.Size = new System.Drawing.Size(66, 13));
			this.lblHeightOfBL.TabIndex = 13;
			this.lblHeightOfBL.Text = "Height of BL";
			this.lblHeightOfBL.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtFreeArea.AcceptsReturn = true;
			this.txtFreeArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtFreeArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFreeArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFreeArea.Location = new System.Drawing.Point(112, 109));
			this.txtFreeArea.MaxLength = 0;
			this.txtFreeArea.Multiline = true;
			this.txtFreeArea.Name = "txtFreeArea";
			this.txtFreeArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFreeArea.Size = new System.Drawing.Size(49, 20));
			this.txtFreeArea.TabIndex = 9;
			this.lblSKType.AutoSize = true;
			this.lblSKType.BackColor = System.Drawing.SystemColors.Control;
			this.lblSKType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSKType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSKType.Location = new System.Drawing.Point(2, 37));
			this.lblSKType.Name = "lblSKType";
			this.lblSKType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSKType.Size = new System.Drawing.Size(44, 13));
			this.lblSKType.TabIndex = 32;
			this.lblSKType.Text = "SK type";
			this.lblSKType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.LabelChimneyText.AutoSize = true;
			this.LabelChimneyText.BackColor = System.Drawing.SystemColors.Control;
			this.LabelChimneyText.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelChimneyText.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelChimneyText.Location = new System.Drawing.Point(16, 16));
			this.LabelChimneyText.Name = "LabelChimneyText";
			this.LabelChimneyText.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelChimneyText.Size = new System.Drawing.Size(178, 13));
			this.LabelChimneyText.TabIndex = 31;
			this.LabelChimneyText.Text = "Additional specification Chimney tray";
			this.lblResidenceTime.AutoSize = true;
			this.lblResidenceTime.BackColor = System.Drawing.SystemColors.Control;
			this.lblResidenceTime.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblResidenceTime.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblResidenceTime.Location = new System.Drawing.Point(2, 85));
			this.lblResidenceTime.Name = "lblResidenceTime";
			this.lblResidenceTime.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblResidenceTime.Size = new System.Drawing.Size(106, 13));
			this.lblResidenceTime.TabIndex = 30;
			this.lblResidenceTime.Text = "Residence time [sec]";
			this.lblResidenceTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblChimneyHat.AutoSize = true;
			this.lblChimneyHat.BackColor = System.Drawing.SystemColors.Control;
			this.lblChimneyHat.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblChimneyHat.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblChimneyHat.Location = new System.Drawing.Point(2, 61));
			this.lblChimneyHat.Name = "lblChimneyHat";
			this.lblChimneyHat.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblChimneyHat.Size = new System.Drawing.Size(65, 13));
			this.lblChimneyHat.TabIndex = 29;
			this.lblChimneyHat.Text = "Chimney hat";
			this.lblChimneyHat.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFreeArea.AutoSize = true;
			this.lblFreeArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblFreeArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFreeArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFreeArea.Location = new System.Drawing.Point(2, 109));
			this.lblFreeArea.Name = "lblFreeArea";
			this.lblFreeArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFreeArea.Size = new System.Drawing.Size(77, 13));
			this.lblFreeArea.TabIndex = 28;
			this.lblFreeArea.Text = "Free area [mm]";
			this.lblFreeArea.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.fraCollector.BackColor = System.Drawing.SystemColors.Control;
			this.fraCollector.Controls.Add(this.cmdCollectorType);
			this.fraCollector.Controls.Add(this.chkHasManhole);
			this.fraCollector.Controls.Add(this.cboInternalType);
			this.fraCollector.Controls.Add(this.cboMaterial);
			this.fraCollector.Controls.Add(this.chkSupply);
			this.fraCollector.Controls.Add(this.txtHeight);
			this.fraCollector.Controls.Add(this.txtWeight);
			this.fraCollector.Controls.Add(this.txtHoldup);
			this.fraCollector.Controls.Add(this.txtCostFactor);
			this.fraCollector.Controls.Add(this.LabelType);
			this.fraCollector.Controls.Add(this.lblMaterial);
			this.fraCollector.Controls.Add(this.lblHeight);
			this.fraCollector.Controls.Add(this.lblWeight);
			this.fraCollector.Controls.Add(this.lblHoldup);
			this.fraCollector.Controls.Add(this.lblCostFactor);
			this.fraCollector.Controls.Add(this.lblDp);
			this.fraCollector.Controls.Add(this.txtDp);
			this.fraCollector.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCollector.Location = new System.Drawing.Point(0, 0));
			this.fraCollector.Name = "fraCollector";
			padding2 = (this.fraCollector.Padding = new System.Windows.Forms.Padding(0));
			this.fraCollector.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCollector.Size = new System.Drawing.Size(149, 209));
			this.fraCollector.TabIndex = 0;
			this.fraCollector.TabStop = false;
			this.fraCollector.Text = "Collector";
			this.chkHasManhole.AutoSize = true;
			this.chkHasManhole.BackColor = System.Drawing.SystemColors.Control;
			this.chkHasManhole.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkHasManhole.Checked = true;
			this.chkHasManhole.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkHasManhole.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkHasManhole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkHasManhole.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkHasManhole.Location = new System.Drawing.Point(71, 184));
			this.chkHasManhole.Name = "chkHasManhole";
			this.chkHasManhole.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkHasManhole.Size = new System.Drawing.Size(64, 17));
			this.chkHasManhole.TabIndex = 34;
			this.chkHasManhole.Text = "Manhole";
			this.chkHasManhole.UseVisualStyleBackColor = false;
			this.chkHasManhole.Visible = false;
			this.cboInternalType.BackColor = System.Drawing.SystemColors.Window;
			this.cboInternalType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboInternalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboInternalType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboInternalType.Location = new System.Drawing.Point(49, 16));
			this.cboInternalType.Name = "cboInternalType";
			this.cboInternalType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboInternalType.Size = new System.Drawing.Size(74, 21));
			this.cboInternalType.Sorted = true;
			this.cboInternalType.TabIndex = 1;
			this.cboMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboMaterial.Location = new System.Drawing.Point(49, 37));
			this.cboMaterial.Name = "cboMaterial";
			this.cboMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboMaterial.Size = new System.Drawing.Size(88, 21));
			this.cboMaterial.Sorted = true;
			this.cboMaterial.TabIndex = 2;
			this.cboMaterial.Visible = false;
			this.chkSupply.AutoSize = true;
			this.chkSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSupply.Checked = true;
			this.chkSupply.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSupply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkSupply.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkSupply.Location = new System.Drawing.Point(80, 166));
			this.chkSupply.Name = "chkSupply";
			this.chkSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSupply.Size = new System.Drawing.Size(55, 17));
			this.chkSupply.TabIndex = 3;
			this.chkSupply.TabStop = false;
			this.chkSupply.Text = "Supply";
			this.chkSupply.UseVisualStyleBackColor = false;
			this.txtHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight.Location = new System.Drawing.Point(92, 68));
			this.txtHeight.Name = "txtHeight";
			this.txtHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight.Size = new System.Drawing.Size(42, 18));
			this.txtHeight.TabIndex = 35;
			this.txtHeight.Visible = false;
			this.txtWeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtWeight.Location = new System.Drawing.Point(92, 87));
			this.txtWeight.Name = "txtWeight";
			this.txtWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeight.Size = new System.Drawing.Size(42, 18));
			this.txtWeight.TabIndex = 24;
			this.txtWeight.Visible = false;
			this.txtHoldup.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtHoldup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHoldup.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtHoldup.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHoldup.Location = new System.Drawing.Point(92, 106));
			this.txtHoldup.Name = "txtHoldup";
			this.txtHoldup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHoldup.Size = new System.Drawing.Size(42, 18));
			this.txtHoldup.TabIndex = 23;
			this.txtHoldup.Visible = false;
			this.txtCostFactor.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCostFactor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCostFactor.Location = new System.Drawing.Point(92, 144));
			this.txtCostFactor.Name = "txtCostFactor";
			this.txtCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCostFactor.Size = new System.Drawing.Size(42, 18));
			this.txtCostFactor.TabIndex = 22;
			this.txtCostFactor.Visible = false;
			this.LabelType.AutoSize = true;
			this.LabelType.BackColor = System.Drawing.SystemColors.Control;
			this.LabelType.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelType.Location = new System.Drawing.Point(4, 20));
			this.LabelType.Name = "LabelType";
			this.LabelType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelType.Size = new System.Drawing.Size(31, 13));
			this.LabelType.TabIndex = 21;
			this.LabelType.Text = "Type";
			this.LabelType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMaterial.AutoSize = true;
			this.lblMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblMaterial.Location = new System.Drawing.Point(4, 40));
			this.lblMaterial.Name = "lblMaterial";
			this.lblMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaterial.Size = new System.Drawing.Size(44, 13));
			this.lblMaterial.TabIndex = 20;
			this.lblMaterial.Text = "Material";
			this.lblMaterial.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMaterial.Visible = false;
			this.lblHeight.AutoSize = true;
			this.lblHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(4, 69));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(63, 13));
			this.lblHeight.TabIndex = 19;
			this.lblHeight.Text = "Height [mm]";
			this.lblHeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblHeight.Visible = false;
			this.lblWeight.AutoSize = true;
			this.lblWeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeight.Location = new System.Drawing.Point(4, 88));
			this.lblWeight.Name = "lblWeight";
			this.lblWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeight.Size = new System.Drawing.Size(62, 13));
			this.lblWeight.TabIndex = 18;
			this.lblWeight.Text = "Weight [kg]";
			this.lblWeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblWeight.Visible = false;
			this.lblHoldup.AutoSize = true;
			this.lblHoldup.BackColor = System.Drawing.SystemColors.Control;
			this.lblHoldup.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHoldup.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHoldup.Location = new System.Drawing.Point(4, 107));
			this.lblHoldup.Name = "lblHoldup";
			this.lblHoldup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHoldup.Size = new System.Drawing.Size(59, 13));
			this.lblHoldup.TabIndex = 17;
			this.lblHoldup.Text = "Holdup [...]";
			this.lblHoldup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblHoldup.Visible = false;
			this.lblCostFactor.AutoSize = true;
			this.lblCostFactor.BackColor = System.Drawing.SystemColors.Control;
			this.lblCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCostFactor.Location = new System.Drawing.Point(4, 145));
			this.lblCostFactor.Name = "lblCostFactor";
			this.lblCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCostFactor.Size = new System.Drawing.Size(58, 13));
			this.lblCostFactor.TabIndex = 16;
			this.lblCostFactor.Text = "Cost factor";
			this.lblCostFactor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblCostFactor.Visible = false;
			this.lblDp.AutoSize = true;
			this.lblDp.BackColor = System.Drawing.SystemColors.Control;
			this.lblDp.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDp.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDp.Location = new System.Drawing.Point(4, 128));
			this.lblDp.Name = "lblDp";
			this.lblDp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDp.Size = new System.Drawing.Size(39, 13));
			this.lblDp.TabIndex = 15;
			this.lblDp.Text = "Dp [...]";
			this.lblDp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblDp.Visible = false;
			this.txtDp.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDp.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtDp.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDp.Location = new System.Drawing.Point(92, 125));
			this.txtDp.Name = "txtDp";
			this.txtDp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDp.Size = new System.Drawing.Size(42, 18));
			this.txtDp.TabIndex = 14;
			this.txtDp.Visible = false;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.chkFalseDC);
			this.Controls.Add(this.ctrlBlend);
			this.Controls.Add(this.fraSK);
			this.Controls.Add(this.fraCollector);
			this.Name = "ctlCollector";
			size2 = (this.Size = new System.Drawing.Size(418, 236));
			this.fraSK.ResumeLayout(false);
			this.fraSK.PerformLayout();
			this.Frame1.ResumeLayout(false);
			this.fraSKT.ResumeLayout(false);
			this.fraSKT.PerformLayout();
			this.fraCollector.ResumeLayout(false);
			this.fraCollector.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public ctlCollector()
		{
			base.Disposed += ctlCollector_Disposed;
			mHasManhole = new CBoolGuiValue();
			mInitializing = true;
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mInitializing = true;
			InitializeComponent();
			mInitializing = false;
		}

		public void Init(CSection aSection)
		{
			mInitializing = true;
			mSection = aSection;
			SetFrameText();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mCollector = (CCollector)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			mInternal = mCollector;
			mCollectorResult = (CCollectorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			mInternalResult = mCollectorResult;
			mDiameter = mSection.GeometryData.Diameter;
			mMaterialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
			InitComponent();
			mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode.UNDEF);
			SetControlsVisibility();
			SetResultControlsVisibility(mInternal.InternalType.RawValue);
			mInitializing = false;
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mInternalTypeGui = new CStringGuiValue();
			mMaterialGui = new CStringGuiValue();
			mSKTypeGui = new CStringGuiValue();
			mWeightGui = new CGUIValue();
			mCostfactorGui = new CGUIValue();
			mHoldUpGui = new CGUIValue();
			mDpGui = new CGUIValue();
			mChimneyHatGui = new CStringGuiValue();
			mResidenceTimeGui = new CGUIValue();
			mFreeAreaGui = new CGUIValue();
			mSupplyGui = new CBoolGuiValue();
			mHeightOfBL = new CGUIValue();
			mNoOfBL = new CIntegerGuiValue();
			mHasManhole = new CBoolGuiValue();
			FillCombos();
			mInternalTypeGui.Init(mInternal.InternalType, mErrorHandler).ConnectComboBox(cboInternalType, CalculateAfterControl_Leave, cboInternalType_SelectedIndexChanged);
			mMaterialGui.Init(mInternal.Material, mErrorHandler).ConnectComboBox(cboMaterial, null, CalculateAfterControl_Leave);
			mSKTypeGui.Init(mCollector.SKType, mErrorHandler).ConnectComboBox(cboSKType, null, CalculateAfterControl_Leave);
			mChimneyHatGui.Init(mCollector.ChimneyHat, mErrorHandler).ConnectOptionButton1(optOpen, "H (V-type)").ConnectOptionButton2(optClose, "C (cap-type)");
			mResidenceTimeGui.Init(mCollector.ResidenceTime, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtResidenceTime, CalculateAfterControl_Leave).ConnectUnitTypeLabel(lblResidenceTime);
			mFreeAreaGui.Init(mCollector.FreeAreaInPercent, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFreeArea, CalculateAfterControl_Leave).ConnectUnitTypeLabel(lblFreeArea);
			mSupplyGui.Init(mInternal.Supply).ConnectCheckBox(chkSupply);
			mHeightOfBL.Init(mCollector.BeamHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBeamHeight, CalculateAfterControl_Leave);
			mNoOfBL.Init(mCollector.NumberOfBeams, mErrorHandler).ConnectTextBox(txtNoOfBeams, CalculateAfterControl_Leave);
			mHeightGui = new CGUIValue();
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				mHeightGui.Init(mInternalResult.Height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtHeight, aUserCanChange: true).ConnectUnitTypeLabel(lblHeight);
			}
			else
			{
				mHeightGui.Init(mInternalResult.Height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtHeight).ConnectUnitTypeLabel(lblHeight);
			}
			mWeightGui.Init(mInternalResult.Weight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtWeight).ConnectUnitTypeLabel(lblWeight);
			mCostfactorGui.Init(mInternalResult.CostFactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCostFactor);
			mHoldUpGui.Init(mCollectorResult.HoldUp, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtHoldup).ConnectUnitTypeLabel(lblHoldup);
			mDpGui.Init(mCollectorResult.Dp, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDp).ConnectUnitTypeLabel(lblDp);
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				mNumberOfPasses = mSection.TrayGeometryData.NumberOfPasses;
				mHasManhole.Init(mSection.TrayGeometryData.HasManhole).ConnectCheckBox(chkHasManhole);
				chkHasManhole.Visible = true;
				lblMaterial.Visible = false;
				SetMaterialComboVilsibility();
			}
			else
			{
				lblMaterial.Visible = true;
				cboMaterial.Visible = true;
			}
			if (!mSection.IsLast())
			{
				fraCollector.Enabled = !mSection.NextSection.Mixed.RawValue;
			}
			else
			{
				fraCollector.Enabled = true;
			}
		}

		public void ReInit()
		{
			FillMaterialCombo();
		}

		public void DoDisposing()
		{
			DisposeGuiValues();
			mMaterialProvider = null;
			mNumberOfPasses = null;
			mSection = null;
			mInternal = null;
			mInternalResult = null;
			mCollector = null;
			mCollectorResult = null;
			mDiameter = null;
			mErrorHandler = null;
			mCollectorDictionary = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mInternalTypeGui);
			mInternalTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mMaterialGui);
			mMaterialGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeightGui);
			mWeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightGui);
			mHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mCostfactorGui);
			mCostfactorGui = null;
			ClassExtensions.DisposeIfNotNothing(mHoldUpGui);
			mHoldUpGui = null;
			ClassExtensions.DisposeIfNotNothing(mDpGui);
			mDpGui = null;
			ClassExtensions.DisposeIfNotNothing(mSKTypeGui);
			mSKTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mChimneyHatGui);
			mChimneyHatGui = null;
			ClassExtensions.DisposeIfNotNothing(mResidenceTimeGui);
			mResidenceTimeGui = null;
			ClassExtensions.DisposeIfNotNothing(mFreeAreaGui);
			mFreeAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mSupplyGui);
			mSupplyGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightOfBL);
			mHeightOfBL = null;
			ClassExtensions.DisposeIfNotNothing(mNoOfBL);
			mNoOfBL = null;
			ClassExtensions.DisposeIfNotNothing(mHasManhole);
			mHasManhole = null;
		}

		private void SetMaterialComboVilsibility()
		{
			if ((mSection.SectionType == CSection.eSectionType.stTRAY) & (Operators.CompareString(Strings.Left(mInternal.InternalType.RawValue, 2), "SK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(mInternal.InternalType.RawValue, 2), "SG", TextCompare: false) != 0))
			{
				lblMaterial.Visible = false;
				cboMaterial.Visible = false;
			}
			else
			{
				lblMaterial.Visible = true;
				cboMaterial.Visible = true;
			}
		}

		private void FillCombos()
		{
			FillInternalTypeCombo();
			FillMaterialCombo();
			FillSKTypeCombo();
		}

		private void FillMaterialCombo()
		{
			cboMaterial.Items.Clear();
			if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(7)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
			}
			else
			{
				short num = 0;
				do
				{
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 7);
				if ((Operators.CompareString(Strings.Left(mInternal.InternalType.RawValue, 4), "SLRT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(mInternal.InternalType.RawValue, 4), "SLMT", TextCompare: false) == 0))
				{
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(8)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
				}
				short num2 = 14;
				do
				{
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString((int)num2)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					checked
					{
						num2 = (short)unchecked(num2 + 1);
					}
				}
				while (num2 <= 15);
				short num3 = 17;
				do
				{
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString((int)num3)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					checked
					{
						num3 = (short)unchecked(num3 + 1);
					}
				}
				while (num3 <= 24);
			}
			if ((Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) != 0) & (Operators.CompareString(mInternal.Material.RawValue, "NONE", TextCompare: false) == 0))
			{
				mInternal.Material.RawValue = mSection.GeometryData.MaterialType.RawValue;
			}
			mMaterialGui.ReInit();
		}

		private void FillInternalTypeCombo()
		{
			cboInternalType.Items.Clear();
			mCollectorDictionary = GetCollectors();
			foreach (KeyValuePair<string, string> item in mCollectorDictionary)
			{
				cboInternalType.Items.Add(item.Key);
			}
			if (mInternalTypeGui != null)
			{
				mInternalTypeGui.ReInit();
			}
		}

		private void FillSKTypeCombo()
		{
			cboSKType.Items.Clear();
			checked
			{
				short num = (short)(Information.UBound(mdlSulcolGlobals.sk_type) - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					cboSKType.Items.Add(mdlSulcolGlobals.sk_type[num2]);
				}
				mSKTypeGui.ReInit();
			}
		}

		private Dictionary<string, string> GetCollectors()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			switch (mSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				double sI = mSection.GeometryData.Diameter.SI;
				short num = 0;
				do
				{
					if ((mdlSulcolGlobals.smmindiam[num] <= sI) & (mdlSulcolGlobals.smmaxdiam[num] >= sI))
					{
						dictionary.Add(mdlSulcolGlobals.smtype[num], Conversions.ToString((int)mdlSulcolGlobals.smtypehelp[num]));
					}
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 9);
				break;
			}
			case CSection.eSectionType.stTRAY:
				if (mSection.IsLast())
				{
					dictionary.Add("NONE", "Tray Drawoff Systems");
					dictionary.Add("DC", "Tray Drawoff Systems");
					dictionary.Add("SK", "Tray Drawoff Systems");
					dictionary.Add("SKT", "Tray Drawoff Systems");
					dictionary.Add("SGO", "Tray Drawoff Systems");
					dictionary.Add("SGP", "Tray Drawoff Systems");
				}
				else if (mSection.NextSection.SectionType == CSection.eSectionType.stPacking)
				{
					dictionary.Add("NONE", "Tray Drawoff Systems");
					dictionary.Add("SK", "Tray Drawoff Systems");
					dictionary.Add("SKT", "Tray Drawoff Systems");
					dictionary.Add("SGP", "Tray Drawoff Systems");
				}
				else if (mSection.NextSection.SectionType == CSection.eSectionType.stTRAY)
				{
					dictionary.Add("NONE", "Tray Drawoff Systems");
					if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == mSection.NextSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
					{
						dictionary.Add("DC", "Tray Drawoff Systems");
					}
					dictionary.Add("SGO", "Tray Drawoff Systems");
					dictionary.Add("SGP", "Tray Drawoff Systems");
					dictionary.Add("SK", "Tray Drawoff Systems");
					dictionary.Add("SKT", "Tray Drawoff Systems");
				}
				break;
			}
			return dictionary;
		}

		private void EnableHelpButton()
		{
			cmdCollectorType.Enabled = true;
			if (mCollectorDictionary != null && Operators.CompareString(mCollectorDictionary[cboInternalType.Text], "", TextCompare: false) == 0)
			{
				cmdCollectorType.Enabled = false;
			}
		}

		private void SetFrameText()
		{
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				fraCollector.Text = "Transition";
				ToolTip1.SetToolTip(cmdCollectorType, "Transition Pictures");
			}
			else
			{
				fraCollector.Text = "Collector";
				ToolTip1.SetToolTip(cmdCollectorType, "Collector Pictures");
			}
		}

		private void SetResultControlsVisibility(string aCollectorType)
		{
			bool flag = (mSection.SectionType == CSection.eSectionType.stPacking) | (((mSection.SectionType == CSection.eSectionType.stTRAY) & (Operators.CompareString(Strings.Left(aCollectorType, 2), "SK", TextCompare: false) == 0)) | (Operators.CompareString(Strings.Left(aCollectorType, 2), "SG", TextCompare: false) == 0) | (Operators.CompareString(aCollectorType, "DC", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(aCollectorType, 5), "False", TextCompare: false) == 0));
			if (mHeightGui != null)
			{
				mHeightGui.Visible(flag);
			}
			if (mSection.SectionType == CSection.eSectionType.stPacking)
			{
				lblWeight.Visible = flag;
				txtWeight.Visible = flag;
				lblHoldup.Visible = flag;
				txtHoldup.Visible = flag;
				lblDp.Visible = flag;
				txtDp.Visible = flag;
				lblCostFactor.Visible = flag;
				txtCostFactor.Visible = flag;
			}
		}

		private void SetControlsVisibility()
		{
			fraSKT.Visible = Operators.CompareString(cboInternalType.Text, "SKT", TextCompare: false) == 0;
			if ((Operators.CompareString(cboInternalType.Text, "DC", TextCompare: false) == 0) | (Operators.CompareString(cboInternalType.Text, "NONE", TextCompare: false) == 0) | mSection.IsLast() | (mSection.SectionType == CSection.eSectionType.stPacking))
			{
				chkFalseDC.Visible = false;
				chkFalseDC.CheckState = CheckState.Unchecked;
			}
			else
			{
				chkFalseDC.Visible = true;
			}
			cmdCollectorType.Visible = mSection.SectionType == CSection.eSectionType.stTRAY;
		}

		private short GetDefaultNoOfBeams()
		{
			double num = mSection.GeometryData.Diameter.SI / 1000.0;
			if (num < 4.0)
			{
				return 1;
			}
			if (num >= 4.0 && num < 8.0)
			{
				return 2;
			}
			return 3;
		}

		private void DoCalculation()
		{
			if (mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				mErrorHandler.ResetErrors(new Control[2] { cboInternalType, cboMaterial });
				mdlInternalsCalc.CalculateInternals(mSection);
				DisplayAccumulatedErrorsAndWarnings();
			}
		}

		private void DisplayAccumulatedErrorsAndWarnings()
		{
			if (mInternalTypeGui != null)
			{
				mInternalTypeGui.DisplayErrorOrWarning();
				mMaterialGui.DisplayErrorOrWarning();
			}
		}

		private void CalculateAfterControl_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void cboInternalType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing)
			{
				return;
			}
			EnableHelpButton();
			if (mdlSulcolGlobals.gIgnoreEvents)
			{
				return;
			}
			InternalBase internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(7)];
			if (Operators.CompareString(cboInternalType.Text, "NONE", TextCompare: false) == 0)
			{
				internalBase.InternalType.RawValue = "NONE";
				mCollector.FreeAreaInPercent.SI = 0.0;
			}
			switch (cboInternalType.Text)
			{
			case "SK":
			case "SKT":
				if (mCollector.FreeAreaInPercent.SI == 0.0)
				{
					mCollector.FreeAreaInPercent.SI = 25.0;
				}
				ctrlBlend.BlendIn(fraSK, fraCollector, 2);
				break;
			case "Transition":
			case "SG":
				mCollector.FreeAreaInPercent.SI = 0.0;
				break;
			}
			SetResultControlsVisibility(cboInternalType.Text);
			DoCalculation();
			SetControlsVisibility();
			internalBase = null;
		}

		private void cmdCollectorType_Click(object eventSender, EventArgs eventArgs)
		{
			string text = mCollectorDictionary[cboInternalType.Text];
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				mdlSulcolGlobals.ShowHelp(text);
			}
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			ctrlBlend.BlendOut();
			DoCalculation();
		}

		private void mDiameter_Changed(object aSender, ValueChangedEventArgs<double> aArgs)
		{
			FillInternalTypeCombo();
		}

		private void mHeightGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mInternalTypeGui_Click()
		{
			if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				mInternal.Material.RawValue = "NONE";
			}
			FillMaterialCombo();
			SetMaterialComboVilsibility();
		}

		private void mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode aNewMode)
		{
			if (Operators.CompareString(mInternal.Material.RawValue, string.Empty, TextCompare: false) == 0)
			{
				mInternal.Material.RawValue = mMaterialProvider.get_InternalMaterials("304").get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			}
			else
			{
				mInternal.Material.RawValue = mMaterialProvider.get_InternalMaterials(mInternal.Material.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			}
			FillMaterialCombo();
		}

		private void mNumberOfPasses_Changed(object eventSender, EventArgs eventArgs)
		{
			FillInternalTypeCombo();
			DoCalculation();
		}

		private void optClose_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				DoCalculation();
			}
		}

		private void optOpen_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				DoCalculation();
			}
		}

		private void txtNoOfBeams_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			txtNoOfBeams.Text = Conversions.ToString((int)GetDefaultNoOfBeams());
		}

		private void ctlCollector_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
