using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CCollectorResult : _IInternalResult, ISerializable
	{
		private CValue mHoldUp;

		private CValue mDp;

		private CValue mBKaf;

		private CValue mNKaSkf;

		private CValue mBLamf;

		private CValue mHLamf;

		private CValue mHGLamf;

		private CValue mDWLamf;

		private CValue mRtBTf;

		private CValue mRtSTf;

		private CValue mRtHtTf;

		private CValue mRtHtTsk;

		private CValue mLamWeirHeight;

		private CValue mDischargeConduitHeight;

		private CValue mChimneyHeight;

		private _IInternalResult mBase;

		public CValue HoldUp => mHoldUp;

		public CValue Dp => mDp;

		public CValue ChimneyHeight => mChimneyHeight;

		public CValue BKaf => mBKaf;

		public CValue NKaSkf => mNKaSkf;

		public CValue BLamf => mBLamf;

		public CValue HLamf => mHLamf;

		public CValue HGLamf => mHGLamf;

		public CValue DWLamf => mDWLamf;

		public CValue RtBTf => mRtBTf;

		public CValue RtSTf => mRtSTf;

		public CValue RtHtTf => mRtHtTf;

		public CValue LamWeirHeight => mLamWeirHeight;

		public CValue DischargeConduitHeight => mDischargeConduitHeight;

		public CValue RtHtTsk => mRtHtTsk;

		private CValue IInternalResult_CostFactor => mBase.CostFactor;

		private CValue IInternalResult_Height => mBase.Height;

		private CValue IInternalResult_Weight => mBase.Weight;

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mHoldUp);
			collection.Add(mDp);
			collection.Add(mBKaf);
			collection.Add(mNKaSkf);
			collection.Add(mBLamf);
			collection.Add(mHLamf);
			collection.Add(mHGLamf);
			collection.Add(mDWLamf);
			collection.Add(mRtBTf);
			collection.Add(mRtSTf);
			collection.Add(mRtHtTf);
			collection.Add(mRtHtTsk);
			collection.Add(mLamWeirHeight);
			collection.Add(mDischargeConduitHeight);
			collection.Add(mChimneyHeight);
			return collection;
		}

		public CCollectorResult()
		{
			mBase = new IInternalResult();
			mHoldUp = ValueFactory.CreateVolumeValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Holdup__", "Holdup__");
			mDp = ValueFactory.CreatePressureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Pressure drop__", "Pressure drop__");
			mBKaf = ValueFactory.CreateLengthValue();
			mNKaSkf = ValueFactory.CreateLengthValue();
			mBLamf = ValueFactory.CreateLengthValue();
			mHLamf = ValueFactory.CreateLengthValue();
			mHGLamf = ValueFactory.CreateLengthValue();
			mDWLamf = ValueFactory.CreateLengthValue();
			mRtBTf = ValueFactory.CreateLengthValue();
			mRtSTf = ValueFactory.CreateLengthValue();
			mRtHtTf = ValueFactory.CreateLengthValue();
			mRtHtTsk = ValueFactory.CreateLengthValue();
			mLamWeirHeight = ValueFactory.CreateLengthValue();
			mDischargeConduitHeight = ValueFactory.CreateLengthValue();
			mChimneyHeight = ValueFactory.CreateLengthValue();
		}

		protected override void Finalize()
		{
			mHoldUp = null;
			mDp = null;
			mBKaf = null;
			mNKaSkf = null;
			mBLamf = null;
			mHLamf = null;
			mHGLamf = null;
			mDWLamf = null;
			mRtBTf = null;
			mRtSTf = null;
			mRtHtTf = null;
			mRtHtTsk = null;
			mLamWeirHeight = null;
			mDischargeConduitHeight = null;
			mChimneyHeight = null;
			mBase = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("HoldUp", mHoldUp);
			cXmlSerializer.ReadSerializable("Dp", mDp);
			cXmlSerializer.ReadSerializable("BKaf", mBKaf);
			cXmlSerializer.ReadSerializable("NKaSkf", mNKaSkf);
			cXmlSerializer.ReadSerializable("BLamf", mBLamf);
			cXmlSerializer.ReadSerializable("HLamf", mHLamf);
			cXmlSerializer.ReadSerializable("HGLamf", mHGLamf);
			cXmlSerializer.ReadSerializable("DWLamf", mDWLamf);
			cXmlSerializer.ReadSerializable("RtBTf", mRtBTf);
			cXmlSerializer.ReadSerializable("RtSTf", mRtSTf);
			cXmlSerializer.ReadSerializable("RtHtTf", mRtHtTf);
			cXmlSerializer.ReadSerializable("RtHtTsk", mRtHtTsk);
			cXmlSerializer.ReadSerializable("LamWeirHeight", mLamWeirHeight);
			cXmlSerializer.ReadSerializable("DischargeConduitHeight", mDischargeConduitHeight);
			cXmlSerializer.ReadSerializable("ChimneyHeight", mChimneyHeight);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("HoldUp", mHoldUp);
			cXmlSerializer.WriteSerializable("Dp", mDp);
			cXmlSerializer.WriteSerializable("BKaf", mBKaf);
			cXmlSerializer.WriteSerializable("NKaSkf", mNKaSkf);
			cXmlSerializer.WriteSerializable("BLamf", mBLamf);
			cXmlSerializer.WriteSerializable("HLamf", mHLamf);
			cXmlSerializer.WriteSerializable("HGLamf", mHGLamf);
			cXmlSerializer.WriteSerializable("DWLamf", mDWLamf);
			cXmlSerializer.WriteSerializable("RtBTf", mRtBTf);
			cXmlSerializer.WriteSerializable("RtSTf", mRtSTf);
			cXmlSerializer.WriteSerializable("RtHtTf", mRtHtTf);
			cXmlSerializer.WriteSerializable("RtHtTsk", mRtHtTsk);
			cXmlSerializer.WriteSerializable("LamWeirHeight", mLamWeirHeight);
			cXmlSerializer.WriteSerializable("DischargeConduitHeight", mDischargeConduitHeight);
			cXmlSerializer.WriteSerializable("ChimneyHeight", mChimneyHeight);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
