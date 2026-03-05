using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CPackingCatalystProperties : ISerializable
	{
		private CValue mSize;

		private CValue mPorosity;

		public CValue Size => mSize;

		public CValue Porosity => mPorosity;

		private void ClassInitialize()
		{
			mSize = ValueFactory.CreateLengthValue(1.0, 0.0, 0.3937, "#0.0", "#0.0", "__", "__");
			mPorosity = ValueFactory.CreateDimensionlessValue(0.4, 0.0, 1.0, "#0.0", "#0.0", "__", "__");
			SetDefaultValues();
		}

		public CPackingCatalystProperties()
		{
			ClassInitialize();
		}

		private void SetDefaultValues()
		{
			mSize.SI = 1.0;
			mPorosity.SI = 0.4;
		}

		private void ClassTerminate()
		{
			mSize = null;
			mPorosity = null;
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
			cXmlSerializer.ReadSerializable("Size", mSize);
			cXmlSerializer.ReadSerializable("Porosity", mPorosity);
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
			cXmlSerializer.WriteSerializable("Size", mSize);
			cXmlSerializer.WriteSerializable("Porosity", mPorosity);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
