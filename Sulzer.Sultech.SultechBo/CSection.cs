using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CSection : ISerializable
	{
		public enum eSectionType
		{
			stPacking = 1,
			stTRAY
		}

		public enum eCase
		{
			ecDesign,
			ecMin,
			ecMax
		}

		public enum eAlignment
		{
			eaTop,
			eaBottom
		}

		public delegate void FluidCollectionChangedEventHandler();

		private CFluidData mFluidData;

		private CPackingGeometry mPackingGeometry;

		private CTrayGeometry mTrayGeometry;

		private string mSectionName;

		private int mSectionNumber;

		private CStringValue mSectionRemark;

		private CBoolValue mIsSupply;

		private eSectionType mSectionType;

		private string mSectionId;

		private CPackingResult mCalculatedPackingResult;

		private Collection mTrayCases;

		private CBoolValue mMixed;

		public bool TotalView;

		private CInternalVars mInternalVars;

		private CSectionInternals mSectionInternals;

		private CSketchInfo mSketchInfo;

		private Collection mWarnings;

		private CValue mHeight;

		private CValue mWeight;

		private string mShellTechError;

		private int mShellTechErrorSequenceCount;

		private FluidCollectionChangedEventHandler FluidCollectionChangedEvent;

		private CTrayCase mBlueTrayCase;

		public Collection trayCases
		{
			get
			{
				Collection result = null;
				if (SectionType == eSectionType.stTRAY)
				{
					result = mTrayCases;
				}
				return result;
			}
			set
			{
				mTrayCases = value;
			}
		}

		public CTrayCase TrayCaseByFluidElement
		{
			get
			{
				CTrayCase result = null;
				IEnumerator enumerator = default(IEnumerator);
				if (SectionType == eSectionType.stTRAY)
				{
					try
					{
						enumerator = trayCases.GetEnumerator();
						while (enumerator.MoveNext())
						{
							CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
							if (aLoad.Equals(cTrayCase.fluidElement))
							{
								return cTrayCase;
							}
						}
						return result;
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				return result;
			}
		}

		public CTrayCase TrayCaseMaxUsefulCapacity
		{
			get
			{
				CTrayCase result = null;
				if (SectionType == eSectionType.stTRAY && trayCases.Count != 0)
				{
					double num = 0.0;
					result = (CTrayCase)trayCases[1];
					IEnumerator enumerator = default(IEnumerator);
					try
					{
						enumerator = trayCases.GetEnumerator();
						while (enumerator.MoveNext())
						{
							CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
							if (cTrayCase.ResultElement.UsefulCapacity.US > num)
							{
								result = cTrayCase;
								num = cTrayCase.ResultElement.UsefulCapacity.US;
							}
						}
						return result;
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				return result;
			}
		}

		public CTrayCase SpoutTrayCase
		{
			get
			{
				if (TrayGeometryData == null)
				{
					return null;
				}
				CFluidElement cFluidElement = null;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = fluidData.fluidElements.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CFluidElement cFluidElement2 = (CFluidElement)enumerator.Current;
						if (Operators.CompareString(cFluidElement2.Description.RawValue, TrayGeometryData.SpoutLoadCaseName.RawValue, TextCompare: false) == 0)
						{
							cFluidElement = cFluidElement2;
							break;
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (cFluidElement == null)
				{
					cFluidElement = fluidData.GetFlowMaxLiq();
					TrayGeometryData.SpoutLoadCaseName.RawValue = cFluidElement.Description.RawValue;
				}
				return this.get_TrayCaseByFluidElement(cFluidElement);
			}
		}

		public Collection Warnings => mWarnings;

		public string ShellTechError => mShellTechError;

		public double NumberOfNotSucceedingShellTechCalls => mShellTechErrorSequenceCount;

		public CSketchInfo SketchInfo => mSketchInfo;

		public CSectionInternals SectionInternals => mSectionInternals;

		public CSection NextSection
		{
			get
			{
				if (!IsLast())
				{
					return (CSection)mdlSulcolGlobals.gProject.SectionController.sections[checked(mSectionNumber + 1)];
				}
				return null;
			}
		}

		public CSection PrevSection
		{
			get
			{
				if (mSectionNumber == 0)
				{
				}
				if (!isFirst())
				{
					return (CSection)mdlSulcolGlobals.gProject.SectionController.sections[checked(mSectionNumber - 1)];
				}
				return mdlSulcolGlobals.gProject.SectionController.DummySection;
			}
		}

		public CBoolValue Mixed => mMixed;

		public int SectionNumber
		{
			get
			{
				return mSectionNumber;
			}
			set
			{
				mSectionNumber = value;
			}
		}

		public CPackingResult CalculatedResult
		{
			get
			{
				CPackingResult result = null;
				switch (mSectionType)
				{
				case eSectionType.stPacking:
					if (mCalculatedPackingResult == null)
					{
						mCalculatedPackingResult = new CPackingResult();
						mdlSulcolGlobals.Calculate(this);
					}
					result = mCalculatedPackingResult;
					break;
				case eSectionType.stTRAY:
					result = null;
					break;
				}
				return result;
			}
		}

		public string SectionId => mSectionId;

		public eSectionType SectionType => mSectionType;

		public CBoolValue IsSupply => mIsSupply;

		public CStringValue sectionRemark => mSectionRemark;

		public string sectionName => mSectionName;

		public IGeometry GeometryData
		{
			get
			{
				IGeometry result = null;
				switch (mSectionType)
				{
				case eSectionType.stPacking:
					if (mPackingGeometry == null)
					{
						mPackingGeometry = new CPackingGeometry();
					}
					result = mPackingGeometry;
					break;
				case eSectionType.stTRAY:
					if (mTrayGeometry == null)
					{
						mTrayGeometry = new CTrayGeometry();
					}
					result = mTrayGeometry;
					break;
				}
				return result;
			}
			set
			{
				switch (mSectionType)
				{
				case eSectionType.stPacking:
					mPackingGeometry = (CPackingGeometry)value;
					break;
				case eSectionType.stTRAY:
					mTrayGeometry = (CTrayGeometry)value;
					break;
				}
			}
		}

		public CPackingGeometry PackingGeometryData => mPackingGeometry;

		public CTrayGeometry TrayGeometryData => mTrayGeometry;

		public CFluidData fluidData
		{
			get
			{
				if (mFluidData == null)
				{
					mFluidData = new CFluidData();
				}
				return mFluidData;
			}
			set
			{
				mFluidData = value;
				InitTrayCases();
			}
		}

		public CValue height
		{
			get
			{
				switch (SectionType)
				{
				case eSectionType.stPacking:
					mHeight.US = PackingGeometryData.height.US;
					break;
				case eSectionType.stTRAY:
					mHeight.SI = mdlSulcolGlobals.gProject.Column.TraySpacingController.GetSectionHeight(this) / 1000.0;
					break;
				}
				return mHeight;
			}
		}

		public CValue Weight => mWeight;

		public CTrayCase BlueTrayCase
		{
			get
			{
				if (mBlueTrayCase == null)
				{
					mBlueTrayCase = (CTrayCase)trayCases[1];
				}
				return mBlueTrayCase;
			}
			set
			{
				mBlueTrayCase = value;
			}
		}

		public event FluidCollectionChangedEventHandler FluidCollectionChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				FluidCollectionChangedEvent = (FluidCollectionChangedEventHandler)Delegate.Combine(FluidCollectionChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				FluidCollectionChangedEvent = (FluidCollectionChangedEventHandler)Delegate.Remove(FluidCollectionChangedEvent, value);
			}
		}

		public double GetMaxPressureDrop()
		{
			double num = 0.0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTrayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					num = mdlSupport.Max(num, cTrayCase.ResultElement.PressureDrop.SI);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return num;
		}

		public double GetAveragePressureDrop()
		{
			IEnumerator enumerator = default(IEnumerator);
			double num = default(double);
			short num2 = default(short);
			try
			{
				enumerator = mTrayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					if (cTrayCase.fluidElement.RelevantForPressureDrop.RawValue)
					{
						num += cTrayCase.ResultElement.PressureDrop.SI;
						num2 = checked((short)(num2 + 1));
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (num2 == 0)
			{
				return 0.0;
			}
			return num / (double)num2;
		}

		public CTrayCase AddTrayCase(CFluidElement aFluidElement, short aFMGas = 100, short aFMLiquid = 100, string aInsertBeforeKey = null)
		{
			CTrayCase cTrayCase = new CTrayCase();
			cTrayCase.Init(aFluidElement, aFMGas, aFMLiquid);
			if (Operators.CompareString(aInsertBeforeKey, null, TextCompare: false) == 0)
			{
				mTrayCases.Add(cTrayCase, cTrayCase.id);
			}
			else
			{
				mTrayCases.Add(cTrayCase, cTrayCase.id, aInsertBeforeKey);
			}
			CTrayCase result = cTrayCase;
			cTrayCase = null;
			mdlSulcolGlobals.Calculate(this);
			return result;
		}

		public void AddWarning(short aNumber, string aMessage)
		{
			CWarning item = new CWarning(aNumber, aMessage);
			if (!mWarnings.Contains(Conversions.ToString((int)aNumber)))
			{
				mWarnings.Add(item, Conversions.ToString((int)aNumber));
			}
		}

		public void ClearWarnings()
		{
			mWarnings.Clear();
		}

		public void SetSectionInternals(CSectionInternals aSectionInternals)
		{
			mSectionInternals = aSectionInternals;
		}

		public bool IsLast()
		{
			return mSectionNumber == mdlSulcolGlobals.gProject.SectionController.sections.Count;
		}

		public bool isFirst()
		{
			return mSectionNumber == 1;
		}

		public void MakeMixed()
		{
			Mixed.RawValue = true;
			CSectionInternals sectionInternals = PrevSection.SectionInternals;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(1)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(1)], null, "Material", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(2)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(2)], null, "Material", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(5)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			CFeedLiquid cFeedLiquid = (CFeedLiquid)sectionInternals.Internals[Conversions.ToString(5)];
			cFeedLiquid.NozzleDiameter.US = 0.0;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(4)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			CFeedGas cFeedGas = (CFeedGas)sectionInternals.Internals[Conversions.ToString(4)];
			cFeedGas.NozzleDiameter.US = 0.0;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(7)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)sectionInternals.Internals[Conversions.ToString(7)];
			cDrawoffLiquid.NozzleDiameter.US = 0.0;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(sectionInternals.Internals[Conversions.ToString(6)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			CDrawoffGas cDrawoffGas = (CDrawoffGas)sectionInternals.Internals[Conversions.ToString(6)];
			cDrawoffGas.NozzleDiameter.US = 0.0;
			sectionInternals = null;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(SectionInternals.Internals[Conversions.ToString(0)], null, "InternalType", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(SectionInternals.Internals[Conversions.ToString(0)], null, "Material", new object[0], null, null, null), null, "RawValue", new object[1] { "NONE" }, null, null, OptimisticSet: false, RValueBase: true);
			mdlInternalsCalc.CalculateAllInternals();
		}

		public void Init(eSectionType aSectionType)
		{
			string text = string.Empty;
			string newKey = CProject.KeyProvider.GetNewKey("Fluid_");
			switch (aSectionType)
			{
			case eSectionType.stPacking:
				text = CProject.KeyProvider.GetNewKey("Packing");
				break;
			case eSectionType.stTRAY:
				text = CProject.KeyProvider.GetNewKey("Tray");
				break;
			}
			mSectionId = text;
			mSectionName = text;
			mSectionRemark.RawValue = string.Empty;
			mSectionType = aSectionType;
			GeometryData.Init(text, text);
			fluidData.Init(newKey, newKey, aSectionType);
			InitTrayCases();
			AddInternals();
		}

		private void InitTrayCases()
		{
			if (SectionType != eSectionType.stTRAY)
			{
				return;
			}
			while (mTrayCases.Count > 0)
			{
				mTrayCases.Remove(1);
			}
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = fluidData.fluidElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidElement aFluidElement = (CFluidElement)enumerator.Current;
					AddTrayCase(aFluidElement, 100, 100);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		private void AddInternals()
		{
			if (mSectionInternals.Internals.Count == 0)
			{
				AddNewInternal(InternalBase.eInternalType.itDistributor);
				AddNewInternal(InternalBase.eInternalType.itCollector);
				AddNewInternal(InternalBase.eInternalType.itSupport);
				AddNewInternal(InternalBase.eInternalType.itManhole);
				AddNewInternal(InternalBase.eInternalType.itFeedGas);
				AddNewInternal(InternalBase.eInternalType.itFeedLiquid);
				AddNewInternal(InternalBase.eInternalType.itDrawoffGas);
				AddNewInternal(InternalBase.eInternalType.itDrawoffLiquid);
			}
		}

		private void RenewInternals()
		{
			mSectionInternals.Internals.Clear();
			mSectionInternals.InternalResults.Clear();
			AddInternals();
		}

		private void AddNewInternal(InternalBase.eInternalType aInternalType)
		{
			InternalBase internalBase = null;
			switch (aInternalType)
			{
			case InternalBase.eInternalType.itDistributor:
				internalBase = new CDistributor();
				break;
			case InternalBase.eInternalType.itCollector:
				internalBase = new CCollector();
				break;
			case InternalBase.eInternalType.itSupport:
				internalBase = new CSupport();
				break;
			case InternalBase.eInternalType.itManhole:
				internalBase = new CManhole();
				break;
			case InternalBase.eInternalType.itFeedGas:
				internalBase = new CFeedGas();
				break;
			case InternalBase.eInternalType.itFeedLiquid:
				internalBase = new CFeedLiquid();
				break;
			case InternalBase.eInternalType.itDrawoffGas:
				internalBase = new CDrawoffGas();
				break;
			case InternalBase.eInternalType.itDrawoffLiquid:
				internalBase = new CDrawoffLiquid();
				break;
			}
			internalBase.Init(this);
			mSectionInternals.AddInternal(internalBase);
		}

		public CSection SwitchSectiontype()
		{
			switch (mSectionType)
			{
			case eSectionType.stPacking:
			{
				string newKey = CProject.KeyProvider.GetNewKey("Tray");
				mSectionType = eSectionType.stTRAY;
				mSectionId = newKey;
				mSectionName = newKey;
				if (mTrayGeometry == null)
				{
					mTrayGeometry = new CTrayGeometry();
					mTrayGeometry.Init(newKey, newKey);
				}
				mTrayGeometry.Diameter.US = mPackingGeometry.Diameter.US;
				InitTrayCases();
				break;
			}
			case eSectionType.stTRAY:
			{
				string newKey = CProject.KeyProvider.GetNewKey("Packing");
				mSectionType = eSectionType.stPacking;
				mSectionId = newKey;
				mSectionName = newKey;
				if (mPackingGeometry == null)
				{
					mPackingGeometry = new CPackingGeometry();
					mPackingGeometry.Init(newKey, newKey);
				}
				if (mCalculatedPackingResult == null)
				{
					mCalculatedPackingResult = new CPackingResult();
				}
				mPackingGeometry.Diameter.US = mTrayGeometry.Diameter.US;
				break;
			}
			}
			RenewInternals();
			mdlSulcolGlobals.Calculate(this);
			return this;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mSectionType = (eSectionType)Conversions.ToInteger(cXmlSerializer.ReadField("SectionType"));
			mSectionName = Conversions.ToString(cXmlSerializer.ReadField("SectionName"));
			if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				mSectionRemark.RawValue = Conversions.ToString(cXmlSerializer.ReadField("SectionRemark"));
			}
			else
			{
				cXmlSerializer.ReadSerializable("SectionRemark", mSectionRemark);
			}
			mSectionId = cXmlSerializer.ReadField("SectionId").ToString();
			TotalView = Conversions.ToBoolean(cXmlSerializer.ReadField("TotalView"));
			Collection sections = mdlSulcolGlobals.gProject.SectionController.sections;
			mFluidData = new CFluidData();
			cXmlSerializer.ReadSerializable("FluidData", mFluidData);
			cXmlSerializer.ReadSerializable("IsSupply", mIsSupply);
			if (mSectionType == eSectionType.stPacking)
			{
				cXmlSerializer.ReadSerializable("Mixed", mMixed);
			}
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					if (Operators.CompareString(cSection.fluidData.FluidId, mFluidData.FluidId, TextCompare: false) == 0)
					{
						mFluidData = cSection.fluidData;
						break;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			checked
			{
				switch (mSectionType)
				{
				case eSectionType.stPacking:
				{
					mPackingGeometry = new CPackingGeometry();
					mCalculatedPackingResult = new CPackingResult();
					cXmlSerializer.ReadSerializable("PackingGeometry", mPackingGeometry);
					IEnumerator enumerator3 = default(IEnumerator);
					try
					{
						enumerator3 = sections.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							CSection cSection = (CSection)enumerator3.Current;
							if (Operators.CompareString(cSection.GeometryData.GeometryId, mPackingGeometry.GeometryId, TextCompare: false) == 0)
							{
								mPackingGeometry = (CPackingGeometry)cSection.GeometryData;
								break;
							}
						}
					}
					finally
					{
						if (enumerator3 is IDisposable)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
					cXmlSerializer.ReadSerializable("CalculatedPackingResult", mCalculatedPackingResult);
					break;
				}
				case eSectionType.stTRAY:
				{
					mTrayGeometry = new CTrayGeometry();
					cXmlSerializer.ReadSerializable("TrayGeometry", mTrayGeometry);
					IEnumerator enumerator2 = default(IEnumerator);
					try
					{
						enumerator2 = sections.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							CSection cSection = (CSection)enumerator2.Current;
							if (Operators.CompareString(cSection.GeometryData.GeometryId, mTrayGeometry.GeometryId, TextCompare: false) == 0)
							{
								mTrayGeometry = (CTrayGeometry)cSection.GeometryData;
								break;
							}
						}
					}
					finally
					{
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					if (Operators.CompareString(Strings.Left(aXmlSerializer.FileRevision, 3), "6.0", TextCompare: false) == 0)
					{
						TotalView = true;
					}
					if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
					{
						InitTrayCases();
						break;
					}
					cXmlSerializer.ReadCollection("TrayCases", mTrayCases);
					short num = (short)mTrayCases.Count;
					for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateSetComplex(mTrayCases[num2], null, "fluidElement", new object[1] { RuntimeHelpers.GetObjectValue(mFluidData.fluidElements[num2]) }, null, null, OptimisticSet: false, RValueBase: true);
					}
					break;
				}
				}
				cXmlSerializer.ReadSerializable("SectionInternals", mSectionInternals);
				if (mSectionInternals.Internals.Count == 0)
				{
					AddInternals();
				}
				else
				{
					short num3 = (short)(mSectionInternals.Internals.Count - 1);
					for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
					{
						InternalBase internalBase = (InternalBase)mSectionInternals.Internals[Conversions.ToString(unchecked((int)num2))];
						internalBase.Init(this);
					}
				}
				cXmlSerializer.ReadSerializable("Weight", mWeight);
				cXmlSerializer.ReadSerializable("SketchInfo", mSketchInfo);
				cXmlSerializer = null;
				mdlSulcolGlobals.Calculate(this);
			}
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
			cXmlSerializer.WriteSerializable("FluidData", mFluidData);
			cXmlSerializer.WriteSerializable("PackingGeometry", mPackingGeometry);
			cXmlSerializer.WriteSerializable("TrayGeometry", mTrayGeometry);
			if (mdlSulcolGlobals.gExportType == mdlSulcolGlobals.ExportType.All)
			{
				cXmlSerializer.WriteSerializable("CalculatedPackingResult", mCalculatedPackingResult);
			}
			cXmlSerializer.WriteSerializable("IsSupply", mIsSupply);
			cXmlSerializer.WriteSerializable("Height", mHeight);
			cXmlSerializer.WriteSerializable("Weight", mWeight);
			cXmlSerializer.WriteField("SectionType", mSectionType);
			cXmlSerializer.WriteField("SectionName", mSectionName);
			cXmlSerializer.WriteField("SectionId", mSectionId);
			cXmlSerializer.WriteSerializable("SketchInfo", mSketchInfo);
			cXmlSerializer.WriteSerializable("SectionRemark", mSectionRemark);
			cXmlSerializer.WriteCollection("TrayCases", mTrayCases);
			cXmlSerializer.WriteField("TotalView", TotalView);
			if (mSectionType == eSectionType.stPacking)
			{
				cXmlSerializer.WriteSerializable("Mixed", mMixed);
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
			mMixed = new CBoolValue();
			mSectionInternals = new CSectionInternals();
			mIsSupply = new CBoolValue();
			mSectionRemark = new CStringValue();
			mTrayCases = new Collection();
			mIsSupply.RawValue = true;
			TotalView = true;
			mSketchInfo = new CSketchInfo();
			mWarnings = new Collection();
			mHeight = ValueFactory.CreateLengthInMeterValue(20.0, 0.003, double.MaxValue, "#0.000", "#0.000", "Height__", "Height__");
			mWeight = ValueFactory.CreateWeightValue(0.0, 0.0, double.MaxValue);
		}

		public CSection()
		{
			mShellTechErrorSequenceCount = 0;
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mFluidData = null;
			mPackingGeometry = null;
			mTrayGeometry = null;
			mSectionRemark = null;
			mIsSupply = null;
			mCalculatedPackingResult = null;
			mTrayCases = null;
			mMixed = null;
			mInternalVars = null;
			mSectionInternals = null;
			mSketchInfo = null;
			mWarnings = null;
			mHeight = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public CInternalVars GetInternalVars()
		{
			if (mInternalVars == null)
			{
				mInternalVars = new CInternalVars();
			}
			mInternalVars.Init(this);
			return mInternalVars;
		}

		public void CopyToClipboard()
		{
			CSection cSection = new CSection();
			cSection.Init(SectionType);
			CSection cSection2 = cSection;
			cSection2.IsSupply.RawValue = IsSupply.RawValue;
			cSection2.Mixed.RawValue = Mixed.RawValue;
			cSection2.sectionRemark.RawValue = sectionRemark.RawValue;
			cSection2.TotalView = TotalView;
			SketchInfo.CopyTo(cSection2.SketchInfo);
			cSection2 = null;
			cSection.GeometryData = GeometryData.Copy();
			cSection.fluidData = fluidData.Copy(SectionType);
			mdlSulcolGlobals.Calculate(cSection);
			mdlSulcolGlobals.gProject.SectionController.SectionClipboard = cSection;
			cSection = null;
		}

		private void CopyInternal(InternalBase aSourceInternal, InternalBase aTargetInternal)
		{
			InternalBase internalBase = aTargetInternal;
			internalBase.InternalType.RawValue = aSourceInternal.InternalType.RawValue;
			internalBase.Material.RawValue = aSourceInternal.Material.RawValue;
			internalBase.Supply.RawValue = aSourceInternal.Supply.RawValue;
			aSourceInternal.SketchInfo.CopyTo(internalBase.SketchInfo);
			internalBase = null;
		}

		public bool IsMixebedBottomSection()
		{
			bool result = false;
			if (Mixed.RawValue)
			{
				result = IsLast() || !NextSection.Mixed.RawValue;
			}
			return result;
		}

		public void ShellTechResult(string aErrorMessage)
		{
			mShellTechError = aErrorMessage;
			checked
			{
				if (string.IsNullOrEmpty(mShellTechError))
				{
					mShellTechErrorSequenceCount = 0;
				}
				else
				{
					mShellTechErrorSequenceCount++;
				}
			}
		}
	}
}
