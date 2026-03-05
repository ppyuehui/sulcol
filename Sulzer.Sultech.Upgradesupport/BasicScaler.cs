using System;
using System.Drawing;

namespace Sulzer.Sultech.Upgradesupport
{
	internal class BasicScaler : IScaler
	{
		private float mXOffset;

		private float mYOffset;

		private float mXScale;

		private float mYScale;

		private SizeF mSize;

		public SizeF PhysicalSize
		{
			set
			{
				mSize = value;
			}
		}

		public BasicScaler()
		{
			mXOffset = 0f;
			mYOffset = 0f;
			mXScale = 1f;
			mYScale = 1f;
		}

		public PointF ScalePoint(PointF aPoint)
		{
			return new PointF(ScaleXCoordinate(aPoint.X), ScaleYCoordinate(aPoint.Y));
		}

		PointF IScaler.ScalePoint(PointF aPoint)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScalePoint
			return this.ScalePoint(aPoint);
		}

		public float ScaleXCoordinate(float aXCoordinate)
		{
			return (mXOffset + aXCoordinate) * mXScale;
		}

		float IScaler.ScaleXCoordinate(float aXCoordinate)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleXCoordinate
			return this.ScaleXCoordinate(aXCoordinate);
		}

		public float ScaleYCoordinate(float aYCoordinate)
		{
			return (mYOffset + aYCoordinate) * mYScale;
		}

		float IScaler.ScaleYCoordinate(float aYCoordinate)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleYCoordinate
			return this.ScaleYCoordinate(aYCoordinate);
		}

		public SizeF ScaleSize(SizeF aSize, bool aConserveSign)
		{
			return new SizeF(ScaleLengthX(aSize.Width, aConserveSign), ScaleLengthY(aSize.Height, aConserveSign));
		}

		SizeF IScaler.ScaleSize(SizeF aSize, bool aConserveSign)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleSize
			return this.ScaleSize(aSize, aConserveSign);
		}

		public float ScaleLengthX(float aLength, bool aConserveSign)
		{
			float num = aLength * mXScale;
			if (!aConserveSign)
			{
				num = Math.Abs(num);
			}
			return num;
		}

		float IScaler.ScaleLengthX(float aLength, bool aConserveSign)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleLengthX
			return this.ScaleLengthX(aLength, aConserveSign);
		}

		public float ScaleLengthY(float aLength, bool aConserveSign)
		{
			float num = aLength * mYScale;
			if (!aConserveSign)
			{
				num = Math.Abs(num);
			}
			return num;
		}

		float IScaler.ScaleLengthY(float aLength, bool aConserveSign)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleLengthY
			return this.ScaleLengthY(aLength, aConserveSign);
		}

		public float UndoXPointScaling(float aValue)
		{
			return aValue / mXScale - mXOffset;
		}

		float IScaler.UndoXPointScaling(float aValue)
		{
			//ILSpy generated this explicit interface implementation from .override directive in UndoXPointScaling
			return this.UndoXPointScaling(aValue);
		}

		public float UndoYPointScaling(float aValue)
		{
			return aValue / mYScale - mYOffset;
		}

		float IScaler.UndoYPointScaling(float aValue)
		{
			//ILSpy generated this explicit interface implementation from .override directive in UndoYPointScaling
			return this.UndoYPointScaling(aValue);
		}

		public float GetScaledAspect(float aAspect)
		{
			return Math.Abs(aAspect * mYScale / mXScale);
		}

		float IScaler.GetScaledAspect(float aAspect)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetScaledAspect
			return this.GetScaledAspect(aAspect);
		}

		public void Scale(float aLeft, float aTop, float aRight, float aBottom)
		{
			float num = aBottom - aTop;
			float num2 = aRight - aLeft;
			mXScale = mSize.Width / num2;
			mYScale = mSize.Height / num;
			mXOffset = 0f - aLeft;
			mYOffset = 0f - aTop;
		}

		void IScaler.Scale(float aLeft, float aTop, float aRight, float aBottom)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Scale
			this.Scale(aLeft, aTop, aRight, aBottom);
		}

		public float ScaleFactorX()
		{
			return mXScale;
		}

		float IScaler.ScaleFactorX()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleFactorX
			return this.ScaleFactorX();
		}

		public float ScaleFactorY()
		{
			return mYScale;
		}

		float IScaler.ScaleFactorY()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ScaleFactorY
			return this.ScaleFactorY();
		}
	}
}
