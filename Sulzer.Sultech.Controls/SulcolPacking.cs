using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Import_Export;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class SulcolPacking : UserControl, ISulcolControl
	{
		public delegate void CaptionChangeEventHandler();

		public delegate void DataChangedEventHandler(object Sender, EventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("picMixed")]
		private PictureBox _picMixed;

		[AccessedThroughProperty("cmdMakeMixed")]
		private Button _cmdMakeMixed;

		[AccessedThroughProperty("txtSystemFactor")]
		private TextBox _txtSystemFactor;

		[AccessedThroughProperty("lblPressureDrop")]
		private Label _lblPressureDrop;

		[AccessedThroughProperty("lblAverageHoldup")]
		private Label _lblAverageHoldup;

		[AccessedThroughProperty("lblPressureDropBottom")]
		private Label _lblPressureDropBottom;

		[AccessedThroughProperty("lblPressureDropTop")]
		private Label _lblPressureDropTop;

		[AccessedThroughProperty("lblLiquidLoadBottom")]
		private Label _lblLiquidLoadBottom;

		[AccessedThroughProperty("lblLiquidLoadTop")]
		private Label _lblLiquidLoadTop;

		[AccessedThroughProperty("lblFFactorBottom")]
		private Label _lblFFactorBottom;

		[AccessedThroughProperty("lblFFactorTop")]
		private Label _lblFFactorTop;

		[AccessedThroughProperty("lblCapacityBottom")]
		private Label _lblCapacityBottom;

		[AccessedThroughProperty("lblCapacityTop")]
		private Label _lblCapacityTop;

		[AccessedThroughProperty("Label30")]
		private Label _Label30;

		[AccessedThroughProperty("lblDpUnit")]
		private Label _lblDpUnit;

		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		[AccessedThroughProperty("lblAvarageHoldupUnit")]
		private Label _lblAvarageHoldupUnit;

		[AccessedThroughProperty("Label46")]
		private Label _Label46;

		[AccessedThroughProperty("Label45")]
		private Label _Label45;

		[AccessedThroughProperty("Label44")]
		private Label _Label44;

		[AccessedThroughProperty("Label43")]
		private Label _Label43;

		[AccessedThroughProperty("Label42")]
		private Label _Label42;

		[AccessedThroughProperty("lblPressureDropUnit")]
		private Label _lblPressureDropUnit;

		[AccessedThroughProperty("Label25")]
		private Label _Label25;

		[AccessedThroughProperty("lblCapacityUnit")]
		private Label _lblCapacityUnit;

		[AccessedThroughProperty("Label22")]
		private Label _Label22;

		[AccessedThroughProperty("lblLiquidLoadUnit")]
		private Label _lblLiquidLoadUnit;

		[AccessedThroughProperty("lblFFactorUnit")]
		private Label _lblFFactorUnit;

		[AccessedThroughProperty("fraPackingResults")]
		private GroupBox _fraPackingResults;

		[AccessedThroughProperty("cmdSwitch")]
		private Button _cmdSwitch;

		[AccessedThroughProperty("cmdGeomDetails")]
		private Button _cmdGeomDetails;

		[AccessedThroughProperty("txtSectionRemark")]
		private TextBox _txtSectionRemark;

		[AccessedThroughProperty("chkSupply")]
		private CheckBox _chkSupply;

		[AccessedThroughProperty("cmdPackingGeometryPopup")]
		private Button _cmdPackingGeometryPopup;

		[AccessedThroughProperty("cmdPackingFluidPopup")]
		private Button _cmdPackingFluidPopup;

		[AccessedThroughProperty("cboFluidNames")]
		private ComboBox _cboFluidNames;

		[AccessedThroughProperty("cboGeomNames")]
		private ComboBox _cboGeomNames;

		[AccessedThroughProperty("lblNTSM")]
		private Label _lblNTSM;

		[AccessedThroughProperty("lblNTS")]
		private Label _lblNTS;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblWeight")]
		private Label _lblWeight;

		[AccessedThroughProperty("lblPackingType")]
		private Label _lblPackingType;

		[AccessedThroughProperty("lblDiameter")]
		private Label _lblDiameter;

		[AccessedThroughProperty("lblWeightUnit")]
		private Label _lblWeightUnit;

		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		[AccessedThroughProperty("lblDiamUnit")]
		private Label _lblDiamUnit;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("lblHeightUnit")]
		private Label _lblHeightUnit;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		[AccessedThroughProperty("lblNTSMHETP")]
		private Label _lblNTSMHETP;

		[AccessedThroughProperty("fraPacking")]
		private GroupBox _fraPacking;

		[AccessedThroughProperty("txtSigmaTop")]
		private TextBox _txtSigmaTop;

		[AccessedThroughProperty("txtRhoLTop")]
		private TextBox _txtRhoLTop;

		[AccessedThroughProperty("txtRhoGTop")]
		private TextBox _txtRhoGTop;

		[AccessedThroughProperty("txtFlowGTop")]
		private TextBox _txtFlowGTop;

		[AccessedThroughProperty("txtFlowLTop")]
		private TextBox _txtFlowLTop;

		[AccessedThroughProperty("txtFlowLBottom")]
		private TextBox _txtFlowLBottom;

		[AccessedThroughProperty("txtFlowGBottom")]
		private TextBox _txtFlowGBottom;

		[AccessedThroughProperty("txtSigmaBottom")]
		private TextBox _txtSigmaBottom;

		[AccessedThroughProperty("txtEtaLBottom")]
		private TextBox _txtEtaLBottom;

		[AccessedThroughProperty("txtRhoLBottom")]
		private TextBox _txtRhoLBottom;

		[AccessedThroughProperty("txtRhoGBottom")]
		private TextBox _txtRhoGBottom;

		[AccessedThroughProperty("txtEtaLTop")]
		private TextBox _txtEtaLTop;

		[AccessedThroughProperty("txtEtaGTop")]
		private TextBox _txtEtaGTop;

		[AccessedThroughProperty("txtEtaGBottom")]
		private TextBox _txtEtaGBottom;

		[AccessedThroughProperty("Label26")]
		private Label _Label26;

		[AccessedThroughProperty("Label27")]
		private Label _Label27;

		[AccessedThroughProperty("lblEtaUnit")]
		private Label _lblEtaUnit;

		[AccessedThroughProperty("lblSigmaUnit")]
		private Label _lblSigmaUnit;

		[AccessedThroughProperty("lblFlowUnit")]
		private Label _lblFlowUnit;

		[AccessedThroughProperty("lblRhoUnit")]
		private Label _lblRhoUnit;

		[AccessedThroughProperty("Label16")]
		private Label _Label16;

		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		[AccessedThroughProperty("Label23")]
		private Label _Label23;

		[AccessedThroughProperty("_Label19_0")]
		private Label __Label19_0;

		[AccessedThroughProperty("lblRhoG")]
		private Label _lblRhoG;

		[AccessedThroughProperty("lblRhoGIco")]
		private Label _lblRhoGIco;

		[AccessedThroughProperty("lblRhoLIco")]
		private Label _lblRhoLIco;

		[AccessedThroughProperty("lblVisL")]
		private Label _lblVisL;

		[AccessedThroughProperty("lblVisLIco")]
		private Label _lblVisLIco;

		[AccessedThroughProperty("lblVisGIco")]
		private Label _lblVisGIco;

		[AccessedThroughProperty("lblVisG")]
		private Label _lblVisG;

		[AccessedThroughProperty("fraFlows")]
		private GroupBox _fraFlows;

		[AccessedThroughProperty("SystemFactor_label")]
		private Label _SystemFactor_label;

		[AccessedThroughProperty("lblSection")]
		private Label _lblSection;

		[AccessedThroughProperty("txtSection")]
		private Label _txtSection;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("mnuGeometryPopupNew")]
		private ToolStripMenuItem _mnuGeometryPopupNew;

		[AccessedThroughProperty("mnuGeometryPopupRename")]
		private ToolStripMenuItem _mnuGeometryPopupRename;

		[AccessedThroughProperty("mnuGeometryPopup")]
		private ContextMenuStrip _mnuGeometryPopup;

		[AccessedThroughProperty("mnuFluidPopupNew")]
		private ToolStripMenuItem _mnuFluidPopupNew;

		[AccessedThroughProperty("mnuFluidPopupRename")]
		private ToolStripMenuItem _mnuFluidPopupRename;

		[AccessedThroughProperty("mnuFluidPopup")]
		private ContextMenuStrip _mnuFluidPopup;

		[AccessedThroughProperty("MainMenu1")]
		private MenuStrip _MainMenu1;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("mnuCalculateVaporDensity")]
		private ContextMenuStrip _mnuCalculateVaporDensity;

		[AccessedThroughProperty("itmCalculateVaporDensity")]
		private ToolStripMenuItem _itmCalculateVaporDensity;

		[AccessedThroughProperty("pnlNTS")]
		private Panel _pnlNTS;

		private CaptionChangeEventHandler CaptionChangeEvent;

		private string mTag;

		private CSection mSection;

		private bool mChanged;

		private bool IgnoreEvents;

		private IErrorHandlerStrategy mErrorHandler;

		private CGUIValue mFlowGTopGui;

		private CGUIValue mFlowGBottomGui;

		private CGUIValue mFlowLTopGui;

		private CGUIValue mFlowLBottomGui;

		private CGUIValue mRhoGTopGui;

		private CGUIValue mRhoGBottomGui;

		private CGUIValue mRhoLTopGui;

		private CGUIValue mRhoLBottomGui;

		private CGUIValue mSigmaTopGui;

		private CGUIValue mSigmaBottomGui;

		private CGUIValue mEtaGTopGui;

		private CGUIValue mEtaGBottomGui;

		private CGUIValue mEtaLTopGui;

		private CGUIValue mEtaLBottomGui;

		private CBoolGuiValue mIsSupplyGui;

		private CBoolGuiValue mMixedGui;

		private CStringGuiValue mSectionRemarkGui;

		private CGUIValue mSystemFactorGui;

		private CGUIValue mDiameterGui;

		private CStringGuiValue mPackingTypeGui;

		private CGUIValue mHeightGui;

		private CGUIValue mNTSGui;

		private CGUIValue mNTSMGui;

		private CGUIValue mCapacityTopGui;

		private CGUIValue mCapacityBottomGui;

		private CGUIValue mFFactorTopGui;

		private CGUIValue mFFactorBottomGui;

		private CGUIValue mLiquidLoadTopGui;

		private CGUIValue mLiquidLoadBottomGui;

		private CGUIValue mPressureDropTopGui;

		private CGUIValue mPressureDropBottomGui;

		private CGUIValue mAverageHoldupGui;

		private CGUIValue mPressureDropGui;

		private CGUIValue mWeightGui;

		[AccessedThroughProperty("mNTSMHETPProperty")]
		private CProperty _mNTSMHETPProperty;

		[AccessedThroughProperty("mNoNts")]
		private CBoolValue _mNoNts;

		private DataChangedEventHandler DataChangedEvent;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024FillGeomCombo_00242001_0024inProc;

		[SpecialName]
		private bool _0024STATIC_0024FillFluidCombo_00242001_0024inProc;

		internal virtual PictureBox picMixed
		{
			get
			{
				return _picMixed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_picMixed = value;
			}
		}

		internal virtual Button cmdMakeMixed
		{
			get
			{
				return _cmdMakeMixed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdMakeMixed_Click;
				if (_cmdMakeMixed != null)
				{
					_cmdMakeMixed.Click -= value2;
				}
				_cmdMakeMixed = value;
				if (_cmdMakeMixed != null)
				{
					_cmdMakeMixed.Click += value2;
				}
			}
		}

		internal virtual TextBox txtSystemFactor
		{
			get
			{
				return _txtSystemFactor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSystemFactor = value;
			}
		}

		internal virtual Label lblPressureDrop
		{
			get
			{
				return _lblPressureDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPressureDrop = value;
			}
		}

		internal virtual Label lblAverageHoldup
		{
			get
			{
				return _lblAverageHoldup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblAverageHoldup = value;
			}
		}

		internal virtual Label lblPressureDropBottom
		{
			get
			{
				return _lblPressureDropBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPressureDropBottom = value;
			}
		}

		internal virtual Label lblPressureDropTop
		{
			get
			{
				return _lblPressureDropTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPressureDropTop = value;
			}
		}

		internal virtual Label lblLiquidLoadBottom
		{
			get
			{
				return _lblLiquidLoadBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidLoadBottom = value;
			}
		}

		internal virtual Label lblLiquidLoadTop
		{
			get
			{
				return _lblLiquidLoadTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidLoadTop = value;
			}
		}

		internal virtual Label lblFFactorBottom
		{
			get
			{
				return _lblFFactorBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFFactorBottom = value;
			}
		}

		internal virtual Label lblFFactorTop
		{
			get
			{
				return _lblFFactorTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFFactorTop = value;
			}
		}

		internal virtual Label lblCapacityBottom
		{
			get
			{
				return _lblCapacityBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCapacityBottom = value;
			}
		}

		internal virtual Label lblCapacityTop
		{
			get
			{
				return _lblCapacityTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCapacityTop = value;
			}
		}

		internal virtual Label Label30
		{
			get
			{
				return _Label30;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label30 = value;
			}
		}

		internal virtual Label lblDpUnit
		{
			get
			{
				return _lblDpUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDpUnit = value;
			}
		}

		internal virtual Label Label7
		{
			get
			{
				return _Label7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label7 = value;
			}
		}

		internal virtual Label lblAvarageHoldupUnit
		{
			get
			{
				return _lblAvarageHoldupUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblAvarageHoldupUnit = value;
			}
		}

		internal virtual Label Label46
		{
			get
			{
				return _Label46;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label46 = value;
			}
		}

		internal virtual Label Label45
		{
			get
			{
				return _Label45;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label45 = value;
			}
		}

		internal virtual Label Label44
		{
			get
			{
				return _Label44;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label44 = value;
			}
		}

		internal virtual Label Label43
		{
			get
			{
				return _Label43;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label43 = value;
			}
		}

		internal virtual Label Label42
		{
			get
			{
				return _Label42;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label42 = value;
			}
		}

		internal virtual Label lblPressureDropUnit
		{
			get
			{
				return _lblPressureDropUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPressureDropUnit = value;
			}
		}

		internal virtual Label Label25
		{
			get
			{
				return _Label25;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label25 = value;
			}
		}

		internal virtual Label lblCapacityUnit
		{
			get
			{
				return _lblCapacityUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCapacityUnit = value;
			}
		}

		internal virtual Label Label22
		{
			get
			{
				return _Label22;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label22 = value;
			}
		}

		internal virtual Label lblLiquidLoadUnit
		{
			get
			{
				return _lblLiquidLoadUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidLoadUnit = value;
			}
		}

		internal virtual Label lblFFactorUnit
		{
			get
			{
				return _lblFFactorUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFFactorUnit = value;
			}
		}

		internal virtual GroupBox fraPackingResults
		{
			get
			{
				return _fraPackingResults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPackingResults = value;
			}
		}

		internal virtual Button cmdSwitch
		{
			get
			{
				return _cmdSwitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSwitch_Click;
				if (_cmdSwitch != null)
				{
					_cmdSwitch.Click -= value2;
				}
				_cmdSwitch = value;
				if (_cmdSwitch != null)
				{
					_cmdSwitch.Click += value2;
				}
			}
		}

		internal virtual Button cmdGeomDetails
		{
			get
			{
				return _cmdGeomDetails;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdGeomDetails_Click;
				if (_cmdGeomDetails != null)
				{
					_cmdGeomDetails.Click -= value2;
				}
				_cmdGeomDetails = value;
				if (_cmdGeomDetails != null)
				{
					_cmdGeomDetails.Click += value2;
				}
			}
		}

		internal virtual TextBox txtSectionRemark
		{
			get
			{
				return _txtSectionRemark;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSectionRemark = value;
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

		internal virtual Button cmdPackingGeometryPopup
		{
			get
			{
				return _cmdPackingGeometryPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPackingGeometryPopup_Click;
				if (_cmdPackingGeometryPopup != null)
				{
					_cmdPackingGeometryPopup.Click -= value2;
				}
				_cmdPackingGeometryPopup = value;
				if (_cmdPackingGeometryPopup != null)
				{
					_cmdPackingGeometryPopup.Click += value2;
				}
			}
		}

		internal virtual Button cmdPackingFluidPopup
		{
			get
			{
				return _cmdPackingFluidPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPackingFluidPopup_Click;
				if (_cmdPackingFluidPopup != null)
				{
					_cmdPackingFluidPopup.Click -= value2;
				}
				_cmdPackingFluidPopup = value;
				if (_cmdPackingFluidPopup != null)
				{
					_cmdPackingFluidPopup.Click += value2;
				}
			}
		}

		internal virtual ComboBox cboFluidNames
		{
			get
			{
				return _cboFluidNames;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboFluidNames_SelectedIndexChanged;
				if (_cboFluidNames != null)
				{
					_cboFluidNames.SelectedIndexChanged -= value2;
				}
				_cboFluidNames = value;
				if (_cboFluidNames != null)
				{
					_cboFluidNames.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual ComboBox cboGeomNames
		{
			get
			{
				return _cboGeomNames;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboGeomNames_SelectedIndexChanged;
				if (_cboGeomNames != null)
				{
					_cboGeomNames.SelectedIndexChanged -= value2;
				}
				_cboGeomNames = value;
				if (_cboGeomNames != null)
				{
					_cboGeomNames.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label lblNTSM
		{
			get
			{
				return _lblNTSM;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNTSM = value;
			}
		}

		internal virtual Label lblNTS
		{
			get
			{
				return _lblNTS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNTS = value;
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

		internal virtual Label lblPackingType
		{
			get
			{
				return _lblPackingType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPackingType = value;
			}
		}

		internal virtual Label lblDiameter
		{
			get
			{
				return _lblDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDiameter = value;
			}
		}

		internal virtual Label lblWeightUnit
		{
			get
			{
				return _lblWeightUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeightUnit = value;
			}
		}

		internal virtual Label Label10
		{
			get
			{
				return _Label10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label10 = value;
			}
		}

		internal virtual Label lblDiamUnit
		{
			get
			{
				return _lblDiamUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDiamUnit = value;
			}
		}

		internal virtual Label Label5
		{
			get
			{
				return _Label5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label5 = value;
			}
		}

		internal virtual Label Label4
		{
			get
			{
				return _Label4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label4 = value;
			}
		}

		internal virtual Label lblHeightUnit
		{
			get
			{
				return _lblHeightUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeightUnit = value;
			}
		}

		internal virtual Label Label3
		{
			get
			{
				return _Label3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label3 = value;
			}
		}

		internal virtual Label Label6
		{
			get
			{
				return _Label6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label6 = value;
			}
		}

		internal virtual Label lblNTSMHETP
		{
			get
			{
				return _lblNTSMHETP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNTSMHETP = value;
			}
		}

		internal virtual GroupBox fraPacking
		{
			get
			{
				return _fraPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPacking = value;
			}
		}

		internal virtual TextBox txtSigmaTop
		{
			get
			{
				return _txtSigmaTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtSigmaTop != null)
				{
					_txtSigmaTop.DragOver -= value2;
					_txtSigmaTop.DragDrop -= value3;
				}
				_txtSigmaTop = value;
				if (_txtSigmaTop != null)
				{
					_txtSigmaTop.DragOver += value2;
					_txtSigmaTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoLTop
		{
			get
			{
				return _txtRhoLTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtRhoLTop != null)
				{
					_txtRhoLTop.DragOver -= value2;
					_txtRhoLTop.DragDrop -= value3;
				}
				_txtRhoLTop = value;
				if (_txtRhoLTop != null)
				{
					_txtRhoLTop.DragOver += value2;
					_txtRhoLTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoGTop
		{
			get
			{
				return _txtRhoGTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				MouseEventHandler value4 = txtRhoG_MouseDown;
				if (_txtRhoGTop != null)
				{
					_txtRhoGTop.DragOver -= value2;
					_txtRhoGTop.DragDrop -= value3;
					_txtRhoGTop.MouseDown -= value4;
				}
				_txtRhoGTop = value;
				if (_txtRhoGTop != null)
				{
					_txtRhoGTop.DragOver += value2;
					_txtRhoGTop.DragDrop += value3;
					_txtRhoGTop.MouseDown += value4;
				}
			}
		}

		internal virtual TextBox txtFlowGTop
		{
			get
			{
				return _txtFlowGTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtFlowGTop != null)
				{
					_txtFlowGTop.DragOver -= value2;
					_txtFlowGTop.DragDrop -= value3;
				}
				_txtFlowGTop = value;
				if (_txtFlowGTop != null)
				{
					_txtFlowGTop.DragOver += value2;
					_txtFlowGTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtFlowLTop
		{
			get
			{
				return _txtFlowLTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtFlowLTop != null)
				{
					_txtFlowLTop.DragOver -= value2;
					_txtFlowLTop.DragDrop -= value3;
				}
				_txtFlowLTop = value;
				if (_txtFlowLTop != null)
				{
					_txtFlowLTop.DragOver += value2;
					_txtFlowLTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtFlowLBottom
		{
			get
			{
				return _txtFlowLBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtFlowLBottom != null)
				{
					_txtFlowLBottom.DragOver -= value2;
					_txtFlowLBottom.DragDrop -= value3;
				}
				_txtFlowLBottom = value;
				if (_txtFlowLBottom != null)
				{
					_txtFlowLBottom.DragOver += value2;
					_txtFlowLBottom.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtFlowGBottom
		{
			get
			{
				return _txtFlowGBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtFlowGBottom != null)
				{
					_txtFlowGBottom.DragOver -= value2;
					_txtFlowGBottom.DragDrop -= value3;
				}
				_txtFlowGBottom = value;
				if (_txtFlowGBottom != null)
				{
					_txtFlowGBottom.DragOver += value2;
					_txtFlowGBottom.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtSigmaBottom
		{
			get
			{
				return _txtSigmaBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtSigmaBottom != null)
				{
					_txtSigmaBottom.DragOver -= value2;
					_txtSigmaBottom.DragDrop -= value3;
				}
				_txtSigmaBottom = value;
				if (_txtSigmaBottom != null)
				{
					_txtSigmaBottom.DragOver += value2;
					_txtSigmaBottom.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtEtaLBottom
		{
			get
			{
				return _txtEtaLBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtEtaLBottom != null)
				{
					_txtEtaLBottom.DragOver -= value2;
					_txtEtaLBottom.DragDrop -= value3;
				}
				_txtEtaLBottom = value;
				if (_txtEtaLBottom != null)
				{
					_txtEtaLBottom.DragOver += value2;
					_txtEtaLBottom.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoLBottom
		{
			get
			{
				return _txtRhoLBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtRhoLBottom != null)
				{
					_txtRhoLBottom.DragOver -= value2;
					_txtRhoLBottom.DragDrop -= value3;
				}
				_txtRhoLBottom = value;
				if (_txtRhoLBottom != null)
				{
					_txtRhoLBottom.DragOver += value2;
					_txtRhoLBottom.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoGBottom
		{
			get
			{
				return _txtRhoGBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				MouseEventHandler value4 = txtRhoG_MouseDown;
				if (_txtRhoGBottom != null)
				{
					_txtRhoGBottom.DragOver -= value2;
					_txtRhoGBottom.DragDrop -= value3;
					_txtRhoGBottom.MouseDown -= value4;
				}
				_txtRhoGBottom = value;
				if (_txtRhoGBottom != null)
				{
					_txtRhoGBottom.DragOver += value2;
					_txtRhoGBottom.DragDrop += value3;
					_txtRhoGBottom.MouseDown += value4;
				}
			}
		}

		internal virtual TextBox txtEtaLTop
		{
			get
			{
				return _txtEtaLTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtEtaLTop != null)
				{
					_txtEtaLTop.DragOver -= value2;
					_txtEtaLTop.DragDrop -= value3;
				}
				_txtEtaLTop = value;
				if (_txtEtaLTop != null)
				{
					_txtEtaLTop.DragOver += value2;
					_txtEtaLTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtEtaGTop
		{
			get
			{
				return _txtEtaGTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = topFluidTextBox_DragDrop;
				if (_txtEtaGTop != null)
				{
					_txtEtaGTop.DragOver -= value2;
					_txtEtaGTop.DragDrop -= value3;
				}
				_txtEtaGTop = value;
				if (_txtEtaGTop != null)
				{
					_txtEtaGTop.DragOver += value2;
					_txtEtaGTop.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtEtaGBottom
		{
			get
			{
				return _txtEtaGBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = fluidTextBox_DragOver;
				DragEventHandler value3 = bottomFluidTextBox_DragDrop;
				if (_txtEtaGBottom != null)
				{
					_txtEtaGBottom.DragOver -= value2;
					_txtEtaGBottom.DragDrop -= value3;
				}
				_txtEtaGBottom = value;
				if (_txtEtaGBottom != null)
				{
					_txtEtaGBottom.DragOver += value2;
					_txtEtaGBottom.DragDrop += value3;
				}
			}
		}

		internal virtual Label Label26
		{
			get
			{
				return _Label26;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label26 = value;
			}
		}

		internal virtual Label Label27
		{
			get
			{
				return _Label27;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label27 = value;
			}
		}

		internal virtual Label lblEtaUnit
		{
			get
			{
				return _lblEtaUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEtaUnit = value;
			}
		}

		internal virtual Label lblSigmaUnit
		{
			get
			{
				return _lblSigmaUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSigmaUnit = value;
			}
		}

		internal virtual Label lblFlowUnit
		{
			get
			{
				return _lblFlowUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlowUnit = value;
			}
		}

		internal virtual Label lblRhoUnit
		{
			get
			{
				return _lblRhoUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRhoUnit = value;
			}
		}

		internal virtual Label Label16
		{
			get
			{
				return _Label16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label16 = value;
			}
		}

		internal virtual Label Label15
		{
			get
			{
				return _Label15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label15 = value;
			}
		}

		internal virtual Label Label23
		{
			get
			{
				return _Label23;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label23 = value;
			}
		}

		internal virtual Label _Label19_0
		{
			get
			{
				return __Label19_0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__Label19_0 = value;
			}
		}

		internal virtual Label lblRhoG
		{
			get
			{
				return _lblRhoG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRhoG = value;
			}
		}

		internal virtual Label lblRhoGIco
		{
			get
			{
				return _lblRhoGIco;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRhoGIco = value;
			}
		}

		internal virtual Label lblRhoLIco
		{
			get
			{
				return _lblRhoLIco;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRhoLIco = value;
			}
		}

		internal virtual Label lblVisL
		{
			get
			{
				return _lblVisL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVisL = value;
			}
		}

		internal virtual Label lblVisLIco
		{
			get
			{
				return _lblVisLIco;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVisLIco = value;
			}
		}

		internal virtual Label lblVisGIco
		{
			get
			{
				return _lblVisGIco;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVisGIco = value;
			}
		}

		internal virtual Label lblVisG
		{
			get
			{
				return _lblVisG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblVisG = value;
			}
		}

		internal virtual GroupBox fraFlows
		{
			get
			{
				return _fraFlows;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFlows = value;
			}
		}

		internal virtual Label SystemFactor_label
		{
			get
			{
				return _SystemFactor_label;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_SystemFactor_label = value;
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

		internal virtual Label txtSection
		{
			get
			{
				return _txtSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSection = value;
			}
		}

		internal virtual Label Label2
		{
			get
			{
				return _Label2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label2 = value;
			}
		}

		internal virtual ToolStripMenuItem mnuGeometryPopupNew
		{
			get
			{
				return _mnuGeometryPopupNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuGeometryPopupNew_Click;
				if (_mnuGeometryPopupNew != null)
				{
					_mnuGeometryPopupNew.Click -= value2;
				}
				_mnuGeometryPopupNew = value;
				if (_mnuGeometryPopupNew != null)
				{
					_mnuGeometryPopupNew.Click += value2;
				}
			}
		}

		internal virtual ToolStripMenuItem mnuGeometryPopupRename
		{
			get
			{
				return _mnuGeometryPopupRename;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuGeometryPopupRename_Click;
				if (_mnuGeometryPopupRename != null)
				{
					_mnuGeometryPopupRename.Click -= value2;
				}
				_mnuGeometryPopupRename = value;
				if (_mnuGeometryPopupRename != null)
				{
					_mnuGeometryPopupRename.Click += value2;
				}
			}
		}

		internal virtual ContextMenuStrip mnuGeometryPopup
		{
			get
			{
				return _mnuGeometryPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuGeometryPopup = value;
			}
		}

		internal virtual ToolStripMenuItem mnuFluidPopupNew
		{
			get
			{
				return _mnuFluidPopupNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFluidPopupNew_Click;
				if (_mnuFluidPopupNew != null)
				{
					_mnuFluidPopupNew.Click -= value2;
				}
				_mnuFluidPopupNew = value;
				if (_mnuFluidPopupNew != null)
				{
					_mnuFluidPopupNew.Click += value2;
				}
			}
		}

		internal virtual ToolStripMenuItem mnuFluidPopupRename
		{
			get
			{
				return _mnuFluidPopupRename;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFluidPopupRename_Click;
				if (_mnuFluidPopupRename != null)
				{
					_mnuFluidPopupRename.Click -= value2;
				}
				_mnuFluidPopupRename = value;
				if (_mnuFluidPopupRename != null)
				{
					_mnuFluidPopupRename.Click += value2;
				}
			}
		}

		internal virtual ContextMenuStrip mnuFluidPopup
		{
			get
			{
				return _mnuFluidPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFluidPopup = value;
			}
		}

		internal virtual MenuStrip MainMenu1
		{
			get
			{
				return _MainMenu1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_MainMenu1 = value;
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

		internal virtual ContextMenuStrip mnuCalculateVaporDensity
		{
			get
			{
				return _mnuCalculateVaporDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuCalculateVaporDensity = value;
			}
		}

		internal virtual ToolStripMenuItem itmCalculateVaporDensity
		{
			get
			{
				return _itmCalculateVaporDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = itmCalculateVaporDensity_Click;
				if (_itmCalculateVaporDensity != null)
				{
					_itmCalculateVaporDensity.Click -= value2;
				}
				_itmCalculateVaporDensity = value;
				if (_itmCalculateVaporDensity != null)
				{
					_itmCalculateVaporDensity.Click += value2;
				}
			}
		}

		internal virtual Panel pnlNTS
		{
			get
			{
				return _pnlNTS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlNTS = value;
			}
		}

		private virtual CProperty mNTSMHETPProperty
		{
			get
			{
				return _mNTSMHETPProperty;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CProperty.ChangedEventHandler obj = mNTSMHETPProperty_Changed;
				if (_mNTSMHETPProperty != null)
				{
					_mNTSMHETPProperty.Changed -= obj;
				}
				_mNTSMHETPProperty = value;
				if (_mNTSMHETPProperty != null)
				{
					_mNTSMHETPProperty.Changed += obj;
				}
			}
		}

		private virtual CBoolValue mNoNts
		{
			get
			{
				return _mNoNts;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolValue.ChangedEventHandler obj = mNoNts_Changed;
				if (_mNoNts != null)
				{
					_mNoNts.Changed -= obj;
				}
				_mNoNts = value;
				if (_mNoNts != null)
				{
					_mNoNts.Changed += obj;
				}
			}
		}

		public CSection Section
		{
			get
			{
				return mSection;
			}
			set
			{
				mSection = value;
				InitComponent();
			}
		}

		public string ExTag
		{
			get
			{
				return mTag;
			}
			set
			{
				mTag = value;
			}
		}

		public int hWnd => base.Handle.ToInt32();

		public string SectionNumber
		{
			get
			{
				return txtSection.Text;
			}
			set
			{
				txtSection.Text = value;
				CaptionChangeEvent?.Invoke();
			}
		}

		private ctlControlList MyParent => FormAccess.FormColConfigurator().ctlControlList;

		public event CaptionChangeEventHandler CaptionChange
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				CaptionChangeEvent = (CaptionChangeEventHandler)Delegate.Combine(CaptionChangeEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				CaptionChangeEvent = (CaptionChangeEventHandler)Delegate.Remove(CaptionChangeEvent, value);
			}
		}

		public event DataChangedEventHandler DataChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				DataChangedEvent = (DataChangedEventHandler)Delegate.Combine(DataChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				DataChangedEvent = (DataChangedEventHandler)Delegate.Remove(DataChangedEvent, value);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.SulcolPacking));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.picMixed = new System.Windows.Forms.PictureBox();
			this.cmdMakeMixed = new System.Windows.Forms.Button();
			this.txtSystemFactor = new System.Windows.Forms.TextBox();
			this.cmdSwitch = new System.Windows.Forms.Button();
			this.txtSectionRemark = new System.Windows.Forms.TextBox();
			this.txtSigmaTop = new System.Windows.Forms.TextBox();
			this.txtRhoLTop = new System.Windows.Forms.TextBox();
			this.txtRhoGTop = new System.Windows.Forms.TextBox();
			this.mnuCalculateVaporDensity = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.itmCalculateVaporDensity = new System.Windows.Forms.ToolStripMenuItem();
			this.txtFlowGTop = new System.Windows.Forms.TextBox();
			this.txtFlowLTop = new System.Windows.Forms.TextBox();
			this.txtFlowLBottom = new System.Windows.Forms.TextBox();
			this.txtFlowGBottom = new System.Windows.Forms.TextBox();
			this.txtSigmaBottom = new System.Windows.Forms.TextBox();
			this.txtEtaLBottom = new System.Windows.Forms.TextBox();
			this.txtRhoLBottom = new System.Windows.Forms.TextBox();
			this.txtRhoGBottom = new System.Windows.Forms.TextBox();
			this.txtEtaLTop = new System.Windows.Forms.TextBox();
			this.txtEtaGTop = new System.Windows.Forms.TextBox();
			this.txtEtaGBottom = new System.Windows.Forms.TextBox();
			this.fraPackingResults = new System.Windows.Forms.GroupBox();
			this.lblPressureDrop = new System.Windows.Forms.Label();
			this.lblAverageHoldup = new System.Windows.Forms.Label();
			this.lblPressureDropBottom = new System.Windows.Forms.Label();
			this.lblPressureDropTop = new System.Windows.Forms.Label();
			this.lblLiquidLoadBottom = new System.Windows.Forms.Label();
			this.lblLiquidLoadTop = new System.Windows.Forms.Label();
			this.lblFFactorBottom = new System.Windows.Forms.Label();
			this.lblFFactorTop = new System.Windows.Forms.Label();
			this.lblCapacityBottom = new System.Windows.Forms.Label();
			this.lblCapacityTop = new System.Windows.Forms.Label();
			this.Label30 = new System.Windows.Forms.Label();
			this.lblDpUnit = new System.Windows.Forms.Label();
			this.Label7 = new System.Windows.Forms.Label();
			this.lblAvarageHoldupUnit = new System.Windows.Forms.Label();
			this.Label46 = new System.Windows.Forms.Label();
			this.Label45 = new System.Windows.Forms.Label();
			this.Label44 = new System.Windows.Forms.Label();
			this.Label43 = new System.Windows.Forms.Label();
			this.Label42 = new System.Windows.Forms.Label();
			this.lblPressureDropUnit = new System.Windows.Forms.Label();
			this.Label25 = new System.Windows.Forms.Label();
			this.lblCapacityUnit = new System.Windows.Forms.Label();
			this.Label22 = new System.Windows.Forms.Label();
			this.lblLiquidLoadUnit = new System.Windows.Forms.Label();
			this.lblFFactorUnit = new System.Windows.Forms.Label();
			this.cmdGeomDetails = new System.Windows.Forms.Button();
			this.chkSupply = new System.Windows.Forms.CheckBox();
			this.fraPacking = new System.Windows.Forms.GroupBox();
			this.pnlNTS = new System.Windows.Forms.Panel();
			this.lblNTSM = new System.Windows.Forms.Label();
			this.lblNTS = new System.Windows.Forms.Label();
			this.Label6 = new System.Windows.Forms.Label();
			this.lblNTSMHETP = new System.Windows.Forms.Label();
			this.cmdPackingGeometryPopup = new System.Windows.Forms.Button();
			this.cmdPackingFluidPopup = new System.Windows.Forms.Button();
			this.cboFluidNames = new System.Windows.Forms.ComboBox();
			this.cboGeomNames = new System.Windows.Forms.ComboBox();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblWeight = new System.Windows.Forms.Label();
			this.lblPackingType = new System.Windows.Forms.Label();
			this.lblDiameter = new System.Windows.Forms.Label();
			this.lblWeightUnit = new System.Windows.Forms.Label();
			this.Label10 = new System.Windows.Forms.Label();
			this.lblDiamUnit = new System.Windows.Forms.Label();
			this.Label5 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.lblHeightUnit = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.fraFlows = new System.Windows.Forms.GroupBox();
			this.Label26 = new System.Windows.Forms.Label();
			this.Label27 = new System.Windows.Forms.Label();
			this.lblEtaUnit = new System.Windows.Forms.Label();
			this.lblSigmaUnit = new System.Windows.Forms.Label();
			this.lblFlowUnit = new System.Windows.Forms.Label();
			this.lblRhoUnit = new System.Windows.Forms.Label();
			this.Label16 = new System.Windows.Forms.Label();
			this.Label15 = new System.Windows.Forms.Label();
			this.Label23 = new System.Windows.Forms.Label();
			this._Label19_0 = new System.Windows.Forms.Label();
			this.lblRhoG = new System.Windows.Forms.Label();
			this.lblRhoGIco = new System.Windows.Forms.Label();
			this.lblRhoLIco = new System.Windows.Forms.Label();
			this.lblVisL = new System.Windows.Forms.Label();
			this.lblVisLIco = new System.Windows.Forms.Label();
			this.lblVisGIco = new System.Windows.Forms.Label();
			this.lblVisG = new System.Windows.Forms.Label();
			this.SystemFactor_label = new System.Windows.Forms.Label();
			this.lblSection = new System.Windows.Forms.Label();
			this.txtSection = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.MainMenu1 = new System.Windows.Forms.MenuStrip();
			this.mnuGeometryPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuGeometryPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuGeometryPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuFluidPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			((System.ComponentModel.ISupportInitialize)this.picMixed).BeginInit();
			this.mnuCalculateVaporDensity.SuspendLayout();
			this.fraPackingResults.SuspendLayout();
			this.fraPacking.SuspendLayout();
			this.pnlNTS.SuspendLayout();
			this.fraFlows.SuspendLayout();
			this.mnuGeometryPopup.SuspendLayout();
			this.mnuFluidPopup.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.picMixed.BackColor = System.Drawing.SystemColors.Control;
			this.picMixed.Cursor = System.Windows.Forms.Cursors.Default;
			this.picMixed.ForeColor = System.Drawing.SystemColors.WindowText;
			this.picMixed.Image = (System.Drawing.Image)resources.GetObject("picMixed.Image");
			System.Drawing.Point point2 = (this.picMixed.Location = new System.Drawing.Point(752, 0));
			this.picMixed.Name = "picMixed";
			this.picMixed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.picMixed.Size = new System.Drawing.Size(16, 16));
			this.picMixed.TabIndex = 69;
			this.picMixed.TabStop = false;
			this.ToolTip1.SetToolTip(this.picMixed, "Belongs to upper (mixed)");
			this.picMixed.Visible = false;
			this.cmdMakeMixed.BackColor = System.Drawing.SystemColors.Control;
			this.cmdMakeMixed.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdMakeMixed.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdMakeMixed.Image = (System.Drawing.Image)resources.GetObject("cmdMakeMixed.Image");
			point2 = (this.cmdMakeMixed.Location = new System.Drawing.Point(8, 72));
			this.cmdMakeMixed.Name = "cmdMakeMixed";
			this.cmdMakeMixed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdMakeMixed.Size = new System.Drawing.Size(31, 32));
			this.cmdMakeMixed.TabIndex = 68;
			this.cmdMakeMixed.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdMakeMixed, "Section should belong to upper section (make mixed)");
			this.cmdMakeMixed.UseVisualStyleBackColor = false;
			this.txtSystemFactor.AcceptsReturn = true;
			this.txtSystemFactor.BackColor = System.Drawing.SystemColors.Window;
			this.txtSystemFactor.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSystemFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSystemFactor.Location = new System.Drawing.Point(523, 173));
			this.txtSystemFactor.MaxLength = 20;
			this.txtSystemFactor.Name = "txtSystemFactor";
			this.txtSystemFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSystemFactor.Size = new System.Drawing.Size(40, 20));
			this.txtSystemFactor.TabIndex = 15;
			this.txtSystemFactor.Text = "1";
			this.ToolTip1.SetToolTip(this.txtSystemFactor, "System factor has no effect for structured packing.");
			this.cmdSwitch.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSwitch.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSwitch.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdSwitch.Image = (System.Drawing.Image)resources.GetObject("cmdSwitch.Image");
			point2 = (this.cmdSwitch.Location = new System.Drawing.Point(8, 109));
			this.cmdSwitch.Name = "cmdSwitch";
			this.cmdSwitch.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSwitch.Size = new System.Drawing.Size(31, 32));
			this.cmdSwitch.TabIndex = 22;
			this.cmdSwitch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdSwitch, " Replace Section with Tray");
			this.cmdSwitch.UseVisualStyleBackColor = false;
			this.txtSectionRemark.AcceptsReturn = true;
			this.txtSectionRemark.BackColor = System.Drawing.SystemColors.Window;
			this.txtSectionRemark.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSectionRemark.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSectionRemark.Location = new System.Drawing.Point(51, 173));
			this.txtSectionRemark.MaxLength = 50;
			this.txtSectionRemark.Name = "txtSectionRemark";
			this.txtSectionRemark.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSectionRemark.Size = new System.Drawing.Size(390, 20));
			this.txtSectionRemark.TabIndex = 14;
			this.ToolTip1.SetToolTip(this.txtSectionRemark, "Section remark");
			this.txtSigmaTop.AcceptsReturn = true;
			this.txtSigmaTop.AllowDrop = true;
			this.txtSigmaTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtSigmaTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSigmaTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSigmaTop.Location = new System.Drawing.Point(300, 42));
			this.txtSigmaTop.MaxLength = 20;
			this.txtSigmaTop.Name = "txtSigmaTop";
			this.txtSigmaTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSigmaTop.Size = new System.Drawing.Size(42, 20));
			this.txtSigmaTop.TabIndex = 4;
			this.txtSigmaTop.Text = "25.0";
			this.ToolTip1.SetToolTip(this.txtSigmaTop, "Surface tension");
			this.txtRhoLTop.AcceptsReturn = true;
			this.txtRhoLTop.AllowDrop = true;
			this.txtRhoLTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoLTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoLTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoLTop.Location = new System.Drawing.Point(250, 42));
			this.txtRhoLTop.MaxLength = 20;
			this.txtRhoLTop.Name = "txtRhoLTop";
			this.txtRhoLTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoLTop.Size = new System.Drawing.Size(50, 20));
			this.txtRhoLTop.TabIndex = 3;
			this.txtRhoLTop.Text = "56.19";
			this.ToolTip1.SetToolTip(this.txtRhoLTop, "Liquid density");
			this.txtRhoGTop.AcceptsReturn = true;
			this.txtRhoGTop.AllowDrop = true;
			this.txtRhoGTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoGTop.ContextMenuStrip = this.mnuCalculateVaporDensity;
			this.txtRhoGTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoGTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoGTop.Location = new System.Drawing.Point(200, 42));
			this.txtRhoGTop.MaxLength = 20;
			this.txtRhoGTop.Name = "txtRhoGTop";
			this.txtRhoGTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoGTop.Size = new System.Drawing.Size(50, 20));
			this.txtRhoGTop.TabIndex = 2;
			this.txtRhoGTop.Text = "0.187";
			this.ToolTip1.SetToolTip(this.txtRhoGTop, "Gas density");
			this.mnuCalculateVaporDensity.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.itmCalculateVaporDensity });
			this.mnuCalculateVaporDensity.Name = "ContextMenuStrip";
			size2 = (this.mnuCalculateVaporDensity.Size = new System.Drawing.Size(189, 26));
			this.itmCalculateVaporDensity.Name = "itmCalculateVaporDensity";
			size2 = (this.itmCalculateVaporDensity.Size = new System.Drawing.Size(188, 22));
			this.itmCalculateVaporDensity.Text = "Calculate Vapor Density";
			this.txtFlowGTop.AcceptsReturn = true;
			this.txtFlowGTop.AllowDrop = true;
			this.txtFlowGTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowGTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowGTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowGTop.Location = new System.Drawing.Point(67, 42));
			this.txtFlowGTop.MaxLength = 20;
			this.txtFlowGTop.Name = "txtFlowGTop";
			this.txtFlowGTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowGTop.Size = new System.Drawing.Size(67, 20));
			this.txtFlowGTop.TabIndex = 0;
			this.txtFlowGTop.Text = "24250.85";
			this.ToolTip1.SetToolTip(this.txtFlowGTop, "Gas load");
			this.txtFlowLTop.AcceptsReturn = true;
			this.txtFlowLTop.AllowDrop = true;
			this.txtFlowLTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowLTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowLTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowLTop.Location = new System.Drawing.Point(134, 42));
			this.txtFlowLTop.MaxLength = 20;
			this.txtFlowLTop.Name = "txtFlowLTop";
			this.txtFlowLTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowLTop.Size = new System.Drawing.Size(67, 20));
			this.txtFlowLTop.TabIndex = 1;
			this.txtFlowLTop.Text = "21825.76";
			this.ToolTip1.SetToolTip(this.txtFlowLTop, "Liquid load");
			this.txtFlowLBottom.AcceptsReturn = true;
			this.txtFlowLBottom.AllowDrop = true;
			this.txtFlowLBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowLBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowLBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowLBottom.Location = new System.Drawing.Point(134, 63));
			this.txtFlowLBottom.MaxLength = 20;
			this.txtFlowLBottom.Name = "txtFlowLBottom";
			this.txtFlowLBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowLBottom.Size = new System.Drawing.Size(67, 20));
			this.txtFlowLBottom.TabIndex = 8;
			this.txtFlowLBottom.Text = "21825.76";
			this.ToolTip1.SetToolTip(this.txtFlowLBottom, "Liquid load");
			this.txtFlowGBottom.AcceptsReturn = true;
			this.txtFlowGBottom.AllowDrop = true;
			this.txtFlowGBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowGBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowGBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowGBottom.Location = new System.Drawing.Point(67, 63));
			this.txtFlowGBottom.MaxLength = 20;
			this.txtFlowGBottom.Name = "txtFlowGBottom";
			this.txtFlowGBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowGBottom.Size = new System.Drawing.Size(67, 20));
			this.txtFlowGBottom.TabIndex = 7;
			this.txtFlowGBottom.Text = "24250.85";
			this.ToolTip1.SetToolTip(this.txtFlowGBottom, "Gas load");
			this.txtSigmaBottom.AcceptsReturn = true;
			this.txtSigmaBottom.AllowDrop = true;
			this.txtSigmaBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtSigmaBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSigmaBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSigmaBottom.Location = new System.Drawing.Point(300, 63));
			this.txtSigmaBottom.MaxLength = 20;
			this.txtSigmaBottom.Name = "txtSigmaBottom";
			this.txtSigmaBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSigmaBottom.Size = new System.Drawing.Size(42, 20));
			this.txtSigmaBottom.TabIndex = 11;
			this.txtSigmaBottom.Text = "25.0";
			this.ToolTip1.SetToolTip(this.txtSigmaBottom, "Surface tension");
			this.txtEtaLBottom.AcceptsReturn = true;
			this.txtEtaLBottom.AllowDrop = true;
			this.txtEtaLBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaLBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaLBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaLBottom.Location = new System.Drawing.Point(343, 63));
			this.txtEtaLBottom.MaxLength = 20;
			this.txtEtaLBottom.Name = "txtEtaLBottom";
			this.txtEtaLBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaLBottom.Size = new System.Drawing.Size(42, 20));
			this.txtEtaLBottom.TabIndex = 12;
			this.txtEtaLBottom.Text = "0.6";
			this.ToolTip1.SetToolTip(this.txtEtaLBottom, "Liquid viscosity");
			this.txtRhoLBottom.AcceptsReturn = true;
			this.txtRhoLBottom.AllowDrop = true;
			this.txtRhoLBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoLBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoLBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoLBottom.Location = new System.Drawing.Point(250, 63));
			this.txtRhoLBottom.MaxLength = 20;
			this.txtRhoLBottom.Name = "txtRhoLBottom";
			this.txtRhoLBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoLBottom.Size = new System.Drawing.Size(50, 20));
			this.txtRhoLBottom.TabIndex = 10;
			this.txtRhoLBottom.Text = "56.19";
			this.ToolTip1.SetToolTip(this.txtRhoLBottom, "Liquid density");
			this.txtRhoGBottom.AcceptsReturn = true;
			this.txtRhoGBottom.AllowDrop = true;
			this.txtRhoGBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoGBottom.ContextMenuStrip = this.mnuCalculateVaporDensity;
			this.txtRhoGBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoGBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoGBottom.Location = new System.Drawing.Point(200, 63));
			this.txtRhoGBottom.MaxLength = 20;
			this.txtRhoGBottom.Name = "txtRhoGBottom";
			this.txtRhoGBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoGBottom.Size = new System.Drawing.Size(50, 20));
			this.txtRhoGBottom.TabIndex = 9;
			this.txtRhoGBottom.Text = "0.187";
			this.ToolTip1.SetToolTip(this.txtRhoGBottom, "Gas density");
			this.txtEtaLTop.AcceptsReturn = true;
			this.txtEtaLTop.AllowDrop = true;
			this.txtEtaLTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaLTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaLTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaLTop.Location = new System.Drawing.Point(343, 42));
			this.txtEtaLTop.MaxLength = 20;
			this.txtEtaLTop.Name = "txtEtaLTop";
			this.txtEtaLTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaLTop.Size = new System.Drawing.Size(42, 20));
			this.txtEtaLTop.TabIndex = 5;
			this.txtEtaLTop.Text = "0.6";
			this.ToolTip1.SetToolTip(this.txtEtaLTop, "Liquid viscosity");
			this.txtEtaGTop.AcceptsReturn = true;
			this.txtEtaGTop.AllowDrop = true;
			this.txtEtaGTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaGTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaGTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaGTop.Location = new System.Drawing.Point(385, 42));
			this.txtEtaGTop.MaxLength = 20;
			this.txtEtaGTop.Name = "txtEtaGTop";
			this.txtEtaGTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaGTop.Size = new System.Drawing.Size(42, 20));
			this.txtEtaGTop.TabIndex = 6;
			this.txtEtaGTop.Text = "0.008";
			this.ToolTip1.SetToolTip(this.txtEtaGTop, "Gas viscosity");
			this.txtEtaGBottom.AcceptsReturn = true;
			this.txtEtaGBottom.AllowDrop = true;
			this.txtEtaGBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaGBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaGBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaGBottom.Location = new System.Drawing.Point(385, 63));
			this.txtEtaGBottom.MaxLength = 20;
			this.txtEtaGBottom.Name = "txtEtaGBottom";
			this.txtEtaGBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaGBottom.Size = new System.Drawing.Size(42, 20));
			this.txtEtaGBottom.TabIndex = 13;
			this.txtEtaGBottom.Text = "0.008";
			this.ToolTip1.SetToolTip(this.txtEtaGBottom, "Gas viscosity");
			this.fraPackingResults.BackColor = System.Drawing.SystemColors.Control;
			this.fraPackingResults.Controls.Add(this.lblPressureDrop);
			this.fraPackingResults.Controls.Add(this.lblAverageHoldup);
			this.fraPackingResults.Controls.Add(this.lblPressureDropBottom);
			this.fraPackingResults.Controls.Add(this.lblPressureDropTop);
			this.fraPackingResults.Controls.Add(this.lblLiquidLoadBottom);
			this.fraPackingResults.Controls.Add(this.lblLiquidLoadTop);
			this.fraPackingResults.Controls.Add(this.lblFFactorBottom);
			this.fraPackingResults.Controls.Add(this.lblFFactorTop);
			this.fraPackingResults.Controls.Add(this.lblCapacityBottom);
			this.fraPackingResults.Controls.Add(this.lblCapacityTop);
			this.fraPackingResults.Controls.Add(this.Label30);
			this.fraPackingResults.Controls.Add(this.lblDpUnit);
			this.fraPackingResults.Controls.Add(this.Label7);
			this.fraPackingResults.Controls.Add(this.lblAvarageHoldupUnit);
			this.fraPackingResults.Controls.Add(this.Label46);
			this.fraPackingResults.Controls.Add(this.Label45);
			this.fraPackingResults.Controls.Add(this.Label44);
			this.fraPackingResults.Controls.Add(this.Label43);
			this.fraPackingResults.Controls.Add(this.Label42);
			this.fraPackingResults.Controls.Add(this.lblPressureDropUnit);
			this.fraPackingResults.Controls.Add(this.Label25);
			this.fraPackingResults.Controls.Add(this.lblCapacityUnit);
			this.fraPackingResults.Controls.Add(this.Label22);
			this.fraPackingResults.Controls.Add(this.lblLiquidLoadUnit);
			this.fraPackingResults.Controls.Add(this.lblFFactorUnit);
			this.fraPackingResults.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraPackingResults.Location = new System.Drawing.Point(484, 72));
			this.fraPackingResults.Name = "fraPackingResults";
			System.Windows.Forms.Padding padding2 = (this.fraPackingResults.Padding = new System.Windows.Forms.Padding(0));
			this.fraPackingResults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraPackingResults.Size = new System.Drawing.Size(286, 97));
			this.fraPackingResults.TabIndex = 47;
			this.fraPackingResults.TabStop = false;
			this.lblPressureDrop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblPressureDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPressureDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDrop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDrop.Location = new System.Drawing.Point(228, 55));
			this.lblPressureDrop.Name = "lblPressureDrop";
			this.lblPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDrop.Size = new System.Drawing.Size(39, 17));
			this.lblPressureDrop.TabIndex = 81;
			this.lblPressureDrop.Text = "0";
			this.lblAverageHoldup.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblAverageHoldup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblAverageHoldup.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblAverageHoldup.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblAverageHoldup.Location = new System.Drawing.Point(185, 55));
			this.lblAverageHoldup.Name = "lblAverageHoldup";
			this.lblAverageHoldup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblAverageHoldup.Size = new System.Drawing.Size(39, 17));
			this.lblAverageHoldup.TabIndex = 80;
			this.lblAverageHoldup.Text = "0";
			this.lblPressureDropBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblPressureDropBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPressureDropBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDropBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDropBottom.Location = new System.Drawing.Point(141, 65));
			this.lblPressureDropBottom.Name = "lblPressureDropBottom";
			this.lblPressureDropBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDropBottom.Size = new System.Drawing.Size(39, 17));
			this.lblPressureDropBottom.TabIndex = 79;
			this.lblPressureDropBottom.Text = "0";
			this.lblPressureDropTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblPressureDropTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPressureDropTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDropTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDropTop.Location = new System.Drawing.Point(141, 43));
			this.lblPressureDropTop.Name = "lblPressureDropTop";
			this.lblPressureDropTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDropTop.Size = new System.Drawing.Size(39, 17));
			this.lblPressureDropTop.TabIndex = 78;
			this.lblPressureDropTop.Text = "0";
			this.lblLiquidLoadBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblLiquidLoadBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblLiquidLoadBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidLoadBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidLoadBottom.Location = new System.Drawing.Point(98, 65));
			this.lblLiquidLoadBottom.Name = "lblLiquidLoadBottom";
			this.lblLiquidLoadBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidLoadBottom.Size = new System.Drawing.Size(39, 17));
			this.lblLiquidLoadBottom.TabIndex = 77;
			this.lblLiquidLoadBottom.Text = "0";
			this.lblLiquidLoadTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblLiquidLoadTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblLiquidLoadTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidLoadTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidLoadTop.Location = new System.Drawing.Point(98, 43));
			this.lblLiquidLoadTop.Name = "lblLiquidLoadTop";
			this.lblLiquidLoadTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidLoadTop.Size = new System.Drawing.Size(39, 17));
			this.lblLiquidLoadTop.TabIndex = 76;
			this.lblLiquidLoadTop.Text = "0";
			this.lblFFactorBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFFactorBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFFactorBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFFactorBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFFactorBottom.Location = new System.Drawing.Point(55, 65));
			this.lblFFactorBottom.Name = "lblFFactorBottom";
			this.lblFFactorBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFFactorBottom.Size = new System.Drawing.Size(39, 17));
			this.lblFFactorBottom.TabIndex = 75;
			this.lblFFactorBottom.Text = "0";
			this.lblFFactorTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFFactorTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFFactorTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFFactorTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFFactorTop.Location = new System.Drawing.Point(55, 43));
			this.lblFFactorTop.Name = "lblFFactorTop";
			this.lblFFactorTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFFactorTop.Size = new System.Drawing.Size(39, 17));
			this.lblFFactorTop.TabIndex = 74;
			this.lblFFactorTop.Text = "0";
			this.lblCapacityBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblCapacityBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblCapacityBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCapacityBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCapacityBottom.Location = new System.Drawing.Point(11, 65));
			this.lblCapacityBottom.Name = "lblCapacityBottom";
			this.lblCapacityBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCapacityBottom.Size = new System.Drawing.Size(39, 17));
			this.lblCapacityBottom.TabIndex = 73;
			this.lblCapacityBottom.Text = "0";
			this.lblCapacityTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblCapacityTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblCapacityTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCapacityTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCapacityTop.Location = new System.Drawing.Point(11, 43));
			this.lblCapacityTop.Name = "lblCapacityTop";
			this.lblCapacityTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCapacityTop.Size = new System.Drawing.Size(39, 17));
			this.lblCapacityTop.TabIndex = 72;
			this.lblCapacityTop.Text = "0";
			this.Label30.AutoSize = true;
			this.Label30.BackColor = System.Drawing.SystemColors.Control;
			this.Label30.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label30.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label30.Location = new System.Drawing.Point(237, 12));
			this.Label30.Name = "Label30";
			this.Label30.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label30.Size = new System.Drawing.Size(19, 13));
			this.Label30.TabIndex = 63;
			this.Label30.Text = "dp";
			this.Label30.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblDpUnit.AutoSize = true;
			this.lblDpUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDpUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDpUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDpUnit.Location = new System.Drawing.Point(231, 27));
			this.lblDpUnit.Name = "lblDpUnit";
			this.lblDpUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDpUnit.Size = new System.Drawing.Size(36, 13));
			this.lblDpUnit.TabIndex = 62;
			this.lblDpUnit.Text = "[mbar]";
			this.Label7.AutoSize = true;
			this.Label7.BackColor = System.Drawing.SystemColors.Control;
			this.Label7.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label7.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label7.Location = new System.Drawing.Point(202, 12));
			this.Label7.Name = "Label7";
			this.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label7.Size = new System.Drawing.Size(15, 13));
			this.Label7.TabIndex = 61;
			this.Label7.Text = "hl";
			this.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblAvarageHoldupUnit.AutoSize = true;
			this.lblAvarageHoldupUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblAvarageHoldupUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblAvarageHoldupUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblAvarageHoldupUnit.Location = new System.Drawing.Point(199, 27));
			this.lblAvarageHoldupUnit.Name = "lblAvarageHoldupUnit";
			this.lblAvarageHoldupUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblAvarageHoldupUnit.Size = new System.Drawing.Size(21, 13));
			this.lblAvarageHoldupUnit.TabIndex = 60;
			this.lblAvarageHoldupUnit.Text = "[%]";
			this.Label46.AutoSize = true;
			this.Label46.BackColor = System.Drawing.SystemColors.Control;
			this.Label46.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label46.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label46.Location = new System.Drawing.Point(97, 12));
			this.Label46.Name = "Label46";
			this.Label46.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label46.Size = new System.Drawing.Size(47, 13));
			this.Label46.TabIndex = 58;
			this.Label46.Text = "Liq. load";
			this.Label45.AutoSize = true;
			this.Label45.BackColor = System.Drawing.SystemColors.Control;
			this.Label45.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label45.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label45.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label45.Location = new System.Drawing.Point(173, 12));
			this.Label45.Name = "Label45";
			this.Label45.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label45.Size = new System.Drawing.Size(15, 13));
			this.Label45.TabIndex = 57;
			this.Label45.Text = "D";
			this.Label44.AutoSize = true;
			this.Label44.BackColor = System.Drawing.SystemColors.Control;
			this.Label44.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label44.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label44.Location = new System.Drawing.Point(159, 12));
			this.Label44.Name = "Label44";
			this.Label44.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label44.Size = new System.Drawing.Size(18, 13));
			this.Label44.TabIndex = 56;
			this.Label44.Text = "p/";
			this.Label43.AutoSize = true;
			this.Label43.BackColor = System.Drawing.SystemColors.Control;
			this.Label43.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label43.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label43.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label43.Location = new System.Drawing.Point(149, 12));
			this.Label43.Name = "Label43";
			this.Label43.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label43.Size = new System.Drawing.Size(15, 13));
			this.Label43.TabIndex = 55;
			this.Label43.Text = "D";
			this.Label42.AutoSize = true;
			this.Label42.BackColor = System.Drawing.SystemColors.Control;
			this.Label42.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label42.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label42.Location = new System.Drawing.Point(184, 12));
			this.Label42.Name = "Label42";
			this.Label42.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label42.Size = new System.Drawing.Size(12, 13));
			this.Label42.TabIndex = 54;
			this.Label42.Text = "z";
			this.lblPressureDropUnit.AutoSize = true;
			this.lblPressureDropUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblPressureDropUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDropUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDropUnit.Location = new System.Drawing.Point(146, 27));
			this.lblPressureDropUnit.Name = "lblPressureDropUnit";
			this.lblPressureDropUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDropUnit.Size = new System.Drawing.Size(49, 13));
			this.lblPressureDropUnit.TabIndex = 53;
			this.lblPressureDropUnit.Text = "[mbar/m]";
			this.Label25.AutoSize = true;
			this.Label25.BackColor = System.Drawing.SystemColors.Control;
			this.Label25.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label25.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label25.Location = new System.Drawing.Point(61, 12));
			this.Label25.Name = "Label25";
			this.Label25.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label25.Size = new System.Drawing.Size(22, 13));
			this.Label25.TabIndex = 51;
			this.Label25.Text = "F-F";
			this.lblCapacityUnit.AutoSize = true;
			this.lblCapacityUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblCapacityUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCapacityUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCapacityUnit.Location = new System.Drawing.Point(19, 27));
			this.lblCapacityUnit.Name = "lblCapacityUnit";
			this.lblCapacityUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCapacityUnit.Size = new System.Drawing.Size(21, 13));
			this.lblCapacityUnit.TabIndex = 50;
			this.lblCapacityUnit.Text = "[%]";
			this.Label22.AutoSize = true;
			this.Label22.BackColor = System.Drawing.SystemColors.Control;
			this.Label22.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label22.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label22.Location = new System.Drawing.Point(17, 12));
			this.Label22.Name = "Label22";
			this.Label22.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label22.Size = new System.Drawing.Size(26, 13));
			this.Label22.TabIndex = 49;
			this.Label22.Text = "Cap";
			this.Label22.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblLiquidLoadUnit.AutoSize = true;
			this.lblLiquidLoadUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidLoadUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidLoadUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidLoadUnit.Location = new System.Drawing.Point(95, 27));
			this.lblLiquidLoadUnit.Name = "lblLiquidLoadUnit";
			this.lblLiquidLoadUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidLoadUnit.Size = new System.Drawing.Size(52, 13));
			this.lblLiquidLoadUnit.TabIndex = 48;
			this.lblLiquidLoadUnit.Text = "[m3/m2h]";
			this.lblLiquidLoadUnit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblFFactorUnit.AutoSize = true;
			this.lblFFactorUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblFFactorUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFFactorUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFFactorUnit.Location = new System.Drawing.Point(50, 27));
			this.lblFFactorUnit.Name = "lblFFactorUnit";
			this.lblFFactorUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFFactorUnit.Size = new System.Drawing.Size(47, 13));
			this.lblFFactorUnit.TabIndex = 52;
			this.lblFFactorUnit.Text = "[Pa^0.5]";
			this.cmdGeomDetails.BackColor = System.Drawing.SystemColors.Control;
			this.cmdGeomDetails.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdGeomDetails.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdGeomDetails.Location = new System.Drawing.Point(682, 173));
			this.cmdGeomDetails.Name = "cmdGeomDetails";
			this.cmdGeomDetails.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdGeomDetails.Size = new System.Drawing.Size(86, 21));
			this.cmdGeomDetails.TabIndex = 17;
			this.cmdGeomDetails.Text = "Geom. Details";
			this.cmdGeomDetails.UseVisualStyleBackColor = false;
			this.chkSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSupply.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkSupply.Location = new System.Drawing.Point(580, 173));
			this.chkSupply.Name = "chkSupply";
			this.chkSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSupply.Size = new System.Drawing.Size(60, 21));
			this.chkSupply.TabIndex = 16;
			this.chkSupply.Text = "Supply";
			this.chkSupply.UseVisualStyleBackColor = false;
			this.fraPacking.BackColor = System.Drawing.SystemColors.Control;
			this.fraPacking.Controls.Add(this.pnlNTS);
			this.fraPacking.Controls.Add(this.cmdPackingGeometryPopup);
			this.fraPacking.Controls.Add(this.cmdPackingFluidPopup);
			this.fraPacking.Controls.Add(this.cboFluidNames);
			this.fraPacking.Controls.Add(this.cboGeomNames);
			this.fraPacking.Controls.Add(this.lblHeight);
			this.fraPacking.Controls.Add(this.lblWeight);
			this.fraPacking.Controls.Add(this.lblPackingType);
			this.fraPacking.Controls.Add(this.lblDiameter);
			this.fraPacking.Controls.Add(this.lblWeightUnit);
			this.fraPacking.Controls.Add(this.Label10);
			this.fraPacking.Controls.Add(this.lblDiamUnit);
			this.fraPacking.Controls.Add(this.Label5);
			this.fraPacking.Controls.Add(this.Label4);
			this.fraPacking.Controls.Add(this.lblHeightUnit);
			this.fraPacking.Controls.Add(this.Label3);
			this.fraPacking.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraPacking.Location = new System.Drawing.Point(51, -1));
			this.fraPacking.Name = "fraPacking";
			padding2 = (this.fraPacking.Padding = new System.Windows.Forms.Padding(0));
			this.fraPacking.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraPacking.Size = new System.Drawing.Size(718, 68));
			this.fraPacking.TabIndex = 23;
			this.fraPacking.TabStop = false;
			this.fraPacking.Text = "Packing";
			this.pnlNTS.Controls.Add(this.lblNTSM);
			this.pnlNTS.Controls.Add(this.lblNTS);
			this.pnlNTS.Controls.Add(this.Label6);
			this.pnlNTS.Controls.Add(this.lblNTSMHETP);
			point2 = (this.pnlNTS.Location = new System.Drawing.Point(577, 16));
			this.pnlNTS.Name = "pnlNTS";
			size2 = (this.pnlNTS.Size = new System.Drawing.Size(139, 51));
			this.pnlNTS.TabIndex = 88;
			this.lblNTSM.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNTSM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNTSM.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTSM.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTSM.Location = new System.Drawing.Point(68, 26));
			this.lblNTSM.Name = "lblNTSM";
			this.lblNTSM.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTSM.Size = new System.Drawing.Size(51, 17));
			this.lblNTSM.TabIndex = 87;
			this.lblNTSM.Text = "0";
			this.lblNTS.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNTS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNTS.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTS.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTS.Location = new System.Drawing.Point(12, 26));
			this.lblNTS.Name = "lblNTS";
			this.lblNTS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTS.Size = new System.Drawing.Size(51, 17));
			this.lblNTS.TabIndex = 86;
			this.lblNTS.Text = "0";
			this.Label6.AutoSize = true;
			this.Label6.BackColor = System.Drawing.SystemColors.Control;
			this.Label6.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label6.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label6.Location = new System.Drawing.Point(12, 8));
			this.Label6.Name = "Label6";
			this.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label6.Size = new System.Drawing.Size(50, 13));
			this.Label6.TabIndex = 25;
			this.Label6.Text = "NTS req.";
			this.lblNTSMHETP.AutoSize = true;
			this.lblNTSMHETP.BackColor = System.Drawing.SystemColors.Control;
			this.lblNTSMHETP.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTSMHETP.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTSMHETP.Location = new System.Drawing.Point(71, 8));
			this.lblNTSMHETP.Name = "lblNTSMHETP";
			this.lblNTSMHETP.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTSMHETP.Size = new System.Drawing.Size(59, 13));
			this.lblNTSMHETP.TabIndex = 24;
			this.lblNTSMHETP.Text = "NTSM req.";
			this.lblNTSMHETP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.cmdPackingGeometryPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPackingGeometryPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPackingGeometryPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPackingGeometryPopup.Location = new System.Drawing.Point(264, 17));
			this.cmdPackingGeometryPopup.Name = "cmdPackingGeometryPopup";
			this.cmdPackingGeometryPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPackingGeometryPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdPackingGeometryPopup.TabIndex = 21;
			this.cmdPackingGeometryPopup.Text = "->";
			this.cmdPackingGeometryPopup.UseVisualStyleBackColor = false;
			this.cmdPackingFluidPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPackingFluidPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPackingFluidPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPackingFluidPopup.Location = new System.Drawing.Point(152, 17));
			this.cmdPackingFluidPopup.Name = "cmdPackingFluidPopup";
			this.cmdPackingFluidPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPackingFluidPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdPackingFluidPopup.TabIndex = 20;
			this.cmdPackingFluidPopup.Text = "->";
			this.cmdPackingFluidPopup.UseVisualStyleBackColor = false;
			this.cboFluidNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboFluidNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFluidNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFluidNames.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFluidNames.Location = new System.Drawing.Point(64, 40));
			this.cboFluidNames.Name = "cboFluidNames";
			this.cboFluidNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFluidNames.Size = new System.Drawing.Size(113, 21));
			this.cboFluidNames.Sorted = true;
			this.cboFluidNames.TabIndex = 18;
			this.cboGeomNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboGeomNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboGeomNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGeomNames.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboGeomNames.Location = new System.Drawing.Point(184, 40));
			this.cboGeomNames.Name = "cboGeomNames";
			this.cboGeomNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboGeomNames.Size = new System.Drawing.Size(105, 21));
			this.cboGeomNames.Sorted = true;
			this.cboGeomNames.TabIndex = 19;
			this.lblHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(513, 42));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(51, 17));
			this.lblHeight.TabIndex = 85;
			this.lblHeight.Text = "0";
			this.lblWeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeight.Location = new System.Drawing.Point(442, 42));
			this.lblWeight.Name = "lblWeight";
			this.lblWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeight.Size = new System.Drawing.Size(67, 17));
			this.lblWeight.TabIndex = 84;
			this.lblWeight.Text = "0";
			this.lblPackingType.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblPackingType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPackingType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPackingType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPackingType.Location = new System.Drawing.Point(296, 42));
			this.lblPackingType.Name = "lblPackingType";
			this.lblPackingType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPackingType.Size = new System.Drawing.Size(74, 17));
			this.lblPackingType.TabIndex = 83;
			this.lblPackingType.Text = "0";
			this.lblDiameter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDiameter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDiameter.Location = new System.Drawing.Point(8, 42));
			this.lblDiameter.Name = "lblDiameter";
			this.lblDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameter.Size = new System.Drawing.Size(51, 17));
			this.lblDiameter.TabIndex = 82;
			this.lblDiameter.Text = "0";
			this.lblWeightUnit.AutoSize = true;
			this.lblWeightUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeightUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeightUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWeightUnit.Location = new System.Drawing.Point(442, 24));
			this.lblWeightUnit.Name = "lblWeightUnit";
			this.lblWeightUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeightUnit.Size = new System.Drawing.Size(59, 13));
			this.lblWeightUnit.TabIndex = 70;
			this.lblWeightUnit.Text = "Weight [...]";
			this.lblWeightUnit.Visible = false;
			this.Label10.BackColor = System.Drawing.SystemColors.Control;
			this.Label10.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label10.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label10.Location = new System.Drawing.Point(64, 24));
			this.Label10.Name = "Label10";
			this.Label10.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label10.Size = new System.Drawing.Size(97, 17));
			this.Label10.TabIndex = 67;
			this.Label10.Text = "Fluid Data";
			this.lblDiamUnit.AutoSize = true;
			this.lblDiamUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDiamUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiamUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDiamUnit.Location = new System.Drawing.Point(8, 24));
			this.lblDiamUnit.Name = "lblDiamUnit";
			this.lblDiamUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiamUnit.Size = new System.Drawing.Size(49, 13));
			this.lblDiamUnit.TabIndex = 66;
			this.lblDiamUnit.Text = "Diam [...]";
			this.Label5.BackColor = System.Drawing.SystemColors.Control;
			this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label5.Location = new System.Drawing.Point(513, 24));
			this.Label5.Name = "Label5";
			this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label5.Size = new System.Drawing.Size(40, 17));
			this.Label5.TabIndex = 65;
			this.Label5.Text = "Height";
			this.Label4.AutoSize = true;
			this.Label4.BackColor = System.Drawing.SystemColors.Control;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label4.Location = new System.Drawing.Point(184, 24));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(82, 13));
			this.Label4.TabIndex = 59;
			this.Label4.Text = "Packing Design";
			this.lblHeightUnit.AutoSize = true;
			this.lblHeightUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeightUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeightUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeightUnit.Location = new System.Drawing.Point(550, 24));
			this.lblHeightUnit.Name = "lblHeightUnit";
			this.lblHeightUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeightUnit.Size = new System.Drawing.Size(21, 13));
			this.lblHeightUnit.TabIndex = 46;
			this.lblHeightUnit.Text = "[m]";
			this.lblHeightUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label3.AutoSize = true;
			this.Label3.BackColor = System.Drawing.SystemColors.Control;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label3.Location = new System.Drawing.Point(296, 25));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(73, 13));
			this.Label3.TabIndex = 45;
			this.Label3.Text = "Packing-Type";
			this.fraFlows.BackColor = System.Drawing.SystemColors.Control;
			this.fraFlows.Controls.Add(this.txtSigmaTop);
			this.fraFlows.Controls.Add(this.txtRhoLTop);
			this.fraFlows.Controls.Add(this.txtRhoGTop);
			this.fraFlows.Controls.Add(this.txtFlowGTop);
			this.fraFlows.Controls.Add(this.txtFlowLTop);
			this.fraFlows.Controls.Add(this.txtFlowLBottom);
			this.fraFlows.Controls.Add(this.txtFlowGBottom);
			this.fraFlows.Controls.Add(this.txtSigmaBottom);
			this.fraFlows.Controls.Add(this.txtEtaLBottom);
			this.fraFlows.Controls.Add(this.txtRhoLBottom);
			this.fraFlows.Controls.Add(this.txtRhoGBottom);
			this.fraFlows.Controls.Add(this.txtEtaLTop);
			this.fraFlows.Controls.Add(this.txtEtaGTop);
			this.fraFlows.Controls.Add(this.txtEtaGBottom);
			this.fraFlows.Controls.Add(this.Label26);
			this.fraFlows.Controls.Add(this.Label27);
			this.fraFlows.Controls.Add(this.lblEtaUnit);
			this.fraFlows.Controls.Add(this.lblSigmaUnit);
			this.fraFlows.Controls.Add(this.lblFlowUnit);
			this.fraFlows.Controls.Add(this.lblRhoUnit);
			this.fraFlows.Controls.Add(this.Label16);
			this.fraFlows.Controls.Add(this.Label15);
			this.fraFlows.Controls.Add(this.Label23);
			this.fraFlows.Controls.Add(this._Label19_0);
			this.fraFlows.Controls.Add(this.lblRhoG);
			this.fraFlows.Controls.Add(this.lblRhoGIco);
			this.fraFlows.Controls.Add(this.lblRhoLIco);
			this.fraFlows.Controls.Add(this.lblVisL);
			this.fraFlows.Controls.Add(this.lblVisLIco);
			this.fraFlows.Controls.Add(this.lblVisGIco);
			this.fraFlows.Controls.Add(this.lblVisG);
			this.fraFlows.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFlows.Location = new System.Drawing.Point(51, 72));
			this.fraFlows.Name = "fraFlows";
			padding2 = (this.fraFlows.Padding = new System.Windows.Forms.Padding(0));
			this.fraFlows.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFlows.Size = new System.Drawing.Size(449, 97));
			this.fraFlows.TabIndex = 26;
			this.fraFlows.TabStop = false;
			this.fraFlows.Text = "Flows";
			this.Label26.AutoSize = true;
			this.Label26.BackColor = System.Drawing.SystemColors.Control;
			this.Label26.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label26.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label26.Location = new System.Drawing.Point(16, 45));
			this.Label26.Name = "Label26";
			this.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label26.Size = new System.Drawing.Size(26, 13));
			this.Label26.TabIndex = 89;
			this.Label26.Text = "Top";
			this.Label27.AutoSize = true;
			this.Label27.BackColor = System.Drawing.SystemColors.Control;
			this.Label27.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label27.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label27.Location = new System.Drawing.Point(17, 66));
			this.Label27.Name = "Label27";
			this.Label27.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label27.Size = new System.Drawing.Size(25, 13));
			this.Label27.TabIndex = 88;
			this.Label27.Text = "Btm";
			this.lblEtaUnit.AutoSize = true;
			this.lblEtaUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblEtaUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEtaUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblEtaUnit.Location = new System.Drawing.Point(376, 22));
			this.lblEtaUnit.Name = "lblEtaUnit";
			this.lblEtaUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEtaUnit.Size = new System.Drawing.Size(26, 13));
			this.lblEtaUnit.TabIndex = 41;
			this.lblEtaUnit.Text = "[cP]";
			this.lblSigmaUnit.AutoSize = true;
			this.lblSigmaUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblSigmaUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSigmaUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSigmaUnit.Location = new System.Drawing.Point(304, 22));
			this.lblSigmaUnit.Name = "lblSigmaUnit";
			this.lblSigmaUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSigmaUnit.Size = new System.Drawing.Size(42, 13));
			this.lblSigmaUnit.TabIndex = 40;
			this.lblSigmaUnit.Text = "[mN/m]";
			this.lblSigmaUnit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblFlowUnit.AutoSize = true;
			this.lblFlowUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlowUnit.Location = new System.Drawing.Point(113, 22));
			this.lblFlowUnit.Name = "lblFlowUnit";
			this.lblFlowUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowUnit.Size = new System.Drawing.Size(36, 13));
			this.lblFlowUnit.TabIndex = 39;
			this.lblFlowUnit.Text = "[kg/h]";
			this.lblRhoUnit.AutoSize = true;
			this.lblRhoUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoUnit.Location = new System.Drawing.Point(230, 22));
			this.lblRhoUnit.Name = "lblRhoUnit";
			this.lblRhoUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoUnit.Size = new System.Drawing.Size(50, 13));
			this.lblRhoUnit.TabIndex = 38;
			this.lblRhoUnit.Text = "[kg/m^3]";
			this.Label16.AutoSize = true;
			this.Label16.BackColor = System.Drawing.SystemColors.Control;
			this.Label16.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label16.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label16.Location = new System.Drawing.Point(92, 8));
			this.Label16.Name = "Label16";
			this.Label16.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label16.Size = new System.Drawing.Size(15, 13));
			this.Label16.TabIndex = 37;
			this.Label16.Text = "G";
			this.Label15.AutoSize = true;
			this.Label15.BackColor = System.Drawing.SystemColors.Control;
			this.Label15.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label15.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label15.Location = new System.Drawing.Point(161, 8));
			this.Label15.Name = "Label15";
			this.Label15.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label15.Size = new System.Drawing.Size(13, 13));
			this.Label15.TabIndex = 36;
			this.Label15.Text = "L";
			this.Label23.AutoSize = true;
			this.Label23.BackColor = System.Drawing.SystemColors.Control;
			this.Label23.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label23.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label23.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label23.Location = new System.Drawing.Point(321, 8));
			this.Label23.Name = "Label23";
			this.Label23.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label23.Size = new System.Drawing.Size(14, 13));
			this.Label23.TabIndex = 35;
			this.Label23.Text = "s";
			this._Label19_0.AutoSize = true;
			this._Label19_0.BackColor = System.Drawing.SystemColors.Control;
			this._Label19_0.Cursor = System.Windows.Forms.Cursors.Default;
			this._Label19_0.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this._Label19_0.Location = new System.Drawing.Point(282, 8));
			this._Label19_0.Name = "_Label19_0";
			this._Label19_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._Label19_0.Size = new System.Drawing.Size(13, 13));
			this._Label19_0.TabIndex = 34;
			this._Label19_0.Text = "L";
			this.lblRhoG.AutoSize = true;
			this.lblRhoG.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoG.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoG.Location = new System.Drawing.Point(228, 8));
			this.lblRhoG.Name = "lblRhoG";
			this.lblRhoG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoG.Size = new System.Drawing.Size(15, 13));
			this.lblRhoG.TabIndex = 33;
			this.lblRhoG.Text = "G";
			this.lblRhoGIco.AutoSize = true;
			this.lblRhoGIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoGIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoGIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblRhoGIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoGIco.Location = new System.Drawing.Point(218, 8));
			this.lblRhoGIco.Name = "lblRhoGIco";
			this.lblRhoGIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoGIco.Size = new System.Drawing.Size(15, 13));
			this.lblRhoGIco.TabIndex = 32;
			this.lblRhoGIco.Text = "r";
			this.lblRhoLIco.AutoSize = true;
			this.lblRhoLIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoLIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoLIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblRhoLIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoLIco.Location = new System.Drawing.Point(272, 8));
			this.lblRhoLIco.Name = "lblRhoLIco";
			this.lblRhoLIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoLIco.Size = new System.Drawing.Size(15, 13));
			this.lblRhoLIco.TabIndex = 31;
			this.lblRhoLIco.Text = "r";
			this.lblVisL.AutoSize = true;
			this.lblVisL.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisL.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisL.Location = new System.Drawing.Point(371, 8));
			this.lblVisL.Name = "lblVisL";
			this.lblVisL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisL.Size = new System.Drawing.Size(13, 13));
			this.lblVisL.TabIndex = 30;
			this.lblVisL.Text = "L";
			this.lblVisLIco.AutoSize = true;
			this.lblVisLIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisLIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisLIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblVisLIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisLIco.Location = new System.Drawing.Point(361, 8));
			this.lblVisLIco.Name = "lblVisLIco";
			this.lblVisLIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisLIco.Size = new System.Drawing.Size(15, 13));
			this.lblVisLIco.TabIndex = 29;
			this.lblVisLIco.Text = "h";
			this.lblVisGIco.AutoSize = true;
			this.lblVisGIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisGIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisGIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblVisGIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisGIco.Location = new System.Drawing.Point(400, 8));
			this.lblVisGIco.Name = "lblVisGIco";
			this.lblVisGIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisGIco.Size = new System.Drawing.Size(15, 13));
			this.lblVisGIco.TabIndex = 28;
			this.lblVisGIco.Text = "h";
			this.lblVisG.AutoSize = true;
			this.lblVisG.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisG.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisG.Location = new System.Drawing.Point(411, 8));
			this.lblVisG.Name = "lblVisG";
			this.lblVisG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisG.Size = new System.Drawing.Size(15, 13));
			this.lblVisG.TabIndex = 27;
			this.lblVisG.Text = "G";
			this.SystemFactor_label.AutoSize = true;
			this.SystemFactor_label.BackColor = System.Drawing.SystemColors.Control;
			this.SystemFactor_label.Cursor = System.Windows.Forms.Cursors.Default;
			this.SystemFactor_label.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.SystemFactor_label.Location = new System.Drawing.Point(451, 177));
			this.SystemFactor_label.Name = "SystemFactor_label";
			this.SystemFactor_label.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.SystemFactor_label.Size = new System.Drawing.Size(71, 13));
			this.SystemFactor_label.TabIndex = 64;
			this.SystemFactor_label.Text = "System factor";
			this.lblSection.BackColor = System.Drawing.SystemColors.Control;
			this.lblSection.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblSection.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSection.Location = new System.Drawing.Point(2, 5));
			this.lblSection.Name = "lblSection";
			this.lblSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSection.Size = new System.Drawing.Size(31, 15));
			this.lblSection.TabIndex = 44;
			this.lblSection.Text = "Sec.";
			this.lblSection.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.txtSection.BackColor = System.Drawing.SystemColors.Control;
			this.txtSection.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.txtSection.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSection.Location = new System.Drawing.Point(2, 21));
			this.txtSection.Name = "txtSection";
			this.txtSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSection.Size = new System.Drawing.Size(31, 15));
			this.txtSection.TabIndex = 43;
			this.txtSection.Text = "1";
			this.txtSection.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label2.AutoSize = true;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label2.Location = new System.Drawing.Point(16, 177));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(28, 13));
			this.Label2.TabIndex = 42;
			this.Label2.Text = "Text";
			point2 = (this.MainMenu1.Location = new System.Drawing.Point(0, 0));
			this.MainMenu1.Name = "MainMenu1";
			size2 = (this.MainMenu1.Size = new System.Drawing.Size(200, 24));
			this.MainMenu1.TabIndex = 0;
			this.mnuGeometryPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuGeometryPopupNew, this.mnuGeometryPopupRename });
			this.mnuGeometryPopup.Name = "mnuGeometryPopup";
			size2 = (this.mnuGeometryPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuGeometryPopup.Text = "GeometryPopup";
			this.mnuGeometryPopupNew.Name = "mnuGeometryPopupNew";
			size2 = (this.mnuGeometryPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupNew.Text = "&New (copy)";
			this.mnuGeometryPopupRename.Name = "mnuGeometryPopupRename";
			size2 = (this.mnuGeometryPopupRename.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupRename.Text = "&Rename";
			this.mnuFluidPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuFluidPopupNew, this.mnuFluidPopupRename });
			this.mnuFluidPopup.Name = "mnuFluidPopup";
			size2 = (this.mnuFluidPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuFluidPopup.Text = "FluidPopup";
			this.mnuFluidPopupNew.Name = "mnuFluidPopupNew";
			size2 = (this.mnuFluidPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuFluidPopupNew.Text = "&New (copy)";
			this.mnuFluidPopupRename.Name = "mnuFluidPopupRename";
			size2 = (this.mnuFluidPopupRename.Size = new System.Drawing.Size(129, 22));
			this.mnuFluidPopupRename.Text = "&Rename";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.picMixed);
			this.Controls.Add(this.cmdMakeMixed);
			this.Controls.Add(this.txtSystemFactor);
			this.Controls.Add(this.fraPackingResults);
			this.Controls.Add(this.cmdSwitch);
			this.Controls.Add(this.cmdGeomDetails);
			this.Controls.Add(this.txtSectionRemark);
			this.Controls.Add(this.chkSupply);
			this.Controls.Add(this.fraPacking);
			this.Controls.Add(this.fraFlows);
			this.Controls.Add(this.SystemFactor_label);
			this.Controls.Add(this.lblSection);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.txtSection);
			this.Name = "SulcolPacking";
			size2 = (this.Size = new System.Drawing.Size(775, 204));
			((System.ComponentModel.ISupportInitialize)this.picMixed).EndInit();
			this.mnuCalculateVaporDensity.ResumeLayout(false);
			this.fraPackingResults.ResumeLayout(false);
			this.fraPackingResults.PerformLayout();
			this.fraPacking.ResumeLayout(false);
			this.fraPacking.PerformLayout();
			this.pnlNTS.ResumeLayout(false);
			this.pnlNTS.PerformLayout();
			this.fraFlows.ResumeLayout(false);
			this.fraFlows.PerformLayout();
			this.mnuGeometryPopup.ResumeLayout(false);
			this.mnuFluidPopup.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public SulcolPacking()
		{
			base.Disposed += SulcolPacking_Disposed;
			base.Enter += SulcolPacking_Enter;
			base.Leave += SulcolPacking_Leave;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			InitControl();
			mInitializing = false;
		}

		private void cboFluidNames_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (mInitializing)
						{
							goto end_IL_0000;
						}
						goto IL_000f;
					case 290:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000f;
								case 6:
								case 7:
									goto IL_001e;
								case 8:
									goto IL_004d;
								case 9:
								case 10:
									goto IL_005c;
								case 11:
									goto end_IL_0000_3;
								case 13:
									num = 13;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",SulcolPacking.cboFluidNames_Click", Information.Err().Description);
									goto case 14;
								case 14:
									num = 14;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 5:
								case 12:
								case 15:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_005c:
						num = 10;
						InitFluidGuiValues();
						break;
						IL_000f:
						num = 4;
						if (IgnoreEvents)
						{
							goto end_IL_0000;
						}
						goto IL_001e;
						IL_001e:
						num = 7;
						if (!mdlSulcolGlobals.gProject.SectionController.SetFluidData(mSection, Support.GetItemString(cboFluidNames, cboFluidNames.SelectedIndex)))
						{
							goto IL_004d;
						}
						goto IL_005c;
						IL_004d:
						num = 8;
						Interaction.MsgBox("Can not set fluid data.");
						goto IL_005c;
						end_IL_0000_3:
						break;
					}
					num = 11;
					FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, mSection.fluidData);
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 290;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void cboGeomNames_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (mInitializing)
						{
							goto end_IL_0000;
						}
						goto IL_000f;
					case 290:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000f;
								case 6:
								case 7:
									goto IL_001e;
								case 8:
									goto IL_004d;
								case 9:
								case 10:
									goto IL_005c;
								case 11:
									goto end_IL_0000_3;
								case 13:
									num = 13;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",SulcolPacking.cboGeomNames_Click", Information.Err().Description);
									goto case 14;
								case 14:
									num = 14;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 5:
								case 12:
								case 15:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_005c:
						num = 10;
						InitGeometryGuiValues();
						break;
						IL_000f:
						num = 4;
						if (IgnoreEvents)
						{
							goto end_IL_0000;
						}
						goto IL_001e;
						IL_001e:
						num = 7;
						if (!mdlSulcolGlobals.gProject.SectionController.SetGeometryData(mSection, Support.GetItemString(cboGeomNames, cboGeomNames.SelectedIndex)))
						{
							goto IL_004d;
						}
						goto IL_005c;
						IL_004d:
						num = 8;
						Interaction.MsgBox("Can not set geometry data.");
						goto IL_005c;
						end_IL_0000_3:
						break;
					}
					num = 11;
					FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, mSection.GeometryData);
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 290;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void FillGeomCombo()
		{
			bool ignoreEvents = IgnoreEvents;
			if (_0024STATIC_0024FillGeomCombo_00242001_0024inProc)
			{
				return;
			}
			_0024STATIC_0024FillGeomCombo_00242001_0024inProc = true;
			IgnoreEvents = true;
			cboGeomNames.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.PackingGeometries.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPackingGeometry cPackingGeometry = (CPackingGeometry)enumerator.Current;
					cboGeomNames.Items.Add(cPackingGeometry.GeometryName);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cboGeomNames.Text = mSection.GeometryData.GeometryName;
			mdlSupport.AdjustComboWidth(FormAccess.FormColConfigurator(), cboGeomNames);
			IgnoreEvents = ignoreEvents;
			_0024STATIC_0024FillGeomCombo_00242001_0024inProc = false;
		}

		public void RefreshGeometryName()
		{
			if (Operators.CompareString(cboGeomNames.Text, mSection.GeometryData.GeometryName, TextCompare: false) != 0)
			{
				FillGeomCombo();
			}
		}

		void ISulcolControl.RefreshGeometryName()
		{
			//ILSpy generated this explicit interface implementation from .override directive in RefreshGeometryName
			this.RefreshGeometryName();
		}

		public void HandleNtsVisibility()
		{
			pnlNTS.Visible = !mNoNts.RawValue;
		}

		private void FillFluidCombo()
		{
			bool ignoreEvents = IgnoreEvents;
			if (_0024STATIC_0024FillFluidCombo_00242001_0024inProc)
			{
				return;
			}
			_0024STATIC_0024FillFluidCombo_00242001_0024inProc = true;
			IgnoreEvents = true;
			cboFluidNames.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.PackingFluids.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidData cFluidData = (CFluidData)enumerator.Current;
					cboFluidNames.Items.Add(cFluidData.FluidName.ValueAsString);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cboFluidNames.Text = mSection.fluidData.FluidName.ValueAsString;
			mdlSupport.AdjustComboWidth(FormAccess.FormColConfigurator(), cboFluidNames);
			IgnoreEvents = ignoreEvents;
			cboFluidNames.Text = mSection.fluidData.FluidName.ValueAsString;
			_0024STATIC_0024FillFluidCombo_00242001_0024inProc = false;
		}

		private void cmdGeomDetails_Click(object eventSender, EventArgs eventArgs)
		{
			frmPackingGeomDetails frmPackingGeomDetails = FormAccess.FormPackingGeomDetails();
			frmPackingGeomDetails.section = mSection;
			frmPackingGeomDetails.Show();
			frmPackingGeomDetails.BringToFront();
			frmPackingGeomDetails.WindowState = FormWindowState.Normal;
		}

		private void cmdMakeMixed_Click(object eventSender, EventArgs eventArgs)
		{
			if (mSection.PrevSection.SectionType != CSection.eSectionType.stPacking)
			{
				Interaction.MsgBox("You can only make a section mixed if the previous section is a packing!", MsgBoxStyle.Information, "Make mixed not possible");
			}
			else if (!mSection.Mixed.RawValue)
			{
				if (mSection.PrevSection.PackingGeometryData.Diameter.SI != mSection.PackingGeometryData.Diameter.SI)
				{
					Interaction.MsgBox("Make mixed is only possible for packings with the same diameter.\r\nPease change ether the diameter of this packing or the one of the previous.", MsgBoxStyle.Critical, "Make mixed not possible.");
				}
				else
				{
					mSection.MakeMixed();
				}
			}
			else
			{
				mSection.Mixed.RawValue = false;
			}
		}

		private void cmdPackingFluidPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuFluidPopup;
			Button control = cmdPackingFluidPopup;
			Point position = new Point(cmdPackingFluidPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void cmdPackingGeometryPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuGeometryPopup;
			Button control = cmdPackingGeometryPopup;
			Point position = new Point(cmdPackingGeometryPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void cmdSwitch_Click(object eventSender, EventArgs eventArgs)
		{
			CFormsFactory.Instance.Remove("frmPackingGeomDetails");
			CFormsFactory.Instance.Remove("frmTrayGeomDetails");
			CFormsFactory.Instance.Remove("frmExportRTF");
			string sectionId = mSection.SectionId;
			short indexOfKey = MyParent.GetIndexOfKey(sectionId);
			FormAccess.FormColConfigurator().Switch((CSection)mdlSulcolGlobals.gProject.SectionController.sections[sectionId]);
			MyParent.SetCurrentControl((UserControl)MyParent[indexOfKey]);
		}

		private void fraFlows_Click()
		{
			Focus();
		}

		private void fraPacking_Click()
		{
			Focus();
		}

		private void fraPackingResults_Click()
		{
			Focus();
		}

		private void mNTSMHETPProperty_Changed()
		{
			InitNTSMHETP();
		}

		private void InitNTSMHETP()
		{
			if (Operators.CompareString(mNTSMHETPProperty.Value, "optHETP", TextCompare: false) == 0)
			{
				lblNTSMHETP.Text = "HETP [...]";
				mNTSMGui.Init(mSection.PackingGeometryData.HETP, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblNTSM).ConnectUnitTypeLabel(lblNTSMHETP);
			}
			else
			{
				lblNTSMHETP.Text = "NTSM req";
				mNTSMGui.Init(mSection.PackingGeometryData.NTSMReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblNTSM);
			}
		}

		public void mnuFluidPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewFluidData(mSection);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, mSection.fluidData);
		}

		public void mnuFluidPopupRename_Click(object eventSender, EventArgs eventArgs)
		{
			string text = cboFluidNames.Text;
			string text2 = Strings.Left(Interaction.InputBox("Please enter a new fluid name", "Change fluid name", text), 20);
			if ((Strings.StrComp(text, text2, CompareMethod.Text) != 0) & (Strings.Len(text2) > 0))
			{
				mSection.fluidData.FluidName.RawValue = text2;
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, mSection.fluidData);
			}
		}

		public void mnuGeometryPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewGeometryData(mSection);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
		}

		public void mnuGeometryPopupRename_Click(object eventSender, EventArgs eventArgs)
		{
			string text = cboGeomNames.Text;
			string text2 = Strings.Left(Interaction.InputBox("Please enter a new geometry name", "Change geometry name", text), 20);
			if ((Strings.StrComp(text, text2, CompareMethod.Text) != 0) & (Strings.Len(text2) > 0))
			{
				mSection.GeometryData.GeometryName = text2;
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
			}
		}

		private void HandleDragDropEvent(DragEventArgs e, CSection.eAlignment aAlignment)
		{
			if (!Conversions.ToBoolean(Operators.AndObject(mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard != null, Operators.CompareObjectEqual(e.Data.GetData(DataFormats.StringFormat), "SultechPro2FluidElementDragDrop", TextCompare: false))) || !(mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard is CPro2FluidElements))
			{
				return;
			}
			CFluidElement cFluidElement = mSection.fluidData.get_Alignment(aAlignment);
			switch (aAlignment)
			{
			case CSection.eAlignment.eaTop:
				if (mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT != null)
				{
					cFluidElement.EtaG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.EtaG.US;
					cFluidElement.EtaL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.EtaL.US;
					cFluidElement.FlowG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.FlowG.US;
					cFluidElement.FlowL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.FlowL.US;
					cFluidElement.RhoG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.RhoG.US;
					cFluidElement.RhoL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.RhoL.US;
					cFluidElement.Sigma.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVFLT.Sigma.US;
				}
				break;
			case CSection.eAlignment.eaBottom:
				if (mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF != null)
				{
					cFluidElement.EtaG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.EtaG.US;
					cFluidElement.EtaL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.EtaL.US;
					cFluidElement.FlowG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.FlowG.US;
					cFluidElement.FlowL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.FlowL.US;
					cFluidElement.RhoG.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.RhoG.US;
					cFluidElement.RhoL.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.RhoL.US;
					cFluidElement.Sigma.US = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.Sigma.US;
				}
				break;
			}
			DoCalculation();
			cFluidElement = null;
		}

		private void HandleDragOverEvent(DragEventArgs e)
		{
			if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(e.Data.GetData(DataFormats.StringFormat), "SultechPro2FluidElementDragDrop", TextCompare: false))))
			{
				e.Effect = DragDropEffects.None;
			}
			else
			{
				e.Effect = e.AllowedEffect;
			}
		}

		private void topFluidTextBox_DragDrop(object sender, DragEventArgs e)
		{
			HandleDragDropEvent(e, CSection.eAlignment.eaTop);
		}

		private void bottomFluidTextBox_DragDrop(object sender, DragEventArgs e)
		{
			HandleDragDropEvent(e, CSection.eAlignment.eaBottom);
		}

		private void fluidTextBox_DragOver(object sender, DragEventArgs e)
		{
			HandleDragOverEvent(e);
		}

		private void textBox_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void DoCalculation()
		{
			if (ValidateInput())
			{
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, mSection.fluidData);
			}
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mFlowGTopGui = new CGUIValue();
			mFlowGBottomGui = new CGUIValue();
			mFlowLTopGui = new CGUIValue();
			mFlowLBottomGui = new CGUIValue();
			mRhoGTopGui = new CGUIValue();
			mRhoGBottomGui = new CGUIValue();
			mRhoLTopGui = new CGUIValue();
			mRhoLBottomGui = new CGUIValue();
			mSigmaTopGui = new CGUIValue();
			mSigmaBottomGui = new CGUIValue();
			mEtaGTopGui = new CGUIValue();
			mEtaGBottomGui = new CGUIValue();
			mEtaLTopGui = new CGUIValue();
			mEtaLBottomGui = new CGUIValue();
			mIsSupplyGui = new CBoolGuiValue();
			mMixedGui = new CBoolGuiValue();
			mSectionRemarkGui = new CStringGuiValue();
			mSystemFactorGui = new CGUIValue();
			mDiameterGui = new CGUIValue();
			mPackingTypeGui = new CStringGuiValue();
			mHeightGui = new CGUIValue();
			mNTSGui = new CGUIValue();
			mNTSMGui = new CGUIValue();
			mCapacityTopGui = new CGUIValue();
			mCapacityBottomGui = new CGUIValue();
			mFFactorTopGui = new CGUIValue();
			mFFactorBottomGui = new CGUIValue();
			mLiquidLoadTopGui = new CGUIValue();
			mLiquidLoadBottomGui = new CGUIValue();
			mPressureDropTopGui = new CGUIValue();
			mPressureDropBottomGui = new CGUIValue();
			mAverageHoldupGui = new CGUIValue();
			mPressureDropGui = new CGUIValue();
			mWeightGui = new CGUIValue();
			CSection cSection = mSection;
			InitFluidGuiValues();
			mIsSupplyGui.Init(cSection.IsSupply).ConnectCheckBox(chkSupply);
			mMixedGui.Init(cSection.Mixed).ConnectPictureBox(picMixed);
			mWeightGui.Init(cSection.CalculatedResult.Weight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblWeight).ConnectUnitTypeLabel(lblWeightUnit);
			mSectionRemarkGui.Init(mSection.sectionRemark, mErrorHandler).ConnectTextBox(txtSectionRemark);
			InitGeometryGuiValues();
			cSection = null;
			CResultCasePacking cResultCasePacking = mSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign);
			mCapacityTopGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).Capacity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblCapacityTop, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblCapacityUnit);
			mCapacityBottomGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaBottom).Capacity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblCapacityBottom, aUserCanChange: false, aShowErrorProvider: false);
			mFFactorTopGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).FFactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblFFactorTop, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblFFactorUnit);
			mFFactorBottomGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaBottom).FFactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblFFactorBottom, aUserCanChange: false, aShowErrorProvider: false);
			mLiquidLoadTopGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblLiquidLoadTop, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblLiquidLoadUnit);
			mLiquidLoadBottomGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblLiquidLoadBottom, aUserCanChange: false, aShowErrorProvider: false);
			mPressureDropTopGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).PressureDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblPressureDropTop, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblPressureDropUnit);
			mPressureDropBottomGui.Init(cResultCasePacking.get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblPressureDropBottom, aUserCanChange: false, aShowErrorProvider: false);
			mAverageHoldupGui.Init(cResultCasePacking.AverageHoldup, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblAverageHoldup, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblAvarageHoldupUnit);
			mPressureDropGui.Init(cResultCasePacking.PressureDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblPressureDrop, aUserCanChange: false, aShowErrorProvider: false).ConnectUnitTypeLabel(lblDpUnit);
			cResultCasePacking = null;
		}

		private void InitGeometryGuiValues()
		{
			CPackingGeometry packingGeometryData = mSection.PackingGeometryData;
			mDiameterGui.Init(packingGeometryData.Diameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDiameter).ConnectUnitTypeLabel(lblDiamUnit);
			mPackingTypeGui.Init(packingGeometryData.PackingType, mErrorHandler).ConnectLabel(lblPackingType);
			mHeightGui.Init(packingGeometryData.height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblHeight).ConnectUnitTypeLabel(lblHeightUnit);
			mNTSGui.Init(packingGeometryData.NTSReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblNTS);
			InitNTSMHETP();
			packingGeometryData = null;
		}

		private void InitFluidGuiValues()
		{
			CSection cSection = mSection;
			mFlowGTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowGTop, textBox_Leave).ConnectUnitTypeLabel(lblFlowUnit);
			mFlowGBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowGBottom, textBox_Leave);
			mFlowLTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowLTop, textBox_Leave);
			mFlowLBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowLBottom, textBox_Leave);
			mRhoGTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoGTop, textBox_Leave).ConnectUnitTypeLabel(lblRhoUnit);
			mRhoGBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoGBottom, textBox_Leave);
			mRhoLTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoLTop, textBox_Leave);
			mRhoLBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoLBottom, textBox_Leave);
			mSigmaTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSigmaTop, textBox_Leave).ConnectUnitTypeLabel(lblSigmaUnit);
			mSigmaBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSigmaBottom, textBox_Leave);
			mEtaLTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaLTop, textBox_Leave);
			mEtaLBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaLBottom, textBox_Leave);
			mEtaGTopGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaGTop, textBox_Leave).ConnectUnitTypeLabel(lblEtaUnit);
			mEtaGBottomGui.Init(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaGBottom, textBox_Leave);
			mSystemFactorGui.Init(cSection.fluidData.Systemfactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSystemFactor, textBox_Leave);
			cSection = null;
		}

		private bool ValidateInput()
		{
			bool result = default(bool);
			if (mSection != null)
			{
				result = true;
				ResetErrors();
				CFluidData fluidData = mSection.fluidData;
				if (fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.US == 0.0)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ErrorMessage = "RhoG must be > 0!";
					result = false;
				}
				if (fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.US == 0.0)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ErrorMessage = "RhoG must be > 0!";
					result = false;
				}
				if (fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.US == 0.0)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ErrorMessage = "RhoL must be > 0!";
					result = false;
				}
				if (fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.US == 0.0)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ErrorMessage = "RhoL must be > 0!";
					result = false;
				}
				if (fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.US >= fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.US)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ErrorMessage = "RhoG should be smaller than RhoL.";
					fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.ErrorMessage = "RhoG should be smaller than RhoL.";
					result = false;
				}
				if (fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.US >= fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.US)
				{
					fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.ErrorMessage = "RhoG should be smaller than RhoL.";
					fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.ErrorMessage = "RhoG should be smaller than RhoL.";
					result = false;
				}
				fluidData = null;
			}
			return result;
		}

		private void ResetErrors()
		{
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetErrors(new Control[24]
				{
					txtFlowGTop, txtFlowGBottom, txtFlowLTop, txtFlowLBottom, txtRhoGTop, txtRhoGBottom, txtRhoLTop, txtRhoLBottom, txtSigmaTop, txtSigmaBottom,
					txtEtaGTop, txtEtaGBottom, txtEtaLTop, txtEtaLBottom, lblCapacityTop, lblCapacityBottom, lblFFactorTop, lblFFactorBottom, lblLiquidLoadTop, lblLiquidLoadBottom,
					lblPressureDropTop, lblPressureDropBottom, lblAverageHoldup, lblPressureDrop
				});
			}
		}

		private void txtRhoG_MouseDown(object eventSender, MouseEventArgs eventArgs)
		{
			if (((uint)eventArgs.Button | 0xFFFFFFFFu) != 0)
			{
				FormAccess.FormCalculateVaporDensity().ResultTextBox = eventSender as TextBox;
			}
		}

		private void SulcolPacking_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
			txtEtaGBottom = null;
			txtEtaGTop = null;
			txtEtaLBottom = null;
			txtEtaLTop = null;
			txtFlowGBottom = null;
			txtFlowGTop = null;
			txtFlowLBottom = null;
			txtFlowLTop = null;
			txtRhoGBottom = null;
			txtRhoGTop = null;
			txtRhoLBottom = null;
			txtRhoLTop = null;
			txtSigmaBottom = null;
			txtSigmaTop = null;
		}

		private void SulcolPacking_Enter(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.Modified = true;
			if (MyParent != null)
			{
				MyParent.SetCurrentControl(this);
			}
			lblSection.BackColor = Color.Yellow;
			txtSection.BackColor = Color.Yellow;
		}

		private void SulcolPacking_Leave(object eventSender, EventArgs eventArgs)
		{
			lblSection.BackColor = ColorTranslator.FromOle(-2147483633);
			txtSection.BackColor = ColorTranslator.FromOle(-2147483633);
		}

		private void InitControl()
		{
			chkSupply.Visible = false;
			lblWeight.Visible = false;
			lblWeightUnit.Visible = false;
			cmdMakeMixed.Visible = false;
			mNTSMHETPProperty = mdlSulcolGlobals.Properties.get_Prop("NTSMHETP");
			mNoNts = mdlSulcolGlobals.gProject.Info.NoNTS_HETP;
			HandleNtsVisibility();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void UserControl_Show()
		{
			RefreshData();
		}

		public void RefreshData()
		{
			FillGeomCombo();
			FillFluidCombo();
		}

		void ISulcolControl.RefreshData()
		{
			//ILSpy generated this explicit interface implementation from .override directive in RefreshData
			this.RefreshData();
		}

		public void DoDisposing()
		{
			base.Enabled = false;
			DisposeGuiValues();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			mSection = null;
			mNTSMHETPProperty = null;
			mNoNts = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mFlowGTopGui);
			mFlowGTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowGBottomGui);
			mFlowGBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowLTopGui);
			mFlowLTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowLBottomGui);
			mFlowLBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoGTopGui);
			mRhoGTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoGBottomGui);
			mRhoGBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoLTopGui);
			mRhoLTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoLBottomGui);
			mRhoLBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mSigmaTopGui);
			mSigmaTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mSigmaBottomGui);
			mSigmaBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaGTopGui);
			mEtaGTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaGBottomGui);
			mEtaGBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaLTopGui);
			mEtaLTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaLBottomGui);
			mEtaLBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mIsSupplyGui);
			mIsSupplyGui = null;
			ClassExtensions.DisposeIfNotNothing(mMixedGui);
			mMixedGui = null;
			ClassExtensions.DisposeIfNotNothing(mSectionRemarkGui);
			mSectionRemarkGui = null;
			ClassExtensions.DisposeIfNotNothing(mSystemFactorGui);
			mSystemFactorGui = null;
			ClassExtensions.DisposeIfNotNothing(mDiameterGui);
			mDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mPackingTypeGui);
			mPackingTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightGui);
			mHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mNTSGui);
			mNTSGui = null;
			ClassExtensions.DisposeIfNotNothing(mNTSMGui);
			mNTSMGui = null;
			ClassExtensions.DisposeIfNotNothing(mCapacityTopGui);
			mCapacityTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mCapacityBottomGui);
			mCapacityBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mFFactorTopGui);
			mFFactorTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mFFactorBottomGui);
			mFFactorBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidLoadTopGui);
			mLiquidLoadTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidLoadBottomGui);
			mLiquidLoadBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mPressureDropTopGui);
			mPressureDropTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mPressureDropBottomGui);
			mPressureDropBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mAverageHoldupGui);
			mAverageHoldupGui = null;
			ClassExtensions.DisposeIfNotNothing(mPressureDropGui);
			mPressureDropGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeightGui);
			mWeightGui = null;
		}

		private void itmCalculateVaporDensity_Click(object sender, EventArgs e)
		{
			frmCalculateVaporDensity frmCalculateVaporDensity = FormAccess.FormCalculateVaporDensity();
			if (sender is TextBox)
			{
				frmCalculateVaporDensity.ResultTextBox = (TextBox)sender;
			}
			frmCalculateVaporDensity.Show();
			frmCalculateVaporDensity.BringToFront();
		}

		private void mNoNts_Changed(object aSender, EventArgs aArgs)
		{
			HandleNtsVisibility();
		}
	}
}
