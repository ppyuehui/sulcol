using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CBoolGuiValue : IDisposable
	{
		public delegate void ClickEventHandler();

		private bool mInitializing;

		[AccessedThroughProperty("mBoolValue")]
		private CBoolValue _mBoolValue;

		[AccessedThroughProperty("mCheckBox")]
		private CheckBox _mCheckBox;

		private PictureBox mPictureBox;

		[AccessedThroughProperty("mCommandButton")]
		private Button _mCommandButton;

		private bool mInvertValue;

		private ClickEventHandler ClickEvent;

		private EventHandler mCheckStateChanged;

		private bool disposedValue;

		[SpecialName]
		private bool _0024STATIC_0024mBoolValue_Changed_002420211C1512853812_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub;

		[SpecialName]
		private bool _0024STATIC_0024mCommandButton_Click_002420211C123D_0024inSub;

		private virtual CBoolValue mBoolValue
		{
			get
			{
				return _mBoolValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolValue.ChangedEventHandler obj = mBoolValue_Changed;
				if (_mBoolValue != null)
				{
					_mBoolValue.Changed -= obj;
				}
				_mBoolValue = value;
				if (_mBoolValue != null)
				{
					_mBoolValue.Changed += obj;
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

		private virtual Button mCommandButton
		{
			get
			{
				return _mCommandButton;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mCommandButton_Click;
				if (_mCommandButton != null)
				{
					_mCommandButton.Click -= value2;
				}
				_mCommandButton = value;
				if (_mCommandButton != null)
				{
					_mCommandButton.Click += value2;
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

		public CBoolGuiValue()
		{
			mInitializing = false;
			disposedValue = false;
		}

		public CBoolGuiValue Init(CBoolValue aBoolValue)
		{
			mInitializing = true;
			mBoolValue = aBoolValue;
			mInitializing = false;
			return this;
		}

		public CBoolGuiValue ConnectCheckBox(CheckBox aCheckBox, bool aInvertValue = false, EventHandler aCheckStateChanged = null)
		{
			mCheckBox = aCheckBox;
			mInvertValue = aInvertValue;
			SetCheckBoxValue();
			mCheckStateChanged = aCheckStateChanged;
			return this;
		}

		private void SetCheckBoxValue()
		{
			if (mInvertValue)
			{
				mCheckBox.CheckState = (CheckState)Conversions.ToInteger(Interaction.IIf(mBoolValue.RawValue, CheckState.Unchecked, CheckState.Checked));
			}
			else
			{
				mCheckBox.CheckState = (CheckState)Conversions.ToInteger(Interaction.IIf(mBoolValue.RawValue, CheckState.Checked, CheckState.Unchecked));
			}
		}

		public CBoolGuiValue ConnectPictureBox(PictureBox aPictureBox, bool aInvertValue = false)
		{
			mPictureBox = aPictureBox;
			mInvertValue = aInvertValue;
			SetPictureBoxValue();
			return this;
		}

		private void SetPictureBoxValue()
		{
			if (mInvertValue)
			{
				mPictureBox.Visible = !mBoolValue.RawValue;
			}
			else
			{
				mPictureBox.Visible = mBoolValue.RawValue;
			}
		}

		public CBoolGuiValue ConnectCommandButton(Button aCommandButton)
		{
			mCommandButton = aCommandButton;
			return this;
		}

		private void mBoolValue_Changed(object aSender, ValueChangedEventArgs<bool> aEventargs)
		{
			if (!_0024STATIC_0024mBoolValue_Changed_002420211C1512853812_0024inSub)
			{
				_0024STATIC_0024mBoolValue_Changed_002420211C1512853812_0024inSub = true;
				if (mCheckBox != null)
				{
					SetCheckBoxValue();
				}
				if (mPictureBox != null)
				{
					SetPictureBoxValue();
				}
				_0024STATIC_0024mBoolValue_Changed_002420211C1512853812_0024inSub = false;
			}
		}

		private void mCheckBox_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (mInitializing || _0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub)
			{
				return;
			}
			_0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub = true;
			if (mInvertValue)
			{
				if (mBoolValue.RawValue != (mCheckBox.CheckState == CheckState.Unchecked))
				{
					SetRawValue();
					ClickEvent?.Invoke();
				}
			}
			else if (mBoolValue.RawValue != (mCheckBox.CheckState != CheckState.Unchecked))
			{
				SetRawValue();
				ClickEvent?.Invoke();
			}
			if (mCheckStateChanged != null)
			{
				mCheckStateChanged(RuntimeHelpers.GetObjectValue(eventSender), eventArgs);
			}
			_0024STATIC_0024mCheckBox_CheckStateChanged_002420211C123D_0024inSub = false;
		}

		private void SetRawValue()
		{
			if (mInvertValue)
			{
				mBoolValue.RawValue = mCheckBox.CheckState == CheckState.Unchecked;
			}
			else
			{
				mBoolValue.RawValue = mCheckBox.CheckState != CheckState.Unchecked;
			}
		}

		private void mCommandButton_Click(object eventSender, EventArgs eventArgs)
		{
			if (!_0024STATIC_0024mCommandButton_Click_002420211C123D_0024inSub)
			{
				_0024STATIC_0024mCommandButton_Click_002420211C123D_0024inSub = true;
				mBoolValue.RawValue = !mBoolValue.RawValue;
				ClickEvent?.Invoke();
				_0024STATIC_0024mCommandButton_Click_002420211C123D_0024inSub = false;
			}
		}

		protected override void Finalize()
		{
			mBoolValue = null;
			mCheckBox = null;
			mCommandButton = null;
			if (mPictureBox != null)
			{
				mPictureBox.Image = null;
			}
			base.Finalize();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				mCheckBox = null;
				mCheckStateChanged = null;
				mBoolValue = null;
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
