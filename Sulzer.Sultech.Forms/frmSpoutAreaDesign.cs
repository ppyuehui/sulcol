using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmSpoutAreaDesign : Form
	{
		public delegate void ChangedEventHandler();

		public delegate void LockSpoutAreaFieldsEventHandler();

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cboSpoutDesignOffCtr")]
		private ComboBox _cboSpoutDesignOffCtr;

		[AccessedThroughProperty("cboSpoutDesignCenter")]
		private ComboBox _cboSpoutDesignCenter;

		[AccessedThroughProperty("cboProcessRequirements")]
		private ComboBox _cboProcessRequirements;

		[AccessedThroughProperty("cboSpoutDesignSide")]
		private ComboBox _cboSpoutDesignSide;

		[AccessedThroughProperty("cboLoadCase")]
		private ComboBox _cboLoadCase;

		[AccessedThroughProperty("txtMaxSpoutVelocity")]
		private TextBox _txtMaxSpoutVelocity;

		[AccessedThroughProperty("cmdSetDefaults")]
		private Button _cmdSetDefaults;

		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("lblMaxSpoutVelocity")]
		private Label _lblMaxSpoutVelocity;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private const string Title = "Spout Area Design Input for Geometry ";

		private CSection mSection;

		private CGUIValue mMaxSpoutVelocityGUI;

		[AccessedThroughProperty("mLoadCaseGUI")]
		private CStringGuiValue _mLoadCaseGUI;

		private CStringGuiValue mSideDcSpoutDesignGUI;

		private CStringGuiValue mCenterDcSpoutDesignGUI;

		private CStringGuiValue mOffCenterDcSpoutDesignGUI;

		private CStringGuiValue mProcessRequirementsGUI;

		private IErrorHandlerStrategy mErrorHandler;

		private ChangedEventHandler ChangedEvent;

		private LockSpoutAreaFieldsEventHandler LockSpoutAreaFieldsEvent;

		[SpecialName]
		private bool _0024STATIC_0024Dispose_002420112_0024fTerminateCalled;

		public virtual ComboBox cboSpoutDesignOffCtr
		{
			get
			{
				return _cboSpoutDesignOffCtr;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSpoutDesignOffCtr = value;
			}
		}

		public virtual ComboBox cboSpoutDesignCenter
		{
			get
			{
				return _cboSpoutDesignCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSpoutDesignCenter = value;
			}
		}

		public virtual ComboBox cboProcessRequirements
		{
			get
			{
				return _cboProcessRequirements;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboProcessRequirements = value;
			}
		}

		public virtual ComboBox cboSpoutDesignSide
		{
			get
			{
				return _cboSpoutDesignSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboSpoutDesignSide = value;
			}
		}

		public virtual ComboBox cboLoadCase
		{
			get
			{
				return _cboLoadCase;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboLoadCase = value;
			}
		}

		public virtual TextBox txtMaxSpoutVelocity
		{
			get
			{
				return _txtMaxSpoutVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMaxSpoutVelocity = value;
			}
		}

		public virtual Button cmdSetDefaults
		{
			get
			{
				return _cmdSetDefaults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSetDefaults_Click;
				if (_cmdSetDefaults != null)
				{
					_cmdSetDefaults.Click -= value2;
				}
				_cmdSetDefaults = value;
				if (_cmdSetDefaults != null)
				{
					_cmdSetDefaults.Click += value2;
				}
			}
		}

		public virtual Button cmdClose
		{
			get
			{
				return _cmdClose;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdClose_Click;
				if (_cmdClose != null)
				{
					_cmdClose.Click -= value2;
				}
				_cmdClose = value;
				if (_cmdClose != null)
				{
					_cmdClose.Click += value2;
				}
			}
		}

		public virtual Label Label6
		{
			get
			{
				return _Label6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label6 = value;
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

		public virtual Label Label3
		{
			get
			{
				return _Label3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label3 = value;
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

		public virtual Label lblMaxSpoutVelocity
		{
			get
			{
				return _lblMaxSpoutVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMaxSpoutVelocity = value;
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

		private virtual CStringGuiValue mLoadCaseGUI
		{
			get
			{
				return _mLoadCaseGUI;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mLoadCaseGUI_Click;
				if (_mLoadCaseGUI != null)
				{
					_mLoadCaseGUI.Click -= obj;
				}
				_mLoadCaseGUI = value;
				if (_mLoadCaseGUI != null)
				{
					_mLoadCaseGUI.Click += obj;
				}
			}
		}

		public CSection section
		{
			set
			{
				mSection = value;
				Text = "Spout Area Design Input for Geometry " + mSection.TrayGeometryData.GeometryName;
				InitComponents();
			}
		}

		public event ChangedEventHandler Changed
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Combine(ChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Remove(ChangedEvent, value);
			}
		}

		public event LockSpoutAreaFieldsEventHandler LockSpoutAreaFields
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				LockSpoutAreaFieldsEvent = (LockSpoutAreaFieldsEventHandler)Delegate.Combine(LockSpoutAreaFieldsEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				LockSpoutAreaFieldsEvent = (LockSpoutAreaFieldsEventHandler)Delegate.Remove(LockSpoutAreaFieldsEvent, value);
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_0024STATIC_0024Dispose_002420112_0024fTerminateCalled)
				{
					FormTerminate();
					_0024STATIC_0024Dispose_002420112_0024fTerminateCalled = true;
				}
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdSetDefaults = new System.Windows.Forms.Button();
			this.cboSpoutDesignOffCtr = new System.Windows.Forms.ComboBox();
			this.cboSpoutDesignCenter = new System.Windows.Forms.ComboBox();
			this.cboProcessRequirements = new System.Windows.Forms.ComboBox();
			this.cboSpoutDesignSide = new System.Windows.Forms.ComboBox();
			this.cboLoadCase = new System.Windows.Forms.ComboBox();
			this.txtMaxSpoutVelocity = new System.Windows.Forms.TextBox();
			this.cmdClose = new System.Windows.Forms.Button();
			this.Label6 = new System.Windows.Forms.Label();
			this.Label5 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.lblMaxSpoutVelocity = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdSetDefaults.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSetDefaults.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSetDefaults.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdSetDefaults.Location = new System.Drawing.Point(163, 155));
			this.cmdSetDefaults.Name = "cmdSetDefaults";
			this.cmdSetDefaults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdSetDefaults.Size = new System.Drawing.Size(105, 25));
			this.cmdSetDefaults.TabIndex = 5;
			this.cmdSetDefaults.Text = "&Default Design";
			this.ToolTip1.SetToolTip(this.cmdSetDefaults, "Set Default Values and Calculate");
			this.cmdSetDefaults.UseVisualStyleBackColor = false;
			this.cboSpoutDesignOffCtr.BackColor = System.Drawing.SystemColors.Window;
			this.cboSpoutDesignOffCtr.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSpoutDesignOffCtr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSpoutDesignOffCtr.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSpoutDesignOffCtr.Location = new System.Drawing.Point(280, 96));
			this.cboSpoutDesignOffCtr.Name = "cboSpoutDesignOffCtr";
			this.cboSpoutDesignOffCtr.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSpoutDesignOffCtr.Size = new System.Drawing.Size(97, 21));
			this.cboSpoutDesignOffCtr.TabIndex = 12;
			this.cboSpoutDesignCenter.BackColor = System.Drawing.SystemColors.Window;
			this.cboSpoutDesignCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSpoutDesignCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSpoutDesignCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSpoutDesignCenter.Location = new System.Drawing.Point(184, 96));
			this.cboSpoutDesignCenter.Name = "cboSpoutDesignCenter";
			this.cboSpoutDesignCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSpoutDesignCenter.Size = new System.Drawing.Size(97, 21));
			this.cboSpoutDesignCenter.TabIndex = 11;
			this.cboProcessRequirements.BackColor = System.Drawing.SystemColors.Window;
			this.cboProcessRequirements.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboProcessRequirements.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboProcessRequirements.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboProcessRequirements.Location = new System.Drawing.Point(232, 128));
			this.cboProcessRequirements.Name = "cboProcessRequirements";
			this.cboProcessRequirements.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboProcessRequirements.Size = new System.Drawing.Size(145, 21));
			this.cboProcessRequirements.TabIndex = 9;
			this.cboSpoutDesignSide.BackColor = System.Drawing.SystemColors.Window;
			this.cboSpoutDesignSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboSpoutDesignSide.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSpoutDesignSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboSpoutDesignSide.Location = new System.Drawing.Point(88, 96));
			this.cboSpoutDesignSide.Name = "cboSpoutDesignSide";
			this.cboSpoutDesignSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboSpoutDesignSide.Size = new System.Drawing.Size(97, 21));
			this.cboSpoutDesignSide.TabIndex = 8;
			this.cboLoadCase.BackColor = System.Drawing.SystemColors.Window;
			this.cboLoadCase.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboLoadCase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoadCase.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboLoadCase.Location = new System.Drawing.Point(232, 32));
			this.cboLoadCase.Name = "cboLoadCase";
			this.cboLoadCase.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboLoadCase.Size = new System.Drawing.Size(145, 21));
			this.cboLoadCase.TabIndex = 7;
			this.txtMaxSpoutVelocity.AcceptsReturn = true;
			this.txtMaxSpoutVelocity.BackColor = System.Drawing.SystemColors.Window;
			this.txtMaxSpoutVelocity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMaxSpoutVelocity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMaxSpoutVelocity.Location = new System.Drawing.Point(232, 8));
			this.txtMaxSpoutVelocity.MaxLength = 0;
			this.txtMaxSpoutVelocity.Name = "txtMaxSpoutVelocity";
			this.txtMaxSpoutVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMaxSpoutVelocity.Size = new System.Drawing.Size(145, 20));
			this.txtMaxSpoutVelocity.TabIndex = 6;
			this.cmdClose.BackColor = System.Drawing.SystemColors.Control;
			this.cmdClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdClose.Location = new System.Drawing.Point(272, 155));
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdClose.Size = new System.Drawing.Size(105, 25));
			this.cmdClose.TabIndex = 4;
			this.cmdClose.Text = "&Ok";
			this.cmdClose.UseVisualStyleBackColor = false;
			this.Label6.BackColor = System.Drawing.SystemColors.Control;
			this.Label6.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label6.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label6.Location = new System.Drawing.Point(280, 72));
			this.Label6.Name = "Label6";
			this.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label6.Size = new System.Drawing.Size(97, 17));
			this.Label6.TabIndex = 15;
			this.Label6.Text = "Off Center";
			this.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label5.BackColor = System.Drawing.SystemColors.Control;
			this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label5.Location = new System.Drawing.Point(184, 72));
			this.Label5.Name = "Label5";
			this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label5.Size = new System.Drawing.Size(97, 17));
			this.Label5.TabIndex = 14;
			this.Label5.Text = "Center";
			this.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(117, 72));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(41, 17));
			this.Label1.TabIndex = 13;
			this.Label1.Text = "Side";
			this.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Label4.BackColor = System.Drawing.SystemColors.Control;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label4.Location = new System.Drawing.Point(56, 128));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(169, 17));
			this.Label4.TabIndex = 3;
			this.Label4.Text = "Process Requirements:";
			this.Label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label3.BackColor = System.Drawing.SystemColors.Control;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label3.Location = new System.Drawing.Point(8, 72));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(87, 17));
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Spout Design:";
			this.Label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label2.Location = new System.Drawing.Point(56, 32));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(169, 17));
			this.Label2.TabIndex = 1;
			this.Label2.Text = "Load Case:";
			this.Label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblMaxSpoutVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaxSpoutVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaxSpoutVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMaxSpoutVelocity.Location = new System.Drawing.Point(56, 8));
			this.lblMaxSpoutVelocity.Name = "lblMaxSpoutVelocity";
			this.lblMaxSpoutVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaxSpoutVelocity.Size = new System.Drawing.Size(169, 17));
			this.lblMaxSpoutVelocity.TabIndex = 0;
			this.lblMaxSpoutVelocity.Text = "Max. Spout Velocity [...]:";
			this.lblMaxSpoutVelocity.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(381, 191));
			this.Controls.Add(this.cboSpoutDesignOffCtr);
			this.Controls.Add(this.cboSpoutDesignCenter);
			this.Controls.Add(this.cboProcessRequirements);
			this.Controls.Add(this.cboSpoutDesignSide);
			this.Controls.Add(this.cboLoadCase);
			this.Controls.Add(this.txtMaxSpoutVelocity);
			this.Controls.Add(this.cmdSetDefaults);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.Label6);
			this.Controls.Add(this.Label5);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.lblMaxSpoutVelocity);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 21));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmSpoutAreaDesign";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Spout Area Design";
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void InitComponents()
		{
			DisposeGuiValues();
			mMaxSpoutVelocityGUI = new CGUIValue();
			mMaxSpoutVelocityGUI.Init(mSection.TrayGeometryData.MaxSpoutVelocity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMaxSpoutVelocity, txtMaxSpoutVelocity_Leave).ConnectUnitTypeLabel(lblMaxSpoutVelocity);
			InitLoadCombo();
			InitDesignCombos();
			InitProcessRequirementsCombo();
			EnableAccordingToNumberOfPasses();
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mMaxSpoutVelocityGUI);
			mMaxSpoutVelocityGUI = null;
			ClassExtensions.DisposeIfNotNothing(mLoadCaseGUI);
			mLoadCaseGUI = null;
			ClassExtensions.DisposeIfNotNothing(mSideDcSpoutDesignGUI);
			mSideDcSpoutDesignGUI = null;
			ClassExtensions.DisposeIfNotNothing(mCenterDcSpoutDesignGUI);
			mCenterDcSpoutDesignGUI = null;
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcSpoutDesignGUI);
			mOffCenterDcSpoutDesignGUI = null;
			ClassExtensions.DisposeIfNotNothing(mProcessRequirementsGUI);
			mProcessRequirementsGUI = null;
		}

		private void InitLoadCombo()
		{
			mLoadCaseGUI = new CStringGuiValue();
			cboLoadCase.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mSection.fluidData.fluidElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidElement cFluidElement = (CFluidElement)enumerator.Current;
					cboLoadCase.Items.Add(cFluidElement.Description.ValueAsString);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (Operators.CompareString(mSection.TrayGeometryData.SpoutLoadCaseName.ValueAsString, string.Empty, TextCompare: false) == 0)
			{
				mSection.TrayGeometryData.SpoutLoadCaseName.RawValue = mSection.fluidData.GetFlowMaxLiq().Description.RawValue;
			}
			mLoadCaseGUI.Init(mSection.TrayGeometryData.SpoutLoadCaseName, mErrorHandler).ConnectComboBox(cboLoadCase);
		}

		private void InitDesignCombos()
		{
			mSideDcSpoutDesignGUI = new CStringGuiValue();
			mCenterDcSpoutDesignGUI = new CStringGuiValue();
			mOffCenterDcSpoutDesignGUI = new CStringGuiValue();
			cboSpoutDesignSide.Items.Clear();
			cboSpoutDesignSide.Items.Add("Multi Bridge");
			cboSpoutDesignSide.Items.Add("Center Bridge");
			cboSpoutDesignCenter.Items.Clear();
			cboSpoutDesignCenter.Items.Add("Multi Bridge");
			cboSpoutDesignCenter.Items.Add("Center Bridge");
			cboSpoutDesignOffCtr.Items.Clear();
			cboSpoutDesignOffCtr.Items.Add("Multi Bridge");
			cboSpoutDesignOffCtr.Items.Add("Center Bridge");
			mSideDcSpoutDesignGUI.Init(mSection.TrayGeometryData.SideDowncomerSpoutDesign, mErrorHandler).ConnectComboBox(cboSpoutDesignSide);
			mCenterDcSpoutDesignGUI.Init(mSection.TrayGeometryData.CenterDowncomerSpoutDesign, mErrorHandler).ConnectComboBox(cboSpoutDesignCenter);
			mOffCenterDcSpoutDesignGUI.Init(mSection.TrayGeometryData.OffCenterDowncomerSpoutDesign, mErrorHandler).ConnectComboBox(cboSpoutDesignOffCtr);
		}

		private void EnableAccordingToNumberOfPasses()
		{
			if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 1)
			{
				cboSpoutDesignCenter.Enabled = false;
				cboSpoutDesignOffCtr.Enabled = false;
			}
			else if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 2)
			{
				cboSpoutDesignOffCtr.Enabled = false;
			}
			else if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 3)
			{
				cboSpoutDesignCenter.Enabled = false;
			}
		}

		private void InitProcessRequirementsCombo()
		{
			mProcessRequirementsGUI = new CStringGuiValue();
			cboProcessRequirements.Items.Clear();
			cboProcessRequirements.Items.Add("Standard");
			cboProcessRequirements.Items.Add("High Turndown");
			cboProcessRequirements.Items.Add("Fouling");
			mProcessRequirementsGUI.Init(mSection.TrayGeometryData.ProcessRequirements, mErrorHandler).ConnectComboBox(cboProcessRequirements);
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			LockSpoutAreaFieldsEvent?.Invoke();
			Close();
		}

		private void cmdSetDefaults_Click(object eventSender, EventArgs eventArgs)
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			LockSpoutAreaFieldsEvent?.Invoke();
			trayGeometryData.ProcessRequirements.RawValue = "Standard";
			trayGeometryData.SideDowncomerSpoutDesign.RawValue = "Multi Bridge";
			trayGeometryData.CenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
			trayGeometryData.OffCenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
			trayGeometryData.MaxSpoutVelocity.SI = 0.5;
			trayGeometryData.SpoutLoadCaseName.RawValue = mSection.fluidData.GetFlowMaxLiq().Description.RawValue;
			ChangedEvent?.Invoke();
			trayGeometryData = null;
		}

		private void FormInit()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void frmSpoutAreaDesign_Disposed(object sender, EventArgs e)
		{
			DisposeGuiValues();
		}

		private void frmSpoutAreaDesign_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
		}

		private void FormTerminate()
		{
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void frmSpoutAreaDesign_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			ClassExtensions.DisposeIfNotNothing(mMaxSpoutVelocityGUI);
			mMaxSpoutVelocityGUI = null;
			ClassExtensions.DisposeIfNotNothing(mLoadCaseGUI);
			mLoadCaseGUI = null;
			ClassExtensions.DisposeIfNotNothing(mSideDcSpoutDesignGUI);
			mSideDcSpoutDesignGUI = null;
			ClassExtensions.DisposeIfNotNothing(mProcessRequirementsGUI);
			mProcessRequirementsGUI = null;
		}

		private void mLoadCaseGUI_Click()
		{
			ChangedEvent?.Invoke();
		}

		private void txtMaxSpoutVelocity_Leave(object eventSender, EventArgs eventArgs)
		{
			ChangedEvent?.Invoke();
		}

		public frmSpoutAreaDesign()
		{
			base.Disposed += frmSpoutAreaDesign_Disposed;
			base.FormClosing += frmSpoutAreaDesign_FormClosing;
			base.FormClosed += frmSpoutAreaDesign_FormClosed;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			FormInit();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		internal new void Show()
		{
			base.Show();
		}
	}
}
