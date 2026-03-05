using System;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CDowncomer : ISerializable
	{
		private CValue mTopWidth;

		private CValue mBottomWidth;

		private CValue mClearanceHeight;

		private CValue mClearanceLength;

		private CValue mClearanceLengthInboard;

		private CValue mClearanceLengthOutboard;

		private CValue mClearanceBlanking;

		private CValue mClearanceBlankingInboard;

		private CValue mClearanceBlankingOutboard;

		private CValue mOutletWeirHeight;

		private CValue mOutletWeirLength;

		private CValue mOutletWeirLengthInboard;

		private CValue mOutletWeirLengthOutboard;

		private CValue mOutletWeirPicketing;

		private CValue mOutletWeirPicketingInboard;

		private CValue mOutletWeirPicketingOutboard;

		private CValue mInletWeirHeight;

		private CValue mInletWeirHeightInboard;

		private CValue mInletWeirHeightOutboard;

		private CValue mRecessedPanWidth;

		private CValue mRecessedPanDepth;

		private CBoolValue mHasRadiusTips;

		private CValue mSpoutArea;

		private CValue mTopArea;

		private CValue mBottomArea;

		private CValue mExitFrothDensity;

		private CValue mLiquidFlow;

		[Obsolete("use DCSpoutAreaXxxxx in CTrayGeometry")]
		public CValue SpoutArea => mSpoutArea;

		public CValue TopArea => mTopArea;

		public CValue BottomArea => mBottomArea;

		public CValue ExitFrothDensity => mExitFrothDensity;

		public CValue LiquidFlow => mLiquidFlow;

		public CBoolValue HasRadiusTips => mHasRadiusTips;

		public CValue RecessedPanDepth => mRecessedPanDepth;

		public CValue RecessedPanWidth => mRecessedPanWidth;

		public CValue InletWeirHeight => mInletWeirHeight;

		public CValue OutletWeirHeight => mOutletWeirHeight;

		public CValue OutletWeirLength => mOutletWeirLength;

		public CValue OutletWeirLengthInboard => mOutletWeirLengthInboard;

		public CValue OutletWeirLengthOutboard => mOutletWeirLengthOutboard;

		public CValue OutletWeirPicketing => mOutletWeirPicketing;

		public CValue OutletWeirPicketingInboard => mOutletWeirPicketingInboard;

		public CValue OutletWeirPicketingOutboard => mOutletWeirPicketingOutboard;

		public CValue ClearanceHeight => mClearanceHeight;

		public CValue ClearanceLength => mClearanceLength;

		public CValue ClearanceLengthInboard => mClearanceLengthInboard;

		public CValue ClearanceLengthOutboard => mClearanceLengthOutboard;

		public CValue ClearanceBlanking => mClearanceBlanking;

		public CValue ClearanceBlankingInboard => mClearanceBlankingInboard;

		public CValue ClearanceBlankingOutboard => mClearanceBlankingOutboard;

		public CValue BottomWidth => mBottomWidth;

		public CValue TopWidth => mTopWidth;

		public CValue GetGeometricOutletChordLength(string aType, CTrayGeometry aGeometry)
		{
			CValue cValue = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00", "#0");
			double num = aGeometry.Diameter.US / 2.0;
			double aValue = default(double);
			switch (aType)
			{
			case "Side":
				aValue = mdlMath.ChordLength(num, TopWidth.US);
				break;
			case "Center":
				aValue = 2.0 * mdlMath.ChordLength(num, num - TopWidth.US / 2.0);
				break;
			case "Inboard":
				aValue = mdlMath.ChordLength(num, aGeometry.OffCenterDistanceTop.US + TopWidth.US / 2.0);
				break;
			case "Outboard":
				aValue = mdlMath.ChordLength(num, aGeometry.OffCenterDistanceTop.US - TopWidth.US / 2.0);
				break;
			}
			cValue.SetRawValue(aValue);
			return cValue;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadSerializable("HasRadiusTips", mHasRadiusTips);
			cXmlSerializer.ReadSerializable("TopWidth", mTopWidth);
			cXmlSerializer.ReadSerializable("BottomWidth", mBottomWidth);
			cXmlSerializer.ReadSerializable("ClearanceHeight", mClearanceHeight);
			cXmlSerializer.ReadSerializable("ClearanceLength", mClearanceLength);
			cXmlSerializer.ReadSerializable("ClearanceLengthInboard", mClearanceLengthInboard);
			cXmlSerializer.ReadSerializable("ClearanceLengthOutboard", mClearanceLengthOutboard);
			cXmlSerializer.ReadSerializable("ClearanceBlanking", mClearanceBlanking);
			cXmlSerializer.ReadSerializable("ClearanceBlankingInboard", mClearanceBlankingInboard);
			cXmlSerializer.ReadSerializable("ClearanceBlankingOutboard", mClearanceBlankingOutboard);
			cXmlSerializer.ReadSerializable("OutletWeirHeight", mOutletWeirHeight);
			cXmlSerializer.ReadSerializable("OutletWeirLength", mOutletWeirLength);
			cXmlSerializer.ReadSerializable("OutletWeirLengthInboard", mOutletWeirLengthInboard);
			cXmlSerializer.ReadSerializable("OutletWeirLengthOutboard", mOutletWeirLengthOutboard);
			if (((aXmlSerializer.FileVersion < 6010) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				cXmlSerializer.ReadSerializable("WeirLength", mOutletWeirPicketing);
				cXmlSerializer.ReadSerializable("WeirLength", mOutletWeirPicketingInboard);
				cXmlSerializer.ReadSerializable("WeirLength", mOutletWeirPicketingOutboard);
			}
			else
			{
				cXmlSerializer.ReadSerializable("OutletWeirPicketing", mOutletWeirPicketing);
				cXmlSerializer.ReadSerializable("OutletWeirPicketingInboard", mOutletWeirPicketingInboard);
				cXmlSerializer.ReadSerializable("OutletWeirPicketingOutboard", mOutletWeirPicketingOutboard);
			}
			cXmlSerializer.ReadSerializable("InletWeirHeight", mInletWeirHeight);
			cXmlSerializer.ReadSerializable("InletWeirHeightInboard", mInletWeirHeightInboard);
			cXmlSerializer.ReadSerializable("InletWeirHeightOutboard", mInletWeirHeightOutboard);
			cXmlSerializer.ReadSerializable("RecessedPanWidth", mRecessedPanWidth);
			cXmlSerializer.ReadSerializable("RecessedPanDepth", mRecessedPanDepth);
			cXmlSerializer.ReadSerializable("SpoutArea", mSpoutArea);
			cXmlSerializer.ReadSerializable("TopArea", mTopArea);
			cXmlSerializer.ReadSerializable("BottomArea", mBottomArea);
			cXmlSerializer.ReadSerializable("ExitFrothDensity", mExitFrothDensity);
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
			cXmlSerializer.WriteSerializable("HasRadiusTips", mHasRadiusTips);
			cXmlSerializer.WriteSerializable("TopWidth", mTopWidth);
			cXmlSerializer.WriteSerializable("BottomWidth", mBottomWidth);
			cXmlSerializer.WriteSerializable("ClearanceHeight", mClearanceHeight);
			cXmlSerializer.WriteSerializable("ClearanceLength", mClearanceLength);
			cXmlSerializer.WriteSerializable("ClearanceLengthInboard", mClearanceLengthInboard);
			cXmlSerializer.WriteSerializable("ClearanceLengthOutboard", mClearanceLengthOutboard);
			cXmlSerializer.WriteSerializable("ClearanceBlanking", mClearanceBlanking);
			cXmlSerializer.WriteSerializable("ClearanceBlankingInboard", mClearanceBlankingInboard);
			cXmlSerializer.WriteSerializable("ClearanceBlankingOutboard", mClearanceBlankingOutboard);
			cXmlSerializer.WriteSerializable("OutletWeirHeight", mOutletWeirHeight);
			cXmlSerializer.WriteSerializable("OutletWeirLength", mOutletWeirLength);
			cXmlSerializer.WriteSerializable("OutletWeirLengthInboard", mOutletWeirLengthInboard);
			cXmlSerializer.WriteSerializable("OutletWeirLengthOutboard", mOutletWeirLengthOutboard);
			cXmlSerializer.WriteSerializable("OutletWeirPicketing", mOutletWeirPicketing);
			cXmlSerializer.WriteSerializable("OutletWeirPicketingInboard", mOutletWeirPicketingInboard);
			cXmlSerializer.WriteSerializable("OutletWeirPicketingOutboard", mOutletWeirPicketingOutboard);
			cXmlSerializer.WriteSerializable("InletWeirHeight", mInletWeirHeight);
			cXmlSerializer.WriteSerializable("InletWeirHeightInboard", mInletWeirHeightInboard);
			cXmlSerializer.WriteSerializable("InletWeirHeightOutboard", mInletWeirHeightOutboard);
			cXmlSerializer.WriteSerializable("RecessedPanWidth", mRecessedPanWidth);
			cXmlSerializer.WriteSerializable("RecessedPanDepth", mRecessedPanDepth);
			cXmlSerializer.WriteSerializable("SpoutArea", mSpoutArea);
			cXmlSerializer.WriteSerializable("TopArea", mTopArea);
			cXmlSerializer.WriteSerializable("BottomArea", mBottomArea);
			cXmlSerializer.WriteSerializable("ExitFrothDensity", mExitFrothDensity);
			cXmlSerializer.WriteSerializable("VolumetricFlowRateLiquid", mLiquidFlow);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public CDowncomer()
		{
			mHasRadiusTips = new CBoolValue();
			mHasRadiusTips.RawValue = false;
			mTopWidth = ValueFactory.CreateLengthValue(15.0, 1.0, 500.0, "#0.000", "#0.00", "Downcomer top width__", "Downcomer top width__");
			mBottomWidth = ValueFactory.CreateLengthValue(15.0, 1.0, 500.0, "#0.000", "#0.00", "Downcomer bottom width__", "Downcomer bottom width__");
			mClearanceHeight = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Clearance height__", "Clearance height__");
			mClearanceLength = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Clearance length__", "Clearance length__");
			mClearanceLengthInboard = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Clearance length__", "Clearance length__");
			mClearanceLengthOutboard = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "ClearanceLength", "ClearanceLength");
			mClearanceBlanking = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Eff. Clear Length__", "Eff. Clear Length__");
			mClearanceBlankingInboard = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Clearance blanking__", "Clearance blanking__");
			mClearanceBlankingOutboard = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Clearance blanking__", "Clearance blanking__");
			mOutletWeirHeight = ValueFactory.CreateLengthValue(2.0, 0.0, 30.0, "fixed", "#0", "Outlet weir height__", "Outlet weir height__");
			mOutletWeirLength = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Outlet weir length__", "Outlet weir length__");
			mOutletWeirLengthInboard = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Outlet weir length__", "Outlet weir length__");
			mOutletWeirLengthOutboard = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Outlet weir length__", "Outlet weir length__");
			mOutletWeirPicketing = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Outlet weir picketing__", "Outlet weir picketing__");
			mOutletWeirPicketingInboard = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Outlet weir picketing__", "Outlet weir picketing__");
			mOutletWeirPicketingOutboard = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "fixed", "#0", "Outlet weir picketing__", "Outlet weir picketing__");
			mInletWeirHeight = ValueFactory.CreateLengthValue(0.0, 0.0, 12.0, "fixed", "#0", "Inlet weir height__", "Inlet weir height__");
			mInletWeirHeightInboard = ValueFactory.CreateLengthValue(0.0, 0.0, 12.0, "fixed", "#0", "Inlet weir height__", "Inlet weir height__");
			mInletWeirHeightOutboard = ValueFactory.CreateLengthValue(0.0, 0.0, 12.0, "fixed", "#0", "Inlet weir height__", "Inlet weir height__");
			mRecessedPanWidth = ValueFactory.CreateLengthValue(0.0, 0.0, 500.0, "fixed", "#0", "Recessed pan width__", "Recessed pan width__");
			mRecessedPanDepth = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.CALCULATED, "fixed", "#0", "Recessed pan depth__", "Recessed pan depth__");
			mSpoutArea = ValueFactory.CreateAreaValue(0.0, 0.0, 50.0, "#0.0000", "#0.0000", "Spout", "Spout");
			mExitFrothDensity = ValueFactory.CreatePercentValue();
			mLiquidFlow = ValueFactory.CreateVolumetricFlowrateLiquidValue();
			mTopArea = ValueFactory.CreateAreaValue();
			mBottomArea = ValueFactory.CreateAreaValue();
		}

		protected override void Finalize()
		{
			mTopWidth = null;
			mBottomWidth = null;
			mClearanceHeight = null;
			mClearanceLength = null;
			mClearanceLengthInboard = null;
			mClearanceLengthOutboard = null;
			mClearanceBlanking = null;
			mClearanceBlankingInboard = null;
			mClearanceBlankingOutboard = null;
			mOutletWeirHeight = null;
			mOutletWeirLength = null;
			mOutletWeirLengthInboard = null;
			mOutletWeirLengthOutboard = null;
			mOutletWeirPicketing = null;
			mOutletWeirPicketingInboard = null;
			mOutletWeirPicketingOutboard = null;
			mInletWeirHeight = null;
			mInletWeirHeightInboard = null;
			mInletWeirHeightOutboard = null;
			mRecessedPanWidth = null;
			mRecessedPanDepth = null;
			mHasRadiusTips = null;
			mSpoutArea = null;
			mExitFrothDensity = null;
			mLiquidFlow = null;
			mTopArea = null;
			mBottomArea = null;
			base.Finalize();
		}

		public void GetDataFromTemplateDowncomer(CDowncomer aSource)
		{
			CDowncomer cDowncomer = aSource;
			BottomArea.US = cDowncomer.BottomArea.US;
			BottomWidth.US = cDowncomer.BottomWidth.US;
			ClearanceBlanking.US = cDowncomer.ClearanceBlanking.US;
			ClearanceBlankingInboard.US = cDowncomer.ClearanceBlankingInboard.US;
			ClearanceBlankingOutboard.US = cDowncomer.ClearanceBlankingOutboard.US;
			ClearanceHeight.US = cDowncomer.ClearanceHeight.US;
			ClearanceLength.US = cDowncomer.ClearanceLength.US;
			ClearanceLengthInboard.US = cDowncomer.ClearanceLengthInboard.US;
			ClearanceLengthOutboard.US = cDowncomer.ClearanceLengthOutboard.US;
			HasRadiusTips.RawValue = cDowncomer.HasRadiusTips.RawValue;
			InletWeirHeight.US = cDowncomer.InletWeirHeight.US;
			OutletWeirHeight.US = cDowncomer.OutletWeirHeight.US;
			OutletWeirLength.US = cDowncomer.OutletWeirLength.US;
			OutletWeirLengthInboard.US = cDowncomer.OutletWeirLengthInboard.US;
			OutletWeirLengthOutboard.US = cDowncomer.OutletWeirLengthOutboard.US;
			OutletWeirPicketing.US = cDowncomer.OutletWeirPicketing.US;
			OutletWeirPicketingInboard.US = cDowncomer.OutletWeirPicketingInboard.US;
			OutletWeirPicketingOutboard.US = cDowncomer.OutletWeirPicketingOutboard.US;
			RecessedPanDepth.US = cDowncomer.RecessedPanDepth.US;
			RecessedPanWidth.US = cDowncomer.RecessedPanWidth.US;
			SpoutArea.US = cDowncomer.SpoutArea.US;
			TopArea.US = cDowncomer.TopArea.US;
			TopWidth.US = cDowncomer.TopWidth.US;
			cDowncomer = null;
		}
	}
}
