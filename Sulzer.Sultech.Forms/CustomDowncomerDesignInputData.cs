using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	internal class CustomDowncomerDesignInputData
	{
		public bool Canceled;

		public readonly short NumberOfPasses;

		public readonly CValue SideDcTopArea;

		public readonly CValue SideDcBottomArea;

		public readonly CValue SideDcOutletWeirPicketing;

		public readonly CValue SideDcClearanceLength;

		public readonly CValue CenterDcTopArea;

		public readonly CValue CenterDcBottomArea;

		public readonly CValue CenterDcOutletWeirPicketing;

		public readonly CValue CenterDcClearanceLength;

		public readonly CValue OffCenterDcTopArea;

		public readonly CValue OffCenterDcBottomArea;

		public readonly CValue OffCenterDcOutletWeirPicketingInboard;

		public readonly CValue OffCenterDcOutletWeirPicketingOutboard;

		public readonly CValue OffCenterDcClearanceLengthInboard;

		public readonly CValue OffCenterDcClearanceLengthOutboard;

		public readonly CValue FlowPathLengthA;

		public readonly CValue ActiveAreaA;

		public readonly CValue FlowPathLengthB;

		public readonly CValue ActiveAreaB;

		public readonly CValue FlowPathLengthC;

		public readonly CValue ActiveAreaC;

		public readonly CValue FlowPathLengthD;

		public readonly CValue ActiveAreaD;

		internal bool CenterDcNeeded
		{
			get
			{
				if (NumberOfPasses != 2 && NumberOfPasses != 4)
				{
					return false;
				}
				return true;
			}
		}

		internal bool OffCenterDcNeeded
		{
			get
			{
				if (NumberOfPasses != 3 && NumberOfPasses != 4)
				{
					return false;
				}
				return true;
			}
		}

		internal bool PanelBNeeded => NumberOfPasses > 1;

		internal bool PanelCNeeded => NumberOfPasses > 2;

		internal bool PanelDNeeded => NumberOfPasses > 3;

		public CustomDowncomerDesignInputData(short aNumberOfPasses, CValue aSideDcTopArea, CValue aSideDcBottomArea, CValue aSideDcOutletWeirPicketing, CValue aSideDcClearanceLength, CValue aCenterDcTopArea, CValue aCenterDcBottomArea, CValue aCenterDcOutletPicketing, CValue aCenterDcClearanceLength, CValue aOffCenterDcTopArea, CValue aOffCenterDcBottomArea, CValue aOffCenterDcOutletWeirPicketingInboard, CValue aOffCenterDcOutletWeirPicketingOutboard, CValue aOffCenterDcClearanceLengthInboard, CValue aOffCenterDcClearanceLengthOutboard, CValue aFlowPathLengthA, CValue aActiveAreaA, CValue aFlowPathLengthB, CValue aActiveAreaB, CValue aFlowPathLengthC, CValue aActiveAreaC, CValue aFlowPathLengthD, CValue aActiveAreaD)
		{
			Canceled = true;
			NumberOfPasses = aNumberOfPasses;
			SideDcTopArea = ValueFactory.CreateAreaValue(aSideDcTopArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue, "#0.00##");
			SideDcTopArea.IsUserInput = true;
			SideDcBottomArea = ValueFactory.CreateAreaValue(aSideDcBottomArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue, "#0.00##");
			SideDcBottomArea.IsUserInput = true;
			SideDcOutletWeirPicketing = ValueFactory.CreateLengthValue(aSideDcOutletWeirPicketing.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			SideDcOutletWeirPicketing.IsUserInput = true;
			SideDcClearanceLength = ValueFactory.CreateLengthValue(aSideDcClearanceLength.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			SideDcClearanceLength.IsUserInput = true;
			CenterDcTopArea = ValueFactory.CreateAreaValue(aCenterDcTopArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			CenterDcTopArea.IsUserInput = CenterDcNeeded;
			CenterDcTopArea.ValueIsNA = !CenterDcNeeded;
			CenterDcBottomArea = ValueFactory.CreateAreaValue(aCenterDcBottomArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			CenterDcBottomArea.IsUserInput = CenterDcNeeded;
			CenterDcBottomArea.ValueIsNA = !CenterDcNeeded;
			CenterDcOutletWeirPicketing = ValueFactory.CreateLengthValue(aCenterDcOutletPicketing.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			CenterDcOutletWeirPicketing.IsUserInput = CenterDcNeeded;
			CenterDcOutletWeirPicketing.ValueIsNA = !CenterDcNeeded;
			CenterDcClearanceLength = ValueFactory.CreateLengthValue(aCenterDcClearanceLength.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			CenterDcClearanceLength.IsUserInput = CenterDcNeeded;
			CenterDcClearanceLength.ValueIsNA = !CenterDcNeeded;
			OffCenterDcTopArea = ValueFactory.CreateAreaValue(aOffCenterDcTopArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			OffCenterDcTopArea.IsUserInput = OffCenterDcNeeded;
			OffCenterDcTopArea.ValueIsNA = !OffCenterDcNeeded;
			OffCenterDcBottomArea = ValueFactory.CreateAreaValue(aOffCenterDcBottomArea.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			OffCenterDcBottomArea.IsUserInput = OffCenterDcNeeded;
			OffCenterDcBottomArea.ValueIsNA = !OffCenterDcNeeded;
			OffCenterDcOutletWeirPicketingInboard = ValueFactory.CreateLengthValue(aOffCenterDcOutletWeirPicketingInboard.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			OffCenterDcOutletWeirPicketingInboard.IsUserInput = OffCenterDcNeeded;
			OffCenterDcOutletWeirPicketingInboard.ValueIsNA = !OffCenterDcNeeded;
			OffCenterDcOutletWeirPicketingOutboard = ValueFactory.CreateLengthValue(aOffCenterDcOutletWeirPicketingOutboard.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			OffCenterDcOutletWeirPicketingOutboard.IsUserInput = OffCenterDcNeeded;
			OffCenterDcOutletWeirPicketingOutboard.ValueIsNA = !OffCenterDcNeeded;
			OffCenterDcClearanceLengthInboard = ValueFactory.CreateLengthValue(aOffCenterDcClearanceLengthInboard.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			OffCenterDcClearanceLengthInboard.IsUserInput = OffCenterDcNeeded;
			OffCenterDcClearanceLengthInboard.ValueIsNA = !OffCenterDcNeeded;
			OffCenterDcClearanceLengthOutboard = ValueFactory.CreateLengthValue(aOffCenterDcClearanceLengthOutboard.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			OffCenterDcClearanceLengthOutboard.IsUserInput = OffCenterDcNeeded;
			OffCenterDcClearanceLengthOutboard.ValueIsNA = !OffCenterDcNeeded;
			FlowPathLengthA = ValueFactory.CreateLengthValue(aFlowPathLengthA.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			FlowPathLengthA.IsUserInput = true;
			ActiveAreaA = ValueFactory.CreateAreaValue(aActiveAreaA.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			ActiveAreaA.IsUserInput = true;
			FlowPathLengthB = ValueFactory.CreateLengthValue(aFlowPathLengthB.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			FlowPathLengthB.IsUserInput = PanelBNeeded;
			FlowPathLengthB.ValueIsNA = !PanelBNeeded;
			ActiveAreaB = ValueFactory.CreateAreaValue(aActiveAreaB.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			ActiveAreaB.IsUserInput = PanelBNeeded;
			ActiveAreaB.ValueIsNA = !PanelBNeeded;
			FlowPathLengthC = ValueFactory.CreateLengthValue(aFlowPathLengthC.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			FlowPathLengthC.IsUserInput = PanelCNeeded;
			FlowPathLengthC.ValueIsNA = !PanelCNeeded;
			ActiveAreaC = ValueFactory.CreateAreaValue(aActiveAreaC.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			ActiveAreaC.IsUserInput = PanelCNeeded;
			ActiveAreaC.ValueIsNA = !PanelCNeeded;
			FlowPathLengthD = ValueFactory.CreateLengthValue(aFlowPathLengthD.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, 100000000.0, "#0.00##");
			FlowPathLengthD.IsUserInput = PanelDNeeded;
			FlowPathLengthD.ValueIsNA = !PanelDNeeded;
			ActiveAreaD = ValueFactory.CreateAreaValue(aActiveAreaD.get_RawValue(mdlSulcolGlobals.UnitType.US), 0.0, double.MaxValue);
			ActiveAreaD.IsUserInput = PanelDNeeded;
			ActiveAreaD.ValueIsNA = !PanelDNeeded;
		}
	}
}
