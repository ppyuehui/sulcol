using Microsoft.Win32;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	public class CRegistryValue : IRegistryItem
	{
		private string mValue;

		private string mName;

		public string Name => mName;

		public CRegistryValue()
		{
			mValue = string.Empty;
		}

		public CRegistryValue(string aDefaultValue)
		{
			mValue = aDefaultValue;
		}

		public void Read(RegistryKey aRootKey, string aPath)
		{
			mName = aPath.Substring(checked(aPath.LastIndexOf("\\") + 1));
			mValue = CRegistry.ReadValue(aRootKey, aPath);
		}

		void IRegistryItem.Read(RegistryKey aRootKey, string aPath)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Read
			this.Read(aRootKey, aPath);
		}

		public void Write(RegistryKey aRootKey, string aPath)
		{
			CRegistry.WriteValue(aRootKey, aPath, mValue);
		}

		void IRegistryItem.Write(RegistryKey aRootKey, string aPath)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Write
			this.Write(aRootKey, aPath);
		}
	}
}
