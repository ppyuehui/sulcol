using System;
using System.Collections;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Output
{
	public class CColDataSheet : IEnumerable
	{
		private const short NUMBER_OF_INTERNALS_PER_PAGE = 4;

		private Collection mCol;

		public int Count => mCol.Count;

		public Collection GetCollection()
		{
			return mCol;
		}

		public void Add(SheetBase objNewMember, string sKey = "")
		{
			if (string.IsNullOrEmpty(sKey))
			{
				mCol.Add(objNewMember);
			}
			else
			{
				mCol.Add(objNewMember, sKey);
			}
		}

		public void load(Collection aCollection, bool aIntern = false, bool aEngineering = false, bool aIncludeSummary = true)
		{
			Collection collection = null;
			CSection cSection = null;
			CDataSheetTray cDataSheetTray = null;
			CDataSheetPacking cDataSheetPacking = null;
			CDataSheetTrayDetail cDataSheetTrayDetail = null;
			CDataSheetTraySummarized cDataSheetTraySummarized = null;
			CDataSheetInternals cDataSheetInternals = null;
			CDataSheetTrayEngSummary cDataSheetTrayEngSummary = null;
			CDataSheetTrayEngSketches cDataSheetTrayEngSketches = null;
			Collection collection2 = new Collection();
			Collection collection3 = new Collection();
			CSection cSection2 = null;
			short[,] array = null;
			aIntern = false;
			short num = 1;
			if (aIncludeSummary)
			{
				CSummarySheet objNewMember = new CSummarySheet();
				Add(objNewMember);
			}
			short num2 = 0;
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = aCollection.GetEnumerator();
					while (enumerator.MoveNext())
					{
						cSection = (CSection)enumerator.Current;
						if (cSection.SectionType == CSection.eSectionType.stTRAY)
						{
							array = LoadingsStartEndNumbers((short)cSection.fluidData.fluidElements.Count);
							short num3 = (short)Information.UBound(array);
							for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
							{
								cDataSheetTray = new CDataSheetTray();
								cDataSheetTray.Section = cSection;
								cDataSheetTray.StartLoadNumber = array[num4, 1];
								cDataSheetTray.EndLoadNumber = array[num4, 2];
								Add(cDataSheetTray);
							}
						}
						else if (mdlSulcolGlobals.Properties.get_Prop("PrintPackingsGroupedInThrees").IsChecked())
						{
							if ((collection3.Count == 2) | (num == mdlSulcolGlobals.gProject.SectionController.Packings.Count))
							{
								collection3.Add(cSection);
								cDataSheetPacking = new CDataSheetPacking();
								cDataSheetPacking.sections = collection3;
								Add(cDataSheetPacking);
								while (collection3.Count != 0)
								{
									collection3.Remove(1);
								}
								num = (short)(num + 1);
							}
							else if (collection3.Count < 3)
							{
								collection3.Add(cSection);
								num = (short)(num + 1);
							}
						}
						else
						{
							collection3.Add(cSection);
							cDataSheetPacking = new CDataSheetPacking();
							cDataSheetPacking.sections = collection3;
							Add(cDataSheetPacking);
							while (collection3.Count != 0)
							{
								collection3.Remove(1);
							}
							num = (short)(num + 1);
						}
						if (!aIntern)
						{
							continue;
						}
						if ((short)unchecked(num2 % 4) == 0)
						{
							cDataSheetInternals = new CDataSheetInternals();
							collection = new Collection();
						}
						collection.Add(cSection);
						if ((short)unchecked(num2 % 4) == 3)
						{
							cDataSheetInternals.sections = collection;
							collection2.Add(cDataSheetInternals);
						}
						num2 = (short)(num2 + 1);
						if (cSection.SectionType == CSection.eSectionType.stTRAY && !cSection.TrayGeometryData.IsShellCsDesign && !cSection.TrayGeometryData.IsBaffleTrayDesign)
						{
							short num5 = (short)Information.UBound(array);
							for (short num4 = 1; num4 <= num5; num4 = (short)unchecked(num4 + 1))
							{
								cDataSheetTrayDetail = new CDataSheetTrayDetail();
								cDataSheetTrayDetail.Section = cSection;
								cDataSheetTrayDetail.StartLoadNumber = array[num4, 1];
								cDataSheetTrayDetail.EndLoadNumber = array[num4, 2];
								Add(cDataSheetTrayDetail);
							}
							short num6 = (short)Information.UBound(array);
							for (short num4 = 1; num4 <= num6; num4 = (short)unchecked(num4 + 1))
							{
								cDataSheetTraySummarized = new CDataSheetTraySummarized();
								cDataSheetTraySummarized.Section = cSection;
								cDataSheetTraySummarized.StartLoadNumber = array[num4, 1];
								cDataSheetTraySummarized.EndLoadNumber = array[num4, 2];
								Add(cDataSheetTraySummarized);
							}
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
				if (aIntern)
				{
					if ((short)unchecked(num2 % 4) != 0)
					{
						cDataSheetInternals.sections = collection;
						collection2.Add(cDataSheetInternals);
					}
					if (mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithInternals").IsChecked())
					{
						IEnumerator enumerator2 = default(IEnumerator);
						try
						{
							enumerator2 = collection2.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								cDataSheetInternals = (CDataSheetInternals)enumerator2.Current;
								Add(cDataSheetInternals);
							}
						}
						finally
						{
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
					}
				}
				if (aIntern && aEngineering)
				{
					IEnumerator enumerator3 = default(IEnumerator);
					try
					{
						enumerator3 = aCollection.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							cSection = (CSection)enumerator3.Current;
							if (cSection.SectionType == CSection.eSectionType.stTRAY && !cSection.TrayGeometryData.IsShellCsDesign && !cSection.TrayGeometryData.IsBaffleTrayDesign)
							{
								cDataSheetTrayEngSummary = new CDataSheetTrayEngSummary();
								cDataSheetTrayEngSummary.section = cSection;
								Add(cDataSheetTrayEngSummary);
								cDataSheetTrayEngSketches = new CDataSheetTrayEngSketches();
								cDataSheetTrayEngSketches.section = cSection;
								Add(cDataSheetTrayEngSketches);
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
				}
				collection = null;
				cSection = null;
				cDataSheetTray = null;
				cDataSheetPacking = null;
				cDataSheetTraySummarized = null;
				cDataSheetTrayDetail = null;
				cDataSheetTraySummarized = null;
				cDataSheetInternals = null;
				collection2 = null;
			}
		}

		private short[,] LoadingsStartEndNumbers(short aCountElements)
		{
			checked
			{
				short[,] array = ((unchecked(aCountElements % 6) == 0) ? new short[unchecked(aCountElements / 6) + 1, 3] : new short[unchecked(aCountElements / 6) + 1 + 1, 3]);
				short num = 1;
				short num2 = 0;
				short num3 = aCountElements;
				for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
				{
					if (unchecked(num4 % 6 == 0 || num4 == aCountElements))
					{
						array[num, 1] = (short)(num2 + 1);
						if (unchecked(num4 % 6) != 0)
						{
							array[num, 2] = (short)(num2 + unchecked(num4 % 6));
						}
						else
						{
							array[num, 2] = (short)(num2 + 6);
						}
						num2 = (short)(num2 + 6);
						num = (short)(num + 1);
					}
				}
				return array;
			}
		}

		public IEnumerator GetEnumerator()
		{
			return mCol.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetEnumerator
			return this.GetEnumerator();
		}

		private void ClassInitialize()
		{
			mCol = new Collection();
		}

		public CColDataSheet()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mCol = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
