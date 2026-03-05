using System;
using System.Drawing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My.Resources;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class BaffleTray : IDisposable, ISerializable
	{
		private bool disposedValue;

		private CStringValue mInstallDirection;

		private CValue mHoleDiameter;

		private CIntegerValue mNumberOfHoles;

		private CValue mWeirHeight;

		private CValue mBaffleWidthA;

		private CValue mBaffleWidthB;

		private CValue mBaffleWidthC;

		private CValue mBaffleWidthD;

		private CValue mBaffleWidthE;

		private CValue mBaffleOffsetF;

		private CValue mBaffleOffsetG;

		private CValue mBaffleOffsetH;

		private CValue mOpenAreaEven;

		private CValue mOpenAreaOdd;

		private CValue mOpenArea;

		private CValue mOverlapArea;

		private CValue mHolePercent;

		private CValue mHoleDensity;

		private CValue mCurtainAreaEven;

		private CValue mCurtainAreaOdd;

		private CValue mCurtainArea;

		private readonly CTrayGeometry mParentGeometry;

		public CStringValue InstallDirection => mInstallDirection;

		public CValue HoleDiameter => mHoleDiameter;

		public CIntegerValue NumberOfHoles => mNumberOfHoles;

		public CValue WeirHeight => mWeirHeight;

		public CValue BaffleWidthA => mBaffleWidthA;

		public CValue BaffleWidthB => mBaffleWidthB;

		public CValue BaffleWidthC => mBaffleWidthC;

		public CValue BaffleWidthD => mBaffleWidthD;

		public CValue BaffleWidthE => mBaffleWidthE;

		public CValue BaffleOffsetF => mBaffleOffsetF;

		public CValue BaffleOffsetG => mBaffleOffsetG;

		public CValue BaffleOffsetH => mBaffleOffsetH;

		public CValue OpenAreaEven => mOpenAreaEven;

		public CValue OpenAreaOdd => mOpenAreaOdd;

		public CValue OpenArea => mOpenArea;

		public CValue OverlapArea => mOverlapArea;

		public CValue HolePercent => mHolePercent;

		public CValue HoleDensity => mHoleDensity;

		public CValue CurtainAreaEven => mCurtainAreaEven;

		public CValue CurtainAreaOdd => mCurtainAreaOdd;

		public CValue CurtainArea => mCurtainArea;

		public Image OverviewPicture => mParentGeometry.TrayType.RawValue switch
		{
			"DiDo Tray" => Resources.DiskAndDonut, 
			"Showerdeck" => Resources.Showerdeck, 
			"Baffle Tray" => mParentGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) switch
			{
				1 => Resources.SideToSide, 
				2 => Resources.Baffle2Pass, 
				4 => Resources.Baffle4Pass, 
				6 => Resources.Baffle6Pass, 
				8 => Resources.Baffle8Pass, 
				_ => Resources.Unsupported, 
			}, 
			"Dualflow" => Resources.Dualflow, 
			_ => Resources.Unsupported, 
		};

		public string Name => mParentGeometry.TrayType.RawValue switch
		{
			"DiDo Tray" => "DiDo tray", 
			"Showerdeck" => "Showerdeck", 
			"Baffle Tray" => mParentGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) switch
			{
				1 => "Side to Side", 
				2 => "2 pass baffle tray", 
				4 => "4 pass baffle tray", 
				6 => "6 pass baffle tray", 
				8 => "8 pass baffle tray", 
				_ => "Unsupported baffle tray type", 
			}, 
			"Dualflow" => "Dualflow tray", 
			_ => "Unsupported baffle tray type", 
		};

		public BaffleTray(CTrayGeometry aGeometry)
		{
			disposedValue = false;
			mParentGeometry = aGeometry;
			mInstallDirection = new CStringValue();
			mInstallDirection.RawValue = "down";
			mHoleDiameter = ValueFactory.CreateLengthValue(0.5, 0.0, 100000000.0, "#0.0", "#0.0", "Hole diameter__", "Hole diameter__");
			mNumberOfHoles = new CIntegerValue();
			mNumberOfHoles.set_RawValue(aForceThrough: false, (short)10);
			mWeirHeight = ValueFactory.CreateLengthValue(2.0, 0.0, 100000000.0, "#0.0", "#0.0", "Weir height__", "Weir height__");
			mBaffleWidthA = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle width A__", "Baffle width A__");
			mBaffleWidthB = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle width B__", "Baffle width B__");
			mBaffleWidthC = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle width C__", "Baffle width C__");
			mBaffleWidthD = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle width D__", "Baffle width D__");
			mBaffleWidthE = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle width E__", "Baffle width E__");
			mBaffleOffsetF = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle offset F__", "Baffle offset F__");
			mBaffleOffsetG = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle offset G__", "Baffle offset G__");
			mBaffleOffsetH = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Baffle offset H__", "Baffle offset H__");
			mOpenAreaEven = ValueFactory.CreatePercentValue(0.0, 0.0, 100000.0, "fixed", "fixed", "Open area even__", "Open area even__");
			mOpenAreaOdd = ValueFactory.CreatePercentValue(0.0, 0.0, 100000.0, "fixed", "fixed", "Open area odd__", "Open area odd__");
			mOpenArea = ValueFactory.CreatePercentValue(0.0, 0.0, 100000.0, "fixed", "fixed", "Open area__", "Open area__");
			mOverlapArea = ValueFactory.CreateAreaValue(0.0, 0.0, 100000.0, "#0.00", "#0.00", "Overlap area__", "Overlap area__");
			mHolePercent = ValueFactory.CreatePercentValue(0.0, 0.0, 100.0, "fixed", "fixed", "Hole percent__", "Hole percent__");
			mHoleDensity = ValueFactory.CreateNumberPerAreaValue(0.0, 0.0, 100.0, "#0.0", "#0.0", "Hole density__", "Hole density__");
			mCurtainAreaEven = ValueFactory.CreateAreaValue(0.0, 0.0, 100000.0, "#0.00", "#0.00", "Curtain area even__", "Curtain area even__");
			mCurtainAreaOdd = ValueFactory.CreateAreaValue(0.0, 0.0, 100000.0, "#0.00", "#0.00", "Curtain area odd__", "Curtain area odd__");
			mCurtainArea = ValueFactory.CreateAreaValue(0.0, 0.0, 100000.0, "#0.00", "#0.00", "Curtain area__", "Curtain area__");
		}

		public void SetDefaults(string aType, double aOverlapInMm, bool aKeepPassnumber)
		{
			double sI = mParentGeometry.Diameter.SI;
			double num = mdlMath.CircleArea(sI / 2.0);
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				WeirHeight.SI = 50.0;
			}
			else
			{
				WeirHeight.US = 2.0;
			}
			mParentGeometry.TraySpacing.SI = 610.0;
			checked
			{
				switch (aType)
				{
				case "DiDo Tray":
					BaffleWidthA.SI = sI * 1060.0 / 1500.0;
					BaffleWidthB.SI = sI * 220.0 / 1500.0;
					break;
				case "Dualflow":
				{
					HoleDiameter.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, 20.0, 0.8125)));
					double num3 = mdlMath.CircleArea(HoleDiameter.SI / 2.0);
					NumberOfHoles.set_RawValue(aForceThrough: false, (short)Math.Round(Math.Floor(0.2 * num / num3)));
					break;
				}
				case "Showerdeck":
					BaffleWidthA.SI = mParentGeometry.Diameter.SI / 2.0 + aOverlapInMm;
					HoleDiameter.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(Interaction.IIf(mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI, 20, 0.8125)));
					NumberOfHoles.set_RawValue(aForceThrough: false, (short)10);
					break;
				case "Baffle Tray":
				{
					short num2 = mParentGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
					if (!aKeepPassnumber)
					{
						num2 = (short)Math.Round(Math.Max(1.0, Math.Min(8.0, 2.0 * Math.Floor(0.325 * num / (mParentGeometry.TraySpacing.SI * sI)))));
						mParentGeometry.NumberOfPasses.set_RawValue(aForceThrough: false, num2);
					}
					switch (num2)
					{
					case 1:
						BaffleWidthA.SI = mParentGeometry.Diameter.SI / 2.0;
						break;
					case 2:
						BaffleWidthA.SI = sI * 2384.0 / 8000.0 + aOverlapInMm / 2.0;
						BaffleWidthB.SI = sI * 3232.0 / 8000.0 + aOverlapInMm;
						break;
					case 4:
						BaffleWidthA.SI = sI * 1461.0 / 8000.0 + aOverlapInMm / 2.0;
						BaffleWidthB.SI = sI * 1582.0 / 8000.0 + aOverlapInMm;
						BaffleWidthC.SI = sI * 1748.0 / 8000.0 + aOverlapInMm;
						BaffleOffsetF.SI = sI * 2335.0 / 8000.0;
						break;
					case 6:
						BaffleWidthA.SI = sI * 1103.4 / 8000.0 + aOverlapInMm / 2.0;
						BaffleWidthB.SI = sI * 1090.0 / 8000.0 + aOverlapInMm;
						BaffleWidthC.SI = sI * 1279.6 / 8000.0 + aOverlapInMm;
						BaffleWidthD.SI = sI * 1054.0 / 8000.0 + aOverlapInMm;
						BaffleOffsetF.SI = sI * 2928.0 / 8000.0;
						BaffleOffsetG.SI = sI * 1743.2 / 8000.0;
						break;
					case 8:
						BaffleWidthA.SI = sI * 906.0 / 8000.0 + aOverlapInMm / 2.0;
						BaffleWidthB.SI = sI * 862.0 / 8000.0 + aOverlapInMm;
						BaffleWidthC.SI = sI * 790.0 / 8000.0 + aOverlapInMm;
						BaffleWidthD.SI = sI * 1035.0 / 8000.0 + aOverlapInMm;
						BaffleWidthE.SI = sI * 802.0 / 8000.0 + aOverlapInMm;
						BaffleOffsetF.SI = sI * 2372.0 / 8000.0;
						BaffleOffsetG.SI = sI * 1423.5 / 8000.0;
						BaffleOffsetH.SI = sI * 3204.0 / 8000.0;
						break;
					}
					break;
				}
				}
				RefreshConstraints(mParentGeometry);
			}
		}

		public void GetDataFromTemplateBaffleTray(BaffleTray aSource)
		{
			BaffleTray baffleTray = aSource;
			InstallDirection.RawValue = baffleTray.InstallDirection.RawValue;
			HoleDiameter.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.HoleDiameter.get_RawValue(mdlSulcolGlobals.UnitType.US));
			NumberOfHoles.set_RawValue(aForceThrough: false, baffleTray.NumberOfHoles.get_RawValue(aForceThrough: false));
			WeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.WeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleWidthA.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleWidthA.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleWidthB.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleWidthB.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleWidthC.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleWidthC.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleWidthD.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleWidthD.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleWidthE.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleWidthE.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleOffsetF.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleOffsetF.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleOffsetG.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleOffsetG.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BaffleOffsetH.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.BaffleOffsetH.get_RawValue(mdlSulcolGlobals.UnitType.US));
			OpenAreaEven.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.OpenAreaEven.get_RawValue(mdlSulcolGlobals.UnitType.US));
			OpenAreaOdd.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.OpenAreaOdd.get_RawValue(mdlSulcolGlobals.UnitType.US));
			OverlapArea.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.OverlapArea.get_RawValue(mdlSulcolGlobals.UnitType.US));
			HolePercent.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.HolePercent.get_RawValue(mdlSulcolGlobals.UnitType.US));
			HoleDensity.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.HoleDensity.get_RawValue(mdlSulcolGlobals.UnitType.US));
			CurtainAreaEven.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.CurtainAreaEven.get_RawValue(mdlSulcolGlobals.UnitType.US));
			CurtainAreaOdd.set_RawValue(mdlSulcolGlobals.UnitType.US, baffleTray.CurtainAreaOdd.get_RawValue(mdlSulcolGlobals.UnitType.US));
			baffleTray = null;
		}

		public void RefreshConstraints(CTrayGeometry aTrayGeometry)
		{
			CTrayGeometry cTrayGeometry = aTrayGeometry;
			if (!cTrayGeometry.IsBaffleTrayDesign)
			{
				return;
			}
			BaffleWidthA.WarningMessage = "";
			BaffleWidthB.WarningMessage = "";
			BaffleWidthC.WarningMessage = "";
			BaffleWidthD.WarningMessage = "";
			BaffleWidthE.WarningMessage = "";
			BaffleOffsetF.WarningMessage = "";
			BaffleOffsetG.WarningMessage = "";
			BaffleOffsetH.WarningMessage = "";
			switch (cTrayGeometry.TrayType.RawValue)
			{
			case "DiDo Tray":
				cTrayGeometry.TraySpacing.WarnConstraintValueMinUs = 11.41732283464567;
				cTrayGeometry.TraySpacing.WarnConstraintValueMaxUs = 48.0;
				cTrayGeometry.TraySpacing.Max_Warning_Message = "";
				WeirHeight.WarnConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				CurtainAreaEven.WarnConstraintValueMinUs = 1.2 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				CurtainAreaOdd.WarnConstraintValueMinUs = 1.2 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				BaffleWidthA.WarnConstraintValueMinUs = 0.45 * cTrayGeometry.Diameter.US;
				BaffleWidthA.WarnConstraintValueMaxUs = 0.9 * cTrayGeometry.Diameter.US;
				BaffleWidthB.WarnConstraintValueMinUs = 0.07 * cTrayGeometry.Diameter.US;
				BaffleWidthB.WarnConstraintValueMaxUs = 0.3 * cTrayGeometry.Diameter.US;
				OpenAreaEven.WarnConstraintValueMinUs = 0.0;
				OpenAreaEven.WarnConstraintValueMaxUs = 100.0;
				OpenAreaOdd.WarnConstraintValueMinUs = 0.0;
				OpenAreaOdd.WarnConstraintValueMaxUs = 100.0;
				break;
			case "Dualflow":
				cTrayGeometry.TraySpacing.WarnConstraintValueMinUs = 11.41732283464567;
				cTrayGeometry.TraySpacing.WarnConstraintValueMaxUs = 48.0;
				cTrayGeometry.TraySpacing.Max_Warning_Message = "";
				WeirHeight.WarnConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				OpenAreaEven.WarnConstraintValueMinUs = 8.6;
				OpenAreaEven.WarnConstraintValueMaxUs = 28.1;
				OpenAreaOdd.WarnConstraintValueMinUs = 8.6;
				OpenAreaOdd.WarnConstraintValueMaxUs = 28.1;
				HolePercent.WarnConstraintValueMaxUs = 28.1;
				break;
			case "Showerdeck":
				cTrayGeometry.TraySpacing.WarnConstraintValueMinUs = 9.8031496062992129;
				WeirHeight.WarnConstraintValueMaxUs = mParentGeometry.TraySpacing.US * 0.16;
				CurtainAreaEven.WarnConstraintValueMinUs = 0.63 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				CurtainAreaOdd.WarnConstraintValueMinUs = 0.63 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				BaffleWidthA.WarnConstraintValueMinUs = 0.52 * cTrayGeometry.Diameter.US;
				BaffleWidthA.WarnConstraintValueMaxUs = 0.8 * cTrayGeometry.Diameter.US;
				BaffleWidthB.WarnConstraintValueMinUs = 0.0;
				BaffleWidthB.WarnConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
				OpenAreaEven.WarnConstraintValueMinUs = 0.0;
				OpenAreaEven.WarnConstraintValueMaxUs = 50.0;
				OpenAreaOdd.WarnConstraintValueMinUs = 0.0;
				OpenAreaOdd.WarnConstraintValueMaxUs = 50.0;
				HolePercent.WarnConstraintValueMaxUs = 30.0;
				break;
			case "Baffle Tray":
			{
				cTrayGeometry.TraySpacing.WarnConstraintValueMinUs = 9.8031496062992129;
				WeirHeight.WarnConstraintValueMaxUs = mParentGeometry.TraySpacing.US * 0.16;
				CurtainAreaEven.WarnConstraintValueMinUs = 0.63 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				CurtainAreaOdd.WarnConstraintValueMinUs = 0.63 * OpenArea.US / 100.0 * aTrayGeometry.TowerArea.US;
				short num = cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
				if (num == 1)
				{
					cTrayGeometry.TraySpacing.WarnConstraintValueMaxUs = 48.0;
					cTrayGeometry.TraySpacing.Max_Warning_Message = "";
					BaffleWidthA.WarnConstraintValueMinUs = 0.2 * cTrayGeometry.Diameter.US;
					BaffleWidthA.WarnConstraintValueMaxUs = 0.8 * cTrayGeometry.Diameter.US;
					BaffleWidthB.WarnConstraintValueMinUs = 0.0;
					BaffleWidthB.WarnConstraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
					OpenAreaEven.WarnConstraintValueMinUs = 0.0;
					OpenAreaEven.WarnConstraintValueMaxUs = 100.0;
					OpenAreaOdd.WarnConstraintValueMinUs = 0.0;
					OpenAreaOdd.WarnConstraintValueMaxUs = 100.0;
					break;
				}
				cTrayGeometry.TraySpacing.WarnConstraintValueMaxUs = 48.0;
				cTrayGeometry.TraySpacing.Max_Warning_Message = "";
				OpenAreaEven.WarnConstraintValueMinUs = 0.0;
				OpenAreaEven.WarnConstraintValueMaxUs = 100.0;
				OpenAreaOdd.WarnConstraintValueMinUs = 0.0;
				OpenAreaOdd.WarnConstraintValueMaxUs = 100.0;
				switch (cTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 2:
					HandleSpaceConstraint(2.0 * BaffleWidthA.SI > cTrayGeometry.Diameter.SI, new CValue[1] { BaffleWidthA });
					HandleSpaceConstraint(BaffleWidthB.SI > cTrayGeometry.Diameter.SI, new CValue[1] { BaffleWidthB });
					break;
				case 4:
					HandleSpaceConstraint(2.0 * BaffleWidthA.SI + BaffleWidthB.SI > cTrayGeometry.Diameter.SI, new CValue[2] { BaffleWidthA, BaffleWidthB });
					HandleSpaceConstraint(2.0 * BaffleOffsetF.SI + BaffleWidthC.SI > cTrayGeometry.Diameter.SI, new CValue[2] { BaffleWidthC, BaffleOffsetF });
					HandleSpaceConstraint(2.0 * BaffleOffsetF.SI < BaffleWidthC.SI, new CValue[2] { BaffleWidthC, BaffleOffsetF });
					break;
				case 6:
					HandleSpaceConstraint(2.0 * BaffleWidthA.SI > 2.0 * BaffleOffsetF.SI - BaffleWidthB.SI, new CValue[3] { BaffleWidthA, BaffleWidthB, BaffleOffsetF });
					HandleSpaceConstraint(cTrayGeometry.Diameter.SI < 2.0 * BaffleOffsetF.SI + BaffleWidthB.SI, new CValue[2] { BaffleWidthB, BaffleOffsetF });
					HandleSpaceConstraint(2.0 * BaffleOffsetG.SI < BaffleWidthC.SI, new CValue[2] { BaffleWidthC, BaffleOffsetG });
					HandleSpaceConstraint(2.0 * BaffleOffsetG.SI + BaffleWidthC.SI > cTrayGeometry.Diameter.SI - BaffleWidthD.SI, new CValue[3] { BaffleWidthC, BaffleWidthD, BaffleOffsetG });
					break;
				case 8:
					HandleSpaceConstraint(2.0 * BaffleWidthA.SI > 2.0 * BaffleOffsetF.SI - BaffleWidthB.SI, new CValue[3] { BaffleWidthA, BaffleWidthB, BaffleOffsetF });
					HandleSpaceConstraint(cTrayGeometry.Diameter.SI - BaffleWidthC.SI < 2.0 * BaffleOffsetF.SI + BaffleWidthB.SI, new CValue[3] { BaffleWidthB, BaffleWidthC, BaffleOffsetF });
					HandleSpaceConstraint(2.0 * BaffleOffsetG.SI < BaffleWidthD.SI, new CValue[2] { BaffleWidthD, BaffleOffsetG });
					HandleSpaceConstraint(2.0 * BaffleOffsetG.SI + BaffleWidthD.SI > 2.0 * BaffleOffsetH.SI - BaffleWidthE.SI, new CValue[4] { BaffleWidthD, BaffleWidthE, BaffleOffsetG, BaffleOffsetH });
					HandleSpaceConstraint(2.0 * BaffleOffsetH.SI + BaffleWidthE.SI > cTrayGeometry.Diameter.SI, new CValue[2] { BaffleWidthE, BaffleOffsetH });
					break;
				}
				break;
			}
			}
			cTrayGeometry = null;
		}

		private void HandleSpaceConstraint(bool aHasWarning, CValue[] aValuesAffected)
		{
			if (aHasWarning)
			{
				foreach (CValue cValue in aValuesAffected)
				{
					cValue.WarningMessage = "Space constraints for baffle not met. Baffles overlap or hit the wall.";
				}
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("BaffleInstallDirection", mInstallDirection);
			cXmlSerializer.ReadSerializable("BaffleHoleDiameter", mHoleDiameter);
			cXmlSerializer.ReadSerializable("BaffleNumberOfHoles", mNumberOfHoles);
			cXmlSerializer.ReadSerializable("BaffleWeirHeight", mWeirHeight);
			cXmlSerializer.ReadSerializable("BaffleWidthA", mBaffleWidthA);
			cXmlSerializer.ReadSerializable("BaffleWidthB", mBaffleWidthB);
			cXmlSerializer.ReadSerializable("BaffleWidthC", mBaffleWidthC);
			cXmlSerializer.ReadSerializable("BaffleWidthD", mBaffleWidthD);
			cXmlSerializer.ReadSerializable("BaffleWidthE", mBaffleWidthE);
			cXmlSerializer.ReadSerializable("BaffleOffsetF", mBaffleOffsetF);
			cXmlSerializer.ReadSerializable("BaffleOffsetG", mBaffleOffsetG);
			cXmlSerializer.ReadSerializable("BaffleOffsetH", mBaffleOffsetH);
			cXmlSerializer.ReadSerializable("BaffleOpenAreaEven", mOpenAreaEven);
			cXmlSerializer.ReadSerializable("BaffleOpenAreaOdd", mOpenAreaOdd);
			cXmlSerializer.ReadSerializable("BaffleOpenArea", mOpenArea);
			cXmlSerializer.ReadSerializable("BaffleOverlapArea", mOverlapArea);
			cXmlSerializer.ReadSerializable("BaffleHolePercent", mHolePercent);
			cXmlSerializer.ReadSerializable("BaffleHoleDensity", mHoleDensity);
			cXmlSerializer.ReadSerializable("BaffleCurtainAreaEven", mCurtainAreaEven);
			cXmlSerializer.ReadSerializable("BaffleCurtainAreaOdd", mCurtainAreaOdd);
			cXmlSerializer.ReadSerializable("BaffleCurtainArea", mCurtainArea);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("BaffleInstallDirection", mInstallDirection);
			cXmlSerializer.WriteSerializable("BaffleHoleDiameter", mHoleDiameter);
			cXmlSerializer.WriteSerializable("BaffleNumberOfHoles", mNumberOfHoles);
			cXmlSerializer.WriteSerializable("BaffleWeirHeight", mWeirHeight);
			cXmlSerializer.WriteSerializable("BaffleWidthA", mBaffleWidthA);
			cXmlSerializer.WriteSerializable("BaffleWidthB", mBaffleWidthB);
			cXmlSerializer.WriteSerializable("BaffleWidthC", mBaffleWidthC);
			cXmlSerializer.WriteSerializable("BaffleWidthD", mBaffleWidthD);
			cXmlSerializer.WriteSerializable("BaffleWidthE", mBaffleWidthE);
			cXmlSerializer.WriteSerializable("BaffleOffsetF", mBaffleOffsetF);
			cXmlSerializer.WriteSerializable("BaffleOffsetG", mBaffleOffsetG);
			cXmlSerializer.WriteSerializable("BaffleOffsetH", mBaffleOffsetH);
			cXmlSerializer.WriteSerializable("BaffleOpenAreaEven", mOpenAreaEven);
			cXmlSerializer.WriteSerializable("BaffleOpenAreaOdd", mOpenAreaOdd);
			cXmlSerializer.WriteSerializable("BaffleOpenArea", mOpenArea);
			cXmlSerializer.WriteSerializable("BaffleOverlapArea", mOverlapArea);
			cXmlSerializer.WriteSerializable("BaffleHolePercent", mHolePercent);
			cXmlSerializer.WriteSerializable("BaffleHoleDensity", mHoleDensity);
			cXmlSerializer.WriteSerializable("BaffleCurtainAreaEven", mCurtainAreaEven);
			cXmlSerializer.WriteSerializable("BaffleCurtainAreaOdd", mCurtainAreaOdd);
			cXmlSerializer.WriteSerializable("BaffleCurtainArea", mCurtainArea);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					ClassExtensions.DisposeIfNotNothing(mInstallDirection);
					ClassExtensions.DisposeIfNotNothing(mHoleDiameter);
					ClassExtensions.DisposeIfNotNothing(mNumberOfHoles);
					ClassExtensions.DisposeIfNotNothing(mWeirHeight);
					ClassExtensions.DisposeIfNotNothing(mBaffleWidthA);
					ClassExtensions.DisposeIfNotNothing(mBaffleWidthB);
					ClassExtensions.DisposeIfNotNothing(mBaffleWidthC);
					ClassExtensions.DisposeIfNotNothing(mBaffleWidthD);
					ClassExtensions.DisposeIfNotNothing(mBaffleWidthE);
					ClassExtensions.DisposeIfNotNothing(mBaffleOffsetF);
					ClassExtensions.DisposeIfNotNothing(mBaffleOffsetG);
					ClassExtensions.DisposeIfNotNothing(mBaffleOffsetH);
					ClassExtensions.DisposeIfNotNothing(mOpenAreaEven);
					ClassExtensions.DisposeIfNotNothing(mOpenAreaOdd);
					ClassExtensions.DisposeIfNotNothing(mOpenArea);
					ClassExtensions.DisposeIfNotNothing(mOverlapArea);
					ClassExtensions.DisposeIfNotNothing(mHolePercent);
					ClassExtensions.DisposeIfNotNothing(mHoleDensity);
					ClassExtensions.DisposeIfNotNothing(mCurtainAreaEven);
					ClassExtensions.DisposeIfNotNothing(mCurtainAreaOdd);
					ClassExtensions.DisposeIfNotNothing(mCurtainArea);
				}
				mInstallDirection = null;
				mHoleDiameter = null;
				mNumberOfHoles = null;
				mWeirHeight = null;
				mBaffleWidthA = null;
				mBaffleWidthB = null;
				mBaffleWidthC = null;
				mBaffleWidthD = null;
				mBaffleWidthE = null;
				mBaffleOffsetF = null;
				mBaffleOffsetG = null;
				mBaffleOffsetH = null;
				mOpenAreaEven = null;
				mOpenAreaOdd = null;
				mOpenArea = null;
				mOverlapArea = null;
				mHolePercent = null;
				mHoleDensity = null;
				mCurtainAreaEven = null;
				mCurtainAreaOdd = null;
				mCurtainArea = null;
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
