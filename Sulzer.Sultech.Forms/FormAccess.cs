using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;
using Sulzer.Sultech.Test;

namespace Sulzer.Sultech.Forms
{
	public class FormAccess
	{
		public static void CloseAllSubForms(bool aKeepSectionControlList = false)
		{
			List<string> list = new List<string>();
			foreach (string key in CFormsFactory.Instance.Forms.Keys)
			{
				if (Operators.CompareString(key, "FRMMAIN", TextCompare: false) != 0 && (!aKeepSectionControlList || Operators.CompareString(key, "FRMCOLCONFIGURATOR", TextCompare: false) != 0))
				{
					list.Add(key);
				}
			}
			foreach (string item in list)
			{
				CFormsFactory.Instance.Remove(item);
			}
		}

		public static frmInfoTag FormInfoTag()
		{
			return (frmInfoTag)CFormsFactory.Instance["frmInfoTag"];
		}

		public static frmColConfigurator FormColConfigurator()
		{
			return (frmColConfigurator)CFormsFactory.Instance["frmColConfigurator"];
		}

		public static frmMain FormMain()
		{
			return (frmMain)CFormsFactory.Instance["frmMain"];
		}

		public static frmPumparound FormPumparound()
		{
			return (frmPumparound)CFormsFactory.Instance["frmPumparound"];
		}

		public static frmOverviewPicture FormOverview()
		{
			return (frmOverviewPicture)CFormsFactory.Instance["frmOverviewPicture"];
		}

		public static frmPackingGeomDetails FormPackingGeomDetails()
		{
			return (frmPackingGeomDetails)CFormsFactory.Instance["frmPackingGeomDetails"];
		}

		public static frmTrayGeomDetails FormTrayGeomDetails()
		{
			return (frmTrayGeomDetails)CFormsFactory.Instance["frmTrayGeomDetails"];
		}

		public static frmDisclaimer FormDisclaimer()
		{
			return (frmDisclaimer)CFormsFactory.Instance["frmDisclaimer"];
		}

		public static frmTest FormTest()
		{
			return (frmTest)CFormsFactory.Instance["frmTest", "Sulzer.Sultech.Test"];
		}

		public static frmExportRTF FormExportRTF()
		{
			return (frmExportRTF)CFormsFactory.Instance["frmExportRTF"];
		}

		public static frmTrayStreamsOverview FormTrayStreamsOverview()
		{
			return (frmTrayStreamsOverview)CFormsFactory.Instance["frmTrayStreamsOverview"];
		}

		internal static frmPreferences FormPreferences()
		{
			return (frmPreferences)CFormsFactory.Instance["frmPreferences"];
		}

		internal static frmSketch FormSketch()
		{
			return (frmSketch)CFormsFactory.Instance["frmSketch"];
		}

		internal static frmCalculateVaporDensity FormCalculateVaporDensity()
		{
			return (frmCalculateVaporDensity)CFormsFactory.Instance["frmCalculateVaporDensity"];
		}

		internal static frmProjektInfo FormProjectInfo()
		{
			return (frmProjektInfo)CFormsFactory.Instance["frmProjektInfo"];
		}

		internal static frmCapacityDiagram FormCapacityDiagram()
		{
			return (frmCapacityDiagram)CFormsFactory.Instance["frmCapacityDiagram"];
		}

		internal static frmPerformance FormPerformance()
		{
			return (frmPerformance)CFormsFactory.Instance["frmPerformance"];
		}

		internal static frmCalculatedOutput FormCalculatedOutput()
		{
			return (frmCalculatedOutput)CFormsFactory.Instance["frmCalculatedOutput"];
		}

		internal static frmCalculateGasFraction FormCalculateGasFraction()
		{
			return (frmCalculateGasFraction)CFormsFactory.Instance["frmCalculateGasFraction"];
		}

		internal static frmSplash FormSplash()
		{
			return (frmSplash)CFormsFactory.Instance["frmSplash"];
		}

		internal static frmSwept FormSwept()
		{
			return (frmSwept)CFormsFactory.Instance["frmSwept"];
		}

		internal static frmSpoutAreaDesign FormSpoutAreaDesign()
		{
			return (frmSpoutAreaDesign)CFormsFactory.Instance["frmSpoutAreaDesign"];
		}

		public static frmTrayStreamDefinition FormTrayStreamDefinition()
		{
			return (frmTrayStreamDefinition)CFormsFactory.Instance["frmTrayStreamDefinition"];
		}

		public static bool InstanceExists(string aForm)
		{
			return CFormsFactory.Instance.Contains(aForm);
		}

		internal static frmCartridgeDetails FormCartridgeDetails()
		{
			return (frmCartridgeDetails)CFormsFactory.Instance["frmCartridgeDetails"];
		}
	}
}
