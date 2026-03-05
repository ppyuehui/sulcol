using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	public class CStringGuiValue : IDisposable
	{
		public delegate void ClickEventHandler();

		private bool mInitializing;

		private CStringValue mStringValue;

		[AccessedThroughProperty("mTextBox")]
		private TextBox _mTextBox;

		[AccessedThroughProperty("mCombobox")]
		private ComboBox _mCombobox;

		[AccessedThroughProperty("mLabel")]
		private Label _mLabel;

		[AccessedThroughProperty("mOptionButton1")]
		private RadioButton _mOptionButton1;

		[AccessedThroughProperty("mOptionButton2")]
		private RadioButton _mOptionButton2;

		[AccessedThroughProperty("mOptionButton3")]
		private RadioButton _mOptionButton3;

		[AccessedThroughProperty("mOptionButton4")]
		private RadioButton _mOptionButton4;

		private string[] mOptionButtonValues;

		private bool mUserInputLocked;

		private IErrorHandlerStrategy mErrorHandler;

		private ClickEventHandler ClickEvent;

		private bool mFireComboBoxClickEvent;

		private EventHandler mComboBoxLeave;

		private EventHandler mComboBoxSelectedIndexChangedPreValueChanged;

		private EventHandler mComboBoxSelectedIndexChangedPostValueChanged;

		private EventHandler mTextBoxLeave;

		private bool disposedValue;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024HandleOptionButtonClick_002420116_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mStringValue_Changed_002420211C151285381E_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mStringValue_ErrorstateChanged_002420111C_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub;

		private virtual TextBox mTextBox
		{
			get
			{
				return _mTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = mTextBox_KeyPress;
				EventHandler value3 = mTextBox_Leave;
				KeyEventHandler value4 = mTextBox_KeyDown;
				EventHandler value5 = mTextBox_Enter;
				if (_mTextBox != null)
				{
					_mTextBox.KeyPress -= value2;
					_mTextBox.Leave -= value3;
					_mTextBox.KeyDown -= value4;
					_mTextBox.Enter -= value5;
				}
				_mTextBox = value;
				if (_mTextBox != null)
				{
					_mTextBox.KeyPress += value2;
					_mTextBox.Leave += value3;
					_mTextBox.KeyDown += value4;
					_mTextBox.Enter += value5;
				}
			}
		}

		private virtual ComboBox mCombobox
		{
			get
			{
				return _mCombobox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = mCombobox_KeyPress;
				EventHandler value3 = mCombobox_SelectedIndexChanged;
				EventHandler value4 = mCombobox_TextChanged;
				EventHandler value5 = mCombobox_Leave;
				if (_mCombobox != null)
				{
					_mCombobox.KeyPress -= value2;
					_mCombobox.SelectedIndexChanged -= value3;
					_mCombobox.TextChanged -= value4;
					_mCombobox.Leave -= value5;
				}
				_mCombobox = value;
				if (_mCombobox != null)
				{
					_mCombobox.KeyPress += value2;
					_mCombobox.SelectedIndexChanged += value3;
					_mCombobox.TextChanged += value4;
					_mCombobox.Leave += value5;
				}
			}
		}

		private virtual Label mLabel
		{
			get
			{
				return _mLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mLabel = value;
			}
		}

		private virtual RadioButton mOptionButton1
		{
			get
			{
				return _mOptionButton1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mOptionButton1_CheckedChanged;
				if (_mOptionButton1 != null)
				{
					_mOptionButton1.CheckedChanged -= value2;
				}
				_mOptionButton1 = value;
				if (_mOptionButton1 != null)
				{
					_mOptionButton1.CheckedChanged += value2;
				}
			}
		}

		private virtual RadioButton mOptionButton2
		{
			get
			{
				return _mOptionButton2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mOptionButton2_CheckedChanged;
				if (_mOptionButton2 != null)
				{
					_mOptionButton2.CheckedChanged -= value2;
				}
				_mOptionButton2 = value;
				if (_mOptionButton2 != null)
				{
					_mOptionButton2.CheckedChanged += value2;
				}
			}
		}

		private virtual RadioButton mOptionButton3
		{
			get
			{
				return _mOptionButton3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mOptionButton3_CheckedChanged;
				if (_mOptionButton3 != null)
				{
					_mOptionButton3.CheckedChanged -= value2;
				}
				_mOptionButton3 = value;
				if (_mOptionButton3 != null)
				{
					_mOptionButton3.CheckedChanged += value2;
				}
			}
		}

		private virtual RadioButton mOptionButton4
		{
			get
			{
				return _mOptionButton4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mOptionButton4_CheckedChanged;
				if (_mOptionButton4 != null)
				{
					_mOptionButton4.CheckedChanged -= value2;
				}
				_mOptionButton4 = value;
				if (_mOptionButton4 != null)
				{
					_mOptionButton4.CheckedChanged += value2;
				}
			}
		}

		public event ClickEventHandler Click
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ClickEvent = (ClickEventHandler)Delegate.Combine(ClickEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ClickEvent = (ClickEventHandler)Delegate.Remove(ClickEvent, value);
			}
		}

		public CStringGuiValue()
		{
			mInitializing = false;
			mOptionButtonValues = new string[5];
			disposedValue = false;
		}

		public void UserInputLocked(bool aLocked)
		{
			mUserInputLocked = aLocked;
		}

		public CStringGuiValue Init(CStringValue aStringValue, IErrorHandlerStrategy aErrorHandler)
		{
			mInitializing = true;
			mFireComboBoxClickEvent = false;
			IsInitialized();
			mStringValue = aStringValue;
			mStringValue.ErrorstateChanged += mStringValue_ErrorstateChanged;
			mStringValue.Changed += mStringValue_Changed;
			mErrorHandler = aErrorHandler;
			mFireComboBoxClickEvent = true;
			mInitializing = false;
			return this;
		}

		public bool IsInitialized()
		{
			return mStringValue != null;
		}

		public CStringGuiValue ConnectTextBox(TextBox aTextBox, EventHandler aTextBoxLeave = null)
		{
			_ = mTextBox;
			mTextBox = aTextBox;
			mTextBox.Text = mStringValue.ValueAsString;
			SetControlState(mTextBox);
			mTextBoxLeave = aTextBoxLeave;
			return this;
		}

		public CStringGuiValue ConnectComboBox(ComboBox aComboBox, EventHandler aComboBoxLeave = null, EventHandler aComboBoxSelectedIndexChangedPostValueChange = null, EventHandler aComboBoxSelectedIndexChangedPreValueChange = null)
		{
			_ = mCombobox;
			mCombobox = aComboBox;
			checked
			{
				if (mCombobox.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					short num = (short)(mCombobox.Items.Count - 1);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mStringValue.ValueAsString, TextCompare: false) == 0)
						{
							mFireComboBoxClickEvent = false;
							bool gIgnoreEvents = mdlSulcolGlobals.gIgnoreEvents;
							mdlSulcolGlobals.gIgnoreEvents = true;
							mCombobox.SelectedIndex = num2;
							mdlSulcolGlobals.gIgnoreEvents = gIgnoreEvents;
							mFireComboBoxClickEvent = true;
							break;
						}
					}
				}
				else
				{
					mCombobox.Text = mStringValue.ValueAsString;
				}
				SetControlState(mCombobox);
				mComboBoxLeave = aComboBoxLeave;
				mComboBoxSelectedIndexChangedPreValueChanged = aComboBoxSelectedIndexChangedPreValueChange;
				mComboBoxSelectedIndexChangedPostValueChanged = aComboBoxSelectedIndexChangedPostValueChange;
				return this;
			}
		}

		public void ReInit()
		{
			mInitializing = true;
			checked
			{
				if (mCombobox != null)
				{
					if (mCombobox.DropDownStyle != ComboBoxStyle.DropDownList)
					{
						mCombobox.Text = mStringValue.ValueAsString;
						mInitializing = false;
						return;
					}
					short num = (short)(mCombobox.Items.Count - 1);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mStringValue.ValueAsString, TextCompare: false) == 0)
						{
							mFireComboBoxClickEvent = false;
							bool gIgnoreEvents = mdlSulcolGlobals.gIgnoreEvents;
							mdlSulcolGlobals.gIgnoreEvents = true;
							mCombobox.SelectedIndex = num2;
							mdlSulcolGlobals.gIgnoreEvents = gIgnoreEvents;
							mFireComboBoxClickEvent = true;
							mInitializing = false;
							return;
						}
					}
					if (mCombobox.Items.Count > 0)
					{
						mFireComboBoxClickEvent = false;
						mCombobox.SelectedIndex = 0;
						mStringValue.RawValue = Support.GetItemString(mCombobox, 0);
						mFireComboBoxClickEvent = true;
					}
				}
				mInitializing = false;
			}
		}

		public CStringGuiValue ConnectLabel(Label aLabel, EventHandler aLabelTextChanged = null)
		{
			_ = mLabel;
			mLabel = aLabel;
			mLabel.Text = mStringValue.ValueAsString;
			return this;
		}

		public CStringGuiValue ConnectOptionButton1(RadioButton aOptionButton, string aValue)
		{
			_ = mOptionButton1;
			mOptionButton1 = aOptionButton;
			mOptionButtonValues[1] = aValue;
			mOptionButton1.Checked = Operators.CompareString(aValue, mStringValue.RawValue, TextCompare: false) == 0;
			return this;
		}

		public CStringGuiValue ConnectOptionButton2(RadioButton aOptionButton, string aValue)
		{
			_ = mOptionButton2;
			mOptionButton2 = aOptionButton;
			mOptionButtonValues[2] = aValue;
			mOptionButton2.Checked = Operators.CompareString(aValue, mStringValue.RawValue, TextCompare: false) == 0;
			return this;
		}

		public CStringGuiValue ConnectOptionButton3(RadioButton aOptionButton, string aValue)
		{
			if (mOptionButton3 != null)
			{
				Information.Err().Raise(0, this, "OptionButton3 already connected.");
			}
			mOptionButton3 = aOptionButton;
			mOptionButtonValues[3] = aValue;
			mOptionButton3.Checked = Operators.CompareString(aValue, mStringValue.RawValue, TextCompare: false) == 0;
			return this;
		}

		public CStringGuiValue ConnectOptionButton4(RadioButton aOptionButton, string aValue)
		{
			if (mOptionButton4 != null)
			{
				Information.Err().Raise(0, this, "OptionButton4 already connected.");
			}
			mOptionButton4 = aOptionButton;
			mOptionButtonValues[4] = aValue;
			mOptionButton4.Checked = Operators.CompareString(aValue, mStringValue.RawValue, TextCompare: false) == 0;
			return this;
		}

		public void DisplayErrorOrWarning()
		{
			mStringValue_ErrorstateChanged(mStringValue);
		}

		private void mCombobox_Leave(object sender, EventArgs e)
		{
			if (mComboBoxLeave != null)
			{
				mComboBoxLeave(RuntimeHelpers.GetObjectValue(sender), e);
			}
		}

		private void mCombobox_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub = true;
				if (mStringValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				ResetErrorsAndWarnings(mCombobox);
				mStringValue.RawValue = mCombobox.Text;
				_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub = false;
			}
		}

		private void mCombobox_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mdlSulcolGlobals.gIgnoreEvents && !_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub = true;
				if (mStringValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				if (mFireComboBoxClickEvent & ((Operators.CompareString(mStringValue.RawValue, mCombobox.Text, TextCompare: false) != 0) | (mStringValue.State == ErrorState.esError) | (mStringValue.State == ErrorState.esWarning)))
				{
					ResetErrorsAndWarnings(mCombobox);
				}
				if (mComboBoxSelectedIndexChangedPreValueChanged != null)
				{
					mComboBoxSelectedIndexChangedPreValueChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
				}
				mStringValue.RawValue = mCombobox.Text;
				if (mFireComboBoxClickEvent)
				{
					ClickEvent?.Invoke();
				}
				if (mComboBoxSelectedIndexChangedPostValueChanged != null)
				{
					mComboBoxSelectedIndexChangedPostValueChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
				}
				_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub = false;
			}
		}

		private void mCombobox_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short KeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			HandleKeyPressEvent(mCombobox, ref KeyAscii);
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void mTextBox_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short KeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			HandleKeyPressEvent(mTextBox, ref KeyAscii);
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void mOptionButton1_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				HandleOptionButtonClick(1);
			}
		}

		private void mOptionButton2_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				HandleOptionButtonClick(2);
			}
		}

		private void mOptionButton3_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				HandleOptionButtonClick(3);
			}
		}

		private void mOptionButton4_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)))
			{
				HandleOptionButtonClick(4);
			}
		}

		private void HandleOptionButtonClick(short aIndex)
		{
			if (!_0024STATIC_0024HandleOptionButtonClick_002420116_0024inSub)
			{
				_0024STATIC_0024HandleOptionButtonClick_002420116_0024inSub = true;
				_ = mStringValue;
				if (Operators.CompareString(mStringValue.RawValue, mOptionButtonValues[aIndex], TextCompare: false) != 0)
				{
					mStringValue.RawValue = mOptionButtonValues[aIndex];
				}
				_0024STATIC_0024HandleOptionButtonClick_002420116_0024inSub = false;
			}
		}

		private void HandleKeyPressEvent(Control aControl, ref short KeyAscii)
		{
			if (mUserInputLocked)
			{
				KeyAscii = 0;
			}
		}

		private void ResetErrorsAndWarnings(Control aControl)
		{
			mStringValue.ErrorMessage = string.Empty;
			mStringValue.WarningMessage = string.Empty;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(aControl);
				mErrorHandler.ResetWarning(aControl);
			}
		}

		private void SetControlState(Control aControl)
		{
			if (aControl != null && aControl.Enabled && mErrorHandler != null)
			{
				if (mStringValue.State == ErrorState.esError)
				{
					mErrorHandler.SetError(aControl, mStringValue.ErrorMessage, mStringValue.State);
					return;
				}
				if (mStringValue.State == ErrorState.esWarning)
				{
					mErrorHandler.SetWarning(aControl, mStringValue.WarningMessage, mStringValue.State);
					return;
				}
				mErrorHandler.ResetError(aControl);
				mErrorHandler.ResetWarning(aControl);
			}
		}

		private void mStringValue_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			if (_0024STATIC_0024mStringValue_Changed_002420211C151285381E_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mStringValue_Changed_002420211C151285381E_0024inSub = true;
			checked
			{
				if (mTextBox != null)
				{
					short selectionStart = (short)mTextBox.SelectionStart;
					mTextBox.Text = mStringValue.ValueAsString;
					mTextBox.SelectionStart = selectionStart;
				}
				if (mCombobox != null)
				{
					switch (mCombobox.DropDownStyle)
					{
					case ComboBoxStyle.DropDown:
						mCombobox.Text = mStringValue.ValueAsString;
						break;
					case ComboBoxStyle.Simple:
						mCombobox.Text = mStringValue.ValueAsString;
						break;
					case ComboBoxStyle.DropDownList:
					{
						short num = (short)(mCombobox.Items.Count - 1);
						for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
						{
							if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mStringValue.ValueAsString, TextCompare: false) == 0)
							{
								mFireComboBoxClickEvent = false;
								bool gIgnoreEvents = mdlSulcolGlobals.gIgnoreEvents;
								mdlSulcolGlobals.gIgnoreEvents = true;
								mCombobox.SelectedIndex = num2;
								mdlSulcolGlobals.gIgnoreEvents = gIgnoreEvents;
								mFireComboBoxClickEvent = true;
								break;
							}
						}
						break;
					}
					}
				}
				if (mOptionButton1 != null)
				{
					mOptionButton1.Checked = Operators.CompareString(mOptionButtonValues[1], mStringValue.RawValue, TextCompare: false) == 0;
				}
				if (mOptionButton2 != null)
				{
					mOptionButton2.Checked = Operators.CompareString(mOptionButtonValues[2], mStringValue.RawValue, TextCompare: false) == 0;
				}
				if (mOptionButton3 != null)
				{
					mOptionButton3.Checked = Operators.CompareString(mOptionButtonValues[3], mStringValue.RawValue, TextCompare: false) == 0;
				}
				if (mOptionButton4 != null)
				{
					mOptionButton4.Checked = Operators.CompareString(mOptionButtonValues[4], mStringValue.RawValue, TextCompare: false) == 0;
				}
				if (mLabel != null)
				{
					mLabel.Text = mStringValue.ValueAsString;
				}
				mStringValue_ErrorstateChanged(mStringValue);
				_0024STATIC_0024mStringValue_Changed_002420211C151285381E_0024inSub = false;
			}
		}

		private void mStringValue_ErrorstateChanged(object aSender)
		{
			if (!_0024STATIC_0024mStringValue_ErrorstateChanged_002420111C_0024inSub)
			{
				_0024STATIC_0024mStringValue_ErrorstateChanged_002420111C_0024inSub = true;
				SetControlState(mTextBox);
				SetControlState(mCombobox);
				SetControlState(mOptionButton1);
				SetControlState(mOptionButton2);
				SetControlState(mOptionButton3);
				SetControlState(mOptionButton4);
				SetControlState(mLabel);
				_0024STATIC_0024mStringValue_ErrorstateChanged_002420111C_0024inSub = false;
			}
		}

		private void mTextBox_Enter(object eventSender, EventArgs eventArgs)
		{
			ResetErrorsAndWarnings(mTextBox);
			mdlSupport.MarkAndFocus(mTextBox, aFocus: false);
		}

		private void mTextBox_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short num = (short)eventArgs.KeyCode;
				short num2 = (short)unchecked((int)eventArgs.KeyData / 65536);
				if (num == 13)
				{
					SendKeys.Send("{tab}");
				}
			}
		}

		private void mTextBox_Leave(object sender, EventArgs e)
		{
			if (!_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = true;
				if (mStringValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				mStringValue.RawValue = mTextBox.Text;
				if (mTextBoxLeave != null)
				{
					mTextBoxLeave(RuntimeHelpers.GetObjectValue(sender), e);
				}
				_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = false;
			}
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					if (mStringValue != null)
					{
						mStringValue.ErrorstateChanged -= mStringValue_ErrorstateChanged;
						mStringValue.Changed -= mStringValue_Changed;
					}
					mStringValue = null;
					mTextBox = null;
					mCombobox = null;
					mLabel = null;
					mOptionButton1 = null;
					mOptionButton2 = null;
					mOptionButton3 = null;
					mOptionButton4 = null;
					ClassExtensions.DisposeIfNotNothing(mErrorHandler);
					mErrorHandler = null;
				}
				mComboBoxLeave = null;
				mComboBoxSelectedIndexChangedPreValueChanged = null;
				mComboBoxSelectedIndexChangedPostValueChanged = null;
				mTextBoxLeave = null;
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}

		public override string ToString()
		{
			string text = string.Empty;
			if (mLabel != null)
			{
				text = mLabel.Text + " ";
			}
			return text + mStringValue.ValueAsString;
		}
	}
}
