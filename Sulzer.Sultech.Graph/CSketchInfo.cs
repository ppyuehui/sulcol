using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	public class CSketchInfo : ISerializable
	{
		public double PosX;

		public double PosXarr;

		public double PosY;

		public double PosYarr;

		public double Height;

		public double ColHeight;

		public double CustomPosY;

		public double CustomHeight;

		public bool CustomizedPosition;

		public void Clear()
		{
			PosX = 0.0;
			PosXarr = 0.0;
			PosY = 0.0;
			PosYarr = 0.0;
			Height = 0.0;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			PosX = Conversions.ToDouble(cXmlSerializer.ReadField("PosX"));
			PosY = Conversions.ToDouble(cXmlSerializer.ReadField("PosY"));
			PosXarr = Conversions.ToDouble(cXmlSerializer.ReadField("PosXarr"));
			PosYarr = Conversions.ToDouble(cXmlSerializer.ReadField("PosYarr"));
			Height = Conversions.ToDouble(cXmlSerializer.ReadField("Height"));
			ColHeight = Conversions.ToDouble(cXmlSerializer.ReadField("ColHeight"));
			CustomPosY = Conversions.ToDouble(cXmlSerializer.ReadField("CustomPosY"));
			CustomHeight = Conversions.ToDouble(cXmlSerializer.ReadField("CustomHeight"));
			CustomizedPosition = Conversions.ToBoolean(cXmlSerializer.ReadField("CustomizedPosition"));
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
			cXmlSerializer.WriteField("PosX", PosX);
			cXmlSerializer.WriteField("PosY", PosY);
			cXmlSerializer.WriteField("PosXarr", PosXarr);
			cXmlSerializer.WriteField("PosYarr", PosYarr);
			cXmlSerializer.WriteField("Height", Height);
			cXmlSerializer.WriteField("ColHeight", ColHeight);
			cXmlSerializer.WriteField("CustomPosY", CustomPosY);
			cXmlSerializer.WriteField("CustomHeight", CustomHeight);
			cXmlSerializer.WriteField("CustomizedPosition", CustomizedPosition);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void CopyTo(CSketchInfo aTargetSketchInfo)
		{
			CSketchInfo cSketchInfo = aTargetSketchInfo;
			cSketchInfo.ColHeight = ColHeight;
			cSketchInfo.CustomHeight = CustomHeight;
			cSketchInfo.CustomizedPosition = CustomizedPosition;
			cSketchInfo.CustomPosY = CustomPosY;
			cSketchInfo.Height = Height;
			cSketchInfo.PosX = PosX;
			cSketchInfo.PosXarr = PosXarr;
			cSketchInfo.PosY = PosY;
			cSketchInfo.PosYarr = PosYarr;
			cSketchInfo = null;
		}
	}
}
