using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CDrawoffLiquid : NozzleBase
	{
		private CValue mLiquidDrawoffRate;

		private CValue mLiquidDrawoffDensity;

		public CValue LiquidDrawoffRate => mLiquidDrawoffRate;

		public CValue LiquidDrawoffDensity => mLiquidDrawoffDensity;

		public override bool CalculateNozzleDiameter(CSection aSection, bool aOldCalculation = false)
		{
			if (Operators.CompareString(InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				NozzleDiameter.SetRawValue(0.0);
			}
			else if (LiquidDrawoffDensity.US != 0.0)
			{
				double aCalculatedNozzleDiameter = 1000.0 * Math.Sqrt(Math.Abs(LiquidDrawoffRate.SI / (3600.0 * LiquidDrawoffDensity.SI)) * 4.0 / 4.71238898038469);
				NozzleDiameter.SI = mdlInternalsCalc.NormNozzleDiameter(ref aCalculatedNozzleDiameter);
				return true;
			}
			bool result = default(bool);
			return result;
		}

		public CDrawoffLiquid()
		{
			mLiquidDrawoffRate = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE);
			mLiquidDrawoffDensity = ValueFactory.CreateDensityValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000");
		}

		protected override void Finalize()
		{
			mNozzleDiameter = null;
			mLiquidDrawoffRate = null;
			mLiquidDrawoffDensity = null;
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.WriteSerializable("LiquidDrawoffRate", mLiquidDrawoffRate);
			cXmlSerializer.WriteSerializable("LiquidDrawoffDensity", mLiquidDrawoffDensity);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.ReadSerializable("LiquidDrawoffRate", mLiquidDrawoffRate);
			cXmlSerializer.ReadSerializable("LiquidDrawoffDensity", mLiquidDrawoffDensity);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itDrawoffLiquid;
		}
	}
}
