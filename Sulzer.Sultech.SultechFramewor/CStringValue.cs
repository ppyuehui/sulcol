using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	[DebuggerDisplay("StringValue: {RawValue}")]
	public class CStringValue : ISerializable, IDisposable
	{
		public delegate void ChangedEventHandler(object aSender, ValueChangedEventArgs<string> aEventArgs);

		public delegate void ErrorstateChangedEventHandler(object aSender);

		private string mRawValue;

		private bool mValueIsNA;

		private CErrorState mErrorState;

		private ChangedEventHandler ChangedEvent;

		private ErrorstateChangedEventHandler ErrorstateChangedEvent;

		private bool disposedValue;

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

		public string RawValue
		{
			get
			{
				return mRawValue;
			}
			set
			{
				if (Operators.CompareString(mRawValue, value, TextCompare: false) != 0)
				{
					string aOldRawValue = mRawValue;
					mRawValue = value;
					ChangedEvent?.Invoke(this, new ValueChangedEventArgs<string>(aOldRawValue));
				}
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
					ChangedEvent?.Invoke(this, new ValueChangedEventArgs<string>(mRawValue));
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
				return mRawValue;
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

		public CStringValue()
		{
			disposedValue = false;
			mErrorState = new CErrorState();
			mErrorState.Changed += mErrorState_Changed;
		}

		public override string ToString()
		{
			return ValueAsString;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			aXmlSerializer.XMLSerializer_Open(this);
			string left = Conversions.ToString(aXmlSerializer.ReadField("RawValue"));
			if (Operators.CompareString(left, "304 L ", TextCompare: false) == 0)
			{
				left = "304L";
			}
			mRawValue = left;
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
