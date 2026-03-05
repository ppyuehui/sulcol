using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CDistributor : InternalBase
	{
		private CStringValue mQuality;

		private CValue mDripPointDensity;

		private CValue mLSL;

		private CBoolValue mDirty;

		private CValue mLmax;

		private CValue mLmin;

		private CIntegerValue mNoOfMC;

		private double mFootHeight;

		private CValue mFreeAreaInPercent;

		private CStringValue mDesign;

		private CBoolValue mHasMixingSystem;

		private CBoolValue mFoamingSystem;

		private CValue mHeight1;

		private CValue mHeight2;

		private CValue mHeightOverPacking;

		private CValue mOverlap;

		private CValue mNozzleType;

		private CBoolValue mDesigned;

		private CBoolValue mFalseDC;

		public CValue Height1 => mHeight1;

		public CValue Height2 => mHeight2;

		public CValue HeightOverPacking => mHeightOverPacking;

		public CValue Overlap => mOverlap;

		public CValue NozzleType => mNozzleType;

		public CBoolValue FoamingSystem => mFoamingSystem;

		public CBoolValue HasMixingSystem => mHasMixingSystem;

		public CStringValue Design => mDesign;

		public CValue FreeAreaInPercent => mFreeAreaInPercent;

		public double FootHeight
		{
			get
			{
				return mFootHeight;
			}
			set
			{
				mFootHeight = value;
			}
		}

		public CValue DripPointDensity => mDripPointDensity;

		public CValue Lmax => mLmax;

		public CValue Lmin => mLmin;

		public CValue Lsl => mLSL;

		public CBoolValue Dirty => mDirty;

		public CIntegerValue NoOfMC => mNoOfMC;

		public CStringValue Quality => mQuality;

		public CBoolValue Designed
		{
			get
			{
				return mDesigned;
			}
			set
			{
				mDesigned = value;
			}
		}

		public CBoolValue FalseDC
		{
			get
			{
				return mFalseDC;
			}
			set
			{
				mFalseDC = value;
			}
		}

		private string TypeCode
		{
			get
			{
				string text = Material.RawValue;
				if (Operators.CompareString(text, "Graphite", TextCompare: false) == 0)
				{
					text = "GRAPH";
				}
				string text2 = InternalType.RawValue;
				if (Operators.CompareString(text2, "VRD", TextCompare: false) == 0)
				{
					text2 = "VRDL";
				}
				switch (text)
				{
				case "PP":
				case "PVC":
				case "GRP":
					text2 = text2 + "/" + text;
					break;
				case "PVDF":
					text2 += text;
					break;
				}
				return text2;
			}
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mDripPointDensity);
			collection.Add(mLSL);
			collection.Add(mLmin);
			collection.Add(mLmax);
			collection.Add(mFreeAreaInPercent);
			collection.Add(mNozzleType);
			collection.Add(mOverlap);
			collection.Add(mHeightOverPacking);
			collection.Add(mHeight1);
			collection.Add(mHeight2);
			return collection;
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("DripPointDensity", mDripPointDensity);
			cXmlSerializer.WriteSerializable("LSL", mLSL);
			cXmlSerializer.WriteSerializable("Lmax", mLmax);
			cXmlSerializer.WriteSerializable("Lmin", mLmin);
			cXmlSerializer.WriteSerializable("NoOfMC", mNoOfMC);
			cXmlSerializer.WriteSerializable("FreeAreaInPercent", mFreeAreaInPercent);
			cXmlSerializer.WriteSerializable("Quality", mQuality);
			cXmlSerializer.WriteSerializable("Design", mDesign);
			cXmlSerializer.WriteSerializable("HasMixingSystem", mHasMixingSystem);
			cXmlSerializer.WriteSerializable("Overlap", mOverlap);
			cXmlSerializer.WriteSerializable("NozzleType", mNozzleType);
			cXmlSerializer.WriteSerializable("HeightOverPacking", mHeightOverPacking);
			cXmlSerializer.WriteSerializable("Height1", mHeight1);
			cXmlSerializer.WriteSerializable("Height2", mHeight2);
			cXmlSerializer.WriteSerializable("FoamingSystem", mFoamingSystem);
			cXmlSerializer.WriteSerializable("Dirty", mDirty);
			cXmlSerializer.WriteSerializable("Designed", mDesigned);
			cXmlSerializer.WriteSerializable("FalseDC", mFalseDC);
			cXmlSerializer.WriteField("TypeCode", TypeCode);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("DripPointDensity", mDripPointDensity);
			cXmlSerializer.ReadSerializable("LSL", mLSL);
			cXmlSerializer.ReadSerializable("Lmax", mLmax);
			cXmlSerializer.ReadSerializable("Lmin", mLmin);
			cXmlSerializer.ReadSerializable("NoOfMC", mNoOfMC);
			cXmlSerializer.ReadSerializable("FreeAreaInPercent", mFreeAreaInPercent);
			cXmlSerializer.ReadSerializable("Quality", mQuality);
			cXmlSerializer.ReadSerializable("Design", mDesign);
			cXmlSerializer.ReadSerializable("HasMixingSystem", mHasMixingSystem);
			cXmlSerializer.ReadSerializable("Overlap", mOverlap);
			cXmlSerializer.ReadSerializable("NozzleType", mNozzleType);
			cXmlSerializer.ReadSerializable("HeightOverPacking", mHeightOverPacking);
			cXmlSerializer.ReadSerializable("Height1", mHeight1);
			cXmlSerializer.ReadSerializable("Height2", mHeight2);
			cXmlSerializer.ReadSerializable("FoamingSystem", mFoamingSystem);
			cXmlSerializer.ReadSerializable("Dirty", mDirty);
			cXmlSerializer.ReadSerializable("Designed", mDesigned);
			cXmlSerializer.ReadSerializable("FalseDC", mFalseDC);
			cXmlSerializer = null;
		}

		private void SetDefaultValues()
		{
			Material.RawValue = "1.4301";
			mFreeAreaInPercent.SI = 15.0;
			mHeightOverPacking.SI = 0.5;
			mHeight1.SI = 160.0;
			mHeight2.SI = 260.0;
			mLSL.SI = 80.0;
			mLmin.SI = 60.0;
			mLmax.SI = 120.0;
		}

		public CDistributor()
		{
			mDripPointDensity = ValueFactory.CreateNumberPerAreaValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0", "Drip point density__", "Drip point density__");
			mLSL = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "LSL__", "LSL__");
			mLmax = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Lmax__", "Lmax__");
			mLmin = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Lmin__", "Lmin__");
			mFreeAreaInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Free area__", "Free area__");
			mOverlap = ValueFactory.CreateDimensionlessValue(1.0);
			mNozzleType = ValueFactory.CreateDegreeValue(90.0);
			mHeightOverPacking = ValueFactory.CreateLengthInMeterValue(1.64, 0.0, 6.56, "#0.0", "#0.0", "Height over section__", "Height over section__");
			mHeight1 = ValueFactory.CreateHeigthValue(6.3, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Height 1__", "Height 1__");
			mHeight2 = ValueFactory.CreateHeigthValue(10.24, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Height 2__", "Height 2__");
			mNoOfMC = new CIntegerValue();
			mFoamingSystem = new CBoolValue();
			mQuality = new CStringValue();
			mDesign = new CStringValue();
			mHasMixingSystem = new CBoolValue();
			mDirty = new CBoolValue();
			mDesigned = new CBoolValue();
			mFalseDC = new CBoolValue();
			SetDefaultValues();
		}

		protected override void Finalize()
		{
			mDripPointDensity = null;
			mLSL = null;
			mLmin = null;
			mLmax = null;
			mNoOfMC = null;
			mFreeAreaInPercent = null;
			mQuality = null;
			mDesign = null;
			mHasMixingSystem = null;
			mFoamingSystem = null;
			mNozzleType = null;
			mOverlap = null;
			mHeightOverPacking = null;
			mHeight1 = null;
			mHeight2 = null;
			mFoamingSystem = null;
			mDirty = null;
			base.Finalize();
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itDistributor;
		}
	}
}
