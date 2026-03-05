using System;
using System.Drawing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechBo
{
	public class CCapacityDiagram
	{
		private Graphics mCanvas;

		private short mXDecades;

		private double mXPi;

		private short mYDecades;

		private double mYPi;

		private string mXAxisLabel;

		private string mYAxisLabel;

		private short mSetNum;

		private short[] mPointNum;

		private Color[] mSetColor;

		private PointF[,] mPlotData;

		private string[] mLegendText;

		private eDingbatShape[] mDingBat;

		private short mDecadeWidth;

		private short mDecadeHeight;

		private short mTopBorder;

		private short mRightBorder;

		private short mLeftBorder;

		private short mBtmBorder;

		private float mXScale;

		private float mYScale;

		private float mXOffset;

		private float mYOffset;

		private short mGridpenWidth;

		private short mGridBPenWidth;

		private short mGraphPenWidth;

		private Pen mGridPen;

		private Pen mGridBPen;

		private Pen mGraphPen;

		private Font mLegendFont;

		private Font mGridFont;

		private Font mLabelFont;

		private short TWIDTH;

		private short THEIGHT;

		private short MYTX;

		private short MYTY;

		private short MYWIDTH;

		private short MYHEIGHT;

		public Graphics Canvas
		{
			get
			{
				return mCanvas;
			}
			set
			{
				mCanvas = value;
			}
		}

		public string XAxisLabel
		{
			get
			{
				return mXAxisLabel;
			}
			set
			{
				mXAxisLabel = value;
			}
		}

		public string YAxisLabel
		{
			get
			{
				return mYAxisLabel;
			}
			set
			{
				mYAxisLabel = value;
			}
		}

		public void clearCanvas()
		{
			mCanvas.Clear(Color.White);
		}

		public void setPenWidths(short gp, short gpb, short PP)
		{
			mGridpenWidth = gp;
			mGridBPenWidth = gpb;
			mGraphPenWidth = PP;
			mGridPen = new Pen(Color.Black, mGridpenWidth);
			mGridBPen = new Pen(Color.Black, mGridBPenWidth);
			mGraphPen = new Pen(Color.Black, mGraphPenWidth);
		}

		public void drawGrid()
		{
			PointF aPoint = new PointF(0f, 0f);
			PointF pointF = TransformPoint(aPoint);
			checked
			{
				aPoint = new PointF((short)unchecked(mXDecades * mDecadeWidth), (short)unchecked(mYDecades * mDecadeHeight));
				PointF pointF2 = TransformPoint(aPoint);
				mCanvas.DrawRectangle(mGridPen, pointF.X, pointF.Y, pointF2.X - pointF.X, pointF2.Y - pointF.Y);
				short num = mXDecades;
				double x;
				float x2;
				string text;
				SizeF sizeF;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					x = Math.Pow(10.0, mXPi) * Math.Pow(10.0, num2 - 1);
					x2 = (int)Math.Round(xToPos(x));
					aPoint = new PointF(x2, (float)((double)(short)unchecked(-mBtmBorder) * 0.2));
					pointF = TransformPoint(aPoint);
					aPoint = new PointF(x2, (short)unchecked(mYDecades * mDecadeHeight));
					pointF2 = TransformPoint(aPoint);
					mCanvas.DrawLine(mGridPen, pointF, pointF2);
					text = x.ToString("#0.0###");
					sizeF = mCanvas.MeasureString(text, mGridFont);
					aPoint = new PointF(x2, (float)((double)(short)unchecked(-mBtmBorder) * 0.21));
					pointF = TransformPoint(aPoint);
					mCanvas.DrawString(text, mGridFont, mGridPen.Brush, pointF.X - sizeF.Width / 2f, pointF.Y);
					short num3 = 2;
					do
					{
						x = Math.Pow(10.0, mXPi) * Math.Pow(10.0, num2 - 1) * (double)num3;
						x2 = (float)xToPos(x);
						aPoint = new PointF(x2, 0f);
						pointF = TransformPoint(aPoint);
						aPoint = new PointF(x2, (short)unchecked(mYDecades * mDecadeHeight));
						pointF2 = TransformPoint(aPoint);
						mCanvas.DrawLine(mGridPen, pointF, pointF2);
						num3 = (short)unchecked(num3 + 1);
					}
					while (num3 <= 9);
				}
				x = Math.Pow(10.0, mXPi) * Math.Pow(10.0, mXDecades);
				x2 = (short)unchecked(mXDecades * mDecadeWidth);
				aPoint = new PointF(x2, (float)((double)(short)unchecked(-mBtmBorder) * 0.2));
				pointF = TransformPoint(aPoint);
				aPoint = new PointF(x2, (short)unchecked(mYDecades * mDecadeHeight));
				pointF2 = TransformPoint(aPoint);
				mCanvas.DrawLine(mGridPen, pointF, pointF2);
				text = x.ToString("#0.0###");
				sizeF = mCanvas.MeasureString(text, mGridFont);
				aPoint = new PointF(x2, (float)((double)(short)unchecked(-mBtmBorder) * 0.21));
				pointF = TransformPoint(aPoint);
				mCanvas.DrawString(text, mGridFont, mGridPen.Brush, pointF.X - sizeF.Width / 2f, pointF.Y);
				short num4 = mYDecades;
				double y;
				float y2;
				for (short num2 = 1; num2 <= num4; num2 = (short)unchecked(num2 + 1))
				{
					y = Math.Pow(10.0, mYPi) * Math.Pow(10.0, num2 - 1);
					y2 = (float)yToPos(y);
					aPoint = new PointF((float)((double)(short)unchecked(-mLeftBorder) * 0.1), y2);
					pointF = TransformPoint(aPoint);
					aPoint = new PointF((short)unchecked(mXDecades * mDecadeWidth), y2);
					pointF2 = TransformPoint(aPoint);
					mCanvas.DrawLine(mGridPen, pointF, pointF2);
					text = y.ToString("#0.0###");
					sizeF = mCanvas.MeasureString(text, mGridFont);
					aPoint = new PointF((float)((double)(short)unchecked(-mLeftBorder) * 0.11), y2);
					pointF = TransformPoint(aPoint);
					mCanvas.DrawString(text, mGridFont, mGridPen.Brush, pointF.X - sizeF.Width, pointF.Y - sizeF.Height / 2f);
					short num3 = 2;
					do
					{
						y = Math.Pow(10.0, mYPi) * Math.Pow(10.0, num2 - 1) * (double)num3;
						y2 = (float)yToPos(y);
						aPoint = new PointF(0f, y2);
						pointF = TransformPoint(aPoint);
						aPoint = new PointF((short)unchecked(mXDecades * mDecadeWidth), y2);
						pointF2 = TransformPoint(aPoint);
						mCanvas.DrawLine(mGridPen, pointF, pointF2);
						num3 = (short)unchecked(num3 + 1);
					}
					while (num3 <= 9);
				}
				y = Math.Pow(10.0, mYPi) * Math.Pow(10.0, mYDecades);
				y2 = (short)unchecked(mYDecades * mDecadeWidth);
				aPoint = new PointF((float)((double)(short)unchecked(-mLeftBorder) * 0.1), y2);
				pointF = TransformPoint(aPoint);
				aPoint = new PointF((short)unchecked(mXDecades * mDecadeWidth), y2);
				pointF2 = TransformPoint(aPoint);
				mCanvas.DrawLine(mGridPen, pointF, pointF2);
				text = y.ToString("#0.0###");
				sizeF = mCanvas.MeasureString(text, mGridFont);
				aPoint = new PointF((float)((double)(short)unchecked(-mLeftBorder) * 0.11), y2);
				pointF = TransformPoint(aPoint);
				mCanvas.DrawString(text, mGridFont, mGridPen.Brush, pointF.X - sizeF.Width, pointF.Y - sizeF.Height / 2f);
				sizeF = mCanvas.MeasureString(mYAxisLabel, mLabelFont);
				aPoint = new PointF((float)((double)(short)unchecked(-mLeftBorder) / 2.0 * 1.2), (float)((double)(short)unchecked(mYDecades * mDecadeHeight) / 2.0));
				pointF = TransformPoint(aPoint);
				mCanvas.DrawString(mYAxisLabel, mLabelFont, mGridPen.Brush, pointF.X - sizeF.Width / 2f, pointF.Y - sizeF.Height / 2f);
				sizeF = mCanvas.MeasureString(mXAxisLabel, mLabelFont);
				aPoint = new PointF((float)((double)(short)unchecked(mXDecades * mDecadeWidth) / 2.0), (float)((double)(short)unchecked(-mBtmBorder) / 2.0));
				pointF = TransformPoint(aPoint);
				mCanvas.DrawString(mXAxisLabel, mLabelFont, mGridPen.Brush, pointF.X - sizeF.Width / 2f, pointF.Y);
			}
		}

		private void drawLegend()
		{
			checked
			{
				double num = (double)(short)unchecked(mXDecades * mDecadeWidth) + (double)mRightBorder * 0.15;
				double num2 = (double)(short)unchecked(mYDecades * mDecadeHeight) / (double)mSetNum;
				short num3 = mSetNum;
				for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
				{
					Pen pen = new Pen(new SolidBrush(mSetColor[num4]), 1f);
					PointF aPoint = new PointF((float)num, (float)((double)(short)unchecked(mYDecades * mDecadeHeight) - ((double)num4 - 0.5) * num2));
					PointF pt = TransformPoint(aPoint);
					SizeF sizeF = mCanvas.MeasureString(mLegendText[num4], mLegendFont);
					if (mPointNum[num4] == 1)
					{
						float num5 = (float)(0.3 * (double)sizeF.Height);
						switch (mDingBat[num4])
						{
						case eDingbatShape.Circle:
							mCanvas.FillEllipse(pen.Brush, pt.X - num5, pt.Y - num5, 2f * num5, 2f * num5);
							break;
						case eDingbatShape.Square:
							mCanvas.FillRectangle(pen.Brush, pt.X - num5, pt.Y - num5, 2f * num5, 2f * num5);
							break;
						}
					}
					else
					{
						pen = new Pen(new SolidBrush(mSetColor[num4]), 3f);
						pt.X = (float)((double)pt.X - 0.7 * (double)sizeF.Height);
						PointF pt2 = new PointF((float)((double)pt.X + 1.4 * (double)sizeF.Height), pt.Y);
						mCanvas.DrawLine(pen, pt, pt2);
						pt.X = (float)((double)pt.X + 0.7 * (double)sizeF.Height);
					}
					Canvas.DrawString(mLegendText[num4], mLegendFont, mGridPen.Brush, (float)((double)pt.X + (double)sizeF.Height * 0.8), pt.Y - sizeF.Height / 2f);
				}
			}
		}

		public void SetRange(short aXDecades, short aYDecades, double aXPi, double aYPi)
		{
			mXDecades = aXDecades;
			mYDecades = aYDecades;
			mXPi = aXPi;
			mYPi = aYPi;
		}

		public void initData(short n)
		{
			mSetNum = n;
			checked
			{
				mPointNum = new short[mSetNum + 1];
				mSetColor = new Color[mSetNum + 1];
				mPlotData = new PointF[mSetNum + 1, 2];
				mLegendText = new string[mSetNum + 1];
				mDingBat = new eDingbatShape[mSetNum + 1];
				short num = mSetNum;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					mPointNum[num2] = 0;
					ref Color reference = ref mSetColor[num2];
					reference = Color.Black;
					mPlotData[num2, 1].X = 0f;
					mPlotData[num2, 1].Y = 0f;
					mDingBat[num2] = eDingbatShape.Circle;
				}
			}
		}

		public void addPoint(double X, double Y, short thisSet)
		{
			checked
			{
				mPointNum[thisSet] = (short)(mPointNum[thisSet] + 1);
				if (mPointNum[thisSet] > Information.UBound(mPlotData, 2))
				{
					mPlotData = (PointF[,])Utils.CopyArray(mPlotData, new PointF[mSetNum + 1, mPointNum[thisSet] + 1]);
				}
				int num = mPointNum[thisSet];
				mPlotData[thisSet, num].X = (float)X;
				mPlotData[thisSet, num].Y = (float)Y;
			}
		}

		public void drawGraphs()
		{
			short num = mSetNum;
			checked
			{
				PointF pt = default(PointF);
				PointF pt2 = default(PointF);
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (mPointNum[num2] > 0)
					{
						Pen pen = new Pen(mSetColor[num2], mGraphPenWidth);
						double num3 = xToPos(mPlotData[num2, 1].X);
						double num4 = yToPos(mPlotData[num2, 1].Y);
						if (mPointNum[num2] > 1)
						{
							short num5 = mPointNum[num2];
							for (short num6 = 2; num6 <= num5; num6 = (short)unchecked(num6 + 1))
							{
								double num7 = xToPos(mPlotData[num2, num6].X);
								double num8 = yToPos(mPlotData[num2, num6].Y);
								if (inXRange(num3) & inXRange(num7))
								{
									PointF aPoint = new PointF((float)num3, (float)num4);
									pt = TransformPoint(aPoint);
									aPoint = new PointF((float)num7, (float)num8);
									pt2 = TransformPoint(aPoint);
								}
								else if (!inXRange(num3) & inXRange(num7))
								{
									PointF aPoint = new PointF(0f, (float)(num7 * (num4 - num8) / (num7 - num3) + num8));
									pt = TransformPoint(aPoint);
									aPoint = new PointF((float)num7, (float)num8);
									pt2 = TransformPoint(aPoint);
								}
								else if (inXRange(num3) & !inXRange(num7))
								{
									PointF aPoint = new PointF((float)num3, (float)num4);
									pt = TransformPoint(aPoint);
									aPoint = new PointF((short)unchecked(mDecadeWidth * mXDecades), (float)(num8 + (num4 - num8) / (num7 - num3) * (num7 - (double)(short)unchecked(mDecadeWidth * mXDecades))));
									pt2 = TransformPoint(aPoint);
									num6 = mPointNum[num2];
								}
								mCanvas.DrawLine(pen, pt, pt2);
								num3 = num7;
								num4 = num8;
							}
						}
						else if (inXRange(num3))
						{
							PointF aPoint = new PointF((float)num3, (float)num4);
							pt = TransformPoint(aPoint);
							eDingbatShape eDingbatShape2 = mDingBat[num2];
							if (eDingbatShape2 == eDingbatShape.Square)
							{
								mCanvas.FillRectangle(pen.Brush, pt.X - 3f, pt.Y - 3f, 6f, 6f);
							}
							else
							{
								mCanvas.FillEllipse(pen.Brush, (float)((double)pt.X - 2.5), (float)((double)pt.Y - 2.5), 5f, 5f);
							}
						}
					}
				}
			}
		}

		public void assignColor(short thisSet, Color aColor)
		{
			if (thisSet <= mSetNum)
			{
				mSetColor[thisSet] = aColor;
			}
		}

		public bool inXRange(double X)
		{
			float num = (float)X;
			checked
			{
				if ((num >= 0f) & (num <= (float)(short)unchecked(mDecadeWidth * mXDecades)))
				{
					return true;
				}
				return false;
			}
		}

		public void positionPlot(short tw, short th, short tx, short ty, short MYW, short MYH)
		{
			TWIDTH = tw;
			THEIGHT = th;
			MYTX = tx;
			MYTY = ty;
			MYWIDTH = MYW;
			MYHEIGHT = MYH;
		}

		public void setDingBat(short i, eDingbatShape aShape)
		{
			mDingBat[i] = aShape;
		}

		public void setFontSizes(short aGridSize, short aLabelSize, short aLegendSize)
		{
			mGridFont = new Font("Arial", aGridSize);
			mLegendFont = new Font("Arial", aLegendSize);
			mLabelFont = new Font("Arial", aLabelSize);
		}

		public void setLegend(short thisSet, string aLegendText)
		{
			if (thisSet <= mSetNum)
			{
				mLegendText[thisSet] = aLegendText;
			}
		}

		public double xforP(double p)
		{
			double num = (double)mXDecades * p;
			short num2 = checked((short)Math.Round(Conversion.Int(num)));
			double y = num - (double)num2;
			return Math.Pow(10.0, mXPi) * Math.Pow(10.0, num2) * Math.Pow(10.0, y);
		}

		public double xToPos(double X)
		{
			double num = Math.Log10(X);
			return (Conversion.Int(num) - mXPi) * (double)mDecadeWidth + (num - Conversion.Int(num)) * (double)mDecadeWidth;
		}

		public double yToPos(double Y)
		{
			double num = Math.Log10(Y);
			if (Y < Math.Pow(10.0, mYPi))
			{
				return 0.0;
			}
			checked
			{
				if (Y > Math.Pow(10.0, mYPi) * Math.Pow(10.0, mYDecades))
				{
					return (short)unchecked(mYDecades * mDecadeHeight);
				}
				return (Conversion.Int(num) - mYPi) * (double)mDecadeHeight + (num - Conversion.Int(num)) * (double)mDecadeHeight;
			}
		}

		public void Refresh()
		{
			initCanvas();
			drawGrid();
			drawGraphs();
			drawLegend();
		}

		public CCapacityDiagram()
		{
			mDecadeWidth = 10;
			mDecadeHeight = 10;
			mTopBorder = 2;
			mRightBorder = 7;
			mLeftBorder = 7;
			mBtmBorder = 4;
			setPenWidths(1, 1, 3);
			setFontSizes(9, 7, 7);
		}

		private void initCanvas()
		{
			checked
			{
				mXScale = (float)((double)MYWIDTH / (double)(short)unchecked(checked((short)unchecked(mLeftBorder + checked((short)unchecked(mXDecades * mDecadeWidth)))) + mRightBorder));
				mYScale = (float)((double)(short)unchecked(-MYHEIGHT) / (double)(short)unchecked(checked((short)unchecked(mTopBorder + checked((short)unchecked(mYDecades * mDecadeHeight)))) + mBtmBorder));
				mXOffset = mXScale * (float)mLeftBorder;
				mYOffset = (float)MYHEIGHT + mYScale * (float)mBtmBorder;
			}
		}

		private PointF TransformPoint(PointF aPoint)
		{
			aPoint.X = mXScale * aPoint.X + mXOffset;
			aPoint.Y = mYScale * aPoint.Y + mYOffset;
			return aPoint;
		}
	}
}
