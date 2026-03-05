namespace Sulzer.Sultech.Interfaces
{
	public interface ISulcolControl : IClassWithSection
	{
		string ExTag { get; set; }

		void RefreshGeometryName();

		void RefreshData();
	}
}
