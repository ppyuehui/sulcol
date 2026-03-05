using System;
using Microsoft.VisualBasic;

namespace Sulzer.Sultech.SultechBo
{
	internal class Beam
	{
		private class CaseData
		{
			public int numberOfBeams;

			public double beamDistanceInM;

			public double beamHeightInCm;

			public double beamWidthInCm;

			public double beamSheetThicknessInCm;

			public double beamWeight;

			public double tsbWeight;

			public double totWeightb;

			public double maxStress;

			public double tsWeight;

			public double tsbProfHeight;

			public double tsbSheetThickness;
		}

		private double mDiameterInM;

		private double mWeightLoad;

		private double mAllowedStress;

		private CaseData mOptimisedData;

		public double Diameter
		{
			get
			{
				return mDiameterInM * 1000.0;
			}
			set
			{
				mDiameterInM = value / 1000.0;
				Calculate();
			}
		}

		public double DiameterInM
		{
			get
			{
				return mDiameterInM;
			}
			set
			{
				mDiameterInM = value;
				Calculate();
			}
		}

		public double WeightLoad
		{
			get
			{
				return mWeightLoad;
			}
			set
			{
				mWeightLoad = value;
				Calculate();
			}
		}

		public double AllowedStress
		{
			get
			{
				return mAllowedStress;
			}
			set
			{
				mAllowedStress = value;
				Calculate();
			}
		}

		internal double MaxStress => mOptimisedData.maxStress;

		internal int BeamQty => mOptimisedData.numberOfBeams;

		internal double BeamDistance => mOptimisedData.beamDistanceInM * 1000.0;

		internal double BeamHeight => mOptimisedData.beamHeightInCm * 10.0;

		internal double BeamWidth => mOptimisedData.beamWidthInCm * 10.0;

		internal double BeamSheetThickness => mOptimisedData.beamSheetThicknessInCm * 10.0;

		internal double BeamWeight => mOptimisedData.beamWeight;

		internal double WeightTs => mOptimisedData.tsbWeight;

		internal double WeightTsb => mOptimisedData.tsbWeight;

		internal double TSBProfHeight => mOptimisedData.tsbProfHeight;

		internal double TSBsheetThickness => mOptimisedData.tsbSheetThickness;

		public Beam(double aDiameterInM, double aWeightLoad, double aAllowedStress)
		{
			Calculate(aDiameterInM, aWeightLoad, aAllowedStress);
		}

		internal void Calculate(double aDiameterInM, double aWeightLoad, double aAllowedStress)
		{
			mWeightLoad = aWeightLoad;
			mDiameterInM = aDiameterInM;
			mAllowedStress = aAllowedStress;
			Calculate();
		}

		private void Calculate()
		{
			CaseData[] array = new CaseData[21];
			int num = 0;
			checked
			{
				do
				{
					array[num] = new CaseData();
					array[num].numberOfBeams = num;
					num++;
				}
				while (num <= 20);
				int num2 = (int)Math.Round(mDiameterInM / 4.0) - 1;
				if (num2 > 20)
				{
					num2 = 20;
				}
				if (num2 < 1)
				{
					num2 = 1;
				}
				int num3 = (int)Math.Round(mDiameterInM / 1.5) - 1;
				if (num3 > 20)
				{
					num3 = 20;
				}
				if (num3 < 1)
				{
					num3 = 1;
				}
				int num4 = num2;
				int num5 = num3;
				for (int i = num4; i <= num5; i++)
				{
					calcBeam(array[i], mDiameterInM, mWeightLoad, mAllowedStress);
				}
				num = -1;
				int num6 = num2;
				int num7 = num3;
				for (int i = num6; i <= num7; i++)
				{
					if (i > num2 && array[i].totWeightb < array[i - 1].totWeightb)
					{
						num = i;
						break;
					}
				}
				if (num == -1)
				{
					num = num3;
				}
				mOptimisedData = array[num];
			}
		}

		private static void calcBeam(CaseData aData, double aDiameter, double aWeightLoad, double aAllowedStress)
		{
			double num = aAllowedStress / 1.5;
			CaseData caseData = aData;
			caseData.maxStress = 500.0;
			caseData.beamSheetThicknessInCm = 0.4;
			caseData.beamHeightInCm = 20.0;
			checked
			{
				caseData.beamDistanceInM = aDiameter / (double)(caseData.numberOfBeams + 1);
				while (caseData.maxStress > num)
				{
					CaseData caseData2 = caseData;
					caseData2.beamHeightInCm += 1.0;
					double beamHeightInCm = caseData.beamHeightInCm;
					if (beamHeightInCm < 30.0)
					{
						caseData.beamSheetThicknessInCm = 0.4;
					}
					else if (beamHeightInCm >= 30.0 && beamHeightInCm <= 60.0)
					{
						caseData.beamSheetThicknessInCm = 0.6;
					}
					else
					{
						caseData.beamSheetThicknessInCm = 1.0;
					}
					caseData.beamWidthInCm = 2.0 * Conversion.Int(caseData.beamHeightInCm / 12.0);
					double num2 = BLMomentofInertia(aData) / (caseData.beamHeightInCm / 2.0);
					double num3 = Math.Pow(aDiameter, 2.0) * 3.1415 / 4.0 / (double)(2 * caseData.numberOfBeams);
					double num4 = aWeightLoad * num3 / aDiameter * 1000.0;
					double num5 = Math.Pow(aDiameter, 2.0) * num4 / 8.0;
					caseData.maxStress = num5 / 100.0 / num2 * 100.0;
				}
				caseData.beamWeight = BLweight(aData, aDiameter);
				caseData.tsWeight = TSweight(caseData.beamDistanceInM, aWeightLoad, num, aDiameter);
				caseData.tsbWeight = TSBweight(aData, aWeightLoad, num, aDiameter);
				caseData.totWeightb = caseData.beamWeight + caseData.tsbWeight;
				caseData = null;
			}
		}

		private static double BLMomentofInertia(CaseData aData)
		{
			double[] array = new double[4];
			double[] array2 = new double[4];
			double[] array3 = new double[4];
			double[] array4 = new double[4];
			checked
			{
				double num = (int)Math.Round(aData.beamHeightInCm / 60.0) * 10;
				double num2 = 2.0 * aData.beamSheetThicknessInCm;
				array[0] = aData.beamWidthInCm * aData.beamSheetThicknessInCm;
				array[1] = num2 * (num - aData.beamSheetThicknessInCm);
				array2[0] = aData.beamWidthInCm * Math.Pow(aData.beamSheetThicknessInCm, 3.0) / 12.0;
				array2[1] = num2 * Math.Pow(num - aData.beamSheetThicknessInCm, 3.0) / 12.0;
				array4[0] = (aData.beamHeightInCm - aData.beamSheetThicknessInCm) / 2.0;
				array4[1] = (aData.beamHeightInCm - num - aData.beamSheetThicknessInCm) / 2.0;
				int num3 = 0;
				do
				{
					array3[num3] = Math.Pow(array4[num3], 2.0) * array[num3] + array2[num3];
					num3++;
				}
				while (num3 <= 1);
				return 2.0 * (array3[0] + array3[1]);
			}
		}

		private static int BLweight(CaseData aData, double aDiameter)
		{
			double num = aData.beamHeightInCm / 60.0 * 10.0;
			double num2 = 2.0 * aData.beamSheetThicknessInCm;
			double num3 = 2.0 * num * num2 / 100.0 * 7.85 * 10.0;
			double num4 = 2.0 * aData.beamSheetThicknessInCm / 10.0 * aData.beamWidthInCm / 10.0 * aDiameter * 10.0;
			checked
			{
				double num5 = (int)Math.Round(aDiameter * 100.0 / ((aData.beamHeightInCm - 4.0) / Math.Tan(1.0471666666666666)));
				double num6 = num5 * (aData.beamHeightInCm - 4.0) / Math.Sin(1.0471666666666666) / 10.0 * aData.beamWidthInCm / 10.0 * aData.beamSheetThicknessInCm / 10.0 * 7.85 * 2.0;
				double num7 = aDiameter / 2.0 * 1.7724277136176809;
				return (int)Math.Round((double)(aData.numberOfBeams * (int)Math.Round(10.0 * ((num3 + num4) * num7 + num6))) / 10.0);
			}
		}

		private static double TSweight(double aBeamDistance, double aWeightLoad, double aStress, double aDiameter)
		{
			double[] array = new double[6] { 0.0, 40.0, 60.0, 80.0, 100.0, 150.0 };
			double[] array2 = new double[6] { 0.0, 8.0, 10.0, 10.0, 10.0, 10.0 };
			double[] array3 = new double[6];
			double[] array4 = new double[6];
			int num = 1;
			checked
			{
				do
				{
					array4[num] = array[num] / 100.0 * array2[num] / 100.0 * 10.0 * 7.85;
					array3[num] = 2.0 * array2[num] / 10.0 * Math.Pow(array[num] / 10.0, 3.0) / 12.0;
					num++;
				}
				while (num <= 5);
				double num2 = 0.5;
				num = 1;
				do
				{
					double num3 = aWeightLoad * num2 * 1000.0;
					double num4 = 0.0625 * num3 * Math.Pow(aBeamDistance, 2.0) * array[num] / 1000.0 / array3[num] * 100.0;
					if (num4 < aStress)
					{
						break;
					}
					if (unchecked(num == 5 && num4 > aStress))
					{
						int num5 = 1;
						do
						{
							num2 -= 0.1;
							num3 = aWeightLoad * num2 * 1000.0;
							num4 = 0.0625 * num3 * Math.Pow(aBeamDistance, 2.0) * array[num] / 1000.0 / array3[num] * 100.0;
							if (num4 < aStress)
							{
								num--;
								break;
							}
							num5++;
						}
						while (num5 <= 3);
					}
					num++;
				}
				while (num <= 5);
				double num6 = aDiameter * 0.88600225733346749;
				int num7 = (int)Math.Round(num6 / num2) - 1;
				double num8 = default(double);
				return num6 * (double)num7 * 2.0 * num8;
			}
		}

		private static double TSBweight(CaseData aData, double aLoad, double aStress, double aDiameter)
		{
			double[] array = new double[7] { 0.0, 147.0, 147.0, 184.0, 184.0, 247.0, 247.0 };
			double[] array2 = new double[7] { 0.0, 95.0, 160.0, 190.0, 320.0, 460.0, 720.0 };
			double[] array3 = new double[7] { 0.0, 4.7, 7.1, 5.8, 8.7, 7.8, 11.6 };
			int[] array4 = new int[7] { 0, 2, 3, 2, 3, 2, 3 };
			double num = aLoad * 0.27 * 1000.0;
			int num2 = 1;
			double num4 = default(double);
			do
			{
				double num3 = 0.0625 * num * Math.Pow(aData.beamDistanceInM, 2.0) * array[num2] / 1000.0 / array2[num2] * 100.0;
				if (num3 < aStress)
				{
					num4 = array3[num2];
					aData.tsbProfHeight = array[num2];
					aData.tsbSheetThickness = array4[num2];
					break;
				}
				num2 = checked(num2 + 1);
			}
			while (num2 <= 6);
			double num5 = aDiameter * 0.88600225733346749;
			double num6 = num5 / 0.27 - 1.0;
			return num5 * num6 * num4;
		}
	}
}
