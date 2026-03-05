using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	public sealed class mdlSulcolGlobals
	{
		public enum UnitType
		{
			US = 1,
			SI
		}

		public enum ExportType
		{
			WithoutResults,
			All
		}

		public enum PrintType
		{
			Custom,
			Intern
		}

		public enum Printorder
		{
			optPrintorderAscending,
			optPrintorderDescending
		}

		public enum DryDropUnit
		{
			optDryTrayDpUnitMmIn,
			optDryTrayDpUnitMmInHot
		}

		public enum TKeyFilterType
		{
			ALPHANUM_CHARTYPE = 1,
			ALPHANUM_CAPITAL_CHARTYPE,
			ALPHA_CHARTYPE,
			ALPHA_CAPITAL_CHARTYPE,
			NUM_CHARTYPE,
			DECIMAL_CHARTYPE,
			DATE_CHARTYPE,
			N_DECIMAL_CHARTYPE,
			ISBN_CHARTYPE
		}

		public enum eDowncomerSide
		{
			dcsSide = 1,
			dcsCenter = 2,
			dcsOffCenter = 3,
			dcsMAX = 3
		}

		public enum YesNo
		{
			No = 1,
			Yes
		}

		public const string HELP_TOPIC_DISABLE = "";

		public const string HELP_TOPIC_STREAMS_FEED = "Tray Feed Systems";

		public const string HELP_TOPIC_STREAMS_DRAWOFF = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR_DC = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR_SK = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR_SKT = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR_SGO = "Tray Drawoff Systems";

		public const string HELP_TOPIC_COLLECTOR_SGP = "Tray Drawoff Systems";

		public const string HELP_TOPIC_DISTRIBUTOR = "Tray Feed Systems";

		public const string HELP_TOPIC_DISTRIBUTOR_LTE = "Tray Feed Systems";

		public const string HELP_TOPIC_DISTRIBUTOR_LTT = "Tray Feed Systems";

		public const string HELP_TOPIC_DISTRIBUTOR_LTH = "Tray Feed Systems";

		public const string HELP_TOPIC_DISTRIBUTOR_LTS = "Tray Feed Systems";

		public const string HELP_TOPIC_DISTRIBUTOR_LD = "Tray Feed Systems";

		public const string TRAY_BAFFLE_CHORDAL = "Baffle Tray";

		public const string TRAY_BAFFLE_DIDO = "DiDo Tray";

		public const string TRAY_BAFFLE_DUALFLOW = "Dualflow";

		public const string TRAY_BAFFLE_SHOWERDECK = "Showerdeck";

		public const string TRAY_MVG = "MVG";

		public const string TRAY_BDH = "BDH";

		public const string TRAY_BDP = "BDP";

		public const string TRAY_BUBCAP = "BUBCAP";

		public const string TRAY_LVG = "LVG";

		public const string TRAY_MMVG = "MMVG";

		public const string TRAY_RC1 = "RC-1";

		public const string TRAY_RC4 = "RC-4";

		public const string TRAY_RV1 = "RV-1";

		public const string TRAY_RV4 = "RV-4";

		public const string TRAY_SIEVE = "SIEVE";

		public const string TRAY_SNAPIN = "SNAP-IN";

		public const string TRAY_SVG = "SVG";

		public const string DC_STANDARD = "STANDARD";

		public const string DC_TRUNCATED = "TRUNCATED";

		public const string DC_MODARC = "MODARC";

		public const string DC_CUSTOM = "CUSTOM";

		public const string DC_NORMAL_CS = "CS NORMAL";

		public const string DC_HIFI_CS = "CS HIFI";

		public const string DC_CARTRIDGE = "CARTRIDGE";

		public const string WT_NORMAL = "Normal";

		public const string WT_SWEPT_BACK = "Swept Back";

		public const string WT_STEPPED = "Stepped";

		public const string SHELL_SLOTTYPE_NORMAL = "Side Slots";

		public const string SHELL_SLOTTYPE_SEALED = "Sealed";

		public const string PERFORATION_NONE = "none";

		public const string PERFORATION_SHOWER = "Shower";

		public const string DIRECTION_SMOOTH = "down";

		public const string DIRECTION_SHARP = "up";

		public const string OTHER_STR = "Other...";

		public const string SULCOL_CONTACT_URL = "http://www.sulzerchemtech.com/desktopdefault.aspx/tabid-3166/";

		public const string SULCOL_DOWNLOAD_URL = "http://www.sulzerchemtech.com/desktopdefault.aspx/tabid-147/";

		public const string SULCOL_HOME_URL = "http://www.sulzerchemtech.com";

		public const string FILE_EXTENSION = "sulcol";

		public static string VERSION_STRING = string.Empty;

		public const string TRAY_PANEL_A = "A";

		public const string TRAY_PANEL_B = "B";

		public const string TRAY_PANEL_C = "C";

		public const string TRAY_PANEL_D = "D";

		public const string DC_SIDE = "Side";

		public const string DC_CENTER = "Center";

		public const string DC_OFFCTR = "OffCenter";

		public const string DC_OFFCTRIN = "Inboard";

		public const string DC_OFFCTROUT = "Outboard";

		public const string ARRANGEMENT_ROW = "Row";

		public const string ARRANGEMENT_AREA = "Area";

		public const short MAX_TRAY_CARTRIDGE_INDEX = 38;

		public const double DISTANCE_TRAY_KONUS = 0.025;

		public const string SPOUT_DESIGN_MULTIBRIDGE = "Multi Bridge";

		public const string SPOUT_DESIGN_CENTERBRIDGE = "Center Bridge";

		public const string PROCESS_REQ_STANDARD = "Standard";

		public const string PROCESS_REQ_HIGHTURNDOWN = "High Turndown";

		public const string PROCESS_REQ_FOULING = "Fouling";

		public const string PVTYPE_NONE = "NONE";

		public const string PVTYPE_PUSHVALVE = "MPV";

		public const string PVTYPE_SPV = "SPV";

		public const string PVTYPE_MINI_PV = "MMPV";

		public const string DATEFORMAT = "dd.MM.yyyy";

		public const string TIMEFORMAT = "hh:mm:ss";

		public const string FORMAT_X0 = "#0";

		public const string FORMAT_XX0 = "##0";

		public const string FORMAT_XXX0 = "###0";

		public const string FORMAT_XXXX0 = "####0";

		public const string FORMAT_0_X = "0.#";

		public const string FORMAT_0_XXX = "0.###";

		public const string FORMAT_XX0_XX = "##0.##";

		public const string FORMAT_0_XX = "0.##";

		public const string FORMAT_0_XXXX = "0.####";

		public const string FORMAT_0_XXXXX = "0.#####";

		public const string FORMAT_XXXX0_XXX = "####0.###";

		public const string FORMAT_XXXXX0_XXX = "#####0.###";

		public const string FORMAT_X0_XXXXX = "#0.#####";

		public const string FORMAT_X0_XXXXXX = "#0.######";

		public const string FORMAT_X0_XXXXXXX = "#0.#######";

		public const string FORMAT_0_0 = "0.0";

		public const string FORMAT_X0_0 = "#0.0";

		public const string FORMAT_XX0_0 = "##0.0";

		public const string FORMAT_X0_0XX = "#0.0##";

		public const string FORMAT_X0_0XXX = "#0.0###";

		public const string FORMAT_XXXXXXXX0_0 = "########0.0";

		public const string FORMAT_XXXXXXXXX0_0 = "#########0.0";

		public const string FORMAT_0_00X = "0.00#";

		public const string FORMAT_X0_00 = "#0.00";

		public const string FORMAT_XX0_00 = "##0.00";

		public const string FORMAT_XXX0_00 = "###0.00";

		public const string FORMAT_X0_00XX = "#0.00##";

		public const string FORMAT_XXXXXXX0_00 = "#######0.00";

		public const string FORMAT_X0_000 = "#0.000";

		public const string FORMAT_0_0000 = "0.0000";

		public const string UNIT_PLACEHOLDER = "[%unit%]";

		public const int SHELL_TECH_ERRORS_BASENUMBER = 11000;

		public const int SHELL_TECH_WARNINGS_BASENUMBER = 12000;

		public const short FONTSIZE_TITLE = 10;

		public const short FONTSIZE_DATAROW = 9;

		public const short FONTSIZE_DATAROW_SMALL = 8;

		public const double SDM = 1E+17;

		public static CUnitTypeModel UnitTypeModel = new CUnitTypeModel();

		public static CValueHandler ValueHandler = new CValueHandler();

		public static CPropertyCollection Properties = new CPropertyCollection();

		public static CProject gProject;

		public static ExportType gExportType;

		public static Dictionary<int, DistributorTypeData> distributorTypes;

		public static double[] vt_dichte = new double[8];

		public static double[] vt_dichte_us = new double[7];

		public static double[] ao = new double[5];

		public static double[] hmin_HK = new double[5];

		public static double[] h_AK = new double[5];

		public static double[] hmin_AK = new double[5];

		public static string[] vt_quality = new string[5];

		public static short vtnr;

		public static double[] kof1 = new double[2];

		public static double[] kof2 = new double[2];

		public static double[,] d_Lam = new double[5, 10];

		public static double[,] b_Lam = new double[5, 10];

		public static double[,] h_Lam = new double[5, 10];

		public static double[,] hg_Lam = new double[5, 10];

		public static double[] s_Mat_Lam = new double[10];

		public static double[,] dw_Lam = new double[5, 10];

		public static string[] smtype = new string[10];

		public static short[] smtypehelp = new short[10];

		public static double[,] Kor_n_Lam = new double[5, 10];

		public static double[,] Al_Lam = new double[5, 10];

		public static double[] smmaxdiam = new double[10];

		public static double[] smmindiam = new double[10];

		public static double[,] rt_hg_S = new double[12, 4];

		public static double[,] rt_b_S = new double[12, 4];

		public static double[,] rt_ht_T = new double[2, 11];

		public static double[,] rt_J_S = new double[12, 8];

		public static double[] rt_J_Si = new double[12];

		public static double[] rt_J_Ti = new double[2];

		public static double[,] rt_J_T = new double[2, 11];

		public static string[] typert = new string[12];

		public static double[] a_Rost = new double[12];

		public static double[,] rt_m_T = new double[2, 11];

		public static double[,] rt_s_T = new double[2, 11];

		public static double[,] rt_b_T = new double[2, 11];

		public static double[] rtmaxdiam = new double[12];

		public static double[] rtmindiam = new double[12];

		public static string[] sk_type = new string[3];

		public static string[] liqdroff_type = new string[3];

		public static string[] gasdroff_type = new string[3];

		public static double[] d_st_range = new double[29];

		public static double[] st_typ = new double[29];

		public static string[] vsdesign = new string[5];

		public static string[] gasfeed_type = new string[5];

		public static string[] liqfeed_type = new string[4];

		public static string[] flash_type = new string[6];

		public static string[] note = new string[151];

		public static bool gIgnoreEvents;

		internal static IErrorHandlerStrategy NewErrorhandlerByUseDotNetErrorproviderStrategy(ErrorProvider aErrorProvider, ErrorProvider aWarningProvider)
		{
			CUseDotNetErrorProviderStrategy cUseDotNetErrorProviderStrategy = new CUseDotNetErrorProviderStrategy();
			cUseDotNetErrorProviderStrategy.Init(aErrorProvider, aWarningProvider);
			return cUseDotNetErrorProviderStrategy;
		}

		public static void ShowNoPrinterError()
		{
			Cursor.Current = Cursors.Default;
			Interaction.MsgBox("No printer found.\r\nPlease install at least one printer.", MsgBoxStyle.Information, "No printer found");
		}

		public static string ShowFileOpenDialog(string aTitle, string aFilter, int aFilterIndex, bool aCheckFileExists = true, bool aCheckPathExists = true)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = aTitle;
			openFileDialog.Filter = aFilter;
			openFileDialog.FilterIndex = aFilterIndex;
			openFileDialog.CheckFileExists = aCheckFileExists;
			openFileDialog.CheckPathExists = aCheckPathExists;
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return string.Empty;
			}
			return openFileDialog.FileName;
		}

		public static MsgBoxResult AskForContinueWithoutPrinter()
		{
			return Interaction.MsgBox("You have no printer installed.\r\nThis can cause problems during the excel export!\r\nDo you want to continue anyway?", MsgBoxStyle.YesNo, "No printer installed");
		}

		public static short GetPrintoutSectionNumber(CSection aSection)
		{
			checked
			{
				if (Operators.CompareString(Properties.get_Prop("Printorder").Value, Printorder.optPrintorderDescending.ToString(), TextCompare: false) == 0)
				{
					return (short)(gProject.SectionController.sections.Count - aSection.SectionNumber + 1);
				}
				return (short)aSection.SectionNumber;
			}
		}

		public static void Calculate(CSection aSection, bool aForce = false)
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
						if (!Properties.get_Prop("Calculate").IsChecked() && !aForce)
						{
							goto end_IL_0000;
						}
						goto IL_0025;
					case 282:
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
								case 4:
								case 5:
									goto IL_0025;
								case 7:
								case 9:
									goto IL_003e;
								case 11:
								case 12:
									goto IL_0049;
								case 6:
								case 10:
								case 13:
								case 14:
									goto end_IL_0000_3;
								case 16:
									num = 16;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",Sulcol_Globals.Calculate", Information.Err().Description);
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
									goto end_IL_0000_2;
								case 2:
								case 3:
								case 15:
								case 18:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_003e:
						num = 9;
						CalculatePackingSection(aSection);
						break;
						IL_0025:
						num = 5;
						switch (aSection.SectionType)
						{
						case CSection.eSectionType.stPacking:
							break;
						case CSection.eSectionType.stTRAY:
							goto IL_0049;
						default:
							goto end_IL_0000_3;
						}
						goto IL_003e;
						IL_0049:
						num = 12;
						CalculateTraySection(aSection);
						break;
						end_IL_0000_3:
						break;
					}
					num = 14;
					aSection.height.RaiseChanged(aSection.height.get_RawValue(UnitType.US));
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 282;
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

		private static void CalculateTraySection(CSection aSection)
		{
			//Discarded unreachable code: IL_00fe
			int try0000_dispatch = -1;
			int num = default(int);
			CTrayGeometry trayGeometryData = default(CTrayGeometry);
			int num2 = default(int);
			int num3 = default(int);
			PushValvesCalculator pushValvesCalculator = default(PushValvesCalculator);
			bool flag = default(bool);
			IEnumerator enumerator = default(IEnumerator);
			IEnumerator enumerator2 = default(IEnumerator);
			IEnumerator enumerator3 = default(IEnumerator);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						trayGeometryData = aSection.TrayGeometryData;
						goto IL_000a;
					case 915:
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
								case 4:
								case 5:
									goto IL_0015;
								case 6:
									goto IL_001a;
								case 7:
									goto IL_0028;
								case 8:
									goto IL_0036;
								case 11:
									goto IL_0112;
								case 12:
									goto IL_011e;
								case 13:
									goto IL_0129;
								case 19:
									goto IL_0198;
								case 20:
									goto IL_019c;
								case 21:
									goto IL_01b4;
								case 22:
									goto IL_01cc;
								case 23:
								case 27:
									goto IL_0237;
								case 28:
									goto IL_0254;
								case 29:
									goto IL_0263;
								case 9:
								case 10:
								case 14:
								case 18:
								case 30:
								case 31:
								case 32:
									goto IL_0273;
								case 33:
									goto end_IL_0000_2;
								case 35:
									num = 35;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",Sulcol_Globals.CalculateTraySection", Information.Err().Description);
									goto case 36;
								case 36:
									num = 36;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 3:
								case 34:
								case 37:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0273:
						num = 32;
						pushValvesCalculator = new PushValvesCalculator(trayGeometryData.FlowEnhancers, trayGeometryData, aSection.TrayCaseMaxUsefulCapacity);
						break;
						IL_000a:
						num = 2;
						if (trayGeometryData == null)
						{
							goto end_IL_0000_3;
						}
						goto IL_0015;
						IL_0015:
						num = 5;
						flag = true;
						goto IL_001a;
						IL_001a:
						num = 6;
						aSection.ShellTechResult(string.Empty);
						goto IL_0028;
						IL_0028:
						num = 7;
						if (trayGeometryData.IsShellCsDesign)
						{
							goto IL_0036;
						}
						goto IL_0112;
						IL_0036:
						num = 8;
						using (ShellCalculator shellCalculator = new ShellCalculator(aSection.BlueTrayCase))
						{
							trayGeometryData.TowerArea.SI = mdlMath.CircleArea(trayGeometryData.Diameter.SI / 2000.0);
							shellCalculator.InitializeShellTechDllAndXml();
							shellCalculator.SetInputsFromSectiondata(aRecalculateDiameter: false, aSection);
							flag = shellCalculator.CalculateTrayCase(aSection, aSection.BlueTrayCase);
							shellCalculator.CopyOutputGeometryToInput();
							try
							{
								enumerator = aSection.trayCases.GetEnumerator();
								while (enumerator.MoveNext())
								{
									CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
									cTrayCase.ResultElement.MinFlowPath.ConstraintValueMinUs = Limit.SMALLEST_DOUBLE_VALUE;
									flag = ((flag && shellCalculator.CalculateTrayCase(aSection, cTrayCase)) ? true : false);
									RefreshConstraintsTrayCase(cTrayCase);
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
						goto IL_0273;
						IL_0112:
						num = 11;
						if (trayGeometryData.IsBaffleTrayDesign)
						{
							goto IL_011e;
						}
						goto IL_0198;
						IL_011e:
						num = 12;
						CalculateBaffleTrayGeometry(aSection);
						goto IL_0129;
						IL_0129:
						num = 13;
						trayGeometryData.BaffleTray.RefreshConstraints(trayGeometryData);
						try
						{
							enumerator2 = aSection.trayCases.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								CTrayCase aTrayCase = (CTrayCase)enumerator2.Current;
								flag = ((flag && CalculateTrayCaseBaffleTray(aTrayCase, aSection)) ? true : false);
								RefreshConstraintsTrayCase(aTrayCase);
							}
						}
						finally
						{
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
						goto IL_0273;
						IL_0198:
						num = 19;
						goto IL_019c;
						IL_019c:
						num = 20;
						trayGeometryData.TraySpacing.ConstraintValueMinUs = 1.0;
						goto IL_01b4;
						IL_01b4:
						num = 21;
						trayGeometryData.TraySpacing.ConstraintValueMaxUs = 48.0;
						goto IL_01cc;
						IL_01cc:
						num = 22;
						trayGeometryData.TraySpacing.Max_Warning_Message = "";
						try
						{
							enumerator3 = aSection.trayCases.GetEnumerator();
							while (enumerator3.MoveNext())
							{
								CTrayCase aTrayCase2 = (CTrayCase)enumerator3.Current;
								flag = ((flag && CalculateTrayCase(aTrayCase2, aSection)) ? true : false);
								RefreshConstraintsTrayCase(aTrayCase2);
							}
						}
						finally
						{
							if (enumerator3 is IDisposable)
							{
								(enumerator3 as IDisposable).Dispose();
							}
						}
						goto IL_0237;
						IL_0237:
						num = 27;
						if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "MODARC", TextCompare: false) == 0)
						{
							goto IL_0254;
						}
						goto IL_0273;
						IL_0254:
						num = 28;
						trayGeometryData.ModarcData.Calculate();
						goto IL_0263;
						IL_0263:
						num = 29;
						trayGeometryData.ModarcData.CopyDependentDataToGeometry();
						goto IL_0273;
						end_IL_0000_2:
						break;
					}
					num = 33;
					pushValvesCalculator.DoCalculate();
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 915;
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

		private static bool CalculateTrayCaseBaffleTray(CTrayCase aTrayCase, CSection aSection)
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
			cTrayGeometry.SetValuesNaAccordingToType();
			if (!cTrayGeometry.IsBaffleTrayDesign)
			{
				throw new ApplicationException("Implementation Error: CalculateTrayCaseBaffleTray can only be used with baffle tray designs.");
			}
			checked
			{
				try
				{
					CTrayResultElement resultElement = aTrayCase.ResultElement;
					BaffleTray baffleTray = cTrayGeometry.BaffleTray;
					string rawValue = cTrayGeometry.TrayType.RawValue;
					CFluidElement fluidElement = aTrayCase.fluidElement;
					double num = fluidElement.FlowG.SI * (double)aTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
					double num2 = fluidElement.FlowL.SI * (double)aTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
					double num3 = num2 / 3600.0 / fluidElement.RhoL.SI;
					double num4 = num / 3600.0 / fluidElement.RhoG.SI;
					double sI = cTrayGeometry.TowerArea.SI;
					double num5 = aSection.fluidData.Systemfactor.get_RawValue(UnitType.US);
					if (num5 == 0.0)
					{
						num5 = 1.0;
					}
					double num6 = Math.Sqrt(fluidElement.RhoG.SI / (fluidElement.RhoL.SI - fluidElement.RhoG.SI));
					double num7 = baffleTray.OpenArea.SI;
					if (cTrayGeometry.IsShowerTray)
					{
						num7 = Math.Max(num7, 8.6);
					}
					double num8 = default(double);
					if (Operators.CompareString(rawValue, "Dualflow", TextCompare: false) == 0)
					{
						num8 = Math.Sqrt(Math.PI * 100.0 * Math.Pow(baffleTray.HoleDiameter.SI / 1000.0, 2.0) / num7 / 4.0 / 0.866);
					}
					double num9 = 0.0;
					double num10 = GetSmallerTotalWeirlengthForBaffleTrayMm(cTrayGeometry, baffleTray) / 1000.0;
					double num11 = mdlMath.CircleArea(baffleTray.HoleDiameter.SI / 2000.0) * (double)baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false);
					resultElement.ClearLiquidHeight.ValueIsNA = false;
					double num12 = default(double);
					switch (rawValue)
					{
					case "Dualflow":
						num12 = 1000.0 * Math.Pow(0.0001 * num2 / fluidElement.RhoL.SI / num11, 2.0);
						break;
					case "DiDo Tray":
						num12 = 1000.0 * (baffleTray.WeirHeight.SI / 1000.0 + 0.00283 * Math.Pow(num2 / fluidElement.RhoL.SI / num10, 2.0 / 3.0) / 1.29);
						break;
					case "Baffle Tray":
						if (cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) == 1)
						{
							num12 = 1000.0 * (baffleTray.WeirHeight.SI / 1000.0 + 0.00283 * Math.Pow(num2 / fluidElement.RhoL.SI / num10, 2.0 / 3.0));
						}
						else
						{
							resultElement.ClearLiquidHeight.ValueIsNA = true;
						}
						break;
					case "Showerdeck":
					{
						num9 = num2;
						num12 = 1000.0 * Math.Pow(0.0001 * num2 / fluidElement.RhoL.SI / num11, 2.0);
						if (double.IsInfinity(num12) || !(num12 > baffleTray.WeirHeight.SI))
						{
							break;
						}
						double num13 = (num12 - baffleTray.WeirHeight.SI) / 2.0;
						double num14 = 0.0;
						bool flag = false;
						num12 -= num13;
						while (!flag && num13 > 0.0001)
						{
							num13 /= 2.0;
							num14 = Math.Pow((num12 - baffleTray.WeirHeight.SI) / 1000.0 / 0.00283, 1.5) * fluidElement.RhoL.SI * num10;
							num9 = Math.Sqrt(num12 / 1000.0) * 10000.0 * fluidElement.RhoL.SI * num11;
							if (Math.Abs(num14 + num9 - num2) < 0.1)
							{
								flag = true;
							}
							else
							{
								num12 = ((!(num14 + num9 > num2)) ? (num12 + num13) : (num12 - num13));
							}
						}
						break;
					}
					}
					resultElement.ClearLiquidHeight.SI = num12;
					double num15 = cTrayGeometry.TraySpacing.SI / 1000.0;
					switch (rawValue)
					{
					case "Showerdeck":
					case "DiDo Tray":
						num15 -= resultElement.ClearLiquidHeight.SI / 1000.0;
						break;
					case "Baffle Tray":
						if (cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) == 1)
						{
							num15 -= resultElement.ClearLiquidHeight.SI / 1000.0;
						}
						break;
					}
					double num16 = -0.8452 + 0.622 * Math.Log(num7) - 0.07003 * Math.Pow(Math.Log(num7), 2.0);
					double num17 = 1.168 + 0.3354 * Math.Log(num15);
					double num18 = 1.0;
					if (Operators.CompareString(rawValue, "Dualflow", TextCompare: false) == 0)
					{
						double num19 = Math.Log(baffleTray.HoleDiameter.SI / 1000.0);
						num18 = Math.Exp(-1.0593 - 0.40156 * num19 - 0.036 * Math.Pow(num19, 2.0));
					}
					if (Operators.CompareString(rawValue, "DiDo Tray", TextCompare: false) == 0)
					{
						num18 = 0.825;
					}
					double num20 = 1.0;
					if (Operators.CompareString(rawValue, "Dualflow", TextCompare: false) == 0 || cTrayGeometry.IsShowerTray)
					{
						double num21 = Math.Log(num6);
						double num22 = Math.Log(num16 * num17 * num18);
						num20 = Math.Min(1.0, Math.Exp(1.2361 + 0.7534 * num21 + 1.9198 * num22 + 1.2679 * num21 * num22));
					}
					double num23 = 0.0;
					double x = Math.Min(16.0, baffleTray.HoleDiameter.SI / cTrayGeometry.Thickness.SI);
					double[][] array = new double[4][]
					{
						new double[4] { 0.28676, 0.028299, -0.00097889, 4.0641E-06 },
						new double[4] { -0.0039627, -0.0012114, 0.00012331, -3.459E-06 },
						new double[4] { -8.5487E-05, 8.8382E-05, -1.2086E-05, 4.1586E-07 },
						new double[4] { 2.7433E-06, -2.3225E-06, 3.1706E-07, -1.1181E-08 }
					};
					double[][] array2 = new double[4][]
					{
						new double[4] { 0.26515, 0.050512, -0.002635, 4.0518E-05 },
						new double[4] { -0.0031208, -0.00062028, -7.3322E-05, 5.9435E-06 },
						new double[4] { -4.2208E-05, -3.1462E-05, 1.1347E-05, -5.9076E-07 },
						new double[4] { 1.0899E-06, -4.531E-07, -2.0858E-07, 1.1204E-08 }
					};
					double[][] array3 = ((Operators.CompareString(baffleTray.InstallDirection.RawValue, "up", TextCompare: false) != 0) ? array : array2);
					short num24 = 0;
					do
					{
						short num25 = 0;
						do
						{
							num23 += array3[num25][num24] * Math.Pow(x, num24) * Math.Pow(num7, num25);
							num25 = (short)unchecked(num25 + 1);
						}
						while (num25 <= 3);
						num24 = (short)unchecked(num24 + 1);
					}
					while (num24 <= 3);
					double num26 = (4.6 + 240.16 * (num8 - baffleTray.HoleDiameter.SI / 1000.0)) / (0.5 + Math.Pow(Math.Pow(num / num2, 2.0) * fluidElement.RhoL.SI / fluidElement.RhoG.SI, 1.0 / 3.0));
					double num27 = 100.0 * num4 / baffleTray.OpenArea.SI / sI;
					double num28 = 100.0 / fluidElement.RhoL.SI / 3600.0 / baffleTray.OpenArea.SI / sI;
					if (cTrayGeometry.IsShowerTray)
					{
						num28 *= num9;
					}
					else
					{
						num28 *= num2;
					}
					double num29 = 0.3048 * num16 * num17 * num20 * num18 * sI + num3 * (-1.3287 + 0.2725 * Math.Log(num6));
					if (Operators.CompareString(rawValue, "Dualflow", TextCompare: false) == 0)
					{
						double num30 = ((!(num16 * num17 < 0.52)) ? (-0.9357 + 0.3355 * Math.Log(num6) + 0.03068 * Math.Pow(Math.Log(num6), 2.0)) : (-1.3287 + 0.2725 * Math.Log(num6)));
						double num31 = 0.3048 * num16 * num17 * num20 * num18 * sI + num3 * (-1.3287 + 0.2725 * Math.Log(num6));
						double num32 = 2.5036272000000004 * num20 * sI * (1.4 / num6 / (1.0 + 1.4 / num6)) * Math.Pow(fluidElement.Sigma.SI / 1000.0 / (fluidElement.RhoL.SI - fluidElement.RhoG.SI), 0.25) + num3 * num30;
						num29 = ((!(num7 < 29.0) || !(num31 < num32)) ? num32 : num31);
					}
					double num33 = Math.Pow(fluidElement.Sigma.SI / 1000.0 / (fluidElement.RhoL.SI - fluidElement.RhoG.SI), 0.2) * 1.4 / num6 / (1.0 + 1.4 / num6);
					double num34 = num3 / sI;
					double num35 = num4 / num3 * num6;
					double num36 = 1.354 * num33 * Math.Exp(-2.52 * Math.Pow((num34 - 0.01) / num33, 2.0));
					resultElement.Systemlimit.SI = 100.0 * num4 * num6 / num36 / sI;
					resultElement.Flood.SI = Math.Max(resultElement.Systemlimit.SI, 100.0 * num4 * num6 / num29) / num5;
					resultElement.FlowParameter.SI = num2 / num * Math.Sqrt(fluidElement.RhoG.SI / fluidElement.RhoL.SI);
					if (cTrayGeometry.IsShowerTray)
					{
						resultElement.FractionThroughHoles.ValueIsNA = false;
						resultElement.FractionThroughHoles.SI = num9 / num2;
					}
					else if (Operators.CompareString(rawValue, "Dualflow", TextCompare: false) == 0)
					{
						resultElement.FractionThroughHoles.ValueIsNA = false;
						resultElement.FractionThroughHoles.SI = 1.0;
					}
					else
					{
						resultElement.FractionThroughHoles.ValueIsNA = true;
					}
					switch (rawValue)
					{
					case "Dualflow":
						if (Math.Pow(num27, 2.0) * fluidElement.RhoG.SI / fluidElement.RhoL.SI < 0.065)
						{
							resultElement.PressureDrop.SI = 0.2734 * (num23 + num26) * Math.Pow(num27, 2.0) * fluidElement.RhoG.SI / fluidElement.RhoL.SI * 9.81 * fluidElement.RhoL.SI / 100.0;
						}
						else
						{
							resultElement.PressureDrop.SI = 0.017018034036068073 * (num23 + num26) * (10.764 * Math.Pow(num27, 2.0) * fluidElement.RhoG.SI / fluidElement.RhoL.SI + 0.35) * 9.81 * fluidElement.RhoL.SI / 100.0;
						}
						break;
					case "DiDo Tray":
					{
						double num37 = num2 / fluidElement.RhoL.SI / (cTrayGeometry.Diameter.SI / 1000.0);
						resultElement.PressureDrop.SI = (7.62 + 30.58 * num37 * Math.Pow(num27 * num6, 2.0)) * 9.81 * fluidElement.RhoL.SI / 100000.0;
						break;
					}
					case "Baffle Tray":
					{
						double num37 = ((cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) != 1) ? (num2 / fluidElement.RhoL.SI / Math.Pow(cTrayGeometry.Diameter.SI / 1219.0, 1.6) / 1.219 / Math.Pow(cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false), 0.35)) : (num2 / fluidElement.RhoL.SI / (cTrayGeometry.Diameter.SI / 1000.0)));
						resultElement.PressureDrop.SI = (7.62 + 30.58 * num37 * Math.Pow(num27 * num6, 2.0)) * 9.81 * fluidElement.RhoL.SI / 100000.0;
						break;
					}
					case "Showerdeck":
					{
						double num37 = (1.0 - 2.0 / 3.0 * resultElement.FractionThroughHoles.SI) * num2 / fluidElement.RhoL.SI / (cTrayGeometry.Diameter.SI / 1000.0);
						resultElement.PressureDrop.SI = (7.62 + 30.58 * num37 * Math.Pow(num27 * num6, 2.0)) * 9.81 * fluidElement.RhoL.SI / 100000.0;
						break;
					}
					}
					fluidElement = null;
					return true;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					bool result = false;
					ProjectData.ClearProjectError();
					return result;
				}
			}
		}

		private static double GetSmallerTotalWeirlengthForBaffleTrayMm(CTrayGeometry aGeometry, BaffleTray aBaffleTray)
		{
			double num = default(double);
			double val = default(double);
			switch (aGeometry.TrayType.RawValue)
			{
			case "DiDo Tray":
				num = Math.PI * aBaffleTray.BaffleWidthA.SI;
				val = Math.PI * (aGeometry.Diameter.SI - 2.0 * aBaffleTray.BaffleWidthB.SI);
				break;
			case "Baffle Tray":
			case "Showerdeck":
				switch (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
					num = mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleWidthA.SI);
					val = num;
					break;
				case 2:
					num = 2.0 * mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleWidthA.SI);
					val = 2.0 * mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, (aGeometry.Diameter.SI - aBaffleTray.BaffleWidthB.SI) / 2.0);
					break;
				case 4:
					num = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleWidthA.SI) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, (aGeometry.Diameter.SI - aBaffleTray.BaffleWidthB.SI) / 2.0));
					val = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI + aBaffleTray.BaffleWidthC.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI - aBaffleTray.BaffleWidthC.SI / 2.0));
					break;
				case 6:
					num = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleWidthA.SI) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI + aBaffleTray.BaffleWidthB.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI - aBaffleTray.BaffleWidthB.SI / 2.0));
					val = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, (aGeometry.Diameter.SI - aBaffleTray.BaffleWidthD.SI) / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetG.SI + aBaffleTray.BaffleWidthC.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetG.SI - aBaffleTray.BaffleWidthC.SI / 2.0));
					break;
				case 8:
					num = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleWidthA.SI) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI + aBaffleTray.BaffleWidthB.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetF.SI - aBaffleTray.BaffleWidthB.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, (aGeometry.Diameter.SI - aBaffleTray.BaffleWidthC.SI) / 2.0));
					val = 2.0 * (mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetG.SI + aBaffleTray.BaffleWidthD.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetG.SI - aBaffleTray.BaffleWidthD.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetH.SI + aBaffleTray.BaffleWidthE.SI / 2.0) + mdlMath.ChordLength(aGeometry.Diameter.SI / 2.0, aBaffleTray.BaffleOffsetH.SI - aBaffleTray.BaffleWidthE.SI / 2.0));
					break;
				}
				break;
			default:
				num = 0.0;
				val = 0.0;
				break;
			}
			return Math.Min(num, val);
		}

		private static bool CalculateBaffleTrayGeometry(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			bool flag = Operators.CompareString(trayGeometryData.TrayType.RawValue, "Baffle Tray", TextCompare: false) == 0;
			bool flag2 = Operators.CompareString(trayGeometryData.TrayType.RawValue, "DiDo Tray", TextCompare: false) == 0;
			bool flag3 = Operators.CompareString(trayGeometryData.TrayType.RawValue, "Dualflow", TextCompare: false) == 0;
			bool flag4 = Operators.CompareString(trayGeometryData.TrayType.RawValue, "Showerdeck", TextCompare: false) == 0;
			int num = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			double sI = trayGeometryData.Diameter.SI;
			double num2 = sI / 2000.0;
			try
			{
				trayGeometryData.TowerArea.SI = mdlMath.CircleArea(num2);
				BaffleTray baffleTray = trayGeometryData.BaffleTray;
				if (num == 1 && (flag || flag4))
				{
					baffleTray.OverlapArea.ValueIsNA = false;
					baffleTray.OverlapArea.SI = 2.0 * mdlMath.StripArea(num2, (sI - baffleTray.BaffleWidthA.SI) / 1000.0, num2);
				}
				else
				{
					baffleTray.OverlapArea.ValueIsNA = true;
				}
				if (flag || flag4)
				{
					switch (num)
					{
					case 1:
					{
						double num3 = trayGeometryData.TowerArea.SI - mdlMath.SegmentFromHeight(num2, baffleTray.BaffleWidthA.SI / 1000.0);
						baffleTray.OpenAreaEven.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						baffleTray.OpenAreaOdd.SI = baffleTray.OpenAreaEven.SI;
						baffleTray.BaffleWidthB.SI = 0.0;
						baffleTray.BaffleWidthC.SI = 0.0;
						baffleTray.BaffleWidthD.SI = 0.0;
						baffleTray.BaffleWidthE.SI = 0.0;
						baffleTray.BaffleOffsetF.SI = 0.0;
						baffleTray.BaffleOffsetG.SI = 0.0;
						baffleTray.BaffleOffsetH.SI = 0.0;
						break;
					}
					case 2:
					{
						double num3 = trayGeometryData.TowerArea.SI - 2.0 * mdlMath.SegmentFromHeight(num2, baffleTray.BaffleWidthA.SI / 1000.0);
						baffleTray.OpenAreaEven.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						num3 = 2.0 * mdlMath.SegmentFromHeight(num2, num2 - baffleTray.BaffleWidthB.SI / 2000.0);
						baffleTray.OpenAreaOdd.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						baffleTray.BaffleWidthC.SI = 0.0;
						baffleTray.BaffleWidthD.SI = 0.0;
						baffleTray.BaffleWidthE.SI = 0.0;
						baffleTray.BaffleOffsetF.SI = 0.0;
						baffleTray.BaffleOffsetG.SI = 0.0;
						baffleTray.BaffleOffsetH.SI = 0.0;
						break;
					}
					case 4:
					{
						double num3 = 2.0 * mdlMath.StripArea(num2, baffleTray.BaffleWidthA.SI / 1000.0, num2 - baffleTray.BaffleWidthB.SI / 2000.0);
						baffleTray.OpenAreaEven.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						num3 = trayGeometryData.TowerArea.SI - 2.0 * mdlMath.StripArea(num2, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthC.SI / 2.0) / 1000.0, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthC.SI / 2.0) / 1000.0);
						baffleTray.OpenAreaOdd.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						baffleTray.BaffleWidthD.SI = 0.0;
						baffleTray.BaffleWidthE.SI = 0.0;
						baffleTray.BaffleOffsetG.SI = 0.0;
						baffleTray.BaffleOffsetH.SI = 0.0;
						break;
					}
					case 6:
					{
						double num3 = mdlMath.StripArea(num2, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthB.SI / 2.0) / 1000.0, 2.0 * num2 - (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthB.SI / 2.0) / 1000.0) + 2.0 * mdlMath.StripArea(num2, baffleTray.BaffleWidthA.SI / 1000.0, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthB.SI / 2.0) / 1000.0);
						baffleTray.OpenAreaEven.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						num3 = 2.0 * (mdlMath.SegmentFromHeight(num2, (baffleTray.BaffleOffsetG.SI - baffleTray.BaffleWidthC.SI / 2.0) / 1000.0) + mdlMath.StripArea(num2, (baffleTray.BaffleOffsetG.SI + baffleTray.BaffleWidthC.SI / 2.0) / 1000.0, num2 - baffleTray.BaffleWidthD.SI / 2000.0));
						baffleTray.OpenAreaOdd.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						baffleTray.BaffleWidthE.SI = 0.0;
						baffleTray.BaffleOffsetH.SI = 0.0;
						break;
					}
					case 8:
					{
						double num3 = 2.0 * (mdlMath.StripArea(num2, baffleTray.BaffleWidthA.SI / 1000.0, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthB.SI / 2.0) / 1000.0) + mdlMath.StripArea(num2, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthB.SI / 2.0) / 1000.0, num2 - baffleTray.BaffleWidthC.SI / 2000.0));
						baffleTray.OpenAreaEven.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						num3 = mdlMath.StripArea(num2, (baffleTray.BaffleOffsetH.SI + baffleTray.BaffleWidthE.SI / 2.0) / 1000.0, 2.0 * num2 - (baffleTray.BaffleOffsetH.SI + baffleTray.BaffleWidthE.SI / 2.0) / 1000.0) + 2.0 * (mdlMath.SegmentFromHeight(num2, (baffleTray.BaffleOffsetG.SI - baffleTray.BaffleWidthD.SI / 2.0) / 1000.0) + mdlMath.StripArea(num2, (baffleTray.BaffleOffsetG.SI + baffleTray.BaffleWidthD.SI / 2.0) / 1000.0, (baffleTray.BaffleOffsetH.SI - baffleTray.BaffleWidthE.SI / 2.0) / 1000.0));
						baffleTray.OpenAreaOdd.SI = 100.0 * num3 / trayGeometryData.TowerArea.SI;
						break;
					}
					}
					baffleTray.OpenArea.SI = Math.Min(baffleTray.OpenAreaEven.SI, baffleTray.OpenAreaOdd.SI);
				}
				else if (flag2)
				{
					baffleTray.OpenAreaEven.SI = 100.0 * (1.0 - mdlMath.CircleArea(baffleTray.BaffleWidthA.SI / 2000.0) / trayGeometryData.TowerArea.SI);
					baffleTray.OpenAreaOdd.SI = 100.0 * mdlMath.CircleArea((trayGeometryData.Diameter.SI / 2.0 - baffleTray.BaffleWidthB.SI) / 1000.0) / trayGeometryData.TowerArea.SI;
					baffleTray.OpenArea.SI = Math.Min(baffleTray.OpenAreaEven.SI, baffleTray.OpenAreaOdd.SI);
				}
				else
				{
					baffleTray.OpenAreaEven.SI = 100.0 * ((double)baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false) * mdlMath.CircleArea(baffleTray.HoleDiameter.SI / 2000.0)) / trayGeometryData.TowerArea.SI;
					baffleTray.OpenAreaOdd.SI = baffleTray.OpenAreaEven.SI;
					baffleTray.OpenArea.SI = baffleTray.OpenAreaEven.SI;
				}
				if (flag3)
				{
					baffleTray.HolePercent.SI = baffleTray.OpenArea.SI;
					baffleTray.HoleDensity.SI = (double)baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false) / trayGeometryData.TowerArea.SI;
				}
				else if (flag4)
				{
					baffleTray.HolePercent.SI = 100.0 * ((double)baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false) * mdlMath.CircleArea(baffleTray.HoleDiameter.SI / 2000.0)) / baffleTray.OverlapArea.SI;
					baffleTray.HoleDensity.SI = (double)baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false) / baffleTray.OverlapArea.SI;
				}
				double num4 = (trayGeometryData.TraySpacing.SI - baffleTray.WeirHeight.SI) / 1000.0;
				if (flag || flag4)
				{
					switch (num)
					{
					case 1:
						baffleTray.CurtainAreaEven.SI = num4 * mdlMath.ChordLength(num2, baffleTray.BaffleWidthA.SI / 1000.0);
						baffleTray.CurtainAreaOdd.SI = baffleTray.CurtainAreaEven.SI;
						break;
					case 2:
						baffleTray.CurtainAreaEven.SI = num4 * 2.0 * mdlMath.ChordLength(num2, baffleTray.BaffleWidthA.SI / 1000.0);
						baffleTray.CurtainAreaOdd.SI = num4 * 2.0 * mdlMath.ChordLength(num2, num2 - baffleTray.BaffleWidthB.SI / 2000.0);
						break;
					case 4:
						baffleTray.CurtainAreaEven.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, baffleTray.BaffleWidthA.SI / 1000.0) + mdlMath.ChordLength(num2, num2 - baffleTray.BaffleWidthB.SI / 2000.0));
						baffleTray.CurtainAreaOdd.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthC.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthC.SI / 2.0) / 1000.0));
						break;
					case 6:
						baffleTray.CurtainAreaEven.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, baffleTray.BaffleWidthA.SI / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthB.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthB.SI / 2.0) / 1000.0));
						baffleTray.CurtainAreaOdd.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetG.SI - baffleTray.BaffleWidthC.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetG.SI + baffleTray.BaffleWidthC.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, num2 - baffleTray.BaffleWidthD.SI / 2000.0));
						break;
					case 8:
						baffleTray.CurtainAreaEven.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, baffleTray.BaffleWidthA.SI / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI - baffleTray.BaffleWidthB.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetF.SI + baffleTray.BaffleWidthB.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, num2 - baffleTray.BaffleWidthC.SI / 2000.0));
						baffleTray.CurtainAreaOdd.SI = num4 * 2.0 * (mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetG.SI - baffleTray.BaffleWidthD.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetG.SI + baffleTray.BaffleWidthD.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetH.SI - baffleTray.BaffleWidthE.SI / 2.0) / 1000.0) + mdlMath.ChordLength(num2, (baffleTray.BaffleOffsetH.SI + baffleTray.BaffleWidthE.SI / 2.0) / 1000.0));
						break;
					}
					baffleTray.CurtainArea.SI = Math.Min(baffleTray.CurtainAreaEven.SI, baffleTray.CurtainAreaOdd.SI);
				}
				else if (flag2)
				{
					baffleTray.CurtainAreaEven.SI = num4 * Math.PI * baffleTray.BaffleWidthA.SI / 1000.0;
					baffleTray.CurtainAreaOdd.SI = num4 * Math.PI * 2.0 * (num2 - baffleTray.BaffleWidthB.SI / 1000.0);
					baffleTray.CurtainArea.SI = Math.Min(baffleTray.CurtainAreaEven.SI, baffleTray.CurtainAreaOdd.SI);
				}
				baffleTray = null;
				return true;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				bool result = false;
				ProjectData.ClearProjectError();
				return result;
			}
		}

		private static void RefreshConstraintsTrayCase(CTrayCase aTrayCase)
		{
			CTrayResultElement resultElement = aTrayCase.ResultElement;
			resultElement.DryDropHotLiquid.ConstraintValueMinUs = 18.728399999999997 / mdlCoreCorrelations.Rhol1;
			resultElement.DryDropHotLiquid.WarnConstraintValueMinUs = 18.728399999999997 / mdlCoreCorrelations.Rhol1;
			double num = ((Operators.CompareString(mdlCoreCorrelations.Type_Device, "BUBCAP", TextCompare: false) != 0) ? (0.16 * mdlCoreCorrelations.ts * aTrayCase.fluidElement.RhoL.get_RawValue(UnitType.US) / 62.428) : 4.0);
			resultElement.DryDrop.ConstraintValueMaxUs = num;
			resultElement.DryDrop.WarnConstraintValueMaxUs = num;
			resultElement.DryDropHotLiquid.ConstraintValueMaxUs = num * 62.428 / mdlCoreCorrelations.Rhol1;
			resultElement.DryDropHotLiquid.WarnConstraintValueMaxUs = num * 62.428 / mdlCoreCorrelations.Rhol1;
			resultElement = null;
		}

		public static bool CalculateTrayCase(CTrayCase aTrayCase, CSection aSection)
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
			if (cTrayGeometry.IsShellCsDesign)
			{
				throw new ApplicationException("Implementation Error: For Shell Designs, use ShellCalculator.CalculateTrayCase instead of CalculateTrayCase.");
			}
			double[] Pres_Drop = new double[5];
			double[] Stab = new double[5];
			double[] HF = new double[5];
			double[] Liq_Head = new double[5];
			double[] QlBw = new double[5];
			double[] Stab2 = new double[5];
			double[] Sieve_alpha = new double[5];
			double[] Pct_Liq_Flow = new double[5];
			double[] Top_Vel = new double[4];
			double[] Btm_Vel = new double[4];
			double[] Downcomer_Stackup = new double[4];
			float[] P_dc = new float[4];
			double[] HO = new double[5];
			double[] Hpd = new double[5];
			double[] DryDrop = new double[5];
			double[] D_Head_Loss = new double[4];
			double[] D_Choke = new double[4];
			float[] Percent_Stackup = new float[4];
			CTrayCase cTrayCase = aTrayCase;
			mdlCoreCorrelations.Vrate_in = cTrayCase.fluidElement.FlowG.get_RawValue(UnitType.US) * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			mdlCoreCorrelations.Lrate_in = cTrayCase.fluidElement.FlowL.get_RawValue(UnitType.US) * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			mdlCoreCorrelations.Vaprate = mdlCoreCorrelations.Vrate_in;
			mdlCoreCorrelations.Liqrate = mdlCoreCorrelations.Lrate_in;
			mdlCoreCorrelations.Rhov1 = cTrayCase.fluidElement.RhoG.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Rhol1 = cTrayCase.fluidElement.RhoL.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Surf = cTrayCase.fluidElement.Sigma.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Viscv = cTrayCase.fluidElement.EtaG.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Viscl = cTrayCase.fluidElement.EtaL.get_RawValue(UnitType.US);
			cTrayCase = null;
			mdlCoreCorrelations.SysFac = aSection.fluidData.Systemfactor.get_RawValue(UnitType.US);
			if (mdlCoreCorrelations.SysFac == 0.0)
			{
				mdlCoreCorrelations.SysFac = 1.0;
			}
			CTrayGeometry cTrayGeometry2 = cTrayGeometry;
			mdlCoreCorrelations.diam = cTrayGeometry2.Diameter.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Type_Device = cTrayGeometry2.TrayType.RawValue;
			if (Operators.CompareString(mdlCoreCorrelations.Type_Device, "FLOAT", TextCompare: false) == 0)
			{
				mdlCoreCorrelations.Type_Device = "BDH";
			}
			if (Operators.CompareString(mdlCoreCorrelations.Type_Device, "FIXED", TextCompare: false) == 0)
			{
				mdlCoreCorrelations.Type_Device = "MVG";
			}
			mdlCoreCorrelations.NPass = cTrayGeometry2.NumberOfPasses.get_RawValue(aForceThrough: false);
			mdlCoreCorrelations.ts = cTrayGeometry2.TraySpacing.get_RawValue(UnitType.US);
			bool rawValue = cTrayGeometry2.FractionalPerforationAsInput.RawValue;
			double fp = default(double);
			if (rawValue)
			{
				fp = cTrayGeometry2.FractionalPerforation;
				if (fp != fp)
				{
					fp = cTrayGeometry2.OpenArea.get_RawValue(UnitType.US) / 100.0;
				}
			}
			else
			{
				mdlCoreCorrelations.Openings = (float)cTrayGeometry2.NumberOfPerforations.get_RawValue(UnitType.US);
			}
			if (cTrayGeometry2.NTSAsInput.RawValue)
			{
				if (cTrayGeometry2.Efficency.get_RawValue(UnitType.US) > 0.0)
				{
					cTrayGeometry2.NumberOfTrays.set_RawValue(UnitType.US, cTrayGeometry2.NTSReq.get_RawValue(UnitType.US) / (cTrayGeometry2.Efficency.get_RawValue(UnitType.US) / 100.0));
				}
			}
			else
			{
				cTrayGeometry2.NTSReq.set_RawValue(UnitType.US, cTrayGeometry2.NumberOfTrays.get_RawValue(UnitType.US) * (cTrayGeometry2.Efficency.get_RawValue(UnitType.US) / 100.0));
			}
			mdlCoreCorrelations.TThick = cTrayGeometry2.Thickness.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Lift_Opening = cTrayGeometry2.ValveLift.get_RawValue(UnitType.US);
			double num = cTrayGeometry2.ValveRatioHeavyValves.get_RawValue(UnitType.US) / 100.0;
			mdlCoreCorrelations.VALVE_THICKNESS = cTrayGeometry2.ValveThickness.get_RawValue(UnitType.US);
			mdlCoreCorrelations.LIGHT_THICKNESS = cTrayGeometry2.ValveThicknessLightValves.get_RawValue(UnitType.US);
			mdlCoreCorrelations.FRACTION_LIGHT = 1.0 - num;
			mdlCoreCorrelations.varCoreSBW_B = cTrayGeometry2.SweptBackB.get_RawValue(UnitType.US);
			mdlCoreCorrelations.varCoreSBW_S = cTrayGeometry2.SweptBackS.get_RawValue(UnitType.US);
			mdlCoreCorrelations.varCoreSBW_A = cTrayGeometry2.SweptBackA.get_RawValue(UnitType.US);
			mdlCoreCorrelations.coreSWEPTBACK = Conversions.ToSingle(Interaction.IIf(cTrayGeometry2.IsSweptBack, (short)1, (short)0));
			mdlCoreCorrelations.Type_Weir = cTrayGeometry2.WeirType.RawValue;
			mdlCoreCorrelations.Type_Material = cTrayGeometry2.MaterialType.RawValue;
			mdlCoreCorrelations.Type_Downcomer = cTrayGeometry2.DowncomerType.RawValue;
			mdlCoreCorrelations.pkgtray_index = cTrayGeometry2.CartridgeIndex.get_RawValue(aForceThrough: false);
			mdlCoreCorrelations.Dist_Dncmr = cTrayGeometry2.OffCenterDistanceTop.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Dist_Dncmr_Btm = cTrayGeometry2.OffCenterDistanceBtm.get_RawValue(UnitType.US);
			cTrayGeometry2 = null;
			CDowncomer cDowncomer = cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide);
			CDowncomer cDowncomer2 = cDowncomer;
			mdlCoreCorrelations.SDTop_W = cDowncomer2.TopWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.SDBtm_W = cDowncomer2.BottomWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.SD_Pan = cDowncomer2.RecessedPanDepth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.SD_How = cDowncomer2.OutletWeirHeight.get_RawValue(UnitType.US);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				mdlCoreCorrelations.SD_Hiw = mdlCoreCorrelations.A_SPOUT;
			}
			else
			{
				mdlCoreCorrelations.SD_Hiw = cDowncomer2.InletWeirHeight.get_RawValue(UnitType.US);
			}
			mdlCoreCorrelations.SD_CLD = cDowncomer2.ClearanceHeight.get_RawValue(UnitType.US);
			if (mdlCoreCorrelations.SD_CLD <= 0.0)
			{
				mdlCoreCorrelations.SD_CLD = 2.0;
			}
			mdlCoreCorrelations.SD_Pan_Wid = cDowncomer2.RecessedPanWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.SD_Rad = Conversions.ToShort(Interaction.IIf(cDowncomer2.HasRadiusTips.RawValue, (short)1, (short)0));
			mdlCoreCorrelations.swlt_pick = cDowncomer2.OutletWeirPicketing.get_RawValue(UnitType.US);
			mdlCoreCorrelations.swlb_blank = cDowncomer2.ClearanceBlanking.get_RawValue(UnitType.US);
			cDowncomer2 = null;
			CDowncomer cDowncomer3 = cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter);
			CDowncomer cDowncomer4 = cDowncomer3;
			mdlCoreCorrelations.CntrTop_W = cDowncomer4.TopWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.CntrBtm_W = cDowncomer4.BottomWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Cntr_Pan = cDowncomer4.RecessedPanDepth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Cntr_How = cDowncomer4.OutletWeirHeight.get_RawValue(UnitType.US);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				mdlCoreCorrelations.Cntr_Hiw = 0.0;
			}
			else
			{
				mdlCoreCorrelations.Cntr_Hiw = cDowncomer4.InletWeirHeight.get_RawValue(UnitType.US);
			}
			mdlCoreCorrelations.Cntr_CLD = cDowncomer4.ClearanceHeight.get_RawValue(UnitType.US);
			if (mdlCoreCorrelations.Cntr_CLD <= 0.0)
			{
				mdlCoreCorrelations.Cntr_CLD = 2.0;
			}
			mdlCoreCorrelations.Cntr_Pan_Wid = cDowncomer4.RecessedPanWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.Cntr_Rad = Conversions.ToShort(Interaction.IIf(cDowncomer4.HasRadiusTips.RawValue, (short)1, (short)0));
			mdlCoreCorrelations.cwlt_pick = cDowncomer4.OutletWeirPicketing.get_RawValue(UnitType.US);
			mdlCoreCorrelations.cwlb_blank = cDowncomer4.ClearanceBlanking.get_RawValue(UnitType.US);
			cDowncomer4 = null;
			CDowncomer cDowncomer5 = cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter);
			CDowncomer cDowncomer6 = cDowncomer5;
			mdlCoreCorrelations.OCTop_W = cDowncomer6.TopWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.OCBtm_W = cDowncomer6.BottomWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.OC_Pan = cDowncomer6.RecessedPanDepth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.OC_How = cDowncomer6.OutletWeirHeight.get_RawValue(UnitType.US);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				mdlCoreCorrelations.OC_Hiw = 0.0;
			}
			else
			{
				mdlCoreCorrelations.OC_Hiw = cDowncomer6.InletWeirHeight.get_RawValue(UnitType.US);
			}
			mdlCoreCorrelations.OC_CLD = cDowncomer6.ClearanceHeight.get_RawValue(UnitType.US);
			if (mdlCoreCorrelations.OC_CLD <= 0.0)
			{
				mdlCoreCorrelations.OC_CLD = 2.0;
			}
			mdlCoreCorrelations.OC_Pan_Wid = cDowncomer6.RecessedPanWidth.get_RawValue(UnitType.US);
			mdlCoreCorrelations.OC_Rad = Conversions.ToShort(Interaction.IIf(cDowncomer6.HasRadiusTips.RawValue, (short)1, (short)0));
			mdlCoreCorrelations.owlt_in_pick = cDowncomer6.OutletWeirPicketingInboard.get_RawValue(UnitType.US);
			mdlCoreCorrelations.owlt_out_pick = cDowncomer6.OutletWeirPicketingOutboard.get_RawValue(UnitType.US);
			mdlCoreCorrelations.owlb_in_blank = cDowncomer6.ClearanceBlankingInboard.get_RawValue(UnitType.US);
			mdlCoreCorrelations.owlb_out_blank = cDowncomer6.ClearanceBlankingOutboard.get_RawValue(UnitType.US);
			cDowncomer6 = null;
			double num2 = mdlCoreCorrelations.Vaprate / (3600.0 * mdlCoreCorrelations.Rhov1);
			double num3 = mdlCoreCorrelations.Liqrate / (3600.0 * mdlCoreCorrelations.Rhol1);
			double num4 = mdlCoreCorrelations.Rhol1 - mdlCoreCorrelations.Rhov1;
			double num5 = Math.Pow(mdlCoreCorrelations.Rhov1 / num4, 0.5);
			double rhoFact = mdlCoreCorrelations.Rhol1 / num4;
			double Vload = num2 * num5;
			double GPM = num3 * 448.831;
			double AT = default(double);
			double AD = default(double);
			double BWOmin = default(double);
			float FPL = default(float);
			double Ab = default(double);
			double Af = default(double);
			double Slot_Area = default(double);
			double BWOmin_Display = default(double);
			double Dp = default(double);
			mdlCoreCorrelations.Geometry(ref AT, ref AD, ref BWOmin, ref FPL, ref Ab, ref Af, ref Slot_Area, ref fp, ref BWOmin_Display, ref Dp, mdlCoreCorrelations.A_SPOUT, ref mdlCoreCorrelations.Openings, ref mdlCoreCorrelations.Dncmr_Depth, ref P_dc, rawValue, cTrayGeometry);
			CalculateSpoutAreas(aSection);
			mdlCoreCorrelations.A_SPOUT = cTrayGeometry.DCSpoutArea.get_RawValue(UnitType.US);
			mdlCoreCorrelations.A_SPOUT_SIDE = cTrayGeometry.DCSpoutAreaSide.get_RawValue(UnitType.US);
			mdlCoreCorrelations.A_SPOUT_CENTER = cTrayGeometry.DCSpoutAreaCenter.get_RawValue(UnitType.US);
			mdlCoreCorrelations.A_SPOUT_OFFCTR = cTrayGeometry.DCSpoutAreaOffCenter.get_RawValue(UnitType.US);
			double alpha = default(double);
			double Froth_Hgt = default(double);
			double Cp = default(double);
			double Cs = default(double);
			double DryDropOld = default(double);
			double DelPress = default(double);
			double Stability = default(double);
			double GPM_in = default(double);
			double HS = default(double);
			double Spray = default(double);
			double Fld_Pcnt = default(double);
			double Ub = default(double);
			double Spray2 = default(double);
			double Weep = default(double);
			double Deck_Holdup = default(double);
			double Vh = default(double);
			double Stability_ = default(double);
			double VSFRatio = default(double);
			double Vibration_Factor = default(double);
			double UC = default(double);
			mdlCoreCorrelations.DeltaP(ref alpha, ref Froth_Hgt, ref Cp, ref Cs, ref DryDrop, ref DryDropOld, ref DelPress, ref Stability, fp, mdlCoreCorrelations.Vaprate, ref GPM, Ab, ref GPM_in, num4, Slot_Area, ref Pres_Drop, ref Stab, ref HF, ref Liq_Head, ref QlBw, ref HS, ref HO, ref Hpd, Dp, ref Spray, mdlCoreCorrelations.GasHead, ref Fld_Pcnt, ref Sieve_alpha, ref Ub, ref BWOmin_Display, ref Spray2, ref Weep, ref Deck_Holdup, ref Pct_Liq_Flow, ref Vh, ref Vload, Af, ref Stab2, ref Stability_, ref VSFRatio, ref Vibration_Factor, ref UC, ref mdlCoreCorrelations.UC1, ref AT, Conversions.ToShort(Interaction.IIf(cTrayGeometry.HasVaporTunnel.RawValue, 1, 0)));
			double Cf = default(double);
			double Cb = default(double);
			double FRI_FLD = default(double);
			double limfld = default(double);
			double MD_FLD = default(double);
			double Glitsch_FLD = default(double);
			double ESF = default(double);
			double Blow_FLD = default(double);
			double Entrainment = default(double);
			mdlCoreCorrelations.Capacity(mdlCoreCorrelations.Vaprate, mdlCoreCorrelations.Liqrate, ref Cs, ref Cf, ref Cb, ref FRI_FLD, ref UC, 0.0, ref limfld, ref MD_FLD, ref Glitsch_FLD, GPM_in, Vload, Ab, Af, GPM, ref BWOmin, FPL, ref ESF, fp, num3, num4, AT, ref Blow_FLD, Fld_Pcnt, ref Ub, ref Entrainment, Dp, mdlCoreCorrelations.UC1);
			double DVelocity = default(double);
			double DBackup = default(double);
			double Choke = default(double);
			double alphad = default(double);
			double Downcomer_Loss = default(double);
			double Vel_Under_D = default(double);
			double ResTime = default(double);
			double SPOUT_Loss = default(double);
			double alpha_e = default(double);
			double Dncmr_Holdup = default(double);
			double Pct_Stack = default(double);
			double Max_Percent_DVelocity = default(double);
			double Max_Percent_DVelocity_G = default(double);
			double Max_Percent_DVelocity_New_FRI = default(double);
			mdlCoreCorrelations.DNCMR(ref Downcomer_Stackup, ref DVelocity, ref DBackup, ref Choke, ref D_Choke, 0.0, GPM, num3, ref QlBw, ref Top_Vel, ref Btm_Vel, ref Liq_Head, rhoFact, ref Pres_Drop, ref alphad, ref Downcomer_Loss, ref D_Head_Loss, ref Vel_Under_D, ref ResTime, ref mdlCoreCorrelations.A_SPOUT, ref SPOUT_Loss, ref mdlCoreCorrelations.Dncmr_Depth, ref Sieve_alpha, ref Ub, ref alpha_e, ref P_dc, ref Dncmr_Holdup, ref Pct_Liq_Flow, alpha, ref Percent_Stackup, ref Pct_Stack, ref Max_Percent_DVelocity, ref Max_Percent_DVelocity_G, ref Max_Percent_DVelocity_New_FRI, Deck_Holdup);
			double num6;
			switch (mdlCoreCorrelations.Type_Device)
			{
			case "MMVG":
			case "SVG":
			case "LVG":
				num6 = 0.00025;
				break;
			case "MVG":
			case "BDH":
			case "BDP":
				num6 = 0.0004;
				break;
			default:
				num6 = 0.0;
				break;
			}
			double num7 = ((Operators.CompareString(mdlCoreCorrelations.Type_Device, "SIEVE", TextCompare: false) != 0) ? (num6 * Math.Pow(72.0 / mdlCoreCorrelations.Surf, 0.9) * Math.Exp(10.0 * UC / 100.0 * mdlCoreCorrelations.SysFac)) : (0.00025 * Math.Pow(72.0 / mdlCoreCorrelations.Surf, 0.9) * Math.Exp(10.0 * FRI_FLD / 100.0 * mdlCoreCorrelations.SysFac)));
			if (num7 > 100.0)
			{
				num7 = 100.0;
			}
			CTrayGeometry cTrayGeometry3 = cTrayGeometry;
			cTrayGeometry3.NumberOfPerforations.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.Openings);
			cTrayGeometry3.FractionalPerforation = fp;
			cTrayGeometry3.ValveDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.Valve_Density);
			cTrayGeometry3.BubblingArea.set_RawValue(UnitType.US, Ab);
			cTrayGeometry3.SlotArea.set_RawValue(UnitType.US, Slot_Area);
			cTrayGeometry3.SlotAreaOne.set_RawValue(UnitType.US, mdlCoreCorrelations.Slot_Area_1);
			cTrayGeometry3.RiserArea.set_RawValue(UnitType.US, mdlCoreCorrelations.Riser_Area);
			cTrayGeometry3.ConstrictionFactorTop.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.Confac_top);
			cTrayGeometry3.ConstrictionFactorBottom.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.Confac_btm);
			cTrayGeometry3.TowerArea.set_RawValue(UnitType.US, AT);
			cTrayGeometry3.DowncomerDesign.RawValue = mdlCoreCorrelations.Downcomer_Design;
			if (mdlCoreCorrelations.swlt_full > 0.0)
			{
				cTrayGeometry3.SweptBackA.ConstraintValueMaxUs = 0.5 * mdlCoreCorrelations.swlt_full;
				cTrayGeometry3.SweptBackA.WarnConstraintValueMaxUs = 0.5 * mdlCoreCorrelations.swlt_full;
				cTrayGeometry3.SweptBackB.ConstraintValueMaxUs = cTrayGeometry3.SweptBackA.get_RawValue(UnitType.US);
				cTrayGeometry3.SweptBackB.WarnConstraintValueMaxUs = cTrayGeometry3.SweptBackA.get_RawValue(UnitType.US);
				cTrayGeometry3.SweptBackS.ConstraintValueMaxUs = mdlCoreCorrelations.Deck_Panel_Width[1];
				cTrayGeometry3.SweptBackS.WarnConstraintValueMaxUs = mdlCoreCorrelations.Deck_Panel_Width[1];
			}
			cTrayGeometry3 = null;
			CDowncomer cDowncomer7 = cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide);
			cDowncomer7.OutletWeirLength.set_RawValue(UnitType.US, mdlCoreCorrelations.swlt_full);
			cDowncomer7.ClearanceLength.set_RawValue(UnitType.US, mdlCoreCorrelations.swlb_full);
			if (cTrayGeometry.IsCustomDcDesign | cTrayGeometry.IsModarcDcDesign)
			{
				cDowncomer7.OutletWeirPicketing.set_RawValue(UnitType.US, mdlCoreCorrelations.swlt_full);
				cDowncomer7.ClearanceBlanking.set_RawValue(UnitType.US, mdlCoreCorrelations.swlb_full);
			}
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				cDowncomer7.ExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.alphaDCexit_new[1]);
			}
			else
			{
				cDowncomer7.ExitFrothDensity.set_RawValue(UnitType.US, 0.0);
			}
			if (aTrayCase.fluidElement.Equals(aSection.TrayGeometryData.SpoutFluidElement))
			{
				cDowncomer7.LiquidFlow.set_UnifiedValue(aForceThrough: false, GetLiquidDowncomerFlowUnified(cTrayGeometry, eDowncomerSide.dcsSide, aTrayCase));
			}
			cDowncomer7.TopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_SD_Top);
			cDowncomer7.BottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Side_Btm);
			cDowncomer7 = null;
			CDowncomer cDowncomer8 = cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter);
			cDowncomer8.OutletWeirLength.set_RawValue(UnitType.US, mdlCoreCorrelations.cwlt_full);
			cDowncomer8.ClearanceLength.set_RawValue(UnitType.US, mdlCoreCorrelations.cwlb_full);
			if (cTrayGeometry.IsCustomDcDesign)
			{
				cDowncomer8.OutletWeirPicketing.set_RawValue(UnitType.US, mdlCoreCorrelations.cwlt_full);
				cDowncomer8.ClearanceBlanking.set_RawValue(UnitType.US, mdlCoreCorrelations.cwlb_full);
			}
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				cDowncomer8.ExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.alphaDCexit_new[2]);
			}
			else
			{
				cDowncomer8.ExitFrothDensity.set_RawValue(UnitType.US, 0.0);
			}
			if (aTrayCase.fluidElement.Equals(aSection.TrayGeometryData.SpoutFluidElement))
			{
				cDowncomer8.LiquidFlow.set_UnifiedValue(aForceThrough: false, GetLiquidDowncomerFlowUnified(cTrayGeometry, eDowncomerSide.dcsCenter, aTrayCase));
			}
			cDowncomer8.TopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Cntr_Top);
			cDowncomer8.BottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Center_Btm);
			cDowncomer8 = null;
			CDowncomer cDowncomer9 = cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter);
			cDowncomer9.OutletWeirLengthInboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlt_in_full);
			cDowncomer9.OutletWeirLengthOutboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlt_out_full);
			cDowncomer9.ClearanceLengthInboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlb_in_full);
			cDowncomer9.ClearanceLengthOutboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlb_out_full);
			if (cTrayGeometry.IsCustomDcDesign)
			{
				cDowncomer9.OutletWeirPicketingInboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlt_in_full);
				cDowncomer9.OutletWeirPicketingOutboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlt_out_full);
				cDowncomer9.ClearanceBlankingInboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlb_in_full);
				cDowncomer9.ClearanceBlankingOutboard.set_RawValue(UnitType.US, mdlCoreCorrelations.owlb_out_full);
			}
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				cDowncomer9.ExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.alphaDCexit_new[3]);
			}
			else
			{
				cDowncomer9.ExitFrothDensity.set_RawValue(UnitType.US, 0.0);
			}
			if (aTrayCase.fluidElement.Equals(aSection.TrayGeometryData.SpoutFluidElement))
			{
				cDowncomer9.LiquidFlow.set_UnifiedValue(aForceThrough: false, GetLiquidDowncomerFlowUnified(cTrayGeometry, eDowncomerSide.dcsOffCenter, aTrayCase));
			}
			cDowncomer9.TopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_OCntr_Top);
			cDowncomer9.BottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_OffCenter_Btm);
			cDowncomer9 = null;
			if (Operators.CompareString(aSection.TrayGeometryData.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0)
			{
				aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsSide).TopWidth.set_RawValue(UnitType.US, mdlCoreCorrelations.Pkg_Top_width);
				aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsSide).BottomWidth.set_RawValue(UnitType.US, mdlCoreCorrelations.Pkg_Btm_width);
			}
			CTrayResultElement resultElement = aTrayCase.ResultElement;
			resultElement.HoldUp.set_RawValue(UnitType.US, mdlCoreCorrelations.TotalTrayHoldup);
			resultElement.UsefulCapacity.set_RawValue(UnitType.US, UC);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Device, "SIEVE", TextCompare: false) == 0)
			{
				resultElement.Flood.set_RawValue(UnitType.US, FRI_FLD);
			}
			else
			{
				resultElement.Flood.set_RawValue(UnitType.US, Fld_Pcnt);
			}
			resultElement.Systemlimit.set_RawValue(UnitType.US, limfld);
			resultElement.WeirLoading.set_RawValue(UnitType.US, GPM_in);
			resultElement.DryDrop.set_RawValue(UnitType.US, DryDrop[1]);
			resultElement.DryDropHotLiquid.set_RawValue(UnitType.US, DryDrop[1] * 62.428 / mdlCoreCorrelations.Rhol1);
			resultElement.PressureDrop.set_RawValue(UnitType.US, DelPress);
			resultElement.openArea.set_RawValue(UnitType.US, fp * 100.0);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				resultElement.openArea.WarnConstraintValueMinUs = 2.0;
				resultElement.openArea.WarnConstraintValueMaxUs = 17.0;
			}
			else
			{
				resultElement.openArea.WarnConstraintValueMinUs = 4.0;
				resultElement.openArea.WarnConstraintValueMaxUs = 15.0;
			}
			resultElement.DistributionRatio.set_RawValue(UnitType.US, mdlCoreCorrelations.Distribution_Ratio);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				resultElement.DCFrothBackupInPercent.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.NewPctStack);
			}
			else
			{
				resultElement.DCFrothBackupInPercent.set_RawValue(UnitType.US, Pct_Stack);
			}
			resultElement.DCHeadLoss.set_RawValue(UnitType.US, Downcomer_Loss);
			if ((cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).InletWeirHeight.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).ClearanceHeight.get_RawValue(UnitType.US) + 0.5) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).RecessedPanDepth.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).ClearanceHeight.get_RawValue(UnitType.US) + 0.5) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).InletWeirHeight.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).ClearanceHeight.get_RawValue(UnitType.US) + 0.5) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).RecessedPanDepth.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).ClearanceHeight.get_RawValue(UnitType.US) + 0.5) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).InletWeirHeight.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).ClearanceHeight.get_RawValue(UnitType.US) + 0.5) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).RecessedPanDepth.get_RawValue(UnitType.US) > cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).ClearanceHeight.get_RawValue(UnitType.US) + 0.5))
			{
				resultElement.DCHeadLoss.ConstraintValueMinUs = 0.0;
			}
			else
			{
				resultElement.DCHeadLoss.ConstraintValueMinUs = 0.1;
			}
			resultElement.DCVelocity.set_RawValue(UnitType.US, DVelocity);
			resultElement.DCVelocity.ConstraintValueMaxUs = GetDCVelocityMaxConstraint(mdlCoreCorrelations.Rhol1, mdlCoreCorrelations.Rhov1, mdlCoreCorrelations.SysFac);
			resultElement.DCVelocityOldInPercent.set_RawValue(UnitType.US, Max_Percent_DVelocity);
			resultElement.DCVelocityInPercent.set_RawValue(UnitType.US, Conversions.ToDouble(Interaction.IIf(Max_Percent_DVelocity_New_FRI < Max_Percent_DVelocity, Max_Percent_DVelocity_New_FRI, Max_Percent_DVelocity)));
			resultElement.SmallerDCVelocityInPercent.set_RawValue(UnitType.US, Conversions.ToDouble(Interaction.IIf(Max_Percent_DVelocity_New_FRI < Max_Percent_DVelocity, Max_Percent_DVelocity_New_FRI, Max_Percent_DVelocity)));
			resultElement.BiggerDCVelocityInPercent.set_RawValue(UnitType.US, Conversions.ToDouble(Interaction.IIf(Max_Percent_DVelocity_New_FRI > Max_Percent_DVelocity, Max_Percent_DVelocity_New_FRI, Max_Percent_DVelocity)));
			resultElement.DCClearLiquid.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.Corrected_Clear_Liquid[1]);
			resultElement.DCClearLiquidPercent.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.DC_Clear_Liquid_Percent);
			string type_Device = mdlCoreCorrelations.Type_Device;
			if (Operators.CompareString(type_Device, "BUBCAP", TextCompare: false) == 0)
			{
				resultElement.SprayFactor.ValueIsNA = true;
			}
			else
			{
				resultElement.SprayFactor.ValueIsNA = false;
			}
			switch (mdlCoreCorrelations.Type_Device)
			{
			case "BUBCAP":
			case "SIEVE":
			case "RV-1":
			case "RV-4":
			case "SNAP-IN":
			case "RC-1":
			case "RC-4":
				resultElement.VSFProVSFMin.ValueIsNA = true;
				break;
			default:
				resultElement.VSFProVSFMin.ValueIsNA = false;
				break;
			}
			resultElement.VSFProVSFMin.set_RawValue(UnitType.US, VSFRatio);
			switch (mdlCoreCorrelations.Type_Device)
			{
			case "BDP":
			case "BDH":
			case "MVG":
			case "SVG":
			case "LVG":
			case "MMVG":
				resultElement.VSFProVSFMin.ConstraintValueMinUs = 0.9;
				resultElement.VSFProVSFMin.ConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				break;
			default:
				resultElement.VSFProVSFMin.ConstraintValueMinUs = Limit.SMALLEST_DOUBLE_VALUE;
				resultElement.VSFProVSFMin.ConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				break;
			}
			resultElement.VSFProVSFMin.WarnConstraintValueMinUs = resultElement.VSFProVSFMin.ConstraintValueMinUs;
			resultElement.VSFProVSFMin.WarnConstraintValueMaxUs = resultElement.VSFProVSFMin.ConstraintValueMaxUs;
			resultElement.MinFlowPath.set_RawValue(UnitType.US, mdlCoreCorrelations.Min_FPL);
			switch (cTrayGeometry.DowncomerType.RawValue)
			{
			case "CARTRIDGE":
			case "CS HIFI":
			case "CS NORMAL":
				resultElement.MinFlowPath.ConstraintValueMinUs = Limit.SMALLEST_DOUBLE_VALUE;
				break;
			default:
				resultElement.MinFlowPath.ConstraintValueMinUs = 16.0;
				break;
			}
			resultElement.MinFlowPath.WarnConstraintValueMinUs = resultElement.MinFlowPath.ConstraintValueMinUs;
			resultElement.Stability.set_RawValue(UnitType.US, Stability);
			resultElement.HF_PerTSRatioInPercent.set_RawValue(UnitType.US, mdlCoreCorrelations.Froth_Hgt_Percent);
			resultElement.SprayFactor.set_RawValue(UnitType.US, Spray);
			resultElement.Weeping.set_RawValue(UnitType.US, Weep);
			resultElement.Weeping.ToolTipInformation = "Weeping";
			if (Operators.CompareString(Strings.UCase(cTrayGeometry.TrayType.RawValue), "SIEVE", TextCompare: false) == 0)
			{
				resultElement.Weeping.ConstraintValueMaxUs = 25.0;
				resultElement.Weeping.ConstraintValueMinUs = 0.0;
			}
			else
			{
				resultElement.Weeping.ConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				resultElement.Weeping.ConstraintValueMinUs = Limit.SMALLEST_DOUBLE_VALUE;
				if (Operators.CompareString(Strings.UCase(cTrayGeometry.TrayType.RawValue), "BUBCAP", TextCompare: false) != 0)
				{
					resultElement.Weeping.ToolTipInformation = "Estimation only. Do not use for tray evaluation.";
				}
			}
			resultElement.Weeping.WarnConstraintValueMinUs = resultElement.Weeping.ConstraintValueMinUs;
			resultElement.Weeping.WarnConstraintValueMaxUs = resultElement.Weeping.ConstraintValueMaxUs;
			resultElement.CrestOverWeir.set_RawValue(UnitType.US, mdlCoreCorrelations.Crest);
			resultElement.EntrainmentFri.set_RawValue(UnitType.US, Entrainment);
			if (num7 == 0.0)
			{
				resultElement.EntrainmentEv518.ValueIsNA = true;
			}
			else
			{
				resultElement.EntrainmentEv518.ValueIsNA = false;
				resultElement.EntrainmentEv518.set_RawValue(UnitType.US, num7);
			}
			resultElement.SieveVibrationFactor.set_RawValue(UnitType.US, Vibration_Factor);
			resultElement.AerationFactor.set_RawValue(UnitType.US, alpha);
			resultElement.GasHeadPressureDrop.set_RawValue(UnitType.US, mdlCoreCorrelations.GasHead_PressureDrop);
			resultElement.DCMaxGlitschVelocity.set_RawValue(UnitType.US, Max_Percent_DVelocity_G);
			if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
			{
				resultElement.DCFrothBackup.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.New_Downcomer_Stackup[1]);
				resultElement.DCAerationFactor.set_RawValue(UnitType.US, mdlCoreCorrelations.NewAlphaDC);
				resultElement.DCExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.NewAlphaDCexit);
				resultElement.SideDCExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.NewAlphaDCexitPerDC[1]);
				resultElement.CenterDCExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.NewAlphaDCexitPerDC[2]);
				resultElement.OffCenterDCExitFrothDensity.set_RawValue(UnitType.US, mdlCoreCorrelations.NewAlphaDCexitPerDC[3]);
			}
			else
			{
				resultElement.DCFrothBackup.set_RawValue(UnitType.US, DBackup);
				resultElement.DCAerationFactor.set_RawValue(UnitType.US, alphad);
				resultElement.DCExitFrothDensity.set_RawValue(UnitType.US, alpha_e);
			}
			resultElement.DCExitVelocity.set_RawValue(UnitType.US, Vel_Under_D);
			resultElement.DCMaxResTime.set_RawValue(UnitType.US, ResTime);
			resultElement.DeckHoldUp.set_RawValue(UnitType.US, mdlCoreCorrelations.TrayDeckHoldup);
			resultElement.DCHoldup.set_RawValue(UnitType.US, mdlCoreCorrelations.DowncomerHoldup);
			resultElement.ResidenceTime.set_RawValue(UnitType.US, mdlCoreCorrelations.TotalTrayHoldup / mdlCoreCorrelations.Lrate_in * 3600.0);
			resultElement.FRIFlood.set_RawValue(UnitType.US, FRI_FLD);
			resultElement.TR138Flood.set_RawValue(UnitType.US, MD_FLD);
			resultElement.DryDropOld.set_RawValue(UnitType.US, DryDropOld);
			resultElement.DryDropOldHotLiquid.set_RawValue(UnitType.US, DryDropOld * 62.428 / mdlCoreCorrelations.Rhol1);
			resultElement.GlitschFlood.set_RawValue(UnitType.US, Glitsch_FLD);
			resultElement.ShellFlood.set_RawValue(UnitType.US, mdlCoreCorrelations.HiFi_FLD);
			resultElement.LimitFlood.set_RawValue(UnitType.US, limfld);
			resultElement.HydrostaticHead.set_RawValue(UnitType.US, HS);
			resultElement.CapacityFactorBasedOnBubblingArea.set_RawValue(UnitType.US, Cb);
			resultElement.CapacityFactorBasedOnFreeArea.set_RawValue(UnitType.US, Cf);
			resultElement.CapacityFactorBasedOnTowerArea.set_RawValue(UnitType.US, Cs);
			resultElement.FlowParameter.set_RawValue(UnitType.US, mdlCoreCorrelations.Lrate_in / mdlCoreCorrelations.Vrate_in * Math.Sqrt(mdlCoreCorrelations.Rhov1 / mdlCoreCorrelations.Rhol1));
			resultElement = null;
			CTrayDetailedResult detailedResult = aTrayCase.ResultElement.DetailedResult;
			detailedResult.OCVTFlow.set_RawValue(UnitType.US, mdlCoreCorrelations.Flow_Through_OC_Vapor_Tunnel);
			detailedResult.OpenValves.set_RawValue(UnitType.US, mdlCoreCorrelations.Float_Percent);
			detailedResult = null;
			short num8 = 0;
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = aTrayCase.ResultElement.DetailedResult.DetailedElements.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CTrayDetailedResultElement cTrayDetailedResultElement = (CTrayDetailedResultElement)enumerator.Current;
						num8 = (short)(num8 + 1);
						CTrayDetailedResultElement cTrayDetailedResultElement2 = cTrayDetailedResultElement;
						cTrayDetailedResultElement2.DCTopVelocity.set_RawValue(UnitType.US, Top_Vel[num8]);
						cTrayDetailedResultElement2.DCTopVelocity.ConstraintValueMaxUs = aTrayCase.ResultElement.DCVelocity.ConstraintValueMaxUs;
						cTrayDetailedResultElement2.DCHeadLoss.set_RawValue(UnitType.US, D_Head_Loss[num8]);
						if ((unchecked(0 - (((cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).InletWeirHeight.get_RawValue(UnitType.US) > 0.0) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).RecessedPanDepth.get_RawValue(UnitType.US) > 0.0) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).InletWeirHeight.get_RawValue(UnitType.US) > 0.0) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).RecessedPanDepth.get_RawValue(UnitType.US) > 0.0) | (cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).InletWeirHeight.get_RawValue(UnitType.US) > 0.0)) ? 1 : 0)) | (long)Math.Round(cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).RecessedPanDepth.get_RawValue(UnitType.US))) != 0)
						{
							cTrayDetailedResultElement2.DCHeadLoss.ConstraintValueMinUs = 0.0;
						}
						else
						{
							cTrayDetailedResultElement2.DCHeadLoss.ConstraintValueMinUs = 0.1;
						}
						cTrayDetailedResultElement2.DCHeadLoss.WarnConstraintValueMinUs = cTrayDetailedResultElement2.DCHeadLoss.ConstraintValueMinUs;
						if (Operators.CompareString(mdlCoreCorrelations.Type_Downcomer, "TRUNCATED", TextCompare: false) == 0)
						{
							cTrayDetailedResultElement2.DCFrothBackup.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.New_Downcomer_Stackup[num8]);
							cTrayDetailedResultElement2.DCFrothBackupInPercent.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.New_Percent_Stackup[num8]);
						}
						else
						{
							cTrayDetailedResultElement2.DCFrothBackup.set_RawValue(UnitType.US, Downcomer_Stackup[num8]);
							cTrayDetailedResultElement2.DCFrothBackupInPercent.set_RawValue(UnitType.US, (double)Percent_Stackup[num8]);
						}
						cTrayDetailedResultElement2.DCClearLiquid.set_RawValue(UnitType.US, (double)mdlCoreCorrelations.Corrected_Clear_Liquid[num8]);
						cTrayDetailedResultElement2.DCTopAreaInPercent.set_RawValue(UnitType.US, mdlCoreCorrelations.Downcomer_Pct_Top_Area[num8]);
						cTrayDetailedResultElement2.DCBottomTopAreaRatio.set_RawValue(UnitType.US, mdlCoreCorrelations.Bottom_to_Top_Area_Pct[num8]);
						switch (num8)
						{
						case 1:
							cTrayDetailedResultElement2.WeirLengthProDC.set_RawValue(UnitType.US, mdlCoreCorrelations.SD_Bw);
							break;
						case 2:
							cTrayDetailedResultElement2.WeirLengthProDC.set_RawValue(UnitType.US, mdlCoreCorrelations.Cntr_Bw);
							break;
						case 3:
							cTrayDetailedResultElement2.WeirLengthProDC.set_RawValue(UnitType.US, mdlCoreCorrelations.OC_Bw);
							break;
						}
						cTrayDetailedResultElement2.DCBottomVelocity.set_RawValue(UnitType.US, Btm_Vel[num8]);
						switch (num8)
						{
						case 1:
							cTrayDetailedResultElement2.DCTopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_SD_Top);
							break;
						case 2:
							cTrayDetailedResultElement2.DCTopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Cntr_Top);
							break;
						case 3:
							cTrayDetailedResultElement2.DCTopArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_OCntr_Top);
							break;
						}
						switch (num8)
						{
						case 1:
							cTrayDetailedResultElement2.DCBottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Side_Btm);
							break;
						case 2:
							cTrayDetailedResultElement2.DCBottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_Center_Btm);
							break;
						case 3:
							cTrayDetailedResultElement2.DCBottomArea.set_RawValue(UnitType.US, mdlCoreCorrelations.A_OffCenter_Btm);
							break;
						}
						cTrayDetailedResultElement2.DCArea.set_RawValue(UnitType.US, AD);
						cTrayDetailedResultElement2.DCAreaInPercent.set_RawValue(UnitType.US, AD / AT * 100.0);
						cTrayDetailedResultElement2 = null;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				cTrayGeometry.FlowpathLengthA.US = mdlCoreCorrelations.Deck_Panel_Width[1];
				cTrayGeometry.FlowpathLengthB.US = mdlCoreCorrelations.Deck_Panel_Width[2];
				cTrayGeometry.FlowpathLengthC.US = mdlCoreCorrelations.Deck_Panel_Width[3];
				cTrayGeometry.FlowpathLengthD.US = mdlCoreCorrelations.Deck_Panel_Width[4];
				cTrayGeometry.ActiveAreaA.US = mdlCoreCorrelations.Deck_Area[1];
				cTrayGeometry.ActiveAreaB.US = mdlCoreCorrelations.Deck_Area[2];
				cTrayGeometry.ActiveAreaC.US = mdlCoreCorrelations.Deck_Area[3];
				cTrayGeometry.ActiveAreaD.US = mdlCoreCorrelations.Deck_Area[4];
				num8 = 0;
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = aTrayCase.ResultElement.DetailedResult.TrayPanels.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CTrayPanelResultElement cTrayPanelResultElement = (CTrayPanelResultElement)enumerator2.Current;
						num8 = (short)(num8 + 1);
						CTrayPanelResultElement cTrayPanelResultElement2 = cTrayPanelResultElement;
						cTrayPanelResultElement2.Weirloading.set_RawValue(UnitType.US, QlBw[num8]);
						cTrayPanelResultElement2.FlowPathLength.set_RawValue(UnitType.US, mdlCoreCorrelations.Deck_Panel_Width[num8]);
						if (Operators.CompareString(cTrayGeometry.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0)
						{
							cTrayPanelResultElement2.FlowPathLength.ConstraintValueMinUs = Limit.SMALLEST_DOUBLE_VALUE;
						}
						else
						{
							cTrayPanelResultElement2.FlowPathLength.ConstraintValueMinUs = 16.0;
						}
						cTrayPanelResultElement2.FlowPathLength.WarnConstraintValueMinUs = cTrayPanelResultElement2.FlowPathLength.ConstraintValueMinUs;
						cTrayPanelResultElement2.DeckArea.set_RawValue(UnitType.US, mdlCoreCorrelations.Deck_Area[num8]);
						cTrayPanelResultElement2.DryDrop.set_RawValue(UnitType.US, DryDrop[num8]);
						cTrayPanelResultElement2.DryDropHotLiquid.set_RawValue(UnitType.US, DryDrop[num8] * 62.428 / mdlCoreCorrelations.Rhol1);
						cTrayPanelResultElement2.JetFlood.set_RawValue(UnitType.US, mdlCoreCorrelations.JetFlood[num8]);
						cTrayPanelResultElement2.FrothHeight.set_RawValue(UnitType.US, HF[num8]);
						cTrayPanelResultElement2.PressureDrop.set_RawValue(UnitType.US, Pres_Drop[num8]);
						cTrayPanelResultElement2.ClearLiquidHeight.set_RawValue(UnitType.US, Liq_Head[num8]);
						cTrayPanelResultElement2.VolumeLiquidRatio.set_RawValue(UnitType.US, mdlCoreCorrelations.VL_Ratio[num8]);
						cTrayPanelResultElement2.DCExitVelocity.set_RawValue(UnitType.US, mdlCoreCorrelations.Vel_Under_Downcomer[num8]);
						if (Operators.CompareString(aSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0)
						{
							cTrayPanelResultElement2.DCExitVelocity.ConstraintValueMaxUs = aSection.TrayGeometryData.MaxSpoutVelocity.US + 0.001;
						}
						else
						{
							cTrayPanelResultElement2.DCExitVelocity.ConstraintValueMaxUs = 2.0;
						}
						cTrayPanelResultElement2 = null;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				return true;
			}
		}

		private static double GetLiquidDowncomerFlowUnified(CTrayGeometry aGeometry, eDowncomerSide aDowncomerSide, CTrayCase aTrayCase)
		{
			CDowncomer cDowncomer = aGeometry.get_downcomer(aDowncomerSide);
			CValue cValue = ValueFactory.CreateVolumetricFlowrateLiquidValue();
			short num = aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			double num2 = default(double);
			double num3 = default(double);
			double num4 = default(double);
			if (num == 3)
			{
				num2 = ((aGeometry.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.get_RawValue(UnitType.US) == 0.0) ? aGeometry.get_downcomer(eDowncomerSide.dcsSide).OutletWeirLength.SI : aGeometry.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.SI);
				num3 = ((aGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirPicketing.get_RawValue(UnitType.US) == 0.0) ? aGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.SI : aGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.SI);
				num4 = aTrayCase.fluidElement.FlowL.SI / aTrayCase.fluidElement.RhoL.SI * (double)aTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			}
			if (aDowncomerSide == eDowncomerSide.dcsOffCenter)
			{
				if (num == 3)
				{
					cValue.SI = num4 * (num2 + num3) / (2.0 * num2 + num3);
				}
				else
				{
					double liquidDowncomerFlowUnified = GetLiquidDowncomerFlowUnified(aGeometry, eDowncomerSide.dcsSide, aTrayCase);
					double liquidDowncomerFlowUnified2 = GetLiquidDowncomerFlowUnified(aGeometry, eDowncomerSide.dcsCenter, aTrayCase);
					cValue.set_UnifiedValue(aForceThrough: false, liquidDowncomerFlowUnified + liquidDowncomerFlowUnified2 / 2.0);
				}
			}
			else if (num == 3)
			{
				cValue.SI = num4 * num2 / (2.0 * num2 + num3);
			}
			else
			{
				double sI = aTrayCase.ResultElement.WeirLoading.SI;
				double num5 = ((cDowncomer.OutletWeirPicketing.get_RawValue(UnitType.US) == 0.0) ? cDowncomer.OutletWeirLength.SI : cDowncomer.OutletWeirPicketing.SI);
				cValue.SI = num5 / 1000.0 * sI;
			}
			return cValue.get_UnifiedValue(aForceThrough: false);
		}

		private static double GetDCVelocityMaxConstraint(double Rhol1, double Rhov1, double SysFac)
		{
			double num = Math.Log(Rhol1 / Rhov1);
			return SysFac * mdlSupport.Min(0.45, (0.056025 * num - 0.003565 * Math.Pow(num, 2.0)) / 0.3048);
		}

		private static void CalculatePackingSection(CSection aSection)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			bool flag = default(bool);
			int num2 = default(int);
			int num3 = default(int);
			CSection.eCase eCase = default(CSection.eCase);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						flag = true;
						goto IL_0005;
					case 214:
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
									goto IL_0005;
								case 3:
									goto IL_000a;
								case 4:
									goto IL_0010;
								case 5:
								case 6:
									goto IL_001c;
								case 7:
									goto IL_0022;
								case 8:
								case 9:
									goto IL_002e;
								case 11:
									num = 11;
									modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",Sulcol_Globals.CalculatePackingSection", Information.Err().Description);
									goto case 12;
								case 12:
									num = 12;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 10:
								case 13:
									goto end_IL_0000_2;
								}
								break;
							}
							goto default;
						}
						IL_002e:
						num = 9;
						eCase = checked(eCase + 1);
						if (eCase > CSection.eCase.ecMax)
						{
							goto end_IL_0000_2;
						}
						goto IL_000a;
						IL_0005:
						num = 2;
						eCase = CSection.eCase.ecDesign;
						goto IL_000a;
						IL_000a:
						num = 3;
						if (flag)
						{
							goto IL_0010;
						}
						goto IL_001c;
						IL_0010:
						num = 4;
						flag = CalculatePackingCase(eCase, CSection.eAlignment.eaTop, aSection);
						goto IL_001c;
						IL_001c:
						num = 6;
						if (flag)
						{
							goto IL_0022;
						}
						goto IL_002e;
						IL_0022:
						num = 7;
						flag = CalculatePackingCase(eCase, CSection.eAlignment.eaBottom, aSection);
						goto IL_002e;
						end_IL_0000:
						break;
					}
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 214;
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

		public static void ConvertComboValuesToSI(ComboBox aComboBox, double aConversionFactor, string aFormat)
		{
			checked
			{
				if (aComboBox != null)
				{
					short num = (short)(aComboBox.Items.Count - 1);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						Support.SetItemString(aComboBox, num2, Strings.Format(Conversions.ToDouble(Support.GetItemString(aComboBox, num2)) * aConversionFactor, aFormat));
					}
				}
			}
		}

		public static void ConvertComboValuesToUS(ComboBox aComboBox, double aConversionFactor, string aFormat)
		{
			checked
			{
				if (aComboBox != null)
				{
					short num = (short)(aComboBox.Items.Count - 1);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						Support.SetItemString(aComboBox, num2, Strings.Format(Conversions.ToDouble(Support.GetItemString(aComboBox, num2)) / aConversionFactor, aFormat));
					}
				}
			}
		}

		private static void ValidatePackingInput(CSection aSection)
		{
			if (Operators.CompareString(Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
			{
				if ((aSection.PackingGeometryData.NTSReq.get_RawValue(UnitType.US) != 0.0) & (aSection.PackingGeometryData.HETP.get_RawValue(UnitType.US) == 0.0))
				{
					aSection.PackingGeometryData.HETP.ErrorMessage = "Value must be > 0!";
					return;
				}
				aSection.PackingGeometryData.HETP.ErrorMessage = "";
				aSection.PackingGeometryData.HETP.RaiseChanged(aSection.PackingGeometryData.HETP.get_RawValue(UnitType.US));
			}
			else if ((aSection.PackingGeometryData.NTSReq.get_RawValue(UnitType.US) != 0.0) & (aSection.PackingGeometryData.NTSMReq.get_RawValue(UnitType.US) == 0.0))
			{
				aSection.PackingGeometryData.NTSMReq.ErrorMessage = "Value must be > 0!";
			}
			else
			{
				aSection.PackingGeometryData.NTSMReq.ErrorMessage = "";
				aSection.PackingGeometryData.NTSMReq.RaiseChanged(aSection.PackingGeometryData.NTSMReq.get_RawValue(UnitType.US));
			}
		}

		private static bool CalculatePackingCase(CSection.eCase aCase, CSection.eAlignment anAlignment, CSection aSection)
		{
			int try0000_dispatch = -1;
			int num2 = default(int);
			double outF = default(double);
			double outFmax = default(double);
			double outFkorr = default(double);
			double outFmaxl = default(double);
			double outF2 = default(double);
			double outLL = default(double);
			double outDpm = default(double);
			double outHl = default(double);
			double outLL2 = default(double);
			double num15 = default(double);
			bool flag;
			int num = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
					{
						ProjectData.ClearProjectError();
						num2 = 2;
						ValidatePackingInput(aSection);
						string rawValue = aSection.GeometryData.MaterialType.RawValue;
						CFluidElement cFluidElement = aSection.fluidData.get_Alignment(anAlignment);
						double num3;
						double num4;
						switch (aCase)
						{
						case CSection.eCase.ecMin:
							num3 = ((!(aSection.PackingGeometryData.FlowMultiplier.GasMin > 0.0)) ? cFluidElement.FlowG.SI : (cFluidElement.FlowG.SI * aSection.PackingGeometryData.FlowMultiplier.GasMin));
							num4 = ((!(aSection.PackingGeometryData.FlowMultiplier.LiquidMin > 0.0)) ? cFluidElement.FlowL.SI : (cFluidElement.FlowL.SI * aSection.PackingGeometryData.FlowMultiplier.LiquidMin));
							break;
						case CSection.eCase.ecMax:
							num3 = ((!(aSection.PackingGeometryData.FlowMultiplier.GasMax > 0.0)) ? cFluidElement.FlowG.SI : (cFluidElement.FlowG.SI * aSection.PackingGeometryData.FlowMultiplier.GasMax));
							num4 = ((!(aSection.PackingGeometryData.FlowMultiplier.LiquidMax > 0.0)) ? cFluidElement.FlowL.SI : (cFluidElement.FlowL.SI * aSection.PackingGeometryData.FlowMultiplier.LiquidMax));
							break;
						default:
							num3 = cFluidElement.FlowG.SI;
							num4 = cFluidElement.FlowL.SI;
							break;
						}
						double sI = cFluidElement.RhoG.SI;
						double sI2 = cFluidElement.RhoL.SI;
						double sI3 = cFluidElement.Sigma.SI;
						double sI4 = cFluidElement.EtaG.SI;
						double sI5 = cFluidElement.EtaL.SI;
						cFluidElement = null;
						double num5 = aSection.fluidData.Systemfactor.get_RawValue(UnitType.US);
						PackingType packingType = mdlPackingCalc.Packtxt2PackObject(aSection.PackingGeometryData.PackingType.RawValue);
						double num6 = packingType.Thickness[0];
						double num7 = aSection.GeometryData.Diameter.SI / 1000.0;
						if (packingType.IsRing)
						{
							mdlPackingCalc.FlutCalc(packingType, num6, sI, sI2, num3, num4, num7, sI3, sI5, ref outF, ref outFmax, ref outFkorr, ref outFmaxl, ref outF2, ref outLL);
							mdlPackingCalc.PreDrp(outF2, outFmaxl, packingType.Index, outLL, sI, sI2, sI5, sI4, sI3, outFkorr, ref outDpm, ref outHl);
							outF /= num5;
							outDpm /= num5;
						}
						else if ((packingType.Index == 49) | (packingType.Index == 61))
						{
							double sI6 = aSection.PackingGeometryData.CatalystProperties.Size.SI;
							double sI7 = aSection.PackingGeometryData.CatalystProperties.Porosity.SI;
							double a = sI6 * sI2 / (1.0 - sI7) / sI5;
							double b = (1.0 - sI7) / Math.Pow(sI7, 3.0) / sI6 * 1000.0;
							double num8 = grenzbelastung(a, b) * 3600.0;
							double num9;
							double num10;
							if (packingType.Index == 49)
							{
								num9 = 0.7;
								num10 = 0.5;
							}
							else
							{
								num9 = 0.75;
								num10 = 0.37;
							}
							num8 = num8 * num10 / num9;
							double num11 = Math.PI / 4.0 * Math.Pow(num7, 2.0);
							double gSTR = num3 / num10;
							outLL = num4 / (num11 * sI2);
							double lSTR = ((!(outLL <= num8)) ? ((outLL - num8 * num9) * sI2 * num11) : (outLL * (1.0 - num9) * sI2 * num11));
							mdlPackingCalc.FlutCalc(packingType, num6, sI, sI2, gSTR, lSTR, num7, sI3, sI5, ref outF, ref outFmax, ref outFkorr, ref outFmaxl, ref outF2, ref outLL2);
							outF2 *= num10;
							double num12 = outF / 100.0;
							double fVD = num12 * outFmax / outFkorr;
							mdlPackingCalc.PreDrp(fVD, outFmaxl, packingType.Index, outLL, sI, sI2, sI5, sI4, sI3, outFkorr, ref outDpm, ref outHl);
							string text = "na";
						}
						else
						{
							mdlPackingCalc.FlutCalc(packingType, num6, sI, sI2, num3, num4, num7, sI3, sI5, ref outF, ref outFmax, ref outFkorr, ref outFmaxl, ref outF2, ref outLL);
							mdlPackingCalc.PreDrp(outF2 / outFkorr, outFmaxl, packingType.Index, outLL, sI, sI2, sI5, sI4, sI3, outFkorr, ref outDpm, ref outHl);
						}
						CFluidResultElement cFluidResultElement = aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(anAlignment);
						CFluidResultElement cFluidResultElement2 = cFluidResultElement;
						cFluidResultElement2.Capacity.SI = outF;
						cFluidResultElement2.Capacity.ConstraintValueMaxUs = packingType.MaxCapacity;
						cFluidResultElement2.Capacity.WarnConstraintValueMaxUs = cFluidResultElement2.Capacity.ConstraintValueMaxUs;
						cFluidResultElement2.FFactor.SI = outF2;
						cFluidResultElement2.LiquidLoad.SI = outLL;
						cFluidResultElement2.PressureDrop.SI = outDpm;
						cFluidResultElement2.PressureDrop.ConstraintValueMaxUs = packingType.MaxPressureDropSi / cFluidResultElement2.PressureDrop.conversionFactorToSI;
						cFluidResultElement2.PressureDrop.WarnConstraintValueMaxUs = cFluidResultElement2.PressureDrop.ConstraintValueMaxUs;
						cFluidResultElement2.HoldUp.SI = outHl;
						cFluidResultElement2.FlowParameter.SI = num4 / num3 * Math.Sqrt(sI / sI2);
						cFluidResultElement2 = null;
						double sI8 = aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaTop).HoldUp.SI;
						double sI9 = aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaBottom).HoldUp.SI;
						aSection.CalculatedResult.get_ResCase(aCase).AverageHoldup.SI = (sI8 + sI9) / 2.0 * 100.0;
						double sI10 = aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.SI;
						double sI11 = aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop.SI;
						double sI12 = (sI10 + sI11) / 2.0 * aSection.height.SI;
						aSection.CalculatedResult.get_ResCase(aCase).PressureDrop.SI = sI12;
						if (aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.IsExceeded | aSection.CalculatedResult.get_ResCase(aCase).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop.IsExceeded)
						{
							aSection.CalculatedResult.get_ResCase(aCase).PressureDrop.ValueIsNA = true;
						}
						else
						{
							aSection.CalculatedResult.get_ResCase(aCase).PressureDrop.ValueIsNA = false;
						}
						double num13 = Math.Pow(num7, 2.0) * Math.PI / 4.0 * aSection.height.SI;
						int num14 = mdlPackingCalc.MatpackIndex(rawValue);
						switch (packingType.Index)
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
						case 18:
						case 19:
						case 24:
						case 29:
						case 30:
						case 41:
						case 42:
						case 45:
						case 47:
						case 60:
						case 67:
						case 68:
						case 69:
						case 72:
						case 73:
						case 74:
						case 75:
						case 76:
						case 77:
						case 78:
						case 79:
							num15 = num13 * packingType.WeightFactor * (num6 / 1000.0) * mdlPackingCalc.rho_mat_pack[num14] * 1000.0;
							break;
						case 15:
						case 16:
						case 17:
						case 20:
						case 21:
						case 22:
						case 34:
						case 48:
							num15 = num13 * packingType.WeightFactor * mdlPackingCalc.rho_mat_pack[num14];
							break;
						case 23:
						case 28:
						case 32:
						case 33:
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
						case 40:
						case 43:
						case 46:
						case 50:
						case 51:
						case 52:
						case 53:
						case 54:
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
						case 62:
						case 63:
						case 64:
						case 65:
						case 66:
						case 70:
						case 71:
						case 80:
							num15 = num13 * packingType.WeightVolume;
							break;
						case 25:
						case 26:
						case 27:
						case 31:
						case 44:
							num15 = num13 * (num6 / packingType.Thickness[0]) * packingType.WeightVolume;
							break;
						case 49:
							num15 = (packingType.WeightFactor * mdlPackingCalc.rho_mat_pack[num14] + 264.0) * num13;
							break;
						case 61:
							num15 = (packingType.WeightFactor * mdlPackingCalc.rho_mat_pack[num14] + 360.0) * num13;
							break;
						}
						num15 = mdlSupport.Max(1.0, num15);
						aSection.CalculatedResult.Weight.SI = num15;
						flag = true;
						goto end_IL_0000;
					}
					case 2374:
						num = -1;
						switch (num2)
						{
						case 2:
							flag = false;
							modErrorHandling.ShowErrorMessage(Information.Err().Number, Information.Err().Source + ",Sulcol_Globals.CalculatePackingCase", Information.Err().Description);
							goto end_IL_0000;
						}
						break;
					}
					goto IL_0980;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 2374;
					continue;
				}
				break;
				IL_0980:
				throw ProjectData.CreateProjectError(-2146828237);
			}
			bool result = flag;
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		public static double ValveLift_TrayThickeness_UnitConversion(string tmpValveType, double dblValveLift, short tmpUnitConversionType)
		{
			double num = 25.4;
			double num2 = 0.03937008;
			double result = default(double);
			switch (tmpValveType)
			{
			case "BDH":
			case "BDP":
			case "SVG":
			case "LVG":
			case "RV-1":
			case "RC-1":
			case "RC-4":
			case "RV-4":
			case "SNAP-IN":
				if (dblValveLift == 0.25)
				{
					result = 6.4;
					break;
				}
				if (dblValveLift == 0.3125)
				{
					result = 7.9;
					break;
				}
				if (dblValveLift == 0.375)
				{
					result = 9.5;
					break;
				}
				if (dblValveLift == 0.4375)
				{
					result = 11.1;
					break;
				}
				if (dblValveLift == 0.4724)
				{
					result = 12.0;
					break;
				}
				if (dblValveLift == 0.5)
				{
					result = 12.7;
					break;
				}
				if (dblValveLift == 0.5625)
				{
					result = 14.3;
					break;
				}
				if (dblValveLift == 6.4)
				{
					result = 0.25;
					break;
				}
				if (dblValveLift == 7.9)
				{
					result = 0.3125;
					break;
				}
				if (dblValveLift == 9.5)
				{
					result = 0.375;
					break;
				}
				if (dblValveLift == 11.1)
				{
					result = 0.4375;
					break;
				}
				if (dblValveLift == 12.0)
				{
					result = 0.4724;
					break;
				}
				if (dblValveLift == 12.7)
				{
					result = 0.5;
					break;
				}
				if (dblValveLift == 14.3)
				{
					result = 0.5625;
					break;
				}
				if (tmpUnitConversionType == 2)
				{
					result = dblValveLift * 1E+17 * num / 1E+17;
				}
				if (tmpUnitConversionType == 1)
				{
					result = dblValveLift * 1E+17 * num2 / 1E+17;
				}
				break;
			case "MVG":
			case "MVGT":
				if (dblValveLift == 0.25)
				{
					result = 6.4;
					break;
				}
				if (dblValveLift == 0.3125)
				{
					result = 7.9;
					break;
				}
				if (dblValveLift == 6.4)
				{
					result = 0.25;
					break;
				}
				if (dblValveLift == 7.9)
				{
					result = 0.3125;
					break;
				}
				if (tmpUnitConversionType == 2)
				{
					result = dblValveLift * 1E+17 * num / 1E+17;
				}
				if (tmpUnitConversionType == 1)
				{
					result = dblValveLift * 1E+17 * num2 / 1E+17;
				}
				break;
			case "MMVG":
				if (dblValveLift == 0.2031)
				{
					result = 5.2;
					break;
				}
				if (dblValveLift == 0.2343)
				{
					result = 6.0;
					break;
				}
				if (dblValveLift == 5.2)
				{
					result = 0.2031;
					break;
				}
				if (dblValveLift == 6.0)
				{
					result = 0.2343;
					break;
				}
				if (tmpUnitConversionType == 2)
				{
					result = dblValveLift * 1E+17 * num / 1E+17;
				}
				if (tmpUnitConversionType == 1)
				{
					result = dblValveLift * 1E+17 * num2 / 1E+17;
				}
				break;
			case "SIEVE":
				if (dblValveLift == 3.0)
				{
					result = 0.11811;
					break;
				}
				if (dblValveLift == 4.0)
				{
					result = 0.15748;
					break;
				}
				if (dblValveLift == 5.0)
				{
					result = 0.19685;
					break;
				}
				if (dblValveLift == 6.0)
				{
					result = 0.23622;
					break;
				}
				if (dblValveLift == 8.0)
				{
					result = 0.31496;
					break;
				}
				if (dblValveLift == 10.0)
				{
					result = 0.3937;
					break;
				}
				if (dblValveLift == 12.0)
				{
					result = 0.47244;
					break;
				}
				if (dblValveLift == 12.7)
				{
					result = 0.5;
					break;
				}
				if (dblValveLift == 13.0)
				{
					result = 0.51181;
					break;
				}
				if (dblValveLift == 14.0)
				{
					result = 0.55118;
					break;
				}
				if (dblValveLift == 16.0)
				{
					result = 0.62992;
					break;
				}
				if (dblValveLift == 18.0)
				{
					result = 0.70866;
					break;
				}
				if (dblValveLift == 20.0)
				{
					result = 0.7874;
					break;
				}
				if (dblValveLift == 22.0)
				{
					result = 0.86614;
					break;
				}
				if (dblValveLift == 24.0)
				{
					result = 0.94488;
					break;
				}
				if (dblValveLift == 25.0)
				{
					result = 0.98425;
					break;
				}
				if (dblValveLift == 25.4)
				{
					result = 1.0;
					break;
				}
				if (tmpUnitConversionType == 2)
				{
					result = dblValveLift * 1E+17 * num / 1E+17;
				}
				if (tmpUnitConversionType == 1)
				{
					result = dblValveLift * 1E+17 * num2 / 1E+17;
				}
				break;
			case "BUBCAP":
				if (dblValveLift == 3.0)
				{
					result = 76.2;
				}
				else if (dblValveLift == 4.0)
				{
					result = 101.6;
				}
				else if (dblValveLift == 6.0)
				{
					result = 152.4;
				}
				else if (dblValveLift == 76.2)
				{
					result = 3.0;
				}
				else if (dblValveLift == 101.6)
				{
					result = 4.0;
				}
				else if (dblValveLift == 152.4)
				{
					result = 6.0;
				}
				break;
			}
			return result;
		}

		private static double grenzbelastung(double a, double b)
		{
			double num = 9.81 * a / (160.0 * b);
			double num3;
			do
			{
				double num2 = num;
				num3 = (160.0 * num2 / a + 3.1 / Math.Pow(a, 0.1) * Math.Pow(num2, 1.9)) * b - 9.81;
				double num4 = (160.0 / a + 5.89 / Math.Pow(a, 0.1) * Math.Pow(num2, 0.9)) * b;
				num = (num2 * num4 - num3) / num4;
			}
			while (!(Math.Abs(num3) < 1E-06));
			return num;
		}

		public static void ShowHelp(string aTopicTitle)
		{
			if (string.IsNullOrEmpty(FormAccess.FormMain().Helpfile))
			{
				modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Unable to display Help Contents. There is no Help associated with this project. It's a prototype");
			}
			else
			{
				Help.ShowHelp(FormAccess.FormMain(), FormAccess.FormMain().Helpfile, HelpNavigator.KeywordIndex, aTopicTitle);
			}
		}

		public static string GetListItemText(ListBox aListBox, float Y)
		{
			Y += 7f;
			checked
			{
				int num = (int)Math.Round((float)aListBox.TopIndex + Y / (float)aListBox.ItemHeight);
				try
				{
					return Support.GetItemString(aListBox, num - 1);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					string empty = string.Empty;
					ProjectData.ClearProjectError();
					return empty;
				}
			}
		}

		public static string GetEnumDescription(Enum aValue)
		{
			string text = string.Empty;
			FieldInfo field = aValue.GetType().GetField(aValue.ToString());
			if (field != null)
			{
				DescriptionAttribute[] array = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
				if (array.Length > 0)
				{
					text = array[0].Description;
				}
			}
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
			{
				text = aValue.ToString();
			}
			return text;
		}

		private static void CalculateSpoutAreas(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			if (trayGeometryData == null || trayGeometryData.SpoutFluidElement == null)
			{
				return;
			}
			CTrayCase spoutTrayCase = aSection.SpoutTrayCase;
			if (spoutTrayCase != null)
			{
				double num;
				if (trayGeometryData.calculateMaxSpoutVelocity)
				{
					num = trayGeometryData.DCSpoutArea.get_RawValue(UnitType.US);
					trayGeometryData.MaxSpoutVelocity.set_RawValue(UnitType.US, spoutTrayCase.liquidFlow.get_RawValue(UnitType.US) / spoutTrayCase.fluidElement.RhoL.get_RawValue(UnitType.US) / 3600.0 / num);
					trayGeometryData.calculateMaxSpoutVelocity = false;
				}
				else
				{
					num = spoutTrayCase.liquidFlow.get_RawValue(UnitType.US) / spoutTrayCase.fluidElement.RhoL.get_RawValue(UnitType.US) / 3600.0 / trayGeometryData.MaxSpoutVelocity.get_RawValue(UnitType.US);
					trayGeometryData.DCSpoutArea.set_RawValue(UnitType.US, num);
				}
				switch (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
					trayGeometryData.DCSpoutAreaSide.set_RawValue(UnitType.US, num);
					trayGeometryData.DCSpoutAreaCenter.set_RawValue(UnitType.US, 0.0);
					trayGeometryData.DCSpoutAreaOffCenter.set_RawValue(UnitType.US, 0.0);
					break;
				case 2:
					trayGeometryData.DCSpoutAreaSide.set_RawValue(UnitType.US, num / 2.0);
					trayGeometryData.DCSpoutAreaCenter.set_RawValue(UnitType.US, num);
					trayGeometryData.DCSpoutAreaOffCenter.set_RawValue(UnitType.US, 0.0);
					break;
				case 3:
				{
					double num2 = ((!(trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.get_RawValue(UnitType.US) > 0.0)) ? trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirLength.get_RawValue(UnitType.US) : trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.get_RawValue(UnitType.US));
					double num5 = ((!(trayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.get_RawValue(UnitType.US) > 0.0)) ? trayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.get_RawValue(UnitType.US) : trayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.get_RawValue(UnitType.US));
					double num4 = num5 + 2.0 * num2;
					trayGeometryData.DCSpoutAreaSide.set_RawValue(UnitType.US, num / num4 * num2);
					trayGeometryData.DCSpoutAreaCenter.set_RawValue(UnitType.US, 0.0);
					trayGeometryData.DCSpoutAreaOffCenter.set_RawValue(UnitType.US, num / num4 * (num5 + num2));
					break;
				}
				case 4:
				{
					double num2 = ((!(trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.get_RawValue(UnitType.US) > 0.0)) ? trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirLength.get_RawValue(UnitType.US) : trayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirPicketing.get_RawValue(UnitType.US));
					double num3 = ((!(trayGeometryData.get_downcomer(eDowncomerSide.dcsCenter).OutletWeirPicketing.get_RawValue(UnitType.US) > 0.0)) ? trayGeometryData.get_downcomer(eDowncomerSide.dcsCenter).OutletWeirLength.get_RawValue(UnitType.US) : trayGeometryData.get_downcomer(eDowncomerSide.dcsCenter).OutletWeirPicketing.get_RawValue(UnitType.US));
					double num4 = num3 + 2.0 * num2;
					trayGeometryData.DCSpoutAreaSide.set_RawValue(UnitType.US, num / num4 * num2);
					trayGeometryData.DCSpoutAreaCenter.set_RawValue(UnitType.US, num / num4 * num3);
					trayGeometryData.DCSpoutAreaOffCenter.set_RawValue(UnitType.US, num / 2.0);
					break;
				}
				}
			}
		}

		private static void CalcWeirLengths(CSection aSection)
		{
			if (aSection.TrayGeometryData != null)
			{
				short num = aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
				aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsSide).OutletWeirLength.US = GetWeirlength("Side", aSection.TrayGeometryData);
				if (num == 2 || num == 4)
				{
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsCenter).OutletWeirLength.US = GetWeirlength("Center", aSection.TrayGeometryData);
				}
				else
				{
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsCenter).OutletWeirLength.US = 0.0;
				}
				if (num == 3 || num == 4)
				{
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.US = GetWeirlength("Inboard", aSection.TrayGeometryData);
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard.US = GetWeirlength("Outboard", aSection.TrayGeometryData);
				}
				else
				{
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.US = 0.0;
					aSection.TrayGeometryData.get_downcomer(eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard.US = 0.0;
				}
			}
		}

		public static double GetWeirlength(string aType, CTrayGeometry aTrayGeometry, UnitType aUnitType = UnitType.US)
		{
			CTrayGeometry cTrayGeometry = aTrayGeometry;
			double aDistanceFromWall = default(double);
			if (cTrayGeometry.zBar.ZBarSet.RawValue)
			{
				switch (aType)
				{
				case "Side":
					aDistanceFromWall = cTrayGeometry.zBar.get_OldDCTopWidth(aType).get_RawValue(aUnitType);
					break;
				case "Center":
					aDistanceFromWall = cTrayGeometry.Diameter.get_RawValue(aUnitType) / 2.0 - cTrayGeometry.zBar.get_OldDCTopWidth(aType).get_RawValue(aUnitType) / 2.0;
					break;
				case "Inboard":
					aDistanceFromWall = cTrayGeometry.zBar.OldDCCenterLineToWall.get_RawValue(aUnitType) + cTrayGeometry.zBar.get_OldDCTopWidth(aType).get_RawValue(aUnitType) / 2.0;
					break;
				case "Outboard":
					aDistanceFromWall = cTrayGeometry.zBar.OldDCCenterLineToWall.get_RawValue(aUnitType) - cTrayGeometry.zBar.get_OldDCTopWidth(aType).get_RawValue(aUnitType) / 2.0;
					break;
				}
			}
			else
			{
				switch (aType)
				{
				case "Side":
					aDistanceFromWall = cTrayGeometry.get_downcomer(eDowncomerSide.dcsSide).TopWidth.get_RawValue(aUnitType);
					break;
				case "Center":
					aDistanceFromWall = cTrayGeometry.Diameter.get_RawValue(aUnitType) / 2.0 - cTrayGeometry.get_downcomer(eDowncomerSide.dcsCenter).TopWidth.get_RawValue(aUnitType) / 2.0;
					break;
				case "Inboard":
					aDistanceFromWall = cTrayGeometry.OffCenterDistanceTop.get_RawValue(aUnitType) + cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(aUnitType) / 2.0;
					break;
				case "Outboard":
					aDistanceFromWall = cTrayGeometry.OffCenterDistanceTop.get_RawValue(aUnitType) - cTrayGeometry.get_downcomer(eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(aUnitType) / 2.0;
					break;
				}
			}
			double num = mdlMath.ChordLength(cTrayGeometry.Diameter.get_RawValue(aUnitType) / 2.0, aDistanceFromWall);
			double num3;
			if (cTrayGeometry.zBar.ZBarSet.RawValue)
			{
				double num2 = 2.0 * (cTrayGeometry.zBar.get_A(aType).get_RawValue(aUnitType) + cTrayGeometry.zBar.get_B(aType).get_RawValue(aUnitType)) + cTrayGeometry.zBar.get_C(aType).get_RawValue(aUnitType);
				num3 = 0.15 * num + 0.85 * num2;
			}
			else
			{
				num3 = num;
			}
			if ((Operators.CompareString(cTrayGeometry.WeirType.RawValue, "Stepped", TextCompare: false) == 0) & (Operators.CompareString(aType, "Side", TextCompare: false) == 0))
			{
				num3 = ((!cTrayGeometry.zBar.ZBarSet.RawValue) ? (num3 * 1.25) : (num3 + 0.25 * cTrayGeometry.zBar.get_C(aType).get_RawValue(aUnitType)));
			}
			if (Operators.CompareString(aType, "Center", TextCompare: false) == 0)
			{
				num3 = 2.0 * num3;
			}
			cTrayGeometry = null;
			return num3;
		}

		public static double GetDefaultRatioHeavyValves(string aTrayType)
		{
			switch (aTrayType.Substring(0, 3))
			{
			case "BDH":
			case "BDP":
				return 75.0;
			case "RC-":
				return 0.0;
			case "RV-":
				return 50.0;
			default:
			{
				double result = default(double);
				return result;
			}
			}
		}

		public static double GetDefaultValveThicknessLightSI(string aTrayType)
		{
			string left = aTrayType.Substring(0, 3);
			if (Operators.CompareString(left, "RC-", TextCompare: false) == 0)
			{
				return 1.5;
			}
			return 1.5;
		}

		public static double GetDefaultValveThicknessHeavySI(string aTrayType)
		{
			string left = aTrayType.Substring(0, 3);
			if (Operators.CompareString(left, "RC-", TextCompare: false) == 0)
			{
				return 1.5;
			}
			return 2.0;
		}
	}
}
