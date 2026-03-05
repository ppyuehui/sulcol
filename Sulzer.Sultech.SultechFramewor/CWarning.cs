namespace Sulzer.Sultech.SultechFramework
{
	public class CWarning
	{
		private short mNumber;

		private string mMessage;

		public short Number => mNumber;

		public string Message => mMessage;

		public CWarning(short aNumber, string aMessage)
		{
			mNumber = aNumber;
			mMessage = aMessage;
		}

		public override string ToString()
		{
			return mMessage;
		}
	}
}
