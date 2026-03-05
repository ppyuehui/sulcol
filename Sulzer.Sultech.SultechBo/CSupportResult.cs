using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CSupportResult : _IInternalResult, ISerializable
	{
		private _IInternalResult mBase;

		private CStringValue mBeamType;

		private CIntegerValue mNumberOfBeams;

		private CValue mBeamHeight;

		private CValue mBeamWeight;

		private CValue mTotalLoad;

		private CValue mMaxLoad;

		public CValue TotalLoad => mTotalLoad;

		public CValue MaxLoad => mMaxLoad;

		public CStringValue BeamType => mBeamType;

		public CIntegerValue NumberOfBeams => mNumberOfBeams;

		public CValue BeamHeight => mBeamHeight;

		public CValue BeamWeight => mBeamWeight;

		private CValue IInternalResult_CostFactor => mBase.CostFactor;

		private CValue IInternalResult_Height => mBase.Height;

		private CValue IInternalResult_Weight => mBase.Weight;

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mBeamHeight);
			collection.Add(mTotalLoad);
			collection.Add(mMaxLoad);
			return collection;
		}

		private void ClassInitialize()
		{
			mBeamHeight = ValueFactory.CreateHeigthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Beam", "Beam");
			mBeamWeight = ValueFactory.CreateWeightValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Weight", "Weight");
			mTotalLoad = ValueFactory.CreateLoadValue();
			mMaxLoad = ValueFactory.CreateLoadValue();
			mNumberOfBeams = new CIntegerValue();
			mBeamType = new CStringValue();
		}

		public CSupportResult()
		{
			mBase = new IInternalResult();
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mBeamHeight = null;
			mBeamWeight = null;
			mNumberOfBeams = null;
			mBeamType = null;
			mBase = null;
			mTotalLoad = null;
			mMaxLoad = null;
			mBase = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.ReadSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.ReadSerializable("BeamType", mBeamType);
			cXmlSerializer.ReadSerializable("Base", mBase);
			cXmlSerializer.ReadSerializable("TotalLoad", mTotalLoad);
			cXmlSerializer.ReadSerializable("MaxLoad", mMaxLoad);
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
			cXmlSerializer.WriteSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.WriteSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.WriteSerializable("BeamType", mBeamType);
			cXmlSerializer.WriteSerializable("Base", mBase);
			cXmlSerializer.WriteSerializable("TotalLoad", mTotalLoad);
			cXmlSerializer.WriteSerializable("MaxLoad", mMaxLoad);
			cXmlSerializer.WriteSerializable("BeamWeight", mBeamWeight);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
