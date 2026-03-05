using System;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	public interface IUnifiedValue
	{
		public delegate void ChangedEventHandler(object aSender, ValueChangedEventArgs<double> aEventArgs);

		public delegate void IsUserInputChangedEventHandler(object aSender, EventArgs aEventArgs);

		public delegate void ErrorstateChangedEventHandler(object aSender);

		bool IsUserInput { get; set; }

		ErrorState State { get; set; }

		string ErrorMessage { get; set; }

		string WarningMessage { get; set; }

		bool IsExceeded { get; }

		bool ValueIsNA { get; set; }

		double UnifiedValue { get; set; }

		string ValueAsString { get; }

		string Label { get; }

		string Label { get; }

		string ToolTipInformation { get; set; }

		double SI { get; set; }

		double US { get; set; }

		string MinMaxToolTipInformation { get; }

		string WarnMinMaxToolTipInformation { get; }

		double ConstraintValueMax { get; }

		double ConstraintValueMaxUs { get; set; }

		double ConstraintValueMin { get; }

		double ConstraintValueMinUs { get; set; }

		double WarnConstraintValueMax { get; }

		double WarnConstraintValueMaxUs { get; set; }

		double WarnConstraintValueMin { get; }

		double WarnConstraintValueMinUs { get; set; }

		string FormatString { get; }

		string FormatStringByUnitType { get; }

		double RawValue { get; set; }

		event ChangedEventHandler Changed;

		event IsUserInputChangedEventHandler IsUserInputChanged;

		event ErrorstateChangedEventHandler ErrorstateChanged;

		void RaiseChanged(double aOldValue);

		void SetRawValue(double aValue, mdlSulcolGlobals.UnitType aUnitType = mdlSulcolGlobals.UnitType.US);

		bool InRange(double aValueToCheck);

		void SetUnifiedValue(double aValue);
	}
}
