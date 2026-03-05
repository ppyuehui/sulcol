using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	public class GridViewAsFPSpread : DataGridView
	{
		private struct CellCoordinates
		{
			public int RowIndex;

			public int ColIndex;

			public bool IsColumnHeader
			{
				get
				{
					if (RowIndex != -1 || ColIndex < 0)
					{
						return false;
					}
					return true;
				}
			}

			public bool IsRowHeader
			{
				get
				{
					if (ColIndex != -1 || RowIndex < 0)
					{
						return false;
					}
					return true;
				}
			}

			public bool IsHeaderCell
			{
				get
				{
					if (RowIndex != -1 && ColIndex != -1)
					{
						return false;
					}
					return true;
				}
			}

			public bool IsTopLeftHeaderCell
			{
				get
				{
					if (RowIndex != -1 || ColIndex != -1)
					{
						return false;
					}
					return true;
				}
			}
		}

		private CellCoordinates mCoordinates;

		private DataGridViewCell mCurrentCell;

		private Stack<CellCoordinates> mSavedCoordinates;

		public int WrapperRow
		{
			get
			{
				if (CellToUse != null)
				{
					return checked(CellToUse.RowIndex + 1);
				}
				return -1;
			}
			set
			{
				mCoordinates.RowIndex = checked(value - 1);
				AssignCurrentCell();
			}
		}

		public int WrapperCol
		{
			get
			{
				if (CellToUse != null)
				{
					return checked(CellToUse.ColumnIndex + 1);
				}
				return -1;
			}
			set
			{
				mCoordinates.ColIndex = checked(value - 1);
				AssignCurrentCell();
			}
		}

		private DataGridViewCell CellToUse => (DataGridViewCell)Interaction.IIf(CurrentCell == null, mCurrentCell, CurrentCell);

		public int WrapperMaxRows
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

		public int WrapperMaxCols
		{
			get
			{
				return ColumnCount;
			}
			set
			{
				value = Math.Max(value, 0);
				while (value > ColumnCount)
				{
					Columns.Add(Name + "Textcolumn" + Conversions.ToString(ColumnCount), " ");
				}
				ColumnCount = value;
			}
		}

		public override string Text
		{
			get
			{
				if (WrapperValue != null)
				{
					return WrapperValue.ToString();
				}
				return string.Empty;
			}
			set
			{
				if (CellToUse != null)
				{
					if (CellToUse is DataGridViewCheckBoxCell)
					{
						WrapperValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(value, "0", TextCompare: false) == 0, false, true));
					}
					else
					{
						WrapperValue = value;
					}
				}
			}
		}

		public object WrapperValue
		{
			get
			{
				if (CellToUse != null)
				{
					return CellToUse.Value;
				}
				return null;
			}
			set
			{
				if (CellToUse != null)
				{
					CellToUse.Value = RuntimeHelpers.GetObjectValue(value);
				}
			}
		}

		public Color WrapperCellBackColor
		{
			get
			{
				if (CellToUse != null)
				{
					return CellToUse.Style.BackColor;
				}
				return Color.Empty;
			}
			set
			{
				if (CellToUse != null)
				{
					CellToUse.Style.BackColor = value;
				}
			}
		}

		public Color WrapperCellForeColor
		{
			get
			{
				if (CellToUse != null)
				{
					return CellToUse.Style.ForeColor;
				}
				return Color.Empty;
			}
			set
			{
				if (CellToUse != null)
				{
					CellToUse.Style.ForeColor = value;
				}
			}
		}

		public int WrapperActiveRow
		{
			get
			{
				if (CurrentRow != null)
				{
					return CurrentRow.Index;
				}
				return 0;
			}
		}

		public bool WrapperRowHidden
		{
			get
			{
				if (CurrentRow != null)
				{
					return !CurrentRow.Visible;
				}
				if (mCoordinates.RowIndex == -1)
				{
					return ColumnHeadersVisible;
				}
				return true;
			}
			set
			{
				if (mCoordinates.RowIndex >= 0 && mCoordinates.RowIndex < RowCount)
				{
					Rows[mCoordinates.RowIndex].Visible = !value;
				}
				else if (mCoordinates.RowIndex == -1)
				{
					ColumnHeadersVisible = !value;
				}
			}
		}

		public bool WrapperColHidden
		{
			set
			{
				if (mCoordinates.ColIndex >= 0 && mCoordinates.ColIndex < ColumnCount)
				{
					Columns[mCoordinates.ColIndex].Visible = !value;
				}
				else if (mCoordinates.ColIndex == -1)
				{
					RowHeadersVisible = !value;
				}
			}
		}

		public int WrapperTypeHAlign
		{
			set
			{
				if (CellToUse != null)
				{
					switch (value)
					{
					case 0:
						CellToUse.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
						break;
					case 1:
						CellToUse.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
						break;
					case 2:
						CellToUse.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
						break;
					}
				}
			}
		}

		private void AssignCurrentCell()
		{
			if (mCoordinates.IsTopLeftHeaderCell)
			{
				mCurrentCell = TopLeftHeaderCell;
				CurrentCell = null;
				return;
			}
			if (checked(mCoordinates.RowIndex < -1 || mCoordinates.RowIndex > RowCount - 1 || mCoordinates.ColIndex < -1 || mCoordinates.ColIndex > ColumnCount - 1))
			{
				mCurrentCell = null;
				CurrentCell = null;
				return;
			}
			if (mCoordinates.IsColumnHeader)
			{
				mCurrentCell = Columns[mCoordinates.ColIndex].HeaderCell;
				CurrentCell = null;
				return;
			}
			if (mCoordinates.IsRowHeader)
			{
				mCurrentCell = Rows[mCoordinates.RowIndex].HeaderCell;
				CurrentCell = null;
				return;
			}
			mCurrentCell = this[mCoordinates.ColIndex, mCoordinates.RowIndex];
			if (mCurrentCell.Visible)
			{
				try
				{
					CurrentCell = mCurrentCell;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					CurrentCell = null;
					ProjectData.ClearProjectError();
					return;
				}
			}
			CurrentCell = null;
		}

		public void WrapperFontBold(bool bold)
		{
			if (CellToUse != null)
			{
				CellToUse.Style.Font = mdlSupport.ChangeFontstyleBold(DefaultCellStyle.Font, bold);
			}
		}

		public void WrapperGetCellFromScreenCoord(ref int outColumnIndex, ref int outRowIndex, int aX, int aY)
		{
			HitTestInfo hitTestInfo = HitTest(aX, aY);
			outColumnIndex = checked(hitTestInfo.ColumnIndex + 1);
			outRowIndex = hitTestInfo.RowIndex;
		}

		public void WrapperClear()
		{
			int rowCount = RowCount;
			RowCount = 1;
			RowCount = rowCount;
		}

		private void GridViewAsFPSpread_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			if (DesignMode || e.ColumnIndex != -1 || e.RowIndex <= -1 || e.Value == null)
			{
				return;
			}
			e.PaintBackground(e.CellBounds, cellsPaintSelectionBackground: true);
			using SolidBrush brush = new SolidBrush(e.CellStyle.ForeColor);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString(e.Value.ToString(), e.CellStyle.Font, brush, e.CellBounds, stringFormat);
			e.Handled = true;
		}

		public void PushCurrentCell()
		{
			mSavedCoordinates.Push(mCoordinates);
		}

		public void PopCurrentCell()
		{
			if (mSavedCoordinates.Count > 0)
			{
				CellCoordinates cellCoordinates = mSavedCoordinates.Pop();
				WrapperCol = cellCoordinates.ColIndex;
				WrapperRow = cellCoordinates.RowIndex;
			}
		}

		public GridViewAsFPSpread()
		{
			base.Disposed += GridViewAsFPSpread_Disposed;
			base.CellPainting += GridViewAsFPSpread_CellPainting;
			mCoordinates = default(CellCoordinates);
			mSavedCoordinates = new Stack<CellCoordinates>();
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			Padding padding2 = (RowsDefaultCellStyle.Padding = new Padding(0));
		}

		private void GridViewAsFPSpread_Disposed(object sender, EventArgs e)
		{
		}
	}
}
