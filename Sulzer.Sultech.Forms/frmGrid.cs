using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class frmGrid : Form
	{
		public delegate void ChangedEventHandler(Array aNewValues);

		public delegate void ResotreDefaultsEventHandler();

		public delegate void AddNewEventHandler();

		public delegate void RemoveEventHandler(Array aValuesToRemove);

		private IContainer components;

		[AccessedThroughProperty("cmdRemove")]
		private Button _cmdRemove;

		[AccessedThroughProperty("cmdAddNew")]
		private Button _cmdAddNew;

		[AccessedThroughProperty("cmdDefault")]
		private Button _cmdDefault;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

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

		[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

		[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

		[AccessedThroughProperty("grid")]
		private DataGridView _grid;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private string[] mColumnTitles;

		private string[] mColumnTypes;

		private short[] mIsEditable;

		private int mEditRow;

		private int mEditCol;

		private short mBooleanColumnMask;

		private bool mFireEvents;

		private bool mEditable;

		private ChangedEventHandler ChangedEvent;

		private ResotreDefaultsEventHandler ResotreDefaultsEvent;

		private AddNewEventHandler AddNewEvent;

		private RemoveEventHandler RemoveEvent;

		private bool mInitializing;

		public virtual Button cmdRemove
		{
			get
			{
				return _cmdRemove;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdRemove_Click;
				if (_cmdRemove != null)
				{
					_cmdRemove.Click -= value2;
				}
				_cmdRemove = value;
				if (_cmdRemove != null)
				{
					_cmdRemove.Click += value2;
				}
			}
		}

		public virtual Button cmdAddNew
		{
			get
			{
				return _cmdAddNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAddNew_Click;
				if (_cmdAddNew != null)
				{
					_cmdAddNew.Click -= value2;
				}
				_cmdAddNew = value;
				if (_cmdAddNew != null)
				{
					_cmdAddNew.Click += value2;
				}
			}
		}

		public virtual Button cmdDefault
		{
			get
			{
				return _cmdDefault;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdDefault_Click;
				if (_cmdDefault != null)
				{
					_cmdDefault.Click -= value2;
				}
				_cmdDefault = value;
				if (_cmdDefault != null)
				{
					_cmdDefault.Click += value2;
				}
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

		internal virtual DataGridView grid
		{
			get
			{
				return _grid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellCancelEventHandler value2 = grid_CellBeginEdit;
				DataGridViewCellEventHandler value3 = grid_CellEndEdit;
				DataGridViewAutoSizeColumnModeEventHandler value4 = grid_AutoSizeColumnModeChanged;
				if (_grid != null)
				{
					_grid.CellBeginEdit -= value2;
					_grid.CellEndEdit -= value3;
					_grid.AutoSizeColumnModeChanged -= value4;
				}
				_grid = value;
				if (_grid != null)
				{
					_grid.CellBeginEdit += value2;
					_grid.CellEndEdit += value3;
					_grid.AutoSizeColumnModeChanged += value4;
				}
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

		public event ResotreDefaultsEventHandler ResotreDefaults
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ResotreDefaultsEvent = (ResotreDefaultsEventHandler)Delegate.Combine(ResotreDefaultsEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ResotreDefaultsEvent = (ResotreDefaultsEventHandler)Delegate.Remove(ResotreDefaultsEvent, value);
			}
		}

		public event AddNewEventHandler AddNew
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				AddNewEvent = (AddNewEventHandler)Delegate.Combine(AddNewEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				AddNewEvent = (AddNewEventHandler)Delegate.Remove(AddNewEvent, value);
			}
		}

		public event RemoveEventHandler Remove
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				RemoveEvent = (RemoveEventHandler)Delegate.Combine(RemoveEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				RemoveEvent = (RemoveEventHandler)Delegate.Remove(RemoveEvent, value);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmGrid));
			this.cmdRemove = new System.Windows.Forms.Button();
			this.cmdAddNew = new System.Windows.Forms.Button();
			this.cmdDefault = new System.Windows.Forms.Button();
			this.cmdOk = new System.Windows.Forms.Button();
			this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.grid = new System.Windows.Forms.DataGridView();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
			this.SuspendLayout();
			this.cmdRemove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdRemove.BackColor = System.Drawing.SystemColors.Control;
			this.cmdRemove.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdRemove.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdRemove.Location = new System.Drawing.Point(280, 265));
			this.cmdRemove.Name = "cmdRemove";
			this.cmdRemove.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdRemove.Size = new System.Drawing.Size(49, 25));
			this.cmdRemove.TabIndex = 6;
			this.cmdRemove.Text = "Delete";
			this.cmdRemove.UseVisualStyleBackColor = false;
			this.cmdAddNew.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdAddNew.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAddNew.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAddNew.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAddNew.Location = new System.Drawing.Point(224, 265));
			this.cmdAddNew.Name = "cmdAddNew";
			this.cmdAddNew.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAddNew.Size = new System.Drawing.Size(49, 25));
			this.cmdAddNew.TabIndex = 5;
			this.cmdAddNew.Text = "&Add";
			this.cmdAddNew.UseVisualStyleBackColor = false;
			this.cmdDefault.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdDefault.BackColor = System.Drawing.SystemColors.Control;
			this.cmdDefault.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdDefault.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdDefault.Location = new System.Drawing.Point(336, 265));
			this.cmdDefault.Name = "cmdDefault";
			this.cmdDefault.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdDefault.Size = new System.Drawing.Size(49, 25));
			this.cmdDefault.TabIndex = 3;
			this.cmdDefault.Text = "&Default";
			this.cmdDefault.UseVisualStyleBackColor = false;
			this.cmdOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdOk.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(392, 265));
			this.cmdOk.Name = "cmdOk";
			this.cmdOk.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk.Size = new System.Drawing.Size(49, 25));
			this.cmdOk.TabIndex = 2;
			this.cmdOk.Text = "&OK";
			this.cmdOk.UseVisualStyleBackColor = false;
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			dataGridViewCellStyle.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle;
			this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle2;
			this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle3;
			this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle4;
			this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle5;
			this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.LightGray;
			this.DataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle6;
			this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			this.grid.AllowUserToAddRows = false;
			this.grid.AllowUserToDeleteRows = false;
			this.grid.AllowUserToResizeColumns = false;
			this.grid.AllowUserToResizeRows = false;
			this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
			this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			point2 = (this.grid.Location = new System.Drawing.Point(1, 12));
			this.grid.Name = "grid";
			this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.grid.ShowCellErrors = false;
			this.grid.ShowCellToolTips = false;
			this.grid.ShowEditingIcon = false;
			this.grid.ShowRowErrors = false;
			size2 = (this.grid.Size = new System.Drawing.Size(440, 150));
			this.grid.TabIndex = 7;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(448, 302));
			this.Controls.Add(this.grid);
			this.Controls.Add(this.cmdRemove);
			this.Controls.Add(this.cmdAddNew);
			this.Controls.Add(this.cmdDefault);
			this.Controls.Add(this.cmdOk);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(3, 22));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmGrid";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
			this.ResumeLayout(false);
		}

		public frmGrid()
		{
			base.FormClosed += frmGrid_FormClosed;
			base.FormClosing += frmGrid_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			Visible = false;
			mInitializing = false;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		public void Init(string aFormTitle, string[] aColumnTitles, string[] aColumnTypes, bool aEditable = false)
		{
			mInitializing = true;
			if (aColumnTitles.Length != aColumnTypes.Length)
			{
				throw new ArgumentException("Es müssen gleich viele Typen wie Titel vorhanden sein!");
			}
			mColumnTitles = aColumnTitles;
			mColumnTypes = aColumnTypes;
			mEditable = aEditable;
			Text = aFormTitle;
			InitGrid();
			Visible = true;
			BringToFront();
			mInitializing = false;
		}

		private void InitGrid()
		{
			mInitializing = true;
			List<DataGridViewColumn> list = new List<DataGridViewColumn>();
			checked
			{
				int num = mColumnTitles.Count() - 1;
				for (int i = 0; i <= num; i++)
				{
					string left = mColumnTypes[i];
					DataGridViewColumn dataGridViewColumn = ((Operators.CompareString(left, "Boolean", TextCompare: false) != 0) ? ((DataGridViewColumn)new DataGridViewTextBoxColumn()) : ((DataGridViewColumn)new DataGridViewCheckBoxColumn()));
					dataGridViewColumn.Name = mColumnTitles[i];
					dataGridViewColumn.HeaderText = mColumnTitles[i];
					list.Add(dataGridViewColumn);
				}
				DataGridView dataGridView = grid;
				dataGridView.Rows.Clear();
				dataGridView.Columns.Clear();
				foreach (DataGridViewColumn item in list)
				{
					dataGridView.Columns.Add(item);
				}
				UpdateColumnWidths(0);
				dataGridView = null;
				mInitializing = false;
			}
		}

		private void UpdateColumnWidths(short aRow)
		{
			SetPositionAndSize();
		}

		private void SetPositionAndSize()
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			bool flag = true;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = grid.Columns.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)enumerator.Current;
					num2 += (double)dataGridViewColumn.Width;
					num2 += 0.5;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			IEnumerator enumerator2 = default(IEnumerator);
			try
			{
				enumerator2 = ((IEnumerable)grid.Rows).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)enumerator2.Current;
					num += (double)dataGridViewRow.Height;
					num += 0.5;
				}
			}
			finally
			{
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			num += (double)grid.ColumnHeadersHeight;
			num += 1.0;
			num2 += (double)grid.RowHeadersWidth;
			num2 += 1.0;
			DataGridView dataGridView = grid;
			checked
			{
				dataGridView.Height = (int)Math.Round(num);
				dataGridView.Width = (int)Math.Round(num2);
				dataGridView = null;
				frmGrid frmGrid2 = this;
				frmGrid2.Width = grid.Width + 20;
				frmGrid2.Height = grid.Height + 55 + cmdOk.Height;
				frmGrid2 = null;
				num3 = Conversions.ToDouble(Operators.AddObject(cmdOk.Width + cmdDefault.Width + 10, Interaction.IIf(mEditable, cmdRemove.Width + cmdAddNew.Width + 10, 0)));
				if ((double)Width < num3)
				{
					Width = (int)Math.Round(num3 + 20.0);
				}
				DataGridView dataGridView2 = grid;
				dataGridView2.Left = 5;
				dataGridView2.Top = 5;
				dataGridView2 = null;
				Button button = cmdRemove;
				button.Visible = mEditable;
				button = null;
				Button button2 = cmdAddNew;
				button2.Visible = mEditable;
				button2 = null;
			}
		}

		private void cmdAddNew_Click(object eventSender, EventArgs eventArgs)
		{
			AddNewEvent?.Invoke();
		}

		private void cmdDefault_Click(object eventSender, EventArgs eventArgs)
		{
			ResotreDefaultsEvent?.Invoke();
		}

		private void cmdRemove_Click(object eventSender, EventArgs eventArgs)
		{
			OnRemove();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		public void ClearRows()
		{
		}

		public void AddRow(object aData, short aEditableMask = 0)
		{
			DataGridView dataGridView = grid;
			dataGridView.Rows.Add();
			dataGridView.ResumeLayout();
			checked
			{
				mIsEditable = (short[])Utils.CopyArray(mIsEditable, new short[dataGridView.Rows.Count + 1]);
				SetRowData((short)(dataGridView.Rows.Count - 1), RuntimeHelpers.GetObjectValue(aData), aEditableMask);
				dataGridView = null;
			}
		}

		public void BeginAddData()
		{
			SuspendLayout();
		}

		public void EndAddData()
		{
			ResumeLayout();
		}

		public void SetRowData(short aRow, object aData, short aEditableMask = 0)
		{
			mFireEvents = false;
			DataGridView dataGridView = grid;
			checked
			{
				short num = Conversions.ToShort(Interaction.IIf(Information.UBound((Array)aData) > dataGridView.Columns.Count, dataGridView.Columns.Count - 1, Information.UBound((Array)aData)));
				short num2 = num;
				for (short num3 = 0; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					switch (Versioned.TypeName(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(aData, new object[1] { num3 }, null))))
					{
					case "CValue":
						dataGridView.Rows[aRow].Cells[num3].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(aData, new object[1] { num3 }, null), null, "ValueAsString", new object[0], null, null, null));
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(aData, new object[1] { num3 }, null), null, "SI", new object[0], null, null, null), 0.0, TextCompare: false), !IsCellEditable(aRow, num3))))
						{
							dataGridView.Rows[aRow].Cells[num3].Value = string.Empty;
						}
						break;
					case "Boolean":
					case "Bool":
						dataGridView.Rows[aRow].Cells[num3].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(aData, new object[1] { num3 }, null));
						mBooleanColumnMask = (short)(mBooleanColumnMask | (long)Math.Round(Math.Pow(2.0, num3)));
						break;
					default:
						dataGridView.Rows[aRow].Cells[num3].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(aData, new object[1] { num3 }, null));
						break;
					}
				}
				mIsEditable[aRow] = aEditableMask;
				dataGridView = null;
				UpdateColumnWidths(aRow);
				mFireEvents = true;
			}
		}

		private bool IsCellEditable(int aRow, int aCol)
		{
			return (mIsEditable[aRow] & checked((long)Math.Round(Math.Pow(2.0, aCol)))) > 0;
		}

		private void OnChanged()
		{
			DataGridView dataGridView = grid;
			checked
			{
				Dictionary<string, string>[] array = new Dictionary<string, string>[dataGridView.Rows.Count - 1 + 1];
				short num = (short)(dataGridView.Rows.Count - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					array[num2] = GetRowDictionary(num2);
				}
				dataGridView = null;
				if (mFireEvents)
				{
					ChangedEvent?.Invoke(array);
				}
			}
		}

		private void OnRemove()
		{
			Dictionary<int, DataGridViewRow> dictionary = new Dictionary<int, DataGridViewRow>();
			int num = 0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = grid.SelectedCells.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)enumerator.Current;
					if (!dictionary.ContainsKey(dataGridViewCell.RowIndex))
					{
						dictionary.Add(dataGridViewCell.RowIndex, grid.Rows[dataGridViewCell.RowIndex]);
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
			checked
			{
				Dictionary<string, string>[] array = new Dictionary<string, string>[dictionary.Count - 1 + 1];
				foreach (KeyValuePair<int, DataGridViewRow> item in dictionary)
				{
					array[num] = GetRowDictionary((short)item.Key);
					num++;
				}
				if (mFireEvents)
				{
					RemoveEvent?.Invoke(array);
				}
			}
		}

		private Dictionary<string, string> GetRowDictionary(short aRow)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			DataGridView dataGridView = grid;
			checked
			{
				short num = (short)(dataGridView.Columns.Count - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					string headerText = dataGridView.Columns[num2].HeaderText;
					if (dataGridView.Rows[aRow].Cells[num2].ValueType == Type.GetType("Boolean"))
					{
						dictionary.Add(headerText, Conversions.ToString(Conversions.ToBoolean(dataGridView.Rows[aRow].Cells[num2].Value)));
					}
					else
					{
						dictionary.Add(headerText, Conversions.ToString(dataGridView.Rows[aRow].Cells[num2].Value));
					}
				}
				dataGridView = null;
				return dictionary;
			}
		}

		private void frmGrid_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
		}

		private void frmGrid_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void grid_AutoSizeColumnModeChanged(object sender, DataGridViewAutoSizeColumnModeEventArgs e)
		{
		}

		private void grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			OnChanged();
			SetPositionAndSize();
		}

		private void grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
		{
			if (!IsCellEditable(grid.CurrentRow.Index, grid.CurrentCell.ColumnIndex))
			{
				e.Cancel = true;
			}
		}
	}
}
