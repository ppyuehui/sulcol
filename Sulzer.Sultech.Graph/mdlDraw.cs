using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	[StandardModule]
	internal sealed class mdlDraw
	{
		public static void DrawSweptBack(Graphics aCanvas, double aLeft, double aTop, double aWidth, double aHeight)
		{
			PointF pointF = default(PointF);
			PointF pointF2 = default(PointF);
			PointF aTopLeft = default(PointF);
			CPolygon cPolygon = new CPolygon();
			CPolygon cPolygon2 = new CPolygon();
			CPolygon cPolygon3 = new CPolygon();
			CPolygon cPolygon4 = new CPolygon();
			CPolygon cPolygon5 = new CPolygon();
			CPolygon cPolygon6 = new CPolygon();
			CLinedrawing cLinedrawing = new CLinedrawing();
			aTopLeft.X = (float)aLeft;
			aTopLeft.Y = (float)aTop;
			double num = mdlSupport.Min(aWidth, aHeight) - 2.0;
			pointF2.X = (float)num;
			pointF2.Y = 0f;
			cPolygon.LineWidth = 2;
			cPolygon.AddByCoordinates(pointF2.X, pointF2.Y);
			short num2 = 0;
			checked
			{
				do
				{
					double num3 = (double)num2 * Math.PI / 180.0;
					pointF.X = pointF2.X;
					pointF.Y = pointF2.Y;
					pointF2.X = (float)(num * Math.Cos(num3));
					pointF2.Y = (float)(num * Math.Sin(num3));
					cPolygon.AddByCoordinates(pointF2.X, pointF2.Y);
					num2 = (short)unchecked(num2 + 1);
				}
				while (num2 <= 90);
				cLinedrawing.AddObject(cPolygon);
				cPolygon2.AddByCoordinates(0.0, num * 0.75);
				cPolygon2.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.75), num * 0.75);
				cLinedrawing.AddObject(cPolygon2);
				cPolygon3.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.75), num * 0.75);
				cPolygon3.AddByCoordinates(num * 0.5, num * 0.75);
				cPolygon3.AddByCoordinates(num * 0.7, num * 0.5);
				cPolygon3.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.5), num * 0.5);
				cPolygon3.LineWidth = 2;
				cLinedrawing.AddObject(cPolygon3);
				cPolygon6.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.5), num * 0.5);
				cPolygon6.AddByCoordinates(0.95 * num, num * 0.5);
				cPolygon6.AddByCoordinates(0.95 * num, num * 0.75);
				cPolygon6.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.75), num * 0.75);
				cPolygon6.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon6);
				cPolygon4.AddByCoordinates(num * 0.7, num * 0.5);
				cPolygon4.AddByCoordinates(num * 0.7, num * 0.3);
				cPolygon4.AddByCoordinates(mdlMath.Cathetus(1.0, 0.5) * num, num * 0.3);
				cPolygon4.AddByCoordinates(mdlMath.Cathetus(1.0, 0.5) * num, num * 0.5);
				cPolygon4.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon4);
				cPolygon5.AddByCoordinates(num * 0.5, num * 0.75);
				cPolygon5.AddByCoordinates(num * 0.5, num * 0.95);
				cPolygon5.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.75), num * 0.95);
				cPolygon5.AddByCoordinates(num * mdlMath.Cathetus(1.0, 0.75), num * 0.75);
				cPolygon5.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon5);
				Font font = new Font("Arial", 8f, FontStyle.Regular);
				IDrawableObject drawableObject = cLinedrawing;
				drawableObject.Draw(aCanvas, 1.0, aTopLeft);
				SizeF sizeF = aCanvas.MeasureString("A", font);
				double num4 = (double)aTopLeft.X + num * (mdlMath.Cathetus(1.0, 0.75) + 0.5) / 2.0 - (double)(sizeF.Width / 2f);
				double num5 = (double)aTopLeft.Y + 0.95 * num - 2.0 - (double)sizeF.Width;
				aCanvas.DrawString("A", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("B", font);
				num4 = (double)aTopLeft.X + num * (mdlMath.Cathetus(1.0, 0.5) + 0.7) / 2.0 - (double)(sizeF.Width / 2f);
				num5 = (double)aTopLeft.Y + 0.3 * num + 2.0;
				aCanvas.DrawString("B", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("S", font);
				num4 = (double)aTopLeft.X + 0.95 * num - 2.0 - (double)sizeF.Width;
				num5 = (double)aTopLeft.Y + 0.6 * num;
				aCanvas.DrawString("S", font, Brushes.Black, (float)num4, (float)num5);
				pointF = default(PointF);
				pointF2 = default(PointF);
				aTopLeft = default(PointF);
				cPolygon = null;
				cPolygon2 = null;
				cPolygon3 = null;
				cPolygon5 = null;
				cPolygon4 = null;
				cPolygon6 = null;
			}
		}

		public static void DrawModarc(Graphics aCanvas, double aLeft, double aTop, double aWidth, double aHeight)
		{
			PointF pointF = default(PointF);
			PointF pointF2 = default(PointF);
			PointF aTopLeft = default(PointF);
			CPolygon cPolygon = new CPolygon();
			CPolygon cPolygon2 = new CPolygon();
			CPolygon cPolygon3 = new CPolygon();
			CPolygon cPolygon4 = new CPolygon();
			CPolygon cPolygon5 = new CPolygon();
			CLinedrawing cLinedrawing = new CLinedrawing();
			PointF aPoint = default(PointF);
			PointF aPoint2 = default(PointF);
			PointF aPoint3 = default(PointF);
			PointF aPoint4 = default(PointF);
			PointF aPoint5 = default(PointF);
			PointF aPoint6 = default(PointF);
			aTopLeft.X = (float)aLeft;
			aTopLeft.Y = (float)aTop;
			double num = mdlSupport.Min(aWidth, aHeight) - 2.0;
			pointF2.X = (float)num;
			pointF2.Y = 0f;
			cPolygon.LineWidth = 2;
			cPolygon.AddByCoordinates(pointF2.X, pointF2.Y);
			short num2 = 0;
			checked
			{
				do
				{
					double num3 = (double)num2 * Math.PI / 180.0;
					pointF.X = pointF2.X;
					pointF.Y = pointF2.Y;
					pointF2.X = (float)(num * Math.Cos(num3));
					pointF2.Y = (float)(num * Math.Sin(num3));
					cPolygon.AddByCoordinates(pointF2.X, pointF2.Y);
					switch (num2)
					{
					case 25:
						aPoint5.X = pointF2.X;
						aPoint5.Y = pointF2.Y;
						aPoint3.X = (float)(0.8 * (double)pointF2.X);
						aPoint3.Y = pointF2.Y;
						break;
					case 70:
						aPoint6.X = pointF2.X;
						aPoint6.Y = pointF2.Y;
						aPoint4.X = (float)(0.8 * (double)pointF2.X);
						aPoint4.Y = (float)(0.8 * (double)pointF2.Y);
						break;
					case 90:
						aPoint.X = pointF2.X;
						aPoint.Y = pointF2.Y;
						aPoint2.X = pointF2.X;
						aPoint2.Y = aPoint4.Y;
						break;
					}
					num2 = (short)unchecked(num2 + 1);
				}
				while (num2 <= 90);
				cLinedrawing.AddObject(cPolygon);
				cPolygon2.AddPoint(aPoint2);
				cPolygon2.AddPoint(aPoint4);
				cPolygon2.AddPoint(aPoint3);
				cPolygon2.AddPoint(aPoint5);
				cPolygon2.LineWidth = 2;
				cLinedrawing.AddObject(cPolygon2);
				cPolygon3.AddPoint(aPoint);
				cPolygon3.AddByCoordinates((double)aPoint5.X * 1.2, aPoint.Y);
				cPolygon3.AddByCoordinates((double)aPoint5.X * 1.2, aPoint5.Y);
				cPolygon3.AddPoint(aPoint5);
				cPolygon3.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon3);
				cPolygon4.AddPoint(aPoint);
				cPolygon4.AddByCoordinates(aPoint4.X * 2f, aPoint.Y);
				cPolygon4.AddByCoordinates(aPoint4.X * 2f, aPoint4.Y);
				cPolygon4.AddPoint(aPoint4);
				cPolygon4.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon4);
				cPolygon5.AddPoint(aPoint6);
				cPolygon5.AddPoint(aPoint4);
				cPolygon5.DrawStyle = DashStyle.Dot;
				cLinedrawing.AddObject(cPolygon5);
				Font font = new Font("Arial", 8f, FontStyle.Regular);
				IDrawableObject drawableObject = cLinedrawing;
				drawableObject.Draw(aCanvas, 1.0, aTopLeft);
				SizeF sizeF = aCanvas.MeasureString("Min dist", font);
				double num4 = 2.0;
				double num5 = (aPoint6.Y + aPoint4.Y - sizeF.Height) / 2f;
				aCanvas.DrawString("Min dist", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("Min width", font);
				num4 = aPoint4.X * 2f + 2f;
				num5 = (aPoint.Y + aPoint4.Y - sizeF.Height) / 2f;
				aCanvas.DrawString("Min width", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("Max width", font);
				num4 = (double)aPoint5.X * 1.2 + 2.0;
				num5 = (aPoint.Y + aPoint3.Y - sizeF.Height) / 2f;
				aCanvas.DrawString("Max width", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("L1", font);
				num4 = (aPoint5.X + aPoint3.X - sizeF.Width) / 2f;
				num5 = aPoint5.Y - sizeF.Height - 2f;
				aCanvas.DrawString("L1", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("L2", font);
				num4 = (aPoint3.X + aPoint4.X) / 2f - sizeF.Width - 5f;
				num5 = (aPoint3.Y + aPoint4.Y) / 2f - sizeF.Height;
				aCanvas.DrawString("L2", font, Brushes.Black, (float)num4, (float)num5);
				sizeF = aCanvas.MeasureString("L3(/2)", font);
				num4 = (aPoint2.X + aPoint4.X - sizeF.Width) / 2f;
				num5 = aPoint4.Y - sizeF.Height - 2f;
				aCanvas.DrawString("L3(/2)", font, Brushes.Black, (float)num4, (float)num5);
				pointF = default(PointF);
				pointF2 = default(PointF);
				aTopLeft = default(PointF);
				cPolygon = null;
				cPolygon2 = null;
				cPolygon3 = null;
				cPolygon4 = null;
				cPolygon5 = null;
			}
		}

		public static void DrawZBarGraph(Graphics aCanvas, double aRadius, double aLeft, double aTop, double aTextMargin, bool drawBW)
		{
			CPolygon cPolygon = new CPolygon();
			CPolygon cPolygon2 = new CPolygon();
			CPolygon cPolygon3 = new CPolygon();
			CPolygon cPolygon4 = new CPolygon();
			CPolygon cPolygon5 = new CPolygon();
			CPolygon cPolygon6 = new CPolygon();
			PointF aTopLeft = default(PointF);
			aTopLeft.X = (float)aLeft;
			aTopLeft.Y = (float)aTop;
			double aX = aRadius / 8.0;
			double aX2 = aRadius / 6.0;
			double num = aRadius * Math.Sqrt(15.0 / 64.0);
			double num2 = aRadius - num;
			cPolygon.AddByCoordinates(aX, num2);
			cPolygon.AddByCoordinates(aX, num2 + num / 5.0);
			cPolygon2.AddByCoordinates(aX, num2 + num / 5.0);
			cPolygon2.AddByCoordinates(aX2, num2 + num / 5.0);
			cPolygon3.AddByCoordinates(aX2, num2 + num / 5.0);
			cPolygon3.AddByCoordinates(aX2, 2.0 * aRadius - (num2 + num / 5.0));
			double num3 = 9.0 * aRadius / 10.0;
			double num4 = 8.0 * aRadius / 10.0;
			double num5 = aRadius * Math.Sqrt(0.99);
			double num6 = aRadius - num5;
			cPolygon4.AddByCoordinates(num3, num6);
			cPolygon4.AddByCoordinates(num3, num6 + num5 / 10.0);
			cPolygon5.AddByCoordinates(num3, num6 + num5 / 10.0);
			cPolygon5.AddByCoordinates(num4, num6 + num5 / 10.0);
			cPolygon6.AddByCoordinates(num4, num6 + num5 / 10.0);
			cPolygon6.AddByCoordinates(num4, 2.0 * aRadius - (num6 + num5 / 10.0));
			CPolygon cPolygon7 = cPolygon;
			object obj = Interaction.IIf(drawBW, Color.Black, Color.Blue);
			Color color = default(Color);
			cPolygon7.DrawColor = ((obj != null) ? ((Color)obj) : color);
			CPolygon cPolygon8 = cPolygon2;
			object obj2 = Interaction.IIf(drawBW, Color.Black, Color.Red);
			cPolygon8.DrawColor = ((obj2 != null) ? ((Color)obj2) : color);
			CPolygon cPolygon9 = cPolygon3;
			object obj3 = Interaction.IIf(drawBW, Color.Black, Color.Lime);
			cPolygon9.DrawColor = ((obj3 != null) ? ((Color)obj3) : color);
			CPolygon cPolygon10 = cPolygon4;
			object obj4 = Interaction.IIf(drawBW, Color.Black, Color.Blue);
			cPolygon10.DrawColor = ((obj4 != null) ? ((Color)obj4) : color);
			CPolygon cPolygon11 = cPolygon5;
			object obj5 = Interaction.IIf(drawBW, Color.Black, Color.Red);
			cPolygon11.DrawColor = ((obj5 != null) ? ((Color)obj5) : color);
			CPolygon cPolygon12 = cPolygon6;
			object obj6 = Interaction.IIf(drawBW, Color.Black, Color.Lime);
			cPolygon12.DrawColor = ((obj6 != null) ? ((Color)obj6) : color);
			DrawCircle(aCanvas, aLeft, aTop, aRadius, Color.Black, 0, 360);
			IDrawableObject drawableObject = cPolygon;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtY(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = cPolygon2;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtY(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = cPolygon3;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = cPolygon4;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtY(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = cPolygon5;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtY(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = cPolygon6;
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			drawableObject = drawableObject.MirrorAtX(aRadius);
			drawableObject.Draw(aCanvas, 1.0, aTopLeft);
			Brush brush = (Brush)Interaction.IIf(drawBW, Brushes.Black, Brushes.Blue);
			Font font = new Font("Arial", 8f);
			aCanvas.DrawString("A", font, brush, (float)(aLeft + num3 + aTextMargin), (float)(aTop + num6 + aTextMargin));
			brush = (Brush)Interaction.IIf(drawBW, Brushes.Black, Brushes.Red);
			aCanvas.DrawString("B", font, brush, (float)(aLeft + num4 + aTextMargin), (float)(aTop + num6 + num5 / 10.0 + aTextMargin));
			brush = (Brush)Interaction.IIf(drawBW, Brushes.Black, Brushes.Lime);
			aCanvas.DrawString("C", font, brush, (float)(aLeft + num4 + aTextMargin), (float)(aTop + aRadius - (double)(aCanvas.MeasureString("C", font).Height / 2f)));
			cPolygon = null;
			cPolygon2 = null;
			cPolygon3 = null;
			cPolygon4 = null;
			cPolygon5 = null;
			cPolygon6 = null;
			aTopLeft = default(PointF);
			drawableObject = null;
		}

		public static void DrawPushValvesNew(Graphics aCanvas, double aRadius, double aLeft, double aTop, bool aDrawAxis = false, float aFontsize = 8f)
		{
			PointF aTopLeft = default(PointF);
			CLinedrawing cLinedrawing = new CLinedrawing();
			aTopLeft.X = (float)aLeft;
			aTopLeft.Y = (float)aTop;
			Font aFont = new Font("Arial", aFontsize, FontStyle.Regular);
			DrawCircle(aCanvas, aTopLeft.X, aTopLeft.Y, aRadius, Color.Black, 0, 360, aDrawAxis, aDrawAxis);
			CPolygon cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.2 * aRadius, aRadius);
			cPolygon.AddByCoordinates(0.2 * aRadius, 0.4 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.4 * aRadius, 0.4 * aRadius);
			cPolygon.AddByCoordinates(0.4 * aRadius, 0.2 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.2 * aRadius, 0.7 * aRadius);
			cPolygon.AddByCoordinates(0.4 * aRadius, 0.4 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(1.75 * aRadius, aRadius);
			cPolygon.AddByCoordinates(1.75 * aRadius, 0.35 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.375 * aRadius);
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.166 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.375 * aRadius);
			cPolygon.AddByCoordinates(1.75 * aRadius, 0.675 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.4 * aRadius, 0.3 * aRadius);
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.3 * aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.45 * aRadius, aRadius);
			cPolygon.AddByCoordinates(0.89 * aRadius, aRadius);
			cPolygon.AddByCoordinates(0.81 * aRadius, 0.92 * aRadius);
			cPolygon.AddByCoordinates(0.81 * aRadius, aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(1.11 * aRadius, aRadius);
			cPolygon.AddByCoordinates(1.55 * aRadius, aRadius);
			cPolygon.AddByCoordinates(1.475 * aRadius, 0.92 * aRadius);
			cPolygon.AddByCoordinates(1.475 * aRadius, aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.944 * aRadius, 0.0);
			cPolygon.AddByCoordinates(0.944 * aRadius, aRadius);
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(1.06 * aRadius, 0.0);
			cPolygon.AddByCoordinates(1.06 * aRadius, aRadius);
			cPolygon.LineWidth = 3;
			cLinedrawing.AddObject(cPolygon);
			cPolygon = new CPolygon();
			cPolygon.AddByCoordinates(0.21 * aRadius, 0.69 * aRadius);
			cPolygon.AddByCoordinates(0.21 * aRadius, aRadius);
			cPolygon.LineWidth = 3;
			cLinedrawing.AddObject(cPolygon);
			cLinedrawing.DrawColor = Color.Black;
			cLinedrawing.Draw(aCanvas, 1.0, aTopLeft);
			cLinedrawing.MirrorAtY(aRadius).Draw(aCanvas, 1.0, aTopLeft);
			aCanvas.FillRectangle(Brushes.White, (float)(aLeft + 0.955 * aRadius), (float)(aTop - 0.01 * aRadius), (float)(0.1 * aRadius), (float)(2.02 * aRadius));
			Brush brush = new HatchBrush(HatchStyle.ForwardDiagonal, Color.LightGray, Color.White);
			aCanvas.FillRectangle(brush, (float)(aLeft + 0.975 * aRadius), (float)(aTop - 0.01 * aRadius), (float)(0.05 * aRadius), (float)(2.02 * aRadius));
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(0.2 * aRadius, 0.88 * aRadius);
			cPolygon.AddByCoordinates(0.355 * aRadius, 1.11 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "1", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(0.4 * aRadius, 0.2 * aRadius);
			cPolygon.AddByCoordinates(0.2 * aRadius, 0.7 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "2", 1.0, aTopLeft, aFont);
			cPolygon = (CPolygon)cPolygon.MirrorAtY(aRadius);
			cPolygon.PrintAtCenter(aCanvas, "2", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(0.444 * aRadius, 0.3 * aRadius);
			cPolygon.AddByCoordinates(0.88 * aRadius, 0.0);
			cPolygon.PrintAtCenter(aCanvas, "3", 1.0, aTopLeft, aFont);
			cPolygon = (CPolygon)cPolygon.MirrorAtY(aRadius);
			cPolygon.PrintAtCenter(aCanvas, "3", 1.0, aTopLeft, aFont);
			cPolygon = (CPolygon)cPolygon.MirrorAtX(aRadius);
			cPolygon.PrintAtCenter(aCanvas, "3", 1.0, aTopLeft, aFont);
			cPolygon = (CPolygon)cPolygon.MirrorAtY(aRadius);
			cPolygon.PrintAtCenter(aCanvas, "3", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.166 * aRadius);
			cPolygon.AddByCoordinates(1.75 * aRadius, 0.675 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "4", 1.0, aTopLeft, aFont);
			cPolygon = (CPolygon)cPolygon.MirrorAtY(aRadius);
			cPolygon.PrintAtCenter(aCanvas, "4", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(1.075 * aRadius, 0.633 * aRadius);
			cPolygon.AddByCoordinates(1.25 * aRadius, 0.8 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "5", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(0.444 * aRadius, 1.11 * aRadius);
			cPolygon.AddByCoordinates(0.88 * aRadius, 1.28 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "6", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(1.11 * aRadius, 1.11 * aRadius);
			cPolygon.AddByCoordinates(1.55 * aRadius, 1.28 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "6", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(0.444 * aRadius, aRadius);
			cPolygon.AddByCoordinates(0.88 * aRadius, 0.85 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "Flow", 1.0, aTopLeft, aFont);
			cPolygon = new CPolygon(Color.Black);
			cPolygon.AddByCoordinates(1.11 * aRadius, aRadius);
			cPolygon.AddByCoordinates(1.55 * aRadius, 0.85 * aRadius);
			cPolygon.PrintAtCenter(aCanvas, "Flow", 1.0, aTopLeft, aFont);
			cPolygon = null;
			aTopLeft = default(PointF);
			cLinedrawing = null;
		}

		public static void DrawCircle(Graphics aCanvas, double aLeft, double aTop, double aRadius, Color aColor, short aStartAngle = 0, short aEndAngle = 360, bool aDrawXAxis = false, bool aDrawYAxis = false)
		{
			PointF pointF = default(PointF);
			PointF pt = default(PointF);
			PointF pt2 = default(PointF);
			Pen pen = new Pen(aColor, 1f);
			short num = (short)((aStartAngle <= aEndAngle) ? 1 : (-1));
			pointF.X = (float)(aLeft + aRadius);
			pointF.Y = (float)(aTop + aRadius);
			pt2.X = (float)((double)pointF.X + aRadius * Math.Sin((double)aStartAngle * Math.PI / 180.0));
			pt2.Y = (float)((double)pointF.Y - aRadius * Math.Cos((double)aStartAngle * Math.PI / 180.0));
			short num2 = num;
			short num3 = aEndAngle;
			short num4 = aStartAngle;
			checked
			{
				while (((num2 >> 15) ^ num4) <= ((num2 >> 15) ^ num3))
				{
					double num5 = (double)num4 * Math.PI / 180.0;
					pt.X = pt2.X;
					pt.Y = pt2.Y;
					pt2.X = (float)((double)pointF.X + aRadius * Math.Sin(num5));
					pt2.Y = (float)((double)pointF.Y - aRadius * Math.Cos(num5));
					aCanvas.DrawLine(pen, pt, pt2);
					num4 = (short)unchecked(num4 + num2);
				}
				pen.DashStyle = DashStyle.DashDot;
				pen.Color = Color.LightGray;
				if (aDrawXAxis)
				{
					aCanvas.DrawLine(pen, (float)((double)pointF.X - 1.1 * aRadius), pointF.Y, (float)((double)pointF.X + 1.1 * aRadius), pointF.Y);
				}
				if (aDrawYAxis)
				{
					aCanvas.DrawLine(pen, pointF.X, (float)((double)pointF.Y - 1.1 * aRadius), pointF.X, (float)((double)pointF.Y + 1.1 * aRadius));
				}
			}
		}
	}
}
