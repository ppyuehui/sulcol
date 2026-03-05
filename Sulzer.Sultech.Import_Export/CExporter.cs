using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Import_Export
{
	public class CExporter
	{
		public enum eOutputType
		{
			otIntern,
			otCustomer
		}

		private const short tabletop = 3;

		private const short tableleft = 5;

		private const string REVISION = "TRK 0035  Rev. 2.02";

		private const short EXCEL_TABLE_TOP = 3;

		private const short EXCEL_TABLE_LEFT = 1;

		private void RenderAsDescription(Range aCell, string aCellText)
		{
			aCell.set_Value((object)Missing.Value, (object)aCellText);
		}

		private void RenderAsLabel(Range aCell, string aCellText)
		{
			checked
			{
				if (Operators.CompareString(Strings.Left(aCellText, 1), "[", TextCompare: false) == 0)
				{
					aCellText = Strings.Right(aCellText, Strings.Len(aCellText) - 1);
				}
				if (Operators.CompareString(Strings.Right(aCellText, 1), "]", TextCompare: false) == 0)
				{
					aCellText = Strings.Left(aCellText, Strings.Len(aCellText) - 1);
				}
				aCell.ColumnWidth = 9.14;
				aCell.set_Value((object)Missing.Value, (object)aCellText);
			}
		}

		private void RenderAsCalculatedText(Range aCell, string aCellText)
		{
			aCell.set_Value((object)Missing.Value, (object)aCellText);
		}

		private void RenderAsInputText(Range aCell, string aCellText)
		{
			aCell.set_Value((object)Missing.Value, (object)aCellText);
		}

		private void FormatExcelRange(Range aRange, short aColorIndex = 0, bool aIsBold = false, Microsoft.Office.Interop.Excel.Constants aHorizontalAlignment = Microsoft.Office.Interop.Excel.Constants.xlLeft)
		{
			Range range = aRange;
			range.Font.Size = 10;
			range.Font.Name = "Arial";
			range.Font.Bold = aIsBold;
			range.HorizontalAlignment = aHorizontalAlignment;
			range.Interior.ColorIndex = aColorIndex;
			range.Interior.Pattern = Microsoft.Office.Interop.Excel.Constants.xlBoth;
			range.Interior.PatternColorIndex = Microsoft.Office.Interop.Excel.Constants.xlAutomatic;
			range = null;
		}

		private void CellLine(Range aCell, XlBordersIndex aPosition)
		{
			Border border = aCell.Borders[aPosition];
			border.LineStyle = XlLineStyle.xlContinuous;
			border.Weight = XlBorderWeight.xlMedium;
			border.ColorIndex = Microsoft.Office.Interop.Excel.Constants.xlAutomatic;
			border = null;
		}

		private void FillExcelDescriptions(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			Microsoft.Office.Interop.Excel.Application application = theExcelApp;
			RenderAsDescription((Range)application.Cells[(short)3, (short)1], "Bed");
			RenderAsDescription((Range)application.Cells[4, (short)1], "Diameter");
			RenderAsDescription((Range)application.Cells[5, (short)1], "Packing Type");
			RenderAsDescription((Range)application.Cells[6, (short)1], "Material");
			RenderAsDescription((Range)application.Cells[7, (short)1], "NTS");
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
			{
				RenderAsDescription((Range)application.Cells[8, (short)1], "HETP");
			}
			else
			{
				RenderAsDescription((Range)application.Cells[8, (short)1], "NTSM expected");
			}
			RenderAsDescription((Range)application.Cells[9, (short)1], "Height");
			RenderAsDescription((Range)application.Cells[10, (short)1], "Foam factor");
			RenderAsDescription((Range)application.Cells[11, (short)1], "Liquid holdup");
			RenderAsDescription((Range)application.Cells[12, (short)1], "Pressure drop");
			RenderAsDescription((Range)application.Cells[14, (short)1], string.Empty);
			RenderAsDescription((Range)application.Cells[15, (short)1], "Gas load");
			RenderAsDescription((Range)application.Cells[16, (short)1], "Liquid load");
			RenderAsDescription((Range)application.Cells[17, (short)1], "Gas density");
			RenderAsDescription((Range)application.Cells[18, (short)1], "Liquid density");
			RenderAsDescription((Range)application.Cells[19, (short)1], "Surface tension");
			RenderAsDescription((Range)application.Cells[20, (short)1], "Liquid viscosity");
			RenderAsDescription((Range)application.Cells[21, (short)1], "Gas viscosity");
			RenderAsDescription((Range)application.Cells[22, (short)1], "Capacity");
			RenderAsDescription((Range)application.Cells[23, (short)1], "F-Factor");
			RenderAsDescription((Range)application.Cells[24, (short)1], "Spec. liquid load");
			RenderAsDescription((Range)application.Cells[25, (short)1], "dp/dz");
			application = null;
		}

		private void FillExcelLabels(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			CPackingGeometry cPackingGeometry = (CPackingGeometry)NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.Packings[1], null, "PackingGeometryData", new object[0], null, null, null);
			CFluidData cFluidData = (CFluidData)NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.Packings[1], null, "FluidData", new object[0], null, null, null);
			CResultCasePacking cResultCasePacking = (CResultCasePacking)NewLateBinding.LateGet(NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.Packings[1], null, "CalculatedResult", new object[0], null, null, null), null, "ResCase", new object[1] { CSection.eCase.ecDesign }, null, null, null);
			Microsoft.Office.Interop.Excel.Application application = theExcelApp;
			RenderAsDescription((Range)application.Cells[(short)3, 2], string.Empty);
			RenderAsDescription((Range)application.Cells[14, 2], string.Empty);
			RenderAsLabel((Range)application.Cells[4, 2], Conversions.ToString(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "m", "ft")));
			RenderAsLabel((Range)application.Cells[5, 2], string.Empty);
			RenderAsLabel((Range)application.Cells[6, 2], string.Empty);
			RenderAsLabel((Range)application.Cells[7, 2], string.Empty);
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
			{
				RenderAsLabel((Range)application.Cells[8, 2], cPackingGeometry.HETP.Label);
			}
			else
			{
				RenderAsLabel((Range)application.Cells[8, 2], string.Empty);
			}
			RenderAsLabel((Range)application.Cells[9, 2], cPackingGeometry.height.Label);
			RenderAsLabel((Range)application.Cells[10, 2], cFluidData.Systemfactor.Label);
			RenderAsLabel((Range)application.Cells[11, 2], cResultCasePacking.AverageHoldup.Label);
			RenderAsLabel((Range)application.Cells[12, 2], cResultCasePacking.PressureDrop.Label);
			RenderAsLabel((Range)application.Cells[15, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.Label);
			RenderAsLabel((Range)application.Cells[16, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.Label);
			RenderAsLabel((Range)application.Cells[17, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.Label);
			RenderAsLabel((Range)application.Cells[18, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.Label);
			RenderAsLabel((Range)application.Cells[19, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.Label);
			RenderAsLabel((Range)application.Cells[20, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.Label);
			RenderAsLabel((Range)application.Cells[21, 2], cFluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.Label);
			RenderAsLabel((Range)application.Cells[22, 2], cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).Capacity.Label);
			RenderAsLabel((Range)application.Cells[23, 2], cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).FFactor.Label);
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(application.Cells[23, 2], null, "characters", new object[2] { 3, 3 }, new string[2] { "Start", "length" }, null, null), null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			RenderAsLabel((Range)application.Cells[24, 2], cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.Label);
			RenderAsLabel((Range)application.Cells[25, 2], cResultCasePacking.get_Alignment(CSection.eAlignment.eaTop).PressureDrop.Label);
			application = null;
			cPackingGeometry = null;
			cFluidData = null;
			cResultCasePacking = null;
		}

		private void FillExcelData(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			short num = 1;
			Microsoft.Office.Interop.Excel.Application application = theExcelApp;
			IEnumerator enumerator = default(IEnumerator);
			CSection cSection;
			CPackingGeometry packingGeometryData;
			CFluidData fluidData;
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.Packings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cSection = (CSection)enumerator.Current;
					packingGeometryData = cSection.PackingGeometryData;
					fluidData = cSection.fluidData;
					short num2 = (short)((mdlSulcolGlobals.UnitTypeModel.unitType != mdlSulcolGlobals.UnitType.SI) ? 12 : 1000);
					RenderAsDescription((Range)application.Cells[(short)3, checked(1 + num * 2)], Conversions.ToString((int)num));
					checked
					{
						RenderAsDescription((Range)application.Cells[(short)3, 1 + num * 2 + 1], string.Empty);
						RenderAsDescription((Range)application.Cells[14, 1 + num * 2], "Top");
						RenderAsDescription((Range)application.Cells[14, 1 + num * 2 + 1], "Bottom");
						RenderAsInputText((Range)application.Cells[4, 1 + num * 2], Conversions.ToString(Conversions.ToDouble(packingGeometryData.Diameter.ValueAsString) / (double)num2));
						RenderAsInputText((Range)application.Cells[5, 1 + num * 2], packingGeometryData.PackingType.ValueAsString);
						RenderAsInputText((Range)application.Cells[6, 1 + num * 2], Conversions.ToString(Operators.ConcatenateObject(packingGeometryData.MaterialType.ValueAsString + " ", Interaction.IIf(mdlSulcolGlobals.gProject.MaterialProvider.Mode == CMaterialProvider.eMaterialMode.AISI, "(AISI)", "(DIN)"))));
						RenderAsInputText((Range)application.Cells[7, 1 + num * 2], packingGeometryData.NTSReq.ValueAsString);
						if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
						{
							RenderAsInputText((Range)application.Cells[8, 1 + num * 2], packingGeometryData.HETP.ValueAsString);
						}
						else
						{
							RenderAsInputText((Range)application.Cells[8, 1 + num * 2], packingGeometryData.NTSMReq.ValueAsString);
						}
						RenderAsInputText((Range)application.Cells[9, 1 + num * 2], packingGeometryData.height.ValueAsString);
						RenderAsInputText((Range)application.Cells[10, 1 + num * 2], fluidData.Systemfactor.ValueAsString);
						RenderAsInputText((Range)application.Cells[15, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.ValueAsString);
						RenderAsInputText((Range)application.Cells[15, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.ValueAsString);
						RenderAsInputText((Range)application.Cells[16, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.ValueAsString);
						RenderAsInputText((Range)application.Cells[16, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.ValueAsString);
						RenderAsInputText((Range)application.Cells[17, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ValueAsString);
						RenderAsInputText((Range)application.Cells[17, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.ValueAsString);
						RenderAsInputText((Range)application.Cells[18, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.ValueAsString);
						RenderAsInputText((Range)application.Cells[18, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.ValueAsString);
						RenderAsInputText((Range)application.Cells[19, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.ValueAsString);
						RenderAsInputText((Range)application.Cells[19, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma.ValueAsString);
						RenderAsInputText((Range)application.Cells[20, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.ValueAsString);
						RenderAsInputText((Range)application.Cells[20, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL.ValueAsString);
						RenderAsInputText((Range)application.Cells[21, 1 + num * 2], fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.ValueAsString);
						RenderAsInputText((Range)application.Cells[21, 1 + num * 2 + 1], fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG.ValueAsString);
						RenderAsCalculatedText((Range)application.Cells[11, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[12, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[22, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[22, 1 + num * 2 + 1], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[23, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[23, 1 + num * 2 + 1], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[24, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[24, 1 + num * 2 + 1], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[25, 1 + num * 2], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.get_UnifiedValue(aForceThrough: false)));
						RenderAsCalculatedText((Range)application.Cells[25, 1 + num * 2 + 1], Conversions.ToString(cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop.get_UnifiedValue(aForceThrough: false)));
						num = (short)(num + 1);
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
			application = null;
			cSection = null;
			packingGeometryData = null;
			fluidData = null;
		}

		private void FillExcelTitel(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			Microsoft.Office.Interop.Excel.Application application = theExcelApp;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(application.Cells[1, 1], null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 18 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(application.Cells[1, 1], null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Arial" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(application.Cells[1, 1], null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(application.Cells[1, 1], null, "Value", new object[1] { "Sulcol Column Data Sheet" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(application.Cells[1, 1], null, "ColumnWidth", new object[1] { 15.86 }, null, null, OptimisticSet: false, RValueBase: true);
			application = null;
		}

		private void FormatExcelSheet(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.SectionController.Packings.Count;
				Microsoft.Office.Interop.Excel.Application application = theExcelApp;
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, (short)1]), RuntimeHelpers.GetObjectValue(application.Cells[12, (short)1])), 19, aIsBold: true);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[14, (short)1]), RuntimeHelpers.GetObjectValue(application.Cells[25, (short)1])), 19, aIsBold: true);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 2]), RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 2])), 19);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[14, 2]), RuntimeHelpers.GetObjectValue(application.Cells[14, 2])), 19);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[4, 2]), RuntimeHelpers.GetObjectValue(application.Cells[12, 2])), 37, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlCenter);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[15, 2]), RuntimeHelpers.GetObjectValue(application.Cells[25, 2])), 37, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlCenter);
				short num2 = num;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 1 + num3 * 2]), RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 1 + num3 * 2 + 1])), 19, aIsBold: true, Microsoft.Office.Interop.Excel.Constants.xlColor1);
				}
				short num4 = num;
				for (short num3 = 1; num3 <= num4; num3 = (short)unchecked(num3 + 1))
				{
					FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[4, 1 + num3 * 2]), RuntimeHelpers.GetObjectValue(application.Cells[10, 1 + num3 * 2])), 34, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlRight);
					FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[11, 1 + num3 * 2]), RuntimeHelpers.GetObjectValue(application.Cells[12, 1 + num3 * 2])), 6, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlRight);
				}
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[14, 3]), RuntimeHelpers.GetObjectValue(application.Cells[14, 1 + num * 2 + 1])), 19, aIsBold: true, Microsoft.Office.Interop.Excel.Constants.xlCenter);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[15, 3]), RuntimeHelpers.GetObjectValue(application.Cells[21, 1 + num * 2 + 1])), 34, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlRight);
				FormatExcelRange(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[22, 3]), RuntimeHelpers.GetObjectValue(application.Cells[25, 1 + num * 2 + 1])), 6, aIsBold: false, Microsoft.Office.Interop.Excel.Constants.xlRight);
				application = null;
			}
		}

		private void DrawExcelCellLines(Microsoft.Office.Interop.Excel.Application theExcelApp)
		{
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.SectionController.Packings.Count;
				Microsoft.Office.Interop.Excel.Application application = theExcelApp;
				CellLine(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, (short)1]), RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 1 + num * 2 + 1])), XlBordersIndex.xlEdgeBottom);
				CellLine(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[14, (short)1]), RuntimeHelpers.GetObjectValue(application.Cells[14, 1 + num * 2 + 1])), XlBordersIndex.xlEdgeBottom);
				CellLine(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 2]), RuntimeHelpers.GetObjectValue(application.Cells[25, 2])), XlBordersIndex.xlEdgeRight);
				short num2 = num;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					CellLine(((_Application)application).get_Range(RuntimeHelpers.GetObjectValue(application.Cells[(short)3, 2 + num3 * 2]), RuntimeHelpers.GetObjectValue(application.Cells[25, 2 + num3 * 2])), XlBordersIndex.xlEdgeRight);
				}
				application = null;
			}
		}

		public bool ExportExcelFile(string aFileName)
		{
			//Discarded unreachable code: IL_014d
			bool result = false;
			using (new ExcelUICultureChanger())
			{
				Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				try
				{
					Cursor.Current = Cursors.WaitCursor;
					workbook.Activate();
					FillExcelTitel(application);
					FillExcelDescriptions(application);
					FillExcelLabels(application);
					FillExcelData(application);
					DrawExcelCellLines(application);
					FormatExcelSheet(application);
					result = true;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					modErrorHandling.ShowErrorMessage(Information.Err().Number, "CExporter.ExportExcelFile", Information.Err().Description);
					ProjectData.ClearProjectError();
				}
				finally
				{
					if (File.Exists(aFileName))
					{
						File.Delete(aFileName);
					}
					if (application != null)
					{
						if (workbook != null)
						{
							if (IsExcelVersion2007OrLater(application))
							{
								workbook.SaveAs(aFileName, XlFileFormat.xlExcel5, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
							}
							else
							{
								workbook.SaveAs(aFileName, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
							}
							workbook.Close(Missing.Value, Missing.Value, Missing.Value);
						}
						workbook = null;
						application.Quit();
						application = null;
					}
				}
			}
			Cursor.Current = Cursors.Default;
			return result;
		}

		public static bool IsExcelVersion2007OrLater(Microsoft.Office.Interop.Excel.Application excelApp)
		{
			return Conversions.ToDouble(GetExcelVersion(excelApp)) >= 12.0;
		}

		private static string GetExcelVersion(Microsoft.Office.Interop.Excel.Application excelApp)
		{
			string version = excelApp.Version;
			int length = version.IndexOf(".");
			return version.Substring(0, length);
		}

		public bool TRK0035Export(string aFileName)
		{
			using (new ExcelUICultureChanger())
			{
				Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
				Cursor.Current = Cursors.WaitCursor;
				if (File.Exists(aFileName))
				{
					FileSystem.Kill(aFileName);
				}
				application.Application.Visible = false;
				application.Workbooks.Add(Missing.Value);
				application.Cells.Select();
				application.Cells.NumberFormat = "General";
				application.Cells.Font.Size = 13;
				object instance = application.Cells[1, 1];
				NewLateBinding.LateSetComplex(instance, null, "Value", new object[1] { "Dimensioning Sheet" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 18 }, null, null, OptimisticSet: false, RValueBase: true);
				instance = null;
				object instance2 = application.Cells[1, (short)5];
				NewLateBinding.LateSetComplex(instance2, null, "Value", new object[1] { "TRK 0035  Rev. 2.02" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance2, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance2, null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 18 }, null, null, OptimisticSet: false, RValueBase: true);
				instance2 = null;
				object instance3 = NewLateBinding.LateGet(application.ActiveSheet, null, "PageSetup", new object[0], null, null, null);
				NewLateBinding.LateSetComplex(instance3, null, "LeftHeader", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "CenterHeader", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "RightHeader", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "LeftFooter", new object[1] { mdlSulcolGlobals.gProject.FileName }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "CenterFooter", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "RightFooter", new object[1] { "&D" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "LeftMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.6 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "RightMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.3 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "TopMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.3 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "BottomMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.4 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "HeaderMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.2 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "FooterMargin", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Application", new object[0], null, null, null), null, "InchesToPoints", new object[1] { 0.2 }, null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "CenterHorizontally", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "CenterVertically", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "Orientation", new object[1] { XlPageOrientation.xlLandscape }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "Draft", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "FirstPageNumber", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlAutomatic }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "BlackAndWhite", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "Zoom", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "FitToPagesWide", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "FitToPagesTall", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
				instance3 = null;
				PutBorders(application);
				WriteInfo(application);
				PutLabels(application);
				PutData(application);
				PutUnits(application);
				ColorizeExcelSheet(application);
				NewLateBinding.LateCall(application.Cells[1, 1], null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				if (IsExcelVersion2007OrLater(application))
				{
					application.ActiveWorkbook.SaveAs(aFileName, XlFileFormat.xlExcel5, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				else
				{
					application.ActiveWorkbook.SaveAs(aFileName, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				application.ActiveWorkbook.Close(Missing.Value, Missing.Value, Missing.Value);
				application.Quit();
				application = null;
			}
			return true;
		}

		public bool SultechOutput(eOutputType aOutputType, string aFileName)
		{
			string empty = string.Empty;
			string text = Conversions.ToString(Assembly.GetExecutingAssembly().GetName().Version.Major);
			string text2 = Conversions.ToString(Assembly.GetExecutingAssembly().GetName().Version.Minor);
			empty = "SULCOL " + text + "." + text2 + " " + Conversions.ToString(DateTime.Now.Year);
			Collection beds = mdlSulcolGlobals.gProject.SectionController.GetBeds();
			if (beds.Count == 0)
			{
				Interaction.MsgBox("No Beds defined!, Cannot export.");
				bool result = default(bool);
				return result;
			}
			checked
			{
				short num = (short)FileSystem.FreeFile();
				FileSystem.FileOpen(num, aFileName, OpenMode.Output);
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, "                        S U L T E C H ");
				FileSystem.PrintLine(num, "S U L Z E R   D E S I G N   A N D   S I Z I N G   P R O G R A M");
				FileSystem.PrintLine(num, "             F O R   P A C K E D   C O L U M N S   ");
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, empty);
				FileSystem.PrintLine(num, "Copyright (C)  Sulzer Chemtech Limited, Winterthur (Switzerland)");
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, "Project :      " + mdlSulcolGlobals.gProject.Info.ProjectNumber + Strings.Space(2) + mdlSulcolGlobals.gProject.Info.Reference);
				FileSystem.PrintLine(num, "Customer:      " + mdlSulcolGlobals.gProject.Info.Customer);
				FileSystem.PrintLine(num, "Column No:     " + mdlSulcolGlobals.gProject.Info.ColumnNumber + "  Item:  " + mdlSulcolGlobals.gProject.Info.Item);
				FileSystem.PrintLine(num, "Service:       " + mdlSulcolGlobals.gProject.Info.ServiceName);
				FileSystem.PrintLine(num, "Date:          " + Conversions.ToString(DateAndTime.Today) + "              " + mdlSulcolGlobals.gProject.Info.EngineerName);
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, "BED DIMENSIONS :");
				FileSystem.PrintLine(num);
				CBed cBed = (CBed)beds[1];
				if (aOutputType == eOutputType.otCustomer)
				{
					FileSystem.PrintLine(num, FileSystem.TAB(1), "Bed", FileSystem.TAB(7), "Height", FileSystem.TAB(14), "Diameter");
				}
				else
				{
					FileSystem.PrintLine(num, FileSystem.TAB(1), "Bed", FileSystem.TAB(7), "Height", FileSystem.TAB(14), "Diameter", FileSystem.TAB(26), "Material", FileSystem.TAB(41), "Packing Type", FileSystem.TAB(56), "Sheet Thickn.");
				}
				if (aOutputType == eOutputType.otCustomer)
				{
					FileSystem.PrintLine(num, FileSystem.TAB(9), cBed.Height.Label, FileSystem.TAB(15), cBed.Diameter.Label);
				}
				else
				{
					FileSystem.PrintLine(num, FileSystem.TAB(9), cBed.Height.Label, FileSystem.TAB(15), cBed.Diameter.Label, FileSystem.TAB(56), cBed.Diameter.Label);
				}
				FileSystem.PrintLine(num);
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = beds.GetEnumerator();
					while (enumerator.MoveNext())
					{
						cBed = (CBed)enumerator.Current;
						FileSystem.Print(num, FileSystem.TAB(1), GetBedNumber(cBed, beds), FileSystem.TAB(8), cBed.Height.ValueAsString, FileSystem.TAB(15), cBed.Diameter.ValueAsString, FileSystem.TAB(26));
						if (aOutputType == eOutputType.otCustomer)
						{
							FileSystem.PrintLine(num);
						}
						else
						{
							FileSystem.PrintLine(num, cBed.MaterialType, FileSystem.TAB(41), cBed.PackingType, FileSystem.TAB(56), cBed.Thickness);
						}
						FileSystem.PrintLine(num);
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, "BED LOADINGS :");
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, FileSystem.TAB(1), "Bed", FileSystem.TAB(11), "RhoV", FileSystem.TAB(20), "RhoL", FileSystem.TAB(29), "V", FileSystem.TAB(36), "L", FileSystem.TAB(42), "F", FileSystem.TAB(48), "% of", FileSystem.TAB(59), "l", FileSystem.TAB(65), "Sigma", FileSystem.TAB(73), "VisV", FileSystem.TAB(80), "VisL");
				cBed = (CBed)beds[1];
				CFluidElement topFluidData = cBed.TopFluidData;
				FileSystem.PrintLine(num, FileSystem.TAB(13), topFluidData.RhoG.Label, FileSystem.TAB(31), topFluidData.FlowG.Label, FileSystem.TAB(39), cBed.TopFluidResult.FFactor.Label, FileSystem.TAB(48), "flood", FileSystem.TAB(55), cBed.TopFluidResult.LiquidLoad.Label, FileSystem.TAB(65), topFluidData.Sigma.Label, FileSystem.TAB(77), topFluidData.EtaG.Label);
				topFluidData = null;
				FileSystem.PrintLine(num);
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = beds.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						cBed = (CBed)enumerator2.Current;
						CFluidElement topFluidData2 = cBed.TopFluidData;
						string valueAsString = topFluidData2.FlowG.ValueAsString;
						string valueAsString2 = topFluidData2.FlowL.ValueAsString;
						string valueAsString3 = topFluidData2.RhoG.ValueAsString;
						string valueAsString4 = topFluidData2.RhoL.ValueAsString;
						string valueAsString5 = topFluidData2.Sigma.ValueAsString;
						string valueAsString6 = topFluidData2.EtaG.ValueAsString;
						string valueAsString7 = topFluidData2.EtaL.ValueAsString;
						topFluidData2 = null;
						CFluidResultElement topFluidResult = cBed.TopFluidResult;
						string valueAsString8 = topFluidResult.FFactor.ValueAsString;
						string value = Conversions.ToString(topFluidResult.LiquidLoad.get_UnifiedValue(aForceThrough: false));
						string valueAsString9 = topFluidResult.Capacity.ValueAsString;
						topFluidResult = null;
						CFluidElement bottomFluidData = cBed.BottomFluidData;
						string valueAsString10 = bottomFluidData.FlowG.ValueAsString;
						string valueAsString11 = bottomFluidData.FlowL.ValueAsString;
						string valueAsString12 = bottomFluidData.RhoG.ValueAsString;
						string valueAsString13 = bottomFluidData.RhoL.ValueAsString;
						string valueAsString14 = bottomFluidData.Sigma.ValueAsString;
						string value2 = Conversions.ToString(bottomFluidData.EtaG.get_UnifiedValue(aForceThrough: false));
						string value3 = Conversions.ToString(bottomFluidData.EtaL.get_UnifiedValue(aForceThrough: false));
						bottomFluidData = null;
						CFluidResultElement bottomFluidResult = cBed.BottomFluidResult;
						string valueAsString15 = bottomFluidResult.FFactor.ValueAsString;
						string value4 = Conversions.ToString(bottomFluidResult.LiquidLoad.get_UnifiedValue(aForceThrough: false));
						string valueAsString16 = bottomFluidResult.Capacity.ValueAsString;
						bottomFluidResult = null;
						FileSystem.PrintLine(num, FileSystem.TAB(1), GetBedNumber(cBed, beds), FileSystem.TAB(5), "top", FileSystem.TAB(11), valueAsString3, FileSystem.TAB(19), Strings.Format(Conversions.ToDouble(valueAsString4), "#0.0"), FileSystem.TAB(26), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(valueAsString), "#0"), 6), FileSystem.TAB(33), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(valueAsString2), "#0"), 6), FileSystem.TAB(41), valueAsString8, FileSystem.TAB(48), valueAsString9, FileSystem.TAB(57), Strings.Format(Conversions.ToDouble(value), "#0.000"), FileSystem.TAB(64), AddUpSpacesRight(valueAsString5, 5), FileSystem.TAB(71), Strings.Format(Conversions.ToDouble(valueAsString6), "#0.0000"), FileSystem.TAB(79), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(valueAsString7), "#0.000"), 5));
						FileSystem.PrintLine(num, FileSystem.TAB(5), "btm", FileSystem.TAB(11), valueAsString12, FileSystem.TAB(19), Strings.Format(Conversions.ToDouble(valueAsString13), "#0.0"), FileSystem.TAB(26), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(valueAsString10), "#0"), 6), FileSystem.TAB(33), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(valueAsString11), "#0"), 6), FileSystem.TAB(41), valueAsString15, FileSystem.TAB(48), valueAsString16, FileSystem.TAB(57), Strings.Format(Conversions.ToDouble(value4), "#0.000"), FileSystem.TAB(64), AddUpSpacesRight(valueAsString14, 5), FileSystem.TAB(71), Strings.Format(Conversions.ToDouble(value2), "#0.0000"), FileSystem.TAB(79), AddUpSpacesRight(Strings.Format(Conversions.ToDouble(value3), "#0.000"), 5));
						FileSystem.PrintLine(num);
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, "PRESSURE DROP, NTS:");
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num, FileSystem.TAB(1), "Bed", FileSystem.TAB(9), "dP/m top", FileSystem.TAB(22), "dP/m btm", FileSystem.TAB(35), "dP/bed", FileSystem.TAB(45), "dP/chimn.", FileSystem.TAB(58), "NTS");
				cBed = (CBed)beds[1];
				FileSystem.PrintLine(num, FileSystem.TAB(15), cBed.TopFluidResult.PressureDrop.Label, FileSystem.TAB(40), cBed.PressureDrop.Label);
				FileSystem.PrintLine(num);
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = beds.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						cBed = (CBed)enumerator3.Current;
						FileSystem.PrintLine(num, FileSystem.TAB(2), GetBedNumber(cBed, beds), FileSystem.TAB(11), Strings.Format(cBed.TopFluidResult.PressureDrop.get_UnifiedValue(aForceThrough: false), "#0.000"), FileSystem.TAB(24), Strings.Format(cBed.BottomFluidResult.PressureDrop.get_UnifiedValue(aForceThrough: false), "#0.000"), FileSystem.TAB(36), Strings.Format(cBed.PressureDrop.get_UnifiedValue(aForceThrough: false), "#0.000"), FileSystem.TAB(46), Strings.Format(0, "#0.000"), FileSystem.TAB(58), Strings.Format(cBed.NTSReq.get_UnifiedValue(aForceThrough: false), "#0.0"));
						FileSystem.PrintLine(num);
					}
				}
				finally
				{
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				FileSystem.PrintLine(num, FileSystem.TAB(9), "Total packing pressure drop " + mdlSulcolGlobals.gProject.Info.TotalPressureDifference.Label + ":             " + mdlSulcolGlobals.gProject.Info.TotalPressureDifference.ValueAsString);
				FileSystem.PrintLine(num, FileSystem.TAB(9), "Total pressure drop (with internals) " + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.Label + ":    " + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.ValueAsString);
				FileSystem.PrintLine(num);
				FileSystem.PrintLine(num);
				if (mdlSulcolGlobals.gProject.Column.Pumparounds.Count > 0)
				{
					CPumparound cPumparound = (CPumparound)mdlSulcolGlobals.gProject.Column.Pumparounds[1];
					CPumparoundResult cPumparoundResult = (CPumparoundResult)mdlSulcolGlobals.gProject.Column.PumparoundResults[1];
					FileSystem.PrintLine(num, "HEAT TRANSFER");
					FileSystem.PrintLine(num, FileSystem.TAB(1), "PA", FileSystem.TAB(5), "Bed", FileSystem.TAB(11), "Temp.Gas", FileSystem.TAB(22), "Temp.Liquid", FileSystem.TAB(36), "Duty", FileSystem.TAB(45), "kreq", FileSystem.TAB(57), "kcalc", FileSystem.TAB(67), "kreq/kcalc");
					FileSystem.PrintLine(num, FileSystem.TAB(13), cPumparound.GasTopTemperature.Label, FileSystem.TAB(25), cPumparound.LiquidTopTemperature.Label, FileSystem.TAB(36), cPumparound.Duty.Label, FileSystem.TAB(43), cPumparoundResult.KReq.Label, FileSystem.TAB(55), cPumparoundResult.KCalc.Label, FileSystem.TAB(70), "[-]");
					short num2 = (short)mdlSulcolGlobals.gProject.Column.Pumparounds.Count;
					for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
					{
						cPumparound = (CPumparound)mdlSulcolGlobals.gProject.Column.Pumparounds[num3];
						cPumparoundResult = (CPumparoundResult)mdlSulcolGlobals.gProject.Column.PumparoundResults[num3];
						FileSystem.PrintLine(num);
						FileSystem.PrintLine(num, FileSystem.TAB(0), num3, FileSystem.TAB(5), cPumparound.TopSectionNumber.ValueAsString, FileSystem.TAB(13), cPumparound.GasTopTemperature.ValueAsString, FileSystem.TAB(25), cPumparound.LiquidTopTemperature.ValueAsString, FileSystem.TAB(36), cPumparound.Duty.ValueAsString, FileSystem.TAB(45), cPumparoundResult.KReq.ValueAsString, FileSystem.TAB(57), cPumparoundResult.KCalc.ValueAsString, FileSystem.TAB(69), cPumparoundResult.KReqPerKCalc.ValueAsString);
						FileSystem.PrintLine(num, FileSystem.TAB(5), cPumparound.BottomSectionNumber.ValueAsString, FileSystem.TAB(13), cPumparound.GasBottomTemperature.ValueAsString, FileSystem.TAB(25), cPumparound.LiquidBottomTemperature.ValueAsString);
					}
				}
				FileSystem.FileClose(num);
				return true;
			}
		}

		private short GetBedNumber(CBed aBed, Collection beds)
		{
			checked
			{
				if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("Printorder").Value, mdlSulcolGlobals.Printorder.optPrintorderDescending.ToString(), TextCompare: false) == 0)
				{
					return (short)(beds.Count - aBed.BedNumber + 1);
				}
				return (short)aBed.BedNumber;
			}
		}

		private string AddUpSpacesRight(string s, short n)
		{
			if (Strings.Len(s) < n)
			{
				return Strings.Space(checked(n - Strings.Len(s))) + s;
			}
			return s;
		}

		private void PutBorders(object sheet)
		{
			short num = -4138;
			short num2 = -4131;
			short num3 = -4160;
			short num4 = -4107;
			object obj = sheet;
			checked
			{
				short num5 = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				object[] array7;
				bool[] array11;
				short num6;
				short num7;
				object obj3;
				int num10;
				object obj2;
				object[] array12;
				int num9;
				int num8;
				bool[] array13;
				for (num6 = 0; num6 <= num5; num6 = (short)unchecked(num6 + 1))
				{
					object instance = obj;
					object[] array = new object[2];
					object[] array2 = array;
					obj2 = obj;
					object instance2 = obj2;
					object[] array3 = new object[2];
					object[] array4 = array3;
					num7 = 3;
					array4[0] = num7;
					object[] array5 = array3;
					num8 = 7 + num6 * 2;
					array5[1] = num8;
					array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "Cells", array3, null, null, null));
					object[] array6 = array;
					obj3 = obj;
					object instance3 = obj3;
					array7 = new object[2];
					object[] array8 = array7;
					num9 = 50;
					array8[0] = num9;
					object[] array9 = array7;
					num10 = 7 + num6 * 2;
					array9[1] = num10;
					array6[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array7, null, null, null));
					object[] array10 = array;
					object[] arguments = array10;
					array11 = new bool[2] { true, true };
					object instance4 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array11);
					if (array11[0])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num7,
							num8,
							RuntimeHelpers.GetObjectValue(array10[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array11[1])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num9,
							num10,
							RuntimeHelpers.GetObjectValue(array10[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					array12 = new object[1] { num2 };
					object[] arguments2 = array12;
					array13 = new bool[1] { true };
					object instance5 = NewLateBinding.LateGet(instance4, null, "Borders", arguments2, null, null, array13);
					if (array13[0])
					{
						num2 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array12[0]), typeof(short));
					}
					NewLateBinding.LateSetComplex(instance5, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				}
				short num11 = (short)(mdlSulcolGlobals.gProject.SectionController.sections.Count - 1);
				object[] array14;
				object[] array16;
				int num12;
				object[] array22;
				for (num6 = 0; num6 <= num11; num6 = (short)unchecked(num6 + 1))
				{
					object instance6 = obj;
					array14 = new object[2];
					object[] array15 = array14;
					obj3 = obj;
					object instance7 = obj3;
					array16 = new object[2];
					object[] array17 = array16;
					num10 = 18;
					array17[0] = num10;
					object[] array18 = array16;
					num9 = 8 + num6 * 2;
					array18[1] = num9;
					array15[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array16, null, null, null));
					object[] array19 = array14;
					obj2 = obj;
					object instance8 = obj2;
					array12 = new object[2];
					object[] array20 = array12;
					num8 = 30;
					array20[0] = num8;
					object[] array21 = array12;
					num12 = 8 + num6 * 2;
					array21[1] = num12;
					array19[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance8, null, "Cells", array12, null, null, null));
					array22 = array14;
					object[] arguments3 = array22;
					array13 = new bool[2] { true, true };
					object instance9 = NewLateBinding.LateGet(instance6, null, "Range", arguments3, null, null, array13);
					if (array13[0])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num10,
							num9,
							RuntimeHelpers.GetObjectValue(array22[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array13[1])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num8,
							num12,
							RuntimeHelpers.GetObjectValue(array22[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					array7 = new object[1] { num2 };
					object[] arguments4 = array7;
					array11 = new bool[1] { true };
					object instance10 = NewLateBinding.LateGet(instance9, null, "Borders", arguments4, null, null, array11);
					if (array11[0])
					{
						num2 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
					}
					NewLateBinding.LateSetComplex(instance10, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
					object instance11 = obj;
					array14 = new object[2];
					object[] array23 = array14;
					obj3 = obj;
					object instance12 = obj3;
					array16 = new object[2];
					object[] array24 = array16;
					num12 = 43;
					array24[0] = num12;
					object[] array25 = array16;
					num10 = 8 + num6 * 2;
					array25[1] = num10;
					array23[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance12, null, "Cells", array16, null, null, null));
					object[] array26 = array14;
					obj2 = obj;
					object instance13 = obj2;
					array12 = new object[2];
					object[] array27 = array12;
					num9 = 50;
					array27[0] = num9;
					object[] array28 = array12;
					num8 = 8 + num6 * 2;
					array28[1] = num8;
					array26[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance13, null, "Cells", array12, null, null, null));
					array22 = array14;
					object[] arguments5 = array22;
					array13 = new bool[2] { true, true };
					object instance14 = NewLateBinding.LateGet(instance11, null, "Range", arguments5, null, null, array13);
					if (array13[0])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num12,
							num10,
							RuntimeHelpers.GetObjectValue(array22[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array13[1])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num9,
							num8,
							RuntimeHelpers.GetObjectValue(array22[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					array7 = new object[1] { num2 };
					object[] arguments6 = array7;
					array11 = new bool[1] { true };
					object instance15 = NewLateBinding.LateGet(instance14, null, "Borders", arguments6, null, null, array11);
					if (array11[0])
					{
						num2 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
					}
					NewLateBinding.LateSetComplex(instance15, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
				}
				object instance16 = obj;
				array14 = new object[2];
				object[] array29 = array14;
				obj3 = obj;
				object instance17 = obj3;
				array16 = new object[2];
				object[] array30 = array16;
				num7 = 3;
				array30[0] = num7;
				object[] array31 = array16;
				num12 = 1;
				array31[1] = num12;
				array29[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance17, null, "Cells", array16, null, null, null));
				object[] array32 = array14;
				obj2 = obj;
				object instance18 = obj2;
				array12 = new object[2];
				object[] array33 = array12;
				short num13 = 3;
				array33[0] = num13;
				object[] array34 = array12;
				num10 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array34[1] = num10;
				array32[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance18, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments7 = array22;
				array13 = new bool[2] { true, true };
				object instance19 = NewLateBinding.LateGet(instance16, null, "Range", arguments7, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num7,
						num12,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num13,
						num10,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments8 = array7;
				array11 = new bool[1] { true };
				object instance20 = NewLateBinding.LateGet(instance19, null, "Borders", arguments8, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance20, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance21 = obj;
				array14 = new object[2];
				object[] array35 = array14;
				obj3 = obj;
				object instance22 = obj3;
				array16 = new object[2];
				object[] array36 = array16;
				num13 = 3;
				array36[0] = num13;
				object[] array37 = array16;
				num12 = 1;
				array37[1] = num12;
				array35[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance22, null, "Cells", array16, null, null, null));
				object[] array38 = array14;
				obj2 = obj;
				object instance23 = obj2;
				array12 = new object[2];
				object[] array39 = array12;
				num7 = 3;
				array39[0] = num7;
				object[] array40 = array12;
				num10 = 18;
				array40[1] = num10;
				array38[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance23, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments9 = array22;
				array13 = new bool[2] { true, true };
				object instance24 = NewLateBinding.LateGet(instance21, null, "Range", arguments9, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num13,
						num12,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num7,
						num10,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num3 };
				object[] arguments10 = array7;
				array11 = new bool[1] { true };
				object instance25 = NewLateBinding.LateGet(instance24, null, "Borders", arguments10, null, null, array11);
				if (array11[0])
				{
					num3 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance25, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance26 = obj;
				array14 = new object[2];
				object[] array41 = array14;
				obj3 = obj;
				object instance27 = obj3;
				array16 = new object[2];
				object[] array42 = array16;
				num12 = 18;
				array42[0] = num12;
				object[] array43 = array16;
				num13 = 5;
				array43[1] = num13;
				array41[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance27, null, "Cells", array16, null, null, null));
				object[] array44 = array14;
				obj2 = obj;
				object instance28 = obj2;
				array12 = new object[2];
				object[] array45 = array12;
				num10 = 18;
				array45[0] = num10;
				object[] array46 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array46[1] = num9;
				array44[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance28, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments11 = array22;
				array13 = new bool[2] { true, true };
				object instance29 = NewLateBinding.LateGet(instance26, null, "Range", arguments11, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments12 = array7;
				array11 = new bool[1] { true };
				object instance30 = NewLateBinding.LateGet(instance29, null, "Borders", arguments12, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance30, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance31 = obj;
				array14 = new object[2];
				object[] array47 = array14;
				obj3 = obj;
				object instance32 = obj3;
				array16 = new object[2];
				object[] array48 = array16;
				num12 = 30;
				array48[0] = num12;
				object[] array49 = array16;
				num13 = 5;
				array49[1] = num13;
				array47[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance32, null, "Cells", array16, null, null, null));
				object[] array50 = array14;
				obj2 = obj;
				object instance33 = obj2;
				array12 = new object[2];
				object[] array51 = array12;
				num10 = 30;
				array51[0] = num10;
				object[] array52 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array52[1] = num9;
				array50[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance33, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments13 = array22;
				array13 = new bool[2] { true, true };
				object instance34 = NewLateBinding.LateGet(instance31, null, "Range", arguments13, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments14 = array7;
				array11 = new bool[1] { true };
				object instance35 = NewLateBinding.LateGet(instance34, null, "Borders", arguments14, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance35, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance36 = obj;
				array14 = new object[2];
				object[] array53 = array14;
				obj3 = obj;
				object instance37 = obj3;
				array16 = new object[2];
				object[] array54 = array16;
				num12 = 50;
				array54[0] = num12;
				object[] array55 = array16;
				num13 = 5;
				array55[1] = num13;
				array53[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance37, null, "Cells", array16, null, null, null));
				object[] array56 = array14;
				obj2 = obj;
				object instance38 = obj2;
				array12 = new object[2];
				object[] array57 = array12;
				num10 = 50;
				array57[0] = num10;
				object[] array58 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array58[1] = num9;
				array56[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance38, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments15 = array22;
				array13 = new bool[2] { true, true };
				object instance39 = NewLateBinding.LateGet(instance36, null, "Range", arguments15, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments16 = array7;
				array11 = new bool[1] { true };
				object instance40 = NewLateBinding.LateGet(instance39, null, "Borders", arguments16, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance40, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance41 = obj;
				array14 = new object[2];
				object[] array59 = array14;
				obj3 = obj;
				object instance42 = obj3;
				array16 = new object[2];
				object[] array60 = array16;
				num12 = 48;
				array60[0] = num12;
				object[] array61 = array16;
				num13 = 5;
				array61[1] = num13;
				array59[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance42, null, "Cells", array16, null, null, null));
				object[] array62 = array14;
				obj2 = obj;
				object instance43 = obj2;
				array12 = new object[2];
				object[] array63 = array12;
				num10 = 48;
				array63[0] = num10;
				object[] array64 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array64[1] = num9;
				array62[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance43, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments17 = array22;
				array13 = new bool[2] { true, true };
				object instance44 = NewLateBinding.LateGet(instance41, null, "Range", arguments17, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments18 = array7;
				array11 = new bool[1] { true };
				object instance45 = NewLateBinding.LateGet(instance44, null, "Borders", arguments18, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance45, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance46 = obj;
				array14 = new object[2];
				object[] array65 = array14;
				obj3 = obj;
				object instance47 = obj3;
				array16 = new object[2];
				object[] array66 = array16;
				num12 = 42;
				array66[0] = num12;
				object[] array67 = array16;
				num13 = 5;
				array67[1] = num13;
				array65[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance47, null, "Cells", array16, null, null, null));
				object[] array68 = array14;
				obj2 = obj;
				object instance48 = obj2;
				array12 = new object[2];
				object[] array69 = array12;
				num10 = 42;
				array69[0] = num10;
				object[] array70 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array70[1] = num9;
				array68[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance48, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments19 = array22;
				array13 = new bool[2] { true, true };
				object instance49 = NewLateBinding.LateGet(instance46, null, "Range", arguments19, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments20 = array7;
				array11 = new bool[1] { true };
				object instance50 = NewLateBinding.LateGet(instance49, null, "Borders", arguments20, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance50, null, "Weight", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				object instance51 = obj;
				array14 = new object[2];
				object[] array71 = array14;
				obj3 = obj;
				object instance52 = obj3;
				array16 = new object[2];
				object[] array72 = array16;
				num12 = 37;
				array72[0] = num12;
				object[] array73 = array16;
				num13 = 5;
				array73[1] = num13;
				array71[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance52, null, "Cells", array16, null, null, null));
				object[] array74 = array14;
				obj2 = obj;
				object instance53 = obj2;
				array12 = new object[2];
				object[] array75 = array12;
				num10 = 37;
				array75[0] = num10;
				object[] array76 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array76[1] = num9;
				array74[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance53, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments21 = array22;
				array13 = new bool[2] { true, true };
				object instance54 = NewLateBinding.LateGet(instance51, null, "Range", arguments21, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments22 = array7;
				array11 = new bool[1] { true };
				object instance55 = NewLateBinding.LateGet(instance54, null, "Borders", arguments22, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance55, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
				object instance56 = obj;
				array14 = new object[2];
				object[] array77 = array14;
				obj3 = obj;
				object instance57 = obj3;
				array16 = new object[2];
				object[] array78 = array16;
				num12 = 40;
				array78[0] = num12;
				object[] array79 = array16;
				num13 = 5;
				array79[1] = num13;
				array77[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance57, null, "Cells", array16, null, null, null));
				object[] array80 = array14;
				obj2 = obj;
				object instance58 = obj2;
				array12 = new object[2];
				object[] array81 = array12;
				num10 = 40;
				array81[0] = num10;
				object[] array82 = array12;
				num9 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
				array82[1] = num9;
				array80[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance58, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments23 = array22;
				array13 = new bool[2] { true, true };
				object instance59 = NewLateBinding.LateGet(instance56, null, "Range", arguments23, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num13,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num9,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				array7 = new object[1] { num4 };
				object[] arguments24 = array7;
				array11 = new bool[1] { true };
				object instance60 = NewLateBinding.LateGet(instance59, null, "Borders", arguments24, null, null, array11);
				if (array11[0])
				{
					num4 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(short));
				}
				NewLateBinding.LateSetComplex(instance60, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
				bool flag = false;
				num6 = 1;
				do
				{
					object instance61 = obj;
					array14 = new object[2];
					object[] array83 = array14;
					obj3 = obj;
					object instance62 = obj3;
					array16 = new object[2];
					object[] array84 = array16;
					num13 = (short)unchecked(3 + num6);
					array84[0] = num13;
					object[] array85 = array16;
					num12 = 7;
					array85[1] = num12;
					array83[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance62, null, "Cells", array16, null, null, null));
					object[] array86 = array14;
					obj2 = obj;
					object instance63 = obj2;
					array12 = new object[2];
					object[] array87 = array12;
					num7 = (short)unchecked(3 + num6);
					array87[0] = num7;
					object[] array88 = array12;
					num10 = 6 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2;
					array88[1] = num10;
					array86[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance63, null, "Cells", array12, null, null, null));
					array22 = array14;
					object[] arguments25 = array22;
					array13 = new bool[2] { true, true };
					object instance64 = NewLateBinding.LateGet(instance61, null, "Range", arguments25, null, null, array13);
					if (array13[0])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num13,
							num12,
							RuntimeHelpers.GetObjectValue(array22[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array13[1])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num7,
							num10,
							RuntimeHelpers.GetObjectValue(array22[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					NewLateBinding.LateCall(instance64, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
					if (flag)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					flag = !flag;
					num6 = (short)unchecked(num6 + 1);
				}
				while (num6 <= 47);
				flag = false;
				num6 = 1;
				do
				{
					object instance65 = obj;
					array14 = new object[2];
					object[] array89 = array14;
					obj3 = obj;
					object instance66 = obj3;
					array16 = new object[2];
					object[] array90 = array16;
					num13 = (short)unchecked(3 + num6);
					array90[0] = num13;
					object[] array91 = array16;
					num12 = 3;
					array91[1] = num12;
					array89[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance66, null, "Cells", array16, null, null, null));
					object[] array92 = array14;
					obj2 = obj;
					object instance67 = obj2;
					array12 = new object[2];
					object[] array93 = array12;
					num7 = (short)unchecked(3 + num6);
					array93[0] = num7;
					object[] array94 = array12;
					num10 = 3;
					array94[1] = num10;
					array92[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance67, null, "Cells", array12, null, null, null));
					array22 = array14;
					object[] arguments26 = array22;
					array13 = new bool[2] { true, true };
					object instance68 = NewLateBinding.LateGet(instance65, null, "Range", arguments26, null, null, array13);
					if (array13[0])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num13,
							num12,
							RuntimeHelpers.GetObjectValue(array22[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array13[1])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num7,
							num10,
							RuntimeHelpers.GetObjectValue(array22[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					NewLateBinding.LateCall(instance68, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
					if (flag)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					flag = !flag;
					num6 = (short)unchecked(num6 + 1);
				}
				while (num6 <= 22);
				object instance69 = obj;
				array14 = new object[2];
				object[] array95 = array14;
				obj3 = obj;
				object instance70 = obj3;
				array16 = new object[2];
				object[] array96 = array16;
				num12 = 53;
				array96[0] = num12;
				object[] array97 = array16;
				num10 = 1;
				array97[1] = num10;
				array95[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance70, null, "Cells", array16, null, null, null));
				object[] array98 = array14;
				obj2 = obj;
				object instance71 = obj2;
				array12 = new object[2];
				object[] array99 = array12;
				num9 = 59;
				array99[0] = num9;
				object[] array100 = array12;
				num8 = 18;
				array100[1] = num8;
				array98[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance71, null, "Cells", array12, null, null, null));
				array22 = array14;
				object[] arguments27 = array22;
				array13 = new bool[2] { true, true };
				object instance72 = NewLateBinding.LateGet(instance69, null, "Range", arguments27, null, null, array13);
				if (array13[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num12,
						num10,
						RuntimeHelpers.GetObjectValue(array22[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array13[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num9,
						num8,
						RuntimeHelpers.GetObjectValue(array22[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(instance72, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				object instance73 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeTop }, null, null, null);
				NewLateBinding.LateSetComplex(instance73, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance73, null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				instance73 = null;
				object instance74 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null);
				NewLateBinding.LateSetComplex(instance74, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance74, null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				instance74 = null;
				object instance75 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeRight }, null, null, null);
				NewLateBinding.LateSetComplex(instance75, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance75, null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				instance75 = null;
				object instance76 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeBottom }, null, null, null);
				NewLateBinding.LateSetComplex(instance76, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance76, null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				instance76 = null;
				object instance77 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlInsideHorizontal }, null, null, null);
				NewLateBinding.LateSetComplex(instance77, null, "LineStyle", new object[1] { XlLineStyle.xlDot }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance77, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
				instance77 = null;
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "columns", new object[1] { "D:D" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "ColumnWidth", new object[1] { 1.5 }, null, null, OptimisticSet: false, RValueBase: true);
				obj = null;
			}
		}

		private void PutData(object sheet)
		{
			object obj = sheet;
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				CValue cValue3;
				CValue cValue4;
				CValue cValue5;
				CValue cValue6;
				CSection cSection;
				CDistributor cDistributor;
				CCollector cCollector;
				CSupport cSupport;
				CFeedLiquid cFeedLiquid;
				CFeedGas cFeedGas;
				CDrawoffLiquid cDrawoffLiquid;
				CDrawoffGas cDrawoffGas;
				CDistributorResult cDistributorResult;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num2];
					if (cSection.SectionType != CSection.eSectionType.stTRAY)
					{
						short num3 = 1;
						object instance = obj;
						object[] array = new object[2];
						object[] array2 = array;
						object obj2 = obj;
						object instance2 = obj2;
						object[] array3 = new object[2];
						object[] array4 = array3;
						int num4 = 4;
						array4[0] = num4;
						object[] array5 = array3;
						int num5 = 5 + num2 * 2;
						array5[1] = num5;
						array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "Cells", array3, null, null, null));
						object[] array6 = array;
						object obj3 = obj;
						object instance3 = obj3;
						object[] array7 = new object[2];
						object[] array8 = array7;
						int num6 = 16;
						array8[0] = num6;
						object[] array9 = array7;
						int num7 = 5 + num2 * 2 + 1;
						array9[1] = num7;
						array6[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array7, null, null, null));
						object[] array10 = array;
						object[] arguments = array10;
						bool[] array11 = new bool[2] { true, true };
						object instance4 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array11);
						if (array11[0])
						{
							NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
							{
								num4,
								num5,
								RuntimeHelpers.GetObjectValue(array10[0])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (array11[1])
						{
							NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
							{
								num6,
								num7,
								RuntimeHelpers.GetObjectValue(array10[1])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						NewLateBinding.LateSetComplex(instance4, null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.Diameter.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						if (Operators.CompareString(cSection.PackingGeometryData.PackingType.RawValue, "OF-C.36", TextCompare: false) == 0)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
							{
								(short)unchecked(3 + num3),
								5 + num2 * 2
							}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.PackingType.ValueAsString + " (" + cSection.PackingGeometryData.NoOfM250XLayers.ValueAsString + " M250.X)" }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
							{
								(short)unchecked(3 + num3),
								5 + num2 * 2
							}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.PackingType.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						}
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.MaterialType.ValueAsString + "/" + cSection.PackingGeometryData.Thickness.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.NTSReq.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						if (Operators.CompareString(cSection.PackingGeometryData.NTSReq.ValueAsString, "n", TextCompare: false) != 0)
						{
							if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
								{
									(short)unchecked(3 + num3),
									5 + num2 * 2
								}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.HETP.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
								{
									(short)unchecked(3 + num3),
									5 + num2 * 2
								}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.NTSMReq.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
							}
						}
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.height.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.Systemfactor.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecMax).AverageHoldup.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						CValue cValue = ValueFactory.CreateWeightValue(0.0, 0.0, 100.0, "#0.000", "#0.000");
						CValue cValue2 = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 100.0, "#0.000", "#0.000");
						cValue.SI = cSection.CalculatedResult.Weight.SI + cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.SI * cSection.PackingGeometryData.height.SI / 100.0 * 3.14159 / 4.0 * Math.Pow(cSection.PackingGeometryData.Diameter.SI / 1000.0, 2.0) * (cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.SI + cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI) / 2.0;
						cValue2.SI = cValue.SI * 9.81 / 1000.0 / (Math.PI / 4.0 * Math.Pow(cSection.PackingGeometryData.Diameter.SI / 1000.0, 2.0));
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cValue.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cValue2.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 2);
						if (cSection.Mixed.RawValue)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
							{
								(short)unchecked(3 + num3),
								5 + num2 * 2
							}, null, null, null), null, "Value", new object[1] { "Yes" }, null, null, OptimisticSet: false, RValueBase: true);
						}
						num3 = (short)(num3 + 3);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).PressureDrop.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						cValue3 = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 100.0, "#0.000", "#0.000");
						cValue4 = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 100.0, "#0.000", "#0.000");
						cValue3.SI = cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.SI / cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.SI * Math.Sqrt(cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.SI / cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.SI);
						cValue4.SI = cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI / cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI * Math.Sqrt(cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI / cSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { Conversions.ToDouble(cValue3.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { Conversions.ToDouble(cValue4.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						InternalBase internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(0)];
						cDistributor = (CDistributor)internalBase;
						cDistributorResult = (CDistributorResult)cSection.SectionInternals.InternalResults[Conversions.ToString(0)];
						object instance5 = obj;
						object[] array12 = new object[2];
						object[] array13 = array12;
						obj3 = obj;
						object instance6 = obj3;
						object[] array14 = new object[2];
						object[] array15 = array14;
						short num8 = (short)unchecked(3 + num3);
						array15[0] = num8;
						object[] array16 = array14;
						num7 = 5 + num2 * 2;
						array16[1] = num7;
						array13[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance6, null, "Cells", array14, null, null, null));
						object[] array17 = array12;
						obj2 = obj;
						object instance7 = obj2;
						object[] array18 = new object[2];
						object[] array19 = array18;
						num6 = (short)unchecked(3 + num3) + 3;
						array19[0] = num6;
						object[] array20 = array18;
						num5 = 5 + num2 * 2 + 1;
						array20[1] = num5;
						array17[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array18, null, null, null));
						array10 = array12;
						object[] arguments2 = array10;
						array11 = new bool[2] { true, true };
						object instance8 = NewLateBinding.LateGet(instance5, null, "Range", arguments2, null, null, array11);
						if (array11[0])
						{
							NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
							{
								num8,
								num7,
								RuntimeHelpers.GetObjectValue(array10[0])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (array11[1])
						{
							NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
							{
								num6,
								num5,
								RuntimeHelpers.GetObjectValue(array10[1])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						NewLateBinding.LateSetComplex(instance8, null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.InternalType.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.Material.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cDistributor.Quality.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						if (Operators.CompareString(internalBase.InternalType.RawValue, "VRD", TextCompare: false) == 0)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
							{
								(short)unchecked(3 + num3),
								5 + num2 * 2
							}, null, null, null), null, "Value", new object[1] { cDistributor.Overlap.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
							{
								(short)unchecked(3 + num3),
								5 + num2 * 2
							}, null, null, null), null, "Value", new object[1] { vCheck(cDistributor.DripPointDensity.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cDistributor.Lsl.ValueAsString + "/" + Conversions.ToString(cDistributor.Lmin.SI) + "/" + Conversions.ToString(cDistributor.Lmax.SI) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { cDistributorResult.LSLAbs.ValueAsString + "/" + cDistributorResult.LminAbs.ValueAsString + "/" + cDistributorResult.LmaxAbs.ValueAsString }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 2);
						object instance9 = obj;
						array12 = new object[2];
						object[] array21 = array12;
						obj3 = obj;
						object instance10 = obj3;
						array14 = new object[2];
						object[] array22 = array14;
						num8 = (short)unchecked(3 + num3);
						array22[0] = num8;
						object[] array23 = array14;
						num7 = 5 + num2 * 2;
						array23[1] = num7;
						array21[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance10, null, "Cells", array14, null, null, null));
						object[] array24 = array12;
						obj2 = obj;
						object instance11 = obj2;
						array18 = new object[2];
						object[] array25 = array18;
						num6 = (short)unchecked(3 + num3) + 3;
						array25[0] = num6;
						object[] array26 = array18;
						num5 = 5 + num2 * 2 + 1;
						array26[1] = num5;
						array24[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance11, null, "Cells", array18, null, null, null));
						array10 = array12;
						object[] arguments3 = array10;
						array11 = new bool[2] { true, true };
						object instance12 = NewLateBinding.LateGet(instance9, null, "Range", arguments3, null, null, array11);
						if (array11[0])
						{
							NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
							{
								num8,
								num7,
								RuntimeHelpers.GetObjectValue(array10[0])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (array11[1])
						{
							NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
							{
								num6,
								num5,
								RuntimeHelpers.GetObjectValue(array10[1])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						NewLateBinding.LateSetComplex(instance12, null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(1)];
						cCollector = (CCollector)internalBase;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.InternalType.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cCollector.ResidenceTime.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.Material.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(2)];
						cSupport = (CSupport)internalBase;
						CSupportResult cSupportResult = (CSupportResult)cSection.SectionInternals.InternalResults[Conversions.ToString(2)];
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { Operators.ConcatenateObject(vCheck(internalBase.InternalType.ValueAsString), Interaction.IIf(Strings.Len(cSupportResult.BeamType.ValueAsString) != 0, "/" + cSupportResult.BeamType.ValueAsString, string.Empty)) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						num3 = (short)(num3 + 1);
						cFeedLiquid = (CFeedLiquid)cSection.SectionInternals.Internals[Conversions.ToString(5)];
						cFeedGas = (CFeedGas)cSection.SectionInternals.Internals[Conversions.ToString(4)];
						cDrawoffLiquid = (CDrawoffLiquid)cSection.SectionInternals.Internals[Conversions.ToString(7)];
						cDrawoffGas = (CDrawoffGas)cSection.SectionInternals.Internals[Conversions.ToString(6)];
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { "Liquid" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { "Gas" }, null, null, OptimisticSet: false, RValueBase: true);
						object instance13 = obj;
						array12 = new object[2];
						object[] array27 = array12;
						obj3 = obj;
						object instance14 = obj3;
						array14 = new object[2];
						object[] array28 = array14;
						num8 = (short)unchecked(3 + num3);
						array28[0] = num8;
						object[] array29 = array14;
						num7 = 5 + num2 * 2;
						array29[1] = num7;
						array27[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance14, null, "Cells", array14, null, null, null));
						object[] array30 = array12;
						obj2 = obj;
						object instance15 = obj2;
						array18 = new object[2];
						object[] array31 = array18;
						short num9 = (short)unchecked(3 + num3);
						array31[0] = num9;
						object[] array32 = array18;
						num6 = 5 + num2 * 2 + 1;
						array32[1] = num6;
						array30[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance15, null, "Cells", array18, null, null, null));
						array10 = array12;
						object[] arguments4 = array10;
						array11 = new bool[2] { true, true };
						object instance16 = NewLateBinding.LateGet(instance13, null, "Range", arguments4, null, null, array11);
						if (array11[0])
						{
							NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
							{
								num8,
								num7,
								RuntimeHelpers.GetObjectValue(array10[0])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (array11[1])
						{
							NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
							{
								num9,
								num6,
								RuntimeHelpers.GetObjectValue(array10[1])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						object instance17 = NewLateBinding.LateGet(instance16, null, "Cells", new object[0], null, null, null);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance17, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(instance17, null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						instance17 = null;
						num3 = (short)(num3 + 1);
						object instance18 = obj;
						array12 = new object[2];
						object[] array33 = array12;
						obj3 = obj;
						object instance19 = obj3;
						array14 = new object[2];
						object[] array34 = array14;
						num9 = (short)unchecked(3 + num3);
						array34[0] = num9;
						object[] array35 = array14;
						num7 = 5 + num2 * 2;
						array35[1] = num7;
						array33[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance19, null, "Cells", array14, null, null, null));
						object[] array36 = array12;
						obj2 = obj;
						object instance20 = obj2;
						array18 = new object[2];
						object[] array37 = array18;
						num6 = (short)unchecked(3 + num3) + 7;
						array37[0] = num6;
						object[] array38 = array18;
						num5 = 5 + num2 * 2 + 1;
						array38[1] = num5;
						array36[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance20, null, "Cells", array18, null, null, null));
						array10 = array12;
						object[] arguments5 = array10;
						array11 = new bool[2] { true, true };
						object instance21 = NewLateBinding.LateGet(instance18, null, "Range", arguments5, null, null, array11);
						if (array11[0])
						{
							NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
							{
								num9,
								num7,
								RuntimeHelpers.GetObjectValue(array10[0])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (array11[1])
						{
							NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
							{
								num6,
								num5,
								RuntimeHelpers.GetObjectValue(array10[1])
							}, null, null, OptimisticSet: true, RValueBase: false);
						}
						NewLateBinding.LateSetComplex(instance21, null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedLiquid.LiquidFeedRate.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedGas.GasFeedRate.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedLiquid.LiquidFeedDensity.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedGas.GasFeedDensity.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						internalBase = cFeedLiquid;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.InternalType.ValueAsString) + vCheck(cFeedLiquid.FlashSystem.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedLiquid.RingPipeTemperature.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cFeedLiquid.PressureAtBoilingPoint.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						cValue5 = ValueFactory.CreateVolumetricFlowrateLiquidValue();
						cValue6 = ValueFactory.CreateVolumetricFlowrateGasValue();
						internalBase = cDrawoffLiquid;
						if (Operators.CompareString(vCheck(internalBase.InternalType.ValueAsString), string.Empty, TextCompare: false) != 0 && cDrawoffLiquid.LiquidDrawoffRate.SI != 0.0)
						{
							cValue5.SI = cDrawoffLiquid.LiquidDrawoffRate.SI / cDrawoffLiquid.LiquidDrawoffDensity.SI;
						}
						internalBase = cDrawoffGas;
						if (Operators.CompareString(vCheck(internalBase.InternalType.ValueAsString), string.Empty, TextCompare: false) != 0 && cDrawoffGas.GasDrawoffRate.SI != 0.0)
						{
							cValue6.SI = cDrawoffGas.GasDrawoffRate.SI / cDrawoffGas.GasDrawoffDensity.SI;
						}
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(cValue5.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { vCheck(cValue6.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
						internalBase = cDrawoffLiquid;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.InternalType.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						internalBase = cDrawoffGas;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num3),
							5 + num2 * 2 + 1
						}, null, null, null), null, "Value", new object[1] { vCheck(internalBase.InternalType.ValueAsString) }, null, null, OptimisticSet: false, RValueBase: true);
						num3 = (short)(num3 + 1);
					}
				}
				obj = null;
				cValue3 = null;
				cValue4 = null;
				cValue5 = null;
				cValue6 = null;
				cSection = null;
				cDistributor = null;
				cCollector = null;
				cSupport = null;
				cFeedLiquid = null;
				cFeedGas = null;
				cDrawoffLiquid = null;
				cDrawoffGas = null;
				cDistributorResult = null;
			}
		}

		private void PutLabels(object sheet)
		{
			int num = 0;
			object obj = sheet;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
			{
				(short)3,
				(short)5
			}, null, null, null), null, "Value", new object[1] { "Bed" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
			{
				(short)3,
				(short)5
			}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			checked
			{
				short num2 = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				int num7;
				int num5;
				short num3;
				object obj3;
				object obj2;
				short num6;
				short num4;
				object[] array10;
				bool[] array11;
				for (num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					CSection cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num3];
					if (cSection.SectionType == CSection.eSectionType.stPacking)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)3,
							5 + num3 * 2
						}, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)3,
							5 + num3 * 2
						}, null, null, null), null, "Value", new object[1] { Conversions.ToString(unchecked((int)num3)) + " (Tray)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)3,
						5 + num3 * 2
					}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					object instance = obj;
					object[] array = new object[2];
					object[] array2 = array;
					obj2 = obj;
					object instance2 = obj2;
					object[] array3 = new object[2];
					object[] array4 = array3;
					num4 = 3;
					array4[0] = num4;
					object[] array5 = array3;
					num5 = 5 + num3 * 2;
					array5[1] = num5;
					array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "Cells", array3, null, null, null));
					object[] array6 = array;
					obj3 = obj;
					object instance3 = obj3;
					object[] array7 = new object[2];
					object[] array8 = array7;
					num6 = 3;
					array8[0] = num6;
					object[] array9 = array7;
					num7 = 5 + num3 * 2 + 1;
					array9[1] = num7;
					array6[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array7, null, null, null));
					array10 = array;
					object[] arguments = array10;
					array11 = new bool[2] { true, true };
					object instance4 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array11);
					if (array11[0])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num4,
							num5,
							RuntimeHelpers.GetObjectValue(array10[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array11[1])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num6,
							num7,
							RuntimeHelpers.GetObjectValue(array10[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					NewLateBinding.LateSetComplex(instance4, null, "HorizontalAlignment", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
					if (num == 0 && cSection.SectionType == CSection.eSectionType.stPacking)
					{
						num = (int)Math.Round(100.0 * cSection.PackingGeometryData.FlowMultiplier.LiquidMax);
					}
				}
				num3 = 1;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Diameter" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Packing type" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Material/thickness" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "NTS req." }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num3),
						(short)5
					}, null, null, null), null, "Value", new object[1] { "HETP" }, null, null, OptimisticSet: false, RValueBase: true);
					num3 = (short)(num3 + 1);
				}
				else
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num3),
						(short)5
					}, null, null, null), null, "Value", new object[1] { "NTSM expected" }, null, null, OptimisticSet: false, RValueBase: true);
					num3 = (short)(num3 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Height" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Foam factor" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Liquid holdup (" + Conversions.ToString(num) + "%)" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Pressure drop" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Weight (wet)" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Weight (specific)" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Manhole diameter" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Mixed bed" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 3);
				short num8 = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				for (short num9 = 1; num9 <= num8; num9 = (short)unchecked(num9 + 1))
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num3) - 1,
						5 + num9 * 2
					}, null, null, null), null, "Value", new object[1] { "Top" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num3) - 1,
						5 + num9 * 2 + 1
					}, null, null, null), null, "Value", new object[1] { "Bottom" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				object instance5 = obj;
				object[] array12 = new object[2];
				object[] array13 = array12;
				obj3 = obj;
				object instance6 = obj3;
				object[] array14 = new object[2];
				object[] array15 = array14;
				num7 = (short)unchecked(3 + num3) - 1;
				array15[0] = num7;
				object[] array16 = array14;
				num5 = 7;
				array16[1] = num5;
				array13[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance6, null, "Cells", array14, null, null, null));
				object[] array17 = array12;
				obj2 = obj;
				object instance7 = obj2;
				object[] array18 = new object[2];
				object[] array19 = array18;
				int num10 = (short)unchecked(3 + num3) - 1;
				array19[0] = num10;
				object[] array20 = array18;
				int num11 = 5 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2 + 1;
				array20[1] = num11;
				array17[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array18, null, null, null));
				array10 = array12;
				object[] arguments2 = array10;
				array11 = new bool[2] { true, true };
				object instance8 = NewLateBinding.LateGet(instance5, null, "Range", arguments2, null, null, array11);
				if (array11[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num7,
						num5,
						RuntimeHelpers.GetObjectValue(array10[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array11[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num10,
						num11,
						RuntimeHelpers.GetObjectValue(array10[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(instance8, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "HorizontalAlignment", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Gas load" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Gas density" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Gas viscosity" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Liquid load" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Liquid density" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Liquid viscosity" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Surface tension" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Capacity" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "F-Factor" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Spec. liquid load" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "dp/dz" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "L/G (rG/rL)1/2" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "characters", new object[2] { 12, 3 }, new string[2] { "Start", "length" }, null, null), null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "characters", new object[2] { 6, 1 }, new string[2] { "Start", "length" }, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Symbol" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "characters", new object[2] { 9, 1 }, new string[2] { "Start", "length" }, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Symbol" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Distributor" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Material" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Quality" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "DPD (VRD: Overlap)" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "LSL/Lmin/Lmax" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Range of distributor" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 2);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Collector" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Residence time" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Material" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Support system " }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 2);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Feed" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Load" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Density" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Feed system" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Feed temperature" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "PBoilFeed" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Drawoff" }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = (short)(num3 + 1);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + num3),
					(short)5
				}, null, null, null), null, "Value", new object[1] { "Drawoff type" }, null, null, OptimisticSet: false, RValueBase: true);
				object instance9 = obj;
				array12 = new object[2];
				object[] array21 = array12;
				obj3 = obj;
				object instance10 = obj3;
				array14 = new object[2];
				object[] array22 = array14;
				num11 = 4;
				array22[0] = num11;
				object[] array23 = array14;
				num6 = 5;
				array23[1] = num6;
				array21[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance10, null, "Cells", array14, null, null, null));
				object[] array24 = array12;
				obj2 = obj;
				object instance11 = obj2;
				array18 = new object[2];
				object[] array25 = array18;
				num4 = (short)unchecked(3 + num3);
				array25[0] = num4;
				object[] array26 = array18;
				short num12 = 5;
				array26[1] = num12;
				array24[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance11, null, "Cells", array18, null, null, null));
				array10 = array12;
				object[] arguments3 = array10;
				array11 = new bool[2] { true, true };
				object instance12 = NewLateBinding.LateGet(instance9, null, "Range", arguments3, null, null, array11);
				if (array11[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num11,
						num6,
						RuntimeHelpers.GetObjectValue(array10[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array11[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num4,
						num12,
						RuntimeHelpers.GetObjectValue(array10[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance12, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				object instance13 = obj;
				array12 = new object[2];
				object[] array27 = array12;
				obj3 = obj;
				object instance14 = obj3;
				array14 = new object[2];
				object[] array28 = array14;
				num11 = 4;
				array28[0] = num11;
				object[] array29 = array14;
				num12 = 5;
				array29[1] = num12;
				array27[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance14, null, "Cells", array14, null, null, null));
				object[] array30 = array12;
				obj2 = obj;
				object instance15 = obj2;
				array18 = new object[2];
				object[] array31 = array18;
				num6 = (short)unchecked(3 + num3);
				array31[0] = num6;
				object[] array32 = array18;
				num4 = 5;
				array32[1] = num4;
				array30[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance15, null, "Cells", array18, null, null, null));
				array10 = array12;
				object[] arguments4 = array10;
				array11 = new bool[2] { true, true };
				object instance16 = NewLateBinding.LateGet(instance13, null, "Range", arguments4, null, null, array11);
				if (array11[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num11,
						num12,
						RuntimeHelpers.GetObjectValue(array10[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array11[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num6,
						num4,
						RuntimeHelpers.GetObjectValue(array10[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance16, null, "columns", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
				obj = null;
			}
		}

		private void LiftAllNumbersInString(object aCell)
		{
			checked
			{
				short num = (short)Strings.Len(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(aCell, null, "Value", new object[0], null, null, null)));
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (Versioned.IsNumeric(Strings.Mid(Conversions.ToString(NewLateBinding.LateGet(aCell, null, "Value", new object[0], null, null, null)), num2, 1)))
					{
						object[] array = new object[2] { num2, 1 };
						string[] argumentNames = new string[2] { "Start", "length" };
						bool[] array2 = new bool[2] { true, false };
						object instance = NewLateBinding.LateGet(aCell, null, "characters", array, argumentNames, null, array2);
						if (array2[0])
						{
							num2 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(short));
						}
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
			}
		}

		private void PutUnits(object sheet)
		{
			checked
			{
				if (mdlSulcolGlobals.gProject.SectionController.Packings.Count > 0)
				{
					CSection cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.Packings[1];
					short num = 1;
					object obj = sheet;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.Diameter.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 2);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { "- / " + cSection.PackingGeometryData.Thickness.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 2);
					if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("NTSMHETP").Value, "optHETP", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num),
							6
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.HETP.Label }, null, null, OptimisticSet: false, RValueBase: true);
						num = (short)(num + 1);
					}
					else
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
						{
							(short)unchecked(3 + num),
							6
						}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.NTSMReq.Label }, null, null, OptimisticSet: false, RValueBase: true);
						num = (short)(num + 1);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.height.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 2);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.Weight.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { "[kN/m2]" }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.PackingGeometryData.Diameter.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 4);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).PressureDrop.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 6);
					InternalBase internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(0)];
					CDistributor cDistributor = (CDistributor)internalBase;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cDistributor.Lsl.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { ValueFactory.CreateVolumetricFlowrateLiquidValue().Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 3);
					internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(1)];
					CCollector cCollector = (CCollector)internalBase;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cCollector.ResidenceTime.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 5);
					internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(5)];
					CFeedLiquid cFeedLiquid = (CFeedLiquid)internalBase;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cFeedLiquid.LiquidFeedRate.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cFeedLiquid.LiquidFeedDensity.Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 2);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cFeedLiquid.RingPipeTemperature.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { cFeedLiquid.PressureAtBoilingPoint.Label }, null, null, OptimisticSet: false, RValueBase: true);
					num = (short)(num + 1);
					internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(7)];
					CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)internalBase;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null), null, "Value", new object[1] { ValueFactory.CreateVolumetricFlowrateLiquidValue().Label }, null, null, OptimisticSet: false, RValueBase: true);
					LiftAllNumbersInString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
					{
						(short)unchecked(3 + num),
						6
					}, null, null, null)));
					num = (short)(num + 2);
					object instance = obj;
					object[] array = new object[2];
					object[] array2 = array;
					object obj2 = obj;
					object instance2 = obj2;
					object[] array3 = new object[2];
					object[] array4 = array3;
					int num2 = 4;
					array4[0] = num2;
					object[] array5 = array3;
					int num3 = 6;
					array5[1] = num3;
					array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "Cells", array3, null, null, null));
					object[] array6 = array;
					object obj3 = obj;
					object instance3 = obj3;
					object[] array7 = new object[2];
					object[] array8 = array7;
					short num4 = (short)unchecked(3 + num);
					array8[0] = num4;
					object[] array9 = array7;
					int num5 = 6;
					array9[1] = num5;
					array6[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array7, null, null, null));
					object[] array10 = array;
					object[] arguments = array10;
					bool[] array11 = new bool[2] { true, true };
					object instance4 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array11);
					if (array11[0])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num2,
							num3,
							RuntimeHelpers.GetObjectValue(array10[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array11[1])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num4,
							num5,
							RuntimeHelpers.GetObjectValue(array10[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					NewLateBinding.LateSetComplex(instance4, null, "HorizontalAlignment", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					object instance5 = obj;
					object[] array12 = new object[2];
					object[] array13 = array12;
					obj3 = obj;
					object instance6 = obj3;
					object[] array14 = new object[2];
					object[] array15 = array14;
					num5 = 4;
					array15[0] = num5;
					object[] array16 = array14;
					num3 = 6;
					array16[1] = num3;
					array13[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance6, null, "Cells", array14, null, null, null));
					object[] array17 = array12;
					obj2 = obj;
					object instance7 = obj2;
					object[] array18 = new object[2];
					object[] array19 = array18;
					num4 = (short)unchecked(3 + num);
					array19[0] = num4;
					object[] array20 = array18;
					num2 = 6;
					array20[1] = num2;
					array17[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array18, null, null, null));
					array10 = array12;
					object[] arguments2 = array10;
					array11 = new bool[2] { true, true };
					object instance8 = NewLateBinding.LateGet(instance5, null, "Range", arguments2, null, null, array11);
					if (array11[0])
					{
						NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
						{
							num5,
							num3,
							RuntimeHelpers.GetObjectValue(array10[0])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					if (array11[1])
					{
						NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
						{
							num4,
							num2,
							RuntimeHelpers.GetObjectValue(array10[1])
						}, null, null, OptimisticSet: true, RValueBase: false);
					}
					NewLateBinding.LateCall(NewLateBinding.LateGet(instance8, null, "columns", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
					obj = null;
					cSection = null;
					cDistributor = null;
					cCollector = null;
					cFeedLiquid = null;
					cDrawoffLiquid = null;
					internalBase = null;
				}
			}
		}

		private void ColorizeExcelSheet(object sheet)
		{
			object obj = sheet;
			object instance = obj;
			object[] array = new object[2];
			object[] array2 = array;
			object obj2 = obj;
			object instance2 = obj2;
			object[] array3 = new object[2];
			object[] array4 = array3;
			short num = 3;
			array4[0] = num;
			object[] array5 = array3;
			short num2 = 5;
			array5[1] = num2;
			array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "Cells", array3, null, null, null));
			object[] array6 = array;
			object obj3 = obj;
			object instance3 = obj3;
			object[] array7 = new object[2];
			object[] array8 = array7;
			short num3 = 3;
			array8[0] = num3;
			object[] array9 = array7;
			int num4 = checked(5 + mdlSulcolGlobals.gProject.SectionController.sections.Count * 2 + 1);
			array9[1] = num4;
			array6[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array7, null, null, null));
			object[] array10 = array;
			object[] arguments = array10;
			bool[] array11 = new bool[2] { true, true };
			object instance4 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array11);
			if (array11[0])
			{
				NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
				{
					num,
					num2,
					RuntimeHelpers.GetObjectValue(array10[0])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			if (array11[1])
			{
				NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
				{
					num3,
					num4,
					RuntimeHelpers.GetObjectValue(array10[1])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			NewLateBinding.LateCall(instance4, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
			object instance5 = obj;
			array10 = new object[2];
			object[] array12 = array10;
			obj3 = obj;
			object instance6 = obj3;
			object[] array13 = new object[2];
			object[] array14 = array13;
			num4 = 4;
			array14[0] = num4;
			object[] array15 = array13;
			num3 = 5;
			array15[1] = num3;
			array12[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance6, null, "Cells", array13, null, null, null));
			object[] array16 = array10;
			obj2 = obj;
			object instance7 = obj2;
			object[] array17 = new object[2];
			object[] array18 = array17;
			int num5 = 50;
			array18[0] = num5;
			object[] array19 = array17;
			num2 = 5;
			array19[1] = num2;
			array16[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array17, null, null, null));
			array = array10;
			object[] arguments2 = array;
			array11 = new bool[2] { true, true };
			object instance8 = NewLateBinding.LateGet(instance5, null, "Range", arguments2, null, null, array11);
			if (array11[0])
			{
				NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
				{
					num4,
					num3,
					RuntimeHelpers.GetObjectValue(array[0])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			if (array11[1])
			{
				NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
				{
					num5,
					num2,
					RuntimeHelpers.GetObjectValue(array[1])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			NewLateBinding.LateCall(instance8, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray16 }, null, null, OptimisticSet: false, RValueBase: true);
			object instance9 = obj;
			array10 = new object[2];
			object[] array20 = array10;
			obj3 = obj;
			object instance10 = obj3;
			array13 = new object[2];
			object[] array21 = array13;
			num5 = 4;
			array21[0] = num5;
			object[] array22 = array13;
			num4 = 6;
			array22[1] = num4;
			array20[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance10, null, "Cells", array13, null, null, null));
			object[] array23 = array10;
			obj2 = obj;
			object instance11 = obj2;
			array17 = new object[2];
			object[] array24 = array17;
			int num6 = 50;
			array24[0] = num6;
			object[] array25 = array17;
			int num7 = 6;
			array25[1] = num7;
			array23[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance11, null, "Cells", array17, null, null, null));
			array = array10;
			object[] arguments3 = array;
			array11 = new bool[2] { true, true };
			object instance12 = NewLateBinding.LateGet(instance9, null, "Range", arguments3, null, null, array11);
			if (array11[0])
			{
				NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
				{
					num5,
					num4,
					RuntimeHelpers.GetObjectValue(array[0])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			if (array11[1])
			{
				NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
				{
					num6,
					num7,
					RuntimeHelpers.GetObjectValue(array[1])
				}, null, null, OptimisticSet: true, RValueBase: false);
			}
			NewLateBinding.LateCall(instance12, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
			obj = null;
		}

		private void WriteInfo(object eOb)
		{
			short i = 1;
			object obj = eOb;
			checked
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Project No." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.ProjectNumber }, null, null, OptimisticSet: false, RValueBase: true);
				short d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Project Name" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.Reference }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Order No." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 2;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Column No." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.ColumnNumber }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Column Name" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.Item }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Material" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Column Type" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "Monobloc" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "revamp" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "new col." }, null, null, OptimisticSet: false, RValueBase: true);
				d = 2;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Pressure Top/Btm" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.TopPressure.Label }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { mdlSulcolGlobals.gProject.Info.TopPressure.ValueAsString + "/" + Strings.Format(mdlSulcolGlobals.gProject.Info.TopPressure.get_UnifiedValue(aForceThrough: false) + mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.get_UnifiedValue(aForceThrough: false), mdlSulcolGlobals.gProject.Info.TotalPressureDifferenceWithInternals.FormatString) }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Temperature Top/Btm" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, "°C", "°F")) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 2;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Design of Internals" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Gasketmaterial" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Fouling" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "floats" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "sinks" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "soft" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "hard" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "clings" }, null, null, OptimisticSet: false, RValueBase: true);
				d = 1;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Particlesize" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "FormulaR1C1", new object[1] { "[mm]" }, null, null, OptimisticSet: false, RValueBase: true);
				object instance = NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "characters", new object[2] { 2, 1 }, new string[2] { "Start", "length" }, null, null), null, "Font", new object[0], null, null, null);
				NewLateBinding.LateSetComplex(instance, null, "Name", new object[1] { "Symbol" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "FontStyle", new object[1] { "Standard" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Size", new object[1] { 13 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Strikethrough", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "OutlineFont", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Underline", new object[1] { XlUnderlineStyle.xlUnderlineStyleNone }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "ColorIndex", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlAutomatic }, null, null, OptimisticSet: false, RValueBase: true);
				instance = null;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				d = 8;
				Inc(ref i, ref d);
				object instance2 = obj;
				object[] array = new object[2];
				object[] array2 = array;
				object obj2 = obj;
				object instance3 = obj2;
				object[] array3 = new object[2];
				object[] array4 = array3;
				d = 3;
				array4[0] = d;
				object[] array5 = array3;
				int num = 1;
				array5[1] = num;
				array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "Cells", array3, null, null, null));
				object[] array6 = array;
				object obj3 = obj;
				object instance4 = obj3;
				object[] array7 = new object[2] { i, null };
				object[] array8 = array7;
				int num2 = 1;
				array8[1] = num2;
				object[] array9 = array7;
				object[] arguments = array9;
				bool[] array10 = new bool[2] { true, false };
				object obj4 = NewLateBinding.LateGet(instance4, null, "Cells", arguments, null, null, array10);
				if (array10[0])
				{
					i = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(short));
				}
				array6[1] = RuntimeHelpers.GetObjectValue(obj4);
				object[] array11 = array;
				object[] arguments2 = array11;
				bool[] array12 = new bool[2] { true, true };
				object instance5 = NewLateBinding.LateGet(instance2, null, "Range", arguments2, null, null, array12);
				if (array12[0])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						d,
						num,
						RuntimeHelpers.GetObjectValue(array11[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array12[1])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						i,
						num2,
						RuntimeHelpers.GetObjectValue(array11[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(instance5, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "columns", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
				object instance6 = obj;
				array = new object[2];
				object[] array13 = array;
				obj3 = obj;
				object instance7 = obj3;
				object[] array14 = new object[2];
				object[] array15 = array14;
				d = 3;
				array15[0] = d;
				object[] array16 = array14;
				num2 = 2;
				array16[1] = num2;
				array13[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance7, null, "Cells", array14, null, null, null));
				object[] array17 = array;
				obj2 = obj;
				object instance8 = obj2;
				object[] array18 = new object[2] { i, null };
				object[] array19 = array18;
				num = 2;
				array19[1] = num;
				array11 = array18;
				object[] arguments3 = array11;
				array12 = new bool[2] { true, false };
				object obj5 = NewLateBinding.LateGet(instance8, null, "Cells", arguments3, null, null, array12);
				if (array12[0])
				{
					i = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array11[0]), typeof(short));
				}
				array17[1] = RuntimeHelpers.GetObjectValue(obj5);
				array3 = array;
				object[] arguments4 = array3;
				array10 = new bool[2] { true, true };
				object instance9 = NewLateBinding.LateGet(instance6, null, "Range", arguments4, null, null, array10);
				if (array10[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						d,
						num2,
						RuntimeHelpers.GetObjectValue(array3[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array10[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						i,
						num,
						RuntimeHelpers.GetObjectValue(array3[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(instance9, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "columns", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
				object instance10 = obj;
				array = new object[2];
				object[] array20 = array;
				obj3 = obj;
				object instance11 = obj3;
				array14 = new object[2];
				object[] array21 = array14;
				d = 3;
				array21[0] = d;
				object[] array22 = array14;
				num2 = 3;
				array22[1] = num2;
				array20[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance11, null, "Cells", array14, null, null, null));
				object[] array23 = array;
				obj2 = obj;
				object instance12 = obj2;
				array18 = new object[2] { i, null };
				object[] array24 = array18;
				num = 3;
				array24[1] = num;
				array11 = array18;
				object[] arguments5 = array11;
				array12 = new bool[2] { true, false };
				object obj6 = NewLateBinding.LateGet(instance12, null, "Cells", arguments5, null, null, array12);
				if (array12[0])
				{
					i = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array11[0]), typeof(short));
				}
				array23[1] = RuntimeHelpers.GetObjectValue(obj6);
				array3 = array;
				object[] arguments6 = array3;
				array10 = new bool[2] { true, true };
				object instance13 = NewLateBinding.LateGet(instance10, null, "Range", arguments6, null, null, array10);
				if (array10[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						d,
						num2,
						RuntimeHelpers.GetObjectValue(array3[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array10[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						i,
						num,
						RuntimeHelpers.GetObjectValue(array3[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateCall(instance13, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "columns", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Application", new object[0], null, null, null), null, "Selection", new object[0], null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				d = 12;
				Inc(ref i, ref d);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Authorization" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { "Date" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { "Signature" }, null, null, OptimisticSet: false, RValueBase: true);
				object instance14 = obj;
				array11 = new object[2];
				object[] array25 = array11;
				obj3 = obj;
				object instance15 = obj3;
				array14 = new object[2];
				object[] array26 = array14;
				d = (short)unchecked(3 + i);
				array26[0] = d;
				object[] array27 = array14;
				num2 = 1;
				array27[1] = num2;
				array25[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance15, null, "Cells", array14, null, null, null));
				object[] array28 = array11;
				obj2 = obj;
				object instance16 = obj2;
				array18 = new object[2];
				object[] array29 = array18;
				short num3 = (short)unchecked(3 + i);
				array29[0] = num3;
				object[] array30 = array18;
				num = 3;
				array30[1] = num;
				array28[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance16, null, "Cells", array18, null, null, null));
				array = array11;
				object[] arguments7 = array;
				array12 = new bool[2] { true, true };
				object instance17 = NewLateBinding.LateGet(instance14, null, "Range", arguments7, null, null, array12);
				if (array12[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						d,
						num2,
						RuntimeHelpers.GetObjectValue(array[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array12[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						num3,
						num,
						RuntimeHelpers.GetObjectValue(array[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance17, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = 1;
				Inc(ref i, ref num3);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Representative" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				object instance18 = obj;
				array11 = new object[2];
				object[] array31 = array11;
				obj3 = obj;
				object instance19 = obj3;
				array14 = new object[2];
				object[] array32 = array14;
				num3 = (short)unchecked(3 + i);
				array32[0] = num3;
				object[] array33 = array14;
				num2 = 1;
				array33[1] = num2;
				array31[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance19, null, "Cells", array14, null, null, null));
				object[] array34 = array11;
				obj2 = obj;
				object instance20 = obj2;
				array18 = new object[2];
				object[] array35 = array18;
				d = (short)unchecked(3 + i);
				array35[0] = d;
				object[] array36 = array18;
				num = 3;
				array36[1] = num;
				array34[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance20, null, "Cells", array18, null, null, null));
				array = array11;
				object[] arguments8 = array;
				array12 = new bool[2] { true, true };
				object instance21 = NewLateBinding.LateGet(instance18, null, "Range", arguments8, null, null, array12);
				if (array12[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num3,
						num2,
						RuntimeHelpers.GetObjectValue(array[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array12[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						d,
						num,
						RuntimeHelpers.GetObjectValue(array[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance21, null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = 2;
				Inc(ref i, ref num3);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "TRK Sales" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				object instance22 = obj;
				array11 = new object[2];
				object[] array37 = array11;
				obj3 = obj;
				object instance23 = obj3;
				array14 = new object[2];
				object[] array38 = array14;
				num3 = (short)unchecked(3 + i);
				array38[0] = num3;
				object[] array39 = array14;
				num2 = 1;
				array39[1] = num2;
				array37[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance23, null, "Cells", array14, null, null, null));
				object[] array40 = array11;
				obj2 = obj;
				object instance24 = obj2;
				array18 = new object[2];
				object[] array41 = array18;
				d = (short)unchecked(3 + i);
				array41[0] = d;
				object[] array42 = array18;
				num = 3;
				array42[1] = num;
				array40[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance24, null, "Cells", array18, null, null, null));
				array = array11;
				object[] arguments9 = array;
				array12 = new bool[2] { true, true };
				object instance25 = NewLateBinding.LateGet(instance22, null, "Range", arguments9, null, null, array12);
				if (array12[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num3,
						num2,
						RuntimeHelpers.GetObjectValue(array[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array12[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						d,
						num,
						RuntimeHelpers.GetObjectValue(array[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance25, null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = 2;
				Inc(ref i, ref num3);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Project Manager" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					2
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				object instance26 = obj;
				array11 = new object[2];
				object[] array43 = array11;
				obj3 = obj;
				object instance27 = obj3;
				array14 = new object[2];
				object[] array44 = array14;
				num3 = (short)unchecked(3 + i);
				array44[0] = num3;
				object[] array45 = array14;
				num2 = 1;
				array45[1] = num2;
				array43[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance27, null, "Cells", array14, null, null, null));
				object[] array46 = array11;
				obj2 = obj;
				object instance28 = obj2;
				array18 = new object[2];
				object[] array47 = array18;
				d = (short)unchecked(3 + i);
				array47[0] = d;
				object[] array48 = array18;
				num = 3;
				array48[1] = num;
				array46[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance28, null, "Cells", array18, null, null, null));
				array = array11;
				object[] arguments10 = array;
				array12 = new bool[2] { true, true };
				object instance29 = NewLateBinding.LateGet(instance26, null, "Range", arguments10, null, null, array12);
				if (array12[0])
				{
					NewLateBinding.LateSetComplex(obj3, null, "Cells", new object[3]
					{
						num3,
						num2,
						RuntimeHelpers.GetObjectValue(array[0])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				if (array12[1])
				{
					NewLateBinding.LateSetComplex(obj2, null, "Cells", new object[3]
					{
						d,
						num,
						RuntimeHelpers.GetObjectValue(array[1])
					}, null, null, OptimisticSet: true, RValueBase: false);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance29, null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					3
				}, null, null, null), null, "Value", new object[1] { string.Empty }, null, null, OptimisticSet: false, RValueBase: true);
				num3 = 2;
				Inc(ref i, ref num3);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Value", new object[1] { "Remarks:" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Cells", new object[2]
				{
					(short)unchecked(3 + i),
					1
				}, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "columns", new object[1] { "A:A" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "ColumnWidth", new object[1] { 23 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Cells", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "columns", new object[1] { "B:B" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "ColumnWidth", new object[1] { 9.5 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "columns", new object[1] { "C:C" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "ColumnWidth", new object[1] { 18 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "C3", "C40" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "C45", "C50" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "C3", "C50" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeRight }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "B45", "B50" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "A3", "A53" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "A3", "A40" }, null, null, null), null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "A45", "A50" }, null, null, null), null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "B3", "B40" }, null, null, null), null, "Cells", new object[0], null, null, null), null, "Interior", new object[0], null, null, null), null, "pattern", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlGray8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "R3", "R53" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeRight }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "A45", "C45" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeTop }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "A49", "C50" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeBottom }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Range", new object[2] { "E3", "E50" }, null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeLeft }, null, null, null), null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Range", new object[1] { "A41:C41" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				object instance30 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeTop }, null, null, null);
				NewLateBinding.LateSetComplex(instance30, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance30, null, "Weight", new object[1] { XlBorderWeight.xlMedium }, null, null, OptimisticSet: false, RValueBase: true);
				instance30 = null;
				object instance31 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Borders", new object[1] { XlBordersIndex.xlEdgeBottom }, null, null, null);
				NewLateBinding.LateSetComplex(instance31, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance31, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
				instance31 = null;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "Range", new object[1] { "A41" }, null, null, null), null, "Value", new object[1] { "Application:" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveSheet", new object[0], null, null, null), null, "Pictures", new object[0], null, null, null), null, "Insert", new object[1] { MyProject.Application.Info.DirectoryPath + "\\SuLogo99_klein_s.wmf" }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveSheet", new object[0], null, null, null), null, "Shapes", new object[1] { 1 }, null, null, null), null, "Top", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveSheet", new object[0], null, null, null), null, "Shapes", new object[1] { 1 }, null, null, null), null, "Left", new object[1] { 1152 }, null, null, OptimisticSet: false, RValueBase: true);
				PutSmallBox("B12", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B13", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B20", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B21", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B22", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B23", RuntimeHelpers.GetObjectValue(eOb));
				PutSmallBox("B24", RuntimeHelpers.GetObjectValue(eOb));
				obj = null;
			}
		}

		private void PutSmallBox(string aCell, object eOb)
		{
			object obj = eOb;
			object instance = obj;
			object[] array = new object[1] { aCell };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object instance2 = NewLateBinding.LateGet(instance, null, "Range", arguments, null, null, array2);
			if (array2[0])
			{
				aCell = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
			}
			NewLateBinding.LateCall(instance2, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveCell", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Wingdings" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveCell", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 13 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "ActiveCell", new object[0], null, null, null), null, "FormulaR1C1", new object[1] { "\u00a8" }, null, null, OptimisticSet: false, RValueBase: true);
			obj = null;
		}

		private string vCheck(string Value)
		{
			if (Operators.CompareString(Strings.UCase(Value), "NONE", TextCompare: false) == 0)
			{
				return string.Empty;
			}
			if (Versioned.IsNumeric(Value))
			{
				if (Operators.CompareString(Value, 0.ToString(), TextCompare: false) == 0)
				{
					return string.Empty;
				}
				return Value;
			}
			return Value;
		}

		private void Inc(ref short i, ref short d = 1)
		{
			checked
			{
				i = (short)unchecked(i + d);
			}
		}
	}
}
