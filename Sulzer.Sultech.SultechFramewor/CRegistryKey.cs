using System.Collections.Generic;
using Microsoft.Win32;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	public class CRegistryKey : IRegistryItem
	{
		private List<IRegistryItem> mItems;

		private string mName;

		public string Name => mName;

		public CRegistryKey()
		{
			mItems = new List<IRegistryItem>();
		}

		public void Read(RegistryKey aRootKey, string aPath)
		{
			mName = aPath.Substring(checked(aPath.LastIndexOf("\\") + 1));
			RegistryKey registryKey = CRegistry.NavigateToKey(aRootKey, aPath);
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				CRegistryKey cRegistryKey = new CRegistryKey();
				cRegistryKey.Read(aRootKey, aPath + "\\" + text);
				mItems.Add(cRegistryKey);
			}
			string[] valueNames = registryKey.GetValueNames();
			foreach (string text2 in valueNames)
			{
				CRegistryValue cRegistryValue = new CRegistryValue();
				cRegistryValue.Read(aRootKey, aPath + "\\" + text2);
				mItems.Add(cRegistryValue);
			}
		}

		void IRegistryItem.Read(RegistryKey aRootKey, string aPath)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Read
			this.Read(aRootKey, aPath);
		}

		public void Write(RegistryKey aRootKey, string aPath)
		{
			foreach (IRegistryItem mItem in mItems)
			{
				mItem.Write(aRootKey, aPath + "\\" + mItem.Name);
			}
		}

		void IRegistryItem.Write(RegistryKey aRootKey, string aPath)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Write
			this.Write(aRootKey, aPath);
		}
	}
}
