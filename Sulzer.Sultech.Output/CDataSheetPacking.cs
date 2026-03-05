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
	public class CDataSheetPacking : SheetBase
	{
		private Collection mSections;

		private bool mPrintMinMaxLoad;

		public Collection sections
		{
			set
			{
				mSections = new Collection();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = value.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection item = (CSection)enumerator.Current;
						mSections.Add(item);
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
		}

		public override string Name
		{
			get
			{
				string text = "Packing" + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber((CSection)mSections[1]));
				checked
				{
					short num = (short)mSections.Count;
					for (short num2 = 2; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						text = text + "/" + Conversions.ToString(unchecked((int)mdlSulcolGlobals.GetPrintoutSectionNumber((CSection)mSections[num2])));
					}
					return text;
				}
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
			if (mdlSulcolGlobals.Properties.get_Prop("PrintPackingsGroupedInThrees").IsChecked())
			{
				mPrintMinMaxLoad = false;
				switch (aSections.Count)
				{
				case 1:
					RenderData((CSection)aSections[1], null, null);
					break;
				case 2:
					RenderData((CSection)aSections[1], (CSection)aSections[2], null);
					break;
				case 3:
					RenderData((CSection)aSections[1], (CSection)aSections[2], (CSection)aSections[3]);
					break;
				}
			}
			else
			{
				mPrintMinMaxLoad = true;
				RenderData((CSection)aSections[1], null, null);
			}
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 68);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 66);
			}
		}

		private void RenderFluidDataInput(CFluidData aFluidData1, CFluidData aFluidData2, CFluidData aFluidData3)
		{
			CFluidData cFluidData = aFluidData2;
			CFluidData cFluidData2 = aFluidData3;
			CSection cSection = (CSection)mSections[1];
			CSection cSection2;
			if (mSections.Count >= 2)
			{
				cSection2 = (CSection)mSections[2];
			}
			else
			{
				cSection2 = null;
				cFluidData = aFluidData1;
			}
			CSection cSection3;
			if (mSections.Count >= 3)
			{
				cSection3 = (CSection)mSections[3];
			}
			else
			{
				cSection3 = null;
				cFluidData2 = aFluidData1;
			}
			AppendDividerLine();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine("Fluid Data");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			PrintDataRow(string.Empty, string.Empty, "Top", "Btm", RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, "Top", string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, "Btm", string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, "Top", string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, "Btm", string.Empty)));
			AppendTitleLine("Gas:");
			PrintDataRow("Mult. Vapor Rate", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowG, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).FlowG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).FlowG, string.Empty)));
			PrintDataRow("Density", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoG, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).RhoG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).RhoG, string.Empty)));
			PrintDataRow("Viscosity", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaG, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).EtaG, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).EtaG, string.Empty)));
			PrintDataRow("QV", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas, string.Empty)));
			AppendTitleLine("Liquid:");
			PrintDataRow("Mult. Liquid Rate", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowL, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).FlowL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).FlowL, string.Empty)));
			PrintDataRow("Density", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoL, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).RhoL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).RhoL, string.Empty)));
			PrintDataRow("Surface Tension", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).Sigma, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).Sigma, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).Sigma, string.Empty)));
			PrintDataRow("Viscosity", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaL, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).EtaL, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).EtaL, string.Empty)));
			PrintDataRow("QL", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid, string.Empty)));
			PrintDataRow("System Factor", aFluidData1.Systemfactor.Label, aFluidData1.Systemfactor, aFluidData1.Systemfactor, RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.Systemfactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection2 != null, cFluidData.Systemfactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.Systemfactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(cSection3 != null, cFluidData2.Systemfactor, string.Empty)));
		}

		private void RenderFluidDataInputMinMax(CFluidData aFluidData1, CFlowMultiplier aFlowMultiplier)
		{
			CSection cSection = (CSection)mSections[1];
			AppendDividerLine();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine("Fluid Data");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			PrintDataRow(string.Empty, string.Empty, "Design", "Design", "Max", "Max", "Min", "Min");
			PrintDataRow(string.Empty, string.Empty, "Top", "Btm", "Top", "Btm", "Top", "Btm");
			AppendTitleLine("Gas:");
			PrintDataRow("Flow Multiplier", "[%]", "100", "100", aFlowMultiplier.GasMaxInPercent, aFlowMultiplier.GasMaxInPercent, aFlowMultiplier.GasMinInPercent, aFlowMultiplier.GasMinInPercent);
			PrintDataRow("Mult. Vapor Rate", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowG, Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMax, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMax, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowG.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMin, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowG.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMin, "########0.0"));
			PrintDataRow("Density", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoG);
			PrintDataRow("Viscosity", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaG, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaG);
			PrintDataRow("QV", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas, Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMax, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMax, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateGas.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMin, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateGas.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.GasMin, "#######0.00"));
			AppendTitleLine("Liquid:");
			PrintDataRow("Flow Multiplier", "[%]", "100", "100", aFlowMultiplier.LiquidMaxInPercent, aFlowMultiplier.LiquidMaxInPercent, aFlowMultiplier.LiquidMinInPercent, aFlowMultiplier.LiquidMinInPercent);
			PrintDataRow("Mult. Liquid Rate", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowL, Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMax, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMax, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMin, "########0.0"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).FlowL.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMin, "########0.0"));
			PrintDataRow("Density", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).RhoL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).RhoL);
			PrintDataRow("Surface Tension", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).Sigma, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).Sigma);
			PrintDataRow("Viscosity", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).EtaL, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).EtaL);
			PrintDataRow("QL", aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid.Label, aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid, aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid, Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMax, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMax, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaTop).VolumetricFlowrateLiquid.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMin, "#######0.00"), Strings.Format(aFluidData1.get_Alignment(CSection.eAlignment.eaBottom).VolumetricFlowrateLiquid.get_UnifiedValue(aForceThrough: false) * aFlowMultiplier.LiquidMin, "#######0.00"));
			PrintDataRow("System Factor", aFluidData1.Systemfactor.Label, aFluidData1.Systemfactor, aFluidData1.Systemfactor, aFluidData1.Systemfactor, aFluidData1.Systemfactor, aFluidData1.Systemfactor, aFluidData1.Systemfactor);
		}

		private void RenderData(CSection aSection1, CSection aSection2, CSection aSection3)
		{
			CFluidData aFluidData = null;
			string[] array = new string[4];
			string[] array2 = new string[4];
			string[] array3 = array;
			CPackingGeometry cPackingGeometry;
			CFluidData fluidData;
			CPackingResult calculatedResult;
			checked
			{
				for (int i = 0; i < array3.Length; i++)
				{
					string text = array3[i];
					text = string.Empty;
				}
				string[] array4 = array2;
				for (int j = 0; j < array4.Length; j++)
				{
					string text2 = array4[j];
					text2 = string.Empty;
				}
				if (aSection1 == null)
				{
					return;
				}
				cPackingGeometry = (CPackingGeometry)aSection1.GeometryData;
				fluidData = aSection1.fluidData;
				calculatedResult = aSection1.CalculatedResult;
			}
			array[1] = "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection1));
			array2[1] = aSection1.sectionRemark.ValueAsString;
			CPackingGeometry cPackingGeometry2;
			CPackingGeometry cPackingGeometry3;
			CFluidData cFluidData;
			CPackingResult cPackingResult;
			CPackingResult cPackingResult2;
			if (mPrintMinMaxLoad)
			{
				cPackingGeometry2 = cPackingGeometry;
				cPackingGeometry3 = cPackingGeometry;
				cFluidData = fluidData;
				cFluidData = fluidData;
				cPackingResult = calculatedResult;
				cPackingResult2 = calculatedResult;
				array[2] = string.Empty;
				array2[2] = string.Empty;
				array[3] = string.Empty;
				array2[3] = string.Empty;
			}
			else
			{
				if (aSection2 != null)
				{
					cPackingGeometry2 = (CPackingGeometry)aSection2.GeometryData;
					cFluidData = aSection2.fluidData;
					cPackingResult = aSection2.CalculatedResult;
					array[2] = "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection2));
					array2[2] = aSection2.sectionRemark.ValueAsString;
				}
				else
				{
					cPackingGeometry2 = new CPackingGeometry();
					cFluidData = new CFluidData();
					cPackingResult = new CPackingResult();
					array[2] = string.Empty;
					array2[2] = string.Empty;
				}
				if (aSection3 != null)
				{
					cPackingGeometry3 = (CPackingGeometry)aSection3.GeometryData;
					aFluidData = aSection3.fluidData;
					cPackingResult2 = aSection3.CalculatedResult;
					array[3] = "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection3));
					array2[3] = aSection3.sectionRemark.ValueAsString;
				}
				else
				{
					cPackingGeometry3 = new CPackingGeometry();
					aFluidData = new CFluidData();
					cPackingResult2 = new CPackingResult();
					array[3] = string.Empty;
					array2[3] = string.Empty;
				}
			}
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine(string.Empty);
			PrintSectionRow(string.Empty, array[1], array[2], array[3]);
			PrintGeometryDataRow(string.Empty, string.Empty, array2[1], array2[2], array2[3]);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine("Geometry Data");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			PrintGeometryDataRow("Geometry", string.Empty, Strings.Left(cPackingGeometry.GeometryName, 20), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, Strings.Left(cPackingGeometry2.GeometryName, 20), string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, Strings.Left(cPackingGeometry3.GeometryName, 20), string.Empty)));
			PrintGeometryDataRow("Packing Type", string.Empty, cPackingGeometry.PackingType, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.PackingType, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.PackingType, string.Empty)));
			PrintGeometryDataRow("Material", string.Empty, cPackingGeometry.MaterialType, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.MaterialType, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.MaterialType, string.Empty)));
			PrintGeometryDataRow("Column Diameter", cPackingGeometry.Diameter.Label, cPackingGeometry.Diameter, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.Diameter, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.Diameter, string.Empty)));
			PrintGeometryDataRow("Packing height", cPackingGeometry.height.Label, cPackingGeometry.height, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.height, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.height, string.Empty)));
			PrintGeometryDataRow("NTS", string.Empty, cPackingGeometry.NTSReq, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.NTSReq, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.NTSReq, string.Empty)));
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
			{
				PrintGeometryDataRow("HETP", cPackingGeometry.HETP.Label, cPackingGeometry.HETP, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.HETP, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.HETP, string.Empty)));
			}
			else
			{
				PrintGeometryDataRow("NTSM", string.Empty, cPackingGeometry.NTSMReq, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingGeometry2.NTSMReq, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingGeometry3.NTSMReq, string.Empty)));
			}
			if (mPrintMinMaxLoad)
			{
				RenderFluidDataInputMinMax(fluidData, cPackingGeometry.FlowMultiplier);
			}
			else
			{
				switch (mSections.Count)
				{
				case 1:
					RenderFluidDataInput(fluidData, null, null);
					break;
				case 2:
					RenderFluidDataInput(fluidData, cFluidData, null);
					break;
				case 3:
					RenderFluidDataInput(fluidData, cFluidData, aFluidData);
					break;
				}
			}
			AppendDividerLine();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine("Hydraulic Data");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			if (mPrintMinMaxLoad)
			{
				RenderOutputResults(calculatedResult);
				return;
			}
			PrintDataRow("Capacity", calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity, string.Empty)));
			PrintDataRow("F-Factor", calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor, string.Empty)));
			PrintDataRow("Spec. liquid load", calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, string.Empty)));
			PrintDataRow("Pressure drop", calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, string.Empty)));
			PrintDataRow("Flow Parameter", calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, string.Empty)), RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter, string.Empty)));
			AppendTitleLine(string.Empty);
			PrintDataRow("Liquid Holdup", calculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup, string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup, string.Empty)), string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).AverageHoldup, string.Empty)), string.Empty);
			PrintDataRow("Bed pressure drop", calculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.Label, calculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop, string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection2 != null, cPackingResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop, string.Empty)), string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(aSection3 != null, cPackingResult2.get_ResCase(CSection.eCase.ecDesign).PressureDrop, string.Empty)), string.Empty);
		}

		private void RenderOutputResults(CPackingResult res1)
		{
			PrintDataRow("Capacity", res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.Label, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaTop).Capacity, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaBottom).Capacity, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaTop).Capacity, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaBottom).Capacity);
			PrintDataRow("F-Factor", res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.Label, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaTop).FFactor, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaBottom).FFactor, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaTop).FFactor, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaBottom).FFactor);
			PrintDataRow("Spec. liquid load", res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.Label, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad);
			PrintDataRow("Pressure drop", res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.Label, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaTop).PressureDrop, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop);
			PrintDataRow("Flow Parameter", res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter.Label, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, res1.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, res1.get_ResCase(CSection.eCase.ecMax).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaTop).FlowParameter, res1.get_ResCase(CSection.eCase.ecMin).get_Alignment(CSection.eAlignment.eaBottom).FlowParameter);
			AppendTitleLine(string.Empty);
			PrintDataRow("Liquid Holdup", res1.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.Label, res1.get_ResCase(CSection.eCase.ecDesign).AverageHoldup, string.Empty, res1.get_ResCase(CSection.eCase.ecMax).AverageHoldup, string.Empty, res1.get_ResCase(CSection.eCase.ecMin).AverageHoldup, string.Empty);
			PrintDataRow("Bed pressure drop", res1.get_ResCase(CSection.eCase.ecDesign).PressureDrop.Label, res1.get_ResCase(CSection.eCase.ecDesign).PressureDrop, string.Empty, res1.get_ResCase(CSection.eCase.ecMax).PressureDrop, string.Empty, res1.get_ResCase(CSection.eCase.ecMin).PressureDrop, string.Empty);
		}

		private void PrintDataRow(string aLabel, string aUnit, object aDesignTop, object aDesignBtm, object aMaxTop, object aMaxBtm, object aMinTop, object aMinBtm)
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
			PrintValue(RuntimeHelpers.GetObjectValue(aDesignTop), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aDesignBtm), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aMaxTop), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aMaxBtm), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aMinTop), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aMinBtm), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintGeometryDataRow(string aLabel, string aUnit, object aSectionRemark1, object aSectionRemark2, object aSectionRemark3)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[4] { 7, 207, 353, 500 };
			AppendToOutput("\t" + aLabel);
			if (Strings.Len(aUnit) != 0)
			{
				AppendToOutput(" " + aUnit);
			}
			if (Strings.Len(aLabel) != 0)
			{
				AppendToOutput(": ");
			}
			PrintValue(RuntimeHelpers.GetObjectValue(aSectionRemark1), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aSectionRemark2), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aSectionRemark3), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintSectionRow(string aLabel, string aSectionName1, string aSectionName2, string aSectionName3)
		{
			double a = 3100.0 + (550.0 - (double)Strings.Len(aSectionName1) / 2.0);
			double a2 = 5300.0 + (550.0 - (double)Strings.Len(aSectionName2) / 2.0);
			double a3 = 7500.0 + (550.0 - (double)Strings.Len(aSectionName3) / 2.0);
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			checked
			{
				Box.SelectionTabs = new int[4]
				{
					7,
					(int)unchecked(checked((long)Math.Round(a)) / 15),
					(int)unchecked(checked((long)Math.Round(a2)) / 15),
					(int)unchecked(checked((long)Math.Round(a3)) / 15)
				};
				AppendToOutput("\t" + aLabel + "\t" + aSectionName1 + "\t" + aSectionName2 + "\t" + aSectionName3 + "\r\n");
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			}
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(mSections, aPageNr, aTotalPages);
		}

		protected override void RenderTitle(CSection aSection)
		{
			string text = Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber((CSection)mSections[1]));
			checked
			{
				short num = (short)mSections.Count;
				for (short num2 = 2; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					text = text + " / " + Conversions.ToString(unchecked((int)mdlSulcolGlobals.GetPrintoutSectionNumber((CSection)mSections[num2])));
				}
				AppendThickLine();
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
				Box.SelectionTabs[0] = 1500;
				AppendToOutput("PACKING DESIGN Section " + text + "\r\n");
				Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
				AppendThickLine();
			}
		}
	}
}
