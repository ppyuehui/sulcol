using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class PushValvesCalculator
	{
		private CFlowEnhancers mFlowEnhancers;

		private CTrayGeometry mGeometry;

		private CTrayCase mTrayCase;

		private double[,] mAreaPanelXZoneY;

		private double mRadius;

		private double mAreaColumn;

		private double mAreaPV;

		private int mPass;

		private double mCorrFactor;

		private const int PANEL_WIDTH_MM = 350;

		public CFlowEnhancers FlowEnhancers
		{
			get
			{
				return mFlowEnhancers;
			}
			set
			{
				mFlowEnhancers = value;
				DoCalculate();
			}
		}

		public PushValvesCalculator(CFlowEnhancers aFlowEnhancers, CTrayGeometry aGeometry, CTrayCase aTrayCase)
		{
			mAreaPanelXZoneY = new double[5, 7];
			mFlowEnhancers = aFlowEnhancers;
			mGeometry = aGeometry;
			mTrayCase = aTrayCase;
		}

		public void DoCalculate()
		{
			mFlowEnhancers.ClearPushValveCount();
			mAreaPanelXZoneY = new double[5, 7];
			mPass = mGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			if ((mPass == 1) & mFlowEnhancers.get_ZoneActive(5).RawValue)
			{
				mFlowEnhancers.get_ZoneActive(5).RawValue = false;
			}
			if (Operators.CompareString(mFlowEnhancers.PushValveType.RawValue, "NONE", TextCompare: false) == 0)
			{
				mFlowEnhancers.PushValveLift.SI = 0.0;
			}
			else if (mFlowEnhancers.ValveAreaSI() != 0.0)
			{
				mAreaPV = mFlowEnhancers.ValveAreaSI();
				mRadius = mGeometry.Diameter.SI / 2.0;
				mAreaColumn = mdlMath.CircleArea(mRadius);
				mCorrFactor = mTrayCase.ResultElement.UsefulCapacity.get_RawValue(mdlSulcolGlobals.UnitType.US) / 100.0 * Math.Sqrt((mTrayCase.fluidElement.RhoL.SI - mTrayCase.fluidElement.RhoG.SI) / 500.0);
				CalculatePanelA();
				if (mPass > 1)
				{
					CalculatePanelB();
				}
				if (mPass > 2)
				{
					CalculatePanelC();
				}
				if (mPass > 3)
				{
					CalculatePanelD();
				}
			}
		}

		private void CalculatePanelA()
		{
			if (mPass == 1)
			{
				CalculateZone1A();
				CalculateZone2A();
			}
			CalculateZone3A();
			CalculateZone4A();
			CalculateZone5A();
			CalculateZone6A();
		}

		private void CalculateZone1A()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.SI);
			mFlowEnhancers.get_PushValvesPanelA(1).set_RawValue(aForceThrough: false, checked((short)Math.Round(num / 2.0 * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone2A()
		{
			mAreaPanelXZoneY[1, 2] = GetAreaZ2AtSdc();
			checked
			{
				mFlowEnhancers.get_PushValvesPanelA(2).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[1, 2] / 2.0 * GetFactorFs("A", 2) / mAreaPV * Math.Sqrt(0.6 / mGeometry.ConstrictionFactorBottom.SI) * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone3A()
		{
			double num = mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.SI + 0.2 * mRadius;
			double aChord = mdlMath.ChordLength(mRadius, num);
			double num2 = mdlMath.Segment(mRadius, aChord);
			switch (mPass)
			{
			case 1:
			{
				double outChordZ2dc = default(double);
				double outChordZ2Inboard = default(double);
				double outDistZ2Inboard = default(double);
				double outSegmentToZ2Inboard = default(double);
				double outSegmentToZ2Outboard = default(double);
				GetResultsAroundZ2(ref outChordZ2dc, ref outChordZ2Inboard, ref outDistZ2Inboard, ref outSegmentToZ2Inboard, ref outSegmentToZ2Outboard);
				double num4 = 1.4 * mRadius * (2.0 * mRadius * 0.9 - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.SI);
				mAreaPanelXZoneY[1, 3] = mAreaColumn - outSegmentToZ2Inboard - num2 - num4;
				break;
			}
			case 2:
			{
				double num3 = mRadius - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.SI / 2.0;
				double num4 = 1.4 * mRadius * (num3 - mRadius * 0.2 - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.SI);
				mAreaPanelXZoneY[1, 3] = mdlMath.SegmentFromHeight(mRadius, num3) - num2 - num4;
				break;
			}
			case 3:
			{
				double num3 = mGeometry.OffCenterDistanceBtm.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0;
				double aChord2 = mdlMath.ChordLength(mRadius, num3);
				mAreaPanelXZoneY[1, 3] = mdlMath.Segment(mRadius, aChord2) - num2 - (num3 - num) * (1.4 * mRadius);
				break;
			}
			case 4:
			{
				double num3 = mGeometry.OffCenterDistanceBtm.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0;
				double aChord2 = mdlMath.ChordLength(mRadius, num3);
				mAreaPanelXZoneY[1, 3] = mdlMath.Segment(mRadius, aChord2) - num2 - (num3 - num) * (1.4 * mRadius);
				break;
			}
			}
			checked
			{
				mFlowEnhancers.get_PushValvesPanelA(3).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[1, 3] / 2.0 * GetFactorFs("A", 3) / mAreaPV * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone4A()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.SI);
			double num2 = mdlMath.Segment(mRadius, num);
			double aDistanceFromWall = mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.SI + 0.2 * mRadius;
			double num3 = mdlMath.ChordLength(mRadius, aDistanceFromWall);
			double num4 = mdlMath.Segment(mRadius, num3);
			double num5 = 0.2 * mRadius * (num * 0.25 + num3) / 2.0;
			mAreaPanelXZoneY[1, 4] = num4 - num2 - num5;
			checked
			{
				mFlowEnhancers.get_PushValvesPanelA(4).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[1, 4] / 2.0 * GetFactorFs("A", 4) / mAreaPV * Math.Sqrt(0.6 / mGeometry.ConstrictionFactorTop.SI) * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone5A()
		{
			double num = default(double);
			switch (mPass)
			{
			case 1:
				num = 0.0;
				break;
			case 2:
				num = mdlMath.ChordLength(mRadius, mRadius - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.SI / 2.0);
				break;
			case 3:
			case 4:
				num = mdlMath.ChordLength(mRadius, mGeometry.OffCenterDistanceBtm.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0);
				break;
			}
			mFlowEnhancers.get_PushValvesPanelA(5).set_RawValue(aForceThrough: false, checked((short)Math.Round(num * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone6A()
		{
			double num = mGeometry.ActiveAreaA.SI * 1000000.0;
			mAreaPanelXZoneY[1, 6] = num - mAreaPanelXZoneY[1, 2] - mAreaPanelXZoneY[1, 3] - mAreaPanelXZoneY[1, 4];
			mFlowEnhancers.get_PushValvesPanelA(6).set_RawValue(aForceThrough: false, checked((short)Math.Round(mAreaPanelXZoneY[1, 6] * GetFactorFs("A", 6) / mAreaPV * mCorrFactor + 0.5)));
		}

		private void CalculatePanelB()
		{
			if (mPass > 1 && mPass < 4)
			{
				CalculateZone1B();
				CalculateZone2B();
				CalculateZone3B();
			}
			CalculateZone4B();
			if (mPass == 4)
			{
				CalculateZone5B();
			}
			CalculateZone6B();
		}

		private void CalculateZone1B()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.SI);
			mFlowEnhancers.get_PushValvesPanelB(1).set_RawValue(aForceThrough: false, checked((short)Math.Round(num / 2.0 * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone2B()
		{
			mAreaPanelXZoneY[2, 2] = GetAreaZ2AtSdc();
			checked
			{
				mFlowEnhancers.get_PushValvesPanelB(2).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[2, 2] / 2.0 * GetFactorFs("B", 2) / mAreaPV * Math.Sqrt(0.6 / mGeometry.ConstrictionFactorBottom.SI) * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone3B()
		{
			double outChordZ2dc = default(double);
			double outChordZ2Inboard = default(double);
			double outDistZ2Inboard = default(double);
			double outSegmentToZ2Inboard = default(double);
			double outSegmentToZ2Outboard = default(double);
			GetResultsAroundZ2(ref outChordZ2dc, ref outChordZ2Inboard, ref outDistZ2Inboard, ref outSegmentToZ2Inboard, ref outSegmentToZ2Outboard);
			switch (mPass)
			{
			case 2:
			{
				double num = mRadius - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.SI / 2.0;
				double num3 = 1.4 * mRadius * (num - outDistZ2Inboard);
				mAreaPanelXZoneY[2, 3] = mdlMath.SegmentFromHeight(mRadius, num) - outSegmentToZ2Inboard - num3;
				break;
			}
			case 3:
			{
				double num = mGeometry.OffCenterDistanceTop.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.SI / 2.0;
				double num2 = 1.4 * mRadius * (num - outDistZ2Inboard);
				double aChord = mdlMath.ChordLength(mRadius, num);
				mAreaPanelXZoneY[2, 3] = mdlMath.Segment(mRadius, aChord) - outSegmentToZ2Inboard - num2;
				break;
			}
			case 4:
				mAreaPanelXZoneY[2, 3] = 0.0;
				break;
			}
			checked
			{
				mFlowEnhancers.get_PushValvesPanelB(3).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[2, 3] / 2.0 * GetFactorFs("B", 3) / mAreaPV * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone4B()
		{
			mAreaPanelXZoneY[2, 4] = 0.0;
			checked
			{
				mFlowEnhancers.get_PushValvesPanelB(4).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[2, 4] / 2.0 * GetFactorFs("B", 4) / mAreaPV * Math.Sqrt(0.6 / mGeometry.ConstrictionFactorTop.SI) * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone5B()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.OffCenterDistanceBtm.SI + mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0);
			mFlowEnhancers.get_PushValvesPanelB(5).set_RawValue(aForceThrough: false, checked((short)Math.Round(num * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone6B()
		{
			double num = mGeometry.ActiveAreaB.SI * 1000000.0;
			mAreaPanelXZoneY[2, 6] = num - mAreaPanelXZoneY[2, 2] - mAreaPanelXZoneY[2, 3] - mAreaPanelXZoneY[2, 4];
			mFlowEnhancers.get_PushValvesPanelB(6).set_RawValue(aForceThrough: false, checked((short)Math.Round(mAreaPanelXZoneY[2, 6] * GetFactorFs("B", 6) / mAreaPV * mCorrFactor + 0.5)));
		}

		private void CalculatePanelC()
		{
			if (mPass == 4)
			{
				CalculateZone1C();
				CalculateZone2C();
				CalculateZone3C();
			}
			CalculateZone4C();
			if (mPass == 3)
			{
				CalculateZone5C();
			}
			CalculateZone6C();
		}

		private void CalculateZone1C()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.SI);
			mFlowEnhancers.get_PushValvesPanelC(1).set_RawValue(aForceThrough: false, checked((short)Math.Round(num / 2.0 * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone2C()
		{
			mAreaPanelXZoneY[3, 2] = GetAreaZ2AtSdc();
			checked
			{
				mFlowEnhancers.get_PushValvesPanelC(2).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[3, 2] / 2.0 * GetFactorFs("C", 2) / mAreaPV * Math.Sqrt(0.6 / mGeometry.ConstrictionFactorBottom.SI) * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone3C()
		{
			switch (mPass)
			{
			case 3:
			{
				double num3 = mGeometry.OffCenterDistanceBtm.SI + mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0;
				double num4 = mGeometry.OffCenterDistanceTop.SI + mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.SI / 2.0;
				double aChord2 = mdlMath.ChordLength(mRadius, num3);
				double aChord3 = mdlMath.ChordLength(mRadius, num4);
				mAreaPanelXZoneY[3, 3] = mAreaColumn - mdlMath.Segment(mRadius, aChord2) - mdlMath.Segment(mRadius, aChord3) - 1.4 * mRadius * (2.0 * mRadius - num3 - num4);
				break;
			}
			case 4:
			{
				double outChordZ2dc = default(double);
				double outChordZ2Inboard = default(double);
				double outDistZ2Inboard = default(double);
				double outSegmentToZ2Inboard = default(double);
				double outSegmentToZ2Outboard = default(double);
				GetResultsAroundZ2(ref outChordZ2dc, ref outChordZ2Inboard, ref outDistZ2Inboard, ref outSegmentToZ2Inboard, ref outSegmentToZ2Outboard);
				double num = mGeometry.OffCenterDistanceTop.SI - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.SI / 2.0;
				double aChord = mdlMath.ChordLength(mRadius, num);
				double num2 = (num - outDistZ2Inboard) * (1.4 * mRadius);
				mAreaPanelXZoneY[3, 3] = mdlMath.Segment(mRadius, aChord) - outSegmentToZ2Inboard - num2;
				break;
			}
			}
			checked
			{
				mFlowEnhancers.get_PushValvesPanelC(3).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[3, 3] / 2.0 * GetFactorFs("C", 3) / mAreaPV * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone4C()
		{
			mAreaPanelXZoneY[3, 4] = 0.0;
			mFlowEnhancers.get_PushValvesPanelC(4).set_RawValue(aForceThrough: false, (short)0);
		}

		private void CalculateZone5C()
		{
			double num = mdlMath.ChordLength(mRadius, mGeometry.OffCenterDistanceBtm.SI + mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.SI / 2.0);
			mFlowEnhancers.get_PushValvesPanelC(5).set_RawValue(aForceThrough: false, checked((short)Math.Round(num * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone6C()
		{
			double num = mGeometry.ActiveAreaC.SI * 1000000.0;
			mAreaPanelXZoneY[3, 6] = num - mAreaPanelXZoneY[3, 2] - mAreaPanelXZoneY[3, 3] - mAreaPanelXZoneY[3, 4];
			mFlowEnhancers.get_PushValvesPanelC(6).set_RawValue(aForceThrough: false, checked((short)Math.Round(mAreaPanelXZoneY[3, 6] * GetFactorFs("C", 6) / mAreaPV * mCorrFactor + 0.5)));
		}

		private void CalculatePanelD()
		{
			CalculateZone1D();
			CalculateZone2D();
			CalculateZone3D();
			CalculateZone4D();
			CalculateZone5D();
			CalculateZone6D();
		}

		private void CalculateZone1D()
		{
			mFlowEnhancers.get_PushValvesPanelD(1).set_RawValue(aForceThrough: false, (short)0);
		}

		private void CalculateZone2D()
		{
			mFlowEnhancers.get_PushValvesPanelD(2).set_RawValue(aForceThrough: false, (short)0);
			mAreaPanelXZoneY[4, 2] = 0.0;
		}

		private void CalculateZone3D()
		{
			mAreaPanelXZoneY[4, 3] = 0.0;
			checked
			{
				mFlowEnhancers.get_PushValvesPanelD(3).set_RawValue(aForceThrough: false, (short)unchecked(checked((short)Math.Round(mAreaPanelXZoneY[4, 3] / 2.0 * GetFactorFs("D", 3) / mAreaPV * mCorrFactor + 0.5)) * 2));
			}
		}

		private void CalculateZone4D()
		{
			mAreaPanelXZoneY[4, 4] = 0.0;
			mFlowEnhancers.get_PushValvesPanelD(4).set_RawValue(aForceThrough: false, (short)0);
		}

		private void CalculateZone5D()
		{
			double num = mdlMath.ChordLength(mRadius, mRadius - mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.SI / 2.0);
			mFlowEnhancers.get_PushValvesPanelD(5).set_RawValue(aForceThrough: false, checked((short)Math.Round(num * (mFlowEnhancers.DensityFactorForLinearZones() / 350.0))));
		}

		private void CalculateZone6D()
		{
			double num = mGeometry.ActiveAreaD.SI * 1000000.0;
			mAreaPanelXZoneY[4, 6] = num - mAreaPanelXZoneY[4, 2] - mAreaPanelXZoneY[4, 3] - mAreaPanelXZoneY[4, 4];
			mFlowEnhancers.get_PushValvesPanelD(6).set_RawValue(aForceThrough: false, checked((short)Math.Round(mAreaPanelXZoneY[4, 6] * GetFactorFs("D", 6) / mAreaPV * mCorrFactor + 0.5)));
		}

		private double GetAreaZ2AtSdc()
		{
			double outChordZ2dc = default(double);
			double outChordZ2Inboard = default(double);
			double outDistZ2Inboard = default(double);
			double outSegmentToZ2Inboard = default(double);
			GetResultsAroundZ2(ref outChordZ2dc, ref outChordZ2Inboard, ref outDistZ2Inboard, ref outSegmentToZ2Inboard, ref outDistZ2Inboard);
			return outSegmentToZ2Inboard - mdlMath.Segment(mRadius, outChordZ2dc) - 0.2 * mRadius * (outChordZ2dc * 0.25 + outChordZ2Inboard) / 2.0;
		}

		private void GetResultsAroundZ2(ref double outChordZ2dc, ref double outChordZ2Inboard, ref double outDistZ2Inboard, ref double outSegmentToZ2Inboard, ref double outSegmentToZ2Outboard)
		{
			double sI = mGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.SI;
			outChordZ2dc = mdlMath.ChordLength(mRadius, sI);
			outSegmentToZ2Outboard = mdlMath.Segment(mRadius, outChordZ2dc);
			outDistZ2Inboard = sI + 0.2 * mRadius;
			outChordZ2Inboard = mdlMath.ChordLength(mRadius, outDistZ2Inboard);
			outSegmentToZ2Inboard = mdlMath.Segment(mRadius, outChordZ2Inboard);
		}

		private double GetFactorFs(string aPanel, short aZoneNumber)
		{
			double num = default(double);
			switch (aZoneNumber)
			{
			case 2:
				num = 1.0;
				break;
			case 3:
				num = 0.5;
				break;
			case 4:
				num = 0.8;
				break;
			case 6:
				num = 0.2;
				break;
			}
			return num / 100.0 * (mTrayCase.ResultElement.DetailedResult.TrayPanels[aPanel].Weirloading.US * 0.084 + 0.2);
		}
	}
}
