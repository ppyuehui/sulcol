using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	[DebuggerDisplay("CGuiValue: {mConnectedControlsNames}")]
	public class CGUIValue : IDisposable
	{
		public enum eValueType
		{
			vtNumeric,
			vtInteger,
			vtText,
			vtBoolean
		}

		public delegate void ClickEventHandler();

		public delegate void CalculationRequiredEventHandler();

		private bool mInitializing;

		[AccessedThroughProperty("mValue")]
		private CValue _mValue;

		[AccessedThroughProperty("mTextBox")]
		private TextBox _mTextBox;

		[AccessedThroughProperty("mCheckBox")]
		private CheckBox _mCheckBox;

		[AccessedThroughProperty("mCombobox")]
		private ComboBox _mCombobox;

		[AccessedThroughProperty("mLabel")]
		private Label _mLabel;

		[AccessedThroughProperty("mLabelOverwriteTextBox")]
		private TextBox _mLabelOverwriteTextBox;

		private CUnitTypeModel mUnitTypeModel;

		private eValueType mValueType;

		private Label mUnitTypeLabel;

		private bool mUserCanChangeLabelValue;

		private bool mUserInputLocked;

		private ToolTip mToolTip;

		private IErrorHandlerStrategy mErrorHandler;

		private bool mShowErrorProvider;

		private bool mShowErrorsWhenDisabled;

		private ClickEventHandler ClickEvent;

		private CalculationRequiredEventHandler CalculationRequiredEvent;

		private bool mFireComboBoxClickEvent;

		private string mConnectedControlsNames;

		private Color mColorIfCalculated;

		private EventHandler mComboBoxLeave;

		private EventHandler mComboBoxSelectedIndexChangedPostValueChanged;

		private EventHandler mComboBoxSelectedIndexChangedPreValueChanged;

		private EventHandler mLabelTextChanged;

		private EventHandler mTextBoxLeave;

		private Action mOnUnitTypeChanged;

		private bool disposedValue;

		[SpecialName]
		private bool _0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_Leave_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mLabel_Change_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mValue_Changed_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mValue_ErrorstateChanged_00242001_0024inSub;

		private virtual CValue mValue
		{
			get
			{
				return _mValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.IsUserInputChangedEventHandler obj = mValue_IsUserInputChanged;
				IUnifiedValue.ChangedEventHandler obj2 = mValue_Changed;
				IUnifiedValue.ErrorstateChangedEventHandler obj3 = delegate
				{
					mValue_ErrorstateChanged();
				};
				if (_mValue != null)
				{
					_mValue.IsUserInputChanged -= obj;
					_mValue.Changed -= obj2;
					_mValue.ErrorstateChanged -= obj3;
				}
				_mValue = value;
				if (_mValue != null)
				{
					_mValue.IsUserInputChanged += obj;
					_mValue.Changed += obj2;
					_mValue.ErrorstateChanged += obj3;
				}
			}
		}

		private virtual TextBox mTextBox
		{
			get
			{
				return _mTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mTextBox_Leave;
				KeyEventHandler value3 = mTextBox_KeyDown;
				EventHandler value4 = mTextBox_Enter;
				KeyPressEventHandler value5 = mTextBox_KeyPress;
				if (_mTextBox != null)
				{
					_mTextBox.Leave -= value2;
					_mTextBox.KeyDown -= value3;
					_mTextBox.Enter -= value4;
					_mTextBox.KeyPress -= value5;
				}
				_mTextBox = value;
				if (_mTextBox != null)
				{
					_mTextBox.Leave += value2;
					_mTextBox.KeyDown += value3;
					_mTextBox.Enter += value4;
					_mTextBox.KeyPress += value5;
				}
			}
		}

		private virtual CheckBox mCheckBox
		{
			get
			{
				return _mCheckBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mCheckBox_CheckStateChanged;
				if (_mCheckBox != null)
				{
					_mCheckBox.CheckStateChanged -= value2;
				}
				_mCheckBox = value;
				if (_mCheckBox != null)
				{
					_mCheckBox.CheckStateChanged += value2;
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
				KeyEventHandler value2 = mCombobox_KeyDown;
				KeyPressEventHandler value3 = mCombobox_KeyPress;
				EventHandler value4 = mCombobox_SelectedIndexChanged;
				EventHandler value5 = mCombobox_Leave;
				if (_mCombobox != null)
				{
					_mCombobox.KeyDown -= value2;
					_mCombobox.KeyPress -= value3;
					_mCombobox.SelectedIndexChanged -= value4;
					_mCombobox.Leave -= value5;
				}
				_mCombobox = value;
				if (_mCombobox != null)
				{
					_mCombobox.KeyDown += value2;
					_mCombobox.KeyPress += value3;
					_mCombobox.SelectedIndexChanged += value4;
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
				EventHandler value2 = mLabel_DoubleClick;
				EventHandler value3 = mLabel_Change;
				EventHandler value4 = mLabel_EnabledChanged;
				if (_mLabel != null)
				{
					_mLabel.DoubleClick -= value2;
					_mLabel.TextChanged -= value3;
					_mLabel.EnabledChanged -= value4;
				}
				_mLabel = value;
				if (_mLabel != null)
				{
					_mLabel.DoubleClick += value2;
					_mLabel.TextChanged += value3;
					_mLabel.EnabledChanged += value4;
				}
			}
		}

		private virtual TextBox mLabelOverwriteTextBox
		{
			get
			{
				return _mLabelOverwriteTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mLabelOverwriteTextBox_Leave;
				KeyPressEventHandler value3 = mLabelOverwriteTextBox_KeyPress;
				KeyEventHandler value4 = mLabelOverwriteTextBox_KeyDown;
				if (_mLabelOverwriteTextBox != null)
				{
					_mLabelOverwriteTextBox.Leave -= value2;
					_mLabelOverwriteTextBox.KeyPress -= value3;
					_mLabelOverwriteTextBox.KeyDown -= value4;
				}
				_mLabelOverwriteTextBox = value;
				if (_mLabelOverwriteTextBox != null)
				{
					_mLabelOverwriteTextBox.Leave += value2;
					_mLabelOverwriteTextBox.KeyPress += value3;
					_mLabelOverwriteTextBox.KeyDown += value4;
				}
			}
		}

		public Color ColorIfCalculated
		{
			get
			{
				return mColorIfCalculated;
			}
			set
			{
				mColorIfCalculated = value;
				SetLabelColor();
			}
		}

		internal bool ShowErrorsWhenDisabled
		{
			get
			{
				return mShowErrorsWhenDisabled;
			}
			set
			{
				mShowErrorsWhenDisabled = value;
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

		public event CalculationRequiredEventHandler CalculationRequired
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				CalculationRequiredEvent = (CalculationRequiredEventHandler)Delegate.Combine(CalculationRequiredEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				CalculationRequiredEvent = (CalculationRequiredEventHandler)Delegate.Remove(CalculationRequiredEvent, value);
			}
		}

		public CGUIValue()
		{
			mInitializing = false;
			mColorIfCalculated = Color.Moccasin;
			disposedValue = false;
			mInitializing = true;
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += UnitTypeHasChanged;
			mInitializing = false;
			mToolTip = new ToolTip();
		}

		protected override void Finalize()
		{
			_ = mValue;
			Dispose();
			base.Finalize();
		}

		private bool DebugCondition()
		{
			if (mValue == null || Operators.CompareString(mValue.Label, "[cP]", TextCompare: false) != 0)
			{
				return false;
			}
			return true;
		}

		public CGUIValue Init(IUnifiedValue aValue, IErrorHandlerStrategy aErrorHandler, eValueType oValueType = eValueType.vtText)
		{
			mInitializing = true;
			mFireComboBoxClickEvent = false;
			mValue = (CValue)aValue;
			mErrorHandler = aErrorHandler;
			mValueType = oValueType;
			mFireComboBoxClickEvent = true;
			mInitializing = false;
			return this;
		}

		public void ChangeUnitTypeLabelText(string aNewLabelText)
		{
			if (mUnitTypeLabel != null)
			{
				mUnitTypeLabel.Text = aNewLabelText;
				UpdateUnitTypeLabel();
			}
		}

		public void ChangeToolTipText(string aNewToolTipText)
		{
			if (mValue != null)
			{
				mValue.ToolTipInformation = aNewToolTipText;
				if (mTextBox != null)
				{
					mToolTip.SetToolTip(mTextBox, mValue.ToolTipInformation);
				}
				if (mLabel != null)
				{
					mToolTip.SetToolTip(mLabel, mValue.ToolTipInformation + ", " + mValue.MinMaxToolTipInformation);
				}
				if (mCombobox != null)
				{
					mToolTip.SetToolTip(mCombobox, mValue.ToolTipInformation);
				}
				if (mCheckBox != null)
				{
					mToolTip.SetToolTip(mCheckBox, mValue.ToolTipInformation);
				}
			}
		}

		public void TakeValue()
		{
			mTextBox_Leave(mTextBox, new EventArgs());
		}

		public bool IsInitialized()
		{
			return mValue != null;
		}

		public CGUIValue ConnectUnitTypeLabel(Label aLabel)
		{
			_ = mUnitTypeLabel;
			mConnectedControlsNames = mConnectedControlsNames + "," + aLabel.Name;
			mUnitTypeLabel = aLabel;
			UpdateUnitTypeLabel();
			return this;
		}

		public CGUIValue ConnectTextBox(TextBox aTextBox, EventHandler aTextBoxLeave = null)
		{
			_ = mTextBox;
			mConnectedControlsNames = mConnectedControlsNames + "," + aTextBox.Name;
			mTextBox = aTextBox;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(mTextBox);
			}
			mTextBox.Text = mValue.ValueAsString;
			mToolTip.SetToolTip(mTextBox, mValue.ToolTipInformation);
			GetValidValue(mTextBox);
			SetControlState(mTextBox);
			mTextBoxLeave = aTextBoxLeave;
			return this;
		}

		public CGUIValue ConnectLabel(Label aLabel, bool aUserCanChange = false, bool aShowErrorProvider = true, EventHandler aLabelTextChanged = null)
		{
			_ = mLabel;
			mConnectedControlsNames = mConnectedControlsNames + "," + aLabel.Name;
			mLabel = aLabel;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(mLabel);
			}
			mLabel.Text = mValue.ValueAsString;
			mShowErrorProvider = aShowErrorProvider;
			UpdateLabelToolTip();
			CheckLabelOutOfConstraint();
			SetControlState(mLabel);
			mUserCanChangeLabelValue = aUserCanChange;
			SetLabelColor();
			mLabelTextChanged = aLabelTextChanged;
			return this;
		}

		private void UpdateLabelToolTip()
		{
			if (mLabel != null && mToolTip != null)
			{
				mToolTip.SetToolTip(mLabel, mValue.ToolTipInformation + ", " + mValue.MinMaxToolTipInformation);
			}
		}

		public CGUIValue ConnectComboBox(ComboBox aComboBox, EventHandler aComboBoxLeave = null, EventHandler aComboBoxSelectedIndexPostValueChanged = null, EventHandler aComboBoxSelectedIndexPreValueChanged = null, Action aOnUnitTypeChanged = null)
		{
			mConnectedControlsNames = mConnectedControlsNames + "," + aComboBox.Name;
			mCombobox = aComboBox;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(mCombobox);
			}
			checked
			{
				switch (mCombobox.DropDownStyle)
				{
				case ComboBoxStyle.DropDown:
					mCombobox.Text = mValue.ValueAsString;
					break;
				case ComboBoxStyle.Simple:
					mCombobox.Text = mValue.ValueAsString;
					break;
				case ComboBoxStyle.DropDownList:
				{
					short num = (short)mCombobox.Items.Count;
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mValue.ValueAsString, TextCompare: false) == 0)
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
				mToolTip.SetToolTip(mCombobox, mValue.ToolTipInformation);
				GetValidValue(mCombobox);
				SetControlState(mCombobox);
				mComboBoxLeave = aComboBoxLeave;
				mComboBoxSelectedIndexChangedPostValueChanged = aComboBoxSelectedIndexPostValueChanged;
				mComboBoxSelectedIndexChangedPreValueChanged = aComboBoxSelectedIndexPreValueChanged;
				mOnUnitTypeChanged = aOnUnitTypeChanged;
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
					if (mCombobox.DropDownStyle == ComboBoxStyle.DropDownList)
					{
						short num = (short)(mCombobox.Items.Count - 1);
						for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
						{
							if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mValue.ValueAsString, TextCompare: false) == 0)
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
						mCombobox.Text = mValue.ValueAsString;
					}
				}
				mInitializing = false;
			}
		}

		public void DisplayErrorOrWarning()
		{
			mValue_ErrorstateChanged();
		}

		private void mCheckBox_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !_0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub = true;
				if (mValue.get_UnifiedValue(aForceThrough: false) != (double)mCheckBox.CheckState)
				{
					mValue.set_UnifiedValue(aForceThrough: false, (double)(0 - ((mCheckBox.CheckState != CheckState.Unchecked) ? 1 : 0)));
				}
				_0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub = false;
			}
		}

		private void mCombobox_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub = true;
				if (mValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				if (Operators.CompareString(mCombobox.Text, "", TextCompare: false) == 0)
				{
					mCombobox.Text = "0";
				}
				if (mFireComboBoxClickEvent & ((mValue.get_UnifiedValue(aForceThrough: false) != Conversions.ToDouble(mCombobox.Text)) | (mValue.State == ErrorState.esError) | (mValue.State == ErrorState.esWarning)))
				{
					ResetErrorsAndWarnings(mCombobox);
				}
				if (mComboBoxSelectedIndexChangedPreValueChanged != null)
				{
					mComboBoxSelectedIndexChangedPreValueChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
				}
				mValue.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mCombobox.Text));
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

		private void mCombobox_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short aKeyCode = (short)eventArgs.KeyCode;
				short num = (short)unchecked((int)eventArgs.KeyData / 65536);
				HandleKeyDownEvent(aKeyCode);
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

		private void HandleKeyPressEvent(Control aControl, ref short KeyAscii)
		{
			if (mUserInputLocked)
			{
				KeyAscii = 0;
				return;
			}
			switch (mValueType)
			{
			case eValueType.vtText:
				break;
			case eValueType.vtInteger:
			{
				short num2 = KeyAscii;
				if ((num2 < 48 || num2 > 57) && num2 != 8)
				{
					KeyAscii = 0;
				}
				break;
			}
			case eValueType.vtNumeric:
			{
				short num = KeyAscii;
				if ((num >= 48 && num <= 57) || num == 8 || num == 110 || num == 44 || num == 46 || num == 69 || num == 45)
				{
					if (aControl is TextBox && ((KeyAscii == 44) | (KeyAscii == 46) | (KeyAscii == 110)) && ((TextBox)aControl).SelectionLength != Strings.Len(aControl.Text) && Strings.InStr(aControl.Text, Conversions.ToString(Strings.ChrW(KeyAscii))) > 0)
					{
						((TextBox)aControl).SelectionStart = Strings.InStr(aControl.Text, Conversions.ToString(Strings.ChrW(KeyAscii)));
						KeyAscii = 0;
					}
				}
				else
				{
					KeyAscii = 0;
				}
				break;
			}
			default:
				Information.Err().Raise(-1, this, "ValueType " + Conversions.ToString((int)mValueType) + " not defined.");
				break;
			}
		}

		private void mCombobox_Leave(object eventSender, EventArgs eventArgs)
		{
			if (_0024STATIC_0024mCombobox_Leave_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mCombobox_Leave_002420211C123D_0024inSub = true;
			if (mValue == null)
			{
				Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
			}
			eValueType eValueType = mValueType;
			if (eValueType == eValueType.vtNumeric && Operators.CompareString(mCombobox.Text, "", TextCompare: false) == 0)
			{
				switch (mCombobox.DropDownStyle)
				{
				case ComboBoxStyle.Simple:
				case ComboBoxStyle.DropDown:
					mCombobox.Text = "0";
					break;
				case ComboBoxStyle.DropDownList:
					mCombobox.SelectedIndex = 0;
					break;
				}
			}
			if (!mCombobox.Enabled)
			{
				_0024STATIC_0024mCombobox_Leave_002420211C123D_0024inSub = false;
				return;
			}
			if (mdlSupport.IsReallyNumeric(mCombobox.Text))
			{
				mValue.set_UnifiedValue(aForceThrough: false, GetValidValue(mCombobox));
			}
			if (mComboBoxLeave != null)
			{
				mComboBoxLeave(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
			}
			_0024STATIC_0024mCombobox_Leave_002420211C123D_0024inSub = false;
		}

		private void mLabel_Change(object eventSender, EventArgs eventArgs)
		{
			if (_0024STATIC_0024mLabel_Change_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mLabel_Change_002420211C123D_0024inSub = true;
			if (mValue == null)
			{
				Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
			}
			if (mValueType != 0)
			{
			}
			ResetErrorsAndWarnings(mLabel);
			if ((Operators.CompareString(Strings.UCase(mLabel.Text), "N/A", TextCompare: false) == 0) | (Strings.Len(mLabel.Text) == 0))
			{
				mValue.ValueIsNA = true;
			}
			else
			{
				mValue.ValueIsNA = false;
				if (!mValue.IsExceeded)
				{
					mLabel.ForeColor = Color.Black;
					mLabel.Font = mdlSupport.ChangeFontstyleBold(mLabel.Font, aSetBold: false);
				}
				else
				{
					mLabel.ForeColor = Color.Red;
					mLabel.Font = mdlSupport.ChangeFontstyleBold(mLabel.Font, aSetBold: true);
				}
			}
			if (mLabelTextChanged != null)
			{
				mLabelTextChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
			}
			_0024STATIC_0024mLabel_Change_002420211C123D_0024inSub = false;
		}

		public void Enabled(bool aEnabled)
		{
			if (mTextBox != null)
			{
				mTextBox.Enabled = aEnabled;
				if (!aEnabled)
				{
					if (mErrorHandler != null)
					{
						mErrorHandler.ResetError(mTextBox);
					}
					mTextBox.Text = "N/A";
				}
			}
			if (mCheckBox != null)
			{
				mCheckBox.Enabled = aEnabled;
				if (!aEnabled && mErrorHandler != null)
				{
					mErrorHandler.ResetError(mCheckBox);
				}
			}
			if (mCombobox != null)
			{
				mCombobox.Enabled = aEnabled;
				if (!aEnabled && mErrorHandler != null)
				{
					mErrorHandler.ResetError(mCombobox);
				}
			}
			if (mLabel != null)
			{
				mLabel.Enabled = aEnabled;
				if (!aEnabled && mErrorHandler != null)
				{
					mErrorHandler.ResetError(mLabel);
				}
			}
			if (aEnabled)
			{
				mValue_Changed(mValue, new ValueChangedEventArgs<double>(mValue.get_RawValue(mdlSulcolGlobals.UnitType.US)));
			}
		}

		public void Locked(bool aLocked)
		{
			if (mTextBox != null)
			{
				mTextBox.ReadOnly = aLocked;
				if (aLocked)
				{
					mTextBox.ForeColor = SystemColors.GrayText;
				}
				else
				{
					mTextBox.ForeColor = Color.Black;
				}
			}
			if (mCombobox != null)
			{
				mCombobox.Enabled = aLocked;
			}
		}

		public void UserInputLocked(bool aLocked)
		{
			mUserInputLocked = aLocked;
		}

		private void mLabel_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			if (mUserCanChangeLabelValue)
			{
				mValue.IsUserInput = true;
				TextBox textBox = new TextBox();
				textBox.Name = "txtEditable" + mLabel.Name;
				mLabel.Parent.Controls.Add(textBox);
				mLabelOverwriteTextBox = textBox;
				TextBox textBox2 = mLabelOverwriteTextBox;
				if (mLabel.Parent != null)
				{
					textBox2.Parent = mLabel.Parent;
				}
				textBox2.MaxLength = 6;
				textBox2.Text = mLabel.Text;
				textBox2.Top = mLabel.Top;
				textBox2.Width = mLabel.Width;
				textBox2.Left = mLabel.Left;
				textBox2.Height = mLabel.Height;
				textBox2.Visible = true;
				textBox2.BringToFront();
				mdlSupport.MarkAndFocus(mLabelOverwriteTextBox);
				textBox2 = null;
			}
		}

		public void Visible(bool aVisible)
		{
			if (mLabel != null)
			{
				mLabel.Visible = aVisible;
			}
			if (mUnitTypeLabel != null)
			{
				mUnitTypeLabel.Visible = aVisible;
			}
			if (mTextBox != null)
			{
				mTextBox.Visible = aVisible;
			}
			if (mCombobox != null)
			{
				mCombobox.Visible = aVisible;
			}
			if (mCheckBox != null)
			{
				mCheckBox.Visible = aVisible;
			}
		}

		public void SetValueCalculated()
		{
			if (mValue != null && mValue.IsUserInput)
			{
				ColorLabelAsCalculated();
				mValue.IsUserInput = false;
			}
		}

		private void mLabelOverwriteTextBox_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			if (eventArgs.KeyCode == Keys.Return)
			{
				SendKeys.Send("{tab}");
			}
		}

		private void mLabelOverwriteTextBox_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short KeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			HandleKeyPressEvent(mLabelOverwriteTextBox, ref KeyAscii);
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void mLabel_EnabledChanged(object sender, EventArgs e)
		{
			SetLabelColor();
		}

		private void mLabelOverwriteTextBox_Leave(object eventSender, EventArgs eventArgs)
		{
			if (Operators.CompareString(mLabelOverwriteTextBox.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ColorLabelAsCalculated();
			}
			else
			{
				mValue.SetUnifiedValue(Conversions.ToDouble(mLabelOverwriteTextBox.Text));
				ColorLabelAsUserInput();
			}
			mLabelOverwriteTextBox.Visible = false;
			mLabel.FindForm().Controls.RemoveByKey("txtEditable" + mLabel.Name);
			mLabelOverwriteTextBox = null;
			CalculationRequiredEvent?.Invoke();
		}

		private void SetLabelColor()
		{
			if (mValue.IsUserInput)
			{
				ColorLabelAsUserInput();
			}
			else
			{
				ColorLabelAsCalculated();
			}
		}

		private void ColorLabelAsCalculated(bool aOnlySetToCalculated = false)
		{
			if (!aOnlySetToCalculated)
			{
				mValue.IsUserInput = false;
			}
			if (mLabel != null && mUserCanChangeLabelValue)
			{
				Label label = mLabel;
				object obj = Interaction.IIf(mLabel.Enabled, mColorIfCalculated, Color.LightGray);
				Color color = default(Color);
				label.BackColor = ((obj != null) ? ((Color)obj) : color);
			}
		}

		private void ColorLabelAsUserInput()
		{
			if (mLabel != null && mUserCanChangeLabelValue)
			{
				Label label = mLabel;
				object obj = Interaction.IIf(mLabel.Enabled, Color.MintCream, Color.LightSteelBlue);
				Color color = default(Color);
				label.BackColor = ((obj != null) ? ((Color)obj) : color);
				mValue.IsUserInput = true;
			}
		}

		private void mTextBox_Leave(object eventSender, EventArgs eventArgs)
		{
			if (_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = true;
			if (mValue == null)
			{
				Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
			}
			eValueType eValueType = mValueType;
			if (eValueType == eValueType.vtNumeric && Operators.CompareString(mTextBox.Text, "", TextCompare: false) == 0)
			{
				mTextBox.Text = "0";
			}
			if (!mTextBox.Enabled)
			{
				_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = false;
				return;
			}
			if (mdlSupport.IsReallyNumeric(mTextBox.Text))
			{
				mValue.set_UnifiedValue(aForceThrough: true, GetValidValue(mTextBox));
			}
			else
			{
				mValue.SetRawValue(0.0);
			}
			if (mTextBoxLeave != null)
			{
				mTextBoxLeave(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
			}
			_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = false;
		}

		private double GetValidValue(Control aControl)
		{
			if (DebugCondition())
			{
				aControl = aControl;
			}
			double result;
			if (mdlSupport.IsReallyNumeric(aControl.Text))
			{
				result = Conversions.ToDouble(aControl.Text);
				ResetErrorsAndWarnings(aControl, aCheckFirst: true);
				if ((Conversions.ToDouble(aControl.Text) == 0.0) & (mValue.ConstraintValueMinUs == Limit.GREATER_ZERO))
				{
					mValue.ErrorMessage = "The value must be > 0: " + mValue.MinMaxToolTipInformation;
					result = 0.0;
				}
				else if (Conversions.ToDouble(aControl.Text) - mValue.ConstraintValueMin < -1E-30)
				{
					mValue.ErrorMessage = "The value is smaller than the allowed min: " + mValue.MinMaxToolTipInformation;
					result = mValue.ConstraintValueMin;
				}
				else if (Conversions.ToDouble(aControl.Text) - mValue.ConstraintValueMax > 1E-09)
				{
					mValue.ErrorMessage = "The value is bigger than the allowed max: " + mValue.MinMaxToolTipInformation;
					result = mValue.ConstraintValueMax;
				}
				else if ((Conversions.ToDouble(aControl.Text) == 0.0) & (mValue.ConstraintValueMinUs == Limit.GREATER_ZERO))
				{
					mValue.WarningMessage = "The value should be > 0: " + mValue.WarnMinMaxToolTipInformation;
				}
				else if (Conversions.ToDouble(aControl.Text) - mValue.WarnConstraintValueMin < -1E-30)
				{
					mValue.WarningMessage = "The value is too small: " + mValue.WarnMinMaxToolTipInformation;
				}
				else if (Conversions.ToDouble(aControl.Text) - mValue.WarnConstraintValueMax > 1E-09)
				{
					mValue.WarningMessage = "The value is too big: " + mValue.WarnMinMaxToolTipInformation;
				}
			}
			else
			{
				result = 0.0;
			}
			return result;
		}

		private void CheckLabelOutOfConstraint()
		{
			if (mLabel == null || (mValue.ValueIsNA | mValue.IsExceeded | double.IsInfinity(mValue.get_RawValue(mdlSulcolGlobals.UnitType.US))))
			{
				return;
			}
			double result;
			if (mShowErrorProvider & mdlSupport.IsReallyNumeric(mLabel.Text))
			{
				if (Conversions.ToDouble(mLabel.Text) - mValue.ConstraintValueMin < -1E-30)
				{
					mValue.ErrorMessage = "The value is smaller than the allowed min: " + mValue.MinMaxToolTipInformation;
				}
				else if (Conversions.ToDouble(mLabel.Text) - mValue.ConstraintValueMax > 1E-09)
				{
					mValue.ErrorMessage = "The value is bigger than the allowed max: " + mValue.MinMaxToolTipInformation;
				}
				else if (Conversions.ToDouble(mLabel.Text) - mValue.WarnConstraintValueMin < -1E-30)
				{
					mValue.WarningMessage = "The value is too small: " + mValue.WarnMinMaxToolTipInformation;
				}
				else if (Conversions.ToDouble(mLabel.Text) - mValue.WarnConstraintValueMax > 1E-09)
				{
					mValue.WarningMessage = "The value is too big: " + mValue.WarnMinMaxToolTipInformation;
				}
			}
			else if (!double.TryParse(mLabel.Text, out result) || !mValue.InRange(result))
			{
				mLabel.ForeColor = Color.Red;
				mLabel.Font = mdlSupport.ChangeFontstyleBold(mLabel.Font, aSetBold: true);
				mValue.State = ErrorState.esWarning;
			}
			else
			{
				mLabel.ForeColor = Color.Black;
				mLabel.Font = mdlSupport.ChangeFontstyleBold(mLabel.Font, aSetBold: false);
				if (mValue.State == ErrorState.esWarning)
				{
					mValue.State = ErrorState.esNone;
				}
			}
		}

		private void UnitTypeHasChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			if (!disposedValue)
			{
				if (mValue != null)
				{
					mValue_Changed(mValue, new ValueChangedEventArgs<double>(mValue.get_RawValue(mdlSulcolGlobals.UnitType.US)));
				}
				UpdateUnitTypeLabel();
				UpdateLabelToolTip();
				if (mOnUnitTypeChanged != null)
				{
					mOnUnitTypeChanged();
				}
			}
		}

		public void ForceGuiElementChange()
		{
			if (mTextBox != null)
			{
				mTextBox.Text = mValue.ValueAsString;
			}
		}

		public void RaiseValueChanged()
		{
			if (mValue != null)
			{
				mValue_Changed(mValue, EventArgs.Empty);
			}
		}

		private void mValue_Changed(object aSender, EventArgs aArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short selectionStart = default(short);
			short num5 = default(short);
			short num6 = default(short);
			bool gIgnoreEvents = default(bool);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							if (_0024STATIC_0024mValue_Changed_002420211C123D_0024inSub)
							{
								goto end_IL_0000;
							}
							goto IL_0010;
						case 890:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_0010;
									case 5:
										goto IL_001a;
									case 6:
										goto IL_0025;
									case 7:
										goto IL_0035;
									case 8:
										goto IL_0045;
									case 9:
										goto IL_005e;
									case 10:
										goto IL_006e;
									case 11:
									case 12:
									case 13:
										goto IL_007f;
									case 14:
										goto IL_008b;
									case 15:
									case 16:
										goto IL_00bd;
									case 17:
										goto IL_00cc;
									case 19:
									case 21:
										goto IL_00f1;
									case 23:
									case 24:
										goto IL_0110;
									case 26:
									case 27:
										goto IL_012f;
									case 28:
										goto IL_014a;
									case 29:
										goto IL_016e;
									case 30:
										goto IL_0179;
									case 31:
										goto IL_0183;
									case 32:
										goto IL_018d;
									case 33:
										goto IL_019d;
									case 34:
										goto IL_01a7;
									case 36:
									case 37:
										goto IL_01b4;
									case 18:
									case 22:
									case 25:
									case 35:
									case 38:
									case 39:
										goto IL_01c2;
									case 40:
									case 41:
										goto IL_01d3;
									case 42:
										goto IL_01df;
									case 43:
										goto IL_0202;
									case 44:
									case 45:
										goto IL_0213;
									case 46:
										goto IL_022d;
									case 47:
										goto IL_0237;
									case 48:
									case 49:
										goto IL_0241;
									case 50:
										goto IL_024b;
									case 51:
										goto IL_0255;
									case 52:
										goto end_IL_0000_3;
									case 54:
										num = 54;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 53:
									case 55:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_0255:
							num = 51;
							mValue_ErrorstateChanged();
							break;
							IL_0010:
							num = 4;
							_0024STATIC_0024mValue_Changed_002420211C123D_0024inSub = true;
							goto IL_001a;
							IL_001a:
							num = 5;
							if (mTextBox != null)
							{
								goto IL_0025;
							}
							goto IL_007f;
							IL_0025:
							num = 6;
							if (mTextBox.Enabled)
							{
								goto IL_0035;
							}
							goto IL_007f;
							IL_0035:
							num = 7;
							selectionStart = (short)mTextBox.SelectionStart;
							goto IL_0045;
							IL_0045:
							num = 8;
							mTextBox.Text = mValue.ValueAsString;
							goto IL_005e;
							IL_005e:
							num = 9;
							mTextBox.SelectionStart = selectionStart;
							goto IL_006e;
							IL_006e:
							num = 10;
							GetValidValue(mTextBox);
							goto IL_007f;
							IL_007f:
							num = 13;
							if (mCheckBox != null)
							{
								goto IL_008b;
							}
							goto IL_00bd;
							IL_008b:
							num = 14;
							mCheckBox.CheckState = unchecked((CheckState)Math.Abs(0 - ((mValue.get_UnifiedValue(aForceThrough: false) != 0.0) ? 1 : 0)));
							goto IL_00bd;
							IL_00bd:
							num = 16;
							if (mCombobox != null)
							{
								goto IL_00cc;
							}
							goto IL_01d3;
							IL_00cc:
							num = 17;
							switch (mCombobox.DropDownStyle)
							{
							case ComboBoxStyle.DropDown:
								break;
							case ComboBoxStyle.Simple:
								goto IL_0110;
							case ComboBoxStyle.DropDownList:
								goto IL_012f;
							default:
								goto IL_01c2;
							}
							goto IL_00f1;
							IL_012f:
							num = 27;
							num5 = (short)mCombobox.Items.Count;
							num6 = 0;
							goto IL_01bd;
							IL_01bd:
							if (num6 <= num5)
							{
								goto IL_014a;
							}
							goto IL_01c2;
							IL_014a:
							num = 28;
							if (Operators.CompareString(Support.GetItemString(mCombobox, num6), mValue.ValueAsString, TextCompare: false) == 0)
							{
								goto IL_016e;
							}
							goto IL_01b4;
							IL_016e:
							num = 29;
							mFireComboBoxClickEvent = false;
							goto IL_0179;
							IL_0179:
							num = 30;
							gIgnoreEvents = mdlSulcolGlobals.gIgnoreEvents;
							goto IL_0183;
							IL_0183:
							num = 31;
							mdlSulcolGlobals.gIgnoreEvents = true;
							goto IL_018d;
							IL_018d:
							num = 32;
							mCombobox.SelectedIndex = num6;
							goto IL_019d;
							IL_019d:
							num = 33;
							mdlSulcolGlobals.gIgnoreEvents = gIgnoreEvents;
							goto IL_01a7;
							IL_01a7:
							num = 34;
							mFireComboBoxClickEvent = true;
							goto IL_01c2;
							IL_01b4:
							num = 37;
							num6 = (short)unchecked(num6 + 1);
							goto IL_01bd;
							IL_0110:
							num = 24;
							mCombobox.Text = mValue.ValueAsString;
							goto IL_01c2;
							IL_00f1:
							num = 21;
							mCombobox.Text = mValue.ValueAsString;
							goto IL_01c2;
							IL_01c2:
							num = 39;
							GetValidValue(mCombobox);
							goto IL_01d3;
							IL_01d3:
							num = 41;
							if (mLabel != null)
							{
								goto IL_01df;
							}
							goto IL_0241;
							IL_01df:
							num = 42;
							if (Operators.CompareString(mLabel.Text, mValue.ValueAsString, TextCompare: false) == 0)
							{
								goto IL_0202;
							}
							goto IL_0213;
							IL_0202:
							num = 43;
							ResetErrorsAndWarnings(mLabel, aCheckFirst: true);
							goto IL_0213;
							IL_0213:
							num = 45;
							mLabel.Text = mValue.ValueAsString;
							goto IL_022d;
							IL_022d:
							num = 46;
							UpdateLabelToolTip();
							goto IL_0237;
							IL_0237:
							num = 47;
							CheckLabelOutOfConstraint();
							goto IL_0241;
							IL_0241:
							num = 49;
							UpdateUnitTypeLabel();
							goto IL_024b;
							IL_024b:
							num = 50;
							UpdateLabelToolTip();
							goto IL_0255;
							end_IL_0000_3:
							break;
						}
						num = 52;
						_0024STATIC_0024mValue_Changed_002420211C123D_0024inSub = false;
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 890;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void mValue_ErrorstateChanged()
		{
			if (!_0024STATIC_0024mValue_ErrorstateChanged_00242001_0024inSub)
			{
				_0024STATIC_0024mValue_ErrorstateChanged_00242001_0024inSub = true;
				SetControlState(mTextBox);
				SetControlState(mCombobox);
				SetControlState(mCheckBox);
				SetControlState(mLabel);
				_0024STATIC_0024mValue_ErrorstateChanged_00242001_0024inSub = false;
			}
		}

		private void mValue_IsUserInputChanged(object aSender, EventArgs aEventArgs)
		{
			SetLabelColor();
		}

		public void UpdateUnitTypeLabel()
		{
			if (mUnitTypeLabel != null)
			{
				if (mValue.Label == null)
				{
					mUnitTypeLabel.Text = Regex.Replace(mUnitTypeLabel.Text, "\\[[^\\]]*\\]", string.Empty);
				}
				else
				{
					mUnitTypeLabel.Text = Regex.Replace(mUnitTypeLabel.Text, "\\[[^\\]]*\\]", mValue.Label);
				}
			}
		}

		private void SetControlState(Control aControl)
		{
			if (aControl == null || (!mShowErrorsWhenDisabled & !aControl.Enabled))
			{
				return;
			}
			if (Operators.CompareString(Versioned.TypeName(aControl), "TextBox", TextCompare: false) == 0 && !aControl.Enabled)
			{
				mValue.ErrorMessage = "";
				mValue.WarningMessage = "";
			}
			else if (mErrorHandler != null)
			{
				if (mValue.State == ErrorState.esError)
				{
					mErrorHandler.SetError(aControl, mValue.ErrorMessage, mValue.State);
					aControl.ForeColor = Color.Red;
					aControl.Font = mdlSupport.ChangeFontstyleBold(aControl.Font, aSetBold: true);
				}
				else if (mValue.State == ErrorState.esWarning)
				{
					mErrorHandler.SetWarning(aControl, mValue.WarningMessage, mValue.State);
					aControl.ForeColor = Color.Red;
					aControl.Font = mdlSupport.ChangeFontstyleBold(aControl.Font, aSetBold: true);
				}
				else if (mValue.State == ErrorState.esNone)
				{
					ResetErrorsAndWarnings(aControl);
					aControl.ForeColor = Color.Black;
					aControl.Font = mdlSupport.ChangeFontstyleBold(aControl.Font, aSetBold: false);
				}
			}
		}

		private void mTextBox_Enter(object eventSender, EventArgs eventArgs)
		{
			if ((mValue.State == ErrorState.esWarning) | (mValue.State == ErrorState.esNone))
			{
				ResetErrorsAndWarnings(mTextBox);
				mValue.RaiseChanged(mValue.get_RawValue(mdlSulcolGlobals.UnitType.US));
			}
			mdlSupport.MarkAndFocus(mTextBox, aFocus: false);
		}

		private void ResetErrorsAndWarnings(Control aControl, bool aCheckFirst = false)
		{
			if (aCheckFirst)
			{
				if (mErrorHandler != null)
				{
					if (Operators.CompareString(mValue.ErrorMessage, string.Empty, TextCompare: false) == 0)
					{
						mErrorHandler.ResetError(aControl);
					}
					if (Operators.CompareString(mValue.WarningMessage, string.Empty, TextCompare: false) == 0)
					{
						mErrorHandler.ResetWarning(aControl);
					}
				}
			}
			else
			{
				mValue.ErrorMessage = string.Empty;
				mValue.WarningMessage = string.Empty;
				if (mErrorHandler != null)
				{
					mErrorHandler.ResetError(aControl);
					mErrorHandler.ResetWarning(aControl);
				}
			}
		}

		private void mTextBox_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			HandleKeyDownEvent(checked((short)eventArgs.KeyCode));
		}

		private void HandleKeyDownEvent(short aKeyCode)
		{
			if (aKeyCode == 13)
			{
				SendKeys.Send("{tab}");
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

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				ColorLabelAsCalculated(aOnlySetToCalculated: true);
				mComboBoxLeave = null;
				mComboBoxSelectedIndexChangedPostValueChanged = null;
				mComboBoxSelectedIndexChangedPreValueChanged = null;
				mLabelTextChanged = null;
				mTextBoxLeave = null;
				mOnUnitTypeChanged = null;
				mValue = null;
				mTextBox = null;
				mCheckBox = null;
				mCombobox = null;
				mLabel = null;
				mLabelOverwriteTextBox = null;
				mUnitTypeModel.UnitTypeChanged -= UnitTypeHasChanged;
				mUnitTypeModel = null;
				mUnitTypeLabel = null;
				ClassExtensions.DisposeIfNotNothing(mToolTip);
				mToolTip = null;
				ClassExtensions.DisposeIfNotNothing(mErrorHandler);
				mErrorHandler = null;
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
			return text + mValue.ValueAsString;
		}
	}
}
