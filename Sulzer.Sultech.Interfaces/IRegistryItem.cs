using Microsoft.Win32;

namespace Sulzer.Sultech.Interfaces
{
	public interface IRegistryItem
	{
		string Name { get; }

		void Read(RegistryKey aRootKey, string aPath);

		void Write(RegistryKey aRootKey, string aPath);
	}
}
