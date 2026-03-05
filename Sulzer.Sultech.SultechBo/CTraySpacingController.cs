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
	public class CTraySpacingController : ISerializable
	{
		private Collection mTraySpacings;

		public Collection traySpacings => mTraySpacings;

		private void ClassInitialize()
		{
			mTraySpacings = new Collection();
		}

		public CTraySpacingController()
		{
			ClassInitialize();
		}

		protected override void Finalize()
		{
			mTraySpacings = null;
			base.Finalize();
		}

		public void Init()
		{
		}

		public Collection GetTraySpacingsBySection(CSection aSection)
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					CSection sectionByTrayNumber = GetSectionByTrayNumber(cTraySpacing.Position.get_RawValue(aForceThrough: false));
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
			return collection;
		}

		public CSection GetSectionByTrayNumber(short aTrayNumber)
		{
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			short num = 1;
			checked
			{
				for (short num2 = (short)trays.Count; num2 >= 1; num2 = (short)unchecked(num2 + -1))
				{
					short num3 = Conversions.ToShort(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num2], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null));
					for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
					{
						if (num == aTrayNumber)
						{
							return (CSection)trays[num2];
						}
						num = (short)(num + 1);
					}
				}
				return null;
			}
		}

		public CTraySpacing GetTraySpacingBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber, CTraySpacing.eStreamType aStreamType)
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
				return GetTraySpacingByPosition((short)unchecked(num2 + aTrayNumber), aStreamType);
			}
		}

		public void DoCalculation()
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing item = (CTraySpacing)enumerator.Current;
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
					CTraySpacing item = (CTraySpacing)enumerator2.Current;
					IColumnElement aOldNozzleDescription = RemoveTraySpacing(item.id);
					item.DoCalculation();
					AddTraySpacing(item, aOldNozzleDescription);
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

		public Collection GetTraySpacingsBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber)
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
				return GetTraySpacingsByPosition((short)unchecked(num2 + aTrayNumber));
			}
		}

		public CTraySpacing GetTraySpacingByPosition(short aPosition, CTraySpacing.eStreamType aStreamType)
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					if ((cTraySpacing.Position.get_RawValue(aForceThrough: false) == aPosition) & (cTraySpacing.StreamType == aStreamType))
					{
						return cTraySpacing;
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
			return null;
		}

		public double GetMaxTraySpacingBySectionAndRelativeTrayNumber(CSection aSection, short aTrayNumber)
		{
			double num = 0.0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = GetTraySpacingsBySectionAndRelativeTrayNumber(aSection, aTrayNumber).GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					num = mdlSupport.Max(num, cTraySpacing.traySpacing.SI);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (num == 0.0)
			{
				num = aSection.TrayGeometryData.TraySpacing.SI;
			}
			return num;
		}

		public Collection GetTraySpacingsByPosition(short aPosition)
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					if (cTraySpacing.Position.get_RawValue(aForceThrough: false) == aPosition)
					{
						collection.Add(cTraySpacing);
					}
				}
				return collection;
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		public double GetSectionHeight(CSection aSection)
		{
			IEnumerator enumerator = default(IEnumerator);
			short num2 = default(short);
			double num = default(double);
			try
			{
				enumerator = GetTraySpacingsBySection(aSection).GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					num += cTraySpacing.traySpacing.SI;
					num2 = checked((short)(num2 + 1));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
			num += (trayGeometryData.NumberOfTrays.SI - (double)num2) * trayGeometryData.TraySpacing.SI;
			if (trayGeometryData.NumberOfTrays.SI > 1.0 && trayGeometryData.NumberOfTrays.SI - (double)num2 > 0.0)
			{
				num -= trayGeometryData.TraySpacing.SI;
			}
			trayGeometryData = null;
			return num;
		}

		public double GetRelativeNozzlePosition(CTraySpacing aTraySpacing)
		{
			CSection sectionByTrayNumber = GetSectionByTrayNumber(aTraySpacing.Position.get_RawValue(aForceThrough: false));
			checked
			{
				short num = (short)Math.Round(sectionByTrayNumber.TrayGeometryData.NumberOfTrays.US);
				double num3 = default(double);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					CTraySpacing traySpacingBySectionAndRelativeTrayNumber = GetTraySpacingBySectionAndRelativeTrayNumber(sectionByTrayNumber, num2, aTraySpacing.StreamType);
					if (traySpacingBySectionAndRelativeTrayNumber != null)
					{
						if (aTraySpacing.Position.get_RawValue(aForceThrough: false) == traySpacingBySectionAndRelativeTrayNumber.Position.get_RawValue(aForceThrough: false))
						{
							return num3 + traySpacingBySectionAndRelativeTrayNumber.Elevation.SI;
						}
						num3 += traySpacingBySectionAndRelativeTrayNumber.traySpacing.SI;
					}
					else
					{
						num3 += sectionByTrayNumber.TrayGeometryData.TraySpacing.SI;
					}
				}
				double result = default(double);
				return result;
			}
		}

		public void AddTraySpacing(CTraySpacing aTraySpacing, IColumnElement aOldNozzleDescription = null)
		{
			if (mTraySpacings.Count > 0)
			{
				Collection collection = new Collection();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mTraySpacings.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CTraySpacing item = (CTraySpacing)enumerator.Current;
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
						CTraySpacing item = (CTraySpacing)enumerator2.Current;
						if (item.Position.get_RawValue(aForceThrough: false) < aTraySpacing.Position.get_RawValue(aForceThrough: false))
						{
							mTraySpacings.Add(aTraySpacing, aTraySpacing.id, item.id);
							AddNozzleDescription(aTraySpacing, aOldNozzleDescription);
							collection = null;
							return;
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
			}
			mTraySpacings.Add(aTraySpacing, aTraySpacing.id);
			AddNozzleDescription(aTraySpacing, aOldNozzleDescription);
		}

		public IColumnElement RemoveTraySpacing(string aKey)
		{
			IColumnElement result = RemoveNozzleDescription((CTraySpacing)mTraySpacings[aKey], aKey);
			mTraySpacings.Remove(aKey);
			return result;
		}

		public void ChangeTraySpacing(string aOldTraySpacingId, CTraySpacing aNewTraySpacing)
		{
			IColumnElement columnElement = RemoveTraySpacing(aOldTraySpacingId);
			if (columnElement != null)
			{
				AddTraySpacing(aNewTraySpacing, columnElement);
			}
			else
			{
				AddTraySpacing(aNewTraySpacing);
			}
		}

		public void Clear()
		{
			while (mTraySpacings.Count != 0)
			{
				mTraySpacings.Remove(1);
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mTraySpacings = new Collection();
			cXmlSerializer.ReadCollection("TraySpacingsCollection", mTraySpacings);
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
			cXmlSerializer.WriteCollection("TraySpacingsCollection", mTraySpacings);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void AddAllTraySpacingNozzleLabelsAndRemarks()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mTraySpacings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing aTraySpacing = (CTraySpacing)enumerator.Current;
					AddNozzleDescription(aTraySpacing);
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

		private IColumnElement RemoveNozzleDescription(CTraySpacing aTraySpacing, string aOldKey)
		{
			IColumnElement result = null;
			CSection sectionByTrayNumber = GetSectionByTrayNumber(aTraySpacing.Position.get_RawValue(aForceThrough: false));
			checked
			{
				if (sectionByTrayNumber != null)
				{
					result = mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntTraySpacingNozzle, (short)sectionByTrayNumber.SectionNumber, aOldKey);
					mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(GetNozzleType(aTraySpacing), (short)sectionByTrayNumber.SectionNumber, aOldKey);
				}
				return result;
			}
		}

		private void AddNozzleDescription(CTraySpacing aTraySpacing, IColumnElement aOldNozzleDescription = null)
		{
			CSection sectionByTrayNumber = GetSectionByTrayNumber(aTraySpacing.Position.get_RawValue(aForceThrough: false));
			checked
			{
				if (sectionByTrayNumber != null && aTraySpacing.Position.get_RawValue(aForceThrough: false) != 0)
				{
					if (aOldNozzleDescription == null)
					{
						mdlSulcolGlobals.gProject.Column.AddNozzleDescription(GetNozzleType(aTraySpacing), GetNamePrefix(aTraySpacing), GetNozzleRemark(aTraySpacing), (short)sectionByTrayNumber.SectionNumber, Conversions.ToDouble(Interaction.IIf(aTraySpacing.ExistingNozzle.RawValue, aTraySpacing.ExistingNozzlePosition.SI, sectionByTrayNumber.SketchInfo.ColHeight + GetRelativeNozzlePosition(aTraySpacing))), aTraySpacing.Stream.NozzleDiameter.SI, aTraySpacing.id);
					}
					else
					{
						mdlSulcolGlobals.gProject.Column.AddNozzleDescription(GetNozzleType(aTraySpacing), aOldNozzleDescription.Name + "_", aOldNozzleDescription.Remark, (short)sectionByTrayNumber.SectionNumber, Conversions.ToDouble(Interaction.IIf(aTraySpacing.ExistingNozzle.RawValue, aTraySpacing.ExistingNozzlePosition.SI, sectionByTrayNumber.SketchInfo.ColHeight + GetRelativeNozzlePosition(aTraySpacing))), aTraySpacing.Stream.NozzleDiameter.SI, aTraySpacing.id);
					}
				}
			}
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
