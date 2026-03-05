using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Interfaces
{
	public interface IClassWithSection
	{
		CSection Section { get; set; }

		string SectionNumber { get; set; }
	}
}
