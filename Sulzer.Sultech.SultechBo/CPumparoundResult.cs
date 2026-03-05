using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CPumparoundResult : ISerializable
	{
		private CValue mKReq;

		private CValue mKCalc;

		private CValue mKReqPerKCalc;

		private CBoolValue mHeightTooSmall;

		public string Id;

		public CValue KReq => mKReq;

		public CValue KCalc => mKCalc;

		public CValue KReqPerKCalc => mKReqPerKCalc;

		public CBoolValue HeightTooSmall => mHeightTooSmall;

		private void ClassInitialize()
		{
			mKReq = ValueFactory.CreateHeatTransferValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", string.Empty, string.Empty);
			mKCalc = ValueFactory.CreateHeatTransferValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", string.Empty, string.Empty);
			mKReqPerKCalc = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty, string.Empty, string.Empty);
			mHeightTooSmall = new CBoolValue();
		}

		public CPumparoundResult()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mKReq = null;
			mKCalc = null;
			mKReqPerKCalc = null;
			mHeightTooSmall = null;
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
			cXmlSerializer.ReadSerializable("KReq", mKReq);
			cXmlSerializer.ReadSerializable("KCalc", mKCalc);
			cXmlSerializer.ReadSerializable("KReqPerKCalc", mKReqPerKCalc);
			cXmlSerializer.ReadSerializable("HeightTooSmall", mHeightTooSmall);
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
			cXmlSerializer.WriteSerializable("KReq", mKReq);
			cXmlSerializer.WriteSerializable("KCalc", mKCalc);
			cXmlSerializer.WriteSerializable("KReqPerKCalc", mKReqPerKCalc);
			cXmlSerializer.WriteSerializable("HeightTooSmall", mHeightTooSmall);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
