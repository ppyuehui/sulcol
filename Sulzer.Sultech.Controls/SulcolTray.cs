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
	[ToolboxBitmap(typeof(SulcolTray), "TrayControl")]
	public class SulcolTray : UserControl, ISulcolControl
	{
		public delegate void CaptionChangeEventHandler();

		public delegate void DataChangedEventHandler(object Sender, EventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdSwitch")]
		private Button _cmdSwitch;

		[AccessedThroughProperty("cmdTrayGeometryPopup")]
		private Button _cmdTrayGeometryPopup;

		[AccessedThroughProperty("cmdTrayFluidPopup")]
		private Button _cmdTrayFluidPopup;

		[AccessedThroughProperty("cboGeomNames")]
		private ComboBox _cboGeomNames;

		[AccessedThroughProperty("cboFluidNames")]
		private ComboBox _cboFluidNames;

		[AccessedThroughProperty("lblEfficency")]
		private Label _lblEfficency;

		[AccessedThroughProperty("lblNTSRequired")]
		private Label _lblNTSRequired;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblNumberOfTrays")]
		private Label _lblNumberOfTrays;

		[AccessedThroughProperty("lblTraySpacing")]
		private Label _lblTraySpacing;

		[AccessedThroughProperty("lblNumberOfPasses")]
		private Label _lblNumberOfPasses;

		[AccessedThroughProperty("lblTrayType")]
		private Label _lblTrayType;

		[AccessedThroughProperty("lblDiameter")]
		private Label _lblDiameter;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("lblTraySpacingUnit")]
		private Label _lblTraySpacingUnit;

		[AccessedThroughProperty("Label27")]
		private Label _Label27;

		[AccessedThroughProperty("lblEfficencyUnit")]
		private Label _lblEfficencyUnit;

		[AccessedThroughProperty("lblHeightUnit")]
		private Label _lblHeightUnit;

		[AccessedThroughProperty("lblDiameterUnit")]
		private Label _lblDiameterUnit;

		[AccessedThroughProperty("Label28")]
		private Label _Label28;

		[AccessedThroughProperty("Label26")]
		private Label _Label26;

		[AccessedThroughProperty("lblTrayTypeCaption")]
		private Label _lblTrayTypeCaption;

		[AccessedThroughProperty("Label41")]
		private Label _Label41;

		[AccessedThroughProperty("lblNumberOfPassesCaption")]
		private Label _lblNumberOfPassesCaption;

		[AccessedThroughProperty("fraTray")]
		private GroupBox _fraTray;

		[AccessedThroughProperty("cmdGeomDetails")]
		private Button _cmdGeomDetails;

		[AccessedThroughProperty("chkSupply")]
		private CheckBox _chkSupply;

		[AccessedThroughProperty("txtSystemFactor")]
		private TextBox _txtSystemFactor;

		[AccessedThroughProperty("txtSectionRemark")]
		private TextBox _txtSectionRemark;

		[AccessedThroughProperty("cmdInsert")]
		private Button _cmdInsert;

		[AccessedThroughProperty("cmdDelete")]
		private Button _cmdDelete;

		[AccessedThroughProperty("cmdAdd")]
		private Button _cmdAdd;

		[AccessedThroughProperty("Frame2")]
		private Panel _Frame2;

		[AccessedThroughProperty("lblRhoLIco")]
		private Label _lblRhoLIco;

		[AccessedThroughProperty("lblRhoUnit")]
		private Label _lblRhoUnit;

		[AccessedThroughProperty("lblSigmaUnit")]
		private Label _lblSigmaUnit;

		[AccessedThroughProperty("lblVisG")]
		private Label _lblVisG;

		[AccessedThroughProperty("lblVisGIco")]
		private Label _lblVisGIco;

		[AccessedThroughProperty("lblVisLIco")]
		private Label _lblVisLIco;

		[AccessedThroughProperty("lblVisL")]
		private Label _lblVisL;

		[AccessedThroughProperty("lblRhoGIco")]
		private Label _lblRhoGIco;

		[AccessedThroughProperty("lblRhoG")]
		private Label _lblRhoG;

		[AccessedThroughProperty("LabelL")]
		private Label _LabelL;

		[AccessedThroughProperty("Label23")]
		private Label _Label23;

		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		[AccessedThroughProperty("lblFlowUnit")]
		private Label _lblFlowUnit;

		[AccessedThroughProperty("lblEtaUnit")]
		private Label _lblEtaUnit;

		[AccessedThroughProperty("fraFlows")]
		private GroupBox _fraFlows;

		[AccessedThroughProperty("Frame5")]
		private Panel _Frame5;

		[AccessedThroughProperty("lblDCBackupUnit")]
		private Label _lblDCBackupUnit;

		[AccessedThroughProperty("lblDCVelocityUnit")]
		private Label _lblDCVelocityUnit;

		[AccessedThroughProperty("lblDryDropUnit")]
		private Label _lblDryDropUnit;

		[AccessedThroughProperty("lblPressureDropUnit")]
		private Label _lblPressureDropUnit;

		[AccessedThroughProperty("Label25")]
		private Label _Label25;

		[AccessedThroughProperty("Label21")]
		private Label _Label21;

		[AccessedThroughProperty("Label20")]
		private Label _Label20;

		[AccessedThroughProperty("Label18")]
		private Label _Label18;

		[AccessedThroughProperty("Label32")]
		private Label _Label32;

		[AccessedThroughProperty("lblFloodUnit")]
		private Label _lblFloodUnit;

		[AccessedThroughProperty("lblDeltaPProTray")]
		private Label _lblDeltaPProTray;

		[AccessedThroughProperty("Label12")]
		private Label _Label12;

		[AccessedThroughProperty("lblDeltaP")]
		private Label _lblDeltaP;

		[AccessedThroughProperty("lblGPM1_1")]
		private Label _lblGPM1_1;

		[AccessedThroughProperty("lblWeirLoadingUnit")]
		private Label _lblWeirLoadingUnit;

		[AccessedThroughProperty("fraResults")]
		private GroupBox _fraResults;

		[AccessedThroughProperty("ctlFluidElementList")]
		private ctlControlList _ctlFluidElementList;

		[AccessedThroughProperty("Frame1")]
		private GroupBox _Frame1;

		[AccessedThroughProperty("SystemFactor_label")]
		private Label _SystemFactor_label;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("txtSection")]
		private Label _txtSection;

		[AccessedThroughProperty("lblSection")]
		private Label _lblSection;

		[AccessedThroughProperty("mnuGeomertyPopupNew")]
		private ToolStripMenuItem _mnuGeomertyPopupNew;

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

		[AccessedThroughProperty("pnlNts")]
		private Panel _pnlNts;

		[AccessedThroughProperty("lblDcTypeValue")]
		private Label _lblDcTypeValue;

		[AccessedThroughProperty("lblDcType")]
		private Label _lblDcType;

		[AccessedThroughProperty("pnlCs")]
		private Panel _pnlCs;

		[AccessedThroughProperty("lblNumberOfCs")]
		private Label _lblNumberOfCs;

		[AccessedThroughProperty("lblNumberOfCsLabel")]
		private Label _lblNumberOfCsLabel;

		private CaptionChangeEventHandler CaptionChangeEvent;

		private string mTag;

		private CSection mSection;

		private bool mIgnoreEvents;

		[AccessedThroughProperty("mFluidData")]
		private CFluidData _mFluidData;

		private CBoolGuiValue mSupply;

		private CGUIValue mDiameterGui;

		private CStringGuiValue mTrayTypeGui;

		private CStringGuiValue mDcTypeGui;

		private CIntegerGuiValue mNumberOfPassesGui;

		private CIntegerGuiValue mNumberOfCsGui;

		private CGUIValue mNumberOfTraysGui;

		private CGUIValue mTraySpacingGui;

		private CGUIValue mHeightGui;

		private CGUIValue mNTSReqGui;

		private CGUIValue mEfficencyGui;

		private CStringGuiValue mSectionRemarkGui;

		private CGUIValue mSystemFactorGui;

		private CGUIValue mFlowUnitGui;

		private CGUIValue mRhoUnitGui;

		private CGUIValue mSigmaUnitGui;

		private CGUIValue mEtaUnitGui;

		private CGUIValue mFloodUnitGui;

		private CGUIValue mWeirLoadingUnitGui;

		private CGUIValue mPressureDropUnitGui;

		private CGUIValue mDryDropUnitGui;

		private CGUIValue mDCVelocityUnitGui;

		private CGUIValue mDCFrothBackupUnitGui;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mNoNts")]
		private CBoolValue _mNoNts;

		[AccessedThroughProperty("mDryDropUnitProperty")]
		private CProperty _mDryDropUnitProperty;

		private DataChangedEventHandler DataChangedEvent;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024FillGeomCombo_00242001_0024inProc;

		[SpecialName]
		private bool _0024STATIC_0024FillFluidCombo_00242001_0024inProc;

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

		internal virtual Button cmdTrayGeometryPopup
		{
			get
			{
				return _cmdTrayGeometryPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdTrayGeometryPopup_Click;
				if (_cmdTrayGeometryPopup != null)
				{
					_cmdTrayGeometryPopup.Click -= value2;
				}
				_cmdTrayGeometryPopup = value;
				if (_cmdTrayGeometryPopup != null)
				{
					_cmdTrayGeometryPopup.Click += value2;
				}
			}
		}

		internal virtual Button cmdTrayFluidPopup
		{
			get
			{
				return _cmdTrayFluidPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdTrayFluidPopup_Click;
				if (_cmdTrayFluidPopup != null)
				{
					_cmdTrayFluidPopup.Click -= value2;
				}
				_cmdTrayFluidPopup = value;
				if (_cmdTrayFluidPopup != null)
				{
					_cmdTrayFluidPopup.Click += value2;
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

		internal virtual Label lblEfficency
		{
			get
			{
				return _lblEfficency;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEfficency = value;
			}
		}

		internal virtual Label lblNTSRequired
		{
			get
			{
				return _lblNTSRequired;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNTSRequired = value;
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

		internal virtual Label lblNumberOfTrays
		{
			get
			{
				return _lblNumberOfTrays;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfTrays = value;
			}
		}

		internal virtual Label lblTraySpacing
		{
			get
			{
				return _lblTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTraySpacing = value;
			}
		}

		internal virtual Label lblNumberOfPasses
		{
			get
			{
				return _lblNumberOfPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfPasses = value;
			}
		}

		internal virtual Label lblTrayType
		{
			get
			{
				return _lblTrayType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTrayType = value;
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

		internal virtual Label lblTraySpacingUnit
		{
			get
			{
				return _lblTraySpacingUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTraySpacingUnit = value;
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

		internal virtual Label lblEfficencyUnit
		{
			get
			{
				return _lblEfficencyUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEfficencyUnit = value;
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

		internal virtual Label lblDiameterUnit
		{
			get
			{
				return _lblDiameterUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDiameterUnit = value;
			}
		}

		internal virtual Label Label28
		{
			get
			{
				return _Label28;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label28 = value;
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

		internal virtual Label lblTrayTypeCaption
		{
			get
			{
				return _lblTrayTypeCaption;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTrayTypeCaption = value;
			}
		}

		internal virtual Label Label41
		{
			get
			{
				return _Label41;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label41 = value;
			}
		}

		internal virtual Label lblNumberOfPassesCaption
		{
			get
			{
				return _lblNumberOfPassesCaption;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfPassesCaption = value;
			}
		}

		internal virtual GroupBox fraTray
		{
			get
			{
				return _fraTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraTray = value;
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

		internal virtual Button cmdInsert
		{
			get
			{
				return _cmdInsert;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdInsert_Click;
				if (_cmdInsert != null)
				{
					_cmdInsert.Click -= value2;
				}
				_cmdInsert = value;
				if (_cmdInsert != null)
				{
					_cmdInsert.Click += value2;
				}
			}
		}

		internal virtual Button cmdDelete
		{
			get
			{
				return _cmdDelete;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDelete_Click;
				if (_cmdDelete != null)
				{
					_cmdDelete.Click -= value2;
				}
				_cmdDelete = value;
				if (_cmdDelete != null)
				{
					_cmdDelete.Click += value2;
				}
			}
		}

		internal virtual Button cmdAdd
		{
			get
			{
				return _cmdAdd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = cmdAdd_DragOver;
				DragEventHandler value3 = cmdAdd_DragDrop;
				EventHandler value4 = cmdAdd_Click;
				if (_cmdAdd != null)
				{
					_cmdAdd.DragOver -= value2;
					_cmdAdd.DragDrop -= value3;
					_cmdAdd.Click -= value4;
				}
				_cmdAdd = value;
				if (_cmdAdd != null)
				{
					_cmdAdd.DragOver += value2;
					_cmdAdd.DragDrop += value3;
					_cmdAdd.Click += value4;
				}
			}
		}

		internal virtual Panel Frame2
		{
			get
			{
				return _Frame2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame2 = value;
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

		internal virtual Label LabelL
		{
			get
			{
				return _LabelL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelL = value;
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

		internal virtual Panel Frame5
		{
			get
			{
				return _Frame5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame5 = value;
			}
		}

		internal virtual Label lblDCBackupUnit
		{
			get
			{
				return _lblDCBackupUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCBackupUnit = value;
			}
		}

		internal virtual Label lblDCVelocityUnit
		{
			get
			{
				return _lblDCVelocityUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCVelocityUnit = value;
			}
		}

		internal virtual Label lblDryDropUnit
		{
			get
			{
				return _lblDryDropUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDryDropUnit = value;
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

		internal virtual Label Label21
		{
			get
			{
				return _Label21;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label21 = value;
			}
		}

		internal virtual Label Label20
		{
			get
			{
				return _Label20;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label20 = value;
			}
		}

		internal virtual Label Label18
		{
			get
			{
				return _Label18;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label18 = value;
			}
		}

		internal virtual Label Label32
		{
			get
			{
				return _Label32;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label32 = value;
			}
		}

		internal virtual Label lblFloodUnit
		{
			get
			{
				return _lblFloodUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFloodUnit = value;
			}
		}

		internal virtual Label lblDeltaPProTray
		{
			get
			{
				return _lblDeltaPProTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDeltaPProTray = value;
			}
		}

		internal virtual Label Label12
		{
			get
			{
				return _Label12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label12 = value;
			}
		}

		internal virtual Label lblDeltaP
		{
			get
			{
				return _lblDeltaP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDeltaP = value;
			}
		}

		internal virtual Label lblGPM1_1
		{
			get
			{
				return _lblGPM1_1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGPM1_1 = value;
			}
		}

		internal virtual Label lblWeirLoadingUnit
		{
			get
			{
				return _lblWeirLoadingUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeirLoadingUnit = value;
			}
		}

		internal virtual GroupBox fraResults
		{
			get
			{
				return _fraResults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraResults = value;
			}
		}

		internal virtual ctlControlList ctlFluidElementList
		{
			get
			{
				return _ctlFluidElementList;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlControlList.OnCurrentControlChangeEventHandler obj = ctlFluidElementList_OnCurrentControlChange;
				if (_ctlFluidElementList != null)
				{
					_ctlFluidElementList.OnCurrentControlChange -= obj;
				}
				_ctlFluidElementList = value;
				if (_ctlFluidElementList != null)
				{
					_ctlFluidElementList.OnCurrentControlChange += obj;
				}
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

		internal virtual ToolStripMenuItem mnuGeomertyPopupNew
		{
			get
			{
				return _mnuGeomertyPopupNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuGeomertyPopupNew_Click;
				if (_mnuGeomertyPopupNew != null)
				{
					_mnuGeomertyPopupNew.Click -= value2;
				}
				_mnuGeomertyPopupNew = value;
				if (_mnuGeomertyPopupNew != null)
				{
					_mnuGeomertyPopupNew.Click += value2;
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

		internal virtual Label lblDcTypeValue
		{
			get
			{
				return _lblDcTypeValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = lblDcTypeValue_TextChanged;
				if (_lblDcTypeValue != null)
				{
					_lblDcTypeValue.TextChanged -= value2;
				}
				_lblDcTypeValue = value;
				if (_lblDcTypeValue != null)
				{
					_lblDcTypeValue.TextChanged += value2;
				}
			}
		}

		internal virtual Label lblDcType
		{
			get
			{
				return _lblDcType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDcType = value;
			}
		}

		internal virtual Panel pnlCs
		{
			get
			{
				return _pnlCs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlCs = value;
			}
		}

		internal virtual Label lblNumberOfCs
		{
			get
			{
				return _lblNumberOfCs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfCs = value;
			}
		}

		internal virtual Label lblNumberOfCsLabel
		{
			get
			{
				return _lblNumberOfCsLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfCsLabel = value;
			}
		}

		private virtual CFluidData mFluidData
		{
			get
			{
				return _mFluidData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CFluidData.FluidelementRemovedEventHandler obj = mFluidData_FluidelementRemoved;
				CFluidData.FluidElementAddedEventHandler obj2 = mFluidData_FluidElementAdded;
				if (_mFluidData != null)
				{
					_mFluidData.FluidelementRemoved -= obj;
					_mFluidData.FluidElementAdded -= obj2;
				}
				_mFluidData = value;
				if (_mFluidData != null)
				{
					_mFluidData.FluidelementRemoved += obj;
					_mFluidData.FluidElementAdded += obj2;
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

		private virtual CProperty mDryDropUnitProperty
		{
			get
			{
				return _mDryDropUnitProperty;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CProperty.ChangedEventHandler obj = mDryDropUnitProperty_Changed;
				if (_mDryDropUnitProperty != null)
				{
					_mDryDropUnitProperty.Changed -= obj;
				}
				_mDryDropUnitProperty = value;
				if (_mDryDropUnitProperty != null)
				{
					_mDryDropUnitProperty.Changed += obj;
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
				mFluidData = mSection.fluidData;
				mDryDropUnitProperty = mdlSulcolGlobals.Properties.get_Prop("DryDropUnit");
				InitCompoment();
			}
		}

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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.SulcolTray));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdSwitch = new System.Windows.Forms.Button();
			this.txtSystemFactor = new System.Windows.Forms.TextBox();
			this.cmdInsert = new System.Windows.Forms.Button();
			this.cmdDelete = new System.Windows.Forms.Button();
			this.cmdAdd = new System.Windows.Forms.Button();
			this.Label25 = new System.Windows.Forms.Label();
			this.Label21 = new System.Windows.Forms.Label();
			this.Label18 = new System.Windows.Forms.Label();
			this.fraTray = new System.Windows.Forms.GroupBox();
			this.pnlCs = new System.Windows.Forms.Panel();
			this.lblNumberOfCs = new System.Windows.Forms.Label();
			this.lblNumberOfCsLabel = new System.Windows.Forms.Label();
			this.lblDcTypeValue = new System.Windows.Forms.Label();
			this.lblDcType = new System.Windows.Forms.Label();
			this.pnlNts = new System.Windows.Forms.Panel();
			this.lblEfficency = new System.Windows.Forms.Label();
			this.lblNTSRequired = new System.Windows.Forms.Label();
			this.Label27 = new System.Windows.Forms.Label();
			this.lblEfficencyUnit = new System.Windows.Forms.Label();
			this.Label26 = new System.Windows.Forms.Label();
			this.cmdTrayGeometryPopup = new System.Windows.Forms.Button();
			this.cmdTrayFluidPopup = new System.Windows.Forms.Button();
			this.cboGeomNames = new System.Windows.Forms.ComboBox();
			this.cboFluidNames = new System.Windows.Forms.ComboBox();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblNumberOfTrays = new System.Windows.Forms.Label();
			this.lblTraySpacing = new System.Windows.Forms.Label();
			this.lblNumberOfPasses = new System.Windows.Forms.Label();
			this.lblTrayType = new System.Windows.Forms.Label();
			this.lblDiameter = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.lblTraySpacingUnit = new System.Windows.Forms.Label();
			this.lblHeightUnit = new System.Windows.Forms.Label();
			this.lblDiameterUnit = new System.Windows.Forms.Label();
			this.Label28 = new System.Windows.Forms.Label();
			this.lblTrayTypeCaption = new System.Windows.Forms.Label();
			this.Label41 = new System.Windows.Forms.Label();
			this.lblNumberOfPassesCaption = new System.Windows.Forms.Label();
			this.cmdGeomDetails = new System.Windows.Forms.Button();
			this.chkSupply = new System.Windows.Forms.CheckBox();
			this.txtSectionRemark = new System.Windows.Forms.TextBox();
			this.fraFlows = new System.Windows.Forms.GroupBox();
			this.Frame2 = new System.Windows.Forms.Panel();
			this.lblRhoLIco = new System.Windows.Forms.Label();
			this.lblRhoUnit = new System.Windows.Forms.Label();
			this.lblSigmaUnit = new System.Windows.Forms.Label();
			this.lblVisG = new System.Windows.Forms.Label();
			this.lblVisGIco = new System.Windows.Forms.Label();
			this.lblVisLIco = new System.Windows.Forms.Label();
			this.lblVisL = new System.Windows.Forms.Label();
			this.lblRhoGIco = new System.Windows.Forms.Label();
			this.lblRhoG = new System.Windows.Forms.Label();
			this.LabelL = new System.Windows.Forms.Label();
			this.Label23 = new System.Windows.Forms.Label();
			this.Label15 = new System.Windows.Forms.Label();
			this.Label7 = new System.Windows.Forms.Label();
			this.lblFlowUnit = new System.Windows.Forms.Label();
			this.lblEtaUnit = new System.Windows.Forms.Label();
			this.fraResults = new System.Windows.Forms.GroupBox();
			this.Frame5 = new System.Windows.Forms.Panel();
			this.lblDCBackupUnit = new System.Windows.Forms.Label();
			this.lblDCVelocityUnit = new System.Windows.Forms.Label();
			this.lblDryDropUnit = new System.Windows.Forms.Label();
			this.lblPressureDropUnit = new System.Windows.Forms.Label();
			this.Label20 = new System.Windows.Forms.Label();
			this.Label32 = new System.Windows.Forms.Label();
			this.lblFloodUnit = new System.Windows.Forms.Label();
			this.lblDeltaPProTray = new System.Windows.Forms.Label();
			this.Label12 = new System.Windows.Forms.Label();
			this.lblDeltaP = new System.Windows.Forms.Label();
			this.lblGPM1_1 = new System.Windows.Forms.Label();
			this.lblWeirLoadingUnit = new System.Windows.Forms.Label();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.ctlFluidElementList = new Sulzer.Sultech.Controls.ctlControlList();
			this.SystemFactor_label = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.txtSection = new System.Windows.Forms.Label();
			this.lblSection = new System.Windows.Forms.Label();
			this.MainMenu1 = new System.Windows.Forms.MenuStrip();
			this.mnuGeometryPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuGeomertyPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuGeometryPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuFluidPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraTray.SuspendLayout();
			this.pnlCs.SuspendLayout();
			this.pnlNts.SuspendLayout();
			this.fraFlows.SuspendLayout();
			this.fraResults.SuspendLayout();
			this.Frame1.SuspendLayout();
			this.mnuGeometryPopup.SuspendLayout();
			this.mnuFluidPopup.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdSwitch.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSwitch.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSwitch.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdSwitch.Image = (System.Drawing.Image)resources.GetObject("cmdSwitch.Image");
			System.Drawing.Point point2 = (this.cmdSwitch.Location = new System.Drawing.Point(8, 109));
			this.cmdSwitch.Name = "cmdSwitch";
			this.cmdSwitch.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdSwitch.Size = new System.Drawing.Size(31, 32));
			this.cmdSwitch.TabIndex = 9;
			this.cmdSwitch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdSwitch, " Replace Section with Packing");
			this.cmdSwitch.UseVisualStyleBackColor = false;
			this.txtSystemFactor.AcceptsReturn = true;
			this.txtSystemFactor.BackColor = System.Drawing.SystemColors.Window;
			this.txtSystemFactor.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSystemFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSystemFactor.Location = new System.Drawing.Point(523, 213));
			this.txtSystemFactor.MaxLength = 20;
			this.txtSystemFactor.Name = "txtSystemFactor";
			this.txtSystemFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSystemFactor.Size = new System.Drawing.Size(40, 20));
			this.txtSystemFactor.TabIndex = 6;
			this.txtSystemFactor.Text = "1";
			this.ToolTip1.SetToolTip(this.txtSystemFactor, "Foam factor");
			this.cmdInsert.BackColor = System.Drawing.SystemColors.Control;
			this.cmdInsert.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdInsert.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdInsert.Image = (System.Drawing.Image)resources.GetObject("cmdInsert.Image");
			point2 = (this.cmdInsert.Location = new System.Drawing.Point(32, 16));
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdInsert.Size = new System.Drawing.Size(17, 17));
			this.cmdInsert.TabIndex = 1;
			this.cmdInsert.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdInsert, "Insert copy in front of selected load");
			this.cmdInsert.UseVisualStyleBackColor = false;
			this.cmdDelete.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDelete.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdDelete.Location = new System.Drawing.Point(56, 16));
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdDelete.Size = new System.Drawing.Size(17, 17));
			this.cmdDelete.TabIndex = 2;
			this.cmdDelete.Text = "X";
			this.ToolTip1.SetToolTip(this.cmdDelete, "Delete load");
			this.cmdDelete.UseVisualStyleBackColor = false;
			this.cmdAdd.AllowDrop = true;
			this.cmdAdd.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAdd.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAdd.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAdd.Location = new System.Drawing.Point(8, 16));
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAdd.Size = new System.Drawing.Size(17, 17));
			this.cmdAdd.TabIndex = 0;
			this.cmdAdd.Text = "+";
			this.ToolTip1.SetToolTip(this.cmdAdd, "Add new load (copy selected)");
			this.cmdAdd.UseVisualStyleBackColor = false;
			this.Label25.AutoSize = true;
			this.Label25.BackColor = System.Drawing.SystemColors.Control;
			this.Label25.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label25.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label25.Location = new System.Drawing.Point(271, 8));
			this.Label25.Name = "Label25";
			this.Label25.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label25.Size = new System.Drawing.Size(43, 13));
			this.Label25.TabIndex = 13;
			this.Label25.Text = "DC bkp";
			this.Label25.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.ToolTip1.SetToolTip(this.Label25, "Downcomer backup");
			this.Label21.AutoSize = true;
			this.Label21.BackColor = System.Drawing.SystemColors.Control;
			this.Label21.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label21.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label21.Location = new System.Drawing.Point(231, 8));
			this.Label21.Name = "Label21";
			this.Label21.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label21.Size = new System.Drawing.Size(39, 13));
			this.Label21.TabIndex = 12;
			this.Label21.Text = "DC vel";
			this.Label21.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.ToolTip1.SetToolTip(this.Label21, "Downcomer velocity");
			this.Label18.AutoSize = true;
			this.Label18.BackColor = System.Drawing.SystemColors.Control;
			this.Label18.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label18.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label18.Location = new System.Drawing.Point(186, 8));
			this.Label18.Name = "Label18";
			this.Label18.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label18.Size = new System.Drawing.Size(42, 13));
			this.Label18.TabIndex = 9;
			this.Label18.Text = "dry     p";
			this.ToolTip1.SetToolTip(this.Label18, "Dry delta p");
			this.fraTray.BackColor = System.Drawing.SystemColors.Control;
			this.fraTray.Controls.Add(this.pnlCs);
			this.fraTray.Controls.Add(this.lblDcTypeValue);
			this.fraTray.Controls.Add(this.lblDcType);
			this.fraTray.Controls.Add(this.pnlNts);
			this.fraTray.Controls.Add(this.cmdTrayGeometryPopup);
			this.fraTray.Controls.Add(this.cmdTrayFluidPopup);
			this.fraTray.Controls.Add(this.cboGeomNames);
			this.fraTray.Controls.Add(this.cboFluidNames);
			this.fraTray.Controls.Add(this.lblHeight);
			this.fraTray.Controls.Add(this.lblNumberOfTrays);
			this.fraTray.Controls.Add(this.lblTraySpacing);
			this.fraTray.Controls.Add(this.lblNumberOfPasses);
			this.fraTray.Controls.Add(this.lblTrayType);
			this.fraTray.Controls.Add(this.lblDiameter);
			this.fraTray.Controls.Add(this.Label4);
			this.fraTray.Controls.Add(this.lblTraySpacingUnit);
			this.fraTray.Controls.Add(this.lblHeightUnit);
			this.fraTray.Controls.Add(this.lblDiameterUnit);
			this.fraTray.Controls.Add(this.Label28);
			this.fraTray.Controls.Add(this.lblTrayTypeCaption);
			this.fraTray.Controls.Add(this.Label41);
			this.fraTray.Controls.Add(this.lblNumberOfPassesCaption);
			this.fraTray.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraTray.Location = new System.Drawing.Point(51, -1));
			this.fraTray.Name = "fraTray";
			System.Windows.Forms.Padding padding2 = (this.fraTray.Padding = new System.Windows.Forms.Padding(0));
			this.fraTray.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraTray.Size = new System.Drawing.Size(718, 68));
			this.fraTray.TabIndex = 3;
			this.fraTray.TabStop = false;
			this.fraTray.Text = "Tray";
			this.pnlCs.Controls.Add(this.lblNumberOfCs);
			this.pnlCs.Controls.Add(this.lblNumberOfCsLabel);
			point2 = (this.pnlCs.Location = new System.Drawing.Point(421, 13));
			this.pnlCs.Name = "pnlCs";
			size2 = (this.pnlCs.Size = new System.Drawing.Size(34, 40));
			this.pnlCs.TabIndex = 50;
			this.pnlCs.Visible = false;
			this.lblNumberOfCs.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNumberOfCs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNumberOfCs.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfCs.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNumberOfCs.Location = new System.Drawing.Point(0, 21));
			this.lblNumberOfCs.Name = "lblNumberOfCs";
			this.lblNumberOfCs.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfCs.Size = new System.Drawing.Size(33, 17));
			this.lblNumberOfCs.TabIndex = 13;
			this.lblNumberOfCs.Text = "0";
			this.lblNumberOfCsLabel.AutoSize = true;
			this.lblNumberOfCsLabel.BackColor = System.Drawing.SystemColors.Control;
			this.lblNumberOfCsLabel.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfCsLabel.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNumberOfCsLabel.Location = new System.Drawing.Point(0, 3));
			this.lblNumberOfCsLabel.Name = "lblNumberOfCsLabel";
			this.lblNumberOfCsLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfCsLabel.Size = new System.Drawing.Size(31, 13));
			this.lblNumberOfCsLabel.TabIndex = 12;
			this.lblNumberOfCsLabel.Text = "# CS";
			this.lblDcTypeValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDcTypeValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDcTypeValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcTypeValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDcTypeValue.Location = new System.Drawing.Point(364, 42));
			this.lblDcTypeValue.Name = "lblDcTypeValue";
			this.lblDcTypeValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcTypeValue.Size = new System.Drawing.Size(51, 17));
			this.lblDcTypeValue.TabIndex = 25;
			this.lblDcType.AutoSize = true;
			this.lblDcType.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcType.Location = new System.Drawing.Point(364, 24));
			this.lblDcType.Name = "lblDcType";
			this.lblDcType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcType.Size = new System.Drawing.Size(49, 13));
			this.lblDcType.TabIndex = 24;
			this.lblDcType.Text = "DC Type";
			this.pnlNts.Controls.Add(this.lblEfficency);
			this.pnlNts.Controls.Add(this.lblNTSRequired);
			this.pnlNts.Controls.Add(this.Label27);
			this.pnlNts.Controls.Add(this.lblEfficencyUnit);
			this.pnlNts.Controls.Add(this.Label26);
			point2 = (this.pnlNts.Location = new System.Drawing.Point(606, 13));
			this.pnlNts.Name = "pnlNts";
			size2 = (this.pnlNts.Size = new System.Drawing.Size(107, 52));
			this.pnlNts.TabIndex = 23;
			this.lblEfficency.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblEfficency.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblEfficency.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEfficency.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblEfficency.Location = new System.Drawing.Point(54, 29));
			this.lblEfficency.Name = "lblEfficency";
			this.lblEfficency.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEfficency.Size = new System.Drawing.Size(51, 17));
			this.lblEfficency.TabIndex = 22;
			this.lblEfficency.Text = "0";
			this.lblNTSRequired.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNTSRequired.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNTSRequired.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTSRequired.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTSRequired.Location = new System.Drawing.Point(2, 29));
			this.lblNTSRequired.Name = "lblNTSRequired";
			this.lblNTSRequired.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTSRequired.Size = new System.Drawing.Size(51, 17));
			this.lblNTSRequired.TabIndex = 19;
			this.lblNTSRequired.Text = "0";
			this.Label27.AutoSize = true;
			this.Label27.BackColor = System.Drawing.SystemColors.Control;
			this.Label27.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label27.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label27.Location = new System.Drawing.Point(2, 11));
			this.Label27.Name = "Label27";
			this.Label27.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label27.Size = new System.Drawing.Size(45, 13));
			this.Label27.TabIndex = 18;
			this.Label27.Text = "required";
			this.Label27.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblEfficencyUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblEfficencyUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEfficencyUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblEfficencyUnit.Location = new System.Drawing.Point(53, 11));
			this.lblEfficencyUnit.Name = "lblEfficencyUnit";
			this.lblEfficencyUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEfficencyUnit.Size = new System.Drawing.Size(49, 17));
			this.lblEfficencyUnit.TabIndex = 21;
			this.lblEfficencyUnit.Text = "Effic. [...]";
			this.Label26.AutoSize = true;
			this.Label26.BackColor = System.Drawing.SystemColors.Control;
			this.Label26.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label26.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label26.Location = new System.Drawing.Point(18, -2));
			this.Label26.Name = "Label26";
			this.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label26.Size = new System.Drawing.Size(29, 13));
			this.Label26.TabIndex = 20;
			this.Label26.Text = "NTS";
			this.cmdTrayGeometryPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdTrayGeometryPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdTrayGeometryPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdTrayGeometryPopup.Location = new System.Drawing.Point(265, 18));
			this.cmdTrayGeometryPopup.Name = "cmdTrayGeometryPopup";
			this.cmdTrayGeometryPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdTrayGeometryPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdTrayGeometryPopup.TabIndex = 7;
			this.cmdTrayGeometryPopup.Text = "->";
			this.cmdTrayGeometryPopup.UseVisualStyleBackColor = false;
			this.cmdTrayFluidPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdTrayFluidPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdTrayFluidPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdTrayFluidPopup.Location = new System.Drawing.Point(153, 18));
			this.cmdTrayFluidPopup.Name = "cmdTrayFluidPopup";
			this.cmdTrayFluidPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdTrayFluidPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdTrayFluidPopup.TabIndex = 4;
			this.cmdTrayFluidPopup.Text = "->";
			this.cmdTrayFluidPopup.UseVisualStyleBackColor = false;
			this.cboGeomNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboGeomNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboGeomNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGeomNames.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboGeomNames.Location = new System.Drawing.Point(184, 40));
			this.cboGeomNames.Name = "cboGeomNames";
			this.cboGeomNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboGeomNames.Size = new System.Drawing.Size(105, 21));
			this.cboGeomNames.Sorted = true;
			this.cboGeomNames.TabIndex = 6;
			this.cboFluidNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboFluidNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFluidNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFluidNames.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFluidNames.Location = new System.Drawing.Point(64, 40));
			this.cboFluidNames.Name = "cboFluidNames";
			this.cboFluidNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFluidNames.Size = new System.Drawing.Size(113, 21));
			this.cboFluidNames.Sorted = true;
			this.cboFluidNames.TabIndex = 3;
			this.lblHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(554, 42));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(51, 17));
			this.lblHeight.TabIndex = 17;
			this.lblHeight.Text = "0";
			this.lblNumberOfTrays.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNumberOfTrays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNumberOfTrays.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfTrays.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNumberOfTrays.Location = new System.Drawing.Point(502, 42));
			this.lblNumberOfTrays.Name = "lblNumberOfTrays";
			this.lblNumberOfTrays.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfTrays.Size = new System.Drawing.Size(51, 17));
			this.lblNumberOfTrays.TabIndex = 15;
			this.lblNumberOfTrays.Text = "10";
			this.lblTraySpacing.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblTraySpacing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTraySpacing.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTraySpacing.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblTraySpacing.Location = new System.Drawing.Point(450, 42));
			this.lblTraySpacing.Name = "lblTraySpacing";
			this.lblTraySpacing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTraySpacing.Size = new System.Drawing.Size(51, 17));
			this.lblTraySpacing.TabIndex = 13;
			this.lblTraySpacing.Text = "0";
			this.lblNumberOfPasses.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblNumberOfPasses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNumberOfPasses.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfPasses.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNumberOfPasses.Location = new System.Drawing.Point(416, 42));
			this.lblNumberOfPasses.Name = "lblNumberOfPasses";
			this.lblNumberOfPasses.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfPasses.Size = new System.Drawing.Size(33, 17));
			this.lblNumberOfPasses.TabIndex = 11;
			this.lblNumberOfPasses.Text = "0";
			this.lblTrayType.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblTrayType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTrayType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTrayType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblTrayType.Location = new System.Drawing.Point(296, 42));
			this.lblTrayType.Name = "lblTrayType";
			this.lblTrayType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTrayType.Size = new System.Drawing.Size(67, 17));
			this.lblTrayType.TabIndex = 9;
			this.lblDiameter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDiameter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDiameter.Location = new System.Drawing.Point(8, 42));
			this.lblDiameter.Name = "lblDiameter";
			this.lblDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameter.Size = new System.Drawing.Size(51, 17));
			this.lblDiameter.TabIndex = 1;
			this.lblDiameter.Text = "0";
			this.Label4.BackColor = System.Drawing.SystemColors.Control;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label4.Location = new System.Drawing.Point(64, 24));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(73, 17));
			this.Label4.TabIndex = 2;
			this.Label4.Text = "Fluid Data";
			this.lblTraySpacingUnit.AutoSize = true;
			this.lblTraySpacingUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblTraySpacingUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTraySpacingUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblTraySpacingUnit.Location = new System.Drawing.Point(448, 24));
			this.lblTraySpacingUnit.Name = "lblTraySpacingUnit";
			this.lblTraySpacingUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTraySpacingUnit.Size = new System.Drawing.Size(53, 13));
			this.lblTraySpacingUnit.TabIndex = 12;
			this.lblTraySpacingUnit.Text = "Spac. [...]";
			this.lblHeightUnit.AutoSize = true;
			this.lblHeightUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeightUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeightUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeightUnit.Location = new System.Drawing.Point(551, 24));
			this.lblHeightUnit.Name = "lblHeightUnit";
			this.lblHeightUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeightUnit.Size = new System.Drawing.Size(56, 13));
			this.lblHeightUnit.TabIndex = 16;
			this.lblHeightUnit.Text = "Height [...]";
			this.lblDiameterUnit.AutoSize = true;
			this.lblDiameterUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDiameterUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameterUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDiameterUnit.Location = new System.Drawing.Point(9, 24));
			this.lblDiameterUnit.Name = "lblDiameterUnit";
			this.lblDiameterUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameterUnit.Size = new System.Drawing.Size(49, 13));
			this.lblDiameterUnit.TabIndex = 0;
			this.lblDiameterUnit.Text = "Diam [...]";
			this.Label28.AutoSize = true;
			this.Label28.BackColor = System.Drawing.SystemColors.Control;
			this.Label28.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label28.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label28.Location = new System.Drawing.Point(184, 24));
			this.Label28.Name = "Label28";
			this.Label28.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label28.Size = new System.Drawing.Size(64, 13));
			this.Label28.TabIndex = 5;
			this.Label28.Text = "Tray Design";
			this.lblTrayTypeCaption.AutoSize = true;
			this.lblTrayTypeCaption.BackColor = System.Drawing.SystemColors.Control;
			this.lblTrayTypeCaption.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTrayTypeCaption.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTrayTypeCaption.Location = new System.Drawing.Point(296, 24));
			this.lblTrayTypeCaption.Name = "lblTrayTypeCaption";
			this.lblTrayTypeCaption.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTrayTypeCaption.Size = new System.Drawing.Size(55, 13));
			this.lblTrayTypeCaption.TabIndex = 8;
			this.lblTrayTypeCaption.Text = "Tray Type";
			this.Label41.AutoSize = true;
			this.Label41.BackColor = System.Drawing.SystemColors.Control;
			this.Label41.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label41.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label41.Location = new System.Drawing.Point(508, 24));
			this.Label41.Name = "Label41";
			this.Label41.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label41.Size = new System.Drawing.Size(43, 13));
			this.Label41.TabIndex = 14;
			this.Label41.Text = "# Trays";
			this.lblNumberOfPassesCaption.AutoSize = true;
			this.lblNumberOfPassesCaption.BackColor = System.Drawing.SystemColors.Control;
			this.lblNumberOfPassesCaption.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfPassesCaption.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNumberOfPassesCaption.Location = new System.Drawing.Point(413, 24));
			this.lblNumberOfPassesCaption.Name = "lblNumberOfPassesCaption";
			this.lblNumberOfPassesCaption.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfPassesCaption.Size = new System.Drawing.Size(38, 13));
			this.lblNumberOfPassesCaption.TabIndex = 10;
			this.lblNumberOfPassesCaption.Text = "# Pas.";
			this.cmdGeomDetails.BackColor = System.Drawing.SystemColors.Control;
			this.cmdGeomDetails.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdGeomDetails.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdGeomDetails.Location = new System.Drawing.Point(682, 213));
			this.cmdGeomDetails.Name = "cmdGeomDetails";
			this.cmdGeomDetails.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdGeomDetails.Size = new System.Drawing.Size(86, 21));
			this.cmdGeomDetails.TabIndex = 8;
			this.cmdGeomDetails.Text = "Geom. Details";
			this.cmdGeomDetails.UseVisualStyleBackColor = false;
			this.chkSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSupply.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkSupply.Location = new System.Drawing.Point(580, 213));
			this.chkSupply.Name = "chkSupply";
			this.chkSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSupply.Size = new System.Drawing.Size(60, 21));
			this.chkSupply.TabIndex = 7;
			this.chkSupply.Text = "Supply";
			this.chkSupply.UseVisualStyleBackColor = false;
			this.txtSectionRemark.AcceptsReturn = true;
			this.txtSectionRemark.BackColor = System.Drawing.SystemColors.Window;
			this.txtSectionRemark.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSectionRemark.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSectionRemark.Location = new System.Drawing.Point(51, 213));
			this.txtSectionRemark.MaxLength = 50;
			this.txtSectionRemark.Name = "txtSectionRemark";
			this.txtSectionRemark.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSectionRemark.Size = new System.Drawing.Size(390, 20));
			this.txtSectionRemark.TabIndex = 2;
			this.fraFlows.BackColor = System.Drawing.SystemColors.Control;
			this.fraFlows.Controls.Add(this.cmdInsert);
			this.fraFlows.Controls.Add(this.cmdDelete);
			this.fraFlows.Controls.Add(this.cmdAdd);
			this.fraFlows.Controls.Add(this.Frame2);
			this.fraFlows.Controls.Add(this.lblRhoLIco);
			this.fraFlows.Controls.Add(this.lblRhoUnit);
			this.fraFlows.Controls.Add(this.lblSigmaUnit);
			this.fraFlows.Controls.Add(this.lblVisG);
			this.fraFlows.Controls.Add(this.lblVisGIco);
			this.fraFlows.Controls.Add(this.lblVisLIco);
			this.fraFlows.Controls.Add(this.lblVisL);
			this.fraFlows.Controls.Add(this.lblRhoGIco);
			this.fraFlows.Controls.Add(this.lblRhoG);
			this.fraFlows.Controls.Add(this.LabelL);
			this.fraFlows.Controls.Add(this.Label23);
			this.fraFlows.Controls.Add(this.Label15);
			this.fraFlows.Controls.Add(this.Label7);
			this.fraFlows.Controls.Add(this.lblFlowUnit);
			this.fraFlows.Controls.Add(this.lblEtaUnit);
			this.fraFlows.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFlows.Location = new System.Drawing.Point(51, 72));
			this.fraFlows.Name = "fraFlows";
			padding2 = (this.fraFlows.Padding = new System.Windows.Forms.Padding(0));
			this.fraFlows.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFlows.Size = new System.Drawing.Size(436, 41));
			this.fraFlows.TabIndex = 4;
			this.fraFlows.TabStop = false;
			this.fraFlows.Text = "Flows";
			this.Frame2.BackColor = System.Drawing.SystemColors.Control;
			this.Frame2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame2.Location = new System.Drawing.Point(2, 35));
			this.Frame2.Name = "Frame2";
			this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame2.Size = new System.Drawing.Size(433, 9));
			this.Frame2.TabIndex = 0;
			this.lblRhoLIco.AutoSize = true;
			this.lblRhoLIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoLIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoLIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblRhoLIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoLIco.Location = new System.Drawing.Point(272, 8));
			this.lblRhoLIco.Name = "lblRhoLIco";
			this.lblRhoLIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoLIco.Size = new System.Drawing.Size(15, 13));
			this.lblRhoLIco.TabIndex = 9;
			this.lblRhoLIco.Text = "r";
			this.lblRhoUnit.AutoSize = true;
			this.lblRhoUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoUnit.Location = new System.Drawing.Point(230, 22));
			this.lblRhoUnit.Name = "lblRhoUnit";
			this.lblRhoUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoUnit.Size = new System.Drawing.Size(50, 13));
			this.lblRhoUnit.TabIndex = 8;
			this.lblRhoUnit.Text = "[kg/m^3]";
			this.lblSigmaUnit.AutoSize = true;
			this.lblSigmaUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblSigmaUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSigmaUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSigmaUnit.Location = new System.Drawing.Point(304, 22));
			this.lblSigmaUnit.Name = "lblSigmaUnit";
			this.lblSigmaUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSigmaUnit.Size = new System.Drawing.Size(42, 13));
			this.lblSigmaUnit.TabIndex = 11;
			this.lblSigmaUnit.Text = "[mN/m]";
			this.lblSigmaUnit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblVisG.AutoSize = true;
			this.lblVisG.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisG.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisG.Location = new System.Drawing.Point(409, 8));
			this.lblVisG.Name = "lblVisG";
			this.lblVisG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisG.Size = new System.Drawing.Size(15, 13));
			this.lblVisG.TabIndex = 17;
			this.lblVisG.Text = "G";
			this.lblVisGIco.AutoSize = true;
			this.lblVisGIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisGIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisGIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblVisGIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisGIco.Location = new System.Drawing.Point(400, 8));
			this.lblVisGIco.Name = "lblVisGIco";
			this.lblVisGIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisGIco.Size = new System.Drawing.Size(15, 13));
			this.lblVisGIco.TabIndex = 18;
			this.lblVisGIco.Text = "h";
			this.lblVisLIco.AutoSize = true;
			this.lblVisLIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisLIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisLIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblVisLIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisLIco.Location = new System.Drawing.Point(361, 8));
			this.lblVisLIco.Name = "lblVisLIco";
			this.lblVisLIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisLIco.Size = new System.Drawing.Size(15, 13));
			this.lblVisLIco.TabIndex = 13;
			this.lblVisLIco.Text = "h";
			this.lblVisL.AutoSize = true;
			this.lblVisL.BackColor = System.Drawing.SystemColors.Control;
			this.lblVisL.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblVisL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblVisL.Location = new System.Drawing.Point(372, 8));
			this.lblVisL.Name = "lblVisL";
			this.lblVisL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblVisL.Size = new System.Drawing.Size(13, 13));
			this.lblVisL.TabIndex = 14;
			this.lblVisL.Text = "L";
			this.lblRhoGIco.AutoSize = true;
			this.lblRhoGIco.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoGIco.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoGIco.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.lblRhoGIco.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoGIco.Location = new System.Drawing.Point(218, 8));
			this.lblRhoGIco.Name = "lblRhoGIco";
			this.lblRhoGIco.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoGIco.Size = new System.Drawing.Size(15, 13));
			this.lblRhoGIco.TabIndex = 6;
			this.lblRhoGIco.Text = "r";
			this.lblRhoG.AutoSize = true;
			this.lblRhoG.BackColor = System.Drawing.SystemColors.Control;
			this.lblRhoG.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRhoG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRhoG.Location = new System.Drawing.Point(229, 8));
			this.lblRhoG.Name = "lblRhoG";
			this.lblRhoG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRhoG.Size = new System.Drawing.Size(15, 13));
			this.lblRhoG.TabIndex = 7;
			this.lblRhoG.Text = "G";
			this.LabelL.AutoSize = true;
			this.LabelL.BackColor = System.Drawing.SystemColors.Control;
			this.LabelL.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelL.Location = new System.Drawing.Point(283, 8));
			this.LabelL.Name = "LabelL";
			this.LabelL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelL.Size = new System.Drawing.Size(13, 13));
			this.LabelL.TabIndex = 10;
			this.LabelL.Text = "L";
			this.Label23.AutoSize = true;
			this.Label23.BackColor = System.Drawing.SystemColors.Control;
			this.Label23.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label23.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label23.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label23.Location = new System.Drawing.Point(321, 8));
			this.Label23.Name = "Label23";
			this.Label23.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label23.Size = new System.Drawing.Size(14, 13));
			this.Label23.TabIndex = 12;
			this.Label23.Text = "s";
			this.Label15.AutoSize = true;
			this.Label15.BackColor = System.Drawing.SystemColors.Control;
			this.Label15.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label15.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label15.Location = new System.Drawing.Point(161, 8));
			this.Label15.Name = "Label15";
			this.Label15.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label15.Size = new System.Drawing.Size(13, 13));
			this.Label15.TabIndex = 5;
			this.Label15.Text = "L";
			this.Label7.AutoSize = true;
			this.Label7.BackColor = System.Drawing.SystemColors.Control;
			this.Label7.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label7.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label7.Location = new System.Drawing.Point(92, 8));
			this.Label7.Name = "Label7";
			this.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label7.Size = new System.Drawing.Size(15, 13));
			this.Label7.TabIndex = 3;
			this.Label7.Text = "G";
			this.lblFlowUnit.AutoSize = true;
			this.lblFlowUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlowUnit.Location = new System.Drawing.Point(113, 22));
			this.lblFlowUnit.Name = "lblFlowUnit";
			this.lblFlowUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowUnit.Size = new System.Drawing.Size(36, 13));
			this.lblFlowUnit.TabIndex = 4;
			this.lblFlowUnit.Text = "[kg/h]";
			this.lblEtaUnit.AutoSize = true;
			this.lblEtaUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblEtaUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEtaUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblEtaUnit.Location = new System.Drawing.Point(376, 22));
			this.lblEtaUnit.Name = "lblEtaUnit";
			this.lblEtaUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEtaUnit.Size = new System.Drawing.Size(26, 13));
			this.lblEtaUnit.TabIndex = 15;
			this.lblEtaUnit.Text = "[cP]";
			this.fraResults.BackColor = System.Drawing.SystemColors.Control;
			this.fraResults.Controls.Add(this.Frame5);
			this.fraResults.Controls.Add(this.lblDCBackupUnit);
			this.fraResults.Controls.Add(this.lblDCVelocityUnit);
			this.fraResults.Controls.Add(this.lblDryDropUnit);
			this.fraResults.Controls.Add(this.lblPressureDropUnit);
			this.fraResults.Controls.Add(this.Label25);
			this.fraResults.Controls.Add(this.Label21);
			this.fraResults.Controls.Add(this.Label20);
			this.fraResults.Controls.Add(this.Label18);
			this.fraResults.Controls.Add(this.Label32);
			this.fraResults.Controls.Add(this.lblFloodUnit);
			this.fraResults.Controls.Add(this.lblDeltaPProTray);
			this.fraResults.Controls.Add(this.Label12);
			this.fraResults.Controls.Add(this.lblDeltaP);
			this.fraResults.Controls.Add(this.lblGPM1_1);
			this.fraResults.Controls.Add(this.lblWeirLoadingUnit);
			this.fraResults.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraResults.Location = new System.Drawing.Point(441, 72));
			this.fraResults.Name = "fraResults";
			padding2 = (this.fraResults.Padding = new System.Windows.Forms.Padding(0));
			this.fraResults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraResults.Size = new System.Drawing.Size(328, 41));
			this.fraResults.TabIndex = 11;
			this.fraResults.TabStop = false;
			this.Frame5.BackColor = System.Drawing.SystemColors.Control;
			this.Frame5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Frame5.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame5.Location = new System.Drawing.Point(2, 35));
			this.Frame5.Name = "Frame5";
			this.Frame5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame5.Size = new System.Drawing.Size(324, 9));
			this.Frame5.TabIndex = 0;
			this.lblDCBackupUnit.AutoSize = true;
			this.lblDCBackupUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCBackupUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCBackupUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDCBackupUnit.Location = new System.Drawing.Point(272, 22));
			this.lblDCBackupUnit.Name = "lblDCBackupUnit";
			this.lblDCBackupUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCBackupUnit.Size = new System.Drawing.Size(21, 13));
			this.lblDCBackupUnit.TabIndex = 14;
			this.lblDCBackupUnit.Text = "[%]";
			this.lblDCVelocityUnit.AutoSize = true;
			this.lblDCVelocityUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCVelocityUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCVelocityUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDCVelocityUnit.Location = new System.Drawing.Point(226, 22));
			this.lblDCVelocityUnit.Name = "lblDCVelocityUnit";
			this.lblDCVelocityUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCVelocityUnit.Size = new System.Drawing.Size(41, 13));
			this.lblDCVelocityUnit.TabIndex = 11;
			this.lblDCVelocityUnit.Text = "[ft/sec]";
			this.lblDryDropUnit.AutoSize = true;
			this.lblDryDropUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblDryDropUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDryDropUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDryDropUnit.Location = new System.Drawing.Point(176, 22));
			this.lblDryDropUnit.Name = "lblDryDropUnit";
			this.lblDryDropUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDryDropUnit.Size = new System.Drawing.Size(46, 13));
			this.lblDryDropUnit.TabIndex = 8;
			this.lblDryDropUnit.Text = "[in H2O]";
			this.lblDryDropUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblPressureDropUnit.AutoSize = true;
			this.lblPressureDropUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblPressureDropUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDropUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDropUnit.Location = new System.Drawing.Point(136, 22));
			this.lblPressureDropUnit.Name = "lblPressureDropUnit";
			this.lblPressureDropUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDropUnit.Size = new System.Drawing.Size(36, 13));
			this.lblPressureDropUnit.TabIndex = 6;
			this.lblPressureDropUnit.Text = "[mbar]";
			this.Label20.AutoSize = true;
			this.Label20.BackColor = System.Drawing.SystemColors.Control;
			this.Label20.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label20.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label20.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label20.Location = new System.Drawing.Point(204, 8));
			this.Label20.Name = "Label20";
			this.Label20.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label20.Size = new System.Drawing.Size(15, 13));
			this.Label20.TabIndex = 10;
			this.Label20.Text = "D";
			this.Label32.AutoSize = true;
			this.Label32.BackColor = System.Drawing.SystemColors.Control;
			this.Label32.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label32.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label32.Location = new System.Drawing.Point(49, 8));
			this.Label32.Name = "Label32";
			this.Label32.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label32.Size = new System.Drawing.Size(35, 13));
			this.Label32.TabIndex = 1;
			this.Label32.Text = "Jet Fl.";
			this.lblFloodUnit.AutoSize = true;
			this.lblFloodUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblFloodUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFloodUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFloodUnit.Location = new System.Drawing.Point(48, 22));
			this.lblFloodUnit.Name = "lblFloodUnit";
			this.lblFloodUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFloodUnit.Size = new System.Drawing.Size(21, 13));
			this.lblFloodUnit.TabIndex = 2;
			this.lblFloodUnit.Text = "[%]";
			this.lblDeltaPProTray.AutoSize = true;
			this.lblDeltaPProTray.BackColor = System.Drawing.SystemColors.Control;
			this.lblDeltaPProTray.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDeltaPProTray.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDeltaPProTray.Location = new System.Drawing.Point(159, 8));
			padding2 = (this.lblDeltaPProTray.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0));
			this.lblDeltaPProTray.Name = "lblDeltaPProTray";
			this.lblDeltaPProTray.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDeltaPProTray.Size = new System.Drawing.Size(28, 13));
			this.lblDeltaPProTray.TabIndex = 7;
			this.lblDeltaPProTray.Text = "Tray";
			this.Label12.AutoSize = true;
			this.Label12.BackColor = System.Drawing.SystemColors.Control;
			this.Label12.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label12.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.Label12.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label12.Location = new System.Drawing.Point(135, 8));
			this.Label12.Name = "Label12";
			this.Label12.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label12.Size = new System.Drawing.Size(15, 13));
			this.Label12.TabIndex = 5;
			this.Label12.Text = "D";
			this.lblDeltaP.AutoSize = true;
			this.lblDeltaP.BackColor = System.Drawing.SystemColors.Control;
			this.lblDeltaP.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDeltaP.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDeltaP.Location = new System.Drawing.Point(146, 8));
			this.lblDeltaP.Name = "lblDeltaP";
			this.lblDeltaP.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDeltaP.Size = new System.Drawing.Size(18, 13));
			this.lblDeltaP.TabIndex = 14;
			this.lblDeltaP.Text = "p/";
			this.lblGPM1_1.AutoSize = true;
			this.lblGPM1_1.BackColor = System.Drawing.SystemColors.Control;
			this.lblGPM1_1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGPM1_1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblGPM1_1.Location = new System.Drawing.Point(83, 8));
			this.lblGPM1_1.Name = "lblGPM1_1";
			this.lblGPM1_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGPM1_1.Size = new System.Drawing.Size(55, 13));
			this.lblGPM1_1.TabIndex = 3;
			this.lblGPM1_1.Tag = "GPM1";
			this.lblGPM1_1.Text = "Weir load.";
			this.lblWeirLoadingUnit.AutoSize = true;
			this.lblWeirLoadingUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeirLoadingUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeirLoadingUnit.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeirLoadingUnit.Location = new System.Drawing.Point(85, 22));
			this.lblWeirLoadingUnit.Name = "lblWeirLoadingUnit";
			this.lblWeirLoadingUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeirLoadingUnit.Size = new System.Drawing.Size(46, 13));
			this.lblWeirLoadingUnit.TabIndex = 4;
			this.lblWeirLoadingUnit.Text = "[gpm/in]";
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.Controls.Add(this.ctlFluidElementList);
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(51, 107));
			this.Frame1.Name = "Frame1";
			padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(718, 102));
			this.Frame1.TabIndex = 49;
			this.Frame1.TabStop = false;
			this.ctlFluidElementList.BackColor = System.Drawing.SystemColors.Control;
			point2 = (this.ctlFluidElementList.Location = new System.Drawing.Point(1, 6));
			this.ctlFluidElementList.Name = "ctlFluidElementList";
			size2 = (this.ctlFluidElementList.Size = new System.Drawing.Size(712, 94));
			this.ctlFluidElementList.TabIndex = 0;
			this.SystemFactor_label.AutoSize = true;
			this.SystemFactor_label.BackColor = System.Drawing.SystemColors.Control;
			this.SystemFactor_label.Cursor = System.Windows.Forms.Cursors.Default;
			this.SystemFactor_label.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.SystemFactor_label.Location = new System.Drawing.Point(451, 217));
			this.SystemFactor_label.Name = "SystemFactor_label";
			this.SystemFactor_label.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.SystemFactor_label.Size = new System.Drawing.Size(71, 13));
			this.SystemFactor_label.TabIndex = 5;
			this.SystemFactor_label.Text = "System factor";
			this.Label2.AutoSize = true;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label2.Location = new System.Drawing.Point(18, 217));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(28, 13));
			this.Label2.TabIndex = 10;
			this.Label2.Text = "Text";
			this.txtSection.BackColor = System.Drawing.SystemColors.Control;
			this.txtSection.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.txtSection.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSection.Location = new System.Drawing.Point(2, 20));
			this.txtSection.Name = "txtSection";
			this.txtSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSection.Size = new System.Drawing.Size(31, 15));
			this.txtSection.TabIndex = 1;
			this.txtSection.Text = "1";
			this.txtSection.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblSection.BackColor = System.Drawing.SystemColors.Control;
			this.lblSection.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblSection.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSection.Location = new System.Drawing.Point(2, 5));
			this.lblSection.Name = "lblSection";
			this.lblSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSection.Size = new System.Drawing.Size(31, 15));
			this.lblSection.TabIndex = 0;
			this.lblSection.Text = "Sec.";
			this.lblSection.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			point2 = (this.MainMenu1.Location = new System.Drawing.Point(0, 0));
			this.MainMenu1.Name = "MainMenu1";
			size2 = (this.MainMenu1.Size = new System.Drawing.Size(200, 24));
			this.MainMenu1.TabIndex = 0;
			this.mnuGeometryPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuGeomertyPopupNew, this.mnuGeometryPopupRename });
			this.mnuGeometryPopup.Name = "mnuGeometryPopup";
			size2 = (this.mnuGeometryPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuGeometryPopup.Text = "GeometryPopup";
			this.mnuGeomertyPopupNew.Name = "mnuGeomertyPopupNew";
			size2 = (this.mnuGeomertyPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuGeomertyPopupNew.Text = "&New (copy)";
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
			this.Controls.Add(this.cmdSwitch);
			this.Controls.Add(this.fraTray);
			this.Controls.Add(this.chkSupply);
			this.Controls.Add(this.txtSystemFactor);
			this.Controls.Add(this.cmdGeomDetails);
			this.Controls.Add(this.txtSectionRemark);
			this.Controls.Add(this.fraFlows);
			this.Controls.Add(this.fraResults);
			this.Controls.Add(this.Frame1);
			this.Controls.Add(this.SystemFactor_label);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.lblSection);
			this.Controls.Add(this.txtSection);
			this.Name = "SulcolTray";
			size2 = (this.Size = new System.Drawing.Size(775, 246));
			this.fraTray.ResumeLayout(false);
			this.fraTray.PerformLayout();
			this.pnlCs.ResumeLayout(false);
			this.pnlCs.PerformLayout();
			this.pnlNts.ResumeLayout(false);
			this.pnlNts.PerformLayout();
			this.fraFlows.ResumeLayout(false);
			this.fraFlows.PerformLayout();
			this.fraResults.ResumeLayout(false);
			this.fraResults.PerformLayout();
			this.Frame1.ResumeLayout(false);
			this.mnuGeometryPopup.ResumeLayout(false);
			this.mnuFluidPopup.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public SulcolTray()
		{
			base.Disposed += SulcolTray_Disposed;
			base.Enter += SulcolTray_Enter;
			base.Leave += SulcolTray_Leave;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			UserControl_Initialize();
			mNoNts = mdlSulcolGlobals.gProject.Info.NoNTS_HETP;
			HandleNtsVisibility();
			mInitializing = false;
		}

		private void InitCompoment()
		{
			mSupply = new CBoolGuiValue();
			mSupply.Init(mSection.IsSupply).ConnectCheckBox(chkSupply);
			InitGeometryGuiValues();
			mSectionRemarkGui = new CStringGuiValue();
			mSectionRemarkGui.Init(mSection.sectionRemark, mErrorHandler).ConnectTextBox(txtSectionRemark);
			mFlowUnitGui = new CGUIValue();
			mFlowUnitGui.Init(ValueFactory.CreateLoadValue(), mErrorHandler).ConnectUnitTypeLabel(lblFlowUnit);
			mRhoUnitGui = new CGUIValue();
			mRhoUnitGui.Init(ValueFactory.CreateDensityValue(), mErrorHandler).ConnectUnitTypeLabel(lblRhoUnit);
			mSigmaUnitGui = new CGUIValue();
			mSigmaUnitGui.Init(ValueFactory.CreateTensionValue(), mErrorHandler).ConnectUnitTypeLabel(lblSigmaUnit);
			mEtaUnitGui = new CGUIValue();
			mEtaUnitGui.Init(ValueFactory.CreateViscosityValue(), mErrorHandler).ConnectUnitTypeLabel(lblEtaUnit);
			mFloodUnitGui = new CGUIValue();
			mFloodUnitGui.Init(ValueFactory.CreatePercentValue(), mErrorHandler).ConnectUnitTypeLabel(lblFloodUnit);
			mWeirLoadingUnitGui = new CGUIValue();
			mWeirLoadingUnitGui.Init(ValueFactory.CreateLoadingValue(), mErrorHandler).ConnectUnitTypeLabel(lblWeirLoadingUnit);
			mPressureDropUnitGui = new CGUIValue();
			mPressureDropUnitGui.Init(ValueFactory.CreatePressureValue(), mErrorHandler).ConnectUnitTypeLabel(lblPressureDropUnit);
			mDryDropUnitGui = new CGUIValue();
			InitDryDrop();
			mDCVelocityUnitGui = new CGUIValue();
			mDCVelocityUnitGui.Init(ValueFactory.CreateVelocityValue(), mErrorHandler).ConnectUnitTypeLabel(lblDCVelocityUnit);
			mDCFrothBackupUnitGui = new CGUIValue();
			mDCFrothBackupUnitGui.Init(ValueFactory.CreatePercentValue(), mErrorHandler).ConnectUnitTypeLabel(lblDCBackupUnit);
			mSystemFactorGui = new CGUIValue();
			mSystemFactorGui.Init(mSection.fluidData.Systemfactor, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSystemFactor, txtSystemFactor_Leave);
			ctlFluidElementList.BorderStyle = BorderStyle.None;
			AddFluidElementControls();
		}

		private void InitDryDrop()
		{
			if (Operators.CompareString(mDryDropUnitProperty.Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
			{
				mDryDropUnitGui.Init(ValueFactory.CreateDryDropValue(), mErrorHandler).ConnectUnitTypeLabel(lblDryDropUnit);
			}
			else
			{
				mDryDropUnitGui.Init(ValueFactory.CreateDryDropHotLiquidValue(), mErrorHandler).ConnectUnitTypeLabel(lblDryDropUnit);
			}
		}

		private void InitGeometryGuiValues()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			mDiameterGui = new CGUIValue();
			mDiameterGui.Init(trayGeometryData.Diameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDiameter).ConnectUnitTypeLabel(lblDiameterUnit);
			mTrayTypeGui = new CStringGuiValue();
			mTrayTypeGui.Init(trayGeometryData.TrayType, mErrorHandler).ConnectLabel(lblTrayType);
			mDcTypeGui = new CStringGuiValue();
			mDcTypeGui.Init(trayGeometryData.DowncomerType, mErrorHandler).ConnectLabel(lblDcTypeValue);
			mNumberOfPassesGui = new CIntegerGuiValue();
			mNumberOfPassesGui.Init(trayGeometryData.NumberOfPasses, mErrorHandler, aUseItemDataAsValue: true).ConnectLabel(lblNumberOfPasses);
			mNumberOfCsGui = new CIntegerGuiValue();
			mNumberOfCsGui.Init(trayGeometryData.CalmingSection.NumberOfCalmingSections, mErrorHandler, aUseItemDataAsValue: true).ConnectLabel(lblNumberOfCs);
			mNumberOfTraysGui = new CGUIValue();
			mNumberOfTraysGui.Init(trayGeometryData.NumberOfTrays, mErrorHandler, CGUIValue.eValueType.vtInteger).ConnectLabel(lblNumberOfTrays);
			mTraySpacingGui = new CGUIValue();
			mTraySpacingGui.Init(trayGeometryData.TraySpacing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblTraySpacing).ConnectUnitTypeLabel(lblTraySpacingUnit);
			mHeightGui = new CGUIValue();
			mHeightGui.Init(mSection.height, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblHeight).ConnectUnitTypeLabel(lblHeightUnit);
			mNTSReqGui = new CGUIValue();
			mNTSReqGui.Init(trayGeometryData.NTSReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblNTSRequired);
			mEfficencyGui = new CGUIValue();
			mEfficencyGui.Init(trayGeometryData.Efficency, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblEfficency).ConnectUnitTypeLabel(lblEfficencyUnit);
			trayGeometryData = null;
		}

		private void AddFluidElementControls()
		{
			ctlFluidElementList.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mSection.trayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase aTrayCase = (CTrayCase)enumerator.Current;
					AddFluidElementControl(aTrayCase);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		private void AddFluidElementControl(CTrayCase aTrayCase)
		{
			ctlFluidElement ctlFluidElement2 = (ctlFluidElement)ctlFluidElementList.Add(new ctlFluidElement(aTrayCase), aTrayCase.id);
			ctlFluidElement2.Parent = ctlFluidElementList;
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
					case 374:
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
									goto IL_0027;
								case 9:
									goto IL_0056;
								case 10:
								case 11:
									goto IL_0066;
								case 12:
									goto IL_006f;
								case 13:
									goto IL_0083;
								case 14:
									goto IL_009e;
								case 15:
									goto end_IL_0000_3;
								case 18:
									num = 18;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",SulcolTray.cboFluidNames_Click", Information.Err().Description);
									goto case 19;
								case 19:
									num = 19;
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
								case 16:
								case 17:
								case 20:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_009e:
						num = 14;
						if (!FormAccess.FormTrayGeomDetails().IsInitialized())
						{
							goto end_IL_0000;
						}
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
						mFluidData = null;
						goto IL_0027;
						IL_0027:
						num = 8;
						if (!mdlSulcolGlobals.gProject.SectionController.SetFluidData(mSection, Support.GetItemString(cboFluidNames, cboFluidNames.SelectedIndex)))
						{
							goto IL_0056;
						}
						goto IL_0066;
						IL_0056:
						num = 9;
						Interaction.MsgBox("Can not set fluid data.");
						goto IL_0066;
						IL_0066:
						num = 11;
						AddFluidElementControls();
						goto IL_006f;
						IL_006f:
						num = 12;
						mFluidData = mSection.fluidData;
						goto IL_0083;
						IL_0083:
						num = 13;
						FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, mSection.fluidData);
						goto IL_009e;
						end_IL_0000_3:
						break;
					}
					num = 15;
					FormAccess.FormTrayGeomDetails().Section = mSection;
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 374;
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
					case 336:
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
									goto IL_0065;
								case 12:
									goto IL_0080;
								case 13:
									goto end_IL_0000_3;
								case 16:
									num = 16;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",SulcolPacking.cboGeomNames_Click", Information.Err().Description);
									goto case 17;
								case 17:
									num = 17;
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
								case 15:
								case 18:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_0080:
						num = 12;
						if (!FormAccess.FormTrayGeomDetails().IsInitialized())
						{
							goto end_IL_0000;
						}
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
						if (!mdlSulcolGlobals.gProject.SectionController.SetGeometryData(mSection, Support.GetItemString(cboGeomNames, cboGeomNames.SelectedIndex)))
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
						InitGeometryGuiValues();
						goto IL_0065;
						IL_0065:
						num = 11;
						FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, mSection.GeometryData);
						goto IL_0080;
						end_IL_0000_3:
						break;
					}
					num = 13;
					FormAccess.FormTrayGeomDetails().Section = mSection;
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 336;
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

		private void cmdAdd_Click(object eventSender, EventArgs eventArgs)
		{
			if ((mSection.fluidData.fluidElements.Count > 0) & (ctlFluidElementList.GetCurrentControl() != null))
			{
				mSection.fluidData.Add((CFluidElement)NewLateBinding.LateGet(mSection.fluidData.fluidElements[((ctlFluidElement)ctlFluidElementList.GetCurrentControl()).FluidElementId], null, "Copy", new object[0], null, null, null));
			}
			else
			{
				mSection.fluidData.AddNew();
			}
		}

		private void cmdAdd_DragDrop(object sender, DragEventArgs e)
		{
			if (Conversions.ToBoolean(Operators.AndObject(mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard != null, Operators.CompareObjectEqual(e.Data.GetData(DataFormats.StringFormat), "SultechPro2FluidElementDragDrop", TextCompare: false))) && mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard is CPro2FluidElements && mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF != null)
			{
				CFluidElement fluidElementVTLF = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF;
				mSection.fluidData.Add(mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF.Copy());
				fluidElementVTLF = null;
			}
		}

		private void cmdAdd_DragOver(object sender, DragEventArgs e)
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

		private void cmdDelete_Click(object eventSender, EventArgs eventArgs)
		{
			if (ctlFluidElementList.GetCurrentControl() != null)
			{
				string fluidElementId = ((ctlFluidElement)ctlFluidElementList.GetCurrentControl()).FluidElementId;
				mSection.fluidData.Remove(fluidElementId);
			}
		}

		private void cmdGeomDetails_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor current = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;
			frmTrayGeomDetails frmTrayGeomDetails = FormAccess.FormTrayGeomDetails();
			frmTrayGeomDetails.SuppressCalculation = true;
			frmTrayGeomDetails.TrayControl = this;
			frmTrayGeomDetails.Section = mSection;
			frmTrayGeomDetails.WindowState = FormWindowState.Normal;
			frmTrayGeomDetails.SuppressCalculation = false;
			frmTrayGeomDetails.Show();
			frmTrayGeomDetails.BringToFront();
			Cursor.Current = current;
		}

		private void cmdInsert_Click(object eventSender, EventArgs eventArgs)
		{
			CFluidElement cFluidElement = null;
			ctlFluidElement ctlFluidElement2 = (ctlFluidElement)ctlFluidElementList.GetCurrentControl();
			if (mSection.fluidData.fluidElements.Count > 0 && ctlFluidElement2 != null)
			{
				CFluidElement cFluidElement2 = (CFluidElement)mSection.fluidData.fluidElements[ctlFluidElement2.FluidElementId];
				cFluidElement = mSection.fluidData.InsertBefore(cFluidElement2.Copy(), cFluidElement2);
			}
			else
			{
				mSection.fluidData.AddNew();
			}
			if (cFluidElement != null)
			{
				short indexOfKey = ctlFluidElementList.GetIndexOfKey(cFluidElement.id);
				ctlFluidElementList.ScrollToControlOfIndex(indexOfKey);
			}
		}

		private void cmdSwitch_Click(object eventSender, EventArgs eventArgs)
		{
			CFormsFactory.Instance.Remove("frmTrayGeomDetails");
			CFormsFactory.Instance.Remove("frmPackingGeomDetails");
			CFormsFactory.Instance.Remove("frmExportRTF");
			AddFluidElementControls();
			string sectionId = mSection.SectionId;
			short indexOfKey = MyParent.GetIndexOfKey(sectionId);
			FormAccess.FormColConfigurator().Switch((CSection)mdlSulcolGlobals.gProject.SectionController.sections[sectionId]);
			MyParent.SetCurrentControl((UserControl)MyParent[indexOfKey]);
		}

		private void cmdTrayFluidPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuFluidPopup;
			Button control = cmdTrayFluidPopup;
			Point position = new Point(cmdTrayFluidPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void cmdTrayGeometryPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuGeometryPopup;
			Button control = cmdTrayGeometryPopup;
			Point position = new Point(cmdTrayGeometryPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void ctlFluidElementList_OnCurrentControlChange(object Sender, ctlControlList.OnCurrentControlChangeEventArgs e)
		{
			cmdDelete.Enabled = ((e.CurrentControl != null && mSection.fluidData.fluidElements.Count > 1) ? true : false);
		}

		private void fraFlows_Click()
		{
			SetFocus();
		}

		private void fraResults_Click()
		{
			SetFocus();
		}

		private void fraTray_Click()
		{
			SetFocus();
		}

		private void mDryDropUnitProperty_Changed()
		{
			InitDryDrop();
		}

		private void mFluidData_FluidElementAdded(CFluidElement aFluidElement, CFluidElement aExistingElement)
		{
			if (aExistingElement == null)
			{
				AddFluidElementControl(mSection.AddTrayCase(aFluidElement, 100, 100));
				return;
			}
			mSection.AddTrayCase(aFluidElement, 100, 100, aExistingElement.id);
			AddFluidElementControls();
			SelectLoad(aFluidElement.id);
		}

		private void mFluidData_FluidelementRemoved(string aFluidElementId)
		{
			ctlFluidElementList.Remove(aFluidElementId);
			mSection.trayCases.Remove(aFluidElementId);
		}

		public void mnuFluidPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewFluidData(mSection);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, mSection.fluidData);
			cboFluidNames_SelectedIndexChanged(cboFluidNames, EventArgs.Empty);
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

		public void mnuGeomertyPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewGeometryData(mSection);
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
			FillGeomCombo();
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

		private void txtSystemFactor_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void DoCalculation()
		{
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, mSection.fluidData);
		}

		private void SulcolTray_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}

		private void SulcolTray_Enter(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.Modified = true;
			if (MyParent != null)
			{
				MyParent.SetCurrentControl(this);
			}
			lblSection.BackColor = Color.Yellow;
			txtSection.BackColor = Color.Yellow;
		}

		private void SulcolTray_Leave(object eventSender, EventArgs eventArgs)
		{
			lblSection.BackColor = ColorTranslator.FromOle(-2147483633);
			txtSection.BackColor = ColorTranslator.FromOle(-2147483633);
		}

		private void SelectLoad(string aFluidElementId)
		{
			short count = ctlFluidElementList.Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					if (Operators.CompareString(((ctlFluidElement)ctlFluidElementList[num]).FluidElementId, aFluidElementId, TextCompare: false) == 0)
					{
						ctlFluidElementList[num].Focus();
						break;
					}
				}
			}
		}

		public void SetFocus()
		{
			Focus();
		}

		private void FillGeomCombo()
		{
			bool flag = mIgnoreEvents;
			if (_0024STATIC_0024FillGeomCombo_00242001_0024inProc)
			{
				return;
			}
			_0024STATIC_0024FillGeomCombo_00242001_0024inProc = true;
			mIgnoreEvents = true;
			cboGeomNames.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.TrayGeometries.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayGeometry cTrayGeometry = (CTrayGeometry)enumerator.Current;
					cboGeomNames.Items.Add(cTrayGeometry.GeometryName);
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
			mIgnoreEvents = flag;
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
			pnlNts.Visible = !mNoNts.RawValue;
		}

		private void FillFluidCombo()
		{
			bool flag = mIgnoreEvents;
			if (_0024STATIC_0024FillFluidCombo_00242001_0024inProc)
			{
				return;
			}
			_0024STATIC_0024FillFluidCombo_00242001_0024inProc = true;
			mIgnoreEvents = true;
			cboFluidNames.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.TrayFluids.GetEnumerator();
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
			mIgnoreEvents = flag;
			cboFluidNames.Text = mSection.fluidData.FluidName.ValueAsString;
			_0024STATIC_0024FillFluidCombo_00242001_0024inProc = false;
		}

		public void RefreshData()
		{
			if (Visible)
			{
				FillFluidCombo();
				FillGeomCombo();
			}
		}

		void ISulcolControl.RefreshData()
		{
			//ILSpy generated this explicit interface implementation from .override directive in RefreshData
			this.RefreshData();
		}

		private void UserControl_Initialize()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			chkSupply.Visible = false;
		}

		private void UserControl_Show()
		{
			RefreshData();
		}

		public void DoDisposing()
		{
			base.Enabled = false;
			DisposeGuiValues();
			if (mErrorHandler != null)
			{
				mErrorHandler.Clear();
				mErrorHandler.Dispose();
				mErrorHandler = null;
			}
			mDryDropUnitProperty = null;
			mFluidData = null;
			mSection = null;
			mNoNts = null;
			if (ctlFluidElementList != null)
			{
				ctlFluidElementList.Clear();
				ctlFluidElementList.Unload();
				ctlFluidElementList = null;
			}
		}

		private void DisposeGuiValues()
		{
			if (mSupply != null)
			{
				mSupply.Dispose();
			}
			mSupply = null;
			if (mDiameterGui != null)
			{
				mDiameterGui.Dispose();
			}
			mDiameterGui = null;
			if (mTrayTypeGui != null)
			{
				mTrayTypeGui.Dispose();
			}
			mTrayTypeGui = null;
			if (mDcTypeGui != null)
			{
				mDcTypeGui.Dispose();
			}
			mDcTypeGui = null;
			if (mNumberOfPassesGui != null)
			{
				mNumberOfPassesGui.Dispose();
			}
			mNumberOfPassesGui = null;
			if (mNumberOfCsGui != null)
			{
				mNumberOfCsGui.Dispose();
			}
			mNumberOfCsGui = null;
			if (mNumberOfTraysGui != null)
			{
				mNumberOfTraysGui.Dispose();
			}
			mNumberOfTraysGui = null;
			if (mTraySpacingGui != null)
			{
				mTraySpacingGui.Dispose();
			}
			mTraySpacingGui = null;
			if (mHeightGui != null)
			{
				mHeightGui.Dispose();
			}
			mHeightGui = null;
			if (mNTSReqGui != null)
			{
				mNTSReqGui.Dispose();
			}
			mNTSReqGui = null;
			if (mEfficencyGui != null)
			{
				mEfficencyGui.Dispose();
			}
			mEfficencyGui = null;
			if (mSectionRemarkGui != null)
			{
				mSectionRemarkGui.Dispose();
			}
			mSectionRemarkGui = null;
			if (mSystemFactorGui != null)
			{
				mSystemFactorGui.Dispose();
			}
			mSystemFactorGui = null;
			if (mFlowUnitGui != null)
			{
				mFlowUnitGui.Dispose();
			}
			mFlowUnitGui = null;
			if (mRhoUnitGui != null)
			{
				mRhoUnitGui.Dispose();
			}
			mRhoUnitGui = null;
			if (mSigmaUnitGui != null)
			{
				mSigmaUnitGui.Dispose();
			}
			mSigmaUnitGui = null;
			if (mEtaUnitGui != null)
			{
				mEtaUnitGui.Dispose();
			}
			mEtaUnitGui = null;
			if (mFloodUnitGui != null)
			{
				mFloodUnitGui.Dispose();
			}
			mFloodUnitGui = null;
			if (mWeirLoadingUnitGui != null)
			{
				mWeirLoadingUnitGui.Dispose();
			}
			mWeirLoadingUnitGui = null;
			if (mPressureDropUnitGui != null)
			{
				mPressureDropUnitGui.Dispose();
			}
			mPressureDropUnitGui = null;
			if (mDryDropUnitGui != null)
			{
				mDryDropUnitGui.Dispose();
			}
			mDryDropUnitGui = null;
			if (mDCVelocityUnitGui != null)
			{
				mDCVelocityUnitGui.Dispose();
			}
			mDCVelocityUnitGui = null;
			if (mDCFrothBackupUnitGui != null)
			{
				mDCFrothBackupUnitGui.Dispose();
			}
			mDCFrothBackupUnitGui = null;
		}

		private void mNoNts_Changed(object aSender, EventArgs aArgs)
		{
			HandleNtsVisibility();
		}

		private void lblDcTypeValue_TextChanged(object sender, EventArgs e)
		{
			string left = lblDcTypeValue.Text;
			if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0 || Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
			{
				pnlCs.Visible = true;
				pnlCs.Top = checked(lblNumberOfPassesCaption.Top - lblNumberOfCsLabel.Top);
				pnlCs.Left = lblNumberOfPasses.Left;
			}
			else
			{
				pnlCs.Visible = false;
			}
		}
	}
}
