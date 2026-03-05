using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	[DebuggerDisplay("BoolValue: {RawValue}")]
	public class CBoolValue : ISerializable, IDisposable
	{
		public delegate void ChangedEventHandler(object aSender, ValueChangedEventArgs<bool> aEventArgs);

		public delegate void ChangingEventHandler(object aSender, bool aOldValue, ref bool aNewValue);

		public delegate void ErrorstateChangedEventHandler(object aSender);

		private bool mRawValue;

		private CErrorState mErrorState;

		private ChangedEventHandler ChangedEvent;

		private ChangingEventHandler ChangingEvent;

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

		public bool RawValue
		{
			get
			{
				return mRawValue;
			}
			set
			{
				if (mRawValue != value)
				{
					ChangingEvent?.Invoke(this, mRawValue, ref value);
					bool aOldRawValue = mRawValue;
					mRawValue = value;
					ChangedEvent?.Invoke(this, new ValueChangedEventArgs<bool>(aOldRawValue));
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

		public event ChangingEventHandler Changing
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangingEvent = (ChangingEventHandler)Delegate.Combine(ChangingEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangingEvent = (ChangingEventHandler)Delegate.Remove(ChangingEvent, value);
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

		public CBoolValue()
		{
			disposedValue = false;
			mErrorState = new CErrorState();
			mErrorState.Changed += mErrorState_Changed;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			aXmlSerializer.XMLSerializer_Open(this);
			mRawValue = Conversions.ToBoolean(aXmlSerializer.ReadField("RawValue"));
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
