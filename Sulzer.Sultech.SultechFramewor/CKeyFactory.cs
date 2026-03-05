namespace Sulzer.Sultech.SultechFramework
{
	public class CKeyFactory
	{
		private static double mLastKey;

		public static double GetKey()
		{
			return mLastKey;
		}
	}
}
