using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheetTrayEngSummary : SheetBase
	{
		private CSection mSection;

		public CSection section
		{
			set
			{
				mSection = value;
			}
		}

		public override string Name
		{
			get
			{
				return "Engineering Design Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection));
			}
			set
			{
				base.Name = value;
			}
		}

		private void RenderDataSheet(CSection aSection, short aPageNr = 1, short aTotalPages = 1)
		{
			RenderHeader();
			RenderTitle(aSection);
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
				Interaction.MsgBox("Cannot render tray data in CDataSheetTrayDetail!");
				break;
			case CSection.eSectionType.stTRAY:
				RenderTrayBlock(aSection);
				RenderDowncomerInputBlock(aSection);
				RenderDowncomerOutputBlock(aSection);
				RenderPanelDetailBlock(aSection);
				RenderVibrationDetail(aSection);
				RenderCalculatedOutputBlock(aSection);
				break;
			}
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 72);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 70);
			}
		}

		private void RenderTrayBlock(CSection aSection)
		{
			string aCountString = string.Empty;
			string aToleranceString = string.Empty;
			string aLiftString = string.Empty;
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			PrintTrayRow("Deck Type:", trayGeometryData.TrayType, "Tray Thickness " + trayGeometryData.Thickness.Label + ":", trayGeometryData.Thickness, "Open Area " + trayGeometryData.SlotArea.Label + ":", trayGeometryData.SlotArea.ValueAsString);
			PrintTrayRow("Number of Passes:", trayGeometryData.NumberOfPasses, "Material:", trayGeometryData.MaterialType, "Open Area " + trayGeometryData.OpenArea.Label + ":", trayGeometryData.OpenArea);
			GetHoleLabelsTyped(trayGeometryData.TrayType.RawValue, ref aCountString, ref aToleranceString, ref aLiftString);
			PrintTrayRow("Inner Diameter " + trayGeometryData.Diameter.Label + ":", trayGeometryData.Diameter, "Tower Area " + trayGeometryData.TowerArea.Label + ":", trayGeometryData.TowerArea, aLiftString + trayGeometryData.ValveLift.Label + ":", trayGeometryData.ValveLift);
			PrintTrayRow("Tray Spacing " + trayGeometryData.TraySpacing.Label + ":", trayGeometryData.TraySpacing, "Active Area " + trayGeometryData.BubblingArea.Label + ":", trayGeometryData.BubblingArea, aCountString, trayGeometryData.NumberOfPerforations);
			PrintTrayRow("Number of Trays:", trayGeometryData.NumberOfTrays, "Active area " + trayGeometryData.BubblingAreaInPercent.Label + ":", trayGeometryData.BubblingAreaInPercent, aToleranceString, checked((short)Math.Round(trayGeometryData.NumberOfPerforations.US * 0.02)));
			switch (trayGeometryData.TrayType.RawValue)
			{
			case "BDH":
			case "BDP":
			case "RV-1":
			case "RV-4":
			case "RC-1":
			case "RC-4":
				PrintTrayRow("V. Thickn. heavy " + trayGeometryData.ValveThickness.Label + ":", trayGeometryData.ValveThickness, "V. Thickn. light " + trayGeometryData.ValveThicknessLightValves.Label + ":", trayGeometryData.ValveThicknessLightValves, "Heavy V. Ratio " + trayGeometryData.ValveRatioHeavyValves.Label + ":", trayGeometryData.ValveRatioHeavyValves);
				break;
			default:
				if (Operators.CompareString(Strings.Right(trayGeometryData.TrayType.ValueAsString, 2), "VG", TextCompare: false) != 0)
				{
					PrintTrayRow("Valve Thickness " + trayGeometryData.ValveThickness.Label + ":", trayGeometryData.ValveThickness, string.Empty, string.Empty, string.Empty, string.Empty);
				}
				else
				{
					PrintTrayRow(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
				}
				break;
			}
			AppendDividerLine();
			trayGeometryData = null;
		}

		private void GetHoleLabelsTyped(string aTrayType, ref string aCountString, ref string aToleranceString, ref string aLiftString)
		{
			if (Operators.CompareString(aTrayType, "BUBCAP", TextCompare: false) == 0)
			{
				aCountString = "Cap Count:";
				aToleranceString = "Cap Tolerance " + Conversions.ToString(Strings.Chr(177)) + " :";
				aLiftString = "Cap Size ";
			}
			else if (Operators.CompareString(aTrayType, "SIEVE", TextCompare: false) == 0)
			{
				aCountString = "Hole Count:";
				aToleranceString = "Hole Tolerance " + Conversions.ToString(Strings.Chr(177)) + " :";
				aLiftString = "Hole Diameter ";
			}
			else
			{
				aCountString = "Valve Count:";
				aToleranceString = "Valve Tolerance " + Conversions.ToString(Strings.Chr(177)) + " :";
				aLiftString = "Valve Lift ";
			}
		}

		private void PrintTrayRow(string aText1, object aValue1, string aText2, object aValue2, string aText3, object aValue3)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[6] { 14, 140, 220, 340, 427, 547 };
			PrintValue(aText1, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue1), Box);
			PrintValue(aText2, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			PrintValue(aText3, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue3), Box);
			AppendCarriageReturnLinefeed();
		}

		private void RenderDowncomerInputBlock(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			short aNumPasses = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			PrintTextBold("Downcomer Geometry", 9);
			PrintDcRow("Type: " + trayGeometryData.DowncomerType.ValueAsString, "Side", "Center", "Off-Center (inboard/outboard)", 4);
			PrintDcRow("Top Width " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth, aNumPasses);
			PrintDcRow("Bottom Width " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth, aNumPasses);
			PrintDcRow("Clearance Height " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight, aNumPasses);
			if (Operators.CompareString(trayGeometryData.DowncomerType.ValueAsString, "TRUNCATED", TextCompare: false) == 0)
			{
				PrintDcRow("Spout Area " + trayGeometryData.DCSpoutAreaSide.Label + ":", trayGeometryData.DCSpoutAreaSide, trayGeometryData.DCSpoutAreaCenter, trayGeometryData.DCSpoutAreaOffCenter, aNumPasses);
			}
			PrintDcRow("Outlet Weir Height " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight, aNumPasses);
			PrintDcRow("Weir Type:", GetWeirTypeString(trayGeometryData, mdlSulcolGlobals.eDowncomerSide.dcsSide), GetWeirTypeString(trayGeometryData, mdlSulcolGlobals.eDowncomerSide.dcsCenter), GetWeirTypeString(trayGeometryData, mdlSulcolGlobals.eDowncomerSide.dcsOffCenter), aNumPasses);
			PrintDcRow("Inlet Weir Height " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).InletWeirHeight, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).InletWeirHeight, aNumPasses);
			PrintDcRow("Rec. Pan Depth " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth, aNumPasses);
			PrintDcRow("Rec. Pan Width " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth.Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth, aNumPasses);
			if (Operators.CompareString(trayGeometryData.DowncomerType.ValueAsString, "TRUNCATED", TextCompare: false) != 0)
			{
				PrintDcRow("Radius Tip:", RuntimeHelpers.GetObjectValue(Interaction.IIf(0 - (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue ? 1 : 0) == 0, "No", "Yes")), RuntimeHelpers.GetObjectValue(Interaction.IIf(0 - (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue ? 1 : 0) == 0, "No", "Yes")), RuntimeHelpers.GetObjectValue(Interaction.IIf(0 - (trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips.RawValue ? 1 : 0) == 0, "No", "Yes")), aNumPasses);
			}
			PrintDcRow("Anti Jump Baffle:", "--", RuntimeHelpers.GetObjectValue(Interaction.IIf(0 - (trayGeometryData.FlowEnhancers.AntiJumpBaffleCenterSet.RawValue ? 1 : 0) == 0, "No", "Yes")), RuntimeHelpers.GetObjectValue(Interaction.IIf(0 - (trayGeometryData.FlowEnhancers.AntiJumpBaffleOffCenterSet.RawValue ? 1 : 0) == 0, "No", "Yes")), aNumPasses);
			if (trayGeometryData.zBar.ZBarSet.RawValue)
			{
				PrintDcRow("Z-Bar", string.Empty, string.Empty, string.Empty, 4);
			}
			if (trayGeometryData.HasVaporTunnel.RawValue)
			{
				PrintDcRow("Vapor Tunnel", string.Empty, string.Empty, string.Empty, 4);
			}
			trayGeometryData = null;
		}

		private void RenderDowncomerOutputBlock(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			CTrayDetailedResult cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			short aNumPasses = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			PrintDcRow("Downcomer Top Area " + cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopArea.Label + ":", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopArea, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCTopArea, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCTopArea, aNumPasses);
			PrintDcRow("Downcomer Bottom Area " + cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomArea.Label + ":", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomArea, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCBottomArea, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCBottomArea, aNumPasses);
			PrintDcRow("Outlet Weir Chord Length " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).GetGeometricOutletChordLength("Side", trayGeometryData).Label + ":", trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).GetGeometricOutletChordLength("Side", trayGeometryData).ValueAsString, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).GetGeometricOutletChordLength("Center", trayGeometryData).ValueAsString, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).GetGeometricOutletChordLength("Inboard", trayGeometryData).ValueAsString + " / " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).GetGeometricOutletChordLength("Outboard", trayGeometryData).ValueAsString, aNumPasses);
			object obj;
			if (Operators.CompareString(trayGeometryData.WeirType.RawValue, "Swept Back", TextCompare: false) != 0)
			{
				obj = ((trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.US != 0.0) ? ((object)("<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.ValueAsString + "</b>")) : ((object)trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirLength));
			}
			else
			{
				CValue cValue = ValueFactory.CreateLengthValue();
				cValue.US = mdlCoreCorrelations.physicalSideSweptBackInInches;
				obj = cValue;
			}
			PrintDcRow("Actual Weir Length " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.Label + ":", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(trayGeometryData.WeirType.RawValue, "Stepped", TextCompare: false) == 0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).GetGeometricOutletChordLength("Side", trayGeometryData).ValueAsString, RuntimeHelpers.GetObjectValue(obj))), RuntimeHelpers.GetObjectValue(Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.ValueAsString + "</b>")), Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.ValueAsString, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.ValueAsString + "</b>"), " / "), Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard.ValueAsString, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.ValueAsString + "</b>")), aNumPasses);
			if (Operators.CompareString(trayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) != 0)
			{
				PrintDcRow("Clearance Length " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.Label + ":", RuntimeHelpers.GetObjectValue(Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.ValueAsString + "</b>")), RuntimeHelpers.GetObjectValue(Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceBlanking.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceBlanking.ValueAsString + "</b>")), Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingInboard.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard.ValueAsString, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingInboard.ValueAsString + "</b>"), " / "), Interaction.IIf(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingOutboard.US == 0.0, trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard.ValueAsString, "<b>" + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingOutboard.ValueAsString + "</b>")), aNumPasses);
			}
			if ((trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 3) | (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 4))
			{
				PrintDcRow("Centerline Distance to Tower Wall " + trayGeometryData.OffCenterDistanceTop.Label + ":", string.Empty, string.Empty, trayGeometryData.OffCenterDistanceTop, aNumPasses);
			}
			AppendDividerLine();
			trayGeometryData = null;
			cTrayDetailedResult = null;
		}

		private void PrintDcRow(string aText, object aValueSide, object aValueCenter, object aValueOffCtr, short aNumPasses)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[4] { 14, 247, 327, 407 };
			if (aNumPasses == 1 || aNumPasses == 2)
			{
				aValueOffCtr = "--";
			}
			if (aNumPasses == 1 || aNumPasses == 3)
			{
				aValueCenter = "--";
			}
			PrintValue(aText, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueSide), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueCenter), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueOffCtr), Box);
			AppendCarriageReturnLinefeed();
		}

		private void RenderPanelDetailBlock(CSection aSection)
		{
			string aCountString = string.Empty;
			string aToleranceString = string.Empty;
			string aLiftString = string.Empty;
			Box.SelectionTabs = new int[4] { 14, 247, 327, 407 };
			CTrayDetailedResult cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			short num = aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			PrintTextBold("Panel Geometry", 9);
			PrintPanelRow("Tray Panels", "A", "B", "C", "D", 4);
			PrintPanelRow("Flow Path Length " + cTrayDetailedResult.TrayPanels["A"].FlowPathLength.Label + ":", cTrayDetailedResult.TrayPanels["A"].FlowPathLength.ValueAsString, cTrayDetailedResult.TrayPanels["B"].FlowPathLength.ValueAsString, cTrayDetailedResult.TrayPanels["C"].FlowPathLength.ValueAsString, cTrayDetailedResult.TrayPanels["D"].FlowPathLength.ValueAsString, num);
			PrintPanelRow("Active Area " + cTrayDetailedResult.TrayPanels["A"].DeckArea.Label + ":", cTrayDetailedResult.TrayPanels["A"].DeckArea.ValueAsString, cTrayDetailedResult.TrayPanels["B"].DeckArea.ValueAsString, cTrayDetailedResult.TrayPanels["C"].DeckArea.ValueAsString, cTrayDetailedResult.TrayPanels["D"].DeckArea.ValueAsString, num);
			short num4 = default(short);
			short num5 = default(short);
			short num6 = default(short);
			short num7 = default(short);
			checked
			{
				short num2 = (short)Math.Round(aSection.TrayGeometryData.NumberOfPerforations.US);
				switch (num)
				{
				case 1:
					num4 = num2;
					break;
				case 2:
				{
					double num3 = cTrayDetailedResult.TrayPanels["A"].DeckArea.US + cTrayDetailedResult.TrayPanels["B"].DeckArea.US;
					num4 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["A"].DeckArea.US / num3);
					num5 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["B"].DeckArea.US / num3);
					break;
				}
				case 3:
				{
					double num3 = cTrayDetailedResult.TrayPanels["A"].DeckArea.US + cTrayDetailedResult.TrayPanels["B"].DeckArea.US + cTrayDetailedResult.TrayPanels["C"].DeckArea.US;
					num4 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["A"].DeckArea.US / num3);
					num5 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["B"].DeckArea.US / num3);
					num6 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["C"].DeckArea.US / num3);
					break;
				}
				case 4:
				{
					double num3 = cTrayDetailedResult.TrayPanels["A"].DeckArea.US + cTrayDetailedResult.TrayPanels["B"].DeckArea.US;
					num4 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["A"].DeckArea.US / num3);
					num5 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["B"].DeckArea.US / num3);
					num3 = cTrayDetailedResult.TrayPanels["C"].DeckArea.US + cTrayDetailedResult.TrayPanels["D"].DeckArea.US;
					num6 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["C"].DeckArea.US / num3);
					num7 = (short)Math.Round((double)num2 * cTrayDetailedResult.TrayPanels["D"].DeckArea.US / num3);
					break;
				}
				}
				GetHoleLabelsTyped(aSection.TrayGeometryData.TrayType.RawValue, ref aCountString, ref aToleranceString, ref aLiftString);
			}
			PrintPanelRow(aCountString, Conversions.ToString((int)num4), Conversions.ToString((int)num5), Conversions.ToString((int)num6), Conversions.ToString((int)num7), num);
			PrintPanelRow(aToleranceString, Conversions.ToString((int)checked((short)Math.Round((double)num4 * 0.02))), Conversions.ToString((int)checked((short)Math.Round((double)num5 * 0.02))), Conversions.ToString((int)checked((short)Math.Round((double)num6 * 0.02))), Conversions.ToString((int)checked((short)Math.Round((double)num7 * 0.02))), num);
			AppendDividerLine();
			cTrayDetailedResult = null;
		}

		private void PrintPanelRow(string aText, object aValueA, object aValueB, object aValueC, object aValueD, short aNumPass)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[5] { 14, 247, 327, 407, 487 };
			if (aNumPass < 4)
			{
				aValueD = "--";
			}
			if (aNumPass < 3)
			{
				aValueC = "--";
			}
			if (aNumPass < 2)
			{
				aValueB = "--";
			}
			PrintValue(aText, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueA), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueB), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueC), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValueD), Box);
			AppendCarriageReturnLinefeed();
		}

		private void RenderVibrationDetail(CSection aSection)
		{
			Box.SelectionTabs = new int[8] { 130, 247, 297, 347, 410, 460, 510, 560 };
			PrintTextBold("VibrationDetail", 9);
			string arg = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null), null, "TrayPanels", new object[1] { "A" }, null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null), null, "Label", new object[0], null, null, null));
			string arg2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[1], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "Label", new object[0], null, null, null));
			PrintValue($"Liquid Density {arg2}", Box);
			PrintValue($"Clear Liquid Height {arg}", Box);
			AppendCarriageReturnLinefeed();
			PrintValue(string.Empty, Box);
			PrintValue("Side", Box);
			PrintValue("Center", Box);
			PrintValue("Off Center", Box);
			PrintValue("A", Box);
			PrintValue("B", Box);
			PrintValue("C", Box);
			PrintValue("D", Box);
			AppendCarriageReturnLinefeed();
			int num = 0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aSection.trayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
					if (objectValue is CTrayCase cTrayCase)
					{
						num = checked(num + 1);
						if (num > 6)
						{
							break;
						}
						CTrayDetailedResult detailedResult = cTrayCase.ResultElement.DetailedResult;
						PrintVibrationDataLine(cTrayCase.fluidElement.Description.ValueAsString, cTrayCase.fluidElement.RhoL.ValueAsString, detailedResult.get_trayDetailedResultElement("Side").DCClearLiquid.ValueAsString, detailedResult.get_trayDetailedResultElement("Center").DCClearLiquid.ValueAsString, detailedResult.get_trayDetailedResultElement("OffCenter").DCClearLiquid.ValueAsString, detailedResult.TrayPanels["A"].ClearLiquidHeight.ValueAsString, detailedResult.TrayPanels["B"].ClearLiquidHeight.ValueAsString, detailedResult.TrayPanels["C"].ClearLiquidHeight.ValueAsString, detailedResult.TrayPanels["D"].ClearLiquidHeight.ValueAsString, aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false));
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
			AppendDividerLine();
		}

		private void PrintVibrationDataLine(string aLoadname, string aValueDensity, string aValueSide, string aValueCenter, string aValueOffCenter, string aValueA, string aValueB, string aValueC, string aValueD, int aNumPass)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[9] { 14, 130, 247, 297, 347, 410, 460, 510, 560 };
			if (aNumPass == 1)
			{
				aValueCenter = "--";
				aValueOffCenter = "--";
				aValueB = "--";
				aValueC = "--";
				aValueD = "--";
			}
			if (aNumPass == 2)
			{
				aValueOffCenter = "--";
				aValueC = "--";
				aValueD = "--";
			}
			if (aNumPass == 3)
			{
				aValueCenter = "--";
				aValueD = "--";
			}
			PrintValue(aLoadname, Box);
			PrintValue(aValueDensity, Box);
			PrintValue(aValueSide, Box);
			PrintValue(aValueCenter, Box);
			PrintValue(aValueOffCenter, Box);
			PrintValue(aValueA, Box);
			PrintValue(aValueB, Box);
			PrintValue(aValueC, Box);
			PrintValue(aValueD, Box);
			AppendCarriageReturnLinefeed();
		}

		private void RenderCalculatedOutputBlock(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aSection.trayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					if (cTrayCase.fluidElement.RelevantForPressureDrop.RawValue)
					{
						collection.Add(cTrayCase);
					}
					if (collection.Count == 6)
					{
						break;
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
			if (collection.Count == 0)
			{
				collection.Add(RuntimeHelpers.GetObjectValue(aSection.trayCases[1]));
			}
			short num = checked((short)collection.Count);
			while (collection.Count < 6)
			{
				collection.Add(new CTrayCase());
			}
			PrintTextBold("Hydraulic Data", 9);
			PrintOutputRow("Fluid Data: " + Strings.Left(aSection.fluidData.FluidName.ValueAsString, 10), Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Jet Flood ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Downcomer Flood ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Downcomer Clear Liquid ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Weir Loading ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Crest Over Weir ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "CrestOverWeir", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow("Sieve Vibration Factor:", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "SieveVibrationFactor", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DryDrop ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintOutputRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Pressure Drop ", NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), ":")), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			AppendDividerLine();
		}

		private void PrintOutputRow(string aText, object aValue1, object aValue2, object aValue3, object aValue4, object aValue5, object aValue6)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[7] { 14, 200, 267, 333, 400, 467, 533 };
			PrintValue(aText, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue1), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue3), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue4), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue5), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue6), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintTextBold(string aValue, short aFontSize = 10)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, aFontSize);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine(aValue);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private string GetWeirTypeString(CTrayGeometry aGeometry, mdlSulcolGlobals.eDowncomerSide aDowncomerSide)
		{
			CDowncomer cDowncomer = aGeometry.get_downcomer(aDowncomerSide);
			string result = string.Empty;
			switch (aDowncomerSide)
			{
			case mdlSulcolGlobals.eDowncomerSide.dcsSide:
				result = ((Operators.CompareString(aGeometry.WeirType.RawValue, "Normal", TextCompare: false) != 0) ? aGeometry.WeirType.RawValue : ((!((cDowncomer.OutletWeirLength.US == cDowncomer.OutletWeirPicketing.US) | (cDowncomer.OutletWeirPicketing.US == 0.0))) ? ((!(cDowncomer.OutletWeirLength.US > cDowncomer.OutletWeirPicketing.US)) ? "?????" : "Picket") : "Normal"));
				break;
			case mdlSulcolGlobals.eDowncomerSide.dcsCenter:
				result = ((!((cDowncomer.OutletWeirLength.US == cDowncomer.OutletWeirPicketing.US) | (cDowncomer.OutletWeirPicketing.US == 0.0))) ? ((!(cDowncomer.OutletWeirLength.US > cDowncomer.OutletWeirPicketing.US)) ? "?????" : "Picket") : "Normal");
				break;
			case mdlSulcolGlobals.eDowncomerSide.dcsOffCenter:
				result = ((!(((cDowncomer.OutletWeirLengthInboard.US == cDowncomer.OutletWeirPicketingInboard.US) | (cDowncomer.OutletWeirPicketingInboard.US == 0.0)) & ((cDowncomer.OutletWeirLengthOutboard.US == cDowncomer.OutletWeirPicketingOutboard.US) | (cDowncomer.OutletWeirPicketingOutboard.US == 0.0)))) ? ((!((cDowncomer.OutletWeirLengthInboard.US > cDowncomer.OutletWeirPicketingInboard.US) & (cDowncomer.OutletWeirPicketingInboard.US != 0.0) & ((cDowncomer.OutletWeirLengthOutboard.US == cDowncomer.OutletWeirPicketingOutboard.US) | (cDowncomer.OutletWeirPicketingOutboard.US == 0.0)))) ? ((!(((cDowncomer.OutletWeirLengthInboard.US == cDowncomer.OutletWeirPicketingInboard.US) | (cDowncomer.OutletWeirPicketingInboard.US == 0.0)) & ((cDowncomer.OutletWeirLengthOutboard.US > cDowncomer.OutletWeirPicketingOutboard.US) & (cDowncomer.OutletWeirPicketingOutboard.US != 0.0)))) ? ((!((cDowncomer.OutletWeirLengthInboard.US > cDowncomer.OutletWeirPicketingInboard.US) & (cDowncomer.OutletWeirPicketingInboard.US != 0.0) & ((cDowncomer.OutletWeirLengthOutboard.US > cDowncomer.OutletWeirPicketingOutboard.US) & (cDowncomer.OutletWeirPicketingOutboard.US != 0.0)))) ? "?????" : "Picket/Picket") : "Normal/Picket") : "Picket/Normal") : "Normal/Normal");
				break;
			}
			cDowncomer = null;
			return result;
		}

		private string GetTextEqualXXX(CSection aSection)
		{
			string result = string.Empty;
			CTrayDetailedResult cTrayDetailedResult;
			if (aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 4)
			{
				cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
				if ((cTrayDetailedResult.TrayPanels["A"].FlowPathLength.US * 0.975 <= cTrayDetailedResult.TrayPanels["B"].FlowPathLength.US) & (cTrayDetailedResult.TrayPanels["A"].FlowPathLength.US * 1.025 >= cTrayDetailedResult.TrayPanels["B"].FlowPathLength.US) & (cTrayDetailedResult.TrayPanels["C"].FlowPathLength.US * 0.975 <= cTrayDetailedResult.TrayPanels["D"].FlowPathLength.US) & (cTrayDetailedResult.TrayPanels["C"].FlowPathLength.US * 1.025 >= cTrayDetailedResult.TrayPanels["D"].FlowPathLength.US))
				{
					result = "Equal Flowpath Length";
				}
				else if ((cTrayDetailedResult.TrayPanels["A"].DeckArea.US * 0.975 <= cTrayDetailedResult.TrayPanels["B"].DeckArea.US) & (cTrayDetailedResult.TrayPanels["A"].DeckArea.US * 1.025 >= cTrayDetailedResult.TrayPanels["B"].DeckArea.US) & (cTrayDetailedResult.TrayPanels["C"].DeckArea.US * 0.975 <= cTrayDetailedResult.TrayPanels["D"].DeckArea.US) & (cTrayDetailedResult.TrayPanels["C"].DeckArea.US * 1.025 >= cTrayDetailedResult.TrayPanels["D"].DeckArea.US))
				{
					result = "Equal Bubbling Area";
				}
			}
			cTrayDetailedResult = null;
			return result;
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(mSection, aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			short num = 1;
			CSection cSection = mdlSulcolGlobals.gProject.SectionController.FirstTray;
			string text;
			checked
			{
				while (cSection != null && !cSection.Equals(aSection))
				{
					num = (short)Math.Round((double)num + cSection.TrayGeometryData.NumberOfTrays.US);
					cSection = mdlSulcolGlobals.gProject.SectionController.get_NextTray((short)cSection.SectionNumber);
				}
				AppendThickLine();
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
				Box.SelectionTabs = new int[2] { 100, 500 };
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
				AppendToOutput("FINAL ENGINEERING SPECIFICATION SHEET -- Page 1 of 2\r\n");
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
				AppendThickLine();
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
				text = GetTextEqualXXX(aSection);
				if (!string.IsNullOrEmpty(text))
				{
					text = " " + text;
				}
				if (!string.IsNullOrEmpty(aSection.sectionRemark.RawValue))
				{
					text = text + " - " + aSection.sectionRemark.RawValue;
				}
				if (text.Length > 50)
				{
					text = text.Substring(0, 47) + "...";
				}
			}
			AppendToOutput("TRAY DESIGN Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " " + text);
			AppendToOutput(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("\tGeometry: " + mSection.TrayGeometryData.GeometryName, Interaction.IIf(Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0, " VGPlus Tray", "")), "\r\n")));
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
		}
	}
}
