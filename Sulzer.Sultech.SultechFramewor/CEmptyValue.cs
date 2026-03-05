namespace Sulzer.Sultech.SultechFramework
{
	public class CEmptyValue
	{
		private string mTempValue;

		public override string ToString()
		{
			return ValueAsString();
		}

		public string ValueAsString()
		{
			string result = mTempValue;
			mTempValue = string.Empty;
			return result;
		}

		public void SetValue(string aValue)
		{
			mTempValue = aValue;
		}

		public CEmptyValue()
		{
			mTempValue = string.Empty;
		}
	}
}
