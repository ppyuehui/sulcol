using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFlange : InternalBase, IColumnElement
	{
		private IColumnElement mColumnElementBase;

		public string Id;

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

		public CFlange()
		{
			mColumnElementBase = new ColumnElement();
		}

		protected override void Finalize()
		{
			mColumnElementBase = null;
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			ISerializable serializable = mColumnElementBase;
			serializable.Serialize(aXmlSerializer);
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteField("Id", Id);
			cXmlSerializer = null;
			serializable = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			ISerializable serializable = mColumnElementBase;
			serializable.Deserialize(aXmlSerializer);
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			Id = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			cXmlSerializer = null;
			serializable = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itManhole;
		}
	}
}
