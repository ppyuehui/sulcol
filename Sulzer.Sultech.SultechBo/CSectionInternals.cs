using System.Collections.Generic;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CSectionInternals : ISerializable
	{
		private Dictionary<string, object> mInternals;

		private Dictionary<string, object> mInternalResults;

		private CSketchInfo mReserveHeightSketchInfo;

		private CSketchInfo mManholeConeSketchInfo;

		private CSketchInfo mStraightLineSketchInfo;

		private CSketchInfo mFlanschSketchInfo;

		private CSketchInfo mConicalSegmentSketchInfo;

		private CSketchInfo mOrientationGuideSketchInfo;

		private CSketchInfo mOrientationGuide2SketchInfo;

		private CValue mFeedDistanceE_G;

		private CValue mFeedDistanceG_E;

		private CValue mDrawoffDistanceE_G;

		private CValue mDrawoffDistanceG_E;

		public CValue FeedDistanceE_G => mFeedDistanceE_G;

		public CValue FeedDistanceG_E => mFeedDistanceG_E;

		public CValue DrawoffDistanceE_G => mDrawoffDistanceE_G;

		public CValue DrawoffDistanceG_E => mDrawoffDistanceG_E;

		public Dictionary<string, object> Internals => mInternals;

		public Dictionary<string, object> InternalResults => mInternalResults;

		public CSketchInfo FlanschSketchInfo => mFlanschSketchInfo;

		public CSketchInfo ManholeConeSketchInfo => mManholeConeSketchInfo;

		public CSketchInfo StraightLineSketchInfo => mStraightLineSketchInfo;

		public CSketchInfo OrientationGuideSketchInfo => mOrientationGuideSketchInfo;

		public CSketchInfo OrientationGuide2SketchInfo => mOrientationGuide2SketchInfo;

		public CSketchInfo ConicalSegmentSketchInfo => mConicalSegmentSketchInfo;

		public CSketchInfo ReserveHeightSketchInfo => mReserveHeightSketchInfo;

		public void AddInternal(InternalBase aInternal)
		{
			if (mInternals.ContainsKey(Conversions.ToString((int)aInternal.GetInternalType())))
			{
				Interaction.MsgBox("Internal allready exists.");
				return;
			}
			mInternals.Add(Conversions.ToString((int)aInternal.GetInternalType()), aInternal);
			AddInternalResults();
		}

		private void AddInternalResults()
		{
			if (!mInternalResults.ContainsKey(Conversions.ToString(0)))
			{
				mInternalResults.Add(Conversions.ToString(0), new CDistributorResult());
			}
			if (!mInternalResults.ContainsKey(Conversions.ToString(1)))
			{
				mInternalResults.Add(Conversions.ToString(1), new CCollectorResult());
			}
			if (!mInternalResults.ContainsKey(Conversions.ToString(2)))
			{
				mInternalResults.Add(Conversions.ToString(2), new CSupportResult());
			}
		}

		public void RemoveInternal(InternalBase.eInternalType aInternalType)
		{
			if (!mInternals.ContainsKey(Conversions.ToString((int)aInternalType)))
			{
				Interaction.MsgBox("Internal not in packing - cannot remove!");
			}
			else
			{
				mInternals.Remove(Conversions.ToString((int)aInternalType));
			}
		}

		private void ClassInitialize()
		{
			mInternals = new Dictionary<string, object>();
			mInternalResults = new Dictionary<string, object>();
			mReserveHeightSketchInfo = new CSketchInfo();
			mStraightLineSketchInfo = new CSketchInfo();
			mOrientationGuideSketchInfo = new CSketchInfo();
			mConicalSegmentSketchInfo = new CSketchInfo();
			mOrientationGuide2SketchInfo = new CSketchInfo();
			mManholeConeSketchInfo = new CSketchInfo();
			mFlanschSketchInfo = new CSketchInfo();
			mFeedDistanceE_G = ValueFactory.CreateLengthInMeterValue();
			mFeedDistanceG_E = ValueFactory.CreateLengthInMeterValue();
			mDrawoffDistanceE_G = ValueFactory.CreateLengthInMeterValue();
			mDrawoffDistanceG_E = ValueFactory.CreateLengthInMeterValue();
		}

		public CSectionInternals()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mInternals = null;
			mInternalResults = null;
			mReserveHeightSketchInfo = null;
			mStraightLineSketchInfo = null;
			mOrientationGuideSketchInfo = null;
			mConicalSegmentSketchInfo = null;
			mOrientationGuide2SketchInfo = null;
			mManholeConeSketchInfo = null;
			mFlanschSketchInfo = null;
			mFeedDistanceE_G = null;
			mFeedDistanceG_E = null;
			mDrawoffDistanceE_G = null;
			mDrawoffDistanceG_E = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteDictionary("Internals", mInternals);
			cXmlSerializer.WriteDictionary("InternalResults", mInternalResults);
			cXmlSerializer.WriteSerializable("ReserveHeightSketchInfo", mReserveHeightSketchInfo);
			cXmlSerializer.WriteSerializable("StraightLineSketchInfo", mStraightLineSketchInfo);
			cXmlSerializer.WriteSerializable("OrientationGuideSketchInfo", mOrientationGuideSketchInfo);
			cXmlSerializer.WriteSerializable("OrientationGuide2SketchInfo", mOrientationGuide2SketchInfo);
			cXmlSerializer.WriteSerializable("ConicalSegmentSketchInfo", mConicalSegmentSketchInfo);
			cXmlSerializer.WriteSerializable("ManholeConeSketchInfo", mManholeConeSketchInfo);
			cXmlSerializer.WriteSerializable("FlanschSketchInfo", mFlanschSketchInfo);
			cXmlSerializer.WriteSerializable("FeedDistanceE_G", mFeedDistanceE_G);
			cXmlSerializer.WriteSerializable("FeedDistanceG_E", mFeedDistanceG_E);
			cXmlSerializer.WriteSerializable("DrawoffDistanceE_G", mDrawoffDistanceE_G);
			cXmlSerializer.WriteSerializable("DrawoffDistanceG_E", mDrawoffDistanceG_E);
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
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadDictionary("Internals", mInternals);
			cXmlSerializer.ReadDictionary("InternalResults", mInternalResults);
			if (mInternalResults.Count == 0)
			{
				AddInternalResults();
			}
			cXmlSerializer.ReadSerializable("ReserveHeightSketchInfo", mReserveHeightSketchInfo);
			cXmlSerializer.ReadSerializable("StraightLineSketchInfo", mStraightLineSketchInfo);
			cXmlSerializer.ReadSerializable("OrientationGuideSketchInfo", mOrientationGuideSketchInfo);
			cXmlSerializer.ReadSerializable("OrientationGuide2SketchInfo", mOrientationGuide2SketchInfo);
			cXmlSerializer.ReadSerializable("ConicalSegmentSketchInfo", mConicalSegmentSketchInfo);
			cXmlSerializer.ReadSerializable("ManholeConeSketchInfo", mManholeConeSketchInfo);
			cXmlSerializer.ReadSerializable("FlanschSketchInfo", mFlanschSketchInfo);
			cXmlSerializer.ReadSerializable("FeedDistanceE_G", mFeedDistanceE_G);
			cXmlSerializer.ReadSerializable("FeedDistanceG_E", mFeedDistanceG_E);
			cXmlSerializer.ReadSerializable("DrawoffDistanceE_G", mDrawoffDistanceE_G);
			cXmlSerializer.ReadSerializable("DrawoffDistanceG_E", mDrawoffDistanceG_E);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}
	}
}
