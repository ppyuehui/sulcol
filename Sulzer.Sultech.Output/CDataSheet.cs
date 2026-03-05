using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CDataSheet : SheetBase
	{
		private CSection mSection;

		public CSection Section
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
				return "Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(mSection)) + ": " + mSection.GeometryData.GeometryName;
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
			if (aTotalPages == 1)
			{
				RenderFooter(aPageNr, aTotalPages, 0, 68);
			}
			else
			{
				RenderFooter(aPageNr, aTotalPages, 0, 66);
			}
		}

		private void PrintSectionRow(string aLabel1, string aUnit1, string aValue1, string aLabel2, string aUnit2, string aValue2, string aLabel3, string aUnit3, string aValue3)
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
			AppendToOutput("\t" + aValue1);
			AppendToOutput("\t" + aLabel2);
			if (Strings.Len(aUnit2) != 0)
			{
				AppendToOutput(" " + aUnit2);
			}
			if (Strings.Len(aLabel2) != 0)
			{
				AppendToOutput(": ");
			}
			AppendToOutput("\t" + aValue2);
			AppendToOutput("\t" + aLabel3);
			if (Strings.Len(aUnit3) != 0)
			{
				AppendToOutput(" " + aUnit3);
			}
			if (Strings.Len(aLabel3) != 0)
			{
				AppendToOutput(": ");
			}
			AppendToOutput("\t" + aValue3 + "\r\n");
		}

		private void PrintDowncomerRow(CIntegerValue aNumberOfPasses, string aLabel, string aUnit, string aCol1, string aCol2, string aCol3, string aLabel2 = "", string aUnit2 = "", string aValue2 = "")
		{
			Box.SelectionFont = mdlSupport.ChangeFontsize(Box.SelectionFont, 9f);
			Box.SelectionTabs = new int[6] { 7, 240, 313, 387, 433, 507 };
			switch (aNumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				AppendToOutput("\t" + aLabel + " " + aUnit + ": \t" + aCol1);
				break;
			case 2:
				AppendToOutput("\t" + aLabel + " " + aUnit + ": \t" + aCol1 + "\t" + aCol2);
				break;
			case 3:
				AppendToOutput("\t" + aLabel + " " + aUnit + ": \t" + aCol1 + "\t" + aCol3);
				break;
			case 4:
				AppendToOutput("\t" + aLabel + " " + aUnit + ": \t" + aCol1 + "\t" + aCol2 + "\t" + aCol3);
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
			if (Operators.CompareString(aValue2, string.Empty, TextCompare: false) != 0)
			{
				AppendToOutput("\t" + aValue2);
			}
			AppendCarriageReturnLinefeed();
		}

		public override void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			base.DoRender(aRichTextBox, aLogo, aLineWidth, aPageNr, aTotalPages);
			RenderDataSheet(mSection, aPageNr, aTotalPages);
		}
	}
}
