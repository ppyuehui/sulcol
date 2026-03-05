using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	internal struct ValuePair
	{
		public double SiValue;

		public double UsValue;

		internal ValuePair(double aSiValue, double aUsValue)
		{
			this = default(ValuePair);
			SiValue = aSiValue;
			UsValue = aUsValue;
		}

		internal double Value()
		{
			double num = default(double);
			return mdlSulcolGlobals.UnitTypeModel.unitType switch
			{
				mdlSulcolGlobals.UnitType.SI => SiValue, 
				mdlSulcolGlobals.UnitType.US => UsValue, 
				_ => num, 
			};
		}

		public override string ToString()
		{
			string result = string.Empty;
			switch (mdlSulcolGlobals.UnitTypeModel.unitType)
			{
			case mdlSulcolGlobals.UnitType.SI:
				result = SiValue.ToString("0.0");
				break;
			case mdlSulcolGlobals.UnitType.US:
				result = UsValue.ToString("0.0000");
				break;
			}
			return result;
		}
	}
}
