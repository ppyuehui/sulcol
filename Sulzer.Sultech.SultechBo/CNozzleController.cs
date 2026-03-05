using System;
using System.Collections;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CNozzleController : ISerializable
	{
		private Collection mNozzles;

		public Collection nozzles => mNozzles;

		public void Add(CNozzle aNozzle)
		{
			mNozzles.Add(aNozzle, aNozzle.Id);
		}

		public void Remove(CNozzle aNozzle)
		{
			mNozzles.Remove(aNozzle.Id);
		}

		private void ClassInitialize()
		{
			mNozzles = new Collection();
		}

		public CNozzleController()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mNozzles = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public Collection GetNozzlesBySection(CSection aSection)
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			CSection sectionByTrayNumber;
			CTraySpacing cTraySpacing;
			try
			{
				enumerator = mNozzles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cTraySpacing = (CTraySpacing)enumerator.Current;
					sectionByTrayNumber = GetSectionByTrayNumber(cTraySpacing.Position.get_RawValue(aForceThrough: false));
					if (sectionByTrayNumber != null && sectionByTrayNumber.SectionNumber == aSection.SectionNumber)
					{
						collection.Add(cTraySpacing);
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
			Collection result = collection;
			sectionByTrayNumber = null;
			cTraySpacing = null;
			collection = null;
			return result;
		}

		public CSection GetSectionByTrayNumber(short aTrayNumber)
		{
			CSection result = null;
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			short num = 1;
			checked
			{
				short num2 = (short)trays.Count;
				while (true)
				{
					if (num2 >= 1)
					{
						short num3 = Conversions.ToShort(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null));
						short num4 = 1;
						while (num4 <= num3)
						{
							if (num != aTrayNumber)
							{
								num = (short)(num + 1);
								num4 = (short)unchecked(num4 + 1);
								continue;
							}
							goto IL_0073;
						}
						num2 = (short)unchecked(num2 + -1);
						continue;
					}
					trays = null;
					break;
					IL_0073:
					result = (CSection)trays[num2];
					break;
				}
				return result;
			}
		}

		public CTraySpacing GetNozzleBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber, CTraySpacing.eStreamType aStreamType)
		{
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			checked
			{
				short num = (short)trays.Count;
				short num2 = default(short);
				while (num >= 1 && !Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(trays[num], null, "SectionNumber", new object[0], null, null, null), aSection.SectionNumber, TextCompare: false))
				{
					num2 = Conversions.ToShort(Operators.AddObject(num2, NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)));
					num = (short)unchecked(num + -1);
				}
				return null;
			}
		}

		public void DoCalculation()
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mNozzles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CNozzle item = (CNozzle)enumerator.Current;
					collection.Add(item);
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
				enumerator2 = collection.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					CNozzle item = (CNozzle)enumerator2.Current;
					RemoveNozzle(item.Id);
					AddNozzle(item);
				}
			}
			finally
			{
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			collection = null;
		}

		public Collection GetNozzlesBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber)
		{
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			checked
			{
				short num = (short)trays.Count;
				short num2 = default(short);
				while (num >= 1 && !Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(trays[num], null, "SectionNumber", new object[0], null, null, null), aSection.SectionNumber, TextCompare: false))
				{
					num2 = Conversions.ToShort(Operators.AddObject(num2, NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null)));
					num = (short)unchecked(num + -1);
				}
				return GetNozzlesByPosition((short)unchecked(num2 + aTrayNumber));
			}
		}

		public CNozzle GetNozzleByPosition(short aPosition, CTraySpacing.eStreamType aStreamType)
		{
			return null;
		}

		public double GetMaxTraySpacingBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber)
		{
			double result = default(double);
			return result;
		}

		public Collection GetNozzlesByPosition(short aPosition)
		{
			return null;
		}

		public double GetSectionHeight(CSection aSection)
		{
			double result = default(double);
			return result;
		}

		public double GetRelativeNozzlePosition(CNozzle aNozzle)
		{
			double result = default(double);
			return result;
		}

		public void AddNozzle(CNozzle aNozzle)
		{
		}

		public CNozzle RemoveNozzle(string aKey)
		{
			CNozzle result = (CNozzle)mNozzles[aKey];
			mNozzles.Remove(aKey);
			return result;
		}

		public void ChangeTraySpacing(string aOldNozzleKey, CNozzle aNewNozzle)
		{
		}

		public void Clear()
		{
			while (mNozzles.Count != 0)
			{
				mNozzles.Remove(1);
			}
		}

		private void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mNozzles = new Collection();
			cXmlSerializer.ReadCollection("Nozzles", mNozzles);
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		private void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteCollection("Nozzles", mNozzles);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void AddAllTraySpacingNozzleLabelsAndRemarks()
		{
		}

		private IColumnElement RemoveNozzleDescription(CTraySpacing aTraySpacing, string aOldKey)
		{
			return null;
		}

		private void AddNozzleDescription(CTraySpacing aTraySpacing, IColumnElement aOldNozzleDescription = null)
		{
		}

		private mdlSketch.NozzleType GetNozzleType(CTraySpacing aTraySpacing)
		{
			return mdlSketch.NozzleType.ntTraySpacingNozzle;
		}

		private string GetNamePrefix(CTraySpacing aTraySpacing)
		{
			string result = string.Empty;
			switch (aTraySpacing.StreamType)
			{
			case CTraySpacing.eStreamType.stFeedLiquid:
				result = "L";
				break;
			case CTraySpacing.eStreamType.stFeedGas:
				result = "G";
				break;
			case CTraySpacing.eStreamType.stDrawOffLiquid:
				result = "S";
				break;
			case CTraySpacing.eStreamType.stDrawOffGas:
				result = "S";
				break;
			}
			return result;
		}

		private string GetNozzleRemark(CTraySpacing aTraySpacing)
		{
			string result = string.Empty;
			switch (aTraySpacing.StreamType)
			{
			case CTraySpacing.eStreamType.stFeedLiquid:
				result = "Liquid inlet";
				break;
			case CTraySpacing.eStreamType.stFeedGas:
				result = "Gas inlet";
				break;
			case CTraySpacing.eStreamType.stDrawOffLiquid:
				result = "DrawOff";
				break;
			case CTraySpacing.eStreamType.stDrawOffGas:
				result = "DrawOff";
				break;
			}
			return result;
		}
	}
}
