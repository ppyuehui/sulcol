using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmPreferences : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("noTooltips")]
		private CheckBox _noTooltips;

		[AccessedThroughProperty("Frame3")]
		private GroupBox _Frame3;

		[AccessedThroughProperty("chkUseMRUFiles")]
		private CheckBox _chkUseMRUFiles;

		[AccessedThroughProperty("noTitle")]
		private CheckBox _noTitle;

		[AccessedThroughProperty("noDisc")]
		private CheckBox _noDisc;

		[AccessedThroughProperty("Frame2")]
		private GroupBox _Frame2;

		[AccessedThroughProperty("optDefaultUnitTypeSI")]
		private RadioButton _optDefaultUnitTypeSI;

		[AccessedThroughProperty("optDefaultUnitTypeUS")]
		private RadioButton _optDefaultUnitTypeUS;

		[AccessedThroughProperty("fraDefaultUnitType")]
		private GroupBox _fraDefaultUnitType;

		[AccessedThroughProperty("optPrintorderDescending")]
		private RadioButton _optPrintorderDescending;

		[AccessedThroughProperty("optPrintorderAscending")]
		private RadioButton _optPrintorderAscending;

		[AccessedThroughProperty("fraPrintorder")]
		private GroupBox _fraPrintorder;

		[AccessedThroughProperty("optNTSM")]
		private RadioButton _optNTSM;

		[AccessedThroughProperty("optHETP")]
		private RadioButton _optHETP;

		[AccessedThroughProperty("fraNTSMHETP")]
		private GroupBox _fraNTSMHETP;

		[AccessedThroughProperty("optMaterialDescriptionDIN")]
		private RadioButton _optMaterialDescriptionDIN;

		[AccessedThroughProperty("optMaterialDescriptionAISI")]
		private RadioButton _optMaterialDescriptionAISI;

		[AccessedThroughProperty("fraMaterialDesc")]
		private GroupBox _fraMaterialDesc;

		[AccessedThroughProperty("optDryTrayDpUnitMmInHot")]
		private RadioButton _optDryTrayDpUnitMmInHot;

		[AccessedThroughProperty("optDryTrayDpUnitMmIn")]
		private RadioButton _optDryTrayDpUnitMmIn;

		[AccessedThroughProperty("fraDryTrayPressureDropUnit")]
		private GroupBox _fraDryTrayPressureDropUnit;

		[AccessedThroughProperty("_SSTab1_TabPage0")]
		private TabPage __SSTab1_TabPage0;

		[AccessedThroughProperty("lblCompany")]
		private Label _lblCompany;

		[AccessedThroughProperty("lblDepartment")]
		private Label _lblDepartment;

		[AccessedThroughProperty("lblLocation")]
		private Label _lblLocation;

		[AccessedThroughProperty("lblName")]
		private Label _lblName;

		[AccessedThroughProperty("txtCompany")]
		private TextBox _txtCompany;

		[AccessedThroughProperty("txtDepartment")]
		private TextBox _txtDepartment;

		[AccessedThroughProperty("txtLocation")]
		private TextBox _txtLocation;

		[AccessedThroughProperty("txtName")]
		private TextBox _txtName;

		[AccessedThroughProperty("_SSTab1_TabPage1")]
		private TabPage __SSTab1_TabPage1;

		[AccessedThroughProperty("ctlFlowMultiplier")]
		private ctlMultiplierLblAbove _ctlFlowMultiplier;

		[AccessedThroughProperty("fraFlowMultiplier")]
		private GroupBox _fraFlowMultiplier;

		[AccessedThroughProperty("_SSTab1_TabPage2")]
		private TabPage __SSTab1_TabPage2;

		[AccessedThroughProperty("SSTab1")]
		private TabControl _SSTab1;

		[AccessedThroughProperty("NumericUpDownMaxNumberOfMRU")]
		private NumericUpDown _NumericUpDownMaxNumberOfMRU;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private bool mInitializing;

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

		public virtual Button cmdOK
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

		public virtual Label Label5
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

		public virtual CheckBox noTooltips
		{
			get
			{
				return _noTooltips;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_noTooltips = value;
			}
		}

		public virtual GroupBox Frame3
		{
			get
			{
				return _Frame3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame3 = value;
			}
		}

		public virtual CheckBox chkUseMRUFiles
		{
			get
			{
				return _chkUseMRUFiles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkUseMRUFiles_CheckStateChanged;
				if (_chkUseMRUFiles != null)
				{
					_chkUseMRUFiles.CheckStateChanged -= value2;
				}
				_chkUseMRUFiles = value;
				if (_chkUseMRUFiles != null)
				{
					_chkUseMRUFiles.CheckStateChanged += value2;
				}
			}
		}

		public virtual CheckBox noTitle
		{
			get
			{
				return _noTitle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_noTitle = value;
			}
		}

		public virtual CheckBox noDisc
		{
			get
			{
				return _noDisc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_noDisc = value;
			}
		}

		public virtual GroupBox Frame2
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

		public virtual RadioButton optDefaultUnitTypeSI
		{
			get
			{
				return _optDefaultUnitTypeSI;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optDefaultUnitTypeSI_CheckedChanged;
				if (_optDefaultUnitTypeSI != null)
				{
					_optDefaultUnitTypeSI.CheckedChanged -= value2;
				}
				_optDefaultUnitTypeSI = value;
				if (_optDefaultUnitTypeSI != null)
				{
					_optDefaultUnitTypeSI.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optDefaultUnitTypeUS
		{
			get
			{
				return _optDefaultUnitTypeUS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optDefaultUnitTypeUS_CheckedChanged;
				if (_optDefaultUnitTypeUS != null)
				{
					_optDefaultUnitTypeUS.CheckedChanged -= value2;
				}
				_optDefaultUnitTypeUS = value;
				if (_optDefaultUnitTypeUS != null)
				{
					_optDefaultUnitTypeUS.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraDefaultUnitType
		{
			get
			{
				return _fraDefaultUnitType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDefaultUnitType = value;
			}
		}

		public virtual RadioButton optPrintorderDescending
		{
			get
			{
				return _optPrintorderDescending;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optPrintorderDescending_CheckedChanged;
				if (_optPrintorderDescending != null)
				{
					_optPrintorderDescending.CheckedChanged -= value2;
				}
				_optPrintorderDescending = value;
				if (_optPrintorderDescending != null)
				{
					_optPrintorderDescending.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optPrintorderAscending
		{
			get
			{
				return _optPrintorderAscending;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optPrintorderAscending_CheckedChanged;
				if (_optPrintorderAscending != null)
				{
					_optPrintorderAscending.CheckedChanged -= value2;
				}
				_optPrintorderAscending = value;
				if (_optPrintorderAscending != null)
				{
					_optPrintorderAscending.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraPrintorder
		{
			get
			{
				return _fraPrintorder;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPrintorder = value;
			}
		}

		public virtual RadioButton optNTSM
		{
			get
			{
				return _optNTSM;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optNTSM_CheckedChanged;
				if (_optNTSM != null)
				{
					_optNTSM.CheckedChanged -= value2;
				}
				_optNTSM = value;
				if (_optNTSM != null)
				{
					_optNTSM.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optHETP
		{
			get
			{
				return _optHETP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optHETP_CheckedChanged;
				if (_optHETP != null)
				{
					_optHETP.CheckedChanged -= value2;
				}
				_optHETP = value;
				if (_optHETP != null)
				{
					_optHETP.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraNTSMHETP
		{
			get
			{
				return _fraNTSMHETP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraNTSMHETP = value;
			}
		}

		public virtual RadioButton optMaterialDescriptionDIN
		{
			get
			{
				return _optMaterialDescriptionDIN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optMaterialDescriptionDIN_CheckedChanged;
				if (_optMaterialDescriptionDIN != null)
				{
					_optMaterialDescriptionDIN.CheckedChanged -= value2;
				}
				_optMaterialDescriptionDIN = value;
				if (_optMaterialDescriptionDIN != null)
				{
					_optMaterialDescriptionDIN.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optMaterialDescriptionAISI
		{
			get
			{
				return _optMaterialDescriptionAISI;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optMaterialDescriptionAISI_CheckedChanged;
				if (_optMaterialDescriptionAISI != null)
				{
					_optMaterialDescriptionAISI.CheckedChanged -= value2;
				}
				_optMaterialDescriptionAISI = value;
				if (_optMaterialDescriptionAISI != null)
				{
					_optMaterialDescriptionAISI.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraMaterialDesc
		{
			get
			{
				return _fraMaterialDesc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraMaterialDesc = value;
			}
		}

		public virtual RadioButton optDryTrayDpUnitMmInHot
		{
			get
			{
				return _optDryTrayDpUnitMmInHot;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optDryTrayDpUnitMmInHot_CheckedChanged;
				if (_optDryTrayDpUnitMmInHot != null)
				{
					_optDryTrayDpUnitMmInHot.CheckedChanged -= value2;
				}
				_optDryTrayDpUnitMmInHot = value;
				if (_optDryTrayDpUnitMmInHot != null)
				{
					_optDryTrayDpUnitMmInHot.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optDryTrayDpUnitMmIn
		{
			get
			{
				return _optDryTrayDpUnitMmIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optDryTrayDpUnitMmIn_CheckedChanged;
				if (_optDryTrayDpUnitMmIn != null)
				{
					_optDryTrayDpUnitMmIn.CheckedChanged -= value2;
				}
				_optDryTrayDpUnitMmIn = value;
				if (_optDryTrayDpUnitMmIn != null)
				{
					_optDryTrayDpUnitMmIn.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraDryTrayPressureDropUnit
		{
			get
			{
				return _fraDryTrayPressureDropUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDryTrayPressureDropUnit = value;
			}
		}

		public virtual TabPage _SSTab1_TabPage0
		{
			get
			{
				return __SSTab1_TabPage0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__SSTab1_TabPage0 = value;
			}
		}

		public virtual Label lblCompany
		{
			get
			{
				return _lblCompany;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCompany = value;
			}
		}

		public virtual Label lblDepartment
		{
			get
			{
				return _lblDepartment;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDepartment = value;
			}
		}

		public virtual Label lblLocation
		{
			get
			{
				return _lblLocation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLocation = value;
			}
		}

		public virtual Label lblName
		{
			get
			{
				return _lblName;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblName = value;
			}
		}

		public virtual TextBox txtCompany
		{
			get
			{
				return _txtCompany;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCompany = value;
			}
		}

		public virtual TextBox txtDepartment
		{
			get
			{
				return _txtDepartment;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDepartment = value;
			}
		}

		public virtual TextBox txtLocation
		{
			get
			{
				return _txtLocation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtLocation = value;
			}
		}

		public virtual TextBox txtName
		{
			get
			{
				return _txtName;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtName = value;
			}
		}

		public virtual TabPage _SSTab1_TabPage1
		{
			get
			{
				return __SSTab1_TabPage1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__SSTab1_TabPage1 = value;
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
				_ctlFlowMultiplier = value;
			}
		}

		public virtual GroupBox fraFlowMultiplier
		{
			get
			{
				return _fraFlowMultiplier;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFlowMultiplier = value;
			}
		}

		public virtual TabPage _SSTab1_TabPage2
		{
			get
			{
				return __SSTab1_TabPage2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__SSTab1_TabPage2 = value;
			}
		}

		public virtual TabControl SSTab1
		{
			get
			{
				return _SSTab1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_SSTab1 = value;
			}
		}

		internal virtual NumericUpDown NumericUpDownMaxNumberOfMRU
		{
			get
			{
				return _NumericUpDownMaxNumberOfMRU;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_NumericUpDownMaxNumberOfMRU = value;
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
			Sulzer.Sultech.SultechBo.CFlowMultiplier cFlowMultiplier = new Sulzer.Sultech.SultechBo.CFlowMultiplier();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmPreferences));
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOK = new System.Windows.Forms.Button();
			this.SSTab1 = new System.Windows.Forms.TabControl();
			this._SSTab1_TabPage0 = new System.Windows.Forms.TabPage();
			this.NumericUpDownMaxNumberOfMRU = new System.Windows.Forms.NumericUpDown();
			this.Label5 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.Frame3 = new System.Windows.Forms.GroupBox();
			this.noTooltips = new System.Windows.Forms.CheckBox();
			this.chkUseMRUFiles = new System.Windows.Forms.CheckBox();
			this.Frame2 = new System.Windows.Forms.GroupBox();
			this.noTitle = new System.Windows.Forms.CheckBox();
			this.noDisc = new System.Windows.Forms.CheckBox();
			this.fraDefaultUnitType = new System.Windows.Forms.GroupBox();
			this.optDefaultUnitTypeSI = new System.Windows.Forms.RadioButton();
			this.optDefaultUnitTypeUS = new System.Windows.Forms.RadioButton();
			this.fraPrintorder = new System.Windows.Forms.GroupBox();
			this.optPrintorderDescending = new System.Windows.Forms.RadioButton();
			this.optPrintorderAscending = new System.Windows.Forms.RadioButton();
			this.fraNTSMHETP = new System.Windows.Forms.GroupBox();
			this.optNTSM = new System.Windows.Forms.RadioButton();
			this.optHETP = new System.Windows.Forms.RadioButton();
			this.fraMaterialDesc = new System.Windows.Forms.GroupBox();
			this.optMaterialDescriptionDIN = new System.Windows.Forms.RadioButton();
			this.optMaterialDescriptionAISI = new System.Windows.Forms.RadioButton();
			this.fraDryTrayPressureDropUnit = new System.Windows.Forms.GroupBox();
			this.optDryTrayDpUnitMmInHot = new System.Windows.Forms.RadioButton();
			this.optDryTrayDpUnitMmIn = new System.Windows.Forms.RadioButton();
			this._SSTab1_TabPage1 = new System.Windows.Forms.TabPage();
			this.lblCompany = new System.Windows.Forms.Label();
			this.lblDepartment = new System.Windows.Forms.Label();
			this.lblLocation = new System.Windows.Forms.Label();
			this.lblName = new System.Windows.Forms.Label();
			this.txtCompany = new System.Windows.Forms.TextBox();
			this.txtDepartment = new System.Windows.Forms.TextBox();
			this.txtLocation = new System.Windows.Forms.TextBox();
			this.txtName = new System.Windows.Forms.TextBox();
			this._SSTab1_TabPage2 = new System.Windows.Forms.TabPage();
			this.fraFlowMultiplier = new System.Windows.Forms.GroupBox();
			this.ctlFlowMultiplier = new Sulzer.Sultech.Controls.ctlMultiplierLblAbove();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.SSTab1.SuspendLayout();
			this._SSTab1_TabPage0.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.NumericUpDownMaxNumberOfMRU).BeginInit();
			this.Frame3.SuspendLayout();
			this.Frame2.SuspendLayout();
			this.fraDefaultUnitType.SuspendLayout();
			this.fraPrintorder.SuspendLayout();
			this.fraNTSMHETP.SuspendLayout();
			this.fraMaterialDesc.SuspendLayout();
			this.fraDryTrayPressureDropUnit.SuspendLayout();
			this._SSTab1_TabPage1.SuspendLayout();
			this._SSTab1_TabPage2.SuspendLayout();
			this.fraFlowMultiplier.SuspendLayout();
			this.SuspendLayout();
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdCancel.Location = new System.Drawing.Point(279, 238));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdCancel.Size = new System.Drawing.Size(81, 25));
			this.cmdCancel.TabIndex = 11;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdOK.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOK.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(192, 238));
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOK.Size = new System.Drawing.Size(81, 25));
			this.cmdOK.TabIndex = 10;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = false;
			this.SSTab1.Controls.Add(this._SSTab1_TabPage0);
			this.SSTab1.Controls.Add(this._SSTab1_TabPage1);
			this.SSTab1.Controls.Add(this._SSTab1_TabPage2);
			this.HelpProvider.SetHelpKeyword(this.SSTab1, "Preferences");
			this.HelpProvider.SetHelpNavigator(this.SSTab1, System.Windows.Forms.HelpNavigator.KeywordIndex);
			size2 = (this.SSTab1.ItemSize = new System.Drawing.Size(42, 15));
			point2 = (this.SSTab1.Location = new System.Drawing.Point(0, 0));
			this.SSTab1.Name = "SSTab1";
			this.SSTab1.SelectedIndex = 0;
			this.HelpProvider.SetShowHelp(this.SSTab1, true);
			size2 = (this.SSTab1.Size = new System.Drawing.Size(362, 236));
			this.SSTab1.TabIndex = 0;
			this.SSTab1.TabStop = false;
			this._SSTab1_TabPage0.Controls.Add(this.NumericUpDownMaxNumberOfMRU);
			this._SSTab1_TabPage0.Controls.Add(this.Label5);
			this._SSTab1_TabPage0.Controls.Add(this.Label1);
			this._SSTab1_TabPage0.Controls.Add(this.Frame3);
			this._SSTab1_TabPage0.Controls.Add(this.chkUseMRUFiles);
			this._SSTab1_TabPage0.Controls.Add(this.Frame2);
			this._SSTab1_TabPage0.Controls.Add(this.fraDefaultUnitType);
			this._SSTab1_TabPage0.Controls.Add(this.fraPrintorder);
			this._SSTab1_TabPage0.Controls.Add(this.fraNTSMHETP);
			this._SSTab1_TabPage0.Controls.Add(this.fraMaterialDesc);
			this._SSTab1_TabPage0.Controls.Add(this.fraDryTrayPressureDropUnit);
			point2 = (this._SSTab1_TabPage0.Location = new System.Drawing.Point(4, 19));
			this._SSTab1_TabPage0.Name = "_SSTab1_TabPage0";
			size2 = (this._SSTab1_TabPage0.Size = new System.Drawing.Size(354, 213));
			this._SSTab1_TabPage0.TabIndex = 0;
			this._SSTab1_TabPage0.Text = "General";
			point2 = (this.NumericUpDownMaxNumberOfMRU.Location = new System.Drawing.Point(174, 154));
			decimal num2 = (this.NumericUpDownMaxNumberOfMRU.Maximum = new decimal(new int[4] { 9, 0, 0, 0 }));
			this.NumericUpDownMaxNumberOfMRU.Name = "NumericUpDownMaxNumberOfMRU";
			size2 = (this.NumericUpDownMaxNumberOfMRU.Size = new System.Drawing.Size(51, 20));
			this.NumericUpDownMaxNumberOfMRU.TabIndex = 36;
			this.Label5.AutoSize = true;
			this.Label5.BackColor = System.Drawing.SystemColors.Control;
			this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label5.Location = new System.Drawing.Point(231, 156));
			this.Label5.Name = "Label5";
			this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label5.Size = new System.Drawing.Size(34, 13));
			this.Label5.TabIndex = 20;
			this.Label5.Text = "items.";
			this.Label1.AutoSize = true;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(16, 185));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(297, 13));
			this.Label1.TabIndex = 22;
			this.Label1.Text = "Please restart the Application to make the changes operative.";
			this.Frame3.BackColor = System.Drawing.SystemColors.Control;
			this.Frame3.Controls.Add(this.noTooltips);
			this.Frame3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame3.Location = new System.Drawing.Point(576, 120));
			this.Frame3.Name = "Frame3";
			System.Windows.Forms.Padding padding2 = (this.Frame3.Padding = new System.Windows.Forms.Padding(0));
			this.Frame3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame3.Size = new System.Drawing.Size(313, 46));
			this.Frame3.TabIndex = 16;
			this.Frame3.TabStop = false;
			this.Frame3.Text = "Interface";
			this.Frame3.Visible = false;
			this.noTooltips.BackColor = System.Drawing.SystemColors.Control;
			this.noTooltips.Cursor = System.Windows.Forms.Cursors.Default;
			this.noTooltips.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.noTooltips.Location = new System.Drawing.Point(23, 23));
			this.noTooltips.Name = "noTooltips";
			this.noTooltips.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.noTooltips.Size = new System.Drawing.Size(91, 14));
			this.noTooltips.TabIndex = 17;
			this.noTooltips.Text = "Hide tooltips";
			this.noTooltips.UseVisualStyleBackColor = false;
			this.chkUseMRUFiles.AutoSize = true;
			this.chkUseMRUFiles.BackColor = System.Drawing.SystemColors.Control;
			this.chkUseMRUFiles.Checked = true;
			this.chkUseMRUFiles.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkUseMRUFiles.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkUseMRUFiles.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkUseMRUFiles.Location = new System.Drawing.Point(19, 155));
			this.chkUseMRUFiles.Name = "chkUseMRUFiles";
			this.chkUseMRUFiles.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkUseMRUFiles.Size = new System.Drawing.Size(154, 17));
			this.chkUseMRUFiles.TabIndex = 4;
			this.chkUseMRUFiles.Text = "Most recently used files list:";
			this.chkUseMRUFiles.UseVisualStyleBackColor = false;
			this.Frame2.BackColor = System.Drawing.SystemColors.Control;
			this.Frame2.Controls.Add(this.noTitle);
			this.Frame2.Controls.Add(this.noDisc);
			this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame2.Location = new System.Drawing.Point(472, 56));
			this.Frame2.Name = "Frame2";
			padding2 = (this.Frame2.Padding = new System.Windows.Forms.Padding(0));
			this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame2.Size = new System.Drawing.Size(177, 65));
			this.Frame2.TabIndex = 12;
			this.Frame2.TabStop = false;
			this.Frame2.Text = "Startup";
			this.Frame2.Visible = false;
			this.noTitle.BackColor = System.Drawing.SystemColors.Control;
			this.noTitle.Cursor = System.Windows.Forms.Cursors.Default;
			this.noTitle.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.noTitle.Location = new System.Drawing.Point(13, 16));
			this.noTitle.Name = "noTitle";
			this.noTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.noTitle.Size = new System.Drawing.Size(113, 17));
			this.noTitle.TabIndex = 13;
			this.noTitle.Text = "Hide title screen";
			this.noTitle.UseVisualStyleBackColor = false;
			this.noDisc.BackColor = System.Drawing.SystemColors.Control;
			this.noDisc.Cursor = System.Windows.Forms.Cursors.Default;
			this.noDisc.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.noDisc.Location = new System.Drawing.Point(13, 39));
			this.noDisc.Name = "noDisc";
			this.noDisc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.noDisc.Size = new System.Drawing.Size(136, 14));
			this.noDisc.TabIndex = 14;
			this.noDisc.Text = "Hide disclaimer";
			this.noDisc.UseVisualStyleBackColor = false;
			this.fraDefaultUnitType.BackColor = System.Drawing.SystemColors.Control;
			this.fraDefaultUnitType.Controls.Add(this.optDefaultUnitTypeSI);
			this.fraDefaultUnitType.Controls.Add(this.optDefaultUnitTypeUS);
			this.fraDefaultUnitType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraDefaultUnitType.Location = new System.Drawing.Point(19, 12));
			this.fraDefaultUnitType.Name = "fraDefaultUnitType";
			padding2 = (this.fraDefaultUnitType.Padding = new System.Windows.Forms.Padding(0));
			this.fraDefaultUnitType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraDefaultUnitType.Size = new System.Drawing.Size(114, 65));
			this.fraDefaultUnitType.TabIndex = 1;
			this.fraDefaultUnitType.TabStop = false;
			this.fraDefaultUnitType.Text = "Default Unit Type";
			this.optDefaultUnitTypeSI.AutoSize = true;
			this.optDefaultUnitTypeSI.BackColor = System.Drawing.SystemColors.Control;
			this.optDefaultUnitTypeSI.Checked = true;
			this.optDefaultUnitTypeSI.Cursor = System.Windows.Forms.Cursors.Default;
			this.optDefaultUnitTypeSI.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optDefaultUnitTypeSI.Location = new System.Drawing.Point(16, 16));
			this.optDefaultUnitTypeSI.Name = "optDefaultUnitTypeSI";
			this.optDefaultUnitTypeSI.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optDefaultUnitTypeSI.Size = new System.Drawing.Size(35, 17));
			this.optDefaultUnitTypeSI.TabIndex = 3;
			this.optDefaultUnitTypeSI.TabStop = true;
			this.optDefaultUnitTypeSI.Text = "&SI";
			this.optDefaultUnitTypeSI.UseVisualStyleBackColor = false;
			this.optDefaultUnitTypeUS.AutoSize = true;
			this.optDefaultUnitTypeUS.BackColor = System.Drawing.SystemColors.Control;
			this.optDefaultUnitTypeUS.Cursor = System.Windows.Forms.Cursors.Default;
			this.optDefaultUnitTypeUS.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optDefaultUnitTypeUS.Location = new System.Drawing.Point(16, 40));
			this.optDefaultUnitTypeUS.Name = "optDefaultUnitTypeUS";
			this.optDefaultUnitTypeUS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optDefaultUnitTypeUS.Size = new System.Drawing.Size(40, 17));
			this.optDefaultUnitTypeUS.TabIndex = 2;
			this.optDefaultUnitTypeUS.TabStop = true;
			this.optDefaultUnitTypeUS.Text = "&US";
			this.optDefaultUnitTypeUS.UseVisualStyleBackColor = false;
			this.fraPrintorder.BackColor = System.Drawing.SystemColors.Control;
			this.fraPrintorder.Controls.Add(this.optPrintorderDescending);
			this.fraPrintorder.Controls.Add(this.optPrintorderAscending);
			this.fraPrintorder.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraPrintorder.Location = new System.Drawing.Point(245, 12));
			this.fraPrintorder.Name = "fraPrintorder";
			padding2 = (this.fraPrintorder.Padding = new System.Windows.Forms.Padding(0));
			this.fraPrintorder.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraPrintorder.Size = new System.Drawing.Size(100, 65));
			this.fraPrintorder.TabIndex = 24;
			this.fraPrintorder.TabStop = false;
			this.fraPrintorder.Text = "Printorder";
			this.optPrintorderDescending.AutoSize = true;
			this.optPrintorderDescending.BackColor = System.Drawing.SystemColors.Control;
			this.optPrintorderDescending.Cursor = System.Windows.Forms.Cursors.Default;
			this.optPrintorderDescending.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optPrintorderDescending.Location = new System.Drawing.Point(8, 40));
			this.optPrintorderDescending.Name = "optPrintorderDescending";
			this.optPrintorderDescending.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optPrintorderDescending.Size = new System.Drawing.Size(82, 17));
			this.optPrintorderDescending.TabIndex = 26;
			this.optPrintorderDescending.TabStop = true;
			this.optPrintorderDescending.Text = "Descending";
			this.optPrintorderDescending.UseVisualStyleBackColor = false;
			this.optPrintorderAscending.AutoSize = true;
			this.optPrintorderAscending.BackColor = System.Drawing.SystemColors.Control;
			this.optPrintorderAscending.Checked = true;
			this.optPrintorderAscending.Cursor = System.Windows.Forms.Cursors.Default;
			this.optPrintorderAscending.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optPrintorderAscending.Location = new System.Drawing.Point(8, 16));
			this.optPrintorderAscending.Name = "optPrintorderAscending";
			this.optPrintorderAscending.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optPrintorderAscending.Size = new System.Drawing.Size(75, 17));
			this.optPrintorderAscending.TabIndex = 25;
			this.optPrintorderAscending.TabStop = true;
			this.optPrintorderAscending.Text = "Ascending";
			this.optPrintorderAscending.UseVisualStyleBackColor = false;
			this.fraNTSMHETP.BackColor = System.Drawing.SystemColors.Control;
			this.fraNTSMHETP.Controls.Add(this.optNTSM);
			this.fraNTSMHETP.Controls.Add(this.optHETP);
			this.fraNTSMHETP.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraNTSMHETP.Location = new System.Drawing.Point(139, 12));
			this.fraNTSMHETP.Name = "fraNTSMHETP";
			padding2 = (this.fraNTSMHETP.Padding = new System.Windows.Forms.Padding(0));
			this.fraNTSMHETP.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraNTSMHETP.Size = new System.Drawing.Size(100, 65));
			this.fraNTSMHETP.TabIndex = 29;
			this.fraNTSMHETP.TabStop = false;
			this.fraNTSMHETP.Text = "NTSM/HETP";
			this.optNTSM.AutoSize = true;
			this.optNTSM.BackColor = System.Drawing.SystemColors.Control;
			this.optNTSM.Cursor = System.Windows.Forms.Cursors.Default;
			this.optNTSM.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optNTSM.Location = new System.Drawing.Point(8, 40));
			this.optNTSM.Name = "optNTSM";
			this.optNTSM.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optNTSM.Size = new System.Drawing.Size(56, 17));
			this.optNTSM.TabIndex = 31;
			this.optNTSM.TabStop = true;
			this.optNTSM.Text = "NTSM";
			this.optNTSM.UseVisualStyleBackColor = false;
			this.optHETP.AutoSize = true;
			this.optHETP.BackColor = System.Drawing.SystemColors.Control;
			this.optHETP.Checked = true;
			this.optHETP.Cursor = System.Windows.Forms.Cursors.Default;
			this.optHETP.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optHETP.Location = new System.Drawing.Point(8, 17));
			this.optHETP.Name = "optHETP";
			this.optHETP.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optHETP.Size = new System.Drawing.Size(54, 17));
			this.optHETP.TabIndex = 30;
			this.optHETP.TabStop = true;
			this.optHETP.Text = "HETP";
			this.optHETP.UseVisualStyleBackColor = false;
			this.fraMaterialDesc.BackColor = System.Drawing.SystemColors.Control;
			this.fraMaterialDesc.Controls.Add(this.optMaterialDescriptionDIN);
			this.fraMaterialDesc.Controls.Add(this.optMaterialDescriptionAISI);
			this.fraMaterialDesc.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraMaterialDesc.Location = new System.Drawing.Point(19, 83));
			this.fraMaterialDesc.Name = "fraMaterialDesc";
			padding2 = (this.fraMaterialDesc.Padding = new System.Windows.Forms.Padding(0));
			this.fraMaterialDesc.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraMaterialDesc.Size = new System.Drawing.Size(114, 65));
			this.fraMaterialDesc.TabIndex = 32;
			this.fraMaterialDesc.TabStop = false;
			this.fraMaterialDesc.Text = "Material Desc.";
			this.optMaterialDescriptionDIN.AutoSize = true;
			this.optMaterialDescriptionDIN.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterialDescriptionDIN.Checked = true;
			this.optMaterialDescriptionDIN.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterialDescriptionDIN.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterialDescriptionDIN.Location = new System.Drawing.Point(16, 40));
			this.optMaterialDescriptionDIN.Name = "optMaterialDescriptionDIN";
			this.optMaterialDescriptionDIN.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterialDescriptionDIN.Size = new System.Drawing.Size(44, 17));
			this.optMaterialDescriptionDIN.TabIndex = 34;
			this.optMaterialDescriptionDIN.TabStop = true;
			this.optMaterialDescriptionDIN.Text = "DIN";
			this.optMaterialDescriptionDIN.UseVisualStyleBackColor = false;
			this.optMaterialDescriptionAISI.AutoSize = true;
			this.optMaterialDescriptionAISI.BackColor = System.Drawing.SystemColors.Control;
			this.optMaterialDescriptionAISI.Cursor = System.Windows.Forms.Cursors.Default;
			this.optMaterialDescriptionAISI.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optMaterialDescriptionAISI.Location = new System.Drawing.Point(16, 16));
			this.optMaterialDescriptionAISI.Name = "optMaterialDescriptionAISI";
			this.optMaterialDescriptionAISI.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optMaterialDescriptionAISI.Size = new System.Drawing.Size(45, 17));
			this.optMaterialDescriptionAISI.TabIndex = 33;
			this.optMaterialDescriptionAISI.TabStop = true;
			this.optMaterialDescriptionAISI.Text = "AISI";
			this.optMaterialDescriptionAISI.UseVisualStyleBackColor = false;
			this.fraDryTrayPressureDropUnit.BackColor = System.Drawing.SystemColors.Control;
			this.fraDryTrayPressureDropUnit.Controls.Add(this.optDryTrayDpUnitMmInHot);
			this.fraDryTrayPressureDropUnit.Controls.Add(this.optDryTrayDpUnitMmIn);
			this.fraDryTrayPressureDropUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraDryTrayPressureDropUnit.Location = new System.Drawing.Point(139, 83));
			this.fraDryTrayPressureDropUnit.Name = "fraDryTrayPressureDropUnit";
			padding2 = (this.fraDryTrayPressureDropUnit.Padding = new System.Windows.Forms.Padding(0));
			this.fraDryTrayPressureDropUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraDryTrayPressureDropUnit.Size = new System.Drawing.Size(100, 65));
			this.fraDryTrayPressureDropUnit.TabIndex = 35;
			this.fraDryTrayPressureDropUnit.TabStop = false;
			this.fraDryTrayPressureDropUnit.Text = "Dry Tray Dp Unit";
			this.optDryTrayDpUnitMmInHot.AutoSize = true;
			this.optDryTrayDpUnitMmInHot.BackColor = System.Drawing.SystemColors.Control;
			this.optDryTrayDpUnitMmInHot.Cursor = System.Windows.Forms.Cursors.Default;
			this.optDryTrayDpUnitMmInHot.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optDryTrayDpUnitMmInHot.Location = new System.Drawing.Point(8, 40));
			this.optDryTrayDpUnitMmInHot.Name = "optDryTrayDpUnitMmInHot";
			this.optDryTrayDpUnitMmInHot.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optDryTrayDpUnitMmInHot.Size = new System.Drawing.Size(85, 17));
			this.optDryTrayDpUnitMmInHot.TabIndex = 37;
			this.optDryTrayDpUnitMmInHot.TabStop = true;
			this.optDryTrayDpUnitMmInHot.Text = "mm/in hot liq";
			this.optDryTrayDpUnitMmInHot.UseVisualStyleBackColor = false;
			this.optDryTrayDpUnitMmIn.AutoSize = true;
			this.optDryTrayDpUnitMmIn.BackColor = System.Drawing.SystemColors.Control;
			this.optDryTrayDpUnitMmIn.Checked = true;
			this.optDryTrayDpUnitMmIn.Cursor = System.Windows.Forms.Cursors.Default;
			this.optDryTrayDpUnitMmIn.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optDryTrayDpUnitMmIn.Location = new System.Drawing.Point(8, 17));
			this.optDryTrayDpUnitMmIn.Name = "optDryTrayDpUnitMmIn";
			this.optDryTrayDpUnitMmIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optDryTrayDpUnitMmIn.Size = new System.Drawing.Size(83, 17));
			this.optDryTrayDpUnitMmIn.TabIndex = 36;
			this.optDryTrayDpUnitMmIn.TabStop = true;
			this.optDryTrayDpUnitMmIn.Text = "mm/in water";
			this.optDryTrayDpUnitMmIn.UseVisualStyleBackColor = false;
			this._SSTab1_TabPage1.Controls.Add(this.lblCompany);
			this._SSTab1_TabPage1.Controls.Add(this.lblDepartment);
			this._SSTab1_TabPage1.Controls.Add(this.lblLocation);
			this._SSTab1_TabPage1.Controls.Add(this.lblName);
			this._SSTab1_TabPage1.Controls.Add(this.txtCompany);
			this._SSTab1_TabPage1.Controls.Add(this.txtDepartment);
			this._SSTab1_TabPage1.Controls.Add(this.txtLocation);
			this._SSTab1_TabPage1.Controls.Add(this.txtName);
			point2 = (this._SSTab1_TabPage1.Location = new System.Drawing.Point(4, 19));
			this._SSTab1_TabPage1.Name = "_SSTab1_TabPage1";
			size2 = (this._SSTab1_TabPage1.Size = new System.Drawing.Size(354, 213));
			this._SSTab1_TabPage1.TabIndex = 1;
			this._SSTab1_TabPage1.Text = "User Profile";
			this.lblCompany.AutoSize = true;
			this.lblCompany.BackColor = System.Drawing.SystemColors.Control;
			this.lblCompany.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCompany.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblCompany.Location = new System.Drawing.Point(19, 60));
			this.lblCompany.Name = "lblCompany";
			this.lblCompany.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCompany.Size = new System.Drawing.Size(54, 13));
			this.lblCompany.TabIndex = 23;
			this.lblCompany.Text = "Company:";
			this.lblDepartment.AutoSize = true;
			this.lblDepartment.BackColor = System.Drawing.SystemColors.Control;
			this.lblDepartment.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDepartment.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDepartment.Location = new System.Drawing.Point(19, 86));
			this.lblDepartment.Name = "lblDepartment";
			this.lblDepartment.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDepartment.Size = new System.Drawing.Size(65, 13));
			this.lblDepartment.TabIndex = 15;
			this.lblDepartment.Text = "Department:";
			this.lblLocation.AutoSize = true;
			this.lblLocation.BackColor = System.Drawing.SystemColors.Control;
			this.lblLocation.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLocation.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblLocation.Location = new System.Drawing.Point(19, 112));
			this.lblLocation.Name = "lblLocation";
			this.lblLocation.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLocation.Size = new System.Drawing.Size(51, 13));
			this.lblLocation.TabIndex = 18;
			this.lblLocation.Text = "Location:";
			this.lblName.AutoSize = true;
			this.lblName.BackColor = System.Drawing.SystemColors.Control;
			this.lblName.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblName.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblName.Location = new System.Drawing.Point(19, 135));
			this.lblName.Name = "lblName";
			this.lblName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblName.Size = new System.Drawing.Size(38, 13));
			this.lblName.TabIndex = 21;
			this.lblName.Text = "Name:";
			this.txtCompany.AcceptsReturn = true;
			this.txtCompany.BackColor = System.Drawing.SystemColors.Window;
			this.txtCompany.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCompany.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCompany.Location = new System.Drawing.Point(106, 57));
			this.txtCompany.MaxLength = 30;
			this.txtCompany.Name = "txtCompany";
			this.txtCompany.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCompany.Size = new System.Drawing.Size(233, 20));
			this.txtCompany.TabIndex = 6;
			this.txtDepartment.AcceptsReturn = true;
			this.txtDepartment.BackColor = System.Drawing.SystemColors.Window;
			this.txtDepartment.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDepartment.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDepartment.Location = new System.Drawing.Point(106, 83));
			this.txtDepartment.MaxLength = 30;
			this.txtDepartment.Name = "txtDepartment";
			this.txtDepartment.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDepartment.Size = new System.Drawing.Size(233, 20));
			this.txtDepartment.TabIndex = 7;
			this.txtLocation.AcceptsReturn = true;
			this.txtLocation.BackColor = System.Drawing.SystemColors.Window;
			this.txtLocation.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLocation.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLocation.Location = new System.Drawing.Point(106, 109));
			this.txtLocation.MaxLength = 30;
			this.txtLocation.Name = "txtLocation";
			this.txtLocation.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLocation.Size = new System.Drawing.Size(233, 20));
			this.txtLocation.TabIndex = 8;
			this.txtName.AcceptsReturn = true;
			this.txtName.BackColor = System.Drawing.SystemColors.Window;
			this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtName.Location = new System.Drawing.Point(106, 135));
			this.txtName.MaxLength = 30;
			this.txtName.Name = "txtName";
			this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtName.Size = new System.Drawing.Size(233, 20));
			this.txtName.TabIndex = 9;
			this._SSTab1_TabPage2.Controls.Add(this.fraFlowMultiplier);
			point2 = (this._SSTab1_TabPage2.Location = new System.Drawing.Point(4, 19));
			this._SSTab1_TabPage2.Name = "_SSTab1_TabPage2";
			size2 = (this._SSTab1_TabPage2.Size = new System.Drawing.Size(354, 213));
			this._SSTab1_TabPage2.TabIndex = 2;
			this._SSTab1_TabPage2.Text = "Default Values";
			this.fraFlowMultiplier.BackColor = System.Drawing.SystemColors.Control;
			this.fraFlowMultiplier.Controls.Add(this.ctlFlowMultiplier);
			this.fraFlowMultiplier.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFlowMultiplier.Location = new System.Drawing.Point(8, 3));
			this.fraFlowMultiplier.Name = "fraFlowMultiplier";
			padding2 = (this.fraFlowMultiplier.Padding = new System.Windows.Forms.Padding(0));
			this.fraFlowMultiplier.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFlowMultiplier.Size = new System.Drawing.Size(172, 113));
			this.fraFlowMultiplier.TabIndex = 27;
			this.fraFlowMultiplier.TabStop = false;
			this.fraFlowMultiplier.Text = "Flow Multiplier";
			cFlowMultiplier.GasMax = 1.0;
			cFlowMultiplier.GasMaxInPercent = 100.0;
			cFlowMultiplier.GasMin = 0.8;
			cFlowMultiplier.GasMinInPercent = 80.0;
			cFlowMultiplier.LiquidMax = 1.0;
			cFlowMultiplier.LiquidMaxInPercent = 100.0;
			cFlowMultiplier.LiquidMin = 0.8;
			cFlowMultiplier.LiquidMinInPercent = 80.0;
			this.ctlFlowMultiplier.FlowMultiplier = cFlowMultiplier;
			point2 = (this.ctlFlowMultiplier.Location = new System.Drawing.Point(8, 20));
			this.ctlFlowMultiplier.Name = "ctlFlowMultiplier";
			size2 = (this.ctlFlowMultiplier.Size = new System.Drawing.Size(160, 86));
			this.ctlFlowMultiplier.TabIndex = 28;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(361, 265));
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.SSTab1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(91, 125));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmPreferences";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Preferences";
			this.SSTab1.ResumeLayout(false);
			this._SSTab1_TabPage0.ResumeLayout(false);
			this._SSTab1_TabPage0.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.NumericUpDownMaxNumberOfMRU).EndInit();
			this.Frame3.ResumeLayout(false);
			this.Frame2.ResumeLayout(false);
			this.fraDefaultUnitType.ResumeLayout(false);
			this.fraDefaultUnitType.PerformLayout();
			this.fraPrintorder.ResumeLayout(false);
			this.fraPrintorder.PerformLayout();
			this.fraNTSMHETP.ResumeLayout(false);
			this.fraNTSMHETP.PerformLayout();
			this.fraMaterialDesc.ResumeLayout(false);
			this.fraMaterialDesc.PerformLayout();
			this.fraDryTrayPressureDropUnit.ResumeLayout(false);
			this.fraDryTrayPressureDropUnit.PerformLayout();
			this._SSTab1_TabPage1.ResumeLayout(false);
			this._SSTab1_TabPage1.PerformLayout();
			this._SSTab1_TabPage2.ResumeLayout(false);
			this.fraFlowMultiplier.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		public frmPreferences()
		{
			base.FormClosing += frmPreferences_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			Visible = false;
			fraPrintorder.Visible = false;
			mdlSulcolGlobals.Properties.get_Prop("NumberOfMRUFiles").ConnectControl(NumericUpDownMaxNumberOfMRU).ConnectControl(chkUseMRUFiles);
			mdlSulcolGlobals.Properties.get_Prop("DefaultUnitType").ConnectGroupBox(fraDefaultUnitType);
			mdlSulcolGlobals.Properties.get_Prop("Printorder").ConnectGroupBox(fraPrintorder);
			mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").ConnectGroupBox(fraNTSMHETP);
			mdlSulcolGlobals.Properties.get_Prop("DefaultMaterialDescription").ConnectGroupBox(fraMaterialDesc);
			mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").ConnectGroupBox(fraDryTrayPressureDropUnit);
			mdlSulcolGlobals.Properties.get_Prop("Company").ConnectControl(txtCompany).ConnectControl(lblCompany);
			mdlSulcolGlobals.Properties.get_Prop("Department").ConnectControl(txtDepartment).ConnectControl(lblDepartment);
			mdlSulcolGlobals.Properties.get_Prop("Location").ConnectControl(txtLocation).ConnectControl(lblLocation);
			mdlSulcolGlobals.Properties.get_Prop("Name").ConnectControl(txtName).ConnectControl(lblName);
			CFlowMultiplier flowMultiplier = new CFlowMultiplier();
			ctlFlowMultiplier.FlowMultiplier = flowMultiplier;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		private void SaveProperties()
		{
			mdlSulcolGlobals.Properties.get_Prop("NumberOfMRUFiles").Value = Conversions.ToString(NumericUpDownMaxNumberOfMRU.Value);
			mdlSulcolGlobals.Properties.get_Prop("NumberOfMRUFiles").SetChecked(chkUseMRUFiles.Checked);
			mdlSulcolGlobals.Properties.get_Prop("Company").Value = txtCompany.Text;
			mdlSulcolGlobals.Properties.get_Prop("Department").Value = txtDepartment.Text;
			mdlSulcolGlobals.Properties.get_Prop("Location").Value = txtLocation.Text;
			mdlSulcolGlobals.Properties.get_Prop("Name").Value = txtName.Text;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
			mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMax").Value = Conversions.ToString(ctlFlowMultiplier.GasMaxAsFactor);
			mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMin").Value = Conversions.ToString(ctlFlowMultiplier.GasMinAsFactor);
			mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMax").Value = Conversions.ToString(ctlFlowMultiplier.LiquidMaxAsFactor);
			mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMin").Value = Conversions.ToString(ctlFlowMultiplier.LiquidMinAsFactor);
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}

		private void chkUseMRUFiles_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				NumericUpDownMaxNumberOfMRU.Enabled = chkUseMRUFiles.CheckState != CheckState.Unchecked;
			}
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Hide();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			SaveProperties();
			Hide();
		}

		private void frmPreferences_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = eventArgs.Cancel;
			CloseReason closeReason = eventArgs.CloseReason;
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			cancel = true;
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			Visible = false;
			eventArgs.Cancel = cancel;
		}

		private void optDefaultUnitTypeSI_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DefaultUnitType").Value = optDefaultUnitTypeSI.Name;
			}
		}

		private void optDefaultUnitTypeUS_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DefaultUnitType").Value = optDefaultUnitTypeUS.Name;
			}
		}

		private void optHETP_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value = optHETP.Name;
			}
		}

		private void optNTSM_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value = optNTSM.Name;
			}
		}

		private void optPrintorderAscending_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("Printorder").Value = optPrintorderAscending.Name;
			}
		}

		private void optPrintorderDescending_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("Printorder").Value = optPrintorderDescending.Name;
			}
		}

		private void optMaterialDescriptionAISI_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DefaultMaterialDescription").Value = optMaterialDescriptionAISI.Name;
			}
		}

		private void optMaterialDescriptionDIN_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DefaultMaterialDescription").Value = optMaterialDescriptionDIN.Name;
			}
		}

		private void optDryTrayDpUnitMmIn_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value = mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString();
			}
		}

		private void optDryTrayDpUnitMmInHot_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null)))
			{
				mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value = mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmInHot.ToString();
			}
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}
	}
}
