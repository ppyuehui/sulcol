using System;
using System.Globalization;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFlowMultiplier : ISerializable
	{
		private double mGasMin;

		private double mGasMax;

		private double mLiquidMin;

		private double mLiquidMax;

		public double LiquidMax
		{
			get
			{
				return mLiquidMax;
			}
			set
			{
				mLiquidMax = value;
			}
		}

		public double LiquidMin
		{
			get
			{
				return mLiquidMin;
			}
			set
			{
				mLiquidMin = value;
			}
		}

		public double GasMax
		{
			get
			{
				return mGasMax;
			}
			set
			{
				mGasMax = value;
			}
		}

		public double GasMin
		{
			get
			{
				return mGasMin;
			}
			set
			{
				mGasMin = value;
			}
		}

		public double LiquidMaxInPercent
		{
			get
			{
				return mLiquidMax * 100.0;
			}
			set
			{
				mLiquidMax = value / 100.0;
			}
		}

		public double LiquidMinInPercent
		{
			get
			{
				return mLiquidMin * 100.0;
			}
			set
			{
				mLiquidMin = value / 100.0;
			}
		}

		public double GasMaxInPercent
		{
			get
			{
				return mGasMax * 100.0;
			}
			set
			{
				mGasMax = value / 100.0;
			}
		}

		public double GasMinInPercent
		{
			get
			{
				return mGasMin * 100.0;
			}
			set
			{
				mGasMin = value / 100.0;
			}
		}

		public CFlowMultiplier()
		{
			if (mdlSulcolGlobals.Properties.HasProperties())
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				try
				{
					mGasMax = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMax").Value);
					mGasMin = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMin").Value);
					mLiquidMax = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMax").Value);
					mLiquidMin = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMin").Value);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					mGasMax = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMax").Value.Replace(",", "."));
					mGasMin = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierGasMin").Value.Replace(",", "."));
					mLiquidMax = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMax").Value.Replace(",", "."));
					mLiquidMin = Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("DefaultFlowMultiplierLiquidMin").Value.Replace(",", "."));
					ProjectData.ClearProjectError();
				}
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			else
			{
				mGasMax = 1.0;
				mGasMin = 0.8;
				mLiquidMax = 1.0;
				mLiquidMin = 0.8;
			}
		}

		protected override void Finalize()
		{
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mGasMin = Conversions.ToDouble(cXmlSerializer.ReadField("GasMin"));
			mGasMax = Conversions.ToDouble(cXmlSerializer.ReadField("GasMax"));
			mLiquidMin = Conversions.ToDouble(cXmlSerializer.ReadField("LiquidMin"));
			mLiquidMax = Conversions.ToDouble(cXmlSerializer.ReadField("LiquidMax"));
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteField("GasMin", mGasMin);
			cXmlSerializer.WriteField("GasMax", mGasMax);
			cXmlSerializer.WriteField("LiquidMin", mLiquidMin);
			cXmlSerializer.WriteField("LiquidMax", mLiquidMax);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
