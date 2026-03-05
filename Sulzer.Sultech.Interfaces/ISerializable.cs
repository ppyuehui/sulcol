using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public interface ISerializable
	{
		void Serialize(CXmlSerializer aXmlSerializer);

		void Deserialize(CXmlSerializer aXmlSerializer);
	}
}
