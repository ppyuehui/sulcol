using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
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
	public class frmTrayGeomDetails : Form, IGeometryDetail
	{
		public delegate void TrayGeometryCalculationDoneEventHandler();

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtNTS")]
		private TextBox _txtNTS;

		[AccessedThroughProperty("txtEfficency")]
		private TextBox _txtEfficency;

		[AccessedThroughProperty("txtFluidName")]
		private TextBox _txtFluidName;

		[AccessedThroughProperty("cmdPerformanceDiagram")]
		private Button _cmdPerformanceDiagram;

		[AccessedThroughProperty("cmdCalcDetails")]
		private Button _cmdCalcDetails;

		[AccessedThroughProperty("cmdInitialDesign")]
		private Button _cmdInitialDesign;

		[AccessedThroughProperty("cmdGeometryOptimize")]
		private Button _cmdGeometryOptimize;

		[AccessedThroughProperty("cmdSetDefaultInternals")]
		private Button _cmdSetDefaultInternals;

		[AccessedThroughProperty("lstWarnings")]
		private ListBox _lstWarnings;

		[AccessedThroughProperty("imgWarning")]
		private PictureBox _imgWarning;

		[AccessedThroughProperty("fraWarnings")]
		private Panel _fraWarnings;

		[AccessedThroughProperty("fraButtons")]
		private Panel _fraButtons;

		[AccessedThroughProperty("ctlSectionChooser")]
		private ctlItemChooser _ctlSectionChooser;

		[AccessedThroughProperty("cmdShowCaseWithDifferentGeometry")]
		private Button _cmdShowCaseWithDifferentGeometry;

		[AccessedThroughProperty("fraInternals")]
		private Panel _fraInternals;

		[AccessedThroughProperty("fraCalculatedOutput")]
		private GroupBox _fraCalculatedOutput;

		[AccessedThroughProperty("fraShellBottom")]
		private Panel _fraShellBottom;

		[AccessedThroughProperty("fraVaporTunnel")]
		private Panel _fraVaporTunnel;

		[AccessedThroughProperty("fraClDistance")]
		private Panel _fraClDistance;

		[AccessedThroughProperty("fraAntiJumpBaffle")]
		private Panel _fraAntiJumpBaffle;

		[AccessedThroughProperty("fraSpoutArea")]
		private Panel _fraSpoutArea;

		[AccessedThroughProperty("fraRadiusTips")]
		private Panel _fraRadiusTips;

		[AccessedThroughProperty("fraRecessedPan")]
		private Panel _fraRecessedPan;

		[AccessedThroughProperty("fraClearance")]
		private Panel _fraClearance;

		[AccessedThroughProperty("fraDcBasics")]
		private Panel _fraDcBasics;

		[AccessedThroughProperty("fraCartridges")]
		private Panel _fraCartridges;

		[AccessedThroughProperty("fraValveDensity")]
		private Panel _fraValveDensity;

		[AccessedThroughProperty("fraValveThickness")]
		private Panel _fraValveThickness;

		[AccessedThroughProperty("fraMaterial")]
		private Panel _fraMaterial;

		[AccessedThroughProperty("chkAntiJumpBaffleOffCenter")]
		private CheckBox _chkAntiJumpBaffleOffCenter;

		[AccessedThroughProperty("chkAntijumpBaffleCenter")]
		private CheckBox _chkAntijumpBaffleCenter;

		[AccessedThroughProperty("lblAntiJumpBaffle")]
		private Label _lblAntiJumpBaffle;

		[AccessedThroughProperty("txtDCInletWeirHeightSide")]
		private TextBox _txtDCInletWeirHeightSide;

		[AccessedThroughProperty("txtDCInletWeirHeightCenter")]
		private TextBox _txtDCInletWeirHeightCenter;

		[AccessedThroughProperty("txtDCInletWeirHeightOffCenter")]
		private TextBox _txtDCInletWeirHeightOffCenter;

		[AccessedThroughProperty("txtDCClearanceLengthCenter")]
		private TextBox _txtDCClearanceLengthCenter;

		[AccessedThroughProperty("txtDCClearanceLengthOffCenter")]
		private TextBox _txtDCClearanceLengthOffCenter;

		[AccessedThroughProperty("txtDCClearanceLengthOffCenterOutboard")]
		private TextBox _txtDCClearanceLengthOffCenterOutboard;

		[AccessedThroughProperty("txtDCClearanceLengthSide")]
		private TextBox _txtDCClearanceLengthSide;

		[AccessedThroughProperty("txtDCClearanceBlankingSide")]
		private TextBox _txtDCClearanceBlankingSide;

		[AccessedThroughProperty("txtDCClearanceBlankingOffCenterOutboard")]
		private TextBox _txtDCClearanceBlankingOffCenterOutboard;

		[AccessedThroughProperty("txtDCClearanceBlankingOffCenter")]
		private TextBox _txtDCClearanceBlankingOffCenter;

		[AccessedThroughProperty("txtDCClearanceBlankingCenter")]
		private TextBox _txtDCClearanceBlankingCenter;

		[AccessedThroughProperty("lblDCInletWeirHeight")]
		private Label _lblDCInletWeirHeight;

		[AccessedThroughProperty("lblDCClearanceLength")]
		private Label _lblDCClearanceLength;

		[AccessedThroughProperty("lblDCClearanceBlanking")]
		private Label _lblDCClearanceBlanking;

		[AccessedThroughProperty("txtDCBottomWithCenter")]
		private TextBox _txtDCBottomWithCenter;

		[AccessedThroughProperty("txtDCBottomWithSide")]
		private TextBox _txtDCBottomWithSide;

		[AccessedThroughProperty("txtDCOutletWeirLengthOffCenter")]
		private TextBox _txtDCOutletWeirLengthOffCenter;

		[AccessedThroughProperty("txtDCOutletWeirLengthOffCenterOutboard")]
		private TextBox _txtDCOutletWeirLengthOffCenterOutboard;

		[AccessedThroughProperty("txtDCUnderflowClearanceOffCenter")]
		private TextBox _txtDCUnderflowClearanceOffCenter;

		[AccessedThroughProperty("txtDCOutletWeirHeightOffCenter")]
		private TextBox _txtDCOutletWeirHeightOffCenter;

		[AccessedThroughProperty("txtDCOutletWeirPicketingSide")]
		private TextBox _txtDCOutletWeirPicketingSide;

		[AccessedThroughProperty("txtDCOutletWeirPicketingCenter")]
		private TextBox _txtDCOutletWeirPicketingCenter;

		[AccessedThroughProperty("txtDCOutletWeirPicketingOffCenter")]
		private TextBox _txtDCOutletWeirPicketingOffCenter;

		[AccessedThroughProperty("txtDCOutletWeirPicketingOffCenterOutboard")]
		private TextBox _txtDCOutletWeirPicketingOffCenterOutboard;

		[AccessedThroughProperty("txtDCOutletWeirLengthSide")]
		private TextBox _txtDCOutletWeirLengthSide;

		[AccessedThroughProperty("txtDCOutletWeirLengthCenter")]
		private TextBox _txtDCOutletWeirLengthCenter;

		[AccessedThroughProperty("txtDCBottomWithOffCenter")]
		private TextBox _txtDCBottomWithOffCenter;

		[AccessedThroughProperty("txtDCTopWidthOffCenter")]
		private TextBox _txtDCTopWidthOffCenter;

		[AccessedThroughProperty("txtDCTopWidthCenter")]
		private TextBox _txtDCTopWidthCenter;

		[AccessedThroughProperty("txtDCUnderflowClearanceCenter")]
		private TextBox _txtDCUnderflowClearanceCenter;

		[AccessedThroughProperty("txtDCOutletWeirHeightCenter")]
		private TextBox _txtDCOutletWeirHeightCenter;

		[AccessedThroughProperty("txtDCTopWidthSide")]
		private TextBox _txtDCTopWidthSide;

		[AccessedThroughProperty("txtDCUnderflowClearanceSide")]
		private TextBox _txtDCUnderflowClearanceSide;

		[AccessedThroughProperty("txtDCOutletWeirHeightSide")]
		private TextBox _txtDCOutletWeirHeightSide;

		[AccessedThroughProperty("lblDCOutletWeirPicketing")]
		private Label _lblDCOutletWeirPicketing;

		[AccessedThroughProperty("lblDCOutletWeirLength")]
		private Label _lblDCOutletWeirLength;

		[AccessedThroughProperty("lblInboardOutboard")]
		private Label _lblInboardOutboard;

		[AccessedThroughProperty("lblDcBottomWidth")]
		private Label _lblDcBottomWidth;

		[AccessedThroughProperty("lblDCTopWidth")]
		private Label _lblDCTopWidth;

		[AccessedThroughProperty("lblDCOutletWeirHeight")]
		private Label _lblDCOutletWeirHeight;

		[AccessedThroughProperty("lblDcClearanceHeight")]
		private Label _lblDcClearanceHeight;

		[AccessedThroughProperty("lblSide")]
		private Label _lblSide;

		[AccessedThroughProperty("lblCenter")]
		private Label _lblCenter;

		[AccessedThroughProperty("lblOffCenter")]
		private Label _lblOffCenter;

		[AccessedThroughProperty("chkBaffleBar")]
		private CheckBox _chkBaffleBar;

		[AccessedThroughProperty("chkVaporTunnel")]
		private CheckBox _chkVaporTunnel;

		[AccessedThroughProperty("chkCLDistanceLinked")]
		private CheckBox _chkCLDistanceLinked;

		[AccessedThroughProperty("txtOffCenterDistanceBtm")]
		private TextBox _txtOffCenterDistanceBtm;

		[AccessedThroughProperty("txtOffCenterDistanceTop")]
		private TextBox _txtOffCenterDistanceTop;

		[AccessedThroughProperty("lblOffCenterDistance")]
		private Label _lblOffCenterDistance;

		[AccessedThroughProperty("cmdSpoutAreaDesign")]
		private Button _cmdSpoutAreaDesign;

		[AccessedThroughProperty("txtSpoutAreaOffCenter")]
		private Label _txtSpoutAreaOffCenter;

		[AccessedThroughProperty("txtSpoutAreaCenter")]
		private Label _txtSpoutAreaCenter;

		[AccessedThroughProperty("txtSpoutAreaSide")]
		private Label _txtSpoutAreaSide;

		[AccessedThroughProperty("lblSpoutArea")]
		private Label _lblSpoutArea;

		[AccessedThroughProperty("chkRadiusTipsOffCenter")]
		private CheckBox _chkRadiusTipsOffCenter;

		[AccessedThroughProperty("chkRadiusTipsCenter")]
		private CheckBox _chkRadiusTipsCenter;

		[AccessedThroughProperty("chkRadiusTipsSide")]
		private CheckBox _chkRadiusTipsSide;

		[AccessedThroughProperty("lblRadiusTips")]
		private Label _lblRadiusTips;

		[AccessedThroughProperty("txtDCRecessedPanWidthSide")]
		private TextBox _txtDCRecessedPanWidthSide;

		[AccessedThroughProperty("txtDCRecessedPanWidthCenter")]
		private TextBox _txtDCRecessedPanWidthCenter;

		[AccessedThroughProperty("txtDCRecessedPanWidthOffCenter")]
		private TextBox _txtDCRecessedPanWidthOffCenter;

		[AccessedThroughProperty("txtDCRecessedPanDepthOffCenter")]
		private TextBox _txtDCRecessedPanDepthOffCenter;

		[AccessedThroughProperty("txtDCRecessedPanDepthCenter")]
		private TextBox _txtDCRecessedPanDepthCenter;

		[AccessedThroughProperty("txtDCRecessedPanDepthSide")]
		private TextBox _txtDCRecessedPanDepthSide;

		[AccessedThroughProperty("lblDCRecessedPanWidth")]
		private Label _lblDCRecessedPanWidth;

		[AccessedThroughProperty("lblDcRecPanDepth")]
		private Label _lblDcRecPanDepth;

		[AccessedThroughProperty("cmdSetRecommendedCartridgeIndex")]
		private Button _cmdSetRecommendedCartridgeIndex;

		[AccessedThroughProperty("cboCartridgeIndex")]
		private ComboBox _cboCartridgeIndex;

		[AccessedThroughProperty("cmdPkgDetailWindow")]
		private Button _cmdPkgDetailWindow;

		[AccessedThroughProperty("lblIndex")]
		private Label _lblIndex;

		[AccessedThroughProperty("lblPkgMinValue")]
		private Label _lblPkgMinValue;

		[AccessedThroughProperty("lblPkgMaxValue")]
		private Label _lblPkgMaxValue;

		[AccessedThroughProperty("framePkgTrays")]
		private GroupBox _framePkgTrays;

		[AccessedThroughProperty("cboWeirType")]
		private ComboBox _cboWeirType;

		[AccessedThroughProperty("cboDowncomerType")]
		private ComboBox _cboDowncomerType;

		[AccessedThroughProperty("lblWeirType")]
		private Label _lblWeirType;

		[AccessedThroughProperty("lblValveDensity")]
		private Label _lblValveDensity;

		[AccessedThroughProperty("lblDOWNCOMER_TYPE")]
		private Label _lblDOWNCOMER_TYPE;

		[AccessedThroughProperty("lblValve_Density")]
		private Label _lblValve_Density;

		[AccessedThroughProperty("txtValveThickness")]
		private TextBox _txtValveThickness;

		[AccessedThroughProperty("lblValve_Thickness")]
		private Label _lblValve_Thickness;

		[AccessedThroughProperty("optMaterial_AISI")]
		private RadioButton _optMaterial_AISI;

		[AccessedThroughProperty("optMaterial_DIN")]
		private RadioButton _optMaterial_DIN;

		[AccessedThroughProperty("cmdValveType")]
		private Button _cmdValveType;

		[AccessedThroughProperty("txtTrayThickness")]
		private TextBox _txtTrayThickness;

		[AccessedThroughProperty("cboNumberOfPasses")]
		private ComboBox _cboNumberOfPasses;

		[AccessedThroughProperty("txtDiameter")]
		private TextBox _txtDiameter;

		[AccessedThroughProperty("cboTrayType")]
		private ExtendedCombobox _cboTrayType;

		[AccessedThroughProperty("txtTraySpacing")]
		private TextBox _txtTraySpacing;

		[AccessedThroughProperty("cboMaterial")]
		private ComboBox _cboMaterial;

		[AccessedThroughProperty("lblNoOfPasses")]
		private Label _lblNoOfPasses;

		[AccessedThroughProperty("lblTrayType")]
		private Label _lblTrayType;

		[AccessedThroughProperty("lblDiameter")]
		private Label _lblDiameter;

		[AccessedThroughProperty("lblTraySpacing")]
		private Label _lblTraySpacing;

		[AccessedThroughProperty("lblTrayThickness")]
		private Label _lblTrayThickness;

		[AccessedThroughProperty("lblMaterial")]
		private Label _lblMaterial;

		[AccessedThroughProperty("fraTrayInputArea")]
		private Panel _fraTrayInputArea;

		[AccessedThroughProperty("gbSeparatorLine")]
		private GroupBox _gbSeparatorLine;

		[AccessedThroughProperty("cboGeomName")]
		private ComboBox _cboGeomName;

		[AccessedThroughProperty("txtNumberOfTrays")]
		private TextBox _txtNumberOfTrays;

		[AccessedThroughProperty("cmdGeometryPopup")]
		private Button _cmdGeometryPopup;

		[AccessedThroughProperty("lblGeometryBase")]
		private Label _lblGeometryBase;

		[AccessedThroughProperty("LabelNumTrays")]
		private Label _LabelNumTrays;

		[AccessedThroughProperty("fraCOmmonDataArea")]
		private Panel _fraCOmmonDataArea;

		[AccessedThroughProperty("fraParameterSelection")]
		private GroupBox _fraParameterSelection;

		[AccessedThroughProperty("lblNTSReq")]
		private Label _lblNTSReq;

		[AccessedThroughProperty("lblEfficency")]
		private Label _lblEfficency;

		[AccessedThroughProperty("lblFluidDefinition")]
		private Label _lblFluidDefinition;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("mnuGeometryPopup")]
		private ContextMenuStrip _mnuGeometryPopup;

		[AccessedThroughProperty("mnuGeometryPopupNew")]
		private ToolStripMenuItem _mnuGeometryPopupNew;

		[AccessedThroughProperty("mnuGeometryPopupRename")]
		private ToolStripMenuItem _mnuGeometryPopupRename;

		[AccessedThroughProperty("pnlTop")]
		private Panel _pnlTop;

		[AccessedThroughProperty("pnlButtonsAndWarnings")]
		private Panel _pnlButtonsAndWarnings;

		[AccessedThroughProperty("pnlCenter")]
		private Panel _pnlCenter;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("pnlNts")]
		private Panel _pnlNts;

		[AccessedThroughProperty("cmdValveDesign")]
		private Button _cmdValveDesign;

		[AccessedThroughProperty("lblValveThicknessDetailed")]
		private Label _lblValveThicknessDetailed;

		[AccessedThroughProperty("cmdDcCustomDesign")]
		private Button _cmdDcCustomDesign;

		[AccessedThroughProperty("cmdSweptBackDesign")]
		private Button _cmdSweptBackDesign;

		[AccessedThroughProperty("cboNumberOfDowncomers")]
		private ComboBox _cboNumberOfDowncomers;

		[AccessedThroughProperty("lblTargetCSA")]
		private Label _lblTargetCSA;

		[AccessedThroughProperty("lblNumberOfCsa")]
		private Label _lblNumberOfCsa;

		[AccessedThroughProperty("txtSlotHeight")]
		private TextBox _txtSlotHeight;

		[AccessedThroughProperty("lblShellBottomWidthValue")]
		private Label _lblShellBottomWidthValue;

		[AccessedThroughProperty("lblShellBottomWidthLabel")]
		private Label _lblShellBottomWidthLabel;

		[AccessedThroughProperty("lblShellTopWidthValue")]
		private Label _lblShellTopWidthValue;

		[AccessedThroughProperty("lblShellTopWidthLabel")]
		private Label _lblShellTopWidthLabel;

		[AccessedThroughProperty("txtCsHeight")]
		private TextBox _txtCsHeight;

		[AccessedThroughProperty("lblCsHeight")]
		private Label _lblCsHeight;

		[AccessedThroughProperty("txtWeirHeight")]
		private TextBox _txtWeirHeight;

		[AccessedThroughProperty("lblWeirHeight")]
		private Label _lblWeirHeight;

		[AccessedThroughProperty("lblShellSpoutAreaValue")]
		private Label _lblShellSpoutAreaValue;

		[AccessedThroughProperty("lblShellSpoutAreaLabel")]
		private Label _lblShellSpoutAreaLabel;

		[AccessedThroughProperty("txtTargetCsa")]
		private TextBox _txtTargetCsa;

		[AccessedThroughProperty("lblNumberOfSlots")]
		private Label _lblNumberOfSlots;

		[AccessedThroughProperty("CtlTrayResult")]
		private ctlTrayResult _CtlTrayResult;

		[AccessedThroughProperty("fraZBar")]
		private Panel _fraZBar;

		[AccessedThroughProperty("cmdZBarDesign")]
		private Button _cmdZBarDesign;

		[AccessedThroughProperty("chkZBar")]
		private CheckBox _chkZBar;

		[AccessedThroughProperty("lblZ_Bar")]
		private Label _lblZ_Bar;

		[AccessedThroughProperty("fraTrayType")]
		private Panel _fraTrayType;

		[AccessedThroughProperty("fraPasses")]
		private Panel _fraPasses;

		[AccessedThroughProperty("fraSideDcWeir")]
		private Panel _fraSideDcWeir;

		[AccessedThroughProperty("fraDcType")]
		private Panel _fraDcType;

		[AccessedThroughProperty("fraShellMiddle")]
		private Panel _fraShellMiddle;

		[AccessedThroughProperty("txtNumberOfSlots")]
		private TextBox _txtNumberOfSlots;

		[AccessedThroughProperty("lblSlotHeight")]
		private Label _lblSlotHeight;

		[AccessedThroughProperty("cboSlotType")]
		private ComboBox _cboSlotType;

		[AccessedThroughProperty("lblSlotType")]
		private Label _lblSlotType;

		[AccessedThroughProperty("fraShellTop")]
		private Panel _fraShellTop;

		[AccessedThroughProperty("fraShellMiddleHifi")]
		private Panel _fraShellMiddleHifi;

		[AccessedThroughProperty("fraOpeningsDC")]
		private Panel _fraOpeningsDC;

		[AccessedThroughProperty("txtOpenArea")]
		private TextBox _txtOpenArea;

		[AccessedThroughProperty("txtNumberOfPerforations")]
		private TextBox _txtNumberOfPerforations;

		[AccessedThroughProperty("cboValveLift")]
		private ExtendedCombobox _cboValveLift;

		[AccessedThroughProperty("lblOpenArea")]
		private Label _lblOpenArea;

		[AccessedThroughProperty("lblOpenings")]
		private Label _lblOpenings;

		[AccessedThroughProperty("lblValveLift")]
		private Label _lblValveLift;

		[AccessedThroughProperty("fraInstallDirection")]
		private Panel _fraInstallDirection;

		[AccessedThroughProperty("lblInstallDirection")]
		private Label _lblInstallDirection;

		[AccessedThroughProperty("fraHoles")]
		private Panel _fraHoles;

		[AccessedThroughProperty("cboHoleDiameter")]
		private ComboBox _cboHoleDiameter;

		[AccessedThroughProperty("lblHoleDiameter")]
		private Label _lblHoleDiameter;

		[AccessedThroughProperty("cboInstallDirection")]
		private ComboBox _cboInstallDirection;

		[AccessedThroughProperty("lblNumberOfHoles")]
		private Label _lblNumberOfHoles;

		[AccessedThroughProperty("txtNumberOfHoles")]
		private TextBox _txtNumberOfHoles;

		[AccessedThroughProperty("fraBaffleGeometry")]
		private Panel _fraBaffleGeometry;

		[AccessedThroughProperty("txtWeirHeightBaffle")]
		private TextBox _txtWeirHeightBaffle;

		[AccessedThroughProperty("lblWeirHeightBaffle")]
		private Label _lblWeirHeightBaffle;

		[AccessedThroughProperty("pnlBaffleGeometryWidths")]
		private Panel _pnlBaffleGeometryWidths;

		[AccessedThroughProperty("txtBaffleWidthA")]
		private TextBox _txtBaffleWidthA;

		[AccessedThroughProperty("lblBaffleWidthA")]
		private Label _lblBaffleWidthA;

		[AccessedThroughProperty("pnlBaffleGeometryWeirHeight")]
		private Panel _pnlBaffleGeometryWeirHeight;

		[AccessedThroughProperty("txtBaffleWidthE")]
		private TextBox _txtBaffleWidthE;

		[AccessedThroughProperty("lblBaffleWidthE")]
		private Label _lblBaffleWidthE;

		[AccessedThroughProperty("txtBaffleWidthD")]
		private TextBox _txtBaffleWidthD;

		[AccessedThroughProperty("lblBaffleWidthD")]
		private Label _lblBaffleWidthD;

		[AccessedThroughProperty("txtBaffleWidthC")]
		private TextBox _txtBaffleWidthC;

		[AccessedThroughProperty("lblBaffleWidthC")]
		private Label _lblBaffleWidthC;

		[AccessedThroughProperty("txtBaffleWidthB")]
		private TextBox _txtBaffleWidthB;

		[AccessedThroughProperty("lblBaffleWidthB")]
		private Label _lblBaffleWidthB;

		[AccessedThroughProperty("pnlBaffleGeometryOffsets")]
		private Panel _pnlBaffleGeometryOffsets;

		[AccessedThroughProperty("txtOffsetH")]
		private TextBox _txtOffsetH;

		[AccessedThroughProperty("lblOffsetH")]
		private Label _lblOffsetH;

		[AccessedThroughProperty("txtOffsetG")]
		private TextBox _txtOffsetG;

		[AccessedThroughProperty("lblOffsetG")]
		private Label _lblOffsetG;

		[AccessedThroughProperty("txtOffsetF")]
		private TextBox _txtOffsetF;

		[AccessedThroughProperty("lblOffsetF")]
		private Label _lblOffsetF;

		[AccessedThroughProperty("pnlBaffleGeometryOpenArea")]
		private Panel _pnlBaffleGeometryOpenArea;

		[AccessedThroughProperty("lblOpenAreaOdd")]
		private Label _lblOpenAreaOdd;

		[AccessedThroughProperty("lblOpenAreaEven")]
		private Label _lblOpenAreaEven;

		[AccessedThroughProperty("fraBaffleHoleDensity")]
		private Panel _fraBaffleHoleDensity;

		[AccessedThroughProperty("lblHoleDensityValue")]
		private Label _lblHoleDensityValue;

		[AccessedThroughProperty("lblHoleDensity")]
		private Label _lblHoleDensity;

		[AccessedThroughProperty("lblHolePercentValue")]
		private Label _lblHolePercentValue;

		[AccessedThroughProperty("lblHolePercent")]
		private Label _lblHolePercent;

		[AccessedThroughProperty("lblOpenAreaOddValue")]
		private Label _lblOpenAreaOddValue;

		[AccessedThroughProperty("lblOpenAreaEvenValue")]
		private Label _lblOpenAreaEvenValue;

		[AccessedThroughProperty("fraBaffleCurtainArea")]
		private Panel _fraBaffleCurtainArea;

		[AccessedThroughProperty("lblCurtainAreaOddValue")]
		private Label _lblCurtainAreaOddValue;

		[AccessedThroughProperty("lblCurtainAreaOdd")]
		private Label _lblCurtainAreaOdd;

		[AccessedThroughProperty("lblCurtainAreaEvenValue")]
		private Label _lblCurtainAreaEvenValue;

		[AccessedThroughProperty("lblCurtainAreaEven")]
		private Label _lblCurtainAreaEven;

		[AccessedThroughProperty("cmdBaffleOverview")]
		private Button _cmdBaffleOverview;

		[AccessedThroughProperty("cmdBaffleDefaults")]
		private Button _cmdBaffleDefaults;

		[AccessedThroughProperty("fraTowerArea")]
		private Panel _fraTowerArea;

		[AccessedThroughProperty("lblTowerAreaValue")]
		private Label _lblTowerAreaValue;

		[AccessedThroughProperty("lblTowerArea")]
		private Label _lblTowerArea;

		[AccessedThroughProperty("fraBaffleOverlap")]
		private Panel _fraBaffleOverlap;

		[AccessedThroughProperty("lblOverlapAreaValue")]
		private Label _lblOverlapAreaValue;

		[AccessedThroughProperty("lblOverlapArea")]
		private Label _lblOverlapArea;

		[AccessedThroughProperty("cmdDefaultsDoubleflow")]
		private Button _cmdDefaultsDoubleflow;

		[AccessedThroughProperty("fraPushValves_")]
		private Panel _fraPushValves_;

		[AccessedThroughProperty("cmdPushValvesDesign")]
		private Button _cmdPushValvesDesign;

		[AccessedThroughProperty("chkPushValves")]
		private CheckBox _chkPushValves;

		[AccessedThroughProperty("lblPushValves_")]
		private Label _lblPushValves_;

		[AccessedThroughProperty("lblPushValvesInfo")]
		private Label _lblPushValvesInfo;

		private bool mInitializing;

		private const short MAX_PASSES = 4;

		private const double CARTRIDGE_INDIKATOR_US = 31.0;

		private const float SPACE_BETWEEN_FRAMES = 1.33333337f;

		private const short SS_BACKCOLORSTYLE_UNDERGRID = 1;

		private const long BMP_TRAYTYPE = 1L;

		private const long BMP_PASSES = 2L;

		private const long BMP_MATERIAL = 4L;

		private const long BMP_OPENINGSDC = 8L;

		private const long BMP_VALVETHICKNESS = 16L;

		private const long BMP_VALVEDENSITY = 32L;

		private const long BMP_SIDEDCWEIRTYPE = 64L;

		private const long BMP_DCTYPE = 128L;

		private const long BMP_ZBAR = 256L;

		private const long BMP_CARTRIDGETRAYS = 512L;

		private const long BMP_DCMRBASICS = 1024L;

		private const long BMP_CLEARANCE = 2048L;

		private const long BMP_RECPAN = 4096L;

		private const long BMP_RADIUSTIPS = 8192L;

		private const long BMP_SPOUTAREA = 16384L;

		private const long BMP_ANTIJUMP = 32768L;

		private const long BMP_CLTOTOWERWALL = 65536L;

		private const long BMP_VAPORTUNNEL = 131072L;

		private const long BMP_PUSHVALVES = 262144L;

		private const long BMP_SHELLTOP = 524288L;

		private const long BMP_SHELLMIDDLE = 1048576L;

		private const long BMP_SHELLMIDDLEHIFI = 2097152L;

		private const long BMP_SHELLBOTTOM = 4194304L;

		private const long BMP_BAFFLEINSTALLDIR = 8388608L;

		private const long BMP_BAFFLEHOLES = 16777216L;

		private const long BMP_BAFFLEGEOMETRY = 33554432L;

		private const long BMP_BAFFLEOVERLAP = 67108864L;

		private const long BMP_BAFFLEHOLEDENSITY = 134217728L;

		private const long BMP_BAFFLECURTAIN = 268435456L;

		private const long BMP_TOWERAREA = 536870912L;

		private const long BMP_TRAYBASICS = 15L;

		private const long BMP_TRAYBASICS_SHELL = 13L;

		private const long BMP_SHELLNORMAL = 5767168L;

		private const long BMP_SHELLHIFI = 6815744L;

		private const long BMP_BAFFLEBASICS = 536870917L;

		private const int IDX_TRAYTYPE = 0;

		private const int IDX_PASSES = 1;

		private const int IDX_MATERIAL = 2;

		private const int IDX_OPENINGSDC = 3;

		private const int IDX_VALVETHICKNESS = 4;

		private const int IDX_VALVEDENSITY = 5;

		private const int IDX_SIDEDCWEIRTYPE = 6;

		private const int IDX_DCTYPE = 7;

		private const int IDX_ZBAR = 8;

		private const int IDX_CARTRIDGETRAYS = 9;

		private const int IDX_DCMRBASICS = 10;

		private const int IDX_CLEARANCE = 11;

		private const int IDX_RECPAN = 12;

		private const int IDX_RADIUSTIPS = 13;

		private const int IDX_SPOUTAREA = 14;

		private const int IDX_ANTIJUMP = 15;

		private const int IDX_CLTOTOWERWALL = 16;

		private const int IDX_VAPORTUNNEL = 17;

		private const int IDX_PUSHVALVES = 18;

		private const int IDX_SHELLTOP = 19;

		private const int IDX_SHELLMIDDLE = 20;

		private const int IDX_SHELLMIDDLEHIFI = 21;

		private const int IDX_SHELLBOTTOM = 22;

		private const int IDX_BAFFLEINSTALLDIR = 23;

		private const int IDX_BAFFLEHOLES = 24;

		private const int IDX_BAFFLEGEOMETRY = 25;

		private const int IDX_BAFFLEOVERLAP = 26;

		private const int IDX_BAFFLEHOLEDENSITY = 27;

		private const int IDX_BAFFLECURTAIN = 28;

		private const int IDX_TOWERAREA = 29;

		private CUnitTypeModel mUnitTypeModel;

		private frmCartridgeDetails mCartridgeDetails;

		private ctlDistributor distributorControl;

		private ctlCollector collectorControl;

		private ctlStreamsNew streamsControl;

		[AccessedThroughProperty("mSweptBackWeirForm")]
		private frmSwept _mSweptBackWeirForm;

		[AccessedThroughProperty("mSpoutAreaDesignForm")]
		private frmSpoutAreaDesign _mSpoutAreaDesignForm;

		[AccessedThroughProperty("mOptimizeDCSize")]
		private frmOptimizeDCSize _mOptimizeDCSize;

		[AccessedThroughProperty("mNoNts")]
		private CBoolValue _mNoNts;

		private CSection mSection;

		private SulcolTray mTrayControl;

		private CColTrayCartridge mCartridges;

		public PanelArray partialPanels;

		private int mSelectedTrayCaseIndex;

		private Dictionary<string, string> mDeviceTypeDictionary;

		private CStringGuiValue mFluidNameGui;

		private CGUIValue mNTSGui;

		private CGUIValue mNumberOfTraysGui;

		[AccessedThroughProperty("mTrayTypeGui")]
		private CStringGuiValue _mTrayTypeGui;

		private CGUIValue mDiameterGui;

		[AccessedThroughProperty("mNoOfPassesGui")]
		private CIntegerGuiValue _mNoOfPassesGui;

		private CStringGuiValue mMaterialGui;

		private CGUIValue mTrayThicknessGui;

		private CGUIValue mTraySpacingGui;

		private CGUIValue mOpeningsGui;

		private CGUIValue mOpenAreaGui;

		[AccessedThroughProperty("mValveLiftGui")]
		private CGUIValue _mValveLiftGui;

		private CGUIValue mValveDensityGui;

		private CGUIValue mValveThicknessGui;

		[AccessedThroughProperty("mDowncomerTypeGui")]
		private CStringGuiValue _mDowncomerTypeGui;

		private CGUIValue mEfficencyGui;

		private CBoolGuiValue mHasVaporTunnelGui;

		private CGUIValue mTopWidthSideGui;

		private CGUIValue mTopWidthCenterGui;

		private CGUIValue mTopWidthOffCenterGui;

		private CGUIValue mBottomWidthSideGui;

		private CGUIValue mBottomWidthCenterGui;

		private CGUIValue mBottomWidthOffCenterGui;

		private CGUIValue mOutletWeirHeightSideGui;

		private CGUIValue mOutletWeirHeightCenterGui;

		private CGUIValue mOutletWeirHeightOffCenterGui;

		private CGUIValue mOutletWeirLengthSideGui;

		private CGUIValue mOutletWeirLengthCenterGui;

		private CGUIValue mOutletWeirLengthOffCenterInboardGui;

		private CGUIValue mOutletWeirLengthOffCenterOutboardGui;

		private CGUIValue mOutletWeirPickettingSideGui;

		private CGUIValue mOutletWeirPickettingCenterGui;

		private CGUIValue mOutletWeirPickettingOffCenterInboardGui;

		private CGUIValue mOutletWeirPickettingOffCenterOutboardGui;

		private CGUIValue mClearanceHeightSideGui;

		private CGUIValue mClearanceHeightCenterGui;

		private CGUIValue mClearanceHeightOffCenterGui;

		private CGUIValue mClearanceLengthSideGui;

		private CGUIValue mClearanceLengthCenterGui;

		private CGUIValue mClearanceLengthOffCenterInboardGui;

		private CGUIValue mClearanceLengthOffCenterOutboardGui;

		private CGUIValue mClearanceBlankingSideGui;

		private CGUIValue mClearanceBlankingCenterGui;

		private CGUIValue mClearanceBlankingOffCenterInboardGui;

		private CGUIValue mClearanceBlankingOffCenterOutboardGui;

		private CGUIValue mInletWeirHeightSideGui;

		private CGUIValue mInletWeirHeightCenterGui;

		private CGUIValue mInletWeirHeightOffCenterGui;

		private CGUIValue mInletWeirLengthSideGui;

		private CGUIValue mInletWeirLengthCenterGui;

		private CGUIValue mInletWeirLengthOffCenterInboardGui;

		private CGUIValue mInletWeirLengthOffCenterOutboardGui;

		[AccessedThroughProperty("mSpoutAreaSideGui")]
		private CGUIValue _mSpoutAreaSideGui;

		[AccessedThroughProperty("mSpoutAreaCenterGui")]
		private CGUIValue _mSpoutAreaCenterGui;

		[AccessedThroughProperty("mSpoutAreaOffCenterGui")]
		private CGUIValue _mSpoutAreaOffCenterGui;

		private CGUIValue mRecPanDepthSideGui;

		private CGUIValue mRecPanDepthCenterGui;

		private CGUIValue mRecPanDepthOffCenterGui;

		private CGUIValue mPanWidthSideGui;

		private CGUIValue mPanWidthCenterGui;

		private CGUIValue mPanWidthOffCenterGui;

		private CBoolGuiValue mRadiusTipsSideGui;

		private CBoolGuiValue mRadiusTipsCenterGui;

		private CBoolGuiValue mRadiusTipsOffCenterGui;

		private CIntegerGuiValue mCartridgeIndexGui;

		[AccessedThroughProperty("mWeirTypeGui")]
		private CStringGuiValue _mWeirTypeGui;

		private CGUIValue mCLDistanceToTowerWallTopGui;

		private CGUIValue mCLDistanceToTowerWallBtmGui;

		private CBoolGuiValue mZBarSetGui;

		private CBoolGuiValue mAntiJumpCenterGui;

		private CBoolGuiValue mAntiJumpOffCenterGui;

		private CBoolGuiValue mBaffleBarGui;

		private CGUIValue mCsTargetCsAreaGui;

		private CIntegerGuiValue mCsNumberOfCalmingSectionsGui;

		private CIntegerGuiValue mCsNumberOfSlotsGui;

		private CStringGuiValue mCsSlotTypeGui;

		private CGUIValue mCsSlotHeightGui;

		private CGUIValue mCsWeirHeightGui;

		private CGUIValue mCsHeightGui;

		private CGUIValue mCsTopWidthGui;

		private CGUIValue mCsBottomWidthGui;

		private CGUIValue mCsSpoutAreaGui;

		private CStringGuiValue mBaffleInstallDirectionGui;

		private CGUIValue mBaffleHoleDiameterGui;

		private CIntegerGuiValue mBaffleNumberOfHolesGui;

		private CGUIValue mBaffleWeirHeightGui;

		private CGUIValue mBaffleWidthAGui;

		private CGUIValue mBaffleWidthBGui;

		private CGUIValue mBaffleWidthCGui;

		private CGUIValue mBaffleWidthDGui;

		private CGUIValue mBaffleWidthEGui;

		private CGUIValue mBaffleOffsetFGui;

		private CGUIValue mBaffleOffsetGGui;

		private CGUIValue mBaffleOffsetHGui;

		private CGUIValue mBaffleOpenAreaEvenGui;

		private CGUIValue mBaffleOpenAreaOddGui;

		private CGUIValue mBaffleOverlapAreaGui;

		private CGUIValue mBaffleHolePercentGui;

		private CGUIValue mBaffleHoleDensityGui;

		private CGUIValue mBaffleCurtainAreaEvenGui;

		private CGUIValue mBaffleCurtainAreaOddGui;

		private CGUIValue mBaffleTowerAreaGui;

		private CGUIValueConnector mOpenAreaOpeningsConnector;

		private CGUIValueConnector mNTSNumberOfTraysConnector;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mMaterialProvider")]
		private CMaterialProvider _mMaterialProvider;

		private TrayGeometryCalculationDoneEventHandler TrayGeometryCalculationDoneEvent;

		private bool mIgnoreEvents;

		private bool mSuppressCalculation;

		private string mCurrentPassNumber;

		[SpecialName]
		private bool _0024STATIC_0024chkPushValves_CheckStateChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024frmTrayGeomDetails_Activated_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024DoCalculation_002420112_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024cboGeomName_SelectedIndexChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024EditModarcDcData_00242001_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024EditCustomDcData_00242001_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024EditZBar_00242001_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024EditPushValves_00242001_0024inSub;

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

		public virtual TextBox txtEfficency
		{
			get
			{
				return _txtEfficency;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtEfficency = value;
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

		public virtual Button cmdPerformanceDiagram
		{
			get
			{
				return _cmdPerformanceDiagram;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPerformanceDiagram_Click;
				if (_cmdPerformanceDiagram != null)
				{
					_cmdPerformanceDiagram.Click -= value2;
				}
				_cmdPerformanceDiagram = value;
				if (_cmdPerformanceDiagram != null)
				{
					_cmdPerformanceDiagram.Click += value2;
				}
			}
		}

		public virtual Button cmdCalcDetails
		{
			get
			{
				return _cmdCalcDetails;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCalcDetails_Click;
				if (_cmdCalcDetails != null)
				{
					_cmdCalcDetails.Click -= value2;
				}
				_cmdCalcDetails = value;
				if (_cmdCalcDetails != null)
				{
					_cmdCalcDetails.Click += value2;
				}
			}
		}

		public virtual Button cmdInitialDesign
		{
			get
			{
				return _cmdInitialDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdInitialDesign_Click;
				if (_cmdInitialDesign != null)
				{
					_cmdInitialDesign.Click -= value2;
				}
				_cmdInitialDesign = value;
				if (_cmdInitialDesign != null)
				{
					_cmdInitialDesign.Click += value2;
				}
			}
		}

		public virtual Button cmdGeometryOptimize
		{
			get
			{
				return _cmdGeometryOptimize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdGeomeryOptimize_Click;
				if (_cmdGeometryOptimize != null)
				{
					_cmdGeometryOptimize.Click -= value2;
				}
				_cmdGeometryOptimize = value;
				if (_cmdGeometryOptimize != null)
				{
					_cmdGeometryOptimize.Click += value2;
				}
			}
		}

		public virtual Button cmdSetDefaultInternals
		{
			get
			{
				return _cmdSetDefaultInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSetDefaultInternals_Click;
				if (_cmdSetDefaultInternals != null)
				{
					_cmdSetDefaultInternals.Click -= value2;
				}
				_cmdSetDefaultInternals = value;
				if (_cmdSetDefaultInternals != null)
				{
					_cmdSetDefaultInternals.Click += value2;
				}
			}
		}

		public virtual ListBox lstWarnings
		{
			get
			{
				return _lstWarnings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = lstWarnings_MouseMove;
				if (_lstWarnings != null)
				{
					_lstWarnings.MouseMove -= value2;
				}
				_lstWarnings = value;
				if (_lstWarnings != null)
				{
					_lstWarnings.MouseMove += value2;
				}
			}
		}

		public virtual PictureBox imgWarning
		{
			get
			{
				return _imgWarning;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgWarning = value;
			}
		}

		public virtual Panel fraWarnings
		{
			get
			{
				return _fraWarnings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraWarnings = value;
			}
		}

		public virtual Panel fraButtons
		{
			get
			{
				return _fraButtons;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraButtons = value;
			}
		}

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

		public virtual Button cmdShowCaseWithDifferentGeometry
		{
			get
			{
				return _cmdShowCaseWithDifferentGeometry;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdShowCaseWithDifferentGeometry_Click;
				if (_cmdShowCaseWithDifferentGeometry != null)
				{
					_cmdShowCaseWithDifferentGeometry.Click -= value2;
				}
				_cmdShowCaseWithDifferentGeometry = value;
				if (_cmdShowCaseWithDifferentGeometry != null)
				{
					_cmdShowCaseWithDifferentGeometry.Click += value2;
				}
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

		public virtual Panel fraShellBottom
		{
			get
			{
				return _fraShellBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraShellBottom = value;
			}
		}

		public virtual Panel fraVaporTunnel
		{
			get
			{
				return _fraVaporTunnel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraVaporTunnel = value;
			}
		}

		public virtual Panel fraClDistance
		{
			get
			{
				return _fraClDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraClDistance = value;
			}
		}

		public virtual Panel fraAntiJumpBaffle
		{
			get
			{
				return _fraAntiJumpBaffle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraAntiJumpBaffle = value;
			}
		}

		public virtual Panel fraSpoutArea
		{
			get
			{
				return _fraSpoutArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraSpoutArea = value;
			}
		}

		public virtual Panel fraRadiusTips
		{
			get
			{
				return _fraRadiusTips;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraRadiusTips = value;
			}
		}

		public virtual Panel fraRecessedPan
		{
			get
			{
				return _fraRecessedPan;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraRecessedPan = value;
			}
		}

		public virtual Panel fraClearance
		{
			get
			{
				return _fraClearance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraClearance = value;
			}
		}

		public virtual Panel fraDcBasics
		{
			get
			{
				return _fraDcBasics;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDcBasics = value;
			}
		}

		public virtual Panel fraCartridges
		{
			get
			{
				return _fraCartridges;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCartridges = value;
			}
		}

		public virtual Panel fraValveDensity
		{
			get
			{
				return _fraValveDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraValveDensity = value;
			}
		}

		public virtual Panel fraValveThickness
		{
			get
			{
				return _fraValveThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraValveThickness = value;
			}
		}

		public virtual Panel fraMaterial
		{
			get
			{
				return _fraMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraMaterial = value;
			}
		}

		public virtual CheckBox chkAntiJumpBaffleOffCenter
		{
			get
			{
				return _chkAntiJumpBaffleOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkAntiJumpBaffleOffCenter = value;
			}
		}

		public virtual CheckBox chkAntijumpBaffleCenter
		{
			get
			{
				return _chkAntijumpBaffleCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkAntijumpBaffleCenter = value;
			}
		}

		public virtual Label lblAntiJumpBaffle
		{
			get
			{
				return _lblAntiJumpBaffle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblAntiJumpBaffle = value;
			}
		}

		public virtual TextBox txtDCInletWeirHeightSide
		{
			get
			{
				return _txtDCInletWeirHeightSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCInletWeirHeightSide = value;
			}
		}

		public virtual TextBox txtDCInletWeirHeightCenter
		{
			get
			{
				return _txtDCInletWeirHeightCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCInletWeirHeightCenter = value;
			}
		}

		public virtual TextBox txtDCInletWeirHeightOffCenter
		{
			get
			{
				return _txtDCInletWeirHeightOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCInletWeirHeightOffCenter = value;
			}
		}

		public virtual TextBox txtDCClearanceLengthCenter
		{
			get
			{
				return _txtDCClearanceLengthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceLengthCenter = value;
			}
		}

		public virtual TextBox txtDCClearanceLengthOffCenter
		{
			get
			{
				return _txtDCClearanceLengthOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceLengthOffCenter = value;
			}
		}

		public virtual TextBox txtDCClearanceLengthOffCenterOutboard
		{
			get
			{
				return _txtDCClearanceLengthOffCenterOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceLengthOffCenterOutboard = value;
			}
		}

		public virtual TextBox txtDCClearanceLengthSide
		{
			get
			{
				return _txtDCClearanceLengthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceLengthSide = value;
			}
		}

		public virtual TextBox txtDCClearanceBlankingSide
		{
			get
			{
				return _txtDCClearanceBlankingSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceBlankingSide = value;
			}
		}

		public virtual TextBox txtDCClearanceBlankingOffCenterOutboard
		{
			get
			{
				return _txtDCClearanceBlankingOffCenterOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceBlankingOffCenterOutboard = value;
			}
		}

		public virtual TextBox txtDCClearanceBlankingOffCenter
		{
			get
			{
				return _txtDCClearanceBlankingOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceBlankingOffCenter = value;
			}
		}

		public virtual TextBox txtDCClearanceBlankingCenter
		{
			get
			{
				return _txtDCClearanceBlankingCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCClearanceBlankingCenter = value;
			}
		}

		public virtual Label lblDCInletWeirHeight
		{
			get
			{
				return _lblDCInletWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCInletWeirHeight = value;
			}
		}

		public virtual Label lblDCClearanceLength
		{
			get
			{
				return _lblDCClearanceLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCClearanceLength = value;
			}
		}

		public virtual Label lblDCClearanceBlanking
		{
			get
			{
				return _lblDCClearanceBlanking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCClearanceBlanking = value;
			}
		}

		public virtual TextBox txtDCBottomWithCenter
		{
			get
			{
				return _txtDCBottomWithCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCBottomWithCenter = value;
			}
		}

		public virtual TextBox txtDCBottomWithSide
		{
			get
			{
				return _txtDCBottomWithSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCBottomWithSide = value;
			}
		}

		public virtual TextBox txtDCOutletWeirLengthOffCenter
		{
			get
			{
				return _txtDCOutletWeirLengthOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirLengthOffCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirLengthOffCenterOutboard
		{
			get
			{
				return _txtDCOutletWeirLengthOffCenterOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirLengthOffCenterOutboard = value;
			}
		}

		public virtual TextBox txtDCUnderflowClearanceOffCenter
		{
			get
			{
				return _txtDCUnderflowClearanceOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCUnderflowClearanceOffCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirHeightOffCenter
		{
			get
			{
				return _txtDCOutletWeirHeightOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirHeightOffCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirPicketingSide
		{
			get
			{
				return _txtDCOutletWeirPicketingSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirPicketingSide = value;
			}
		}

		public virtual TextBox txtDCOutletWeirPicketingCenter
		{
			get
			{
				return _txtDCOutletWeirPicketingCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirPicketingCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirPicketingOffCenter
		{
			get
			{
				return _txtDCOutletWeirPicketingOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirPicketingOffCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirPicketingOffCenterOutboard
		{
			get
			{
				return _txtDCOutletWeirPicketingOffCenterOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirPicketingOffCenterOutboard = value;
			}
		}

		public virtual TextBox txtDCOutletWeirLengthSide
		{
			get
			{
				return _txtDCOutletWeirLengthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirLengthSide = value;
			}
		}

		public virtual TextBox txtDCOutletWeirLengthCenter
		{
			get
			{
				return _txtDCOutletWeirLengthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirLengthCenter = value;
			}
		}

		public virtual TextBox txtDCBottomWithOffCenter
		{
			get
			{
				return _txtDCBottomWithOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCBottomWithOffCenter = value;
			}
		}

		public virtual TextBox txtDCTopWidthOffCenter
		{
			get
			{
				return _txtDCTopWidthOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCTopWidthOffCenter = value;
			}
		}

		public virtual TextBox txtDCTopWidthCenter
		{
			get
			{
				return _txtDCTopWidthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCTopWidthCenter = value;
			}
		}

		public virtual TextBox txtDCUnderflowClearanceCenter
		{
			get
			{
				return _txtDCUnderflowClearanceCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCUnderflowClearanceCenter = value;
			}
		}

		public virtual TextBox txtDCOutletWeirHeightCenter
		{
			get
			{
				return _txtDCOutletWeirHeightCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirHeightCenter = value;
			}
		}

		public virtual TextBox txtDCTopWidthSide
		{
			get
			{
				return _txtDCTopWidthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCTopWidthSide = value;
			}
		}

		public virtual TextBox txtDCUnderflowClearanceSide
		{
			get
			{
				return _txtDCUnderflowClearanceSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCUnderflowClearanceSide = value;
			}
		}

		public virtual TextBox txtDCOutletWeirHeightSide
		{
			get
			{
				return _txtDCOutletWeirHeightSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCOutletWeirHeightSide = value;
			}
		}

		public virtual Label lblDCOutletWeirPicketing
		{
			get
			{
				return _lblDCOutletWeirPicketing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCOutletWeirPicketing = value;
			}
		}

		public virtual Label lblDCOutletWeirLength
		{
			get
			{
				return _lblDCOutletWeirLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCOutletWeirLength = value;
			}
		}

		public virtual Label lblInboardOutboard
		{
			get
			{
				return _lblInboardOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblInboardOutboard = value;
			}
		}

		public virtual Label lblDcBottomWidth
		{
			get
			{
				return _lblDcBottomWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDcBottomWidth = value;
			}
		}

		public virtual Label lblDCTopWidth
		{
			get
			{
				return _lblDCTopWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCTopWidth = value;
			}
		}

		public virtual Label lblDCOutletWeirHeight
		{
			get
			{
				return _lblDCOutletWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCOutletWeirHeight = value;
			}
		}

		public virtual Label lblDcClearanceHeight
		{
			get
			{
				return _lblDcClearanceHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDcClearanceHeight = value;
			}
		}

		public virtual Label lblSide
		{
			get
			{
				return _lblSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSide = value;
			}
		}

		public virtual Label lblCenter
		{
			get
			{
				return _lblCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCenter = value;
			}
		}

		public virtual Label lblOffCenter
		{
			get
			{
				return _lblOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffCenter = value;
			}
		}

		public virtual CheckBox chkBaffleBar
		{
			get
			{
				return _chkBaffleBar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkBaffleBar = value;
			}
		}

		public virtual CheckBox chkVaporTunnel
		{
			get
			{
				return _chkVaporTunnel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkVaporTunnel = value;
			}
		}

		public virtual CheckBox chkCLDistanceLinked
		{
			get
			{
				return _chkCLDistanceLinked;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkCLDistanceLinked_CheckStateChanged;
				if (_chkCLDistanceLinked != null)
				{
					_chkCLDistanceLinked.CheckStateChanged -= value2;
				}
				_chkCLDistanceLinked = value;
				if (_chkCLDistanceLinked != null)
				{
					_chkCLDistanceLinked.CheckStateChanged += value2;
				}
			}
		}

		public virtual TextBox txtOffCenterDistanceBtm
		{
			get
			{
				return _txtOffCenterDistanceBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterDistanceBtm = value;
			}
		}

		public virtual TextBox txtOffCenterDistanceTop
		{
			get
			{
				return _txtOffCenterDistanceTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterDistanceTop = value;
			}
		}

		public virtual Label lblOffCenterDistance
		{
			get
			{
				return _lblOffCenterDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffCenterDistance = value;
			}
		}

		public virtual Button cmdSpoutAreaDesign
		{
			get
			{
				return _cmdSpoutAreaDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSpoutAreaDesign_Click;
				if (_cmdSpoutAreaDesign != null)
				{
					_cmdSpoutAreaDesign.Click -= value2;
				}
				_cmdSpoutAreaDesign = value;
				if (_cmdSpoutAreaDesign != null)
				{
					_cmdSpoutAreaDesign.Click += value2;
				}
			}
		}

		public virtual Label txtSpoutAreaOffCenter
		{
			get
			{
				return _txtSpoutAreaOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSpoutAreaOffCenter = value;
			}
		}

		public virtual Label txtSpoutAreaCenter
		{
			get
			{
				return _txtSpoutAreaCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSpoutAreaCenter = value;
			}
		}

		public virtual Label txtSpoutAreaSide
		{
			get
			{
				return _txtSpoutAreaSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSpoutAreaSide = value;
			}
		}

		public virtual Label lblSpoutArea
		{
			get
			{
				return _lblSpoutArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSpoutArea = value;
			}
		}

		public virtual CheckBox chkRadiusTipsOffCenter
		{
			get
			{
				return _chkRadiusTipsOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkRadiusTipsOffCenter = value;
			}
		}

		public virtual CheckBox chkRadiusTipsCenter
		{
			get
			{
				return _chkRadiusTipsCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkRadiusTipsCenter = value;
			}
		}

		public virtual CheckBox chkRadiusTipsSide
		{
			get
			{
				return _chkRadiusTipsSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkRadiusTipsSide = value;
			}
		}

		public virtual Label lblRadiusTips
		{
			get
			{
				return _lblRadiusTips;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRadiusTips = value;
			}
		}

		public virtual TextBox txtDCRecessedPanWidthSide
		{
			get
			{
				return _txtDCRecessedPanWidthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanWidthSide = value;
			}
		}

		public virtual TextBox txtDCRecessedPanWidthCenter
		{
			get
			{
				return _txtDCRecessedPanWidthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanWidthCenter = value;
			}
		}

		public virtual TextBox txtDCRecessedPanWidthOffCenter
		{
			get
			{
				return _txtDCRecessedPanWidthOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanWidthOffCenter = value;
			}
		}

		public virtual TextBox txtDCRecessedPanDepthOffCenter
		{
			get
			{
				return _txtDCRecessedPanDepthOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanDepthOffCenter = value;
			}
		}

		public virtual TextBox txtDCRecessedPanDepthCenter
		{
			get
			{
				return _txtDCRecessedPanDepthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanDepthCenter = value;
			}
		}

		public virtual TextBox txtDCRecessedPanDepthSide
		{
			get
			{
				return _txtDCRecessedPanDepthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCRecessedPanDepthSide = value;
			}
		}

		public virtual Label lblDCRecessedPanWidth
		{
			get
			{
				return _lblDCRecessedPanWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCRecessedPanWidth = value;
			}
		}

		public virtual Label lblDcRecPanDepth
		{
			get
			{
				return _lblDcRecPanDepth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDcRecPanDepth = value;
			}
		}

		public virtual Button cmdSetRecommendedCartridgeIndex
		{
			get
			{
				return _cmdSetRecommendedCartridgeIndex;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSetRecommendedCartridgeIndex_Click;
				if (_cmdSetRecommendedCartridgeIndex != null)
				{
					_cmdSetRecommendedCartridgeIndex.Click -= value2;
				}
				_cmdSetRecommendedCartridgeIndex = value;
				if (_cmdSetRecommendedCartridgeIndex != null)
				{
					_cmdSetRecommendedCartridgeIndex.Click += value2;
				}
			}
		}

		public virtual ComboBox cboCartridgeIndex
		{
			get
			{
				return _cboCartridgeIndex;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboCartridgeIndex = value;
			}
		}

		public virtual Button cmdPkgDetailWindow
		{
			get
			{
				return _cmdPkgDetailWindow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPkgDetailWindow_Click;
				if (_cmdPkgDetailWindow != null)
				{
					_cmdPkgDetailWindow.Click -= value2;
				}
				_cmdPkgDetailWindow = value;
				if (_cmdPkgDetailWindow != null)
				{
					_cmdPkgDetailWindow.Click += value2;
				}
			}
		}

		public virtual Label lblIndex
		{
			get
			{
				return _lblIndex;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblIndex = value;
			}
		}

		public virtual Label lblPkgMinValue
		{
			get
			{
				return _lblPkgMinValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPkgMinValue = value;
			}
		}

		public virtual Label lblPkgMaxValue
		{
			get
			{
				return _lblPkgMaxValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPkgMaxValue = value;
			}
		}

		public virtual GroupBox framePkgTrays
		{
			get
			{
				return _framePkgTrays;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_framePkgTrays = value;
			}
		}

		public virtual ComboBox cboWeirType
		{
			get
			{
				return _cboWeirType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboWeirType = value;
			}
		}

		public virtual ComboBox cboDowncomerType
		{
			get
			{
				return _cboDowncomerType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboDowncomerType = value;
			}
		}

		public virtual Label lblWeirType
		{
			get
			{
				return _lblWeirType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeirType = value;
			}
		}

		public virtual Label lblValveDensity
		{
			get
			{
				return _lblValveDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValveDensity = value;
			}
		}

		public virtual Label lblDOWNCOMER_TYPE
		{
			get
			{
				return _lblDOWNCOMER_TYPE;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDOWNCOMER_TYPE = value;
			}
		}

		public virtual Label lblValve_Density
		{
			get
			{
				return _lblValve_Density;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValve_Density = value;
			}
		}

		public virtual TextBox txtValveThickness
		{
			get
			{
				return _txtValveThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtValveThickness = value;
			}
		}

		public virtual Label lblValve_Thickness
		{
			get
			{
				return _lblValve_Thickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValve_Thickness = value;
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

		public virtual Button cmdValveType
		{
			get
			{
				return _cmdValveType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdValveType_Click;
				if (_cmdValveType != null)
				{
					_cmdValveType.Click -= value2;
				}
				_cmdValveType = value;
				if (_cmdValveType != null)
				{
					_cmdValveType.Click += value2;
				}
			}
		}

		public virtual TextBox txtTrayThickness
		{
			get
			{
				return _txtTrayThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTrayThickness = value;
			}
		}

		public virtual ComboBox cboNumberOfPasses
		{
			get
			{
				return _cboNumberOfPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboNumberOfPasses_Enter;
				if (_cboNumberOfPasses != null)
				{
					_cboNumberOfPasses.Enter -= value2;
				}
				_cboNumberOfPasses = value;
				if (_cboNumberOfPasses != null)
				{
					_cboNumberOfPasses.Enter += value2;
				}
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

		public virtual ExtendedCombobox cboTrayType
		{
			get
			{
				return _cboTrayType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboTrayType = value;
			}
		}

		public virtual TextBox txtTraySpacing
		{
			get
			{
				return _txtTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTraySpacing = value;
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

		public virtual Label lblNoOfPasses
		{
			get
			{
				return _lblNoOfPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNoOfPasses = value;
			}
		}

		public virtual Label lblTrayType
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

		public virtual Label lblTraySpacing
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

		public virtual Label lblTrayThickness
		{
			get
			{
				return _lblTrayThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTrayThickness = value;
			}
		}

		public virtual Label lblMaterial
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

		public virtual Panel fraTrayInputArea
		{
			get
			{
				return _fraTrayInputArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraTrayInputArea = value;
			}
		}

		public virtual GroupBox gbSeparatorLine
		{
			get
			{
				return _gbSeparatorLine;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_gbSeparatorLine = value;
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

		public virtual TextBox txtNumberOfTrays
		{
			get
			{
				return _txtNumberOfTrays;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNumberOfTrays = value;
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

		public virtual Label LabelNumTrays
		{
			get
			{
				return _LabelNumTrays;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelNumTrays = value;
			}
		}

		public virtual Panel fraCOmmonDataArea
		{
			get
			{
				return _fraCOmmonDataArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCOmmonDataArea = value;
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

		public virtual Label lblNTSReq
		{
			get
			{
				return _lblNTSReq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNTSReq = value;
			}
		}

		public virtual Label lblEfficency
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

		internal virtual Panel pnlTop
		{
			get
			{
				return _pnlTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlTop = value;
			}
		}

		internal virtual Panel pnlButtonsAndWarnings
		{
			get
			{
				return _pnlButtonsAndWarnings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlButtonsAndWarnings = value;
			}
		}

		internal virtual Panel pnlCenter
		{
			get
			{
				return _pnlCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlCenter = value;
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

		public virtual Button cmdValveDesign
		{
			get
			{
				return _cmdValveDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdValveDesign_Click;
				if (_cmdValveDesign != null)
				{
					_cmdValveDesign.Click -= value2;
				}
				_cmdValveDesign = value;
				if (_cmdValveDesign != null)
				{
					_cmdValveDesign.Click += value2;
				}
			}
		}

		public virtual Label lblValveThicknessDetailed
		{
			get
			{
				return _lblValveThicknessDetailed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = lblValveThicknessDetailed_Click;
				if (_lblValveThicknessDetailed != null)
				{
					_lblValveThicknessDetailed.Click -= value2;
				}
				_lblValveThicknessDetailed = value;
				if (_lblValveThicknessDetailed != null)
				{
					_lblValveThicknessDetailed.Click += value2;
				}
			}
		}

		public virtual Button cmdDcCustomDesign
		{
			get
			{
				return _cmdDcCustomDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDcCustomDesign_Click;
				if (_cmdDcCustomDesign != null)
				{
					_cmdDcCustomDesign.Click -= value2;
				}
				_cmdDcCustomDesign = value;
				if (_cmdDcCustomDesign != null)
				{
					_cmdDcCustomDesign.Click += value2;
				}
			}
		}

		public virtual Button cmdSweptBackDesign
		{
			get
			{
				return _cmdSweptBackDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSideDcWeirType_Click;
				if (_cmdSweptBackDesign != null)
				{
					_cmdSweptBackDesign.Click -= value2;
				}
				_cmdSweptBackDesign = value;
				if (_cmdSweptBackDesign != null)
				{
					_cmdSweptBackDesign.Click += value2;
				}
			}
		}

		public virtual ComboBox cboNumberOfDowncomers
		{
			get
			{
				return _cboNumberOfDowncomers;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboNumberOfDowncomers = value;
			}
		}

		public virtual Label lblTargetCSA
		{
			get
			{
				return _lblTargetCSA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTargetCSA = value;
			}
		}

		public virtual Label lblNumberOfCsa
		{
			get
			{
				return _lblNumberOfCsa;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfCsa = value;
			}
		}

		public virtual TextBox txtSlotHeight
		{
			get
			{
				return _txtSlotHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSlotHeight = value;
			}
		}

		public virtual Label lblShellBottomWidthValue
		{
			get
			{
				return _lblShellBottomWidthValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellBottomWidthValue = value;
			}
		}

		public virtual Label lblShellBottomWidthLabel
		{
			get
			{
				return _lblShellBottomWidthLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellBottomWidthLabel = value;
			}
		}

		public virtual Label lblShellTopWidthValue
		{
			get
			{
				return _lblShellTopWidthValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellTopWidthValue = value;
			}
		}

		public virtual Label lblShellTopWidthLabel
		{
			get
			{
				return _lblShellTopWidthLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellTopWidthLabel = value;
			}
		}

		public virtual TextBox txtCsHeight
		{
			get
			{
				return _txtCsHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCsHeight = value;
			}
		}

		public virtual Label lblCsHeight
		{
			get
			{
				return _lblCsHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCsHeight = value;
			}
		}

		public virtual TextBox txtWeirHeight
		{
			get
			{
				return _txtWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtWeirHeight = value;
			}
		}

		public virtual Label lblWeirHeight
		{
			get
			{
				return _lblWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeirHeight = value;
			}
		}

		public virtual Label lblShellSpoutAreaValue
		{
			get
			{
				return _lblShellSpoutAreaValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellSpoutAreaValue = value;
			}
		}

		public virtual Label lblShellSpoutAreaLabel
		{
			get
			{
				return _lblShellSpoutAreaLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblShellSpoutAreaLabel = value;
			}
		}

		public virtual TextBox txtTargetCsa
		{
			get
			{
				return _txtTargetCsa;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTargetCsa = value;
			}
		}

		public virtual Label lblNumberOfSlots
		{
			get
			{
				return _lblNumberOfSlots;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfSlots = value;
			}
		}

		internal virtual ctlTrayResult CtlTrayResult
		{
			get
			{
				return _CtlTrayResult;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayResult.SelectedTrayCaseChangedEventHandler obj = ctlTrayResult_SelectedTrayCaseChanged;
				ctlTrayResult.CaculationRequieredEventHandler obj2 = CalculateAfterEvent;
				if (_CtlTrayResult != null)
				{
					_CtlTrayResult.SelectedTrayCaseChanged -= obj;
					_CtlTrayResult.CaculationRequiered -= obj2;
				}
				_CtlTrayResult = value;
				if (_CtlTrayResult != null)
				{
					_CtlTrayResult.SelectedTrayCaseChanged += obj;
					_CtlTrayResult.CaculationRequiered += obj2;
				}
			}
		}

		public virtual Panel fraZBar
		{
			get
			{
				return _fraZBar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraZBar = value;
			}
		}

		public virtual Button cmdZBarDesign
		{
			get
			{
				return _cmdZBarDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdZBarDesign_Click;
				if (_cmdZBarDesign != null)
				{
					_cmdZBarDesign.Click -= value2;
				}
				_cmdZBarDesign = value;
				if (_cmdZBarDesign != null)
				{
					_cmdZBarDesign.Click += value2;
				}
			}
		}

		public virtual CheckBox chkZBar
		{
			get
			{
				return _chkZBar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkZBar_CheckStateChanged;
				if (_chkZBar != null)
				{
					_chkZBar.CheckStateChanged -= value2;
				}
				_chkZBar = value;
				if (_chkZBar != null)
				{
					_chkZBar.CheckStateChanged += value2;
				}
			}
		}

		public virtual Label lblZ_Bar
		{
			get
			{
				return _lblZ_Bar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblZ_Bar = value;
			}
		}

		internal virtual Panel fraTrayType
		{
			get
			{
				return _fraTrayType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraTrayType = value;
			}
		}

		internal virtual Panel fraPasses
		{
			get
			{
				return _fraPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPasses = value;
			}
		}

		internal virtual Panel fraSideDcWeir
		{
			get
			{
				return _fraSideDcWeir;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraSideDcWeir = value;
			}
		}

		internal virtual Panel fraDcType
		{
			get
			{
				return _fraDcType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDcType = value;
			}
		}

		internal virtual Panel fraShellMiddle
		{
			get
			{
				return _fraShellMiddle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraShellMiddle = value;
			}
		}

		public virtual TextBox txtNumberOfSlots
		{
			get
			{
				return _txtNumberOfSlots;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNumberOfSlots = value;
			}
		}

		public virtual Label lblSlotHeight
		{
			get
			{
				return _lblSlotHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSlotHeight = value;
			}
		}

		public virtual ComboBox cboSlotType
		{
			get
			{
				return _cboSlotType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSlotType = value;
			}
		}

		public virtual Label lblSlotType
		{
			get
			{
				return _lblSlotType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSlotType = value;
			}
		}

		internal virtual Panel fraShellTop
		{
			get
			{
				return _fraShellTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraShellTop = value;
			}
		}

		internal virtual Panel fraShellMiddleHifi
		{
			get
			{
				return _fraShellMiddleHifi;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraShellMiddleHifi = value;
			}
		}

		internal virtual Panel fraOpeningsDC
		{
			get
			{
				return _fraOpeningsDC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraOpeningsDC = value;
			}
		}

		public virtual TextBox txtOpenArea
		{
			get
			{
				return _txtOpenArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOpenArea = value;
			}
		}

		public virtual TextBox txtNumberOfPerforations
		{
			get
			{
				return _txtNumberOfPerforations;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNumberOfPerforations = value;
			}
		}

		public virtual ExtendedCombobox cboValveLift
		{
			get
			{
				return _cboValveLift;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboValveLift = value;
			}
		}

		public virtual Label lblOpenArea
		{
			get
			{
				return _lblOpenArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenArea = value;
			}
		}

		public virtual Label lblOpenings
		{
			get
			{
				return _lblOpenings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenings = value;
			}
		}

		public virtual Label lblValveLift
		{
			get
			{
				return _lblValveLift;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValveLift = value;
			}
		}

		internal virtual Panel fraInstallDirection
		{
			get
			{
				return _fraInstallDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraInstallDirection = value;
			}
		}

		public virtual Label lblInstallDirection
		{
			get
			{
				return _lblInstallDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblInstallDirection = value;
			}
		}

		internal virtual Panel fraHoles
		{
			get
			{
				return _fraHoles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraHoles = value;
			}
		}

		internal virtual ComboBox cboHoleDiameter
		{
			get
			{
				return _cboHoleDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboHoleDiameter = value;
			}
		}

		public virtual Label lblHoleDiameter
		{
			get
			{
				return _lblHoleDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHoleDiameter = value;
			}
		}

		internal virtual ComboBox cboInstallDirection
		{
			get
			{
				return _cboInstallDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboInstallDirection = value;
			}
		}

		internal virtual Label lblNumberOfHoles
		{
			get
			{
				return _lblNumberOfHoles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfHoles = value;
			}
		}

		public virtual TextBox txtNumberOfHoles
		{
			get
			{
				return _txtNumberOfHoles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNumberOfHoles = value;
			}
		}

		internal virtual Panel fraBaffleGeometry
		{
			get
			{
				return _fraBaffleGeometry;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraBaffleGeometry = value;
			}
		}

		public virtual TextBox txtWeirHeightBaffle
		{
			get
			{
				return _txtWeirHeightBaffle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtWeirHeightBaffle = value;
			}
		}

		internal virtual Label lblWeirHeightBaffle
		{
			get
			{
				return _lblWeirHeightBaffle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeirHeightBaffle = value;
			}
		}

		internal virtual Panel pnlBaffleGeometryWidths
		{
			get
			{
				return _pnlBaffleGeometryWidths;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBaffleGeometryWidths = value;
			}
		}

		public virtual TextBox txtBaffleWidthA
		{
			get
			{
				return _txtBaffleWidthA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBaffleWidthA = value;
			}
		}

		internal virtual Label lblBaffleWidthA
		{
			get
			{
				return _lblBaffleWidthA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBaffleWidthA = value;
			}
		}

		internal virtual Panel pnlBaffleGeometryWeirHeight
		{
			get
			{
				return _pnlBaffleGeometryWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBaffleGeometryWeirHeight = value;
			}
		}

		public virtual TextBox txtBaffleWidthE
		{
			get
			{
				return _txtBaffleWidthE;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBaffleWidthE = value;
			}
		}

		internal virtual Label lblBaffleWidthE
		{
			get
			{
				return _lblBaffleWidthE;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBaffleWidthE = value;
			}
		}

		public virtual TextBox txtBaffleWidthD
		{
			get
			{
				return _txtBaffleWidthD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBaffleWidthD = value;
			}
		}

		internal virtual Label lblBaffleWidthD
		{
			get
			{
				return _lblBaffleWidthD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBaffleWidthD = value;
			}
		}

		public virtual TextBox txtBaffleWidthC
		{
			get
			{
				return _txtBaffleWidthC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBaffleWidthC = value;
			}
		}

		internal virtual Label lblBaffleWidthC
		{
			get
			{
				return _lblBaffleWidthC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBaffleWidthC = value;
			}
		}

		public virtual TextBox txtBaffleWidthB
		{
			get
			{
				return _txtBaffleWidthB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBaffleWidthB = value;
			}
		}

		internal virtual Label lblBaffleWidthB
		{
			get
			{
				return _lblBaffleWidthB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBaffleWidthB = value;
			}
		}

		internal virtual Panel pnlBaffleGeometryOffsets
		{
			get
			{
				return _pnlBaffleGeometryOffsets;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBaffleGeometryOffsets = value;
			}
		}

		public virtual TextBox txtOffsetH
		{
			get
			{
				return _txtOffsetH;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffsetH = value;
			}
		}

		internal virtual Label lblOffsetH
		{
			get
			{
				return _lblOffsetH;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffsetH = value;
			}
		}

		public virtual TextBox txtOffsetG
		{
			get
			{
				return _txtOffsetG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffsetG = value;
			}
		}

		internal virtual Label lblOffsetG
		{
			get
			{
				return _lblOffsetG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffsetG = value;
			}
		}

		public virtual TextBox txtOffsetF
		{
			get
			{
				return _txtOffsetF;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffsetF = value;
			}
		}

		internal virtual Label lblOffsetF
		{
			get
			{
				return _lblOffsetF;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffsetF = value;
			}
		}

		internal virtual Panel pnlBaffleGeometryOpenArea
		{
			get
			{
				return _pnlBaffleGeometryOpenArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBaffleGeometryOpenArea = value;
			}
		}

		internal virtual Label lblOpenAreaOdd
		{
			get
			{
				return _lblOpenAreaOdd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenAreaOdd = value;
			}
		}

		internal virtual Label lblOpenAreaEven
		{
			get
			{
				return _lblOpenAreaEven;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenAreaEven = value;
			}
		}

		public virtual Panel fraBaffleHoleDensity
		{
			get
			{
				return _fraBaffleHoleDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraBaffleHoleDensity = value;
			}
		}

		public virtual Label lblHoleDensityValue
		{
			get
			{
				return _lblHoleDensityValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHoleDensityValue = value;
			}
		}

		public virtual Label lblHoleDensity
		{
			get
			{
				return _lblHoleDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHoleDensity = value;
			}
		}

		public virtual Label lblHolePercentValue
		{
			get
			{
				return _lblHolePercentValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHolePercentValue = value;
			}
		}

		public virtual Label lblHolePercent
		{
			get
			{
				return _lblHolePercent;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHolePercent = value;
			}
		}

		public virtual Label lblOpenAreaOddValue
		{
			get
			{
				return _lblOpenAreaOddValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenAreaOddValue = value;
			}
		}

		public virtual Label lblOpenAreaEvenValue
		{
			get
			{
				return _lblOpenAreaEvenValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenAreaEvenValue = value;
			}
		}

		public virtual Panel fraBaffleCurtainArea
		{
			get
			{
				return _fraBaffleCurtainArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraBaffleCurtainArea = value;
			}
		}

		public virtual Label lblCurtainAreaOddValue
		{
			get
			{
				return _lblCurtainAreaOddValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCurtainAreaOddValue = value;
			}
		}

		public virtual Label lblCurtainAreaOdd
		{
			get
			{
				return _lblCurtainAreaOdd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCurtainAreaOdd = value;
			}
		}

		public virtual Label lblCurtainAreaEvenValue
		{
			get
			{
				return _lblCurtainAreaEvenValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCurtainAreaEvenValue = value;
			}
		}

		public virtual Label lblCurtainAreaEven
		{
			get
			{
				return _lblCurtainAreaEven;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCurtainAreaEven = value;
			}
		}

		internal virtual Button cmdBaffleOverview
		{
			get
			{
				return _cmdBaffleOverview;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdBaffleOverview_Click;
				if (_cmdBaffleOverview != null)
				{
					_cmdBaffleOverview.Click -= value2;
				}
				_cmdBaffleOverview = value;
				if (_cmdBaffleOverview != null)
				{
					_cmdBaffleOverview.Click += value2;
				}
			}
		}

		internal virtual Button cmdBaffleDefaults
		{
			get
			{
				return _cmdBaffleDefaults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdBaffleDefaults_Click;
				if (_cmdBaffleDefaults != null)
				{
					_cmdBaffleDefaults.Click -= value2;
				}
				_cmdBaffleDefaults = value;
				if (_cmdBaffleDefaults != null)
				{
					_cmdBaffleDefaults.Click += value2;
				}
			}
		}

		public virtual Panel fraTowerArea
		{
			get
			{
				return _fraTowerArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraTowerArea = value;
			}
		}

		public virtual Label lblTowerAreaValue
		{
			get
			{
				return _lblTowerAreaValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTowerAreaValue = value;
			}
		}

		public virtual Label lblTowerArea
		{
			get
			{
				return _lblTowerArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTowerArea = value;
			}
		}

		public virtual Panel fraBaffleOverlap
		{
			get
			{
				return _fraBaffleOverlap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraBaffleOverlap = value;
			}
		}

		public virtual Label lblOverlapAreaValue
		{
			get
			{
				return _lblOverlapAreaValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOverlapAreaValue = value;
			}
		}

		public virtual Label lblOverlapArea
		{
			get
			{
				return _lblOverlapArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOverlapArea = value;
			}
		}

		internal virtual Button cmdDefaultsDoubleflow
		{
			get
			{
				return _cmdDefaultsDoubleflow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDefaultsDoubleflow_Click;
				if (_cmdDefaultsDoubleflow != null)
				{
					_cmdDefaultsDoubleflow.Click -= value2;
				}
				_cmdDefaultsDoubleflow = value;
				if (_cmdDefaultsDoubleflow != null)
				{
					_cmdDefaultsDoubleflow.Click += value2;
				}
			}
		}

		public virtual Panel fraPushValves_
		{
			get
			{
				return _fraPushValves_;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPushValves_ = value;
			}
		}

		public virtual Button cmdPushValvesDesign
		{
			get
			{
				return _cmdPushValvesDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPushValvesDesign_Click;
				if (_cmdPushValvesDesign != null)
				{
					_cmdPushValvesDesign.Click -= value2;
				}
				_cmdPushValvesDesign = value;
				if (_cmdPushValvesDesign != null)
				{
					_cmdPushValvesDesign.Click += value2;
				}
			}
		}

		public virtual CheckBox chkPushValves
		{
			get
			{
				return _chkPushValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkPushValves_CheckStateChanged;
				if (_chkPushValves != null)
				{
					_chkPushValves.CheckStateChanged -= value2;
				}
				_chkPushValves = value;
				if (_chkPushValves != null)
				{
					_chkPushValves.CheckStateChanged += value2;
				}
			}
		}

		public virtual Label lblPushValves_
		{
			get
			{
				return _lblPushValves_;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPushValves_ = value;
			}
		}

		internal virtual Label lblPushValvesInfo
		{
			get
			{
				return _lblPushValvesInfo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPushValvesInfo = value;
			}
		}

		private virtual frmSwept mSweptBackWeirForm
		{
			get
			{
				return _mSweptBackWeirForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmSwept.ChangedEventHandler obj = mSweptBackWeirForm_Changed;
				if (_mSweptBackWeirForm != null)
				{
					_mSweptBackWeirForm.Changed -= obj;
				}
				_mSweptBackWeirForm = value;
				if (_mSweptBackWeirForm != null)
				{
					_mSweptBackWeirForm.Changed += obj;
				}
			}
		}

		private virtual frmSpoutAreaDesign mSpoutAreaDesignForm
		{
			get
			{
				return _mSpoutAreaDesignForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmSpoutAreaDesign.LockSpoutAreaFieldsEventHandler obj = mSpoutAreaDesignForm_LockSpoutAreaFields;
				frmSpoutAreaDesign.ChangedEventHandler obj2 = AfterEvent_CalculationRequired;
				if (_mSpoutAreaDesignForm != null)
				{
					_mSpoutAreaDesignForm.LockSpoutAreaFields -= obj;
					_mSpoutAreaDesignForm.Changed -= obj2;
				}
				_mSpoutAreaDesignForm = value;
				if (_mSpoutAreaDesignForm != null)
				{
					_mSpoutAreaDesignForm.LockSpoutAreaFields += obj;
					_mSpoutAreaDesignForm.Changed += obj2;
				}
			}
		}

		private virtual frmOptimizeDCSize mOptimizeDCSize
		{
			get
			{
				return _mOptimizeDCSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmOptimizeDCSize.DCSizeOptimizedEventHandler obj = mOptimizeDCSize_DCSizeOptimized;
				if (_mOptimizeDCSize != null)
				{
					_mOptimizeDCSize.DCSizeOptimized -= obj;
				}
				_mOptimizeDCSize = value;
				if (_mOptimizeDCSize != null)
				{
					_mOptimizeDCSize.DCSizeOptimized += obj;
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

		private virtual CStringGuiValue mTrayTypeGui
		{
			get
			{
				return _mTrayTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mTrayTypeGui_Click;
				if (_mTrayTypeGui != null)
				{
					_mTrayTypeGui.Click -= obj;
				}
				_mTrayTypeGui = value;
				if (_mTrayTypeGui != null)
				{
					_mTrayTypeGui.Click += obj;
				}
			}
		}

		private virtual CIntegerGuiValue mNoOfPassesGui
		{
			get
			{
				return _mNoOfPassesGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerGuiValue.ClickEventHandler obj = mNoOfPassesGui_Click;
				if (_mNoOfPassesGui != null)
				{
					_mNoOfPassesGui.Click -= obj;
				}
				_mNoOfPassesGui = value;
				if (_mNoOfPassesGui != null)
				{
					_mNoOfPassesGui.Click += obj;
				}
			}
		}

		private virtual CGUIValue mValveLiftGui
		{
			get
			{
				return _mValveLiftGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.ClickEventHandler obj = AfterEvent_CalculationRequired;
				if (_mValveLiftGui != null)
				{
					_mValveLiftGui.Click -= obj;
				}
				_mValveLiftGui = value;
				if (_mValveLiftGui != null)
				{
					_mValveLiftGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mDowncomerTypeGui
		{
			get
			{
				return _mDowncomerTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mDowncomerTypeGui_Click;
				if (_mDowncomerTypeGui != null)
				{
					_mDowncomerTypeGui.Click -= obj;
				}
				_mDowncomerTypeGui = value;
				if (_mDowncomerTypeGui != null)
				{
					_mDowncomerTypeGui.Click += obj;
				}
			}
		}

		private virtual CGUIValue mSpoutAreaSideGui
		{
			get
			{
				return _mSpoutAreaSideGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = AfterEvent_CalculationRequired;
				if (_mSpoutAreaSideGui != null)
				{
					_mSpoutAreaSideGui.CalculationRequired -= obj;
				}
				_mSpoutAreaSideGui = value;
				if (_mSpoutAreaSideGui != null)
				{
					_mSpoutAreaSideGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mSpoutAreaCenterGui
		{
			get
			{
				return _mSpoutAreaCenterGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = AfterEvent_CalculationRequired;
				if (_mSpoutAreaCenterGui != null)
				{
					_mSpoutAreaCenterGui.CalculationRequired -= obj;
				}
				_mSpoutAreaCenterGui = value;
				if (_mSpoutAreaCenterGui != null)
				{
					_mSpoutAreaCenterGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mSpoutAreaOffCenterGui
		{
			get
			{
				return _mSpoutAreaOffCenterGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = AfterEvent_CalculationRequired;
				if (_mSpoutAreaOffCenterGui != null)
				{
					_mSpoutAreaOffCenterGui.CalculationRequired -= obj;
				}
				_mSpoutAreaOffCenterGui = value;
				if (_mSpoutAreaOffCenterGui != null)
				{
					_mSpoutAreaOffCenterGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CStringGuiValue mWeirTypeGui
		{
			get
			{
				return _mWeirTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mWeirTypeGui_Click;
				if (_mWeirTypeGui != null)
				{
					_mWeirTypeGui.Click -= obj;
				}
				_mWeirTypeGui = value;
				if (_mWeirTypeGui != null)
				{
					_mWeirTypeGui.Click += obj;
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

		public CSection Section
		{
			get
			{
				return mSection;
			}
			set
			{
				mSection = value;
				SuspendLayout();
				FormAccess.FormPerformance().Hide();
				CtlTrayResult.Init(mSection);
				InitComponents();
				SetLabelTexts();
				SetDowncomerValuesEnabled();
				HandleNtsVisibility();
				ResumeLayout();
				DoCalculation();
			}
		}

		public SulcolTray TrayControl
		{
			set
			{
				mTrayControl = value;
			}
		}

		private bool IsLinked => chkCLDistanceLinked.CheckState != CheckState.Unchecked;

		public bool SuppressCalculation
		{
			get
			{
				return mSuppressCalculation;
			}
			set
			{
				mSuppressCalculation = value;
			}
		}

		public event TrayGeometryCalculationDoneEventHandler TrayGeometryCalculationDone
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				TrayGeometryCalculationDoneEvent = (TrayGeometryCalculationDoneEventHandler)Delegate.Combine(TrayGeometryCalculationDoneEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				TrayGeometryCalculationDoneEvent = (TrayGeometryCalculationDoneEventHandler)Delegate.Remove(TrayGeometryCalculationDoneEvent, value);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmTrayGeomDetails));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.txtNTS = new System.Windows.Forms.TextBox();
			this.txtEfficency = new System.Windows.Forms.TextBox();
			this.cmdPerformanceDiagram = new System.Windows.Forms.Button();
			this.cmdCalcDetails = new System.Windows.Forms.Button();
			this.cmdInitialDesign = new System.Windows.Forms.Button();
			this.cmdGeometryOptimize = new System.Windows.Forms.Button();
			this.cmdSetDefaultInternals = new System.Windows.Forms.Button();
			this.cmdShowCaseWithDifferentGeometry = new System.Windows.Forms.Button();
			this.cmdSetRecommendedCartridgeIndex = new System.Windows.Forms.Button();
			this.cmdPkgDetailWindow = new System.Windows.Forms.Button();
			this.optMaterial_AISI = new System.Windows.Forms.RadioButton();
			this.optMaterial_DIN = new System.Windows.Forms.RadioButton();
			this.cmdValveType = new System.Windows.Forms.Button();
			this.cboMaterial = new System.Windows.Forms.ComboBox();
			this.txtNumberOfTrays = new System.Windows.Forms.TextBox();
			this.txtNumberOfPerforations = new System.Windows.Forms.TextBox();
			this.txtSlotHeight = new System.Windows.Forms.TextBox();
			this.txtWeirHeight = new System.Windows.Forms.TextBox();
			this.txtCsHeight = new System.Windows.Forms.TextBox();
			this.txtTargetCsa = new System.Windows.Forms.TextBox();
			this.txtNumberOfSlots = new System.Windows.Forms.TextBox();
			this.txtFluidName = new System.Windows.Forms.TextBox();
			this.fraButtons = new System.Windows.Forms.Panel();
			this.fraWarnings = new System.Windows.Forms.Panel();
			this.lstWarnings = new System.Windows.Forms.ListBox();
			this.imgWarning = new System.Windows.Forms.PictureBox();
			this.fraCalculatedOutput = new System.Windows.Forms.GroupBox();
			this.fraInternals = new System.Windows.Forms.Panel();
			this.CtlTrayResult = new Sulzer.Sultech.Controls.ctlTrayResult();
			this.fraTrayInputArea = new System.Windows.Forms.Panel();
			this.fraTowerArea = new System.Windows.Forms.Panel();
			this.lblTowerAreaValue = new System.Windows.Forms.Label();
			this.lblTowerArea = new System.Windows.Forms.Label();
			this.fraBaffleCurtainArea = new System.Windows.Forms.Panel();
			this.lblCurtainAreaOddValue = new System.Windows.Forms.Label();
			this.lblCurtainAreaOdd = new System.Windows.Forms.Label();
			this.lblCurtainAreaEvenValue = new System.Windows.Forms.Label();
			this.lblCurtainAreaEven = new System.Windows.Forms.Label();
			this.fraBaffleHoleDensity = new System.Windows.Forms.Panel();
			this.lblHoleDensityValue = new System.Windows.Forms.Label();
			this.lblHoleDensity = new System.Windows.Forms.Label();
			this.lblHolePercentValue = new System.Windows.Forms.Label();
			this.lblHolePercent = new System.Windows.Forms.Label();
			this.fraBaffleOverlap = new System.Windows.Forms.Panel();
			this.lblOverlapAreaValue = new System.Windows.Forms.Label();
			this.lblOverlapArea = new System.Windows.Forms.Label();
			this.fraBaffleGeometry = new System.Windows.Forms.Panel();
			this.pnlBaffleGeometryOpenArea = new System.Windows.Forms.Panel();
			this.lblOpenAreaOddValue = new System.Windows.Forms.Label();
			this.lblOpenAreaEvenValue = new System.Windows.Forms.Label();
			this.lblOpenAreaOdd = new System.Windows.Forms.Label();
			this.lblOpenAreaEven = new System.Windows.Forms.Label();
			this.pnlBaffleGeometryOffsets = new System.Windows.Forms.Panel();
			this.txtOffsetH = new System.Windows.Forms.TextBox();
			this.lblOffsetH = new System.Windows.Forms.Label();
			this.txtOffsetG = new System.Windows.Forms.TextBox();
			this.lblOffsetG = new System.Windows.Forms.Label();
			this.txtOffsetF = new System.Windows.Forms.TextBox();
			this.lblOffsetF = new System.Windows.Forms.Label();
			this.pnlBaffleGeometryWidths = new System.Windows.Forms.Panel();
			this.cmdBaffleOverview = new System.Windows.Forms.Button();
			this.txtBaffleWidthE = new System.Windows.Forms.TextBox();
			this.lblBaffleWidthE = new System.Windows.Forms.Label();
			this.txtBaffleWidthD = new System.Windows.Forms.TextBox();
			this.lblBaffleWidthD = new System.Windows.Forms.Label();
			this.txtBaffleWidthC = new System.Windows.Forms.TextBox();
			this.lblBaffleWidthC = new System.Windows.Forms.Label();
			this.txtBaffleWidthB = new System.Windows.Forms.TextBox();
			this.lblBaffleWidthB = new System.Windows.Forms.Label();
			this.txtBaffleWidthA = new System.Windows.Forms.TextBox();
			this.lblBaffleWidthA = new System.Windows.Forms.Label();
			this.pnlBaffleGeometryWeirHeight = new System.Windows.Forms.Panel();
			this.cmdBaffleDefaults = new System.Windows.Forms.Button();
			this.txtWeirHeightBaffle = new System.Windows.Forms.TextBox();
			this.lblWeirHeightBaffle = new System.Windows.Forms.Label();
			this.fraHoles = new System.Windows.Forms.Panel();
			this.txtNumberOfHoles = new System.Windows.Forms.TextBox();
			this.lblNumberOfHoles = new System.Windows.Forms.Label();
			this.cboHoleDiameter = new System.Windows.Forms.ComboBox();
			this.lblHoleDiameter = new System.Windows.Forms.Label();
			this.fraInstallDirection = new System.Windows.Forms.Panel();
			this.cmdDefaultsDoubleflow = new System.Windows.Forms.Button();
			this.cboInstallDirection = new System.Windows.Forms.ComboBox();
			this.lblInstallDirection = new System.Windows.Forms.Label();
			this.fraShellBottom = new System.Windows.Forms.Panel();
			this.lblShellSpoutAreaValue = new System.Windows.Forms.Label();
			this.lblShellSpoutAreaLabel = new System.Windows.Forms.Label();
			this.lblShellBottomWidthValue = new System.Windows.Forms.Label();
			this.lblShellBottomWidthLabel = new System.Windows.Forms.Label();
			this.lblShellTopWidthValue = new System.Windows.Forms.Label();
			this.lblShellTopWidthLabel = new System.Windows.Forms.Label();
			this.lblCsHeight = new System.Windows.Forms.Label();
			this.lblWeirHeight = new System.Windows.Forms.Label();
			this.fraShellMiddleHifi = new System.Windows.Forms.Panel();
			this.lblNumberOfSlots = new System.Windows.Forms.Label();
			this.fraShellMiddle = new System.Windows.Forms.Panel();
			this.lblSlotHeight = new System.Windows.Forms.Label();
			this.cboSlotType = new System.Windows.Forms.ComboBox();
			this.lblSlotType = new System.Windows.Forms.Label();
			this.fraShellTop = new System.Windows.Forms.Panel();
			this.lblNumberOfCsa = new System.Windows.Forms.Label();
			this.lblTargetCSA = new System.Windows.Forms.Label();
			this.cboNumberOfDowncomers = new System.Windows.Forms.ComboBox();
			this.fraPushValves_ = new System.Windows.Forms.Panel();
			this.lblPushValvesInfo = new System.Windows.Forms.Label();
			this.cmdPushValvesDesign = new System.Windows.Forms.Button();
			this.chkPushValves = new System.Windows.Forms.CheckBox();
			this.lblPushValves_ = new System.Windows.Forms.Label();
			this.fraVaporTunnel = new System.Windows.Forms.Panel();
			this.chkBaffleBar = new System.Windows.Forms.CheckBox();
			this.chkVaporTunnel = new System.Windows.Forms.CheckBox();
			this.fraClDistance = new System.Windows.Forms.Panel();
			this.chkCLDistanceLinked = new System.Windows.Forms.CheckBox();
			this.txtOffCenterDistanceBtm = new System.Windows.Forms.TextBox();
			this.txtOffCenterDistanceTop = new System.Windows.Forms.TextBox();
			this.lblOffCenterDistance = new System.Windows.Forms.Label();
			this.fraAntiJumpBaffle = new System.Windows.Forms.Panel();
			this.chkAntiJumpBaffleOffCenter = new System.Windows.Forms.CheckBox();
			this.chkAntijumpBaffleCenter = new System.Windows.Forms.CheckBox();
			this.lblAntiJumpBaffle = new System.Windows.Forms.Label();
			this.fraSpoutArea = new System.Windows.Forms.Panel();
			this.cmdSpoutAreaDesign = new System.Windows.Forms.Button();
			this.txtSpoutAreaOffCenter = new System.Windows.Forms.Label();
			this.txtSpoutAreaCenter = new System.Windows.Forms.Label();
			this.txtSpoutAreaSide = new System.Windows.Forms.Label();
			this.lblSpoutArea = new System.Windows.Forms.Label();
			this.fraRadiusTips = new System.Windows.Forms.Panel();
			this.chkRadiusTipsOffCenter = new System.Windows.Forms.CheckBox();
			this.chkRadiusTipsCenter = new System.Windows.Forms.CheckBox();
			this.chkRadiusTipsSide = new System.Windows.Forms.CheckBox();
			this.lblRadiusTips = new System.Windows.Forms.Label();
			this.fraRecessedPan = new System.Windows.Forms.Panel();
			this.txtDCRecessedPanWidthSide = new System.Windows.Forms.TextBox();
			this.txtDCRecessedPanWidthCenter = new System.Windows.Forms.TextBox();
			this.txtDCRecessedPanWidthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCRecessedPanDepthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCRecessedPanDepthCenter = new System.Windows.Forms.TextBox();
			this.txtDCRecessedPanDepthSide = new System.Windows.Forms.TextBox();
			this.lblDCRecessedPanWidth = new System.Windows.Forms.Label();
			this.lblDcRecPanDepth = new System.Windows.Forms.Label();
			this.fraClearance = new System.Windows.Forms.Panel();
			this.txtDCInletWeirHeightSide = new System.Windows.Forms.TextBox();
			this.txtDCInletWeirHeightCenter = new System.Windows.Forms.TextBox();
			this.txtDCInletWeirHeightOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCClearanceLengthCenter = new System.Windows.Forms.TextBox();
			this.txtDCClearanceLengthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCClearanceLengthOffCenterOutboard = new System.Windows.Forms.TextBox();
			this.txtDCClearanceLengthSide = new System.Windows.Forms.TextBox();
			this.txtDCClearanceBlankingSide = new System.Windows.Forms.TextBox();
			this.txtDCClearanceBlankingOffCenterOutboard = new System.Windows.Forms.TextBox();
			this.txtDCClearanceBlankingOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCClearanceBlankingCenter = new System.Windows.Forms.TextBox();
			this.lblDCInletWeirHeight = new System.Windows.Forms.Label();
			this.lblDCClearanceLength = new System.Windows.Forms.Label();
			this.lblDCClearanceBlanking = new System.Windows.Forms.Label();
			this.fraDcBasics = new System.Windows.Forms.Panel();
			this.txtDCBottomWithCenter = new System.Windows.Forms.TextBox();
			this.txtDCBottomWithSide = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirLengthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirLengthOffCenterOutboard = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirHeightOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirPicketingSide = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirPicketingCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirPicketingOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirPicketingOffCenterOutboard = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirLengthSide = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirLengthCenter = new System.Windows.Forms.TextBox();
			this.txtDCBottomWithOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCTopWidthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCTopWidthCenter = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceCenter = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirHeightCenter = new System.Windows.Forms.TextBox();
			this.txtDCTopWidthSide = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceSide = new System.Windows.Forms.TextBox();
			this.txtDCOutletWeirHeightSide = new System.Windows.Forms.TextBox();
			this.lblDCOutletWeirPicketing = new System.Windows.Forms.Label();
			this.lblDCOutletWeirLength = new System.Windows.Forms.Label();
			this.lblInboardOutboard = new System.Windows.Forms.Label();
			this.lblDcBottomWidth = new System.Windows.Forms.Label();
			this.lblDCTopWidth = new System.Windows.Forms.Label();
			this.lblDCOutletWeirHeight = new System.Windows.Forms.Label();
			this.lblDcClearanceHeight = new System.Windows.Forms.Label();
			this.lblSide = new System.Windows.Forms.Label();
			this.lblCenter = new System.Windows.Forms.Label();
			this.lblOffCenter = new System.Windows.Forms.Label();
			this.fraCartridges = new System.Windows.Forms.Panel();
			this.framePkgTrays = new System.Windows.Forms.GroupBox();
			this.cboCartridgeIndex = new System.Windows.Forms.ComboBox();
			this.lblIndex = new System.Windows.Forms.Label();
			this.lblPkgMinValue = new System.Windows.Forms.Label();
			this.lblPkgMaxValue = new System.Windows.Forms.Label();
			this.fraZBar = new System.Windows.Forms.Panel();
			this.cmdZBarDesign = new System.Windows.Forms.Button();
			this.chkZBar = new System.Windows.Forms.CheckBox();
			this.lblZ_Bar = new System.Windows.Forms.Label();
			this.fraDcType = new System.Windows.Forms.Panel();
			this.lblDOWNCOMER_TYPE = new System.Windows.Forms.Label();
			this.cmdDcCustomDesign = new System.Windows.Forms.Button();
			this.cboDowncomerType = new System.Windows.Forms.ComboBox();
			this.fraSideDcWeir = new System.Windows.Forms.Panel();
			this.cmdSweptBackDesign = new System.Windows.Forms.Button();
			this.cboWeirType = new System.Windows.Forms.ComboBox();
			this.lblWeirType = new System.Windows.Forms.Label();
			this.fraValveDensity = new System.Windows.Forms.Panel();
			this.lblValveDensity = new System.Windows.Forms.Label();
			this.lblValve_Density = new System.Windows.Forms.Label();
			this.fraValveThickness = new System.Windows.Forms.Panel();
			this.lblValveThicknessDetailed = new System.Windows.Forms.Label();
			this.txtValveThickness = new System.Windows.Forms.TextBox();
			this.lblValve_Thickness = new System.Windows.Forms.Label();
			this.fraOpeningsDC = new System.Windows.Forms.Panel();
			this.txtOpenArea = new System.Windows.Forms.TextBox();
			this.cboValveLift = new Sulzer.Sultech.Controls.ExtendedCombobox();
			this.lblOpenArea = new System.Windows.Forms.Label();
			this.lblOpenings = new System.Windows.Forms.Label();
			this.lblValveLift = new System.Windows.Forms.Label();
			this.fraMaterial = new System.Windows.Forms.Panel();
			this.cmdValveDesign = new System.Windows.Forms.Button();
			this.txtTrayThickness = new System.Windows.Forms.TextBox();
			this.txtTraySpacing = new System.Windows.Forms.TextBox();
			this.lblTraySpacing = new System.Windows.Forms.Label();
			this.lblTrayThickness = new System.Windows.Forms.Label();
			this.lblMaterial = new System.Windows.Forms.Label();
			this.fraPasses = new System.Windows.Forms.Panel();
			this.lblNoOfPasses = new System.Windows.Forms.Label();
			this.cboNumberOfPasses = new System.Windows.Forms.ComboBox();
			this.fraTrayType = new System.Windows.Forms.Panel();
			this.lblTrayType = new System.Windows.Forms.Label();
			this.lblDiameter = new System.Windows.Forms.Label();
			this.cboTrayType = new Sulzer.Sultech.Controls.ExtendedCombobox();
			this.txtDiameter = new System.Windows.Forms.TextBox();
			this.fraParameterSelection = new System.Windows.Forms.GroupBox();
			this.gbSeparatorLine = new System.Windows.Forms.GroupBox();
			this.fraCOmmonDataArea = new System.Windows.Forms.Panel();
			this.cboGeomName = new System.Windows.Forms.ComboBox();
			this.cmdGeometryPopup = new System.Windows.Forms.Button();
			this.lblGeometryBase = new System.Windows.Forms.Label();
			this.LabelNumTrays = new System.Windows.Forms.Label();
			this.lblNTSReq = new System.Windows.Forms.Label();
			this.lblEfficency = new System.Windows.Forms.Label();
			this.lblFluidDefinition = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.mnuGeometryPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuGeometryPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuGeometryPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.pnlTop = new System.Windows.Forms.Panel();
			this.pnlNts = new System.Windows.Forms.Panel();
			this.ctlSectionChooser = new Sulzer.Sultech.Controls.ctlItemChooser();
			this.pnlButtonsAndWarnings = new System.Windows.Forms.Panel();
			this.pnlCenter = new System.Windows.Forms.Panel();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraButtons.SuspendLayout();
			this.fraWarnings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.imgWarning).BeginInit();
			this.fraCalculatedOutput.SuspendLayout();
			this.fraTrayInputArea.SuspendLayout();
			this.fraTowerArea.SuspendLayout();
			this.fraBaffleCurtainArea.SuspendLayout();
			this.fraBaffleHoleDensity.SuspendLayout();
			this.fraBaffleOverlap.SuspendLayout();
			this.fraBaffleGeometry.SuspendLayout();
			this.pnlBaffleGeometryOpenArea.SuspendLayout();
			this.pnlBaffleGeometryOffsets.SuspendLayout();
			this.pnlBaffleGeometryWidths.SuspendLayout();
			this.pnlBaffleGeometryWeirHeight.SuspendLayout();
			this.fraHoles.SuspendLayout();
			this.fraInstallDirection.SuspendLayout();
			this.fraShellBottom.SuspendLayout();
			this.fraShellMiddleHifi.SuspendLayout();
			this.fraShellMiddle.SuspendLayout();
			this.fraShellTop.SuspendLayout();
			this.fraPushValves_.SuspendLayout();
			this.fraVaporTunnel.SuspendLayout();
			this.fraClDistance.SuspendLayout();
			this.fraAntiJumpBaffle.SuspendLayout();
			this.fraSpoutArea.SuspendLayout();
			this.fraRadiusTips.SuspendLayout();
			this.fraRecessedPan.SuspendLayout();
			this.fraClearance.SuspendLayout();
			this.fraDcBasics.SuspendLayout();
			this.fraCartridges.SuspendLayout();
			this.framePkgTrays.SuspendLayout();
			this.fraZBar.SuspendLayout();
			this.fraDcType.SuspendLayout();
			this.fraSideDcWeir.SuspendLayout();
			this.fraValveDensity.SuspendLayout();
			this.fraValveThickness.SuspendLayout();
			this.fraOpeningsDC.SuspendLayout();
			this.fraMaterial.SuspendLayout();
			this.fraPasses.SuspendLayout();
			this.fraTrayType.SuspendLayout();
			this.fraParameterSelection.SuspendLayout();
			this.fraCOmmonDataArea.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.mnuGeometryPopup.SuspendLayout();
			this.pnlTop.SuspendLayout();
			this.pnlNts.SuspendLayout();
			this.pnlButtonsAndWarnings.SuspendLayout();
			this.pnlCenter.SuspendLayout();
			this.SuspendLayout();
			this.txtNTS.AcceptsReturn = true;
			this.txtNTS.BackColor = System.Drawing.SystemColors.Window;
			this.txtNTS.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNTS.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtNTS.Location = new System.Drawing.Point(71, 1));
			this.txtNTS.MaxLength = 20;
			this.txtNTS.Name = "txtNTS";
			this.txtNTS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtNTS.Size = new System.Drawing.Size(40, 20));
			this.txtNTS.TabIndex = 1;
			this.txtNTS.Text = "123";
			this.ToolTip1.SetToolTip(this.txtNTS, "Number of theoretical stages");
			this.txtEfficency.AcceptsReturn = true;
			this.txtEfficency.BackColor = System.Drawing.SystemColors.Window;
			this.txtEfficency.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEfficency.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEfficency.Location = new System.Drawing.Point(170, 1));
			this.txtEfficency.MaxLength = 5;
			this.txtEfficency.Name = "txtEfficency";
			this.txtEfficency.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEfficency.Size = new System.Drawing.Size(40, 20));
			this.txtEfficency.TabIndex = 3;
			this.txtEfficency.Text = "123";
			this.ToolTip1.SetToolTip(this.txtEfficency, "NTSM expected");
			this.cmdPerformanceDiagram.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPerformanceDiagram.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPerformanceDiagram.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPerformanceDiagram.Location = new System.Drawing.Point(244, 3));
			this.cmdPerformanceDiagram.Name = "cmdPerformanceDiagram";
			this.cmdPerformanceDiagram.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPerformanceDiagram.Size = new System.Drawing.Size(61, 41));
			this.cmdPerformanceDiagram.TabIndex = 4;
			this.cmdPerformanceDiagram.Text = "Perf. Chart";
			this.ToolTip1.SetToolTip(this.cmdPerformanceDiagram, "Create performance diagram for the selected case");
			this.cmdPerformanceDiagram.UseVisualStyleBackColor = false;
			this.cmdCalcDetails.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCalcDetails.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCalcDetails.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCalcDetails.Location = new System.Drawing.Point(183, 3));
			this.cmdCalcDetails.Name = "cmdCalcDetails";
			this.cmdCalcDetails.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCalcDetails.Size = new System.Drawing.Size(61, 41));
			this.cmdCalcDetails.TabIndex = 3;
			this.cmdCalcDetails.Text = "Detailed Result";
			this.ToolTip1.SetToolTip(this.cmdCalcDetails, "Show detailed result window");
			this.cmdCalcDetails.UseVisualStyleBackColor = false;
			this.cmdInitialDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdInitialDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdInitialDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdInitialDesign.Location = new System.Drawing.Point(122, 3));
			this.cmdInitialDesign.Name = "cmdInitialDesign";
			this.cmdInitialDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdInitialDesign.Size = new System.Drawing.Size(61, 41));
			this.cmdInitialDesign.TabIndex = 2;
			this.cmdInitialDesign.Text = "Initial Design";
			this.ToolTip1.SetToolTip(this.cmdInitialDesign, "Calculate initial design for the selected case");
			this.cmdInitialDesign.UseVisualStyleBackColor = false;
			this.cmdGeometryOptimize.BackColor = System.Drawing.SystemColors.Control;
			this.cmdGeometryOptimize.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdGeometryOptimize.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdGeometryOptimize.Location = new System.Drawing.Point(61, 3));
			this.cmdGeometryOptimize.Name = "cmdGeometryOptimize";
			this.cmdGeometryOptimize.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdGeometryOptimize.Size = new System.Drawing.Size(61, 41));
			this.cmdGeometryOptimize.TabIndex = 1;
			this.cmdGeometryOptimize.Text = "Optimize D.C.";
			this.ToolTip1.SetToolTip(this.cmdGeometryOptimize, "Optinize downcomer for the selected case");
			this.cmdGeometryOptimize.UseVisualStyleBackColor = false;
			this.cmdSetDefaultInternals.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSetDefaultInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSetDefaultInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdSetDefaultInternals.Location = new System.Drawing.Point(0, 3));
			this.cmdSetDefaultInternals.Name = "cmdSetDefaultInternals";
			this.cmdSetDefaultInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSetDefaultInternals.Size = new System.Drawing.Size(61, 41));
			this.cmdSetDefaultInternals.TabIndex = 0;
			this.cmdSetDefaultInternals.Text = "Default Internals";
			this.ToolTip1.SetToolTip(this.cmdSetDefaultInternals, "Set the recommended internals");
			this.cmdSetDefaultInternals.UseVisualStyleBackColor = false;
			this.cmdShowCaseWithDifferentGeometry.BackColor = System.Drawing.SystemColors.Control;
			this.cmdShowCaseWithDifferentGeometry.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdShowCaseWithDifferentGeometry.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdShowCaseWithDifferentGeometry.Location = new System.Drawing.Point(136, 14));
			this.cmdShowCaseWithDifferentGeometry.Name = "cmdShowCaseWithDifferentGeometry";
			this.cmdShowCaseWithDifferentGeometry.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdShowCaseWithDifferentGeometry.Size = new System.Drawing.Size(22, 22));
			this.cmdShowCaseWithDifferentGeometry.TabIndex = 1;
			this.cmdShowCaseWithDifferentGeometry.Text = ">>";
			this.ToolTip1.SetToolTip(this.cmdShowCaseWithDifferentGeometry, "Show loads with a different geometry");
			this.cmdShowCaseWithDifferentGeometry.UseVisualStyleBackColor = false;
			this.cmdSetRecommendedCartridgeIndex.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSetRecommendedCartridgeIndex.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSetRecommendedCartridgeIndex.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdSetRecommendedCartridgeIndex.Location = new System.Drawing.Point(8, 14));
			this.cmdSetRecommendedCartridgeIndex.Name = "cmdSetRecommendedCartridgeIndex";
			this.cmdSetRecommendedCartridgeIndex.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSetRecommendedCartridgeIndex.Size = new System.Drawing.Size(65, 22));
			this.cmdSetRecommendedCartridgeIndex.TabIndex = 0;
			this.cmdSetRecommendedCartridgeIndex.Text = "Set index";
			this.ToolTip1.SetToolTip(this.cmdSetRecommendedCartridgeIndex, "Sets the recommended cartridge index.");
			this.cmdSetRecommendedCartridgeIndex.UseVisualStyleBackColor = false;
			this.cmdPkgDetailWindow.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPkgDetailWindow.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPkgDetailWindow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPkgDetailWindow.Location = new System.Drawing.Point(190, 14));
			this.cmdPkgDetailWindow.Name = "cmdPkgDetailWindow";
			this.cmdPkgDetailWindow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPkgDetailWindow.Size = new System.Drawing.Size(22, 22));
			this.cmdPkgDetailWindow.TabIndex = 3;
			this.cmdPkgDetailWindow.Text = ">>";
			this.ToolTip1.SetToolTip(this.cmdPkgDetailWindow, "Package Tray Parameter Table");
			this.cmdPkgDetailWindow.UseVisualStyleBackColor = false;
			this.optMaterial_AISI.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterial_AISI.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterial_AISI.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterial_AISI.Location = new System.Drawing.Point(224, -2));
			this.optMaterial_AISI.Name = "optMaterial_AISI";
			this.optMaterial_AISI.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterial_AISI.Size = new System.Drawing.Size(56, 17));
			this.optMaterial_AISI.TabIndex = 2;
			this.optMaterial_AISI.TabStop = true;
			this.optMaterial_AISI.Text = "AISI";
			this.ToolTip1.SetToolTip(this.optMaterial_AISI, "use American Iron and Steel Institute standards");
			this.optMaterial_AISI.UseVisualStyleBackColor = false;
			this.optMaterial_DIN.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterial_DIN.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterial_DIN.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterial_DIN.Location = new System.Drawing.Point(224, 13));
			this.optMaterial_DIN.Name = "optMaterial_DIN";
			this.optMaterial_DIN.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterial_DIN.Size = new System.Drawing.Size(44, 17));
			this.optMaterial_DIN.TabIndex = 3;
			this.optMaterial_DIN.TabStop = true;
			this.optMaterial_DIN.Text = "DIN";
			this.ToolTip1.SetToolTip(this.optMaterial_DIN, "Use Deutsche Industrie Norm standards");
			this.optMaterial_DIN.UseVisualStyleBackColor = false;
			this.cmdValveType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdValveType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdValveType.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdValveType.Image = (System.Drawing.Image)resources.GetObject("cmdValveType.Image");
			point2 = (this.cmdValveType.Location = new System.Drawing.Point(229, 0));
			this.cmdValveType.Name = "cmdValveType";
			this.cmdValveType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdValveType.Size = new System.Drawing.Size(25, 25));
			this.cmdValveType.TabIndex = 2;
			this.cmdValveType.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.ToolTip1.SetToolTip(this.cmdValveType, "Tray Type Pictures");
			this.cmdValveType.UseVisualStyleBackColor = false;
			this.cboMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboMaterial.DropDownHeight = 250;
			this.cboMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboMaterial.IntegralHeight = false;
			point2 = (this.cboMaterial.Location = new System.Drawing.Point(121, 0));
			this.cboMaterial.Name = "cboMaterial";
			this.cboMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboMaterial.Size = new System.Drawing.Size(102, 21));
			this.cboMaterial.TabIndex = 1;
			this.ToolTip1.SetToolTip(this.cboMaterial, "Type of material");
			this.txtNumberOfTrays.AcceptsReturn = true;
			this.txtNumberOfTrays.BackColor = System.Drawing.SystemColors.Window;
			this.txtNumberOfTrays.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNumberOfTrays.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNumberOfTrays.Location = new System.Drawing.Point(182, 17));
			this.txtNumberOfTrays.MaxLength = 20;
			this.txtNumberOfTrays.Name = "txtNumberOfTrays";
			this.txtNumberOfTrays.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNumberOfTrays.Size = new System.Drawing.Size(40, 20));
			this.txtNumberOfTrays.TabIndex = 4;
			this.txtNumberOfTrays.Text = "123";
			this.ToolTip1.SetToolTip(this.txtNumberOfTrays, "Number of Trays");
			this.txtNumberOfPerforations.AcceptsReturn = true;
			this.txtNumberOfPerforations.BackColor = System.Drawing.SystemColors.Window;
			this.txtNumberOfPerforations.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNumberOfPerforations.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNumberOfPerforations.Location = new System.Drawing.Point(121, 0));
			this.txtNumberOfPerforations.MaxLength = 20;
			this.txtNumberOfPerforations.Name = "txtNumberOfPerforations";
			this.txtNumberOfPerforations.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNumberOfPerforations.Size = new System.Drawing.Size(102, 20));
			this.txtNumberOfPerforations.TabIndex = 1;
			this.txtNumberOfPerforations.Tag = "HOLE_NUMBER";
			this.txtNumberOfPerforations.Text = "1879";
			this.ToolTip1.SetToolTip(this.txtNumberOfPerforations, "Valve Number");
			this.txtSlotHeight.AcceptsReturn = true;
			this.txtSlotHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtSlotHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSlotHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSlotHeight.Location = new System.Drawing.Point(121, 20));
			this.txtSlotHeight.MaxLength = 20;
			this.txtSlotHeight.Name = "txtSlotHeight";
			this.txtSlotHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSlotHeight.Size = new System.Drawing.Size(102, 20));
			this.txtSlotHeight.TabIndex = 3;
			this.txtSlotHeight.Tag = "HOLE_NUMBER";
			this.txtWeirHeight.AcceptsReturn = true;
			this.txtWeirHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtWeirHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWeirHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtWeirHeight.Location = new System.Drawing.Point(121, 0));
			this.txtWeirHeight.MaxLength = 20;
			this.txtWeirHeight.Name = "txtWeirHeight";
			this.txtWeirHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeirHeight.Size = new System.Drawing.Size(102, 20));
			this.txtWeirHeight.TabIndex = 1;
			this.txtWeirHeight.Tag = "HOLE_NUMBER";
			this.txtCsHeight.AcceptsReturn = true;
			this.txtCsHeight.BackColor = System.Drawing.SystemColors.Window;
			this.txtCsHeight.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCsHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCsHeight.Location = new System.Drawing.Point(121, 19));
			this.txtCsHeight.MaxLength = 20;
			this.txtCsHeight.Name = "txtCsHeight";
			this.txtCsHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCsHeight.Size = new System.Drawing.Size(102, 20));
			this.txtCsHeight.TabIndex = 3;
			this.txtCsHeight.Tag = "HOLE_NUMBER";
			this.txtTargetCsa.AcceptsReturn = true;
			this.txtTargetCsa.BackColor = System.Drawing.SystemColors.Window;
			this.txtTargetCsa.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTargetCsa.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTargetCsa.Location = new System.Drawing.Point(121, 0));
			this.txtTargetCsa.MaxLength = 20;
			this.txtTargetCsa.Name = "txtTargetCsa";
			this.txtTargetCsa.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTargetCsa.Size = new System.Drawing.Size(102, 20));
			this.txtTargetCsa.TabIndex = 1;
			this.txtTargetCsa.Tag = "HOLE_NUMBER";
			this.txtNumberOfSlots.AcceptsReturn = true;
			this.txtNumberOfSlots.BackColor = System.Drawing.SystemColors.Window;
			this.txtNumberOfSlots.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNumberOfSlots.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNumberOfSlots.Location = new System.Drawing.Point(121, 0));
			this.txtNumberOfSlots.MaxLength = 20;
			this.txtNumberOfSlots.Name = "txtNumberOfSlots";
			this.txtNumberOfSlots.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNumberOfSlots.Size = new System.Drawing.Size(102, 20));
			this.txtNumberOfSlots.TabIndex = 1;
			this.txtNumberOfSlots.Tag = "HOLE_NUMBER";
			this.txtFluidName.AcceptsReturn = true;
			this.txtFluidName.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtFluidName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFluidName.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFluidName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFluidName.Location = new System.Drawing.Point(309, 1));
			this.txtFluidName.MaxLength = 0;
			this.txtFluidName.Name = "txtFluidName";
			this.txtFluidName.ReadOnly = true;
			this.txtFluidName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFluidName.Size = new System.Drawing.Size(129, 20));
			this.txtFluidName.TabIndex = 2;
			this.txtFluidName.TabStop = false;
			this.fraButtons.BackColor = System.Drawing.SystemColors.Control;
			this.fraButtons.Controls.Add(this.cmdPerformanceDiagram);
			this.fraButtons.Controls.Add(this.cmdCalcDetails);
			this.fraButtons.Controls.Add(this.cmdInitialDesign);
			this.fraButtons.Controls.Add(this.cmdGeometryOptimize);
			this.fraButtons.Controls.Add(this.cmdSetDefaultInternals);
			this.fraButtons.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraButtons.Dock = System.Windows.Forms.DockStyle.Right;
			this.fraButtons.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraButtons.Location = new System.Drawing.Point(345, 0));
			this.fraButtons.Name = "fraButtons";
			this.fraButtons.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraButtons.Size = new System.Drawing.Size(310, 111));
			this.fraButtons.TabIndex = 1;
			this.fraWarnings.BackColor = System.Drawing.SystemColors.Control;
			this.fraWarnings.Controls.Add(this.lstWarnings);
			this.fraWarnings.Controls.Add(this.imgWarning);
			this.fraWarnings.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraWarnings.Dock = System.Windows.Forms.DockStyle.Fill;
			this.fraWarnings.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraWarnings.Location = new System.Drawing.Point(0, 0));
			this.fraWarnings.Name = "fraWarnings";
			this.fraWarnings.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraWarnings.Size = new System.Drawing.Size(345, 111));
			this.fraWarnings.TabIndex = 0;
			this.fraWarnings.Text = "Frame1";
			this.fraWarnings.Visible = false;
			this.lstWarnings.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lstWarnings.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lstWarnings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lstWarnings.Cursor = System.Windows.Forms.Cursors.Default;
			this.lstWarnings.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lstWarnings.Location = new System.Drawing.Point(44, 4));
			this.lstWarnings.Name = "lstWarnings";
			this.lstWarnings.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lstWarnings.Size = new System.Drawing.Size(295, 106));
			this.lstWarnings.TabIndex = 0;
			this.imgWarning.Cursor = System.Windows.Forms.Cursors.Default;
			this.imgWarning.Image = (System.Drawing.Image)resources.GetObject("imgWarning.Image");
			point2 = (this.imgWarning.Location = new System.Drawing.Point(3, 3));
			this.imgWarning.Name = "imgWarning";
			size2 = (this.imgWarning.Size = new System.Drawing.Size(41, 41));
			this.imgWarning.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.imgWarning.TabIndex = 145;
			this.imgWarning.TabStop = false;
			this.fraCalculatedOutput.BackColor = System.Drawing.SystemColors.Control;
			this.fraCalculatedOutput.Controls.Add(this.cmdShowCaseWithDifferentGeometry);
			this.fraCalculatedOutput.Controls.Add(this.fraInternals);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayResult);
			this.fraCalculatedOutput.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.fraCalculatedOutput.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCalculatedOutput.Location = new System.Drawing.Point(0, 111));
			this.fraCalculatedOutput.Name = "fraCalculatedOutput";
			this.fraCalculatedOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCalculatedOutput.Size = new System.Drawing.Size(655, 643));
			this.fraCalculatedOutput.TabIndex = 1;
			this.fraCalculatedOutput.TabStop = false;
			this.fraCalculatedOutput.Text = "Calculated Output";
			this.fraInternals.BackColor = System.Drawing.SystemColors.Control;
			this.fraInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraInternals.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.fraInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraInternals.Location = new System.Drawing.Point(3, 430));
			this.fraInternals.Name = "fraInternals";
			this.fraInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraInternals.Size = new System.Drawing.Size(649, 210));
			this.fraInternals.TabIndex = 2;
			this.fraInternals.Text = "Internals";
			point2 = (this.CtlTrayResult.Location = new System.Drawing.Point(3, 16));
			this.CtlTrayResult.Name = "CtlTrayResult";
			this.CtlTrayResult.SelectedTrayCaseIndex = 0;
			size2 = (this.CtlTrayResult.Size = new System.Drawing.Size(522, 417));
			this.CtlTrayResult.TabIndex = 0;
			this.fraTrayInputArea.BackColor = System.Drawing.SystemColors.Control;
			this.fraTrayInputArea.Controls.Add(this.fraTowerArea);
			this.fraTrayInputArea.Controls.Add(this.fraBaffleCurtainArea);
			this.fraTrayInputArea.Controls.Add(this.fraBaffleHoleDensity);
			this.fraTrayInputArea.Controls.Add(this.fraBaffleOverlap);
			this.fraTrayInputArea.Controls.Add(this.fraBaffleGeometry);
			this.fraTrayInputArea.Controls.Add(this.fraHoles);
			this.fraTrayInputArea.Controls.Add(this.fraInstallDirection);
			this.fraTrayInputArea.Controls.Add(this.fraShellBottom);
			this.fraTrayInputArea.Controls.Add(this.fraShellMiddleHifi);
			this.fraTrayInputArea.Controls.Add(this.fraShellMiddle);
			this.fraTrayInputArea.Controls.Add(this.fraShellTop);
			this.fraTrayInputArea.Controls.Add(this.fraPushValves_);
			this.fraTrayInputArea.Controls.Add(this.fraVaporTunnel);
			this.fraTrayInputArea.Controls.Add(this.fraClDistance);
			this.fraTrayInputArea.Controls.Add(this.fraAntiJumpBaffle);
			this.fraTrayInputArea.Controls.Add(this.fraSpoutArea);
			this.fraTrayInputArea.Controls.Add(this.fraRadiusTips);
			this.fraTrayInputArea.Controls.Add(this.fraRecessedPan);
			this.fraTrayInputArea.Controls.Add(this.fraClearance);
			this.fraTrayInputArea.Controls.Add(this.fraDcBasics);
			this.fraTrayInputArea.Controls.Add(this.fraCartridges);
			this.fraTrayInputArea.Controls.Add(this.fraZBar);
			this.fraTrayInputArea.Controls.Add(this.fraDcType);
			this.fraTrayInputArea.Controls.Add(this.fraSideDcWeir);
			this.fraTrayInputArea.Controls.Add(this.fraValveDensity);
			this.fraTrayInputArea.Controls.Add(this.fraValveThickness);
			this.fraTrayInputArea.Controls.Add(this.fraOpeningsDC);
			this.fraTrayInputArea.Controls.Add(this.fraMaterial);
			this.fraTrayInputArea.Controls.Add(this.fraPasses);
			this.fraTrayInputArea.Controls.Add(this.fraTrayType);
			this.fraTrayInputArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraTrayInputArea.Dock = System.Windows.Forms.DockStyle.Fill;
			this.fraTrayInputArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraTrayInputArea.Location = new System.Drawing.Point(3, 66));
			this.fraTrayInputArea.Name = "fraTrayInputArea";
			this.fraTrayInputArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraTrayInputArea.Size = new System.Drawing.Size(294, 685));
			this.fraTrayInputArea.TabIndex = 2;
			this.fraTowerArea.BackColor = System.Drawing.SystemColors.Control;
			this.fraTowerArea.Controls.Add(this.lblTowerAreaValue);
			this.fraTowerArea.Controls.Add(this.lblTowerArea);
			this.fraTowerArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraTowerArea.Location = new System.Drawing.Point(100, 120));
			this.fraTowerArea.Name = "fraTowerArea";
			this.fraTowerArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraTowerArea.Size = new System.Drawing.Size(285, 21));
			this.fraTowerArea.TabIndex = 30;
			this.lblTowerAreaValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblTowerAreaValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTowerAreaValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTowerAreaValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblTowerAreaValue.Location = new System.Drawing.Point(121, 0));
			this.lblTowerAreaValue.Name = "lblTowerAreaValue";
			this.lblTowerAreaValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTowerAreaValue.Size = new System.Drawing.Size(102, 21));
			this.lblTowerAreaValue.TabIndex = 1;
			this.lblTowerArea.AutoSize = true;
			this.lblTowerArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblTowerArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTowerArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTowerArea.Location = new System.Drawing.Point(1, 4));
			this.lblTowerArea.Name = "lblTowerArea";
			this.lblTowerArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTowerArea.Size = new System.Drawing.Size(82, 13));
			this.lblTowerArea.TabIndex = 0;
			this.lblTowerArea.Tag = "";
			this.lblTowerArea.Text = "Tower area [...]:";
			this.lblTowerArea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraBaffleCurtainArea.BackColor = System.Drawing.SystemColors.Control;
			this.fraBaffleCurtainArea.Controls.Add(this.lblCurtainAreaOddValue);
			this.fraBaffleCurtainArea.Controls.Add(this.lblCurtainAreaOdd);
			this.fraBaffleCurtainArea.Controls.Add(this.lblCurtainAreaEvenValue);
			this.fraBaffleCurtainArea.Controls.Add(this.lblCurtainAreaEven);
			this.fraBaffleCurtainArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraBaffleCurtainArea.Location = new System.Drawing.Point(100, 70));
			this.fraBaffleCurtainArea.Name = "fraBaffleCurtainArea";
			this.fraBaffleCurtainArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraBaffleCurtainArea.Size = new System.Drawing.Size(285, 40));
			this.fraBaffleCurtainArea.TabIndex = 29;
			this.lblCurtainAreaOddValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblCurtainAreaOddValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblCurtainAreaOddValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCurtainAreaOddValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCurtainAreaOddValue.Location = new System.Drawing.Point(121, 20));
			this.lblCurtainAreaOddValue.Name = "lblCurtainAreaOddValue";
			this.lblCurtainAreaOddValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCurtainAreaOddValue.Size = new System.Drawing.Size(102, 21));
			this.lblCurtainAreaOddValue.TabIndex = 3;
			this.lblCurtainAreaOdd.AutoSize = true;
			this.lblCurtainAreaOdd.BackColor = System.Drawing.SystemColors.Control;
			this.lblCurtainAreaOdd.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCurtainAreaOdd.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblCurtainAreaOdd.Location = new System.Drawing.Point(1, 24));
			this.lblCurtainAreaOdd.Name = "lblCurtainAreaOdd";
			this.lblCurtainAreaOdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCurtainAreaOdd.Size = new System.Drawing.Size(106, 13));
			this.lblCurtainAreaOdd.TabIndex = 2;
			this.lblCurtainAreaOdd.Tag = "LBL_TRAY_INPUT";
			this.lblCurtainAreaOdd.Text = "Curtain area odd [...]:";
			this.lblCurtainAreaOdd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblCurtainAreaEvenValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblCurtainAreaEvenValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblCurtainAreaEvenValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCurtainAreaEvenValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCurtainAreaEvenValue.Location = new System.Drawing.Point(121, 0));
			this.lblCurtainAreaEvenValue.Name = "lblCurtainAreaEvenValue";
			this.lblCurtainAreaEvenValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCurtainAreaEvenValue.Size = new System.Drawing.Size(102, 21));
			this.lblCurtainAreaEvenValue.TabIndex = 1;
			this.lblCurtainAreaEven.AutoSize = true;
			this.lblCurtainAreaEven.BackColor = System.Drawing.SystemColors.Control;
			this.lblCurtainAreaEven.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCurtainAreaEven.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblCurtainAreaEven.Location = new System.Drawing.Point(1, 4));
			this.lblCurtainAreaEven.Name = "lblCurtainAreaEven";
			this.lblCurtainAreaEven.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCurtainAreaEven.Size = new System.Drawing.Size(112, 13));
			this.lblCurtainAreaEven.TabIndex = 0;
			this.lblCurtainAreaEven.Tag = "LBL_TRAY_INPUT";
			this.lblCurtainAreaEven.Text = "Curtain area even [...]:";
			this.lblCurtainAreaEven.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraBaffleHoleDensity.BackColor = System.Drawing.SystemColors.Control;
			this.fraBaffleHoleDensity.Controls.Add(this.lblHoleDensityValue);
			this.fraBaffleHoleDensity.Controls.Add(this.lblHoleDensity);
			this.fraBaffleHoleDensity.Controls.Add(this.lblHolePercentValue);
			this.fraBaffleHoleDensity.Controls.Add(this.lblHolePercent);
			this.fraBaffleHoleDensity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraBaffleHoleDensity.Location = new System.Drawing.Point(100, 24));
			this.fraBaffleHoleDensity.Name = "fraBaffleHoleDensity";
			this.fraBaffleHoleDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraBaffleHoleDensity.Size = new System.Drawing.Size(285, 40));
			this.fraBaffleHoleDensity.TabIndex = 28;
			this.lblHoleDensityValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblHoleDensityValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblHoleDensityValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHoleDensityValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHoleDensityValue.Location = new System.Drawing.Point(121, 20));
			this.lblHoleDensityValue.Name = "lblHoleDensityValue";
			this.lblHoleDensityValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHoleDensityValue.Size = new System.Drawing.Size(102, 21));
			this.lblHoleDensityValue.TabIndex = 3;
			this.lblHoleDensity.AutoSize = true;
			this.lblHoleDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblHoleDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHoleDensity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblHoleDensity.Location = new System.Drawing.Point(1, 24));
			this.lblHoleDensity.Name = "lblHoleDensity";
			this.lblHoleDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHoleDensity.Size = new System.Drawing.Size(86, 13));
			this.lblHoleDensity.TabIndex = 2;
			this.lblHoleDensity.Tag = "LBL_TRAY_INPUT";
			this.lblHoleDensity.Text = "Hole density [...]:";
			this.lblHoleDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblHolePercentValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblHolePercentValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblHolePercentValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHolePercentValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHolePercentValue.Location = new System.Drawing.Point(121, 0));
			this.lblHolePercentValue.Name = "lblHolePercentValue";
			this.lblHolePercentValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHolePercentValue.Size = new System.Drawing.Size(102, 21));
			this.lblHolePercentValue.TabIndex = 1;
			this.lblHolePercent.AutoSize = true;
			this.lblHolePercent.BackColor = System.Drawing.SystemColors.Control;
			this.lblHolePercent.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHolePercent.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblHolePercent.Location = new System.Drawing.Point(1, 4));
			this.lblHolePercent.Name = "lblHolePercent";
			this.lblHolePercent.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHolePercent.Size = new System.Drawing.Size(43, 13));
			this.lblHolePercent.TabIndex = 0;
			this.lblHolePercent.Tag = "LBL_TRAY_INPUT";
			this.lblHolePercent.Text = "Hole %:";
			this.lblHolePercent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraBaffleOverlap.BackColor = System.Drawing.SystemColors.Control;
			this.fraBaffleOverlap.Controls.Add(this.lblOverlapAreaValue);
			this.fraBaffleOverlap.Controls.Add(this.lblOverlapArea);
			this.fraBaffleOverlap.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraBaffleOverlap.Location = new System.Drawing.Point(100, 0));
			this.fraBaffleOverlap.Name = "fraBaffleOverlap";
			this.fraBaffleOverlap.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraBaffleOverlap.Size = new System.Drawing.Size(285, 21));
			this.fraBaffleOverlap.TabIndex = 27;
			this.lblOverlapAreaValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblOverlapAreaValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblOverlapAreaValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOverlapAreaValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOverlapAreaValue.Location = new System.Drawing.Point(121, 0));
			this.lblOverlapAreaValue.Name = "lblOverlapAreaValue";
			this.lblOverlapAreaValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOverlapAreaValue.Size = new System.Drawing.Size(102, 21));
			this.lblOverlapAreaValue.TabIndex = 1;
			this.lblOverlapArea.AutoSize = true;
			this.lblOverlapArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblOverlapArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOverlapArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOverlapArea.Location = new System.Drawing.Point(1, 5));
			this.lblOverlapArea.Name = "lblOverlapArea";
			this.lblOverlapArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOverlapArea.Size = new System.Drawing.Size(89, 13));
			this.lblOverlapArea.TabIndex = 0;
			this.lblOverlapArea.Tag = "LBL_TRAY_INPUT";
			this.lblOverlapArea.Text = "Overlap area [...]:";
			this.lblOverlapArea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraBaffleGeometry.Controls.Add(this.pnlBaffleGeometryOpenArea);
			this.fraBaffleGeometry.Controls.Add(this.pnlBaffleGeometryOffsets);
			this.fraBaffleGeometry.Controls.Add(this.pnlBaffleGeometryWidths);
			this.fraBaffleGeometry.Controls.Add(this.pnlBaffleGeometryWeirHeight);
			point2 = (this.fraBaffleGeometry.Location = new System.Drawing.Point(50, 320));
			this.fraBaffleGeometry.Name = "fraBaffleGeometry";
			size2 = (this.fraBaffleGeometry.Size = new System.Drawing.Size(285, 216));
			this.fraBaffleGeometry.TabIndex = 26;
			this.pnlBaffleGeometryOpenArea.Controls.Add(this.lblOpenAreaOddValue);
			this.pnlBaffleGeometryOpenArea.Controls.Add(this.lblOpenAreaEvenValue);
			this.pnlBaffleGeometryOpenArea.Controls.Add(this.lblOpenAreaOdd);
			this.pnlBaffleGeometryOpenArea.Controls.Add(this.lblOpenAreaEven);
			this.pnlBaffleGeometryOpenArea.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlBaffleGeometryOpenArea.Location = new System.Drawing.Point(0, 172));
			this.pnlBaffleGeometryOpenArea.Name = "pnlBaffleGeometryOpenArea";
			size2 = (this.pnlBaffleGeometryOpenArea.Size = new System.Drawing.Size(285, 41));
			this.pnlBaffleGeometryOpenArea.TabIndex = 3;
			this.lblOpenAreaOddValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblOpenAreaOddValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblOpenAreaOddValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOpenAreaOddValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOpenAreaOddValue.Location = new System.Drawing.Point(121, 20));
			this.lblOpenAreaOddValue.Name = "lblOpenAreaOddValue";
			this.lblOpenAreaOddValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOpenAreaOddValue.Size = new System.Drawing.Size(102, 21));
			this.lblOpenAreaOddValue.TabIndex = 3;
			this.lblOpenAreaEvenValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblOpenAreaEvenValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblOpenAreaEvenValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOpenAreaEvenValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOpenAreaEvenValue.Location = new System.Drawing.Point(121, 0));
			this.lblOpenAreaEvenValue.Name = "lblOpenAreaEvenValue";
			this.lblOpenAreaEvenValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOpenAreaEvenValue.Size = new System.Drawing.Size(102, 21));
			this.lblOpenAreaEvenValue.TabIndex = 1;
			this.lblOpenAreaOdd.AutoSize = true;
			point2 = (this.lblOpenAreaOdd.Location = new System.Drawing.Point(1, 21));
			this.lblOpenAreaOdd.Name = "lblOpenAreaOdd";
			size2 = (this.lblOpenAreaOdd.Size = new System.Drawing.Size(99, 13));
			this.lblOpenAreaOdd.TabIndex = 2;
			this.lblOpenAreaOdd.Text = "Open area odd [...]:";
			this.lblOpenAreaEven.AutoSize = true;
			point2 = (this.lblOpenAreaEven.Location = new System.Drawing.Point(1, 2));
			this.lblOpenAreaEven.Name = "lblOpenAreaEven";
			size2 = (this.lblOpenAreaEven.Size = new System.Drawing.Size(105, 13));
			this.lblOpenAreaEven.TabIndex = 0;
			this.lblOpenAreaEven.Text = "Open area even [...]:";
			this.pnlBaffleGeometryOffsets.Controls.Add(this.txtOffsetH);
			this.pnlBaffleGeometryOffsets.Controls.Add(this.lblOffsetH);
			this.pnlBaffleGeometryOffsets.Controls.Add(this.txtOffsetG);
			this.pnlBaffleGeometryOffsets.Controls.Add(this.lblOffsetG);
			this.pnlBaffleGeometryOffsets.Controls.Add(this.txtOffsetF);
			this.pnlBaffleGeometryOffsets.Controls.Add(this.lblOffsetF);
			this.pnlBaffleGeometryOffsets.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlBaffleGeometryOffsets.Location = new System.Drawing.Point(0, 115));
			this.pnlBaffleGeometryOffsets.Name = "pnlBaffleGeometryOffsets";
			size2 = (this.pnlBaffleGeometryOffsets.Size = new System.Drawing.Size(285, 57));
			this.pnlBaffleGeometryOffsets.TabIndex = 2;
			this.txtOffsetH.AcceptsReturn = true;
			this.txtOffsetH.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffsetH.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffsetH.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffsetH.Location = new System.Drawing.Point(121, 37));
			this.txtOffsetH.MaxLength = 20;
			this.txtOffsetH.Name = "txtOffsetH";
			this.txtOffsetH.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffsetH.Size = new System.Drawing.Size(102, 20));
			this.txtOffsetH.TabIndex = 5;
			this.txtOffsetH.Tag = "";
			this.lblOffsetH.AutoSize = true;
			point2 = (this.lblOffsetH.Location = new System.Drawing.Point(1, 40));
			this.lblOffsetH.Name = "lblOffsetH";
			size2 = (this.lblOffsetH.Size = new System.Drawing.Size(67, 13));
			this.lblOffsetH.TabIndex = 4;
			this.lblOffsetH.Text = "Offset H [...]:";
			this.txtOffsetG.AcceptsReturn = true;
			this.txtOffsetG.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffsetG.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffsetG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffsetG.Location = new System.Drawing.Point(121, 18));
			this.txtOffsetG.MaxLength = 20;
			this.txtOffsetG.Name = "txtOffsetG";
			this.txtOffsetG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffsetG.Size = new System.Drawing.Size(102, 20));
			this.txtOffsetG.TabIndex = 3;
			this.txtOffsetG.Tag = "";
			this.lblOffsetG.AutoSize = true;
			point2 = (this.lblOffsetG.Location = new System.Drawing.Point(1, 21));
			this.lblOffsetG.Name = "lblOffsetG";
			size2 = (this.lblOffsetG.Size = new System.Drawing.Size(67, 13));
			this.lblOffsetG.TabIndex = 2;
			this.lblOffsetG.Text = "Offset G [...]:";
			this.txtOffsetF.AcceptsReturn = true;
			this.txtOffsetF.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffsetF.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffsetF.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffsetF.Location = new System.Drawing.Point(121, -1));
			this.txtOffsetF.MaxLength = 20;
			this.txtOffsetF.Name = "txtOffsetF";
			this.txtOffsetF.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffsetF.Size = new System.Drawing.Size(102, 20));
			this.txtOffsetF.TabIndex = 1;
			this.txtOffsetF.Tag = "";
			this.lblOffsetF.AutoSize = true;
			point2 = (this.lblOffsetF.Location = new System.Drawing.Point(1, 2));
			this.lblOffsetF.Name = "lblOffsetF";
			size2 = (this.lblOffsetF.Size = new System.Drawing.Size(65, 13));
			this.lblOffsetF.TabIndex = 0;
			this.lblOffsetF.Text = "Offset F [...]:";
			this.pnlBaffleGeometryWidths.Controls.Add(this.cmdBaffleOverview);
			this.pnlBaffleGeometryWidths.Controls.Add(this.txtBaffleWidthE);
			this.pnlBaffleGeometryWidths.Controls.Add(this.lblBaffleWidthE);
			this.pnlBaffleGeometryWidths.Controls.Add(this.txtBaffleWidthD);
			this.pnlBaffleGeometryWidths.Controls.Add(this.lblBaffleWidthD);
			this.pnlBaffleGeometryWidths.Controls.Add(this.txtBaffleWidthC);
			this.pnlBaffleGeometryWidths.Controls.Add(this.lblBaffleWidthC);
			this.pnlBaffleGeometryWidths.Controls.Add(this.txtBaffleWidthB);
			this.pnlBaffleGeometryWidths.Controls.Add(this.lblBaffleWidthB);
			this.pnlBaffleGeometryWidths.Controls.Add(this.txtBaffleWidthA);
			this.pnlBaffleGeometryWidths.Controls.Add(this.lblBaffleWidthA);
			this.pnlBaffleGeometryWidths.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlBaffleGeometryWidths.Location = new System.Drawing.Point(0, 20));
			this.pnlBaffleGeometryWidths.Name = "pnlBaffleGeometryWidths";
			size2 = (this.pnlBaffleGeometryWidths.Size = new System.Drawing.Size(285, 95));
			this.pnlBaffleGeometryWidths.TabIndex = 1;
			point2 = (this.cmdBaffleOverview.Location = new System.Drawing.Point(225, 0));
			this.cmdBaffleOverview.Name = "cmdBaffleOverview";
			size2 = (this.cmdBaffleOverview.Size = new System.Drawing.Size(59, 20));
			this.cmdBaffleOverview.TabIndex = 2;
			this.cmdBaffleOverview.Text = "Overview";
			this.cmdBaffleOverview.UseVisualStyleBackColor = true;
			this.txtBaffleWidthE.AcceptsReturn = true;
			this.txtBaffleWidthE.BackColor = System.Drawing.SystemColors.Window;
			this.txtBaffleWidthE.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBaffleWidthE.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBaffleWidthE.Location = new System.Drawing.Point(121, 75));
			this.txtBaffleWidthE.MaxLength = 20;
			this.txtBaffleWidthE.Name = "txtBaffleWidthE";
			this.txtBaffleWidthE.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBaffleWidthE.Size = new System.Drawing.Size(102, 20));
			this.txtBaffleWidthE.TabIndex = 10;
			this.txtBaffleWidthE.Tag = "";
			this.lblBaffleWidthE.AutoSize = true;
			point2 = (this.lblBaffleWidthE.Location = new System.Drawing.Point(1, 78));
			this.lblBaffleWidthE.Name = "lblBaffleWidthE";
			size2 = (this.lblBaffleWidthE.Size = new System.Drawing.Size(93, 13));
			this.lblBaffleWidthE.TabIndex = 9;
			this.lblBaffleWidthE.Text = "Baffle width E [...]:";
			this.txtBaffleWidthD.AcceptsReturn = true;
			this.txtBaffleWidthD.BackColor = System.Drawing.SystemColors.Window;
			this.txtBaffleWidthD.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBaffleWidthD.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBaffleWidthD.Location = new System.Drawing.Point(121, 56));
			this.txtBaffleWidthD.MaxLength = 20;
			this.txtBaffleWidthD.Name = "txtBaffleWidthD";
			this.txtBaffleWidthD.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBaffleWidthD.Size = new System.Drawing.Size(102, 20));
			this.txtBaffleWidthD.TabIndex = 8;
			this.txtBaffleWidthD.Tag = "";
			this.lblBaffleWidthD.AutoSize = true;
			point2 = (this.lblBaffleWidthD.Location = new System.Drawing.Point(1, 59));
			this.lblBaffleWidthD.Name = "lblBaffleWidthD";
			size2 = (this.lblBaffleWidthD.Size = new System.Drawing.Size(94, 13));
			this.lblBaffleWidthD.TabIndex = 7;
			this.lblBaffleWidthD.Text = "Baffle width D [...]:";
			this.txtBaffleWidthC.AcceptsReturn = true;
			this.txtBaffleWidthC.BackColor = System.Drawing.SystemColors.Window;
			this.txtBaffleWidthC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBaffleWidthC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBaffleWidthC.Location = new System.Drawing.Point(121, 37));
			this.txtBaffleWidthC.MaxLength = 20;
			this.txtBaffleWidthC.Name = "txtBaffleWidthC";
			this.txtBaffleWidthC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBaffleWidthC.Size = new System.Drawing.Size(102, 20));
			this.txtBaffleWidthC.TabIndex = 6;
			this.txtBaffleWidthC.Tag = "";
			this.lblBaffleWidthC.AutoSize = true;
			point2 = (this.lblBaffleWidthC.Location = new System.Drawing.Point(1, 40));
			this.lblBaffleWidthC.Name = "lblBaffleWidthC";
			size2 = (this.lblBaffleWidthC.Size = new System.Drawing.Size(93, 13));
			this.lblBaffleWidthC.TabIndex = 5;
			this.lblBaffleWidthC.Text = "Baffle width C [...]:";
			this.txtBaffleWidthB.AcceptsReturn = true;
			this.txtBaffleWidthB.BackColor = System.Drawing.SystemColors.Window;
			this.txtBaffleWidthB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBaffleWidthB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBaffleWidthB.Location = new System.Drawing.Point(121, 18));
			this.txtBaffleWidthB.MaxLength = 20;
			this.txtBaffleWidthB.Name = "txtBaffleWidthB";
			this.txtBaffleWidthB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBaffleWidthB.Size = new System.Drawing.Size(102, 20));
			this.txtBaffleWidthB.TabIndex = 4;
			this.txtBaffleWidthB.Tag = "";
			this.lblBaffleWidthB.AutoSize = true;
			point2 = (this.lblBaffleWidthB.Location = new System.Drawing.Point(1, 21));
			this.lblBaffleWidthB.Name = "lblBaffleWidthB";
			size2 = (this.lblBaffleWidthB.Size = new System.Drawing.Size(93, 13));
			this.lblBaffleWidthB.TabIndex = 3;
			this.lblBaffleWidthB.Text = "Baffle width B [...]:";
			this.txtBaffleWidthA.AcceptsReturn = true;
			this.txtBaffleWidthA.BackColor = System.Drawing.SystemColors.Window;
			this.txtBaffleWidthA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBaffleWidthA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBaffleWidthA.Location = new System.Drawing.Point(121, -1));
			this.txtBaffleWidthA.MaxLength = 20;
			this.txtBaffleWidthA.Name = "txtBaffleWidthA";
			this.txtBaffleWidthA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBaffleWidthA.Size = new System.Drawing.Size(102, 20));
			this.txtBaffleWidthA.TabIndex = 1;
			this.txtBaffleWidthA.Tag = "";
			this.lblBaffleWidthA.AutoSize = true;
			point2 = (this.lblBaffleWidthA.Location = new System.Drawing.Point(1, 2));
			this.lblBaffleWidthA.Name = "lblBaffleWidthA";
			size2 = (this.lblBaffleWidthA.Size = new System.Drawing.Size(93, 13));
			this.lblBaffleWidthA.TabIndex = 0;
			this.lblBaffleWidthA.Text = "Baffle width A [...]:";
			this.pnlBaffleGeometryWeirHeight.Controls.Add(this.cmdBaffleDefaults);
			this.pnlBaffleGeometryWeirHeight.Controls.Add(this.txtWeirHeightBaffle);
			this.pnlBaffleGeometryWeirHeight.Controls.Add(this.lblWeirHeightBaffle);
			this.pnlBaffleGeometryWeirHeight.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlBaffleGeometryWeirHeight.Location = new System.Drawing.Point(0, 0));
			this.pnlBaffleGeometryWeirHeight.Name = "pnlBaffleGeometryWeirHeight";
			size2 = (this.pnlBaffleGeometryWeirHeight.Size = new System.Drawing.Size(285, 20));
			this.pnlBaffleGeometryWeirHeight.TabIndex = 0;
			point2 = (this.cmdBaffleDefaults.Location = new System.Drawing.Point(225, 0));
			this.cmdBaffleDefaults.Name = "cmdBaffleDefaults";
			size2 = (this.cmdBaffleDefaults.Size = new System.Drawing.Size(59, 20));
			this.cmdBaffleDefaults.TabIndex = 2;
			this.cmdBaffleDefaults.Text = "Defaults";
			this.cmdBaffleDefaults.UseVisualStyleBackColor = true;
			this.txtWeirHeightBaffle.AcceptsReturn = true;
			this.txtWeirHeightBaffle.BackColor = System.Drawing.SystemColors.Window;
			this.txtWeirHeightBaffle.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWeirHeightBaffle.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtWeirHeightBaffle.Location = new System.Drawing.Point(121, 0));
			this.txtWeirHeightBaffle.MaxLength = 20;
			this.txtWeirHeightBaffle.Name = "txtWeirHeightBaffle";
			this.txtWeirHeightBaffle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeirHeightBaffle.Size = new System.Drawing.Size(102, 20));
			this.txtWeirHeightBaffle.TabIndex = 1;
			this.txtWeirHeightBaffle.Tag = "";
			this.lblWeirHeightBaffle.AutoSize = true;
			point2 = (this.lblWeirHeightBaffle.Location = new System.Drawing.Point(1, 3));
			this.lblWeirHeightBaffle.Name = "lblWeirHeightBaffle";
			size2 = (this.lblWeirHeightBaffle.Size = new System.Drawing.Size(82, 13));
			this.lblWeirHeightBaffle.TabIndex = 0;
			this.lblWeirHeightBaffle.Text = "Weir height [...]:";
			this.fraHoles.Controls.Add(this.txtNumberOfHoles);
			this.fraHoles.Controls.Add(this.lblNumberOfHoles);
			this.fraHoles.Controls.Add(this.cboHoleDiameter);
			this.fraHoles.Controls.Add(this.lblHoleDiameter);
			point2 = (this.fraHoles.Location = new System.Drawing.Point(50, 270));
			this.fraHoles.Name = "fraHoles";
			size2 = (this.fraHoles.Size = new System.Drawing.Size(285, 40));
			this.fraHoles.TabIndex = 25;
			this.txtNumberOfHoles.AcceptsReturn = true;
			this.txtNumberOfHoles.BackColor = System.Drawing.SystemColors.Window;
			this.txtNumberOfHoles.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNumberOfHoles.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNumberOfHoles.Location = new System.Drawing.Point(121, 20));
			this.txtNumberOfHoles.MaxLength = 20;
			this.txtNumberOfHoles.Name = "txtNumberOfHoles";
			this.txtNumberOfHoles.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNumberOfHoles.Size = new System.Drawing.Size(102, 20));
			this.txtNumberOfHoles.TabIndex = 4;
			this.txtNumberOfHoles.Tag = "";
			this.lblNumberOfHoles.AutoSize = true;
			point2 = (this.lblNumberOfHoles.Location = new System.Drawing.Point(1, 23));
			this.lblNumberOfHoles.Name = "lblNumberOfHoles";
			size2 = (this.lblNumberOfHoles.Size = new System.Drawing.Size(47, 13));
			this.lblNumberOfHoles.TabIndex = 3;
			this.lblNumberOfHoles.Text = "# Holes:";
			this.cboHoleDiameter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboHoleDiameter.FormattingEnabled = true;
			point2 = (this.cboHoleDiameter.Location = new System.Drawing.Point(121, 0));
			this.cboHoleDiameter.Name = "cboHoleDiameter";
			size2 = (this.cboHoleDiameter.Size = new System.Drawing.Size(102, 21));
			this.cboHoleDiameter.TabIndex = 1;
			this.lblHoleDiameter.AutoSize = true;
			this.lblHoleDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblHoleDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHoleDiameter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblHoleDiameter.Location = new System.Drawing.Point(1, 4));
			this.lblHoleDiameter.Name = "lblHoleDiameter";
			this.lblHoleDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHoleDiameter.Size = new System.Drawing.Size(93, 13));
			this.lblHoleDiameter.TabIndex = 0;
			this.lblHoleDiameter.Text = "Hole diameter [...]:";
			this.fraInstallDirection.Controls.Add(this.cmdDefaultsDoubleflow);
			this.fraInstallDirection.Controls.Add(this.cboInstallDirection);
			this.fraInstallDirection.Controls.Add(this.lblInstallDirection);
			point2 = (this.fraInstallDirection.Location = new System.Drawing.Point(50, 242));
			this.fraInstallDirection.Name = "fraInstallDirection";
			size2 = (this.fraInstallDirection.Size = new System.Drawing.Size(285, 21));
			this.fraInstallDirection.TabIndex = 24;
			point2 = (this.cmdDefaultsDoubleflow.Location = new System.Drawing.Point(226, -1));
			this.cmdDefaultsDoubleflow.Name = "cmdDefaultsDoubleflow";
			size2 = (this.cmdDefaultsDoubleflow.Size = new System.Drawing.Size(59, 20));
			this.cmdDefaultsDoubleflow.TabIndex = 2;
			this.cmdDefaultsDoubleflow.Text = "Defaults";
			this.cmdDefaultsDoubleflow.UseVisualStyleBackColor = true;
			this.cboInstallDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboInstallDirection.FormattingEnabled = true;
			point2 = (this.cboInstallDirection.Location = new System.Drawing.Point(121, 0));
			this.cboInstallDirection.Name = "cboInstallDirection";
			size2 = (this.cboInstallDirection.Size = new System.Drawing.Size(102, 21));
			this.cboInstallDirection.TabIndex = 1;
			this.lblInstallDirection.AutoSize = true;
			this.lblInstallDirection.BackColor = System.Drawing.SystemColors.Control;
			this.lblInstallDirection.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblInstallDirection.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblInstallDirection.Location = new System.Drawing.Point(1, 4));
			this.lblInstallDirection.Name = "lblInstallDirection";
			this.lblInstallDirection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblInstallDirection.Size = new System.Drawing.Size(69, 13));
			this.lblInstallDirection.TabIndex = 0;
			this.lblInstallDirection.Text = "Bur direction:";
			this.fraShellBottom.BackColor = System.Drawing.SystemColors.Control;
			this.fraShellBottom.Controls.Add(this.lblShellSpoutAreaValue);
			this.fraShellBottom.Controls.Add(this.lblShellSpoutAreaLabel);
			this.fraShellBottom.Controls.Add(this.lblShellBottomWidthValue);
			this.fraShellBottom.Controls.Add(this.lblShellBottomWidthLabel);
			this.fraShellBottom.Controls.Add(this.lblShellTopWidthValue);
			this.fraShellBottom.Controls.Add(this.lblShellTopWidthLabel);
			this.fraShellBottom.Controls.Add(this.txtCsHeight);
			this.fraShellBottom.Controls.Add(this.lblCsHeight);
			this.fraShellBottom.Controls.Add(this.txtWeirHeight);
			this.fraShellBottom.Controls.Add(this.lblWeirHeight);
			this.fraShellBottom.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraShellBottom.Location = new System.Drawing.Point(50, 115));
			this.fraShellBottom.Name = "fraShellBottom";
			this.fraShellBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraShellBottom.Size = new System.Drawing.Size(285, 99));
			this.fraShellBottom.TabIndex = 22;
			this.lblShellSpoutAreaValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblShellSpoutAreaValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblShellSpoutAreaValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellSpoutAreaValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblShellSpoutAreaValue.Location = new System.Drawing.Point(121, 78));
			this.lblShellSpoutAreaValue.Name = "lblShellSpoutAreaValue";
			this.lblShellSpoutAreaValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellSpoutAreaValue.Size = new System.Drawing.Size(102, 21));
			this.lblShellSpoutAreaValue.TabIndex = 9;
			this.lblShellSpoutAreaLabel.AutoSize = true;
			this.lblShellSpoutAreaLabel.BackColor = System.Drawing.SystemColors.Control;
			this.lblShellSpoutAreaLabel.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellSpoutAreaLabel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblShellSpoutAreaLabel.Location = new System.Drawing.Point(1, 82));
			this.lblShellSpoutAreaLabel.Name = "lblShellSpoutAreaLabel";
			this.lblShellSpoutAreaLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellSpoutAreaLabel.Size = new System.Drawing.Size(81, 13));
			this.lblShellSpoutAreaLabel.TabIndex = 8;
			this.lblShellSpoutAreaLabel.Tag = "LBL_TRAY_INPUT";
			this.lblShellSpoutAreaLabel.Text = "Spout Area [...]:";
			this.lblShellSpoutAreaLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblShellBottomWidthValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblShellBottomWidthValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblShellBottomWidthValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellBottomWidthValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblShellBottomWidthValue.Location = new System.Drawing.Point(121, 58));
			this.lblShellBottomWidthValue.Name = "lblShellBottomWidthValue";
			this.lblShellBottomWidthValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellBottomWidthValue.Size = new System.Drawing.Size(102, 21));
			this.lblShellBottomWidthValue.TabIndex = 7;
			this.lblShellBottomWidthLabel.AutoSize = true;
			this.lblShellBottomWidthLabel.BackColor = System.Drawing.SystemColors.Control;
			this.lblShellBottomWidthLabel.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellBottomWidthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblShellBottomWidthLabel.Location = new System.Drawing.Point(1, 62));
			this.lblShellBottomWidthLabel.Name = "lblShellBottomWidthLabel";
			this.lblShellBottomWidthLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellBottomWidthLabel.Size = new System.Drawing.Size(92, 13));
			this.lblShellBottomWidthLabel.TabIndex = 6;
			this.lblShellBottomWidthLabel.Tag = "LBL_TRAY_INPUT";
			this.lblShellBottomWidthLabel.Text = "Bottom Width [...]:";
			this.lblShellBottomWidthLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblShellTopWidthValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblShellTopWidthValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblShellTopWidthValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellTopWidthValue.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblShellTopWidthValue.Location = new System.Drawing.Point(121, 38));
			this.lblShellTopWidthValue.Name = "lblShellTopWidthValue";
			this.lblShellTopWidthValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellTopWidthValue.Size = new System.Drawing.Size(102, 21));
			this.lblShellTopWidthValue.TabIndex = 5;
			this.lblShellTopWidthLabel.AutoSize = true;
			this.lblShellTopWidthLabel.BackColor = System.Drawing.SystemColors.Control;
			this.lblShellTopWidthLabel.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblShellTopWidthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblShellTopWidthLabel.Location = new System.Drawing.Point(1, 42));
			this.lblShellTopWidthLabel.Name = "lblShellTopWidthLabel";
			this.lblShellTopWidthLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblShellTopWidthLabel.Size = new System.Drawing.Size(78, 13));
			this.lblShellTopWidthLabel.TabIndex = 4;
			this.lblShellTopWidthLabel.Tag = "LBL_TRAY_INPUT";
			this.lblShellTopWidthLabel.Text = "Top Width [...]:";
			this.lblShellTopWidthLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblCsHeight.AutoSize = true;
			this.lblCsHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblCsHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCsHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblCsHeight.Location = new System.Drawing.Point(1, 23));
			this.lblCsHeight.Name = "lblCsHeight";
			this.lblCsHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCsHeight.Size = new System.Drawing.Size(76, 13));
			this.lblCsHeight.TabIndex = 2;
			this.lblCsHeight.Tag = "LBL_TRAY_INPUT";
			this.lblCsHeight.Text = "CS Height [...]:";
			this.lblWeirHeight.AutoSize = true;
			this.lblWeirHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeirHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeirHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWeirHeight.Location = new System.Drawing.Point(1, 4));
			this.lblWeirHeight.Name = "lblWeirHeight";
			this.lblWeirHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeirHeight.Size = new System.Drawing.Size(84, 13));
			this.lblWeirHeight.TabIndex = 0;
			this.lblWeirHeight.Tag = "LBL_TRAY_INPUT";
			this.lblWeirHeight.Text = "Weir Height [...]:";
			this.fraShellMiddleHifi.Controls.Add(this.txtNumberOfSlots);
			this.fraShellMiddleHifi.Controls.Add(this.lblNumberOfSlots);
			point2 = (this.fraShellMiddleHifi.Location = new System.Drawing.Point(50, 90));
			this.fraShellMiddleHifi.Name = "fraShellMiddleHifi";
			size2 = (this.fraShellMiddleHifi.Size = new System.Drawing.Size(285, 19));
			this.fraShellMiddleHifi.TabIndex = 21;
			this.lblNumberOfSlots.AutoSize = true;
			this.lblNumberOfSlots.BackColor = System.Drawing.SystemColors.Control;
			this.lblNumberOfSlots.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfSlots.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNumberOfSlots.Location = new System.Drawing.Point(1, 4));
			this.lblNumberOfSlots.Name = "lblNumberOfSlots";
			this.lblNumberOfSlots.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfSlots.Size = new System.Drawing.Size(43, 13));
			this.lblNumberOfSlots.TabIndex = 0;
			this.lblNumberOfSlots.Text = "# Slots:";
			this.fraShellMiddle.Controls.Add(this.txtSlotHeight);
			this.fraShellMiddle.Controls.Add(this.lblSlotHeight);
			this.fraShellMiddle.Controls.Add(this.cboSlotType);
			this.fraShellMiddle.Controls.Add(this.lblSlotType);
			point2 = (this.fraShellMiddle.Location = new System.Drawing.Point(50, 45));
			this.fraShellMiddle.Name = "fraShellMiddle";
			size2 = (this.fraShellMiddle.Size = new System.Drawing.Size(285, 39));
			this.fraShellMiddle.TabIndex = 20;
			this.lblSlotHeight.AutoSize = true;
			this.lblSlotHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblSlotHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSlotHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSlotHeight.Location = new System.Drawing.Point(1, 24));
			this.lblSlotHeight.Name = "lblSlotHeight";
			this.lblSlotHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSlotHeight.Size = new System.Drawing.Size(80, 13));
			this.lblSlotHeight.TabIndex = 2;
			this.lblSlotHeight.Tag = "LBL_TRAY_INPUT";
			this.lblSlotHeight.Text = "Slot Height [...]:";
			this.cboSlotType.BackColor = System.Drawing.SystemColors.Window;
			this.cboSlotType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSlotType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSlotType.Location = new System.Drawing.Point(121, 0));
			this.cboSlotType.Name = "cboSlotType";
			this.cboSlotType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSlotType.Size = new System.Drawing.Size(102, 21));
			this.cboSlotType.Sorted = true;
			this.cboSlotType.TabIndex = 1;
			this.lblSlotType.AutoSize = true;
			this.lblSlotType.BackColor = System.Drawing.SystemColors.Control;
			this.lblSlotType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSlotType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSlotType.Location = new System.Drawing.Point(1, 4));
			this.lblSlotType.Name = "lblSlotType";
			this.lblSlotType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSlotType.Size = new System.Drawing.Size(55, 13));
			this.lblSlotType.TabIndex = 0;
			this.lblSlotType.Text = "Slot Type:";
			this.fraShellTop.Controls.Add(this.lblNumberOfCsa);
			this.fraShellTop.Controls.Add(this.lblTargetCSA);
			this.fraShellTop.Controls.Add(this.txtTargetCsa);
			this.fraShellTop.Controls.Add(this.cboNumberOfDowncomers);
			point2 = (this.fraShellTop.Location = new System.Drawing.Point(50, 0));
			this.fraShellTop.Name = "fraShellTop";
			size2 = (this.fraShellTop.Size = new System.Drawing.Size(285, 41));
			this.fraShellTop.TabIndex = 19;
			this.lblNumberOfCsa.AutoSize = true;
			this.lblNumberOfCsa.BackColor = System.Drawing.SystemColors.Control;
			this.lblNumberOfCsa.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfCsa.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNumberOfCsa.Location = new System.Drawing.Point(1, 23));
			this.lblNumberOfCsa.Name = "lblNumberOfCsa";
			this.lblNumberOfCsa.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfCsa.Size = new System.Drawing.Size(101, 13));
			this.lblNumberOfCsa.TabIndex = 2;
			this.lblNumberOfCsa.Text = "# Calming Sections:";
			this.lblTargetCSA.BackColor = System.Drawing.SystemColors.Control;
			this.lblTargetCSA.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTargetCSA.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTargetCSA.Location = new System.Drawing.Point(1, 1));
			this.lblTargetCSA.Name = "lblTargetCSA";
			this.lblTargetCSA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTargetCSA.Size = new System.Drawing.Size(109, 17));
			this.lblTargetCSA.TabIndex = 0;
			this.lblTargetCSA.Text = "Target CS Area [%]:";
			this.lblTargetCSA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.cboNumberOfDowncomers.BackColor = System.Drawing.SystemColors.Window;
			this.cboNumberOfDowncomers.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboNumberOfDowncomers.DropDownHeight = 250;
			this.cboNumberOfDowncomers.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboNumberOfDowncomers.IntegralHeight = false;
			point2 = (this.cboNumberOfDowncomers.Location = new System.Drawing.Point(121, 19));
			this.cboNumberOfDowncomers.Name = "cboNumberOfDowncomers";
			this.cboNumberOfDowncomers.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboNumberOfDowncomers.Size = new System.Drawing.Size(102, 21));
			this.cboNumberOfDowncomers.TabIndex = 3;
			this.fraPushValves_.BackColor = System.Drawing.SystemColors.Control;
			this.fraPushValves_.Controls.Add(this.lblPushValvesInfo);
			this.fraPushValves_.Controls.Add(this.cmdPushValvesDesign);
			this.fraPushValves_.Controls.Add(this.chkPushValves);
			this.fraPushValves_.Controls.Add(this.lblPushValves_);
			this.fraPushValves_.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraPushValves_.Location = new System.Drawing.Point(3, 665));
			this.fraPushValves_.Name = "fraPushValves_";
			this.fraPushValves_.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraPushValves_.Size = new System.Drawing.Size(285, 20));
			this.fraPushValves_.TabIndex = 18;
			this.lblPushValvesInfo.AutoSize = true;
			point2 = (this.lblPushValvesInfo.Location = new System.Drawing.Point(174, 3));
			this.lblPushValvesInfo.Name = "lblPushValvesInfo";
			size2 = (this.lblPushValvesInfo.Size = new System.Drawing.Size(106, 13));
			this.lblPushValvesInfo.TabIndex = 4;
			this.lblPushValvesInfo.Text = "MPV; Lift: 0.2500 [in]";
			this.cmdPushValvesDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPushValvesDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPushValvesDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPushValvesDesign.Location = new System.Drawing.Point(143, 0));
			this.cmdPushValvesDesign.Name = "cmdPushValvesDesign";
			this.cmdPushValvesDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPushValvesDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdPushValvesDesign.TabIndex = 3;
			this.cmdPushValvesDesign.Text = "...";
			this.cmdPushValvesDesign.UseVisualStyleBackColor = false;
			this.chkPushValves.BackColor = System.Drawing.SystemColors.Control;
			this.chkPushValves.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPushValves.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkPushValves.Location = new System.Drawing.Point(120, 3));
			this.chkPushValves.Name = "chkPushValves";
			this.chkPushValves.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkPushValves.Size = new System.Drawing.Size(17, 17));
			this.chkPushValves.TabIndex = 2;
			this.chkPushValves.UseVisualStyleBackColor = false;
			this.lblPushValves_.AutoSize = true;
			this.lblPushValves_.BackColor = System.Drawing.SystemColors.Control;
			this.lblPushValves_.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPushValves_.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPushValves_.Location = new System.Drawing.Point(1, 3));
			this.lblPushValves_.Name = "lblPushValves_";
			this.lblPushValves_.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPushValves_.Size = new System.Drawing.Size(69, 13));
			this.lblPushValves_.TabIndex = 1;
			this.lblPushValves_.Text = "Push Valves:";
			this.lblPushValves_.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraVaporTunnel.BackColor = System.Drawing.SystemColors.Control;
			this.fraVaporTunnel.Controls.Add(this.chkBaffleBar);
			this.fraVaporTunnel.Controls.Add(this.chkVaporTunnel);
			this.fraVaporTunnel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraVaporTunnel.Location = new System.Drawing.Point(3, 623));
			this.fraVaporTunnel.Name = "fraVaporTunnel";
			this.fraVaporTunnel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraVaporTunnel.Size = new System.Drawing.Size(285, 17));
			this.fraVaporTunnel.TabIndex = 16;
			this.chkBaffleBar.BackColor = System.Drawing.SystemColors.Control;
			this.chkBaffleBar.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkBaffleBar.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkBaffleBar.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkBaffleBar.Location = new System.Drawing.Point(56, 0));
			this.chkBaffleBar.Name = "chkBaffleBar";
			this.chkBaffleBar.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkBaffleBar.Size = new System.Drawing.Size(89, 17));
			this.chkBaffleBar.TabIndex = 0;
			this.chkBaffleBar.Text = "Baffle Bar";
			this.chkBaffleBar.UseVisualStyleBackColor = false;
			this.chkVaporTunnel.BackColor = System.Drawing.SystemColors.Control;
			this.chkVaporTunnel.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkVaporTunnel.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkVaporTunnel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkVaporTunnel.Location = new System.Drawing.Point(40, 0));
			this.chkVaporTunnel.Name = "chkVaporTunnel";
			this.chkVaporTunnel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkVaporTunnel.Size = new System.Drawing.Size(105, 17));
			this.chkVaporTunnel.TabIndex = 1;
			this.chkVaporTunnel.Text = "Vapor Tunnel";
			this.chkVaporTunnel.UseVisualStyleBackColor = false;
			this.fraClDistance.BackColor = System.Drawing.SystemColors.Control;
			this.fraClDistance.Controls.Add(this.chkCLDistanceLinked);
			this.fraClDistance.Controls.Add(this.txtOffCenterDistanceBtm);
			this.fraClDistance.Controls.Add(this.txtOffCenterDistanceTop);
			this.fraClDistance.Controls.Add(this.lblOffCenterDistance);
			this.fraClDistance.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraClDistance.Location = new System.Drawing.Point(3, 598));
			this.fraClDistance.Name = "fraClDistance";
			this.fraClDistance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraClDistance.Size = new System.Drawing.Size(285, 29));
			this.fraClDistance.TabIndex = 15;
			this.chkCLDistanceLinked.BackColor = System.Drawing.SystemColors.Control;
			this.chkCLDistanceLinked.Checked = true;
			this.chkCLDistanceLinked.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkCLDistanceLinked.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkCLDistanceLinked.Enabled = false;
			this.chkCLDistanceLinked.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkCLDistanceLinked.Location = new System.Drawing.Point(200, 9));
			this.chkCLDistanceLinked.Name = "chkCLDistanceLinked";
			this.chkCLDistanceLinked.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkCLDistanceLinked.Size = new System.Drawing.Size(65, 17));
			this.chkCLDistanceLinked.TabIndex = 3;
			this.chkCLDistanceLinked.Text = "linked";
			this.chkCLDistanceLinked.UseVisualStyleBackColor = false;
			this.txtOffCenterDistanceBtm.AcceptsReturn = true;
			this.txtOffCenterDistanceBtm.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterDistanceBtm.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterDistanceBtm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtOffCenterDistanceBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterDistanceBtm.Location = new System.Drawing.Point(154, 7));
			this.txtOffCenterDistanceBtm.MaxLength = 20;
			this.txtOffCenterDistanceBtm.Name = "txtOffCenterDistanceBtm";
			this.txtOffCenterDistanceBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterDistanceBtm.Size = new System.Drawing.Size(43, 20));
			this.txtOffCenterDistanceBtm.TabIndex = 2;
			this.txtOffCenterDistanceBtm.Text = " ";
			this.txtOffCenterDistanceTop.AcceptsReturn = true;
			this.txtOffCenterDistanceTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterDistanceTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterDistanceTop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtOffCenterDistanceTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterDistanceTop.Location = new System.Drawing.Point(112, 7));
			this.txtOffCenterDistanceTop.MaxLength = 20;
			this.txtOffCenterDistanceTop.Name = "txtOffCenterDistanceTop";
			this.txtOffCenterDistanceTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterDistanceTop.Size = new System.Drawing.Size(43, 20));
			this.txtOffCenterDistanceTop.TabIndex = 1;
			this.txtOffCenterDistanceTop.Text = " ";
			this.lblOffCenterDistance.BackColor = System.Drawing.SystemColors.Control;
			this.lblOffCenterDistance.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOffCenterDistance.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOffCenterDistance.Location = new System.Drawing.Point(1, -1));
			this.lblOffCenterDistance.Name = "lblOffCenterDistance";
			this.lblOffCenterDistance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOffCenterDistance.Size = new System.Drawing.Size(107, 30));
			this.lblOffCenterDistance.TabIndex = 0;
			this.lblOffCenterDistance.Tag = "LBL_TRAY_INPUT";
			this.lblOffCenterDistance.Text = "Distance C/L to Tower Wall [...]:";
			this.lblOffCenterDistance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.fraAntiJumpBaffle.BackColor = System.Drawing.SystemColors.Control;
			this.fraAntiJumpBaffle.Controls.Add(this.chkAntiJumpBaffleOffCenter);
			this.fraAntiJumpBaffle.Controls.Add(this.chkAntijumpBaffleCenter);
			this.fraAntiJumpBaffle.Controls.Add(this.lblAntiJumpBaffle);
			this.fraAntiJumpBaffle.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraAntiJumpBaffle.Location = new System.Drawing.Point(3, 640));
			this.fraAntiJumpBaffle.Name = "fraAntiJumpBaffle";
			this.fraAntiJumpBaffle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraAntiJumpBaffle.Size = new System.Drawing.Size(285, 18));
			this.fraAntiJumpBaffle.TabIndex = 17;
			this.chkAntiJumpBaffleOffCenter.BackColor = System.Drawing.SystemColors.Control;
			this.chkAntiJumpBaffleOffCenter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkAntiJumpBaffleOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkAntiJumpBaffleOffCenter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkAntiJumpBaffleOffCenter.Location = new System.Drawing.Point(228, 0));
			this.chkAntiJumpBaffleOffCenter.Name = "chkAntiJumpBaffleOffCenter";
			this.chkAntiJumpBaffleOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkAntiJumpBaffleOffCenter.Size = new System.Drawing.Size(17, 17));
			this.chkAntiJumpBaffleOffCenter.TabIndex = 2;
			this.chkAntiJumpBaffleOffCenter.UseVisualStyleBackColor = false;
			this.chkAntijumpBaffleCenter.BackColor = System.Drawing.SystemColors.Control;
			this.chkAntijumpBaffleCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkAntijumpBaffleCenter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkAntijumpBaffleCenter.Location = new System.Drawing.Point(172, 0));
			this.chkAntijumpBaffleCenter.Name = "chkAntijumpBaffleCenter";
			this.chkAntijumpBaffleCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkAntijumpBaffleCenter.Size = new System.Drawing.Size(17, 17));
			this.chkAntijumpBaffleCenter.TabIndex = 1;
			this.chkAntijumpBaffleCenter.UseVisualStyleBackColor = false;
			this.lblAntiJumpBaffle.BackColor = System.Drawing.SystemColors.Control;
			this.lblAntiJumpBaffle.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblAntiJumpBaffle.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblAntiJumpBaffle.Location = new System.Drawing.Point(7, 0));
			this.lblAntiJumpBaffle.Name = "lblAntiJumpBaffle";
			this.lblAntiJumpBaffle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblAntiJumpBaffle.Size = new System.Drawing.Size(101, 18));
			this.lblAntiJumpBaffle.TabIndex = 0;
			this.lblAntiJumpBaffle.Text = "Anti-Jump-Baffle:";
			this.lblAntiJumpBaffle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.fraSpoutArea.BackColor = System.Drawing.SystemColors.Control;
			this.fraSpoutArea.Controls.Add(this.cmdSpoutAreaDesign);
			this.fraSpoutArea.Controls.Add(this.txtSpoutAreaOffCenter);
			this.fraSpoutArea.Controls.Add(this.txtSpoutAreaCenter);
			this.fraSpoutArea.Controls.Add(this.txtSpoutAreaSide);
			this.fraSpoutArea.Controls.Add(this.lblSpoutArea);
			this.fraSpoutArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraSpoutArea.Location = new System.Drawing.Point(3, 581));
			this.fraSpoutArea.Name = "fraSpoutArea";
			this.fraSpoutArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraSpoutArea.Size = new System.Drawing.Size(285, 20));
			this.fraSpoutArea.TabIndex = 14;
			this.cmdSpoutAreaDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSpoutAreaDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSpoutAreaDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdSpoutAreaDesign.Location = new System.Drawing.Point(263, -1));
			this.cmdSpoutAreaDesign.Name = "cmdSpoutAreaDesign";
			this.cmdSpoutAreaDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSpoutAreaDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdSpoutAreaDesign.TabIndex = 4;
			this.cmdSpoutAreaDesign.Text = "...";
			this.cmdSpoutAreaDesign.UseVisualStyleBackColor = false;
			this.txtSpoutAreaOffCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSpoutAreaOffCenter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSpoutAreaOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtSpoutAreaOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSpoutAreaOffCenter.Location = new System.Drawing.Point(220, 0));
			this.txtSpoutAreaOffCenter.Name = "txtSpoutAreaOffCenter";
			this.txtSpoutAreaOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSpoutAreaOffCenter.Size = new System.Drawing.Size(43, 19));
			this.txtSpoutAreaOffCenter.TabIndex = 3;
			this.txtSpoutAreaOffCenter.Text = "N/A";
			this.txtSpoutAreaCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSpoutAreaCenter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSpoutAreaCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtSpoutAreaCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSpoutAreaCenter.Location = new System.Drawing.Point(154, 0));
			this.txtSpoutAreaCenter.Name = "txtSpoutAreaCenter";
			this.txtSpoutAreaCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSpoutAreaCenter.Size = new System.Drawing.Size(43, 19));
			this.txtSpoutAreaCenter.TabIndex = 2;
			this.txtSpoutAreaCenter.Text = "N/A";
			this.txtSpoutAreaSide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSpoutAreaSide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSpoutAreaSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtSpoutAreaSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSpoutAreaSide.Location = new System.Drawing.Point(111, 0));
			this.txtSpoutAreaSide.Name = "txtSpoutAreaSide";
			this.txtSpoutAreaSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSpoutAreaSide.Size = new System.Drawing.Size(43, 19));
			this.txtSpoutAreaSide.TabIndex = 1;
			this.txtSpoutAreaSide.Text = "N/A";
			this.lblSpoutArea.AutoSize = true;
			this.lblSpoutArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblSpoutArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSpoutArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSpoutArea.Location = new System.Drawing.Point(1, 1));
			this.lblSpoutArea.Name = "lblSpoutArea";
			this.lblSpoutArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSpoutArea.Size = new System.Drawing.Size(81, 13));
			this.lblSpoutArea.TabIndex = 0;
			this.lblSpoutArea.Tag = "LBL_TRAY_INPUT";
			this.lblSpoutArea.Text = "Spout Area [...]:";
			this.lblSpoutArea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraRadiusTips.BackColor = System.Drawing.SystemColors.Control;
			this.fraRadiusTips.Controls.Add(this.chkRadiusTipsOffCenter);
			this.fraRadiusTips.Controls.Add(this.chkRadiusTipsCenter);
			this.fraRadiusTips.Controls.Add(this.chkRadiusTipsSide);
			this.fraRadiusTips.Controls.Add(this.lblRadiusTips);
			this.fraRadiusTips.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraRadiusTips.Location = new System.Drawing.Point(3, 565));
			this.fraRadiusTips.Name = "fraRadiusTips";
			this.fraRadiusTips.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraRadiusTips.Size = new System.Drawing.Size(285, 16));
			this.fraRadiusTips.TabIndex = 13;
			this.chkRadiusTipsOffCenter.BackColor = System.Drawing.SystemColors.Control;
			this.chkRadiusTipsOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkRadiusTipsOffCenter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkRadiusTipsOffCenter.Location = new System.Drawing.Point(232, 1));
			this.chkRadiusTipsOffCenter.Name = "chkRadiusTipsOffCenter";
			this.chkRadiusTipsOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkRadiusTipsOffCenter.Size = new System.Drawing.Size(27, 14));
			this.chkRadiusTipsOffCenter.TabIndex = 3;
			this.chkRadiusTipsOffCenter.Tag = "DN_OC_RADIUS";
			this.chkRadiusTipsOffCenter.Text = " ";
			this.chkRadiusTipsOffCenter.UseVisualStyleBackColor = false;
			this.chkRadiusTipsCenter.BackColor = System.Drawing.SystemColors.Control;
			this.chkRadiusTipsCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkRadiusTipsCenter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkRadiusTipsCenter.Location = new System.Drawing.Point(172, 1));
			this.chkRadiusTipsCenter.Name = "chkRadiusTipsCenter";
			this.chkRadiusTipsCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkRadiusTipsCenter.Size = new System.Drawing.Size(27, 14));
			this.chkRadiusTipsCenter.TabIndex = 2;
			this.chkRadiusTipsCenter.Tag = "DN_CT_RADIUS";
			this.chkRadiusTipsCenter.Text = " ";
			this.chkRadiusTipsCenter.UseVisualStyleBackColor = false;
			this.chkRadiusTipsSide.BackColor = System.Drawing.SystemColors.Control;
			this.chkRadiusTipsSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkRadiusTipsSide.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkRadiusTipsSide.Location = new System.Drawing.Point(130, 1));
			this.chkRadiusTipsSide.Name = "chkRadiusTipsSide";
			this.chkRadiusTipsSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkRadiusTipsSide.Size = new System.Drawing.Size(14, 14));
			this.chkRadiusTipsSide.TabIndex = 1;
			this.chkRadiusTipsSide.Tag = "DN_SD_RADIUS";
			this.chkRadiusTipsSide.Text = " ";
			this.chkRadiusTipsSide.UseVisualStyleBackColor = false;
			this.lblRadiusTips.AutoSize = true;
			this.lblRadiusTips.BackColor = System.Drawing.SystemColors.Control;
			this.lblRadiusTips.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRadiusTips.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblRadiusTips.Location = new System.Drawing.Point(1, 0));
			this.lblRadiusTips.Name = "lblRadiusTips";
			this.lblRadiusTips.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRadiusTips.Size = new System.Drawing.Size(66, 13));
			this.lblRadiusTips.TabIndex = 0;
			this.lblRadiusTips.Tag = "LBL_TRAY_INPUT";
			this.lblRadiusTips.Text = "Radius Tips:";
			this.lblRadiusTips.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraRecessedPan.BackColor = System.Drawing.SystemColors.Control;
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanWidthSide);
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanWidthCenter);
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanWidthOffCenter);
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanDepthOffCenter);
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanDepthCenter);
			this.fraRecessedPan.Controls.Add(this.txtDCRecessedPanDepthSide);
			this.fraRecessedPan.Controls.Add(this.lblDCRecessedPanWidth);
			this.fraRecessedPan.Controls.Add(this.lblDcRecPanDepth);
			this.fraRecessedPan.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraRecessedPan.Location = new System.Drawing.Point(3, 528));
			this.fraRecessedPan.Name = "fraRecessedPan";
			this.fraRecessedPan.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraRecessedPan.Size = new System.Drawing.Size(285, 39));
			this.fraRecessedPan.TabIndex = 12;
			this.txtDCRecessedPanWidthSide.AcceptsReturn = true;
			this.txtDCRecessedPanWidthSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanWidthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanWidthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanWidthSide.Location = new System.Drawing.Point(111, 19));
			this.txtDCRecessedPanWidthSide.MaxLength = 20;
			this.txtDCRecessedPanWidthSide.Name = "txtDCRecessedPanWidthSide";
			this.txtDCRecessedPanWidthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanWidthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanWidthSide.TabIndex = 5;
			this.txtDCRecessedPanWidthSide.Tag = "DN_SD_REC_PAN_WIDTH";
			this.txtDCRecessedPanWidthSide.Text = "0";
			this.txtDCRecessedPanWidthCenter.AcceptsReturn = true;
			this.txtDCRecessedPanWidthCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanWidthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanWidthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanWidthCenter.Location = new System.Drawing.Point(153, 19));
			this.txtDCRecessedPanWidthCenter.MaxLength = 20;
			this.txtDCRecessedPanWidthCenter.Name = "txtDCRecessedPanWidthCenter";
			this.txtDCRecessedPanWidthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanWidthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanWidthCenter.TabIndex = 6;
			this.txtDCRecessedPanWidthCenter.Tag = "DN_CT_REC_PAN_WIDTH";
			this.txtDCRecessedPanWidthCenter.Text = "N/A";
			this.txtDCRecessedPanWidthOffCenter.AcceptsReturn = true;
			this.txtDCRecessedPanWidthOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanWidthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanWidthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanWidthOffCenter.Location = new System.Drawing.Point(219, 19));
			this.txtDCRecessedPanWidthOffCenter.MaxLength = 20;
			this.txtDCRecessedPanWidthOffCenter.Name = "txtDCRecessedPanWidthOffCenter";
			this.txtDCRecessedPanWidthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanWidthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanWidthOffCenter.TabIndex = 7;
			this.txtDCRecessedPanWidthOffCenter.Tag = "DN_OC_REC_PAN_WIDTH";
			this.txtDCRecessedPanWidthOffCenter.Text = "N/A";
			this.txtDCRecessedPanDepthOffCenter.AcceptsReturn = true;
			this.txtDCRecessedPanDepthOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanDepthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanDepthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanDepthOffCenter.Location = new System.Drawing.Point(219, 0));
			this.txtDCRecessedPanDepthOffCenter.MaxLength = 20;
			this.txtDCRecessedPanDepthOffCenter.Name = "txtDCRecessedPanDepthOffCenter";
			this.txtDCRecessedPanDepthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanDepthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanDepthOffCenter.TabIndex = 3;
			this.txtDCRecessedPanDepthOffCenter.Tag = "DN_OC_REC_PAN_DEPTH";
			this.txtDCRecessedPanDepthOffCenter.Text = "N/A";
			this.txtDCRecessedPanDepthCenter.AcceptsReturn = true;
			this.txtDCRecessedPanDepthCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanDepthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanDepthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanDepthCenter.Location = new System.Drawing.Point(153, 0));
			this.txtDCRecessedPanDepthCenter.MaxLength = 20;
			this.txtDCRecessedPanDepthCenter.Name = "txtDCRecessedPanDepthCenter";
			this.txtDCRecessedPanDepthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanDepthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanDepthCenter.TabIndex = 2;
			this.txtDCRecessedPanDepthCenter.Tag = "DN_CT_REC_PAN_DEPTH";
			this.txtDCRecessedPanDepthCenter.Text = "N/A";
			this.txtDCRecessedPanDepthSide.AcceptsReturn = true;
			this.txtDCRecessedPanDepthSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRecessedPanDepthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRecessedPanDepthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRecessedPanDepthSide.Location = new System.Drawing.Point(111, 0));
			this.txtDCRecessedPanDepthSide.MaxLength = 20;
			this.txtDCRecessedPanDepthSide.Name = "txtDCRecessedPanDepthSide";
			this.txtDCRecessedPanDepthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRecessedPanDepthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCRecessedPanDepthSide.TabIndex = 1;
			this.txtDCRecessedPanDepthSide.Tag = "DN_SD_REC_PAN_DEPTH";
			this.txtDCRecessedPanDepthSide.Text = "0";
			this.lblDCRecessedPanWidth.AutoSize = true;
			this.lblDCRecessedPanWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCRecessedPanWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCRecessedPanWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCRecessedPanWidth.Location = new System.Drawing.Point(1, 22));
			this.lblDCRecessedPanWidth.Name = "lblDCRecessedPanWidth";
			this.lblDCRecessedPanWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCRecessedPanWidth.Size = new System.Drawing.Size(104, 13));
			this.lblDCRecessedPanWidth.TabIndex = 4;
			this.lblDCRecessedPanWidth.Tag = "LBL_TRAY_INPUT";
			this.lblDCRecessedPanWidth.Text = "Rec. Pan Width [...]:";
			this.lblDcRecPanDepth.AutoSize = true;
			this.lblDcRecPanDepth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcRecPanDepth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcRecPanDepth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcRecPanDepth.Location = new System.Drawing.Point(1, 3));
			this.lblDcRecPanDepth.Name = "lblDcRecPanDepth";
			this.lblDcRecPanDepth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcRecPanDepth.Size = new System.Drawing.Size(105, 13));
			this.lblDcRecPanDepth.TabIndex = 0;
			this.lblDcRecPanDepth.Tag = "LBL_TRAY_INPUT";
			this.lblDcRecPanDepth.Text = "Rec. Pan Depth [...]:";
			this.fraClearance.BackColor = System.Drawing.SystemColors.Control;
			this.fraClearance.Controls.Add(this.txtDCInletWeirHeightSide);
			this.fraClearance.Controls.Add(this.txtDCInletWeirHeightCenter);
			this.fraClearance.Controls.Add(this.txtDCInletWeirHeightOffCenter);
			this.fraClearance.Controls.Add(this.txtDCClearanceLengthCenter);
			this.fraClearance.Controls.Add(this.txtDCClearanceLengthOffCenter);
			this.fraClearance.Controls.Add(this.txtDCClearanceLengthOffCenterOutboard);
			this.fraClearance.Controls.Add(this.txtDCClearanceLengthSide);
			this.fraClearance.Controls.Add(this.txtDCClearanceBlankingSide);
			this.fraClearance.Controls.Add(this.txtDCClearanceBlankingOffCenterOutboard);
			this.fraClearance.Controls.Add(this.txtDCClearanceBlankingOffCenter);
			this.fraClearance.Controls.Add(this.txtDCClearanceBlankingCenter);
			this.fraClearance.Controls.Add(this.lblDCInletWeirHeight);
			this.fraClearance.Controls.Add(this.lblDCClearanceLength);
			this.fraClearance.Controls.Add(this.lblDCClearanceBlanking);
			this.fraClearance.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraClearance.Location = new System.Drawing.Point(3, 470));
			this.fraClearance.Name = "fraClearance";
			this.fraClearance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraClearance.Size = new System.Drawing.Size(285, 57));
			this.fraClearance.TabIndex = 11;
			this.txtDCInletWeirHeightSide.AcceptsReturn = true;
			this.txtDCInletWeirHeightSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCInletWeirHeightSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCInletWeirHeightSide.Enabled = false;
			this.txtDCInletWeirHeightSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCInletWeirHeightSide.Location = new System.Drawing.Point(111, 38));
			this.txtDCInletWeirHeightSide.MaxLength = 20;
			this.txtDCInletWeirHeightSide.Name = "txtDCInletWeirHeightSide";
			this.txtDCInletWeirHeightSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCInletWeirHeightSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCInletWeirHeightSide.TabIndex = 11;
			this.txtDCInletWeirHeightSide.Tag = "DN_SD_IN_WIER_HT";
			this.txtDCInletWeirHeightSide.Text = "N/A";
			this.txtDCInletWeirHeightCenter.AcceptsReturn = true;
			this.txtDCInletWeirHeightCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCInletWeirHeightCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCInletWeirHeightCenter.Enabled = false;
			this.txtDCInletWeirHeightCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCInletWeirHeightCenter.Location = new System.Drawing.Point(153, 38));
			this.txtDCInletWeirHeightCenter.MaxLength = 20;
			this.txtDCInletWeirHeightCenter.Name = "txtDCInletWeirHeightCenter";
			this.txtDCInletWeirHeightCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCInletWeirHeightCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCInletWeirHeightCenter.TabIndex = 12;
			this.txtDCInletWeirHeightCenter.Tag = "DN_CT_IN_WIER_HT";
			this.txtDCInletWeirHeightCenter.Text = "N/A";
			this.txtDCInletWeirHeightOffCenter.AcceptsReturn = true;
			this.txtDCInletWeirHeightOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCInletWeirHeightOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCInletWeirHeightOffCenter.Enabled = false;
			this.txtDCInletWeirHeightOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCInletWeirHeightOffCenter.Location = new System.Drawing.Point(219, 38));
			this.txtDCInletWeirHeightOffCenter.MaxLength = 20;
			this.txtDCInletWeirHeightOffCenter.Name = "txtDCInletWeirHeightOffCenter";
			this.txtDCInletWeirHeightOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCInletWeirHeightOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCInletWeirHeightOffCenter.TabIndex = 13;
			this.txtDCInletWeirHeightOffCenter.Tag = "DN_OC_IN_WIER_HT";
			this.txtDCInletWeirHeightOffCenter.Text = "N/A";
			this.txtDCClearanceLengthCenter.AcceptsReturn = true;
			this.txtDCClearanceLengthCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCClearanceLengthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceLengthCenter.Enabled = false;
			this.txtDCClearanceLengthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceLengthCenter.Location = new System.Drawing.Point(153, 0));
			this.txtDCClearanceLengthCenter.MaxLength = 0;
			this.txtDCClearanceLengthCenter.Name = "txtDCClearanceLengthCenter";
			this.txtDCClearanceLengthCenter.ReadOnly = true;
			this.txtDCClearanceLengthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceLengthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceLengthCenter.TabIndex = 2;
			this.txtDCClearanceLengthCenter.TabStop = false;
			this.txtDCClearanceLengthCenter.Text = "N/A";
			this.txtDCClearanceLengthOffCenter.AcceptsReturn = true;
			this.txtDCClearanceLengthOffCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCClearanceLengthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceLengthOffCenter.Enabled = false;
			this.txtDCClearanceLengthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceLengthOffCenter.Location = new System.Drawing.Point(195, 0));
			this.txtDCClearanceLengthOffCenter.MaxLength = 0;
			this.txtDCClearanceLengthOffCenter.Name = "txtDCClearanceLengthOffCenter";
			this.txtDCClearanceLengthOffCenter.ReadOnly = true;
			this.txtDCClearanceLengthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceLengthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceLengthOffCenter.TabIndex = 3;
			this.txtDCClearanceLengthOffCenter.TabStop = false;
			this.txtDCClearanceLengthOffCenter.Text = "N/A";
			this.txtDCClearanceLengthOffCenterOutboard.AcceptsReturn = true;
			this.txtDCClearanceLengthOffCenterOutboard.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCClearanceLengthOffCenterOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceLengthOffCenterOutboard.Enabled = false;
			this.txtDCClearanceLengthOffCenterOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceLengthOffCenterOutboard.Location = new System.Drawing.Point(237, 0));
			this.txtDCClearanceLengthOffCenterOutboard.MaxLength = 0;
			this.txtDCClearanceLengthOffCenterOutboard.Name = "txtDCClearanceLengthOffCenterOutboard";
			this.txtDCClearanceLengthOffCenterOutboard.ReadOnly = true;
			this.txtDCClearanceLengthOffCenterOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceLengthOffCenterOutboard.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceLengthOffCenterOutboard.TabIndex = 4;
			this.txtDCClearanceLengthOffCenterOutboard.TabStop = false;
			this.txtDCClearanceLengthOffCenterOutboard.Text = "N/A";
			this.txtDCClearanceLengthSide.AcceptsReturn = true;
			this.txtDCClearanceLengthSide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCClearanceLengthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceLengthSide.Enabled = false;
			this.txtDCClearanceLengthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceLengthSide.Location = new System.Drawing.Point(111, 0));
			this.txtDCClearanceLengthSide.MaxLength = 0;
			this.txtDCClearanceLengthSide.Name = "txtDCClearanceLengthSide";
			this.txtDCClearanceLengthSide.ReadOnly = true;
			this.txtDCClearanceLengthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceLengthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceLengthSide.TabIndex = 1;
			this.txtDCClearanceLengthSide.TabStop = false;
			this.txtDCClearanceLengthSide.Text = "N/A";
			this.txtDCClearanceBlankingSide.AcceptsReturn = true;
			this.txtDCClearanceBlankingSide.BackColor = System.Drawing.Color.White;
			this.txtDCClearanceBlankingSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceBlankingSide.Enabled = false;
			this.txtDCClearanceBlankingSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceBlankingSide.Location = new System.Drawing.Point(111, 19));
			this.txtDCClearanceBlankingSide.MaxLength = 0;
			this.txtDCClearanceBlankingSide.Name = "txtDCClearanceBlankingSide";
			this.txtDCClearanceBlankingSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceBlankingSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceBlankingSide.TabIndex = 6;
			this.txtDCClearanceBlankingSide.Text = "N/A";
			this.txtDCClearanceBlankingOffCenterOutboard.AcceptsReturn = true;
			this.txtDCClearanceBlankingOffCenterOutboard.BackColor = System.Drawing.Color.White;
			this.txtDCClearanceBlankingOffCenterOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceBlankingOffCenterOutboard.Enabled = false;
			this.txtDCClearanceBlankingOffCenterOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceBlankingOffCenterOutboard.Location = new System.Drawing.Point(237, 19));
			this.txtDCClearanceBlankingOffCenterOutboard.MaxLength = 0;
			this.txtDCClearanceBlankingOffCenterOutboard.Name = "txtDCClearanceBlankingOffCenterOutboard";
			this.txtDCClearanceBlankingOffCenterOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceBlankingOffCenterOutboard.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceBlankingOffCenterOutboard.TabIndex = 9;
			this.txtDCClearanceBlankingOffCenterOutboard.Text = "N/A";
			this.txtDCClearanceBlankingOffCenter.AcceptsReturn = true;
			this.txtDCClearanceBlankingOffCenter.BackColor = System.Drawing.Color.White;
			this.txtDCClearanceBlankingOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceBlankingOffCenter.Enabled = false;
			this.txtDCClearanceBlankingOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceBlankingOffCenter.Location = new System.Drawing.Point(195, 19));
			this.txtDCClearanceBlankingOffCenter.MaxLength = 0;
			this.txtDCClearanceBlankingOffCenter.Name = "txtDCClearanceBlankingOffCenter";
			this.txtDCClearanceBlankingOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceBlankingOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceBlankingOffCenter.TabIndex = 8;
			this.txtDCClearanceBlankingOffCenter.Text = "N/A";
			this.txtDCClearanceBlankingCenter.AcceptsReturn = true;
			this.txtDCClearanceBlankingCenter.BackColor = System.Drawing.Color.White;
			this.txtDCClearanceBlankingCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCClearanceBlankingCenter.Enabled = false;
			this.txtDCClearanceBlankingCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCClearanceBlankingCenter.Location = new System.Drawing.Point(153, 19));
			this.txtDCClearanceBlankingCenter.MaxLength = 0;
			this.txtDCClearanceBlankingCenter.Name = "txtDCClearanceBlankingCenter";
			this.txtDCClearanceBlankingCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCClearanceBlankingCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCClearanceBlankingCenter.TabIndex = 7;
			this.txtDCClearanceBlankingCenter.Text = "N/A";
			this.lblDCInletWeirHeight.AutoSize = true;
			this.lblDCInletWeirHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCInletWeirHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCInletWeirHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCInletWeirHeight.Location = new System.Drawing.Point(1, 42));
			this.lblDCInletWeirHeight.Name = "lblDCInletWeirHeight";
			this.lblDCInletWeirHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCInletWeirHeight.Size = new System.Drawing.Size(93, 13));
			this.lblDCInletWeirHeight.TabIndex = 10;
			this.lblDCInletWeirHeight.Tag = "LBL_TRAY_INPUT";
			this.lblDCInletWeirHeight.Text = "Inlet Weir Hgt [...]:";
			this.lblDCClearanceLength.AutoSize = true;
			this.lblDCClearanceLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCClearanceLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCClearanceLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCClearanceLength.Location = new System.Drawing.Point(1, 4));
			this.lblDCClearanceLength.Name = "lblDCClearanceLength";
			this.lblDCClearanceLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCClearanceLength.Size = new System.Drawing.Size(97, 13));
			this.lblDCClearanceLength.TabIndex = 0;
			this.lblDCClearanceLength.Text = "Clearance Len [...]:";
			this.lblDCClearanceBlanking.AutoSize = true;
			this.lblDCClearanceBlanking.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCClearanceBlanking.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCClearanceBlanking.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCClearanceBlanking.Location = new System.Drawing.Point(1, 23));
			this.lblDCClearanceBlanking.Name = "lblDCClearanceBlanking";
			this.lblDCClearanceBlanking.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCClearanceBlanking.Size = new System.Drawing.Size(107, 13));
			this.lblDCClearanceBlanking.TabIndex = 5;
			this.lblDCClearanceBlanking.Text = "Eff. Clear Length [...]:";
			this.fraDcBasics.BackColor = System.Drawing.SystemColors.Control;
			this.fraDcBasics.Controls.Add(this.txtDCBottomWithCenter);
			this.fraDcBasics.Controls.Add(this.txtDCBottomWithSide);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirLengthOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirLengthOffCenterOutboard);
			this.fraDcBasics.Controls.Add(this.txtDCUnderflowClearanceOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirHeightOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirPicketingSide);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirPicketingCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirPicketingOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirPicketingOffCenterOutboard);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirLengthSide);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirLengthCenter);
			this.fraDcBasics.Controls.Add(this.txtDCBottomWithOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCTopWidthOffCenter);
			this.fraDcBasics.Controls.Add(this.txtDCTopWidthCenter);
			this.fraDcBasics.Controls.Add(this.txtDCUnderflowClearanceCenter);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirHeightCenter);
			this.fraDcBasics.Controls.Add(this.txtDCTopWidthSide);
			this.fraDcBasics.Controls.Add(this.txtDCUnderflowClearanceSide);
			this.fraDcBasics.Controls.Add(this.txtDCOutletWeirHeightSide);
			this.fraDcBasics.Controls.Add(this.lblDCOutletWeirPicketing);
			this.fraDcBasics.Controls.Add(this.lblDCOutletWeirLength);
			this.fraDcBasics.Controls.Add(this.lblInboardOutboard);
			this.fraDcBasics.Controls.Add(this.lblDcBottomWidth);
			this.fraDcBasics.Controls.Add(this.lblDCTopWidth);
			this.fraDcBasics.Controls.Add(this.lblDCOutletWeirHeight);
			this.fraDcBasics.Controls.Add(this.lblDcClearanceHeight);
			this.fraDcBasics.Controls.Add(this.lblSide);
			this.fraDcBasics.Controls.Add(this.lblCenter);
			this.fraDcBasics.Controls.Add(this.lblOffCenter);
			this.fraDcBasics.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraDcBasics.Location = new System.Drawing.Point(3, 329));
			this.fraDcBasics.Name = "fraDcBasics";
			this.fraDcBasics.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraDcBasics.Size = new System.Drawing.Size(285, 140));
			this.fraDcBasics.TabIndex = 10;
			this.txtDCBottomWithCenter.AcceptsReturn = true;
			this.txtDCBottomWithCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithCenter.Enabled = false;
			this.txtDCBottomWithCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithCenter.Location = new System.Drawing.Point(153, 45));
			this.txtDCBottomWithCenter.MaxLength = 20;
			this.txtDCBottomWithCenter.Name = "txtDCBottomWithCenter";
			this.txtDCBottomWithCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithCenter.TabIndex = 10;
			this.txtDCBottomWithCenter.Tag = "DN_CT_BTM_WIDTH";
			this.txtDCBottomWithCenter.Text = "N/A";
			this.txtDCBottomWithSide.AcceptsReturn = true;
			this.txtDCBottomWithSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithSide.Enabled = false;
			this.txtDCBottomWithSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithSide.Location = new System.Drawing.Point(111, 45));
			this.txtDCBottomWithSide.MaxLength = 20;
			this.txtDCBottomWithSide.Name = "txtDCBottomWithSide";
			this.txtDCBottomWithSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithSide.TabIndex = 9;
			this.txtDCBottomWithSide.Tag = "DN_SD_BTM_WIDTH";
			this.txtDCBottomWithSide.Text = "N/A";
			this.txtDCOutletWeirLengthOffCenter.AcceptsReturn = true;
			this.txtDCOutletWeirLengthOffCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCOutletWeirLengthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirLengthOffCenter.Enabled = false;
			this.txtDCOutletWeirLengthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirLengthOffCenter.Location = new System.Drawing.Point(195, 102));
			this.txtDCOutletWeirLengthOffCenter.MaxLength = 20;
			this.txtDCOutletWeirLengthOffCenter.Name = "txtDCOutletWeirLengthOffCenter";
			this.txtDCOutletWeirLengthOffCenter.ReadOnly = true;
			this.txtDCOutletWeirLengthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirLengthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirLengthOffCenter.TabIndex = 23;
			this.txtDCOutletWeirLengthOffCenter.TabStop = false;
			this.txtDCOutletWeirLengthOffCenter.Tag = "DN_OC_OUT_WIER_HT";
			this.txtDCOutletWeirLengthOffCenter.Text = "N/A";
			this.txtDCOutletWeirLengthOffCenterOutboard.AcceptsReturn = true;
			this.txtDCOutletWeirLengthOffCenterOutboard.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCOutletWeirLengthOffCenterOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirLengthOffCenterOutboard.Enabled = false;
			this.txtDCOutletWeirLengthOffCenterOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirLengthOffCenterOutboard.Location = new System.Drawing.Point(237, 102));
			this.txtDCOutletWeirLengthOffCenterOutboard.MaxLength = 0;
			this.txtDCOutletWeirLengthOffCenterOutboard.Name = "txtDCOutletWeirLengthOffCenterOutboard";
			this.txtDCOutletWeirLengthOffCenterOutboard.ReadOnly = true;
			this.txtDCOutletWeirLengthOffCenterOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirLengthOffCenterOutboard.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirLengthOffCenterOutboard.TabIndex = 24;
			this.txtDCOutletWeirLengthOffCenterOutboard.TabStop = false;
			this.txtDCOutletWeirLengthOffCenterOutboard.Text = "N/A";
			this.txtDCUnderflowClearanceOffCenter.AcceptsReturn = true;
			this.txtDCUnderflowClearanceOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceOffCenter.Enabled = false;
			this.txtDCUnderflowClearanceOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceOffCenter.Location = new System.Drawing.Point(219, 83));
			this.txtDCUnderflowClearanceOffCenter.MaxLength = 20;
			this.txtDCUnderflowClearanceOffCenter.Name = "txtDCUnderflowClearanceOffCenter";
			this.txtDCUnderflowClearanceOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceOffCenter.TabIndex = 19;
			this.txtDCUnderflowClearanceOffCenter.Tag = "DN_OC_UNDERFLOW_CLR";
			this.txtDCUnderflowClearanceOffCenter.Text = "N/A";
			this.txtDCOutletWeirHeightOffCenter.AcceptsReturn = true;
			this.txtDCOutletWeirHeightOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCOutletWeirHeightOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirHeightOffCenter.Enabled = false;
			this.txtDCOutletWeirHeightOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirHeightOffCenter.Location = new System.Drawing.Point(219, 64));
			this.txtDCOutletWeirHeightOffCenter.MaxLength = 20;
			this.txtDCOutletWeirHeightOffCenter.Name = "txtDCOutletWeirHeightOffCenter";
			this.txtDCOutletWeirHeightOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirHeightOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirHeightOffCenter.TabIndex = 15;
			this.txtDCOutletWeirHeightOffCenter.Tag = "DN_OC_OUT_WIER_HT";
			this.txtDCOutletWeirHeightOffCenter.Text = "N/A";
			this.txtDCOutletWeirPicketingSide.AcceptsReturn = true;
			this.txtDCOutletWeirPicketingSide.BackColor = System.Drawing.Color.White;
			this.txtDCOutletWeirPicketingSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirPicketingSide.Enabled = false;
			this.txtDCOutletWeirPicketingSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirPicketingSide.Location = new System.Drawing.Point(111, 120));
			this.txtDCOutletWeirPicketingSide.MaxLength = 20;
			this.txtDCOutletWeirPicketingSide.Name = "txtDCOutletWeirPicketingSide";
			this.txtDCOutletWeirPicketingSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirPicketingSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirPicketingSide.TabIndex = 26;
			this.txtDCOutletWeirPicketingSide.Tag = "DN_SD_OUT_WIER_HT";
			this.txtDCOutletWeirPicketingSide.Text = "N/A";
			this.txtDCOutletWeirPicketingCenter.AcceptsReturn = true;
			this.txtDCOutletWeirPicketingCenter.BackColor = System.Drawing.Color.White;
			this.txtDCOutletWeirPicketingCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirPicketingCenter.Enabled = false;
			this.txtDCOutletWeirPicketingCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirPicketingCenter.Location = new System.Drawing.Point(153, 120));
			this.txtDCOutletWeirPicketingCenter.MaxLength = 20;
			this.txtDCOutletWeirPicketingCenter.Name = "txtDCOutletWeirPicketingCenter";
			this.txtDCOutletWeirPicketingCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirPicketingCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirPicketingCenter.TabIndex = 27;
			this.txtDCOutletWeirPicketingCenter.Tag = "DN_CT_OUT_WIER_HT";
			this.txtDCOutletWeirPicketingCenter.Text = "N/A";
			this.txtDCOutletWeirPicketingOffCenter.AcceptsReturn = true;
			this.txtDCOutletWeirPicketingOffCenter.BackColor = System.Drawing.Color.White;
			this.txtDCOutletWeirPicketingOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirPicketingOffCenter.Enabled = false;
			this.txtDCOutletWeirPicketingOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirPicketingOffCenter.Location = new System.Drawing.Point(195, 120));
			this.txtDCOutletWeirPicketingOffCenter.MaxLength = 20;
			this.txtDCOutletWeirPicketingOffCenter.Name = "txtDCOutletWeirPicketingOffCenter";
			this.txtDCOutletWeirPicketingOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirPicketingOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirPicketingOffCenter.TabIndex = 28;
			this.txtDCOutletWeirPicketingOffCenter.Tag = "DN_OC_OUT_WIER_HT";
			this.txtDCOutletWeirPicketingOffCenter.Text = "N/A";
			this.txtDCOutletWeirPicketingOffCenterOutboard.AcceptsReturn = true;
			this.txtDCOutletWeirPicketingOffCenterOutboard.BackColor = System.Drawing.Color.White;
			this.txtDCOutletWeirPicketingOffCenterOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirPicketingOffCenterOutboard.Enabled = false;
			this.txtDCOutletWeirPicketingOffCenterOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirPicketingOffCenterOutboard.Location = new System.Drawing.Point(237, 120));
			this.txtDCOutletWeirPicketingOffCenterOutboard.MaxLength = 0;
			this.txtDCOutletWeirPicketingOffCenterOutboard.Name = "txtDCOutletWeirPicketingOffCenterOutboard";
			this.txtDCOutletWeirPicketingOffCenterOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirPicketingOffCenterOutboard.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirPicketingOffCenterOutboard.TabIndex = 29;
			this.txtDCOutletWeirPicketingOffCenterOutboard.Text = "N/A";
			this.txtDCOutletWeirLengthSide.AcceptsReturn = true;
			this.txtDCOutletWeirLengthSide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCOutletWeirLengthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirLengthSide.Enabled = false;
			this.txtDCOutletWeirLengthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirLengthSide.Location = new System.Drawing.Point(111, 102));
			this.txtDCOutletWeirLengthSide.MaxLength = 20;
			this.txtDCOutletWeirLengthSide.Name = "txtDCOutletWeirLengthSide";
			this.txtDCOutletWeirLengthSide.ReadOnly = true;
			this.txtDCOutletWeirLengthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirLengthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirLengthSide.TabIndex = 21;
			this.txtDCOutletWeirLengthSide.TabStop = false;
			this.txtDCOutletWeirLengthSide.Tag = "DN_SD_OUT_WIER_HT";
			this.txtDCOutletWeirLengthSide.Text = "N/A";
			this.txtDCOutletWeirLengthCenter.AcceptsReturn = true;
			this.txtDCOutletWeirLengthCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDCOutletWeirLengthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirLengthCenter.Enabled = false;
			this.txtDCOutletWeirLengthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirLengthCenter.Location = new System.Drawing.Point(153, 102));
			this.txtDCOutletWeirLengthCenter.MaxLength = 20;
			this.txtDCOutletWeirLengthCenter.Name = "txtDCOutletWeirLengthCenter";
			this.txtDCOutletWeirLengthCenter.ReadOnly = true;
			this.txtDCOutletWeirLengthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirLengthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirLengthCenter.TabIndex = 22;
			this.txtDCOutletWeirLengthCenter.TabStop = false;
			this.txtDCOutletWeirLengthCenter.Tag = "DN_CT_OUT_WIER_HT";
			this.txtDCOutletWeirLengthCenter.Text = "N/A";
			this.txtDCBottomWithOffCenter.AcceptsReturn = true;
			this.txtDCBottomWithOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithOffCenter.Enabled = false;
			this.txtDCBottomWithOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithOffCenter.Location = new System.Drawing.Point(219, 45));
			this.txtDCBottomWithOffCenter.MaxLength = 20;
			this.txtDCBottomWithOffCenter.Name = "txtDCBottomWithOffCenter";
			this.txtDCBottomWithOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithOffCenter.TabIndex = 11;
			this.txtDCBottomWithOffCenter.Tag = "DN_OC_BTM_WIDTH";
			this.txtDCBottomWithOffCenter.Text = "N/A";
			this.txtDCTopWidthOffCenter.AcceptsReturn = true;
			this.txtDCTopWidthOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthOffCenter.Enabled = false;
			this.txtDCTopWidthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopWidthOffCenter.Location = new System.Drawing.Point(219, 26));
			this.txtDCTopWidthOffCenter.MaxLength = 20;
			this.txtDCTopWidthOffCenter.Name = "txtDCTopWidthOffCenter";
			this.txtDCTopWidthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopWidthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthOffCenter.TabIndex = 7;
			this.txtDCTopWidthOffCenter.Tag = "DN_OC_TOP_WIDTH";
			this.txtDCTopWidthOffCenter.Text = "N/A";
			this.txtDCTopWidthCenter.AcceptsReturn = true;
			this.txtDCTopWidthCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthCenter.Enabled = false;
			this.txtDCTopWidthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopWidthCenter.Location = new System.Drawing.Point(153, 26));
			this.txtDCTopWidthCenter.MaxLength = 20;
			this.txtDCTopWidthCenter.Name = "txtDCTopWidthCenter";
			this.txtDCTopWidthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopWidthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthCenter.TabIndex = 6;
			this.txtDCTopWidthCenter.Tag = "DN_CT_TOP_WIDTH";
			this.txtDCTopWidthCenter.Text = "N/A";
			this.txtDCUnderflowClearanceCenter.AcceptsReturn = true;
			this.txtDCUnderflowClearanceCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceCenter.Enabled = false;
			this.txtDCUnderflowClearanceCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceCenter.Location = new System.Drawing.Point(153, 83));
			this.txtDCUnderflowClearanceCenter.MaxLength = 20;
			this.txtDCUnderflowClearanceCenter.Name = "txtDCUnderflowClearanceCenter";
			this.txtDCUnderflowClearanceCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceCenter.TabIndex = 18;
			this.txtDCUnderflowClearanceCenter.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtDCUnderflowClearanceCenter.Text = "N/A";
			this.txtDCOutletWeirHeightCenter.AcceptsReturn = true;
			this.txtDCOutletWeirHeightCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCOutletWeirHeightCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirHeightCenter.Enabled = false;
			this.txtDCOutletWeirHeightCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirHeightCenter.Location = new System.Drawing.Point(153, 64));
			this.txtDCOutletWeirHeightCenter.MaxLength = 20;
			this.txtDCOutletWeirHeightCenter.Name = "txtDCOutletWeirHeightCenter";
			this.txtDCOutletWeirHeightCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirHeightCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirHeightCenter.TabIndex = 14;
			this.txtDCOutletWeirHeightCenter.Tag = "DN_CT_OUT_WIER_HT";
			this.txtDCOutletWeirHeightCenter.Text = "N/A";
			this.txtDCTopWidthSide.AcceptsReturn = true;
			this.txtDCTopWidthSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthSide.Enabled = false;
			this.txtDCTopWidthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopWidthSide.Location = new System.Drawing.Point(111, 26));
			this.txtDCTopWidthSide.MaxLength = 20;
			this.txtDCTopWidthSide.Name = "txtDCTopWidthSide";
			this.txtDCTopWidthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopWidthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthSide.TabIndex = 5;
			this.txtDCTopWidthSide.Tag = "DN_SD_TOP_WIDTH";
			this.txtDCTopWidthSide.Text = "N/A";
			this.txtDCUnderflowClearanceSide.AcceptsReturn = true;
			this.txtDCUnderflowClearanceSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceSide.Enabled = false;
			this.txtDCUnderflowClearanceSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceSide.Location = new System.Drawing.Point(111, 83));
			this.txtDCUnderflowClearanceSide.MaxLength = 20;
			this.txtDCUnderflowClearanceSide.Name = "txtDCUnderflowClearanceSide";
			this.txtDCUnderflowClearanceSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceSide.TabIndex = 17;
			this.txtDCUnderflowClearanceSide.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtDCUnderflowClearanceSide.Text = "N/A";
			this.txtDCOutletWeirHeightSide.AcceptsReturn = true;
			this.txtDCOutletWeirHeightSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCOutletWeirHeightSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCOutletWeirHeightSide.Enabled = false;
			this.txtDCOutletWeirHeightSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCOutletWeirHeightSide.Location = new System.Drawing.Point(111, 64));
			this.txtDCOutletWeirHeightSide.MaxLength = 20;
			this.txtDCOutletWeirHeightSide.Name = "txtDCOutletWeirHeightSide";
			this.txtDCOutletWeirHeightSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCOutletWeirHeightSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCOutletWeirHeightSide.TabIndex = 13;
			this.txtDCOutletWeirHeightSide.Tag = "DN_SD_OUT_WIER_HT";
			this.txtDCOutletWeirHeightSide.Text = "N/A";
			this.lblDCOutletWeirPicketing.AutoSize = true;
			this.lblDCOutletWeirPicketing.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCOutletWeirPicketing.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCOutletWeirPicketing.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCOutletWeirPicketing.Location = new System.Drawing.Point(1, 123));
			this.lblDCOutletWeirPicketing.Name = "lblDCOutletWeirPicketing";
			this.lblDCOutletWeirPicketing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCOutletWeirPicketing.Size = new System.Drawing.Size(109, 13));
			this.lblDCOutletWeirPicketing.TabIndex = 25;
			this.lblDCOutletWeirPicketing.Tag = "LBL_TRAY_INPUT";
			this.lblDCOutletWeirPicketing.Text = "Eff.Outl.Weir Len [...]:";
			this.lblDCOutletWeirLength.AutoSize = true;
			this.lblDCOutletWeirLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCOutletWeirLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCOutletWeirLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCOutletWeirLength.Location = new System.Drawing.Point(1, 105));
			this.lblDCOutletWeirLength.Name = "lblDCOutletWeirLength";
			this.lblDCOutletWeirLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCOutletWeirLength.Size = new System.Drawing.Size(102, 13));
			this.lblDCOutletWeirLength.TabIndex = 20;
			this.lblDCOutletWeirLength.Tag = "LBL_TRAY_INPUT";
			this.lblDCOutletWeirLength.Text = "Outlet Weir Len [...]:";
			this.lblInboardOutboard.AutoSize = true;
			this.lblInboardOutboard.BackColor = System.Drawing.SystemColors.Control;
			this.lblInboardOutboard.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblInboardOutboard.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblInboardOutboard.Location = new System.Drawing.Point(185, 13));
			this.lblInboardOutboard.Name = "lblInboardOutboard";
			this.lblInboardOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblInboardOutboard.Size = new System.Drawing.Size(99, 13));
			this.lblInboardOutboard.TabIndex = 3;
			this.lblInboardOutboard.Text = " inboard    outboard";
			this.lblDcBottomWidth.AutoSize = true;
			this.lblDcBottomWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcBottomWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcBottomWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcBottomWidth.Location = new System.Drawing.Point(1, 48));
			this.lblDcBottomWidth.Name = "lblDcBottomWidth";
			this.lblDcBottomWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcBottomWidth.Size = new System.Drawing.Size(92, 13));
			this.lblDcBottomWidth.TabIndex = 8;
			this.lblDcBottomWidth.Tag = "LBL_TRAY_INPUT";
			this.lblDcBottomWidth.Text = "Bottom Width [...]:";
			this.lblDCTopWidth.AutoSize = true;
			this.lblDCTopWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCTopWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCTopWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCTopWidth.Location = new System.Drawing.Point(1, 29));
			this.lblDCTopWidth.Name = "lblDCTopWidth";
			this.lblDCTopWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCTopWidth.Size = new System.Drawing.Size(78, 13));
			this.lblDCTopWidth.TabIndex = 4;
			this.lblDCTopWidth.Tag = "LBL_TRAY_INPUT";
			this.lblDCTopWidth.Text = "Top Width [...]:";
			this.lblDCOutletWeirHeight.AutoSize = true;
			this.lblDCOutletWeirHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCOutletWeirHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCOutletWeirHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCOutletWeirHeight.Location = new System.Drawing.Point(1, 66));
			this.lblDCOutletWeirHeight.Name = "lblDCOutletWeirHeight";
			this.lblDCOutletWeirHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCOutletWeirHeight.Size = new System.Drawing.Size(101, 13));
			this.lblDCOutletWeirHeight.TabIndex = 12;
			this.lblDCOutletWeirHeight.Tag = "LBL_TRAY_INPUT";
			this.lblDCOutletWeirHeight.Text = "Outlet Weir Hgt [...]:";
			this.lblDcClearanceHeight.AutoSize = true;
			this.lblDcClearanceHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcClearanceHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcClearanceHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcClearanceHeight.Location = new System.Drawing.Point(1, 86));
			this.lblDcClearanceHeight.Name = "lblDcClearanceHeight";
			this.lblDcClearanceHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcClearanceHeight.Size = new System.Drawing.Size(96, 13));
			this.lblDcClearanceHeight.TabIndex = 16;
			this.lblDcClearanceHeight.Tag = "LBL_TRAY_INPUT";
			this.lblDcClearanceHeight.Text = "Clearance Hgt [...]:";
			this.lblSide.AutoSize = true;
			this.lblSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSide.Location = new System.Drawing.Point(114, 0));
			this.lblSide.Name = "lblSide";
			this.lblSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSide.Size = new System.Drawing.Size(28, 13));
			this.lblSide.TabIndex = 0;
			this.lblSide.Text = "Side";
			this.lblCenter.AutoSize = true;
			this.lblCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCenter.Location = new System.Drawing.Point(154, 0));
			this.lblCenter.Name = "lblCenter";
			this.lblCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCenter.Size = new System.Drawing.Size(38, 13));
			this.lblCenter.TabIndex = 1;
			this.lblCenter.Text = "Center";
			this.lblOffCenter.AutoSize = true;
			this.lblOffCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOffCenter.Location = new System.Drawing.Point(217, 0));
			this.lblOffCenter.Name = "lblOffCenter";
			this.lblOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOffCenter.Size = new System.Drawing.Size(43, 13));
			this.lblOffCenter.TabIndex = 2;
			this.lblOffCenter.Text = "Off-Cntr";
			this.lblOffCenter.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.fraCartridges.BackColor = System.Drawing.SystemColors.Control;
			this.fraCartridges.Controls.Add(this.framePkgTrays);
			this.fraCartridges.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCartridges.Location = new System.Drawing.Point(3, 276));
			this.fraCartridges.Name = "fraCartridges";
			this.fraCartridges.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCartridges.Size = new System.Drawing.Size(285, 54));
			this.fraCartridges.TabIndex = 9;
			this.fraCartridges.Visible = false;
			this.framePkgTrays.BackColor = System.Drawing.SystemColors.Control;
			this.framePkgTrays.Controls.Add(this.cmdSetRecommendedCartridgeIndex);
			this.framePkgTrays.Controls.Add(this.cboCartridgeIndex);
			this.framePkgTrays.Controls.Add(this.cmdPkgDetailWindow);
			this.framePkgTrays.Controls.Add(this.lblIndex);
			this.framePkgTrays.Controls.Add(this.lblPkgMinValue);
			this.framePkgTrays.Controls.Add(this.lblPkgMaxValue);
			this.framePkgTrays.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.framePkgTrays.Location = new System.Drawing.Point(24, 0));
			this.framePkgTrays.Name = "framePkgTrays";
			System.Windows.Forms.Padding padding2 = (this.framePkgTrays.Padding = new System.Windows.Forms.Padding(0));
			this.framePkgTrays.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.framePkgTrays.Size = new System.Drawing.Size(228, 53));
			this.framePkgTrays.TabIndex = 0;
			this.framePkgTrays.TabStop = false;
			this.framePkgTrays.Text = "Cartridge Trays";
			this.cboCartridgeIndex.BackColor = System.Drawing.SystemColors.Window;
			this.cboCartridgeIndex.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboCartridgeIndex.DropDownHeight = 300;
			this.cboCartridgeIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCartridgeIndex.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboCartridgeIndex.IntegralHeight = false;
			point2 = (this.cboCartridgeIndex.Location = new System.Drawing.Point(114, 14));
			this.cboCartridgeIndex.Name = "cboCartridgeIndex";
			this.cboCartridgeIndex.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboCartridgeIndex.Size = new System.Drawing.Size(70, 21));
			this.cboCartridgeIndex.TabIndex = 2;
			this.lblIndex.BackColor = System.Drawing.SystemColors.Control;
			this.lblIndex.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblIndex.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblIndex.Location = new System.Drawing.Point(7, 17));
			this.lblIndex.Name = "lblIndex";
			this.lblIndex.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblIndex.Size = new System.Drawing.Size(102, 20));
			this.lblIndex.TabIndex = 1;
			this.lblIndex.Text = "Index:";
			this.lblIndex.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblPkgMinValue.BackColor = System.Drawing.SystemColors.Control;
			this.lblPkgMinValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPkgMinValue.Font = new System.Drawing.Font("Arial", 7.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblPkgMinValue.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPkgMinValue.Location = new System.Drawing.Point(7, 37));
			this.lblPkgMinValue.Name = "lblPkgMinValue";
			this.lblPkgMinValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPkgMinValue.Size = new System.Drawing.Size(90, 14));
			this.lblPkgMinValue.TabIndex = 4;
			this.lblPkgMinValue.Text = "Min Dia. 25.5 mm";
			this.lblPkgMaxValue.BackColor = System.Drawing.SystemColors.Control;
			this.lblPkgMaxValue.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPkgMaxValue.Font = new System.Drawing.Font("Arial", 7.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblPkgMaxValue.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPkgMaxValue.Location = new System.Drawing.Point(113, 38));
			this.lblPkgMaxValue.Name = "lblPkgMaxValue";
			this.lblPkgMaxValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPkgMaxValue.Size = new System.Drawing.Size(94, 14));
			this.lblPkgMaxValue.TabIndex = 5;
			this.lblPkgMaxValue.Text = "Max Dia. 25.5 mm";
			this.fraZBar.BackColor = System.Drawing.SystemColors.Control;
			this.fraZBar.Controls.Add(this.cmdZBarDesign);
			this.fraZBar.Controls.Add(this.chkZBar);
			this.fraZBar.Controls.Add(this.lblZ_Bar);
			this.fraZBar.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraZBar.Location = new System.Drawing.Point(3, 257));
			this.fraZBar.Name = "fraZBar";
			this.fraZBar.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraZBar.Size = new System.Drawing.Size(285, 20));
			this.fraZBar.TabIndex = 8;
			this.cmdZBarDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdZBarDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdZBarDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdZBarDesign.Location = new System.Drawing.Point(143, 0));
			this.cmdZBarDesign.Name = "cmdZBarDesign";
			this.cmdZBarDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdZBarDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdZBarDesign.TabIndex = 2;
			this.cmdZBarDesign.Text = "...";
			this.cmdZBarDesign.UseVisualStyleBackColor = false;
			this.chkZBar.BackColor = System.Drawing.SystemColors.Control;
			this.chkZBar.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkZBar.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkZBar.Location = new System.Drawing.Point(120, 3));
			this.chkZBar.Name = "chkZBar";
			this.chkZBar.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkZBar.Size = new System.Drawing.Size(17, 17));
			this.chkZBar.TabIndex = 1;
			this.chkZBar.UseVisualStyleBackColor = false;
			this.lblZ_Bar.AutoSize = true;
			this.lblZ_Bar.BackColor = System.Drawing.SystemColors.Control;
			this.lblZ_Bar.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblZ_Bar.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblZ_Bar.Location = new System.Drawing.Point(1, 3));
			this.lblZ_Bar.Name = "lblZ_Bar";
			this.lblZ_Bar.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblZ_Bar.Size = new System.Drawing.Size(36, 13));
			this.lblZ_Bar.TabIndex = 0;
			this.lblZ_Bar.Text = "Z-Bar:";
			this.lblZ_Bar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraDcType.Controls.Add(this.lblDOWNCOMER_TYPE);
			this.fraDcType.Controls.Add(this.cmdDcCustomDesign);
			this.fraDcType.Controls.Add(this.cboDowncomerType);
			point2 = (this.fraDcType.Location = new System.Drawing.Point(3, 236));
			this.fraDcType.Name = "fraDcType";
			size2 = (this.fraDcType.Size = new System.Drawing.Size(285, 21));
			this.fraDcType.TabIndex = 7;
			this.lblDOWNCOMER_TYPE.AutoSize = true;
			this.lblDOWNCOMER_TYPE.BackColor = System.Drawing.SystemColors.Control;
			this.lblDOWNCOMER_TYPE.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDOWNCOMER_TYPE.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDOWNCOMER_TYPE.Location = new System.Drawing.Point(1, 3));
			this.lblDOWNCOMER_TYPE.Name = "lblDOWNCOMER_TYPE";
			this.lblDOWNCOMER_TYPE.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDOWNCOMER_TYPE.Size = new System.Drawing.Size(94, 13));
			this.lblDOWNCOMER_TYPE.TabIndex = 0;
			this.lblDOWNCOMER_TYPE.Tag = "LBL_TRAY_INPUT";
			this.lblDOWNCOMER_TYPE.Text = "Downcomer Type:";
			this.lblDOWNCOMER_TYPE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdDcCustomDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDcCustomDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDcCustomDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdDcCustomDesign.Location = new System.Drawing.Point(229, 1));
			this.cmdDcCustomDesign.Name = "cmdDcCustomDesign";
			this.cmdDcCustomDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdDcCustomDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdDcCustomDesign.TabIndex = 2;
			this.cmdDcCustomDesign.Text = "...";
			this.cmdDcCustomDesign.UseVisualStyleBackColor = false;
			this.cmdDcCustomDesign.Visible = false;
			this.cboDowncomerType.BackColor = System.Drawing.SystemColors.Window;
			this.cboDowncomerType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDowncomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDowncomerType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDowncomerType.Location = new System.Drawing.Point(121, 0));
			this.cboDowncomerType.Name = "cboDowncomerType";
			this.cboDowncomerType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDowncomerType.Size = new System.Drawing.Size(102, 21));
			this.cboDowncomerType.TabIndex = 1;
			this.fraSideDcWeir.Controls.Add(this.cmdSweptBackDesign);
			this.fraSideDcWeir.Controls.Add(this.cboWeirType);
			this.fraSideDcWeir.Controls.Add(this.lblWeirType);
			point2 = (this.fraSideDcWeir.Location = new System.Drawing.Point(3, 216));
			this.fraSideDcWeir.Name = "fraSideDcWeir";
			size2 = (this.fraSideDcWeir.Size = new System.Drawing.Size(285, 21));
			this.fraSideDcWeir.TabIndex = 6;
			this.cmdSweptBackDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSweptBackDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSweptBackDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdSweptBackDesign.Location = new System.Drawing.Point(230, 0));
			this.cmdSweptBackDesign.Name = "cmdSweptBackDesign";
			this.cmdSweptBackDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSweptBackDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdSweptBackDesign.TabIndex = 2;
			this.cmdSweptBackDesign.Text = "...";
			this.cmdSweptBackDesign.UseVisualStyleBackColor = false;
			this.cmdSweptBackDesign.Visible = false;
			this.cboWeirType.BackColor = System.Drawing.SystemColors.Window;
			this.cboWeirType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboWeirType.DropDownHeight = 250;
			this.cboWeirType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboWeirType.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboWeirType.IntegralHeight = false;
			point2 = (this.cboWeirType.Location = new System.Drawing.Point(121, 0));
			this.cboWeirType.Name = "cboWeirType";
			this.cboWeirType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboWeirType.Size = new System.Drawing.Size(102, 21));
			this.cboWeirType.TabIndex = 1;
			this.lblWeirType.AutoSize = true;
			this.lblWeirType.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeirType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeirType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWeirType.Location = new System.Drawing.Point(1, 3));
			this.lblWeirType.Name = "lblWeirType";
			this.lblWeirType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeirType.Size = new System.Drawing.Size(101, 13));
			this.lblWeirType.TabIndex = 0;
			this.lblWeirType.Text = "Side DC Weir Type:";
			this.lblWeirType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraValveDensity.BackColor = System.Drawing.SystemColors.Control;
			this.fraValveDensity.Controls.Add(this.lblValveDensity);
			this.fraValveDensity.Controls.Add(this.lblValve_Density);
			this.fraValveDensity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraValveDensity.Location = new System.Drawing.Point(3, 197));
			this.fraValveDensity.Name = "fraValveDensity";
			this.fraValveDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraValveDensity.Size = new System.Drawing.Size(285, 20));
			this.fraValveDensity.TabIndex = 5;
			this.lblValveDensity.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblValveDensity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValveDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValveDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValveDensity.Location = new System.Drawing.Point(121, 0));
			this.lblValveDensity.Name = "lblValveDensity";
			this.lblValveDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValveDensity.Size = new System.Drawing.Size(102, 21));
			this.lblValveDensity.TabIndex = 1;
			this.lblValveDensity.Text = "NA";
			this.lblValve_Density.AutoSize = true;
			this.lblValve_Density.BackColor = System.Drawing.SystemColors.Control;
			this.lblValve_Density.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValve_Density.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblValve_Density.Location = new System.Drawing.Point(1, 4));
			this.lblValve_Density.Name = "lblValve_Density";
			this.lblValve_Density.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValve_Density.Size = new System.Drawing.Size(93, 13));
			this.lblValve_Density.TabIndex = 0;
			this.lblValve_Density.Tag = "LBL_TRAY_INPUT";
			this.lblValve_Density.Text = "Valve Density [...]:";
			this.lblValve_Density.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraValveThickness.BackColor = System.Drawing.SystemColors.Control;
			this.fraValveThickness.Controls.Add(this.lblValveThicknessDetailed);
			this.fraValveThickness.Controls.Add(this.txtValveThickness);
			this.fraValveThickness.Controls.Add(this.lblValve_Thickness);
			this.fraValveThickness.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraValveThickness.Location = new System.Drawing.Point(3, 178));
			this.fraValveThickness.Name = "fraValveThickness";
			this.fraValveThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraValveThickness.Size = new System.Drawing.Size(285, 20));
			this.fraValveThickness.TabIndex = 4;
			this.lblValveThicknessDetailed.AutoSize = true;
			this.lblValveThicknessDetailed.BackColor = System.Drawing.SystemColors.Control;
			this.lblValveThicknessDetailed.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValveThicknessDetailed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblValveThicknessDetailed.Location = new System.Drawing.Point(1, 1));
			this.lblValveThicknessDetailed.Name = "lblValveThicknessDetailed";
			this.lblValveThicknessDetailed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValveThicknessDetailed.Size = new System.Drawing.Size(247, 13));
			this.lblValveThicknessDetailed.TabIndex = 0;
			this.lblValveThicknessDetailed.Tag = "LBL_TRAY_INPUT";
			this.lblValveThicknessDetailed.Text = "V-Thickness [..]: heavy X; light Y; ratio heavy [%]: z";
			this.lblValveThicknessDetailed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblValveThicknessDetailed.Visible = false;
			this.txtValveThickness.AcceptsReturn = true;
			this.txtValveThickness.BackColor = System.Drawing.SystemColors.Window;
			this.txtValveThickness.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtValveThickness.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtValveThickness.Location = new System.Drawing.Point(121, 0));
			this.txtValveThickness.MaxLength = 20;
			this.txtValveThickness.Name = "txtValveThickness";
			this.txtValveThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtValveThickness.Size = new System.Drawing.Size(102, 20));
			this.txtValveThickness.TabIndex = 2;
			this.txtValveThickness.Tag = "VALVE_THICKNESS";
			this.txtValveThickness.Text = "NA";
			this.lblValve_Thickness.AutoSize = true;
			this.lblValve_Thickness.BackColor = System.Drawing.SystemColors.Control;
			this.lblValve_Thickness.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValve_Thickness.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblValve_Thickness.Location = new System.Drawing.Point(1, 1));
			this.lblValve_Thickness.Name = "lblValve_Thickness";
			this.lblValve_Thickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValve_Thickness.Size = new System.Drawing.Size(107, 13));
			this.lblValve_Thickness.TabIndex = 1;
			this.lblValve_Thickness.Tag = "LBL_TRAY_INPUT";
			this.lblValve_Thickness.Text = "Valve Thickness [...]:";
			this.lblValve_Thickness.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraOpeningsDC.Controls.Add(this.txtOpenArea);
			this.fraOpeningsDC.Controls.Add(this.txtNumberOfPerforations);
			this.fraOpeningsDC.Controls.Add(this.cboValveLift);
			this.fraOpeningsDC.Controls.Add(this.lblOpenArea);
			this.fraOpeningsDC.Controls.Add(this.lblOpenings);
			this.fraOpeningsDC.Controls.Add(this.lblValveLift);
			point2 = (this.fraOpeningsDC.Location = new System.Drawing.Point(3, 120));
			this.fraOpeningsDC.Name = "fraOpeningsDC";
			size2 = (this.fraOpeningsDC.Size = new System.Drawing.Size(285, 59));
			this.fraOpeningsDC.TabIndex = 3;
			this.txtOpenArea.AcceptsReturn = true;
			this.txtOpenArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtOpenArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOpenArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOpenArea.Location = new System.Drawing.Point(121, 19));
			this.txtOpenArea.MaxLength = 20;
			this.txtOpenArea.Name = "txtOpenArea";
			this.txtOpenArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOpenArea.Size = new System.Drawing.Size(102, 20));
			this.txtOpenArea.TabIndex = 3;
			this.txtOpenArea.Text = "NA";
			this.cboValveLift.BackColor = System.Drawing.SystemColors.Window;
			this.cboValveLift.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboValveLift.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cboValveLift.DropDownHeight = 250;
			this.cboValveLift.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboValveLift.FullyDisableItems = false;
			this.cboValveLift.GreyedOutForecolor = System.Drawing.SystemColors.InactiveCaptionText;
			this.cboValveLift.IntegralHeight = false;
			point2 = (this.cboValveLift.Location = new System.Drawing.Point(121, 38));
			this.cboValveLift.Name = "cboValveLift";
			this.cboValveLift.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboValveLift.Size = new System.Drawing.Size(102, 21));
			this.cboValveLift.TabIndex = 4;
			this.cboValveLift.Tag = "VALVE_LIFT";
			this.cboValveLift.Text = "cboValveLift";
			this.lblOpenArea.AutoSize = true;
			this.lblOpenArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblOpenArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOpenArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOpenArea.Location = new System.Drawing.Point(1, 22));
			this.lblOpenArea.Name = "lblOpenArea";
			this.lblOpenArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOpenArea.Size = new System.Drawing.Size(79, 13));
			this.lblOpenArea.TabIndex = 2;
			this.lblOpenArea.Tag = "LBL_TRAY_INPUT";
			this.lblOpenArea.Text = "Open Area [...]:";
			this.lblOpenings.AutoSize = true;
			this.lblOpenings.BackColor = System.Drawing.SystemColors.Control;
			this.lblOpenings.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOpenings.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOpenings.Location = new System.Drawing.Point(1, 4));
			this.lblOpenings.Name = "lblOpenings";
			this.lblOpenings.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOpenings.Size = new System.Drawing.Size(73, 13));
			this.lblOpenings.TabIndex = 0;
			this.lblOpenings.Tag = "LBL_TRAY_INPUT";
			this.lblOpenings.Text = "Openings [...]:";
			this.lblValveLift.AutoSize = true;
			this.lblValveLift.BackColor = System.Drawing.SystemColors.Control;
			this.lblValveLift.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValveLift.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblValveLift.Location = new System.Drawing.Point(1, 42));
			this.lblValveLift.Name = "lblValveLift";
			this.lblValveLift.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValveLift.Size = new System.Drawing.Size(72, 13));
			this.lblValveLift.TabIndex = 25;
			this.lblValveLift.Tag = "LBL_TRAY_INPUT";
			this.lblValveLift.Text = "Valve Lift [...]:";
			this.fraMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.fraMaterial.Controls.Add(this.cmdValveDesign);
			this.fraMaterial.Controls.Add(this.optMaterial_AISI);
			this.fraMaterial.Controls.Add(this.optMaterial_DIN);
			this.fraMaterial.Controls.Add(this.txtTrayThickness);
			this.fraMaterial.Controls.Add(this.txtTraySpacing);
			this.fraMaterial.Controls.Add(this.cboMaterial);
			this.fraMaterial.Controls.Add(this.lblTraySpacing);
			this.fraMaterial.Controls.Add(this.lblTrayThickness);
			this.fraMaterial.Controls.Add(this.lblMaterial);
			this.fraMaterial.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraMaterial.Location = new System.Drawing.Point(3, 62));
			this.fraMaterial.Name = "fraMaterial";
			this.fraMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraMaterial.Size = new System.Drawing.Size(285, 59));
			this.fraMaterial.TabIndex = 2;
			this.cmdValveDesign.BackColor = System.Drawing.SystemColors.Control;
			this.cmdValveDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdValveDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdValveDesign.Location = new System.Drawing.Point(229, 96));
			this.cmdValveDesign.Name = "cmdValveDesign";
			this.cmdValveDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdValveDesign.Size = new System.Drawing.Size(22, 20));
			this.cmdValveDesign.TabIndex = 21;
			this.cmdValveDesign.Text = "...";
			this.cmdValveDesign.UseVisualStyleBackColor = false;
			this.txtTrayThickness.AcceptsReturn = true;
			this.txtTrayThickness.BackColor = System.Drawing.SystemColors.Window;
			this.txtTrayThickness.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTrayThickness.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTrayThickness.Location = new System.Drawing.Point(121, 20));
			this.txtTrayThickness.MaxLength = 20;
			this.txtTrayThickness.Name = "txtTrayThickness";
			this.txtTrayThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTrayThickness.Size = new System.Drawing.Size(102, 20));
			this.txtTrayThickness.TabIndex = 5;
			this.txtTrayThickness.Tag = "TRAY_THICKNESS";
			this.txtTrayThickness.Text = "0.1345";
			this.txtTraySpacing.AcceptsReturn = true;
			this.txtTraySpacing.BackColor = System.Drawing.SystemColors.Window;
			this.txtTraySpacing.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTraySpacing.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTraySpacing.Location = new System.Drawing.Point(121, 39));
			this.txtTraySpacing.MaxLength = 20;
			this.txtTraySpacing.Name = "txtTraySpacing";
			this.txtTraySpacing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTraySpacing.Size = new System.Drawing.Size(102, 20));
			this.txtTraySpacing.TabIndex = 7;
			this.txtTraySpacing.Tag = "TRAY_SPACING";
			this.txtTraySpacing.Text = "24";
			this.lblTraySpacing.AutoSize = true;
			this.lblTraySpacing.BackColor = System.Drawing.SystemColors.Control;
			this.lblTraySpacing.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTraySpacing.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTraySpacing.Location = new System.Drawing.Point(1, 42));
			this.lblTraySpacing.Name = "lblTraySpacing";
			this.lblTraySpacing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTraySpacing.Size = new System.Drawing.Size(91, 13));
			this.lblTraySpacing.TabIndex = 6;
			this.lblTraySpacing.Text = "Tray Spacing [...]:";
			this.lblTrayThickness.AutoSize = true;
			this.lblTrayThickness.BackColor = System.Drawing.SystemColors.Control;
			this.lblTrayThickness.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTrayThickness.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTrayThickness.Location = new System.Drawing.Point(1, 24));
			this.lblTrayThickness.Name = "lblTrayThickness";
			this.lblTrayThickness.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTrayThickness.Size = new System.Drawing.Size(101, 13));
			this.lblTrayThickness.TabIndex = 4;
			this.lblTrayThickness.Tag = "LBL_TRAY_INPUT";
			this.lblTrayThickness.Text = "Tray Thickness [...]:";
			this.lblMaterial.AutoSize = true;
			this.lblMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblMaterial.Location = new System.Drawing.Point(1, 3));
			this.lblMaterial.Name = "lblMaterial";
			this.lblMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaterial.Size = new System.Drawing.Size(47, 13));
			this.lblMaterial.TabIndex = 0;
			this.lblMaterial.Tag = "LBL_TRAY_INPUT";
			this.lblMaterial.Text = "Material:";
			this.fraPasses.Controls.Add(this.lblNoOfPasses);
			this.fraPasses.Controls.Add(this.cboNumberOfPasses);
			point2 = (this.fraPasses.Location = new System.Drawing.Point(3, 42));
			this.fraPasses.Name = "fraPasses";
			size2 = (this.fraPasses.Size = new System.Drawing.Size(285, 21));
			this.fraPasses.TabIndex = 1;
			this.lblNoOfPasses.AutoSize = true;
			this.lblNoOfPasses.BackColor = System.Drawing.SystemColors.Control;
			this.lblNoOfPasses.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNoOfPasses.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNoOfPasses.Location = new System.Drawing.Point(1, 4));
			this.lblNoOfPasses.Name = "lblNoOfPasses";
			this.lblNoOfPasses.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNoOfPasses.Size = new System.Drawing.Size(76, 13));
			this.lblNoOfPasses.TabIndex = 0;
			this.lblNoOfPasses.Tag = "LBL_TRAY_INPUT";
			this.lblNoOfPasses.Text = "No. of Passes:";
			this.cboNumberOfPasses.BackColor = System.Drawing.SystemColors.Window;
			this.cboNumberOfPasses.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboNumberOfPasses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboNumberOfPasses.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboNumberOfPasses.Items.AddRange(new object[1] { "\u0001" });
			point2 = (this.cboNumberOfPasses.Location = new System.Drawing.Point(121, 0));
			this.cboNumberOfPasses.Name = "cboNumberOfPasses";
			this.cboNumberOfPasses.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboNumberOfPasses.Size = new System.Drawing.Size(102, 21));
			this.cboNumberOfPasses.TabIndex = 1;
			this.cboNumberOfPasses.Tag = "NUMBER_OF_PASSES";
			this.fraTrayType.Controls.Add(this.lblTrayType);
			this.fraTrayType.Controls.Add(this.lblDiameter);
			this.fraTrayType.Controls.Add(this.cboTrayType);
			this.fraTrayType.Controls.Add(this.txtDiameter);
			this.fraTrayType.Controls.Add(this.cmdValveType);
			point2 = (this.fraTrayType.Location = new System.Drawing.Point(3, 3));
			this.fraTrayType.Name = "fraTrayType";
			size2 = (this.fraTrayType.Size = new System.Drawing.Size(285, 41));
			this.fraTrayType.TabIndex = 0;
			this.lblTrayType.AutoSize = true;
			this.lblTrayType.BackColor = System.Drawing.SystemColors.Control;
			this.lblTrayType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTrayType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTrayType.Location = new System.Drawing.Point(1, 4));
			this.lblTrayType.Name = "lblTrayType";
			this.lblTrayType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTrayType.Size = new System.Drawing.Size(58, 13));
			this.lblTrayType.TabIndex = 0;
			this.lblTrayType.Tag = "LBL_TRAY_INPUT";
			this.lblTrayType.Text = "Tray Type:";
			this.lblDiameter.AutoSize = true;
			this.lblDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDiameter.Location = new System.Drawing.Point(1, 25));
			this.lblDiameter.Name = "lblDiameter";
			this.lblDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameter.Size = new System.Drawing.Size(94, 13));
			this.lblDiameter.TabIndex = 3;
			this.lblDiameter.Tag = "LBL_TRAY_INPUT";
			this.lblDiameter.Text = "Tray Diameter [...]:";
			this.cboTrayType.BackColor = System.Drawing.SystemColors.Window;
			this.cboTrayType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboTrayType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cboTrayType.DropDownHeight = 300;
			this.cboTrayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboTrayType.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboTrayType.FullyDisableItems = false;
			this.cboTrayType.GreyedOutForecolor = System.Drawing.SystemColors.InactiveCaptionText;
			this.cboTrayType.IntegralHeight = false;
			point2 = (this.cboTrayType.Location = new System.Drawing.Point(121, 0));
			this.cboTrayType.Name = "cboTrayType";
			this.cboTrayType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboTrayType.Size = new System.Drawing.Size(102, 21));
			this.cboTrayType.Sorted = true;
			this.cboTrayType.TabIndex = 1;
			this.txtDiameter.AcceptsReturn = true;
			this.txtDiameter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDiameter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDiameter.Location = new System.Drawing.Point(121, 21));
			this.txtDiameter.MaxLength = 20;
			this.txtDiameter.Name = "txtDiameter";
			this.txtDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDiameter.Size = new System.Drawing.Size(102, 20));
			this.txtDiameter.TabIndex = 4;
			this.txtDiameter.Text = "120";
			this.fraParameterSelection.BackColor = System.Drawing.SystemColors.Control;
			this.fraParameterSelection.Controls.Add(this.fraTrayInputArea);
			this.fraParameterSelection.Controls.Add(this.gbSeparatorLine);
			this.fraParameterSelection.Controls.Add(this.fraCOmmonDataArea);
			this.fraParameterSelection.Dock = System.Windows.Forms.DockStyle.Left;
			this.fraParameterSelection.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraParameterSelection.Location = new System.Drawing.Point(0, 23));
			this.fraParameterSelection.Name = "fraParameterSelection";
			this.fraParameterSelection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraParameterSelection.Size = new System.Drawing.Size(300, 754));
			this.fraParameterSelection.TabIndex = 1;
			this.fraParameterSelection.TabStop = false;
			this.fraParameterSelection.Text = "Parameter selection";
			this.gbSeparatorLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.gbSeparatorLine.BackColor = System.Drawing.SystemColors.Control;
			this.gbSeparatorLine.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.gbSeparatorLine.Location = new System.Drawing.Point(3, 61));
			this.gbSeparatorLine.Name = "gbSeparatorLine";
			padding2 = (this.gbSeparatorLine.Padding = new System.Windows.Forms.Padding(0));
			this.gbSeparatorLine.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.gbSeparatorLine.Size = new System.Drawing.Size(293, 2));
			this.gbSeparatorLine.TabIndex = 1;
			this.gbSeparatorLine.TabStop = false;
			this.fraCOmmonDataArea.BackColor = System.Drawing.SystemColors.Control;
			this.fraCOmmonDataArea.Controls.Add(this.cboGeomName);
			this.fraCOmmonDataArea.Controls.Add(this.txtNumberOfTrays);
			this.fraCOmmonDataArea.Controls.Add(this.cmdGeometryPopup);
			this.fraCOmmonDataArea.Controls.Add(this.lblGeometryBase);
			this.fraCOmmonDataArea.Controls.Add(this.LabelNumTrays);
			this.fraCOmmonDataArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraCOmmonDataArea.Dock = System.Windows.Forms.DockStyle.Top;
			this.fraCOmmonDataArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCOmmonDataArea.Location = new System.Drawing.Point(3, 16));
			this.fraCOmmonDataArea.Name = "fraCOmmonDataArea";
			this.fraCOmmonDataArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCOmmonDataArea.Size = new System.Drawing.Size(294, 50));
			this.fraCOmmonDataArea.TabIndex = 0;
			this.cboGeomName.BackColor = System.Drawing.SystemColors.Window;
			this.cboGeomName.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboGeomName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGeomName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboGeomName.Location = new System.Drawing.Point(7, 21));
			this.cboGeomName.Name = "cboGeomName";
			this.cboGeomName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboGeomName.Size = new System.Drawing.Size(114, 21));
			this.cboGeomName.Sorted = true;
			this.cboGeomName.TabIndex = 1;
			this.cmdGeometryPopup.BackColor = System.Drawing.SystemColors.Control;
			this.cmdGeometryPopup.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdGeometryPopup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdGeometryPopup.Location = new System.Drawing.Point(97, -1));
			this.cmdGeometryPopup.Name = "cmdGeometryPopup";
			this.cmdGeometryPopup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdGeometryPopup.Size = new System.Drawing.Size(25, 24));
			this.cmdGeometryPopup.TabIndex = 2;
			this.cmdGeometryPopup.Text = "->";
			this.cmdGeometryPopup.UseVisualStyleBackColor = false;
			this.lblGeometryBase.BackColor = System.Drawing.SystemColors.Control;
			this.lblGeometryBase.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGeometryBase.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblGeometryBase.Location = new System.Drawing.Point(7, 4));
			this.lblGeometryBase.Name = "lblGeometryBase";
			this.lblGeometryBase.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGeometryBase.Size = new System.Drawing.Size(98, 20));
			this.lblGeometryBase.TabIndex = 0;
			this.lblGeometryBase.Text = "Tray Design";
			this.LabelNumTrays.AutoSize = true;
			this.LabelNumTrays.BackColor = System.Drawing.SystemColors.Control;
			this.LabelNumTrays.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelNumTrays.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.LabelNumTrays.Location = new System.Drawing.Point(131, 21));
			this.LabelNumTrays.Name = "LabelNumTrays";
			this.LabelNumTrays.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelNumTrays.Size = new System.Drawing.Size(43, 13));
			this.LabelNumTrays.TabIndex = 3;
			this.LabelNumTrays.Text = "# Trays";
			this.LabelNumTrays.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblNTSReq.AutoSize = true;
			this.lblNTSReq.BackColor = System.Drawing.SystemColors.Control;
			this.lblNTSReq.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNTSReq.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblNTSReq.Location = new System.Drawing.Point(7, 3));
			this.lblNTSReq.Name = "lblNTSReq";
			this.lblNTSReq.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNTSReq.Size = new System.Drawing.Size(56, 13));
			this.lblNTSReq.TabIndex = 0;
			this.lblNTSReq.Text = "NTS  req.:";
			this.lblNTSReq.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblEfficency.AutoSize = true;
			this.lblEfficency.BackColor = System.Drawing.SystemColors.Control;
			this.lblEfficency.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEfficency.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblEfficency.Location = new System.Drawing.Point(117, 3));
			this.lblEfficency.Name = "lblEfficency";
			this.lblEfficency.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEfficency.Size = new System.Drawing.Size(52, 13));
			this.lblEfficency.TabIndex = 2;
			this.lblEfficency.Text = "Effic. [...]:";
			this.lblEfficency.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFluidDefinition.BackColor = System.Drawing.SystemColors.Control;
			this.lblFluidDefinition.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFluidDefinition.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFluidDefinition.Location = new System.Drawing.Point(253, 3));
			this.lblFluidDefinition.Name = "lblFluidDefinition";
			this.lblFluidDefinition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFluidDefinition.Size = new System.Drawing.Size(49, 19));
			this.lblFluidDefinition.TabIndex = 1;
			this.lblFluidDefinition.Text = "Section:";
			this.lblFluidDefinition.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.mnuGeometryPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuGeometryPopupNew, this.mnuGeometryPopupRename });
			this.mnuGeometryPopup.Name = "mnuGeometryPopup";
			size2 = (this.mnuGeometryPopup.Size = new System.Drawing.Size(136, 48));
			this.mnuGeometryPopupNew.Name = "mnuGeometryPopupNew";
			size2 = (this.mnuGeometryPopupNew.Size = new System.Drawing.Size(135, 22));
			this.mnuGeometryPopupNew.Text = "New (copy)";
			this.mnuGeometryPopupRename.Name = "mnuGeometryPopupRename";
			size2 = (this.mnuGeometryPopupRename.Size = new System.Drawing.Size(135, 22));
			this.mnuGeometryPopupRename.Text = "Rename";
			this.pnlTop.Controls.Add(this.pnlNts);
			this.pnlTop.Controls.Add(this.ctlSectionChooser);
			this.pnlTop.Controls.Add(this.lblFluidDefinition);
			this.pnlTop.Controls.Add(this.txtFluidName);
			this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlTop.Location = new System.Drawing.Point(0, 0));
			this.pnlTop.Name = "pnlTop";
			size2 = (this.pnlTop.Size = new System.Drawing.Size(955, 23));
			this.pnlTop.TabIndex = 0;
			this.pnlNts.Controls.Add(this.txtNTS);
			this.pnlNts.Controls.Add(this.lblEfficency);
			this.pnlNts.Controls.Add(this.txtEfficency);
			this.pnlNts.Controls.Add(this.lblNTSReq);
			point2 = (this.pnlNts.Location = new System.Drawing.Point(440, 0));
			this.pnlNts.Name = "pnlNts";
			size2 = (this.pnlNts.Size = new System.Drawing.Size(218, 21));
			this.pnlNts.TabIndex = 3;
			point2 = (this.ctlSectionChooser.Location = new System.Drawing.Point(3, 1));
			this.ctlSectionChooser.Name = "ctlSectionChooser";
			size2 = (this.ctlSectionChooser.Size = new System.Drawing.Size(234, 21));
			this.ctlSectionChooser.TabIndex = 0;
			this.ctlSectionChooser.TabStop = false;
			this.pnlButtonsAndWarnings.Controls.Add(this.fraWarnings);
			this.pnlButtonsAndWarnings.Controls.Add(this.fraButtons);
			this.pnlButtonsAndWarnings.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.pnlButtonsAndWarnings.Location = new System.Drawing.Point(0, 0));
			this.pnlButtonsAndWarnings.Name = "pnlButtonsAndWarnings";
			size2 = (this.pnlButtonsAndWarnings.Size = new System.Drawing.Size(655, 111));
			this.pnlButtonsAndWarnings.TabIndex = 0;
			this.pnlCenter.Controls.Add(this.pnlButtonsAndWarnings);
			this.pnlCenter.Controls.Add(this.fraCalculatedOutput);
			this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.pnlCenter.Location = new System.Drawing.Point(300, 23));
			this.pnlCenter.Name = "pnlCenter";
			size2 = (this.pnlCenter.Size = new System.Drawing.Size(655, 754));
			this.pnlCenter.TabIndex = 2;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(955, 777));
			this.Controls.Add(this.pnlCenter);
			this.Controls.Add(this.fraParameterSelection);
			this.Controls.Add(this.pnlTop);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Tray Geometry");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(308, 78));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmTrayGeomDetails";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Tray Geometry Details for Tray: XXX";
			this.fraButtons.ResumeLayout(false);
			this.fraWarnings.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.imgWarning).EndInit();
			this.fraCalculatedOutput.ResumeLayout(false);
			this.fraTrayInputArea.ResumeLayout(false);
			this.fraTowerArea.ResumeLayout(false);
			this.fraTowerArea.PerformLayout();
			this.fraBaffleCurtainArea.ResumeLayout(false);
			this.fraBaffleCurtainArea.PerformLayout();
			this.fraBaffleHoleDensity.ResumeLayout(false);
			this.fraBaffleHoleDensity.PerformLayout();
			this.fraBaffleOverlap.ResumeLayout(false);
			this.fraBaffleOverlap.PerformLayout();
			this.fraBaffleGeometry.ResumeLayout(false);
			this.pnlBaffleGeometryOpenArea.ResumeLayout(false);
			this.pnlBaffleGeometryOpenArea.PerformLayout();
			this.pnlBaffleGeometryOffsets.ResumeLayout(false);
			this.pnlBaffleGeometryOffsets.PerformLayout();
			this.pnlBaffleGeometryWidths.ResumeLayout(false);
			this.pnlBaffleGeometryWidths.PerformLayout();
			this.pnlBaffleGeometryWeirHeight.ResumeLayout(false);
			this.pnlBaffleGeometryWeirHeight.PerformLayout();
			this.fraHoles.ResumeLayout(false);
			this.fraHoles.PerformLayout();
			this.fraInstallDirection.ResumeLayout(false);
			this.fraInstallDirection.PerformLayout();
			this.fraShellBottom.ResumeLayout(false);
			this.fraShellBottom.PerformLayout();
			this.fraShellMiddleHifi.ResumeLayout(false);
			this.fraShellMiddleHifi.PerformLayout();
			this.fraShellMiddle.ResumeLayout(false);
			this.fraShellMiddle.PerformLayout();
			this.fraShellTop.ResumeLayout(false);
			this.fraShellTop.PerformLayout();
			this.fraPushValves_.ResumeLayout(false);
			this.fraPushValves_.PerformLayout();
			this.fraVaporTunnel.ResumeLayout(false);
			this.fraClDistance.ResumeLayout(false);
			this.fraClDistance.PerformLayout();
			this.fraAntiJumpBaffle.ResumeLayout(false);
			this.fraSpoutArea.ResumeLayout(false);
			this.fraSpoutArea.PerformLayout();
			this.fraRadiusTips.ResumeLayout(false);
			this.fraRadiusTips.PerformLayout();
			this.fraRecessedPan.ResumeLayout(false);
			this.fraRecessedPan.PerformLayout();
			this.fraClearance.ResumeLayout(false);
			this.fraClearance.PerformLayout();
			this.fraDcBasics.ResumeLayout(false);
			this.fraDcBasics.PerformLayout();
			this.fraCartridges.ResumeLayout(false);
			this.framePkgTrays.ResumeLayout(false);
			this.fraZBar.ResumeLayout(false);
			this.fraZBar.PerformLayout();
			this.fraDcType.ResumeLayout(false);
			this.fraDcType.PerformLayout();
			this.fraSideDcWeir.ResumeLayout(false);
			this.fraSideDcWeir.PerformLayout();
			this.fraValveDensity.ResumeLayout(false);
			this.fraValveDensity.PerformLayout();
			this.fraValveThickness.ResumeLayout(false);
			this.fraValveThickness.PerformLayout();
			this.fraOpeningsDC.ResumeLayout(false);
			this.fraOpeningsDC.PerformLayout();
			this.fraMaterial.ResumeLayout(false);
			this.fraMaterial.PerformLayout();
			this.fraPasses.ResumeLayout(false);
			this.fraPasses.PerformLayout();
			this.fraTrayType.ResumeLayout(false);
			this.fraTrayType.PerformLayout();
			this.fraParameterSelection.ResumeLayout(false);
			this.fraCOmmonDataArea.ResumeLayout(false);
			this.fraCOmmonDataArea.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.mnuGeometryPopup.ResumeLayout(false);
			this.pnlTop.ResumeLayout(false);
			this.pnlTop.PerformLayout();
			this.pnlNts.ResumeLayout(false);
			this.pnlNts.PerformLayout();
			this.pnlButtonsAndWarnings.ResumeLayout(false);
			this.pnlCenter.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		public frmTrayGeomDetails()
		{
			base.FormClosing += frmTrayGeomDetails_FormClosing;
			base.Activated += frmTrayGeomDetails_Activated;
			base.Disposed += frmTrayGeomDetails_Disposed;
			base.FormClosed += frmTrayGeomDetails_FormClosed;
			mInitializing = true;
			mInitializing = true;
			Visible = false;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			FormInit();
			fraInternals.SuspendLayout();
			distributorControl = new ctlDistributor();
			distributorControl.CalculationDone += OnDistributorCalculationDone;
			collectorControl = new ctlCollector();
			streamsControl = new ctlStreamsNew();
			fraInternals.Controls.Add(distributorControl);
			fraInternals.Controls.Add(collectorControl);
			fraInternals.Controls.Add(streamsControl);
			Point point2 = (distributorControl.Location = new Point(0, 0));
			distributorControl.Name = "distributorControl";
			Size size2 = (distributorControl.Size = new Size(320, 210));
			distributorControl.TabIndex = 156;
			fraInternals.ResumeLayout(performLayout: true);
			collectorControl.Dock = DockStyle.Right;
			point2 = (collectorControl.Location = new Point(327, 0));
			collectorControl.Name = "collectorControl";
			size2 = (collectorControl.Size = new Size(153, 210));
			collectorControl.TabIndex = 155;
			streamsControl.Dock = DockStyle.Right;
			point2 = (streamsControl.Location = new Point(480, 0));
			streamsControl.Name = "streamsControl";
			size2 = (streamsControl.Size = new Size(169, 210));
			streamsControl.TabIndex = 154;
			partialPanels = new PanelArray(components);
			((ISupportInitialize)partialPanels).BeginInit();
			partialPanels.SetIndex(fraTrayType, 0);
			partialPanels.SetIndex(fraPasses, 1);
			partialPanels.SetIndex(fraMaterial, 2);
			partialPanels.SetIndex(fraOpeningsDC, 3);
			partialPanels.SetIndex(fraValveThickness, 4);
			partialPanels.SetIndex(fraValveDensity, 5);
			partialPanels.SetIndex(fraSideDcWeir, 6);
			partialPanels.SetIndex(fraDcType, 7);
			partialPanels.SetIndex(fraZBar, 8);
			partialPanels.SetIndex(fraCartridges, 9);
			partialPanels.SetIndex(fraDcBasics, 10);
			partialPanels.SetIndex(fraClearance, 11);
			partialPanels.SetIndex(fraRecessedPan, 12);
			partialPanels.SetIndex(fraRadiusTips, 13);
			partialPanels.SetIndex(fraSpoutArea, 14);
			partialPanels.SetIndex(fraAntiJumpBaffle, 15);
			partialPanels.SetIndex(fraClDistance, 16);
			partialPanels.SetIndex(fraVaporTunnel, 17);
			partialPanels.SetIndex(fraPushValves_, 18);
			partialPanels.SetIndex(fraShellTop, 19);
			partialPanels.SetIndex(fraShellMiddle, 20);
			partialPanels.SetIndex(fraShellMiddleHifi, 21);
			partialPanels.SetIndex(fraShellBottom, 22);
			partialPanels.SetIndex(fraInstallDirection, 23);
			partialPanels.SetIndex(fraHoles, 24);
			partialPanels.SetIndex(fraBaffleGeometry, 25);
			partialPanels.SetIndex(fraBaffleOverlap, 26);
			partialPanels.SetIndex(fraBaffleHoleDensity, 27);
			partialPanels.SetIndex(fraBaffleCurtainArea, 28);
			partialPanels.SetIndex(fraTowerArea, 29);
			((ISupportInitialize)partialPanels).EndInit();
			fraTrayInputArea.SuspendLayout();
			checked
			{
				int num = partialPanels.Count() - 1;
				for (int i = 0; i <= num; i++)
				{
					int num2 = partialPanels.Count() - 1;
					for (int j = 0; j <= num2; j++)
					{
						partialPanels[(short)i].BringToFront();
					}
				}
				fraTrayInputArea.ResumeLayout();
				CTrayCartridgeFactory cTrayCartridgeFactory = new CTrayCartridgeFactory();
				HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
				fraTrayInputArea.BorderStyle = BorderStyle.None;
				Visible = false;
				mCartridges = cTrayCartridgeFactory.get_Cartridges(CTrayCartridgeFactory.eCartridgeVersion.Version1_0);
				mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
				mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
				mMaterialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
				mNoNts = mdlSulcolGlobals.gProject.Info.NoNTS_HETP;
				HandleNtsVisibility();
				fraInternals.Hide();
				fraWarnings.Hide();
				fraButtons.Dock = DockStyle.Fill;
				fraButtons.BorderStyle = BorderStyle.FixedSingle;
				fraInternals.Visible = false;
				cmdSetDefaultInternals.Visible = false;
				cmdPerformanceDiagram.Visible = false;
				point2 = (cmdGeometryOptimize.Location = new Point(3, 3));
				cmdGeometryOptimize.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				point2 = (cmdInitialDesign.Location = new Point(cmdGeometryOptimize.Width + 6, 3));
				cmdInitialDesign.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				point2 = (cmdCalcDetails.Location = new Point(cmdInitialDesign.Right + 3, 3));
				cmdCalcDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				Top = 0;
				Left = 0;
				InitFrames();
				mInitializing = false;
			}
		}

		private void cboNumberOfPasses_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
				if (!trayGeometryData.IsBaffleTrayDesign && !trayGeometryData.zBar.ValidateMandatoryData(checked((short)(cboNumberOfPasses.SelectedIndex + 1))))
				{
					trayGeometryData.zBar.ZBarSet.RawValue = false;
				}
				trayGeometryData = null;
			}
		}

		private void cboNumberOfPasses_Enter(object eventSender, EventArgs eventArgs)
		{
			mCurrentPassNumber = cboNumberOfPasses.Text;
		}

		private void cboNumberOfPasses_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				CalculateAfterEvent(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
				if (Operators.CompareString(mCurrentPassNumber, cboNumberOfPasses.Text, TextCompare: false) != 0)
				{
					SetSpoutFieldsCalculated();
				}
				mCurrentPassNumber = string.Empty;
			}
		}

		private void chkCLDistanceLinked_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				EnableCLDistance();
				SynchronizeCLDistance();
			}
		}

		private void chkZBar_CheckStateChanged(object sender, EventArgs e)
		{
			if (!mInitializing && !mIgnoreEvents)
			{
				if (chkZBar.CheckState == CheckState.Unchecked)
				{
					CalculateAfterEvent(RuntimeHelpers.GetObjectValue(sender), e);
					return;
				}
				chkZBar.CheckState = CheckState.Unchecked;
				cmdZBarDesign_Click(cmdZBarDesign, new EventArgs());
			}
		}

		private void cmdPushValvesDesign_Click(object sender, EventArgs e)
		{
			EditPushValves();
		}

		private void chkPushValves_CheckStateChanged(object sender, EventArgs e)
		{
			if (mInitializing || mIgnoreEvents || _0024STATIC_0024chkPushValves_CheckStateChanged_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024chkPushValves_CheckStateChanged_002420211C123D_0024inSub = true;
			try
			{
				if (chkPushValves.CheckState == CheckState.Unchecked)
				{
					mSection.TrayGeometryData.FlowEnhancers.PushValveType.RawValue = "NONE";
					mSection.TrayGeometryData.FlowEnhancers.PushValveLift.US = 0.0;
					CalculateAfterEvent(RuntimeHelpers.GetObjectValue(sender), e);
				}
				else
				{
					chkPushValves.CheckState = CheckState.Unchecked;
					cmdPushValvesDesign_Click(cmdPushValvesDesign, new EventArgs());
				}
			}
			finally
			{
				_0024STATIC_0024chkPushValves_CheckStateChanged_002420211C123D_0024inSub = false;
			}
		}

		private void cmdSetDefaultInternals_Click(object eventSender, EventArgs eventArgs)
		{
			MsgBoxResult msgBoxResult = Interaction.MsgBox("Do you really want to overwrite the internal configuration with the recommended one?", MsgBoxStyle.YesNo, "Set recommended values");
			if (msgBoxResult == MsgBoxResult.Yes)
			{
				InitInternals();
			}
		}

		private void cmdSetRecommendedCartridgeIndex_Click(object eventSender, EventArgs eventArgs)
		{
			if (!SetRecommendedCartridgeIndex())
			{
				Interaction.MsgBox("No adequate index found for diamter " + mSection.TrayGeometryData.Diameter.ValueAsString + " " + mSection.TrayGeometryData.Diameter.Label + ".\r\nPlease choose one and/or change the diameter.", MsgBoxStyle.Information, "No index found");
			}
		}

		private void cmdShowCaseWithDifferentGeometry_Click(object eventSender, EventArgs eventArgs)
		{
			frmTrayResult frmTrayResult2 = new frmTrayResult(mSection.fluidData, (CTrayGeometry)mSection.GeometryData, mSection.trayCases, this);
			frmTrayResult2.Show();
			DoCalculation();
			frmTrayResult2.BringToFront();
		}

		private void cmdSpoutAreaDesign_Click(object eventSender, EventArgs eventArgs)
		{
			EditSpoutArea();
		}

		private void cmdValveDesign_Click(object sender, EventArgs e)
		{
			CBoolValue cBoolValue = new CBoolValue();
			CValue cValue = ValueFactory.CreatePercentValue();
			CValue cValue2 = ValueFactory.CreatePercentValue();
			CValue cValue3 = ValueFactory.CreateLengthValue(0.04, 0.0359, 0.178, "#0.000");
			CValue cValue4 = ValueFactory.CreateLengthValue(0.04, 0.0359, 0.178, "#0.000");
			cValue3.US = mSection.TrayGeometryData.ValveThickness.US;
			cValue4.US = mSection.TrayGeometryData.ValveThicknessLightValves.US;
			cValue.US = mSection.TrayGeometryData.ValveRatioHeavyValves.US;
			cValue2.US = 100.0 - mSection.TrayGeometryData.ValveRatioHeavyValves.US;
			frmValveDetailDialog frmValveDetailDialog2 = new frmValveDetailDialog(mSection.TrayGeometryData.TrayType.RawValue, cValue, cValue2, cValue3, cValue4, cBoolValue);
			frmValveDetailDialog2.StartPosition = FormStartPosition.Manual;
			Control control = cmdValveDesign.Parent;
			Point p = new Point(cmdValveDesign.Right, cmdValveDesign.Top);
			frmValveDetailDialog2.Location = control.PointToScreen(p);
			frmValveDetailDialog2.ShowDialog();
			if (!cBoolValue.RawValue)
			{
				mSection.TrayGeometryData.ValveThickness.US = cValue3.US;
				mSection.TrayGeometryData.ValveThicknessLightValves.US = cValue4.US;
				mSection.TrayGeometryData.ValveRatioHeavyValves.US = cValue.US;
				DoCalculation();
			}
		}

		private void OnDistributorCalculationDone(object Sender, EventArgs e)
		{
			UpdateWarnings();
		}

		private void ctlSectionChooser_ChooseFirst(object Sender, EventArgs e)
		{
			CSection firstTray = mdlSulcolGlobals.gProject.SectionController.FirstTray;
			SetNewSection(firstTray);
		}

		private void ctlSectionChooser_ChooseLast(object Sender, EventArgs e)
		{
			CSection lastTray = mdlSulcolGlobals.gProject.SectionController.LastTray;
			SetNewSection(lastTray);
		}

		private void ctlSectionChooser_ChooseNext(object Sender, EventArgs e)
		{
			CSection newSection = mdlSulcolGlobals.gProject.SectionController.get_NextTray(checked((short)mSection.SectionNumber));
			SetNewSection(newSection);
		}

		private void ctlSectionChooser_ChoosePrev(object Sender, EventArgs e)
		{
			CSection newSection = mdlSulcolGlobals.gProject.SectionController.get_PrevTray(checked((short)mSection.SectionNumber));
			SetNewSection(newSection);
		}

		private void SetNewSection(CSection aSection)
		{
			if (aSection != null)
			{
				TrayControl = (SulcolTray)FormAccess.FormColConfigurator().ctlControlList[aSection.SectionId];
				Section = aSection;
				SetFormCaption(aSection);
				if (CFormsFactory.Instance.Contains("frmCalculatedOutput") && FormAccess.FormCalculatedOutput().Visible)
				{
					UpdateCalculatedWindow();
				}
			}
		}

		private void SetChoosenItemText(CSection aSection)
		{
			ctlSectionChooser.ChoosenItemText = "Section " + Conversions.ToString(aSection.SectionNumber);
		}

		private void ctlTrayResult_SelectedTrayCaseChanged(object Sender, EventArgs e)
		{
			if (CtlTrayResult.SelectedTrayCaseIndex > mSection.trayCases.Count)
			{
				CtlTrayResult.SelectedTrayCaseIndex = mSection.trayCases.Count;
			}
			if (CtlTrayResult.SelectedTrayCaseIndex < 1)
			{
				CtlTrayResult.SelectedTrayCaseIndex = 1;
			}
			mSection.BlueTrayCase = (CTrayCase)mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex];
			UpdateCalculatedWindow();
		}

		private void FormInit()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void frmTrayGeomDetails_Activated(object eventSender, EventArgs eventArgs)
		{
			if (!_0024STATIC_0024frmTrayGeomDetails_Activated_002420211C123D_0024inSub)
			{
				_0024STATIC_0024frmTrayGeomDetails_Activated_002420211C123D_0024inSub = true;
				SetFormCaption(mSection);
				EnableCLDistance();
				SynchronizeCLDistance();
				DoCalculation();
				_0024STATIC_0024frmTrayGeomDetails_Activated_002420211C123D_0024inSub = false;
			}
		}

		private void SetFormCaption(CSection aSection)
		{
			Text = "Geometry details for tray section no. " + Conversions.ToString(aSection.SectionNumber);
			SetChoosenItemText(aSection);
		}

		public bool IsInitialized()
		{
			return mSection != null;
		}

		private void frmTrayGeomDetails_Disposed(object sender, EventArgs e)
		{
			if (!IsDisposed)
			{
				CFormsFactory.Instance.Remove("frmCalculatedOutput");
				FormAccess.FormPerformance().Hide();
				mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
				mUnitTypeModel = null;
				if (mCartridgeDetails != null)
				{
					mCartridgeDetails.ActualIndexChanged -= mCartridgeDetails_ActualIndexChanged;
					mCartridgeDetails = null;
				}
				distributorControl.CalculationDone -= OnDistributorCalculationDone;
				ClassExtensions.DisposeIfNotNothing(distributorControl);
				distributorControl = null;
				CFormsFactory.Instance.Remove("frmSwept");
				mSweptBackWeirForm = null;
				CFormsFactory.Instance.Remove("frmSpoutAreaDesign");
				mSpoutAreaDesignForm = null;
				CFormsFactory.Instance.Remove("frmOptimizeDCSize");
				mOptimizeDCSize = null;
				mNoNts = null;
				CFormsFactory.Instance.Remove("frmOverviewPicture");
				mSection = null;
				mTrayControl = null;
				mCartridges = null;
				ClassExtensions.DisposeIfNotNothing(partialPanels);
				partialPanels = null;
				mDeviceTypeDictionary = null;
				DisposeGuiValues();
				ClassExtensions.DisposeIfNotNothing(mOpenAreaOpeningsConnector);
				mOpenAreaOpeningsConnector = null;
				ClassExtensions.DisposeIfNotNothing(mNTSNumberOfTraysConnector);
				mNTSNumberOfTraysConnector = null;
				ClassExtensions.DisposeIfNotNothing(mErrorHandler);
				mErrorHandler = null;
				mMaterialProvider = null;
			}
		}

		private void frmTrayGeomDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
			else
			{
				mIgnoreEvents = true;
			}
		}

		private void frmTrayGeomDetails_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mFluidNameGui);
			mFluidNameGui = null;
			ClassExtensions.DisposeIfNotNothing(mNTSGui);
			mNTSGui = null;
			ClassExtensions.DisposeIfNotNothing(mNumberOfTraysGui);
			mNumberOfTraysGui = null;
			ClassExtensions.DisposeIfNotNothing(mTrayTypeGui);
			mTrayTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDiameterGui);
			mDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mNoOfPassesGui);
			mNoOfPassesGui = null;
			ClassExtensions.DisposeIfNotNothing(mMaterialGui);
			mMaterialGui = null;
			ClassExtensions.DisposeIfNotNothing(mTrayThicknessGui);
			mTrayThicknessGui = null;
			ClassExtensions.DisposeIfNotNothing(mTraySpacingGui);
			mTraySpacingGui = null;
			ClassExtensions.DisposeIfNotNothing(mOpeningsGui);
			mOpeningsGui = null;
			ClassExtensions.DisposeIfNotNothing(mOpenAreaGui);
			mOpenAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mValveLiftGui);
			mValveLiftGui = null;
			ClassExtensions.DisposeIfNotNothing(mValveDensityGui);
			mValveDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mValveThicknessGui);
			mValveThicknessGui = null;
			ClassExtensions.DisposeIfNotNothing(mDowncomerTypeGui);
			mDowncomerTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mEfficencyGui);
			mEfficencyGui = null;
			ClassExtensions.DisposeIfNotNothing(mHasVaporTunnelGui);
			mHasVaporTunnelGui = null;
			ClassExtensions.DisposeIfNotNothing(mTopWidthSideGui);
			mTopWidthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mTopWidthCenterGui);
			mTopWidthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mTopWidthOffCenterGui);
			mTopWidthOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mBottomWidthSideGui);
			mBottomWidthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mBottomWidthCenterGui);
			mBottomWidthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mBottomWidthOffCenterGui);
			mBottomWidthOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirHeightSideGui);
			mOutletWeirHeightSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirHeightCenterGui);
			mOutletWeirHeightCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirHeightOffCenterGui);
			mOutletWeirHeightOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirLengthSideGui);
			mOutletWeirLengthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirLengthCenterGui);
			mOutletWeirLengthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirLengthOffCenterInboardGui);
			mOutletWeirLengthOffCenterInboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirLengthOffCenterOutboardGui);
			mOutletWeirLengthOffCenterOutboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirPickettingSideGui);
			mOutletWeirPickettingSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirPickettingCenterGui);
			mOutletWeirPickettingCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirPickettingOffCenterInboardGui);
			mOutletWeirPickettingOffCenterInboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mOutletWeirPickettingOffCenterOutboardGui);
			mOutletWeirPickettingOffCenterOutboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceHeightSideGui);
			mClearanceHeightSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceHeightCenterGui);
			mClearanceHeightCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceHeightOffCenterGui);
			mClearanceHeightOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceLengthSideGui);
			mClearanceLengthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceLengthCenterGui);
			mClearanceLengthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceLengthOffCenterInboardGui);
			mClearanceLengthOffCenterInboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceLengthOffCenterOutboardGui);
			mClearanceLengthOffCenterOutboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceBlankingSideGui);
			mClearanceBlankingSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceBlankingCenterGui);
			mClearanceBlankingCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceBlankingOffCenterInboardGui);
			mClearanceBlankingOffCenterInboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mClearanceBlankingOffCenterOutboardGui);
			mClearanceBlankingOffCenterOutboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirHeightSideGui);
			mInletWeirHeightSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirHeightCenterGui);
			mInletWeirHeightCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirHeightOffCenterGui);
			mInletWeirHeightOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirLengthSideGui);
			mInletWeirLengthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirLengthCenterGui);
			mInletWeirLengthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirLengthOffCenterInboardGui);
			mInletWeirLengthOffCenterInboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mInletWeirLengthOffCenterOutboardGui);
			mInletWeirLengthOffCenterOutboardGui = null;
			ClassExtensions.DisposeIfNotNothing(mSpoutAreaSideGui);
			mSpoutAreaSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mSpoutAreaCenterGui);
			mSpoutAreaCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mSpoutAreaOffCenterGui);
			mSpoutAreaOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mRecPanDepthSideGui);
			mRecPanDepthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mRecPanDepthCenterGui);
			mRecPanDepthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mRecPanDepthOffCenterGui);
			mRecPanDepthOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mPanWidthSideGui);
			mPanWidthSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mPanWidthCenterGui);
			mPanWidthCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mPanWidthOffCenterGui);
			mPanWidthOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mRadiusTipsSideGui);
			mRadiusTipsSideGui = null;
			ClassExtensions.DisposeIfNotNothing(mRadiusTipsCenterGui);
			mRadiusTipsCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mRadiusTipsOffCenterGui);
			mRadiusTipsOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mCartridgeIndexGui);
			mCartridgeIndexGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeirTypeGui);
			mWeirTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mCLDistanceToTowerWallTopGui);
			mCLDistanceToTowerWallTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mCLDistanceToTowerWallBtmGui);
			mCLDistanceToTowerWallBtmGui = null;
			ClassExtensions.DisposeIfNotNothing(mZBarSetGui);
			mZBarSetGui = null;
			ClassExtensions.DisposeIfNotNothing(mAntiJumpCenterGui);
			mAntiJumpCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mAntiJumpOffCenterGui);
			mAntiJumpOffCenterGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleBarGui);
			mBaffleBarGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsTargetCsAreaGui);
			mCsTargetCsAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsNumberOfCalmingSectionsGui);
			mCsNumberOfCalmingSectionsGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsNumberOfSlotsGui);
			mCsNumberOfSlotsGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsSlotTypeGui);
			mCsSlotTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsSlotHeightGui);
			mCsSlotHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsWeirHeightGui);
			mCsWeirHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsHeightGui);
			mCsHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsTopWidthGui);
			mCsTopWidthGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsBottomWidthGui);
			mCsBottomWidthGui = null;
			ClassExtensions.DisposeIfNotNothing(mCsSpoutAreaGui);
			mCsSpoutAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleInstallDirectionGui);
			mBaffleInstallDirectionGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleHoleDiameterGui);
			mBaffleHoleDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleNumberOfHolesGui);
			mBaffleNumberOfHolesGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWeirHeightGui);
			mBaffleWeirHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWidthAGui);
			mBaffleWidthAGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWidthBGui);
			mBaffleWidthBGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWidthCGui);
			mBaffleWidthCGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWidthDGui);
			mBaffleWidthDGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleWidthEGui);
			mBaffleWidthEGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOffsetFGui);
			mBaffleOffsetFGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOffsetGGui);
			mBaffleOffsetGGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOffsetHGui);
			mBaffleOffsetHGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOpenAreaEvenGui);
			mBaffleOpenAreaEvenGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOpenAreaOddGui);
			mBaffleOpenAreaOddGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleOverlapAreaGui);
			mBaffleOverlapAreaGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleHolePercentGui);
			mBaffleHolePercentGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleHoleDensityGui);
			mBaffleHoleDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleCurtainAreaEvenGui);
			mBaffleCurtainAreaEvenGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleCurtainAreaOddGui);
			mBaffleCurtainAreaOddGui = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleTowerAreaGui);
			mBaffleTowerAreaGui = null;
		}

		private void InitComponents()
		{
			mInitializing = true;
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
			mTrayTypeGui = new CStringGuiValue();
			mNoOfPassesGui = new CIntegerGuiValue();
			mDowncomerTypeGui = new CStringGuiValue();
			mWeirTypeGui = new CStringGuiValue();
			mValveLiftGui = new CGUIValue();
			mSpoutAreaSideGui = new CGUIValue();
			mSpoutAreaCenterGui = new CGUIValue();
			mSpoutAreaOffCenterGui = new CGUIValue();
			mMaterialGui = new CStringGuiValue();
			mFluidNameGui = new CStringGuiValue();
			mNTSGui = new CGUIValue();
			mNumberOfTraysGui = new CGUIValue();
			mDiameterGui = new CGUIValue();
			mTrayThicknessGui = new CGUIValue();
			mTraySpacingGui = new CGUIValue();
			mOpeningsGui = new CGUIValue();
			mOpenAreaGui = new CGUIValue();
			mValveDensityGui = new CGUIValue();
			mValveThicknessGui = new CGUIValue();
			mEfficencyGui = new CGUIValue();
			mHasVaporTunnelGui = new CBoolGuiValue();
			mTopWidthSideGui = new CGUIValue();
			mTopWidthCenterGui = new CGUIValue();
			mTopWidthOffCenterGui = new CGUIValue();
			mBottomWidthSideGui = new CGUIValue();
			mBottomWidthCenterGui = new CGUIValue();
			mBottomWidthOffCenterGui = new CGUIValue();
			mOutletWeirHeightSideGui = new CGUIValue();
			mOutletWeirHeightCenterGui = new CGUIValue();
			mOutletWeirHeightOffCenterGui = new CGUIValue();
			mOutletWeirLengthSideGui = new CGUIValue();
			mOutletWeirLengthCenterGui = new CGUIValue();
			mOutletWeirLengthOffCenterInboardGui = new CGUIValue();
			mOutletWeirLengthOffCenterOutboardGui = new CGUIValue();
			mOutletWeirPickettingSideGui = new CGUIValue();
			mOutletWeirPickettingCenterGui = new CGUIValue();
			mOutletWeirPickettingOffCenterInboardGui = new CGUIValue();
			mOutletWeirPickettingOffCenterOutboardGui = new CGUIValue();
			mClearanceHeightSideGui = new CGUIValue();
			mClearanceHeightCenterGui = new CGUIValue();
			mClearanceHeightOffCenterGui = new CGUIValue();
			mClearanceLengthSideGui = new CGUIValue();
			mClearanceLengthCenterGui = new CGUIValue();
			mClearanceLengthOffCenterInboardGui = new CGUIValue();
			mClearanceLengthOffCenterOutboardGui = new CGUIValue();
			mClearanceBlankingSideGui = new CGUIValue();
			mClearanceBlankingCenterGui = new CGUIValue();
			mClearanceBlankingOffCenterInboardGui = new CGUIValue();
			mClearanceBlankingOffCenterOutboardGui = new CGUIValue();
			mInletWeirHeightSideGui = new CGUIValue();
			mInletWeirHeightCenterGui = new CGUIValue();
			mInletWeirHeightOffCenterGui = new CGUIValue();
			mInletWeirLengthSideGui = new CGUIValue();
			mInletWeirLengthCenterGui = new CGUIValue();
			mInletWeirLengthOffCenterInboardGui = new CGUIValue();
			mInletWeirLengthOffCenterOutboardGui = new CGUIValue();
			mRecPanDepthSideGui = new CGUIValue();
			mRecPanDepthCenterGui = new CGUIValue();
			mRecPanDepthOffCenterGui = new CGUIValue();
			mPanWidthSideGui = new CGUIValue();
			mPanWidthCenterGui = new CGUIValue();
			mPanWidthOffCenterGui = new CGUIValue();
			mRadiusTipsSideGui = new CBoolGuiValue();
			mRadiusTipsCenterGui = new CBoolGuiValue();
			mRadiusTipsOffCenterGui = new CBoolGuiValue();
			mCartridgeIndexGui = new CIntegerGuiValue();
			mCLDistanceToTowerWallTopGui = new CGUIValue();
			mCLDistanceToTowerWallBtmGui = new CGUIValue();
			mZBarSetGui = new CBoolGuiValue();
			mAntiJumpCenterGui = new CBoolGuiValue();
			mAntiJumpOffCenterGui = new CBoolGuiValue();
			mBaffleBarGui = new CBoolGuiValue();
			mCsTargetCsAreaGui = new CGUIValue();
			mCsNumberOfCalmingSectionsGui = new CIntegerGuiValue();
			mCsNumberOfSlotsGui = new CIntegerGuiValue();
			mCsSlotTypeGui = new CStringGuiValue();
			mCsSlotHeightGui = new CGUIValue();
			mCsWeirHeightGui = new CGUIValue();
			mCsHeightGui = new CGUIValue();
			mCsTopWidthGui = new CGUIValue();
			mCsBottomWidthGui = new CGUIValue();
			mCsSpoutAreaGui = new CGUIValue();
			mBaffleInstallDirectionGui = new CStringGuiValue();
			mBaffleHoleDiameterGui = new CGUIValue();
			mBaffleNumberOfHolesGui = new CIntegerGuiValue();
			mBaffleWeirHeightGui = new CGUIValue();
			mBaffleWidthAGui = new CGUIValue();
			mBaffleWidthBGui = new CGUIValue();
			mBaffleWidthCGui = new CGUIValue();
			mBaffleWidthDGui = new CGUIValue();
			mBaffleWidthEGui = new CGUIValue();
			mBaffleOffsetFGui = new CGUIValue();
			mBaffleOffsetGGui = new CGUIValue();
			mBaffleOffsetHGui = new CGUIValue();
			mBaffleOpenAreaEvenGui = new CGUIValue();
			mBaffleOpenAreaOddGui = new CGUIValue();
			mBaffleOverlapAreaGui = new CGUIValue();
			mBaffleHolePercentGui = new CGUIValue();
			mBaffleHoleDensityGui = new CGUIValue();
			mBaffleCurtainAreaEvenGui = new CGUIValue();
			mBaffleCurtainAreaOddGui = new CGUIValue();
			mBaffleTowerAreaGui = new CGUIValue();
			FillCombos();
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			mNTSGui.Init(trayGeometryData.NTSReq, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNTS, CalculateAfterEvent);
			mNumberOfTraysGui.Init(trayGeometryData.NumberOfTrays, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtNumberOfTrays, CalculateAfterEvent);
			mDiameterGui.Init(trayGeometryData.Diameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDiameter, txtDiameter_Leave).ConnectUnitTypeLabel(lblDiameter);
			mTrayTypeGui.Init(trayGeometryData.TrayType, mErrorHandler).ConnectComboBox(cboTrayType, null, cboTrayType_SelectedIndexChanged);
			mNoOfPassesGui.Init(trayGeometryData.NumberOfPasses, mErrorHandler).ConnectComboBox(cboNumberOfPasses, cboNumberOfPasses_Leave, cboNumberOfPasses_SelectedIndexChanged);
			trayGeometryData.MaterialType.RawValue = mMaterialProvider.get_PackingMaterials(mSection.TrayGeometryData.MaterialType.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			mMaterialGui.Init(trayGeometryData.MaterialType, mErrorHandler).ConnectComboBox(cboMaterial, CalculateAfterEvent);
			mTrayThicknessGui.Init(trayGeometryData.Thickness, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtTrayThickness, CalculateAfterEvent).ConnectUnitTypeLabel(lblTrayThickness);
			mTraySpacingGui.Init(trayGeometryData.TraySpacing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtTraySpacing, CalculateAfterEvent).ConnectUnitTypeLabel(lblTraySpacing);
			mOpeningsGui.Init(trayGeometryData.NumberOfPerforations, mErrorHandler, CGUIValue.eValueType.vtInteger).ConnectTextBox(txtNumberOfPerforations, txtNumberOfPerforations_Leave).ConnectUnitTypeLabel(lblOpenings);
			mOpenAreaGui.Init(trayGeometryData.OpenArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOpenArea, txtOpenArea_Leave).ConnectUnitTypeLabel(lblOpenArea);
			mValveLiftGui.Init(trayGeometryData.ValveLift, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboValveLift, CalculateAfterEvent).ConnectUnitTypeLabel(lblValveLift);
			mValveThicknessGui.Init(trayGeometryData.ValveThickness, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtValveThickness, CalculateAfterEvent).ConnectUnitTypeLabel(lblValve_Thickness);
			mValveDensityGui.Init(trayGeometryData.ValveDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblValveDensity).ConnectUnitTypeLabel(lblValve_Density);
			mDowncomerTypeGui.Init(trayGeometryData.DowncomerType, mErrorHandler).ConnectComboBox(cboDowncomerType, null, null, cboDowncomerType_SelectedIndexChanged);
			mEfficencyGui.Init(trayGeometryData.Efficency, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEfficency, CalculateAfterEvent).ConnectUnitTypeLabel(lblEfficency);
			mTopWidthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCTopWidth);
			mTopWidthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthCenter, CalculateAfterEvent);
			mTopWidthOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthOffCenter, CalculateAfterEvent);
			mBottomWidthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDcBottomWidth);
			mBottomWidthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithCenter, CalculateAfterEvent);
			mBottomWidthOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithOffCenter, CalculateAfterEvent);
			mOutletWeirHeightSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirHeightSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCOutletWeirHeight);
			mOutletWeirHeightCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirHeightCenter, CalculateAfterEvent);
			mOutletWeirHeightOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirHeightOffCenter, CalculateAfterEvent);
			mOutletWeirLengthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirLengthSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCOutletWeirLength);
			mOutletWeirLengthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirLengthCenter, CalculateAfterEvent);
			mOutletWeirLengthOffCenterInboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirLengthOffCenter, CalculateAfterEvent);
			mOutletWeirLengthOffCenterOutboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirLengthOffCenterOutboard, CalculateAfterEvent);
			mOutletWeirPickettingSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirPicketingSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCOutletWeirPicketing);
			mOutletWeirPickettingCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirPicketingCenter, CalculateAfterEvent);
			mOutletWeirPickettingOffCenterInboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirPicketingOffCenter, CalculateAfterEvent);
			mOutletWeirPickettingOffCenterOutboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCOutletWeirPicketingOffCenterOutboard, CalculateAfterEvent);
			mClearanceHeightSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDcClearanceHeight);
			mClearanceHeightCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceCenter, CalculateAfterEvent);
			mClearanceHeightOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceOffCenter, CalculateAfterEvent);
			mClearanceLengthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceLengthSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCClearanceLength);
			mClearanceLengthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceLengthCenter, CalculateAfterEvent);
			mClearanceLengthOffCenterInboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceLengthOffCenter, CalculateAfterEvent);
			mClearanceLengthOffCenterOutboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceLengthOffCenterOutboard, CalculateAfterEvent);
			mClearanceBlankingSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceBlankingSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCClearanceBlanking);
			mClearanceBlankingCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceBlanking, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceBlankingCenter, CalculateAfterEvent);
			mClearanceBlankingOffCenterInboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceBlankingOffCenter, CalculateAfterEvent);
			mClearanceBlankingOffCenterOutboardGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCClearanceBlankingOffCenterOutboard, CalculateAfterEvent);
			mInletWeirHeightSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCInletWeirHeightSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCInletWeirHeight);
			mInletWeirHeightCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).InletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCInletWeirHeightCenter, CalculateAfterEvent);
			mInletWeirHeightOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).InletWeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCInletWeirHeightOffCenter, CalculateAfterEvent);
			mSpoutAreaSideGui.Init(trayGeometryData.DCSpoutAreaSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtSpoutAreaSide, aUserCanChange: true).ConnectUnitTypeLabel(lblSpoutArea);
			mSpoutAreaCenterGui.Init(trayGeometryData.DCSpoutAreaCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtSpoutAreaCenter, aUserCanChange: true);
			mSpoutAreaOffCenterGui.Init(trayGeometryData.DCSpoutAreaOffCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtSpoutAreaOffCenter, aUserCanChange: true);
			mRecPanDepthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanDepthSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDcRecPanDepth);
			mRecPanDepthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanDepthCenter, CalculateAfterEvent);
			mRecPanDepthOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanDepthOffCenter, CalculateAfterEvent);
			mPanWidthSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanWidthSide, CalculateAfterEvent).ConnectUnitTypeLabel(lblDCRecessedPanWidth);
			mPanWidthCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanWidthCenter, CalculateAfterEvent);
			mPanWidthOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCRecessedPanWidthOffCenter, CalculateAfterEvent);
			mRadiusTipsSideGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips).ConnectCheckBox(chkRadiusTipsSide, aInvertValue: false, CalculateAfterEvent);
			mRadiusTipsCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips).ConnectCheckBox(chkRadiusTipsCenter, aInvertValue: false, CalculateAfterEvent);
			mRadiusTipsOffCenterGui.Init(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips).ConnectCheckBox(chkRadiusTipsOffCenter, aInvertValue: false, CalculateAfterEvent);
			mHasVaporTunnelGui.Init(trayGeometryData.HasVaporTunnel).ConnectCheckBox(chkVaporTunnel, aInvertValue: false, CalculateAfterEvent);
			mWeirTypeGui.Init(trayGeometryData.WeirType, mErrorHandler).ConnectComboBox(cboWeirType, null, CalculateAfterEvent);
			mCLDistanceToTowerWallTopGui.Init(trayGeometryData.OffCenterDistanceTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterDistanceTop, txtOffCenterDistanceTop_Leave).ConnectUnitTypeLabel(lblOffCenterDistance);
			mCLDistanceToTowerWallBtmGui.Init(trayGeometryData.OffCenterDistanceBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterDistanceBtm, CalculateAfterEvent);
			mCartridgeIndexGui.Init(trayGeometryData.CartridgeIndex, mErrorHandler).ConnectComboBox(cboCartridgeIndex, CalculateAfterEvent, cboCartridgeIndex_SelectedIndexChanged);
			bool flag = mIgnoreEvents;
			mIgnoreEvents = true;
			mZBarSetGui.Init(trayGeometryData.zBar.ZBarSet).ConnectCheckBox(chkZBar, aInvertValue: false, chkZBar_CheckStateChanged);
			mAntiJumpCenterGui.Init(trayGeometryData.FlowEnhancers.AntiJumpBaffleCenterSet).ConnectCheckBox(chkAntijumpBaffleCenter, aInvertValue: false, CalculateAfterEvent);
			mAntiJumpOffCenterGui.Init(trayGeometryData.FlowEnhancers.AntiJumpBaffleOffCenterSet).ConnectCheckBox(chkAntiJumpBaffleOffCenter, aInvertValue: false, CalculateAfterEvent);
			mBaffleBarGui.Init(trayGeometryData.FlowEnhancers.BaffleBarSet).ConnectCheckBox(chkBaffleBar, aInvertValue: false, CalculateAfterEvent);
			mIgnoreEvents = flag;
			trayGeometryData = null;
			CalmingSection calmingSection = mSection.TrayGeometryData.CalmingSection;
			mCsTargetCsAreaGui.Init(calmingSection.TargetCsa, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtTargetCsa, CalculateAfterEvent).ConnectUnitTypeLabel(lblTargetCSA);
			mCsNumberOfCalmingSectionsGui.Init(calmingSection.NumberOfCalmingSections, mErrorHandler).ConnectComboBox(cboNumberOfDowncomers, CalculateAfterEvent, CalculateAfterEvent);
			mCsNumberOfSlotsGui.Init(calmingSection.NumberOfSlots, mErrorHandler).ConnectTextBox(txtNumberOfSlots, CalculateAfterEvent);
			mCsSlotTypeGui.Init(calmingSection.SlotType, mErrorHandler).ConnectComboBox(cboSlotType, CalculateAfterEvent, CalculateAfterEvent);
			mCsSlotHeightGui.Init(calmingSection.SlotHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSlotHeight, CalculateAfterEvent).ConnectUnitTypeLabel(lblSlotHeight);
			mCsWeirHeightGui.Init(calmingSection.WeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtWeirHeight, CalculateAfterEvent).ConnectUnitTypeLabel(lblWeirHeight);
			mCsHeightGui.Init(calmingSection.CSHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCsHeight, CalculateAfterEvent).ConnectUnitTypeLabel(lblCsHeight);
			mCsTopWidthGui.Init(calmingSection.TopWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblShellTopWidthValue).ConnectUnitTypeLabel(lblShellTopWidthLabel);
			mCsBottomWidthGui.Init(calmingSection.BottomWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblShellBottomWidthValue).ConnectUnitTypeLabel(lblShellBottomWidthLabel);
			mCsSpoutAreaGui.Init(calmingSection.SpoutArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblShellSpoutAreaValue).ConnectUnitTypeLabel(lblShellSpoutAreaLabel);
			calmingSection = null;
			BaffleTray baffleTray = mSection.TrayGeometryData.BaffleTray;
			mBaffleInstallDirectionGui.Init(baffleTray.InstallDirection, mErrorHandler).ConnectComboBox(cboInstallDirection, null, CalculateAfterEvent);
			mBaffleHoleDiameterGui.Init(baffleTray.HoleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboHoleDiameter, CalculateAfterEvent, null, null, FillBaffleHoleDiamCombo).ConnectUnitTypeLabel(lblHoleDiameter);
			mBaffleNumberOfHolesGui.Init(baffleTray.NumberOfHoles, mErrorHandler).ConnectTextBox(txtNumberOfHoles, CalculateAfterEvent);
			mBaffleWeirHeightGui.Init(baffleTray.WeirHeight, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtWeirHeightBaffle, CalculateAfterEvent).ConnectUnitTypeLabel(lblWeirHeightBaffle);
			mBaffleWidthAGui.Init(baffleTray.BaffleWidthA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBaffleWidthA, CalculateAfterEvent).ConnectUnitTypeLabel(lblBaffleWidthA);
			mBaffleWidthBGui.Init(baffleTray.BaffleWidthB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBaffleWidthB, CalculateAfterEvent).ConnectUnitTypeLabel(lblBaffleWidthB);
			mBaffleWidthCGui.Init(baffleTray.BaffleWidthC, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBaffleWidthC, CalculateAfterEvent).ConnectUnitTypeLabel(lblBaffleWidthC);
			mBaffleWidthDGui.Init(baffleTray.BaffleWidthD, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBaffleWidthD, CalculateAfterEvent).ConnectUnitTypeLabel(lblBaffleWidthD);
			mBaffleWidthEGui.Init(baffleTray.BaffleWidthE, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBaffleWidthE, CalculateAfterEvent).ConnectUnitTypeLabel(lblBaffleWidthE);
			mBaffleOffsetFGui.Init(baffleTray.BaffleOffsetF, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffsetF, CalculateAfterEvent).ConnectUnitTypeLabel(lblOffsetF);
			mBaffleOffsetGGui.Init(baffleTray.BaffleOffsetG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffsetG, CalculateAfterEvent).ConnectUnitTypeLabel(lblOffsetG);
			mBaffleOffsetHGui.Init(baffleTray.BaffleOffsetH, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffsetH, CalculateAfterEvent).ConnectUnitTypeLabel(lblOffsetH);
			mBaffleOpenAreaEvenGui.Init(baffleTray.OpenAreaEven, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblOpenAreaEvenValue).ConnectUnitTypeLabel(lblOpenAreaEven);
			mBaffleOpenAreaOddGui.Init(baffleTray.OpenAreaOdd, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblOpenAreaOddValue).ConnectUnitTypeLabel(lblOpenAreaOdd);
			mBaffleOverlapAreaGui.Init(baffleTray.OverlapArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblOverlapAreaValue).ConnectUnitTypeLabel(lblOverlapArea);
			mBaffleHolePercentGui.Init(baffleTray.HolePercent, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblHolePercentValue).ConnectUnitTypeLabel(lblHolePercent);
			mBaffleHoleDensityGui.Init(baffleTray.HoleDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblHoleDensityValue).ConnectUnitTypeLabel(lblHoleDensity);
			mBaffleCurtainAreaEvenGui.Init(baffleTray.CurtainAreaEven, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblCurtainAreaEvenValue).ConnectUnitTypeLabel(lblCurtainAreaEven);
			mBaffleCurtainAreaOddGui.Init(baffleTray.CurtainAreaOdd, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblCurtainAreaOddValue).ConnectUnitTypeLabel(lblCurtainAreaOdd);
			mBaffleTowerAreaGui.Init(mSection.TrayGeometryData.TowerArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblTowerAreaValue).ConnectUnitTypeLabel(lblTowerArea);
			baffleTray = null;
			mFluidNameGui.Init(mSection.fluidData.FluidName, mErrorHandler).ConnectTextBox(txtFluidName);
			SetInitialDesignButtomEnabled();
			SetLabelTexts();
			FillValveLiftCombo();
			PositionControlElements();
			mValveLiftGui.ReInit();
			UpdatePushValvesDisplay();
			if (mOpenAreaOpeningsConnector == null)
			{
				mOpenAreaOpeningsConnector = new CGUIValueConnector();
			}
			mOpenAreaOpeningsConnector.Init(mSection.TrayGeometryData.FractionalPerforationAsInput, txtOpenArea, txtNumberOfPerforations);
			if (mNTSNumberOfTraysConnector == null)
			{
				mNTSNumberOfTraysConnector = new CGUIValueConnector();
			}
			mNTSNumberOfTraysConnector.Init(mSection.TrayGeometryData.NTSAsInput, txtNTS, txtNumberOfTrays);
			InitInternalControls();
			mInitializing = false;
		}

		private void InitFrames()
		{
			short num = partialPanels.LBound();
			short num2 = partialPanels.UBound();
			checked
			{
				for (short num3 = num; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					Panel panel = partialPanels[num3];
					panel.Left = 3;
					panel.Width = 285;
					panel = null;
				}
			}
		}

		private bool ValidateInput()
		{
			if (!IsInitialized())
			{
				return false;
			}
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			if (trayGeometryData.IsShowerTray && (Operators.CompareString(trayGeometryData.TraySpacing.ErrorMessage, string.Empty, TextCompare: false) == 0 || Operators.CompareString(trayGeometryData.TraySpacing.ErrorMessage, "calculation not based on test data", TextCompare: false) == 0))
			{
				trayGeometryData.TraySpacing.ErrorMessage = string.Empty;
				if (trayGeometryData.TraySpacing.SI < 305.0)
				{
					trayGeometryData.TraySpacing.ErrorMessage = "calculation not based on test data";
				}
			}
			if (trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false) > 0 && Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0)
			{
				mErrorHandler.ResetError(cboCartridgeIndex);
				if ((trayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) > mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMax.get_RawValue(mdlSulcolGlobals.UnitType.US)) | (trayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) < mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMin.get_RawValue(mdlSulcolGlobals.UnitType.US)))
				{
					trayGeometryData.Diameter.ErrorMessage = "Diameter must be between " + mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMin.ValueAsString + " " + mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMin.Label + " and " + mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMax.ValueAsString + " " + mCartridges[trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false)].DiameterMax.Label;
					trayGeometryData.CartridgeIndex.ErrorMessage = "Change the diameter or the cartridge index!";
				}
			}
			if (trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false) == -1)
			{
				trayGeometryData.CartridgeIndex.ErrorMessage = "No adequate index found. Please choose one!";
			}
			trayGeometryData = null;
			return true;
		}

		private void DoCalculation(bool aKeepLayoutSuspended = false)
		{
			if (!IsInitialized() || _0024STATIC_0024DoCalculation_002420112_0024inSub)
			{
				return;
			}
			_0024STATIC_0024DoCalculation_002420112_0024inSub = true;
			mdlSulcolGlobals.gProject.Modified = true;
			if (!aKeepLayoutSuspended)
			{
				SuspendLayout();
			}
			try
			{
				if (ValidateInput())
				{
					mdlSulcolGlobals.Calculate(mSection);
					RefreshResults();
					if (mSection.TrayGeometryData.IsShellCsDesign)
					{
						RefreshNumberOfCs(mSection.TrayGeometryData.CalmingSection);
					}
					TrayGeometryCalculationDoneEvent?.Invoke();
				}
				mdlSulcolGlobals.gProject.Column.TraySpacingController.DoCalculation();
				UpdateWarnings();
			}
			finally
			{
				if (!aKeepLayoutSuspended)
				{
					ResumeLayout();
				}
				_0024STATIC_0024DoCalculation_002420112_0024inSub = false;
			}
			UpdatePushValvesDisplay();
		}

		private void RefreshNumberOfCs(CalmingSection aCalmingSection)
		{
			int result = 0;
			int.TryParse(cboNumberOfDowncomers.Text, out result);
			cboNumberOfDowncomers.Items.Clear();
			if (aCalmingSection.BoxCounts == null)
			{
				return;
			}
			foreach (int boxCount in aCalmingSection.BoxCounts)
			{
				cboNumberOfDowncomers.Items.Add(boxCount);
			}
			checked
			{
				if (aCalmingSection.BoxCounts.Count > 0)
				{
					while (!cboNumberOfDowncomers.Items.Contains(result) && result > 0)
					{
						result--;
					}
					if (result > 0)
					{
						cboNumberOfDowncomers.SelectedItem = result;
					}
					else
					{
						cboNumberOfDowncomers.SelectedIndex = cboNumberOfDowncomers.Items.Count - 1;
					}
				}
			}
		}

		private void UpdateWarnings()
		{
			if (!mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				return;
			}
			fraWarnings.Visible = false;
			mSection.ClearWarnings();
			lstWarnings.Items.Clear();
			checked
			{
				if (!mSection.TrayGeometryData.IsBaffleTrayDesign)
				{
					string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
					if (Operators.CompareString(rawValue, "CS NORMAL", TextCompare: false) == 0 || Operators.CompareString(rawValue, "CS HIFI", TextCompare: false) == 0)
					{
						int num = 11000;
						if (!mSection.TrayGeometryData.CalmingSection.PreviousBoxcountValid)
						{
							mSection.AddWarning((short)num, "Current number of CS not possible");
						}
						if (mSection.TrayGeometryData.CalmingSection.Errors != null)
						{
							foreach (string error in mSection.TrayGeometryData.CalmingSection.Errors)
							{
								mSection.AddWarning((short)num, "[E]: " + error);
								num++;
							}
							num = 12000;
							foreach (string warning in mSection.TrayGeometryData.CalmingSection.Warnings)
							{
								mSection.AddWarning((short)num, warning);
								num++;
							}
						}
					}
					else
					{
						if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) != 0)
						{
							if (mdlCoreCorrelations.SteparcDesign & (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0))
							{
								mSection.AddWarning(4001, "Consider StepArc design");
							}
							CheckConstrictionFactorWarning();
							short num2 = (short)mSection.trayCases.Count;
							for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
							{
								object instance = NewLateBinding.LateGet(mSection.trayCases[num3], null, "ResultElement", new object[0], null, null, null);
								if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "HF_PerTSRatioInPercent", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 90, TextCompare: false))
								{
									mSection.AddWarning(4003, "HF/TS > 90%");
								}
								CTrayDetailedResultElement cTrayDetailedResultElement = (CTrayDetailedResultElement)NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "DetailedResult", new object[0], null, null, null), null, "DetailedElements", new object[1] { 1 }, null, null, null);
								if (cTrayDetailedResultElement.DCBottomArea.get_RawValue(mdlSulcolGlobals.UnitType.US) / cTrayDetailedResultElement.DCTopArea.get_RawValue(mdlSulcolGlobals.UnitType.US) < 0.4)
								{
									mdlCoreCorrelations.ExtremeDCSloping = true;
								}
								if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "DCVelocityOldInPercent", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 80, TextCompare: false), Operators.CompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "DCVelocityInPercent", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 80, TextCompare: false)), mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 4), mdlCoreCorrelations.ExtremeDCSloping)))
								{
									mSection.AddWarning(4004, "Consult tray expert");
								}
								if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "DCFrothBackupInPercent", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 70, TextCompare: false), Operators.CompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 70, TextCompare: false))))
								{
									mSection.AddWarning(4005, "No feed into the downcomer");
								}
								if (Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Stability", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 0.3, TextCompare: false))
								{
									mSection.AddWarning(4006, "Stability factor too low (< 0.3)");
								}
								instance = null;
							}
						}
						CheckAntijumpbaffleWarning();
						CheckAntijumpbaffleRecommendation();
						CheckVapourCrossflowChannelingWarning();
						CheckSprayFactorWarning();
						CheckMinFlowPathLengthWarning();
						CheckTrayVibrationWarning();
						CheckDowncomerSealingWarning();
						CheckZBarWarning();
						CheckPicketingWarnings();
						CheckPanwidthWarnings();
						CheckValveliftWarning();
						CheckClearanceWarning();
						CheckMissingCustomDcDesignDataWarning();
					}
				}
				fraWarnings.Visible = false;
			}
		}

		private void CheckMissingCustomDcDesignDataWarning()
		{
			bool flag = true;
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			string rawValue = trayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0 || Operators.CompareString(rawValue, "MODARC", TextCompare: false) == 0)
			{
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength.US == 0.0 || trayGeometryData.FlowpathLengthA.US == 0.0 || trayGeometryData.ActiveAreaA.US == 0.0)
				{
					flag = false;
				}
				short num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
				if (num >= 2 && (trayGeometryData.FlowpathLengthB.US == 0.0 || trayGeometryData.ActiveAreaB.US == 0.0))
				{
					flag = false;
				}
				if (num >= 3 && (trayGeometryData.FlowpathLengthC.US == 0.0 || trayGeometryData.ActiveAreaC.US == 0.0))
				{
					flag = false;
				}
				if (num == 4 && (trayGeometryData.FlowpathLengthD.US == 0.0 || trayGeometryData.ActiveAreaD.US == 0.0))
				{
					flag = false;
				}
				if ((num == 2 || num == 4) && (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength.US == 0.0))
				{
					flag = false;
				}
				if ((num == 3 || num == 4) && (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomArea.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard.US == 0.0 || trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard.US == 0.0))
				{
					flag = false;
				}
				if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "MODARC", TextCompare: false) == 0)
				{
					flag = trayGeometryData.ModarcData.MandatoryDataOk();
				}
			}
			if (flag)
			{
				cmdDcCustomDesign.BackColor = Color.FromName(KnownColor.Control.ToString());
				return;
			}
			cmdDcCustomDesign.BackColor = Color.Red;
			trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.WarningMessage = "Missing data for custom DC design";
		}

		private void CheckValveliftWarning()
		{
			if (cboValveLift.Items.Count == 0)
			{
				return;
			}
			string warningMessage = "Select maximum lift height for a cost effective design.";
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			switch (trayGeometryData.TrayType.RawValue)
			{
			case "MMVG":
			case "MVG":
			case "SVG":
			case "LVG":
			{
				double num = Conversions.ToDouble(cboValveLift.Items[checked(cboValveLift.Items.Count - 1)].ToString());
				if (Conversions.ToDouble(trayGeometryData.ValveLift.ValueAsString) < num)
				{
					trayGeometryData.ValveLift.WarningMessage = warningMessage;
				}
				else
				{
					trayGeometryData.ValveLift.WarningMessage = "";
				}
				break;
			}
			default:
				trayGeometryData.ValveLift.WarningMessage = "";
				break;
			}
		}

		private void CheckPanwidthWarnings()
		{
			string warningMessage = "The pan width must exceed the downcomer bottom width.";
			short num = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			CDowncomer cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
			if ((cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) > 0.0) & (cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) < cDowncomer.BottomWidth.get_RawValue(mdlSulcolGlobals.UnitType.US)))
			{
				cDowncomer.RecessedPanWidth.WarningMessage = warningMessage;
			}
			else
			{
				cDowncomer.RecessedPanWidth.WarningMessage = "";
			}
			if (num == 2 || num == 4)
			{
				cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
				if ((cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) > 0.0) & (cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) < cDowncomer.BottomWidth.get_RawValue(mdlSulcolGlobals.UnitType.US)))
				{
					cDowncomer.RecessedPanWidth.WarningMessage = warningMessage;
				}
				else
				{
					cDowncomer.RecessedPanWidth.WarningMessage = "";
				}
			}
			if (num == 3 || num == 4)
			{
				cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
				if ((cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) > 0.0) & (cDowncomer.RecessedPanWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) < cDowncomer.BottomWidth.get_RawValue(mdlSulcolGlobals.UnitType.US)))
				{
					cDowncomer.RecessedPanWidth.WarningMessage = warningMessage;
				}
				else
				{
					cDowncomer.RecessedPanWidth.WarningMessage = "";
				}
			}
		}

		private void CheckPicketingWarnings()
		{
			string warningMessage = "Weir length exceeds the chord length, please consult tray expert.";
			short num = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			if (num == 2 || num == 4)
			{
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength.get_RawValue(mdlSulcolGlobals.UnitType.US))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.WarningMessage = warningMessage;
				}
				else
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.WarningMessage = "";
				}
			}
			if (num == 3 || num == 4)
			{
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.get_RawValue(mdlSulcolGlobals.UnitType.US))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.WarningMessage = warningMessage;
				}
				else
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.WarningMessage = "";
				}
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard.get_RawValue(mdlSulcolGlobals.UnitType.US))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.WarningMessage = warningMessage;
				}
				else
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.WarningMessage = "";
				}
			}
		}

		private void CheckExcessiveDowncomerClearanceWarning()
		{
			string warningMessage = "Downcomer clearance may be excessive. Check the geometry input.";
			short num = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.WarningMessage = "";
			trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.WarningMessage = "";
			trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.WarningMessage = "";
			if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0)
			{
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.TraySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US) / 2.0)
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.WarningMessage = warningMessage;
				}
				if ((num == 2 || num == 4) & (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.TraySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US) / 2.0))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.WarningMessage = warningMessage;
				}
				if ((num == 3 || num == 4) & (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) > trayGeometryData.TraySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US) / 2.0))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.WarningMessage = warningMessage;
				}
			}
			else if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "STANDARD", TextCompare: false) == 0)
			{
				if (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.US > 5.0)
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.WarningMessage = warningMessage;
				}
				if ((num == 2 || num == 4) & (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.US > 5.0))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.WarningMessage = warningMessage;
				}
				if ((num == 3 || num == 4) & (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.US > 5.0))
				{
					trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.WarningMessage = warningMessage;
				}
			}
		}

		private void CheckAntijumpbaffleWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			short num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			if (num == 1)
			{
				return;
			}
			bool rawValue = trayGeometryData.FlowEnhancers.AntiJumpBaffleCenterSet.RawValue;
			bool rawValue2 = trayGeometryData.FlowEnhancers.AntiJumpBaffleOffCenterSet.RawValue;
			if ((num == 2 && rawValue) || (num == 3 && rawValue2) || (num == 4 && rawValue && rawValue2))
			{
				return;
			}
			bool flag = false;
			if (!rawValue && (num == 2 || num == 4))
			{
				flag |= trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) <= 12.0;
			}
			if (!rawValue2 && (num == 3 || num == 4))
			{
				flag |= trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) <= 12.0;
			}
			checked
			{
				short num2 = (short)mSection.trayCases.Count;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					CTrayCase cTrayCase = (CTrayCase)mSection.trayCases[num3];
					CTrayResultElement resultElement = cTrayCase.ResultElement;
					flag |= (resultElement.Flood.get_RawValue(mdlSulcolGlobals.UnitType.US) > 60.0) & (resultElement.DCVelocityOldInPercent.get_RawValue(mdlSulcolGlobals.UnitType.US) > 60.0);
					flag |= resultElement.DCFrothBackupInPercent.get_RawValue(mdlSulcolGlobals.UnitType.US) > 67.5;
					flag |= resultElement.WeirLoading.SI > 87.18;
					resultElement = null;
					CTrayDetailedResult detailedResult = cTrayCase.ResultElement.DetailedResult;
					unchecked
					{
						if ((num == 2 || num == 4) && !rawValue)
						{
							flag |= detailedResult.get_trayPanelResultElement("B").FrothHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 0.5 * trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US);
						}
						if (num == 3 && !rawValue2)
						{
							flag |= detailedResult.get_trayPanelResultElement("B").FrothHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 0.5 * trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US);
							flag |= detailedResult.get_trayPanelResultElement("C").FrothHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 0.5 * trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US);
						}
						if (num == 4 && !rawValue2)
						{
							flag |= detailedResult.get_trayPanelResultElement("C").FrothHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 0.5 * trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US);
							flag |= detailedResult.get_trayPanelResultElement("D").FrothHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 0.5 * trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US);
						}
						detailedResult = null;
						if (flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					mSection.AddWarning(4010, "Anti-Jump-Baffle recommended");
				}
			}
		}

		private void CheckAntijumpbaffleRecommendation()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			short num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			if (num != 1)
			{
				bool rawValue = trayGeometryData.FlowEnhancers.AntiJumpBaffleCenterSet.RawValue;
				bool rawValue2 = trayGeometryData.FlowEnhancers.AntiJumpBaffleOffCenterSet.RawValue;
				bool flag = false;
				if (rawValue && (num == 2 || num == 4))
				{
					flag = CheckPicketing(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength);
				}
				if (!flag && rawValue2 && (num == 3 || num == 4))
				{
					flag = CheckPicketing(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard);
					flag &= CheckPicketing(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard);
				}
				if (flag)
				{
					mSection.AddWarning(4017, "Anti-Jump-Baffle can be replaced by a staggered picketing");
				}
			}
		}

		private void CheckConstrictionFactorWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			bool flag = !(((Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0) & trayGeometryData.FlowEnhancers.BaffleBarSet.RawValue) | (Operators.CompareString(trayGeometryData.FlowEnhancers.PushValveType.RawValue, "NONE", TextCompare: false) != 0));
			if (flag)
			{
				trayGeometryData.ConstrictionFactorBottom.WarnConstraintValueMinUs = 0.55;
				trayGeometryData.ConstrictionFactorTop.WarnConstraintValueMinUs = 0.55;
			}
			else
			{
				trayGeometryData.ConstrictionFactorBottom.WarnConstraintValueMinUs = Limit.GREATER_ZERO;
				trayGeometryData.ConstrictionFactorTop.WarnConstraintValueMinUs = Limit.GREATER_ZERO;
			}
			trayGeometryData.ConstrictionFactorTop.WarningMessage = string.Empty;
			trayGeometryData.ConstrictionFactorBottom.WarningMessage = string.Empty;
			if (mdlCoreCorrelations.ConstrictionFactorBelowMinimum && flag)
			{
				mSection.AddWarning(4002, "Redirecting devices required");
				if (trayGeometryData.ConstrictionFactorBottom.get_RawValue(mdlSulcolGlobals.UnitType.US) < trayGeometryData.ConstrictionFactorBottom.WarnConstraintValueMinUs)
				{
					trayGeometryData.ConstrictionFactorBottom.WarningMessage = "Redirecting devices required";
				}
				if (trayGeometryData.ConstrictionFactorTop.get_RawValue(mdlSulcolGlobals.UnitType.US) < trayGeometryData.ConstrictionFactorTop.WarnConstraintValueMinUs)
				{
					trayGeometryData.ConstrictionFactorTop.WarningMessage = "Redirecting devices required";
				}
			}
		}

		private void CheckClearanceWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			CTrayDetailedResult cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			short num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			CheckExcessiveDowncomerClearanceWarning();
			if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) != 0)
			{
				return;
			}
			string text = string.Empty;
			CDowncomer cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
			if (trayGeometryData.FlowEnhancers.BaffleBarSet.RawValue)
			{
				text = CheckClearanceForBaffleBar();
			}
			double sI = cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomArea.SI;
			double num2 = cDowncomer.ClearanceHeight.SI * cDowncomer.ClearanceLength.SI;
			if ((sI - trayGeometryData.DCSpoutAreaSide.SI) * 1000000.0 > num2)
			{
				text += Conversions.ToString(Interaction.IIf(string.IsNullOrEmpty(text), "", " | "));
				text += "Capacity reduction due to low DC clearance.";
			}
			if (!string.IsNullOrEmpty(text))
			{
				cDowncomer.ClearanceHeight.WarningMessage = text;
			}
			if (num == 2 || num == 4)
			{
				cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
				sI = cTrayDetailedResult.get_trayDetailedResultElement("Center").DCBottomArea.SI;
				num2 = cDowncomer.ClearanceHeight.SI * cDowncomer.ClearanceLength.SI;
				if ((sI - trayGeometryData.DCSpoutAreaCenter.SI) * 1000000.0 > num2)
				{
					cDowncomer.ClearanceHeight.WarningMessage = "Capacity reduction due to low DC clearance.";
				}
			}
			if (num == 3 || num == 4)
			{
				cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
				sI = cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCBottomArea.SI;
				num2 = cDowncomer.ClearanceHeight.SI * (cDowncomer.ClearanceLengthInboard.SI + cDowncomer.ClearanceLengthOutboard.SI);
				if (num == 4)
				{
					num2 = 2.0 * num2;
					sI = 2.0 * sI;
				}
				if ((sI - trayGeometryData.DCSpoutAreaOffCenter.SI) * 1000000.0 > num2)
				{
					cDowncomer.ClearanceHeight.WarningMessage = "Capacity reduction due to low DC clearance.";
				}
			}
		}

		private string CheckClearanceForBaffleBar()
		{
			string result = string.Empty;
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			CDowncomer cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
			double num = 25.0;
			double num2 = 1.05;
			double num3 = GetMaxValveLiftInMm() + trayGeometryData.Thickness.SI + 2.0;
			double num4 = 2.83;
			CTrayCase spoutTrayCase = mSection.SpoutTrayCase;
			double sI = spoutTrayCase.liquidFlow.SI;
			double sI2 = trayGeometryData.SpoutFluidElement.RhoL.SI;
			short num5 = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			double num6 = 0.15;
			double num7 = 0.9;
			double num8 = ((!trayGeometryData.zBar.ZBarSet.RawValue) ? mdlMath.ChordLength(trayGeometryData.Diameter.SI / 2.0, cDowncomer.BottomWidth.SI) : mdlMath.ChordLength(trayGeometryData.Diameter.SI / 2.0, trayGeometryData.zBar.OldDCBtmWidthSide.SI));
			double num9 = num8 / 1000.0 / num7 / Math.Pow(trayGeometryData.Diameter.SI / 1000.0, 0.02) * (1.0 - num6);
			double num10 = cDowncomer.ExitFrothDensity.get_RawValue(mdlSulcolGlobals.UnitType.US);
			CValue cValue = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.000", "0.0");
			cValue.SI = num3 + num + num2 * num4 * Math.Pow(sI / (double)num5 / sI2 / num9 / num10, 2.0 / 3.0);
			if (cDowncomer.ClearanceHeight.US < cValue.US)
			{
				result = $"Required height for baffle bar: {cValue.ValueAsString} {cValue.Label}";
			}
			return result;
		}

		private double GetMaxValveLiftInMm()
		{
			double result = 0.0;
			if (cboValveLift.Items.Count > 0 && double.TryParse(Conversions.ToString(cboValveLift.Items[checked(cboValveLift.Items.Count - 1)]), NumberStyles.Float, CultureInfo.InvariantCulture, out result) && mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				CValue cValue = ValueFactory.CreateLengthValue(result);
				result = cValue.SI;
			}
			return result;
		}

		private bool CheckPicketing(CValue aPickLength, CValue aWeirLength, double oPercentFactor = 0.45)
		{
			bool result = false;
			if ((aPickLength.get_RawValue(mdlSulcolGlobals.UnitType.US) > 0.0) & (aWeirLength.get_RawValue(mdlSulcolGlobals.UnitType.US) > 0.0))
			{
				result = (aWeirLength.get_RawValue(mdlSulcolGlobals.UnitType.US) - aPickLength.get_RawValue(mdlSulcolGlobals.UnitType.US)) / aWeirLength.get_RawValue(mdlSulcolGlobals.UnitType.US) > oPercentFactor;
			}
			return result;
		}

		private void CheckVapourCrossflowChannelingWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			double num = trayGeometryData.TraySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US);
			bool flag = false;
			if (!(trayGeometryData.OpenArea.get_RawValue(mdlSulcolGlobals.UnitType.US) > 11.0))
			{
				return;
			}
			checked
			{
				short num2 = (short)mSection.trayCases.Count;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					CTrayCase cTrayCase = (CTrayCase)mSection.trayCases[num3];
					CTrayDetailedResult detailedResult = cTrayCase.ResultElement.DetailedResult;
					switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
					{
					case 1:
						flag = (detailedResult.get_trayPanelResultElement("A").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("A").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						break;
					case 2:
						flag = (detailedResult.get_trayPanelResultElement("A").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("A").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("B").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("B").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						break;
					case 3:
						flag = (detailedResult.get_trayPanelResultElement("A").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("A").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("B").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("B").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("C").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("C").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						break;
					case 4:
						flag = (detailedResult.get_trayPanelResultElement("A").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("A").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("B").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("B").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("C").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("C").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						flag |= (detailedResult.get_trayPanelResultElement("D").FlowPathLength.get_RawValue(mdlSulcolGlobals.UnitType.US) / num > 2.25) & (detailedResult.get_trayPanelResultElement("D").Weirloading.get_RawValue(mdlSulcolGlobals.UnitType.US) > 6.15);
						break;
					}
					detailedResult = null;
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					mSection.AddWarning(4011, "Vapour crossflow channeling possible.");
				}
			}
		}

		private void CheckSprayFactorWarning()
		{
			checked
			{
				short num = (short)mSection.trayCases.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[num2], null, "ResultElement", new object[0], null, null, null), null, "SprayFactor", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 2.78, TextCompare: false))
					{
						mSection.AddWarning(4012, "Consider picket fence weir");
						break;
					}
				}
			}
		}

		private void CheckMinFlowPathLengthWarning()
		{
			checked
			{
				short num = (short)mSection.trayCases.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[num2], null, "ResultElement", new object[0], null, null, null), null, "MinFlowPath", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 17.5, TextCompare: false))
					{
						mSection.AddWarning(4013, "Flow path too short for standard manway");
						break;
					}
				}
			}
		}

		private void CheckTrayVibrationWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			checked
			{
				short num = (short)mSection.trayCases.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					CTrayCase cTrayCase = (CTrayCase)mSection.trayCases[num2];
					if ((cTrayCase.ResultElement.SieveVibrationFactor.get_RawValue(mdlSulcolGlobals.UnitType.US) < 1.6) & (cTrayCase.fluidElement.RhoG.get_RawValue(mdlSulcolGlobals.UnitType.US) < 0.1))
					{
						mSection.AddWarning(4014, "Harmonic tray fatigue possible");
						break;
					}
				}
			}
		}

		private void CheckDowncomerSealingWarning()
		{
			double[] array = new double[4];
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
			{
				CDowncomer cDowncomer8 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				array[1] = cDowncomer8.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer8.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer8.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer8 = null;
				break;
			}
			case 2:
			{
				CDowncomer cDowncomer6 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				array[1] = cDowncomer6.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer6.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer6.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer6 = null;
				CDowncomer cDowncomer7 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
				array[2] = cDowncomer7.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer7.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer7.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer7 = null;
				break;
			}
			case 3:
			{
				CDowncomer cDowncomer4 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				array[1] = cDowncomer4.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer4.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer4.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer4 = null;
				CDowncomer cDowncomer5 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
				array[3] = cDowncomer5.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer5.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer5.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer5 = null;
				break;
			}
			case 4:
			{
				CDowncomer cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				array[1] = cDowncomer.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer = null;
				CDowncomer cDowncomer2 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
				array[2] = cDowncomer2.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer2.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer2.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer2 = null;
				CDowncomer cDowncomer3 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
				array[3] = cDowncomer3.ClearanceHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer3.InletWeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US) - cDowncomer3.RecessedPanDepth.get_RawValue(mdlSulcolGlobals.UnitType.US);
				cDowncomer3 = null;
				break;
			}
			}
			checked
			{
				short num = (short)mSection.trayCases.Count;
				bool flag = default(bool);
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					CTrayCase cTrayCase = (CTrayCase)mSection.trayCases[num2];
					CTrayDetailedResult detailedResult = cTrayCase.ResultElement.DetailedResult;
					if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "STANDARD", TextCompare: false) == 0)
					{
						switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
						{
						case 1:
							flag = cTrayCase.ResultElement.DCHeadLoss.US < array[1] - detailedResult.get_trayPanelResultElement("A").ClearLiquidHeight.US - 0.5;
							break;
						case 2:
							flag = cTrayCase.ResultElement.DCHeadLoss.US < array[1] - detailedResult.get_trayPanelResultElement("B").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[2] - detailedResult.get_trayPanelResultElement("A").ClearLiquidHeight.US - 0.5;
							break;
						case 3:
							flag = cTrayCase.ResultElement.DCHeadLoss.US < array[1] - detailedResult.get_trayPanelResultElement("B").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[3] - detailedResult.get_trayPanelResultElement("A").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[3] - detailedResult.get_trayPanelResultElement("C").ClearLiquidHeight.US - 0.5;
							break;
						case 4:
							flag = cTrayCase.ResultElement.DCHeadLoss.US < array[1] - detailedResult.get_trayPanelResultElement("C").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[3] - detailedResult.get_trayPanelResultElement("A").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[3] - detailedResult.get_trayPanelResultElement("B").ClearLiquidHeight.US - 0.5;
							flag |= cTrayCase.ResultElement.DCHeadLoss.US < array[2] - detailedResult.get_trayPanelResultElement("D").ClearLiquidHeight.US - 0.5;
							break;
						}
					}
					else if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0)
					{
						double num3 = 10193.67991845056 / mSection.fluidData.GetMinRhoL();
						switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
						{
						case 1:
							flag = cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("A").PressureDrop.SI * num3;
							break;
						case 2:
							flag = cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("A").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("B").PressureDrop.SI * num3;
							break;
						case 3:
							flag = cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("A").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("B").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("C").PressureDrop.SI * num3;
							break;
						case 4:
							flag = cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("A").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("B").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("C").PressureDrop.SI * num3;
							flag |= cTrayCase.ResultElement.DCClearLiquid.SI < 6.0 + detailedResult.get_trayPanelResultElement("D").PressureDrop.SI * num3;
							break;
						}
					}
					detailedResult = null;
					if (flag)
					{
						if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "STANDARD", TextCompare: false) == 0)
						{
							mSection.AddWarning(4015, "Downcomer(s) may not be sealed - decrease clearance or increase weir height");
						}
						else if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0)
						{
							mSection.AddWarning(4015, "Downcomer(s) may not be sealed");
						}
						break;
					}
				}
			}
		}

		private void CheckZBarWarning()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			short num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			bool flag = default(bool);
			if (trayGeometryData.zBar.ZBarSet.RawValue)
			{
				flag = Math.Abs(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) - trayGeometryData.zBar.get_OldDCTopWidth("Side").get_RawValue(mdlSulcolGlobals.UnitType.US)) < 1.0;
				if (flag && (num == 2 || num == 4))
				{
					flag = Math.Abs(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) - trayGeometryData.zBar.get_OldDCTopWidth("Center").get_RawValue(mdlSulcolGlobals.UnitType.US)) < 1.0;
				}
				if (flag && (num == 3 || num == 4))
				{
					flag = Math.Abs(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US) - trayGeometryData.zBar.get_OldDCTopWidth("OffCenter").get_RawValue(mdlSulcolGlobals.UnitType.US)) < 1.0;
				}
			}
			if (flag)
			{
				mSection.AddWarning(4016, "Please check, if a design without Z-Bar is also feasible");
			}
		}

		private void RefreshResults()
		{
			CtlTrayResult.Refresh();
			UpdateCalculatedWindow();
			UpdateDetailedThicknessLabel();
		}

		public void HandleNtsVisibility()
		{
			if (mSection != null)
			{
				pnlNts.Visible = !mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue;
				if (mNoNts.RawValue)
				{
					mSection.TrayGeometryData.NTSAsInput.RawValue = false;
				}
			}
		}

		private void FillCombos()
		{
			bool flag = mIgnoreEvents;
			mIgnoreEvents = true;
			FillNumberOfPassesCombo();
			FillTrayTypeCombo();
			FillMaterialTypeCombo();
			FillValveLiftCombo();
			FillDowncomerCombo();
			FillGeometryCombo();
			FillCartridgeIndexCombo();
			FillWeirTypeCombo();
			FillSlottypeCombo();
			FillInstallDirCombo();
			FillBaffleHoleDiamCombo();
			mIgnoreEvents = flag;
		}

		private void FillBaffleHoleDiamCombo()
		{
			if (!IsInitialized())
			{
				return;
			}
			double[] array = new double[14]
			{
				6.0, 8.0, 10.0, 12.0, 12.7, 13.0, 14.0, 16.0, 18.0, 20.0,
				22.0, 24.0, 25.0, 25.4
			};
			double[] array2 = new double[13]
			{
				0.25, 0.3125, 0.375, 0.4375, 0.5, 0.5625, 0.625, 0.6875, 0.75, 0.8125,
				0.875, 0.9375, 1.0
			};
			cboHoleDiameter.Items.Clear();
			switch (mdlSulcolGlobals.UnitTypeModel.unitType)
			{
			case mdlSulcolGlobals.UnitType.SI:
			{
				double num = mdlMath.NearestValueInArray(array, mSection.TrayGeometryData.BaffleTray.HoleDiameter.SI);
				double[] array4 = array;
				foreach (double num3 in array4)
				{
					cboHoleDiameter.Items.Add(num3.ToString("0.0"));
				}
				cboHoleDiameter.SelectedItem = num.ToString("0.0");
				break;
			}
			case mdlSulcolGlobals.UnitType.US:
			{
				double num = mdlMath.NearestValueInArray(array2, mSection.TrayGeometryData.BaffleTray.HoleDiameter.US);
				double[] array3 = array2;
				foreach (double num2 in array3)
				{
					cboHoleDiameter.Items.Add(num2.ToString("0.0000"));
				}
				cboHoleDiameter.SelectedItem = num.ToString("0.0000");
				break;
			}
			}
		}

		private void FillInstallDirCombo()
		{
			cboInstallDirection.Items.Clear();
			cboInstallDirection.Items.Add("down");
			cboInstallDirection.Items.Add("up");
		}

		private void FillSlottypeCombo()
		{
			cboSlotType.Items.Clear();
			cboSlotType.Items.Add("Side Slots");
			cboSlotType.Items.Add("Sealed");
		}

		private void FillWeirTypeCombo()
		{
			cboWeirType.Items.Clear();
			cboWeirType.Items.Add("Normal");
			cboWeirType.Items.Add("Swept Back");
		}

		private string FillMaterialTypeCombo()
		{
			if (!IsInitialized())
			{
				return mdlSulcolGlobals.gProject.MaterialProvider.get_PackingMaterials("304").get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			}
			string result = mdlSulcolGlobals.gProject.MaterialProvider.get_PackingMaterials(mSection.TrayGeometryData.MaterialType.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			cboMaterial.Items.Clear();
			short num = 0;
			do
			{
				cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_PackingMaterials(Conversions.ToString((int)num)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
				checked
				{
					num = (short)unchecked(num + 1);
				}
			}
			while (num <= 30);
			return result;
		}

		private void FillDowncomerCombo()
		{
			cboDowncomerType.Items.Clear();
			cboDowncomerType.Items.Add("STANDARD");
			if (mSection.GeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) < 31.0)
			{
				cboDowncomerType.Items.Add("CARTRIDGE");
			}
			mDowncomerTypeGui.ReInit();
		}

		public void FillGeometryCombo()
		{
			cboGeomName.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.TrayGeometries.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayGeometry cTrayGeometry = (CTrayGeometry)enumerator.Current;
					cboGeomName.Items.Add(cTrayGeometry.GeometryName);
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
		}

		private void FillTrayTypeCombo()
		{
			cboTrayType.Items.Clear();
			mDeviceTypeDictionary = GetDevices();
			foreach (KeyValuePair<string, string> item in mDeviceTypeDictionary)
			{
				cboTrayType.Items.Add(item.Key);
			}
		}

		private void FillValveLiftCombo()
		{
			if (!IsInitialized())
			{
				return;
			}
			List<ValuePair> list = new List<ValuePair>();
			List<ValuePair> list2 = new List<ValuePair>();
			cboValveLift.Items.Clear();
			cboValveLift.ClearGrayedItemSet();
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CS NORMAL", TextCompare: false) == 0 || Operators.CompareString(rawValue, "CS HIFI", TextCompare: false) == 0)
			{
				if (ShellCalculator.AllValves.Count == 0)
				{
					using ShellCalculator shellCalculator = new ShellCalculator(Section.BlueTrayCase);
					shellCalculator.InitializeShellTechDllAndXml();
				}
				if (ShellCalculator.AllValves.SupportedLeglengthsForValvename(mSection.TrayGeometryData.TrayType.RawValue).Count > 0)
				{
					GetShellValveLifts(list, list2);
				}
				else
				{
					GetSultechValveLifts(list, list2);
				}
			}
			else
			{
				GetSultechValveLifts(list, list2);
			}
			foreach (ValuePair item in list)
			{
				if (item.Value() > 0.0)
				{
					cboValveLift.Items.Add(item.ToString());
				}
			}
			foreach (ValuePair item2 in list2)
			{
				cboValveLift.AddGrayedOutItem(item2.ToString());
			}
		}

		private void GetSultechValveLifts(List<ValuePair> valveLifts, List<ValuePair> grayedOutValveLifts)
		{
			switch (Strings.UCase(mSection.TrayGeometryData.TrayType.RawValue))
			{
			case "BDP":
			case "BDH":
			{
				ValuePair item = new ValuePair(7.9, 0.3125);
				valveLifts.Add(item);
				item = new ValuePair(9.5, 0.375);
				valveLifts.Add(item);
				item = new ValuePair(11.1, 0.4375);
				valveLifts.Add(item);
				item = new ValuePair(12.7, 0.5);
				valveLifts.Add(item);
				break;
			}
			case "RV-1":
			{
				ValuePair item = new ValuePair(9.5, 0.375);
				valveLifts.Add(item);
				item = new ValuePair(11.1, 0.4375);
				valveLifts.Add(item);
				item = new ValuePair(12.7, 0.5);
				valveLifts.Add(item);
				item = new ValuePair(14.3, 0.5625);
				valveLifts.Add(item);
				break;
			}
			case "RC-1":
			case "RC-4":
			{
				ValuePair item = new ValuePair(9.5, 0.375);
				valveLifts.Add(item);
				item = new ValuePair(11.1, 0.4375);
				valveLifts.Add(item);
				item = new ValuePair(12.7, 0.5);
				valveLifts.Add(item);
				break;
			}
			case "RV-4":
			{
				ValuePair item = new ValuePair(14.3, 0.5625);
				valveLifts.Add(item);
				break;
			}
			case "SNAP-IN":
			{
				ValuePair item = new ValuePair(12.0, 0.4724);
				valveLifts.Add(item);
				break;
			}
			case "SVG":
			case "LVG":
			{
				ValuePair item = new ValuePair(6.4, 0.25);
				valveLifts.Add(item);
				item = new ValuePair(7.9, 0.3125);
				valveLifts.Add(item);
				item = new ValuePair(9.5, 0.375);
				valveLifts.Add(item);
				item = new ValuePair(11.1, 0.4375);
				valveLifts.Add(item);
				item = new ValuePair(12.7, 0.5);
				valveLifts.Add(item);
				break;
			}
			case "MVG":
			{
				ValuePair item = new ValuePair(6.4, 0.25);
				valveLifts.Add(item);
				item = new ValuePair(7.9, 0.3125);
				valveLifts.Add(item);
				item = new ValuePair(9.0, 0.3543);
				valveLifts.Add(item);
				break;
			}
			case "BUBCAP":
			{
				ValuePair item = new ValuePair(76.2, 3.0);
				valveLifts.Add(item);
				item = new ValuePair(101.6, 4.0);
				valveLifts.Add(item);
				item = new ValuePair(152.4, 6.0);
				valveLifts.Add(item);
				break;
			}
			case "MMVG":
			{
				ValuePair item = new ValuePair(5.2, 0.2031);
				valveLifts.Add(item);
				item = new ValuePair(6.0, 0.2343);
				valveLifts.Add(item);
				break;
			}
			case "SIEVE":
			{
				ValuePair item = new ValuePair(3.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(4.0, 0.125);
				valveLifts.Add(item);
				item = new ValuePair(5.0, 0.1875);
				valveLifts.Add(item);
				item = new ValuePair(6.0, 0.25);
				valveLifts.Add(item);
				item = new ValuePair(8.0, 0.3125);
				valveLifts.Add(item);
				item = new ValuePair(10.0, 0.375);
				valveLifts.Add(item);
				item = new ValuePair(12.0, 0.4375);
				valveLifts.Add(item);
				item = new ValuePair(12.7, 0.5);
				valveLifts.Add(item);
				item = new ValuePair(13.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(14.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(16.0, 0.625);
				valveLifts.Add(item);
				item = new ValuePair(18.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(20.0, 0.75);
				valveLifts.Add(item);
				item = new ValuePair(22.0, 0.875);
				valveLifts.Add(item);
				item = new ValuePair(24.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(25.0, -1.0);
				valveLifts.Add(item);
				item = new ValuePair(25.4, 1.0);
				valveLifts.Add(item);
				break;
			}
			}
			switch (Strings.UCase(mSection.TrayGeometryData.TrayType.RawValue))
			{
			case "BDH":
			case "BDP":
			case "RV-1":
			case "RV-4":
			case "SNAP-IN":
			case "BUBCAP":
			case "RC-1":
			case "RC-4":
				mValveLiftGui.UserInputLocked(aLocked: true);
				break;
			default:
				mValveLiftGui.UserInputLocked(aLocked: false);
				break;
			}
		}

		private void GetShellValveLifts(List<ValuePair> valveLifts, List<ValuePair> grayedOutValveLifts)
		{
			List<double> list = ShellCalculator.AllValves.SupportedLeglengths();
			list.Sort();
			foreach (double item2 in list)
			{
				ValuePair item = new ValuePair(item2, item2 / 25.4);
				valveLifts.Add(item);
			}
			List<double> list2 = ShellCalculator.AllValves.NotSupportedLeglengthsForValvename(mSection.TrayGeometryData.TrayType.RawValue);
			foreach (double item3 in list2)
			{
				ValuePair item = new ValuePair(item3, item3 / 25.4);
				grayedOutValveLifts.Add(item);
			}
		}

		private void FillCartridgeIndexCombo()
		{
			cboCartridgeIndex.Items.Clear();
			short num = 1;
			do
			{
				cboCartridgeIndex.Items.Add(Conversions.ToString((int)num));
				checked
				{
					num = (short)unchecked(num + 1);
				}
			}
			while (num <= 38);
			mCartridgeIndexGui.ReInit();
		}

		private void FillNumberOfPassesCombo()
		{
			cboNumberOfPasses.Items.Clear();
			string rawValue = mSection.TrayGeometryData.TrayType.RawValue;
			if (Operators.CompareString(rawValue, "Baffle Tray", TextCompare: false) == 0)
			{
				cboNumberOfPasses.Items.Add(1);
				cboNumberOfPasses.Items.Add(2);
				cboNumberOfPasses.Items.Add(4);
				cboNumberOfPasses.Items.Add(6);
				cboNumberOfPasses.Items.Add(8);
				if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 3)
				{
					mSection.TrayGeometryData.NumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
				}
			}
			else if (Operators.CompareString(rawValue, "Showerdeck", TextCompare: false) == 0)
			{
				cboNumberOfPasses.Items.Add(1);
				mSection.TrayGeometryData.NumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
			}
			else if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0)
			{
				cboNumberOfPasses.Items.Add(Conversions.ToString(1));
				mSection.TrayGeometryData.NumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
			}
			else
			{
				short num = 1;
				do
				{
					cboNumberOfPasses.Items.Add(Conversions.ToString((int)num));
					checked
					{
						num = (short)unchecked(num + 1);
					}
				}
				while (num <= 4);
				if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) > 4)
				{
					mSection.TrayGeometryData.NumberOfPasses.set_RawValue(aForceThrough: false, (short)4);
				}
			}
			mNoOfPassesGui.ReInit();
		}

		private void UpdateCalculatedWindow()
		{
			if (CFormsFactory.Instance.Contains("frmCalculatedOutput"))
			{
				if (CtlTrayResult.SelectedTrayCaseIndex > mSection.trayCases.Count)
				{
					CtlTrayResult.SelectedTrayCaseIndex = mSection.trayCases.Count;
				}
				if (CtlTrayResult.SelectedTrayCaseIndex < 1)
				{
					CtlTrayResult.SelectedTrayCaseIndex = 1;
				}
				string aInfoString = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null));
				FormAccess.FormCalculatedOutput().SetData(mSection, (CTrayResultElement)NewLateBinding.LateGet(mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex], null, "ResultElement", new object[0], null, null, null), aInfoString);
			}
		}

		private Dictionary<string, string> GetDevices()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("LVG", "SVG and LVG Tray");
			dictionary.Add("BDH", "BDH and BDP Tray");
			dictionary.Add("SVG", "SVG and LVG Tray");
			dictionary.Add("MVG", "MVG and MMVG Trays");
			dictionary.Add("MMVG", "MVG and MMVG Trays");
			dictionary.Add("RV-1", "Round Valve Tray");
			dictionary.Add("RV-4", "Round Valve Tray");
			dictionary.Add("RC-1", "Round Valve Tray");
			dictionary.Add("RC-4", "Round Valve Tray");
			dictionary.Add("BDP", "BDH and BDP Tray");
			return dictionary;
		}

		private void EnableSideDCCtls(bool aEnable)
		{
			mTopWidthSideGui.Enabled(aEnable);
			mBottomWidthSideGui.Enabled(aEnable);
			mClearanceHeightSideGui.Enabled(aEnable);
			mClearanceBlankingSideGui.Enabled(aEnable);
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0 || Operators.CompareString(rawValue, "MODARC", TextCompare: false) == 0)
			{
				mClearanceLengthSideGui.Enabled(aEnabled: false);
				mOutletWeirLengthSideGui.Enabled(aEnabled: false);
			}
			else
			{
				mClearanceLengthSideGui.Enabled(aEnable);
				mOutletWeirLengthSideGui.Enabled(aEnable);
			}
			mOutletWeirHeightSideGui.Enabled(aEnable);
			mOutletWeirPickettingSideGui.Enabled(aEnable);
			mInletWeirHeightSideGui.Enabled(aEnable);
			mSpoutAreaSideGui.Enabled(aEnable);
			mRecPanDepthSideGui.Enabled(aEnable);
			mPanWidthSideGui.Enabled(aEnable);
		}

		private void EnableCenterDCCtls(bool aEnable)
		{
			mTopWidthCenterGui.Enabled(aEnable);
			mBottomWidthCenterGui.Enabled(aEnable);
			mClearanceHeightCenterGui.Enabled(aEnable);
			mClearanceBlankingCenterGui.Enabled(aEnable);
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0)
			{
				mClearanceLengthCenterGui.Enabled(aEnabled: false);
				mOutletWeirLengthCenterGui.Enabled(aEnabled: false);
			}
			else
			{
				mClearanceLengthCenterGui.Enabled(aEnable);
				mOutletWeirLengthCenterGui.Enabled(aEnable);
			}
			mOutletWeirHeightCenterGui.Enabled(aEnable);
			mOutletWeirPickettingCenterGui.Enabled(aEnable);
			mInletWeirHeightCenterGui.Enabled(aEnable);
			mSpoutAreaCenterGui.Enabled(aEnable);
			mRecPanDepthCenterGui.Enabled(aEnable);
			mPanWidthCenterGui.Enabled(aEnable);
		}

		private void EnableOffCenterDCCtls(bool aEnable)
		{
			mTopWidthOffCenterGui.Enabled(aEnable);
			mBottomWidthOffCenterGui.Enabled(aEnable);
			mClearanceHeightOffCenterGui.Enabled(aEnable);
			mClearanceBlankingOffCenterInboardGui.Enabled(aEnable);
			mClearanceBlankingOffCenterOutboardGui.Enabled(aEnable);
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0)
			{
				mClearanceLengthOffCenterInboardGui.Enabled(aEnabled: false);
				mClearanceLengthOffCenterOutboardGui.Enabled(aEnabled: false);
				mOutletWeirLengthOffCenterInboardGui.Enabled(aEnabled: false);
				mOutletWeirLengthOffCenterOutboardGui.Enabled(aEnabled: false);
			}
			else
			{
				mClearanceLengthOffCenterInboardGui.Enabled(aEnable);
				mClearanceLengthOffCenterOutboardGui.Enabled(aEnable);
				mOutletWeirLengthOffCenterInboardGui.Enabled(aEnable);
				mOutletWeirLengthOffCenterOutboardGui.Enabled(aEnable);
			}
			mOutletWeirHeightOffCenterGui.Enabled(aEnable);
			mOutletWeirPickettingOffCenterInboardGui.Enabled(aEnable);
			mOutletWeirPickettingOffCenterOutboardGui.Enabled(aEnable);
			mInletWeirHeightOffCenterGui.Enabled(aEnable);
			mSpoutAreaOffCenterGui.Enabled(aEnable);
			mRecPanDepthOffCenterGui.Enabled(aEnable);
			mPanWidthOffCenterGui.Enabled(aEnable);
		}

		private void SelectClosestValue(ComboBox aComboBox, double aValue)
		{
			string text = string.Empty;
			double num = Limit.BIGGEST_DOUBLE_VALUE;
			checked
			{
				if ((aComboBox != null) & (aComboBox.Items.Count > 0))
				{
					short num2 = (short)(aComboBox.Items.Count - 1);
					for (short num3 = 0; num3 <= num2; num3 = (short)unchecked(num3 + 1))
					{
						double num4 = Math.Abs(Conversions.ToDouble(Support.GetItemString(aComboBox, num3)) - aValue);
						if (num4 < num)
						{
							num = num4;
							text = Support.GetItemString(aComboBox, num3);
						}
					}
				}
				aComboBox.Text = text;
			}
		}

		private void SetCartridgeMinMaxLabelText()
		{
			if (Conversion.Val(cboCartridgeIndex.Text) > 0.0)
			{
				CTrayCartridge cTrayCartridge = mCartridges[checked((int)Math.Round(Conversion.Val(cboCartridgeIndex.Text)))];
				CTrayCartridge cTrayCartridge2 = cTrayCartridge;
				lblPkgMaxValue.Text = cTrayCartridge2.DiameterMax.Label + " " + cTrayCartridge2.DiameterMax.ValueAsString;
				lblPkgMinValue.Text = cTrayCartridge2.DiameterMin.Label + " " + cTrayCartridge2.DiameterMin.ValueAsString;
				cTrayCartridge2 = null;
			}
		}

		private void PositionControlElements()
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)mSection.GeometryData;
			SuspendLayout();
			long num;
			if (cTrayGeometry.IsBaffleTrayDesign)
			{
				num = GetControlElementsBitMaskForBaffleTrays(cTrayGeometry);
				FillBaffleHoleDiamCombo();
			}
			else
			{
				num = GetControlElementsBitMaskForDcTrays(cTrayGeometry);
			}
			if ((num & 0x40000) == 0)
			{
				cTrayGeometry.FlowEnhancers.PushValveType.RawValue = "NONE";
				UpdatePushValvesDisplay();
			}
			bool flag = false;
			int num2 = 0;
			fraTrayInputArea.SuspendLayout();
			short num3 = partialPanels.UBound();
			checked
			{
				for (short num4 = 0; num4 <= num3; num4 = (short)unchecked(num4 + 1))
				{
					switch (num4)
					{
					case 8:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
					case 28:
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					if (!flag && (num & (long)Math.Round(Math.Pow(2.0, num4))) != 0)
					{
						partialPanels[num4].Visible = true;
						partialPanels[num4].Top = num2;
						partialPanels[num4].Left = 0;
						partialPanels[num4].TabIndex = num4;
						num2 += partialPanels[num4].Height;
					}
					else
					{
						partialPanels[num4].Visible = false;
					}
				}
				fraTrayInputArea.ResumeLayout();
				HandleButtons(cTrayGeometry);
				AdjustSize(num2);
				ResumeLayout();
			}
		}

		private long GetControlElementsBitMaskForBaffleTrays(CTrayGeometry aGeometry)
		{
			string rawValue = aGeometry.TrayType.RawValue;
			long num = 536870917L;
			checked
			{
				switch (rawValue)
				{
				case "Baffle Tray":
				case "Showerdeck":
					num += 33554432;
					AdaptGuiDetailsByTraytype(aGeometry);
					num += 2;
					if (aGeometry.IsShowerTray)
					{
						num += 16777216;
						num += 67108864;
						num += 134217728;
					}
					num += 268435456;
					if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) == 1)
					{
						fraBaffleCurtainArea.Height = lblCurtainAreaEvenValue.Bottom;
					}
					else
					{
						fraBaffleCurtainArea.Height = lblCurtainAreaOddValue.Bottom;
					}
					break;
				case "Dualflow":
					num += 8388608;
					num += 16777216;
					num += 134217728;
					break;
				case "DiDo Tray":
					num += 33554432;
					AdaptGuiDetailsByTraytype(aGeometry);
					num += 268435456;
					fraBaffleCurtainArea.Height = lblCurtainAreaOddValue.Bottom;
					break;
				}
				return num;
			}
		}

		private void AdaptGuiDetailsByTraytype(CTrayGeometry aGeometry)
		{
			if (!aGeometry.IsBaffleTrayDesign)
			{
				return;
			}
			if (Operators.CompareString(aGeometry.TrayType.RawValue, "DiDo Tray", TextCompare: false) == 0)
			{
				pnlBaffleGeometryOffsets.Visible = false;
				pnlBaffleGeometryWidths.Height = txtBaffleWidthB.Bottom;
				pnlBaffleGeometryOpenArea.Height = lblOpenAreaOddValue.Bottom;
				UpdateBaffleTrayLabels("Disk diameter [...]:", "Donut width [...]:", "Open area even [...]:", "Curtain area even [...]");
			}
			else
			{
				switch (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
					pnlBaffleGeometryOffsets.Visible = false;
					pnlBaffleGeometryWidths.Height = txtBaffleWidthA.Bottom;
					pnlBaffleGeometryOpenArea.Height = lblOpenAreaEvenValue.Bottom;
					UpdateBaffleTrayLabels("Baffle width [...]:", "Baffle width B [...]:", "Open area [...]:", "Curtain area [...]");
					break;
				case 2:
					pnlBaffleGeometryOffsets.Visible = false;
					pnlBaffleGeometryWidths.Height = txtBaffleWidthB.Bottom;
					pnlBaffleGeometryOpenArea.Height = lblOpenAreaOddValue.Bottom;
					UpdateBaffleTrayLabels("Baffle width A [...]:", "Baffle width B [...]:", "Open area even [...]:", "Curtain area even [...]");
					break;
				case 4:
					pnlBaffleGeometryOffsets.Visible = true;
					pnlBaffleGeometryOffsets.Height = txtOffsetF.Bottom;
					pnlBaffleGeometryWidths.Height = txtBaffleWidthC.Bottom;
					pnlBaffleGeometryOpenArea.Height = lblOpenAreaOddValue.Bottom;
					UpdateBaffleTrayLabels("Baffle width A [...]:", "Baffle width B [...]:", "Open area even [...]:", "Curtain area even [...]");
					break;
				case 6:
					pnlBaffleGeometryOffsets.Visible = true;
					pnlBaffleGeometryOffsets.Height = txtOffsetG.Bottom;
					pnlBaffleGeometryWidths.Height = txtBaffleWidthD.Bottom;
					pnlBaffleGeometryOpenArea.Height = lblOpenAreaOddValue.Bottom;
					UpdateBaffleTrayLabels("Baffle width A [...]:", "Baffle width B [...]:", "Open area even [...]:", "Curtain area even [...]");
					break;
				case 8:
					pnlBaffleGeometryOffsets.Visible = true;
					pnlBaffleGeometryOffsets.Height = txtOffsetH.Bottom;
					pnlBaffleGeometryWidths.Height = txtBaffleWidthE.Bottom;
					pnlBaffleGeometryOpenArea.Height = lblOpenAreaOddValue.Bottom;
					UpdateBaffleTrayLabels("Baffle width A [...]:", "Baffle width B [...]:", "Open area even [...]:", "Curtain area even [...]");
					break;
				}
			}
			fraBaffleGeometry.Height = pnlBaffleGeometryOpenArea.Bottom;
		}

		private void UpdateBaffleTrayLabels(string aLabelWidthA, string aLabelWidthB, string aLabelOpenAreaEven, string aLabelCurtainAreaEven)
		{
			lblBaffleWidthA.Text = aLabelWidthA;
			mBaffleWidthAGui.UpdateUnitTypeLabel();
			lblBaffleWidthB.Text = aLabelWidthB;
			mBaffleWidthBGui.UpdateUnitTypeLabel();
			lblOpenAreaEven.Text = aLabelOpenAreaEven;
			mBaffleOpenAreaEvenGui.UpdateUnitTypeLabel();
			lblCurtainAreaEven.Text = aLabelCurtainAreaEven;
			mBaffleCurtainAreaEvenGui.UpdateUnitTypeLabel();
		}

		private void UpdatePushValvesDisplay()
		{
			bool flag = Operators.CompareString(mSection.TrayGeometryData.FlowEnhancers.PushValveType.RawValue, "NONE", TextCompare: false) != 0;
			if (chkPushValves.Checked != flag)
			{
				chkPushValves.Checked = flag;
			}
			cmdPushValvesDesign.Enabled = flag;
			lblPushValvesInfo.Text = mSection.TrayGeometryData.FlowEnhancers.PushValveType.RawValue;
			if (flag)
			{
				Label label = lblPushValvesInfo;
				label.Text = label.Text + "; Lift: " + mSection.TrayGeometryData.FlowEnhancers.PushValveLift.ValueAsString + mSection.TrayGeometryData.FlowEnhancers.PushValveLift.Label;
			}
		}

		private long GetControlElementsBitMaskForDcTrays(CTrayGeometry aGeometry)
		{
			string rawValue = aGeometry.DowncomerType.RawValue;
			string left = rawValue;
			long num;
			if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0 || Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
			{
				num = 173L;
				string left2 = rawValue;
				if (Operators.CompareString(left2, "CS HIFI", TextCompare: false) == 0)
				{
					num |= 0x680000;
				}
				else
				{
					if (Operators.CompareString(left2, "CS NORMAL", TextCompare: false) != 0)
					{
						throw new ApplicationException("In PositionControlElements, a not supported SHELL Type was used.");
					}
					num |= 0x580000;
				}
			}
			else
			{
				num = 1263L;
				if (Operators.CompareString(rawValue, "CARTRIDGE", TextCompare: false) == 0)
				{
					num |= 0x200;
					num &= 0x37EFF;
				}
				string left3 = rawValue;
				if (Operators.CompareString(left3, "TRUNCATED", TextCompare: false) != 0 && Operators.CompareString(left3, "CARTRIDGE", TextCompare: false) != 0)
				{
					num |= 0x1000;
				}
				string left4 = rawValue;
				if (Operators.CompareString(left4, "TRUNCATED", TextCompare: false) != 0)
				{
					num |= 0x800;
				}
				string left5 = rawValue;
				if (Operators.CompareString(left5, "TRUNCATED", TextCompare: false) != 0 && Operators.CompareString(left5, "CARTRIDGE", TextCompare: false) != 0)
				{
					num |= 0x2000;
					switch (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false))
					{
					case 1:
						chkRadiusTipsCenter.Enabled = false;
						chkRadiusTipsOffCenter.Enabled = false;
						break;
					case 2:
						chkRadiusTipsCenter.Enabled = true;
						chkRadiusTipsOffCenter.Enabled = false;
						break;
					case 3:
						chkRadiusTipsCenter.Enabled = false;
						chkRadiusTipsOffCenter.Enabled = true;
						break;
					case 4:
						chkRadiusTipsCenter.Enabled = true;
						chkRadiusTipsOffCenter.Enabled = true;
						break;
					}
				}
				if (Operators.CompareString(rawValue, "TRUNCATED", TextCompare: false) == 0)
				{
					num |= 0x4000;
				}
				if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 2)
				{
					num |= 0x10000;
				}
				string left6 = rawValue;
				if (Operators.CompareString(left6, "CARTRIDGE", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left6, "TRUNCATED", TextCompare: false) == 0)
					{
						num |= 0x20000;
						chkVaporTunnel.Visible = false;
						chkBaffleBar.Visible = true;
					}
					else if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 2)
					{
						num |= 0x20000;
						chkVaporTunnel.Visible = true;
						chkBaffleBar.Visible = false;
					}
				}
				if (Operators.CompareString(rawValue, "CARTRIDGE", TextCompare: false) != 0)
				{
					num |= 0x40000;
				}
				if ((aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 1) & (Operators.CompareString(rawValue, "CARTRIDGE", TextCompare: false) != 0))
				{
					num |= 0x8000;
					switch (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false))
					{
					case 1:
						chkAntijumpBaffleCenter.Enabled = false;
						chkAntiJumpBaffleOffCenter.Enabled = false;
						break;
					case 2:
						chkAntijumpBaffleCenter.Enabled = true;
						chkAntiJumpBaffleOffCenter.Enabled = false;
						break;
					case 3:
						chkAntijumpBaffleCenter.Enabled = false;
						chkAntiJumpBaffleOffCenter.Enabled = true;
						break;
					case 4:
						chkAntijumpBaffleCenter.Enabled = true;
						chkAntiJumpBaffleOffCenter.Enabled = true;
						break;
					}
				}
			}
			switch (aGeometry.TrayType.RawValue)
			{
			case "BDH":
			case "BDP":
			case "RV-1":
			case "RV-4":
			case "SNAP-IN":
			case "RC-1":
			case "RC-4":
				num |= 0x10;
				break;
			}
			return num;
		}

		private void AdjustSize(int aBottomOfLowestFrame)
		{
			checked
			{
				fraParameterSelection.Height = aBottomOfLowestFrame + fraCOmmonDataArea.Height + 6;
				int num = 815;
				fraCalculatedOutput.Height = 450;
				int num2 = (int)Math.Round(mdlSupport.Max(pnlTop.Height + fraParameterSelection.Height, pnlTop.Height + fraCalculatedOutput.Height + cmdGeometryOptimize.Height) + 12.0);
				Size size2 = (ClientSize = new Size(num, num2));
			}
		}

		private void HandleButtons(CTrayGeometry aGeometry)
		{
			cmdValveDesign.Visible = false;
			string rawValue = aGeometry.WeirType.RawValue;
			if (Operators.CompareString(rawValue, "Swept Back", TextCompare: false) == 0)
			{
				cmdSweptBackDesign.Visible = true;
			}
			else
			{
				cmdSweptBackDesign.Visible = false;
			}
			if (aGeometry.IsBaffleTrayDesign)
			{
				cmdInitialDesign.Enabled = false;
				cmdGeometryOptimize.Enabled = false;
				cmdPerformanceDiagram.Enabled = false;
				cmdCalcDetails.Enabled = false;
				return;
			}
			cmdCalcDetails.Enabled = true;
			switch (aGeometry.DowncomerType.RawValue)
			{
			case "MODARC":
			case "CUSTOM":
			{
				cmdInitialDesign.Enabled = false;
				cmdGeometryOptimize.Enabled = false;
				cmdPerformanceDiagram.Enabled = true;
				bool flag = true;
				break;
			}
			case "CS HIFI":
			case "CS NORMAL":
			{
				cmdInitialDesign.Enabled = true;
				cmdGeometryOptimize.Enabled = false;
				cmdPerformanceDiagram.Enabled = false;
				bool flag = false;
				break;
			}
			case "CARTRIDGE":
			case "TRUNCATED":
			{
				cmdInitialDesign.Enabled = false;
				cmdGeometryOptimize.Enabled = true;
				cmdPerformanceDiagram.Enabled = true;
				bool flag = false;
				break;
			}
			default:
			{
				cmdInitialDesign.Enabled = true;
				cmdGeometryOptimize.Enabled = true;
				cmdPerformanceDiagram.Enabled = true;
				bool flag = false;
				break;
			}
			}
			cmdDcCustomDesign.Visible = false;
		}

		private void UpdateDetailedThicknessLabel()
		{
			string text = Conversions.ToString(Interaction.IIf(mUnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "#0.0", "#0.000"));
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			lblValveThicknessDetailed.Text = string.Format("V-Thickness {0}: hvy {1}; lgt {2}; ratio hvy [%]: {3}", trayGeometryData.ValveThickness.Label, trayGeometryData.ValveThickness.get_UnifiedValue(aForceThrough: false).ToString(text), trayGeometryData.ValveThicknessLightValves.get_UnifiedValue(aForceThrough: false).ToString(text), trayGeometryData.ValveRatioHeavyValves.US.ToString("#0.0"));
			trayGeometryData = null;
		}

		private void SetDowncomerValuesEnabled()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				EnableSideDCCtls(aEnable: true);
				EnableCenterDCCtls(aEnable: false);
				EnableOffCenterDCCtls(aEnable: false);
				break;
			case 2:
				EnableSideDCCtls(aEnable: true);
				EnableCenterDCCtls(aEnable: true);
				EnableOffCenterDCCtls(aEnable: false);
				break;
			case 3:
				EnableSideDCCtls(aEnable: true);
				EnableCenterDCCtls(aEnable: false);
				EnableOffCenterDCCtls(aEnable: true);
				break;
			case 4:
				EnableSideDCCtls(aEnable: true);
				EnableCenterDCCtls(aEnable: true);
				EnableOffCenterDCCtls(aEnable: true);
				break;
			}
			EnableTopBottomWidth(Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) != 0);
		}

		private void EnableTopBottomWidth(bool aEnable)
		{
			switch (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
			case 2:
			case 3:
			case 4:
				mTopWidthSideGui.Locked(!aEnable);
				mBottomWidthSideGui.Locked(!aEnable);
				break;
			}
		}

		private void SetValveLiftDefaultValuesPerValveType()
		{
			checked
			{
				switch (cboTrayType.Text)
				{
				case "MVG":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.3543);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.3543, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "MVGT":
				case "FIXED":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.3125);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.3125, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "RV-1":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.4375);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.4375, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "RV-4":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5625);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5625, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "RC-1":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "RC-4":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "SNAP-IN":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.4724);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.4724, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "SVG":
				case "LVG":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "MMVG":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.2343);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.2343, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "BDH":
				case "BDP":
				case "FLOAT":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "SIEVE":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 0.5, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				case "BUBCAP":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, 3.0);
					}
					else
					{
						mSection.TrayGeometryData.ValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion(cboTrayType.Text, 3.0, (short)mdlSulcolGlobals.UnitTypeModel.unitType));
					}
					break;
				}
				switch (cboTrayType.Text)
				{
				case "BDP":
				case "BDH":
				case "FLOAT":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						txtValveThickness.Text = Conversions.ToString(0.0747);
					}
					else
					{
						txtValveThickness.Text = Conversions.ToString(2.0);
					}
					break;
				case "RV-1":
				case "RV-4":
				case "RC-1":
				case "RC-4":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						txtValveThickness.Text = Conversions.ToString(0.059);
					}
					else
					{
						txtValveThickness.Text = Conversions.ToString(1.4986);
					}
					break;
				case "SNAP-IN":
					if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
					{
						txtValveThickness.Text = Conversions.ToString(0.0787402);
					}
					else
					{
						txtValveThickness.Text = Conversions.ToString(2.0);
					}
					break;
				}
				if (mdlSupport.IsReallyNumeric(txtValveThickness.Text))
				{
					mSection.TrayGeometryData.ValveThickness.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(txtValveThickness.Text));
				}
				else
				{
					mSection.TrayGeometryData.ValveThickness.set_UnifiedValue(aForceThrough: false, -1.0);
				}
				mValveLiftGui.ReInit();
			}
		}

		private void SetRecommendedDowncomerType()
		{
			if (mSection.TrayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false) <= 0)
			{
				if (mSection.TrayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) < 31.0)
				{
					mSection.TrayGeometryData.DowncomerType.RawValue = "CARTRIDGE";
				}
				SetRecommendedCartridgeIndex();
				FillNumberOfPassesCombo();
				PositionControlElements();
				SetDowncomerValuesEnabled();
			}
			else if ((mSection.TrayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) > 31.0) & (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0))
			{
				mSection.TrayGeometryData.DowncomerType.RawValue = "STANDARD";
				FillNumberOfPassesCombo();
				PositionControlElements();
			}
		}

		private bool SetRecommendedCartridgeIndex()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			trayGeometryData.CartridgeIndex.set_RawValue(aForceThrough: false, mCartridges.FindIndex(trayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US)));
			bool result = trayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false) != -1;
			trayGeometryData = null;
			return result;
		}

		private void SetLabelTexts()
		{
			string left = cboTrayType.Text;
			if (Operators.CompareString(left, "SIEVE", TextCompare: false) == 0)
			{
				mValveLiftGui.ChangeUnitTypeLabelText("Hole Diam [...]:");
				mValveLiftGui.ChangeToolTipText("Hole Diam");
				mValveDensityGui.ChangeUnitTypeLabelText("Hole Density [...]:");
				mValveDensityGui.ChangeToolTipText("Hole Density");
			}
			else if (Operators.CompareString(left, "BUBCAP", TextCompare: false) == 0)
			{
				mValveLiftGui.ChangeUnitTypeLabelText("Cap. Size [...]:");
				mValveLiftGui.ChangeToolTipText("Cap. Size");
				mValveDensityGui.ChangeUnitTypeLabelText("Cap Density [...]:");
				mValveDensityGui.ChangeToolTipText("Cap Density");
			}
			else
			{
				mValveLiftGui.ChangeUnitTypeLabelText("Valve Lift [...]:");
				mValveLiftGui.ChangeToolTipText("Valve Lift");
				mValveDensityGui.ChangeUnitTypeLabelText("Valve Density [...]:");
				mValveDensityGui.ChangeToolTipText("Valve Density");
			}
		}

		private void cboCartridgeIndex_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mIgnoreEvents)
			{
				SetCartridgeMinMaxLabelText();
				mSection.TrayGeometryData.CartridgeIndex.set_RawValue(aForceThrough: false, checked((short)Math.Round(Conversion.Val(cboCartridgeIndex.Text))));
				DoCalculation();
			}
		}

		private void cmdGeomeryOptimize_Click(object eventSender, EventArgs eventArgs)
		{
			mOptimizeDCSize = new frmOptimizeDCSize(mSection, (CTrayCase)mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex]);
			mOptimizeDCSize.Show();
			mOptimizeDCSize.BringToFront();
		}

		private void cmdGeometryPopup_Click(object eventSender, EventArgs eventArgs)
		{
			ContextMenuStrip contextMenuStrip = mnuGeometryPopup;
			Button control = cmdGeometryPopup;
			Point position = new Point(cmdGeometryPopup.Width, 0);
			contextMenuStrip.Show(control, position);
		}

		private void cmdInitialDesign_Click(object eventSender, EventArgs eventArgs)
		{
			MsgBoxResult msgBoxResult = Interaction.MsgBox("During initial design some of your input values will be overwritten.\r\nIf there are problems during Initial design, inconsistent data is possible.\r\nTherefore it is recommended to save the project first.\r\n\r\nDo you want to continue and execute initial design?", MsgBoxStyle.YesNo, "Initial design");
			if (msgBoxResult != MsgBoxResult.Yes)
			{
				return;
			}
			try
			{
				Cursor = Cursors.WaitCursor;
				SuspendLayout();
				mErrorHandler.Clear();
				mSection.TrayGeometryData.FractionalPerforationAsInput.RawValue = true;
				mSection.TrayGeometryData.HasVaporTunnel.RawValue = false;
				string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
				if (Operators.CompareString(rawValue, "CS HIFI", TextCompare: false) == 0 || Operators.CompareString(rawValue, "CS NORMAL", TextCompare: false) == 0)
				{
					mSection.TrayGeometryData.CalmingSection.CalculateInitialDesign(aKeepDiameter: false);
				}
				else
				{
					try
					{
						CSection aSection = mSection;
						CTrayCase aTrayCase = (CTrayCase)mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex];
						mdlCoreCorrelations.First_Pass(aSection, ref aTrayCase);
						CSection aSection2 = mSection;
						aTrayCase = (CTrayCase)mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex];
						mdlCoreCorrelations.First_Pass(aSection2, ref aTrayCase);
						SetDowncomerValuesEnabled();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						SetInitialDesignButtomEnabled();
						Interaction.MsgBox("The diameter or then flow values are too small (smaller than 32 in) -> Initial design culd not be completed.\r\nThe data may be inconsistent.\r\n[Error " + Conversions.ToString(Information.Err().Number) + ": " + Information.Err().Description + "]", MsgBoxStyle.Exclamation, "Initial design is not possible.");
						ProjectData.ClearProjectError();
					}
				}
				DoCalculation(aKeepLayoutSuspended: true);
				PositionControlElements();
			}
			finally
			{
				ResumeLayout();
				Cursor = Cursors.Default;
			}
		}

		private void cmdPerformanceDiagram_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormPerformance().Init(mSection, (CTrayCase)mSection.trayCases[CtlTrayResult.SelectedTrayCaseIndex]);
			FormAccess.FormPerformance().Show();
			FormAccess.FormPerformance().BringToFront();
		}

		private void lstWarnings_MouseMove(object eventSender, MouseEventArgs eventArgs)
		{
			ToolTip1.SetToolTip(lstWarnings, mdlSulcolGlobals.GetListItemText(lstWarnings, eventArgs.Y));
		}

		private void mDowncomerTypeGui_Click()
		{
			FillNumberOfPassesCombo();
			PositionControlElements();
			SetDowncomerValuesEnabled();
			DoCalculation();
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0)
			{
				EditCustomDcData();
			}
			else if (Operators.CompareString(rawValue, "MODARC", TextCompare: false) == 0)
			{
				EditModarcDcData();
			}
		}

		private void mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode aNewMode)
		{
			string text = FillMaterialTypeCombo();
			switch (mMaterialProvider.Mode)
			{
			case CMaterialProvider.eMaterialMode.DIN:
			case CMaterialProvider.eMaterialMode.UNDEF:
				optMaterial_AISI.Checked = false;
				optMaterial_DIN.Checked = true;
				break;
			case CMaterialProvider.eMaterialMode.AISI:
				optMaterial_AISI.Checked = true;
				optMaterial_DIN.Checked = false;
				break;
			}
			cboMaterial.Text = text;
		}

		private void mNoOfPassesGui_Click()
		{
			PositionControlElements();
			SetDowncomerValuesEnabled();
			SetHasVaporTunnel();
			DoCalculation();
		}

		private void SetHasVaporTunnel()
		{
			switch (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
			case 2:
				mSection.TrayGeometryData.HasVaporTunnel.RawValue = false;
				break;
			}
		}

		public void mnuGeometryPopupNew_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.gProject.SectionController.SetNewGeometryData(mSection);
			FillGeometryCombo();
			DoCalculation();
		}

		public void mnuGeometryPopupRename_Click(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text = default(string);
			int num2 = default(int);
			int num3 = default(int);
			string text2 = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						text = cboGeomName.Text;
						goto IL_000f;
					case 274:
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
									goto IL_000f;
								case 3:
									goto IL_002c;
								case 4:
									goto IL_0049;
								case 5:
									goto IL_005d;
								case 6:
									goto end_IL_0000_2;
								case 9:
									num = 9;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",frmPackingGeomDetails.mnuGeometryPopupRename_Click", Information.Err().Description);
									goto case 10;
								case 10:
									num = 10;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 7:
								case 8:
								case 11:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_005d:
						num = 5;
						FillGeometryCombo();
						break;
						IL_000f:
						num = 2;
						text2 = Strings.Left(Interaction.InputBox("Please enter a new geometry name", "Change geometry name", text), 20);
						goto IL_002c;
						IL_002c:
						num = 3;
						if (!((Strings.StrComp(text, text2, CompareMethod.Text) != 0) & (Strings.Len(text2) > 0)))
						{
							goto end_IL_0000_3;
						}
						goto IL_0049;
						IL_0049:
						num = 4;
						mSection.GeometryData.GeometryName = text2;
						goto IL_005d;
						end_IL_0000_2:
						break;
					}
					num = 6;
					FormAccess.FormColConfigurator().RefreshAll(refreshControls: true, null, mSection.GeometryData);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 274;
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

		private void mOptimizeDCSize_DCSizeOptimized(CSection aSection)
		{
			FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, null, aSection);
			DoCalculation();
		}

		private void AfterEvent_CalculationRequired()
		{
			CalculateAfterEvent(null, EventArgs.Empty);
		}

		private void mSpoutAreaDesignForm_LockSpoutAreaFields()
		{
			SetSpoutFieldsCalculated();
		}

		private void SetSpoutFieldsCalculated()
		{
			mSpoutAreaSideGui.SetValueCalculated();
			mSpoutAreaCenterGui.SetValueCalculated();
			mSpoutAreaOffCenterGui.SetValueCalculated();
		}

		private void optMaterial_AISI_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				mMaterialProvider.Mode = CMaterialProvider.eMaterialMode.AISI;
			}
		}

		private void optMaterial_DIN_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				mMaterialProvider.Mode = CMaterialProvider.eMaterialMode.DIN;
			}
		}

		private void cmdPkgDetailWindow_Click(object eventSender, EventArgs eventArgs)
		{
			if (mCartridgeDetails != null)
			{
				mCartridgeDetails.ActualIndexChanged -= mCartridgeDetails_ActualIndexChanged;
			}
			mCartridgeDetails = new frmCartridgeDetails();
			mCartridgeDetails.ActualIndexChanged += mCartridgeDetails_ActualIndexChanged;
			mCartridgeDetails.Cartridges = mCartridges;
			mCartridgeDetails.ActualIndex = mSection.TrayGeometryData.CartridgeIndex.get_RawValue(aForceThrough: false);
			mCartridgeDetails.Show();
			mCartridgeDetails.BringToFront();
		}

		private void cboTrayType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mIgnoreEvents)
			{
				CalculateAfterEvent(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
			}
		}

		private void mTrayTypeGui_Click()
		{
			mSection.TrayGeometryData.FractionalPerforationAsInput.RawValue = true;
			SetLabelTexts();
			FillNumberOfPassesCombo();
			FillValveLiftCombo();
			PositionControlElements();
			SetValveLiftDefaultValuesPerValveType();
		}

		private void cmdCalcDetails_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormCalculatedOutput().WindowState = FormWindowState.Normal;
			if (!FormAccess.FormCalculatedOutput().Visible)
			{
				FormAccess.FormCalculatedOutput().Show();
				UpdateCalculatedWindow();
			}
			else
			{
				UpdateCalculatedWindow();
			}
			FormAccess.FormCalculatedOutput().BringToFront();
		}

		private void cmdValveType_Click(object eventSender, EventArgs eventArgs)
		{
			string aTopicTitle = mDeviceTypeDictionary[cboTrayType.Text];
			mdlSulcolGlobals.ShowHelp(aTopicTitle);
		}

		private void mCartridgeDetails_ActualIndexChanged(short newIndex)
		{
			cboCartridgeIndex.SelectedIndex = checked(newIndex - 1);
		}

		private void mSweptBackWeirForm_Changed()
		{
			RefreshResults();
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			if (IsInitialized())
			{
				FillValveLiftCombo();
				RefreshResults();
			}
		}

		private void cboGeomName_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing || mIgnoreEvents || _0024STATIC_0024cboGeomName_SelectedIndexChanged_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024cboGeomName_SelectedIndexChanged_002420211C123D_0024inSub = true;
			try
			{
				if (!mdlSulcolGlobals.gProject.SectionController.SetGeometryData(mSection, Support.GetItemString(cboGeomName, cboGeomName.SelectedIndex)))
				{
					Interaction.MsgBox("Can not set geometry data.");
				}
				InitComponents();
				SetDowncomerValuesEnabled();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, null, mSection.GeometryData);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",frmTrayGeomDetails.cboGeomName_SelectedIndexChanged", Information.Err().Description);
				ProjectData.ClearProjectError();
			}
			finally
			{
				_0024STATIC_0024cboGeomName_SelectedIndexChanged_002420211C123D_0024inSub = false;
			}
		}

		private void txtDiameter_Leave(object eventSender, EventArgs eventArgs)
		{
			mErrorHandler.ResetError(txtDiameter);
			mDiameterGui.TakeValue();
			FillDowncomerCombo();
			SetRecommendedDowncomerType();
			SetInitialDesignButtomEnabled();
			DoCalculation();
		}

		private void SetInitialDesignButtomEnabled()
		{
			if (mSection.TrayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US) < 32.0)
			{
				cmdInitialDesign.Enabled = false;
			}
			else
			{
				cmdInitialDesign.Enabled = true;
			}
		}

		private void txtNumberOfPerforations_Leave(object eventSender, EventArgs eventArgs)
		{
			mOpeningsGui.TakeValue();
			DoCalculation();
		}

		private void txtOpenArea_Leave(object eventSender, EventArgs eventArgs)
		{
			mOpenAreaGui.TakeValue();
			DoCalculation();
		}

		private void txtOffCenterDistanceTop_Leave(object eventSender, EventArgs eventArgs)
		{
			SynchronizeCLDistance();
			DoCalculation();
		}

		private void CalculateAfterEvent(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void InitInternalControls()
		{
			if (mSection.SectionNumber == 1)
			{
				distributorControl.Init(mSection);
			}
			else
			{
				distributorControl.Visible = false;
			}
			collectorControl.Init(mSection);
			streamsControl.Init(mSection);
			Dictionary<string, object> internals = mSection.SectionInternals.Internals;
			if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "NONE", TextCompare: false))))
			{
				InitInternals();
				mdlInternalsCalc.CalculateInternals(mSection);
				distributorControl.ReInit();
				collectorControl.ReInit();
			}
			mdlInternalsCalc.CalculateInternals(mSection);
		}

		private void InitInternals()
		{
			CInternalVars cInternalVars = new CInternalVars();
			cInternalVars.Init(mSection);
			if (mSection.SectionNumber == 1)
			{
				distributorControl.MakeRecommendation(cInternalVars);
			}
			streamsControl.MakeRecommendation(cInternalVars);
			cInternalVars.WriteBack();
		}

		private void EnableCLDistance()
		{
			txtOffCenterDistanceBtm.ReadOnly = IsLinked;
			txtOffCenterDistanceBtm.TabStop = !IsLinked;
			if (IsLinked)
			{
				txtOffCenterDistanceBtm.BackColor = SystemColors.GrayText;
			}
			else
			{
				txtOffCenterDistanceBtm.BackColor = SystemColors.Window;
			}
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
			base.Show();
		}

		private void SynchronizeCLDistance()
		{
			if (IsInitialized() && mSection.TrayGeometryData != null && IsLinked && mCLDistanceToTowerWallTopGui != null)
			{
				CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
				mCLDistanceToTowerWallTopGui.TakeValue();
				trayGeometryData.OffCenterDistanceBtm.set_RawValue(mdlSulcolGlobals.UnitType.US, trayGeometryData.OffCenterDistanceTop.get_RawValue(mdlSulcolGlobals.UnitType.US));
				mCLDistanceToTowerWallBtmGui.ForceGuiElementChange();
				trayGeometryData = null;
			}
		}

		private void mNoNts_Changed(object aSender, EventArgs aArgs)
		{
			HandleNtsVisibility();
		}

		private void cmdDcCustomDesign_Click(object sender, EventArgs e)
		{
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0)
			{
				EditCustomDcData();
			}
			else if (Operators.CompareString(rawValue, "MODARC", TextCompare: false) == 0)
			{
				EditModarcDcData();
			}
		}

		private void cmdSideDcWeirType_Click(object sender, EventArgs e)
		{
			mWeirTypeGui_Click();
		}

		private void cmdZBarDesign_Click(object eventSender, EventArgs eventArgs)
		{
			EditZBar();
		}

		private void mWeirTypeGui_Click()
		{
			HandleButtons(mSection.TrayGeometryData);
			if (Operators.CompareString(cboWeirType.Text, "Swept Back", TextCompare: false) == 0)
			{
				DoCalculation();
				mSweptBackWeirForm = FormAccess.FormSwept();
				mSweptBackWeirForm.section = mSection;
				mSweptBackWeirForm.StartPosition = FormStartPosition.Manual;
				frmSwept obj = mSweptBackWeirForm;
				frmMain obj2 = FormAccess.FormMain();
				Button button = cmdSweptBackDesign;
				Point p = new Point(cmdSweptBackDesign.Width, checked((int)Math.Round((double)(cmdSweptBackDesign.Height - mSweptBackWeirForm.Height) / 2.0)));
				obj.Location = obj2.PointToClient(button.PointToScreen(p));
				mSweptBackWeirForm.Show();
				mSweptBackWeirForm.BringToFront();
			}
		}

		private void EditSpoutArea()
		{
			mSpoutAreaDesignForm = new frmSpoutAreaDesign();
			mSpoutAreaDesignForm.section = mSection;
			mSpoutAreaDesignForm.StartPosition = FormStartPosition.Manual;
			frmSpoutAreaDesign obj = mSpoutAreaDesignForm;
			frmMain obj2 = FormAccess.FormMain();
			Button button = cmdSpoutAreaDesign;
			Point p = new Point(cmdSpoutAreaDesign.Width, checked((int)Math.Round((double)(cmdSpoutAreaDesign.Height - mSpoutAreaDesignForm.Height) / 2.0)));
			obj.Location = obj2.PointToClient(button.PointToScreen(p));
			mSpoutAreaDesignForm.Show();
			mSpoutAreaDesignForm.BringToFront();
		}

		private void EditModarcDcData()
		{
			if (_0024STATIC_0024EditModarcDcData_00242001_0024inSub)
			{
				return;
			}
			_0024STATIC_0024EditModarcDcData_00242001_0024inSub = true;
			try
			{
				CBoolValue cBoolValue = new CBoolValue();
				CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
				CModarcData cModarcData = new CModarcData();
				cModarcData.TrayGeometry = trayGeometryData;
				trayGeometryData.CalculateCenterOffCenterDcStandardIntoMissingInputVariables();
				cModarcData.GetValuesFromModarcData(trayGeometryData.ModarcData);
				dlgModarcDesign dlgModarcDesign2 = new dlgModarcDesign(cModarcData, cBoolValue);
				Control control = cmdDcCustomDesign.Parent;
				Point p = new Point(cmdDcCustomDesign.Right, checked((int)Math.Round((double)cmdDcCustomDesign.Top - (double)(dlgModarcDesign2.Height - cmdDcCustomDesign.Height) / 2.0)));
				dlgModarcDesign2.Location = control.PointToScreen(p);
				dlgModarcDesign2.StartPosition = FormStartPosition.Manual;
				dlgModarcDesign2.ShowDialog(this);
				CModarcData cModarcData2 = cModarcData;
				if (!cBoolValue.RawValue)
				{
					trayGeometryData.ModarcData.GetValuesFromModarcData(cModarcData);
				}
				cModarcData2 = null;
				DoCalculation();
			}
			finally
			{
				_0024STATIC_0024EditModarcDcData_00242001_0024inSub = false;
			}
		}

		private void EditCustomDcData()
		{
			if (_0024STATIC_0024EditCustomDcData_00242001_0024inSub)
			{
				return;
			}
			_0024STATIC_0024EditCustomDcData_00242001_0024inSub = true;
			try
			{
				CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
				CDowncomer cDowncomer = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				CDowncomer cDowncomer2 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
				CDowncomer cDowncomer3 = trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
				if (cDowncomer.OutletWeirPicketing.US == 0.0)
				{
					cDowncomer.OutletWeirPicketing.US = cDowncomer.OutletWeirLength.US;
				}
				if (cDowncomer.OutletWeirPicketing.US == 0.0)
				{
					cDowncomer.OutletWeirPicketing.US = mdlMath.ChordLength(trayGeometryData.Diameter.US / 2.0, cDowncomer.TopWidth.US);
				}
				if (cDowncomer.ClearanceBlanking.US == 0.0)
				{
					cDowncomer.ClearanceBlanking.US = cDowncomer.ClearanceLength.US;
				}
				if (cDowncomer.ClearanceBlanking.US == 0.0)
				{
					cDowncomer.ClearanceBlanking.US = mdlMath.ChordLength(trayGeometryData.Diameter.US / 2.0, cDowncomer.BottomWidth.US);
				}
				mSection.TrayGeometryData.CalculateCenterOffCenterDcStandardIntoMissingInputVariables(aCalcAreasAlways: false);
				CustomDowncomerDesignInputData customDowncomerDesignInputData = new CustomDowncomerDesignInputData(trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false), cDowncomer.TopArea, cDowncomer.BottomArea, cDowncomer.OutletWeirPicketing, cDowncomer.ClearanceBlanking, cDowncomer2.TopArea, cDowncomer2.BottomArea, cDowncomer2.OutletWeirPicketing, cDowncomer2.ClearanceBlanking, cDowncomer3.TopArea, cDowncomer3.BottomArea, cDowncomer3.OutletWeirPicketingInboard, cDowncomer3.OutletWeirPicketingOutboard, cDowncomer3.ClearanceBlankingInboard, cDowncomer3.ClearanceBlankingOutboard, trayGeometryData.FlowpathLengthA, trayGeometryData.ActiveAreaA, trayGeometryData.FlowpathLengthB, trayGeometryData.ActiveAreaB, trayGeometryData.FlowpathLengthC, trayGeometryData.ActiveAreaC, trayGeometryData.FlowpathLengthD, trayGeometryData.ActiveAreaD);
				dlgDowncomerDesign dlgDowncomerDesign2 = new dlgDowncomerDesign(customDowncomerDesignInputData);
				Control control = cmdDcCustomDesign.Parent;
				Point p = new Point(cmdDcCustomDesign.Right, checked((int)Math.Round((double)cmdDcCustomDesign.Top - (double)(dlgDowncomerDesign2.Height - cmdDcCustomDesign.Height) / 2.0)));
				dlgDowncomerDesign2.Location = control.PointToScreen(p);
				dlgDowncomerDesign2.StartPosition = FormStartPosition.Manual;
				dlgDowncomerDesign2.ShowDialog(this);
				CustomDowncomerDesignInputData customDowncomerDesignInputData2 = customDowncomerDesignInputData;
				if (!customDowncomerDesignInputData2.Canceled)
				{
					cDowncomer.TopArea.SetRawValue(customDowncomerDesignInputData2.SideDcTopArea.US);
					cDowncomer.BottomArea.SetRawValue(customDowncomerDesignInputData2.SideDcBottomArea.US);
					cDowncomer.OutletWeirPicketing.SetRawValue(customDowncomerDesignInputData2.SideDcOutletWeirPicketing.US);
					cDowncomer.ClearanceBlanking.SetRawValue(customDowncomerDesignInputData2.SideDcClearanceLength.US);
					cDowncomer2.TopArea.SetRawValue(customDowncomerDesignInputData2.CenterDcTopArea.US);
					cDowncomer2.BottomArea.SetRawValue(customDowncomerDesignInputData2.CenterDcBottomArea.US);
					cDowncomer2.OutletWeirPicketing.SetRawValue(customDowncomerDesignInputData2.CenterDcOutletWeirPicketing.US);
					cDowncomer2.ClearanceBlanking.SetRawValue(customDowncomerDesignInputData2.CenterDcClearanceLength.US);
					cDowncomer3.TopArea.SetRawValue(customDowncomerDesignInputData2.OffCenterDcTopArea.US);
					cDowncomer3.BottomArea.SetRawValue(customDowncomerDesignInputData2.OffCenterDcBottomArea.US);
					cDowncomer3.OutletWeirPicketingInboard.SetRawValue(customDowncomerDesignInputData2.OffCenterDcOutletWeirPicketingInboard.US);
					cDowncomer3.OutletWeirPicketingOutboard.SetRawValue(customDowncomerDesignInputData2.OffCenterDcOutletWeirPicketingOutboard.US);
					cDowncomer3.ClearanceBlankingInboard.SetRawValue(customDowncomerDesignInputData2.OffCenterDcClearanceLengthInboard.US);
					cDowncomer3.ClearanceBlankingOutboard.SetRawValue(customDowncomerDesignInputData2.OffCenterDcClearanceLengthOutboard.US);
					trayGeometryData.FlowpathLengthA.SetRawValue(customDowncomerDesignInputData2.FlowPathLengthA.US);
					trayGeometryData.ActiveAreaA.SetRawValue(customDowncomerDesignInputData2.ActiveAreaA.US);
					trayGeometryData.FlowpathLengthB.SetRawValue(customDowncomerDesignInputData2.FlowPathLengthB.US);
					trayGeometryData.ActiveAreaB.SetRawValue(customDowncomerDesignInputData2.ActiveAreaB.US);
					trayGeometryData.FlowpathLengthC.SetRawValue(customDowncomerDesignInputData2.FlowPathLengthC.US);
					trayGeometryData.ActiveAreaC.SetRawValue(customDowncomerDesignInputData2.ActiveAreaC.US);
					trayGeometryData.FlowpathLengthD.SetRawValue(customDowncomerDesignInputData2.FlowPathLengthD.US);
					trayGeometryData.ActiveAreaD.SetRawValue(customDowncomerDesignInputData2.ActiveAreaD.US);
				}
				customDowncomerDesignInputData2 = null;
			}
			finally
			{
				_0024STATIC_0024EditCustomDcData_00242001_0024inSub = false;
			}
			DoCalculation();
		}

		private void EditZBar()
		{
			CZBar cZBar = new CZBar();
			CBoolValue cBoolValue = new CBoolValue();
			if (!_0024STATIC_0024EditZBar_00242001_0024inSub)
			{
				_0024STATIC_0024EditZBar_00242001_0024inSub = true;
				cZBar.GetDataFromTemplateZBar(mSection.TrayGeometryData.zBar);
				cZBar.SetBoltingBarDefaults(mSection.TrayGeometryData);
				frmZBarDesign frmZBarDesign2 = new frmZBarDesign(cZBar, cBoolValue, mSection.TrayGeometryData);
				Control control = cmdZBarDesign.Parent;
				Point p = new Point(cmdZBarDesign.Right, checked((int)Math.Round((double)cmdZBarDesign.Top - (double)frmZBarDesign2.Height / 2.0)));
				frmZBarDesign2.Location = control.PointToScreen(p);
				frmZBarDesign2.StartPosition = FormStartPosition.Manual;
				frmZBarDesign2.ShowDialog(this);
				if (!cBoolValue.RawValue)
				{
					mSection.TrayGeometryData.zBar.GetDataFromTemplateZBar(cZBar);
					bool flag = mIgnoreEvents;
					mIgnoreEvents = true;
					chkZBar.CheckState = CheckState.Checked;
					mIgnoreEvents = flag;
				}
				_0024STATIC_0024EditZBar_00242001_0024inSub = false;
				DoCalculation();
			}
		}

		private void EditPushValves()
		{
			CFlowEnhancers cFlowEnhancers = new CFlowEnhancers();
			CBoolValue cBoolValue = new CBoolValue();
			if (!_0024STATIC_0024EditPushValves_00242001_0024inSub)
			{
				_0024STATIC_0024EditPushValves_00242001_0024inSub = true;
				cFlowEnhancers.GetDataFromTemplateFlowEnhancers(mSection.TrayGeometryData.FlowEnhancers);
				frmPushValvesDetail frmPushValvesDetail2 = new frmPushValvesDetail(cFlowEnhancers, cBoolValue, mSection.TrayGeometryData, mSection.TrayCaseMaxUsefulCapacity);
				Button button = cmdPushValvesDesign;
				Point p = new Point(cmdPushValvesDesign.Width, checked(cmdPushValvesDesign.Height - frmPushValvesDetail2.Height));
				frmPushValvesDetail2.Location = button.PointToScreen(p);
				frmPushValvesDetail2.StartPosition = FormStartPosition.Manual;
				frmPushValvesDetail2.ShowDialog(this);
				if (!cBoolValue.RawValue)
				{
					mSection.TrayGeometryData.FlowEnhancers.GetDataFromTemplateFlowEnhancers(cFlowEnhancers);
					bool flag = mIgnoreEvents;
					mIgnoreEvents = true;
					chkPushValves.CheckState = CheckState.Checked;
					mIgnoreEvents = flag;
				}
				_0024STATIC_0024EditPushValves_00242001_0024inSub = false;
				DoCalculation();
			}
		}

		private void cboDowncomerType_SelectedIndexChanged(object sender, EventArgs e)
		{
			string left = cboDowncomerType.SelectedItem.ToString();
			if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0 || Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
			{
				switch (mSection.TrayGeometryData.TrayType.ValueAsString)
				{
				case "BDP":
				case "BUBCAP":
				case "LVG":
				case "MMVG":
				case "RC-1":
				case "RC-4":
				case "RV-4":
				case "SVG":
					mSection.TrayGeometryData.TrayType.RawValue = "MVG";
					break;
				}
				cboTrayType.AddGrayedOutItem("Baffle Tray");
				cboTrayType.AddGrayedOutItem("Showerdeck");
				cboTrayType.AddGrayedOutItem("DiDo Tray");
				cboTrayType.AddGrayedOutItem("Dualflow");
				cboTrayType.AddGrayedOutItem("BDP");
				cboTrayType.AddGrayedOutItem("BUBCAP");
				cboTrayType.AddGrayedOutItem("LVG");
				cboTrayType.AddGrayedOutItem("MMVG");
				cboTrayType.AddGrayedOutItem("RC-1");
				cboTrayType.AddGrayedOutItem("RC-4");
				cboTrayType.AddGrayedOutItem("RV-4");
				cboTrayType.AddGrayedOutItem("SVG");
				cboTrayType.FullyDisableItems = true;
			}
			else
			{
				cboTrayType.ClearGrayedItemSet();
				cboTrayType.FullyDisableItems = false;
			}
			FillValveLiftCombo();
		}

		private void lblValveThicknessDetailed_Click(object sender, EventArgs e)
		{
			cmdValveDesign_Click(cmdValveDesign, EventArgs.Empty);
		}

		private void cmdBaffleDefaults_Click(object sender, EventArgs e)
		{
			double num = 100.0;
			bool aKeepPassnumber = true;
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			string rawValue = trayGeometryData.TrayType.RawValue;
			if (Operators.CompareString(rawValue, "Baffle Tray", TextCompare: false) == 0 || Operators.CompareString(rawValue, "Showerdeck", TextCompare: false) == 0)
			{
				dlgBaffleDefaults dlgBaffleDefaults = new dlgBaffleDefaults();
				Panel panel = pnlBaffleGeometryWeirHeight;
				Point p = new Point(cmdBaffleDefaults.Right, cmdBaffleDefaults.Top);
				int num2 = panel.PointToScreen(p).X;
				int num3 = pnlBaffleGeometryWeirHeight.PointToScreen(cmdBaffleDefaults.Location).Y;
				Point point2 = (dlgBaffleDefaults.Location = new Point(num2, num3));
				dlgBaffleDefaults.lblOverlapUnit.Text = Conversions.ToString(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US, "[in]", "[mm]"));
				dlgBaffleDefaults.txtOverlap.Value = Conversions.ToDecimal(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US, 4, 100));
				dlgBaffleDefaults.txtOverlap.Increment = Conversions.ToDecimal(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US, 0.2, 1));
				dlgBaffleDefaults.txtOverlap.DecimalPlaces = Conversions.ToInteger(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US, 2, 0));
				DialogResult dialogResult = dlgBaffleDefaults.ShowDialog();
				if (dialogResult == DialogResult.Cancel)
				{
					return;
				}
				num = Convert.ToDouble(dlgBaffleDefaults.txtOverlap.Value);
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					num *= 25.4;
				}
				aKeepPassnumber = dlgBaffleDefaults.chkPasses.Checked;
				dlgBaffleDefaults = null;
			}
			trayGeometryData.BaffleTray.SetDefaults(trayGeometryData.TrayType.RawValue, num, aKeepPassnumber);
			trayGeometryData = null;
			CalculateAfterEvent(null, EventArgs.Empty);
			PositionControlElements();
		}

		private void cmdBaffleOverview_Click(object sender, EventArgs e)
		{
			frmOverviewPicture frmOverviewPicture2 = FormAccess.FormOverview();
			BaffleTray baffleTray = mSection.TrayGeometryData.BaffleTray;
			Image overviewPicture = baffleTray.OverviewPicture;
			frmOverviewPicture2.Text = "Overview of «" + baffleTray.Name + "»";
			checked
			{
				int num = frmOverviewPicture2.Height - frmOverviewPicture2.picSketch.Height;
				int num2 = frmOverviewPicture2.Width - frmOverviewPicture2.picSketch.Width;
				frmOverviewPicture2.picSketch.Image = overviewPicture;
				frmOverviewPicture2.Height = overviewPicture.Height + num;
				frmOverviewPicture2.Width = overviewPicture.Width + num2;
				frmOverviewPicture2.picSketch.SizeMode = PictureBoxSizeMode.Zoom;
				frmOverviewPicture2.MinimumSize = frmOverviewPicture2.Size;
				frmOverviewPicture2.Hide();
				frmOverviewPicture2.Show(FormAccess.FormMain());
				baffleTray = null;
			}
		}

		private void cmdDefaultsDoubleflow_Click(object sender, EventArgs e)
		{
			cmdBaffleDefaults_Click(RuntimeHelpers.GetObjectValue(sender), e);
		}

		private void cboPerforation_SelectedIndexChanged(object sender, EventArgs e)
		{
			PositionControlElements();
		}
	}
}
