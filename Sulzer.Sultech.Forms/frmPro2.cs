using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Import_Export;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmPro2 : Form
	{
		private enum eViewMode
		{
			vmVTLF,
			vmVFLT
		}

		private IContainer components;

		[AccessedThroughProperty("optViewModeVFLT")]
		private RadioButton _optViewModeVFLT;

		[AccessedThroughProperty("optViewModeVTLF")]
		private RadioButton _optViewModeVTLF;

		[AccessedThroughProperty("cmdOpenFile")]
		private Button _cmdOpenFile;

		[AccessedThroughProperty("cboColumn")]
		private ComboBox _cboColumn;

		[AccessedThroughProperty("lblNumberOfTS")]
		private Label _lblNumberOfTS;

		[AccessedThroughProperty("lblRemarkNumberOfTS")]
		private Label _lblRemarkNumberOfTS;

		[AccessedThroughProperty("lblColumn")]
		private Label _lblColumn;

		[AccessedThroughProperty("fraFile")]
		private GroupBox _fraFile;

		[AccessedThroughProperty("ctlDrag")]
		private TextBox _ctlDrag;

		[AccessedThroughProperty("fraLoads")]
		private GroupBox _fraLoads;

		[AccessedThroughProperty("fraViewMode")]
		private GroupBox _fraViewMode;

		[AccessedThroughProperty("grdLoads")]
		private GridViewAsFPSpread _grdLoads;

		[AccessedThroughProperty("colRhoGas")]
		private DataGridViewTextBoxColumn _colRhoGas;

		[AccessedThroughProperty("colVapor")]
		private DataGridViewTextBoxColumn _colVapor;

		[AccessedThroughProperty("colRhoLiq")]
		private DataGridViewTextBoxColumn _colRhoLiq;

		[AccessedThroughProperty("colLiquid")]
		private DataGridViewTextBoxColumn _colLiquid;

		[AccessedThroughProperty("colViscLiq")]
		private DataGridViewTextBoxColumn _colViscLiq;

		[AccessedThroughProperty("colViscGas")]
		private DataGridViewTextBoxColumn _colViscGas;

		[AccessedThroughProperty("colSurfTension")]
		private DataGridViewTextBoxColumn _colSurfTension;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private Collection mTSPerColumn;

		private Collection mColumnsVaporToTray;

		private Collection mColumnsVaporFromTray;

		private CUnitTypeModel mUnitTypeModel;

		private bool mHasData;

		private frmImport.eImportFormat mImportFormat;

		private short mStages;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024Dispose_002420112_0024fTerminateCalled;

		public virtual RadioButton optViewModeVFLT
		{
			get
			{
				return _optViewModeVFLT;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optViewModeVFLT_CheckedChanged;
				if (_optViewModeVFLT != null)
				{
					_optViewModeVFLT.CheckedChanged -= value2;
				}
				_optViewModeVFLT = value;
				if (_optViewModeVFLT != null)
				{
					_optViewModeVFLT.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optViewModeVTLF
		{
			get
			{
				return _optViewModeVTLF;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optViewModeVTLF_CheckedChanged;
				if (_optViewModeVTLF != null)
				{
					_optViewModeVTLF.CheckedChanged -= value2;
				}
				_optViewModeVTLF = value;
				if (_optViewModeVTLF != null)
				{
					_optViewModeVTLF.CheckedChanged += value2;
				}
			}
		}

		public virtual Button cmdOpenFile
		{
			get
			{
				return _cmdOpenFile;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = cmdOpenFile_DragOver;
				DragEventHandler value3 = cmdOpenFile_DragDrop;
				EventHandler value4 = cmdOpenFile_Click;
				if (_cmdOpenFile != null)
				{
					_cmdOpenFile.DragOver -= value2;
					_cmdOpenFile.DragDrop -= value3;
					_cmdOpenFile.Click -= value4;
				}
				_cmdOpenFile = value;
				if (_cmdOpenFile != null)
				{
					_cmdOpenFile.DragOver += value2;
					_cmdOpenFile.DragDrop += value3;
					_cmdOpenFile.Click += value4;
				}
			}
		}

		public virtual ComboBox cboColumn
		{
			get
			{
				return _cboColumn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboColumn_SelectedIndexChanged;
				if (_cboColumn != null)
				{
					_cboColumn.SelectedIndexChanged -= value2;
				}
				_cboColumn = value;
				if (_cboColumn != null)
				{
					_cboColumn.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual Label lblNumberOfTS
		{
			get
			{
				return _lblNumberOfTS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNumberOfTS = value;
			}
		}

		public virtual Label lblRemarkNumberOfTS
		{
			get
			{
				return _lblRemarkNumberOfTS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRemarkNumberOfTS = value;
			}
		}

		public virtual Label lblColumn
		{
			get
			{
				return _lblColumn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblColumn = value;
			}
		}

		public virtual GroupBox fraFile
		{
			get
			{
				return _fraFile;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFile = value;
			}
		}

		public virtual TextBox ctlDrag
		{
			get
			{
				return _ctlDrag;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlDrag = value;
			}
		}

		public virtual GroupBox fraLoads
		{
			get
			{
				return _fraLoads;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraLoads = value;
			}
		}

		internal virtual GroupBox fraViewMode
		{
			get
			{
				return _fraViewMode;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraViewMode = value;
			}
		}

		internal virtual GridViewAsFPSpread grdLoads
		{
			get
			{
				return _grdLoads;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = grdLoads_MouseMove;
				if (_grdLoads != null)
				{
					_grdLoads.MouseMove -= value2;
				}
				_grdLoads = value;
				if (_grdLoads != null)
				{
					_grdLoads.MouseMove += value2;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn colRhoGas
		{
			get
			{
				return _colRhoGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colRhoGas = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colVapor
		{
			get
			{
				return _colVapor;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colVapor = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colRhoLiq
		{
			get
			{
				return _colRhoLiq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colRhoLiq = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colLiquid
		{
			get
			{
				return _colLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colLiquid = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colViscLiq
		{
			get
			{
				return _colViscLiq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colViscLiq = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colViscGas
		{
			get
			{
				return _colViscGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colViscGas = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colSurfTension
		{
			get
			{
				return _colSurfTension;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colSurfTension = value;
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

		private string OpenFileDialogFilter
		{
			get
			{
				string text = "Pro/II / Aspen Output File (*.out;*.xls)|*.out;*.xls";
				text += "|Pro/II Output File (*.out)|*.out";
				text += "|Aspen Output File (*.xls)|*.xls";
				return text + "|All Files (*.*)|*.*";
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_0024STATIC_0024Dispose_002420112_0024fTerminateCalled)
				{
					DisposeForm();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmPro2));
			this.fraFile = new System.Windows.Forms.GroupBox();
			this.fraViewMode = new System.Windows.Forms.GroupBox();
			this.optViewModeVFLT = new System.Windows.Forms.RadioButton();
			this.optViewModeVTLF = new System.Windows.Forms.RadioButton();
			this.cmdOpenFile = new System.Windows.Forms.Button();
			this.cboColumn = new System.Windows.Forms.ComboBox();
			this.lblNumberOfTS = new System.Windows.Forms.Label();
			this.lblRemarkNumberOfTS = new System.Windows.Forms.Label();
			this.lblColumn = new System.Windows.Forms.Label();
			this.fraLoads = new System.Windows.Forms.GroupBox();
			this.grdLoads = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colRhoGas = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colVapor = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colRhoLiq = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLiquid = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colViscLiq = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colViscGas = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colSurfTension = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ctlDrag = new System.Windows.Forms.TextBox();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraFile.SuspendLayout();
			this.fraViewMode.SuspendLayout();
			this.fraLoads.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.grdLoads).BeginInit();
			this.SuspendLayout();
			this.fraFile.BackColor = System.Drawing.SystemColors.Control;
			this.fraFile.Controls.Add(this.fraViewMode);
			this.fraFile.Controls.Add(this.cmdOpenFile);
			this.fraFile.Controls.Add(this.cboColumn);
			this.fraFile.Controls.Add(this.lblNumberOfTS);
			this.fraFile.Controls.Add(this.lblRemarkNumberOfTS);
			this.fraFile.Controls.Add(this.lblColumn);
			this.fraFile.Dock = System.Windows.Forms.DockStyle.Top;
			this.fraFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.fraFile.ForeColor = System.Drawing.SystemColors.ControlText;
			this.HelpProvider.SetHelpKeyword(this.fraFile, "Overview");
			this.HelpProvider.SetHelpNavigator(this.fraFile, System.Windows.Forms.HelpNavigator.KeywordIndex);
			System.Drawing.Point point2 = (this.fraFile.Location = new System.Drawing.Point(0, 0));
			this.fraFile.Name = "fraFile";
			System.Windows.Forms.Padding padding2 = (this.fraFile.Padding = new System.Windows.Forms.Padding(0));
			this.fraFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this.fraFile, true);
			System.Drawing.Size size2 = (this.fraFile.Size = new System.Drawing.Size(664, 97));
			this.fraFile.TabIndex = 2;
			this.fraFile.TabStop = false;
			this.fraViewMode.Controls.Add(this.optViewModeVFLT);
			this.fraViewMode.Controls.Add(this.optViewModeVTLF);
			point2 = (this.fraViewMode.Location = new System.Drawing.Point(536, 7));
			this.fraViewMode.Name = "fraViewMode";
			size2 = (this.fraViewMode.Size = new System.Drawing.Size(102, 54));
			this.fraViewMode.TabIndex = 9;
			this.fraViewMode.TabStop = false;
			this.optViewModeVFLT.BackColor = System.Drawing.SystemColors.Control;
			this.optViewModeVFLT.Cursor = System.Windows.Forms.Cursors.Default;
			this.optViewModeVFLT.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optViewModeVFLT.Location = new System.Drawing.Point(6, 32));
			this.optViewModeVFLT.Name = "optViewModeVFLT";
			this.optViewModeVFLT.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optViewModeVFLT.Size = new System.Drawing.Size(90, 17));
			this.optViewModeVFLT.TabIndex = 10;
			this.optViewModeVFLT.TabStop = true;
			this.optViewModeVFLT.Text = "Show VF/LT";
			this.optViewModeVFLT.UseVisualStyleBackColor = false;
			this.optViewModeVTLF.BackColor = System.Drawing.SystemColors.Control;
			this.optViewModeVTLF.Checked = true;
			this.optViewModeVTLF.Cursor = System.Windows.Forms.Cursors.Default;
			this.optViewModeVTLF.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optViewModeVTLF.Location = new System.Drawing.Point(6, 9));
			this.optViewModeVTLF.Name = "optViewModeVTLF";
			this.optViewModeVTLF.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optViewModeVTLF.Size = new System.Drawing.Size(90, 17));
			this.optViewModeVTLF.TabIndex = 9;
			this.optViewModeVTLF.TabStop = true;
			this.optViewModeVTLF.Text = "Show VT/LF";
			this.optViewModeVTLF.UseVisualStyleBackColor = false;
			this.cmdOpenFile.AllowDrop = true;
			this.cmdOpenFile.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOpenFile.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOpenFile.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOpenFile.Location = new System.Drawing.Point(16, 16));
			this.cmdOpenFile.Name = "cmdOpenFile";
			this.cmdOpenFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOpenFile.Size = new System.Drawing.Size(121, 25));
			this.cmdOpenFile.TabIndex = 5;
			this.cmdOpenFile.Text = "&Open";
			this.cmdOpenFile.UseVisualStyleBackColor = false;
			this.cboColumn.BackColor = System.Drawing.SystemColors.Window;
			this.cboColumn.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboColumn.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboColumn.Location = new System.Drawing.Point(86, 67));
			this.cboColumn.Name = "cboColumn";
			this.cboColumn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboColumn.Size = new System.Drawing.Size(552, 21));
			this.cboColumn.TabIndex = 4;
			this.cboColumn.Text = "No Columns in the List";
			this.lblNumberOfTS.BackColor = System.Drawing.SystemColors.Control;
			this.lblNumberOfTS.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNumberOfTS.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNumberOfTS.Location = new System.Drawing.Point(264, 24));
			this.lblNumberOfTS.Name = "lblNumberOfTS";
			this.lblNumberOfTS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNumberOfTS.Size = new System.Drawing.Size(25, 13));
			this.lblNumberOfTS.TabIndex = 7;
			this.lblNumberOfTS.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblRemarkNumberOfTS.BackColor = System.Drawing.SystemColors.Control;
			this.lblRemarkNumberOfTS.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRemarkNumberOfTS.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblRemarkNumberOfTS.Location = new System.Drawing.Point(176, 24));
			this.lblRemarkNumberOfTS.Name = "lblRemarkNumberOfTS";
			this.lblRemarkNumberOfTS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRemarkNumberOfTS.Size = new System.Drawing.Size(89, 13));
			this.lblRemarkNumberOfTS.TabIndex = 6;
			this.lblRemarkNumberOfTS.Text = "Number of TS:";
			this.lblColumn.BackColor = System.Drawing.SystemColors.Control;
			this.lblColumn.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblColumn.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblColumn.Location = new System.Drawing.Point(13, 70));
			this.lblColumn.Name = "lblColumn";
			this.lblColumn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblColumn.Size = new System.Drawing.Size(57, 13));
			this.lblColumn.TabIndex = 3;
			this.lblColumn.Text = "Column:";
			this.fraLoads.BackColor = System.Drawing.SystemColors.Control;
			this.fraLoads.Controls.Add(this.grdLoads);
			this.fraLoads.Controls.Add(this.ctlDrag);
			this.fraLoads.Dock = System.Windows.Forms.DockStyle.Fill;
			this.fraLoads.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.fraLoads.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraLoads.Location = new System.Drawing.Point(0, 97));
			this.fraLoads.Name = "fraLoads";
			padding2 = (this.fraLoads.Padding = new System.Windows.Forms.Padding(0));
			this.fraLoads.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraLoads.Size = new System.Drawing.Size(664, 487));
			this.fraLoads.TabIndex = 0;
			this.fraLoads.TabStop = false;
			this.grdLoads.AllowUserToAddRows = false;
			this.grdLoads.AllowUserToDeleteRows = false;
			this.grdLoads.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.grdLoads.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.grdLoads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdLoads.Columns.AddRange(this.colRhoGas, this.colVapor, this.colRhoLiq, this.colLiquid, this.colViscLiq, this.colViscGas, this.colSurfTension);
			point2 = (this.grdLoads.Location = new System.Drawing.Point(8, 16));
			this.grdLoads.MultiSelect = false;
			this.grdLoads.Name = "grdLoads";
			this.grdLoads.ReadOnly = true;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.grdLoads.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.grdLoads.RowHeadersWidth = 105;
			size2 = (this.grdLoads.Size = new System.Drawing.Size(653, 464));
			this.grdLoads.TabIndex = 9;
			this.grdLoads.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.grdLoads.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.grdLoads.WrapperCol = 1;
			this.grdLoads.WrapperMaxCols = 7;
			this.grdLoads.WrapperMaxRows = 20;
			this.grdLoads.WrapperRow = 1;
			this.grdLoads.WrapperRowHidden = false;
			this.grdLoads.WrapperValue = null;
			this.colRhoGas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colRhoGas.HeaderText = "RhoG";
			this.colRhoGas.Name = "colRhoGas";
			this.colRhoGas.ReadOnly = true;
			this.colRhoGas.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colRhoGas.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colRhoGas.Width = 75;
			this.colVapor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colVapor.HeaderText = "Vapor";
			this.colVapor.Name = "colVapor";
			this.colVapor.ReadOnly = true;
			this.colVapor.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colVapor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colVapor.Width = 75;
			this.colRhoLiq.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colRhoLiq.HeaderText = "RhoL";
			this.colRhoLiq.Name = "colRhoLiq";
			this.colRhoLiq.ReadOnly = true;
			this.colRhoLiq.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colRhoLiq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colRhoLiq.Width = 75;
			this.colLiquid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colLiquid.HeaderText = "Liquid";
			this.colLiquid.Name = "colLiquid";
			this.colLiquid.ReadOnly = true;
			this.colLiquid.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colLiquid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colLiquid.Width = 75;
			this.colViscLiq.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colViscLiq.HeaderText = "VisL";
			this.colViscLiq.Name = "colViscLiq";
			this.colViscLiq.ReadOnly = true;
			this.colViscLiq.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colViscLiq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colViscLiq.Width = 75;
			this.colViscGas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colViscGas.HeaderText = "VisG";
			this.colViscGas.Name = "colViscGas";
			this.colViscGas.ReadOnly = true;
			this.colViscGas.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colViscGas.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colViscGas.Width = 75;
			this.colSurfTension.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colSurfTension.HeaderText = "S Tension";
			this.colSurfTension.Name = "colSurfTension";
			this.colSurfTension.ReadOnly = true;
			this.colSurfTension.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.colSurfTension.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colSurfTension.Width = 75;
			this.ctlDrag.AcceptsReturn = true;
			this.ctlDrag.BackColor = System.Drawing.SystemColors.Window;
			this.ctlDrag.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.ctlDrag.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.ctlDrag.Location = new System.Drawing.Point(515, 6));
			this.ctlDrag.MaxLength = 0;
			this.ctlDrag.Name = "ctlDrag";
			this.ctlDrag.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.ctlDrag.Size = new System.Drawing.Size(137, 20));
			this.ctlDrag.TabIndex = 8;
			this.ctlDrag.Text = "Text1";
			this.ctlDrag.Visible = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(664, 584));
			this.Controls.Add(this.fraLoads);
			this.Controls.Add(this.fraFile);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmPro2";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Open Pro II / Apsen File";
			this.fraFile.ResumeLayout(false);
			this.fraViewMode.ResumeLayout(false);
			this.fraLoads.ResumeLayout(false);
			this.fraLoads.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.grdLoads).EndInit();
			this.ResumeLayout(false);
		}

		public frmPro2()
		{
			base.FormClosing += frmPro2_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			FormInit();
			Text = "Analyzing PRO/II / Aspen Output File";
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			mdlSulcolGlobals.Properties.get_Prop("Pro2ViewMode").ConnectGroupBox(fraViewMode);
			base.Show();
		}

		private void DoOpenAspenFile(string aFileName)
		{
			CImporter cImporter = new CImporter();
			mColumnsVaporFromTray = null;
			Collection collection = cImporter.ImportAspenFile(aFileName, ref mColumnsVaporToTray, ref mTSPerColumn);
			if (collection.Count < 1)
			{
				Interaction.MsgBox("The selected file is not a valid Pro2/Aspen file. Please select a valid one!", MsgBoxStyle.Critical, "Error");
			}
			else
			{
				Text = "Aspen [" + Path.GetFileName(aFileName) + "]";
				cboColumn.Items.Clear();
				grdLoads.WrapperClear();
				FillColumnCollectionCombo(collection);
				mHasData = true;
				cboColumn.Visible = false;
				lblColumn.Visible = false;
			}
			cImporter = null;
		}

		private void DoOpenPro2File(string aFileName)
		{
			CImporter cImporter = new CImporter();
			Collection collection = cImporter.ImportPro2File(aFileName, ref mColumnsVaporToTray, ref mColumnsVaporFromTray, ref mTSPerColumn);
			if (collection.Count < 1)
			{
				Interaction.MsgBox("The selected file is not a valid Pro2/Aspen file. Please select a valid one!", MsgBoxStyle.Critical, "Error");
			}
			else
			{
				Text = "Pro/II [" + Path.GetFileName(aFileName) + "] (Version " + Conversions.ToString(cImporter.GetPro2Version(aFileName)) + ")";
				cboColumn.Items.Clear();
				grdLoads.WrapperClear();
				FillColumnCollectionCombo(collection);
				cboColumn.Visible = true;
				lblColumn.Visible = true;
				mHasData = true;
			}
			cImporter = null;
		}

		private void FillColumnCollectionCombo(Collection theCollection)
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = theCollection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
					cboColumn.Items.Add(RuntimeHelpers.GetObjectValue(objectValue));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (cboColumn.Items.Count > 0)
			{
				cboColumn.SelectedIndex = 0;
			}
		}

		private void SetDataGridHeader()
		{
			if (mColumnsVaporToTray != null)
			{
				CFluidElement cFluidElement = (CFluidElement)NewLateBinding.LateGet(NewLateBinding.LateIndexGet(mColumnsVaporToTray[cboColumn.Text], new object[1] { 1 }, null), null, "fluidElement", new object[0], null, null, null);
				grdLoads.PushCurrentCell();
				CFluidElement cFluidElement2 = cFluidElement;
				grdLoads.WrapperRow = 0;
				grdLoads.WrapperCol = 1;
				grdLoads.WrapperValue = "RhoG\r\n" + cFluidElement2.RhoG.Label;
				grdLoads.WrapperCol = 2;
				grdLoads.WrapperValue = "Vapor\r\n" + cFluidElement2.FlowG.Label;
				grdLoads.WrapperCol = 3;
				grdLoads.WrapperValue = "RhoL\r\n" + cFluidElement2.RhoL.Label;
				grdLoads.WrapperCol = 4;
				grdLoads.WrapperValue = "Liquid\r\n" + cFluidElement2.FlowL.Label;
				grdLoads.WrapperCol = 5;
				grdLoads.WrapperValue = "VisL\r\n" + cFluidElement2.EtaL.Label;
				grdLoads.WrapperCol = 6;
				grdLoads.WrapperValue = "VisG\r\n" + cFluidElement2.EtaG.Label;
				grdLoads.WrapperCol = 7;
				grdLoads.WrapperValue = "STension\r\n" + cFluidElement2.Sigma.Label;
				cFluidElement2 = null;
				grdLoads.PopCurrentCell();
				cFluidElement = null;
			}
		}

		private void FillRow(CFluidElement aFluidElement)
		{
			grdLoads.PushCurrentCell();
			CFluidElement cFluidElement = aFluidElement;
			grdLoads.WrapperCol = 1;
			grdLoads.WrapperValue = cFluidElement.RhoG.ValueAsString;
			grdLoads.WrapperCol = 2;
			grdLoads.WrapperValue = cFluidElement.FlowG.ValueAsString;
			grdLoads.WrapperCol = 3;
			grdLoads.WrapperValue = cFluidElement.RhoL.ValueAsString;
			grdLoads.WrapperCol = 4;
			grdLoads.WrapperValue = cFluidElement.FlowL.ValueAsString;
			grdLoads.WrapperCol = 5;
			grdLoads.WrapperValue = cFluidElement.EtaL.ValueAsString;
			grdLoads.WrapperCol = 6;
			grdLoads.WrapperValue = cFluidElement.EtaG.ValueAsString;
			grdLoads.WrapperCol = 7;
			grdLoads.WrapperValue = cFluidElement.Sigma.ValueAsString;
			cFluidElement = null;
			grdLoads.PopCurrentCell();
		}

		private void FillRowHeader()
		{
			grdLoads.PushCurrentCell();
			checked
			{
				short num = (short)grdLoads.WrapperMaxRows;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					grdLoads.WrapperRow = num2;
					grdLoads.WrapperCol = 0;
					unchecked
					{
						if (mColumnsVaporFromTray == null)
						{
							grdLoads.WrapperValue = "VT/LF " + Conversions.ToString((int)num2);
						}
						else if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("Pro2ViewMode").Value, "optViewModeVTLF", TextCompare: false) == 0)
						{
							grdLoads.WrapperValue = "VT/LF " + Conversions.ToString((int)num2);
						}
						else
						{
							grdLoads.WrapperValue = "VF/LT " + Conversions.ToString((int)num2);
						}
					}
				}
				grdLoads.PopCurrentCell();
			}
		}

		private void SetDataGridData()
		{
			Collection collection = null;
			Collection collection2 = null;
			if (mColumnsVaporToTray == null)
			{
				return;
			}
			collection = (Collection)mColumnsVaporToTray[cboColumn.Text];
			grdLoads.WrapperMaxRows = collection.Count;
			if (mColumnsVaporFromTray != null)
			{
				collection2 = (Collection)mColumnsVaporFromTray[cboColumn.Text];
			}
			FillRowHeader();
			checked
			{
				short num = (short)grdLoads.WrapperMaxRows;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					CFluidElementWrapper cFluidElementWrapper = ((Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("Pro2ViewMode").Value, "optViewModeVTLF", TextCompare: false) != 0 && collection2 != null) ? ((CFluidElementWrapper)collection2[num2]) : ((CFluidElementWrapper)collection[num2]));
					grdLoads.WrapperRow = num2;
					if (cFluidElementWrapper.IsValid)
					{
						FillRow(cFluidElementWrapper.FluidElement);
					}
					else
					{
						grdLoads.WrapperRow = num2;
						grdLoads.WrapperCol = 1;
						grdLoads.WrapperValue = cFluidElementWrapper.ReplacementString;
						int num3 = 2;
						do
						{
							grdLoads.WrapperCol = num3;
							grdLoads.WrapperValue = string.Empty;
							num3++;
						}
						while (num3 <= 7);
					}
				}
			}
		}

		private void FillGrid()
		{
			if (mTSPerColumn != null)
			{
				SetDataGridHeader();
				SetDataGridData();
				lblRemarkNumberOfTS.Text = "Number of TS";
				lblNumberOfTS.Text = Conversions.ToString(mTSPerColumn[cboColumn.Text]);
				grdLoads.CurrentCell = grdLoads.Rows[0].Cells[0];
			}
		}

		private void cboColumn_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				FillGrid();
			}
		}

		private void cmdOpenFile_Click(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text = default(string);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						text = mdlSulcolGlobals.ShowFileOpenDialog("Open Pro/II / Aspen File", OpenFileDialogFilter, 1);
						goto IL_0017;
					case 432:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0017;
								case 4:
								case 5:
									goto IL_0027;
								case 6:
									goto IL_003e;
								case 8:
									goto IL_004a;
								case 9:
									goto IL_004d;
								case 7:
								case 10:
								case 11:
									goto IL_0058;
								case 12:
									goto IL_0064;
								case 14:
								case 15:
									goto IL_007a;
								case 16:
									goto IL_0089;
								case 18:
								case 20:
									goto IL_00a2;
								case 22:
								case 23:
									goto IL_00af;
								case 17:
								case 21:
								case 24:
								case 25:
									goto end_IL_0000_2;
								case 27:
									num = 27;
									Cursor.Current = Cursors.Default;
									goto case 28;
								case 28:
									num = 28;
									if (Information.Err().Number == 2)
									{
										goto end_IL_0000_3;
									}
									goto case 30;
								case 30:
								case 31:
									num = 31;
									modErrorHandling.ErrorHandler("frmImport.cmdOpenFile_Click");
									goto case 32;
								case 32:
									num = 32;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 3:
								case 13:
								case 26:
								case 29:
								case 33:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00a2:
						num = 20;
						DoOpenAspenFile(text);
						break;
						IL_0017:
						num = 2;
						if (string.IsNullOrEmpty(text))
						{
							goto end_IL_0000_3;
						}
						goto IL_0027;
						IL_0027:
						num = 5;
						if (Operators.CompareString(Path.GetExtension(text), ".xls", TextCompare: false) == 0)
						{
							goto IL_003e;
						}
						goto IL_004a;
						IL_003e:
						num = 6;
						mImportFormat = frmImport.eImportFormat.ifAspen;
						goto IL_0058;
						IL_004a:
						num = 8;
						goto IL_004d;
						IL_004d:
						num = 9;
						mImportFormat = frmImport.eImportFormat.ifPro2;
						goto IL_0058;
						IL_0058:
						num = 11;
						if (!File.Exists(text))
						{
							goto IL_0064;
						}
						goto IL_007a;
						IL_0064:
						num = 12;
						Interaction.MsgBox("File does not exist!");
						goto end_IL_0000_3;
						IL_007a:
						num = 15;
						Cursor = Cursors.WaitCursor;
						goto IL_0089;
						IL_0089:
						num = 16;
						switch (mImportFormat)
						{
						case frmImport.eImportFormat.ifAspen:
							break;
						case frmImport.eImportFormat.ifPro2:
							goto IL_00af;
						default:
							goto end_IL_0000_2;
						}
						goto IL_00a2;
						IL_00af:
						num = 23;
						DoOpenPro2File(text);
						break;
						end_IL_0000_2:
						break;
					}
					num = 25;
					Cursor = Cursors.Arrow;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 432;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void DisposeForm()
		{
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
		}

		private void FormInit()
		{
			mHasData = false;
			ctlDrag.Visible = false;
			ctlDrag.Height = Height;
			ctlDrag.Top = 0;
			ctlDrag.Left = 0;
			ctlDrag.Width = Width;
		}

		private void frmPro2_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = eventArgs.Cancel;
			CloseReason closeReason = eventArgs.CloseReason;
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			Hide();
			cancel = (eventArgs.Cancel = true);
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			FillGrid();
		}

		private void grdLoads_MouseMove(object sender, MouseEventArgs e)
		{
			CFluidElement cFluidElement = null;
			CFluidElement cFluidElement2 = null;
			checked
			{
				Collection collection2;
				Collection collection;
				CPro2FluidElements cPro2FluidElements;
				if ((e.Button == MouseButtons.Left) & mHasData & (grdLoads.WrapperActiveRow >= 0))
				{
					cPro2FluidElements = new CPro2FluidElements();
					if (mColumnsVaporFromTray == null)
					{
						collection = (Collection)mColumnsVaporToTray[cboColumn.Text];
						if (Conversions.ToBoolean(NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow + 1], null, "IsValid", new object[0], null, null, null)))
						{
							cFluidElement = (CFluidElement)NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow + 1], null, "fluidElement", new object[0], null, null, null);
						}
						if (Conversions.ToBoolean(NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow], null, "IsValid", new object[0], null, null, null)))
						{
							cFluidElement2 = (CFluidElement)NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow], null, "fluidElement", new object[0], null, null, null);
						}
					}
					else
					{
						collection2 = (Collection)mColumnsVaporFromTray[cboColumn.Text];
						collection = (Collection)mColumnsVaporToTray[cboColumn.Text];
						if (Conversions.ToBoolean(NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow + 1], null, "IsValid", new object[0], null, null, null)))
						{
							cFluidElement = (CFluidElement)NewLateBinding.LateGet(collection[grdLoads.WrapperActiveRow + 1], null, "fluidElement", new object[0], null, null, null);
						}
						if (Conversions.ToBoolean(NewLateBinding.LateGet(collection2[grdLoads.WrapperActiveRow + 1], null, "IsValid", new object[0], null, null, null)))
						{
							cFluidElement2 = (CFluidElement)NewLateBinding.LateGet(collection2[grdLoads.WrapperActiveRow + 1], null, "fluidElement", new object[0], null, null, null);
						}
					}
					if (cFluidElement2 != null || cFluidElement != null)
					{
						cPro2FluidElements.Init(cFluidElement, cFluidElement2);
						mdlSulcolGlobals.gProject.DragDropPro2FluidClipboard = cPro2FluidElements;
						ctlDrag.Top = grdLoads.Top + e.Y;
						ctlDrag.Left = grdLoads.Left + e.X;
						ctlDrag.DoDragDrop("SultechPro2FluidElementDragDrop", DragDropEffects.Move);
					}
				}
				collection = null;
				collection2 = null;
				collection = null;
				cPro2FluidElements = null;
			}
		}

		private void optViewModeVFLT_CheckedChanged(object sender, EventArgs e)
		{
			if (optViewModeVFLT.Checked)
			{
				mdlSulcolGlobals.Properties.get_Prop("Pro2ViewMode").Value = "optViewModeVFLT";
				FillGrid();
			}
		}

		private void optViewModeVTLF_CheckedChanged(object sender, EventArgs e)
		{
			if (optViewModeVTLF.Checked)
			{
				mdlSulcolGlobals.Properties.get_Prop("Pro2ViewMode").Value = "optViewModeVTLF";
				FillGrid();
			}
		}

		private void cmdOpenFile_DragDrop(object sender, DragEventArgs e)
		{
			if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(e.Data.GetData(DataFormats.FileDrop), null, "Length", new object[0], null, null, null), 0, TextCompare: false))
			{
				if (Operators.CompareString(Path.GetExtension(Conversions.ToString(NewLateBinding.LateIndexGet(e.Data.GetData(DataFormats.FileDrop), new object[1] { 0 }, null))), ".xls", TextCompare: false) == 0)
				{
					DoOpenAspenFile(Conversions.ToString(NewLateBinding.LateIndexGet(e.Data.GetData(DataFormats.FileDrop), new object[1] { 0 }, null)));
				}
				else
				{
					DoOpenPro2File(Conversions.ToString(NewLateBinding.LateIndexGet(e.Data.GetData(DataFormats.FileDrop), new object[1] { 0 }, null)));
				}
			}
		}

		private void cmdOpenFile_DragOver(object sender, DragEventArgs e)
		{
			if (e.Data.GetData(DataFormats.FileDrop) != null && Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(e.Data.GetData(DataFormats.FileDrop), null, "Length", new object[0], null, null, null), 0, TextCompare: false))
			{
				e.Effect = DragDropEffects.Move;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}
	}
}
