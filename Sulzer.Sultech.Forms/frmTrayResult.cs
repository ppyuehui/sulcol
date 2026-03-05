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
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmTrayResult : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cboGeomNames")]
		private ComboBox _cboGeomNames;

		[AccessedThroughProperty("ctlTrayResult")]
		private ctlTrayResult _ctlTrayResult;

		[AccessedThroughProperty("lblFluidName")]
		private Label _lblFluidName;

		[AccessedThroughProperty("Label28")]
		private Label _Label28;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private bool mIgnoreEvents;

		private CSection mDummySection;

		[AccessedThroughProperty("mOwnerForm")]
		private frmTrayGeomDetails _mOwnerForm;

		private CStringGuiValue mFluidNameGui;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024FillGeomCombo_00242001_0024inProc;

		public virtual ComboBox cboGeomNames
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

		public virtual ctlTrayResult ctlTrayResult
		{
			get
			{
				return _ctlTrayResult;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = ctlTrayResult_Load;
				ctlTrayResult.RowHeaderVisibleChangedEventHandler obj = ctlTrayResult_RowHeaderVisibleChanged;
				ctlTrayResult.CaculationRequieredEventHandler obj2 = ctlTrayResult_CaculationRequiered;
				if (_ctlTrayResult != null)
				{
					_ctlTrayResult.Load -= value2;
					_ctlTrayResult.RowHeaderVisibleChanged -= obj;
					_ctlTrayResult.CaculationRequiered -= obj2;
				}
				_ctlTrayResult = value;
				if (_ctlTrayResult != null)
				{
					_ctlTrayResult.Load += value2;
					_ctlTrayResult.RowHeaderVisibleChanged += obj;
					_ctlTrayResult.CaculationRequiered += obj2;
				}
			}
		}

		public virtual Label lblFluidName
		{
			get
			{
				return _lblFluidName;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFluidName = value;
			}
		}

		public virtual Label Label28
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

		private virtual frmTrayGeomDetails mOwnerForm
		{
			get
			{
				return _mOwnerForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmTrayGeomDetails.TrayGeometryCalculationDoneEventHandler obj = mOwnerForm_TrayGeometryCalculationDone;
				if (_mOwnerForm != null)
				{
					_mOwnerForm.TrayGeometryCalculationDone -= obj;
				}
				_mOwnerForm = value;
				if (_mOwnerForm != null)
				{
					_mOwnerForm.TrayGeometryCalculationDone += obj;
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
			this.cboGeomNames = new System.Windows.Forms.ComboBox();
			this.lblFluidName = new System.Windows.Forms.Label();
			this.Label28 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.ctlTrayResult = new Sulzer.Sultech.Controls.ctlTrayResult();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.SuspendLayout();
			this.cboGeomNames.BackColor = System.Drawing.SystemColors.Window;
			this.cboGeomNames.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboGeomNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGeomNames.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.cboGeomNames.Location = new System.Drawing.Point(136, 16));
			this.cboGeomNames.Name = "cboGeomNames";
			this.cboGeomNames.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cboGeomNames.Size = new System.Drawing.Size(105, 21));
			this.cboGeomNames.Sorted = true;
			this.cboGeomNames.TabIndex = 1;
			this.lblFluidName.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblFluidName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFluidName.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFluidName.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFluidName.Location = new System.Drawing.Point(16, 16));
			this.lblFluidName.Name = "lblFluidName";
			this.lblFluidName.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFluidName.Size = new System.Drawing.Size(113, 17));
			this.lblFluidName.TabIndex = 4;
			this.Label28.AutoSize = true;
			this.Label28.BackColor = System.Drawing.SystemColors.Control;
			this.Label28.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label28.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label28.Location = new System.Drawing.Point(136, 0));
			this.Label28.Name = "Label28";
			this.Label28.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label28.Size = new System.Drawing.Size(64, 13));
			this.Label28.TabIndex = 3;
			this.Label28.Text = "Tray Design";
			this.Label4.BackColor = System.Drawing.SystemColors.Control;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label4.Location = new System.Drawing.Point(16, 0));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(73, 17));
			this.Label4.TabIndex = 2;
			this.Label4.Text = "Fluid Data";
			point2 = (this.ctlTrayResult.Location = new System.Drawing.Point(0, 40));
			this.ctlTrayResult.Name = "ctlTrayResult";
			this.ctlTrayResult.SelectedTrayCaseIndex = 0;
			size2 = (this.ctlTrayResult.Size = new System.Drawing.Size(513, 412));
			this.ctlTrayResult.TabIndex = 0;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(509, 453));
			this.Controls.Add(this.cboGeomNames);
			this.Controls.Add(this.ctlTrayResult);
			this.Controls.Add(this.lblFluidName);
			this.Controls.Add(this.Label28);
			this.Controls.Add(this.Label4);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 21));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmTrayResult";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Compare Tray Result";
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmTrayResult(CFluidData aFluidData, CTrayGeometry aGeometryData, Collection aTrayCases, frmTrayGeomDetails aOwnerForm)
		{
			base.FormClosing += frmTrayResult_FormClosing;
			base.FormClosed += frmTrayResult_FormClosed;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			mDummySection = new CSection();
			mDummySection.Init(CSection.eSectionType.stTRAY);
			mDummySection.fluidData = aFluidData;
			mDummySection.GeometryData = aGeometryData;
			mDummySection.trayCases = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aTrayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					CTrayCase cTrayCase2 = cTrayCase.Copy();
					cTrayCase2.fluidElement.Description.RawValue = cTrayCase.fluidElement.Description.RawValue;
					mDummySection.trayCases.Add(cTrayCase2, cTrayCase2.id);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mFluidNameGui = new CStringGuiValue();
			mFluidNameGui.Init(mDummySection.fluidData.FluidName, null).ConnectLabel(lblFluidName);
			FillGeomCombo();
			ctlTrayResult.Init(mDummySection);
			mOwnerForm = aOwnerForm;
			ctlTrayResult obj = ctlTrayResult;
			bool aVisible = mdlSulcolGlobals.Properties.get_Prop("HideRowHeader").BooleanValue;
			obj.HeaderRowVisible(ref aVisible);
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
			int num = Conversions.ToInteger(Operators.SubtractObject(515, Interaction.IIf(ctlTrayResult.grdResTray.RowHeadersVisible, 0, ctlTrayResult.grdResTray.RowHeadersWidth)));
			Size size2 = (Size = new Size(num, 475));
			ctlTrayResult.Refresh();
			base.Show();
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
			string text = cboGeomNames.Text;
			cboGeomNames.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			bool flag2 = default(bool);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.TrayGeometries.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayGeometry cTrayGeometry = (CTrayGeometry)enumerator.Current;
					cboGeomNames.Items.Add(cTrayGeometry.GeometryName);
					if (Operators.CompareString(cTrayGeometry.GeometryName, text, TextCompare: false) == 0)
					{
						flag2 = true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0 || !flag2)
			{
				cboGeomNames.Text = mDummySection.TrayGeometryData.GeometryName;
			}
			else
			{
				cboGeomNames.Text = text;
			}
			mdlSupport.AdjustComboWidth(FormAccess.FormColConfigurator(), cboGeomNames);
			mIgnoreEvents = flag;
			_0024STATIC_0024FillGeomCombo_00242001_0024inProc = false;
		}

		private void cboGeomNames_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mIgnoreEvents)
			{
				Cursor cursor = Cursor;
				Cursor = Cursors.WaitCursor;
				mDummySection.GeometryData = mdlSulcolGlobals.gProject.SectionController.GetGeometryData(Support.GetItemString(cboGeomNames, cboGeomNames.SelectedIndex));
				mdlSulcolGlobals.Calculate(mDummySection);
				ctlTrayResult.Init(mDummySection);
				ctlTrayResult.Refresh();
				Cursor = cursor;
			}
		}

		private void ctlTrayResult_CaculationRequiered(object Sender, EventArgs e)
		{
			mdlSulcolGlobals.Calculate(mDummySection);
			ctlTrayResult.Refresh();
		}

		private void ctlTrayResult_RowHeaderVisibleChanged(object Sender, ctlTrayResult.RowHeaderVisibleChangedEventArgs e)
		{
			if (e.aVisibility)
			{
				Width = 517;
			}
			else
			{
				Width = 362;
			}
		}

		private void frmTrayResult_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
		}

		private void mOwnerForm_TrayGeometryCalculationDone()
		{
			FillGeomCombo();
			mdlSulcolGlobals.Calculate(mDummySection);
			ctlTrayResult.Refresh();
		}

		private void ctlTrayResult_Load(object sender, EventArgs e)
		{
		}

		private void frmTrayResult_FormClosing(object sender, FormClosingEventArgs e)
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
	}
}
