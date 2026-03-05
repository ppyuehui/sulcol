using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmPackingGeomDetails : Form, IGeometryDetail
	{
		private enum ePackRowInGrid
		{
			FF = 1,
			LL,
			CAP,
			PRESS_DRP,
			HOLD_UP,
			DP_SECT
		}

		public enum eCaseColumnInGrid
		{
			DesignTop = 1,
			DesignBottom,
			MaxTop,
			MaxBottom,
			MinTop,
			MinBottom
		}

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("ctlSectionChooser")]
		private ctlItemChooser _ctlSectionChooser;

		[AccessedThroughProperty("ctrlStreams")]
		private ctlStreamsNew _ctrlStreams;

		[AccessedThroughProperty("ctlSupport")]
		private ctlSupport _ctlSupport;

		[AccessedThroughProperty("ctlCollector")]
		private ctlCollector _ctlCollector;

		[AccessedThroughProperty("ctlDistributor")]
		private ctlDistributor _ctlDistributor;

		[AccessedThroughProperty("fraInternals")]
		private Panel _fraInternals;

		[AccessedThroughProperty("txtCatalystSize")]
		private TextBox _txtCatalystSize;

		[AccessedThroughProperty("txtCatalystPopsity")]
		private TextBox _txtCatalystPopsity;

		[AccessedThroughProperty("lblSize")]
		private Label _lblSize;

		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		[AccessedThroughProperty("LabelCatalystProperties")]
		private Label _LabelCatalystProperties;

		[AccessedThroughProperty("fraKSP11_12")]
		private GroupBox _fraKSP11_12;

		[AccessedThroughProperty("txtNoOfM250XLayers")]
		private TextBox _txtNoOfM250XLayers;

		[AccessedThroughProperty("lblNoOfM250XLayers")]
		private Label _lblNoOfM250XLayers;

		[AccessedThroughProperty("fraOF_C_36")]
		private GroupBox _fraOF_C_36;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("fraCalculatedOutput")]
		private GroupBox _fraCalculatedOutput;

		[AccessedThroughProperty("cmdPackingType")]
		private Button _cmdPackingType;

		[AccessedThroughProperty("cmdInternals")]
		private Button _cmdInternals;

		[AccessedThroughProperty("cmdCapacityDiagram")]
		private Button _cmdCapacityDiagram;

		[AccessedThroughProperty("chkHalfHeight")]
		private CheckBox _chkHalfHeight;

		[AccessedThroughProperty("txtReserveHeight")]
		private TextBox _txtReserveHeight;

		[AccessedThroughProperty("ctlFlowMultiplier")]
		private ctlMultiplierLblAbove _ctlFlowMultiplier;

		[AccessedThroughProperty("txtFluidName")]
		private TextBox _txtFluidName;

		[AccessedThroughProperty("optMaterial_DIN")]
		private RadioButton _optMaterial_DIN;

		[AccessedThroughProperty("optMaterial_AISI")]
		private RadioButton _optMaterial_AISI;

		[AccessedThroughProperty("txtHeight")]
		private TextBox _txtHeight;

		[AccessedThroughProperty("cmdGeometryPopup")]
		private Button _cmdGeometryPopup;

		[AccessedThroughProperty("cmdFluidPopup")]
		private Button _cmdFluidPopup;

		[AccessedThroughProperty("cboFluidNames")]
		private ComboBox _cboFluidNames;

		[AccessedThroughProperty("cboSheetThickness")]
		private ComboBox _cboSheetThickness;

		[AccessedThroughProperty("txtDiameter")]
		private TextBox _txtDiameter;

		[AccessedThroughProperty("txtNTSMExpected")]
		private TextBox _txtNTSMExpected;

		[AccessedThroughProperty("txtNTS")]
		private TextBox _txtNTS;

		[AccessedThroughProperty("cboMaterial")]
		private ComboBox _cboMaterial;

		[AccessedThroughProperty("cboPackingType")]
		private ComboBox _cboPackingType;

		[AccessedThroughProperty("cboGeomName")]
		private ComboBox _cboGeomName;

		[AccessedThroughProperty("lblReserveHeight")]
		private Label _lblReserveHeight;

		[AccessedThroughProperty("lblDiameter")]
		private Label _lblDiameter;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblSheetThickness")]
		private Label _lblSheetThickness;

		[AccessedThroughProperty("lblNTSMHETP")]
		private Label _lblNTSMHETP;

		[AccessedThroughProperty("LabelNTSreq")]
		private Label _LabelNTSreq;

		[AccessedThroughProperty("LabelMaterial")]
		private Label _LabelMaterial;

		[AccessedThroughProperty("LabelPackingType")]
		private Label _LabelPackingType;

		[AccessedThroughProperty("lblGeometryBase")]
		private Label _lblGeometryBase;

		[AccessedThroughProperty("lblFluidDefinition")]
		private Label _lblFluidDefinition;

		[AccessedThroughProperty("fraParameterSelection")]
		private GroupBox _fraParameterSelection;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("grdResPacking")]
		private GridViewAsFPSpread _grdResPacking;

		[AccessedThroughProperty("pnlNavigation")]
		private Panel _pnlNavigation;

		[AccessedThroughProperty("grdResPackingSummary")]
		private GridViewAsFPSpread _grdResPackingSummary;

		[AccessedThroughProperty("mnuGeometryPopup")]
		private ContextMenuStrip _mnuGeometryPopup;

		[AccessedThroughProperty("mnuGeometryPopupNew")]
		private ToolStripMenuItem _mnuGeometryPopupNew;

		[AccessedThroughProperty("mnuGeometryPopupRename")]
		private ToolStripMenuItem _mnuGeometryPopupRename;

		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		[AccessedThroughProperty("colDesTop")]
		private DataGridViewTextBoxColumn _colDesTop;

		[AccessedThroughProperty("colDesignBtm")]
		private DataGridViewTextBoxColumn _colDesignBtm;

		[AccessedThroughProperty("colMaxTop")]
		private DataGridViewTextBoxColumn _colMaxTop;

		[AccessedThroughProperty("colMaxBtm")]
		private DataGridViewTextBoxColumn _colMaxBtm;

		[AccessedThroughProperty("colMinTop")]
		private DataGridViewTextBoxColumn _colMinTop;

		[AccessedThroughProperty("colMinBtm")]
		private DataGridViewTextBoxColumn _colMinBtm;

		[AccessedThroughProperty("colDesign")]
		private DataGridViewTextBoxColumn _colDesign;

		[AccessedThroughProperty("colMax")]
		private DataGridViewTextBoxColumn _colMax;

		[AccessedThroughProperty("colMin")]
		private DataGridViewTextBoxColumn _colMin;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("pnlNts")]
		private Panel _pnlNts;

		private CSection mSection;

		private CGUIValue mDiameterGui;

		[AccessedThroughProperty("mPackingTypeGui")]
		private CStringGuiValue _mPackingTypeGui;

		private CStringGuiValue mMaterialTypeGui;

		private CGUIValue mHeightGui;

		private CGUIValue mReserveHeightGui;

		private CGUIValue mNTSGui;

		private CGUIValue mNTSMGui;

		private CGUIValue mCatalystSizeGui;

		private CGUIValue mCatalystPorosityGui;

		private CGUIValue mNoOfM250XLayersGui;

		private CGUIValue mThicknessGui;

		private CBoolGuiValue mHasHalfHeightGui;

		private CGUIValueConnector mHeightNTSMConnector;

		private bool mIgnoreEvents;

		private CUnitTypeModel mUnitTypeModel;

		[AccessedThroughProperty("mMaterialProvider")]
		private CMaterialProvider _mMaterialProvider;

		[AccessedThroughProperty("mNoNts")]
		private CBoolValue _mNoNts;

		[AccessedThroughProperty("mNTSMHETPProperty")]
		private CProperty _mNTSMHETPProperty;

		private IErrorHandlerStrategy mErrorHandler;

		private bool mPackingTypeChanging;

		private bool mCalcHeight;

		private Dictionary<string, string> mDeviceTypeDictionary;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024Dispose_002420112_0024fTerminateCalled;

		public virtual ctlItemChooser ctlSectionChooser
		{
			get
			{
				return _ctlSectionChooser;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlItemChooser.ChoosePrevEventHandler obj = ctlSectionChooser_ChoosePrev;
				ctlItemChooser.ChooseNextEventHandler obj2 = ctlSectionChooser_ChooseNext;
				ctlItemChooser.ChooseLastEventHandler obj3 = ctlSectionChooser_ChooseLast;
				ctlItemChooser.ChooseFirstEventHandler obj4 = ctlSectionChooser_ChooseFirst;
				if (_ctlSectionChooser != null)
				{
					_ctlSectionChooser.ChoosePrev -= obj;
					_ctlSectionChooser.ChooseNext -= obj2;
					_ctlSectionChooser.ChooseLast -= obj3;
					_ctlSectionChooser.ChooseFirst -= obj4;
				}
				_ctlSectionChooser = value;
				if (_ctlSectionChooser != null)
				{
					_ctlSectionChooser.ChoosePrev += obj;
					_ctlSectionChooser.ChooseNext += obj2;
					_ctlSectionChooser.ChooseLast += obj3;
					_ctlSectionChooser.ChooseFirst += obj4;
				}
			}
		}

		public virtual ctlStreamsNew ctrlStreams
		{
			get
			{
				return _ctrlStreams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctrlStreams = value;
			}
		}

		public virtual ctlSupport ctlSupport
		{
			get
			{
				return _ctlSupport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlSupport = value;
			}
		}

		public virtual ctlCollector ctlCollector
		{
			get
			{
				return _ctlCollector;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlCollector = value;
			}
		}

		public virtual ctlDistributor ctlDistributor
		{
			get
			{
				return _ctlDistributor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlDistributor = value;
			}
		}

		public virtual Panel fraInternals
		{
			get
			{
				return _fraInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraInternals = value;
			}
		}

		public virtual TextBox txtCatalystSize
		{
			get
			{
				return _txtCatalystSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCatalystSize = value;
			}
		}

		public virtual TextBox txtCatalystPopsity
		{
			get
			{
				return _txtCatalystPopsity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCatalystPopsity = value;
			}
		}

		public virtual Label lblSize
		{
			get
			{
				return _lblSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSize = value;
			}
		}

		public virtual Label Label8
		{
			get
			{
				return _Label8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label8 = value;
			}
		}

		public virtual Label LabelCatalystProperties
		{
			get
			{
				return _LabelCatalystProperties;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelCatalystProperties = value;
			}
		}

		public virtual GroupBox fraKSP11_12
		{
			get
			{
				return _fraKSP11_12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraKSP11_12 = value;
			}
		}

		public virtual TextBox txtNoOfM250XLayers
		{
			get
			{
				return _txtNoOfM250XLayers;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNoOfM250XLayers = value;
			}
		}

		public virtual Label lblNoOfM250XLayers
		{
			get
			{
				return _lblNoOfM250XLayers;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNoOfM250XLayers = value;
			}
		}

		public virtual GroupBox fraOF_C_36
		{
			get
			{
				return _fraOF_C_36;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraOF_C_36 = value;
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

		public virtual Label Label2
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

		public virtual Label Label4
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

		public virtual GroupBox fraCalculatedOutput
		{
			get
			{
				return _fraCalculatedOutput;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCalculatedOutput = value;
			}
		}

		public virtual Button cmdPackingType
		{
			get
			{
				return _cmdPackingType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPackingType_Click;
				if (_cmdPackingType != null)
				{
					_cmdPackingType.Click -= value2;
				}
				_cmdPackingType = value;
				if (_cmdPackingType != null)
				{
					_cmdPackingType.Click += value2;
				}
			}
		}

		public virtual Button cmdInternals
		{
			get
			{
				return _cmdInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdInternals_Click;
				if (_cmdInternals != null)
				{
					_cmdInternals.Click -= value2;
				}
				_cmdInternals = value;
				if (_cmdInternals != null)
				{
					_cmdInternals.Click += value2;
				}
			}
		}

		public virtual Button cmdCapacityDiagram
		{
			get
			{
				return _cmdCapacityDiagram;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCapacityDiagram_Click;
				if (_cmdCapacityDiagram != null)
				{
					_cmdCapacityDiagram.Click -= value2;
				}
				_cmdCapacityDiagram = value;
				if (_cmdCapacityDiagram != null)
				{
					_cmdCapacityDiagram.Click += value2;
				}
			}
		}

		public virtual CheckBox chkHalfHeight
		{
			get
			{
				return _chkHalfHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkHalfHeight = value;
			}
		}

		public virtual TextBox txtReserveHeight
		{
			get
			{
				return _txtReserveHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtReserveHeight = value;
			}
		}

		public virtual ctlMultiplierLblAbove ctlFlowMultiplier
		{
			get
			{
				return _ctlFlowMultiplier;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlMultiplierLblAbove.MinButtonClickEventHandler obj = ctlFlowMultiplier_MinButtonClick;
				ctlMultiplierLblAbove.MaxButtonClickEventHandler obj2 = ctlFlowMultiplier_MaxButtonClick;
				ctlMultiplierLblAbove.ChangedEventHandler obj3 = ctlFlowMultiplier_Changed;
				if (_ctlFlowMultiplier != null)
				{
					_ctlFlowMultiplier.MinButtonClick -= obj;
					_ctlFlowMultiplier.MaxButtonClick -= obj2;
					_ctlFlowMultiplier.Changed -= obj3;
				}
				_ctlFlowMultiplier = value;
				if (_ctlFlowMultiplier != null)
				{
					_ctlFlowMultiplier.MinButtonClick += obj;
					_ctlFlowMultiplier.MaxButtonClick += obj2;
					_ctlFlowMultiplier.Changed += obj3;
				}
			}
		}

		public virtual TextBox txtFluidName
		{
			get
			{
				return _txtFluidName;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFluidName = value;
			}
		}

		public virtual RadioButton optMaterial_DIN
		{
			get
			{
				return _optMaterial_DIN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optMaterial_DIN_CheckedChanged;
				if (_optMaterial_DIN != null)
				{
					_optMaterial_DIN.CheckedChanged -= value2;
				}
				_optMaterial_DIN = value;
				if (_optMaterial_DIN != null)
				{
					_optMaterial_DIN.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optMaterial_AISI
		{
			get
			{
				return _optMaterial_AISI;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optMaterial_AISI_CheckedChanged;
				if (_optMaterial_AISI != null)
				{
					_optMaterial_AISI.CheckedChanged -= value2;
				}
				_optMaterial_AISI = value;
				if (_optMaterial_AISI != null)
				{
					_optMaterial_AISI.CheckedChanged += value2;
				}
			}
		}

		public virtual TextBox txtHeight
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

		public virtual Button cmdGeometryPopup
		{
			get
			{
				return _cmdGeometryPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdGeometryPopup_Click;
				if (_cmdGeometryPopup != null)
				{
					_cmdGeometryPopup.Click -= value2;
				}
				_cmdGeometryPopup = value;
				if (_cmdGeometryPopup != null)
				{
					_cmdGeometryPopup.Click += value2;
				}
			}
		}

		public virtual Button cmdFluidPopup
		{
			get
			{
				return _cmdFluidPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdFluidPopup_Click;
				if (_cmdFluidPopup != null)
				{
					_cmdFluidPopup.Click -= value2;
				}
				_cmdFluidPopup = value;
				if (_cmdFluidPopup != null)
				{
					_cmdFluidPopup.Click += value2;
				}
			}
		}

		public virtual ComboBox cboFluidNames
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

		public virtual ComboBox cboSheetThickness
		{
			get
			{
				return _cboSheetThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSheetThickness = value;
			}
		}

		public virtual TextBox txtDiameter
		{
			get
			{
				return _txtDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDiameter = value;
			}
		}

		public virtual TextBox txtNTSMExpected
		{
			get
			{
				return _txtNTSMExpected;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNTSMExpected = value;
			}
		}

		public virtual TextBox txtNTS
		{
			get
			{
				return _txtNTS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNTS = value;
			}
		}

		public virtual ComboBox cboMaterial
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

		public virtual ComboBox cboPackingType
		{
			get
			{
				return _cboPackingType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = cboPackingType_KeyDown;
				EventHandler value3 = cboPackingType_TextChanged;
				if (_cboPackingType != null)
				{
					_cboPackingType.KeyDown -= value2;
					_cboPackingType.TextChanged -= value3;
				}
				_cboPackingType = value;
				if (_cboPackingType != null)
				{
					_cboPackingType.KeyDown += value2;
					_cboPackingType.TextChanged += value3;
				}
			}
		}

		public virtual ComboBox cboGeomName
		{
			get
			{
				return _cboGeomName;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboGeomName_SelectedIndexChanged;
				if (_cboGeomName != null)
				{
					_cboGeomName.SelectedIndexChanged -= value2;
				}
				_cboGeomName = value;
				if (_cboGeomName != null)
				{
					_cboGeomName.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual Label lblReserveHeight
		{
			get
			{
				return _lblReserveHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblReserveHeight = value;
			}
		}

		public virtual Label lblDiameter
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

		public virtual Label lblHeight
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

		public virtual Label lblSheetThickness
		{
			get
			{
				return _lblSheetThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSheetThickness = value;
			}
		}

		public virtual Label lblNTSMHETP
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

		public virtual Label LabelNTSreq
		{
			get
			{
				return _LabelNTSreq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelNTSreq = value;
			}
		}

		public virtual Label LabelMaterial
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

		public virtual Label LabelPackingType
		{
			get
			{
				return _LabelPackingType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelPackingType = value;
			}
		}

		public virtual Label lblGeometryBase
		{
			get
			{
				return _lblGeometryBase;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGeometryBase = value;
			}
		}

		public virtual Label lblFluidDefinition
		{
			get
			{
				return _lblFluidDefinition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFluidDefinition = value;
			}
		}

		public virtual GroupBox fraParameterSelection
		{
			get
			{
				return _fraParameterSelection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraParameterSelection = value;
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

		internal virtual GridViewAsFPSpread grdResPacking
		{
			get
			{
				return _grdResPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = grdResPacking_MouseMoveEvent;
				if (_grdResPacking != null)
				{
					_grdResPacking.MouseMove -= value2;
				}
				_grdResPacking = value;
				if (_grdResPacking != null)
				{
					_grdResPacking.MouseMove += value2;
				}
			}
		}

		internal virtual Panel pnlNavigation
		{
			get
			{
				return _pnlNavigation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlNavigation = value;
			}
		}

		internal virtual GridViewAsFPSpread grdResPackingSummary
		{
			get
			{
				return _grdResPackingSummary;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = grdResPackingSummary_MouseMoveEvent;
				if (_grdResPackingSummary != null)
				{
					_grdResPackingSummary.MouseMove -= value2;
				}
				_grdResPackingSummary = value;
				if (_grdResPackingSummary != null)
				{
					_grdResPackingSummary.MouseMove += value2;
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

		internal virtual Panel Panel1
		{
			get
			{
				return _Panel1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Panel1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colDesTop
		{
			get
			{
				return _colDesTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colDesTop = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colDesignBtm
		{
			get
			{
				return _colDesignBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colDesignBtm = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMaxTop
		{
			get
			{
				return _colMaxTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMaxTop = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMaxBtm
		{
			get
			{
				return _colMaxBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMaxBtm = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMinTop
		{
			get
			{
				return _colMinTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMinTop = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMinBtm
		{
			get
			{
				return _colMinBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMinBtm = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colDesign
		{
			get
			{
				return _colDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colDesign = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMax
		{
			get
			{
				return _colMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMax = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colMin
		{
			get
			{
				return _colMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colMin = value;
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

		internal virtual Panel pnlNts
		{
			get
			{
				return _pnlNts;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlNts = value;
			}
		}

		private virtual CStringGuiValue mPackingTypeGui
		{
			get
			{
				return _mPackingTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mPackingTypeGui_Click;
				if (_mPackingTypeGui != null)
				{
					_mPackingTypeGui.Click -= obj;
				}
				_mPackingTypeGui = value;
				if (_mPackingTypeGui != null)
				{
					_mPackingTypeGui.Click += obj;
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

		public CSection section
		{
			get
			{
				return mSection;
			}
			set
			{
				bool flag = mIgnoreEvents;
				mIgnoreEvents = true;
				SuspendLayout();
				mSection = value;
				SetFormCaption(mSection);
				ctlFlowMultiplier.FlowMultiplier = mSection.PackingGeometryData.FlowMultiplier;
				InitComponents();
				mIgnoreEvents = flag;
				HandleNtsVisibility();
				DoCalculation();
				ResumeLayout();
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_0024STATIC_0024Dispose_002420112_0024fTerminateCalled)
				{
					_0024STATIC_0024Dispose_002420112_0024fTerminateCalled = true;
				}
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmPackingGeomDetails));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			Sulzer.Sultech.SultechBo.CFlowMultiplier cFlowMultiplier = new Sulzer.Sultech.SultechBo.CFlowMultiplier();
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdPackingType = new System.Windows.Forms.Button();
			this.cmdInternals = new System.Windows.Forms.Button();
			this.cmdCapacityDiagram = new System.Windows.Forms.Button();
			this.optMaterial_DIN = new System.Windows.Forms.RadioButton();
			this.optMaterial_AISI = new System.Windows.Forms.RadioButton();
			this.txtHeight = new System.Windows.Forms.TextBox();
			this.cmdFluidPopup = new System.Windows.Forms.Button();
			this.cboFluidNames = new System.Windows.Forms.ComboBox();
			this.cboSheetThickness = new System.Windows.Forms.ComboBox();
			this.txtDiameter = new System.Windows.Forms.TextBox();
			this.txtNTSMExpected = new System.Windows.Forms.TextBox();
			this.txtNTS = new System.Windows.Forms.TextBox();
			this.cboMaterial = new System.Windows.Forms.ComboBox();
			this.cboPackingType = new System.Windows.Forms.ComboBox();
			this.cboGeomName = new System.Windows.Forms.ComboBox();
			this.fraInternals = new System.Windows.Forms.Panel();
			this.ctrlStreams = new Sulzer.Sultech.Controls.ctlStreamsNew();
			this.ctlSupport = new Sulzer.Sultech.Controls.ctlSupport();
			this.ctlCollector = new Sulzer.Sultech.Controls.ctlCollector();
			this.ctlDistributor = new Sulzer.Sultech.Controls.ctlDistributor();
			this.fraKSP11_12 = new System.Windows.Forms.GroupBox();
			this.txtCatalystSize = new System.Windows.Forms.TextBox();
			this.txtCatalystPopsity = new System.Windows.Forms.TextBox();
			this.lblSize = new System.Windows.Forms.Label();
			this.Label8 = new System.Windows.Forms.Label();
			this.LabelCatalystProperties = new System.Windows.Forms.Label();
			this.fraOF_C_36 = new System.Windows.Forms.GroupBox();
			this.txtNoOfM250XLayers = new System.Windows.Forms.TextBox();
			this.lblNoOfM250XLayers = new System.Windows.Forms.Label();
			this.fraCalculatedOutput = new System.Windows.Forms.GroupBox();
			this.grdResPackingSummary = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colDesign = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.grdResPacking = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colDesTop = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDesignBtm = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMaxTop = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMaxBtm = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMinTop = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMinBtm = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Label1 = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.fraParameterSelection = new System.Windows.Forms.GroupBox();
			this.pnlNts = new System.Windows.Forms.Panel();
			this.LabelNTSreq = new System.Windows.Forms.Label();
			this.lblNTSMHETP = new System.Windows.Forms.Label();
			this.chkHalfHeight = new System.Windows.Forms.CheckBox();
			this.txtReserveHeight = new System.Windows.Forms.TextBox();
			this.ctlFlowMultiplier = new Sulzer.Sultech.Controls.ctlMultiplierLblAbove();
			this.txtFluidName = new System.Windows.Forms.TextBox();
			this.cmdGeometryPopup = new System.Windows.Forms.Button();
			this.lblReserveHeight = new System.Windows.Forms.Label();
			this.lblDiameter = new System.Windows.Forms.Label();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblSheetThickness = new System.Windows.Forms.Label();
			this.LabelMaterial = new System.Windows.Forms.Label();
			this.LabelPackingType = new System.Windows.Forms.Label();
			this.lblGeometryBase = new System.Windows.Forms.Label();
			this.lblFluidDefinition = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.pnlNavigation = new System.Windows.Forms.Panel();
			this.ctlSectionChooser = new Sulzer.Sultech.Controls.ctlItemChooser();
			this.mnuGeometryPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuGeometryPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuGeometryPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.Panel1 = new System.Windows.Forms.Panel();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraInternals.SuspendLayout();
			this.fraKSP11_12.SuspendLayout();
			this.fraOF_C_36.SuspendLayout();
			this.fraCalculatedOutput.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.grdResPackingSummary).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.grdResPacking).BeginInit();
			this.fraParameterSelection.SuspendLayout();
			this.pnlNts.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.pnlNavigation.SuspendLayout();
			this.mnuGeometryPopup.SuspendLayout();
			this.Panel1.SuspendLayout();
			this.SuspendLayout();
			this.cmdPackingType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPackingType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPackingType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdPackingType.Image = (System.Drawing.Image)resources.GetObject("cmdPackingType.Image");
			System.Drawing.Point point2 = (this.cmdPackingType.Location = new System.Drawing.Point(224, 124));
			this.cmdPackingType.Name = "cmdPackingType";
			this.cmdPackingType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdPackingType.Size = new System.Drawing.Size(25, 24));
			this.cmdPackingType.TabIndex = 52;
			this.cmdPackingType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdPackingType, "Packing Type Pictures");
			this.cmdPackingType.UseVisualStyleBackColor = false;
			this.cmdInternals.AutoSize = true;
			this.cmdInternals.BackColor = System.Drawing.SystemColors.Control;
			this.cmdInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdInternals.Location = new System.Drawing.Point(257, 303));
			this.cmdInternals.Name = "cmdInternals";
			this.cmdInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdInternals.Size = new System.Drawing.Size(94, 30));
			this.cmdInternals.TabIndex = 51;
			this.cmdInternals.Text = "Default Internals";
			this.ToolTip1.SetToolTip(this.cmdInternals, "Set recommended internal values");
			this.cmdInternals.UseVisualStyleBackColor = false;
			this.cmdCapacityDiagram.AutoSize = true;
			this.cmdCapacityDiagram.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCapacityDiagram.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCapacityDiagram.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCapacityDiagram.Location = new System.Drawing.Point(357, 303));
			this.cmdCapacityDiagram.Name = "cmdCapacityDiagram";
			this.cmdCapacityDiagram.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCapacityDiagram.Size = new System.Drawing.Size(100, 30));
			this.cmdCapacityDiagram.TabIndex = 50;
			this.cmdCapacityDiagram.Text = "Capacity Diagram";
			this.ToolTip1.SetToolTip(this.cmdCapacityDiagram, "Create capacity diagram");
			this.cmdCapacityDiagram.UseVisualStyleBackColor = false;
			this.optMaterial_DIN.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterial_DIN.Checked = true;
			this.optMaterial_DIN.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterial_DIN.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterial_DIN.Location = new System.Drawing.Point(179, 151));
			this.optMaterial_DIN.Name = "optMaterial_DIN";
			this.optMaterial_DIN.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterial_DIN.Size = new System.Drawing.Size(44, 24));
			this.optMaterial_DIN.TabIndex = 9;
			this.optMaterial_DIN.TabStop = true;
			this.optMaterial_DIN.Text = "DIN";
			this.ToolTip1.SetToolTip(this.optMaterial_DIN, "Use Deutsche Industrie Norm standards");
			this.optMaterial_DIN.UseVisualStyleBackColor = false;
			this.optMaterial_AISI.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterial_AISI.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterial_AISI.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterial_AISI.Location = new System.Drawing.Point(119, 151));
			this.optMaterial_AISI.Name = "optMaterial_AISI";
			this.optMaterial_AISI.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterial_AISI.Size = new System.Drawing.Size(44, 24));
			this.optMaterial_AISI.TabIndex = 8;
			this.optMaterial_AISI.TabStop = true;
			this.optMaterial_AISI.Text = "AISI";
			this.ToolTip1.SetToolTip(this.optMaterial_AISI, "use American Iron and Steel Institute standards");
			this.optMaterial_AISI.UseVisualStyleBackColor = false;
			this.txtHeight.AcceptsReturn = true;
			this.txtHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight.Location = new System.Drawing.Point(117, 264));
			this.txtHeight.MaxLength = 20;
			this.txtHeight.Name = "txtHeight";
			this.txtHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight.Size = new System.Drawing.Size(102, 20));
			this.txtHeight.TabIndex = 13;
			this.ToolTip1.SetToolTip(this.txtHeight, "Section height");
			this.cmdFluidPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdFluidPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdFluidPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdFluidPopup.Image = (System.Drawing.Image)resources.GetObject("cmdFluidPopup.Image");
			point2 = (this.cmdFluidPopup.Location = new System.Drawing.Point(145, 39));
			this.cmdFluidPopup.Name = "cmdFluidPopup";
			this.cmdFluidPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdFluidPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdFluidPopup.TabIndex = 1;
			this.cmdFluidPopup.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdFluidPopup, "edit / renam fluid name");
			this.cmdFluidPopup.UseVisualStyleBackColor = false;
			this.cmdFluidPopup.Visible = false;
			this.cboFluidNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboFluidNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFluidNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFluidNames.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFluidNames.Location = new System.Drawing.Point(5, 41));
			this.cboFluidNames.Name = "cboFluidNames";
			this.cboFluidNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFluidNames.Size = new System.Drawing.Size(140, 21));
			this.cboFluidNames.Sorted = true;
			this.cboFluidNames.TabIndex = 0;
			this.ToolTip1.SetToolTip(this.cboFluidNames, "Unique name for fluid settings which can be reused for other sections");
			this.cboFluidNames.Visible = false;
			this.cboSheetThickness.BackColor = System.Drawing.SystemColors.Window;
			this.cboSheetThickness.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSheetThickness.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSheetThickness.Location = new System.Drawing.Point(118, 206));
			this.cboSheetThickness.Name = "cboSheetThickness";
			this.cboSheetThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSheetThickness.Size = new System.Drawing.Size(102, 21));
			this.cboSheetThickness.TabIndex = 11;
			this.cboSheetThickness.Text = "cboSheetThickness";
			this.ToolTip1.SetToolTip(this.cboSheetThickness, "Sheet thickness of the selected material");
			this.txtDiameter.AcceptsReturn = true;
			this.txtDiameter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDiameter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDiameter.Location = new System.Drawing.Point(116, 96));
			this.txtDiameter.MaxLength = 20;
			this.txtDiameter.Name = "txtDiameter";
			this.txtDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDiameter.Size = new System.Drawing.Size(102, 20));
			this.txtDiameter.TabIndex = 6;
			this.ToolTip1.SetToolTip(this.txtDiameter, "Column diameter");
			this.txtNTSMExpected.AcceptsReturn = true;
			this.txtNTSMExpected.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtNTSMExpected.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNTSMExpected.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNTSMExpected.Location = new System.Drawing.Point(86, 25));
			this.txtNTSMExpected.MaxLength = 20;
			this.txtNTSMExpected.Name = "txtNTSMExpected";
			this.txtNTSMExpected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNTSMExpected.Size = new System.Drawing.Size(53, 20));
			this.txtNTSMExpected.TabIndex = 5;
			this.ToolTip1.SetToolTip(this.txtNTSMExpected, "NTSM");
			this.txtNTS.AcceptsReturn = true;
			this.txtNTS.BackColor = System.Drawing.SystemColors.Window;
			this.txtNTS.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNTS.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNTS.Location = new System.Drawing.Point(10, 25));
			this.txtNTS.MaxLength = 20;
			this.txtNTS.Name = "txtNTS";
			this.txtNTS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNTS.Size = new System.Drawing.Size(64, 20));
			this.txtNTS.TabIndex = 4;
			this.ToolTip1.SetToolTip(this.txtNTS, "Number of theoretical stages");
			this.cboMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboMaterial.Location = new System.Drawing.Point(118, 181));
			this.cboMaterial.Name = "cboMaterial";
			this.cboMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboMaterial.Size = new System.Drawing.Size(102, 21));
			this.cboMaterial.TabIndex = 10;
			this.ToolTip1.SetToolTip(this.cboMaterial, "Type of material");
			this.cboPackingType.BackColor = System.Drawing.SystemColors.Window;
			this.cboPackingType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboPackingType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboPackingType.Location = new System.Drawing.Point(117, 126));
			this.cboPackingType.Name = "cboPackingType";
			this.cboPackingType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboPackingType.Size = new System.Drawing.Size(102, 21));
			this.cboPackingType.Sorted = true;
			this.cboPackingType.TabIndex = 7;
			this.cboPackingType.Text = "cboPackingType";
			this.ToolTip1.SetToolTip(this.cboPackingType, "Packing type");
			this.cboGeomName.BackColor = System.Drawing.SystemColors.Window;
			this.cboGeomName.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboGeomName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGeomName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboGeomName.Location = new System.Drawing.Point(181, 40));
			this.cboGeomName.Name = "cboGeomName";
			this.cboGeomName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboGeomName.Size = new System.Drawing.Size(118, 21));
			this.cboGeomName.Sorted = true;
			this.cboGeomName.TabIndex = 2;
			this.ToolTip1.SetToolTip(this.cboGeomName, "Unique name for geometry settings which can be reused for other sections");
			this.fraInternals.BackColor = System.Drawing.SystemColors.Control;
			this.fraInternals.Controls.Add(this.ctrlStreams);
			this.fraInternals.Controls.Add(this.ctlSupport);
			this.fraInternals.Controls.Add(this.ctlCollector);
			this.fraInternals.Controls.Add(this.ctlDistributor);
			this.fraInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraInternals.Dock = System.Windows.Forms.DockStyle.Top;
			this.fraInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraInternals.Location = new System.Drawing.Point(0, 365));
			this.fraInternals.Name = "fraInternals";
			this.fraInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraInternals.Size = new System.Drawing.Size(821, 212));
			this.fraInternals.TabIndex = 43;
			this.ctrlStreams.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.ctrlStreams.Location = new System.Drawing.Point(651, 0));
			this.ctrlStreams.Name = "ctrlStreams";
			size2 = (this.ctrlStreams.Size = new System.Drawing.Size(170, 212));
			this.ctrlStreams.TabIndex = 49;
			this.ctlSupport.Dock = System.Windows.Forms.DockStyle.Left;
			point2 = (this.ctlSupport.Location = new System.Drawing.Point(480, 0));
			this.ctlSupport.Name = "ctlSupport";
			size2 = (this.ctlSupport.Size = new System.Drawing.Size(171, 212));
			this.ctlSupport.TabIndex = 46;
			this.ctlCollector.Dock = System.Windows.Forms.DockStyle.Left;
			point2 = (this.ctlCollector.Location = new System.Drawing.Point(324, 0));
			this.ctlCollector.Name = "ctlCollector";
			size2 = (this.ctlCollector.Size = new System.Drawing.Size(156, 212));
			this.ctlCollector.TabIndex = 45;
			this.ctlDistributor.Dock = System.Windows.Forms.DockStyle.Left;
			point2 = (this.ctlDistributor.Location = new System.Drawing.Point(0, 0));
			this.ctlDistributor.Name = "ctlDistributor";
			size2 = (this.ctlDistributor.Size = new System.Drawing.Size(324, 212));
			this.ctlDistributor.TabIndex = 44;
			this.fraKSP11_12.BackColor = System.Drawing.SystemColors.Control;
			this.fraKSP11_12.Controls.Add(this.txtCatalystSize);
			this.fraKSP11_12.Controls.Add(this.txtCatalystPopsity);
			this.fraKSP11_12.Controls.Add(this.lblSize);
			this.fraKSP11_12.Controls.Add(this.Label8);
			this.fraKSP11_12.Controls.Add(this.LabelCatalystProperties);
			this.fraKSP11_12.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraKSP11_12.Location = new System.Drawing.Point(180, 6));
			this.fraKSP11_12.Name = "fraKSP11_12";
			System.Windows.Forms.Padding padding2 = (this.fraKSP11_12.Padding = new System.Windows.Forms.Padding(0));
			this.fraKSP11_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraKSP11_12.Size = new System.Drawing.Size(129, 97));
			this.fraKSP11_12.TabIndex = 37;
			this.fraKSP11_12.TabStop = false;
			this.fraKSP11_12.Text = "KSP11/12";
			this.txtCatalystSize.AcceptsReturn = true;
			this.txtCatalystSize.BackColor = System.Drawing.SystemColors.Window;
			this.txtCatalystSize.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCatalystSize.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCatalystSize.Location = new System.Drawing.Point(64, 40));
			this.txtCatalystSize.MaxLength = 4;
			this.txtCatalystSize.Name = "txtCatalystSize";
			this.txtCatalystSize.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCatalystSize.Size = new System.Drawing.Size(45, 20));
			this.txtCatalystSize.TabIndex = 16;
			this.txtCatalystSize.Text = "1";
			this.txtCatalystPopsity.AcceptsReturn = true;
			this.txtCatalystPopsity.BackColor = System.Drawing.SystemColors.Window;
			this.txtCatalystPopsity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCatalystPopsity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCatalystPopsity.Location = new System.Drawing.Point(64, 64));
			this.txtCatalystPopsity.MaxLength = 4;
			this.txtCatalystPopsity.Name = "txtCatalystPopsity";
			this.txtCatalystPopsity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCatalystPopsity.Size = new System.Drawing.Size(45, 20));
			this.txtCatalystPopsity.TabIndex = 17;
			this.txtCatalystPopsity.Text = "0.4";
			this.lblSize.BackColor = System.Drawing.SystemColors.Control;
			this.lblSize.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSize.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSize.Location = new System.Drawing.Point(8, 43));
			this.lblSize.Name = "lblSize";
			this.lblSize.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSize.Size = new System.Drawing.Size(49, 21));
			this.lblSize.TabIndex = 40;
			this.lblSize.Text = "Size [...]";
			this.lblSize.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label8.BackColor = System.Drawing.SystemColors.Control;
			this.Label8.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label8.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label8.Location = new System.Drawing.Point(8, 67));
			this.Label8.Name = "Label8";
			this.Label8.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label8.Size = new System.Drawing.Size(49, 21));
			this.Label8.TabIndex = 39;
			this.Label8.Text = "Porosity";
			this.Label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.LabelCatalystProperties.BackColor = System.Drawing.SystemColors.Control;
			this.LabelCatalystProperties.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelCatalystProperties.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.LabelCatalystProperties.Location = new System.Drawing.Point(8, 19));
			this.LabelCatalystProperties.Name = "LabelCatalystProperties";
			this.LabelCatalystProperties.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelCatalystProperties.Size = new System.Drawing.Size(117, 21));
			this.LabelCatalystProperties.TabIndex = 38;
			this.LabelCatalystProperties.Text = "Catalyst Properties";
			this.fraOF_C_36.BackColor = System.Drawing.SystemColors.Control;
			this.fraOF_C_36.Controls.Add(this.txtNoOfM250XLayers);
			this.fraOF_C_36.Controls.Add(this.lblNoOfM250XLayers);
			this.fraOF_C_36.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraOF_C_36.Location = new System.Drawing.Point(5, 6));
			this.fraOF_C_36.Name = "fraOF_C_36";
			padding2 = (this.fraOF_C_36.Padding = new System.Windows.Forms.Padding(0));
			this.fraOF_C_36.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraOF_C_36.Size = new System.Drawing.Size(169, 57));
			this.fraOF_C_36.TabIndex = 36;
			this.fraOF_C_36.TabStop = false;
			this.fraOF_C_36.Text = "OF-C.36";
			this.txtNoOfM250XLayers.AcceptsReturn = true;
			this.txtNoOfM250XLayers.BackColor = System.Drawing.SystemColors.Window;
			this.txtNoOfM250XLayers.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNoOfM250XLayers.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNoOfM250XLayers.Location = new System.Drawing.Point(120, 24));
			this.txtNoOfM250XLayers.MaxLength = 3;
			this.txtNoOfM250XLayers.Name = "txtNoOfM250XLayers";
			this.txtNoOfM250XLayers.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNoOfM250XLayers.Size = new System.Drawing.Size(41, 20));
			this.txtNoOfM250XLayers.TabIndex = 15;
			this.txtNoOfM250XLayers.Text = "1";
			this.lblNoOfM250XLayers.BackColor = System.Drawing.SystemColors.Control;
			this.lblNoOfM250XLayers.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNoOfM250XLayers.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNoOfM250XLayers.Location = new System.Drawing.Point(8, 24));
			this.lblNoOfM250XLayers.Name = "lblNoOfM250XLayers";
			this.lblNoOfM250XLayers.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNoOfM250XLayers.Size = new System.Drawing.Size(113, 17));
			this.lblNoOfM250XLayers.TabIndex = 41;
			this.lblNoOfM250XLayers.Text = "No. of M250.X layers:";
			this.fraCalculatedOutput.BackColor = System.Drawing.SystemColors.Control;
			this.fraCalculatedOutput.Controls.Add(this.grdResPackingSummary);
			this.fraCalculatedOutput.Controls.Add(this.grdResPacking);
			this.fraCalculatedOutput.Controls.Add(this.Label1);
			this.fraCalculatedOutput.Controls.Add(this.Label2);
			this.fraCalculatedOutput.Controls.Add(this.Label4);
			this.fraCalculatedOutput.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCalculatedOutput.Location = new System.Drawing.Point(257, 89));
			this.fraCalculatedOutput.Name = "fraCalculatedOutput";
			padding2 = (this.fraCalculatedOutput.Padding = new System.Windows.Forms.Padding(0));
			this.fraCalculatedOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCalculatedOutput.Size = new System.Drawing.Size(480, 208));
			this.fraCalculatedOutput.TabIndex = 22;
			this.fraCalculatedOutput.TabStop = false;
			this.fraCalculatedOutput.Text = "Calculated Output";
			this.grdResPackingSummary.AllowUserToAddRows = false;
			this.grdResPackingSummary.AllowUserToDeleteRows = false;
			this.grdResPackingSummary.AllowUserToResizeColumns = false;
			this.grdResPackingSummary.AllowUserToResizeRows = false;
			this.grdResPackingSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.grdResPackingSummary.ColumnHeadersVisible = false;
			this.grdResPackingSummary.Columns.AddRange(this.colDesign, this.colMax, this.colMin);
			point2 = (this.grdResPackingSummary.Location = new System.Drawing.Point(10, 151));
			size2 = (this.grdResPackingSummary.MaximumSize = new System.Drawing.Size(468, 47));
			size2 = (this.grdResPackingSummary.MinimumSize = new System.Drawing.Size(468, 47));
			this.grdResPackingSummary.MultiSelect = false;
			this.grdResPackingSummary.Name = "grdResPackingSummary";
			this.grdResPackingSummary.ReadOnly = true;
			this.grdResPackingSummary.RowHeadersWidth = 166;
			this.grdResPackingSummary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.grdResPackingSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullColumnSelect;
			this.grdResPackingSummary.ShowCellToolTips = false;
			size2 = (this.grdResPackingSummary.Size = new System.Drawing.Size(468, 47));
			this.grdResPackingSummary.TabIndex = 27;
			this.grdResPackingSummary.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.grdResPackingSummary.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.grdResPackingSummary.WrapperCol = 1;
			this.grdResPackingSummary.WrapperMaxCols = 3;
			this.grdResPackingSummary.WrapperMaxRows = 2;
			this.grdResPackingSummary.WrapperRow = 1;
			this.grdResPackingSummary.WrapperRowHidden = false;
			this.grdResPackingSummary.WrapperValue = null;
			this.colDesign.HeaderText = "";
			this.colDesign.Name = "colDesign";
			this.colDesign.ReadOnly = true;
			this.colDesign.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colDesign.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMax.HeaderText = "";
			this.colMax.Name = "colMax";
			this.colMax.ReadOnly = true;
			this.colMax.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMin.HeaderText = "";
			this.colMin.Name = "colMin";
			this.colMin.ReadOnly = true;
			this.colMin.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.grdResPacking.AllowUserToAddRows = false;
			this.grdResPacking.AllowUserToDeleteRows = false;
			this.grdResPacking.AllowUserToResizeColumns = false;
			this.grdResPacking.AllowUserToResizeRows = false;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.grdResPacking.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.grdResPacking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdResPacking.Columns.AddRange(this.colDesTop, this.colDesignBtm, this.colMaxTop, this.colMaxBtm, this.colMinTop, this.colMinBtm);
			point2 = (this.grdResPacking.Location = new System.Drawing.Point(10, 42));
			size2 = (this.grdResPacking.MaximumSize = new System.Drawing.Size(468, 111));
			size2 = (this.grdResPacking.MinimumSize = new System.Drawing.Size(468, 111));
			this.grdResPacking.MultiSelect = false;
			this.grdResPacking.Name = "grdResPacking";
			this.grdResPacking.ReadOnly = true;
			this.grdResPacking.RowHeadersWidth = 166;
			this.grdResPacking.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.grdResPacking.ScrollBars = System.Windows.Forms.ScrollBars.None;
			this.grdResPacking.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullColumnSelect;
			this.grdResPacking.ShowCellToolTips = false;
			size2 = (this.grdResPacking.Size = new System.Drawing.Size(468, 111));
			this.grdResPacking.TabIndex = 26;
			this.grdResPacking.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.grdResPacking.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.grdResPacking.WrapperCol = 1;
			this.grdResPacking.WrapperMaxCols = 6;
			this.grdResPacking.WrapperMaxRows = 4;
			this.grdResPacking.WrapperRow = 1;
			this.grdResPacking.WrapperRowHidden = false;
			this.grdResPacking.WrapperValue = null;
			this.colDesTop.HeaderText = "top";
			this.colDesTop.Name = "colDesTop";
			this.colDesTop.ReadOnly = true;
			this.colDesTop.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colDesTop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colDesTop.Width = 50;
			this.colDesignBtm.HeaderText = "btm";
			this.colDesignBtm.Name = "colDesignBtm";
			this.colDesignBtm.ReadOnly = true;
			this.colDesignBtm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colDesignBtm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colDesignBtm.Width = 50;
			this.colMaxTop.HeaderText = "top";
			this.colMaxTop.Name = "colMaxTop";
			this.colMaxTop.ReadOnly = true;
			this.colMaxTop.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMaxTop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMaxTop.Width = 50;
			this.colMaxBtm.HeaderText = "btm";
			this.colMaxBtm.Name = "colMaxBtm";
			this.colMaxBtm.ReadOnly = true;
			this.colMaxBtm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMaxBtm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMaxBtm.Width = 50;
			this.colMinTop.HeaderText = "top";
			this.colMinTop.Name = "colMinTop";
			this.colMinTop.ReadOnly = true;
			this.colMinTop.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMinTop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMinTop.Width = 50;
			this.colMinBtm.HeaderText = "btm";
			this.colMinBtm.Name = "colMinBtm";
			this.colMinBtm.ReadOnly = true;
			this.colMinBtm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colMinBtm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colMinBtm.Width = 50;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label1.Location = new System.Drawing.Point(175, 23));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(102, 20));
			this.Label1.TabIndex = 25;
			this.Label1.Text = "Design";
			this.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label2.Location = new System.Drawing.Point(275, 23));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(102, 20));
			this.Label2.TabIndex = 24;
			this.Label2.Text = "Max";
			this.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label4.BackColor = System.Drawing.SystemColors.Control;
			this.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label4.Location = new System.Drawing.Point(375, 23));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(102, 20));
			this.Label4.TabIndex = 23;
			this.Label4.Text = "Min";
			this.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.fraParameterSelection.BackColor = System.Drawing.SystemColors.Control;
			this.fraParameterSelection.Controls.Add(this.pnlNts);
			this.fraParameterSelection.Controls.Add(this.cmdPackingType);
			this.fraParameterSelection.Controls.Add(this.cmdInternals);
			this.fraParameterSelection.Controls.Add(this.cmdCapacityDiagram);
			this.fraParameterSelection.Controls.Add(this.fraCalculatedOutput);
			this.fraParameterSelection.Controls.Add(this.chkHalfHeight);
			this.fraParameterSelection.Controls.Add(this.txtReserveHeight);
			this.fraParameterSelection.Controls.Add(this.ctlFlowMultiplier);
			this.fraParameterSelection.Controls.Add(this.txtFluidName);
			this.fraParameterSelection.Controls.Add(this.optMaterial_DIN);
			this.fraParameterSelection.Controls.Add(this.optMaterial_AISI);
			this.fraParameterSelection.Controls.Add(this.txtHeight);
			this.fraParameterSelection.Controls.Add(this.cmdGeometryPopup);
			this.fraParameterSelection.Controls.Add(this.cmdFluidPopup);
			this.fraParameterSelection.Controls.Add(this.cboFluidNames);
			this.fraParameterSelection.Controls.Add(this.cboSheetThickness);
			this.fraParameterSelection.Controls.Add(this.txtDiameter);
			this.fraParameterSelection.Controls.Add(this.cboMaterial);
			this.fraParameterSelection.Controls.Add(this.cboPackingType);
			this.fraParameterSelection.Controls.Add(this.cboGeomName);
			this.fraParameterSelection.Controls.Add(this.lblReserveHeight);
			this.fraParameterSelection.Controls.Add(this.lblDiameter);
			this.fraParameterSelection.Controls.Add(this.lblHeight);
			this.fraParameterSelection.Controls.Add(this.lblSheetThickness);
			this.fraParameterSelection.Controls.Add(this.LabelMaterial);
			this.fraParameterSelection.Controls.Add(this.LabelPackingType);
			this.fraParameterSelection.Controls.Add(this.lblGeometryBase);
			this.fraParameterSelection.Controls.Add(this.lblFluidDefinition);
			this.fraParameterSelection.Dock = System.Windows.Forms.DockStyle.Top;
			this.fraParameterSelection.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraParameterSelection.Location = new System.Drawing.Point(0, 25));
			this.fraParameterSelection.Name = "fraParameterSelection";
			padding2 = (this.fraParameterSelection.Padding = new System.Windows.Forms.Padding(0));
			this.fraParameterSelection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraParameterSelection.Size = new System.Drawing.Size(821, 340));
			this.fraParameterSelection.TabIndex = 26;
			this.fraParameterSelection.TabStop = false;
			this.fraParameterSelection.Text = "Parameter selection";
			this.pnlNts.Controls.Add(this.LabelNTSreq);
			this.pnlNts.Controls.Add(this.lblNTSMHETP);
			this.pnlNts.Controls.Add(this.txtNTS);
			this.pnlNts.Controls.Add(this.txtNTSMExpected);
			point2 = (this.pnlNts.Location = new System.Drawing.Point(305, 16));
			this.pnlNts.Name = "pnlNts";
			size2 = (this.pnlNts.Size = new System.Drawing.Size(169, 56));
			this.pnlNts.TabIndex = 53;
			this.LabelNTSreq.AutoSize = true;
			this.LabelNTSreq.BackColor = System.Drawing.SystemColors.Control;
			this.LabelNTSreq.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelNTSreq.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelNTSreq.Location = new System.Drawing.Point(14, 4));
			this.LabelNTSreq.Name = "LabelNTSreq";
			this.LabelNTSreq.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelNTSreq.Size = new System.Drawing.Size(50, 13));
			this.LabelNTSreq.TabIndex = 31;
			this.LabelNTSreq.Text = "NTS req.";
			this.LabelNTSreq.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblNTSMHETP.AutoSize = true;
			this.lblNTSMHETP.BackColor = System.Drawing.SystemColors.Control;
			this.lblNTSMHETP.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTSMHETP.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTSMHETP.Location = new System.Drawing.Point(85, 4));
			this.lblNTSMHETP.Name = "lblNTSMHETP";
			this.lblNTSMHETP.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTSMHETP.Size = new System.Drawing.Size(59, 13));
			this.lblNTSMHETP.TabIndex = 32;
			this.lblNTSMHETP.Text = "NTSM req.";
			this.lblNTSMHETP.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.chkHalfHeight.BackColor = System.Drawing.SystemColors.Control;
			this.chkHalfHeight.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkHalfHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkHalfHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkHalfHeight.Location = new System.Drawing.Point(136, 240));
			this.chkHalfHeight.Name = "chkHalfHeight";
			this.chkHalfHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkHalfHeight.Size = new System.Drawing.Size(81, 17));
			this.chkHalfHeight.TabIndex = 12;
			this.chkHalfHeight.Text = "Half height";
			this.chkHalfHeight.UseVisualStyleBackColor = false;
			this.txtReserveHeight.AcceptsReturn = true;
			this.txtReserveHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtReserveHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtReserveHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtReserveHeight.Location = new System.Drawing.Point(117, 288));
			this.txtReserveHeight.MaxLength = 20;
			this.txtReserveHeight.Name = "txtReserveHeight";
			this.txtReserveHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtReserveHeight.Size = new System.Drawing.Size(102, 20));
			this.txtReserveHeight.TabIndex = 14;
			cFlowMultiplier.GasMax = 1.0;
			cFlowMultiplier.GasMaxInPercent = 100.0;
			cFlowMultiplier.GasMin = 0.8;
			cFlowMultiplier.GasMinInPercent = 80.0;
			cFlowMultiplier.LiquidMax = 1.0;
			cFlowMultiplier.LiquidMaxInPercent = 100.0;
			cFlowMultiplier.LiquidMin = 0.8;
			cFlowMultiplier.LiquidMinInPercent = 80.0;
			this.ctlFlowMultiplier.FlowMultiplier = cFlowMultiplier;
			point2 = (this.ctlFlowMultiplier.Location = new System.Drawing.Point(480, 8));
			this.ctlFlowMultiplier.Name = "ctlFlowMultiplier";
			size2 = (this.ctlFlowMultiplier.Size = new System.Drawing.Size(216, 88));
			this.ctlFlowMultiplier.TabIndex = 18;
			this.txtFluidName.AcceptsReturn = true;
			this.txtFluidName.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtFluidName.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFluidName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFluidName.Location = new System.Drawing.Point(5, 41));
			this.txtFluidName.MaxLength = 0;
			this.txtFluidName.Name = "txtFluidName";
			this.txtFluidName.ReadOnly = true;
			this.txtFluidName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFluidName.Size = new System.Drawing.Size(137, 20));
			this.txtFluidName.TabIndex = 19;
			this.txtFluidName.TabStop = false;
			this.cmdGeometryPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdGeometryPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdGeometryPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdGeometryPopup.Location = new System.Drawing.Point(274, 16));
			this.cmdGeometryPopup.Name = "cmdGeometryPopup";
			this.cmdGeometryPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdGeometryPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdGeometryPopup.TabIndex = 3;
			this.cmdGeometryPopup.Text = "->";
			this.cmdGeometryPopup.UseVisualStyleBackColor = false;
			this.lblReserveHeight.AutoSize = true;
			this.lblReserveHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblReserveHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblReserveHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblReserveHeight.Location = new System.Drawing.Point(8, 292));
			this.lblReserveHeight.Name = "lblReserveHeight";
			this.lblReserveHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblReserveHeight.Size = new System.Drawing.Size(97, 13));
			this.lblReserveHeight.TabIndex = 42;
			this.lblReserveHeight.Text = "Reserve height [...]";
			this.lblReserveHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDiameter.AutoSize = true;
			this.lblDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDiameter.Location = new System.Drawing.Point(8, 99));
			this.lblDiameter.Name = "lblDiameter";
			this.lblDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameter.Size = new System.Drawing.Size(67, 13));
			this.lblDiameter.TabIndex = 34;
			this.lblDiameter.Text = "Diameter [...]";
			this.lblDiameter.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblHeight.AutoSize = true;
			this.lblHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(8, 267));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(56, 13));
			this.lblHeight.TabIndex = 35;
			this.lblHeight.Text = "Height [...]";
			this.lblHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblSheetThickness.AutoSize = true;
			this.lblSheetThickness.BackColor = System.Drawing.SystemColors.Control;
			this.lblSheetThickness.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSheetThickness.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSheetThickness.Location = new System.Drawing.Point(8, 209));
			this.lblSheetThickness.Name = "lblSheetThickness";
			this.lblSheetThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSheetThickness.Size = new System.Drawing.Size(88, 13));
			this.lblSheetThickness.TabIndex = 33;
			this.lblSheetThickness.Text = "Sheet thickn. [...]";
			this.lblSheetThickness.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.LabelMaterial.AutoSize = true;
			this.LabelMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.LabelMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelMaterial.Location = new System.Drawing.Point(8, 184));
			this.LabelMaterial.Name = "LabelMaterial";
			this.LabelMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelMaterial.Size = new System.Drawing.Size(44, 13));
			this.LabelMaterial.TabIndex = 30;
			this.LabelMaterial.Text = "Material";
			this.LabelMaterial.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.LabelPackingType.AutoSize = true;
			this.LabelPackingType.BackColor = System.Drawing.SystemColors.Control;
			this.LabelPackingType.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelPackingType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelPackingType.Location = new System.Drawing.Point(8, 131));
			this.LabelPackingType.Name = "LabelPackingType";
			this.LabelPackingType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelPackingType.Size = new System.Drawing.Size(73, 13));
			this.LabelPackingType.TabIndex = 29;
			this.LabelPackingType.Text = "Packing-Type";
			this.LabelPackingType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblGeometryBase.BackColor = System.Drawing.SystemColors.Control;
			this.lblGeometryBase.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGeometryBase.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblGeometryBase.Location = new System.Drawing.Point(182, 20));
			this.lblGeometryBase.Name = "lblGeometryBase";
			this.lblGeometryBase.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGeometryBase.Size = new System.Drawing.Size(98, 20));
			this.lblGeometryBase.TabIndex = 28;
			this.lblGeometryBase.Text = "Pack Design";
			this.lblFluidDefinition.BackColor = System.Drawing.SystemColors.Control;
			this.lblFluidDefinition.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFluidDefinition.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFluidDefinition.Location = new System.Drawing.Point(6, 20));
			this.lblFluidDefinition.Name = "lblFluidDefinition";
			this.lblFluidDefinition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFluidDefinition.Size = new System.Drawing.Size(98, 20));
			this.lblFluidDefinition.TabIndex = 27;
			this.lblFluidDefinition.Text = "Section ";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.pnlNavigation.Controls.Add(this.ctlSectionChooser);
			this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlNavigation.Location = new System.Drawing.Point(0, 0));
			this.pnlNavigation.Name = "pnlNavigation";
			size2 = (this.pnlNavigation.Size = new System.Drawing.Size(821, 25));
			this.pnlNavigation.TabIndex = 49;
			point2 = (this.ctlSectionChooser.Location = new System.Drawing.Point(9, 3));
			this.ctlSectionChooser.Name = "ctlSectionChooser";
			size2 = (this.ctlSectionChooser.Size = new System.Drawing.Size(249, 20));
			this.ctlSectionChooser.TabIndex = 48;
			this.ctlSectionChooser.TabStop = false;
			this.mnuGeometryPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuGeometryPopupNew, this.mnuGeometryPopupRename });
			this.mnuGeometryPopup.Name = "mnuGeometryPopup";
			size2 = (this.mnuGeometryPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuGeometryPopupNew.Name = "mnuGeometryPopupNew";
			size2 = (this.mnuGeometryPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupNew.Text = "New (copy)";
			this.mnuGeometryPopupRename.Name = "mnuGeometryPopupRename";
			size2 = (this.mnuGeometryPopupRename.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupRename.Text = "Rename";
			this.Panel1.Controls.Add(this.fraOF_C_36);
			this.Panel1.Controls.Add(this.fraKSP11_12);
			this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.Panel1.Location = new System.Drawing.Point(0, 577));
			this.Panel1.Name = "Panel1";
			size2 = (this.Panel1.Size = new System.Drawing.Size(821, 108));
			this.Panel1.TabIndex = 50;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(821, 685));
			this.Controls.Add(this.Panel1);
			this.Controls.Add(this.fraInternals);
			this.Controls.Add(this.fraParameterSelection);
			this.Controls.Add(this.pnlNavigation);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Packing Geometry");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			point2 = (this.Location = new System.Drawing.Point(-56, 68));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmPackingGeomDetails";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Packing Geometry Details for Packing: XXX";
			this.fraInternals.ResumeLayout(false);
			this.fraKSP11_12.ResumeLayout(false);
			this.fraKSP11_12.PerformLayout();
			this.fraOF_C_36.ResumeLayout(false);
			this.fraOF_C_36.PerformLayout();
			this.fraCalculatedOutput.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.grdResPackingSummary).EndInit();
			((System.ComponentModel.ISupportInitialize)this.grdResPacking).EndInit();
			this.fraParameterSelection.ResumeLayout(false);
			this.fraParameterSelection.PerformLayout();
			this.pnlNts.ResumeLayout(false);
			this.pnlNts.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.pnlNavigation.ResumeLayout(false);
			this.mnuGeometryPopup.ResumeLayout(false);
			this.Panel1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		public frmPackingGeomDetails()
		{
			base.Disposed += frmPackingGeomDetails_Disposed;
			base.Activated += frmPackingGeomDetails_Activated;
			base.FormClosed += frmPackingGeomDetails_FormClosed;
			base.FormClosing += frmTrayGeomDetails_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			grdResPacking.WrapperMaxRows = 4;
			grdResPackingSummary.WrapperMaxRows = 2;
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mDeviceTypeDictionary = GetDevices();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			mMaterialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
			mNTSMHETPProperty = mdlSulcolGlobals.Properties.get_Prop("NTSMHETP");
			mNoNts = mdlSulcolGlobals.gProject.Info.NoNTS_HETP;
			HandleNtsVisibility();
			mIgnoreEvents = true;
			ctlFlowMultiplier.ShowCommands(aBoolean: true);
			lblSheetThickness.Visible = false;
			cboSheetThickness.Visible = false;
			lblSheetThickness.Visible = false;
			cmdInternals.Visible = false;
			lblReserveHeight.Visible = false;
			txtReserveHeight.Visible = false;
			chkHalfHeight.Visible = false;
			fraInternals.Visible = false;
			if (!IsInitialized())
			{
				mInitializing = false;
				mIgnoreEvents = false;
				return;
			}
			cboSheetThickness_SelectedIndexChanged(cboSheetThickness, new EventArgs());
			FillGrid();
			mIgnoreEvents = false;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		private void cmdPackingType_Click(object eventSender, EventArgs eventArgs)
		{
			string aTopicTitle = mDeviceTypeDictionary[cboPackingType.Text];
			mdlSulcolGlobals.ShowHelp(aTopicTitle);
		}

		public bool IsInitialized()
		{
			return mSection != null;
		}

		private void InitComponents()
		{
			switch (mMaterialProvider.Mode)
			{
			case CMaterialProvider.eMaterialMode.AISI:
				if (!optMaterial_AISI.Checked)
				{
					optMaterial_AISI.Checked = true;
				}
				break;
			case CMaterialProvider.eMaterialMode.DIN:
			case CMaterialProvider.eMaterialMode.UNDEF:
				if (!optMaterial_DIN.Checked)
				{
					optMaterial_DIN.Checked = true;
				}
				break;
			}
			DisposeGuiValues();
			mPackingTypeGui = new CStringGuiValue();
			mMaterialTypeGui = new CStringGuiValue();
			FillCombos();
			mCatalystSizeGui = new CGUIValue();
			mCatalystPorosityGui = new CGUIValue();
			mNoOfM250XLayersGui = new CGUIValue();
			mDiameterGui = new CGUIValue();
			mDiameterGui.Init(mSection.GeometryData.Diameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDiameter, txtDiameter_Leave).ConnectUnitTypeLabel(lblDiameter);
			mPackingTypeGui.Init(mSection.PackingGeometryData.PackingType, mErrorHandler).ConnectComboBox(cboPackingType, cboPackingType_Leave, cboPackingType_SelectedIndexChanged);
			mSection.PackingGeometryData.MaterialType.RawValue = mMaterialProvider.get_PackingMaterials(mSection.PackingGeometryData.MaterialType.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			mMaterialTypeGui.Init(mSection.PackingGeometryData.MaterialType, mErrorHandler).ConnectComboBox(cboMaterial, cboMaterial_Leave, cboMaterial_SelectedIndexChanged);
			mNTSGui = new CGUIValue();
			mNTSGui.Init(mSection.PackingGeometryData.NTSReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNTS, txtNTS_Leave);
			mNTSMGui = new CGUIValue();
			InitNTSMHETP();
			mHeightGui = new CGUIValue();
			mHeightGui.Init(mSection.PackingGeometryData.height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtHeight, txtHeight_Leave).ConnectUnitTypeLabel(lblHeight);
			mReserveHeightGui = new CGUIValue();
			mReserveHeightGui.Init(mSection.PackingGeometryData.ReserveHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtReserveHeight, txtReserveHeight_Leave).ConnectUnitTypeLabel(lblReserveHeight);
			mThicknessGui = new CGUIValue();
			mThicknessGui.Init(mSection.PackingGeometryData.Thickness, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboSheetThickness, cboSheetThickness_Leave, cboSheetThickness_SelectedIndexChanged).ConnectUnitTypeLabel(lblSheetThickness);
			mHasHalfHeightGui = new CBoolGuiValue();
			mHasHalfHeightGui.Init(mSection.PackingGeometryData.HasHalfHeight).ConnectCheckBox(chkHalfHeight, aInvertValue: false, chkHalfHeight_CheckStateChanged);
			if (mSection.PackingGeometryData.HasCatalystProperties())
			{
				mCatalystSizeGui.Init(mSection.PackingGeometryData.CatalystProperties.Size, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCatalystSize, txtCatalystSize_Leave).ConnectUnitTypeLabel(lblSize);
				mCatalystPorosityGui.Init(mSection.PackingGeometryData.CatalystProperties.Porosity, mErrorHandler).ConnectTextBox(txtCatalystPopsity, txtCatalystPopsity_Leave);
			}
			if (mSection.PackingGeometryData.HasNoOfM250XLayers())
			{
				mNoOfM250XLayersGui.Init(mSection.PackingGeometryData.NoOfM250XLayers, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNoOfM250XLayers, txtNoOfM250XLayers_Leave);
			}
			FillSheetThicknessCombo();
			mPackingTypeGui.UserInputLocked(aLocked: true);
			if (mHeightNTSMConnector == null)
			{
				mHeightNTSMConnector = new CGUIValueConnector();
			}
			mHeightNTSMConnector.Init(mSection.PackingGeometryData.HeightIsCalculated, txtNTSMExpected, txtHeight);
			HandlePackTypeComboChange(aInitializing: true);
			InitInternalControls();
			Dictionary<string, object> internals = mSection.SectionInternals.Internals;
			if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false))))
			{
				InitInternals();
			}
			mdlInternalsCalc.CalculateInternals(mSection);
		}

		private void InitNTSMHETP()
		{
			if (Operators.CompareString(mNTSMHETPProperty.Value, "optHETP", TextCompare: false) == 0)
			{
				lblNTSMHETP.Text = "HETP [...]";
				mNTSMGui.Init(mSection.PackingGeometryData.HETP, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNTSMExpected, txtNTSMExpected_Leave).ConnectUnitTypeLabel(lblNTSMHETP);
			}
			else
			{
				lblNTSMHETP.Text = "NTSM req";
				mNTSMGui.Init(mSection.PackingGeometryData.NTSMReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNTSMExpected, txtNTSMExpected_Leave);
			}
		}

		public void HandleNtsVisibility()
		{
			if (mSection != null)
			{
				pnlNts.Visible = !mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue;
				if (mNoNts.RawValue)
				{
					mSection.PackingGeometryData.HeightIsCalculated.RawValue = false;
				}
			}
		}

		private void FillGrid()
		{
			grdResPacking.PushCurrentCell();
			grdResPacking.SuspendLayout();
			grdResPacking.WrapperCol = 0;
			grdResPacking.WrapperRow = 0;
			grdResPacking.Text = "Parameters";
			FillRowHeader();
			FillCase(CSection.eCase.ecDesign);
			FillCase(CSection.eCase.ecMax);
			FillCase(CSection.eCase.ecMin);
			grdResPacking.PopCurrentCell();
			grdResPacking.ResumeLayout();
		}

		private void FillCase(CSection.eCase aCase)
		{
			int[] array = new int[3] { 1, 5, 3 };
			int[] array2 = new int[3] { 1, 3, 2 };
			eCaseColumnInGrid[] array3 = new eCaseColumnInGrid[3]
			{
				eCaseColumnInGrid.DesignTop,
				eCaseColumnInGrid.MinTop,
				eCaseColumnInGrid.MaxTop
			};
			eCaseColumnInGrid[] array4 = new eCaseColumnInGrid[3]
			{
				eCaseColumnInGrid.DesignBottom,
				eCaseColumnInGrid.MinBottom,
				eCaseColumnInGrid.MaxBottom
			};
			grdResPacking.PushCurrentCell();
			grdResPackingSummary.PushCurrentCell();
			CResultCasePacking cResultCasePacking = mSection.CalculatedResult.get_ResCase(aCase);
			grdResPackingSummary.WrapperCol = array2[(int)aCase];
			eCaseColumnInGrid num = array3[(int)aCase];
			eCaseColumnInGrid eCaseColumnInGrid = array4[(int)aCase];
			for (eCaseColumnInGrid eCaseColumnInGrid2 = num; eCaseColumnInGrid2 <= eCaseColumnInGrid; eCaseColumnInGrid2 = checked(eCaseColumnInGrid2 + 1))
			{
				grdResPacking.WrapperCol = (int)eCaseColumnInGrid2;
				CFluidResultElement cFluidResultElement = cResultCasePacking.get_Alignment((CSection.eAlignment)checked(eCaseColumnInGrid2 - array[unchecked((int)aCase)]));
				ePackRowInGrid ePackRowInGrid = ePackRowInGrid.FF;
				checked
				{
					do
					{
						switch (ePackRowInGrid)
						{
						case ePackRowInGrid.FF:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPacking, (short)eCaseColumnInGrid2, (short)ePackRowInGrid, cFluidResultElement.FFactor, isCalculated: true);
							break;
						case ePackRowInGrid.LL:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPacking, (short)eCaseColumnInGrid2, (short)ePackRowInGrid, cFluidResultElement.LiquidLoad, isCalculated: true);
							break;
						case ePackRowInGrid.CAP:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPacking, (short)eCaseColumnInGrid2, (short)ePackRowInGrid, cFluidResultElement.Capacity, isCalculated: true);
							break;
						case ePackRowInGrid.PRESS_DRP:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPacking, (short)eCaseColumnInGrid2, (short)ePackRowInGrid, cFluidResultElement.PressureDrop, isCalculated: true);
							break;
						case ePackRowInGrid.HOLD_UP:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPackingSummary, (short)array2[unchecked((int)aCase)], 1, cResultCasePacking.AverageHoldup, isCalculated: true);
							break;
						case ePackRowInGrid.DP_SECT:
							mdlSulcolGlobals.ValueHandler.SetCellValue(grdResPackingSummary, (short)array2[unchecked((int)aCase)], 2, cResultCasePacking.PressureDrop, isCalculated: true);
							break;
						}
						ePackRowInGrid++;
					}
					while (ePackRowInGrid <= ePackRowInGrid.DP_SECT);
				}
			}
			grdResPacking.PopCurrentCell();
			grdResPackingSummary.PopCurrentCell();
		}

		private void FillCombos()
		{
			bool flag = mIgnoreEvents;
			mIgnoreEvents = true;
			FillFluidCombo();
			FillGeometryCombo();
			FillMaterialTypeCombo();
			FillPackingTypeCombo();
			mIgnoreEvents = flag;
		}

		private void FillRowHeader()
		{
			grdResPacking.PushCurrentCell();
			grdResPackingSummary.PushCurrentCell();
			CResultCasePacking cResultCasePacking = mSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign);
			grdResPackingSummary.WrapperCol = 0;
			grdResPacking.WrapperCol = 0;
			CFluidResultElement cFluidResultElement = cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop);
			grdResPacking.WrapperRow = 1;
			grdResPacking.Text = cFluidResultElement.FFactor.ToolTipInformation + " " + cFluidResultElement.FFactor.Label;
			grdResPacking.WrapperRow = 2;
			grdResPacking.Text = cFluidResultElement.LiquidLoad.ToolTipInformation + " " + cFluidResultElement.LiquidLoad.Label;
			grdResPacking.WrapperRow = 3;
			grdResPacking.Text = cFluidResultElement.Capacity.ToolTipInformation + " " + cFluidResultElement.Capacity.Label;
			grdResPacking.WrapperRow = 4;
			grdResPacking.Text = cFluidResultElement.PressureDrop.ToolTipInformation + " " + cFluidResultElement.PressureDrop.Label;
			grdResPackingSummary.WrapperRow = 1;
			grdResPackingSummary.Text = cResultCasePacking.AverageHoldup.ToolTipInformation + " " + cResultCasePacking.AverageHoldup.Label;
			grdResPackingSummary.WrapperRow = 2;
			grdResPackingSummary.Text = cResultCasePacking.PressureDrop.ToolTipInformation + " " + cResultCasePacking.PressureDrop.Label;
			grdResPacking.Refresh();
			grdResPacking.PopCurrentCell();
			grdResPackingSummary.PopCurrentCell();
		}

		private void FillSheetThicknessCombo()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			short num5 = default(short);
			int num2 = default(int);
			int num3 = default(int);
			short selectedIndex = default(short);
			PackingType packingType = default(PackingType);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						num5 = 0;
						goto IL_0005;
					case 558:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0005;
								case 3:
									goto IL_000a;
								case 4:
									goto IL_001d;
								case 5:
									goto IL_0031;
								case 6:
								case 15:
									goto IL_00ce;
								case 16:
									goto IL_00df;
								case 17:
								case 18:
									goto IL_0118;
								case 19:
									goto IL_011e;
								case 21:
									goto IL_0130;
								case 22:
									goto end_IL_0000_2;
								case 25:
									num = 25;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",frmPackingGeomDetails.FillSheetThicknessCombo", Information.Err().Description);
									goto case 26;
								case 26:
									num = 26;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 20:
								case 23:
								case 24:
								case 27:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_011e:
						num = 19;
						cboSheetThickness.SelectedIndex = selectedIndex;
						goto end_IL_0000_3;
						IL_0005:
						num = 2;
						selectedIndex = -1;
						goto IL_000a;
						IL_000a:
						num = 3;
						cboSheetThickness.Items.Clear();
						goto IL_001d;
						IL_001d:
						num = 4;
						packingType = mdlPackingCalc.Packtxt2PackObject(cboPackingType.Text);
						goto IL_0031;
						IL_0031:
						num = 5;
						if (packingType != null)
						{
							foreach (double item in packingType.Thickness)
							{
								cboSheetThickness.Items.Add(Conversions.ToString(item));
								double num6 = item;
								double num7 = Conversions.ToDouble(Strings.Format(mSection.GeometryData.Thickness.SI, mSection.GeometryData.Thickness.get_FormatStringByUnitType(mdlSulcolGlobals.UnitType.SI)));
								if (num6 == num7)
								{
									selectedIndex = num5;
								}
								num5 = checked((short)(num5 + 1));
							}
							goto IL_00ce;
						}
						goto IL_0130;
						IL_0130:
						num = 21;
						break;
						IL_00ce:
						num = 15;
						if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
						{
							goto IL_00df;
						}
						goto IL_0118;
						IL_00df:
						num = 16;
						mdlSulcolGlobals.ConvertComboValuesToUS(cboSheetThickness, mSection.GeometryData.Thickness.conversionFactorToSI, mSection.GeometryData.Thickness.FormatString);
						goto IL_0118;
						IL_0118:
						num = 18;
						selectedIndex = 0;
						goto IL_011e;
						end_IL_0000_2:
						break;
					}
					num = 22;
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Missing master data: %1!", "Sheetthickness");
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 558;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void FillPackingTypeCombo()
		{
			cboPackingType.Items.Clear();
			if (Operators.CompareString(Interaction.Command(), "UOP", TextCompare: false) == 0)
			{
				mdlPackingCalc.packingTypes[39].Active = true;
			}
			foreach (KeyValuePair<int, PackingType> packingType in mdlPackingCalc.packingTypes)
			{
				if (packingType.Value.Active)
				{
					cboPackingType.Items.Add(packingType.Value.TypeName);
				}
			}
			if (mPackingTypeGui != null)
			{
				mPackingTypeGui.ReInit();
			}
		}

		private void FillMaterialTypeCombo()
		{
			cboMaterial.Items.Clear();
			checked
			{
				switch (mdlPackingCalc.Packtxt2index(mSection.PackingGeometryData.PackingType.RawValue))
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 24:
				case 29:
				case 30:
				case 41:
				case 42:
				case 45:
				case 47:
				case 48:
				case 49:
				case 60:
				case 61:
				case 67:
				case 68:
				case 72:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 79:
				{
					int num = 0;
					do
					{
						cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num++;
					}
					while (num <= 4);
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(31)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					num = 5;
					do
					{
						cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num++;
					}
					while (num <= 20);
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(32)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(21)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(22)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				}
				case 15:
				case 16:
				case 17:
				case 34:
				case 69:
				{
					int num = 23;
					do
					{
						cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num++;
					}
					while (num <= 25);
					break;
				}
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 46:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				case 58:
				case 59:
				case 62:
				case 63:
				case 64:
				case 65:
				case 66:
				case 70:
				case 71:
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(29)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(1)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(2)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(3)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(4)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(31)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(5)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(7)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(12)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case 23:
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(26)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case 25:
				case 26:
				case 27:
				case 31:
				case 32:
				case 44:
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(27)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case 28:
				case 33:
				case 43:
					cboMaterial.Items.Add(mMaterialProvider.get_PackingMaterials(Conversions.ToString(28)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				}
				cboMaterial.Items.Add("Other...");
				if (mMaterialTypeGui != null)
				{
					mMaterialTypeGui.ReInit();
				}
			}
		}

		private void FillFluidCombo()
		{
			bool flag = mIgnoreEvents;
			cboFluidNames.Items.Clear();
			mIgnoreEvents = true;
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
			txtFluidName.Text = mSection.fluidData.FluidName.ValueAsString;
			mIgnoreEvents = flag;
		}

		public void FillGeometryCombo()
		{
			bool flag = mIgnoreEvents;
			cboGeomName.Items.Clear();
			mIgnoreEvents = true;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.PackingGeometries.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPackingGeometry cPackingGeometry = (CPackingGeometry)enumerator.Current;
					cboGeomName.Items.Add(cPackingGeometry.GeometryName);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cboGeomName.Text = mSection.GeometryData.GeometryName;
			mIgnoreEvents = flag;
		}

		private void HandlePackTypeComboChange(bool aInitializing = false)
		{
			cboPackingType.ForeColor = Color.Black;
			FillMaterialTypeCombo();
			FillSheetThicknessCombo();
			if (!aInitializing)
			{
				cboSheetThickness.SelectedIndex = 0;
			}
			if (!mIgnoreEvents && (!mSection.PackingGeometryData.IsRing & mSection.PackingGeometryData.HeightIsCalculated.RawValue))
			{
				DetermineDefaultNTSM();
			}
			HandleSpecialTypes();
			string left = mDeviceTypeDictionary[cboPackingType.Text];
			cmdPackingType.Enabled = Operators.CompareString(left, string.Empty, TextCompare: false) != 0;
		}

		private void HandleSpecialTypes()
		{
			Control control = fraParameterSelection;
			if (mSection.PackingGeometryData.Thickness.get_RawValue(mdlSulcolGlobals.UnitType.US) == 0.0)
			{
				mSection.PackingGeometryData.Thickness.ConstraintValueMinUs = -1E-06;
				mSection.PackingGeometryData.Thickness.WarnConstraintValueMinUs = -1E-06;
			}
			else
			{
				mSection.PackingGeometryData.Thickness.ConstraintValueMinUs = 0.0;
				mSection.PackingGeometryData.Thickness.WarnConstraintValueMinUs = 0.0;
			}
			if (mSection.PackingGeometryData.IsRing && mSection.PackingGeometryData.HeightIsCalculated.RawValue)
			{
				mSection.PackingGeometryData.HeightIsCalculated.RawValue = false;
			}
			fraKSP11_12.Top = 6000;
			fraOF_C_36.Top = 6000;
			Panel1.Visible = false;
			fraKSP11_12.Visible = false;
			fraOF_C_36.Visible = true;
			checked
			{
				switch (cboPackingType.Text)
				{
				case "KSP11":
				case "KSP12":
				{
					Panel1.Visible = true;
					Point point2 = (fraKSP11_12.Location = new Point(0, 0));
					fraKSP11_12.Visible = true;
					Height = (int)Math.Round((double)control.Bottom + 33.333333333333336 + (double)fraKSP11_12.Height);
					if (!mCatalystSizeGui.IsInitialized())
					{
						mCatalystSizeGui.Init(mSection.PackingGeometryData.CatalystProperties.Size, mErrorHandler, CGUIValue.eValueType.vtNumeric);
						mCatalystSizeGui.ConnectTextBox(txtCatalystSize);
					}
					if (!mCatalystPorosityGui.IsInitialized())
					{
						mCatalystPorosityGui.Init(mSection.PackingGeometryData.CatalystProperties.Porosity, mErrorHandler, CGUIValue.eValueType.vtNumeric);
						mCatalystPorosityGui.ConnectTextBox(txtCatalystPopsity);
					}
					break;
				}
				case "OF-C.36":
				{
					Panel1.Visible = true;
					Point point2 = (fraOF_C_36.Location = new Point(0, 0));
					fraOF_C_36.Visible = true;
					Height = (int)Math.Round((double)control.Bottom + 33.333333333333336 + (double)fraOF_C_36.Height);
					if (!mNoOfM250XLayersGui.IsInitialized())
					{
						mNoOfM250XLayersGui.Init(mSection.PackingGeometryData.NoOfM250XLayers, mErrorHandler, CGUIValue.eValueType.vtNumeric);
						mNoOfM250XLayersGui.ConnectTextBox(txtNoOfM250XLayers);
					}
					break;
				}
				default:
					Height = (int)Math.Round((double)control.Bottom + 33.333333333333336);
					break;
				}
			}
		}

		private void DoCalculation()
		{
			mdlSulcolGlobals.gProject.Modified = true;
			if (!mIgnoreEvents)
			{
				if (mCalcHeight)
				{
					mSection.PackingGeometryData.CalculateHeight(aForceCalculation: true);
					mCalcHeight = false;
				}
				mErrorHandler.ResetError(txtNTSMExpected);
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, mSection.GeometryData);
				FillGrid();
				mdlInternalsCalc.CalculateInternals(mSection);
			}
		}

		private void DetermineDefaultNTSM()
		{
			bool flag = mIgnoreEvents;
			mIgnoreEvents = true;
			PackingType packingType = mdlPackingCalc.Packtxt2PackObject(cboPackingType.Text);
			mSection.PackingGeometryData.NTSMReq.set_UnifiedValue(aForceThrough: false, packingType.DefaultNTSM);
			mIgnoreEvents = flag;
		}

		private void cboFluidNames_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mIgnoreEvents && !mInitializing)
			{
				if (!mdlSulcolGlobals.gProject.SectionController.SetFluidData(mSection, Support.GetItemString(cboFluidNames, cboFluidNames.SelectedIndex)))
				{
					Interaction.MsgBox("Can not set fluid data.");
				}
				FillFluidCombo();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, mSection.fluidData);
			}
		}

		private void cboGeomName_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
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
					case 337:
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
									goto IL_007a;
								case 12:
									goto IL_0095;
								case 13:
									goto end_IL_0000_3;
								case 15:
									num = 15;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",frmPackingGeomDetails.cboGeomName_Click", Information.Err().Description);
									goto case 16;
								case 16:
									num = 16;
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
								case 14:
								case 17:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_0095:
						num = 12;
						InitComponents();
						break;
						IL_000f:
						num = 4;
						if (mIgnoreEvents)
						{
							goto end_IL_0000;
						}
						goto IL_001e;
						IL_001e:
						num = 7;
						if (!mdlSulcolGlobals.gProject.SectionController.SetGeometryData(mSection, Support.GetItemString(cboGeomName, cboGeomName.SelectedIndex)))
						{
							goto IL_004d;
						}
						goto IL_005c;
						IL_004d:
						num = 8;
						Interaction.MsgBox("Can not set geometry data.");
						goto IL_005c;
						IL_005c:
						num = 10;
						ctlFlowMultiplier.FlowMultiplier = mSection.PackingGeometryData.FlowMultiplier;
						goto IL_007a;
						IL_007a:
						num = 11;
						FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, mSection.GeometryData);
						goto IL_0095;
						end_IL_0000_3:
						break;
					}
					num = 13;
					FillCombos();
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 337;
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

		private void cboPackingType_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			mPackingTypeChanging = true;
		}

		private void cboSheetThickness_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void cboSheetThickness_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void chkHalfHeight_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				if (!mSection.PackingGeometryData.HeightIsCalculated.RawValue)
				{
					mCalcHeight = true;
				}
				DoCalculation();
			}
		}

		private void cmdCapacityDiagram_Click(object eventSender, EventArgs eventArgs)
		{
			frmCapacityDiagram frmCapacityDiagram2 = FormAccess.FormCapacityDiagram();
			frmCapacityDiagram2.section = mSection;
			frmCapacityDiagram2.Show();
			frmCapacityDiagram2.BringToFront();
		}

		private void cmdFluidPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip mnuFluidPopup = FormAccess.FormMain().mnuFluidPopup;
			Button control = cmdFluidPopup;
			Point position = new Point(cmdFluidPopup.Width, 0);
			mnuFluidPopup.Show(control, position);
		}

		private void cmdGeometryPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuGeometryPopup;
			Button control = cmdGeometryPopup;
			Point position = new Point(cmdGeometryPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void cmdInternals_Click(object eventSender, EventArgs eventArgs)
		{
			MsgBoxResult msgBoxResult = Interaction.MsgBox("Do you really want to overwrite the internal configuration with the recommended one?", MsgBoxStyle.YesNo, "Set recommended values");
			if (msgBoxResult == MsgBoxResult.Yes)
			{
				InitInternals();
			}
			mdlInternalsCalc.CalculateInternals(mSection);
		}

		private void InitInternals()
		{
			CInternalVars iv = new CInternalVars();
			iv.Init(mSection);
			mdlInternalsCalc.MakeRecommendation(ref iv);
			ctrlStreams.MakeRecommendation(iv);
			iv.WriteBack();
			ctlDistributor.ReInit();
			ctlCollector.ReInit();
			ctlSupport.ReInit();
		}

		private void ctlFlowMultiplier_Changed(object Sender, EventArgs e)
		{
			if (!mIgnoreEvents)
			{
				DoCalculation();
			}
		}

		private void ctlFlowMultiplier_MaxButtonClick(object Sender, EventArgs e)
		{
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.LiquidMax);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.GasMax);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.LiquidMax);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.GasMax);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, null, mSection);
			DoCalculation();
		}

		private void ctlFlowMultiplier_MinButtonClick(object Sender, EventArgs e)
		{
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.LiquidMin);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.GasMin);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.LiquidMin);
			mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.set_RawValue(mdlSulcolGlobals.UnitType.US, mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.PackingGeometryData.FlowMultiplier.GasMin);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, null, mSection);
			DoCalculation();
		}

		private void ctlSectionChooser_ChooseFirst(object Sender, EventArgs e)
		{
			CSection firstPacking = mdlSulcolGlobals.gProject.SectionController.FirstPacking;
			SetNewSection(firstPacking);
		}

		private void ctlSectionChooser_ChooseLast(object Sender, EventArgs e)
		{
			CSection lastPacking = mdlSulcolGlobals.gProject.SectionController.LastPacking;
			SetNewSection(lastPacking);
		}

		private void ctlSectionChooser_ChooseNext(object Sender, EventArgs e)
		{
			CSection newSection = mdlSulcolGlobals.gProject.SectionController.get_NextPacking(checked((short)mSection.SectionNumber));
			SetNewSection(newSection);
		}

		private void ctlSectionChooser_ChoosePrev(object Sender, EventArgs e)
		{
			CSection newSection = mdlSulcolGlobals.gProject.SectionController.get_PrevPacking(checked((short)mSection.SectionNumber));
			SetNewSection(newSection);
		}

		private void SetNewSection(CSection aSection)
		{
			if (aSection != null)
			{
				section = aSection;
			}
		}

		private void SetChoosenItemText(CSection aSection)
		{
			ctlSectionChooser.ChoosenItemText = "Section " + Conversions.ToString(aSection.SectionNumber);
		}

		private void SetFormCaption(CSection aSection)
		{
			Text = "Geometry details for packing section no. " + Conversions.ToString(aSection.SectionNumber);
			SetChoosenItemText(aSection);
		}

		private void frmPackingGeomDetails_Disposed(object sender, EventArgs e)
		{
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			mDeviceTypeDictionary = null;
		}

		private void frmPackingGeomDetails_Activated(object eventSender, EventArgs eventArgs)
		{
			switch (mMaterialProvider.Mode)
			{
			case CMaterialProvider.eMaterialMode.AISI:
				optMaterial_AISI.Checked = true;
				break;
			case CMaterialProvider.eMaterialMode.DIN:
			case CMaterialProvider.eMaterialMode.UNDEF:
				optMaterial_DIN.Checked = true;
				break;
			}
			FillGrid();
			DoCalculation();
			ctlDistributor.ReInit();
			ctlCollector.ReInit();
			ctlSupport.ReInit();
		}

		private Dictionary<string, string> GetDevices()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<int, PackingType> packingType in mdlPackingCalc.packingTypes)
			{
				dictionary.Add(packingType.Value.TypeName, packingType.Value.Helptopic);
			}
			return dictionary;
		}

		private void frmPackingGeomDetails_FormClosed(object sender, FormClosedEventArgs e)
		{
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, null, mSection);
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
			mMaterialProvider = null;
			mSection = null;
			DisposeGuiValues();
			ClassExtensions.DisposeIfNotNothing(mHeightNTSMConnector);
			mHeightNTSMConnector = null;
			mNTSMHETPProperty = null;
			mNoNts = null;
		}

		private void frmTrayGeomDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
				return;
			}
			if (cboPackingType.Focused)
			{
				short num = mdlPackingCalc.Packtxt2index(cboPackingType.Text);
				if (num == -1)
				{
					Interaction.MsgBox("The packing type is invalid please choose a correct one.", MsgBoxStyle.Critical, "Invalid packing type");
					mdlSupport.MarkAndFocus(cboPackingType);
					e.Cancel = true;
					return;
				}
				mSection.PackingGeometryData.PackingType.RawValue = cboPackingType.Text;
				DoCalculation();
				mPackingTypeChanging = false;
			}
			mIgnoreEvents = true;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mPackingTypeGui);
			mPackingTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mMaterialTypeGui);
			mMaterialTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightGui);
			mHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mReserveHeightGui);
			mReserveHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mNTSGui);
			mNTSGui = null;
			ClassExtensions.DisposeIfNotNothing(mNTSMGui);
			mNTSMGui = null;
			ClassExtensions.DisposeIfNotNothing(mCatalystSizeGui);
			mCatalystSizeGui = null;
			ClassExtensions.DisposeIfNotNothing(mCatalystPorosityGui);
			mCatalystPorosityGui = null;
			ClassExtensions.DisposeIfNotNothing(mNoOfM250XLayersGui);
			mNoOfM250XLayersGui = null;
			ClassExtensions.DisposeIfNotNothing(mDiameterGui);
			mDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mThicknessGui);
			mThicknessGui = null;
			ClassExtensions.DisposeIfNotNothing(mHasHalfHeightGui);
			mHasHalfHeightGui = null;
		}

		private void grdResPacking_MouseMoveEvent(object eventSender, MouseEventArgs eventArgs)
		{
			CValue cValue = null;
			int outColumnIndex = default(int);
			int outRowIndex = default(int);
			grdResPacking.WrapperGetCellFromScreenCoord(ref outColumnIndex, ref outRowIndex, eventArgs.X, eventArgs.Y);
			if (outRowIndex >= 0)
			{
				CResultCasePacking cResultCasePacking = mSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign);
				switch (outRowIndex)
				{
				case 0:
					cValue = cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).FFactor;
					break;
				case 1:
					cValue = cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).LiquidLoad;
					break;
				case 2:
					cValue = cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).Capacity;
					break;
				case 3:
					cValue = cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).PressureDrop;
					break;
				}
				if (cValue != null)
				{
					ToolTip1.SetToolTip(grdResPacking, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
				}
			}
		}

		private void grdResPackingSummary_MouseMoveEvent(object eventSender, MouseEventArgs eventArgs)
		{
			CValue cValue = null;
			int outColumnIndex = default(int);
			int outRowIndex = default(int);
			grdResPackingSummary.WrapperGetCellFromScreenCoord(ref outColumnIndex, ref outRowIndex, eventArgs.X, eventArgs.Y);
			if (outRowIndex >= 0)
			{
				CResultCasePacking cResultCasePacking = mSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign);
				switch (outRowIndex)
				{
				case 0:
					cValue = cResultCasePacking.AverageHoldup;
					break;
				case 1:
					cValue = cResultCasePacking.PressureDrop;
					break;
				}
				ToolTip1.SetToolTip(grdResPackingSummary, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
			}
		}

		private void cboMaterial_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				if (!mSection.PackingGeometryData.HeightIsCalculated.RawValue)
				{
					mCalcHeight = true;
				}
				DoCalculation();
			}
		}

		private void cboMaterial_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode aNewMode)
		{
			if (IsInitialized())
			{
				if (Operators.CompareString(mSection.PackingGeometryData.MaterialType.RawValue, string.Empty, TextCompare: false) == 0)
				{
					mSection.PackingGeometryData.MaterialType.RawValue = mMaterialProvider.get_PackingMaterials("304").get_Description(CMaterialProvider.eMaterialMode.UNDEF);
				}
				else
				{
					mSection.PackingGeometryData.MaterialType.RawValue = mMaterialProvider.get_PackingMaterials(mSection.PackingGeometryData.MaterialType.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
				}
				FillMaterialTypeCombo();
				switch (mMaterialProvider.Mode)
				{
				case CMaterialProvider.eMaterialMode.DIN:
				case CMaterialProvider.eMaterialMode.UNDEF:
					optMaterial_AISI.Checked = false;
					optMaterial_DIN.Checked = true;
					break;
				case CMaterialProvider.eMaterialMode.AISI:
					optMaterial_DIN.Checked = false;
					optMaterial_AISI.Checked = true;
					break;
				}
			}
		}

		private void mNTSMHETPProperty_Changed()
		{
			InitNTSMHETP();
		}

		public void mnuGeometryPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewGeometryData(mSection);
			FillGeometryCombo();
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
		}

		public void mnuGeometryPopupRename_Click(object eventSender, EventArgs eventArgs)
		{
			string text = cboGeomName.Text;
			string text2 = Strings.Left(Interaction.InputBox("Please enter a new geometry data name", "Change geometry data name", text), 20);
			if ((Strings.StrComp(text, text2, CompareMethod.Text) != 0) & (Strings.Len(text2) > 0))
			{
				mSection.GeometryData.GeometryName = text2;
				FillGeometryCombo();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
			}
		}

		private void mPackingTypeGui_Click()
		{
			HandlePackTypeComboChange();
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			if (IsInitialized())
			{
				FillSheetThicknessCombo();
				InitInternalControls();
			}
		}

		private void InitInternalControls()
		{
			ctlDistributor.Init(mSection);
			ctlCollector.Init(mSection);
			ctlSupport.Init(mSection);
			ctrlStreams.Init(mSection);
		}

		private void cboPackingType_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && mPackingTypeChanging)
			{
				short num = mdlPackingCalc.Packtxt2index(cboPackingType.Text);
				if (num != -1)
				{
					mSection.PackingGeometryData.PackingType.RawValue = cboPackingType.Text;
					HandlePackTypeComboChange();
				}
				else
				{
					cboPackingType.ForeColor = Color.Red;
				}
			}
		}

		private void cboPackingType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void cboPackingType_Leave(object eventSender, EventArgs eventArgs)
		{
			short num = mdlPackingCalc.Packtxt2index(cboPackingType.Text);
			if (num == -1)
			{
				Interaction.MsgBox("The packing type is invalid please choose a correct one.", MsgBoxStyle.Critical, "Invalid packing type");
				mdlSupport.MarkAndFocus(cboPackingType);
			}
			else
			{
				mSection.PackingGeometryData.PackingType.RawValue = cboPackingType.Text;
				DoCalculation();
			}
			mPackingTypeChanging = false;
		}

		private void optMaterial_AISI_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				mdlSulcolGlobals.gProject.MaterialProvider.Mode = CMaterialProvider.eMaterialMode.AISI;
			}
		}

		private void optMaterial_DIN_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				mdlSulcolGlobals.gProject.MaterialProvider.Mode = CMaterialProvider.eMaterialMode.DIN;
			}
		}

		private void txtCatalystPopsity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtCatalystSize_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtDiameter_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtHeight_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mIgnoreEvents)
			{
				DoCalculation();
			}
		}

		private void txtNoOfM250XLayers_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtNTS_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtNTSMExpected_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtReserveHeight_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void mNoNts_Changed(object aSender, EventArgs aArgs)
		{
			HandleNtsVisibility();
		}
	}
}
