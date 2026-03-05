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
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmValveDetailDialog : Form
	{
		private IContainer components;

		[AccessedThroughProperty("lblValveRatioLight")]
		private Label _lblValveRatioLight;

		[AccessedThroughProperty("txtValveRatioHeavy")]
		private TextBox _txtValveRatioHeavy;

		[AccessedThroughProperty("cboValveThicknessHeavy")]
		private ComboBox _cboValveThicknessHeavy;

		[AccessedThroughProperty("cboValveThicknessLight")]
		private ComboBox _cboValveThicknessLight;

		[AccessedThroughProperty("lblPercent")]
		private Label _lblPercent;

		[AccessedThroughProperty("lblValveThickness")]
		private Label _lblValveThickness;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("lblHeavy")]
		private Label _lblHeavy;

		[AccessedThroughProperty("lblLight")]
		private Label _lblLight;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("cmdResetDefaults")]
		private Button _cmdResetDefaults;

		private bool mInitializing;

		private IErrorHandlerStrategy mErrorHandler;

		private CBoolValue mCanceled;

		private string mTrayType;

		private CValue mHeavyValvesRatio;

		private CValue mLightValvesRatio;

		private CValue mHeavyValvesThickness;

		private CValue mLightValvesThickness;

		private CGUIValue mHeavyValvesRatioGUI;

		private CGUIValue mLightValvesRatioGUI;

		private CGUIValue mHeavyValvesThicknessGUI;

		private CGUIValue mLightValvesThicknessGUI;

		public virtual Label lblValveRatioLight
		{
			get
			{
				return _lblValveRatioLight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValveRatioLight = value;
			}
		}

		public virtual TextBox txtValveRatioHeavy
		{
			get
			{
				return _txtValveRatioHeavy;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtValveRatioHeavy = value;
			}
		}

		public virtual ComboBox cboValveThicknessHeavy
		{
			get
			{
				return _cboValveThicknessHeavy;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboValveThicknessHeavy = value;
			}
		}

		public virtual ComboBox cboValveThicknessLight
		{
			get
			{
				return _cboValveThicknessLight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboValveThicknessLight = value;
			}
		}

		internal virtual Label lblPercent
		{
			get
			{
				return _lblPercent;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPercent = value;
			}
		}

		internal virtual Label lblValveThickness
		{
			get
			{
				return _lblValveThickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblValveThickness = value;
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

		internal virtual Label lblHeavy
		{
			get
			{
				return _lblHeavy;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblHeavy = value;
			}
		}

		internal virtual Label lblLight
		{
			get
			{
				return _lblLight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLight = value;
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
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					components.Dispose();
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
			this.lblValveRatioLight = new System.Windows.Forms.Label();
			this.txtValveRatioHeavy = new System.Windows.Forms.TextBox();
			this.cboValveThicknessHeavy = new System.Windows.Forms.ComboBox();
			this.cboValveThicknessLight = new System.Windows.Forms.ComboBox();
			this.lblPercent = new System.Windows.Forms.Label();
			this.lblValveThickness = new System.Windows.Forms.Label();
			this.cmdOk = new System.Windows.Forms.Button();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.lblHeavy = new System.Windows.Forms.Label();
			this.lblLight = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.cmdResetDefaults = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.lblValveRatioLight.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblValveRatioLight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblValveRatioLight.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblValveRatioLight.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.lblValveRatioLight.Location = new System.Drawing.Point(225, 24));
			this.lblValveRatioLight.Name = "lblValveRatioLight";
			this.lblValveRatioLight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.lblValveRatioLight.Size = new System.Drawing.Size(102, 21));
			this.lblValveRatioLight.TabIndex = 4;
			this.lblValveRatioLight.Text = "NA";
			this.lblValveRatioLight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtValveRatioHeavy.AcceptsReturn = true;
			this.txtValveRatioHeavy.BackColor = System.Drawing.SystemColors.Window;
			this.txtValveRatioHeavy.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtValveRatioHeavy.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtValveRatioHeavy.Location = new System.Drawing.Point(117, 25));
			this.txtValveRatioHeavy.MaxLength = 20;
			this.txtValveRatioHeavy.Name = "txtValveRatioHeavy";
			this.txtValveRatioHeavy.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtValveRatioHeavy.Size = new System.Drawing.Size(102, 20));
			this.txtValveRatioHeavy.TabIndex = 3;
			this.txtValveRatioHeavy.Tag = "VALVE_THICKNESS";
			this.txtValveRatioHeavy.Text = "NA";
			this.cboValveThicknessHeavy.BackColor = System.Drawing.SystemColors.Window;
			this.cboValveThicknessHeavy.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboValveThicknessHeavy.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboValveThicknessHeavy.Location = new System.Drawing.Point(117, 51));
			this.cboValveThicknessHeavy.Name = "cboValveThicknessHeavy";
			this.cboValveThicknessHeavy.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboValveThicknessHeavy.Size = new System.Drawing.Size(102, 21));
			this.cboValveThicknessHeavy.TabIndex = 6;
			this.cboValveThicknessHeavy.Tag = "VALVE_LIFT";
			this.cboValveThicknessLight.BackColor = System.Drawing.SystemColors.Window;
			this.cboValveThicknessLight.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboValveThicknessLight.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboValveThicknessLight.Location = new System.Drawing.Point(225, 51));
			this.cboValveThicknessLight.Name = "cboValveThicknessLight";
			this.cboValveThicknessLight.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboValveThicknessLight.Size = new System.Drawing.Size(102, 21));
			this.cboValveThicknessLight.TabIndex = 7;
			this.cboValveThicknessLight.Tag = "VALVE_LIFT";
			this.lblPercent.AutoSize = true;
			point2 = (this.lblPercent.Location = new System.Drawing.Point(18, 28));
			this.lblPercent.Name = "lblPercent";
			size2 = (this.lblPercent.Size = new System.Drawing.Size(65, 13));
			this.lblPercent.TabIndex = 2;
			this.lblPercent.Text = "Percent [...]:";
			this.lblValveThickness.AutoSize = true;
			point2 = (this.lblValveThickness.Location = new System.Drawing.Point(18, 55));
			this.lblValveThickness.Name = "lblValveThickness";
			size2 = (this.lblValveThickness.Size = new System.Drawing.Size(77, 13));
			this.lblValveThickness.TabIndex = 5;
			this.lblValveThickness.Text = "Thickness [...]:";
			this.cmdOk.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(262, 78));
			this.cmdOk.Name = "cmdOk";
			this.cmdOk.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk.Size = new System.Drawing.Size(65, 25));
			this.cmdOk.TabIndex = 10;
			this.cmdOk.Text = "&Ok";
			this.cmdOk.UseVisualStyleBackColor = false;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(190, 78));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(65, 25));
			this.cmdCancel.TabIndex = 9;
			this.cmdCancel.Text = "&Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.lblHeavy.AutoSize = true;
			point2 = (this.lblHeavy.Location = new System.Drawing.Point(145, 7));
			this.lblHeavy.Name = "lblHeavy";
			size2 = (this.lblHeavy.Size = new System.Drawing.Size(36, 13));
			this.lblHeavy.TabIndex = 0;
			this.lblHeavy.Text = "heavy";
			this.lblLight.AutoSize = true;
			point2 = (this.lblLight.Location = new System.Drawing.Point(259, 7));
			this.lblLight.Name = "lblLight";
			size2 = (this.lblLight.Size = new System.Drawing.Size(26, 13));
			this.lblLight.TabIndex = 1;
			this.lblLight.Text = "light";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.cmdResetDefaults.BackColor = System.Drawing.SystemColors.Control;
			this.cmdResetDefaults.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdResetDefaults.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdResetDefaults.Location = new System.Drawing.Point(12, 78));
			this.cmdResetDefaults.Name = "cmdResetDefaults";
			this.cmdResetDefaults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdResetDefaults.Size = new System.Drawing.Size(98, 25));
			this.cmdResetDefaults.TabIndex = 8;
			this.cmdResetDefaults.Text = "Set Defaults";
			this.cmdResetDefaults.UseVisualStyleBackColor = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(339, 114));
			this.Controls.Add(this.cmdResetDefaults);
			this.Controls.Add(this.lblLight);
			this.Controls.Add(this.lblHeavy);
			this.Controls.Add(this.lblPercent);
			this.Controls.Add(this.lblValveRatioLight);
			this.Controls.Add(this.txtValveRatioHeavy);
			this.Controls.Add(this.lblValveThickness);
			this.Controls.Add(this.cboValveThicknessHeavy);
			this.Controls.Add(this.cboValveThicknessLight);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOk);
			this.Name = "frmValveDetailDialog";
			this.Text = "Valve Detail Input";
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmValveDetailDialog(string aTrayType, CValue aHeavyValvesRatio, CValue aLightValvesRatio, CValue aHeavyValvesThickness, CValue aLightValvesThickness, CBoolValue aCanceled)
		{
			base.FormClosing += frmZBarDesign_FormClosing;
			base.FormClosed += frmZBarDesign_FormClosed;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mCanceled = aCanceled;
			mTrayType = aTrayType.Substring(0, 3);
			mHeavyValvesRatio = aHeavyValvesRatio;
			mLightValvesRatio = aLightValvesRatio;
			mHeavyValvesThickness = aHeavyValvesThickness;
			mLightValvesThickness = aLightValvesThickness;
			InitCombos();
			InitComponents();
			DoCalculation();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		private void InitCombos()
		{
			string left = mTrayType;
			if (Operators.CompareString(left, "RC-", TextCompare: false) == 0)
			{
				cboValveThicknessHeavy.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "1.5", "0.0598")));
				cboValveThicknessLight.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "1.5", "0.0598")));
				return;
			}
			cboValveThicknessHeavy.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "1.5", "0.0598")));
			cboValveThicknessLight.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "1.5", "0.0598")));
			cboValveThicknessHeavy.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "2.0", "0.0747")));
			cboValveThicknessLight.Items.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "2.0", "0.0747")));
		}

		internal new void Show()
		{
			base.Show();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			cmdOk.Focus();
			if (mHeavyValvesThickness.US < mLightValvesThickness.US)
			{
				Interaction.MsgBox("The thickness of the heavy valves may not be less than the thickness of the light valves.");
				return;
			}
			mCanceled.RawValue = false;
			Close();
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			mCanceled.RawValue = true;
			Close();
		}

		private void frmZBarDesign_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
		}

		private void frmZBarDesign_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mHeavyValvesRatio = null;
			mHeavyValvesThickness = null;
			mLightValvesRatio = null;
			mLightValvesThickness = null;
			DisposeGuiElements();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void DisposeGuiElements()
		{
			ClassExtensions.DisposeIfNotNothing(mHeavyValvesRatioGUI);
			mHeavyValvesRatioGUI = null;
			ClassExtensions.DisposeIfNotNothing(mLightValvesRatioGUI);
			mLightValvesRatioGUI = null;
			ClassExtensions.DisposeIfNotNothing(mHeavyValvesThicknessGUI);
			mHeavyValvesThicknessGUI = null;
			ClassExtensions.DisposeIfNotNothing(mLightValvesThicknessGUI);
			mLightValvesThicknessGUI = null;
		}

		private void InitComponents()
		{
			mHeavyValvesRatioGUI = new CGUIValue();
			mLightValvesRatioGUI = new CGUIValue();
			mHeavyValvesThicknessGUI = new CGUIValue();
			mLightValvesThicknessGUI = new CGUIValue();
			mHeavyValvesRatioGUI.Init(mHeavyValvesRatio, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtValveRatioHeavy, InputControl_Leave).ConnectUnitTypeLabel(lblPercent);
			mLightValvesRatioGUI.Init(mLightValvesRatio, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblValveRatioLight);
			mHeavyValvesThicknessGUI.Init(mHeavyValvesThickness, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboValveThicknessHeavy, InputControl_Leave).ConnectUnitTypeLabel(lblValveThickness);
			mLightValvesThicknessGUI.Init(mLightValvesThickness, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectComboBox(cboValveThicknessLight, InputControl_Leave);
		}

		private void InputControl_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void DoCalculation()
		{
			if (mHeavyValvesRatio.US > 100.0 || mHeavyValvesRatio.US < 0.0)
			{
				mHeavyValvesRatio.US = mdlSulcolGlobals.GetDefaultRatioHeavyValves(mTrayType);
			}
			mLightValvesRatio.US = 100.0 - mHeavyValvesRatio.US;
			if (mHeavyValvesThickness.US < 0.0)
			{
				mHeavyValvesThickness.SI = mdlSulcolGlobals.GetDefaultValveThicknessHeavySI(mTrayType);
			}
			if (mLightValvesThickness.US < 0.0)
			{
				mLightValvesThickness.SI = mdlSulcolGlobals.GetDefaultValveThicknessLightSI(mTrayType);
			}
			CheckThicknessesRelation();
		}

		private void CheckThicknessesRelation()
		{
			cmdOk.Enabled = true;
			if (mHeavyValvesThickness.US < mLightValvesThickness.US)
			{
				mHeavyValvesThickness.ErrorMessage = "Heavy valves must be at least as thick as light valves.";
			}
			if (!string.IsNullOrEmpty(mHeavyValvesThickness.ErrorMessage))
			{
				cmdOk.Enabled = false;
			}
		}

		private void cmdResetDefaults_Click(object sender, EventArgs e)
		{
			mHeavyValvesRatio.US = mdlSulcolGlobals.GetDefaultRatioHeavyValves(mTrayType);
			mLightValvesThickness.SI = mdlSulcolGlobals.GetDefaultValveThicknessLightSI(mTrayType);
			mHeavyValvesThickness.SI = mdlSulcolGlobals.GetDefaultValveThicknessHeavySI(mTrayType);
			DoCalculation();
		}
	}
}
