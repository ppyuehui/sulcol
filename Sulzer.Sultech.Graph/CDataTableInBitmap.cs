using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Forms;

namespace Sulzer.Sultech.Graph
{
	public class CDataTableInBitmap
	{
		private const double SPACE_BETWEEN_ROWS = 3.7800000000000002;

		private Collection mDataTableInBitmapValueRows;

		private double mStartXPosition;

		private double mStartYPosition;

		public double StartXPosition
		{
			get
			{
				return mStartXPosition;
			}
			set
			{
				mStartXPosition = value;
			}
		}

		public double StartYPosition => mStartYPosition;

		public Collection DataTableInBitmapValueRows => mDataTableInBitmapValueRows;

		private void ClassInitialize()
		{
			mDataTableInBitmapValueRows = new Collection();
			mStartXPosition = -1.0;
			mStartYPosition = -1.0;
		}

		public CDataTableInBitmap()
		{
			ClassInitialize();
		}

		protected override void Finalize()
		{
			mDataTableInBitmapValueRows = null;
			base.Finalize();
		}

		public void SetYPosition(double aFontsize, Bitmap aImage)
		{
			mStartYPosition = GetFirstYPosition(aImage.Height, aFontsize);
		}

		public void AddValuesToBitmap(Graphics aGraphics)
		{
			aGraphics.SmoothingMode = SmoothingMode.AntiAlias;
			if ((mStartXPosition == -1.0) | (mStartYPosition == -1.0))
			{
				Interaction.MsgBox("Please set the Start-X and Start-Y Position");
				return;
			}
			short num = 0;
			IEnumerator enumerator = default(IEnumerator);
			CDataTableInBitmapValueRow cDataTableInBitmapValueRow;
			try
			{
				enumerator = mDataTableInBitmapValueRows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cDataTableInBitmapValueRow = (CDataTableInBitmapValueRow)enumerator.Current;
					cDataTableInBitmapValueRow.AddRowToBitmap(aGraphics, mStartXPosition, mStartYPosition, num, 3.78f);
					num = checked((short)(num + 1));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cDataTableInBitmapValueRow = null;
		}

		public void AddEmptyRow()
		{
			CDataTableInBitmapValueRow item = new CDataTableInBitmapValueRow(0f, 0f);
			mDataTableInBitmapValueRows.Add(item);
		}

		private double GetTextHeight(PictureBox aPicutreBox)
		{
			return aPicutreBox.CreateGraphics().MeasureString("[gyM°", FormAccess.FormMain().Font).Height;
		}

		private double GetFirstYPosition(double aImageHeight, double aTextHeight)
		{
			checked
			{
				short num = (short)mDataTableInBitmapValueRows.Count;
				return (aImageHeight - (double)num * aTextHeight - (double)(num - 1) * 3.7800000000000002) / 2.0;
			}
		}
	}
}
