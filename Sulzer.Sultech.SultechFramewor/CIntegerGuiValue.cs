using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	public class CIntegerGuiValue : IDisposable
	{
		public delegate void ClickEventHandler();

		public delegate void ChangedEventHandler();

		private bool mInitializing;

		[AccessedThroughProperty("mIntegerValue")]
		private CIntegerValue _mIntegerValue;

		[AccessedThroughProperty("mTextBox")]
		private TextBox _mTextBox;

		[AccessedThroughProperty("mLabel")]
		private Label _mLabel;

		[AccessedThroughProperty("mCombobox")]
		private ComboBox _mCombobox;

		[AccessedThroughProperty("mScrollbar")]
		private VScrollBar _mScrollbar;

		[AccessedThroughProperty("mLabelOverwriteTextBox")]
		private TextBox _mLabelOverwriteTextBox;

		private double mKey;

		private IErrorHandlerStrategy mErrorHandler;

		private ClickEventHandler ClickEvent;

		private ChangedEventHandler ChangedEvent;

		private bool mFireComboBoxClickEvent;

		private bool mUseItemDataAsValue;

		private bool mUserCanChangeLabelValue;

		private bool mUserInputLocked;

		private bool mAttachScrollBar;

		private Color mColorIfCalculated;

		private EventHandler mComboBoxLeave;

		private EventHandler mComboBoxSelectedIndexChanged;

		private EventHandler mLabelTextChanged;

		private EventHandler mTextBoxLeave;

		private bool disposedValue;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mLabel_Change_00242001_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mIntegerValue_Changed_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mIntegerValue_ErrorstateChanged_00242001_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub;

		private virtual CIntegerValue mIntegerValue
		{
			get
			{
				return _mIntegerValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.IsUserInputChangedEventHandler obj = mIntegerValue_IsUserInputChanged;
				CIntegerValue.ChangedEventHandler obj2 = mIntegerValue_Changed;
				CIntegerValue.ErrorstateChangedEventHandler obj3 = delegate
				{
					mIntegerValue_ErrorstateChanged();
				};
				if (_mIntegerValue != null)
				{
					_mIntegerValue.IsUserInputChanged -= obj;
					_mIntegerValue.Changed -= obj2;
					_mIntegerValue.ErrorstateChanged -= obj3;
				}
				_mIntegerValue = value;
				if (_mIntegerValue != null)
				{
					_mIntegerValue.IsUserInputChanged += obj;
					_mIntegerValue.Changed += obj2;
					_mIntegerValue.ErrorstateChanged += obj3;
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
				EventHandler value3 = delegate
				{
					mLabel_Change();
				};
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

		private virtual ComboBox mCombobox
		{
			get
			{
				return _mCombobox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mCombobox_SelectedIndexChanged;
				EventHandler value3 = mCombobox_TextChanged;
				EventHandler value4 = mCombobox_Leave;
				if (_mCombobox != null)
				{
					_mCombobox.SelectedIndexChanged -= value2;
					_mCombobox.TextChanged -= value3;
					_mCombobox.Leave -= value4;
				}
				_mCombobox = value;
				if (_mCombobox != null)
				{
					_mCombobox.SelectedIndexChanged += value2;
					_mCombobox.TextChanged += value3;
					_mCombobox.Leave += value4;
				}
			}
		}

		private virtual VScrollBar mScrollbar
		{
			get
			{
				return _mScrollbar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ScrollEventHandler value2 = mScrollbar_Change;
				if (_mScrollbar != null)
				{
					_mScrollbar.Scroll -= value2;
				}
				_mScrollbar = value;
				if (_mScrollbar != null)
				{
					_mScrollbar.Scroll += value2;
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

		public void UserInputLocked(bool aLocked)
		{
			mUserInputLocked = aLocked;
		}

		public void AttachScrollbar()
		{
			mAttachScrollBar = true;
		}

		public CIntegerGuiValue Init(CIntegerValue aIntegerValue, IErrorHandlerStrategy aErrorHandler, bool aUseItemDataAsValue = false)
		{
			mInitializing = true;
			mFireComboBoxClickEvent = false;
			IsInitialized();
			mIntegerValue = aIntegerValue;
			mErrorHandler = aErrorHandler;
			mUseItemDataAsValue = aUseItemDataAsValue;
			mFireComboBoxClickEvent = true;
			mInitializing = false;
			return this;
		}

		public bool IsInitialized()
		{
			return mIntegerValue != null;
		}

		public CIntegerGuiValue ConnectTextBox(TextBox aTextBox, EventHandler aTextBoxLeave = null)
		{
			_ = mTextBox;
			mTextBox = aTextBox;
			mTextBox.MaxLength = 5;
			mTextBox.Text = mIntegerValue.ValueAsString;
			checked
			{
				if (mAttachScrollBar)
				{
					mScrollbar = new VScrollBar();
					mTextBox.Parent.Controls.Add(mScrollbar);
					VScrollBar vScrollBar = mScrollbar;
					vScrollBar.Maximum = mIntegerValue.ConstraintValueMin + vScrollBar.LargeChange - 1;
					vScrollBar.Minimum = mIntegerValue.ConstraintValueMax;
					vScrollBar.SmallChange = 1;
					short num = 1;
					vScrollBar.Maximum = vScrollBar.Maximum + num - vScrollBar.LargeChange;
					vScrollBar.LargeChange = num;
					vScrollBar.Top = mTextBox.Top;
					vScrollBar.Left = mTextBox.Right;
					vScrollBar.Height = mTextBox.Height;
					vScrollBar.Value = (int)Math.Round(mdlSupport.Min(int.Parse("0" + mTextBox.Text), vScrollBar.Minimum));
					vScrollBar.TabStop = false;
					vScrollBar.BringToFront();
					vScrollBar.Visible = true;
					vScrollBar = null;
					mTextBox.TextAlign = HorizontalAlignment.Right;
				}
				mTextBoxLeave = aTextBoxLeave;
				return this;
			}
		}

		public CIntegerGuiValue ConnectComboBox(ComboBox aComboBox, EventHandler aComboBoxLeave = null, EventHandler aComboBoxSelectedIndexChanged = null)
		{
			_ = mCombobox;
			mCombobox = aComboBox;
			checked
			{
				if (mUseItemDataAsValue)
				{
					short num = (short)(mCombobox.Items.Count - 1);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						if (Support.GetItemData(mCombobox, num2) == mIntegerValue.get_RawValue(aForceThrough: false))
						{
							mFireComboBoxClickEvent = false;
							mCombobox.SelectedIndex = num2;
							mFireComboBoxClickEvent = true;
							break;
						}
					}
				}
				else if (mCombobox.DropDownStyle == ComboBoxStyle.DropDownList)
				{
					short num3 = (short)(mCombobox.Items.Count - 1);
					for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
					{
						if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mIntegerValue.ValueAsString, TextCompare: false) == 0)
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
					mCombobox.Text = mIntegerValue.ValueAsString;
				}
				mComboBoxLeave = aComboBoxLeave;
				mComboBoxSelectedIndexChanged = aComboBoxSelectedIndexChanged;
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
					if (mUseItemDataAsValue)
					{
						short num = (short)(mCombobox.Items.Count - 1);
						for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
						{
							if (Support.GetItemData(mCombobox, num2) == mIntegerValue.get_RawValue(aForceThrough: false))
							{
								mFireComboBoxClickEvent = false;
								mCombobox.SelectedIndex = num2;
								mFireComboBoxClickEvent = true;
								break;
							}
						}
					}
					else if (mCombobox.DropDownStyle == ComboBoxStyle.DropDownList)
					{
						short num3 = (short)(mCombobox.Items.Count - 1);
						for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
						{
							if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mIntegerValue.ValueAsString, TextCompare: false) == 0)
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
						mCombobox.Text = mIntegerValue.ValueAsString;
					}
				}
				mInitializing = false;
			}
		}

		public CIntegerGuiValue ConnectLabel(Label aLabel, bool aUserCanChange = false, EventHandler aLabelTextChanged = null)
		{
			mLabel = aLabel;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(mLabel);
			}
			mLabel.Text = mIntegerValue.ValueAsString;
			SetControlState(mLabel);
			mUserCanChangeLabelValue = aUserCanChange;
			SetLabelColor();
			mLabelTextChanged = aLabelTextChanged;
			return this;
		}

		private void SetLabelColor()
		{
			if (mIntegerValue.IsUserInput)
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
				mIntegerValue.IsUserInput = false;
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
				mIntegerValue.IsUserInput = true;
			}
		}

		public void SetValueCalculated()
		{
			if (mIntegerValue != null && mIntegerValue.IsUserInput)
			{
				ColorLabelAsCalculated();
				mIntegerValue.IsUserInput = false;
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

		private void HandleKeyPressEvent(Control aControl, ref short KeyAscii)
		{
			if (mUserInputLocked)
			{
				KeyAscii = 0;
				return;
			}
			short num = KeyAscii;
			if ((num < 48 || num > 57) && num != 8)
			{
				KeyAscii = 0;
			}
		}

		private void mLabelOverwriteTextBox_Leave(object eventSender, EventArgs eventArgs)
		{
			if (Operators.CompareString(mLabelOverwriteTextBox.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ColorLabelAsCalculated();
			}
			else
			{
				mIntegerValue.set_RawValue(aForceThrough: true, checked((short)Conversions.ToInteger(mLabelOverwriteTextBox.Text)));
				ColorLabelAsUserInput();
			}
			mLabelOverwriteTextBox.Visible = false;
			mLabel.FindForm().Controls.RemoveByKey("txtEditable" + mLabel.Name);
			mLabelOverwriteTextBox = null;
			if (mLabelTextChanged != null)
			{
				mLabelTextChanged(mLabel, EventArgs.Empty);
			}
		}

		public void DisplayErrorOrWarning()
		{
			mIntegerValue_ErrorstateChanged();
		}

		protected override void Finalize()
		{
			if (mScrollbar != null)
			{
				mTextBox.FindForm().Controls.Remove(mScrollbar);
			}
			mIntegerValue = null;
			mTextBox = null;
			mLabel = null;
			mCombobox = null;
			mScrollbar = null;
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			base.Finalize();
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
			checked
			{
				if (!mInitializing && !_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub)
				{
					_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub = true;
					if (mIntegerValue == null)
					{
						Information.Err().Raise(-1, null, "CGUIValue is not initialized.");
					}
					ResetErrorsAndWarnings(mCombobox);
					if (mUseItemDataAsValue)
					{
						mIntegerValue.set_RawValue(aForceThrough: false, (short)int.Parse(Conversions.ToString(Support.GetItemData(mCombobox, mCombobox.SelectedIndex))));
					}
					else
					{
						mIntegerValue.set_RawValue(aForceThrough: false, (short)Math.Round(Conversion.Val(mCombobox.Text)));
					}
					_0024STATIC_0024mCombobox_TextChanged_002420211C123D_0024inSub = false;
				}
			}
		}

		private void mCombobox_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing || _0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub = true;
			if (mIntegerValue == null)
			{
				Information.Err().Raise(-1, null, "CGUIValue is not initialized.");
			}
			if (mCombobox.SelectedIndex == -1)
			{
				mCombobox.SelectedIndex = 0;
			}
			checked
			{
				if (mUseItemDataAsValue)
				{
					if (mFireComboBoxClickEvent && mIntegerValue.get_RawValue(aForceThrough: false) != Support.GetItemData(mCombobox, mCombobox.SelectedIndex))
					{
						ResetErrorsAndWarnings(mCombobox);
					}
					mIntegerValue.set_RawValue(aForceThrough: false, (short)Support.GetItemData(mCombobox, mCombobox.SelectedIndex));
				}
				else
				{
					if (mFireComboBoxClickEvent && (double)mIntegerValue.get_RawValue(aForceThrough: false) != Conversion.Val(mCombobox.Text))
					{
						ResetErrorsAndWarnings(mCombobox);
					}
					mIntegerValue.set_RawValue(aForceThrough: false, (short)Math.Round(Conversion.Val(mCombobox.Text)));
				}
				if (mFireComboBoxClickEvent)
				{
					ClickEvent?.Invoke();
					if (mComboBoxSelectedIndexChanged != null)
					{
						mComboBoxSelectedIndexChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
					}
				}
				_0024STATIC_0024mCombobox_SelectedIndexChanged_002420211C123D_0024inSub = false;
			}
		}

		private void mLabel_EnabledChanged(object sender, EventArgs e)
		{
			SetLabelColor();
		}

		private void mLabel_Change()
		{
			if (!_0024STATIC_0024mLabel_Change_00242001_0024inSub)
			{
				_0024STATIC_0024mLabel_Change_00242001_0024inSub = true;
				if (mIntegerValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				if ((double)mIntegerValue.get_RawValue(aForceThrough: false) != Conversion.Val(mLabel.Text))
				{
					mIntegerValue.set_RawValue(aForceThrough: false, checked((short)Math.Round(Conversion.Val(mLabel.Text))));
				}
				_0024STATIC_0024mLabel_Change_00242001_0024inSub = false;
			}
		}

		private void mLabel_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			if (mUserCanChangeLabelValue)
			{
				mIntegerValue.IsUserInput = true;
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

		private void mIntegerValue_Changed(object aSender, EventArgs aArgs)
		{
			if (_0024STATIC_0024mIntegerValue_Changed_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mIntegerValue_Changed_002420211C123D_0024inSub = true;
			checked
			{
				if (mTextBox != null)
				{
					short selectionStart = (short)mTextBox.SelectionStart;
					mTextBox.Text = mIntegerValue.ValueAsString;
					mTextBox.SelectionStart = selectionStart;
				}
				if (mCombobox != null)
				{
					if (mUseItemDataAsValue)
					{
						short num = (short)(mCombobox.Items.Count - 1);
						for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
						{
							if ((double)Support.GetItemData(mCombobox, num2) == Conversions.ToDouble(mIntegerValue.ValueAsString))
							{
								mFireComboBoxClickEvent = false;
								mCombobox.SelectedIndex = num2;
								mFireComboBoxClickEvent = true;
								break;
							}
						}
					}
					else
					{
						switch (mCombobox.DropDownStyle)
						{
						case ComboBoxStyle.DropDown:
							mCombobox.Text = mIntegerValue.ValueAsString;
							break;
						case ComboBoxStyle.Simple:
							mCombobox.Text = mIntegerValue.ValueAsString;
							break;
						case ComboBoxStyle.DropDownList:
						{
							short num3 = (short)(mCombobox.Items.Count - 1);
							for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
							{
								if (Operators.CompareString(Support.GetItemString(mCombobox, num2), mIntegerValue.ValueAsString, TextCompare: false) == 0)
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
				}
				if (mLabel != null)
				{
					mLabel.Text = mIntegerValue.ValueAsString;
				}
				mIntegerValue_ErrorstateChanged();
				_0024STATIC_0024mIntegerValue_Changed_002420211C123D_0024inSub = false;
			}
		}

		private void mIntegerValue_ErrorstateChanged()
		{
			if (!_0024STATIC_0024mIntegerValue_ErrorstateChanged_00242001_0024inSub)
			{
				_0024STATIC_0024mIntegerValue_ErrorstateChanged_00242001_0024inSub = true;
				SetControlState(mTextBox);
				SetControlState(mLabel);
				SetControlState(mCombobox);
				_0024STATIC_0024mIntegerValue_ErrorstateChanged_00242001_0024inSub = false;
			}
		}

		private void mIntegerValue_IsUserInputChanged(object aSender, EventArgs aEventArgs)
		{
			SetLabelColor();
			if (mLabelTextChanged != null)
			{
				mLabelTextChanged(mLabel, EventArgs.Empty);
			}
		}

		private void SetControlState(Control aControl)
		{
			if (aControl != null && aControl.Enabled && mErrorHandler != null)
			{
				if (mIntegerValue.State == ErrorState.esError)
				{
					mErrorHandler.SetError(aControl, mIntegerValue.ErrorMessage, mIntegerValue.State);
					return;
				}
				if (mIntegerValue.State == ErrorState.esWarning)
				{
					mErrorHandler.SetError(aControl, mIntegerValue.WarningMessage, mIntegerValue.State);
					return;
				}
				mErrorHandler.ResetError(aControl);
				mErrorHandler.ResetWarning(aControl);
			}
		}

		private void ResetErrorsAndWarnings(Control aControl)
		{
			mIntegerValue.ErrorMessage = string.Empty;
			mIntegerValue.WarningMessage = string.Empty;
			if (mErrorHandler != null)
			{
				mErrorHandler.ResetError(aControl);
				mErrorHandler.ResetWarning(aControl);
			}
		}

		private void mScrollbar_Change(object sender, ScrollEventArgs e)
		{
			mTextBox.Text = Conversions.ToString(e.NewValue);
			TextBox textBox = mTextBox;
			if (textBox.Visible & mScrollbar.Visible)
			{
				mTextBox_Leave(mTextBox, new EventArgs());
				ChangedEvent?.Invoke();
			}
			textBox = null;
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

		private void mTextBox_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short num = checked((short)Strings.Asc(eventArgs.KeyChar));
			short num2 = num;
			if ((num2 < 48 || num2 > 57) && num2 != 8)
			{
				num = 0;
			}
			eventArgs.KeyChar = Strings.Chr(num);
			if (num == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void mTextBox_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = true;
				if (mIntegerValue == null)
				{
					Information.Err().Raise(-1, this, "CGUIValue is not initialized.");
				}
				mIntegerValue.set_RawValue(aForceThrough: false, checked((short)Math.Round(Conversion.Val(mTextBox.Text))));
				if (mTextBoxLeave != null)
				{
					mTextBoxLeave(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
				}
				_0024STATIC_0024mTextBox_Leave_002420211C123D_0024inSub = false;
			}
		}

		public CIntegerGuiValue()
		{
			mInitializing = false;
			mColorIfCalculated = Color.Moccasin;
			disposedValue = false;
			mKey = CKeyFactory.GetKey();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				ColorLabelAsCalculated(aOnlySetToCalculated: true);
				mComboBoxLeave = null;
				mComboBoxSelectedIndexChanged = null;
				mLabelTextChanged = null;
				mTextBoxLeave = null;
				mTextBox = null;
				mLabel = null;
				mCombobox = null;
				mIntegerValue = null;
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
	}
}
