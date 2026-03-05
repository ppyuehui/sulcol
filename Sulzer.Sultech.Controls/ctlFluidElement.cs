using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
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
	public class ctlFluidElement : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("chkPressureDropRelevant")]
		private CheckBox _chkPressureDropRelevant;

		[AccessedThroughProperty("fraLine")]
		private GroupBox _fraLine;

		[AccessedThroughProperty("txtDescription")]
		private TextBox _txtDescription;

		[AccessedThroughProperty("txtSigma")]
		private TextBox _txtSigma;

		[AccessedThroughProperty("txtRhoL")]
		private TextBox _txtRhoL;

		[AccessedThroughProperty("txtRhoG")]
		private TextBox _txtRhoG;

		[AccessedThroughProperty("txtFlowG")]
		private TextBox _txtFlowG;

		[AccessedThroughProperty("txtFlowL")]
		private TextBox _txtFlowL;

		[AccessedThroughProperty("txtEtaL")]
		private TextBox _txtEtaL;

		[AccessedThroughProperty("txtEtaG")]
		private TextBox _txtEtaG;

		[AccessedThroughProperty("lblDCFrothBackup")]
		private Label _lblDCFrothBackup;

		[AccessedThroughProperty("lblDCVelocity")]
		private Label _lblDCVelocity;

		[AccessedThroughProperty("lblDryDrop")]
		private Label _lblDryDrop;

		[AccessedThroughProperty("lblPressureDrop")]
		private Label _lblPressureDrop;

		[AccessedThroughProperty("lblWeirLoading")]
		private Label _lblWeirLoading;

		[AccessedThroughProperty("lblFlood")]
		private Label _lblFlood;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("mnuCalculateVaporDensity")]
		private ContextMenuStrip _mnuCalculateVaporDensity;

		[AccessedThroughProperty("itmCalculateVaporDensity")]
		private ToolStripMenuItem _itmCalculateVaporDensity;

		private CGUIValue mFlowGGui;

		private CGUIValue mFlowLGui;

		private CGUIValue mRhoGGui;

		private CGUIValue mRhoLGui;

		private CGUIValue mSigmaGui;

		private CGUIValue mEtaGGui;

		private CGUIValue mEtaLGui;

		private CStringGuiValue mDescriptionGui;

		private CBoolGuiValue mRelevaltForPressureDropGui;

		private CGUIValue mUsefulCapacityGui;

		private CGUIValue mFloodGui;

		private CGUIValue mWeirloadingGui;

		private CGUIValue mDryDropGui;

		private CGUIValue mPressureDropGui;

		private CGUIValue mDCVelocityGui;

		private CGUIValue mDCFrothBackupInPercentGui;

		[AccessedThroughProperty("mDryDropUnitProperty")]
		private CProperty _mDryDropUnitProperty;

		private CFluidElement mFluidElement;

		private CTrayResultElement mResultElelment;

		private IErrorHandlerStrategy mErrorHandler;

		private bool mInitializing;

		internal virtual CheckBox chkPressureDropRelevant
		{
			get
			{
				return _chkPressureDropRelevant;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkPressureDropRelevant = value;
			}
		}

		internal virtual GroupBox fraLine
		{
			get
			{
				return _fraLine;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraLine = value;
			}
		}

		internal virtual TextBox txtDescription
		{
			get
			{
				return _txtDescription;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtDescription != null)
				{
					_txtDescription.DragOver -= value2;
					_txtDescription.DragDrop -= value3;
				}
				_txtDescription = value;
				if (_txtDescription != null)
				{
					_txtDescription.DragOver += value2;
					_txtDescription.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtSigma
		{
			get
			{
				return _txtSigma;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtSigma != null)
				{
					_txtSigma.DragOver -= value2;
					_txtSigma.DragDrop -= value3;
				}
				_txtSigma = value;
				if (_txtSigma != null)
				{
					_txtSigma.DragOver += value2;
					_txtSigma.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoL
		{
			get
			{
				return _txtRhoL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtRhoL != null)
				{
					_txtRhoL.DragOver -= value2;
					_txtRhoL.DragDrop -= value3;
				}
				_txtRhoL = value;
				if (_txtRhoL != null)
				{
					_txtRhoL.DragOver += value2;
					_txtRhoL.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtRhoG
		{
			get
			{
				return _txtRhoG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = txtRhoG_MouseDown;
				DragEventHandler value3 = txtDescription_DragOver;
				DragEventHandler value4 = txtDescription_DragDrop;
				if (_txtRhoG != null)
				{
					_txtRhoG.MouseDown -= value2;
					_txtRhoG.DragOver -= value3;
					_txtRhoG.DragDrop -= value4;
				}
				_txtRhoG = value;
				if (_txtRhoG != null)
				{
					_txtRhoG.MouseDown += value2;
					_txtRhoG.DragOver += value3;
					_txtRhoG.DragDrop += value4;
				}
			}
		}

		internal virtual TextBox txtFlowG
		{
			get
			{
				return _txtFlowG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtFlowG != null)
				{
					_txtFlowG.DragOver -= value2;
					_txtFlowG.DragDrop -= value3;
				}
				_txtFlowG = value;
				if (_txtFlowG != null)
				{
					_txtFlowG.DragOver += value2;
					_txtFlowG.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtFlowL
		{
			get
			{
				return _txtFlowL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtFlowL != null)
				{
					_txtFlowL.DragOver -= value2;
					_txtFlowL.DragDrop -= value3;
				}
				_txtFlowL = value;
				if (_txtFlowL != null)
				{
					_txtFlowL.DragOver += value2;
					_txtFlowL.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtEtaL
		{
			get
			{
				return _txtEtaL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtEtaL != null)
				{
					_txtEtaL.DragOver -= value2;
					_txtEtaL.DragDrop -= value3;
				}
				_txtEtaL = value;
				if (_txtEtaL != null)
				{
					_txtEtaL.DragOver += value2;
					_txtEtaL.DragDrop += value3;
				}
			}
		}

		internal virtual TextBox txtEtaG
		{
			get
			{
				return _txtEtaG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = txtDescription_DragOver;
				DragEventHandler value3 = txtDescription_DragDrop;
				if (_txtEtaG != null)
				{
					_txtEtaG.DragOver -= value2;
					_txtEtaG.DragDrop -= value3;
				}
				_txtEtaG = value;
				if (_txtEtaG != null)
				{
					_txtEtaG.DragOver += value2;
					_txtEtaG.DragDrop += value3;
				}
			}
		}

		internal virtual Label lblDCFrothBackup
		{
			get
			{
				return _lblDCFrothBackup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCFrothBackup = value;
			}
		}

		internal virtual Label lblDCVelocity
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

		internal virtual Label lblDryDrop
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

		internal virtual Label lblWeirLoading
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

		internal virtual Label lblFlood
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

		public int hWnd => base.Handle.ToInt32();

		public string FluidElementId => mFluidElement.id;

		private ctlControlList MyParent => (ctlControlList)Parent;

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
			this.chkPressureDropRelevant = new System.Windows.Forms.CheckBox();
			this.txtSigma = new System.Windows.Forms.TextBox();
			this.txtRhoL = new System.Windows.Forms.TextBox();
			this.txtRhoG = new System.Windows.Forms.TextBox();
			this.txtFlowG = new System.Windows.Forms.TextBox();
			this.txtFlowL = new System.Windows.Forms.TextBox();
			this.txtEtaL = new System.Windows.Forms.TextBox();
			this.txtEtaG = new System.Windows.Forms.TextBox();
			this.fraLine = new System.Windows.Forms.GroupBox();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.lblDCFrothBackup = new System.Windows.Forms.Label();
			this.lblDCVelocity = new System.Windows.Forms.Label();
			this.lblDryDrop = new System.Windows.Forms.Label();
			this.lblPressureDrop = new System.Windows.Forms.Label();
			this.lblWeirLoading = new System.Windows.Forms.Label();
			this.lblFlood = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.mnuCalculateVaporDensity = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.itmCalculateVaporDensity = new System.Windows.Forms.ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.mnuCalculateVaporDensity.SuspendLayout();
			this.SuspendLayout();
			this.chkPressureDropRelevant.BackColor = System.Drawing.SystemColors.Control;
			this.chkPressureDropRelevant.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPressureDropRelevant.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.chkPressureDropRelevant.Location = new System.Drawing.Point(682, 4));
			this.chkPressureDropRelevant.Name = "chkPressureDropRelevant";
			this.chkPressureDropRelevant.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.chkPressureDropRelevant.Size = new System.Drawing.Size(17, 17));
			this.chkPressureDropRelevant.TabIndex = 10;
			this.chkPressureDropRelevant.Text = "Check1";
			this.ToolTip1.SetToolTip(this.chkPressureDropRelevant, "Relevant for pressure drop");
			this.chkPressureDropRelevant.UseVisualStyleBackColor = false;
			this.txtSigma.AcceptsReturn = true;
			this.txtSigma.AllowDrop = true;
			this.txtSigma.BackColor = System.Drawing.SystemColors.Window;
			this.txtSigma.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSigma.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSigma.Location = new System.Drawing.Point(299, 3));
			this.txtSigma.MaxLength = 20;
			this.txtSigma.Name = "txtSigma";
			this.txtSigma.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSigma.Size = new System.Drawing.Size(42, 20));
			this.txtSigma.TabIndex = 5;
			this.ToolTip1.SetToolTip(this.txtSigma, "Surface tension");
			this.txtRhoL.AcceptsReturn = true;
			this.txtRhoL.AllowDrop = true;
			this.txtRhoL.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoL.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoL.Location = new System.Drawing.Point(249, 3));
			this.txtRhoL.MaxLength = 20;
			this.txtRhoL.Name = "txtRhoL";
			this.txtRhoL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoL.Size = new System.Drawing.Size(50, 20));
			this.txtRhoL.TabIndex = 4;
			this.ToolTip1.SetToolTip(this.txtRhoL, "Liquid density");
			this.txtRhoG.AcceptsReturn = true;
			this.txtRhoG.AllowDrop = true;
			this.txtRhoG.BackColor = System.Drawing.SystemColors.Window;
			this.txtRhoG.ContextMenuStrip = this.mnuCalculateVaporDensity;
			this.txtRhoG.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRhoG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRhoG.Location = new System.Drawing.Point(199, 3));
			this.txtRhoG.MaxLength = 20;
			this.txtRhoG.Name = "txtRhoG";
			this.txtRhoG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRhoG.Size = new System.Drawing.Size(50, 20));
			this.txtRhoG.TabIndex = 3;
			this.ToolTip1.SetToolTip(this.txtRhoG, "Gas density");
			this.txtFlowG.AcceptsReturn = true;
			this.txtFlowG.AllowDrop = true;
			this.txtFlowG.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowG.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowG.Location = new System.Drawing.Point(65, 3));
			this.txtFlowG.MaxLength = 20;
			this.txtFlowG.Name = "txtFlowG";
			this.txtFlowG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowG.Size = new System.Drawing.Size(67, 20));
			this.txtFlowG.TabIndex = 1;
			this.ToolTip1.SetToolTip(this.txtFlowG, "Gas load");
			this.txtFlowL.AcceptsReturn = true;
			this.txtFlowL.AllowDrop = true;
			this.txtFlowL.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowL.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowL.Location = new System.Drawing.Point(132, 3));
			this.txtFlowL.MaxLength = 20;
			this.txtFlowL.Name = "txtFlowL";
			this.txtFlowL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowL.Size = new System.Drawing.Size(67, 20));
			this.txtFlowL.TabIndex = 2;
			this.ToolTip1.SetToolTip(this.txtFlowL, "Liquid load");
			this.txtEtaL.AcceptsReturn = true;
			this.txtEtaL.AllowDrop = true;
			this.txtEtaL.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaL.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaL.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaL.Location = new System.Drawing.Point(341, 3));
			this.txtEtaL.MaxLength = 20;
			this.txtEtaL.Name = "txtEtaL";
			this.txtEtaL.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaL.Size = new System.Drawing.Size(42, 20));
			this.txtEtaL.TabIndex = 6;
			this.ToolTip1.SetToolTip(this.txtEtaL, "Liquid viscosity");
			this.txtEtaG.AcceptsReturn = true;
			this.txtEtaG.AllowDrop = true;
			this.txtEtaG.BackColor = System.Drawing.SystemColors.Window;
			this.txtEtaG.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEtaG.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEtaG.Location = new System.Drawing.Point(383, 3));
			this.txtEtaG.MaxLength = 20;
			this.txtEtaG.Name = "txtEtaG";
			this.txtEtaG.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEtaG.Size = new System.Drawing.Size(42, 20));
			this.txtEtaG.TabIndex = 7;
			this.ToolTip1.SetToolTip(this.txtEtaG, "Gas viscosity");
			this.fraLine.BackColor = System.Drawing.SystemColors.Control;
			this.fraLine.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraLine.Location = new System.Drawing.Point(432, -13));
			this.fraLine.Name = "fraLine";
			System.Windows.Forms.Padding padding2 = (this.fraLine.Padding = new System.Windows.Forms.Padding(0));
			this.fraLine.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraLine.Size = new System.Drawing.Size(2, 49));
			this.fraLine.TabIndex = 8;
			this.fraLine.TabStop = false;
			this.txtDescription.AcceptsReturn = true;
			this.txtDescription.AllowDrop = true;
			this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
			this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDescription.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDescription.Location = new System.Drawing.Point(8, 3));
			this.txtDescription.MaxLength = 10;
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDescription.Size = new System.Drawing.Size(49, 20));
			this.txtDescription.TabIndex = 0;
			this.txtDescription.Text = "Load1";
			this.lblDCFrothBackup.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDCFrothBackup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDCFrothBackup.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCFrothBackup.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDCFrothBackup.Location = new System.Drawing.Point(648, 3));
			this.lblDCFrothBackup.Name = "lblDCFrothBackup";
			this.lblDCFrothBackup.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCFrothBackup.Size = new System.Drawing.Size(32, 17));
			this.lblDCFrothBackup.TabIndex = 16;
			this.lblDCFrothBackup.Text = "0";
			this.lblDCVelocity.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDCVelocity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDCVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCVelocity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDCVelocity.Location = new System.Drawing.Point(608, 3));
			this.lblDCVelocity.Name = "lblDCVelocity";
			this.lblDCVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCVelocity.Size = new System.Drawing.Size(39, 17));
			this.lblDCVelocity.TabIndex = 15;
			this.lblDCVelocity.Text = "0";
			this.lblDryDrop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDryDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDryDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDryDrop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDryDrop.Location = new System.Drawing.Point(568, 3));
			this.lblDryDrop.Name = "lblDryDrop";
			this.lblDryDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDryDrop.Size = new System.Drawing.Size(39, 17));
			this.lblDryDrop.TabIndex = 14;
			this.lblDryDrop.Text = "0";
			this.lblPressureDrop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblPressureDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPressureDrop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPressureDrop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblPressureDrop.Location = new System.Drawing.Point(520, 3));
			this.lblPressureDrop.Name = "lblPressureDrop";
			this.lblPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPressureDrop.Size = new System.Drawing.Size(39, 17));
			this.lblPressureDrop.TabIndex = 13;
			this.lblPressureDrop.Text = "0";
			this.lblWeirLoading.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblWeirLoading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblWeirLoading.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWeirLoading.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblWeirLoading.Location = new System.Drawing.Point(480, 3));
			this.lblWeirLoading.Name = "lblWeirLoading";
			this.lblWeirLoading.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWeirLoading.Size = new System.Drawing.Size(39, 17));
			this.lblWeirLoading.TabIndex = 12;
			this.lblWeirLoading.Text = "0";
			this.lblFlood.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFlood.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFlood.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlood.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlood.Location = new System.Drawing.Point(440, 3));
			this.lblFlood.Name = "lblFlood";
			this.lblFlood.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlood.Size = new System.Drawing.Size(39, 17));
			this.lblFlood.TabIndex = 11;
			this.lblFlood.Text = "0";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.mnuCalculateVaporDensity.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.itmCalculateVaporDensity });
			this.mnuCalculateVaporDensity.Name = "ContextMenuStrip";
			size2 = (this.mnuCalculateVaporDensity.Size = new System.Drawing.Size(189, 48));
			this.itmCalculateVaporDensity.Name = "itmCalculateVaporDensity";
			size2 = (this.itmCalculateVaporDensity.Size = new System.Drawing.Size(188, 22));
			this.itmCalculateVaporDensity.Text = "Calculate Vapor Density";
			this.Controls.Add(this.chkPressureDropRelevant);
			this.Controls.Add(this.fraLine);
			this.Controls.Add(this.txtDescription);
			this.Controls.Add(this.txtSigma);
			this.Controls.Add(this.txtRhoL);
			this.Controls.Add(this.txtRhoG);
			this.Controls.Add(this.txtFlowG);
			this.Controls.Add(this.txtFlowL);
			this.Controls.Add(this.txtEtaL);
			this.Controls.Add(this.txtEtaG);
			this.Controls.Add(this.lblDCFrothBackup);
			this.Controls.Add(this.lblDCVelocity);
			this.Controls.Add(this.lblDryDrop);
			this.Controls.Add(this.lblPressureDrop);
			this.Controls.Add(this.lblWeirLoading);
			this.Controls.Add(this.lblFlood);
			this.Name = "ctlFluidElement";
			size2 = (this.Size = new System.Drawing.Size(702, 30));
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.mnuCalculateVaporDensity.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public ctlFluidElement(CTrayCase aTrayCase)
		{
			base.Disposed += ctlFluidElement_Disposed;
			base.Enter += ctlFluidElement_Enter;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mFluidElement = aTrayCase.fluidElement;
			mResultElelment = aTrayCase.ResultElement;
			mDryDropUnitProperty = mdlSulcolGlobals.Properties.get_Prop("DryDropUnit");
			InitComponent();
			mInitializing = false;
		}

		private void DoDisposing()
		{
			DisposeGuiValues();
			mDryDropUnitProperty = null;
			mFluidElement = null;
			mResultElelment = null;
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			txtDescription = null;
			txtEtaG = null;
			txtEtaL = null;
			txtFlowG = null;
			txtFlowL = null;
			txtRhoG = null;
			txtRhoL = null;
			txtSigma = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mFlowGGui);
			mFlowGGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowLGui);
			mFlowLGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoGGui);
			mRhoGGui = null;
			ClassExtensions.DisposeIfNotNothing(mRhoLGui);
			mRhoLGui = null;
			ClassExtensions.DisposeIfNotNothing(mSigmaGui);
			mSigmaGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaGGui);
			mEtaGGui = null;
			ClassExtensions.DisposeIfNotNothing(mEtaLGui);
			mEtaLGui = null;
			ClassExtensions.DisposeIfNotNothing(mDescriptionGui);
			mDescriptionGui = null;
			ClassExtensions.DisposeIfNotNothing(mRelevaltForPressureDropGui);
			mRelevaltForPressureDropGui = null;
			ClassExtensions.DisposeIfNotNothing(mUsefulCapacityGui);
			mUsefulCapacityGui = null;
			ClassExtensions.DisposeIfNotNothing(mFloodGui);
			mFloodGui = null;
			ClassExtensions.DisposeIfNotNothing(mWeirloadingGui);
			mWeirloadingGui = null;
			ClassExtensions.DisposeIfNotNothing(mDryDropGui);
			mDryDropGui = null;
			ClassExtensions.DisposeIfNotNothing(mPressureDropGui);
			mPressureDropGui = null;
			ClassExtensions.DisposeIfNotNothing(mDCVelocityGui);
			mDCVelocityGui = null;
			ClassExtensions.DisposeIfNotNothing(mDCFrothBackupInPercentGui);
			mDCFrothBackupInPercentGui = null;
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mFlowGGui = new CGUIValue();
			mFlowGGui.Init(mFluidElement.FlowG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowG, textBox_Leave);
			mFlowLGui = new CGUIValue();
			mFlowLGui.Init(mFluidElement.FlowL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowL, textBox_Leave);
			mRhoGGui = new CGUIValue();
			mRhoGGui.Init(mFluidElement.RhoG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoG, textBox_Leave);
			mRhoLGui = new CGUIValue();
			mRhoLGui.Init(mFluidElement.RhoL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRhoL, textBox_Leave);
			mSigmaGui = new CGUIValue();
			mSigmaGui.Init(mFluidElement.Sigma, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSigma, textBox_Leave);
			mEtaGGui = new CGUIValue();
			mEtaGGui.Init(mFluidElement.EtaG, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaG, textBox_Leave);
			mEtaLGui = new CGUIValue();
			mEtaLGui.Init(mFluidElement.EtaL, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtEtaL, textBox_Leave);
			mDescriptionGui = new CStringGuiValue();
			mDescriptionGui.Init(mFluidElement.Description, mErrorHandler).ConnectTextBox(txtDescription);
			mRelevaltForPressureDropGui = new CBoolGuiValue();
			mRelevaltForPressureDropGui.Init(mFluidElement.RelevantForPressureDrop).ConnectCheckBox(chkPressureDropRelevant, aInvertValue: false, chkPressureDropRelevant_CheckStateChanged);
			mFloodGui = new CGUIValue();
			mFloodGui.Init(mResultElelment.Flood, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblFlood, aUserCanChange: false, aShowErrorProvider: false);
			mWeirloadingGui = new CGUIValue();
			mWeirloadingGui.Init(mResultElelment.WeirLoading, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblWeirLoading, aUserCanChange: false, aShowErrorProvider: false);
			mDryDropGui = new CGUIValue();
			InitDryDrop();
			mPressureDropGui = new CGUIValue();
			mPressureDropGui.Init(mResultElelment.PressureDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblPressureDrop, aUserCanChange: false, aShowErrorProvider: false);
			mDCVelocityGui = new CGUIValue();
			mDCVelocityGui.Init(mResultElelment.DCVelocity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDCVelocity, aUserCanChange: false, aShowErrorProvider: false);
			mDCFrothBackupInPercentGui = new CGUIValue();
			mDCFrothBackupInPercentGui.Init(mResultElelment.DCFrothBackupInPercent, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDCFrothBackup, aUserCanChange: false, aShowErrorProvider: false);
		}

		private void chkPressureDropRelevant_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void mDryDropUnitProperty_Changed()
		{
			InitDryDrop();
		}

		private void InitDryDrop()
		{
			if (Operators.CompareString(mDryDropUnitProperty.Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
			{
				mDryDropGui.Init(mResultElelment.DryDrop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDryDrop, aUserCanChange: false, aShowErrorProvider: false);
			}
			else
			{
				mDryDropGui.Init(mResultElelment.DryDropHotLiquid, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblDryDrop, aUserCanChange: false, aShowErrorProvider: false);
			}
		}

		private void DoCalculation()
		{
			if (ValidateInput() && Parent != null && Parent.Parent != null && Parent.Parent.Parent != null)
			{
				SulcolTray sulcolTray = null;
				if (Parent.Parent.Parent is SulcolTray)
				{
					sulcolTray = (SulcolTray)Parent.Parent.Parent;
					FormAccess.FormColConfigurator().RefreshAll(refreshControls: false, sulcolTray.Section.fluidData);
				}
				else
				{
					Interaction.MsgBox("DoCalculation in ctlFluidElement has to be adapted (for the new Object Tree Structure in the GUI)", MsgBoxStyle.OkOnly, "DEBUG");
				}
			}
		}

		private void HandleDragDropEvent(DragEventArgs e)
		{
			if (Conversions.ToBoolean(Operators.AndObject(mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard != null, Operators.CompareObjectEqual(e.Data.GetData(DataFormats.StringFormat), "SultechPro2FluidElementDragDrop", TextCompare: false))) && mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard is CPro2FluidElements && mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF != null)
			{
				CFluidElement fluidElementVTLF = mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard.FluidElementVTLF;
				mFluidElement.EtaG.US = fluidElementVTLF.EtaG.US;
				mFluidElement.EtaL.US = fluidElementVTLF.EtaL.US;
				mFluidElement.FlowG.US = fluidElementVTLF.FlowG.US;
				mFluidElement.FlowL.US = fluidElementVTLF.FlowL.US;
				mFluidElement.RhoG.US = fluidElementVTLF.RhoG.US;
				mFluidElement.RhoL.US = fluidElementVTLF.RhoL.US;
				mFluidElement.Sigma.US = fluidElementVTLF.Sigma.US;
				DoCalculation();
				fluidElementVTLF = null;
			}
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

		private void txtDescription_DragDrop(object sender, DragEventArgs e)
		{
			HandleDragDropEvent(e);
		}

		private void txtDescription_DragOver(object sender, DragEventArgs e)
		{
			HandleDragOverEvent(e);
		}

		private void textBox_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtRhoG_MouseDown(object eventSender, MouseEventArgs eventArgs)
		{
			if (((uint)eventArgs.Button | 0xFFFFFFFFu) != 0)
			{
				FormAccess.FormCalculateVaporDensity().ResultTextBox = eventSender as TextBox;
			}
		}

		private bool ValidateInput()
		{
			bool result = true;
			ResetErrors();
			CFluidElement cFluidElement = mFluidElement;
			if (cFluidElement.RhoG.US == 0.0)
			{
				cFluidElement.RhoG.ErrorMessage = "RhoG must be > 0!";
				result = false;
			}
			if (cFluidElement.RhoL.US == 0.0)
			{
				cFluidElement.RhoL.ErrorMessage = "RhoL must be > 0!";
				result = false;
			}
			if (cFluidElement.RhoL.US == mFluidElement.RhoG.US)
			{
				cFluidElement.RhoL.ErrorMessage = "RhoG should be smaller than RhoL.";
				cFluidElement.RhoG.ErrorMessage = "RhoG should be smaller than RhoL.";
				result = false;
			}
			if (cFluidElement.EtaG.US == 0.0)
			{
				cFluidElement.EtaG.ErrorMessage = "EtaG must be > 0!";
				result = false;
			}
			if (cFluidElement.EtaL.US == 0.0)
			{
				cFluidElement.EtaL.ErrorMessage = "EtaL must be > 0!";
				result = false;
			}
			cFluidElement = null;
			return result;
		}

		private void ResetErrors()
		{
			mErrorHandler.ResetErrors(new Control[7] { txtFlowL, txtFlowG, txtRhoL, txtRhoG, txtSigma, txtEtaG, txtEtaL });
		}

		private void ctlFluidElement_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}

		private void ctlFluidElement_Enter(object eventSender, EventArgs eventArgs)
		{
			if (MyParent != null)
			{
				MyParent.SetCurrentControl(this);
			}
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
	}
}
