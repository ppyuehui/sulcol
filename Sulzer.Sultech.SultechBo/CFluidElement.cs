using System;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFluidElement : ISerializable
	{
		private string mTheId;

		private CValue mFlowG;

		private CValue mFlowL;

		private CValue mRhoG;

		private CValue mRhoL;

		private CValue mSigma;

		private CValue mEtaG;

		private CValue mEtaL;

		private CStringValue mDescription;

		private CValue mVolumetricFlowrateGas;

		private CValue mVolumetricFlowrateLiquid;

		private CBoolValue mRelevantForPressureDrop;

		private CValue mTmpSystemFactor;

		public CValue TmpSystemFactor => mTmpSystemFactor;

		public CBoolValue RelevantForPressureDrop => mRelevantForPressureDrop;

		public string id => mTheId;

		public CStringValue Description => mDescription;

		public CValue VolumetricFlowrateGas
		{
			get
			{
				mVolumetricFlowrateGas.US = mFlowG.US / (3600.0 * mRhoG.US);
				return mVolumetricFlowrateGas;
			}
		}

		public CValue VolumetricFlowrateLiquid
		{
			get
			{
				mVolumetricFlowrateLiquid.US = mFlowL.US / (3600.0 * mRhoL.US) * 448.831;
				return mVolumetricFlowrateLiquid;
			}
		}

		public CValue Vload
		{
			get
			{
				CValue cValue = ValueFactory.CreateVolumetricFlowrateGasValue();
				cValue.US = VolumetricFlowrateGas.US * Math.Pow(mRhoG.US / (mRhoL.US - mRhoG.US), 0.5);
				return cValue;
			}
		}

		public CValue Ql
		{
			get
			{
				CValue cValue = ValueFactory.CreateVolumetricFlowrateLiquidValue();
				cValue.US = mFlowL.US / (3600.0 * mRhoL.US);
				return cValue;
			}
		}

		public CValue EtaL
		{
			get
			{
				CValue result = mEtaL;
				SetEtaGValueConstraints();
				return result;
			}
		}

		public CValue EtaG => mEtaG;

		public CValue Sigma => mSigma;

		public CValue RhoL
		{
			get
			{
				CValue result = mRhoL;
				SetRhoGValueConstraints();
				return result;
			}
		}

		public CValue RhoG => mRhoG;

		public CValue FlowL => mFlowL;

		public CValue FlowG => mFlowG;

		public void Init(string aID, string aDescription)
		{
			mTheId = aID;
			mDescription.RawValue = aDescription;
			EtaG.US = 0.01;
			EtaL.US = 0.2;
			FlowG.US = 450000.0;
			FlowL.US = 240000.0;
			RhoG.US = 1.2;
			RhoL.US = 45.0;
			Sigma.US = 12.0;
		}

		public CFluidElement Copy()
		{
			CFluidElement cFluidElement = new CFluidElement();
			string newKey = CProject.KeyProvider.GetNewKey("Load");
			cFluidElement.Init(newKey, newKey);
			CFluidElement cFluidElement2 = cFluidElement;
			cFluidElement2.Description.RawValue = cFluidElement2.Description.RawValue;
			cFluidElement2.EtaG.US = EtaG.US;
			cFluidElement2.EtaL.US = EtaL.US;
			cFluidElement2.FlowG.US = FlowG.US;
			cFluidElement2.FlowL.US = FlowL.US;
			cFluidElement2.RhoG.US = RhoG.US;
			cFluidElement2.RhoL.US = RhoL.US;
			cFluidElement2.Sigma.US = Sigma.US;
			cFluidElement2 = null;
			CFluidElement result = cFluidElement;
			cFluidElement = null;
			return result;
		}

		private void SetEtaGValueConstraints()
		{
			mEtaG.ConstraintValueMaxUs = mEtaL.US;
			mEtaG.WarnConstraintValueMaxUs = mEtaL.US;
		}

		private void SetRhoGValueConstraints()
		{
			mRhoG.ConstraintValueMaxUs = mRhoL.US;
			mRhoG.WarnConstraintValueMaxUs = mRhoL.US;
		}

		public CFluidElement()
		{
			mFlowG = ValueFactory.CreateLoadValue(450000.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Gas", "Gas");
			mFlowL = ValueFactory.CreateLoadValue(240000.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Liquid", "Liquid");
			mRhoG = ValueFactory.CreateDensityValue(1.2, Limit.GREATER_ZERO, Limit.CALCULATED, "#0.0000", "#0.000", "Gas", "Gas");
			mRhoL = ValueFactory.CreateDensityValue(45.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Liquid", "Liquid");
			mSigma = ValueFactory.CreateTensionValue(12.0, 0.01, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Surface", "Surface");
			mEtaG = ValueFactory.CreateViscosityValue(0.008, Limit.GREATER_ZERO, Limit.CALCULATED, "#0.0000", "#0.0000", "Gas", "Gas");
			mEtaL = ValueFactory.CreateViscosityValue(0.2, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Liquid", "Liquid");
			mVolumetricFlowrateGas = ValueFactory.CreateVolumetricFlowrateGasValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Gas", "Gas");
			mVolumetricFlowrateLiquid = ValueFactory.CreateVolumetricFlowrateLiquidValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Liquid", "Liquid");
			mRelevantForPressureDrop = new CBoolValue();
			mRelevantForPressureDrop.RawValue = true;
			mDescription = new CStringValue();
			mDescription.RawValue = "Load ";
			SetEtaGValueConstraints();
			SetRhoGValueConstraints();
		}

		protected override void Finalize()
		{
			mFlowG = null;
			mFlowL = null;
			mRhoG = null;
			mRhoL = null;
			mSigma = null;
			mEtaG = null;
			mEtaL = null;
			mDescription = null;
			mVolumetricFlowrateGas = null;
			mVolumetricFlowrateLiquid = null;
			mRelevantForPressureDrop = null;
			mTmpSystemFactor = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				mTheId = CProject.KeyProvider.GetNewKey("Load");
				mTmpSystemFactor = ValueFactory.CreateDimensionlessValue(1.0);
				cXmlSerializer.ReadSerializable("Systemfactor", mTmpSystemFactor);
			}
			else
			{
				mTheId = Conversions.ToString(cXmlSerializer.ReadField("Id"));
			}
			cXmlSerializer.ReadSerializable("FlowG", mFlowG);
			cXmlSerializer.ReadSerializable("FlowL", mFlowL);
			cXmlSerializer.ReadSerializable("RhoG", mRhoG);
			cXmlSerializer.ReadSerializable("RhoL", mRhoL);
			cXmlSerializer.ReadSerializable("Sigma", mSigma);
			cXmlSerializer.ReadSerializable("EtaG", mEtaG);
			cXmlSerializer.ReadSerializable("EtaL", mEtaL);
			cXmlSerializer.ReadSerializable("Description", mDescription);
			cXmlSerializer.ReadSerializable("RelevantForPressureDrop", mRelevantForPressureDrop);
			cXmlSerializer.ReadSerializable("VolumetricFlowrateGas", mVolumetricFlowrateGas);
			cXmlSerializer.ReadSerializable("VolumetricFlowrateLiquid", mVolumetricFlowrateLiquid);
			cXmlSerializer = null;
			SetEtaGValueConstraints();
			SetRhoGValueConstraints();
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
			cXmlSerializer.WriteField("Id", mTheId);
			cXmlSerializer.WriteSerializable("FlowG", mFlowG);
			cXmlSerializer.WriteSerializable("FlowL", mFlowL);
			cXmlSerializer.WriteSerializable("RhoG", mRhoG);
			cXmlSerializer.WriteSerializable("RhoL", mRhoL);
			cXmlSerializer.WriteSerializable("Sigma", mSigma);
			cXmlSerializer.WriteSerializable("EtaG", mEtaG);
			cXmlSerializer.WriteSerializable("EtaL", mEtaL);
			cXmlSerializer.WriteSerializable("Description", mDescription);
			cXmlSerializer.WriteSerializable("RelevantForPressureDrop", mRelevantForPressureDrop);
			if (mdlSulcolGlobals.gExportType == mdlSulcolGlobals.ExportType.All)
			{
				cXmlSerializer.WriteSerializable("VolumetricFlowrateGas", mVolumetricFlowrateGas);
				cXmlSerializer.WriteSerializable("VolumetricFlowrateLiquid", mVolumetricFlowrateLiquid);
			}
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
