using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CPackingResult : ISerializable
	{
		private CResultCasePacking mDesign;

		private CResultCasePacking mMin;

		private CResultCasePacking mMax;

		private CValue mWeight;

		public CResultCasePacking ResCase
		{
			get
			{
				CResultCasePacking result = null;
				switch (aCase)
				{
				case CSection.eCase.ecDesign:
					result = DESIGN;
					break;
				case CSection.eCase.ecMin:
					result = MIN;
					break;
				case CSection.eCase.ecMax:
					result = MAX;
					break;
				}
				return result;
			}
			set
			{
				switch (aCase)
				{
				case CSection.eCase.ecDesign:
					DESIGN = value;
					break;
				case CSection.eCase.ecMin:
					MIN = value;
					break;
				case CSection.eCase.ecMax:
					MAX = value;
					break;
				}
			}
		}

		public CValue Weight => mWeight;

		private CResultCasePacking MAX
		{
			get
			{
				return mMax;
			}
			set
			{
				mMax = value;
			}
		}

		private CResultCasePacking MIN
		{
			get
			{
				return mMin;
			}
			set
			{
				mMin = value;
			}
		}

		private CResultCasePacking DESIGN
		{
			get
			{
				return mDesign;
			}
			set
			{
				mDesign = value;
			}
		}

		public CPackingResult Clone()
		{
			CXmlSerializer cXmlSerializer = new CXmlSerializer();
			cXmlSerializer.InitForClone();
			Serialize(cXmlSerializer);
			CPackingResult cPackingResult = new CPackingResult();
			cPackingResult.Deserialize(cXmlSerializer);
			return cPackingResult;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("Design", mDesign);
			cXmlSerializer.ReadSerializable("Min", mMin);
			cXmlSerializer.ReadSerializable("Max", mMax);
			cXmlSerializer.ReadSerializable("Weight", mWeight);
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
			cXmlSerializer.WriteSerializable("Design", mDesign);
			cXmlSerializer.WriteSerializable("Min", mMin);
			cXmlSerializer.WriteSerializable("Max", mMax);
			cXmlSerializer.WriteSerializable("Weight", mWeight);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mWeight = ValueFactory.CreateWeightValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Packing", "Packing");
			mDesign = new CResultCasePacking();
			mMin = new CResultCasePacking();
			mMax = new CResultCasePacking();
		}

		public CPackingResult()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mWeight = null;
			mDesign = null;
			mMin = null;
			mMax = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
