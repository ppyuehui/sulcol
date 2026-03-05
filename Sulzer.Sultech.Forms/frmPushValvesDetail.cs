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
	public class frmPushValvesDetail : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cmdDefaults")]
		private Button _cmdDefaults;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("fraControlElementPushValves")]
		private Panel _fraControlElementPushValves;

		[AccessedThroughProperty("cboPushValveType")]
		private ComboBox _cboPushValveType;

		[AccessedThroughProperty("cboPushValveLift")]
		private ComboBox _cboPushValveLift;

		[AccessedThroughProperty("lblPushValves")]
		private Label _lblPushValves;

		[AccessedThroughProperty("lblPushValveLift")]
		private Label _lblPushValveLift;

		[AccessedThroughProperty("pnlBottons")]
		private Panel _pnlBottons;

		[AccessedThroughProperty("pnlData")]
		private Panel _pnlData;

		[AccessedThroughProperty("lblArrangement")]
		private Label _lblArrangement;

		[AccessedThroughProperty("lblConstrictionFactorZone4")]
		private Label _lblConstrictionFactorZone4;

		[AccessedThroughProperty("lblConstrictionFactorZone2")]
		private Label _lblConstrictionFactorZone2;

		[AccessedThroughProperty("lblConstrictionFactor")]
		private Label _lblConstrictionFactor;

		[AccessedThroughProperty("lblValvesPanelDZone6")]
		private Label _lblValvesPanelDZone6;

		[AccessedThroughProperty("lblValvesPanelCZone6")]
		private Label _lblValvesPanelCZone6;

		[AccessedThroughProperty("lblValvesPanelBZone6")]
		private Label _lblValvesPanelBZone6;

		[AccessedThroughProperty("lblValvesPanelAZone6")]
		private Label _lblValvesPanelAZone6;

		[AccessedThroughProperty("chkZone6Active")]
		private CheckBox _chkZone6Active;

		[AccessedThroughProperty("lblValvesPanelDZone5")]
		private Label _lblValvesPanelDZone5;

		[AccessedThroughProperty("lblValvesPanelCZone5")]
		private Label _lblValvesPanelCZone5;

		[AccessedThroughProperty("lblValvesPanelBZone5")]
		private Label _lblValvesPanelBZone5;

		[AccessedThroughProperty("lblValvesPanelAZone5")]
		private Label _lblValvesPanelAZone5;

		[AccessedThroughProperty("chkZone5Active")]
		private CheckBox _chkZone5Active;

		[AccessedThroughProperty("lblValvesPanelDZone4")]
		private Label _lblValvesPanelDZone4;

		[AccessedThroughProperty("lblValvesPanelCZone4")]
		private Label _lblValvesPanelCZone4;

		[AccessedThroughProperty("lblValvesPanelBZone4")]
		private Label _lblValvesPanelBZone4;

		[AccessedThroughProperty("lblValvesPanelAZone4")]
		private Label _lblValvesPanelAZone4;

		[AccessedThroughProperty("chkZone4Active")]
		private CheckBox _chkZone4Active;

		[AccessedThroughProperty("lblValvesPanelDZone3")]
		private Label _lblValvesPanelDZone3;

		[AccessedThroughProperty("lblValvesPanelCZone3")]
		private Label _lblValvesPanelCZone3;

		[AccessedThroughProperty("lblValvesPanelBZone3")]
		private Label _lblValvesPanelBZone3;

		[AccessedThroughProperty("lblValvesPanelAZone3")]
		private Label _lblValvesPanelAZone3;

		[AccessedThroughProperty("chkZone3Active")]
		private CheckBox _chkZone3Active;

		[AccessedThroughProperty("lblValvesPanelDZone2")]
		private Label _lblValvesPanelDZone2;

		[AccessedThroughProperty("lblValvesPanelCZone2")]
		private Label _lblValvesPanelCZone2;

		[AccessedThroughProperty("lblValvesPanelBZone2")]
		private Label _lblValvesPanelBZone2;

		[AccessedThroughProperty("lblValvesPanelAZone2")]
		private Label _lblValvesPanelAZone2;

		[AccessedThroughProperty("chkZone2Active")]
		private CheckBox _chkZone2Active;

		[AccessedThroughProperty("lblValvesPanelDZone1")]
		private Label _lblValvesPanelDZone1;

		[AccessedThroughProperty("lblValvesPanelCZone1")]
		private Label _lblValvesPanelCZone1;

		[AccessedThroughProperty("lblValvesPanelBZone1")]
		private Label _lblValvesPanelBZone1;

		[AccessedThroughProperty("lblValvesPanelAZone1")]
		private Label _lblValvesPanelAZone1;

		[AccessedThroughProperty("chkZone1Active")]
		private CheckBox _chkZone1Active;

		[AccessedThroughProperty("lblPanelD")]
		private Label _lblPanelD;

		[AccessedThroughProperty("lblPanelC")]
		private Label _lblPanelC;

		[AccessedThroughProperty("lblPanelB")]
		private Label _lblPanelB;

		[AccessedThroughProperty("lblPanelA")]
		private Label _lblPanelA;

		[AccessedThroughProperty("lblNumberPerPanel")]
		private Label _lblNumberPerPanel;

		[AccessedThroughProperty("lblActive")]
		private Label _lblActive;

		[AccessedThroughProperty("lblZone")]
		private Label _lblZone;

		[AccessedThroughProperty("cboArrangement")]
		private ComboBox _cboArrangement;

		[AccessedThroughProperty("picPushValves")]
		private PictureBox _picPushValves;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("cmdResetValveCounts")]
		private Button _cmdResetValveCounts;

		[AccessedThroughProperty("lblValveCounts")]
		private Label _lblValveCounts;

		private bool mInitializing;

		private CBoolValue mCanceled;

		private CFlowEnhancers mFlowEnhancers;

		private CTrayGeometry mTrayGeometry;

		private IErrorHandlerStrategy mErrorHandler;

		private PushValvesCalculator mCalculator;

		private CIntegerGuiValue mPanelAZone1Gui;

		private CIntegerGuiValue mPanelBZone1Gui;

		private CIntegerGuiValue mPanelCZone1Gui;

		private CIntegerGuiValue mPanelDZone1Gui;

		private CIntegerGuiValue mPanelAZone2Gui;

		private CIntegerGuiValue mPanelBZone2Gui;

		private CIntegerGuiValue mPanelCZone2Gui;

		private CIntegerGuiValue mPanelDZone2Gui;

		private CIntegerGuiValue mPanelAZone3Gui;

		private CIntegerGuiValue mPanelBZone3Gui;

		private CIntegerGuiValue mPanelCZone3Gui;

		private CIntegerGuiValue mPanelDZone3Gui;

		private CIntegerGuiValue mPanelAZone4Gui;

		private CIntegerGuiValue mPanelBZone4Gui;

		private CIntegerGuiValue mPanelCZone4Gui;

		private CIntegerGuiValue mPanelDZone4Gui;

		private CIntegerGuiValue mPanelAZone5Gui;

		private CIntegerGuiValue mPanelBZone5Gui;

		private CIntegerGuiValue mPanelCZone5Gui;

		private CIntegerGuiValue mPanelDZone5Gui;

		private CIntegerGuiValue mPanelAZone6Gui;

		private CIntegerGuiValue mPanelBZone6Gui;

		private CIntegerGuiValue mPanelCZone6Gui;

		private CIntegerGuiValue mPanelDZone6Gui;

		private CStringGuiValue mZone3PvArrangementGui;

		private CGUIValue mConstrictionFactorZone2Gui;

		private CGUIValue mConstrictionFactorZone4Gui;

		private CStringGuiValue mPushValveTypeGui;

		private CGUIValue mPushValveLiftGui;

		private CBoolGuiValue mZone1ActiveGui;

		private CBoolGuiValue mZone2ActiveGui;

		private CBoolGuiValue mZone3ActiveGui;

		private CBoolGuiValue mZone4ActiveGui;

		private CBoolGuiValue mZone5ActiveGui;

		private CBoolGuiValue mZone6ActiveGui;

		internal virtual Button cmdDefaults
		{
			get
			{
				return _cmdDefaults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDefaults_Click;
				if (_cmdDefaults != null)
				{
					_cmdDefaults.Click -= value2;
				}
				_cmdDefaults = value;
				if (_cmdDefaults != null)
				{
					_cmdDefaults.Click += value2;
				}
			}
		}

		internal virtual Button cmdCancel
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

		internal virtual Button cmdOK
		{
			get
			{
				return _cmdOK;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOK_Click;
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

		public virtual Panel fraControlElementPushValves
		{
			get
			{
				return _fraControlElementPushValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraControlElementPushValves = value;
			}
		}

		public virtual ComboBox cboPushValveType
		{
			get
			{
				return _cboPushValveType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboPushValveType = value;
			}
		}

		public virtual ComboBox cboPushValveLift
		{
			get
			{
				return _cboPushValveLift;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboPushValveLift = value;
			}
		}

		public virtual Label lblPushValves
		{
			get
			{
				return _lblPushValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPushValves = value;
			}
		}

		public virtual Label lblPushValveLift
		{
			get
			{
				return _lblPushValveLift;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPushValveLift = value;
			}
		}

		internal virtual Panel pnlBottons
		{
			get
			{
				return _pnlBottons;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBottons = value;
			}
		}

		internal virtual Panel pnlData
		{
			get
			{
				return _pnlData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlData = value;
			}
		}

		internal virtual Label lblArrangement
		{
			get
			{
				return _lblArrangement;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblArrangement = value;
			}
		}

		internal virtual Label lblConstrictionFactorZone4
		{
			get
			{
				return _lblConstrictionFactorZone4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblConstrictionFactorZone4 = value;
			}
		}

		internal virtual Label lblConstrictionFactorZone2
		{
			get
			{
				return _lblConstrictionFactorZone2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblConstrictionFactorZone2 = value;
			}
		}

		internal virtual Label lblConstrictionFactor
		{
			get
			{
				return _lblConstrictionFactor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblConstrictionFactor = value;
			}
		}

		public virtual Label lblValvesPanelDZone6
		{
			get
			{
				return _lblValvesPanelDZone6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone6 = value;
			}
		}

		public virtual Label lblValvesPanelCZone6
		{
			get
			{
				return _lblValvesPanelCZone6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone6 = value;
			}
		}

		public virtual Label lblValvesPanelBZone6
		{
			get
			{
				return _lblValvesPanelBZone6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone6 = value;
			}
		}

		public virtual Label lblValvesPanelAZone6
		{
			get
			{
				return _lblValvesPanelAZone6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone6 = value;
			}
		}

		internal virtual CheckBox chkZone6Active
		{
			get
			{
				return _chkZone6Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone6Active = value;
			}
		}

		public virtual Label lblValvesPanelDZone5
		{
			get
			{
				return _lblValvesPanelDZone5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone5 = value;
			}
		}

		public virtual Label lblValvesPanelCZone5
		{
			get
			{
				return _lblValvesPanelCZone5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone5 = value;
			}
		}

		public virtual Label lblValvesPanelBZone5
		{
			get
			{
				return _lblValvesPanelBZone5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone5 = value;
			}
		}

		public virtual Label lblValvesPanelAZone5
		{
			get
			{
				return _lblValvesPanelAZone5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone5 = value;
			}
		}

		internal virtual CheckBox chkZone5Active
		{
			get
			{
				return _chkZone5Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone5Active = value;
			}
		}

		public virtual Label lblValvesPanelDZone4
		{
			get
			{
				return _lblValvesPanelDZone4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone4 = value;
			}
		}

		public virtual Label lblValvesPanelCZone4
		{
			get
			{
				return _lblValvesPanelCZone4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone4 = value;
			}
		}

		public virtual Label lblValvesPanelBZone4
		{
			get
			{
				return _lblValvesPanelBZone4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone4 = value;
			}
		}

		public virtual Label lblValvesPanelAZone4
		{
			get
			{
				return _lblValvesPanelAZone4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone4 = value;
			}
		}

		internal virtual CheckBox chkZone4Active
		{
			get
			{
				return _chkZone4Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone4Active = value;
			}
		}

		public virtual Label lblValvesPanelDZone3
		{
			get
			{
				return _lblValvesPanelDZone3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone3 = value;
			}
		}

		public virtual Label lblValvesPanelCZone3
		{
			get
			{
				return _lblValvesPanelCZone3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone3 = value;
			}
		}

		public virtual Label lblValvesPanelBZone3
		{
			get
			{
				return _lblValvesPanelBZone3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone3 = value;
			}
		}

		public virtual Label lblValvesPanelAZone3
		{
			get
			{
				return _lblValvesPanelAZone3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone3 = value;
			}
		}

		internal virtual CheckBox chkZone3Active
		{
			get
			{
				return _chkZone3Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone3Active = value;
			}
		}

		public virtual Label lblValvesPanelDZone2
		{
			get
			{
				return _lblValvesPanelDZone2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone2 = value;
			}
		}

		public virtual Label lblValvesPanelCZone2
		{
			get
			{
				return _lblValvesPanelCZone2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone2 = value;
			}
		}

		public virtual Label lblValvesPanelBZone2
		{
			get
			{
				return _lblValvesPanelBZone2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone2 = value;
			}
		}

		public virtual Label lblValvesPanelAZone2
		{
			get
			{
				return _lblValvesPanelAZone2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone2 = value;
			}
		}

		internal virtual CheckBox chkZone2Active
		{
			get
			{
				return _chkZone2Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone2Active = value;
			}
		}

		public virtual Label lblValvesPanelDZone1
		{
			get
			{
				return _lblValvesPanelDZone1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelDZone1 = value;
			}
		}

		public virtual Label lblValvesPanelCZone1
		{
			get
			{
				return _lblValvesPanelCZone1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelCZone1 = value;
			}
		}

		public virtual Label lblValvesPanelBZone1
		{
			get
			{
				return _lblValvesPanelBZone1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelBZone1 = value;
			}
		}

		public virtual Label lblValvesPanelAZone1
		{
			get
			{
				return _lblValvesPanelAZone1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValvesPanelAZone1 = value;
			}
		}

		internal virtual CheckBox chkZone1Active
		{
			get
			{
				return _chkZone1Active;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkZone1Active = value;
			}
		}

		internal virtual Label lblPanelD
		{
			get
			{
				return _lblPanelD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPanelD = value;
			}
		}

		internal virtual Label lblPanelC
		{
			get
			{
				return _lblPanelC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPanelC = value;
			}
		}

		internal virtual Label lblPanelB
		{
			get
			{
				return _lblPanelB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPanelB = value;
			}
		}

		internal virtual Label lblPanelA
		{
			get
			{
				return _lblPanelA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPanelA = value;
			}
		}

		internal virtual Label lblNumberPerPanel
		{
			get
			{
				return _lblNumberPerPanel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberPerPanel = value;
			}
		}

		internal virtual Label lblActive
		{
			get
			{
				return _lblActive;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblActive = value;
			}
		}

		internal virtual Label lblZone
		{
			get
			{
				return _lblZone;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblZone = value;
			}
		}

		internal virtual ComboBox cboArrangement
		{
			get
			{
				return _cboArrangement;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboArrangement = value;
			}
		}

		internal virtual PictureBox picPushValves
		{
			get
			{
				return _picPushValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler value2 = picPushValves_Paint;
				if (_picPushValves != null)
				{
					_picPushValves.Paint -= value2;
				}
				_picPushValves = value;
				if (_picPushValves != null)
				{
					_picPushValves.Paint += value2;
				}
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

		internal virtual Button cmdResetValveCounts
		{
			get
			{
				return _cmdResetValveCounts;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdResetValveCounts_Click;
				if (_cmdResetValveCounts != null)
				{
					_cmdResetValveCounts.Click -= value2;
				}
				_cmdResetValveCounts = value;
				if (_cmdResetValveCounts != null)
				{
					_cmdResetValveCounts.Click += value2;
				}
			}
		}

		internal virtual Label lblValveCounts
		{
			get
			{
				return _lblValveCounts;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValveCounts = value;
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					DisposeGuiValues();
					ClassExtensions.DisposeIfNotNothing(mErrorHandler);
					mErrorHandler = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.cmdDefaults = new System.Windows.Forms.Button();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOK = new System.Windows.Forms.Button();
			this.fraControlElementPushValves = new System.Windows.Forms.Panel();
			this.cboPushValveType = new System.Windows.Forms.ComboBox();
			this.cboPushValveLift = new System.Windows.Forms.ComboBox();
			this.lblPushValves = new System.Windows.Forms.Label();
			this.lblPushValveLift = new System.Windows.Forms.Label();
			this.pnlBottons = new System.Windows.Forms.Panel();
			this.cmdResetValveCounts = new System.Windows.Forms.Button();
			this.pnlData = new System.Windows.Forms.Panel();
			this.lblValveCounts = new System.Windows.Forms.Label();
			this.lblArrangement = new System.Windows.Forms.Label();
			this.lblConstrictionFactorZone4 = new System.Windows.Forms.Label();
			this.lblConstrictionFactorZone2 = new System.Windows.Forms.Label();
			this.lblConstrictionFactor = new System.Windows.Forms.Label();
			this.lblValvesPanelDZone6 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone6 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone6 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone6 = new System.Windows.Forms.Label();
			this.chkZone6Active = new System.Windows.Forms.CheckBox();
			this.lblValvesPanelDZone5 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone5 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone5 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone5 = new System.Windows.Forms.Label();
			this.chkZone5Active = new System.Windows.Forms.CheckBox();
			this.lblValvesPanelDZone4 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone4 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone4 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone4 = new System.Windows.Forms.Label();
			this.chkZone4Active = new System.Windows.Forms.CheckBox();
			this.lblValvesPanelDZone3 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone3 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone3 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone3 = new System.Windows.Forms.Label();
			this.chkZone3Active = new System.Windows.Forms.CheckBox();
			this.lblValvesPanelDZone2 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone2 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone2 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone2 = new System.Windows.Forms.Label();
			this.chkZone2Active = new System.Windows.Forms.CheckBox();
			this.lblValvesPanelDZone1 = new System.Windows.Forms.Label();
			this.lblValvesPanelCZone1 = new System.Windows.Forms.Label();
			this.lblValvesPanelBZone1 = new System.Windows.Forms.Label();
			this.lblValvesPanelAZone1 = new System.Windows.Forms.Label();
			this.chkZone1Active = new System.Windows.Forms.CheckBox();
			this.lblPanelD = new System.Windows.Forms.Label();
			this.lblPanelC = new System.Windows.Forms.Label();
			this.lblPanelB = new System.Windows.Forms.Label();
			this.lblPanelA = new System.Windows.Forms.Label();
			this.lblNumberPerPanel = new System.Windows.Forms.Label();
			this.lblActive = new System.Windows.Forms.Label();
			this.lblZone = new System.Windows.Forms.Label();
			this.cboArrangement = new System.Windows.Forms.ComboBox();
			this.picPushValves = new System.Windows.Forms.PictureBox();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraControlElementPushValves.SuspendLayout();
			this.pnlBottons.SuspendLayout();
			this.pnlData.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picPushValves).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			System.Drawing.Point point2 = (this.cmdDefaults.Location = new System.Drawing.Point(6, 12));
			this.cmdDefaults.Name = "cmdDefaults";
			System.Drawing.Size size2 = (this.cmdDefaults.Size = new System.Drawing.Size(86, 22));
			this.cmdDefaults.TabIndex = 0;
			this.cmdDefaults.Text = "Reset defaults";
			this.cmdDefaults.UseVisualStyleBackColor = true;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(256, 12));
			this.cmdCancel.Name = "cmdCancel";
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(86, 22));
			this.cmdCancel.TabIndex = 2;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(348, 12));
			this.cmdOK.Name = "cmdOK";
			size2 = (this.cmdOK.Size = new System.Drawing.Size(86, 22));
			this.cmdOK.TabIndex = 3;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.fraControlElementPushValves.BackColor = System.Drawing.SystemColors.Control;
			this.fraControlElementPushValves.Controls.Add(this.cboPushValveType);
			this.fraControlElementPushValves.Controls.Add(this.cboPushValveLift);
			this.fraControlElementPushValves.Controls.Add(this.lblPushValves);
			this.fraControlElementPushValves.Controls.Add(this.lblPushValveLift);
			this.fraControlElementPushValves.Dock = System.Windows.Forms.DockStyle.Top;
			this.fraControlElementPushValves.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraControlElementPushValves.Location = new System.Drawing.Point(247, 0));
			this.fraControlElementPushValves.Name = "fraControlElementPushValves";
			this.fraControlElementPushValves.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraControlElementPushValves.Size = new System.Drawing.Size(437, 47));
			this.fraControlElementPushValves.TabIndex = 0;
			this.cboPushValveType.BackColor = System.Drawing.SystemColors.Window;
			this.cboPushValveType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboPushValveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPushValveType.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboPushValveType.Items.AddRange(new object[4] { "MMPV", "MPV", "NONE", "SPV" });
			point2 = (this.cboPushValveType.Location = new System.Drawing.Point(95, 11));
			this.cboPushValveType.Name = "cboPushValveType";
			this.cboPushValveType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboPushValveType.Size = new System.Drawing.Size(79, 21));
			this.cboPushValveType.Sorted = true;
			this.cboPushValveType.TabIndex = 1;
			this.cboPushValveLift.BackColor = System.Drawing.SystemColors.Window;
			this.cboPushValveLift.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboPushValveLift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPushValveLift.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboPushValveLift.Location = new System.Drawing.Point(242, 11));
			this.cboPushValveLift.Name = "cboPushValveLift";
			this.cboPushValveLift.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboPushValveLift.Size = new System.Drawing.Size(81, 21));
			this.cboPushValveLift.Sorted = true;
			this.cboPushValveLift.TabIndex = 3;
			this.lblPushValves.BackColor = System.Drawing.SystemColors.Control;
			this.lblPushValves.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPushValves.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPushValves.Location = new System.Drawing.Point(12, 14));
			this.lblPushValves.Name = "lblPushValves";
			this.lblPushValves.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPushValves.Size = new System.Drawing.Size(81, 17));
			this.lblPushValves.TabIndex = 0;
			this.lblPushValves.Text = "Push Valves:";
			this.lblPushValves.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblPushValveLift.AutoSize = true;
			this.lblPushValveLift.BackColor = System.Drawing.SystemColors.Control;
			this.lblPushValveLift.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPushValveLift.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPushValveLift.Location = new System.Drawing.Point(180, 14));
			this.lblPushValveLift.Name = "lblPushValveLift";
			this.lblPushValveLift.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPushValveLift.Size = new System.Drawing.Size(39, 13));
			this.lblPushValveLift.TabIndex = 2;
			this.lblPushValveLift.Text = "Lift [...]";
			this.pnlBottons.Controls.Add(this.cmdResetValveCounts);
			this.pnlBottons.Controls.Add(this.cmdOK);
			this.pnlBottons.Controls.Add(this.cmdCancel);
			this.pnlBottons.Controls.Add(this.cmdDefaults);
			this.pnlBottons.Dock = System.Windows.Forms.DockStyle.Bottom;
			point2 = (this.pnlBottons.Location = new System.Drawing.Point(247, 232));
			this.pnlBottons.Name = "pnlBottons";
			size2 = (this.pnlBottons.Size = new System.Drawing.Size(437, 47));
			this.pnlBottons.TabIndex = 2;
			point2 = (this.cmdResetValveCounts.Location = new System.Drawing.Point(98, 12));
			this.cmdResetValveCounts.Name = "cmdResetValveCounts";
			size2 = (this.cmdResetValveCounts.Size = new System.Drawing.Size(115, 22));
			this.cmdResetValveCounts.TabIndex = 1;
			this.cmdResetValveCounts.Text = "Reset valve counts";
			this.cmdResetValveCounts.UseVisualStyleBackColor = true;
			this.pnlData.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.pnlData.Controls.Add(this.lblValveCounts);
			this.pnlData.Controls.Add(this.lblArrangement);
			this.pnlData.Controls.Add(this.lblConstrictionFactorZone4);
			this.pnlData.Controls.Add(this.lblConstrictionFactorZone2);
			this.pnlData.Controls.Add(this.lblConstrictionFactor);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone6);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone6);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone6);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone6);
			this.pnlData.Controls.Add(this.chkZone6Active);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone5);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone5);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone5);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone5);
			this.pnlData.Controls.Add(this.chkZone5Active);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone4);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone4);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone4);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone4);
			this.pnlData.Controls.Add(this.chkZone4Active);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone3);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone3);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone3);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone3);
			this.pnlData.Controls.Add(this.chkZone3Active);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone2);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone2);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone2);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone2);
			this.pnlData.Controls.Add(this.chkZone2Active);
			this.pnlData.Controls.Add(this.lblValvesPanelDZone1);
			this.pnlData.Controls.Add(this.lblValvesPanelCZone1);
			this.pnlData.Controls.Add(this.lblValvesPanelBZone1);
			this.pnlData.Controls.Add(this.lblValvesPanelAZone1);
			this.pnlData.Controls.Add(this.chkZone1Active);
			this.pnlData.Controls.Add(this.lblPanelD);
			this.pnlData.Controls.Add(this.lblPanelC);
			this.pnlData.Controls.Add(this.lblPanelB);
			this.pnlData.Controls.Add(this.lblPanelA);
			this.pnlData.Controls.Add(this.lblNumberPerPanel);
			this.pnlData.Controls.Add(this.lblActive);
			this.pnlData.Controls.Add(this.lblZone);
			this.pnlData.Controls.Add(this.cboArrangement);
			this.pnlData.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.pnlData.Location = new System.Drawing.Point(247, 47));
			size2 = (this.pnlData.MinimumSize = new System.Drawing.Size(440, 154));
			this.pnlData.Name = "pnlData";
			size2 = (this.pnlData.Size = new System.Drawing.Size(440, 185));
			this.pnlData.TabIndex = 1;
			this.lblValveCounts.AutoSize = true;
			this.lblValveCounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
			point2 = (this.lblValveCounts.Location = new System.Drawing.Point(15, 12));
			this.lblValveCounts.Name = "lblValveCounts";
			size2 = (this.lblValveCounts.Size = new System.Drawing.Size(72, 13));
			this.lblValveCounts.TabIndex = 0;
			this.lblValveCounts.Text = "Valve counts:";
			this.lblArrangement.AutoSize = true;
			point2 = (this.lblArrangement.Location = new System.Drawing.Point(357, 28));
			this.lblArrangement.Name = "lblArrangement";
			size2 = (this.lblArrangement.Size = new System.Drawing.Size(67, 13));
			this.lblArrangement.TabIndex = 9;
			this.lblArrangement.Text = "Arrangement";
			this.lblConstrictionFactorZone4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			point2 = (this.lblConstrictionFactorZone4.Location = new System.Drawing.Point(291, 95));
			this.lblConstrictionFactorZone4.Name = "lblConstrictionFactorZone4";
			size2 = (this.lblConstrictionFactorZone4.Size = new System.Drawing.Size(60, 17));
			this.lblConstrictionFactorZone4.TabIndex = 32;
			this.lblConstrictionFactorZone4.Text = "0.550";
			this.lblConstrictionFactorZone4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblConstrictionFactorZone2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			point2 = (this.lblConstrictionFactorZone2.Location = new System.Drawing.Point(291, 61));
			this.lblConstrictionFactorZone2.Name = "lblConstrictionFactorZone2";
			size2 = (this.lblConstrictionFactorZone2.Size = new System.Drawing.Size(60, 17));
			this.lblConstrictionFactorZone2.TabIndex = 20;
			this.lblConstrictionFactorZone2.Text = "0.550";
			this.lblConstrictionFactorZone2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			point2 = (this.lblConstrictionFactor.Location = new System.Drawing.Point(287, 28));
			this.lblConstrictionFactor.Name = "lblConstrictionFactor";
			size2 = (this.lblConstrictionFactor.Size = new System.Drawing.Size(71, 33));
			this.lblConstrictionFactor.TabIndex = 8;
			this.lblConstrictionFactor.Text = "Constriction factor SDC";
			this.lblValvesPanelDZone6.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelDZone6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone6.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone6.Enabled = false;
			this.lblValvesPanelDZone6.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone6.Location = new System.Drawing.Point(242, 129));
			this.lblValvesPanelDZone6.Name = "lblValvesPanelDZone6";
			this.lblValvesPanelDZone6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone6.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone6.TabIndex = 42;
			this.lblValvesPanelDZone6.Text = "N/A";
			this.lblValvesPanelDZone6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone6.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelCZone6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone6.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone6.Enabled = false;
			this.lblValvesPanelCZone6.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone6.Location = new System.Drawing.Point(193, 129));
			this.lblValvesPanelCZone6.Name = "lblValvesPanelCZone6";
			this.lblValvesPanelCZone6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone6.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone6.TabIndex = 41;
			this.lblValvesPanelCZone6.Text = "N/A";
			this.lblValvesPanelCZone6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone6.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelBZone6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone6.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone6.Enabled = false;
			this.lblValvesPanelBZone6.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone6.Location = new System.Drawing.Point(144, 129));
			this.lblValvesPanelBZone6.Name = "lblValvesPanelBZone6";
			this.lblValvesPanelBZone6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone6.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone6.TabIndex = 40;
			this.lblValvesPanelBZone6.Text = "N/A";
			this.lblValvesPanelBZone6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone6.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelAZone6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone6.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone6.Enabled = false;
			this.lblValvesPanelAZone6.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone6.Location = new System.Drawing.Point(95, 129));
			this.lblValvesPanelAZone6.Name = "lblValvesPanelAZone6";
			this.lblValvesPanelAZone6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone6.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone6.TabIndex = 39;
			this.lblValvesPanelAZone6.Text = "N/A";
			this.lblValvesPanelAZone6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone6Active.AutoSize = true;
			point2 = (this.chkZone6Active.Location = new System.Drawing.Point(15, 129));
			this.chkZone6Active.Name = "chkZone6Active";
			size2 = (this.chkZone6Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone6Active.TabIndex = 38;
			this.chkZone6Active.Text = "          6";
			this.chkZone6Active.UseVisualStyleBackColor = true;
			this.lblValvesPanelDZone5.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelDZone5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone5.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone5.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone5.Location = new System.Drawing.Point(242, 112));
			this.lblValvesPanelDZone5.Name = "lblValvesPanelDZone5";
			this.lblValvesPanelDZone5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone5.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone5.TabIndex = 37;
			this.lblValvesPanelDZone5.Text = "70";
			this.lblValvesPanelDZone5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone5.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelCZone5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone5.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone5.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone5.Location = new System.Drawing.Point(193, 112));
			this.lblValvesPanelCZone5.Name = "lblValvesPanelCZone5";
			this.lblValvesPanelCZone5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone5.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone5.TabIndex = 36;
			this.lblValvesPanelCZone5.Text = "0";
			this.lblValvesPanelCZone5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone5.BackColor = System.Drawing.Color.Honeydew;
			this.lblValvesPanelBZone5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone5.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone5.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone5.Location = new System.Drawing.Point(144, 112));
			this.lblValvesPanelBZone5.Name = "lblValvesPanelBZone5";
			this.lblValvesPanelBZone5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone5.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone5.TabIndex = 35;
			this.lblValvesPanelBZone5.Text = "58";
			this.lblValvesPanelBZone5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone5.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelAZone5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone5.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone5.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone5.Location = new System.Drawing.Point(95, 112));
			this.lblValvesPanelAZone5.Name = "lblValvesPanelAZone5";
			this.lblValvesPanelAZone5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone5.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone5.TabIndex = 34;
			this.lblValvesPanelAZone5.Text = "54";
			this.lblValvesPanelAZone5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone5Active.AutoSize = true;
			this.chkZone5Active.Checked = true;
			this.chkZone5Active.CheckState = System.Windows.Forms.CheckState.Checked;
			point2 = (this.chkZone5Active.Location = new System.Drawing.Point(15, 112));
			this.chkZone5Active.Name = "chkZone5Active";
			size2 = (this.chkZone5Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone5Active.TabIndex = 33;
			this.chkZone5Active.Text = "          5";
			this.chkZone5Active.UseVisualStyleBackColor = true;
			this.lblValvesPanelDZone4.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelDZone4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone4.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone4.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone4.Location = new System.Drawing.Point(242, 95));
			this.lblValvesPanelDZone4.Name = "lblValvesPanelDZone4";
			this.lblValvesPanelDZone4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone4.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone4.TabIndex = 31;
			this.lblValvesPanelDZone4.Text = "0";
			this.lblValvesPanelDZone4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone4.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelCZone4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone4.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone4.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone4.Location = new System.Drawing.Point(193, 95));
			this.lblValvesPanelCZone4.Name = "lblValvesPanelCZone4";
			this.lblValvesPanelCZone4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone4.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone4.TabIndex = 30;
			this.lblValvesPanelCZone4.Text = "0";
			this.lblValvesPanelCZone4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone4.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelBZone4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone4.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone4.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone4.Location = new System.Drawing.Point(144, 95));
			this.lblValvesPanelBZone4.Name = "lblValvesPanelBZone4";
			this.lblValvesPanelBZone4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone4.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone4.TabIndex = 29;
			this.lblValvesPanelBZone4.Text = "0";
			this.lblValvesPanelBZone4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone4.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelAZone4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone4.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone4.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone4.Location = new System.Drawing.Point(95, 95));
			this.lblValvesPanelAZone4.Name = "lblValvesPanelAZone4";
			this.lblValvesPanelAZone4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone4.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone4.TabIndex = 28;
			this.lblValvesPanelAZone4.Text = "8";
			this.lblValvesPanelAZone4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone4Active.AutoSize = true;
			this.chkZone4Active.Checked = true;
			this.chkZone4Active.CheckState = System.Windows.Forms.CheckState.Checked;
			point2 = (this.chkZone4Active.Location = new System.Drawing.Point(15, 95));
			this.chkZone4Active.Name = "chkZone4Active";
			size2 = (this.chkZone4Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone4Active.TabIndex = 27;
			this.chkZone4Active.Text = "          4";
			this.chkZone4Active.UseVisualStyleBackColor = true;
			this.lblValvesPanelDZone3.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelDZone3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone3.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone3.Enabled = false;
			this.lblValvesPanelDZone3.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone3.Location = new System.Drawing.Point(242, 78));
			this.lblValvesPanelDZone3.Name = "lblValvesPanelDZone3";
			this.lblValvesPanelDZone3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone3.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone3.TabIndex = 25;
			this.lblValvesPanelDZone3.Text = "N/A";
			this.lblValvesPanelDZone3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone3.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelCZone3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone3.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone3.Enabled = false;
			this.lblValvesPanelCZone3.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone3.Location = new System.Drawing.Point(193, 78));
			this.lblValvesPanelCZone3.Name = "lblValvesPanelCZone3";
			this.lblValvesPanelCZone3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone3.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone3.TabIndex = 24;
			this.lblValvesPanelCZone3.Text = "N/A";
			this.lblValvesPanelCZone3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone3.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelBZone3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone3.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone3.Enabled = false;
			this.lblValvesPanelBZone3.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone3.Location = new System.Drawing.Point(144, 78));
			this.lblValvesPanelBZone3.Name = "lblValvesPanelBZone3";
			this.lblValvesPanelBZone3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone3.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone3.TabIndex = 23;
			this.lblValvesPanelBZone3.Text = "N/A";
			this.lblValvesPanelBZone3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone3.BackColor = System.Drawing.SystemColors.Control;
			this.lblValvesPanelAZone3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone3.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone3.Enabled = false;
			this.lblValvesPanelAZone3.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone3.Location = new System.Drawing.Point(95, 78));
			this.lblValvesPanelAZone3.Name = "lblValvesPanelAZone3";
			this.lblValvesPanelAZone3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone3.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone3.TabIndex = 22;
			this.lblValvesPanelAZone3.Text = "N/A";
			this.lblValvesPanelAZone3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone3Active.AutoSize = true;
			point2 = (this.chkZone3Active.Location = new System.Drawing.Point(15, 78));
			this.chkZone3Active.Name = "chkZone3Active";
			size2 = (this.chkZone3Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone3Active.TabIndex = 21;
			this.chkZone3Active.Text = "          3";
			this.chkZone3Active.UseVisualStyleBackColor = true;
			this.lblValvesPanelDZone2.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelDZone2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone2.Location = new System.Drawing.Point(242, 61));
			this.lblValvesPanelDZone2.Name = "lblValvesPanelDZone2";
			this.lblValvesPanelDZone2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone2.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone2.TabIndex = 19;
			this.lblValvesPanelDZone2.Text = "0";
			this.lblValvesPanelDZone2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone2.BackColor = System.Drawing.Color.Honeydew;
			this.lblValvesPanelCZone2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone2.Location = new System.Drawing.Point(193, 61));
			this.lblValvesPanelCZone2.Name = "lblValvesPanelCZone2";
			this.lblValvesPanelCZone2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone2.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone2.TabIndex = 18;
			this.lblValvesPanelCZone2.Text = "7";
			this.lblValvesPanelCZone2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone2.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelBZone2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone2.Location = new System.Drawing.Point(144, 61));
			this.lblValvesPanelBZone2.Name = "lblValvesPanelBZone2";
			this.lblValvesPanelBZone2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone2.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone2.TabIndex = 17;
			this.lblValvesPanelBZone2.Text = "0";
			this.lblValvesPanelBZone2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone2.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelAZone2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone2.Location = new System.Drawing.Point(95, 61));
			this.lblValvesPanelAZone2.Name = "lblValvesPanelAZone2";
			this.lblValvesPanelAZone2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone2.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone2.TabIndex = 16;
			this.lblValvesPanelAZone2.Text = "0";
			this.lblValvesPanelAZone2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone2Active.AutoSize = true;
			this.chkZone2Active.Checked = true;
			this.chkZone2Active.CheckState = System.Windows.Forms.CheckState.Checked;
			point2 = (this.chkZone2Active.Location = new System.Drawing.Point(15, 61));
			this.chkZone2Active.Name = "chkZone2Active";
			size2 = (this.chkZone2Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone2Active.TabIndex = 15;
			this.chkZone2Active.Text = "          2";
			this.chkZone2Active.UseVisualStyleBackColor = true;
			this.lblValvesPanelDZone1.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelDZone1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelDZone1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelDZone1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelDZone1.Location = new System.Drawing.Point(242, 44));
			this.lblValvesPanelDZone1.Name = "lblValvesPanelDZone1";
			this.lblValvesPanelDZone1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelDZone1.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelDZone1.TabIndex = 14;
			this.lblValvesPanelDZone1.Text = "0";
			this.lblValvesPanelDZone1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelCZone1.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelCZone1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelCZone1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelCZone1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelCZone1.Location = new System.Drawing.Point(193, 44));
			this.lblValvesPanelCZone1.Name = "lblValvesPanelCZone1";
			this.lblValvesPanelCZone1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelCZone1.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelCZone1.TabIndex = 13;
			this.lblValvesPanelCZone1.Text = "0";
			this.lblValvesPanelCZone1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelBZone1.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelBZone1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelBZone1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelBZone1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelBZone1.Location = new System.Drawing.Point(144, 44));
			this.lblValvesPanelBZone1.Name = "lblValvesPanelBZone1";
			this.lblValvesPanelBZone1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelBZone1.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelBZone1.TabIndex = 12;
			this.lblValvesPanelBZone1.Text = "0";
			this.lblValvesPanelBZone1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblValvesPanelAZone1.BackColor = System.Drawing.Color.NavajoWhite;
			this.lblValvesPanelAZone1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValvesPanelAZone1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValvesPanelAZone1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblValvesPanelAZone1.Location = new System.Drawing.Point(95, 44));
			this.lblValvesPanelAZone1.Name = "lblValvesPanelAZone1";
			this.lblValvesPanelAZone1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblValvesPanelAZone1.Size = new System.Drawing.Size(43, 17));
			this.lblValvesPanelAZone1.TabIndex = 11;
			this.lblValvesPanelAZone1.Text = "15";
			this.lblValvesPanelAZone1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkZone1Active.AutoSize = true;
			this.chkZone1Active.Checked = true;
			this.chkZone1Active.CheckState = System.Windows.Forms.CheckState.Checked;
			point2 = (this.chkZone1Active.Location = new System.Drawing.Point(15, 44));
			this.chkZone1Active.Name = "chkZone1Active";
			size2 = (this.chkZone1Active.Size = new System.Drawing.Size(62, 17));
			this.chkZone1Active.TabIndex = 10;
			this.chkZone1Active.Text = "          1";
			this.chkZone1Active.UseVisualStyleBackColor = true;
			this.lblPanelD.AutoSize = true;
			point2 = (this.lblPanelD.Location = new System.Drawing.Point(256, 28));
			this.lblPanelD.Name = "lblPanelD";
			size2 = (this.lblPanelD.Size = new System.Drawing.Size(15, 13));
			this.lblPanelD.TabIndex = 7;
			this.lblPanelD.Text = "D";
			this.lblPanelC.AutoSize = true;
			point2 = (this.lblPanelC.Location = new System.Drawing.Point(208, 28));
			this.lblPanelC.Name = "lblPanelC";
			size2 = (this.lblPanelC.Size = new System.Drawing.Size(14, 13));
			this.lblPanelC.TabIndex = 6;
			this.lblPanelC.Text = "C";
			this.lblPanelB.AutoSize = true;
			point2 = (this.lblPanelB.Location = new System.Drawing.Point(158, 28));
			this.lblPanelB.Name = "lblPanelB";
			size2 = (this.lblPanelB.Size = new System.Drawing.Size(14, 13));
			this.lblPanelB.TabIndex = 5;
			this.lblPanelB.Text = "B";
			this.lblPanelA.AutoSize = true;
			point2 = (this.lblPanelA.Location = new System.Drawing.Point(109, 28));
			this.lblPanelA.Name = "lblPanelA";
			size2 = (this.lblPanelA.Size = new System.Drawing.Size(14, 13));
			this.lblPanelA.TabIndex = 4;
			this.lblPanelA.Text = "A";
			this.lblNumberPerPanel.AutoSize = true;
			point2 = (this.lblNumberPerPanel.Location = new System.Drawing.Point(151, 12));
			this.lblNumberPerPanel.Name = "lblNumberPerPanel";
			size2 = (this.lblNumberPerPanel.Size = new System.Drawing.Size(78, 13));
			this.lblNumberPerPanel.TabIndex = 1;
			this.lblNumberPerPanel.Text = "# PV per panel";
			this.lblActive.AutoSize = true;
			point2 = (this.lblActive.Location = new System.Drawing.Point(12, 28));
			this.lblActive.Name = "lblActive";
			size2 = (this.lblActive.Size = new System.Drawing.Size(36, 13));
			this.lblActive.TabIndex = 2;
			this.lblActive.Text = "active";
			this.lblZone.AutoSize = true;
			point2 = (this.lblZone.Location = new System.Drawing.Point(54, 28));
			this.lblZone.Name = "lblZone";
			size2 = (this.lblZone.Size = new System.Drawing.Size(32, 13));
			this.lblZone.TabIndex = 3;
			this.lblZone.Text = "Zone";
			this.cboArrangement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboArrangement.FormattingEnabled = true;
			this.cboArrangement.Items.AddRange(new object[2] { "Row", "Area" });
			point2 = (this.cboArrangement.Location = new System.Drawing.Point(360, 77));
			this.cboArrangement.Name = "cboArrangement";
			size2 = (this.cboArrangement.Size = new System.Drawing.Size(60, 21));
			this.cboArrangement.TabIndex = 26;
			this.picPushValves.BackColor = System.Drawing.SystemColors.Window;
			this.picPushValves.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picPushValves.Dock = System.Windows.Forms.DockStyle.Left;
			point2 = (this.picPushValves.Location = new System.Drawing.Point(0, 0));
			this.picPushValves.Name = "picPushValves";
			size2 = (this.picPushValves.Size = new System.Drawing.Size(247, 279));
			this.picPushValves.TabIndex = 142;
			this.picPushValves.TabStop = false;
			this.epError.ContainerControl = this;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			size2 = (this.ClientSize = new System.Drawing.Size(684, 279));
			this.ControlBox = false;
			this.Controls.Add(this.pnlData);
			this.Controls.Add(this.pnlBottons);
			this.Controls.Add(this.fraControlElementPushValves);
			this.Controls.Add(this.picPushValves);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			size2 = (this.MinimumSize = new System.Drawing.Size(690, 285));
			this.Name = "frmPushValvesDetail";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.Text = "Push Valves Design";
			this.fraControlElementPushValves.ResumeLayout(false);
			this.fraControlElementPushValves.PerformLayout();
			this.pnlBottons.ResumeLayout(false);
			this.pnlData.ResumeLayout(false);
			this.pnlData.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picPushValves).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public frmPushValvesDetail(CFlowEnhancers aFlowEnhancers, CBoolValue aCanceled, CTrayGeometry aTrayGeometry, CTrayCase aTrayCase)
		{
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mCanceled = aCanceled;
			mFlowEnhancers = aFlowEnhancers;
			mTrayGeometry = aTrayGeometry;
			mCalculator = new PushValvesCalculator(mFlowEnhancers, mTrayGeometry, aTrayCase);
			FillPushValveTypeCombo();
			FillArrangementCombo();
			LinkGuiToBo();
			mInitializing = false;
			if (Operators.CompareString(mFlowEnhancers.PushValveType.RawValue, "NONE", TextCompare: false) == 0)
			{
				cmdDefaults_Click(cmdDefaults, EventArgs.Empty);
			}
		}

		private void FillPushValveTypeCombo()
		{
			cboPushValveType.Items.Clear();
			cboPushValveType.Items.Add("NONE");
			cboPushValveType.Items.Add("MPV");
			cboPushValveType.Items.Add("MMPV");
			cboPushValveType.Items.Add("SPV");
			cboPushValveType.Text = mFlowEnhancers.PushValveType.RawValue;
		}

		private void FillArrangementCombo()
		{
			cboArrangement.Items.Clear();
			cboArrangement.Items.Add("Area");
			cboArrangement.Items.Add("Row");
			cboArrangement.Text = mFlowEnhancers.Zone3PvArrangement.RawValue;
		}

		private void FillPushValveLiftCombo()
		{
			cboPushValveLift.Enabled = true;
			cboPushValveLift.Items.Clear();
			switch (Strings.UCase(cboPushValveType.Text))
			{
			case "MPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					cboPushValveLift.Items.Add(Strings.Format(0.25, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.3125, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.3543, "0.0000"));
				}
				else
				{
					cboPushValveLift.Items.Add(Strings.Format(6.4, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(7.9, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(9.0, "0.0"));
				}
				break;
			case "MMPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					cboPushValveLift.Items.Add(Strings.Format(0.2031, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.2343, "0.0000"));
				}
				else
				{
					cboPushValveLift.Items.Add(Strings.Format(5.2, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(6.0, "0.0"));
				}
				break;
			case "SPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					cboPushValveLift.Items.Add(Strings.Format(0.25, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.3125, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.375, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.4375, "0.0000"));
					cboPushValveLift.Items.Add(Strings.Format(0.5, "0.0000"));
				}
				else
				{
					cboPushValveLift.Items.Add(Strings.Format(6.4, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(7.9, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(9.5, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(11.1, "0.0"));
					cboPushValveLift.Items.Add(Strings.Format(12.7, "0.0"));
				}
				break;
			case "NONE":
				cboPushValveLift.Enabled = false;
				break;
			}
		}

		private void PushValveLiftPreValueChanged(object eventSender, EventArgs eventArgs)
		{
			if (Operators.CompareString(cboPushValveLift.Text.Trim(), string.Empty, TextCompare: false) != 0 && Convert.ToDouble(cboPushValveLift.Text) != mFlowEnhancers.PushValveLift.get_UnifiedValue(aForceThrough: false))
			{
				ResetValveCounts();
			}
		}

		private void PushValveTypePreValueChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing)
			{
				return;
			}
			if (Operators.CompareString(cboPushValveType.Text, "NONE", TextCompare: false) == 0)
			{
				SetZonesActiveEnabled(aActive: false);
				FillPushValveLiftCombo();
			}
			else if (Operators.CompareString(cboPushValveLift.Text, mFlowEnhancers.PushValveType.RawValue, TextCompare: false) != 0)
			{
				SetZonesActiveEnabled(aActive: true);
				string valueAsString = mFlowEnhancers.PushValveLift.ValueAsString;
				FillPushValveLiftCombo();
				cboPushValveLift.SelectedItem = valueAsString;
				if (cboPushValveLift.SelectedIndex == -1)
				{
					mFlowEnhancers.SetDefaultLiftForValveType(cboPushValveType.Text);
					ResetValveCounts();
				}
			}
			DoCalculate();
			UpdateGui();
		}

		private void SetZonesActiveEnabled(bool aActive)
		{
			chkZone1Active.Enabled = aActive;
			chkZone2Active.Enabled = aActive;
			chkZone3Active.Enabled = aActive;
			chkZone4Active.Enabled = aActive;
			chkZone5Active.Enabled = aActive;
			chkZone6Active.Enabled = aActive;
		}

		private void LinkGuiToBo()
		{
			mPushValveTypeGui = new CStringGuiValue();
			mPushValveTypeGui.Init(mFlowEnhancers.PushValveType, mErrorHandler).ConnectComboBox(cboPushValveType, null, CalculateAndUpdateGui, PushValveTypePreValueChanged);
			FillPushValveLiftCombo();
			mPushValveLiftGui = new CGUIValue();
			mPushValveLiftGui.Init(mFlowEnhancers.PushValveLift, mErrorHandler).ConnectComboBox(cboPushValveLift, null, Calculate, PushValveLiftPreValueChanged).ConnectUnitTypeLabel(lblPushValveLift);
			mPanelAZone1Gui = new CIntegerGuiValue();
			mPanelAZone1Gui.Init(mFlowEnhancers.get_PushValvesPanelA(1), mErrorHandler).ConnectLabel(lblValvesPanelAZone1, aUserCanChange: true, Calculate);
			mPanelBZone1Gui = new CIntegerGuiValue();
			mPanelBZone1Gui.Init(mFlowEnhancers.get_PushValvesPanelB(1), mErrorHandler).ConnectLabel(lblValvesPanelBZone1, aUserCanChange: true, Calculate);
			mPanelCZone1Gui = new CIntegerGuiValue();
			mPanelCZone1Gui.Init(mFlowEnhancers.get_PushValvesPanelC(1), mErrorHandler).ConnectLabel(lblValvesPanelCZone1, aUserCanChange: true, Calculate);
			mPanelDZone1Gui = new CIntegerGuiValue();
			mPanelDZone1Gui.Init(mFlowEnhancers.get_PushValvesPanelD(1), mErrorHandler).ConnectLabel(lblValvesPanelDZone1, aUserCanChange: true, Calculate);
			mPanelAZone2Gui = new CIntegerGuiValue();
			mPanelAZone2Gui.Init(mFlowEnhancers.get_PushValvesPanelA(2), mErrorHandler).ConnectLabel(lblValvesPanelAZone2, aUserCanChange: true, Calculate);
			mPanelBZone2Gui = new CIntegerGuiValue();
			mPanelBZone2Gui.Init(mFlowEnhancers.get_PushValvesPanelB(2), mErrorHandler).ConnectLabel(lblValvesPanelBZone2, aUserCanChange: true, Calculate);
			mPanelCZone2Gui = new CIntegerGuiValue();
			mPanelCZone2Gui.Init(mFlowEnhancers.get_PushValvesPanelC(2), mErrorHandler).ConnectLabel(lblValvesPanelCZone2, aUserCanChange: true, Calculate);
			mPanelDZone2Gui = new CIntegerGuiValue();
			mPanelDZone2Gui.Init(mFlowEnhancers.get_PushValvesPanelD(2), mErrorHandler).ConnectLabel(lblValvesPanelDZone2, aUserCanChange: true, Calculate);
			mPanelAZone3Gui = new CIntegerGuiValue();
			mPanelAZone3Gui.Init(mFlowEnhancers.get_PushValvesPanelA(3), mErrorHandler).ConnectLabel(lblValvesPanelAZone3, aUserCanChange: true, Calculate);
			mPanelBZone3Gui = new CIntegerGuiValue();
			mPanelBZone3Gui.Init(mFlowEnhancers.get_PushValvesPanelB(3), mErrorHandler).ConnectLabel(lblValvesPanelBZone3, aUserCanChange: true, Calculate);
			mPanelCZone3Gui = new CIntegerGuiValue();
			mPanelCZone3Gui.Init(mFlowEnhancers.get_PushValvesPanelC(3), mErrorHandler).ConnectLabel(lblValvesPanelCZone3, aUserCanChange: true, Calculate);
			mPanelDZone3Gui = new CIntegerGuiValue();
			mPanelDZone3Gui.Init(mFlowEnhancers.get_PushValvesPanelD(3), mErrorHandler).ConnectLabel(lblValvesPanelDZone3, aUserCanChange: true, Calculate);
			mPanelAZone4Gui = new CIntegerGuiValue();
			mPanelAZone4Gui.Init(mFlowEnhancers.get_PushValvesPanelA(4), mErrorHandler).ConnectLabel(lblValvesPanelAZone4, aUserCanChange: true, Calculate);
			mPanelBZone4Gui = new CIntegerGuiValue();
			mPanelBZone4Gui.Init(mFlowEnhancers.get_PushValvesPanelB(4), mErrorHandler).ConnectLabel(lblValvesPanelBZone4, aUserCanChange: true, Calculate);
			mPanelCZone4Gui = new CIntegerGuiValue();
			mPanelCZone4Gui.Init(mFlowEnhancers.get_PushValvesPanelC(4), mErrorHandler).ConnectLabel(lblValvesPanelCZone4, aUserCanChange: true, Calculate);
			mPanelDZone4Gui = new CIntegerGuiValue();
			mPanelDZone4Gui.Init(mFlowEnhancers.get_PushValvesPanelD(4), mErrorHandler).ConnectLabel(lblValvesPanelDZone4, aUserCanChange: true, Calculate);
			mPanelAZone5Gui = new CIntegerGuiValue();
			mPanelAZone5Gui.Init(mFlowEnhancers.get_PushValvesPanelA(5), mErrorHandler).ConnectLabel(lblValvesPanelAZone5, aUserCanChange: true, Calculate);
			mPanelBZone5Gui = new CIntegerGuiValue();
			mPanelBZone5Gui.Init(mFlowEnhancers.get_PushValvesPanelB(5), mErrorHandler).ConnectLabel(lblValvesPanelBZone5, aUserCanChange: true, Calculate);
			mPanelCZone5Gui = new CIntegerGuiValue();
			mPanelCZone5Gui.Init(mFlowEnhancers.get_PushValvesPanelC(5), mErrorHandler).ConnectLabel(lblValvesPanelCZone5, aUserCanChange: true, Calculate);
			mPanelDZone5Gui = new CIntegerGuiValue();
			mPanelDZone5Gui.Init(mFlowEnhancers.get_PushValvesPanelD(5), mErrorHandler).ConnectLabel(lblValvesPanelDZone5, aUserCanChange: true, Calculate);
			mPanelAZone6Gui = new CIntegerGuiValue();
			mPanelAZone6Gui.Init(mFlowEnhancers.get_PushValvesPanelA(6), mErrorHandler).ConnectLabel(lblValvesPanelAZone6, aUserCanChange: true, Calculate);
			mPanelBZone6Gui = new CIntegerGuiValue();
			mPanelBZone6Gui.Init(mFlowEnhancers.get_PushValvesPanelB(6), mErrorHandler).ConnectLabel(lblValvesPanelBZone6, aUserCanChange: true, Calculate);
			mPanelCZone6Gui = new CIntegerGuiValue();
			mPanelCZone6Gui.Init(mFlowEnhancers.get_PushValvesPanelC(6), mErrorHandler).ConnectLabel(lblValvesPanelCZone6, aUserCanChange: true, Calculate);
			mPanelDZone6Gui = new CIntegerGuiValue();
			mPanelDZone6Gui.Init(mFlowEnhancers.get_PushValvesPanelD(6), mErrorHandler).ConnectLabel(lblValvesPanelDZone6, aUserCanChange: true, Calculate);
			mZone1ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(1)).ConnectCheckBox(chkZone1Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone2ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(2)).ConnectCheckBox(chkZone2Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone3ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(3)).ConnectCheckBox(chkZone3Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone4ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(4)).ConnectCheckBox(chkZone4Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone5ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(5)).ConnectCheckBox(chkZone5Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone6ActiveGui = new CBoolGuiValue().Init(mFlowEnhancers.get_ZoneActive(6)).ConnectCheckBox(chkZone6Active, aInvertValue: false, CalculateAndUpdateGui);
			mZone3PvArrangementGui = new CStringGuiValue();
			mZone3PvArrangementGui.Init(mFlowEnhancers.Zone3PvArrangement, mErrorHandler).ConnectComboBox(cboArrangement);
			mConstrictionFactorZone2Gui = new CGUIValue();
			mConstrictionFactorZone2Gui.Init(mTrayGeometry.ConstrictionFactorBottom, mErrorHandler).ConnectLabel(lblConstrictionFactorZone2);
			mConstrictionFactorZone4Gui = new CGUIValue();
			mConstrictionFactorZone4Gui.Init(mTrayGeometry.ConstrictionFactorTop, mErrorHandler).ConnectLabel(lblConstrictionFactorZone4);
			DoCalculate();
			UpdateGui();
		}

		private void cmdCancel_Click(object sender, EventArgs e)
		{
			mCanceled.RawValue = true;
			Close();
		}

		private void cmdOK_Click(object sender, EventArgs e)
		{
			mCanceled.RawValue = false;
			Close();
		}

		private void cmdDefaults_Click(object sender, EventArgs e)
		{
			ResetDefaults();
		}

		private void cmdResetValveCounts_Click(object sender, EventArgs e)
		{
			ResetValveCounts();
		}

		private void picPushValves_Paint(object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			mdlDraw.DrawPushValvesNew(graphics, 120.0, 2.0, 2.0);
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mPanelAZone1Gui);
			mPanelAZone1Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone1Gui);
			mPanelBZone1Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone1Gui);
			mPanelCZone1Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone1Gui);
			mPanelDZone1Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelAZone2Gui);
			mPanelAZone2Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone2Gui);
			mPanelBZone2Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone2Gui);
			mPanelCZone2Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone2Gui);
			mPanelDZone2Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelAZone3Gui);
			mPanelAZone3Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone3Gui);
			mPanelBZone3Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone3Gui);
			mPanelCZone3Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone3Gui);
			mPanelDZone3Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelAZone4Gui);
			mPanelAZone4Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone4Gui);
			mPanelBZone4Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone4Gui);
			mPanelCZone4Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone4Gui);
			mPanelDZone4Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelAZone5Gui);
			mPanelAZone5Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone5Gui);
			mPanelBZone5Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone5Gui);
			mPanelCZone5Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone5Gui);
			mPanelDZone5Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelAZone6Gui);
			mPanelAZone6Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelBZone6Gui);
			mPanelBZone6Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelCZone6Gui);
			mPanelCZone6Gui = null;
			ClassExtensions.DisposeIfNotNothing(mPanelDZone6Gui);
			mPanelDZone6Gui = null;
			ClassExtensions.DisposeIfNotNothing(mZone3PvArrangementGui);
			mZone3PvArrangementGui = null;
			ClassExtensions.DisposeIfNotNothing(mPushValveTypeGui);
			mPushValveTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mPushValveLiftGui);
			mPushValveLiftGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone1ActiveGui);
			mZone1ActiveGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone2ActiveGui);
			mZone2ActiveGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone3ActiveGui);
			mZone3ActiveGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone4ActiveGui);
			mZone4ActiveGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone5ActiveGui);
			mZone5ActiveGui = null;
			ClassExtensions.DisposeIfNotNothing(mZone6ActiveGui);
			mZone6ActiveGui = null;
		}

		private void Calculate(object eventSender, EventArgs eventArgs)
		{
			DoCalculate();
		}

		private void CalculateAndUpdateGui(object sender, EventArgs e)
		{
			DoCalculate();
			UpdateGui();
		}

		private void DoCalculate()
		{
			if (!mInitializing)
			{
				mCalculator.DoCalculate();
			}
		}

		private void UpdateGui()
		{
			int num = mTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			bool flag = Operators.CompareString(mFlowEnhancers.PushValveType.RawValue, "NONE", TextCompare: false) == 0;
			SetZonesActiveEnabled(!flag);
			if (flag)
			{
				chkZone1Active.Checked = false;
				chkZone2Active.Checked = false;
				chkZone3Active.Checked = false;
				chkZone4Active.Checked = false;
				chkZone5Active.Checked = false;
				chkZone6Active.Checked = false;
			}
			lblValvesPanelAZone1.Enabled = ((chkZone1Active.Checked && num == 1) ? true : false);
			lblValvesPanelBZone1.Enabled = ((chkZone1Active.Checked && num > 1 && num < 4) ? true : false);
			lblValvesPanelCZone1.Enabled = ((chkZone1Active.Checked && num > 3) ? true : false);
			lblValvesPanelDZone1.Enabled = false;
			lblValvesPanelAZone2.Enabled = ((chkZone2Active.Checked && num == 1) ? true : false);
			lblValvesPanelBZone2.Enabled = ((chkZone2Active.Checked && num > 1) ? true : false);
			lblValvesPanelCZone2.Enabled = ((chkZone2Active.Checked && num > 2) ? true : false);
			lblValvesPanelDZone2.Enabled = ((chkZone2Active.Checked && num == 4) ? true : false);
			lblValvesPanelAZone3.Enabled = chkZone3Active.Checked;
			lblValvesPanelBZone3.Enabled = ((chkZone3Active.Checked && num > 1) ? true : false);
			lblValvesPanelCZone3.Enabled = ((chkZone3Active.Checked && num > 2) ? true : false);
			lblValvesPanelDZone3.Enabled = ((chkZone3Active.Checked && num == 4) ? true : false);
			cboArrangement.Enabled = chkZone3Active.Checked;
			lblValvesPanelAZone4.Enabled = chkZone4Active.Checked;
			lblValvesPanelBZone4.Enabled = ((chkZone4Active.Checked && num == 4) ? true : false);
			lblValvesPanelCZone4.Enabled = ((chkZone4Active.Checked && num == 3) ? true : false);
			lblValvesPanelDZone4.Enabled = ((chkZone4Active.Checked && num == 4) ? true : false);
			lblValvesPanelAZone5.Enabled = ((chkZone5Active.Checked && num > 1) ? true : false);
			lblValvesPanelBZone5.Enabled = ((chkZone5Active.Checked && num > 3) ? true : false);
			lblValvesPanelCZone5.Enabled = ((chkZone5Active.Checked && num == 3) ? true : false);
			lblValvesPanelDZone5.Enabled = ((chkZone5Active.Checked && num == 4) ? true : false);
			lblValvesPanelAZone6.Enabled = chkZone6Active.Checked;
			lblValvesPanelBZone6.Enabled = ((chkZone6Active.Checked && num > 1) ? true : false);
			lblValvesPanelCZone6.Enabled = ((chkZone6Active.Checked && num > 2) ? true : false);
			lblValvesPanelDZone6.Enabled = ((chkZone6Active.Checked && num == 4) ? true : false);
			AdjustColorOfNotCalculatedValues(num);
		}

		private void AdjustColorOfNotCalculatedValues(int aNumberOfPasses)
		{
			Color lavender = Color.Lavender;
			Color moccasin = Color.Moccasin;
			Color aColor = ((aNumberOfPasses != 3) ? moccasin : lavender);
			SetColorIfCalculated(mPanelCZone2Gui, aColor);
			SetColorIfCalculated(mPanelCZone3Gui, aColor);
			SetColorIfCalculated(mPanelCZone4Gui, aColor);
			aColor = ((aNumberOfPasses != 4) ? moccasin : lavender);
			SetColorIfCalculated(mPanelBZone2Gui, aColor);
			SetColorIfCalculated(mPanelBZone3Gui, aColor);
			SetColorIfCalculated(mPanelBZone4Gui, aColor);
			SetColorIfCalculated(mPanelDZone2Gui, aColor);
			SetColorIfCalculated(mPanelDZone3Gui, aColor);
			SetColorIfCalculated(mPanelDZone4Gui, aColor);
		}

		private void SetColorIfCalculated(CIntegerGuiValue aGuiValue, Color aColor)
		{
			if (aGuiValue.ColorIfCalculated != aColor)
			{
				aGuiValue.ColorIfCalculated = aColor;
			}
		}

		private void ResetDefaults()
		{
			mFlowEnhancers.SetDefaultPvForTrayType(mTrayGeometry.TrayType.RawValue);
			FillPushValveLiftCombo();
			mPushValveLiftGui.ReInit();
			mFlowEnhancers.SetDefaultLiftForValveType(cboPushValveType.Text);
			mFlowEnhancers.SetDefaultZoneActivity(mTrayGeometry);
			ResetValveCounts();
		}

		private void ResetValveCounts()
		{
			mFlowEnhancers.ClearIsUserInputOfValvecounts();
			mFlowEnhancers.Zone3PvArrangement.RawValue = "Area";
			DoCalculate();
			UpdateGui();
		}
	}
}
