using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CPackingGeometry : ISerializable, IGeometry
	{
		private string mGeometryName;

		[AccessedThroughProperty("mNTSReq")]
		private CValue _mNTSReq;

		private CValue mDiameter;

		private CValue mThickness;

		[AccessedThroughProperty("mHeight")]
		private CValue _mHeight;

		private CValue mReserveHeight;

		private CFlowMultiplier mFlowMultiplier;

		private CPackingCatalystProperties mCatalystProperties;

		private CValue mNoOfM250XLayers;

		[AccessedThroughProperty("mNTSMReq")]
		private CValue _mNTSMReq;

		[AccessedThroughProperty("mHETP")]
		private CValue _mHETP;

		private CStringValue mPackingType;

		private CStringValue mMaterialType;

		private bool mIsIring;

		private CBoolValue mHasHalfHeight;

		private string mGeometryId;

		[AccessedThroughProperty("mHeightIsCalculated")]
		private CBoolValue _mHeightIsCalculated;

		private virtual CValue mNTSReq
		{
			get
			{
				return _mNTSReq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mNTSReq_Changed;
				if (_mNTSReq != null)
				{
					_mNTSReq.Changed -= obj;
				}
				_mNTSReq = value;
				if (_mNTSReq != null)
				{
					_mNTSReq.Changed += obj;
				}
			}
		}

		private virtual CValue mHeight
		{
			get
			{
				return _mHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CValue.ChangingEventHandler obj = mHeight_Changing;
				IUnifiedValue.ChangedEventHandler obj2 = mHeight_Changed;
				if (_mHeight != null)
				{
					_mHeight.Changing -= obj;
					_mHeight.Changed -= obj2;
				}
				_mHeight = value;
				if (_mHeight != null)
				{
					_mHeight.Changing += obj;
					_mHeight.Changed += obj2;
				}
			}
		}

		private virtual CValue mNTSMReq
		{
			get
			{
				return _mNTSMReq;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mNTSMReq_Changed;
				if (_mNTSMReq != null)
				{
					_mNTSMReq.Changed -= obj;
				}
				_mNTSMReq = value;
				if (_mNTSMReq != null)
				{
					_mNTSMReq.Changed += obj;
				}
			}
		}

		private virtual CValue mHETP
		{
			get
			{
				return _mHETP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mHETP_Changed;
				if (_mHETP != null)
				{
					_mHETP.Changed -= obj;
				}
				_mHETP = value;
				if (_mHETP != null)
				{
					_mHETP.Changed += obj;
				}
			}
		}

		private virtual CBoolValue mHeightIsCalculated
		{
			get
			{
				return _mHeightIsCalculated;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolValue.ChangingEventHandler obj = mHeightIsCalculated_Changing;
				CBoolValue.ChangedEventHandler obj2 = mHeightIsCalculated_Changed;
				if (_mHeightIsCalculated != null)
				{
					_mHeightIsCalculated.Changing -= obj;
					_mHeightIsCalculated.Changed -= obj2;
				}
				_mHeightIsCalculated = value;
				if (_mHeightIsCalculated != null)
				{
					_mHeightIsCalculated.Changing += obj;
					_mHeightIsCalculated.Changed += obj2;
				}
			}
		}

		public CValue NoOfM250XLayers
		{
			get
			{
				if (HasNoOfM250XLayers())
				{
					if (mNoOfM250XLayers == null)
					{
						mNoOfM250XLayers = ValueFactory.CreateDimensionlessValue(1.0, 1.0, 2.0);
					}
					return mNoOfM250XLayers;
				}
				return null;
			}
		}

		public CPackingCatalystProperties CatalystProperties
		{
			get
			{
				if (HasCatalystProperties())
				{
					if (mCatalystProperties == null)
					{
						mCatalystProperties = new CPackingCatalystProperties();
					}
					return mCatalystProperties;
				}
				return null;
			}
		}

		public CBoolValue HeightIsCalculated => mHeightIsCalculated;

		public bool IsRing
		{
			get
			{
				int try0000_dispatch = -1;
				int num2 = default(int);
				bool flag;
				int num = default(int);
				while (true)
				{
					try
					{
						/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
						switch (try0000_dispatch)
						{
						default:
							ProjectData.ClearProjectError();
							num2 = 2;
							flag = mdlPackingCalc.Packtxt2PackObject(mPackingType.RawValue).IsRing;
							goto end_IL_0000;
						case 35:
							num = -1;
							switch (num2)
							{
							case 2:
								flag = false;
								goto end_IL_0000;
							}
							break;
						}
						goto IL_0059;
						end_IL_0000:;
					}
					catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
					{
						ProjectData.SetProjectError((Exception)obj);
						try0000_dispatch = 35;
						continue;
					}
					break;
					IL_0059:
					throw ProjectData.CreateProjectError(-2146828237);
				}
				bool result = flag;
				if (num != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}
		}

		public CBoolValue HasHalfHeight => mHasHalfHeight;

		public string GeometryId
		{
			get
			{
				return mGeometryId;
			}
			set
			{
				mGeometryId = value;
			}
		}

		public CStringValue MaterialType => mMaterialType;

		public CStringValue PackingType => mPackingType;

		public CValue NTSMReq
		{
			get
			{
				CalculateNTSMReq();
				return mNTSMReq;
			}
		}

		public CValue HETP
		{
			get
			{
				CalculateNTSMReq();
				return mHETP;
			}
		}

		public CFlowMultiplier FlowMultiplier
		{
			get
			{
				return mFlowMultiplier;
			}
			set
			{
				mFlowMultiplier = value;
			}
		}

		public CValue height => mHeight;

		public CValue ReserveHeight => mReserveHeight;

		public CValue Thickness => mThickness;

		public CValue Diameter => mDiameter;

		public CValue NTSReq => mNTSReq;

		public string GeometryName
		{
			get
			{
				return mGeometryName;
			}
			set
			{
				mGeometryName = value;
			}
		}

		private double ExplicitThickness
		{
			get
			{
				if (!IsRing)
				{
					switch (mdlPackingCalc.Packtxt2index(mPackingType.RawValue))
					{
					case 20:
					case 21:
					case 22:
					case 48:
						return 0.16;
					case 23:
						return 0.4;
					default:
						return Math.Round(mThickness.SI, 2);
					}
				}
				return Math.Round(mThickness.SI, 2);
			}
		}

		public IGeometry Copy()
		{
			CPackingGeometry cPackingGeometry = new CPackingGeometry();
			string newKey = CProject.KeyProvider.GetNewKey("Packing");
			cPackingGeometry.Init(newKey, newKey);
			CPackingGeometry cPackingGeometry2 = cPackingGeometry;
			cPackingGeometry2.PackingType.RawValue = PackingType.RawValue;
			if (HasCatalystProperties())
			{
				cPackingGeometry2.CatalystProperties.Porosity.US = CatalystProperties.Porosity.US;
			}
			cPackingGeometry2.Diameter.US = Diameter.US;
			cPackingGeometry2.FlowMultiplier = FlowMultiplier;
			cPackingGeometry2.HasHalfHeight.RawValue = HasHalfHeight.RawValue;
			cPackingGeometry2.height.US = height.US;
			cPackingGeometry2.HeightIsCalculated.RawValue = HeightIsCalculated.RawValue;
			cPackingGeometry2.MaterialType.RawValue = MaterialType.RawValue;
			if (HasNoOfM250XLayers())
			{
				cPackingGeometry2.NoOfM250XLayers.US = NoOfM250XLayers.US;
			}
			cPackingGeometry2.NTSMReq.US = NTSMReq.US;
			cPackingGeometry2.NTSReq.US = NTSReq.US;
			cPackingGeometry2.HETP.US = HETP.US;
			cPackingGeometry2.ReserveHeight.US = ReserveHeight.US;
			cPackingGeometry2.Thickness.US = Thickness.US;
			cPackingGeometry2 = null;
			return cPackingGeometry;
		}

		IGeometry IGeometry.Copy()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Copy
			return this.Copy();
		}

		public bool HasNoOfM250XLayers()
		{
			return Operators.CompareString(mPackingType.RawValue, "OF-C.36", TextCompare: false) == 0;
		}

		public bool HasCatalystProperties()
		{
			return (Operators.CompareString(mPackingType.RawValue, "KSP11", TextCompare: false) == 0) | (Operators.CompareString(mPackingType.RawValue, "KSP12", TextCompare: false) == 0);
		}

		public void Init(string aGeometryName, string aGeometryId)
		{
			mGeometryName = aGeometryName;
			mGeometryId = aGeometryId;
		}

		void IGeometry.Init(string aGeometryName, string aGeometryId)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Init
			this.Init(aGeometryName, aGeometryId);
		}

		private void CalculateNTSMReq()
		{
			if (!mHeightIsCalculated.RawValue & (mHeight.US != 0.0))
			{
				mNTSMReq.SI = mNTSReq.SI / mHeight.SI;
				CalculateHETP();
			}
		}

		private void CalculateHETP()
		{
			if (mNTSMReq.SI == 0.0)
			{
				mHETP.SI = 0.0;
			}
			else
			{
				mHETP.SI = 1000.0 / mNTSMReq.SI;
			}
		}

		public void CalculateHeight(bool aForceCalculation = false)
		{
			if (!(!mHeightIsCalculated.RawValue && !aForceCalculation))
			{
				if (!mHeightIsCalculated.RawValue)
				{
					mHeight.SI = GetNormHeight(mHeight.SI);
				}
				else if (mNTSReq != null && ((mNTSMReq.SI != 0.0) & (mNTSReq.SI != 0.0)))
				{
					mHeight.SI = GetNormHeight(mNTSReq.SI / mNTSMReq.SI);
				}
			}
		}

		private double GetNormHeight(double aHeight)
		{
			PackingType packingType = mdlPackingCalc.Packtxt2PackObject(mPackingType.RawValue);
			checked
			{
				double result;
				if (packingType == null)
				{
					result = aHeight;
				}
				else
				{
					double num = mdlPackingCalc.ElementHeight((short)packingType.Index, mMaterialType.RawValue);
					result = aHeight;
					if (Operators.CompareString(mPackingType.RawValue, "OF-C.36", TextCompare: false) == 0)
					{
						short num2 = (short)Math.Round(NoOfM250XLayers.SI);
						double num3 = aHeight - (double)num2 * mdlPackingCalc.packingTypes[8].Height;
						double num4 = Math.Ceiling(num3 / num);
						result = num4 * num + (double)num2 * mdlPackingCalc.packingTypes[8].Height;
					}
					else if (HasHalfHeight.RawValue & !IsRing)
					{
						double num3 = num / 2.0;
						if (Math.Abs(Conversion.Int(aHeight / num3) - aHeight / num3) > 0.0001)
						{
							double num5 = Math.Ceiling(aHeight / num3);
							result = num5 * num3;
						}
					}
					else if ((!IsRing & !HasHalfHeight.RawValue) && Math.Abs(Conversion.Int(aHeight / num) - aHeight / num) > 0.0001)
					{
						double num5 = Math.Ceiling(aHeight / num);
						result = num5 * num;
					}
				}
				return result;
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mGeometryName = Conversions.ToString(cXmlSerializer.ReadField("GeometryName"));
			mIsIring = Conversions.ToBoolean(cXmlSerializer.ReadField("IsIring"));
			mGeometryId = Conversions.ToString(cXmlSerializer.ReadField("GeometryId"));
			if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				mPackingType.RawValue = Conversions.ToString(cXmlSerializer.ReadField("PackingType"));
				mMaterialType.RawValue = Conversions.ToString(cXmlSerializer.ReadField("MaterialType"));
				mHeightIsCalculated.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("HeightIsCalculated"));
				mHasHalfHeight.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("HasHalfHeight"));
			}
			else
			{
				cXmlSerializer.ReadSerializable("PackingType", mPackingType);
				cXmlSerializer.ReadSerializable("MaterialType", mMaterialType);
				cXmlSerializer.ReadSerializable("HeightIsCalculated", mHeightIsCalculated);
				cXmlSerializer.ReadSerializable("HasHalfHeight", mHasHalfHeight);
			}
			cXmlSerializer.ReadSerializable("Diameter", mDiameter);
			cXmlSerializer.ReadSerializable("Thickness", mThickness);
			cXmlSerializer.ReadSerializable("Height", mHeight);
			cXmlSerializer.ReadSerializable("ReserveHeight", mReserveHeight);
			cXmlSerializer.ReadSerializable("FlowMultiplier", mFlowMultiplier);
			cXmlSerializer.ReadSerializable("NTSReq", mNTSReq);
			cXmlSerializer.ReadSerializable("NTSMReq", mNTSMReq);
			cXmlSerializer.ReadSerializable("HETP", mHETP);
			if (HasCatalystProperties())
			{
				mCatalystProperties = new CPackingCatalystProperties();
				cXmlSerializer.ReadSerializable("CaralystProperties", mCatalystProperties);
			}
			if (HasNoOfM250XLayers())
			{
				cXmlSerializer.ReadSerializable("NoOfM250XLayers", NoOfM250XLayers);
			}
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			PackingType packingType = mdlPackingCalc.Packtxt2PackObject(mPackingType.RawValue);
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteField("GeometryName", mGeometryName);
			cXmlSerializer.WriteField("IsIring", mIsIring);
			cXmlSerializer.WriteField("GeometryId", mGeometryId);
			cXmlSerializer.WriteField("ConstructionTypeCode", packingType.ConstructionTypeCode(mDiameter.SI / 1000.0));
			cXmlSerializer.WriteField("SurfaceCode", packingType.SurfaceCode);
			cXmlSerializer.WriteField("GeneralPackingType", packingType.GeneralPackingType);
			cXmlSerializer.WriteField("ExplicitThickness", ExplicitThickness);
			cXmlSerializer.WriteSerializable("HeightIsCalculated", mHeightIsCalculated);
			cXmlSerializer.WriteSerializable("HasHalfHeight", mHasHalfHeight);
			cXmlSerializer.WriteSerializable("PackingType", mPackingType);
			cXmlSerializer.WriteSerializable("MaterialType", mMaterialType);
			cXmlSerializer.WriteSerializable("Diameter", mDiameter);
			cXmlSerializer.WriteSerializable("Thickness", mThickness);
			cXmlSerializer.WriteSerializable("Height", mHeight);
			cXmlSerializer.WriteSerializable("ReserveHeight", mReserveHeight);
			cXmlSerializer.WriteSerializable("FlowMultiplier", mFlowMultiplier);
			cXmlSerializer.WriteSerializable("NTSReq", mNTSReq);
			cXmlSerializer.WriteSerializable("NTSMReq", mNTSMReq);
			cXmlSerializer.WriteSerializable("HETP", mHETP);
			if (HasCatalystProperties())
			{
				cXmlSerializer.WriteSerializable("CaralystProperties", mCatalystProperties);
			}
			if (HasNoOfM250XLayers())
			{
				cXmlSerializer.WriteSerializable("NoOfM250XLayers", mNoOfM250XLayers);
			}
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mHasHalfHeight = new CBoolValue();
			HasHalfHeight.RawValue = false;
			mGeometryName = "DefaultPacking";
			mMaterialType = new CStringValue();
			mMaterialType.RawValue = "1.4301";
			mPackingType = new CStringValue();
			mPackingType.RawValue = "M250.Y";
			mHeightIsCalculated = new CBoolValue();
			mHeightIsCalculated.RawValue = true;
			mDiameter = ValueFactory.CreateLengthValue(120.0, 1.0, 1000.0, "#0.00", "#0", "Diameter__", "Diameter__");
			mDiameter.US = 120.0;
			mHeight = ValueFactory.CreateLengthInMeterValue(20.0, 0.003, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Height__", "Height__");
			if (!mHeightIsCalculated.RawValue)
			{
				mHeight.SI = 6.09;
			}
			mReserveHeight = ValueFactory.CreateLengthInMeterValue(0.0, 0.0, 100.0, "#0.000", "#0.000", "Reserve height__", "Reserve height__");
			mNTSMReq = ValueFactory.CreateNumberPerLengthInMeterValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00");
			mHETP = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Height Equivalent of a Theoretical Plate__", "Height Equivalent of a Theoretical Plate__");
			mNTSReq = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Number of theoretical Stages__", "Number of theoretical Stages__");
			mNTSReq.SI = 0.0;
			CalculateHETP();
			mThickness = ValueFactory.CreateLengthValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.0000", "#0.00", "Thickness__", "Thickness__");
			mThickness.SI = mdlPackingCalc.packingTypes[9].Thickness[0];
			mFlowMultiplier = new CFlowMultiplier();
		}

		public CPackingGeometry()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mNTSReq = null;
			mDiameter = null;
			mThickness = null;
			mHeight = null;
			mReserveHeight = null;
			mFlowMultiplier = null;
			mCatalystProperties = null;
			mNoOfM250XLayers = null;
			mNTSMReq = null;
			mHETP = null;
			mPackingType = null;
			mMaterialType = null;
			mHasHalfHeight = null;
			mHeightIsCalculated = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		private void mHeight_Changed(object aSender, EventArgs aArgs)
		{
			CalculateNTSMReq();
		}

		private void mHeight_Changing(object aSender, double aOldValue, ref double aNewValue)
		{
			aNewValue = GetNormHeight(aNewValue * mHeight.conversionFactorToSI) / mHeight.conversionFactorToSI;
		}

		private void mHeightIsCalculated_Changed(object aSender, ValueChangedEventArgs<bool> aEventArgs)
		{
			if (mHeightIsCalculated.RawValue)
			{
				CalculateHeight();
			}
			else
			{
				CalculateNTSMReq();
			}
		}

		private void mHeightIsCalculated_Changing(object aSender, bool aOldValue, ref bool aNewValue)
		{
			if (mNTSMReq != null && mNTSReq.US == 0.0)
			{
				aNewValue = false;
			}
		}

		private void mHETP_Changed(object aSender, EventArgs aArgs)
		{
			if (mHETP.SI != 0.0)
			{
				mNTSMReq.SI = 1000.0 / mHETP.SI;
				CalculateHeight(aForceCalculation: true);
			}
		}

		private void mNTSMReq_Changed(object aSender, EventArgs aArgs)
		{
			CalculateHETP();
			CalculateHeight(aForceCalculation: true);
		}

		private void mNTSReq_Changed(object aSender, EventArgs aArgs)
		{
			if (mNTSReq.US == 0.0)
			{
				mNTSMReq.US = 0.0;
				mHeightIsCalculated.RawValue = false;
			}
			if (mHeightIsCalculated.RawValue)
			{
				CalculateHeight();
			}
			else
			{
				CalculateNTSMReq();
			}
		}
	}
}
