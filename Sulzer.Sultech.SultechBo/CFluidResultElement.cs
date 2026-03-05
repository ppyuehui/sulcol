using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFluidResultElement : ISerializable
	{
		private CValue mCapacity;

		private CValue mFFactor;

		private CValue mLiquidLoad;

		private CValue mPressureDrop;

		private CValue mHoldUp;

		private CValue mFlowParameter;

		public CValue FlowParameter => mFlowParameter;

		public CValue HoldUp => mHoldUp;

		public CValue PressureDrop => mPressureDrop;

		public CValue LiquidLoad => mLiquidLoad;

		public CValue FFactor => mFFactor;

		public CValue Capacity => mCapacity;

		private void ClassInitialize()
		{
			mCapacity = ValueFactory.CreatePercentValue(0.0, Limit.GREATER_ZERO, Limit.CALCULATED, "#0.0", "#0.0", "Capacity__", "Capacity__");
			mFFactor = ValueFactory.CreateFFactorValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "F-factor__", "F-factor__");
			mLiquidLoad = ValueFactory.CreateLiquidLoadValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Liq. load__", "Liq.load__");
			mPressureDrop = ValueFactory.CreatePressureDropValue(0.0, Limit.GREATER_ZERO, Limit.CALCULATED, "#0.00", "#0.00", "Pres. drop__", "Pres. drop__");
			CValue cValue = mPressureDrop;
			cValue.MaxValueToShow = 100.0;
			cValue.MaxExceedString = ">100";
			cValue = null;
			mHoldUp = ValueFactory.CreatePercentValue(0.0, Limit.GREATER_ZERO, 100.0, "#0.0", "#0.0", "Holdup__", "Holdup__");
			mFlowParameter = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Flow parameter__", "Flow parameter__", string.Empty, string.Empty);
		}

		public CFluidResultElement()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mCapacity = null;
			mFFactor = null;
			mLiquidLoad = null;
			mPressureDrop = null;
			mHoldUp = null;
			mFlowParameter = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("Capacity", mCapacity);
			cXmlSerializer.ReadSerializable("FFactor", mFFactor);
			cXmlSerializer.ReadSerializable("LiquidLoad", mLiquidLoad);
			cXmlSerializer.ReadSerializable("PressureDrop", mPressureDrop);
			cXmlSerializer.ReadSerializable("HoldUp", mHoldUp);
			cXmlSerializer.ReadSerializable("FlowParameter", mFlowParameter);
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
			cXmlSerializer.WriteSerializable("Capacity", mCapacity);
			cXmlSerializer.WriteSerializable("FFactor", mFFactor);
			cXmlSerializer.WriteSerializable("LiquidLoad", mLiquidLoad);
			cXmlSerializer.WriteSerializable("PressureDrop", mPressureDrop);
			cXmlSerializer.WriteSerializable("HoldUp", mHoldUp);
			cXmlSerializer.WriteSerializable("FlowParameter", mFlowParameter);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
