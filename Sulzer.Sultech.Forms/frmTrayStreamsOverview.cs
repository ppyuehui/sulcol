using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmTrayStreamsOverview : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		[AccessedThroughProperty("cmdDelete")]
		private Button _cmdDelete;

		[AccessedThroughProperty("cmdAdd")]
		private Button _cmdAdd;

		[AccessedThroughProperty("grid")]
		private GridViewAsFlexgrid _grid;

		[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

		[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

		[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

		[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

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

		[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

		[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

		[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

		[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

		[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

		[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

		[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

		private bool mInitializing;

		private CTraySpacingController mTraySpacingController;

		private CUnitTypeModel mUnitTypeModel;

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

		public virtual Button cmdDelete
		{
			get
			{
				return _cmdDelete;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDelete_Click;
				if (_cmdDelete != null)
				{
					_cmdDelete.Click -= value2;
				}
				_cmdDelete = value;
				if (_cmdDelete != null)
				{
					_cmdDelete.Click += value2;
				}
			}
		}

		public virtual Button cmdAdd
		{
			get
			{
				return _cmdAdd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAdd_Click;
				if (_cmdAdd != null)
				{
					_cmdAdd.Click -= value2;
				}
				_cmdAdd = value;
				if (_cmdAdd != null)
				{
					_cmdAdd.Click += value2;
				}
			}
		}

		internal virtual GridViewAsFlexgrid grid
		{
			get
			{
				return _grid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				GridViewAsFlexgrid.DblClickEventHandler obj = grid_DblClick;
				if (_grid != null)
				{
					_grid.DblClick -= obj;
				}
				_grid = value;
				if (_grid != null)
				{
					_grid.DblClick += obj;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
		{
			get
			{
				return _DataGridViewTextBoxColumn1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn1 = value;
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

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
		{
			get
			{
				return _DataGridViewTextBoxColumn10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn10 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
		{
			get
			{
				return _DataGridViewTextBoxColumn11;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn11 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
		{
			get
			{
				return _DataGridViewTextBoxColumn12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn12 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
		{
			get
			{
				return _DataGridViewTextBoxColumn13;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn13 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn14
		{
			get
			{
				return _DataGridViewTextBoxColumn14;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn14 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn15
		{
			get
			{
				return _DataGridViewTextBoxColumn15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn15 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn16
		{
			get
			{
				return _DataGridViewTextBoxColumn16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn16 = value;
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			this.cmdClose = new System.Windows.Forms.Button();
			this.cmdDelete = new System.Windows.Forms.Button();
			this.cmdAdd = new System.Windows.Forms.Button();
			this.grid = new Sulzer.Sultech.Controls.GridViewAsFlexgrid();
			this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
			this.SuspendLayout();
			this.cmdClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdClose.BackColor = System.Drawing.SystemColors.Control;
			this.cmdClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdClose.Location = new System.Drawing.Point(520, 448));
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdClose.Size = new System.Drawing.Size(97, 33));
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "&Close";
			this.cmdClose.UseVisualStyleBackColor = false;
			this.cmdDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdDelete.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDelete.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdDelete.Location = new System.Drawing.Point(336, 448));
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdDelete.Size = new System.Drawing.Size(105, 33));
			this.cmdDelete.TabIndex = 2;
			this.cmdDelete.Text = "&Delete";
			this.cmdDelete.UseVisualStyleBackColor = false;
			this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdAdd.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAdd.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAdd.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAdd.Location = new System.Drawing.Point(224, 448));
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAdd.Size = new System.Drawing.Size(105, 33));
			this.cmdAdd.TabIndex = 1;
			this.cmdAdd.Text = "&Add";
			this.cmdAdd.UseVisualStyleBackColor = false;
			this.grid.AllowUserToAddRows = false;
			this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.grid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.grid.Col = 0;
			this.grid.Cols = 16;
			this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grid.ColumnHeadersVisible = false;
			this.grid.Columns.AddRange(this.DataGridViewTextBoxColumn9, this.DataGridViewTextBoxColumn10, this.DataGridViewTextBoxColumn11, this.DataGridViewTextBoxColumn12, this.DataGridViewTextBoxColumn13, this.DataGridViewTextBoxColumn14, this.DataGridViewTextBoxColumn15, this.DataGridViewTextBoxColumn16, this.DataGridViewTextBoxColumn5, this.DataGridViewTextBoxColumn6, this.DataGridViewTextBoxColumn7, this.DataGridViewTextBoxColumn8, this.DataGridViewTextBoxColumn3, this.DataGridViewTextBoxColumn4, this.DataGridViewTextBoxColumn2, this.DataGridViewTextBoxColumn1);
			point2 = (this.grid.Location = new System.Drawing.Point(0, 0));
			this.grid.MultiSelect = false;
			this.grid.Name = "grid";
			this.grid.Row = 0;
			this.grid.RowHeadersVisible = false;
			this.grid.RowHeightMin = 0;
			this.grid.Rows = 1;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.grid.RowsDefaultCellStyle = dataGridViewCellStyle;
			size2 = (this.grid.Size = new System.Drawing.Size(617, 441));
			this.grid.TabIndex = 4;
			this.grid.WordWrap = false;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle2;
			this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle3;
			this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			this.DataGridViewTextBoxColumn6.HeaderText = " ";
			this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			this.DataGridViewTextBoxColumn7.HeaderText = " ";
			this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			this.DataGridViewTextBoxColumn8.HeaderText = " ";
			this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle4;
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn4.HeaderText = " ";
			this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle5;
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn10.HeaderText = " ";
			this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
			this.DataGridViewTextBoxColumn11.HeaderText = " ";
			this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
			this.DataGridViewTextBoxColumn12.HeaderText = " ";
			this.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
			this.DataGridViewTextBoxColumn13.HeaderText = " ";
			this.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
			this.DataGridViewTextBoxColumn14.HeaderText = " ";
			this.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
			this.DataGridViewTextBoxColumn15.HeaderText = " ";
			this.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
			this.DataGridViewTextBoxColumn16.HeaderText = " ";
			this.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(618, 485));
			this.Controls.Add(this.grid);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdDelete);
			this.Controls.Add(this.cmdAdd);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(4, 30));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmTrayStreamsOverview";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Tray Nozzle Overview";
			((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
			this.ResumeLayout(false);
		}

		public frmTrayStreamsOverview()
		{
			base.FormClosing += frmTrayStreamsOverview_FormClosing;
			base.FormClosed += frmTrayStreamsOverview_FormClosed;
			base.Resize += frmTrayStreamsOverview_Resize;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			frmTrayStreamsOverview_Resize(this, new EventArgs());
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		public void Init()
		{
			mInitializing = true;
			mTraySpacingController = mdlSulcolGlobals.gProject.Column.TraySpacingController;
			FillGrid();
			mInitializing = false;
		}

		private void FillGrid()
		{
			grid.Clear();
			InitGrid();
			int num = 0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacingController.traySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					num = checked(num + 1);
					grid.Row = num;
					grid.Col = 1;
					if (cTraySpacing.Position.get_RawValue(aForceThrough: false) == 0)
					{
						grid.Text = "N/A";
					}
					else
					{
						grid.Text = Conversions.ToString((int)cTraySpacing.Position.get_RawValue(aForceThrough: false)) + "-" + Conversions.ToString(checked(cTraySpacing.Position.get_RawValue(aForceThrough: false) + 1));
					}
					grid.Col = 2;
					grid.Text = cTraySpacing.StreamTypeAsString;
					grid.Col = 3;
					grid.Text = cTraySpacing.Stream.NozzleDiameter.ValueAsString;
					grid.Col = 4;
					grid.Text = cTraySpacing.StreamInternal.InternalType.ValueAsString;
					grid.Col = 5;
					grid.Text = cTraySpacing.StreamRate.ValueAsString;
					grid.Col = 6;
					grid.Text = cTraySpacing.StreamDensity.ValueAsString;
					grid.Col = 7;
					if (cTraySpacing.StreamType == CTraySpacing.eStreamType.stFeedLiquid)
					{
						grid.Text = ((CFeedLiquid)cTraySpacing.Stream).MassPercentOfFlashToTotalVapour.ValueAsString;
					}
					else
					{
						grid.Text = "N/A";
					}
					grid.Col = 8;
					if (mTraySpacingController.GetSectionByTrayNumber(cTraySpacing.Position.get_RawValue(aForceThrough: false)) != null)
					{
						grid.Text = Conversions.ToString(mTraySpacingController.GetSectionByTrayNumber(cTraySpacing.Position.get_RawValue(aForceThrough: false)).SectionNumber);
					}
					else
					{
						grid.Text = "N/A";
					}
					grid.Col = 9;
					grid.Text = cTraySpacing.Elevation.ValueAsString;
					grid.Col = 10;
					grid.Text = cTraySpacing.traySpacing.ValueAsString;
					grid.Col = 11;
					grid.Text = Conversions.ToString(Interaction.IIf(cTraySpacing.ExistingNozzle.RawValue, cTraySpacing.ExistingNozzlePosition.ValueAsString, "No"));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		private void InitGrid()
		{
			grid.WordWrap = true;
			GridViewAsFlexgrid gridViewAsFlexgrid = grid;
			gridViewAsFlexgrid.Cols = 12;
			gridViewAsFlexgrid.Rows = checked(mTraySpacingController.traySpacings.Count + 1);
			gridViewAsFlexgrid.Row = 0;
			gridViewAsFlexgrid.set_RowHeight(0, 45);
			gridViewAsFlexgrid.set_ColWidth(0, 2);
			gridViewAsFlexgrid.Font = mdlSupport.ChangeFontstyleBold(gridViewAsFlexgrid.Font, aSetBold: true);
			gridViewAsFlexgrid.Col = 1;
			gridViewAsFlexgrid.Text = "Position";
			gridViewAsFlexgrid.set_ColWidth(1, 80);
			gridViewAsFlexgrid.Col = 2;
			gridViewAsFlexgrid.Text = "StreamType";
			gridViewAsFlexgrid.set_ColWidth(2, 100);
			gridViewAsFlexgrid.Col = 3;
			gridViewAsFlexgrid.Text = "Nozzle Diameter \r\n" + ValueFactory.CreateDiameterValue().Label;
			gridViewAsFlexgrid.set_ColWidth(3, 80);
			gridViewAsFlexgrid.Col = 4;
			gridViewAsFlexgrid.Text = "Type";
			gridViewAsFlexgrid.set_ColWidth(4, 100);
			gridViewAsFlexgrid.Col = 5;
			gridViewAsFlexgrid.Text = "Flow " + ValueFactory.CreateLoadValue().Label;
			gridViewAsFlexgrid.set_ColWidth(5, 100);
			gridViewAsFlexgrid.Col = 6;
			gridViewAsFlexgrid.Text = "Density " + ValueFactory.CreateDensityValue().Label;
			gridViewAsFlexgrid.set_ColWidth(6, 80);
			gridViewAsFlexgrid.Col = 7;
			gridViewAsFlexgrid.Text = "Flash mFoG " + ValueFactory.CreatePercentValue().Label;
			gridViewAsFlexgrid.set_ColWidth(7, 80);
			gridViewAsFlexgrid.Col = 8;
			gridViewAsFlexgrid.Text = "Section";
			gridViewAsFlexgrid.set_ColWidth(8, 80);
			gridViewAsFlexgrid.Col = 9;
			gridViewAsFlexgrid.Text = "Elevation " + ValueFactory.CreateLengthValue().Label;
			gridViewAsFlexgrid.set_ColWidth(9, 80);
			gridViewAsFlexgrid.Col = 10;
			gridViewAsFlexgrid.Text = "Req. TS " + ValueFactory.CreateLengthValue().Label;
			gridViewAsFlexgrid.set_ColWidth(10, 80);
			gridViewAsFlexgrid.Col = 11;
			gridViewAsFlexgrid.Text = "Ex.Pos. " + ValueFactory.CreateLengthValue().Label;
			gridViewAsFlexgrid.set_ColWidth(11, 80);
			gridViewAsFlexgrid.Font = mdlSupport.ChangeFontstyleBold(gridViewAsFlexgrid.Font, aSetBold: false);
			gridViewAsFlexgrid = null;
		}

		private void cmdAdd_Click(object eventSender, EventArgs eventArgs)
		{
			frmTrayStreamDefinition frmTrayStreamDefinition2 = new frmTrayStreamDefinition();
			frmTrayStreamDefinition2.ShowDialog();
			if (frmTrayStreamDefinition2.traySpacing != null)
			{
				mTraySpacingController.AddTraySpacing(frmTrayStreamDefinition2.traySpacing);
				FillGrid();
			}
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		private void cmdDelete_Click(object eventSender, EventArgs eventArgs)
		{
			checked
			{
				if (grid.Rows != 1)
				{
					short num = (short)Math.Round(mdlSupport.Max(grid.RowSel, grid.Row));
					short num2 = (short)Math.Round(mdlSupport.Min(grid.RowSel, grid.Row));
					short num3 = num2;
					for (short num4 = num; num4 >= num3; num4 = (short)unchecked(num4 + -1))
					{
						string aKey = Conversions.ToString(NewLateBinding.LateGet(mTraySpacingController.traySpacings[num4], null, "id", new object[0], null, null, null));
						mTraySpacingController.RemoveTraySpacing(aKey);
						FillGrid();
					}
				}
			}
		}

		private void frmTrayStreamsOverview_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void frmTrayStreamsOverview_Resize(object eventSender, EventArgs eventArgs)
		{
			checked
			{
				if (!mInitializing)
				{
					GridViewAsFlexgrid gridViewAsFlexgrid = grid;
					gridViewAsFlexgrid.Top = 0;
					gridViewAsFlexgrid.Left = 0;
					gridViewAsFlexgrid.Width = Width - 7;
					gridViewAsFlexgrid.Height = Height - 40 - cmdClose.Height - 4;
					gridViewAsFlexgrid = null;
				}
			}
		}

		private void frmTrayStreamsOverview_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
		}

		private void grid_DblClick(object eventSender, EventArgs eventArgs)
		{
			if (grid.RowSel != 0)
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(mTraySpacingController.traySpacings[grid.RowSel], null, "id", new object[0], null, null, null));
				frmTrayStreamDefinition frmTrayStreamDefinition2 = new frmTrayStreamDefinition(text);
				frmTrayStreamDefinition2.ShowDialog();
				if (frmTrayStreamDefinition2.traySpacing != null)
				{
					mTraySpacingController.ChangeTraySpacing(text, frmTrayStreamDefinition2.traySpacing);
					FillGrid();
				}
			}
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			FillGrid();
		}
	}
}
