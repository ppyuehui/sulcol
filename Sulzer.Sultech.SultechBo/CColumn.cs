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
	public class CColumn : ISerializable
	{
		private CSketchElements mSketchElements;

		private Collection mNozzles;

		private Collection mManholes;

		private Collection mFlanges;

		private CValue mTotalWeight;

		private CSketchParams mSketchParams;

		private Collection mPumparounds;

		private Collection mPumparoundResults;

		private CTraySpacingController mTraySpacingController;

		private Collection mWarnings;

		[SpecialName]
		private double _0024STATIC_0024GetMaxDiameter_0024201D2_0024lastMaxDiam;

		public CTraySpacingController TraySpacingController => mTraySpacingController;

		public Collection Pumparounds => mPumparounds;

		public Collection PumparoundResults => mPumparoundResults;

		public CSketchParams SketchParams => mSketchParams;

		public CSketchElements SketchElements => mSketchElements;

		public Collection nozzles => mNozzles;

		public Collection Manholes => mManholes;

		public Collection Flanges => mFlanges;

		public Collection Warnings => mWarnings;

		public double GetColumnHeight()
		{
			double num = 0.2;
			return 2.0 * num + mSketchElements.Top.PosY + mSketchElements.Top.Height + mSketchElements.Sump.Height - mSketchParams.strty;
		}

		public bool HasVSTDistributor()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.Packings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					InternalBase internalBase = (InternalBase)cSection.SectionInternals.Internals[Conversions.ToString(0)];
					if (Operators.CompareString(internalBase.InternalType.RawValue, "VST", TextCompare: false) == 0)
					{
						return true;
					}
				}
				bool result = default(bool);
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

		public bool HasTrays()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					if (cSection.SectionType == CSection.eSectionType.stTRAY)
					{
						return true;
					}
				}
				bool result = default(bool);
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

		public void AddPumparound(CPumparound aPumparound, ref CPumparoundResult aPumparoundResult)
		{
			mPumparounds.Add(aPumparound, aPumparound.Id);
			if (aPumparoundResult == null)
			{
				aPumparoundResult = new CPumparoundResult();
				aPumparoundResult.Id = aPumparound.Id;
			}
			mPumparoundResults.Add(aPumparoundResult, aPumparoundResult.Id);
		}

		public void RemovePumparound(string aKey)
		{
			mPumparounds.Remove(aKey);
			mPumparoundResults.Remove(aKey);
		}

		public CPumparoundResult GetPumparoundResult(string aKey)
		{
			if (!mPumparoundResults.Contains(aKey))
			{
				CPumparoundResult cPumparoundResult = new CPumparoundResult();
				cPumparoundResult.Id = aKey;
				mPumparoundResults.Add(cPumparoundResult, aKey);
			}
			return (CPumparoundResult)mPumparoundResults[aKey];
		}

		public void Reset()
		{
			mManholes.Clear();
			mNozzles.Clear();
			mFlanges.Clear();
			mPumparounds.Clear();
			mPumparoundResults.Clear();
			mSketchElements = new CSketchElements();
			mSketchParams = new CSketchParams();
		}

		public double GetMaxDiameter(bool aResetScalesIfNeeded = true)
		{
			double num = 0.0;
			checked
			{
				short num2 = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					num = mdlSupport.Max(num, Conversions.ToDouble(Operators.DivideObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mdlSulcolGlobals.gProject.SectionController.sections[num3], null, "GeometryData", new object[0], null, null, null), null, "Diameter", new object[0], null, null, null), null, "SI", new object[0], null, null, null), 1000)));
				}
				if (num != _0024STATIC_0024GetMaxDiameter_0024201D2_0024lastMaxDiam)
				{
					if (aResetScalesIfNeeded)
					{
						CSketchParams sketchParams = mdlSulcolGlobals.gProject.Column.SketchParams;
						sketchParams.scx = 0.0;
						sketchParams.scy = 0.0;
						sketchParams.scx_scale = 0.0;
						sketchParams.scy_scale = 0.0;
						if ((num < 16.0) & (_0024STATIC_0024GetMaxDiameter_0024201D2_0024lastMaxDiam >= 16.0))
						{
							sketchParams.sumpf_visible = true;
							sketchParams.kopf_visible = true;
						}
						else if ((num >= 16.0) & (_0024STATIC_0024GetMaxDiameter_0024201D2_0024lastMaxDiam < 16.0))
						{
							sketchParams.sumpf_visible = false;
							sketchParams.kopf_visible = false;
						}
						sketchParams = null;
					}
					_0024STATIC_0024GetMaxDiameter_0024201D2_0024lastMaxDiam = num;
				}
				return num;
			}
		}

		public void AddFlanschDescription()
		{
			CFlange cFlange = new CFlange();
			IColumnElement columnElement = cFlange;
			columnElement.Name = CProject.KeyProvider.GetNewKey("Flange");
			columnElement.Remark = string.Empty;
			columnElement.Position.SI = 0.0;
			columnElement.SectionNumber = 0;
			columnElement.Size.SI = 0.0;
			columnElement.SketchInfo.Height = 0.0;
			columnElement.Visible = true;
			cFlange.Id = CProject.KeyProvider.GetNewKey(columnElement.Name);
			mdlSulcolGlobals.gProject.Column.Flanges.Add(columnElement, cFlange.Id);
		}

		public IColumnElement GetNoozleDescription(mdlSketch.NozzleType aNozzleType, short aSectionNumber, string aID = "")
		{
			if (mNozzles.Contains(Conversions.ToString((int)aSectionNumber) + "_" + Conversions.ToString((int)aNozzleType) + "_" + aID))
			{
				return (IColumnElement)mNozzles[Conversions.ToString((int)aSectionNumber) + "_" + Conversions.ToString((int)aNozzleType) + "_" + aID];
			}
			return null;
		}

		public IColumnElement GetManholeDescription(short aSectionNumber)
		{
			if (mManholes.Contains(Conversions.ToString((int)aSectionNumber) + "M"))
			{
				return (IColumnElement)mManholes[Conversions.ToString((int)aSectionNumber) + "M"];
			}
			return null;
		}

		public void RemoveManholeDescription(short aSectionNumber)
		{
			string key = Conversions.ToString((int)aSectionNumber) + "M";
			if (mManholes.Contains(key))
			{
				mManholes.Remove(key);
			}
		}

		public void RemoveNozzleDescription(mdlSketch.NozzleType aNozzleType, short aSectionNumber, string aID = "")
		{
			string key = Conversions.ToString((int)aSectionNumber) + "_" + Conversions.ToString((int)aNozzleType) + "_" + aID;
			if (mNozzles.Contains(key))
			{
				mNozzles.Remove(key);
			}
		}

		public Collection GetAdditionalManholes()
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mManholes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IColumnElement columnElement = (IColumnElement)enumerator.Current;
					if (columnElement.SectionNumber == 0)
					{
						collection.Add(columnElement);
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
			return collection;
		}

		public void AddNozzleDescription(mdlSketch.NozzleType aNozzleType, string aNamePrefix, string aRemark, short aSectionNumber, double aHeight = 0.0, double aSize = 0.0, string aID = "")
		{
			IColumnElement columnElement = new CNozzle();
			CNozzle cNozzle = (CNozzle)columnElement;
			string text = Conversions.ToString((int)aSectionNumber) + "_" + Conversions.ToString((int)aNozzleType) + "_" + aID;
			if (mNozzles.Contains(text))
			{
				return;
			}
			if (Strings.Len(columnElement.Name) == 0)
			{
				if (Operators.CompareString(Strings.Mid(aNamePrefix, Strings.Len(aNamePrefix), 1), "_", TextCompare: false) == 0)
				{
					columnElement.Name = Strings.Mid(aNamePrefix, 1, checked(Strings.Len(aNamePrefix) - 1));
				}
				else
				{
					columnElement.Name = CProject.KeyProvider.GetNewKey(aNamePrefix);
				}
			}
			if (Strings.Len(columnElement.Remark) == 0)
			{
				columnElement.Remark = aRemark;
			}
			if (columnElement.Position.SI == 0.0)
			{
				columnElement.Position.SI = aHeight;
			}
			columnElement.SectionNumber = aSectionNumber;
			if (columnElement.Size.SI == 0.0)
			{
				columnElement.Size.SI = aSize;
			}
			cNozzle.NozzleType = aNozzleType;
			cNozzle.Id = text;
			mNozzles.Add(columnElement, cNozzle.Id);
		}

		public void AddManholeDescription(string aNamePrefix, string aRemark, short aSectionNumber, double aHeight = 0.0, double aSize = 600.0, bool aVisible = false)
		{
			CManhole cManhole = new CManhole();
			IColumnElement columnElement = cManhole;
			columnElement.Name = CProject.KeyProvider.GetNewKey(aNamePrefix);
			columnElement.Remark = aRemark;
			columnElement.Position.SI = aHeight;
			columnElement.SectionNumber = aSectionNumber;
			columnElement.Size.SI = aSize;
			columnElement.SketchInfo.Height = aHeight;
			columnElement.Visible = aVisible;
			if (aSectionNumber == 0)
			{
				cManhole.Id = CProject.KeyProvider.GetNewKey("AM");
			}
			else
			{
				cManhole.Id = Conversions.ToString((int)aSectionNumber) + "M";
			}
			mdlSulcolGlobals.gProject.Column.Manholes.Add(columnElement, cManhole.Id);
		}

		public void AddWarning(short aNumber, string aMessage)
		{
			CWarning item = new CWarning(aNumber, aMessage);
			if (!mWarnings.Contains(Conversions.ToString((int)aNumber)))
			{
				mWarnings.Add(item, Conversions.ToString((int)aNumber));
			}
		}

		public void RemoveWarning(short aNumber)
		{
			if (mWarnings.Contains(Conversions.ToString((int)aNumber)))
			{
				mWarnings.Remove(Conversions.ToString((int)aNumber));
			}
		}

		public void ClearWarnings()
		{
			mWarnings.Clear();
		}

		public CColumn()
		{
			mSketchElements = new CSketchElements();
			mNozzles = new Collection();
			mManholes = new Collection();
			mFlanges = new Collection();
			mWarnings = new Collection();
			mTotalWeight = ValueFactory.CreateWeightValue();
			mSketchParams = new CSketchParams();
			mPumparounds = new Collection();
			mPumparoundResults = new Collection();
			mTraySpacingController = new CTraySpacingController();
		}

		protected override void Finalize()
		{
			mSketchElements = null;
			mNozzles = null;
			mManholes = null;
			mFlanges = null;
			mWarnings = null;
			mTotalWeight = null;
			mSketchParams = null;
			mPumparounds = null;
			mPumparoundResults = null;
			mTraySpacingController = null;
			base.Finalize();
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("SketchElements", mSketchElements);
			cXmlSerializer.WriteCollection("Nozzles", mNozzles);
			cXmlSerializer.WriteCollection("Manholes", mManholes);
			cXmlSerializer.WriteCollection("Flanges", mFlanges);
			cXmlSerializer.WriteSerializable("SketchParams", mSketchParams);
			cXmlSerializer.WriteCollection("Pumparounds", mPumparounds);
			cXmlSerializer.WriteSerializable("TraySpacingController", mTraySpacingController);
			if (mdlSulcolGlobals.gExportType == mdlSulcolGlobals.ExportType.All)
			{
				cXmlSerializer.WriteCollection("PumparoundResults", mPumparoundResults);
			}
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
			cXmlSerializer.ReadSerializable("SketchElements", mSketchElements);
			cXmlSerializer.ReadCollection("Nozzles", mNozzles);
			cXmlSerializer.ReadCollection("Manholes", mManholes);
			cXmlSerializer.ReadCollection("Flanges", mFlanges);
			cXmlSerializer.ReadSerializable("SketchParams", mSketchParams);
			cXmlSerializer.ReadCollection("Pumparounds", mPumparounds);
			cXmlSerializer.ReadCollection("PumparoundResults", mPumparoundResults);
			cXmlSerializer.ReadSerializable("TraySpacingController", mTraySpacingController);
			cXmlSerializer = null;
			if (mPumparounds.Count <= mPumparoundResults.Count)
			{
				return;
			}
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mPumparounds.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPumparound cPumparound = (CPumparound)enumerator.Current;
					CPumparoundResult cPumparoundResult = new CPumparoundResult();
					cPumparoundResult.Id = cPumparound.Id;
					mPumparoundResults.Add(cPumparoundResult, cPumparoundResult.Id);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mdlPumparound.CalculateAllPumparounds();
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}
	}
}
