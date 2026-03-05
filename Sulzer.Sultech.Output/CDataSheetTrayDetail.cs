using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheetTrayDetail : SheetBase
	{
		private CSection mSection;

		private short mStartLoad;

		private short mEndLoad;

		public CSection Section
		{
			set
			{
				mSection = value;
			}
		}

		public short StartLoadNumber
		{
			set
			{
				mStartLoad = value;
			}
		}

		public short EndLoadNumber
		{
			set
			{
				mEndLoad = value;
			}
		}

		public override string Name
		{
			get
			{
				return "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection)) + ": " + mSection.GeometryData.GeometryName + " (Detailed Load " + Conversions.ToString((int)mStartLoad) + " - Load " + Conversions.ToString((int)mEndLoad) + ")";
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
				Interaction.MsgBox("Cannot render packing data in CDataSheetTrayDetail!");
				break;
			case CSection.eSectionType.stTRAY:
				RenderTrayGeometryDetailData(mStartLoad);
				RenderTrayDetailData();
				break;
			}
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 79);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 77);
			}
		}

		private void RenderCase(short aLoadNumber)
		{
			CTrayDetailedResult cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[aLoadNumber], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			PrintTextBold(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[aLoadNumber], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 8);
			if (aLoadNumber == mStartLoad)
			{
				RenderBlockTitle(mSection);
			}
			PrintRow("Weir Loading", cTrayDetailedResult.TrayPanels["A"].Weirloading.Label, cTrayDetailedResult.TrayPanels["A"].Weirloading, cTrayDetailedResult.TrayPanels["B"].Weirloading, cTrayDetailedResult.TrayPanels["C"].Weirloading, cTrayDetailedResult.TrayPanels["D"].Weirloading, "Top Velocity", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopVelocity.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopVelocity, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCTopVelocity, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCTopVelocity);
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
			{
				PrintRow("Dry Drop", cTrayDetailedResult.TrayPanels["A"].DryDrop.Label, cTrayDetailedResult.TrayPanels["A"].DryDrop, cTrayDetailedResult.TrayPanels["B"].DryDrop, cTrayDetailedResult.TrayPanels["C"].DryDrop, cTrayDetailedResult.TrayPanels["D"].DryDrop, "Bottom Velocity", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomVelocity.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomVelocity, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCBottomVelocity, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCBottomVelocity);
			}
			else
			{
				PrintRow("Dry Drop", cTrayDetailedResult.TrayPanels["A"].DryDropHotLiquid.Label, cTrayDetailedResult.TrayPanels["A"].DryDropHotLiquid, cTrayDetailedResult.TrayPanels["B"].DryDropHotLiquid, cTrayDetailedResult.TrayPanels["C"].DryDropHotLiquid, cTrayDetailedResult.TrayPanels["D"].DryDropHotLiquid, "Bottom Velocity", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomVelocity.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomVelocity, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCBottomVelocity, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCBottomVelocity);
			}
			PrintRow("Froth Height", cTrayDetailedResult.TrayPanels["A"].FrothHeight.Label, cTrayDetailedResult.TrayPanels["A"].FrothHeight, cTrayDetailedResult.TrayPanels["B"].FrothHeight, cTrayDetailedResult.TrayPanels["C"].FrothHeight, cTrayDetailedResult.TrayPanels["D"].FrothHeight, "Head Loss", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCHeadLoss.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCHeadLoss, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCHeadLoss, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCHeadLoss);
			PrintRow("Pressure Drop", cTrayDetailedResult.TrayPanels["A"].PressureDrop.Label, cTrayDetailedResult.TrayPanels["A"].PressureDrop, cTrayDetailedResult.TrayPanels["B"].PressureDrop, cTrayDetailedResult.TrayPanels["C"].PressureDrop, cTrayDetailedResult.TrayPanels["D"].PressureDrop, "Clear Liquid", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCClearLiquid.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCClearLiquid, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCClearLiquid, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCClearLiquid);
			PrintRow("Clear Liquid Height", cTrayDetailedResult.TrayPanels["A"].ClearLiquidHeight.Label, cTrayDetailedResult.TrayPanels["A"].ClearLiquidHeight, cTrayDetailedResult.TrayPanels["B"].ClearLiquidHeight, cTrayDetailedResult.TrayPanels["C"].ClearLiquidHeight, cTrayDetailedResult.TrayPanels["D"].ClearLiquidHeight, "Froth Backup", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCFrothBackupInPercent.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCFrothBackupInPercent, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCFrothBackupInPercent, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCFrothBackupInPercent);
			PrintRow("Jet Flood", cTrayDetailedResult.TrayPanels["A"].JetFlood.Label, cTrayDetailedResult.TrayPanels["A"].JetFlood, cTrayDetailedResult.TrayPanels["B"].JetFlood, cTrayDetailedResult.TrayPanels["C"].JetFlood, cTrayDetailedResult.TrayPanels["D"].JetFlood, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			PrintRow("DC Exit Velocity", cTrayDetailedResult.TrayPanels["A"].DCExitVelocity.Label, cTrayDetailedResult.TrayPanels["A"].DCExitVelocity, cTrayDetailedResult.TrayPanels["B"].DCExitVelocity, cTrayDetailedResult.TrayPanels["C"].DCExitVelocity, cTrayDetailedResult.TrayPanels["D"].DCExitVelocity, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			if (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) >= 3)
			{
				PrintRow("V/L Ratio", cTrayDetailedResult.TrayPanels["A"].VolumeLiquidRatio.Label, cTrayDetailedResult.TrayPanels["A"].VolumeLiquidRatio, cTrayDetailedResult.TrayPanels["B"].VolumeLiquidRatio, cTrayDetailedResult.TrayPanels["C"].VolumeLiquidRatio, cTrayDetailedResult.TrayPanels["D"].VolumeLiquidRatio, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			}
		}

		private void RenderTrayGeometryDetailData(short aLoadNumber)
		{
			CTrayDetailedResult cTrayDetailedResult = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[aLoadNumber], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			PrintTextBold(Conversions.ToString(Operators.ConcatenateObject("Detailed Geometry: " + mSection.TrayGeometryData.GeometryName, Interaction.IIf(Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0, " VGPlus Tray", ""))), 0);
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 8f);
			RenderBlockTitle(mSection);
			PrintRow("Flow Path Length", cTrayDetailedResult.TrayPanels["A"].FlowPathLength.Label, cTrayDetailedResult.TrayPanels["A"].FlowPathLength, cTrayDetailedResult.TrayPanels["B"].FlowPathLength, cTrayDetailedResult.TrayPanels["C"].FlowPathLength, cTrayDetailedResult.TrayPanels["D"].FlowPathLength, "Top Area", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopAreaInPercent.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCTopAreaInPercent, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCTopAreaInPercent, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCTopAreaInPercent);
			PrintRow("Active Area", cTrayDetailedResult.TrayPanels["A"].DeckArea.Label, cTrayDetailedResult.TrayPanels["A"].DeckArea, cTrayDetailedResult.TrayPanels["B"].DeckArea, cTrayDetailedResult.TrayPanels["C"].DeckArea, cTrayDetailedResult.TrayPanels["D"].DeckArea, "Btm/Top Area", cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomTopAreaRatio.Label, cTrayDetailedResult.get_trayDetailedResultElement("Side").DCBottomTopAreaRatio, cTrayDetailedResult.get_trayDetailedResultElement("Center").DCBottomTopAreaRatio, cTrayDetailedResult.get_trayDetailedResultElement("OffCenter").DCBottomTopAreaRatio);
			if (Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "CUSTOM", TextCompare: false) != 0)
			{
				PrintRow("Constriction fac Top/Btm", string.Empty, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(!mSection.TrayGeometryData.ConstrictionFactorTop.InRange(Conversions.ToDouble(mSection.TrayGeometryData.ConstrictionFactorTop.ValueAsString)), "<b>", ""), mSection.TrayGeometryData.ConstrictionFactorTop.ValueAsString), Interaction.IIf(!mSection.TrayGeometryData.ConstrictionFactorTop.InRange(Conversions.ToDouble(mSection.TrayGeometryData.ConstrictionFactorTop.ValueAsString)), "</b>", "")), "  /  "), Interaction.IIf(!mSection.TrayGeometryData.ConstrictionFactorBottom.InRange(Conversions.ToDouble(mSection.TrayGeometryData.ConstrictionFactorBottom.ValueAsString)), "<b>", "")), mSection.TrayGeometryData.ConstrictionFactorBottom.ValueAsString), Interaction.IIf(!mSection.TrayGeometryData.ConstrictionFactorBottom.InRange(Conversions.ToDouble(mSection.TrayGeometryData.ConstrictionFactorBottom.ValueAsString)), "</b>", "")), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			}
			AppendDividerLine();
		}

		private void RenderBlockTitle(CSection aSection)
		{
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			switch (aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				PrintRow("Tray Panels", string.Empty, "A", string.Empty, string.Empty, string.Empty, "Downcomer", string.Empty, "Side", string.Empty, string.Empty);
				break;
			case 2:
				PrintRow("Tray Panels", string.Empty, "A", "B", string.Empty, string.Empty, "Downcomer", string.Empty, "Side", "Center", string.Empty);
				break;
			case 3:
				PrintRow("Tray Panels", string.Empty, "A", "B", "C", string.Empty, "Downcomer", string.Empty, "Side", string.Empty, "Off-Cntr");
				break;
			case 4:
				PrintRow("Tray Panels", string.Empty, "A", "B", "C", "D", "Downcomer", string.Empty, "Side", "Center", "Off-Cntr");
				break;
			}
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private void RenderTrayDetailData()
		{
			PrintTextBold("Detailed Hydraulics: " + mSection.fluidData.FluidName.ValueAsString, 0);
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 4f);
			short num = mStartLoad;
			short num2 = mEndLoad;
			checked
			{
				for (short num3 = num; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					RenderCase(num3);
				}
			}
		}

		private void PrintTextBold(string aValue, short aFontSize = 0)
		{
			if (aFontSize == 0)
			{
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			}
			else
			{
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, aFontSize);
			}
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput(aValue + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private void PrintRow(string aLabel1, string aUnit1, object aA, object aB, object aC, object aD, string aLabel2, string aUnit2, object aSide, object aCenter, object aOffCenter)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 8f);
			Box.SelectionTabs = new int[9] { 14, 167, 217, 267, 317, 367, 500, 550, 600 };
			AppendToOutput("\t" + aLabel1);
			if (Strings.Len(aUnit1) != 0)
			{
				AppendToOutput(" " + aUnit1);
			}
			if (Strings.Len(aLabel1) != 0)
			{
				AppendToOutput(": ");
			}
			switch (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				PrintValue(RuntimeHelpers.GetObjectValue(aA), Box);
				AppendToOutput("\t");
				AppendToOutput("\t");
				AppendToOutput("\t");
				break;
			case 2:
				PrintValue(RuntimeHelpers.GetObjectValue(aA), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aB), Box);
				AppendToOutput("\t");
				AppendToOutput("\t");
				break;
			case 3:
				PrintValue(RuntimeHelpers.GetObjectValue(aA), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aB), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aC), Box);
				AppendToOutput("\t");
				break;
			case 4:
				PrintValue(RuntimeHelpers.GetObjectValue(aA), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aB), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aC), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aD), Box);
				break;
			}
			AppendToOutput("\t" + aLabel2);
			if (Strings.Len(aUnit2) != 0)
			{
				AppendToOutput(" " + aUnit2);
			}
			if (Strings.Len(aLabel2) != 0)
			{
				AppendToOutput(": ");
			}
			switch (mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				PrintValue(RuntimeHelpers.GetObjectValue(aSide), Box);
				AppendToOutput("\t");
				AppendToOutput("\t\r\n");
				break;
			case 2:
				PrintValue(RuntimeHelpers.GetObjectValue(aSide), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aCenter), Box);
				AppendToOutput("\t\r\n");
				break;
			case 3:
				PrintValue(RuntimeHelpers.GetObjectValue(aSide), Box);
				AppendToOutput("\t");
				PrintValue(RuntimeHelpers.GetObjectValue(aOffCenter), Box);
				AppendCarriageReturnLinefeed();
				break;
			case 4:
				PrintValue(RuntimeHelpers.GetObjectValue(aSide), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aCenter), Box);
				PrintValue(RuntimeHelpers.GetObjectValue(aOffCenter), Box);
				AppendCarriageReturnLinefeed();
				break;
			}
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(mSection, aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			AppendThickLine();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[2] { 100, 433 };
			string text = "TRAY DETAILED Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " ";
			if (Strings.Len(aSection.sectionRemark.RawValue) > 0)
			{
				text += aSection.sectionRemark.RawValue;
			}
			AppendToOutput(text + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
		}
	}
}
