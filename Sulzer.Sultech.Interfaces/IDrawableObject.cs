using System.Drawing;

namespace Sulzer.Sultech.Interfaces
{
	public interface IDrawableObject
	{
		Color DrawColor { get; set; }

		PointF TopLeft { get; }

		PointF BottomRight { get; }

		short LineWidth { get; set; }

		void Draw(Graphics aOutputObject, double aFactor, PointF aTopLeft);

		IDrawableObject MirrorAtX(double aAxisX);

		IDrawableObject MirrorAtY(double aAxisY);

		void PrintAtCenter(Graphics aOutObject, string aString, double aFactor, PointF aTopLeft, Font aFont);
	}
}
