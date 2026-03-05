using System;
using System.Collections;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheetInternals : SheetBase
	{
		private Collection mSections;

		public Collection sections
		{
			set
			{
				mSections = value;
			}
		}

		public override string Name
		{
			get
			{
				return Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Internals Section ", NewLateBinding.LateGet(mSections[1], null, "SectionNumber", new object[0], null, null, null)), " - "), NewLateBinding.LateGet(mSections[mSections.Count], null, "SectionNumber", new object[0], null, null, null)));
			}
			set
			{
				base.Name = value;
			}
		}

		private void RenderDataSheet(Collection aSections, short aPageNr = 1, short aTotalPages = 1)
		{
			RenderHeader();
			RenderTitle(null);
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aSections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					switch (cSection.SectionType)
					{
					case CSection.eSectionType.stPacking:
						RenderPackingInternalData(cSection);
						break;
					case CSection.eSectionType.stTRAY:
						RenderTrayInternalData(cSection);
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
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, GetFooterPosition(aSections, aPrintAll: false));
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, GetFooterPosition(aSections));
			}
		}

		private short GetFooterPosition(Collection aSections, bool aPrintAll = true)
		{
			short num = default(short);
			if (aPrintAll)
			{
				switch (aSections.Count)
				{
				case 1:
					num = 75;
					break;
				case 2:
					num = 72;
					break;
				case 3:
					num = 69;
					break;
				case 4:
					num = 66;
					break;
				}
			}
			else
			{
				switch (aSections.Count)
				{
				case 1:
					num = 78;
					break;
				case 2:
					num = 75;
					break;
				case 3:
					num = 72;
					break;
				case 4:
					num = 69;
					break;
				}
			}
			return checked((short)(num - 1));
		}

		private void RenderPackingInternalData(CSection aSection)
		{
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			CDistributor cDistributor = (CDistributor)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			InternalBase internalBase2 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			CCollector cCollector = (CCollector)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			InternalBase internalBase3 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CSupport cSupport = (CSupport)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CDistributorResult cDistributorResult = (CDistributorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			_IInternalResult iInternalResult = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			CCollectorResult cCollectorResult = (CCollectorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			_IInternalResult iInternalResult2 = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			CSupportResult cSupportResult = (CSupportResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			_IInternalResult iInternalResult3 = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			bool flag = Operators.CompareString(internalBase.InternalType.ValueAsString, "VRD", TextCompare: false) == 0;
			bool flag2 = (Operators.CompareString(internalBase.InternalType.ValueAsString, "VSI", TextCompare: false) == 0) | (Operators.CompareString(internalBase.InternalType.ValueAsString, "VSIR", TextCompare: false) == 0);
			bool flag3 = (Operators.CompareString(internalBase.InternalType.ValueAsString, "VRG", TextCompare: false) == 0) | (Operators.CompareString(internalBase.InternalType.ValueAsString, "VRGF", TextCompare: false) == 0);
			bool flag4 = (Operators.CompareString(internalBase.InternalType.ValueAsString, "VRZ", TextCompare: false) == 0) | (Operators.CompareString(internalBase.InternalType.ValueAsString, "VRGS", TextCompare: false) == 0);
			PrintTitleRow(aSection);
			string aLabel = "a_AC";
			string aUnit = cDistributorResult.AAK.Label;
			string aValue = cDistributorResult.AAK.ValueAsString;
			if (flag || flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			else if (flag2)
			{
				aLabel = "d_hole";
				aUnit = cDistributorResult.HoleDiameter.Label;
				aValue = cDistributorResult.HoleDiameter.ValueAsString;
			}
			else if (flag3)
			{
				aLabel = "d_tube";
				aUnit = cDistributorResult.AAK.Label;
				aValue = cDistributorResult.AAK.ValueAsString;
			}
			PrintRow(aSection, "Type", string.Empty, internalBase.InternalType.ValueAsString, aLabel, aUnit, aValue, "Type", string.Empty, internalBase2.InternalType.ValueAsString, "Type", string.Empty, internalBase3.InternalType.ValueAsString);
			aLabel = "h_AC";
			aUnit = cDistributorResult.AK.Label;
			aValue = cDistributorResult.AK.ValueAsString;
			if (flag)
			{
				aLabel = "dist.to pack.";
				aUnit = cDistributor.HeightOverPacking.Label;
				aValue = cDistributor.HeightOverPacking.ValueAsString;
			}
			else if (flag2)
			{
				aLabel = "Height";
				aUnit = iInternalResult.Height.Label;
				aValue = iInternalResult.Height.ValueAsString;
			}
			else if (flag3)
			{
				aLabel = "h_MC";
				aUnit = cDistributorResult.HK.Label;
				aValue = cDistributorResult.HK.ValueAsString;
			}
			else if (flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			PrintRow(aSection, string.Empty, string.Empty, string.Empty, aLabel, aUnit, aValue, string.Empty, string.Empty, string.Empty, "Material", string.Empty, internalBase3.Material.ValueAsString);
			aLabel = "d_hole";
			aUnit = cDistributorResult.HoleDiameter.Label;
			aValue = cDistributorResult.HoleDiameter.ValueAsString;
			if (flag)
			{
				aLabel = "overlap";
				aUnit = string.Empty;
				aValue = cDistributor.Overlap.ValueAsString;
			}
			else if (flag2)
			{
				aLabel = "Weight";
				aUnit = iInternalResult.Weight.Label;
				aValue = iInternalResult.Weight.ValueAsString;
			}
			else if (flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			PrintRow(aSection, "Material", string.Empty, internalBase.Material.ValueAsString, aLabel, aUnit, aValue, "Material", string.Empty, internalBase2.Material.ValueAsString, "Height", iInternalResult3.Height.Label, iInternalResult3.Height.ValueAsString);
			string aLabel2 = "DPD";
			string aUnit2 = cDistributor.DripPointDensity.Label;
			string aValue2 = cDistributor.DripPointDensity.ValueAsString;
			aLabel = "n_MC";
			aUnit = string.Empty;
			aValue = cDistributor.NoOfMC.ValueAsString;
			if (flag)
			{
				aLabel2 = string.Empty;
				aUnit2 = string.Empty;
				aValue2 = string.Empty;
				aLabel = "nozzle type";
				aUnit = cDistributor.NozzleType.Label;
				aValue = cDistributor.NozzleType.ValueAsString;
			}
			else if (flag2)
			{
				aLabel = "Holdup";
				aUnit = cDistributorResult.HoldUp.Label;
				aValue = cDistributorResult.HoldUp.ValueAsString;
			}
			else if (flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			PrintRow(aSection, aLabel2, aUnit2, aValue2, aLabel, aUnit, aValue, "Height", iInternalResult2.Height.Label, iInternalResult2.Height.ValueAsString, "Weight", iInternalResult3.Weight.Label, iInternalResult3.Weight.ValueAsString);
			aLabel2 = "Quality";
			aUnit2 = string.Empty;
			aValue2 = cDistributor.Quality.ValueAsString;
			aLabel = "h_MC";
			aUnit = cDistributorResult.HK.Label;
			aValue = cDistributorResult.HK.ValueAsString;
			if (flag)
			{
				aLabel2 = string.Empty;
				aUnit2 = string.Empty;
				aValue2 = string.Empty;
				CValue cValue = ValueFactory.CreateNumberPerAreaValue();
				aLabel = "# nozzle";
				aUnit = cValue.Label;
				aValue = cDistributorResult.HoleDensityForVRD.ValueAsString;
			}
			else if (flag2)
			{
				aLabel = "Beams";
				aUnit = string.Empty;
				aValue = cDistributorResult.NumberOfBeams.ValueAsString;
			}
			else if (flag3)
			{
				aLabel = "h_total";
				aUnit = iInternalResult.Height.Label;
				aValue = iInternalResult.Height.ValueAsString;
			}
			else if (flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			PrintRow(aSection, aLabel2, aUnit2, aValue2, aLabel, aUnit, aValue, "A-free", cCollector.FreeAreaInPercent.Label, cCollector.FreeAreaInPercent.ValueAsString, "Cost-F.", iInternalResult3.CostFactor.Label, iInternalResult3.CostFactor.ValueAsString);
			aLabel = "Weight";
			aUnit = iInternalResult.Weight.Label;
			aValue = iInternalResult.Weight.ValueAsString;
			if (flag || flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			else if (flag2)
			{
				aLabel = "Bm.type";
				aUnit = string.Empty;
				aValue = cDistributorResult.BeamType.ValueAsString;
			}
			string aLabel3;
			string aValue3;
			if (Operators.CompareString(cSupportResult.NumberOfBeams.ValueAsString, "0", TextCompare: false) == 0)
			{
				aLabel3 = string.Empty;
				aValue3 = string.Empty;
			}
			else
			{
				aLabel3 = "Bm.# & type";
				aValue3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(cSupportResult.NumberOfBeams.ValueAsString, Interaction.IIf(Operators.CompareString(cSupportResult.BeamType.ValueAsString, string.Empty, TextCompare: false) == 0, string.Empty, " x ")), cSupportResult.BeamType.ValueAsString));
			}
			PrintRow(aSection, "LSL", cDistributor.Lsl.Label, cDistributor.Lsl.ValueAsString, aLabel, aUnit, aValue, "Weight", iInternalResult2.Weight.Label, iInternalResult2.Weight.ValueAsString, aLabel3, string.Empty, aValue3);
			aLabel = "Holdup";
			aUnit = cDistributorResult.HoldUp.Label;
			aValue = cDistributorResult.HoldUp.ValueAsString;
			if (flag || flag4)
			{
				aLabel = string.Empty;
				aUnit = string.Empty;
				aValue = string.Empty;
			}
			else if (flag2)
			{
				aLabel = "dp";
				aUnit = cDistributorResult.Dp.Label;
				aValue = cDistributorResult.Dp.ValueAsString;
			}
			if (Operators.CompareString(cSupportResult.NumberOfBeams.ValueAsString, "0", TextCompare: false) == 0)
			{
				aLabel3 = string.Empty;
				aValue3 = string.Empty;
			}
			else
			{
				aLabel3 = "Material";
				aValue3 = cSupport.BeamMaterial.ValueAsString;
			}
			PrintRow(aSection, "Range", "[%]", cDistributor.Lmin.ValueAsString + "-" + cDistributor.Lmax.ValueAsString, aLabel, aUnit, aValue, "Holdup", cCollectorResult.HoldUp.Label, cCollectorResult.HoldUp.ValueAsString, aLabel3, string.Empty, aValue3);
			string aUnit3;
			if (Operators.CompareString(cSupportResult.NumberOfBeams.ValueAsString, "0", TextCompare: false) == 0)
			{
				aLabel3 = string.Empty;
				aUnit3 = string.Empty;
				aValue3 = string.Empty;
			}
			else
			{
				aLabel3 = "Bm.hgt";
				aUnit3 = cSupportResult.BeamHeight.Label;
				aValue3 = cSupportResult.BeamHeight.ValueAsString;
			}
			PrintRow(aSection, "Range", cDistributorResult.LmaxAbs.Label, cDistributorResult.LminAbs.ValueAsString + "-" + cDistributorResult.LmaxAbs.ValueAsString, "LSL", cDistributorResult.LSLAbs.Label, cDistributorResult.LSLAbs.ValueAsString, "dp", cCollectorResult.Dp.Label, cCollectorResult.Dp.ValueAsString, aLabel3, aUnit3, aValue3);
			if (Operators.CompareString(cSupportResult.NumberOfBeams.ValueAsString, "0", TextCompare: false) == 0)
			{
				aLabel3 = string.Empty;
				aUnit3 = string.Empty;
				aValue3 = string.Empty;
			}
			else
			{
				aLabel3 = "Bm.wgt";
				aUnit3 = cSupportResult.BeamWeight.Label;
				aValue3 = cSupportResult.BeamWeight.ValueAsString;
			}
			PrintRow(aSection, "Cost-F.", iInternalResult.CostFactor.Label, iInternalResult.CostFactor.ValueAsString, string.Empty, string.Empty, string.Empty, "Cost-F.", iInternalResult2.CostFactor.Label, iInternalResult2.CostFactor.ValueAsString, aLabel3, aUnit3, aValue3);
			AppendDividerLine();
		}

		private void RenderTrayInternalData(CSection aSection)
		{
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			CDistributor cDistributor = (CDistributor)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			InternalBase internalBase2 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			CCollector cCollector = (CCollector)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			InternalBase internalBase3 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CSupport cSupport = (CSupport)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CDistributorResult cDistributorResult = (CDistributorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			_IInternalResult iInternalResult = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			CCollectorResult cCollectorResult = (CCollectorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			_IInternalResult iInternalResult2 = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			CSupportResult cSupportResult = (CSupportResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			_IInternalResult iInternalResult3 = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			CFeedLiquid cFeedLiquid = (CFeedLiquid)aSection.PrevSection.SectionInternals.Internals[Conversions.ToString(5)];
			CFeedGas cFeedGas = (CFeedGas)aSection.SectionInternals.Internals[Conversions.ToString(4)];
			InternalBase internalBase4 = cFeedLiquid;
			InternalBase internalBase5 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(4)];
			CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)aSection.SectionInternals.Internals[Conversions.ToString(7)];
			CDrawoffGas cDrawoffGas = (CDrawoffGas)aSection.SectionInternals.Internals[Conversions.ToString(6)];
			InternalBase internalBase6 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(7)];
			InternalBase internalBase7 = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(6)];
			PrintSectionTitle(aSection);
			if (aSection.isFirst())
			{
				PrintTrayTitleRow(aSection, "Transition", "Distributor");
				PrintTrayRow(aSection, "Type", string.Empty, internalBase2.InternalType.ValueAsString, "Type", string.Empty, internalBase.InternalType.ValueAsString, string.Empty, string.Empty, string.Empty);
				if ((Operators.CompareString(Strings.Left(internalBase2.InternalType.RawValue, 2), "SK", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(internalBase2.InternalType.RawValue, 2), "SG", TextCompare: false) == 0))
				{
					PrintTrayRow(aSection, "Material", string.Empty, internalBase2.Material.ValueAsString, "Material", string.Empty, internalBase.Material.ValueAsString, string.Empty, string.Empty, string.Empty);
				}
				else
				{
					PrintTrayRow(aSection, string.Empty, string.Empty, string.Empty, "Material", string.Empty, internalBase.Material.ValueAsString, string.Empty, string.Empty, string.Empty);
				}
				PrintTrayRow(aSection, "Height", iInternalResult2.Height.Label, iInternalResult2.Height.ValueAsString, "Nozzle Diam", cFeedLiquid.NozzleDiameter.Label, cFeedLiquid.NozzleDiameter.ValueAsString, string.Empty, string.Empty, string.Empty);
			}
			else
			{
				PrintTrayTitleRow(aSection, "Transition", "");
				PrintTrayRow(aSection, "Type", string.Empty, internalBase2.InternalType.ValueAsString, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
				if ((Operators.CompareString(Strings.Left(internalBase2.InternalType.RawValue, 2), "SK", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(internalBase2.InternalType.RawValue, 2), "SG", TextCompare: false) == 0))
				{
					PrintTrayRow(aSection, "Material", string.Empty, internalBase2.Material.ValueAsString, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
				}
				PrintTrayRow(aSection, "Height", iInternalResult2.Height.Label, iInternalResult2.Height.ValueAsString, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			}
			AppendDividerLine();
		}

		private void PrintTitleRow(CSection aSection)
		{
			PrintSectionTitle(aSection);
			PrintFlashInfo(aSection);
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			SetTabs();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("\tDistributor\t" + string.Empty);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendToOutput("\t" + string.Empty);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("\t" + string.Empty + "\tCollector\t" + string.Empty + "\tSupport\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private void PrintSectionTitle(CSection aSection)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + GetNonStandardMessage(aSection) + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private void PrintFlashInfo(CSection aSection)
		{
			CFeedLiquid cFeedLiquid = (CFeedLiquid)aSection.SectionInternals.Internals[Conversions.ToString(5)];
			if (cFeedLiquid != null && cFeedLiquid.SuperheatedLiquidFeed.RawValue)
			{
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
				if (cFeedLiquid.MassPercentOfFlashToTotalVapour.US != 0.0)
				{
					AppendToOutput("  FeedFlash " + Strings.Format(cFeedLiquid.MassPercentOfFlashToTotalVapour.get_UnifiedValue(aForceThrough: false) / 100.0, "##0.00%") + "\r\n");
				}
				else
				{
					AppendToOutput("  FeedFlash \r\n");
				}
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			}
			cFeedLiquid = null;
		}

		private void PrintTrayTitleRow(CSection aSection, string aTitle1, string aTitle2)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			SetTrayTabs();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("\t" + aTitle1 + "\t" + string.Empty + "\t" + aTitle2 + "\t" + string.Empty + "\t\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private string GetNonStandardMessage(CSection aSection)
		{
			string result = "\t\t(Non standard !)";
			CDistributor cDistributor;
			CCollector cCollector;
			CSupport cSupport;
			CDistributorResult cDistributorResult;
			CCollectorResult cCollectorResult;
			CSupportResult cSupportResult;
			if (!((aSection.SectionType == CSection.eSectionType.stPacking) & (aSection.Warnings.Count > 0)))
			{
				cDistributor = (CDistributor)aSection.SectionInternals.Internals[Conversions.ToString(0)];
				cCollector = (CCollector)aSection.SectionInternals.Internals[Conversions.ToString(1)];
				cSupport = (CSupport)aSection.SectionInternals.Internals[Conversions.ToString(2)];
				cDistributorResult = (CDistributorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
				cCollectorResult = (CCollectorResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
				cSupportResult = (CSupportResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = cDistributor.Values().GetEnumerator();
					while (enumerator.MoveNext())
					{
						CValue cValue = (CValue)enumerator.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = cDistributorResult.Values().GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CValue cValue = (CValue)enumerator2.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = cCollector.Values().GetEnumerator();
					while (enumerator3.MoveNext())
					{
						CValue cValue = (CValue)enumerator3.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator4 = default(IEnumerator);
				try
				{
					enumerator4 = cCollectorResult.Values().GetEnumerator();
					while (enumerator4.MoveNext())
					{
						CValue cValue = (CValue)enumerator4.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator5 = default(IEnumerator);
				try
				{
					enumerator5 = cSupport.Values().GetEnumerator();
					while (enumerator5.MoveNext())
					{
						CValue cValue = (CValue)enumerator5.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator6 = default(IEnumerator);
				try
				{
					enumerator6 = cSupportResult.Values().GetEnumerator();
					while (enumerator6.MoveNext())
					{
						CValue cValue = (CValue)enumerator6.Current;
						if (cValue.State == ErrorState.esNone)
						{
							continue;
						}
						goto IL_02a1;
					}
				}
				finally
				{
					if (enumerator6 is IDisposable)
					{
						(enumerator6 as IDisposable).Dispose();
					}
				}
				result = string.Empty;
			}
			goto IL_02a1;
			IL_02a1:
			cDistributor = null;
			cCollector = null;
			cSupport = null;
			cDistributorResult = null;
			cCollectorResult = null;
			cSupportResult = null;
			return result;
		}

		private void SetTabs()
		{
			Box.SelectionTabs = new int[8] { 7, 100, 200, 300, 363, 457, 520, 610 };
		}

		private void SetTrayTabs()
		{
			Box.SelectionTabs = new int[6] { 7, 107, 200, 323, 377, 460 };
		}

		private void PrintRow(CSection aSection, string aLabel1, string aUnit1, string aValue1, string aLabel2, string aUnit2, string aValue2, string aLabel3, string aUnit3, string aValue3, string aLabel4, string aUnit4, string aValue4)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			SetTabs();
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) != 0)
			{
				PrintLabelValuePair(aLabel1, aUnit1, aValue1);
				PrintLabelValuePair(aLabel2, aUnit2, aValue2);
			}
			else
			{
				PrintLabelValuePair(aLabel1, aUnit1, Conversions.ToString(Interaction.IIf(Operators.CompareString(aLabel1, "Type", TextCompare: false) == 0, "NONE", string.Empty)));
				PrintLabelValuePair(aLabel2, aUnit2, string.Empty);
			}
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) != 0)
			{
				PrintLabelValuePair(aLabel3, aUnit3, aValue3);
			}
			else
			{
				PrintLabelValuePair(aLabel3, aUnit3, Conversions.ToString(Interaction.IIf(Operators.CompareString(aLabel3, "Type", TextCompare: false) == 0, "NONE", string.Empty)));
			}
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CSupportResult cSupportResult = (CSupportResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			if (Operators.CompareString(internalBase.InternalType.RawValue, "NONE", TextCompare: false) != 0)
			{
				PrintLabelValuePair(aLabel4, aUnit4, Conversions.ToString(Interaction.IIf(Operators.CompareString(aValue4, "NONE", TextCompare: false) == 0, string.Empty, aValue4)));
			}
			else if ((cSupportResult.NumberOfBeams.get_RawValue(aForceThrough: false) > 0) & ((Operators.CompareString(aLabel4, "Beams", TextCompare: false) == 0) | (Operators.CompareString(aLabel4, "Bm.type", TextCompare: false) == 0) | (Operators.CompareString(aLabel4, "Bm.hgt", TextCompare: false) == 0) | (Operators.CompareString(aLabel4, "Material", TextCompare: false) == 0)))
			{
				PrintLabelValuePair(aLabel4, aUnit4, aValue4);
			}
			else
			{
				PrintLabelValuePair(aLabel4, aUnit4, Conversions.ToString(Interaction.IIf(Operators.CompareString(aLabel4, "Type", TextCompare: false) == 0, "NONE", string.Empty)));
			}
			AppendCarriageReturnLinefeed();
			internalBase = null;
		}

		private void PrintTrayRow(CSection aSection, string aLabel1, string aUnit1, string aValue1, string aLabel2, string aUnit2, string aValue2, string aLabel3, string aUnit3, string aValue3)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			SetTrayTabs();
			PrintLabelValuePair(aLabel1, aUnit1, aValue1);
			PrintLabelValuePair(aLabel2, aUnit2, aValue2);
			PrintLabelValuePair(aLabel3, aUnit3, aValue3);
			AppendCarriageReturnLinefeed();
		}

		private void PrintLabelValuePair(string aLabel, string aUnit, string aValue)
		{
			AppendToOutput("\t" + aLabel);
			if (Strings.Len(aUnit) != 0)
			{
				AppendToOutput(" " + aUnit);
			}
			if (Strings.Len(aLabel) != 0)
			{
				AppendToOutput(": ");
			}
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput(Conversions.ToString(Operators.ConcatenateObject("\t", Interaction.IIf(Versioned.IsNumeric(aValue) & (Conversion.Val(aValue) == 0.0), string.Empty, aValue))));
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(mSections, aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			AppendThickLine();
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			Box.SelectionTabs = new int[2] { 100, 500 };
			AppendToOutput(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INTERNALS Section ", NewLateBinding.LateGet(mSections[1], null, "SectionNumber", new object[0], null, null, null)), " - "), NewLateBinding.LateGet(mSections[mSections.Count], null, "SectionNumber", new object[0], null, null, null)), "\t"), "\r\n")));
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
			AppendCarriageReturnLinefeed();
		}
	}
}
