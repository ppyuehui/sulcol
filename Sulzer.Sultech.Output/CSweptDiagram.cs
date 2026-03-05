using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CSweptDiagram : SheetBase
	{
		private CSection mSection;

		private Image mPicture;

		public CSection Section
		{
			set
			{
				mSection = value;
			}
		}

		public Image Picture
		{
			set
			{
				mPicture = value;
			}
		}

		public override string Name
		{
			get
			{
				return "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection)) + ": " + mSection.sectionName;
			}
			set
			{
				base.Name = value;
			}
		}

		private void RenderSweptDiagramSheet(CSection aSection, RichTextBox aRichTextBox)
		{
			Printer printer = new Printer();
			Box = aRichTextBox;
			Clear(aRichTextBox);
			RenderHeader();
			RenderTitle(aSection);
			RenderDiagram(aSection);
			if (printer.PaperSize == 9)
			{
				RenderFooter(1, 1, -20, -2);
			}
			else
			{
				RenderFooter(1, 1, -20, 1);
			}
		}

		private void RenderDiagram(CSection aSection)
		{
			CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
			Font font = new Font("Arial", 10f, FontStyle.Bold);
			Brush brush = new SolidBrush(Color.Black);
			Image image = (Image)mPicture.Clone();
			Graphics graphics = Graphics.FromImage(image);
			float num = (float)((double)image.Width / 15.5);
			float num2 = (float)((double)image.Height / 7.8);
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			AppendToOutput("Swept Diagram\r\n\r\n\r\n");
			graphics.DrawString("B: " + cTrayGeometry.SweptBackB.ValueAsString + " " + cTrayGeometry.SweptBackB.Label, font, brush, (float)((double)num * 10.9), (float)((double)num2 * 2.5));
			graphics.DrawString(Conversions.ToString(cTrayGeometry.Diameter.get_UnifiedValue(aForceThrough: false) / 2.0 - cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.get_UnifiedValue(aForceThrough: false)) + " " + cTrayGeometry.Diameter.Label, font, brush, (float)((double)num * 6.2), (float)((double)num2 * 3.2));
			graphics.DrawString("S: " + cTrayGeometry.SweptBackS.ValueAsString + " " + cTrayGeometry.SweptBackS.Label, font, brush, num * 13f, (float)((double)num2 * 4.2));
			graphics.DrawString("Downcomer Top Width: " + cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.ValueAsString + " " + cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.Label, font, brush, (float)((double)num * 2.5), num2 * 6f);
			graphics.DrawString("A: " + cTrayGeometry.SweptBackA.ValueAsString + " " + cTrayGeometry.SweptBackA.Label, font, brush, (float)((double)num * 9.3), (float)((double)num2 * 6.5));
			InsertPictureInRichTextBox(Box, image);
			AppendCarriageReturnLinefeed();
			graphics.Dispose();
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderSweptDiagramSheet(mSection, aRichTextBox);
		}
	}
}
