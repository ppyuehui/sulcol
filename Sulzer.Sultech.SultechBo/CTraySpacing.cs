using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTraySpacing : ISerializable
	{
		public enum eStreamType
		{
			stFeedLiquid,
			stFeedGas,
			stDrawOffLiquid,
			stDrawOffGas
		}

		private CFeedGas mFeedGas;

		private CFeedLiquid mFeedLiquid;

		private CDrawoffGas mDrawoffGas;

		private CDrawoffLiquid mDrawoffLiquid;

		private InternalBase mInternal;

		private CValue mTraySpacing;

		private CValue mElevation;

		private CValue mExistingNozzlePosition;

		private CBoolValue mExistingNozzle;

		private eStreamType mStreamType;

		private CIntegerValue mPosition;

		public NozzleBase Stream
		{
			get
			{
				NozzleBase result = null;
				switch (mStreamType)
				{
				case eStreamType.stFeedLiquid:
					result = mFeedLiquid;
					break;
				case eStreamType.stDrawOffLiquid:
					result = mDrawoffLiquid;
					break;
				case eStreamType.stFeedGas:
					result = mFeedGas;
					break;
				case eStreamType.stDrawOffGas:
					result = mDrawoffGas;
					break;
				}
				return result;
			}
		}

		public InternalBase StreamInternal => mInternal;

		public string id => Conversions.ToString((int)mPosition.get_RawValue(aForceThrough: false)) + "_" + Conversions.ToString((int)mStreamType) + "_" + Conversions.ToString(mExistingNozzlePosition.SI);

		public CValue traySpacing => mTraySpacing;

		public CValue Elevation => mElevation;

		public CValue ExistingNozzlePosition => mExistingNozzlePosition;

		public CBoolValue ExistingNozzle => mExistingNozzle;

		public eStreamType StreamType => mStreamType;

		public string StreamTypeAsString
		{
			get
			{
				string result = string.Empty;
				switch (StreamType)
				{
				case eStreamType.stFeedLiquid:
					result = "Liquid Feed";
					break;
				case eStreamType.stFeedGas:
					result = "Gas Feed";
					break;
				case eStreamType.stDrawOffLiquid:
					result = "Liquid DrawOff";
					break;
				case eStreamType.stDrawOffGas:
					result = "Gas DrawOff";
					break;
				}
				return result;
			}
		}

		public CValue StreamRate
		{
			get
			{
				CValue result = null;
				switch (StreamType)
				{
				case eStreamType.stFeedLiquid:
					result = ((CFeedLiquid)Stream).LiquidFeedRate;
					break;
				case eStreamType.stFeedGas:
					result = ((CFeedGas)Stream).GasFeedRate;
					break;
				case eStreamType.stDrawOffLiquid:
					result = ((CDrawoffLiquid)Stream).LiquidDrawoffRate;
					break;
				case eStreamType.stDrawOffGas:
					result = ((CDrawoffGas)Stream).GasDrawoffRate;
					break;
				}
				return result;
			}
		}

		public CValue StreamDensity
		{
			get
			{
				CValue result = null;
				switch (StreamType)
				{
				case eStreamType.stFeedLiquid:
					result = ((CFeedLiquid)Stream).LiquidFeedDensity;
					break;
				case eStreamType.stFeedGas:
					result = ((CFeedGas)Stream).GasFeedDensity;
					break;
				case eStreamType.stDrawOffLiquid:
					result = ((CDrawoffLiquid)Stream).LiquidDrawoffDensity;
					break;
				case eStreamType.stDrawOffGas:
					result = ((CDrawoffGas)Stream).GasDrawoffDensity;
					break;
				}
				return result;
			}
		}

		public CIntegerValue Position => mPosition;

		public void Init(eStreamType aStreamType)
		{
			mStreamType = aStreamType;
			switch (mStreamType)
			{
			case eStreamType.stFeedLiquid:
				if (mFeedLiquid == null)
				{
					mFeedLiquid = new CFeedLiquid();
				}
				mInternal = mFeedLiquid;
				break;
			case eStreamType.stDrawOffLiquid:
				if (mDrawoffLiquid == null)
				{
					mDrawoffLiquid = new CDrawoffLiquid();
				}
				mInternal = mDrawoffLiquid;
				break;
			case eStreamType.stFeedGas:
				if (mFeedGas == null)
				{
					mFeedGas = new CFeedGas();
				}
				mInternal = mFeedGas;
				break;
			case eStreamType.stDrawOffGas:
				if (mDrawoffGas == null)
				{
					mDrawoffGas = new CDrawoffGas();
				}
				mInternal = mDrawoffGas;
				break;
			}
		}

		public bool IsInitialized()
		{
			return Stream != null;
		}

		public bool CalculateNozzlePosition()
		{
			mdlInternalsCalc.CalculateAllPositionAndHeights();
			short num = 0;
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			checked
			{
				for (short num2 = (short)trays.Count; num2 >= 1; num2 = (short)unchecked(num2 + -1))
				{
					double num3 = Conversions.ToDouble(Operators.MultiplyObject(Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "SketchInfo", new object[0], null, null, null), null, "PosY", new object[0], null, null, null), mdlSulcolGlobals.gProject.Column.SketchParams.strty), 1000));
					if (Conversions.ToBoolean(Operators.AndObject(ExistingNozzlePosition.SI > num3, Operators.CompareObjectLess(ExistingNozzlePosition.SI, Operators.AddObject(num3, Operators.MultiplyObject(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "SketchInfo", new object[0], null, null, null), null, "height", new object[0], null, null, null), 1000)), TextCompare: false))))
					{
						double num4 = num3;
						short num5 = Conversions.ToShort(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null));
						for (short num6 = 1; num6 <= num5; num6 = (short)unchecked(num6 + 1))
						{
							num = (short)(num + 1);
							double maxTraySpacingBySectionAndRelativeTrayNumber = mdlSulcolGlobals.gProject.Column.TraySpacingController.GetMaxTraySpacingBySectionAndRelativeTrayNumber((CSection)trays[num2], num6);
							if ((ExistingNozzlePosition.SI > num4) & (ExistingNozzlePosition.SI < num4 + maxTraySpacingBySectionAndRelativeTrayNumber))
							{
								Position.set_RawValue(aForceThrough: false, num);
								Elevation.SI = ExistingNozzlePosition.SI - num4;
								return true;
							}
							num4 += maxTraySpacingBySectionAndRelativeTrayNumber;
						}
					}
					else
					{
						num = Conversions.ToShort(Operators.AddObject(num, NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)));
					}
				}
				Position.set_RawValue(aForceThrough: false, (short)0);
				Elevation.US = 0.0;
				traySpacing.US = 0.0;
				bool result = default(bool);
				return result;
			}
		}

		public void CalculateNozzleDiameter()
		{
			CSection sectionByTrayNumber = mdlSulcolGlobals.gProject.Column.TraySpacingController.GetSectionByTrayNumber(Position.get_RawValue(aForceThrough: false));
			if (Stream != null)
			{
				NozzleBase stream = Stream;
				if (!Stream.CalculateNozzleDiameter(sectionByTrayNumber) & !stream.NozzleDiameter.IsUserInput)
				{
					stream.NozzleDiameter.WarningMessage = "Cannot calculate diameter because density is 0 or type is NONE.";
				}
				stream = null;
			}
		}

		public void CalculateTraySpacing()
		{
			CSection sectionByTrayNumber = mdlSulcolGlobals.gProject.Column.TraySpacingController.GetSectionByTrayNumber(Position.get_RawValue(aForceThrough: false));
			if (sectionByTrayNumber == null)
			{
				Position.set_RawValue(aForceThrough: false, (short)0);
				return;
			}
			double num = sectionByTrayNumber.TrayGeometryData.TraySpacing.SI;
			switch (StreamInternal.InternalType.RawValue)
			{
			case "SGO":
			case "SGP":
				num += 609.6;
				break;
			case "GOG":
				num = num + Stream.NozzleDiameter.SI + 203.2;
				break;
			case "GO":
				if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(sectionByTrayNumber.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "Flood", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 65, TextCompare: false))
				{
					num += 203.2;
				}
				break;
			}
			switch (StreamType)
			{
			case eStreamType.stFeedLiquid:
				if (((CFeedLiquid)Stream).SuperheatedLiquidFeed.RawValue)
				{
					num += Stream.NozzleDiameter.SI;
				}
				break;
			case eStreamType.stFeedGas:
				if (((CFeedGas)Stream).MixedFeed.RawValue)
				{
					num += Stream.NozzleDiameter.SI;
				}
				break;
			}
			traySpacing.SI = num;
		}

		public void DoCalculation()
		{
			CalculateNozzleDiameter();
			if (!ExistingNozzle.RawValue || CalculateNozzlePosition())
			{
				CalculateTraySpacing();
				CalculateElevation();
			}
		}

		public void CalculateElevation()
		{
			if (!ExistingNozzle.RawValue && StreamInternal != null)
			{
				string rawValue = StreamInternal.InternalType.RawValue;
				if (Operators.CompareString(rawValue, "DCTrap", TextCompare: false) == 0)
				{
					Elevation.US = Stream.NozzleDiameter.US / 2.0;
				}
				else
				{
					Elevation.US = traySpacing.US * 2.0 / 3.0;
				}
			}
		}

		private void ClassInitialize()
		{
			mTraySpacing = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "0", "Tray Spacing__", "Tray Spacing__");
			mElevation = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "0", "Elevation__", "Elevation__");
			mExistingNozzlePosition = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "0", "Existing Nozzle Position__", "Existing Nozzle Position__");
			mExistingNozzle = new CBoolValue();
			mPosition = new CIntegerValue();
		}

		public CTraySpacing()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mFeedGas = null;
			mFeedLiquid = null;
			mDrawoffGas = null;
			mDrawoffLiquid = null;
			mInternal = null;
			mTraySpacing = null;
			mElevation = null;
			mExistingNozzlePosition = null;
			mExistingNozzle = null;
			mPosition = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mStreamType = (eStreamType)Conversions.ToInteger(cXmlSerializer.ReadField("StreamType"));
			switch (mStreamType)
			{
			case eStreamType.stFeedLiquid:
				mFeedLiquid = new CFeedLiquid();
				cXmlSerializer.ReadSerializable("FeedLiquid", mFeedLiquid);
				mInternal = mFeedLiquid;
				break;
			case eStreamType.stFeedGas:
				mFeedGas = new CFeedGas();
				cXmlSerializer.ReadSerializable("FeedGas", mFeedGas);
				mInternal = mFeedGas;
				break;
			case eStreamType.stDrawOffLiquid:
				mDrawoffLiquid = new CDrawoffLiquid();
				cXmlSerializer.ReadSerializable("DrawoffLiquid", mDrawoffLiquid);
				mInternal = mDrawoffLiquid;
				break;
			case eStreamType.stDrawOffGas:
				mDrawoffGas = new CDrawoffGas();
				cXmlSerializer.ReadSerializable("DrawoffGas", mDrawoffGas);
				mInternal = mDrawoffGas;
				break;
			}
			cXmlSerializer.ReadSerializable("TraySpacing", mTraySpacing);
			cXmlSerializer.ReadSerializable("Elevation", mElevation);
			cXmlSerializer.ReadSerializable("ExistingNozzlePosition", mExistingNozzlePosition);
			cXmlSerializer.ReadSerializable("ExistingNozzle", mExistingNozzle);
			cXmlSerializer.ReadSerializable("Position", mPosition);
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
			cXmlSerializer.WriteSerializable("FeedGas", mFeedGas);
			cXmlSerializer.WriteSerializable("FeedLiquid", mFeedLiquid);
			cXmlSerializer.WriteSerializable("DrawoffGas", mDrawoffGas);
			cXmlSerializer.WriteSerializable("DrawoffLiquid", mDrawoffLiquid);
			cXmlSerializer.WriteSerializable("TraySpacing", mTraySpacing);
			cXmlSerializer.WriteSerializable("Elevation", mElevation);
			cXmlSerializer.WriteSerializable("ExistingNozzlePosition", mExistingNozzlePosition);
			cXmlSerializer.WriteSerializable("ExistingNozzle", mExistingNozzle);
			cXmlSerializer.WriteSerializable("Position", mPosition);
			cXmlSerializer.WriteField("StreamType", (int)mStreamType);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
