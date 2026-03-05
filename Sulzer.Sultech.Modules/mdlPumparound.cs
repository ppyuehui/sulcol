using System;
using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	internal sealed class mdlPumparound
	{
		public static void CalculateAllPumparounds()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.Pumparounds.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPumparound cPumparound = (CPumparound)enumerator.Current;
					CalculatePumparound(cPumparound, mdlSulcolGlobals.gProject.Column.GetPumparoundResult(cPumparound.Id));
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

		public static void CalculatePumparound(CPumparound aPumparound, CPumparoundResult aPumparoundResult)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			CPumparound cPumparound = default(CPumparound);
			CSection cSection = default(CSection);
			CSection cSection2 = default(CSection);
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double sI = default(double);
			double sI2 = default(double);
			double sI3 = default(double);
			double x = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			short num14 = default(short);
			short num15 = default(short);
			double x2 = default(double);
			double num16 = default(double);
			short num17 = default(short);
			short num18 = default(short);
			CSection cSection3 = default(CSection);
			double num19 = default(double);
			double num20 = default(double);
			double num21 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					short num13;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (!ValidateInput(aPumparound))
						{
							goto end_IL_0000;
						}
						goto IL_0010;
					case 1634:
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
								case 4:
									goto IL_0010;
								case 5:
									goto IL_0016;
								case 6:
									goto IL_0041;
								case 7:
									goto IL_006b;
								case 8:
									goto IL_0089;
								case 9:
									goto IL_00a7;
								case 10:
									goto IL_00c6;
								case 11:
									goto IL_00df;
								case 13:
									goto IL_00f6;
								case 14:
									goto IL_00fa;
								case 12:
								case 15:
								case 16:
									goto IL_0101;
								case 17:
									goto IL_011e;
								case 18:
									goto IL_013a;
								case 19:
									goto IL_0157;
								case 20:
									goto IL_0177;
								case 21:
									goto IL_019f;
								case 22:
									goto IL_01ae;
								case 23:
									goto IL_01cc;
								case 24:
									goto IL_01dd;
								case 25:
								case 26:
									goto IL_01ec;
								case 27:
									goto IL_0210;
								case 28:
									goto IL_0231;
								case 29:
									goto IL_0246;
								case 30:
									goto IL_0257;
								case 31:
									goto IL_0261;
								case 32:
									goto IL_0264;
								case 33:
									goto IL_027b;
								case 34:
									goto IL_02b2;
								case 35:
									goto IL_02c2;
								case 36:
									goto IL_02dd;
								case 38:
								case 39:
									goto IL_02e5;
								case 40:
									goto IL_0321;
								case 41:
									goto IL_0346;
								case 42:
								case 43:
									goto IL_0358;
								case 44:
									goto IL_0379;
								case 45:
									goto IL_0398;
								case 46:
									goto IL_03b8;
								case 47:
								case 48:
									goto IL_03ca;
								case 50:
								case 51:
									goto IL_03d2;
								case 52:
									goto IL_03e3;
								case 54:
									goto IL_03f4;
								case 55:
									goto IL_0405;
								case 57:
								case 58:
									goto IL_0416;
								case 49:
								case 53:
								case 56:
								case 59:
								case 60:
									goto IL_0425;
								case 37:
								case 61:
								case 62:
								case 63:
									goto IL_043a;
								case 64:
									goto IL_044b;
								case 65:
									goto IL_0474;
								case 66:
									goto IL_049a;
								case 67:
									goto IL_04b4;
								case 69:
									goto IL_04ca;
								case 70:
									goto IL_04ce;
								case 68:
								case 71:
								case 72:
									goto end_IL_0000_3;
								case 74:
									num = 74;
									modErrorHandling.ErrorHandler("Pumpar.Command1");
									goto case 75;
								case 75:
									num = 75;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 73:
								case 76:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_044b:
						num = 64;
						aPumparoundResult.KReq.SI = 1000.0 * aPumparound.Duty.SI / (num5 * num6);
						goto IL_0474;
						IL_0010:
						num = 4;
						cPumparound = aPumparound;
						goto IL_0016;
						IL_0016:
						num = 5;
						cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false)];
						goto IL_0041;
						IL_0041:
						num = 6;
						cSection2 = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false)];
						goto IL_006b;
						IL_006b:
						num = 7;
						num7 = cPumparound.GasBottomTemperature.SI - cPumparound.LiquidBottomTemperature.SI;
						goto IL_0089;
						IL_0089:
						num = 8;
						num8 = cPumparound.GasTopTemperature.SI - cPumparound.LiquidTopTemperature.SI;
						goto IL_00a7;
						IL_00a7:
						num = 9;
						num9 = cPumparound.LiquidBottomTemperature.SI - cPumparound.LiquidTopTemperature.SI;
						goto IL_00c6;
						IL_00c6:
						num = 10;
						if (Math.Abs(num7 - num8) > 0.0)
						{
							goto IL_00df;
						}
						goto IL_00f6;
						IL_00df:
						num = 11;
						num6 = (num7 - num8) / Math.Log(num7 / num8);
						goto IL_0101;
						IL_00f6:
						num = 13;
						goto IL_00fa;
						IL_00fa:
						num = 14;
						num6 = num7;
						goto IL_0101;
						IL_0101:
						num = 16;
						sI = cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.SI;
						goto IL_011e;
						IL_011e:
						num = 17;
						sI2 = cSection2.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI;
						goto IL_013a;
						IL_013a:
						num = 18;
						sI3 = cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.SI;
						goto IL_0157;
						IL_0157:
						num = 19;
						x = cSection.GeometryData.Diameter.SI / 1000.0;
						goto IL_0177;
						IL_0177:
						num = 20;
						num10 = Math.Pow(x, 2.0) * Math.PI / 4.0;
						goto IL_019f;
						IL_019f:
						num = 21;
						num11 = 0.0;
						goto IL_01ae;
						IL_01ae:
						num = 22;
						num12 = 400.0 * (sI2 - sI) / (sI2 + sI) / num9;
						goto IL_01cc;
						IL_01cc:
						num = 23;
						if (num12 > 0.6)
						{
							goto IL_01dd;
						}
						goto IL_01ec;
						IL_01dd:
						num = 24;
						num12 = 0.6;
						goto IL_01ec;
						IL_01ec:
						num = 26;
						num13 = cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false);
						num14 = cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false);
						num15 = num13;
						goto IL_0251;
						IL_0251:
						if (num15 <= num14)
						{
							goto IL_0210;
						}
						goto IL_0257;
						IL_0257:
						num = 30;
						num5 = num10 * num11;
						goto IL_0261;
						IL_0261:
						cPumparound = null;
						goto IL_0264;
						IL_0264:
						num = 32;
						x2 = sI / (sI3 * num10 * 2.445);
						goto IL_027b;
						IL_027b:
						num = 33;
						num16 = 149.0 * Math.Pow(x2, 0.3333) / (1.0 - num12) * 18.63;
						goto IL_02b2;
						IL_02b2:
						num = 34;
						if (cSection2.SectionType == CSection.eSectionType.stPacking)
						{
							goto IL_02c2;
						}
						goto IL_043a;
						IL_02c2:
						num = 35;
						num17 = mdlPackingCalc.Packtxt2index(cSection2.PackingGeometryData.PackingType.RawValue);
						goto IL_02dd;
						IL_02dd:
						num = 36;
						num18 = num17;
						goto IL_02e5;
						IL_02e5:
						num = 39;
						if ((num18 >= 0 && num18 <= 11) || num18 == 18 || num18 == 29 || num18 == 30 || num18 == 41 || num18 == 47 || num18 == 67 || num18 == 60)
						{
							goto IL_0321;
						}
						goto IL_043a;
						IL_049a:
						num = 66;
						if (aPumparoundResult.KReqPerKCalc.SI > 1.0)
						{
							goto IL_04b4;
						}
						goto IL_04ca;
						IL_0474:
						num = 65;
						aPumparoundResult.KReqPerKCalc.SI = aPumparoundResult.KReq.SI / aPumparoundResult.KCalc.SI;
						goto IL_049a;
						IL_04b4:
						num = 67;
						aPumparoundResult.KReqPerKCalc.WarningMessage = "Heat transfer limitation, contact refinery expert";
						break;
						IL_04ca:
						num = 69;
						goto IL_04ce;
						IL_04ce:
						num = 70;
						aPumparoundResult.KReqPerKCalc.WarningMessage = "";
						break;
						IL_0210:
						num = 27;
						cSection3 = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num15];
						goto IL_0231;
						IL_0231:
						num = 28;
						num11 += cSection3.height.SI;
						goto IL_0246;
						IL_0246:
						num = 29;
						num15 = checked((short)unchecked(num15 + 1));
						goto IL_0251;
						IL_0321:
						num = 40;
						if (cSection2.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI > 0.9)
						{
							goto IL_0346;
						}
						goto IL_0358;
						IL_0346:
						num = 41;
						num16 *= 1.17;
						goto IL_0358;
						IL_0358:
						num = 43;
						num19 = 2.0 * mdlPackingCalc.packingTypes[num17].A0;
						goto IL_0379;
						IL_0379:
						num = 44;
						num16 *= num19 * 0.0077 + 0.3065;
						goto IL_0398;
						IL_0398:
						num = 45;
						if (mdlPackingCalc.packingTypes[num17].Phi <= 30.0)
						{
							goto IL_03b8;
						}
						goto IL_03ca;
						IL_03b8:
						num = 46;
						num16 *= 0.734;
						goto IL_03ca;
						IL_03ca:
						num = 48;
						num20 = num19;
						goto IL_03d2;
						IL_03d2:
						num = 51;
						if (num20 <= 100.0)
						{
							goto IL_03e3;
						}
						goto IL_03f4;
						IL_03e3:
						num = 52;
						num21 = 1.0;
						goto IL_0425;
						IL_03f4:
						num = 54;
						if (num20 <= 200.0)
						{
							goto IL_0405;
						}
						goto IL_0416;
						IL_0405:
						num = 55;
						num21 = 0.8;
						goto IL_0425;
						IL_0416:
						num = 58;
						num21 = 0.7;
						goto IL_0425;
						IL_0425:
						num = 60;
						aPumparoundResult.HeightTooSmall.RawValue = num11 < num21;
						goto IL_043a;
						IL_043a:
						num = 63;
						aPumparoundResult.KCalc.SI = num16;
						goto IL_044b;
						end_IL_0000_3:
						break;
					}
					num = 72;
					FormAccess.FormPumparound().UpdateWarnings();
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1634;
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

		private static bool ValidateInput(CPumparound aPumparound)
		{
			bool flag = true;
			CPumparound cPumparound = aPumparound;
			double num = cPumparound.GasBottomTemperature.SI - cPumparound.LiquidBottomTemperature.SI;
			double num2 = cPumparound.GasTopTemperature.SI - cPumparound.LiquidTopTemperature.SI;
			if (num <= 0.0)
			{
				cPumparound.LiquidBottomTemperature.ErrorMessage = mdlSulcolGlobals.note[86];
				cPumparound.GasBottomTemperature.ErrorMessage = mdlSulcolGlobals.note[86];
				flag = false;
			}
			if (num2 <= 0.0)
			{
				cPumparound.LiquidTopTemperature.ErrorMessage = mdlSulcolGlobals.note[86];
				cPumparound.GasTopTemperature.ErrorMessage = mdlSulcolGlobals.note[86];
				flag = false;
			}
			if (cPumparound.LiquidBottomTemperature.SI == cPumparound.LiquidTopTemperature.SI)
			{
				cPumparound.LiquidBottomTemperature.ErrorMessage = "Liquid top temperature and Liquid botttom temperature could not be the same.";
				cPumparound.LiquidTopTemperature.ErrorMessage = cPumparound.LiquidBottomTemperature.ErrorMessage;
				flag = false;
			}
			if ((cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false) > mdlSulcolGlobals.gProject.SectionController.sections.Count) | (cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false) < 1))
			{
				cPumparound.TopSectionNumber.ErrorMessage = mdlSulcolGlobals.note[85];
				flag = false;
			}
			if ((cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false) > mdlSulcolGlobals.gProject.SectionController.sections.Count) | (cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false) < 1))
			{
				cPumparound.BottomSectionNumber.ErrorMessage = mdlSulcolGlobals.note[85];
				flag = false;
			}
			if (cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false) > cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false))
			{
				cPumparound.TopSectionNumber.ErrorMessage = "The bottom section number has to be bigger or equal to the top section number.";
				cPumparound.BottomSectionNumber.ErrorMessage = "The bottom section number has to be bigger or equal to the top section number.";
				flag = false;
			}
			checked
			{
				if (flag && cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false) != cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false))
				{
					short num3 = (short)(cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false) + 1);
					short num4 = cPumparound.BottomSectionNumber.get_RawValue(aForceThrough: false);
					for (short num5 = num3; num5 <= num4; num5 = (short)unchecked(num5 + 1))
					{
						CSection cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num5];
						if (!cSection.Mixed.RawValue)
						{
							cPumparound.TopSectionNumber.ErrorMessage = mdlSulcolGlobals.note[87];
							cPumparound.BottomSectionNumber.ErrorMessage = mdlSulcolGlobals.note[87];
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.sections[cPumparound.TopSectionNumber.get_RawValue(aForceThrough: false)], null, "SectionType", new object[0], null, null, null), CSection.eSectionType.stTRAY, TextCompare: false))
					{
						cPumparound.TopSectionNumber.ErrorMessage = "Pumparounds can only be used with packings.";
						flag = false;
					}
					else
					{
						cPumparound.TopSectionNumber.ErrorMessage = string.Empty;
					}
				}
				cPumparound = null;
				return flag;
			}
		}
	}
}
