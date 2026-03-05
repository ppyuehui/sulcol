using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	public class UnitAdapter : IUnifiedValue
	{
		private CUnitTypeModel mUnitTypeModel;

		[AccessedThroughProperty("mAdaptedValue")]
		private IUnifiedValue _mAdaptedValue;

		private string mUnitSi;

		private string mUnitUs;

		private double mFactorSi;

		private double mFactorUs;

		private string mFormatSi;

		private string mFormatUs;

		private IUnifiedValue.ChangedEventHandler ChangedEvent;

		private IUnifiedValue.IsUserInputChangedEventHandler IsUserInputChangedEvent;

		private IUnifiedValue.ErrorstateChangedEventHandler ErrorstateChangedEvent;

		private virtual IUnifiedValue mAdaptedValue
		{
			get
			{
				return _mAdaptedValue;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ErrorstateChangedEventHandler obj = mAdaptedValue_ErrorstateChanged;
				IUnifiedValue.IsUserInputChangedEventHandler obj2 = mAdaptedValue_IsUserinputChanged;
				IUnifiedValue.ChangedEventHandler obj3 = mAdaptedValue_Changed;
				if (_mAdaptedValue != null)
				{
					_mAdaptedValue.ErrorstateChanged -= obj;
					_mAdaptedValue.IsUserInputChanged -= obj2;
					_mAdaptedValue.Changed -= obj3;
				}
				_mAdaptedValue = value;
				if (_mAdaptedValue != null)
				{
					_mAdaptedValue.ErrorstateChanged += obj;
					_mAdaptedValue.IsUserInputChanged += obj2;
					_mAdaptedValue.Changed += obj3;
				}
			}
		}

		public IUnifiedValue WrappedValue => mAdaptedValue;

		protected double ConversionFactor
		{
			get
			{
				if (mUnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					return mFactorUs;
				}
				return mFactorSi;
			}
		}

		public double ConstraintValueMax
		{
			get
			{
				if (mAdaptedValue.ConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return double.Parse(Strings.Format(mAdaptedValue.ConstraintValueMax * ConversionFactor, FormatString));
			}
		}

		public double ConstraintValueMaxUs
		{
			get
			{
				if (mAdaptedValue.ConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return mAdaptedValue.ConstraintValueMaxUs * mFactorUs;
			}
			set
			{
				if (value == Limit.BIGGEST_DOUBLE_VALUE)
				{
					mAdaptedValue.ConstraintValueMaxUs = value;
				}
				else
				{
					mAdaptedValue.ConstraintValueMaxUs = value / mFactorUs;
				}
			}
		}

		public double ConstraintValueMin
		{
			get
			{
				if (mAdaptedValue.ConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				return double.Parse(Strings.Format(mAdaptedValue.ConstraintValueMin * ConversionFactor, FormatString));
			}
		}

		public double ConstraintValueMinUs
		{
			get
			{
				if (mAdaptedValue.ConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				return mAdaptedValue.ConstraintValueMinUs * mFactorUs;
			}
			set
			{
				if (value == Limit.SMALLEST_DOUBLE_VALUE)
				{
					mAdaptedValue.ConstraintValueMinUs = value;
				}
				else
				{
					mAdaptedValue.ConstraintValueMinUs = value / mFactorUs;
				}
			}
		}

		public string ErrorMessage
		{
			get
			{
				return mAdaptedValue.ErrorMessage;
			}
			set
			{
				mAdaptedValue.ErrorMessage = value;
			}
		}

		public string FormatString => this.get_FormatStringByUnitType(mUnitTypeModel.unitType);

		public string FormatStringByUnitType => aUnitType switch
		{
			mdlSulcolGlobals.UnitType.US => mFormatUs, 
			mdlSulcolGlobals.UnitType.SI => mFormatSi, 
			_ => string.Empty, 
		};

		public bool IsExceeded => mAdaptedValue.IsExceeded;

		public bool IsUserInput
		{
			get
			{
				return mAdaptedValue.IsUserInput;
			}
			set
			{
				mAdaptedValue.IsUserInput = value;
			}
		}

		public string Label => this.get_Label(mUnitTypeModel.unitType);

		public string Label
		{
			get
			{
				if (aUnittype == mdlSulcolGlobals.UnitType.US)
				{
					return mUnitUs;
				}
				return mUnitSi;
			}
		}

		public string MinMaxToolTipInformation
		{
			get
			{
				string text = Conversions.ToString(Operators.ConcatenateObject("Min: ", Interaction.IIf((ConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE) | (ConstraintValueMin == Limit.BIGGEST_DOUBLE_VALUE), "N/A", Strings.Format(ConstraintValueMin, FormatString))));
				if (ConstraintValueMin < WarnConstraintValueMin)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " (", Interaction.IIf(WarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMin, FormatString))), ") "));
				}
				text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(text + this.Label, " "), "Max: "), Interaction.IIf((ConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE) | (ConstraintValueMax == Limit.SMALLEST_DOUBLE_VALUE), "N/A", Strings.Format(ConstraintValueMax, FormatString))));
				if (ConstraintValueMax > WarnConstraintValueMax)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " (", Interaction.IIf(WarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMax, FormatString))), ") "));
				}
				return text + this.Label;
			}
		}

		public double RawValue
		{
			get
			{
				double num = default(double);
				return aUnitType switch
				{
					mdlSulcolGlobals.UnitType.US => mAdaptedValue.get_RawValue(mdlSulcolGlobals.UnitType.US) * mFactorUs, 
					mdlSulcolGlobals.UnitType.SI => mAdaptedValue.get_RawValue(mdlSulcolGlobals.UnitType.SI) * mFactorSi, 
					_ => num, 
				};
			}
			set
			{
				switch (aUnitType)
				{
				case mdlSulcolGlobals.UnitType.US:
					mAdaptedValue.set_RawValue(mdlSulcolGlobals.UnitType.US, value / mFactorUs);
					break;
				case mdlSulcolGlobals.UnitType.SI:
					mAdaptedValue.set_RawValue(mdlSulcolGlobals.UnitType.SI, value / mFactorSi);
					break;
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

		public ErrorState State
		{
			get
			{
				return mAdaptedValue.State;
			}
			set
			{
				mAdaptedValue.State = value;
			}
		}

		public string ToolTipInformation
		{
			get
			{
				return mAdaptedValue.ToolTipInformation;
			}
			set
			{
				mAdaptedValue.ToolTipInformation = value;
			}
		}

		public double UnifiedValue
		{
			get
			{
				double num = default(double);
				return mUnitTypeModel.unitType switch
				{
					mdlSulcolGlobals.UnitType.US => mAdaptedValue.get_UnifiedValue(aForceThrough: false) * mFactorUs, 
					mdlSulcolGlobals.UnitType.SI => mAdaptedValue.get_UnifiedValue(aForceThrough: false) * mFactorSi, 
					_ => num, 
				};
			}
			set
			{
				switch (mUnitTypeModel.unitType)
				{
				case mdlSulcolGlobals.UnitType.US:
					mAdaptedValue.set_UnifiedValue(aForceThrough, value / mFactorUs);
					break;
				case mdlSulcolGlobals.UnitType.SI:
					mAdaptedValue.set_UnifiedValue(aForceThrough, value / mFactorSi);
					break;
				}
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

		public string ValueAsString
		{
			get
			{
				if (IsExceeded || mAdaptedValue.ValueIsNA)
				{
					return mAdaptedValue.ValueAsString;
				}
				return mUnitTypeModel.unitType switch
				{
					mdlSulcolGlobals.UnitType.US => Strings.Format(this.get_UnifiedValue(aForceThrough: false), mFormatUs), 
					mdlSulcolGlobals.UnitType.SI => Strings.Format(this.get_UnifiedValue(aForceThrough: false), mFormatSi), 
					_ => "UNKNOWN UNITTYPE", 
				};
			}
		}

		public bool ValueIsNA
		{
			get
			{
				return mAdaptedValue.ValueIsNA;
			}
			set
			{
				mAdaptedValue.ValueIsNA = value;
			}
		}

		public double WarnConstraintValueMax
		{
			get
			{
				if (mAdaptedValue.WarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return double.Parse(Strings.Format(mAdaptedValue.WarnConstraintValueMax * ConversionFactor, FormatString));
			}
		}

		public double WarnConstraintValueMaxUs
		{
			get
			{
				if (mAdaptedValue.WarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE)
				{
					return Limit.BIGGEST_DOUBLE_VALUE;
				}
				return mAdaptedValue.WarnConstraintValueMaxUs * mFactorUs;
			}
			set
			{
				if (value == Limit.BIGGEST_DOUBLE_VALUE)
				{
					mAdaptedValue.WarnConstraintValueMaxUs = value;
				}
				else
				{
					mAdaptedValue.WarnConstraintValueMaxUs = value / mFactorUs;
				}
			}
		}

		public double WarnConstraintValueMin
		{
			get
			{
				if (mAdaptedValue.WarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				return double.Parse(Strings.Format(mAdaptedValue.WarnConstraintValueMin * ConversionFactor, FormatString));
			}
		}

		public double WarnConstraintValueMinUs
		{
			get
			{
				if (mAdaptedValue.WarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE)
				{
					return Limit.SMALLEST_DOUBLE_VALUE;
				}
				return mAdaptedValue.WarnConstraintValueMinUs * mFactorUs;
			}
			set
			{
				if (value == Limit.SMALLEST_DOUBLE_VALUE)
				{
					mAdaptedValue.WarnConstraintValueMinUs = value;
				}
				else
				{
					mAdaptedValue.WarnConstraintValueMinUs = value / mFactorUs;
				}
			}
		}

		public string WarningMessage
		{
			get
			{
				return mAdaptedValue.WarningMessage;
			}
			set
			{
				mAdaptedValue.WarningMessage = value;
			}
		}

		public string WarnMinMaxToolTipInformation => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Min: ", Interaction.IIf(WarnConstraintValueMin == Limit.SMALLEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMin, FormatString))), " "), this.Label), " "), "Max: "), Interaction.IIf(WarnConstraintValueMax == Limit.BIGGEST_DOUBLE_VALUE, "N/A", Strings.Format(WarnConstraintValueMax, FormatString))), " "), this.Label));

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

		private void mAdaptedValue_Changed(object aSender, ValueChangedEventArgs<double> aArgs)
		{
			ChangedEvent?.Invoke(this, aArgs);
		}

		private void mAdaptedValue_IsUserinputChanged(object aSender, EventArgs aArgs)
		{
			ChangedEvent?.Invoke(this, (ValueChangedEventArgs<double>)aArgs);
		}

		private void mAdaptedValue_ErrorstateChanged(object aSender)
		{
			ErrorstateChangedEvent?.Invoke(this);
		}

		public UnitAdapter(IUnifiedValue aAdaptedValue)
		{
			mAdaptedValue = aAdaptedValue;
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
		}

		public UnitAdapter(IUnifiedValue aAdaptedValue, string aUnitSi, double aFactorSi, string aFormatSi, string aUnitUS, double aFactorUs, string aFormatUs)
			: this(aAdaptedValue)
		{
			SetAdaptionValues(aUnitSi, aFactorSi, aFormatSi, aUnitUS, aFactorUs, aFormatUs);
		}

		public void SetAdaptionValues(string aUnitSi, double aFactorSi, string aFormatSi, string aUnitUS, double aFactorUs, string aFormatUs)
		{
			mUnitSi = aUnitSi;
			mUnitUs = aUnitUS;
			mFormatSi = aFormatSi;
			mFormatUs = aFormatUs;
			mFactorSi = aFactorSi;
			mFactorUs = aFactorUs;
			RaiseChanged(this.get_RawValue(mdlSulcolGlobals.UnitType.US));
		}

		public bool InRange(double aValueToCheck)
		{
			return mAdaptedValue.InRange(aValueToCheck / ConversionFactor);
		}

		bool IUnifiedValue.InRange(double aValueToCheck)
		{
			//ILSpy generated this explicit interface implementation from .override directive in InRange
			return this.InRange(aValueToCheck);
		}

		public void RaiseChanged(double aOldValue)
		{
			mAdaptedValue.RaiseChanged(aOldValue);
		}

		void IUnifiedValue.RaiseChanged(double aOldValue)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RaiseChanged
			this.RaiseChanged(aOldValue);
		}

		public void SetRawValue(double aValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US)
		{
			switch (aUnitType)
			{
			case mdlSulcolGlobals.UnitType.US:
				mAdaptedValue.SetRawValue(aValue / mFactorUs);
				break;
			case mdlSulcolGlobals.UnitType.SI:
				mAdaptedValue.SetRawValue(aValue / mFactorSi, mdlSulcolGlobals.UnitType.SI);
				break;
			}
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
	}
}
