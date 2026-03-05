using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechBo
{
	public class PackingType
	{
		public readonly int Index;

		public readonly string TypeName;

		public readonly string SimplyfiedType;

		public readonly string SurfaceCode;

		public bool Active;

		public readonly double Phi;

		public readonly double DefaultNTSM;

		public readonly short IpGroup;

		public readonly double A0;

		public readonly double A;

		public readonly double H1;

		public readonly double H2;

		public readonly double H3;

		public readonly double WeightFactor;

		public readonly double WeightVolume;

		public readonly double Height;

		private readonly double C0_1;

		private readonly double C0_2;

		private readonly double C1_1;

		private readonly double C1_2;

		public readonly string Helptopic;

		public readonly List<double> Thickness;

		public readonly short VdIndex;

		public readonly double HoldupExponent;

		public readonly double Ffm;

		public readonly double Dh;

		public readonly double DryDropFactor;

		public readonly double Aof;

		public readonly double Bof;

		public readonly double MaxCapacity;

		public readonly double MaxPressureDropSi;

		public bool IsRing => IpGroup == 3;

		public double C0 => aIndex switch
		{
			1 => C0_1, 
			2 => C0_2, 
			_ => throw new ApplicationException($"Index {aIndex} out of range"), 
		};

		public double C1 => aIndex switch
		{
			1 => C1_1, 
			2 => C1_2, 
			_ => throw new ApplicationException($"Index {aIndex} out of range"), 
		};

		public string GeneralPackingType
		{
			get
			{
				string typeName = TypeName;
				if (Operators.CompareString(typeName, "CY", TextCompare: false) == 0)
				{
					return "CY64";
				}
				return TypeName;
			}
		}

		public PackingType(short aIndex, bool aActive, string aTypeName, string aSimplyfiedType, string aSurfaceCode, string aHelpTopic, double aPhi, double aNTSM, short aIpGroup, double aA0, double aA, double aH1, double aH2, double aH3, double aWeightFactor, double aWeightVolume, double aHeight, double aCO_1, double aCO_2, double aC1_1, double aC1_2, short aThicknessCount, double[] aThickness, short aVdIndex, double aHoldupExponent, double aFfm, double aDh, double aDryDropFactor, double aAof, double aBof, double aMaxCapacity, double aMaxPressureDropSi)
		{
			Index = aIndex;
			TypeName = aTypeName;
			SimplyfiedType = aSimplyfiedType;
			SurfaceCode = aSurfaceCode;
			Active = aActive;
			Phi = aPhi;
			DefaultNTSM = aNTSM;
			IpGroup = aIpGroup;
			A0 = aA0;
			A = aA;
			H1 = aH1;
			H2 = aH2;
			H3 = aH3;
			WeightFactor = aWeightFactor;
			WeightVolume = aWeightVolume;
			Height = aHeight;
			C0_1 = aCO_1;
			C0_2 = aCO_2;
			C1_1 = aC1_1;
			C1_2 = aC1_2;
			Helptopic = aHelpTopic;
			Thickness = new List<double>();
			checked
			{
				short num = (short)(aThicknessCount - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Thickness.Add(aThickness[num2]);
				}
				VdIndex = aVdIndex;
				HoldupExponent = aHoldupExponent;
				Ffm = aFfm;
				Aof = aAof;
				Bof = aBof;
				MaxCapacity = aMaxCapacity;
				MaxPressureDropSi = aMaxPressureDropSi;
				if (aDh < 0.0)
				{
					Dh = 2.0 / aA0;
				}
				else
				{
					Dh = aDh;
				}
				if (aDryDropFactor < 0.0)
				{
					DryDropFactor = aA;
				}
				else
				{
					DryDropFactor = aDryDropFactor;
				}
			}
		}

		public double A1(double aSheetThickness)
		{
			switch (Index)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 25:
			case 26:
			case 27:
			case 29:
			case 30:
			case 31:
			case 32:
			case 34:
			case 41:
			case 42:
			case 45:
			case 47:
			case 60:
			case 67:
			case 69:
			case 74:
			case 76:
			case 77:
			case 78:
			case 79:
				return 1.0 - A0 * aSheetThickness / 1000.0;
			default:
				return 1.0;
			}
		}

		public double Eps(double aSheetThickness)
		{
			switch (Index)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 25:
			case 26:
			case 27:
			case 29:
			case 30:
			case 31:
			case 32:
			case 34:
			case 41:
			case 42:
			case 45:
			case 47:
			case 60:
			case 67:
			case 74:
			case 76:
			case 77:
			case 78:
			case 79:
				return 1.0 - A0 * aSheetThickness / 1000.0;
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 46:
				return 1.0 - A0 / 2.0 * aSheetThickness / 1000.0;
			case 69:
				return 1.0 - A0 * aSheetThickness / 1000.0 * 1.72;
			default:
				return 1.0;
			}
		}

		public double CorrFactorSigmaVisc(double aSigma, double aViscLiquid, double aLiquidStream, double aRhoLiquid, double aDiameterM)
		{
			double num;
			if (IsRing)
			{
				num = ((aSigma < 3.74) ? (1.000122 * Math.Pow(aSigma / 5.0, 0.07)) : ((!(aSigma > 27.0)) ? 0.98 : (0.02 * (aSigma - 27.0) / 45.0 + 0.98)));
			}
			else if ((Index == 68) | (Index == 19))
			{
				num = ((aSigma < 5.0) ? (0.775 * Math.Pow(aSigma, 0.133)) : ((!(aSigma > 27.0)) ? 0.96 : (0.83616 * Math.Pow(aSigma, 0.0416))));
			}
			else
			{
				if (aSigma < 5.0)
				{
					num = 0.807 * Math.Pow(aSigma, 0.133);
				}
				else if (aSigma > 27.0)
				{
					double num2 = aLiquidStream / aRhoLiquid / (Math.Pow(aDiameterM, 2.0) * Math.PI / 4.0);
					switch (TypeName)
					{
					case "M170.X":
						num = ((!(num2 < 50.0)) ? (1.0 + 0.04 * (aSigma - 27.0) / 45.0) : (1.0 + (0.0 * Math.Pow(num2, 2.0) + 0.000715 * num2 - 0.0059) * (aSigma - 27.0) / 45.0));
						break;
					case "M2X":
						num = 1.193 * Math.Pow(aSigma, -0.052);
						break;
					case "M2Y":
						num = ((!(num2 < 15.0)) ? (1.0 + 0.04 * (aSigma - 27.0) / 45.0) : (1.0 + (-0.0001 * Math.Pow(num2, 2.0) + 0.008135 * num2 - 0.05954) * (aSigma - 27.0) / 45.0));
						break;
					case "M202.Y":
						num = 0.749 * Math.Pow(aSigma, 0.088);
						break;
					case "M250.X":
						if (num2 < 30.0)
						{
							double num3 = 5.555E-05 * aSigma - 0.0015;
							double num4 = -0.0016667000000000001 * aSigma + 1.045;
							num = num3 * num2 + num4;
						}
						else if (num2 < 60.0)
						{
							num = 1.0;
						}
						else if (num2 < 90.0)
						{
							double num3 = -2.9630000000000003E-05 * aSigma + 0.0008;
							double num4 = 0.001778 * aSigma + 0.952;
							num = num3 * num2 + num4;
						}
						else
						{
							double num3 = -2.9630000000000003E-05 * aSigma + 0.0008;
							double num4 = 0.001778 * aSigma + 0.952;
							num = num3 * 90.0 + num4;
						}
						break;
					case "M250.Y":
						num = ((!(num2 < 57.6)) ? 1.0 : (1.0 + (-8E-05 * Math.Pow(num2, 2.0) + 0.0055 * num2 - 0.0514) * (aSigma - 27.0) / 45.0));
						break;
					case "M252.Y":
						num = ((!(num2 < 48.0)) ? (1.0 + 0.04 * (aSigma - 27.0) / 45.0) : (1.0 + (-2.7700000000000002E-05 * Math.Pow(num2, 2.0) + 0.002673 * num2 - 0.02445) * (aSigma - 27.0) / 45.0));
						break;
					case "M350.X":
						if (num2 < 60.0)
						{
							num = 0.845 * Math.Pow(aSigma, 0.051);
						}
						else if (num2 < 90.0)
						{
							num = 0.845 * Math.Pow(aSigma, 0.051);
							double num3 = 6.7333E-05 * aSigma - 0.00182;
							double num4 = -0.00404 * aSigma + 0.10908;
							num -= num3 * num2 + num4;
						}
						else
						{
							num = 0.845 * Math.Pow(aSigma, 0.051);
							double num3 = 6.7333E-05 * aSigma - 0.00182;
							double num4 = -0.00404 * aSigma + 0.10908;
							num -= num3 * 90.0 + num4;
						}
						break;
					case "M350.Y":
						num = ((!(num2 < 15.0)) ? (1.0 + 0.04 * (aSigma - 27.0) / 45.0) : (1.0 + (-0.0001 * Math.Pow(num2, 2.0) + 0.008135 * num2 - 0.05954) * (aSigma - 27.0) / 45.0));
						break;
					case "M352.Y":
						num = ((!(num2 < 45.0)) ? (1.0 + 0.06 * (aSigma - 27.0) / 45.0) : (1.0 + (-1.8700000000000004E-05 * Math.Pow(num2, 2.0) + 0.003281 * num2 - 0.0498) * (aSigma - 27.0) / 45.0));
						break;
					case "M452.Y":
					{
						double num3 = 0.000148148 * aSigma - 0.004;
						double num4 = -0.0022963000000000003 * aSigma + 1.0621;
						num = ((!(num2 < 5.0)) ? ((!(num2 < 20.0)) ? (num3 * 20.0 + num4) : (num3 * num2 + num4)) : (num3 * 5.0 + num4));
						break;
					}
					case "M500.Y":
						num = ((!(num2 < 16.0)) ? (1.0 + 0.06 * (aSigma - 27.0) / 45.0) : (1.0 + (0.0 * Math.Pow(num2, 2.0) + 0.0051 * num2 - 0.0212) * (aSigma - 27.0) / 45.0));
						break;
					case "M602.Y":
						if (num2 < 40.0)
						{
							double num3 = 5.5556000000000008E-05 * aSigma - 0.0015;
							double num4 = -0.001111 * aSigma + 1.03;
							num = num3 * num2 + num4;
						}
						else
						{
							double num3 = 5.5556000000000008E-05 * aSigma - 0.0015;
							double num4 = -0.001111 * aSigma + 1.03;
							num = num3 * 40.0 + num4;
						}
						break;
					case "M752.Y":
						if (num2 < 15.0)
						{
							double num3 = 0.00033333 * aSigma - 0.0072;
							double num4 = -0.004 * aSigma + 1.108;
							num = num3 * num2 + num4;
						}
						else if (num2 < 35.0)
						{
							num = 1.0;
						}
						else if (num2 < 90.0)
						{
							double num3 = 3.6360000000000004E-05 * aSigma - 0.00098;
							double num4 = -0.001273 * aSigma + 1.03436;
							num = num3 * num2 + num4;
						}
						else
						{
							double num3 = 3.6360000000000004E-05 * aSigma - 0.00098;
							double num4 = -0.001273 * aSigma + 1.03436;
							num = num3 * 90.0 + num4;
						}
						break;
					case "MCC-2":
						num = 0.845 * Math.Pow(aSigma, 0.051);
						break;
					case "MCC-3":
						num = 0.845 * Math.Pow(aSigma, 0.051);
						break;
					case "AYPlus DC":
						num = 0.845 * Math.Pow(aSigma, 0.051);
						break;
					case "OF-C.36":
						num = 1.012 - 0.000444 * aSigma;
						break;
					case "KSP11":
						num = 1.0;
						break;
					default:
						num = 0.845 * Math.Pow(aSigma, 0.051);
						break;
					}
				}
				else
				{
					num = 1.0;
				}
				if ((Index == 72) | (Index == 73) | (Index == 75))
				{
					num = 1.0;
				}
			}
			double num5 = ((!(aViscLiquid > 1.0)) ? 1.0 : (1.0 / Math.Pow(aViscLiquid, 0.0241)));
			num *= num5;
			if ((Index == 76) | (Index == 77))
			{
				num = Math.Pow(aSigma / 72.0, 0.068) * Math.Pow(aViscLiquid / 1.0, -0.014) * Math.Pow(aRhoLiquid / 1000.0, -0.068);
			}
			return num;
		}

		public short ConstructionTypeCode(double aDiameterM)
		{
			short result;
			if (aDiameterM <= 0.3)
			{
				switch (Index)
				{
				case 25:
				case 26:
				case 27:
				case 31:
				case 32:
				case 44:
					result = 33;
					break;
				default:
					result = 4;
					break;
				}
			}
			else if (aDiameterM < 0.8)
			{
				switch (Index)
				{
				case 25:
				case 26:
				case 27:
				case 31:
				case 32:
				case 44:
					result = 33;
					break;
				case 15:
				case 16:
				case 17:
				case 34:
					result = (short)((!(aDiameterM >= 0.555)) ? 1 : 2);
					break;
				default:
					result = 1;
					break;
				}
			}
			else
			{
				switch (Index)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 23:
				case 24:
				case 34:
				case 41:
				case 42:
				case 45:
				case 47:
				case 69:
					result = 6;
					break;
				case 18:
				case 19:
				case 29:
				case 30:
				case 67:
				case 68:
					result = 3;
					break;
				case 25:
				case 26:
				case 27:
				case 31:
				case 32:
				case 44:
					result = 35;
					break;
				case 22:
					result = 1;
					break;
				default:
					result = 2;
					break;
				}
			}
			int index = Index;
			if (index == 28 || index == 33 || index == 43)
			{
				result = 41;
			}
			return result;
		}
	}
}
