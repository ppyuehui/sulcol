using System;

namespace Sulzer.Sultech.SultechFramework
{
	public class ValueChangedEventArgs<T> : EventArgs
	{
		public readonly T OldRawValue;

		public ValueChangedEventArgs(T aOldRawValue)
		{
			OldRawValue = aOldRawValue;
		}
	}
}
