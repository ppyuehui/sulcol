using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	public class CInteger : ISerializable
	{
		private short mValue;

		private string mKey;

		public short Value
		{
			get
			{
				return mValue;
			}
			set
			{
				mValue = value;
			}
		}

		public string Key
		{
			get
			{
				return mKey;
			}
			set
			{
				mKey = value;
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mValue = Conversions.ToShort(cXmlSerializer.ReadField("Value"));
			mKey = Conversions.ToString(cXmlSerializer.ReadField("Key"));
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
			cXmlSerializer.WriteField("Value", mValue);
			cXmlSerializer.WriteField("Key", mKey);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
