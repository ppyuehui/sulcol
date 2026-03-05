using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CMaterialProvider : ISerializable
	{
		public enum eMaterialMode
		{
			DIN,
			AISI,
			UNDEF
		}

		public delegate void ModeChangedEventHandler(eMaterialMode aNewMode);

		private Collection mPackingMaterials;

		private int mPackingMaterialsCount;

		private Collection mInternalMaterials;

		private int mInternalMaterialsCount;

		private Collection mBeamMaterials;

		private int mBeamMaterialsCount;

		private eMaterialMode mMode;

		private ModeChangedEventHandler ModeChangedEvent;

		public eMaterialMode Mode
		{
			get
			{
				return mMode;
			}
			set
			{
				if (mMode == value)
				{
					return;
				}
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = mPackingMaterials.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CMaterial cMaterial = (CMaterial)enumerator.Current;
						cMaterial.Mode = value;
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
					enumerator2 = mInternalMaterials.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						CMaterial cMaterial = (CMaterial)enumerator2.Current;
						cMaterial.Mode = value;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = mBeamMaterials.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						CMaterial cMaterial = (CMaterial)enumerator3.Current;
						cMaterial.Mode = value;
					}
				}
				finally
				{
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				mMode = value;
				ModeChangedEvent?.Invoke(value);
			}
		}

		public CMaterial PackingMaterials
		{
			get
			{
				if (mPackingMaterials.Contains(aKey))
				{
					return (CMaterial)mPackingMaterials[aKey];
				}
				return (CMaterial)mPackingMaterials["Other..."];
			}
		}

		public int PackingMaterialsCount => mPackingMaterialsCount;

		public CMaterial InternalMaterials
		{
			get
			{
				if (mInternalMaterials.Contains(aKey))
				{
					return (CMaterial)mInternalMaterials[aKey];
				}
				return (CMaterial)mInternalMaterials["7"];
			}
		}

		public int InternalMaterialsCount => mInternalMaterialsCount;

		public CMaterial BeamMaterials
		{
			get
			{
				if (mBeamMaterials.Contains(aKey))
				{
					return (CMaterial)mBeamMaterials[aKey];
				}
				return (CMaterial)mBeamMaterials["NONE"];
			}
		}

		public Collection BeamMaterials => mBeamMaterials;

		public int BeamMaterialCount => mBeamMaterialsCount;

		public event ModeChangedEventHandler ModeChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ModeChangedEvent = (ModeChangedEventHandler)Delegate.Combine(ModeChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ModeChangedEvent = (ModeChangedEventHandler)Delegate.Remove(ModeChangedEvent, value);
			}
		}

		public static eMaterialMode GetMaterialMode(string aMode)
		{
			eMaterialMode eMaterialMode = default(eMaterialMode);
			short result = checked((short)eMaterialMode);
			bool num = short.TryParse(aMode, out result);
			eMaterialMode = (eMaterialMode)result;
			if (!num)
			{
				eMaterialMode = ((Operators.CompareString(aMode, "optMaterialDescriptionAISI", TextCompare: false) == 0) ? eMaterialMode.AISI : ((Operators.CompareString(aMode, "optMaterialDescriptionDIN", TextCompare: false) != 0) ? eMaterialMode.UNDEF : eMaterialMode.DIN));
			}
			return eMaterialMode;
		}

		private void AddMaterial(Collection aMaterialList, short aId, string aAisiDescription, string aDinDescription)
		{
			CMaterial cMaterial = new CMaterial();
			cMaterial.Init(aId, aAisiDescription, aDinDescription);
			aMaterialList.Add(cMaterial, aAisiDescription);
			if (Operators.CompareString(aAisiDescription, aDinDescription, TextCompare: false) != 0)
			{
				aMaterialList.Add(cMaterial, aDinDescription);
			}
			aMaterialList.Add(cMaterial, Conversions.ToString((int)aId));
		}

		private void Init()
		{
			AddMaterial(mInternalMaterials, 0, "410 S", "1.4000");
			AddMaterial(mInternalMaterials, 1, "304", "1.4301");
			AddMaterial(mInternalMaterials, 2, "316 L", "1.4404");
			AddMaterial(mInternalMaterials, 3, "904 L", "1.4539");
			AddMaterial(mInternalMaterials, 4, "Alloy C22", "2.4602");
			AddMaterial(mInternalMaterials, 5, "Aluminum", "3.0255");
			AddMaterial(mInternalMaterials, 6, "Carbon Steel", "1.0330");
			AddMaterial(mInternalMaterials, 7, "NONE", "NONE");
			AddMaterial(mInternalMaterials, 8, "GRP", "GRP");
			AddMaterial(mInternalMaterials, 9, "PFA", "PFA");
			AddMaterial(mInternalMaterials, 10, "PP", "PP");
			AddMaterial(mInternalMaterials, 11, "PVC", "PVC");
			AddMaterial(mInternalMaterials, 12, "PVDF", "PVDF");
			AddMaterial(mInternalMaterials, 13, "Graphite", "Graphite");
			AddMaterial(mInternalMaterials, 14, "321", "1.4541");
			AddMaterial(mInternalMaterials, 15, "316 Ti", "1.4571");
			AddMaterial(mInternalMaterials, 16, "Ceramic", "Ceramic");
			AddMaterial(mInternalMaterials, 17, "Titanium Gr. 1", "3.7025");
			AddMaterial(mInternalMaterials, 18, "1.4307", "1.4307");
			AddMaterial(mInternalMaterials, 19, "1.4435", "1.4435");
			AddMaterial(mInternalMaterials, 20, "317 L", "1.4439");
			AddMaterial(mInternalMaterials, 21, "Duplex", "1.4462");
			AddMaterial(mInternalMaterials, 22, "Monel", "2.4360");
			AddMaterial(mInternalMaterials, 23, "Alloy C276", "2.4819");
			AddMaterial(mInternalMaterials, 24, "Alloy 625", "2.4856");
			mInternalMaterialsCount = 25;
			AddMaterial(mBeamMaterials, 0, "NONE", "NONE");
			AddMaterial(mBeamMaterials, 1, "410 S", "1.4000");
			AddMaterial(mBeamMaterials, 2, "316 L", "1.4404");
			AddMaterial(mBeamMaterials, 3, "904 L", "1.4539");
			AddMaterial(mBeamMaterials, 4, "Carbon Steel", "1.0330");
			mBeamMaterialsCount = 5;
			AddMaterial(mPackingMaterials, 0, "Carbon Steel", "1.0330");
			AddMaterial(mPackingMaterials, 1, "410 S", "1.4000");
			AddMaterial(mPackingMaterials, 2, "430", "1.4016");
			AddMaterial(mPackingMaterials, 3, "304", "1.4301");
			AddMaterial(mPackingMaterials, 4, "304 L", "1.4306");
			AddMaterial(mPackingMaterials, 5, "316 L", "1.4404");
			AddMaterial(mPackingMaterials, 6, "1.4435", "1.4435");
			AddMaterial(mPackingMaterials, 7, "317 L", "1.4439");
			AddMaterial(mPackingMaterials, 8, "Duplex", "1.4462");
			AddMaterial(mPackingMaterials, 9, "409", "1.4512");
			AddMaterial(mPackingMaterials, 10, "1.4529", "1.4529");
			AddMaterial(mPackingMaterials, 11, "904 L", "1.4539");
			AddMaterial(mPackingMaterials, 12, "321", "1.4541");
			AddMaterial(mPackingMaterials, 13, "316 Ti", "1.4571");
			AddMaterial(mPackingMaterials, 14, "Copper", "2.0060");
			AddMaterial(mPackingMaterials, 15, "Brass", "2.0321");
			AddMaterial(mPackingMaterials, 16, "Monel", "2.4360");
			AddMaterial(mPackingMaterials, 17, "Alloy C22", "2.4602");
			AddMaterial(mPackingMaterials, 18, "Alloy C4", "2.4610");
			AddMaterial(mPackingMaterials, 19, "Alloy B2", "2.4617");
			AddMaterial(mPackingMaterials, 20, "Alloy C276", "2.4819");
			AddMaterial(mPackingMaterials, 21, "Aluminum", "3.0255");
			AddMaterial(mPackingMaterials, 22, "Titanium Gr. 1", "3.7025");
			AddMaterial(mPackingMaterials, 23, "PP", "PP");
			AddMaterial(mPackingMaterials, 24, "PVDF", "PVDF");
			AddMaterial(mPackingMaterials, 25, "PFA", "PFA");
			AddMaterial(mPackingMaterials, 26, "PP/PAN", "PP/PAN");
			AddMaterial(mPackingMaterials, 27, "Ceramic", "Ceramic");
			AddMaterial(mPackingMaterials, 28, "Graphite", "Graphite");
			AddMaterial(mPackingMaterials, 29, "Carbon Steel ", "1.0338");
			AddMaterial(mPackingMaterials, 30, "Other...", "Other...");
			AddMaterial(mPackingMaterials, 31, "304L", "1.4307");
			AddMaterial(mPackingMaterials, 32, "Alloy 625", "2.4856");
			mPackingMaterialsCount = 33;
		}

		private void ClassInitialize()
		{
			mPackingMaterials = new Collection();
			mInternalMaterials = new Collection();
			mBeamMaterials = new Collection();
			Init();
		}

		public CMaterialProvider()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mPackingMaterials = null;
			mInternalMaterials = null;
			mBeamMaterials = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			Mode = (eMaterialMode)Conversions.ToInteger(cXmlSerializer.ReadField("Mode"));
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
			cXmlSerializer.WriteField("Mode", mMode);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
