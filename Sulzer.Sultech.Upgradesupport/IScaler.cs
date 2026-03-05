using System.Drawing;

namespace Sulzer.Sultech.Upgradesupport
{
	internal interface IScaler
	{
		SizeF PhysicalSize { set; }

		float ScaleXCoordinate(float aXCoordinate);

		float ScaleYCoordinate(float aYCoordinate);

		PointF ScalePoint(PointF aPoint);

		float ScaleLengthX(float aLength, bool aConserveSign);

		float ScaleLengthY(float aLength, bool aConserveSign);

		SizeF ScaleSize(SizeF aSize, bool aConserveSign);

		float UndoXPointScaling(float aValue);

		float UndoYPointScaling(float aValue);

		float GetScaledAspect(float aAspect);

		void Scale(float aLeft, float aTop, float aRight, float aBottom);

		float ScaleFactorX();

		float ScaleFactorY();
	}
}
