using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CManhole : InternalBase, IColumnElement
	{
		private IColumnElement mColumnElementBase;

		private CValue mManholeDiameter;

		public string Id;

		public CValue ManholeDiameter => mManholeDiameter;

		public string Name
		{
			get
			{
				return mColumnElementBase.Name;
			}
			set
			{
				mColumnElementBase.Name = value;
			}
		}

		public CValue Position => mColumnElementBase.Position;

		public string Remark
		{
			get
			{
				return mColumnElementBase.Remark;
			}
			set
			{
				mColumnElementBase.Remark = value;
			}
		}

		public CValue Size => mColumnElementBase.Size;

		public short SectionNumber
		{
			get
			{
				return mColumnElementBase.SectionNumber;
			}
			set
			{
				mColumnElementBase.SectionNumber = value;
			}
		}

		public override CSketchInfo SketchInfo => base.SketchInfo;

		public bool Visible
		{
			get
			{
				return mColumnElementBase.Visible;
			}
			set
			{
				mColumnElementBase.Visible = value;
			}
		}

		private void ClassInitialize()
		{
			mManholeDiameter = ValueFactory.CreateDiameterValue(23.62, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Manhole", "Manhole");
		}

		public CManhole()
		{
			mColumnElementBase = new ColumnElement();
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mColumnElementBase = null;
			mManholeDiameter = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			mColumnElementBase.Serialize(aXmlSerializer);
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("ManholeDiameter", mManholeDiameter);
			cXmlSerializer.WriteField("Id", Id);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			mColumnElementBase.Deserialize(aXmlSerializer);
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("ManholeDiameter", mManholeDiameter);
			Id = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itManhole;
		}
	}
}
