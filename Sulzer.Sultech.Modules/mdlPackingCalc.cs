using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	internal sealed class mdlPackingCalc
	{
		public const short NoMatTyp = 25;

		public const short NoMatPack = 50;

		public static Dictionary<int, PackingType> packingTypes;

		public static double EPS;

		public static string[] Mattyp = new string[26];

		public static double[] EModul = new double[26];

		public static double[] rho = new double[26];

		public static string[] mat_pack = new string[51];

		public static double[] rho_mat_pack = new double[51];

		public static string[] mat_pack_aisi = new string[51];

		public static void FlutCalc(PackingType aPack, double aSheetThickness, double RhoG, double RhoL, double GSTR, double LSTR, double aDiameterM, double Sigma, double VISL, ref double outF1, ref double outFmax, ref double outFkorr, ref double outFmaxl, ref double outF2, ref double outLL)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			double num8 = default(double);
			int num2 = default(int);
			int num3 = default(int);
			double num7 = default(double);
			double num5 = default(double);
			double num6 = default(double);
			double num9 = default(double);
			double num10 = default(double);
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
			double num25 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					double num11;
					double num24;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						num8 = LSTR / GSTR;
						goto IL_000a;
					case 1640:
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
									goto IL_000a;
								case 3:
									goto IL_001e;
								case 4:
									goto IL_002d;
								case 5:
									goto IL_0038;
								case 6:
									goto IL_004b;
								case 7:
									goto IL_005a;
								case 8:
									goto IL_0064;
								case 9:
									goto IL_0074;
								case 10:
									goto IL_008e;
								case 11:
									goto IL_00a8;
								case 12:
									goto IL_00b2;
								case 13:
									goto IL_00bc;
								case 14:
									goto IL_00c6;
								case 15:
									goto IL_00ce;
								case 16:
								case 17:
									goto IL_00d6;
								case 18:
									goto IL_00e4;
								case 19:
									goto IL_0102;
								case 20:
									goto IL_010c;
								case 21:
									goto IL_0116;
								case 22:
									goto IL_011e;
								case 23:
								case 24:
								case 25:
									goto IL_0126;
								case 26:
									goto IL_0134;
								case 27:
									goto IL_0152;
								case 28:
									goto IL_015c;
								case 29:
									goto IL_0166;
								case 30:
									goto IL_016e;
								case 34:
									goto IL_0178;
								case 35:
									goto IL_017c;
								case 36:
									goto IL_0192;
								case 38:
									goto IL_01a1;
								case 39:
									goto IL_01a5;
								case 31:
								case 32:
								case 33:
								case 37:
								case 40:
								case 41:
								case 42:
									goto IL_01b2;
								case 43:
									goto IL_01bd;
								case 44:
									goto IL_01c8;
								case 45:
									goto IL_01dd;
								case 46:
									goto IL_01ec;
								case 47:
									goto IL_01f5;
								case 48:
									goto IL_0205;
								case 49:
									goto IL_023b;
								case 50:
									goto IL_024f;
								case 51:
									goto IL_0265;
								case 52:
									goto IL_0277;
								case 53:
									goto IL_02a0;
								case 54:
									goto IL_02aa;
								case 55:
									goto IL_02d1;
								case 56:
									goto IL_0305;
								case 57:
								case 58:
								case 59:
									goto IL_0312;
								case 60:
									goto IL_033c;
								case 61:
									goto IL_0354;
								case 62:
									goto IL_036b;
								case 63:
									goto IL_0393;
								case 64:
									goto IL_03bb;
								case 65:
									goto IL_03cb;
								case 66:
									goto IL_03d8;
								case 67:
									goto IL_03f3;
								case 68:
									goto IL_040e;
								case 69:
									goto IL_0418;
								case 70:
								case 71:
									goto IL_0420;
								case 72:
									goto IL_042e;
								case 73:
									goto IL_044d;
								case 74:
									goto IL_0457;
								case 75:
								case 76:
								case 77:
									goto IL_045f;
								case 78:
									goto IL_046d;
								case 79:
									goto IL_048c;
								case 80:
									goto IL_0496;
								case 81:
								case 82:
								case 83:
									goto IL_049e;
								case 84:
									goto end_IL_0000_2;
								case 86:
									num = 86;
									modErrorHandling.ErrorHandler("Calc.calc_flutcalc");
									goto case 87;
								case 87:
									num = 87;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 85:
								case 88:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_046d:
						num = 78;
						num7 = num5 * 0.397 - 0.815 * num6;
						goto IL_048c;
						IL_000a:
						num = 2;
						num5 = aPack.CorrFactorSigmaVisc(Sigma, VISL, LSTR, RhoL, aDiameterM);
						goto IL_001e;
						IL_001e:
						num = 3;
						outFkorr = 1.0;
						goto IL_002d;
						IL_002d:
						num = 4;
						num9 = aPack.A1(aSheetThickness);
						goto IL_0038;
						IL_0038:
						num = 5;
						if (num8 > 0.0)
						{
							goto IL_004b;
						}
						goto IL_0178;
						IL_004b:
						num = 6;
						num10 = Math.Sqrt(RhoL / RhoG) / num8;
						goto IL_005a;
						IL_005a:
						num = 7;
						num10 = Math.Sqrt(num10);
						goto IL_0064;
						IL_0064:
						num = 8;
						num11 = num8 * Math.Sqrt(RhoG / RhoL);
						goto IL_0074;
						IL_0074:
						num = 9;
						num12 = num5 * aPack.get_C1((short)1) / (num10 + aPack.get_C0((short)1));
						goto IL_008e;
						IL_008e:
						num = 10;
						num13 = num5 * aPack.get_C1((short)2) / (num10 + aPack.get_C0((short)2));
						goto IL_00a8;
						IL_00a8:
						num = 11;
						num14 = num12 * num10;
						goto IL_00b2;
						IL_00b2:
						num = 12;
						num15 = num13 * num10;
						goto IL_00bc;
						IL_00bc:
						num = 13;
						if (num15 > num14)
						{
							goto IL_00c6;
						}
						goto IL_00d6;
						IL_00c6:
						num = 14;
						num12 = num13;
						goto IL_00ce;
						IL_00ce:
						num = 15;
						num14 = num15;
						goto IL_00d6;
						IL_00d6:
						num = 17;
						if (aPack.Index == 41)
						{
							goto IL_00e4;
						}
						goto IL_0126;
						IL_00e4:
						num = 18;
						num13 = num5 * 0.37 / (num10 + 0.8);
						goto IL_0102;
						IL_0102:
						num = 19;
						num15 = num13 * num10;
						goto IL_010c;
						IL_010c:
						num = 20;
						if (num15 > num14)
						{
							goto IL_0116;
						}
						goto IL_0126;
						IL_0116:
						num = 21;
						num12 = num13;
						goto IL_011e;
						IL_011e:
						num = 22;
						num14 = num15;
						goto IL_0126;
						IL_0126:
						num = 25;
						if (aPack.Index == 47)
						{
							goto IL_0134;
						}
						goto IL_01b2;
						IL_0134:
						num = 26;
						num13 = num5 * 0.397 / (num10 + 0.815);
						goto IL_0152;
						IL_0152:
						num = 27;
						num15 = num13 * num10;
						goto IL_015c;
						IL_015c:
						num = 28;
						if (num15 > num14)
						{
							goto IL_0166;
						}
						goto IL_01b2;
						IL_0166:
						num = 29;
						num12 = num13;
						goto IL_016e;
						IL_016e:
						num = 30;
						num14 = num15;
						goto IL_01b2;
						IL_0178:
						num = 34;
						goto IL_017c;
						IL_017c:
						num = 35;
						if (aPack.get_C1((short)2) > 0.0)
						{
							goto IL_0192;
						}
						goto IL_01a1;
						IL_0192:
						num = 36;
						num14 = aPack.get_C1((short)2);
						goto IL_01b2;
						IL_01a1:
						num = 38;
						goto IL_01a5;
						IL_01a5:
						num = 39;
						num14 = aPack.get_C1((short)1);
						goto IL_01b2;
						IL_01b2:
						num = 42;
						num12 *= num12;
						goto IL_01bd;
						IL_01bd:
						num = 43;
						num14 *= num14;
						goto IL_01c8;
						IL_01c8:
						num = 44;
						num16 = num14 * num9 / Math.Sqrt(RhoG / (RhoL - RhoG));
						goto IL_01dd;
						IL_01dd:
						num = 45;
						num17 = num16 * Math.Sqrt(RhoG);
						goto IL_01ec;
						IL_01ec:
						num = 46;
						outFmax = num17;
						goto IL_01f5;
						IL_01f5:
						num = 47;
						EPS = aPack.Eps(aSheetThickness);
						goto IL_0205;
						IL_0205:
						num = 48;
						if (!aPack.IsRing && aPack.Index != 72 && aPack.Index != 73 && aPack.Index != 75)
						{
							goto IL_023b;
						}
						goto IL_0312;
						IL_048c:
						num = 79;
						if (num7 > num18)
						{
							goto IL_0496;
						}
						goto IL_049e;
						IL_0496:
						num = 80;
						num18 = num7;
						goto IL_049e;
						IL_049e:
						num = 83;
						num18 *= num18;
						break;
						IL_023b:
						num = 49;
						if (aDiameterM < 1.0)
						{
							goto IL_024f;
						}
						goto IL_0312;
						IL_024f:
						num = 50;
						num19 = 2.0 / aPack.A0;
						goto IL_0265;
						IL_0265:
						num = 51;
						num20 = 1.0 / num19;
						goto IL_0277;
						IL_0277:
						num = 52;
						num21 = 4.0 * (1.0 - 2.0 / num20) / num20;
						goto IL_02a0;
						IL_02a0:
						num = 53;
						num22 = aDiameterM / num19;
						goto IL_02aa;
						IL_02aa:
						num = 54;
						num23 = 4.0 * (1.0 - 2.0 / num22) / num22;
						goto IL_02d1;
						IL_02d1:
						num = 55;
						outFkorr = (1.0 - 0.88 * num23) / (1.0 - 0.88 * num21);
						goto IL_0305;
						IL_0305:
						num = 56;
						outFmax = outFkorr * num17;
						goto IL_0312;
						IL_0312:
						num = 59;
						outF2 = GSTR / (900.0 * aDiameterM * aDiameterM * Math.PI * Math.Sqrt(RhoG));
						goto IL_033c;
						IL_033c:
						num = 60;
						outF1 = 100.0 * outF2 / outFmax;
						goto IL_0354;
						IL_0354:
						num = 61;
						num24 = outF1 * outFmax / 100.0;
						goto IL_036b;
						IL_036b:
						num = 62;
						outLL = 4.0 * num8 * GSTR / (Math.PI * aDiameterM * aDiameterM * RhoL);
						goto IL_0393;
						IL_0393:
						num = 63;
						num25 = num8 * outF1 / 100.0 * num17 * Math.Sqrt(RhoG) / Math.Sqrt(RhoL) / num9;
						goto IL_03bb;
						IL_03bb:
						num = 64;
						num6 = num25 / Math.Sqrt(RhoL - RhoG);
						goto IL_03cb;
						IL_03cb:
						num = 65;
						num6 = Math.Sqrt(num6);
						goto IL_03d8;
						IL_03d8:
						num = 66;
						num18 = num5 * aPack.get_C1((short)1) - aPack.get_C0((short)1) * num6;
						goto IL_03f3;
						IL_03f3:
						num = 67;
						num7 = num5 * aPack.get_C1((short)2) - aPack.get_C0((short)2) * num6;
						goto IL_040e;
						IL_040e:
						num = 68;
						if (num7 > num18)
						{
							goto IL_0418;
						}
						goto IL_0420;
						IL_0418:
						num = 69;
						num18 = num7;
						goto IL_0420;
						IL_0420:
						num = 71;
						if (aPack.Index == 41)
						{
							goto IL_042e;
						}
						goto IL_045f;
						IL_042e:
						num = 72;
						num7 = num5 * 0.37 - 0.8 * num6;
						goto IL_044d;
						IL_044d:
						num = 73;
						if (num7 > num18)
						{
							goto IL_0457;
						}
						goto IL_045f;
						IL_0457:
						num = 74;
						num18 = num7;
						goto IL_045f;
						IL_045f:
						num = 77;
						if (aPack.Index == 47)
						{
							goto IL_046d;
						}
						goto IL_049e;
						end_IL_0000_2:
						break;
					}
					num = 84;
					outFmaxl = num18 * num9 / Math.Sqrt(RhoG / (RhoL - RhoG)) * Math.Sqrt(RhoG);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1640;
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

		public static void PreDrp(double FVD, double FMAXL, int IPTYP, double WLL, double RhoG, double RhoL, double VISL, double VISG, double Sigma, double FKORR, ref double outDpm, ref double outHl)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			PackingType packingType = default(PackingType);
			int num2 = default(int);
			int num3 = default(int);
			double num6 = default(double);
			double num5 = default(double);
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
			string typeName = default(string);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			string typeName2 = default(string);
			double num20 = default(double);
			double num21 = default(double);
			double y = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			int num26 = default(int);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			int num32 = default(int);
			double num33 = default(double);
			double num34 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						packingType = packingTypes[IPTYP];
						goto IL_0010;
					case 8541:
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
									goto IL_0010;
								case 3:
									goto IL_0032;
								case 4:
									goto IL_0042;
								case 5:
									goto IL_0055;
								case 6:
									goto IL_0068;
								case 7:
									goto IL_0078;
								case 8:
									goto IL_008b;
								case 9:
									goto IL_00a1;
								case 10:
									goto IL_00b2;
								case 12:
									goto IL_00f7;
								case 13:
									goto IL_00fb;
								case 11:
								case 14:
								case 15:
									goto IL_0150;
								case 16:
									goto IL_015b;
								case 17:
									goto IL_017a;
								case 18:
									goto IL_018b;
								case 20:
									goto IL_01ac;
								case 21:
									goto IL_01b0;
								case 19:
								case 22:
								case 23:
									goto IL_01be;
								case 25:
									goto IL_01f7;
								case 26:
									goto IL_01fb;
								case 27:
									goto IL_020a;
								case 24:
								case 28:
								case 29:
									goto IL_0219;
								case 30:
									goto IL_0251;
								case 32:
								case 33:
									goto IL_025e;
								case 34:
									goto IL_0306;
								case 35:
									goto IL_0317;
								case 36:
									goto IL_0346;
								case 37:
									goto IL_035a;
								case 40:
									goto IL_036e;
								case 41:
									goto IL_0372;
								case 44:
									goto IL_0386;
								case 45:
									goto IL_039d;
								case 46:
									goto IL_03ae;
								case 47:
									goto IL_03dd;
								case 48:
									goto IL_03f1;
								case 51:
									goto IL_0405;
								case 52:
									goto IL_0409;
								case 55:
									goto IL_041d;
								case 56:
									goto IL_0434;
								case 57:
									goto IL_0445;
								case 58:
									goto IL_0474;
								case 59:
									goto IL_0488;
								case 62:
									goto IL_049c;
								case 63:
									goto IL_04a0;
								case 66:
									goto IL_04b4;
								case 67:
									goto IL_04cb;
								case 68:
									goto IL_04dc;
								case 69:
									goto IL_050b;
								case 70:
									goto IL_051f;
								case 73:
									goto IL_0533;
								case 74:
									goto IL_0537;
								case 77:
									goto IL_054b;
								case 78:
									goto IL_0562;
								case 79:
									goto IL_0573;
								case 80:
									goto IL_05a2;
								case 81:
									goto IL_05b6;
								case 84:
									goto IL_05ca;
								case 85:
									goto IL_05ce;
								case 88:
									goto IL_05e2;
								case 89:
									goto IL_05f6;
								case 91:
									goto IL_060a;
								case 92:
									goto IL_0621;
								case 93:
									goto IL_0632;
								case 94:
									goto IL_0661;
								case 95:
									goto IL_0675;
								case 98:
									goto IL_0689;
								case 99:
									goto IL_068d;
								case 102:
									goto IL_06a1;
								case 103:
									goto IL_06b8;
								case 104:
									goto IL_06c9;
								case 105:
									goto IL_06f8;
								case 106:
									goto IL_070c;
								case 109:
									goto IL_0720;
								case 110:
									goto IL_0724;
								case 113:
									goto IL_0738;
								case 114:
									goto IL_074f;
								case 115:
									goto IL_0760;
								case 116:
									goto IL_078f;
								case 117:
									goto IL_07a3;
								case 120:
									goto IL_07b7;
								case 121:
									goto IL_07bb;
								case 124:
								case 125:
									goto IL_07cf;
								case 126:
									goto IL_07e0;
								case 128:
									goto IL_07f1;
								case 129:
									goto IL_07f8;
								case 130:
									goto IL_080c;
								case 132:
									goto IL_0840;
								case 133:
									goto IL_0847;
								case 31:
								case 38:
								case 39:
								case 42:
								case 43:
								case 49:
								case 50:
								case 53:
								case 54:
								case 60:
								case 61:
								case 64:
								case 65:
								case 71:
								case 72:
								case 75:
								case 76:
								case 82:
								case 83:
								case 86:
								case 87:
								case 90:
								case 96:
								case 97:
								case 100:
								case 101:
								case 107:
								case 108:
								case 111:
								case 112:
								case 118:
								case 119:
								case 122:
								case 123:
								case 127:
								case 131:
								case 134:
								case 135:
								case 136:
								case 137:
									goto IL_0859;
								case 138:
									goto IL_0883;
								case 139:
									goto IL_08bd;
								case 140:
									goto IL_08d4;
								case 142:
								case 143:
									goto IL_08e4;
								case 144:
									goto IL_08fb;
								case 145:
									goto IL_0931;
								case 147:
									goto IL_096c;
								case 148:
									goto IL_0983;
								case 149:
									goto IL_09b9;
								case 151:
									goto IL_09f4;
								case 152:
									goto IL_0a0b;
								case 153:
									goto IL_0a41;
								case 155:
									goto IL_0a7c;
								case 156:
									goto IL_0a93;
								case 157:
									goto IL_0ac9;
								case 159:
									goto IL_0b04;
								case 160:
									goto IL_0b1b;
								case 161:
									goto IL_0b51;
								case 163:
									goto IL_0b8c;
								case 164:
									goto IL_0ba3;
								case 165:
									goto IL_0bae;
								case 167:
									goto IL_0bbe;
								case 168:
									goto IL_0bd5;
								case 169:
									goto IL_0c0b;
								case 171:
									goto IL_0c46;
								case 172:
									goto IL_0c5d;
								case 173:
									goto IL_0c93;
								case 175:
									goto IL_0cce;
								case 176:
									goto IL_0ce5;
								case 177:
									goto IL_0d1b;
								case 179:
									goto IL_0d56;
								case 180:
									goto IL_0d6d;
								case 181:
									goto IL_0da3;
								case 183:
									goto IL_0dde;
								case 184:
									goto IL_0df5;
								case 185:
									goto IL_0e00;
								case 187:
									goto IL_0e10;
								case 188:
									goto IL_0e27;
								case 189:
									goto IL_0e5d;
								case 191:
									goto IL_0e98;
								case 192:
									goto IL_0eaf;
								case 193:
									goto IL_0ee5;
								case 195:
									goto IL_0f20;
								case 196:
									goto IL_0f37;
								case 197:
									goto IL_0f6d;
								case 199:
									goto IL_0fa8;
								case 200:
									goto IL_0fbf;
								case 201:
									goto IL_0ff5;
								case 203:
									goto IL_1030;
								case 204:
									goto IL_1047;
								case 205:
									goto IL_107d;
								case 207:
									goto IL_10b8;
								case 208:
									goto IL_10cf;
								case 209:
									goto IL_1105;
								case 211:
									goto IL_1140;
								case 212:
									goto IL_1157;
								case 213:
									goto IL_118d;
								case 141:
								case 146:
								case 150:
								case 154:
								case 158:
								case 162:
								case 166:
								case 170:
								case 174:
								case 178:
								case 182:
								case 186:
								case 190:
								case 194:
								case 198:
								case 202:
								case 206:
								case 210:
								case 214:
								case 215:
								case 216:
									goto IL_11c3;
								case 217:
									goto IL_1226;
								case 218:
									goto IL_1253;
								case 219:
									goto IL_1260;
								case 220:
								case 221:
									goto IL_1272;
								case 222:
									goto IL_1299;
								case 224:
								case 226:
									goto IL_139a;
								case 228:
								case 229:
									goto IL_13e8;
								case 231:
								case 232:
									goto IL_1436;
								case 234:
								case 235:
									goto IL_1484;
								case 237:
								case 238:
									goto IL_14d2;
								case 240:
								case 241:
									goto IL_151e;
								case 243:
								case 244:
									goto IL_1567;
								case 223:
								case 227:
								case 230:
								case 233:
								case 236:
								case 239:
								case 242:
								case 245:
								case 246:
									goto IL_15ae;
								case 247:
									goto IL_15b9;
								case 248:
									goto IL_15cb;
								case 249:
									goto IL_15eb;
								case 250:
									goto IL_15fd;
								case 251:
									goto IL_160c;
								case 252:
									goto IL_1638;
								case 253:
									goto IL_164e;
								case 254:
									goto IL_165c;
								case 255:
									goto IL_1679;
								case 256:
									goto IL_168d;
								case 257:
								case 258:
									goto IL_16aa;
								case 259:
									goto IL_16bc;
								case 260:
									goto IL_16cf;
								case 261:
									goto IL_16f0;
								case 262:
									goto IL_16ff;
								case 263:
									goto IL_1724;
								case 265:
									goto IL_1746;
								case 266:
									goto IL_174d;
								case 267:
									goto IL_176e;
								case 268:
									goto IL_17a7;
								case 271:
									goto IL_17c6;
								case 272:
									goto IL_17cd;
								case 274:
								case 275:
									goto IL_17d7;
								case 276:
									goto IL_17ea;
								case 273:
								case 277:
								case 278:
									goto IL_17fc;
								case 279:
									goto IL_1818;
								case 280:
									goto IL_182a;
								case 281:
									goto IL_1852;
								case 282:
									goto IL_1897;
								case 283:
									goto IL_1906;
								case 284:
									goto IL_1915;
								case 285:
									goto IL_1945;
								case 286:
									goto IL_195b;
								case 288:
								case 289:
									goto IL_1965;
								case 290:
									goto IL_1972;
								case 291:
									goto IL_1984;
								case 293:
								case 294:
									goto IL_19b1;
								case 295:
									goto IL_19bf;
								case 296:
									goto IL_19dc;
								case 297:
									goto IL_19f0;
								case 298:
									goto IL_1a02;
								case 287:
								case 292:
								case 299:
								case 300:
								case 301:
									goto IL_1a2d;
								case 302:
									goto IL_1a3f;
								case 303:
									goto IL_1a55;
								case 304:
									goto IL_1a7c;
								case 305:
									goto IL_1a8b;
								case 306:
									goto IL_1ad5;
								case 308:
									goto IL_1b0e;
								case 309:
									goto IL_1b15;
								case 310:
									goto IL_1b36;
								case 311:
									goto IL_1b6f;
								case 314:
									goto IL_1b8b;
								case 315:
									goto IL_1b92;
								case 264:
								case 269:
								case 270:
								case 307:
								case 312:
								case 313:
								case 316:
								case 317:
								case 318:
									goto IL_1ba5;
								case 319:
									goto IL_1bba;
								case 321:
									goto IL_1bf1;
								case 322:
									goto end_IL_0000_2;
								case 325:
									num = 325;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 320:
								case 323:
								case 324:
								case 326:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_174d:
						num = 266;
						num6 = (Math.Log10(FVD) - Math.Log10(packingType.Ffm * FMAXL)) / num5;
						goto IL_176e;
						IL_0010:
						num = 2;
						num7 = Math.Pow(1000.0 * VISL / RhoL, 0.25);
						goto IL_0032;
						IL_0032:
						num = 3;
						num8 = 14.0 / Sigma;
						goto IL_0042;
						IL_0042:
						num = 4;
						num8 = mdlSupport.Min(9.0, num8);
						goto IL_0055;
						IL_0055:
						num = 5;
						num8 = mdlSupport.Max(1.0, num8);
						goto IL_0068;
						IL_0068:
						num = 6;
						num9 = WLL / 3600.0;
						goto IL_0078;
						IL_0078:
						num = 7;
						if (num9 > 0.0)
						{
							goto IL_008b;
						}
						goto IL_01f7;
						IL_008b:
						num = 8;
						num10 = Math.Log(num9 * 3600.0);
						goto IL_00a1;
						IL_00a1:
						num = 9;
						if (num10 > -0.69315)
						{
							goto IL_00b2;
						}
						goto IL_00f7;
						IL_00b2:
						num = 10;
						num11 = Math.Exp(packingType.H1 * Math.Pow(num10, 2.0) + packingType.H2 * num10 + packingType.H3) / 100.0 * num7;
						goto IL_0150;
						IL_00f7:
						num = 12;
						goto IL_00fb;
						IL_00fb:
						num = 13;
						num11 = Math.Exp(packingType.H1 * 0.48045692250000005 + packingType.H2 * -0.69315 + packingType.H3) / 100.0 * num7 * Math.Exp(num10) / 0.5;
						goto IL_0150;
						IL_0150:
						num = 15;
						num12 = num9 / num11;
						goto IL_015b;
						IL_015b:
						num = 16;
						num13 = FVD / Math.Sqrt(RhoG) * FKORR / (1.0 - num11);
						goto IL_017a;
						IL_017a:
						num = 17;
						if (RhoG > 1.2)
						{
							goto IL_018b;
						}
						goto IL_01ac;
						IL_018b:
						num = 18;
						num14 = Math.Pow(1.2 / RhoG, 0.27);
						goto IL_01be;
						IL_01ac:
						num = 20;
						goto IL_01b0;
						IL_01b0:
						num = 21;
						num14 = 1.0;
						goto IL_01be;
						IL_01be:
						num = 23;
						num15 = Math.Pow((num12 * num14 + num13) / num13, 1.8) / Math.Pow(1.0 - num11, packingType.HoldupExponent);
						goto IL_0219;
						IL_01f7:
						num = 25;
						goto IL_01fb;
						IL_01fb:
						num = 26;
						num11 = 0.0;
						goto IL_020a;
						IL_020a:
						num = 27;
						num15 = 1.0;
						goto IL_0219;
						IL_0219:
						num = 29;
						num16 = WLL / Math.Pow(Sigma, 0.25) * Math.Pow(2.0 * packingType.A0, 0.5);
						goto IL_0251;
						IL_0251:
						num = 30;
						typeName = packingType.TypeName;
						goto IL_025e;
						IL_025e:
						num = 33;
						switch (typeName)
						{
						case "M2Y":
						case "M202.Y":
						case "M250.Y":
						case "M252.Y":
						case "M350.Y":
						case "M500.Y":
						case "M750.Y":
						case "M452.Y":
						case "M752.Y":
							break;
						default:
							goto IL_0386;
						}
						goto IL_0306;
						IL_0386:
						num = 44;
						if (Operators.CompareString(typeName, "M2X", TextCompare: false) == 0)
						{
							goto IL_039d;
						}
						goto IL_041d;
						IL_039d:
						num = 45;
						if (num16 > 350.0)
						{
							goto IL_03ae;
						}
						goto IL_0405;
						IL_03ae:
						num = 46;
						num17 = Math.Pow(10.0, 2.0 * Math.Log10(num16 / 350.0));
						goto IL_03dd;
						IL_03dd:
						num = 47;
						if (num17 > 10.0)
						{
							goto IL_03f1;
						}
						goto IL_0859;
						IL_03f1:
						num = 48;
						num17 = 10.0;
						goto IL_0859;
						IL_0405:
						num = 51;
						goto IL_0409;
						IL_0409:
						num = 52;
						num17 = 1.0;
						goto IL_0859;
						IL_041d:
						num = 55;
						if (Operators.CompareString(typeName, "M250.X", TextCompare: false) == 0)
						{
							goto IL_0434;
						}
						goto IL_04b4;
						IL_0434:
						num = 56;
						if (num16 > 400.0)
						{
							goto IL_0445;
						}
						goto IL_049c;
						IL_0445:
						num = 57;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 400.0));
						goto IL_0474;
						IL_0474:
						num = 58;
						if (num17 > 10.0)
						{
							goto IL_0488;
						}
						goto IL_0859;
						IL_0488:
						num = 59;
						num17 = 10.0;
						goto IL_0859;
						IL_049c:
						num = 62;
						goto IL_04a0;
						IL_04a0:
						num = 63;
						num17 = 1.0;
						goto IL_0859;
						IL_04b4:
						num = 66;
						if (Operators.CompareString(typeName, "M352.Y", TextCompare: false) == 0)
						{
							goto IL_04cb;
						}
						goto IL_054b;
						IL_04cb:
						num = 67;
						if (num16 > 380.0)
						{
							goto IL_04dc;
						}
						goto IL_0533;
						IL_04dc:
						num = 68;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 380.0));
						goto IL_050b;
						IL_050b:
						num = 69;
						if (num17 > 10.0)
						{
							goto IL_051f;
						}
						goto IL_0859;
						IL_051f:
						num = 70;
						num17 = 10.0;
						goto IL_0859;
						IL_0533:
						num = 73;
						goto IL_0537;
						IL_0537:
						num = 74;
						num17 = 1.0;
						goto IL_0859;
						IL_054b:
						num = 77;
						if (Operators.CompareString(typeName, "M602.Y", TextCompare: false) == 0)
						{
							goto IL_0562;
						}
						goto IL_05e2;
						IL_0562:
						num = 78;
						if (num16 > 320.0)
						{
							goto IL_0573;
						}
						goto IL_05ca;
						IL_0573:
						num = 79;
						num17 = Math.Pow(10.0, 2.2 * Math.Log10(num16 / 320.0));
						goto IL_05a2;
						IL_05a2:
						num = 80;
						if (num17 > 10.0)
						{
							goto IL_05b6;
						}
						goto IL_0859;
						IL_05b6:
						num = 81;
						num17 = 10.0;
						goto IL_0859;
						IL_05ca:
						num = 84;
						goto IL_05ce;
						IL_05ce:
						num = 85;
						num17 = 1.0;
						goto IL_0859;
						IL_05e2:
						num = 88;
						if (Operators.CompareString(typeName, "M752.Y", TextCompare: false) == 0)
						{
							goto IL_05f6;
						}
						goto IL_060a;
						IL_05f6:
						num = 89;
						num17 = 1.0;
						goto IL_0859;
						IL_060a:
						num = 91;
						if (Operators.CompareString(typeName, "MCC-2", TextCompare: false) == 0)
						{
							goto IL_0621;
						}
						goto IL_06a1;
						IL_0621:
						num = 92;
						if (num16 > 330.0)
						{
							goto IL_0632;
						}
						goto IL_0689;
						IL_0632:
						num = 93;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 330.0));
						goto IL_0661;
						IL_0661:
						num = 94;
						if (num17 > 10.0)
						{
							goto IL_0675;
						}
						goto IL_0859;
						IL_0675:
						num = 95;
						num17 = 10.0;
						goto IL_0859;
						IL_0689:
						num = 98;
						goto IL_068d;
						IL_068d:
						num = 99;
						num17 = 1.0;
						goto IL_0859;
						IL_06a1:
						num = 102;
						if (Operators.CompareString(typeName, "MCC-3", TextCompare: false) == 0)
						{
							goto IL_06b8;
						}
						goto IL_0738;
						IL_06b8:
						num = 103;
						if (num16 > 390.0)
						{
							goto IL_06c9;
						}
						goto IL_0720;
						IL_06c9:
						num = 104;
						num17 = Math.Pow(10.0, 2.5 * Math.Log10(num16 / 390.0));
						goto IL_06f8;
						IL_06f8:
						num = 105;
						if (num17 > 10.0)
						{
							goto IL_070c;
						}
						goto IL_0859;
						IL_070c:
						num = 106;
						num17 = 10.0;
						goto IL_0859;
						IL_0720:
						num = 109;
						goto IL_0724;
						IL_0724:
						num = 110;
						num17 = 1.0;
						goto IL_0859;
						IL_0738:
						num = 113;
						if (Operators.CompareString(typeName, "AYPlus DC", TextCompare: false) == 0)
						{
							goto IL_074f;
						}
						goto IL_07cf;
						IL_074f:
						num = 114;
						if (num16 > 150.0)
						{
							goto IL_0760;
						}
						goto IL_07b7;
						IL_0760:
						num = 115;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 150.0));
						goto IL_078f;
						IL_078f:
						num = 116;
						if (num17 > 10.0)
						{
							goto IL_07a3;
						}
						goto IL_0859;
						IL_07a3:
						num = 117;
						num17 = 10.0;
						goto IL_0859;
						IL_07b7:
						num = 120;
						goto IL_07bb;
						IL_07bb:
						num = 121;
						num17 = 1.0;
						goto IL_0859;
						IL_07cf:
						num = 125;
						if (num16 > 1000.0)
						{
							goto IL_07e0;
						}
						goto IL_07f1;
						IL_07e0:
						num = 126;
						num17 = 10.0;
						goto IL_0859;
						IL_07f1:
						num = 128;
						goto IL_07f8;
						IL_07f8:
						num = 129;
						if (num16 > 450.0)
						{
							goto IL_080c;
						}
						goto IL_0840;
						IL_080c:
						num = 130;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 450.0));
						goto IL_0859;
						IL_0840:
						num = 132;
						goto IL_0847;
						IL_0847:
						num = 133;
						num17 = 1.0;
						goto IL_0859;
						IL_0306:
						num = 34;
						if (num16 > 350.0)
						{
							goto IL_0317;
						}
						goto IL_036e;
						IL_0317:
						num = 35;
						num17 = Math.Pow(10.0, 2.88 * Math.Log10(num16 / 350.0));
						goto IL_0346;
						IL_0346:
						num = 36;
						if (num17 > 10.0)
						{
							goto IL_035a;
						}
						goto IL_0859;
						IL_035a:
						num = 37;
						num17 = 10.0;
						goto IL_0859;
						IL_036e:
						num = 40;
						goto IL_0372;
						IL_0372:
						num = 41;
						num17 = 1.0;
						goto IL_0859;
						IL_0859:
						num = 137;
						num18 = FMAXL * packingType.Ffm / Math.Sqrt(RhoG) * FKORR / (1.0 - num11);
						goto IL_0883;
						IL_0883:
						num = 138;
						num19 = Math.Pow((num12 * num14 + num18) / num18, 1.8) / Math.Pow(1.0 - num11, packingType.HoldupExponent);
						goto IL_08bd;
						IL_08bd:
						num = 139;
						if (Sigma > 27.0)
						{
							goto IL_08d4;
						}
						goto IL_11c3;
						IL_08d4:
						num = 140;
						typeName2 = packingType.TypeName;
						goto IL_08e4;
						IL_08e4:
						num = 143;
						if (Operators.CompareString(typeName2, "M125.X", TextCompare: false) == 0)
						{
							goto IL_08fb;
						}
						goto IL_096c;
						IL_08fb:
						num = 144;
						num19 *= 1.0 + (Sigma - 27.0) * 0.1 / 45.0;
						goto IL_0931;
						IL_0931:
						num = 145;
						num15 *= 1.0 + (Sigma - 27.0) * 0.1 / 45.0;
						goto IL_11c3;
						IL_096c:
						num = 147;
						if (Operators.CompareString(typeName2, "M170.X", TextCompare: false) == 0)
						{
							goto IL_0983;
						}
						goto IL_09f4;
						IL_0983:
						num = 148;
						num19 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_09b9;
						IL_09b9:
						num = 149;
						num15 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_11c3;
						IL_09f4:
						num = 151;
						if (Operators.CompareString(typeName2, "M2X", TextCompare: false) == 0)
						{
							goto IL_0a0b;
						}
						goto IL_0a7c;
						IL_0a0b:
						num = 152;
						num19 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_0a41;
						IL_0a41:
						num = 153;
						num15 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_11c3;
						IL_0a7c:
						num = 155;
						if (Operators.CompareString(typeName2, "M2Y", TextCompare: false) == 0)
						{
							goto IL_0a93;
						}
						goto IL_0b04;
						IL_0a93:
						num = 156;
						num19 *= 1.0 + (Sigma - 27.0) * 0.07 / 45.0;
						goto IL_0ac9;
						IL_0ac9:
						num = 157;
						num15 *= 1.0 + (Sigma - 27.0) * 0.07 / 45.0;
						goto IL_11c3;
						IL_0b04:
						num = 159;
						if (Operators.CompareString(typeName2, "M202.Y", TextCompare: false) == 0)
						{
							goto IL_0b1b;
						}
						goto IL_0b8c;
						IL_0b1b:
						num = 160;
						num19 *= 1.0 + (Sigma - 27.0) * 0.15 / 45.0;
						goto IL_0b51;
						IL_0b51:
						num = 161;
						num15 *= 1.0 + (Sigma - 27.0) * 0.15 / 45.0;
						goto IL_11c3;
						IL_0b8c:
						num = 163;
						if (Operators.CompareString(typeName2, "M250.X", TextCompare: false) == 0)
						{
							goto IL_0ba3;
						}
						goto IL_0bbe;
						IL_0ba3:
						num = 164;
						num19 = num19;
						goto IL_0bae;
						IL_0bae:
						num = 165;
						num15 = num15;
						goto IL_11c3;
						IL_0bbe:
						num = 167;
						if (Operators.CompareString(typeName2, "M250.Y", TextCompare: false) == 0)
						{
							goto IL_0bd5;
						}
						goto IL_0c46;
						IL_0bd5:
						num = 168;
						num19 *= 1.0 + (Sigma - 27.0) * 0.35 / 45.0;
						goto IL_0c0b;
						IL_0c0b:
						num = 169;
						num15 *= 1.0 + (Sigma - 27.0) * 0.35 / 45.0;
						goto IL_11c3;
						IL_0c46:
						num = 171;
						if (Operators.CompareString(typeName2, "M252.Y", TextCompare: false) == 0)
						{
							goto IL_0c5d;
						}
						goto IL_0cce;
						IL_0c5d:
						num = 172;
						num19 *= 1.0 + (Sigma - 27.0) * 0.12 / 45.0;
						goto IL_0c93;
						IL_0c93:
						num = 173;
						num15 *= 1.0 + (Sigma - 27.0) * 0.12 / 45.0;
						goto IL_11c3;
						IL_0cce:
						num = 175;
						if (Operators.CompareString(typeName2, "M350.X", TextCompare: false) == 0)
						{
							goto IL_0ce5;
						}
						goto IL_0d56;
						IL_0ce5:
						num = 176;
						num19 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_0d1b;
						IL_0d1b:
						num = 177;
						num15 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_11c3;
						IL_0d56:
						num = 179;
						if (Operators.CompareString(typeName2, "M350.Y", TextCompare: false) == 0)
						{
							goto IL_0d6d;
						}
						goto IL_0dde;
						IL_0d6d:
						num = 180;
						num19 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_0da3;
						IL_0da3:
						num = 181;
						num15 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_11c3;
						IL_0dde:
						num = 183;
						if (Operators.CompareString(typeName2, "M352.Y", TextCompare: false) == 0)
						{
							goto IL_0df5;
						}
						goto IL_0e10;
						IL_0df5:
						num = 184;
						num19 = num19;
						goto IL_0e00;
						IL_0e00:
						num = 185;
						num15 = num15;
						goto IL_11c3;
						IL_0e10:
						num = 187;
						if (Operators.CompareString(typeName2, "M452.Y", TextCompare: false) == 0)
						{
							goto IL_0e27;
						}
						goto IL_0e98;
						IL_0e27:
						num = 188;
						num19 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_0e5d;
						IL_0e5d:
						num = 189;
						num15 *= 1.0 + (Sigma - 27.0) * 0.25 / 45.0;
						goto IL_11c3;
						IL_0e98:
						num = 191;
						if (Operators.CompareString(typeName2, "M500.Y", TextCompare: false) == 0)
						{
							goto IL_0eaf;
						}
						goto IL_0f20;
						IL_0eaf:
						num = 192;
						num19 *= 1.0 + (Sigma - 27.0) * 0.07 / 45.0;
						goto IL_0ee5;
						IL_0ee5:
						num = 193;
						num15 *= 1.0 + (Sigma - 27.0) * 0.07 / 45.0;
						goto IL_11c3;
						IL_0f20:
						num = 195;
						if (Operators.CompareString(typeName2, "M602.Y", TextCompare: false) == 0)
						{
							goto IL_0f37;
						}
						goto IL_0fa8;
						IL_0f37:
						num = 196;
						num19 *= 1.0 + (Sigma - 27.0) * 0.45 / 45.0;
						goto IL_0f6d;
						IL_0f6d:
						num = 197;
						num15 *= 1.0 + (Sigma - 27.0) * 0.45 / 45.0;
						goto IL_11c3;
						IL_0fa8:
						num = 199;
						if (Operators.CompareString(typeName2, "M752.Y", TextCompare: false) == 0)
						{
							goto IL_0fbf;
						}
						goto IL_1030;
						IL_0fbf:
						num = 200;
						num19 *= 1.0 + (Sigma - 27.0) * 0.2 / 45.0;
						goto IL_0ff5;
						IL_0ff5:
						num = 201;
						num15 *= 1.0 + (Sigma - 27.0) * 0.2 / 45.0;
						goto IL_11c3;
						IL_1030:
						num = 203;
						if (Operators.CompareString(typeName2, "MCC-2", TextCompare: false) == 0)
						{
							goto IL_1047;
						}
						goto IL_10b8;
						IL_1047:
						num = 204;
						num19 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_107d;
						IL_107d:
						num = 205;
						num15 *= 1.0 + (Sigma - 27.0) * 0.05 / 45.0;
						goto IL_11c3;
						IL_10b8:
						num = 207;
						if (Operators.CompareString(typeName2, "MCC-3", TextCompare: false) == 0)
						{
							goto IL_10cf;
						}
						goto IL_1140;
						IL_10cf:
						num = 208;
						num19 *= 1.0 - (Sigma - 27.0) * 0.1 / 45.0;
						goto IL_1105;
						IL_1105:
						num = 209;
						num15 *= 1.0 - (Sigma - 27.0) * 0.1 / 45.0;
						goto IL_11c3;
						IL_1140:
						num = 211;
						if (Operators.CompareString(typeName2, "AYPlus DC", TextCompare: false) == 0)
						{
							goto IL_1157;
						}
						goto IL_11c3;
						IL_1157:
						num = 212;
						num19 *= 1.0 - (Sigma - 27.0) * 0.15 / 45.0;
						goto IL_118d;
						IL_118d:
						num = 213;
						num15 *= 1.0 - (Sigma - 27.0) * 0.15 / 45.0;
						goto IL_11c3;
						IL_11c3:
						num = 216;
						num20 = 0.261 * Math.Pow(RhoL * Math.Pow(Sigma * 0.001, 3.0) / (9.81 * Math.Pow(VISL * 0.001, 4.0)), 0.125);
						goto IL_1226;
						IL_1226:
						num = 217;
						num21 = num9 * RhoL / (2.0 * packingType.A0 * VISL * 0.001);
						goto IL_1253;
						IL_1253:
						num = 218;
						if (num21 <= num20)
						{
							goto IL_1260;
						}
						goto IL_1272;
						IL_1260:
						num = 219;
						num17 = 1.0;
						goto IL_1272;
						IL_1272:
						num = 221;
						if (packingType.IsRing || IPTYP == 19 || IPTYP == 68 || IPTYP == 76 || IPTYP == 77)
						{
							goto IL_1299;
						}
						goto IL_17c6;
						IL_176e:
						num = 267;
						y = num22 * Math.Pow(num6, 3.0) + num23 * Math.Pow(num6, 2.0) + num24 * num6 + num25;
						goto IL_17a7;
						IL_17a7:
						num = 268;
						outDpm = Math.Pow(10.0, y);
						goto IL_1ba5;
						IL_1ba5:
						num = 318;
						if (outDpm < 11.882)
						{
							goto IL_1bba;
						}
						goto IL_1bf1;
						IL_1bba:
						num = 319;
						outHl = num11 / Math.Pow(1.0 - outDpm / 12.0, 0.15);
						goto end_IL_0000_3;
						IL_17c6:
						num = 271;
						goto IL_17cd;
						IL_17cd:
						num = 272;
						num26 = IPTYP;
						goto IL_17d7;
						IL_17d7:
						num = 275;
						if (num26 == 49 || num26 == 61)
						{
							goto IL_17ea;
						}
						goto IL_17fc;
						IL_1bf1:
						num = 321;
						break;
						IL_17ea:
						num = 276;
						num17 = 1.0;
						goto IL_17fc;
						IL_17fc:
						num = 278;
						if (packingType.Aof > 0.0)
						{
							goto IL_1818;
						}
						goto IL_1b8b;
						IL_1818:
						num = 279;
						num27 = packingType.Ffm * FMAXL;
						goto IL_182a;
						IL_182a:
						num = 280;
						num28 = num27 * Math.Sqrt(RhoG) * packingType.Dh / VISG * 1000.0;
						goto IL_1852;
						IL_1852:
						num = 281;
						num29 = (packingType.Aof + packingType.Bof / num28) * Math.Pow(num27, 2.0) / packingType.Dh / 100.0 * packingType.DryDropFactor;
						goto IL_1897;
						IL_1897:
						num = 282;
						num30 = (packingType.Bof * (VISG / 1000.0) / (Math.Sqrt(RhoG) * Math.Pow(packingType.Dh, 2.0)) + 2.0 * packingType.Aof * num27 / packingType.Dh) * num27 / num29 / 100.0 * packingType.DryDropFactor;
						goto IL_1906;
						IL_1906:
						num = 283;
						num31 = Math.Log10(num29);
						goto IL_1915;
						IL_1915:
						num = 284;
						num25 = num31 - 2.5 * Math.Log10(EPS) + Math.Log10(num19) + Math.Log10(num17);
						goto IL_1945;
						IL_1945:
						num = 285;
						num5 = 0.0 - Math.Log10(packingType.Ffm);
						goto IL_195b;
						IL_195b:
						num = 286;
						num32 = IPTYP;
						goto IL_1965;
						IL_1965:
						num = 289;
						if (num32 == 24)
						{
							goto IL_1972;
						}
						goto IL_19b1;
						IL_1972:
						num = 290;
						num22 = 0.0;
						goto IL_1984;
						IL_1984:
						num = 291;
						num24 = (Math.Log10(12.0) - num25) / (0.0 - Math.Log10(packingType.Ffm)) * num5;
						goto IL_1a2d;
						IL_19b1:
						num = 294;
						num24 = num30 * num5;
						goto IL_19bf;
						IL_19bf:
						num = 295;
						num22 = Math.Log10(12.0) - num24 - num25;
						goto IL_19dc;
						IL_19dc:
						num = 296;
						if (num22 < 0.0)
						{
							goto IL_19f0;
						}
						goto IL_1a2d;
						IL_19f0:
						num = 297;
						num22 = 0.0;
						goto IL_1a02;
						IL_1a02:
						num = 298;
						num24 = (Math.Log10(12.0) - num25) / (0.0 - Math.Log10(packingType.Ffm)) * num5;
						goto IL_1a2d;
						IL_1a2d:
						num = 301;
						num23 = 0.0;
						goto IL_1a3f;
						IL_1a3f:
						num = 302;
						if (FVD < packingType.Ffm * FMAXL)
						{
							goto IL_1a55;
						}
						goto IL_1b0e;
						IL_1a55:
						num = 303;
						num33 = FVD * Math.Sqrt(RhoG) * packingType.Dh / VISG * 1000.0;
						goto IL_1a7c;
						IL_1a7c:
						num = 304;
						num6 = Math.Log10(FVD);
						goto IL_1a8b;
						IL_1a8b:
						num = 305;
						y = Math.Log10((packingType.Aof + packingType.Bof / num33) * Math.Pow(FVD, 2.0) / packingType.Dh / 100.0 * packingType.DryDropFactor);
						goto IL_1ad5;
						IL_1ad5:
						num = 306;
						outDpm = Math.Pow(10.0, y) / Math.Pow(EPS, 2.5) * num15 * num17;
						goto IL_1ba5;
						IL_1b0e:
						num = 308;
						goto IL_1b15;
						IL_1b15:
						num = 309;
						num6 = (Math.Log10(FVD) - Math.Log10(packingType.Ffm * FMAXL)) / num5;
						goto IL_1b36;
						IL_1b36:
						num = 310;
						y = num22 * Math.Pow(num6, 3.0) + num23 * Math.Pow(num6, 2.0) + num24 * num6 + num25;
						goto IL_1b6f;
						IL_1b6f:
						num = 311;
						outDpm = Math.Pow(10.0, y);
						goto IL_1ba5;
						IL_1b8b:
						num = 314;
						goto IL_1b92;
						IL_1b92:
						num = 315;
						outDpm = -999.0;
						goto IL_1ba5;
						IL_1299:
						num = 222;
						switch (IPTYP)
						{
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
						case 40:
						case 46:
							break;
						case 50:
						case 51:
						case 52:
						case 53:
						case 54:
							goto IL_13e8;
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
							goto IL_1436;
						case 62:
						case 63:
						case 64:
						case 65:
						case 66:
						case 70:
						case 71:
							goto IL_1484;
						case 19:
						case 68:
							goto IL_14d2;
						case 76:
							goto IL_151e;
						case 77:
							goto IL_1567;
						default:
							goto IL_15ae;
						}
						goto IL_139a;
						IL_1567:
						num = 244;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.001 * WLL);
						goto IL_15ae;
						IL_151e:
						num = 241;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.003 * WLL);
						goto IL_15ae;
						IL_14d2:
						num = 238;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.004 * WLL);
						goto IL_15ae;
						IL_1484:
						num = 235;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.0055 * WLL) * num8;
						goto IL_15ae;
						IL_1436:
						num = 232;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.0065 * WLL) * num8;
						goto IL_15ae;
						IL_13e8:
						num = 229;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.004 * WLL) * num8;
						goto IL_15ae;
						IL_139a:
						num = 226;
						num15 = Math.Pow(1.0 / (1.0 - num11), 1.5) * Math.Pow(10.0, 0.005 * WLL) * num8;
						goto IL_15ae;
						IL_15ae:
						num = 246;
						num19 = num15;
						goto IL_15b9;
						IL_15b9:
						num = 247;
						num27 = packingType.Ffm * FMAXL;
						goto IL_15cb;
						IL_15cb:
						num = 248;
						num29 = packingType.A * Math.Pow(num27, 2.0);
						goto IL_15eb;
						IL_15eb:
						num = 249;
						num30 = 2.0;
						goto IL_15fd;
						IL_15fd:
						num = 250;
						num31 = Math.Log10(num29);
						goto IL_160c;
						IL_160c:
						num = 251;
						num25 = num31 - 2.5 * Math.Log10(1.0) + Math.Log10(num19);
						goto IL_1638;
						IL_1638:
						num = 252;
						num5 = 0.0 - Math.Log10(packingType.Ffm);
						goto IL_164e;
						IL_164e:
						num = 253;
						num24 = num30 * num5;
						goto IL_165c;
						IL_165c:
						num = 254;
						num22 = Math.Log10(12.0) - num24 - num25;
						goto IL_1679;
						IL_1679:
						num = 255;
						if (IPTYP == 68 || IPTYP == 19)
						{
							goto IL_168d;
						}
						goto IL_16aa;
						IL_168d:
						num = 256;
						num22 = Math.Log10(3.0) - num24 - num25;
						goto IL_16aa;
						IL_16aa:
						num = 258;
						num23 = 0.0;
						goto IL_16bc;
						IL_16bc:
						num = 259;
						if (FVD < packingType.Ffm * FMAXL)
						{
							goto IL_16cf;
						}
						goto IL_1746;
						IL_16cf:
						num = 260;
						num33 = FVD * Math.Sqrt(RhoG) * num34 / VISG * 1000.0;
						goto IL_16f0;
						IL_16f0:
						num = 261;
						num6 = Math.Log10(FVD);
						goto IL_16ff;
						IL_16ff:
						num = 262;
						y = Math.Log10(packingType.A * Math.Pow(FVD, 2.0));
						goto IL_1724;
						IL_1724:
						num = 263;
						outDpm = Math.Pow(10.0, y) * num15;
						goto IL_1ba5;
						IL_1746:
						num = 265;
						goto IL_174d;
						end_IL_0000_2:
						break;
					}
					num = 322;
					outHl = 2.0 * num11;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 8541;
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

		public static short Packtxt2index(string pack_txt)
		{
			foreach (KeyValuePair<int, PackingType> packingType in packingTypes)
			{
				if (Operators.CompareString(packingType.Value.TypeName, pack_txt, TextCompare: false) == 0)
				{
					return checked((short)packingType.Key);
				}
			}
			return -1;
		}

		public static PackingType Packtxt2PackObject(string aPackText)
		{
			foreach (KeyValuePair<int, PackingType> packingType in packingTypes)
			{
				if (Operators.CompareString(packingType.Value.TypeName, aPackText, TextCompare: false) == 0)
				{
					return packingType.Value;
				}
			}
			return null;
		}

		public static short MatpackIndex(string mat_txt)
		{
			if (string.IsNullOrEmpty(mat_txt))
			{
				return -1;
			}
			short num = 0;
			checked
			{
				do
				{
					if ((Operators.CompareString(mat_pack[num], mat_txt, TextCompare: false) == 0) | (Operators.CompareString(mat_pack_aisi[num], mat_txt, TextCompare: false) == 0))
					{
						return num;
					}
					num = (short)unchecked(num + 1);
				}
				while (num <= 50);
				return -1;
			}
		}

		public static void init_material()
		{
			Mattyp[0] = "1.4000";
			rho[0] = 7.7;
			EModul[0] = 185000000000.0;
			Mattyp[1] = "1.4301";
			rho[1] = 7.9;
			EModul[1] = 185000000000.0;
			Mattyp[2] = "1.4404";
			rho[2] = 7.9;
			EModul[2] = 185000000000.0;
			Mattyp[3] = "1.4539";
			rho[3] = 8.0;
			EModul[3] = 185000000000.0;
			Mattyp[4] = "2.4602";
			rho[4] = 8.7;
			EModul[4] = 185000000000.0;
			Mattyp[5] = "3.0255";
			rho[5] = 2.7;
			EModul[5] = 72000000000.0;
			Mattyp[6] = "1.0330";
			rho[6] = 7.8;
			EModul[6] = 185000000000.0;
			Mattyp[7] = "NONE";
			rho[7] = 0.0;
			EModul[7] = 0.0;
			Mattyp[8] = "GRP";
			rho[8] = 1.9;
			EModul[8] = 5000000000.0;
			Mattyp[9] = "PFA";
			rho[9] = 2.15;
			EModul[9] = 680000000.0;
			Mattyp[10] = "PP";
			rho[10] = 0.9;
			EModul[10] = 1300000000.0;
			Mattyp[11] = "PVC";
			rho[11] = 1.35;
			EModul[11] = 2150000000.0;
			Mattyp[12] = "PVDF";
			rho[12] = 1.77;
			EModul[12] = 1860000000.0;
			Mattyp[13] = "Graphite";
			rho[13] = 2.25;
			EModul[13] = 0.0;
			Mattyp[14] = "1.4541";
			rho[14] = 7.9;
			EModul[14] = 185000000000.0;
			Mattyp[15] = "1.4571";
			rho[15] = 7.95;
			EModul[15] = 185000000000.0;
			Mattyp[16] = "Ceramic";
			rho[16] = 2.66;
			EModul[16] = 0.0;
			Mattyp[17] = "3.7025";
			rho[17] = 4.5;
			EModul[17] = 105000000000.0;
			Mattyp[18] = "1.4307";
			rho[18] = 7.9;
			EModul[18] = 187000000000.0;
			Mattyp[19] = "1.4435";
			rho[19] = 7.9;
			EModul[19] = 200000000000.0;
			Mattyp[20] = "1.4439";
			rho[20] = 7.9;
			EModul[20] = 190000000000.0;
			Mattyp[21] = "1.4462";
			rho[21] = 7.85;
			EModul[21] = 200000000000.0;
			Mattyp[22] = "2.4360";
			rho[22] = 8.8;
			EModul[22] = 173000000000.0;
			Mattyp[23] = "2.4819";
			rho[23] = 8.9;
			EModul[23] = 207000000000.0;
			Mattyp[24] = "2.4856";
			rho[24] = 8.44;
			EModul[23] = 209000000000.0;
			mat_pack[0] = "1.0330";
			mat_pack_aisi[0] = "Carbon Steel";
			rho_mat_pack[0] = 7.8;
			mat_pack[1] = "1.4000";
			mat_pack_aisi[1] = "410 S";
			rho_mat_pack[1] = 7.7;
			mat_pack[2] = "1.4016";
			mat_pack_aisi[2] = "430";
			rho_mat_pack[2] = 7.7;
			mat_pack[3] = "1.4301";
			mat_pack_aisi[3] = "304";
			rho_mat_pack[3] = 7.9;
			mat_pack[4] = "1.4306";
			mat_pack_aisi[4] = "304 L";
			rho_mat_pack[4] = 7.9;
			mat_pack[5] = "1.4404";
			mat_pack_aisi[5] = "316 L";
			rho_mat_pack[5] = 7.9;
			mat_pack[6] = "1.4435";
			mat_pack_aisi[6] = "1.4435";
			rho_mat_pack[6] = 7.9;
			mat_pack[7] = "1.4439";
			mat_pack_aisi[7] = "317 L";
			rho_mat_pack[7] = 7.9;
			mat_pack[8] = "1.4462";
			mat_pack_aisi[8] = "Duplex";
			rho_mat_pack[8] = 7.85;
			mat_pack[9] = "1.4512";
			mat_pack_aisi[9] = "409";
			rho_mat_pack[9] = 7.7;
			mat_pack[10] = "1.4529";
			mat_pack_aisi[10] = "1.4529";
			rho_mat_pack[10] = 8.0;
			mat_pack[11] = "1.4539";
			mat_pack_aisi[11] = "904 L";
			rho_mat_pack[11] = 8.0;
			mat_pack[12] = "1.4541";
			mat_pack_aisi[12] = "321";
			rho_mat_pack[12] = 7.9;
			mat_pack[13] = "1.4571";
			mat_pack_aisi[13] = "316 Ti";
			rho_mat_pack[13] = 7.9;
			mat_pack[14] = "2.0060";
			mat_pack_aisi[14] = "Copper";
			rho_mat_pack[14] = 8.9;
			mat_pack[15] = "2.0321";
			mat_pack_aisi[15] = "Brass";
			rho_mat_pack[15] = 8.4;
			mat_pack[16] = "2.4360";
			mat_pack_aisi[16] = "Monel";
			rho_mat_pack[16] = 8.8;
			mat_pack[17] = "2.4602";
			mat_pack_aisi[17] = "Alloy C22";
			rho_mat_pack[17] = 8.7;
			mat_pack[18] = "2.4610";
			mat_pack_aisi[18] = "Alloy C4";
			rho_mat_pack[18] = 8.9;
			mat_pack[19] = "2.4617";
			mat_pack_aisi[19] = "Alloy B2";
			rho_mat_pack[19] = 9.2;
			mat_pack[20] = "2.4819";
			mat_pack_aisi[20] = "Alloy C276";
			rho_mat_pack[20] = 8.9;
			mat_pack[21] = "3.0255";
			mat_pack_aisi[21] = "Aluminum";
			rho_mat_pack[21] = 2.7;
			mat_pack[22] = "3.7025";
			mat_pack_aisi[22] = "Titanium Gr. 1";
			rho_mat_pack[22] = 4.5;
			mat_pack[23] = "PP";
			mat_pack_aisi[23] = "PP";
			rho_mat_pack[23] = 0.9;
			mat_pack[24] = "PVDF";
			mat_pack_aisi[24] = "PVDF";
			rho_mat_pack[24] = 1.77;
			mat_pack[25] = "PFA";
			mat_pack_aisi[25] = "PFA";
			rho_mat_pack[25] = 2.15;
			mat_pack[26] = "PP/PAN";
			mat_pack_aisi[26] = "PP/PAN";
			mat_pack[27] = "Ceramic";
			mat_pack_aisi[27] = "Ceramic";
			mat_pack[28] = "Graphite";
			mat_pack_aisi[28] = "Graphite";
			mat_pack[29] = "1.0338";
			mat_pack_aisi[29] = "Carbon Steel";
			rho_mat_pack[29] = 7.8;
			mat_pack[30] = "1.4307";
			mat_pack_aisi[30] = "304L";
			rho_mat_pack[30] = 7.9;
			mat_pack[31] = "2.4856";
			mat_pack_aisi[31] = "Alloy 625";
			rho_mat_pack[31] = 8.44;
		}

		private static void SetPackingData(short aIndex, bool aActive, string aType, string aSimplyfiedType, string aSurfaceCode, string aHelpTopic, double aPhi, double aNTSM, short aIpGroup, double aA0, double aA, double aH1, double aH2, double aH3, double aWeightFactor, double aWeightVolume, double aHeight, double aCO_1, double aCO_2, double aC1_1, double aC1_2, short aThicknessCount, double[] aThickness, short aVdIndex, double aHoldupExponent, double aFfm, double aDh, double aDryDropFactor, double aAof, double aBof, double aMaxCapacity, double aMaxPressureDropSi)
		{
			PackingType value = new PackingType(aIndex, aActive, aType, aSimplyfiedType, aSurfaceCode, aHelpTopic, aPhi, aNTSM, aIpGroup, aA0, aA, aH1, aH2, aH3, aWeightFactor, aWeightVolume, aHeight, aCO_1, aCO_2, aC1_1, aC1_2, aThicknessCount, aThickness, aVdIndex, aHoldupExponent, aFfm, aDh, aDryDropFactor, aAof, aBof, aMaxCapacity, aMaxPressureDropSi);
			packingTypes.Add(aIndex, value);
		}

		public static void init_pack()
		{
			packingTypes = new Dictionary<int, PackingType>();
			bool aActive = false;
			double aAof = 0.13 / Math.Pow(Math.Cos(Math.PI / 6.0), 3.0);
			double aAof2 = 0.13 / Math.Pow(Math.Cos(Math.PI * 17.0 / 72.0), 3.0);
			double aAof3 = 0.13 / Math.Pow(Math.Cos(Math.PI / 4.0), 3.0);
			double aBof = 20.0 / Math.Pow(Math.Cos(Math.PI / 6.0), 3.0);
			double aBof2 = 20.0 / Math.Pow(Math.Cos(Math.PI * 17.0 / 72.0), 3.0);
			double aBof3 = 20.0 / Math.Pow(Math.Cos(Math.PI / 4.0), 3.0);
			SetPackingData(0, aActive: true, "M64.X", "Mellapak", "W", "Mellapak", 30.0, 0.45, 1, 32.0, 1.0, 0.03979, 0.12674, -0.23582, 28.5, 0.0, 0.225, 0.85, 2.7, 0.54, 0.675, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(1, aActive: true, "M64.Y", "Mellapak", "W", "Mellapak", 42.5, 0.6, 1, 32.0, 1.0, 0.03979, 0.12674, -0.235832, 28.5, 0.0, 0.212, 0.85, 2.7, 0.46, 0.62, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(2, aActive: true, "M125.X", "Mellapak", "W", "Mellapak", 30.0, 0.9, 1, 58.0, 1.0, 0.03932, 0.12963, 0.24671, 51.6, 0.0, 0.224, 0.85, 2.7, 0.506, 0.64, 4, new double[6] { 0.2, 0.3, 0.4, 0.6, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(3, aActive: true, "M125.Y", "Mellapak", "W", "Mellapak", 42.5, 1.2, 1, 58.0, 1.0, 0.03932, 0.12963, 0.24671, 51.6, 0.0, 0.211, 0.85, 2.7, 0.425, 0.58, 4, new double[6] { 0.2, 0.3, 0.4, 0.6, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(4, aActive: true, "M170.Y", "Mellapak", "W", "Mellapak", 42.5, 1.75, 1, 85.0, 1.0, 0.02463, 0.23937, 0.37008, 82.3, 0.0, 0.216, 0.85, 2.7, 0.404, 0.545, 5, new double[6] { 0.15, 0.2, 0.3, 0.4, 0.6, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(5, aActive: true, "M170.X", "Mellapak", "W", "Mellapak", 30.0, 1.2, 1, 85.0, 1.0, 0.02463, 0.23937, 0.37008, 82.3, 0.0, 0.228, 0.85, 2.7, 0.475, 0.614, 5, new double[6] { 0.15, 0.2, 0.3, 0.4, 0.6, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(6, aActive: true, "M2Y", "Mellapak", "W", "Mellapak", 42.5, 2.3, 1, 102.5, 1.0, 0.02716, 0.23687, 0.49938, 95.6, 0.0, 0.21, 0.85, 2.7, 0.395, 0.534, 6, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.4, 0.6 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(7, aActive: true, "M2X", "Mellapak", "W", "Mellapak", 30.0, 1.5, 1, 102.5, 1.0, 0.02716, 0.23687, 0.49938, 95.6, 0.0, 0.223, 0.85, 2.7, 0.46, 0.6, 6, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.4, 0.6 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(8, aActive: true, "M250.X", "Mellapak", "W", "Mellapak", 30.0, 2.0, 1, 125.0, 1.0, 0.02447, 0.27254, 0.59216, 113.9, 0.0, 0.223, 0.85, 2.7, 0.43, 0.58, 6, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.4, 0.6 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(9, aActive: true, "M250.Y", "Mellapak", "W", "Mellapak", 42.5, 2.5, 1, 125.0, 1.0, 0.02447, 0.27254, 0.59216, 113.9, 0.0, 0.21, 0.85, 2.7, 0.38, 0.51, 6, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.4, 0.6 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(10, aActive: true, "M350.X", "Mellapak", "W", "Mellapak", 30.0, 2.7, 1, 175.0, 1.0, 0.03283, 0.22552, 0.89907, 158.2, 0.0, 0.224, 0.85, 2.7, 0.4, 0.52, 4, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(11, aActive: true, "M350.Y", "Mellapak", "W", "Mellapak", 42.5, 3.5, 1, 175.0, 1.0, 0.03283, 0.22552, 0.89907, 158.2, 0.0, 0.21, 0.85, 2.7, 0.35, 0.475, 4, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(12, aActive: true, "M500.X", "Mellapak", "W", "Mellapak", 30.0, 3.0, 2, 250.0, 1.0, 0.03177, 0.22809, 1.18979, 221.5, 0.0, 0.222, 1.04, 2.7, 0.38, 0.47, 4, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(13, aActive: true, "M500.Y", "Mellapak", "W", "Mellapak", 42.5, 4.0, 2, 250.0, 1.0, 0.03177, 0.22809, 1.18979, 221.5, 0.0, 0.205, 0.95, 2.7, 0.33, 0.426, 4, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(14, aActive: true, "M750.Y", "Mellapak", "L", "Mellapak", 42.5, 5.0, 2, 375.0, 1.0, 0.03781, 0.22063, 1.37738, 322.8, 0.0, 0.208, 0.95, 2.7, 0.317, 0.385, 4, new double[6] { 0.1, 0.15, 0.2, 0.3, 0.0, 0.0 }, 1, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(15, aActive: true, "N125.Y", "Plastic Mellapak", "-", "Plastic Mellapak", 42.5, 1.2, 1, 62.5, 1.0, 0.03932, 0.12963, 0.24671, 75.0, 0.0, 0.317, 0.85, 2.7, 0.425, 0.58, 1, new double[6] { 1.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(16, aActive: true, "N250.X", "Plastic Mellapak", "-", "Plastic Mellapak", 30.0, 1.8, 1, 125.0, 1.0, 0.02447, 0.27254, 0.59216, 106.0, 0.0, 0.319, 0.85, 2.7, 0.43, 0.58, 1, new double[6] { 1.1, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(17, aActive: true, "N250.Y", "Plastic Mellapak", "-", "Plastic Mellapak", 42.5, 2.25, 1, 125.0, 1.0, 0.02447, 0.27254, 0.59216, 125.0, 0.0, 0.317, 0.85, 2.7, 0.38, 0.51, 1, new double[6] { 1.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(18, aActive: true, "MG64.X", "Mellagrid", "-", "Grids", 30.0, 0.5, 1, 32.0, 1.25, 0.03979, 0.12674, -0.23582, 32.0, 0.0, 0.225, 0.85, 2.7, 0.54, 0.675, 4, new double[6] { 1.0, 1.5, 2.0, 0.5, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(19, aActive: true, "NGRID3", "Nuttergrid", "-", "Grids", 0.0, 0.7, 1, 22.0, 0.04, 0.0, 0.59, 1.2178, 19.3, 0.0, 0.069, 0.54060000000000008, 0.0, 0.43452, 0.0, 2, new double[6] { 1.5, 2.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.4, -1.0, -1.0, 0.13, 20.0, 80.0, 3.0);
			SetPackingData(20, aActive: false, "BX64", "Gauze packing", "-", "Gauze Packing", 30.0, 5.0, 2, 250.0, -15.5, 0.01427, 0.32281, 1.43553, 28.48, 0.0, 0.17, 1.04, 2.82, 0.386, 0.54, 1, new double[6] { 0.16, 0.0, 0.0, 0.0, 0.0, 0.0 }, 1, 2.5, 0.45, 0.008, 1.0, 0.1826773837398461, 42.135805300577637, 80.0, 3.0);
			SetPackingData(21, aActive: true, "BX", "Gauze packing", "-", "Gauze Packing", 30.0, 5.0, 2, 250.0, -15.5, 0.01427, 0.32281, 1.43553, 28.29, 0.0, 0.17, 1.04, 2.82, 0.386, 0.54, 1, new double[6] { 0.16, 0.0, 0.0, 0.0, 0.0, 0.0 }, 1, 2.5, 0.45, 0.008, 1.0, 0.1826773837398461, 42.135805300577637, 80.0, 3.0);
			SetPackingData(22, aActive: true, "CY", "Gauze packing", "-", "Gauze Packing", 42.5, 8.0, 2, 350.0, 1.44, 0.01639, 0.3224, 1.66583, 39.24, 0.0, 0.16, 1.04, 2.7, 0.318, 0.39, 1, new double[6] { 0.16, 0.0, 0.0, 0.0, 0.0, 0.0 }, 0, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(23, aActive: false, "BXPFP", "Pl. gauze packing", "-", "Plastic Gauze Packing BX", 30.0, 4.5, 2, 225.0, 2.5, 0.01427, 0.32281, 1.43553, 0.0, 70.0, 0.165, 0.95, 2.7, 0.34, 0.43, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 1, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(24, aActive: false, "OF-C.36", "Optiflow", "-", "", 30.0, 2.5, 1, 100.0, -39.0, -0.01554, 0.38639, 0.81001, 100.0, 0.0, 0.198, 0.85, 2.7, 0.428, 0.555, 2, new double[6] { 0.1, 0.15, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.6, 0.02, 1.0, 0.25, 115.0, 80.0, 3.0);
			SetPackingData(25, aActive: false, "MD250.Y", "Melladur", "-", "", 42.5, 2.0, 1, 110.0, 1.05, 0.02447, 0.27254, 0.59216, 0.0, 440.0, 0.2, 0.85, 2.7, 0.42, 0.52, 1, new double[6] { 1.8, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(26, aActive: false, "MD350.Y", "Melladur", "-", "", 42.5, 2.5, 1, 175.0, 1.06, 0.032832, 0.22552, 0.89907, 0.0, 500.0, 0.2, 0.85, 2.7, 0.38, 0.48, 1, new double[6] { 1.5, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(27, aActive: false, "MD450.Y", "Melladur", "-", "", 42.5, 3.0, 2, 225.0, 1.59, 0.03177, 0.22809, 1.18979, 0.0, 520.0, 0.2, 0.85, 2.7, 0.325, 0.415, 1, new double[6] { 1.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(28, aActive: true, "MC350.Y", "Mellacarbon", "-", "MELLACARBON", 42.5, 4.2, 1, 175.0, 1.48, 0.01427, 0.32281, 1.43553, 0.0, 110.0, 0.2, 0.85, 2.7, 0.366, 0.482, 1, new double[6] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(29, aActive: true, "MG64.Y", "Mellagrid", "-", "Grids", 45.0, 0.5, 1, 32.0, 1.25, 0.03979, 0.12674, -0.23582, 32.0, 0.0, 0.13, 0.85, 2.7, 0.444, 0.609, 4, new double[6] { 1.0, 1.5, 2.0, 0.5, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof3, aBof3, 80.0, 3.0);
			SetPackingData(30, aActive: true, "MG40.Y", "Mellagrid", "-", "Grids", 45.0, 0.5, 1, 20.0, 1.25, 0.02654, 0.08454, -0.15729, 20.0, 0.0, 0.205, 0.85, 2.7, 0.459, 0.619, 4, new double[6] { 1.0, 1.5, 2.0, 0.5, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof3, aBof3, 80.0, 3.0);
			SetPackingData(31, aActive: false, "MD125.X", "Melladur", "-", "", 30.0, 0.5, 1, 80.0, 1.0, 0.03932, 0.12963, 0.24671, 0.0, 305.0, 0.2, 0.85, 2.7, 0.478, 0.619, 1, new double[6] { 2.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(32, aActive: false, "MD160.Y", "Melladur", "-", "", 42.5, 1.6, 1, 80.0, 1.47, 0.02463, 0.23937, 0.37008, 0.0, 375.0, 0.2, 0.85, 2.7, 0.43, 0.54, 1, new double[6] { 1.9, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof2, aBof2, 80.0, 3.0);
			SetPackingData(33, aActive: false, "MC500.Y", "Mellacarbon", "-", "", 42.5, 5.0, 1, 175.0, 1.0, 0.01427, 0.32281, 1.43553, 0.0, 150.0, 0.2, 0.85, 2.7, 0.366, 0.482, 1, new double[6] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, -1.0, -1.0, 0.0, 0.0, 80.0, 3.0);
			SetPackingData(34, aActive: true, "N125.X", "Plastic Mellapak", "-", "Plastic Mellapak", 30.0, 1.0, 1, 55.0, 1.0, 0.03932, 0.12963, 0.24671, 69.0, 0.0, 0.317, 0.85, 2.7, 0.506, 0.64, 1, new double[6] { 1.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(35, aActive: true, "NR0.7", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 226.0, 0.9129, 0.0, 0.59, 0.0623, 0.0, 177.0, 0.0, 1.051, 0.0, 0.368, 0.0, 1, new double[6] { 0.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(36, aActive: true, "NR1", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 168.0, 0.6809, 0.0, 0.59, -0.1985, 0.0, 179.0, 0.0, 0.941, 0.0, 0.382, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(37, aActive: true, "NR1.5", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 124.0, 0.5049, 0.0, 0.59, -0.4211, 0.0, 181.0, 0.0, 0.893, 0.0, 0.394, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(38, aActive: true, "NR2", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 96.0, 0.3929, 0.0, 0.59, -0.6083, 0.0, 144.0, 0.0, 0.841, 0.0, 0.405, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(39, aActive: true, "NR2.5", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 83.0, 0.3409, 0.0, 0.59, -0.7476, 0.0, 121.0, 0.0, 0.842, 0.0, 0.417, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(40, aActive: true, "NR3", "Nutter ring", "-", "Nutter Rings", 0.0, 0.0, 3, 66.0, 0.2729, 0.0, 0.59, -0.8573, 0.0, 133.0, 0.0, 0.8, 0.0, 0.426, 0.0, 1, new double[6] { 0.5, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(41, aActive: true, "M252.Y", "MellapakPlus", "W", "MellapakPlus", 42.5, 2.5, 1, 125.0, 1.0, 0.02447, 0.27254, 0.59216, 113.9, 0.0, 0.216, 1.4, 2.5, 0.47, 0.54, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 4, 2.5, 0.6, 0.016, -1.0, 0.2779, 50.0, 90.0, 5.5);
			SetPackingData(42, aActive: true, "M752.Y", "MellapakPlus", "W", "MellapakPlus", 50.0, 5.0, 2, 250.0, 1.0, 0.03177, 0.22809, 1.18979, 221.5, 0.0, 0.199, 1.4, 2.5, 0.38, 0.44, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 2, 2.5, 0.6, 0.008, 1.3, 0.35, 81.25, 90.0, 5.5);
			SetPackingData(43, aActive: true, "MC250.Y", "Mellacarbon", "-", "MELLACARBON", 45.0, 2.5, 1, 125.0, 1.57, 0.02447, 0.27254, 0.59216, 0.0, 58.0, 0.2, 0.85, 2.7, 0.398, 0.493, 1, new double[6] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof3, aBof3, 80.0, 3.0);
			SetPackingData(44, aActive: false, "MD125.Y", "Melladur", "-", "", 45.0, 1.0, 1, 62.5, 1.0, 0.02447, 0.27254, 0.59216, 0.0, 182.0, 0.212, 1.4, 2.5, 0.47, 0.54, 1, new double[6] { 1.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 80.0, 3.0);
			SetPackingData(45, aActive: true, "M452.Y", "MellapakPlus", "W", "MellapakPlus", 46.0, 3.7, 1, 175.0, 1.0, 0.03283, 0.22552, 0.89907, 158.2, 0.0, 0.213, 1.4, 2.5, 0.425, 0.503, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, 0.0114, 1.0, 0.345, 50.0, 90.0, 5.5);
			SetPackingData(46, aActive: false, "NR1.75", "Nutter ring", "-", "", 0.0, 0.0, 3, 108.0, 0.4409, 0.0, 0.59, -0.4878, 0.0, 155.0, 0.0, 0.859, 0.0, 0.404, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.45, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(47, aActive: true, "M202.Y", "MellapakPlus", "W", "MellapakPlus", 40.5, 2.0, 1, 93.0, 1.0, 0.0279, 0.27254, 0.7845, 83.3, 0.0, 0.218, 1.327, 2.475, 0.4821, 0.5727, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 4, 2.5, 0.6, 0.0216, -1.0, 0.155, 50.0, 90.0, 5.5);
			SetPackingData(48, aActive: true, "BXPlus", "GauzePlus packing", "-", "Gauze Packing", 30.0, 5.0, 2, 225.0, 1.0, 0.01427, 0.32281, 1.43553, 28.4, 0.0, 0.172, 1.04, 2.82, 0.39, 0.51, 1, new double[6] { 0.16, 0.0, 0.0, 0.0, 0.0, 0.0 }, 1, 2.5, 0.6, 0.008, 1.0, 0.11, 42.1, 80.0, 3.0);
			SetPackingData(49, aActive, "KSP12", "Katapak", "-", "Katapak", 50.0, 2.0, 2, 250.0, 1.0, 0.03177, 0.22809, 1.18979, 26.36, 0.0, 0.199, 0.8, 2.5, 0.375, 0.435, 1, new double[6] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.6, 0.008, 0.85, 0.35, 81.25, 80.0, 3.0);
			SetPackingData(50, aActive: true, "IR15", "I-Ring", "-", "I-Rings", 0.0, 0.0, 3, 146.0, 1.039, 0.0, 0.59, 0.292, 0.0, 336.0, 0.0, 1.25, 0.0, 0.37, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(51, aActive: true, "IR25", "I-Ring", "-", "I-Rings", 0.0, 0.0, 3, 113.0, 0.796, 0.0, 0.59, 0.068, 0.0, 252.0, 0.0, 1.1, 0.0, 0.39, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(52, aActive: true, "IR40", "I-Ring", "-", "I-Rings", 0.0, 0.0, 3, 75.4, 0.519, 0.0, 0.59, -0.27, 0.0, 180.0, 0.0, 0.89, 0.0, 0.395, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(53, aActive: true, "IR50", "I-Ring", "-", "I-Rings", 0.0, 0.0, 3, 50.0, 0.331, 0.0, 0.59, -0.659, 0.0, 163.0, 0.0, 0.89, 0.0, 0.42, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(54, aActive: true, "IR70", "I-Ring", "-", "I-Rings", 0.0, 0.0, 3, 30.0, 0.183, 0.0, 0.59, -0.976, 0.0, 116.0, 0.0, 0.89, 0.0, 0.46, 0.0, 1, new double[6] { 0.5, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(55, aActive: true, "PR5/8", "P-Ring", "-", "P-Rings", 0.0, 0.0, 3, 311.0, 2.026, 0.0, 0.59, Math.Log(1.4198), 0.0, 560.0, 0.0, 0.76, 0.0, 0.28, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.6, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(56, aActive: true, "PR1", "P-Ring", "-", "P-Rings", 0.0, 0.0, 3, 196.0, 1.198, 0.0, 0.59, Math.Log(0.9483), 0.0, 320.0, 0.0, 0.76, 0.0, 0.31, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.6, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(57, aActive: true, "PR1.5", "P-Ring", "-", "P-Rings", 0.0, 0.0, 3, 136.0, 0.7655, 0.0, 0.59, Math.Log(0.7023), 0.0, 208.0, 0.0, 0.76, 0.0, 0.33, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.6, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(58, aActive: true, "PR2", "P-Ring", "-", "P-Rings", 0.0, 0.0, 3, 105.0, 0.5422, 0.0, 0.59, Math.Log(0.5752), 0.0, 213.0, 0.0, 0.76, 0.0, 0.37, 0.0, 1, new double[6] { 0.5, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.6, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(59, aActive: true, "PR3.5", "P-Ring", "-", "P-Rings", 0.0, 0.0, 3, 66.0, 0.26121, 0.0, 0.59, Math.Log(0.4153), 0.0, 158.0, 0.0, 0.76, 0.0, 0.4, 0.0, 1, new double[6] { 0.7, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.6, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(60, aActive: true, "M352.Y", "MellapakPlus", "-", "MellapakPlus", 42.5, 3.2, 1, 149.0, 1.0, 0.03283, 0.22552, 0.89907, 132.7, 0.0, 0.213, 1.3, 1.65, 0.435, 0.475, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 4, 2.5, 0.6, 0.0133, 1.0, 0.31, 50.0, 90.0, 5.5);
			SetPackingData(61, aActive, "KSP11", "Katapak", "-", "Katapak", 50.0, 2.0, 2, 250.0, 1.0, 0.03177, 0.22809, 1.18979, 19.68, 0.0, 0.199, 1.276, 4.237, 0.404, 0.482, 1, new double[6] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.45, 0.008, 0.9, 0.23, 81.25, 80.0, 3.0);
			SetPackingData(62, aActive: true, "CR1.5", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 188.0, 0.4392, 0.0, 0.59, Math.Log(0.9155), 0.0, 230.0, 0.0, 1.2, 0.0, 0.42, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(63, aActive: true, "CR2", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 144.0, 0.3424, 0.0, 0.59, Math.Log(0.7351), 0.0, 177.0, 0.0, 1.13, 0.0, 0.43, 0.0, 1, new double[6] { 0.3, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(64, aActive: true, "CR2.5", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 123.0, 0.2962, 0.0, 0.59, Math.Log(0.649), 0.0, 196.0, 0.0, 1.07, 0.0, 0.44, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(65, aActive: true, "CR3", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 103.0, 0.2522, 0.0, 0.59, Math.Log(0.567), 0.0, 158.0, 0.0, 0.95, 0.0, 0.442, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(66, aActive: true, "CR4", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 74.0, 0.1884, 0.0, 0.59, Math.Log(0.4481), 0.0, 118.0, 0.0, 0.85, 0.0, 0.445, 0.0, 1, new double[6] { 0.4, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(67, aActive: true, "MG90.X", "Mellagrid", "-", "Grids", 30.0, 0.5, 1, 45.0, 1.25, 0.03933, 0.12962, 0.04311, 44.0, 0.0, 0.142, 0.85, 2.7, 0.525, 0.66, 4, new double[6] { 1.0, 1.5, 2.0, 0.5, 0.0, 0.0 }, 4, 2.5, 0.45, -1.0, -1.0, aAof, aBof, 80.0, 3.0);
			SetPackingData(68, aActive: true, "NGRID4", "Nuttergrid", "-", "Grids", 0.0, 0.6, 1, 18.8, 0.04, 0.0, 0.59, 0.988, 16.3, 0.0, 0.073, 0.4794, 0.0, 0.43044, 0.0, 2, new double[6] { 1.5, 2.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.7, 0.01, -1.0, 0.0, 0.0, 80.0, 3.0);
			SetPackingData(69, aActive: true, "N252.Y", "Plastic Mellapak", "-", "Plastic Mellapak", 41.0, 2.0, 1, 100.0, 1.0, 0.02447, 0.27254, 0.59216, 97.2, 0.0, 0.3, 0.85, 2.7, 0.41580999999999996, 0.56085999999999991, 3, new double[6] { 0.8, 0.6, 1.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.45, 0.016, 1.0, 0.2, 30.79, 80.0, 3.0);
			SetPackingData(70, aActive: true, "CR1", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 250.0, 0.5756, 0.0, 0.59, Math.Log(1.1697), 0.0, 245.0, 0.0, 1.22, 0.0, 0.405, 0.0, 1, new double[6] { 0.25, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(71, aActive: true, "CR5", "C-Ring", "-", "C-Rings", 0.0, 0.0, 3, 49.0, 0.1334, 0.0, 0.59, Math.Log(0.3456), 0.0, 86.0, 0.0, 0.62, 0.0, 0.45, 0.0, 1, new double[6] { 0.45, 0.0, 0.0, 0.0, 0.0, 0.0 }, 5, 2.5, 0.65, 0.01, -1.0, 0.0, 0.0, 90.0, 5.5);
			SetPackingData(72, aActive: false, "R6M", "Rombopak", "-", "", 45.0, 3.3, 1, 125.0, 1.0, 0.0, 0.37, 0.6682, 146.0, 1.0, 0.26, 1.0402, 1.7746, 0.4038, 0.4542, 2, new double[6] { 0.15, 0.2, 0.0, 0.0, 0.0, 0.0 }, 2, 5.0, 0.6, 0.017, 1.0, 0.3696, 256.0, 80.0, 3.0);
			SetPackingData(73, aActive: false, "R9M", "Rombopak", "-", "", 45.0, 4.5, 1, 165.0, 1.0, 0.0, 0.37, 0.95, 207.0, 1.0, 0.26, 1.2647, 1.9907, 0.3702, 0.4214, 2, new double[6] { 0.12, 0.15, 0.0, 0.0, 0.0, 0.0 }, 1, 5.0, 0.6, 0.012, 1.0, 0.3, 441.0, 80.0, 3.0);
			SetPackingData(74, aActive: true, "M602.Y", "MellapakPlus", "-", "MellapakPlus", 48.0, 4.5, 2, 207.0, 1.0, 0.0322, 0.2269, 1.055, 176.0, 0.0, 0.204, 1.4, 2.5, 0.4025, 0.47, 3, new double[6] { 0.1, 0.15, 0.2, 0.0, 0.0, 0.0 }, 2, 2.5, 0.6, 0.0097, 1.0, 0.35, 65.0, 90.0, 5.5);
			SetPackingData(75, aActive: false, "RS4M", "Rombopak", "-", "Rombopak", 45.0, 2.2, 1, 85.0, 1.0, 0.0, 0.37, 0.3995, 100.0, 1.0, 0.272, 0.8636, 1.5554, 0.4382, 0.4873, 1, new double[6] { 0.2, 0.0, 0.0, 0.0, 0.0, 0.0 }, 2, 5.0, 0.6, 0.0235, 0.85, 0.3338, 256.0, 80.0, 3.0);
			SetPackingData(76, aActive: true, "FGRID2", "F-Grid", "-", "Grids", 0.0, 0.7, 1, 21.0, 0.038, 0.0, 0.59, 1.17, 20.8, 0.0, 0.06985, 0.38, 0.0, 0.466, 0.0, 2, new double[6] { 1.5, 2.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.8, 0.01, -1.0, 0.0, 0.0, 80.0, 3.0);
			SetPackingData(77, aActive: true, "FGRID3", "F-Grid", "-", "Grids", 0.0, 0.7, 1, 21.0, 0.088, 0.0, 0.59, 1.17, 20.8, 0.0, 0.06985, 0.481, 0.0, 0.437, 0.0, 2, new double[6] { 1.5, 2.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.85, 0.01, -1.0, 0.0, 0.0, 80.0, 3.0);
			SetPackingData(78, aActive, "MCC-2", "Mellapak CC", "-", "Mellapak", 30.0, 1.2, 1, 102.5, 1.0, 0.02716, 0.23687, 0.49938, 91.2, 0.0, 0.227, 0.85, 2.7, 0.475, 0.614, 1, new double[6] { 0.1, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.5, 0.0195, 1.0, 0.166, 66.0, 80.0, 3.0);
			SetPackingData(79, aActive, "MCC-3", "Mellapak CC", "-", "Mellapak", 20.0, 1.5, 1, 128.0, 1.0, 0.142, -0.671, 2.293, 113.9, 0.0, 0.232, 1.043, 0.0, 0.451, 0.0, 1, new double[6] { 0.1, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.5, 0.016, 1.0, 0.148, 46.0, 80.0, 3.0);
			SetPackingData(80, aActive, "AYPlus DC", "GauzePlus packing", "-", "GauzePlus", 45.0, 2.5, 1, 125.0, 1.0, -0.041, 0.578, 0.786, 0.0, 100.0, 0.216, 1.5, 0.0, 0.475, 0.0, 1, new double[6] { 0.16, 0.0, 0.0, 0.0, 0.0, 0.0 }, 4, 2.5, 0.6, 0.016, 1.0, 0.253, 190.2, 80.0, 3.0);
		}

		public static double ElementHeight(short aTypeId, string aMaterial)
		{
			PackingType packingType = packingTypes[aTypeId];
			switch (packingType.TypeName)
			{
			case "N125.X":
				if (Operators.CompareString(aMaterial, "PVDF", TextCompare: false) == 0)
				{
					return 0.315;
				}
				if (Operators.CompareString(aMaterial, "PFA", TextCompare: false) == 0)
				{
					return 0.312;
				}
				return packingType.Height;
			case "N125.Y":
				if (Operators.CompareString(aMaterial, "PVDF", TextCompare: false) == 0)
				{
					return 0.313;
				}
				if (Operators.CompareString(aMaterial, "PFA", TextCompare: false) == 0)
				{
					return 0.307;
				}
				return packingType.Height;
			case "N250.X":
				if (Operators.CompareString(aMaterial, "PVDF", TextCompare: false) == 0)
				{
					return 0.314;
				}
				return packingType.Height;
			case "N250.Y":
				if (Operators.CompareString(aMaterial, "PVDF", TextCompare: false) == 0)
				{
					return 0.313;
				}
				if (Operators.CompareString(aMaterial, "PFA", TextCompare: false) == 0)
				{
					return 0.31;
				}
				return packingType.Height;
			default:
				return packingType.Height;
			}
		}
	}
}
