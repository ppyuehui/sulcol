using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MSXML2;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	internal class ShellCalculator : IDisposable
	{
		[Serializable]
		public class ShellCallerClass : MarshalByRefObject
		{
			private string mInput;

			private StringBuilder mOutputBuffer;

			private int mBuffersize;

			private int mSuccessCode;

			internal int Successcode => mSuccessCode;

			public StringBuilder Outputbuffer => mOutputBuffer;

			public void Init(string aInput, ref StringBuilder aOutputBuffer, int aBuffersize)
			{
				mInput = aInput;
				mOutputBuffer = aOutputBuffer;
				mBuffersize = aBuffersize;
			}

			public void DoWork()
			{
				mSuccessCode = st_calc_cs(mInput, ref mOutputBuffer, mBuffersize);
			}
		}

		public interface IElementWithId
		{
			int Id { get; set; }
		}

		[DebuggerDisplay("{Name}")]
		internal class TrayPanelThickness : IElementWithId
		{
			private int mId;

			public string Name;

			public double Thickness;

			public int Id
			{
				get
				{
					return mId;
				}
				set
				{
					mId = value;
				}
			}

			public override string ToString()
			{
				return Name;
			}
		}

		internal class Valve : IElementWithId
		{
			private int mId;

			public string Name;

			public string Type;

			public TrayPanelThickness TrayPanelThickness;

			public TrayPanelThickness CapThickness;

			public double LegLength;

			public int Id
			{
				get
				{
					return mId;
				}
				set
				{
					mId = value;
				}
			}

			public override string ToString()
			{
				return Name;
			}
		}

		internal class ValveList : List<Valve>
		{
			internal Valve BestMatchingValve(string aName, double aTpt, double aLegLength, double aCapThickness)
			{
				double num = 999999999.0;
				Valve result = null;
				ValveList valveList = ValvesListForValvename(aName);
				foreach (Valve item in valveList)
				{
					double num2 = Math.Abs(aTpt - item.TrayPanelThickness.Thickness) * 10.0;
					double num3 = Math.Abs(aLegLength - item.LegLength) * 0.2;
					double num4 = ((!(aCapThickness <= 0.0) && item.CapThickness != null) ? (Math.Abs(aCapThickness - item.CapThickness.Thickness) * 1.0) : 0.0);
					double num5 = num2 * num2 + num3 * num3 + num4 * num4;
					if (num > num5)
					{
						num = num5;
						result = item;
					}
				}
				return result;
			}

			internal Valve ValveFromId(int aId)
			{
				if (Count == 0)
				{
					return null;
				}
				Valve valve = null;
				Enumerator enumerator = GetEnumerator();
				bool flag = false;
				while (enumerator.MoveNext() && !flag)
				{
					Valve current = enumerator.Current;
					if (current.Id == aId)
					{
						valve = current;
						flag = true;
					}
				}
				if (valve == null)
				{
					throw new ApplicationException($"Valve with ID {aId} not found in ValveFromId.");
				}
				return valve;
			}

			internal List<TrayPanelThickness> SupportedThicknessesForValvenameAndLeglength(string aValvename, double aLeglength)
			{
				List<TrayPanelThickness> list = new List<TrayPanelThickness>();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (Operators.CompareString(current.Name, aValvename, TextCompare: false) == 0 && current.LegLength == aLeglength && !list.Contains(current.TrayPanelThickness))
					{
						list.Add(current.TrayPanelThickness);
					}
				}
				return list;
			}

			internal List<double> SupportedLeglengths()
			{
				List<double> list = new List<double>();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (current.LegLength > 0.0 && !list.Contains(current.LegLength))
					{
						list.Add(current.LegLength);
					}
				}
				return list;
			}

			internal List<double> SupportedLeglengthsForValvename(string aValvename)
			{
				List<double> list = new List<double>();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (current.LegLength > 0.0 && Operators.CompareString(current.Name, aValvename, TextCompare: false) == 0 && !list.Contains(current.LegLength))
					{
						list.Add(current.LegLength);
					}
				}
				return list;
			}

			internal List<double> NotSupportedLeglengthsForValvename(string aValvename)
			{
				List<double> list = SupportedLeglengths();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (current.LegLength > 0.0 && Operators.CompareString(current.Name, aValvename, TextCompare: false) == 0)
					{
						list.Remove(current.LegLength);
					}
				}
				return list;
			}

			internal ValveList ValvesListForValvename(string aValvename)
			{
				ValveList valveList = new ValveList();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (Operators.CompareString(current.Name, aValvename, TextCompare: false) == 0)
					{
						valveList.Add(current);
					}
				}
				return valveList;
			}

			internal List<string> SupportedistinctValveNames()
			{
				List<string> list = new List<string>();
				Enumerator enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					Valve current = enumerator.Current;
					if (!list.Contains(current.Name))
					{
						list.Add(current.Name);
					}
				}
				return list;
			}
		}

		private const short mP2Cversion = 7;

		private const int SHELLTECH_CALL_TIMED_OUT = -12345;

		private const int SHELLTECH_CALL_BLOCKED = -54321;

		private static bool mShelltechBlocked;

		private bool mShellTechInitialised;

		private bool mInputDirty;

		private string mShellTechError;

		private readonly DOMDocument30 mInputDom;

		private readonly DOMDocument30 mOutputDom;

		private IXMLDOMElement mDOMcolumn;

		private IXMLDOMNode mDOMstream;

		private static readonly List<TrayPanelThickness> mTrayPanelThicknesses = new List<TrayPanelThickness>();

		private static readonly ValveList mValves = new ValveList();

		private readonly List<string> mErrors;

		private readonly List<string> mWarnings;

		private readonly List<string> mNotes;

		private readonly List<string> mDiagnostics;

		private readonly List<int> mBoxcounts;

		private CTrayCase mCurrentTrayCase;

		private CTrayCase mDesignTrayCase;

		private static int callCounter = 0;

		private bool mPreviousBoxcountStillValid;

		private bool disposedValue;

		private bool OutputOk => string.IsNullOrEmpty(mShellTechError);

		public CTrayCase CurrentTrayCase
		{
			get
			{
				return mCurrentTrayCase;
			}
			set
			{
				if (value == null)
				{
					value = mDesignTrayCase;
				}
				mCurrentTrayCase = value;
			}
		}

		public CTrayCase DesignTrayCase
		{
			get
			{
				return mDesignTrayCase;
			}
			set
			{
				if (value == null)
				{
					value = mCurrentTrayCase;
				}
				mDesignTrayCase = value;
			}
		}

		private List<string> Errors => mErrors;

		private List<string> Warnings => mWarnings;

		private List<string> Diagnostics => mDiagnostics;

		private List<string> Notes => mNotes;

		private List<int> AllowedBoxCounts => mBoxcounts;

		private bool PreviousBoxcountStillValid => mPreviousBoxcountStillValid;

		private double InSystemFactor
		{
			get
			{
				return GetInputNumber("foam_factor");
			}
			set
			{
				SetInput("foam_factor", value);
			}
		}

		private double InManholeDiameterSi
		{
			get
			{
				return GetInputNumber("mh_diameter") * 1000.0;
			}
			set
			{
				SetInput("mh_diameter", value / 1000.0);
			}
		}

		private double InUsefulCapacityDesignPercent
		{
			get
			{
				return GetInputNumber("pfl_des") * 100.0;
			}
			set
			{
				if (value > 100.0)
				{
					value = 100.0;
				}
				SetInput("pfl_des", value / 100.0);
			}
		}

		private double InMinimalCapacityPercent
		{
			get
			{
				return GetInputNumber("pfl_min") * 100.0;
			}
			set
			{
				SetInput("pfl_min", value / 100.0);
			}
		}

		private double InMaximalCapacityPercent
		{
			get
			{
				return GetInputNumber("pfl_max") * 100.0;
			}
			set
			{
				SetInput("pfl_max", value / 100.0);
			}
		}

		private double InTurnDownDesignPercent
		{
			get
			{
				return GetInputNumber("td_des") * 100.0;
			}
			set
			{
				SetInput("td_des", value / 100.0);
			}
		}

		private double InMinimalTurnDownPercent
		{
			get
			{
				return GetInputNumber("td_min") * 100.0;
			}
			set
			{
				SetInput("td_min", value / 100.0);
			}
		}

		private double InMaximalTurnDownPercent
		{
			get
			{
				return GetInputNumber("td_max") * 100.0;
			}
			set
			{
				SetInput("td_max", value / 100.0);
			}
		}

		private double InEntrainmentDesignPercent
		{
			get
			{
				return GetInputNumber("pent_des") * 100.0;
			}
			set
			{
				SetInput("pent_des", value / 100.0);
			}
		}

		private double InMinimalEntrainmentPercent
		{
			get
			{
				return GetInputNumber("pent_min") * 100.0;
			}
			set
			{
				SetInput("pent_min", value / 100.0);
			}
		}

		private double InMaximalEntrainmentPercent
		{
			get
			{
				return GetInputNumber("pent_max") * 100.0;
			}
			set
			{
				SetInput("pent_max", value / 100.0);
			}
		}

		private double InTrayPressureDropDesignSi
		{
			get
			{
				return GetInputNumber("dptr_des") / 100.0;
			}
			set
			{
				SetInput("dptr_des", value * 100.0);
			}
		}

		private double InMinimalTrayPressureDropSi
		{
			get
			{
				return GetInputNumber("dptr_min") / 100.0;
			}
			set
			{
				SetInput("dbtr_min", value * 100.0);
			}
		}

		private double InMaximalTrayPressureDropSi
		{
			get
			{
				return GetInputNumber("dptr_max") / 100.0;
			}
			set
			{
				SetInput("dbtr_max", value * 100.0);
			}
		}

		private double InTraySpacingSi
		{
			get
			{
				return GetInputNumber("ts_inp") * 1000.0;
			}
			set
			{
				SetInput("ts_inp", Math.Round(value, 0, MidpointRounding.AwayFromZero) / 1000.0);
			}
		}

		private double InMinimalTraySpacingSi
		{
			get
			{
				return GetInputNumber("ts_min") * 1000.0;
			}
			set
			{
				SetInput("ts_min", value / 1000.0);
			}
		}

		private double InMaximalTraySpacingSi
		{
			get
			{
				return GetInputNumber("ts_max") * 1000.0;
			}
			set
			{
				SetInput("ts_max", value / 1000.0);
			}
		}

		private double InGasLoadSi
		{
			get
			{
				return GetInputNumber("mv") * 3600.0;
			}
			set
			{
				SetInput("mv", value / 3600.0);
			}
		}

		private double InLiquidLoadSi
		{
			get
			{
				return GetInputNumber("ml") * 3600.0;
			}
			set
			{
				SetInput("ml", value / 3600.0);
			}
		}

		private double InDensityGasSi
		{
			get
			{
				return GetInputNumber("rhov");
			}
			set
			{
				SetInput("rhov", value);
			}
		}

		private double InDensityLiquidSi
		{
			get
			{
				return GetInputNumber("rhol");
			}
			set
			{
				SetInput("rhol", value);
			}
		}

		private double InViscosityGasSi
		{
			get
			{
				return GetInputNumber("uv") * 1000.0;
			}
			set
			{
				SetInput("uv", value / 1000.0);
			}
		}

		private double InViscosityLiquidSi
		{
			get
			{
				return GetInputNumber("ul") * 1000.0;
			}
			set
			{
				SetInput("ul", value / 1000.0);
			}
		}

		private double InSurfaceTensionSi
		{
			get
			{
				return GetInputNumber("sigma") * 1000.0;
			}
			set
			{
				SetInput("sigma", value / 1000.0);
			}
		}

		private int InValveType
		{
			get
			{
				return checked((int)Math.Round(GetInputNumber("valvetype_inp")));
			}
			set
			{
				SetInput("valvetype_inp", value);
			}
		}

		private string InValveTypeAsString => mValves.ValveFromId(InValveType).Name;

		private double InHoleDiameter
		{
			get
			{
				return GetInputNumber("dhole_inp");
			}
			set
			{
				SetInput("dhole_inp", value);
			}
		}

		private double InNetFreeArea
		{
			get
			{
				return GetInputNumber("nfa_inp");
			}
			set
			{
				SetInput("nfa_inp", value);
			}
		}

		private double InValveLift
		{
			get
			{
				return GetInputNumber("fxv_lift_inp") * 1000.0;
			}
			set
			{
				SetInput("fxv_lift_inp", value / 1000.0);
			}
		}

		private string InTrayType
		{
			get
			{
				int num = checked((int)Math.Round(GetInputNumber("traytype_inp")));
				string empty = string.Empty;
				return num switch
				{
					0 => string.Empty, 
					1 => "CS NORMAL", 
					2 => "CS HIFI", 
					_ => string.Empty, 
				};
			}
			set
			{
				if (Operators.CompareString(value, "CS NORMAL", TextCompare: false) == 0)
				{
					SetInput("traytype_inp", 1.0);
					return;
				}
				if (Operators.CompareString(value, "CS HIFI", TextCompare: false) == 0)
				{
					SetInput("traytype_inp", 2.0);
					return;
				}
				if (Operators.CompareString(value, string.Empty, TextCompare: false) == 0)
				{
					SetInput("traytype_inp", string.Empty);
					return;
				}
				throw new ApplicationException($"Traytype {value} not supported in ShellData.InTrayType");
			}
		}

		private string InSlotType
		{
			get
			{
				int num = checked((int)Math.Round(GetInputNumber("slottype_inp")));
				string empty = string.Empty;
				return num switch
				{
					0 => string.Empty, 
					1 => "Side Slots", 
					2 => "Sealed", 
					_ => string.Empty, 
				};
			}
			set
			{
				if (Operators.CompareString(value, "Side Slots", TextCompare: false) == 0)
				{
					SetInput("slottype_inp", 1.0);
					return;
				}
				if (Operators.CompareString(value, "Sealed", TextCompare: false) == 0)
				{
					SetInput("slottype_inp", 2.0);
					return;
				}
				if (Operators.CompareString(value, string.Empty, TextCompare: false) == 0)
				{
					SetInput("traytype_inp", string.Empty);
					return;
				}
				throw new ApplicationException($"Traytype {value} not supported in ShellData.InTrayType");
			}
		}

		private int InBoxCount
		{
			get
			{
				checked
				{
					if (Operators.CompareString(aTrayType, "CS NORMAL", TextCompare: false) == 0)
					{
						return (int)Math.Round(GetInputNumber("ncs_inp"));
					}
					if (Operators.CompareString(aTrayType, "CS HIFI", TextCompare: false) == 0)
					{
						return (int)Math.Round(GetInputNumber("nhifi_inp"));
					}
					throw new ApplicationException($"Tray type {aTrayType} not supported in ShellTech.InBoxCount(set)");
				}
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0, value.ToString(), string.Empty));
				if (Operators.CompareString(aTrayType, "CS NORMAL", TextCompare: false) == 0)
				{
					SetInput("ncs_inp", aValue);
					return;
				}
				if (Operators.CompareString(aTrayType, "CS HIFI", TextCompare: false) == 0)
				{
					SetInput("nhifi_inp", aValue);
					return;
				}
				throw new ApplicationException($"Tray type {aTrayType} not supported in ShellTech.InBoxCount(get)");
			}
		}

		private double InSectionDiameterSi
		{
			get
			{
				return GetInputNumber("dc_inp") * 1000.0;
			}
			set
			{
				SetInput("dc_inp", value / 1000.0);
			}
		}

		private double InTargetCalmingSectionAreaPercent
		{
			get
			{
				return GetInputNumber("csa_inp") * 100.0;
			}
			set
			{
				SetInput("csa_inp", value / 100.0);
			}
		}

		private int InNumberOfSlots
		{
			get
			{
				return checked((int)Math.Round(GetInputNumber("nslots_inp")));
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0, value.ToString(), string.Empty));
				SetInput("nslots_inp", aValue);
			}
		}

		private double InBottomLengthSi
		{
			get
			{
				return GetInputNumber("csbl_inp") * 1000.0;
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0.0, (value / 1000.0).ToString(), string.Empty));
				SetInput("csbl_inp", aValue);
			}
		}

		private double InSlotHeightSi
		{
			get
			{
				return GetInputNumber("sh_inp") * 1000.0;
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0.0, (value / 1000.0).ToString(), string.Empty));
				SetInput("sh_inp", aValue);
			}
		}

		private double InWeirHeightSi
		{
			get
			{
				return GetInputNumber("hw_inp") * 1000.0;
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value >= 0.0, (value / 1000.0).ToString(), string.Empty));
				SetInput("hw_inp", aValue);
			}
		}

		private double InHeightSi
		{
			get
			{
				return GetInputNumber("csh_inp") * 1000.0;
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0.0, (value / 1000.0).ToString(), string.Empty));
				SetInput("csh_inp", aValue);
			}
		}

		private mdlSulcolGlobals.YesNo InPicketFence
		{
			get
			{
				double inputNumber = GetInputNumber("pckfence_inp");
				double num = inputNumber;
				if (num == 1.0)
				{
					return mdlSulcolGlobals.YesNo.No;
				}
				if (num == 2.0)
				{
					return mdlSulcolGlobals.YesNo.Yes;
				}
				throw new ApplicationException($"In ShellTech.InPicketFence, value {inputNumber} not supported.");
			}
			set
			{
				SetInput("pckfence_inp", (double)value);
			}
		}

		private double InPicketWidthSi
		{
			get
			{
				return GetInputNumber("pckwidth_inp") * 1000.0;
			}
			set
			{
				SetInput("pckwidth_inp", value / 1000.0);
			}
		}

		private double InSlotWidthSi
		{
			get
			{
				return GetInputNumber("sw_inp") * 1000.0;
			}
			set
			{
				SetInput("sw_inp", value / 1000.0);
			}
		}

		private double OutSectionDiameterSi => GetOutputNumber("dc_inp") * 1000.0;

		private string OutTrayType
		{
			get
			{
				int num = checked((int)Math.Round(GetOutputNumber("traytype_inp")));
				string empty = string.Empty;
				return num switch
				{
					1 => "CS NORMAL", 
					2 => "CS HIFI", 
					_ => throw new ApplicationException($"TrayType {num} not recognized in ShellTech.OutTrayType."), 
				};
			}
		}

		private string OutSlotType
		{
			get
			{
				int num = checked((int)Math.Round(GetOutputNumber("slottype_inp")));
				string empty = string.Empty;
				switch (num)
				{
				case 2:
					return "Sealed";
				case 0:
				case 1:
					return "Side Slots";
				default:
					throw new ApplicationException($"slotType {num} not recognized in ShellTech.OutSlotType.");
				}
			}
		}

		private double OutSlotHeightSi
		{
			get
			{
				return GetOutputNumber("sh_inp") * 1000.0;
			}
			set
			{
				string aValue = Conversions.ToString(Interaction.IIf(value > 0.0, (value / 1000.0).ToString(), string.Empty));
				SetInput("sh_inp", aValue);
			}
		}

		private double OutBottomWidthActualSi
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				double num;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					num = GetOutputNumber("cs_bw") * 1000.0;
				}
				else
				{
					if (Operators.CompareString(left, "CS HIFI", TextCompare: false) != 0)
					{
						throw new ApplicationException($"In Shelltech.OutBottonWidthActualSi, TrayType {outTrayType} is not supported");
					}
					num = GetOutputNumber("hifibw_act") * 1000.0;
				}
				if (num <= 0.0)
				{
					num = OutBottomWidthInputSi;
				}
				return num;
			}
		}

		private double OutSpoutAreaSi
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					return GetOutputNumber("ascs_act");
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return GetOutputNumber("ashifi_act");
				}
				throw new ApplicationException($"In Shelltech.OutSpoutAreaSi, TrayType {outTrayType} is not supported");
			}
		}

		private double OutUsefulCapacityPercent => GetOutputNumber("pflv_sd_act") * 100.0;

		private double OutHydraulicFloodPercent => GetOutputNumber("phyf_act") * 100.0;

		private double OutSystemLimitPercent => GetOutputNumber("frisyslim_act") * 100.0;

		private double OutWeirLengthSi
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					return GetOutputNumber("lwcs_act") * 1000.0;
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return GetOutputNumber("lwhifi_act") * 1000.0;
				}
				throw new ApplicationException($"In Shelltech.OutWeirLengthSi, TrayType {outTrayType} is not supported");
			}
		}

		private double OutDryDropPaSi => GetOutputNumber("dpdry_act");

		public double OutTrayPressureDropSi => GetOutputNumber("dptr_nohead_act") / 100.0;

		private double OutFlowParameter => GetOutputNumber("sd_phi");

		private double OutFrothBackupPercent => GetOutputNumber("pbufr_act") * 100.0;

		private double OutSlotPressureDropMbar => GetOutputNumber("dpud_act") / 100.0;

		private double OutDcFloodPercent => GetOutputNumber("pudc_act") * 100.0;

		private double OutDcVelocitySi => GetOutputNumber("udc_act");

		private double OutMaxDcVelocitySi => GetOutputNumber("udcmax_des");

		private double OutFlowPathLengthSi => GetOutputNumber("fplhifi_act") * 1000.0;

		private double OutClearLiquidHeightSi => GetOutputNumber("hl_act") * 1000.0;

		private double OutRelativeFrothDensity => GetOutputNumber("epsilonl_act");

		private double OutFrothHeightSi
		{
			get
			{
				double outRelativeFrothDensity = OutRelativeFrothDensity;
				if (outRelativeFrothDensity == 0.0)
				{
					return 0.0;
				}
				return OutClearLiquidHeightSi / outRelativeFrothDensity;
			}
		}

		private double OutTopVelocitySi => GetOutputNumber("udc_act");

		private double OutLiquidBackupPercent => GetOutputNumber("pbu_act") * 100.0;

		private double OutDcClearLiquidHeight => OutLiquidBackupPercent / 100.0 * InHeightSi;

		private double OutNetFreeArea => GetOutputNumber("nfa_inp");

		private double OutOpenAreaPercentSCT => OutOpenAreaPercentShell / (1.0 - OutActualCsaPercent / 100.0);

		private double OutOpenAreaPercentShell => 100.0 * GetOutputNumber("nfa_inp");

		private int OutOpenings => checked((int)Math.Round(GetOutputNumber("nperf_act")));

		private double OutActualCsaPercent
		{
			get
			{
				double num = GetOutputNumber("csa_act") * 100.0;
				if (num <= 0.0)
				{
					num = OutTargetCsaPercent;
				}
				return num;
			}
		}

		private double OutTargetCsaPercent => GetOutputNumber("csa_inp") * 100.0;

		private double OutBottomToTopAreaRatio
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					return OutBottomWidthActualSi * OutBottomLengthSi * (double)OutBoxCount / (OutActualCsaPercent / 100.0 * mdlMath.CircleArea(OutSectionDiameterSi / 2.0));
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return OutBottomWidthActualSi / OutTopWidthInputSi;
				}
				throw new ApplicationException($"In Shelltech.OutBottomToTopAreaRatio, TrayType {outTrayType} is not supported");
			}
		}

		private double OutBottomVelocitySi => OutTopVelocitySi * OutBottomToTopAreaRatio;

		private double OutChokingFloodPercent => GetOutputNumber("pflch_act") * 100.0;

		private double OutActiveArea => GetOutputNumber("ac_act") * (1.0 - OutActualCsaPercent / 100.0);

		private double OutExitVelocityHSi => GetOutputNumber("vssp1_act");

		private double OutExitVelocityVSi => GetOutputNumber("vssp2_act");

		private double OutDCExitVelocitySi
		{
			get
			{
				string outTrayType = OutTrayType;
				string outSlotType = OutSlotType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					if (Operators.CompareString(outSlotType, "Side Slots", TextCompare: false) == 0)
					{
						return OutDcTopVelocitySi;
					}
					return Math.Max(OutExitVelocityHSi, OutExitVelocityVSi);
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return OutDcTopVelocitySi;
				}
				throw new ApplicationException($"In Shelltech.OutDcExitVelocitySi, TrayType {outTrayType} is not supported");
			}
		}

		private double OutDcTopVelocitySi
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					return GetOutputNumber("vscs_act");
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return GetOutputNumber("vshifi_act");
				}
				throw new ApplicationException($"In Shelltech.OutDcTopVelocitySi, TrayType {outTrayType} is not supported");
			}
		}

		private int OutBoxCount
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				checked
				{
					if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
					{
						return (int)Math.Round(GetOutputNumber("ncs_inp"));
					}
					if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
					{
						return (int)Math.Round(GetOutputNumber("nhifi_inp"));
					}
					int result = default(int);
					return result;
				}
			}
		}

		private double OutTopWidthInputSi
		{
			get
			{
				string outTrayType = OutTrayType;
				string left = outTrayType;
				if (Operators.CompareString(left, "CS NORMAL", TextCompare: false) == 0)
				{
					return GetOutputNumber("cstw_inp") * 1000.0;
				}
				if (Operators.CompareString(left, "CS HIFI", TextCompare: false) == 0)
				{
					return GetOutputNumber("hifitw_inp") * 1000.0;
				}
				throw new ApplicationException($"Tray type {outTrayType} not supported in ShellTech.OutTopWidth");
			}
		}

		private int OutNumberOfSlots
		{
			get
			{
				checked
				{
					int num = (int)Math.Round(GetOutputNumber("nslots_inp"));
					if (num == 0)
					{
						num = (int)Math.Round(GetOutputNumber("nslots_max"));
					}
					return num;
				}
			}
		}

		private double OutTopLengthSi => GetOutputNumber("cstl_inp") * 1000.0;

		private double OutBottomWidthInputSi => GetOutputNumber("csbw_inp") * 1000.0;

		private double OutBottomLengthSi => GetOutputNumber("csbl_inp") * 1000.0;

		private double OutWeirHeightSi => GetOutputNumber("hw_inp") * 1000.0;

		private double OutHeightSi => GetOutputNumber("csh_inp") * 1000.0;

		private double OutPanelWidthSi => GetOutputNumber("cspanelwidth_max") * 1000.0;

		private double OutWeirloadingSi => mCurrentTrayCase.LiquidFlowInM3PerH / (OutWeirLengthSi / 1000.0);

		private string OutValveType => mValves.ValveFromId(checked((int)Math.Round(GetOutputNumber("valvetype_inp")))).Name;

		private double OutHfToTsRatioPercent => OutClearLiquidHeightSi / OutRelativeFrothDensity / InTraySpacingSi * 100.0;

		public static ValveList AllValves => mValves;

		private bool IsSieve()
		{
			mValves.ValveFromId(InValveType).Type = "S";
			bool result = default(bool);
			return result;
		}

		private bool IsXVG()
		{
			mValves.ValveFromId(InValveType).Type = "VG";
			bool result = default(bool);
			return result;
		}

		private bool IsMovingValve()
		{
			mValves.ValveFromId(InValveType).Type = "MV";
			bool result = default(bool);
			return result;
		}

		private IXMLDOMElement GetFirstXmlOuputChild(string aRoot)
		{
			return (IXMLDOMElement)mOutputDom.selectSingleNode(aRoot).firstChild;
		}

		private void SetInput(string aItemName, double aValue)
		{
			SetInput(aItemName, aValue.ToString(CultureInfo.InvariantCulture));
		}

		private void SetInput(string aItemName, string aValue)
		{
			string empty = string.Empty;
			try
			{
				empty = mDOMcolumn.selectSingleNode("//" + aItemName).text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text = $"The item {aItemName} does not exist in the ShellTech input DOM";
				ProjectData.ClearProjectError();
				return;
			}
			if (Operators.CompareString(empty, aValue, TextCompare: false) != 0)
			{
				mInputDirty = true;
				mDOMcolumn.selectSingleNode("//" + aItemName).text = aValue;
			}
		}

		private double GetInputNumber(string aItemName)
		{
			return GetNumberFromDom(mInputDom, aItemName);
		}

		private double GetOutputNumber(string aItemName)
		{
			if (!string.IsNullOrEmpty(mShellTechError))
			{
				return -1.0;
			}
			return GetNumberFromDom(mOutputDom, aItemName);
		}

		private double GetNumberFromDom(DOMDocument30 aXmlDom, string aItemName)
		{
			double result = 0.0;
			try
			{
				if (mShellTechInitialised)
				{
					string text = aXmlDom.selectSingleNode("//" + aItemName).text;
					if (mdlSupport.IsReallyNumeric(text))
					{
						result = double.Parse(text);
						return result;
					}
					if (!string.IsNullOrEmpty(text))
					{
						return result;
					}
					return result;
				}
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
				return result;
			}
		}

		private string GetOutputString(string aItemName)
		{
			if (string.IsNullOrEmpty(mShellTechError))
			{
				return GetStringFromDom(mOutputDom, aItemName);
			}
			return string.Empty;
		}

		private string GetInputString(string aItemName)
		{
			return GetStringFromDom(mInputDom, aItemName);
		}

		private string GetStringFromDom(DOMDocument30 aXmlDom, string aItemName)
		{
			string empty = string.Empty;
			try
			{
				if (mShellTechInitialised)
				{
					return aXmlDom.selectSingleNode("//" + aItemName).text;
				}
				return string.Empty;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				empty = "";
				ProjectData.ClearProjectError();
				return empty;
			}
		}

		[DllImport("ShellTech.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int st_init();

		[DllImport("ShellTech.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int st_shutdown();

		[DllImport("ShellTech.dll")]
		private static extern int st_calc_cs(string aInputString, ref StringBuilder aOutputStringBuffer, int aBufferSize);

		[DllImport("ShellTech.dll")]
		private static extern int st_get_errormsg(int aErrorNr, ref StringBuilder aStringBuffer, int aBufferSize);

		[DllImport("ShellTech.dll")]
		private static extern int st_draw_cs(string aInputString, string aFileName);

		[DllImport("ShellTech.dll")]
		private static extern int st_get_constants(ref StringBuilder aStringBuffer, int aBufferSize);

		internal ShellCalculator(CTrayCase aDesignTrayCase)
		{
			mInputDom = new DOMDocument30Class();
			mOutputDom = new DOMDocument30Class();
			mErrors = new List<string>();
			mWarnings = new List<string>();
			mNotes = new List<string>();
			mDiagnostics = new List<string>();
			mBoxcounts = new List<int>();
			disposedValue = false;
			if (aDesignTrayCase == null)
			{
				throw new ApplicationException("Design traycase needed, may not be 'Nothing'");
			}
			mDesignTrayCase = aDesignTrayCase;
			mCurrentTrayCase = aDesignTrayCase;
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					mInputDom.abort();
					mOutputDom.abort();
				}
				mDOMstream = null;
				mDOMcolumn = null;
				if (mShellTechInitialised)
				{
					st_shutdown();
					mShellTechInitialised = false;
				}
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}

		private static string GetShellTechErrorMessage(int aShellTechErrorNumber)
		{
			long num = 0L;
			StringBuilder aStringBuffer = new StringBuilder(100);
			int capacity = aStringBuffer.Capacity;
			num = st_get_errormsg(aShellTechErrorNumber, ref aStringBuffer, capacity);
			return aStringBuffer.ToString();
		}

		internal bool InitializeShellTechDllAndXml()
		{
			if (mShellTechInitialised)
			{
				return true;
			}
			mShellTechInitialised = false;
			int num;
			try
			{
				num = st_init();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text = "st_init call on ShellTech.dll failed: " + ex2.Message;
				throw new ApplicationException("ShellTech.dll not available: \r" + text);
			}
			if (num != 0 && num != 3)
			{
				string text = "st_init call on ShellTech.dll failed: " + GetShellTechErrorMessage(num);
				throw new ApplicationException(text);
			}
			InitInputXml();
			mShellTechInitialised = InitTables();
			return mShellTechInitialised;
		}

		private static bool InitTables()
		{
			bool result = true;
			checked
			{
				if (mTrayPanelThicknesses.Count == 0 || mValves.Count == 0)
				{
					result = false;
					StringBuilder aStringBuffer = new StringBuilder(24576);
					DOMDocument30 dOMDocument = new DOMDocument30Class();
					long num = st_get_constants(ref aStringBuffer, 24576);
					string xmlFromBufferstring = GetXmlFromBufferstring(aStringBuffer.ToString(), "</ShellTech>");
					dOMDocument.async = false;
					dOMDocument.resolveExternals = false;
					dOMDocument.loadXML(xmlFromBufferstring);
					IXMLDOMParseError parseError = dOMDocument.parseError;
					if (parseError.errorCode != 0)
					{
						if (num != 0)
						{
							string message = "st_get_constants call on ShellTech.dll failed:\r" + GetShellTechErrorMessage((int)num);
							throw new ApplicationException(message);
						}
						string message2 = "Dom4Tables parse error: " + parseError.reason;
						throw new ApplicationException(message2);
					}
					mTrayPanelThicknesses.Clear();
					IXMLDOMElement iXMLDOMElement = (IXMLDOMElement)dOMDocument.selectSingleNode("//TrayPanelThicknessTable").firstChild;
					do
					{
						TrayPanelThickness trayPanelThickness = new TrayPanelThickness();
						trayPanelThickness.Id = (int)Math.Round(Conversion.Val(iXMLDOMElement.selectSingleNode("./@TPT_ID").text));
						trayPanelThickness.Name = iXMLDOMElement.selectSingleNode("./Mark").text;
						trayPanelThickness.Thickness = Conversion.Val(iXMLDOMElement.selectSingleNode("./Thickness").text) * 1000.0;
						mTrayPanelThicknesses.Add(trayPanelThickness);
						iXMLDOMElement = (IXMLDOMElement)iXMLDOMElement.nextSibling;
					}
					while (iXMLDOMElement != null);
					mValves.Clear();
					iXMLDOMElement = (IXMLDOMElement)dOMDocument.selectSingleNode("//PerforationTable").firstChild;
					do
					{
						Valve valve = new Valve();
						valve.Id = (int)Math.Round(Conversion.Val(iXMLDOMElement.selectSingleNode("./@ID").text));
						valve.Name = iXMLDOMElement.selectSingleNode("./Mark").text;
						valve.Type = iXMLDOMElement.selectSingleNode("./Type").text;
						int aId = Conversions.ToInteger(iXMLDOMElement.selectSingleNode("./TPT_ID").text);
						valve.TrayPanelThickness = GetElementForIdFromList(aId, mTrayPanelThicknesses);
						int aId2 = Conversions.ToInteger(iXMLDOMElement.selectSingleNode("./ThCap").text);
						valve.CapThickness = GetElementForIdFromList(aId2, mTrayPanelThicknesses);
						valve.LegLength = Conversions.ToDouble(iXMLDOMElement.selectSingleNode("./LLeg").text) * 1000.0;
						mValves.Add(valve);
						iXMLDOMElement = (IXMLDOMElement)iXMLDOMElement.nextSibling;
					}
					while (iXMLDOMElement != null);
					result = true;
					dOMDocument = null;
				}
				return result;
			}
		}

		private static T GetElementForIdFromList<T>(int aId, List<T> aList) where T : IElementWithId
		{
			T result = default(T);
			foreach (T a in aList)
			{
				if (a.Id == aId)
				{
					return a;
				}
			}
			return result;
		}

		private void InitInputXml()
		{
			mInputDom.async = false;
			mInputDom.resolveExternals = false;
			mInputDom.appendChild(mInputDom.createProcessingInstruction("xml", "version='1.0' encoding='UTF-8' standalone='yes'"));
			mInputDom.appendChild(mInputDom.createComment("Created By Sultech version " + mdlGLOBAL.APPLICATION_VERSION_LONG));
			mDOMcolumn = (IXMLDOMElement)mInputDom.appendChild(mInputDom.createElement("column"));
			mDOMcolumn.setAttribute("version", (short)7);
			IXMLDOMNode iXMLDOMNode = mDOMcolumn.appendChild(mInputDom.createElement("shelltech_params"));
			IXMLDOMNode iXMLDOMNode2 = mDOMcolumn.appendChild(mInputDom.createElement("column_design_values"));
			mDOMstream = mDOMcolumn.appendChild(mInputDom.createElement("stream_data"));
			IXMLDOMNode iXMLDOMNode3 = mDOMcolumn.appendChild(mInputDom.createElement("cs_internal"));
			IXMLDOMNode iXMLDOMNode4 = iXMLDOMNode3.appendChild(mInputDom.createElement("perforations"));
			iXMLDOMNode.appendChild(mInputDom.createElement("foam_factor"));
			iXMLDOMNode.appendChild(mInputDom.createElement("mh_diameter"));
			iXMLDOMNode2.appendChild(mInputDom.createElement("column_id")).text = "0";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pfl_des")).text = "0.80";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pfl_min")).text = "0.65";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pfl_max")).text = "0.85";
			iXMLDOMNode2.appendChild(mInputDom.createElement("td_des")).text = "0.5";
			iXMLDOMNode2.appendChild(mInputDom.createElement("td_min")).text = "0.25";
			iXMLDOMNode2.appendChild(mInputDom.createElement("td_max")).text = "0.75";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pent_des")).text = "0.08";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pent_min")).text = "0";
			iXMLDOMNode2.appendChild(mInputDom.createElement("pent_max")).text = "0.2";
			iXMLDOMNode2.appendChild(mInputDom.createElement("dptr_des")).text = "800";
			iXMLDOMNode2.appendChild(mInputDom.createElement("dptr_min")).text = "0";
			iXMLDOMNode2.appendChild(mInputDom.createElement("dptr_max")).text = "30000";
			iXMLDOMNode2.appendChild(mInputDom.createElement("ts_des")).text = "0.6";
			iXMLDOMNode2.appendChild(mInputDom.createElement("ts_min")).text = "0.45";
			iXMLDOMNode2.appendChild(mInputDom.createElement("ts_max")).text = "0.8";
			mDOMstream.appendChild(mInputDom.createElement("column_id")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("array_index")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("entry_type")).text = "2";
			mDOMstream.appendChild(mInputDom.createElement("stage_no")).text = "8";
			mDOMstream.appendChild(mInputDom.createElement("temp"));
			mDOMstream.appendChild(mInputDom.createElement("p"));
			mDOMstream.appendChild(mInputDom.createElement("mv"));
			mDOMstream.appendChild(mInputDom.createElement("ml"));
			mDOMstream.appendChild(mInputDom.createElement("vf")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("lf")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("vp")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("lp")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("rhov"));
			mDOMstream.appendChild(mInputDom.createElement("rhol"));
			mDOMstream.appendChild(mInputDom.createElement("dp")).text = "5000";
			mDOMstream.appendChild(mInputDom.createElement("q")).text = "0";
			mDOMstream.appendChild(mInputDom.createElement("uv"));
			mDOMstream.appendChild(mInputDom.createElement("ul"));
			mDOMstream.appendChild(mInputDom.createElement("sigma")).text = "1";
			mDOMstream.appendChild(mInputDom.createElement("molv")).text = "80";
			mDOMstream.appendChild(mInputDom.createElement("moll")).text = "80";
			mDOMstream.appendChild(mInputDom.createElement("dv1")).text = "0.001";
			mDOMstream.appendChild(mInputDom.createElement("dv2")).text = "0.001";
			mDOMstream.appendChild(mInputDom.createElement("dl1")).text = "0.00001";
			mDOMstream.appendChild(mInputDom.createElement("dl2")).text = "0.00001";
			mDOMstream.appendChild(mInputDom.createElement("c1_k_value")).text = "1";
			mDOMstream.appendChild(mInputDom.createElement("c2_k_value")).text = "1";
			mDOMstream.appendChild(mInputDom.createElement("table_index")).text = "0";
			iXMLDOMNode3.appendChild(mInputDom.createElement("traytype_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("slottype_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("nhifi_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("hifibw_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("ncs_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("ts_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("dc_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("csa_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("cstw_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("hifitw_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("nslots_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("cstl_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("csbw_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("csbl_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("sh_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("hw_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("csh_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("bh_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("pckfence_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("pckwidth_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("cspanelwidth_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("slotdist_inp"));
			iXMLDOMNode3.appendChild(mInputDom.createElement("sw_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("perftype_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("plustype_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("valvetype_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("dhole_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("nfa_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("useplus_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("smalls_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("tpt_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("fxv_lift_inp"));
			iXMLDOMNode4.appendChild(mInputDom.createElement("perfbelowslots_inp"));
			SetInputDefaultValues();
			iXMLDOMNode = null;
			iXMLDOMNode2 = null;
			iXMLDOMNode3 = null;
			iXMLDOMNode4 = null;
		}

		internal bool CalculateTrayCase(CSection aSection, CTrayCase aTrayCase)
		{
			bool flag = false;
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			SetInputsFluidFromTrayCase(aTrayCase);
			SetInputsFromCalmingSection(trayGeometryData.CalmingSection);
			flag = CalcShellTech(aSection);
			CopyOutputToTrayResultElement(aTrayCase.ResultElement);
			return flag;
		}

		internal bool CalculateTrayCaseInitialDesign(CSection aSection, CTrayCase aTrayCase, bool aKeepDiameter)
		{
			bool flag = false;
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			SetInputsFluidFromTrayCase(aTrayCase);
			SetInputsFromCalmingSection(trayGeometryData.CalmingSection);
			SetInputsForInitialDesign(aSection, aKeepDiameter);
			flag = CalcShellTech(aSection);
			if (flag)
			{
				CopyOutputsToGeometry(aSection.TrayGeometryData, aInitialDesign: true);
				CopyOutputToTrayResultElement(aTrayCase.ResultElement);
			}
			return flag;
		}

		private bool CalcShellTech(CSection aSection)
		{
			if (mShellTechInitialised)
			{
				DOMDocument30 InDom = mInputDom;
				bool flag = RequestShellTechOutput(ref InDom);
				aSection.ShellTechResult(mShellTechError);
				if (flag)
				{
					GetOutputDataTables();
					if (mDesignTrayCase.Equals(mCurrentTrayCase))
					{
						CopyOutputsToGeometry(aSection.TrayGeometryData);
					}
				}
				mInputDirty = false;
				return flag;
			}
			bool result = default(bool);
			return result;
		}

		private bool RequestShellTechOutput(ref DOMDocument30 InDom)
		{
			int num = 16384;
			checked
			{
				callCounter++;
				StringBuilder aOutputBuffer = new StringBuilder(num);
				int num2 = CallShelltechWithTimeout(InDom.xml, ref aOutputBuffer, num);
				switch (num2)
				{
				case -12345:
					mShellTechError = "The calculation timed out";
					return false;
				case -54321:
					mShellTechError = "Shelltech calculation blocked after timeout. Save and restart Sultech.";
					return false;
				default:
				{
					string xmlFromBufferstring = GetXmlFromBufferstring(aOutputBuffer.ToString(), "</ShellTech>");
					mOutputDom.async = false;
					mOutputDom.resolveExternals = false;
					mOutputDom.loadXML(xmlFromBufferstring);
					IXMLDOMParseError parseError = mOutputDom.parseError;
					string shellTechErrorMessage;
					if (parseError.errorCode != 0)
					{
						if (num2 != 0)
						{
							shellTechErrorMessage = GetShellTechErrorMessage(num2);
							mShellTechError = "st_calc_cs call on ShellTech.dll failed: " + shellTechErrorMessage;
							return false;
						}
						mShellTechError = "Parsing the Shelltech Result failed: " + parseError.reason;
						return false;
					}
					AddDerivedDataToOutput(mOutputDom);
					if (num2 != 0)
					{
						shellTechErrorMessage = GetShellTechErrorMessage(num2);
						mShellTechError = "st_calc_cs call on ShellTech.dll failed: " + shellTechErrorMessage;
						return false;
					}
					shellTechErrorMessage = GetInputString("szSulTechErrmsg");
					if (Operators.CompareString(shellTechErrorMessage, "OK", TextCompare: false) != 0 && !string.IsNullOrEmpty(shellTechErrorMessage) && Operators.CompareString(shellTechErrorMessage, "Error", TextCompare: false) == 0)
					{
						mShellTechError = "ShellTech module returned: " + shellTechErrorMessage;
						return false;
					}
					mShellTechError = string.Empty;
					return true;
				}
				}
			}
		}

		private int CallShelltechWithTimeout(string aInput, ref StringBuilder aOutputBuffer, int aBuffersize)
		{
			if (mShelltechBlocked)
			{
				return -54321;
			}
			ShellCallerClass shellCallerClass = new ShellCallerClass();
			shellCallerClass.Init(aInput, ref aOutputBuffer, aBuffersize);
			Thread thread = new Thread(shellCallerClass.DoWork);
			thread.Name = "ShellTech-Caller";
			thread.IsBackground = true;
			thread.Start();
			int result;
			if (thread.Join(2000))
			{
				result = shellCallerClass.Successcode;
				aOutputBuffer = shellCallerClass.Outputbuffer;
			}
			else
			{
				mShelltechBlocked = true;
				thread.Priority = ThreadPriority.Lowest;
				thread.Abort();
				result = -12345;
			}
			return result;
		}

		private static string GetXmlFromBufferstring(string aString, string aEndTag)
		{
			int num = aString.IndexOf(aEndTag);
			int length = 0;
			if (num >= 0)
			{
				length = checked(num + aEndTag.Length);
			}
			return aString.Substring(0, length);
		}

		private void GetOutputDataTables()
		{
			GetErrorsAndWarnings();
			GetAllowedBoxcounts();
		}

		private void GetErrorsAndWarnings()
		{
			IXMLDOMElement iXMLDOMElement = GetFirstXmlOuputChild("//messages");
			mErrors.Clear();
			mWarnings.Clear();
			mNotes.Clear();
			mDiagnostics.Clear();
			if (!OutputOk)
			{
				return;
			}
			IEnumerator enumerator = default(IEnumerator);
			while (iXMLDOMElement != null)
			{
				string text = string.Empty;
				try
				{
					enumerator = iXMLDOMElement.attributes.GetEnumerator();
					while (enumerator.MoveNext())
					{
						IXMLDOMAttribute iXMLDOMAttribute = (IXMLDOMAttribute)enumerator.Current;
						if (Operators.CompareString(iXMLDOMAttribute.name, "severity", TextCompare: false) == 0)
						{
							text = iXMLDOMAttribute.text;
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
				switch (text)
				{
				case "error":
					mErrors.Add(iXMLDOMElement.text);
					break;
				case "warning":
					mWarnings.Add(iXMLDOMElement.text);
					break;
				case "note":
					mNotes.Add(iXMLDOMElement.text);
					break;
				case "diagnostic":
					mDiagnostics.Add(iXMLDOMElement.text);
					break;
				}
				iXMLDOMElement = (IXMLDOMElement)iXMLDOMElement.nextSibling;
			}
		}

		private void GetAllowedBoxcounts()
		{
			if (!OutputOk)
			{
				return;
			}
			string outTrayType = OutTrayType;
			int num = OutBoxCount;
			if (num == 0)
			{
				num = 1;
			}
			int num2 = 1;
			double outSectionDiameterSi = OutSectionDiameterSi;
			mBoxcounts.Clear();
			mPreviousBoxcountStillValid = true;
			checked
			{
				if (Operators.CompareString(outTrayType, "CS NORMAL", TextCompare: false) == 0)
				{
					double num3 = mdlMath.CircleArea(outSectionDiameterSi / 2000.0) * 0.2;
					double num4 = 0.084;
					num2 = (int)Math.Round(Math.Ceiling(num3 / num4));
					int num5 = num2;
					for (int i = 1; i <= num5; i++)
					{
						mBoxcounts.Add(i);
					}
					if (num2 < num)
					{
						mBoxcounts.Add(num);
						mPreviousBoxcountStillValid = false;
					}
					return;
				}
				if (outSectionDiameterSi < 800.0)
				{
					num2 = 1;
				}
				else if (outSectionDiameterSi < 1000.0)
				{
					num2 = 3;
				}
				else
				{
					num2 = (int)Math.Round(Math.Ceiling(outSectionDiameterSi / 300.0));
					if ((double)num2 / 2.0 * 2.0 != (double)num2)
					{
						num2++;
					}
				}
				mPreviousBoxcountStillValid = false;
				int num6 = num2;
				for (int j = 1; j <= num6; j++)
				{
					Math.DivRem(j, 2, out var result);
					if (result == 0 || j == 1 || j == 3)
					{
						mBoxcounts.Add(j);
						if (j == num)
						{
							mPreviousBoxcountStillValid = true;
						}
					}
				}
				if (!mPreviousBoxcountStillValid)
				{
					mBoxcounts.Add(num);
				}
			}
		}

		private void AddDerivedDataToOutput(DOMDocument30 aOutputDom)
		{
			if (OutputOk)
			{
				double num = ClassExtensions.ToDouble(mInputDom.selectSingleNode("//ml").text);
				double num2 = ClassExtensions.ToDouble(mInputDom.selectSingleNode("//mv").text, 1.0);
				double num3 = ClassExtensions.ToDouble(mInputDom.selectSingleNode("//rhov").text);
				double num4 = ClassExtensions.ToDouble(mInputDom.selectSingleNode("//rhol").text, 1.0);
				aOutputDom.selectSingleNode("//cs_calcresult").appendChild(aOutputDom.createElement("sd_phi")).text = (num / num2 * Math.Sqrt(num3 / num4)).ToString();
			}
		}

		private void SetInputDefaultValues()
		{
			mDOMstream.selectSingleNode("//temp").text = "350.78";
			mDOMstream.selectSingleNode("//p").text = "301325";
			mDOMstream.selectSingleNode("//uv").text = "0.00000884139";
			mDOMstream.selectSingleNode("//traytype_inp").text = "1";
			mDOMstream.selectSingleNode("//ts_des").text = "0.6";
			mDOMstream.selectSingleNode("//bh_inp").text = "";
			mDOMstream.selectSingleNode("//pckfence_inp").text = "1";
			mDOMstream.selectSingleNode("//pckwidth_inp").text = "0.6";
			mDOMstream.selectSingleNode("//cspanelwidth_inp").text = "";
			mDOMstream.selectSingleNode("//tpt_inp").text = "3";
			InHoleDiameter = 0.012;
		}

		private void SetInputsForInitialDesign(CSection aSection, bool aKeepDiameter)
		{
			SetInputsFromSectiondata(!aKeepDiameter, aSection);
			SetInputsFluidFromTrayCase(mDesignTrayCase);
			SetInput("cstw_inp", "");
			SetInput("cstl_inp", "");
			SetInput("csbw_inp", "");
			SetInput("csbl_inp", "");
			SetInput("hifitw_inp", "");
			SetInput("csa_inp", "");
			SetInput("nhifi_inp", "");
			SetInput("ncs_inp", "");
			SetInput("nslots_inp", "");
			SetInput("sh_inp", "");
			SetInput("hw_inp", "");
			SetInput("csh_inp", "");
			SetInput("slottype_inp", "");
			SetInput("nfa_inp", "");
		}

		internal void SetInputsFromSectiondata(bool aRecalculateDiameter, CSection aSection)
		{
			CSection cSection = aSection;
			if (aRecalculateDiameter)
			{
				SetInput("dc_inp", "");
			}
			else
			{
				InSectionDiameterSi = cSection.TrayGeometryData.Diameter.SI;
			}
			double num = cSection.TrayGeometryData.CalmingSection.ActualCsaPercent.SI / 100.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			InNetFreeArea = cSection.TrayGeometryData.OpenArea.SI / 100.0 * (1.0 - num);
			InTraySpacingSi = cSection.TrayGeometryData.TraySpacing.SI;
			InTrayType = cSection.TrayGeometryData.DowncomerType.RawValue;
			InUsefulCapacityDesignPercent = 85.0;
			InValveLift = cSection.TrayGeometryData.ValveLift.SI;
			InSystemFactor = cSection.fluidData.Systemfactor.SI;
			InValveType = mValves.BestMatchingValve(cSection.TrayGeometryData.TrayType.RawValue, cSection.TrayGeometryData.Thickness.SI, cSection.TrayGeometryData.ValveLift.SI, cSection.TrayGeometryData.ValveThickness.SI).Id;
			cSection = null;
		}

		private void SetInputsFromCalmingSection(CalmingSection aCalmingSection)
		{
			CalmingSection calmingSection = aCalmingSection;
			InTargetCalmingSectionAreaPercent = calmingSection.TargetCsa.SI;
			this.set_InBoxCount("CS NORMAL", (int)calmingSection.NumberOfCalmingSections.get_RawValue(aForceThrough: false));
			this.set_InBoxCount("CS HIFI", (int)calmingSection.NumberOfCalmingSections.get_RawValue(aForceThrough: false));
			InNumberOfSlots = calmingSection.NumberOfSlots.get_RawValue(aForceThrough: false);
			InSlotType = calmingSection.SlotType.RawValue;
			InSlotHeightSi = calmingSection.SlotHeight.SI;
			InWeirHeightSi = calmingSection.WeirHeight.SI;
			InHeightSi = calmingSection.CSHeight.SI;
			calmingSection = null;
		}

		private void SetInputsFluidFromTrayCase(CTrayCase aTrayCase)
		{
			CTrayCase cTrayCase = aTrayCase;
			InDensityGasSi = cTrayCase.fluidElement.RhoG.SI;
			InGasLoadSi = cTrayCase.gasFlow.SI;
			InDensityLiquidSi = cTrayCase.fluidElement.RhoL.SI;
			InLiquidLoadSi = cTrayCase.liquidFlow.SI;
			InSurfaceTensionSi = cTrayCase.fluidElement.Sigma.SI;
			InViscosityGasSi = cTrayCase.fluidElement.EtaG.SI;
			InViscosityLiquidSi = cTrayCase.fluidElement.EtaL.SI;
			cTrayCase = null;
		}

		private void CopyOutputsToGeometry(CTrayGeometry aTrayGeometryData, bool aInitialDesign = false)
		{
			if (OutputOk && mDesignTrayCase.Equals(mCurrentTrayCase))
			{
				CTrayGeometry cTrayGeometry = aTrayGeometryData;
				cTrayGeometry.Diameter.SI = OutSectionDiameterSi;
				cTrayGeometry.BubblingArea.SI = OutActiveArea;
				cTrayGeometry.TowerArea.SI = mdlMath.CircleArea(cTrayGeometry.Diameter.SI / 2000.0);
				cTrayGeometry.BubblingAreaInPercent.SI = 100.0 * cTrayGeometry.BubblingArea.SI / cTrayGeometry.TowerArea.SI;
				if (cTrayGeometry.FractionalPerforationAsInput.RawValue || aInitialDesign)
				{
					cTrayGeometry.NumberOfPerforations.SI = OutOpenings;
				}
				if (!cTrayGeometry.FractionalPerforationAsInput.RawValue || aInitialDesign)
				{
					cTrayGeometry.OpenArea.SI = OutOpenAreaPercentSCT;
				}
				cTrayGeometry.ValveDensity.SI = cTrayGeometry.NumberOfPerforations.SI / OutActiveArea / (1.0 - cTrayGeometry.CalmingSection.ActualCsaPercent.SI / 100.0);
				cTrayGeometry = null;
				CalmingSection calmingSection = aTrayGeometryData.CalmingSection;
				checked
				{
					calmingSection.NumberOfCalmingSections.set_RawValue(aForceThrough: false, (short)OutBoxCount);
					calmingSection.NumberOfSlots.set_RawValue(aForceThrough: false, (short)OutNumberOfSlots);
					calmingSection.SlotType.RawValue = OutSlotType;
					calmingSection.SlotHeight.SI = OutSlotHeightSi;
					calmingSection.WeirHeight.SI = OutWeirHeightSi;
					calmingSection.WeirLength.SI = OutWeirLengthSi;
					calmingSection.CSHeight.SI = OutHeightSi;
					calmingSection.TopWidth.SI = OutTopWidthInputSi;
					calmingSection.TopLength.SI = OutTopLengthSi;
					calmingSection.BottomWidth.SI = OutBottomWidthActualSi;
					calmingSection.BottomLength.SI = OutBottomLengthSi;
					calmingSection.SpoutArea.SI = OutSpoutAreaSi;
					calmingSection.ActualCsaPercent.SI = OutActualCsaPercent;
					calmingSection.TargetCsa.SI = OutTargetCsaPercent;
					calmingSection.BottomToTopAreaRatio.SI = OutBottomToTopAreaRatio * 100.0;
					calmingSection.BoxCounts = AllowedBoxCounts;
					calmingSection.PreviousBoxcountValid = PreviousBoxcountStillValid;
					calmingSection.Warnings = Warnings.ToList();
					calmingSection.Errors = Errors.ToList();
					calmingSection.Diagnostics = Diagnostics.ToList();
					calmingSection.Notes = Notes.ToList();
					calmingSection = null;
				}
			}
		}

		private void CopyOutputToTrayResultElement(CTrayResultElement aTrayResult)
		{
			CTrayResultElement cTrayResultElement = aTrayResult;
			if (OutputOk)
			{
				cTrayResultElement.UsefulCapacity.SI = OutUsefulCapacityPercent;
				cTrayResultElement.Flood.SI = OutHydraulicFloodPercent;
				cTrayResultElement.Systemlimit.SI = OutSystemLimitPercent;
				cTrayResultElement.WeirLoading.SI = OutWeirloadingSi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").Weirloading.SI = OutWeirloadingSi;
				cTrayResultElement.DryDrop.SI = OutDryDropPaSi / 9.80665;
				cTrayResultElement.DryDropHotLiquid.SI = 1000.0 * OutDryDropPaSi / 9.80665 / mCurrentTrayCase.fluidElement.RhoL.SI;
				cTrayResultElement.PressureDrop.SI = OutTrayPressureDropSi;
				cTrayResultElement.FlowParameter.SI = OutFlowParameter;
				cTrayResultElement.DCFrothBackupInPercent.SI = OutFrothBackupPercent;
				cTrayResultElement.DCClearLiquid.SI = OutDcClearLiquidHeight;
				cTrayResultElement.DCHeadLoss.SI = 1000.0 * OutSlotPressureDropMbar * 100.0 / 9.80665 / mCurrentTrayCase.fluidElement.RhoL.SI;
				cTrayResultElement.DCVelocityInPercent.SI = OutDcFloodPercent;
				cTrayResultElement.DCVelocity.SI = OutDcVelocitySi;
				cTrayResultElement.DCVelocity.ConstraintValueMaxUs = OutMaxDcVelocitySi * 3.28;
				cTrayResultElement.MinFlowPath.SI = OutFlowPathLengthSi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").FlowPathLength.SI = OutFlowPathLengthSi;
				cTrayResultElement.HF_PerTSRatioInPercent.SI = OutHfToTsRatioPercent;
				cTrayResultElement.PercentChokingFlood.SI = OutChokingFloodPercent;
				cTrayResultElement.DetailedResult.get_trayDetailedResultElement("Side").DCTopVelocity.SI = OutTopVelocitySi;
				cTrayResultElement.DetailedResult.get_trayDetailedResultElement("Side").DCBottomVelocity.SI = OutBottomVelocitySi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").DeckArea.SI = OutActiveArea;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").FrothHeight.SI = OutFrothHeightSi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").PressureDrop.SI = OutTrayPressureDropSi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").ClearLiquidHeight.SI = OutClearLiquidHeightSi;
				cTrayResultElement.DetailedResult.get_trayPanelResultElement("A").DCExitVelocity.SI = OutDCExitVelocitySi;
			}
			cTrayResultElement = null;
		}

		internal void CopyOutputGeometryToInput()
		{
			if (OutputOk)
			{
				this.set_InBoxCount("CS NORMAL", OutBoxCount);
				this.set_InBoxCount("CS HIFI", OutBoxCount);
				InHeightSi = OutHeightSi;
				InNumberOfSlots = OutNumberOfSlots;
				InSlotType = OutSlotType;
				InTrayType = OutTrayType;
				InWeirHeightSi = OutWeirHeightSi;
				InTargetCalmingSectionAreaPercent = OutActualCsaPercent;
			}
		}
	}
}
