using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CCollector : InternalBase
	{
		private CStringValue mSKType;

		private CValue mResidenceTime;

		private CValue mFreeAreaInPercent;

		private CValue mBeamHeight;

		private CIntegerValue mNumberOfBeams;

		private CStringValue mChimneyHat;

		private CSketchInfo mFeedLiquidCollectorSketchInfo;

		public CStringValue SKType => mSKType;

		public CValue ResidenceTime => mResidenceTime;

		public CValue FreeAreaInPercent => mFreeAreaInPercent;

		public CValue BeamHeight => mBeamHeight;

		public CIntegerValue NumberOfBeams => mNumberOfBeams;

		public CStringValue ChimneyHat => mChimneyHat;

		public CSketchInfo FeedLiquidCollectorSketchInfo => mFeedLiquidCollectorSketchInfo;

		private string TypeCode
		{
			get
			{
				string empty = string.Empty;
				string rawValue = Material.RawValue;
				if (Operators.CompareString(rawValue, "GRP", TextCompare: false) == 0)
				{
					empty += rawValue;
				}
				empty = InternalType.RawValue;
				if (Operators.CompareString(empty, "SKT", TextCompare: false) == 0)
				{
					empty = "SKIT";
				}
				if (Operators.CompareString(empty, "SK", TextCompare: false) == 0)
				{
					empty = ((Operators.CompareString(SKType.RawValue, "I (interm.)", TextCompare: false) != 0) ? "SKH" : "SKI");
				}
				return empty;
			}
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mResidenceTime);
			collection.Add(mFreeAreaInPercent);
			collection.Add(mBeamHeight);
			return collection;
		}

		public CCollector()
		{
			mSKType = new CStringValue();
			mResidenceTime = ValueFactory.CreateTimeValue(5.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Residence", "Residence");
			mFreeAreaInPercent = ValueFactory.CreatePercentValue(15.0, 1.0, 100.0, "#0.000", "#0.000", "Free", "Free");
			mBeamHeight = ValueFactory.CreateHeigthValue();
			mNumberOfBeams = new CIntegerValue();
			mChimneyHat = new CStringValue();
			mFeedLiquidCollectorSketchInfo = new CSketchInfo();
			SetDefaultValues();
		}

		private void SetDefaultValues()
		{
			mSKType.RawValue = "I (interm.)";
			mFreeAreaInPercent.SI = 15.0;
			mBeamHeight.SI = 600.0;
			mChimneyHat.RawValue = "H (V-type)";
			mNumberOfBeams.set_RawValue(aForceThrough: false, (short)1);
		}

		protected override void Finalize()
		{
			mSKType = null;
			mResidenceTime = null;
			mFreeAreaInPercent = null;
			mBeamHeight = null;
			mNumberOfBeams = null;
			mChimneyHat = null;
			mFeedLiquidCollectorSketchInfo = null;
			base.Finalize();
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("SKType", mSKType);
			cXmlSerializer.ReadSerializable("ResidenceTime", mResidenceTime);
			cXmlSerializer.ReadSerializable("FreeAreaInPercent", mFreeAreaInPercent);
			cXmlSerializer.ReadSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.ReadSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.ReadSerializable("ChimneyHat", mChimneyHat);
			cXmlSerializer.ReadSerializable("FeedLiquidCollectorSketchInfo", mFeedLiquidCollectorSketchInfo);
			cXmlSerializer = null;
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("SKType", mSKType);
			cXmlSerializer.WriteSerializable("ResidenceTime", mResidenceTime);
			cXmlSerializer.WriteSerializable("FreeAreaInPercent", mFreeAreaInPercent);
			cXmlSerializer.WriteSerializable("BeamHeight", mBeamHeight);
			cXmlSerializer.WriteSerializable("NumberOfBeams", mNumberOfBeams);
			cXmlSerializer.WriteSerializable("ChimneyHat", mChimneyHat);
			cXmlSerializer.WriteSerializable("FeedLiquidCollectorSketchInfo", mFeedLiquidCollectorSketchInfo);
			cXmlSerializer.WriteField("TypeCode", TypeCode);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itCollector;
		}
	}
}
