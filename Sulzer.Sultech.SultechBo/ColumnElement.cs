using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class ColumnElement : ISerializable, IColumnElement
	{
		private string mName;

		private string mRemark;

		private short mSectionNumber;

		private bool mVisible;

		private CValue mSize;

		private CValue mPosition;

		private CSketchInfo mSketchInfo;

		public bool Visible
		{
			get
			{
				return mVisible;
			}
			set
			{
				mVisible = value;
			}
		}

		public CSketchInfo SketchInfo => mSketchInfo;

		public short SectionNumber
		{
			get
			{
				return mSectionNumber;
			}
			set
			{
				mSectionNumber = value;
			}
		}

		public string Name
		{
			get
			{
				return mName;
			}
			set
			{
				mName = value;
			}
		}

		public string Remark
		{
			get
			{
				return mRemark;
			}
			set
			{
				mRemark = value;
			}
		}

		public CValue Size => mSize;

		public CValue Position => mPosition;

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadSerializable("Size", mSize);
			cXmlSerializer.ReadSerializable("mPosition", mPosition);
			cXmlSerializer.ReadSerializable("mSketchInfo", mSketchInfo);
			mName = Conversions.ToString(cXmlSerializer.ReadField("Name"));
			mRemark = Conversions.ToString(cXmlSerializer.ReadField("Remark"));
			mSectionNumber = Conversions.ToShort(cXmlSerializer.ReadField("SectionNumber"));
			mVisible = Conversions.ToBoolean(cXmlSerializer.ReadField("Visible"));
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
			cXmlSerializer.WriteSerializable("Size", mSize);
			cXmlSerializer.WriteSerializable("mPosition", mPosition);
			cXmlSerializer.WriteSerializable("mSketchInfo", mSketchInfo);
			cXmlSerializer.WriteField("Name", mName);
			cXmlSerializer.WriteField("Remark", mRemark);
			cXmlSerializer.WriteField("SectionNumber", mSectionNumber);
			cXmlSerializer.WriteField("Visible", mVisible);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mSize = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0");
			mPosition = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0");
			mSketchInfo = new CSketchInfo();
			SetDefaultValues();
		}

		public ColumnElement()
		{
			ClassInitialize();
		}

		private void SetDefaultValues()
		{
			mName = string.Empty;
			mRemark = string.Empty;
		}

		private void ClassTerminate()
		{
			mSize = null;
			mPosition = null;
			mSketchInfo = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
