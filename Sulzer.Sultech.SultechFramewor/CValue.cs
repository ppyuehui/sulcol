using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	[DebuggerDisplay("{UnifiedValue(False)} {Label}")]
	public class CValue : ISerializable, IDisposable, IUnifiedValue
	{
		public delegate void ChangingEventHandler(object aSender, double aOldValue, ref double aNewValue);

		private string mLabelUS;

		private string mLabelSI;

		private double mRawValue;

		private double mConversionFactorToSI;

		private double mConversionOffsetToSI;

		private string mFormatStringUS;

		private string mFormatStringSI;

		private string mToolTipInfoUS;

		private string mToolTipInfoSI;

		private CUnitTypeModel mUnitTypeModel;

		private CErrorState mErrorState;

		private double mConstraintValueMax;

		private double mConstraintValueMin;

		private double mWarnConstraintValueMax;

		private double mWarnConstraintValueMin;

		private string mMax_Warning_Message;

		private string[] mMax_Warning_Response;

		private string[] mMax_Condition_String;

		private bool mErrorMaxFlag;

		private string mMin_Warning_Message;

		private string[] mMin_Warning_Response;

		private string[] mMin_Condition_String;

		private bool mErrorMinFlag;

		private bool mIsUserInput;

		private double mMaxValueToShow;

		private double mMinValueToShow;

		private string mMaxExceedString;

		private string mMinExceedString;

		private bool mValueIsNA;

		private bool mShowExponential;

		private ChangingEventHandler ChangingEvent;

		private IUnifiedValue.ChangedEventHandler ChangedEvent;

		private IUnifiedValue.IsUserInputChangedEventHandler IsUserInputChangedEvent;

		private IUnifiedValue.ErrorstateChangedEventHandler ErrorstateChangedEvent;

		private bool disposedValue;

		public bool IsUserInput
		{
			get
			{
				return mIsUserInput;
			}
			set
			{
				if (value != mIsUserInput)
				{
					mIsUserInput = value;
					IsUserInputChangedEvent?.Invoke(this, EventArgs.Empty);
				}
			}
		}

		public ErrorState State
		{
			get
			{
				if (ValueIsNA)
				{
					return ErrorState.esNone;
				}
				return mErrorState.State;
			}
			set
			{
				mErrorState.State = value;
			}
		}

		public string ErrorMessage
		{
			get
			{
				return mErrorState.ErrorMessage;
			}
			set
			{
				mErrorState.ErrorMessage = value;
			}
		}

		public string WarningMessage
		{
			get
			{
				return mErrorState.WarningMessage;
			}
			set
			{
				mErrorState.WarningMessage = value;
			}
		}

		public bool IsExceeded
		{
			get
			{
				double num = ConvertUSValueToUnitType(mRawValue, mUnitTypeModel.unitType);
				return (((mMaxValueToShow != 0.0) & (num > mMaxValueToShow)) || ((mMinValueToShow != 0.0) & (num < mMinValueToShow))) ? true : false;
			}
		}

		public bool ValueIsNA
		{
			get
			{
				return mValueIsNA;
			}
			set
			{
				if (mValueIsNA != value)
				{
					mValueIsNA = value;
					RaiseChanged(mRawValue);
				}
			}
		}

		public double MaxValueToShow
		{
			get
			{
				return mMaxValueToShow;
			}
			set
			{
				mMaxValueToShow = value;
			}
		}

		public double MinValueToShow
		{
			set
			{
				mMinValueToShow = value;
			}
		}

		public string MaxExceedString
		{
			set
			{
				mMaxExceedString = value;
			}
		}

		public string MinExceedString
		{
			set
			{
				mMinExceedString = value;
			}
		}

		public double conversionFactorToSI
		{
			get
			{
				return mConversionFactorToSI;
			}
			set
			{
				mConversionFactorToSI = value;
			}
		}

		public double ConversionOffsetToSI
		{
			get
			{
				return mConversionOffsetToSI;
			}
			set
			{
				mConversionOffsetToSI = value;
			}
		}

		public double UnifiedValue
		{
			get
			{
				return ConvertUSValueToUnitType(mRawValue, mUnitTypeModel.unitType);
			}
			set
			{
				if (!mIsUserInput || aForceThrough)
				{
					SetRawValuePrivate(value, mUnitTypeModel.unitType);
				}
			}
		}

		public string ValueAsString
		{
			get
			{
				double num = ConvertUSValueToUnitType(mRawValue, mUnitTypeModel.unitType);
				if ((mMaxValueToShow != 0.0) & (num > mMaxValueToShow))
				{
					return mMaxExceedString;
				}
				if ((mMinValueToShow != 0.0) & (num < mMinValueToShow))
				{
					return mMinExceedString;
				}
				if (mValueIsNA)
				{
					return "N/A";
				}
				if ((num < 0.001 && num > 0.0) & mShowExponential)
				{
					return Strings.Format(num, "0.0##E-0;;#");
				}
				return Strings.Format(num, FormatString);
			}
		}

		public string Label => this.get_Label(mUnitTypeModel.unitType);

		public string Label => aUnittype switch
		{
			mdlSulcolGlobals.UnitType.US => mLabelUS, 
			mdlSulcolGlobals.UnitType.SI => mLabelSI, 
			_ => "UNITTYPE UNKNOWN", 
		};

		public string ToolTipInformation
		{
			get
			{
				string empty = string.Empty;
				if (mUnitTypeModel == null)
				{
					return string.Empty;
				}
				switch (mUnitTypeModel.unitType)
				{
				case mdlSulcolGlobals.UnitType.US:
					empty = mToolTipInfoUS;
					break;
				case mdlSulcolGlobals.UnitType.SI:
					empty = mToolTipInfoSI;
					break;
				}
				return empty;
			}
			set
			{
				mToolTipInfoUS = value;
				mToolTipInfoSI = value;
			}
		}

		public double RawValue
		{
			get
			{
				return ConvertUSValueToUnitType(mRawValue, aUnitType);
			}
			set
			{
				if (!mIsUserInput)
				{
					SetRawValuePrivate(value, aUnitType);
				}
			}
		}

		public double SI
		{
			get
			{
				return this.get_RawValue(mdlSulcolGlobals.UnitType.SI);
			}
			set
			{
				this.set_RawValue(mdlSulcolGlobals.UnitType.SI, value);
			}
		}

		public double US
		{
			get
			{
				return this.get_RawValue(mdlSulcolGlobals.UnitType.US);
			}
			set
			{
				this.set_RawValue(mdlSulcolGlobals.UnitType.US, value);
			}
		}

		public string MinMaxToolTipInformation => MinMaxToolTipInformationTemplate.Replace("[%unit%]", this.Label);

		private string MinMaxToolTipInformationTemplate
		{
			get
			{
				string text = Conversions.ToString(Operators.ConcatenateObject("Min: ", Interaction.IIf((mConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE) | (mConstraintValueMin == Limit.BIGGEST_DOUBLE_VALUE), "N/A", Strings.Format(ConstraintValueMin, FormatString))));
				if (mConstraintValueMin < mWarnConstraintValueMin)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " (", Interaction.IIf(mWarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMin, FormatString))), ") "));
				}
				text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(text + "[%unit%]", " "), "Max: "), Interaction.IIf((mConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE) | (mConstraintValueMax == Limit.SMALLEST_DOUBLE_VALUE), "N/A", Strings.Format(ConstraintValueMax, FormatString))));
				if (mConstraintValueMax > mWarnConstraintValueMax)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " (", Interaction.IIf(mWarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMax, FormatString))), ") "));
				}
				return text + "[%unit%]";
			}
		}

		public string WarnMinMaxToolTipInformation => WarnMinMaxToolTipInformationTemplate.Replace("[%unit%]", this.Label);

		private string WarnMinMaxToolTipInformationTemplate => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Min: ", Interaction.IIf(mWarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMin, FormatString))), " "), "[%unit%]"), " "), "Max: "), Interaction.IIf(mWarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMax, FormatString))), " "), "[%unit%]"));

		public double ConstraintValueMax
		{
			get
			{
				if (mConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return ConvertUSValueToUnitType(mConstraintValueMax, mUnitTypeModel.unitType);
			}
		}

		public double ConstraintValueMaxUs
		{
			get
			{
				return mConstraintValueMax;
			}
			set
			{
				if (mConstraintValueMax != value)
				{
					mConstraintValueMax = value;
					RaiseChanged(mRawValue);
				}
			}
		}

		public double ConstraintValueMin
		{
			get
			{
				if (mConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				double num = ConvertUSValueToUnitType(mConstraintValueMin, mUnitTypeModel.unitType);
				return double.Parse(Strings.Format(num, FormatString));
			}
		}

		public double ConstraintValueMinUs
		{
			get
			{
				return mConstraintValueMin;
			}
			set
			{
				if (mConstraintValueMin != value)
				{
					mConstraintValueMin = value;
					RaiseChanged(mRawValue);
				}
			}
		}

		public double WarnConstraintValueMax
		{
			get
			{
				if (mWarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return ConvertUSValueToUnitType(mWarnConstraintValueMax, mUnitTypeModel.unitType);
			}
		}

		public double WarnConstraintValueMaxUs
		{
			get
			{
				return mWarnConstraintValueMax;
			}
			set
			{
				if (mWarnConstraintValueMax != value)
				{
					mWarnConstraintValueMax = value;
					RaiseChanged(mRawValue);
				}
			}
		}

		public double WarnConstraintValueMin
		{
			get
			{
				if (mWarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				double num = ConvertUSValueToUnitType(mWarnConstraintValueMin, mUnitTypeModel.unitType);
				return double.Parse(Strings.Format(num, FormatString));
			}
		}

		public double WarnConstraintValueMinUs
		{
			get
			{
				return mWarnConstraintValueMin;
			}
			set
			{
				if (mWarnConstraintValueMin != value)
				{
					mWarnConstraintValueMin = value;
					RaiseChanged(mRawValue);
				}
			}
		}

		public string Max_Warning_Message
		{
			get
			{
				return mMax_Warning_Message;
			}
			set
			{
				mMax_Warning_Message = value;
			}
		}

		public string Max_Warning_Response
		{
			get
			{
				return mMax_Warning_Response[aIndex];
			}
			set
			{
				mMax_Warning_Response[aIndex] = value;
			}
		}

		public string Min_Warning_Message
		{
			get
			{
				return mMin_Warning_Message;
			}
			set
			{
				mMin_Warning_Message = value;
			}
		}

		public string Min_Warning_Response
		{
			get
			{
				return mMin_Warning_Response[aIndex];
			}
			set
			{
				mMin_Warning_Response[aIndex] = value;
			}
		}

		public bool ErrorMaxFlag => !(this.get_RawValue(mdlSulcolGlobals.UnitType.US) <= mConstraintValueMax);

		public bool ErrorMinFlag => !(mConstraintValueMin <= this.get_RawValue(mdlSulcolGlobals.UnitType.US));

		public string FormatString => this.get_FormatStringByUnitType(mUnitTypeModel.unitType);

		public string FormatStringByUnitType => aUnitType switch
		{
			mdlSulcolGlobals.UnitType.US => mFormatStringUS, 
			mdlSulcolGlobals.UnitType.SI => mFormatStringSI, 
			_ => string.Empty, 
		};

		public event ChangingEventHandler Changing
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangingEvent = (ChangingEventHandler)Delegate.Combine(ChangingEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangingEvent = (ChangingEventHandler)Delegate.Remove(ChangingEvent, value);
			}
		}

		public event IUnifiedValue.ChangedEventHandler Changed
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangedEvent = (IUnifiedValue.ChangedEventHandler)Delegate.Combine(ChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangedEvent = (IUnifiedValue.ChangedEventHandler)Delegate.Remove(ChangedEvent, value);
			}
		}

		public event IUnifiedValue.IsUserInputChangedEventHandler IsUserInputChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				IsUserInputChangedEvent = (IUnifiedValue.IsUserInputChangedEventHandler)Delegate.Combine(IsUserInputChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				IsUserInputChangedEvent = (IUnifiedValue.IsUserInputChangedEventHandler)Delegate.Remove(IsUserInputChangedEvent, value);
			}
		}

		public event IUnifiedValue.ErrorstateChangedEventHandler ErrorstateChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ErrorstateChangedEvent = (IUnifiedValue.ErrorstateChangedEventHandler)Delegate.Combine(ErrorstateChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ErrorstateChangedEvent = (IUnifiedValue.ErrorstateChangedEventHandler)Delegate.Remove(ErrorstateChangedEvent, value);
			}
		}

		public CValue()
		{
			mMax_Warning_Response = new string[5];
			mMax_Condition_String = new string[5];
			mMin_Warning_Response = new string[5];
			mMin_Condition_String = new string[5];
			disposedValue = false;
			ClassInitialize();
		}

		private void ClassInitialize()
		{
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mErrorState = new CErrorState();
			mErrorState.Changed += mErrorState_Changed;
			mConstraintValueMax = 0.0;
			mMax_Warning_Message = string.Empty;
			mMax_Warning_Response[1] = string.Empty;
			mMax_Warning_Response[2] = string.Empty;
			mMax_Warning_Response[3] = string.Empty;
			mMax_Warning_Response[4] = string.Empty;
			mErrorMaxFlag = false;
			mConstraintValueMin = 0.0;
			mMin_Warning_Message = string.Empty;
			mMin_Warning_Response[1] = string.Empty;
			mMin_Warning_Response[2] = string.Empty;
			mMin_Warning_Response[3] = string.Empty;
			mMin_Warning_Response[4] = string.Empty;
			mErrorMinFlag = false;
		}

		public void RaiseChanged(double aOldValue)
		{
			ChangedEvent?.Invoke(this, new ValueChangedEventArgs<double>(aOldValue));
		}

		void IUnifiedValue.RaiseChanged(double aOldValue)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RaiseChanged
			this.RaiseChanged(aOldValue);
		}

		public void SetRawValue(double aValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US)
		{
			SetRawValuePrivate(aValue, aUnitType);
		}

		void IUnifiedValue.SetRawValue(double aValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetRawValue
			this.SetRawValue(aValue, aUnitType);
		}

		public void SetUnifiedValue(double aValue)
		{
			SetRawValue(aValue, mUnitTypeModel.unitType);
		}

		void IUnifiedValue.SetUnifiedValue(double aValue)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetUnifiedValue
			this.SetUnifiedValue(aValue);
		}

		public override string ToString()
		{
			return ValueAsString;
		}

		private double ConvertUSValueToUnitType(double aUSValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US)
		{
			switch (aUnitType)
			{
			case mdlSulcolGlobals.UnitType.US:
				return aUSValue;
			case mdlSulcolGlobals.UnitType.SI:
			{
				double num;
				if (aUSValue == Limit.BIGGEST_DOUBLE_VALUE)
				{
					num = Limit.BIGGEST_DOUBLE_VALUE;
				}
				else if (aUSValue == Limit.SMALLEST_DOUBLE_VALUE)
				{
					num = Limit.SMALLEST_DOUBLE_VALUE;
				}
				else
				{
					num = (aUSValue + mConversionOffsetToSI) * mConversionFactorToSI;
					if (!mdlSupport.IsReallyNumeric(Conversions.ToString(num)))
					{
						num = ((checked(Math.Sign(aUSValue + mConversionOffsetToSI) * Math.Sign(mConversionFactorToSI)) <= 0) ? Limit.SMALLEST_DOUBLE_VALUE : Limit.BIGGEST_DOUBLE_VALUE);
					}
				}
				return num;
			}
			default:
			{
				double result = default(double);
				return result;
			}
			}
		}

		private void SetRawValuePrivate(double aRawValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US)
		{
			double aNewValue = default(double);
			switch (aUnitType)
			{
			case mdlSulcolGlobals.UnitType.US:
				aNewValue = aRawValue;
				break;
			case mdlSulcolGlobals.UnitType.SI:
				aNewValue = ((mConversionFactorToSI == 0.0) ? 0.0 : (aRawValue / mConversionFactorToSI - mConversionOffsetToSI));
				break;
			}
			if (aNewValue != mRawValue)
			{
				ChangingEvent?.Invoke(this, mRawValue, ref aNewValue);
				double aOldValue = mRawValue;
				mRawValue = aNewValue;
				mErrorState.State = ErrorState.esNone;
				RaiseChanged(aOldValue);
			}
		}

		public bool InRange(double aValueToCheck)
		{
			return (ConvertUSValueToUnitType(mConstraintValueMin, mUnitTypeModel.unitType) <= aValueToCheck) & (aValueToCheck <= ConvertUSValueToUnitType(mConstraintValueMax, mUnitTypeModel.unitType));
		}

		bool IUnifiedValue.InRange(double aValueToCheck)
		{
			//ILSpy generated this explicit interface implementation from .override directive in InRange
			return this.InRange(aValueToCheck);
		}

		public void Init(double oRawValue = 0.0, double oConstraintValueMin = 0.0, double oConstraintValueMax = 100.0, double oConversionFactorSI = 1.0, string oLabelUS = "", string oLabelSI = "", string oFormatStringUS = "", string oFormatStringSI = "", string oToolTipUS = "", string oToolTipSI = "", bool oShowExponential = false)
		{
			mRawValue = oRawValue;
			mConversionFactorToSI = oConversionFactorSI;
			mConstraintValueMin = oConstraintValueMin;
			mConstraintValueMax = oConstraintValueMax;
			mWarnConstraintValueMin = oConstraintValueMin;
			mWarnConstraintValueMax = oConstraintValueMax;
			mLabelUS = oLabelUS;
			mLabelSI = oLabelSI;
			mFormatStringUS = oFormatStringUS;
			mFormatStringSI = oFormatStringSI;
			mToolTipInfoUS = oToolTipUS;
			mToolTipInfoSI = oToolTipSI;
			mShowExponential = oShowExponential;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mRawValue = Conversions.ToDouble(cXmlSerializer.ReadField("RawValue"));
			mIsUserInput = Conversions.ToBoolean(cXmlSerializer.ReadField("IsUserInput"));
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
			cXmlSerializer.WriteField("RawValue", mRawValue);
			cXmlSerializer.WriteField("ConversionFactorToSI", mConversionFactorToSI);
			cXmlSerializer.WriteField("ConversionOffsetToSI", mConversionOffsetToSI);
			cXmlSerializer.WriteField("LabelUS", mLabelUS);
			cXmlSerializer.WriteField("LabelSI", mLabelSI);
			cXmlSerializer.WriteField("IsUserInput", mIsUserInput);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void mErrorState_Changed()
		{
			ErrorstateChangedEvent?.Invoke(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				mUnitTypeModel = null;
				mErrorState.Changed -= mErrorState_Changed;
				mErrorState = null;
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}
	}
}
