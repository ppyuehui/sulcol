using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CPropertyCollection
	{
		private Collection mProperties;

		private CRegistry mRegistry;

		private string mRegistryKey;

		public CProperty Prop => (CProperty)mProperties[aName];

		public CPropertyCollection()
		{
			mProperties = new Collection();
		}

		public void Init(CRegistry aRegistry, string aRegistryKey)
		{
			mRegistryKey = aRegistryKey;
			mRegistry = aRegistry;
		}

		public bool HasProperties()
		{
			return mProperties.Count != 0;
		}

		public CProperty Add(string aName, CProperty.eVisibility aVisibility, string oInitialValue = "")
		{
			CProperty cProperty = new CProperty();
			cProperty.Init(mRegistry, mRegistryKey, aName, aVisibility, oInitialValue);
			mProperties.Add(cProperty, aName);
			return cProperty;
		}

		public void Remove(string aName)
		{
			mProperties.Remove(aName);
		}

		public void StoreFormPosition(Form aForm)
		{
			string aKey = "Forms\\" + aForm.Name;
			CRegistry cRegistry = mRegistry;
			cRegistry.WriteValue(aKey, "WindowState", Conversions.ToString(Conversion.Int((int)aForm.WindowState)));
			if (aForm.WindowState == FormWindowState.Normal)
			{
				cRegistry.WriteValue(aKey, "Top", Conversions.ToString(Support.PixelsToTwipsY(aForm.Top)));
				cRegistry.WriteValue(aKey, "Left", Conversions.ToString(Support.PixelsToTwipsX(aForm.Left)));
			}
			cRegistry = null;
		}

		public void ReadFormPosition(Form aForm)
		{
			string aKey = "Forms\\" + aForm.Name;
			CRegistry cRegistry = mRegistry;
			float num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "WindowState", Conversions.ToString((int)aForm.WindowState)));
			aForm.WindowState = (FormWindowState)checked((int)Math.Round(num));
			checked
			{
				if (aForm.WindowState == FormWindowState.Normal)
				{
					num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Top", Conversions.ToString(Support.PixelsToTwipsY(aForm.Top))));
					aForm.Top = (int)Math.Round(Support.TwipsToPixelsY(num));
					num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Left", Conversions.ToString(Support.PixelsToTwipsX(aForm.Left))));
					aForm.Left = (int)Math.Round(Support.TwipsToPixelsX(num));
				}
				cRegistry = null;
			}
		}

		public void StoreFormSizeAndPosition(Form aForm)
		{
			string aKey = "Forms\\" + aForm.Name;
			CRegistry cRegistry = mRegistry;
			cRegistry.WriteValue(aKey, "WindowState", Conversions.ToString((int)aForm.WindowState));
			if (aForm.WindowState == FormWindowState.Normal)
			{
				StoreFormPosition(aForm);
				cRegistry.WriteValue(aKey, "Width", Conversions.ToString(Support.PixelsToTwipsX(aForm.Width)));
				cRegistry.WriteValue(aKey, "Height", Conversions.ToString(Support.PixelsToTwipsY(aForm.Height)));
			}
			cRegistry = null;
		}

		public void ReadFormSizeAndPosition(Form aForm)
		{
			string aKey = "Forms\\" + aForm.Name;
			CRegistry cRegistry = mRegistry;
			ReadFormPosition(aForm);
			checked
			{
				if (aForm.WindowState == FormWindowState.Normal)
				{
					if (!(aForm is Form))
					{
						if (aForm.FormBorderStyle == FormBorderStyle.Fixed3D)
						{
							float num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Width", Conversions.ToString(Support.PixelsToTwipsX(aForm.Width))));
							aForm.Width = (int)Math.Round(Support.TwipsToPixelsX(num));
							num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Height", Conversions.ToString(Support.PixelsToTwipsY(aForm.Height))));
							aForm.Height = (int)Math.Round(Support.TwipsToPixelsY(num));
						}
					}
					else
					{
						float num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Width", Conversions.ToString(Support.PixelsToTwipsX(aForm.Width))));
						aForm.Width = (int)Math.Round(Support.TwipsToPixelsX(num));
						num = Conversions.ToSingle(cRegistry.ReadValue(aKey, "Height", Conversions.ToString(Support.PixelsToTwipsY(aForm.Height))));
						aForm.Height = (int)Math.Round(Support.TwipsToPixelsY(num));
					}
				}
				cRegistry = null;
			}
		}
	}
}
