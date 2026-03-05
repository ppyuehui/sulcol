using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	public class CDataTableInBitmapValueRow
	{
		private Collection mValues;

		private string mDescription;

		private double mDescriptionColumnWidth;

		private double mValueColumnWidth;

		private string mFontName;

		private string mDescriptionBold;

		public string Description
		{
			get
			{
				return mDescription;
			}
			set
			{
				mDescription = value;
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

		public Collection Values => mValues;

		public double DescriptionColumnWidth
		{
			get
			{
				return mDescriptionColumnWidth;
			}
			set
			{
				mDescriptionColumnWidth = value;
			}
		}

		public double ValueColumnWidth
		{
			get
			{
				return mValueColumnWidth;
			}
			set
			{
				mValueColumnWidth = value;
			}
		}

		public void AddRowToBitmap(Graphics aGraphics, double aStartX, double aBaseYPosition, int aRowNumber, float aRowSpacing)
		{
			if ((mDescriptionColumnWidth == -1.0) | (mValueColumnWidth == -1.0))
			{
				Interaction.MsgBox("Please set the Description Column-Width and the Value Column-Width.");
				return;
			}
			FontStyle style = (FontStyle)Conversions.ToInteger(Interaction.IIf(Conversions.ToBoolean(mDescriptionBold), FontStyle.Bold, FontStyle.Regular));
			Font font = new Font(mFontName, 9f, style);
			double num = aBaseYPosition + (double)((float)aRowNumber * aGraphics.MeasureString(mDescription, font).Height) + (double)((float)checked(aRowNumber - 1) * aRowSpacing);
			short num2 = 0;
			aGraphics.DrawString(mDescription, font, Brushes.Black, (float)aStartX, (float)num);
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mValues.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
					style = (FontStyle)Conversions.ToInteger(Interaction.IIf(ValueHasError(RuntimeHelpers.GetObjectValue(objectValue)), FontStyle.Bold, FontStyle.Regular));
					font = new Font(mFontName, 9f, style);
					double num3 = aStartX + mDescriptionColumnWidth + (double)num2 * mValueColumnWidth;
					switch (Versioned.TypeName(RuntimeHelpers.GetObjectValue(objectValue)))
					{
					case "CValue":
					case "CBoolValue":
					case "CIntegerValue":
					case "CStringValue":
					case "String":
					case "Integer":
					case "Double":
					case "Single":
					case "Short":
						aGraphics.DrawString(objectValue.ToString(), font, Brushes.Black, (float)num3, (float)num);
						break;
					default:
						aGraphics.DrawString("--", font, Brushes.Black, (float)num3, (float)num);
						break;
					}
					num2 = checked((short)(num2 + 1));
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

		private bool ValueHasError(object aValue)
		{
			bool result = false;
			switch (Versioned.TypeName(RuntimeHelpers.GetObjectValue(aValue)))
			{
			case "CValue":
			case "CBoolValue":
			case "CIntegerValue":
			case "CStringValue":
			{
				object left = NewLateBinding.LateGet(aValue, null, "State", new object[0], null, null, null);
				if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, ErrorState.esError, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, ErrorState.esWarning, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					result = true;
				}
				break;
			}
			}
			return result;
		}

		private void ClassInitialize()
		{
		}

		public CDataTableInBitmapValueRow(float aDescriptionColumnWidth = -1f, float aValueColumnWidth = -1f, string aFontName = "Arial", bool aDescriptionInBold = true)
		{
			mValues = new Collection();
			mDescriptionColumnWidth = aDescriptionColumnWidth;
			mValueColumnWidth = aValueColumnWidth;
			mFontName = aFontName;
			mDescriptionBold = Conversions.ToString(aDescriptionInBold);
		}

		protected override void Finalize()
		{
			mValues = null;
			base.Finalize();
		}
	}
}
