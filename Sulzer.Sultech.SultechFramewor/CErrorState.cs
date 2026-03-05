using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CErrorState
	{
		public delegate void ChangedEventHandler();

		private ErrorState mState;

		private string mWarningMessage;

		private bool mParentInternalWarningMessage;

		private string mErrorMessage;

		private bool mParentInternalErrorMessage;

		private ChangedEventHandler ChangedEvent;

		public string ErrorMessage
		{
			get
			{
				return mErrorMessage;
			}
			set
			{
				if (Operators.CompareString(mErrorMessage, value, TextCompare: false) == 0)
				{
					return;
				}
				mErrorMessage = value;
				if (string.IsNullOrEmpty(value))
				{
					if (!string.IsNullOrEmpty(mWarningMessage))
					{
						mState = ErrorState.esWarning;
					}
					else
					{
						mState = ErrorState.esNone;
					}
					ChangedEvent?.Invoke();
				}
				else
				{
					State = ErrorState.esError;
				}
			}
		}

		public string WarningMessage
		{
			get
			{
				return mWarningMessage;
			}
			set
			{
				if (Operators.CompareString(mWarningMessage, value, TextCompare: false) == 0)
				{
					return;
				}
				mWarningMessage = value;
				if (string.IsNullOrEmpty(value))
				{
					if (string.IsNullOrEmpty(mErrorMessage))
					{
						mState = ErrorState.esNone;
						ChangedEvent?.Invoke();
					}
				}
				else if (string.IsNullOrEmpty(mErrorMessage))
				{
					State = ErrorState.esWarning;
				}
			}
		}

		public ErrorState State
		{
			get
			{
				return mState;
			}
			set
			{
				if (mState == value)
				{
					return;
				}
				bool flag = default(bool);
				switch (value)
				{
				case ErrorState.esNone:
					mState = value;
					break;
				case ErrorState.esWarning:
					if (mState != ErrorState.esError)
					{
						mState = value;
					}
					else
					{
						flag = true;
					}
					break;
				case ErrorState.esError:
					mState = value;
					break;
				default:
					flag = true;
					break;
				}
				if (!flag)
				{
					ChangedEvent?.Invoke();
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

		public CErrorState()
		{
			mWarningMessage = string.Empty;
			mErrorMessage = string.Empty;
			mState = ErrorState.esNone;
		}
	}
}
