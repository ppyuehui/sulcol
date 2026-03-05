using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CProperty
	{
		public enum eVisibility
		{
			vHidden = 0,
			vCustomer = 1,
			vProfessional = 2,
			vVersion61 = 4,
			vAll = 255
		}

		public delegate void ChangedEventHandler();

		private const string CHECKED_SUFFIX = "_enabled";

		private const long VISIBILITY_MASK = 1L;

		private string mName;

		private string mValue;

		private bool mChecked;

		private eVisibility mVisibility;

		private ToolStripMenuItem mMenuItem;

		private Collection mButtons;

		private Collection mSeparators;

		private Collection mControls;

		private GroupBox mGroupBox;

		private CRegistry mRegistry;

		private string mRegistryKey;

		private ChangedEventHandler ChangedEvent;

		public string Name => mName;

		public string Value
		{
			get
			{
				return mValue;
			}
			set
			{
				bool flag = default(bool);
				if (Operators.CompareString(mValue, value, TextCompare: false) != 0)
				{
					flag = true;
					mValue = value;
				}
				Save();
				if (flag)
				{
					ChangedEvent?.Invoke();
				}
			}
		}

		public bool BooleanValue
		{
			get
			{
				if (Operators.CompareString(Strings.UCase(mValue), "TRUE", TextCompare: false) == 0)
				{
					return true;
				}
				if (Conversions.ToBoolean(Strings.UCase(Conversions.ToString(Operators.CompareString(mValue, "FALSE", TextCompare: false) == 0))))
				{
					return false;
				}
				return Conversions.ToBoolean(mValue);
			}
		}

		public eVisibility Visibility => mVisibility;

		public event ChangedEventHandler Changed
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Combine(ChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Remove(ChangedEvent, value);
			}
		}

		public void Init(CRegistry aRegistry, string aRegistryKey, string aName, eVisibility oVisibility = eVisibility.vHidden, string oInitialValue = "")
		{
			mRegistryKey = aRegistryKey;
			mName = aName;
			mVisibility = oVisibility;
			mRegistry = aRegistry;
			mValue = Conversions.ToString(mRegistry.ReadValue(mRegistryKey, aName, oInitialValue));
			try
			{
				mChecked = Conversions.ToBoolean(mRegistry.ReadValue(mRegistryKey, aName + "_enabled", ForceStringToBooleanString(oInitialValue)));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				mChecked = Conversions.ToBoolean(mRegistry.ReadValue(mRegistryKey, aName + "_enabled", Conversions.ToString(Value: false)));
				ProjectData.ClearProjectError();
			}
		}

		private string ForceStringToBooleanString(string aInput)
		{
			string result = "False";
			aInput = aInput.ToUpper();
			if (!string.IsNullOrEmpty(aInput) && (Operators.CompareString(aInput, "TRUE", TextCompare: false) == 0 || (Versioned.IsNumeric(aInput) && double.Parse(aInput) != 0.0)))
			{
				result = "True";
			}
			return result;
		}

		public CProperty ConnectMenuItem(ToolStripMenuItem aMenuItem)
		{
			mMenuItem = aMenuItem;
			CheckVisibility();
			RefreshConnections();
			return this;
		}

		public CProperty ConnectButton(ToolStripButton aButton)
		{
			if (mButtons == null)
			{
				mButtons = new Collection();
			}
			if (mButtons.Contains(aButton.Name))
			{
				mButtons.Remove(aButton.Name);
			}
			mButtons.Add(aButton, aButton.Name);
			CheckVisibility();
			RefreshConnections();
			return this;
		}

		public CProperty ConnectSeparator(ToolStripSeparator aSeparator)
		{
			if (mSeparators == null)
			{
				mSeparators = new Collection();
			}
			mSeparators.Add(aSeparator);
			CheckVisibility();
			RefreshConnections();
			return this;
		}

		public CProperty ConnectControl(Control aControl)
		{
			if (mControls == null)
			{
				mControls = new Collection();
			}
			string key = aControl.FindForm().Name + "." + aControl.Name;
			if (mControls.Contains(key))
			{
				mControls.Remove(key);
			}
			mControls.Add(aControl, key);
			CheckVisibility();
			RefreshConnections();
			return this;
		}

		public CProperty ConnectGroupBox(GroupBox aGroupBox)
		{
			mGroupBox = aGroupBox;
			CheckVisibility();
			RefreshConnections();
			return this;
		}

		public void Toggle()
		{
			mChecked = !mChecked;
			RefreshConnections();
			mRegistry.WriteValue(mRegistryKey, mName + "_enabled", Conversions.ToString(mChecked));
		}

		public void SetChecked(bool aChecked)
		{
			if (mChecked != aChecked)
			{
				mChecked = aChecked;
				RefreshConnections();
				mRegistry.WriteValue(mRegistryKey, mName + "_enabled", Conversions.ToString(mChecked));
			}
		}

		public bool IsChecked()
		{
			return mChecked;
		}

		private void Save()
		{
			mRegistry.WriteValue(mRegistryKey, mName, mValue);
		}

		private void CheckVisibility()
		{
			if (((ulong)mVisibility & 1uL) != 0)
			{
				return;
			}
			if (mMenuItem != null)
			{
				mMenuItem.Visible = false;
			}
			if (mButtons != null)
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mButtons.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ToolStripButton toolStripButton = (ToolStripButton)enumerator.Current;
						toolStripButton.Visible = false;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			if (mControls != null)
			{
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = mControls.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						Control control = (Control)enumerator2.Current;
						control.Visible = false;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
			}
			if (mGroupBox != null)
			{
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = mGroupBox.Controls.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						RadioButton radioButton = (RadioButton)enumerator3.Current;
						radioButton.Visible = false;
					}
				}
				finally
				{
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
			}
			if (mSeparators == null)
			{
				return;
			}
			IEnumerator enumerator4 = default(IEnumerator);
			try
			{
				enumerator4 = mSeparators.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					ToolStripSeparator toolStripSeparator = (ToolStripSeparator)enumerator4.Current;
					toolStripSeparator.Visible = false;
				}
			}
			finally
			{
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
			}
		}

		private void RefreshConnections()
		{
			if (mMenuItem != null && mMenuItem.Checked != mChecked)
			{
				mMenuItem.Checked = mChecked;
			}
			if (mControls != null)
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mControls.GetEnumerator();
					while (enumerator.MoveNext())
					{
						Control control = (Control)enumerator.Current;
						if (control is CheckBox)
						{
							if (((CheckBox)control).Checked != mChecked)
							{
								((CheckBox)control).Checked = mChecked;
							}
						}
						else if (control is TextBox)
						{
							if (Operators.CompareString(control.Text, mValue, TextCompare: false) != 0)
							{
								control.Text = mValue;
							}
						}
						else if (control is VScrollBar)
						{
							if (Operators.CompareString(control.Text, mValue, TextCompare: false) != 0)
							{
								control.Text = mValue;
							}
						}
						else if (control is NumericUpDown && Convert.ToDouble(((NumericUpDown)control).Value) != Conversions.ToDouble(mValue))
						{
							((NumericUpDown)control).Value = Conversions.ToDecimal(mValue);
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			if (mGroupBox == null)
			{
				return;
			}
			IEnumerator enumerator2 = default(IEnumerator);
			try
			{
				enumerator2 = mGroupBox.Controls.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					RadioButton radioButton = (RadioButton)enumerator2.Current;
					if (Operators.CompareString(radioButton.Name, mValue, TextCompare: false) == 0)
					{
						radioButton.Checked = true;
					}
					else
					{
						radioButton.Checked = false;
					}
				}
			}
			finally
			{
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
		}
	}
}
