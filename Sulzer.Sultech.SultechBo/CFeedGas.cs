using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFeedGas : NozzleBase
	{
		private CValue mGasFeedRate;

		private CValue mGasFeedDensity;

		private CBoolValue mMixedFeed;

		public CBoolValue MixedFeed => mMixedFeed;

		public CValue GasFeedRate => mGasFeedRate;

		public CValue GasFeedDensity => mGasFeedDensity;

		public override bool CalculateNozzleDiameter(CSection aSection, bool aOldCalculation = false)
		{
			if (Operators.CompareString(InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				NozzleDiameter.SetRawValue(0.0);
			}
			else if ((GasFeedDensity.SI > 0.0) & (GasFeedRate.SI > 0.0))
			{
				double aCalculatedNozzleDiameter;
				if (aOldCalculation)
				{
					short num = 0;
					double b = 35.0 * Math.Sqrt(GasFeedDensity.SI);
					b = mdlSupport.Min(60.0, b);
					do
					{
						num = checked((short)(num + 1));
						aCalculatedNozzleDiameter = 2000.0 * Math.Pow(GasFeedRate.SI / 3600.0 / Math.Pow(GasFeedDensity.SI, 0.5) / Math.PI / b / (double)num, 0.5);
					}
					while (!(aCalculatedNozzleDiameter < 0.6 * aSection.GeometryData.Diameter.SI));
				}
				else
				{
					double b = default(double);
					switch (InternalType.RawValue)
					{
					case "GD":
						b = 30.0;
						break;
					case "GDP":
						b = 60.0;
						break;
					case "GIO":
						b = 45.0;
						break;
					case "GIG":
						b = 75.0;
						break;
					case "GIV":
					case "GIVS":
						b = 90.0;
						break;
					}
					aCalculatedNozzleDiameter = 2000.0 * Math.Pow(GasFeedRate.SI / 3600.0 / Math.Pow(GasFeedDensity.SI, 0.5) / Math.PI / b, 0.5);
				}
				NozzleDiameter.SI = mdlInternalsCalc.NormNozzleDiameter(ref aCalculatedNozzleDiameter);
				return true;
			}
			bool result = default(bool);
			return result;
		}

		public CFeedGas()
		{
			mGasFeedRate = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE);
			mGasFeedDensity = ValueFactory.CreateDensityValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000");
			mMixedFeed = new CBoolValue();
			SetDefaultValues();
		}

		protected override void Finalize()
		{
			mGasFeedRate = null;
			mGasFeedDensity = null;
			mMixedFeed = null;
			base.Finalize();
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.ReadSerializable("GasFeedRate", mGasFeedRate);
			cXmlSerializer.ReadSerializable("GasFeedDensity", mGasFeedDensity);
			cXmlSerializer.ReadSerializable("MixedFeed", mMixedFeed);
			cXmlSerializer = null;
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.WriteSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.WriteSerializable("GasFeedRate", mGasFeedRate);
			cXmlSerializer.WriteSerializable("GasFeedDensity", mGasFeedDensity);
			cXmlSerializer.WriteSerializable("MixedFeed", mMixedFeed);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itFeedGas;
		}
	}
}
