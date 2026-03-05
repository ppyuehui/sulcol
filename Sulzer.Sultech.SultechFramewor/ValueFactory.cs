using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class ValueFactory
	{
		private static string ToolTipInformation
		{
			get
			{
				checked
				{
					if (Strings.Len(aPrefix) >= 2 && Operators.CompareString(Strings.Mid(aPrefix, Strings.Len(aPrefix) - 1), "__", TextCompare: false) == 0)
					{
						return Strings.Mid(aPrefix, 1, Strings.Len(aPrefix) - 2);
					}
					if (Operators.CompareString(aPrefix, string.Empty, TextCompare: false) == 0)
					{
						return aDefaultValue;
					}
					return aPrefix + " " + aDefaultValue;
				}
			}
		}

		public static CValue CreateDimensionlessValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "", string oFormatStringSI = "", string oToolTipUS = "", string oToolTipSI = "", string oLabelUS = "", string oLabelSI = "", double oConversionFactorSI = 1.0)
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, oConversionFactorSI, oLabelUS, oLabelSI, oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipUS, string.Empty), ValueFactory.get_ToolTipInformation(oToolTipSI, string.Empty));
			return cValue;
		}

		public static CValue CreateTimeValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 1000000.0, string oFormatStringUS = "#0", string oFormatStringSI = "#0", string oToolTipUS = "", string oToolTipSI = "", string oLabelUS = "[s]", string oLabelSI = "[s]")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, oLabelUS, oLabelSI, oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipUS, "time"), ValueFactory.get_ToolTipInformation(oToolTipSI, "time"));
			return cValue;
		}

		public static CValue CreateDensityValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 16.01848396, "[lb/ft" + Conversions.ToString(Strings.Chr(179)) + "]", "[kg/m" + Conversions.ToString(Strings.Chr(179)) + "]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "density"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "density"), oShowExponential: true);
			return cValue;
		}

		public static CValue CreateNumberPerAreaValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 10.763910416709722, "[1/ft" + Conversions.ToString(Strings.Chr(178)) + "]", "[1/m" + Conversions.ToString(Strings.Chr(178)) + "]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "density"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "density"));
			return cValue;
		}

		public static CValue CreateDegreeValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 360.0, string oFormatStringUS = "#0", string oFormatStringSI = "#0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, "[°]", "[°]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "degree"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "degree"));
			return cValue;
		}

		public static CValue CreateLoadValue(double oRawValue = 0.0, double oMinValue = 10.0, double oMaxValue = 100000000.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.45359237, "[lb/h]", "[kg/h]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "load"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "load"));
			return cValue;
		}

		public static CValue CreateTensionValue(double oRawValue = 0.0, double oMinValue = 0.01, double oMaxValue = 120.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, "[dyne/cm]", "[mN/m]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "tension"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "tension"));
			return cValue;
		}

		public static CValue CreateViscosityValue(double oRawValue = 0.0, double oMinValue = 0.001, double oMaxValue = 10000.0, string oFormatStringUS = "#0.000", string oFormatStringSI = "#0.000", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, "[cP]", "[cP]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "viscosity"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "viscosity"));
			return cValue;
		}

		public static CValue CreateLengthValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000000.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in]", "[mm]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "length"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "length"));
			return cValue;
		}

		public static CValue CreateLengthInMeterValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.3048, "[ft]", "[m]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "length"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "length"));
			return cValue;
		}

		public static CValue CreateHeigthValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.0", string oFormatStringSI = "#0.0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in]", "[mm]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "height"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "height"));
			return cValue;
		}

		public static CValue CreateAreaValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.00", string oFormatStringSI = "#0.00", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.09290304, "[ft" + Conversions.ToString(Strings.Chr(178)) + "]", "[m" + Conversions.ToString(Strings.Chr(178)) + "]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "area"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "area"));
			return cValue;
		}

		public static CValue CreateInverseAreaValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0.00", string oFormatStringSI = "#0.00", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.09290304, "[1/ft" + Conversions.ToString(Strings.Chr(178)) + "]", "[1/m" + Conversions.ToString(Strings.Chr(178)) + "]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "area"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "area"));
			return cValue;
		}

		public static CValue CreateDiameterValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in]", "[mm]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "diameter"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "diameter"));
			return cValue;
		}

		public static CValue CreateThicknessValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in]", "[mm]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "thickness"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "thickness"));
			return cValue;
		}

		public static CValue CreateTemperatureValue(double oRawValue = 0.0, double oMinValue = -50.0, double oMaxValue = 5000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 5.0 / 9.0, "[°F]", "[°C]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "temperature"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "temperature"));
			cValue.ConversionOffsetToSI = -32.0;
			return cValue;
		}

		public static CValue CreatePercentValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, "[%]", "[%]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "percent"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "percent"));
			return cValue;
		}

		public static CValue CreatePressureValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.33324, "[mmHg]", "[mbar]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "pressure"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "pressure"));
			return cValue;
		}

		public static CValue CreatePressureValueMMH2O(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[mmH2O]", "[mbar]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "pressure"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "pressure"));
			return cValue;
		}

		public static CValue CreatePressureInWValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 2.4884, "[in w.]", "[mbar]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "pressure"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "pressure"));
			return cValue;
		}

		public static CValue CreateFFactorValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0", string oFormatStringSI = "#0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.2199, "[US]", "[Pa0.5]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "F-Factor"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "F-Factor"));
			return cValue;
		}

		public static CValue CreateLiquidLoadValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0", string oFormatStringSI = "#0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 2.4444840559505243, "[gpm/ft" + Conversions.ToString(Strings.Chr(178)) + "]", "[m" + Conversions.ToString(Strings.Chr(179)) + "/m" + Conversions.ToString(Strings.Chr(178)) + "h]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "liquid load"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "liquid load"));
			return cValue;
		}

		public static CValue CreatePressureDropValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 8.16404, "[in w./ft]", "[mbar/m]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "pressure drop"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "pressure drop"));
			return cValue;
		}

		public static CValue CreateLoadingValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 8.9419, "[gpm/in]", "[m" + Conversions.ToString(Strings.Chr(179)) + "/mh]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "loading"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "loading"));
			return cValue;
		}

		public static CValue CreateDryDropValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in. H2O]", "[mmH2O]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "dry drop"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "dry drop"));
			return cValue;
		}

		public static CValue CreateDryDropHotLiquidValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[inHotLiq]", "[mmHotLiq]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "dry drop"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "dry drop"));
			return cValue;
		}

		public static CValue CreateDryDropH2OValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 25.4, "[in H2O]", "[mm H2O]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "dry drop"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "dry drop"));
			return cValue;
		}

		public static CValue CreateVelocityValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.3048, "[ft/s]", "[m/s]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "velocity"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "velocity"));
			return cValue;
		}

		public static CValue CreateWeightValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100.0, string oFormatStringUS = "#0", string oFormatStringSI = "#0", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.4535924, "[lb]", "[kg]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "weight"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "weight"));
			return cValue;
		}

		public static CValue CreateVolumetricFlowrateGasValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.028316846, "[cfs]", "[m" + Conversions.ToString(Strings.Chr(179)) + "/s]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Volumetric Flowrate"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Volumetric Flowrate"));
			return cValue;
		}

		public static CValue CreateVolumetricFlowrateLiquidValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.22712, "[gpm]", "[m" + Conversions.ToString(Strings.Chr(179)) + "/h]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Volumetric Flowrate"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Volumetric Flowrate"));
			return cValue;
		}

		public static CValue CreateVolumeValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 1000000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.02831685, "[ft" + Conversions.ToString(Strings.Chr(179)) + "]", "[m" + Conversions.ToString(Strings.Chr(179)) + "]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "volume"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "volume"));
			return cValue;
		}

		public static CValue CreateNumberPerLengthInMeterValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 1.0, string.Empty, "[1/m]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Number per length"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Number per length"));
			return cValue;
		}

		public static CValue CreatePowerValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.29307, "[kBTU/h]", "[kW]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Power"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Power"));
			return cValue;
		}

		public static CValue CreateHeatTransferValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 18.63, "[BTU/ft" + Conversions.ToString(Strings.Chr(179)) + "*h*°F]", "[W/m" + Conversions.ToString(Strings.Chr(179)) + "*K]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Heat Transfer"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Heat transfer"));
			return cValue;
		}

		public static CValue CreateHoldupValue(double oRawValue = 0.0, double oMinValue = 0.0, double oMaxValue = 100000.0, string oFormatStringUS = "fixed", string oFormatStringSI = "fixed", string oToolTipPrefixUS = "", string oToolTipPrefixSI = "")
		{
			CValue cValue = new CValue();
			cValue.Init(oRawValue, oMinValue, oMaxValue, 0.4535924, "[lb]", "[kg]", oFormatStringUS, oFormatStringSI, ValueFactory.get_ToolTipInformation(oToolTipPrefixUS, "Holdup"), ValueFactory.get_ToolTipInformation(oToolTipPrefixSI, "Holdup"));
			return cValue;
		}
	}
}
