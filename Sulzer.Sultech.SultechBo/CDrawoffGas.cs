using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CDrawoffGas : NozzleBase
	{
		private CValue mGasDrawoffRate;

		private CValue mGasDrawoffDensity;

		public CValue GasDrawoffDensity => mGasDrawoffDensity;

		public CValue GasDrawoffRate => mGasDrawoffRate;

		public override bool CalculateNozzleDiameter(CSection aSection, bool aOldCalculation = false)
		{
			bool result = false;
			checked
			{
				if (Operators.CompareString(InternalType.RawValue, "NONE", TextCompare: false) == 0)
				{
					NozzleDiameter.SetRawValue(0.0);
				}
				else if (aSection != null && ((GasDrawoffDensity.SI > 0.0) & (GasDrawoffRate.SI > 0.0)))
				{
					double aCalculatedNozzleDiameter;
					if (aOldCalculation)
					{
						short num = 0;
						double b = 35.0 * Math.Sqrt(GasDrawoffDensity.SI);
						b = mdlSupport.Min(60.0, b);
						do
						{
							num = (short)(num + 1);
							aCalculatedNozzleDiameter = 1000.0 * Math.Sqrt(4.0 * GasDrawoffRate.SI / ((double)(num * 3600) * Math.PI * b * Math.Sqrt(GasDrawoffDensity.SI)));
						}
						while (!(aCalculatedNozzleDiameter < 0.6 * aSection.GeometryData.Diameter.SI));
					}
					else
					{
						string rawValue = InternalType.RawValue;
						double num2 = default(double);
						if (Operators.CompareString(rawValue, "GO", TextCompare: false) == 0)
						{
							num2 = 0.5;
						}
						else if (Operators.CompareString(rawValue, "GOG", TextCompare: false) == 0)
						{
							num2 = 0.78;
						}
						double num3 = aSection.GetMaxPressureDrop() / 4.0 * 100.0;
						aCalculatedNozzleDiameter = 2000.0 * Math.Pow(num2 * Math.Pow(GasDrawoffRate.SI / 3600.0, 2.0) / GasDrawoffDensity.SI / 9.869604401089358 / num3, 0.25);
					}
					NozzleDiameter.SI = mdlInternalsCalc.NormNozzleDiameter(ref aCalculatedNozzleDiameter);
					result = true;
				}
				return result;
			}
		}

		public CDrawoffGas()
		{
			mGasDrawoffRate = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE);
			mGasDrawoffDensity = ValueFactory.CreateDensityValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000");
		}

		protected override void Finalize()
		{
			mGasDrawoffRate = null;
			mGasDrawoffDensity = null;
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.WriteSerializable("GasDrawoffRate", mGasDrawoffRate);
			cXmlSerializer.WriteSerializable("GasDrawoffDensity", mGasDrawoffDensity);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.ReadSerializable("GasDrawoffRate", mGasDrawoffRate);
			cXmlSerializer.ReadSerializable("GasDrawoffDensity", mGasDrawoffDensity);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itDrawoffGas;
		}
	}
}
