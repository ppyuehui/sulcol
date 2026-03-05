using System;
using System.Collections.Generic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	internal class CalmingSection : ISerializable, IDisposable
	{
		private readonly CTrayGeometry mParentGeometry;

		private CValue mTargetCsa;

		private CIntegerValue mNumberOfCalmingSections;

		private CIntegerValue mNumberOfSlots;

		private CStringValue mSlotType;

		private CValue mSlotHeight;

		private CValue mWeirHeight;

		private CValue mCSHeight;

		private CValue mTopWidth;

		private CValue mTopLength;

		private CValue mBottomWidth;

		private CValue mBottomLength;

		private CValue mWeirLength;

		private CValue mSpoutArea;

		private CValue mActualCsaPercent;

		private CValue mBottomToTopAreaRatio;

		private List<string> mErrors;

		private List<string> mWarnings;

		private List<string> mDiagnostics;

		private List<string> mNotes;

		private List<int> mBoxCounts;

		private bool mPreviousBoxcountValid;

		private bool disposedValue;

		internal CValue TargetCsa => mTargetCsa;

		internal CIntegerValue NumberOfCalmingSections => mNumberOfCalmingSections;

		internal CIntegerValue NumberOfSlots => mNumberOfSlots;

		internal CStringValue SlotType => mSlotType;

		internal CValue SlotHeight => mSlotHeight;

		internal CValue WeirHeight => mWeirHeight;

		internal CValue WeirLength => mWeirLength;

		internal CValue CSHeight => mCSHeight;

		internal CValue TopWidth => mTopWidth;

		internal CValue TopLength => mTopLength;

		internal CValue BottomWidth => mBottomWidth;

		internal CValue BottomLength => mBottomLength;

		internal CValue SpoutArea => mSpoutArea;

		public CValue ActualCsaPercent => mActualCsaPercent;

		public CValue BottomToTopAreaRatio => mBottomToTopAreaRatio;

		public List<string> Errors
		{
			get
			{
				return mErrors;
			}
			set
			{
				mErrors = value;
			}
		}

		public List<string> Warnings
		{
			get
			{
				return mWarnings;
			}
			set
			{
				mWarnings = value;
			}
		}

		public List<string> Diagnostics
		{
			get
			{
				return mDiagnostics;
			}
			set
			{
				mDiagnostics = value;
			}
		}

		public List<string> Notes
		{
			get
			{
				return mNotes;
			}
			set
			{
				mNotes = value;
			}
		}

		protected bool OnlyForDataHandlig => mParentGeometry == null;

		public List<int> BoxCounts
		{
			get
			{
				return mBoxCounts;
			}
			set
			{
				mBoxCounts = value;
			}
		}

		public bool PreviousBoxcountValid
		{
			get
			{
				return mPreviousBoxcountValid;
			}
			set
			{
				mPreviousBoxcountValid = value;
			}
		}

		public CalmingSection(CTrayGeometry aGeometry)
		{
			disposedValue = false;
			mParentGeometry = aGeometry;
			mTargetCsa = ValueFactory.CreatePercentValue(10.0, 0.0, 100.0, "fixed", "fixed", "Target CS area__", "Target CS area__");
			mNumberOfCalmingSections = new CIntegerValue();
			mNumberOfSlots = new CIntegerValue();
			mSlotType = new CStringValue();
			mSlotHeight = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Slot height__", "Slot height__");
			mWeirHeight = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Weir height__", "Weir height__");
			mWeirLength = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Weir lenght__", "Weir lenght__");
			mCSHeight = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "CS height__", "CS height__");
			mTopWidth = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Top width__", "Top width__");
			mTopLength = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Top length__", "Top length__");
			mBottomWidth = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Bottom width__", "Bottom width__");
			mBottomLength = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Bottom length__", "Bottom length__");
			mSpoutArea = ValueFactory.CreateAreaValue(0.0, 0.0, 100.0, "#0.0000", "#0.0000", "Spout area__", "Spout area__");
			mActualCsaPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 100.0, "fixed", "fixed", "Actual CSA__", "Actual CSA__");
			mBottomToTopAreaRatio = ValueFactory.CreatePercentValue(0.0, 50.0, 100.0, "fixed", "fixed", "Ratio bottom to top area__", "Ratio bottom to top area__");
			SetDefaultValues();
		}

		private void SetDefaultValues()
		{
			mTargetCsa.set_RawValue(mdlSulcolGlobals.UnitType.US, 10.0);
			mNumberOfCalmingSections.set_RawValue(aForceThrough: false, (short)20);
			mNumberOfSlots.set_RawValue(aForceThrough: false, (short)9);
			mSlotType.RawValue = "Side Slots";
			mSlotHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, 1.0);
			mWeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, 1.5);
			mCSHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, 3.0);
			mTopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, 3.5);
			mBottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, 2.5);
			mSpoutArea.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.5);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					ClassExtensions.DisposeIfNotNothing(mTargetCsa);
					ClassExtensions.DisposeIfNotNothing(mNumberOfCalmingSections);
					ClassExtensions.DisposeIfNotNothing(mNumberOfSlots);
					ClassExtensions.DisposeIfNotNothing(mSlotType);
					ClassExtensions.DisposeIfNotNothing(mSlotHeight);
					ClassExtensions.DisposeIfNotNothing(mWeirHeight);
					ClassExtensions.DisposeIfNotNothing(mWeirLength);
					ClassExtensions.DisposeIfNotNothing(mCSHeight);
					ClassExtensions.DisposeIfNotNothing(mTopWidth);
					ClassExtensions.DisposeIfNotNothing(mTopLength);
					ClassExtensions.DisposeIfNotNothing(mBottomWidth);
					ClassExtensions.DisposeIfNotNothing(mBottomLength);
					ClassExtensions.DisposeIfNotNothing(mSpoutArea);
					ClassExtensions.DisposeIfNotNothing(mActualCsaPercent);
					ClassExtensions.DisposeIfNotNothing(mBottomToTopAreaRatio);
				}
				mTargetCsa = null;
				mNumberOfCalmingSections = null;
				mNumberOfSlots = null;
				mSlotType = null;
				mSlotHeight = null;
				mWeirHeight = null;
				mWeirLength = null;
				mCSHeight = null;
				mTopWidth = null;
				mTopLength = null;
				mBottomWidth = null;
				mBottomLength = null;
				mSpoutArea = null;
				mActualCsaPercent = null;
				mBottomToTopAreaRatio = null;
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

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("ShellCsTargetCsArea", mTargetCsa);
			cXmlSerializer.WriteSerializable("ShellCsNumberOfCs", mNumberOfCalmingSections);
			cXmlSerializer.WriteSerializable("ShellCsNumberOfSlots", mNumberOfSlots);
			cXmlSerializer.WriteSerializable("ShellCsSlotType", mSlotType);
			cXmlSerializer.WriteSerializable("ShellCsSlotHeight", mSlotHeight);
			cXmlSerializer.WriteSerializable("ShellCsWeirHeight", mWeirHeight);
			cXmlSerializer.WriteSerializable("ShellCsCsHeight", mCSHeight);
			cXmlSerializer.WriteSerializable("ShellCsTopWidth", mTopWidth);
			cXmlSerializer.WriteSerializable("ShellCsTopLength", mTopLength);
			cXmlSerializer.WriteSerializable("ShellCsBottomWidth", mBottomWidth);
			cXmlSerializer.WriteSerializable("ShellCsBottomLength", mBottomLength);
			cXmlSerializer.WriteSerializable("ShellCsWeirLength", mWeirLength);
			cXmlSerializer.WriteSerializable("ShellCsSpoutArea", mWeirHeight);
			cXmlSerializer.WriteSerializable("ShellCsActualCsaPercent", mActualCsaPercent);
			cXmlSerializer.WriteSerializable("ShellCsBottomToTopAreaRatio", mBottomToTopAreaRatio);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("ShellCsTargetCsArea", mTargetCsa);
			cXmlSerializer.ReadSerializable("ShellCsNumberOfCs", mNumberOfCalmingSections);
			cXmlSerializer.ReadSerializable("ShellCsNumberOfSlots", mNumberOfSlots);
			cXmlSerializer.ReadSerializable("ShellCsSlotType", mSlotType);
			cXmlSerializer.ReadSerializable("ShellCsSlotHeight", mSlotHeight);
			cXmlSerializer.ReadSerializable("ShellCsWeirHeight", mWeirHeight);
			cXmlSerializer.ReadSerializable("ShellCsCsHeight", mCSHeight);
			cXmlSerializer.ReadSerializable("ShellCsTopWidth", mTopWidth);
			cXmlSerializer.ReadSerializable("ShellCsTopLength", mTopLength);
			cXmlSerializer.ReadSerializable("ShellCsBottomWidth", mBottomWidth);
			cXmlSerializer.ReadSerializable("ShellCsBottomLength", mBottomLength);
			cXmlSerializer.ReadSerializable("ShellCsWeirLength", mWeirLength);
			cXmlSerializer.ReadSerializable("ShellCsSpoutArea", mWeirHeight);
			cXmlSerializer.ReadSerializable("ShellCsActualCsaPercent", mActualCsaPercent);
			cXmlSerializer.ReadSerializable("ShellCsBottomToTopAreaRatio", mBottomToTopAreaRatio);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public bool CalculateInitialDesign(bool aKeepDiameter)
		{
			bool flag = false;
			if (OnlyForDataHandlig)
			{
				return true;
			}
			CSection sectionByGeometry = mdlSulcolGlobals.gProject.SectionController.GetSectionByGeometry(mParentGeometry);
			using ShellCalculator shellCalculator = new ShellCalculator(sectionByGeometry.BlueTrayCase);
			shellCalculator.InitializeShellTechDllAndXml();
			return shellCalculator.CalculateTrayCaseInitialDesign(sectionByGeometry, sectionByGeometry.BlueTrayCase, aKeepDiameter);
		}

		public void GetDataFromTemplateCalmingSection(CalmingSection aSource)
		{
			CalmingSection calmingSection = aSource;
			ActualCsaPercent.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.ActualCsaPercent.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BottomLength.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.BottomLength.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BottomToTopAreaRatio.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.BottomToTopAreaRatio.get_RawValue(mdlSulcolGlobals.UnitType.US));
			BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.BottomWidth.get_RawValue(mdlSulcolGlobals.UnitType.US));
			if (calmingSection.BoxCounts == null)
			{
				BoxCounts = null;
			}
			else
			{
				BoxCounts = new List<int>(calmingSection.BoxCounts);
			}
			CSHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.CSHeight.get_RawValue(mdlSulcolGlobals.UnitType.US));
			if (calmingSection.Diagnostics == null)
			{
				Diagnostics = null;
			}
			else
			{
				Diagnostics = new List<string>(calmingSection.Diagnostics);
			}
			if (calmingSection.Errors == null)
			{
				Errors = null;
			}
			else
			{
				Errors = new List<string>(calmingSection.Errors);
			}
			if (calmingSection.Notes == null)
			{
				Notes = null;
			}
			else
			{
				Notes = new List<string>(calmingSection.Notes);
			}
			NumberOfCalmingSections.set_RawValue(aForceThrough: false, calmingSection.NumberOfCalmingSections.get_RawValue(aForceThrough: false));
			NumberOfSlots.set_RawValue(aForceThrough: false, calmingSection.NumberOfSlots.get_RawValue(aForceThrough: false));
			PreviousBoxcountValid = calmingSection.PreviousBoxcountValid;
			SlotHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.SlotHeight.get_RawValue(mdlSulcolGlobals.UnitType.US));
			SlotType.RawValue = calmingSection.SlotType.RawValue;
			SpoutArea.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.SpoutArea.get_RawValue(mdlSulcolGlobals.UnitType.US));
			TargetCsa.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.TargetCsa.get_RawValue(mdlSulcolGlobals.UnitType.US));
			TopLength.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.TopLength.get_RawValue(mdlSulcolGlobals.UnitType.US));
			TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US));
			WeirHeight.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.WeirHeight.get_RawValue(mdlSulcolGlobals.UnitType.US));
			WeirLength.set_RawValue(mdlSulcolGlobals.UnitType.US, calmingSection.WeirLength.get_RawValue(mdlSulcolGlobals.UnitType.US));
			if (calmingSection.Warnings == null)
			{
				Warnings = null;
			}
			else
			{
				Warnings = new List<string>(calmingSection.Warnings);
			}
			calmingSection = null;
		}
	}
}
