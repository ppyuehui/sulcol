using Sulzer.Sultech.Graph;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public abstract class InternalBase : ISerializable
	{
		public enum eInternalType
		{
			itDistributor,
			itCollector,
			itSupport,
			itManhole,
			itFeedGas,
			itFeedLiquid,
			itDrawoffGas,
			itDrawoffLiquid
		}

		private CStringValue mInternalType;

		private CStringValue mMaterial;

		private CBoolValue mSupply;

		private CSection mSection;

		private CSketchInfo mSketchInfo;

		public virtual CSketchInfo SketchInfo => mSketchInfo;

		public virtual CStringValue InternalType => mInternalType;

		public virtual CStringValue Material => mMaterial;

		public virtual CBoolValue Supply => mSupply;

		public virtual CSection Section
		{
			get
			{
				return mSection;
			}
			set
			{
				mSection = value;
			}
		}

		public abstract eInternalType GetInternalType();

		public void Init(CSection aSection)
		{
			mSection = aSection;
		}

		public InternalBase()
		{
			mInternalType = new CStringValue();
			mMaterial = new CStringValue();
			mSupply = new CBoolValue();
			mSketchInfo = new CSketchInfo();
			mInternalType.RawValue = "NONE";
			mSupply.RawValue = true;
		}

		protected override void Finalize()
		{
			mInternalType = null;
			mMaterial = null;
			mSupply = null;
			mSketchInfo = null;
			base.Finalize();
		}

		public virtual void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("InternalType", mInternalType);
			cXmlSerializer.ReadSerializable("Material", mMaterial);
			cXmlSerializer.ReadSerializable("Supply", mSupply);
			cXmlSerializer.ReadSerializable("SketchInfo", mSketchInfo);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public virtual void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("InternalType", mInternalType);
			cXmlSerializer.WriteSerializable("Material", mMaterial);
			cXmlSerializer.WriteSerializable("Supply", mSupply);
			cXmlSerializer.WriteSerializable("SketchInfo", mSketchInfo);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
