using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	[DebuggerDisplay("IntegerValue: {RawValue}")]
	public class CIntegerValue : ISerializable, IDisposable
	{
		public delegate void ChangedEventHandler(object aSender, ValueChangedEventArgs<short> aEventArgs);

		public delegate void IsUserInputChangedEventHandler(object aSender, EventArgs aEventArgs);

		public delegate void ErrorstateChangedEventHandler(object aSender);

		private short mRawValue;

		private short mConstraintValueMax;

		private short mConstraintValueMin;

		private CErrorState mErrorState;

		private bool mValueIsNA;

		private bool mIsUserInput;

		private ChangedEventHandler ChangedEvent;

		private IsUserInputChangedEventHandler IsUserInputChangedEvent;

		private ErrorstateChangedEventHandler ErrorstateChangedEvent;

		private bool disposedValue;

		public short ConstraintValueMin => mConstraintValueMin;

		public short ConstraintValueMax => mConstraintValueMax;

		public ErrorState State
		{
			get
			{
				return mErrorState.State;
			}
			set
			{
				mErrorState.State = value;
			}
		}

		public string ErrorMessage
		{
			get
			{
				return mErrorState.ErrorMessage;
			}
			set
			{
				mErrorState.ErrorMessage = value;
			}
		}

		public string WarningMessage
		{
			get
			{
				return mErrorState.WarningMessage;
			}
			set
			{
				mErrorState.WarningMessage = value;
			}
		}

		public bool IsUserInput
		{
			get
			{
				return mIsUserInput;
			}
			set
			{
				if (mIsUserInput != value)
				{
					mIsUserInput = value;
					IsUserInputChangedEvent?.Invoke(this, EventArgs.Empty);
				}
			}
		}

		public short RawValue
		{
			get
			{
				return mRawValue;
			}
			set
			{
				if ((!mIsUserInput || aForceThrough) && mRawValue != value)
				{
					int num = mRawValue;
					mRawValue = value;
					State = ErrorState.esNone;
					ChangedEvent?.Invoke(this, new ValueChangedEventArgs<short>(checked((short)num)));
				}
			}
		}

		public string ValueAsString
		{
			get
			{
				if (mValueIsNA)
				{
					return "N/A";
				}
				return mRawValue.ToString();
			}
		}

		public bool ValueIsNA
		{
			get
			{
				return mValueIsNA;
			}
			set
			{
				if (mValueIsNA != value)
				{
					mValueIsNA = value;
					ChangedEvent?.Invoke(this, new ValueChangedEventArgs<short>(mRawValue));
				}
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

		public event IsUserInputChangedEventHandler IsUserInputChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				IsUserInputChangedEvent = (IsUserInputChangedEventHandler)Delegate.Combine(IsUserInputChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				IsUserInputChangedEvent = (IsUserInputChangedEventHandler)Delegate.Remove(IsUserInputChangedEvent, value);
			}
		}

		public event ErrorstateChangedEventHandler ErrorstateChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ErrorstateChangedEvent = (ErrorstateChangedEventHandler)Delegate.Combine(ErrorstateChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ErrorstateChangedEvent = (ErrorstateChangedEventHandler)Delegate.Remove(ErrorstateChangedEvent, value);
			}
		}

		public CIntegerValue()
		{
			disposedValue = false;
			mErrorState = new CErrorState();
			mErrorState.Changed += mErrorState_Changed;
		}

		public override string ToString()
		{
			return ValueAsString;
		}

		public void Init(short aConstraintValueMin, short aConstraintValueMax)
		{
			mConstraintValueMin = aConstraintValueMin;
			mConstraintValueMax = aConstraintValueMax;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			aXmlSerializer.XMLSerializer_Open(this);
			mRawValue = Conversions.ToShort(aXmlSerializer.ReadField("RawValue"));
			mIsUserInput = Conversions.ToBoolean(aXmlSerializer.ReadField("IsUserInput"));
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			aXmlSerializer.XMLSerializer_Open(this);
			aXmlSerializer.WriteField("RawValue", mRawValue);
			aXmlSerializer.WriteField("IsUserInput", mIsUserInput);
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void mErrorState_Changed()
		{
			ErrorstateChangedEvent?.Invoke(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				mErrorState.Changed -= mErrorState_Changed;
				mErrorState = null;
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
