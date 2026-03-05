using System;
using System.Collections;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CSectionController : ISerializable
	{
		private Collection mSections;

		private CSection mDummySection;

		private CGeomertyClipboard mGeometryClipboard;

		private CFluidClippboard mFluidClipboard;

		private CSection mSectionClipboard;

		public CSection SectionClipboard
		{
			get
			{
				return mSectionClipboard;
			}
			set
			{
				mSectionClipboard = value;
			}
		}

		public CSection NextTray => GetNextSection(CSection.eSectionType.stTRAY, aSectionNumber);

		public CSection PrevTray => GetPrevSection(CSection.eSectionType.stTRAY, aSectionNumber);

		public CSection LastTray
		{
			get
			{
				if (Trays.Count > 0)
				{
					return (CSection)Trays[Trays.Count];
				}
				return null;
			}
		}

		public CSection FirstTray
		{
			get
			{
				if (Trays.Count > 0)
				{
					return (CSection)Trays[1];
				}
				return null;
			}
		}

		public CSection NextPacking => GetNextSection(CSection.eSectionType.stPacking, aSectionNumber);

		public CSection PrevPacking => GetPrevSection(CSection.eSectionType.stPacking, aSectionNumber);

		public CSection LastPacking
		{
			get
			{
				if (Packings.Count > 0)
				{
					return (CSection)Packings[Packings.Count];
				}
				return null;
			}
		}

		public CSection FirstPacking
		{
			get
			{
				if (Packings.Count > 0)
				{
					return (CSection)Packings[1];
				}
				return null;
			}
		}

		public CSection DummySection => mDummySection;

		public CSection Last => (CSection)mSections[mSections.Count];

		public CSection first => (CSection)mSections[1];

		public Collection sections => mSections;

		public Collection Packings
		{
			get
			{
				Collection collection = new Collection();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.SectionType == CSection.eSectionType.stPacking)
						{
							collection.Add(cSection, cSection.SectionId);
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
		}

		public Collection Trays
		{
			get
			{
				Collection collection = new Collection();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.SectionType == CSection.eSectionType.stTRAY)
						{
							collection.Add(cSection, cSection.SectionId);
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
		}

		public Collection PackingFluids => AllFluids;

		public Collection PackingGeometries => GetGeometries(CSection.eSectionType.stPacking);

		public Collection TrayFluids => AllFluids;

		public Collection TrayGeometries => GetGeometries(CSection.eSectionType.stTRAY);

		public Collection AllFluids
		{
			get
			{
				Collection collection = new Collection();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (!collection.Contains(cSection.fluidData.FluidId))
						{
							collection.Add(cSection.fluidData, cSection.fluidData.FluidId);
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
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = mFluidClipboard.GetFluids().GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CFluidData cFluidData = (CFluidData)enumerator2.Current;
						if (!collection.Contains(cFluidData.FluidId))
						{
							collection.Add(cFluidData, cFluidData.FluidId);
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
				return collection;
			}
		}

		public Collection SectionsWithGeometryData
		{
			get
			{
				Collection collection = null;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.GeometryData.Equals(aGeometryData))
						{
							if (collection == null)
							{
								collection = new Collection();
							}
							collection.Add(cSection, cSection.SectionId);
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
		}

		public Collection SectionsWithFluidData
		{
			get
			{
				Collection collection = null;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.fluidData.Equals(aFluidData))
						{
							if (collection == null)
							{
								collection = new Collection();
							}
							collection.Add(cSection, cSection.SectionId);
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
		}

		public short GetMaxTrayNumber()
		{
			IEnumerator enumerator = default(IEnumerator);
			short num = default(short);
			try
			{
				enumerator = Trays.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					num = checked((short)Math.Round((double)num + cSection.TrayGeometryData.NumberOfTrays.SI));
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

		private CSection GetNextSection(CSection.eSectionType aSectionType, short aSectionNumber)
		{
			checked
			{
				short num = (short)(aSectionNumber + 1);
				short num2 = (short)mSections.Count;
				for (short num3 = num; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(mSections[num3], null, "SectionType", new object[0], null, null, null), aSectionType, TextCompare: false))
					{
						return (CSection)mSections[num3];
					}
				}
				return null;
			}
		}

		private CSection GetPrevSection(CSection.eSectionType aSectionType, short aSectionNumber)
		{
			checked
			{
				for (short num = (short)(aSectionNumber - 1); num >= 1; num = (short)unchecked(num + -1))
				{
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(mSections[num], null, "SectionType", new object[0], null, null, null), aSectionType, TextCompare: false))
					{
						return (CSection)mSections[num];
					}
				}
				return null;
			}
		}

		public CSection GetSectionByGeometry(IGeometry aGeometry)
		{
			CSection result = null;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mSections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					if (cSection.GeometryData.Equals(aGeometry))
					{
						return cSection;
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

		public Collection GetBeds()
		{
			Collection collection = new Collection();
			CBed cBed = null;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = Packings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					if (cSection.Mixed.RawValue)
					{
						cBed.Add(cSection);
						continue;
					}
					cBed = new CBed();
					cBed.Add(cSection);
					cBed.BedNumber = checked(collection.Count + 1);
					collection.Add(cBed);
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

		public void AddSection(CSection aSection, bool bDeserialized = false)
		{
			if (!bDeserialized)
			{
				mSections.Add(aSection, aSection.SectionId);
			}
		}

		public void InsertSectionBefore(CSection aSection, string aAfterSectionKey)
		{
			if (mSections.Contains(aAfterSectionKey) & !mSections.Contains(aSection.SectionId))
			{
				mSections.Add(aSection, aSection.SectionId, aAfterSectionKey);
			}
		}

		public void InsertSectionAfter(CSection aSection, string aBeforeSectionKey)
		{
			if (mSections.Contains(aBeforeSectionKey) & !mSections.Contains(aSection.SectionId))
			{
				mSections.Add(aSection, aSection.SectionId, null, aBeforeSectionKey);
			}
		}

		private void SetAllSectionsTotalView()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mSections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					cSection.TotalView = true;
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

		public void RemoveSection(CSection aSection)
		{
			mGeometryClipboard.Add(aSection.GeometryData);
			mFluidClipboard.Add(aSection.fluidData);
			if (mSections.Contains(aSection.SectionId))
			{
				mSections.Remove(aSection.SectionId);
			}
		}

		public void SwitchOutSection(CSection aSection, string aOldKey)
		{
			if (mSections.Contains(aOldKey) & !mSections.Contains(aSection.SectionId))
			{
				if (aSection.isFirst())
				{
					CreateDummySection();
				}
				InsertSectionBefore(aSection, aOldKey);
				mSections.Remove(aOldKey);
			}
		}

		public void SetNewFluidData(CSection aSection)
		{
			CFluidData cFluidData = aSection.fluidData.Copy(aSection.SectionType);
			mFluidClipboard.Add(cFluidData);
			SetFluidData(aSection, cFluidData.FluidId);
		}

		public void SetNewGeometryData(CSection aSection)
		{
			IGeometry geometry = null;
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
				geometry = aSection.GeometryData.Copy();
				break;
			case CSection.eSectionType.stTRAY:
				geometry = aSection.GeometryData.Copy();
				break;
			}
			mGeometryClipboard.Add(geometry);
			SetGeometryData(aSection, geometry.GeometryId);
		}

		public IGeometry GetGeometryData(string aGeometryName)
		{
			short geometryIndexByName = GetGeometryIndexByName(PackingGeometries, aGeometryName);
			if (geometryIndexByName > -1)
			{
				return (IGeometry)PackingGeometries[geometryIndexByName];
			}
			geometryIndexByName = GetGeometryIndexByName(TrayGeometries, aGeometryName);
			return (IGeometry)TrayGeometries[geometryIndexByName];
		}

		public bool SetGeometryData(CSection aSection, string aGeoertyName)
		{
			IGeometry geometry = null;
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
				geometry = (IGeometry)PackingGeometries[GetGeometryIndexByName(PackingGeometries, aGeoertyName)];
				break;
			case CSection.eSectionType.stTRAY:
				geometry = (IGeometry)TrayGeometries[GetGeometryIndexByName(TrayGeometries, aGeoertyName)];
				break;
			}
			if (Operators.CompareString(geometry.GeometryId, aSection.GeometryData.GeometryId, TextCompare: false) != 0)
			{
				mGeometryClipboard.Add(aSection.GeometryData);
				aSection.GeometryData = geometry;
				mGeometryClipboard.Remove(geometry.GeometryId);
			}
			return true;
		}

		private short GetGeometryIndexByName(Collection aGeometryCollection, string aGeometryName)
		{
			short num = 1;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aGeometryCollection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IGeometry geometry = (IGeometry)enumerator.Current;
					if (Operators.CompareString(geometry.GeometryName, aGeometryName, TextCompare: false) == 0)
					{
						return num;
					}
					num = checked((short)(num + 1));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return -1;
		}

		public bool SetFluidData(CSection aSection, string aFluidName)
		{
			CFluidData cFluidData = (CFluidData)AllFluids[GetFluidIndexByName(AllFluids, aFluidName)];
			if (Operators.CompareString(cFluidData.FluidId, aSection.fluidData.FluidId, TextCompare: false) != 0)
			{
				mFluidClipboard.Add(aSection.fluidData);
				aSection.fluidData = cFluidData;
				mFluidClipboard.Remove(cFluidData.FluidId);
			}
			return true;
		}

		private short GetFluidIndexByName(Collection aFluidCollection, string aFluidName)
		{
			short num = 1;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aFluidCollection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidData cFluidData = (CFluidData)enumerator.Current;
					if (Operators.CompareString(cFluidData.FluidName.RawValue, aFluidName, TextCompare: false) == 0)
					{
						return num;
					}
					num = checked((short)(num + 1));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return -1;
		}

		public void RemoveUnusedGeometryData()
		{
			mGeometryClipboard.Clear();
		}

		public void RemoveUnusedFluidData()
		{
			mFluidClipboard.Clear();
		}

		public void ClearAll()
		{
			mGeometryClipboard.Clear();
			mFluidClipboard.Clear();
			mSectionClipboard = null;
			while (mSections.Count != 0)
			{
				mSections.Remove(1);
			}
			CreateDummySection();
		}

		private Collection GetGeometries(CSection.eSectionType aSectionType)
		{
			//Discarded unreachable code: IL_00ee
			Collection collection = new Collection();
			switch (aSectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = mSections.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						CSection cSection = (CSection)enumerator3.Current;
						if (cSection.PackingGeometryData != null && !collection.Contains(cSection.PackingGeometryData.GeometryId))
						{
							collection.Add(cSection.PackingGeometryData, cSection.PackingGeometryData.GeometryId);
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
				IEnumerator enumerator4 = default(IEnumerator);
				try
				{
					enumerator4 = mGeometryClipboard.GetPackingGeometries().GetEnumerator();
					while (enumerator4.MoveNext())
					{
						CPackingGeometry cPackingGeometry = (CPackingGeometry)enumerator4.Current;
						if (!collection.Contains(cPackingGeometry.GeometryId))
						{
							collection.Add(cPackingGeometry, cPackingGeometry.GeometryId);
						}
					}
				}
				finally
				{
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
				}
				break;
			}
			case CSection.eSectionType.stTRAY:
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.TrayGeometryData != null && !collection.Contains(cSection.TrayGeometryData.GeometryId))
						{
							collection.Add(cSection.TrayGeometryData, cSection.TrayGeometryData.GeometryId);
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
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = mGeometryClipboard.GetTrayGeometries().GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CTrayGeometry cTrayGeometry = (CTrayGeometry)enumerator2.Current;
						if (!collection.Contains(cTrayGeometry.GeometryId))
						{
							collection.Add(cTrayGeometry, cTrayGeometry.GeometryId);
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
				break;
			}
			}
			return collection;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("DummySection", mDummySection);
			mSections = new Collection();
			cXmlSerializer.ReadCollection("Sections", mSections);
			mGeometryClipboard = new CGeomertyClipboard();
			cXmlSerializer.ReadSerializable("GeometryClipboard", mGeometryClipboard);
			mFluidClipboard = new CFluidClippboard();
			cXmlSerializer.ReadSerializable("FluidClipboard", mFluidClipboard);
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
			cXmlSerializer.WriteCollection("Sections", mSections);
			cXmlSerializer.WriteSerializable("GeometryClipboard", mGeometryClipboard);
			cXmlSerializer.WriteSerializable("FluidClipboard", mFluidClipboard);
			cXmlSerializer.WriteSerializable("DummySection", mDummySection);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public CSectionController()
		{
			ClassInitialize();
		}

		private void ClassInitialize()
		{
			mSections = new Collection();
			mGeometryClipboard = new CGeomertyClipboard();
			mFluidClipboard = new CFluidClippboard();
			CreateDummySection();
		}

		private void CreateDummySection()
		{
			mDummySection = new CSection();
			mDummySection.Init(CSection.eSectionType.stPacking);
		}

		private void ClassTerminate()
		{
			mSections = null;
			mGeometryClipboard = null;
			mFluidClipboard = null;
			mDummySection = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
