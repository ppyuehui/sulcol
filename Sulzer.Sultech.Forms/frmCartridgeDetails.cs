using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class frmCartridgeDetails : Form
	{
		public delegate void ActualIndexChangedEventHandler(short newIndex);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("ctlCartridgesGrid")]
		private GridViewAsFPSpread _ctlCartridgesGrid;

		[AccessedThroughProperty("colSelection")]
		private DataGridViewCheckBoxColumn _colSelection;

		[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

		[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

		[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

		[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

		[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

		[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

		[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

		[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CColTrayCartridge mCartridges;

		private short mActualIndex;

		private CUnitTypeModel mUnitTypeModel;

		private ActualIndexChangedEventHandler ActualIndexChangedEvent;

		internal virtual GridViewAsFPSpread ctlCartridgesGrid
		{
			get
			{
				return _ctlCartridgesGrid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = ctlCartridgesGrid_KeyUpEvent;
				DataGridViewCellEventHandler value3 = ctlCartridgesGrid_ClickEvent;
				if (_ctlCartridgesGrid != null)
				{
					_ctlCartridgesGrid.KeyUp -= value2;
					_ctlCartridgesGrid.CellClick -= value3;
				}
				_ctlCartridgesGrid = value;
				if (_ctlCartridgesGrid != null)
				{
					_ctlCartridgesGrid.KeyUp += value2;
					_ctlCartridgesGrid.CellClick += value3;
				}
			}
		}

		internal virtual DataGridViewCheckBoxColumn colSelection
		{
			get
			{
				return _colSelection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colSelection = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
		{
			get
			{
				return _DataGridViewTextBoxColumn2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
		{
			get
			{
				return _DataGridViewTextBoxColumn3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn3 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
		{
			get
			{
				return _DataGridViewTextBoxColumn4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn4 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
		{
			get
			{
				return _DataGridViewTextBoxColumn5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn5 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
		{
			get
			{
				return _DataGridViewTextBoxColumn6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn6 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
		{
			get
			{
				return _DataGridViewTextBoxColumn7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn7 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
		{
			get
			{
				return _DataGridViewTextBoxColumn8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn8 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
		{
			get
			{
				return _DataGridViewTextBoxColumn9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn9 = value;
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

		public CColTrayCartridge Cartridges
		{
			set
			{
				mCartridges = value;
			}
		}

		public short ActualIndex
		{
			set
			{
				if (value > 0 && value <= 38)
				{
					mActualIndex = value;
				}
				if ((mCartridges != null) & (Operators.CompareString(Form.ActiveForm.Name, "frmCartridgeDetails", TextCompare: false) != 0))
				{
					ShowGridData();
				}
			}
		}

		public event ActualIndexChangedEventHandler ActualIndexChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ActualIndexChangedEvent = (ActualIndexChangedEventHandler)Delegate.Combine(ActualIndexChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ActualIndexChangedEvent = (ActualIndexChangedEventHandler)Delegate.Remove(ActualIndexChangedEvent, value);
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmCartridgeDetails));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.ctlCartridgesGrid = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colSelection = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.ctlCartridgesGrid).BeginInit();
			this.SuspendLayout();
			this.ctlCartridgesGrid.AllowUserToAddRows = false;
			this.ctlCartridgesGrid.AllowUserToDeleteRows = false;
			this.ctlCartridgesGrid.AllowUserToResizeColumns = false;
			this.ctlCartridgesGrid.AllowUserToResizeRows = false;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.ctlCartridgesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.ctlCartridgesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.ctlCartridgesGrid.Columns.AddRange(this.colSelection, this.DataGridViewTextBoxColumn2, this.DataGridViewTextBoxColumn3, this.DataGridViewTextBoxColumn4, this.DataGridViewTextBoxColumn5, this.DataGridViewTextBoxColumn6, this.DataGridViewTextBoxColumn7, this.DataGridViewTextBoxColumn8, this.DataGridViewTextBoxColumn9);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.ctlCartridgesGrid.DefaultCellStyle = dataGridViewCellStyle2;
			this.ctlCartridgesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctlCartridgesGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
			System.Drawing.Point point2 = (this.ctlCartridgesGrid.Location = new System.Drawing.Point(0, 0));
			this.ctlCartridgesGrid.Name = "ctlCartridgesGrid";
			this.ctlCartridgesGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.ctlCartridgesGrid.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.ctlCartridgesGrid.RowTemplate.Height = 18;
			System.Drawing.Size size2 = (this.ctlCartridgesGrid.Size = new System.Drawing.Size(573, 669));
			this.ctlCartridgesGrid.TabIndex = 1;
			this.ctlCartridgesGrid.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.ctlCartridgesGrid.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.ctlCartridgesGrid.WrapperCol = 1;
			this.ctlCartridgesGrid.WrapperMaxCols = 9;
			this.ctlCartridgesGrid.WrapperMaxRows = 38;
			this.ctlCartridgesGrid.WrapperRow = 1;
			this.ctlCartridgesGrid.WrapperRowHidden = false;
			this.ctlCartridgesGrid.WrapperValue = null;
			this.colSelection.HeaderText = "Col";
			this.colSelection.Name = "colSelection";
			this.colSelection.ReadOnly = true;
			this.colSelection.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colSelection.Width = 30;
			this.DataGridViewTextBoxColumn2.HeaderText = " A";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
			this.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn2.Width = 60;
			this.DataGridViewTextBoxColumn3.HeaderText = " B";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn3.ReadOnly = true;
			this.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn3.Width = 60;
			this.DataGridViewTextBoxColumn4.HeaderText = " C";
			this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			this.DataGridViewTextBoxColumn4.ReadOnly = true;
			this.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn4.Width = 60;
			this.DataGridViewTextBoxColumn5.HeaderText = " D";
			this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			this.DataGridViewTextBoxColumn5.ReadOnly = true;
			this.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn5.Width = 60;
			this.DataGridViewTextBoxColumn6.HeaderText = " E";
			this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			this.DataGridViewTextBoxColumn6.ReadOnly = true;
			this.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn6.Width = 60;
			this.DataGridViewTextBoxColumn7.HeaderText = " F";
			this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			this.DataGridViewTextBoxColumn7.ReadOnly = true;
			this.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn7.Width = 60;
			this.DataGridViewTextBoxColumn8.HeaderText = " G";
			this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			this.DataGridViewTextBoxColumn8.ReadOnly = true;
			this.DataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn8.Width = 60;
			this.DataGridViewTextBoxColumn9.HeaderText = " H";
			this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			this.DataGridViewTextBoxColumn9.ReadOnly = true;
			this.DataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn9.Width = 60;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(573, 669));
			this.Controls.Add(this.ctlCartridgesGrid);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.HelpProvider.SetHelpKeyword(this, "Cartridge Trays");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmCartridgeDetails";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Cartriges Overview";
			((System.ComponentModel.ISupportInitialize)this.ctlCartridgesGrid).EndInit();
			this.ResumeLayout(false);
		}

		private void ctlCartridgesGrid_ClickEvent(object eventSender, DataGridViewCellEventArgs eventArgs)
		{
			checked
			{
				if ((eventArgs.ColumnIndex == 0) & (eventArgs.RowIndex >= 0) & (eventArgs.RowIndex != mActualIndex - 1))
				{
					mActualIndex = (short)(eventArgs.RowIndex + 1);
					ActualIndexChangedEvent?.Invoke(mActualIndex);
				}
				UpdateActualIndex();
				if (eventArgs.RowIndex >= 0)
				{
					SetResultGridTooltipInformation(eventArgs.RowIndex);
				}
			}
		}

		private void ctlCartridgesGrid_KeyUpEvent(object eventSender, KeyEventArgs eventArgs)
		{
			switch (eventArgs.KeyCode)
			{
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				SetResultGridTooltipInformation(ctlCartridgesGrid.WrapperActiveRow);
				break;
			}
		}

		private void ShowGridData()
		{
			if (mCartridges == null)
			{
				return;
			}
			short num = 0;
			InitLabelRow();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mCartridges.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCartridge cTrayCartridge = (CTrayCartridge)enumerator.Current;
					CTrayCartridge cTrayCartridge2 = cTrayCartridge;
					num = checked((short)(num + 1));
					SetCellText(0, num, Conversions.ToString((int)cTrayCartridge2.Index));
					if (num == mActualIndex)
					{
						SetCellText(1, num, "1");
					}
					else
					{
						SetCellText(1, num, "0");
					}
					SetCellText(2, num, cTrayCartridge2.DowncomerWidth.ValueAsString, isCalculated: true);
					SetCellText(3, num, cTrayCartridge2.SVG_Default.ValueAsString, isCalculated: true);
					SetCellText(4, num, cTrayCartridge2.BDH_Default.ValueAsString, isCalculated: true);
					SetCellText(5, num, cTrayCartridge2.DowncomerArea.ValueAsString, isCalculated: true);
					SetCellText(6, num, cTrayCartridge2.BubblingArea.ValueAsString, isCalculated: true);
					SetCellText(7, num, cTrayCartridge2.WeirLength.ValueAsString, isCalculated: true);
					SetCellText(8, num, cTrayCartridge2.DiameterMin.ValueAsString, isCalculated: true);
					SetCellText(9, num, cTrayCartridge2.DiameterMax.ValueAsString, isCalculated: true);
					cTrayCartridge2 = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			ctlCartridgesGrid.WrapperCol = 1;
			ctlCartridgesGrid.WrapperRow = 1;
		}

		private void InitLabelRow()
		{
			ctlCartridgesGrid.WrapperRow = 0;
			CTrayCartridge cTrayCartridge = mCartridges[1];
			SetCellText(0, 0, "Idx");
			SetCellText(1, 0, "Cur");
			SetCellText(2, 0, "DC Width " + cTrayCartridge.DowncomerWidth.Label);
			SetCellText(3, 0, "SVG def.");
			SetCellText(4, 0, "BDH def.");
			SetCellText(5, 0, "DCA " + cTrayCartridge.DowncomerArea.Label);
			SetCellText(6, 0, "AB " + cTrayCartridge.BubblingArea.Label);
			SetCellText(7, 0, "Weir length " + cTrayCartridge.WeirLength.Label);
			SetCellText(8, 0, "Diam Min " + cTrayCartridge.DiameterMin.Label);
			SetCellText(9, 0, "Diam Max " + cTrayCartridge.DiameterMax.Label);
		}

		private void SetCellText(short aColumn, short aRow, string aRowText, bool isCalculated = false)
		{
			ctlCartridgesGrid.WrapperCol = aColumn;
			ctlCartridgesGrid.WrapperRow = aRow;
			ctlCartridgesGrid.Text = aRowText;
			if (isCalculated)
			{
				ctlCartridgesGrid.WrapperCellBackColor = Color.FromArgb(255, 255, 192);
			}
			ctlCartridgesGrid.WrapperTypeHAlign = 2;
		}

		private void UpdateActualIndex()
		{
			short num = 1;
			checked
			{
				do
				{
					if (num != mActualIndex)
					{
						SetCellText(1, num, "0");
					}
					else
					{
						SetCellText(1, num, "1");
					}
					num = (short)unchecked(num + 1);
				}
				while (num <= 38);
				ctlCartridgesGrid.WrapperCol = 1;
				ctlCartridgesGrid.WrapperRow = mActualIndex;
			}
		}

		private void SetResultGridTooltipInformation(int aRow)
		{
			//Discarded unreachable code: IL_008a
			CTrayCartridge cTrayCartridge = mCartridges[checked(aRow + 1)];
			CValue cValue;
			switch (ctlCartridgesGrid.WrapperCol)
			{
			default:
				return;
			case 2:
				cValue = cTrayCartridge.DowncomerWidth;
				break;
			case 3:
				cValue = cTrayCartridge.SVG_Default;
				break;
			case 4:
				cValue = cTrayCartridge.BDH_Default;
				break;
			case 5:
				cValue = cTrayCartridge.DowncomerArea;
				break;
			case 6:
				cValue = cTrayCartridge.BubblingArea;
				break;
			case 7:
				cValue = cTrayCartridge.WeirLength;
				break;
			case 8:
				cValue = cTrayCartridge.DiameterMin;
				break;
			case 9:
				cValue = cTrayCartridge.DiameterMax;
				break;
			}
			ToolTip1.SetToolTip(ctlCartridgesGrid, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
		}

		private void frmCartridgeDetails_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
			mCartridges = null;
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			ShowGridData();
		}

		public frmCartridgeDetails()
		{
			base.FormClosed += frmCartridgeDetails_FormClosed;
			base.FormClosing += frmCartridgeDetails_FormClosing;
			InitializeComponent();
			ctlCartridgesGrid.WrapperMaxRows = 38;
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			ShowGridData();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		private void frmCartridgeDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
			else
			{
				mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			}
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}
	}
}
