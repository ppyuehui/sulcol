using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public interface IGeometry
	{
		CValue Diameter { get; }

		string GeometryId { get; set; }

		string GeometryName { get; set; }

		CStringValue MaterialType { get; }

		CValue Thickness { get; }

		IGeometry Copy();

		void Init(string aGeometryName, string aGeometryId);
	}
}
