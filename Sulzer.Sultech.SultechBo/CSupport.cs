using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CSupport : InternalBase
	{
		private CStringValue mBeamMaterial;

		private CBoolValue mBeamSupply;

		private CValue mLugHeight;

		private CValue mLugWidth;

		private CValue mRingHeight;

		private CValue mRingWidth;

		public CValue LugHeight => mLugHeight;

		public CValue LugWidth => mLugWidth;

		public CValue RingHeight => mRingHeight;

		public CValue RingWidth => mRingWidth;

		public CStringValue BeamMaterial => mBeamMaterial;

		public CBoolValue BeamSupply => mBeamSupply;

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
				switch (text)
				{
				case "PP":
					text2 = text2 + "/" + text;
					break;
				case "PVDF":
					text2 += text;
					break;
				case "GRP":
					if (Operators.CompareString(text2, "TSK", TextCompare: false) == 0)
					{
						text2 = "TSK/GRP";
					}
					else if (Operators.CompareString(text2, "TGK", TextCompare: false) == 0)
					{
						text2 = "TGKGRPL";
					}
					break;
				}
				return text2;
			}
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mLugHeight);
			collection.Add(mLugWidth);
			collection.Add(mRingHeight);
			collection.Add(mRingWidth);
			return collection;
		}

		private void ClassInitialize()
		{
			mBeamMaterial = new CStringValue();
			mBeamSupply = new CBoolValue();
			mLugHeight = ValueFactory.CreateLengthValue();
			mLugWidth = ValueFactory.CreateLengthValue();
			mRingHeight = ValueFactory.CreateLengthValue();
			mRingWidth = ValueFactory.CreateLengthValue();
		}

		public CSupport()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mBeamMaterial = null;
			mBeamSupply = null;
			mLugHeight = null;
			mLugWidth = null;
			mRingHeight = null;
			mRingWidth = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("BeamMaterial", mBeamMaterial);
			cXmlSerializer.WriteSerializable("BeamSupply", mBeamSupply);
			cXmlSerializer.WriteSerializable("LugHeight", mLugHeight);
			cXmlSerializer.WriteSerializable("LugWidth", mLugWidth);
			cXmlSerializer.WriteSerializable("RingHeight", mRingHeight);
			cXmlSerializer.WriteSerializable("RingWidth", mRingWidth);
			cXmlSerializer.WriteField("TypeCode", TypeCode);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("BeamMaterial", mBeamMaterial);
			cXmlSerializer.ReadSerializable("BeamSupply", mBeamSupply);
			cXmlSerializer.ReadSerializable("LugHeight", mLugHeight);
			cXmlSerializer.ReadSerializable("LugWidth", mLugWidth);
			cXmlSerializer.ReadSerializable("RingHeight", mRingHeight);
			cXmlSerializer.ReadSerializable("RingWidth", mRingWidth);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itSupport;
		}
	}
}
