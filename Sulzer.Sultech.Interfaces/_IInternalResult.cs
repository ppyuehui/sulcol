using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public interface _IInternalResult : ISerializable
	{
		CValue Height { get; }

		CValue Weight { get; }

		CValue CostFactor { get; }
	}
}
