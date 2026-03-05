using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	internal sealed class mdlInternalsCalc
	{
		public const int idxSumpf = 1;

		public const int idxGaseintritt = 2;

		public const int idxGasaustritt = 3;

		public const int idxKonus = 4;

		public const int idxGerade = 5;

		public const int idxSammler = 6;

		public const int idxFlEinSammler = 7;

		public const int idxTraeger = 8;

		public const int idxTragrost = 9;

		public const int idxPkgTray = 10;

		public const int idxReserveHoehe = 11;

		public const int idxVerteiler = 12;

		public const int idxFlEinVerteiler = 13;

		public const int idxMannloch = 14;

		public const int idxFlansch = 15;

		public const int idxTop = 16;

		public const int idxKonSegmnt = 17;

		public const int idxOrientH_1 = 20;

		public const int idxOrientH_2 = 22;

		public const int idxLiqFeed = 23;

		public const double SMALL_MANHOLE_DEFAULT = 600.0;

		public const double BIG_MANHOLE_DEFAULT = 800.0;

		public const double BED_LIM_HEIGHT = 0.04;

		public static string L_direc;

		private static short mMaxCollectorDiameterNotNONE;

		private static short mMaxSupportDiameterNotNONE;

		private static short mMaxDistributorDiameterNotNONE;

		public static double st_norm_zuw(short sec, ref double diam_ber)
		{
			int try0000_dispatch = -1;
			int num3 = default(int);
			int num2 = default(int);
			int num = default(int);
			double num5 = default(double);
			short num4 = default(short);
			double num8 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					int num6;
					object instance;
					object[] array;
					object[] array2;
					string[] note;
					int num7;
					object[] array3;
					bool[] array4;
					switch (try0000_dispatch)
					{
					default:
						ProjectData.ClearProjectError();
						num3 = 2;
						goto IL_0008;
					case 486:
						{
							num2 = num;
							switch (num3)
							{
							case 2:
								break;
							case 1:
								goto IL_0190;
							default:
								goto end_IL_0000;
							}
							goto IL_0165;
						}
						IL_0165:
						num = 15;
						modErrorHandling.ErrorHandler("Calc.st_norm_zuw");
						goto IL_0173;
						IL_0173:
						num = 16;
						ProjectData.ClearProjectError();
						if (num2 == 0)
						{
							throw ProjectData.CreateProjectError(-2146828268);
						}
						goto IL_0190;
						IL_0144:
						num = 12;
						num5 = mdlSulcolGlobals.st_typ[num4] / 1000.0;
						goto IL_015a;
						IL_0190:
						num6 = num2 + 1;
						num2 = 0;
						switch (num6)
						{
						case 1:
							break;
						case 2:
							goto IL_0008;
						case 3:
							goto IL_0019;
						case 4:
							goto IL_002c;
						case 5:
							goto IL_008e;
						case 6:
							goto IL_0119;
						case 7:
						case 8:
							goto IL_0127;
						case 9:
						case 10:
							goto IL_012c;
						case 11:
							goto IL_0135;
						case 12:
							goto IL_0144;
						case 13:
							goto IL_015a;
						case 15:
							goto IL_0165;
						case 16:
							goto IL_0173;
						default:
							goto end_IL_0000;
						case 14:
						case 17:
							goto end_IL_0000_2;
						}
						goto default;
						IL_0008:
						num = 2;
						diam_ber *= 1000.0;
						goto IL_0019;
						IL_0019:
						num = 3;
						if (diam_ber > 2000.0)
						{
							goto IL_002c;
						}
						goto IL_0127;
						IL_002c:
						num = 4;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.sections[sec], null, "GeometryData", new object[0], null, null, null), null, "Diameter", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[35] }, null, null, OptimisticSet: false, RValueBase: true);
						goto IL_008e;
						IL_008e:
						num = 5;
						instance = mdlSulcolGlobals.gProject.SectionController.sections[sec];
						array = new object[2] { 35, null };
						array2 = array;
						note = mdlSulcolGlobals.note;
						num7 = 35;
						array2[1] = note[num7];
						array3 = array;
						array4 = new bool[2] { false, true };
						NewLateBinding.LateCall(instance, null, "AddWarning", array3, null, null, array4, IgnoreReturn: true);
						if (array4[1])
						{
							mdlSulcolGlobals.note[num7] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(string));
						}
						goto IL_0119;
						IL_015a:
						num = 13;
						num8 = num5;
						goto end_IL_0000_2;
						IL_0119:
						num = 6;
						diam_ber = 2000.0;
						goto IL_0127;
						IL_0127:
						num = 8;
						num4 = 0;
						goto IL_012c;
						IL_012c:
						num = 10;
						num4 = checked((short)(num4 + 1));
						goto IL_0135;
						IL_0135:
						num = 11;
						if (!(diam_ber <= mdlSulcolGlobals.d_st_range[num4]))
						{
							goto IL_012c;
						}
						goto IL_0144;
						end_IL_0000:
						break;
					}
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 486;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_2:
				break;
			}
			double result = num8;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		public static double NormNozzleDiameter(ref double aCalculatedNozzleDiameter)
		{
			if (aCalculatedNozzleDiameter > 2000.0)
			{
				return 2000.0;
			}
			short num = 0;
			do
			{
				num = checked((short)(num + 1));
			}
			while (!(aCalculatedNozzleDiameter <= mdlSulcolGlobals.d_st_range[num]));
			return mdlSulcolGlobals.st_typ[num];
		}

		public static double mass_mm2nozzle_normsizes(ref double number)
		{
			string value = string.Empty;
			double num = number / 1000.0 * 3.28083343667959 * 12.0;
			double num2 = num;
			checked
			{
				if (num2 >= 0.0 && num2 <= 0.5)
				{
					value = "0.5";
				}
				else if (num2 >= 0.5 && num2 <= 1.5)
				{
					value = SmartFormat((double)(short)Math.Round(num * 4.0) / 4.0, "0.##");
				}
				else if (num2 >= 1.5 && num2 <= 4.0)
				{
					value = SmartFormat((double)(short)Math.Round(num * 2.0) / 2.0, "0.#");
				}
				else if (num2 >= 4.0 && num2 <= 6.0)
				{
					value = Strings.Format((short)Math.Round(num), "0");
				}
				else if (num2 >= 6.0 && num2 <= 20.0)
				{
					value = Strings.Format((short)Math.Round(num / 2.0) * 2, "0");
				}
				else if (num2 >= 20.0 && num2 <= 24.0)
				{
					value = Strings.Format((short)Math.Round(num / 4.0) * 4, "0");
				}
				else if (num2 > 24.0)
				{
					value = Strings.Format((short)Math.Round(num / 6.0) * 6, "0");
				}
				return Conversions.ToDouble(value);
			}
		}

		private static string SmartFormat(double number, string fstring)
		{
			if (Conversion.Int(number) == number)
			{
				return Strings.Format(number, "0");
			}
			return Strings.Format(number, fstring);
		}

		public static void MakeDistributorRecommendation(ref CInternalVars iv)
		{
			zuw_verteiler(ref iv);
		}

		public static void MakeRecommendation(ref CInternalVars iv)
		{
			if (!iv.mixbed_f)
			{
				SetDefaultDistributor(ref iv);
			}
			if (iv.sec != iv.maxsec)
			{
				if (!iv.NextSec().mixbed_f)
				{
					SetDefaultCollectorAndSupport(ref iv);
				}
			}
			else
			{
				SetDefaultCollectorAndSupport(ref iv);
			}
		}

		private static void SetDefaultDistributor(ref CInternalVars iv)
		{
			zuw_verteiler(ref iv);
			short num = zuw_matpackindex_matintindex(ref iv.mat_packf);
			iv.vt_mat_index_f = num;
			iv.vt_mat_txt_f = mdlPackingCalc.Mattyp[num];
			switch (iv.vt_txt_f)
			{
			case "VEP":
			case "VEPW":
			case "VKH":
			case "VEH":
			case "VEPK":
			case "VKPK":
				iv.lslf = 60.0;
				break;
			default:
				iv.lslf = 70.0;
				break;
			}
			switch (iv.vt_index_f)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 13:
			case 14:
			case 15:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 38:
			case 39:
				iv.quality_txt_f = "g";
				break;
			case 28:
				iv.quality_txt_f = "b";
				break;
			default:
				iv.quality_txt_f = "vg";
				break;
			}
			CInternalVars obj = iv;
			string ql_txt = iv.quality_txt_f;
			obj.quality_index_f = zuw_qltxt_qlindex(ref ql_txt);
		}

		private static void SetDefaultCollectorAndSupport(ref CInternalVars iv)
		{
			string mat_packing = iv.mat_packf;
			short num = zuw_matpackindex_matintindex(ref mat_packing);
			iv.sm_mat_index_f = num;
			iv.sm_mat_txt_f = mdlPackingCalc.Mattyp[num];
			iv.rt_mat_index_f = num;
			iv.rt_mat_txt_f = mdlPackingCalc.Mattyp[num];
			zuw_tragrost(ref iv);
			zuw_sammler(ref iv);
			if ((Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLRT", TextCompare: false) == 0))
			{
				iv.rt_index_f = 4;
				iv.rt_txt_f = mdlSulcolGlobals.typert[4];
				iv.rt_mat_index_f = 7;
				iv.rt_mat_txt_f = mdlPackingCalc.Mattyp[7];
			}
		}

		public static bool refresh_liqinlet(ref string aNextDistributorType, ref string aCollectorType, ref string aOldInletType, ref ComboBox aFeedLiquidCombo, ref bool aIsMixed)
		{
			aFeedLiquidCombo.Items.Clear();
			aFeedLiquidCombo.Items.Add(mdlSulcolGlobals.liqfeed_type[0]);
			bool result = default(bool);
			if (Operators.CompareString(aOldInletType, mdlSulcolGlobals.liqfeed_type[0], TextCompare: false) == 0)
			{
				result = true;
			}
			if (((Operators.CompareString(aNextDistributorType, "NONE", TextCompare: false) == 0) & aIsMixed) | (Operators.CompareString(aNextDistributorType, "NONE", TextCompare: false) != 0))
			{
				aFeedLiquidCombo.Items.Add(mdlSulcolGlobals.liqfeed_type[2]);
				if (Operators.CompareString(aOldInletType, mdlSulcolGlobals.liqfeed_type[2], TextCompare: false) == 0)
				{
					result = true;
				}
			}
			switch (aCollectorType)
			{
			case "SLR":
			case "SLM":
			case "SLMT":
			case "SLRT":
			case "SKP":
			case "SLRTD":
			case "SLMTD":
				aFeedLiquidCombo.Items.Add(mdlSulcolGlobals.liqfeed_type[1]);
				if (Operators.CompareString(aOldInletType, mdlSulcolGlobals.liqfeed_type[1], TextCompare: false) == 0)
				{
					result = true;
				}
				break;
			case "SK":
			case "SKT":
				aFeedLiquidCombo.Items.Add(mdlSulcolGlobals.liqfeed_type[3]);
				if (Operators.CompareString(aOldInletType, mdlSulcolGlobals.liqfeed_type[3], TextCompare: false) == 0)
				{
					result = true;
				}
				break;
			case "NONE":
				if (Operators.CompareString(aNextDistributorType, "VSI", TextCompare: false) == 0)
				{
					aFeedLiquidCombo.Items.Add(mdlSulcolGlobals.liqfeed_type[1]);
					if (Operators.CompareString(aOldInletType, mdlSulcolGlobals.liqfeed_type[1], TextCompare: false) == 0)
					{
						result = true;
					}
				}
				break;
			}
			return result;
		}

		private static void zuw_sammler(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num3 = default(int);
			int num2 = default(int);
			int num = default(int);
			string text = default(string);
			double diam = default(double);
			double igbf = default(double);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			double ipf = default(double);
			string left = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					int num4;
					switch (try0000_dispatch)
					{
					default:
						ProjectData.ClearProjectError();
						num3 = 2;
						goto IL_0008;
					case 1231:
						{
							num2 = num;
							switch (num3)
							{
							case 2:
								break;
							case 1:
								goto IL_03a1;
							default:
								goto end_IL_0000;
							}
							goto IL_0376;
						}
						IL_0376:
						num = 69;
						modErrorHandling.ErrorHandler("Calc.zuw_sammler");
						goto IL_0384;
						IL_0384:
						num = 70;
						ProjectData.ClearProjectError();
						if (num2 == 0)
						{
							throw ProjectData.CreateProjectError(-2146828268);
						}
						goto IL_03a1;
						IL_035f:
						num = 66;
						iv.sm_mat_txt_f = mdlPackingCalc.Mattyp[7];
						goto end_IL_0000_2;
						IL_03a1:
						num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0008;
						case 3:
							goto IL_0011;
						case 4:
							goto IL_001c;
						case 5:
							goto IL_0027;
						case 6:
							goto IL_003f;
						case 7:
							goto IL_0071;
						case 8:
							goto IL_00a3;
						case 9:
							goto IL_00ae;
						case 10:
							goto IL_00be;
						case 11:
							goto IL_00ca;
						case 13:
							goto IL_00e1;
						case 14:
							goto IL_00f1;
						case 15:
							goto IL_00fb;
						case 17:
							goto IL_010b;
						case 18:
							goto IL_010f;
						case 19:
							goto IL_011b;
						case 23:
							goto IL_0137;
						case 24:
							goto IL_015d;
						case 26:
							goto IL_016d;
						case 27:
							goto IL_0199;
						case 29:
							goto IL_01a9;
						case 30:
							goto IL_01d5;
						case 32:
							goto IL_01e2;
						case 33:
							goto IL_0218;
						case 35:
							goto IL_0225;
						case 36:
							goto IL_0229;
						case 37:
							goto IL_0235;
						case 12:
						case 16:
						case 21:
						case 22:
						case 25:
						case 28:
						case 31:
						case 34:
						case 38:
						case 39:
							goto IL_0247;
						case 41:
						case 42:
							goto IL_024e;
						case 43:
							goto IL_0263;
						case 44:
							goto IL_0273;
						case 45:
							goto IL_027f;
						case 47:
							goto IL_0296;
						case 48:
							goto IL_029a;
						case 49:
							goto IL_02a6;
						case 52:
							goto IL_02ba;
						case 53:
							goto IL_02cf;
						case 54:
							goto IL_02df;
						case 55:
							goto IL_02eb;
						case 57:
							goto IL_02ff;
						case 58:
							goto IL_0303;
						case 59:
							goto IL_030f;
						case 40:
						case 46:
						case 50:
						case 51:
						case 56:
						case 60:
						case 61:
						case 62:
							goto IL_0321;
						case 63:
							goto IL_0335;
						case 64:
							goto IL_0341;
						case 65:
							goto IL_0353;
						case 66:
							goto IL_035f;
						case 69:
							goto IL_0376;
						case 70:
							goto IL_0384;
						default:
							goto end_IL_0000;
						case 20:
						case 67:
						case 68:
						case 71:
							goto end_IL_0000_2;
						}
						goto default;
						IL_0008:
						num = 2;
						text = string.Empty;
						goto IL_0011;
						IL_0011:
						num = 3;
						diam = iv.diam;
						goto IL_001c;
						IL_001c:
						num = 4;
						igbf = iv.Igbf;
						goto IL_0027;
						IL_0027:
						num = 5;
						num5 = igbf * iv.lmaxf / 100.0;
						goto IL_003f;
						IL_003f:
						num = 6;
						num6 = Math.Pow(10.0, Math.Log10(112.0) - Math.Log10(diam / 0.8));
						goto IL_0071;
						IL_0071:
						num = 7;
						num7 = Math.Pow(10.0, Math.Log10(90.0) - Math.Log10(diam / 2.0));
						goto IL_00a3;
						IL_00a3:
						num = 8;
						ipf = iv.ipf;
						goto IL_00ae;
						IL_00ae:
						num = 9;
						if (diam <= 0.3)
						{
							goto IL_00be;
						}
						goto IL_00e1;
						IL_00be:
						num = 10;
						iv.sm_index_f = 7;
						goto IL_00ca;
						IL_00ca:
						num = 11;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[7];
						goto IL_0247;
						IL_00e1:
						num = 13;
						if (diam > 8.0)
						{
							goto IL_00f1;
						}
						goto IL_0137;
						IL_00f1:
						num = 14;
						if (num5 <= num7)
						{
							goto IL_00fb;
						}
						goto IL_010b;
						IL_00fb:
						num = 15;
						text = Conversions.ToString(2);
						goto IL_0247;
						IL_010b:
						num = 17;
						goto IL_010f;
						IL_010f:
						num = 18;
						iv.sm_index_f = 4;
						goto IL_011b;
						IL_011b:
						num = 19;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[4];
						goto end_IL_0000_2;
						IL_0137:
						num = 23;
						if (diam <= 0.8 && num5 <= 112.0)
						{
							goto IL_015d;
						}
						goto IL_016d;
						IL_015d:
						num = 24;
						text = Conversions.ToString(1);
						goto IL_0247;
						IL_016d:
						num = 26;
						if (diam > 0.8 && diam <= 3.0 && num5 <= num6)
						{
							goto IL_0199;
						}
						goto IL_01a9;
						IL_0199:
						num = 27;
						text = Conversions.ToString(1);
						goto IL_0247;
						IL_01a9:
						num = 29;
						if (diam > 3.0 && diam <= 8.0 && num5 <= num7)
						{
							goto IL_01d5;
						}
						goto IL_01e2;
						IL_01d5:
						num = 30;
						text = Conversions.ToString(2);
						goto IL_0247;
						IL_01e2:
						num = 32;
						if (diam >= 2.0 && diam <= 3.0 && num5 > num6 && num5 <= num7)
						{
							goto IL_0218;
						}
						goto IL_0225;
						IL_0218:
						num = 33;
						text = Conversions.ToString(2);
						goto IL_0247;
						IL_0225:
						num = 35;
						goto IL_0229;
						IL_0229:
						num = 36;
						iv.sm_index_f = 4;
						goto IL_0235;
						IL_0235:
						num = 37;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[4];
						goto IL_0247;
						IL_0247:
						num = 39;
						left = text;
						goto IL_024e;
						IL_024e:
						num = 42;
						if (Operators.CompareString(left, Conversions.ToString(1), TextCompare: false) == 0)
						{
							goto IL_0263;
						}
						goto IL_02ba;
						IL_0263:
						num = 43;
						if (ipf == 1.0)
						{
							goto IL_0273;
						}
						goto IL_0296;
						IL_0273:
						num = 44;
						iv.sm_index_f = 0;
						goto IL_027f;
						IL_027f:
						num = 45;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[0];
						goto IL_0321;
						IL_0296:
						num = 47;
						goto IL_029a;
						IL_029a:
						num = 48;
						iv.sm_index_f = 2;
						goto IL_02a6;
						IL_02a6:
						num = 49;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[2];
						goto IL_0321;
						IL_02ba:
						num = 52;
						if (Operators.CompareString(left, Conversions.ToString(2), TextCompare: false) == 0)
						{
							goto IL_02cf;
						}
						goto IL_0321;
						IL_02cf:
						num = 53;
						if (ipf == 1.0)
						{
							goto IL_02df;
						}
						goto IL_02ff;
						IL_02df:
						num = 54;
						iv.sm_index_f = 1;
						goto IL_02eb;
						IL_02eb:
						num = 55;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[1];
						goto IL_0321;
						IL_02ff:
						num = 57;
						goto IL_0303;
						IL_0303:
						num = 58;
						iv.sm_index_f = 3;
						goto IL_030f;
						IL_030f:
						num = 59;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[3];
						goto IL_0321;
						IL_0321:
						num = 62;
						if (iv.sec != iv.maxsec)
						{
							goto end_IL_0000_2;
						}
						goto IL_0335;
						IL_0335:
						num = 63;
						iv.sm_index_f = 6;
						goto IL_0341;
						IL_0341:
						num = 64;
						iv.sm_txt_f = mdlSulcolGlobals.smtype[6];
						goto IL_0353;
						IL_0353:
						num = 65;
						iv.sm_mat_index_f = 7;
						goto IL_035f;
						end_IL_0000:
						break;
					}
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1231;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_2:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static void zuw_tragrost(ref CInternalVars iv)
		{
			switch (mdlPackingCalc.packingTypes[Conversions.ToInteger(iv.packtype_f)].IpGroup)
			{
			case 1:
			{
				double diam2 = iv.diam;
				if (diam2 < 0.3)
				{
					iv.rt_index_f = 2;
					iv.rt_txt_f = mdlSulcolGlobals.typert[2];
				}
				else if (diam2 < 0.8)
				{
					iv.rt_index_f = 0;
					iv.rt_txt_f = mdlSulcolGlobals.typert[0];
				}
				else
				{
					iv.rt_index_f = 1;
					iv.rt_txt_f = mdlSulcolGlobals.typert[1];
				}
				break;
			}
			case 2:
			{
				double diam = iv.diam;
				if (diam < 0.8)
				{
					iv.rt_index_f = 2;
					iv.rt_txt_f = mdlSulcolGlobals.typert[2];
				}
				else
				{
					iv.rt_index_f = 11;
					iv.rt_txt_f = mdlSulcolGlobals.typert[11];
				}
				break;
			}
			case 3:
				if (iv.diam <= 1.2)
				{
					iv.rt_index_f = 8;
					iv.rt_txt_f = mdlSulcolGlobals.typert[8];
				}
				else
				{
					iv.rt_index_f = 9;
					iv.rt_txt_f = mdlSulcolGlobals.typert[9];
				}
				break;
			}
			float num = (float)(iv.gew_packf / (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * 12.0);
			if (Operators.CompareString(iv.rt_txt_f, "TSB", TextCompare: false) == 0 && ((num > 8000f) & (iv.SF < 0.2)))
			{
				iv.rt_txt_f = "TSBD";
				iv.rt_index_f = 11;
			}
		}

		private static short zuw_qltxt_qlindex(ref string ql_txt)
		{
			switch (ql_txt)
			{
			case "vg":
			{
				short result = 0;
				break;
			}
			case "g":
			{
				short result = 1;
				break;
			}
			case "m":
			{
				short result = 2;
				break;
			}
			case "b":
			{
				short result = 3;
				break;
			}
			case "NONE":
			{
				short result = 4;
				break;
			}
			default:
			{
				Interaction.MsgBox(mdlSulcolGlobals.note[7]);
				short result = default(short);
				return result;
			}
			}
			short result2 = default(short);
			return result2;
		}

		private static short zuw_matpackindex_matintindex(ref string mat_packing)
		{
			mat_packing = mdlSulcolGlobals.gProject.MaterialProvider.get_PackingMaterials(mat_packing).get_Description(CMaterialProvider.eMaterialMode.DIN);
			switch (mat_packing)
			{
			case "1.0330":
			case "1.0338":
				return 6;
			case "1.4000":
			case "1.4016":
			case "1.4512":
				return 0;
			case "1.4404":
				return 2;
			case "1.4306":
			case "1.4307":
				return 18;
			case "1.4435":
				return 19;
			case "1.4439":
				return 20;
			case "1.4529":
			case "1.4539":
				return 3;
			case "1.4462":
				return 21;
			case "1.4541":
				return 14;
			case "1.4571":
				return 15;
			case "2.4360":
				return 22;
			case "2.4602":
				return 4;
			case "2.4610":
			case "2.4617":
			case "2.4819":
				return 23;
			case "3.0255":
				return 5;
			case "3.7025":
				return 17;
			case "Ceramic":
				return 16;
			case "Carbon":
				return 13;
			default:
				return 1;
			}
		}

		private static void zuw_verteiler(ref CInternalVars iv)
		{
			iv.ipf = mdlPackingCalc.packingTypes[Conversions.ToInteger(iv.packtype_f)].IpGroup;
			iv.vd_index_f = mdlPackingCalc.packingTypes[Conversions.ToInteger(iv.packtype_f)].VdIndex;
			iv.vd_txt_f = Conversions.ToString(mdlSulcolGlobals.vt_dichte[iv.vd_index_f]);
			checked
			{
				iv.vt_txt_f = DefineDistributorType((float)(iv.diam * 1000.0), (float)(1.2 * iv.Igtf), iv.dirtf, (int)Math.Round(iv.ipf), Conversions.ToInteger(iv.vd_txt_f), (float)iv.sigmatf, (float)iv.FVgtf, aMovingConditions: false);
				iv.vt_index_f = GetDistributorIndex(ref iv.vt_txt_f);
				iv.distributortype = mdlSulcolGlobals.distributorTypes[iv.vt_index_f];
				iv.n_HK_vtf = (short)DefneMaintroughsQty(iv.vd_txt_f, (float)iv.diam, (float)iv.lslf);
			}
		}

		private static string DefineDistributorType(float aDiameter, float aLoad120, bool aDirtyService, int aPackingGroup, int aDistributorDensity, float aSigmaTf, float aFFactor, bool aMovingConditions)
		{
			string text = string.Empty;
			if (aDiameter <= 150f)
			{
				text = ((aDistributorDensity > 80) ? "VRGS" : "VRZ");
			}
			else if (aDiameter <= 250f)
			{
				text = ((aDistributorDensity > 80) ? "VRG" : "VRGS");
			}
			else
			{
				switch (aPackingGroup)
				{
				case 1:
					if (!aDirtyService)
					{
						if (aLoad120 <= 0.5f)
						{
							text = ((!(aDiameter <= 800f)) ? "VEPK" : "VKRPW");
						}
						else if (aLoad120 <= 1f)
						{
							text = ((!(aDiameter <= 800f)) ? "VEPW" : "VKG2");
						}
						else if (aLoad120 <= 20f)
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 3000f)) ? "VEP" : "VKGF2") : "VKG2");
						}
						else if (aLoad120 <= 80f)
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 3000f)) ? "VEH" : "VKGF2") : "VKG2");
						}
						else if (aLoad120 <= 100f)
						{
							text = "VSI";
						}
						else
						{
							text = ((!(aDiameter <= 800f)) ? "VRGF" : "VRG");
						}
					}
					else if (aLoad120 <= 0.5f)
					{
						text = "NONE";
					}
					else if (aLoad120 <= 1f)
					{
						text = ((!(aDiameter <= 800f)) ? "VEPW" : "VKR2");
					}
					else if (aLoad120 <= 20f)
					{
						text = ((!(aDiameter <= 800f)) ? "VEP" : "VKR2");
					}
					else if (aLoad120 <= 80f)
					{
						text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEH" : "VKH") : "VKR2");
					}
					else if (aLoad120 <= 100f)
					{
						text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VSI" : "VKH") : "VKR2");
					}
					else
					{
						text = ((!(aDiameter <= 2000f)) ? "NONE" : "VSI");
					}
					break;
				case 2:
					if (aDistributorDensity <= 210)
					{
						if (!aDirtyService)
						{
							if (aLoad120 <= 0.5f)
							{
								text = ((!(aDiameter <= 800f)) ? "VEPK" : "VKRPW");
							}
							else if (aLoad120 <= 1f)
							{
								text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEPK" : "VKGF") : "VKG");
							}
							else
							{
								text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEP" : "VKGF") : "VKG");
							}
						}
						else
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEP" : "VKR2F") : "VKR2");
						}
					}
					else if (!aDirtyService)
					{
						if (aLoad120 <= 1f)
						{
							text = ((!(aDiameter <= 800f)) ? "VKRFPW" : "VKRPW");
						}
						else
						{
							text = ((!(aDiameter <= 800f)) ? "VRGF" : "VRG");
						}
					}
					else if (aLoad120 <= 1f)
					{
						text = ((!(aDiameter <= 800f)) ? "VER2PW" : "VKRPW");
					}
					else
					{
						text = ((!(aDiameter <= 800f)) ? "VER2PW" : "VRG");
					}
					break;
				case 3:
					if (!aDirtyService)
					{
						if (aLoad120 <= 0.5f)
						{
							text = "NONE";
						}
						else if (aLoad120 <= 1f)
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEPW" : "VKGF2") : "VKG2");
						}
						else if (aLoad120 <= 20f)
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEG2" : "VKGF2") : "VKG2");
						}
						else if (aLoad120 <= 80f)
						{
							text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEH" : "VKH") : "VKG2");
						}
						else if (aLoad120 <= 100f)
						{
							text = "NONE";
						}
						else
						{
							text = ((!(aDiameter <= 800f)) ? "VRGF" : "VRG");
						}
					}
					else if (aLoad120 <= 1f)
					{
						text = "NONE";
					}
					else if (aLoad120 <= 20f)
					{
						text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEP" : "VKR2F") : "VKR2");
					}
					else if (aLoad120 <= 80f)
					{
						text = ((!(aDiameter <= 800f)) ? ((!(aDiameter <= 2000f)) ? "VEH" : "VKR2F") : "VKR2");
					}
					else if (aLoad120 <= 100f)
					{
						text = ((!(aDiameter <= 800f)) ? "VES" : "VSI");
					}
					else
					{
						text = ((!(aDiameter <= 800f)) ? "VRGF" : "VRG");
					}
					break;
				}
				if (aMovingConditions)
				{
					if (aLoad120 <= 6f)
					{
						text = ((!(aDiameter <= 500f)) ? "VRGPF" : "VRGP");
					}
					else if (aLoad120 <= 100f)
					{
						text = ((!(aDiameter <= 500f)) ? "VRGF" : "VRG");
					}
				}
			}
			if (aSigmaTf > 70f)
			{
				string left = text;
				if (Operators.CompareString(left, "VEP", TextCompare: false) == 0 || Operators.CompareString(left, "VEPW", TextCompare: false) == 0)
				{
					text = (aDirtyService ? "VER2" : ((!(aLoad120 > 2f)) ? "VER2" : "VEG2"));
				}
			}
			if ((double)aFFactor > 3.5)
			{
				switch (text)
				{
				case "VKG":
				case "VKG2":
					text = "VKR2";
					break;
				case "VKGF":
				case "VKGF2":
					text = "VKR2F";
					break;
				case "VEG":
				case "VEG2":
					text = "VER2";
					break;
				case "VKRFPW":
					text = "VEPK";
					break;
				case "VKRPW":
					text = "VKPK";
					break;
				}
			}
			if (text.Length < 1)
			{
				text = "NONE";
			}
			return text;
		}

		private static int DefneMaintroughsQty(string aDistributorType, float aDiameter, float aLowerSpecLiqLoad)
		{
			float num = aLowerSpecLiqLoad / 3600f;
			float num2;
			if (Operators.CompareString(aDistributorType, "VEH", TextCompare: false) == 0 || Operators.CompareString(aDistributorType, "VKH", TextCompare: false) == 0)
			{
				num2 = 0.0021f;
			}
			else
			{
				if (Operators.CompareString(aDistributorType, "VKGF2", TextCompare: false) != 0)
				{
					switch (aDistributorType)
					{
					case "VEG2":
					case "VSI":
						break;
					case "VKGF":
					case "VKGF2":
						goto IL_0094;
					case "VER2":
					case "VER2PW":
						goto IL_00bf;
					case "VEP":
					case "VEPW":
					case "VEPK":
						goto IL_00fc;
					case "VRG":
					case "VRGF":
						goto IL_0124;
					case "VES":
						goto IL_013c;
					default:
						goto IL_0144;
					}
				}
				num2 = 0.0006f;
			}
			goto IL_014a;
			IL_0094:
			num2 = 0.0003f;
			goto IL_014a;
			IL_00bf:
			num2 = 0.0008f;
			goto IL_014a;
			IL_014a:
			float num3 = (float)((double)(aDiameter / 1000f) * 0.2 * (double)num / 2.0);
			int num4 = checked((int)Math.Round(Conversion.Int(num3 / num2) + 1f));
			if ((num4 > 1) & (num4 % 2 > 0))
			{
				num4 = checked(num4 + 1);
			}
			return num4;
			IL_0144:
			num2 = 0.00015f;
			goto IL_014a;
			IL_013c:
			num2 = 0.005f;
			goto IL_014a;
			IL_0124:
			num2 = 0.0035325f;
			goto IL_014a;
			IL_00fc:
			num2 = 0.0006f;
			goto IL_014a;
		}

		public static void init_accessory()
		{
			mdlSulcolGlobals.d_st_range[0] = 14.0;
			mdlSulcolGlobals.st_typ[0] = 10.0;
			mdlSulcolGlobals.d_st_range[1] = 17.0;
			mdlSulcolGlobals.st_typ[1] = 15.0;
			mdlSulcolGlobals.d_st_range[2] = 21.0;
			mdlSulcolGlobals.st_typ[2] = 20.0;
			mdlSulcolGlobals.d_st_range[3] = 27.0;
			mdlSulcolGlobals.st_typ[3] = 25.0;
			mdlSulcolGlobals.d_st_range[4] = 35.0;
			mdlSulcolGlobals.st_typ[4] = 32.0;
			mdlSulcolGlobals.d_st_range[5] = 41.0;
			mdlSulcolGlobals.st_typ[5] = 40.0;
			mdlSulcolGlobals.d_st_range[6] = 53.0;
			mdlSulcolGlobals.st_typ[6] = 50.0;
			mdlSulcolGlobals.d_st_range[7] = 68.0;
			mdlSulcolGlobals.st_typ[7] = 65.0;
			mdlSulcolGlobals.d_st_range[8] = 80.0;
			mdlSulcolGlobals.st_typ[8] = 80.0;
			mdlSulcolGlobals.d_st_range[9] = 104.0;
			mdlSulcolGlobals.st_typ[9] = 100.0;
			mdlSulcolGlobals.d_st_range[10] = 127.0;
			mdlSulcolGlobals.st_typ[10] = 125.0;
			mdlSulcolGlobals.d_st_range[11] = 158.0;
			mdlSulcolGlobals.st_typ[11] = 150.0;
			mdlSulcolGlobals.d_st_range[12] = 200.0;
			mdlSulcolGlobals.st_typ[12] = 200.0;
			mdlSulcolGlobals.d_st_range[13] = 250.0;
			mdlSulcolGlobals.st_typ[13] = 250.0;
			mdlSulcolGlobals.d_st_range[14] = 300.0;
			mdlSulcolGlobals.st_typ[14] = 300.0;
			mdlSulcolGlobals.d_st_range[15] = 350.0;
			mdlSulcolGlobals.st_typ[15] = 350.0;
			mdlSulcolGlobals.d_st_range[16] = 400.0;
			mdlSulcolGlobals.st_typ[16] = 400.0;
			mdlSulcolGlobals.d_st_range[17] = 450.0;
			mdlSulcolGlobals.st_typ[17] = 450.0;
			mdlSulcolGlobals.d_st_range[18] = 500.0;
			mdlSulcolGlobals.st_typ[18] = 500.0;
			mdlSulcolGlobals.d_st_range[19] = 600.0;
			mdlSulcolGlobals.st_typ[19] = 600.0;
			mdlSulcolGlobals.d_st_range[20] = 700.0;
			mdlSulcolGlobals.st_typ[20] = 700.0;
			mdlSulcolGlobals.d_st_range[21] = 800.0;
			mdlSulcolGlobals.st_typ[21] = 800.0;
			mdlSulcolGlobals.d_st_range[22] = 900.0;
			mdlSulcolGlobals.st_typ[22] = 900.0;
			mdlSulcolGlobals.d_st_range[23] = 1000.0;
			mdlSulcolGlobals.st_typ[23] = 1000.0;
			mdlSulcolGlobals.d_st_range[24] = 1200.0;
			mdlSulcolGlobals.st_typ[24] = 1200.0;
			mdlSulcolGlobals.d_st_range[25] = 1400.0;
			mdlSulcolGlobals.st_typ[25] = 1400.0;
			mdlSulcolGlobals.d_st_range[26] = 1600.0;
			mdlSulcolGlobals.st_typ[26] = 1600.0;
			mdlSulcolGlobals.d_st_range[27] = 1800.0;
			mdlSulcolGlobals.st_typ[27] = 1800.0;
			mdlSulcolGlobals.d_st_range[28] = 2000.0;
			mdlSulcolGlobals.st_typ[28] = 2000.0;
			mdlSulcolGlobals.gasfeed_type[0] = "NONE";
			mdlSulcolGlobals.gasfeed_type[1] = "GD";
			mdlSulcolGlobals.gasfeed_type[2] = "GDP";
			mdlSulcolGlobals.gasfeed_type[3] = "GDPH";
			mdlSulcolGlobals.gasfeed_type[4] = "GIV";
			mdlSulcolGlobals.liqfeed_type[0] = "NONE";
			mdlSulcolGlobals.liqfeed_type[1] = "LR";
			mdlSulcolGlobals.liqfeed_type[2] = "LV";
			mdlSulcolGlobals.liqfeed_type[3] = "LS";
			mdlSulcolGlobals.flash_type[0] = "NONE";
			mdlSulcolGlobals.flash_type[1] = "BI";
			mdlSulcolGlobals.flash_type[2] = "BO";
			mdlSulcolGlobals.flash_type[3] = "P";
			mdlSulcolGlobals.flash_type[4] = "R";
			mdlSulcolGlobals.flash_type[5] = "S";
			mdlSulcolGlobals.sk_type[0] = "I (interm.)";
			mdlSulcolGlobals.sk_type[1] = "H (high)";
			mdlSulcolGlobals.liqdroff_type[0] = "Partial";
			mdlSulcolGlobals.liqdroff_type[1] = "Total";
			mdlSulcolGlobals.liqdroff_type[2] = "NONE";
			mdlSulcolGlobals.gasdroff_type[0] = "NONE";
			mdlSulcolGlobals.gasdroff_type[1] = "Type1";
			mdlSulcolGlobals.gasdroff_type[2] = "Type2";
		}

		public static void init_collector()
		{
			mMaxCollectorDiameterNotNONE = 25000;
			mdlSulcolGlobals.smtype[0] = "SLRT";
			mdlSulcolGlobals.smtypehelp[0] = 212;
			mdlSulcolGlobals.smtype[1] = "SLMT";
			mdlSulcolGlobals.smtypehelp[1] = 212;
			mdlSulcolGlobals.smtype[2] = "SLR";
			mdlSulcolGlobals.smtypehelp[2] = 212;
			mdlSulcolGlobals.smtype[3] = "SLM";
			mdlSulcolGlobals.smtypehelp[3] = 212;
			mdlSulcolGlobals.smtype[4] = "SK";
			mdlSulcolGlobals.smtypehelp[4] = 212;
			mdlSulcolGlobals.smtype[5] = "SKT";
			mdlSulcolGlobals.smtypehelp[5] = 212;
			mdlSulcolGlobals.smtype[6] = "NONE";
			mdlSulcolGlobals.smtypehelp[6] = 212;
			mdlSulcolGlobals.smtype[7] = "SKP";
			mdlSulcolGlobals.smtypehelp[7] = 212;
			mdlSulcolGlobals.smtype[8] = "SLRTD";
			mdlSulcolGlobals.smtypehelp[8] = 212;
			mdlSulcolGlobals.smtype[9] = "SLMTD";
			mdlSulcolGlobals.smtypehelp[9] = 212;
			mdlSulcolGlobals.smmaxdiam[0] = 3000.0;
			mdlSulcolGlobals.smmindiam[0] = 250.0;
			mdlSulcolGlobals.smmaxdiam[1] = 25000.0;
			mdlSulcolGlobals.smmindiam[1] = 1200.0;
			mdlSulcolGlobals.smmaxdiam[2] = 4000.0;
			mdlSulcolGlobals.smmindiam[2] = 250.0;
			mdlSulcolGlobals.smmaxdiam[3] = 25000.0;
			mdlSulcolGlobals.smmindiam[3] = 3000.0;
			mdlSulcolGlobals.smmaxdiam[4] = 14000.0;
			mdlSulcolGlobals.smmindiam[4] = 800.0;
			mdlSulcolGlobals.smmaxdiam[5] = 25000.0;
			mdlSulcolGlobals.smmindiam[5] = 3000.0;
			mdlSulcolGlobals.smmaxdiam[6] = 50000.0;
			mdlSulcolGlobals.smmindiam[6] = 0.0;
			mdlSulcolGlobals.smmaxdiam[7] = 800.0;
			mdlSulcolGlobals.smmindiam[7] = 150.0;
			mdlSulcolGlobals.smmaxdiam[8] = 3000.0;
			mdlSulcolGlobals.smmindiam[8] = 250.0;
			mdlSulcolGlobals.smmaxdiam[9] = 10000.0;
			mdlSulcolGlobals.smmindiam[9] = 1200.0;
			mdlSulcolGlobals.d_Lam[1, 0] = 90.0;
			mdlSulcolGlobals.d_Lam[2, 0] = 130.0;
			mdlSulcolGlobals.d_Lam[3, 0] = 175.0;
			mdlSulcolGlobals.d_Lam[4, 0] = 160.0;
			mdlSulcolGlobals.d_Lam[1, 1] = 90.0;
			mdlSulcolGlobals.d_Lam[2, 1] = 130.0;
			mdlSulcolGlobals.d_Lam[3, 1] = 175.0;
			mdlSulcolGlobals.d_Lam[4, 1] = 160.0;
			mdlSulcolGlobals.d_Lam[1, 2] = 60.0;
			mdlSulcolGlobals.d_Lam[2, 2] = 120.0;
			mdlSulcolGlobals.d_Lam[3, 2] = 150.0;
			mdlSulcolGlobals.d_Lam[4, 2] = 150.0;
			mdlSulcolGlobals.d_Lam[1, 3] = 60.0;
			mdlSulcolGlobals.d_Lam[2, 3] = 120.0;
			mdlSulcolGlobals.d_Lam[3, 3] = 150.0;
			mdlSulcolGlobals.d_Lam[4, 3] = 150.0;
			mdlSulcolGlobals.d_Lam[1, 8] = 90.0;
			mdlSulcolGlobals.d_Lam[2, 8] = 130.0;
			mdlSulcolGlobals.d_Lam[3, 8] = 175.0;
			mdlSulcolGlobals.d_Lam[4, 8] = 160.0;
			mdlSulcolGlobals.d_Lam[1, 9] = 90.0;
			mdlSulcolGlobals.d_Lam[2, 9] = 130.0;
			mdlSulcolGlobals.d_Lam[3, 9] = 175.0;
			mdlSulcolGlobals.d_Lam[4, 9] = 160.0;
			mdlSulcolGlobals.dw_Lam[1, 0] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 0] = 90.0;
			mdlSulcolGlobals.dw_Lam[3, 0] = 120.0;
			mdlSulcolGlobals.dw_Lam[4, 0] = 120.0;
			mdlSulcolGlobals.dw_Lam[1, 1] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 1] = 90.0;
			mdlSulcolGlobals.dw_Lam[3, 1] = 120.0;
			mdlSulcolGlobals.dw_Lam[4, 1] = 120.0;
			mdlSulcolGlobals.dw_Lam[1, 2] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 2] = 120.0;
			mdlSulcolGlobals.dw_Lam[3, 2] = 150.0;
			mdlSulcolGlobals.dw_Lam[4, 2] = 150.0;
			mdlSulcolGlobals.dw_Lam[1, 3] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 3] = 120.0;
			mdlSulcolGlobals.dw_Lam[3, 3] = 150.0;
			mdlSulcolGlobals.dw_Lam[4, 3] = 150.0;
			mdlSulcolGlobals.dw_Lam[1, 8] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 8] = 90.0;
			mdlSulcolGlobals.dw_Lam[3, 8] = 120.0;
			mdlSulcolGlobals.dw_Lam[4, 8] = 120.0;
			mdlSulcolGlobals.dw_Lam[1, 9] = 60.0;
			mdlSulcolGlobals.dw_Lam[2, 9] = 90.0;
			mdlSulcolGlobals.dw_Lam[3, 9] = 120.0;
			mdlSulcolGlobals.dw_Lam[4, 9] = 120.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 0] = 60.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 0] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 0] = 138.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 0] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 1] = 60.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 1] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 1] = 138.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 1] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 2] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 2] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 2] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 2] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 3] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 3] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 3] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 3] = 0.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 8] = 60.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 8] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 8] = 138.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 8] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[1, 9] = 60.0;
			mdlSulcolGlobals.Kor_n_Lam[2, 9] = 108.0;
			mdlSulcolGlobals.Kor_n_Lam[3, 9] = 138.0;
			mdlSulcolGlobals.Kor_n_Lam[4, 9] = 108.0;
			mdlSulcolGlobals.b_Lam[1, 0] = 30.0;
			mdlSulcolGlobals.b_Lam[2, 0] = 43.0;
			mdlSulcolGlobals.b_Lam[3, 0] = 53.0;
			mdlSulcolGlobals.b_Lam[4, 0] = 64.0;
			mdlSulcolGlobals.b_Lam[1, 1] = 30.0;
			mdlSulcolGlobals.b_Lam[2, 1] = 43.0;
			mdlSulcolGlobals.b_Lam[3, 1] = 53.0;
			mdlSulcolGlobals.b_Lam[4, 1] = 64.0;
			mdlSulcolGlobals.b_Lam[1, 2] = 28.0;
			mdlSulcolGlobals.b_Lam[2, 2] = 54.0;
			mdlSulcolGlobals.b_Lam[3, 2] = 64.0;
			mdlSulcolGlobals.b_Lam[4, 2] = 84.0;
			mdlSulcolGlobals.b_Lam[1, 3] = 28.0;
			mdlSulcolGlobals.b_Lam[2, 3] = 54.0;
			mdlSulcolGlobals.b_Lam[3, 3] = 64.0;
			mdlSulcolGlobals.b_Lam[4, 3] = 84.0;
			mdlSulcolGlobals.b_Lam[1, 8] = 30.0;
			mdlSulcolGlobals.b_Lam[2, 8] = 43.0;
			mdlSulcolGlobals.b_Lam[3, 8] = 53.0;
			mdlSulcolGlobals.b_Lam[4, 8] = 64.0;
			mdlSulcolGlobals.b_Lam[1, 9] = 30.0;
			mdlSulcolGlobals.b_Lam[2, 9] = 43.0;
			mdlSulcolGlobals.b_Lam[3, 9] = 53.0;
			mdlSulcolGlobals.b_Lam[4, 9] = 64.0;
			mdlSulcolGlobals.h_Lam[1, 0] = 50.0;
			mdlSulcolGlobals.hg_Lam[1, 0] = 110.0;
			mdlSulcolGlobals.h_Lam[2, 0] = 80.0;
			mdlSulcolGlobals.hg_Lam[2, 0] = 150.0;
			mdlSulcolGlobals.h_Lam[3, 0] = 80.0;
			mdlSulcolGlobals.hg_Lam[3, 0] = 170.0;
			mdlSulcolGlobals.h_Lam[4, 0] = 100.0;
			mdlSulcolGlobals.hg_Lam[4, 0] = 170.0;
			mdlSulcolGlobals.h_Lam[1, 1] = 50.0;
			mdlSulcolGlobals.hg_Lam[1, 1] = 110.0;
			mdlSulcolGlobals.h_Lam[2, 1] = 80.0;
			mdlSulcolGlobals.hg_Lam[2, 1] = 150.0;
			mdlSulcolGlobals.h_Lam[3, 1] = 80.0;
			mdlSulcolGlobals.hg_Lam[3, 1] = 170.0;
			mdlSulcolGlobals.h_Lam[4, 1] = 100.0;
			mdlSulcolGlobals.hg_Lam[4, 1] = 170.0;
			mdlSulcolGlobals.h_Lam[1, 2] = 67.0;
			mdlSulcolGlobals.hg_Lam[1, 2] = 140.0;
			mdlSulcolGlobals.h_Lam[2, 2] = 70.0;
			mdlSulcolGlobals.hg_Lam[2, 2] = 210.0;
			mdlSulcolGlobals.h_Lam[3, 2] = 100.0;
			mdlSulcolGlobals.hg_Lam[3, 2] = 280.0;
			mdlSulcolGlobals.h_Lam[4, 2] = 225.0;
			mdlSulcolGlobals.hg_Lam[4, 2] = 405.0;
			mdlSulcolGlobals.h_Lam[1, 3] = 67.0;
			mdlSulcolGlobals.hg_Lam[1, 3] = 140.0;
			mdlSulcolGlobals.h_Lam[2, 3] = 70.0;
			mdlSulcolGlobals.hg_Lam[2, 3] = 210.0;
			mdlSulcolGlobals.h_Lam[3, 3] = 100.0;
			mdlSulcolGlobals.hg_Lam[3, 3] = 280.0;
			mdlSulcolGlobals.h_Lam[4, 3] = 225.0;
			mdlSulcolGlobals.hg_Lam[4, 3] = 405.0;
			mdlSulcolGlobals.h_Lam[1, 8] = 50.0;
			mdlSulcolGlobals.hg_Lam[1, 8] = 110.0;
			mdlSulcolGlobals.h_Lam[2, 8] = 80.0;
			mdlSulcolGlobals.hg_Lam[2, 8] = 150.0;
			mdlSulcolGlobals.h_Lam[3, 8] = 80.0;
			mdlSulcolGlobals.hg_Lam[3, 8] = 170.0;
			mdlSulcolGlobals.h_Lam[4, 8] = 100.0;
			mdlSulcolGlobals.hg_Lam[4, 8] = 170.0;
			mdlSulcolGlobals.h_Lam[1, 9] = 50.0;
			mdlSulcolGlobals.hg_Lam[1, 9] = 110.0;
			mdlSulcolGlobals.h_Lam[2, 9] = 80.0;
			mdlSulcolGlobals.hg_Lam[2, 9] = 150.0;
			mdlSulcolGlobals.h_Lam[3, 9] = 80.0;
			mdlSulcolGlobals.hg_Lam[3, 9] = 170.0;
			mdlSulcolGlobals.h_Lam[4, 9] = 100.0;
			mdlSulcolGlobals.hg_Lam[4, 9] = 170.0;
			mdlSulcolGlobals.Al_Lam[1, 0] = 195.0;
			mdlSulcolGlobals.Al_Lam[2, 0] = 282.0;
			mdlSulcolGlobals.Al_Lam[3, 0] = 321.0;
			mdlSulcolGlobals.Al_Lam[4, 0] = 346.0;
			mdlSulcolGlobals.Al_Lam[1, 1] = 195.0;
			mdlSulcolGlobals.Al_Lam[2, 1] = 282.0;
			mdlSulcolGlobals.Al_Lam[3, 1] = 321.0;
			mdlSulcolGlobals.Al_Lam[4, 1] = 346.0;
			mdlSulcolGlobals.Al_Lam[1, 2] = 262.0;
			mdlSulcolGlobals.Al_Lam[2, 2] = 369.0;
			mdlSulcolGlobals.Al_Lam[3, 2] = 484.0;
			mdlSulcolGlobals.Al_Lam[4, 2] = 734.0;
			mdlSulcolGlobals.Al_Lam[1, 3] = 346.0;
			mdlSulcolGlobals.Al_Lam[2, 3] = 262.0;
			mdlSulcolGlobals.Al_Lam[3, 3] = 369.0;
			mdlSulcolGlobals.Al_Lam[4, 3] = 484.0;
			mdlSulcolGlobals.Al_Lam[1, 8] = 195.0;
			mdlSulcolGlobals.Al_Lam[2, 8] = 282.0;
			mdlSulcolGlobals.Al_Lam[3, 8] = 321.0;
			mdlSulcolGlobals.Al_Lam[4, 8] = 346.0;
			mdlSulcolGlobals.Al_Lam[1, 9] = 195.0;
			mdlSulcolGlobals.Al_Lam[2, 9] = 282.0;
			mdlSulcolGlobals.Al_Lam[3, 9] = 321.0;
			mdlSulcolGlobals.Al_Lam[4, 9] = 346.0;
			mdlSulcolGlobals.s_Mat_Lam[0] = 1.5;
			mdlSulcolGlobals.s_Mat_Lam[1] = 1.5;
			mdlSulcolGlobals.s_Mat_Lam[2] = 1.5;
			mdlSulcolGlobals.s_Mat_Lam[3] = 2.0;
			mdlSulcolGlobals.s_Mat_Lam[4] = 2.0;
		}

		public static void init_distributor()
		{
			mdlSulcolGlobals.distributorTypes = new Dictionary<int, DistributorTypeData>();
			mMaxDistributorDiameterNotNONE = 25000;
			SetDistributorData(0, "VEP", 211, 25000.0, 800.0, 4.5, 3, new double[4] { 30.0, 40.0, 60.0, 80.0 }, 25.0, 0.16, 25.0, "P-System");
			SetDistributorData(1, "VEPW", 211, 25000.0, 800.0, 4.5, 3, new double[4] { 30.0, 40.0, 60.0, 80.0 }, 25.0, 0.16, 25.0, "P-System");
			SetDistributorData(2, "VKP", 211, 0.0, 0.0, 4.5, 0, new double[4] { 30.0, 0.0, 0.0, 0.0 }, 0.0, 0.16, 25.0, "P-System");
			SetDistributorData(3, "VKPW", 211, 0.0, 0.0, 4.5, 0, new double[4] { 30.0, 0.0, 0.0, 0.0 }, 0.0, 0.16, 25.0, "P-System");
			SetDistributorData(4, "VKGF", 211, 6000.0, 800.0, 3.5, 2, new double[4] { 30.0, 40.0, 60.0, 0.0 }, 0.0, 0.1, 0.0, "G-System");
			SetDistributorData(5, "VKG", 211, 1500.0, 250.0, 3.5, 1, new double[4] { 30.0, 40.0, 0.0, 0.0 }, 0.0, 0.1, 0.0, "G-System");
			SetDistributorData(6, "VKRF", 211, 6000.0, 800.0, 5.0, 2, new double[4] { 10.0, 20.0, 40.0, 0.0 }, 0.0, 0.1, 25.0, "R-System");
			SetDistributorData(7, "VKR", 211, 1200.0, 250.0, 5.0, 1, new double[4] { 10.0, 20.0, 0.0, 0.0 }, 0.0, 0.1, 25.0, "R-System");
			SetDistributorData(8, "VEL", 211, 12000.0, 800.0, 5.0, 3, new double[4] { 30.0, 40.0, 60.0, 3.0 }, 25.0, 0.16, 25.0, "R2-System");
			SetDistributorData(9, "VRG", 211, 800.0, 250.0, 3.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "T-System");
			SetDistributorData(10, "VRGF", 211, 3000.0, 800.0, 3.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "T-System");
			SetDistributorData(11, "VRZ", 211, 250.0, 0.005, 3.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "T-System");
			SetDistributorData(12, "VRGS", 211, 250.0, 80.0, 3.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "T-System");
			SetDistributorData(13, "VSL", 211, 12000.0, 200.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "VS-System");
			SetDistributorData(14, "VSI", 211, 12000.0, 140.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "VS-System");
			SetDistributorData(15, "VSH", 211, 12000.0, 800.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "VS-System");
			SetDistributorData(16, "VRD", 211, 14000.0, 800.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "Spray");
			SetDistributorData(17, "NONE", 211, 50000.0, 0.0, 5.0, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "NONE");
			SetDistributorData(18, "VKRFPW", 211, 5000.0, 500.0, 3.3, 1, new double[4] { 30.0, 40.0, 0.0, 0.0 }, 0.0, 0.16, 25.0, "R-System");
			SetDistributorData(19, "VKRPW", 211, 800.0, 300.0, 3.3, 0, new double[4] { 30.0, 0.0, 0.0, 0.0 }, 0.0, 0.16, 25.0, "R-System");
			SetDistributorData(20, "VEG", 211, 12000.0, 500.0, 3.5, 2, new double[4] { 30.0, 40.0, 60.0, 0.0 }, 25.0, 0.1, 0.0, "G-System");
			SetDistributorData(21, "VST", 211, 2000.0, 250.0, 2.5, 2, new double[4] { 30.0, 40.0, 60.0, 0.0 }, 0.0, 0.0, 0.0, "VS-System");
			SetDistributorData(22, "VKG2", 211, 1500.0, 250.0, 2.5, 0, new double[4] { 120.0, 0.0, 0.0, 0.0 }, 0.0, 0.2, 0.0, "G2-System");
			SetDistributorData(23, "VKGF2", 211, 6000.0, 800.0, 2.5, 0, new double[4] { 120.0, 0.0, 0.0, 0.0 }, 0.0, 0.2, 0.0, "G2-System");
			SetDistributorData(24, "VKH", 211, 12000.0, 800.0, 3.5, 1, new double[4] { 60.0, 80.0, 0.0, 0.0 }, 0.0, 0.2, 60.0, "P-System");
			SetDistributorData(25, "MTS", 211, 8000.0, 800.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 25.0, "M-System");
			SetDistributorData(26, "VKRFM", 211, 6000.0, 250.0, 4.5, 2, new double[4] { 10.0, 20.0, 40.0, 0.0 }, 0.0, 0.1, 25.0, "R-System");
			SetDistributorData(27, "VKRM", 211, 1200.0, 250.0, 4.5, 1, new double[4] { 10.0, 20.0, 0.0, 0.0 }, 0.0, 0.1, 25.0, "R-System");
			SetDistributorData(28, "VES", 211, 12000.0, 800.0, 2.5, 0, new double[4] { 100.0, 0.0, 0.0, 0.0 }, 0.0, 0.2, 0.0, "S-System");
			SetDistributorData(29, "VKR2", 211, 800.0, 250.0, 5.0, 1, new double[4] { 40.0, 60.0, 0.0, 0.0 }, 0.0, 0.13, 25.0, "R2-System");
			SetDistributorData(30, "VKR2F", 211, 5000.0, 800.0, 5.0, 1, new double[4] { 40.0, 60.0, 0.0, 0.0 }, 0.0, 0.13, 25.0, "R2-System");
			SetDistributorData(31, "VKR2FM", 211, 5000.0, 800.0, 5.0, 1, new double[4] { 40.0, 60.0, 0.0, 0.0 }, 0.0, 0.13, 25.0, "R2-System");
			SetDistributorData(32, "VKR2M", 211, 800.0, 250.0, 5.0, 1, new double[4] { 40.0, 60.0, 0.0, 0.0 }, 0.0, 0.13, 25.0, "R2-System");
			SetDistributorData(33, "VER2", 211, 12000.0, 800.0, 5.0, 1, new double[4] { 40.0, 60.0, 0.0, 0.0 }, 25.0, 0.13, 0.0, "R-System");
			SetDistributorData(34, "VEG2", 211, 12000.0, 800.0, 2.5, 0, new double[4] { 110.0, 0.0, 0.0, 0.0 }, 0.0, 0.18, 0.0, "G2-System");
			SetDistributorData(35, "VSIR", 211, 8000.0, 140.0, 2.5, 0, new double[4] { 0.0, 0.0, 0.0, 0.0 }, 0.0, 0.0, 0.0, "VS-System");
			SetDistributorData(36, "VEH", 211, 25000.0, 800.0, 4.5, 2, new double[4] { 60.0, 80.0, 100.0, 0.0 }, 0.0, 0.2, 60.0, "P-System");
			SetDistributorData(38, "VEPK", 211, 25000.0, 800.0, 4.5, 2, new double[4] { 30.0, 40.0, 60.0, 0.0 }, 25.0, 0.2, 25.0, "P-System");
			SetDistributorData(39, "VKPK", 211, 800.0, 100.0, 4.5, 2, new double[4] { 30.0, 40.0, 60.0, 0.0 }, 25.0, 0.2, 25.0, "P-System");
			SetDistributorQualityData(0, "vg", 30.0, 47.0, 160.0, 27.87);
			SetDistributorQualityData(1, "g", 25.0, 40.0, 210.0, 34.05);
			SetDistributorQualityData(2, "m", 20.0, 33.0, 330.0, 43.74);
			SetDistributorQualityData(3, "b", 12.0, 27.0, 0.0, 61.06);
			SetDistributorQualityData(4, "NONE", 0.0, 0.0, 0.0, 0.0);
			mdlSulcolGlobals.vt_dichte[0] = 330.0;
			mdlSulcolGlobals.vt_dichte[1] = 200.0;
			mdlSulcolGlobals.vt_dichte[2] = 160.0;
			mdlSulcolGlobals.vt_dichte[3] = 100.0;
			mdlSulcolGlobals.vt_dichte[4] = 80.0;
			mdlSulcolGlobals.vt_dichte[5] = 40.0;
			mdlSulcolGlobals.vt_dichte[6] = 0.0;
			mdlSulcolGlobals.vt_dichte[7] = 270.0;
			mdlSulcolGlobals.vt_dichte_us[0] = 30.66;
			mdlSulcolGlobals.vt_dichte_us[1] = 18.58;
			mdlSulcolGlobals.vt_dichte_us[2] = 14.86;
			mdlSulcolGlobals.vt_dichte_us[3] = 9.29;
			mdlSulcolGlobals.vt_dichte_us[4] = 7.43;
			mdlSulcolGlobals.vt_dichte_us[5] = 3.72;
			mdlSulcolGlobals.vt_dichte_us[6] = 0.0;
		}

		private static void SetDistributorData(int aIndex, string aName, short aHelpcontextId, double aMaxDiameter, double aMinDiameter, double aMaxFFactor, int aMaxBreitenAArmkanalIndex, double[] aBreitenArmKanal, double aHoeheHauptkanal, double aDistanceArmkanal, double aHoehe, string aFamily)
		{
			DistributorTypeData value = new DistributorTypeData(aIndex, aName, aHelpcontextId, aMaxDiameter, aMinDiameter, aMaxFFactor, aMaxBreitenAArmkanalIndex, aBreitenArmKanal, aHoeheHauptkanal, aDistanceArmkanal, aHoehe, aFamily);
			mdlSulcolGlobals.distributorTypes.Add(aIndex, value);
		}

		private static void SetDistributorQualityData(int aIndex, string aAbbrevation, double aHeightMinArmKanal, double aHeightMinHk, double aHeighArmKanal, double aAo)
		{
			mdlSulcolGlobals.vt_quality[aIndex] = aAbbrevation;
			mdlSulcolGlobals.hmin_AK[aIndex] = aHeightMinArmKanal;
			mdlSulcolGlobals.hmin_HK[aIndex] = aHeightMinHk;
			mdlSulcolGlobals.h_AK[aIndex] = aHeighArmKanal;
			mdlSulcolGlobals.ao[aIndex] = aAo;
		}

		public static void init_support()
		{
			mdlSulcolGlobals.typert[0] = "TEB";
			mdlSulcolGlobals.typert[1] = "TSB";
			mdlSulcolGlobals.typert[2] = "TE";
			mdlSulcolGlobals.typert[3] = "TS";
			mdlSulcolGlobals.typert[4] = "NONE";
			mdlSulcolGlobals.typert[5] = "TGK";
			mdlSulcolGlobals.typert[6] = "TSK";
			mdlSulcolGlobals.typert[7] = "TEG";
			mdlSulcolGlobals.typert[8] = "EMS";
			mdlSulcolGlobals.typert[9] = "GIS";
			mdlSulcolGlobals.typert[10] = "TEC";
			mdlSulcolGlobals.typert[11] = "TSBD";
			mdlSulcolGlobals.rtmaxdiam[0] = 800.0;
			mdlSulcolGlobals.rtmindiam[0] = 250.0;
			mdlSulcolGlobals.rtmaxdiam[1] = 25000.0;
			mdlSulcolGlobals.rtmindiam[1] = 800.0;
			mdlSulcolGlobals.rtmaxdiam[2] = 2000.0;
			mdlSulcolGlobals.rtmindiam[2] = 100.0;
			mdlSulcolGlobals.rtmaxdiam[3] = 12000.0;
			mdlSulcolGlobals.rtmindiam[3] = 800.0;
			mdlSulcolGlobals.rtmaxdiam[4] = 50000.0;
			mdlSulcolGlobals.rtmindiam[4] = 0.0;
			mdlSulcolGlobals.rtmaxdiam[5] = 3000.0;
			mdlSulcolGlobals.rtmindiam[5] = 250.0;
			mdlSulcolGlobals.rtmaxdiam[6] = 6000.0;
			mdlSulcolGlobals.rtmindiam[6] = 600.0;
			mdlSulcolGlobals.rtmaxdiam[7] = 2000.0;
			mdlSulcolGlobals.rtmindiam[7] = 250.0;
			mdlSulcolGlobals.rtmaxdiam[8] = 1200.0;
			mdlSulcolGlobals.rtmindiam[8] = 0.0;
			mdlSulcolGlobals.rtmaxdiam[9] = 12000.0;
			mdlSulcolGlobals.rtmindiam[9] = 1200.0;
			mdlSulcolGlobals.rtmaxdiam[10] = 0.0;
			mdlSulcolGlobals.rtmindiam[10] = 0.0;
			mdlSulcolGlobals.rtmaxdiam[11] = 12000.0;
			mdlSulcolGlobals.rtmindiam[11] = 250.0;
			mMaxSupportDiameterNotNONE = 25000;
			mdlSulcolGlobals.rt_hg_S[0, 0] = 40.0;
			mdlSulcolGlobals.rt_hg_S[0, 1] = 70.0;
			mdlSulcolGlobals.rt_hg_S[1, 0] = 70.0;
			mdlSulcolGlobals.rt_hg_S[1, 1] = 150.0;
			mdlSulcolGlobals.rt_hg_S[1, 2] = 185.0;
			mdlSulcolGlobals.rt_hg_S[1, 3] = 250.0;
			mdlSulcolGlobals.rt_hg_S[2, 0] = 40.0;
			mdlSulcolGlobals.rt_hg_S[2, 1] = 60.0;
			mdlSulcolGlobals.rt_hg_S[3, 0] = 40.0;
			mdlSulcolGlobals.rt_hg_S[3, 1] = 60.0;
			mdlSulcolGlobals.rt_hg_S[3, 2] = 80.0;
			mdlSulcolGlobals.rt_hg_S[11, 0] = 70.0;
			mdlSulcolGlobals.rt_hg_S[11, 1] = 150.0;
			mdlSulcolGlobals.rt_hg_S[11, 2] = 185.0;
			mdlSulcolGlobals.rt_hg_S[11, 3] = 250.0;
			mdlSulcolGlobals.rt_b_S[0, 0] = 2.0;
			mdlSulcolGlobals.rt_b_S[0, 1] = 2.0;
			mdlSulcolGlobals.rt_b_S[1, 0] = 2.0;
			mdlSulcolGlobals.rt_b_S[1, 1] = 2.0;
			mdlSulcolGlobals.rt_b_S[1, 2] = 2.0;
			mdlSulcolGlobals.rt_b_S[1, 3] = 2.0;
			mdlSulcolGlobals.rt_b_S[2, 0] = 8.0;
			mdlSulcolGlobals.rt_b_S[2, 1] = 10.0;
			mdlSulcolGlobals.rt_b_S[3, 0] = 10.0;
			mdlSulcolGlobals.rt_b_S[3, 1] = 10.0;
			mdlSulcolGlobals.rt_b_S[3, 2] = 12.0;
			mdlSulcolGlobals.rt_b_S[11, 0] = 2.0;
			mdlSulcolGlobals.rt_b_S[11, 1] = 2.0;
			mdlSulcolGlobals.rt_b_S[11, 2] = 2.0;
			mdlSulcolGlobals.rt_b_S[11, 3] = 2.0;
			mdlSulcolGlobals.a_Rost[0] = 0.22;
			mdlSulcolGlobals.a_Rost[1] = 0.22;
			mdlSulcolGlobals.a_Rost[2] = 0.5;
			mdlSulcolGlobals.a_Rost[3] = 0.5;
			mdlSulcolGlobals.a_Rost[11] = 0.22;
			mdlSulcolGlobals.rt_J_S[0, 0] = 10666.67;
			mdlSulcolGlobals.rt_J_Si[0] = 1.0;
			mdlSulcolGlobals.rt_J_S[0, 1] = 57166.67;
			mdlSulcolGlobals.rt_J_S[1, 0] = 70000.0;
			mdlSulcolGlobals.rt_J_Si[1] = 3.0;
			mdlSulcolGlobals.rt_J_S[1, 1] = 900000.0;
			mdlSulcolGlobals.rt_J_S[1, 2] = 1800000.0;
			mdlSulcolGlobals.rt_J_S[1, 3] = 4600000.0;
			mdlSulcolGlobals.rt_J_S[1, 4] = 70000.0;
			mdlSulcolGlobals.rt_J_S[1, 5] = 1600000.0;
			mdlSulcolGlobals.rt_J_S[1, 6] = 3200000.0;
			mdlSulcolGlobals.rt_J_S[1, 7] = 7200000.0;
			mdlSulcolGlobals.rt_J_S[2, 0] = 42666.67;
			mdlSulcolGlobals.rt_J_Si[2] = 1.0;
			mdlSulcolGlobals.rt_J_S[2, 1] = 180000.0;
			mdlSulcolGlobals.rt_J_S[3, 0] = 53333.33;
			mdlSulcolGlobals.rt_J_Si[3] = 2.0;
			mdlSulcolGlobals.rt_J_S[3, 1] = 180000.0;
			mdlSulcolGlobals.rt_J_S[3, 2] = 512000.0;
			mdlSulcolGlobals.rt_J_S[11, 0] = 70000.0;
			mdlSulcolGlobals.rt_J_Si[11] = 3.0;
			mdlSulcolGlobals.rt_J_S[11, 1] = 900000.0;
			mdlSulcolGlobals.rt_J_S[11, 2] = 1800000.0;
			mdlSulcolGlobals.rt_J_S[11, 3] = 4600000.0;
			mdlSulcolGlobals.rt_J_S[11, 4] = 70000.0;
			mdlSulcolGlobals.rt_J_S[11, 5] = 1600000.0;
			mdlSulcolGlobals.rt_J_S[11, 6] = 3200000.0;
			mdlSulcolGlobals.rt_J_S[11, 7] = 7200000.0;
			mdlSulcolGlobals.rt_J_Ti[0] = 5.0;
			mdlSulcolGlobals.rt_J_T[0, 0] = 11400000.0;
			mdlSulcolGlobals.rt_ht_T[0, 0] = 120.0;
			mdlSulcolGlobals.rt_b_T[0, 0] = 106.0;
			mdlSulcolGlobals.rt_s_T[0, 0] = 12.0;
			mdlSulcolGlobals.rt_J_T[0, 1] = 51000000.0;
			mdlSulcolGlobals.rt_ht_T[0, 1] = 180.0;
			mdlSulcolGlobals.rt_b_T[0, 1] = 166.0;
			mdlSulcolGlobals.rt_s_T[0, 1] = 14.0;
			mdlSulcolGlobals.rt_J_T[0, 2] = 106400000.0;
			mdlSulcolGlobals.rt_ht_T[0, 2] = 220.0;
			mdlSulcolGlobals.rt_b_T[0, 2] = 206.0;
			mdlSulcolGlobals.rt_s_T[0, 2] = 15.0;
			mdlSulcolGlobals.rt_J_T[0, 3] = 146000000.0;
			mdlSulcolGlobals.rt_ht_T[0, 3] = 240.0;
			mdlSulcolGlobals.rt_b_T[0, 3] = 226.0;
			mdlSulcolGlobals.rt_s_T[0, 3] = 15.5;
			mdlSulcolGlobals.rt_J_T[0, 4] = 242900000.0;
			mdlSulcolGlobals.rt_ht_T[0, 4] = 270.0;
			mdlSulcolGlobals.rt_b_T[0, 4] = 248.0;
			mdlSulcolGlobals.rt_s_T[0, 4] = 18.0;
			mdlSulcolGlobals.rt_J_T[0, 5] = 395500000.0;
			mdlSulcolGlobals.rt_ht_T[0, 5] = 310.0;
			mdlSulcolGlobals.rt_b_T[0, 5] = 288.0;
			mdlSulcolGlobals.rt_s_T[0, 5] = 18.5;
			mdlSulcolGlobals.rt_J_T[0, 6] = 431900000.0;
			mdlSulcolGlobals.rt_ht_T[0, 6] = 360.0;
			mdlSulcolGlobals.rt_b_T[0, 6] = 300.0;
			mdlSulcolGlobals.rt_s_T[0, 6] = 12.5;
			mdlSulcolGlobals.rt_J_T[0, 7] = 798900000.0;
			mdlSulcolGlobals.rt_ht_T[0, 7] = 450.0;
			mdlSulcolGlobals.rt_b_T[0, 7] = 300.0;
			mdlSulcolGlobals.rt_s_T[0, 7] = 14.0;
			mdlSulcolGlobals.rt_J_T[0, 8] = 1710000000.0;
			mdlSulcolGlobals.rt_ht_T[0, 8] = 600.0;
			mdlSulcolGlobals.rt_b_T[0, 8] = 300.0;
			mdlSulcolGlobals.rt_s_T[0, 8] = 15.5;
			mdlSulcolGlobals.rt_J_T[0, 9] = 2106000000.0;
			mdlSulcolGlobals.rt_ht_T[0, 9] = 650.0;
			mdlSulcolGlobals.rt_b_T[0, 9] = 300.0;
			mdlSulcolGlobals.rt_s_T[0, 9] = 16.0;
			mdlSulcolGlobals.rt_J_T[0, 10] = 2569000000.0;
			mdlSulcolGlobals.rt_ht_T[0, 10] = 700.0;
			mdlSulcolGlobals.rt_b_T[0, 10] = 300.0;
			mdlSulcolGlobals.rt_s_T[0, 10] = 17.0;
			mdlSulcolGlobals.rt_m_T[0, 0] = 41.8;
			mdlSulcolGlobals.rt_m_T[0, 1] = 76.2;
			mdlSulcolGlobals.rt_m_T[0, 2] = 103.0;
			mdlSulcolGlobals.rt_m_T[0, 3] = 117.0;
			mdlSulcolGlobals.rt_m_T[0, 4] = 157.0;
			mdlSulcolGlobals.rt_m_T[0, 5] = 189.0;
			mdlSulcolGlobals.rt_m_T[0, 6] = 142.0;
			mdlSulcolGlobals.rt_m_T[0, 7] = 171.0;
			mdlSulcolGlobals.rt_m_T[0, 8] = 212.0;
			mdlSulcolGlobals.rt_m_T[0, 9] = 225.0;
			mdlSulcolGlobals.rt_m_T[0, 10] = 241.0;
			mdlSulcolGlobals.rt_J_Ti[1] = 8.0;
			mdlSulcolGlobals.rt_J_T[1, 0] = 8852472.0;
			mdlSulcolGlobals.rt_ht_T[1, 0] = 150.0;
			mdlSulcolGlobals.rt_b_T[1, 0] = 100.0;
			mdlSulcolGlobals.rt_s_T[1, 0] = 6.0;
			mdlSulcolGlobals.rt_J_T[1, 1] = 51251447.0;
			mdlSulcolGlobals.rt_ht_T[1, 1] = 225.0;
			mdlSulcolGlobals.rt_b_T[1, 1] = 150.0;
			mdlSulcolGlobals.rt_s_T[1, 1] = 6.0;
			mdlSulcolGlobals.rt_J_T[1, 2] = 98770005.3;
			mdlSulcolGlobals.rt_ht_T[1, 2] = 300.0;
			mdlSulcolGlobals.rt_b_T[1, 2] = 200.0;
			mdlSulcolGlobals.rt_s_T[1, 2] = 8.0;
			mdlSulcolGlobals.rt_J_T[1, 3] = 120720000.0;
			mdlSulcolGlobals.rt_ht_T[1, 3] = 300.0;
			mdlSulcolGlobals.rt_b_T[1, 3] = 200.0;
			mdlSulcolGlobals.rt_s_T[1, 3] = 10.0;
			mdlSulcolGlobals.rt_J_T[1, 4] = 291200000.0;
			mdlSulcolGlobals.rt_ht_T[1, 4] = 400.0;
			mdlSulcolGlobals.rt_b_T[1, 4] = 270.0;
			mdlSulcolGlobals.rt_s_T[1, 4] = 10.0;
			mdlSulcolGlobals.rt_J_T[1, 5] = 554500000.0;
			mdlSulcolGlobals.rt_ht_T[1, 5] = 500.0;
			mdlSulcolGlobals.rt_b_T[1, 5] = 330.0;
			mdlSulcolGlobals.rt_s_T[1, 5] = 10.0;
			mdlSulcolGlobals.rt_J_T[1, 6] = 1572000000.0;
			mdlSulcolGlobals.rt_ht_T[1, 6] = 700.0;
			mdlSulcolGlobals.rt_b_T[1, 6] = 470.0;
			mdlSulcolGlobals.rt_s_T[1, 6] = 10.0;
			mdlSulcolGlobals.rt_J_T[1, 7] = 2893000000.0;
			mdlSulcolGlobals.rt_ht_T[1, 7] = 850.0;
			mdlSulcolGlobals.rt_b_T[1, 7] = 580.0;
			mdlSulcolGlobals.rt_s_T[1, 7] = 10.0;
			mdlSulcolGlobals.rt_J_T[1, 8] = 7000000000.0;
			mdlSulcolGlobals.rt_ht_T[1, 8] = 1400.0;
			mdlSulcolGlobals.rt_b_T[1, 8] = 300.0;
			mdlSulcolGlobals.rt_s_T[1, 8] = 10.0;
			mdlSulcolGlobals.rt_m_T[1, 0] = 22.3;
			mdlSulcolGlobals.rt_m_T[1, 1] = 34.0;
			mdlSulcolGlobals.rt_m_T[1, 2] = 60.4;
			mdlSulcolGlobals.rt_m_T[1, 3] = 74.9;
			mdlSulcolGlobals.rt_m_T[1, 4] = 101.4;
			mdlSulcolGlobals.rt_m_T[1, 5] = 126.4;
			mdlSulcolGlobals.rt_m_T[1, 6] = 179.4;
			mdlSulcolGlobals.rt_m_T[1, 7] = 220.0;
			mdlSulcolGlobals.rt_m_T[1, 8] = 291.0;
			mdlSulcolGlobals.vsdesign[0] = "C (chimney cap)";
			mdlSulcolGlobals.vsdesign[1] = "F (flat cover)";
			mdlSulcolGlobals.vsdesign[2] = "N (no cover)";
			mdlSulcolGlobals.vsdesign[3] = "L (lateral holes)";
			mdlSulcolGlobals.vsdesign[4] = "NONE";
		}

		public static void sammler(ref CInternalVars iv, ref InternalBase aInternal)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						iv.dp_smf = 0.0;
						goto IL_0012;
					case 235:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0012;
								case 3:
									goto IL_0024;
								case 4:
									goto IL_0032;
								case 5:
									goto IL_0044;
								case 6:
									goto IL_004c;
								case 7:
									goto IL_0054;
								case 8:
									goto IL_005c;
								case 9:
									goto IL_0064;
								case 10:
									goto end_IL_0000_2;
								case 12:
									num = 12;
									modErrorHandling.ErrorHandler("Internal.Sammler");
									goto case 13;
								case 13:
									num = 13;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 11:
								case 14:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0064:
						num = 9;
						sammler_FalseDC(ref iv);
						break;
						IL_0012:
						num = 2;
						iv.rt_anztr_f = 0.0;
						goto IL_0024;
						IL_0024:
						num = 3;
						iv.rt_bmtype_f = "";
						goto IL_0032;
						IL_0032:
						num = 4;
						iv.beam_hgtf = 0.0;
						goto IL_0044;
						IL_0044:
						num = 5;
						sammler_NONE(ref iv);
						goto IL_004c;
						IL_004c:
						num = 6;
						sammler_SL(ref iv);
						goto IL_0054;
						IL_0054:
						num = 7;
						sammler_SK(ref iv);
						goto IL_005c;
						IL_005c:
						num = 8;
						sammler_SG(ref iv);
						goto IL_0064;
						end_IL_0000_2:
						break;
					}
					num = 10;
					sammler_DC(ref iv);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 235;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static void sammler_NONE(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "NONE", TextCompare: false) == 0)
			{
				iv.heightsmf = 0.0;
				iv.weightsmF = 0.0;
				iv.cost_total_smf = 0.0;
				iv.holdup_smf = 0.0;
				iv.dp_smf = 0.0;
			}
		}

		private static void sammler_SG(ref CInternalVars iv)
		{
			if (Operators.CompareString(Strings.Left(iv.sm_txt_f, 2), "SG", TextCompare: false) == 0)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.heightsmf = iv.GetSection().TrayGeometryData.TraySpacing.SI * 2.0;
				}
				else
				{
					iv.heightsmf = 0.0;
				}
				iv.weightsmF = 0.0;
				iv.cost_total_smf = 0.0;
				iv.holdup_smf = 0.0;
				iv.dp_smf = 0.0;
			}
		}

		private static void sammler_DC(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "DC", TextCompare: false) == 0)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.heightsmf = iv.GetSection().TrayGeometryData.TraySpacing.SI;
				}
				else
				{
					iv.heightsmf = 0.0;
				}
				iv.weightsmF = 0.0;
				iv.cost_total_smf = 0.0;
				iv.holdup_smf = 0.0;
				iv.dp_smf = 0.0;
			}
		}

		private static void sammler_FalseDC(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "False DC", TextCompare: false) == 0)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.heightsmf = iv.GetSection().TrayGeometryData.TraySpacing.SI * 2.0;
				}
				else
				{
					iv.heightsmf = 0.0;
				}
				iv.weightsmF = 0.0;
				iv.cost_total_smf = 0.0;
				iv.holdup_smf = 0.0;
				iv.dp_smf = 0.0;
			}
		}

		private static bool ValidateStreamsInput(ref CInternalVars iv, CSection aSection)
		{
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(5)];
			CFeedLiquid cFeedLiquid = (CFeedLiquid)internalBase;
			InternalBase internalBase2 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(7)];
			CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)internalBase2;
			InternalBase internalBase3 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(4)];
			CFeedGas cFeedGas = (CFeedGas)internalBase3;
			InternalBase internalBase4 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(6)];
			CDrawoffGas cDrawoffGas = (CDrawoffGas)internalBase4;
			bool result = true;
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
				if ((Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0) & ((Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0) | (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) == 0)) & (!((iv.sm_index_f == 4) | (iv.sm_index_f == 5) | (iv.sm_index_f == 7)) & !((iv.NextSec().vt_index_f == 14) | (iv.NextSec().vt_index_f == 13) | (iv.NextSec().vt_index_f == 15))))
				{
					internalBase2.InternalType.WarningMessage = mdlSulcolGlobals.note[103];
					internalBase.InternalType.WarningMessage = mdlSulcolGlobals.note[103];
				}
				else
				{
					if (Operators.CompareString(internalBase2.InternalType.WarningMessage, mdlSulcolGlobals.note[103], TextCompare: false) == 0)
					{
						internalBase2.InternalType.WarningMessage = string.Empty;
					}
					if (Operators.CompareString(internalBase.InternalType.WarningMessage, mdlSulcolGlobals.note[103], TextCompare: false) == 0)
					{
						internalBase.InternalType.WarningMessage = string.Empty;
					}
				}
				if ((Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) != 0) & (Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) != 0))
				{
					internalBase3.InternalType.WarningMessage = mdlSulcolGlobals.note[104];
					internalBase4.InternalType.WarningMessage = mdlSulcolGlobals.note[104];
					break;
				}
				if (Operators.CompareString(internalBase2.InternalType.WarningMessage, mdlSulcolGlobals.note[104], TextCompare: false) == 0)
				{
					internalBase2.InternalType.WarningMessage = string.Empty;
				}
				if (Operators.CompareString(internalBase.InternalType.WarningMessage, mdlSulcolGlobals.note[104], TextCompare: false) == 0)
				{
					internalBase.InternalType.WarningMessage = string.Empty;
				}
				break;
			}
			return result;
		}

		private static bool ValidateCollectorInput(ref CInternalVars iv, ref InternalBase aInternal)
		{
			CCollector cCollector = (CCollector)aInternal;
			bool result = true;
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				if (!iv.GetSection().IsLast() && iv.GetSection().NextSection.SectionType == CSection.eSectionType.stTRAY)
				{
					if (Conversions.ToBoolean(Operators.AndObject(iv.GetSection().TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) != iv.GetSection().NextSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "DC", TextCompare: false))))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { "DC is not possible. Choose one from the list." }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[0], null, null, null), "DC is not possible. Choose one from the list.", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
			}
			else
			{
				if (Operators.CompareString(aInternal.Material.ErrorMessage, mdlSulcolGlobals.note[41], TextCompare: false) == 0)
				{
					aInternal.Material.ErrorMessage = string.Empty;
				}
				if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[42], TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
				if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[43], TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
				if (Operators.CompareString(aInternal.InternalType.ErrorMessage, "Free area can not be 0!", TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
				if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[44], TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
				if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[0], null, null, null), mdlSulcolGlobals.note[44], TextCompare: false))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				}
				switch (iv.sm_txt_f)
				{
				case "SLRT":
				case "SLMT":
				case "SLR":
				case "SLM":
				case "SK":
				case "SKT":
				case "SLMTD":
				case "SLRTD":
					if (Operators.CompareString(iv.sm_mat_txt_f, "NONE", TextCompare: false) == 0)
					{
						aInternal.Material.ErrorMessage = mdlSulcolGlobals.note[41];
						result = false;
					}
					if ((Operators.CompareString(iv.sm_txt_f, "SLRT", TextCompare: false) == 0) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0) & (iv.diam > 2.0))
					{
						iv.GetSection().AddWarning(42, mdlSulcolGlobals.note[42]);
						aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[42];
					}
					if ((Operators.CompareString(iv.sm_txt_f, "SLMT", TextCompare: false) == 0) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0) & (iv.diam <= 2.0))
					{
						iv.GetSection().AddWarning(43, mdlSulcolGlobals.note[43]);
						aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[43];
					}
					if (((Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)) & (iv.a_freef == 0.0))
					{
						aInternal.InternalType.ErrorMessage = "Free area can not be 0!";
					}
					break;
				case "NONE":
					if ((Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) == 0) & !iv.NextSec().mixbed_f)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[44] }, null, null, OptimisticSet: false, RValueBase: true);
						aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[44];
					}
					break;
				}
				if ((Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0))
				{
					if (Strings.Len(iv.SK_type_f) == 0)
					{
						aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[91];
						cCollector.SKType.ErrorMessage = mdlSulcolGlobals.note[91];
					}
					else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[91], TextCompare: false) == 0)
					{
						aInternal.InternalType.ErrorMessage = string.Empty;
					}
				}
				if ((Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0) & (iv.diam > 0.8))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[102] }, null, null, OptimisticSet: false, RValueBase: true);
					iv.GetSection().AddWarning(102, mdlSulcolGlobals.note[102]);
				}
				else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[102], TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
				bool flag = default(bool);
				if (iv.NextSec().mixbed_f)
				{
					if (Operators.CompareString(iv.sm_txt_f, "NONE", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[107] }, null, null, OptimisticSet: false, RValueBase: true);
						flag = true;
					}
					if (Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(6)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[107] }, null, null, OptimisticSet: false, RValueBase: true);
						flag = true;
					}
					if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(7)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[107] }, null, null, OptimisticSet: false, RValueBase: true);
						flag = true;
					}
					if (Operators.CompareString(iv.liqfeed_type_f, "NONE", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(5)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[107] }, null, null, OptimisticSet: false, RValueBase: true);
						flag = true;
					}
					if (Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(4)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[107] }, null, null, OptimisticSet: false, RValueBase: true);
						flag = true;
					}
				}
				if (Conversions.ToBoolean(Operators.AndObject(!flag, Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[0], null, null, null), mdlSulcolGlobals.note[107], TextCompare: false))))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(aInternal.Section.SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				}
				if (iv.sm_index_f > -1)
				{
					if ((mdlSulcolGlobals.smmaxdiam[iv.sm_index_f] < iv.diam * 1000.0) | (mdlSulcolGlobals.smmindiam[iv.sm_index_f] > iv.diam * 1000.0))
					{
						aInternal.InternalType.WarningMessage = "Collector not useful for the chosen diameter. Please choose one from the list.";
					}
					else if (Operators.CompareString(aInternal.InternalType.WarningMessage, "Collector not useful for the chosen diameter. Please choose one from the list.", TextCompare: false) == 0)
					{
						aInternal.InternalType.WarningMessage = string.Empty;
					}
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		public static void sammler_SK(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			double num6 = default(double);
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double diam = default(double);
			short num14 = default(short);
			short num15 = default(short);
			double num16 = default(double);
			short num17 = default(short);
			short num18 = default(short);
			double num19 = default(double);
			double a = default(double);
			double num20 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double a_freef = default(double);
			string sK_type_f = default(string);
			string chimney_hat_f = default(string);
			double diam2 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							switch (iv.sm_index_f)
							{
							case 4:
							case 5:
								break;
							case 7:
								goto IL_0a4c;
							default:
								goto end_IL_0000;
							}
							goto IL_0026;
						case 3859:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 5:
										goto IL_0026;
									case 6:
										goto IL_003b;
									case 7:
										goto IL_0056;
									case 9:
									case 10:
										goto IL_0062;
									case 11:
										goto IL_0080;
									case 12:
										goto IL_008f;
									case 14:
										goto IL_009f;
									case 15:
										goto IL_00bd;
									case 16:
										goto IL_00cc;
									case 18:
										goto IL_00dc;
									case 19:
										goto IL_00ed;
									case 20:
										goto IL_00fc;
									case 8:
									case 13:
									case 17:
									case 21:
									case 22:
										goto IL_010a;
									case 23:
										goto IL_0123;
									case 25:
										goto IL_0130;
									case 26:
										goto IL_0134;
									case 27:
										goto IL_0143;
									case 28:
										goto IL_01a8;
									case 29:
										goto IL_01c9;
									case 24:
									case 30:
									case 31:
										goto IL_01d1;
									case 32:
										goto IL_01f5;
									case 33:
										goto IL_0211;
									case 34:
										goto IL_0238;
									case 35:
										goto IL_0270;
									case 37:
										goto IL_029f;
									case 38:
										goto IL_02a3;
									case 39:
										goto IL_02b9;
									case 41:
										goto IL_02cd;
									case 42:
										goto IL_02fb;
									case 44:
										goto IL_0319;
									case 45:
										goto IL_031d;
									case 40:
									case 43:
									case 46:
									case 47:
										goto IL_0339;
									case 48:
										goto IL_0371;
									case 36:
									case 49:
									case 50:
										goto IL_039b;
									case 51:
										goto IL_03b1;
									case 52:
										goto IL_03c7;
									case 53:
										goto IL_03e0;
									case 55:
										goto IL_03f1;
									case 56:
										goto IL_040a;
									case 54:
									case 57:
									case 58:
										goto IL_0419;
									case 59:
										goto IL_047e;
									case 60:
										goto IL_04a4;
									case 61:
										goto IL_04e7;
									case 62:
										goto IL_0538;
									case 63:
										goto IL_0551;
									case 64:
										goto IL_0563;
									case 65:
										goto IL_05b9;
									case 66:
									case 67:
									case 68:
										goto IL_05fc;
									case 69:
										goto IL_0609;
									case 70:
										goto IL_062f;
									case 72:
									case 74:
										goto IL_0650;
									case 76:
									case 77:
										goto IL_067d;
									case 71:
									case 75:
									case 78:
									case 79:
										goto IL_06c8;
									case 80:
										goto IL_06d7;
									case 81:
										goto IL_06f3;
									case 82:
										goto IL_0737;
									case 84:
										goto IL_0795;
									case 85:
										goto IL_0799;
									case 86:
										goto IL_07a5;
									case 87:
										goto IL_07bc;
									case 88:
										goto IL_07f3;
									case 83:
									case 89:
									case 90:
										goto IL_082c;
									case 91:
										goto IL_085a;
									case 92:
										goto IL_0869;
									case 93:
										goto IL_087a;
									case 94:
										goto IL_08a5;
									case 95:
										goto IL_08b5;
									case 96:
										goto IL_08c1;
									case 97:
										goto IL_08cd;
									case 98:
										goto IL_08e0;
									case 99:
										goto IL_08e7;
									case 100:
										goto IL_08ee;
									case 102:
									case 103:
										goto IL_08fb;
									case 104:
										goto IL_090f;
									case 106:
										goto IL_0918;
									case 107:
										goto IL_092c;
									case 109:
										goto IL_0935;
									case 110:
										goto IL_0949;
									case 101:
									case 105:
									case 108:
									case 111:
									case 112:
										goto IL_0950;
									case 114:
									case 115:
										goto IL_095d;
									case 116:
										goto IL_0971;
									case 118:
										goto IL_097a;
									case 119:
										goto IL_098e;
									case 113:
									case 117:
									case 120:
									case 121:
										goto IL_0995;
									case 123:
									case 124:
										goto IL_09a2;
									case 125:
										goto IL_09b3;
									case 127:
										goto IL_09bc;
									case 128:
										goto IL_09cd;
									case 130:
										goto IL_09d9;
									case 131:
										goto IL_09ed;
									case 122:
									case 126:
									case 129:
									case 132:
									case 133:
										goto IL_09f7;
									case 134:
										goto IL_0a1f;
									case 136:
									case 137:
										goto IL_0a4c;
									case 138:
										goto IL_0a66;
									case 139:
										goto IL_0a78;
									case 140:
										goto IL_0a9a;
									case 141:
										goto IL_0acb;
									case 142:
										goto IL_0b0f;
									case 143:
										goto IL_0b9f;
									case 144:
										goto IL_0bf0;
									case 145:
										goto IL_0c01;
									case 146:
										goto IL_0c25;
									case 147:
										goto IL_0c3c;
									case 148:
										goto end_IL_0000_3;
									case 151:
										num = 151;
										modErrorHandling.ErrorHandler("Internal.Sammler_SK");
										goto case 152;
									case 152:
										num = 152;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 135:
									case 149:
									case 150:
									case 153:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_09ed:
							num = 131;
							num5 = 2;
							goto IL_09f7;
							IL_0a4c:
							num = 137;
							num6 = 0.8 * iv.diam;
							goto IL_0a66;
							IL_0a66:
							num = 138;
							num7 = 0.15;
							goto IL_0a78;
							IL_0a78:
							num = 139;
							num8 = num6 / 2.0 + num6 / 4.0;
							goto IL_0a9a;
							IL_0a9a:
							num = 140;
							iv.heightsmf = Conversions.ToDouble(Strings.Format((num7 + num8) * 1000.0, "###0"));
							goto IL_0acb;
							IL_0acb:
							num = 141;
							num9 = Math.PI * 2.0 * num6 / 2.0 * 0.002 * num7 * mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0;
							goto IL_0b0f;
							IL_0b0f:
							num = 142;
							num10 = Math.PI * (num6 + 0.04) / 2.0 * Math.Sqrt(Math.Pow((num6 + 0.04) / 2.0, 2.0) + Math.Pow(num6 / 2.0, 2.0)) * 0.002 * mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0;
							goto IL_0b9f;
							IL_0b9f:
							num = 143;
							num11 = Math.PI / 4.0 * (Math.Pow(iv.diam, 2.0) - Math.Pow(num6, 2.0)) * 0.002 * mdlPackingCalc.rho[iv.sm_mat_index_f];
							goto IL_0bf0;
							IL_0bf0:
							num = 144;
							num12 = num9 + num10 + num11;
							goto IL_0c01;
							IL_0c01:
							num = 145;
							iv.weightsmF = Conversions.ToDouble(Strings.Format(num12, "###0"));
							goto IL_0c25;
							IL_0c25:
							num = 146;
							iv.holdup_smf = 0.0;
							goto IL_0c3c;
							IL_0c3c:
							num = 147;
							iv.stylesmf = "000";
							break;
							IL_0026:
							num = 5;
							num13 = iv.a_freef / 100.0;
							goto IL_003b;
							IL_003b:
							num = 6;
							if (Operators.CompareString(iv.SK_type_f, "I (interm.)", TextCompare: false) == 0)
							{
								goto IL_0056;
							}
							goto IL_0130;
							IL_0056:
							num = 7;
							diam = iv.diam;
							goto IL_0062;
							IL_0062:
							num = 10;
							if (diam >= 0.0 && diam <= 2.0)
							{
								goto IL_0080;
							}
							goto IL_009f;
							IL_09f7:
							num = 133;
							iv.cost_total_smf = Conversions.ToDouble(Strings.Format((short)unchecked(num14 * num15), "0.0"));
							goto IL_0a1f;
							IL_0080:
							num = 11;
							num6 = 0.4;
							goto IL_008f;
							IL_008f:
							num = 12;
							num16 = 0.2;
							goto IL_010a;
							IL_009f:
							num = 14;
							if (diam >= 2.0 && diam <= 3.0)
							{
								goto IL_00bd;
							}
							goto IL_00dc;
							IL_0a1f:
							num = 134;
							iv.stylesmf = unchecked(Conversions.ToString((int)num17) + Conversions.ToString((int)num18) + Conversions.ToString((int)num5));
							goto end_IL_0000;
							IL_00bd:
							num = 15;
							num6 = 0.56;
							goto IL_00cc;
							IL_00cc:
							num = 16;
							num16 = 0.26;
							goto IL_010a;
							IL_00dc:
							num = 18;
							if (diam > 3.0)
							{
								goto IL_00ed;
							}
							goto IL_010a;
							IL_00ed:
							num = 19;
							num6 = 0.68;
							goto IL_00fc;
							IL_00fc:
							num = 20;
							num16 = 0.32;
							goto IL_010a;
							IL_010a:
							num = 22;
							num19 = (short)Math.Round((iv.diam - num16) / num6);
							goto IL_0123;
							IL_0123:
							num = 23;
							a = num19;
							goto IL_01d1;
							IL_0130:
							num = 25;
							goto IL_0134;
							IL_0134:
							num = 26;
							num6 = 0.15;
							goto IL_0143;
							IL_0143:
							num = 27;
							num19 = (short)Math.Round(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0 / (2.0 * Math.Pow(num6, 2.0) * Math.PI / 4.0));
							goto IL_01a8;
							IL_01a8:
							num = 28;
							num20 = (short)Math.Round(iv.diam / (3.0 * num6));
							goto IL_01c9;
							IL_01c9:
							num = 29;
							a = num20;
							goto IL_01d1;
							IL_01d1:
							num = 31;
							num21 = Math.Pow(iv.diam, 2.0) * (Math.PI / 4.0);
							goto IL_01f5;
							IL_01f5:
							num = 32;
							if (Operators.CompareString(iv.SK_type_f, "H (high)", TextCompare: false) == 0)
							{
								goto IL_0211;
							}
							goto IL_029f;
							IL_0211:
							num = 33;
							num22 = (iv.diam - num20 * 0.07) / (num20 + 1.0);
							goto IL_0238;
							IL_0238:
							num = 34;
							num7 = iv.Igbf * (iv.lmaxf / 100.0) * num21 / 3600.0 / (1.7 * num22);
							goto IL_0270;
							IL_0270:
							num = 35;
							num7 = 2.0 * Math.Pow(num7, 2.0 / 3.0) + 0.1;
							goto IL_039b;
							IL_029f:
							num = 37;
							goto IL_02a3;
							IL_02a3:
							num = 38;
							if (iv.diam <= 4.0)
							{
								goto IL_02b9;
							}
							goto IL_02cd;
							IL_02b9:
							num = 39;
							num23 = iv.diam - num19 * num16;
							goto IL_0339;
							IL_02cd:
							num = 41;
							if ((iv.diam > 4.0) & (iv.diam <= 6.0))
							{
								goto IL_02fb;
							}
							goto IL_0319;
							IL_02fb:
							num = 42;
							num23 = 2.0 * (iv.diam - num19 * num16);
							goto IL_0339;
							IL_0319:
							num = 44;
							goto IL_031d;
							IL_031d:
							num = 45;
							num23 = 4.0 * (iv.diam - num19 * num16);
							goto IL_0339;
							IL_0339:
							num = 47;
							num7 = iv.Igbf * (iv.lmaxf / 100.0) * num21 / 3600.0 / (1.7 * num23);
							goto IL_0371;
							IL_0371:
							num = 48;
							num7 = 2.0 * Math.Pow(num7, 2.0 / 3.0) + 0.1;
							goto IL_039b;
							IL_039b:
							num = 50;
							num7 = mdlSupport.Min(0.5, num7);
							goto IL_03b1;
							IL_03b1:
							num = 51;
							num7 = mdlSupport.Max(0.3, num7);
							goto IL_03c7;
							IL_03c7:
							num = 52;
							if (Operators.CompareString(iv.chimney_hat_f, "C (cap-type)", TextCompare: false) == 0)
							{
								goto IL_03e0;
							}
							goto IL_03f1;
							IL_03e0:
							num = 53;
							num24 = 1.0;
							goto IL_0419;
							IL_03f1:
							num = 55;
							if (Operators.CompareString(iv.chimney_hat_f, "H (V-type)", TextCompare: false) == 0)
							{
								goto IL_040a;
							}
							goto IL_0419;
							IL_040a:
							num = 56;
							num24 = 0.67;
							goto IL_0419;
							IL_0419:
							num = 58;
							iv.dp_smf = num24 * 0.5 * (3.0 * Math.Pow(1.0 / num13, 2.0) - 1.0) * Math.Pow(iv.FVgbf, 2.0) / 100.0;
							goto IL_047e;
							IL_047e:
							num = 59;
							iv.dp_smf = iv.dp_smf * 1000.0 / 1000.0;
							goto IL_04a4;
							IL_04a4:
							num = 60;
							iv.holdup_smf = (1.0 - num13) * (num7 - 0.1) * (Math.PI / 4.0) * Math.Pow(iv.diam, 2.0);
							goto IL_04e7;
							IL_04e7:
							num = 61;
							num25 = iv.holdup_smf / (iv.Igbf * (iv.lmaxf / 100.0) * (Math.PI / 4.0) * Math.Pow(iv.diam, 2.0) / 3600.0);
							goto IL_0538;
							IL_0538:
							num = 62;
							if (iv.verweilzeit_f != 0.0)
							{
								goto IL_0551;
							}
							goto IL_05fc;
							IL_0551:
							num = 63;
							if (num25 < iv.verweilzeit_f)
							{
								goto IL_0563;
							}
							goto IL_05fc;
							IL_0563:
							num = 64;
							iv.holdup_smf = iv.verweilzeit_f * (iv.Igbf * (iv.lmaxf / 100.0) * (Math.PI / 4.0) * Math.Pow(iv.diam, 2.0) / 3600.0);
							goto IL_05b9;
							IL_05b9:
							num = 65;
							num7 = iv.holdup_smf / ((1.0 - num13) * (Math.PI / 4.0) * Math.Pow(iv.diam, 2.0)) + 0.1;
							goto IL_05fc;
							IL_05fc:
							num = 68;
							iv.h_kamin = num7;
							goto IL_0609;
							IL_0609:
							num = 69;
							iv.holdup_smf = Conversions.ToDouble(Strings.Format(iv.holdup_smf, "0.00#"));
							goto IL_062f;
							IL_062f:
							num = 70;
							switch (iv.GetSection().SectionType)
							{
							case CSection.eSectionType.stPacking:
								break;
							case CSection.eSectionType.stTRAY:
								goto IL_067d;
							default:
								goto IL_06c8;
							}
							goto IL_0650;
							IL_067d:
							num = 77;
							iv.heightsmf = mdlSupport.Max(iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0, iv.h_kamin + 0.4572) * 1000.0;
							goto IL_06c8;
							IL_0650:
							num = 74;
							iv.heightsmf = Conversions.ToDouble(Strings.Format(num7 * 1000.0, "###0"));
							goto IL_06c8;
							IL_06c8:
							num = 79;
							num26 = 0.005;
							goto IL_06d7;
							IL_06d7:
							num = 80;
							if (Operators.CompareString(iv.SK_type_f, "H (high)", TextCompare: false) == 0)
							{
								goto IL_06f3;
							}
							goto IL_0795;
							IL_06f3:
							num = 81;
							num9 = Math.PI * 2.0 * num6 / 2.0 * num7 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0) * 0.002 * num19;
							goto IL_0737;
							IL_0737:
							num = 82;
							num10 = Math.Pow(2.0 * num6, 2.0) * Math.PI / 4.0 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0) * 0.002 * num19;
							goto IL_082c;
							IL_0795:
							num = 84;
							goto IL_0799;
							IL_0799:
							num = 85;
							num27 = Math.Sqrt(num21);
							goto IL_07a5;
							IL_07a5:
							num = 86;
							num28 = 2.0 * num19 * (num16 + num27);
							goto IL_07bc;
							IL_07bc:
							num = 87;
							num9 = num28 * 0.003 * (num7 + 0.02) * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_07f3;
							IL_07f3:
							num = 88;
							num10 = num19 * 1.2 * num16 * num27 * 0.002 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_082c;
							IL_082c:
							num = 90;
							num11 = num26 * (1.0 - num13) * num21 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_085a;
							IL_085a:
							num = 91;
							num29 = 0.0;
							goto IL_0869;
							IL_0869:
							num = 92;
							num12 = num9 + num10 + num11 + num29;
							goto IL_087a;
							IL_087a:
							num = 93;
							iv.weightsmF = Conversions.ToDouble(Strings.Format(1.2 * num12, "###0"));
							goto IL_08a5;
							IL_08a5:
							num = 94;
							a_freef = num13 * 100.0;
							goto IL_08b5;
							IL_08b5:
							num = 95;
							iv.a_freef = a_freef;
							goto IL_08c1;
							IL_08c1:
							num = 96;
							iv.b_Kaf = num16;
							goto IL_08cd;
							IL_08cd:
							num = 97;
							iv.n_Ka_skf = (short)Math.Round(a);
							goto IL_08e0;
							IL_08e0:
							num = 98;
							num14 = 1;
							goto IL_08e7;
							IL_08e7:
							num = 99;
							num15 = 1;
							goto IL_08ee;
							IL_08ee:
							num = 100;
							sK_type_f = iv.SK_type_f;
							goto IL_08fb;
							IL_08fb:
							num = 103;
							if (Operators.CompareString(sK_type_f, "L (low)", TextCompare: false) == 0)
							{
								goto IL_090f;
							}
							goto IL_0918;
							IL_090f:
							num = 104;
							num17 = 1;
							goto IL_0950;
							IL_0918:
							num = 106;
							if (Operators.CompareString(sK_type_f, "I (interm.)", TextCompare: false) == 0)
							{
								goto IL_092c;
							}
							goto IL_0935;
							IL_092c:
							num = 107;
							num17 = 2;
							goto IL_0950;
							IL_0935:
							num = 109;
							if (Operators.CompareString(sK_type_f, "H (high)", TextCompare: false) == 0)
							{
								goto IL_0949;
							}
							goto IL_0950;
							IL_0949:
							num = 110;
							num17 = 3;
							goto IL_0950;
							IL_0950:
							num = 112;
							chimney_hat_f = iv.chimney_hat_f;
							goto IL_095d;
							IL_095d:
							num = 115;
							if (Operators.CompareString(chimney_hat_f, "C (cap-type)", TextCompare: false) == 0)
							{
								goto IL_0971;
							}
							goto IL_097a;
							IL_0971:
							num = 116;
							num18 = 1;
							goto IL_0995;
							IL_097a:
							num = 118;
							if (Operators.CompareString(chimney_hat_f, "H (V-type)", TextCompare: false) == 0)
							{
								goto IL_098e;
							}
							goto IL_0995;
							IL_098e:
							num = 119;
							num18 = 2;
							goto IL_0995;
							IL_0995:
							num = 121;
							diam2 = iv.diam;
							goto IL_09a2;
							IL_09a2:
							num = 124;
							if (diam2 <= 4.0)
							{
								goto IL_09b3;
							}
							goto IL_09bc;
							IL_09b3:
							num = 125;
							num5 = 0;
							goto IL_09f7;
							IL_09bc:
							num = 127;
							if (diam2 <= 6.0)
							{
								goto IL_09cd;
							}
							goto IL_09d9;
							IL_09cd:
							num = 128;
							num5 = 1;
							goto IL_09f7;
							IL_09d9:
							num = 130;
							if (diam2 > 6.0)
							{
								goto IL_09ed;
							}
							goto IL_09f7;
							end_IL_0000_3:
							break;
						}
						num = 148;
						iv.cost_total_smf = Conversions.ToDouble("1.0");
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 3859;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void sammler_SL(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			string sm_txt_f = default(string);
			short num6 = default(short);
			double diamf = default(double);
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			short num11 = default(short);
			double num12 = default(double);
			double num13 = default(double);
			double num14 = default(double);
			double num15 = default(double);
			double num16 = default(double);
			double a_freef = default(double);
			short num17 = default(short);
			short num18 = default(short);
			double num19 = default(double);
			double num20 = default(double);
			short num21 = default(short);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			double num32 = default(double);
			double num33 = default(double);
			string sm_txt_f2 = default(string);
			short num34 = default(short);
			double num35 = default(double);
			double num36 = default(double);
			double num37 = default(double);
			short num38 = default(short);
			short num39 = default(short);
			double num40 = default(double);
			double num41 = default(double);
			double num42 = default(double);
			double num43 = default(double);
			short num44 = default(short);
			double num45 = default(double);
			double a = default(double);
			double num46 = default(double);
			double num47 = default(double);
			double num48 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							switch (iv.sm_index_f)
							{
							case 0:
							case 1:
							case 2:
							case 3:
							case 8:
							case 9:
								break;
							default:
								goto end_IL_0000;
							}
							goto IL_003c;
						case 5932:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 5:
										goto IL_003c;
									case 7:
									case 8:
										goto IL_0048;
									case 9:
										goto IL_0080;
									case 11:
									case 12:
										goto IL_008d;
									case 13:
										goto IL_00af;
									case 15:
										goto IL_00bb;
									case 16:
										goto IL_00d9;
									case 18:
										goto IL_00e5;
									case 19:
										goto IL_0103;
									case 21:
										goto IL_010c;
									case 22:
										goto IL_012a;
									case 24:
									case 25:
										goto IL_0133;
									case 28:
									case 29:
										goto IL_0161;
									case 6:
									case 10:
									case 14:
									case 17:
									case 20:
									case 23:
									case 26:
									case 27:
									case 30:
									case 31:
										goto IL_0168;
									case 32:
										goto IL_0187;
									case 33:
										goto IL_0196;
									case 34:
										goto IL_01b3;
									case 35:
										goto IL_01ba;
									case 36:
										goto IL_024b;
									case 37:
										goto IL_02a7;
									case 39:
									case 40:
										goto IL_02b6;
									case 41:
										goto IL_02bf;
									case 42:
										goto IL_0318;
									case 44:
									case 45:
										goto IL_0334;
									case 38:
									case 43:
									case 46:
										goto IL_0347;
									case 47:
										goto IL_0365;
									case 48:
										goto IL_0383;
									case 49:
										goto IL_03a1;
									case 50:
										goto IL_03bf;
									case 51:
										goto IL_03fd;
									case 52:
										goto IL_040f;
									case 53:
										goto IL_0462;
									case 54:
										goto IL_046f;
									case 55:
										goto IL_048a;
									case 56:
										goto IL_04ce;
									case 57:
										goto IL_04da;
									case 58:
										goto IL_04f8;
									case 59:
										goto IL_051e;
									case 60:
										goto IL_0526;
									case 61:
										goto IL_052d;
									case 63:
									case 65:
										goto IL_054c;
									case 67:
									case 68:
										goto IL_055d;
									case 70:
									case 71:
										goto IL_056e;
									case 73:
									case 74:
										goto IL_057f;
									case 62:
									case 66:
									case 69:
									case 72:
									case 75:
									case 76:
										goto IL_058e;
									case 77:
										goto IL_059d;
									case 78:
										goto IL_05e7;
									case 79:
										goto IL_0603;
									case 80:
										goto IL_066e;
									case 81:
										goto IL_0676;
									case 82:
										goto IL_067f;
									case 83:
										goto IL_068e;
									case 84:
										goto IL_069d;
									case 86:
										goto IL_06b1;
									case 87:
										goto IL_06b5;
									case 88:
										goto IL_06be;
									case 90:
										goto IL_06cd;
									case 91:
										goto IL_06d1;
									case 89:
									case 92:
									case 93:
										goto IL_0705;
									case 94:
										goto IL_0726;
									case 85:
									case 95:
									case 96:
										goto IL_0735;
									case 97:
										goto IL_0769;
									case 98:
										goto IL_0790;
									case 99:
										goto IL_07a4;
									case 100:
										goto IL_07b4;
									case 101:
										goto IL_07c8;
									case 102:
										goto IL_07cf;
									case 103:
									case 104:
										goto IL_07de;
									case 105:
										goto IL_0837;
									case 106:
										goto IL_084e;
									case 107:
										goto IL_0871;
									case 108:
										goto IL_08b0;
									case 109:
										goto IL_08e4;
									case 110:
										goto IL_0903;
									case 111:
									case 112:
										goto IL_0911;
									case 113:
										goto IL_0928;
									case 114:
										goto IL_0966;
									case 115:
										goto IL_0975;
									case 116:
										goto IL_09a2;
									case 117:
										goto IL_09b4;
									case 118:
										goto IL_09df;
									case 119:
										goto IL_09f0;
									case 120:
									case 121:
										goto IL_09ff;
									case 122:
										goto IL_0a3b;
									case 124:
									case 125:
										goto IL_0a48;
									case 126:
										goto IL_0a6c;
									case 127:
										goto IL_0a81;
									case 129:
										goto IL_0a95;
									case 130:
										goto IL_0abf;
									case 131:
										goto IL_0ae4;
									case 133:
										goto IL_0af0;
									case 134:
										goto IL_0b01;
									case 132:
									case 135:
									case 136:
										goto IL_0b0b;
									case 137:
										goto IL_0b1c;
									case 138:
										goto IL_0b2f;
									case 139:
										goto IL_0b48;
									case 140:
										goto IL_0b58;
									case 142:
										goto IL_0b73;
									case 143:
										goto IL_0b7a;
									case 144:
										goto IL_0bb1;
									case 141:
									case 145:
									case 146:
										goto IL_0bd2;
									case 147:
										goto IL_0c09;
									case 148:
										goto IL_0c3d;
									case 149:
										goto IL_0c59;
									case 151:
									case 152:
										goto IL_0c7e;
									case 150:
									case 153:
										goto IL_0c92;
									case 154:
										goto IL_0ca9;
									case 155:
										goto IL_0cc0;
									case 156:
										goto IL_0d1c;
									case 157:
									case 158:
										goto IL_0d39;
									case 159:
										goto IL_0d50;
									case 160:
										goto IL_0d67;
									case 162:
										goto IL_0d9f;
									case 163:
										goto IL_0da6;
									case 161:
									case 164:
									case 165:
										goto IL_0dd2;
									case 166:
										goto IL_0df6;
									case 167:
										goto IL_0e0a;
									case 168:
									case 169:
										goto IL_0e1c;
									case 170:
										goto IL_0e31;
									case 171:
										goto IL_0e50;
									case 172:
										goto IL_0e69;
									case 173:
									case 174:
										goto IL_0e7b;
									case 175:
										goto IL_0e86;
									case 176:
										goto IL_0e9e;
									case 177:
										goto IL_0ea8;
									case 178:
									case 179:
										goto IL_0ec5;
									case 180:
										goto IL_0ed3;
									case 181:
										goto IL_0eff;
									case 182:
										goto IL_0f11;
									case 183:
									case 184:
										goto IL_0f2e;
									case 185:
										goto IL_0f41;
									case 186:
										goto IL_0f5d;
									case 187:
										goto IL_0f89;
									case 188:
										goto IL_0fb5;
									case 189:
										goto IL_0fe1;
									case 190:
										goto IL_0ff1;
									case 191:
										goto IL_1003;
									case 192:
										goto IL_1036;
									case 123:
									case 128:
									case 193:
									case 194:
										goto IL_10b0;
									case 195:
										goto IL_10d7;
									case 196:
										goto IL_10fb;
									case 197:
										goto IL_110f;
									case 199:
										goto IL_1126;
									case 200:
										goto IL_113a;
									case 202:
										goto IL_1151;
									case 203:
										goto IL_1165;
									case 205:
										goto IL_117c;
									case 206:
										goto IL_1193;
									case 207:
										goto IL_11a5;
									case 208:
										goto IL_1201;
									case 198:
									case 201:
									case 204:
									case 209:
									case 210:
										goto IL_121e;
									case 211:
										goto IL_122f;
									case 213:
									case 214:
										goto IL_123a;
									case 215:
										goto IL_124e;
									case 217:
										goto IL_1262;
									case 218:
										goto IL_1276;
									case 220:
										goto IL_128a;
									case 221:
										goto IL_129e;
									case 223:
										goto IL_12b2;
									case 224:
										goto IL_12c6;
									case 212:
									case 216:
									case 219:
									case 222:
									case 225:
									case 226:
									case 227:
										goto IL_12d8;
									case 228:
										goto IL_12ef;
									case 229:
										goto end_IL_0000_3;
									case 232:
										num = 232;
										modErrorHandling.ErrorHandler("Internal.Sammler_SL");
										goto case 233;
									case 233:
										num = 233;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 230:
									case 231:
									case 234:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_1276:
							num = 218;
							num5 = 1.0;
							goto IL_12d8;
							IL_003c:
							num = 5;
							sm_txt_f = iv.sm_txt_f;
							goto IL_0048;
							IL_0048:
							num = 8;
							switch (sm_txt_f)
							{
							case "SLM":
							case "SLMT":
							case "SLMTD":
								break;
							default:
								goto IL_0161;
							}
							goto IL_0080;
							IL_0161:
							num = 29;
							num6 = 0;
							goto IL_0168;
							IL_0080:
							num = 9;
							diamf = iv.diamf;
							goto IL_008d;
							IL_008d:
							num = 12;
							if (diamf >= mdlSulcolGlobals.smmindiam[iv.sm_index_f] && diamf <= 3.6)
							{
								goto IL_00af;
							}
							goto IL_00bb;
							IL_128a:
							num = 220;
							if (num7 == 4.0)
							{
								goto IL_129e;
							}
							goto IL_12b2;
							IL_00af:
							num = 13;
							num6 = 1;
							goto IL_0168;
							IL_00bb:
							num = 15;
							if (diamf >= 3.6 && diamf <= 6.0)
							{
								goto IL_00d9;
							}
							goto IL_00e5;
							IL_129e:
							num = 221;
							num5 = 1.05;
							goto IL_12d8;
							IL_00d9:
							num = 16;
							num6 = 2;
							goto IL_0168;
							IL_00e5:
							num = 18;
							if (diamf >= 6.0 && diamf <= 8.0)
							{
								goto IL_0103;
							}
							goto IL_010c;
							IL_12b2:
							num = 223;
							if (num7 == 6.0)
							{
								goto IL_12c6;
							}
							goto IL_12d8;
							IL_0103:
							num = 19;
							num6 = 4;
							goto IL_0168;
							IL_010c:
							num = 21;
							if (diamf >= 8.0 && diamf <= 10.0)
							{
								goto IL_012a;
							}
							goto IL_0133;
							IL_12c6:
							num = 224;
							num5 = 1.1;
							goto IL_12d8;
							IL_012a:
							num = 22;
							num6 = 6;
							goto IL_0168;
							IL_0133:
							num = 25;
							num6 = (short)Math.Round(Conversion.Int((iv.diamf + 0.5) / 3.0));
							goto IL_0168;
							IL_0168:
							num = 31;
							num8 = iv.Igbf * iv.lmaxf / 100.0;
							goto IL_0187;
							IL_0187:
							num = 32;
							num9 = 2.0;
							goto IL_0196;
							IL_0196:
							num = 33;
							num10 = 0.85 * iv.diam / (double)(num6 + 1);
							goto IL_01b3;
							IL_01b3:
							num = 34;
							num11 = 1;
							goto IL_01ba;
							IL_01ba:
							num = 35;
							num12 = 1.7 * (mdlSulcolGlobals.b_Lam[num11, iv.sm_index_f] / 1000.0) * Math.Pow(mdlSulcolGlobals.h_Lam[num11, iv.sm_index_f] / 1000.0, 1.5) * 3600.0 / (num9 * 0.5 * num10 * (mdlSulcolGlobals.d_Lam[num11, iv.sm_index_f] / 1000.0));
							goto IL_024b;
							IL_024b:
							num = 36;
							num13 = Conversions.ToDouble(Strings.Format((0.85 * iv.diam * 1000.0 - mdlSulcolGlobals.Kor_n_Lam[num11, iv.sm_index_f]) / mdlSulcolGlobals.dw_Lam[num11, iv.sm_index_f], "0"));
							goto IL_02a7;
							IL_02a7:
							num = 37;
							if (!(num12 >= num8))
							{
								goto IL_02b6;
							}
							goto IL_0347;
							IL_02b6:
							num = 40;
							if (num11 == 4)
							{
								goto IL_02bf;
							}
							goto IL_0334;
							IL_02bf:
							num = 41;
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[47] }, null, null, OptimisticSet: false, RValueBase: true);
							goto IL_0318;
							IL_0318:
							num = 42;
							iv.GetSection().AddWarning(47, mdlSulcolGlobals.note[47]);
							goto IL_0347;
							IL_0334:
							num = 45;
							num11 = (short)unchecked(num11 + 1);
							if (num11 <= 4)
							{
								goto IL_01ba;
							}
							goto IL_0347;
							IL_0347:
							num = 46;
							iv.b_Lamf = mdlSulcolGlobals.b_Lam[num11, iv.sm_index_f];
							goto IL_0365;
							IL_0365:
							num = 47;
							iv.h_Lamf = mdlSulcolGlobals.h_Lam[num11, iv.sm_index_f];
							goto IL_0383;
							IL_0383:
							num = 48;
							iv.hg_Lamf = mdlSulcolGlobals.hg_Lam[num11, iv.sm_index_f];
							goto IL_03a1;
							IL_03a1:
							num = 49;
							iv.dw_Lamf = mdlSulcolGlobals.dw_Lam[num11, iv.sm_index_f];
							goto IL_03bf;
							IL_03bf:
							num = 50;
							num14 = Math.Sqrt(Math.Pow(0.85 * iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_03fd;
							IL_03fd:
							num = 51;
							iv.heightsmf = iv.hg_Lamf;
							goto IL_040f;
							IL_040f:
							num = 52;
							num15 = num13 * num14 * (mdlSulcolGlobals.s_Mat_Lam[num11] / 1000.0) * (mdlSulcolGlobals.Al_Lam[num11, iv.sm_index_f] / 1000.0) * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_0462;
							IL_0462:
							num = 53;
							iv.weightsmF = num15;
							goto IL_046f;
							IL_046f:
							num = 54;
							num16 = iv.b_Lamf / 1000.0 * num14 * num13;
							goto IL_048a;
							IL_048a:
							num = 55;
							a_freef = (1.0 - num16 / (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0)) * 100.0;
							goto IL_04ce;
							IL_04ce:
							num = 56;
							iv.a_freef = a_freef;
							goto IL_04da;
							IL_04da:
							num = 57;
							iv.holdup_smf = num16 * iv.h_Lamf / 1000.0;
							goto IL_04f8;
							IL_04f8:
							num = 58;
							iv.holdup_smf = Conversions.ToDouble(Strings.Format(iv.holdup_smf, "0.00#"));
							goto IL_051e;
							IL_051e:
							num = 59;
							num17 = num11;
							goto IL_0526;
							IL_0526:
							num = 60;
							num18 = 0;
							goto IL_052d;
							IL_052d:
							num = 61;
							switch (num11)
							{
							case 1:
								break;
							case 2:
								goto IL_055d;
							case 3:
								goto IL_056e;
							case 4:
								goto IL_057f;
							default:
								goto IL_058e;
							}
							goto IL_054c;
							IL_057f:
							num = 74;
							num19 = 1.0;
							goto IL_058e;
							IL_056e:
							num = 71;
							num19 = 1.0;
							goto IL_058e;
							IL_055d:
							num = 68;
							num19 = 1.1;
							goto IL_058e;
							IL_054c:
							num = 65;
							num19 = 1.2;
							goto IL_058e;
							IL_058e:
							num = 76;
							num5 = 1.0;
							goto IL_059d;
							IL_059d:
							num = 77;
							if (((Operators.CompareString(iv.sm_txt_f, "SLRT", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SLMT", TextCompare: false) == 0)) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0))
							{
								goto IL_05e7;
							}
							goto IL_07de;
							IL_05e7:
							num = 78;
							iv.heightsmf = iv.hg_Lamf + 145.0;
							goto IL_0603;
							IL_0603:
							num = 79;
							num20 = num13 * Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * (mdlSulcolGlobals.s_Mat_Lam[num11] / 1000.0) * 0.145 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_066e;
							IL_066e:
							num = 80;
							num21 = num6;
							goto IL_0676;
							IL_0676:
							num = 81;
							if (num21 == 0)
							{
								goto IL_067f;
							}
							goto IL_06b1;
							IL_067f:
							num = 82;
							num22 = 0.0;
							goto IL_068e;
							IL_068e:
							num = 83;
							num23 = 0.0;
							goto IL_069d;
							IL_069d:
							num = 84;
							num24 = 0.0;
							goto IL_0735;
							IL_06b1:
							num = 86;
							goto IL_06b5;
							IL_06b5:
							num = 87;
							if (num21 == 1)
							{
								goto IL_06be;
							}
							goto IL_06cd;
							IL_06be:
							num = 88;
							num22 = iv.diam;
							goto IL_0705;
							IL_06cd:
							num = 90;
							goto IL_06d1;
							IL_06d1:
							num = 91;
							num22 = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_0705;
							IL_0705:
							num = 93;
							num23 = (iv.hg_Lamf + 100.0) / 1000.0;
							goto IL_0726;
							IL_0726:
							num = 94;
							num24 = 0.01;
							goto IL_0735;
							IL_0735:
							num = 96;
							num25 = (double)num21 * (num23 + 0.7) * num24 * num22 * mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0;
							goto IL_0769;
							IL_0769:
							num = 97;
							iv.weightsmF = Conversions.ToDouble(Strings.Format(num15 + num20 + num25, "####0"));
							goto IL_0790;
							IL_0790:
							num = 98;
							iv.rt_anztr_f = 0.0;
							goto IL_07a4;
							IL_07a4:
							num = 99;
							iv.rt_bmtype_f = " ";
							goto IL_07b4;
							IL_07b4:
							num = 100;
							iv.beam_hgtf = 0.0;
							goto IL_07c8;
							IL_07c8:
							num = 101;
							num18 = 4;
							goto IL_07cf;
							IL_07cf:
							num = 102;
							num5 = 1.0;
							goto IL_07de;
							IL_07de:
							num = 104;
							if (((Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLRT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0)) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) != 0))
							{
								goto IL_0837;
							}
							goto IL_12d8;
							IL_0837:
							num = 105;
							num26 = iv.gew_total * 9.81;
							goto IL_084e;
							IL_084e:
							num = 106;
							num9 = mdlSulcolGlobals.dw_Lam[num11, iv.sm_index_f] / 1000.0;
							goto IL_0871;
							IL_0871:
							num = 107;
							num27 = num26 / (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * 2.0 * num9;
							goto IL_08b0;
							IL_08b0:
							num = 108;
							num28 = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_08e4;
							IL_08e4:
							num = 109;
							if (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0)
							{
								goto IL_0903;
							}
							goto IL_0911;
							IL_0903:
							num = 110;
							num28 /= (double)(num6 + 1);
							goto IL_0911;
							IL_0911:
							num = 112;
							num29 = iv.diam / 500.0;
							goto IL_0928;
							IL_0928:
							num = 113;
							num30 = 5.0 * num27 * Math.Pow(num28, 4.0) / (384.0 * mdlPackingCalc.EModul[iv.sm_mat_index_f] * num29);
							goto IL_0966;
							IL_0966:
							num = 114;
							num31 = 0.002;
							goto IL_0975;
							IL_0975:
							num = 115;
							num32 = Math.Pow(num30 * 12.0 / (2.0 * num31), 1.0 / 3.0);
							goto IL_09a2;
							IL_09a2:
							num = 116;
							num32 *= 1000.0;
							goto IL_09b4;
							IL_09b4:
							num = 117;
							num32 = Conversion.Int(num32 / 10.0) * 10.0 + 10.0;
							goto IL_09df;
							IL_09df:
							num = 118;
							if (num32 < 70.0)
							{
								goto IL_09f0;
							}
							goto IL_09ff;
							IL_09f0:
							num = 119;
							num32 = 70.0;
							goto IL_09ff;
							IL_09ff:
							num = 121;
							num33 = num13 * (2.0 * (num32 / 1000.0) * num31) * num14 * (mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0);
							goto IL_0a3b;
							IL_0a3b:
							num = 122;
							sm_txt_f2 = iv.sm_txt_f;
							goto IL_0a48;
							IL_0a48:
							num = 125;
							if (Operators.CompareString(sm_txt_f2, "SLRT", TextCompare: false) == 0 || Operators.CompareString(sm_txt_f2, "SLRTD", TextCompare: false) == 0)
							{
								goto IL_0a6c;
							}
							goto IL_0a95;
							IL_12d8:
							num = 227;
							iv.dp_smf = 0.0;
							goto IL_12ef;
							IL_0a95:
							num = 129;
							if (Operators.CompareString(sm_txt_f2, "SLMT", TextCompare: false) == 0 || Operators.CompareString(sm_txt_f2, "SLMTD", TextCompare: false) == 0)
							{
								goto IL_0abf;
							}
							goto IL_10b0;
							IL_12ef:
							num = 228;
							iv.cost_total_smf = Conversions.ToDouble(Strings.Format(num19 * num5, "0.0"));
							break;
							IL_0abf:
							num = 130;
							if ((iv.sm_mat_index_f <= 5) | (iv.sm_mat_index_f >= 14))
							{
								goto IL_0ae4;
							}
							goto IL_0af0;
							IL_0ae4:
							num = 131;
							num34 = 1;
							goto IL_0b0b;
							IL_0af0:
							num = 133;
							if (iv.sm_mat_index_f == 6)
							{
								goto IL_0b01;
							}
							goto IL_0b0b;
							IL_0b01:
							num = 134;
							num34 = 0;
							goto IL_0b0b;
							IL_0b0b:
							num = 136;
							iv.rt_anztr_f = num6;
							goto IL_0b1c;
							IL_0b1c:
							num = 137;
							iv.rt_bmtype_f = "BES";
							goto IL_0b2f;
							IL_0b2f:
							num = 138;
							if (iv.rt_anztr_f == 1.0)
							{
								goto IL_0b48;
							}
							goto IL_0b73;
							IL_0b48:
							num = 139;
							num22 = iv.diam;
							goto IL_0b58;
							IL_0b58:
							num = 140;
							num35 = iv.diam / 2.0;
							goto IL_0bd2;
							IL_0b73:
							num = 142;
							goto IL_0b7a;
							IL_0b7a:
							num = 143;
							num22 = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_0bb1;
							IL_0bb1:
							num = 144;
							num35 = iv.diam / (iv.rt_anztr_f + 1.0);
							goto IL_0bd2;
							IL_0bd2:
							num = 146;
							num36 = num26 / (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * num35;
							goto IL_0c09;
							IL_0c09:
							num = 147;
							num37 = 6.51 * num36 * Math.Pow(num22, 3.0) / mdlPackingCalc.EModul[iv.sm_mat_index_f];
							goto IL_0c3d;
							IL_0c3d:
							num = 148;
							num38 = (short)Math.Round(mdlSulcolGlobals.rt_J_Ti[num34]);
							num39 = 0;
							goto IL_0c8c;
							IL_0c8c:
							if (num39 <= num38)
							{
								goto IL_0c59;
							}
							goto IL_0c92;
							IL_0c59:
							num = 149;
							if (!(mdlSulcolGlobals.rt_J_T[num34, num39] > num37 * 1000000000000.0))
							{
								goto IL_0c7e;
							}
							goto IL_0c92;
							IL_0c92:
							num = 153;
							if ((double)num39 > mdlSulcolGlobals.rt_J_Ti[num34])
							{
								goto IL_0ca9;
							}
							goto IL_0d39;
							IL_0ca9:
							num = 154;
							num39 = (short)Math.Round(mdlSulcolGlobals.rt_J_Ti[num34]);
							goto IL_0cc0;
							IL_0cc0:
							num = 155;
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[95] }, null, null, OptimisticSet: false, RValueBase: true);
							goto IL_0d1c;
							IL_0d1c:
							num = 156;
							iv.GetSection().AddWarning(95, mdlSulcolGlobals.note[95]);
							goto IL_0d39;
							IL_0d39:
							num = 158;
							num23 = mdlSulcolGlobals.rt_ht_T[num34, num39];
							goto IL_0d50;
							IL_0d50:
							num = 159;
							if (iv.sec < iv.maxsec)
							{
								goto IL_0d67;
							}
							goto IL_0d9f;
							IL_0d67:
							num = 160;
							num40 = iv.NextSec().ltf * (1.0 / iv.NextSec().roltf) / 3600.0;
							goto IL_0dd2;
							IL_0d9f:
							num = 162;
							goto IL_0da6;
							IL_0da6:
							num = 163;
							num40 = iv.lbf * (1.0 / iv.rolbf) / 3600.0;
							goto IL_0dd2;
							IL_0dd2:
							num = 165;
							num41 = Math.Sqrt(num40 * 4.0 / (Math.PI * 4.0 / 5.0));
							goto IL_0df6;
							IL_0df6:
							num = 166;
							if (num41 > 0.2)
							{
								goto IL_0e0a;
							}
							goto IL_0e1c;
							IL_0e0a:
							num = 167;
							num41 = 0.2;
							goto IL_0e1c;
							IL_0e1c:
							num = 169;
							num41 *= 1000.0;
							goto IL_0e31;
							IL_0e31:
							num = 170;
							num42 = 1.5 * num41 + 50.0;
							goto IL_0e50;
							IL_0e50:
							num = 171;
							if (iv.h_ringk < 200.0)
							{
								goto IL_0e69;
							}
							goto IL_0e7b;
							IL_0e69:
							num = 172;
							num42 = 200.0;
							goto IL_0e7b;
							IL_0e7b:
							num = 174;
							num43 = num42;
							goto IL_0e86;
							IL_0e86:
							num = 175;
							if (num23 <= num43 + iv.hg_Lamf)
							{
								goto IL_0e9e;
							}
							goto IL_0f2e;
							IL_0e9e:
							num = 176;
							num44 = -1;
							goto IL_0ea8;
							IL_0ea8:
							num = 177;
							num45 = (num43 + iv.hg_Lamf) / 1000.0;
							goto IL_0ec5;
							IL_0ec5:
							num = 179;
							num44 = (short)(num44 + 1);
							goto IL_0ed3;
							IL_0ed3:
							num = 180;
							iv.rt_ht_T_sk = mdlSulcolGlobals.rt_ht_T[(int)Math.Round(a), num44] / 1000.0;
							goto IL_0eff;
							IL_0eff:
							num = 181;
							if (!(iv.rt_ht_T_sk >= num45))
							{
								goto IL_0ec5;
							}
							goto IL_0f11;
							IL_0f11:
							num = 182;
							num23 = mdlSulcolGlobals.rt_ht_T[(int)Math.Round(a), num44];
							goto IL_0f2e;
							IL_0f2e:
							num = 184;
							iv.heightsmf = num23 + num32;
							goto IL_0f41;
							IL_0f41:
							num = 185;
							iv.heightsmf = (short)Math.Round(iv.heightsmf);
							goto IL_0f5d;
							IL_0f5d:
							num = 186;
							iv.rt_b_Tf = mdlSulcolGlobals.rt_b_T[(int)Math.Round(a), num44] / 1000.0;
							goto IL_0f89;
							IL_0f89:
							num = 187;
							iv.rt_s_Tf = mdlSulcolGlobals.rt_s_T[(int)Math.Round(a), num44] / 1000.0;
							goto IL_0fb5;
							IL_0fb5:
							num = 188;
							iv.rt_ht_Tf = mdlSulcolGlobals.rt_ht_T[(int)Math.Round(a), num44] / 1000.0;
							goto IL_0fe1;
							IL_0fe1:
							num = 189;
							iv.beam_hgtf = num23;
							goto IL_0ff1;
							IL_0ff1:
							num = 190;
							num46 = 6.0;
							goto IL_1003;
							IL_1003:
							num = 191;
							num47 = num23 / 1000.0 + 0.1 + 0.15 + 0.2;
							goto IL_1036;
							IL_1036:
							num = 192;
							num25 = mdlPackingCalc.rho[iv.sm_mat_index_f] * 1000.0 * 2.0 * num47 * num46 / 1000.0 * iv.rt_anztr_f * Math.Pow(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0, 0.5);
							goto IL_10b0;
							IL_0c7e:
							num = 152;
							num39 = (short)unchecked(num39 + 1);
							goto IL_0c8c;
							IL_0a6c:
							num = 126;
							iv.heightsmf = num32 + iv.hg_Lamf;
							goto IL_0a81;
							IL_0a81:
							num = 127;
							num25 = 0.0;
							goto IL_10b0;
							IL_10b0:
							num = 194;
							iv.weightsmF = Conversions.ToDouble(Strings.Format(num15 + num33, "####0"));
							goto IL_10d7;
							IL_10d7:
							num = 195;
							iv.beam_weight = Conversions.ToDouble(Strings.Format(num25, "####0"));
							goto IL_10fb;
							IL_10fb:
							num = 196;
							if (num32 <= 90.0)
							{
								goto IL_110f;
							}
							goto IL_1126;
							IL_110f:
							num = 197;
							num48 = 2.0;
							goto IL_121e;
							IL_1126:
							num = 199;
							if (num32 <= 130.0)
							{
								goto IL_113a;
							}
							goto IL_1151;
							IL_113a:
							num = 200;
							num48 = 4.0;
							goto IL_121e;
							IL_1151:
							num = 202;
							if (num32 <= 180.0)
							{
								goto IL_1165;
							}
							goto IL_117c;
							IL_1165:
							num = 203;
							num48 = 6.0;
							goto IL_121e;
							IL_117c:
							num = 205;
							if (num32 > 180.0)
							{
								goto IL_1193;
							}
							goto IL_121e;
							IL_1193:
							num = 206;
							num48 = 0.0;
							goto IL_11a5;
							IL_11a5:
							num = 207;
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "ErrorMessage", new object[1] { mdlSulcolGlobals.note[48] }, null, null, OptimisticSet: false, RValueBase: true);
							goto IL_1201;
							IL_1201:
							num = 208;
							iv.GetSection().AddWarning(48, mdlSulcolGlobals.note[48]);
							goto IL_121e;
							IL_121e:
							num = 210;
							num18 = (short)Math.Round(num48);
							goto IL_122f;
							IL_122f:
							num = 211;
							num7 = num48;
							goto IL_123a;
							IL_123a:
							num = 214;
							if (num7 == 0.0)
							{
								goto IL_124e;
							}
							goto IL_1262;
							IL_124e:
							num = 215;
							num5 = 1.0;
							goto IL_12d8;
							IL_1262:
							num = 217;
							if (num7 == 2.0)
							{
								goto IL_1276;
							}
							goto IL_128a;
							end_IL_0000_3:
							break;
						}
						num = 229;
					}
					iv.stylesmf = Conversions.ToString((int)num17) + Conversions.ToString((int)num18) + "0";
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 5932;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void tragsystem(ref CInternalVars iv, ref InternalBase aInternal)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						tragsystem_NONE(ref iv);
						goto IL_0008;
					case 120:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0008;
								case 3:
									goto IL_0010;
								case 4:
									goto end_IL_0000_2;
								case 6:
									num = 6;
									modErrorHandling.ErrorHandler("Internal.Tragsystem");
									goto case 7;
								case 7:
									num = 7;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 5:
								case 8:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0010:
						num = 3;
						tragsystem_TE_TS(ref iv);
						break;
						IL_0008:
						num = 2;
						tragsystem_TERG_TK(ref iv);
						goto IL_0010;
						end_IL_0000_2:
						break;
					}
					num = 4;
					tragsystem_EMS_GIS(ref iv);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 120;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static void tragsystem_NONE(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) == 0)
			{
				iv.heightrtf = 0.0;
				iv.weightrtf = 0.0;
				iv.cost_total_rtf = 0.0;
			}
		}

		private static bool ValidateSupportInput(ref CInternalVars iv, ref InternalBase aInternal)
		{
			bool result = true;
			if (((Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLRT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0)) & (Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) != 0))
			{
				aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[49];
			}
			else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[49], TextCompare: false) == 0)
			{
				aInternal.InternalType.ErrorMessage = string.Empty;
			}
			if ((Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) == 0) & ((Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLRT", TextCompare: false) != 0)))
			{
				iv.rt_anztr_f = 0.0;
				switch (iv.sm_txt_f)
				{
				case "SLR":
				case "SLM":
				case "SK":
				case "SKT":
				case "SKP":
					aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[50];
					break;
				default:
					if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[50], TextCompare: false) == 0)
					{
						aInternal.InternalType.ErrorMessage = string.Empty;
					}
					break;
				}
			}
			else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[50], TextCompare: false) == 0)
			{
				aInternal.InternalType.ErrorMessage = string.Empty;
			}
			if ((Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) != 0) & (Operators.CompareString(iv.rt_mat_txt_f, "NONE", TextCompare: false) == 0) & !iv.NextSec().mixbed_f)
			{
				aInternal.Material.ErrorMessage = mdlSulcolGlobals.note[51];
			}
			else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[51], TextCompare: false) == 0)
			{
				aInternal.InternalType.ErrorMessage = string.Empty;
			}
			if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
			{
				if (iv.sk_hgtbm_f < iv.heightsmf + iv.liqdroff_diam_f)
				{
					aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[52];
				}
				else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[52], TextCompare: false) == 0)
				{
					aInternal.InternalType.ErrorMessage = string.Empty;
				}
			}
			else if (Operators.CompareString(aInternal.InternalType.ErrorMessage, mdlSulcolGlobals.note[52], TextCompare: false) == 0)
			{
				aInternal.InternalType.ErrorMessage = string.Empty;
			}
			if (iv.rt_index_f > -1)
			{
				if ((mdlSulcolGlobals.rtmindiam[iv.rt_index_f] > iv.diam * 1000.0) | (mdlSulcolGlobals.rtmaxdiam[iv.rt_index_f] < iv.diam * 1000.0))
				{
					aInternal.InternalType.WarningMessage = "Support system not useful for chosen diameter. Please choose one from the list.";
				}
				else if (Operators.CompareString(aInternal.InternalType.WarningMessage, "Support system not useful for chosen diameter. Please choose one from the list.", TextCompare: false) == 0)
				{
					aInternal.InternalType.WarningMessage = string.Empty;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		public static void tragsystem_EMS_GIS(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string rt_txt_f = default(string);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			Beam beam = default(Beam);
			double a = default(double);
			short num7 = default(short);
			short num8 = default(short);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							rt_txt_f = iv.rt_txt_f;
							goto IL_000c;
						case 1567:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_000c;
									case 5:
										goto IL_0032;
									case 6:
										goto IL_0056;
									case 7:
										goto IL_008b;
									case 8:
										goto IL_009a;
									case 9:
										goto IL_00b2;
									case 10:
									case 11:
										goto IL_00c6;
									case 12:
										goto IL_00df;
									case 13:
									case 14:
										goto IL_00f3;
									case 15:
										goto IL_010f;
									case 16:
										goto IL_0145;
									case 17:
										goto IL_016f;
									case 18:
										goto IL_0188;
									case 20:
										goto IL_01b9;
									case 21:
										goto IL_01bd;
									case 19:
									case 22:
									case 23:
										goto IL_01e2;
									case 24:
										goto IL_0204;
									case 26:
										goto IL_0215;
									case 27:
										goto IL_0223;
									case 25:
									case 28:
									case 29:
										goto IL_0232;
									case 30:
										goto IL_024b;
									case 31:
										goto IL_026d;
									case 32:
										goto IL_02bc;
									case 33:
										goto IL_02f2;
									case 34:
										goto IL_02fb;
									case 36:
									case 37:
										goto IL_0306;
									case 35:
									case 38:
										goto IL_031a;
									case 39:
										goto IL_0339;
									case 40:
										goto IL_034a;
									case 42:
										goto IL_035c;
									case 43:
										goto IL_036d;
									case 45:
										goto IL_037f;
									case 46:
										goto IL_0383;
									case 41:
									case 44:
									case 47:
									case 48:
										goto IL_0393;
									case 49:
										goto IL_03a9;
									case 50:
										goto IL_03b9;
									case 51:
										goto IL_03d1;
									case 52:
										goto IL_03e3;
									case 53:
									case 54:
									case 55:
										goto IL_03fb;
									case 56:
										goto IL_0417;
									case 57:
										goto IL_0427;
									case 58:
										goto IL_0439;
									case 59:
										goto IL_0451;
									case 60:
										goto IL_0469;
									case 61:
										goto IL_047f;
									case 62:
									case 63:
										goto IL_0493;
									case 64:
									case 65:
										goto end_IL_0000_2;
									case 68:
										num = 68;
										modErrorHandling.ErrorHandler("Internal.Tragsystem_EMS_GIS");
										goto case 69;
									case 69:
										num = 69;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 2:
									case 66:
									case 67:
									case 70:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_047f:
							num = 61;
							iv.beam_hgtf = 1200.0;
							goto IL_0493;
							IL_000c:
							num = 4;
							if (Operators.CompareString(rt_txt_f, "GIS", TextCompare: false) != 0 && Operators.CompareString(rt_txt_f, "EMS", TextCompare: false) != 0)
							{
								goto end_IL_0000_3;
							}
							goto IL_0032;
							IL_0493:
							num = 63;
							iv.sk_hgtbm_f = iv.beam_hgtf;
							break;
							IL_0032:
							num = 5;
							num5 = Math.Pow(iv.diam, 2.0) * (Math.PI / 4.0);
							goto IL_0056;
							IL_0056:
							num = 6;
							iv.weightrtf = (double)(short)Math.Round(num5 * 40.0) * (mdlPackingCalc.rho[iv.rt_mat_index_f] / 7.9);
							goto IL_008b;
							IL_008b:
							num = 7;
							iv.stylertf = "000";
							goto IL_009a;
							IL_009a:
							num = 8;
							if (Operators.CompareString(iv.rt_txt_f, "GIS", TextCompare: false) == 0)
							{
								goto IL_00b2;
							}
							goto IL_00c6;
							IL_00b2:
							num = 9;
							iv.heightrtf = 300.0;
							goto IL_00c6;
							IL_00c6:
							num = 11;
							if (Operators.CompareString(iv.rt_txt_f, "EMS", TextCompare: false) == 0)
							{
								goto IL_00df;
							}
							goto IL_00f3;
							IL_00df:
							num = 12;
							iv.heightrtf = 100.0;
							goto IL_00f3;
							IL_00f3:
							num = 14;
							iv.rt_anztr_f = unchecked(checked((long)Math.Round(iv.diam)) / 2);
							goto IL_010f;
							IL_010f:
							num = 15;
							num6 = iv.gew_total * 9.81 / (Math.PI / 4.0 * Math.Pow(iv.diam, 2.0));
							goto IL_0145;
							IL_0145:
							num = 16;
							iv.totalf = Conversions.ToDouble(Strings.Format(num6 / 1000.0, "##0.##"));
							goto IL_016f;
							IL_016f:
							num = 17;
							if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
							{
								goto IL_0188;
							}
							goto IL_01b9;
							IL_0188:
							num = 18;
							beam = new Beam(iv.diam, (num6 + 2000.0) / 1000.0, 110.0);
							goto IL_01e2;
							IL_01b9:
							num = 20;
							goto IL_01bd;
							IL_01bd:
							num = 21;
							beam = new Beam(iv.diam, num6 / 1000.0, 110.0);
							goto IL_01e2;
							IL_01e2:
							num = 23;
							if ((iv.rt_mat_index_f <= 5) | (iv.rt_mat_index_f >= 14))
							{
								goto IL_0204;
							}
							goto IL_0215;
							IL_0204:
							num = 24;
							a = 1.0;
							goto IL_0232;
							IL_0215:
							num = 26;
							if (iv.rt_mat_index_f == 6)
							{
								goto IL_0223;
							}
							goto IL_0232;
							IL_0223:
							num = 27;
							a = 0.0;
							goto IL_0232;
							IL_0232:
							num = 29;
							if (iv.rt_anztr_f != 0.0)
							{
								goto IL_024b;
							}
							goto IL_03fb;
							IL_024b:
							num = 30;
							num7 = (short)Math.Round(mdlSulcolGlobals.rt_J_Ti[(int)Math.Round(a)]);
							num8 = 0;
							goto IL_0311;
							IL_0311:
							if (num8 <= num7)
							{
								goto IL_026d;
							}
							goto IL_031a;
							IL_026d:
							num = 31;
							num9 = 4.0 * mdlSulcolGlobals.rt_J_T[(int)Math.Round(a), num8] * mdlPackingCalc.EModul[iv.rt_mat_index_f] * 48.0 * 0.0025 / 1000000000000.0;
							goto IL_02bc;
							IL_02bc:
							num = 32;
							num10 = Math.PI * Math.Pow(iv.diam, 3.0) * (iv.rt_anztr_f + 1.0);
							goto IL_02f2;
							IL_02f2:
							num = 33;
							num11 = num9 / num10;
							goto IL_02fb;
							IL_02fb:
							num = 34;
							if (!(num11 > num6))
							{
								goto IL_0306;
							}
							goto IL_031a;
							IL_031a:
							num = 38;
							iv.beam_hgtf = mdlSulcolGlobals.rt_ht_T[(int)Math.Round(a), num8];
							goto IL_0339;
							IL_0339:
							num = 39;
							if (num11 <= 5000.0)
							{
								goto IL_034a;
							}
							goto IL_035c;
							IL_034a:
							num = 40;
							iv.rt_bmtype_f = "BET5";
							goto IL_0393;
							IL_035c:
							num = 42;
							if (num11 <= 10000.0)
							{
								goto IL_036d;
							}
							goto IL_037f;
							IL_036d:
							num = 43;
							iv.rt_bmtype_f = "BET10";
							goto IL_0393;
							IL_037f:
							num = 45;
							goto IL_0383;
							IL_0383:
							num = 46;
							iv.rt_bmtype_f = "BET20";
							goto IL_0393;
							IL_0393:
							num = 48;
							if (iv.diam > 6.0)
							{
								goto IL_03a9;
							}
							goto IL_03fb;
							IL_03a9:
							num = 49;
							iv.rt_bmtype_f = "BL";
							goto IL_03b9;
							IL_03b9:
							num = 50;
							iv.beam_hgtf = (long)Math.Round(beam.BeamHeight);
							goto IL_03d1;
							IL_03d1:
							num = 51;
							iv.rt_anztr_f = beam.BeamQty;
							goto IL_03e3;
							IL_03e3:
							num = 52;
							iv.beam_weight = (long)Math.Round(beam.BeamWeight);
							goto IL_03fb;
							IL_0306:
							num = 37;
							num8 = (short)unchecked(num8 + 1);
							goto IL_0311;
							IL_03fb:
							num = 55;
							if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0)
							{
								break;
							}
							goto IL_0417;
							IL_0417:
							num = 56;
							iv.rt_bmtype_f = "BL";
							goto IL_0427;
							IL_0427:
							num = 57;
							iv.rt_anztr_f = beam.BeamQty;
							goto IL_0439;
							IL_0439:
							num = 58;
							iv.sk_anzbm_f = (short)Math.Round(iv.rt_anztr_f);
							goto IL_0451;
							IL_0451:
							num = 59;
							iv.beam_hgtf = (long)Math.Round(beam.BeamHeight);
							goto IL_0469;
							IL_0469:
							num = 60;
							if (iv.beam_hgtf < 700.0)
							{
								goto IL_047f;
							}
							goto IL_0493;
							end_IL_0000_2:
							break;
						}
						num = 65;
						iv.cost_total_rtf = Conversions.ToDouble(Strings.Format(1, "0.0"));
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1567;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void tragsystem_TE_TS(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string rt_txt_f2 = default(string);
			int num2 = default(int);
			int num3 = default(int);
			string rt_txt_f = default(string);
			double diam = default(double);
			double num5 = default(double);
			Beam beam = default(Beam);
			double diamf = default(double);
			double num6 = default(double);
			double diamf2 = default(double);
			short num7 = default(short);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double diamf3 = default(double);
			float num11 = default(float);
			short num12 = default(short);
			double num13 = default(double);
			double num14 = default(double);
			double num15 = default(double);
			double heightrtf = default(double);
			short num16 = default(short);
			short num17 = default(short);
			short num18 = default(short);
			double num19 = default(double);
			double num20 = default(double);
			double num21 = default(double);
			string rt_txt_f3 = default(string);
			double beam_hgtf = default(double);
			short num22 = default(short);
			short num23 = default(short);
			double num24 = default(double);
			double weightrtf = default(double);
			double beam_weight = default(double);
			double num25 = default(double);
			short num26 = default(short);
			double num27 = default(double);
			double tSBProfHeight = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							rt_txt_f2 = iv.rt_txt_f;
							goto IL_000c;
						case 5940:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_000c;
									case 5:
										goto IL_0068;
									case 6:
										goto IL_0074;
									case 7:
										goto IL_00a9;
									case 8:
										goto IL_00d2;
									case 9:
										goto IL_00ea;
									case 11:
										goto IL_011b;
									case 12:
										goto IL_011f;
									case 10:
									case 13:
									case 14:
										goto IL_0144;
									case 15:
										goto IL_0166;
									case 17:
									case 18:
										goto IL_0173;
									case 19:
										goto IL_0184;
									case 21:
										goto IL_0193;
									case 22:
										goto IL_01a4;
									case 24:
									case 25:
										goto IL_01cc;
									case 16:
									case 20:
									case 23:
									case 26:
									case 27:
										goto IL_01db;
									case 29:
									case 30:
										goto IL_01e8;
									case 31:
										goto IL_0206;
									case 33:
										goto IL_021a;
									case 34:
										goto IL_0238;
									case 36:
									case 37:
										goto IL_024c;
									case 40:
										goto IL_0260;
									case 41:
										goto IL_027c;
									case 43:
									case 44:
										goto IL_0289;
									case 45:
										goto IL_029a;
									case 47:
										goto IL_02ae;
									case 48:
										goto IL_02bf;
									case 50:
										goto IL_02d3;
									case 51:
										goto IL_02e4;
									case 53:
										goto IL_02f8;
									case 54:
										goto IL_0309;
									case 56:
										goto IL_031a;
									case 57:
										goto IL_032b;
									case 59:
										goto IL_033c;
									case 60:
										goto IL_034d;
									case 62:
									case 63:
										goto IL_035e;
									case 66:
										goto IL_036f;
									case 67:
										goto IL_0373;
									case 28:
									case 32:
									case 35:
									case 38:
									case 39:
									case 42:
									case 46:
									case 49:
									case 52:
									case 55:
									case 58:
									case 61:
									case 64:
									case 65:
									case 68:
									case 69:
										goto IL_0382;
									case 70:
										goto IL_038f;
									case 71:
										goto IL_039a;
									case 72:
										goto IL_03bb;
									case 73:
										goto IL_0425;
									case 74:
										goto IL_0453;
									case 75:
										goto IL_045d;
									case 77:
									case 78:
										goto IL_0467;
									case 76:
									case 79:
										goto IL_047b;
									case 80:
										goto IL_04ba;
									case 81:
										goto IL_04dc;
									case 82:
										goto IL_04e7;
									case 83:
										goto IL_04ee;
									case 84:
										goto IL_0558;
									case 85:
										goto IL_0586;
									case 86:
										goto IL_0590;
									case 87:
										goto IL_0598;
									case 89:
									case 90:
										goto IL_05a5;
									case 88:
									case 91:
									case 92:
									case 93:
										goto IL_05b8;
									case 94:
										goto IL_05ce;
									case 95:
									case 96:
										goto IL_05e7;
									case 97:
										goto IL_0611;
									case 98:
										goto IL_062a;
									case 99:
										goto IL_0637;
									case 100:
										goto IL_064d;
									case 101:
									case 102:
										goto IL_065e;
									case 103:
										goto IL_0680;
									case 105:
										goto IL_0689;
									case 106:
										goto IL_0697;
									case 104:
									case 107:
									case 108:
										goto IL_069e;
									case 109:
										goto IL_06ba;
									case 110:
										goto IL_06d3;
									case 111:
										goto IL_06ef;
									case 112:
										goto IL_0739;
									case 113:
										goto IL_0770;
									case 114:
										goto IL_077b;
									case 116:
									case 117:
										goto IL_0786;
									case 115:
									case 118:
										goto IL_079a;
									case 119:
										goto IL_07a3;
									case 120:
									case 121:
										goto IL_07aa;
									case 123:
									case 124:
										goto IL_07b7;
									case 125:
										goto IL_07f0;
									case 126:
										goto IL_0806;
									case 128:
										goto IL_081b;
									case 129:
										goto IL_0822;
									case 130:
										goto IL_0836;
									case 132:
										goto IL_084b;
									case 133:
										goto IL_085f;
									case 135:
										goto IL_0874;
									case 136:
										goto IL_087b;
									case 131:
									case 134:
									case 137:
									case 138:
										goto IL_088e;
									case 141:
									case 142:
										goto IL_08a3;
									case 143:
										goto IL_08b7;
									case 145:
										goto IL_08cc;
									case 146:
										goto IL_08e0;
									case 148:
										goto IL_08f5;
									case 149:
										goto IL_08fc;
									case 122:
									case 127:
									case 139:
									case 140:
									case 144:
									case 147:
									case 150:
									case 151:
									case 152:
										goto IL_090f;
									case 153:
										goto IL_0928;
									case 155:
										goto IL_0940;
									case 156:
										goto IL_0947;
									case 154:
									case 157:
									case 158:
										goto IL_095e;
									case 160:
										goto IL_0973;
									case 161:
										goto IL_097a;
									case 162:
										goto IL_098d;
									case 165:
										goto IL_09a9;
									case 166:
										goto IL_09c8;
									case 167:
										goto IL_09db;
									case 168:
										goto IL_09ee;
									case 169:
										goto IL_0a03;
									case 170:
										goto IL_0a13;
									case 172:
										goto IL_0a2e;
									case 173:
										goto IL_0a35;
									case 174:
										goto IL_0a45;
									case 175:
										goto IL_0a60;
									case 176:
										goto IL_0a79;
									case 177:
									case 178:
										goto IL_0a90;
									case 179:
										goto IL_0aa5;
									case 159:
									case 163:
									case 164:
									case 171:
									case 180:
									case 181:
									case 182:
										goto IL_0abb;
									case 183:
										goto IL_0ad9;
									case 184:
										goto IL_0af2;
									case 186:
										goto IL_0afe;
									case 187:
										goto IL_0b05;
									case 190:
										goto IL_0b11;
									case 191:
										goto IL_0b18;
									case 185:
									case 188:
									case 189:
									case 192:
									case 193:
										goto IL_0b22;
									case 194:
										goto IL_0b3e;
									case 195:
									case 196:
										goto IL_0b48;
									case 197:
										goto IL_0b7a;
									case 198:
										goto IL_0b9a;
									case 199:
										goto IL_0c10;
									case 200:
										goto IL_0c35;
									case 201:
										goto IL_0c97;
									case 202:
										goto IL_0cb0;
									case 203:
									case 204:
									case 205:
										goto IL_0cc6;
									case 206:
										goto IL_0ce2;
									case 207:
										goto IL_0cfb;
									case 209:
										goto IL_0d1c;
									case 210:
										goto IL_0d23;
									case 213:
										goto IL_0d73;
									case 214:
										goto IL_0d7a;
									case 208:
									case 211:
									case 212:
									case 215:
									case 216:
										goto IL_0d8c;
									case 217:
										goto IL_0dc3;
									case 218:
									case 219:
										goto IL_0dd9;
									case 220:
										goto IL_0de9;
									case 221:
										goto IL_0df9;
									case 223:
									case 224:
										goto IL_0e15;
									case 225:
										goto IL_0e29;
									case 227:
										goto IL_0e38;
									case 228:
										goto IL_0e4c;
									case 230:
										goto IL_0e5b;
									case 231:
										goto IL_0e6f;
									case 233:
										goto IL_0e7b;
									case 234:
										goto IL_0e8f;
									case 236:
										goto IL_0e9b;
									case 237:
										goto IL_0eaf;
									case 239:
										goto IL_0ebb;
									case 240:
										goto IL_0ecf;
									case 242:
										goto IL_0edb;
									case 243:
										goto IL_0eef;
									case 222:
									case 226:
									case 229:
									case 232:
									case 235:
									case 238:
									case 241:
									case 244:
									case 245:
										goto IL_0efa;
									case 247:
									case 248:
										goto IL_0f16;
									case 249:
										goto IL_0f2a;
									case 251:
										goto IL_0f41;
									case 252:
										goto IL_0f55;
									case 254:
										goto IL_0f6c;
									case 255:
										goto IL_0f80;
									case 257:
										goto IL_0f97;
									case 258:
										goto IL_0fab;
									case 260:
										goto IL_0fbf;
									case 261:
										goto IL_0fd3;
									case 263:
										goto IL_0fe7;
									case 264:
										goto IL_0ffb;
									case 266:
										goto IL_100f;
									case 267:
										goto IL_1023;
									case 246:
									case 250:
									case 253:
									case 256:
									case 259:
									case 262:
									case 265:
									case 268:
									case 269:
										goto IL_1035;
									case 270:
										goto IL_105a;
									case 271:
										goto IL_1073;
									case 272:
										goto IL_1083;
									case 274:
									case 275:
										goto IL_1092;
									case 276:
										goto IL_10a6;
									case 278:
										goto IL_10ba;
									case 279:
										goto IL_10ce;
									case 273:
									case 277:
									case 280:
									case 281:
									case 282:
										goto IL_10e0;
									case 283:
										goto IL_10f0;
									case 284:
									case 285:
									case 286:
										goto IL_1105;
									case 288:
									case 290:
										goto IL_1128;
									case 292:
									case 293:
										goto IL_113c;
									case 295:
									case 296:
										goto IL_1150;
									case 287:
									case 291:
									case 294:
									case 297:
									case 298:
										goto IL_1162;
									case 299:
										goto IL_1188;
									case 301:
									case 302:
										goto IL_1198;
									case 303:
										goto IL_11bf;
									case 305:
									case 306:
										goto end_IL_0000_2;
									case 310:
										num = 310;
										modErrorHandling.ErrorHandler("Internal.Tragsystem_TE_TS");
										goto case 311;
									case 311:
										num = 311;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 2:
									case 300:
									case 304:
									case 307:
									case 308:
									case 309:
									case 312:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_1198:
							num = 302;
							if (Operators.CompareString(rt_txt_f, "TS", TextCompare: false) != 0 && Operators.CompareString(rt_txt_f, "TE", TextCompare: false) != 0)
							{
								break;
							}
							goto IL_11bf;
							IL_000c:
							num = 4;
							switch (rt_txt_f2)
							{
							case "TEB":
							case "TSB":
							case "TE":
							case "TS":
							case "TSBD":
								break;
							default:
								goto end_IL_0000_3;
							}
							goto IL_0068;
							IL_0068:
							num = 5;
							diam = iv.diam;
							goto IL_0074;
							IL_0074:
							num = 6;
							num5 = iv.gew_total * 9.81 / (Math.PI / 4.0 * Math.Pow(iv.diam, 2.0));
							goto IL_00a9;
							IL_00a9:
							num = 7;
							iv.totalf = Conversions.ToDouble(Strings.Format(num5 / 1000.0, "##0.##"));
							goto IL_00d2;
							IL_00d2:
							num = 8;
							if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
							{
								goto IL_00ea;
							}
							goto IL_011b;
							IL_00ea:
							num = 9;
							beam = new Beam(iv.diam, (num5 + 2000.0) / 1000.0, 110.0);
							goto IL_0144;
							IL_011b:
							num = 11;
							goto IL_011f;
							IL_011f:
							num = 12;
							beam = new Beam(iv.diam, num5 / 1000.0, 110.0);
							goto IL_0144;
							IL_0144:
							num = 14;
							if (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0)
							{
								goto IL_0166;
							}
							goto IL_0260;
							IL_0166:
							num = 15;
							diamf = iv.diamf;
							goto IL_0173;
							IL_0173:
							num = 18;
							if (diamf > 6.0)
							{
								goto IL_0184;
							}
							goto IL_0193;
							IL_0184:
							num = 19;
							num6 = beam.BeamQty;
							goto IL_01db;
							IL_0193:
							num = 21;
							if (diamf > 4.0)
							{
								goto IL_01a4;
							}
							goto IL_01cc;
							IL_01a4:
							num = 22;
							num6 = Conversion.Int((iv.diamf + 0.5) / 4.0);
							goto IL_01db;
							IL_01cc:
							num = 25;
							num6 = 0.0;
							goto IL_01db;
							IL_01db:
							num = 27;
							diamf2 = iv.diamf;
							goto IL_01e8;
							IL_01e8:
							num = 30;
							if (diamf2 >= 0.25 && diamf2 <= 1.0)
							{
								goto IL_0206;
							}
							goto IL_021a;
							IL_0467:
							num = 78;
							num7 = (short)unchecked(num7 + 1);
							goto IL_0472;
							IL_0206:
							num = 31;
							num8 = 0.0;
							goto IL_0382;
							IL_021a:
							num = 33;
							if (diamf2 >= 1.001 && diamf2 <= 2.0)
							{
								goto IL_0238;
							}
							goto IL_024c;
							IL_11bf:
							num = 303;
							iv.cost_total_rtf = Conversions.ToDouble(Strings.Format(num9 * num10, "0.0"));
							goto end_IL_0000_3;
							IL_0238:
							num = 34;
							num8 = 2.0;
							goto IL_0382;
							IL_024c:
							num = 37;
							num8 = 3.0;
							goto IL_0382;
							IL_0260:
							num = 40;
							if (Operators.CompareString(iv.rt_txt_f, "TS", TextCompare: false) == 0)
							{
								goto IL_027c;
							}
							goto IL_036f;
							IL_027c:
							num = 41;
							diamf3 = iv.diamf;
							goto IL_0289;
							IL_0289:
							num = 44;
							if (diamf3 > 12.0)
							{
								goto IL_029a;
							}
							goto IL_02ae;
							IL_029a:
							num = 45;
							num6 = 10.0;
							goto IL_0382;
							IL_02ae:
							num = 47;
							if (diamf3 > 10.0)
							{
								goto IL_02bf;
							}
							goto IL_02d3;
							IL_02bf:
							num = 48;
							num6 = 8.0;
							goto IL_0382;
							IL_02d3:
							num = 50;
							if (diamf3 > 6.5)
							{
								goto IL_02e4;
							}
							goto IL_02f8;
							IL_02e4:
							num = 51;
							num6 = 6.0;
							goto IL_0382;
							IL_02f8:
							num = 53;
							if (diamf3 > 5.0)
							{
								goto IL_0309;
							}
							goto IL_031a;
							IL_0309:
							num = 54;
							num6 = 4.0;
							goto IL_0382;
							IL_031a:
							num = 56;
							if (diamf3 > 2.5)
							{
								goto IL_032b;
							}
							goto IL_033c;
							IL_032b:
							num = 57;
							num6 = 2.0;
							goto IL_0382;
							IL_033c:
							num = 59;
							if (diamf3 > 0.9)
							{
								goto IL_034d;
							}
							goto IL_035e;
							IL_034d:
							num = 60;
							num6 = 1.0;
							goto IL_0382;
							IL_035e:
							num = 63;
							num6 = 0.0;
							goto IL_0382;
							IL_036f:
							num = 66;
							goto IL_0373;
							IL_0373:
							num = 67;
							num6 = 0.0;
							goto IL_0382;
							IL_0382:
							num = 69;
							iv.rt_anztr_f = num6;
							goto IL_038f;
							IL_038f:
							num = 70;
							num11 = 2f;
							goto IL_039a;
							IL_039a:
							num = 71;
							num12 = (short)Math.Round(mdlSulcolGlobals.rt_J_Si[iv.rt_index_f]);
							num7 = 0;
							goto IL_0472;
							IL_0472:
							if (num7 <= num12)
							{
								goto IL_03bb;
							}
							goto IL_047b;
							IL_03bb:
							num = 72;
							num13 = 4.0 * mdlSulcolGlobals.rt_J_S[iv.rt_index_f, num7] * mdlPackingCalc.EModul[iv.rt_mat_index_f] * 48.0 * 0.0025 * Math.Pow(num6 + 1.0, 4.0) / 1000000000000.0;
							goto IL_0425;
							IL_0425:
							num = 73;
							num14 = Math.PI * Math.Pow(diam, 3.0) * mdlSulcolGlobals.a_Rost[iv.rt_index_f];
							goto IL_0453;
							IL_0453:
							num = 74;
							num15 = num13 / num14;
							goto IL_045d;
							IL_045d:
							num = 75;
							if (!(num15 > num5))
							{
								goto IL_0467;
							}
							goto IL_047b;
							IL_047b:
							num = 79;
							if (unchecked(((num5 > num15) | ((double)num7 > mdlSulcolGlobals.rt_J_Si[iv.rt_index_f] - 1.0)) || (double)num7 > num8 || num5 > 12000.0))
							{
								goto IL_04ba;
							}
							goto IL_05b8;
							IL_04ba:
							num = 80;
							if (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0)
							{
								goto IL_04dc;
							}
							goto IL_05b8;
							IL_04dc:
							num = 81;
							num11 = 3f;
							goto IL_04e7;
							IL_04e7:
							num = 82;
							num7 = 4;
							goto IL_04ee;
							IL_04ee:
							num = 83;
							num13 = 4.0 * mdlSulcolGlobals.rt_J_S[iv.rt_index_f, num7] * mdlPackingCalc.EModul[iv.rt_mat_index_f] * 48.0 * 0.0025 * Math.Pow(num6 + 1.0, 4.0) / 1000000000000.0;
							goto IL_0558;
							IL_0558:
							num = 84;
							num14 = Math.PI * Math.Pow(diam, 3.0) * mdlSulcolGlobals.a_Rost[iv.rt_index_f];
							goto IL_0586;
							IL_0586:
							num = 85;
							num15 = num13 / num14;
							goto IL_0590;
							IL_0590:
							num = 86;
							if (num15 > num5)
							{
								goto IL_0598;
							}
							goto IL_05a5;
							IL_0598:
							num = 87;
							num7 = (short)(num7 - 4);
							goto IL_05b8;
							IL_05a5:
							num = 90;
							num7 = (short)unchecked(num7 + 1);
							if (num7 <= 7)
							{
								goto IL_04ee;
							}
							goto IL_05b8;
							IL_05b8:
							num = 93;
							if ((double)num7 > mdlSulcolGlobals.rt_J_Si[iv.rt_index_f])
							{
								goto IL_05ce;
							}
							goto IL_05e7;
							IL_05ce:
							num = 94;
							num7 = (short)Math.Round(mdlSulcolGlobals.rt_J_Si[iv.rt_index_f]);
							goto IL_05e7;
							IL_05e7:
							num = 96;
							iv.maxloadrtf = Conversions.ToDouble(Strings.Format(num15 / 1000.0, "##0.##"));
							goto IL_0611;
							IL_0611:
							num = 97;
							heightrtf = mdlSulcolGlobals.rt_hg_S[iv.rt_index_f, num7];
							goto IL_062a;
							IL_062a:
							num = 98;
							iv.heightrtf = heightrtf;
							goto IL_0637;
							IL_0637:
							num = 99;
							if (iv.diamf > 6.0)
							{
								goto IL_064d;
							}
							goto IL_065e;
							IL_064d:
							num = 100;
							iv.heightrtf = beam.TSBProfHeight;
							goto IL_065e;
							IL_065e:
							num = 102;
							if ((iv.rt_mat_index_f <= 5) | (iv.rt_mat_index_f >= 14))
							{
								goto IL_0680;
							}
							goto IL_0689;
							IL_0680:
							num = 103;
							num16 = 1;
							goto IL_069e;
							IL_0689:
							num = 105;
							if (iv.rt_mat_index_f == 6)
							{
								goto IL_0697;
							}
							goto IL_069e;
							IL_0697:
							num = 106;
							num16 = 0;
							goto IL_069e;
							IL_069e:
							num = 108;
							if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0)
							{
								goto IL_06ba;
							}
							goto IL_09a9;
							IL_06ba:
							num = 109;
							if (iv.rt_anztr_f != 0.0)
							{
								goto IL_06d3;
							}
							goto IL_0973;
							IL_06d3:
							num = 110;
							num17 = (short)Math.Round(mdlSulcolGlobals.rt_J_Ti[num16]);
							num18 = 0;
							goto IL_0791;
							IL_0791:
							if (num18 <= num17)
							{
								goto IL_06ef;
							}
							goto IL_079a;
							IL_06ef:
							num = 111;
							num19 = 4.0 * mdlSulcolGlobals.rt_J_T[num16, num18] * mdlPackingCalc.EModul[iv.rt_mat_index_f] * 48.0 * 0.0025 / 1000000000000.0;
							goto IL_0739;
							IL_0739:
							num = 112;
							num20 = Math.PI * Math.Pow(iv.diam, 3.0) * (iv.rt_anztr_f + 1.0);
							goto IL_0770;
							IL_0770:
							num = 113;
							num21 = num19 / num20;
							goto IL_077b;
							IL_077b:
							num = 114;
							if (!(num21 > num5))
							{
								goto IL_0786;
							}
							goto IL_079a;
							IL_079a:
							num = 118;
							if (num18 > 8)
							{
								goto IL_07a3;
							}
							goto IL_07aa;
							IL_07a3:
							num = 119;
							num18 = 8;
							goto IL_07aa;
							IL_07aa:
							num = 121;
							rt_txt_f3 = iv.rt_txt_f;
							goto IL_07b7;
							IL_07b7:
							num = 124;
							switch (rt_txt_f3)
							{
							case "TEB":
							case "TSB":
							case "TSBD":
								break;
							default:
								goto IL_08a3;
							}
							goto IL_07f0;
							IL_08a3:
							num = 142;
							if (num21 <= 5000.0)
							{
								goto IL_08b7;
							}
							goto IL_08cc;
							IL_08b7:
							num = 143;
							iv.rt_bmtype_f = "BET5";
							goto IL_090f;
							IL_08cc:
							num = 145;
							if (num21 <= 10000.0)
							{
								goto IL_08e0;
							}
							goto IL_08f5;
							IL_08e0:
							num = 146;
							iv.rt_bmtype_f = "BET10";
							goto IL_090f;
							IL_08f5:
							num = 148;
							goto IL_08fc;
							IL_08fc:
							num = 149;
							iv.rt_bmtype_f = "BET20";
							goto IL_090f;
							IL_07f0:
							num = 125;
							if (iv.diamf > 6.0)
							{
								goto IL_0806;
							}
							goto IL_081b;
							IL_0806:
							num = 126;
							iv.rt_bmtype_f = "BL";
							goto IL_090f;
							IL_081b:
							num = 128;
							goto IL_0822;
							IL_0822:
							num = 129;
							if (num21 <= 5000.0)
							{
								goto IL_0836;
							}
							goto IL_084b;
							IL_0836:
							num = 130;
							iv.rt_bmtype_f = "BEB5";
							goto IL_088e;
							IL_084b:
							num = 132;
							if (num21 <= 10000.0)
							{
								goto IL_085f;
							}
							goto IL_0874;
							IL_085f:
							num = 133;
							iv.rt_bmtype_f = "BEB10";
							goto IL_088e;
							IL_0874:
							num = 135;
							goto IL_087b;
							IL_087b:
							num = 136;
							iv.rt_bmtype_f = "BEB20";
							goto IL_088e;
							IL_088e:
							num = 138;
							iv.rt_bmtype_f = "BEB";
							goto IL_090f;
							IL_090f:
							num = 152;
							if (iv.diamf > 6.0)
							{
								goto IL_0928;
							}
							goto IL_0940;
							IL_0928:
							num = 153;
							beam_hgtf = (long)Math.Round(beam.BeamHeight);
							goto IL_095e;
							IL_0940:
							num = 155;
							goto IL_0947;
							IL_0947:
							num = 156;
							beam_hgtf = mdlSulcolGlobals.rt_ht_T[num16, num18];
							goto IL_095e;
							IL_095e:
							num = 158;
							iv.beam_hgtf = beam_hgtf;
							goto IL_0abb;
							IL_0786:
							num = 117;
							num18 = (short)unchecked(num18 + 1);
							goto IL_0791;
							IL_0973:
							num = 160;
							goto IL_097a;
							IL_097a:
							num = 161;
							iv.rt_bmtype_f = " ";
							goto IL_098d;
							IL_098d:
							num = 162;
							iv.beam_hgtf = 0.0;
							goto IL_0abb;
							IL_09a9:
							num = 165;
							if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
							{
								goto IL_09c8;
							}
							goto IL_0abb;
							IL_09c8:
							num = 166;
							iv.rt_bmtype_f = "BL";
							goto IL_09db;
							IL_09db:
							num = 167;
							if (num6 == (double)iv.sk_anzbm_f)
							{
								goto IL_09ee;
							}
							goto IL_0a2e;
							IL_09ee:
							num = 168;
							iv.beam_hgtf = iv.sk_hgtbm_f;
							goto IL_0a03;
							IL_0a03:
							num = 169;
							iv.heightrtf = heightrtf;
							goto IL_0a13;
							IL_0a13:
							num = 170;
							iv.rt_anztr_f = iv.sk_anzbm_f;
							goto IL_0abb;
							IL_0a2e:
							num = 172;
							goto IL_0a35;
							IL_0a35:
							num = 173;
							iv.heightrtf = heightrtf;
							goto IL_0a45;
							IL_0a45:
							num = 174;
							iv.beam_hgtf = (long)Math.Round(beam.BeamHeight);
							goto IL_0a60;
							IL_0a60:
							num = 175;
							if (iv.beam_hgtf < 700.0)
							{
								goto IL_0a79;
							}
							goto IL_0a90;
							IL_0a79:
							num = 176;
							iv.beam_hgtf = 1200.0;
							goto IL_0a90;
							IL_0a90:
							num = 178;
							iv.sk_hgtbm_f = iv.beam_hgtf;
							goto IL_0aa5;
							IL_0aa5:
							num = 179;
							iv.sk_anzbm_f = (short)Math.Round(num6);
							goto IL_0abb;
							IL_0abb:
							num = 182;
							if ((iv.rt_index_f == 2) | (iv.rt_index_f == 3))
							{
								goto IL_0ad9;
							}
							goto IL_0b11;
							IL_0ad9:
							num = 183;
							if (iv.ipf == 2.0)
							{
								goto IL_0af2;
							}
							goto IL_0afe;
							IL_0af2:
							num = 184;
							num22 = 4;
							goto IL_0b22;
							IL_0afe:
							num = 186;
							goto IL_0b05;
							IL_0b05:
							num = 187;
							num22 = 2;
							goto IL_0b22;
							IL_0b11:
							num = 190;
							goto IL_0b18;
							IL_0b18:
							num = 191;
							num22 = 0;
							goto IL_0b22;
							IL_0b22:
							num = 193;
							if (Operators.CompareString(iv.rt_txt_f, "TSBD", TextCompare: false) == 0)
							{
								goto IL_0b3e;
							}
							goto IL_0b48;
							IL_0b3e:
							num = 194;
							num22 = 2;
							goto IL_0b48;
							IL_0b48:
							num = 196;
							num23 = (short)Math.Round(Conversion.Int(iv.diam / mdlSulcolGlobals.a_Rost[iv.rt_index_f]) + 1.0);
							goto IL_0b7a;
							IL_0b7a:
							num = 197;
							num24 = 1.0 + (double)num22 / 10.0;
							goto IL_0b9a;
							IL_0b9a:
							num = 198;
							weightrtf = (double)(2 * num23) * (mdlSulcolGlobals.rt_b_S[iv.rt_index_f, num7] / 1000.0) * (mdlSulcolGlobals.rt_hg_S[iv.rt_index_f, num7] / 1000.0) * iv.diam_av * (mdlPackingCalc.rho[iv.rt_mat_index_f] * 1000.0) * num24 * 1.25;
							goto IL_0c10;
							IL_0c10:
							num = 199;
							if (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0)
							{
								goto IL_0c35;
							}
							goto IL_0cc6;
							IL_0c35:
							num = 200;
							weightrtf = (double)((float)(2 * num23) * (num11 / 1000f)) * (mdlSulcolGlobals.rt_hg_S[iv.rt_index_f, num7] / 1000.0) * iv.diam_av * (mdlPackingCalc.rho[iv.rt_mat_index_f] * 1000.0) * num24 * 1.25;
							goto IL_0c97;
							IL_0c97:
							num = 201;
							if (iv.diamf > 6.0)
							{
								goto IL_0cb0;
							}
							goto IL_0cc6;
							IL_0cb0:
							num = 202;
							weightrtf = (long)Math.Round(beam.WeightTsb);
							goto IL_0cc6;
							IL_0cc6:
							num = 205;
							if (iv.rt_anztr_f != 0.0)
							{
								goto IL_0ce2;
							}
							goto IL_0d73;
							IL_0ce2:
							num = 206;
							if (iv.rt_anztr_f == 1.0)
							{
								goto IL_0cfb;
							}
							goto IL_0d1c;
							IL_0cfb:
							num = 207;
							beam_weight = iv.diam * mdlSulcolGlobals.rt_m_T[num16, num18];
							goto IL_0d8c;
							IL_0d1c:
							num = 209;
							goto IL_0d23;
							IL_0d23:
							num = 210;
							beam_weight = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * mdlSulcolGlobals.rt_m_T[num16, num18] * iv.rt_anztr_f;
							goto IL_0d8c;
							IL_0d73:
							num = 213;
							goto IL_0d7a;
							IL_0d7a:
							num = 214;
							beam_weight = 0.0;
							goto IL_0d8c;
							IL_0d8c:
							num = 216;
							if ((iv.diamf > 6.0) & (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0))
							{
								goto IL_0dc3;
							}
							goto IL_0dd9;
							IL_0dc3:
							num = 217;
							beam_weight = (long)Math.Round(beam.BeamWeight);
							goto IL_0dd9;
							IL_0dd9:
							num = 219;
							iv.weightrtf = weightrtf;
							goto IL_0de9;
							IL_0de9:
							num = 220;
							iv.beam_weight = beam_weight;
							goto IL_0df9;
							IL_0df9:
							num = 221;
							num25 = mdlSulcolGlobals.rt_hg_S[iv.rt_index_f, num7];
							goto IL_0e15;
							IL_0e15:
							num = 224;
							if (num25 == 40.0)
							{
								goto IL_0e29;
							}
							goto IL_0e38;
							IL_0e29:
							num = 225;
							num26 = 2;
							goto IL_0efa;
							IL_0e38:
							num = 227;
							if (num25 == 60.0)
							{
								goto IL_0e4c;
							}
							goto IL_0e5b;
							IL_0e4c:
							num = 228;
							num26 = 3;
							goto IL_0efa;
							IL_0e5b:
							num = 230;
							if (num25 == 70.0)
							{
								goto IL_0e6f;
							}
							goto IL_0e7b;
							IL_0e6f:
							num = 231;
							num26 = 4;
							goto IL_0efa;
							IL_0e7b:
							num = 233;
							if (num25 == 80.0)
							{
								goto IL_0e8f;
							}
							goto IL_0e9b;
							IL_0e8f:
							num = 234;
							num26 = 5;
							goto IL_0efa;
							IL_0e9b:
							num = 236;
							if (num25 == 150.0)
							{
								goto IL_0eaf;
							}
							goto IL_0ebb;
							IL_0eaf:
							num = 237;
							num26 = 7;
							goto IL_0efa;
							IL_0ebb:
							num = 239;
							if (num25 == 185.0)
							{
								goto IL_0ecf;
							}
							goto IL_0edb;
							IL_0ecf:
							num = 240;
							num26 = 8;
							goto IL_0efa;
							IL_0edb:
							num = 242;
							if (num25 == 250.0)
							{
								goto IL_0eef;
							}
							goto IL_0efa;
							IL_0eef:
							num = 243;
							num26 = 9;
							goto IL_0efa;
							IL_0efa:
							num = 245;
							num27 = mdlSulcolGlobals.rt_hg_S[iv.rt_index_f, num7];
							goto IL_0f16;
							IL_0f16:
							num = 248;
							if (num27 == 40.0)
							{
								goto IL_0f2a;
							}
							goto IL_0f41;
							IL_0f2a:
							num = 249;
							num9 = 1.0;
							goto IL_1035;
							IL_0f41:
							num = 251;
							if (num27 == 60.0)
							{
								goto IL_0f55;
							}
							goto IL_0f6c;
							IL_0f55:
							num = 252;
							num9 = 1.1;
							goto IL_1035;
							IL_0f6c:
							num = 254;
							if (num27 == 70.0)
							{
								goto IL_0f80;
							}
							goto IL_0f97;
							IL_0f80:
							num = 255;
							num9 = 1.0;
							goto IL_1035;
							IL_0f97:
							num = 257;
							if (num27 == 80.0)
							{
								goto IL_0fab;
							}
							goto IL_0fbf;
							IL_0fab:
							num = 258;
							num9 = 1.2;
							goto IL_1035;
							IL_0fbf:
							num = 260;
							if (num27 == 150.0)
							{
								goto IL_0fd3;
							}
							goto IL_0fe7;
							IL_0fd3:
							num = 261;
							num9 = 1.1;
							goto IL_1035;
							IL_0fe7:
							num = 263;
							if (num27 == 185.0)
							{
								goto IL_0ffb;
							}
							goto IL_100f;
							IL_0ffb:
							num = 264;
							num9 = 1.1;
							goto IL_1035;
							IL_100f:
							num = 266;
							if (num27 == 250.0)
							{
								goto IL_1023;
							}
							goto IL_1035;
							IL_1023:
							num = 267;
							num9 = 1.2;
							goto IL_1035;
							IL_1035:
							num = 269;
							if (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0)
							{
								goto IL_105a;
							}
							goto IL_1105;
							IL_105a:
							num = 270;
							if (iv.diamf > 6.0)
							{
								goto IL_1073;
							}
							goto IL_10e0;
							IL_1073:
							num = 271;
							num11 = (float)beam.TSBsheetThickness;
							goto IL_1083;
							IL_1083:
							num = 272;
							tSBProfHeight = beam.TSBProfHeight;
							goto IL_1092;
							IL_1092:
							num = 275;
							if (tSBProfHeight < 190.0)
							{
								goto IL_10a6;
							}
							goto IL_10ba;
							IL_10a6:
							num = 276;
							num9 = 1.1;
							goto IL_10e0;
							IL_10ba:
							num = 278;
							if (tSBProfHeight < 300.0)
							{
								goto IL_10ce;
							}
							goto IL_10e0;
							IL_10ce:
							num = 279;
							num9 = 1.2;
							goto IL_10e0;
							IL_10e0:
							num = 282;
							if (num11 == 3f)
							{
								goto IL_10f0;
							}
							goto IL_1105;
							IL_10f0:
							num = 283;
							num9 *= 1.1;
							goto IL_1105;
							IL_1105:
							num = 286;
							switch (0)
							{
							case 0:
								break;
							case 2:
								goto IL_113c;
							case 4:
								goto IL_1150;
							default:
								goto IL_1162;
							}
							goto IL_1128;
							IL_1150:
							num = 296;
							num10 = 1.2;
							goto IL_1162;
							IL_113c:
							num = 293;
							num10 = 1.0;
							goto IL_1162;
							IL_1128:
							num = 290;
							num10 = 0.83;
							goto IL_1162;
							IL_1162:
							num = 298;
							iv.stylertf = unchecked(Conversions.ToString((int)num26) + Conversions.ToString((int)num22)) + "0";
							goto IL_1188;
							IL_1188:
							num = 299;
							rt_txt_f = iv.rt_txt_f;
							goto IL_1198;
							end_IL_0000_2:
							break;
						}
						num = 306;
						iv.cost_total_rtf = Conversions.ToDouble(Strings.Format(num9, "0.0"));
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 5940;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void tragsystem_TERG_TK(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string rt_txt_f = default(string);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			string rt_txt_f2 = default(string);
			double a = default(double);
			double num6 = default(double);
			double num7 = default(double);
			double a2 = default(double);
			string rt_mat_txt_f = default(string);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			string rt_mat_txt_f2 = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							rt_txt_f = iv.rt_txt_f;
							goto IL_000c;
						case 2326:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_000c;
									case 5:
										goto IL_0056;
									case 7:
									case 8:
										goto IL_0062;
									case 9:
										goto IL_0078;
									case 10:
										goto IL_008c;
									case 11:
										goto IL_009b;
									case 12:
										goto IL_00aa;
									case 13:
										goto IL_00c0;
									case 15:
										goto IL_00d1;
									case 16:
										goto IL_00d5;
									case 14:
									case 17:
									case 18:
										goto IL_00e4;
									case 19:
										goto IL_00f2;
									case 20:
										goto IL_0148;
									case 22:
										goto IL_015c;
									case 23:
										goto IL_0173;
									case 24:
										goto IL_0187;
									case 25:
										goto IL_0196;
									case 26:
										goto IL_01a5;
									case 27:
										goto IL_01bb;
									case 29:
										goto IL_01cc;
									case 30:
										goto IL_01d0;
									case 28:
									case 31:
									case 32:
										goto IL_01df;
									case 33:
										goto IL_01ed;
									case 34:
										goto IL_0243;
									case 36:
										goto IL_0257;
									case 37:
										goto IL_026e;
									case 39:
									case 40:
										goto IL_027b;
									case 41:
										goto IL_028f;
									case 42:
										goto IL_029e;
									case 44:
										goto IL_02af;
									case 45:
										goto IL_02c3;
									case 46:
										goto IL_02d2;
									case 48:
										goto IL_02e3;
									case 49:
										goto IL_02f7;
									case 50:
										goto IL_0306;
									case 38:
									case 43:
									case 47:
									case 51:
									case 52:
										goto IL_0315;
									case 53:
										goto IL_0331;
									case 54:
										goto IL_033d;
									case 55:
										goto IL_0351;
									case 56:
										goto IL_037d;
									case 57:
									case 58:
										goto IL_03a7;
									case 59:
										goto IL_03c3;
									case 60:
										goto IL_045f;
									case 61:
										goto IL_047d;
									case 62:
										goto IL_0488;
									case 63:
										goto IL_049e;
									case 64:
										goto IL_04b2;
									case 66:
										goto IL_04c6;
									case 67:
										goto IL_04ca;
									case 70:
										goto IL_04db;
									case 71:
										goto IL_04df;
									case 72:
										goto IL_04f5;
									case 73:
										goto IL_0509;
									case 75:
										goto IL_051a;
									case 76:
										goto IL_051e;
									case 77:
										goto IL_053f;
									case 65:
									case 68:
									case 69:
									case 74:
									case 78:
									case 79:
									case 80:
										goto IL_054e;
									case 81:
										goto IL_0580;
									case 83:
										goto IL_05c1;
									case 84:
										goto IL_05d8;
									case 85:
										goto IL_05ec;
									case 86:
										goto IL_05fb;
									case 87:
										goto IL_060a;
									case 89:
									case 90:
										goto IL_0617;
									case 91:
										goto IL_062b;
									case 92:
										goto IL_063a;
									case 94:
										goto IL_064b;
									case 95:
										goto IL_065f;
									case 96:
										goto IL_066e;
									case 88:
									case 93:
									case 97:
									case 98:
										goto IL_067d;
									case 6:
									case 21:
									case 35:
									case 82:
									case 99:
									case 100:
										goto IL_06af;
									case 101:
										goto IL_06c3;
									case 102:
										goto IL_06d7;
									case 103:
										goto IL_06e7;
									case 104:
										goto IL_06fb;
									case 105:
										goto end_IL_0000_2;
									case 108:
										num = 108;
										modErrorHandling.ErrorHandler("Internal.Tragsystem_TERG_TK");
										goto case 109;
									case 109:
										num = 109;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 2:
									case 106:
									case 107:
									case 110:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_06fb:
							num = 104;
							iv.beam_hgtf = num5;
							break;
							IL_000c:
							num = 4;
							switch (rt_txt_f)
							{
							case "TEG":
							case "TSK":
							case "TGK":
							case "TEC":
								break;
							default:
								goto end_IL_0000_3;
							}
							goto IL_0056;
							IL_0056:
							num = 5;
							rt_txt_f2 = iv.rt_txt_f;
							goto IL_0062;
							IL_0062:
							num = 8;
							if (Operators.CompareString(rt_txt_f2, "TEG", TextCompare: false) == 0)
							{
								goto IL_0078;
							}
							goto IL_015c;
							IL_0078:
							num = 9;
							iv.rt_anztr_f = 0.0;
							goto IL_008c;
							IL_008c:
							num = 10;
							num5 = 0.0;
							goto IL_009b;
							IL_009b:
							num = 11;
							a = 0.0;
							goto IL_00aa;
							IL_00aa:
							num = 12;
							if (iv.diam <= 0.8)
							{
								goto IL_00c0;
							}
							goto IL_00d1;
							IL_00c0:
							num = 13;
							num6 = 80.0;
							goto IL_00e4;
							IL_00d1:
							num = 15;
							goto IL_00d5;
							IL_00d5:
							num = 16;
							num6 = 150.0;
							goto IL_00e4;
							IL_00e4:
							num = 18;
							num7 = 0.5;
							goto IL_00f2;
							IL_00f2:
							num = 19;
							a2 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * num7 * num6 / 1000.0 * mdlPackingCalc.rho[iv.rt_mat_index_f] * 1000.0;
							goto IL_0148;
							IL_0148:
							num = 20;
							a = 0.0;
							goto IL_06af;
							IL_015c:
							num = 22;
							if (Operators.CompareString(rt_txt_f2, "TEC", TextCompare: false) == 0)
							{
								goto IL_0173;
							}
							goto IL_0257;
							IL_0173:
							num = 23;
							iv.rt_anztr_f = 0.0;
							goto IL_0187;
							IL_0187:
							num = 24;
							num5 = 0.0;
							goto IL_0196;
							IL_0196:
							num = 25;
							a = 0.0;
							goto IL_01a5;
							IL_01a5:
							num = 26;
							if (iv.diam <= 0.8)
							{
								goto IL_01bb;
							}
							goto IL_01cc;
							IL_01bb:
							num = 27;
							num6 = 80.0;
							goto IL_01df;
							IL_01cc:
							num = 29;
							goto IL_01d0;
							IL_01d0:
							num = 30;
							num6 = 150.0;
							goto IL_01df;
							IL_01df:
							num = 32;
							num7 = 0.5;
							goto IL_01ed;
							IL_01ed:
							num = 33;
							a2 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * num7 * num6 / 1000.0 * mdlPackingCalc.rho[iv.rt_mat_index_f] * 1000.0;
							goto IL_0243;
							IL_0243:
							num = 34;
							a = 0.0;
							goto IL_06af;
							IL_0257:
							num = 36;
							if (Operators.CompareString(rt_txt_f2, "TGK", TextCompare: false) == 0)
							{
								goto IL_026e;
							}
							goto IL_05c1;
							IL_026e:
							num = 37;
							rt_mat_txt_f = iv.rt_mat_txt_f;
							goto IL_027b;
							IL_027b:
							num = 40;
							if (Operators.CompareString(rt_mat_txt_f, "PP", TextCompare: false) == 0)
							{
								goto IL_028f;
							}
							goto IL_02af;
							IL_028f:
							num = 41;
							num6 = 65.0;
							goto IL_029e;
							IL_029e:
							num = 42;
							num8 = 15.0;
							goto IL_0315;
							IL_02af:
							num = 44;
							if (Operators.CompareString(rt_mat_txt_f, "PVDF", TextCompare: false) == 0)
							{
								goto IL_02c3;
							}
							goto IL_02e3;
							IL_02c3:
							num = 45;
							num6 = 80.0;
							goto IL_02d2;
							IL_02d2:
							num = 46;
							num8 = 15.0;
							goto IL_0315;
							IL_02e3:
							num = 48;
							if (Operators.CompareString(rt_mat_txt_f, "GRP", TextCompare: false) == 0)
							{
								goto IL_02f7;
							}
							goto IL_0315;
							IL_02f7:
							num = 49;
							num6 = 30.0;
							goto IL_0306;
							IL_0306:
							num = 50;
							num8 = 19.5;
							goto IL_0315;
							IL_0315:
							num = 52;
							if (Operators.CompareString(iv.rt_mat_txt_f, "GRP", TextCompare: false) == 0)
							{
								goto IL_0331;
							}
							goto IL_04db;
							IL_0331:
							num = 53;
							num9 = iv.diam;
							goto IL_033d;
							IL_033d:
							num = 54;
							iv.rt_anztr_f = -1.0;
							goto IL_0351;
							IL_0351:
							num = 55;
							num10 = iv.gew_total / (Math.PI / 4.0 * Math.Pow(iv.diam, 2.0));
							goto IL_037d;
							IL_037d:
							num = 56;
							iv.totalf = Conversions.ToDouble(Strings.Format(num10 / 1000.0, "##0.##"));
							goto IL_03a7;
							IL_03a7:
							num = 58;
							iv.rt_anztr_f += 1.0;
							goto IL_03c3;
							IL_03c3:
							num = 59;
							num11 = 686.01 * Math.Pow(num9, 6.0) - 8352.6 * Math.Pow(num9, 5.0) + 41349.0 * Math.Pow(num9, 4.0) - 106555.0 * Math.Pow(num9, 3.0) + 151323.0 * Math.Pow(num9, 2.0) - 113678.0 * num9 + 36477.0;
							goto IL_045f;
							IL_045f:
							num = 60;
							num9 = iv.diam / (iv.rt_anztr_f + 2.0);
							goto IL_047d;
							IL_047d:
							num = 61;
							if (!(num11 > num10))
							{
								goto IL_03a7;
							}
							goto IL_0488;
							IL_0488:
							num = 62;
							if (iv.rt_anztr_f == -1.0)
							{
								goto IL_049e;
							}
							goto IL_04c6;
							IL_049e:
							num = 63;
							iv.rt_anztr_f = 0.0;
							goto IL_04b2;
							IL_04b2:
							num = 64;
							num5 = 0.0;
							goto IL_054e;
							IL_04c6:
							num = 66;
							goto IL_04ca;
							IL_04ca:
							num = 67;
							num5 = 50.0;
							goto IL_054e;
							IL_04db:
							num = 70;
							goto IL_04df;
							IL_04df:
							num = 71;
							if (iv.diam <= 0.55)
							{
								goto IL_04f5;
							}
							goto IL_051a;
							IL_04f5:
							num = 72;
							iv.rt_anztr_f = 0.0;
							goto IL_0509;
							IL_0509:
							num = 73;
							num5 = 0.0;
							goto IL_054e;
							IL_051a:
							num = 75;
							goto IL_051e;
							IL_051e:
							num = 76;
							iv.rt_anztr_f = Conversion.Int(iv.diam / 0.5);
							goto IL_053f;
							IL_053f:
							num = 77;
							num5 = 50.0;
							goto IL_054e;
							IL_054e:
							num = 80;
							a2 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * num8;
							goto IL_0580;
							IL_0580:
							num = 81;
							a = iv.rt_anztr_f * num5 / 1000.0 * 0.03 * mdlPackingCalc.rho[iv.rt_mat_index_f] * 1000.0;
							goto IL_06af;
							IL_05c1:
							num = 83;
							if (Operators.CompareString(rt_txt_f2, "TSK", TextCompare: false) == 0)
							{
								goto IL_05d8;
							}
							goto IL_06af;
							IL_05d8:
							num = 84;
							iv.rt_anztr_f = 0.0;
							goto IL_05ec;
							IL_05ec:
							num = 85;
							num5 = 0.0;
							goto IL_05fb;
							IL_05fb:
							num = 86;
							a = 0.0;
							goto IL_060a;
							IL_060a:
							num = 87;
							rt_mat_txt_f2 = iv.rt_mat_txt_f;
							goto IL_0617;
							IL_0617:
							num = 90;
							if (Operators.CompareString(rt_mat_txt_f2, "PVDF", TextCompare: false) == 0)
							{
								goto IL_062b;
							}
							goto IL_064b;
							IL_062b:
							num = 91;
							num6 = 300.0;
							goto IL_063a;
							IL_063a:
							num = 92;
							num8 = 27.0;
							goto IL_067d;
							IL_064b:
							num = 94;
							if (Operators.CompareString(rt_mat_txt_f2, "GRP", TextCompare: false) == 0)
							{
								goto IL_065f;
							}
							goto IL_067d;
							IL_065f:
							num = 95;
							num6 = 300.0;
							goto IL_066e;
							IL_066e:
							num = 96;
							num8 = 29.0;
							goto IL_067d;
							IL_067d:
							num = 98;
							a2 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * num8;
							goto IL_06af;
							IL_06af:
							num = 100;
							iv.heightrtf = (short)Math.Round(num6);
							goto IL_06c3;
							IL_06c3:
							num = 101;
							iv.weightrtf = (short)Math.Round(a2);
							goto IL_06d7;
							IL_06d7:
							num = 102;
							iv.stylertf = "000";
							goto IL_06e7;
							IL_06e7:
							num = 103;
							iv.cost_total_rtf = 1.0;
							goto IL_06fb;
							end_IL_0000_2:
							break;
						}
						num = 105;
						iv.beam_weight = (short)Math.Round(a);
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 2326;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static short GetInternalMaterialIndex(ref string aMaterialDescription)
		{
			if (Strings.Len(aMaterialDescription) == 0)
			{
				aMaterialDescription = "NONE";
			}
			return mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(aMaterialDescription).Id;
		}

		public static short GetDistributorIndex(ref string aType)
		{
			if (Operators.CompareString(aType, "", TextCompare: false) == 0)
			{
				aType = "NONE";
			}
			foreach (KeyValuePair<int, DistributorTypeData> distributorType in mdlSulcolGlobals.distributorTypes)
			{
				if (Operators.CompareString(distributorType.Value.Name, aType, TextCompare: false) == 0)
				{
					return checked((short)distributorType.Key);
				}
			}
			return -1;
		}

		public static void verteiler(ref CInternalVars iv, ref InternalBase aInternal)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double hlf = default(double);
			double num7 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					double num6;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						iv.vt_dp_f = 0.0;
						goto IL_0013;
					case 388:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0013;
								case 3:
									goto IL_001c;
								case 4:
									goto IL_0025;
								case 5:
									goto IL_002e;
								case 6:
									goto IL_0037;
								case 7:
									goto IL_0040;
								case 8:
									goto IL_0049;
								case 9:
									goto IL_0052;
								case 10:
									goto IL_005c;
								case 11:
									goto IL_0068;
								case 12:
									goto IL_009e;
								case 13:
									goto IL_00ca;
								case 14:
									goto end_IL_0000_2;
								case 16:
									num = 16;
									modErrorHandling.ErrorHandler("Internal.Verteiler");
									goto case 17;
								case 17:
									num = 17;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 15:
								case 18:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00ca:
						num = 13;
						num6 = iv.weight_vtf + iv.gew_packf + num5 + iv.gew_holdup_vt;
						break;
						IL_0013:
						num = 2;
						verteiler_NONE(ref iv);
						goto IL_001c;
						IL_001c:
						num = 3;
						verteiler_VE_VK(ref iv);
						goto IL_0025;
						IL_0025:
						num = 4;
						verteiler_MTS(ref iv);
						goto IL_002e;
						IL_002e:
						num = 5;
						verteiler_VRG(ref iv);
						goto IL_0037;
						IL_0037:
						num = 6;
						verteiler_VRGS(ref iv);
						goto IL_0040;
						IL_0040:
						num = 7;
						verteiler_VS(ref iv);
						goto IL_0049;
						IL_0049:
						num = 8;
						verteiler_VRZ(ref iv);
						goto IL_0052;
						IL_0052:
						num = 9;
						verteiler_VRD(ref iv);
						goto IL_005c;
						IL_005c:
						num = 10;
						hlf = iv.hlf;
						goto IL_0068;
						IL_0068:
						num = 11;
						num7 = Math.Pow(iv.diam, 2.0) * Math.PI / 4.0 * iv.hgtf;
						goto IL_009e;
						IL_009e:
						num = 12;
						num5 = num7 * (hlf / 100.0) * ((iv.roltf + iv.rolbf) / 2.0);
						goto IL_00ca;
						end_IL_0000_2:
						break;
					}
					num = 14;
					iv.gew_total = iv.GetTotalWeight();
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 388;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static bool ValidateDistributorInput(ref CInternalVars iv, ref InternalBase aInternal)
		{
			CDistributor cDistributor = (CDistributor)aInternal;
			bool result = true;
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				object instance = iv.GetSection().SectionInternals.Internals[Conversions.ToString(0)];
				if (GetMaxClearanceLength(iv.GetSection()) < 1500.0 && (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "LTS", TextCompare: false) || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "LTH", TextCompare: false)))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "WarningMessage", new object[1] { "LTE or LTT sufficient" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (GetMaxClearanceLength(iv.GetSection()) >= 1500.0 && (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "LTE", TextCompare: false) || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), "LTT", TextCompare: false)))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "InternalType", new object[0], null, null, null), null, "WarningMessage", new object[1] { "Liquid distribution may be insufficient, consult tray expert" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				instance = null;
			}
			else
			{
				if (iv.vt_index_f < 0)
				{
					return false;
				}
				if (Operators.CompareString(iv.vt_txt_f, "NONE", TextCompare: false) != 0)
				{
					if (iv.quality_index_f >= 4)
					{
						cDistributor.Quality.WarningMessage = "Choose a quality!";
					}
					if (Conversions.ToDouble(iv.vd_txt_f) == 0.0)
					{
						cDistributor.DripPointDensity.WarningMessage = "Choose a drippoint density!";
					}
				}
				string vt_txt_f = iv.vt_txt_f;
				if (Operators.CompareString(vt_txt_f, "VEP", TextCompare: false) == 0)
				{
					if (iv.VLtf > 10.0)
					{
						aInternal.InternalType.ErrorMessage = "Wrong distributor for current viscosity: " + Conversions.ToString(iv.VLtf) + " [cP]. VEP can only be used for values < 10 [cP]!";
						result = false;
					}
				}
				else if (Operators.CompareString(vt_txt_f, "VEPW", TextCompare: false) == 0 && iv.VLtf > 3.0)
				{
					aInternal.InternalType.ErrorMessage = "Wrong distributor for current viscosity: " + Conversions.ToString(iv.VLtf) + " [cP]. VEPW can only be used for values < 3 [cP]!";
					result = false;
				}
				if (Operators.CompareString(iv.vt_txt_f, "NONE", TextCompare: false) != 0)
				{
					if (Operators.CompareString(iv.vt_mat_txt_f, "NONE", TextCompare: false) == 0)
					{
						aInternal.Material.ErrorMessage = mdlSulcolGlobals.note[53];
						result = false;
					}
					switch (iv.vt_index_f)
					{
					case 9:
						if ((iv.vt_mat_index_f > 3) & (iv.vt_mat_index_f < 14))
						{
							aInternal.Material.ErrorMessage = mdlSulcolGlobals.note[54];
							result = false;
						}
						break;
					case 10:
						if ((iv.vt_mat_index_f > 3) & (iv.vt_mat_index_f < 8))
						{
							aInternal.Material.ErrorMessage = mdlSulcolGlobals.note[55];
							result = false;
						}
						break;
					}
					switch (iv.vt_txt_f)
					{
					case "VSI":
					case "VSL":
					case "VSH":
					case "VST":
					case "VSIR":
						if (iv.vs_afree_f == 0.0)
						{
							aInternal.InternalType.ErrorMessage = mdlSulcolGlobals.note[90];
							result = false;
						}
						break;
					}
					switch (iv.vt_index_f)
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
					case 18:
					case 19:
					case 20:
					case 22:
					case 23:
					case 24:
					case 26:
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 38:
					case 39:
						if (iv.lslf <= 0.0)
						{
							cDistributor.Lsl.ErrorMessage = "LSL is smaller than 0";
							result = false;
						}
						if (iv.n_HK_vtf <= 0)
						{
							cDistributor.NoOfMC.ErrorMessage = mdlSulcolGlobals.note[99];
							result = false;
						}
						if (iv.n_HK_vtf > 10)
						{
							cDistributor.NoOfMC.ErrorMessage = mdlSulcolGlobals.note[100];
							iv.GetSection().AddWarning(100, mdlSulcolGlobals.note[100]);
						}
						break;
					}
					if (iv.lslf < iv.lminf)
					{
						cDistributor.Lsl.ErrorMessage = mdlSulcolGlobals.note[97];
						cDistributor.Lmin.ErrorMessage = mdlSulcolGlobals.note[97];
						result = false;
					}
					if (iv.lminf > iv.lmaxf)
					{
						cDistributor.Lsl.ErrorMessage = mdlSulcolGlobals.note[101];
						cDistributor.Lmax.ErrorMessage = mdlSulcolGlobals.note[101];
						result = false;
					}
					if (iv.lslf > iv.lmaxf)
					{
						cDistributor.Lsl.ErrorMessage = mdlSulcolGlobals.note[98];
						cDistributor.Lmax.ErrorMessage = mdlSulcolGlobals.note[98];
						result = false;
					}
				}
				if (iv.vt_index_f > -1)
				{
					if (iv.distributortype.MaxDiameter <= iv.diam * 1000.0 || iv.distributortype.MinDiameter >= iv.diam * 1000.0)
					{
						aInternal.InternalType.WarningMessage = "Distributor not allowed for chosen diameter. Please choose one from the list.";
					}
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		public static bool ValidateDistributorResult(ref CInternalVars iv, ref InternalBase aInternal)
		{
			bool result = true;
			CDistributor cDistributor = (CDistributor)aInternal;
			switch (iv.vt_index_f)
			{
			case 0:
			case 1:
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.39370078740157483 }, null, null, OptimisticSet: false, RValueBase: true);
				string vt_txt_f = iv.vt_txt_f;
				if (Operators.CompareString(vt_txt_f, "VEP", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.11811023622047245 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Operators.CompareString(vt_txt_f, "VEPW", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 25.0 / 254.0 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				break;
			}
			case 17:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { Limit.BIGGEST_DOUBLE_VALUE }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { Limit.SMALLEST_DOUBLE_VALUE }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 2:
			case 3:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.31496062992125984 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.059055118110236227 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 4:
			case 5:
			case 20:
			case 22:
			case 23:
			case 28:
			case 34:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.51181102362204722 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.07874015748031496 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 24:
			case 36:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.62992125984251968 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.23622047244094491 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { Limit.BIGGEST_DOUBLE_VALUE }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.07874015748031496 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 6:
			case 7:
			case 8:
			case 18:
			case 19:
			case 26:
			case 27:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.31496062992125984 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.047244094488188976 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 38:
			case 39:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMaxUs", new object[1] { 0.31496062992125984 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(0)], null, "HoleDiameter", new object[0], null, null, null), null, "WarnConstraintValueMinUs", new object[1] { 0.059055118110236227 }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case 9:
			case 10:
				if (iv.quality_index_f != 0)
				{
					cDistributor.Quality.WarningMessage = mdlSulcolGlobals.note[69];
				}
				else if (Operators.CompareString(cDistributor.Quality.WarningMessage, mdlSulcolGlobals.note[69], TextCompare: false) == 0)
				{
					cDistributor.Quality.WarningMessage = string.Empty;
				}
				break;
			}
			if ((Operators.CompareString(iv.vt_txt_f, "MTS", TextCompare: false) == 0) & (iv.Igtf * (iv.lmaxf / 100.0) > 25.0))
			{
				iv.GetSection().PackingGeometryData.Diameter.WarningMessage = mdlSulcolGlobals.note[106];
				iv.GetSection().AddWarning(106, mdlSulcolGlobals.note[106]);
			}
			else if (Operators.CompareString(iv.GetSection().PackingGeometryData.Diameter.WarningMessage, mdlSulcolGlobals.note[106], TextCompare: false) == 0)
			{
				iv.GetSection().PackingGeometryData.Diameter.WarningMessage = string.Empty;
			}
			if (Operators.CompareString(aInternal.InternalType.WarningMessage, mdlSulcolGlobals.note[66], TextCompare: false) == 0)
			{
				aInternal.InternalType.WarningMessage = string.Empty;
			}
			if (Operators.CompareString(aInternal.InternalType.WarningMessage, mdlSulcolGlobals.note[68], TextCompare: false) == 0)
			{
				aInternal.InternalType.WarningMessage = string.Empty;
			}
			switch (iv.vt_index_f)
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
			case 18:
			case 19:
			case 20:
			case 22:
			case 23:
			case 24:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
				switch (iv.vt_index_f)
				{
				case 0:
				case 1:
				case 2:
				case 8:
				case 20:
				case 28:
				case 33:
				case 34:
				case 38:
					if (iv.h_HK_vtf > 450.0)
					{
						aInternal.InternalType.WarningMessage = mdlSulcolGlobals.note[66];
						iv.GetSection().AddWarning(66, mdlSulcolGlobals.note[66]);
					}
					break;
				}
				break;
			case 9:
			case 10:
				if (iv.Igtf * Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 > 20.0)
				{
					aInternal.InternalType.WarningMessage = mdlSulcolGlobals.note[68];
					iv.GetSection().AddWarning(68, mdlSulcolGlobals.note[68]);
				}
				break;
			case 38:
			case 39:
				if (iv.Igtf * Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 > 1.0)
				{
					aInternal.InternalType.WarningMessage = mdlSulcolGlobals.note[68];
					iv.GetSection().AddWarning(68, mdlSulcolGlobals.note[68]);
				}
				break;
			}
			bool flag = default(bool);
			if (iv.FVgtf > iv.distributortype.MaxFFactor)
			{
				string text = string.Format(mdlSulcolGlobals.note[67], iv.distributortype.MaxFFactor);
				aInternal.InternalType.WarningMessage = text;
				iv.GetSection().AddWarning(67, text);
				flag = true;
			}
			if (!flag & (Operators.CompareString(Strings.Left(aInternal.InternalType.WarningMessage, 25), Strings.Left(mdlSulcolGlobals.note[67], 25), TextCompare: false) == 0))
			{
				aInternal.InternalType.WarningMessage = string.Empty;
			}
			return result;
		}

		public static void verteiler_VE_VK(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			short vt_index_f = default(short);
			double num8 = default(double);
			double num9 = default(double);
			short num10 = default(short);
			short num11 = default(short);
			double num12 = default(double);
			short num13 = default(short);
			short num14 = default(short);
			double num15 = default(double);
			CDistributor cDistributor = default(CDistributor);
			double num16 = default(double);
			string vd_txt_f = default(string);
			int num17 = default(int);
			short num18 = default(short);
			string vd_txt_f2 = default(string);
			string vd_txt_f3 = default(string);
			string vt_txt_f = default(string);
			short num19 = default(short);
			double num20 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			short num23 = default(short);
			short n_HK_vtf = default(short);
			double i_h_ak = default(double);
			short num24 = default(short);
			double i_h_ak2 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							switch (iv.vt_index_f)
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
							case 18:
							case 19:
							case 20:
							case 22:
							case 23:
							case 24:
							case 26:
							case 27:
							case 28:
							case 29:
							case 30:
							case 31:
							case 32:
							case 33:
							case 34:
							case 36:
							case 38:
							case 39:
								break;
							default:
								goto end_IL_0000;
							}
							goto IL_00b4;
						case 10207:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 5:
										goto IL_00b4;
									case 6:
										goto IL_00d9;
									case 7:
										goto IL_00ee;
									case 8:
									case 9:
										goto IL_0101;
									case 10:
										goto IL_011a;
									case 12:
									case 13:
										goto IL_0127;
									case 14:
										goto IL_0141;
									case 15:
										goto IL_0161;
									case 16:
										goto IL_0181;
									case 17:
										goto IL_01ac;
									case 11:
									case 18:
									case 19:
									case 20:
									case 21:
										goto IL_01c0;
									case 22:
										goto IL_0209;
									case 23:
										goto IL_021d;
									case 24:
										goto IL_0231;
									case 25:
										goto IL_0245;
									case 26:
										goto IL_024c;
									case 27:
										goto IL_025a;
									case 28:
										goto IL_0283;
									case 29:
										goto IL_02aa;
									case 30:
										goto IL_02bf;
									case 31:
									case 32:
										goto IL_02d3;
									case 33:
										goto IL_02ee;
									case 34:
										goto IL_036a;
									case 35:
										goto IL_037e;
									case 37:
									case 38:
										goto IL_038e;
									case 36:
									case 39:
										goto IL_03a2;
									case 41:
									case 42:
										goto IL_03d5;
									case 40:
									case 43:
										goto IL_03e8;
									case 44:
										goto IL_040a;
									case 45:
										goto IL_0430;
									case 46:
										goto IL_045b;
									case 47:
										goto IL_046f;
									case 48:
										goto IL_0487;
									case 49:
										goto IL_049e;
									case 51:
										goto IL_04ba;
									case 52:
										goto IL_04be;
									case 53:
										goto IL_04de;
									case 57:
										goto IL_04f4;
									case 58:
										goto IL_04f8;
									case 59:
										goto IL_050c;
									case 50:
									case 54:
									case 55:
									case 56:
									case 60:
									case 61:
										goto IL_0524;
									case 62:
										goto IL_0533;
									case 63:
										goto IL_0547;
									case 64:
										goto IL_056f;
									case 65:
									case 66:
										goto IL_0583;
									case 67:
										goto IL_0592;
									case 68:
										goto IL_05a6;
									case 69:
										goto IL_05ce;
									case 70:
									case 71:
										goto IL_05e2;
									case 73:
									case 75:
										goto IL_0697;
									case 76:
										goto IL_06b6;
									case 78:
									case 79:
										goto IL_06c3;
									case 80:
										goto IL_06d9;
									case 81:
										goto IL_06ed;
									case 82:
										goto IL_0701;
									case 83:
										goto IL_0715;
									case 85:
										goto IL_072e;
									case 86:
										goto IL_0744;
									case 87:
										goto IL_0758;
									case 88:
										goto IL_076c;
									case 89:
										goto IL_0780;
									case 91:
										goto IL_0799;
									case 92:
										goto IL_07b2;
									case 93:
										goto IL_07c6;
									case 94:
										goto IL_07da;
									case 95:
										goto IL_07ee;
									case 97:
										goto IL_0804;
									case 98:
										goto IL_081d;
									case 99:
										goto IL_0831;
									case 100:
										goto IL_0845;
									case 101:
										goto IL_0859;
									case 77:
									case 84:
									case 90:
									case 96:
									case 102:
									case 103:
										goto IL_086d;
									case 104:
										goto IL_089b;
									case 105:
										goto IL_08b1;
									case 106:
									case 107:
										goto IL_08c5;
									case 108:
										goto IL_08db;
									case 110:
										goto IL_094c;
									case 111:
										goto IL_0950;
									case 113:
									case 114:
										goto IL_095d;
									case 116:
										goto IL_0976;
									case 117:
										goto IL_098d;
									case 118:
										goto IL_09a3;
									case 123:
									case 124:
										goto IL_0a14;
									case 125:
										goto IL_0a33;
									case 127:
									case 128:
										goto IL_0a40;
									case 129:
										goto IL_0a59;
									case 130:
										goto IL_0a70;
									case 131:
										goto IL_0a87;
									case 132:
										goto IL_0a9e;
									case 134:
										goto IL_0aba;
									case 135:
										goto IL_0ad3;
									case 136:
										goto IL_0aea;
									case 137:
										goto IL_0b01;
									case 138:
										goto IL_0b18;
									case 140:
										goto IL_0b34;
									case 141:
										goto IL_0b50;
									case 142:
										goto IL_0b67;
									case 143:
										goto IL_0b7e;
									case 144:
										goto IL_0b95;
									case 146:
										goto IL_0bae;
									case 147:
										goto IL_0bca;
									case 148:
										goto IL_0be1;
									case 149:
										goto IL_0bf8;
									case 150:
										goto IL_0c0f;
									case 126:
									case 133:
									case 139:
									case 145:
									case 151:
									case 152:
										goto IL_0c26;
									case 153:
										goto IL_0c5b;
									case 155:
										goto IL_0c79;
									case 156:
										goto IL_0c95;
									case 159:
									case 160:
										goto IL_0d09;
									case 162:
									case 163:
										goto IL_0d94;
									case 165:
									case 166:
										goto IL_0e1f;
									case 168:
									case 169:
										goto IL_0eaa;
									case 171:
									case 172:
										goto IL_0f35;
									case 173:
										goto IL_0f53;
									case 175:
										goto IL_0f60;
									case 176:
										goto IL_0f7e;
									case 178:
										goto IL_0f8b;
									case 179:
										goto IL_0f92;
									case 174:
									case 177:
									case 180:
									case 181:
										goto IL_0f9d;
									case 183:
									case 184:
										goto IL_101f;
									case 185:
										goto IL_1041;
									case 187:
									case 188:
										goto IL_1051;
									case 189:
										goto IL_106a;
									case 191:
										goto IL_1076;
									case 192:
										goto IL_10a4;
									case 194:
										goto IL_10b1;
									case 195:
										goto IL_10cd;
									case 186:
									case 190:
									case 193:
									case 196:
									case 197:
										goto IL_10d8;
									case 72:
									case 109:
									case 112:
									case 115:
									case 119:
									case 120:
									case 121:
									case 122:
									case 154:
									case 157:
									case 158:
									case 161:
									case 164:
									case 167:
									case 170:
									case 182:
									case 198:
									case 199:
										goto IL_1122;
									case 200:
										goto IL_114b;
									case 201:
										goto IL_1166;
									case 203:
									case 205:
										goto IL_121e;
									case 206:
										goto IL_1252;
									case 207:
										goto IL_1275;
									case 208:
										goto IL_1294;
									case 209:
										goto IL_12a8;
									case 210:
									case 211:
										goto IL_12ba;
									case 212:
										goto IL_12ce;
									case 213:
										goto IL_12eb;
									case 214:
									case 215:
										goto IL_1347;
									case 216:
										goto IL_1365;
									case 217:
									case 218:
										goto IL_138b;
									case 220:
									case 221:
										goto IL_13c8;
									case 222:
										goto IL_13e4;
									case 223:
										goto IL_1419;
									case 224:
										goto IL_142d;
									case 225:
										goto IL_1451;
									case 226:
										goto IL_147d;
									case 227:
										goto IL_1496;
									case 229:
										goto IL_14d5;
									case 230:
										goto IL_14dc;
									case 202:
									case 219:
									case 228:
									case 231:
									case 232:
									case 233:
									case 234:
									case 235:
										goto IL_1519;
									case 236:
										goto IL_152d;
									case 238:
									case 240:
										goto IL_155a;
									case 242:
									case 243:
										goto IL_1566;
									case 245:
									case 246:
										goto IL_1572;
									case 248:
									case 249:
										goto IL_157e;
									case 251:
									case 252:
										goto IL_158a;
									case 237:
									case 241:
									case 244:
									case 247:
									case 250:
									case 253:
									case 254:
										goto IL_1594;
									case 255:
										goto IL_15a4;
									case 257:
									case 258:
										goto IL_15b4;
									case 259:
										goto IL_15c8;
									case 261:
										goto IL_15d4;
									case 262:
										goto IL_15e8;
									case 264:
										goto IL_15f4;
									case 265:
										goto IL_1608;
									case 267:
									case 268:
										goto IL_1614;
									case 256:
									case 260:
									case 263:
									case 266:
									case 269:
									case 270:
										goto IL_161e;
									case 271:
										goto IL_164b;
									case 273:
									case 275:
										goto IL_167b;
									case 277:
									case 278:
										goto IL_1697;
									case 280:
									case 282:
										goto IL_172a;
									case 284:
									case 285:
										goto IL_1746;
									case 288:
									case 289:
										goto IL_1762;
									case 291:
									case 293:
										goto IL_17ed;
									case 295:
									case 296:
										goto IL_1806;
									case 299:
									case 300:
										goto IL_181f;
									case 302:
									case 303:
										goto IL_1838;
									case 272:
									case 276:
									case 279:
									case 283:
									case 286:
									case 287:
									case 290:
									case 294:
									case 297:
									case 298:
									case 301:
									case 304:
									case 305:
										goto IL_184f;
									case 307:
									case 309:
										goto IL_186e;
									case 311:
									case 312:
										goto IL_1887;
									case 314:
									case 315:
										goto IL_18a0;
									case 306:
									case 310:
									case 313:
									case 316:
									case 317:
										goto IL_18b7;
									case 319:
									case 320:
										goto IL_18c7;
									case 321:
										goto IL_18db;
									case 323:
										goto IL_18f4;
									case 324:
										goto IL_1908;
									case 326:
										goto IL_1921;
									case 327:
										goto IL_1935;
									case 318:
									case 322:
									case 325:
									case 328:
									case 329:
										goto IL_194c;
									case 330:
										goto IL_195e;
									case 331:
									case 332:
										goto IL_1975;
									case 333:
										goto IL_1987;
									case 334:
									case 335:
										goto IL_199e;
									case 336:
										goto IL_19d7;
									case 337:
										goto IL_1a13;
									case 338:
										goto IL_1a35;
									case 339:
										goto IL_1a84;
									case 340:
										goto IL_1ac4;
									case 341:
										goto IL_1ae2;
									case 342:
										goto IL_1aff;
									case 343:
										goto IL_1b24;
									case 344:
										goto IL_1b36;
									case 346:
										goto IL_1b4a;
									case 347:
										goto IL_1b5b;
									case 348:
										goto IL_1b6d;
									case 345:
									case 349:
									case 350:
										goto IL_1b7f;
									case 352:
									case 354:
										goto IL_1c37;
									case 356:
									case 357:
										goto IL_1c76;
									case 359:
									case 360:
										goto IL_1cb5;
									case 362:
									case 363:
										goto IL_1cfe;
									case 365:
									case 366:
										goto IL_1d12;
									case 368:
									case 369:
										goto IL_1d7f;
									case 351:
									case 355:
									case 358:
									case 361:
									case 364:
									case 367:
									case 370:
									case 371:
										goto IL_1d91;
									case 373:
									case 375:
										goto IL_1e49;
									case 376:
										goto IL_1ec4;
									case 377:
										goto IL_1eef;
									case 378:
										goto IL_1f48;
									case 379:
										goto IL_1f74;
									case 380:
										goto IL_1f8a;
									case 382:
									case 383:
										goto IL_1fb8;
									case 384:
										goto IL_202e;
									case 385:
										goto IL_205e;
									case 386:
										goto IL_2096;
									case 387:
										goto IL_20c6;
									case 388:
										goto IL_20d9;
									case 372:
									case 381:
									case 389:
									case 390:
										goto IL_210f;
									case 391:
										goto IL_2133;
									case 392:
										goto end_IL_0000_3;
									case 395:
										num = 395;
										modErrorHandling.ErrorHandler("Internal.Verteiler_VE_VK");
										goto case 396;
									case 396:
										num = 396;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 393:
									case 394:
									case 397:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_1f74:
							num = 379;
							iv.weight_vtf = num5 + num6 + num7;
							goto IL_1f8a;
							IL_00b4:
							num = 5;
							iv.n_ak = (short)Math.Round(iv.diam / iv.distributortype.DistanceArmKanal);
							goto IL_00d9;
							IL_00d9:
							num = 6;
							if (iv.n_ak == 0.0)
							{
								goto IL_00ee;
							}
							goto IL_0101;
							IL_00ee:
							num = 7;
							iv.n_ak = 1.0;
							goto IL_0101;
							IL_0101:
							num = 9;
							if (iv.diam < 1.0)
							{
								goto IL_011a;
							}
							goto IL_01c0;
							IL_011a:
							num = 10;
							vt_index_f = iv.vt_index_f;
							goto IL_0127;
							IL_0127:
							num = 13;
							if (vt_index_f == 2 || vt_index_f == 3 || vt_index_f == 24 || vt_index_f == 22)
							{
								goto IL_0141;
							}
							goto IL_01c0;
							IL_1f8a:
							num = 380;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(iv.weight_vtf, "####0"));
							goto IL_210f;
							IL_210f:
							num = 390;
							iv.h_HK_vtf = Conversions.ToDouble(Strings.Format(num8, "###0"));
							goto IL_2133;
							IL_2133:
							num = 391;
							iv.h_AK_vtf = mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)];
							break;
							IL_0141:
							num = 14;
							iv.n_ak = mdlSupport.Max(2.0, iv.n_ak);
							goto IL_0161;
							IL_0161:
							num = 15;
							iv.n_ak = mdlSupport.Min(4.0, iv.n_ak);
							goto IL_0181;
							IL_0181:
							num = 16;
							if ((iv.n_ak > 2.0) & (iv.n_ak < 4.0))
							{
								goto IL_01ac;
							}
							goto IL_01c0;
							IL_01ac:
							num = 17;
							iv.n_ak = 3.0;
							goto IL_01c0;
							IL_01c0:
							num = 21;
							num9 = iv.Igtf * (iv.lslf / 100.0) * Math.PI * Math.Pow(iv.diam, 2.0) / 4.0;
							goto IL_0209;
							IL_0209:
							num = 22;
							iv.HS = 30.0;
							goto IL_021d;
							IL_021d:
							num = 23;
							iv.i_h_ak = -1.0;
							goto IL_0231;
							IL_0231:
							num = 24;
							iv.i_a_ak = -1.0;
							goto IL_0245;
							IL_0245:
							num = 25;
							num10 = 0;
							goto IL_024c;
							IL_024c:
							num = 26;
							iv.i_h_ak = num10;
							goto IL_025a;
							IL_025a:
							num = 27;
							num11 = (short)Math.Round(mdlSulcolGlobals.h_AK[num10] - iv.distributortype.Height - iv.HS);
							goto IL_0283;
							IL_0283:
							num = 28;
							num12 = (double)num11 * Math.Pow(iv.lslf / iv.lmaxf, 2.0);
							goto IL_02aa;
							IL_02aa:
							num = 29;
							if (num12 < mdlSulcolGlobals.hmin_AK[iv.quality_index_f])
							{
								goto IL_02bf;
							}
							goto IL_02d3;
							IL_02bf:
							num = 30;
							iv.i_h_ak = -1.0;
							goto IL_02d3;
							IL_02d3:
							num = 32;
							num13 = (short)iv.distributortype.MaxIndexWidthsAArmKanal;
							num14 = 0;
							goto IL_0399;
							IL_0399:
							if (num14 <= num13)
							{
								goto IL_02ee;
							}
							goto IL_03a2;
							IL_02ee:
							num = 33;
							num15 = 4.0 / Math.PI * num9 / (3600.0 * iv.n_ak * 2.0 * (double)iv.n_HK_vtf * ((num12 + iv.distributortype.Height) / 1000.0) * (iv.distributortype.WidthsAArmKanal[num14] / 1000.0)) / Math.Sqrt(num12) * 1000.0;
							goto IL_036a;
							IL_036a:
							num = 34;
							if (num15 <= mdlSulcolGlobals.ao[iv.quality_index_f])
							{
								goto IL_037e;
							}
							goto IL_038e;
							IL_037e:
							num = 35;
							iv.i_a_ak = num14;
							goto IL_03a2;
							IL_03a2:
							num = 39;
							if (!((iv.i_a_ak >= 0.0) & (iv.i_h_ak >= 0.0)))
							{
								goto IL_03d5;
							}
							goto IL_03e8;
							IL_03d5:
							num = 42;
							num10 = (short)unchecked(num10 + 1);
							if (num10 <= 2)
							{
								goto IL_024c;
							}
							goto IL_03e8;
							IL_03e8:
							num = 43;
							if (Operators.CompareString(Strings.Right(iv.vt_txt_f, 1), "M", TextCompare: false) != 0)
							{
								goto IL_040a;
							}
							goto IL_04f4;
							IL_040a:
							num = 44;
							cDistributor = (CDistributor)iv.GetSection().SectionInternals.Internals[Conversions.ToString(0)];
							goto IL_0430;
							IL_0430:
							num = 45;
							if ((iv.i_h_ak == -1.0) | (iv.i_a_ak == -1.0))
							{
								goto IL_045b;
							}
							goto IL_04ba;
							IL_045b:
							num = 46;
							iv.i_h_ak = 2.0;
							goto IL_046f;
							IL_046f:
							num = 47;
							iv.i_a_ak = iv.distributortype.MaxIndexWidthsAArmKanal;
							goto IL_0487;
							IL_0487:
							num = 48;
							cDistributor.Quality.WarningMessage = mdlSulcolGlobals.note[63];
							goto IL_049e;
							IL_049e:
							num = 49;
							iv.GetSection().AddWarning(63, mdlSulcolGlobals.note[63]);
							goto IL_0524;
							IL_04ba:
							num = 51;
							goto IL_04be;
							IL_04be:
							num = 52;
							if (Operators.CompareString(cDistributor.Quality.WarningMessage, mdlSulcolGlobals.note[63], TextCompare: false) == 0)
							{
								goto IL_04de;
							}
							goto IL_0524;
							IL_04de:
							num = 53;
							cDistributor.Quality.WarningMessage = string.Empty;
							goto IL_0524;
							IL_04f4:
							num = 57;
							goto IL_04f8;
							IL_04f8:
							num = 58;
							iv.i_h_ak = 2.0;
							goto IL_050c;
							IL_050c:
							num = 59;
							iv.i_a_ak = iv.distributortype.MaxIndexWidthsAArmKanal;
							goto IL_0524;
							IL_0524:
							num = 61;
							if (iv.vt_index_f == 24)
							{
								goto IL_0533;
							}
							goto IL_0583;
							IL_0533:
							num = 62;
							iv.i_h_ak = 2.0;
							goto IL_0547;
							IL_0547:
							num = 63;
							num11 = (short)Math.Round(mdlSulcolGlobals.h_AK[2] - iv.distributortype.Height - iv.HS);
							goto IL_056f;
							IL_056f:
							num = 64;
							iv.i_a_ak = 1.0;
							goto IL_0583;
							IL_0583:
							num = 66;
							if (iv.vt_index_f == 36)
							{
								goto IL_0592;
							}
							goto IL_05e2;
							IL_0592:
							num = 67;
							iv.i_h_ak = 2.0;
							goto IL_05a6;
							IL_05a6:
							num = 68;
							num11 = (short)Math.Round(mdlSulcolGlobals.h_AK[2] - iv.distributortype.Height - iv.HS);
							goto IL_05ce;
							IL_05ce:
							num = 69;
							iv.i_a_ak = 1.0;
							goto IL_05e2;
							IL_05e2:
							num = 71;
							switch (iv.vt_index_f)
							{
							case 0:
							case 1:
								break;
							case 2:
							case 3:
								goto IL_0a14;
							case 4:
							case 5:
							case 20:
							case 22:
							case 23:
							case 28:
							case 34:
								goto IL_0d09;
							case 24:
							case 36:
								goto IL_0d94;
							case 29:
							case 30:
							case 31:
							case 32:
							case 33:
								goto IL_0e1f;
							case 6:
							case 7:
							case 8:
							case 26:
							case 27:
								goto IL_0eaa;
							case 18:
							case 19:
								goto IL_0f35;
							case 38:
							case 39:
								goto IL_101f;
							default:
								goto IL_1122;
							}
							goto IL_0697;
							IL_101f:
							num = 184;
							num16 = iv.Igtf * iv.lslf / 100.0;
							goto IL_1041;
							IL_1041:
							num = 185;
							vd_txt_f = iv.vd_txt_f;
							goto IL_1051;
							IL_1051:
							num = 188;
							if (Operators.CompareString(vd_txt_f, Conversions.ToString(40), TextCompare: false) == 0)
							{
								goto IL_106a;
							}
							goto IL_1076;
							IL_106a:
							num = 189;
							num17 = 7;
							goto IL_10d8;
							IL_1076:
							num = 191;
							if (Operators.CompareString(vd_txt_f, Conversions.ToString(80), TextCompare: false) == 0 || Operators.CompareString(vd_txt_f, Conversions.ToString(160), TextCompare: false) == 0)
							{
								goto IL_10a4;
							}
							goto IL_10b1;
							IL_038e:
							num = 38;
							num14 = (short)unchecked(num14 + 1);
							goto IL_0399;
							IL_10b1:
							num = 194;
							if (Operators.CompareString(vd_txt_f, Conversions.ToString(200), TextCompare: false) == 0)
							{
								goto IL_10cd;
							}
							goto IL_10d8;
							IL_10cd:
							num = 195;
							num17 = 14;
							goto IL_10d8;
							IL_10a4:
							num = 192;
							num17 = 10;
							goto IL_10d8;
							IL_10d8:
							num = 197;
							iv.d_hole_vtf = 0.6 * Math.Pow(num16 / 3600.0 / ((double)num17 * 0.15811388300841897), 0.5) * 1000.0;
							goto IL_1122;
							IL_0f35:
							num = 172;
							if (Conversions.ToDouble(iv.vd_txt_f) == 200.0)
							{
								goto IL_0f53;
							}
							goto IL_0f60;
							IL_0f53:
							num = 173;
							num18 = 60;
							goto IL_0f9d;
							IL_0f60:
							num = 175;
							if (Conversions.ToDouble(iv.vd_txt_f) == 330.0)
							{
								goto IL_0f7e;
							}
							goto IL_0f8b;
							IL_0f7e:
							num = 176;
							num18 = 80;
							goto IL_0f9d;
							IL_0f8b:
							num = 178;
							goto IL_0f92;
							IL_0f92:
							num = 179;
							num18 = 40;
							goto IL_0f9d;
							IL_0f9d:
							num = 181;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (1130400.0 * (double)num18 * 0.67 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0eaa:
							num = 169;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (1130400.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.67 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0e1f:
							num = 166;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (1130400.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.67 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0d94:
							num = 163;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (1130400.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.67 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0d09:
							num = 160;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (1130400.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.67 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0a14:
							num = 124;
							num16 = iv.Igtf * iv.lslf / 100.0;
							goto IL_0a33;
							IL_0a33:
							num = 125;
							vd_txt_f2 = iv.vd_txt_f;
							goto IL_0a40;
							IL_0a40:
							num = 128;
							if (Operators.CompareString(vd_txt_f2, Conversions.ToString(40), TextCompare: false) == 0)
							{
								goto IL_0a59;
							}
							goto IL_0aba;
							IL_0a59:
							num = 129;
							mdlSulcolGlobals.kof1[0] = 0.58;
							goto IL_0a70;
							IL_0a70:
							num = 130;
							mdlSulcolGlobals.kof1[1] = 0.064;
							goto IL_0a87;
							IL_0a87:
							num = 131;
							mdlSulcolGlobals.kof2[0] = 0.07;
							goto IL_0a9e;
							IL_0a9e:
							num = 132;
							mdlSulcolGlobals.kof2[1] = 0.24;
							goto IL_0c26;
							IL_0aba:
							num = 134;
							if (Operators.CompareString(vd_txt_f2, Conversions.ToString(80), TextCompare: false) == 0)
							{
								goto IL_0ad3;
							}
							goto IL_0b34;
							IL_0ad3:
							num = 135;
							mdlSulcolGlobals.kof1[0] = 0.58;
							goto IL_0aea;
							IL_0aea:
							num = 136;
							mdlSulcolGlobals.kof1[1] = 0.064;
							goto IL_0b01;
							IL_0b01:
							num = 137;
							mdlSulcolGlobals.kof2[0] = 0.07;
							goto IL_0b18;
							IL_0b18:
							num = 138;
							mdlSulcolGlobals.kof2[1] = 0.24;
							goto IL_0c26;
							IL_0b34:
							num = 140;
							if (Operators.CompareString(vd_txt_f2, Conversions.ToString(160), TextCompare: false) == 0)
							{
								goto IL_0b50;
							}
							goto IL_0bae;
							IL_0b50:
							num = 141;
							mdlSulcolGlobals.kof1[0] = 0.83;
							goto IL_0b67;
							IL_0b67:
							num = 142;
							mdlSulcolGlobals.kof1[1] = 0.18;
							goto IL_0b7e;
							IL_0b7e:
							num = 143;
							mdlSulcolGlobals.kof2[0] = 0.074;
							goto IL_0b95;
							IL_0b95:
							num = 144;
							mdlSulcolGlobals.kof2[1] = 0.14;
							goto IL_0c26;
							IL_0bae:
							num = 146;
							if (Operators.CompareString(vd_txt_f2, Conversions.ToString(200), TextCompare: false) == 0)
							{
								goto IL_0bca;
							}
							goto IL_0c26;
							IL_0bca:
							num = 147;
							mdlSulcolGlobals.kof1[0] = 1.12;
							goto IL_0be1;
							IL_0be1:
							num = 148;
							mdlSulcolGlobals.kof1[1] = 0.235;
							goto IL_0bf8;
							IL_0bf8:
							num = 149;
							mdlSulcolGlobals.kof2[0] = 0.069;
							goto IL_0c0f;
							IL_0c0f:
							num = 150;
							mdlSulcolGlobals.kof2[1] = 0.13;
							goto IL_0c26;
							IL_0c26:
							num = 152;
							iv.d_hole_vtf = Math.Log10(num16 / mdlSulcolGlobals.kof1[iv.vt_index_f - 2]) / mdlSulcolGlobals.kof2[iv.vt_index_f - 2];
							goto IL_0c5b;
							IL_0c5b:
							num = 153;
							if (!(iv.d_hole_vtf < 1.5))
							{
								goto IL_0c79;
							}
							goto IL_1122;
							IL_0c79:
							num = 155;
							if (iv.d_hole_vtf > 8.0)
							{
								goto IL_0c95;
							}
							goto IL_1122;
							IL_0c95:
							num = 156;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (94671000.0 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_0697:
							num = 75;
							num16 = iv.Igtf * iv.lslf / 100.0;
							goto IL_06b6;
							IL_06b6:
							num = 76;
							vd_txt_f3 = iv.vd_txt_f;
							goto IL_06c3;
							IL_06c3:
							num = 79;
							if (Operators.CompareString(vd_txt_f3, Conversions.ToString(40), TextCompare: false) == 0)
							{
								goto IL_06d9;
							}
							goto IL_072e;
							IL_06d9:
							num = 80;
							mdlSulcolGlobals.kof1[0] = 0.58;
							goto IL_06ed;
							IL_06ed:
							num = 81;
							mdlSulcolGlobals.kof1[1] = 0.064;
							goto IL_0701;
							IL_0701:
							num = 82;
							mdlSulcolGlobals.kof2[0] = 0.07;
							goto IL_0715;
							IL_0715:
							num = 83;
							mdlSulcolGlobals.kof2[1] = 0.24;
							goto IL_086d;
							IL_072e:
							num = 85;
							if (Operators.CompareString(vd_txt_f3, Conversions.ToString(80), TextCompare: false) == 0)
							{
								goto IL_0744;
							}
							goto IL_0799;
							IL_0744:
							num = 86;
							mdlSulcolGlobals.kof1[0] = 0.58;
							goto IL_0758;
							IL_0758:
							num = 87;
							mdlSulcolGlobals.kof1[1] = 0.064;
							goto IL_076c;
							IL_076c:
							num = 88;
							mdlSulcolGlobals.kof2[0] = 0.07;
							goto IL_0780;
							IL_0780:
							num = 89;
							mdlSulcolGlobals.kof2[1] = 0.24;
							goto IL_086d;
							IL_0799:
							num = 91;
							if (Operators.CompareString(vd_txt_f3, Conversions.ToString(160), TextCompare: false) == 0)
							{
								goto IL_07b2;
							}
							goto IL_0804;
							IL_07b2:
							num = 92;
							mdlSulcolGlobals.kof1[0] = 0.83;
							goto IL_07c6;
							IL_07c6:
							num = 93;
							mdlSulcolGlobals.kof1[1] = 0.18;
							goto IL_07da;
							IL_07da:
							num = 94;
							mdlSulcolGlobals.kof2[0] = 0.074;
							goto IL_07ee;
							IL_07ee:
							num = 95;
							mdlSulcolGlobals.kof2[1] = 0.14;
							goto IL_086d;
							IL_0804:
							num = 97;
							if (Operators.CompareString(vd_txt_f3, Conversions.ToString(200), TextCompare: false) == 0)
							{
								goto IL_081d;
							}
							goto IL_086d;
							IL_081d:
							num = 98;
							mdlSulcolGlobals.kof1[0] = 1.12;
							goto IL_0831;
							IL_0831:
							num = 99;
							mdlSulcolGlobals.kof1[1] = 0.235;
							goto IL_0845;
							IL_0845:
							num = 100;
							mdlSulcolGlobals.kof2[0] = 0.069;
							goto IL_0859;
							IL_0859:
							num = 101;
							mdlSulcolGlobals.kof2[1] = 0.13;
							goto IL_086d;
							IL_086d:
							num = 103;
							iv.d_hole_vtf = Math.Log10(num16 / mdlSulcolGlobals.kof1[iv.vt_index_f]) / mdlSulcolGlobals.kof2[iv.vt_index_f];
							goto IL_089b;
							IL_089b:
							num = 104;
							if (iv.d_hole_vtf < 0.0)
							{
								goto IL_08b1;
							}
							goto IL_08c5;
							IL_08b1:
							num = 105;
							iv.d_hole_vtf = 1.5;
							goto IL_08c5;
							IL_08c5:
							num = 107;
							if (iv.d_hole_vtf > 10.0)
							{
								goto IL_08db;
							}
							goto IL_094c;
							IL_08db:
							num = 108;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (84152000.0 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_094c:
							num = 110;
							goto IL_0950;
							IL_0950:
							num = 111;
							vt_txt_f = iv.vt_txt_f;
							goto IL_095d;
							IL_095d:
							num = 114;
							if (Operators.CompareString(vt_txt_f, "VEP", TextCompare: false) != 0)
							{
								goto IL_0976;
							}
							goto IL_1122;
							IL_0976:
							num = 116;
							if (Operators.CompareString(vt_txt_f, "VEPW", TextCompare: false) == 0)
							{
								goto IL_098d;
							}
							goto IL_1122;
							IL_098d:
							num = 117;
							if (iv.d_hole_vtf < 3.0)
							{
								goto IL_09a3;
							}
							goto IL_1122;
							IL_09a3:
							num = 118;
							iv.d_hole_vtf = 1000.0 * Math.Pow(4.0 * iv.Igtf * iv.lmaxf / (15147360.0 * Math.Pow(19.62 * ((double)num11 / 1000.0), 0.5)), 0.5);
							goto IL_1122;
							IL_1122:
							num = 199;
							iv.d_hole_vtf = Conversions.ToDouble(Strings.Format(iv.d_hole_vtf, "##0.0"));
							goto IL_114b;
							IL_114b:
							num = 200;
							num19 = (short)Math.Round(iv.distributortype.HeightMainChannel);
							goto IL_1166;
							IL_1166:
							num = 201;
							switch (iv.vt_index_f)
							{
							case 0:
							case 1:
							case 2:
							case 8:
							case 20:
							case 28:
							case 33:
							case 34:
							case 36:
							case 38:
								break;
							case 3:
							case 4:
							case 5:
							case 6:
							case 7:
							case 18:
							case 19:
							case 22:
							case 23:
							case 24:
							case 26:
							case 27:
							case 29:
							case 30:
							case 31:
							case 32:
							case 39:
								goto IL_13c8;
							default:
								goto IL_1519;
							}
							goto IL_121e;
							IL_13c8:
							num = 221;
							num8 = mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)];
							goto IL_13e4;
							IL_13e4:
							num = 222;
							iv.height_vtf = Conversions.ToDouble(Strings.Format(mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)], "##0"));
							goto IL_1419;
							IL_1419:
							num = 223;
							if (iv.sec != 1)
							{
								goto IL_142d;
							}
							goto IL_1519;
							IL_142d:
							num = 224;
							if (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "BI", TextCompare: false) == 0)
							{
								goto IL_1451;
							}
							goto IL_1519;
							IL_1451:
							num = 225;
							num20 = Math.Sqrt(iv.PrevSec().Liqfeed_flash_f / 100.0) * iv.diam;
							goto IL_147d;
							IL_147d:
							num = 226;
							if (iv.diam >= 1.0)
							{
								goto IL_1496;
							}
							goto IL_14d5;
							IL_1496:
							num = 227;
							iv.height_vtf = (short)Math.Round(iv.height_vtf + 400.0 + 0.125 * num20 * 1000.0);
							goto IL_1519;
							IL_14d5:
							num = 229;
							goto IL_14dc;
							IL_14dc:
							num = 230;
							iv.height_vtf = (short)Math.Round(iv.height_vtf + 200.0 + 0.125 * num20 * 1000.0);
							goto IL_1519;
							IL_121e:
							num = 205;
							num21 = mdlSulcolGlobals.hmin_HK[iv.quality_index_f] * Math.Pow(iv.lmaxf / iv.lslf, 2.0);
							goto IL_1252;
							IL_1252:
							num = 206;
							num8 = 1.25 * num21 + 40.0 + (double)num19;
							goto IL_1275;
							IL_1275:
							num = 207;
							num8 = (int)Math.Round(num8 / 10.0) * 10;
							goto IL_1294;
							IL_1294:
							num = 208;
							if (num8 <= 250.0)
							{
								goto IL_12a8;
							}
							goto IL_12ba;
							IL_12a8:
							num = 209;
							num8 = 250.0;
							goto IL_12ba;
							IL_12ba:
							num = 211;
							if (num8 > 450.0)
							{
								goto IL_12ce;
							}
							goto IL_1347;
							IL_12ce:
							num = 212;
							iv.GetSection().AddWarning(66, mdlSulcolGlobals.note[66]);
							goto IL_12eb;
							IL_12eb:
							num = 213;
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(iv.GetSection().SectionInternals.Internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null), null, "WarningMessage", new object[1] { mdlSulcolGlobals.note[66] }, null, null, OptimisticSet: false, RValueBase: true);
							goto IL_1347;
							IL_1347:
							num = 215;
							if (num8 < mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)])
							{
								goto IL_1365;
							}
							goto IL_138b;
							IL_1365:
							num = 216;
							num8 = 1.1 * mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)];
							goto IL_138b;
							IL_138b:
							num = 218;
							iv.height_vtf = Conversions.ToDouble(Strings.Format(num8 + mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)], "##0"));
							goto IL_1519;
							IL_1519:
							num = 235;
							num22 = num8 / 1.5;
							goto IL_152d;
							IL_152d:
							num = 236;
							switch (iv.vd_index_f)
							{
							case 0:
								break;
							case 1:
								goto IL_1566;
							case 2:
								goto IL_1572;
							case 4:
								goto IL_157e;
							case 5:
								goto IL_158a;
							default:
								goto IL_1594;
							}
							goto IL_155a;
							IL_158a:
							num = 252;
							num23 = 0;
							goto IL_1594;
							IL_157e:
							num = 249;
							num23 = 7;
							goto IL_1594;
							IL_1572:
							num = 246;
							num23 = 5;
							goto IL_1594;
							IL_1566:
							num = 243;
							num23 = 4;
							goto IL_1594;
							IL_155a:
							num = 240;
							num23 = 3;
							goto IL_1594;
							IL_1594:
							num = 254;
							n_HK_vtf = iv.n_HK_vtf;
							goto IL_15a4;
							IL_15a4:
							num = 255;
							i_h_ak = iv.i_h_ak;
							goto IL_15b4;
							IL_15b4:
							num = 258;
							if (i_h_ak == 0.0)
							{
								goto IL_15c8;
							}
							goto IL_15d4;
							IL_15c8:
							num = 259;
							num24 = 2;
							goto IL_161e;
							IL_15d4:
							num = 261;
							if (i_h_ak == 1.0)
							{
								goto IL_15e8;
							}
							goto IL_15f4;
							IL_15e8:
							num = 262;
							num24 = 4;
							goto IL_161e;
							IL_15f4:
							num = 264;
							if (i_h_ak == 2.0)
							{
								goto IL_1608;
							}
							goto IL_1614;
							IL_1608:
							num = 265;
							num24 = 6;
							goto IL_161e;
							IL_1614:
							num = 268;
							num24 = 0;
							goto IL_161e;
							IL_161e:
							num = 270;
							iv.style_vtf = Conversions.ToDouble(unchecked(Conversions.ToString((int)num23) + Conversions.ToString((int)n_HK_vtf) + Conversions.ToString((int)num24)));
							goto IL_164b;
							IL_164b:
							num = 271;
							switch (iv.vd_index_f)
							{
							case 0:
								break;
							case 1:
								goto IL_1697;
							case 2:
								goto IL_1762;
							case 4:
								goto IL_181f;
							case 5:
								goto IL_1838;
							default:
								goto IL_184f;
							}
							goto IL_167b;
							IL_1838:
							num = 303;
							iv.cost_f1_vt = 1.0;
							goto IL_184f;
							IL_181f:
							num = 300;
							iv.cost_f1_vt = 1.0;
							goto IL_184f;
							IL_1762:
							num = 289;
							switch (iv.vt_index_f)
							{
							case 6:
							case 7:
							case 8:
							case 20:
							case 26:
							case 27:
							case 29:
							case 30:
							case 31:
							case 32:
							case 33:
							case 34:
								break;
							default:
								goto IL_1806;
							}
							goto IL_17ed;
							IL_1806:
							num = 296;
							iv.cost_f1_vt = 1.0;
							goto IL_184f;
							IL_17ed:
							num = 293;
							iv.cost_f1_vt = 1.1;
							goto IL_184f;
							IL_1697:
							num = 278;
							switch (iv.vt_index_f)
							{
							case 4:
							case 5:
							case 6:
							case 7:
							case 8:
							case 20:
							case 22:
							case 23:
							case 29:
							case 30:
							case 31:
							case 32:
							case 33:
							case 34:
								break;
							default:
								goto IL_1746;
							}
							goto IL_172a;
							IL_1746:
							num = 285;
							iv.cost_f1_vt = 1.1;
							goto IL_184f;
							IL_172a:
							num = 282;
							iv.cost_f1_vt = 1.2;
							goto IL_184f;
							IL_167b:
							num = 275;
							iv.cost_f1_vt = 1.3;
							goto IL_184f;
							IL_184f:
							num = 305;
							switch (iv.n_HK_vtf)
							{
							case 1:
								break;
							case 2:
								goto IL_1887;
							default:
								goto IL_18a0;
							}
							goto IL_186e;
							IL_18a0:
							num = 315;
							iv.cost_f2_vt = 1.1;
							goto IL_18b7;
							IL_1887:
							num = 312;
							iv.cost_f2_vt = 1.07;
							goto IL_18b7;
							IL_186e:
							num = 309;
							iv.cost_f2_vt = 1.0;
							goto IL_18b7;
							IL_18b7:
							num = 317;
							i_h_ak2 = iv.i_h_ak;
							goto IL_18c7;
							IL_18c7:
							num = 320;
							if (i_h_ak2 == 0.0)
							{
								goto IL_18db;
							}
							goto IL_18f4;
							IL_18db:
							num = 321;
							iv.cost_f3_vt = 1.0;
							goto IL_194c;
							IL_18f4:
							num = 323;
							if (i_h_ak2 == 1.0)
							{
								goto IL_1908;
							}
							goto IL_1921;
							IL_1908:
							num = 324;
							iv.cost_f3_vt = 1.0;
							goto IL_194c;
							IL_1921:
							num = 326;
							if (i_h_ak2 == 2.0)
							{
								goto IL_1935;
							}
							goto IL_194c;
							IL_1935:
							num = 327;
							iv.cost_f3_vt = 1.2;
							goto IL_194c;
							IL_194c:
							num = 329;
							if (iv.vt_index_f == 24)
							{
								goto IL_195e;
							}
							goto IL_1975;
							IL_195e:
							num = 330;
							iv.cost_f3_vt = 1.0;
							goto IL_1975;
							IL_1975:
							num = 332;
							if (iv.vt_index_f == 36)
							{
								goto IL_1987;
							}
							goto IL_199e;
							IL_1987:
							num = 333;
							iv.cost_f3_vt = 1.0;
							goto IL_199e;
							IL_199e:
							num = 335;
							iv.cost_total_vtf = Conversions.ToDouble(Strings.Format(iv.cost_f1_vt * iv.cost_f2_vt * iv.cost_f3_vt, "0.0"));
							goto IL_19d7;
							IL_19d7:
							num = 336;
							iv.diam_av = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_1a13;
							IL_1a13:
							num = 337;
							num25 = iv.distributortype.WidthsAArmKanal[(int)Math.Round(iv.i_a_ak)];
							goto IL_1a35;
							IL_1a35:
							num = 338;
							iv.gew_Holdup_vt_AK = iv.n_ak * (mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] / 1000.0) * (num25 / 1000.0) * iv.diam_av * iv.roltf;
							goto IL_1a84;
							IL_1a84:
							num = 339;
							iv.gew_Holdup_vt_HK = (double)iv.n_HK_vtf * (num8 / 1000.0) * (num22 / 1000.0) * iv.diam_av * iv.roltf;
							goto IL_1ac4;
							IL_1ac4:
							num = 340;
							iv.gew_holdup_vt = iv.gew_Holdup_vt_AK + iv.gew_Holdup_vt_HK;
							goto IL_1ae2;
							IL_1ae2:
							num = 341;
							iv.holdup_vtf = iv.gew_holdup_vt / iv.roltf;
							goto IL_1aff;
							IL_1aff:
							num = 342;
							if ((iv.vt_mat_index_f <= 6) | (iv.vt_mat_index_f >= 14))
							{
								goto IL_1b24;
							}
							goto IL_1b4a;
							IL_1b24:
							num = 343;
							num26 = 1.5;
							goto IL_1b36;
							IL_1b36:
							num = 344;
							num27 = 2.0;
							goto IL_1b7f;
							IL_1b4a:
							num = 346;
							if (iv.vt_mat_index_f > 7)
							{
								goto IL_1b5b;
							}
							goto IL_1b7f;
							IL_1b5b:
							num = 347;
							num26 = 4.0;
							goto IL_1b6d;
							IL_1b6d:
							num = 348;
							num27 = 4.0;
							goto IL_1b7f;
							IL_1b7f:
							num = 350;
							switch (iv.vt_index_f)
							{
							case 0:
							case 1:
								break;
							case 24:
							case 36:
								goto IL_1c76;
							case 38:
							case 39:
								goto IL_1cb5;
							case 6:
							case 7:
							case 18:
							case 19:
							case 26:
							case 27:
							case 29:
							case 30:
							case 31:
							case 32:
							case 33:
								goto IL_1cfe;
							case 8:
								goto IL_1d12;
							default:
								goto IL_1d7f;
							}
							goto IL_1c37;
							IL_1d7f:
							num = 369;
							num7 = 0.0;
							goto IL_1d91;
							IL_1d12:
							num = 366;
							num7 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.05 * 0.1 * 1.0 * mdlPackingCalc.rho[iv.vt_mat_index_f];
							goto IL_1d91;
							IL_1cfe:
							num = 363;
							num7 = 0.0;
							goto IL_1d91;
							IL_1cb5:
							num = 360;
							num7 = 1.2 * iv.n_ak * iv.diam_av * 0.25 * 1.5 * mdlPackingCalc.rho[iv.vt_mat_index_f];
							goto IL_1d91;
							IL_1c76:
							num = 357;
							num7 = iv.n_ak * iv.diam_av * 0.25 * 1.5 * mdlPackingCalc.rho[iv.vt_mat_index_f];
							goto IL_1d91;
							IL_1c37:
							num = 354;
							num7 = iv.n_ak * iv.diam_av * 0.15 * 1.5 * mdlPackingCalc.rho[iv.vt_mat_index_f];
							goto IL_1d91;
							IL_1d91:
							num = 371;
							switch (iv.vt_index_f)
							{
							case 0:
							case 1:
							case 2:
							case 8:
							case 20:
							case 28:
							case 33:
							case 34:
							case 36:
							case 38:
								break;
							case 3:
							case 4:
							case 5:
							case 6:
							case 7:
							case 18:
							case 19:
							case 22:
							case 23:
							case 24:
							case 26:
							case 27:
							case 29:
							case 30:
							case 31:
							case 32:
							case 39:
								goto IL_1fb8;
							default:
								goto IL_210f;
							}
							goto IL_1e49;
							IL_1fb8:
							num = 383;
							num28 = 2.0 * iv.n_ak * ((iv.diam_av - num22 / 1000.0) * (mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] / 1000.0) + mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] / 1000.0 * (num25 / 1000.0));
							goto IL_202e;
							IL_202e:
							num = 384;
							num5 = num28 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * (num27 / 1000.0);
							goto IL_205e;
							IL_205e:
							num = 385;
							num29 = 2.0 * iv.diam * (mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] / 1000.0);
							goto IL_2096;
							IL_2096:
							num = 386;
							num6 = num29 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * (num27 / 1000.0);
							goto IL_20c6;
							IL_20c6:
							num = 387;
							iv.weight_vtf = num5 + num6;
							goto IL_20d9;
							IL_20d9:
							num = 388;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(iv.weight_vtf * 1.2 + num7, "####0"));
							goto IL_210f;
							IL_1e49:
							num = 375;
							num30 = 2.0 * (num26 / 1000.0) * (iv.diam_av * ((mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] + num25 / 2.0) / 1000.0) + num25 / 1000.0 * (mdlSulcolGlobals.h_AK[(int)Math.Round(iv.i_h_ak)] / 1000.0));
							goto IL_1ec4;
							IL_1ec4:
							num = 376;
							num5 = iv.n_ak * num30 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_1eef;
							IL_1eef:
							num = 377;
							num31 = 2.0 * (num27 / 1000.0) * (iv.diam * ((num8 + num22 / 2.0) / 1000.0) + num22 / 1000.0 * (num8 / 1000.0));
							goto IL_1f48;
							IL_1f48:
							num = 378;
							num6 = (double)iv.n_HK_vtf * num31 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_1f74;
							end_IL_0000_3:
							break;
						}
						num = 392;
						iv.a_ak_vtf = num25;
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 10207;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_NONE(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			short vt_index_f = default(short);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						vt_index_f = iv.vt_index_f;
						goto IL_000a;
					case 361:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000a;
								case 5:
									goto IL_0014;
								case 6:
									goto IL_0026;
								case 7:
									goto IL_0031;
								case 9:
									goto IL_004b;
								case 10:
									goto IL_004e;
								case 8:
								case 11:
								case 12:
									goto IL_0061;
								case 13:
									goto IL_0074;
								case 14:
									goto IL_0087;
								case 15:
									goto IL_009a;
								case 16:
									goto IL_00ad;
								case 17:
									goto end_IL_0000_2;
								case 20:
									num = 20;
									modErrorHandling.ErrorHandler("Internal.Verteiler_NONE");
									goto case 21;
								case 21:
									num = 21;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 2:
								case 18:
								case 19:
								case 22:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00ad:
						num = 16;
						iv.cost_total_vtf = 0.0;
						break;
						IL_000a:
						num = 4;
						if (vt_index_f != 17)
						{
							goto end_IL_0000_3;
						}
						goto IL_0014;
						IL_0014:
						num = 5;
						iv.d_hole_vtf = 0.0;
						goto IL_0026;
						IL_0026:
						num = 6;
						if (!iv.mixbed_f)
						{
							goto IL_0031;
						}
						goto IL_004b;
						IL_0031:
						num = 7;
						iv.height_vtf = iv.h_AK_vtf + iv.h_HK_vtf;
						goto IL_0061;
						IL_004b:
						num = 9;
						goto IL_004e;
						IL_004e:
						num = 10;
						iv.height_vtf = 0.0;
						goto IL_0061;
						IL_0061:
						num = 12;
						iv.weight_vtf = 0.0;
						goto IL_0074;
						IL_0074:
						num = 13;
						iv.cost_f1_vt = 0.0;
						goto IL_0087;
						IL_0087:
						num = 14;
						iv.cost_f2_vt = 0.0;
						goto IL_009a;
						IL_009a:
						num = 15;
						iv.cost_f3_vt = 0.0;
						goto IL_00ad;
						end_IL_0000_2:
						break;
					}
					num = 17;
					iv.style_vtf = Conversions.ToDouble("000");
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 361;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_VRD(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			short vt_index_f = default(short);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						vt_index_f = iv.vt_index_f;
						goto IL_000b;
					case 602:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000b;
								case 5:
									goto IL_0016;
								case 6:
									goto IL_003d;
								case 7:
									goto IL_0061;
								case 8:
									goto IL_0086;
								case 9:
									goto IL_00a1;
								case 10:
									goto IL_00c3;
								case 11:
									goto IL_00d1;
								case 12:
								case 13:
									goto IL_00dd;
								case 14:
									goto IL_00ec;
								case 15:
									goto IL_0111;
								case 16:
									goto IL_0137;
								case 17:
									goto IL_014b;
								case 18:
									goto IL_015f;
								case 19:
									goto IL_0173;
								case 20:
									goto IL_0187;
								case 21:
									goto end_IL_0000_2;
								case 24:
									num = 24;
									modErrorHandling.ErrorHandler("Internal.Verteiler_VRD");
									goto case 25;
								case 25:
									num = 25;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 2:
								case 22:
								case 23:
								case 26:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0187:
						num = 20;
						iv.style_vtf = Conversions.ToDouble("000");
						break;
						IL_000b:
						num = 4;
						if (vt_index_f != 16)
						{
							goto end_IL_0000_3;
						}
						goto IL_0016;
						IL_0016:
						num = 5;
						num5 = iv.ltf * (1.0 / iv.roltf) / 3600.0;
						goto IL_003d;
						IL_003d:
						num = 6;
						iv.vt_diam_rohr_f = Math.Sqrt(num5 * 4.0 / Math.PI);
						goto IL_0061;
						IL_0061:
						num = 7;
						iv.vt_diam_rohr_f = Conversions.ToDouble(Strings.Format(iv.vt_diam_rohr_f, "#0.00"));
						goto IL_0086;
						IL_0086:
						num = 8;
						iv.height_vtf = iv.vt_diam_rohr_f * 1000.0;
						goto IL_00a1;
						IL_00a1:
						num = 9;
						iv.vt_anzrohre_f = checked((short)Math.Round(iv.diamf / 0.3));
						goto IL_00c3;
						IL_00c3:
						num = 10;
						if (iv.vt_anzrohre_f == 0)
						{
							goto IL_00d1;
						}
						goto IL_00dd;
						IL_00d1:
						num = 11;
						iv.vt_anzrohre_f = 2;
						goto IL_00dd;
						IL_00dd:
						num = 13;
						num6 = num5 / (double)iv.vt_anzrohre_f;
						goto IL_00ec;
						IL_00ec:
						num = 14;
						iv.vt_diam_srohre_f = Math.Sqrt(num6 * 4.0 / Math.PI);
						goto IL_0111;
						IL_0111:
						num = 15;
						iv.vt_diam_srohre_f = Conversions.ToDouble(Strings.Format(iv.vt_diam_srohre_f, "#0.00"));
						goto IL_0137;
						IL_0137:
						num = 16;
						iv.cost_f1_vt = 1.0;
						goto IL_014b;
						IL_014b:
						num = 17;
						iv.cost_f2_vt = 1.0;
						goto IL_015f;
						IL_015f:
						num = 18;
						iv.cost_f3_vt = 1.0;
						goto IL_0173;
						IL_0173:
						num = 19;
						iv.cost_total_vtf = 1.0;
						goto IL_0187;
						end_IL_0000_2:
						break;
					}
					num = 21;
					iv.weight_vtf = 0.0;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 602;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_VRG(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num14 = default(double);
			double num15 = default(double);
			double num16 = default(double);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			double num20 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						switch (iv.vt_index_f)
						{
						case 9:
						case 10:
							break;
						default:
							goto end_IL_0000;
						}
						goto IL_001f;
					case 2492:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 5:
									goto IL_001f;
								case 6:
									goto IL_002c;
								case 7:
									goto IL_003b;
								case 8:
								case 9:
									goto IL_0046;
								case 10:
									goto IL_0099;
								case 11:
									goto IL_00aa;
								case 12:
									goto IL_00db;
								case 13:
									goto IL_00ed;
								case 14:
									goto IL_0103;
								case 15:
									goto IL_0110;
								case 16:
									goto IL_0130;
								case 17:
									goto IL_013b;
								case 18:
									goto IL_014c;
								case 19:
									goto IL_0175;
								case 20:
									goto IL_0189;
								case 21:
									goto IL_0199;
								case 22:
									goto IL_01ad;
								case 24:
									goto IL_01c0;
								case 25:
									goto IL_01e2;
								case 26:
									goto IL_01f6;
								case 27:
									goto IL_0204;
								case 29:
									goto IL_0217;
								case 30:
									goto IL_0239;
								case 31:
									goto IL_024d;
								case 32:
									goto IL_025b;
								case 34:
									goto IL_026e;
								case 35:
									goto IL_0290;
								case 36:
									goto IL_02a4;
								case 37:
									goto IL_02b2;
								case 39:
									goto IL_02c2;
								case 40:
									goto IL_02c6;
								case 41:
									goto IL_02da;
								case 42:
									goto IL_02e8;
								case 23:
								case 28:
								case 33:
								case 38:
								case 43:
								case 44:
									goto IL_02f6;
								case 45:
									goto IL_030c;
								case 46:
									goto IL_032b;
								case 47:
									goto IL_033c;
								case 48:
									goto IL_0362;
								case 49:
									goto IL_0374;
								case 50:
									goto IL_038a;
								case 51:
									goto IL_039e;
								case 52:
									goto IL_03f1;
								case 53:
									goto IL_041b;
								case 54:
									goto IL_0441;
								case 55:
									goto IL_0463;
								case 57:
									goto IL_0474;
								case 58:
									goto IL_0482;
								case 56:
								case 59:
								case 60:
									goto IL_0491;
								case 61:
									goto IL_04dc;
								case 62:
									goto IL_0528;
								case 63:
									goto IL_056c;
								case 64:
									goto IL_0586;
								case 65:
									goto IL_05c7;
								case 66:
									goto IL_05fc;
								case 67:
									goto IL_0629;
								case 68:
									goto IL_0637;
								case 69:
									goto IL_0653;
								case 70:
									goto IL_0668;
								case 71:
									goto IL_0682;
								case 73:
								case 75:
									goto IL_06ac;
								case 77:
								case 78:
									goto IL_06c2;
								case 80:
								case 81:
									goto IL_06d8;
								case 83:
								case 84:
									goto IL_06ee;
								case 86:
								case 87:
									goto IL_0704;
								case 72:
								case 76:
								case 79:
								case 82:
								case 85:
								case 88:
								case 89:
									goto IL_0718;
								case 90:
									goto IL_072b;
								case 91:
									goto IL_0764;
								case 92:
									goto IL_0778;
								case 93:
									goto IL_078c;
								case 94:
									goto IL_07a0;
								case 95:
									goto IL_07b4;
								case 96:
									goto IL_07c9;
								case 97:
									goto end_IL_0000_3;
								case 100:
									num = 100;
									modErrorHandling.ErrorHandler("Internal.Verteiler_VRG");
									goto case 101;
								case 101:
									num = 101;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 98:
								case 99:
								case 102:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_07c9:
						num = 96;
						iv.h_AK_vtf = num5;
						break;
						IL_001f:
						num = 5;
						if (iv.quality_index_f != 0)
						{
							goto IL_002c;
						}
						goto IL_0046;
						IL_002c:
						num = 6;
						iv.quality_txt_f = "vg";
						goto IL_003b;
						IL_003b:
						num = 7;
						iv.quality_index_f = 0;
						goto IL_0046;
						IL_0046:
						num = 9;
						num6 = iv.lmaxf / 100.0 * (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * iv.Igtf / 3600.0;
						goto IL_0099;
						IL_0099:
						num = 10;
						num7 = num6 / 0.4;
						goto IL_00aa;
						IL_00aa:
						num = 11;
						num5 = checked((short)Math.Round(Math.Sqrt(num7 * 4.0 / Math.PI) * 1000.0));
						goto IL_00db;
						IL_00db:
						num = 12;
						num8 = num5 / 1000.0;
						goto IL_00ed;
						IL_00ed:
						num = 13;
						num8 = mdlSupport.Max(0.025, num8);
						goto IL_0103;
						IL_0103:
						num = 14;
						iv.vt_diam_rohr_f = num8;
						goto IL_0110;
						IL_0110:
						num = 15;
						num9 = checked(2 * (short)Math.Round(iv.diam / 0.08));
						goto IL_0130;
						IL_0130:
						num = 16;
						num10 = num6 / num9;
						goto IL_013b;
						IL_013b:
						num = 17;
						num11 = num10 / 0.2;
						goto IL_014c;
						IL_014c:
						num = 18;
						num12 = Math.Sqrt(4.0 * num11 / Math.PI) * 1000.0;
						goto IL_0175;
						IL_0175:
						num = 19;
						num12 = mdlSupport.Max(14.0, num12);
						goto IL_0189;
						IL_0189:
						num = 20;
						if (num12 == 14.0)
						{
							goto IL_0199;
						}
						goto IL_01c0;
						IL_0199:
						num = 21;
						iv.style_vt_z3 = 2.0;
						goto IL_01ad;
						IL_01ad:
						num = 22;
						num11 = 4.7E-05;
						goto IL_02f6;
						IL_01c0:
						num = 24;
						if (num12 > 14.0 && num12 <= 18.0)
						{
							goto IL_01e2;
						}
						goto IL_0217;
						IL_01e2:
						num = 25;
						iv.style_vt_z3 = 2.0;
						goto IL_01f6;
						IL_01f6:
						num = 26;
						num11 = 6E-05;
						goto IL_0204;
						IL_0204:
						num = 27;
						num12 = 18.0;
						goto IL_02f6;
						IL_0217:
						num = 29;
						if (num12 > 18.0 && num12 <= 22.0)
						{
							goto IL_0239;
						}
						goto IL_026e;
						IL_0239:
						num = 30;
						iv.style_vt_z3 = 4.0;
						goto IL_024d;
						IL_024d:
						num = 31;
						num11 = 0.00011;
						goto IL_025b;
						IL_025b:
						num = 32;
						num12 = 22.0;
						goto IL_02f6;
						IL_026e:
						num = 34;
						if (num12 > 22.0 && num12 <= 28.5)
						{
							goto IL_0290;
						}
						goto IL_02c2;
						IL_0290:
						num = 35;
						iv.style_vt_z3 = 6.0;
						goto IL_02a4;
						IL_02a4:
						num = 36;
						num11 = 0.00025;
						goto IL_02b2;
						IL_02b2:
						num = 37;
						num12 = 28.5;
						goto IL_02f6;
						IL_02c2:
						num = 39;
						goto IL_02c6;
						IL_02c6:
						num = 40;
						iv.style_vt_z3 = 6.0;
						goto IL_02da;
						IL_02da:
						num = 41;
						num11 = 0.00043;
						goto IL_02e8;
						IL_02e8:
						num = 42;
						num12 = 35.0;
						goto IL_02f6;
						IL_02f6:
						num = 44;
						iv.vt_diam_srohre_f = num12 / 1000.0;
						goto IL_030c;
						IL_030c:
						num = 45;
						num13 = iv.Igtf * (iv.lmaxf / 100.0);
						goto IL_032b;
						IL_032b:
						num = 46;
						num14 = num12 * 1.15;
						goto IL_033c;
						IL_033c:
						num = 47;
						num15 = Math.Pow(iv.lmaxf / iv.lslf, 2.0) * num14;
						goto IL_0362;
						IL_0362:
						num = 48;
						num16 = num15 * 1.15;
						goto IL_0374;
						IL_0374:
						num = 49;
						num16 = mdlSupport.Max(250.0, num16);
						goto IL_038a;
						IL_038a:
						num = 50;
						iv.height_vtf = checked((short)Math.Round(num16));
						goto IL_039e;
						IL_039e:
						num = 51;
						num17 = Math.Sqrt(4.0 / Math.PI * (num13 / (3600.0 * Conversions.ToDouble(iv.vd_txt_f) * Math.Sqrt(19.62 * num15 / 1000.0) * 0.67)));
						goto IL_03f1;
						IL_03f1:
						num = 52;
						iv.d_hole_vtf = Conversions.ToDouble(Strings.Format(num17 * 1000.0, "0.0"));
						goto IL_041b;
						IL_041b:
						num = 53;
						iv.d_hole_vtf = Conversions.ToDouble(Strings.Format(iv.d_hole_vtf, "##0.0"));
						goto IL_0441;
						IL_0441:
						num = 54;
						if ((iv.vt_mat_index_f <= 6) | (iv.vt_mat_index_f >= 14))
						{
							goto IL_0463;
						}
						goto IL_0474;
						IL_0463:
						num = 55;
						num18 = 0.002;
						goto IL_0491;
						IL_0474:
						num = 57;
						if (iv.vt_mat_index_f > 7)
						{
							goto IL_0482;
						}
						goto IL_0491;
						IL_0482:
						num = 58;
						num18 = 0.004;
						goto IL_0491;
						IL_0491:
						num = 60;
						num19 = Math.PI / 4.0 * (num9 / 2.0) * (iv.diam - num5 / 1000.0) * num11 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
						goto IL_04dc;
						IL_04dc:
						num = 61;
						num20 = (iv.diam - num5 / 1000.0) * (num5 / 1000.0) * 4.0 * num18 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
						goto IL_0528;
						IL_0528:
						num = 62;
						num21 = 4.0 * (num5 / 1000.0) * (num16 / 1000.0) * num18 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
						goto IL_056c;
						IL_056c:
						num = 63;
						iv.weight_vtf = checked((short)Math.Round(num19 + num20 + num21));
						goto IL_0586;
						IL_0586:
						num = 64;
						num22 = Math.PI / 2.0 * num9 * (iv.diam - num5 / 1000.0) * Math.Pow(num12 / 1000.0, 2.0);
						goto IL_05c7;
						IL_05c7:
						num = 65;
						num23 = (iv.diam - num5 / 1000.0) * Math.Pow(num5 / 1000.0, 2.0);
						goto IL_05fc;
						IL_05fc:
						num = 66;
						num24 = num16 / 1000.0 * Math.Pow(num5 / 1000.0, 2.0);
						goto IL_0629;
						IL_0629:
						num = 67;
						num25 = num22 + num23 + num24;
						goto IL_0637;
						IL_0637:
						num = 68;
						num25 = Conversions.ToDouble(Strings.Format(num25, "#0.000"));
						goto IL_0653;
						IL_0653:
						num = 69;
						iv.gew_holdup_vt = num25 * iv.roltf;
						goto IL_0668;
						IL_0668:
						num = 70;
						iv.holdup_vtf = iv.gew_holdup_vt / iv.roltf;
						goto IL_0682;
						IL_0682:
						num = 71;
						switch (iv.vd_index_f)
						{
						case 0:
							break;
						case 1:
							goto IL_06c2;
						case 2:
							goto IL_06d8;
						case 4:
							goto IL_06ee;
						case 5:
							goto IL_0704;
						default:
							goto IL_0718;
						}
						goto IL_06ac;
						IL_0704:
						num = 87;
						iv.style_vt_z1 = 0.0;
						goto IL_0718;
						IL_06ee:
						num = 84;
						iv.style_vt_z1 = 7.0;
						goto IL_0718;
						IL_06d8:
						num = 81;
						iv.style_vt_z1 = 5.0;
						goto IL_0718;
						IL_06c2:
						num = 78;
						iv.style_vt_z1 = 4.0;
						goto IL_0718;
						IL_06ac:
						num = 75;
						iv.style_vt_z1 = 3.0;
						goto IL_0718;
						IL_0718:
						num = 89;
						iv.style_vt_z2 = iv.n_HK_vtf;
						goto IL_072b;
						IL_072b:
						num = 90;
						iv.style_vtf = Conversions.ToDouble(Conversions.ToString(iv.style_vt_z1) + Conversions.ToString(iv.style_vt_z2) + Conversions.ToString(iv.style_vt_z3));
						goto IL_0764;
						IL_0764:
						num = 91;
						iv.cost_f1_vt = 1.0;
						goto IL_0778;
						IL_0778:
						num = 92;
						iv.cost_f2_vt = 1.0;
						goto IL_078c;
						IL_078c:
						num = 93;
						iv.cost_f3_vt = 1.0;
						goto IL_07a0;
						IL_07a0:
						num = 94;
						iv.cost_total_vtf = 1.0;
						goto IL_07b4;
						IL_07b4:
						num = 95;
						iv.h_HK_vtf = iv.height_vtf - num5;
						goto IL_07c9;
						end_IL_0000_3:
						break;
					}
					num = 97;
					iv.a_ak_vtf = num12;
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 2492;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_VRGS(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			short vt_index_f = default(short);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						vt_index_f = iv.vt_index_f;
						goto IL_000b;
					case 587:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000b;
								case 5:
									goto IL_0016;
								case 6:
									goto IL_002a;
								case 7:
									goto IL_003d;
								case 8:
									goto IL_0050;
								case 9:
									goto IL_0063;
								case 10:
									goto IL_008b;
								case 11:
									goto IL_00aa;
								case 12:
									goto IL_00c4;
								case 13:
									goto IL_00d0;
								case 14:
									goto IL_00e0;
								case 15:
									goto IL_0105;
								case 16:
									goto IL_012b;
								case 17:
									goto IL_013b;
								case 18:
									goto IL_0151;
								case 19:
									goto IL_0165;
								case 20:
									goto IL_0179;
								case 21:
									goto end_IL_0000_2;
								case 24:
									num = 24;
									modErrorHandling.ErrorHandler("Internal.Verteiler_VRGS");
									goto case 25;
								case 25:
									num = 25;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 2:
								case 22:
								case 23:
								case 26:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0179:
						num = 20;
						iv.cost_f3_vt = 1.0;
						break;
						IL_000b:
						num = 4;
						if (vt_index_f != 12)
						{
							goto end_IL_0000_3;
						}
						goto IL_0016;
						IL_0016:
						num = 5;
						iv.style_vtf = Conversions.ToDouble("000");
						goto IL_002a;
						IL_002a:
						num = 6;
						iv.weight_vtf = 0.0;
						goto IL_003d;
						IL_003d:
						num = 7;
						iv.d_hole_vtf = 0.0;
						goto IL_0050;
						IL_0050:
						num = 8;
						iv.height_vtf = 0.0;
						goto IL_0063;
						IL_0063:
						num = 9;
						num5 = iv.ltf * (1.0 / iv.roltf) / 3600.0;
						goto IL_008b;
						IL_008b:
						num = 10;
						num6 = Math.Sqrt(num5 * 4.0 / (Math.PI * 2.0 / 5.0));
						goto IL_00aa;
						IL_00aa:
						num = 11;
						num6 = Conversions.ToDouble(Strings.Format(num6, "#0.00"));
						goto IL_00c4;
						IL_00c4:
						num = 12;
						iv.vt_diam_rohr_f = num6;
						goto IL_00d0;
						IL_00d0:
						num = 13;
						num5 /= 4.0;
						goto IL_00e0;
						IL_00e0:
						num = 14;
						iv.vt_diam_srohre_f = Math.Sqrt(num5 * 4.0 / (Math.PI / 5.0));
						goto IL_0105;
						IL_0105:
						num = 15;
						iv.vt_diam_srohre_f = Conversions.ToDouble(Strings.Format(iv.vt_diam_srohre_f, "#0.00"));
						goto IL_012b;
						IL_012b:
						num = 16;
						num7 = 5.0 * num6;
						goto IL_013b;
						IL_013b:
						num = 17;
						iv.height_vtf = num7 * 1000.0;
						goto IL_0151;
						IL_0151:
						num = 18;
						iv.cost_f1_vt = 1.0;
						goto IL_0165;
						IL_0165:
						num = 19;
						iv.cost_f2_vt = 1.0;
						goto IL_0179;
						end_IL_0000_2:
						break;
					}
					num = 21;
					iv.cost_total_vtf = 1.0;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 587;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_VRZ(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			short vt_index_f = default(short);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						vt_index_f = iv.vt_index_f;
						goto IL_000b;
					case 387:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_000b;
								case 5:
									goto IL_0016;
								case 6:
									goto IL_003d;
								case 7:
									goto IL_005b;
								case 8:
									goto IL_0074;
								case 9:
									goto IL_007f;
								case 10:
									goto IL_008f;
								case 11:
									goto IL_00a5;
								case 12:
									goto IL_00b9;
								case 13:
									goto IL_00cd;
								case 14:
									goto end_IL_0000_2;
								case 17:
									num = 17;
									modErrorHandling.ErrorHandler("Internal.Verteiler_VRZ");
									goto case 18;
								case 18:
									num = 18;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 2:
								case 15:
								case 16:
								case 19:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00cd:
						num = 13;
						iv.cost_f3_vt = 1.0;
						break;
						IL_000b:
						num = 4;
						if (vt_index_f != 11)
						{
							goto end_IL_0000_3;
						}
						goto IL_0016;
						IL_0016:
						num = 5;
						num5 = iv.ltf * (1.0 / iv.roltf) / 3600.0;
						goto IL_003d;
						IL_003d:
						num = 6;
						num6 = Math.Sqrt(num5 * 4.0 / 4.71238898038469);
						goto IL_005b;
						IL_005b:
						num = 7;
						num6 = Conversions.ToDouble(Strings.Format(num6, "#0.00"));
						goto IL_0074;
						IL_0074:
						num = 8;
						iv.vt_diam_rohr_f = num6;
						goto IL_007f;
						IL_007f:
						num = 9;
						num7 = 5.0 * num6;
						goto IL_008f;
						IL_008f:
						num = 10;
						iv.height_vtf = num7 * 1000.0;
						goto IL_00a5;
						IL_00a5:
						num = 11;
						iv.cost_f1_vt = 1.0;
						goto IL_00b9;
						IL_00b9:
						num = 12;
						iv.cost_f2_vt = 1.0;
						goto IL_00cd;
						end_IL_0000_2:
						break;
					}
					num = 14;
					iv.cost_total_vtf = 1.0;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 387;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_VS(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			string quality_txt_f = default(string);
			double num6 = default(double);
			short num7 = default(short);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num14 = default(double);
			double num15 = default(double);
			double num16 = default(double);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			double num20 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			double num32 = default(double);
			double num33 = default(double);
			double num34 = default(double);
			double num35 = default(double);
			short vt_index_f = default(short);
			short num36 = default(short);
			double num37 = default(double);
			short num38 = default(short);
			short num39 = default(short);
			double num40 = default(double);
			double num41 = default(double);
			double num42 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							switch (iv.vt_index_f)
							{
							case 13:
							case 14:
							case 15:
							case 21:
							case 35:
								break;
							default:
								goto end_IL_0000;
							}
							goto IL_0073;
						case 5464:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 5:
										goto IL_0073;
									case 7:
									case 8:
										goto IL_007f;
									case 9:
										goto IL_00a2;
									case 11:
										goto IL_00ac;
									case 12:
										goto IL_00c0;
									case 14:
										goto IL_00ca;
									case 15:
										goto IL_00de;
									case 17:
									case 18:
										goto IL_00e8;
									case 19:
										goto IL_00f8;
									case 6:
									case 10:
									case 13:
									case 16:
									case 20:
									case 21:
										goto IL_0100;
									case 22:
										goto IL_010d;
									case 24:
										goto IL_011e;
									case 25:
										goto IL_0122;
									case 23:
									case 26:
									case 27:
										goto IL_0131;
									case 28:
										goto IL_0147;
									case 29:
										goto IL_01ae;
									case 30:
										goto IL_01d4;
									case 31:
										goto IL_0242;
									case 32:
										goto IL_0262;
									case 33:
										goto IL_02d1;
									case 34:
										goto IL_02dc;
									case 35:
										goto IL_030a;
									case 36:
										goto IL_032a;
									case 37:
										goto IL_0345;
									case 39:
										goto IL_035b;
									case 40:
										goto IL_0376;
									case 38:
									case 41:
									case 42:
										goto IL_038a;
									case 43:
										goto IL_03a7;
									case 45:
										goto IL_03c0;
									case 46:
										goto IL_03f0;
									case 48:
										goto IL_0409;
									case 49:
										goto IL_043c;
									case 51:
										goto IL_0452;
									case 52:
										goto IL_0461;
									case 53:
										goto IL_0477;
									case 55:
										goto IL_048d;
									case 56:
										goto IL_0491;
									case 44:
									case 47:
									case 50:
									case 54:
									case 57:
									case 58:
									case 59:
										goto IL_04a5;
									case 60:
										goto IL_04bb;
									case 62:
										goto IL_04d1;
									case 63:
										goto IL_04ff;
									case 65:
										goto IL_0515;
									case 66:
										goto IL_0519;
									case 61:
									case 64:
									case 67:
									case 68:
										goto IL_052d;
									case 69:
										goto IL_0566;
									case 70:
										goto IL_057a;
									case 71:
										goto IL_058e;
									case 72:
										goto IL_05a2;
									case 73:
										goto IL_05b6;
									case 74:
										goto IL_05c5;
									case 75:
										goto IL_05d4;
									case 77:
										goto IL_05e5;
									case 78:
										goto IL_05e9;
									case 79:
										goto IL_05ff;
									case 81:
										goto IL_0610;
									case 82:
										goto IL_0626;
									case 84:
										goto IL_0637;
									case 85:
										goto IL_063b;
									case 76:
									case 80:
									case 83:
									case 86:
									case 87:
									case 88:
										goto IL_064a;
									case 89:
										goto IL_065c;
									case 90:
										goto IL_0694;
									case 91:
										goto IL_06ab;
									case 92:
										goto IL_06b9;
									case 93:
										goto IL_06ce;
									case 94:
										goto IL_06e4;
									case 95:
										goto IL_06fa;
									case 96:
										goto IL_0720;
									case 97:
										goto IL_0739;
									case 98:
										goto IL_0781;
									case 100:
										goto IL_07aa;
									case 101:
										goto IL_07ae;
									case 102:
										goto IL_0804;
									case 103:
										goto IL_0813;
									case 104:
										goto IL_0825;
									case 105:
										goto IL_086e;
									case 107:
										goto IL_08b1;
									case 108:
										goto IL_08b5;
									case 109:
										goto IL_08c4;
									case 110:
										goto IL_08f8;
									case 106:
									case 111:
									case 112:
										goto IL_093a;
									case 113:
										goto IL_0949;
									case 115:
										goto IL_0967;
									case 118:
										goto IL_0988;
									case 119:
										goto IL_098c;
									case 120:
										goto IL_09a5;
									case 122:
										goto IL_09de;
									case 123:
										goto IL_09f7;
									case 114:
									case 116:
									case 117:
									case 121:
									case 124:
									case 125:
									case 126:
										goto IL_0a2e;
									case 127:
										goto IL_0aa0;
									case 128:
										goto IL_0ad7;
									case 129:
										goto IL_0b34;
									case 99:
									case 130:
									case 131:
										goto IL_0b65;
									case 132:
										goto IL_0b74;
									case 133:
										goto IL_0b90;
									case 134:
										goto IL_0ba2;
									case 135:
										goto IL_0bc1;
									case 136:
										goto IL_0bda;
									case 137:
									case 138:
										goto IL_0bf1;
									case 139:
										goto IL_0c03;
									case 140:
										goto IL_0c15;
									case 142:
										goto IL_0c2e;
									case 143:
										goto IL_0c35;
									case 144:
										goto IL_0c47;
									case 141:
									case 145:
									case 146:
										goto IL_0c86;
									case 147:
										goto IL_0cc1;
									case 148:
									case 149:
										goto IL_0cd0;
									case 151:
									case 152:
										goto IL_0ce0;
									case 153:
										goto IL_0ced;
									case 150:
									case 154:
									case 155:
										goto IL_0d58;
									case 156:
										goto IL_0d84;
									case 157:
										goto IL_0de1;
									case 158:
										goto IL_0e12;
									case 159:
										goto IL_0e27;
									case 160:
										goto IL_0e5b;
									case 162:
										goto IL_0e74;
									case 163:
										goto IL_0e8d;
									case 165:
										goto IL_0ea6;
									case 166:
										goto IL_0ead;
									case 161:
									case 164:
									case 167:
									case 168:
										goto IL_0ec4;
									case 169:
										goto IL_0ee0;
									case 170:
										goto IL_0f05;
									case 172:
										goto IL_0f11;
									case 173:
										goto IL_0f22;
									case 171:
									case 174:
									case 175:
										goto IL_0f2c;
									case 176:
										goto IL_0f66;
									case 177:
										goto IL_0f85;
									case 178:
										goto IL_0fd2;
									case 179:
										goto IL_100c;
									case 180:
										goto IL_101a;
									case 182:
									case 183:
										goto IL_1029;
									case 181:
									case 184:
										goto IL_1040;
									case 185:
										goto IL_105c;
									case 186:
										goto IL_1070;
									case 188:
										goto IL_1085;
									case 189:
										goto IL_1099;
									case 191:
										goto IL_10ae;
									case 192:
										goto IL_10b5;
									case 187:
									case 190:
									case 193:
									case 194:
									case 195:
									case 196:
										goto IL_10c8;
									case 197:
										goto IL_1112;
									case 199:
										goto IL_1126;
									case 200:
										goto IL_112d;
									case 198:
									case 201:
									case 202:
										goto IL_113f;
									case 203:
										goto end_IL_0000_3;
									case 206:
										num = 206;
										modErrorHandling.ErrorHandler("Internal.Verteiler_VS");
										goto case 207;
									case 207:
										num = 207;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 204:
									case 205:
									case 208:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_112d:
							num = 200;
							num5 = 0.6;
							goto IL_113f;
							IL_0073:
							num = 5;
							quality_txt_f = iv.quality_txt_f;
							goto IL_007f;
							IL_007f:
							num = 8;
							if (Operators.CompareString(quality_txt_f, "g", TextCompare: false) == 0 || Operators.CompareString(quality_txt_f, "vg", TextCompare: false) == 0)
							{
								goto IL_00a2;
							}
							goto IL_00ac;
							IL_113f:
							num = 202;
							iv.vt_dp_f = num5 * 0.5 * (3.0 * Math.Pow(1.0 / num6, 2.0) - 1.0) * Math.Pow(iv.FVgtf, 2.0) / 100.0;
							break;
							IL_00ac:
							num = 11;
							if (Operators.CompareString(quality_txt_f, "m", TextCompare: false) == 0)
							{
								goto IL_00c0;
							}
							goto IL_00ca;
							IL_00c0:
							num = 12;
							num7 = 25;
							goto IL_0100;
							IL_00ca:
							num = 14;
							if (Operators.CompareString(quality_txt_f, "b", TextCompare: false) == 0)
							{
								goto IL_00de;
							}
							goto IL_00e8;
							IL_00de:
							num = 15;
							num7 = 20;
							goto IL_0100;
							IL_00e8:
							num = 18;
							iv.quality_txt_f = "g";
							goto IL_00f8;
							IL_00f8:
							num = 19;
							num7 = 30;
							goto IL_0100;
							IL_00a2:
							num = 9;
							num7 = 30;
							goto IL_0100;
							IL_0100:
							num = 21;
							if (iv.vs_foam_check_f)
							{
								goto IL_010d;
							}
							goto IL_011e;
							IL_010d:
							num = 22;
							num8 = 1.3;
							goto IL_0131;
							IL_011e:
							num = 24;
							goto IL_0122;
							IL_0122:
							num = 25;
							num8 = 1.17;
							goto IL_0131;
							IL_0131:
							num = 27;
							num6 = iv.vs_afree_f / 100.0;
							goto IL_0147;
							IL_0147:
							num = 28;
							iv.d_hole_vtf = 0.632 * Math.Sqrt(iv.Igtf * (iv.lminf / 100.0) / (3600.0 * Conversions.ToDouble(iv.vd_txt_f) * Math.Sqrt((double)num7 / 1000.0))) * 1000.0;
							goto IL_01ae;
							IL_01ae:
							num = 29;
							iv.d_hole_vtf = Conversions.ToDouble(Strings.Format(iv.d_hole_vtf, "##0.0"));
							goto IL_01d4;
							IL_01d4:
							num = 30;
							num9 = 184.0 * Math.Pow(iv.Igtf * (iv.lmaxf / 100.0) / (3600.0 * Conversions.ToDouble(iv.vd_txt_f) * Math.Pow(iv.d_hole_vtf / 1000.0, 2.0)), 2.0);
							goto IL_0242;
							IL_0242:
							num = 31;
							num10 = num9 * (iv.roltf / (iv.roltf - iv.rogtf));
							goto IL_0262;
							IL_0262:
							num = 32;
							num11 = 2.0 * Math.Pow(iv.FVgtf, 2.0) * Math.Pow(iv.lmaxf / 100.0, 2.0) / (Math.Pow(num6, 2.0) * (iv.roltf - iv.rogtf) * 9.81);
							goto IL_02d1;
							IL_02d1:
							num = 33;
							num12 = num10 + num11;
							goto IL_02dc;
							IL_02dc:
							num = 34;
							iv.height_vtf = Conversions.ToDouble(Strings.Format(num8 * num12 + 30.0, "##0"));
							goto IL_030a;
							IL_030a:
							num = 35;
							iv.height_vtf = mdlSupport.Max(300.0, iv.height_vtf);
							goto IL_032a;
							IL_032a:
							num = 36;
							if (Conversions.ToDouble(iv.vd_txt_f) == 200.0)
							{
								goto IL_0345;
							}
							goto IL_035b;
							IL_0345:
							num = 37;
							iv.style_vt_z1 = 2.0;
							goto IL_038a;
							IL_035b:
							num = 39;
							if (Conversions.ToDouble(iv.vd_txt_f) == 100.0)
							{
								goto IL_0376;
							}
							goto IL_038a;
							IL_0376:
							num = 40;
							iv.style_vt_z1 = 4.0;
							goto IL_038a;
							IL_038a:
							num = 42;
							if ((iv.vt_index_f == 15) | (iv.vt_index_f == 35))
							{
								goto IL_03a7;
							}
							goto IL_03c0;
							IL_03a7:
							num = 43;
							iv.style_vt_z2 = 1.0;
							goto IL_04a5;
							IL_03c0:
							num = 45;
							if (((iv.vt_index_f == 13) | (iv.vt_index_f == 14)) & (iv.captf < 75.0))
							{
								goto IL_03f0;
							}
							goto IL_0409;
							IL_03f0:
							num = 46;
							iv.style_vt_z2 = 0.0;
							goto IL_04a5;
							IL_0409:
							num = 48;
							if (((iv.vt_index_f == 13) | (iv.vt_index_f == 14)) & (iv.captf >= 75.0))
							{
								goto IL_043c;
							}
							goto IL_0452;
							IL_043c:
							num = 49;
							iv.style_vt_z2 = 1.0;
							goto IL_04a5;
							IL_0452:
							num = 51;
							if (iv.vt_index_f == 21)
							{
								goto IL_0461;
							}
							goto IL_04a5;
							IL_0461:
							num = 52;
							if (iv.d_hole_vtf < 5.0)
							{
								goto IL_0477;
							}
							goto IL_048d;
							IL_0477:
							num = 53;
							iv.style_vt_z2 = 1.0;
							goto IL_04a5;
							IL_048d:
							num = 55;
							goto IL_0491;
							IL_0491:
							num = 56;
							iv.style_vt_z2 = 0.0;
							goto IL_04a5;
							IL_04a5:
							num = 59;
							if (iv.height_vtf < 450.0)
							{
								goto IL_04bb;
							}
							goto IL_04d1;
							IL_04bb:
							num = 60;
							iv.style_vt_z3 = 1.0;
							goto IL_052d;
							IL_04d1:
							num = 62;
							if ((iv.height_vtf >= 450.0) & (iv.height_vtf < 600.0))
							{
								goto IL_04ff;
							}
							goto IL_0515;
							IL_04ff:
							num = 63;
							iv.style_vt_z3 = 2.0;
							goto IL_052d;
							IL_0515:
							num = 65;
							goto IL_0519;
							IL_0519:
							num = 66;
							iv.style_vt_z3 = 3.0;
							goto IL_052d;
							IL_052d:
							num = 68;
							iv.style_vtf = Conversions.ToDouble(Conversions.ToString(iv.style_vt_z1) + Conversions.ToString(iv.style_vt_z2) + Conversions.ToString(iv.style_vt_z3));
							goto IL_0566;
							IL_0566:
							num = 69;
							iv.cost_f1_vt = 1.0;
							goto IL_057a;
							IL_057a:
							num = 70;
							iv.cost_f2_vt = 1.0;
							goto IL_058e;
							IL_058e:
							num = 71;
							iv.cost_f3_vt = 1.0;
							goto IL_05a2;
							IL_05a2:
							num = 72;
							iv.cost_total_vtf = 1.0;
							goto IL_05b6;
							IL_05b6:
							num = 73;
							if (iv.vt_mat_index_f == 13)
							{
								goto IL_05c5;
							}
							goto IL_05e5;
							IL_05c5:
							num = 74;
							num13 = 0.02;
							goto IL_05d4;
							IL_05d4:
							num = 75;
							num14 = 0.01;
							goto IL_064a;
							IL_05e5:
							num = 77;
							goto IL_05e9;
							IL_05e9:
							num = 78;
							if (iv.diam < 1.5)
							{
								goto IL_05ff;
							}
							goto IL_0610;
							IL_05ff:
							num = 79;
							num15 = 0.003;
							goto IL_064a;
							IL_0610:
							num = 81;
							if (iv.diam < 3.0)
							{
								goto IL_0626;
							}
							goto IL_0637;
							IL_0626:
							num = 82;
							num15 = 0.004;
							goto IL_064a;
							IL_0637:
							num = 84;
							goto IL_063b;
							IL_063b:
							num = 85;
							num15 = 0.005;
							goto IL_064a;
							IL_064a:
							num = 88;
							if (iv.vt_index_f == 21)
							{
								goto IL_065c;
							}
							goto IL_07aa;
							IL_065c:
							num = 89;
							num16 = Math.PI * Math.Pow(0.9 * iv.diam, 2.0) / 4.0;
							goto IL_0694;
							IL_0694:
							num = 90;
							num17 = Math.PI * 9.0 / 10.0 * iv.diam;
							goto IL_06ab;
							IL_06ab:
							num = 91;
							num18 = 0.0038484510006474969;
							goto IL_06b9;
							IL_06b9:
							num = 92;
							num19 = num17 * num13 * 0.2;
							goto IL_06ce;
							IL_06ce:
							num = 93;
							num20 = (1.0 - num6) * num16 * num13;
							goto IL_06e4;
							IL_06e4:
							num = 94;
							num21 = 0.003 * Math.Sqrt(num16);
							goto IL_06fa;
							IL_06fa:
							num = 95;
							num22 = 1000.0 * mdlPackingCalc.rho[iv.vt_mat_index_f] * (num19 + num20 + num21);
							goto IL_0720;
							IL_0720:
							num = 96;
							num23 = Conversion.Int(num6 * num16 / num18) + 1.0;
							goto IL_0739;
							IL_0739:
							num = 97;
							num24 = num23 * num14 * iv.height_vtf / 1000.0 * Math.PI * 0.07 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_0781;
							IL_0781:
							num = 98;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(num22 + num24, "####0"));
							goto IL_0b65;
							IL_07aa:
							num = 100;
							goto IL_07ae;
							IL_07ae:
							num = 101;
							num25 = Math.Pow(iv.diam, 2.0) * Math.PI / 4.0 * (1.0 - num6) * num15 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_0804;
							IL_0804:
							num = 102;
							num26 = 0.002;
							goto IL_0813;
							IL_0813:
							num = 103;
							if (iv.vt_index_f == 15)
							{
								goto IL_0825;
							}
							goto IL_08b1;
							IL_0825:
							num = 104;
							num23 = Conversion.Int(num6 * (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) / 0.0038484510006474969) + 1.0;
							goto IL_086e;
							IL_086e:
							num = 105;
							num27 = num23 * num26 * iv.height_vtf / 1000.0 * 0.21991148575128555 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_093a;
							IL_08b1:
							num = 107;
							goto IL_08b5;
							IL_08b5:
							num = 108;
							num28 = 0.065;
							goto IL_08c4;
							IL_08c4:
							num = 109;
							num29 = num6 * (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) / num28;
							goto IL_08f8;
							IL_08f8:
							num = 110;
							num27 = (num28 + num29) * iv.height_vtf / 1000.0 * num26 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * 2.0;
							goto IL_093a;
							IL_093a:
							num = 112;
							if (iv.vt_index_f == 15)
							{
								goto IL_0949;
							}
							goto IL_0988;
							IL_0949:
							num = 113;
							if (Operators.CompareString(iv.vs_design_f, "C (chimney cap)", TextCompare: false) != 0)
							{
								goto IL_0967;
							}
							goto IL_0a2e;
							IL_0967:
							num = 115;
							if (Operators.CompareString(iv.vs_design_f, "F (flat cover)", TextCompare: false) != 0)
							{
							}
							goto IL_0a2e;
							IL_0988:
							num = 118;
							goto IL_098c;
							IL_098c:
							num = 119;
							if (Operators.CompareString(iv.vs_design_f, "C (chimney cap)", TextCompare: false) == 0)
							{
								goto IL_09a5;
							}
							goto IL_09de;
							IL_09a5:
							num = 120;
							num30 = 0.43 * num29 * num26 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * 0.5;
							goto IL_0a2e;
							IL_09de:
							num = 122;
							if (Operators.CompareString(iv.vs_design_f, "F (flat cover)", TextCompare: false) == 0)
							{
								goto IL_09f7;
							}
							goto IL_0a2e;
							IL_09f7:
							num = 123;
							num30 = 0.19 * num29 * num26 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * 0.5;
							goto IL_0a2e;
							IL_0a2e:
							num = 126;
							num31 = iv.diam / 0.28 * Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * 0.2 * 0.003 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0;
							goto IL_0aa0;
							IL_0aa0:
							num = 127;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(1.4 * (num25 + num27 + num30 + num32 + num31), "####0"));
							goto IL_0ad7;
							IL_0ad7:
							num = 128;
							iv.gew_holdup_vt = (1.0 - num6) * (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * iv.height_vtf / 1000.0 * iv.roltf;
							goto IL_0b34;
							IL_0b34:
							num = 129;
							iv.holdup_vtf = Conversions.ToDouble(Strings.Format(iv.gew_holdup_vt / iv.roltf, "##0.##"));
							goto IL_0b65;
							IL_0b65:
							num = 131;
							iv.vt_pipe_f = false;
							goto IL_0b74;
							IL_0b74:
							num = 132;
							if (iv.style_vt_z2 == 1.0)
							{
								goto IL_0b90;
							}
							goto IL_0cd0;
							IL_0b90:
							num = 133;
							num33 = 0.18;
							goto IL_0ba2;
							IL_0ba2:
							num = 134;
							iv.diam_pipe = iv.d_hole_vtf / 1000.0;
							goto IL_0bc1;
							IL_0bc1:
							num = 135;
							if (iv.diam_pipe < 0.012)
							{
								goto IL_0bda;
							}
							goto IL_0bf1;
							IL_0bda:
							num = 136;
							iv.diam_pipe = 0.012;
							goto IL_0bf1;
							IL_0bf1:
							num = 138;
							if (iv.vt_index_f == 21)
							{
								goto IL_0c03;
							}
							goto IL_0c2e;
							IL_0c03:
							num = 139;
							num34 = 0.003;
							goto IL_0c15;
							IL_0c15:
							num = 140;
							num35 = num16 * Conversions.ToDouble(iv.vd_txt_f);
							goto IL_0c86;
							IL_0c2e:
							num = 142;
							goto IL_0c35;
							IL_0c35:
							num = 143;
							num34 = 0.002;
							goto IL_0c47;
							IL_0c47:
							num = 144;
							num35 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * Conversions.ToDouble(iv.vd_txt_f);
							goto IL_0c86;
							IL_0c86:
							num = 146;
							num32 = iv.diam_pipe * Math.PI * num33 * num34 * mdlPackingCalc.rho[iv.vt_mat_index_f] * 1000.0 * num35;
							goto IL_0cc1;
							IL_0cc1:
							num = 147;
							iv.vt_pipe_f = true;
							goto IL_0cd0;
							IL_0cd0:
							num = 149;
							vt_index_f = iv.vt_index_f;
							goto IL_0ce0;
							IL_0ce0:
							num = 152;
							if (vt_index_f == 35)
							{
								goto IL_0ced;
							}
							goto IL_0d58;
							IL_0ced:
							num = 153;
							num32 = Math.PI * Math.Pow(iv.diam, 2.0) / 4.0 * Conversions.ToDouble(iv.vd_txt_f) * 0.063 * 0.35 * 1.0 * mdlPackingCalc.rho[iv.vt_mat_index_f];
							goto IL_0d58;
							IL_0d58:
							num = 155;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(iv.weight_vtf + num32, "####0"));
							goto IL_0d84;
							IL_0d84:
							num = 156;
							iv.gew_holdup_vt = (1.0 - num6) * (Math.Pow(iv.diam, 2.0) * Math.PI / 4.0) * iv.height_vtf / 1000.0 * iv.roltf;
							goto IL_0de1;
							IL_0de1:
							num = 157;
							iv.holdup_vtf = Conversions.ToDouble(Strings.Format(iv.gew_holdup_vt / iv.roltf, "##0.##"));
							goto IL_0e12;
							IL_0e12:
							num = 158;
							if (iv.vt_index_f != 21)
							{
								goto IL_0e27;
							}
							goto IL_10c8;
							IL_0e27:
							num = 159;
							if ((iv.diam >= 2.8) & (iv.diam <= 5.6))
							{
								goto IL_0e5b;
							}
							goto IL_0e74;
							IL_0e5b:
							num = 160;
							iv.vt_anztr_f = 1.0;
							goto IL_0ec4;
							IL_0e74:
							num = 162;
							if (iv.diam > 5.6)
							{
								goto IL_0e8d;
							}
							goto IL_0ea6;
							IL_0e8d:
							num = 163;
							iv.vt_anztr_f = 2.0;
							goto IL_0ec4;
							IL_0ea6:
							num = 165;
							goto IL_0ead;
							IL_0ead:
							num = 166;
							iv.vt_anztr_f = 0.0;
							goto IL_0ec4;
							IL_0ec4:
							num = 168;
							if (iv.vt_anztr_f != 0.0)
							{
								goto IL_0ee0;
							}
							goto IL_10c8;
							IL_0ee0:
							num = 169;
							if ((iv.vt_mat_index_f <= 5) | (iv.vt_mat_index_f >= 14))
							{
								goto IL_0f05;
							}
							goto IL_0f11;
							IL_0f05:
							num = 170;
							num36 = 1;
							goto IL_0f2c;
							IL_0f11:
							num = 172;
							if (iv.vt_mat_index_f == 6)
							{
								goto IL_0f22;
							}
							goto IL_0f2c;
							IL_0f22:
							num = 173;
							num36 = 0;
							goto IL_0f2c;
							IL_0f2c:
							num = 175;
							num37 = iv.weight_vtf * 9.81 / (Math.PI / 4.0 * Math.Pow(iv.diam, 2.0));
							goto IL_0f66;
							IL_0f66:
							num = 176;
							num38 = (short)Math.Round(mdlSulcolGlobals.rt_J_Ti[num36]);
							num39 = 0;
							goto IL_1037;
							IL_1037:
							if (num39 <= num38)
							{
								goto IL_0f85;
							}
							goto IL_1040;
							IL_0f85:
							num = 177;
							num40 = 4.0 * mdlSulcolGlobals.rt_J_T[num36, num39] * mdlPackingCalc.EModul[iv.vt_mat_index_f] * 48.0 * 0.0025 / 1000000000000.0;
							goto IL_0fd2;
							IL_0fd2:
							num = 178;
							num41 = Math.PI * Math.Pow(iv.diam, 3.0) * (iv.vt_anztr_f + 1.0);
							goto IL_100c;
							IL_100c:
							num = 179;
							num42 = num40 / num41;
							goto IL_101a;
							IL_101a:
							num = 180;
							if (!(num42 > num37))
							{
								goto IL_1029;
							}
							goto IL_1040;
							IL_1040:
							num = 184;
							iv.vt_beam_hgt_f = mdlSulcolGlobals.rt_ht_T[num36, num39];
							goto IL_105c;
							IL_105c:
							num = 185;
							if (num42 <= 5000.0)
							{
								goto IL_1070;
							}
							goto IL_1085;
							IL_1070:
							num = 186;
							iv.vt_bmtype_f = "BET5";
							goto IL_10c8;
							IL_1085:
							num = 188;
							if (num42 <= 10000.0)
							{
								goto IL_1099;
							}
							goto IL_10ae;
							IL_1099:
							num = 189;
							iv.vt_bmtype_f = "BET10";
							goto IL_10c8;
							IL_10ae:
							num = 191;
							goto IL_10b5;
							IL_10b5:
							num = 192;
							iv.vt_bmtype_f = "BET20";
							goto IL_10c8;
							IL_1029:
							num = 183;
							num39 = (short)unchecked(num39 + 1);
							goto IL_1037;
							IL_10c8:
							num = 196;
							if ((Operators.CompareString(iv.vs_design_f, "C (chimney cap)", TextCompare: false) == 0) | (Operators.CompareString(iv.vs_design_f, "L (lateral holes)", TextCompare: false) == 0) | (Operators.CompareString(iv.vs_design_f, "F (flat cover)", TextCompare: false) == 0))
							{
								goto IL_1112;
							}
							goto IL_1126;
							IL_1112:
							num = 197;
							num5 = 1.0;
							goto IL_113f;
							IL_1126:
							num = 199;
							goto IL_112d;
							end_IL_0000_3:
							break;
						}
						num = 203;
						iv.vt_dp_f = Conversions.ToDouble(Strings.Format(iv.vt_dp_f, "##0.00"));
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 5464;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void verteiler_MTS(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			double[] array = default(double[]);
			int num2 = default(int);
			int num3 = default(int);
			short vt_index_f = default(short);
			short num5 = default(short);
			double num6 = default(double);
			short num7 = default(short);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			short num11 = default(short);
			double num12 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							array = new double[3];
							goto IL_000b;
						case 1441:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 2:
										goto IL_000b;
									case 4:
									case 5:
										goto IL_0017;
									case 6:
										goto IL_0023;
									case 7:
										goto IL_002a;
									case 8:
										goto IL_003a;
									case 9:
										goto IL_004a;
									case 10:
										goto IL_005b;
									case 11:
										goto IL_0069;
									case 12:
										goto IL_0070;
									case 13:
										goto IL_00d8;
									case 14:
										goto IL_00e9;
									case 16:
									case 17:
										goto IL_00f5;
									case 15:
									case 18:
										goto IL_0108;
									case 19:
										goto IL_0119;
									case 20:
									case 21:
										goto IL_0128;
									case 22:
										goto IL_013c;
									case 23:
										goto IL_014a;
									case 24:
										goto IL_0151;
									case 25:
										goto IL_01b9;
									case 26:
										goto IL_01ca;
									case 28:
									case 29:
										goto IL_01d6;
									case 27:
									case 30:
									case 31:
										goto IL_01e9;
									case 32:
										goto IL_01f9;
									case 33:
									case 34:
										goto IL_0208;
									case 35:
										goto IL_0224;
									case 36:
										goto IL_0244;
									case 37:
										goto IL_0269;
									case 38:
										goto IL_027f;
									case 39:
										goto IL_0294;
									case 40:
										goto IL_029a;
									case 41:
										goto IL_02ba;
									case 42:
										goto IL_02f3;
									case 43:
										goto IL_0344;
									case 44:
										goto IL_036c;
									case 45:
										goto IL_03c6;
									case 46:
										goto IL_03ec;
									case 47:
										goto IL_040d;
									case 48:
										goto IL_041b;
									case 49:
										goto IL_0443;
									case 50:
										goto end_IL_0000_2;
									case 54:
										num = 54;
										modErrorHandling.ErrorHandler("Internal.Verteiler_VE_VK");
										goto case 55;
									case 55:
										num = 55;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 3:
									case 51:
									case 52:
									case 53:
									case 56:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_0443:
							num = 49;
							iv.GetSection().PackingGeometryData.Diameter.WarningMessage = mdlSulcolGlobals.note[106];
							break;
							IL_000b:
							num = 2;
							vt_index_f = iv.vt_index_f;
							goto IL_0017;
							IL_0017:
							num = 5;
							if (vt_index_f != 25)
							{
								goto end_IL_0000_3;
							}
							goto IL_0023;
							IL_0023:
							num = 6;
							num5 = 75;
							goto IL_002a;
							IL_002a:
							num = 7;
							array[0] = 1.5;
							goto IL_003a;
							IL_003a:
							num = 8;
							array[1] = 3.0;
							goto IL_004a;
							IL_004a:
							num = 9;
							array[2] = 6.0;
							goto IL_005b;
							IL_005b:
							num = 10;
							num6 = 0.0;
							goto IL_0069;
							IL_0069:
							num = 11;
							num7 = 0;
							goto IL_0070;
							IL_0070:
							num = 12;
							num8 = Math.Pow(9.0 * iv.Igtf * (iv.lmaxf / 100.0) / 3600.0 / Conversions.ToDouble(iv.vd_txt_f) / 1.7 / (array[num7] / 1000.0), 0.667);
							goto IL_00d8;
							IL_00d8:
							num = 13;
							if (num8 <= 0.075)
							{
								goto IL_00e9;
							}
							goto IL_00f5;
							IL_00e9:
							num = 14;
							num6 = array[num7];
							goto IL_0108;
							IL_00f5:
							num = 17;
							num7 = (short)unchecked(num7 + 1);
							if (num7 <= 2)
							{
								goto IL_0070;
							}
							goto IL_0108;
							IL_0108:
							num = 18;
							if (num8 < 0.037)
							{
								goto IL_0119;
							}
							goto IL_0128;
							IL_0119:
							num = 19;
							num8 = 0.037;
							goto IL_0128;
							IL_0128:
							num = 21;
							if (num8 > 0.075)
							{
								goto IL_013c;
							}
							goto IL_01e9;
							IL_013c:
							num = 22;
							num6 = 0.0;
							goto IL_014a;
							IL_014a:
							num = 23;
							num7 = 0;
							goto IL_0151;
							IL_0151:
							num = 24;
							num8 = Math.Pow(9.0 * iv.Igtf * (iv.lmaxf / 100.0) / 3600.0 / Conversions.ToDouble(iv.vd_txt_f) / 1.7 / (array[num7] / 1000.0), 0.667);
							goto IL_01b9;
							IL_01b9:
							num = 25;
							if (num8 <= 0.15)
							{
								goto IL_01ca;
							}
							goto IL_01d6;
							IL_01ca:
							num = 26;
							num6 = array[num7];
							goto IL_01e9;
							IL_01d6:
							num = 29;
							num7 = (short)unchecked(num7 + 1);
							if (num7 <= 2)
							{
								goto IL_0151;
							}
							goto IL_01e9;
							IL_01e9:
							num = 31;
							if (num6 == 0.0)
							{
								goto IL_01f9;
							}
							goto IL_0208;
							IL_01f9:
							num = 32;
							num8 = 0.15;
							goto IL_0208;
							IL_0208:
							num = 34;
							num9 = (num8 + 0.125) * 1000.0;
							goto IL_0224;
							IL_0224:
							num = 35;
							iv.d_hole_vtf = Conversions.ToDouble(Strings.Format(num6, "##0.0"));
							goto IL_0244;
							IL_0244:
							num = 36;
							iv.height_vtf = Conversions.ToDouble(Strings.Format(num9 + (double)num5, "##0"));
							goto IL_0269;
							IL_0269:
							num = 37;
							num10 = iv.diam / 3.0;
							goto IL_027f;
							IL_027f:
							num = 38;
							iv.style_vtf = Conversions.ToDouble("000");
							goto IL_0294;
							IL_0294:
							num = 39;
							num11 = 1;
							goto IL_029a;
							IL_029a:
							num = 40;
							iv.cost_total_vtf = Conversions.ToDouble(Strings.Format(num11, "0.0"));
							goto IL_02ba;
							IL_02ba:
							num = 41;
							iv.diam_av = Math.Sqrt(Math.Pow(iv.diam, 2.0) * Math.PI / 4.0);
							goto IL_02f3;
							IL_02f3:
							num = 42;
							num12 = (Math.PI / 4.0 * Math.Pow(iv.diam, 2.0) * (double)num5 / 1000.0 + iv.diam * num9 * num10 / 1000000.0) * iv.roltf;
							goto IL_0344;
							IL_0344:
							num = 43;
							iv.holdup_vtf = Conversions.ToDouble(Strings.Format(num12 / iv.roltf, "##0.##"));
							goto IL_036c;
							IL_036c:
							num = 44;
							iv.weight_vtf = 6E-05 * Math.Pow(iv.diam * 1000.0, 2.0) + 0.035 * iv.diam * 1000.0 - 9.503;
							goto IL_03c6;
							IL_03c6:
							num = 45;
							iv.weight_vtf = Conversions.ToDouble(Strings.Format(iv.weight_vtf, "####0"));
							goto IL_03ec;
							IL_03ec:
							num = 46;
							iv.h_HK_vtf = Conversions.ToDouble(Strings.Format(num9, "###0"));
							goto IL_040d;
							IL_040d:
							num = 47;
							iv.h_AK_vtf = num5;
							goto IL_041b;
							IL_041b:
							num = 48;
							if (!(iv.Igtf * (iv.lmaxf / 100.0) > 25.0))
							{
								goto end_IL_0000_3;
							}
							goto IL_0443;
							end_IL_0000_2:
							break;
						}
						num = 50;
						iv.GetSection().AddWarning(106, mdlSulcolGlobals.note[106]);
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1441;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void refresh_vdquacombo(ref string aVTType, ref ComboBox aDripPointDensityCombo, ref ComboBox aQualityCombo)
		{
			double[] array = null;
			switch (mdlSulcolGlobals.UnitTypeModel.unitType)
			{
			case mdlSulcolGlobals.UnitType.US:
				array = mdlSulcolGlobals.vt_dichte_us;
				break;
			case mdlSulcolGlobals.UnitType.SI:
				array = mdlSulcolGlobals.vt_dichte;
				break;
			}
			string text = aDripPointDensityCombo.Text;
			string text2 = aQualityCombo.Text;
			aDripPointDensityCombo.Items.Clear();
			int distributorIndex = GetDistributorIndex(ref aVTType);
			checked
			{
				if (distributorIndex >= 0)
				{
					switch (mdlSulcolGlobals.distributorTypes[distributorIndex].Family)
					{
					case "P-System":
					case "R2-System":
					case "G2-System":
						aDripPointDensityCombo.Items.Add(array[5]);
						aDripPointDensityCombo.Items.Add(array[4]);
						aDripPointDensityCombo.Items.Add(array[2]);
						aDripPointDensityCombo.Items.Add(array[1]);
						break;
					case "G-System":
					case "R-System":
						aDripPointDensityCombo.Items.Add(array[5]);
						aDripPointDensityCombo.Items.Add(array[4]);
						aDripPointDensityCombo.Items.Add(array[2]);
						aDripPointDensityCombo.Items.Add(array[1]);
						aDripPointDensityCombo.Items.Add(array[0]);
						break;
					case "T-System":
						aDripPointDensityCombo.Items.Add(array[4]);
						aDripPointDensityCombo.Items.Add(array[2]);
						aDripPointDensityCombo.Items.Add(array[1]);
						aDripPointDensityCombo.Items.Add(array[0]);
						break;
					case "VS-System":
						aDripPointDensityCombo.Items.Add(array[5]);
						aDripPointDensityCombo.Items.Add(array[4]);
						aDripPointDensityCombo.Items.Add(array[3]);
						aDripPointDensityCombo.Items.Add(array[1]);
						break;
					case "Spray":
					case "S-System":
						aDripPointDensityCombo.Items.Add(array[5]);
						aDripPointDensityCombo.Items.Add(array[4]);
						break;
					case "M-System":
						aDripPointDensityCombo.Items.Add(array[3]);
						break;
					case "NONE":
						aDripPointDensityCombo.Items.Add(array[6]);
						break;
					default:
					{
						short num = 6;
						do
						{
							if (num != 3)
							{
								aDripPointDensityCombo.Items.Add(array[num]);
							}
							num = (short)unchecked(num + -1);
						}
						while (num >= 0);
						break;
					}
					}
				}
				else
				{
					short num = 6;
					do
					{
						if (num != 3)
						{
							aDripPointDensityCombo.Items.Add(array[num]);
						}
						num = (short)unchecked(num + -1);
					}
					while (num >= 0);
				}
				aQualityCombo.Items.Clear();
				switch (aVTType)
				{
				case "VES":
				{
					short num = 2;
					do
					{
						aQualityCombo.Items.Add(mdlSulcolGlobals.vt_quality[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 3);
					break;
				}
				case "VKH":
				case "VEH":
				case "VRD":
				case "VSI":
				case "VSIR":
				case "VSL":
				case "VST":
				case "VSH":
				case "MTS":
				{
					short num = 1;
					do
					{
						aQualityCombo.Items.Add(mdlSulcolGlobals.vt_quality[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 3);
					break;
				}
				case "NONE":
					aQualityCombo.Items.Add(mdlSulcolGlobals.vt_quality[4]);
					break;
				default:
				{
					short num = 0;
					do
					{
						aQualityCombo.Items.Add(mdlSulcolGlobals.vt_quality[num]);
						num = (short)unchecked(num + 1);
					}
					while (num <= 3);
					break;
				}
				}
				short num2 = (short)(aDripPointDensityCombo.Items.Count - 1);
				for (short num = 0; num <= num2; num = (short)unchecked(num + 1))
				{
					if (Operators.CompareString(Support.GetItemString(aDripPointDensityCombo, num), text, TextCompare: false) == 0)
					{
						aDripPointDensityCombo.SelectedIndex = num;
						break;
					}
				}
				short num3 = (short)(aQualityCombo.Items.Count - 1);
				for (short num = 0; num <= num3; num = (short)unchecked(num + 1))
				{
					if (Operators.CompareString(Support.GetItemString(aQualityCombo, num), text2, TextCompare: false) == 0)
					{
						aQualityCombo.SelectedIndex = num;
						break;
					}
				}
			}
		}

		public static void refresh_vsdesigncombo(ref string aVTType, ref ComboBox aVsDesignCombo)
		{
			aVsDesignCombo.Items.Clear();
			if (Operators.CompareString(aVTType, "VST", TextCompare: false) == 0)
			{
				aVsDesignCombo.Items.Add(mdlSulcolGlobals.vsdesign[4]);
				return;
			}
			short num = 0;
			checked
			{
				do
				{
					aVsDesignCombo.Items.Add(mdlSulcolGlobals.vsdesign[num]);
					num = (short)unchecked(num + 1);
				}
				while (num <= 4);
			}
		}

		public static void CalculateAllPositionAndHeights()
		{
			InitializeSketchInfos();
			mdlSulcolGlobals.gProject.Column.SketchParams.Init();
			checked
			{
				for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					CSection cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num];
					CSection aSection = cSection;
					bool aInitialCalculation = false;
					CalculatePositionAndHeights(aSection, ref aInitialCalculation);
				}
				mdlSulcolGlobals.gProject.Column.SketchParams.CalculateScaleAndDefaults();
				for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					CSection cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num];
					short num2 = 0;
					do
					{
						CSection aSection2 = cSection;
						bool aInitialCalculation = true;
						CalculatePositionAndHeights(aSection2, ref aInitialCalculation);
						num2 = (short)unchecked(num2 + 1);
					}
					while (num2 <= 1);
				}
				InitManholeLabelAndRemarks();
				InitNozzleLabelsAndRemarks();
			}
		}

		private static void InitializeSketchInfos()
		{
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						switch (cSection.SectionType)
						{
						case CSection.eSectionType.stPacking:
						{
							cSection.SketchInfo.Clear();
							cSection.SectionInternals.ConicalSegmentSketchInfo.Clear();
							cSection.SectionInternals.FlanschSketchInfo.Clear();
							cSection.SectionInternals.ManholeConeSketchInfo.Clear();
							cSection.SectionInternals.OrientationGuide2SketchInfo.Clear();
							cSection.SectionInternals.OrientationGuideSketchInfo.Clear();
							cSection.SectionInternals.ReserveHeightSketchInfo.Clear();
							cSection.SectionInternals.StraightLineSketchInfo.Clear();
							short num = (short)(cSection.SectionInternals.Internals.Count - 1);
							for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
							{
								InternalBase internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(unchecked((int)num2))];
								internalBase.SketchInfo.Clear();
							}
							break;
						}
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				mdlSulcolGlobals.gProject.Column.SketchElements.Foot.Clear();
				mdlSulcolGlobals.gProject.Column.SketchElements.Head.Clear();
				mdlSulcolGlobals.gProject.Column.SketchElements.Sump.Clear();
				mdlSulcolGlobals.gProject.Column.SketchElements.Top.Clear();
				if (mdlSulcolGlobals.gProject.Column.nozzles.Count == 0)
				{
					CProject.KeyProvider.ResetCounter("L");
					CProject.KeyProvider.ResetCounter("G");
					CProject.KeyProvider.ResetCounter("S");
				}
				if (mdlSulcolGlobals.gProject.Column.Manholes.Count == 0)
				{
					CProject.KeyProvider.ResetCounter("M");
				}
			}
		}

		private static void InitManholeLabelAndRemarks()
		{
			CInternalVars cInternalVars = null;
			CColumn column = mdlSulcolGlobals.gProject.Column;
			bool flag = default(bool);
			if (column.Manholes.Count == 0)
			{
				flag = true;
			}
			checked
			{
				CSection cSection;
				if (column.SketchParams.type_colf)
				{
					IEnumerator enumerator = default(IEnumerator);
					try
					{
						enumerator = mdlSulcolGlobals.gProject.SectionController.Trays.GetEnumerator();
						while (enumerator.MoveNext())
						{
							cSection = (CSection)enumerator.Current;
							if (cSection.TrayGeometryData.HasManhole.RawValue && column.GetManholeDescription((short)cSection.SectionNumber) == null)
							{
								cInternalVars = DoInitManhole(cSection);
								column.AddManholeDescription("M", "Manhole", cInternalVars.sec, cInternalVars.get_colhgt_bm((short)14), cInternalVars.mannl_diam_f, aVisible: true);
							}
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
				for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					if (column.GetManholeDescription(num) == null)
					{
						cInternalVars = DoInitManhole((CSection)mdlSulcolGlobals.gProject.SectionController.sections[num]);
					}
					else if (~(long)Math.Round(column.GetManholeDescription(num).SketchInfo.CustomPosY) != 0)
					{
						cInternalVars = DoInitManhole((CSection)mdlSulcolGlobals.gProject.SectionController.sections[num]);
						column.GetManholeDescription(num).Position.SI = cInternalVars.get_colhgt_bm((short)14);
					}
					if (flag && cInternalVars.get_hgt_E((short)14) != 0.0 && column.GetManholeDescription(num) == null)
					{
						column.AddManholeDescription("M", "Manhole", cInternalVars.sec, cInternalVars.get_colhgt_bm((short)14), cInternalVars.mannl_diam_f, aVisible: true);
					}
				}
				cInternalVars = null;
				cSection = null;
				column = null;
				IColumnElement columnElement = null;
			}
		}

		private static CInternalVars DoInitManhole(CSection aSection)
		{
			CInternalVars cInternalVars = new CInternalVars();
			cInternalVars.Init(aSection);
			checked
			{
				if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag != 0)
				{
					CInternalVars cInternalVars2 = cInternalVars;
					int num = 14;
					double zahl = cInternalVars2.get_posy_E_arr((short)num);
					int num2 = format_colhgt(ref zahl);
					cInternalVars2.set_posy_E_arr((short)num, zahl);
					cInternalVars.set_colhgt_bm((short)14, (double)num2);
					cInternalVars.WriteBack();
				}
				return cInternalVars;
			}
		}

		private static void InitNozzleLabelsAndRemarks()
		{
			CInternalVars iv = new CInternalVars();
			CColumn column = mdlSulcolGlobals.gProject.Column;
			if (mdlSulcolGlobals.gProject.Column.SketchParams.sumpf_visible)
			{
				column.AddNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, "U_", "Liquid nozzle", 0, 0.0, column.SketchElements.DiamBottomNozzle.SI * 1000.0);
			}
			else
			{
				column.RemoveNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0);
			}
			checked
			{
				for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					CSection aSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num];
					iv.Init(aSection);
					if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag != 0)
					{
						CInternalVars cInternalVars = iv;
						CInternalVars cInternalVars2 = iv;
						CInternalVars cInternalVars3 = cInternalVars2;
						int num2 = 2;
						double zahl = cInternalVars3.get_posy_E_arr((short)num2);
						int num3 = format_colhgt(ref zahl);
						cInternalVars2.set_posy_E_arr((short)num2, zahl);
						cInternalVars.set_colhgt_bm((short)2, (double)num3);
						CInternalVars cInternalVars4 = iv;
						cInternalVars2 = iv;
						CInternalVars cInternalVars5 = cInternalVars2;
						num2 = 3;
						zahl = cInternalVars5.get_posy_E_arr((short)num2);
						int num4 = format_colhgt(ref zahl);
						cInternalVars2.set_posy_E_arr((short)num2, zahl);
						cInternalVars4.set_colhgt_bm((short)3, (double)num4);
						CInternalVars cInternalVars6 = iv;
						cInternalVars2 = iv;
						CInternalVars cInternalVars7 = cInternalVars2;
						num2 = 6;
						zahl = cInternalVars7.get_posy_E_arr((short)num2);
						int num5 = format_colhgt(ref zahl);
						cInternalVars2.set_posy_E_arr((short)num2, zahl);
						cInternalVars6.set_colhgt_bm((short)6, (double)num5);
						CInternalVars cInternalVars8 = iv;
						cInternalVars2 = iv;
						CInternalVars cInternalVars9 = cInternalVars2;
						num2 = 7;
						zahl = cInternalVars9.get_posy_E_arr((short)num2);
						int num6 = format_colhgt(ref zahl);
						cInternalVars2.set_posy_E_arr((short)num2, zahl);
						cInternalVars8.set_colhgt_bm((short)7, (double)num6);
						CInternalVars cInternalVars10 = iv;
						cInternalVars2 = iv;
						CInternalVars cInternalVars11 = cInternalVars2;
						num2 = 13;
						zahl = cInternalVars11.get_posy_E_arr((short)num2);
						int num7 = format_colhgt(ref zahl);
						cInternalVars2.set_posy_E_arr((short)num2, zahl);
						cInternalVars10.set_colhgt_bm((short)13, (double)num7);
						iv.WriteBack();
					}
					if (iv.get_hgt_E((short)2) != 0.0)
					{
						if (iv.sec == iv.maxsec)
						{
							if (mdlSulcolGlobals.gProject.Column.SketchParams.inlet_visible)
							{
								column.AddNozzleDescription(mdlSketch.NozzleType.ntGasFeed, "G", "Gas inlet", iv.sec, iv.get_colhgt_bm((short)2), iv.gasfeed_diam_f);
								column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec).Size.SI = iv.gasfeed_diam_f;
							}
							else
							{
								column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec);
							}
						}
						else
						{
							column.AddNozzleDescription(mdlSketch.NozzleType.ntGasFeed, "G", "Gas inlet", iv.sec, iv.get_colhgt_bm((short)2), iv.gasfeed_diam_f);
							column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec).Size.SI = iv.gasfeed_diam_f;
						}
					}
					else
					{
						column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec);
					}
					if (Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) != 0)
					{
						column.AddNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, "S", "Drawoff", iv.sec, iv.get_colhgt_bm((short)3), iv.gasdroff_diam_f);
						column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, iv.sec).Size.SI = iv.gasdroff_diam_f;
					}
					else
					{
						column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, iv.sec);
					}
					if (iv.sec == iv.maxsec)
					{
						if (mdlSulcolGlobals.gProject.Column.SketchParams.kopf_visible)
						{
							column.AddNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, "G", "Gas nozzle", (short)(iv.maxsec + 1), 0.0, iv.stO_diam * 1000.0);
						}
						else
						{
							column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(iv.maxsec + 1));
						}
					}
					if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
					{
						column.AddNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, "S", "Drawoff", iv.sec, iv.get_colhgt_bm((short)6), iv.liqdroff_diam_f);
						column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, iv.sec).Size.SI = iv.liqdroff_diam_f;
						column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, iv.sec).Position.SI = iv.get_colhgt_bm((short)6);
					}
					else
					{
						column.RemoveNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, iv.sec);
					}
					if (iv.get_hgt_E((short)7) != 0.0)
					{
						column.AddNozzleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, "L", "Liquid inlet", iv.sec, iv.get_colhgt_bm((short)7), iv.liqfeed_diam_f);
					}
					else
					{
						column.RemoveNozzleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, iv.sec);
					}
					if (column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, iv.sec) != null)
					{
						column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, iv.sec).Position.SI = iv.get_colhgt_bm((short)7);
						column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, iv.sec).Size.SI = iv.liqfeed_diam_f;
					}
					InitLiquidFeedNozzleLabelsAnsRemarks(ref iv);
				}
			}
		}

		private static void InitLiquidFeedNozzleLabelsAnsRemarks(ref CInternalVars iv)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			switch (iv.vt_txt_f)
			{
			case "VRZ":
			case "VRGS":
			case "VRD":
				column.AddNozzleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, "L", "Liquid inlet", iv.sec, iv.get_colhgt_bm((short)13), iv.PrevSec().liqfeed_diam_f);
				break;
			default:
				if (iv.get_hgt_E((short)13) != 0.0)
				{
					column.AddNozzleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, "L", "Liquid inlet", iv.sec, iv.get_colhgt_bm((short)13), iv.PrevSec().liqfeed_diam_f);
					column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec).Size.SI = iv.PrevSec().liqfeed_diam_f;
				}
				else
				{
					column.RemoveNozzleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec);
				}
				break;
			}
			if (column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec) != null)
			{
				column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec).Position.SI = iv.get_colhgt_bm((short)13);
			}
		}

		public static int format_colhgt(ref double zahl)
		{
			if (double.IsInfinity(mdlSulcolGlobals.gProject.Column.SketchParams.strty) | double.IsNaN(mdlSulcolGlobals.gProject.Column.SketchParams.strty))
			{
				return 0;
			}
			double num = (zahl - mdlSulcolGlobals.gProject.Column.SketchParams.strty) * 1000.0;
			return checked((int)Math.Round(Math.Round(num / 10.0) * 10.0));
		}

		public static CInternalVars CalculatePositionAndHeights(CSection aSection, ref bool aInitialCalculation = false)
		{
			CInternalVars iv = aSection.GetInternalVars();
			calc_poshgt_E(ref iv, ref aInitialCalculation);
			iv.WriteBack();
			return iv;
		}

		public static CSection CalculateAllInternals()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					mdlSulcolGlobals.Calculate(cSection);
					if (!CalculateInternals(cSection))
					{
						return cSection;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mdlSulcolGlobals.gProject.Column.TraySpacingController.DoCalculation();
			return null;
		}

		public static bool CalculateInternals(CSection aSection)
		{
			CInternalVars iv = new CInternalVars();
			checked
			{
				bool result = default(bool);
				if (mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
				{
					aSection.ClearWarnings();
					iv.Init(aSection);
					result = true;
					switch (aSection.SectionType)
					{
					case CSection.eSectionType.stPacking:
					{
						short num3 = (short)(aSection.SectionInternals.Internals.Count - 1);
						for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
						{
							InternalBase aInternal = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(unchecked((int)num2))];
							switch (aInternal.GetInternalType())
							{
							case InternalBase.eInternalType.itDistributor:
								if (ValidateDistributorInput(ref iv, ref aInternal))
								{
									if (iv.diam * 1000.0 <= (double)mMaxDistributorDiameterNotNONE)
									{
										verteiler(ref iv, ref aInternal);
										result = ValidateDistributorResult(ref iv, ref aInternal);
									}
								}
								else
								{
									result = false;
								}
								break;
							case InternalBase.eInternalType.itCollector:
								if (ValidateCollectorInput(ref iv, ref aInternal))
								{
									if (iv.diam * 1000.0 <= (double)mMaxCollectorDiameterNotNONE)
									{
										sammler(ref iv, ref aInternal);
									}
								}
								else
								{
									result = false;
								}
								break;
							case InternalBase.eInternalType.itSupport:
								if (ValidateSupportInput(ref iv, ref aInternal))
								{
									if (iv.diam * 1000.0 <= (double)mMaxSupportDiameterNotNONE)
									{
										tragsystem(ref iv, ref aInternal);
									}
								}
								else
								{
									result = false;
								}
								break;
							case InternalBase.eInternalType.itFeedGas:
							case InternalBase.eInternalType.itFeedLiquid:
							case InternalBase.eInternalType.itDrawoffGas:
							case InternalBase.eInternalType.itDrawoffLiquid:
								if (!ValidateStreamsInput(ref iv, aSection))
								{
									result = false;
								}
								break;
							}
						}
						break;
					}
					case CSection.eSectionType.stTRAY:
					{
						short num = (short)(aSection.SectionInternals.Internals.Count - 1);
						for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
						{
							InternalBase aInternal = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(unchecked((int)num2))];
							switch (aInternal.GetInternalType())
							{
							case InternalBase.eInternalType.itDistributor:
								if (!ValidateDistributorInput(ref iv, ref aInternal))
								{
									result = false;
								}
								break;
							case InternalBase.eInternalType.itCollector:
								if (ValidateCollectorInput(ref iv, ref aInternal))
								{
									if (iv.diam * 1000.0 <= (double)mMaxCollectorDiameterNotNONE)
									{
										sammler(ref iv, ref aInternal);
									}
								}
								else
								{
									result = false;
								}
								break;
							case InternalBase.eInternalType.itFeedGas:
							case InternalBase.eInternalType.itFeedLiquid:
							case InternalBase.eInternalType.itDrawoffGas:
							case InternalBase.eInternalType.itDrawoffLiquid:
								if (!ValidateStreamsInput(ref iv, aSection))
								{
									result = false;
								}
								break;
							}
						}
						break;
					}
					}
					iv.WriteBack();
				}
				return result;
			}
		}

		public static short zuw_designtxt_designindex(ref string design_txt)
		{
			return mdlSupport.GetArrayIndex(design_txt, mdlSulcolGlobals.vsdesign);
		}

		public static string zuw_designindex_designtxt(ref short design_index)
		{
			string result = string.Empty;
			if (!((design_index < 0) | (design_index > Information.UBound(mdlSulcolGlobals.vsdesign))))
			{
				result = mdlSulcolGlobals.vsdesign[design_index];
			}
			return result;
		}

		public static void messages()
		{
			mdlSulcolGlobals.note[1] = "Wrong input !";
			mdlSulcolGlobals.note[2] = mdlSulcolGlobals.note[1] + "Please choose a type from the set.";
			mdlSulcolGlobals.note[3] = mdlSulcolGlobals.note[1] + "Please choose a distributor from the set.";
			mdlSulcolGlobals.note[4] = mdlSulcolGlobals.note[1] + "Please choose a VD from the set.";
			mdlSulcolGlobals.note[5] = mdlSulcolGlobals.note[1] + "Please choose a collector from the set.";
			mdlSulcolGlobals.note[6] = mdlSulcolGlobals.note[1] + "Please choose a grid from the set.";
			mdlSulcolGlobals.note[7] = mdlSulcolGlobals.note[1] + "Please choose a quality from the set.";
			mdlSulcolGlobals.note[8] = mdlSulcolGlobals.note[1] + "Please choose a material from the set.";
			mdlSulcolGlobals.note[9] = "Wrong material index !";
			mdlSulcolGlobals.note[10] = "Wrong quality index !";
			mdlSulcolGlobals.note[11] = "Wrong grid index !";
			mdlSulcolGlobals.note[12] = "Wrong collector index !";
			mdlSulcolGlobals.note[13] = "Wrong VD index !";
			mdlSulcolGlobals.note[14] = "Wrong distributor index !";
			mdlSulcolGlobals.note[15] = mdlSulcolGlobals.note[1] + "No numeric data.";
			mdlSulcolGlobals.note[16] = mdlSulcolGlobals.note[1] + "The data has to be > 0.";
			mdlSulcolGlobals.note[17] = "Diameter > 16 m !!";
			mdlSulcolGlobals.note[18] = "There is no value !";
			mdlSulcolGlobals.note[19] = "Some errors have occured !";
			mdlSulcolGlobals.note[19] = mdlSulcolGlobals.note[19] + "Do you want to save them on the file ?";
			mdlSulcolGlobals.note[20] = mdlSulcolGlobals.note[1] + "Please choose a material from the material set.";
			mdlSulcolGlobals.note[21] = mdlSulcolGlobals.note[1] + "Please choose a packing from the packing set.";
			mdlSulcolGlobals.note[22] = "No collector for this diameter!!";
			mdlSulcolGlobals.note[23] = "No standard (diam > 8 m) !!";
			mdlSulcolGlobals.note[24] = "No standard distributor type !!";
			mdlSulcolGlobals.note[25] = "You forgot to do the calculation !";
			mdlSulcolGlobals.note[26] = "Input data is missing !!!";
			mdlSulcolGlobals.note[27] = "One bed is missing !";
			mdlSulcolGlobals.note[28] = "No internals for diam > 26.25 ft available!!";
			mdlSulcolGlobals.note[29] = "No internals for diam > 8 m available!!";
			mdlSulcolGlobals.note[30] = "Attention, Internal data already exist !";
			mdlSulcolGlobals.note[30] = mdlSulcolGlobals.note[30] + "Do you want to overwrite it ?";
			mdlSulcolGlobals.note[31] = "Not a standard support grid";
			mdlSulcolGlobals.note[32] = " No access to SULTECH ";
			mdlSulcolGlobals.note[32] = mdlSulcolGlobals.note[32] + "    Please contact U. Benz ! ";
			mdlSulcolGlobals.note[33] = "The combination VST and manhole column is not allowed !";
			mdlSulcolGlobals.note[34] = "Important collector data is missing !";
			mdlSulcolGlobals.note[34] = mdlSulcolGlobals.note[34] + "Please return to the < Internal  mask > ";
			mdlSulcolGlobals.note[34] = mdlSulcolGlobals.note[34] + "and do a calculation through all beds.";
			mdlSulcolGlobals.note[35] = "No standard nozzle, program took DN 2000 nozzle !!";
			mdlSulcolGlobals.note[36] = "SULTECH can't except this units !";
			mdlSulcolGlobals.note[37] = "Duty units!";
			mdlSulcolGlobals.note[38] = "Viscosity and surface tension missing";
			mdlSulcolGlobals.note[39] = "Your file is a PRO/II file!";
			mdlSulcolGlobals.note[40] = "Sorry, I cannot identify your file.";
			mdlSulcolGlobals.note[41] = "No collector material choosen!";
			mdlSulcolGlobals.note[42] = "You can't use a SLRT/GRP when the diam > 2m !";
			mdlSulcolGlobals.note[42] = mdlSulcolGlobals.note[42] + "                        Choose a SLMT/GRP !";
			mdlSulcolGlobals.note[43] = "You should not use a SLMT/GRP when the diam <= 2m !";
			mdlSulcolGlobals.note[43] = mdlSulcolGlobals.note[43] + "                        Choose a SLRT/GRP !";
			mdlSulcolGlobals.note[44] = "There has to be a support system!";
			mdlSulcolGlobals.note[45] = "The residence time is too small !";
			mdlSulcolGlobals.note[46] = "There is no collector for the diameter diam < 0.3m!";
			mdlSulcolGlobals.note[47] = "No lamella type for these loadings !!! Try another collector.";
			mdlSulcolGlobals.note[48] = "No standard collector! Height of support grid > 180 mm .";
			mdlSulcolGlobals.note[49] = "The combination SLRT or SLMT with a grid is not possible !";
			mdlSulcolGlobals.note[50] = "No type of grid choosen!";
			mdlSulcolGlobals.note[51] = "No grid material choosen!";
			mdlSulcolGlobals.note[52] = "Increase the height of the BL which belongs to the SKT.";
			mdlSulcolGlobals.note[53] = "There is no material input for the distributor!";
			mdlSulcolGlobals.note[54] = "You have to choose a stainless steel material!";
			mdlSulcolGlobals.note[55] = "You have to choose a stainless steel or synthetic material!";
			mdlSulcolGlobals.note[56] = "The VD input should be 330 or 200!";
			mdlSulcolGlobals.note[57] = "Wrong drip point density !Choose VD = 200.";
			mdlSulcolGlobals.note[58] = "Wrong drip point density !Choose smaller VD.";
			mdlSulcolGlobals.note[59] = "Wrong drip point density !VD = 80 or VD = 160.";
			mdlSulcolGlobals.note[60] = "Wrong drip point density !VD = 80, VD = 160 or VD = 200.";
			mdlSulcolGlobals.note[61] = "Wrong drip point density !VD = 160 or VD = 200.";
			mdlSulcolGlobals.note[62] = "Wrong drip point density !VD = 160.";
			mdlSulcolGlobals.note[63] = "Distribution quality cannot be met.";
			mdlSulcolGlobals.note[64] = "Holes are too big.";
			mdlSulcolGlobals.note[65] = "Holes are too small.";
			mdlSulcolGlobals.note[66] = "The distributor is not a standard distributor!";
			mdlSulcolGlobals.note[67] = "Entrainment above F-Factor of {0}!";
			mdlSulcolGlobals.note[68] = "The liquid load exceeds 20 m^3/h ! Choose another distributor!";
			mdlSulcolGlobals.note[69] = "The program is calculating with the quality < very good > !";
			mdlSulcolGlobals.note[70] = "The VST can't be used for a diam > 1.5 m !";
			mdlSulcolGlobals.note[71] = "There is no packing input for this bed, please complete the data on the packing side.";
			mdlSulcolGlobals.note[72] = "Do you want to save before leaving SULTECH?";
			mdlSulcolGlobals.note[73] = "Do you want to save before leaving SULTECH?";
			mdlSulcolGlobals.note[74] = "End SULTECH?";
			mdlSulcolGlobals.note[75] = "You forgot to do the calculation for every bed, or one bed is missing!";
			mdlSulcolGlobals.note[76] = "Input Error (Check stage number) !!";
			mdlSulcolGlobals.note[77] = "Error (Maybe a Reboiler or Condenser is present)";
			mdlSulcolGlobals.note[78] = "Error (Please check stage !)";
			mdlSulcolGlobals.note[79] = "Current data will be replaced!";
			mdlSulcolGlobals.note[80] = "Do the calculation!";
			mdlSulcolGlobals.note[81] = "Bed No. is > 20, no possibilty to copy !";
			mdlSulcolGlobals.note[82] = "That wasn't a correct input !";
			mdlSulcolGlobals.note[83] = "You have to calculate or show the bed !!";
			mdlSulcolGlobals.note[84] = "Specify numbers of beds, from where the files should be copied to ! For example: 1,2 or 1 2 copies data from bed 1 to bed 2.";
			mdlSulcolGlobals.note[85] = mdlSulcolGlobals.note[1] + "Bed number is too high !";
			mdlSulcolGlobals.note[86] = "The Liquid temperature should be lower than the Gas temperature !";
			mdlSulcolGlobals.note[87] = "All beds in a pumparound have to belong to one mixbed! You can connect beds to a mixbed in the «Loadings» window!";
			mdlSulcolGlobals.note[88] = "Something is wrong!  Do the packing calculation!";
			mdlSulcolGlobals.note[89] = "Something is wrong!  Do the internal calculation!";
			mdlSulcolGlobals.note[90] = " The  VS. has a free area of 0 !";
			mdlSulcolGlobals.note[91] = "SK, SKT - Data is missing !";
			mdlSulcolGlobals.note[92] = "Out of the balance results a load < 0, that is a draw off ! Check the hydraulic data !";
			mdlSulcolGlobals.note[93] = "0 < mFoG [%] <= 100! ";
			mdlSulcolGlobals.note[94] = "No standard input! Choose a monoblock column or decrease the diameter !";
			mdlSulcolGlobals.note[95] = "Beam not sufficient !";
			mdlSulcolGlobals.note[96] = "The VSL is not used any more ! A VSI will be recommended !";
			mdlSulcolGlobals.note[97] = "LMIN > LSL !";
			mdlSulcolGlobals.note[98] = "LSL > LMAX !";
			mdlSulcolGlobals.note[99] = "n_HK >= 1 !";
			mdlSulcolGlobals.note[100] = "No standard distributor! Too many channels!";
			mdlSulcolGlobals.note[101] = "LMIN > LMAX!";
			mdlSulcolGlobals.note[102] = "For diam > 0.8m using a SKP is not recommended !";
			mdlSulcolGlobals.note[103] = "The combination of Liquid feed and Liquid draw off on the same collector is not possible!";
			mdlSulcolGlobals.note[104] = "The combination of Gas feed and Gas draw off on the same stage is not possible!";
			mdlSulcolGlobals.note[105] = "Out of the balance results a load < 0, that is a feed! Check the hydraulic data!";
			mdlSulcolGlobals.note[106] = "Liquid load too high!";
			mdlSulcolGlobals.note[107] = "Collector, feed or drawoff conflicts with mixbed!";
		}

		public static short GetQualityIndex(ref string aQuality)
		{
			return aQuality switch
			{
				"vg" => 0, 
				"g" => 1, 
				"m" => 2, 
				"b" => 3, 
				"NONE" => 4, 
				_ => -1, 
			};
		}

		private static void calc_poshgt_E(ref CInternalVars iv, ref bool aInitialCalculation)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					string direc;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (iv.GetSection().SketchInfo.CustomizedPosition)
						{
							goto IL_0019;
						}
						goto IL_0121;
					case 744:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0019;
								case 3:
									goto IL_002f;
								case 4:
									goto IL_0040;
								case 6:
									goto IL_0081;
								case 7:
									goto IL_0084;
								case 10:
									goto IL_00de;
								case 11:
									goto IL_00e2;
								case 14:
									goto IL_0121;
								case 15:
									goto IL_0125;
								case 5:
								case 8:
								case 9:
								case 12:
								case 13:
								case 16:
								case 17:
								case 18:
									goto IL_012c;
								case 19:
									goto IL_0136;
								case 20:
									goto IL_0140;
								case 21:
									goto IL_014a;
								case 22:
									goto IL_0154;
								case 23:
									goto IL_015e;
								case 24:
									goto IL_0170;
								case 26:
								case 28:
									goto IL_0191;
								case 29:
									goto IL_01a3;
								case 30:
									goto IL_01b5;
								case 32:
								case 33:
									goto IL_01c1;
								case 25:
								case 31:
								case 34:
								case 35:
									goto IL_01cb;
								case 36:
									goto IL_01d5;
								case 37:
									goto IL_01df;
								case 38:
									goto IL_01e9;
								case 39:
									goto end_IL_0000_2;
								case 41:
									num = 41;
									modErrorHandling.ErrorHandler("frmSketch.calc_poshgt_E");
									goto case 42;
								case 42:
									num = 42;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 40:
								case 43:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_01e9:
						num = 38;
						calc_poshgt_fl(ref iv);
						break;
						IL_0019:
						num = 2;
						if (iv.sec < iv.maxsec)
						{
							goto IL_002f;
						}
						goto IL_00de;
						IL_002f:
						num = 3;
						if (iv.NextSec().pa_totalview)
						{
							goto IL_0040;
						}
						goto IL_0081;
						IL_0040:
						num = 4;
						iv.set_posy_E((short)10, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.GetSection().SketchInfo.CustomPosY / 1000.0);
						goto IL_012c;
						IL_0081:
						num = 6;
						goto IL_0084;
						IL_0084:
						num = 7;
						iv.set_posy_E((short)10, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.GetSection().SketchInfo.CustomPosY / 1000.0 - (iv.NextSec().hgtf - iv.NextSec().get_hgt_E((short)10)));
						goto IL_012c;
						IL_00de:
						num = 10;
						goto IL_00e2;
						IL_00e2:
						num = 11;
						iv.set_posy_E((short)10, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.GetSection().SketchInfo.CustomPosY / 1000.0);
						goto IL_012c;
						IL_0121:
						num = 14;
						goto IL_0125;
						IL_0125:
						num = 15;
						_ = aInitialCalculation;
						goto IL_012c;
						IL_012c:
						num = 18;
						calc_poshgt_sumpf(ref iv);
						goto IL_0136;
						IL_0136:
						num = 19;
						calc_poshgt_Gfeed(ref iv);
						goto IL_0140;
						IL_0140:
						num = 20;
						calc_poshgt_Gdroff(ref iv);
						goto IL_014a;
						IL_014a:
						num = 21;
						calc_poshgt_kon(ref iv);
						goto IL_0154;
						IL_0154:
						num = 22;
						calc_poshgt_ger(ref iv);
						goto IL_015e;
						IL_015e:
						num = 23;
						direc = "pos";
						calc_poshgt_sm(ref direc, ref iv);
						goto IL_0170;
						IL_0170:
						num = 24;
						switch (iv.GetSection().SectionType)
						{
						case CSection.eSectionType.stPacking:
							break;
						case CSection.eSectionType.stTRAY:
							goto IL_01c1;
						default:
							goto IL_01cb;
						}
						goto IL_0191;
						IL_01c1:
						num = 33;
						calc_poshgt_tr(ref iv);
						goto IL_01cb;
						IL_0191:
						num = 28;
						direc = "pos";
						calc_poshgt_bm(ref direc, ref iv);
						goto IL_01a3;
						IL_01a3:
						num = 29;
						direc = "pos";
						calc_poshgt_gr(ref direc, ref iv);
						goto IL_01b5;
						IL_01b5:
						num = 30;
						calc_poshgt_pa(ref iv);
						goto IL_01cb;
						IL_01cb:
						num = 35;
						calc_poshgt_Parehgt(ref iv);
						goto IL_01d5;
						IL_01d5:
						num = 36;
						calc_poshgt_vt(ref iv);
						goto IL_01df;
						IL_01df:
						num = 37;
						calc_poshgt_mannl(ref iv);
						goto IL_01e9;
						end_IL_0000_2:
						break;
					}
					num = 39;
					calc_poshgt_kopf(ref iv);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 744;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static void calc_poshgt_vt(ref CInternalVars iv)
		{
			iv.L_design = "geschweisst";
			L_direc = "links";
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				CFeedLiquid cFeedLiquid = (CFeedLiquid)iv.GetSection().SectionInternals.Internals[Conversions.ToString(5)];
				InternalBase internalBase = cFeedLiquid;
				InternalBase internalBase2 = (InternalBase)iv.GetSection().SectionInternals.Internals[Conversions.ToString(0)];
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				if (iv.diam != iv.PrevSec().diam)
				{
					iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10) + 0.025);
				}
				else
				{
					iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				}
				iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) * 2.0 / 3.0);
				iv.set_posx_E((short)13, iv.get_posx_E((short)12));
				iv.set_posx_E_arr((short)13, iv.get_posx_E((short)12) - 0.1624);
				if (iv.sec == 1)
				{
					string rawValue = internalBase2.InternalType.RawValue;
					if (Operators.CompareString(rawValue, "NONE", TextCompare: false) == 0)
					{
						iv.set_hgt_E((short)12, 0.0);
						iv.set_hgt_E((short)13, 0.0);
					}
					else
					{
						iv.set_hgt_E((short)12, iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0);
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) * 2.0 / 3.0);
						iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
						iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.h_vt_fuss + iv.h_AK_vtf / 2000.0);
						iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + iv.get_hgt_E((short)13) / 4.0);
					}
				}
				if (iv.GetSection().IsLast())
				{
					return;
				}
				switch (internalBase.InternalType.RawValue)
				{
				case "NONE":
				case "LS":
				case "LR":
					iv.NextSec().set_hgt_E((short)12, 0.0);
					iv.NextSec().set_hgt_E((short)13, 0.0);
					return;
				}
				if (cFeedLiquid.SuperheatedLiquidFeed.RawValue)
				{
					iv.NextSec().set_hgt_E((short)12, iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0 + iv.liqfeed_diam_f / 1000.0);
				}
				else
				{
					iv.NextSec().set_hgt_E((short)12, iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0);
				}
				iv.NextSec().set_posy_E((short)13, iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12) * 2.0 / 3.0 - iv.liqfeed_diam_f / 2000.0);
				iv.NextSec().set_hgt_E((short)13, iv.liqfeed_diam_f / 1000.0);
				iv.NextSec().set_posy_E_arr((short)12, iv.NextSec().get_posy_E((short)12) + iv.NextSec().h_vt_fuss + iv.NextSec().h_AK_vtf / 2000.0);
				iv.NextSec().set_posy_E_arr((short)13, iv.NextSec().get_posy_E((short)13) + cFeedLiquid.NozzleDiameter.SI / 1000.0 / 2.0);
				return;
			}
			switch (iv.vt_index_f)
			{
			case 0:
			case 1:
			case 8:
			case 20:
			case 24:
			case 25:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 36:
			case 38:
			case 39:
				iv.h_vt_fuss = 0.075;
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 9:
			case 10:
			case 26:
			case 27:
				iv.h_vt_fuss = 0.04;
				break;
			case 18:
			case 19:
				iv.h_vt_fuss = 0.13;
				break;
			case 21:
				iv.h_vt_fuss = 0.05;
				break;
			case 22:
			case 23:
				iv.h_vt_fuss = 0.05;
				break;
			default:
				iv.h_vt_fuss = 0.0;
				break;
			}
			switch (iv.vt_txt_f)
			{
			case "VEP":
			case "VEPW":
			case "VEL":
			case "VEG":
			case "VKP":
			case "VKPW":
			case "VKGF":
			case "VKGF2":
			case "VKG2":
			case "VKG":
			case "VKRF":
			case "VKR":
			case "VKRFPW":
			case "VKRPW":
			case "VSI":
			case "VSL":
			case "VSH":
			case "VST":
			case "VRGF":
			case "VRG":
			case "VKH":
			case "MTS":
			case "VES":
			case "VKR2":
			case "VKR2M":
			case "VKR2F":
			case "VKR2FM":
			case "VEG2":
			case "VER2":
			case "VSIR":
			case "VEH":
			case "VEPK":
			case "VKPK":
			{
				if (iv.sec != 1)
				{
					break;
				}
				switch (iv.vt_txt_f)
				{
				case "VSI":
				case "VSL":
				case "VSH":
				case "VSIR":
					iv.PrevSec().liqfeed_index_f = 3;
					if (iv.diamf < 0.65)
					{
						iv.PrevSec().liqfeed_index_f = 2;
					}
					break;
				default:
					iv.PrevSec().liqfeed_index_f = 2;
					break;
				}
				double num = iv.FirstSec().ltf * (1.0 / iv.FirstSec().roltf) / 3600.0;
				double num2 = num;
				iv.diam_ber = Math.Sqrt(num2 * 4.0 / 4.71238898038469);
				CInternalVars obj = iv;
				short sec = iv.sec;
				double diam_ber = iv.diam_ber;
				obj.diam_norm = st_norm_zuw(sec, ref diam_ber);
				iv.PrevSec().diam_nozzle_rec = iv.diam_norm * 1000.0;
				iv.PrevSec().liqfeed_diam_f = GetLiquidInletDiameter(iv);
				break;
			}
			case "VRGS":
			case "VRZ":
				if (iv.sec == 1)
				{
					iv.diam_norm = iv.vt_diam_rohr_f;
					iv.PrevSec().liqfeed_diam_f = GetLiquidInletDiameter(iv);
				}
				break;
			}
			switch (iv.vt_txt_f)
			{
			case "VEP":
			case "VEPW":
			case "VEL":
			case "VEG":
			case "VKP":
			case "VKPW":
			case "VKGF":
			case "VKG":
			case "VKRF":
			case "VKR":
			case "VKRFPW":
			case "VKRPW":
			case "VKG2":
			case "VKGF2":
			case "VKH":
			case "MTS":
			case "VES":
			case "VKR2":
			case "VKRM":
			case "VKRFM":
			case "VKR2F":
			case "VKR2M":
			case "VKR2FM":
			case "VEG2":
			case "VER2":
			case "VEH":
			case "VEPK":
			case "VKPK":
				iv.set_hgt_E((short)12, iv.h_vt_fuss + iv.height_vtf / 1000.0);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.h_vt_fuss + iv.h_AK_vtf / 2000.0);
				if (iv.PrevSec().liqfeed_index_f == 2)
				{
					iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
					if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf & (iv.get_posy_E((short)15) + 0.1 > iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.PrevSec().liqfeed_diam_f / 1000.0))
					{
						iv.set_posy_E((short)13, iv.get_posy_E((short)15) + 0.1);
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					}
					else
					{
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.get_hgt_E((short)12) + iv.PrevSec().liqfeed_diam_f / 1000.0);
						if (iv.isNutterRing)
						{
							iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.get_hgt_E((short)12) + iv.diam / 10.0 + 0.1 + iv.PrevSec().liqfeed_diam_f / 1000.0 / 2.0);
						}
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					}
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
					iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
				}
				else
				{
					iv.set_hgt_E((short)13, 0.0);
					iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11));
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				}
				break;
			case "VRG":
			case "VRGF":
				iv.set_hgt_E((short)12, iv.h_vt_fuss + 1.2 * iv.height_vtf / 1000.0);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.h_vt_fuss + iv.height_vtf / 3000.0);
				if (iv.PrevSec().liqfeed_index_f == 2)
				{
					iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
					iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) + iv.PrevSec().liqfeed_diam_f / 1000.0);
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
					iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
				}
				else
				{
					iv.set_hgt_E((short)13, 0.0);
					iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11));
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				}
				break;
			case "NONE":
				if (!iv.mixbed_f)
				{
					iv.set_hgt_E((short)12, iv.h_AK_vtf / 1000.0 + iv.h_HK_vtf / 1000.0);
					iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
					iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.h_vt_fuss + iv.h_AK_vtf / 2000.0);
					if (iv.PrevSec().liqfeed_index_f == 2)
					{
						iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) + iv.PrevSec().liqfeed_diam_f / 1000.0);
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
						iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
						iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
					}
					else
					{
						iv.set_hgt_E((short)13, 0.0);
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11));
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					}
				}
				break;
			case "VSI":
			case "VSL":
			case "VSH":
			case "VSIR":
			{
				if ((iv.vt_anztr_f != 0.0) & (iv.vt_beam_hgt_f / 1000.0 + 0.1 > 0.2))
				{
					iv.abst_pack_vt = iv.vt_beam_hgt_f / 1000.0 + 0.1;
				}
				else
				{
					iv.abst_pack_vt = 0.2;
					if (iv.diam < 0.65)
					{
						iv.abst_pack_vt = 0.15;
					}
				}
				double num4 = ((!((Operators.CompareString(iv.vs_design_f, "C (chimney cap)", TextCompare: false) == 0) | (Operators.CompareString(iv.vs_design_f, "F (flat cover)", TextCompare: false) == 0))) ? 0.0 : 0.06);
				double num5;
				double num6;
				if ((Operators.CompareString(iv.LastSec().liqfeed_type_f, "LR", TextCompare: false) == 0) & (Operators.CompareString(iv.LastSec().sm_txt_f, "NONE", TextCompare: false) == 0) & ((Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "P", TextCompare: false) == 0) | (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "R", TextCompare: false) == 0)))
				{
					num5 = ((!(iv.diam <= 2000.0)) ? 0.5 : 0.3);
					num6 = 0.1;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0;
				}
				iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.height_vtf / 1000.0 + num4 + num6 + num5);
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.abst_pack_vt + iv.height_vtf / 2000.0);
				if ((iv.PrevSec().liqfeed_index_f == 3) & !smIsSK(ref iv.PrevSec().sm_index_f))
				{
					iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
					if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
					{
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) + iv.mannl_diam_f / 1000.0 / 2.0);
					}
					else
					{
						iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) + iv.PrevSec().liqfeed_diam_f / 1000.0);
					}
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
					iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
				}
				else if (iv.PrevSec().liqfeed_index_f == 2)
				{
					iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
					iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) * 1.1 + iv.get_hgt_E((short)11) + iv.PrevSec().liqfeed_diam_f / 1000.0);
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
					iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
				}
				else
				{
					iv.set_hgt_E((short)13, 0.0);
					iv.set_posy_E((short)13, iv.get_hgt_E((short)12) + iv.get_posy_E((short)12));
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				}
				if (iv.diamf < 0.65)
				{
					iv.abst_pack_liqinlet = iv.abst_pack_vt + iv.height_vtf / 1000.0 + 0.2 + 1.5 * iv.PrevSec().liqfeed_diam_f / 1000.0;
					iv.set_posy_E((short)13, iv.get_posy_E((short)12) + iv.abst_pack_liqinlet);
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13));
				}
				break;
			}
			case "VST":
				iv.abst_pack_vt = 0.05;
				if (iv.sec != 1)
				{
					if (iv.PrevSec().liqfeed_index_f == 2)
					{
						iv.abst_vst_tropfr = 3.0 * iv.PrevSec().liqfeed_diam_f / 1000.0 + iv.get_hgt_E((short)11);
						iv.abst_pack_liqinlet = iv.abst_pack_vt + iv.height_vtf / 1000.0 + iv.PrevSec().liqfeed_diam_f / 1000.0 + iv.get_hgt_E((short)11);
						iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
						iv.set_posy_E((short)13, iv.get_posy_E((short)11) + iv.get_hgt_E((short)11) + iv.abst_pack_liqinlet);
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
						iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
						iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
						iv.h_tropfr = Math.Tan(Math.PI / 4.0) * (0.03 + 0.05 * mdlCoreCorrelations.diam);
					}
					else
					{
						iv.abst_vst_tropfr = 0.05 * iv.diam + iv.get_hgt_E((short)11);
						iv.h_tropfr = Math.Tan(Math.PI / 4.0) * (0.03 + 0.05 * mdlCoreCorrelations.diam);
						iv.set_hgt_E((short)13, 0.0);
						iv.set_posy_E((short)13, iv.get_posy_E((short)11) + iv.get_hgt_E((short)11) + iv.abst_pack_vt + iv.height_vtf / 1000.0 + iv.abst_vst_tropfr + iv.h_tropfr);
						iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					}
					iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.height_vtf / 1000.0 + iv.abst_vst_tropfr + iv.h_tropfr);
				}
				else
				{
					iv.h_tropfr = 0.0;
					iv.abst_vst_tropfr = 0.0;
					if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
					{
						iv.abst_pack_liqinlet = iv.abst_pack_vt + iv.height_vtf / 1000.0 + 0.2;
					}
					else if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
					{
						iv.abst_pack_liqinlet = iv.abst_pack_vt + iv.height_vtf / 1000.0 + iv.PrevSec().liqfeed_diam_f / 1000.0;
					}
					iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.height_vtf / 1000.0);
					iv.set_hgt_E((short)13, 2.0 * iv.PrevSec().liqfeed_diam_f / 1000.0);
					iv.set_posy_E((short)13, iv.get_posy_E((short)11) + iv.get_hgt_E((short)11) + iv.abst_pack_liqinlet);
					iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					iv.set_posy_E_arr((short)13, iv.get_posy_E((short)13) + 0.25 * iv.get_hgt_E((short)13));
					iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.165);
				}
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.abst_pack_vt + iv.height_vtf / 2000.0);
				break;
			case "VRZ":
			{
				iv.abst_pack_vt = 0.1;
				double num3 = ((iv.sec != 1) ? iv.vt_diam_rohr_f : (iv.PrevSec().liqfeed_diam_f / 1000.0));
				iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.height_vtf / 1000.0 + num3);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) - num3 / 2.0);
				iv.set_hgt_E((short)13, 0.0);
				iv.set_posy_E((short)13, iv.get_hgt_E((short)12) + iv.get_posy_E((short)12));
				iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) - num3 / 2.0);
				iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.1);
				break;
			}
			case "VRGS":
			{
				iv.abst_pack_vt = 0.1;
				double num3 = ((iv.sec != 1) ? iv.vt_diam_rohr_f : (iv.PrevSec().liqfeed_diam_f / 1000.0));
				iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.height_vtf / 1000.0 + 2.0 * num3);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) - num3 / 2.0);
				iv.set_hgt_E((short)13, 0.0);
				iv.set_posy_E((short)13, iv.get_hgt_E((short)12) + iv.get_posy_E((short)12));
				iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) - num3 / 2.0);
				iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.1);
				break;
			}
			case "VRD":
				iv.abst_pack_vt = iv.vr_height_f;
				iv.set_hgt_E((short)12, iv.abst_pack_vt + iv.vt_diam_rohr_f);
				iv.set_posy_E((short)12, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				iv.set_posx_E((short)12, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)12, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) - iv.vt_diam_rohr_f / 2.0);
				iv.set_hgt_E((short)13, 0.0);
				iv.set_posy_E((short)13, iv.get_hgt_E((short)12) + iv.get_posy_E((short)12));
				iv.set_posx_E((short)13, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)13, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) - iv.vt_diam_rohr_f / 2.0);
				iv.set_posx_E_arr((short)13, iv.get_posx_E((short)13) - 0.1);
				break;
			}
		}

		private static void calc_poshgt_Gdroff(ref CInternalVars iv)
		{
			double nozzleLength = GetNozzleLength(iv.diam);
			if ((iv.sec == iv.maxsec) | (Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) == 0) | iv.PrevSec().mixbed_f)
			{
				iv.set_hgt_E((short)3, 0.0);
				iv.set_posy_E((short)3, iv.get_posy_E((short)2) + iv.get_hgt_E((short)2));
				iv.set_posx_E((short)3, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				return;
			}
			switch (iv.gasdroff_type_f)
			{
			case "Type1":
			case "GOS":
			case "GO":
				iv.set_hgt_E((short)3, iv.gasdroff_diam_f / 1000.0 + 0.25);
				iv.drawoff_abst_E_G = 0.15;
				iv.drawoff_abst_G_E = 0.1;
				iv.set_posy_E_arr((short)3, iv.get_posy_E((short)3) + iv.drawoff_abst_E_G + iv.gasdroff_diam_f / 2000.0);
				break;
			case "Type2":
			case "GOD":
			case "GOG":
				iv.set_hgt_E((short)3, 1.5 * iv.gasdroff_diam_f / 1000.0 + 0.25);
				iv.drawoff_abst_E_G = 0.15 + 0.25 * iv.gasdroff_diam_f / 1000.0;
				iv.drawoff_abst_G_E = 0.1 + 0.25 * iv.gasdroff_diam_f / 1000.0;
				iv.set_posy_E_arr((short)3, iv.get_posy_E((short)3) + iv.drawoff_abst_E_G + 0.5 * iv.gasdroff_diam_f / 2000.0);
				break;
			}
			iv.set_posy_E((short)3, iv.get_posy_E((short)2) + iv.get_hgt_E((short)2));
			iv.set_posx_E((short)3, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam_alt / 2.0);
			iv.set_posx_E_arr((short)3, iv.get_posx_E((short)3) - 1.5 * nozzleLength);
		}

		private static void calc_poshgt_bm(ref string direc, ref CInternalVars iv)
		{
			iv.anz_beam = checked((short)Math.Round(iv.rt_anztr_f));
			iv.b_beam = 0.2;
			iv.set_posx_E((short)8, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			if ((iv.anz_beam != 0) & (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) != 0))
			{
				if (Operators.CompareString(direc, "hgt", TextCompare: false) == 0)
				{
					iv.set_hgt_E((short)8, iv.beam_hgtf / 1000.0);
				}
				else
				{
					if (Operators.CompareString(direc, "pos", TextCompare: false) != 0)
					{
						return;
					}
					if (iv.get_posy_E((short)10) > 0.0)
					{
						if (iv.isNutterRing)
						{
							iv.set_posy_E((short)8, iv.get_posy_E((short)10) - iv.get_hgt_E((short)8) - iv.heightrtf / 1000.0);
						}
						else
						{
							iv.set_posy_E((short)8, iv.get_posy_E((short)10) - iv.get_hgt_E((short)8) - iv.get_hgt_E((short)9) + iv.h_ring);
						}
					}
					else
					{
						iv.set_posy_E((short)8, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
					}
				}
			}
			else
			{
				iv.set_hgt_E((short)8, 0.0);
				if (iv.get_posy_E((short)10) > 0.0)
				{
					iv.set_posy_E((short)8, iv.get_posy_E((short)10) - iv.get_hgt_E((short)6));
				}
				else
				{
					iv.set_posy_E((short)8, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
				}
			}
		}

		private static void calc_poshgt_fl(ref CInternalVars iv)
		{
			iv.set_posx_E((short)15, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			iv.set_hgt_E((short)15, 0.1);
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf & !iv.mixbed_f)
			{
				switch (iv.GetSection().SectionType)
				{
				case CSection.eSectionType.stTRAY:
					iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + 0.25 + 0.1);
					break;
				case CSection.eSectionType.stPacking:
					switch (iv.vt_txt_f)
					{
					case "VEP":
					case "VEPW":
					case "VEL":
					case "VEG":
					case "VRG":
					case "VRGF":
					case "NONE":
					case "MTS":
					case "VES":
					case "VER2":
					case "VEH":
					case "VEPK":
						iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) - iv.h_HK_vtf / 1000.0 + 0.1);
						break;
					case "VKP":
					case "VKPW":
					case "VKGF":
					case "VKG":
					case "VKGF2":
					case "VKG2":
					case "VKRF":
					case "VKR":
					case "VKRFPW":
					case "VKRPW":
					case "VRD":
					case "VKH":
					case "VKRM":
					case "VKRFM":
					case "VKR2M":
					case "VKR2FM":
					case "VKR2":
					case "VKR2F":
					case "VKPK":
						iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11) + 0.1);
						break;
					case "VSL":
					case "VSI":
					case "VSH":
					case "VSIR":
						iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11));
						if (iv.diamf < 0.65)
						{
							iv.set_hgt_E((short)15, iv.height_vtf / 1000.0 + 0.15);
							iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)15) + iv.abst_pack_vt);
						}
						break;
					case "VRZ":
					case "VRGS":
						iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.abst_pack_vt + iv.height_vtf / 2000.0 + iv.get_hgt_E((short)11));
						break;
					case "VST":
						if (iv.sec == 1)
						{
							iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + 0.1 + iv.get_hgt_E((short)11));
						}
						else
						{
							iv.set_posy_E((short)15, iv.get_posy_E((short)12) + iv.get_hgt_E((short)12) + iv.get_hgt_E((short)11));
						}
						break;
					}
					if (iv.sec != 1)
					{
						if (iv.diamf == iv.PrevSec().diamf)
						{
							iv.set_hgt_E((short)15, 0.0);
						}
						if ((Operators.CompareString(iv.PrevSec().sm_txt_f, "SKT", TextCompare: false) == 0) | (Operators.CompareString(iv.PrevSec().sm_txt_f, "SK", TextCompare: false) == 0) | (Operators.CompareString(iv.PrevSec().sm_txt_f, "SKP", TextCompare: false) == 0))
						{
							iv.set_posy_E((short)15, iv.get_posy_E((short)13) + iv.get_hgt_E((short)13) + 0.05 + iv.get_hgt_E((short)11));
						}
					}
					break;
				}
			}
			else
			{
				iv.set_hgt_E((short)15, iv.get_hgt_E((short)14));
				iv.set_posy_E((short)15, iv.get_posy_E((short)14));
			}
		}

		public static double CalculateGasInletDiameter(CInternalVars iv)
		{
			double num = 0.0;
			double b = 35.0 * Math.Sqrt(iv.rogbf);
			b = mdlSupport.Min(60.0, b);
			double diam_ber;
			do
			{
				num += 1.0;
				diam_ber = Math.Sqrt(4.0 * iv.gbf / num / (Math.PI * 3600.0 * b * Math.Sqrt(iv.rogbf)));
			}
			while (!(diam_ber < 0.6 * iv.diamf));
			double num2 = ((!(diam_ber <= 2.0)) ? Conversions.ToDouble(Strings.Format(diam_ber, "0.###")) : st_norm_zuw(iv.sec, ref diam_ber));
			return num2 * 1000.0;
		}

		private static void calc_poshgt_Gfeed(ref CInternalVars iv)
		{
			double num = ((!(iv.diamf_alt < 0.8)) ? 0.15 : 0.075);
			double num2 = iv.gasfeed_diam_f / 1000.0;
			if (iv.sec == iv.maxsec)
			{
				iv.set_posx_E((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty);
				iv.feed_abst_E_G = 0.0;
				iv.feed_abst_G_E = 0.0;
				if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec) != null)
				{
					num2 = mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec).Size.SI / 1000.0;
				}
				switch (iv.gasfeed_type_f)
				{
				case "GD":
					iv.set_hgt_E((short)2, 3.5 * num2);
					iv.feed_abst_E_G = num2;
					iv.feed_abst_G_E = 1.5 * num2;
					iv.set_posy_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 - 1.5 * num);
					break;
				case "GDP":
				case "GDPH":
					iv.set_hgt_E((short)2, 2.5 * num2);
					iv.feed_abst_E_G = 0.5 * num2;
					iv.feed_abst_G_E = 1.0 * num2;
					iv.set_posy_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 - 1.5 * num);
					break;
				case "GIO":
					iv.set_hgt_E((short)2, 2.5 * num2);
					iv.feed_abst_E_G = 0.5 * num2;
					iv.feed_abst_G_E = 1.0 * num2;
					iv.set_posy_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 - 1.5 * num);
					break;
				case "GIV":
					iv.set_hgt_E((short)2, 2.5 * num2);
					iv.feed_abst_E_G = 0.5 * num2;
					iv.feed_abst_G_E = 1.0 * num2;
					iv.set_posy_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 - 1.5 * num);
					break;
				case "GIG":
					iv.set_hgt_E((short)2, 2.5 * num2);
					iv.feed_abst_E_G = 0.5 * num2;
					iv.feed_abst_G_E = 1.0 * num2;
					iv.set_posy_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 - 1.5 * num);
					break;
				}
			}
			else if ((Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) == 0) | iv.NextSec().mixbed_f)
			{
				iv.set_hgt_E((short)2, 0.0);
				iv.set_posy_E((short)2, iv.NextSec().get_posy_E((short)13) + iv.NextSec().get_hgt_E((short)13));
				iv.set_posx_E((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam_alt / 2.0);
				iv.feed_abst_E_G = 0.0;
				iv.feed_abst_G_E = 0.0;
			}
			else
			{
				iv.set_posx_E((short)2, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam_alt / 2.0);
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					if (iv.NextSec().get_hgt_E((short)12) != 0.0)
					{
						iv.set_posy_E((short)2, iv.NextSec().get_posy_E((short)13) + iv.NextSec().get_hgt_E((short)13));
					}
					else
					{
						iv.set_posy_E((short)2, iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10));
					}
				}
				else
				{
					iv.set_posy_E((short)2, iv.NextSec().get_posy_E((short)13) + iv.NextSec().get_hgt_E((short)13));
				}
				switch (iv.gasfeed_type_f)
				{
				case "GD":
					iv.set_hgt_E((short)2, num2 + 0.25);
					iv.feed_abst_E_G = 0.15;
					iv.feed_abst_G_E = 0.1;
					iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, iv.get_posx_E((short)2) - 1.5 * num);
					break;
				case "GDP":
				case "GDPH":
					iv.set_hgt_E((short)2, 1.3333333333333333 * num2 + 0.15);
					iv.feed_abst_E_G = 1.0 / 6.0 * num2 + 0.15;
					iv.feed_abst_G_E = 1.0 / 6.0 * num2;
					iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, iv.get_posx_E((short)2) - 1.5 * num);
					break;
				case "GIO":
					iv.set_hgt_E((short)2, num2 + 0.4);
					iv.feed_abst_E_G = 0.3;
					iv.feed_abst_G_E = 0.1;
					iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, iv.get_posx_E((short)2) - 1.5 * num);
					break;
				case "GIV":
					iv.set_hgt_E((short)2, num2 + 0.4);
					iv.feed_abst_E_G = 0.3;
					iv.feed_abst_G_E = 0.1;
					iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, iv.get_posx_E((short)2) - 1.5 * num);
					break;
				case "GIG":
					iv.set_hgt_E((short)2, num2 + 0.4);
					iv.feed_abst_E_G = 0.3;
					iv.feed_abst_G_E = 0.1;
					iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
					iv.set_posx_E_arr((short)2, iv.get_posx_E((short)2) - 1.5 * num);
					break;
				}
			}
			if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec) == null)
			{
				return;
			}
			IColumnElement noozleDescription = mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, iv.sec);
			double feed_abst_E_G = iv.feed_abst_E_G;
			double zahl = iv.get_posy_E_arr((short)2);
			iv.feed_abst_E_G = mdlSulcolGlobals.gProject.Column.SketchParams.strty + noozleDescription.Position.SI / 1000.0 - iv.get_posy_E((short)2) - num2 / 2.0;
			if ((iv.feed_abst_E_G < 0.0) | iv.pa_totalview)
			{
				iv.feed_abst_E_G = feed_abst_E_G;
			}
			iv.set_hgt_E((short)2, iv.feed_abst_E_G + num2 + iv.feed_abst_G_E);
			iv.set_posy_E_arr((short)2, iv.get_posy_E((short)2) + iv.feed_abst_E_G + num2 / 2.0);
			if (iv.sec < iv.maxsec)
			{
				if ((iv.get_posy_E_arr((short)2) < iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)) | (iv.get_posy_E_arr((short)2) > iv.get_posy_E((short)6) + iv.get_hgt_E((short)6)))
				{
					iv.set_posy_E_arr((short)2, zahl);
					iv.set_posy_E((short)2, iv.get_posy_E_arr((short)2) - iv.feed_abst_E_G - num2 / 2.0);
					noozleDescription.Position.SI = format_colhgt(ref zahl);
				}
				else if ((iv.get_posy_E_arr((short)2) < iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)) | (iv.get_posy_E_arr((short)2) > iv.get_posy_E((short)10) + iv.get_hgt_E((short)10)))
				{
					iv.set_posy_E_arr((short)2, zahl);
					iv.set_posy_E((short)2, iv.get_posy_E_arr((short)2) - iv.feed_abst_E_G - num2 / 2.0);
					noozleDescription.Position.SI = format_colhgt(ref zahl);
				}
			}
			noozleDescription = null;
		}

		private static void calc_poshgt_ger(ref CInternalVars iv)
		{
			if (iv.sec == iv.maxsec)
			{
				iv.set_posy_E((short)5, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.get_hgt_E((short)2));
				iv.set_posx_E((short)5, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				CInternalVars obj = iv;
				string Bezug = "Segment";
				obj.set_posy_E((short)20, find_pos_E_max(ref Bezug, ref iv));
				Bezug = "hgt";
				calc_poshgt_sm(ref Bezug, ref iv);
				Bezug = "hgt";
				calc_poshgt_bm(ref Bezug, ref iv);
				Bezug = "hgt";
				calc_poshgt_gr(ref Bezug, ref iv);
				if ((iv.get_posy_E((short)10) > 0.0) & (iv.GetSection().SectionType == CSection.eSectionType.stPacking))
				{
					iv.set_hgt_E((short)5, iv.get_posy_E((short)10) - (iv.get_posy_E((short)20) + iv.get_hgt_E((short)6) + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9) - iv.h_ring));
					if (iv.get_hgt_E((short)5) < 0.0)
					{
						iv.set_hgt_E((short)5, 0.0);
					}
				}
				else
				{
					iv.set_hgt_E((short)5, 0.0);
				}
			}
			else
			{
				if (iv.diam != iv.diam_alt)
				{
					iv.set_hgt_E((short)5, iv.get_hgt_E((short)4));
					iv.set_posy_E((short)5, iv.get_posy_E((short)4));
					iv.set_posx_E((short)5, iv.get_posx_E((short)4));
					return;
				}
				if (iv.NextSec().mixbed_f)
				{
					iv.set_posy_E((short)20, iv.NextSec().get_posy_E((short)11) + iv.NextSec().get_hgt_E((short)11));
					iv.set_hgt_E((short)5, 0.0);
					iv.set_posy_E((short)5, iv.get_posy_E((short)20));
					iv.set_posx_E((short)5, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				}
				else
				{
					CInternalVars obj2 = iv;
					string Bezug = "Segment";
					obj2.set_posy_E((short)20, find_pos_E_max(ref Bezug, ref iv));
					Bezug = "hgt";
					calc_poshgt_sm(ref Bezug, ref iv);
					Bezug = "hgt";
					calc_poshgt_bm(ref Bezug, ref iv);
					Bezug = "hgt";
					calc_poshgt_gr(ref Bezug, ref iv);
					if (iv.get_posy_E((short)10) > 0.0)
					{
						if (iv.GetSection().SectionType == CSection.eSectionType.stPacking)
						{
							iv.set_hgt_E((short)5, iv.get_posy_E((short)10) - (iv.get_posy_E((short)20) + iv.get_hgt_E((short)6) + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9) - iv.h_ring));
						}
						else
						{
							iv.set_hgt_E((short)5, 0.0);
						}
					}
					else if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
					{
						iv.set_hgt_E((short)5, 1.4 - (iv.get_posy_E((short)20) - iv.NextSec().get_posy_E((short)11) - iv.NextSec().get_hgt_E((short)11)) - iv.get_hgt_E((short)6) - iv.get_hgt_E((short)8) - iv.get_hgt_E((short)9));
						if (iv.get_hgt_E((short)5) < 0.0)
						{
							iv.set_hgt_E((short)5, 0.0);
						}
					}
					else if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
					{
						iv.set_hgt_E((short)5, 0.1);
						if ((Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0))
						{
							iv.set_hgt_E((short)5, 0.0);
						}
					}
					iv.set_posy_E((short)5, iv.get_posy_E((short)20));
					iv.set_posx_E((short)5, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				}
			}
			double num = ((!((Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) != 0) & (iv.get_hgt_E((short)8) != 0.0))) ? 0.0 : 0.03);
			double num2 = ((!(iv.isNutterRing & ((Operators.CompareString(iv.rt_txt_f, "GIS", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "EMS", TextCompare: false) == 0)))) ? (iv.get_posy_E((short)20) - mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.get_hgt_E((short)6) + iv.get_hgt_E((short)7) + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9) - num) : (iv.get_posy_E((short)20) - mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.get_hgt_E((short)6) + iv.get_hgt_E((short)7) + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9) - iv.heightrtf / 1000.0 - num));
			if ((iv.get_posy_E((short)10) > 0.0) & (mdlSulcolGlobals.gProject.Column.SketchParams.strty > 0.0))
			{
				return;
			}
			if (iv.sec < iv.maxsec)
			{
				if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.set_hgt_E((short)5, 0.0);
				}
				else if (mdlSulcolGlobals.gProject.Column.SketchParams.pessimistic_design.RawValue & !iv.NextSec().mixbed_f)
				{
					double num3 = iv.get_hgt_E((short)5) + num2;
					double redistHeightMin = mdlSketch.getRedistHeightMin(iv.diam);
					double num4 = iv.NextSec().get_posy_E((short)10) - mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.NextSec().get_hgt_E((short)10);
					if (iv.NextSec().isNutterRing)
					{
						num4 -= 0.04;
					}
					double num5 = num3 - num4;
					if (num5 < redistHeightMin)
					{
						iv.set_hgt_E((short)5, iv.get_hgt_E((short)5) + (redistHeightMin - num5));
					}
				}
			}
			else if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				iv.set_hgt_E((short)5, 0.0);
			}
		}

		private static void calc_poshgt_gr(ref string direc, ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) != 0)
			{
				if (Operators.CompareString(direc, "hgt", TextCompare: false) == 0)
				{
					iv.h_lug = 0.03;
					iv.b_lug = 0.0625 * iv.diam;
					iv.h_ring = 0.03;
					iv.b_ring = 0.0625 * iv.diam;
					if (iv.b_ring > 0.08)
					{
						iv.b_ring = 0.08;
						iv.b_lug = 0.08;
					}
					if (iv.diamf < 0.8)
					{
						iv.h_ring = 0.01;
					}
					if ((Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0))
					{
						if (iv.h_ring > 2.0 / 3.0 * iv.heightrtf / 1000.0)
						{
							iv.set_hgt_E((short)9, iv.h_ring - 2.0 / 3.0 * iv.heightrtf / 1000.0 + iv.heightrtf / 1000.0);
						}
						else
						{
							iv.set_hgt_E((short)9, iv.heightrtf / 1000.0);
						}
					}
					else
					{
						iv.set_hgt_E((short)9, iv.h_ring + iv.heightrtf / 1000.0);
					}
				}
				else if (Operators.CompareString(direc, "pos", TextCompare: false) == 0)
				{
					iv.set_posx_E((short)9, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
					if (iv.get_posy_E((short)10) > 0.0)
					{
						iv.set_posy_E((short)9, iv.get_posy_E((short)10) - iv.get_hgt_E((short)9));
					}
					else if ((Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) != 0) & (iv.get_hgt_E((short)8) != 0.0))
					{
						iv.set_posy_E((short)9, iv.get_posy_E((short)8) + iv.get_hgt_E((short)9) + iv.h_ring);
					}
					else
					{
						iv.set_posy_E((short)9, iv.get_posy_E((short)8) + iv.get_hgt_E((short)9));
					}
				}
				if (iv.sec != iv.maxsec && iv.GetSection().NextSection.SectionType == CSection.eSectionType.stTRAY)
				{
					iv.set_posy_E((short)9, mdlSupport.Max(iv.get_posy_E((short)9), iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + iv.NextSec().GetSection().TrayGeometryData.TraySpacing.SI / 1000.0));
				}
			}
			else
			{
				iv.h_lug = 0.0;
				iv.b_lug = 0.0;
				iv.h_ring = 0.0;
				iv.b_ring = 0.0;
				iv.set_posx_E((short)9, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_hgt_E((short)9, 0.0);
				if (iv.get_posy_E((short)10) > 0.0)
				{
					iv.set_posy_E((short)9, iv.get_posy_E((short)10));
				}
				else
				{
					iv.set_posy_E((short)9, iv.get_posy_E((short)8) + iv.get_hgt_E((short)8));
				}
			}
		}

		private static void calc_poshgt_kon(ref CInternalVars iv)
		{
			if (iv.diam != iv.diam_alt)
			{
				CInternalVars obj = iv;
				string Bezug = "Segment";
				obj.set_posy_E((short)20, find_pos_E_max(ref Bezug, ref iv));
				Bezug = "hgt";
				calc_poshgt_sm(ref Bezug, ref iv);
				Bezug = "hgt";
				calc_poshgt_bm(ref Bezug, ref iv);
				Bezug = "hgt";
				calc_poshgt_gr(ref Bezug, ref iv);
				double num = ((!((Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) != 0) & (iv.get_hgt_E((short)8) != 0.0))) ? 0.0 : 0.03);
				if (iv.GetSection().SectionInternals.ManholeConeSketchInfo.CustomPosY != 0.0)
				{
					iv.set_posy_E((short)20, mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.GetSection().SectionInternals.ManholeConeSketchInfo.CustomPosY);
				}
				iv.angle_konus = 60.0;
				if (iv.diam > iv.diam_alt)
				{
					iv.dy_konus = Math.Tan(iv.angle_konus * Math.PI / 180.0) * ((iv.diam - iv.diam_alt) / 2.0);
				}
				else if (iv.diam < iv.diam_alt)
				{
					iv.dy_konus = Math.Tan(iv.angle_konus * Math.PI / 180.0) * ((iv.diam_alt - iv.diam) / 2.0);
				}
				if (iv.GetSection().SectionInternals.ConicalSegmentSketchInfo.CustomPosY != 0.0)
				{
					iv.dy_konus = iv.GetSection().SectionInternals.ConicalSegmentSketchInfo.CustomPosY;
				}
				double num3 = default(double);
				if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
				{
					switch (iv.sm_index_f)
					{
					case 0:
					case 1:
					case 8:
					case 9:
					{
						double num2 = 1.4 - iv.get_hgt_E((short)6) - 0.05;
						if (num2 < 0.0)
						{
							iv.set_hgt_E((short)4, 0.05 + iv.get_hgt_E((short)6) - num2);
						}
						else
						{
							iv.set_hgt_E((short)4, 0.05 + iv.get_hgt_E((short)6));
						}
						if (iv.get_hgt_E((short)4) < iv.dy_konus + 0.05)
						{
							iv.set_hgt_E((short)4, iv.dy_konus + 0.05 + iv.lamgr_hgt - iv.lam_hgt);
						}
						num3 = 0.0 - (mdlSulcolGlobals.gProject.Column.SketchParams.strty - iv.get_posy_E((short)20) - iv.get_hgt_E((short)8) - iv.get_hgt_E((short)9) - iv.lamgr_hgt + iv.lam_hgt + num);
						break;
					}
					default:
					{
						double num2 = 1.4 - iv.get_hgt_E((short)9) - iv.get_hgt_E((short)8) - iv.get_hgt_E((short)6) - 0.05;
						if (num2 < 0.0)
						{
							iv.set_hgt_E((short)4, 0.05 + iv.get_hgt_E((short)6) - num2);
						}
						else
						{
							iv.set_hgt_E((short)4, 0.05 + iv.get_hgt_E((short)6));
						}
						if (iv.get_hgt_E((short)4) < iv.dy_konus + 0.05)
						{
							iv.set_hgt_E((short)4, iv.dy_konus + 0.05);
						}
						num3 = 0.0 - (mdlSulcolGlobals.gProject.Column.SketchParams.strty - iv.get_posy_E((short)20) - iv.get_hgt_E((short)8) - iv.get_hgt_E((short)9) + num);
						break;
					}
					}
				}
				else if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
				{
					iv.set_hgt_E((short)4, iv.dy_konus + 0.05 + iv.get_hgt_E((short)6) + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9));
					num3 = iv.get_posy_E((short)20) - mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.get_hgt_E((short)8) + iv.get_hgt_E((short)9) - num;
				}
				if (iv.isNutterRing & ((Operators.CompareString(iv.rt_txt_f, "GIS", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "EMS", TextCompare: false) == 0)))
				{
					num3 -= iv.heightrtf / 1000.0;
				}
				if ((iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY) & (iv.diam > iv.diam_alt))
				{
					iv.set_hgt_E((short)4, mdlSupport.Max(iv.get_hgt_E((short)4), 2.0 * (iv.NextSec().GetSection().TrayGeometryData.TraySpacing.SI / 1000.0) - 0.05));
				}
				if (iv.GetSection().SectionType == CSection.eSectionType.stPacking && (mdlSulcolGlobals.gProject.Column.SketchParams.pessimistic_design.RawValue & (iv.sec < iv.maxsec) & !iv.NextSec().mixbed_f))
				{
					double num4 = iv.get_hgt_E((short)4) + num3;
					double redistHeightMin = mdlSketch.getRedistHeightMin(mdlSupport.Max(iv.diam, iv.diam_alt));
					double num5 = iv.NextSec().get_posy_E((short)10) - mdlSulcolGlobals.gProject.Column.SketchParams.strty + iv.NextSec().get_hgt_E((short)10);
					if (iv.NextSec().isNutterRing)
					{
						num5 = -0.04;
					}
					double num6 = num4 - num5;
					if (num6 < redistHeightMin)
					{
						iv.set_hgt_E((short)4, iv.get_hgt_E((short)4) + (redistHeightMin - num6));
					}
				}
				iv.set_posy_E((short)4, iv.get_posy_E((short)20));
				if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY && iv.diam < iv.diam_alt && iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + iv.NextSec().GetSection().TrayGeometryData.TraySpacing.SI / 1000.0 > iv.get_posy_E((short)4))
				{
					iv.set_posy_E((short)4, iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + iv.NextSec().GetSection().TrayGeometryData.TraySpacing.SI / 1000.0);
				}
				iv.set_posx_E((short)4, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			}
			else
			{
				iv.set_posy_E((short)4, iv.get_posy_E((short)3));
				iv.set_hgt_E((short)4, 0.0);
			}
		}

		private static void calc_poshgt_kopf(ref CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					CInternalVars obj;
					short sec;
					double diam_ber;
					CInternalVars obj2;
					string Bezug;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (iv.sec != 1)
						{
							goto end_IL_0000;
						}
						goto IL_0010;
					case 862:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0010;
								case 3:
									goto IL_001d;
								case 4:
									goto IL_0056;
								case 5:
									goto IL_0076;
								case 6:
									goto IL_0091;
								case 7:
									goto IL_00a2;
								case 8:
									goto IL_00c6;
								case 9:
								case 10:
									goto IL_0103;
								case 11:
									goto IL_011e;
								case 12:
									goto IL_0138;
								case 13:
									goto IL_0164;
								case 15:
									goto IL_019a;
								case 16:
									goto IL_019e;
								case 19:
									goto IL_01b6;
								case 20:
									goto IL_01d0;
								case 14:
								case 17:
								case 18:
								case 21:
								case 22:
									goto IL_01e6;
								case 23:
									goto IL_0206;
								case 24:
									goto IL_0239;
								case 25:
									goto end_IL_0000_3;
								case 28:
									num = 28;
									modErrorHandling.ErrorHandler("frmSketch.calc_poshgt_kopf");
									goto case 29;
								case 29:
									num = 29;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 26:
								case 27:
								case 30:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_0239:
						num = 24;
						iv.ellipse_y_kopf = iv.diam / 2.0 * 0.5 * (0.7 / mdlSulcolGlobals.gProject.Column.SketchParams.scx_scale);
						break;
						IL_0010:
						num = 2;
						num5 = 40.0;
						goto IL_001d;
						IL_001d:
						num = 3;
						iv.diam_ber = Math.Sqrt(4.0 * iv.gtf / (Math.PI * 3600.0 * num5 * Math.Sqrt(iv.rogtf)));
						goto IL_0056;
						IL_0056:
						num = 4;
						obj = iv;
						sec = iv.sec;
						diam_ber = iv.diam_ber;
						obj.diam_norm = st_norm_zuw(sec, ref diam_ber);
						goto IL_0076;
						IL_0076:
						num = 5;
						iv.diam_ber *= 1000.0;
						goto IL_0091;
						IL_0091:
						num = 6;
						iv.stO_diam = iv.diam_norm;
						goto IL_00a2;
						IL_00a2:
						num = 7;
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, checked((short)(iv.maxsec + 1))) != null)
						{
							goto IL_00c6;
						}
						goto IL_0103;
						IL_00c6:
						num = 8;
						iv.stO_diam = mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, checked((short)(iv.maxsec + 1))).Size.SI / 1000.0;
						goto IL_0103;
						IL_0103:
						num = 10;
						obj2 = iv;
						Bezug = "Kopf";
						obj2.set_posy_E((short)22, find_pos_E_max(ref Bezug, ref iv));
						goto IL_011e;
						IL_011e:
						num = 11;
						if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
						{
							goto IL_0138;
						}
						goto IL_01b6;
						IL_0138:
						num = 12;
						if (iv.get_posy_E((short)22) - iv.get_posy_E((short)11) - iv.get_hgt_E((short)11) < 1.4)
						{
							goto IL_0164;
						}
						goto IL_019a;
						IL_0164:
						num = 13;
						iv.set_hgt_E((short)22, 1.4 - (iv.get_posy_E((short)22) - iv.get_posy_E((short)11) - iv.get_hgt_E((short)11)));
						goto IL_01e6;
						IL_019a:
						num = 15;
						goto IL_019e;
						IL_019e:
						num = 16;
						iv.set_hgt_E((short)22, 0.0);
						goto IL_01e6;
						IL_01b6:
						num = 19;
						if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
						{
							goto IL_01d0;
						}
						goto IL_01e6;
						IL_01d0:
						num = 20;
						iv.set_hgt_E((short)22, 0.1);
						goto IL_01e6;
						IL_01e6:
						num = 22;
						iv.set_posy_E((short)16, iv.get_posy_E((short)22) + iv.get_hgt_E((short)22));
						goto IL_0206;
						IL_0206:
						num = 23;
						iv.set_posx_E((short)16, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
						goto IL_0239;
						end_IL_0000_3:
						break;
					}
					num = 25;
					iv.set_hgt_E((short)16, iv.ellipse_y_kopf + 4.0 / 9.0 * iv.stO_diam);
					break;
					end_IL_0000_2:;
				}
				catch (object obj3) when (obj3 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj3);
					try0000_dispatch = 862;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private static void calc_poshgt_mannl(ref CInternalVars iv)
		{
			if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec) == null)
			{
				if (iv.mannl_diam_f == 0.0)
				{
					if (iv.diamf > 3.0)
					{
						iv.mannl_diam_f = 800.0;
					}
					else
					{
						iv.mannl_diam_f = 600.0;
					}
				}
			}
			else
			{
				iv.mannl_diam_f = mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec).Size.SI;
			}
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf | iv.mixbed_f)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.set_posy_E((short)14, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10) + 0.25);
				}
				else
				{
					iv.set_posy_E((short)14, iv.get_posy_E((short)12));
				}
				iv.set_hgt_E((short)14, 0.0);
				iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			}
			else if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				if (!iv.GetSection().TrayGeometryData.HasManhole.RawValue)
				{
					iv.set_hgt_E((short)14, 0.0);
					iv.set_posy_E((short)14, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
				}
				else
				{
					iv.set_hgt_E((short)14, iv.mannl_diam_f / 1000.0 + 0.1);
					iv.set_posy_E((short)14, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10) + 0.25);
				}
				if (!iv.GetSection().isFirst() && iv.diam != iv.PrevSec().diam)
				{
					iv.set_posy_E((short)14, iv.get_posy_E((short)14) + 0.025);
				}
				iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
			}
			else
			{
				switch (iv.vt_txt_f)
				{
				case "VEP":
				case "VEPW":
				case "VEL":
				case "VEG":
				case "VRG":
				case "VEG2":
				case "VRGF":
				case "NONE":
				case "MTS":
				case "VES":
				case "VER2":
				case "VEH":
				case "VEPK":
					iv.set_hgt_E((short)14, iv.mannl_diam_f / 1000.0 + 0.1);
					iv.set_posy_E((short)14, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.get_hgt_E((short)12) - iv.h_HK_vtf / 1000.0);
					iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
					break;
				case "VKP":
				case "VKPW":
				case "VKGF":
				case "VKG":
				case "VKGF2":
				case "VKG2":
				case "VKRF":
				case "VKR":
				case "VKRFPW":
				case "VKRPW":
				case "VRD":
				case "VSL":
				case "VSI":
				case "VSH":
				case "VKH":
				case "VKRM":
				case "VKRFM":
				case "VKR2":
				case "VKR2F":
				case "VKR2FM":
				case "VKR2M":
				case "VSIR":
				case "VKPK":
					iv.set_hgt_E((short)14, iv.mannl_diam_f / 1000.0 + 0.1);
					iv.set_posy_E((short)14, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.get_hgt_E((short)12));
					iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
					break;
				case "VRZ":
				case "VRGS":
					iv.set_hgt_E((short)14, iv.mannl_diam_f / 1000.0 + 0.1);
					iv.set_posy_E((short)14, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.abst_pack_vt + iv.height_vtf / 2000.0);
					iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
					break;
				case "VST":
					iv.set_hgt_E((short)14, iv.mannl_diam_f / 1000.0 + 0.1);
					iv.set_posy_E((short)14, iv.get_posy_E((short)12) + iv.get_hgt_E((short)11) + iv.get_hgt_E((short)12) + 0.1);
					iv.set_posx_E((short)14, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
					break;
				}
			}
			if (iv.get_hgt_E((short)14) == 0.0)
			{
				mdlSulcolGlobals.gProject.Column.RemoveManholeDescription(iv.sec);
			}
			if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec) != null && mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec).SketchInfo.CustomPosY != 0.0)
			{
				iv.set_posy_E((short)14, mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec).Position.SI / 1000.0 + mdlSulcolGlobals.gProject.Column.SketchParams.strty - iv.mannl_diam_f / 2000.0);
			}
			iv.set_posy_E_arr((short)14, iv.get_posy_E((short)14) + iv.mannl_diam_f / 2000.0);
		}

		private static void calc_poshgt_pa(ref CInternalVars iv)
		{
			if (iv.isNutterRing)
			{
				iv.set_hgt_E((short)10, iv.hgtf + 0.04);
			}
			else
			{
				iv.set_hgt_E((short)10, iv.hgtf);
			}
			if (!iv.pa_totalview && mdlSulcolGlobals.gProject.Column.SketchParams.scy > 0.0 && iv.hgtf * 300.0 / mdlSulcolGlobals.gProject.Column.SketchParams.scy > 15.0)
			{
				iv.set_hgt_E((short)10, 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy);
			}
			iv.set_posx_E((short)10, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			if (iv.get_posy_E((short)10) == 0.0)
			{
				if (iv.isNutterRing)
				{
					iv.set_posy_E((short)10, iv.get_posy_E((short)9) + iv.get_hgt_E((short)9) - iv.heightrtf / 1000.0);
				}
				else
				{
					iv.set_posy_E((short)10, iv.get_posy_E((short)9) + iv.get_hgt_E((short)9));
				}
				return;
			}
			if (iv.GetSection().SketchInfo.CustomizedPosition)
			{
				iv.set_posy_E((short)6, iv.get_posy_E((short)10) - iv.get_hgt_E((short)6));
				return;
			}
			if (iv.isNutterRing && !iv.mixbed_f)
			{
				iv.set_posy_E((short)10, iv.get_posy_E((short)10) - iv.heightrtf / 1000.0);
			}
			if (iv.get_posy_E((short)6) + iv.get_hgt_E((short)6) > iv.get_posy_E((short)10))
			{
				iv.set_posy_E((short)10, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
			}
		}

		private static void calc_poshgt_tr(ref CInternalVars iv)
		{
			iv.set_hgt_E((short)10, iv.GetSection().height.SI);
			if (!iv.pa_totalview && mdlSulcolGlobals.gProject.Column.SketchParams.scy > 0.0 && iv.hgtf * 300.0 / mdlSulcolGlobals.gProject.Column.SketchParams.scy > 15.0)
			{
				iv.set_hgt_E((short)10, 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy);
			}
			iv.set_posx_E((short)10, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
			if (!iv.GetSection().SketchInfo.CustomizedPosition & (iv.sec == iv.maxsec))
			{
				iv.set_posy_E((short)10, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
			}
			else if (!iv.GetSection().SketchInfo.CustomizedPosition)
			{
				if (iv.get_posy_E((short)7) < iv.get_posy_E((short)4) + iv.get_hgt_E((short)4))
				{
					iv.set_posy_E((short)10, iv.get_posy_E((short)4) + iv.get_hgt_E((short)4));
				}
				else
				{
					iv.set_posy_E((short)10, iv.get_hgt_E((short)6) + mdlSupport.Max(mdlSupport.Max(mdlSupport.Max(mdlSupport.Max(iv.get_posy_E((short)3) + iv.get_hgt_E((short)3), iv.get_posy_E((short)2) + iv.get_hgt_E((short)2)), iv.NextSec().get_posy_E((short)14) + iv.NextSec().get_hgt_E((short)14)), iv.NextSec().get_posy_E((short)15) + iv.NextSec().get_hgt_E((short)15)), iv.get_posy_E((short)6)));
				}
				if (!iv.GetSection().isFirst() && iv.diam != iv.PrevSec().diam)
				{
					iv.set_posy_E((short)10, mdlSupport.Max(iv.get_posy_E((short)10) + 0.025, iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + 2.0 * (iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0)));
				}
			}
		}

		private static void calc_poshgt_Parehgt(ref CInternalVars iv)
		{
			if (iv.pa_rehgt_f > 0.0)
			{
				iv.set_hgt_E((short)11, iv.pa_rehgt_f);
			}
			else
			{
				iv.set_hgt_E((short)11, 0.0);
			}
			iv.set_posy_E((short)11, iv.get_posy_E((short)10) + iv.get_hgt_E((short)10));
			iv.set_posx_E((short)11, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
		}

		private static void CalculateRingkanal(ref CInternalVars iv)
		{
			double num = iv.lbf * (1.0 / iv.rolbf) / 3600.0;
			double num2 = num;
			if ((Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0) & (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0))
			{
				iv.d_abfl_sm = Math.Sqrt((num2 + iv.Liqfeed_load_f) * 4.0 / (Math.PI * 4.0 / 5.0));
			}
			else
			{
				iv.d_abfl_sm = Math.Sqrt(num2 * 4.0 / (Math.PI * 4.0 / 5.0));
			}
			if (iv.d_abfl_sm > 0.2)
			{
				iv.d_abfl_sm = 0.2;
				iv.h_ringk = 1.5 * iv.d_abfl_sm;
				return;
			}
			double num3 = 1.5 * iv.d_abfl_sm * 1000.0;
			double num4 = (Math.Pow(num2 * 16.0 / (0.65 * Math.Pow(iv.d_abfl_sm, 2.0) * 9.869604401089358), 2.0) * (50.0 / 981.0) + iv.d_abfl_sm / 2.0 + 0.05) * 1000.0;
			if (num4 <= num3)
			{
				iv.h_ringk = num3;
			}
			if (num4 > num3)
			{
				iv.h_ringk = num4;
			}
			iv.h_ringk = (double)checked((int)Math.Round(iv.h_ringk)) / 1000.0;
		}

		private static void CalculateLiquidDrawoff(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.liqdroff_type_f, "Total", TextCompare: false) != 0)
			{
				if (iv.sec == iv.maxsec)
				{
					iv.anz_abflr_sm = 0;
				}
				else if ((iv.d_abfl_sm > 200.0) & ((Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) != 0) | (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0)))
				{
					iv.anz_abflr_sm = 2;
				}
				else
				{
					iv.anz_abflr_sm = 1;
				}
			}
			else
			{
				iv.anz_abflr_sm = 0;
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				iv.ablaufkanal_hgt = 0.0;
			}
			else if ((Operators.CompareString(iv.liqdroff_type_f, "Total", TextCompare: false) == 0) | (Operators.CompareString(iv.liqdroff_type_f, "Partial", TextCompare: false) == 0))
			{
				if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
				{
					iv.ablaufkanal_hgt = 2.0 * iv.liqdroff_diam_f / 1000.0;
				}
				else
				{
					iv.ablaufkanal_hgt = 1.5 * iv.liqdroff_diam_f / 1000.0;
				}
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				double num = ((!(iv.diamf < 0.8)) ? 0.165 : 0.09);
				iv.set_posy_E_arr((short)6, iv.get_posy_E((short)6) + iv.liqdroff_diam_f / 2000.0);
				iv.set_posx_E_arr((short)6, iv.get_posx_E((short)6) - num);
			}
			iv.set_posy_E((short)23, iv.get_posy_E((short)6));
			iv.set_hgt_E((short)23, iv.liqdroff_diam_f / 1000.0);
		}

		private static void CalculateCollectorLiquidFeed(ref CInternalVars iv)
		{
			switch (iv.sm_index_f)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 7:
			case 8:
			case 9:
				if (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) != 0 || (((iv.sm_index_f == 7) & vtIsVS(ref iv.NextSec().sm_index_f)) && Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0))
				{
					break;
				}
				iv.set_hgt_E((short)7, iv.liqfeed_diam_f / 1000.0);
				if (Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) != 0)
				{
					if (0.75 * iv.h_ringk + iv.get_hgt_E((short)7) / 2.0 > iv.get_hgt_E((short)6))
					{
						iv.set_hgt_E((short)6, 0.75 * iv.h_ringk + iv.get_hgt_E((short)7) / 2.0);
					}
				}
				else if (0.1 + iv.get_hgt_E((short)7) / 2.0 > iv.get_hgt_E((short)6))
				{
					iv.set_hgt_E((short)6, 0.1 + iv.get_hgt_E((short)7) / 2.0);
				}
				break;
			case 4:
			case 5:
			case 6:
				break;
			}
		}

		private static void calc_poshgt_sm(ref string direc, ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "NONE", TextCompare: false) != 0)
			{
				CalculateRingkanal(ref iv);
				CalculateLiquidDrawoff(ref iv);
				CalculateCollectorLiquidFeed(ref iv);
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					CFeedLiquid cFeedLiquid = (CFeedLiquid)iv.GetSection().SectionInternals.Internals[Conversions.ToString(5)];
					double sI = cFeedLiquid.NozzleDiameter.SI;
					double value = (iv.GetSection().TrayGeometryData.TraySpacing.SI + sI) / 1000.0;
					switch (iv.gasfeed_type_f)
					{
					case "GDP":
					case "GIO":
					case "GIV":
						iv.set_hgt_E((short)6, value);
						break;
					case "NONE":
						iv.set_hgt_E((short)6, 0.0);
						break;
					}
					switch (iv.sm_txt_f)
					{
					case "SK":
					case "SKT":
						CalculateSKHeight(ref iv);
						CalculateCollectorPosition(ref iv);
						break;
					case "NONE":
						iv.set_hgt_E((short)3, 0.0);
						iv.set_hgt_E((short)6, 0.0);
						break;
					default:
						iv.set_hgt_E((short)6, iv.heightsmf / 1000.0 + iv.get_hgt_E((short)23));
						CalculateCollectorPosition(ref iv);
						if ((iv.liqfeed_index_f == 3) & (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0))
						{
							iv.set_hgt_E((short)7, iv.liqfeed_diam_f / 1000.0);
							iv.set_hgt_E((short)6, iv.get_hgt_E((short)6) + 2.0 * iv.get_hgt_E((short)7));
						}
						else
						{
							iv.set_hgt_E((short)7, 0.0);
						}
						break;
					}
				}
				else
				{
					switch (iv.sm_index_f)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 8:
					case 9:
						iv.lam_abst = iv.dw_Lamf / 1000.0;
						iv.lam_br = iv.b_Lamf / 1000.0;
						iv.lam_wehrhgt = iv.h_Lamf / 1000.0;
						iv.lam_hgt = iv.hg_Lamf / 1000.0;
						iv.lamgr_hgt = iv.heightsmf / 1000.0;
						if (((iv.sm_index_f == 1) | (iv.sm_index_f == 9)) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) != 0))
						{
							iv.rt_b_T_sk = iv.rt_b_Tf;
							iv.rt_s_T_sk = iv.rt_s_Tf;
							iv.rt_ht_T_sk = iv.beam_hgtf / 1000.0;
						}
						else if (((Operators.CompareString(iv.sm_txt_f, "SLRT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0)) & (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0))
						{
							iv.sm_anztr_GFK = iv.rt_anztr_f;
						}
						if ((iv.sm_index_f == 2) | (iv.sm_index_f == 3))
						{
							iv.abst_sm_rt = iv.lam_abst / 2.0;
							if (iv.lam_abst / 2.0 < 0.04)
							{
								iv.abst_sm_rt = 0.04;
							}
						}
						break;
					case 4:
					case 5:
					case 7:
						CalculateSKHeight(ref iv);
						break;
					}
					switch (iv.sm_index_f)
					{
					case 0:
					case 8:
						iv.set_hgt_E((short)6, iv.h_ringk + iv.lamgr_hgt + iv.ablaufkanal_hgt);
						break;
					case 1:
					case 9:
						if (Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0)
						{
							iv.set_hgt_E((short)6, iv.h_ringk + iv.lamgr_hgt + iv.ablaufkanal_hgt);
						}
						else
						{
							iv.set_hgt_E((short)6, iv.h_ringk + iv.lamgr_hgt + iv.ablaufkanal_hgt);
						}
						break;
					case 2:
					case 3:
						iv.set_hgt_E((short)6, iv.h_ringk + iv.lam_hgt + iv.abst_sm_rt + iv.ablaufkanal_hgt);
						break;
					}
					CalculateCollectorPosition(ref iv);
				}
			}
			else
			{
				iv.set_hgt_E((short)23, 0.0);
				iv.set_posy_E((short)23, iv.get_posy_E((short)3));
				iv.set_hgt_E((short)6, 0.0);
				iv.set_posy_E((short)6, iv.get_posy_E((short)20) + iv.get_hgt_E((short)5));
				iv.set_posx_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posx2_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
				iv.set_posx3_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posx4_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
			}
			CalculatePositionAndHeightOfLiquidFeedOfCollector(ref iv);
		}

		private static void CalculateSKHeight(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0)
			{
				iv.abst_sm_rt = iv.diamf * 0.8 * 0.5 + 0.04;
			}
			else
			{
				iv.abst_sm_rt = 0.25 * iv.b_Kaf + 0.25;
			}
			switch (iv.GetSection().SectionType)
			{
			case CSection.eSectionType.stPacking:
				if ((Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0))
				{
					iv.set_hgt_E((short)6, iv.heightsmf / 1000.0 + iv.abst_sm_rt + iv.ablaufkanal_hgt);
				}
				else if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
				{
					if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
					{
						iv.set_hgt_E((short)6, iv.heightsmf / 1000.0 + (iv.sk_hgtbm_f / 1000.0 - iv.heightsmf / 1000.0));
					}
					else
					{
						iv.set_hgt_E((short)6, iv.heightsmf / 1000.0 + iv.ablaufkanal_hgt + (iv.sk_hgtbm_f / 1000.0 - iv.ablaufkanal_hgt / 2.0 - iv.heightsmf / 1000.0));
					}
				}
				break;
			case CSection.eSectionType.stTRAY:
				iv.set_hgt_E((short)6, iv.heightsmf / 1000.0);
				break;
			}
			if ((iv.liqfeed_index_f == 3) & (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0))
			{
				iv.set_hgt_E((short)7, iv.liqfeed_diam_f / 1000.0);
				iv.set_hgt_E((short)6, iv.get_hgt_E((short)6) + 2.0 * iv.get_hgt_E((short)7));
			}
			else
			{
				iv.set_hgt_E((short)7, 0.0);
			}
		}

		private static void CalculateCollectorPosition(ref CInternalVars iv)
		{
			if (iv.get_hgt_E((short)4) == 0.0)
			{
				if ((iv.sec != iv.maxsec) | (iv.GetSection().SectionType == CSection.eSectionType.stPacking))
				{
					if (iv.get_posy_E((short)10) > 0.0)
					{
						if (iv.GetSection().SketchInfo.CustomizedPosition)
						{
							iv.set_posy_E((short)6, iv.get_posy_E((short)10) - iv.get_hgt_E((short)6));
						}
						else
						{
							iv.set_posy_E((short)6, mdlSupport.Max(iv.NextSec().get_posy_E((short)14) + iv.NextSec().get_hgt_E((short)14), mdlSupport.Max(iv.get_posy_E((short)3) + iv.get_hgt_E((short)3), mdlSupport.Max(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2), iv.NextSec().get_posy_E((short)15) + iv.NextSec().get_hgt_E((short)15)))));
						}
						if (iv.GetSection().SectionType == CSection.eSectionType.stPacking)
						{
							iv.set_posy_E((short)6, mdlSupport.Max(iv.get_posy_E((short)10) - iv.get_hgt_E((short)6), iv.get_posy_E((short)6)));
						}
						if (iv.sec != iv.maxsec && ((iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY) & ((Operators.CompareString(iv.sm_txt_f, "DC", TextCompare: false) != 0) | (Operators.CompareString(iv.sm_txt_f, "SGO", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SGP", TextCompare: false) == 0))))
						{
							iv.set_posy_E((short)6, mdlSupport.Max(iv.get_posy_E((short)6), iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + iv.NextSec().GetSection().TrayGeometryData.TraySpacing.SI / 1000.0));
						}
					}
					else
					{
						iv.set_posy_E((short)6, iv.get_posy_E((short)5) + iv.get_hgt_E((short)5));
					}
				}
				else
				{
					iv.set_posy_E((short)6, iv.get_posy_E((short)2) + iv.get_hgt_E((short)2));
				}
				iv.set_posx_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posx2_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
				iv.set_posx3_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posx4_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
				if (((Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0) | (Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) == 0)) & (iv.sec != iv.maxsec) & !mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
				{
					if (iv.liqdroff_diam_f == 0.0)
					{
						iv.set_posy_E((short)6, iv.NextSec().get_posy_E((short)15) + iv.NextSec().get_hgt_E((short)15));
					}
					else
					{
						iv.set_posy_E((short)6, iv.NextSec().get_posy_E((short)15) + iv.get_hgt_E((short)15) + 0.05);
					}
				}
			}
			else if ((iv.get_hgt_E((short)4) != 0.0) & mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					iv.set_posy_E((short)6, iv.get_posy_E((short)4) + iv.get_hgt_E((short)4) - iv.get_hgt_E((short)6));
					if (iv.diam > iv.diam_alt)
					{
						switch (iv.sm_txt_f)
						{
						case "SK":
						case "SKT":
						case "SGO":
						case "SGP":
							iv.set_posy_E((short)6, mdlSupport.Max(iv.get_posy_E((short)6), iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + 2.0 * iv.GetSection().TrayGeometryData.TraySpacing.SI / 1000.0));
							break;
						}
					}
				}
				else
				{
					switch (iv.sm_index_f)
					{
					case 0:
					case 1:
					case 8:
					case 9:
						if (iv.GetSection().SketchInfo.CustomizedPosition)
						{
							iv.set_posy_E((short)6, iv.get_posy_E((short)10) - iv.get_hgt_E((short)6));
						}
						else
						{
							iv.set_posy_E((short)6, iv.get_posy_E((short)4) + iv.get_hgt_E((short)4) - iv.get_hgt_E((short)6) + iv.lamgr_hgt - iv.lam_hgt);
						}
						break;
					default:
						iv.set_posy_E((short)6, iv.get_posy_E((short)4) + iv.get_hgt_E((short)4) - iv.get_hgt_E((short)6));
						break;
					}
				}
				double anfx = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.NextSec().diamf * 0.5;
				double anfy = iv.get_posy_E((short)4);
				double endx = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0;
				double endy = iv.get_posy_E((short)4) + iv.dy_konus;
				double num = ((!((iv.sm_index_f == 5) & (iv.diam < iv.NextSec().diamf))) ? 0.0 : (iv.h_kamin * 1.5));
				double posy = iv.get_posy_E((short)6) + num;
				double posy2 = 0.0;
				double posx = default(double);
				double posx2 = default(double);
				find_koord(ref anfx, ref anfy, ref endx, ref endy, ref posy, ref posy2, ref posx, ref posx2, ref iv);
				iv.set_posx_E((short)6, posx);
				posy2 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.NextSec().diamf * 0.5;
				posy = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0;
				double posy3 = iv.get_posy_E((short)6) + num;
				double posy4 = 0.0;
				find_koord(ref posy2, ref anfy, ref posy, ref endy, ref posy3, ref posy4, ref posx, ref posx2, ref iv);
				iv.set_posx2_E((short)6, posx);
				posy4 = iv.get_posy_E((short)6) + iv.ablaufkanal_hgt + num;
				posy3 = 0.0;
				find_koord(ref anfx, ref anfy, ref endx, ref endy, ref posy4, ref posy3, ref posx, ref posx2, ref iv);
				iv.set_posx3_E((short)6, posx);
				posy4 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.NextSec().diamf * 0.5;
				posy3 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0;
				posy2 = iv.get_posy_E((short)6) + iv.ablaufkanal_hgt + num;
				posy = 0.0;
				find_koord(ref posy4, ref anfy, ref posy3, ref endy, ref posy2, ref posy, ref posx, ref posx2, ref iv);
				iv.set_posx4_E((short)6, posx);
			}
			else if ((iv.get_hgt_E((short)4) != 0.0) & !mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
			{
				iv.set_posy_E((short)6, iv.get_posy_E((short)4) + iv.dy_konus + 0.05);
				iv.set_posx_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posx2_E((short)6, mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0);
				iv.set_posx3_E((short)6, iv.get_posx_E((short)6));
				iv.set_posx4_E((short)6, iv.get_posx2_E((short)6));
			}
		}

		private static void CalculatePositionAndHeightOfLiquidFeedOfCollector(ref CInternalVars iv)
		{
			if (Operators.CompareString(iv.sm_txt_f, "NONE", TextCompare: false) != 0)
			{
				if (iv.liqfeed_index_f == 1)
				{
					if (Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) != 0)
					{
						iv.set_posy_E((short)7, iv.get_posy_E((short)6) + 0.75 * iv.h_ringk - iv.get_hgt_E((short)7) / 2.0);
					}
					else
					{
						iv.set_posy_E((short)7, iv.get_posy_E((short)6) + 0.1 - iv.get_hgt_E((short)7) / 2.0);
					}
				}
				else if (iv.liqfeed_index_f == 3)
				{
					switch (iv.sm_txt_f)
					{
					case "SGO":
					case "SGP":
						iv.set_posy_E((short)7, iv.get_posy_E((short)6) + iv.heightsmf / 2000.0 + iv.get_hgt_E((short)7) / 2.0);
						break;
					case "SK":
					case "SKT":
						iv.set_posy_E((short)7, iv.get_posy_E((short)6) + iv.h_kamin + iv.ablaufkanal_hgt + iv.get_hgt_E((short)7) + iv.b_Kaf * 0.5);
						break;
					}
				}
				else
				{
					iv.set_hgt_E((short)7, 0.0);
					iv.set_posy_E((short)7, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
				}
				iv.set_posx_E((short)7, mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0);
				iv.set_posy_E_arr((short)7, iv.get_posy_E((short)7) + 0.5 * iv.get_hgt_E((short)7));
				iv.set_posx_E_arr((short)7, iv.get_posx_E((short)7) - 0.165);
			}
			else
			{
				iv.set_hgt_E((short)7, 0.0);
				iv.set_posy_E((short)7, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6));
			}
		}

		private static void calc_poshgt_sumpf(ref CInternalVars iv)
		{
			if (iv.sec == iv.maxsec)
			{
				iv.set_posy_E((short)1, mdlSulcolGlobals.gProject.Column.SketchParams.strty);
				iv.set_posx_E((short)1, mdlSulcolGlobals.gProject.Column.SketchParams.strty);
				double num = iv.LastSec().lbf * (1.0 / iv.LastSec().rolbf) / 3600.0;
				double diam_ber = Math.Sqrt(num * 4.0 / (Math.PI * 9.0 / 20.0));
				double stU_diam = st_norm_zuw(iv.sec, ref diam_ber);
				iv.stU_diam = stU_diam;
				if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0) != null)
				{
					iv.stU_diam = mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0).Size.SI / 1000.0;
				}
				iv.ellipse_y_sumpf = iv.diam / 2.0 * 0.5 * (0.7 / mdlSulcolGlobals.gProject.Column.SketchParams.scx_scale);
				iv.set_hgt_E((short)1, iv.ellipse_y_sumpf + iv.stU_diam * 0.7 + iv.stU_diam / 10.0);
			}
		}

		private static double find_pos_E_max(ref string Bezug, ref CInternalVars iv)
		{
			double a = default(double);
			double a2 = default(double);
			double a3 = default(double);
			double a4 = default(double);
			double a5 = default(double);
			double b = default(double);
			if (Operators.CompareString(Bezug, "Segment", TextCompare: false) == 0)
			{
				a = iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12);
				a2 = iv.NextSec().get_posy_E((short)13) + iv.NextSec().get_hgt_E((short)13);
				a3 = iv.NextSec().get_posy_E((short)14) + iv.NextSec().get_hgt_E((short)14);
				a4 = iv.NextSec().get_posy_E((short)15) + iv.NextSec().get_hgt_E((short)15);
				a5 = iv.get_posy_E((short)3) + iv.get_hgt_E((short)3);
				b = iv.NextSec().get_posy_E((short)11) + iv.NextSec().get_hgt_E((short)11);
			}
			else if (Operators.CompareString(Bezug, "Kopf", TextCompare: false) == 0)
			{
				a = iv.get_posy_E((short)12) + iv.get_hgt_E((short)12);
				a2 = iv.get_posy_E((short)13) + iv.get_hgt_E((short)13);
				a3 = iv.get_posy_E((short)14) + iv.get_hgt_E((short)14);
				a4 = iv.get_posy_E((short)15) + iv.get_hgt_E((short)15);
				a5 = 0.0;
				b = 0.0;
			}
			return mdlSupport.Max(a, mdlSupport.Max(a2, mdlSupport.Max(a3, mdlSupport.Max(a4, mdlSupport.Max(a5, b)))));
		}

		public static bool vtIsVS(ref short vt_index)
		{
			short num = vt_index;
			if (num == 13 || num == 14 || num == 15 || num == 35)
			{
				return true;
			}
			return false;
		}

		public static bool smIsSK(ref short sm_index)
		{
			switch (sm_index)
			{
			case 4:
			case 5:
			case 7:
				return true;
			default:
				return false;
			}
		}

		public static void find_koord(ref double anfx, ref double anfy, ref double endx, ref double endy, ref double posy1, ref double posy2, ref double posx1, ref double posx2, ref CInternalVars iv)
		{
			if (posy1 > endy)
			{
				posx1 = endx;
				posx2 = posx1;
				return;
			}
			if ((posy2 < anfy) & (posy2 != 0.0))
			{
				posx1 = anfx;
				posx2 = posx1;
				return;
			}
			double num = default(double);
			double num2 = default(double);
			double num3;
			double num4;
			double num5;
			if (posy1 < anfy)
			{
				posx1 = anfx;
			}
			else
			{
				num = endx - anfx;
				num2 = endy - anfy;
				num3 = posy1 - anfy;
				num4 = num2 / num3;
				num5 = num / num4;
				posx1 = anfx + num5;
			}
			if (posy2 == 0.0)
			{
				return;
			}
			if (posy2 > endy)
			{
				posx2 = endx;
				return;
			}
			num3 = posy2 - anfy;
			if (num3 < 0.0)
			{
				posx2 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diamo / 2.0;
			}
			num4 = num2 / num3;
			num5 = num / num4;
			posx2 = anfx + num5;
		}

		private static double GetLiquidInletDiameter(CInternalVars iv)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			double result = ((column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec) == null) ? (iv.diam_norm * 1000.0) : column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, iv.sec).Size.SI);
			column = null;
			return result;
		}

		public static double GetNozzleLength(double aDiam)
		{
			return Conversions.ToDouble(Interaction.IIf(aDiam < 0.8, 0.075, 0.15));
		}

		public static double GetMaxClearanceLength(CSection aSection)
		{
			if (aSection != null)
			{
				double a = mdlSupport.Max(a, aSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength.SI);
				a = mdlSupport.Max(a, aSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength.SI);
				a = mdlSupport.Max(a, aSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard.SI);
				return mdlSupport.Max(a, aSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard.SI);
			}
			double result = default(double);
			return result;
		}
	}
}
