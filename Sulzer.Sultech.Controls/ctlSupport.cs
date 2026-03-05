using System;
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
	public class ctlSupport : UserControl
	{
		private IContainer components;

		[AccessedThroughProperty("Frame1")]
		private GroupBox _Frame1;

		[AccessedThroughProperty("cboMaterial")]
		private ComboBox _cboMaterial;

		[AccessedThroughProperty("cboInternalType")]
		private ComboBox _cboInternalType;

		[AccessedThroughProperty("chkSupply")]
		private CheckBox _chkSupply;

		[AccessedThroughProperty("cboBeamMaterial")]
		private ComboBox _cboBeamMaterial;

		[AccessedThroughProperty("chkBeamSupply")]
		private CheckBox _chkBeamSupply;

		[AccessedThroughProperty("txtBeamWeight")]
		private Label _txtBeamWeight;

		[AccessedThroughProperty("lblBeamWeight")]
		private Label _lblBeamWeight;

		[AccessedThroughProperty("lblWeight")]
		private Label _lblWeight;

		[AccessedThroughProperty("lblHeight")]
		private Label _lblHeight;

		[AccessedThroughProperty("lblMaterial")]
		private Label _lblMaterial;

		[AccessedThroughProperty("txtHeight")]
		private Label _txtHeight;

		[AccessedThroughProperty("txtWeight")]
		private Label _txtWeight;

		[AccessedThroughProperty("txtNumberOfBeams")]
		private Label _txtNumberOfBeams;

		[AccessedThroughProperty("lblBeamType")]
		private Label _lblBeamType;

		[AccessedThroughProperty("txtBeamType")]
		private Label _txtBeamType;

		[AccessedThroughProperty("txtBeamHeight")]
		private Label _txtBeamHeight;

		[AccessedThroughProperty("lblBeamHeight")]
		private Label _lblBeamHeight;

		[AccessedThroughProperty("lbltType")]
		private Label _lbltType;

		[AccessedThroughProperty("txtCostFactor")]
		private Label _txtCostFactor;

		[AccessedThroughProperty("lblCostFactor")]
		private Label _lblCostFactor;

		[AccessedThroughProperty("lblBeamMaterial")]
		private Label _lblBeamMaterial;

		[AccessedThroughProperty("fraSupport")]
		private GroupBox _fraSupport;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		private CIntegerGuiValue mNoOfBeamsGui;

		[AccessedThroughProperty("mInternalTypeGui")]
		private CStringGuiValue _mInternalTypeGui;

		private CStringGuiValue mMaterialGui;

		private CGUIValue mHeightGui;

		private CGUIValue mWeightGui;

		private CGUIValue mCostfactorGui;

		private CStringGuiValue mBeamTypeGui;

		private CStringGuiValue mBeamMaterialGui;

		private CBoolGuiValue mBeamSupplyGui;

		private CGUIValue mBeamHeightGui;

		private CGUIValue mBeamWeightGui;

		private CBoolGuiValue mSupplyGui;

		private IErrorHandlerStrategy mErrorHandler;

		private CSection mSection;

		private InternalBase mInternal;

		private _IInternalResult mInternalResult;

		private CSupport mSupport;

		private CSupportResult mSupportResult;

		[AccessedThroughProperty("mNoOfBeams")]
		private CIntegerValue _mNoOfBeams;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		[AccessedThroughProperty("mMaterialProvider")]
		private CMaterialProvider _mMaterialProvider;

		private bool mInitializing;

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

		internal virtual ComboBox cboBeamMaterial
		{
			get
			{
				return _cboBeamMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboBeamMaterial = value;
			}
		}

		internal virtual CheckBox chkBeamSupply
		{
			get
			{
				return _chkBeamSupply;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkBeamSupply = value;
			}
		}

		internal virtual Label txtBeamWeight
		{
			get
			{
				return _txtBeamWeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBeamWeight = value;
			}
		}

		internal virtual Label lblBeamWeight
		{
			get
			{
				return _lblBeamWeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBeamWeight = value;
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

		internal virtual Label lblMaterial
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

		internal virtual Label txtNumberOfBeams
		{
			get
			{
				return _txtNumberOfBeams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNumberOfBeams = value;
			}
		}

		internal virtual Label lblBeamType
		{
			get
			{
				return _lblBeamType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBeamType = value;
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

		internal virtual Label txtBeamHeight
		{
			get
			{
				return _txtBeamHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtBeamHeight = value;
			}
		}

		internal virtual Label lblBeamHeight
		{
			get
			{
				return _lblBeamHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBeamHeight = value;
			}
		}

		internal virtual Label lbltType
		{
			get
			{
				return _lbltType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lbltType = value;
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

		internal virtual Label lblBeamMaterial
		{
			get
			{
				return _lblBeamMaterial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBeamMaterial = value;
			}
		}

		internal virtual GroupBox fraSupport
		{
			get
			{
				return _fraSupport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraSupport = value;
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

		private virtual CStringGuiValue mInternalTypeGui
		{
			get
			{
				return _mInternalTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mInternalTypeGui_Click;
				if (_mInternalTypeGui != null)
				{
					_mInternalTypeGui.Click -= obj;
				}
				_mInternalTypeGui = value;
				if (_mInternalTypeGui != null)
				{
					_mInternalTypeGui.Click += obj;
				}
			}
		}

		private virtual CIntegerValue mNoOfBeams
		{
			get
			{
				return _mNoOfBeams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mNoOfBeams_Changed;
				if (_mNoOfBeams != null)
				{
					_mNoOfBeams.Changed -= obj;
				}
				_mNoOfBeams = value;
				if (_mNoOfBeams != null)
				{
					_mNoOfBeams.Changed += obj;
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
			this.fraSupport = new System.Windows.Forms.GroupBox();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.cboMaterial = new System.Windows.Forms.ComboBox();
			this.cboInternalType = new System.Windows.Forms.ComboBox();
			this.chkSupply = new System.Windows.Forms.CheckBox();
			this.cboBeamMaterial = new System.Windows.Forms.ComboBox();
			this.chkBeamSupply = new System.Windows.Forms.CheckBox();
			this.txtBeamWeight = new System.Windows.Forms.Label();
			this.lblBeamWeight = new System.Windows.Forms.Label();
			this.lblWeight = new System.Windows.Forms.Label();
			this.lblHeight = new System.Windows.Forms.Label();
			this.lblMaterial = new System.Windows.Forms.Label();
			this.txtHeight = new System.Windows.Forms.Label();
			this.txtWeight = new System.Windows.Forms.Label();
			this.txtNumberOfBeams = new System.Windows.Forms.Label();
			this.lblBeamType = new System.Windows.Forms.Label();
			this.txtBeamType = new System.Windows.Forms.Label();
			this.txtBeamHeight = new System.Windows.Forms.Label();
			this.lblBeamHeight = new System.Windows.Forms.Label();
			this.lbltType = new System.Windows.Forms.Label();
			this.txtCostFactor = new System.Windows.Forms.Label();
			this.lblCostFactor = new System.Windows.Forms.Label();
			this.lblBeamMaterial = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.fraSupport.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.fraSupport.BackColor = System.Drawing.SystemColors.Control;
			this.fraSupport.Controls.Add(this.Frame1);
			this.fraSupport.Controls.Add(this.cboMaterial);
			this.fraSupport.Controls.Add(this.cboInternalType);
			this.fraSupport.Controls.Add(this.chkSupply);
			this.fraSupport.Controls.Add(this.cboBeamMaterial);
			this.fraSupport.Controls.Add(this.chkBeamSupply);
			this.fraSupport.Controls.Add(this.txtBeamWeight);
			this.fraSupport.Controls.Add(this.lblBeamWeight);
			this.fraSupport.Controls.Add(this.lblWeight);
			this.fraSupport.Controls.Add(this.lblHeight);
			this.fraSupport.Controls.Add(this.lblMaterial);
			this.fraSupport.Controls.Add(this.txtHeight);
			this.fraSupport.Controls.Add(this.txtWeight);
			this.fraSupport.Controls.Add(this.txtNumberOfBeams);
			this.fraSupport.Controls.Add(this.lblBeamType);
			this.fraSupport.Controls.Add(this.txtBeamType);
			this.fraSupport.Controls.Add(this.txtBeamHeight);
			this.fraSupport.Controls.Add(this.lblBeamHeight);
			this.fraSupport.Controls.Add(this.lbltType);
			this.fraSupport.Controls.Add(this.txtCostFactor);
			this.fraSupport.Controls.Add(this.lblCostFactor);
			this.fraSupport.Controls.Add(this.lblBeamMaterial);
			this.fraSupport.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.fraSupport.Location = new System.Drawing.Point(0, 0));
			this.fraSupport.Name = "fraSupport";
			System.Windows.Forms.Padding padding2 = (this.fraSupport.Padding = new System.Windows.Forms.Padding(0));
			this.fraSupport.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.fraSupport.Size = new System.Drawing.Size(165, 209));
			this.fraSupport.TabIndex = 0;
			this.fraSupport.TabStop = false;
			this.fraSupport.Text = "Support ";
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(1, 118));
			this.Frame1.Name = "Frame1";
			padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(165, 2));
			this.Frame1.TabIndex = 20;
			this.Frame1.TabStop = false;
			this.cboMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboMaterial.Location = new System.Drawing.Point(71, 37));
			this.cboMaterial.Name = "cboMaterial";
			this.cboMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboMaterial.Size = new System.Drawing.Size(74, 21));
			this.cboMaterial.Sorted = true;
			this.cboMaterial.TabIndex = 2;
			this.cboInternalType.BackColor = System.Drawing.SystemColors.Window;
			this.cboInternalType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboInternalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboInternalType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboInternalType.Location = new System.Drawing.Point(71, 16));
			this.cboInternalType.Name = "cboInternalType";
			this.cboInternalType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboInternalType.Size = new System.Drawing.Size(74, 21));
			this.cboInternalType.Sorted = true;
			this.cboInternalType.TabIndex = 1;
			this.chkSupply.AutoSize = true;
			this.chkSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSupply.Checked = true;
			this.chkSupply.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSupply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkSupply.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkSupply.Location = new System.Drawing.Point(107, 100));
			this.chkSupply.Name = "chkSupply";
			this.chkSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSupply.Size = new System.Drawing.Size(55, 17));
			this.chkSupply.TabIndex = 3;
			this.chkSupply.TabStop = false;
			this.chkSupply.Text = "Supply";
			this.chkSupply.UseVisualStyleBackColor = false;
			this.cboBeamMaterial.BackColor = System.Drawing.SystemColors.Window;
			this.cboBeamMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboBeamMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboBeamMaterial.Enabled = false;
			this.cboBeamMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboBeamMaterial.Location = new System.Drawing.Point(71, 161));
			this.cboBeamMaterial.Name = "cboBeamMaterial";
			this.cboBeamMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboBeamMaterial.Size = new System.Drawing.Size(74, 21));
			this.cboBeamMaterial.Sorted = true;
			this.cboBeamMaterial.TabIndex = 4;
			this.cboBeamMaterial.Visible = false;
			this.chkBeamSupply.AutoSize = true;
			this.chkBeamSupply.BackColor = System.Drawing.SystemColors.Control;
			this.chkBeamSupply.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkBeamSupply.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkBeamSupply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.chkBeamSupply.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.chkBeamSupply.Location = new System.Drawing.Point(107, 142));
			this.chkBeamSupply.Name = "chkBeamSupply";
			this.chkBeamSupply.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkBeamSupply.Size = new System.Drawing.Size(55, 17));
			this.chkBeamSupply.TabIndex = 5;
			this.chkBeamSupply.TabStop = false;
			this.chkBeamSupply.Text = "Supply";
			this.chkBeamSupply.UseVisualStyleBackColor = false;
			this.txtBeamWeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBeamWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBeamWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBeamWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBeamWeight.Location = new System.Drawing.Point(71, 185));
			this.txtBeamWeight.Name = "txtBeamWeight";
			this.txtBeamWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBeamWeight.Size = new System.Drawing.Size(42, 18));
			this.txtBeamWeight.TabIndex = 22;
			this.lblBeamWeight.AutoSize = true;
			this.lblBeamWeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblBeamWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBeamWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblBeamWeight.Location = new System.Drawing.Point(3, 185));
			this.lblBeamWeight.Name = "lblBeamWeight";
			this.lblBeamWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBeamWeight.Size = new System.Drawing.Size(62, 13));
			this.lblBeamWeight.TabIndex = 21;
			this.lblBeamWeight.Text = "Weight [kg]";
			this.lblBeamWeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblWeight.AutoSize = true;
			this.lblWeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeight.Location = new System.Drawing.Point(3, 81));
			this.lblWeight.Name = "lblWeight";
			this.lblWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeight.Size = new System.Drawing.Size(62, 13));
			this.lblWeight.TabIndex = 19;
			this.lblWeight.Text = "Weight [kg]";
			this.lblWeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblHeight.AutoSize = true;
			this.lblHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblHeight.Location = new System.Drawing.Point(3, 62));
			this.lblHeight.Name = "lblHeight";
			this.lblHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblHeight.Size = new System.Drawing.Size(63, 13));
			this.lblHeight.TabIndex = 18;
			this.lblHeight.Text = "Height [mm]";
			this.lblHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMaterial.AutoSize = true;
			this.lblMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblMaterial.Location = new System.Drawing.Point(3, 40));
			this.lblMaterial.Name = "lblMaterial";
			this.lblMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaterial.Size = new System.Drawing.Size(44, 13));
			this.lblMaterial.TabIndex = 17;
			this.lblMaterial.Text = "Material";
			this.lblMaterial.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtHeight.Location = new System.Drawing.Point(71, 60));
			this.txtHeight.Name = "txtHeight";
			this.txtHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtHeight.Size = new System.Drawing.Size(42, 18));
			this.txtHeight.TabIndex = 16;
			this.txtWeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtWeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtWeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtWeight.Location = new System.Drawing.Point(71, 80));
			this.txtWeight.Name = "txtWeight";
			this.txtWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtWeight.Size = new System.Drawing.Size(42, 18));
			this.txtWeight.TabIndex = 15;
			this.txtNumberOfBeams.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtNumberOfBeams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNumberOfBeams.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtNumberOfBeams.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNumberOfBeams.Location = new System.Drawing.Point(71, 121));
			this.txtNumberOfBeams.Name = "txtNumberOfBeams";
			this.txtNumberOfBeams.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNumberOfBeams.Size = new System.Drawing.Size(11, 18));
			this.txtNumberOfBeams.TabIndex = 14;
			this.lblBeamType.AutoSize = true;
			this.lblBeamType.BackColor = System.Drawing.SystemColors.Control;
			this.lblBeamType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBeamType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblBeamType.Location = new System.Drawing.Point(3, 123));
			this.lblBeamType.Name = "lblBeamType";
			this.lblBeamType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBeamType.Size = new System.Drawing.Size(57, 13));
			this.lblBeamType.TabIndex = 13;
			this.lblBeamType.Text = "Beam type";
			this.lblBeamType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtBeamType.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBeamType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBeamType.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBeamType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBeamType.Location = new System.Drawing.Point(85, 121));
			this.txtBeamType.Name = "txtBeamType";
			this.txtBeamType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBeamType.Size = new System.Drawing.Size(58, 18));
			this.txtBeamType.TabIndex = 12;
			this.txtBeamHeight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtBeamHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBeamHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtBeamHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtBeamHeight.Location = new System.Drawing.Point(71, 141));
			this.txtBeamHeight.Name = "txtBeamHeight";
			this.txtBeamHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtBeamHeight.Size = new System.Drawing.Size(36, 18));
			this.txtBeamHeight.TabIndex = 11;
			this.lblBeamHeight.AutoSize = true;
			this.lblBeamHeight.BackColor = System.Drawing.SystemColors.Control;
			this.lblBeamHeight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBeamHeight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblBeamHeight.Location = new System.Drawing.Point(3, 142));
			this.lblBeamHeight.Name = "lblBeamHeight";
			this.lblBeamHeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBeamHeight.Size = new System.Drawing.Size(60, 13));
			this.lblBeamHeight.TabIndex = 10;
			this.lblBeamHeight.Text = "B. hgt [mm]";
			this.lblBeamHeight.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lbltType.AutoSize = true;
			this.lbltType.BackColor = System.Drawing.SystemColors.Control;
			this.lbltType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lbltType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lbltType.Location = new System.Drawing.Point(3, 19));
			this.lbltType.Name = "lbltType";
			this.lbltType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lbltType.Size = new System.Drawing.Size(31, 13));
			this.lbltType.TabIndex = 9;
			this.lbltType.Text = "Type";
			this.lbltType.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtCostFactor.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCostFactor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCostFactor.Location = new System.Drawing.Point(71, 99));
			this.txtCostFactor.Name = "txtCostFactor";
			this.txtCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCostFactor.Size = new System.Drawing.Size(36, 18));
			this.txtCostFactor.TabIndex = 8;
			this.lblCostFactor.AutoSize = true;
			this.lblCostFactor.BackColor = System.Drawing.SystemColors.Control;
			this.lblCostFactor.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCostFactor.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCostFactor.Location = new System.Drawing.Point(3, 100));
			this.lblCostFactor.Name = "lblCostFactor";
			this.lblCostFactor.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCostFactor.Size = new System.Drawing.Size(58, 13));
			this.lblCostFactor.TabIndex = 7;
			this.lblCostFactor.Text = "Cost factor";
			this.lblCostFactor.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblBeamMaterial.AutoSize = true;
			this.lblBeamMaterial.BackColor = System.Drawing.SystemColors.Control;
			this.lblBeamMaterial.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBeamMaterial.Enabled = false;
			this.lblBeamMaterial.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblBeamMaterial.Location = new System.Drawing.Point(3, 163));
			this.lblBeamMaterial.Name = "lblBeamMaterial";
			this.lblBeamMaterial.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBeamMaterial.Size = new System.Drawing.Size(44, 13));
			this.lblBeamMaterial.TabIndex = 6;
			this.lblBeamMaterial.Text = "Material";
			this.lblBeamMaterial.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblBeamMaterial.Visible = false;
			this.epError.ContainerControl = this;
			this.epWarning.ContainerControl = this;
			this.Controls.Add(this.fraSupport);
			this.Name = "ctlSupport";
			size2 = (this.Size = new System.Drawing.Size(169, 211));
			this.fraSupport.ResumeLayout(false);
			this.fraSupport.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public ctlSupport()
		{
			base.Disposed += ctlSupport_Disposed;
			mNoOfBeamsGui = new CIntegerGuiValue();
			mMaterialGui = new CStringGuiValue();
			mHeightGui = new CGUIValue();
			mWeightGui = new CGUIValue();
			mCostfactorGui = new CGUIValue();
			mBeamTypeGui = new CStringGuiValue();
			mBeamMaterialGui = new CStringGuiValue();
			mBeamSupplyGui = new CBoolGuiValue();
			mBeamHeightGui = new CGUIValue();
			mBeamWeightGui = new CGUIValue();
			mSupplyGui = new CBoolGuiValue();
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
			mSupport = (CSupport)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			mInternal = mSupport;
			mSupportResult = (CSupportResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			mInternalResult = mSupportResult;
			mMaterialProvider = mdlSulcolGlobals.gProject.MaterialProvider;
			InitComponent();
			mMaterialProvider_ModeChanged(CMaterialProvider.eMaterialMode.UNDEF);
			mNoOfBeams_Changed(mNoOfBeams, new ValueChangedEventArgs<double>(mNoOfBeams.get_RawValue(aForceThrough: false)));
			mDiameter_Changed(mDiameter, new ValueChangedEventArgs<double>(mDiameter.get_RawValue(mdlSulcolGlobals.UnitType.US)));
			mInitializing = false;
		}

		public void ReInit()
		{
			FillMaterialCombo();
		}

		private void InitComponent()
		{
			mInternalTypeGui = new CStringGuiValue();
			mMaterialGui = new CStringGuiValue();
			mBeamMaterialGui = new CStringGuiValue();
			mNoOfBeamsGui = new CIntegerGuiValue();
			mHeightGui = new CGUIValue();
			mWeightGui = new CGUIValue();
			mCostfactorGui = new CGUIValue();
			mBeamTypeGui = new CStringGuiValue();
			mBeamSupplyGui = new CBoolGuiValue();
			mBeamHeightGui = new CGUIValue();
			mBeamWeightGui = new CGUIValue();
			mSupplyGui = new CBoolGuiValue();
			FillCombos();
			mNoOfBeams = mSupportResult.NumberOfBeams;
			mDiameter = mSection.GeometryData.Diameter;
			mInternalTypeGui.Init(mInternal.InternalType, mErrorHandler).ConnectComboBox(cboInternalType, cboInternalType_Leave, cboInternalType_SelectedIndexChanged);
			mMaterialGui.Init(mInternal.Material, mErrorHandler).ConnectComboBox(cboMaterial, null, cboMaterial_SelectedIndexChanged);
			mBeamMaterialGui.Init(mSupport.BeamMaterial, mErrorHandler).ConnectComboBox(cboBeamMaterial, cboBeamMaterial_TextChanged);
			mBeamSupplyGui.Init(mSupport.BeamSupply).ConnectCheckBox(chkBeamSupply);
			mSupplyGui.Init(mInternal.Supply).ConnectCheckBox(chkSupply);
			mHeightGui.Init(mInternalResult.Height, mErrorHandler).ConnectLabel(txtHeight).ConnectUnitTypeLabel(lblHeight);
			mWeightGui.Init(mInternalResult.Weight, mErrorHandler).ConnectLabel(txtWeight).ConnectUnitTypeLabel(lblWeight);
			mCostfactorGui.Init(mInternalResult.CostFactor, mErrorHandler).ConnectLabel(txtCostFactor);
			mNoOfBeamsGui.Init(mSupportResult.NumberOfBeams, mErrorHandler).ConnectLabel(txtNumberOfBeams);
			mBeamTypeGui.Init(mSupportResult.BeamType, mErrorHandler).ConnectLabel(txtBeamType);
			mBeamHeightGui.Init(mSupportResult.BeamHeight, mErrorHandler).ConnectLabel(txtBeamHeight).ConnectUnitTypeLabel(lblBeamHeight);
			mBeamWeightGui.Init(mSupportResult.BeamWeight, mErrorHandler).ConnectLabel(txtBeamWeight).ConnectUnitTypeLabel(lblBeamWeight);
			if (!mSection.IsLast())
			{
				fraSupport.Enabled = !mSection.NextSection.Mixed.RawValue;
			}
			else
			{
				fraSupport.Enabled = true;
			}
		}

		private void FillCombos()
		{
			FillTypeCombo();
			FillMaterialCombo();
		}

		private void FillTypeCombo()
		{
			double sI = mSection.PackingGeometryData.Diameter.SI;
			cboInternalType.Items.Clear();
			short num = 0;
			checked
			{
				do
				{
					if ((mdlSulcolGlobals.rtmindiam[num] <= sI) & (mdlSulcolGlobals.rtmaxdiam[num] >= sI))
					{
						cboInternalType.Items.Add(mdlSulcolGlobals.typert[num]);
					}
					num = (short)unchecked(num + 1);
				}
				while (num <= 11);
				if (mInternalTypeGui != null)
				{
					mInternalTypeGui.ReInit();
				}
			}
		}

		private void FillMaterialCombo()
		{
			cboMaterial.Items.Clear();
			checked
			{
				switch (mInternal.InternalType.RawValue)
				{
				case "TEG":
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(13)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case "TEC":
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(16)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case "TGK":
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(8)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(10)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(12)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case "TSK":
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(8)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(12)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				case "NONE":
					cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(7)).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
					break;
				default:
				{
					short num = 0;
					do
					{
						cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(unchecked((int)num))).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num = (short)unchecked(num + 1);
					}
					while (num <= 7);
					num = 14;
					do
					{
						cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(unchecked((int)num))).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num = (short)unchecked(num + 1);
					}
					while (num <= 15);
					num = 17;
					do
					{
						cboMaterial.Items.Add(mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(Conversions.ToString(unchecked((int)num))).get_Description(CMaterialProvider.eMaterialMode.UNDEF));
						num = (short)unchecked(num + 1);
					}
					while (num <= 24);
					break;
				}
				}
				cboBeamMaterial.Items.Clear();
				int beamMaterialCount = mMaterialProvider.BeamMaterialCount;
				for (int i = 1; i <= beamMaterialCount; i++)
				{
					string text = mMaterialProvider.get_BeamMaterials(i.ToString()).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
					if (Operators.CompareString(text, "NONE", TextCompare: false) != 0)
					{
						cboBeamMaterial.Items.Add(text);
					}
				}
				cboBeamMaterial.Items.Add("NONE");
				if ((Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) != 0) & (Operators.CompareString(mInternal.Material.RawValue, "NONE", TextCompare: false) == 0))
				{
					mInternal.Material.RawValue = mSection.GeometryData.MaterialType.RawValue;
				}
				mMaterialGui.ReInit();
				mBeamMaterialGui.ReInit();
			}
		}

		private void cboBeamMaterial_TextChanged(object eventSender, EventArgs eventArgs)
		{
		}

		private void cboInternalType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mSupportResult.BeamType.RawValue = string.Empty;
				if (!mdlSulcolGlobals.gIgnoreEvents)
				{
					DoCalculate();
				}
			}
		}

		private void cboInternalType_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculate();
		}

		private void cboMaterial_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculate();
			}
		}

		private void DoCalculate()
		{
			if (mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				mErrorHandler.ResetErrors(new Control[2] { cboInternalType, cboMaterial });
				mdlInternalsCalc.CalculateInternals(mSection);
				DisplayAccumulatedErrorsAndWarnings();
			}
		}

		private void DisplayAccumulatedErrorsAndWarnings()
		{
			if (mInternalTypeGui != null)
			{
				mInternalTypeGui.DisplayErrorOrWarning();
				mMaterialGui.DisplayErrorOrWarning();
			}
		}

		private void mDiameter_Changed(object aSender, EventArgs aArgs)
		{
			FillTypeCombo();
		}

		private void mInternalTypeGui_Click()
		{
			if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				mInternal.Material.RawValue = "NONE";
			}
			FillMaterialCombo();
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

		private void mNoOfBeams_Changed(object aSender, EventArgs aArgs)
		{
			cboBeamMaterial.Enabled = mNoOfBeams.get_RawValue(aForceThrough: false) != 0;
			cboBeamMaterial.Visible = cboBeamMaterial.Enabled;
			lblBeamMaterial.Enabled = cboBeamMaterial.Enabled;
			lblBeamMaterial.Visible = cboBeamMaterial.Enabled;
			if (Strings.Len(mSupport.BeamMaterial.RawValue) == 0)
			{
				if (Operators.CompareString(mInternal.InternalType.RawValue, "NONE", TextCompare: false) == 0)
				{
					mSupport.BeamMaterial.RawValue = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.SectionInternals.Internals[Conversions.ToString(1)], null, "Material", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null));
				}
				else
				{
					mSupport.BeamMaterial.RawValue = mInternal.Material.RawValue;
				}
				if (Operators.CompareString(mSupport.BeamMaterial.RawValue, "NONE", TextCompare: false) != 0 && Operators.CompareString(mMaterialProvider.get_BeamMaterials(mSupport.BeamMaterial.RawValue).get_Description(CMaterialProvider.eMaterialMode.UNDEF), "NONE", TextCompare: false) == 0)
				{
					mSupport.BeamMaterial.RawValue = mMaterialProvider.get_InternalMaterials("1.4404").get_Description(CMaterialProvider.eMaterialMode.UNDEF);
				}
			}
		}

		private void DoDisposing()
		{
			DisposeGuiValues();
			mDiameter = null;
			mMaterialProvider = null;
			mErrorHandler = null;
			mSection = null;
			mInternal = null;
			mInternalResult = null;
			mSupport = null;
			mSupportResult = null;
			mNoOfBeams = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mNoOfBeamsGui);
			mNoOfBeamsGui = null;
			ClassExtensions.DisposeIfNotNothing(mInternalTypeGui);
			mInternalTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mMaterialGui);
			mMaterialGui = null;
			ClassExtensions.DisposeIfNotNothing(mHeightGui);
			mHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeightGui);
			mWeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mCostfactorGui);
			mCostfactorGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamTypeGui);
			mBeamTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamMaterialGui);
			mBeamMaterialGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamSupplyGui);
			mBeamSupplyGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamHeightGui);
			mBeamHeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mBeamWeightGui);
			mBeamWeightGui = null;
			ClassExtensions.DisposeIfNotNothing(mSupplyGui);
			mSupplyGui = null;
		}

		private void ctlSupport_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
