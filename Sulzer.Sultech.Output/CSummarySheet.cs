using System;
using System.Collections;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CSummarySheet : SheetBase
	{
		private Collection mNozzleCollection;

		private Collection mHeaderCollection;

		private const int TabCol0 = 7;

		private const int TabCol1 = 47;

		private const int TabCol2 = 87;

		private const int TabCol3 = 100;

		private const int TabCol4 = 167;

		private const int TabCol5 = 187;

		private const int TabCol6 = 247;

		private const int TabCol7 = 300;

		private const int TabCol8 = 327;

		private const int TabCol9 = 367;

		private const int TabCol10 = 407;

		private const int TabCol11 = 467;

		private const int TabCol12 = 507;

		private const int TabCol13 = 573;

		public override string Name
		{
			get
			{
				return "Summary Page";
			}
			set
			{
				base.Name = value;
			}
		}

		private void RenderDataSheet(short aPageNr = 1, short aTotalPages = 1)
		{
			Printer printer = new Printer();
			mNozzleCollection = new Collection();
			mHeaderCollection = new Collection();
			RenderHeader();
			RenderTitle(null);
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				bool flag = default(bool);
				while (enumerator.MoveNext())
				{
					CSection aSection = (CSection)enumerator.Current;
					if (!flag)
					{
						PrintHeaderRow(aSection);
						flag = true;
					}
					PrintSectionRow(aSection);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			PrintTotalRows();
			if (IsInternalPrintout)
			{
				RenderHeatTransfer();
			}
			if (printer.PaperSize == 1)
			{
				if (aTotalPages == 1)
				{
					RenderFooter(aPageNr, aTotalPages, 0, 76);
				}
				else
				{
					RenderFooter(aPageNr, aTotalPages, 0, 73);
				}
			}
			else if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 75);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 0);
			}
		}

		private void RenderNozzles()
		{
			if (mNozzleCollection.Count == 0)
			{
				return;
			}
			PrintTitle("FEED AND DRAW OFF SUMMARY");
			CValue cValue = ValueFactory.CreateLoadValue();
			CValue cValue2 = ValueFactory.CreateDensityValue();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[5] { 7, 247, 327, 407, 507 };
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("\t\tGas Load\tGas Density\tLiquid Load\tLiquid Density\r\n");
			AppendToOutput("\t\t" + cValue.Label + "\t" + cValue2.Label + "\t" + cValue.Label + "\t" + cValue2.Label + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendDividerLine();
			checked
			{
				short num = (short)mNozzleCollection.Count;
				InternalBase internalBase;
				CDrawoffLiquid cDrawoffLiquid;
				CDrawoffGas cDrawoffGas;
				CFeedLiquid cFeedLiquid;
				CFeedGas cFeedGas;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					unchecked
					{
						internalBase = (InternalBase)mNozzleCollection[Conversions.ToString((int)num2)];
						string right = "--";
						string right2 = "--";
						string right3 = "--";
						string right4 = "--";
						switch (internalBase.GetInternalType())
						{
						case InternalBase.eInternalType.itDrawoffGas:
							cDrawoffGas = (CDrawoffGas)internalBase;
							right = cDrawoffGas.GasDrawoffRate.ValueAsString;
							right2 = cDrawoffGas.GasDrawoffDensity.ValueAsString;
							break;
						case InternalBase.eInternalType.itFeedGas:
							cFeedGas = (CFeedGas)internalBase;
							right = cFeedGas.GasFeedRate.ValueAsString;
							right2 = cFeedGas.GasFeedDensity.ValueAsString;
							break;
						case InternalBase.eInternalType.itDrawoffLiquid:
							cDrawoffLiquid = (CDrawoffLiquid)internalBase;
							right3 = cDrawoffLiquid.LiquidDrawoffRate.ValueAsString;
							right4 = cDrawoffLiquid.LiquidDrawoffDensity.ValueAsString;
							break;
						case InternalBase.eInternalType.itFeedLiquid:
							cFeedLiquid = (CFeedLiquid)internalBase;
							right3 = cFeedLiquid.LiquidFeedRate.ValueAsString;
							right4 = cFeedLiquid.LiquidFeedDensity.ValueAsString;
							break;
						}
						AppendToOutput(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("\t", mHeaderCollection[Conversions.ToString((int)num2)]), "\t"), right), "\t"), right2), "\t"), right3), "\t"), right4), "\r\n")));
					}
				}
				AppendDividerLine();
				cValue = null;
				cValue2 = null;
				internalBase = null;
				cDrawoffLiquid = null;
				cDrawoffGas = null;
				cFeedLiquid = null;
				cFeedGas = null;
			}
		}

		private void RenderHeatTransfer()
		{
			if (mdlSulcolGlobals.gProject.Column.Pumparounds.Count <= 0)
			{
				return;
			}
			AppendCarriageReturnLinefeed();
			PrintTitle("HEAT TRANSFER");
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[8] { 7, 47, 100, 187, 300, 367, 467, 573 };
			CPumparound cPumparound = (CPumparound)mdlSulcolGlobals.gProject.Column.Pumparounds[1];
			CPumparoundResult cPumparoundResult = (CPumparoundResult)mdlSulcolGlobals.gProject.Column.PumparoundResults[1];
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("\tPA\tBed\tTemp.Gas\tTemp.Liquid\tDuty\tkreq\tkcalc\tkreq/kcalc\r\n");
			AppendToOutput("\t\t\t" + cPumparound.GasTopTemperature.Label + "\t" + cPumparound.LiquidTopTemperature.Label + "\t" + cPumparound.Duty.Label + "\t" + cPumparoundResult.KReq.Label + "\t" + cPumparoundResult.KCalc.Label + "\t[-]\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendDividerLine();
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.Column.Pumparounds.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
					Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
					cPumparound = (CPumparound)mdlSulcolGlobals.gProject.Column.Pumparounds[num2];
					cPumparoundResult = (CPumparoundResult)mdlSulcolGlobals.gProject.Column.PumparoundResults[num2];
					AppendToOutput("\t" + Conversions.ToString(unchecked((int)num2)) + "\t" + cPumparound.TopSectionNumber.ValueAsString + "\t" + cPumparound.GasTopTemperature.ValueAsString + "\t" + cPumparound.LiquidTopTemperature.ValueAsString + "\t" + cPumparound.Duty.ValueAsString + "\t" + cPumparoundResult.KReq.ValueAsString + "\t" + cPumparoundResult.KCalc.ValueAsString + "\t" + cPumparoundResult.KReqPerKCalc.ValueAsString + "\r\n");
					AppendToOutput("\t\t" + cPumparound.BottomSectionNumber.ValueAsString + "\t" + cPumparound.GasBottomTemperature.ValueAsString + "\t" + cPumparound.LiquidBottomTemperature.ValueAsString + "\t\t\t\t\r\n");
					if (num2 < mdlSulcolGlobals.gProject.Column.Pumparounds.Count)
					{
						AppendCarriageReturnLinefeed();
					}
				}
				AppendDividerLine();
			}
		}

		private void PrintHeaderRow(CSection aSection)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[7] { 7, 87, 167, 247, 327, 407, 507 };
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			string text = Conversions.ToString(Interaction.IIf(mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue, string.Empty, "NTS"));
			AppendToOutput("\tSection\t" + text + "\tHeight\tDiameter\tMaterial\tProduct\tPressure drop\r\n");
			AppendToOutput("\t\t\t" + aSection.height.Label + "\t" + aSection.GeometryData.Diameter.Label + "\t\t\t" + mdlSulcolGlobals.gProject.Info.TotalPressureDifference.Label);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendCarriageReturnLinefeed();
			AppendDividerLine();
		}

		private void PrintSectionRow(CSection aSection)
		{
			string empty = string.Empty;
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[7] { 7, 87, 167, 247, 327, 407, 507 };
			CPackingGeometry cPackingGeometry;
			CTrayGeometry cTrayGeometry;
			CPackingResult calculatedResult;
			CValue cValue;
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
				cPackingGeometry = (CPackingGeometry)aSection.GeometryData;
				calculatedResult = aSection.CalculatedResult;
				empty = Conversions.ToString(Interaction.IIf(mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue, string.Empty, cPackingGeometry.NTSReq.ValueAsString));
				if (IsCustomerPrintout)
				{
					AppendToOutput("\t" + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + "\t" + empty + "\t" + cPackingGeometry.height.ValueAsString + "\t" + cPackingGeometry.Diameter.ValueAsString + "\t" + cPackingGeometry.MaterialType.ValueAsString + "\t" + mdlPackingCalc.Packtxt2PackObject(cPackingGeometry.PackingType.ValueAsString).SimplyfiedType + "\t" + calculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.ValueAsString);
				}
				else
				{
					AppendToOutput("\t" + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + "\t" + empty + "\t" + cPackingGeometry.height.ValueAsString + "\t" + cPackingGeometry.Diameter.ValueAsString + "\t" + cPackingGeometry.MaterialType.ValueAsString + "\t" + cPackingGeometry.PackingType.ValueAsString + "\t" + calculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.ValueAsString);
				}
				break;
			case CSection.eSectionType.stTRAY:
				cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
				cValue = ValueFactory.CreatePressureValue();
				cValue.SI = aSection.GetAveragePressureDrop() * aSection.TrayGeometryData.NumberOfTrays.US;
				empty = Conversions.ToString(Interaction.IIf(mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue, string.Empty, cTrayGeometry.NTSReq.ValueAsString));
				AppendToOutput("\t" + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + "\t" + empty + "\t\t" + cTrayGeometry.Diameter.ValueAsString + "\t" + cTrayGeometry.MaterialType.ValueAsString + "\t" + cTrayGeometry.NumberOfTrays.ValueAsString + " " + cTrayGeometry.TrayType.ValueAsString + "\t" + cValue.ValueAsString);
				break;
			}
			AppendCarriageReturnLinefeed();
			cPackingGeometry = null;
			cTrayGeometry = null;
			calculatedResult = null;
			cValue = null;
		}

		private void HandleNozzlesOfSectionRow(InternalBase.eInternalType aType, CSection aSection, string aTextInSummary, string aTextInNozzleList)
		{
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString((int)aType)];
			if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) != 0)
			{
				if (aType == InternalBase.eInternalType.itFeedLiquid)
				{
					aTextInNozzleList = GetLiquidFeedNozzleText((CFeedLiquid)internalBase);
				}
				AppendToOutput(aTextInSummary + "\r\n");
				mNozzleCollection.Add(internalBase, Conversions.ToString(checked(mNozzleCollection.Count + 1)));
				mHeaderCollection.Add(aTextInNozzleList + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)), Conversions.ToString(checked(mHeaderCollection.Count + 1)));
			}
			internalBase = null;
		}

		private string GetLiquidFeedNozzleText(CFeedLiquid aNozzle)
		{
			if (aNozzle.SuperheatedLiquidFeed.RawValue)
			{
				return "Liquid Feed (" + Conversions.ToString(Math.Round(aNozzle.MassPercentOfFlashToTotalVapour.US, 0)) + "% Flash) below Sec ";
			}
			return "Liquid Feed below Sec ";
		}

		private void PrintTotalRows()
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[2] { 7, 507 };
			AppendDividerLine();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			AppendToOutput(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("\tTop pressure\t", Interaction.IIf(mdlSulcolGlobals.gProject.Info.TopPressureDisp.US == 0.0, string.Empty, mdlSulcolGlobals.gProject.Info.TopPressureDisp.ValueAsString + " " + mdlSulcolGlobals.gProject.Info.TopPressureDisp.Label)), "\r\n")));
			AppendToOutput("\tTotal Pressure Drop\t" + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.ValueAsString + " " + mdlSulcolGlobals.gProject.Info.TotalPressureDifference.Label);
			if (Operators.CompareString(mdlSulcolGlobals.gProject.Info.TotalPressureDifference.Label, mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceDisp.Label, TextCompare: false) != 0)
			{
				AppendToOutput(" = " + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternalsDisp.ValueAsString + " " + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceDisp.Label + "\r\n");
			}
			AppendToOutput("\r\n");
			AppendDividerLine();
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			PrintTitle("SUMMARY " + Strings.UCase(mdlSulcolGlobals.gProject.Info.Item) + " " + Strings.UCase(mdlSulcolGlobals.gProject.Info.ServiceName));
		}

		private void PrintTitle(string aTitle)
		{
			AppendThickLine();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[2] { 100, 507 };
			AppendToOutput(aTitle + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
			AppendCarriageReturnLinefeed();
		}

		protected override void Finalize()
		{
			mNozzleCollection = null;
			mHeaderCollection = null;
			base.Finalize();
		}
	}
}
