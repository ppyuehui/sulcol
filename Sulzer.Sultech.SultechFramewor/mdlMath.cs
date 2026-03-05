using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	[StandardModule]
	internal sealed class mdlMath
	{
		public static double CircleArea(double aRadius)
		{
			return Math.PI * aRadius * aRadius;
		}

		public static double ChordLength(double aRadius, double aDistanceFromWall)
		{
			double num = (2.0 * aRadius - aDistanceFromWall) * aDistanceFromWall;
			if (num > 0.0)
			{
				return 2.0 * Math.Sqrt(num);
			}
			return 0.0;
		}

		private static double Sector(double aRadius, double aChord)
		{
			return Math.Asin(aChord / 2.0 / aRadius) * aRadius * aRadius;
		}

		private static double Triangle(double aRadius, double aChord)
		{
			double num = Cathetus(aRadius, aChord / 2.0);
			return aChord * num / 2.0;
		}

		public static double Segment(double aRadius, double aChord)
		{
			double num = 2.0 * Math.Asin(aChord / 2.0 / aRadius);
			return aRadius * aRadius / 2.0 * (num - Math.Sin(num));
		}

		public static double SegmentFromHeight(double aRadius, double aHeight)
		{
			double aChord = ChordLength(aRadius, aHeight);
			double num = Segment(aRadius, aChord);
			if (aHeight > aRadius)
			{
				return CircleArea(aRadius) - num;
			}
			return num;
		}

		public static double StripArea(double aRadius, double aSmallerHeight, double aBiggerHeight)
		{
			if (aSmallerHeight > aBiggerHeight)
			{
				return 0.0;
			}
			return SegmentFromHeight(aRadius, aBiggerHeight) - SegmentFromHeight(aRadius, aSmallerHeight);
		}

		public static double Cathetus(double aHypotenuse, double aCathetus)
		{
			double num = aHypotenuse * aHypotenuse - aCathetus * aCathetus;
			if (num > 0.0)
			{
				return Math.Sqrt(num);
			}
			return 0.0;
		}

		public static double Hypothenuse(double aCathetus1, double aCathetus2)
		{
			return Math.Sqrt(aCathetus1 * aCathetus1 + aCathetus2 * aCathetus2);
		}

		public static double NearestValueInArray(double[] aValues, double aOriginalValue)
		{
			double num = 9999999.0;
			double result = default(double);
			foreach (double num2 in aValues)
			{
				double num3 = Math.Abs(aOriginalValue - num2);
				if (num3 < num)
				{
					num = num3;
					result = num2;
					if (num3 == 0.0)
					{
						break;
					}
				}
			}
			return result;
		}
	}
}
