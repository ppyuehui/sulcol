using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheetTrayEngSketches : SheetBase
	{
		private const short SWEPT_BACK_IMAGE_HEIGHT_IN_ROW_NUMBERS = 10;

		private const short MODARC_IMAGE_HEIGHT_IN_ROW_NUMBERS = 10;

		private const short PUSH_VALVES_IMAGE_HEIGHT_IN_ROW_NUMBERS = 14;

		private const string TABLE_FONT = "Arial";

		private CSection mSection;

		private bool mHasSweptBack;

		private bool mHasModarc;

		private bool mHasPushValves;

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
				return "Engineering Sketches Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection));
			}
			set
			{
				base.Name = value;
			}
		}

		private CDataTableInBitmap InitializeZBarDataTable(CSection aSection)
		{
			CDataTableInBitmap cDataTableInBitmap = new CDataTableInBitmap();
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			bool expression = (((trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) > 1) & (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) != 3)) ? true : false);
			bool expression2 = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) > 2;
			CDataTableInBitmapValueRow cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Existing DC Dimensions";
			cDataTableInBitmapValueRow.Values.Add("Side");
			cDataTableInBitmapValueRow.Values.Add("Center");
			cDataTableInBitmapValueRow.Values.Add("Off-Center");
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Top Width " + trayGeometryData.zBar.OldDCBtmWidthSide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.OldDCTopWidthSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCTopWidthCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCTopWidthOffCenter, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Bottom Width " + trayGeometryData.zBar.OldDCBtmWidthSide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.OldDCBtmWidthSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCBtmWidthCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCBtmWidthOffCenter, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Outlet Weir Height " + trayGeometryData.zBar.OldDCOutletWeirHeightSide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.OldDCOutletWeirHeightSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCOutletWeirHeightCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCOutletWeirHeightOffCenter, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Clearance Height " + trayGeometryData.zBar.OldDCClearanceSide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.OldDCClearanceSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCClearanceCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCClearanceOffCenter, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Distance C/L to tower wall " + trayGeometryData.zBar.OldDCCenterLineToWall.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(string.Empty);
			cDataTableInBitmapValueRow.Values.Add(string.Empty);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCCenterLineToWall, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = string.Empty;
			cDataTableInBitmapValueRow.Values.Add(string.Empty);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "Z-Bar";
			cDataTableInBitmapValueRow.Values.Add("Side");
			cDataTableInBitmapValueRow.Values.Add("Center");
			cDataTableInBitmapValueRow.Values.Add("Inboard");
			cDataTableInBitmapValueRow.Values.Add("Outboard");
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "BoltBarWidth " + trayGeometryData.zBar.BoltBarLengthSide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.BoltBarLengthSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.BoltBarLengthCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.BoltBarLengthOffCenterIn, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.BoltBarLengthOffCenterOut, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "A " + trayGeometryData.zBar.ASide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.ASide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.ACenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.AOffCenterIn, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.AOffCenterOut, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "B " + trayGeometryData.zBar.ASide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.BSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.BCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.BOffCenterIn, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.BOffCenterOut, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(160f, 57f);
			cDataTableInBitmapValueRow.Description = "C " + trayGeometryData.zBar.ASide.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.zBar.CSide);
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.CCenter, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.COffCenterIn, "--")));
			cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.COffCenterOut, "--")));
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			trayGeometryData = null;
			cDataTableInBitmapValueRow = null;
			return cDataTableInBitmap;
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
				RenderModarc(aSection);
				RenderSweptBack(aSection);
				RenderZBar(aSection);
				RenderPushValves(aSection);
				RenderDCSpoutDesign(aSection);
				break;
			}
			short num = default(short);
			if (mHasPushValves)
			{
				num = 14;
			}
			checked
			{
				if (mHasSweptBack)
				{
					num = (short)unchecked(num + 10);
				}
				if (mHasModarc)
				{
					num = (short)unchecked(num + 10);
				}
				if (aTotalPages == 1)
				{
					RenderFooter(aPageNr, aTotalPages, 0, (short)(72 - num));
				}
				else
				{
					RenderFooter(aPageNr, aTotalPages, 0, (short)(70 - num));
				}
			}
		}

		private void RenderModarc(CSection aSection)
		{
			Bitmap bitmap = new Bitmap(667, 147);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			CDataTableInBitmap cDataTableInBitmap;
			if (Operators.CompareString(aSection.TrayGeometryData.DowncomerType.RawValue, "MODARC", TextCompare: false) == 0)
			{
				mHasModarc = true;
				PrintTextBold("Modarc", 9);
				graphics.Clear(Color.White);
				cDataTableInBitmap = InitializeModarcDataTable(aSection);
				cDataTableInBitmap.StartXPosition = 219.0;
				double aFontsize = graphics.MeasureString("[gyM°", Box.SelectionFont).Height;
				cDataTableInBitmap.SetYPosition(aFontsize, bitmap);
				mdlDraw.DrawModarc(graphics, 0.0, 0.0, 145.0, 145.0);
				cDataTableInBitmap.AddValuesToBitmap(graphics);
				AppendCarriageReturnLinefeed();
				InsertPictureInRichTextBox(Box, bitmap);
				AppendCarriageReturnLinefeed();
				AppendDividerLine();
			}
			cDataTableInBitmap = null;
			graphics.Clear(Color.White);
			graphics.Dispose();
		}

		private void RenderSweptBack(CSection aSection)
		{
			Bitmap bitmap = new Bitmap(667, 147);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			CDataTableInBitmap cDataTableInBitmap;
			if (Operators.CompareString(aSection.TrayGeometryData.WeirType.RawValue, "Swept Back", TextCompare: false) == 0)
			{
				mHasSweptBack = true;
				PrintTextBold("Swept Back Weir", 9);
				graphics.Clear(Color.White);
				cDataTableInBitmap = InitializeSweptBackWeirDataTable(aSection);
				cDataTableInBitmap.StartXPosition = 219.0;
				double aFontsize = graphics.MeasureString("[gyM°", Box.SelectionFont).Height;
				cDataTableInBitmap.SetYPosition(aFontsize, bitmap);
				mdlDraw.DrawSweptBack(graphics, 0.0, 0.0, 145.0, 145.0);
				cDataTableInBitmap.AddValuesToBitmap(graphics);
				AppendCarriageReturnLinefeed();
				InsertPictureInRichTextBox(Box, bitmap);
				AppendCarriageReturnLinefeed();
				AppendDividerLine();
			}
			cDataTableInBitmap = null;
			graphics.Clear(Color.White);
			graphics.Dispose();
		}

		private void RenderZBar(CSection aSection)
		{
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			if (trayGeometryData.zBar.ZBarSet.RawValue)
			{
				bool expression = (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 2) | (trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 4);
				bool expression2 = trayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) > 2;
				PrintTextBold("Z-Bar", 9);
				PrintDCTableLine("Existing DC Dimensions", "Side", "Center", "Off-Center");
				PrintDCTableLine("Top Width " + trayGeometryData.zBar.OldDCTopWidthSide.Label + ":", trayGeometryData.zBar.OldDCTopWidthSide, RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCTopWidthCenter, "--")), RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCTopWidthOffCenter, "--")));
				PrintDCTableLine("Bottom Width " + trayGeometryData.zBar.OldDCBtmWidthSide.Label + ":", trayGeometryData.zBar.OldDCBtmWidthSide, RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCBtmWidthCenter, "--")), RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCBtmWidthOffCenter, "--")));
				PrintDCTableLine("Outlet Weir Height " + trayGeometryData.zBar.OldDCOutletWeirHeightSide.Label + ":", trayGeometryData.zBar.OldDCOutletWeirHeightSide, RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCOutletWeirHeightCenter, "--")), RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCOutletWeirHeightOffCenter, "--")));
				PrintDCTableLine("Clearance Height " + trayGeometryData.zBar.OldDCClearanceSide.Label + ":", trayGeometryData.zBar.OldDCClearanceSide, RuntimeHelpers.GetObjectValue(Interaction.IIf(expression, trayGeometryData.zBar.OldDCClearanceCenter, "--")), RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCClearanceOffCenter, "--")));
				PrintDCTableLine("Distance C/L to tower wall " + trayGeometryData.zBar.OldDCCenterLineToWall.Label + ":", string.Empty, string.Empty, RuntimeHelpers.GetObjectValue(Interaction.IIf(expression2, trayGeometryData.zBar.OldDCCenterLineToWall, "--")));
				AppendDividerLine();
			}
			trayGeometryData = null;
		}

		private void RenderPushValves(CSection aSection)
		{
			Bitmap bitmap = new Bitmap(667, 190);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			CDataTableInBitmap cDataTableInBitmap;
			if (Operators.CompareString(aSection.TrayGeometryData.FlowEnhancers.PushValveType.ValueAsString, "NONE", TextCompare: false) != 0)
			{
				mHasPushValves = true;
				PrintTextBold("Push Valves", 9);
				graphics.Clear(Color.White);
				cDataTableInBitmap = InitializePushValvesDataTable(aSection);
				cDataTableInBitmap.StartXPosition = 219.0;
				double aFontsize = graphics.MeasureString("[gyM°", Box.SelectionFont).Height;
				cDataTableInBitmap.SetYPosition(aFontsize, bitmap);
				mdlDraw.DrawPushValvesNew(graphics, 90.0, 1.0, 1.0);
				cDataTableInBitmap.AddValuesToBitmap(graphics);
				AppendCarriageReturnLinefeed();
				InsertPictureInRichTextBox(Box, bitmap);
				AppendCarriageReturnLinefeed();
				AppendDividerLine();
			}
			graphics.Clear(Color.White);
			graphics.Dispose();
			cDataTableInBitmap = null;
		}

		private void RenderDCSpoutDesign(CSection aSection)
		{
			if (Operators.CompareString(aSection.TrayGeometryData.DowncomerType.ValueAsString, "TRUNCATED", TextCompare: false) == 0)
			{
				short num = aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
				bool expression = num == 1 || num == 3;
				bool expression2 = num == 1 || num == 2;
				CTrayCase spoutTrayCase = aSection.SpoutTrayCase;
				PrintTextBold("Side DC spout design", 9);
				Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
				CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
				PrintDCTableLine("Design Load Case", spoutTrayCase.fluidElement.Description.ValueAsString, string.Empty, string.Empty);
				PrintDCTableLine("Process Requirements:", trayGeometryData.ProcessRequirements, string.Empty, string.Empty);
				trayGeometryData = null;
				AppendCarriageReturnLinefeed();
				CSection cSection = aSection;
				string rawValue = cSection.TrayGeometryData.SideDowncomerSpoutDesign.RawValue;
				string aValue = Conversions.ToString(Interaction.IIf(expression, "--", cSection.TrayGeometryData.CenterDowncomerSpoutDesign.RawValue));
				string aValue2 = Conversions.ToString(Interaction.IIf(expression2, "--", cSection.TrayGeometryData.OffCenterDowncomerSpoutDesign.RawValue));
				string valueAsString = cSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).LiquidFlow.ValueAsString;
				string aValue3 = Conversions.ToString(Interaction.IIf(expression, "--", cSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).LiquidFlow.ValueAsString));
				string aValue4 = Conversions.ToString(Interaction.IIf(expression2, "--", cSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).LiquidFlow.ValueAsString));
				string valueAsString2 = spoutTrayCase.ResultElement.SideDCExitFrothDensity.ValueAsString;
				string aValue5 = Conversions.ToString(Interaction.IIf(expression, "--", spoutTrayCase.ResultElement.CenterDCExitFrothDensity.ValueAsString));
				string aValue6 = Conversions.ToString(Interaction.IIf(expression2, "--", spoutTrayCase.ResultElement.OffCenterDCExitFrothDensity.ValueAsString));
				cSection = null;
				CValue cValue = ValueFactory.CreateVolumetricFlowrateLiquidValue();
				PrintDCTableLine(string.Empty, "Side DC", "Center DC", "Offcenter DC");
				PrintDCTableLine("Spout Design", rawValue, aValue, aValue2);
				PrintDCTableLine("DC Flow " + cValue.Label + ":", valueAsString, aValue3, aValue4);
				PrintDCTableLine("DC Exit Froth Density:", valueAsString2, aValue5, aValue6);
				CTrayGeometry trayGeometryData2 = aSection.TrayGeometryData;
				if (trayGeometryData2.FlowEnhancers.BaffleBarSet.RawValue)
				{
					PrintDCTableLine("Baffle Bar", string.Empty, string.Empty, string.Empty);
				}
				trayGeometryData2 = null;
			}
		}

		private void PrintDCTableLine(string aLabel1, object aValue1, object aValue2, object aValue3)
		{
			Box.SelectionTabs = new int[4] { 14, 217, 283, 350 };
			PrintValue(aLabel1, Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue1), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue2), Box);
			PrintValue(RuntimeHelpers.GetObjectValue(aValue3), Box);
			AppendCarriageReturnLinefeed();
		}

		private void PrintTextBold(string aValue, short aFontSize = 10)
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, aFontSize);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendTitleLine(aValue);
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
		}

		private CDataTableInBitmap InitializePushValvesDataTable(CSection aSection)
		{
			CDataTableInBitmap cDataTableInBitmap = new CDataTableInBitmap();
			short num = aSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			CFlowEnhancers flowEnhancers = aSection.TrayGeometryData.FlowEnhancers;
			CDataTableInBitmapValueRow cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(0f, 67f);
			cDataTableInBitmapValueRow.Values.Add("Type:");
			cDataTableInBitmapValueRow.Values.Add(flowEnhancers.PushValveType.ValueAsString);
			cDataTableInBitmapValueRow.Values.Add("Lift " + flowEnhancers.PushValveLift.Label + ":");
			cDataTableInBitmapValueRow.Values.Add(flowEnhancers.PushValveLift);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmap.AddEmptyRow();
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(100f, 0f);
			cDataTableInBitmapValueRow.Description = "Count";
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(100f, 53f);
			cDataTableInBitmapValueRow.Description = "Panel";
			cDataTableInBitmapValueRow.Values.Add("A");
			cDataTableInBitmapValueRow.Values.Add("B");
			cDataTableInBitmapValueRow.Values.Add("C");
			cDataTableInBitmapValueRow.Values.Add("D");
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			short num2 = 1;
			do
			{
				cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(100f, 53f, "Arial", aDescriptionInBold: false);
				cDataTableInBitmapValueRow.Description = "Zone " + num2.ToString().Trim() + ":";
				if (flowEnhancers.get_ZoneActive((int)num2).RawValue)
				{
					cDataTableInBitmapValueRow.Values.Add(flowEnhancers.get_PushValvesPanelA((int)num2));
					cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 1, flowEnhancers.get_PushValvesPanelB((int)num2), "--")));
					cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 2, flowEnhancers.get_PushValvesPanelC((int)num2), "--")));
					cDataTableInBitmapValueRow.Values.Add(RuntimeHelpers.GetObjectValue(Interaction.IIf(num > 3, flowEnhancers.get_PushValvesPanelD((int)num2), "--")));
				}
				else
				{
					cDataTableInBitmapValueRow.Values.Add("--");
					cDataTableInBitmapValueRow.Values.Add("--");
					cDataTableInBitmapValueRow.Values.Add("--");
					cDataTableInBitmapValueRow.Values.Add("--");
				}
				cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
				checked
				{
					num2 = (short)unchecked(num2 + 1);
				}
			}
			while (num2 <= 6);
			flowEnhancers = null;
			cDataTableInBitmapValueRow = null;
			return cDataTableInBitmap;
		}

		private CDataTableInBitmap InitializeModarcDataTable(CSection aSection)
		{
			float aDescriptionColumnWidth = 50f;
			float aValueColumnWidth = 63f;
			CDataTableInBitmap cDataTableInBitmap = new CDataTableInBitmap();
			CModarcData modarcData = aSection.TrayGeometryData.ModarcData;
			CDataTableInBitmapValueRow cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(aDescriptionColumnWidth, aValueColumnWidth);
			cDataTableInBitmapValueRow.Description = " ";
			cDataTableInBitmapValueRow.Values.Add("Min width");
			cDataTableInBitmapValueRow.Values.Add("Max width");
			cDataTableInBitmapValueRow.Values.Add("L1");
			cDataTableInBitmapValueRow.Values.Add("L2");
			cDataTableInBitmapValueRow.Values.Add("L3");
			cDataTableInBitmapValueRow.Values.Add("Min dist.");
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(aDescriptionColumnWidth, aValueColumnWidth);
			cDataTableInBitmapValueRow.Description = " ";
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinWidthTop.Label);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MaxWidthTop.Label);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L1Top.Label);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L2Top.Label);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L3Top.Label);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinDistanceTop.Label);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(aDescriptionColumnWidth, aValueColumnWidth);
			cDataTableInBitmapValueRow.Description = "Top";
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinWidthTop);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MaxWidthTop);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L1Top);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L2Top);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L3Top);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinDistanceTop);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(aDescriptionColumnWidth, aValueColumnWidth);
			cDataTableInBitmapValueRow.Description = "Bottom";
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinWidthBottom);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MaxWidthBottom);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L1Bottom);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L2Bottom);
			cDataTableInBitmapValueRow.Values.Add(modarcData.L3Bottom);
			cDataTableInBitmapValueRow.Values.Add(modarcData.MinDistanceBottom);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			modarcData = null;
			cDataTableInBitmapValueRow = null;
			return cDataTableInBitmap;
		}

		private CDataTableInBitmap InitializeSweptBackWeirDataTable(CSection aSection)
		{
			CDataTableInBitmap cDataTableInBitmap = new CDataTableInBitmap();
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			CDataTableInBitmapValueRow cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(0f, 67f);
			cDataTableInBitmapValueRow.Values.Add("A " + trayGeometryData.SweptBackA.Label + ":");
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.SweptBackA);
			cDataTableInBitmapValueRow.Values.Add("B " + trayGeometryData.SweptBackB.Label + ":");
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.SweptBackB);
			cDataTableInBitmapValueRow.Values.Add("S " + trayGeometryData.SweptBackS.Label + ":");
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.SweptBackS);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			cDataTableInBitmap.AddEmptyRow();
			cDataTableInBitmapValueRow = new CDataTableInBitmapValueRow(200f, 67f);
			cDataTableInBitmapValueRow.Description = "Downcomer Top Width " + trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.Label + ":";
			cDataTableInBitmapValueRow.Values.Add(trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth);
			cDataTableInBitmap.DataTableInBitmapValueRows.Add(cDataTableInBitmapValueRow);
			trayGeometryData = null;
			cDataTableInBitmapValueRow = null;
			return cDataTableInBitmap;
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
			Box.SelectionTabs = new int[2] { 100, 500 };
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			AppendToOutput("FINAL ENGINEERING SPECIFICATION SHEET -- Page 2 of 2\t\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: true);
			string text = string.Empty;
			if (!string.IsNullOrEmpty(aSection.sectionRemark.RawValue))
			{
				text = text + " - " + aSection.sectionRemark.RawValue;
			}
			if (text.Length > 65)
			{
				text = text.Substring(0, 62) + "...";
			}
			AppendToOutput("TRAY DESIGN Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " " + text + "\r\n");
			Box.SelectionFont = mdlSupport.ChangeFontstyleBold(Box.SelectionFont, aSetBold: false);
			AppendThickLine();
			AppendCarriageReturnLinefeed();
		}

		private void ClassInitialize()
		{
			mHasPushValves = false;
			mHasSweptBack = false;
			mHasModarc = false;
		}

		public CDataSheetTrayEngSketches()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mSection = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
