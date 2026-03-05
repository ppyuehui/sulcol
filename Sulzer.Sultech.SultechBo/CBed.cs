using System;
using System.Collections;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CBed
	{
		private Collection mSections;

		private short mBedNumber;

		public int BedNumber
		{
			get
			{
				return mBedNumber;
			}
			set
			{
				mBedNumber = checked((short)value);
			}
		}

		public CValue Height
		{
			get
			{
				CValue cValue = ValueFactory.CreateLengthInMeterValue();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						cValue.SI += cSection.height.SI;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return cValue;
			}
		}

		public CValue NTSReq
		{
			get
			{
				CValue cValue = ValueFactory.CreateDimensionlessValue();
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						cValue.US += cSection.PackingGeometryData.NTSReq.US;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return cValue;
			}
		}

		public CValue PressureDrop
		{
			get
			{
				CValue cValue = ValueFactory.CreatePressureValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Pressure drop__", "Pressure drop__");
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						cValue.US += cSection.CalculatedResult.get_ResCase(CSection.eCase.ecDesign).PressureDrop.US;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return cValue;
			}
		}

		public CValue Diameter => (CValue)NewLateBinding.LateGet(NewLateBinding.LateGet(mSections[1], null, "GeometryData", new object[0], null, null, null), null, "Diameter", new object[0], null, null, null);

		public string MaterialType
		{
			get
			{
				string text = string.Empty;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (Strings.Len(text) > 0)
						{
							text += "/";
						}
						text += cSection.GeometryData.MaterialType.ValueAsString;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return text;
			}
		}

		public string PackingType
		{
			get
			{
				string text = string.Empty;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (Strings.Len(text) > 0)
						{
							text += "/";
						}
						switch (cSection.SectionType)
						{
						case CSection.eSectionType.stPacking:
							text += cSection.PackingGeometryData.PackingType.ValueAsString;
							break;
						case CSection.eSectionType.stTRAY:
							text += cSection.TrayGeometryData.TrayType.ValueAsString;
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
				return text;
			}
		}

		public string Thickness
		{
			get
			{
				string text = string.Empty;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (Strings.Len(text) > 0)
						{
							text += "/";
						}
						text += cSection.GeometryData.Thickness.ValueAsString;
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return text;
			}
		}

		public CFluidElement TopFluidData => (CFluidElement)NewLateBinding.LateGet(NewLateBinding.LateGet(mSections[1], null, "fluidData", new object[0], null, null, null), null, "Alignment", new object[1] { CSection.eAlignment.eaTop }, null, null, null);

		public CFluidElement BottomFluidData => (CFluidElement)NewLateBinding.LateGet(NewLateBinding.LateGet(mSections[mSections.Count], null, "fluidData", new object[0], null, null, null), null, "Alignment", new object[1] { CSection.eAlignment.eaBottom }, null, null, null);

		public CFluidResultElement TopFluidResult => (CFluidResultElement)NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSections[1], null, "CalculatedResult", new object[0], null, null, null), null, "ResCase", new object[1] { CSection.eCase.ecDesign }, null, null, null), null, "Alignment", new object[1] { CSection.eAlignment.eaTop }, null, null, null);

		public CFluidResultElement BottomFluidResult => (CFluidResultElement)NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSections[mSections.Count], null, "CalculatedResult", new object[0], null, null, null), null, "ResCase", new object[1] { CSection.eCase.ecDesign }, null, null, null), null, "Alignment", new object[1] { CSection.eAlignment.eaBottom }, null, null, null);

		public CBed()
		{
			mSections = new Collection();
		}

		protected override void Finalize()
		{
			mSections = null;
			base.Finalize();
		}

		public void Add(CSection aSection)
		{
			mSections.Add(aSection, aSection.SectionId);
		}

		public void Remove(CSection aSection)
		{
			mSections.Remove(aSection.SectionId);
		}

		public CSection GetChild(short aIndex)
		{
			return (CSection)mSections[aIndex];
		}
	}
}
