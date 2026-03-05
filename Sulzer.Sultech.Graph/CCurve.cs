using System.Drawing;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	public class CCurve
	{
		public enum eCurveType
		{
			ctMatrix,
			ctLine,
			ctPoint
		}

		private double[,] mMatrix;

		private double[,] mXCoord;

		private double[,] mYCoord;

		private short mCurveID;

		private CValue mCurveParameter;

		private string mCurveParameterFormat;

		private string mCurveDescription;

		private bool mTransposed;

		private short mExcelRangeStartRow;

		private short mExcelRangeEndRow;

		private eCurveType mType;

		private bool mShown;

		private double mCurveParameterFactor;

		private bool mOmitUnit;

		public double CurveParameterFactor
		{
			set
			{
				mCurveParameterFactor = value;
			}
		}

		public eCurveType CurveType => mType;

		public short ExcelRangeStartRow
		{
			get
			{
				return mExcelRangeStartRow;
			}
			set
			{
				mExcelRangeStartRow = value;
			}
		}

		public short ExcelRangeEndRow
		{
			get
			{
				return mExcelRangeEndRow;
			}
			set
			{
				mExcelRangeEndRow = value;
			}
		}

		public bool Transposed
		{
			get
			{
				return mTransposed;
			}
			set
			{
				mTransposed = value;
			}
		}

		public string CurveParameterFormat
		{
			get
			{
				return mCurveParameterFormat;
			}
			set
			{
				mCurveParameterFormat = value;
			}
		}

		public short Id => mCurveID;

		public string CurveDescription
		{
			get
			{
				string text = mCurveDescription;
				if (!mOmitUnit)
				{
					text = text + " " + CurveParameter.Label;
				}
				return text;
			}
			set
			{
				mCurveDescription = value;
			}
		}

		public CValue CurveParameter => mCurveParameter;

		public double Matrix
		{
			get
			{
				return mMatrix[aColumnIndex, aRowIndex];
			}
			set
			{
				mMatrix[aColumnIndex, aRowIndex] = value;
			}
		}

		public double Y => mYCoord[aColumnIndex, aRowIndex];

		public double X => mXCoord[aColumnIndex, aRowIndex];

		public double PointX => mXCoord[1, 1];

		public double PointY => mYCoord[1, 1];

		public double LineX1 => mXCoord[1, 1];

		public double LineX2 => mXCoord[1, 2];

		public double LineY1 => mYCoord[1, 1];

		public double LineY2 => mYCoord[1, 2];

		public bool Shown
		{
			get
			{
				return mShown;
			}
			set
			{
				mShown = value;
			}
		}

		public CCurve()
		{
			mMatrix = new double[21, 21];
			mXCoord = new double[21, 21];
			mYCoord = new double[21, 21];
		}

		public void SaveMatrixToFile(string aFilename)
		{
			File.Delete(aFilename);
			StreamWriter streamWriter = File.CreateText(aFilename);
			short num = 1;
			checked
			{
				do
				{
					short num2 = 1;
					do
					{
						streamWriter.Write(Operators.ConcatenateObject(mMatrix[num, num2], Interaction.IIf(num2 == 20, string.Empty, "\t")));
						num2 = (short)unchecked(num2 + 1);
					}
					while (num2 <= 20);
					streamWriter.WriteLine();
					num = (short)unchecked(num + 1);
				}
				while (num <= 20);
				streamWriter.Close();
				streamWriter.Dispose();
			}
		}

		public void Init(short aID, string aCurveDescription, CValue aCurveParameter, string aCurveParameterFormat, bool aTransposed = false, eCurveType aCurveType = eCurveType.ctMatrix, bool aOmitUnit = false)
		{
			mCurveID = aID;
			mCurveDescription = aCurveDescription;
			mCurveParameter = aCurveParameter;
			mCurveParameterFormat = aCurveParameterFormat;
			mTransposed = aTransposed;
			mType = aCurveType;
			mCurveParameterFactor = 1.0;
			mOmitUnit = aOmitUnit;
		}

		public void SetMatrixValue(short aColumn, short aRow, double aX, double aY, double aValue)
		{
			mType = eCurveType.ctMatrix;
			mMatrix[aColumn, aRow] = aValue;
			mXCoord[aColumn, aRow] = aX;
			mYCoord[aColumn, aRow] = aY;
		}

		public void SetLine(double aX1, double aY1, double aX2, double aY2)
		{
			mType = eCurveType.ctLine;
			mXCoord[1, 1] = aX1;
			mYCoord[1, 1] = aY1;
			mXCoord[1, 2] = aX2;
			mYCoord[1, 2] = aY2;
		}

		public void SetPoint(double aX, double aY)
		{
			mType = eCurveType.ctPoint;
			mXCoord[1, 1] = aX;
			mYCoord[1, 1] = aY;
		}

		public PointF Interpolate(short aColumnIndex, short aRowIndex)
		{
			PointF result = default(PointF);
			double num = mMatrix[aColumnIndex, aRowIndex];
			checked
			{
				double num2 = ((!mTransposed) ? mMatrix[aColumnIndex + 1, aRowIndex] : mMatrix[aColumnIndex, aRowIndex + 1]);
				double num3 = mCurveParameter.US * mCurveParameterFactor;
				if (unchecked((num3 > num && num3 < num2) || (num3 < num && num3 > num2)))
				{
					if (mTransposed)
					{
						double num4 = (num3 - num) * (mXCoord[aColumnIndex, aRowIndex + 1] - mXCoord[aColumnIndex, aRowIndex]) / (num2 - num) + mXCoord[aColumnIndex, aRowIndex];
						result.Y = (float)mYCoord[aColumnIndex, aRowIndex];
						result.X = (float)num4;
					}
					else
					{
						double num4 = (num3 - num) * (mYCoord[aColumnIndex + 1, aRowIndex] - mYCoord[aColumnIndex, aRowIndex]) / (num2 - num) + mYCoord[aColumnIndex, aRowIndex];
						result.Y = (float)num4;
						result.X = (float)mXCoord[aColumnIndex, aRowIndex];
						if (mCurveID != 7)
						{
						}
					}
				}
				else
				{
					result = default(PointF);
				}
				return result;
			}
		}
	}
}
