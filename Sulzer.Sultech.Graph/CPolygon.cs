using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.Graph
{
	public class CPolygon : IDrawableObject
	{
		private Collection mPoints;

		private short mCount;

		private short mCursor;

		private DashStyle mDrawStyle;

		private Color mDrawColor;

		private short mLineWidth;

		public DashStyle DrawStyle
		{
			get
			{
				return mDrawStyle;
			}
			set
			{
				mDrawStyle = value;
			}
		}

		public Color DrawColor
		{
			get
			{
				return mDrawColor;
			}
			set
			{
				mDrawColor = value;
			}
		}

		public short LineWidth
		{
			get
			{
				return mLineWidth;
			}
			set
			{
				mLineWidth = value;
			}
		}

		public short Count => mCount;

		internal PointF BottomRight
		{
			get
			{
				PointF result = default(PointF);
				result.X = -1E+08f;
				result.Y = -1E+08f;
				short count = Count;
				checked
				{
					for (short num = 1; num <= count; num = (short)unchecked(num + 1))
					{
						PointF item = GetItem(num);
						result.X = Conversions.ToSingle(Interaction.IIf(result.X > item.X, result.X, item.X));
						result.Y = Conversions.ToSingle(Interaction.IIf(result.Y > item.Y, result.Y, item.Y));
					}
					return result;
				}
			}
		}

		internal PointF TopLeft
		{
			get
			{
				PointF result = default(PointF);
				result.X = 1E+08f;
				result.Y = 1E+08f;
				short count = Count;
				checked
				{
					for (short num = 1; num <= count; num = (short)unchecked(num + 1))
					{
						PointF item = GetItem(num);
						result.X = Conversions.ToSingle(Interaction.IIf(result.X < item.X, result.X, item.X));
						result.Y = Conversions.ToSingle(Interaction.IIf(result.Y < item.Y, result.Y, item.Y));
					}
					return result;
				}
			}
		}

		public void AddPoint(PointF aPoint)
		{
			checked
			{
				mCount++;
				mPoints.Add(aPoint, Convert.ToString(mCount));
			}
		}

		public void AddByCoordinates(double aX, double aY)
		{
			PointF aPoint = default(PointF);
			aPoint.X = (float)aX;
			aPoint.Y = (float)aY;
			AddPoint(aPoint);
		}

		public void Clear()
		{
			mPoints = new Collection();
			mCount = 0;
		}

		public PointF FirstItem()
		{
			mCursor = 1;
			return GetItem(mCursor);
		}

		public PointF LastItem()
		{
			mCursor = mCount;
			return GetItem(mCursor);
		}

		public PointF NextItem()
		{
			mCursor = Conversions.ToShort(checked(Interaction.IIf(mCount + 1 >= mCursor, mCursor + 1, mCount + 1)));
			return GetItem(mCursor);
		}

		public PointF PreviousItem()
		{
			mCursor = Conversions.ToShort(Interaction.IIf(mCount >= 0, checked(mCursor - 1), 0));
			return GetItem(mCursor);
		}

		public PointF GetItem(short aPos)
		{
			if ((aPos > 0) & (aPos <= mCount))
			{
				object obj = mPoints[Conversions.ToString((int)aPos)];
				PointF pointF = default(PointF);
				return (obj != null) ? ((PointF)obj) : pointF;
			}
			return PointF.Empty;
		}

		internal CPolygon()
		{
			mPoints = new Collection();
			mDrawStyle = DashStyle.Solid;
			mDrawColor = Color.Empty;
			mLineWidth = 0;
		}

		internal CPolygon(Color aColor)
		{
			mPoints = new Collection();
			mDrawStyle = DashStyle.Solid;
			mDrawColor = aColor;
			mLineWidth = 0;
		}

		internal void Draw(Graphics aOutputObject, double aFactor, PointF aTopLeft)
		{
			object obj = Interaction.IIf(DrawColor == Color.Empty, Color.Black, DrawColor);
			Color color = default(Color);
			Color color2 = ((obj != null) ? ((Color)obj) : color);
			Pen pen = new Pen(color2, Conversions.ToSingle(Interaction.IIf(LineWidth > 0, LineWidth, 1)));
			pen.DashStyle = DrawStyle;
			PointF pointF = FirstItem();
			PointF pointF2 = NextItem();
			while (pointF2 != PointF.Empty)
			{
				aOutputObject.DrawLine(pen, (float)((double)aTopLeft.X + aFactor * (double)pointF.X), (float)((double)aTopLeft.Y + aFactor * (double)pointF.Y), (float)((double)aTopLeft.X + aFactor * (double)pointF2.X), (float)((double)aTopLeft.Y + aFactor * (double)pointF2.Y));
				pointF = pointF2;
				pointF2 = NextItem();
			}
		}

		void IDrawableObject.Draw(Graphics aOutputObject, double aFactor, PointF aTopLeft)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Draw
			this.Draw(aOutputObject, aFactor, aTopLeft);
		}

		internal IDrawableObject MirrorAtX(double aAxisX)
		{
			CPolygon cPolygon = new CPolygon();
			cPolygon.DrawColor = DrawColor;
			cPolygon.DrawStyle = DrawStyle;
			cPolygon.LineWidth = LineWidth;
			short count = Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					PointF item = GetItem(num);
					PointF aPoint = new PointF((float)(2.0 * aAxisX - (double)item.X), item.Y);
					cPolygon.AddPoint(aPoint);
				}
				return cPolygon;
			}
		}

		IDrawableObject IDrawableObject.MirrorAtX(double aAxisX)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MirrorAtX
			return this.MirrorAtX(aAxisX);
		}

		internal IDrawableObject MirrorAtY(double aAxisY)
		{
			CPolygon cPolygon = new CPolygon();
			cPolygon.DrawColor = DrawColor;
			cPolygon.DrawStyle = DrawStyle;
			cPolygon.LineWidth = LineWidth;
			short count = Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					PointF item = GetItem(num);
					PointF aPoint = new PointF(item.X, (float)(2.0 * aAxisY - (double)item.Y));
					cPolygon.AddPoint(aPoint);
				}
				return cPolygon;
			}
		}

		IDrawableObject IDrawableObject.MirrorAtY(double aAxisY)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MirrorAtY
			return this.MirrorAtY(aAxisY);
		}

		internal void PrintAtCenter(Graphics aOutObject, string aString, double aFactor, PointF aTopLeft, Font aFont)
		{
			PointF pointF = default(PointF);
			Brush brush = new SolidBrush(mDrawColor);
			pointF.X = (TopLeft.X + BottomRight.X) / 2f;
			pointF.Y = (TopLeft.Y + BottomRight.Y) / 2f;
			SizeF sizeF = aOutObject.MeasureString(aString, aFont);
			aOutObject.DrawString(aString, aFont, brush, (float)((double)aTopLeft.X + aFactor * (double)pointF.X - (double)(sizeF.Width / 2f)), (float)((double)aTopLeft.Y + aFactor * (double)pointF.Y - (double)(sizeF.Height / 2f)));
		}

		void IDrawableObject.PrintAtCenter(Graphics aOutObject, string aString, double aFactor, PointF aTopLeft, Font aFont)
		{
			//ILSpy generated this explicit interface implementation from .override directive in PrintAtCenter
			this.PrintAtCenter(aOutObject, aString, aFactor, aTopLeft, aFont);
		}
	}
}
