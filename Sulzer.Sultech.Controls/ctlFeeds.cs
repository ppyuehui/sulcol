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
	public class ctlFeeds : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("ctrlBlend")]
		private ctrlBlend _ctrlBlend;

		[AccessedThroughProperty("cmdChangeToGasFeed")]
		private Button _cmdChangeToGasFeed;

		[AccessedThroughProperty("txtLiquidFeedRate")]
		private TextBox _txtLiquidFeedRate;

		[AccessedThroughProperty("txtLiquidFeedDensity")]
		private TextBox _txtLiquidFeedDensity;

		[AccessedThroughProperty("chkSuperheatedLiquidFeed")]
		private CheckBox _chkSuperheatedLiquidFeed;

		[AccessedThroughProperty("txtMassFractionOfFlashToTotalVapour")]
		private TextBox _txtMassFractionOfFlashToTotalVapour;

		[AccessedThroughProperty("cboFlashSystem")]
		private ComboBox _cboFlashSystem;

		[AccessedThroughProperty("lblMassFractionOfFlashToTotalVapour")]
		private Label _lblMassFractionOfFlashToTotalVapour;

		[AccessedThroughProperty("lblFeedLiquidFlashSystem")]
		private Label _lblFeedLiquidFlashSystem;

		[AccessedThroughProperty("fraFlash")]
		private GroupBox _fraFlash;

		[AccessedThroughProperty("txtPressureAtBoilingPoint")]
		private TextBox _txtPressureAtBoilingPoint;

		[AccessedThroughProperty("txtRingPipeTemperature")]
		private TextBox _txtRingPipeTemperature;

		[AccessedThroughProperty("lblPressureAtBoilingPoint")]
		private Label _lblPressureAtBoilingPoint;

		[AccessedThroughProperty("lblRingPipeTemperature")]
		private Label _lblRingPipeTemperature;

		[AccessedThroughProperty("fraRingPipeDesign")]
		private GroupBox _fraRingPipeDesign;

		[AccessedThroughProperty("_cmdOk_0")]
		private Button __cmdOk_0;

		[AccessedThroughProperty("lblLiquidFeedRate")]
		private Label _lblLiquidFeedRate;

		[AccessedThroughProperty("lblLiquidFeedDensity")]
		private Label _lblLiquidFeedDensity;

		[AccessedThroughProperty("fraFeedLiquid")]
		private GroupBox _fraFeedLiquid;

		[AccessedThroughProperty("chkMixedFeed")]
		private CheckBox _chkMixedFeed;

		[AccessedThroughProperty("txtVapourFeedRate")]
		private TextBox _txtVapourFeedRate;

		[AccessedThroughProperty("txtVapourFeedDensity")]
		private TextBox _txtVapourFeedDensity;

		[AccessedThroughProperty("_cmdOk_1")]
		private Button __cmdOk_1;

		[AccessedThroughProperty("lblMixedFeed")]
		private Label _lblMixedFeed;

		[AccessedThroughProperty("lblVapourFeedDensity")]
		private Label _lblVapourFeedDensity;

		[AccessedThroughProperty("lblVapourFeedRate")]
		private Label _lblVapourFeedRate;

		[AccessedThroughProperty("fraFeedGas")]
		private GroupBox _fraFeedGas;

		[AccessedThroughProperty("cboFeedLiquid")]
		private ComboBox _cboFeedLiquid;

		[AccessedThroughProperty("cboFeedGas")]
		private ComboBox _cboFeedGas;

		[AccessedThroughProperty("lblFeedLiquidDiam")]
		private Label _lblFeedLiquidDiam;

		[AccessedThroughProperty("lblFeedGasDiam")]
		private Label _lblFeedGasDiam;

		[AccessedThroughProperty("lblFeedDiameter")]
		private Label _lblFeedDiameter;

		[AccessedThroughProperty("LabelLiquid")]
		private Label _LabelLiquid;

		[AccessedThroughProperty("LabelGas")]
		private Label _LabelGas;

		[AccessedThroughProperty("fraFeeds")]
		private Panel _fraFeeds;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		private CSection mSection;

		private CFeedGas mFeedGas;

		private CFeedLiquid mFeedLiquid;

		private CStringValue mDistributorType;

		[AccessedThroughProperty("mCollectorType")]
		private CStringValue _mCollectorType;

		[AccessedThroughProperty("mFeedGasTypeGui")]
		private CStringGuiValue _mFeedGasTypeGui;

		[AccessedThroughProperty("mFeedLiquidTypeGui")]
		private CStringGuiValue _mFeedLiquidTypeGui;

		[AccessedThroughProperty("mFeedGasDiamGui")]
		private CGUIValue _mFeedGasDiamGui;

		[AccessedThroughProperty("mFeedLiquidDiamGui")]
		private CGUIValue _mFeedLiquidDiamGui;

		private CGUIValue mLiquidFeedRateGui;

		private CGUIValue mLiquidFeedDensityGui;

		private CGUIValue mVapourFeedRateGui;

		private CGUIValue mVapourFeedDensityGui;

		private CGUIValue mMassFractionOfFlashToTotalVapourGui;

		private CBoolGuiValue mSuperHeatedLiquidFeedGui;

		[AccessedThroughProperty("mFlashSystemGui")]
		private CStringGuiValue _mFlashSystemGui;

		private CGUIValue mRingPipeTemperatureGui;

		private CGUIValue mPboilGui;

		private CBoolGuiValue mMixedFeedGui;

		[AccessedThroughProperty("mClearanceLengthSide")]
		private CValue _mClearanceLengthSide;

		[AccessedThroughProperty("mClearanceLengthCenter")]
		private CValue _mClearanceLengthCenter;

		[AccessedThroughProperty("mClearanceLengthOffCenterInbord")]
		private CValue _mClearanceLengthOffCenterInbord;

		[AccessedThroughProperty("mClearanceLengthOffcenterOutboard")]
		private CValue _mClearanceLengthOffcenterOutboard;

		private IErrorHandlerStrategy mErrorHandler;

		private bool mInitializing;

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

		internal virtual Button cmdChangeToGasFeed
		{
			get
			{
				return _cmdChangeToGasFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdChangeToGasFeed_Click;
				if (_cmdChangeToGasFeed != null)
				{
					_cmdChangeToGasFeed.Click -= value2;
				}
				_cmdChangeToGasFeed = value;
				if (_cmdChangeToGasFeed != null)
				{
					_cmdChangeToGasFeed.Click += value2;
				}
			}
		}

		internal virtual TextBox txtLiquidFeedRate
		{
			get
			{
				return _txtLiquidFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidFeedRate_DoubleClick;
				if (_txtLiquidFeedRate != null)
				{
					_txtLiquidFeedRate.DoubleClick -= value2;
				}
				_txtLiquidFeedRate = value;
				if (_txtLiquidFeedRate != null)
				{
					_txtLiquidFeedRate.DoubleClick += value2;
				}
			}
		}

		internal virtual TextBox txtLiquidFeedDensity
		{
			get
			{
				return _txtLiquidFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidFeedDensity_DoubleClick;
				if (_txtLiquidFeedDensity != null)
				{
					_txtLiquidFeedDensity.DoubleClick -= value2;
				}
				_txtLiquidFeedDensity = value;
				if (_txtLiquidFeedDensity != null)
				{
					_txtLiquidFeedDensity.DoubleClick += value2;
				}
			}
		}

		internal virtual CheckBox chkSuperheatedLiquidFeed
		{
			get
			{
				return _chkSuperheatedLiquidFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkSuperheatedLiquidFeed = value;
			}
		}

		internal virtual TextBox txtMassFractionOfFlashToTotalVapour
		{
			get
			{
				return _txtMassFractionOfFlashToTotalVapour;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMassFractionOfFlashToTotalVapour = value;
			}
		}

		internal virtual ComboBox cboFlashSystem
		{
			get
			{
				return _cboFlashSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboFlashSystem = value;
			}
		}

		internal virtual Label lblMassFractionOfFlashToTotalVapour
		{
			get
			{
				return _lblMassFractionOfFlashToTotalVapour;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMassFractionOfFlashToTotalVapour = value;
			}
		}

		internal virtual Label lblFeedLiquidFlashSystem
		{
			get
			{
				return _lblFeedLiquidFlashSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidFlashSystem = value;
			}
		}

		internal virtual GroupBox fraFlash
		{
			get
			{
				return _fraFlash;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFlash = value;
			}
		}

		internal virtual TextBox txtPressureAtBoilingPoint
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

		internal virtual TextBox txtRingPipeTemperature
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

		internal virtual Label lblPressureAtBoilingPoint
		{
			get
			{
				return _lblPressureAtBoilingPoint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPressureAtBoilingPoint = value;
			}
		}

		internal virtual Label lblRingPipeTemperature
		{
			get
			{
				return _lblRingPipeTemperature;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRingPipeTemperature = value;
			}
		}

		internal virtual GroupBox fraRingPipeDesign
		{
			get
			{
				return _fraRingPipeDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraRingPipeDesign = value;
			}
		}

		internal virtual Button _cmdOk_0
		{
			get
			{
				return __cmdOk_0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (__cmdOk_0 != null)
				{
					__cmdOk_0.Click -= value2;
				}
				__cmdOk_0 = value;
				if (__cmdOk_0 != null)
				{
					__cmdOk_0.Click += value2;
				}
			}
		}

		internal virtual Label lblLiquidFeedRate
		{
			get
			{
				return _lblLiquidFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidFeedRate = value;
			}
		}

		internal virtual Label lblLiquidFeedDensity
		{
			get
			{
				return _lblLiquidFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidFeedDensity = value;
			}
		}

		internal virtual GroupBox fraFeedLiquid
		{
			get
			{
				return _fraFeedLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFeedLiquid = value;
			}
		}

		internal virtual CheckBox chkMixedFeed
		{
			get
			{
				return _chkMixedFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkMixedFeed = value;
			}
		}

		internal virtual TextBox txtVapourFeedRate
		{
			get
			{
				return _txtVapourFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtVapourFeedRate_DoubleClick;
				if (_txtVapourFeedRate != null)
				{
					_txtVapourFeedRate.DoubleClick -= value2;
				}
				_txtVapourFeedRate = value;
				if (_txtVapourFeedRate != null)
				{
					_txtVapourFeedRate.DoubleClick += value2;
				}
			}
		}

		internal virtual TextBox txtVapourFeedDensity
		{
			get
			{
				return _txtVapourFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtVapourFeedDensity_DoubleClick;
				if (_txtVapourFeedDensity != null)
				{
					_txtVapourFeedDensity.DoubleClick -= value2;
				}
				_txtVapourFeedDensity = value;
				if (_txtVapourFeedDensity != null)
				{
					_txtVapourFeedDensity.DoubleClick += value2;
				}
			}
		}

		internal virtual Button _cmdOk_1
		{
			get
			{
				return __cmdOk_1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (__cmdOk_1 != null)
				{
					__cmdOk_1.Click -= value2;
				}
				__cmdOk_1 = value;
				if (__cmdOk_1 != null)
				{
					__cmdOk_1.Click += value2;
				}
			}
		}

		internal virtual Label lblMixedFeed
		{
			get
			{
				return _lblMixedFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMixedFeed = value;
			}
		}

		internal virtual Label lblVapourFeedDensity
		{
			get
			{
				return _lblVapourFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVapourFeedDensity = value;
			}
		}

		internal virtual Label lblVapourFeedRate
		{
			get
			{
				return _lblVapourFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVapourFeedRate = value;
			}
		}

		internal virtual GroupBox fraFeedGas
		{
			get
			{
				return _fraFeedGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFeedGas = value;
			}
		}

		internal virtual ComboBox cboFeedLiquid
		{
			get
			{
				return _cboFeedLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboFeedLiquid = value;
			}
		}

		internal virtual ComboBox cboFeedGas
		{
			get
			{
				return _cboFeedGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboFeedGas = value;
			}
		}

		internal virtual Label lblFeedLiquidDiam
		{
			get
			{
				return _lblFeedLiquidDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidDiam = value;
			}
		}

		internal virtual Label lblFeedGasDiam
		{
			get
			{
				return _lblFeedGasDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedGasDiam = value;
			}
		}

		internal virtual Label lblFeedDiameter
		{
			get
			{
				return _lblFeedDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedDiameter = value;
			}
		}

		internal virtual Label LabelLiquid
		{
			get
			{
				return _LabelLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelLiquid = value;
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

		internal virtual Panel fraFeeds
		{
			get
			{
				return _fraFeeds;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFeeds = value;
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

		private virtual CStringGuiValue mFeedGasTypeGui
		{
			get
			{
				return _mFeedGasTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mFeedGasTypeGui_Click;
				if (_mFeedGasTypeGui != null)
				{
					_mFeedGasTypeGui.Click -= obj;
				}
				_mFeedGasTypeGui = value;
				if (_mFeedGasTypeGui != null)
				{
					_mFeedGasTypeGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mFeedLiquidTypeGui
		{
			get
			{
				return _mFeedLiquidTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mFeedLiquidTypeGui_Click;
				if (_mFeedLiquidTypeGui != null)
				{
					_mFeedLiquidTypeGui.Click -= obj;
				}
				_mFeedLiquidTypeGui = value;
				if (_mFeedLiquidTypeGui != null)
				{
					_mFeedLiquidTypeGui.Click += obj;
				}
			}
		}

		private virtual CGUIValue mFeedGasDiamGui
		{
			get
			{
				return _mFeedGasDiamGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mFeedGasDiamGui_CalculationRequired;
				if (_mFeedGasDiamGui != null)
				{
					_mFeedGasDiamGui.CalculationRequired -= obj;
				}
				_mFeedGasDiamGui = value;
				if (_mFeedGasDiamGui != null)
				{
					_mFeedGasDiamGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mFeedLiquidDiamGui
		{
			get
			{
				return _mFeedLiquidDiamGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mFeedLiquidDiamGui_CalculationRequired;
				if (_mFeedLiquidDiamGui != null)
				{
					_mFeedLiquidDiamGui.CalculationRequired -= obj;
				}
				_mFeedLiquidDiamGui = value;
				if (_mFeedLiquidDiamGui != null)
				{
					_mFeedLiquidDiamGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CStringGuiValue mFlashSystemGui
		{
			get
			{
				return _mFlashSystemGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mFlashSystemGui_Click;
				if (_mFlashSystemGui != null)
				{
					_mFlashSystemGui.Click -= obj;
				}
				_mFlashSystemGui = value;
				if (_mFlashSystemGui != null)
				{
					_mFlashSystemGui.Click += obj;
				}
			}
		}

		private virtual CValue mClearanceLengthSide
		{
			get
			{
				return _mClearanceLengthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = Value_Changed;
				if (_mClearanceLengthSide != null)
				{
					_mClearanceLengthSide.Changed -= obj;
				}
				_mClearanceLengthSide = value;
				if (_mClearanceLengthSide != null)
				{
					_mClearanceLengthSide.Changed += obj;
				}
			}
		}

		private virtual CValue mClearanceLengthCenter
		{
			get
			{
				return _mClearanceLengthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = Value_Changed;
				if (_mClearanceLengthCenter != null)
				{
					_mClearanceLengthCenter.Changed -= obj;
				}
				_mClearanceLengthCenter = value;
				if (_mClearanceLengthCenter != null)
				{
					_mClearanceLengthCenter.Changed += obj;
				}
			}
		}

		private virtual CValue mClearanceLengthOffCenterInbord
		{
			get
			{
				return _mClearanceLengthOffCenterInbord;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = Value_Changed;
				if (_mClearanceLengthOffCenterInbord != null)
				{
					_mClearanceLengthOffCenterInbord.Changed -= obj;
				}
				_mClearanceLengthOffCenterInbord = value;
				if (_mClearanceLengthOffCenterInbord != null)
				{
					_mClearanceLengthOffCenterInbord.Changed += obj;
				}
			}
		}

		private virtual CValue mClearanceLengthOffcenterOutboard
		{
			get
			{
				return _mClearanceLengthOffcenterOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = Value_Changed;
				if (_mClearanceLengthOffcenterOutboard != null)
				{
					_mClearanceLengthOffcenterOutboard.Changed -= obj;
				}
				_mClearanceLengthOffcenterOutboard = value;
				if (_mClearanceLengthOffcenterOutboard != null)
				{
					_mClearanceLengthOffcenterOutboard.Changed += obj;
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
			this.cmdChangeToGasFeed = new System.Windows.Forms.Button();
			this.txtLiquidFeedRate = new System.Windows.Forms.TextBox();
			this.ctrlBlend = new Sulzer.Sultech.Controls.ctrlBlend();
			this.fraFeedLiquid = new System.Windows.Forms.GroupBox();
			this.txtLiquidFeedDensity = new System.Windows.Forms.TextBox();
			this.chkSuperheatedLiquidFeed = new System.Windows.Forms.CheckBox();
			this.fraFlash = new System.Windows.Forms.GroupBox();
			this.txtMassFractionOfFlashToTotalVapour = new System.Windows.Forms.TextBox();
			this.cboFlashSystem = new System.Windows.Forms.ComboBox();
			this.lblMassFractionOfFlashToTotalVapour = new System.Windows.Forms.Label();
			this.lblFeedLiquidFlashSystem = new System.Windows.Forms.Label();
			this.fraRingPipeDesign = new System.Windows.Forms.GroupBox();
			this.txtPressureAtBoilingPoint = new System.Windows.Forms.TextBox();
			this.txtRingPipeTemperature = new System.Windows.Forms.TextBox();
			this.lblPressureAtBoilingPoint = new System.Windows.Forms.Label();
			this.lblRingPipeTemperature = new System.Windows.Forms.Label();
			this._cmdOk_0 = new System.Windows.Forms.Button();
			this.lblLiquidFeedRate = new System.Windows.Forms.Label();
			this.lblLiquidFeedDensity = new System.Windows.Forms.Label();
			this.fraFeedGas = new System.Windows.Forms.GroupBox();
			this.chkMixedFeed = new System.Windows.Forms.CheckBox();
			this.txtVapourFeedRate = new System.Windows.Forms.TextBox();
			this.txtVapourFeedDensity = new System.Windows.Forms.TextBox();
			this._cmdOk_1 = new System.Windows.Forms.Button();
			this.lblMixedFeed = new System.Windows.Forms.Label();
			this.lblVapourFeedDensity = new System.Windows.Forms.Label();
			this.lblVapourFeedRate = new System.Windows.Forms.Label();
			this.fraFeeds = new System.Windows.Forms.Panel();
			this.cboFeedLiquid = new System.Windows.Forms.ComboBox();
			this.cboFeedGas = new System.Windows.Forms.ComboBox();
			this.lblFeedLiquidDiam = new System.Windows.Forms.Label();
			this.lblFeedGasDiam = new System.Windows.Forms.Label();
			this.lblFeedDiameter = new System.Windows.Forms.Label();
			this.LabelLiquid = new System.Windows.Forms.Label();
			this.LabelGas = new System.Windows.Forms.Label();
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraFeedLiquid.SuspendLayout();
			this.fraFlash.SuspendLayout();
			this.fraRingPipeDesign.SuspendLayout();
			this.fraFeedGas.SuspendLayout();
			this.fraFeeds.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			this.SuspendLayout();
			this.cmdChangeToGasFeed.BackColor = System.Drawing.SystemColors.Control;
			this.cmdChangeToGasFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdChangeToGasFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdChangeToGasFeed.Location = new System.Drawing.Point(128, 160));
			this.cmdChangeToGasFeed.Name = "cmdChangeToGasFeed";
			this.cmdChangeToGasFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdChangeToGasFeed.Size = new System.Drawing.Size(49, 26));
			this.cmdChangeToGasFeed.TabIndex = 32;
			this.cmdChangeToGasFeed.Text = ">>>";
			this.ToolTip1.SetToolTip(this.cmdChangeToGasFeed, "Change to GasFeed...");
			this.cmdChangeToGasFeed.UseVisualStyleBackColor = false;
			this.cmdChangeToGasFeed.Visible = false;
			this.txtLiquidFeedRate.AcceptsReturn = true;
			this.txtLiquidFeedRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidFeedRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidFeedRate.Location = new System.Drawing.Point(108, 24));
			this.txtLiquidFeedRate.MaxLength = 0;
			this.txtLiquidFeedRate.Multiline = true;
			this.txtLiquidFeedRate.Name = "txtLiquidFeedRate";
			this.txtLiquidFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidFeedRate.Size = new System.Drawing.Size(73, 21));
			this.txtLiquidFeedRate.TabIndex = 18;
			this.txtLiquidFeedRate.Text = "0";
			this.ToolTip1.SetToolTip(this.txtLiquidFeedRate, "Doubleklick for default value.");
			this.ctrlBlend.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			point2 = (this.ctrlBlend.Location = new System.Drawing.Point(720, 256));
			this.ctrlBlend.Name = "ctrlBlend";
			size2 = (this.ctrlBlend.Size = new System.Drawing.Size(33, 41));
			this.ctrlBlend.TabIndex = 28;
			this.fraFeedLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.fraFeedLiquid.Controls.Add(this.cmdChangeToGasFeed);
			this.fraFeedLiquid.Controls.Add(this.txtLiquidFeedRate);
			this.fraFeedLiquid.Controls.Add(this.txtLiquidFeedDensity);
			this.fraFeedLiquid.Controls.Add(this.chkSuperheatedLiquidFeed);
			this.fraFeedLiquid.Controls.Add(this.fraFlash);
			this.fraFeedLiquid.Controls.Add(this.fraRingPipeDesign);
			this.fraFeedLiquid.Controls.Add(this._cmdOk_0);
			this.fraFeedLiquid.Controls.Add(this.lblLiquidFeedRate);
			this.fraFeedLiquid.Controls.Add(this.lblLiquidFeedDensity);
			this.fraFeedLiquid.Enabled = false;
			this.fraFeedLiquid.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFeedLiquid.Location = new System.Drawing.Point(360, 8));
			this.fraFeedLiquid.Name = "fraFeedLiquid";
			System.Windows.Forms.Padding padding2 = (this.fraFeedLiquid.Padding = new System.Windows.Forms.Padding(0));
			this.fraFeedLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFeedLiquid.Size = new System.Drawing.Size(201, 289));
			this.fraFeedLiquid.TabIndex = 11;
			this.fraFeedLiquid.TabStop = false;
			this.fraFeedLiquid.Text = "Liquid Feed";
			this.txtLiquidFeedDensity.AcceptsReturn = true;
			this.txtLiquidFeedDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidFeedDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidFeedDensity.Location = new System.Drawing.Point(108, 48));
			this.txtLiquidFeedDensity.MaxLength = 0;
			this.txtLiquidFeedDensity.Multiline = true;
			this.txtLiquidFeedDensity.Name = "txtLiquidFeedDensity";
			this.txtLiquidFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidFeedDensity.Size = new System.Drawing.Size(73, 21));
			this.txtLiquidFeedDensity.TabIndex = 19;
			this.txtLiquidFeedDensity.Text = "0";
			this.chkSuperheatedLiquidFeed.BackColor = System.Drawing.SystemColors.Control;
			this.chkSuperheatedLiquidFeed.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSuperheatedLiquidFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSuperheatedLiquidFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkSuperheatedLiquidFeed.Location = new System.Drawing.Point(10, 72));
			this.chkSuperheatedLiquidFeed.Name = "chkSuperheatedLiquidFeed";
			this.chkSuperheatedLiquidFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSuperheatedLiquidFeed.Size = new System.Drawing.Size(171, 19));
			this.chkSuperheatedLiquidFeed.TabIndex = 20;
			this.chkSuperheatedLiquidFeed.Text = "superheated liq. feed";
			this.chkSuperheatedLiquidFeed.UseVisualStyleBackColor = false;
			this.fraFlash.BackColor = System.Drawing.SystemColors.Control;
			this.fraFlash.Controls.Add(this.txtMassFractionOfFlashToTotalVapour);
			this.fraFlash.Controls.Add(this.cboFlashSystem);
			this.fraFlash.Controls.Add(this.lblMassFractionOfFlashToTotalVapour);
			this.fraFlash.Controls.Add(this.lblFeedLiquidFlashSystem);
			this.fraFlash.Enabled = false;
			this.fraFlash.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFlash.Location = new System.Drawing.Point(8, 96));
			this.fraFlash.Name = "fraFlash";
			padding2 = (this.fraFlash.Padding = new System.Windows.Forms.Padding(0));
			this.fraFlash.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFlash.Size = new System.Drawing.Size(181, 73));
			this.fraFlash.TabIndex = 15;
			this.fraFlash.TabStop = false;
			this.fraFlash.Text = "Flash";
			this.txtMassFractionOfFlashToTotalVapour.AcceptsReturn = true;
			this.txtMassFractionOfFlashToTotalVapour.BackColor = System.Drawing.SystemColors.Window;
			this.txtMassFractionOfFlashToTotalVapour.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMassFractionOfFlashToTotalVapour.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMassFractionOfFlashToTotalVapour.Location = new System.Drawing.Point(100, 16));
			this.txtMassFractionOfFlashToTotalVapour.MaxLength = 0;
			this.txtMassFractionOfFlashToTotalVapour.Multiline = true;
			this.txtMassFractionOfFlashToTotalVapour.Name = "txtMassFractionOfFlashToTotalVapour";
			this.txtMassFractionOfFlashToTotalVapour.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMassFractionOfFlashToTotalVapour.Size = new System.Drawing.Size(73, 21));
			this.txtMassFractionOfFlashToTotalVapour.TabIndex = 21;
			this.txtMassFractionOfFlashToTotalVapour.Text = "0";
			this.cboFlashSystem.BackColor = System.Drawing.SystemColors.Window;
			this.cboFlashSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFlashSystem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFlashSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboFlashSystem.Items.AddRange(new object[1] { "NONE" });
			point2 = (this.cboFlashSystem.Location = new System.Drawing.Point(100, 40));
			this.cboFlashSystem.Name = "cboFlashSystem";
			this.cboFlashSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFlashSystem.Size = new System.Drawing.Size(73, 21));
			this.cboFlashSystem.TabIndex = 22;
			this.lblMassFractionOfFlashToTotalVapour.AutoSize = true;
			this.lblMassFractionOfFlashToTotalVapour.BackColor = System.Drawing.SystemColors.Control;
			this.lblMassFractionOfFlashToTotalVapour.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMassFractionOfFlashToTotalVapour.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblMassFractionOfFlashToTotalVapour.Location = new System.Drawing.Point(5, 19));
			this.lblMassFractionOfFlashToTotalVapour.Name = "lblMassFractionOfFlashToTotalVapour";
			this.lblMassFractionOfFlashToTotalVapour.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMassFractionOfFlashToTotalVapour.Size = new System.Drawing.Size(83, 13));
			this.lblMassFractionOfFlashToTotalVapour.TabIndex = 17;
			this.lblMassFractionOfFlashToTotalVapour.Text = "Flash mFoG [%] ";
			this.lblMassFractionOfFlashToTotalVapour.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFeedLiquidFlashSystem.AutoSize = true;
			this.lblFeedLiquidFlashSystem.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedLiquidFlashSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidFlashSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedLiquidFlashSystem.Location = new System.Drawing.Point(5, 43));
			this.lblFeedLiquidFlashSystem.Name = "lblFeedLiquidFlashSystem";
			this.lblFeedLiquidFlashSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidFlashSystem.Size = new System.Drawing.Size(91, 13));
			this.lblFeedLiquidFlashSystem.TabIndex = 16;
			this.lblFeedLiquidFlashSystem.Text = "Feed flash system";
			this.fraRingPipeDesign.BackColor = System.Drawing.SystemColors.Control;
			this.fraRingPipeDesign.Controls.Add(this.txtPressureAtBoilingPoint);
			this.fraRingPipeDesign.Controls.Add(this.txtRingPipeTemperature);
			this.fraRingPipeDesign.Controls.Add(this.lblPressureAtBoilingPoint);
			this.fraRingPipeDesign.Controls.Add(this.lblRingPipeTemperature);
			this.fraRingPipeDesign.Enabled = false;
			this.fraRingPipeDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraRingPipeDesign.Location = new System.Drawing.Point(10, 176));
			this.fraRingPipeDesign.Name = "fraRingPipeDesign";
			padding2 = (this.fraRingPipeDesign.Padding = new System.Windows.Forms.Padding(0));
			this.fraRingPipeDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraRingPipeDesign.Size = new System.Drawing.Size(181, 73));
			this.fraRingPipeDesign.TabIndex = 12;
			this.fraRingPipeDesign.TabStop = false;
			this.fraRingPipeDesign.Text = "Ring pipe design";
			this.txtPressureAtBoilingPoint.AcceptsReturn = true;
			this.txtPressureAtBoilingPoint.BackColor = System.Drawing.SystemColors.Window;
			this.txtPressureAtBoilingPoint.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtPressureAtBoilingPoint.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtPressureAtBoilingPoint.Location = new System.Drawing.Point(100, 40));
			this.txtPressureAtBoilingPoint.MaxLength = 0;
			this.txtPressureAtBoilingPoint.Name = "txtPressureAtBoilingPoint";
			this.txtPressureAtBoilingPoint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtPressureAtBoilingPoint.Size = new System.Drawing.Size(73, 20));
			this.txtPressureAtBoilingPoint.TabIndex = 24;
			this.txtPressureAtBoilingPoint.Text = "0";
			this.txtRingPipeTemperature.AcceptsReturn = true;
			this.txtRingPipeTemperature.BackColor = System.Drawing.SystemColors.Window;
			this.txtRingPipeTemperature.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRingPipeTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRingPipeTemperature.Location = new System.Drawing.Point(100, 16));
			this.txtRingPipeTemperature.MaxLength = 0;
			this.txtRingPipeTemperature.Name = "txtRingPipeTemperature";
			this.txtRingPipeTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRingPipeTemperature.Size = new System.Drawing.Size(73, 20));
			this.txtRingPipeTemperature.TabIndex = 23;
			this.txtRingPipeTemperature.Text = "0";
			this.lblPressureAtBoilingPoint.AutoSize = true;
			this.lblPressureAtBoilingPoint.BackColor = System.Drawing.SystemColors.Control;
			this.lblPressureAtBoilingPoint.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureAtBoilingPoint.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureAtBoilingPoint.Location = new System.Drawing.Point(3, 43));
			this.lblPressureAtBoilingPoint.Name = "lblPressureAtBoilingPoint";
			this.lblPressureAtBoilingPoint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureAtBoilingPoint.Size = new System.Drawing.Size(61, 13));
			this.lblPressureAtBoilingPoint.TabIndex = 14;
			this.lblPressureAtBoilingPoint.Text = "pboil [mbar]";
			this.lblPressureAtBoilingPoint.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblRingPipeTemperature.AutoSize = true;
			this.lblRingPipeTemperature.BackColor = System.Drawing.SystemColors.Control;
			this.lblRingPipeTemperature.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRingPipeTemperature.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRingPipeTemperature.Location = new System.Drawing.Point(3, 19));
			this.lblRingPipeTemperature.Name = "lblRingPipeTemperature";
			this.lblRingPipeTemperature.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRingPipeTemperature.Size = new System.Drawing.Size(53, 13));
			this.lblRingPipeTemperature.TabIndex = 13;
			this.lblRingPipeTemperature.Text = "Temp. [C]";
			this.lblRingPipeTemperature.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this._cmdOk_0.BackColor = System.Drawing.SystemColors.Control;
			this._cmdOk_0.Cursor = System.Windows.Forms.Cursors.Default;
			this._cmdOk_0.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this._cmdOk_0.Location = new System.Drawing.Point(136, 256));
			this._cmdOk_0.Name = "_cmdOk_0";
			this._cmdOk_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._cmdOk_0.Size = new System.Drawing.Size(57, 25));
			this._cmdOk_0.TabIndex = 25;
			this._cmdOk_0.Text = "OK";
			this._cmdOk_0.UseVisualStyleBackColor = false;
			this.lblLiquidFeedRate.AutoSize = true;
			this.lblLiquidFeedRate.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFeedRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFeedRate.Location = new System.Drawing.Point(13, 27));
			this.lblLiquidFeedRate.Name = "lblLiquidFeedRate";
			this.lblLiquidFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFeedRate.Size = new System.Drawing.Size(70, 13));
			this.lblLiquidFeedRate.TabIndex = 27;
			this.lblLiquidFeedRate.Text = "FLmax [kg/h]";
			this.lblLiquidFeedDensity.AutoSize = true;
			this.lblLiquidFeedDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFeedDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFeedDensity.Location = new System.Drawing.Point(13, 51));
			this.lblLiquidFeedDensity.Name = "lblLiquidFeedDensity";
			this.lblLiquidFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFeedDensity.Size = new System.Drawing.Size(79, 13));
			this.lblLiquidFeedDensity.TabIndex = 26;
			this.lblLiquidFeedDensity.Text = "RhoFL [kg/m3]";
			this.fraFeedGas.BackColor = System.Drawing.SystemColors.Control;
			this.fraFeedGas.Controls.Add(this.chkMixedFeed);
			this.fraFeedGas.Controls.Add(this.txtVapourFeedRate);
			this.fraFeedGas.Controls.Add(this.txtVapourFeedDensity);
			this.fraFeedGas.Controls.Add(this._cmdOk_1);
			this.fraFeedGas.Controls.Add(this.lblMixedFeed);
			this.fraFeedGas.Controls.Add(this.lblVapourFeedDensity);
			this.fraFeedGas.Controls.Add(this.lblVapourFeedRate);
			this.fraFeedGas.Enabled = false;
			this.fraFeedGas.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFeedGas.Location = new System.Drawing.Point(568, 8));
			this.fraFeedGas.Name = "fraFeedGas";
			padding2 = (this.fraFeedGas.Padding = new System.Windows.Forms.Padding(0));
			this.fraFeedGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFeedGas.Size = new System.Drawing.Size(201, 121));
			this.fraFeedGas.TabIndex = 5;
			this.fraFeedGas.TabStop = false;
			this.fraFeedGas.Text = "Gas Feed";
			this.chkMixedFeed.BackColor = System.Drawing.SystemColors.Control;
			this.chkMixedFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMixedFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMixedFeed.Location = new System.Drawing.Point(136, 64));
			this.chkMixedFeed.Name = "chkMixedFeed";
			this.chkMixedFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMixedFeed.Size = new System.Drawing.Size(17, 17));
			this.chkMixedFeed.TabIndex = 33;
			this.chkMixedFeed.Text = "Check1";
			this.chkMixedFeed.UseVisualStyleBackColor = false;
			this.txtVapourFeedRate.AcceptsReturn = true;
			this.txtVapourFeedRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtVapourFeedRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtVapourFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtVapourFeedRate.Location = new System.Drawing.Point(108, 16));
			this.txtVapourFeedRate.MaxLength = 0;
			this.txtVapourFeedRate.Multiline = true;
			this.txtVapourFeedRate.Name = "txtVapourFeedRate";
			this.txtVapourFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtVapourFeedRate.Size = new System.Drawing.Size(73, 21));
			this.txtVapourFeedRate.TabIndex = 6;
			this.txtVapourFeedRate.Text = "0";
			this.txtVapourFeedDensity.AcceptsReturn = true;
			this.txtVapourFeedDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtVapourFeedDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtVapourFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtVapourFeedDensity.Location = new System.Drawing.Point(108, 40));
			this.txtVapourFeedDensity.MaxLength = 0;
			this.txtVapourFeedDensity.Multiline = true;
			this.txtVapourFeedDensity.Name = "txtVapourFeedDensity";
			this.txtVapourFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtVapourFeedDensity.Size = new System.Drawing.Size(73, 21));
			this.txtVapourFeedDensity.TabIndex = 7;
			this.txtVapourFeedDensity.Text = "0";
			this._cmdOk_1.BackColor = System.Drawing.SystemColors.Control;
			this._cmdOk_1.Cursor = System.Windows.Forms.Cursors.Default;
			this._cmdOk_1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this._cmdOk_1.Location = new System.Drawing.Point(124, 88));
			this._cmdOk_1.Name = "_cmdOk_1";
			this._cmdOk_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._cmdOk_1.Size = new System.Drawing.Size(57, 25));
			this._cmdOk_1.TabIndex = 8;
			this._cmdOk_1.Text = "OK";
			this._cmdOk_1.UseVisualStyleBackColor = false;
			this.lblMixedFeed.AutoSize = true;
			this.lblMixedFeed.BackColor = System.Drawing.SystemColors.Control;
			this.lblMixedFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMixedFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMixedFeed.Location = new System.Drawing.Point(10, 64));
			this.lblMixedFeed.Name = "lblMixedFeed";
			this.lblMixedFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMixedFeed.Size = new System.Drawing.Size(62, 13));
			this.lblMixedFeed.TabIndex = 34;
			this.lblMixedFeed.Text = "Mixed Feed";
			this.lblVapourFeedDensity.AutoSize = true;
			this.lblVapourFeedDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblVapourFeedDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVapourFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVapourFeedDensity.Location = new System.Drawing.Point(10, 43));
			this.lblVapourFeedDensity.Name = "lblVapourFeedDensity";
			this.lblVapourFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVapourFeedDensity.Size = new System.Drawing.Size(81, 13));
			this.lblVapourFeedDensity.TabIndex = 10;
			this.lblVapourFeedDensity.Text = "RhoFG [kg/m3]";
			this.lblVapourFeedRate.AutoSize = true;
			this.lblVapourFeedRate.BackColor = System.Drawing.Color.Transparent;
			this.lblVapourFeedRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVapourFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVapourFeedRate.Location = new System.Drawing.Point(10, 19));
			this.lblVapourFeedRate.Name = "lblVapourFeedRate";
			this.lblVapourFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVapourFeedRate.Size = new System.Drawing.Size(72, 13));
			this.lblVapourFeedRate.TabIndex = 9;
			this.lblVapourFeedRate.Text = "FGmax [kg/h]";
			this.fraFeeds.BackColor = System.Drawing.SystemColors.Control;
			this.fraFeeds.Controls.Add(this.cboFeedLiquid);
			this.fraFeeds.Controls.Add(this.cboFeedGas);
			this.fraFeeds.Controls.Add(this.lblFeedLiquidDiam);
			this.fraFeeds.Controls.Add(this.lblFeedGasDiam);
			this.fraFeeds.Controls.Add(this.lblFeedDiameter);
			this.fraFeeds.Controls.Add(this.LabelLiquid);
			this.fraFeeds.Controls.Add(this.LabelGas);
			this.fraFeeds.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraFeeds.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFeeds.Location = new System.Drawing.Point(0, 0));
			this.fraFeeds.Name = "fraFeeds";
			this.fraFeeds.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFeeds.Size = new System.Drawing.Size(153, 161));
			this.fraFeeds.TabIndex = 0;
			this.cboFeedLiquid.BackColor = System.Drawing.SystemColors.Window;
			this.cboFeedLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFeedLiquid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFeedLiquid.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFeedLiquid.Location = new System.Drawing.Point(36, 40));
			this.cboFeedLiquid.Name = "cboFeedLiquid";
			this.cboFeedLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFeedLiquid.Size = new System.Drawing.Size(73, 21));
			this.cboFeedLiquid.TabIndex = 2;
			this.cboFeedGas.BackColor = System.Drawing.SystemColors.Window;
			this.cboFeedGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFeedGas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFeedGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFeedGas.Location = new System.Drawing.Point(36, 16));
			this.cboFeedGas.Name = "cboFeedGas";
			this.cboFeedGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFeedGas.Size = new System.Drawing.Size(74, 21));
			this.cboFeedGas.TabIndex = 1;
			this.lblFeedLiquidDiam.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFeedLiquidDiam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFeedLiquidDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidDiam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedLiquidDiam.Location = new System.Drawing.Point(112, 41));
			this.lblFeedLiquidDiam.Name = "lblFeedLiquidDiam";
			this.lblFeedLiquidDiam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidDiam.Size = new System.Drawing.Size(37, 17));
			this.lblFeedLiquidDiam.TabIndex = 31;
			this.lblFeedLiquidDiam.Text = "0";
			this.lblFeedGasDiam.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFeedGasDiam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFeedGasDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedGasDiam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedGasDiam.Location = new System.Drawing.Point(112, 18));
			this.lblFeedGasDiam.Name = "lblFeedGasDiam";
			this.lblFeedGasDiam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedGasDiam.Size = new System.Drawing.Size(37, 17));
			this.lblFeedGasDiam.TabIndex = 30;
			this.lblFeedGasDiam.Text = "0";
			this.lblFeedDiameter.AutoSize = true;
			this.lblFeedDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedDiameter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFeedDiameter.Location = new System.Drawing.Point(101, 0));
			this.lblFeedDiameter.Name = "lblFeedDiameter";
			this.lblFeedDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedDiameter.Size = new System.Drawing.Size(49, 13));
			this.lblFeedDiameter.TabIndex = 29;
			this.lblFeedDiameter.Text = "Diam [...]";
			this.LabelLiquid.AutoSize = true;
			this.LabelLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.LabelLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelLiquid.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelLiquid.Location = new System.Drawing.Point(3, 44));
			this.LabelLiquid.Name = "LabelLiquid";
			this.LabelLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelLiquid.Size = new System.Drawing.Size(35, 13));
			this.LabelLiquid.TabIndex = 4;
			this.LabelLiquid.Text = "Liquid";
			this.LabelGas.AutoSize = true;
			this.LabelGas.BackColor = System.Drawing.SystemColors.Control;
			this.LabelGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelGas.Location = new System.Drawing.Point(4, 19));
			this.LabelGas.Name = "LabelGas";
			this.LabelGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelGas.Size = new System.Drawing.Size(26, 13));
			this.LabelGas.TabIndex = 3;
			this.LabelGas.Text = "Gas";
			this.epWarning.ContainerControl = this;
			this.epError.ContainerControl = this;
			this.Controls.Add(this.ctrlBlend);
			this.Controls.Add(this.fraFeedLiquid);
			this.Controls.Add(this.fraFeedGas);
			this.Controls.Add(this.fraFeeds);
			this.Name = "ctlFeeds";
			size2 = (this.Size = new System.Drawing.Size(779, 308));
			this.fraFeedLiquid.ResumeLayout(false);
			this.fraFeedLiquid.PerformLayout();
			this.fraFlash.ResumeLayout(false);
			this.fraFlash.PerformLayout();
			this.fraRingPipeDesign.ResumeLayout(false);
			this.fraRingPipeDesign.PerformLayout();
			this.fraFeedGas.ResumeLayout(false);
			this.fraFeedGas.PerformLayout();
			this.fraFeeds.ResumeLayout(false);
			this.fraFeeds.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			this.ResumeLayout(false);
		}

		public ctlFeeds()
		{
			base.Disposed += ctlFeeds_Disposed;
			mLiquidFeedRateGui = new CGUIValue();
			mLiquidFeedDensityGui = new CGUIValue();
			mVapourFeedRateGui = new CGUIValue();
			mVapourFeedDensityGui = new CGUIValue();
			mMassFractionOfFlashToTotalVapourGui = new CGUIValue();
			mSuperHeatedLiquidFeedGui = new CBoolGuiValue();
			mRingPipeTemperatureGui = new CGUIValue();
			mPboilGui = new CGUIValue();
			mMixedFeedGui = new CBoolGuiValue();
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			mInitializing = false;
		}

		public void Init(CSection aSection)
		{
			mInitializing = true;
			DisposeGuiValues();
			mSection = aSection;
			mFeedLiquidTypeGui = new CStringGuiValue();
			mFeedGasTypeGui = new CStringGuiValue();
			mFlashSystemGui = new CStringGuiValue();
			mFeedGasDiamGui = new CGUIValue();
			mFeedLiquidDiamGui = new CGUIValue();
			mLiquidFeedRateGui = new CGUIValue();
			mLiquidFeedDensityGui = new CGUIValue();
			mMassFractionOfFlashToTotalVapourGui = new CGUIValue();
			mSuperHeatedLiquidFeedGui = new CBoolGuiValue();
			mRingPipeTemperatureGui = new CGUIValue();
			mPboilGui = new CGUIValue();
			mVapourFeedRateGui = new CGUIValue();
			mVapourFeedDensityGui = new CGUIValue();
			mMixedFeedGui = new CBoolGuiValue();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			ResetErrors();
			mFeedGas = (CFeedGas)aSection.SectionInternals.Internals[Conversions.ToString(4)];
			mFeedLiquid = (CFeedLiquid)aSection.SectionInternals.Internals[Conversions.ToString(5)];
			mDistributorType = (CStringValue)NewLateBinding.LateGet(aSection.SectionInternals.Internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null);
			mCollectorType = (CStringValue)NewLateBinding.LateGet(aSection.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null);
			InitComponent();
			mInitializing = false;
		}

		private void InitComponent()
		{
			mFeedGasTypeGui = new CStringGuiValue();
			mFeedLiquidTypeGui = new CStringGuiValue();
			FillCombos();
			mFeedGasTypeGui.Init(mFeedGas.InternalType, mErrorHandler).ConnectComboBox(cboFeedGas);
			mFeedLiquidTypeGui.Init(mFeedLiquid.InternalType, mErrorHandler).ConnectComboBox(cboFeedLiquid);
			mFeedGasDiamGui.Init(mFeedGas.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblFeedGasDiam, aUserCanChange: true).ConnectUnitTypeLabel(lblFeedDiameter);
			mFeedLiquidDiamGui.Init(mFeedLiquid.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblFeedLiquidDiam, aUserCanChange: true);
			mLiquidFeedRateGui.Init(mFeedLiquid.LiquidFeedRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidFeedRate, txtLiquidFeedRate_Leave).ConnectUnitTypeLabel(lblLiquidFeedRate);
			mLiquidFeedDensityGui.Init(mFeedLiquid.LiquidFeedDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidFeedDensity, txtLiquidFeedDensity_Leave).ConnectUnitTypeLabel(lblLiquidFeedDensity);
			mMassFractionOfFlashToTotalVapourGui.Init(mFeedLiquid.MassPercentOfFlashToTotalVapour, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMassFractionOfFlashToTotalVapour, txtMassFractionOfFlashToTotalVapour_Leave).ConnectUnitTypeLabel(lblMassFractionOfFlashToTotalVapour);
			mSuperHeatedLiquidFeedGui.Init(mFeedLiquid.SuperheatedLiquidFeed).ConnectCheckBox(chkSuperheatedLiquidFeed, aInvertValue: false, chkSuperheatedLiquidFeed_CheckStateChanged);
			mFlashSystemGui.Init(mFeedLiquid.FlashSystem, mErrorHandler).ConnectComboBox(cboFlashSystem);
			mRingPipeTemperatureGui.Init(mFeedLiquid.RingPipeTemperature, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRingPipeTemperature, txtRingPipeTemperature_Leave).ConnectUnitTypeLabel(lblRingPipeTemperature);
			mPboilGui.Init(mFeedLiquid.PressureAtBoilingPoint, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtPressureAtBoilingPoint, txtPressureAtBoilingPoint_Leave).ConnectUnitTypeLabel(lblPressureAtBoilingPoint);
			mVapourFeedRateGui.Init(mFeedGas.GasFeedRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtVapourFeedRate).ConnectUnitTypeLabel(lblVapourFeedRate);
			mVapourFeedDensityGui.Init(mFeedGas.GasFeedDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtVapourFeedDensity).ConnectUnitTypeLabel(lblVapourFeedDensity);
			mMixedFeedGui.Init(mFeedGas.MixedFeed).ConnectCheckBox(chkMixedFeed);
			if (!mSection.IsLast() && mSection.NextSection.SectionType == CSection.eSectionType.stTRAY)
			{
				mClearanceLengthSide = mSection.NextSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength;
				mClearanceLengthCenter = mSection.NextSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength;
				mClearanceLengthOffCenterInbord = mSection.NextSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard;
				mClearanceLengthOffcenterOutboard = mSection.NextSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard;
			}
			RefreshFeedLiquidCombo(mSection.GetInternalVars());
			SetControlsEnabled();
		}

		private void FillCombos()
		{
			FillGasFeedTypeCombo();
			RefreshFeedLiquidCombo(mSection.GetInternalVars());
		}

		private void FillGasFeedTypeCombo()
		{
			cboFeedGas.Items.Clear();
			checked
			{
				switch (mSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
				{
					cboFeedGas.Items.Clear();
					short num = 0;
					do
					{
						cboFeedGas.Items.Add(mdlSulcolGlobals.gasfeed_type[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 4);
					break;
				}
				case CSection.eSectionType.stTRAY:
					cboFeedGas.Items.Add("NONE");
					cboFeedGas.Items.Add("GD");
					cboFeedGas.Items.Add("GDP");
					cboFeedGas.Items.Add("GIG");
					cboFeedGas.Items.Add("GIO");
					cboFeedGas.Items.Add("GIV");
					break;
				}
				mFeedGasTypeGui.ReInit();
			}
		}

		private void AddLiquidFeedItemsTray()
		{
			if (!mSection.IsLast())
			{
				cboFeedLiquid.Items.Add("LD");
				cboFeedLiquid.Items.Add("LTE");
				cboFeedLiquid.Items.Add("LDP");
				cboFeedLiquid.Items.Add("LTT");
				cboFeedLiquid.Items.Add("LTH");
				cboFeedLiquid.Items.Add("LTS");
			}
			switch (mCollectorType.RawValue)
			{
			case "SK":
			case "SKT":
			case "SGO":
			case "SGP":
				cboFeedLiquid.Items.Add("LS");
				break;
			}
		}

		private void SetControlsEnabled()
		{
			InternalBase internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(1)];
			if (mSection.IsLast())
			{
				cboFeedGas.Enabled = true;
				cboFeedGas.BackColor = Color.White;
				lblFeedGasDiam.Enabled = true;
				chkSuperheatedLiquidFeed.Enabled = false;
				if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) == 0)
				{
					cboFeedLiquid.Enabled = false;
					cboFeedLiquid.BackColor = SystemColors.GrayText;
					lblFeedLiquidDiam.Enabled = false;
				}
				else
				{
					cboFeedLiquid.Enabled = true;
					cboFeedLiquid.BackColor = Color.White;
					lblFeedLiquidDiam.Enabled = true;
				}
			}
			else
			{
				cboFeedGas.Enabled = true;
				cboFeedGas.BackColor = Color.White;
				lblFeedGasDiam.Enabled = true;
				chkSuperheatedLiquidFeed.Enabled = true;
				cboFeedLiquid.Enabled = true;
				cboFeedLiquid.BackColor = Color.White;
				lblFeedLiquidDiam.Enabled = true;
			}
		}

		public void MakeRecommendation(CInternalVars iv)
		{
			if (iv.maxsec == 1)
			{
				if (Operators.CompareString(iv.liqfeed_type_f, "NONE", TextCompare: false) != 0)
				{
					iv.liqdroff_type_f = "NONE";
				}
				if (Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) != 0)
				{
					iv.gasdroff_type_f = "NONE";
				}
			}
			RefreshFeedLiquidCombo(iv);
			if (Operators.CompareString(cboFeedGas.Text, "NONE", TextCompare: false) == 0)
			{
				iv.gasfeed_diam_f = 0.0;
			}
			if (iv.NextSec().mixbed_f)
			{
				cboFeedGas.Items.Clear();
				cboFeedGas.Items.Add(mdlSulcolGlobals.gasfeed_type[0]);
				cboFeedGas.Text = "NONE";
			}
			else if (mSection.IsLast() && Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) == 0)
			{
				if (iv.diam <= 0.5)
				{
					iv.gasfeed_type_f = "GD";
				}
				else
				{
					iv.gasfeed_type_f = "GDP";
				}
				iv.gasfeed_diam_f = mdlInternalsCalc.CalculateGasInletDiameter(iv);
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				iv.liqdroff_diam_f = 0.0;
			}
		}

		public void RefreshFeedLiquidCombo(CInternalVars iv)
		{
			cboFeedLiquid.Items.Clear();
			cboFeedLiquid.Items.Add("NONE");
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				AddLiquidFeedItemsTray();
			}
			else
			{
				if (Operators.CompareString(Strings.Left(iv.sm_txt_f, 2), "SK", TextCompare: false) == 0)
				{
					cboFeedLiquid.Items.Add("LS");
				}
				string aOldInletType = iv.liqfeed_type_f;
				ref string vt_txt_f = ref iv.NextSec().vt_txt_f;
				string aCollectorType = iv.sm_txt_f;
				ComboBox aFeedLiquidCombo = cboFeedLiquid;
				bool aIsMixed = iv.mixbed_f;
				bool num = mdlInternalsCalc.refresh_liqinlet(ref vt_txt_f, ref aCollectorType, ref aOldInletType, ref aFeedLiquidCombo, ref aIsMixed);
				cboFeedLiquid = aFeedLiquidCombo;
				if (!num && (mSection.IsLast() || mSection.NextSection.SectionType == CSection.eSectionType.stPacking))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(mSection.SectionInternals.Internals[Conversions.ToString(5)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				if (!mSection.IsLast() && mSection.NextSection.SectionType == CSection.eSectionType.stTRAY)
				{
					AddLiquidFeedItemsTray();
				}
			}
			if (mFeedLiquidTypeGui != null)
			{
				mFeedLiquidTypeGui.ReInit();
			}
			if (Operators.CompareString(cboFeedLiquid.Text, "NONE", TextCompare: false) == 0)
			{
				mFeedLiquid.NozzleDiameter.SI = 0.0;
			}
		}

		private void SetFeedControlsEnabled()
		{
			CFeedLiquid cFeedLiquid = (CFeedLiquid)mSection.SectionInternals.Internals[Conversions.ToString(5)];
			if (Operators.CompareString(cboFeedLiquid.Text, "NONE", TextCompare: false) == 0)
			{
				txtLiquidFeedRate.Text = Conversions.ToString(0);
				txtLiquidFeedDensity.Text = Conversions.ToString(0);
				txtMassFractionOfFlashToTotalVapour.Text = Conversions.ToString(0);
				chkSuperheatedLiquidFeed.CheckState = CheckState.Unchecked;
				cFeedLiquid.FlashSystem.RawValue = "NONE";
				txtPressureAtBoilingPoint.Text = Conversions.ToString(0);
				txtRingPipeTemperature.Text = Conversions.ToString(0);
			}
			else if (Conversion.Val(txtMassFractionOfFlashToTotalVapour.Text) != 0.0)
			{
				if (Operators.CompareString(cFeedLiquid.FlashSystem.RawValue, "R", TextCompare: false) == 0)
				{
					fraRingPipeDesign.Enabled = true;
					txtPressureAtBoilingPoint.BackColor = Color.White;
					txtRingPipeTemperature.BackColor = Color.White;
				}
				else
				{
					fraRingPipeDesign.Enabled = false;
					txtPressureAtBoilingPoint.BackColor = SystemColors.GrayText;
					txtRingPipeTemperature.BackColor = SystemColors.GrayText;
				}
			}
			if (chkSuperheatedLiquidFeed.CheckState == CheckState.Checked)
			{
				fraFlash.Enabled = true;
				txtMassFractionOfFlashToTotalVapour.BackColor = Color.White;
				cboFlashSystem.BackColor = Color.White;
			}
			else
			{
				fraFlash.Enabled = false;
				txtMassFractionOfFlashToTotalVapour.BackColor = SystemColors.GrayText;
				cboFlashSystem.BackColor = SystemColors.GrayText;
				txtPressureAtBoilingPoint.BackColor = SystemColors.GrayText;
				txtRingPipeTemperature.BackColor = SystemColors.GrayText;
			}
			if (Operators.CompareString(cboFeedGas.Text, "NONE", TextCompare: false) == 0)
			{
				txtVapourFeedRate.Text = Conversions.ToString(0);
				txtVapourFeedDensity.Text = Conversions.ToString(0);
				txtVapourFeedRate.BackColor = SystemColors.GrayText;
				txtVapourFeedDensity.BackColor = SystemColors.GrayText;
				fraFeedGas.Enabled = false;
			}
			else
			{
				fraFeedGas.Enabled = true;
				txtVapourFeedRate.BackColor = Color.White;
				txtVapourFeedDensity.BackColor = Color.White;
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
					mFeedGas.CalculateNozzleDiameter(mSection, aOldCalculation: true);
					break;
				case CSection.eSectionType.stTRAY:
					mFeedGas.CalculateNozzleDiameter(mSection);
					break;
				}
				mFeedLiquid.CalculateNozzleDiameter(mSection);
			}
		}

		private void chkSuperheatedLiquidFeed_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing)
			{
				return;
			}
			SetFeedControlsEnabled();
			CFeedLiquid cFeedLiquid = (CFeedLiquid)mSection.SectionInternals.Internals[Conversions.ToString(5)];
			if (!mSection.IsLast())
			{
				if (chkSuperheatedLiquidFeed.CheckState == CheckState.Checked)
				{
					if (mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false) - mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_UnifiedValue(aForceThrough: false) <= 0.0)
					{
						cFeedLiquid.MassPercentOfFlashToTotalVapour.WarningMessage = mdlSulcolGlobals.note[92];
					}
					else
					{
						if (mFeedLiquid.MassPercentOfFlashToTotalVapour.US == 0.0)
						{
							mFeedLiquid.MassPercentOfFlashToTotalVapour.US = 100.0 * ((mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false) - mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_UnifiedValue(aForceThrough: false)) / mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false));
						}
						txtMassFractionOfFlashToTotalVapour_Leave(txtMassFractionOfFlashToTotalVapour, new EventArgs());
						DoCalculation();
					}
				}
				else
				{
					mFeedLiquid.MassPercentOfFlashToTotalVapour.US = 0.0;
					txtMassFractionOfFlashToTotalVapour.Text = mFeedLiquid.MassPercentOfFlashToTotalVapour.ValueAsString;
				}
			}
			cFeedLiquid = null;
		}

		private void cmdChangeToGasFeed_Click(object eventSender, EventArgs eventArgs)
		{
			ctrlBlend.BlendOut();
			double.TryParse(txtLiquidFeedRate.Text, out var result);
			double.TryParse(txtMassFractionOfFlashToTotalVapour.Text, out var result2);
			cboFeedGas.SelectedIndex = 2;
			txtVapourFeedRate.Text = Conversions.ToString(result2 / 100.0 * result);
			chkMixedFeed.CheckState = CheckState.Checked;
			mFeedLiquid.InternalType.RawValue = "NONE";
			mFeedLiquid.LiquidFeedRate.US = 0.0;
			mFeedLiquid.LiquidFeedDensity.US = 0.0;
			mFeedLiquid.MassPercentOfFlashToTotalVapour.US = 0.0;
			mFeedLiquid.SuperheatedLiquidFeed.RawValue = false;
			txtVapourFeedRate.Focus();
			txtVapourFeedDensity.Focus();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
			ctrlBlend.BlendOut();
		}

		private void SetRecommendedValue(Label aTextBox, double aNewValue, CValue aValue)
		{
			if (aNewValue != 0.0 && aValue.SI == 0.0)
			{
				aValue.SI = aNewValue;
				Label label = aTextBox;
				ToolTip1.SetToolTip(aTextBox, "Recommended: " + aValue.ValueAsString);
				label = null;
			}
		}

		private void mCollectorType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			RefreshFeedLiquidCombo(mSection.GetInternalVars());
			SetControlsEnabled();
		}

		private void mFeedGasDiamGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mFeedGasTypeGui_Click()
		{
			if (Operators.CompareString(cboFeedGas.Text, "NONE", TextCompare: false) != 0)
			{
				if (double.TryParse(txtVapourFeedRate.Text, out var result) && result < 0.0)
				{
					mFeedGas.GasFeedRate.WarningMessage = mdlSulcolGlobals.note[92];
				}
				ctrlBlend.BlendIn(fraFeedGas, fraFeeds, 4, ctrlBlend.eBlendInMethod.bimBottomRightToTopLeft);
			}
			else
			{
				mFeedGas.NozzleDiameter.US = 0.0;
				mFeedGas.GasFeedRate.US = 0.0;
				mVapourFeedRateGui.ForceGuiElementChange();
				mFeedGas.GasFeedDensity.US = 0.0;
				mVapourFeedDensityGui.ForceGuiElementChange();
				ctrlBlend.BlendOut();
			}
			mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasFeed, checked((short)mSection.SectionNumber));
			SetFeedControlsEnabled();
			DoCalculation();
		}

		private void mFeedLiquidDiamGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mFeedLiquidTypeGui_Click()
		{
			if (Operators.CompareString(cboFeedLiquid.Text, "NONE", TextCompare: false) != 0)
			{
				if (Conversions.ToDouble(txtLiquidFeedRate.Text) < 0.0)
				{
					mFeedLiquid.LiquidFeedRate.WarningMessage = mdlSulcolGlobals.note[92];
				}
				ctrlBlend.BlendIn(fraFeedLiquid, fraFeeds, 4, ctrlBlend.eBlendInMethod.bimBottomRightToTopLeft);
			}
			else
			{
				mFeedLiquid.NozzleDiameter.US = 0.0;
				mFeedLiquid.LiquidFeedRate.US = 0.0;
				mLiquidFeedRateGui.ForceGuiElementChange();
				mFeedLiquid.LiquidFeedDensity.US = 0.0;
				mLiquidFeedDensityGui.ForceGuiElementChange();
				ctrlBlend.BlendOut();
			}
			mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, checked((short)mSection.SectionNumber));
			SetFeedControlsEnabled();
			DoCalculation();
		}

		private void mFlashSystemGui_Click()
		{
			SetFeedControlsEnabled();
		}

		private void DoCalculation()
		{
			ValidateInput();
			DoCalculate();
			DoCalculate();
			ValidateInput();
		}

		private void ResetErrors()
		{
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetErrors(new Control[10] { cboFeedLiquid, cboFeedGas, txtLiquidFeedRate, txtLiquidFeedDensity, txtMassFractionOfFlashToTotalVapour, chkSuperheatedLiquidFeed, txtPressureAtBoilingPoint, txtRingPipeTemperature, txtLiquidFeedRate, txtLiquidFeedDensity });
			}
		}

		private void txtLiquidFeedDensity_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			CFeedLiquid cFeedLiquid = (CFeedLiquid)mSection.SectionInternals.Internals[Conversions.ToString(5)];
			if ((Operators.CompareString(cboFeedLiquid.Text, "NONE", TextCompare: false) != 0) & !mSection.IsLast())
			{
				if (mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_UnifiedValue(aForceThrough: false) <= mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_UnifiedValue(aForceThrough: false))
				{
					cFeedLiquid.LiquidFeedRate.WarningMessage = "The given fluid data is not acceptable to make a recommendation.";
				}
				else
				{
					mFeedLiquid.LiquidFeedRate.SetUnifiedValue(mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_UnifiedValue(aForceThrough: false) - mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_UnifiedValue(aForceThrough: false));
					mFeedLiquid.LiquidFeedDensity.SetUnifiedValue(mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.get_UnifiedValue(aForceThrough: false));
				}
			}
			DoCalculation();
			cFeedLiquid = null;
		}

		private void txtLiquidFeedDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidFeedRate_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			txtLiquidFeedDensity_DoubleClick(txtLiquidFeedDensity, new EventArgs());
		}

		private void txtLiquidFeedRate_Leave(object eventSender, EventArgs eventArgs)
		{
			mErrorHandler.ResetErrors(new Control[2] { txtLiquidFeedRate, txtMassFractionOfFlashToTotalVapour });
			DoCalculation();
		}

		private void txtMassFractionOfFlashToTotalVapour_Leave(object eventSender, EventArgs eventArgs)
		{
			CInternalVars internalVars = mSection.GetInternalVars();
			mErrorHandler.ResetErrors(new Control[2] { txtLiquidFeedRate, txtMassFractionOfFlashToTotalVapour });
			if ((Conversion.Val(txtMassFractionOfFlashToTotalVapour.Text) < 0.0) | (Conversion.Val(txtMassFractionOfFlashToTotalVapour.Text) > 100.0))
			{
				mFeedLiquid.MassPercentOfFlashToTotalVapour.ErrorMessage = mdlSulcolGlobals.note[93];
			}
			string left = cboFlashSystem.Text;
			cboFlashSystem.Items.Clear();
			cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[0]);
			bool flag = default(bool);
			if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[0], TextCompare: false) == 0)
			{
				flag = true;
			}
			if (Conversion.Val(txtMassFractionOfFlashToTotalVapour.Text) != 0.0)
			{
				if (internalVars.press_top_f >= 4000.0)
				{
					if (internalVars.diamf < 1.0)
					{
						if (Operators.CompareString(cboFeedLiquid.Text, "LR", TextCompare: false) == 0)
						{
							cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[2]);
							if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[2], TextCompare: false) == 0)
							{
								flag = true;
							}
							cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[3]);
						}
						else
						{
							mFeedLiquid.FlashSystem.ErrorMessage = "Choose a LR sytem !";
						}
					}
					else if (internalVars.diamf >= 1.0)
					{
						if (Operators.CompareString(cboFeedLiquid.Text, "LS", TextCompare: false) == 0)
						{
							if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) <= 15.0)
							{
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[3]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[3], TextCompare: false) == 0)
								{
									flag = true;
								}
							}
							else if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) > 15.0)
							{
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[4]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[4], TextCompare: false) == 0)
								{
									flag = true;
								}
							}
						}
						else
						{
							mFeedLiquid.FlashSystem.ErrorMessage = "Choose a LS sytem !";
						}
					}
				}
				else
				{
					switch ((short)(0 - (mdlSulcolGlobals.gProject.Column.SketchParams.ColumnHasManholes() ? 1 : 0)))
					{
					case 0:
						if (internalVars.diamf > 2.0)
						{
							internalVars.GetSection().AddWarning(94, mdlSulcolGlobals.note[94]);
						}
						if (Operators.CompareString(cboFeedLiquid.Text, "LV", TextCompare: false) == 0)
						{
							if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) <= 20.0)
							{
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[1]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[1], TextCompare: false) == 0)
								{
									flag = true;
								}
							}
							else if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) > 20.0)
							{
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[2]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[2], TextCompare: false) == 0)
								{
									flag = true;
								}
							}
						}
						else
						{
							mFeedLiquid.FlashSystem.ErrorMessage = "Choose a LV sytem !";
						}
						break;
					case -1:
						if ((Operators.CompareString(internalVars.NextSec().vt_txt_f, "VSI", TextCompare: false) == 0) & (Operators.CompareString(internalVars.sm_txt_f, "NONE", TextCompare: false) == 0) & (Operators.CompareString(cboFeedLiquid.Text, "LV", TextCompare: false) == 0))
						{
							cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[1]);
							if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[1], TextCompare: false) == 0)
							{
								flag = true;
							}
						}
						else if ((Operators.CompareString(internalVars.NextSec().vt_txt_f, "VSI", TextCompare: false) == 0) & (Operators.CompareString(internalVars.sm_txt_f, "NONE", TextCompare: false) == 0) & (Operators.CompareString(cboFeedLiquid.Text, "LR", TextCompare: false) == 0))
						{
							cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[3]);
							if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[3], TextCompare: false) == 0)
							{
								flag = true;
							}
							cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[4]);
							if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[4], TextCompare: false) == 0)
							{
								flag = true;
							}
						}
						else if (internalVars.diamf < 1.0)
						{
							if (Operators.CompareString(cboFeedLiquid.Text, "LR", TextCompare: false) == 0)
							{
								if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) <= 30.0)
								{
									cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[3]);
									if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[3], TextCompare: false) == 0)
									{
										flag = true;
									}
								}
								else if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) > 30.0)
								{
									cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[2]);
									if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[2], TextCompare: false) == 0)
									{
										flag = true;
									}
								}
							}
							else
							{
								mFeedLiquid.FlashSystem.ErrorMessage = "Choose a LR sytem !";
							}
						}
						else
						{
							if (!(internalVars.diamf >= 1.0))
							{
								break;
							}
							if (Operators.CompareString(cboFeedLiquid.Text, "LR", TextCompare: false) == 0)
							{
								if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) <= 10.0)
								{
									cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[3]);
									if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[3], TextCompare: false) == 0)
									{
										flag = true;
									}
								}
								else if (Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text) > 10.0)
								{
									cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[4]);
									if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[4], TextCompare: false) == 0)
									{
										flag = true;
									}
								}
							}
							else if ((Operators.CompareString(internalVars.NextSec().vt_txt_f, "VSI", TextCompare: false) == 0) & (Operators.CompareString(internalVars.sm_txt_f, "NONE", TextCompare: false) == 0) & (Operators.CompareString(cboFeedLiquid.Text, "LS", TextCompare: false) == 0))
							{
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[1]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[1], TextCompare: false) == 0)
								{
									flag = true;
								}
								cboFlashSystem.Items.Add(mdlSulcolGlobals.flash_type[4]);
								if (Operators.CompareString(left, mdlSulcolGlobals.flash_type[4], TextCompare: false) == 0)
								{
									flag = true;
								}
							}
						}
						break;
					}
				}
				DoCalculation();
			}
			if (flag)
			{
				cboFlashSystem.Text = left;
			}
			else
			{
				cboFlashSystem.SelectedIndex = 0;
			}
		}

		private void txtPressureAtBoilingPoint_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtRingPipeTemperature_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtVapourFeedDensity_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			if ((Operators.CompareString(cboFeedGas.Text, "NONE", TextCompare: false) != 0) & !mSection.IsLast())
			{
				double unifiedValue = mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false) - mSection.NextSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_UnifiedValue(aForceThrough: false);
				mFeedGas.GasFeedRate.SetUnifiedValue(unifiedValue);
				mFeedGas.GasFeedDensity.SetUnifiedValue(mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.get_UnifiedValue(aForceThrough: false));
			}
			else if (Operators.CompareString(cboFeedGas.Text, "NONE", TextCompare: false) == 0)
			{
				mFeedGas.GasFeedRate.SetUnifiedValue(0.0);
				mFeedGas.GasFeedDensity.SetUnifiedValue(0.0);
			}
			else
			{
				mFeedGas.GasFeedRate.SetUnifiedValue(mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false));
				mFeedGas.GasFeedDensity.SetUnifiedValue(mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.get_UnifiedValue(aForceThrough: false));
			}
			DoCalculation();
		}

		private void txtVapourFeedRate_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			txtVapourFeedDensity_DoubleClick(txtVapourFeedDensity, new EventArgs());
		}

		private void Value_Changed(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		public void DoDisposing()
		{
			DisposeGuiValues();
			mClearanceLengthSide = null;
			mClearanceLengthCenter = null;
			mClearanceLengthOffCenterInbord = null;
			mClearanceLengthOffcenterOutboard = null;
			mFeedGas = null;
			mFeedLiquid = null;
			mDistributorType = null;
			mCollectorType = null;
			mErrorHandler = null;
			mSection = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mFeedGasTypeGui);
			mFeedGasTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedLiquidTypeGui);
			mFeedLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedGasDiamGui);
			mFeedGasDiamGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedLiquidDiamGui);
			mFeedLiquidDiamGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedRateGui);
			mLiquidFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedDensityGui);
			mLiquidFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mVapourFeedRateGui);
			mVapourFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mVapourFeedDensityGui);
			mVapourFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mMassFractionOfFlashToTotalVapourGui);
			mMassFractionOfFlashToTotalVapourGui = null;
			ClassExtensions.DisposeIfNotNothing(mSuperHeatedLiquidFeedGui);
			mSuperHeatedLiquidFeedGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlashSystemGui);
			mFlashSystemGui = null;
			ClassExtensions.DisposeIfNotNothing(mRingPipeTemperatureGui);
			mRingPipeTemperatureGui = null;
			ClassExtensions.DisposeIfNotNothing(mPboilGui);
			mPboilGui = null;
			ClassExtensions.DisposeIfNotNothing(mMixedFeedGui);
			mMixedFeedGui = null;
		}

		private void ValidateInput()
		{
			ResetErrors();
			CSection cSection = mSection;
			if (!cSection.IsLast() && cSection.NextSection.SectionType == CSection.eSectionType.stTRAY)
			{
				cmdChangeToGasFeed.Visible = false;
				CFeedLiquid cFeedLiquid = mFeedLiquid;
				if (cFeedLiquid.MassPercentOfFlashToTotalVapour.US >= 15.0)
				{
					cFeedLiquid.MassPercentOfFlashToTotalVapour.WarningMessage = "Gas fraction too high, mixed gas feed requiered.";
					cmdChangeToGasFeed.Visible = true;
				}
				cFeedLiquid = null;
				if (mFeedLiquid.SuperheatedLiquidFeed.RawValue)
				{
					switch (mFeedLiquid.InternalType.RawValue)
					{
					default:
						mFeedLiquid.InternalType.WarningMessage = "Not useful for mixed feeds!";
						break;
					case "LDP":
					case "LTH":
					case "LTS":
					case "NONE":
						break;
					}
					double maxFlowL = cSection.fluidData.GetMaxFlowL();
					if (mFeedLiquid.LiquidFeedRate.SI / maxFlowL > 0.2)
					{
						string rawValue = mFeedLiquid.InternalType.RawValue;
						if (Operators.CompareString(rawValue, "LDP", TextCompare: false) == 0)
						{
							mFeedLiquid.InternalType.WarningMessage = "Use LTS, if feed is split in column LTH is required";
						}
					}
					else
					{
						string rawValue2 = mFeedLiquid.InternalType.RawValue;
						if (Operators.CompareString(rawValue2, "LTS", TextCompare: false) == 0 || Operators.CompareString(rawValue2, "LTH", TextCompare: false) == 0)
						{
							mFeedLiquid.InternalType.WarningMessage = "Use LDP!";
						}
					}
				}
				else
				{
					string rawValue3 = mFeedLiquid.InternalType.RawValue;
					if (Operators.CompareString(rawValue3, "LDP", TextCompare: false) == 0)
					{
						mFeedLiquid.InternalType.WarningMessage = "For mixed feed only!";
					}
					double maxClearanceLength = mdlInternalsCalc.GetMaxClearanceLength(cSection.NextSection);
					if ((maxClearanceLength < 1500.0) & ((Operators.CompareString(mFeedLiquid.InternalType.RawValue, "LTS", TextCompare: false) == 0) | (Operators.CompareString(mFeedLiquid.InternalType.RawValue, "LTH", TextCompare: false) == 0)))
					{
						mFeedLiquid.InternalType.WarningMessage = "LTE or LTT sufficient";
					}
					else if ((maxClearanceLength >= 1500.0) & ((Operators.CompareString(mFeedLiquid.InternalType.RawValue, "LTE", TextCompare: false) == 0) | (Operators.CompareString(mFeedLiquid.InternalType.RawValue, "LTT", TextCompare: false) == 0)))
					{
						mFeedLiquid.InternalType.WarningMessage = "Liquid distribution may be insufficient, consult tray expert";
					}
				}
			}
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				string rawValue4 = mFeedGas.InternalType.RawValue;
				if (Operators.CompareString(rawValue4, "GD", TextCompare: false) == 0 && mFeedGas.MixedFeed.RawValue)
				{
					mFeedGas.InternalType.WarningMessage = "Use GDP!";
				}
			}
		}

		private void ctlFeeds_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
