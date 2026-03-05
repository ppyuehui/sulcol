using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CNozzle : ISerializable, IColumnElement
	{
		private IColumnElement mBase;

		private mdlSketch.NozzleType mNozzleType;

		public string Id;

		public mdlSketch.NozzleType NozzleType
		{
			get
			{
				return mNozzleType;
			}
			set
			{
				mNozzleType = value;
			}
		}

		public string Name
		{
			get
			{
				return mBase.Name;
			}
			set
			{
				mBase.Name = value;
			}
		}

		public CValue Position => mBase.Position;

		public string Remark
		{
			get
			{
				return mBase.Remark;
			}
			set
			{
				mBase.Remark = value;
			}
		}

		public short SectionNumber
		{
			get
			{
				return mBase.SectionNumber;
			}
			set
			{
				mBase.SectionNumber = value;
			}
		}

		public CValue Size => mBase.Size;

		public CSketchInfo SketchInfo => mBase.SketchInfo;

		public bool Visible
		{
			get
			{
				return mBase.Visible;
			}
			set
			{
				mBase.Visible = value;
			}
		}

		public CNozzle()
		{
			mBase = new ColumnElement();
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			mBase.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteField("NozzleType", (int)mNozzleType);
			cXmlSerializer.WriteField("Id", Id);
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
			mNozzleType = (mdlSketch.NozzleType)Conversions.ToInteger(cXmlSerializer.ReadField("NozzleType"));
			Id = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}
	}
}
