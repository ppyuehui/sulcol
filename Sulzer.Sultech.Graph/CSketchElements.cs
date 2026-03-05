using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	public class CSketchElements : ISerializable
	{
		private CSketchInfo mHead;

		private CSketchInfo mSump;

		private CSketchInfo mFoot;

		private CSketchInfo mTop;

		private CValue mDiamBottomNozzle;

		private CValue mDiamTopNozzle;

		public CValue DiamBottomNozzle => mDiamBottomNozzle;

		public CValue DiamTopNozzle => mDiamTopNozzle;

		public CSketchInfo Top => mTop;

		public CSketchInfo Sump => mSump;

		public CSketchInfo Head => mHead;

		public CSketchInfo Foot => mFoot;

		public CSketchElements()
		{
			ClassInitialize();
		}

		private void ClassInitialize()
		{
			mSump = new CSketchInfo();
			mHead = new CSketchInfo();
			mFoot = new CSketchInfo();
			mTop = new CSketchInfo();
			mDiamBottomNozzle = ValueFactory.CreateDiameterValue();
			mDiamTopNozzle = ValueFactory.CreateDiameterValue();
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		private void ClassTerminate()
		{
			mSump = null;
			mHead = null;
			mFoot = null;
			mTop = null;
			mDiamBottomNozzle = null;
			mDiamTopNozzle = null;
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.WriteSerializable("Sump", mSump);
			cXmlSerializer.WriteSerializable("Head", mHead);
			cXmlSerializer.WriteSerializable("Foot", mFoot);
			cXmlSerializer.WriteSerializable("Top", mTop);
			cXmlSerializer.WriteSerializable("DiamBottomNozzle", mDiamBottomNozzle);
			cXmlSerializer.WriteSerializable("DiamTopNozzle", mDiamTopNozzle);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadSerializable("Sump", mSump);
			cXmlSerializer.ReadSerializable("Head", mHead);
			cXmlSerializer.ReadSerializable("Foot", mFoot);
			cXmlSerializer.ReadSerializable("Top", mTop);
			cXmlSerializer.ReadSerializable("DiamBottomNozzle", mDiamBottomNozzle);
			cXmlSerializer.ReadSerializable("DiamTopNozzle", mDiamTopNozzle);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}
	}
}
