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

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmZBarDesign : Form
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtOutletWeirHeightCenter")]
		private TextBox _txtOutletWeirHeightCenter;

		[AccessedThroughProperty("txtOutletWeirHeightSide")]
		private TextBox _txtOutletWeirHeightSide;

		[AccessedThroughProperty("txtOutletWeirHeightOffCenter")]
		private TextBox _txtOutletWeirHeightOffCenter;

		[AccessedThroughProperty("picZBars")]
		private PictureBox _picZBars;

		[AccessedThroughProperty("txtDistanceCLtoWall")]
		private TextBox _txtDistanceCLtoWall;

		[AccessedThroughProperty("txtBoltBarLengthOffCenterOut")]
		private TextBox _txtBoltBarLengthOffCenterOut;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("txtBoltBarLengthSide")]
		private TextBox _txtBoltBarLengthSide;

		[AccessedThroughProperty("txtBoltBarLengthCenter")]
		private TextBox _txtBoltBarLengthCenter;

		[AccessedThroughProperty("txtBoltBarLengthOffCenterIn")]
		private TextBox _txtBoltBarLengthOffCenterIn;

		[AccessedThroughProperty("txtDCUnderflowClearanceSide")]
		private TextBox _txtDCUnderflowClearanceSide;

		[AccessedThroughProperty("txtDCTopWidthSide")]
		private TextBox _txtDCTopWidthSide;

		[AccessedThroughProperty("txtDCUnderflowClearanceCenter")]
		private TextBox _txtDCUnderflowClearanceCenter;

		[AccessedThroughProperty("txtDCTopWidthCenter")]
		private TextBox _txtDCTopWidthCenter;

		[AccessedThroughProperty("txtDCTopWidthOffCenter")]
		private TextBox _txtDCTopWidthOffCenter;

		[AccessedThroughProperty("txtDCBottomWithOffCenter")]
		private TextBox _txtDCBottomWithOffCenter;

		[AccessedThroughProperty("txtDCUnderflowClearanceOffCenter")]
		private TextBox _txtDCUnderflowClearanceOffCenter;

		[AccessedThroughProperty("txtDCBottomWithSide")]
		private TextBox _txtDCBottomWithSide;

		[AccessedThroughProperty("txtDCBottomWithCenter")]
		private TextBox _txtDCBottomWithCenter;

		[AccessedThroughProperty("lblOutletWeirHeight")]
		private Label _lblOutletWeirHeight;

		[AccessedThroughProperty("txtCOffCenterOut")]
		private Label _txtCOffCenterOut;

		[AccessedThroughProperty("txtCOffCenterIn")]
		private Label _txtCOffCenterIn;

		[AccessedThroughProperty("txtCCenter")]
		private Label _txtCCenter;

		[AccessedThroughProperty("txtCSide")]
		private Label _txtCSide;

		[AccessedThroughProperty("txtBOffCenterOut")]
		private Label _txtBOffCenterOut;

		[AccessedThroughProperty("txtBOffCenterIn")]
		private Label _txtBOffCenterIn;

		[AccessedThroughProperty("txtBCenter")]
		private Label _txtBCenter;

		[AccessedThroughProperty("txtBSide")]
		private Label _txtBSide;

		[AccessedThroughProperty("txtAOffCenterOut")]
		private Label _txtAOffCenterOut;

		[AccessedThroughProperty("txtAOffCenterIn")]
		private Label _txtAOffCenterIn;

		[AccessedThroughProperty("txtACenter")]
		private Label _txtACenter;

		[AccessedThroughProperty("txtASide")]
		private Label _txtASide;

		[AccessedThroughProperty("lblDistanceCLtoWall")]
		private Label _lblDistanceCLtoWall;

		[AccessedThroughProperty("lblInOut")]
		private Label _lblInOut;

		[AccessedThroughProperty("lblC")]
		private Label _lblC;

		[AccessedThroughProperty("lblB")]
		private Label _lblB;

		[AccessedThroughProperty("lblBoltBarLength")]
		private Label _lblBoltBarLength;

		[AccessedThroughProperty("lblA")]
		private Label _lblA;

		[AccessedThroughProperty("lblOffCenter")]
		private Label _lblOffCenter;

		[AccessedThroughProperty("lblCenter")]
		private Label _lblCenter;

		[AccessedThroughProperty("lblSide")]
		private Label _lblSide;

		[AccessedThroughProperty("lblDcClearanceHeight")]
		private Label _lblDcClearanceHeight;

		[AccessedThroughProperty("lblDCTopWidth")]
		private Label _lblDCTopWidth;

		[AccessedThroughProperty("lblDcBottomWidth")]
		private Label _lblDcBottomWidth;

		[AccessedThroughProperty("lblTitel")]
		private Label _lblTitel;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("txtBOffCenterOutBtm")]
		private Label _txtBOffCenterOutBtm;

		[AccessedThroughProperty("txtBOffCenterInBtm")]
		private Label _txtBOffCenterInBtm;

		[AccessedThroughProperty("txtBCenterBtm")]
		private Label _txtBCenterBtm;

		[AccessedThroughProperty("txtBSideBtm")]
		private Label _txtBSideBtm;

		[AccessedThroughProperty("lblBBtm")]
		private Label _lblBBtm;

		[AccessedThroughProperty("txtAOffCenterOutBtm")]
		private Label _txtAOffCenterOutBtm;

		[AccessedThroughProperty("txtAOffCenterInBtm")]
		private Label _txtAOffCenterInBtm;

		[AccessedThroughProperty("txtACenterBtm")]
		private Label _txtACenterBtm;

		[AccessedThroughProperty("txtASideBtm")]
		private Label _txtASideBtm;

		[AccessedThroughProperty("lblABtm")]
		private Label _lblABtm;

		[AccessedThroughProperty("txtBoltBarLengthOffCenterOutBtm")]
		private TextBox _txtBoltBarLengthOffCenterOutBtm;

		[AccessedThroughProperty("txtBoltBarLengthSideBtm")]
		private TextBox _txtBoltBarLengthSideBtm;

		[AccessedThroughProperty("txtBoltBarLengthCenterBtm")]
		private TextBox _txtBoltBarLengthCenterBtm;

		[AccessedThroughProperty("txtBoltBarLengthOffCenterInBtm")]
		private TextBox _txtBoltBarLengthOffCenterInBtm;

		[AccessedThroughProperty("lblBoltBarLengthBtm")]
		private Label _lblBoltBarLengthBtm;

		[AccessedThroughProperty("cmdResetDefaults")]
		private Button _cmdResetDefaults;

		private bool mInitializing;

		private IErrorHandlerStrategy mErrorHandler;

		private CZBar mZBar;

		private CTrayGeometry mTrayGeometry;

		private CBoolValue mCanceled;

		private short mNumberOfPasses;

		private CGUIValue mOldDCTopWidthSideGUI;

		private CGUIValue mOldDCTopWidthCenterGUI;

		private CGUIValue mOldDCTopWidthOffCenterGUI;

		private CGUIValue mOldDCBtmWidthSideGUI;

		private CGUIValue mOldDCBtmWidthCenterGUI;

		private CGUIValue mOldDCBtmWidthOffCenterGUI;

		private CGUIValue mOldDCOutletWeirHgtSideGUI;

		private CGUIValue mOldDCOutletWeirHgtCenterGUI;

		private CGUIValue mOldDCOutletWeirHgtOffCenterGUI;

		private CGUIValue mOldDCClearanceSideGUI;

		private CGUIValue mOldDCClearanceCenterGUI;

		private CGUIValue mOldDCClearanceOffCenterGUI;

		private CGUIValue mBoltBarLengthSideGUI;

		private CGUIValue mBoltBarLengthCenterGUI;

		private CGUIValue mBoltBarLengthOffCenterInGUI;

		private CGUIValue mBoltBarLengthOffCenterOutGUI;

		private CGUIValue mBoltBarLengthSideBtmGUI;

		private CGUIValue mBoltBarLengthCenterBtmGUI;

		private CGUIValue mBoltBarLengthOffCenterInBtmGUI;

		private CGUIValue mBoltBarLengthOffCenterOutBtmGUI;

		private CGUIValue mDistCLtoWallGUI;

		private CGUIValue mASideGUI;

		private CGUIValue mACenterGUI;

		private CGUIValue mAOffCenterInGUI;

		private CGUIValue mAOffCenterOutGUI;

		private CGUIValue mASideBtmGUI;

		private CGUIValue mACenterBtmGUI;

		private CGUIValue mAOffCenterInBtmGUI;

		private CGUIValue mAOffCenterOutBtmGUI;

		private CGUIValue mBSideGUI;

		private CGUIValue mBCenterGUI;

		private CGUIValue mBOffCenterInGUI;

		private CGUIValue mBOffCenterOutGUI;

		private CGUIValue mBSideBtmGUI;

		private CGUIValue mBCenterBtmGUI;

		private CGUIValue mBOffCenterInBtmGUI;

		private CGUIValue mBOffCenterOutBtmGUI;

		private CGUIValue mCSideGUI;

		private CGUIValue mCCenterGUI;

		private CGUIValue mCOffCenterInGUI;

		private CGUIValue mCOffCenterOutGUI;

		public virtual TextBox txtOutletWeirHeightCenter
		{
			get
			{
				return _txtOutletWeirHeightCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOutletWeirHeightCenter = value;
			}
		}

		public virtual TextBox txtOutletWeirHeightSide
		{
			get
			{
				return _txtOutletWeirHeightSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOutletWeirHeightSide = value;
			}
		}

		public virtual TextBox txtOutletWeirHeightOffCenter
		{
			get
			{
				return _txtOutletWeirHeightOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOutletWeirHeightOffCenter = value;
			}
		}

		public virtual PictureBox picZBars
		{
			get
			{
				return _picZBars;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler value2 = picZBars_Paint;
				if (_picZBars != null)
				{
					_picZBars.Paint -= value2;
				}
				_picZBars = value;
				if (_picZBars != null)
				{
					_picZBars.Paint += value2;
				}
			}
		}

		public virtual TextBox txtDistanceCLtoWall
		{
			get
			{
				return _txtDistanceCLtoWall;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDistanceCLtoWall = value;
			}
		}

		public virtual TextBox txtBoltBarLengthOffCenterOut
		{
			get
			{
				return _txtBoltBarLengthOffCenterOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthOffCenterOut = value;
			}
		}

		public virtual Button cmdOk
		{
			get
			{
				return _cmdOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk != null)
				{
					_cmdOk.Click -= value2;
				}
				_cmdOk = value;
				if (_cmdOk != null)
				{
					_cmdOk.Click += value2;
				}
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

		public virtual TextBox txtBoltBarLengthSide
		{
			get
			{
				return _txtBoltBarLengthSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthSide = value;
			}
		}

		public virtual TextBox txtBoltBarLengthCenter
		{
			get
			{
				return _txtBoltBarLengthCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthCenter = value;
			}
		}

		public virtual TextBox txtBoltBarLengthOffCenterIn
		{
			get
			{
				return _txtBoltBarLengthOffCenterIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthOffCenterIn = value;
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

		public virtual Label lblOutletWeirHeight
		{
			get
			{
				return _lblOutletWeirHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOutletWeirHeight = value;
			}
		}

		public virtual Label txtCOffCenterOut
		{
			get
			{
				return _txtCOffCenterOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCOffCenterOut = value;
			}
		}

		public virtual Label txtCOffCenterIn
		{
			get
			{
				return _txtCOffCenterIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCOffCenterIn = value;
			}
		}

		public virtual Label txtCCenter
		{
			get
			{
				return _txtCCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCCenter = value;
			}
		}

		public virtual Label txtCSide
		{
			get
			{
				return _txtCSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCSide = value;
			}
		}

		public virtual Label txtBOffCenterOut
		{
			get
			{
				return _txtBOffCenterOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBOffCenterOut = value;
			}
		}

		public virtual Label txtBOffCenterIn
		{
			get
			{
				return _txtBOffCenterIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBOffCenterIn = value;
			}
		}

		public virtual Label txtBCenter
		{
			get
			{
				return _txtBCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBCenter = value;
			}
		}

		public virtual Label txtBSide
		{
			get
			{
				return _txtBSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBSide = value;
			}
		}

		public virtual Label txtAOffCenterOut
		{
			get
			{
				return _txtAOffCenterOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtAOffCenterOut = value;
			}
		}

		public virtual Label txtAOffCenterIn
		{
			get
			{
				return _txtAOffCenterIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtAOffCenterIn = value;
			}
		}

		public virtual Label txtACenter
		{
			get
			{
				return _txtACenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtACenter = value;
			}
		}

		public virtual Label txtASide
		{
			get
			{
				return _txtASide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtASide = value;
			}
		}

		public virtual Label lblDistanceCLtoWall
		{
			get
			{
				return _lblDistanceCLtoWall;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDistanceCLtoWall = value;
			}
		}

		public virtual Label lblInOut
		{
			get
			{
				return _lblInOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblInOut = value;
			}
		}

		public virtual Label lblC
		{
			get
			{
				return _lblC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblC = value;
			}
		}

		public virtual Label lblB
		{
			get
			{
				return _lblB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblB = value;
			}
		}

		public virtual Label lblBoltBarLength
		{
			get
			{
				return _lblBoltBarLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBoltBarLength = value;
			}
		}

		public virtual Label lblA
		{
			get
			{
				return _lblA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblA = value;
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

		public virtual Label lblTitel
		{
			get
			{
				return _lblTitel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTitel = value;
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

		public virtual Label txtBOffCenterOutBtm
		{
			get
			{
				return _txtBOffCenterOutBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBOffCenterOutBtm = value;
			}
		}

		public virtual Label txtBOffCenterInBtm
		{
			get
			{
				return _txtBOffCenterInBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBOffCenterInBtm = value;
			}
		}

		public virtual Label txtBCenterBtm
		{
			get
			{
				return _txtBCenterBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBCenterBtm = value;
			}
		}

		public virtual Label txtBSideBtm
		{
			get
			{
				return _txtBSideBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBSideBtm = value;
			}
		}

		public virtual Label lblBBtm
		{
			get
			{
				return _lblBBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBBtm = value;
			}
		}

		public virtual Label txtAOffCenterOutBtm
		{
			get
			{
				return _txtAOffCenterOutBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtAOffCenterOutBtm = value;
			}
		}

		public virtual Label txtAOffCenterInBtm
		{
			get
			{
				return _txtAOffCenterInBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtAOffCenterInBtm = value;
			}
		}

		public virtual Label txtACenterBtm
		{
			get
			{
				return _txtACenterBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtACenterBtm = value;
			}
		}

		public virtual Label txtASideBtm
		{
			get
			{
				return _txtASideBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtASideBtm = value;
			}
		}

		public virtual Label lblABtm
		{
			get
			{
				return _lblABtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblABtm = value;
			}
		}

		public virtual TextBox txtBoltBarLengthOffCenterOutBtm
		{
			get
			{
				return _txtBoltBarLengthOffCenterOutBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthOffCenterOutBtm = value;
			}
		}

		public virtual TextBox txtBoltBarLengthSideBtm
		{
			get
			{
				return _txtBoltBarLengthSideBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthSideBtm = value;
			}
		}

		public virtual TextBox txtBoltBarLengthCenterBtm
		{
			get
			{
				return _txtBoltBarLengthCenterBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthCenterBtm = value;
			}
		}

		public virtual TextBox txtBoltBarLengthOffCenterInBtm
		{
			get
			{
				return _txtBoltBarLengthOffCenterInBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBoltBarLengthOffCenterInBtm = value;
			}
		}

		public virtual Label lblBoltBarLengthBtm
		{
			get
			{
				return _lblBoltBarLengthBtm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBoltBarLengthBtm = value;
			}
		}

		public virtual Button cmdResetDefaults
		{
			get
			{
				return _cmdResetDefaults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdResetDefaults_Click;
				if (_cmdResetDefaults != null)
				{
					_cmdResetDefaults.Click -= value2;
				}
				_cmdResetDefaults = value;
				if (_cmdResetDefaults != null)
				{
					_cmdResetDefaults.Click += value2;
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
			this.txtDCTopWidthSide = new System.Windows.Forms.TextBox();
			this.txtOutletWeirHeightCenter = new System.Windows.Forms.TextBox();
			this.txtOutletWeirHeightSide = new System.Windows.Forms.TextBox();
			this.txtOutletWeirHeightOffCenter = new System.Windows.Forms.TextBox();
			this.picZBars = new System.Windows.Forms.PictureBox();
			this.txtDistanceCLtoWall = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthOffCenterOut = new System.Windows.Forms.TextBox();
			this.cmdOk = new System.Windows.Forms.Button();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.txtBoltBarLengthSide = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthCenter = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthOffCenterIn = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceSide = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceCenter = new System.Windows.Forms.TextBox();
			this.txtDCTopWidthCenter = new System.Windows.Forms.TextBox();
			this.txtDCTopWidthOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCBottomWithOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCUnderflowClearanceOffCenter = new System.Windows.Forms.TextBox();
			this.txtDCBottomWithSide = new System.Windows.Forms.TextBox();
			this.txtDCBottomWithCenter = new System.Windows.Forms.TextBox();
			this.lblOutletWeirHeight = new System.Windows.Forms.Label();
			this.txtCOffCenterOut = new System.Windows.Forms.Label();
			this.txtCOffCenterIn = new System.Windows.Forms.Label();
			this.txtCCenter = new System.Windows.Forms.Label();
			this.txtCSide = new System.Windows.Forms.Label();
			this.txtBOffCenterOut = new System.Windows.Forms.Label();
			this.txtBOffCenterIn = new System.Windows.Forms.Label();
			this.txtBCenter = new System.Windows.Forms.Label();
			this.txtBSide = new System.Windows.Forms.Label();
			this.txtAOffCenterOut = new System.Windows.Forms.Label();
			this.txtAOffCenterIn = new System.Windows.Forms.Label();
			this.txtACenter = new System.Windows.Forms.Label();
			this.txtASide = new System.Windows.Forms.Label();
			this.lblDistanceCLtoWall = new System.Windows.Forms.Label();
			this.lblInOut = new System.Windows.Forms.Label();
			this.lblC = new System.Windows.Forms.Label();
			this.lblB = new System.Windows.Forms.Label();
			this.lblBoltBarLength = new System.Windows.Forms.Label();
			this.lblA = new System.Windows.Forms.Label();
			this.lblOffCenter = new System.Windows.Forms.Label();
			this.lblCenter = new System.Windows.Forms.Label();
			this.lblSide = new System.Windows.Forms.Label();
			this.lblDcClearanceHeight = new System.Windows.Forms.Label();
			this.lblDCTopWidth = new System.Windows.Forms.Label();
			this.lblDcBottomWidth = new System.Windows.Forms.Label();
			this.lblTitel = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.txtBoltBarLengthOffCenterOutBtm = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthSideBtm = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthCenterBtm = new System.Windows.Forms.TextBox();
			this.txtBoltBarLengthOffCenterInBtm = new System.Windows.Forms.TextBox();
			this.lblBoltBarLengthBtm = new System.Windows.Forms.Label();
			this.txtAOffCenterOutBtm = new System.Windows.Forms.Label();
			this.txtAOffCenterInBtm = new System.Windows.Forms.Label();
			this.txtACenterBtm = new System.Windows.Forms.Label();
			this.txtASideBtm = new System.Windows.Forms.Label();
			this.lblABtm = new System.Windows.Forms.Label();
			this.txtBOffCenterOutBtm = new System.Windows.Forms.Label();
			this.txtBOffCenterInBtm = new System.Windows.Forms.Label();
			this.txtBCenterBtm = new System.Windows.Forms.Label();
			this.txtBSideBtm = new System.Windows.Forms.Label();
			this.lblBBtm = new System.Windows.Forms.Label();
			this.cmdResetDefaults = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.picZBars).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.txtDCTopWidthSide.AcceptsReturn = true;
			this.txtDCTopWidthSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtDCTopWidthSide.Location = new System.Drawing.Point(491, 45));
			this.txtDCTopWidthSide.MaxLength = 20;
			this.txtDCTopWidthSide.Name = "txtDCTopWidthSide";
			this.txtDCTopWidthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtDCTopWidthSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthSide.TabIndex = 6;
			this.txtDCTopWidthSide.Tag = "DN_SD_TOP_WIDTH";
			this.txtDCTopWidthSide.Text = "N/A";
			this.ToolTip1.SetToolTip(this.txtDCTopWidthSide, "Top Width");
			this.txtOutletWeirHeightCenter.AcceptsReturn = true;
			this.txtOutletWeirHeightCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtOutletWeirHeightCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOutletWeirHeightCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOutletWeirHeightCenter.Location = new System.Drawing.Point(534, 81));
			this.txtOutletWeirHeightCenter.MaxLength = 20;
			this.txtOutletWeirHeightCenter.Name = "txtOutletWeirHeightCenter";
			this.txtOutletWeirHeightCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOutletWeirHeightCenter.Size = new System.Drawing.Size(43, 20));
			this.txtOutletWeirHeightCenter.TabIndex = 15;
			this.txtOutletWeirHeightCenter.Text = "N/A";
			this.txtOutletWeirHeightSide.AcceptsReturn = true;
			this.txtOutletWeirHeightSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtOutletWeirHeightSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOutletWeirHeightSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOutletWeirHeightSide.Location = new System.Drawing.Point(491, 81));
			this.txtOutletWeirHeightSide.MaxLength = 20;
			this.txtOutletWeirHeightSide.Name = "txtOutletWeirHeightSide";
			this.txtOutletWeirHeightSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOutletWeirHeightSide.Size = new System.Drawing.Size(43, 20));
			this.txtOutletWeirHeightSide.TabIndex = 14;
			this.txtOutletWeirHeightSide.Text = "N/A";
			this.txtOutletWeirHeightOffCenter.AcceptsReturn = true;
			this.txtOutletWeirHeightOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtOutletWeirHeightOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOutletWeirHeightOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOutletWeirHeightOffCenter.Location = new System.Drawing.Point(600, 81));
			this.txtOutletWeirHeightOffCenter.MaxLength = 20;
			this.txtOutletWeirHeightOffCenter.Name = "txtOutletWeirHeightOffCenter";
			this.txtOutletWeirHeightOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOutletWeirHeightOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtOutletWeirHeightOffCenter.TabIndex = 16;
			this.txtOutletWeirHeightOffCenter.Text = "N/A";
			this.picZBars.BackColor = System.Drawing.Color.White;
			this.picZBars.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.picZBars.Cursor = System.Windows.Forms.Cursors.Default;
			this.picZBars.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.picZBars.Location = new System.Drawing.Point(0, 0));
			this.picZBars.Name = "picZBars";
			this.picZBars.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.picZBars.Size = new System.Drawing.Size(320, 330));
			this.picZBars.TabIndex = 0;
			this.picZBars.TabStop = false;
			this.txtDistanceCLtoWall.AcceptsReturn = true;
			this.txtDistanceCLtoWall.BackColor = System.Drawing.SystemColors.Window;
			this.txtDistanceCLtoWall.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDistanceCLtoWall.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDistanceCLtoWall.Location = new System.Drawing.Point(600, 120));
			this.txtDistanceCLtoWall.MaxLength = 20;
			this.txtDistanceCLtoWall.Name = "txtDistanceCLtoWall";
			this.txtDistanceCLtoWall.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDistanceCLtoWall.Size = new System.Drawing.Size(43, 20));
			this.txtDistanceCLtoWall.TabIndex = 22;
			this.txtDistanceCLtoWall.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtDistanceCLtoWall.Text = "N/A";
			this.txtBoltBarLengthOffCenterOut.AcceptsReturn = true;
			this.txtBoltBarLengthOffCenterOut.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthOffCenterOut.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthOffCenterOut.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthOffCenterOut.Location = new System.Drawing.Point(621, 154));
			this.txtBoltBarLengthOffCenterOut.MaxLength = 20;
			this.txtBoltBarLengthOffCenterOut.Name = "txtBoltBarLengthOffCenterOut";
			this.txtBoltBarLengthOffCenterOut.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthOffCenterOut.Size = new System.Drawing.Size(42, 20));
			this.txtBoltBarLengthOffCenterOut.TabIndex = 27;
			this.txtBoltBarLengthOffCenterOut.Text = "N/A";
			this.cmdOk.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(597, 295));
			this.cmdOk.Name = "cmdOk";
			this.cmdOk.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk.Size = new System.Drawing.Size(65, 25));
			this.cmdOk.TabIndex = 59;
			this.cmdOk.Text = "&Ok";
			this.cmdOk.UseVisualStyleBackColor = false;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(525, 295));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(65, 25));
			this.cmdCancel.TabIndex = 58;
			this.cmdCancel.Text = "&Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.txtBoltBarLengthSide.AcceptsReturn = true;
			this.txtBoltBarLengthSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthSide.Location = new System.Drawing.Point(491, 154));
			this.txtBoltBarLengthSide.MaxLength = 20;
			this.txtBoltBarLengthSide.Name = "txtBoltBarLengthSide";
			this.txtBoltBarLengthSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthSide.Size = new System.Drawing.Size(43, 20));
			this.txtBoltBarLengthSide.TabIndex = 24;
			this.txtBoltBarLengthSide.Text = "N/A";
			this.txtBoltBarLengthCenter.AcceptsReturn = true;
			this.txtBoltBarLengthCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthCenter.Location = new System.Drawing.Point(534, 154));
			this.txtBoltBarLengthCenter.MaxLength = 20;
			this.txtBoltBarLengthCenter.Name = "txtBoltBarLengthCenter";
			this.txtBoltBarLengthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtBoltBarLengthCenter.TabIndex = 25;
			this.txtBoltBarLengthCenter.Text = "N/A";
			this.txtBoltBarLengthOffCenterIn.AcceptsReturn = true;
			this.txtBoltBarLengthOffCenterIn.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthOffCenterIn.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthOffCenterIn.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthOffCenterIn.Location = new System.Drawing.Point(577, 154));
			this.txtBoltBarLengthOffCenterIn.MaxLength = 20;
			this.txtBoltBarLengthOffCenterIn.Name = "txtBoltBarLengthOffCenterIn";
			this.txtBoltBarLengthOffCenterIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthOffCenterIn.Size = new System.Drawing.Size(42, 20));
			this.txtBoltBarLengthOffCenterIn.TabIndex = 26;
			this.txtBoltBarLengthOffCenterIn.Text = "N/A";
			this.txtDCUnderflowClearanceSide.AcceptsReturn = true;
			this.txtDCUnderflowClearanceSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceSide.Location = new System.Drawing.Point(491, 99));
			this.txtDCUnderflowClearanceSide.MaxLength = 20;
			this.txtDCUnderflowClearanceSide.Name = "txtDCUnderflowClearanceSide";
			this.txtDCUnderflowClearanceSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceSide.TabIndex = 18;
			this.txtDCUnderflowClearanceSide.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtDCUnderflowClearanceSide.Text = "N/A";
			this.txtDCUnderflowClearanceCenter.AcceptsReturn = true;
			this.txtDCUnderflowClearanceCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceCenter.Location = new System.Drawing.Point(534, 99));
			this.txtDCUnderflowClearanceCenter.MaxLength = 20;
			this.txtDCUnderflowClearanceCenter.Name = "txtDCUnderflowClearanceCenter";
			this.txtDCUnderflowClearanceCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceCenter.TabIndex = 19;
			this.txtDCUnderflowClearanceCenter.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtDCUnderflowClearanceCenter.Text = "N/A";
			this.txtDCTopWidthCenter.AcceptsReturn = true;
			this.txtDCTopWidthCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopWidthCenter.Location = new System.Drawing.Point(534, 45));
			this.txtDCTopWidthCenter.MaxLength = 20;
			this.txtDCTopWidthCenter.Name = "txtDCTopWidthCenter";
			this.txtDCTopWidthCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopWidthCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthCenter.TabIndex = 7;
			this.txtDCTopWidthCenter.Tag = "DN_CT_TOP_WIDTH";
			this.txtDCTopWidthCenter.Text = "N/A";
			this.txtDCTopWidthOffCenter.AcceptsReturn = true;
			this.txtDCTopWidthOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopWidthOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopWidthOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopWidthOffCenter.Location = new System.Drawing.Point(600, 45));
			this.txtDCTopWidthOffCenter.MaxLength = 20;
			this.txtDCTopWidthOffCenter.Name = "txtDCTopWidthOffCenter";
			this.txtDCTopWidthOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopWidthOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCTopWidthOffCenter.TabIndex = 8;
			this.txtDCTopWidthOffCenter.Tag = "DN_OC_TOP_WIDTH";
			this.txtDCTopWidthOffCenter.Text = "N/A";
			this.txtDCBottomWithOffCenter.AcceptsReturn = true;
			this.txtDCBottomWithOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithOffCenter.Location = new System.Drawing.Point(600, 63));
			this.txtDCBottomWithOffCenter.MaxLength = 20;
			this.txtDCBottomWithOffCenter.Name = "txtDCBottomWithOffCenter";
			this.txtDCBottomWithOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithOffCenter.TabIndex = 12;
			this.txtDCBottomWithOffCenter.Tag = "DN_OC_BTM_WIDTH";
			this.txtDCBottomWithOffCenter.Text = "N/A";
			this.txtDCUnderflowClearanceOffCenter.AcceptsReturn = true;
			this.txtDCUnderflowClearanceOffCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCUnderflowClearanceOffCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCUnderflowClearanceOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCUnderflowClearanceOffCenter.Location = new System.Drawing.Point(600, 99));
			this.txtDCUnderflowClearanceOffCenter.MaxLength = 20;
			this.txtDCUnderflowClearanceOffCenter.Name = "txtDCUnderflowClearanceOffCenter";
			this.txtDCUnderflowClearanceOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCUnderflowClearanceOffCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCUnderflowClearanceOffCenter.TabIndex = 20;
			this.txtDCUnderflowClearanceOffCenter.Tag = "DN_OC_UNDERFLOW_CLR";
			this.txtDCUnderflowClearanceOffCenter.Text = "N/A";
			this.txtDCBottomWithSide.AcceptsReturn = true;
			this.txtDCBottomWithSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithSide.Location = new System.Drawing.Point(491, 63));
			this.txtDCBottomWithSide.MaxLength = 20;
			this.txtDCBottomWithSide.Name = "txtDCBottomWithSide";
			this.txtDCBottomWithSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithSide.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithSide.TabIndex = 10;
			this.txtDCBottomWithSide.Tag = "DN_SD_BTM_WIDTH";
			this.txtDCBottomWithSide.Text = "N/A";
			this.txtDCBottomWithCenter.AcceptsReturn = true;
			this.txtDCBottomWithCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCBottomWithCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCBottomWithCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCBottomWithCenter.Location = new System.Drawing.Point(534, 63));
			this.txtDCBottomWithCenter.MaxLength = 20;
			this.txtDCBottomWithCenter.Name = "txtDCBottomWithCenter";
			this.txtDCBottomWithCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCBottomWithCenter.Size = new System.Drawing.Size(43, 20));
			this.txtDCBottomWithCenter.TabIndex = 11;
			this.txtDCBottomWithCenter.Tag = "DN_CT_BTM_WIDTH";
			this.txtDCBottomWithCenter.Text = "N/A";
			this.lblOutletWeirHeight.AutoSize = true;
			this.lblOutletWeirHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblOutletWeirHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOutletWeirHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOutletWeirHeight.Location = new System.Drawing.Point(361, 84));
			this.lblOutletWeirHeight.Name = "lblOutletWeirHeight";
			this.lblOutletWeirHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOutletWeirHeight.Size = new System.Drawing.Size(115, 13));
			this.lblOutletWeirHeight.TabIndex = 13;
			this.lblOutletWeirHeight.Tag = "LBL_TRAY_INPUT";
			this.lblOutletWeirHeight.Text = "&Outlet Weir Height [...]:";
			this.lblOutletWeirHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtCOffCenterOut.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCOffCenterOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCOffCenterOut.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCOffCenterOut.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCOffCenterOut.Location = new System.Drawing.Point(621, 268));
			this.txtCOffCenterOut.Name = "txtCOffCenterOut";
			this.txtCOffCenterOut.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCOffCenterOut.Size = new System.Drawing.Size(42, 17));
			this.txtCOffCenterOut.TabIndex = 57;
			this.txtCOffCenterOut.Text = "N/A";
			this.txtCOffCenterIn.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCOffCenterIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCOffCenterIn.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCOffCenterIn.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCOffCenterIn.Location = new System.Drawing.Point(577, 268));
			this.txtCOffCenterIn.Name = "txtCOffCenterIn";
			this.txtCOffCenterIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCOffCenterIn.Size = new System.Drawing.Size(42, 17));
			this.txtCOffCenterIn.TabIndex = 56;
			this.txtCOffCenterIn.Text = "N/A";
			this.txtCCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCCenter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCCenter.Location = new System.Drawing.Point(534, 268));
			this.txtCCenter.Name = "txtCCenter";
			this.txtCCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCCenter.Size = new System.Drawing.Size(42, 17));
			this.txtCCenter.TabIndex = 55;
			this.txtCCenter.Text = "N/A";
			this.txtCSide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCSide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCSide.Location = new System.Drawing.Point(491, 268));
			this.txtCSide.Name = "txtCSide";
			this.txtCSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCSide.Size = new System.Drawing.Size(42, 17));
			this.txtCSide.TabIndex = 54;
			this.txtCSide.Text = "N/A";
			this.txtBOffCenterOut.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBOffCenterOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBOffCenterOut.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBOffCenterOut.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBOffCenterOut.Location = new System.Drawing.Point(621, 233));
			this.txtBOffCenterOut.Name = "txtBOffCenterOut";
			this.txtBOffCenterOut.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBOffCenterOut.Size = new System.Drawing.Size(42, 17));
			this.txtBOffCenterOut.TabIndex = 47;
			this.txtBOffCenterOut.Text = "N/A";
			this.txtBOffCenterIn.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBOffCenterIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBOffCenterIn.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBOffCenterIn.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBOffCenterIn.Location = new System.Drawing.Point(577, 233));
			this.txtBOffCenterIn.Name = "txtBOffCenterIn";
			this.txtBOffCenterIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBOffCenterIn.Size = new System.Drawing.Size(42, 17));
			this.txtBOffCenterIn.TabIndex = 46;
			this.txtBOffCenterIn.Text = "N/A";
			this.txtBCenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBCenter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBCenter.Location = new System.Drawing.Point(534, 233));
			this.txtBCenter.Name = "txtBCenter";
			this.txtBCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBCenter.Size = new System.Drawing.Size(42, 17));
			this.txtBCenter.TabIndex = 45;
			this.txtBCenter.Text = "N/A";
			this.txtBSide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBSide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBSide.Location = new System.Drawing.Point(491, 233));
			this.txtBSide.Name = "txtBSide";
			this.txtBSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBSide.Size = new System.Drawing.Size(42, 17));
			this.txtBSide.TabIndex = 44;
			this.txtBSide.Text = "N/A";
			this.txtAOffCenterOut.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtAOffCenterOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtAOffCenterOut.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtAOffCenterOut.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtAOffCenterOut.Location = new System.Drawing.Point(621, 198));
			this.txtAOffCenterOut.Name = "txtAOffCenterOut";
			this.txtAOffCenterOut.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtAOffCenterOut.Size = new System.Drawing.Size(42, 17));
			this.txtAOffCenterOut.TabIndex = 37;
			this.txtAOffCenterOut.Text = "N/A";
			this.txtAOffCenterIn.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtAOffCenterIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtAOffCenterIn.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtAOffCenterIn.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtAOffCenterIn.Location = new System.Drawing.Point(577, 198));
			this.txtAOffCenterIn.Name = "txtAOffCenterIn";
			this.txtAOffCenterIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtAOffCenterIn.Size = new System.Drawing.Size(42, 17));
			this.txtAOffCenterIn.TabIndex = 36;
			this.txtAOffCenterIn.Text = "N/A";
			this.txtACenter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtACenter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtACenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtACenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtACenter.Location = new System.Drawing.Point(534, 198));
			this.txtACenter.Name = "txtACenter";
			this.txtACenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtACenter.Size = new System.Drawing.Size(42, 17));
			this.txtACenter.TabIndex = 35;
			this.txtACenter.Text = "N/A";
			this.txtASide.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtASide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtASide.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtASide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtASide.Location = new System.Drawing.Point(491, 198));
			this.txtASide.Name = "txtASide";
			this.txtASide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtASide.Size = new System.Drawing.Size(42, 17));
			this.txtASide.TabIndex = 34;
			this.txtASide.Text = "N/A";
			this.lblDistanceCLtoWall.BackColor = System.Drawing.SystemColors.Control;
			this.lblDistanceCLtoWall.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDistanceCLtoWall.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDistanceCLtoWall.Location = new System.Drawing.Point(386, 123));
			this.lblDistanceCLtoWall.Name = "lblDistanceCLtoWall";
			this.lblDistanceCLtoWall.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDistanceCLtoWall.Size = new System.Drawing.Size(201, 19));
			this.lblDistanceCLtoWall.TabIndex = 21;
			this.lblDistanceCLtoWall.Text = "&Distance C/L to tower wall [...]:";
			this.lblDistanceCLtoWall.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblInOut.AutoSize = true;
			this.lblInOut.BackColor = System.Drawing.SystemColors.Control;
			this.lblInOut.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblInOut.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblInOut.Location = new System.Drawing.Point(576, 24));
			this.lblInOut.Name = "lblInOut";
			this.lblInOut.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblInOut.Size = new System.Drawing.Size(93, 13));
			this.lblInOut.TabIndex = 4;
			this.lblInOut.Text = "inboard   outboard";
			this.lblC.AutoSize = true;
			this.lblC.BackColor = System.Drawing.SystemColors.Control;
			this.lblC.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblC.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblC.Location = new System.Drawing.Point(441, 268));
			this.lblC.Name = "lblC";
			this.lblC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblC.Size = new System.Drawing.Size(35, 13));
			this.lblC.TabIndex = 53;
			this.lblC.Tag = "LBL_TRAY_INPUT";
			this.lblC.Text = "C [...]:";
			this.lblC.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblB.AutoSize = true;
			this.lblB.BackColor = System.Drawing.SystemColors.Control;
			this.lblB.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblB.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblB.Location = new System.Drawing.Point(423, 233));
			this.lblB.Name = "lblB";
			this.lblB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblB.Size = new System.Drawing.Size(53, 13));
			this.lblB.TabIndex = 43;
			this.lblB.Tag = "LBL_TRAY_INPUT";
			this.lblB.Text = "B top [...]:";
			this.lblB.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblBoltBarLength.AutoSize = true;
			this.lblBoltBarLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblBoltBarLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBoltBarLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBoltBarLength.Location = new System.Drawing.Point(340, 157));
			this.lblBoltBarLength.Name = "lblBoltBarLength";
			this.lblBoltBarLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBoltBarLength.Size = new System.Drawing.Size(136, 13));
			this.lblBoltBarLength.TabIndex = 23;
			this.lblBoltBarLength.Tag = "LBL_TRAY_INPUT";
			this.lblBoltBarLength.Text = "Bolting Bar &Length  top [...]:";
			this.lblBoltBarLength.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblA.AutoSize = true;
			this.lblA.BackColor = System.Drawing.SystemColors.Control;
			this.lblA.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblA.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblA.Location = new System.Drawing.Point(423, 198));
			this.lblA.Name = "lblA";
			this.lblA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblA.Size = new System.Drawing.Size(53, 13));
			this.lblA.TabIndex = 33;
			this.lblA.Tag = "LBL_TRAY_INPUT";
			this.lblA.Text = "A top [...]:";
			this.lblA.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblOffCenter.AutoSize = true;
			this.lblOffCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOffCenter.Location = new System.Drawing.Point(597, 8));
			this.lblOffCenter.Name = "lblOffCenter";
			this.lblOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOffCenter.Size = new System.Drawing.Size(43, 13));
			this.lblOffCenter.TabIndex = 1;
			this.lblOffCenter.Text = "Off-Cntr";
			this.lblOffCenter.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblCenter.AutoSize = true;
			this.lblCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCenter.Location = new System.Drawing.Point(534, 24));
			this.lblCenter.Name = "lblCenter";
			this.lblCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCenter.Size = new System.Drawing.Size(38, 13));
			this.lblCenter.TabIndex = 3;
			this.lblCenter.Text = "Center";
			this.lblSide.AutoSize = true;
			this.lblSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSide.Location = new System.Drawing.Point(494, 24));
			this.lblSide.Name = "lblSide";
			this.lblSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSide.Size = new System.Drawing.Size(28, 13));
			this.lblSide.TabIndex = 2;
			this.lblSide.Text = "Side";
			this.lblDcClearanceHeight.AutoSize = true;
			this.lblDcClearanceHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcClearanceHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcClearanceHeight.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcClearanceHeight.Location = new System.Drawing.Point(366, 102));
			this.lblDcClearanceHeight.Name = "lblDcClearanceHeight";
			this.lblDcClearanceHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcClearanceHeight.Size = new System.Drawing.Size(110, 13));
			this.lblDcClearanceHeight.TabIndex = 17;
			this.lblDcClearanceHeight.Tag = "LBL_TRAY_INPUT";
			this.lblDcClearanceHeight.Text = "Clearance &Height [...]:";
			this.lblDcClearanceHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDCTopWidth.AutoSize = true;
			this.lblDCTopWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCTopWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCTopWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCTopWidth.Location = new System.Drawing.Point(398, 48));
			this.lblDCTopWidth.Name = "lblDCTopWidth";
			this.lblDCTopWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCTopWidth.Size = new System.Drawing.Size(78, 13));
			this.lblDCTopWidth.TabIndex = 5;
			this.lblDCTopWidth.Tag = "LBL_TRAY_INPUT";
			this.lblDCTopWidth.Text = "&Top Width [...]:";
			this.lblDCTopWidth.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDcBottomWidth.AutoSize = true;
			this.lblDcBottomWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcBottomWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcBottomWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcBottomWidth.Location = new System.Drawing.Point(384, 66));
			this.lblDcBottomWidth.Name = "lblDcBottomWidth";
			this.lblDcBottomWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcBottomWidth.Size = new System.Drawing.Size(92, 13));
			this.lblDcBottomWidth.TabIndex = 9;
			this.lblDcBottomWidth.Tag = "LBL_TRAY_INPUT";
			this.lblDcBottomWidth.Text = "&Bottom Width [...]:";
			this.lblDcBottomWidth.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblTitel.BackColor = System.Drawing.SystemColors.Control;
			this.lblTitel.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTitel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTitel.Location = new System.Drawing.Point(330, 8));
			this.lblTitel.Name = "lblTitel";
			this.lblTitel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTitel.Size = new System.Drawing.Size(169, 17));
			this.lblTitel.TabIndex = 0;
			this.lblTitel.Text = "Existing DC Dimensions:";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.txtBoltBarLengthOffCenterOutBtm.AcceptsReturn = true;
			this.txtBoltBarLengthOffCenterOutBtm.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthOffCenterOutBtm.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthOffCenterOutBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthOffCenterOutBtm.Location = new System.Drawing.Point(621, 173));
			this.txtBoltBarLengthOffCenterOutBtm.MaxLength = 20;
			this.txtBoltBarLengthOffCenterOutBtm.Name = "txtBoltBarLengthOffCenterOutBtm";
			this.txtBoltBarLengthOffCenterOutBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthOffCenterOutBtm.Size = new System.Drawing.Size(42, 20));
			this.txtBoltBarLengthOffCenterOutBtm.TabIndex = 32;
			this.txtBoltBarLengthOffCenterOutBtm.Text = "N/A";
			this.txtBoltBarLengthSideBtm.AcceptsReturn = true;
			this.txtBoltBarLengthSideBtm.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthSideBtm.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthSideBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthSideBtm.Location = new System.Drawing.Point(491, 173));
			this.txtBoltBarLengthSideBtm.MaxLength = 20;
			this.txtBoltBarLengthSideBtm.Name = "txtBoltBarLengthSideBtm";
			this.txtBoltBarLengthSideBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthSideBtm.Size = new System.Drawing.Size(43, 20));
			this.txtBoltBarLengthSideBtm.TabIndex = 29;
			this.txtBoltBarLengthSideBtm.Text = "N/A";
			this.txtBoltBarLengthCenterBtm.AcceptsReturn = true;
			this.txtBoltBarLengthCenterBtm.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthCenterBtm.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthCenterBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthCenterBtm.Location = new System.Drawing.Point(534, 173));
			this.txtBoltBarLengthCenterBtm.MaxLength = 20;
			this.txtBoltBarLengthCenterBtm.Name = "txtBoltBarLengthCenterBtm";
			this.txtBoltBarLengthCenterBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthCenterBtm.Size = new System.Drawing.Size(43, 20));
			this.txtBoltBarLengthCenterBtm.TabIndex = 30;
			this.txtBoltBarLengthCenterBtm.Text = "N/A";
			this.txtBoltBarLengthOffCenterInBtm.AcceptsReturn = true;
			this.txtBoltBarLengthOffCenterInBtm.BackColor = System.Drawing.SystemColors.Window;
			this.txtBoltBarLengthOffCenterInBtm.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtBoltBarLengthOffCenterInBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBoltBarLengthOffCenterInBtm.Location = new System.Drawing.Point(577, 173));
			this.txtBoltBarLengthOffCenterInBtm.MaxLength = 20;
			this.txtBoltBarLengthOffCenterInBtm.Name = "txtBoltBarLengthOffCenterInBtm";
			this.txtBoltBarLengthOffCenterInBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBoltBarLengthOffCenterInBtm.Size = new System.Drawing.Size(42, 20));
			this.txtBoltBarLengthOffCenterInBtm.TabIndex = 31;
			this.txtBoltBarLengthOffCenterInBtm.Text = "N/A";
			this.lblBoltBarLengthBtm.AutoSize = true;
			this.lblBoltBarLengthBtm.BackColor = System.Drawing.SystemColors.Control;
			this.lblBoltBarLengthBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBoltBarLengthBtm.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBoltBarLengthBtm.Location = new System.Drawing.Point(323, 176));
			this.lblBoltBarLengthBtm.Name = "lblBoltBarLengthBtm";
			this.lblBoltBarLengthBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBoltBarLengthBtm.Size = new System.Drawing.Size(153, 13));
			this.lblBoltBarLengthBtm.TabIndex = 28;
			this.lblBoltBarLengthBtm.Tag = "LBL_TRAY_INPUT";
			this.lblBoltBarLengthBtm.Text = "Bolting Bar Length  bottom [...]:";
			this.lblBoltBarLengthBtm.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtAOffCenterOutBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtAOffCenterOutBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtAOffCenterOutBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtAOffCenterOutBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtAOffCenterOutBtm.Location = new System.Drawing.Point(621, 214));
			this.txtAOffCenterOutBtm.Name = "txtAOffCenterOutBtm";
			this.txtAOffCenterOutBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtAOffCenterOutBtm.Size = new System.Drawing.Size(42, 17));
			this.txtAOffCenterOutBtm.TabIndex = 42;
			this.txtAOffCenterOutBtm.Text = "N/A";
			this.txtAOffCenterInBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtAOffCenterInBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtAOffCenterInBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtAOffCenterInBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtAOffCenterInBtm.Location = new System.Drawing.Point(577, 214));
			this.txtAOffCenterInBtm.Name = "txtAOffCenterInBtm";
			this.txtAOffCenterInBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtAOffCenterInBtm.Size = new System.Drawing.Size(42, 17));
			this.txtAOffCenterInBtm.TabIndex = 41;
			this.txtAOffCenterInBtm.Text = "N/A";
			this.txtACenterBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtACenterBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtACenterBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtACenterBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtACenterBtm.Location = new System.Drawing.Point(534, 214));
			this.txtACenterBtm.Name = "txtACenterBtm";
			this.txtACenterBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtACenterBtm.Size = new System.Drawing.Size(42, 17));
			this.txtACenterBtm.TabIndex = 40;
			this.txtACenterBtm.Text = "N/A";
			this.txtASideBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtASideBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtASideBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtASideBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtASideBtm.Location = new System.Drawing.Point(491, 214));
			this.txtASideBtm.Name = "txtASideBtm";
			this.txtASideBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtASideBtm.Size = new System.Drawing.Size(42, 17));
			this.txtASideBtm.TabIndex = 39;
			this.txtASideBtm.Text = "N/A";
			this.lblABtm.AutoSize = true;
			this.lblABtm.BackColor = System.Drawing.SystemColors.Control;
			this.lblABtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblABtm.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblABtm.Location = new System.Drawing.Point(406, 214));
			this.lblABtm.Name = "lblABtm";
			this.lblABtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblABtm.Size = new System.Drawing.Size(70, 13));
			this.lblABtm.TabIndex = 38;
			this.lblABtm.Tag = "LBL_TRAY_INPUT";
			this.lblABtm.Text = "A bottom [...]:";
			this.lblABtm.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtBOffCenterOutBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBOffCenterOutBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBOffCenterOutBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBOffCenterOutBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBOffCenterOutBtm.Location = new System.Drawing.Point(621, 249));
			this.txtBOffCenterOutBtm.Name = "txtBOffCenterOutBtm";
			this.txtBOffCenterOutBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBOffCenterOutBtm.Size = new System.Drawing.Size(42, 17));
			this.txtBOffCenterOutBtm.TabIndex = 52;
			this.txtBOffCenterOutBtm.Text = "N/A";
			this.txtBOffCenterInBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBOffCenterInBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBOffCenterInBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBOffCenterInBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBOffCenterInBtm.Location = new System.Drawing.Point(577, 249));
			this.txtBOffCenterInBtm.Name = "txtBOffCenterInBtm";
			this.txtBOffCenterInBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBOffCenterInBtm.Size = new System.Drawing.Size(42, 17));
			this.txtBOffCenterInBtm.TabIndex = 51;
			this.txtBOffCenterInBtm.Text = "N/A";
			this.txtBCenterBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBCenterBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBCenterBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBCenterBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBCenterBtm.Location = new System.Drawing.Point(534, 249));
			this.txtBCenterBtm.Name = "txtBCenterBtm";
			this.txtBCenterBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBCenterBtm.Size = new System.Drawing.Size(42, 17));
			this.txtBCenterBtm.TabIndex = 50;
			this.txtBCenterBtm.Text = "N/A";
			this.txtBSideBtm.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBSideBtm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBSideBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBSideBtm.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBSideBtm.Location = new System.Drawing.Point(491, 249));
			this.txtBSideBtm.Name = "txtBSideBtm";
			this.txtBSideBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBSideBtm.Size = new System.Drawing.Size(42, 17));
			this.txtBSideBtm.TabIndex = 49;
			this.txtBSideBtm.Text = "N/A";
			this.lblBBtm.AutoSize = true;
			this.lblBBtm.BackColor = System.Drawing.SystemColors.Control;
			this.lblBBtm.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBBtm.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBBtm.Location = new System.Drawing.Point(406, 249));
			this.lblBBtm.Name = "lblBBtm";
			this.lblBBtm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBBtm.Size = new System.Drawing.Size(70, 13));
			this.lblBBtm.TabIndex = 48;
			this.lblBBtm.Tag = "LBL_TRAY_INPUT";
			this.lblBBtm.Text = "B bottom [...]:";
			this.lblBBtm.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmdResetDefaults.BackColor = System.Drawing.SystemColors.Control;
			this.cmdResetDefaults.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdResetDefaults.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdResetDefaults.Location = new System.Drawing.Point(324, 293));
			this.cmdResetDefaults.Name = "cmdResetDefaults";
			this.cmdResetDefaults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdResetDefaults.Size = new System.Drawing.Size(152, 25));
			this.cmdResetDefaults.TabIndex = 60;
			this.cmdResetDefaults.Text = "Reset BoltingBar Defaults";
			this.cmdResetDefaults.UseVisualStyleBackColor = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(672, 332));
			this.ControlBox = false;
			this.Controls.Add(this.cmdResetDefaults);
			this.Controls.Add(this.txtBOffCenterOutBtm);
			this.Controls.Add(this.txtBOffCenterInBtm);
			this.Controls.Add(this.txtBCenterBtm);
			this.Controls.Add(this.txtBSideBtm);
			this.Controls.Add(this.lblBBtm);
			this.Controls.Add(this.txtAOffCenterOutBtm);
			this.Controls.Add(this.txtAOffCenterInBtm);
			this.Controls.Add(this.txtACenterBtm);
			this.Controls.Add(this.txtASideBtm);
			this.Controls.Add(this.lblABtm);
			this.Controls.Add(this.txtBoltBarLengthOffCenterOutBtm);
			this.Controls.Add(this.txtBoltBarLengthSideBtm);
			this.Controls.Add(this.txtBoltBarLengthCenterBtm);
			this.Controls.Add(this.txtBoltBarLengthOffCenterInBtm);
			this.Controls.Add(this.lblBoltBarLengthBtm);
			this.Controls.Add(this.txtOutletWeirHeightCenter);
			this.Controls.Add(this.txtOutletWeirHeightSide);
			this.Controls.Add(this.txtOutletWeirHeightOffCenter);
			this.Controls.Add(this.picZBars);
			this.Controls.Add(this.txtDistanceCLtoWall);
			this.Controls.Add(this.txtBoltBarLengthOffCenterOut);
			this.Controls.Add(this.cmdOk);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.txtBoltBarLengthSide);
			this.Controls.Add(this.txtBoltBarLengthCenter);
			this.Controls.Add(this.txtBoltBarLengthOffCenterIn);
			this.Controls.Add(this.txtDCUnderflowClearanceSide);
			this.Controls.Add(this.txtDCTopWidthSide);
			this.Controls.Add(this.txtDCUnderflowClearanceCenter);
			this.Controls.Add(this.txtDCTopWidthCenter);
			this.Controls.Add(this.txtDCTopWidthOffCenter);
			this.Controls.Add(this.txtDCBottomWithOffCenter);
			this.Controls.Add(this.txtDCUnderflowClearanceOffCenter);
			this.Controls.Add(this.txtDCBottomWithSide);
			this.Controls.Add(this.txtDCBottomWithCenter);
			this.Controls.Add(this.lblOutletWeirHeight);
			this.Controls.Add(this.txtCOffCenterOut);
			this.Controls.Add(this.txtCOffCenterIn);
			this.Controls.Add(this.txtCCenter);
			this.Controls.Add(this.txtCSide);
			this.Controls.Add(this.txtBOffCenterOut);
			this.Controls.Add(this.txtBOffCenterIn);
			this.Controls.Add(this.txtBCenter);
			this.Controls.Add(this.txtBSide);
			this.Controls.Add(this.txtAOffCenterOut);
			this.Controls.Add(this.txtAOffCenterIn);
			this.Controls.Add(this.txtACenter);
			this.Controls.Add(this.txtASide);
			this.Controls.Add(this.lblDistanceCLtoWall);
			this.Controls.Add(this.lblInOut);
			this.Controls.Add(this.lblC);
			this.Controls.Add(this.lblB);
			this.Controls.Add(this.lblBoltBarLength);
			this.Controls.Add(this.lblA);
			this.Controls.Add(this.lblOffCenter);
			this.Controls.Add(this.lblCenter);
			this.Controls.Add(this.lblSide);
			this.Controls.Add(this.lblDcClearanceHeight);
			this.Controls.Add(this.lblDCTopWidth);
			this.Controls.Add(this.lblDcBottomWidth);
			this.Controls.Add(this.lblTitel);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmZBarDesign";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Z-Bar Design";
			((System.ComponentModel.ISupportInitialize)this.picZBars).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmZBarDesign(CZBar aZBar, CBoolValue aCanceled, CTrayGeometry aTrayGeometry)
		{
			base.FormClosing += frmZBarDesign_FormClosing;
			base.FormClosed += frmZBarDesign_FormClosed;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			FormInit();
			mCanceled = aCanceled;
			mZBar = aZBar;
			mTrayGeometry = aTrayGeometry;
			mNumberOfPasses = mTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			InitComponents();
			DoCalculation();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void ShowDialog(IWin32Window owner)
		{
			base.ShowDialog(owner);
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
		}

		internal new void Show()
		{
			base.Show();
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mZBar.ValidateMandatoryData(mNumberOfPasses))
			{
				Interaction.MsgBox("You have to provide all the values when setting a Z-Bar.");
				return;
			}
			mZBar.ZBarSet.RawValue = true;
			mCanceled.RawValue = false;
			Close();
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			mCanceled.RawValue = true;
			Close();
		}

		private void FormInit()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void frmZBarDesign_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
			else
			{
				mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			}
		}

		private void frmZBarDesign_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mZBar = null;
			mCanceled = null;
			DisposeGuiElements();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void DisposeGuiElements()
		{
			ClassExtensions.DisposeIfNotNothing(mOldDCTopWidthSideGUI);
			mOldDCTopWidthSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCTopWidthCenterGUI);
			mOldDCTopWidthCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCTopWidthOffCenterGUI);
			mOldDCTopWidthOffCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCBtmWidthSideGUI);
			mOldDCBtmWidthSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCBtmWidthCenterGUI);
			mOldDCBtmWidthCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCBtmWidthOffCenterGUI);
			mOldDCBtmWidthOffCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCOutletWeirHgtSideGUI);
			mOldDCOutletWeirHgtSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCOutletWeirHgtCenterGUI);
			mOldDCOutletWeirHgtCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCOutletWeirHgtOffCenterGUI);
			mOldDCOutletWeirHgtOffCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCClearanceSideGUI);
			mOldDCClearanceSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCClearanceCenterGUI);
			mOldDCClearanceCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOldDCClearanceOffCenterGUI);
			mOldDCClearanceOffCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthSideGUI);
			mBoltBarLengthSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthCenterGUI);
			mBoltBarLengthCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthOffCenterInGUI);
			mBoltBarLengthOffCenterInGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthOffCenterOutGUI);
			mBoltBarLengthOffCenterOutGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthSideBtmGUI);
			mBoltBarLengthSideBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthCenterBtmGUI);
			mBoltBarLengthCenterBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthOffCenterInBtmGUI);
			mBoltBarLengthOffCenterInBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBoltBarLengthOffCenterOutBtmGUI);
			mBoltBarLengthOffCenterOutBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mDistCLtoWallGUI);
			mDistCLtoWallGUI = null;
			ClassExtensions.DisposeIfNotNothing(mASideGUI);
			mASideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mACenterGUI);
			mACenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mAOffCenterInGUI);
			mAOffCenterInGUI = null;
			ClassExtensions.DisposeIfNotNothing(mAOffCenterOutGUI);
			mAOffCenterOutGUI = null;
			ClassExtensions.DisposeIfNotNothing(mASideBtmGUI);
			mASideBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mACenterBtmGUI);
			mACenterBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mAOffCenterInBtmGUI);
			mAOffCenterInBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mAOffCenterOutBtmGUI);
			mAOffCenterOutBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBSideGUI);
			mBSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBCenterGUI);
			mBCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBOffCenterInGUI);
			mBOffCenterInGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBOffCenterOutGUI);
			mBOffCenterOutGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBSideBtmGUI);
			mBSideBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBCenterBtmGUI);
			mBCenterBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBOffCenterInBtmGUI);
			mBOffCenterInBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mBOffCenterOutBtmGUI);
			mBOffCenterOutBtmGUI = null;
			ClassExtensions.DisposeIfNotNothing(mCSideGUI);
			mCSideGUI = null;
			ClassExtensions.DisposeIfNotNothing(mCCenterGUI);
			mCCenterGUI = null;
			ClassExtensions.DisposeIfNotNothing(mCOffCenterInGUI);
			mCOffCenterInGUI = null;
			ClassExtensions.DisposeIfNotNothing(mCOffCenterOutGUI);
			mCOffCenterOutGUI = null;
		}

		private void InitComponents()
		{
			DisposeGuiElements();
			mOldDCTopWidthSideGUI = new CGUIValue();
			mOldDCTopWidthCenterGUI = new CGUIValue();
			mOldDCTopWidthOffCenterGUI = new CGUIValue();
			mOldDCBtmWidthSideGUI = new CGUIValue();
			mOldDCBtmWidthCenterGUI = new CGUIValue();
			mOldDCBtmWidthOffCenterGUI = new CGUIValue();
			mOldDCOutletWeirHgtSideGUI = new CGUIValue();
			mOldDCOutletWeirHgtCenterGUI = new CGUIValue();
			mOldDCOutletWeirHgtOffCenterGUI = new CGUIValue();
			mOldDCClearanceSideGUI = new CGUIValue();
			mOldDCClearanceCenterGUI = new CGUIValue();
			mOldDCClearanceOffCenterGUI = new CGUIValue();
			mBoltBarLengthSideGUI = new CGUIValue();
			mBoltBarLengthCenterGUI = new CGUIValue();
			mBoltBarLengthOffCenterInGUI = new CGUIValue();
			mBoltBarLengthOffCenterOutGUI = new CGUIValue();
			mBoltBarLengthSideBtmGUI = new CGUIValue();
			mBoltBarLengthCenterBtmGUI = new CGUIValue();
			mBoltBarLengthOffCenterInBtmGUI = new CGUIValue();
			mBoltBarLengthOffCenterOutBtmGUI = new CGUIValue();
			mDistCLtoWallGUI = new CGUIValue();
			mASideGUI = new CGUIValue();
			mACenterGUI = new CGUIValue();
			mAOffCenterInGUI = new CGUIValue();
			mAOffCenterOutGUI = new CGUIValue();
			mASideBtmGUI = new CGUIValue();
			mACenterBtmGUI = new CGUIValue();
			mAOffCenterInBtmGUI = new CGUIValue();
			mAOffCenterOutBtmGUI = new CGUIValue();
			mBSideGUI = new CGUIValue();
			mBCenterGUI = new CGUIValue();
			mBOffCenterInGUI = new CGUIValue();
			mBOffCenterOutGUI = new CGUIValue();
			mBSideBtmGUI = new CGUIValue();
			mBCenterBtmGUI = new CGUIValue();
			mBOffCenterInBtmGUI = new CGUIValue();
			mBOffCenterOutBtmGUI = new CGUIValue();
			mCSideGUI = new CGUIValue();
			mCCenterGUI = new CGUIValue();
			mCOffCenterInGUI = new CGUIValue();
			mCOffCenterOutGUI = new CGUIValue();
			CZBar cZBar = mZBar;
			mDistCLtoWallGUI.Init(cZBar.OldDCCenterLineToWall, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectUnitTypeLabel(lblDistanceCLtoWall);
			mOldDCTopWidthSideGUI.Init(cZBar.OldDCTopWidthSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthSide, txtBox_Leave).ConnectUnitTypeLabel(lblDCTopWidth);
			mOldDCBtmWidthSideGUI.Init(cZBar.OldDCBtmWidthSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithSide, txtBox_Leave).ConnectUnitTypeLabel(lblDcBottomWidth);
			mOldDCOutletWeirHgtSideGUI.Init(cZBar.OldDCOutletWeirHeightSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOutletWeirHeightSide, txtBox_Leave).ConnectUnitTypeLabel(lblOutletWeirHeight);
			mOldDCClearanceSideGUI.Init(cZBar.OldDCClearanceSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceSide, txtBox_Leave).ConnectUnitTypeLabel(lblDcClearanceHeight);
			mBoltBarLengthSideGUI.Init(cZBar.BoltBarLengthSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthSide, txtBox_Leave).ConnectUnitTypeLabel(lblBoltBarLength);
			mBoltBarLengthSideBtmGUI.Init(cZBar.BoltBarLengthSideBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthSideBtm, txtBox_Leave).ConnectUnitTypeLabel(lblBoltBarLengthBtm);
			mASideGUI.Init(cZBar.ASide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtASide).ConnectUnitTypeLabel(lblA);
			mASideBtmGUI.Init(cZBar.ASideBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtASideBtm).ConnectUnitTypeLabel(lblABtm);
			mBSideGUI.Init(cZBar.BSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBSide).ConnectUnitTypeLabel(lblB);
			mBSideBtmGUI.Init(cZBar.BSideBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBSideBtm).ConnectUnitTypeLabel(lblBBtm);
			mCSideGUI.Init(cZBar.CSide, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCSide).ConnectUnitTypeLabel(lblC);
			if ((mNumberOfPasses == 2) | (mNumberOfPasses == 4))
			{
				mOldDCTopWidthCenterGUI.Init(cZBar.OldDCTopWidthCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthCenter, txtBox_Leave);
				mOldDCBtmWidthCenterGUI.Init(cZBar.OldDCBtmWidthCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithCenter, txtBox_Leave);
				mOldDCOutletWeirHgtCenterGUI.Init(cZBar.OldDCOutletWeirHeightCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOutletWeirHeightCenter, txtBox_Leave);
				mOldDCClearanceCenterGUI.Init(cZBar.OldDCClearanceCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceCenter, txtBox_Leave);
				mBoltBarLengthCenterGUI.Init(cZBar.BoltBarLengthCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthCenter, txtBox_Leave);
				mBoltBarLengthCenterBtmGUI.Init(cZBar.BoltBarLengthCenterBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthCenterBtm, txtBox_Leave);
				mACenterGUI.Init(cZBar.ACenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtACenter);
				mACenterBtmGUI.Init(cZBar.ACenterBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtACenterBtm);
				mBCenterGUI.Init(cZBar.BCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBCenter);
				mBCenterBtmGUI.Init(cZBar.BCenterBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBCenterBtm);
				mCCenterGUI.Init(cZBar.CCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCCenter);
			}
			if ((mNumberOfPasses == 3) | (mNumberOfPasses == 4))
			{
				mOldDCTopWidthOffCenterGUI.Init(cZBar.OldDCTopWidthOffCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCTopWidthOffCenter, txtBox_Leave);
				mOldDCBtmWidthOffCenterGUI.Init(cZBar.OldDCBtmWidthOffCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCBottomWithOffCenter, txtBox_Leave);
				mOldDCOutletWeirHgtOffCenterGUI.Init(cZBar.OldDCOutletWeirHeightOffCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOutletWeirHeightOffCenter, txtBox_Leave);
				mOldDCClearanceOffCenterGUI.Init(cZBar.OldDCClearanceOffCenter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCUnderflowClearanceOffCenter, txtBox_Leave);
				mBoltBarLengthOffCenterInGUI.Init(cZBar.BoltBarLengthOffCenterIn, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthOffCenterIn, txtBox_Leave);
				mBoltBarLengthOffCenterInBtmGUI.Init(cZBar.BoltBarLengthOffCenterInBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthOffCenterInBtm, txtBox_Leave);
				mBoltBarLengthOffCenterOutGUI.Init(cZBar.BoltBarLengthOffCenterOut, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthOffCenterOut, txtBox_Leave);
				mBoltBarLengthOffCenterOutBtmGUI.Init(cZBar.BoltBarLengthOffCenterOutBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtBoltBarLengthOffCenterOutBtm, txtBox_Leave);
				mDistCLtoWallGUI.ConnectTextBox(txtDistanceCLtoWall, txtBox_Leave);
				mAOffCenterInGUI.Init(cZBar.AOffCenterIn, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtAOffCenterIn);
				mAOffCenterInBtmGUI.Init(cZBar.AOffCenterInBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtAOffCenterInBtm);
				mAOffCenterOutGUI.Init(cZBar.AOffCenterOut, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtAOffCenterOut);
				mAOffCenterOutBtmGUI.Init(cZBar.AOffCenterOutBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtAOffCenterOutBtm);
				mBOffCenterInGUI.Init(cZBar.BOffCenterIn, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBOffCenterIn);
				mBOffCenterInBtmGUI.Init(cZBar.BOffCenterInBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBOffCenterInBtm);
				mBOffCenterOutGUI.Init(cZBar.BOffCenterOut, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBOffCenterOut);
				mBOffCenterOutBtmGUI.Init(cZBar.BOffCenterOutBtm, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtBOffCenterOutBtm);
				mCOffCenterInGUI.Init(cZBar.COffCenterIn, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCOffCenterIn);
				mCOffCenterOutGUI.Init(cZBar.COffCenterOut, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtCOffCenterOut);
			}
			if ((mNumberOfPasses == 2) | (mNumberOfPasses == 1))
			{
				txtDCTopWidthOffCenter.Enabled = false;
				txtDCBottomWithOffCenter.Enabled = false;
				txtOutletWeirHeightOffCenter.Enabled = false;
				txtDCUnderflowClearanceOffCenter.Enabled = false;
				txtBoltBarLengthOffCenterIn.Enabled = false;
				txtBoltBarLengthOffCenterOut.Enabled = false;
				txtBoltBarLengthOffCenterInBtm.Enabled = false;
				txtBoltBarLengthOffCenterOutBtm.Enabled = false;
				txtDistanceCLtoWall.Enabled = false;
				txtAOffCenterIn.Enabled = false;
				txtAOffCenterInBtm.Enabled = false;
				txtAOffCenterOut.Enabled = false;
				txtAOffCenterOutBtm.Enabled = false;
				txtBOffCenterIn.Enabled = false;
				txtBOffCenterInBtm.Enabled = false;
				txtBOffCenterOut.Enabled = false;
				txtBOffCenterOutBtm.Enabled = false;
				txtCOffCenterIn.Enabled = false;
				txtCOffCenterOut.Enabled = false;
			}
			if ((mNumberOfPasses == 3) | (mNumberOfPasses == 1))
			{
				txtDCTopWidthCenter.Enabled = false;
				txtDCBottomWithCenter.Enabled = false;
				txtOutletWeirHeightCenter.Enabled = false;
				txtDCUnderflowClearanceCenter.Enabled = false;
				txtBoltBarLengthCenter.Enabled = false;
				txtBoltBarLengthCenterBtm.Enabled = false;
				txtACenter.Enabled = false;
				txtACenterBtm.Enabled = false;
				txtBCenter.Enabled = false;
				txtBCenterBtm.Enabled = false;
				txtCCenter.Enabled = false;
			}
			cZBar = null;
		}

		private void DoCalculation()
		{
			mZBar.RecalculateAbcForPasses(mNumberOfPasses);
			cmdOk.Enabled = mZBar.ValidateMandatoryData(mNumberOfPasses);
		}

		private void txtBox_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void picZBars_Paint(object sender, PaintEventArgs e)
		{
			double aRadius = Conversions.ToDouble(Operators.SubtractObject(Operators.DivideObject(Interaction.IIf(picZBars.Height < picZBars.Width, picZBars.Height, picZBars.Width), 2), 6));
			mdlDraw.DrawZBarGraph(e.Graphics, aRadius, 3.0, 3.0, 1.0, drawBW: false);
		}

		private void cmdResetDefaults_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show($"This will reset all the bolting bar lengths to their default values.{Environment.NewLine}Proceed?", "Reset Defaults", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				mZBar.SetBoltingBarDefaults(mTrayGeometry, aSetAlways: true);
				DoCalculation();
			}
		}
	}
}
