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
using Sulzer.Sultech.Output;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmPerformance : Form
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdLoadDefault")]
		private Button _cmdLoadDefault;

		[AccessedThroughProperty("optVLoad")]
		private RadioButton _optVLoad;

		[AccessedThroughProperty("optVapourFlow")]
		private RadioButton _optVapourFlow;

		[AccessedThroughProperty("txtWeirLoading")]
		private TextBox _txtWeirLoading;

		[AccessedThroughProperty("txtDCVelocity")]
		private TextBox _txtDCVelocity;

		[AccessedThroughProperty("txtSpray")]
		private TextBox _txtSpray;

		[AccessedThroughProperty("txtMaxDryDrop")]
		private TextBox _txtMaxDryDrop;

		[AccessedThroughProperty("txtDryDrop")]
		private TextBox _txtDryDrop;

		[AccessedThroughProperty("txtWeeping")]
		private TextBox _txtWeeping;

		[AccessedThroughProperty("txtFlood")]
		private TextBox _txtFlood;

		[AccessedThroughProperty("txtFrothBackup")]
		private TextBox _txtFrothBackup;

		[AccessedThroughProperty("txtMinWeirLoading")]
		private TextBox _txtMinWeirLoading;

		[AccessedThroughProperty("txtMaxDCVelocity")]
		private TextBox _txtMaxDCVelocity;

		[AccessedThroughProperty("txtClearLiquidBackup")]
		private TextBox _txtClearLiquidBackup;

		[AccessedThroughProperty("txtPressureDrop")]
		private TextBox _txtPressureDrop;

		[AccessedThroughProperty("chkWeeping")]
		private CheckBox _chkWeeping;

		[AccessedThroughProperty("chkDryDrop")]
		private CheckBox _chkDryDrop;

		[AccessedThroughProperty("chkMaxDryDrop")]
		private CheckBox _chkMaxDryDrop;

		[AccessedThroughProperty("chkMinWeirLoading")]
		private CheckBox _chkMinWeirLoading;

		[AccessedThroughProperty("chkSpray")]
		private CheckBox _chkSpray;

		[AccessedThroughProperty("chkDCVelocity")]
		private CheckBox _chkDCVelocity;

		[AccessedThroughProperty("chkWeirLoading")]
		private CheckBox _chkWeirLoading;

		[AccessedThroughProperty("chkFrothBackup")]
		private CheckBox _chkFrothBackup;

		[AccessedThroughProperty("chkClearLiquidBackup")]
		private CheckBox _chkClearLiquidBackup;

		[AccessedThroughProperty("chkFlood")]
		private CheckBox _chkFlood;

		[AccessedThroughProperty("chkPressureDrop")]
		private CheckBox _chkPressureDrop;

		[AccessedThroughProperty("chkMaxDCVelocity")]
		private CheckBox _chkMaxDCVelocity;

		[AccessedThroughProperty("lblWeirLoading")]
		private Label _lblWeirLoading;

		[AccessedThroughProperty("lblSpray")]
		private Label _lblSpray;

		[AccessedThroughProperty("lblDCVelocity")]
		private Label _lblDCVelocity;

		[AccessedThroughProperty("lblDryDrop")]
		private Label _lblDryDrop;

		[AccessedThroughProperty("lblFlood")]
		private Label _lblFlood;

		[AccessedThroughProperty("lblClearLiquidBackup")]
		private Label _lblClearLiquidBackup;

		[AccessedThroughProperty("lblWeeping")]
		private Label _lblWeeping;

		[AccessedThroughProperty("lblMaxDryDrop")]
		private Label _lblMaxDryDrop;

		[AccessedThroughProperty("lblMinWeirLoading")]
		private Label _lblMinWeirLoading;

		[AccessedThroughProperty("lblMaxDCVelocity")]
		private Label _lblMaxDCVelocity;

		[AccessedThroughProperty("lblFrothBackup")]
		private Label _lblFrothBackup;

		[AccessedThroughProperty("lblPressureDrop")]
		private Label _lblPressureDrop;

		[AccessedThroughProperty("fraParameters")]
		private GroupBox _fraParameters;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CSection mSection;

		private CTrayCase mTrayCase;

		private CPerformancDiagramParameters mPerformanceParameters;

		private CGUIValue mFrothBackup;

		private CGUIValue mFlood;

		private CGUIValue mWeeping;

		private CGUIValue mDryDrop;

		private CGUIValue mDCVelocity;

		private CGUIValue mSpray;

		private CGUIValue mClearLiquidBackup;

		private CGUIValue mMaxDryDrop;

		private CGUIValue mPressureDrop;

		private CGUIValue mWeirLoading;

		private CGUIValue mMinWeirLoading;

		private CGUIValue mMaxDCVelocity;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mWeepingValue")]
		private CValue _mWeepingValue;

		[AccessedThroughProperty("mTrayType")]
		private CStringValue _mTrayType;

		private double mSavedWeepingSIEVE;

		private double mSavedWeepingVSFperVSFmin;

		public virtual Button cmdLoadDefault
		{
			get
			{
				return _cmdLoadDefault;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdLoadDefault_Click;
				if (_cmdLoadDefault != null)
				{
					_cmdLoadDefault.Click -= value2;
				}
				_cmdLoadDefault = value;
				if (_cmdLoadDefault != null)
				{
					_cmdLoadDefault.Click += value2;
				}
			}
		}

		public virtual RadioButton optVLoad
		{
			get
			{
				return _optVLoad;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_optVLoad = value;
			}
		}

		public virtual RadioButton optVapourFlow
		{
			get
			{
				return _optVapourFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_optVapourFlow = value;
			}
		}

		public virtual TextBox txtWeirLoading
		{
			get
			{
				return _txtWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtWeirLoading = value;
			}
		}

		public virtual TextBox txtDCVelocity
		{
			get
			{
				return _txtDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDCVelocity = value;
			}
		}

		public virtual TextBox txtSpray
		{
			get
			{
				return _txtSpray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSpray = value;
			}
		}

		public virtual TextBox txtMaxDryDrop
		{
			get
			{
				return _txtMaxDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMaxDryDrop = value;
			}
		}

		public virtual TextBox txtDryDrop
		{
			get
			{
				return _txtDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDryDrop = value;
			}
		}

		public virtual TextBox txtWeeping
		{
			get
			{
				return _txtWeeping;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtWeeping = value;
			}
		}

		public virtual TextBox txtFlood
		{
			get
			{
				return _txtFlood;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlood = value;
			}
		}

		public virtual TextBox txtFrothBackup
		{
			get
			{
				return _txtFrothBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFrothBackup = value;
			}
		}

		public virtual TextBox txtMinWeirLoading
		{
			get
			{
				return _txtMinWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMinWeirLoading = value;
			}
		}

		public virtual TextBox txtMaxDCVelocity
		{
			get
			{
				return _txtMaxDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMaxDCVelocity = value;
			}
		}

		public virtual TextBox txtClearLiquidBackup
		{
			get
			{
				return _txtClearLiquidBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtClearLiquidBackup = value;
			}
		}

		public virtual TextBox txtPressureDrop
		{
			get
			{
				return _txtPressureDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtPressureDrop = value;
			}
		}

		public virtual CheckBox chkWeeping
		{
			get
			{
				return _chkWeeping;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkWeeping = value;
			}
		}

		public virtual CheckBox chkDryDrop
		{
			get
			{
				return _chkDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkDryDrop = value;
			}
		}

		public virtual CheckBox chkMaxDryDrop
		{
			get
			{
				return _chkMaxDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkMaxDryDrop = value;
			}
		}

		public virtual CheckBox chkMinWeirLoading
		{
			get
			{
				return _chkMinWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkMinWeirLoading = value;
			}
		}

		public virtual CheckBox chkSpray
		{
			get
			{
				return _chkSpray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkSpray = value;
			}
		}

		public virtual CheckBox chkDCVelocity
		{
			get
			{
				return _chkDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkDCVelocity = value;
			}
		}

		public virtual CheckBox chkWeirLoading
		{
			get
			{
				return _chkWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkWeirLoading = value;
			}
		}

		public virtual CheckBox chkFrothBackup
		{
			get
			{
				return _chkFrothBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkFrothBackup = value;
			}
		}

		public virtual CheckBox chkClearLiquidBackup
		{
			get
			{
				return _chkClearLiquidBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkClearLiquidBackup = value;
			}
		}

		public virtual CheckBox chkFlood
		{
			get
			{
				return _chkFlood;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkFlood = value;
			}
		}

		public virtual CheckBox chkPressureDrop
		{
			get
			{
				return _chkPressureDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkPressureDrop = value;
			}
		}

		public virtual CheckBox chkMaxDCVelocity
		{
			get
			{
				return _chkMaxDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkMaxDCVelocity = value;
			}
		}

		public virtual Label lblWeirLoading
		{
			get
			{
				return _lblWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeirLoading = value;
			}
		}

		public virtual Label lblSpray
		{
			get
			{
				return _lblSpray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSpray = value;
			}
		}

		public virtual Label lblDCVelocity
		{
			get
			{
				return _lblDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCVelocity = value;
			}
		}

		public virtual Label lblDryDrop
		{
			get
			{
				return _lblDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDryDrop = value;
			}
		}

		public virtual Label lblFlood
		{
			get
			{
				return _lblFlood;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlood = value;
			}
		}

		public virtual Label lblClearLiquidBackup
		{
			get
			{
				return _lblClearLiquidBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblClearLiquidBackup = value;
			}
		}

		public virtual Label lblWeeping
		{
			get
			{
				return _lblWeeping;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWeeping = value;
			}
		}

		public virtual Label lblMaxDryDrop
		{
			get
			{
				return _lblMaxDryDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMaxDryDrop = value;
			}
		}

		public virtual Label lblMinWeirLoading
		{
			get
			{
				return _lblMinWeirLoading;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMinWeirLoading = value;
			}
		}

		public virtual Label lblMaxDCVelocity
		{
			get
			{
				return _lblMaxDCVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMaxDCVelocity = value;
			}
		}

		public virtual Label lblFrothBackup
		{
			get
			{
				return _lblFrothBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFrothBackup = value;
			}
		}

		public virtual Label lblPressureDrop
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

		public virtual GroupBox fraParameters
		{
			get
			{
				return _fraParameters;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraParameters = value;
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

		private virtual CValue mWeepingValue
		{
			get
			{
				return _mWeepingValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mWeepingValue_Changed;
				if (_mWeepingValue != null)
				{
					_mWeepingValue.Changed -= obj;
				}
				_mWeepingValue = value;
				if (_mWeepingValue != null)
				{
					_mWeepingValue.Changed += obj;
				}
			}
		}

		private virtual CStringValue mTrayType
		{
			get
			{
				return _mTrayType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringValue.ChangedEventHandler obj = mTrayType_Changed;
				if (_mTrayType != null)
				{
					_mTrayType.Changed -= obj;
				}
				_mTrayType = value;
				if (_mTrayType != null)
				{
					_mTrayType.Changed += obj;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmPerformance));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.lblMaxDryDrop = new System.Windows.Forms.Label();
			this.cmdLoadDefault = new System.Windows.Forms.Button();
			this.fraParameters = new System.Windows.Forms.GroupBox();
			this.optVLoad = new System.Windows.Forms.RadioButton();
			this.optVapourFlow = new System.Windows.Forms.RadioButton();
			this.txtWeirLoading = new System.Windows.Forms.TextBox();
			this.txtDCVelocity = new System.Windows.Forms.TextBox();
			this.txtSpray = new System.Windows.Forms.TextBox();
			this.txtMaxDryDrop = new System.Windows.Forms.TextBox();
			this.txtDryDrop = new System.Windows.Forms.TextBox();
			this.txtWeeping = new System.Windows.Forms.TextBox();
			this.txtFlood = new System.Windows.Forms.TextBox();
			this.txtFrothBackup = new System.Windows.Forms.TextBox();
			this.txtMinWeirLoading = new System.Windows.Forms.TextBox();
			this.txtMaxDCVelocity = new System.Windows.Forms.TextBox();
			this.txtClearLiquidBackup = new System.Windows.Forms.TextBox();
			this.txtPressureDrop = new System.Windows.Forms.TextBox();
			this.chkWeeping = new System.Windows.Forms.CheckBox();
			this.chkDryDrop = new System.Windows.Forms.CheckBox();
			this.chkMaxDryDrop = new System.Windows.Forms.CheckBox();
			this.chkMinWeirLoading = new System.Windows.Forms.CheckBox();
			this.chkSpray = new System.Windows.Forms.CheckBox();
			this.chkDCVelocity = new System.Windows.Forms.CheckBox();
			this.chkWeirLoading = new System.Windows.Forms.CheckBox();
			this.chkFrothBackup = new System.Windows.Forms.CheckBox();
			this.chkClearLiquidBackup = new System.Windows.Forms.CheckBox();
			this.chkFlood = new System.Windows.Forms.CheckBox();
			this.chkPressureDrop = new System.Windows.Forms.CheckBox();
			this.chkMaxDCVelocity = new System.Windows.Forms.CheckBox();
			this.lblWeirLoading = new System.Windows.Forms.Label();
			this.lblSpray = new System.Windows.Forms.Label();
			this.lblDCVelocity = new System.Windows.Forms.Label();
			this.lblDryDrop = new System.Windows.Forms.Label();
			this.lblFlood = new System.Windows.Forms.Label();
			this.lblClearLiquidBackup = new System.Windows.Forms.Label();
			this.lblWeeping = new System.Windows.Forms.Label();
			this.lblMinWeirLoading = new System.Windows.Forms.Label();
			this.lblMaxDCVelocity = new System.Windows.Forms.Label();
			this.lblFrothBackup = new System.Windows.Forms.Label();
			this.lblPressureDrop = new System.Windows.Forms.Label();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOK = new System.Windows.Forms.Button();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraParameters.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.lblMaxDryDrop.AutoSize = true;
			this.lblMaxDryDrop.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaxDryDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaxDryDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.lblMaxDryDrop.Location = new System.Drawing.Point(31, 67));
			this.lblMaxDryDrop.Name = "lblMaxDryDrop";
			this.lblMaxDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.lblMaxDryDrop.Size = new System.Drawing.Size(93, 13));
			this.lblMaxDryDrop.TabIndex = 31;
			this.lblMaxDryDrop.Text = "Max Dry Drop [...]:";
			this.lblMaxDryDrop.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.ToolTip1.SetToolTip(this.lblMaxDryDrop, "Hot liquid height in % of tray spacing");
			this.cmdLoadDefault.BackColor = System.Drawing.SystemColors.Control;
			this.cmdLoadDefault.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdLoadDefault.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdLoadDefault.Location = new System.Drawing.Point(8, 351));
			this.cmdLoadDefault.Name = "cmdLoadDefault";
			this.cmdLoadDefault.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdLoadDefault.Size = new System.Drawing.Size(90, 25));
			this.cmdLoadDefault.TabIndex = 40;
			this.cmdLoadDefault.Text = "Load Default";
			this.cmdLoadDefault.UseVisualStyleBackColor = false;
			this.fraParameters.BackColor = System.Drawing.SystemColors.Control;
			this.fraParameters.Controls.Add(this.optVLoad);
			this.fraParameters.Controls.Add(this.optVapourFlow);
			this.fraParameters.Controls.Add(this.txtWeirLoading);
			this.fraParameters.Controls.Add(this.txtDCVelocity);
			this.fraParameters.Controls.Add(this.txtSpray);
			this.fraParameters.Controls.Add(this.txtMaxDryDrop);
			this.fraParameters.Controls.Add(this.txtDryDrop);
			this.fraParameters.Controls.Add(this.txtWeeping);
			this.fraParameters.Controls.Add(this.txtFlood);
			this.fraParameters.Controls.Add(this.txtFrothBackup);
			this.fraParameters.Controls.Add(this.txtMinWeirLoading);
			this.fraParameters.Controls.Add(this.txtMaxDCVelocity);
			this.fraParameters.Controls.Add(this.txtClearLiquidBackup);
			this.fraParameters.Controls.Add(this.txtPressureDrop);
			this.fraParameters.Controls.Add(this.chkWeeping);
			this.fraParameters.Controls.Add(this.chkDryDrop);
			this.fraParameters.Controls.Add(this.chkMaxDryDrop);
			this.fraParameters.Controls.Add(this.chkMinWeirLoading);
			this.fraParameters.Controls.Add(this.chkSpray);
			this.fraParameters.Controls.Add(this.chkDCVelocity);
			this.fraParameters.Controls.Add(this.chkWeirLoading);
			this.fraParameters.Controls.Add(this.chkFrothBackup);
			this.fraParameters.Controls.Add(this.chkClearLiquidBackup);
			this.fraParameters.Controls.Add(this.chkFlood);
			this.fraParameters.Controls.Add(this.chkPressureDrop);
			this.fraParameters.Controls.Add(this.chkMaxDCVelocity);
			this.fraParameters.Controls.Add(this.lblWeirLoading);
			this.fraParameters.Controls.Add(this.lblSpray);
			this.fraParameters.Controls.Add(this.lblDCVelocity);
			this.fraParameters.Controls.Add(this.lblDryDrop);
			this.fraParameters.Controls.Add(this.lblFlood);
			this.fraParameters.Controls.Add(this.lblClearLiquidBackup);
			this.fraParameters.Controls.Add(this.lblWeeping);
			this.fraParameters.Controls.Add(this.lblMaxDryDrop);
			this.fraParameters.Controls.Add(this.lblMinWeirLoading);
			this.fraParameters.Controls.Add(this.lblMaxDCVelocity);
			this.fraParameters.Controls.Add(this.lblFrothBackup);
			this.fraParameters.Controls.Add(this.lblPressureDrop);
			this.fraParameters.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraParameters.Location = new System.Drawing.Point(8, 8));
			this.fraParameters.Name = "fraParameters";
			System.Windows.Forms.Padding padding2 = (this.fraParameters.Padding = new System.Windows.Forms.Padding(0));
			this.fraParameters.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraParameters.Size = new System.Drawing.Size(313, 337));
			this.fraParameters.TabIndex = 0;
			this.fraParameters.TabStop = false;
			this.fraParameters.Text = "Parameters";
			this.optVLoad.BackColor = System.Drawing.SystemColors.Control;
			this.optVLoad.Cursor = System.Windows.Forms.Cursors.Default;
			this.optVLoad.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optVLoad.Location = new System.Drawing.Point(176, 312));
			this.optVLoad.Name = "optVLoad";
			this.optVLoad.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optVLoad.Size = new System.Drawing.Size(121, 17));
			this.optVLoad.TabIndex = 42;
			this.optVLoad.TabStop = true;
			this.optVLoad.Text = "Liq Flow - V-Load";
			this.optVLoad.UseVisualStyleBackColor = false;
			this.optVapourFlow.BackColor = System.Drawing.SystemColors.Control;
			this.optVapourFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.optVapourFlow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optVapourFlow.Location = new System.Drawing.Point(16, 312));
			this.optVapourFlow.Name = "optVapourFlow";
			this.optVapourFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optVapourFlow.Size = new System.Drawing.Size(121, 17));
			this.optVapourFlow.TabIndex = 41;
			this.optVapourFlow.TabStop = true;
			this.optVapourFlow.Text = "Liq Flow - Vap Flow";
			this.optVapourFlow.UseVisualStyleBackColor = false;
			this.txtWeirLoading.AcceptsReturn = true;
			this.txtWeirLoading.BackColor = System.Drawing.SystemColors.Window;
			this.txtWeirLoading.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWeirLoading.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtWeirLoading.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtWeirLoading.Location = new System.Drawing.Point(209, 156));
			this.txtWeirLoading.MaxLength = 0;
			this.txtWeirLoading.Name = "txtWeirLoading";
			this.txtWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeirLoading.Size = new System.Drawing.Size(50, 21));
			this.txtWeirLoading.TabIndex = 7;
			this.txtDCVelocity.AcceptsReturn = true;
			this.txtDCVelocity.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCVelocity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCVelocity.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDCVelocity.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtDCVelocity.Location = new System.Drawing.Point(209, 133));
			this.txtDCVelocity.MaxLength = 0;
			this.txtDCVelocity.Name = "txtDCVelocity";
			this.txtDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCVelocity.Size = new System.Drawing.Size(50, 21));
			this.txtDCVelocity.TabIndex = 6;
			this.txtSpray.AcceptsReturn = true;
			this.txtSpray.BackColor = System.Drawing.SystemColors.Window;
			this.txtSpray.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSpray.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtSpray.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtSpray.Location = new System.Drawing.Point(209, 109));
			this.txtSpray.MaxLength = 0;
			this.txtSpray.Name = "txtSpray";
			this.txtSpray.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSpray.Size = new System.Drawing.Size(50, 21));
			this.txtSpray.TabIndex = 5;
			this.txtMaxDryDrop.AcceptsReturn = true;
			this.txtMaxDryDrop.BackColor = System.Drawing.SystemColors.Window;
			this.txtMaxDryDrop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMaxDryDrop.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaxDryDrop.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtMaxDryDrop.Location = new System.Drawing.Point(209, 63));
			this.txtMaxDryDrop.MaxLength = 0;
			this.txtMaxDryDrop.Name = "txtMaxDryDrop";
			this.txtMaxDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMaxDryDrop.Size = new System.Drawing.Size(50, 21));
			this.txtMaxDryDrop.TabIndex = 3;
			this.txtDryDrop.AcceptsReturn = true;
			this.txtDryDrop.BackColor = System.Drawing.SystemColors.Window;
			this.txtDryDrop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDryDrop.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDryDrop.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtDryDrop.Location = new System.Drawing.Point(209, 39));
			this.txtDryDrop.MaxLength = 0;
			this.txtDryDrop.Name = "txtDryDrop";
			this.txtDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDryDrop.Size = new System.Drawing.Size(50, 21));
			this.txtDryDrop.TabIndex = 2;
			this.txtWeeping.AcceptsReturn = true;
			this.txtWeeping.BackColor = System.Drawing.SystemColors.Window;
			this.txtWeeping.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWeeping.Enabled = false;
			this.txtWeeping.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtWeeping.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtWeeping.Location = new System.Drawing.Point(209, 16));
			this.txtWeeping.MaxLength = 0;
			this.txtWeeping.Name = "txtWeeping";
			this.txtWeeping.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeeping.Size = new System.Drawing.Size(50, 21));
			this.txtWeeping.TabIndex = 1;
			this.txtFlood.AcceptsReturn = true;
			this.txtFlood.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlood.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlood.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtFlood.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtFlood.Location = new System.Drawing.Point(209, 226));
			this.txtFlood.MaxLength = 0;
			this.txtFlood.Name = "txtFlood";
			this.txtFlood.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlood.Size = new System.Drawing.Size(50, 21));
			this.txtFlood.TabIndex = 10;
			this.txtFrothBackup.AcceptsReturn = true;
			this.txtFrothBackup.BackColor = System.Drawing.SystemColors.Window;
			this.txtFrothBackup.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFrothBackup.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtFrothBackup.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtFrothBackup.Location = new System.Drawing.Point(209, 179));
			this.txtFrothBackup.MaxLength = 0;
			this.txtFrothBackup.Name = "txtFrothBackup";
			this.txtFrothBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFrothBackup.Size = new System.Drawing.Size(50, 21));
			this.txtFrothBackup.TabIndex = 8;
			this.txtMinWeirLoading.AcceptsReturn = true;
			this.txtMinWeirLoading.BackColor = System.Drawing.SystemColors.Window;
			this.txtMinWeirLoading.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMinWeirLoading.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMinWeirLoading.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtMinWeirLoading.Location = new System.Drawing.Point(209, 86));
			this.txtMinWeirLoading.MaxLength = 0;
			this.txtMinWeirLoading.Name = "txtMinWeirLoading";
			this.txtMinWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMinWeirLoading.Size = new System.Drawing.Size(50, 21));
			this.txtMinWeirLoading.TabIndex = 4;
			this.txtMaxDCVelocity.AcceptsReturn = true;
			this.txtMaxDCVelocity.BackColor = System.Drawing.SystemColors.Window;
			this.txtMaxDCVelocity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMaxDCVelocity.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaxDCVelocity.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtMaxDCVelocity.Location = new System.Drawing.Point(209, 273));
			this.txtMaxDCVelocity.MaxLength = 0;
			this.txtMaxDCVelocity.Name = "txtMaxDCVelocity";
			this.txtMaxDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMaxDCVelocity.Size = new System.Drawing.Size(50, 21));
			this.txtMaxDCVelocity.TabIndex = 12;
			this.txtClearLiquidBackup.AcceptsReturn = true;
			this.txtClearLiquidBackup.BackColor = System.Drawing.SystemColors.Window;
			this.txtClearLiquidBackup.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtClearLiquidBackup.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtClearLiquidBackup.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtClearLiquidBackup.Location = new System.Drawing.Point(209, 203));
			this.txtClearLiquidBackup.MaxLength = 0;
			this.txtClearLiquidBackup.Name = "txtClearLiquidBackup";
			this.txtClearLiquidBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtClearLiquidBackup.Size = new System.Drawing.Size(50, 21));
			this.txtClearLiquidBackup.TabIndex = 9;
			this.txtPressureDrop.AcceptsReturn = true;
			this.txtPressureDrop.BackColor = System.Drawing.SystemColors.Window;
			this.txtPressureDrop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtPressureDrop.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPressureDrop.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			point2 = (this.txtPressureDrop.Location = new System.Drawing.Point(209, 249));
			this.txtPressureDrop.MaxLength = 0;
			this.txtPressureDrop.Name = "txtPressureDrop";
			this.txtPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtPressureDrop.Size = new System.Drawing.Size(50, 21));
			this.txtPressureDrop.TabIndex = 11;
			this.chkWeeping.BackColor = System.Drawing.SystemColors.Control;
			this.chkWeeping.Checked = true;
			this.chkWeeping.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkWeeping.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkWeeping.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkWeeping.Location = new System.Drawing.Point(272, 20));
			this.chkWeeping.Name = "chkWeeping";
			this.chkWeeping.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkWeeping.Size = new System.Drawing.Size(17, 13));
			this.chkWeeping.TabIndex = 13;
			this.chkWeeping.Text = "Check1";
			this.chkWeeping.UseVisualStyleBackColor = false;
			this.chkDryDrop.BackColor = System.Drawing.SystemColors.Control;
			this.chkDryDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkDryDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkDryDrop.Location = new System.Drawing.Point(272, 43));
			this.chkDryDrop.Name = "chkDryDrop";
			this.chkDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkDryDrop.Size = new System.Drawing.Size(17, 13));
			this.chkDryDrop.TabIndex = 14;
			this.chkDryDrop.Text = "Check1";
			this.chkDryDrop.UseVisualStyleBackColor = false;
			this.chkMaxDryDrop.BackColor = System.Drawing.SystemColors.Control;
			this.chkMaxDryDrop.Checked = true;
			this.chkMaxDryDrop.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkMaxDryDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMaxDryDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMaxDryDrop.Location = new System.Drawing.Point(272, 67));
			this.chkMaxDryDrop.Name = "chkMaxDryDrop";
			this.chkMaxDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMaxDryDrop.Size = new System.Drawing.Size(17, 13));
			this.chkMaxDryDrop.TabIndex = 15;
			this.chkMaxDryDrop.Text = "Check1";
			this.chkMaxDryDrop.UseVisualStyleBackColor = false;
			this.chkMinWeirLoading.BackColor = System.Drawing.SystemColors.Control;
			this.chkMinWeirLoading.Checked = true;
			this.chkMinWeirLoading.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkMinWeirLoading.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMinWeirLoading.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMinWeirLoading.Location = new System.Drawing.Point(272, 90));
			this.chkMinWeirLoading.Name = "chkMinWeirLoading";
			this.chkMinWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMinWeirLoading.Size = new System.Drawing.Size(17, 13));
			this.chkMinWeirLoading.TabIndex = 16;
			this.chkMinWeirLoading.Text = "Check1";
			this.chkMinWeirLoading.UseVisualStyleBackColor = false;
			this.chkSpray.BackColor = System.Drawing.SystemColors.Control;
			this.chkSpray.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSpray.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkSpray.Location = new System.Drawing.Point(272, 113));
			this.chkSpray.Name = "chkSpray";
			this.chkSpray.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSpray.Size = new System.Drawing.Size(17, 13));
			this.chkSpray.TabIndex = 17;
			this.chkSpray.Text = "Check1";
			this.chkSpray.UseVisualStyleBackColor = false;
			this.chkDCVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.chkDCVelocity.Checked = true;
			this.chkDCVelocity.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkDCVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkDCVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkDCVelocity.Location = new System.Drawing.Point(272, 137));
			this.chkDCVelocity.Name = "chkDCVelocity";
			this.chkDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkDCVelocity.Size = new System.Drawing.Size(17, 13));
			this.chkDCVelocity.TabIndex = 18;
			this.chkDCVelocity.Text = "Check1";
			this.chkDCVelocity.UseVisualStyleBackColor = false;
			this.chkWeirLoading.BackColor = System.Drawing.SystemColors.Control;
			this.chkWeirLoading.Checked = true;
			this.chkWeirLoading.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkWeirLoading.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkWeirLoading.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkWeirLoading.Location = new System.Drawing.Point(272, 160));
			this.chkWeirLoading.Name = "chkWeirLoading";
			this.chkWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkWeirLoading.Size = new System.Drawing.Size(17, 13));
			this.chkWeirLoading.TabIndex = 19;
			this.chkWeirLoading.Text = "Check1";
			this.chkWeirLoading.UseVisualStyleBackColor = false;
			this.chkFrothBackup.BackColor = System.Drawing.SystemColors.Control;
			this.chkFrothBackup.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkFrothBackup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkFrothBackup.Location = new System.Drawing.Point(272, 183));
			this.chkFrothBackup.Name = "chkFrothBackup";
			this.chkFrothBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkFrothBackup.Size = new System.Drawing.Size(17, 13));
			this.chkFrothBackup.TabIndex = 20;
			this.chkFrothBackup.Text = "Check1";
			this.chkFrothBackup.UseVisualStyleBackColor = false;
			this.chkClearLiquidBackup.BackColor = System.Drawing.SystemColors.Control;
			this.chkClearLiquidBackup.Checked = true;
			this.chkClearLiquidBackup.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkClearLiquidBackup.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkClearLiquidBackup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkClearLiquidBackup.Location = new System.Drawing.Point(272, 207));
			this.chkClearLiquidBackup.Name = "chkClearLiquidBackup";
			this.chkClearLiquidBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkClearLiquidBackup.Size = new System.Drawing.Size(17, 13));
			this.chkClearLiquidBackup.TabIndex = 21;
			this.chkClearLiquidBackup.Text = "Check1";
			this.chkClearLiquidBackup.UseVisualStyleBackColor = false;
			this.chkFlood.BackColor = System.Drawing.SystemColors.Control;
			this.chkFlood.Checked = true;
			this.chkFlood.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkFlood.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkFlood.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkFlood.Location = new System.Drawing.Point(272, 230));
			this.chkFlood.Name = "chkFlood";
			this.chkFlood.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkFlood.Size = new System.Drawing.Size(17, 13));
			this.chkFlood.TabIndex = 22;
			this.chkFlood.Text = "Check1";
			this.chkFlood.UseVisualStyleBackColor = false;
			this.chkPressureDrop.BackColor = System.Drawing.SystemColors.Control;
			this.chkPressureDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPressureDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkPressureDrop.Location = new System.Drawing.Point(272, 253));
			this.chkPressureDrop.Name = "chkPressureDrop";
			this.chkPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkPressureDrop.Size = new System.Drawing.Size(17, 13));
			this.chkPressureDrop.TabIndex = 23;
			this.chkPressureDrop.Text = "Check1";
			this.chkPressureDrop.UseVisualStyleBackColor = false;
			this.chkMaxDCVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.chkMaxDCVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMaxDCVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMaxDCVelocity.Location = new System.Drawing.Point(272, 277));
			this.chkMaxDCVelocity.Name = "chkMaxDCVelocity";
			this.chkMaxDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMaxDCVelocity.Size = new System.Drawing.Size(17, 13));
			this.chkMaxDCVelocity.TabIndex = 24;
			this.chkMaxDCVelocity.Text = "Check1";
			this.chkMaxDCVelocity.UseVisualStyleBackColor = false;
			this.lblWeirLoading.AutoSize = true;
			this.lblWeirLoading.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeirLoading.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeirLoading.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWeirLoading.Location = new System.Drawing.Point(31, 160));
			this.lblWeirLoading.Name = "lblWeirLoading";
			this.lblWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeirLoading.Size = new System.Drawing.Size(114, 13));
			this.lblWeirLoading.TabIndex = 38;
			this.lblWeirLoading.Text = "Max Weir Loading [...]:";
			this.lblWeirLoading.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblSpray.AutoSize = true;
			this.lblSpray.BackColor = System.Drawing.SystemColors.Control;
			this.lblSpray.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSpray.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSpray.Location = new System.Drawing.Point(31, 113));
			this.lblSpray.Name = "lblSpray";
			this.lblSpray.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSpray.Size = new System.Drawing.Size(112, 13));
			this.lblSpray.TabIndex = 37;
			this.lblSpray.Text = "Min Spray Fluidization:";
			this.lblSpray.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDCVelocity.AutoSize = true;
			this.lblDCVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCVelocity.Location = new System.Drawing.Point(31, 137));
			this.lblDCVelocity.Name = "lblDCVelocity";
			this.lblDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCVelocity.Size = new System.Drawing.Size(106, 13));
			this.lblDCVelocity.TabIndex = 36;
			this.lblDCVelocity.Text = "Max DC Velocity [...]:";
			this.lblDCVelocity.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblDryDrop.AutoSize = true;
			this.lblDryDrop.BackColor = System.Drawing.SystemColors.Control;
			this.lblDryDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDryDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDryDrop.Location = new System.Drawing.Point(31, 43));
			this.lblDryDrop.Name = "lblDryDrop";
			this.lblDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDryDrop.Size = new System.Drawing.Size(93, 13));
			this.lblDryDrop.TabIndex = 35;
			this.lblDryDrop.Text = "Min. Dry Drop [...]:";
			this.lblDryDrop.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFlood.AutoSize = true;
			this.lblFlood.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlood.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlood.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFlood.Location = new System.Drawing.Point(31, 230));
			this.lblFlood.Name = "lblFlood";
			this.lblFlood.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlood.Size = new System.Drawing.Size(94, 13));
			this.lblFlood.TabIndex = 34;
			this.lblFlood.Text = "Max Jet Flood [...]:";
			this.lblFlood.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblClearLiquidBackup.AutoSize = true;
			this.lblClearLiquidBackup.BackColor = System.Drawing.SystemColors.Control;
			this.lblClearLiquidBackup.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblClearLiquidBackup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblClearLiquidBackup.Location = new System.Drawing.Point(31, 207));
			this.lblClearLiquidBackup.Name = "lblClearLiquidBackup";
			this.lblClearLiquidBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblClearLiquidBackup.Size = new System.Drawing.Size(153, 13));
			this.lblClearLiquidBackup.TabIndex = 33;
			this.lblClearLiquidBackup.Text = "Max DC Clear Liq. Backup [...]:";
			this.lblClearLiquidBackup.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblWeeping.AutoSize = true;
			this.lblWeeping.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeeping.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeeping.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWeeping.Location = new System.Drawing.Point(31, 20));
			this.lblWeeping.Name = "lblWeeping";
			this.lblWeeping.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeeping.Size = new System.Drawing.Size(89, 13));
			this.lblWeeping.TabIndex = 32;
			this.lblWeeping.Text = "VSF/VSFmin [...]:";
			this.lblWeeping.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMinWeirLoading.AutoSize = true;
			this.lblMinWeirLoading.BackColor = System.Drawing.SystemColors.Control;
			this.lblMinWeirLoading.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMinWeirLoading.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMinWeirLoading.Location = new System.Drawing.Point(31, 90));
			this.lblMinWeirLoading.Name = "lblMinWeirLoading";
			this.lblMinWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMinWeirLoading.Size = new System.Drawing.Size(111, 13));
			this.lblMinWeirLoading.TabIndex = 30;
			this.lblMinWeirLoading.Text = "Min Weir Loading [...]:";
			this.lblMinWeirLoading.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMaxDCVelocity.AutoSize = true;
			this.lblMaxDCVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaxDCVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaxDCVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMaxDCVelocity.Location = new System.Drawing.Point(31, 277));
			this.lblMaxDCVelocity.Name = "lblMaxDCVelocity";
			this.lblMaxDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaxDCVelocity.Size = new System.Drawing.Size(128, 13));
			this.lblMaxDCVelocity.TabIndex = 29;
			this.lblMaxDCVelocity.Text = "Max Top DC Velocity [...]:";
			this.lblMaxDCVelocity.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFrothBackup.AutoSize = true;
			this.lblFrothBackup.BackColor = System.Drawing.SystemColors.Control;
			this.lblFrothBackup.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFrothBackup.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFrothBackup.Location = new System.Drawing.Point(31, 183));
			this.lblFrothBackup.Name = "lblFrothBackup";
			this.lblFrothBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFrothBackup.Size = new System.Drawing.Size(133, 13));
			this.lblFrothBackup.TabIndex = 28;
			this.lblFrothBackup.Text = "Max DC Froth Backup [...]:";
			this.lblFrothBackup.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblPressureDrop.AutoSize = true;
			this.lblPressureDrop.BackColor = System.Drawing.SystemColors.Control;
			this.lblPressureDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDrop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPressureDrop.Location = new System.Drawing.Point(31, 253));
			this.lblPressureDrop.Name = "lblPressureDrop";
			this.lblPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDrop.Size = new System.Drawing.Size(106, 13));
			this.lblPressureDrop.TabIndex = 27;
			this.lblPressureDrop.Text = "Max Press. Drop [...]:";
			this.lblPressureDrop.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(135, 351));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(90, 25));
			this.cmdCancel.TabIndex = 26;
			this.cmdCancel.Text = "Close";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdOK.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOK.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(231, 351));
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOK.Size = new System.Drawing.Size(90, 25));
			this.cmdOK.TabIndex = 25;
			this.cmdOK.Text = "Create Graph";
			this.cmdOK.UseVisualStyleBackColor = false;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(328, 385));
			this.Controls.Add(this.cmdLoadDefault);
			this.Controls.Add(this.fraParameters);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOK);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Performance Chart");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(2, 18));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmPerformance";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.Text = "Performance Diagram Parameters";
			this.fraParameters.ResumeLayout(false);
			this.fraParameters.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		private void InitCoponents()
		{
			mFrothBackup.Init(mPerformanceParameters.FrothBackup, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFrothBackup).ConnectUnitTypeLabel(lblFrothBackup);
			mFlood.Init(mPerformanceParameters.Flood, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlood).ConnectUnitTypeLabel(lblFlood);
			mWeepingValue = mPerformanceParameters.Weeping;
			mWeeping.Init(mPerformanceParameters.Weeping, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtWeeping).ConnectUnitTypeLabel(lblWeeping);
			mDryDrop.Init(mPerformanceParameters.DryDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDryDrop).ConnectUnitTypeLabel(lblDryDrop);
			mDCVelocity.Init(mPerformanceParameters.DCVelocity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDCVelocity).ConnectUnitTypeLabel(lblDCVelocity);
			mSpray.Init(mPerformanceParameters.Spray, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSpray).ConnectUnitTypeLabel(lblSpray);
			mClearLiquidBackup.Init(mPerformanceParameters.ClearLiquidBackup, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtClearLiquidBackup).ConnectUnitTypeLabel(lblClearLiquidBackup);
			mMaxDryDrop.Init(mPerformanceParameters.MaxDryDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMaxDryDrop).ConnectUnitTypeLabel(lblMaxDryDrop);
			mPressureDrop.Init(mPerformanceParameters.PressureDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtPressureDrop).ConnectUnitTypeLabel(lblPressureDrop);
			mWeirLoading.Init(mPerformanceParameters.WeirLoading, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtWeirLoading).ConnectUnitTypeLabel(lblWeirLoading);
			mMinWeirLoading.Init(mPerformanceParameters.MinWeirLoading, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMinWeirLoading).ConnectUnitTypeLabel(lblMinWeirLoading);
			mMaxDCVelocity.Init(mPerformanceParameters.MaxDCVelocity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMaxDCVelocity).ConnectUnitTypeLabel(lblMaxDCVelocity);
			optVapourFlow.Checked = true;
		}

		public void Init(CSection aSection, CTrayCase aTrayCase)
		{
			if (mSection == null)
			{
				mSection = aSection;
				mPerformanceParameters.InitOnce(aTrayCase);
			}
			else
			{
				mSection = aSection;
			}
			mTrayCase = aTrayCase;
			mTrayType = mSection.TrayGeometryData.TrayType;
			SetWeepingLabel();
		}

		private void SetWeepingLabel()
		{
			string rawValue = mSection.TrayGeometryData.TrayType.RawValue;
			if (Operators.CompareString(rawValue, "BDH", TextCompare: false) != 0 && Operators.CompareString(rawValue, "BDP", TextCompare: false) != 0)
			{
				switch (rawValue)
				{
				case "RV-1":
				case "RV-4":
				case "MVG":
				case "MMVG":
				case "BDP":
				case "SVG":
				case "LVG":
				case "SNAP-IN":
				case "RC-1":
				case "RC-4":
					break;
				case "SIEVE":
					mWeeping.ChangeUnitTypeLabelText("Weeping [...]: ");
					txtWeeping.Enabled = true;
					chkWeeping.Enabled = true;
					if (mSavedWeepingSIEVE == 0.0)
					{
						mSavedWeepingSIEVE = 20.0;
					}
					mPerformanceParameters.Weeping.set_RawValue(mdlSulcolGlobals.UnitType.US, mSavedWeepingSIEVE);
					return;
				default:
					mWeeping.ChangeUnitTypeLabelText("VSF/VSFmin: ");
					chkWeeping.CheckState = CheckState.Unchecked;
					txtWeeping.Enabled = false;
					chkWeeping.Enabled = false;
					if (mSavedWeepingVSFperVSFmin == 0.0)
					{
						mSavedWeepingVSFperVSFmin = 0.9;
					}
					mPerformanceParameters.Weeping.set_RawValue(mdlSulcolGlobals.UnitType.US, mSavedWeepingVSFperVSFmin);
					return;
				}
			}
			mWeeping.ChangeUnitTypeLabelText("VSF/VSFmin: ");
			txtWeeping.Enabled = true;
			chkWeeping.Enabled = true;
			if (mSavedWeepingVSFperVSFmin == 0.0)
			{
				mSavedWeepingVSFperVSFmin = 0.9;
			}
			mPerformanceParameters.Weeping.set_RawValue(mdlSulcolGlobals.UnitType.US, mSavedWeepingVSFperVSFmin);
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Hide();
		}

		private CCurve AddCurve(Collection aCollection, short aID, string aDescription, CValue aCurveParameter, string aCurveParameterFormat, bool aShown, bool aTransposed = false, CCurve.eCurveType aCurveType = CCurve.eCurveType.ctMatrix, bool aNoUnit = false)
		{
			CCurve cCurve = new CCurve();
			cCurve.Init(aID, aDescription, aCurveParameter, aCurveParameterFormat, aTransposed, aCurveType, aNoUnit);
			cCurve.Shown = aShown;
			aCollection.Add(cCurve, Conversions.ToString((int)cCurve.Id));
			return cCurve;
		}

		private void cmdLoadDefault_Click(object eventSender, EventArgs eventArgs)
		{
			mPerformanceParameters.InitOnce(mTrayCase);
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			//Discarded unreachable code: IL_032e
			Collection collection = new Collection();
			using CPerformanceDiagram cPerformanceDiagram = new CPerformanceDiagram();
			if (!mdlSupport.IsComponentInstalled("Excel.Application"))
			{
				return;
			}
			if (!mdlSupport.ArePrinterInstalled())
			{
				MsgBoxResult msgBoxResult = mdlSulcolGlobals.AskForContinueWithoutPrinter();
				if (msgBoxResult == MsgBoxResult.No)
				{
					return;
				}
			}
			cPerformanceDiagram.OrdianteIsFlowrate = optVapourFlow.Checked;
			CPerformancDiagramParameters cPerformancDiagramParameters = mPerformanceParameters;
			AddCurve(collection, 1, "Fr.Backup", cPerformancDiagramParameters.FrothBackup, "#0.0", chkFrothBackup.CheckState != CheckState.Unchecked);
			AddCurve(collection, 2, "Flood", cPerformancDiagramParameters.Flood, "#0.0", chkFlood.CheckState != CheckState.Unchecked);
			if (Operators.CompareString(mSection.TrayGeometryData.TrayType.RawValue, "SIEVE", TextCompare: false) == 0)
			{
				AddCurve(collection, 3, "Weep", cPerformancDiagramParameters.Weeping, "#0.00", chkWeeping.CheckState != CheckState.Unchecked);
			}
			else
			{
				AddCurve(collection, 3, "VSF/VSFmin", cPerformancDiagramParameters.Weeping, "#0.00", chkWeeping.CheckState != CheckState.Unchecked, aTransposed: false, CCurve.eCurveType.ctMatrix, aNoUnit: true);
			}
			AddCurve(collection, 4, "DryDp", cPerformancDiagramParameters.DryDrop, "#0.0", chkDryDrop.CheckState != CheckState.Unchecked);
			AddCurve(collection, 5, "DC-Vel", cPerformancDiagramParameters.DCVelocity, "#0.0", chkDCVelocity.CheckState != CheckState.Unchecked, aTransposed: true);
			AddCurve(collection, 6, "Spray", cPerformancDiagramParameters.Spray, "#0.0", chkSpray.CheckState != CheckState.Unchecked);
			AddCurve(collection, 7, "Cl.Liq.Backup", cPerformancDiagramParameters.ClearLiquidBackup, "#0.0", chkClearLiquidBackup.CheckState != CheckState.Unchecked, aTransposed: true);
			CCurve cCurve = AddCurve(collection, 8, "MaxDryDp", cPerformancDiagramParameters.MaxDryDrop, "#0.00", chkMaxDryDrop.CheckState != CheckState.Unchecked);
			cCurve.CurveParameterFactor = mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.get_RawValue(mdlSulcolGlobals.UnitType.US) * mSection.TrayGeometryData.TraySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US) / 6242.7999999999993;
			AddCurve(collection, 9, "MaxDp", cPerformancDiagramParameters.PressureDrop, "#0.0", chkPressureDrop.CheckState != CheckState.Unchecked, aTransposed: true);
			AddCurve(collection, 10, "MaxL", cPerformancDiagramParameters.WeirLoading, "#0.00", chkWeirLoading.CheckState != CheckState.Unchecked, aTransposed: false, CCurve.eCurveType.ctLine);
			AddCurve(collection, 11, "MinL", cPerformancDiagramParameters.MinWeirLoading, "#0.00", chkMinWeirLoading.CheckState != CheckState.Unchecked, aTransposed: false, CCurve.eCurveType.ctLine);
			AddCurve(collection, 12, "MaxDCVel", cPerformancDiagramParameters.MaxDCVelocity, "#0.00", chkMaxDCVelocity.CheckState != CheckState.Unchecked, aTransposed: false, CCurve.eCurveType.ctLine);
			cPerformancDiagramParameters = null;
			cPerformanceDiagram.Init(mSection, collection, mTrayCase);
			Cursor.Current = Cursors.WaitCursor;
			Hide();
			Application.DoEvents();
			cPerformanceDiagram.Create();
			Cursor.Current = Cursors.Default;
		}

		private void InitForm()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void frmPerformance_Disposed(object sender, EventArgs e)
		{
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			ClassExtensions.DisposeIfNotNothing(mPerformanceParameters);
			mPerformanceParameters = null;
		}

		private void frmPerformance_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
			else if (eventArgs.CloseReason == CloseReason.UserClosing)
			{
				eventArgs.Cancel = true;
				Hide();
			}
		}

		private void mTrayType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			SetWeepingLabel();
		}

		private void mWeepingValue_Changed(object aSender, EventArgs aArgs)
		{
			if (Operators.CompareString(mSection.TrayGeometryData.TrayType.RawValue, "SIEVE", TextCompare: false) == 0)
			{
				mSavedWeepingSIEVE = mWeepingValue.get_RawValue(mdlSulcolGlobals.UnitType.US);
			}
			else
			{
				mSavedWeepingVSFperVSFmin = mWeepingValue.get_RawValue(mdlSulcolGlobals.UnitType.US);
			}
		}

		public frmPerformance()
		{
			base.Disposed += frmPerformance_Disposed;
			base.FormClosing += frmPerformance_FormClosing;
			mFrothBackup = new CGUIValue();
			mFlood = new CGUIValue();
			mWeeping = new CGUIValue();
			mDryDrop = new CGUIValue();
			mDCVelocity = new CGUIValue();
			mSpray = new CGUIValue();
			mClearLiquidBackup = new CGUIValue();
			mMaxDryDrop = new CGUIValue();
			mPressureDrop = new CGUIValue();
			mWeirLoading = new CGUIValue();
			mMinWeirLoading = new CGUIValue();
			mMaxDCVelocity = new CGUIValue();
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			InitForm();
			mPerformanceParameters = new CPerformancDiagramParameters();
			Cursor.Current = Cursors.Default;
			InitCoponents();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}
	}
}
