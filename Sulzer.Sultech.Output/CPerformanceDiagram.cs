using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Import_Export;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CPerformanceDiagram : IDisposable
	{
		public enum CurveNumbers
		{
			FROTH_BACKUP = 1,
			Flood,
			Weeping,
			Dry_Drop,
			DC_VELOCITY,
			Spray,
			CLEAR_LIQUID_BACKUP,
			MAX_DRY_DROP,
			PRESSURE_DROP,
			WEIR_LOADING,
			MIN_WEIR_LOADING,
			MAX_DC_VELOCITY,
			DESIGN_POINT
		}

		private CSection mSection;

		private Collection mCurves;

		private CTrayCase mTrayCase;

		private Application mExcel;

		private ExcelUICultureChanger mUiHelper;

		private bool mOrdinateIsFlowrate;

		private const short NUMBER_OF_CALCULATIONS = 400;

		private bool disposedValue;

		public bool OrdianteIsFlowrate
		{
			set
			{
				mOrdinateIsFlowrate = value;
			}
		}

		public bool OrdinateIsFlowrate => mOrdinateIsFlowrate;

		public void Init(CSection aSection, Collection aCurveCollection, CTrayCase aTrayCase)
		{
			mSection = aSection;
			mCurves = aCurveCollection;
			mTrayCase = aTrayCase.Copy();
		}

		public void Create()
		{
			CalculateMatrices();
			FillExcelSheet();
			CreateDiagram();
			ShowExcel();
		}

		private void CreateDiagram()
		{
			Chart chart = (Chart)mExcel.Charts.Add(Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Chart chart2 = chart;
			if (CExporter.IsExcelVersion2007OrLater(mExcel))
			{
				SeriesCollection seriesCollection = (SeriesCollection)chart2.SeriesCollection(Missing.Value);
				for (int i = seriesCollection.Count; i >= 1; i = checked(i + -1))
				{
					seriesCollection.Item(i).Delete();
				}
			}
			chart2.ChartType = XlChartType.xlXYScatterSmooth;
			chart2.Name = mdlGLOBAL.APPLICATION_TITLE + " Performance";
			NewLateBinding.LateSetComplex(chart2.Axes(XlAxisType.xlCategory), null, "CategoryType", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlAutomatic }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(chart2.Axes(XlAxisType.xlCategory), null, "MinimumScale", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			string[] array = new string[52]
			{
				"a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
				"k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
				"u", "v", "w", "x", "y", "z", "aa", "ab", "ac", "ad",
				"ae", "af", "ag", "ah", "ai", "aj", "ak", "al", "am", "an",
				"ao", "ap", "aq", "ar", "as", "at", "au", "av", "aw", "ax",
				"ay", "az"
			};
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mCurves.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CCurve cCurve = (CCurve)enumerator.Current;
					chart2.ChartArea.Select();
					NewLateBinding.LateCall(chart2.SeriesCollection(Missing.Value), null, "NewSeries", new object[0], null, null, null, IgnoreReturn: true);
					if (cCurve.ExcelRangeStartRow != cCurve.ExcelRangeEndRow)
					{
						NewLateBinding.LateSetComplex(chart2.SeriesCollection(cCurve.Id), null, "Name", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(mExcel.Worksheets[1], null, "Range", new object[1] { "$" + array[cCurve.Id] + "$1" }, null, null, null), null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(chart2.SeriesCollection(cCurve.Id), null, "XValues", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(mExcel.Worksheets[1], null, "Range", new object[1] { "$a$" + Conversions.ToString((int)cCurve.ExcelRangeStartRow) + ":$a$" + Conversions.ToString((int)cCurve.ExcelRangeEndRow) }, null, null, null), null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(chart2.SeriesCollection(cCurve.Id), null, "Values", new object[1] { RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(mExcel.Worksheets[1], null, "Range", new object[1] { "$" + array[cCurve.Id] + "$" + Conversions.ToString((int)cCurve.ExcelRangeStartRow) + ":$" + array[cCurve.Id] + "$" + Conversions.ToString((int)cCurve.ExcelRangeEndRow) }, null, null, null), null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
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
			chart2.HasTitle = true;
			chart2.ChartTitle.get_Characters((object)Missing.Value, (object)Missing.Value).Text = "Performance Chart";
			NewLateBinding.LateSetComplex(chart2.Axes(XlAxisType.xlCategory), null, "HasTitle", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(chart2.Axes(XlAxisType.xlValue), null, "HasTitle", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				if (OrdinateIsFlowrate)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlValue), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "Vapor Flowrate, CFS" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlValue), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "V-Load, CFS" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlCategory), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "Liquid Flowrate, GPM" }, null, null, OptimisticSet: false, RValueBase: true);
			}
			else
			{
				if (OrdinateIsFlowrate)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlValue), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "Vapor Flowrate, m" + Conversions.ToString(Strings.Chr(179)) + "/h" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlValue), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "V-Load, m" + Conversions.ToString(Strings.Chr(179)) + "/h" }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(chart2.Axes(XlAxisType.xlCategory), null, "AxisTitle", new object[0], null, null, null), null, "characters", new object[0], null, null, null), null, "Text", new object[1] { "Liquid Flowrate, m" + Conversions.ToString(Strings.Chr(179)) + "/h" }, null, null, OptimisticSet: false, RValueBase: true);
			}
			PageSetup pageSetup = chart2.PageSetup;
			pageSetup.LeftHeader = "&BSulzer Chemtech, Confidential&B";
			pageSetup.CenterHeader = "&D";
			pageSetup.RightHeader = "Page &P";
			pageSetup.LeftFooter = string.Empty;
			pageSetup.CenterFooter = string.Empty;
			pageSetup.RightFooter = "&F";
			pageSetup.LeftMargin = mExcel.Application.InchesToPoints(0.75);
			pageSetup.RightMargin = mExcel.Application.InchesToPoints(0.75);
			pageSetup.TopMargin = mExcel.Application.InchesToPoints(1.0);
			pageSetup.BottomMargin = mExcel.Application.InchesToPoints(1.0);
			pageSetup.HeaderMargin = mExcel.Application.InchesToPoints(0.5);
			pageSetup.FooterMargin = mExcel.Application.InchesToPoints(0.5);
			pageSetup.ChartSize = XlObjectSize.xlFitToPage;
			pageSetup.CenterHorizontally = false;
			pageSetup.CenterVertically = false;
			pageSetup.Orientation = XlPageOrientation.xlLandscape;
			pageSetup.Draft = false;
			pageSetup.PaperSize = XlPaperSize.xlPaperLetter;
			pageSetup.FirstPageNumber = -4105;
			pageSetup.BlackAndWhite = false;
			pageSetup.Zoom = 100;
			pageSetup = null;
			checked
			{
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = mCurves.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CCurve cCurve = (CCurve)enumerator2.Current;
						if (cCurve.ExcelRangeStartRow != cCurve.ExcelRangeEndRow)
						{
							NewLateBinding.LateCall(chart2.SeriesCollection(cCurve.Id), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
							short id = cCurve.Id;
							if (id == 1)
							{
								object instance = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance, null, "ColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance = null;
								object selection = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection, null, "MarkerBackgroundColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection, null, "MarkerForegroundColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlMinusValues }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection = null;
							}
							else if (id == 2)
							{
								object instance2 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance2, null, "ColorIndex", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance2, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance2, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance2 = null;
								object selection2 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection2, null, "MarkerBackgroundColorIndex", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection2, null, "MarkerForegroundColorIndex", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection2, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlBoth }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection2, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection2, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection2, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection2 = null;
							}
							else if (id == 3)
							{
								object instance3 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance3, null, "ColorIndex", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance3, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance3, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance3 = null;
								object selection3 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection3, null, "MarkerBackgroundColorIndex", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection3, null, "MarkerForegroundColorIndex", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection3, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCircle }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection3, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection3, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection3, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection3 = null;
							}
							else if (id == 4)
							{
								object instance4 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance4, null, "ColorIndex", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance4, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance4, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance4 = null;
								object selection4 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection4, null, "MarkerBackgroundColorIndex", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection4, null, "MarkerForegroundColorIndex", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection4, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCorner }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection4, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection4, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection4, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection4 = null;
							}
							else if (id == 5)
							{
								object instance5 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance5, null, "ColorIndex", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance5, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance5, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance5 = null;
								object selection5 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection5, null, "MarkerBackgroundColorIndex", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlNone }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection5, null, "MarkerForegroundColorIndex", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection5, null, "MarkerStyle", new object[1] { XlErrorBarDirection.xlX }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection5, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection5, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection5, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection5 = null;
							}
							else if (id == 6)
							{
								object instance6 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance6, null, "ColorIndex", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance6, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance6, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance6 = null;
								object selection6 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection6, null, "MarkerBackgroundColorIndex", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlNone }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection6, null, "MarkerForegroundColorIndex", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection6, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlChecker }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection6, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection6, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection6, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection6 = null;
							}
							else if (id == 7)
							{
								object instance7 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance7, null, "ColorIndex", new object[1] { 12 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance7, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance7, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance7 = null;
								object selection7 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection7, null, "MarkerBackgroundColorIndex", new object[1] { 12 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection7, null, "MarkerForegroundColorIndex", new object[1] { 12 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection7, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlMinusValues }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection7, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection7, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection7, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection7 = null;
							}
							else if (id == 8)
							{
								object instance8 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance8, null, "ColorIndex", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance8, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance8, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance8 = null;
								object selection8 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection8, null, "MarkerBackgroundColorIndex", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection8, null, "MarkerForegroundColorIndex", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection8, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlBoth }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection8, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection8, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection8, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection8 = null;
							}
							else if (id == 9)
							{
								object instance9 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance9, null, "ColorIndex", new object[1] { 50 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance9, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance9, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance9 = null;
								object selection9 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection9, null, "MarkerBackgroundColorIndex", new object[1] { 50 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection9, null, "MarkerForegroundColorIndex", new object[1] { 50 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection9, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCircle }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection9, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection9, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection9, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection9 = null;
							}
							else if (id == 10)
							{
								object instance10 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance10, null, "ColorIndex", new object[1] { 53 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance10, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance10, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance10 = null;
								object selection10 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection10, null, "MarkerBackgroundColorIndex", new object[1] { 53 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection10, null, "MarkerForegroundColorIndex", new object[1] { 53 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection10, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCorner }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection10, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection10, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection10, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection10 = null;
							}
							else if (id == 11)
							{
								object instance11 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance11, null, "ColorIndex", new object[1] { 54 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance11, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance11, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance11 = null;
								object selection11 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection11, null, "MarkerBackgroundColorIndex", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlNone }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection11, null, "MarkerForegroundColorIndex", new object[1] { 54 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection11, null, "MarkerStyle", new object[1] { XlErrorBarDirection.xlX }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection11, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection11, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection11, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection11 = null;
							}
							else if (id == 12)
							{
								object instance12 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance12, null, "ColorIndex", new object[1] { 55 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance12, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance12, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance12 = null;
								object selection12 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection12, null, "MarkerBackgroundColorIndex", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlNone }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection12, null, "MarkerForegroundColorIndex", new object[1] { 55 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection12, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlChecker }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection12, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection12, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection12, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection12 = null;
							}
							else if (id >= 13)
							{
								object instance13 = NewLateBinding.LateGet(mExcel.Selection, null, "Border", new object[0], null, null, null);
								NewLateBinding.LateSetComplex(instance13, null, "ColorIndex", new object[1] { cCurve.Id - 10 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance13, null, "Weight", new object[1] { XlBorderWeight.xlThin }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance13, null, "LineStyle", new object[1] { XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								instance13 = null;
								object selection13 = mExcel.Selection;
								NewLateBinding.LateSetComplex(selection13, null, "MarkerBackgroundColorIndex", new object[1] { cCurve.Id - 10 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection13, null, "MarkerForegroundColorIndex", new object[1] { cCurve.Id - 10 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection13, null, "MarkerStyle", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlBoth }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection13, null, "Smooth", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection13, null, "MarkerSize", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(selection13, null, "Shadow", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								selection13 = null;
							}
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				NewLateBinding.LateCall(chart2.SeriesCollection(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(chart2.SeriesCollection(Missing.Value), null, "Count", new object[0], null, null, null))), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
				for (int j = Conversions.ToInteger(NewLateBinding.LateGet(chart2.SeriesCollection(Missing.Value), null, "Count", new object[0], null, null, null)); j >= 1; j += -1)
				{
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(mCurves[Conversions.ToString(j)], null, "ExcelRangeStartRow", new object[0], null, null, null), NewLateBinding.LateGet(mCurves[Conversions.ToString(j)], null, "ExcelRangeEndRow", new object[0], null, null, null), TextCompare: false), Operators.NotObject(NewLateBinding.LateGet(mCurves[Conversions.ToString(j)], null, "Shown", new object[0], null, null, null)))))
					{
						NewLateBinding.LateCall(chart2.SeriesCollection(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(mCurves[Conversions.ToString(j)], null, "Id", new object[0], null, null, null))), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
					}
				}
				bool displayAlerts = mExcel.DisplayAlerts;
				mExcel.DisplayAlerts = false;
				short num = (short)mExcel.ActiveWorkbook.Sheets.Count;
				for (int k = num; k >= 3; k += -1)
				{
					NewLateBinding.LateCall(mExcel.Sheets[k], null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
				}
				mExcel.DisplayAlerts = displayAlerts;
				chart2 = null;
			}
		}

		private void FillExcelSheet()
		{
			CFluidElement fluidElement = mTrayCase.fluidElement;
			mUiHelper = new ExcelUICultureChanger();
			mExcel = new ApplicationClass();
			double num = fluidElement.RhoL.US - fluidElement.RhoG.US;
			double num2 = Math.Pow(fluidElement.RhoG.US / num, 0.5);
			double num3 = Conversions.ToDouble(Interaction.IIf(mOrdinateIsFlowrate, num2, 1));
			double num4 = Conversions.ToDouble(Interaction.IIf(mOrdinateIsFlowrate, 1, num2));
			short num5 = 2;
			mExcel.Workbooks.Add(Missing.Value);
			NewLateBinding.LateSetComplex(mExcel.ActiveSheet, null, "Name", new object[1] { "Performance Data" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(mExcel.Cells[(short)1, 1], null, "Value", new object[1] { "GPM" }, null, null, OptimisticSet: false, RValueBase: true);
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mCurves.GetEnumerator();
					PointF pointF2 = default(PointF);
					while (enumerator.MoveNext())
					{
						CCurve cCurve = (CCurve)enumerator.Current;
						NewLateBinding.LateSetComplex(mExcel.Cells[(short)1, cCurve.Id + 1], null, "Value", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Operators.CompareString(cCurve.CurveParameter.ValueAsString, "0", TextCompare: false) == 0, string.Empty, cCurve.CurveParameter.ValueAsString), " "), cCurve.CurveDescription) }, null, null, OptimisticSet: false, RValueBase: true);
						cCurve.ExcelRangeStartRow = num5;
						if (cCurve.CurveType == CCurve.eCurveType.ctMatrix)
						{
							short num6 = 1;
							short num7 = 1;
							short num8 = 1;
							do
							{
								short id = cCurve.Id;
								if (id >= 1 && id <= 9)
								{
									PointF pointF = cCurve.Interpolate(num6, num7);
									if (!(pointF == pointF2))
									{
										if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
										{
											pointF.Y = (float)((double)pointF.Y / num3 * 0.0283168 * 3600.0);
											pointF.X = (float)((double)pointF.X * 0.00378534 * 60.0);
										}
										else
										{
											pointF.Y = (float)((double)pointF.Y / num3);
										}
										NewLateBinding.LateSetComplex(mExcel.Cells[num5, 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(pointF.X, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
										NewLateBinding.LateSetComplex(mExcel.Cells[num5, cCurve.Id + 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(pointF.Y, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
										num5 = (short)(num5 + 1);
									}
								}
								if (!cCurve.Transposed)
								{
									if (num6 < 19)
									{
										num6 = (short)(num6 + 1);
									}
									else
									{
										if (num7 >= 20)
										{
											break;
										}
										num7 = (short)(num7 + 1);
										num6 = 1;
									}
								}
								else if (num7 < 19)
								{
									num7 = (short)(num7 + 1);
								}
								else
								{
									if (num6 >= 20)
									{
										break;
									}
									num6 = (short)(num6 + 1);
									num7 = 1;
								}
								num8 = (short)unchecked(num8 + 1);
							}
							while (num8 <= 400);
						}
						else if (cCurve.CurveType == CCurve.eCurveType.ctLine)
						{
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.LineX1, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, cCurve.Id + 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.LineY1 * num4, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							num5 = (short)(num5 + 1);
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.LineX2, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, cCurve.Id + 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.LineY2 * num4, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							num5 = (short)(num5 + 1);
						}
						else
						{
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.PointX, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(mExcel.Cells[num5, cCurve.Id + 1], null, "Value", new object[1] { Conversions.ToDouble(Strings.Format(cCurve.PointY, "#0.0000")) }, null, null, OptimisticSet: false, RValueBase: true);
							num5 = (short)(num5 + 1);
						}
						cCurve.ExcelRangeEndRow = num5;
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

		private void ShowExcel()
		{
			mExcel.Visible = true;
			ClassExtensions.DisposeIfNotNothing(mUiHelper);
			mUiHelper = null;
			mExcel = null;
		}

		private void CalculateMatrices()
		{
			if (mSection.TrayGeometryData.IsShellCsDesign)
			{
				throw new ApplicationException("No performace diagram calculations for ShellTrays available.");
			}
			if (mSection.TrayGeometryData.IsBaffleTrayDesign)
			{
				throw new ApplicationException("No performace diagram calculations for Baffle Trays available.");
			}
			mdlSulcolGlobals.CalculateTrayCase(mTrayCase, mSection);
			CFluidElement fluidElement = mTrayCase.fluidElement;
			CTrayResultElement resultElement = mTrayCase.ResultElement;
			double num = fluidElement.RhoL.US - fluidElement.RhoG.US;
			double num2 = Math.Pow(fluidElement.RhoG.US / num, 0.5);
			double num3 = fluidElement.VolumetricFlowrateGas.US * num2;
			double uS = fluidElement.VolumetricFlowrateLiquid.US;
			double num4 = fluidElement.FlowL.US * 2.0 / resultElement.BiggerDCVelocityInPercent.US;
			double num5 = fluidElement.FlowL.US * 120.0 / resultElement.BiggerDCVelocityInPercent.US;
			double num6 = fluidElement.FlowG.US * 10.0 / resultElement.Flood.US;
			double num7 = fluidElement.FlowG.US * 110.0 / resultElement.Flood.US;
			double num8 = num3 * 10.0 / resultElement.Flood.US * (double)mTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			double num9 = num3 * 110.0 / resultElement.Flood.US * (double)mTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			double num10 = (num7 - num6) / 19.0;
			double num11 = (num5 - num4) / 19.0;
			short num12 = 1;
			short num13 = 1;
			fluidElement.FlowG.US = num6;
			fluidElement.FlowL.US = num4;
			double num14 = uS * (double)mTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			double num15 = num3 * (double)mTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			double uS2 = resultElement.WeirLoading.US;
			short num16 = 1;
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				CCurve cCurve;
				do
				{
					mdlSulcolGlobals.CalculateTrayCase(mTrayCase, mSection);
					fluidElement = mTrayCase.fluidElement;
					resultElement = mTrayCase.ResultElement;
					num = fluidElement.RhoL.US - fluidElement.RhoG.US;
					num2 = Math.Pow(fluidElement.RhoG.US / num, 0.5);
					num3 = fluidElement.VolumetricFlowrateGas.US * num2 * (double)mTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
					uS = fluidElement.VolumetricFlowrateLiquid.US * (double)mTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
					try
					{
						enumerator = mCurves.GetEnumerator();
						while (enumerator.MoveNext())
						{
							cCurve = (CCurve)enumerator.Current;
							switch (cCurve.Id)
							{
							case 1:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.DCFrothBackupInPercent.US);
								break;
							case 2:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.Flood.US);
								break;
							case 3:
								if (Operators.CompareString(mSection.TrayGeometryData.TrayType.RawValue, "SIEVE", TextCompare: false) == 0)
								{
									cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.Weeping.US);
								}
								else
								{
									cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.VSFProVSFMin.US);
								}
								break;
							case 4:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.DetailedResult.TrayPanels["A"].DryDrop.US);
								break;
							case 5:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.SmallerDCVelocityInPercent.US);
								break;
							case 6:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.SprayFactor.US);
								break;
							case 7:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.DCClearLiquidPercent.US);
								break;
							case 8:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.DryDrop.US);
								break;
							case 9:
								cCurve.SetMatrixValue(num13, num12, uS, num3, resultElement.PressureDrop.US);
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
					if (num12 < 20)
					{
						num12 = (short)(num12 + 1);
						fluidElement.FlowL.US = fluidElement.FlowL.US + num11;
					}
					else
					{
						num12 = 1;
						num13 = (short)(num13 + 1);
						fluidElement.FlowL.US = num4;
						fluidElement.FlowG.US = fluidElement.FlowG.US + num10;
					}
					num16 = (short)unchecked(num16 + 1);
				}
				while (num16 <= 400);
				cCurve = (CCurve)mCurves[Conversions.ToString(10)];
				double num17;
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
				{
					num17 = num14 * 0.00378534 * 60.0 * cCurve.CurveParameter.US / uS2;
					cCurve.SetLine(num17, num8 / num2 * 0.0283168 * 3600.0, num17, num9 / num2 * 0.0283168 * 3600.0);
				}
				else
				{
					num17 = num14 * cCurve.CurveParameter.US / uS2;
					cCurve.SetLine(num17, num8 / num2, num17, num9 / num2);
				}
				cCurve = (CCurve)mCurves[Conversions.ToString(11)];
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
				{
					num17 = num14 * 0.00378534 * 60.0 * cCurve.CurveParameter.US / uS2;
					cCurve.SetLine(num17, num8 / num2 * 0.0283168 * 3600.0, num17, num9 / num2 * 0.0283168 * 3600.0);
				}
				else
				{
					num17 = num14 * cCurve.CurveParameter.US / uS2;
					cCurve.SetLine(num17, num8 / num2, num17, num9 / num2);
				}
				cCurve = (CCurve)mCurves[Conversions.ToString(12)];
				num17 = ((mdlSulcolGlobals.UnitTypeModel.unitType != mdlSulcolGlobals.UnitType.SI) ? (cCurve.CurveParameter.US * resultElement.DetailedResult.DetailedElements[1].DCArea.US * 60.0 * 7.48067) : (cCurve.CurveParameter.US * resultElement.DetailedResult.DetailedElements[1].DCArea.US * 0.0283168 * 3600.0));
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
				{
					cCurve.SetLine(num17, num8 / num2 * 0.0283168 * 3600.0, num17, num9 / num2 * 0.0283168 * 3600.0);
				}
				else
				{
					cCurve.SetLine(num17, num8 / num2, num17, num9 / num2);
				}
				CalculateDesignPoints();
				fluidElement = null;
				resultElement = null;
			}
		}

		private void CalculateDesignPoints()
		{
			short num = 13;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mSection.trayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					CCurve cCurve = new CCurve();
					cCurve.Init(num, "Design Pt " + cTrayCase.fluidElement.Description.ValueAsString + " (" + cTrayCase.FlowMultiplierGas.ValueAsString + "/" + cTrayCase.FlowMultiplierLiquid.ValueAsString + ")", ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, string.Empty, string.Empty, "__", "__"), "#0.00", aTransposed: false, CCurve.eCurveType.ctPoint);
					num = checked((short)(num + 1));
					cCurve.Shown = true;
					mCurves.Add(cCurve, Conversions.ToString((int)cCurve.Id));
					if (mOrdinateIsFlowrate)
					{
						if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
						{
							cCurve.SetPoint(cTrayCase.fluidElement.VolumetricFlowrateLiquid.US * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0 * 0.00378534 * 60.0, cTrayCase.fluidElement.VolumetricFlowrateGas.US * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0 * 0.0283168 * 3600.0);
						}
						else
						{
							cCurve.SetPoint(cTrayCase.fluidElement.VolumetricFlowrateLiquid.US * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0, cTrayCase.fluidElement.VolumetricFlowrateGas.US * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0);
						}
					}
					else if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
					{
						cCurve.SetPoint(cTrayCase.fluidElement.VolumetricFlowrateLiquid.US * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0 * 0.00378534 * 60.0, cTrayCase.fluidElement.Vload.SI * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0);
					}
					else
					{
						cCurve.SetPoint(cTrayCase.fluidElement.VolumetricFlowrateLiquid.US * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0, cTrayCase.fluidElement.Vload.US * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0);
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
		}

		private void ClassInitialize()
		{
			mOrdinateIsFlowrate = true;
		}

		public CPerformanceDiagram()
		{
			disposedValue = false;
			ClassInitialize();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				mSection = null;
				mCurves = null;
				ClassExtensions.DisposeIfNotNothing(mUiHelper);
				mUiHelper = null;
				mExcel = null;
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
	}
}
