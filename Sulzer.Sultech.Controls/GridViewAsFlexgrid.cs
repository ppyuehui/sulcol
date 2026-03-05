using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	public class GridViewAsFlexgrid : DataGridView
	{
		public delegate void DblClickEventHandler(object eventSender, EventArgs eventArgs);

		private int mLastSetRow;

		private int mLastSetColumn;

		private int mRowHeightMin;

		private DblClickEventHandler DblClickEvent;

		public int Row
		{
			get
			{
				if (CurrentRow != null)
				{
					return CurrentRow.Index;
				}
				return -1;
			}
			set
			{
				mLastSetRow = value;
				if ((value < 0) | (value >= RowCount))
				{
					CurrentCell = null;
				}
				else if (CurrentCell == null)
				{
					if (mLastSetColumn >= 0 && mLastSetColumn < ColumnCount)
					{
						CurrentCell = this[mLastSetColumn, value];
					}
				}
				else
				{
					CurrentCell = this[CurrentCell.ColumnIndex, value];
				}
			}
		}

		public int Col
		{
			get
			{
				if (CurrentCell != null)
				{
					return CurrentCell.ColumnIndex;
				}
				return -1;
			}
			set
			{
				mLastSetColumn = value;
				if ((value < 0) | (value >= ColumnCount))
				{
					CurrentCell = null;
				}
				else if (CurrentCell == null)
				{
					if (mLastSetRow >= 0 && mLastSetRow < RowCount)
					{
						CurrentCell = this[value, mLastSetRow];
					}
				}
				else
				{
					CurrentCell = this[value, CurrentCell.RowIndex];
				}
			}
		}

		public new int Rows
		{
			get
			{
				return RowCount;
			}
			set
			{
				value = Math.Max(value, 0);
				RowCount = value;
			}
		}

		public int Cols
		{
			get
			{
				return base.ColumnCount;
			}
			set
			{
				value = Math.Max(value, 0);
				while (value > ColumnCount)
				{
					Columns.Add(Name + "Textcolumn" + Conversions.ToString(ColumnCount), " ");
				}
				base.ColumnCount = value;
			}
		}

		public override string Text
		{
			get
			{
				if (CurrentCell != null && CurrentCell.Value != null)
				{
					return CurrentCell.Value.ToString();
				}
				return string.Empty;
			}
			set
			{
				if (CurrentCell != null)
				{
					CurrentCell.Value = value;
				}
			}
		}

		public int RowSel
		{
			get
			{
				if (CurrentRow != null)
				{
					return CurrentRow.Index;
				}
				return -1;
			}
		}

		public int RowHeightMin
		{
			get
			{
				return mRowHeightMin;
			}
			set
			{
				value = value;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = ((IEnumerable)base.Rows).GetEnumerator();
					while (enumerator.MoveNext())
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)enumerator.Current;
						if (dataGridViewRow.Height < value)
						{
							dataGridViewRow.Height = value;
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
				mRowHeightMin = value;
			}
		}

		public bool WordWrap
		{
			get
			{
				return RowsDefaultCellStyle.WrapMode == DataGridViewTriState.True;
			}
			set
			{
				if (value)
				{
					RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
				else
				{
					RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
				}
			}
		}

		public event DblClickEventHandler DblClick
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				DblClickEvent = (DblClickEventHandler)Delegate.Combine(DblClickEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				DblClickEvent = (DblClickEventHandler)Delegate.Remove(DblClickEvent, value);
			}
		}

		public GridViewAsFlexgrid()
		{
			base.Disposed += GridViewAsFlexgrid_Disposed;
			base.DoubleClick += GridViewAsFlexgrid_DoubleClick;
			RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
			RowsDefaultCellStyle.NullValue = string.Empty;
			AllowUserToAddRows = false;
			RowCount = 1;
			ColumnCount = 1;
			MultiSelect = false;
			RowHeadersVisible = false;
			ColumnHeadersVisible = false;
			base.Rows[0].DefaultCellStyle.BackColor = Color.LightGray;
			base.Rows[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
			Columns[0].DefaultCellStyle.BackColor = Color.LightGray;
		}

		public void set_RowHeight(int index, int value)
		{
			base.Rows[index].Height = Math.Max(mRowHeightMin, value);
		}

		public void set_ColWidth(int index, int value)
		{
			Columns[index].Width = value;
		}

		public int get_ColWidth(int index)
		{
			return Columns[index].Width;
		}

		public void FontBold(bool bold)
		{
			CurrentCell.Style.Font = mdlSupport.ChangeFontstyleBold(CurrentCell.Style.Font, bold);
		}

		public void Clear()
		{
			int rowCount = RowCount;
			RowCount = 1;
			RowCount = rowCount;
		}

		private void GridViewAsFlexgrid_Disposed(object sender, EventArgs e)
		{
		}

		private void GridViewAsFlexgrid_DoubleClick(object sender, EventArgs e)
		{
			DblClickEvent?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}

		private void InitializeComponent()
		{
			((System.ComponentModel.ISupportInitialize)this).BeginInit();
			this.SuspendLayout();
			this.AllowUserToAddRows = false;
			this.AllowUserToDeleteRows = false;
			this.AllowUserToResizeColumns = false;
			this.AllowUserToResizeRows = false;
			this.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.MultiSelect = false;
			this.ReadOnly = true;
			this.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.ShowCellToolTips = false;
			((System.ComponentModel.ISupportInitialize)this).EndInit();
			this.ResumeLayout(false);
		}
	}
}
