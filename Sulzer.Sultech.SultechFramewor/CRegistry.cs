using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Sulzer.Sultech.My;

namespace Sulzer.Sultech.SultechFramework
{
	public class CRegistry
	{
		private RegistryKey mRootKey;

		private string mSubKey;

		public CRegistry(string aRootKey, string aSubKey)
		{
			mRootKey = null;
			switch (Strings.UCase(aRootKey))
			{
			case "HKCU":
			case "HKEY_CURRENT_USER":
				mRootKey = Registry.CurrentUser;
				break;
			case "HKLM":
			case "HKEY_LOCAL_MACHINE":
				mRootKey = Registry.LocalMachine;
				break;
			case "HKU":
			case "HKEY_USERS":
				mRootKey = Registry.Users;
				break;
			case "HKDD":
			case "HKEY_DYN_DATA":
				mRootKey = Registry.DynData;
				break;
			case "HKCC":
			case "HKEY_CURRENT_CONFIG":
				mRootKey = Registry.CurrentConfig;
				break;
			case "HKCR":
			case "HKEY_CLASSES_ROOT":
				mRootKey = Registry.ClassesRoot;
				break;
			}
			mSubKey = aSubKey;
		}

		public void CopyKey(object aSourceName, string aDestinationName)
		{
			CRegistryKey cRegistryKey = new CRegistryKey();
			cRegistryKey.Read(mRootKey, Conversions.ToString(Operators.ConcatenateObject(mSubKey + "\\", aSourceName)));
			cRegistryKey.Write(mRootKey, mSubKey + "\\" + aDestinationName);
		}

		public void WriteValue(string aKey, string aValueName, string aValue)
		{
			WriteValue(mRootKey, mSubKey + "\\" + aKey + "\\" + aValueName, aValue);
		}

		public object ReadValue(string aKey, string aValueName, string aDefaultValue)
		{
			object obj = ReadValue(mRootKey, mSubKey + "\\" + aKey + "\\" + aValueName);
			if (Operators.ConditionalCompareObjectEqual(ConvertValue(RuntimeHelpers.GetObjectValue(obj)), string.Empty, TextCompare: false))
			{
				obj = aDefaultValue;
			}
			switch (ConvertValue(RuntimeHelpers.GetObjectValue(obj)).GetType().Name)
			{
			case "String":
				obj = Conversions.ToString(obj);
				break;
			case "Integer":
				obj = Conversions.ToShort(obj);
				break;
			case "Boolean":
				obj = Conversions.ToBoolean(obj);
				break;
			case "Long":
				obj = Conversions.ToInteger(obj);
				break;
			case "Single":
				obj = Conversions.ToSingle(obj);
				break;
			case "Double":
				obj = Conversions.ToDouble(obj);
				break;
			case "Decimal":
				obj = Conversions.ToDecimal(obj);
				break;
			case "Currency":
				obj = Conversions.ToDecimal(obj);
				break;
			}
			return obj;
		}

		private object ConvertValue(object aValue)
		{
			object obj = string.Empty;
			string left = Strings.Mid(Strings.Format(1.1, "0.0"), 2, 1);
			if (Operators.CompareString(left, ".", TextCompare: false) == 0)
			{
				obj = Strings.Replace(Conversions.ToString(aValue), ",", ".");
			}
			else if (Operators.CompareString(left, ",", TextCompare: false) == 0)
			{
				obj = Strings.Replace(Conversions.ToString(aValue), ".", ",");
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return obj;
		}

		public List<object> GetValuesInKey(string aKey)
		{
			List<object> list = new List<object>();
			RegistryKey registryKey = NavigateToKey(mRootKey, mSubKey + "\\" + aKey);
			string[] valueNames = registryKey.GetValueNames();
			foreach (string name in valueNames)
			{
				list.Add(RuntimeHelpers.GetObjectValue(registryKey.GetValue(name)));
			}
			return list;
		}

		public void AssignFileExtensionWithApplication(string aFileExtension)
		{
			WriteValue(Registry.ClassesRoot, "." + aFileExtension, mdlGLOBAL.APPLICATION_TITLE);
			WriteValue(Registry.ClassesRoot, mdlGLOBAL.APPLICATION_TITLE + "\\shell\\open\\command\\", MyProject.Application.Info.DirectoryPath + "\\" + mdlGLOBAL.APPLICATION_TITLE + ".exe %l");
		}

		public void AssignIconWithApplication(string aIconName)
		{
			WriteValue(Registry.ClassesRoot, MyProject.Application.Info.AssemblyName + "\\DefaultIcon", aIconName);
		}

		public static void WriteValue(RegistryKey aRootKey, string aSubKey, object aValue)
		{
			string[] array = aSubKey.Split(new string[1] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
			string name = array[checked(array.Length - 1)];
			RegistryKey registryKey = NavigateToKey(aRootKey, aSubKey.Substring(0, Conversions.ToInteger(Interaction.IIf(aSubKey.LastIndexOf("\\") > 0, aSubKey.LastIndexOf("\\"), aSubKey.Length))));
			if (aSubKey.EndsWith("\\"))
			{
				registryKey.SetValue(null, RuntimeHelpers.GetObjectValue(aValue));
			}
			else
			{
				registryKey.SetValue(name, RuntimeHelpers.GetObjectValue(aValue));
			}
		}

		public static string ReadValue(RegistryKey aRootKey, string aSubKey)
		{
			string[] array = aSubKey.Split(new string[1] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
			string name = array[checked(array.Length - 1)];
			RegistryKey registryKey = NavigateToKey(aRootKey, aSubKey.Substring(0, Conversions.ToInteger(Interaction.IIf(aSubKey.LastIndexOf("\\") > 0, aSubKey.LastIndexOf("\\"), aSubKey.Length))));
			if (registryKey.GetValue(name) == null)
			{
				return string.Empty;
			}
			return registryKey.GetValue(name).ToString();
		}

		public bool HasKey(string aKey)
		{
			RegistryKey registryKey = NavigateToKey(mRootKey, mSubKey);
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string left in subKeyNames)
			{
				if (Operators.CompareString(left, aKey, TextCompare: false) == 0)
				{
					return true;
				}
			}
			return false;
		}

		public static RegistryKey NavigateToKey(RegistryKey aRootKey, string aSubKey)
		{
			string[] array = aSubKey.Split(new string[1] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
			RegistryKey registryKey = aRootKey;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (registryKey == null)
				{
					break;
				}
				if (!registryKey.GetSubKeyNames().Contains(text))
				{
					registryKey.CreateSubKey(text);
				}
				registryKey = registryKey.OpenSubKey(text, writable: true);
			}
			return registryKey;
		}
	}
}
