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
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlColDataSummary : UserControl
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtTotalPressureDropWithInternals")]
		private TextBox _txtTotalPressureDropWithInternals;

		[AccessedThroughProperty("txtTotalPressureDrop")]
		private TextBox _txtTotalPressureDrop;

		[AccessedThroughProperty("txtTopPressure")]
		private TextBox _txtTopPressure;

		[AccessedThroughProperty("lblTotalPressureDropWithInternalsUnit")]
		private Label _lblTotalPressureDropWithInternalsUnit;

		[AccessedThroughProperty("lblWithInternals")]
		private Label _lblWithInternals;

		[AccessedThroughProperty("lblTopPressureUnit")]
		private Label _lblTopPressureUnit;

		[AccessedThroughProperty("Label17")]
		private Label _Label17;

		[AccessedThroughProperty("lblTotalPressureDropUnit")]
		private Label _lblTotalPressureDropUnit;

		[AccessedThroughProperty("Label43")]
		private Label _Label43;

		[AccessedThroughProperty("LabelDelta")]
		private Label _LabelDelta;

		[AccessedThroughProperty("fraColumnData")]
		private GroupBox _fraColumnData;

		[AccessedThroughProperty("Label40")]
		private Label _Label40;

		[AccessedThroughProperty("txtTotalSections")]
		private Label _txtTotalSections;

		[AccessedThroughProperty("cboUnits")]
		private ComboBox _cboUnits;

		private CUnitTypeModel mUnitTypeModel;

		private CIntegerGuiValue mUnitSelectorGui;

		internal virtual TextBox txtTotalPressureDropWithInternals
		{
			get
			{
				return _txtTotalPressureDropWithInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTotalPressureDropWithInternals = value;
			}
		}

		internal virtual TextBox txtTotalPressureDrop
		{
			get
			{
				return _txtTotalPressureDrop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTotalPressureDrop = value;
			}
		}

		internal virtual TextBox txtTopPressure
		{
			get
			{
				return _txtTopPressure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = txtTopPressure_KeyDown;
				EventHandler value3 = txtTopPressure_Leave;
				if (_txtTopPressure != null)
				{
					_txtTopPressure.KeyDown -= value2;
					_txtTopPressure.Leave -= value3;
				}
				_txtTopPressure = value;
				if (_txtTopPressure != null)
				{
					_txtTopPressure.KeyDown += value2;
					_txtTopPressure.Leave += value3;
				}
			}
		}

		internal virtual Label lblTotalPressureDropWithInternalsUnit
		{
			get
			{
				return _lblTotalPressureDropWithInternalsUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTotalPressureDropWithInternalsUnit = value;
			}
		}

		internal virtual Label lblWithInternals
		{
			get
			{
				return _lblWithInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblWithInternals = value;
			}
		}

		internal virtual Label lblTopPressureUnit
		{
			get
			{
				return _lblTopPressureUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTopPressureUnit = value;
			}
		}

		internal virtual Label Label17
		{
			get
			{
				return _Label17;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label17 = value;
			}
		}

		internal virtual Label lblTotalPressureDropUnit
		{
			get
			{
				return _lblTotalPressureDropUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTotalPressureDropUnit = value;
			}
		}

		internal virtual Label Label43
		{
			get
			{
				return _Label43;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label43 = value;
			}
		}

		internal virtual Label LabelDelta
		{
			get
			{
				return _LabelDelta;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_LabelDelta = value;
			}
		}

		internal virtual GroupBox fraColumnData
		{
			get
			{
				return _fraColumnData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraColumnData = value;
			}
		}

		internal virtual Label Label40
		{
			get
			{
				return _Label40;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label40 = value;
			}
		}

		internal virtual Label txtTotalSections
		{
			get
			{
				return _txtTotalSections;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTotalSections = value;
			}
		}

		internal virtual ComboBox cboUnits
		{
			get
			{
				return _cboUnits;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboUnits = value;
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
			this.txtTopPressure = new System.Windows.Forms.TextBox();
			this.fraColumnData = new System.Windows.Forms.GroupBox();
			this.cboUnits = new System.Windows.Forms.ComboBox();
			this.txtTotalPressureDropWithInternals = new System.Windows.Forms.TextBox();
			this.txtTotalPressureDrop = new System.Windows.Forms.TextBox();
			this.Label17 = new System.Windows.Forms.Label();
			this.lblTotalPressureDropUnit = new System.Windows.Forms.Label();
			this.Label43 = new System.Windows.Forms.Label();
			this.LabelDelta = new System.Windows.Forms.Label();
			this.lblTotalPressureDropWithInternalsUnit = new System.Windows.Forms.Label();
			this.lblWithInternals = new System.Windows.Forms.Label();
			this.lblTopPressureUnit = new System.Windows.Forms.Label();
			this.Label40 = new System.Windows.Forms.Label();
			this.txtTotalSections = new System.Windows.Forms.Label();
			this.fraColumnData.SuspendLayout();
			this.SuspendLayout();
			this.txtTopPressure.AcceptsReturn = true;
			this.txtTopPressure.BackColor = System.Drawing.SystemColors.Window;
			this.txtTopPressure.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTopPressure.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtTopPressure.Location = new System.Drawing.Point(109, 20));
			this.txtTopPressure.MaxLength = 0;
			this.txtTopPressure.Name = "txtTopPressure";
			this.txtTopPressure.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtTopPressure.Size = new System.Drawing.Size(52, 20));
			this.txtTopPressure.TabIndex = 3;
			this.txtTopPressure.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.ToolTip1.SetToolTip(this.txtTopPressure, "Total column pressure difference");
			this.fraColumnData.BackColor = System.Drawing.SystemColors.Control;
			this.fraColumnData.Controls.Add(this.cboUnits);
			this.fraColumnData.Controls.Add(this.txtTotalPressureDropWithInternals);
			this.fraColumnData.Controls.Add(this.txtTotalPressureDrop);
			this.fraColumnData.Controls.Add(this.txtTopPressure);
			this.fraColumnData.Controls.Add(this.Label17);
			this.fraColumnData.Controls.Add(this.lblTotalPressureDropUnit);
			this.fraColumnData.Controls.Add(this.Label43);
			this.fraColumnData.Controls.Add(this.LabelDelta);
			this.fraColumnData.Controls.Add(this.lblTotalPressureDropWithInternalsUnit);
			this.fraColumnData.Controls.Add(this.lblWithInternals);
			this.fraColumnData.Controls.Add(this.lblTopPressureUnit);
			this.fraColumnData.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraColumnData.Location = new System.Drawing.Point(80, 8));
			this.fraColumnData.Name = "fraColumnData";
			System.Windows.Forms.Padding padding2 = (this.fraColumnData.Padding = new System.Windows.Forms.Padding(0));
			this.fraColumnData.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraColumnData.Size = new System.Drawing.Size(582, 49));
			this.fraColumnData.TabIndex = 0;
			this.fraColumnData.TabStop = false;
			this.fraColumnData.Text = "Column data";
			this.cboUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboUnits.FormattingEnabled = true;
			point2 = (this.cboUnits.Location = new System.Drawing.Point(45, 19));
			this.cboUnits.Name = "cboUnits";
			size2 = (this.cboUnits.Size = new System.Drawing.Size(61, 21));
			this.cboUnits.TabIndex = 1;
			this.txtTotalPressureDropWithInternals.AcceptsReturn = true;
			this.txtTotalPressureDropWithInternals.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtTotalPressureDropWithInternals.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTotalPressureDropWithInternals.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTotalPressureDropWithInternals.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTotalPressureDropWithInternals.Location = new System.Drawing.Point(483, 20));
			this.txtTotalPressureDropWithInternals.MaxLength = 0;
			this.txtTotalPressureDropWithInternals.Name = "txtTotalPressureDropWithInternals";
			this.txtTotalPressureDropWithInternals.ReadOnly = true;
			this.txtTotalPressureDropWithInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTotalPressureDropWithInternals.Size = new System.Drawing.Size(85, 20));
			this.txtTotalPressureDropWithInternals.TabIndex = 10;
			this.txtTotalPressureDropWithInternals.TabStop = false;
			this.txtTotalPressureDropWithInternals.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtTotalPressureDrop.AcceptsReturn = true;
			this.txtTotalPressureDrop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtTotalPressureDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTotalPressureDrop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtTotalPressureDrop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTotalPressureDrop.Location = new System.Drawing.Point(267, 20));
			this.txtTotalPressureDrop.MaxLength = 0;
			this.txtTotalPressureDrop.Name = "txtTotalPressureDrop";
			this.txtTotalPressureDrop.ReadOnly = true;
			this.txtTotalPressureDrop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTotalPressureDrop.Size = new System.Drawing.Size(85, 20));
			this.txtTotalPressureDrop.TabIndex = 7;
			this.txtTotalPressureDrop.TabStop = false;
			this.txtTotalPressureDrop.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.Label17.AutoSize = true;
			this.Label17.BackColor = System.Drawing.SystemColors.Control;
			this.Label17.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label17.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label17.Location = new System.Drawing.Point(183, 22));
			this.Label17.Name = "Label17";
			this.Label17.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label17.Size = new System.Drawing.Size(36, 13));
			this.Label17.TabIndex = 5;
			this.Label17.Text = "p total";
			this.lblTotalPressureDropUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblTotalPressureDropUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTotalPressureDropUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTotalPressureDropUnit.Location = new System.Drawing.Point(219, 22));
			this.lblTotalPressureDropUnit.Name = "lblTotalPressureDropUnit";
			this.lblTotalPressureDropUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTotalPressureDropUnit.Size = new System.Drawing.Size(45, 13));
			this.lblTotalPressureDropUnit.TabIndex = 6;
			this.lblTotalPressureDropUnit.Text = "[mbar]";
			this.lblTotalPressureDropUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label43.AutoSize = true;
			this.Label43.BackColor = System.Drawing.SystemColors.Control;
			this.Label43.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label43.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label43.Location = new System.Drawing.Point(8, 22));
			this.Label43.Name = "Label43";
			this.Label43.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label43.Size = new System.Drawing.Size(31, 13));
			this.Label43.TabIndex = 0;
			this.Label43.Text = "p top";
			this.LabelDelta.AutoSize = true;
			this.LabelDelta.BackColor = System.Drawing.SystemColors.Control;
			this.LabelDelta.Cursor = System.Windows.Forms.Cursors.Default;
			this.LabelDelta.Font = new System.Drawing.Font("Symbol", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 2);
			this.LabelDelta.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.LabelDelta.Location = new System.Drawing.Point(172, 21));
			this.LabelDelta.Name = "LabelDelta";
			this.LabelDelta.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.LabelDelta.Size = new System.Drawing.Size(15, 13));
			this.LabelDelta.TabIndex = 4;
			this.LabelDelta.Text = "D";
			this.lblTotalPressureDropWithInternalsUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblTotalPressureDropWithInternalsUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTotalPressureDropWithInternalsUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTotalPressureDropWithInternalsUnit.Location = new System.Drawing.Point(433, 22));
			this.lblTotalPressureDropWithInternalsUnit.Name = "lblTotalPressureDropWithInternalsUnit";
			this.lblTotalPressureDropWithInternalsUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTotalPressureDropWithInternalsUnit.Size = new System.Drawing.Size(45, 13));
			this.lblTotalPressureDropWithInternalsUnit.TabIndex = 9;
			this.lblTotalPressureDropWithInternalsUnit.Text = "[mbar]";
			this.lblTotalPressureDropWithInternalsUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblWithInternals.AutoSize = true;
			this.lblWithInternals.BackColor = System.Drawing.SystemColors.Control;
			this.lblWithInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblWithInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblWithInternals.Location = new System.Drawing.Point(357, 22));
			this.lblWithInternals.Name = "lblWithInternals";
			this.lblWithInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblWithInternals.Size = new System.Drawing.Size(72, 13));
			this.lblWithInternals.TabIndex = 8;
			this.lblWithInternals.Text = "With Internals";
			this.lblTopPressureUnit.BackColor = System.Drawing.SystemColors.Control;
			this.lblTopPressureUnit.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTopPressureUnit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTopPressureUnit.Location = new System.Drawing.Point(58, 22));
			this.lblTopPressureUnit.Name = "lblTopPressureUnit";
			this.lblTopPressureUnit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTopPressureUnit.Size = new System.Drawing.Size(45, 17));
			this.lblTopPressureUnit.TabIndex = 2;
			this.lblTopPressureUnit.Text = "[mbar]";
			this.lblTopPressureUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblTopPressureUnit.Visible = false;
			this.Label40.AutoSize = true;
			this.Label40.BackColor = System.Drawing.SystemColors.Control;
			this.Label40.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label40.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label40.Location = new System.Drawing.Point(1, 8));
			this.Label40.Name = "Label40";
			this.Label40.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label40.Size = new System.Drawing.Size(73, 13));
			this.Label40.TabIndex = 8;
			this.Label40.Text = "Total sections";
			this.txtTotalSections.AutoSize = true;
			this.txtTotalSections.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
			this.txtTotalSections.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.txtTotalSections.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtTotalSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTotalSections.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTotalSections.Location = new System.Drawing.Point(28, 26));
			this.txtTotalSections.Name = "txtTotalSections";
			this.txtTotalSections.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTotalSections.Size = new System.Drawing.Size(21, 22));
			this.txtTotalSections.TabIndex = 7;
			this.txtTotalSections.Text = "0";
			this.txtTotalSections.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Controls.Add(this.fraColumnData);
			this.Controls.Add(this.Label40);
			this.Controls.Add(this.txtTotalSections);
			this.Name = "ctlColDataSummary";
			size2 = (this.Size = new System.Drawing.Size(665, 65));
			this.fraColumnData.ResumeLayout(false);
			this.fraColumnData.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public ctlColDataSummary()
		{
			base.Disposed += ctlColDataSummary_Disposed;
			InitializeComponent();
			UserControl_Initialize();
		}

		private void UserControl_Initialize()
		{
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			FillUnitCombo();
			mUnitSelectorGui = new CIntegerGuiValue().Init(mdlSulcolGlobals.gProject.Info.UnitSelector, null, aUseItemDataAsValue: true).ConnectComboBox(cboUnits, null, delegate
			{
				CalculateTotalPressureDrop();
			});
			cboUnits.Visible = true;
			lblTopPressureUnit.Visible = false;
			fraColumnData.Width = 360;
		}

		private void FillUnitCombo()
		{
			int selectedIndex = cboUnits.SelectedIndex;
			mdlSulcolGlobals.UnitType unitType = mUnitTypeModel.unitType;
			string item;
			string item2;
			if (unitType == mdlSulcolGlobals.UnitType.US)
			{
				item = "mmHg";
				item2 = "psi(a)";
			}
			else
			{
				item = "mbar";
				item2 = "bar";
			}
			cboUnits.Items.Clear();
			cboUnits.Items.Add(item);
			Support.SetItemData(cboUnits, 0, 0);
			cboUnits.Items.Add(item2);
			Support.SetItemData(cboUnits, 1, 1);
			cboUnits.SelectedIndex = Conversions.ToInteger(Interaction.IIf(selectedIndex < 0, 0, selectedIndex));
			if (cboUnits.SelectedIndex == -1)
			{
				cboUnits.SelectedIndex = 0;
			}
		}

		private void DoDisposing()
		{
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
			ClassExtensions.DisposeIfNotNothing(mUnitSelectorGui);
			mUnitSelectorGui = null;
		}

		private void txtTopPressure_Leave(object eventSender, EventArgs eventArgs)
		{
			if (Strings.Len(txtTopPressure.Text) == 0)
			{
				txtTopPressure.Text = Conversions.ToString(0);
			}
			if (mdlSupport.IsReallyNumeric(txtTopPressure.Text))
			{
				RetrieveData();
				return;
			}
			Interaction.MsgBox("Please enter a numeric value for top pressure.");
			mdlSupport.MarkAndFocus(txtTopPressure);
		}

		private void txtTopPressure_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			int keyCode = (int)eventArgs.KeyCode;
			if (keyCode == 13)
			{
				SendKeys.Send("{tab}");
			}
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			FillUnitCombo();
			CalculateTotalPressureDrop();
		}

		public void CalculateTotalPressureDrop()
		{
			CValue cValue = null;
			if (cboUnits.SelectedIndex != mdlSulcolGlobals.gProject.Info.UnitSelector.get_RawValue(aForceThrough: false))
			{
				cboUnits.SelectedIndex = mdlSulcolGlobals.gProject.Info.UnitSelector.get_RawValue(aForceThrough: false);
			}
			bool flag = false;
			mdlSulcolGlobals.gProject.Info.TotalPressureDifference.US = 0.0;
			mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.US = 0.0;
			IEnumerator enumerator = default(IEnumerator);
			CSection cSection;
			CValue cValue2;
			CDistributorResult cDistributorResult;
			CCollectorResult cCollectorResult;
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cSection = (CSection)enumerator.Current;
					cCollectorResult = (CCollectorResult)cSection.SectionInternals.InternalResults[Conversions.ToString(1)];
					cValue2 = ValueFactory.CreatePressureValue();
					switch (cSection.SectionType)
					{
					case CSection.eSectionType.stPacking:
						cValue = cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop;
						cDistributorResult = (CDistributorResult)cSection.SectionInternals.InternalResults[Conversions.ToString(0)];
						cValue2.US = cDistributorResult.Dp.US + cCollectorResult.Dp.US;
						break;
					case CSection.eSectionType.stTRAY:
						cValue = ValueFactory.CreatePressureValue();
						cValue.SI = cSection.GetAveragePressureDrop() * cSection.TrayGeometryData.NumberOfTrays.US;
						cValue2.US = cCollectorResult.Dp.US;
						break;
					}
					if (!flag)
					{
						flag = cValue.ValueIsNA;
					}
					mdlSulcolGlobals.gProject.Info.TotalPressureDifference.US = mdlSulcolGlobals.gProject.Info.TotalPressureDifference.US + cValue.US;
					mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.US = mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.US + cValue.US + cValue2.US;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (flag)
			{
				txtTotalPressureDrop.Text = "N/A";
				txtTotalPressureDropWithInternals.Text = "N/A";
			}
			else
			{
				txtTotalPressureDrop.Text = mdlSulcolGlobals.gProject.Info.TotalPressureDifference.ValueAsString;
				txtTotalPressureDropWithInternals.Text = mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.ValueAsString;
			}
			txtTotalSections.Text = Conversions.ToString(mdlSulcolGlobals.gProject.SectionController.sections.Count);
			ShowData();
			cValue = null;
			cSection = null;
			cValue2 = null;
			cDistributorResult = null;
			cCollectorResult = null;
		}

		private void RetrieveData()
		{
			mdlSulcolGlobals.gProject.Info.TopPressureDisp.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(txtTopPressure.Text));
		}

		private void ShowData()
		{
			lblTotalPressureDropUnit.Text = mdlSulcolGlobals.gProject.Info.TotalPressureDifference.Label;
			lblTopPressureUnit.Text = mdlSulcolGlobals.gProject.Info.TopPressureDisp.Label;
			lblTotalPressureDropWithInternalsUnit.Text = mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.Label;
			ToolTip1.SetToolTip(txtTotalPressureDrop, mdlSulcolGlobals.gProject.Info.TotalPressureDifference.ToolTipInformation);
			ToolTip1.SetToolTip(txtTopPressure, mdlSulcolGlobals.gProject.Info.TopPressureDisp.ToolTipInformation);
			ToolTip1.SetToolTip(txtTotalPressureDropWithInternals, mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.ToolTipInformation);
			txtTopPressure.Text = mdlSulcolGlobals.gProject.Info.TopPressureDisp.ValueAsString;
		}

		private void ctlColDataSummary_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
