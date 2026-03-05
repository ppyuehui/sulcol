using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CPumparound : ISerializable
	{
		private CValue mGasTopTemperature;

		private CValue mGasBottomTemperature;

		private CValue mLiquidTopTemperature;

		private CValue mLiquidBottomTemperature;

		private CValue mDuty;

		private CIntegerValue mTopSectionNumber;

		private CIntegerValue mBottomSectionNumber;

		public string Id;

		public CValue GasTopTemperature => mGasTopTemperature;

		public CValue GasBottomTemperature => mGasBottomTemperature;

		public CValue LiquidTopTemperature => mLiquidTopTemperature;

		public CValue LiquidBottomTemperature => mLiquidBottomTemperature;

		public CValue Duty => mDuty;

		public CIntegerValue TopSectionNumber => mTopSectionNumber;

		public CIntegerValue BottomSectionNumber => mBottomSectionNumber;

		private void ClassInitialize()
		{
			mGasTopTemperature = ValueFactory.CreateTemperatureValue();
			mGasBottomTemperature = ValueFactory.CreateTemperatureValue();
			mLiquidTopTemperature = ValueFactory.CreateTemperatureValue();
			mLiquidBottomTemperature = ValueFactory.CreateTemperatureValue();
			mDuty = ValueFactory.CreatePowerValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0");
			mTopSectionNumber = new CIntegerValue();
			mBottomSectionNumber = new CIntegerValue();
			SetDefaultValues();
		}

		public CPumparound()
		{
			ClassInitialize();
		}

		private void SetDefaultValues()
		{
			mGasTopTemperature.SI = 100.0;
			mGasBottomTemperature.SI = 120.0;
			mLiquidTopTemperature.SI = 80.0;
			mLiquidBottomTemperature.SI = 100.0;
			mDuty.SI = 1000.0;
			mTopSectionNumber.set_RawValue(aForceThrough: false, (short)1);
			mBottomSectionNumber.set_RawValue(aForceThrough: false, (short)1);
		}

		private void ClassTerminate()
		{
			mGasTopTemperature = null;
			mGasBottomTemperature = null;
			mLiquidTopTemperature = null;
			mLiquidBottomTemperature = null;
			mDuty = null;
			mTopSectionNumber = null;
			mBottomSectionNumber = null;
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
			Id = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			cXmlSerializer.ReadSerializable("GasTopTemperature", mGasTopTemperature);
			cXmlSerializer.ReadSerializable("GasBottomTemperature", mGasBottomTemperature);
			cXmlSerializer.ReadSerializable("LiquidTopTemperature", mLiquidTopTemperature);
			cXmlSerializer.ReadSerializable("LiquidBottomTemperature", mLiquidBottomTemperature);
			cXmlSerializer.ReadSerializable("Duty", mDuty);
			cXmlSerializer.ReadSerializable("TopSectionNumber", mTopSectionNumber);
			cXmlSerializer.ReadSerializable("BottomSectionNumber", mBottomSectionNumber);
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
			cXmlSerializer.WriteField("Id", Id);
			cXmlSerializer.WriteSerializable("GasTopTemperature", mGasTopTemperature);
			cXmlSerializer.WriteSerializable("GasBottomTemperature", mGasBottomTemperature);
			cXmlSerializer.WriteSerializable("LiquidTopTemperature", mLiquidTopTemperature);
			cXmlSerializer.WriteSerializable("LiquidBottomTemperature", mLiquidBottomTemperature);
			cXmlSerializer.WriteSerializable("Duty", mDuty);
			cXmlSerializer.WriteSerializable("TopSectionNumber", mTopSectionNumber);
			cXmlSerializer.WriteSerializable("BottomSectionNumber", mBottomSectionNumber);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
