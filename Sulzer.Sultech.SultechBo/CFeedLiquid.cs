using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFeedLiquid : NozzleBase
	{
		private CValue mLiquidFeedRate;

		private CValue mLiquidFeedDensity;

		private CValue mMassPercentOfFlashToTotalVapour;

		private CBoolValue mSuperheatedLiquidFeed;

		private CStringValue mFlashSystem;

		private CValue mRingPipeTemperature;

		private CValue mPressureAtBoilingPoint;

		public CValue LiquidFeedRate => mLiquidFeedRate;

		public CValue LiquidFeedDensity => mLiquidFeedDensity;

		public CValue MassPercentOfFlashToTotalVapour => mMassPercentOfFlashToTotalVapour;

		public CValue RingPipeTemperature => mRingPipeTemperature;

		public CValue PressureAtBoilingPoint => mPressureAtBoilingPoint;

		public CBoolValue SuperheatedLiquidFeed => mSuperheatedLiquidFeed;

		public CStringValue FlashSystem => mFlashSystem;

		public override bool CalculateNozzleDiameter(CSection aSection, bool aOldCalculation = false)
		{
			if (Operators.CompareString(InternalType.RawValue, "NONE", TextCompare: false) == 0)
			{
				NozzleDiameter.SetRawValue(0.0);
			}
			else if (LiquidFeedDensity.SI > 0.0)
			{
				double aCalculatedNozzleDiameter = default(double);
				if (MassPercentOfFlashToTotalVapour.US < 15.0)
				{
					double num;
					switch (InternalType.RawValue)
					{
					case "LTS":
					case "LTH":
						num = 3.0;
						break;
					case "LD":
					case "LTE":
					case "LDP":
					case "LTT":
						num = 2.0;
						break;
					default:
						num = 1.5;
						break;
					}
					aCalculatedNozzleDiameter = 2000.0 * Math.Pow(LiquidFeedRate.SI / 3600.0 / LiquidFeedDensity.SI / Math.PI / num, 0.5);
				}
				NozzleDiameter.SI = mdlInternalsCalc.NormNozzleDiameter(ref aCalculatedNozzleDiameter);
				return true;
			}
			bool result = default(bool);
			return result;
		}

		public CFeedLiquid()
		{
			mLiquidFeedRate = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE);
			mLiquidFeedDensity = ValueFactory.CreateDensityValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000");
			mMassPercentOfFlashToTotalVapour = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mRingPipeTemperature = ValueFactory.CreateTemperatureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mPressureAtBoilingPoint = ValueFactory.CreatePressureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mSuperheatedLiquidFeed = new CBoolValue();
			mFlashSystem = new CStringValue();
			SetDefaultValues();
		}

		protected override void SetDefaultValues()
		{
			mFlashSystem.RawValue = "NONE";
			mRingPipeTemperature.SI = 0.0;
		}

		protected override void Finalize()
		{
			mLiquidFeedRate = null;
			mLiquidFeedDensity = null;
			mMassPercentOfFlashToTotalVapour = null;
			mSuperheatedLiquidFeed = null;
			mFlashSystem = null;
			mRingPipeTemperature = null;
			mPressureAtBoilingPoint = null;
			base.Finalize();
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			base.Serialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.WriteSerializable("LiquidFeedRate", mLiquidFeedRate);
			cXmlSerializer.WriteSerializable("LiquidFeedDensity", mLiquidFeedDensity);
			cXmlSerializer.WriteSerializable("MassPercentOfFlashToTotalVapour", mMassPercentOfFlashToTotalVapour);
			cXmlSerializer.WriteSerializable("SuperheatedLiquidFeed", mSuperheatedLiquidFeed);
			cXmlSerializer.WriteSerializable("FlashSystem", mFlashSystem);
			cXmlSerializer.WriteSerializable("RingPipeTemperature", mRingPipeTemperature);
			cXmlSerializer.WriteSerializable("PressureAtBoilingPoint", mPressureAtBoilingPoint);
			cXmlSerializer = null;
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			base.Deserialize(aXmlSerializer);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("NozzleDiameter", mNozzleDiameter);
			cXmlSerializer.ReadSerializable("LiquidFeedRate", mLiquidFeedRate);
			cXmlSerializer.ReadSerializable("LiquidFeedDensity", mLiquidFeedDensity);
			cXmlSerializer.ReadSerializable("MassPercentOfFlashToTotalVapour", mMassPercentOfFlashToTotalVapour);
			cXmlSerializer.ReadSerializable("SuperheatedLiquidFeed", mSuperheatedLiquidFeed);
			cXmlSerializer.ReadSerializable("FlashSystem", mFlashSystem);
			cXmlSerializer.ReadSerializable("RingPipeTemperature", mRingPipeTemperature);
			cXmlSerializer.ReadSerializable("PressureAtBoilingPoint", mPressureAtBoilingPoint);
			cXmlSerializer = null;
		}

		public override eInternalType GetInternalType()
		{
			return eInternalType.itFeedLiquid;
		}
	}
}
