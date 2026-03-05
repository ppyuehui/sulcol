using System;
using System.Drawing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;
using Sulzer.Sultech.Upgradesupport;

namespace Sulzer.Sultech.Graph
{
	[StandardModule]
	public sealed class mdlSketch
	{
		public enum NozzleType
		{
			ntCollectorLiquidFeed,
			ntDistributorLiquidFeed,
			ntLiquidDrawoff,
			ntGasFeed,
			ntGasDrawoff,
			ntTraySpacingNozzle
		}

		public static double getRedistHeightMin(double diam)
		{
			if (diam < 0.8)
			{
				return 0.8;
			}
			if (diam >= 0.8 && diam <= 1.6)
			{
				return 1.5;
			}
			if (diam >= 1.6 && diam <= 3.0)
			{
				return 1.8;
			}
			if (diam >= 3.0 && diam <= 5.0)
			{
				return 2.0;
			}
			if (diam > 5.0)
			{
				return 2.5;
			}
			double result = default(double);
			return result;
		}

		internal static void pr_version_filename(CVB6GraphicsObject aCanvas)
		{
			float fontSize = aCanvas.FontSize;
			aCanvas.FontSize = 6f;
			if (Strings.Len(mdlSulcolGlobals.gProject.FileName) != 0)
			{
				aCanvas.PSet(80f, 291f, Color.White);
				aCanvas.Print(mdlSulcolGlobals.gProject.FileName + " ,  " + Conversions.ToString(DateAndTime.Today));
			}
			aCanvas.PSet(20f, 291f, Color.White);
			aCanvas.Print(mdlSulcolGlobals.VERSION_STRING);
			aCanvas.FontSize = fontSize;
		}

		public static short zuw_liqinltxt_liqinlindex(string liqinlet_txt)
		{
			switch (liqinlet_txt)
			{
			case "LV":
			case "LS":
			case "LR":
			case "NONE":
				return mdlSupport.GetArrayIndex(liqinlet_txt, mdlSulcolGlobals.liqfeed_type);
			default:
				return 2;
			}
		}

		public static string zuw_liqinlindex_liqinltxt(short aIndex)
		{
			return aIndex switch
			{
				1 => "LR", 
				2 => "LV", 
				3 => "LS", 
				_ => "LV", 
			};
		}

		public static bool IsDrawPossible(bool aShowMessage = true)
		{
			if (mdlSulcolGlobals.gProject.SectionController.sections.Count == 0)
			{
				if (aShowMessage)
				{
					Interaction.MsgBox("No section defined!!");
				}
			}
			else
			{
				CSection cSection = mdlInternalsCalc.CalculateAllInternals();
				if (cSection == null)
				{
					return true;
				}
				switch (cSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
				{
					CFormsFactory.Instance.Remove("frmPackingGeomDetails");
					frmPackingGeomDetails frmPackingGeomDetails = FormAccess.FormPackingGeomDetails();
					frmPackingGeomDetails.section = cSection;
					frmPackingGeomDetails.Show();
					frmPackingGeomDetails.BringToFront();
					frmPackingGeomDetails = null;
					break;
				}
				}
				Interaction.MsgBox("Calculation of internals in Section " + Conversions.ToString(cSection.SectionNumber) + " failed." + Environment.NewLine + "Drawing of sketch not possible.", MsgBoxStyle.Exclamation, "Draw Sketch");
			}
			bool result = default(bool);
			return result;
		}
	}
}
