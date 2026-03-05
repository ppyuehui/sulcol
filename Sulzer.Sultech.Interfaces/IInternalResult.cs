using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public class IInternalResult : ISerializable, _IInternalResult
	{
		private CValue mHeight;

		private CValue mWeight;

		private CValue mCostFactor;

		public CValue Height => mHeight;

		public CValue Weight => mWeight;

		public CValue CostFactor => mCostFactor;

		private void ClassInitialize()
		{
			mHeight = ValueFactory.CreateHeigthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Internal", "Internal");
			mWeight = ValueFactory.CreateWeightValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Internal", "Internal");
			mCostFactor = ValueFactory.CreateDimensionlessValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Cost factor", "Cost factor");
		}

		public IInternalResult()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mHeight = null;
			mWeight = null;
			mCostFactor = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		private void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("Height", mHeight);
			cXmlSerializer.ReadSerializable("Weight", mWeight);
			cXmlSerializer.ReadSerializable("CostFactor", mCostFactor);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		private void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("Height", mHeight);
			cXmlSerializer.WriteSerializable("Weight", mWeight);
			cXmlSerializer.WriteSerializable("CostFactor", mCostFactor);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
