using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CCapacityDiagramSheet : SheetBase
	{
		private const int WM_PASTE = 770;

		private CSection mSection;

		private Image mPicture;

		public CSection section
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

		private void RenderCapacityDiagramSheet(CSection aSection, RichTextBox aRichTextBox)
		{
			Printer printer = new Printer();
			Box = aRichTextBox;
			Clear(aRichTextBox);
			RenderHeader();
			RenderTitle(aSection);
			RenderDiagram();
			if (printer.PaperSize == 9)
			{
				RenderFooter(1, 1, -32, -5);
			}
			else
			{
				RenderFooter(1, 1, -32, -1);
			}
		}

		private void RenderDiagram()
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 10f);
			AppendToOutput("Capacity Diagram\r\n\r\n\r\n");
			InsertPictureInRichTextBox(Box, mPicture);
			AppendCarriageReturnLinefeed();
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderCapacityDiagramSheet(mSection, aRichTextBox);
		}
	}
}
