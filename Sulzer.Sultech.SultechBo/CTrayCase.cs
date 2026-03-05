using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayCase : ISerializable
	{
		private string mTheID;

		private CFluidElement mFluidElement;

		private CTrayResultElement mTrayResultElement;

		[AccessedThroughProperty("mFlowmultiplierGas")]
		private CIntegerValue _mFlowmultiplierGas;

		[AccessedThroughProperty("mFlowmultiplierLiquid")]
		private CIntegerValue _mFlowmultiplierLiquid;

		[AccessedThroughProperty("mFlowL")]
		private CValue _mFlowL;

		[AccessedThroughProperty("mFlowG")]
		private CValue _mFlowG;

		private CValue mGasFlow;

		private CValue mLiquidFlow;

		private virtual CIntegerValue mFlowmultiplierGas
		{
			get
			{
				return _mFlowmultiplierGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mFlowmultiplierGas_Changed;
				if (_mFlowmultiplierGas != null)
				{
					_mFlowmultiplierGas.Changed -= obj;
				}
				_mFlowmultiplierGas = value;
				if (_mFlowmultiplierGas != null)
				{
					_mFlowmultiplierGas.Changed += obj;
				}
			}
		}

		private virtual CIntegerValue mFlowmultiplierLiquid
		{
			get
			{
				return _mFlowmultiplierLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mFlowmultiplierLiquid_Changed;
				if (_mFlowmultiplierLiquid != null)
				{
					_mFlowmultiplierLiquid.Changed -= obj;
				}
				_mFlowmultiplierLiquid = value;
				if (_mFlowmultiplierLiquid != null)
				{
					_mFlowmultiplierLiquid.Changed += obj;
				}
			}
		}

		private virtual CValue mFlowL
		{
			get
			{
				return _mFlowL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mFlowL_Changed;
				if (_mFlowL != null)
				{
					_mFlowL.Changed -= obj;
				}
				_mFlowL = value;
				if (_mFlowL != null)
				{
					_mFlowL.Changed += obj;
				}
			}
		}

		private virtual CValue mFlowG
		{
			get
			{
				return _mFlowG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mFlowG_Changed;
				if (_mFlowG != null)
				{
					_mFlowG.Changed -= obj;
				}
				_mFlowG = value;
				if (_mFlowG != null)
				{
					_mFlowG.Changed += obj;
				}
			}
		}

		public string id => mTheID;

		public CFluidElement fluidElement
		{
			get
			{
				return mFluidElement;
			}
			set
			{
				mFluidElement = value;
				mFlowG = mFluidElement.FlowG;
				mFlowL = mFluidElement.FlowL;
				mFlowmultiplierGas_Changed(mFlowmultiplierGas, new ValueChangedEventArgs<double>(mFlowmultiplierGas.get_RawValue(aForceThrough: false)));
				mFlowmultiplierLiquid_Changed(mFlowmultiplierLiquid, new ValueChangedEventArgs<double>(mFlowmultiplierLiquid.get_RawValue(aForceThrough: false)));
			}
		}

		public CTrayResultElement ResultElement => mTrayResultElement;

		public CIntegerValue FlowMultiplierGas
		{
			get
			{
				return mFlowmultiplierGas;
			}
			set
			{
				mFlowmultiplierGas = value;
			}
		}

		public CIntegerValue FlowMultiplierLiquid
		{
			get
			{
				return mFlowmultiplierLiquid;
			}
			set
			{
				mFlowmultiplierLiquid = value;
			}
		}

		public CValue gasFlow => mGasFlow;

		public CValue liquidFlow => mLiquidFlow;

		public double LiquidFlowInM3PerH => liquidFlow.SI / mFluidElement.RhoL.SI;

		public CTrayCase Copy()
		{
			CTrayCase cTrayCase = new CTrayCase();
			CTrayCase cTrayCase2 = cTrayCase;
			cTrayCase2.Init(fluidElement.Copy(), FlowMultiplierGas.get_RawValue(aForceThrough: false), FlowMultiplierLiquid.get_RawValue(aForceThrough: false));
			cTrayCase2.ResultElement.GetDataFromTemplateObject(ResultElement);
			cTrayCase2 = null;
			return cTrayCase;
		}

		public void Init(CFluidElement aFluidElement, short aFMGas, short aFMLiquid)
		{
			mTheID = aFluidElement.id;
			fluidElement = aFluidElement;
			mFlowmultiplierGas.set_RawValue(aForceThrough: false, aFMGas);
			mFlowmultiplierLiquid.set_RawValue(aForceThrough: false, aFMLiquid);
		}

		private void ClassInitialize()
		{
			mFluidElement = new CFluidElement();
			mGasFlow = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Gas Flow__", "Gas Flow__");
			mLiquidFlow = ValueFactory.CreateLoadValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Liquid Flow__", "Liquid Flow__");
			mTrayResultElement = new CTrayResultElement();
			mFlowmultiplierGas = new CIntegerValue();
			mFlowmultiplierGas.Init(0, 500);
			mFlowmultiplierLiquid = new CIntegerValue();
			mFlowmultiplierLiquid.Init(0, 500);
		}

		public CTrayCase()
		{
			ClassInitialize();
		}

		protected override void Finalize()
		{
			mFluidElement = null;
			mTrayResultElement = null;
			mFlowmultiplierGas = null;
			mFlowmultiplierLiquid = null;
			mFlowL = null;
			mFlowG = null;
			mGasFlow = null;
			mLiquidFlow = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mTheID = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			cXmlSerializer.ReadSerializable("FlowmultiplierGas", mFlowmultiplierGas);
			cXmlSerializer.ReadSerializable("FlowmultiplierLiquid", mFlowmultiplierLiquid);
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
			cXmlSerializer.WriteField("Id", mTheID);
			cXmlSerializer.WriteSerializable("FlowmultiplierGas", mFlowmultiplierGas);
			cXmlSerializer.WriteSerializable("FlowmultiplierLiquid", mFlowmultiplierLiquid);
			if (mdlSulcolGlobals.gExportType == mdlSulcolGlobals.ExportType.All)
			{
				cXmlSerializer.WriteSerializable("TrayResultElement", mTrayResultElement);
			}
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void mFlowG_Changed(object aSender, EventArgs aArgs)
		{
			mFlowmultiplierGas_Changed(mFlowmultiplierGas, new ValueChangedEventArgs<double>(mFlowmultiplierGas.get_RawValue(aForceThrough: false)));
		}

		private void mFlowL_Changed(object aSender, EventArgs aArgs)
		{
			mFlowmultiplierLiquid_Changed(mFlowmultiplierLiquid, new ValueChangedEventArgs<double>(mFlowmultiplierLiquid.get_RawValue(aForceThrough: false)));
		}

		private void mFlowmultiplierGas_Changed(object aSender, EventArgs aArgs)
		{
			mGasFlow.US = mFluidElement.FlowG.US * (double)mFlowmultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
		}

		private void mFlowmultiplierLiquid_Changed(object aSender, EventArgs aArgs)
		{
			mLiquidFlow.US = mFluidElement.FlowL.US * (double)mFlowmultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
		}
	}
}
