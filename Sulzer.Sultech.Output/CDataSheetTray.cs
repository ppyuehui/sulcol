using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheetTray : SheetBase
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
				return "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection)) + ": " + mSection.GeometryData.GeometryName + " (Load " + Conversions.ToString((int)mStartLoad) + " - Load " + Conversions.ToString((int)mEndLoad) + ")";
			}
			set
			{
				base.Name = value;
			}
		}

		public CDataSheetTray()
		{
			mStartLoad = 1;
			mEndLoad = 1;
		}

		private void RenderDataSheet(short aPageNr = 1, short aTotalPages = 1)
		{
			RenderHeader();
			RenderTitle(mSection);
			RenderData(mSection, mSection.fluidData, mStartLoad, mEndLoad);
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 68);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 66);
			}
		}

		private void RenderData(CSection aSection, CFluidData aFluidData, short aStartElement, short aEndElement)
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
			CTrayDetailedResult aDetail = (CTrayDetailedResult)NewLateBinding.LateGet(NewLateBinding.LateGet(aSection.trayCases[aStartElement], null, "ResultElement", new object[0], null, null, null), null, "DetailedResult", new object[0], null, null, null);
			Collection collection = new Collection();
			short num = aEndElement;
			short num2 = aStartElement;
			checked
			{
				while (num2 <= num && num2 <= aSection.trayCases.Count)
				{
					CSection cSection = aSection;
					collection.Add(RuntimeHelpers.GetObjectValue(cSection.trayCases[num2]));
					cSection = null;
					num2 = (short)unchecked(num2 + 1);
				}
				short num3 = (short)collection.Count;
				for (short num4 = (short)(num3 + 1); num4 <= 6; num4 = (short)unchecked(num4 + 1))
				{
					collection.Add(new CTrayCase());
				}
				PrintTextBold(Conversions.ToString(Operators.ConcatenateObject("Geometry: " + mSection.TrayGeometryData.GeometryName, Interaction.IIf(Operators.CompareString(mSection.TrayGeometryData.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0, " VGPlus Tray", ""))));
				if (cTrayGeometry.IsBaffleTrayDesign)
				{
					RenderTrayGeometryDataBlockBaffleTray(cTrayGeometry);
				}
				else
				{
					RenderTrayGeometryDataBlock(cTrayGeometry);
				}
				AppendDividerLine();
				if (cTrayGeometry.IsShellCsDesign)
				{
					RenderCsDataShell(cTrayGeometry, aDetail);
				}
				else if (cTrayGeometry.IsBaffleTrayDesign)
				{
					RenderBaffleData(cTrayGeometry);
				}
				else
				{
					RenderDcData(cTrayGeometry, aDetail);
				}
				AppendDividerLine();
				RenderFluidDataInput(aSection.fluidData, collection, num3);
				AppendDividerLine();
				PrintTextBold("Hydraulic Data");
				if (cTrayGeometry.IsBaffleTrayDesign)
				{
					RenderHydraulicDataBaffleTray(collection, num3, cTrayGeometry.IsShowerTray, (Operators.CompareString(cTrayGeometry.TrayType.RawValue, "Baffle Tray", TextCompare: false) == 0 && cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 1) ? true : false);
				}
				else
				{
					RenderCHydraulicDataDcAndShell(collection, num3, cTrayGeometry.IsShellCsDesign);
				}
				AppendDividerLine();
				if (mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue)
				{
					PrintSectionRow("Number of trays", string.Empty, cTrayGeometry.NumberOfTrays, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
				}
				else
				{
					PrintSectionRow("NTS", string.Empty, cTrayGeometry.NTSReq, "Tray Efficiency", cTrayGeometry.Efficency.Label, cTrayGeometry.Efficency, "Number of trays", string.Empty, cTrayGeometry.NumberOfTrays);
				}
			}
		}

		private void RenderHydraulicDataBaffleTray(Collection aTrayCases, short aCaseCount, bool aIsShowerdeck, bool aIsMultipass)
		{
			PrintDataRow("Flood", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("System Limit", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "Systemlimit", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Pressure Drop", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)));
			if (!aIsMultipass)
			{
				PrintDataRow("Liquid on Tray", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "ClearLiquidHeight", new object[0], null, null, null)), string.Empty)));
			}
			PrintDataRow("Flow Parameter", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "FlowParameter", new object[0], null, null, null)), string.Empty)));
			if (aIsShowerdeck)
			{
				PrintDataRow("Liquid through Holes", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "FractionThroughHoles", new object[0], null, null, null)), string.Empty)));
			}
		}

		private void RenderCHydraulicDataDcAndShell(Collection aTrayCases, short aCaseCount, bool aIsShellCsDesign)
		{
			if (aIsShellCsDesign)
			{
				PrintDataRow("Jet Flood", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "UsefulCapacity", new object[0], null, null, null)), string.Empty)));
				PrintDataRow("Dowmcomer Flood", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "DCVelocityInPercent", new object[0], null, null, null)), string.Empty)));
			}
			else
			{
				PrintDataRow("Jet Flood", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null)), string.Empty)));
				PrintDataRow("Downcomer Flood", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "SmallerDCVelocityInPercent", new object[0], null, null, null)), string.Empty)));
			}
			PrintDataRow("Downcomer Froth Backup", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "DCFrothBackupInPercent", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Downcomer Clear Liquid", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "DCClearLiquid", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Weir Loading", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "Weirloading", new object[0], null, null, null)), string.Empty)));
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
			{
				PrintDataRow("DryDrop", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "DryDrop", new object[0], null, null, null)), string.Empty)));
			}
			else
			{
				PrintDataRow("DryDrop", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "DryDropHotLiquid", new object[0], null, null, null)), string.Empty)));
			}
			PrintDataRow("Pressure Drop", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[1], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[2], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[3], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[4], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[5], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aCaseCount >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(aTrayCases[6], null, "ResultElement", new object[0], null, null, null), null, "PressureDrop", new object[0], null, null, null)), string.Empty)));
		}

		private void RenderBaffleData(CTrayGeometry aGeometry)
		{
			string empty = string.Empty;
			string aValue = string.Empty;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int num = aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			CTrayGeometry cTrayGeometry = aGeometry;
			switch (cTrayGeometry.TrayType.RawValue)
			{
			case "Showerdeck":
				flag = true;
				aValue = "Showerdeck";
				break;
			case "Baffle Tray":
				flag = true;
				aValue = ((num != 1) ? (cTrayGeometry.NumberOfPasses.ValueAsString + " Pass Baffle Tray") : "Side to Side Baffle Tray");
				break;
			case "DiDo Tray":
				flag2 = true;
				aValue = "Disk and Donut";
				break;
			case "Dualflow":
				flag3 = true;
				aValue = "Dualflow";
				break;
			}
			PrintTextBold("Baffle Dimensional Data");
			Print2ColumnSectionRow("Type", empty, aValue, empty, empty, empty);
			if (cTrayGeometry.IsShowerTray)
			{
				PrintSectionRow("Weir Height", cTrayGeometry.BaffleTray.WeirHeight.Label, cTrayGeometry.BaffleTray.WeirHeight, "Overlap", cTrayGeometry.BaffleTray.OverlapArea.Label, cTrayGeometry.BaffleTray.OverlapArea, empty, empty, empty);
			}
			else if (!flag3)
			{
				PrintSectionRow("Weir Height", cTrayGeometry.BaffleTray.WeirHeight.Label, cTrayGeometry.BaffleTray.WeirHeight, empty, empty, empty, empty, empty, empty);
			}
			if (flag2)
			{
				PrintSectionRow("Disk Diameter", cTrayGeometry.BaffleTray.BaffleWidthA.Label, cTrayGeometry.BaffleTray.BaffleWidthA, "Donut Width", cTrayGeometry.BaffleTray.BaffleWidthB.Label, cTrayGeometry.BaffleTray.BaffleWidthB, empty, empty, empty);
			}
			else if (flag)
			{
				PrintSectionRow("Baffle Width A", cTrayGeometry.BaffleTray.BaffleWidthA.Label, cTrayGeometry.BaffleTray.BaffleWidthA, Conversions.ToString(Interaction.IIf(num > 1, "Baffle Width B", empty)), Conversions.ToString(Interaction.IIf(num > 1, cTrayGeometry.BaffleTray.BaffleWidthB.Label, empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, cTrayGeometry.BaffleTray.BaffleWidthB, empty)), Conversions.ToString(Interaction.IIf(num > 2, "Baffle Width C", empty)), Conversions.ToString(Interaction.IIf(num > 2, cTrayGeometry.BaffleTray.BaffleWidthC.Label, empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, cTrayGeometry.BaffleTray.BaffleWidthC, empty)));
				if (num > 4)
				{
					PrintSectionRow("Baffle Width D", cTrayGeometry.BaffleTray.BaffleWidthD.Label, cTrayGeometry.BaffleTray.BaffleWidthD, Conversions.ToString(Interaction.IIf(num > 6, "Baffle Width E", empty)), Conversions.ToString(Interaction.IIf(num > 6, cTrayGeometry.BaffleTray.BaffleWidthE.Label, empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 6, cTrayGeometry.BaffleTray.BaffleWidthE, empty)), empty, empty, empty);
				}
				if (num > 2)
				{
					PrintSectionRow("Distance F", cTrayGeometry.BaffleTray.BaffleOffsetF.Label, cTrayGeometry.BaffleTray.BaffleOffsetF, Conversions.ToString(Interaction.IIf(num > 4, "Distance G", empty)), Conversions.ToString(Interaction.IIf(num > 4, cTrayGeometry.BaffleTray.BaffleOffsetG.Label, empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 4, cTrayGeometry.BaffleTray.BaffleOffsetG, empty)), Conversions.ToString(Interaction.IIf(num > 6, "Distance H", empty)), Conversions.ToString(Interaction.IIf(num > 6, cTrayGeometry.BaffleTray.BaffleOffsetH.Label, empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 6, cTrayGeometry.BaffleTray.BaffleOffsetH, empty)));
				}
			}
			if (cTrayGeometry.IsShowerTray || flag3)
			{
				PrintSectionRow("# Holes", empty, cTrayGeometry.BaffleTray.NumberOfHoles, "Hole Diameter", cTrayGeometry.BaffleTray.HoleDiameter.Label, cTrayGeometry.BaffleTray.HoleDiameter, empty, empty, empty);
			}
			AppendDividerLine();
			CValue cValue = ValueFactory.CreateAreaValue();
			CValue cValue2 = ValueFactory.CreateAreaValue();
			cValue.SI = cTrayGeometry.TowerArea.SI * cTrayGeometry.BaffleTray.OpenAreaEven.SI / 100.0;
			cValue2.SI = cTrayGeometry.TowerArea.SI * cTrayGeometry.BaffleTray.OpenAreaOdd.SI / 100.0;
			if (flag && num == 1)
			{
				PrintSectionRow("Open Area", cTrayGeometry.BaffleTray.OpenAreaEven.Label, cTrayGeometry.BaffleTray.OpenAreaEven, "Open Area", cValue.Label, cValue, "Curtain Area", cTrayGeometry.BaffleTray.CurtainAreaEven.Label, cTrayGeometry.BaffleTray.CurtainAreaEven);
				if (cTrayGeometry.IsShowerTray)
				{
					PrintSectionRow("Overlap Area", cTrayGeometry.BaffleTray.OverlapArea.Label, cTrayGeometry.BaffleTray.OverlapArea, empty, empty, empty, empty, empty, empty);
				}
			}
			else if (!flag3)
			{
				PrintSectionRow("Open Area even", cTrayGeometry.BaffleTray.OpenAreaEven.Label, cTrayGeometry.BaffleTray.OpenAreaEven, "Open Area even", cValue.Label, cValue, "Curtain Area even", cTrayGeometry.BaffleTray.CurtainAreaEven.Label, cTrayGeometry.BaffleTray.CurtainAreaEven);
				PrintSectionRow("Open Area odd", cTrayGeometry.BaffleTray.OpenAreaOdd.Label, cTrayGeometry.BaffleTray.OpenAreaOdd, "Open Area odd", cValue2.Label, cValue2, "Curtain Area odd", cTrayGeometry.BaffleTray.CurtainAreaOdd.Label, cTrayGeometry.BaffleTray.CurtainAreaOdd);
			}
			if (flag3 || cTrayGeometry.IsShowerTray)
			{
				PrintSectionRow("Hole %", cTrayGeometry.BaffleTray.HolePercent.Label, cTrayGeometry.BaffleTray.HolePercent, "Hole Density", cTrayGeometry.BaffleTray.HoleDensity.Label, cTrayGeometry.BaffleTray.HoleDensity, empty, empty, empty);
			}
			cTrayGeometry = null;
		}

		private void RenderTrayGeometryDataBlockBaffleTray(CTrayGeometry aGeometry)
		{
			string empty = string.Empty;
			string aValue = "BaffleTray";
			bool flag = false;
			CTrayGeometry cTrayGeometry = aGeometry;
			switch (cTrayGeometry.TrayType.RawValue)
			{
			case "Baffle Tray":
			case "Showerdeck":
				flag = true;
				break;
			case "Dualflow":
				aValue = "Dualflow";
				break;
			}
			if (flag)
			{
				Print2ColumnSectionRow("Deck Type", empty, aValue, "Number of Passes", empty, cTrayGeometry.NumberOfPasses);
			}
			else
			{
				Print2ColumnSectionRow("Deck Type", empty, aValue, empty, empty, empty);
			}
			Print2ColumnSectionRow("Tray Thickness", cTrayGeometry.Thickness.Label, cTrayGeometry.Thickness, "Material", empty, cTrayGeometry.MaterialType);
			Print2ColumnSectionRow("Inner Diameter", cTrayGeometry.Diameter.Label, cTrayGeometry.Diameter, "Tower Area", cTrayGeometry.TowerArea.Label, cTrayGeometry.TowerArea);
			Print2ColumnSectionRow("Tray Spacing", cTrayGeometry.TraySpacing.Label, cTrayGeometry.TraySpacing, empty, empty, empty);
			cTrayGeometry = null;
		}

		private void RenderTrayGeometryDataBlock(CTrayGeometry aGeometry)
		{
			string rawValue = aGeometry.TrayType.RawValue;
			if (Operators.CompareString(rawValue, "SIEVE", TextCompare: false) == 0)
			{
				PrintSectionRow("Deck Type", string.Empty, aGeometry.TrayType, "Tray Thickness", aGeometry.Thickness.Label, aGeometry.Thickness, "Hole Density", aGeometry.ValveDensity.Label, aGeometry.ValveDensity);
				PrintSectionRow("Number of Passes", string.Empty, aGeometry.NumberOfPasses, "Material", string.Empty, aGeometry.MaterialType, "Hole Diam.", aGeometry.ValveLift.Label, aGeometry.ValveLift);
				PrintSectionRow("Inner Diameter", aGeometry.Diameter.Label, aGeometry.Diameter, "Tower Area", aGeometry.TowerArea.Label, aGeometry.TowerArea, "Holes", string.Empty, aGeometry.NumberOfPerforations);
			}
			else if (Operators.CompareString(rawValue, "BUBCAP", TextCompare: false) == 0)
			{
				PrintSectionRow("Deck Type", string.Empty, aGeometry.TrayType, "Tray Thickness", aGeometry.Thickness.Label, aGeometry.Thickness, "Cap Density", aGeometry.ValveDensity.Label, aGeometry.ValveDensity);
				PrintSectionRow("Number of Passes", string.Empty, aGeometry.NumberOfPasses, "Material", string.Empty, aGeometry.MaterialType, "Cap Size", aGeometry.ValveLift.Label, aGeometry.ValveLift);
				PrintSectionRow("Inner Diameter", aGeometry.Diameter.Label, aGeometry.Diameter, "Tower Area", aGeometry.TowerArea.Label, aGeometry.TowerArea, "Caps", string.Empty, aGeometry.NumberOfPerforations);
			}
			else
			{
				PrintSectionRow("Deck Type", string.Empty, aGeometry.TrayType, "Tray Thickness", aGeometry.Thickness.Label, aGeometry.Thickness, "Valve Density", aGeometry.ValveDensity.Label, aGeometry.ValveDensity);
				PrintSectionRow("Number of Passes", string.Empty, aGeometry.NumberOfPasses, "Material", string.Empty, aGeometry.MaterialType, "Valve Lift", aGeometry.ValveLift.Label, aGeometry.ValveLift);
				PrintSectionRow("Inner Diameter", aGeometry.Diameter.Label, aGeometry.Diameter, "Tower Area", aGeometry.TowerArea.Label, aGeometry.TowerArea, "Valves", string.Empty, aGeometry.NumberOfPerforations);
			}
			PrintSectionRow("Tray Spacing", aGeometry.TraySpacing.Label, aGeometry.TraySpacing, "Active Area", aGeometry.BubblingArea.Label, aGeometry.BubblingArea, "Open Area", aGeometry.SlotArea.Label, aGeometry.SlotArea);
			PrintSectionRow(string.Empty, string.Empty, string.Empty, "Active Area", aGeometry.BubblingAreaInPercent.Label, aGeometry.BubblingAreaInPercent, "Open Area", aGeometry.OpenArea.Label, aGeometry.OpenArea);
			if ((Operators.CompareString(Strings.UCase(Strings.Mid(aGeometry.TrayType.RawValue, 1, 2)), "BD", TextCompare: false) == 0) | (Operators.CompareString(Strings.UCase(Strings.Mid(aGeometry.TrayType.RawValue, 1, 1)), "R", TextCompare: false) == 0))
			{
				PrintSectionRow("Valve Thickn. heavy", aGeometry.ValveThickness.Label, aGeometry.ValveThickness, "Valve Thickn. light", aGeometry.ValveThicknessLightValves.Label, aGeometry.ValveThicknessLightValves, "Heavy Valves Ratio", aGeometry.ValveRatioHeavyValves.Label, aGeometry.ValveRatioHeavyValves);
			}
			if (Operators.CompareString(aGeometry.DowncomerType.RawValue, "CARTRIDGE", TextCompare: false) == 0)
			{
				PrintSectionRow("Cartridge Type", string.Empty, aGeometry.CartridgeIndex.get_RawValue(aForceThrough: false), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			}
		}

		private void RenderCsDataShell(CTrayGeometry aGeometry, CTrayDetailedResult aDetail)
		{
			CIntegerValue cIntegerValue = new CIntegerValue();
			cIntegerValue.set_RawValue(aForceThrough: false, (short)1);
			string empty = string.Empty;
			PrintTextBold("Downcomer Dimensional Data");
			PrintDowncomerRow(cIntegerValue, "Type: " + aGeometry.DowncomerType.ValueAsString, empty, empty, empty, empty, empty, empty, empty, aSuppressColon: true);
			PrintDowncomerRow(cIntegerValue, "Number of Calming Sections:", empty, aGeometry.CalmingSection.NumberOfCalmingSections, empty, empty, empty, empty, empty, aSuppressColon: true);
			PrintDowncomerRow(cIntegerValue, "Top Width ", aGeometry.CalmingSection.TopWidth.Label, aGeometry.CalmingSection.TopWidth, empty, empty);
			PrintDowncomerRow(cIntegerValue, "Bottom Width ", aGeometry.CalmingSection.BottomWidth.Label, aGeometry.CalmingSection.BottomWidth, empty, empty);
			if (Operators.CompareString(aGeometry.DowncomerType.ValueAsString, "CS NORMAL", TextCompare: false) == 0)
			{
				PrintDowncomerRow(cIntegerValue, "Top Length ", aGeometry.CalmingSection.TopLength.Label, aGeometry.CalmingSection.TopLength, empty, empty);
				PrintDowncomerRow(cIntegerValue, "Bottom Length ", aGeometry.CalmingSection.BottomLength.Label, aGeometry.CalmingSection.BottomLength, empty, empty);
			}
			PrintDowncomerRow(cIntegerValue, "Calming Section Height ", aGeometry.CalmingSection.CSHeight.Label, aGeometry.CalmingSection.CSHeight, empty, empty);
			PrintDowncomerRow(cIntegerValue, "Outlet Weir Height ", aGeometry.CalmingSection.WeirHeight.Label, aGeometry.CalmingSection.WeirHeight, empty, empty);
			PrintDowncomerRow(cIntegerValue, "Outlet Weir Length", aGeometry.CalmingSection.WeirLength.Label, aGeometry.CalmingSection.WeirLength, empty, empty);
			PrintDowncomerRow(cIntegerValue, "Downcomer Spout Area", aGeometry.CalmingSection.SpoutArea.Label, aGeometry.CalmingSection.SpoutArea, empty, empty);
			CValue cValue = ValueFactory.CreateAreaValue(aGeometry.TowerArea.get_RawValue(mdlSulcolGlobals.UnitType.US) / 100.0 * aGeometry.CalmingSection.ActualCsaPercent.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 9999.0);
			PrintDowncomerRow(cIntegerValue, "Downcomer Top Area", aGeometry.TowerArea.Label, cValue, empty, empty, "Downcomer Area", aGeometry.CalmingSection.ActualCsaPercent.Label, aGeometry.CalmingSection.ActualCsaPercent);
			CValue aCol = ValueFactory.CreateAreaValue(cValue.get_RawValue(mdlSulcolGlobals.UnitType.US) * aGeometry.CalmingSection.BottomToTopAreaRatio.get_RawValue(mdlSulcolGlobals.UnitType.US) / 100.0, cValue.get_RawValue(mdlSulcolGlobals.UnitType.US) / 2.0, cValue.get_RawValue(mdlSulcolGlobals.UnitType.US));
			PrintDowncomerRow(cIntegerValue, "Downcomer Bottom Area", aGeometry.TowerArea.Label, aCol, empty, empty);
		}

		private void RenderDcData(CTrayGeometry aGeometry, CTrayDetailedResult aDetail)
		{
			string aLabel = string.Empty;
			string aLabel2 = string.Empty;
			string aLabel3 = string.Empty;
			string text = string.Empty;
			if (Operators.CompareString(aGeometry.DowncomerType.RawValue, "CUSTOM", TextCompare: false) == 0)
			{
				text = "        ----- CUSTOM OVERRIDES EMPLOYED -----";
			}
			PrintTextBold("Downcomer Dimensional Data" + text);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Type: " + aGeometry.DowncomerType.ValueAsString, string.Empty, "Side", "Center", "Off-Center (inboard/outboard)", "", "", null, aSuppressColon: true);
			if (aGeometry.HasVaporTunnel.RawValue)
			{
				aLabel = "Vapor Tunnel selected";
			}
			object obj = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth;
			object obj2 = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth;
			object obj3 = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth;
			if (Operators.CompareString(aGeometry.DowncomerType.RawValue, "CUSTOM", TextCompare: false) == 0)
			{
				obj = "*";
				obj2 = "*";
				obj3 = "*";
			}
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Top Width", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.Label, RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(obj2), RuntimeHelpers.GetObjectValue(obj3), aLabel);
			if (aGeometry.IsSweptBack)
			{
				aLabel2 = "Swept Back Weir selected";
				aLabel3 = $"A= {aGeometry.SweptBackA.ValueAsString}  B= {aGeometry.SweptBackB.ValueAsString}  S= {aGeometry.SweptBackS.ValueAsString} {aGeometry.SweptBackA.Label}";
			}
			else if (Operators.CompareString(aGeometry.WeirType.RawValue, "Stepped", TextCompare: false) == 0)
			{
				aLabel2 = "Stepped Weir selected";
				aLabel3 = string.Empty;
			}
			obj = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth;
			obj2 = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth;
			obj3 = aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth;
			if (Operators.CompareString(aGeometry.DowncomerType.RawValue, "CUSTOM", TextCompare: false) == 0)
			{
				obj = "*";
				obj2 = "*";
				obj3 = "*";
			}
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Bottom Width", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.Label, RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(obj2), RuntimeHelpers.GetObjectValue(obj3), aLabel2);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Clearance Height", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.Label, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight, aLabel3);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Outlet Weir Height", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.Label, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Outlet Weir Length", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.Label, RuntimeHelpers.GetObjectValue(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirLength, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.ValueAsString + "</b>")), RuntimeHelpers.GetObjectValue(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirLength, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.ValueAsString + "</b>")), Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthInboard.ValueAsString, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.ValueAsString + "</b>"), " / "), Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirLengthOutboard.ValueAsString, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.ValueAsString + "</b>")));
			string rawValue = aGeometry.DowncomerType.RawValue;
			if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 2)
			{
				PrintDowncomerRow(aGeometry.NumberOfPasses, "Centerline Distance to Tower Wall ", aGeometry.OffCenterDistanceTop.Label, string.Empty, string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(aGeometry.OffCenterDistanceTop.ValueAsString, aGeometry.OffCenterDistanceBtm.ValueAsString, TextCompare: false) == 0, aGeometry.OffCenterDistanceTop.ValueAsString, aGeometry.OffCenterDistanceTop.ValueAsString + " / " + aGeometry.OffCenterDistanceBtm.ValueAsString)));
			}
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Inlet Weir Height", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.Label, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).InletWeirHeight, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).InletWeirHeight);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Rec. Pan Depth", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.Label, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Pan Width", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth.Label, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Radius Tip", string.Empty, GetYesOrNo(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue), GetYesOrNo(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue), GetYesOrNo(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips.RawValue));
			AppendDividerLine();
			PrintTextBold("Downcomer Calculated Output");
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Downcomer Top Area", aDetail.get_trayDetailedResultElement("Side").DCTopArea.Label, aDetail.get_trayDetailedResultElement("Side").DCTopArea, aDetail.get_trayDetailedResultElement("Center").DCTopArea, aDetail.get_trayDetailedResultElement("OffCenter").DCTopArea, "Downcomer Area", aDetail.get_trayDetailedResultElement("Side").DCArea.Label, aDetail.get_trayDetailedResultElement("Side").DCArea);
			PrintDowncomerRow(aGeometry.NumberOfPasses, "Downcomer Bottom Area", aDetail.get_trayDetailedResultElement("Side").DCBottomArea.Label, aDetail.get_trayDetailedResultElement("Side").DCBottomArea, aDetail.get_trayDetailedResultElement("Center").DCBottomArea, aDetail.get_trayDetailedResultElement("OffCenter").DCBottomArea, "Downcomer Area", aDetail.get_trayDetailedResultElement("Side").DCAreaInPercent.Label, aDetail.get_trayDetailedResultElement("Side").DCAreaInPercent);
			if (!IsCustomerPrintout & (Operators.CompareString(aGeometry.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) != 0))
			{
				PrintDowncomerRow(aGeometry.NumberOfPasses, "Clearance Length", aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.Label, RuntimeHelpers.GetObjectValue(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceLength, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceBlanking.ValueAsString + "</b>")), RuntimeHelpers.GetObjectValue(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceBlanking.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceLength, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceBlanking.ValueAsString + "</b>")), Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingInboard.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthInboard.ValueAsString, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingInboard.ValueAsString + "</b>"), " / "), Interaction.IIf(aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingOutboard.US == 0.0, aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceLengthOutboard.ValueAsString, "<b>" + aGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceBlankingOutboard.ValueAsString + "</b>")));
			}
		}

		private void RenderFluidDataInput(CFluidData aFluidData, Collection aTrayCasesCollection, short aNumberOfValidTrayCases)
		{
			Collection collection = aTrayCasesCollection;
			short num = aNumberOfValidTrayCases;
			PrintTextBold("Fluid Data: " + aFluidData.FluidName.ValueAsString);
			PrintDataRow(string.Empty, string.Empty, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, Strings.Left(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "Description", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), 10), string.Empty)));
			AppendTitleLine("Gas:");
			PrintDataRow("Flow Multiplier", "[%]", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "FlowMultiplierGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Mult. Gas Rate", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "gasFlow", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "gasFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Density", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "RhoG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Viscosity", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "EtaG", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("QV", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateGas", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "FlowMultiplierGas", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)));
			AppendTitleLine("Liquid:");
			PrintDataRow("Flow Multiplier", "[%]", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Mult. Liquid Rate", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "liquidFlow", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "liquidFlow", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Density", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "RhoL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Surface Tension", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "Sigma", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("Viscosity", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "EtaL", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null)), string.Empty)));
			PrintDataRow("QL", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "Label", new object[0], null, null, null)), Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[1], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[2], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[3], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[4], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[5], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "fluidElement", new object[0], null, null, null), null, "VolumetricFlowrateLiquid", new object[0], null, null, null), null, "ValueAsString", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(collection[6], null, "FlowMultiplierLiquid", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)), 100), string.Empty)));
			PrintDataRow("System Factor", aFluidData.Systemfactor.Label, aFluidData.Systemfactor.ValueAsString, RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 2, aFluidData.Systemfactor.ValueAsString, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 3, aFluidData.Systemfactor.ValueAsString, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 4, aFluidData.Systemfactor.ValueAsString, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 5, aFluidData.Systemfactor.ValueAsString, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(num >= 6, aFluidData.Systemfactor.ValueAsString, string.Empty)));
			collection = null;
		}

		private void PrintDataRow(string aLabel, string aUnit, object aLoad1, object aLoad2, object aLoad3, object aLoad4, object aLoad5, object aLoad6)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[7] { 7, 207, 280, 353, 427, 500, 573 };
			AppendToOutput("\t" + aLabel);
			if (Strings.Len(aUnit) != 0)
			{
				AppendToOutput(" " + aUnit);
			}
			if (Strings.Len(aLabel) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad1), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad2), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad3), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad4), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad5), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aLoad6), Box);
			AppendCarriageReturnLinefeed();
		}

		private void Print2ColumnSectionRow(string aLabel1, string aUnit1, object aValue1, string aLabel2, string aUnit2, object aValue2)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[4] { 7, 160, 350, 460 };
			AppendToOutput("\t" + aLabel1);
			if (Strings.Len(aUnit1) != 0)
			{
				AppendToOutput(" " + aUnit1);
			}
			if (Strings.Len(aLabel1) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aValue1), Box);
			AppendToOutput("\t" + aLabel2);
			if (Strings.Len(aUnit2) != 0)
			{
				AppendToOutput(" " + aUnit2);
			}
			if (Strings.Len(aLabel2) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintSectionRow(string aLabel1, string aUnit1, object aValue1, string aLabel2, string aUnit2, object aValue2, string aLabel3, string aUnit3, object aValue3)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[6] { 7, 160, 240, 380, 460, 593 };
			AppendToOutput("\t" + aLabel1);
			if (Strings.Len(aUnit1) != 0)
			{
				AppendToOutput(" " + aUnit1);
			}
			if (Strings.Len(aLabel1) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aValue1), Box);
			AppendToOutput("\t" + aLabel2);
			if (Strings.Len(aUnit2) != 0)
			{
				AppendToOutput(" " + aUnit2);
			}
			if (Strings.Len(aLabel2) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			AppendToOutput("\t" + aLabel3);
			if (Strings.Len(aUnit3) != 0)
			{
				AppendToOutput(" " + aUnit3);
			}
			if (Strings.Len(aLabel3) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aValue3), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintDowncomerRow(CIntegerValue aNumberOfPasses, string aLabel, string aUnit, object aCol1, object aCol2, object aCol3, string aLabel2 = "", string aUnit2 = "", object aValue2 = null, bool aSuppressColon = false)
		{
			string text = ": ";
			if (aSuppressColon)
			{
				text = string.Empty;
			}
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[6] { 7, 240, 313, 387, 433, 507 };
			switch (aNumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				if (Operators.CompareString(aUnit, string.Empty, TextCompare: false) != 0)
				{
					AppendToOutput("\t" + aLabel + " " + aUnit + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
				}
				else
				{
					AppendToOutput("\t" + aLabel + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
				}
				break;
			case 2:
				if (Operators.CompareString(aUnit, string.Empty, TextCompare: false) != 0)
				{
					AppendToOutput("\t" + aLabel + " " + aUnit + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol2), Box);
				}
				else
				{
					AppendToOutput("\t" + aLabel + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol2), Box);
				}
				break;
			case 3:
				if (Operators.CompareString(aUnit, string.Empty, TextCompare: false) != 0)
				{
					AppendToOutput("\t" + aLabel + " " + aUnit + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol3), Box);
				}
				else
				{
					AppendToOutput(Conversions.ToString(Operators.ConcatenateObject("\t" + aLabel, Interaction.IIf(Operators.CompareString(aLabel, string.Empty, TextCompare: false) == 0, " ", text))));
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol3), Box);
				}
				break;
			case 4:
				if (Operators.CompareString(aUnit, string.Empty, TextCompare: false) != 0)
				{
					AppendToOutput("\t" + aLabel + " " + aUnit + text);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol2), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol3), Box);
				}
				else
				{
					AppendToOutput(Conversions.ToString(Operators.ConcatenateObject("\t" + aLabel, Interaction.IIf(Operators.CompareString(aLabel, string.Empty, TextCompare: false) == 0, " ", text))));
					PrintValue(RuntimeHelpers.GetObjectValue(aCol1), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol2), Box);
					PrintValue(RuntimeHelpers.GetObjectValue(aCol3), Box);
				}
				break;
			}
			if (Operators.CompareString(aLabel2, string.Empty, TextCompare: false) != 0)
			{
				AppendToOutput("\t" + aLabel2);
			}
			if (Operators.CompareString(aUnit2, string.Empty, TextCompare: false) != 0)
			{
				AppendToOutput(" " + aUnit2 + ": ");
			}
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(aValue2)))
			{
				PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			}
			AppendCarriageReturnLinefeed();
		}

		private void PrintTextBold(string aValue)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine(aValue);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private string GetYesOrNo(bool aValue)
		{
			return Conversions.ToString(Interaction.IIf(aValue, "Yes", "No"));
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			AppendThickLine();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[2] { 100, 367 };
			string text = " " + aSection.TrayGeometryData.DowncomerDesign.ValueAsString;
			string text2 = "TRAY DESIGN Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " ";
			if (Strings.Len(aSection.sectionRemark.RawValue) > 0)
			{
				text2 += aSection.sectionRemark.RawValue;
			}
			text2 += text;
			AppendToOutput(text2);
			AppendCarriageReturnLinefeed();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
		}
	}
}
