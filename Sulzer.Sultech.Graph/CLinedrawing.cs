using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.Graph
{
	public class CLinedrawing : IDrawableObject
	{
		private Collection mSubObjects;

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
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSubObjects.GetEnumerator();
					Color color = default(Color);
					while (enumerator.MoveNext())
					{
						IDrawableObject drawableObject = (IDrawableObject)enumerator.Current;
						object obj = Interaction.IIf(drawableObject.DrawColor == Color.Empty, value, drawableObject.DrawColor);
						drawableObject.DrawColor = ((obj != null) ? ((Color)obj) : color);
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
				PointF pointF = default(PointF);
				PointF result = default(PointF);
				result.X = -1E+08f;
				result.Y = -1E+08f;
				short count = Count;
				checked
				{
					for (short num = 1; num <= count; num = (short)unchecked(num + 1))
					{
						IDrawableObject item = GetItem(num);
						pointF = item.BottomRight;
						result.X = Conversions.ToSingle(Interaction.IIf(result.X > pointF.X, result.X, pointF.X));
						result.Y = Conversions.ToSingle(Interaction.IIf(result.Y > pointF.Y, result.Y, pointF.Y));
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
						IDrawableObject item = GetItem(num);
						PointF topLeft = item.TopLeft;
						result.X = Conversions.ToSingle(Interaction.IIf(result.X < topLeft.X, result.X, topLeft.X));
						result.Y = Conversions.ToSingle(Interaction.IIf(result.Y < topLeft.Y, result.Y, topLeft.Y));
					}
					return result;
				}
			}
		}

		public void AddObject(CPolygon aPolygon)
		{
			checked
			{
				mCount++;
				mSubObjects.Add(aPolygon, Convert.ToString(mCount));
			}
		}

		public void Clear()
		{
			mSubObjects = new Collection();
			mCount = 0;
		}

		public IDrawableObject FirstItem()
		{
			mCursor = 1;
			return GetItem(mCursor);
		}

		public IDrawableObject LastItem()
		{
			mCursor = mCount;
			return GetItem(mCursor);
		}

		public IDrawableObject NextItem()
		{
			mCursor = mCount;
			return GetItem(mCursor);
		}

		public IDrawableObject PreviousItem()
		{
			mCursor = mCount;
			return GetItem(mCursor);
		}

		public IDrawableObject GetItem(short aPos)
		{
			if ((aPos > 0) & (aPos <= mCount))
			{
				return (IDrawableObject)mSubObjects[Conversions.ToString((int)aPos)];
			}
			return null;
		}

		public CLinedrawing()
		{
			mSubObjects = new Collection();
			mDrawStyle = DashStyle.Solid;
			mDrawColor = Color.Empty;
			mLineWidth = 0;
		}

		internal void Draw(Graphics aOutputObject, double aFactor, PointF aTopLeft)
		{
			short count = Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					IDrawableObject item = GetItem(num);
					item.Draw(aOutputObject, aFactor, aTopLeft);
				}
			}
		}

		void IDrawableObject.Draw(Graphics aOutputObject, double aFactor, PointF aTopLeft)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Draw
			this.Draw(aOutputObject, aFactor, aTopLeft);
		}

		internal IDrawableObject MirrorAtX(double aAxisX)
		{
			CLinedrawing cLinedrawing = new CLinedrawing();
			cLinedrawing.DrawColor = DrawColor;
			cLinedrawing.DrawStyle = DrawStyle;
			cLinedrawing.LineWidth = LineWidth;
			short count = Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					IDrawableObject item = GetItem(num);
					CPolygon aPolygon = (CPolygon)item.MirrorAtX(aAxisX);
					cLinedrawing.AddObject(aPolygon);
				}
				return cLinedrawing;
			}
		}

		IDrawableObject IDrawableObject.MirrorAtX(double aAxisX)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MirrorAtX
			return this.MirrorAtX(aAxisX);
		}

		internal IDrawableObject MirrorAtY(double aAxisY)
		{
			CLinedrawing cLinedrawing = new CLinedrawing();
			cLinedrawing.DrawColor = DrawColor;
			cLinedrawing.DrawStyle = DrawStyle;
			cLinedrawing.LineWidth = LineWidth;
			short count = Count;
			checked
			{
				for (short num = 1; num <= count; num = (short)unchecked(num + 1))
				{
					IDrawableObject item = GetItem(num);
					CPolygon aPolygon = (CPolygon)item.MirrorAtY(aAxisY);
					cLinedrawing.AddObject(aPolygon);
				}
				return cLinedrawing;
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
