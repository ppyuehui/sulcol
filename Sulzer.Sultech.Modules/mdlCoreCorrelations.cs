using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	internal sealed class mdlCoreCorrelations
	{
		public static double AD;

		public static double AT;

		public const double GG = 32.174;

		public static double Min_FPL;

		public static double Froth_Hgt_Percent;

		public static double Cntr_Pan_Wid;

		public static double SD_Pan_Wid;

		public static double OC_Pan_Wid;

		public static string float_position;

		public static short NPass;

		public static float Openings;

		public static double Liqrate;

		public static double Vaprate;

		public static double Rhov1;

		public static double Viscl;

		public static double Rhol1;

		public static double Viscv;

		public static double Surf;

		public static double SysFac;

		public static string Type_Device;

		public static string Type_Downcomer;

		public static string Type_Weir;

		public static string Type_Material;

		public static double diam;

		public static double TThick;

		public static double Dist_Dncmr;

		public static double Lift_Opening;

		public static double SDTop_W;

		public static double SDBtm_W;

		public static double SD_Pan;

		public static double SD_How;

		public static double SD_Hiw;

		public static double SD_Bw;

		public static double SD_CLD;

		public static short OC_Rad;

		public static short SD_Rad;

		public static short Cntr_Rad;

		public static double Cntr_Pan;

		public static double CntrTop_W;

		public static double CntrBtm_W;

		public static double Cntr_How;

		public static double Cntr_Bw;

		public static double Cntr_Hiw;

		public static double Cntr_CLD;

		public static double OC_Pan;

		public static double OCTop_W;

		public static double OCBtm_W;

		public static double OC_How;

		public static double OC_Bw;

		public static double OC_Hiw;

		public static double OC_CLD;

		public static double swlt_full;

		public static double cwlt_full;

		public static double swlb_full;

		public static double cwlb_full;

		public static double swlt_pick;

		public static double swlb_blank;

		public static double cwlt_pick;

		public static double cwlb_blank;

		public static double owlt_in_pick;

		public static double owlt_out_pick;

		public static double owlb_in_blank;

		public static double owlb_out_blank;

		public static double owlt_in_full;

		public static double owlt_out_full;

		public static double owlb_in_eff;

		public static double owlb_out_eff;

		public static double owlt_in_eff;

		public static double owlt_out_eff;

		public static double owlb_in_full;

		public static double owlb_out_full;

		public static double Crest;

		public static double GasHead;

		public static double GasHead_PressureDrop;

		public static double BubCap_Fld;

		public static double TotalTrayPressDrop_psi;

		public static double TotalTrayPressDrop_H20;

		public static double TrayDeckHoldup;

		public static double DowncomerHoldup;

		public static double Slot_Height_Bubcap;

		public static double TotalTrayHoldup;

		public static double[] Panel_Weir_Length = new double[5];

		public static double[] Deck_Panel_Width = new double[5];

		public static double[] Deck_Area = new double[5];

		public static double[] VL_Ratio = new double[5];

		public static double[] Clearance_Area = new double[5];

		public static double[] Weeping = new double[5];

		public static double[] Vib_Factor = new double[5];

		private static double[] UseFullCap_L = new double[5];

		private static double[] UseFullCap_LV = new double[5];

		public static double SVG_FLD;

		public static double[] Pct_Vap_Flow = new double[5];

		public static double[] JetFlood = new double[5];

		public static short Vapor_Tunnels;

		public static double Flow_Through_OC_Vapor_Tunnel;

		public static double Float_Percent;

		public static double Max_DCVel_DRS;

		public static double Max_DCVel_ET;

		public static double Dist_Dncmr_Btm;

		public static double[] Vel_Under_Downcomer = new double[5];

		public static double[] VSF_VSFmin = new double[5];

		public static short[] No_rows = new short[5];

		public static double UC1;

		public static double Slot_Area_1;

		public static double[] Downcomer_Pct_Top_Area = new double[4];

		public static double[] Bottom_to_Top_Area_Pct = new double[4];

		public static double ts;

		public static double[] Dncmr_Depth = new double[4];

		private static bool Flag_Dist_Ratio;

		public static double A_Cntr_Top;

		public static double A_SD_Top;

		public static double A_OCntr_Top;

		private static double A_SD_Btm;

		private static double A_Cntr_Btm;

		public static double A_Center_Btm;

		public static double A_OCntr_Btm;

		public static double A_Side_Btm;

		public static double A_OffCenter_Btm;

		private static double BW_Center_Btm;

		private static double BW_Side_Btm;

		private static double BW_OffCenter_Btm;

		public static double Vrate_in;

		public static double HiFi_FLD;

		public static double Lrate_in;

		public static double varCoreSBW_B;

		public static double varCoreSBW_S;

		public static double varCoreSBW_A;

		public static float coreSWEPTBACK;

		public static double physicalSideSweptBackInInches;

		public static float pkgtray_index;

		private static double Valve_Metal_Density;

		public static double VALVE_THICKNESS;

		public static double LIGHT_THICKNESS;

		public static double FRACTION_LIGHT;

		public static short Outboard_Clearance_Blanking;

		public static double Valve_Density;

		public static double DC_Clear_Liquid;

		public static float DC_Clear_Liquid_Percent;

		public static double Distribution_Ratio;

		public static bool SteparcDesign;

		public static bool ConstrictionFactorBelowMinimum;

		public static bool ExtremeDCSloping;

		public static double Riser_Area;

		public static double Annular_Area;

		public static double Reversal_Area;

		public static double Zero_Seal_Delta_P;

		public static double Slot_Area_Each;

		public static double Area_Cap_Field;

		public static double Area_Between_Caps;

		public static double BubCap_Pitch;

		public static double BubCap_Row_Spacing;

		public static double dist_Cntr_Top;

		public static double dist_SD_Top;

		public static double First_Row_Space;

		public static double CapID;

		public static double Cap_Hgt;

		public static double CapOD;

		public static double RiserID;

		public static float NewDCBackup;

		public static double NewAlphaDC;

		public static double NewAlphaDCexit;

		public static double[] NewAlphaDCexitPerDC = new double[4];

		public static float NewPctStack;

		public static double[] alphaDCexit_new = new double[4];

		public static double New_DC_Clear_Liquid;

		public static float New_DC_Clear_Liquid_Percent;

		public static float[] New_Downcomer_Stackup = new float[4];

		public static float[] New_Percent_Stackup = new float[4];

		public static string Downcomer_Design;

		public static float Confac_top;

		public static float Confac_btm;

		public static float[] Corrected_Clear_Liquid = new float[4];

		public static double A_SPOUT_OFFCTR;

		public static double A_SPOUT_SIDE;

		public static double A_SPOUT_CENTER;

		public static double A_SPOUT;

		public static double Pkg_Top_width;

		public static double Pkg_Btm_width;

		public static void Area2(double diam, double d, ref double a1, ref short Sign, ref double BW, ref double perimeter)
		{
			Sign = 0;
			double num = diam / 2.0;
			double num2 = Math.Abs(d);
			if (d == 0.0)
			{
				Sign = 1;
				a1 = Math.PI * Math.Pow(diam, 2.0) / 8.0;
				BW = diam;
				perimeter = Math.PI * diam / 2.0;
			}
			else
			{
				Sign = checked((short)Math.Round(num2 / d));
				double num3;
				if (num2 > num)
				{
					a1 = 1E-05;
					num3 = 1E-05;
				}
				else
				{
					num3 = Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num2, 2.0));
					a1 = Math.Pow(num, 2.0) * Math.Atan(num3 / num2) - num2 * num3;
				}
				BW = 2.0 * num3;
				perimeter = diam * Math.Atan(num3 / num2);
			}
			a1 /= 144.0;
		}

		private static void Center_area(double diam, ref double center, double dist, ref double BW, ref double pdc)
		{
			double d = 0.0 - dist;
			area(diam, d, dist, ref center, ref pdc);
			BW = 4.0 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(dist, 2.0));
		}

		private static void OC_area(double diam, ref double ocarea, double Dist_Dncmr, double width, ref double BW1, ref double BW2, ref double pdc)
		{
			double num = diam / 2.0 - Dist_Dncmr - width / 2.0;
			double num2 = diam / 2.0 - Dist_Dncmr + width / 2.0;
			area(diam, num, num2, ref ocarea, ref pdc);
			BW1 = 2.0 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(num, 2.0));
			BW2 = 2.0 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(num2, 2.0));
		}

		public static void area(double diam, double D1, double d2, ref double area3, ref double pdc)
		{
			double a = default(double);
			short Sign = default(short);
			double BW = default(double);
			double perimeter = default(double);
			Area2(diam, D1, ref a, ref Sign, ref BW, ref perimeter);
			double a2 = default(double);
			short Sign2 = default(short);
			double BW2 = default(double);
			double perimeter2 = default(double);
			Area2(diam, d2, ref a2, ref Sign2, ref BW2, ref perimeter2);
			double num = Math.PI * Math.Pow(diam, 2.0) / 576.0;
			if (Sign == Sign2)
			{
				area3 = Math.Abs(a - a2);
				pdc = Math.Abs(perimeter - perimeter2) + BW + BW2;
			}
			else
			{
				area3 = num - a - a2;
				pdc = Math.PI * diam - perimeter - perimeter2 + BW + BW2;
			}
		}

		private static void Sieve_weep(double fp, double DelRho, double Dp, double Ub, double GPM, double HOW, ref double LHead, double Slot_Area, double PWL, double Deck_A, double Deck_PW, ref double Weep)
		{
			Weep = 0.0;
			double alpha = default(double);
			double HS = default(double);
			double Delp = default(double);
			double Froth_Hgt = default(double);
			switch (Type_Device)
			{
			case "SIEVE":
			{
				Weep = 0.0;
				if (LHead < 0.0)
				{
					LHead = 0.0;
				}
				double num5 = 14.5 * (Math.Pow(fp, 1.44) / Math.Pow(Rhov1, 0.5)) * Math.Pow(DelRho / Rhov1, 0.094) * Math.Pow(Dp / TThick, -0.22) * Math.Pow(Rhol1 * LHead, 0.144);
				if (num5 < Ub)
				{
					return;
				}
				short num6 = 0;
				double num8;
				do
				{
					num6 = checked((short)(num6 + 1));
					double num7 = num5;
					double gpm = GPM * num5 / Ub;
					Colwell(HOW, num7, fp, ref alpha, ref HS, gpm, PWL, DelRho, 1.0 / (double)NPass, ref Delp, ref mdlCoreCorrelations.GasHead, ref Froth_Hgt, Dp, TThick);
					num5 = 14.5 * (Math.Pow(fp, 1.44) / Math.Pow(Rhov1, 0.5)) * Math.Pow(DelRho / Rhov1, 0.094) * Math.Pow(Dp / TThick, -0.22) * Math.Pow(Rhol1 * HS, 0.144);
					num8 = Math.Abs(1.0 - num7 / num5);
				}
				while (num8 >= 0.001 && num6 < 150);
				if (num5 < Ub)
				{
					return;
				}
				double num9 = HS;
				double num3 = ((!(Ub / num5 < 0.5)) ? (0.1 * GPM / Slot_Area) : ((0.5 - 0.8 * Ub / num5) * GPM / Slot_Area));
				num6 = 0;
				double Delp2 = default(double);
				double GasHead = default(double);
				double num4;
				do
				{
					num6 = checked((short)(num6 + 1));
					num4 = num3 * Slot_Area;
					double gpm = GPM - num4;
					if (gpm <= 0.0)
					{
						Weep = 100.0;
						return;
					}
					Colwell(HOW, Ub, fp, ref alpha, ref HS, gpm, PWL, DelRho, 1.0 / (double)NPass, ref Delp2, ref GasHead, ref Froth_Hgt, Dp, TThick);
					double num10 = gpm / (HS * (144.0 * Deck_A / Deck_PW));
					num5 = 14.5 * (Math.Pow(fp, 1.44) / Math.Pow(Rhov1, 0.5)) * Math.Pow(DelRho / Rhov1, 0.094) * Math.Pow(Dp / TThick, -0.22) * Math.Pow(Rhol1 * num9, 0.144);
					double num11 = HS / alpha - Delp2;
					if (num11 < 0.0)
					{
						num11 = 0.001;
					}
					double num12 = Math.Pow(64.348 * num11, 0.5) * (1.0 - Math.Pow(Ub / num5, 0.5));
					num12 = num12 * 94.6 * Math.Pow(alpha, 2.0) * Math.Exp(-0.043 * num10 * Dp / TThick);
					num8 = Math.Abs(1.0 - num12 / num3);
					num3 *= Math.Pow(num12 / num3, 0.9);
				}
				while (num8 >= 0.01 && num6 < 100);
				num4 = num3 * Slot_Area;
				Weep = 100.0 * num4 / GPM;
				break;
			}
			case "BDH":
			case "BDP":
			{
				double x = Vaprate / (Rhov1 * 3600.0) / Slot_Area * Math.Sqrt(Rhov1 / DelRho);
				Weep = 1.55 / Math.Pow(x, 2.0);
				break;
			}
			case "RV-1":
			case "RV-4":
			case "SNAP-IN":
			{
				double x = Vaprate / (Rhov1 * 3600.0) / Slot_Area * Math.Sqrt(Rhov1 / DelRho);
				Weep = 1.6 / Math.Pow(x, 2.0);
				break;
			}
			case "MVG":
			case "MMVG":
			case "SVG":
			case "LVG":
			{
				Colwell(HOW, Ub, fp, ref alpha, ref HS, GPM, PWL, DelRho, 1.0 / (double)NPass, ref Delp, ref mdlCoreCorrelations.GasHead, ref Froth_Hgt, Dp, TThick);
				double num = 0.373 * (Rhov1 / DelRho) * Math.Pow(Ub / fp, 2.0) / HS;
				double num2 = ((Dp < 0.1875) ? 5.5 : ((Dp < 0.3) ? (40.0 * Dp + 13.0) : ((Dp < 0.55) ? 1.0 : ((!(Dp < 0.67)) ? 0.6 : (-1.22 * Dp + 1.36)))));
				double num3 = ((!(num < 0.2)) ? (1.841 / Math.Pow(num, 1.533)) : (29.45 / Math.Pow(num, 0.5) - 44.18));
				double num4 = num3 * num2 * Slot_Area;
				Weep = 100.0 * num4 / GPM;
				break;
			}
			default:
				Weep = 0.0;
				break;
			}
			if (Weep > 100.0)
			{
				Weep = 100.0;
			}
		}

		private static void Colwell(double HOW, double Ub, double fp, ref double alpha, ref double HS, double gpm8, double PWL, double DelRho, double SF, ref double Delp, ref double GasHead, ref double Froth_Hgt, double Dp, double TThick)
		{
			double num = 2.0;
			if (HS > 0.0)
			{
				num = HS;
			}
			short num2 = 0;
			double num9;
			do
			{
				num2 = checked((short)(num2 + 1));
				double x = 12.0 * (Rhov1 / DelRho) * (Math.Pow(Ub, 2.0) / (32.174 * num));
				double num3 = ((Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0) ? (14.0 * Math.Pow(x, 0.38) * Math.Pow(fp, -0.4)) : (13.3 * Math.Pow(x, 0.4) * Math.Pow(fp, -0.25)));
				alpha = 1.0 / (1.0 + num3);
				double num4 = num / alpha;
				double num5 = ((!(HOW <= 0.25)) ? ((num4 - HOW) / HOW) : 100.0);
				double num6 = ((!(num5 <= 8.135)) ? (1.06 * Math.Pow(1.0 + 1.0 / num5, 1.5)) : (0.61 + 0.08 * num5));
				double num7 = 1.02;
				if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
				{
					num7 = 1.365;
				}
				if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
				{
					num7 = 1.35;
				}
				if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
				{
					num7 = 1.35;
				}
				if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
				{
					num7 = 1.726;
				}
				if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
				{
					num7 = 1.352;
				}
				if (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0)
				{
					num7 = 1.352;
				}
				if ((Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0))
				{
					num7 = 1.3507;
				}
				if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
				{
					num7 = 1.3525;
				}
				double num8 = ((Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0) ? (alpha * HOW + num7 * alpha * Math.Pow(1.0 / num6, 2.0 / 3.0) * Math.Pow(gpm8 * SF / (PWL * alpha), 0.53)) : (alpha * HOW + num7 * Math.Pow(Math.Pow(alpha, 0.5) / num6, 2.0 / 3.0) * Math.Pow(gpm8 * SF / PWL, 0.45)));
				num9 = Math.Abs(1.0 - num / num8);
				num = num8;
			}
			while (num9 > 0.0001 && num2 < 100);
			HS = num;
			Crest = 554.0 * Math.Pow(0.09290304 * (12.0 * gpm8 / (448.831 * PWL)), 2.0 / 3.0) / 25.4;
			double num10 = Crest + 0.5 * Math.Pow(HOW, 0.8);
			if ((Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0))
			{
				num10 = Crest + 0.6 * Math.Pow(HOW, 0.4);
			}
			if (num10 < HS)
			{
				HS = num10;
			}
			Froth_Hgt = HS / alpha;
			GasHead = Rhov1 / 62.428 * (ts - Froth_Hgt + Froth_Hgt * (1.0 - alpha));
			if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				GasHead = 0.0;
			}
			if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
			{
				Crest = 554.0 * Math.Pow(0.09290304 * (12.0 * gpm8 / (448.831 * PWL)), 2.0 / 3.0) / 25.4;
				HS = Crest + 0.33 * HOW;
				GasHead = 0.0;
				alpha *= 1.3;
				Froth_Hgt = HS / alpha;
			}
			if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
			{
				double num11 = 0.88;
				double num12 = num11 * 12.0 * ((1.0 - Math.Pow(fp, 2.0)) / Math.Pow(fp, 0.2)) * Math.Pow(Dp / TThick, 0.2);
				double num13 = num12 * (Rhov1 / Rhol1) * Math.Pow(Ub, 2.0) / (64.348 * Math.Pow(fp, 2.0));
				double num14 = (Delp = (num13 + HS) * Rhol1 / 62.428);
			}
			else
			{
				HS = HS / Rhol1 * (Rhol1 - Rhov1);
			}
		}

		private static void Sieve_Downcomer_alpha(ref double alphad, ref double alpha_e, double GPM, short radius, double Btm_Length, double LHead, double S_alpha, double Clearance, double Btm_A, double Top_A, double P_Drop, double RhoFact, ref double h_udc, ref double h_cld, ref double Ub, double pdc, ref double ResTime, ref double FRI_New_DcVel_Flood, double Inlet_Height, double Depth)
		{
			alpha_e = 1.0;
			double num = 0.6;
			double num2 = ((radius != 0) ? 0.625 : 0.0);
			double num3 = Clearance * Btm_Length / 144.0;
			checked
			{
				while (true)
				{
					h_udc = 6E-05 * (Math.Exp(-0.61 * num2) / 64.348) * Math.Pow(GPM / (num * num3 * alpha_e), 2.0) * (alpha_e * Rhol1 + (1.0 - alpha_e) * Rhov1) / Rhol1;
					double num4 = LHead * (1.6 - Math.Exp(-0.007 / Math.Pow(S_alpha, 4.0))) * Math.Pow(Btm_A / Top_A, 0.5);
					double num5 = Math.Pow(Top_A * Btm_A, 0.5);
					double num6 = 144.0 * num5 / pdc;
					double num7 = 1.8648598247031765E-07 * Math.Pow(GPM / num5, 2.0) * (P_Drop * 62.428 / (Rhol1 * 1.8665) + num4 + h_udc) / num6;
					h_cld = num4 + (P_Drop * 62.428 / (Rhol1 * 1.8665) + num7 + h_udc + alpha_e * Inlet_Height) * RhoFact;
					double num8 = 0.00223 * GPM / num5;
					double num9 = num8 + 1.38 * Math.Pow(Ub, 0.54) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.22);
					double x = num8 * num5 / Top_A + 2.49 * Math.Pow(Ub, 0.58) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.26) * Math.Pow(num5 / Top_A, 0.2);
					double num10 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(num9, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
					double num11 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(x, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
					if (num10 > 1.0)
					{
						alphad = S_alpha;
						alpha_e = S_alpha;
						FRI_New_DcVel_Flood = 999.0;
						break;
					}
					short num12 = 1;
					double num13 = num8;
					double num14 = Ub;
					double num15 = Math.Pow(1.0 / num10, 0.5);
					while (true)
					{
						double num16 = num15 * num8;
						double x2 = num15 * Ub;
						double x3 = num16 + 1.38 * Math.Pow(x2, 0.54) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.22);
						double num17 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(x3, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
						num12 = (short)(num12 + 1);
						if (num12 > 100 || (num17 > 0.99999 && num17 < 1.00001))
						{
							break;
						}
						num15 *= Math.Pow(1.0 / num17, 0.75);
					}
					double num18 = 100.0 / num15;
					num8 = num13;
					Ub = num14;
					num12 = 1;
					num13 = num8;
					num14 = Ub;
					num15 = Math.Pow(1.0 / num11, 0.5);
					while (true)
					{
						double num16 = num15 * num8;
						double x2 = num15 * Ub;
						double x4 = num16 * num5 / Top_A + 2.49 * Math.Pow(x2, 0.58) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.26) * Math.Pow(num5 / Top_A, 0.2);
						double num19 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(x4, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
						num12 = (short)(num12 + 1);
						if (num12 > 100 || (num19 > 0.99999 && num19 < 1.00001))
						{
							break;
						}
						num15 *= Math.Pow(1.0 / num19, 0.75);
					}
					double num20 = 100.0 / num15;
					num8 = num13;
					Ub = num14;
					FRI_New_DcVel_Flood = num20;
					if (num18 > num20)
					{
						FRI_New_DcVel_Flood = num18;
					}
					FRI_New_DcVel_Flood /= SysFac;
					double x5 = 496.0 * num6 * Rhol1 * num9 / Viscl;
					double num21 = Math.Pow((1.0 - num10) * (Rhol1 - Rhov1) / Rhov1, 0.24);
					num21 = 14.28 * Math.Pow(x5, 0.2) * (Math.Pow(num9, 2.0) / 32.174) * (1.0 + 1.0 / num21);
					double num22 = ((Rhol1 - Rhov1) / Rhov1 - 72.0) / 23.0;
					num22 = ((!(num22 > 30.0)) ? ((Math.Exp(num22) - Math.Exp(0.0 - num22)) / (Math.Exp(num22) + Math.Exp(0.0 - num22))) : 1.0);
					num22 = 1.11 * Math.Exp(1.62 * Viscl) - num22;
					if (num22 > 5.0)
					{
						num22 = 5.0;
					}
					double num23 = num21 / 500.0;
					double num24 = 0.0;
					double num25 = S_alpha;
					short num26 = 0;
					double num29;
					double num30;
					while (true)
					{
						if (num26 != 500)
						{
							num26 = (short)(num26 + 1);
							double num27 = (double)num26 * num23;
							double x6 = 1.0 - num27 / num21;
							double num28 = S_alpha + (1.0 - S_alpha) * (1.0 - (num22 + 1.0) * Math.Pow(x6, 2.0) + num22 * Math.Pow(x6, 3.0));
							num24 += num23 * ((num25 + num28) / 2.0);
							if (num24 > h_cld)
							{
								num29 = num27;
								num30 = num28;
								break;
							}
							num25 = num28;
							continue;
						}
						num29 = num21 + h_cld - num24;
						num30 = 1.0;
						break;
					}
					if (Math.Abs(alpha_e - num30) >= 0.01)
					{
						alpha_e = (alpha_e + num30) / 2.0;
						continue;
					}
					alphad = h_cld / num29;
					break;
				}
				ResTime = (Top_A + Btm_A) * Depth / (2.0 * (GPM / 448.831) * 12.0);
			}
		}

		private static void Sieve_Perf_Coeff(ref double Cp, double Dp, double fp, double vs)
		{
			double num = Dp * Math.Pow(Math.PI / (fp * 3.4641016151377544), 0.5);
			double num2 = 0.031 * Dp * Rhov1 * vs / (Viscv * fp);
			if (num2 > 1.0)
			{
				num2 = 1.0;
			}
			if (num2 < 0.1)
			{
				num2 = 0.1;
			}
			double num3 = 0.753384 + 0.86186 * num2 - 2.4612 * Math.Pow(num2, 2.0) + 2.32975 * Math.Pow(num2, 3.0) - 0.74413 * Math.Pow(num2, 4.0);
			double num4 = 0.53914 * num2 - 0.068743 - 0.2318 * Math.Pow(num2, 2.0);
			double num5 = TThick / Dp;
			if (num5 <= 0.2)
			{
				num5 = 0.2;
			}
			if (num5 > 1.8)
			{
				num5 = 1.8;
			}
			double d = 0.0 - Math.Exp(-13.8254 + 0.559762 / num5 + 41.1808 * num5 - 45.2253 * Math.Pow(num5, 2.0) + 22.3335 * Math.Pow(num5, 3.0) - 4.06797 * Math.Pow(num5, 4.0));
			double y = -1.2551;
			double num6 = num3 + num4 * Math.Pow(1.0 - Math.Exp(d), Math.Pow(num2, y));
			Cp = num6 * Math.Pow(Dp / num, 0.1);
			num5 = TThick / Dp;
			num6 = 0.6766 - 0.9417 * num5 + 14.6 * Math.Pow(num5, 2.0) - 31.4 * Math.Pow(num5, 3.0) + 30.85 * Math.Pow(num5, 5.0);
			if (num5 < 0.04)
			{
				num6 = 0.66;
			}
			if (num5 > 0.52)
			{
				num6 = 0.894;
			}
			Cp = num6 * Math.Pow(Dp / num, 0.1);
		}

		private static void Sieve_Perf_Coeff_Old(ref double Cp, double Dp, double fp, double vs)
		{
			double num = Dp * Math.Pow(Math.PI / (fp * 3.4641016151377544), 0.5);
			double num2 = 0.031 * Dp * Rhov1 * vs / (Viscv * fp);
			if (num2 > 1.0)
			{
				num2 = 1.0;
			}
			if (num2 < 0.1)
			{
				num2 = 0.1;
			}
			double num3 = 0.753384 + 0.86186 * num2 - 2.4612 * Math.Pow(num2, 2.0) + 2.32975 * Math.Pow(num2, 3.0) - 0.74413 * Math.Pow(num2, 4.0);
			double num4 = 0.53914 * num2 - 0.068743 - 0.2318 * Math.Pow(num2, 2.0);
			double num5 = TThick / Dp;
			if (num5 <= 0.2)
			{
				num5 = 0.2;
			}
			if (num5 > 1.8)
			{
				num5 = 1.8;
			}
			double d = 0.0 - Math.Exp(-13.8254 + 0.559762 / num5 + 41.1808 * num5 - 45.2253 * Math.Pow(num5, 2.0) + 22.3335 * Math.Pow(num5, 3.0) - 4.06797 * Math.Pow(num5, 4.0));
			double y = -1.2551;
			double num6 = num3 + num4 * Math.Pow(1.0 - Math.Exp(d), Math.Pow(num2, y));
			Cp = num6 * Math.Pow(Dp / num, 0.1);
		}

		private static void Downcomer_alpha(ref double FRI_New_DcVel_Flood, ref double Ub, double Ql, double ts, double DCA_Top, double DCA_Btm, ref double ResTime, ref double alphad, double Depth)
		{
			ResTime = (DCA_Top + DCA_Btm) * ts / (2.0 * Ql * 12.0);
			double num = 12.47 * Math.Pow(ResTime, 0.676) / Math.Pow(Rhol1 / Viscl, 0.592);
			double num2 = ((!(Rhol1 / Viscl >= 1000.0)) ? (1.0073 - 0.0014827 * (Rhol1 / Viscl) + 1.1489E-06 * Math.Pow(Rhol1 / Viscl, 2.0) - 3.1176E-10 * Math.Pow(Rhol1 / Viscl, 3.0)) : (17.77 * Math.Pow(Rhol1 / Viscl, -0.566)));
			if (num2 < num)
			{
				num = num2;
			}
			alphad = num;
			if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) != 0)
			{
				return;
			}
			alphad = 0.012 * (Rhol1 - Rhov1) + 0.27;
			if (alphad > 0.81)
			{
				alphad = 0.81;
			}
			ResTime = (DCA_Top + DCA_Btm) * Depth / (2.0 * Ql * 12.0);
			double num3 = Ql * 448.831;
			double num4 = 0.00223 * num3 / DCA_Top;
			double x = num4 + 2.49 * Math.Pow(Ub, 0.58) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.26);
			double num5 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(x, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
			if (num5 > 3.0)
			{
				FRI_New_DcVel_Flood = 999.0;
				return;
			}
			short num6 = 1;
			double num7 = num4;
			double num8 = Ub;
			double num9 = Math.Pow(1.0 / num5, 0.5);
			double num11;
			do
			{
				double num10 = num9 * num4;
				double x2 = num9 * Ub;
				double x3 = num10 + 2.49 * Math.Pow(x2, 0.58) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.26);
				num11 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(x3, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
				num6 = checked((short)(num6 + 1));
				num9 *= Math.Pow(1.0 / num11, 0.75);
			}
			while (!(num6 > 100 || (num11 > 0.99999 && num11 < 1.00001)));
			double num12 = 100.0 / num9;
			num4 = num7;
			Ub = num8;
			FRI_New_DcVel_Flood = num12 / SysFac;
		}

		private static double Downcomer_Choking(double width)
		{
			double num = 0.0066263 * Math.Pow(width, 1.40458);
			if (width > 3.5)
			{
				num = 0.016833 * width - 0.0204167;
			}
			return num * 448.831 / 12.0;
		}

		public static void DeltaP(ref double alpha, ref double Froth_Hgt, ref double Cp, ref double Cs, ref double[] DryDrop1, ref double DryDropOld, ref double DelPress1, ref double Stability, double fp, double Vaprate, ref double GPM, double Ab, ref double GPM_in, double DelRho, double Slot_Area, ref double[] Pres_Drop, ref double[] Stab, ref double[] HF, ref double[] Liq_Head, ref double[] QlBw, ref double HS, ref double[] HO1, ref double[] Hpd1, double Dp, ref double Spray, double GasHead1, ref double Fld_Pcnt, ref double[] Sieve_alpha, ref double Ub, ref double BWOmin_Display, ref double Spray1, ref double Weep, ref double Deck_Holdup, ref double[] Pct_Liq_Flow, ref double Vh, ref double Vload, double Af, ref double[] Stab2, ref double Stability_2, ref double VSFRatio, ref double Vibration_Factor, ref double UC, ref double UC1, ref double AT, short aVapor_Tunnels)
		{
			double[] array = new double[5];
			double[] array2 = new double[11];
			short num = 0;
			checked
			{
				do
				{
					array2[num] = 0.0;
					num = (short)unchecked(num + 1);
				}
				while (num <= 10);
				double num2 = 0.0;
				Vapor_Tunnels = aVapor_Tunnels;
				Flow_Through_OC_Vapor_Tunnel = 0.0;
				Ub = Vaprate / (3600.0 * Rhov1 * Ab);
				for (num = 1; num != 5; num = (short)(num + 1))
				{
					HF[num] = 1E-05;
					Pct_Liq_Flow[num] = 0.0;
					Pres_Drop[num] = 0.0;
					Liq_Head[num] = 0.0;
					Sieve_alpha[num] = 0.0;
					Stab2[num] = 0.0;
					Stab[num] = 0.0;
					Weeping[num] = 0.0;
					VL_Ratio[num] = 0.0;
					array[num] = 0.0;
					Vib_Factor[num] = 0.0;
					QlBw[num] = 0.0;
					UseFullCap_L[num] = 0.0;
					UseFullCap_LV[num] = 0.0;
					JetFlood[num] = 0.0;
					VSF_VSFmin[num] = 0.0;
				}
				Froth_Hgt_Percent = 0.0;
				double num3 = 0.0;
				Cp = 0.0;
				Flow_Through_OC_Vapor_Tunnel = 0.0;
				Weep = 0.0;
				short nR = default(short);
				double weir_Location = default(double);
				short flow = default(short);
				double num13 = default(double);
				double num14 = default(double);
				switch (NPass)
				{
				case 1:
				{
					double pWL = Panel_Weir_Length[1];
					double deck_PW = Deck_Panel_Width[1];
					double deckArea = Deck_Area[1];
					double sD_How = SD_How;
					double vFlow = Vaprate;
					double lFlow = Liqrate;
					if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
					{
						nR = No_rows[1];
						weir_Location = dist_SD_Top;
						flow = 1;
					}
					Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[1], ref HF[1], ref Liq_Head[1], ref array[1], ref Stab[1], ref Pres_Drop[1], ref DryDrop1[1], ref DryDropOld, flow, ref QlBw[1], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[1], deck_PW, ref Weeping[1], ref Vib_Factor[1], Af / Ab, ref UseFullCap_L[1], ref UseFullCap_LV[1], ref JetFlood[1]);
					VSFRatio = VSF_VSFmin[1];
					alpha = Sieve_alpha[1];
					Froth_Hgt = HF[1];
					GPM_in = QlBw[1];
					Weep = Weeping[1];
					Spray = array[1];
					HS = Liq_Head[1];
					double num19 = DryDrop1[1];
					Stability = Stab[1];
					Vibration_Factor = Vib_Factor[1];
					UC = UseFullCap_L[1];
					UC1 = UseFullCap_LV[1];
					Fld_Pcnt = JetFlood[1];
					Pct_Liq_Flow[1] = 1.0;
					break;
				}
				case 2:
				{
					double pWL = Panel_Weir_Length[1];
					double deck_PW = Deck_Panel_Width[1];
					double deckArea = Deck_Area[1];
					double sD_How = SD_How;
					double vFlow = Vaprate / 2.0;
					double lFlow = Liqrate / 2.0;
					if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
					{
						nR = No_rows[1];
						weir_Location = dist_SD_Top;
						flow = 1;
					}
					Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[1], ref HF[1], ref Liq_Head[1], ref array[1], ref Stab[1], ref Pres_Drop[1], ref DryDrop1[1], ref DryDropOld, flow, ref QlBw[1], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[1], deck_PW, ref Weeping[1], ref Vib_Factor[1], Af / Ab, ref UseFullCap_L[1], ref UseFullCap_LV[1], ref JetFlood[1]);
					pWL = Panel_Weir_Length[2];
					deck_PW = Deck_Panel_Width[2];
					deckArea = Deck_Area[2];
					sD_How = Cntr_How;
					vFlow = Vaprate / 2.0;
					lFlow = Liqrate / 2.0;
					if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
					{
						nR = No_rows[2];
						weir_Location = dist_Cntr_Top;
						flow = 2;
					}
					Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[2], ref HF[2], ref Liq_Head[2], ref array[2], ref Stab[2], ref Pres_Drop[2], ref DryDrop1[2], ref DryDropOld, flow, ref QlBw[2], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[2], deck_PW, ref Weeping[2], ref Vib_Factor[2], Af / Ab, ref UseFullCap_L[2], ref UseFullCap_LV[2], ref JetFlood[2]);
					alpha = (Sieve_alpha[1] + Sieve_alpha[2]) / 2.0;
					Froth_Hgt = HF[1];
					if (HF[2] > Froth_Hgt)
					{
						Froth_Hgt = HF[2];
					}
					GPM_in = QlBw[1];
					if (QlBw[2] > QlBw[1])
					{
						GPM_in = QlBw[2];
					}
					Weep = Weeping[1];
					if (Weeping[2] > Weep)
					{
						Weep = Weeping[2];
					}
					VSFRatio = VSF_VSFmin[1];
					if (VSF_VSFmin[2] < VSFRatio)
					{
						VSFRatio = VSF_VSFmin[2];
					}
					Spray = array[1];
					if (array[2] < Spray)
					{
						Spray = array[2];
					}
					HS = Liq_Head[1];
					if (Liq_Head[2] > HS)
					{
						HS = Liq_Head[2];
					}
					double num19 = DryDrop1[1];
					if (DryDrop1[2] > num19)
					{
						num19 = DryDrop1[2];
					}
					Stability = Stab[1];
					if (Stab[2] < Stability)
					{
						Stability = Stab[2];
					}
					Vibration_Factor = Vib_Factor[1];
					if (Vib_Factor[2] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[2];
					}
					UC = UseFullCap_L[1];
					if (UseFullCap_L[2] > UC)
					{
						UC = UseFullCap_L[2];
					}
					UC1 = UseFullCap_LV[1];
					if (UseFullCap_LV[2] > UC1)
					{
						UC1 = UseFullCap_LV[2];
					}
					Fld_Pcnt = JetFlood[1];
					if (JetFlood[2] > Fld_Pcnt)
					{
						Fld_Pcnt = JetFlood[2];
					}
					Pct_Liq_Flow[1] = 0.5;
					Pct_Liq_Flow[2] = 1.0;
					break;
				}
				case 3:
				{
					double num4 = 1.0 - 1.0 / (2.0 - Panel_Weir_Length[3] / (Panel_Weir_Length[1] + Panel_Weir_Length[3]));
					double num20 = 1.0 - num4 - num4;
					double num21 = 1.0 / 3.0;
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						Vapor_Tunnels = 1;
					}
					short num12 = 0;
					double num22 = default(double);
					double num23 = default(double);
					double num26 = default(double);
					double num27 = default(double);
					while (true)
					{
						num12 = (short)(num12 + 1);
						if (num12 < 40)
						{
							num22 = (double)num12 * 0.01;
						}
						if (Vapor_Tunnels == 0)
						{
							num23 = 1.0 - 2.0 * num22;
						}
						if ((num12 <= 44) & (Vapor_Tunnels == 1))
						{
							num23 = 1.0 - 2.0 * num22;
						}
						double pWL = Panel_Weir_Length[1];
						double deck_PW = Deck_Panel_Width[1];
						double deckArea = Deck_Area[1];
						double sD_How = SD_How;
						double vFlow = Vaprate * num22;
						double lFlow = Liqrate * num4;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[1];
							weir_Location = dist_SD_Top;
							flow = 1;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[1], ref HF[1], ref Liq_Head[1], ref array[1], ref Stab[1], ref Pres_Drop[1], ref DryDrop1[1], ref DryDropOld, flow, ref QlBw[1], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[1], deck_PW, ref Weeping[1], ref Vib_Factor[1], Af / Ab, ref UseFullCap_L[1], ref UseFullCap_LV[1], ref JetFlood[1]);
						Pct_Liq_Flow[1] = num4;
						Pct_Vap_Flow[1] = num22;
						pWL = Panel_Weir_Length[2];
						deck_PW = Deck_Panel_Width[2];
						deckArea = Deck_Area[2];
						sD_How = OC_How;
						vFlow = Vaprate * (1.0 - num22 - num23);
						lFlow = Liqrate * num4;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[2];
							weir_Location = diam / 2.0 - Dist_Dncmr + OCTop_W / 2.0;
							flow = 2;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[2], ref HF[2], ref Liq_Head[2], ref array[2], ref Stab[2], ref Pres_Drop[2], ref DryDrop1[2], ref DryDropOld, flow, ref QlBw[2], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[2], deck_PW, ref Weeping[2], ref Vib_Factor[2], Af / Ab, ref UseFullCap_L[2], ref UseFullCap_LV[2], ref JetFlood[2]);
						Pct_Liq_Flow[2] = num4;
						Pct_Vap_Flow[2] = 1.0 - num22 - num23;
						pWL = Panel_Weir_Length[3];
						deck_PW = Deck_Panel_Width[3];
						deckArea = Deck_Area[3];
						sD_How = OC_How;
						vFlow = Vaprate * num23;
						lFlow = Liqrate * num20;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[3];
							weir_Location = diam / 2.0 - Dist_Dncmr - OCTop_W / 2.0;
							flow = 1;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[3], ref HF[3], ref Liq_Head[3], ref array[3], ref Stab[3], ref Pres_Drop[3], ref DryDrop1[3], ref DryDropOld, flow, ref QlBw[3], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[3], deck_PW, ref Weeping[3], ref Vib_Factor[3], Af / Ab, ref UseFullCap_L[3], ref UseFullCap_LV[3], ref JetFlood[3]);
						Pct_Liq_Flow[3] = num20;
						Pct_Vap_Flow[3] = num23;
						if (Vapor_Tunnels == 0)
						{
							if (num12 == 1)
							{
								num13 = Pres_Drop[1] + Pres_Drop[2] - 2.0 * Pres_Drop[3];
							}
							if (unchecked(num12 > 1 && num12 < 41))
							{
								num14 = Pres_Drop[1] + Pres_Drop[2] - 2.0 * Pres_Drop[3];
								if (num14 * num13 < 0.0)
								{
									num2 += 1.0;
									array2[(int)Math.Round(num2)] = num22;
								}
								num13 = num14;
							}
							else
							{
								if (num12 == 41)
								{
									if (num2 == 1.0)
									{
										num22 = array2[1];
									}
									if (num2 >= 2.0)
									{
										short num15 = 1;
										short num24 = (short)Math.Round(num2);
										for (short num17 = 2; num17 <= num24; num17 = (short)unchecked(num17 + 1))
										{
											if (Math.Abs(array2[num17 - 1] - num21) > Math.Abs(array2[num17] - num21))
											{
												num15 = num17;
											}
										}
										num22 = array2[num15];
									}
								}
								if (num12 == 42)
								{
									num14 = Pres_Drop[1] + Pres_Drop[2] - 2.0 * Pres_Drop[3];
									num22 -= 0.01;
								}
								if (num12 == 43)
								{
									if (num2 == 0.0)
									{
										num22 = num21;
									}
									else
									{
										num13 = Pres_Drop[1] + Pres_Drop[2] - 2.0 * Pres_Drop[3];
										num22 -= 0.01 * num13 / (num14 - num13);
									}
								}
							}
							if (num12 > 43)
							{
								break;
							}
							continue;
						}
						if (num12 == 1)
						{
							num13 = (Pres_Drop[1] + Pres_Drop[2]) / 2.0 - Pres_Drop[3];
						}
						if (unchecked(num12 > 1 && num12 < 41))
						{
							num14 = (Pres_Drop[1] + Pres_Drop[2]) / 2.0 - Pres_Drop[3];
							if (num14 * num13 < 0.0)
							{
								num2 += 1.0;
								array2[(int)Math.Round(num2)] = num22;
							}
							num13 = num14;
						}
						else
						{
							if (num12 == 41)
							{
								if (num2 == 1.0)
								{
									num22 = array2[1];
								}
								if (num2 >= 2.0)
								{
									short num15 = 1;
									short num25 = (short)Math.Round(num2);
									for (short num17 = 2; num17 <= num25; num17 = (short)unchecked(num17 + 1))
									{
										if (Math.Abs(array2[num17 - 1] - num21) > Math.Abs(array2[num17] - num21))
										{
											num15 = num17;
										}
									}
									num22 = array2[num15];
								}
							}
							if (num12 == 42)
							{
								num14 = (Pres_Drop[1] + Pres_Drop[2]) / 2.0 - Pres_Drop[3];
								num22 -= 0.01;
								num26 = Pres_Drop[1];
							}
							if (num12 == 43)
							{
								num13 = (Pres_Drop[1] + Pres_Drop[2]) / 2.0 - Pres_Drop[3];
								num22 -= 0.01 * num13 / (num14 - num13);
								num27 = Pres_Drop[1];
							}
						}
						if (num12 == 44)
						{
							num22 = ((num2 != 0.0) ? (num22 - (Pres_Drop[1] - Pres_Drop[3]) / ((num26 - num27) / 0.01)) : num21);
						}
						if (num12 <= 44)
						{
							continue;
						}
						Flow_Through_OC_Vapor_Tunnel = 100.0 * (1.0 - num22 - num23 - num22);
						break;
					}
					Spray = 3.0 / (1.0 / array[1] + 1.0 / array[2] + 1.0 / array[3]);
					Froth_Hgt = (HF[1] + HF[2] + HF[3]) / 3.0;
					Stability = (Stab[1] + Stab[2] + Stab[3]) / 3.0;
					alpha = (Sieve_alpha[1] + Sieve_alpha[2] + Sieve_alpha[3]) / 3.0;
					GPM_in = QlBw[1];
					if (QlBw[2] > GPM_in)
					{
						GPM_in = QlBw[2];
					}
					if (QlBw[3] > GPM_in)
					{
						GPM_in = QlBw[3];
					}
					Weep = (Weeping[1] + Weeping[2] + Weeping[3]) / 3.0;
					VSFRatio = (VSF_VSFmin[1] + VSF_VSFmin[2] + VSF_VSFmin[3]) / 3.0;
					HS = (Liq_Head[1] + Liq_Head[2] + Liq_Head[3]) / 3.0;
					double num19 = (DryDrop1[1] + DryDrop1[2] + DryDrop1[3]) / 3.0;
					Vibration_Factor = Vib_Factor[1];
					if (Vib_Factor[2] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[2];
					}
					if (Vib_Factor[3] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[3];
					}
					UC = (UseFullCap_L[1] + UseFullCap_L[2] + UseFullCap_L[3]) / 3.0;
					UC1 = (UseFullCap_LV[1] + UseFullCap_LV[2] + UseFullCap_LV[3]) / 3.0;
					Fld_Pcnt = (JetFlood[1] + JetFlood[2] + JetFlood[3]) / 3.0;
					break;
				}
				case 4:
				{
					double num4 = 0.5 * Panel_Weir_Length[1] / (Panel_Weir_Length[1] + Panel_Weir_Length[2]);
					double num5 = 0.5 - num4;
					double num6 = Deck_Area[1] / Ab;
					double num7 = Deck_Area[2] / Ab;
					num6 = 0.5 * num6 / (num6 + num7);
					num7 = 0.5 - num6;
					double num8 = Deck_Area[3] / Ab;
					double num9 = Deck_Area[4] / Ab;
					num8 = 0.5 * num8 / (num8 + num9);
					double num10 = num6;
					double num11 = num8;
					short num12 = 0;
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						Vapor_Tunnels = 1;
					}
					while (true)
					{
						num12 = (short)(num12 + 1);
						if (num12 < 49)
						{
							if (Vapor_Tunnels == 0)
							{
								num6 = 0.0 + (double)num12 * 0.01;
							}
							else
							{
								num8 = 0.0 + (double)num12 * 0.01;
							}
						}
						if (Vapor_Tunnels == 0)
						{
							num8 = num6;
							num7 = 0.5 - num6;
							num9 = num7;
						}
						else
						{
							num9 = 0.5 - num8;
						}
						double pWL = Panel_Weir_Length[1];
						double deck_PW = Deck_Panel_Width[1];
						double deckArea = Deck_Area[1];
						double sD_How = SD_How;
						double vFlow = Vaprate * num6;
						double lFlow = Liqrate * num4;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[1];
							weir_Location = dist_SD_Top;
							flow = 1;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[1], ref HF[1], ref Liq_Head[1], ref array[1], ref Stab[1], ref Pres_Drop[1], ref DryDrop1[1], ref DryDropOld, flow, ref QlBw[1], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[1], deck_PW, ref Weeping[1], ref Vib_Factor[1], Af / Ab, ref UseFullCap_L[1], ref UseFullCap_LV[1], ref JetFlood[1]);
						Pct_Liq_Flow[1] = num4;
						Pct_Vap_Flow[1] = num6;
						pWL = Panel_Weir_Length[2];
						deck_PW = Deck_Panel_Width[2];
						deckArea = Deck_Area[2];
						sD_How = Cntr_How;
						vFlow = Vaprate * num7;
						lFlow = Liqrate * num5;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[2];
							weir_Location = dist_Cntr_Top;
							flow = 2;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[2], ref HF[2], ref Liq_Head[2], ref array[2], ref Stab[2], ref Pres_Drop[2], ref DryDrop1[2], ref DryDropOld, flow, ref QlBw[2], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[2], deck_PW, ref Weeping[2], ref Vib_Factor[2], Af / Ab, ref UseFullCap_L[2], ref UseFullCap_LV[2], ref JetFlood[2]);
						Pct_Liq_Flow[2] = num5;
						Pct_Vap_Flow[2] = num7;
						pWL = Panel_Weir_Length[3];
						deck_PW = Deck_Panel_Width[3];
						deckArea = Deck_Area[3];
						sD_How = OC_How;
						vFlow = Vaprate * num8;
						lFlow = Liqrate * num4;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[3];
							weir_Location = diam / 2.0 - Dist_Dncmr + OCTop_W / 2.0;
							flow = 2;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[3], ref HF[3], ref Liq_Head[3], ref array[3], ref Stab[3], ref Pres_Drop[3], ref DryDrop1[3], ref DryDropOld, flow, ref QlBw[3], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[3], deck_PW, ref Weeping[3], ref Vib_Factor[3], Af / Ab, ref UseFullCap_L[3], ref UseFullCap_LV[3], ref JetFlood[3]);
						Pct_Liq_Flow[3] = num4;
						Pct_Vap_Flow[3] = num8;
						pWL = Panel_Weir_Length[4];
						deck_PW = Deck_Panel_Width[4];
						deckArea = Deck_Area[4];
						sD_How = OC_How;
						vFlow = Vaprate * num9;
						lFlow = Liqrate * num5;
						if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
						{
							nR = No_rows[4];
							weir_Location = diam / 2.0 - Dist_Dncmr - OCTop_W / 2.0;
							flow = 1;
						}
						Panel_Calc(vFlow, lFlow, pWL, sD_How, nR, weir_Location, deckArea, ref GasHead, ref Sieve_alpha[4], ref HF[4], ref Liq_Head[4], ref array[4], ref Stab[4], ref Pres_Drop[4], ref DryDrop1[4], ref DryDropOld, flow, ref QlBw[4], fp, Dp, DelRho, Slot_Area, ref VSF_VSFmin[4], deck_PW, ref Weeping[4], ref Vib_Factor[4], Af / Ab, ref UseFullCap_L[4], ref UseFullCap_LV[4], ref JetFlood[4]);
						Pct_Liq_Flow[4] = num5;
						Pct_Vap_Flow[4] = num9;
						if (Vapor_Tunnels == 0)
						{
							if (num12 == 1)
							{
								num13 = Pres_Drop[1] + Pres_Drop[3] - (Pres_Drop[2] + Pres_Drop[4]);
							}
							if (unchecked(num12 > 1 && num12 < 49))
							{
								num14 = Pres_Drop[1] + Pres_Drop[3] - (Pres_Drop[2] + Pres_Drop[4]);
								if (num14 * num13 < 0.0)
								{
									num2 += 1.0;
									array2[(int)Math.Round(num2)] = num6;
								}
								num13 = num14;
							}
							else
							{
								if (num12 == 49)
								{
									if (num2 == 1.0)
									{
										num6 = array2[1];
									}
									if (num2 >= 2.0)
									{
										short num15 = 1;
										short num16 = (short)Math.Round(num2);
										for (short num17 = 2; num17 <= num16; num17 = (short)unchecked(num17 + 1))
										{
											if (Math.Abs(array2[num17 - 1] - num10) > Math.Abs(array2[num17] - num10))
											{
												num15 = num17;
											}
										}
										num6 = array2[num15];
									}
								}
								if (num12 == 50)
								{
									num14 = Pres_Drop[1] + Pres_Drop[3] - (Pres_Drop[2] + Pres_Drop[4]);
									num6 -= 0.01;
								}
								if (num12 == 51)
								{
									if (num2 == 0.0)
									{
										num6 = num10;
									}
									else
									{
										num13 = Pres_Drop[1] + Pres_Drop[3] - (Pres_Drop[2] + Pres_Drop[4]);
										num6 -= 0.01 * num13 / (num14 - num13);
									}
								}
							}
							if (num12 > 51)
							{
								break;
							}
							continue;
						}
						if (num12 == 1)
						{
							num13 = Pres_Drop[3] - Pres_Drop[4];
						}
						if (unchecked(num12 > 1 && num12 < 49))
						{
							num14 = Pres_Drop[3] - Pres_Drop[4];
							if (num14 * num13 < 0.0)
							{
								num2 += 1.0;
								array2[(int)Math.Round(num2)] = num8;
							}
							num13 = num14;
						}
						else
						{
							if (num12 == 49)
							{
								if (num2 == 1.0)
								{
									num8 = array2[1];
								}
								if (num2 >= 2.0)
								{
									short num15 = 1;
									short num18 = (short)Math.Round(num2);
									for (short num17 = 2; num17 <= num18; num17 = (short)unchecked(num17 + 1))
									{
										if (Math.Abs(array2[num17 - 1] - num11) > Math.Abs(array2[num17] - num11))
										{
											num15 = num17;
										}
									}
									num8 = array2[num15];
								}
							}
							if (num12 == 50)
							{
								num14 = Pres_Drop[3] - Pres_Drop[4];
								num8 -= 0.01;
							}
							if (num12 == 51)
							{
								if (num2 == 0.0)
								{
									num8 = num11;
								}
								else
								{
									num13 = Pres_Drop[3] - Pres_Drop[4];
									num8 -= 0.01 * num13 / (num14 - num13);
								}
							}
						}
						if (num12 <= 51)
						{
							continue;
						}
						Flow_Through_OC_Vapor_Tunnel = 100.0 * (num8 - num6);
						break;
					}
					Spray = 4.0 / (1.0 / array[1] + 1.0 / array[2] + 1.0 / array[3] + 1.0 / array[4]);
					Froth_Hgt = (HF[1] + HF[2] + HF[3] + HF[4]) / 4.0;
					Stability = (Stab[1] + Stab[2] + Stab[3] + Stab[4]) / 4.0;
					alpha = (Sieve_alpha[1] + Sieve_alpha[2] + Sieve_alpha[3] + Sieve_alpha[4]) / 4.0;
					GPM_in = QlBw[1];
					if (QlBw[2] > GPM_in)
					{
						GPM_in = QlBw[2];
					}
					if (QlBw[3] > GPM_in)
					{
						GPM_in = QlBw[3];
					}
					if (QlBw[4] > GPM_in)
					{
						GPM_in = QlBw[4];
					}
					Weep = (Weeping[1] + Weeping[2] + Weeping[3] + Weeping[4]) / 4.0;
					VSFRatio = (VSF_VSFmin[1] + VSF_VSFmin[2] + VSF_VSFmin[3] + VSF_VSFmin[4]) / 4.0;
					HS = (Liq_Head[1] + Liq_Head[2] + Liq_Head[3] + Liq_Head[4]) / 4.0;
					double num19 = (DryDrop1[1] + DryDrop1[2] + DryDrop1[3] + DryDrop1[4]) / 4.0;
					Vibration_Factor = Vib_Factor[1];
					if (Vib_Factor[2] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[2];
					}
					if (Vib_Factor[3] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[3];
					}
					if (Vib_Factor[4] < Vibration_Factor)
					{
						Vibration_Factor = Vib_Factor[4];
					}
					UC = (UseFullCap_L[1] + UseFullCap_L[2] + UseFullCap_L[3] + UseFullCap_L[4]) / 4.0;
					UC1 = (UseFullCap_LV[1] + UseFullCap_LV[2] + UseFullCap_LV[3] + UseFullCap_LV[4]) / 4.0;
					Fld_Pcnt = (JetFlood[1] + JetFlood[2] + JetFlood[3] + JetFlood[4]) / 4.0;
					break;
				}
				}
				num = 1;
				Deck_Holdup = 0.0;
				while (num != NPass + 1)
				{
					Deck_Holdup += Deck_Area[num] * Liq_Head[num] / 12.0;
					num = (short)(num + 1);
				}
				Crest = 0.4 * Math.Pow(GPM_in, 2.0 / 3.0);
				DelPress1 = (Pres_Drop[1] + Pres_Drop[2] + Pres_Drop[3] + Pres_Drop[4]) / (double)NPass;
				GasHead_PressureDrop = GasHead1 * 1.8665;
				TotalTrayPressDrop_psi = DelPress1 / 51.71475;
				TotalTrayPressDrop_H20 = DelPress1 / 1.8665;
				double num28 = DelPress1 + GasHead_PressureDrop;
				TrayDeckHoldup = Deck_Holdup * Rhol1;
				Froth_Hgt_Percent = 100.0 * Froth_Hgt / ts;
				if (NPass >= 3)
				{
					double num29 = Deck_Area[1] + Deck_Area[2] + Deck_Area[3] + Deck_Area[4];
				}
				if (NPass == 3)
				{
					VL_Ratio[1] = Pct_Vap_Flow[1] / Pct_Liq_Flow[1];
					VL_Ratio[2] = Pct_Vap_Flow[2] / Pct_Liq_Flow[2];
					VL_Ratio[3] = Pct_Vap_Flow[3] / Pct_Liq_Flow[3];
					VL_Ratio[4] = 0.0;
				}
				if (NPass == 4)
				{
					VL_Ratio[1] = Pct_Vap_Flow[1] / Pct_Liq_Flow[1];
					VL_Ratio[2] = Pct_Vap_Flow[2] / Pct_Liq_Flow[2];
					VL_Ratio[3] = Pct_Vap_Flow[3] / Pct_Liq_Flow[3];
					VL_Ratio[4] = Pct_Vap_Flow[4] / Pct_Liq_Flow[4];
				}
			}
		}

		private static void Downcomer_Max_Vel(ref double Max_Downcomer_Vel, ref double Max_Downcomer_Vel_G)
		{
			double num = Math.Pow((Rhol1 - Rhov1) / Rhol1, 0.5);
			double num2 = 1.4 * num / (1.0 + 1.4 * num);
			Max_Downcomer_Vel = 0.5 * SysFac * num2 * Math.Pow(Math.Pow(Surf, 2.0) * (Rhol1 - Rhov1) / (Viscl * Math.Pow(Rhol1, 2.0)), 0.2);
			Max_Downcomer_Vel_G = 0.08186 * SysFac * Math.Pow(Rhol1 - Rhov1, 0.5);
			if (Max_Downcomer_Vel_G > 0.5)
			{
				Max_Downcomer_Vel_G = 0.5;
			}
			Max_DCVel_DRS = 0.1747 * Math.Log(Rhol1 - Rhov1) - 0.2536;
			Max_DCVel_ET = 0.056025 * Math.Log(Rhol1 / Rhov1) - 0.003565 * Math.Pow(Math.Log(Rhol1 / Rhov1), 2.0);
			if (Rhol1 / Rhov1 > 20.0)
			{
				Max_DCVel_ET = 0.136;
			}
			Max_DCVel_ET /= 0.3048;
		}

		public static void DNCMR(ref double[] Downcomer_Stackup, ref double DVelocity, ref double DBackup, ref double Choke, ref double[] D_Choke, double backmixing, double GPM, double Ql, ref double[] QlBw, ref double[] Top_Vel, ref double[] Btm_Vel, ref double[] Liq_Head, double RhoFact, ref double[] Pres_Drop, ref double alphad, ref double Downcomer_Loss, ref double[] D_Head_Loss, ref double Vel_Under_D, ref double ResTime, ref double A_SPOUT, ref double SPOUT_Loss, ref double[] Dncmr_Depth, ref double[] Sieve_alpha, ref double Ub, ref double alpha_e, ref float[] P_dc, ref double Dncmr_Holdup, ref double[] Pct_Liq_Flow, double alphas, ref float[] Percent_Stackup, ref double Pct_Stack, ref double Max_Percent_DVelocity, ref double Max_Percent_DVelocity_G, ref double Max_Percent_DVelocity_New_FRI, double Deck_Holdup)
		{
			double[] array = new double[4];
			double[] array2 = new double[4];
			alphaDCexit_new[1] = 0.0;
			alphaDCexit_new[2] = 0.0;
			alphaDCexit_new[3] = 0.0;
			alpha_e = 1.0;
			double num = 0.0;
			NewDCBackup = 0f;
			NewAlphaDC = 0.0;
			NewAlphaDCexit = 0.0;
			NewAlphaDCexitPerDC[1] = 0.0;
			NewAlphaDCexitPerDC[2] = 0.0;
			NewAlphaDCexitPerDC[3] = 0.0;
			NewPctStack = 0f;
			short num2 = 1;
			checked
			{
				do
				{
					Top_Vel[num2] = 0.0;
					Btm_Vel[num2] = 0.0;
					D_Head_Loss[num2] = 0.0;
					Downcomer_Stackup[num2] = 0.0;
					New_Downcomer_Stackup[num2] = 0f;
					Percent_Stackup[num2] = 0f;
					D_Choke[num2] = 0.0;
					array[num2] = 0.0;
					num2 = (short)unchecked(num2 + 1);
				}
				while (num2 <= 3);
				num2 = 1;
				do
				{
					Vel_Under_Downcomer[num2] = 0.0;
					num2 = (short)unchecked(num2 + 1);
				}
				while (num2 <= 4);
				double FRI_New_DcVel_Flood;
				double ResTime2 = default(double);
				double alphad2 = default(double);
				if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
				{
					FRI_New_DcVel_Flood = 0.0;
					double FRI_New_DcVel_Flood2 = 0.0;
					double num3 = 0.45;
					double hmb = default(double);
					double Cee = default(double);
					double hBackup = default(double);
					double h_clrliq = default(double);
					switch (NPass)
					{
					case 1:
						Top_Vel[1] = Ql / A_SD_Top;
						Btm_Vel[1] = Ql / A_Side_Btm;
						Vel_Under_D = Ql / A_SPOUT_SIDE;
						SPOUT_Loss = num3 * Math.Pow(Vel_Under_D, 2.0);
						Downcomer_Loss = SPOUT_Loss;
						Downcomer_alpha(ref FRI_New_DcVel_Flood, ref Ub, Ql, ts, A_SD_Top, A_Side_Btm, ref ResTime, ref alphad, Dncmr_Depth[1]);
						Calculate_hmb(A_SD_Top, A_Side_Btm, P_dc[1], Ub, GPM, ref hmb, ref Cee);
						NewBackup(A_SD_Top, SD_CLD, Liq_Head[1], Dncmr_Depth[1], Pres_Drop[1], RhoFact, hmb, Cee, GPM, alphas, ref A_SPOUT_SIDE, ref hBackup, ref array2[1], ref alphaDCexit_new[1], ref h_clrliq);
						New_Downcomer_Stackup[1] = (float)(hBackup / SysFac);
						New_Percent_Stackup[1] = (float)(100.0 * (double)New_Downcomer_Stackup[1] / Dncmr_Depth[1]);
						Pct_Stack = New_Percent_Stackup[1];
						array[1] = A_Side_Btm + (A_SD_Top - A_Side_Btm) * (double)New_Downcomer_Stackup[1] * alphad / Dncmr_Depth[1];
						array[1] = (array[1] + A_Side_Btm) / 2.0 * (double)New_Downcomer_Stackup[1] * alphad / 12.0;
						DBackup = New_Downcomer_Stackup[1];
						DVelocity = Top_Vel[1];
						D_Head_Loss[1] = Downcomer_Loss;
						Vel_Under_Downcomer[1] = Vel_Under_D;
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						NewAlphaDC = array2[1];
						NewAlphaDCexit = alphaDCexit_new[1];
						NewAlphaDCexitPerDC[1] = alphaDCexit_new[1];
						NewPctStack = New_Percent_Stackup[1];
						Corrected_Clear_Liquid[1] = (float)h_clrliq;
						break;
					case 2:
					{
						Top_Vel[1] = Ql / (2.0 * A_SD_Top);
						Btm_Vel[1] = Ql / (2.0 * A_Side_Btm);
						Top_Vel[2] = Ql / A_Cntr_Top;
						Btm_Vel[2] = Ql / A_Center_Btm;
						Downcomer_alpha(ref FRI_New_DcVel_Flood, ref Ub, Ql, ts, 2.0 * A_SD_Top, 2.0 * A_Side_Btm, ref ResTime, ref alphad, Dncmr_Depth[1]);
						Downcomer_alpha(ref FRI_New_DcVel_Flood2, ref Ub, Ql, ts, A_Cntr_Top, A_Center_Btm, ref ResTime2, ref alphad2, Dncmr_Depth[2]);
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						if (alphad2 < alphad)
						{
							alphad = alphad2;
						}
						if (ResTime2 < ResTime)
						{
							ResTime = ResTime2;
						}
						Vel_Under_D = Ql / (2.0 * A_SPOUT_SIDE);
						SPOUT_Loss = num3 * Math.Pow(Vel_Under_D, 2.0);
						Downcomer_Loss = SPOUT_Loss;
						D_Head_Loss[1] = Downcomer_Loss;
						Calculate_hmb(A_SD_Top, A_Side_Btm, P_dc[1], Ub, GPM / 2.0, ref hmb, ref Cee);
						NewBackup(A_SD_Top, SD_CLD, Liq_Head[2], Dncmr_Depth[1], Pres_Drop[1], RhoFact, hmb, Cee, GPM / 2.0, alphas, ref A_SPOUT_SIDE, ref hBackup, ref array2[1], ref alphaDCexit_new[1], ref h_clrliq);
						New_Downcomer_Stackup[1] = (float)(hBackup / SysFac);
						New_Percent_Stackup[1] = (float)(100.0 * (double)New_Downcomer_Stackup[1] / Dncmr_Depth[1]);
						Corrected_Clear_Liquid[1] = (float)h_clrliq;
						array[1] = A_Side_Btm + (A_SD_Top - A_Side_Btm) * (double)New_Downcomer_Stackup[1] * alphad / Dncmr_Depth[1];
						array[1] = (array[1] + A_Side_Btm) / 2.0 * (double)New_Downcomer_Stackup[1] * alphad / 12.0;
						Vel_Under_Downcomer[1] = Vel_Under_D;
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						double num4 = Ql / A_SPOUT_CENTER;
						double num5 = num3 * Math.Pow(num4, 2.0);
						D_Head_Loss[2] = num5;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						Calculate_hmb(A_Cntr_Top, A_Cntr_Btm, P_dc[2], Ub, GPM, ref hmb, ref Cee);
						NewBackup(A_Cntr_Top, Cntr_CLD, Liq_Head[1], Dncmr_Depth[2], Pres_Drop[2], RhoFact, hmb, Cee, GPM, alphas, ref A_SPOUT_CENTER, ref hBackup, ref array2[2], ref alphaDCexit_new[2], ref h_clrliq);
						New_Downcomer_Stackup[2] = (float)(hBackup / SysFac);
						New_Percent_Stackup[2] = (float)(100.0 * (double)New_Downcomer_Stackup[2] / Dncmr_Depth[2]);
						Corrected_Clear_Liquid[2] = (float)h_clrliq;
						array[2] = A_Center_Btm + (A_Cntr_Top - A_Center_Btm) * (double)New_Downcomer_Stackup[2] * alphad / Dncmr_Depth[2];
						array[2] = (array[2] + A_Center_Btm) / 2.0 * (double)New_Downcomer_Stackup[2] * alphad / 12.0;
						DVelocity = Top_Vel[1];
						if (Top_Vel[2] > DVelocity)
						{
							DVelocity = Top_Vel[2];
						}
						Vel_Under_Downcomer[2] = num4;
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[2] = 100.0 * QlBw[2] / Downcomer_Choking(CntrTop_W);
						if (D_Choke[2] > Choke)
						{
							Choke = D_Choke[2];
						}
						NewAlphaDC = array2[1];
						if (array2[2] < array2[1])
						{
							NewAlphaDC = array2[2];
						}
						NewAlphaDCexitPerDC[1] = alphaDCexit_new[1];
						NewAlphaDCexitPerDC[2] = alphaDCexit_new[2];
						NewAlphaDCexit = alphaDCexit_new[1];
						if (alphaDCexit_new[2] < alphaDCexit_new[1])
						{
							NewAlphaDCexit = alphaDCexit_new[2];
						}
						NewPctStack = New_Percent_Stackup[1];
						if (NewPctStack < New_Percent_Stackup[2])
						{
							NewPctStack = New_Percent_Stackup[2];
						}
						break;
					}
					case 3:
					{
						Top_Vel[1] = Ql * Pct_Liq_Flow[1] / A_SD_Top;
						Btm_Vel[1] = Ql * Pct_Liq_Flow[1] / A_Side_Btm;
						Top_Vel[3] = Ql * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]) / A_OCntr_Top;
						Btm_Vel[3] = Ql * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]) / A_OffCenter_Btm;
						Downcomer_alpha(ref FRI_New_DcVel_Flood, ref Ub, Ql, ts, A_SD_Top + A_OCntr_Top, A_OffCenter_Btm + A_Side_Btm, ref ResTime, ref alphad, Dncmr_Depth[3]);
						Vel_Under_D = Ql * Pct_Liq_Flow[1] / A_SPOUT_SIDE;
						SPOUT_Loss = num3 * Math.Pow(Vel_Under_D, 2.0);
						Downcomer_Loss = SPOUT_Loss;
						D_Head_Loss[1] = Downcomer_Loss;
						Calculate_hmb(A_SD_Top, A_Side_Btm, P_dc[1], Ub, GPM * Pct_Liq_Flow[1], ref hmb, ref Cee);
						NewBackup(A_SD_Top, SD_CLD, Liq_Head[2], Dncmr_Depth[1], Pres_Drop[1], RhoFact, hmb, Cee, GPM * Pct_Liq_Flow[1], alphas, ref A_SPOUT_SIDE, ref hBackup, ref array2[1], ref alphaDCexit_new[1], ref h_clrliq);
						New_Downcomer_Stackup[1] = (float)(hBackup / SysFac);
						array[1] = A_Side_Btm + (A_SD_Top - A_Side_Btm) * (double)New_Downcomer_Stackup[1] * alphad / Dncmr_Depth[1];
						array[1] = (array[1] + A_Side_Btm) / 2.0 * (double)New_Downcomer_Stackup[1] * alphad / 12.0;
						New_Percent_Stackup[1] = (float)(100.0 * (double)New_Downcomer_Stackup[1] / Dncmr_Depth[1]);
						Corrected_Clear_Liquid[1] = (float)h_clrliq;
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						double num4 = Ql * (1.0 - Pct_Liq_Flow[1]) / A_SPOUT_OFFCTR;
						SPOUT_Loss = num3 * Math.Pow(num4, 2.0);
						double num5 = SPOUT_Loss;
						D_Head_Loss[3] = num5;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						Downcomer_Stackup[3] = RhoFact * ((Pres_Drop[3] + Pres_Drop[2]) / 2.0 * 62.428 / (Rhol1 * 1.8665) + num5) / (SysFac * alphad);
						Calculate_hmb(A_OCntr_Top, A_OCntr_Btm, P_dc[3], Ub, GPM * (1.0 - Pct_Liq_Flow[1]), ref hmb, ref Cee);
						NewBackup(A_OCntr_Top, OC_CLD, (Liq_Head[1] + Liq_Head[3]) / 2.0, Dncmr_Depth[3], (Pres_Drop[2] + Pres_Drop[3]) / 2.0, RhoFact, hmb, Cee, GPM * (1.0 - Pct_Liq_Flow[1]), alphas, ref A_SPOUT_OFFCTR, ref hBackup, ref array2[3], ref alphaDCexit_new[3], ref h_clrliq);
						New_Downcomer_Stackup[3] = (float)(hBackup / SysFac);
						Corrected_Clear_Liquid[3] = (float)h_clrliq;
						array[3] = A_OffCenter_Btm + (A_OCntr_Top - A_OffCenter_Btm) * (double)New_Downcomer_Stackup[3] * alphad / Dncmr_Depth[3];
						array[3] = (array[3] + A_OffCenter_Btm) / 2.0 * Downcomer_Stackup[3] * alphad / 12.0;
						New_Percent_Stackup[3] = (float)(100.0 * (double)New_Downcomer_Stackup[3] / Dncmr_Depth[3]);
						DVelocity = Top_Vel[1];
						if (Top_Vel[3] > DVelocity)
						{
							DVelocity = Top_Vel[3];
						}
						Vel_Under_Downcomer[1] = Vel_Under_D;
						Vel_Under_Downcomer[3] = num4;
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[3] = 100.0 * QlBw[3] / Downcomer_Choking(OCTop_W);
						if (D_Choke[3] > Choke)
						{
							Choke = D_Choke[3];
						}
						NewAlphaDC = array2[1];
						if (array2[3] < NewAlphaDC)
						{
							NewAlphaDC = array2[3];
						}
						NewAlphaDCexitPerDC[1] = alphaDCexit_new[1];
						NewAlphaDCexitPerDC[3] = alphaDCexit_new[3];
						NewAlphaDCexit = alphaDCexit_new[1];
						if (alphaDCexit_new[3] < NewAlphaDCexit)
						{
							NewAlphaDCexit = alphaDCexit_new[3];
						}
						NewPctStack = New_Percent_Stackup[1];
						if (NewPctStack < New_Percent_Stackup[3])
						{
							NewPctStack = New_Percent_Stackup[3];
						}
						break;
					}
					case 4:
					{
						Top_Vel[1] = Ql * Pct_Liq_Flow[1] / A_SD_Top;
						Btm_Vel[1] = Ql * Pct_Liq_Flow[1] / A_Side_Btm;
						Top_Vel[2] = Ql * 2.0 * Pct_Liq_Flow[2] / A_Cntr_Top;
						Btm_Vel[2] = Ql * 2.0 * Pct_Liq_Flow[2] / A_Center_Btm;
						Top_Vel[3] = Ql * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / A_OCntr_Top;
						Btm_Vel[3] = Ql * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / A_OffCenter_Btm;
						Downcomer_alpha(ref FRI_New_DcVel_Flood, ref Ub, Ql, ts, 2.0 * A_SD_Top + A_Cntr_Top, A_Center_Btm + 2.0 * A_Side_Btm, ref ResTime, ref alphad, Dncmr_Depth[2]);
						Downcomer_alpha(ref FRI_New_DcVel_Flood2, ref Ub, Ql, ts, 2.0 * A_OCntr_Top, 2.0 * A_OffCenter_Btm, ref ResTime2, ref alphad2, Dncmr_Depth[3]);
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						if (alphad2 < alphad)
						{
							alphad = alphad2;
						}
						if (ResTime2 < ResTime)
						{
							ResTime = ResTime2;
						}
						Vel_Under_D = Ql * Pct_Liq_Flow[1] / A_SPOUT_SIDE;
						SPOUT_Loss = num3 * Math.Pow(Vel_Under_D, 2.0);
						Downcomer_Loss = SPOUT_Loss;
						D_Head_Loss[1] = Downcomer_Loss;
						Calculate_hmb(A_SD_Top, A_Side_Btm, P_dc[1], Ub, GPM * Pct_Liq_Flow[1], ref hmb, ref Cee);
						NewBackup(A_SD_Top, SD_CLD, Liq_Head[3], Dncmr_Depth[1], Pres_Drop[1], RhoFact, hmb, Cee, GPM * Pct_Liq_Flow[1], alphas, ref A_SPOUT_SIDE, ref hBackup, ref array2[1], ref alphaDCexit_new[1], ref h_clrliq);
						New_Downcomer_Stackup[1] = (float)(hBackup / SysFac);
						array[1] = A_Side_Btm + (A_SD_Top - A_Side_Btm) * (double)New_Downcomer_Stackup[1] * alphad / Dncmr_Depth[1];
						array[1] = (array[1] + A_Side_Btm) / 2.0 * (double)New_Downcomer_Stackup[1] * alphad / 12.0;
						New_Percent_Stackup[1] = (float)(100.0 * (double)New_Downcomer_Stackup[1] / Dncmr_Depth[1]);
						Corrected_Clear_Liquid[1] = (float)h_clrliq;
						Vel_Under_Downcomer[1] = Vel_Under_D;
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						double num4 = Ql * 2.0 * Pct_Liq_Flow[2] / A_SPOUT_CENTER;
						SPOUT_Loss = num3 * Math.Pow(num4, 2.0);
						double num5 = SPOUT_Loss;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						D_Head_Loss[2] = num5;
						Calculate_hmb(A_Cntr_Top, A_Cntr_Btm, P_dc[2], Ub, GPM * 2.0 * Pct_Liq_Flow[2], ref hmb, ref Cee);
						NewBackup(A_Cntr_Top, Cntr_CLD, Liq_Head[3], Dncmr_Depth[2], Pres_Drop[2], RhoFact, hmb, Cee, GPM * 2.0 * Pct_Liq_Flow[2], alphas, ref A_SPOUT_CENTER, ref hBackup, ref array2[2], ref alphaDCexit_new[2], ref h_clrliq);
						New_Downcomer_Stackup[2] = (float)(hBackup / SysFac);
						Corrected_Clear_Liquid[2] = (float)h_clrliq;
						array[2] = A_Center_Btm + (A_Cntr_Top - A_Center_Btm) * (double)New_Downcomer_Stackup[2] * alphad / Dncmr_Depth[2];
						array[2] = (array[2] + A_Center_Btm) / 2.0 * (double)New_Downcomer_Stackup[2] * alphad / 12.0;
						New_Percent_Stackup[2] = (float)(100.0 * (double)New_Downcomer_Stackup[2] / Dncmr_Depth[2]);
						Vel_Under_Downcomer[2] = num4;
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[2] = 100.0 * QlBw[2] / Downcomer_Choking(CntrTop_W);
						if (D_Choke[2] > Choke)
						{
							Choke = D_Choke[2];
						}
						num4 = Ql * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / A_SPOUT_OFFCTR;
						SPOUT_Loss = num3 * Math.Pow(num4, 2.0);
						num5 = SPOUT_Loss;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						D_Head_Loss[3] = num5;
						Calculate_hmb(A_OCntr_Top, A_OCntr_Btm, P_dc[3], Ub, GPM / 2.0, ref hmb, ref Cee);
						NewBackup(A_OCntr_Top, OC_CLD, (Liq_Head[1] + Liq_Head[2]) / 2.0, Dncmr_Depth[3], (Pres_Drop[3] + Pres_Drop[4]) / 2.0, RhoFact, hmb, Cee, GPM / 2.0, alphas, ref A_SPOUT_OFFCTR, ref hBackup, ref array2[3], ref alphaDCexit_new[3], ref h_clrliq);
						New_Downcomer_Stackup[3] = (float)(hBackup / SysFac);
						Corrected_Clear_Liquid[3] = (float)h_clrliq;
						array[3] = A_OffCenter_Btm + (A_OCntr_Top - A_OffCenter_Btm) * (double)New_Downcomer_Stackup[3] * alphad / Dncmr_Depth[3];
						array[3] = (array[3] + A_OffCenter_Btm) / 2.0 * (double)New_Downcomer_Stackup[3] * alphad / 12.0;
						New_Percent_Stackup[3] = (float)(100.0 * (double)New_Downcomer_Stackup[3] / Dncmr_Depth[3]);
						DVelocity = Top_Vel[1];
						if (Top_Vel[2] > DVelocity)
						{
							DVelocity = Top_Vel[2];
						}
						if (Top_Vel[3] > DVelocity)
						{
							DVelocity = Top_Vel[3];
						}
						Vel_Under_Downcomer[3] = num4;
						D_Choke[3] = 100.0 * QlBw[3] / Downcomer_Choking(OCTop_W);
						if (D_Choke[3] > Choke)
						{
							Choke = D_Choke[3];
						}
						NewAlphaDC = array2[1];
						if (array2[2] < NewAlphaDC)
						{
							NewAlphaDC = array2[2];
						}
						if (array2[3] < NewAlphaDC)
						{
							NewAlphaDC = array2[3];
						}
						NewAlphaDCexitPerDC[1] = alphaDCexit_new[1];
						NewAlphaDCexitPerDC[2] = alphaDCexit_new[2];
						NewAlphaDCexitPerDC[3] = alphaDCexit_new[3];
						NewAlphaDCexit = alphaDCexit_new[1];
						if (alphaDCexit_new[2] < NewAlphaDCexit)
						{
							NewAlphaDCexit = alphaDCexit_new[2];
						}
						if (alphaDCexit_new[3] < NewAlphaDCexit)
						{
							NewAlphaDCexit = alphaDCexit_new[3];
						}
						NewPctStack = New_Percent_Stackup[1];
						if (NewPctStack < New_Percent_Stackup[2])
						{
							NewPctStack = New_Percent_Stackup[2];
						}
						if (NewPctStack < New_Percent_Stackup[3])
						{
							NewPctStack = New_Percent_Stackup[3];
						}
						break;
					}
					}
					NewDCBackup = New_Downcomer_Stackup[1];
					if (New_Downcomer_Stackup[2] > New_Downcomer_Stackup[1])
					{
						NewDCBackup = New_Downcomer_Stackup[2];
					}
					if (New_Downcomer_Stackup[3] > NewDCBackup)
					{
						NewDCBackup = New_Downcomer_Stackup[3];
					}
				}
				else
				{
					FRI_New_DcVel_Flood = 0.0;
					double FRI_New_DcVel_Flood2 = 0.0;
					double h_udc = default(double);
					double h_cld = default(double);
					double alpha_e2 = default(double);
					switch (NPass)
					{
					case 1:
					{
						double bW_Side_Btm = BW_Side_Btm;
						double clearance = SD_CLD;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && ((SD_Pan_Wid > 0.0) & (SD_Pan_Wid - SDBtm_W < SD_CLD)))
						{
							clearance = SD_Pan_Wid - SDBtm_W;
						}
						double a_Side_Btm = A_Side_Btm;
						double a_SD_Top = A_SD_Top;
						double lHead = Liq_Head[1];
						double s_alpha = Sieve_alpha[1];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						double p_Drop = Pres_Drop[1];
						double pdc = P_dc[1];
						num = SD_Hiw;
						Sieve_Downcomer_alpha(ref alphad, ref alpha_e, GPM, SD_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime, ref FRI_New_DcVel_Flood, num, Dncmr_Depth[1]);
						Top_Vel[1] = Ql / A_SD_Top;
						Btm_Vel[1] = Ql / A_Side_Btm;
						Downcomer_Loss = h_udc;
						Corrected_Clear_Liquid[1] = (float)h_cld;
						Downcomer_Stackup[1] = h_cld / (SysFac * alphad);
						Percent_Stackup[1] = (float)(100.0 * Downcomer_Stackup[1] / (Dncmr_Depth[1] - SD_Pan));
						Pct_Stack = Percent_Stackup[1];
						array[1] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[1] * alphad / ts;
						array[1] = (array[1] + a_Side_Btm) / 2.0 * Downcomer_Stackup[1] * alphad / 12.0;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && SD_Pan_Wid > 0.0)
						{
							array[1] += (A_SD_Btm - A_Side_Btm) * (SD_Pan + SD_Hiw) / 12.0;
						}
						DBackup = Downcomer_Stackup[1];
						DVelocity = Top_Vel[1];
						D_Head_Loss[1] = Downcomer_Loss;
						Vel_Under_D = Ql * 144.0 / (SD_CLD * BW_Side_Btm);
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						break;
					}
					case 2:
					{
						Top_Vel[1] = Ql / (2.0 * A_SD_Top);
						Btm_Vel[1] = Ql / (2.0 * A_Side_Btm);
						Top_Vel[2] = Ql / A_Cntr_Top;
						Btm_Vel[2] = Ql / A_Center_Btm;
						double bW_Side_Btm = BW_Side_Btm;
						double clearance = SD_CLD;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && ((SD_Pan_Wid > 0.0) & (SD_Pan_Wid - SDBtm_W < SD_CLD)))
						{
							clearance = SD_Pan_Wid - SDBtm_W;
						}
						double a_Side_Btm = A_Side_Btm;
						double a_SD_Top = A_SD_Top;
						double lHead = Liq_Head[2];
						double s_alpha = Sieve_alpha[2];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						double p_Drop = Pres_Drop[1];
						double pdc = P_dc[1];
						num = SD_Hiw;
						Sieve_Downcomer_alpha(ref alphad, ref alpha_e, GPM / 2.0, SD_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime, ref FRI_New_DcVel_Flood, num, Dncmr_Depth[1]);
						Downcomer_Loss = h_udc;
						D_Head_Loss[1] = Downcomer_Loss;
						Corrected_Clear_Liquid[1] = (float)h_cld;
						Downcomer_Stackup[1] = h_cld / (SysFac * alphad);
						Percent_Stackup[1] = (float)(100.0 * Downcomer_Stackup[1] / (Dncmr_Depth[1] - SD_Pan));
						array[1] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[1] * alphad / ts;
						array[1] = (array[1] + a_Side_Btm) / 2.0 * Downcomer_Stackup[1] * alphad / 12.0;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && SD_Pan_Wid > 0.0)
						{
							array[1] += (A_SD_Btm - A_Side_Btm) * (SD_Pan + SD_Hiw) / 12.0;
						}
						Vel_Under_D = Ql * 144.0 / (2.0 * SD_CLD * BW_Side_Btm);
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						bW_Side_Btm = BW_Center_Btm;
						clearance = Cntr_CLD;
						if (((Cntr_Pan > 0.0) | (Cntr_Hiw > 0.0)) && ((Cntr_Pan_Wid > 0.0) & ((Cntr_Pan_Wid - CntrBtm_W) / 2.0 < Cntr_CLD)))
						{
							clearance = (Cntr_Pan_Wid - CntrBtm_W) / 2.0;
						}
						a_Side_Btm = A_Center_Btm;
						a_SD_Top = A_Cntr_Top;
						lHead = Liq_Head[1];
						s_alpha = Sieve_alpha[1];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						p_Drop = Pres_Drop[2];
						pdc = P_dc[2];
						num = Cntr_Hiw;
						Sieve_Downcomer_alpha(ref alphad2, ref alpha_e2, GPM, Cntr_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime2, ref FRI_New_DcVel_Flood2, num, Dncmr_Depth[2]);
						double num5 = h_udc;
						D_Head_Loss[2] = num5;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						Corrected_Clear_Liquid[2] = (float)h_cld;
						Downcomer_Stackup[2] = h_cld / (SysFac * alphad2);
						Percent_Stackup[2] = (float)(100.0 * Downcomer_Stackup[2] / (Dncmr_Depth[2] - Cntr_Pan));
						array[2] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[2] * alphad / ts;
						array[2] = (array[2] + a_Side_Btm) / 2.0 * Downcomer_Stackup[2] * alphad / 12.0;
						if (((Cntr_Pan > 0.0) | (Cntr_Hiw > 0.0)) && Cntr_Pan_Wid > 0.0)
						{
							array[2] += (A_Cntr_Btm - A_Center_Btm) * (Cntr_Pan + Cntr_Hiw) / 12.0;
						}
						DBackup = Downcomer_Stackup[1];
						if (Downcomer_Stackup[2] > Downcomer_Stackup[1])
						{
							DBackup = Downcomer_Stackup[2];
						}
						Pct_Stack = Percent_Stackup[1];
						if (Percent_Stackup[2] > Percent_Stackup[1])
						{
							Pct_Stack = Percent_Stackup[2];
						}
						DVelocity = Top_Vel[1];
						if (Top_Vel[2] > DVelocity)
						{
							DVelocity = Top_Vel[2];
						}
						double num4 = Ql * 144.0 / (Cntr_CLD * BW_Center_Btm);
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[2] = 100.0 * QlBw[2] / Downcomer_Choking(CntrTop_W);
						if (D_Choke[2] > Choke)
						{
							Choke = D_Choke[2];
						}
						if (alphad2 < alphad)
						{
							alphad = alphad2;
						}
						if (alpha_e2 < alpha_e)
						{
							alpha_e = alpha_e2;
						}
						if (ResTime2 < ResTime)
						{
							ResTime = ResTime2;
						}
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						break;
					}
					case 3:
					{
						Top_Vel[1] = Ql * Pct_Liq_Flow[1] / A_SD_Top;
						Btm_Vel[1] = Ql * Pct_Liq_Flow[1] / A_Side_Btm;
						Top_Vel[3] = Ql * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]) / A_OCntr_Top;
						Btm_Vel[3] = Ql * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]) / A_OffCenter_Btm;
						double bW_Side_Btm = BW_Side_Btm;
						double clearance = SD_CLD;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && ((SD_Pan_Wid > 0.0) & (SD_Pan_Wid - SDBtm_W < SD_CLD)))
						{
							clearance = SD_Pan_Wid - SDBtm_W;
						}
						double a_Side_Btm = A_Side_Btm;
						double a_SD_Top = A_SD_Top;
						double lHead = Liq_Head[2];
						double s_alpha = Sieve_alpha[2];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						double p_Drop = Pres_Drop[1];
						double pdc = P_dc[1];
						num = SD_Hiw;
						Sieve_Downcomer_alpha(ref alphad, ref alpha_e, GPM * Pct_Liq_Flow[1], SD_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime, ref FRI_New_DcVel_Flood, num, Dncmr_Depth[1]);
						Downcomer_Loss = h_udc;
						D_Head_Loss[1] = Downcomer_Loss;
						Corrected_Clear_Liquid[1] = (float)h_cld;
						Downcomer_Stackup[1] = h_cld / (SysFac * alphad);
						Percent_Stackup[1] = (float)(100.0 * Downcomer_Stackup[1] / (Dncmr_Depth[1] - SD_Pan));
						array[1] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[1] * alphad / ts;
						array[1] = (array[1] + a_Side_Btm) / 2.0 * Downcomer_Stackup[1] * alphad / 12.0;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && SD_Pan_Wid > 0.0)
						{
							array[1] += (A_SD_Btm - A_Side_Btm) * (SD_Pan + SD_Hiw) / 12.0;
						}
						Vel_Under_D = Ql * 144.0 * Pct_Liq_Flow[1] / (SD_CLD * BW_Side_Btm);
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						bW_Side_Btm = BW_OffCenter_Btm;
						clearance = OC_CLD;
						if (((OC_Pan > 0.0) | (OC_Hiw > 0.0)) && ((OC_Pan_Wid > 0.0) & ((OC_Pan_Wid - OCBtm_W) / 2.0 < OC_CLD)))
						{
							clearance = (OC_Pan_Wid - OCBtm_W) / 2.0;
						}
						a_Side_Btm = A_OffCenter_Btm;
						a_SD_Top = A_OCntr_Top;
						lHead = (Liq_Head[3] + Liq_Head[2]) / 2.0;
						s_alpha = (Sieve_alpha[3] + Sieve_alpha[1]) / 2.0;
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						p_Drop = (Pres_Drop[3] + Pres_Drop[1]) / 2.0;
						pdc = P_dc[3];
						num = OC_Hiw;
						Sieve_Downcomer_alpha(ref alphad2, ref alpha_e2, GPM * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]), OC_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime2, ref FRI_New_DcVel_Flood2, num, Dncmr_Depth[3]);
						double num5 = h_udc;
						D_Head_Loss[3] = num5;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						Corrected_Clear_Liquid[3] = (float)h_cld;
						Downcomer_Stackup[3] = h_cld / (SysFac * alphad2);
						Percent_Stackup[3] = (float)(100.0 * Downcomer_Stackup[3] / (Dncmr_Depth[3] - OC_Pan));
						array[3] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[3] * alphad / ts;
						array[3] = (array[3] + a_Side_Btm) / 2.0 * Downcomer_Stackup[3] * alphad / 12.0;
						if (((OC_Pan > 0.0) | (OC_Hiw > 0.0)) && OC_Pan_Wid > 0.0)
						{
							array[3] += (A_OCntr_Btm - A_OffCenter_Btm) * (OC_Pan + OC_Hiw) / 12.0;
						}
						DBackup = Downcomer_Stackup[1];
						if (Downcomer_Stackup[3] > Downcomer_Stackup[1])
						{
							DBackup = Downcomer_Stackup[3];
						}
						Pct_Stack = Percent_Stackup[1];
						if (Percent_Stackup[3] > Percent_Stackup[1])
						{
							Pct_Stack = Percent_Stackup[3];
						}
						DVelocity = Top_Vel[1];
						if (Top_Vel[3] > DVelocity)
						{
							DVelocity = Top_Vel[3];
						}
						double num4 = Ql * 144.0 * (Pct_Liq_Flow[2] + Pct_Liq_Flow[3]) / (OC_CLD * BW_OffCenter_Btm);
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[3] = 100.0 * QlBw[3] / Downcomer_Choking(OCTop_W);
						if (D_Choke[3] > Choke)
						{
							Choke = D_Choke[3];
						}
						if (alphad2 < alphad)
						{
							alphad = alphad2;
						}
						if (alpha_e2 < alpha_e)
						{
							alpha_e = alpha_e2;
						}
						if (ResTime2 < ResTime)
						{
							ResTime = ResTime2;
						}
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						break;
					}
					case 4:
					{
						Top_Vel[1] = Ql * Pct_Liq_Flow[1] / A_SD_Top;
						Btm_Vel[1] = Ql * Pct_Liq_Flow[1] / A_Side_Btm;
						Top_Vel[2] = Ql * 2.0 * Pct_Liq_Flow[2] / A_Cntr_Top;
						Btm_Vel[2] = Ql * 2.0 * Pct_Liq_Flow[2] / A_Center_Btm;
						Top_Vel[3] = Ql * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / A_OCntr_Top;
						Btm_Vel[3] = Ql * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / A_OffCenter_Btm;
						double bW_Side_Btm = BW_Side_Btm;
						double clearance = SD_CLD;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && ((SD_Pan_Wid > 0.0) & (SD_Pan_Wid - SDBtm_W < SD_CLD)))
						{
							clearance = SD_Pan_Wid - SDBtm_W;
						}
						double a_Side_Btm = A_Side_Btm;
						double a_SD_Top = A_SD_Top;
						double lHead = Liq_Head[3];
						double s_alpha = Sieve_alpha[3];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						double p_Drop = Pres_Drop[1];
						double pdc = P_dc[1];
						num = SD_Hiw;
						Sieve_Downcomer_alpha(ref alphad, ref alpha_e, GPM * Pct_Liq_Flow[1], SD_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime, ref FRI_New_DcVel_Flood, num, Dncmr_Depth[1]);
						Downcomer_Loss = h_udc;
						D_Head_Loss[1] = Downcomer_Loss;
						Corrected_Clear_Liquid[1] = (float)h_cld;
						Downcomer_Stackup[1] = h_cld / (SysFac * alphad);
						Percent_Stackup[1] = (float)(100.0 * Downcomer_Stackup[1] / (Dncmr_Depth[1] - SD_Pan));
						array[1] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[1] * alphad / ts;
						array[1] = (array[1] + a_Side_Btm) / 2.0 * Downcomer_Stackup[1] * alphad / 12.0;
						if (((SD_Pan > 0.0) | (SD_Hiw > 0.0)) && SD_Pan_Wid > 0.0)
						{
							array[1] += (A_SD_Btm - A_Side_Btm) * (SD_Pan + SD_Hiw) / 12.0;
						}
						Vel_Under_D = Ql * 144.0 * Pct_Liq_Flow[1] / (SD_CLD * BW_Side_Btm);
						D_Choke[1] = 100.0 * QlBw[1] / Downcomer_Choking(SDTop_W * 2.0);
						Choke = D_Choke[1];
						bW_Side_Btm = BW_Center_Btm;
						clearance = Cntr_CLD;
						if (((Cntr_Pan > 0.0) | (Cntr_Hiw > 0.0)) && ((Cntr_Pan_Wid > 0.0) & ((Cntr_Pan_Wid - CntrBtm_W) / 2.0 < Cntr_CLD)))
						{
							clearance = (Cntr_Pan_Wid - CntrBtm_W) / 2.0;
						}
						a_Side_Btm = A_Center_Btm;
						a_SD_Top = A_Cntr_Top;
						lHead = Liq_Head[4];
						s_alpha = Sieve_alpha[4];
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						p_Drop = Pres_Drop[2];
						pdc = P_dc[2];
						num = Cntr_Hiw;
						Sieve_Downcomer_alpha(ref alphad2, ref alpha_e2, GPM * 2.0 * Pct_Liq_Flow[2], Cntr_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime2, ref FRI_New_DcVel_Flood2, num, Dncmr_Depth[2]);
						double num5 = h_udc;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						D_Head_Loss[2] = num5;
						Corrected_Clear_Liquid[2] = (float)h_cld;
						Downcomer_Stackup[2] = h_cld / (SysFac * alphad);
						Percent_Stackup[2] = (float)(100.0 * Downcomer_Stackup[2] / (Dncmr_Depth[2] - Cntr_Pan));
						array[2] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[2] * alphad / ts;
						array[2] = (array[2] + a_Side_Btm) / 2.0 * Downcomer_Stackup[2] * alphad / 12.0;
						if (((Cntr_Pan > 0.0) | (Cntr_Hiw > 0.0)) && Cntr_Pan_Wid > 0.0)
						{
							array[2] += (A_Cntr_Btm - A_Center_Btm) * (Cntr_Pan + Cntr_Hiw) / 12.0;
						}
						double num4 = Ql * 144.0 * 2.0 * Pct_Liq_Flow[2] / (Cntr_CLD * BW_Center_Btm);
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[2] = 100.0 * QlBw[2] / Downcomer_Choking(CntrTop_W);
						if (D_Choke[2] > Choke)
						{
							Choke = D_Choke[2];
						}
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						bW_Side_Btm = BW_OffCenter_Btm;
						clearance = OC_CLD;
						if (((OC_Pan > 0.0) | (OC_Hiw > 0.0)) && ((OC_Pan_Wid > 0.0) & ((OC_Pan_Wid - OCBtm_W) / 2.0 < OC_CLD)))
						{
							clearance = (OC_Pan_Wid - OCBtm_W) / 2.0;
						}
						a_Side_Btm = A_OffCenter_Btm;
						a_SD_Top = A_OCntr_Top;
						lHead = (Liq_Head[1] + Liq_Head[2]) / 2.0;
						s_alpha = (Sieve_alpha[1] + Sieve_alpha[2]) / 2.0;
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
						{
							s_alpha = alphas;
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							s_alpha = alphas;
						}
						p_Drop = (Pres_Drop[3] + Pres_Drop[4]) / 2.0;
						pdc = P_dc[3];
						num = OC_Hiw;
						double alphad3 = default(double);
						double alpha_e3 = default(double);
						double ResTime3 = default(double);
						Sieve_Downcomer_alpha(ref alphad3, ref alpha_e3, GPM * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]), OC_Rad, bW_Side_Btm, lHead, s_alpha, clearance, a_Side_Btm, a_SD_Top, p_Drop, RhoFact, ref h_udc, ref h_cld, ref Ub, pdc, ref ResTime3, ref FRI_New_DcVel_Flood2, num, Dncmr_Depth[3]);
						num5 = h_udc;
						if (num5 > Downcomer_Loss)
						{
							Downcomer_Loss = num5;
						}
						D_Head_Loss[3] = num5;
						Corrected_Clear_Liquid[3] = (float)h_cld;
						Downcomer_Stackup[3] = h_cld / (SysFac * alphad);
						Percent_Stackup[3] = (float)(100.0 * Downcomer_Stackup[3] / (Dncmr_Depth[3] - OC_Pan));
						array[3] = a_Side_Btm + (a_SD_Top - a_Side_Btm) * Downcomer_Stackup[3] * alphad / ts;
						array[3] = (array[3] + a_Side_Btm) / 2.0 * Downcomer_Stackup[3] * alphad / 12.0;
						if (((OC_Pan > 0.0) | (OC_Hiw > 0.0)) && OC_Pan_Wid > 0.0)
						{
							array[3] += (A_OCntr_Btm - A_OffCenter_Btm) * (OC_Pan + OC_Hiw) / 12.0;
						}
						DBackup = Downcomer_Stackup[1];
						if (Downcomer_Stackup[2] > Downcomer_Stackup[1])
						{
							DBackup = Downcomer_Stackup[2];
						}
						if (Downcomer_Stackup[3] > DBackup)
						{
							DBackup = Downcomer_Stackup[3];
						}
						Pct_Stack = Percent_Stackup[1];
						if (Percent_Stackup[2] > Percent_Stackup[1])
						{
							Pct_Stack = Percent_Stackup[2];
						}
						if ((double)Percent_Stackup[3] > Pct_Stack)
						{
							Pct_Stack = Percent_Stackup[3];
						}
						DVelocity = Top_Vel[1];
						if (Top_Vel[2] > DVelocity)
						{
							DVelocity = Top_Vel[2];
						}
						if (Top_Vel[3] > DVelocity)
						{
							DVelocity = Top_Vel[3];
						}
						num4 = Ql * 144.0 * (Pct_Liq_Flow[3] + Pct_Liq_Flow[4]) / (OC_CLD * BW_OffCenter_Btm);
						if (num4 > Vel_Under_D)
						{
							Vel_Under_D = num4;
						}
						D_Choke[3] = 100.0 * QlBw[3] / Downcomer_Choking(OCTop_W);
						if (D_Choke[3] > Choke)
						{
							Choke = D_Choke[3];
						}
						if (ResTime2 < ResTime)
						{
							ResTime = ResTime2;
						}
						if (ResTime3 < ResTime)
						{
							ResTime = ResTime3;
						}
						if (alphad2 < alphad)
						{
							alphad = alphad2;
						}
						if (alphad3 < alphad)
						{
							alphad = alphad3;
						}
						if (alpha_e2 < alpha_e)
						{
							alpha_e = alpha_e2;
						}
						if (alpha_e3 < alpha_e)
						{
							alpha_e = alpha_e3;
						}
						if (FRI_New_DcVel_Flood2 > FRI_New_DcVel_Flood)
						{
							FRI_New_DcVel_Flood = FRI_New_DcVel_Flood2;
						}
						break;
					}
					}
					short nPass = NPass;
					for (num2 = 1; num2 <= nPass; num2 = (short)unchecked(num2 + 1))
					{
						Vel_Under_Downcomer[num2] = Ql * 144.0 * Pct_Liq_Flow[num2] / Clearance_Area[num2];
					}
				}
				switch (NPass)
				{
				case 1:
					Dncmr_Holdup = array[1];
					break;
				case 2:
				{
					double num6 = 2.0 * array[1];
					Dncmr_Holdup = array[2];
					if (num6 > Dncmr_Holdup)
					{
						Dncmr_Holdup = num6;
					}
					break;
				}
				case 3:
					Dncmr_Holdup = array[1] + array[3];
					break;
				case 4:
				{
					double num6 = 2.0 * array[1] + array[2];
					Dncmr_Holdup = 2.0 * array[3];
					if (num6 > Dncmr_Holdup)
					{
						Dncmr_Holdup = num6;
					}
					break;
				}
				}
				Dncmr_Holdup *= SysFac;
				double Max_Downcomer_Vel = default(double);
				double Max_Downcomer_Vel_G = default(double);
				Downcomer_Max_Vel(ref Max_Downcomer_Vel, ref Max_Downcomer_Vel_G);
				Max_Percent_DVelocity = 100.0 * DVelocity / Max_Downcomer_Vel;
				Max_Percent_DVelocity_G = 100.0 * DVelocity / Max_Downcomer_Vel_G;
				Max_Percent_DVelocity_New_FRI = FRI_New_DcVel_Flood;
				if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
				{
					Max_Percent_DVelocity_New_FRI = Max_Percent_DVelocity;
				}
				DowncomerHoldup = Dncmr_Holdup * Rhol1;
				TotalTrayHoldup = (Deck_Holdup + Dncmr_Holdup) * Rhol1;
				DC_Clear_Liquid = DBackup * alphad * SysFac;
				New_DC_Clear_Liquid = (double)NewDCBackup * NewAlphaDC * SysFac;
				DC_Clear_Liquid_Percent = (float)(Pct_Stack * alphad * SysFac);
				New_DC_Clear_Liquid_Percent = (float)((double)NewPctStack * NewAlphaDC * SysFac);
			}
		}

		public static void Capacity(double Vaprate, double Liqrate, ref double Cs, ref double Cf, ref double Cb, ref double FRI_FLD, ref double UC, double fluid, ref double limfld, ref double MD_FLD, ref double Glitsch_FLD, double GPM_in, double Vload, double Ab, double Af, double GPM, ref double BWOmin, float FPL, ref double ESF, double fp, double Ql, double DelRho, double AT, ref double Blow_FLD, double Fld_Pcnt, ref double Ub, ref double Entrainment, double Dp, double UC1)
		{
			Cs = Vload / AT;
			Cb = Vload / Ab;
			Cf = Vload / Af;
			double num5 = default(double);
			if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
			{
				double num = 0.28 + 0.0206 * Math.Log(Surf);
				double y = 0.65;
				if (ts > 24.0)
				{
					y = 0.45;
				}
				double num3;
				if (GPM_in < 2.0)
				{
					double num2 = 0.0026 * Math.Pow(GPM_in, 4.0) - 0.0183 * Math.Pow(GPM_in, 3.0) + 0.0511 * Math.Pow(GPM_in, 2.0) - 0.072 * GPM_in + 0.05;
					num3 = Math.Pow(ts / 24.0, y) * (num - num2);
				}
				else
				{
					num3 = Math.Pow(ts / 24.0, y) * (num - 0.0033 * GPM_in);
				}
				double num4 = ((!(Rhov1 < 0.07)) ? 1.0 : ((!(Rhov1 > 0.0002)) ? 0.5 : (0.08535 * Math.Log(Rhov1) + 1.227)));
				num5 = 100.0 * Cf / (num4 * num3 * SysFac);
			}
			double num6 = Math.Pow(Rhov1, 0.1655) / 2.397 * Math.Pow(ts / 12.0, 0.648965);
			double num7 = -0.00772815 - 0.0095387 * Math.Pow(ts / 12.0, 0.394) * Math.Log(ts / 12.0);
			double num8 = Math.Exp(0.006748 - 10.8 / ts - 0.10322 * Math.Log(ts));
			double num9 = num7 * Rhov1 + num8;
			double num10 = num6;
			if (num9 < num10)
			{
				num10 = num9;
			}
			double num11 = 0.6 - 0.06 * Rhov1;
			if (num11 < num10)
			{
				num10 = num11;
			}
			Glitsch_FLD = 100.0 * (Vload + GPM * (double)FPL / 13000.0) / (Ab * num10 * SysFac);
			if (GPM_in < 0.5)
			{
				Glitsch_FLD = 100.0 * Vload / (AT * num10 * 0.78 * SysFac);
			}
			double num12 = Liqrate / (3600.0 * Rhol1 * 0.3);
			double num13 = 0.075;
			double num14 = 0.194 + 0.0512 * Math.Log(Surf) - 0.00588 * Math.Pow(Math.Log(Surf), 2.0);
			double num15 = (0.012 + num14 - 0.3 * num13) * Math.Pow(ts / 14.0, 0.5);
			double num16 = Vload / num15;
			double num17 = num12 + num16;
			MD_FLD = 82.0 * num17 / (SysFac * AT * 1.07);
			double num18 = Math.Pow(ts * 25.4 / 600.0, 1.0 / 3.0);
			if (ts < 23.622)
			{
				num18 = Math.Pow(ts * 25.4 / 600.0, 0.5);
			}
			double num19 = Liqrate / Vaprate * Math.Pow(Rhov1 / Rhol1, 0.5);
			double num20 = 0.5 + 2.9 * Math.Pow(num19, 0.5);
			if (num20 > 1.0)
			{
				num20 = 1.0;
			}
			double num21 = 1.107;
			if (num19 > 0.7)
			{
				num21 = 1.0;
			}
			double num22 = (Rhol1 - Rhov1) / 29.34116;
			if (num22 > 1.0)
			{
				num22 = 1.0;
			}
			double num23 = 0.122 * num18 * num20 * num22 / (1.0 + 1.286 * num19);
			HiFi_FLD = 100.0 * Vload * 0.3048 / (num23 * AT * SysFac);
			HiFi_FLD = HiFi_FLD * 0.82 / 0.9;
			double num24 = 0.122 * num18 * num20 * num21 / (1.0 + 1.286 * num21 * num19);
			double num25 = default(double);
			if (num19 <= 0.03)
			{
				num25 = 1.18 * num24;
			}
			if (num19 > 0.03 && num19 <= 1.0)
			{
				num25 = (1.18 + 0.0516 * (num19 - 0.03)) * num24;
			}
			if (num19 > 1.0)
			{
				num25 = 1.23 * num24;
			}
			double num26 = (HiFi_FLD = 100.0 * Vload * 0.3048 / (num25 * AT * SysFac));
			double x = Rhov1 / (Rhol1 - Rhov1);
			double num27 = Math.Pow(x, 0.04);
			double num28 = 0.20412 * Math.Sqrt(ts);
			double num29 = Math.Pow(Af / Ab, 0.5);
			if (num29 > 1.25)
			{
				num29 = 1.25;
			}
			double num30 = ((Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0) ? (0.8425 * Math.Exp(6.0 / 35.0)) : (0.8425 * Math.Exp(0.12 / (Dp + 0.2))));
			double x2 = 100.0 * fp;
			double num31 = ((!((AT - Af) / AT < 0.02)) ? Math.Pow((AT - Af) / AT, -0.2) : 2.1867241478865562);
			double d = Math.Pow(x2, 0.25) * Math.Pow(0.25 + GPM_in, 0.21);
			d = 1.0 - 1.0 / Math.Exp(d);
			double num32;
			if (GPM_in < 4.0)
			{
				num32 = 1.0;
			}
			else
			{
				num32 = num31 * -0.32 * Math.Pow(1.0 - 4.0 / GPM_in, 1.44);
				num32 = Math.Exp(num32);
			}
			double num33 = 0.522 * num27 * num28 * num29 * num30 * d * num32;
			double num34 = num33 * Ab;
			FRI_FLD = 100.0 * Vload / (num34 * SysFac);
			x = Rhov1 / (Rhol1 - Rhov1);
			num27 = Math.Pow(x, 0.04);
			num28 = Math.Exp(-11.0 / ts);
			num29 = Math.Pow(Af / Ab, 0.5);
			if (num29 > 1.224745)
			{
				num29 = 1.224745;
			}
			num30 = ((Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0) ? Math.Exp(0.68 / (1.23 + 0.24 * Math.Pow(GPM_in, 0.77))) : Math.Exp(0.68 / (Dp + 0.73 + 0.24 * Math.Pow(GPM_in, 0.77))));
			d = Math.Pow(fp, 0.23) * Math.Pow(0.25 + GPM_in, 0.2);
			d = 1.0 - 1.0 / Math.Exp(d);
			num32 = ((!(GPM_in < ts / 6.0)) ? Math.Exp(-0.6 * Math.Pow(1.0 - ts / (6.0 * GPM_in), 2.0)) : 1.0);
			double num35 = 0.9 * num27 * num28 * num29 * num30 * d * num32;
			double num36 = num35 * Af;
			double num37 = (MD_FLD = 100.0 * Vload / (num36 * SysFac));
			ESF = 0.8913 - 0.02715 * Math.Log(Surf / Rhov1);
			ESF = 100.0 * ESF;
			if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0))
			{
				ESF /= 0.9;
			}
			double num38 = Cb;
			num35 = Cb / (FRI_FLD / 100.0);
			num27 = Math.Pow(Rhov1 / DelRho, -0.2);
			num28 = 1.0 / (31.0 + 31.0 * Math.Pow(GPM_in, 0.2));
			num29 = (num38 / num35 - 1.0) * num35 / (num27 * num28);
			double num39 = Vaprate * (FRI_FLD / 100.0) * Math.Pow(10.0, num29);
			Entrainment = 100.0 * num39 / Liqrate;
			if (Entrainment >= 1000.0)
			{
				Entrainment = 999.99;
			}
			double num40 = 1.4 * Math.Pow(DelRho / Rhov1, 0.5);
			num40 /= 1.0 + num40;
			double num41 = 0.8 * AT * num40 * Math.Pow(Surf / DelRho, 0.25) - 1.4 * Ql;
			if (GPM / AT < 20.0)
			{
				num41 = 0.8 * AT * num40 * Math.Pow(Surf / DelRho, 0.25) - 28.0 * AT / 448.831;
			}
			limfld = Vload * 100.0 / num41;
			Blow_FLD = Cb * 90.0 / (0.211 + 0.155 * GPM_in);
			if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				MD_FLD = UC * 0.82;
			}
			if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
			{
				double num42 = UC1 * 0.82;
				SVG_FLD = num5 * 0.82;
			}
			UC = UC1;
		}

		private static void Dist_Ratio(double Ab, double A_OCntr_Btm, ref double Dist_Dncmr_Optimum)
		{
			Distribution_Ratio = 1.0;
			double a = default(double);
			short Sign = default(short);
			double BW = default(double);
			double perimeter = default(double);
			Area2(diam, diam / 2.0 - Dist_Dncmr, ref a, ref Sign, ref BW, ref perimeter);
			double num = A_OCntr_Btm / 2.0 + A_SD_Top + Ab / (double)NPass;
			double num2 = diam / 2.0 - diam / (double)NPass;
			short num3 = 1;
			double a2 = default(double);
			while (true)
			{
				Area2(diam, num2, ref a2, ref Sign, ref BW, ref perimeter);
				Dist_Dncmr_Optimum = diam / 2.0 - num2;
				Distribution_Ratio = a / a2;
				if (Distribution_Ratio < 1.0)
				{
					Distribution_Ratio = a2 / a;
				}
				if (num3 <= 100)
				{
					num3 = checked((short)(num3 + 1));
					double num4 = a2 / num;
					double num5 = Math.Abs(1.0 - num4);
					if (num5 > 0.0001)
					{
						num2 = Math.Pow(num4, 0.5) * num2;
						continue;
					}
					break;
				}
				break;
			}
		}

		private static void SweptBack_Weir(double diam22, double D1, ref double Ab_Loss, ref double SBW_length, ref double Per)
		{
			double area = default(double);
			double pdc = default(double);
			mdlCoreCorrelations.area(diam22, D1, D1 - varCoreSBW_S, ref area, ref pdc);
			double num = Math.Pow(Math.Pow(diam22 / 2.0, 2.0) - Math.Pow(D1 - varCoreSBW_S, 2.0), 0.5) - varCoreSBW_B;
			double num2 = Math.Pow(Math.Pow(diam22 / 2.0, 2.0) - Math.Pow(D1, 2.0), 0.5) - varCoreSBW_A;
			Ab_Loss = area - varCoreSBW_S * (num2 + num) / 144.0;
			SBW_length = 2.0 * (num2 + varCoreSBW_B + Math.Pow(Math.Pow(varCoreSBW_S, 2.0) + Math.Pow(num - num2, 2.0), 0.5));
			physicalSideSweptBackInInches = SBW_length;
			double a = default(double);
			short Sign = default(short);
			double BW = default(double);
			double perimeter = default(double);
			Area2(diam22, D1 - varCoreSBW_S, ref a, ref Sign, ref BW, ref perimeter);
			Per = SBW_length - BW + perimeter;
			SBW_length = 0.85 * SBW_length + 0.15 * BW;
		}

		private static void BubCapDelp(double Ub, ref double alpha, ref double HS, double GPM6, double BW, ref double GasHead, ref double Froth_Hgt, short NR, double HOW, double Ab, ref double DelP_Bub, ref double FAC, double Weir_Location, short Flow)
		{
			DelP_Bub = 0.0;
			GasHead = 0.0;
			AT = Math.PI * Math.Pow(diam / 2.0, 2.0) / 144.0;
			double usInMProSec = 0.3048 * Ub * Ab / AT;
			double alpha_t = default(double);
			BubCap_alpha(ref alpha_t, usInMProSec);
			alpha = alpha_t;
			double num = Math.Pow(Rhov1, 0.5) * (Ub * Ab / (double)Openings) / (Area_Between_Caps / 144.0);
			double num2 = 0.3 * Math.Pow(num * (HOW - Slot_Height_Bubcap + 0.48 * Math.Pow(GPM6 / BW, 0.6666666666)), 0.75);
			double num3 = HOW + 0.48 * Math.Pow(GPM6 / BW, 0.6666666666) - num2;
			if (num3 < 0.0)
			{
				num3 = 0.0;
			}
			double num4 = num;
			if (num4 > 9.0)
			{
				num4 = 9.0;
			}
			double y = -6.245 + 4.486 * num4 - 0.5779 * num4 * num4 + 0.0219 * num4 * num4 * num4;
			double y2 = 0.000312 * num4;
			double num5 = Math.Pow(Math.Pow(1.0 / (1.0 + num4), y2), y);
			double x = num5 - 0.966;
			double num6 = ((Flow != 1) ? (2.0 * Math.Pow(Math.Pow(diam / 2.0, 2.0) - Math.Pow(Weir_Location + First_Row_Space, 2.0), 0.5)) : (2.0 * Math.Pow(Math.Pow(diam / 2.0, 2.0) - Math.Pow(Weir_Location - First_Row_Space, 2.0), 0.5)));
			double bubCap_Pitch = BubCap_Pitch;
			double num7 = Openings / (float)NR;
			double num8 = Conversion.Int(num6 / BubCap_Pitch);
			double num9 = num8 * CapOD * Cap_Hgt;
			if (num3 < Cap_Hgt)
			{
				num9 = num8 * CapOD * num3;
			}
			double num10 = num3 * num6 - num9;
			if (num3 < Cap_Hgt)
			{
				num10 = Cap_Hgt * num6 - num9;
			}
			double x2 = num10 / (Cap_Hgt + Cap_Hgt + bubCap_Pitch + bubCap_Pitch);
			double num11 = 1.28 * Math.Pow(x, 2.0) * bubCap_Pitch * Math.Pow(GPM6 / num10, 2.0) / Math.Pow(x2, 1.3333333333333333);
			short num12 = 2;
			double num13 = num3 + num11;
			checked
			{
				while (true)
				{
					num6 = ((Flow != 1) ? (2.0 * Math.Pow(Math.Pow(diam / 2.0, 2.0) - Math.Pow(Weir_Location + First_Row_Space + (double)(num12 - 1) * BubCap_Row_Spacing, 2.0), 0.5)) : (2.0 * Math.Pow(Math.Pow(diam / 2.0, 2.0) - Math.Pow(Weir_Location - First_Row_Space - (double)(num12 - 1) * BubCap_Row_Spacing, 2.0), 0.5)));
					double num14 = Conversion.Int(num6 / BubCap_Pitch);
					num9 = num14 * CapOD * Cap_Hgt;
					if (num13 < Cap_Hgt)
					{
						num9 = num14 * CapOD * num13;
					}
					num10 = num13 * num6 - num9;
					if (num13 < Cap_Hgt)
					{
						num10 = Cap_Hgt * num6 - num9;
					}
					x2 = num10 / (num14 * (Cap_Hgt + Cap_Hgt + CapOD + (BubCap_Pitch - CapOD)));
					if (num13 < Cap_Hgt)
					{
						x2 = num10 / (num14 * (num13 + num13 + (BubCap_Pitch - CapOD)));
					}
					num11 = 1.28 * Math.Pow(x, 2.0) * bubCap_Pitch * Math.Pow(GPM6 / num10, 2.0) / Math.Pow(x2, 1.3333333333333333);
					if (num12 >= NR)
					{
						break;
					}
					num12 = (short)(num12 + 1);
					num13 += num11;
				}
				DelP_Bub = Zero_Seal_Delta_P + num3 - Slot_Height_Bubcap;
				HS = (num3 + num13) / 2.0;
				Froth_Hgt = HS / alpha;
			}
		}

		private static void Calculate_hmb(double Top_A, double Btm_A, float pdc, double Ub, double GPM, ref double hmb, ref double Cee)
		{
			double num = Math.Pow(Top_A * Btm_A, 0.5);
			double num2 = 144.0 * num / (double)pdc;
			double num3 = 0.00223 * GPM / num;
			double num4 = num3 + 1.38 * Math.Pow(Ub, 0.54) * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.22);
			double num5 = 1.294 * Math.Pow(Viscl, 0.2) * Math.Pow(num4, 1.8) * Math.Pow(Rhol1, 0.8) / (4.0086858491365422 * Math.Pow(Surf, 0.6) * Math.Pow(Rhol1 - Rhov1, 0.4));
			double x = 496.0 * num2 * Rhol1 * num4 / Viscl;
			double num6 = ((!(num5 > 1.0)) ? Math.Pow((1.0 - num5) * (Rhol1 - Rhov1) / Rhov1, 0.24) : 0.001);
			num6 = 14.28 * Math.Pow(x, 0.2) * (Math.Pow(num4, 2.0) / 32.174) * (1.0 + 1.0 / num6);
			hmb = num6 * 0.0254;
			Cee = ((Rhol1 - Rhov1) / Rhov1 - 72.0) / 23.0;
			if (Cee > 30.0)
			{
				Cee = 1.0;
			}
			else
			{
				Cee = (Math.Exp(Cee) - Math.Exp(0.0 - Cee)) / (Math.Exp(Cee) + Math.Exp(0.0 - Cee));
			}
			Cee = 1.11 * Math.Exp(1.62 * Viscl) - Cee;
			if (Cee > 5.0)
			{
				Cee = 5.0;
			}
		}

		private static double Dp_exit(double mue, double rhol_SI, double v_spout, double alphaDCexit)
		{
			return mue * rhol_SI * Math.Pow(v_spout, 2.0) / alphaDCexit;
		}

		private static double Alpha_DC(double alpha, double AlphaDC_exit, double C_factor)
		{
			return alpha + (AlphaDC_exit - alpha) * (1.0 - (C_factor + 1.0) / 3.0 + C_factor / 4.0);
		}

		private static void NewBackup(double ADCtop_US, double ClrDC, double Liq_Head, double Dncmr_Depth, double Pres_Drop, double RhoFact, double hmb, double C_factor, double GPM, double alphas, ref double A_SPOUT, ref double hBackup, ref double alphaDC_new, ref double alphaDCexit_new, ref double h_clrliq)
		{
			double num = Liq_Head * RhoFact;
			double num2 = (num - (ClrDC * (2.0 * alphas - ClrDC * 2.0 * Math.Pow(alphas, 2.0) / num) + Math.Pow(ClrDC, 2.0) * Math.Pow(alphas, 2.0) / num)) * (Rhol1 - Rhov1) * 32.174 * 0.124;
			double zeta = 0.4;
			double mue = 0.75;
			double num3 = Rhol1 * 16.0185;
			double num4 = Rhov1 * 16.0185;
			double num5 = GPM * 0.22712 / 3600.0;
			double aDCtop = ADCtop_US * 0.092903;
			double num6 = A_SPOUT * 0.092903;
			double v_spout = num5 / num6;
			double num7 = Dncmr_Depth * 0.0254;
			double num8 = Pres_Drop * 133.32;
			hBackup = num7;
			short num9 = 1;
			checked
			{
				double num10;
				double num12;
				double num13;
				do
				{
					num10 = AlphaDC_exit(alphas, C_factor, hmb, hBackup);
					double num11 = Delp_entry(hBackup, num3, num5, num6, aDCtop, num7, zeta);
					num12 = Dp_exit(mue, num3, v_spout, num10);
					num13 = Alpha_DC(alphas, num10, C_factor);
					double num14 = (num8 + num12 + num2 - num11) / (num13 * 9.81 * (num3 - num4));
					if (Math.Abs(hBackup - num14) < 0.001)
					{
						break;
					}
					hBackup = (num14 + hBackup) / 2.0;
					num9 = (short)unchecked(num9 + 1);
				}
				while (num9 <= 100);
				hBackup /= 0.0254;
				alphaDC_new = num13;
				alphaDCexit_new = num10;
				h_clrliq = (num8 + num12 + num2) / (9.81 * (num3 - num4)) / 0.0254;
			}
		}

		private static void SetCartridgeData(ref double Ab, ref double Af, ref float[] P_dc, ref double dist_SD_Btm, ref double BW, double aSdTopValue, double aSdBtmValue, double aPkgTopWidthValue, double aPkgBtmWidthValue, double aAreaSDTopValue, ref double aAreaSDBtmValue, double aTopPerimeterValue, double aBtmPerimeterValue, double aBwValue, double aAbValue)
		{
			dist_SD_Top = aSdTopValue;
			dist_SD_Btm = aSdBtmValue;
			Pkg_Top_width = aPkgTopWidthValue;
			Pkg_Btm_width = aPkgBtmWidthValue;
			A_SD_Top = aAreaSDTopValue;
			A_Side_Btm = aAreaSDBtmValue;
			P_dc[1] = (float)((aTopPerimeterValue + aBtmPerimeterValue) / 2.0);
			BW = aBwValue;
			Ab = aAbValue;
			double a = default(double);
			short Sign = default(short);
			double BW2 = default(double);
			double perimeter = default(double);
			Area2(diam, dist_SD_Top, ref a, ref Sign, ref BW2, ref perimeter);
			Af = mdlSupport.Min(AT - a, 1.15 * Ab);
		}

		public static void Geometry(ref double AT, ref double AD, ref double BWOmin, ref float FPL, ref double Ab, ref double Af, ref double Slot_Area, ref double fp, ref double BWOmin_Display, ref double Dp, double A_SPOUT, ref float Openings, ref double[] Dncmr_Depth, ref float[] P_dc, bool bFPAsInput, CTrayGeometry geom)
		{
			SteparcDesign = false;
			ConstrictionFactorBelowMinimum = false;
			ExtremeDCSloping = false;
			short num = 0;
			checked
			{
				while (num != 4)
				{
					num = (short)(num + 1);
					Panel_Weir_Length[num] = 0.0;
					Deck_Panel_Width[num] = 0.0;
					Deck_Area[num] = 0.0;
					Clearance_Area[num] = 0.0;
					No_rows[num] = 0;
				}
				P_dc[1] = 0f;
				Dncmr_Depth[1] = 0.0;
				Bottom_to_Top_Area_Pct[1] = 0.0;
				Downcomer_Pct_Top_Area[1] = 0.0;
				P_dc[2] = 0f;
				Dncmr_Depth[2] = 0.0;
				Bottom_to_Top_Area_Pct[2] = 0.0;
				Downcomer_Pct_Top_Area[2] = 0.0;
				P_dc[3] = 0f;
				Dncmr_Depth[3] = 0.0;
				Bottom_to_Top_Area_Pct[3] = 0.0;
				Downcomer_Pct_Top_Area[3] = 0.0;
				Outboard_Clearance_Blanking = 0;
				swlt_full = 0.0;
				swlb_full = 0.0;
				cwlt_full = 0.0;
				cwlb_full = 0.0;
				owlt_in_full = 0.0;
				owlt_out_full = 0.0;
				owlb_in_full = 0.0;
				owlb_out_full = 0.0;
				owlt_in_eff = 0.0;
				owlt_out_eff = 0.0;
				owlb_in_eff = 0.0;
				owlb_out_eff = 0.0;
				switch (Type_Material)
				{
				case "PP":
					Valve_Metal_Density = 56.1852;
					break;
				case "PVC":
					Valve_Metal_Density = 84.2778;
					break;
				case "PVDF":
					Valve_Metal_Density = 110.49755999999999;
					break;
				case "GRP":
					Valve_Metal_Density = 118.61319999999999;
					break;
				case "PFA":
					Valve_Metal_Density = 134.22019999999998;
					break;
				case "Graphite":
					Valve_Metal_Density = 140.463;
					break;
				case "Ceramic":
					Valve_Metal_Density = 166.05848;
					break;
				case "3.0255":
				case "Aluminum":
					Valve_Metal_Density = 168.5556;
					break;
				case "3.7025":
				case "3.7035":
				case "3.7235":
				case "Titanium Gr. 1":
					Valve_Metal_Density = 281.55028;
					break;
				case "Zircon":
					Valve_Metal_Density = 406.40628;
					break;
				case "1.4512":
				case "1.4016":
				case "409":
				case "430":
					Valve_Metal_Density = 480.6956;
					break;
				case "1.0330":
				case "1.0338":
				case "1,4000":
				case "410 S":
				case "Carbon Steel":
					Valve_Metal_Density = 482.56844;
					break;
				case "1.4410":
					Valve_Metal_Density = 483.817;
					break;
				case "1.4507":
					Valve_Metal_Density = 487.56267999999994;
					break;
				case "1.4462":
				case "Duplex":
					Valve_Metal_Density = 491.93264;
					break;
				case "1.4514":
				case "1.4307":
				case "321":
					Valve_Metal_Density = 493.1812;
					break;
				case "1.4539":
				case "1.4571":
				case "904 L":
				case "316 Ti":
					Valve_Metal_Density = 496.3026;
					break;
				case "1.4529":
					Valve_Metal_Density = 499.424;
					break;
				case "1.4301":
				case "1.4306":
				case "1.4401":
				case "1.4404":
				case "1.4435":
				case "1.4439":
				case "304":
				case "304 L":
				case "316":
				case "316 L":
				case "317 L":
					Valve_Metal_Density = 501.29683999999992;
					break;
				case "AL6XN":
					Valve_Metal_Density = 502.54540000000003;
					break;
				case "2.4660":
					Valve_Metal_Density = 504.41823999999997;
					break;
				case "2.4858":
					Valve_Metal_Density = 508.16392;
					break;
				case "2.4603":
					Valve_Metal_Density = 513.15816000000007;
					break;
				case "2.0321":
				case "Brass":
					Valve_Metal_Density = 524.3952;
					break;
				case "2.4856":
					Valve_Metal_Density = 526.89231999999993;
					break;
				case "2.4816":
					Valve_Metal_Density = 528.76516;
					break;
				case "2.4602":
				case "Alloy C22":
					Valve_Metal_Density = 542.4993199999999;
					break;
				case "2.4360":
				case "Monel":
					Valve_Metal_Density = 549.3664;
					break;
				case "2.4819":
				case "2.4066":
				case "Alloy C276":
					Valve_Metal_Density = 554.98492;
					break;
				case "2.0060":
				case "2.4610":
				case "Copper":
				case "Alloy C4":
					Valve_Metal_Density = 555.6092;
					break;
				case "2.4617":
				case "Alloy B2":
					Valve_Metal_Density = 575.58616000000006;
					break;
				default:
					Valve_Metal_Density = 490.68;
					break;
				}
				AT = Math.PI * Math.Pow(diam / 2.0, 2.0) / 144.0;
				double BW = default(double);
				if ((diam <= 32.0) & (pkgtray_index > 0f) & (Operators.CompareString(Type_Downcomer, "CARTRIDGE", TextCompare: false) == 0))
				{
					double num2 = 0.0;
					float num3 = pkgtray_index;
					double dist_SD_Btm = default(double);
					if (num3 == 1f)
					{
						double aAreaSDBtmValue = 0.0702;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 2.625, 2.625, 2.375, 2.375, 0.0702, ref aAreaSDBtmValue, 10.3125, 10.3125, 5.0, 0.366);
					}
					else if (num3 == 2f)
					{
						double aAreaSDBtmValue = 0.168;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 2.5, 2.5, 3.5, 3.5, 0.168, ref aAreaSDBtmValue, 16.875, 16.875, 8.0, 0.437);
					}
					else if (num3 == 3f)
					{
						double aAreaSDBtmValue = 0.139;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.0, 3.0, 3.0, 3.0, 0.139, ref aAreaSDBtmValue, 23.0625, 23.0625, 10.375, 0.565);
					}
					else if (num3 == 4f)
					{
						double aAreaSDBtmValue = 0.1007;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.625, 3.625, 2.375, 2.375, 0.107, ref aAreaSDBtmValue, 20.6875, 20.6875, 9.5, 0.667);
					}
					else if (num3 == 5f)
					{
						double aAreaSDBtmValue = 0.0805;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.0, 4.0, 2.0, 2.0, 0.0805, ref aAreaSDBtmValue, 19.1875, 19.1875, 9.0, 0.725);
					}
					else if (num3 == 6f)
					{
						double aAreaSDBtmValue = 0.053;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.5, 4.5, 1.5, 1.5, 0.053, ref aAreaSDBtmValue, 16.625, 16.625, 7.875, 0.814);
					}
					else if (num3 == 7f)
					{
						double aAreaSDBtmValue = 0.2296;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 2.875, 2.875, 4.125, 4.125, 0.2296, ref aAreaSDBtmValue, 19.4375, 19.4375, 9.25, 0.61);
					}
					else if (num3 == 8f)
					{
						double aAreaSDBtmValue = 0.1985;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.625, 3.625, 3.375, 3.375, 0.1985, ref aAreaSDBtmValue, 26.5, 26.5, 12.0, 0.708);
					}
					else if (num3 == 9f)
					{
						double aAreaSDBtmValue = 0.1584;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.125, 4.125, 3.0, 3.0, 0.1584, ref aAreaSDBtmValue, 19.375, 19.375, 9.25, 0.856);
					}
					else if (num3 == 10f)
					{
						double aAreaSDBtmValue = 0.1309;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.625, 4.625, 2.5, 2.5, 0.1309, ref aAreaSDBtmValue, 23.3125, 23.3125, 10.875, 0.94);
					}
					else if (num3 == 11f)
					{
						double aAreaSDBtmValue = 0.0946;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 5.125, 5.125, 2.0, 2.0, 0.0946, ref aAreaSDBtmValue, 20.6875, 20.6875, 9.625, 1.118);
					}
					else if (num3 == 12f)
					{
						double aAreaSDBtmValue = 0.2972;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.75, 3.75, 4.25, 4.25, 0.2972, ref aAreaSDBtmValue, 31.5625, 31.5625, 14.125, 0.932);
					}
					else if (num3 == 13f)
					{
						double aAreaSDBtmValue = 0.226;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.5, 4.5, 3.5, 3.5, 0.226, ref aAreaSDBtmValue, 28.9375, 28.9375, 13.25, 1.112);
					}
					else if (num3 == 14f)
					{
						double aAreaSDBtmValue = 0.1598;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 5.25, 5.25, 2.75, 2.75, 0.1598, ref aAreaSDBtmValue, 25.9375, 25.9375, 12.125, 1.283);
					}
					else if (num3 == 15f)
					{
						double aAreaSDBtmValue = 0.1007;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 6.0, 6.0, 2.0, 2.0, 0.1007, ref aAreaSDBtmValue, 22.25, 22.25, 10.625, 1.444);
					}
					else if (num3 == 16f)
					{
						double aAreaSDBtmValue = 0.0581;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 6.625, 6.625, 1.375, 1.375, 0.0581, ref aAreaSDBtmValue, 18.625, 18.625, 9.0, 1.569);
					}
					else if (num3 == 17f)
					{
						double aAreaSDBtmValue = 0.152;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 6.875, 6.875, 2.5, 2.5, 0.152, ref aAreaSDBtmValue, 26.875, 26.875, 12.75, 1.783);
					}
					else if (num3 == 18f)
					{
						double aAreaSDBtmValue = 0.5761;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.0, 3.0, 7.0, 7.0, 0.5761, ref aAreaSDBtmValue, 27.25, 27.25, 13.0, 0.831);
					}
					else if (num3 == 19f)
					{
						double aAreaSDBtmValue = 0.3853;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 3.0, 5.0, 7.0, 3.0, 0.5761, ref aAreaSDBtmValue, 27.25, 27.25, 13.0, 1.216);
					}
					else if (num3 == 20f)
					{
						double aAreaSDBtmValue = 0.395;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.875, 4.875, 5.125, 5.125, 0.395, ref aAreaSDBtmValue, 27.25, 27.25, 13.0, 1.452);
					}
					else if (num3 == 21f)
					{
						double aAreaSDBtmValue = 0.2499;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 4.875, 6.125, 5.125, 3.875, 0.4069, ref aAreaSDBtmValue, 27.25, 27.25, 13.0, 1.618);
					}
					else if (num3 == 22f)
					{
						double aAreaSDBtmValue = 0.305;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 5.875, 5.875, 4.125, 4.125, 0.305, ref aAreaSDBtmValue, 27.25, 27.25, 13.0, 1.743);
					}
					else if (num3 == 23f)
					{
						double aAreaSDBtmValue = 0.2602;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 6.5, 6.5, 3.5, 3.5, 0.2602, ref aAreaSDBtmValue, 32.625, 32.625, 15.25, 1.915);
					}
					else if (num3 == 24f)
					{
						double aAreaSDBtmValue = 0.2054;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 7.0, 7.0, 3.0, 3.0, 0.2054, ref aAreaSDBtmValue, 30.25, 30.25, 14.25, 2.049);
					}
					else if (num3 == 25f)
					{
						double aAreaSDBtmValue = 0.1699;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 7.5, 7.5, 2.5, 2.5, 0.1699, ref aAreaSDBtmValue, 27.8125, 27.8125, 13.25, 2.179);
					}
					else if (num3 == 26f)
					{
						double aAreaSDBtmValue = 0.2305;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 9.375, 9.375, 3.0, 3.0, 0.2305, ref aAreaSDBtmValue, 33.25, 33.25, 16.125, 3.11);
					}
					else if (num3 == 27f)
					{
						double aAreaSDBtmValue = 0.1271;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 10.375, 10.375, 2.0, 2.0, 0.1271, ref aAreaSDBtmValue, 27.8125, 27.8125, 13.5, 3.64);
					}
					else if (num3 == 28f)
					{
						double aAreaSDBtmValue = 0.5838;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 6.625, 6.625, 6.0, 6.0, 0.5838, ref aAreaSDBtmValue, 35.75, 35.75, 17.0, 2.32);
					}
					else if (num3 == 29f)
					{
						double aAreaSDBtmValue = 0.556;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 7.125, 7.125, 5.5, 5.5, 0.556, ref aAreaSDBtmValue, 45.5, 45.5, 20.875, 2.455);
					}
					else if (num3 == 30f)
					{
						double aAreaSDBtmValue = 0.4854;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 7.625, 7.625, 5.0, 5.0, 0.4854, ref aAreaSDBtmValue, 42.5, 43.5, 20.125, 2.56);
					}
					else if (num3 == 31f)
					{
						double aAreaSDBtmValue = 0.4196;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 8.125, 8.125, 4.5, 4.5, 0.4196, ref aAreaSDBtmValue, 41.5, 41.5, 19.375, 2.79);
					}
					else if (num3 == 32f)
					{
						double aAreaSDBtmValue = 0.3521;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 8.625, 8.625, 4.0, 4.0, 0.3521, ref aAreaSDBtmValue, 39.25, 39.25, 18.5, 2.95);
					}
					else if (num3 == 33f)
					{
						double aAreaSDBtmValue = 0.2901;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 9.125, 9.125, 3.5, 3.5, 0.2901, ref aAreaSDBtmValue, 36.875, 36.875, 17.5, 3.11);
					}
					else if (num3 == 34f)
					{
						double aAreaSDBtmValue = 0.2318;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 9.625, 9.625, 3.0, 3.0, 0.2318, ref aAreaSDBtmValue, 34.25, 34.25, 16.375, 3.24);
					}
					else if (num3 == 35f)
					{
						double aAreaSDBtmValue = 0.1773;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 10.125, 10.125, 2.5, 2.5, 0.1773, ref aAreaSDBtmValue, 31.375, 31.375, 15.125, 3.42);
					}
					else if (num3 == 36f)
					{
						double aAreaSDBtmValue = 0.1278;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 10.625, 10.625, 2.0, 2.0, 0.1278, ref aAreaSDBtmValue, 28.125, 28.125, 13.625, 3.54);
					}
					else if (num3 == 37f)
					{
						double aAreaSDBtmValue = 0.4243;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 8.375, 8.375, 4.5, 4.5, 0.4243, ref aAreaSDBtmValue, 41.8125, 41.8125, 19.5, 2.96);
					}
					else if (num3 == 38f)
					{
						double aAreaSDBtmValue = 0.2403;
						SetCartridgeData(ref Ab, ref Af, ref P_dc, ref dist_SD_Btm, ref BW, 10.375, 10.375, 3.0, 3.0, 0.2403, ref aAreaSDBtmValue, 35.25, 35.25, 16.875, 3.625);
					}
					AD = A_SD_Top;
					if (SD_Bw <= 0.0)
					{
						SD_Bw = BW;
					}
					swlt_full = BW;
					if (swlt_pick > 0.0)
					{
						SD_Bw = swlt_pick;
					}
					else
					{
						SD_Bw = BW;
					}
					swlb_full = BW_Side_Btm;
					if (swlb_blank > 0.0)
					{
						BW_Side_Btm = swlb_blank;
					}
					BWOmin = SD_Bw;
					BWOmin_Display = SD_Bw;
					FPL = (float)(dist_SD_Btm + dist_SD_Top);
					Downcomer_Pct_Top_Area[1] = A_SD_Top / AT * 100.0;
					Bottom_to_Top_Area_Pct[1] = 100.0 * A_Side_Btm / A_SD_Top;
					Dncmr_Depth[1] = ts + SD_Pan + SD_How;
					Panel_Weir_Length[1] = SD_Bw;
					Deck_Panel_Width[1] = FPL;
					Deck_Area[1] = Ab;
					double a_Side_Btm = A_Side_Btm;
					Min_FPL = FPL;
					BW_Side_Btm = BW;
					Clearance_Area[1] = BW * SD_CLD;
				}
				else
				{
					Distribution_Ratio = 1.0;
					if (NPass < 3)
					{
						Flag_Dist_Ratio = Conversions.ToBoolean("False");
					}
					dist_SD_Top = diam / 2.0 - SDTop_W;
					short Sign = default(short);
					double perimeter = default(double);
					Area2(diam, dist_SD_Top, ref A_SD_Top, ref Sign, ref BW, ref perimeter);
					bool isCustomDcDesign = geom.IsCustomDcDesign;
					bool isModarcDcDesign = geom.IsModarcDcDesign;
					bool flag = unchecked(isModarcDcDesign || isCustomDcDesign);
					double uS = default(double);
					double uS2 = default(double);
					double uS3 = default(double);
					double uS4 = default(double);
					double uS5 = default(double);
					double uS6 = default(double);
					double uS7 = default(double);
					double uS8 = default(double);
					double uS9 = default(double);
					double uS10 = default(double);
					double uS11 = default(double);
					double uS12 = default(double);
					double uS13 = default(double);
					double uS14 = default(double);
					double uS15 = default(double);
					double uS16 = default(double);
					double num4 = default(double);
					double uS17 = default(double);
					double uS18 = default(double);
					double num5 = default(double);
					double uS19 = default(double);
					double uS20 = default(double);
					double num6 = default(double);
					double uS21 = default(double);
					double uS22 = default(double);
					double num7 = default(double);
					if (flag)
					{
						CDowncomer cDowncomer = geom.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
						CDowncomer cDowncomer2 = geom.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
						CDowncomer cDowncomer3 = geom.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
						geom.CalculateCustomDcDataIfModarc();
						uS = cDowncomer.TopArea.US;
						uS2 = cDowncomer.BottomArea.US;
						uS3 = cDowncomer.OutletWeirPicketing.US;
						uS4 = cDowncomer.ClearanceBlanking.US;
						uS5 = cDowncomer2.TopArea.US;
						uS6 = cDowncomer2.BottomArea.US;
						uS7 = cDowncomer2.OutletWeirPicketing.US;
						uS8 = cDowncomer2.ClearanceBlanking.US;
						uS9 = cDowncomer3.TopArea.US;
						uS10 = cDowncomer3.BottomArea.US;
						uS11 = cDowncomer3.OutletWeirPicketingInboard.US;
						uS12 = cDowncomer3.OutletWeirPicketingOutboard.US;
						uS13 = cDowncomer3.ClearanceBlankingInboard.US;
						uS14 = cDowncomer3.ClearanceBlankingOutboard.US;
						switch (NPass)
						{
						case 1:
							uS15 = geom.ActiveAreaA.US;
							uS16 = geom.FlowpathLengthA.US;
							num4 = uS15 + uS;
							break;
						case 2:
							uS15 = geom.ActiveAreaA.US;
							uS16 = geom.FlowpathLengthA.US;
							num4 = uS15 + uS;
							uS17 = geom.ActiveAreaB.US;
							uS18 = geom.FlowpathLengthB.US;
							num5 = uS17 + uS5 / 2.0;
							break;
						case 3:
							uS15 = geom.ActiveAreaA.US;
							uS16 = geom.FlowpathLengthA.US;
							num4 = uS15 + uS;
							uS17 = geom.ActiveAreaB.US;
							uS18 = geom.FlowpathLengthB.US;
							num5 = uS17 + uS9 / 2.0;
							uS19 = geom.FlowpathLengthC.US;
							uS20 = geom.ActiveAreaC.US;
							num6 = uS20 + uS9 / 2.0;
							break;
						case 4:
							uS15 = geom.ActiveAreaA.US;
							uS16 = geom.FlowpathLengthA.US;
							num4 = uS15 + uS;
							uS17 = geom.ActiveAreaB.US;
							uS18 = geom.FlowpathLengthB.US;
							num5 = uS17 + uS5 / 2.0;
							uS19 = geom.FlowpathLengthC.US;
							uS20 = geom.ActiveAreaC.US;
							num6 = uS20 + uS9 / 2.0;
							uS21 = geom.FlowpathLengthD.US;
							uS22 = geom.ActiveAreaD.US;
							num7 = uS22 + uS9 / 2.0;
							break;
						}
					}
					if (flag)
					{
						A_SD_Top = uS;
						BW = uS3;
					}
					Downcomer_Pct_Top_Area[1] = A_SD_Top / AT * 100.0;
					double pdc = BW + perimeter;
					double num2 = 0.0;
					if (!(coreSWEPTBACK <= 0f))
					{
						num2 = 0.0;
						if (!flag)
						{
							double d = diam / 2.0 - SDTop_W;
							double SBW_length = default(double);
							double Per = default(double);
							SweptBack_Weir(diam, d, ref num2, ref SBW_length, ref Per);
							pdc = Per;
							BW = SBW_length;
						}
					}
					swlt_full = BW;
					if (swlt_pick > 0.0)
					{
						SD_Bw = swlt_pick;
					}
					else
					{
						SD_Bw = BW;
					}
					double dist_SD_Btm = diam / 2.0 - SDBtm_W;
					Area2(diam, dist_SD_Btm, ref A_Side_Btm, ref Sign, ref BW_Side_Btm, ref perimeter);
					if (flag)
					{
						A_Side_Btm = uS2;
						BW_Side_Btm = uS4;
					}
					swlb_full = BW_Side_Btm;
					if (swlb_blank > 0.0)
					{
						BW_Side_Btm = swlb_blank;
					}
					if (flag)
					{
						BW_Side_Btm = uS4;
					}
					double pdc2 = BW_Side_Btm + perimeter;
					A_SD_Btm = A_Side_Btm;
					Bottom_to_Top_Area_Pct[1] = 100.0 * A_Side_Btm / A_SD_Top;
					P_dc[1] = (float)((pdc + pdc2) / 2.0);
					Dncmr_Depth[1] = ts + SD_Pan + SD_How;
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						Dncmr_Depth[1] = ts - SD_CLD + SD_How;
					}
					else
					{
						if (SD_Pan > 0.0)
						{
							dist_SD_Btm = ((!(SD_Pan_Wid <= 0.0)) ? (diam / 2.0 - SD_Pan_Wid) : (dist_SD_Btm - SD_CLD));
						}
						if (SD_Hiw > 0.0)
						{
							dist_SD_Btm = ((!(SD_Pan_Wid <= 0.0)) ? (diam / 2.0 - SD_Pan_Wid) : (dist_SD_Btm - SD_CLD));
						}
					}
					Area2(diam, dist_SD_Btm, ref A_SD_Btm, ref Sign, ref BW, ref perimeter);
					Clearance_Area[1] = BW * SD_CLD;
					if (flag)
					{
						A_SD_Btm = uS2;
						Clearance_Area[1] = uS4 * SD_CLD;
					}
					double pdc3 = default(double);
					double area = default(double);
					double BW2 = default(double);
					double BW3 = default(double);
					double Dist_Dncmr_Optimum = default(double);
					switch (NPass)
					{
					case 1:
					{
						AD = A_SD_Top;
						BWOmin = SD_Bw;
						BWOmin_Display = SD_Bw;
						FPL = (float)(dist_SD_Btm + dist_SD_Top);
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							Ab = AT - A_SD_Top - A_SPOUT_SIDE - num2;
							double num11 = BW_Side_Btm * SD_CLD / 144.0;
							if (A_Side_Btm - A_SPOUT_SIDE > num11)
							{
								Ab = AT - A_SD_Top - A_Side_Btm + num11 - num2;
							}
						}
						else
						{
							Ab = AT - A_SD_Top - A_SD_Btm - num2;
						}
						if (flag)
						{
							Ab = uS15;
							FPL = (float)uS16;
						}
						Panel_Weir_Length[1] = SD_Bw;
						Deck_Panel_Width[1] = FPL;
						Deck_Area[1] = Ab;
						double a_Side_Btm = A_Side_Btm;
						double d2 = diam / 2.0 - SDBtm_W;
						double a = default(double);
						Area2(diam, d2, ref a, ref Sign, ref BW, ref perimeter);
						Af = AT - a;
						if (flag)
						{
							Af = num4;
						}
						Confac_top = (float)(geom.GetConfacLengthNarrowTop(swlt_full, mdlSulcolGlobals.UnitType.US) / diam);
						Confac_btm = (float)(geom.GetConfacLengthNarrowBtm(swlb_full, mdlSulcolGlobals.UnitType.US) / diam);
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							Confac_top = 1f;
							Confac_btm = 1f;
						}
						break;
					}
					case 2:
					{
						dist_Cntr_Top = CntrTop_W / 2.0;
						Center_area(diam, ref A_Cntr_Top, dist_Cntr_Top, ref BW, ref pdc);
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							A_Cntr_Top = uS5;
							BW = uS7;
						}
						Downcomer_Pct_Top_Area[2] = 100.0 * A_Cntr_Top / AT;
						cwlt_full = BW;
						if (cwlt_pick > 0.0)
						{
							Cntr_Bw = cwlt_pick;
						}
						else
						{
							Cntr_Bw = BW;
						}
						double num8 = CntrBtm_W / 2.0;
						Center_area(diam, ref A_Center_Btm, num8, ref BW_Center_Btm, ref pdc2);
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							A_Center_Btm = uS6;
							BW_Center_Btm = uS8;
						}
						Clearance_Area[2] = BW_Center_Btm * Cntr_CLD;
						cwlb_full = BW_Center_Btm;
						if (cwlb_blank > 0.0)
						{
							BW_Center_Btm = cwlb_blank;
						}
						Bottom_to_Top_Area_Pct[2] = 100.0 * A_Center_Btm / A_Cntr_Top;
						P_dc[2] = (float)((pdc + pdc2) / 2.0);
						Dncmr_Depth[2] = ts + Cntr_Pan;
						Dncmr_Depth[2] = Dncmr_Depth[2] + Cntr_How;
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							Dncmr_Depth[2] = ts - Cntr_CLD;
							Dncmr_Depth[2] = Dncmr_Depth[2] + Cntr_How;
						}
						else
						{
							if (Cntr_Pan > 0.0)
							{
								num8 = ((!(Cntr_Pan_Wid <= 0.0)) ? (Cntr_Pan_Wid / 2.0) : (num8 + Cntr_CLD));
							}
							if (Cntr_Hiw > 0.0)
							{
								num8 = ((!(Cntr_Pan_Wid <= 0.0)) ? (Cntr_Pan_Wid / 2.0) : (num8 + Cntr_CLD));
							}
						}
						Center_area(diam, ref A_Cntr_Btm, num8, ref BW, ref pdc3);
						AD = 2.0 * A_SD_Top;
						if (A_Cntr_Top < AD)
						{
							AD = A_Cntr_Top;
						}
						double a_Side_Btm = 2.0 * A_Side_Btm;
						if (A_Center_Btm < a_Side_Btm)
						{
							a_Side_Btm = A_Center_Btm;
						}
						BWOmin = SD_Bw * 2.0;
						BWOmin_Display = SD_Bw * 2.0;
						if (Cntr_Bw < BWOmin)
						{
							BWOmin = Cntr_Bw;
						}
						Panel_Weir_Length[1] = SD_Bw;
						Panel_Weir_Length[2] = Cntr_Bw / 2.0;
						FPL = (float)(dist_SD_Top - num8);
						Deck_Panel_Width[1] = FPL;
						Deck_Panel_Width[2] = dist_SD_Btm - dist_Cntr_Top;
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							Ab = AT - 2.0 * A_SD_Top - A_SPOUT_CENTER - 2.0 * num2;
							double num11 = BW_Center_Btm * Cntr_CLD / 144.0;
							if ((A_Center_Btm - A_SPOUT_CENTER) / 2.0 > num11 / 2.0)
							{
								Ab = AT - 2.0 * A_SD_Top - A_Center_Btm + num11 - 2.0 * num2;
							}
							Deck_Area[1] = Ab / 2.0;
						}
						else
						{
							Ab = AT - 2.0 * A_SD_Top - A_Cntr_Btm - 2.0 * num2;
							double num15 = default(double);
							double num13 = AT - 2.0 * num15 - A_Cntr_Top;
							Deck_Area[1] = Ab / 2.0;
							Deck_Area[2] = (AT - A_Cntr_Top - 2.0 * A_SD_Btm) / 2.0;
							if (num13 < Ab)
							{
								Ab = num13;
							}
						}
						if (flag)
						{
							Deck_Area[1] = uS15;
							Deck_Area[2] = uS17;
							Ab = uS15;
							if (uS17 < uS15)
							{
								Ab = uS17;
							}
							Ab = 2.0 * Ab;
							Deck_Panel_Width[1] = uS16;
							Deck_Panel_Width[2] = uS18;
							FPL = (float)uS18;
							if ((double)FPL > uS16)
							{
								FPL = (float)uS16;
							}
						}
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							Deck_Area[2] = (AT - A_Cntr_Top - 2.0 * A_SPOUT_SIDE) / 2.0;
							double num11 = BW_Side_Btm * SD_CLD / 144.0;
							if (A_Side_Btm - A_SPOUT_SIDE > num11)
							{
								Deck_Area[2] = (AT - A_Cntr_Top - 2.0 * A_Side_Btm + 2.0 * num11) / 2.0;
							}
							double num13 = 2.0 * Deck_Area[2];
							if (num13 < Ab)
							{
								Ab = num13;
							}
						}
						double d2 = diam / 2.0 - SDBtm_W;
						double d3 = 0.0;
						mdlCoreCorrelations.area(diam, d2, d3, ref Af, ref pdc3);
						Af *= 2.0;
						d2 = CntrBtm_W / 2.0;
						d3 = 0.0;
						mdlCoreCorrelations.area(diam, d2, d3, ref area, ref pdc3);
						double num14 = 2.0 * (AT / 2.0 - area);
						if (num14 < Af)
						{
							Af = num14;
						}
						if (flag)
						{
							Af = num5;
							if (Af > num4)
							{
								Af = num4;
							}
							Af *= 2.0;
						}
						Confac_top = (float)(geom.GetConfacLengthNarrowTop(swlt_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideTop(cwlb_full / 2.0, mdlSulcolGlobals.UnitType.US));
						Confac_btm = (float)(geom.GetConfacLengthNarrowBtm(swlb_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideBtm(cwlt_full / 2.0, mdlSulcolGlobals.UnitType.US));
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							Confac_top = 1f;
							Confac_btm = 1f;
						}
						break;
					}
					case 3:
					{
						while (true)
						{
							OC_area(diam, ref A_OCntr_Top, Dist_Dncmr, OCTop_W, ref BW2, ref BW3, ref pdc);
							owlt_in_full = BW2;
							owlt_out_full = BW3;
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								A_OCntr_Top = uS9;
								owlt_in_full = uS11;
								owlt_out_full = uS12;
							}
							Downcomer_Pct_Top_Area[3] = 100.0 * A_OCntr_Top / AT;
							if (owlt_in_pick > 0.0)
							{
								owlt_in_eff = owlt_in_pick;
							}
							else
							{
								owlt_in_eff = owlt_in_full;
							}
							if (owlt_out_pick > 0.0)
							{
								owlt_out_eff = owlt_out_pick;
							}
							else
							{
								owlt_out_eff = owlt_out_full;
							}
							OC_Bw = owlt_in_eff + owlt_out_eff;
							Panel_Weir_Length[1] = SD_Bw;
							Panel_Weir_Length[2] = owlt_out_eff;
							Panel_Weir_Length[3] = owlt_in_eff;
							double num9 = OCBtm_W;
							OC_area(diam, ref A_OffCenter_Btm, Dist_Dncmr, num9, ref BW2, ref BW3, ref pdc2);
							owlb_in_full = BW2;
							owlb_out_full = BW3;
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								A_OffCenter_Btm = uS10;
								owlb_in_full = uS13;
								owlb_out_full = uS14;
							}
							if (owlb_in_blank > 0.0)
							{
								owlb_in_eff = owlb_in_blank;
								Outboard_Clearance_Blanking = 1;
							}
							else
							{
								owlb_in_eff = owlb_in_full;
							}
							if (owlb_out_blank > 0.0)
							{
								owlb_out_eff = owlb_out_blank;
								Outboard_Clearance_Blanking = 1;
							}
							else
							{
								owlb_out_eff = owlb_out_full;
							}
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Outboard_Clearance_Blanking = 0;
							}
							BW_OffCenter_Btm = owlb_in_eff + owlb_out_eff;
							Bottom_to_Top_Area_Pct[3] = 100.0 * A_OffCenter_Btm / A_OCntr_Top;
							P_dc[3] = (float)((pdc + pdc2) / 2.0);
							Dncmr_Depth[3] = ts + OC_Pan;
							Dncmr_Depth[3] = Dncmr_Depth[3] + OC_How;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Dncmr_Depth[3] = ts - OC_CLD;
								Dncmr_Depth[3] = Dncmr_Depth[3] + OC_How;
							}
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) != 0)
							{
								if (OC_Pan > 0.0)
								{
									num9 = ((!(OC_Pan_Wid <= 0.0)) ? OC_Pan_Wid : (OCBtm_W + 2.0 * OC_CLD));
								}
								if (OC_Hiw > 0.0)
								{
									num9 = ((!(OC_Pan_Wid <= 0.0)) ? OC_Pan_Wid : (OCBtm_W + 2.0 * OC_CLD));
								}
							}
							Clearance_Area[1] = owlb_out_eff * OC_CLD;
							Clearance_Area[3] = owlb_in_eff * OC_CLD;
							Clearance_Area[2] = BW_Side_Btm * SD_CLD;
							OC_area(diam, ref A_OCntr_Btm, Dist_Dncmr, num9, ref BW2, ref BW3, ref pdc3);
							AD = A_SD_Top + A_OCntr_Top;
							double a_Side_Btm = A_Side_Btm + A_OffCenter_Btm;
							BWOmin = SD_Bw * 3.0;
							BWOmin_Display = SD_Bw + OC_Bw;
							FPL = (float)(Dist_Dncmr - SDTop_W - num9 / 2.0);
							Deck_Panel_Width[1] = FPL;
							double num12 = diam - 2.0 * Dist_Dncmr - (OCTop_W / 2.0 + num9 / 2.0);
							Deck_Panel_Width[3] = num12;
							if (num12 < (double)FPL)
							{
								FPL = (float)num12;
							}
							Deck_Panel_Width[2] = Dist_Dncmr - (diam / 2.0 - dist_SD_Btm) - OCTop_W / 2.0;
							Ab = AT - A_SD_Top - A_OCntr_Top - A_OCntr_Btm - A_SD_Btm - num2;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Ab = AT - A_SD_Top - A_OCntr_Top - (A_SPOUT_SIDE + A_SPOUT_OFFCTR) - num2;
								double num11 = (Clearance_Area[1] + Clearance_Area[2] + Clearance_Area[3]) / 144.0;
								if (A_OffCenter_Btm + A_Side_Btm - (A_SPOUT_SIDE + A_SPOUT_OFFCTR) > num11)
								{
									Ab = AT - A_SD_Top - A_OCntr_Top - A_OffCenter_Btm - A_Side_Btm + num11 - num2;
								}
							}
							double num10 = diam / 2.0;
							mdlCoreCorrelations.area(diam, num10 - SDTop_W, num10 - Dist_Dncmr + num9 / 2.0, ref Deck_Area[1], ref pdc3);
							mdlCoreCorrelations.area(diam, num10 - (diam / 2.0 - dist_SD_Btm), num10 - Dist_Dncmr + OCTop_W / 2.0, ref Deck_Area[2], ref pdc3);
							mdlCoreCorrelations.area(diam, num10 - Dist_Dncmr - num9 / 2.0, 0.0 - (num10 - Dist_Dncmr - OCTop_W / 2.0), ref Deck_Area[3], ref pdc3);
							Deck_Area[1] = Deck_Area[1] - num2;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								double num11 = Clearance_Area[1] / 144.0;
								if (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0 > num11)
								{
									Deck_Area[1] = Deck_Area[1] + num11;
									Deck_Area[3] = Deck_Area[3] + Clearance_Area[3] / 144.0;
								}
								else
								{
									Deck_Area[1] = Deck_Area[1] + (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0);
									Deck_Area[3] = Deck_Area[3] + (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0);
								}
								num11 = Clearance_Area[2] / 144.0;
								if (A_Side_Btm - A_SPOUT_SIDE > num11)
								{
									Deck_Area[2] = Deck_Area[2] + num11;
								}
								else
								{
									Deck_Area[2] = Deck_Area[2] + (A_Side_Btm - A_SPOUT_SIDE);
								}
							}
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								Deck_Area[1] = uS15;
								Deck_Area[2] = uS17;
								Deck_Area[3] = uS20;
								Ab = Deck_Area[1] + Deck_Area[2] + Deck_Area[3];
								Deck_Panel_Width[1] = uS16;
								Deck_Panel_Width[2] = uS18;
								Deck_Panel_Width[3] = uS19;
								FPL = (float)Deck_Panel_Width[1];
								if ((double)FPL > Deck_Panel_Width[2])
								{
									FPL = (float)Deck_Panel_Width[2];
								}
								if ((double)FPL > Deck_Panel_Width[3])
								{
									FPL = (float)Deck_Panel_Width[3];
								}
							}
							if (Operators.CompareString(Type_Downcomer, "MODARC", TextCompare: false) == 0)
							{
								Deck_Area[1] = uS15;
								Deck_Area[2] = uS17;
								Ab = Deck_Area[1] + Deck_Area[2] + Deck_Area[3];
								Deck_Panel_Width[1] = uS16;
								Deck_Panel_Width[2] = uS18;
								FPL = (float)Deck_Panel_Width[1];
								if ((double)FPL > Deck_Panel_Width[2])
								{
									FPL = (float)Deck_Panel_Width[2];
								}
								if ((double)FPL > Deck_Panel_Width[3])
								{
									FPL = (float)Deck_Panel_Width[3];
								}
							}
							Dist_Ratio(Ab, A_OCntr_Btm, ref Dist_Dncmr_Optimum);
							if (Flag_Dist_Ratio != Conversions.ToBoolean("True"))
							{
								break;
							}
							Flag_Dist_Ratio = Conversions.ToBoolean("False");
							Dist_Dncmr = Dist_Dncmr_Optimum;
						}
						double d2 = diam / 2.0 - SDBtm_W;
						double d3 = 0.0 - (diam / 2.0 - Dist_Dncmr - OCBtm_W / 2.0);
						double area2 = default(double);
						mdlCoreCorrelations.area(diam, d2, d3, ref area2, ref pdc3);
						d2 = diam / 2.0;
						d3 = diam / 2.0 - Dist_Dncmr + OCBtm_W / 2.0;
						double num14 = default(double);
						mdlCoreCorrelations.area(diam, d2, d3, ref num14, ref pdc3);
						Af = area2 + num14;
						if (flag)
						{
							Af = num5 + num4 + num6;
						}
						Confac_top = (float)(geom.GetConfacLengthNarrowTop(swlt_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideTop(owlb_out_full, mdlSulcolGlobals.UnitType.US));
						Confac_btm = (float)(geom.GetConfacLengthNarrowBtm(swlb_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideBtm(owlt_out_full, mdlSulcolGlobals.UnitType.US));
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							Confac_top = 1f;
							Confac_btm = 1f;
						}
						break;
					}
					case 4:
					{
						dist_Cntr_Top = CntrTop_W / 2.0;
						Center_area(diam, ref A_Cntr_Top, dist_Cntr_Top, ref BW, ref pdc);
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							A_Cntr_Top = uS5;
							BW = uS7;
						}
						Downcomer_Pct_Top_Area[2] = 100.0 * A_Cntr_Top / AT;
						cwlt_full = BW;
						if (cwlt_pick > 0.0)
						{
							Cntr_Bw = cwlt_pick;
						}
						else
						{
							Cntr_Bw = cwlt_full;
						}
						Panel_Weir_Length[1] = SD_Bw;
						Panel_Weir_Length[2] = Cntr_Bw / 2.0;
						double num8 = CntrBtm_W / 2.0;
						Center_area(diam, ref A_Center_Btm, num8, ref BW_Center_Btm, ref pdc2);
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							A_Center_Btm = uS6;
							BW_Center_Btm = uS8;
						}
						cwlb_full = BW_Center_Btm;
						if (cwlb_blank > 0.0)
						{
							BW_Center_Btm = cwlb_blank;
						}
						else
						{
							BW_Center_Btm = cwlb_full;
						}
						Bottom_to_Top_Area_Pct[2] = 100.0 * A_Center_Btm / A_Cntr_Top;
						P_dc[2] = (float)((pdc + pdc2) / 2.0);
						Dncmr_Depth[2] = ts + Cntr_Pan;
						Dncmr_Depth[2] = Dncmr_Depth[2] + Cntr_How;
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							Dncmr_Depth[2] = ts - Cntr_CLD;
							Dncmr_Depth[2] = Dncmr_Depth[2] + Cntr_How;
						}
						else
						{
							if (Cntr_Pan > 0.0)
							{
								num8 = ((!(Cntr_Pan_Wid <= 0.0)) ? (Cntr_Pan_Wid / 2.0) : (num8 + Cntr_CLD));
							}
							if (Cntr_Hiw > 0.0)
							{
								num8 = ((!(Cntr_Pan_Wid <= 0.0)) ? (Cntr_Pan_Wid / 2.0) : (num8 + Cntr_CLD));
							}
						}
						Center_area(diam, ref A_Cntr_Btm, num8, ref BW, ref pdc3);
						while (true)
						{
							OC_area(diam, ref A_OCntr_Top, Dist_Dncmr, OCTop_W, ref BW2, ref BW3, ref pdc);
							owlt_in_full = BW2;
							owlt_out_full = BW3;
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								A_OCntr_Top = uS9;
								owlt_in_full = uS11;
								owlt_out_full = uS12;
							}
							Downcomer_Pct_Top_Area[3] = 100.0 * A_OCntr_Top / AT;
							if (owlt_in_pick > 0.0)
							{
								owlt_in_eff = owlt_in_pick;
							}
							else
							{
								owlt_in_eff = owlt_in_full;
							}
							if (owlt_out_pick > 0.0)
							{
								owlt_out_eff = owlt_out_pick;
							}
							else
							{
								owlt_out_eff = owlt_out_full;
							}
							OC_Bw = owlt_in_eff + owlt_out_eff;
							Panel_Weir_Length[3] = owlt_out_eff;
							Panel_Weir_Length[4] = owlt_in_eff;
							double num9 = OCBtm_W;
							OC_area(diam, ref A_OffCenter_Btm, Dist_Dncmr, num9, ref BW2, ref BW3, ref pdc2);
							owlb_in_full = BW2;
							owlb_out_full = BW3;
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								A_OffCenter_Btm = uS10;
								owlb_in_full = uS13;
								owlb_out_full = uS14;
							}
							if (owlb_in_blank > 0.0)
							{
								owlb_in_eff = owlb_in_blank;
								Outboard_Clearance_Blanking = 1;
							}
							else
							{
								owlb_in_eff = owlb_in_full;
							}
							if (owlb_out_blank > 0.0)
							{
								owlb_out_eff = owlb_out_blank;
								Outboard_Clearance_Blanking = 1;
							}
							else
							{
								owlb_out_eff = owlb_out_full;
							}
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Outboard_Clearance_Blanking = 0;
							}
							Bottom_to_Top_Area_Pct[3] = 100.0 * A_OffCenter_Btm / A_OCntr_Top;
							P_dc[3] = (float)((pdc + pdc2) / 2.0);
							Dncmr_Depth[3] = ts + OC_Pan;
							Dncmr_Depth[3] = Dncmr_Depth[3] + OC_How;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Dncmr_Depth[3] = ts - OC_CLD;
								Dncmr_Depth[3] = Dncmr_Depth[3] + OC_How;
							}
							BW_OffCenter_Btm = owlb_in_eff + owlb_out_eff;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) != 0)
							{
								if (OC_Pan > 0.0)
								{
									num9 = ((!(OC_Pan_Wid <= 0.0)) ? OC_Pan_Wid : (OCBtm_W + 2.0 * OC_CLD));
								}
								if (OC_Hiw > 0.0)
								{
									num9 = ((!(OC_Pan_Wid <= 0.0)) ? OC_Pan_Wid : (OCBtm_W + 2.0 * OC_CLD));
								}
							}
							Clearance_Area[1] = owlb_out_eff * OC_CLD;
							Clearance_Area[2] = owlb_in_eff * OC_CLD;
							Clearance_Area[3] = BW_Side_Btm * SD_CLD;
							Clearance_Area[4] = BW_Center_Btm * Cntr_CLD / 2.0;
							OC_area(diam, ref A_OCntr_Btm, Dist_Dncmr, num9, ref BW2, ref BW3, ref pdc3);
							Deck_Panel_Width[2] = diam / 2.0 - Dist_Dncmr - num9 / 2.0 - dist_Cntr_Top;
							Deck_Panel_Width[4] = diam / 2.0 - Dist_Dncmr - OCTop_W / 2.0 - num8;
							Deck_Panel_Width[1] = Dist_Dncmr - num9 / 2.0 - SDTop_W;
							Deck_Panel_Width[3] = Dist_Dncmr - OCTop_W / 2.0 - (diam / 2.0 - dist_SD_Btm);
							double num10 = diam / 2.0;
							mdlCoreCorrelations.area(diam, num10 - SDTop_W, num10 - Dist_Dncmr + num9 / 2.0, ref Deck_Area[1], ref pdc3);
							mdlCoreCorrelations.area(diam, num10 - (diam / 2.0 - dist_SD_Btm), num10 - Dist_Dncmr + OCTop_W / 2.0, ref Deck_Area[3], ref pdc3);
							mdlCoreCorrelations.area(diam, num10 - Dist_Dncmr - num9 / 2.0, CntrTop_W / 2.0, ref Deck_Area[2], ref pdc3);
							mdlCoreCorrelations.area(diam, num10 - Dist_Dncmr - OCTop_W / 2.0, num8, ref Deck_Area[4], ref pdc3);
							Deck_Area[1] = Deck_Area[1] - num2;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								double num11 = Clearance_Area[1] / 144.0;
								if (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0 > num11)
								{
									Deck_Area[1] = Deck_Area[1] + num11;
								}
								else
								{
									Deck_Area[1] = Deck_Area[1] + (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0);
								}
								num11 = Clearance_Area[2] / 144.0;
								if (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0 > num11)
								{
									Deck_Area[2] = Deck_Area[2] + num11;
								}
								else
								{
									Deck_Area[2] = Deck_Area[2] + (A_OffCenter_Btm / 2.0 - A_SPOUT_OFFCTR / 2.0);
								}
								num11 = Clearance_Area[3] / 144.0;
								if (A_Side_Btm - A_SPOUT_SIDE > num11)
								{
									Deck_Area[3] = Deck_Area[3] + num11;
								}
								else
								{
									Deck_Area[3] = Deck_Area[3] + (A_Side_Btm - A_SPOUT_SIDE);
								}
								num11 = Clearance_Area[4] / 144.0;
								if (A_Center_Btm / 2.0 - A_SPOUT_CENTER / 2.0 > num11)
								{
									Deck_Area[4] = Deck_Area[4] + num11;
								}
								else
								{
									Deck_Area[4] = Deck_Area[4] + (A_Center_Btm / 2.0 - A_SPOUT_CENTER / 2.0);
								}
							}
							AD = 2.0 * A_SD_Top + A_Cntr_Top;
							if (2.0 * A_OCntr_Top < AD)
							{
								AD = 2.0 * A_OCntr_Top;
							}
							double a_Side_Btm = 2.0 * A_Side_Btm + A_Center_Btm;
							if (2.0 * A_OffCenter_Btm < a_Side_Btm)
							{
								a_Side_Btm = 2.0 * A_OffCenter_Btm;
							}
							BWOmin = SD_Bw * 4.0;
							BWOmin_Display = 2.0 * SD_Bw + Cntr_Bw;
							if (2.0 * OC_Bw < BWOmin_Display)
							{
								BWOmin_Display = OC_Bw * 2.0;
							}
							FPL = (float)(Dist_Dncmr - SDTop_W - num9 / 2.0);
							double num12 = diam / 2.0 - Dist_Dncmr - num9 / 2.0 - CntrTop_W / 2.0;
							if (num12 < (double)FPL)
							{
								FPL = (float)num12;
							}
							double num13;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								Ab = AT - 2.0 * A_SD_Top - A_Cntr_Top - 2.0 * A_SPOUT_OFFCTR - 2.0 * num2;
								double num11 = (Clearance_Area[1] + Clearance_Area[2]) * 2.0 / 144.0;
								if (A_OffCenter_Btm - A_SPOUT_OFFCTR > num11)
								{
									Ab = AT - 2.0 * A_SD_Top - A_Cntr_Top - 2.0 * A_OffCenter_Btm + num11 - 2.0 * num2;
								}
								num13 = 2.0 * (Deck_Area[3] + Deck_Area[4]);
							}
							else
							{
								Ab = AT - 2.0 * A_SD_Top - A_Cntr_Top - 2.0 * A_OCntr_Btm - 2.0 * num2;
								num13 = AT - 2.0 * A_SD_Btm - A_Cntr_Btm - 2.0 * A_OCntr_Top;
							}
							if (num13 < Ab)
							{
								Ab = num13;
							}
							if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
							{
								Deck_Area[1] = uS15;
								Deck_Area[2] = uS17;
								Deck_Area[3] = uS20;
								Deck_Area[4] = uS22;
								Ab = Deck_Area[1] + Deck_Area[2];
								if (Deck_Area[3] + Deck_Area[4] < Ab)
								{
									Ab = Deck_Area[3] + Deck_Area[4];
								}
								Ab = 2.0 * Ab;
								Deck_Panel_Width[1] = uS16;
								Deck_Panel_Width[2] = uS18;
								Deck_Panel_Width[3] = uS19;
								Deck_Panel_Width[4] = uS21;
								FPL = (float)Deck_Panel_Width[1];
								if ((double)FPL > Deck_Panel_Width[2])
								{
									FPL = (float)Deck_Panel_Width[2];
								}
								if ((double)FPL > Deck_Panel_Width[3])
								{
									FPL = (float)Deck_Panel_Width[3];
								}
								if ((double)FPL > Deck_Panel_Width[4])
								{
									FPL = (float)Deck_Panel_Width[4];
								}
							}
							if (Operators.CompareString(Type_Downcomer, "MODARC", TextCompare: false) == 0)
							{
								Deck_Area[1] = uS15;
								Deck_Area[3] = uS20;
								Ab = Deck_Area[1] + Deck_Area[2];
								if (Deck_Area[3] + Deck_Area[4] < Ab)
								{
									Ab = Deck_Area[3] + Deck_Area[4];
								}
								Ab = 2.0 * Ab;
								Deck_Panel_Width[1] = uS16;
								Deck_Panel_Width[3] = uS19;
								FPL = (float)Deck_Panel_Width[1];
								if ((double)FPL > Deck_Panel_Width[2])
								{
									FPL = (float)Deck_Panel_Width[2];
								}
								if ((double)FPL > Deck_Panel_Width[3])
								{
									FPL = (float)Deck_Panel_Width[3];
								}
								if ((double)FPL > Deck_Panel_Width[4])
								{
									FPL = (float)Deck_Panel_Width[4];
								}
							}
							Dist_Ratio(Ab, A_OCntr_Btm, ref Dist_Dncmr_Optimum);
							if (Flag_Dist_Ratio != Conversions.ToBoolean("True"))
							{
								break;
							}
							Flag_Dist_Ratio = Conversions.ToBoolean("False");
							Dist_Dncmr = Dist_Dncmr_Optimum;
						}
						double d2 = diam / 2.0 - SDBtm_W;
						double d3 = CntrBtm_W / 2.0;
						mdlCoreCorrelations.area(diam, d2, d3, ref Af, ref pdc3);
						Af *= 2.0;
						d2 = diam / 2.0 - Dist_Dncmr - OCBtm_W / 2.0;
						d3 = diam / 2.0 - Dist_Dncmr + OCBtm_W / 2.0;
						mdlCoreCorrelations.area(diam, d2, d3, ref area, ref pdc3);
						double num14 = AT - 2.0 * area;
						if (num14 < Af)
						{
							Af = num14;
						}
						if (flag)
						{
							Af = num5 + num4;
							if (Af > num6 + num7)
							{
								Af = num6 + num7;
							}
							Af *= 2.0;
						}
						Confac_top = (float)(geom.GetConfacLengthNarrowTop(swlt_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideTop(owlb_out_full, mdlSulcolGlobals.UnitType.US));
						Confac_btm = (float)(geom.GetConfacLengthNarrowBtm(swlb_full, mdlSulcolGlobals.UnitType.US) / geom.GetConfacLengthWideBtm(owlt_out_full, mdlSulcolGlobals.UnitType.US));
						if (Operators.CompareString(Type_Downcomer, "CUSTOM", TextCompare: false) == 0)
						{
							Confac_top = 1f;
							Confac_btm = 1f;
						}
						break;
					}
					}
					if (Operators.CompareString(Type_Weir, "Stepped", TextCompare: false) == 0 && swlt_pick <= 0.0)
					{
						Panel_Weir_Length[1] = Panel_Weir_Length[1] * 1.2;
					}
					short num16 = 1;
					Min_FPL = Deck_Panel_Width[1];
					while (num16 <= NPass - 1)
					{
						num16 = (short)(num16 + 1);
						if (Deck_Panel_Width[num16] < Min_FPL)
						{
							Min_FPL = Deck_Panel_Width[num16];
						}
					}
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						if (Ab + AD > 1.15 * Ab)
						{
							Af = 1.15 * Ab;
						}
						else
						{
							Af = Ab + AD;
						}
					}
					else if (Af > 1.15 * Ab)
					{
						Af = 1.15 * Ab;
					}
				}
				if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
				{
					Slot_Height_Bubcap = 0.5;
					double num17 = Lift_Opening;
					if (num17 <= 3.0000000000001)
					{
						RiserID = 1.875;
						num17 = 3.0;
						double num18 = 1.5;
						CapID = 2.875;
						CapOD = CapID + 0.059 + 0.059;
						Cap_Hgt = 2.2465;
						double num19 = 5.5;
						double num20 = 8.2;
						double num21 = 4.5;
						double num22 = 3.9;
					}
					if (num17 == 4.0)
					{
						RiserID = 2.625;
						double num18 = 2.0;
						CapID = 3.875;
						CapOD = CapID + 0.059 + 0.059;
						Cap_Hgt = 3.059;
						double num19 = 4.0;
						double num20 = 5.0;
						double num21 = 6.0;
						double num22 = 5.2;
					}
					if (num17 >= 6.0)
					{
						Slot_Height_Bubcap = 0.75;
						RiserID = 4.0;
						double num18 = 2.5;
						Riser_Area = Math.PI * Math.Pow(RiserID / 2.0, 2.0);
						CapID = 6.0;
						Cap_Hgt = 3.559;
						CapOD = CapID + 0.059 + 0.059;
						double num19 = 2.0;
						double num20 = 2.5;
						double num21 = 9.0;
						double num22 = 7.8;
					}
					Riser_Area = Math.PI * Math.Pow(RiserID / 2.0, 2.0);
					First_Row_Space = num17 - 1.0;
					double num23;
					if (bFPAsInput)
					{
						Dp = num17;
						Slot_Area = fp * Ab;
						Openings = (float)Conversion.Int(Slot_Area / (Riser_Area / 144.0));
						num23 = (double)Openings / Ab;
					}
					else
					{
						num23 = (double)Openings / Ab;
						Slot_Area = (double)Openings * (Riser_Area / 144.0);
						fp = Slot_Area / Ab;
						Dp = num17;
					}
					Annular_Area = Math.PI * Math.Pow(CapID / 2.0, 2.0) - Math.PI * Math.Pow((RiserID + 0.059 + 0.059) / 2.0, 2.0);
					Reversal_Area = Annular_Area;
					Slot_Area_Each = Math.PI * CapOD * Slot_Height_Bubcap;
					Area_Cap_Field = 144.0 / num23;
					BubCap_Pitch = 12.0 * Math.Pow(1.0 / (0.8660254037844386 * num23), 0.5);
					Area_Between_Caps = Area_Cap_Field - Math.PI / 4.0 * CapOD * CapOD;
					BubCap_Row_Spacing = 0.8660254037844386 * BubCap_Pitch;
					switch (NPass)
					{
					case 1:
						No_rows[1] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[1] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[1] < 1)
						{
							No_rows[1] = 1;
						}
						break;
					case 2:
						No_rows[1] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[1] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[1] < 1)
						{
							No_rows[1] = 1;
						}
						No_rows[2] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[2] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[2] < 1)
						{
							No_rows[2] = 1;
						}
						break;
					case 3:
						No_rows[1] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[1] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[1] < 1)
						{
							No_rows[1] = 1;
						}
						No_rows[2] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[2] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[2] < 1)
						{
							No_rows[2] = 1;
						}
						No_rows[3] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[3] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[3] < 1)
						{
							No_rows[3] = 1;
						}
						break;
					case 4:
						No_rows[1] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[1] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[1] < 1)
						{
							No_rows[1] = 1;
						}
						No_rows[2] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[2] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[2] < 1)
						{
							No_rows[2] = 1;
						}
						No_rows[3] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[3] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[3] < 1)
						{
							No_rows[3] = 1;
						}
						No_rows[4] = (short)Math.Round(1.0 + Conversion.Int((Deck_Panel_Width[4] - First_Row_Space * 2.0) / BubCap_Row_Spacing));
						if (No_rows[4] < 1)
						{
							No_rows[4] = 1;
						}
						break;
					}
				}
				else if (bFPAsInput)
				{
					Slot_Area = fp * Ab;
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						Dp = Lift_Opening;
					}
					if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0))
					{
						Dp = Math.Sqrt(4.0 * Lift_Opening * (0.7 + 1.3764 * Lift_Opening) / Math.PI);
					}
					if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
					{
						Dp = Math.Sqrt(4.0 * Lift_Opening * (1.0 + 1.3764 * Lift_Opening) / Math.PI);
					}
					if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
					{
						Dp = Math.Sqrt(4.0 * Lift_Opening * (3.63 + 1.3764 * Lift_Opening) / Math.PI);
					}
					if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
					{
						Dp = Math.Sqrt(4.0 * Lift_Opening * (0.46 + 1.3764 * Lift_Opening) / Math.PI);
					}
					if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
					{
						double num24 = 2.0 * (4.9062 - 2.0 * VALVE_THICKNESS);
						Slot_Area_1 = (Lift_Opening - TThick + 0.025) * num24 / 2.0;
						Dp = Math.Sqrt(4.0 * Slot_Area_1 / Math.PI);
					}
					if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
					{
						double num24 = 2.0 * (2.4062 - 2.0 * VALVE_THICKNESS);
						Slot_Area_1 = (Lift_Opening - TThick + 0.025) * num24 / 2.0;
						Dp = Math.Sqrt(4.0 * Slot_Area_1 / Math.PI);
					}
					if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0))
					{
						Dp = 1.53125;
					}
					if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
					{
						Dp = 1.5748031496062993;
					}
					if ((Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
					{
						Dp = 1.53125;
					}
					Openings = (float)(Conversion.Int(Slot_Area / (Math.PI * Math.Pow(Dp, 2.0) / 576.0)) / 2.0);
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						Openings = (float)((double)Openings * 2.0);
					}
					if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
					{
						Openings = (float)((double)Openings * 2.0);
					}
					if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
					{
						Openings = (float)((double)Openings * 2.0);
					}
				}
				else
				{
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						Dp = Lift_Opening;
						Slot_Area = Math.PI * (double)Openings * Math.Pow(Dp / 24.0, 2.0);
					}
					if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
					{
						double num24 = 2.0 * (4.9062 - 2.0 * VALVE_THICKNESS);
						Slot_Area = (double)Openings * (Lift_Opening - TThick + 0.025) * num24 / 144.0;
					}
					if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
					{
						double num24 = 2.0 * (2.4062 - 2.0 * VALVE_THICKNESS);
						Slot_Area = (double)Openings * (Lift_Opening - TThick + 0.025) * num24 / 144.0;
					}
					if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0))
					{
						Dp = 1.53125;
						Slot_Area = (double)Openings * Math.PI * Math.Pow(Dp / 24.0, 2.0);
					}
					if ((Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
					{
						Dp = 1.53125;
						Slot_Area = (double)Openings * Math.PI * Math.Pow(Dp / 24.0, 2.0);
					}
					if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
					{
						Dp = 1.5748031496062993;
						Slot_Area = (double)Openings * Math.PI * Math.Pow(Dp / 24.0, 2.0);
					}
					if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
					{
						Slot_Area = (double)Openings * 2.0 * Lift_Opening * (3.63 + 1.3764 * Lift_Opening) / 144.0;
					}
					if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
					{
						Slot_Area = (double)Openings * 2.0 * Lift_Opening * (1.05 + 1.3764 * Lift_Opening) / 144.0;
					}
					if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0))
					{
						Slot_Area = (double)Openings * 2.0 * Lift_Opening * (0.7 + 1.3764 * Lift_Opening) / 144.0;
					}
					if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
					{
						Slot_Area = (double)Openings * 2.0 * Lift_Opening * (0.46 + 1.3764 * Lift_Opening) / 144.0;
					}
					Dp = Math.Sqrt(Slot_Area * 144.0 / ((double)Openings * 2.0) * 4.0 / Math.PI);
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						Dp = Lift_Opening;
					}
					if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
					{
						Dp = 1.53125;
					}
					if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
					{
						Dp = 1.5748031496062993;
					}
					fp = Slot_Area / Ab;
				}
				Valve_Density = (double)Openings / Ab;
				if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
				{
					if (A_Side_Btm > 0.0 && A_SPOUT_SIDE / A_Side_Btm > 0.6)
					{
						SteparcDesign = true;
					}
					if (A_Center_Btm > 0.0 && A_SPOUT_CENTER / A_Center_Btm > 0.8)
					{
						SteparcDesign = true;
					}
					if (A_OffCenter_Btm > 0.0 && A_SPOUT_OFFCTR / A_OffCenter_Btm > 0.8)
					{
						SteparcDesign = true;
					}
				}
				if (((double)Confac_top < 0.7) | ((double)Confac_btm < 0.7))
				{
					ConstrictionFactorBelowMinimum = true;
				}
				switch (NPass)
				{
				case 1:
				case 2:
					Downcomer_Design = "";
					break;
				case 3:
				case 4:
				{
					double num25 = 0.0;
					short nPass = NPass;
					for (num = 1; num <= nPass; num = (short)unchecked(num + 1))
					{
						num25 += Deck_Panel_Width[num] / (double)NPass;
					}
					short num26 = 1;
					short nPass2 = NPass;
					for (num = 1; num <= nPass2; num = (short)unchecked(num + 1))
					{
						if (Math.Abs(Deck_Panel_Width[num] / num25 - 1.0) > 0.05)
						{
							num26 = 0;
							break;
						}
					}
					double num27 = 0.0;
					short nPass3 = NPass;
					for (num = 1; num <= nPass3; num = (short)unchecked(num + 1))
					{
						num27 += Deck_Area[num] / (double)NPass;
					}
					short num28 = 1;
					short nPass4 = NPass;
					for (num = 1; num <= nPass4; num = (short)unchecked(num + 1))
					{
						if (Math.Abs(Deck_Area[num] / num27 - 1.0) > 0.02)
						{
							num28 = 0;
							break;
						}
					}
					unchecked
					{
						if (num26 == 1 && num28 == 0)
						{
							Downcomer_Design = "Equal Flowpath Length";
						}
						else if (num26 == 0 && num28 == 1)
						{
							Downcomer_Design = "Equal Bubbling Area";
						}
						else
						{
							Downcomer_Design = "";
						}
						break;
					}
				}
				}
			}
		}

		private static void BubCap_alpha(ref double alpha_t, double UsInMProSec)
		{
			alpha_t = 0.2;
			short num = 1;
			do
			{
				double num2 = Math.Pow(1.0 - alpha_t, 3.0) / alpha_t / (4.45 * UsInMProSec);
				alpha_t *= Math.Pow(num2, 0.1);
				double num3 = Math.Abs((1.0 - num2) / num2);
				if (num3 < 1E-05)
				{
					break;
				}
				num = checked((short)(num + 1));
			}
			while (num < 150);
		}

		private static double Delp_entry(double hBackup, double rhol_SI, double l, double ASpout, double ADCtop, double hdc, double zeta)
		{
			double num = hdc - hBackup;
			num = ((!(num < 0.0)) ? (hdc - hBackup) : 0.0);
			double num2 = rhol_SI * Math.Pow(l / (ASpout + (ADCtop - ASpout) * hBackup / hdc), 2.0) * (Math.Pow(19.62 * num, 0.5) * (ASpout + (ADCtop - ASpout) * hBackup / hdc) / l);
			return num2 * zeta;
		}

		private static double AlphaDC_exit(double alpha, double C_factor, double hmb, double hback)
		{
			double num = (hmb - hback) / hmb;
			num = ((!(num <= 0.0)) ? ((hmb - hback) / hmb) : 0.0);
			return alpha + (1.0 - alpha) * (1.0 - (C_factor + 1.0) * Math.Pow(num, 2.0) + C_factor * Math.Pow(num, 3.0));
		}

		public static void First_Pass(CSection aSection, ref CTrayCase aTrayCase)
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
			CFluidElement fluidElement = aTrayCase.fluidElement;
			double num = fluidElement.FlowG.get_RawValue(mdlSulcolGlobals.UnitType.US) * (double)aTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			double num2 = fluidElement.FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * (double)aTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			Rhov1 = fluidElement.RhoG.get_RawValue(mdlSulcolGlobals.UnitType.US);
			Rhol1 = fluidElement.RhoL.get_RawValue(mdlSulcolGlobals.UnitType.US);
			fluidElement = null;
			Type_Device = cTrayGeometry.TrayType.RawValue;
			cTrayGeometry.Diameter.set_RawValue(mdlSulcolGlobals.UnitType.US, diam);
			cTrayGeometry.NumberOfPasses.set_RawValue(aForceThrough: false, NPass);
			double num3 = num / (3600.0 * Rhov1);
			double num4 = num2 / (3600.0 * Rhol1);
			double num5 = Rhol1 - Rhov1;
			double num6 = Math.Pow(Rhov1 / num5, 0.5);
			double num7 = num3 * num6;
			double num8 = num4 * 448.831;
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDTop_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDBtm_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_How);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_Hiw);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_CLD);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue = SD_Rad != 0;
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrTop_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrBtm_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_Bw);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_How);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_CLD);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue = Cntr_Rad != 0;
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, OCTop_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, OCBtm_W);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, OC_How);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, OC_CLD);
			cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips.RawValue = OC_Rad != 0;
			short num14 = default(short);
			double num17 = default(double);
			double num18 = default(double);
			double num30 = default(double);
			double num42 = default(double);
			double BW = default(double);
			double num47 = default(double);
			double num50 = default(double);
			double Design_Weir_Length7 = default(double);
			double num43 = default(double);
			if (!(diam < 24.0))
			{
				double num9 = (0.1747 * Math.Log(Rhol1 - Rhov1) - 0.2536) * SysFac;
				if (num9 > 0.36)
				{
					num9 = 0.36;
				}
				double num10 = 75.0;
				double num11 = 0.6;
				double num12 = num4 / num9;
				double num13 = 8.0;
				num14 = 1;
				double num15 = num4 * 0.6 * 0.94868329805051377;
				double num16 = 12.0;
				double design_Head_Loss = 1.0;
				num17 = 1.5;
				num18 = 2.0;
				short num19 = 0;
				cTrayGeometry.WeirType.RawValue = "Normal";
				short num20 = 0;
				double Design_Downcomer_Width = default(double);
				double Design_Weir_Length = default(double);
				double Design_Weir_Length2 = default(double);
				double a = default(double);
				short Sign = default(short);
				double perimeter = default(double);
				double a2 = default(double);
				double Design_Weir_Length3 = default(double);
				double Design_Weir_Length4 = default(double);
				double Design_Weir_Length5 = default(double);
				double Design_Weir_Length6 = default(double);
				double Design_Downcomer_Width2 = default(double);
				double Design_Downcomer_Width3 = default(double);
				double Design_Weir_Length8 = default(double);
				double Design_Downcomer_Width4 = default(double);
				double Design_Weir_Length9 = default(double);
				double Design_Downcomer_Width5 = default(double);
				double area = default(double);
				while (true)
				{
					num20 = checked((short)(num20 + 1));
					double num21;
					if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0))
					{
						num21 = 0.3 + 0.0422 * Math.Log(Surf) - 0.00415 * Math.Pow(Math.Log(Surf), 2.0);
					}
					else if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
					{
						num21 = 0.3 + 0.0422 * Math.Log(Surf) - 0.00415 * Math.Pow(Math.Log(Surf), 2.0);
						num21 *= 1.07;
					}
					else
					{
						num21 = 0.28 + 0.0206 * Math.Log(Surf);
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							num21 = 0.26 + 0.0378 * Math.Log(Surf) - 0.003727 * Math.Pow(Math.Log(Surf), 2.0);
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							num21 = 0.26 + 0.02 * Math.Log(Surf);
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							num21 = 0.285 + 0.02 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							num21 = 0.28 + 0.0206 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							num21 = 0.28 + 0.0206 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
						{
							num21 = 0.28 + 0.0206 * Math.Log(Surf);
						}
					}
					double y = 0.65;
					if (ts > 24.0)
					{
						y = 0.45;
					}
					double num22 = Math.Pow(ts / 24.0, y) * (num21 - 0.0033 * num13);
					if (Rhov1 < 0.07)
					{
						num22 = ((!(Rhov1 > 0.0002)) ? (num22 * 0.1) : (num22 * (0.153 * Math.Log(Rhov1) + 1.407)));
					}
					double num23 = num22;
					double num26;
					if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0))
					{
						double num24 = num10 * 0.95 / 0.82;
						double num25 = num24 / 100.0 * num23 * SysFac;
						num26 = num7 / num25;
					}
					else
					{
						double num24 = num10 / 0.85;
						double num25 = num24 / 100.0 * num23 * SysFac;
						num26 = num7 / num25;
					}
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						double x = Rhov1 / (Rhol1 - Rhov1);
						double num27 = Math.Pow(x, 0.04);
						double num28 = 0.20412 * Math.Sqrt(ts);
						double num29;
						if (num20 == 1)
						{
							num29 = 1.05;
						}
						else
						{
							num29 = Math.Pow(num26 / num30, 0.5);
							if (num29 > 1.25)
							{
								num29 = 1.25;
							}
						}
						double num31 = 0.8425 * Math.Exp(6.0 / 35.0);
						double x2 = 14.0;
						double d = Math.Pow(x2, 0.25) * Math.Pow(0.25 + num13, 0.21);
						d = 1.0 - 1.0 / Math.Exp(d);
						double num32;
						if (num20 == 1)
						{
							num32 = 2.1;
						}
						else if (num13 < 4.0)
						{
							num32 = 1.0;
						}
						else
						{
							num32 = ((!(num12 * num11 / (num26 + num12 * num11) < 0.02)) ? Math.Pow(num12 * num11 / (num26 + num12 * num11), -0.2) : 2.1867241478865562);
							num32 = num32 * -0.32 * Math.Pow(1.0 - 4.0 / num13, 1.44);
							num32 = Math.Exp(num32);
						}
						double num33 = 0.522 * num27 * num28 * num29 * num31 * d * num32;
						num30 = 100.0 * num7 / (num10 * num33 * SysFac);
						num26 = num30 + num12 * num11;
					}
					if ((Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
					{
						double num34 = Math.Pow(Rhov1, 0.1655) / 2.397 * Math.Pow(ts / 12.0, 0.648965);
						double num35 = -0.00772815 - 0.0095387 * Math.Pow(ts / 12.0, 0.394) * Math.Log(ts / 12.0);
						double num36 = Math.Exp(0.006748 - 10.8 / ts - 0.10322 * Math.Log(ts));
						double num37 = num35 * Rhov1 + num36;
						double num38 = num34;
						if (num37 < num38)
						{
							num38 = num37;
						}
						double num39 = 0.6 - 0.06 * Rhov1;
						if (num39 < num38)
						{
							num38 = num39;
						}
						num30 = num7 / (num10 * num38 * SysFac / 100.0 - num13 / 90.3);
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							num26 = (num30 + num12 + num26) / 2.0;
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							num26 = (num30 + num12 + num26) / 2.0;
						}
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							num26 = (num30 + num12 + num26) / 2.0;
						}
					}
					double num40 = num26 + num12 * num11;
					num30 = num26 - num12;
					double num41 = num12 * num11;
					if (num26 / (num26 - num12) > 1.15)
					{
						num40 = num26 / 1.15 + (1.0 + num11) * num12;
					}
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						num40 = num26 + num15;
						if (num26 / (num26 - num12) > 1.25)
						{
							num40 = num26 / 1.25 + num12 + num15;
						}
					}
					num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
					if (num42 < 24.0)
					{
						num42 = 24.0;
					}
					if (num41 < 0.045 * num40)
					{
						num40 = num26 * 1.047120419;
						num41 = num40 - num26;
						if (num41 > num12)
						{
							num12 = num41;
						}
						num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
					}
					double segment_Area = num12 / (double)num14;
					Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length);
					SDTop_W = Design_Downcomer_Width;
					segment_Area = num41 / (double)num14;
					Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length2);
					SDBtm_W = Design_Downcomer_Width;
					if (SDTop_W - SDBtm_W > 0.0 && SDTop_W - SDBtm_W < 2.0)
					{
						SDBtm_W = SDTop_W;
						Design_Weir_Length2 = Design_Weir_Length;
						num40 = num26 + num12;
						num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
					}
					D_Clearance(ref SD_CLD, Design_Weir_Length2, ref SD_Rad, num8, design_Head_Loss);
					SD_How = 2.0;
					if (SD_How - 0.5 < SD_CLD)
					{
						SD_How = 0.5 + SD_CLD;
					}
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						SD_How = 2.0;
					}
					diam = num42;
					NPass = num14;
					cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDTop_W);
					cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDBtm_W);
					cTrayGeometry.Diameter.set_RawValue(mdlSulcolGlobals.UnitType.US, diam);
					cTrayGeometry.NumberOfPasses.set_RawValue(aForceThrough: false, NPass);
					cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_How);
					cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_CLD);
					cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue = SD_Rad != 0;
					if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
					{
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, num15);
					}
					Area2(diam, diam / 2.0 - SDTop_W, ref a, ref Sign, ref BW, ref perimeter);
					Area2(diam, diam / 2.0 - SDBtm_W, ref a2, ref Sign, ref BW, ref perimeter);
					num30 = num40 - a - a2;
					num43 = num8 / Design_Weir_Length;
					if (!(num43 < num16))
					{
						if (num42 < 60.0)
						{
							num42 = 60.0;
						}
						num14 = 2;
						double num44 = num41;
						double num45 = num12;
						if (num44 < 0.045 * num40)
						{
							num40 = num26 * 1.047120419;
							num44 = num40 - num26;
							if (num44 > num45)
							{
								num45 = num44;
							}
							num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
						}
						double num46 = num41 / 2.0;
						num47 = num12 / 2.0;
						if (num46 < 0.045 * num40)
						{
							num46 = num40 * 0.045;
							if (num46 > num47)
							{
								num47 = num46;
							}
						}
						segment_Area = num47;
						Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length3);
						SDTop_W = Design_Downcomer_Width;
						segment_Area = num46;
						Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length4);
						SDBtm_W = Design_Downcomer_Width;
						if (SDTop_W - SDBtm_W < 2.0)
						{
							SDBtm_W = SDTop_W;
							Design_Weir_Length4 = Design_Weir_Length3;
						}
						D_Clearance(ref SD_CLD, Design_Weir_Length4, ref SD_Rad, num8 / 2.0, design_Head_Loss);
						diam = num42;
						NPass = num14;
						num43 = num8 / (Design_Weir_Length3 * 2.0);
						CntrTop_W = num45 * 144.0 / num42;
						CntrBtm_W = num44 * 144.0 / num42;
						if (CntrTop_W - CntrBtm_W < 2.0)
						{
							CntrBtm_W = CntrTop_W;
							num44 = num45;
							num40 = num26 + num44;
							num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
						}
						Cntr_Bw = 0.0;
						D_Clearance(ref Cntr_CLD, num42, ref Cntr_Rad, num8 / 2.0, design_Head_Loss);
						SD_How = 2.0;
						Cntr_How = 2.0;
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) != 0)
						{
							if (SD_How - 0.5 < Cntr_CLD)
							{
								SD_How = 0.5 + Cntr_CLD;
							}
							if (Cntr_How - 0.5 < SD_CLD)
							{
								Cntr_How = 0.5 + SD_CLD;
							}
						}
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDTop_W);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDBtm_W);
						cTrayGeometry.Diameter.set_RawValue(mdlSulcolGlobals.UnitType.US, diam);
						cTrayGeometry.NumberOfPasses.set_RawValue(aForceThrough: false, NPass);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrTop_W);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrBtm_W);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_Bw);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_How);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_How);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_CLD);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue = SD_Rad != 0;
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_CLD);
						cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue = Cntr_Rad != 0;
						if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, num15);
						}
						Area2(diam, diam / 2.0 - SDTop_W, ref a, ref Sign, ref BW, ref perimeter);
						Area2(diam, CntrBtm_W / 2.0, ref a2, ref Sign, ref BW, ref perimeter);
						num30 = (a2 - a) * 2.0;
						if (!(num43 < num16))
						{
							if (num42 < 120.0)
							{
								num42 = 120.0;
							}
							num14 = 4;
							double num48 = num41 / 2.0;
							double num49 = num12 / 2.0;
							if (num48 < 0.027 * num40)
							{
								num40 = num26 * 1.0989011;
								num48 = (num40 - num26) / 2.0;
								if (num48 > num49)
								{
									num49 = num48;
								}
								num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
							}
							num46 = num41 / 4.0;
							num47 = num12 / 4.0;
							if (num46 < 0.027 * num40)
							{
								num46 = num40 * 0.027;
								if (num46 > num47)
								{
									num47 = num46;
								}
							}
							num44 = num41 / 2.0;
							num45 = num12 / 2.0;
							if (num44 < 0.045 * num40)
							{
								num44 = num40 * 0.045;
								if (num44 > num45)
								{
									num45 = num44;
								}
							}
							segment_Area = num47;
							Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length5);
							SDTop_W = Design_Downcomer_Width;
							segment_Area = num46;
							Dist_Weir(num42, ref Design_Downcomer_Width, segment_Area, ref Design_Weir_Length6);
							SDBtm_W = Design_Downcomer_Width;
							if (SDTop_W - SDBtm_W < 2.0)
							{
								SDBtm_W = SDTop_W;
								Design_Weir_Length6 = Design_Weir_Length5;
								num46 = num47;
							}
							D_Clearance(ref SD_CLD, Design_Weir_Length6, ref SD_Rad, num8 / 4.0, design_Head_Loss);
							CntrTop_W = num45 * 144.0 / num42;
							CntrBtm_W = num44 * 144.0 / num42;
							if (CntrTop_W - CntrBtm_W < 2.0)
							{
								CntrBtm_W = CntrTop_W;
								num44 = num45;
							}
							D_Clearance(ref Cntr_CLD, num42, ref Cntr_Rad, num8 / 4.0, design_Head_Loss);
							diam = num42;
							NPass = num14;
							num43 = num8 / (Design_Weir_Length5 * 4.0);
							num50 = (Math.PI * Math.Pow(num42, 2.0) / 576.0 - (num47 * 2.0 + num45 + num48 * 2.0)) / 4.0;
							double num51 = num50 + num47;
							Dist_Weir(num42, ref Design_Downcomer_Width2, num51, ref Design_Weir_Length7);
							num51 += num48;
							Dist_Weir(num42, ref Design_Downcomer_Width3, num51, ref Design_Weir_Length8);
							OCBtm_W = Design_Downcomer_Width3 - Design_Downcomer_Width2;
							D_Clearance(ref OC_CLD, Design_Weir_Length7 + Design_Weir_Length8, ref OC_Rad, num8 / 2.0, design_Head_Loss);
							SD_How = 2.0;
							Cntr_How = 2.0;
							OC_How = 2.0;
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) != 0)
							{
								if (SD_How - 0.5 < OC_CLD)
								{
									SD_How = 0.5 + OC_CLD;
								}
								if (Cntr_How - 0.5 < OC_CLD)
								{
									Cntr_How = 0.5 + OC_CLD;
								}
								if (OC_How - 0.5 < SD_CLD)
								{
									OC_How = 0.5 + SD_CLD;
								}
							}
							Dist_Dncmr = Design_Downcomer_Width2 + OCBtm_W / 2.0;
							num51 = num50 + num46;
							Dist_Weir(num42, ref Design_Downcomer_Width4, num51, ref Design_Weir_Length9);
							num51 += num49;
							Dist_Weir(num42, ref Design_Downcomer_Width5, num51, ref Design_Weir_Length9);
							OCTop_W = Design_Downcomer_Width5 - Design_Downcomer_Width4;
							if (OCTop_W - OCBtm_W < 2.0)
							{
								OCBtm_W = OCTop_W;
								num48 = num49;
								num40 = num26 + num46 * 2.0;
								num42 = 12.0 * Math.Pow(num40 * 4.0 / Math.PI, 0.5);
							}
							Cntr_Bw = Design_Weir_Length5 * 2.0;
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDTop_W);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, SDBtm_W);
							cTrayGeometry.Diameter.set_RawValue(mdlSulcolGlobals.UnitType.US, diam);
							cTrayGeometry.NumberOfPasses.set_RawValue(aForceThrough: false, NPass);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrTop_W);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, CntrBtm_W);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, OCTop_W);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, OCBtm_W);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_Bw);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_How);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_How);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, OC_How);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, SD_CLD);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue = SD_Rad != 0;
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, OC_CLD);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips.RawValue = OC_Rad != 0;
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_CLD);
							cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue = Cntr_Rad != 0;
							cTrayGeometry.WeirType.RawValue = Conversions.ToString(Interaction.IIf(num19 != 0, "Swept Back", "Normal"));
							cTrayGeometry.OffCenterDistanceTop.set_RawValue(mdlSulcolGlobals.UnitType.US, Dist_Dncmr);
							if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
							{
								cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, num15);
							}
							Area2(diam, diam / 2.0 - SDTop_W, ref a, ref Sign, ref BW, ref perimeter);
							Area2(diam, CntrTop_W / 2.0, ref a2, ref Sign, ref BW, ref perimeter);
							mdlCoreCorrelations.area(diam, diam / 2.0 - Dist_Dncmr + OCBtm_W / 2.0, diam / 2.0 - Dist_Dncmr - OCBtm_W / 2.0, ref area, ref BW);
							num30 = (a2 - a - area) * 2.0;
						}
					}
					if (num20 > 500)
					{
						break;
					}
					double num52 = num43 / num13;
					double num53 = Math.Abs(1.0 - num52);
					if (num53 < 0.0001)
					{
						break;
					}
					num13 *= Math.Pow(num52, 0.7);
				}
			}
			if (num43 > 13.0 && num14 == 4)
			{
				short num19 = 1;
				cTrayGeometry.WeirType.RawValue = "Swept Back";
				double d2 = num42 / 2.0 - SDTop_W;
				varCoreSBW_B = num42 / 18.0;
				varCoreSBW_S = num42 / 10.3;
				varCoreSBW_A = num42 / 12.0;
				double Ab_Loss = default(double);
				double SBW_length = default(double);
				SweptBack_Weir(num42, d2, ref Ab_Loss, ref SBW_length, ref BW);
				Cntr_Bw = SBW_length * 2.0;
				num43 = num8 / (SBW_length * 4.0);
				double num54 = (num50 * 2.0 - Ab_Loss) / 2.0;
				num30 -= 1.0 * Ab_Loss;
				double segment_Area2 = num54 + num47 + Ab_Loss;
				double Design_Downcomer_Width6 = default(double);
				Dist_Weir(num42, ref Design_Downcomer_Width6, segment_Area2, ref Design_Weir_Length7);
				Dist_Dncmr = Design_Downcomer_Width6 + OCBtm_W / 2.0;
				cTrayGeometry.WeirType.RawValue = "Swept Back";
				cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.set_RawValue(mdlSulcolGlobals.UnitType.US, Cntr_Bw);
				cTrayGeometry.OffCenterDistanceTop.set_RawValue(mdlSulcolGlobals.UnitType.US, Dist_Dncmr);
				cTrayGeometry.SweptBackB.set_RawValue(mdlSulcolGlobals.UnitType.US, varCoreSBW_B);
				cTrayGeometry.SweptBackS.set_RawValue(mdlSulcolGlobals.UnitType.US, varCoreSBW_S);
				cTrayGeometry.SweptBackA.set_RawValue(mdlSulcolGlobals.UnitType.US, varCoreSBW_A);
			}
			double num55 = 0.1;
			num5 = Rhol1 - Rhov1;
			num6 = Math.Pow(Rhov1 / num5, 0.5);
			short num56 = 1;
			double num57 = default(double);
			double Cp = default(double);
			do
			{
				if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0))
				{
					num57 = 0.0034 + 0.023 * num55;
				}
				if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
				{
					num57 = 0.0034 + 0.027 * num55;
				}
				if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
				{
					num57 = 0.0034 + 0.027 * num55;
				}
				double num58;
				double num60;
				if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
				{
					num57 = 0.0034 + 0.018 * num55;
					num58 = num7 / num6 / (num55 * num30);
					double num59 = num58 * Math.Sqrt(Rhov1);
					num60 = num57 * Math.Pow(num58, 2.0) * Rhov1;
				}
				else
				{
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						double vs = num7 / num6 / num30;
						Sieve_Perf_Coeff(ref Cp, Lift_Opening, num55, vs);
						num57 = 1.0 / (334.76 * Math.Pow(Cp, 2.0));
					}
					num58 = num7 / num6 / (num55 * num30);
					double num59 = num58 * Math.Sqrt(Rhov1);
					num60 = num57 * Math.Pow(num58, 2.0) * Rhov1;
					if ((Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0))
					{
						double num62;
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							double num61 = 1.55 * Lift_Opening - 0.05;
							num62 = num61 / 62.428 * Math.Pow(num58, 2.0) * Rhov1;
						}
						else
						{
							double num61 = 1.7 * Lift_Opening - 0.05;
							num62 = num61 / 62.428 * Math.Pow(num58, 2.0) * Rhov1;
						}
						num60 = num62;
						float_position = "Full Open";
						num57 = num60 / (Math.Pow(num58, 2.0) * Rhov1);
					}
				}
				if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
				{
					double num63 = (0.0441246 - 0.386469 * Math.Log(TThick)) * Math.Pow(0.345 / (Lift_Opening - TThick), 0.8);
					double num62 = num63 / 62.428 * Math.Pow(num58, 2.0) * Rhov1;
					num60 = num62;
					float_position = "Full Open";
				}
				if (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0)
				{
					double num63 = 0.5 * Math.Pow(0.3175 / (Lift_Opening - 0.25), 0.8);
					double num62 = num63 / 62.428 * Math.Pow(num58, 2.0) * Rhov1;
					num60 = num62;
					float_position = "Full Open";
				}
				if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
				{
					double x3 = num58 * 0.3048 * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.5);
					double num62 = 204.0 * Math.Pow(x3, 2.0) / 25.4 * Rhol1 / 62.428;
					num60 = num62;
					float_position = "Full Open";
					num57 = num60 / (Math.Pow(num58, 2.0) * Rhov1);
				}
				double num64 = num60 / num17;
				if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
				{
					num64 = num60 / num18;
				}
				if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
				{
					num64 = num60 / num18;
				}
				if ((Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
				{
					num64 = num60 / num18;
				}
				if (Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0)
				{
					num64 = num60 / num18;
				}
				if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
				{
					num64 = num60 / num18;
				}
				if (Math.Abs(num64 - 1.0) < 0.0001)
				{
					break;
				}
				num55 *= Math.Pow(num64, 0.4);
				num56 = checked((short)(num56 + 1));
			}
			while (num56 <= 10000);
			cTrayGeometry.FractionalPerforation = num55;
			mdlSulcolGlobals.Calculate(aSection);
		}

		private static void D_Clearance(ref double Cleer, double CLD_Length, ref short Radius12, double GPM88, double Design_Head_Loss)
		{
			double num2;
			if (Operators.CompareString(Type_Device, "SNAP-IN", TextCompare: false) == 0)
			{
				Cleer = 1.0;
				double num = Cleer * CLD_Length;
				Radius12 = 0;
				num2 = 177.71216 * Math.Pow(144.0 * GPM88 * 0.3048 / (448.831 * num), 2.0) / 25.4;
				if (num2 > 1.5)
				{
					num = 144.0 * GPM88 * 0.3048 / (448.831 * Math.Pow(Design_Head_Loss * 25.4 / 177.71216, 0.5));
				}
				Cleer = num / CLD_Length;
				return;
			}
			if (Operators.CompareString(Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				Cleer = ts / 4.0;
				return;
			}
			Cleer = 1.0;
			double num3 = 0.6;
			Radius12 = 0;
			double num4 = 0.0;
			double num5 = Cleer * CLD_Length / 144.0;
			num2 = 6E-05 * (Math.Exp(-0.61 * num4) / 64.348) * Math.Pow(GPM88 / (num3 * num5), 2.0);
			if (num2 > 1.5)
			{
				num5 = Math.Pow(6E-05 * (Math.Exp(-0.61 * num4) / 64.348), 0.5) * (GPM88 / (num3 * Math.Pow(Design_Head_Loss, 0.5)));
			}
			Cleer = num5 * 144.0 / CLD_Length;
			if (Cleer > 1.95)
			{
				num4 = 0.625;
				Radius12 = 1;
				num5 = Math.Pow(6E-05 * (Math.Exp(-0.61 * num4) / 64.348), 0.5) * (GPM88 / (num3 * Math.Pow(Design_Head_Loss, 0.5)));
				Cleer = num5 * 144.0 / CLD_Length;
			}
		}

		public static void Dist_Weir(double Design_Diameter, ref double Design_Downcomer_Width, double Segment_Area, ref double Design_Weir_Length)
		{
			short num = 0;
			double num2 = default(double);
			double a = default(double);
			short Sign = default(short);
			double perimeter = default(double);
			while (true)
			{
				num = checked((short)(num + 1));
				if (num2 <= 0.0)
				{
					num2 = Design_Diameter / 6.0;
				}
				Area2(Design_Diameter, num2, ref a, ref Sign, ref Design_Weir_Length, ref perimeter);
				double num3 = Segment_Area / a;
				double num4 = Math.Abs(1.0 - num3);
				if (num4 < 1E-05 || num > 1900)
				{
					break;
				}
				num2 = Math.Pow(num3, -0.05) * num2;
			}
			Design_Downcomer_Width = Design_Diameter / 2.0 - num2;
		}

		private static void Panel_Calc(double VFlow, double LFlow, double PWL, double HOW, short NR, double Weir_Location, double DeckArea, ref double GasHead, ref double alpha, ref double Froth_Hgt, ref double HS, ref double Spray_Factor, ref double Stability, ref double Pres_Drop, ref double DryDrop, ref double DryDropOld, short Flow, ref double Qlbw8, double fp, double Dp, double DelRho, double Slot_Area, ref double VSFRatio, double Deck_PW, ref double Weep, ref double Vib_Fact, double Af_Factor, ref double UC, ref double UC1, ref double JF1)
		{
			double num = VFlow / (3600.0 * Rhov1 * DeckArea);
			double num2 = 448.831 * LFlow / (3600.0 * Rhol1);
			Qlbw8 = num2 / PWL;
			double num3 = num / fp;
			Dry_Drop(ref DeckArea, num3, ref DryDrop, ref DryDropOld, ref float_position, Slot_Area, fp, Dp);
			double DelP_Bub = default(double);
			double Delp = default(double);
			if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				double FAC = default(double);
				BubCapDelp(num, ref alpha, ref HS, num2, PWL, ref GasHead, ref Froth_Hgt, NR, HOW, DeckArea, ref DelP_Bub, ref FAC, Weir_Location, Flow);
			}
			else
			{
				double sF = 1.0;
				Colwell(HOW, num, fp, ref alpha, ref HS, num2, PWL, DelRho, sF, ref Delp, ref GasHead, ref Froth_Hgt, Dp, TThick);
			}
			double num4 = (Froth_Hgt = HS / (alpha * SysFac));
			Spray_Factor = HS / Dp / (num3 * 0.3048) * Math.Pow(Rhol1 / Rhov1, 0.5);
			if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0)
			{
				Spray_Factor *= 2.5;
				if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
				{
					Spray_Factor = Spray_Factor * 1.2 / 2.5;
				}
				if (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0)
				{
					Spray_Factor = Spray_Factor * 1.8 / 2.5;
				}
				Delp = HS * Rhol1 / 62.428 + DryDrop;
			}
			if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				Delp = DelP_Bub * Rhol1 / 62.428;
				Spray_Factor = 1.0;
			}
			Pres_Drop = Delp * 1.8665;
			Stability = Math.Pow(DryDrop * 62.428 / (Rhol1 * num4 * alpha), 0.5);
			double num5 = num3 * Math.Pow(13.1 * Rhov1, 0.5);
			double num6 = num5;
			if ((Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0))
			{
				num6 = 4.3 * Math.Pow(Surf / Rhov1, 0.2192);
			}
			else if ((Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0))
			{
				double num7 = 1.145 + 0.0003 * Math.Pow(1.125, Math.Pow(1.14 * fp * 100.0, 1.4));
				num6 = num7 * 14.3 * Math.Pow(Surf / Rhov1, 0.064);
			}
			VSFRatio = num5 / num6;
			Sieve_weep(fp, DelRho, Dp, num, num2, HOW, ref HS, DeckArea * fp, PWL, DeckArea, Deck_PW, ref Weep);
			double num8 = DryDrop * 62.428 / Rhol1;
			double num9 = 2.0 * num8 * (Rhol1 - Rhov1) * 32.174 / (12.0 * Rhov1 * Math.Pow(num3, 2.0));
			double num10 = 23.0 * Rhol1 * (HS / 12.0) * fp / (num9 * Math.Pow(Rhov1, 0.5));
			Vib_Fact = num3 / num10;
			Panel_Capacity(fp, Dp, DelRho, num, Af_Factor, Qlbw8, DeckArea, num2, Deck_PW, ref UC, ref UC1, ref JF1);
		}

		private static void Dry_Drop(ref double Ab, double Vh, ref double DryDrop, ref double DryDropOld, ref string float_position, double Slot_Area, double fp, double Dp)
		{
			double num = 0.0;
			double num2 = 0.0;
			DryDrop = 0.0;
			float_position = "Full Open";
			Float_Percent = 0.0;
			num2 = Vh * Math.Sqrt(Rhov1);
			switch (Type_Device)
			{
			case "MVG":
			case "MVGT":
			case "MMVG":
			case "SVG":
			case "LVG":
				num = 0.0034 + 0.023 * fp;
				if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
				{
					num = 0.0034 + 0.027 * fp;
				}
				if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
				{
					num = 0.0034 + 0.027 * fp;
				}
				if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
				{
					num = 0.0034 + 0.018 * fp;
				}
				DryDrop = num * Math.Pow(Vh, 2.0) * Rhov1;
				break;
			case "SIEVE":
			{
				double vs = Vh / fp;
				double Cp = default(double);
				Sieve_Perf_Coeff_Old(ref Cp, Dp, fp, vs);
				num = 1.0 / (334.76 * Math.Pow(Cp, 2.0));
				DryDropOld = num * Math.Pow(Vh, 2.0) * Rhov1;
				Sieve_Perf_Coeff(ref Cp, Dp, fp, vs);
				num = 1.0 / (334.76 * Math.Pow(Cp, 2.0));
				DryDrop = num * Math.Pow(Vh, 2.0) * Rhov1;
				break;
			}
			case "BUBCAP":
			{
				double num8 = 0.5 - 0.4 * Riser_Area / Area_Cap_Field;
				double num13 = Riser_Area / Reversal_Area;
				double num14 = ((!(num13 > 1.0)) ? Math.Pow(1.0 - num13, 2.0) : (0.75 * (num13 - 1.0) * num13));
				num13 = Reversal_Area / Annular_Area;
				double num15 = Riser_Area / Annular_Area;
				double num16 = Riser_Area / Reversal_Area;
				double num9 = ((!(num13 > 1.0)) ? Math.Pow(num16 - num15, 2.0) : (0.75 * (num15 - num16) * num15));
				num13 = Annular_Area / Slot_Area_Each;
				num15 = Riser_Area / Slot_Area_Each;
				num16 = Riser_Area / Annular_Area;
				double num17 = ((!(num13 > 1.0)) ? Math.Pow(num16 - num15, 2.0) : (0.75 * (num15 - num16) * num15));
				num13 = Slot_Area_Each / Area_Between_Caps;
				num15 = Riser_Area / Area_Between_Caps;
				num16 = Riser_Area / Slot_Area_Each;
				double num18 = ((!(num13 > 1.0)) ? Math.Pow(num16 - num15, 2.0) : (0.75 * (num15 - num16) * num15));
				num15 = Riser_Area / Area_Between_Caps;
				num16 = Riser_Area / Area_Cap_Field;
				double num19 = Math.Pow(num15 - num16, 2.0);
				double num20 = 1.65 * Riser_Area / Reversal_Area;
				double num21 = 1.65 * (Riser_Area / Reversal_Area) * (Riser_Area / Annular_Area);
				double num22 = 1.65 * (Riser_Area / Annular_Area) * (Riser_Area / Slot_Area_Each);
				double num23 = 1.65 * (Riser_Area / Slot_Area_Each) * (Riser_Area / Area_Between_Caps);
				double num24 = num8 + num14 + num9 + num17 + num18 + num19 + num20 + num21 + num22 + num23;
				double num25 = num8 + num14 + num9 + num20 + num21;
				DryDrop = num24 * Math.Pow(Vh, 2.0) * (Rhov1 / (5.36 * Rhol1)) * (Rhol1 / 62.428);
				Zero_Seal_Delta_P = (num25 * Math.Pow(Vh, 2.0) * (Rhov1 / (5.36 * Rhol1)) + Slot_Height_Bubcap * (Rhol1 - Rhov1) / Rhol1) * (Rhol1 / 62.428);
				num = DryDrop / (Vh * Vh * Rhov1);
				break;
			}
			case "BDP":
			case "BDH":
			{
				double num3;
				double num26;
				double num28;
				double num29;
				double num6;
				double num9;
				double num8;
				if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
				{
					num3 = (double)Openings * 0.093 * (4.9062 - 2.0 * VALVE_THICKNESS) / 144.0;
					num26 = (double)Openings * 0.875 * (4.9062 - 2.0 * VALVE_THICKNESS - 0.25) / 144.0;
					double num27 = 1.55 * Lift_Opening - 0.05;
					num28 = 0.44;
					num29 = 0.074;
					num6 = num27;
					num9 = 1.2;
					num8 = 0.11;
				}
				else
				{
					num3 = (double)Openings * 0.093 * (2.4062 - 2.0 * VALVE_THICKNESS) / 144.0;
					num26 = (double)Openings * 0.875 * (2.4062 - 2.0 * VALVE_THICKNESS - 0.25) / 144.0;
					double num27 = 1.7 * Lift_Opening - 0.05;
					num28 = 0.58;
					num29 = 0.1;
					num6 = num27;
					num9 = 1.3;
					num8 = 0.11;
				}
				double num10 = Math.Pow(num9 * LIGHT_THICKNESS * Valve_Metal_Density / ((num29 * Math.Pow(Slot_Area / num3, 2.0) - num8) * Rhov1), 0.5);
				double num11 = Math.Pow(num9 * VALVE_THICKNESS * Valve_Metal_Density / ((num6 - num8) * Rhov1), 0.5);
				double num30 = default(double);
				double num7 = default(double);
				if (num7 == num30)
				{
					num11 = Math.Pow(num9 * VALVE_THICKNESS * Valve_Metal_Density / ((num28 * Math.Pow(Slot_Area / num26, 2.0) - num8) * Rhov1), 0.5);
				}
				num30 = num28 / 62.428 * Math.Pow(Vh * Slot_Area / num26, 2.0) * Rhov1;
				double num4 = num29 / 62.428 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1;
				num7 = num6 / 62.428 * Math.Pow(Vh, 2.0) * Rhov1;
				double num12 = ((!(Vh > num10 + (num11 - num10) * FRACTION_LIGHT)) ? (num9 * LIGHT_THICKNESS * Valve_Metal_Density / 62.428 + num8 / 62.428 * Math.Pow(Vh, 2.0) * Rhov1) : (num9 * VALVE_THICKNESS * Valve_Metal_Density / 62.428 + num8 / 62.428 * Math.Pow(Vh, 2.0) * Rhov1));
				if (num30 > num7)
				{
					num7 = num30;
				}
				DryDrop = num4;
				float_position = "Full Closed";
				num = DryDrop / (Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1);
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
					num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
					num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
					if (num30 >= num7)
					{
						num = DryDrop / (Math.Pow(Vh * Slot_Area / num26, 2.0) * Rhov1);
						float_position = "Deck Open";
					}
				}
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			case "RND VALVE":
			case "RV-1":
			{
				double num6 = (0.0441246 - 0.386469 * Math.Log(TThick)) * Math.Pow(0.345 / (Lift_Opening - TThick), 0.8);
				double num10 = Math.Pow(1.35 * LIGHT_THICKNESS * Valve_Metal_Density / (4.1 * Rhov1), 0.5);
				double num11 = Math.Pow(1.35 * VALVE_THICKNESS * Valve_Metal_Density / ((num6 - 0.2) * Rhov1), 0.5);
				double num4 = 0.068879349010059585 * Math.Pow(Vh, 2.0) * Rhov1;
				double num7 = num6 / 62.428 * Math.Pow(Vh, 2.0) * Rhov1;
				double num12 = ((!(Vh > num10 + (num11 - num10) * FRACTION_LIGHT)) ? (1.35 * LIGHT_THICKNESS * Valve_Metal_Density / 62.428 + 0.003203690651630679 * Math.Pow(Vh, 2.0) * Rhov1) : (1.35 * VALVE_THICKNESS * Valve_Metal_Density / 62.428 + 0.003203690651630679 * Math.Pow(Vh, 2.0) * Rhov1));
				DryDrop = num4;
				float_position = "Full Closed";
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
				}
				num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			case "RV-4":
			{
				double num6 = 0.5 * Math.Pow(0.3175 / (Lift_Opening - 0.25), 0.8);
				double num10 = Math.Pow(1.35 * LIGHT_THICKNESS * Valve_Metal_Density / (3.9999999999999996 * Rhov1), 0.5);
				double num11 = Math.Pow(1.35 * VALVE_THICKNESS * Valve_Metal_Density / ((num6 - 0.1) * Rhov1), 0.5);
				double num4 = 0.065675658358428909 * Math.Pow(Vh, 2.0) * Rhov1;
				double num7 = num6 / 62.428 * Math.Pow(Vh, 2.0) * Rhov1;
				double num12 = ((!(Vh > num10 + (num11 - num10) * FRACTION_LIGHT)) ? (1.35 * LIGHT_THICKNESS * Valve_Metal_Density / 62.428 + 0.0016018453258153395 * Math.Pow(Vh, 2.0) * Rhov1) : (1.35 * VALVE_THICKNESS * Valve_Metal_Density / 62.428 + 0.0016018453258153395 * Math.Pow(Vh, 2.0) * Rhov1));
				DryDrop = num4;
				float_position = "Full Closed";
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
				}
				num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			case "SNAP-IN":
			{
				double x = Vh * 0.3048 * Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.5);
				double num4 = 1836.0 * Math.Pow(x, 2.0) / 25.4 * Rhol1 / 62.428;
				double num7 = 204.0 * Math.Pow(x, 2.0) / 25.4 * Rhol1 / 62.428;
				double num12 = 1.0629921259842521;
				DryDrop = num4;
				float_position = "Full Closed";
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
				}
				num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				double num10 = Math.Pow(1685.556 / (Rhol1 * 1836.0), 0.5) / 0.3048 / Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.5);
				double num11 = Math.Pow(1685.556 / (Rhol1 * 204.0), 0.5) / 0.3048 / Math.Pow(Rhov1 / (Rhol1 - Rhov1), 0.5);
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			case "RC-4":
			{
				double num3 = (double)Openings * Math.PI * Math.Pow(Dp / 24.0, 2.0);
				double num4 = 0.0929 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1;
				double num5 = (double)Openings * Math.PI * Dp * (Lift_Opening - VALVE_THICKNESS) / 144.0;
				double num6 = 0.038039 * (Lift_Opening - VALVE_THICKNESS) - 0.004829 + 3.04E-05 * (Valve_Density - 6.0);
				double num7 = num6 * Math.Pow(Vh * Slot_Area / num5, 2.0) * Rhov1;
				double num8 = -0.0005 + 0.0175 * VALVE_THICKNESS + 0.0702 * Math.Pow(VALVE_THICKNESS, 2.0);
				double num9 = 0.01533 + 0.000456 / VALVE_THICKNESS - 1.2122E-07 / Math.Pow(VALVE_THICKNESS, 2.0);
				double num10 = Math.Pow(num9 * LIGHT_THICKNESS * Valve_Metal_Density / ((0.0929 - num8) * Math.Pow(Slot_Area / num3, 2.0) * Rhov1), 0.5);
				double num11 = Math.Pow(num9 * VALVE_THICKNESS * Valve_Metal_Density / ((num6 * Math.Pow(Slot_Area / num5, 2.0) - num8 * Math.Pow(Slot_Area / num3, 2.0)) * Rhov1), 0.5);
				double num12 = ((!(Vh > num10 + (num11 - num10) * FRACTION_LIGHT)) ? (num9 * LIGHT_THICKNESS * Valve_Metal_Density + num8 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1) : (num9 * VALVE_THICKNESS * Valve_Metal_Density + num8 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1));
				DryDrop = num4;
				float_position = "Full Closed";
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
				}
				num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					num = DryDrop / (Math.Pow(Vh * Slot_Area / num5, 2.0) * Rhov1);
				}
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			case "RC-1":
			{
				double num3 = (double)Openings * Math.PI * Math.Pow(Dp / 24.0, 2.0);
				double num4 = 0.0929 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1;
				double num5 = (double)Openings * Math.PI * Dp * (Lift_Opening - VALVE_THICKNESS) / 144.0;
				double num6 = 1.3 * (0.038039 * (Lift_Opening - VALVE_THICKNESS) - 0.004829 + 3.04E-05 * (Valve_Density - 6.0));
				double num7 = num6 * Math.Pow(Vh * Slot_Area / num5, 2.0) * Rhov1;
				double num8 = 2.0 * (-0.0005 + 0.0175 * VALVE_THICKNESS + 0.0702 * Math.Pow(VALVE_THICKNESS, 2.0));
				double num9 = 0.01533 + 0.000456 / VALVE_THICKNESS - 1.2122E-07 / Math.Pow(VALVE_THICKNESS, 2.0);
				double num10 = Math.Pow(num9 * LIGHT_THICKNESS * Valve_Metal_Density / ((0.0929 - num8) * Math.Pow(Slot_Area / num3, 2.0) * Rhov1), 0.5);
				double num11 = Math.Pow(num9 * VALVE_THICKNESS * Valve_Metal_Density / ((num6 * Math.Pow(Slot_Area / num5, 2.0) - num8 * Math.Pow(Slot_Area / num3, 2.0)) * Rhov1), 0.5);
				double num12 = ((!(Vh > num10 + (num11 - num10) * FRACTION_LIGHT)) ? (num9 * LIGHT_THICKNESS * Valve_Metal_Density + num8 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1) : (num9 * VALVE_THICKNESS * Valve_Metal_Density + num8 * Math.Pow(Vh * Slot_Area / num3, 2.0) * Rhov1));
				DryDrop = num4;
				float_position = "Full Closed";
				if (num4 > num12)
				{
					DryDrop = num12;
					float_position = "Partial Open";
				}
				if (num12 < num7)
				{
					DryDrop = num7;
					float_position = "Full Open";
				}
				num = DryDrop / (Math.Pow(Vh, 2.0) * Rhov1);
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					num = DryDrop / (Math.Pow(Vh * Slot_Area / num5, 2.0) * Rhov1);
				}
				Float_Percent = 100.0 * ((Vh - num10) / (num11 - num10));
				if (Operators.CompareString(float_position, "Full Open", TextCompare: false) == 0)
				{
					Float_Percent = 100.0 * Vh / num11;
				}
				if (Operators.CompareString(float_position, "Full Closed", TextCompare: false) == 0)
				{
					Float_Percent = 0.0;
				}
				break;
			}
			}
		}

		private static void Panel_Capacity(double fp, double Dp, double DelRho, double Ub8, double Af_Factor, double Qlbw8, double DeckArea, double gpm8, double FPLL, ref double UC, ref double UC1, ref double JF1)
		{
			AT = Math.PI * Math.Pow(diam / 2.0, 2.0) / 144.0;
			double num = Ub8 * Math.Pow(Rhov1 / DelRho, 0.5);
			double num2 = num / Af_Factor;
			double num3 = num * DeckArea;
			checked
			{
				if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) != 0)
				{
					double num4;
					if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0))
					{
						num4 = 0.3 + 0.0422 * Math.Log(Surf) - 0.00415 * Math.Pow(Math.Log(Surf), 2.0);
					}
					else if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
					{
						num4 = 0.3 + 0.0422 * Math.Log(Surf) - 0.00415 * Math.Pow(Math.Log(Surf), 2.0);
						num4 *= 1.088;
					}
					else
					{
						num4 = 0.28 + 0.0206 * Math.Log(Surf);
						if (Operators.CompareString(Type_Device, "BDP", TextCompare: false) == 0)
						{
							num4 = 0.26 + 0.0378 * Math.Log(Surf) - 0.003727 * Math.Pow(Math.Log(Surf), 2.0);
						}
						if (Operators.CompareString(Type_Device, "LVG", TextCompare: false) == 0)
						{
							num4 = 0.26 + 0.02 * Math.Log(Surf);
						}
						if ((Operators.CompareString(Type_Device, "RND VALVE", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RV-4", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-1", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "RC-4", TextCompare: false) == 0))
						{
							num4 = 0.285 + 0.02 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0)
						{
							num4 = 0.28 + 0.0206 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0)
						{
							num4 = 0.28 + 0.0206 * Math.Log(Surf);
						}
						if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
						{
							num4 = 0.28 + 0.0206 * Math.Log(Surf);
						}
					}
					double y = 0.65;
					if (ts > 24.0)
					{
						y = 0.45;
					}
					double num6;
					if (Qlbw8 < 2.0)
					{
						double num5 = 0.0026 * Math.Pow(Qlbw8, 4.0) - 0.0183 * Math.Pow(Qlbw8, 3.0) + 0.0511 * Math.Pow(Qlbw8, 2.0) - 0.072 * Qlbw8 + 0.05;
						num6 = Math.Pow(ts / 24.0, y) * (num4 - num5);
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							num6 = Math.Pow(ts / 24.0, y) * (num4 - 0.012) * (0.95 + 0.025 * Qlbw8);
						}
					}
					else
					{
						num6 = Math.Pow(ts / 24.0, y) * (num4 - 0.0033 * Qlbw8);
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							num6 = Math.Pow(ts / 24.0, y) * (num4 - 0.006 * Qlbw8);
						}
					}
					double num7 = ((!(Rhov1 < 0.07)) ? 1.0 : ((!(Rhov1 > 0.0002)) ? 0.5 : (0.08535 * Math.Log(Rhov1) + 1.227)));
					UC = 100.0 * num2 / (num7 * num6 * SysFac);
					double num8 = Qlbw8 / num3;
					double num9 = 100.0 / UC * num3;
					double num10 = num9 * num8;
					if (num10 > 13.0)
					{
						num8 = num2 / Qlbw8;
						double num11;
						if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
						{
							num10 = num4 / (num8 / Math.Pow(ts / 24.0, y) + 0.006);
							num11 = Math.Pow(ts / 24.0, y) * (num4 - 0.006 * num10);
						}
						else
						{
							num10 = num4 / (num8 / Math.Pow(ts / 24.0, y) + 0.0033);
							num11 = Math.Pow(ts / 24.0, y) * (num4 - 0.0033 * num10);
						}
						UC1 = 100.0 * num2 / (num11 * SysFac) / num7;
					}
					else
					{
						short num12 = 1;
						double num11;
						do
						{
							if (num10 < 2.0)
							{
								double num5 = 0.0026 * Math.Pow(num10, 4.0) - 0.0183 * Math.Pow(num10, 3.0) + 0.0511 * Math.Pow(num10, 2.0) - 0.072 * num10 + 0.05;
								num11 = Math.Pow(ts / 24.0, y) * (num4 - num5);
								if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
								{
									num11 = Math.Pow(ts / 24.0, y) * (num4 - 0.012) * (0.95 + 0.025 * num10);
								}
							}
							else
							{
								num11 = Math.Pow(ts / 24.0, y) * (num4 - 0.0033 * num10);
								if (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0)
								{
									num11 = Math.Pow(ts / 24.0, y) * (num4 - 0.006 * num10);
								}
							}
							UC1 = 100.0 * num2 / num3 * num9 / (num11 * SysFac);
							double num13 = 100.0 / UC1 * num9;
							num10 = num13 * num8;
							num9 = num13;
							num12 = (short)unchecked(num12 + 1);
						}
						while (num12 <= 10);
						UC1 = 100.0 * num2 / (num7 * num11 * SysFac);
					}
					if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
					{
						double x = Rhov1 / (Rhol1 - Rhov1);
						double num14 = Math.Pow(x, 0.04);
						double num15 = 0.20412 * Math.Sqrt(ts);
						double num16 = Math.Pow(Af_Factor, 0.5);
						if (num16 > 1.25)
						{
							num16 = 1.25;
						}
						double num17 = ((Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) != 0) ? (0.8425 * Math.Exp(6.0 / 35.0)) : (0.8425 * Math.Exp(0.12 / (Dp + 0.2))));
						double x2 = 100.0 * fp;
						double num18 = ((!((AT - Af_Factor * DeckArea) / AT < 0.02)) ? Math.Pow((AT - Af_Factor * DeckArea) / AT, -0.2) : 2.1867241478865562);
						double d = Math.Pow(x2, 0.25) * Math.Pow(0.25 + Qlbw8, 0.21);
						d = 1.0 - 1.0 / Math.Exp(d);
						double num19;
						if (Qlbw8 < 4.0)
						{
							num19 = 1.0;
						}
						else
						{
							num19 = num18 * -0.32 * Math.Pow(1.0 - 4.0 / Qlbw8, 1.44);
							num19 = Math.Exp(num19);
						}
						double num20 = 0.522 * num14 * num15 * num16 * num17 * d * num19;
						double num21 = num20 * DeckArea;
						double num22 = 100.0 * num3 / (num21 * SysFac);
						UC = num22 / 0.82;
						num8 = Qlbw8 / num3;
						num9 = 100.0 / num22 * num3;
						num10 = num9 * num8;
						short num12 = 1;
						double num25;
						do
						{
							d = Math.Pow(x2, 0.25) * Math.Pow(0.25 + num10, 0.21);
							d = 1.0 - 1.0 / Math.Exp(d);
							if (num10 < 4.0)
							{
								num19 = 1.0;
							}
							else
							{
								num19 = num18 * -0.32 * Math.Pow(1.0 - 4.0 / num10, 1.44);
								num19 = Math.Exp(num19);
							}
							double num23 = 0.522 * num14 * num15 * num16 * num17 * d * num19;
							double num24 = num23 * DeckArea;
							num25 = 100.0 * num3 / (num24 * SysFac);
							double num13 = 100.0 / num25 * num3;
							double num26 = Math.Abs(1.0 - num13 / num9);
							if (num26 < 1E-06)
							{
								break;
							}
							num10 = num13 * num8;
							num9 = num13;
							num12 = (short)unchecked(num12 + 1);
						}
						while (num12 <= 100);
						UC1 = num25 / 0.82;
					}
				}
				if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
				{
					double num27 = SD_How;
					if (num27 < 0.5)
					{
						num27 = 0.5;
					}
					double num28 = (0.0058 + 0.15 * Math.Pow(Qlbw8, 0.08) + 0.286 * Math.Pow(num27, -0.23) * Math.Pow((Rhol1 - Rhov1) / Rhov1, -0.26)) * Math.Pow(ts / 12.0, 0.68);
					double num29 = -0.289 + 0.033 * Math.Pow(Rhol1 - Rhov1, 0.59) * Math.Pow(Qlbw8, -0.17) + 0.516 * Math.Pow(num27, -0.024) * Math.Pow((Rhol1 - Rhov1) / Rhov1, -0.16) + 0.08 * Math.Pow(ts / 12.0, 1.39);
					double num30 = num28;
					if (num29 < num30)
					{
						num30 = num29;
					}
					double num31 = 105.0 * num3 / (DeckArea * num30 * SysFac);
					double num32 = 1.0 / (num31 / 100.0);
					double num36;
					do
					{
						double num33 = (0.0058 + 0.15 * Math.Pow(num32 * Qlbw8, 0.08) + 0.286 * Math.Pow(num27, -0.23) * Math.Pow((Rhol1 - Rhov1) / Rhov1, -0.26)) * Math.Pow(ts / 12.0, 0.68);
						double num34 = -0.289 + 0.033 * Math.Pow(Rhol1 - Rhov1, 0.59) * Math.Pow(num32 * Qlbw8, -0.17) + 0.516 * Math.Pow(num27, -0.024) * Math.Pow((Rhol1 - Rhov1) / Rhov1, -0.16) + 0.08 * Math.Pow(ts / 12.0, 1.39);
						num30 = num33;
						if (num34 < num30)
						{
							num30 = num34;
						}
						double num35 = 105.0 * num32 * num3 / (DeckArea * num30 * SysFac);
						num36 = Math.Abs(1.0 - num35 / 100.0);
						num32 *= 100.0 / num35;
					}
					while (num36 > 0.001);
					double num37 = 100.0 / num32;
					UC1 = num37 / 0.82;
					double x = Rhov1 / (Rhol1 - Rhov1);
					double num38 = Math.Pow(x, 0.04);
					double num39 = Math.Exp(-11.0 / ts);
					double num40 = Math.Pow(Af_Factor, 0.5);
					if (num40 > 1.224745)
					{
						double num16 = 1.224745;
					}
					double num41 = Math.Exp(2.51 / (0.5 + RiserID + 1.51 * Math.Pow(Qlbw8, 0.77)));
					double d2 = Math.Pow(fp, 0.31) * Math.Pow(0.25 + Qlbw8, 0.2);
					d2 = 1.0 - 1.0 / Math.Exp(d2);
					double num42 = ((!(Qlbw8 < ts / 6.0)) ? Math.Exp(-0.6 * Math.Pow(1.0 - ts / (6.0 * Qlbw8), 2.0)) : 1.0);
					double num43 = 0.9 * num38 * num39 * num40 * num41 * d2 * num42;
					double num44 = num43 * Af_Factor * DeckArea;
					double num45 = 100.0 * num3 / (num44 * SysFac);
					UC = num45 / 0.82;
				}
				if ((Operators.CompareString(Type_Device, "MVG", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MVGT", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "MMVG", TextCompare: false) == 0))
				{
					JF1 = UC * 0.82 / 0.95;
				}
				else
				{
					JF1 = UC * 0.85;
					double num46 = Math.Pow(Rhov1, 0.1655) / 2.397 * Math.Pow(ts / 12.0, 0.648965);
					double num47 = -0.00772815 - 0.0095387 * Math.Pow(ts / 12.0, 0.394) * Math.Log(ts / 12.0);
					double num48 = Math.Exp(0.006748 - 10.8 / ts - 0.10322 * Math.Log(ts));
					double num49 = num47 * Rhov1 + num48;
					double num50 = num46;
					if (num49 < num50)
					{
						num50 = num49;
					}
					double num51 = 0.6 - 0.06 * Rhov1;
					if (num51 < num50)
					{
						num50 = num51;
					}
					double num52 = 100.0 * (num3 + gpm8 * FPLL / 13000.0) / (DeckArea * num50 * SysFac);
					double x = Rhov1 / (Rhol1 - Rhov1);
					double num14 = Math.Pow(x, 0.04);
					double num15 = 0.20412 * Math.Sqrt(ts);
					double num16 = Math.Pow(Af_Factor, 0.5);
					if (num16 > 1.25)
					{
						num16 = 1.25;
					}
					double num17 = 0.8425 * Math.Exp(6.0 / 35.0);
					double x2 = 100.0 * fp;
					double num18 = ((!((AT - Af_Factor * DeckArea) / AT < 0.02)) ? Math.Pow((AT - Af_Factor * DeckArea) / AT, -0.2) : 2.1867241478865562);
					double d = Math.Pow(x2, 0.25) * Math.Pow(0.25 + Qlbw8, 0.21);
					d = 1.0 - 1.0 / Math.Exp(d);
					double num19;
					if (Qlbw8 < 4.0)
					{
						num19 = 1.0;
					}
					else
					{
						num19 = num18 * -0.32 * Math.Pow(1.0 - 4.0 / Qlbw8, 1.44);
						num19 = Math.Exp(num19);
					}
					double num20 = 0.522 * num14 * num15 * num16 * num17 * d * num19;
					double num21 = num20 * DeckArea;
					double num53 = 100.0 * num3 / (num21 * SysFac);
					if (num52 > JF1)
					{
						double num54 = num52 - JF1;
						double num55 = JF1 + 0.5 * num54;
						if ((Operators.CompareString(Type_Device, "BDH", TextCompare: false) == 0) | (Operators.CompareString(Type_Device, "SVG", TextCompare: false) == 0))
						{
							if (num55 > num53 / 1.05)
							{
								num55 = num53 / 1.05;
							}
							if (num55 < JF1)
							{
								num55 = JF1;
							}
						}
						JF1 = num55;
					}
				}
				if (Operators.CompareString(Type_Device, "BUBCAP", TextCompare: false) == 0)
				{
					JF1 = UC1 * 0.82;
				}
				if (Operators.CompareString(Type_Device, "SIEVE", TextCompare: false) == 0)
				{
					JF1 = UC1 * 0.82;
				}
			}
		}
	}
}
