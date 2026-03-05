using System;

namespace Sulzer.Sultech.Controls
{
	public class HandleSizeChangedEventArgs : EventArgs
	{
		private readonly float mDeltaX;

		private readonly float mDeltaY;

		private readonly float mDeltaWidth;

		private readonly float mDeltaHeight;

		public float DeltaX => mDeltaX;

		public float DeltaY => mDeltaY;

		public float DeltaWidth => mDeltaWidth;

		public float DeltaHeight => mDeltaHeight;

		public HandleSizeChangedEventArgs(float aDeltaX, float aDeltaY, float aDeltaWidth, float aDeltaHeight)
		{
			mDeltaX = aDeltaX;
			mDeltaY = aDeltaY;
			mDeltaWidth = aDeltaWidth;
			mDeltaHeight = aDeltaHeight;
		}
	}
}
