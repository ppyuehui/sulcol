using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CDistributorResult : _IInternalResult, ISerializable
	{
		private _IInternalResult mBase;

		private CValue mHoleDiameter;

		private CValue mHoleDensity;

		private CValue mHoldUp;

		private CValue mHK;

		private CValue mAK;

		private CValue mAAK;

		private CValue mLmaxAbs;

		private CValue mLminAbs;

		private CValue mLSLAbs;

		private CValue mNoOfNozzlesPerArea;

		private CIntegerValue mNumberOfBeams;

		private CValue mBeamHeight;

		private CStringValue mBeamType;

		private CValue mDp;

		private CBoolValue mHasDropPipes;

		private CValue mDiamPipe;

		private CValue mDiamSidePipes;

		private CIntegerValue mNumberOfPipes;

		public CValue DiamPipe => mDiamPipe;

		public CValue DiamSidePipes => mDiamSidePipes;

		public CIntegerValue NumberOfPipes => mNumberOfPipes;

		public CIntegerValue NumberOfBeams => mNumberOfBeams;

		public CValue BeamHeight => mBeamHeight;

		public CStringValue BeamType => mBeamType;

		public CValue Dp => mDp;

		public CBoolValue HasDropPipes => mHasDropPipes;

		public CValue AAK => mAAK;

		public CValue AK => mAK;

		public CValue HK => mHK;

		public CValue HoldUp => mHoldUp;

		public CValue HoleDiameter => mHoleDiameter;

		public CValue HoleDensityForVRD => mHoleDensity;

		public CValue NoOfNozzlesPerArea => mNoOfNozzlesPerArea;

		public CValue LminAbs => mLminAbs;

		public CValue LmaxAbs => mLmaxAbs;

		public CValue LSLAbs => mLSLAbs;

		private CValue IInternalResult_CostFactor => mBase.CostFactor;

		private CValue IInternalResult_Height => mBase.Height;

		private CValue IInternalResult_Weight => mBase.Weight;

		public CDistributorResult()
		{
			mBase = new IInternalResult();
			mHoleDiameter = ValueFactory.CreateDiameterValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.00", "Hole", "Hole");
			mHoleDensity = ValueFactory.CreateNumberPerAreaValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.00", "# nozzle", "# nozzle");
			mHoleDensity.WarnConstraintValueMinUs = 0.083612735999999993;
			mHoleDensity.WarnConstraintValueMaxUs = 0.13935456;
			mHoldUp = ValueFactory.CreateVolumeValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Holdup", "Holdup");
			mHK = ValueFactory.CreateLengthValue();
			mAK = ValueFactory.CreateLengthValue();
			mAAK = ValueFactory.CreateLengthValue();
			mDiamPipe = ValueFactory.CreateDiameterValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Pipe", "Pipe");
			mDiamSidePipes = ValueFactory.CreateDiameterValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Side pipe", "Side pipe");
			mBeamHeight = ValueFactory.CreateHeigthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Hole", "Hole");
			mDp = ValueFactory.CreatePressureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Pressure difference__", "Pressure difference__");
			mNoOfNozzlesPerArea = ValueFactory.CreateNumberPerAreaValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Number of nozzles per square feet", "Number of nozzles per square meter");
			mLminAbs = ValueFactory.CreateVolumetricFlowrateLiquidValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mLmaxAbs = ValueFactory.CreateVolumetricFlowrateLiquidValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mLSLAbs = ValueFactory.CreateVolumetricFlowrateLiquidValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mNumberOfBeams = new CIntegerValue();
			mNumberOfPipes = new CIntegerValue();
			mBeamType = new CStringValue();
			mHasDropPipes = new CBoolValue();
		}

		protected override void Finalize()
		{
			mHoleDiameter = null;
			mHoleDensity = null;
			mHoldUp = null;
			mHK = null;
			mAK = null;
			mAAK = null;
			mDiamPipe = null;
			mDiamSidePipes = null;
			mBeamHeight = null;
			mDp = null;
			mNumberOfBeams = null;
			mNumberOfPipes = null;
			mBeamType = null;
			mHasDropPipes = null;
			mNoOfNozzlesPerArea = null;
			mLminAbs = null;
			mLmaxAbs = null;
			mLSLAbs = null;
			mBase = null;
			base.Finalize();
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mHoleDiameter);
			collection.Add(mHoleDensity);
			collection.Add(mHoldUp);
			collection.Add(mHK);
			collection.Add(mAK);
			collection.Add(mAAK);
			collection.Add(mDiamPipe);
			collection.Add(mDiamSidePipes);
			collection.Add(mBeamHeight);
			collection.Add(mDp);
			collection.Add(mNoOfNozzlesPerArea);
			collection.Add(mLminAbs);
			collection.Add(mLmaxAbs);
			collection.Add(mLSLAbs);
			return collection;
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("HoleDiameter", mHoleDiameter);
			cXmlSerializer.WriteSerializable("HoleDensityVKR", mHoleDensity);
			cXmlSerializer.WriteSerializable("HoldUp", mHoldUp);
			cXmlSerializer.WriteSerializable("HK", mHK);
			cXmlSerializer.WriteSerializable("AK", mAK);
			cXmlSerializer.WriteSerializable("AAK", mAAK);
			cXmlSerializer.WriteSerializable("DiamPipe", mDiamPipe);
			cXmlSerializer.WriteSerializable("DiamSidePipes", mDiamSidePipes);
			cXmlSerializer.WriteSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.WriteSerializable("Dp", mDp);
			cXmlSerializer.WriteSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.WriteSerializable("NumberOfPipes", mNumberOfPipes);
			cXmlSerializer.WriteSerializable("BeamType", mBeamType);
			cXmlSerializer.WriteSerializable("HasDropPipes", mHasDropPipes);
			cXmlSerializer.WriteSerializable("NoOfNozzlesPerArea", mNoOfNozzlesPerArea);
			cXmlSerializer.WriteSerializable("LminAbs", mLminAbs);
			cXmlSerializer.WriteSerializable("LmaxAbs", mLmaxAbs);
			cXmlSerializer.WriteSerializable("LSLAbs", mLSLAbs);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("HoleDiameter", mHoleDiameter);
			cXmlSerializer.ReadSerializable("HoleDensityVKR", mHoleDensity);
			cXmlSerializer.ReadSerializable("HoldUp", mHoldUp);
			cXmlSerializer.ReadSerializable("HK", mHK);
			cXmlSerializer.ReadSerializable("AK", mAK);
			cXmlSerializer.ReadSerializable("AAK", mAAK);
			cXmlSerializer.ReadSerializable("DiamPipe", mDiamPipe);
			cXmlSerializer.ReadSerializable("DiamSidePipes", mDiamSidePipes);
			cXmlSerializer.ReadSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.ReadSerializable("Dp", mDp);
			cXmlSerializer.ReadSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.ReadSerializable("NumberOfPipes", mNumberOfPipes);
			cXmlSerializer.ReadSerializable("BeamType", mBeamType);
			cXmlSerializer.ReadSerializable("HasDropPipes", mHasDropPipes);
			cXmlSerializer.ReadSerializable("NoOfNozzlesPerArea", mNoOfNozzlesPerArea);
			cXmlSerializer.ReadSerializable("LminAbs", mLminAbs);
			cXmlSerializer.ReadSerializable("LmaxAbs", mLmaxAbs);
			cXmlSerializer.ReadSerializable("LSLAbs", mLSLAbs);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}
	}
}
