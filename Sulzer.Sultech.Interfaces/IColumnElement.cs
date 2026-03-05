using Sulzer.Sultech.Graph;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public interface IColumnElement : ISerializable
	{
		bool Visible { get; set; }

		CSketchInfo SketchInfo { get; }

		short SectionNumber { get; set; }

		string Name { get; set; }

		string Remark { get; set; }

		CValue Size { get; }

		CValue Position { get; }
	}
}
