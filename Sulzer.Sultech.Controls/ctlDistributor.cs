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
	public class ctlDistributor : UserControl
	{
		public delegate void CalculationDoneEventHandler(object Sender, EventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("ctrlBlend")]
		private ctrlBlend _ctrlBlend;

		[AccessedThroughProperty("chkHasMixingSystem")]
		private CheckBox _chkHasMixingSystem;

		[AccessedThroughProperty("chkIsFoamingSystem")]
		private CheckBox _chkIsFoamingSystem;

		[AccessedThroughProperty("txtFreeArea")]
		private TextBox _txtFreeArea;

		[AccessedThroughProperty("cboDesign")]
		private ComboBox _cboDesign;

		[AccessedThroughProperty("cmdOk_2")]
		private Button _cmdOk_2;

		[AccessedThroughProperty("lblFreeArea")]
		private Label _lblFreeArea;

		[AccessedThroughProperty("lblDesign")]
		private Label _lblDesign;

		[AccessedThroughProperty("fraVS")]
		private GroupBox _fraVS;

		[AccessedThroughProperty("cboOverlap")]
		private ComboBox _cboOverlap;

		[AccessedThroughProperty("cboNozzleType")]
		private ComboBox _cboNozzleType;

		[AccessedThroughProperty("txtHeightOverPacking")]
		private TextBox _txtHeightOverPacking;

		[AccessedThroughProperty("cmdOk_1")]
		private Button _cmdOk_1;

		[AccessedThroughProperty("lblHeightOverPacking")]
		private Label _lblHeightOverPacking;

		[AccessedThroughProperty("lblOverlap")]
		private Label _lblOverlap;

		[AccessedThroughProperty("lblNozzleType")]
		private Label _lblNozzleType;

		[AccessedThroughProperty("fraVR")]
		private GroupBox _fraVR;

		[AccessedThroughProperty("HeightsImageList")]
		private ImageList _HeightsImageList;

		[AccessedThroughProperty("cmdOk_0")]
		private Button _cmdOk_0;

		[AccessedThroughProperty("txtHeight1")]
		private TextBox _txtHeight1;

		[AccessedThroughProperty("txtHeight2")]
		private TextBox _txtHeight2;

		[AccessedThroughProperty("imgHeights")]
		private PictureBox _imgHeights;

		[AccessedThroughProperty("lblHeight1")]
		private Label _lblHeight1;

		[AccessedThroughProperty("lblHeight2")]
		private Label _lblHeight2;

		[AccessedThroughProperty("fraHeights")]
		private GroupBox _fraHeights;

		[AccessedThroughProperty("cmdDistributorType")]
		private Button _cmdDistributorType;

		[AccessedThroughProperty("chkFalseDC")]
		private CheckBox _chkFalseDC;

		[AccessedThroughProperty("chkDesign")]
		private CheckBox _chkDesign;

		[AccessedThroughProperty("txtLmax")]
		private TextBox _txtLmax;

		[AccessedThroughProperty("txtLmin")]
		private TextBox _txtLmin;

		[AccessedThroughProperty("cboInternalType")]
		private ComboBox _cboInternalType;

		[AccessedThroughProperty("cboDripPointDensity")]
		private ComboBox _cboDripPointDensity;

		[AccessedThroughProperty("cboQuality")]
		private ComboBox _cboQuality;

		[AccessedThroughProperty("cboMaterial")]
		private ComboBox _cboMaterial;

		[AccessedThroughProperty("txtLSL")]
		private TextBox _txtLSL;

		[AccessedThroughProperty("chkSupply")]
		private CheckBox _chkSupply;

		[AccessedThroughProperty("txtNoOfMC")]
		private TextBox _txtNoOfMC;

		[AccessedThroughProperty("chkFouling")]
		private CheckBox _chkFouling;

		[AccessedThroughProperty("lblNozzleDiameter")]
		private Label _lblNozzleDiameter;

		[AccessedThroughProperty("lblNozzleDiam")]
		private Label _lblNozzleDiam;

		[AccessedThroughProperty("lblLmaxAbs")]
		private Label _lblLmaxAbs;

		[AccessedThroughProperty("txtLmaxAbs")]
		private Label _txtLmaxAbs;

		[AccessedThroughProperty("lblLminAbs")]
		private Label _lblLminAbs;

		[AccessedThroughProperty("txtLminAbs")]
		private Label _txtLminAbs;

		[AccessedThroughProperty("lblLmax")]
		private Label _lblLmax;

		[AccessedThroughProperty("txtBeamType")]
		private Label _txtBeamType;

		[AccessedThroughProperty("txtHeight")]
		private Label _txtHeight;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblDripPointDensity")]
		private Label _lblDripPointDensity;

		[AccessedThroughProperty("LabelType")]
		private Label _LabelType;

		[AccessedThroughProperty("LabelMaterial")]
		private Label _LabelMaterial;

		[AccessedThroughProperty("lblQuality")]
		private Label _lblQuality;

		[AccessedThroughProperty("lblHoleDiam")]
		private Label _lblHoleDiam;

		[AccessedThroughProperty("lblNoOfMC")]
		private Label _lblNoOfMC;

		[AccessedThroughProperty("txtDHole")]
		private Label _txtDHole;

		[AccessedThroughProperty("lblWeight")]
		private Label _lblWeight;

		[AccessedThroughProperty("txtWeight")]
		private Label _txtWeight;

		[AccessedThroughProperty("lblCostFactor")]
		private Label _lblCostFactor;

		[AccessedThroughProperty("txtCostFactor")]
		private Label _txtCostFactor;

		[AccessedThroughProperty("txtDp")]
		private Label _txtDp;

		[AccessedThroughProperty("lblLSL")]
		private Label _lblLSL;

		[AccessedThroughProperty("lblDp")]
		private Label _lblDp;

		[AccessedThroughProperty("txtNoOfBeams")]
		private Label _txtNoOfBeams;

		[AccessedThroughProperty("lblBeam")]
		private Label _lblBeam;

		[AccessedThroughProperty("lblLmin")]
		private Label _lblLmin;

		[AccessedThroughProperty("fraDistributor")]
		private GroupBox _fraDistributor;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		private Dictionary<string, string> mDistributorDictionary;

		[AccessedThroughProperty("mTypeGui")]
		private CStringGuiValue _mTypeGui;

		private CStringGuiValue mMaterialGui;

		private CStringGuiValue mQualityGui;

		private CGUIValue mDripPointDensityGui;

		private CGUIValue mLslGui;

		private CIntegerGuiValue mNoOfMCGui;

		private CBoolGuiValue mSupplyGui;

		private CBoolGuiValue mDesignedGui;

		private CBoolGuiValue mFalseDCGUI;

		[AccessedThroughProperty("mFoulingGui")]
		private CBoolGuiValue _mFoulingGui;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		private CStringGuiValue mDesignGui;

		private CGUIValue mFreeAreaGui;

		private CBoolGuiValue mIsFoamingSystemGui;

		private CBoolGuiValue mHasMixingSystemGui;

		private CGUIValue mHeightOverPackingGui;

		private CGUIValue mOverlapGui;

		private CGUIValue mNozzleType;

		private CGUIValue mHeight1Gui;

		private CGUIValue mHeight2Gui;

		private CGUIValue mLminGui;

		private CGUIValue mLmaxGui;

		private CGUIValue mLminAbsGui;

		private CGUIValue mLmaxAbsGui;

		private CGUIValue mHeightGui;

		private CGUIValue mWeightGui;

		private CGUIValue mHoleDiamGui;

		private CGUIValue mDpGui;

		private CGUIValue mConstFactorGui;

		private CIntegerGuiValue mNumberOfBeamsGui;

		private CStringGuiValue mBeamTypeGui;

		[AccessedThroughProperty("mNozzleDiameterGui")]
		private CGUIValue _mNozzleDiameterGui;

		private CStringGuiValue mLiquidFeedTypeGui;

		private IErrorHandlerStrategy mErrorHandler;

		private CSection mSection;

		private InternalBase mInternal;

		private _IInternalResult mInternalResult;

		private CDistributor mDistributor;

		private CDistributorResult mDirstributorResult;

		private CFeedLiquid mFeedLiquid;

		[AccessedThroughProperty("mMaterialProvider")]
		private CMaterialProvider _mMaterialProvider;

		[AccessedThroughProperty("mClearanceLengthSide")]
		private CValue _mClearanceLengthSide;

		[AccessedThroughProperty("mClearanceLengthCenter")]
		private CValue _mClearanceLengthCenter;

		[AccessedThroughProperty("mClearanceLengthOffCenterInbord")]
		private CValue _mClearanceLengthOffCenterInbord;

		[AccessedThroughProperty("mClearanceLengthOffcenterOutboard")]
		private CValue _mClearanceLengthOffcenterOutboard;

		private CalculationDoneEventHandler CalculationDoneEvent;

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

		internal virtual CheckBox chkHasMixingSystem
		{
			get
			{
				return _chkHasMixingSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkHasMixingSystem = value;
			}
		}

		internal virtual CheckBox chkIsFoamingSystem
		{
			get
			{
				return _chkIsFoamingSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkIsFoamingSystem = value;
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

		internal virtual ComboBox cboDesign
		{
			get
			{
				return _cboDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboDesign = value;
			}
		}

		internal virtual Button cmdOk_2
		{
			get
			{
				return _cmdOk_2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk_2 != null)
				{
					_cmdOk_2.Click -= value2;
				}
				_cmdOk_2 = value;
				if (_cmdOk_2 != null)
				{
					_cmdOk_2.Click += value2;
				}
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

		internal virtual Label lblDesign
		{
			get
			{
				return _lblDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDesign = value;
			}
		}

		internal virtual GroupBox fraVS
		{
			get
			{
				return _fraVS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraVS = value;
			}
		}

		internal virtual ComboBox cboOverlap
		{
			get
			{
				return _cboOverlap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboOverlap = value;
			}
		}

		internal virtual ComboBox cboNozzleType
		{
			get
			{
				return _cboNozzleType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboNozzleType = value;
			}
		}

		internal virtual TextBox txtHeightOverPacking
		{
			get
			{
				return _txtHeightOverPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtHeightOverPacking = value;
			}
		}

		internal virtual Button cmdOk_1
		{
			get
			{
				return _cmdOk_1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk_1 != null)
				{
					_cmdOk_1.Click -= value2;
				}
				_cmdOk_1 = value;
				if (_cmdOk_1 != null)
				{
					_cmdOk_1.Click += value2;
				}
			}
		}

		internal virtual Label lblHeightOverPacking
		{
			get
			{
				return _lblHeightOverPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeightOverPacking = value;
			}
		}

		internal virtual Label lblOverlap
		{
			get
			{
				return _lblOverlap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOverlap = value;
			}
		}

		internal virtual Label lblNozzleType
		{
			get
			{
				return _lblNozzleType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNozzleType = value;
			}
		}

		internal virtual GroupBox fraVR
		{
			get
			{
				return _fraVR;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraVR = value;
			}
		}

		internal virtual ImageList HeightsImageList
		{
			get
			{
				return _HeightsImageList;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_HeightsImageList = value;
			}
		}

		internal virtual Button cmdOk_0
		{
			get
			{
				return _cmdOk_0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk_0 != null)
				{
					_cmdOk_0.Click -= value2;
				}
				_cmdOk_0 = value;
				if (_cmdOk_0 != null)
				{
					_cmdOk_0.Click += value2;
				}
			}
		}

		internal virtual TextBox txtHeight1
		{
			get
			{
				return _txtHeight1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtHeight1 = value;
			}
		}

		internal virtual TextBox txtHeight2
		{
			get
			{
				return _txtHeight2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtHeight2 = value;
			}
		}

		internal virtual PictureBox imgHeights
		{
			get
			{
				return _imgHeights;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgHeights = value;
			}
		}

		internal virtual Label lblHeight1
		{
			get
			{
				return _lblHeight1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeight1 = value;
			}
		}

		internal virtual Label lblHeight2
		{
			get
			{
				return _lblHeight2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeight2 = value;
			}
		}

		internal virtual GroupBox fraHeights
		{
			get
			{
				return _fraHeights;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraHeights = value;
			}
		}

		internal virtual Button cmdDistributorType
		{
			get
			{
				return _cmdDistributorType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDistributorType_Click;
				if (_cmdDistributorType != null)
				{
					_cmdDistributorType.Click -= value2;
				}
				_cmdDistributorType = value;
				if (_cmdDistributorType != null)
				{
					_cmdDistributorType.Click += value2;
				}
			}
		}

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

		internal virtual CheckBox chkDesign
		{
			get
			{
				return _chkDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkDesign = value;
			}
		}

		internal virtual TextBox txtLmax
		{
			get
			{
				return _txtLmax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLmax = value;
			}
		}

		internal virtual TextBox txtLmin
		{
			get
			{
				return _txtLmin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLmin = value;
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

		internal virtual ComboBox cboDripPointDensity
		{
			get
			{
				return _cboDripPointDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboDripPointDensity = value;
			}
		}

		internal virtual ComboBox cboQuality
		{
			get
			{
				return _cboQuality;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboQuality = value;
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

		internal virtual TextBox txtLSL
		{
			get
			{
				return _txtLSL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLSL = value;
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

		internal virtual TextBox txtNoOfMC
		{
			get
			{
				return _txtNoOfMC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNoOfMC = value;
			}
		}

		internal virtual CheckBox chkFouling
		{
			get
			{
				return _chkFouling;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkFouling = value;
			}
		}

		internal virtual Label lblNozzleDiameter
		{
			get
			{
				return _lblNozzleDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNozzleDiameter = value;
			}
		}

		internal virtual Label lblNozzleDiam
		{
			get
			{
				return _lblNozzleDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNozzleDiam = value;
			}
		}

		internal virtual Label lblLmaxAbs
		{
			get
			{
				return _lblLmaxAbs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLmaxAbs = value;
			}
		}

		internal virtual Label txtLmaxAbs
		{
			get
			{
				return _txtLmaxAbs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLmaxAbs = value;
			}
		}

		internal virtual Label lblLminAbs
		{
			get
			{
				return _lblLminAbs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLminAbs = value;
			}
		}

		internal virtual Label txtLminAbs
		{
			get
			{
				return _txtLminAbs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLminAbs = value;
			}
		}

		internal virtual Label lblLmax
		{
			get
			{
				return _lblLmax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLmax = value;
			}
		}

		internal virtual Label txtBeamType
		{
			get
			{
				return _txtBeamType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBeamType = value;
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

		internal virtual Label lblDripPointDensity
		{
			get
			{
				return _lblDripPointDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDripPointDensity = value;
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

		internal virtual Label LabelMaterial
		{
			get
			{
				return _LabelMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelMaterial = value;
			}
		}

		internal virtual Label lblQuality
		{
			get
			{
				return _lblQuality;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblQuality = value;
			}
		}

		internal virtual Label lblHoleDiam
		{
			get
			{
				return _lblHoleDiam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHoleDiam = value;
			}
		}

		internal virtual Label lblNoOfMC
		{
			get
			{
				return _lblNoOfMC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNoOfMC = value;
			}
		}

		internal virtual Label txtDHole
		{
			get
			{
				return _txtDHole;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDHole = value;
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

		internal virtual Label lblLSL
		{
			get
			{
				return _lblLSL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLSL = value;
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

		internal virtual Label txtNoOfBeams
		{
			get
			{
				return _txtNoOfBeams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNoOfBeams = value;
			}
		}

		internal virtual Label lblBeam
		{
			get
			{
				return _lblBeam;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBeam = value;
			}
		}

		internal virtual Label lblLmin
		{
			get
			{
				return _lblLmin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLmin = value;
			}
		}

		internal virtual GroupBox fraDistributor
		{
			get
			{
				return _fraDistributor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDistributor = value;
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

		private virtual CStringGuiValue mTypeGui
		{
			get
			{
				return _mTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mTypeGui_Click;
				if (_mTypeGui != null)
				{
					_mTypeGui.Click -= obj;
				}
				_mTypeGui = value;
				if (_mTypeGui != null)
				{
					_mTypeGui.Click += obj;
				}
			}
		}

		private virtual CBoolGuiValue mFoulingGui
		{
			get
			{
				return _mFoulingGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolGuiValue.ClickEventHandler obj = mFoulingGui_Click;
				if (_mFoulingGui != null)
				{
					_mFoulingGui.Click -= obj;
				}
				_mFoulingGui = value;
				if (_mFoulingGui != null)
				{
					_mFoulingGui.Click += obj;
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

		private virtual CGUIValue mNozzleDiameterGui
		{
			get
			{
				return _mNozzleDiameterGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mNozzleDiameterGui_CalculationRequired;
				if (_mNozzleDiameterGui != null)
				{
					_mNozzleDiameterGui.CalculationRequired -= obj;
				}
				_mNozzleDiameterGui = value;
				if (_mNozzleDiameterGui != null)
				{
					_mNozzleDiameterGui.CalculationRequired += obj;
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

		public event CalculationDoneEventHandler CalculationDone
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				CalculationDoneEvent = (CalculationDoneEventHandler)Delegate.Combine(CalculationDoneEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				CalculationDoneEvent = (CalculationDoneEventHandler)Delegate.Remove(CalculationDoneEvent, value);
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

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.ctlDistributor));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdDistributorType = new System.Windows.Forms.Button();
			this.ctrlBlend = new Sulzer.Sultech.Controls.ctrlBlend();
			this.fraVS = new System.Windows.Forms.GroupBox();
			this.chkHasMixingSystem = new System.Windows.Forms.CheckBox();
			this.chkIsFoamingSystem = new System.Windows.Forms.CheckBox();
			this.txtFreeArea = new System.Windows.Forms.TextBox();
			this.cboDesign = new System.Windows.Forms.ComboBox();
			this.cmdOk_2 = new System.Windows.Forms.Button();
			this.lblFreeArea = new System.Windows.Forms.Label();
			this.lblDesign = new System.Windows.Forms.Label();
			this.fraVR = new System.Windows.Forms.GroupBox();
			this.cboOverlap = new System.Windows.Forms.ComboBox();
			this.cboNozzleType = new System.Windows.Forms.ComboBox();
			this.txtHeightOverPacking = new System.Windows.Forms.TextBox();
			this.cmdOk_1 = new System.Windows.Forms.Button();
			this.lblHeightOverPacking = new System.Windows.Forms.Label();
			this.lblOverlap = new System.Windows.Forms.Label();
			this.lblNozzleType = new System.Windows.Forms.Label();
			this.HeightsImageList = new System.Windows.Forms.ImageList(this.components);
			this.fraHeights = new System.Windows.Forms.GroupBox();
			this.cmdOk_0 = new System.Windows.Forms.Button();
			this.txtHeight1 = new System.Windows.Forms.TextBox();
			this.txtHeight2 = new System.Windows.Forms.TextBox();
			this.imgHeights = new System.Windows.Forms.PictureBox();
			this.lblHeight1 = new System.Windows.Forms.Label();
			this.lblHeight2 = new System.Windows.Forms.Label();
			this.fraDistributor = new System.Windows.Forms.GroupBox();
			this.chkFalseDC = new System.Windows.Forms.CheckBox();
			this.chkDesign = new System.Windows.Forms.CheckBox();
			this.txtLmax = new System.Windows.Forms.TextBox();
			this.txtLmin = new System.Windows.Forms.TextBox();
			this.cboInternalType = new System.Windows.Forms.ComboBox();
			this.cboDripPointDensity = new System.Windows.Forms.ComboBox();
			this.cboQuality = new System.Windows.Forms.ComboBox();
			this.cboMaterial = new System.Windows.Forms.ComboBox();
			this.txtLSL = new System.Windows.Forms.TextBox();
			this.chkSupply = new System.Windows.Forms.CheckBox();
			this.txtNoOfMC = new System.Windows.Forms.TextBox();
			this.chkFouling = new System.Windows.Forms.CheckBox();
			this.lblNozzleDiameter = new System.Windows.Forms.Label();
			this.lblNozzleDiam = new System.Windows.Forms.Label();
			this.lblLmaxAbs = new System.Windows.Forms.Label();
			this.txtLmaxAbs = new System.Windows.Forms.Label();
			this.lblLminAbs = new System.Windows.Forms.Label();
			this.txtLminAbs = new System.Windows.Forms.Label();
			this.lblLmax = new System.Windows.Forms.Label();
			this.txtBeamType = new System.Windows.Forms.Label();
			this.txtHeight = new System.Windows.Forms.Label();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblDripPointDensity = new System.Windows.Forms.Label();
			this.LabelType = new System.Windows.Forms.Label();
			this.LabelMaterial = new System.Windows.Forms.Label();
			this.lblQuality = new System.Windows.Forms.Label();
			this.lblHoleDiam = new System.Windows.Forms.Label();
			this.lblNoOfMC = new System.Windows.Forms.Label();
			this.txtDHole = new System.Windows.Forms.Label();
			this.lblWeight = new System.Windows.Forms.Label();
			this.txtWeight = new System.Windows.Forms.Label();
			this.lblCostFactor = new System.Windows.Forms.Label();
			this.txtCostFactor = new System.Windows.Forms.Label();
			this.txtDp = new System.Windows.Forms.Label();
			this.lblLSL = new System.Windows.Forms.Label();
			this.lblDp = new System.Windows.Forms.Label();
			this.txtNoOfBeams = new System.Windows.Forms.Label();
			this.lblBeam = new System.Windows.Forms.Label();
			this.lblLmin = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraVS.SuspendLayout();
			this.fraVR.SuspendLayout();
			this.fraHeights.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.imgHeights).BeginInit();
			this.fraDistributor.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdDistributorType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDistributorType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDistributorType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdDistributorType.Image = (System.Drawing.Image)resources.GetObject("cmdDistributorType.Image");
			System.Drawing.Point point2 = (this.cmdDistributorType.Location = new System.Drawing.Point(168, 14));
			this.cmdDistributorType.Name = "cmdDistributorType";
			this.cmdDistributorType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdDistributorType.Size = new System.Drawing.Size(24, 24));
			this.cmdDistributorType.TabIndex = 63;
			this.cmdDistributorType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdDistributorType, "Distributor Pictures");
			this.cmdDistributorType.UseVisualStyleBackColor = false;
			this.ctrlBlend.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			point2 = (this.ctrlBlend.Location = new System.Drawing.Point(280, 248));
			this.ctrlBlend.Name = "ctrlBlend";
			size2 = (this.ctrlBlend.Size = new System.Drawing.Size(41, 41));
			this.ctrlBlend.TabIndex = 52;
			this.fraVS.BackColor = System.Drawing.SystemColors.Control;
			this.fraVS.Controls.Add(this.chkHasMixingSystem);
			this.fraVS.Controls.Add(this.chkIsFoamingSystem);
			this.fraVS.Controls.Add(this.txtFreeArea);
			this.fraVS.Controls.Add(this.cboDesign);
			this.fraVS.Controls.Add(this.cmdOk_2);
			this.fraVS.Controls.Add(this.lblFreeArea);
			this.fraVS.Controls.Add(this.lblDesign);
			this.fraVS.Enabled = false;
			this.fraVS.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.fraVS.Location = new System.Drawing.Point(344, 192));
			this.fraVS.Name = "fraVS";
			System.Windows.Forms.Padding padding2 = (this.fraVS.Padding = new System.Windows.Forms.Padding(0));
			this.fraVS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraVS.Size = new System.Drawing.Size(241, 169));
			this.fraVS.TabIndex = 44;
			this.fraVS.TabStop = false;
			this.chkHasMixingSystem.BackColor = System.Drawing.SystemColors.Control;
			this.chkHasMixingSystem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkHasMixingSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkHasMixingSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkHasMixingSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkHasMixingSystem.Location = new System.Drawing.Point(14, 80));
			this.chkHasMixingSystem.Name = "chkHasMixingSystem";
			this.chkHasMixingSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkHasMixingSystem.Size = new System.Drawing.Size(122, 17));
			this.chkHasMixingSystem.TabIndex = 51;
			this.chkHasMixingSystem.TabStop = false;
			this.chkHasMixingSystem.Text = "With mixing system";
			this.chkHasMixingSystem.UseVisualStyleBackColor = false;
			this.chkIsFoamingSystem.BackColor = System.Drawing.SystemColors.Control;
			this.chkIsFoamingSystem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkIsFoamingSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkIsFoamingSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkIsFoamingSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkIsFoamingSystem.Location = new System.Drawing.Point(14, 94));
			this.chkIsFoamingSystem.Name = "chkIsFoamingSystem";
			this.chkIsFoamingSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkIsFoamingSystem.Size = new System.Drawing.Size(122, 21));
			this.chkIsFoamingSystem.TabIndex = 50;
			this.chkIsFoamingSystem.TabStop = false;
			this.chkIsFoamingSystem.Text = "Foaming system";
			this.chkIsFoamingSystem.UseVisualStyleBackColor = false;
			this.txtFreeArea.AcceptsReturn = true;
			this.txtFreeArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtFreeArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFreeArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFreeArea.Location = new System.Drawing.Point(120, 56));
			this.txtFreeArea.MaxLength = 0;
			this.txtFreeArea.Name = "txtFreeArea";
			this.txtFreeArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFreeArea.Size = new System.Drawing.Size(42, 20));
			this.txtFreeArea.TabIndex = 48;
			this.cboDesign.BackColor = System.Drawing.SystemColors.Window;
			this.cboDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDesign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDesign.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDesign.Location = new System.Drawing.Point(120, 32));
			this.cboDesign.Name = "cboDesign";
			this.cboDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDesign.Size = new System.Drawing.Size(104, 21));
			this.cboDesign.TabIndex = 46;
			this.cmdOk_2.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk_2.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk_2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk_2.Location = new System.Drawing.Point(176, 136));
			this.cmdOk_2.Name = "cmdOk_2";
			this.cmdOk_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk_2.Size = new System.Drawing.Size(49, 25));
			this.cmdOk_2.TabIndex = 45;
			this.cmdOk_2.Text = "OK";
			this.cmdOk_2.UseVisualStyleBackColor = false;
			this.lblFreeArea.AutoSize = true;
			this.lblFreeArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblFreeArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFreeArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFreeArea.Location = new System.Drawing.Point(11, 59));
			this.lblFreeArea.Name = "lblFreeArea";
			this.lblFreeArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFreeArea.Size = new System.Drawing.Size(70, 13));
			this.lblFreeArea.TabIndex = 49;
			this.lblFreeArea.Text = "Free area [...]";
			this.lblFreeArea.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDesign.AutoSize = true;
			this.lblDesign.BackColor = System.Drawing.SystemColors.Control;
			this.lblDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDesign.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDesign.Location = new System.Drawing.Point(11, 35));
			this.lblDesign.Name = "lblDesign";
			this.lblDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDesign.Size = new System.Drawing.Size(70, 13));
			this.lblDesign.TabIndex = 47;
			this.lblDesign.Text = "Chimney type";
			this.lblDesign.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.fraVR.BackColor = System.Drawing.SystemColors.Control;
			this.fraVR.Controls.Add(this.cboOverlap);
			this.fraVR.Controls.Add(this.cboNozzleType);
			this.fraVR.Controls.Add(this.txtHeightOverPacking);
			this.fraVR.Controls.Add(this.cmdOk_1);
			this.fraVR.Controls.Add(this.lblHeightOverPacking);
			this.fraVR.Controls.Add(this.lblOverlap);
			this.fraVR.Controls.Add(this.lblNozzleType);
			this.fraVR.Enabled = false;
			this.fraVR.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.fraVR.Location = new System.Drawing.Point(1, 215));
			this.fraVR.Name = "fraVR";
			padding2 = (this.fraVR.Padding = new System.Windows.Forms.Padding(0));
			this.fraVR.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraVR.Size = new System.Drawing.Size(241, 129));
			this.fraVR.TabIndex = 36;
			this.fraVR.TabStop = false;
			this.cboOverlap.BackColor = System.Drawing.SystemColors.Window;
			this.cboOverlap.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboOverlap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboOverlap.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboOverlap.Items.AddRange(new object[3] { "1", "1.5", "2" });
			point2 = (this.cboOverlap.Location = new System.Drawing.Point(150, 40));
			this.cboOverlap.Name = "cboOverlap";
			this.cboOverlap.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboOverlap.Size = new System.Drawing.Size(74, 21));
			this.cboOverlap.TabIndex = 40;
			this.cboNozzleType.BackColor = System.Drawing.SystemColors.Window;
			this.cboNozzleType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboNozzleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboNozzleType.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboNozzleType.Items.AddRange(new object[2] { "90", "120" });
			point2 = (this.cboNozzleType.Location = new System.Drawing.Point(150, 64));
			this.cboNozzleType.Name = "cboNozzleType";
			this.cboNozzleType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboNozzleType.Size = new System.Drawing.Size(74, 21));
			this.cboNozzleType.TabIndex = 39;
			this.txtHeightOverPacking.AcceptsReturn = true;
			this.txtHeightOverPacking.BackColor = System.Drawing.SystemColors.Window;
			this.txtHeightOverPacking.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtHeightOverPacking.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeightOverPacking.Location = new System.Drawing.Point(150, 16));
			this.txtHeightOverPacking.MaxLength = 0;
			this.txtHeightOverPacking.Multiline = true;
			this.txtHeightOverPacking.Name = "txtHeightOverPacking";
			this.txtHeightOverPacking.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeightOverPacking.Size = new System.Drawing.Size(42, 21));
			this.txtHeightOverPacking.TabIndex = 38;
			this.txtHeightOverPacking.Text = "0.5";
			this.cmdOk_1.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk_1.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk_1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk_1.Location = new System.Drawing.Point(176, 96));
			this.cmdOk_1.Name = "cmdOk_1";
			this.cmdOk_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk_1.Size = new System.Drawing.Size(49, 25));
			this.cmdOk_1.TabIndex = 37;
			this.cmdOk_1.Text = "OK";
			this.cmdOk_1.UseVisualStyleBackColor = false;
			this.lblHeightOverPacking.AutoSize = true;
			this.lblHeightOverPacking.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeightOverPacking.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeightOverPacking.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblHeightOverPacking.Location = new System.Drawing.Point(2, 19));
			this.lblHeightOverPacking.Name = "lblHeightOverPacking";
			this.lblHeightOverPacking.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeightOverPacking.Size = new System.Drawing.Size(120, 13));
			this.lblHeightOverPacking.TabIndex = 43;
			this.lblHeightOverPacking.Text = "Height over packing [m]";
			this.lblHeightOverPacking.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblOverlap.AutoSize = true;
			this.lblOverlap.BackColor = System.Drawing.SystemColors.Control;
			this.lblOverlap.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOverlap.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOverlap.Location = new System.Drawing.Point(2, 46));
			this.lblOverlap.Name = "lblOverlap";
			this.lblOverlap.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOverlap.Size = new System.Drawing.Size(44, 13));
			this.lblOverlap.TabIndex = 42;
			this.lblOverlap.Text = "Overlap";
			this.lblOverlap.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblNozzleType.AutoSize = true;
			this.lblNozzleType.BackColor = System.Drawing.SystemColors.Control;
			this.lblNozzleType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNozzleType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNozzleType.Location = new System.Drawing.Point(2, 67));
			this.lblNozzleType.Name = "lblNozzleType";
			this.lblNozzleType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNozzleType.Size = new System.Drawing.Size(75, 13));
			this.lblNozzleType.TabIndex = 41;
			this.lblNozzleType.Text = "Nozzle type [°]";
			this.lblNozzleType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.HeightsImageList.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("HeightsImageList.ImageStream");
			this.HeightsImageList.TransparentColor = System.Drawing.Color.FromArgb(192, 192, 192);
			this.HeightsImageList.Images.SetKeyName(0, "DistributorHeights1.bmp");
			this.HeightsImageList.Images.SetKeyName(1, "DistributorHeights2.bmp");
			this.fraHeights.BackColor = System.Drawing.SystemColors.Control;
			this.fraHeights.Controls.Add(this.cmdOk_0);
			this.fraHeights.Controls.Add(this.txtHeight1);
			this.fraHeights.Controls.Add(this.txtHeight2);
			this.fraHeights.Controls.Add(this.imgHeights);
			this.fraHeights.Controls.Add(this.lblHeight1);
			this.fraHeights.Controls.Add(this.lblHeight2);
			this.fraHeights.Enabled = false;
			this.fraHeights.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.fraHeights.Location = new System.Drawing.Point(336, 16));
			this.fraHeights.Name = "fraHeights";
			padding2 = (this.fraHeights.Padding = new System.Windows.Forms.Padding(0));
			this.fraHeights.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraHeights.Size = new System.Drawing.Size(241, 169));
			this.fraHeights.TabIndex = 30;
			this.fraHeights.TabStop = false;
			this.cmdOk_0.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk_0.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk_0.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk_0.Location = new System.Drawing.Point(176, 136));
			this.cmdOk_0.Name = "cmdOk_0";
			this.cmdOk_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk_0.Size = new System.Drawing.Size(49, 25));
			this.cmdOk_0.TabIndex = 35;
			this.cmdOk_0.Text = "OK";
			this.cmdOk_0.UseVisualStyleBackColor = false;
			this.txtHeight1.AcceptsReturn = true;
			this.txtHeight1.BackColor = System.Drawing.SystemColors.Window;
			this.txtHeight1.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtHeight1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight1.Location = new System.Drawing.Point(184, 48));
			this.txtHeight1.MaxLength = 0;
			this.txtHeight1.Multiline = true;
			this.txtHeight1.Name = "txtHeight1";
			this.txtHeight1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight1.Size = new System.Drawing.Size(42, 21));
			this.txtHeight1.TabIndex = 32;
			this.txtHeight2.AcceptsReturn = true;
			this.txtHeight2.BackColor = System.Drawing.SystemColors.Window;
			this.txtHeight2.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtHeight2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight2.Location = new System.Drawing.Point(184, 24));
			this.txtHeight2.MaxLength = 0;
			this.txtHeight2.Multiline = true;
			this.txtHeight2.Name = "txtHeight2";
			this.txtHeight2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight2.Size = new System.Drawing.Size(42, 21));
			this.txtHeight2.TabIndex = 31;
			this.imgHeights.Cursor = System.Windows.Forms.Cursors.Default;
			point2 = (this.imgHeights.Location = new System.Drawing.Point(8, 16));
			this.imgHeights.Name = "imgHeights";
			size2 = (this.imgHeights.Size = new System.Drawing.Size(81, 140));
			this.imgHeights.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.imgHeights.TabIndex = 36;
			this.imgHeights.TabStop = false;
			this.lblHeight1.AutoSize = true;
			this.lblHeight1.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight1.Location = new System.Drawing.Point(96, 48));
			this.lblHeight1.Name = "lblHeight1";
			this.lblHeight1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight1.Size = new System.Drawing.Size(75, 13));
			this.lblHeight1.TabIndex = 34;
			this.lblHeight1.Text = "1. Height [mm]";
			this.lblHeight2.AutoSize = true;
			this.lblHeight2.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight2.Location = new System.Drawing.Point(96, 24));
			this.lblHeight2.Name = "lblHeight2";
			this.lblHeight2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight2.Size = new System.Drawing.Size(75, 13));
			this.lblHeight2.TabIndex = 33;
			this.lblHeight2.Text = "2. Height [mm]";
			this.fraDistributor.BackColor = System.Drawing.SystemColors.Control;
			this.fraDistributor.Controls.Add(this.cmdDistributorType);
			this.fraDistributor.Controls.Add(this.chkFalseDC);
			this.fraDistributor.Controls.Add(this.chkDesign);
			this.fraDistributor.Controls.Add(this.txtLmax);
			this.fraDistributor.Controls.Add(this.txtLmin);
			this.fraDistributor.Controls.Add(this.cboInternalType);
			this.fraDistributor.Controls.Add(this.cboDripPointDensity);
			this.fraDistributor.Controls.Add(this.cboQuality);
			this.fraDistributor.Controls.Add(this.cboMaterial);
			this.fraDistributor.Controls.Add(this.txtLSL);
			this.fraDistributor.Controls.Add(this.chkSupply);
			this.fraDistributor.Controls.Add(this.txtNoOfMC);
			this.fraDistributor.Controls.Add(this.chkFouling);
			this.fraDistributor.Controls.Add(this.lblNozzleDiameter);
			this.fraDistributor.Controls.Add(this.lblNozzleDiam);
			this.fraDistributor.Controls.Add(this.lblLmaxAbs);
			this.fraDistributor.Controls.Add(this.txtLmaxAbs);
			this.fraDistributor.Controls.Add(this.lblLminAbs);
			this.fraDistributor.Controls.Add(this.txtLminAbs);
			this.fraDistributor.Controls.Add(this.lblLmax);
			this.fraDistributor.Controls.Add(this.txtBeamType);
			this.fraDistributor.Controls.Add(this.txtHeight);
			this.fraDistributor.Controls.Add(this.lblHeight);
			this.fraDistributor.Controls.Add(this.lblDripPointDensity);
			this.fraDistributor.Controls.Add(this.LabelType);
			this.fraDistributor.Controls.Add(this.LabelMaterial);
			this.fraDistributor.Controls.Add(this.lblQuality);
			this.fraDistributor.Controls.Add(this.lblHoleDiam);
			this.fraDistributor.Controls.Add(this.lblNoOfMC);
			this.fraDistributor.Controls.Add(this.txtDHole);
			this.fraDistributor.Controls.Add(this.lblWeight);
			this.fraDistributor.Controls.Add(this.txtWeight);
			this.fraDistributor.Controls.Add(this.lblCostFactor);
			this.fraDistributor.Controls.Add(this.txtCostFactor);
			this.fraDistributor.Controls.Add(this.txtDp);
			this.fraDistributor.Controls.Add(this.lblLSL);
			this.fraDistributor.Controls.Add(this.lblDp);
			this.fraDistributor.Controls.Add(this.txtNoOfBeams);
			this.fraDistributor.Controls.Add(this.lblBeam);
			this.fraDistributor.Controls.Add(this.lblLmin);
			this.fraDistributor.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraDistributor.Location = new System.Drawing.Point(0, 0));
			this.fraDistributor.Name = "fraDistributor";
			padding2 = (this.fraDistributor.Padding = new System.Windows.Forms.Padding(0));
			size2 = (this.fraDistributor.Size = new System.Drawing.Size(321, 209));
			this.fraDistributor.TabIndex = 0;
			this.fraDistributor.TabStop = false;
			this.fraDistributor.Text = "Distributor";
			this.chkFalseDC.BackColor = System.Drawing.SystemColors.Control;
			this.chkFalseDC.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkFalseDC.Checked = true;
			this.chkFalseDC.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkFalseDC.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkFalseDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkFalseDC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkFalseDC.Location = new System.Drawing.Point(141, 184));
			this.chkFalseDC.Name = "chkFalseDC";
			this.chkFalseDC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkFalseDC.Size = new System.Drawing.Size(80, 19));
			this.chkFalseDC.TabIndex = 60;
			this.chkFalseDC.Text = "False DC";
			this.chkFalseDC.UseVisualStyleBackColor = false;
			this.chkFalseDC.Visible = false;
			this.chkDesign.BackColor = System.Drawing.SystemColors.Control;
			this.chkDesign.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkDesign.Checked = true;
			this.chkDesign.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkDesign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkDesign.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkDesign.Location = new System.Drawing.Point(233, 152));
			this.chkDesign.Name = "chkDesign";
			this.chkDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkDesign.Size = new System.Drawing.Size(80, 19));
			this.chkDesign.TabIndex = 59;
			this.chkDesign.Text = "Design";
			this.chkDesign.UseVisualStyleBackColor = false;
			this.chkDesign.Visible = false;
			this.txtLmax.AcceptsReturn = true;
			this.txtLmax.BackColor = System.Drawing.SystemColors.Window;
			this.txtLmax.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLmax.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLmax.Location = new System.Drawing.Point(89, 158));
			this.txtLmax.MaxLength = 0;
			this.txtLmax.Multiline = true;
			this.txtLmax.Name = "txtLmax";
			this.txtLmax.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLmax.Size = new System.Drawing.Size(42, 21));
			this.txtLmax.TabIndex = 7;
			this.txtLmax.Text = "60";
			this.txtLmin.AcceptsReturn = true;
			this.txtLmin.BackColor = System.Drawing.SystemColors.Window;
			this.txtLmin.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLmin.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLmin.Location = new System.Drawing.Point(89, 134));
			this.txtLmin.MaxLength = 0;
			this.txtLmin.Multiline = true;
			this.txtLmin.Name = "txtLmin";
			this.txtLmin.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLmin.Size = new System.Drawing.Size(42, 21));
			this.txtLmin.TabIndex = 6;
			this.txtLmin.Text = "60";
			this.cboInternalType.BackColor = System.Drawing.SystemColors.Window;
			this.cboInternalType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboInternalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboInternalType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboInternalType.Location = new System.Drawing.Point(89, 15));
			this.cboInternalType.Name = "cboInternalType";
			this.cboInternalType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboInternalType.Size = new System.Drawing.Size(74, 21));
			this.cboInternalType.Sorted = true;
			this.cboInternalType.TabIndex = 1;
			this.cboDripPointDensity.BackColor = System.Drawing.SystemColors.Window;
			this.cboDripPointDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDripPointDensity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDripPointDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDripPointDensity.Location = new System.Drawing.Point(89, 82));
			this.cboDripPointDensity.Name = "cboDripPointDensity";
			this.cboDripPointDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDripPointDensity.Size = new System.Drawing.Size(74, 21));
			this.cboDripPointDensity.TabIndex = 4;
			this.cboQuality.BackColor = System.Drawing.SystemColors.Window;
			this.cboQuality.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboQuality.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboQuality.Location = new System.Drawing.Point(89, 60));
			this.cboQuality.Name = "cboQuality";
			this.cboQuality.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboQuality.Size = new System.Drawing.Size(74, 21));
			this.cboQuality.TabIndex = 3;
			this.cboMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboMaterial.Location = new System.Drawing.Point(89, 37));
			this.cboMaterial.Name = "cboMaterial";
			this.cboMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboMaterial.Size = new System.Drawing.Size(74, 21));
			this.cboMaterial.Sorted = true;
			this.cboMaterial.TabIndex = 2;
			this.txtLSL.AcceptsReturn = true;
			this.txtLSL.BackColor = System.Drawing.SystemColors.Window;
			this.txtLSL.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLSL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLSL.Location = new System.Drawing.Point(89, 110));
			this.txtLSL.MaxLength = 0;
			this.txtLSL.Multiline = true;
			this.txtLSL.Name = "txtLSL";
			this.txtLSL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLSL.Size = new System.Drawing.Size(42, 21));
			this.txtLSL.TabIndex = 5;
			this.txtLSL.Text = "60";
			this.chkSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSupply.Checked = true;
			this.chkSupply.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSupply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkSupply.ForeColor = System.Drawing.Color.Black;
			point2 = (this.chkSupply.Location = new System.Drawing.Point(233, 187));
			this.chkSupply.Name = "chkSupply";
			this.chkSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSupply.Size = new System.Drawing.Size(80, 19));
			this.chkSupply.TabIndex = 10;
			this.chkSupply.TabStop = false;
			this.chkSupply.Text = "Supply";
			this.chkSupply.UseVisualStyleBackColor = false;
			this.txtNoOfMC.AcceptsReturn = true;
			this.txtNoOfMC.BackColor = System.Drawing.SystemColors.Window;
			this.txtNoOfMC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNoOfMC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNoOfMC.Location = new System.Drawing.Point(89, 182));
			this.txtNoOfMC.MaxLength = 0;
			this.txtNoOfMC.Multiline = true;
			this.txtNoOfMC.Name = "txtNoOfMC";
			this.txtNoOfMC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNoOfMC.Size = new System.Drawing.Size(42, 21));
			this.txtNoOfMC.TabIndex = 8;
			this.txtNoOfMC.Text = "1";
			this.chkFouling.BackColor = System.Drawing.SystemColors.Control;
			this.chkFouling.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkFouling.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkFouling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkFouling.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkFouling.Location = new System.Drawing.Point(233, 168));
			this.chkFouling.Name = "chkFouling";
			this.chkFouling.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkFouling.Size = new System.Drawing.Size(80, 20));
			this.chkFouling.TabIndex = 11;
			this.chkFouling.Text = "Fouling";
			this.chkFouling.UseVisualStyleBackColor = false;
			this.lblNozzleDiameter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNozzleDiameter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNozzleDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNozzleDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNozzleDiameter.Location = new System.Drawing.Point(126, 64));
			this.lblNozzleDiameter.Name = "lblNozzleDiameter";
			this.lblNozzleDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNozzleDiameter.Size = new System.Drawing.Size(37, 17));
			this.lblNozzleDiameter.TabIndex = 61;
			this.lblNozzleDiameter.Text = "0";
			this.lblNozzleDiameter.Visible = false;
			this.lblNozzleDiam.AutoSize = true;
			this.lblNozzleDiam.BackColor = System.Drawing.SystemColors.Control;
			this.lblNozzleDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNozzleDiam.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNozzleDiam.Location = new System.Drawing.Point(4, 64));
			this.lblNozzleDiam.Name = "lblNozzleDiam";
			size2 = (this.lblNozzleDiam.Size = new System.Drawing.Size(79, 13));
			this.lblNozzleDiam.TabIndex = 62;
			this.lblNozzleDiam.Text = "Nozzlediam [...]";
			this.lblNozzleDiam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblNozzleDiam.Visible = false;
			this.lblLmaxAbs.BackColor = System.Drawing.SystemColors.Control;
			this.lblLmaxAbs.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLmaxAbs.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblLmaxAbs.Location = new System.Drawing.Point(195, 160));
			this.lblLmaxAbs.Name = "lblLmaxAbs";
			this.lblLmaxAbs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLmaxAbs.Size = new System.Drawing.Size(40, 17));
			this.lblLmaxAbs.TabIndex = 58;
			this.lblLmaxAbs.Text = "[...]";
			this.txtLmaxAbs.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtLmaxAbs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLmaxAbs.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtLmaxAbs.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLmaxAbs.Location = new System.Drawing.Point(136, 160));
			this.txtLmaxAbs.Name = "txtLmaxAbs";
			this.txtLmaxAbs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLmaxAbs.Size = new System.Drawing.Size(57, 17));
			this.txtLmaxAbs.TabIndex = 57;
			this.txtLmaxAbs.Text = "90.61";
			this.lblLminAbs.BackColor = System.Drawing.SystemColors.Control;
			this.lblLminAbs.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLminAbs.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblLminAbs.Location = new System.Drawing.Point(195, 138));
			this.lblLminAbs.Name = "lblLminAbs";
			this.lblLminAbs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLminAbs.Size = new System.Drawing.Size(40, 17));
			this.lblLminAbs.TabIndex = 56;
			this.lblLminAbs.Text = "[...]";
			this.txtLminAbs.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtLminAbs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLminAbs.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtLminAbs.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLminAbs.Location = new System.Drawing.Point(136, 138));
			this.txtLminAbs.Name = "txtLminAbs";
			this.txtLminAbs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLminAbs.Size = new System.Drawing.Size(57, 17));
			this.txtLminAbs.TabIndex = 55;
			this.txtLminAbs.Text = "90.61";
			this.lblLmax.AutoSize = true;
			this.lblLmax.BackColor = System.Drawing.SystemColors.Control;
			this.lblLmax.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLmax.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLmax.Location = new System.Drawing.Point(4, 161));
			this.lblLmax.Name = "lblLmax";
			size2 = (this.lblLmax.Size = new System.Drawing.Size(49, 13));
			this.lblLmax.TabIndex = 54;
			this.lblLmax.Text = "Lmax [%]";
			this.lblLmax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtBeamType.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBeamType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBeamType.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBeamType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBeamType.Location = new System.Drawing.Point(248, 110));
			this.txtBeamType.Name = "txtBeamType";
			this.txtBeamType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBeamType.Size = new System.Drawing.Size(65, 18));
			this.txtBeamType.TabIndex = 13;
			this.txtBeamType.Visible = false;
			this.txtHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight.Location = new System.Drawing.Point(271, 15));
			this.txtHeight.Name = "txtHeight";
			this.txtHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight.Size = new System.Drawing.Size(42, 18));
			this.txtHeight.TabIndex = 29;
			this.lblHeight.AutoSize = true;
			this.lblHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(187, 15));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(63, 13));
			this.lblHeight.TabIndex = 28;
			this.lblHeight.Text = "Height [mm]";
			this.lblHeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblDripPointDensity.AutoSize = true;
			this.lblDripPointDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblDripPointDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDripPointDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDripPointDensity.Location = new System.Drawing.Point(4, 87));
			this.lblDripPointDensity.Name = "lblDripPointDensity";
			size2 = (this.lblDripPointDensity.Size = new System.Drawing.Size(30, 13));
			this.lblDripPointDensity.TabIndex = 27;
			this.lblDripPointDensity.Text = "DPD";
			this.lblDripPointDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.LabelType.AutoSize = true;
			this.LabelType.BackColor = System.Drawing.SystemColors.Control;
			this.LabelType.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelType.Location = new System.Drawing.Point(4, 20));
			this.LabelType.Name = "LabelType";
			size2 = (this.LabelType.Size = new System.Drawing.Size(31, 13));
			this.LabelType.TabIndex = 26;
			this.LabelType.Text = "Type";
			this.LabelType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.LabelMaterial.AutoSize = true;
			this.LabelMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.LabelMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelMaterial.Location = new System.Drawing.Point(4, 40));
			this.LabelMaterial.Name = "LabelMaterial";
			size2 = (this.LabelMaterial.Size = new System.Drawing.Size(44, 13));
			this.LabelMaterial.TabIndex = 25;
			this.LabelMaterial.Text = "Material";
			this.LabelMaterial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblQuality.AutoSize = true;
			this.lblQuality.BackColor = System.Drawing.SystemColors.Control;
			this.lblQuality.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblQuality.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblQuality.Location = new System.Drawing.Point(4, 64));
			this.lblQuality.Name = "lblQuality";
			this.lblQuality.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblQuality.Size = new System.Drawing.Size(39, 13));
			this.lblQuality.TabIndex = 24;
			this.lblQuality.Text = "Quality";
			this.lblQuality.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblHoleDiam.AutoSize = true;
			this.lblHoleDiam.BackColor = System.Drawing.SystemColors.Control;
			this.lblHoleDiam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHoleDiam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHoleDiam.Location = new System.Drawing.Point(187, 53));
			this.lblHoleDiam.Name = "lblHoleDiam";
			this.lblHoleDiam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHoleDiam.Size = new System.Drawing.Size(79, 13));
			this.lblHoleDiam.TabIndex = 23;
			this.lblHoleDiam.Text = "Hole diam [mm]";
			this.lblHoleDiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblNoOfMC.AutoSize = true;
			this.lblNoOfMC.BackColor = System.Drawing.SystemColors.Control;
			this.lblNoOfMC.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNoOfMC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNoOfMC.Location = new System.Drawing.Point(4, 187));
			this.lblNoOfMC.Name = "lblNoOfMC";
			size2 = (this.lblNoOfMC.Size = new System.Drawing.Size(52, 13));
			this.lblNoOfMC.TabIndex = 22;
			this.lblNoOfMC.Text = "No.of MC";
			this.lblNoOfMC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtDHole.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDHole.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDHole.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtDHole.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDHole.Location = new System.Drawing.Point(271, 51));
			this.txtDHole.Name = "txtDHole";
			this.txtDHole.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDHole.Size = new System.Drawing.Size(42, 18));
			this.txtDHole.TabIndex = 21;
			this.lblWeight.AutoSize = true;
			this.lblWeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeight.Location = new System.Drawing.Point(187, 34));
			this.lblWeight.Name = "lblWeight";
			this.lblWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeight.Size = new System.Drawing.Size(62, 13));
			this.lblWeight.TabIndex = 20;
			this.lblWeight.Text = "Weight [kg]";
			this.lblWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtWeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtWeight.Location = new System.Drawing.Point(271, 33));
			this.txtWeight.Name = "txtWeight";
			this.txtWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeight.Size = new System.Drawing.Size(42, 18));
			this.txtWeight.TabIndex = 19;
			this.lblCostFactor.AutoSize = true;
			this.lblCostFactor.BackColor = System.Drawing.SystemColors.Control;
			this.lblCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCostFactor.Location = new System.Drawing.Point(187, 90));
			this.lblCostFactor.Name = "lblCostFactor";
			this.lblCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCostFactor.Size = new System.Drawing.Size(58, 13));
			this.lblCostFactor.TabIndex = 18;
			this.lblCostFactor.Text = "Cost factor";
			this.lblCostFactor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtCostFactor.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCostFactor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCostFactor.Location = new System.Drawing.Point(271, 87));
			this.txtCostFactor.Name = "txtCostFactor";
			this.txtCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCostFactor.Size = new System.Drawing.Size(42, 18));
			this.txtCostFactor.TabIndex = 17;
			this.txtDp.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDp.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtDp.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDp.Location = new System.Drawing.Point(271, 69));
			this.txtDp.Name = "txtDp";
			this.txtDp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDp.Size = new System.Drawing.Size(42, 18));
			this.txtDp.TabIndex = 16;
			this.txtDp.Visible = false;
			this.lblLSL.AutoSize = true;
			this.lblLSL.BackColor = System.Drawing.SystemColors.Control;
			this.lblLSL.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLSL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLSL.Location = new System.Drawing.Point(4, 113));
			this.lblLSL.Name = "lblLSL";
			size2 = (this.lblLSL.Size = new System.Drawing.Size(43, 13));
			this.lblLSL.TabIndex = 15;
			this.lblLSL.Text = "LSL [%]";
			this.lblLSL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblDp.AutoSize = true;
			this.lblDp.BackColor = System.Drawing.SystemColors.Control;
			this.lblDp.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDp.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDp.Location = new System.Drawing.Point(187, 72));
			this.lblDp.Name = "lblDp";
			this.lblDp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDp.Size = new System.Drawing.Size(39, 13));
			this.lblDp.TabIndex = 14;
			this.lblDp.Text = "Dp [...]";
			this.lblDp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblDp.Visible = false;
			this.txtNoOfBeams.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtNoOfBeams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoOfBeams.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtNoOfBeams.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNoOfBeams.Location = new System.Drawing.Point(229, 110));
			this.txtNoOfBeams.Name = "txtNoOfBeams";
			this.txtNoOfBeams.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNoOfBeams.Size = new System.Drawing.Size(13, 18));
			this.txtNoOfBeams.TabIndex = 9;
			this.txtNoOfBeams.Visible = false;
			this.lblBeam.AutoSize = true;
			this.lblBeam.BackColor = System.Drawing.SystemColors.Control;
			this.lblBeam.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBeam.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblBeam.Location = new System.Drawing.Point(187, 111));
			this.lblBeam.Name = "lblBeam";
			this.lblBeam.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBeam.Size = new System.Drawing.Size(34, 13));
			this.lblBeam.TabIndex = 12;
			this.lblBeam.Text = "Beam";
			this.lblBeam.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblBeam.Visible = false;
			this.lblLmin.AutoSize = true;
			this.lblLmin.BackColor = System.Drawing.SystemColors.Control;
			this.lblLmin.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLmin.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLmin.Location = new System.Drawing.Point(4, 137));
			this.lblLmin.Name = "lblLmin";
			size2 = (this.lblLmin.Size = new System.Drawing.Size(46, 13));
			this.lblLmin.TabIndex = 53;
			this.lblLmin.Text = "Lmin [%]";
			this.lblLmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.epError.ContainerControl = this;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.ctrlBlend);
			this.Controls.Add(this.fraVS);
			this.Controls.Add(this.fraVR);
			this.Controls.Add(this.fraHeights);
			this.Controls.Add(this.fraDistributor);
			this.Name = "ctlDistributor";
			size2 = (this.Size = new System.Drawing.Size(592, 367));
			this.fraVS.ResumeLayout(false);
			this.fraVS.PerformLayout();
			this.fraVR.ResumeLayout(false);
			this.fraVR.PerformLayout();
			this.fraHeights.ResumeLayout(false);
			this.fraHeights.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.imgHeights).EndInit();
			this.fraDistributor.ResumeLayout(false);
			this.fraDistributor.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public ctlDistributor()
		{
			base.Disposed += ctlDistributor_Disposed;
			mHeightGui = new CGUIValue();
			mWeightGui = new CGUIValue();
			mHoleDiamGui = new CGUIValue();
			mDpGui = new CGUIValue();
			mConstFactorGui = new CGUIValue();
			mNumberOfBeamsGui = new CIntegerGuiValue();
			mBeamTypeGui = new CStringGuiValue();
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
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mDistributor = (CDistributor)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			mInternal = mDistributor;
			mDirstributorResult = (CDistributorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			mInternalResult = mDirstributorResult;
			mFeedLiquid = (CFeedLiquid)mSection.PrevSection.SectionInternals.Internals[Conversions.ToString(5)];
			mMaterialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
			InitComponent();
			SetPositionAndVisibilityOfControls();
			mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode.UNDEF);
			ShowHelpButton(aSection.SectionType == CSection.eSectionType.stTRAY);
			mInitializing = false;
		}

		private void FillCombos()
		{
			FillTypeCombo();
			FillMaterialCombo();
			FillQualityCombo();
			FillDripPointDensityCombo();
		}

		private void FillTypeCombo()
		{
			cboInternalType.Items.Clear();
			mDistributorDictionary = GetDistributors();
			foreach (KeyValuePair<string, string> item in mDistributorDictionary)
			{
				cboInternalType.Items.Add(item.Key);
			}
			mTypeGui.ReInit();
		}

		private Dictionary<string, string> GetDistributors()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			switch (mSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				short num = 0;
				do
				{
					if (num != 13 && num != 15 && num != 37)
					{
						DistributorTypeData distributorTypeData = mdlSulcolGlobals.distributorTypes[num];
						if (distributorTypeData.MinDiameter <= mSection.GeometryData.Diameter.SI && distributorTypeData.MaxDiameter >= mSection.GeometryData.Diameter.SI)
						{
							dictionary.Add(distributorTypeData.Name, Conversions.ToString((int)distributorTypeData.HelpContextId));
						}
						distributorTypeData = null;
					}
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 39);
				break;
			}
			case CSection.eSectionType.stTRAY:
				dictionary.Add("NONE", "Tray Feed Systems");
				dictionary.Add("LTE", "Tray Feed Systems");
				dictionary.Add("LTT", "Tray Feed Systems");
				dictionary.Add("LTH", "Tray Feed Systems");
				dictionary.Add("LTS", "Tray Feed Systems");
				dictionary.Add("LD", "Tray Feed Systems");
				break;
			}
			return dictionary;
		}

		private void FillMaterialCombo()
		{
			cboMaterial.Items.Clear();
			CMaterialProvider materialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
			if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(7)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
			}
			else if (Operators.CompareString(mInternal.InternalType.RawValue, "VST", TextCompare: false) == 0)
			{
				cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(13)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
			}
			else
			{
				short num = 0;
				do
				{
					if (Operators.CompareString(materialProvider.get_InternalMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.DIN), "1.0330", TextCompare: false) != 0)
					{
						cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					}
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 7);
				num = 14;
				do
				{
					cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 15);
				num = 17;
				do
				{
					cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 24);
				if ((Operators.CompareString(mInternal.InternalType.RawValue, "VEG", TextCompare: false) == 0) | (Operators.CompareString(mInternal.InternalType.RawValue, "VEG2", TextCompare: false) == 0) | (Operators.CompareString(mInternal.InternalType.RawValue, "VKG", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(mInternal.InternalType.RawValue, 3), "VKR", TextCompare: false) == 0) | (Operators.CompareString(mInternal.InternalType.RawValue, "VRGF", TextCompare: false) == 0))
				{
					cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(10)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(12)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					if ((Operators.CompareString(mInternal.InternalType.RawValue, "VKG", TextCompare: false) == 0) | (Operators.CompareString(mInternal.InternalType.RawValue, "VEG", TextCompare: false) == 0))
					{
						cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(8)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						if (Operators.CompareString(mInternal.InternalType.RawValue, "VKG", TextCompare: false) == 0)
						{
							cboMaterial.Items.Add(materialProvider.get_InternalMaterials(Conversions.ToString(11)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						}
					}
				}
			}
			materialProvider = null;
			if ((Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) != 0) & (Operators.CompareString(mInternal.Material.RawValue, "NONE", TextCompare: false) == 0))
			{
				mInternal.Material.RawValue = mSection.GeometryData.MaterialType.RawValue;
			}
			mMaterialGui.ReInit();
		}

		private void FillQualityCombo()
		{
			cboQuality.Items.Clear();
			short num = 0;
			checked
			{
				do
				{
					cboQuality.Items.Add(mdlSulcolGlobals.vt_quality[num]);
					num = (short)unchecked(num + 1);
				}
				while (num <= 4);
				mQualityGui.ReInit();
			}
		}

		private void FillDripPointDensityCombo()
		{
			string aVTType = cboInternalType.Text;
			ComboBox aDripPointDensityCombo = cboDripPointDensity;
			ComboBox aQualityCombo = cboQuality;
			mdlInternalsCalc.refresh_vdquacombo(ref aVTType, ref aDripPointDensityCombo, ref aQualityCombo);
			cboQuality = aQualityCombo;
			cboDripPointDensity = aDripPointDensityCombo;
		}

		private void InitComponent()
		{
			mFoulingGui = new CBoolGuiValue();
			mTypeGui = new CStringGuiValue();
			mDiameter = mSection.GeometryData.Diameter;
			mMaterialGui = new CStringGuiValue();
			mQualityGui = new CStringGuiValue();
			mDripPointDensityGui = new CGUIValue();
			mLslGui = new CGUIValue();
			mNoOfMCGui = new CIntegerGuiValue();
			mSupplyGui = new CBoolGuiValue();
			mDesignedGui = new CBoolGuiValue();
			mFalseDCGUI = new CBoolGuiValue();
			mDesignGui = new CStringGuiValue();
			mFreeAreaGui = new CGUIValue();
			mIsFoamingSystemGui = new CBoolGuiValue();
			mHasMixingSystemGui = new CBoolGuiValue();
			mHeightOverPackingGui = new CGUIValue();
			mOverlapGui = new CGUIValue();
			mNozzleType = new CGUIValue();
			mHeight1Gui = new CGUIValue();
			mHeight2Gui = new CGUIValue();
			mLminGui = new CGUIValue();
			mLmaxGui = new CGUIValue();
			mLminAbsGui = new CGUIValue();
			mLmaxAbsGui = new CGUIValue();
			mHeightGui = new CGUIValue();
			mWeightGui = new CGUIValue();
			mHoleDiamGui = new CGUIValue();
			mDpGui = new CGUIValue();
			mConstFactorGui = new CGUIValue();
			mNumberOfBeamsGui = new CIntegerGuiValue();
			mBeamTypeGui = new CStringGuiValue();
			FillCombos();
			CDistributor cDistributor = mDistributor;
			mTypeGui.Init(mInternal.InternalType, mErrorHandler).ConnectComboBox(cboInternalType, cboInternalType_Leave, cboInternalType_SelectedIndexChanged);
			mMaterialGui.Init(mInternal.Material, mErrorHandler).ConnectComboBox(cboMaterial, null, cboMaterial_SelectedIndexChanged);
			mQualityGui.Init(cDistributor.Quality, mErrorHandler).ConnectComboBox(cboQuality, null, cboQuality_SelectedIndexChanged);
			mDripPointDensityGui.Init(cDistributor.DripPointDensity, mErrorHandler).ConnectComboBox(cboDripPointDensity, null, cboDripPointDensity_SelectedIndexChanged).ConnectUnitTypeLabel(lblDripPointDensity);
			mLslGui.Init(cDistributor.Lsl, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLSL, txtLSL_Leave).ConnectUnitTypeLabel(lblLSL);
			mLmaxGui.Init(cDistributor.Lmax, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLmax, txtLmax_Leave).ConnectUnitTypeLabel(lblLmax);
			mLminGui.Init(cDistributor.Lmin, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLmin, txtLmin_Leave).ConnectUnitTypeLabel(lblLmin);
			mNoOfMCGui.Init(cDistributor.NoOfMC, mErrorHandler).ConnectTextBox(txtNoOfMC, txtNoOfMC_Leave);
			mSupplyGui.Init(mInternal.Supply).ConnectCheckBox(chkSupply);
			mDesignedGui.Init(cDistributor.Designed).ConnectCheckBox(chkDesign);
			mFalseDCGUI.Init(cDistributor.FalseDC).ConnectCheckBox(chkFalseDC);
			mFoulingGui.Init(cDistributor.Dirty).ConnectCheckBox(chkFouling);
			mDesignGui.Init(cDistributor.Design, mErrorHandler).ConnectComboBox(cboDesign);
			mFreeAreaGui.Init(cDistributor.FreeAreaInPercent, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFreeArea).ConnectUnitTypeLabel(lblFreeArea);
			mIsFoamingSystemGui.Init(cDistributor.FoamingSystem).ConnectCheckBox(chkIsFoamingSystem);
			mHasMixingSystemGui.Init(cDistributor.HasMixingSystem).ConnectCheckBox(chkHasMixingSystem);
			mHeightOverPackingGui.Init(cDistributor.HeightOverPacking, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtHeightOverPacking).ConnectUnitTypeLabel(lblHeightOverPacking);
			mOverlapGui.Init(cDistributor.Overlap, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboOverlap);
			mNozzleType.Init(cDistributor.NozzleType, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboNozzleType).ConnectUnitTypeLabel(lblNozzleType);
			mHeight1Gui.Init(cDistributor.Height1, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtHeight1, txtHeight1_Leave).ConnectUnitTypeLabel(lblHeight1);
			mHeight2Gui.Init(cDistributor.Height2, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtHeight2, txtHeight2_Leave).ConnectUnitTypeLabel(lblHeight2);
			cDistributor = null;
			_IInternalResult iInternalResult = mInternalResult;
			mWeightGui.Init(iInternalResult.Weight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtWeight).ConnectUnitTypeLabel(lblWeight);
			mHeightGui.Init(iInternalResult.Height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtHeight).ConnectUnitTypeLabel(lblHeight);
			mConstFactorGui.Init(iInternalResult.CostFactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCostFactor);
			iInternalResult = null;
			CDistributorResult cDistributorResult = mDirstributorResult;
			mDpGui.Init(cDistributorResult.Dp, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDp).ConnectUnitTypeLabel(lblDp);
			if (Operators.CompareString(mDistributor.InternalType.RawValue, "VRD", TextCompare: false) == 0)
			{
				mHoleDiamGui.Init(cDistributorResult.HoleDensityForVRD, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDHole).ConnectUnitTypeLabel(lblHoleDiam);
			}
			else
			{
				mHoleDiamGui.Init(cDistributorResult.HoleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDHole).ConnectUnitTypeLabel(lblHoleDiam);
			}
			mBeamTypeGui.Init(cDistributorResult.BeamType, mErrorHandler).ConnectLabel(txtBeamType);
			mNumberOfBeamsGui.Init(cDistributorResult.NumberOfBeams, mErrorHandler).ConnectLabel(txtNoOfBeams);
			mLmaxAbsGui.Init(cDistributorResult.LmaxAbs, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtLmaxAbs).ConnectUnitTypeLabel(lblLmaxAbs);
			mLminAbsGui.Init(cDistributorResult.LminAbs, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtLminAbs).ConnectUnitTypeLabel(lblLminAbs);
			cDistributorResult = null;
			mNozzleDiameterGui = new CGUIValue();
			mLiquidFeedTypeGui = new CStringGuiValue();
			if (mSection.SectionType == CSection.eSectionType.stTRAY)
			{
				mNozzleDiameterGui.Init(mFeedLiquid.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblNozzleDiameter, aUserCanChange: true).ConnectUnitTypeLabel(lblNozzleDiam);
				mLiquidFeedTypeGui.Init((CStringValue)NewLateBinding.LateGet(mSection.PrevSection.SectionInternals.Internals[Conversions.ToString(5)], null, "InternalType", new object[0], null, null, null), mErrorHandler).ConnectComboBox(cboInternalType, cboInternalType_Leave, cboInternalType_SelectedIndexChanged);
				mClearanceLengthSide = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength;
				mClearanceLengthCenter = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength;
				mClearanceLengthOffCenterInbord = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard;
				mClearanceLengthOffcenterOutboard = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard;
			}
			string aVTType = cboInternalType.Text;
			ComboBox aDripPointDensityCombo = cboDripPointDensity;
			ComboBox aQualityCombo = cboQuality;
			mdlInternalsCalc.refresh_vdquacombo(ref aVTType, ref aDripPointDensityCombo, ref aQualityCombo);
			cboQuality = aQualityCombo;
			cboDripPointDensity = aDripPointDensityCombo;
			mDripPointDensityGui.ReInit();
			mQualityGui.ReInit();
			fraDistributor.Enabled = !mSection.Mixed.RawValue;
		}

		public void ReInit()
		{
			if (mDirstributorResult != null)
			{
				UpdateInternalType();
			}
		}

		private void SetPositionAndVisibilityOfControls()
		{
			bool flag = mSection.SectionType == CSection.eSectionType.stPacking;
			lblDripPointDensity.Visible = flag;
			cboDripPointDensity.Visible = flag;
			lblQuality.Visible = flag;
			cboQuality.Visible = flag;
			lblLSL.Visible = flag;
			txtLSL.Visible = flag;
			lblLmin.Visible = flag;
			txtLmin.Visible = flag;
			lblLmax.Visible = flag;
			txtLmax.Visible = flag;
			lblHeight.Visible = flag;
			txtHeight.Visible = flag;
			lblDp.Visible = flag;
			txtDp.Visible = flag;
			lblHoleDiam.Visible = flag;
			txtDHole.Visible = flag;
			txtWeight.Visible = flag;
			lblWeight.Visible = flag;
			txtCostFactor.Visible = flag;
			lblCostFactor.Visible = flag;
			lblNoOfMC.Visible = flag;
			txtNoOfMC.Visible = flag;
			lblLminAbs.Visible = flag;
			lblLmaxAbs.Visible = flag;
			txtLminAbs.Visible = flag;
			txtLmaxAbs.Visible = flag;
			chkDesign.Visible = false;
			chkFalseDC.Visible = !flag;
			lblNozzleDiameter.Visible = !flag;
			lblNozzleDiam.Visible = !flag;
			checked
			{
				if (mSection.SectionType == CSection.eSectionType.stTRAY)
				{
					lblWeight.Top = 66;
					lblWeight.Left = 85 - lblWeight.Width;
					txtWeight.Top = 65;
					txtWeight.Left = 89;
					lblCostFactor.Top = 86;
					lblCostFactor.Left = 85 - lblCostFactor.Width;
					txtCostFactor.Top = 85;
					txtCostFactor.Left = 89;
					chkSupply.Top = 120;
					chkSupply.Left = 163 - chkSupply.Width;
					chkDesign.Top = 137;
					chkDesign.Left = chkSupply.Right - chkDesign.Width;
					chkFalseDC.Top = 153;
					chkFalseDC.Left = chkSupply.Right - chkFalseDC.Width;
					fraDistributor.Width = cmdDistributorType.Right + 5;
					Width = cmdDistributorType.Right + 8;
				}
				else
				{
					SetControlsVisibility();
					int num = 2;
					int num2 = txtHeight.Bottom + num;
					lblWeight.Top = num2;
					txtWeight.Top = num2;
					num2 += txtWeight.Height + num;
					lblHoleDiam.Top = num2;
					txtDHole.Top = num2;
					num2 += txtDHole.Height + num;
					lblDp.Top = num2;
					txtDp.Top = num2;
					num2 += txtDp.Height + num;
					lblCostFactor.Top = num2;
					txtCostFactor.Top = num2;
					num2 += txtCostFactor.Height + num;
					lblBeam.Top = num2;
					txtNoOfBeams.Top = num2;
					txtBeamType.Top = num2;
					num2 += txtCostFactor.Height + num;
					chkSupply.Top = lblNoOfMC.Top;
					chkSupply.Left = chkFouling.Left;
					fraDistributor.Width = chkSupply.Right + 5;
					Width = chkSupply.Right + 8;
				}
				Refresh();
			}
		}

		private void cboDripPointDensity_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void UpdateInternalType()
		{
			RenderLabels();
			SetControlsVisibility();
			string aVTType = cboInternalType.Text;
			ComboBox aDripPointDensityCombo = cboDripPointDensity;
			ComboBox aQualityCombo = cboQuality;
			mdlInternalsCalc.refresh_vdquacombo(ref aVTType, ref aDripPointDensityCombo, ref aQualityCombo);
			cboQuality = aQualityCombo;
			cboDripPointDensity = aDripPointDensityCombo;
			mDripPointDensityGui.ReInit();
			mQualityGui.ReInit();
			FillMaterialCombo();
			DoCalculation();
		}

		private void cboInternalType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			InternalBase internalBase = default(InternalBase);
			string text = default(string);
			ComboBox comboBox = default(ComboBox);
			ComboBox comboBox2 = default(ComboBox);
			InternalBase internalBase2 = default(InternalBase);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					ComboBox aDripPointDensityCombo;
					string aVTType;
					ComboBox aQualityCombo;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (mInitializing)
						{
							goto end_IL_0000;
						}
						goto IL_0010;
					case 1728:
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
									goto IL_0010;
								case 5:
									goto IL_0019;
								case 7:
								case 8:
									goto IL_0028;
								case 9:
									goto IL_0031;
								case 10:
									goto IL_003b;
								case 11:
									goto IL_0074;
								case 12:
									goto IL_0091;
								case 13:
								case 14:
									goto IL_00a1;
								case 15:
									goto IL_00c1;
								case 16:
									goto IL_00de;
								case 17:
								case 18:
									goto IL_0118;
								case 19:
									goto IL_0137;
								case 20:
								case 21:
								case 22:
									goto IL_014c;
								case 24:
								case 25:
									goto IL_015d;
								case 26:
									goto IL_01ba;
								case 27:
									goto IL_01e3;
								case 28:
									goto IL_01f2;
								case 29:
									goto IL_0202;
								case 30:
									goto IL_0212;
								case 31:
									goto IL_022c;
								case 32:
									goto IL_0240;
								case 33:
									goto IL_0250;
								case 34:
									goto IL_0260;
								case 35:
									goto IL_027d;
								case 37:
									goto IL_0298;
								case 38:
									goto IL_02d1;
								case 40:
									goto IL_02e9;
								case 41:
									goto IL_0306;
								case 36:
								case 39:
								case 42:
								case 43:
								case 44:
									goto IL_031b;
								case 45:
									goto IL_0338;
								case 46:
									goto IL_0369;
								case 47:
									goto IL_0393;
								case 48:
									goto IL_03bd;
								case 49:
									goto IL_03d1;
								case 50:
									goto IL_03e5;
								case 53:
									goto IL_03fe;
								case 54:
									goto IL_0415;
								case 55:
									goto IL_0421;
								case 56:
									goto IL_0431;
								case 57:
									goto IL_0447;
								case 58:
									goto IL_0453;
								case 59:
									goto IL_0456;
								case 60:
									goto IL_0462;
								case 61:
									goto IL_0472;
								case 62:
									goto IL_0488;
								case 63:
									goto IL_0494;
								case 64:
									goto IL_0497;
								case 65:
									goto IL_04ac;
								case 66:
									goto IL_04be;
								case 67:
									goto IL_04db;
								case 70:
									goto IL_04e7;
								case 71:
									goto IL_04fb;
								case 72:
									goto IL_0518;
								case 23:
								case 51:
								case 52:
								case 68:
								case 69:
								case 73:
								case 74:
									goto IL_0528;
								case 75:
									goto IL_0532;
								case 76:
									goto end_IL_0000_3;
								case 78:
									num = 78;
									modErrorHandling.ErrorHandler("Internal.typevtcombo(Index)");
									goto case 79;
								case 79:
									num = 79;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 6:
								case 77:
								case 80:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_0532:
						num = 75;
						internalBase = null;
						break;
						IL_0010:
						num = 4;
						EnableHelpButton();
						goto IL_0019;
						IL_0019:
						num = 5;
						if (mdlSulcolGlobals.gIgnoreEvents)
						{
							goto end_IL_0000;
						}
						goto IL_0028;
						IL_0028:
						num = 8;
						RenderLabels();
						goto IL_0031;
						IL_0031:
						num = 9;
						SetControlsVisibility();
						goto IL_003b;
						IL_003b:
						num = 10;
						aVTType = cboInternalType.Text;
						aDripPointDensityCombo = cboDripPointDensity;
						aQualityCombo = cboQuality;
						mdlInternalsCalc.refresh_vdquacombo(ref aVTType, ref aDripPointDensityCombo, ref aQualityCombo);
						cboQuality = aQualityCombo;
						cboDripPointDensity = aDripPointDensityCombo;
						goto IL_0074;
						IL_0074:
						num = 11;
						if (Operators.CompareString(cboDripPointDensity.Text, "", TextCompare: false) == 0)
						{
							goto IL_0091;
						}
						goto IL_00a1;
						IL_0091:
						num = 12;
						cboDripPointDensity.SelectedIndex = 0;
						goto IL_00a1;
						IL_00a1:
						num = 14;
						if (Operators.CompareString(cboInternalType.Text, "NONE", TextCompare: false) != 0)
						{
							goto IL_00c1;
						}
						goto IL_014c;
						IL_00c1:
						num = 15;
						if (Operators.CompareString(cboMaterial.Text, "NONE", TextCompare: false) == 0)
						{
							goto IL_00de;
						}
						goto IL_0118;
						IL_00de:
						num = 16;
						mInternal.Material.RawValue = mMaterialProvider.get_InternalMaterials(mSection.GeometryData.MaterialType.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
						goto IL_0118;
						IL_0118:
						num = 18;
						if (Conversions.ToDouble(txtNoOfMC.Text) == 0.0)
						{
							goto IL_0137;
						}
						goto IL_014c;
						IL_0137:
						num = 19;
						txtNoOfMC.Text = Conversions.ToString(1);
						goto IL_014c;
						IL_014c:
						num = 22;
						text = cboInternalType.Text;
						goto IL_015d;
						IL_015d:
						num = 25;
						switch (text)
						{
						case "VSL":
						case "VSI":
						case "VSH":
						case "VSIR":
						case "VST":
							break;
						default:
							goto IL_03fe;
						}
						goto IL_01ba;
						IL_03fe:
						num = 53;
						if (Operators.CompareString(text, "NONE", TextCompare: false) == 0)
						{
							goto IL_0415;
						}
						goto IL_04e7;
						IL_0415:
						num = 54;
						comboBox = cboDripPointDensity;
						goto IL_0421;
						IL_0421:
						num = 55;
						comboBox.Items.Clear();
						goto IL_0431;
						IL_0431:
						num = 56;
						comboBox.Items.Add("0");
						goto IL_0447;
						IL_0447:
						num = 57;
						comboBox.SelectedIndex = 0;
						goto IL_0453;
						IL_0453:
						comboBox = null;
						goto IL_0456;
						IL_0456:
						num = 59;
						comboBox2 = cboQuality;
						goto IL_0462;
						IL_0462:
						num = 60;
						comboBox2.Items.Clear();
						goto IL_0472;
						IL_0472:
						num = 61;
						comboBox2.Items.Add("NONE");
						goto IL_0488;
						IL_0488:
						num = 62;
						comboBox2.SelectedIndex = 0;
						goto IL_0494;
						IL_0494:
						comboBox2 = null;
						goto IL_0497;
						IL_0497:
						num = 64;
						txtNoOfMC.Text = Conversions.ToString(0);
						goto IL_04ac;
						IL_04ac:
						num = 65;
						if (mSection.SectionType == CSection.eSectionType.stPacking)
						{
							goto IL_04be;
						}
						goto IL_0528;
						IL_04be:
						num = 66;
						ctrlBlend.BlendIn(fraHeights, fraDistributor);
						goto IL_04db;
						IL_04db:
						num = 67;
						ShowCorrectPicture();
						goto IL_0528;
						IL_04e7:
						num = 70;
						if (Operators.CompareString(text, "VRD", TextCompare: false) == 0)
						{
							goto IL_04fb;
						}
						goto IL_0528;
						IL_04fb:
						num = 71;
						ctrlBlend.BlendIn(fraVR, fraDistributor);
						goto IL_0518;
						IL_0518:
						num = 72;
						cboQuality.SelectedIndex = 1;
						goto IL_0528;
						IL_01ba:
						num = 26;
						aVTType = cboInternalType.Text;
						aQualityCombo = cboDesign;
						mdlInternalsCalc.refresh_vsdesigncombo(ref aVTType, ref aQualityCombo);
						cboDesign = aQualityCombo;
						goto IL_01e3;
						IL_01e3:
						num = 27;
						mDesignGui.ReInit();
						goto IL_01f2;
						IL_01f2:
						num = 28;
						cboQuality.SelectedIndex = 0;
						goto IL_0202;
						IL_0202:
						num = 29;
						cboDripPointDensity.SelectedIndex = 1;
						goto IL_0212;
						IL_0212:
						num = 30;
						if (Strings.Len(cboDesign.Text) == 0)
						{
							goto IL_022c;
						}
						goto IL_031b;
						IL_022c:
						num = 31;
						cboDesign.Text = "NONE";
						goto IL_0240;
						IL_0240:
						num = 32;
						chkHasMixingSystem.CheckState = CheckState.Unchecked;
						goto IL_0250;
						IL_0250:
						num = 33;
						chkIsFoamingSystem.CheckState = CheckState.Unchecked;
						goto IL_0260;
						IL_0260:
						num = 34;
						if (Operators.CompareString(cboInternalType.Text, "VSL", TextCompare: false) == 0)
						{
							goto IL_027d;
						}
						goto IL_0298;
						IL_027d:
						num = 35;
						txtFreeArea.Text = Conversions.ToString(30);
						goto IL_031b;
						IL_0298:
						num = 37;
						if ((Operators.CompareString(cboInternalType.Text, "VSI", TextCompare: false) == 0) | (Operators.CompareString(cboInternalType.Text, "VST", TextCompare: false) == 0))
						{
							goto IL_02d1;
						}
						goto IL_02e9;
						IL_02d1:
						num = 38;
						txtFreeArea.Text = Conversions.ToString(15);
						goto IL_031b;
						IL_02e9:
						num = 40;
						if (Operators.CompareString(cboInternalType.Text, "VSH", TextCompare: false) == 0)
						{
							goto IL_0306;
						}
						goto IL_031b;
						IL_0306:
						num = 41;
						txtFreeArea.Text = Conversions.ToString(5);
						goto IL_031b;
						IL_031b:
						num = 44;
						ctrlBlend.BlendIn(fraVS, fraDistributor);
						goto IL_0338;
						IL_0338:
						num = 45;
						if ((Operators.CompareString(cboInternalType.Text, "VST", TextCompare: false) == 0) & !mSection.isFirst())
						{
							goto IL_0369;
						}
						goto IL_0528;
						IL_0369:
						num = 46;
						internalBase = (InternalBase)mSection.PrevSection.SectionInternals.Internals[Conversions.ToString(1)];
						goto IL_0393;
						IL_0393:
						num = 47;
						internalBase2 = (InternalBase)mSection.PrevSection.SectionInternals.Internals[Conversions.ToString(2)];
						goto IL_03bd;
						IL_03bd:
						num = 48;
						internalBase.InternalType.RawValue = "NONE";
						goto IL_03d1;
						IL_03d1:
						num = 49;
						internalBase.Material.RawValue = "NONE";
						goto IL_03e5;
						IL_03e5:
						num = 50;
						internalBase2.InternalType.RawValue = "TEG";
						goto IL_0528;
						IL_0528:
						num = 74;
						DoCalculation();
						goto IL_0532;
						end_IL_0000_3:
						break;
					}
					num = 76;
					internalBase2 = null;
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1728;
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

		public void MakeRecommendation(CInternalVars iv)
		{
			if (mSection.SectionType != CSection.eSectionType.stTRAY || iv.sec != 1)
			{
				return;
			}
			double maxClearanceLength = mdlInternalsCalc.GetMaxClearanceLength(mSection);
			if (maxClearanceLength < 1500.0)
			{
				if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) < 3)
				{
					iv.vt_txt_f = "LTE";
				}
				else
				{
					iv.vt_txt_f = "LTT";
				}
				return;
			}
			if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) < 3)
			{
				iv.vt_txt_f = "LTS";
			}
			else
			{
				iv.vt_txt_f = "LTH";
			}
			iv.vt_mat_txt_f = iv.mat_packf;
		}

		private void RenderLabels()
		{
			string left = cboInternalType.Text;
			if (Operators.CompareString(left, "VRD", TextCompare: false) == 0)
			{
				lblHoleDiam.Text = "# nozzle [...]";
				mHoleDiamGui.Init(mDirstributorResult.HoleDensityForVRD, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDHole).ConnectUnitTypeLabel(lblHoleDiam);
				cboDripPointDensity.Enabled = false;
				cboQuality.Enabled = false;
			}
			else
			{
				lblHoleDiam.Text = "Hole diam [...]";
				mHoleDiamGui.Init(mDirstributorResult.HoleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDHole).ConnectUnitTypeLabel(lblHoleDiam);
				cboDripPointDensity.Enabled = true;
				cboQuality.Enabled = true;
			}
		}

		private void SetControlsVisibility()
		{
			switch (cboInternalType.Text)
			{
			case "VSL":
			case "VSI":
			case "VSH":
			case "VSIR":
			case "VST":
				lblDp.Visible = true;
				txtDp.Visible = true;
				lblBeam.Visible = true;
				txtNoOfBeams.Visible = true;
				txtBeamType.Visible = true;
				break;
			default:
				lblDp.Visible = false;
				txtDp.Visible = false;
				lblBeam.Visible = false;
				txtNoOfBeams.Visible = false;
				txtBeamType.Visible = false;
				break;
			}
		}

		private void EnableHelpButton()
		{
			cmdDistributorType.Enabled = true;
			if (mDistributorDictionary != null && Operators.CompareString(mDistributorDictionary[cboInternalType.Text], "", TextCompare: false) == 0)
			{
				cmdDistributorType.Enabled = false;
			}
		}

		private void ShowHelpButton(bool aShow)
		{
			cmdDistributorType.Visible = aShow;
		}

		private void cboInternalType_Leave(object eventSender, EventArgs eventArgs)
		{
			UpdateInternalType();
			DoCalculation();
		}

		private void cboMaterial_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void cboQuality_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void cmdDistributorType_Click(object eventSender, EventArgs eventArgs)
		{
			string text = mDistributorDictionary[cboInternalType.Text];
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				mdlSulcolGlobals.ShowHelp(text);
			}
		}

		private void Value_Changed(object aSender, EventArgs aEventArgs)
		{
			DoCalculation();
		}

		private void mDiameter_Changed(object aSender, EventArgs aEventArgs)
		{
			FillTypeCombo();
		}

		private void mFoulingGui_Click()
		{
			CInternalVars iv = mSection.GetInternalVars();
			mdlInternalsCalc.MakeDistributorRecommendation(ref iv);
			iv.WriteBack();
			iv = null;
		}

		private void ShowCorrectPicture()
		{
			imgHeights.Image = HeightsImageList.Images[0];
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			ctrlBlend.BlendOut();
			DoCalculation();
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

		private void mNozzleDiameterGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mTypeGui_Click()
		{
			UpdateInternalType();
			if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				mInternal.Material.RawValue = "NONE";
			}
			FillMaterialCombo();
		}

		private void txtHeight1_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtHeight2_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLmax_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLmin_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLSL_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtNoOfMC_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void DoCalculation()
		{
			RenderLabels();
			if (mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				mErrorHandler.ResetErrors(new Control[8] { cboInternalType, cboMaterial, txtLSL, cboQuality, cboDripPointDensity, txtNoOfMC, txtLmin, txtLmax });
				mdlInternalsCalc.CalculateInternals(mSection);
				DisplayAccumulatedErrorsAndWarnings();
			}
			CalculationDoneEvent?.Invoke(this, null);
		}

		private void DisplayAccumulatedErrorsAndWarnings()
		{
			if (mTypeGui != null)
			{
				mTypeGui.DisplayErrorOrWarning();
				mMaterialGui.DisplayErrorOrWarning();
				mLslGui.DisplayErrorOrWarning();
				mQualityGui.DisplayErrorOrWarning();
				mDripPointDensityGui.DisplayErrorOrWarning();
				mNoOfMCGui.DisplayErrorOrWarning();
				mLminGui.DisplayErrorOrWarning();
				mLmaxGui.DisplayErrorOrWarning();
			}
		}

		public void DoDisposing()
		{
			DisposeGuiValues();
			mDiameter = null;
			mFeedLiquid = null;
			mClearanceLengthSide = null;
			mClearanceLengthCenter = null;
			mClearanceLengthOffCenterInbord = null;
			mClearanceLengthOffcenterOutboard = null;
			mErrorHandler = null;
			mSection = null;
			mInternal = null;
			mInternalResult = null;
			mDistributor = null;
			mDirstributorResult = null;
			mDistributorDictionary = null;
			mMaterialProvider = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mTypeGui);
			mTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mMaterialGui);
			mMaterialGui = null;
			ClassExtensions.DisposeIfNotNothing(mQualityGui);
			mQualityGui = null;
			ClassExtensions.DisposeIfNotNothing(mDripPointDensityGui);
			mDripPointDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mLslGui);
			mLslGui = null;
			ClassExtensions.DisposeIfNotNothing(mLminGui);
			mLminGui = null;
			ClassExtensions.DisposeIfNotNothing(mLmaxGui);
			mLmaxGui = null;
			ClassExtensions.DisposeIfNotNothing(mLminAbsGui);
			mLminAbsGui = null;
			ClassExtensions.DisposeIfNotNothing(mLmaxAbsGui);
			mLmaxAbsGui = null;
			ClassExtensions.DisposeIfNotNothing(mNoOfMCGui);
			mNoOfMCGui = null;
			ClassExtensions.DisposeIfNotNothing(mSupplyGui);
			mSupplyGui = null;
			ClassExtensions.DisposeIfNotNothing(mFoulingGui);
			mFoulingGui = null;
			ClassExtensions.DisposeIfNotNothing(mDesignedGui);
			mDesignGui = null;
			ClassExtensions.DisposeIfNotNothing(mFalseDCGUI);
			mFalseDCGUI = null;
			ClassExtensions.DisposeIfNotNothing(mFreeAreaGui);
			mFreeAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mIsFoamingSystemGui);
			mIsFoamingSystemGui = null;
			ClassExtensions.DisposeIfNotNothing(mHasMixingSystemGui);
			mHasMixingSystemGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightOverPackingGui);
			mHeightOverPackingGui = null;
			ClassExtensions.DisposeIfNotNothing(mOverlapGui);
			mOverlapGui = null;
			ClassExtensions.DisposeIfNotNothing(mNozzleType);
			mNozzleType = null;
			ClassExtensions.DisposeIfNotNothing(mHeight1Gui);
			mHeight1Gui = null;
			ClassExtensions.DisposeIfNotNothing(mHeight2Gui);
			mHeight2Gui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedTypeGui);
			mLiquidFeedTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mNozzleDiameterGui);
			mNozzleDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightGui);
			mHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeightGui);
			mWeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mHoleDiamGui);
			mHoleDiamGui = null;
			ClassExtensions.DisposeIfNotNothing(mDpGui);
			mDpGui = null;
			ClassExtensions.DisposeIfNotNothing(mConstFactorGui);
			mConstFactorGui = null;
			ClassExtensions.DisposeIfNotNothing(mNumberOfBeamsGui);
			mNumberOfBeamsGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamTypeGui);
			mBeamTypeGui = null;
		}

		private void ctlDistributor_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
