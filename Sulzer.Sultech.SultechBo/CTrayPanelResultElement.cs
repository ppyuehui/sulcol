using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayPanelResultElement : ISerializable
	{
		private CValue mWeirloading;

		private CValue mFlowPathLength;

		private CValue mDeckArea;

		private CValue mDryDrop;

		private CValue mDryDropHotLiquid;

		private CValue mJetFlood;

		private CValue mFrothHeight;

		private CValue mPressureDifference;

		private CValue mClearLiquidHeight;

		private CValue mVolumeLiquidRatio;

		private CValue mDCExitVelocity;

		private string mIdentifier;

		public CValue Weirloading => mWeirloading;

		public CValue VolumeLiquidRatio => mVolumeLiquidRatio;

		public CValue ClearLiquidHeight => mClearLiquidHeight;

		public CValue PressureDrop => mPressureDifference;

		public CValue JetFlood => mJetFlood;

		public CValue FrothHeight => mFrothHeight;

		public CValue DryDrop => mDryDrop;

		public CValue DryDropHotLiquid => mDryDropHotLiquid;

		public CValue DeckArea => mDeckArea;

		public CValue FlowPathLength => mFlowPathLength;

		public CValue DCExitVelocity => mDCExitVelocity;

		public string Identifier
		{
			get
			{
				return mIdentifier;
			}
			set
			{
				mIdentifier = value;
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			mIdentifier = Conversions.ToString(cXmlSerializer.ReadField("Identifier"));
			if (aXmlSerializer.FileVersion >= 6206)
			{
				cXmlSerializer.ReadSerializable("WeirLoading", mWeirloading);
				cXmlSerializer.ReadSerializable("JetFlood", mJetFlood);
			}
			cXmlSerializer.ReadSerializable("FlowPathLength", mFlowPathLength);
			cXmlSerializer.ReadSerializable("DeckArea", mDeckArea);
			cXmlSerializer.ReadSerializable("DryDrop", mDryDrop);
			cXmlSerializer.ReadSerializable("DryDropHotLiquid", mDryDropHotLiquid);
			cXmlSerializer.ReadSerializable("FrothHeight", mFrothHeight);
			cXmlSerializer.ReadSerializable("PressureDrop", mPressureDifference);
			cXmlSerializer.ReadSerializable("ClearLiquidHeight", mClearLiquidHeight);
			cXmlSerializer.ReadSerializable("VolumeLiquidRatio", mVolumeLiquidRatio);
			cXmlSerializer.ReadSerializable("DCExitVelocity", mDCExitVelocity);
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
			cXmlSerializer.WriteField("Identifier", mIdentifier);
			cXmlSerializer.WriteSerializable("WeirLoading", mWeirloading);
			cXmlSerializer.WriteSerializable("JetFlood", mJetFlood);
			cXmlSerializer.WriteSerializable("FlowPathLength", mFlowPathLength);
			cXmlSerializer.WriteSerializable("DeckArea", mDeckArea);
			cXmlSerializer.WriteSerializable("DryDrop", mDryDrop);
			cXmlSerializer.WriteSerializable("DryDropHotLiquid", mDryDropHotLiquid);
			cXmlSerializer.WriteSerializable("FrothHeight", mFrothHeight);
			cXmlSerializer.WriteSerializable("PressureDrop", mPressureDifference);
			cXmlSerializer.WriteSerializable("ClearLiquidHeight", mClearLiquidHeight);
			cXmlSerializer.WriteSerializable("VolumeLiquidRatio", mVolumeLiquidRatio);
			cXmlSerializer.WriteSerializable("DCExitVeolcity", mDCExitVelocity);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mIdentifier = "NA";
			mWeirloading = ValueFactory.CreateLoadingValue(0.0, 0.6, 13.0, "#0.00", "#0.00", "Weir", "Weir");
			mFlowPathLength = ValueFactory.CreateLengthValue(0.0, Limit.CALCULATED, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Flow Path", "Flow Path");
			mDeckArea = ValueFactory.CreateAreaValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Active", "Active");
			mDryDrop = ValueFactory.CreateDryDropValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Dry drop__", "Dry drop__");
			mDryDropHotLiquid = ValueFactory.CreateDryDropHotLiquidValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Dry drop__", "Dry drop__");
			mJetFlood = ValueFactory.CreatePercentValue(0.0, 0.0, 100.0, "fixed", "fixed", "Jet Flood__", "Jet Flood__");
			mFrothHeight = ValueFactory.CreateHeigthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.0", "Froth", "Froth");
			mPressureDifference = ValueFactory.CreatePressureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Pressure drop__", "Pressure drop__");
			mClearLiquidHeight = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Clear liquid height__", "Clear liquid height__");
			mVolumeLiquidRatio = ValueFactory.CreateDimensionlessValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "V/L Ratio", "V/L Ratio");
			mDCExitVelocity = ValueFactory.CreateVelocityValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "DC Exit Velocity__", "DC Exit Velocity__");
		}

		public CTrayPanelResultElement()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mWeirloading = null;
			mFlowPathLength = null;
			mDeckArea = null;
			mDryDrop = null;
			mDryDropHotLiquid = null;
			mJetFlood = null;
			mFrothHeight = null;
			mPressureDifference = null;
			mClearLiquidHeight = null;
			mVolumeLiquidRatio = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
