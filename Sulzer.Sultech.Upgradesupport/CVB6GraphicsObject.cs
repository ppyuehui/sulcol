using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.Upgradesupport
{
	internal class CVB6GraphicsObject : IDisposable
	{
		private enum ObjType
		{
			otControl,
			otImage,
			otGraphics
		}

		private ObjType mTypeOfObject;

		private Control mControl;

		private Image mImage;

		private SizeF mSize;

		private Point mLocation;

		private Graphics mGraphics;

		private bool mGraphicsCreatedInternally;

		private IScaler mScaler;

		private float mCurrentX;

		private float mCurrentY;

		private Color mForeColor;

		private Color mBackColor;

		private DashStyle mDrawStyle;

		private FillStyleConstant mFillStyle;

		private float mLineWidth;

		private string mFontName;

		private float mFontsize;

		private FontStyle mFontStyle;

		private Color mDebugColor;

		private const short DOT_LENGTH = 3;

		private const short DASH_LENGTH = 13;

		private const short SPACE_LENGTH = 5;

		private bool disposedValue;

		public Color ForeColor
		{
			get
			{
				return mForeColor;
			}
			set
			{
				mForeColor = value;
			}
		}

		public Color BackColor
		{
			get
			{
				return mBackColor;
			}
			set
			{
				mBackColor = value;
			}
		}

		public float CurrentX
		{
			get
			{
				return mScaler.UndoXPointScaling(mCurrentX);
			}
			set
			{
				mCurrentX = mScaler.ScaleXCoordinate(value);
			}
		}

		public float CurrentY
		{
			get
			{
				return mScaler.UndoYPointScaling(mCurrentY);
			}
			set
			{
				mCurrentY = mScaler.ScaleYCoordinate(value);
			}
		}

		protected Font CurrentFont => new Font(mFontName, mFontsize, mFontStyle);

		protected Pen CurrentPen
		{
			get
			{
				Color color = ((!(mDebugColor == Color.Empty)) ? mDebugColor : ForeColor);
				Pen pen = new Pen(color, mLineWidth);
				pen.DashStyle = mDrawStyle;
				return pen;
			}
		}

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

		public FillStyleConstant FillStyle
		{
			get
			{
				return mFillStyle;
			}
			set
			{
				mFillStyle = value;
			}
		}

		public bool FontBold
		{
			get
			{
				return (mFontStyle & FontStyle.Bold) > FontStyle.Regular;
			}
			set
			{
				if (value)
				{
					mFontStyle |= FontStyle.Bold;
				}
				else
				{
					mFontStyle &= ~FontStyle.Bold;
				}
			}
		}

		public float FontSize
		{
			get
			{
				return mFontsize;
			}
			set
			{
				mFontsize = value;
			}
		}

		public string FontName
		{
			get
			{
				return mFontName;
			}
			set
			{
				mFontName = value;
			}
		}

		public float DrawWidth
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

		public int Height => checked((int)Math.Round(mSize.Height));

		public int Width => checked((int)Math.Round(mSize.Width));

		public CVB6GraphicsObject(Control aControl, IScaler aScaler)
		{
			mDebugColor = Color.Empty;
			disposedValue = false;
			if (aControl == null)
			{
				throw new ArgumentNullException("A VB6-Graphics-Object needs a underlying Object (Control), but 'Nothing' was passed as Parameter.");
			}
			mTypeOfObject = ObjType.otControl;
			mControl = aControl;
			mSize = mControl.Size;
			mScaler = aScaler;
			mScaler.PhysicalSize = mSize;
			mLocation = mControl.Location;
			mGraphics = mControl.CreateGraphics();
			mGraphicsCreatedInternally = true;
			SetDefaults();
		}

		public CVB6GraphicsObject(Image aImage, IScaler aScaler)
		{
			mDebugColor = Color.Empty;
			disposedValue = false;
			if (aImage == null)
			{
				throw new ArgumentNullException("A VB6-Graphics-Object needs a underlying Object (Image), but 'Nothing' was passed as Parameter.");
			}
			mTypeOfObject = ObjType.otImage;
			mImage = aImage;
			mSize = mImage.Size;
			mScaler = aScaler;
			mScaler.PhysicalSize = mSize;
			ref Point reference = ref mLocation;
			reference = new Point(0, 0);
			mGraphics = Graphics.FromImage(aImage);
			mGraphicsCreatedInternally = true;
			SetDefaults();
		}

		public CVB6GraphicsObject(Graphics aGraphics, IScaler aScaler)
		{
			mDebugColor = Color.Empty;
			disposedValue = false;
			if (aGraphics == null)
			{
				throw new ArgumentNullException("A VB6-Graphics-Object needs a underlying Object (Graphics), but 'Nothing' was passed as Parameter.");
			}
			mTypeOfObject = ObjType.otGraphics;
			mGraphics = aGraphics;
			mGraphicsCreatedInternally = false;
			ref SizeF reference = ref mSize;
			reference = new SizeF(mGraphics.VisibleClipBounds.Width, mGraphics.VisibleClipBounds.Height);
			mScaler = aScaler;
			mScaler.PhysicalSize = mSize;
			ref Point reference2 = ref mLocation;
			reference2 = new Point(0, 0);
			SetDefaults();
		}

		private void SetDefaults()
		{
			mCurrentX = 0f;
			mCurrentY = 0f;
			mForeColor = Color.Black;
			mBackColor = SystemColors.Window;
			if (mTypeOfObject == ObjType.otControl)
			{
				mFontName = mControl.Font.Name;
				mFontsize = mControl.Font.Size;
				mFontStyle = mControl.Font.Style;
			}
			else
			{
				mFontName = "Arial";
				mFontsize = 9f;
				mFontStyle = FontStyle.Regular;
			}
			mLineWidth = 1f;
			mDrawStyle = DashStyle.Solid;
			mFillStyle = FillStyleConstant.vbFSSolid;
		}

		[Conditional("DEBUG")]
		private void PrintCurrentCoordinates(string aRoutine)
		{
		}

		[Conditional("DEBUG")]
		public void SetDebugColor(Color aColor)
		{
			mDebugColor = aColor;
		}

		[Conditional("DEBUG")]
		public void ClearDebugColor()
		{
			mDebugColor = Color.Empty;
		}

		public void PaintPicture(Image aImage, float aLeft, float aTop, float aWidth, float aHeight)
		{
			IScaler scaler = mScaler;
			PointF aPoint = new PointF(aLeft, aTop);
			PointF location = scaler.ScalePoint(aPoint);
			IScaler scaler2 = mScaler;
			SizeF aSize = new SizeF(aWidth, aHeight);
			SizeF size = scaler2.ScaleSize(aSize, aConserveSign: false);
			Graphics graphics = mGraphics;
			RectangleF rect = new RectangleF(location, size);
			graphics.DrawImage(aImage, rect);
		}

		public void LineDashed(float aX1, float aY1, float aX2, float aY2, Color aColor, bool aPt1RelativeToCurrentLoc = false, bool aPt2RelativeToPt1 = false)
		{
			if (aPt1RelativeToCurrentLoc)
			{
				aX1 = mScaler.ScaleLengthX(aX1, aConserveSign: true) + mCurrentX;
				aY1 = mScaler.ScaleLengthY(aY1, aConserveSign: true) + mCurrentY;
			}
			else
			{
				aX1 = mScaler.ScaleXCoordinate(aX1);
				aY1 = mScaler.ScaleYCoordinate(aY1);
			}
			if (aPt2RelativeToPt1)
			{
				aX2 = mScaler.ScaleLengthX(aX2, aConserveSign: true) + aX1;
				aY2 = mScaler.ScaleLengthY(aY2, aConserveSign: true) + aY1;
			}
			else
			{
				aX2 = mScaler.ScaleXCoordinate(aX2);
				aY2 = mScaler.ScaleYCoordinate(aY2);
			}
			Pen pen = (Pen)CurrentPen.Clone();
			pen.DashPattern = new float[4] { 3f, 5f, 13f, 5f };
			if (aColor != Color.Empty)
			{
				pen.Color = aColor;
			}
			mGraphics.DrawLine(pen, aX1, aY1, aX2, aY2);
			mCurrentX = aX2;
			mCurrentY = aY2;
		}

		public void Line(float aX1, float aY1, float aX2, float aY2, Color aColor, bool aPt1RelativeToCurrentLoc = false, bool aPt2RelativeToPt1 = false, bool aBox = false)
		{
			if (aPt1RelativeToCurrentLoc)
			{
				aX1 = mScaler.ScaleLengthX(aX1, aConserveSign: true) + mCurrentX;
				aY1 = mScaler.ScaleLengthY(aY1, aConserveSign: true) + mCurrentY;
			}
			else
			{
				aX1 = mScaler.ScaleXCoordinate(aX1);
				aY1 = mScaler.ScaleYCoordinate(aY1);
			}
			if (aPt2RelativeToPt1)
			{
				aX2 = mScaler.ScaleLengthX(aX2, aConserveSign: true) + aX1;
				aY2 = mScaler.ScaleLengthY(aY2, aConserveSign: true) + aY1;
			}
			else
			{
				aX2 = mScaler.ScaleXCoordinate(aX2);
				aY2 = mScaler.ScaleYCoordinate(aY2);
			}
			Pen currentPen = CurrentPen;
			if (aColor != Color.Empty)
			{
				currentPen.Color = aColor;
			}
			if (aBox)
			{
				mGraphics.DrawLine(currentPen, aX1, aY1, aX1, aY2);
				mGraphics.DrawLine(currentPen, aX1, aY1, aX2, aY1);
				mGraphics.DrawLine(currentPen, aX1, aY2, aX2, aY2);
				mGraphics.DrawLine(currentPen, aX2, aY1, aX2, aY2);
			}
			else
			{
				mGraphics.DrawLine(currentPen, aX1, aY1, aX2, aY2);
			}
			mCurrentX = aX2;
			mCurrentY = aY2;
		}

		public void Line(float aX1, float aY1, float aX2, float aY2, bool aPt1RelativeToCurrentLoc = false, bool aPt2RelativeToPt1 = false, bool aBox = false)
		{
			Line(aX1, aY1, aX2, aY2, Color.Empty, aPt1RelativeToCurrentLoc, aPt2RelativeToPt1, aBox);
		}

		public void PSet(float aX, float aY, Color aColor)
		{
			aX = mScaler.ScaleXCoordinate(aX);
			aY = mScaler.ScaleYCoordinate(aY);
			Pen currentPen = CurrentPen;
			if (aColor != Color.Empty)
			{
				currentPen.Color = aColor;
			}
			mGraphics.DrawLine(currentPen, aX, aY, aX, aY);
			mCurrentX = aX;
			mCurrentY = aY;
		}

		public void PSet(float aX, float aY)
		{
			PSet(aX, aY, Color.Empty);
		}

		public Color Point(float aX, float aY)
		{
			aX = mScaler.ScaleXCoordinate(aX);
			aY = mScaler.ScaleYCoordinate(aY);
			Bitmap bitmap = new Bitmap(1, 1);
			if (mTypeOfObject == ObjType.otControl)
			{
				Control control = mControl;
				Point p = checked(new Point((int)Math.Round(aX), (int)Math.Round(aY)));
				Point upperLeftSource = control.PointToScreen(p);
				Graphics graphics = mGraphics;
				p = new Point(0, 0);
				graphics.CopyFromScreen(upperLeftSource, p, bitmap.Size);
				return bitmap.GetPixel(0, 0);
			}
			throw new ApplicationException("Point Function not supported for ObjectType");
		}

		public void Circle(float aX, float aY, float aRadius, bool aCenterIsRelativeToCurrentLoc = false, float aStartAngleInRad = 0f, float aEndAngleInRad = (float)Math.PI * 2f, float aAspect = 1f)
		{
			Circle(aX, aY, aRadius, Color.Empty, aCenterIsRelativeToCurrentLoc, aStartAngleInRad, aEndAngleInRad, aAspect);
		}

		public void Circle(float aX, float aY, float aRadius, Color aColor, bool aCenterIsRelativeToCurrentLoc = false, float aStartAngleInRad = 0f, float aEndAngleInRad = (float)Math.PI * 2f, float aAspect = 1f)
		{
			if (aCenterIsRelativeToCurrentLoc)
			{
				aX = mScaler.ScaleLengthX(aX, aConserveSign: true);
				aY = mScaler.ScaleLengthY(aY, aConserveSign: true);
			}
			else
			{
				aX = mScaler.ScaleXCoordinate(aX);
				aY = mScaler.ScaleYCoordinate(aY);
			}
			aRadius = mScaler.ScaleLengthX(aRadius, aConserveSign: false);
			aAspect = mScaler.GetScaledAspect(aAspect);
			Pen currentPen = CurrentPen;
			if (aColor != Color.Empty)
			{
				currentPen.Color = aColor;
			}
			if (aCenterIsRelativeToCurrentLoc)
			{
				aX += mCurrentX;
				aY += mCurrentY;
			}
			mGraphics.DrawArc(currentPen, aX - aRadius, aY - aRadius * aAspect, 2f * aRadius, 2f * aRadius * aAspect, 360f - (float)((double)(aStartAngleInRad * 180f) / Math.PI), (float)((double)(aStartAngleInRad * 180f) / Math.PI) - (float)((double)(aEndAngleInRad * 180f) / Math.PI));
			mCurrentX = aX;
			mCurrentY = aY;
		}

		public void Cls()
		{
			mGraphics.Clear(BackColor);
			mCurrentX = 0f;
			mCurrentY = 0f;
		}

		public void Print(string aText)
		{
			mGraphics.DrawString(aText, CurrentFont, CurrentPen.Brush, mCurrentX, mCurrentY);
			mCurrentX += mGraphics.MeasureString(aText, CurrentFont).Width;
		}

		public void DrawObject(IDrawableObject aShape, float aLeft = 0f, float aTop = 0f, double aFactor = 1.0)
		{
			aLeft = mScaler.ScaleXCoordinate(aLeft);
			aTop = mScaler.ScaleYCoordinate(aTop);
			Graphics aOutputObject = mGraphics;
			Point point = checked(new Point((int)Math.Round(aLeft), (int)Math.Round(aTop)));
			aShape.Draw(aOutputObject, aFactor, point);
		}

		public void Scale(float aLeft, float aTop, float aRight, float aBottom)
		{
			mScaler.Scale(aLeft, aTop, aRight, aBottom);
		}

		internal float ScaleFactorX()
		{
			return mScaler.ScaleFactorX();
		}

		internal float ScaleFactorY()
		{
			return mScaler.ScaleFactorY();
		}

		protected override void Finalize()
		{
			base.Finalize();
			if (!disposedValue)
			{
				mGraphics.Dispose();
			}
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing && mGraphicsCreatedInternally)
			{
				mGraphics.Dispose();
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}
	}
}
