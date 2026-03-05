using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CGeomertyClipboard : ISerializable
	{
		private Collection mPackingGeometries;

		private Collection mTrayGeometries;

		public bool Add(IGeometry aGeometry)
		{
			if (aGeometry is CPackingGeometry)
			{
				AddPackingGeometry((CPackingGeometry)aGeometry);
				return true;
			}
			if (aGeometry is CTrayGeometry)
			{
				AddTrayGeometry((CTrayGeometry)aGeometry);
				return true;
			}
			return false;
		}

		private bool AddPackingGeometry(CPackingGeometry aPackingGeometry)
		{
			if (!mPackingGeometries.Contains(aPackingGeometry.GeometryId))
			{
				mPackingGeometries.Add(aPackingGeometry, aPackingGeometry.GeometryId);
				return true;
			}
			return false;
		}

		private bool AddTrayGeometry(CTrayGeometry aTrayGeometry)
		{
			if (!mTrayGeometries.Contains(aTrayGeometry.GeometryId))
			{
				mTrayGeometries.Add(aTrayGeometry, aTrayGeometry.GeometryId);
				return true;
			}
			return false;
		}

		public IGeometry Remove(string aKey)
		{
			IGeometry geometry = RemovePackingGeometry(aKey);
			if (geometry == null)
			{
				geometry = RemoveTrayGeometry(aKey);
			}
			return geometry;
		}

		public void Clear()
		{
			mPackingGeometries.Clear();
			mTrayGeometries.Clear();
		}

		private CPackingGeometry RemovePackingGeometry(string aKey)
		{
			CPackingGeometry result;
			if (mPackingGeometries.Contains(aKey))
			{
				result = (CPackingGeometry)mPackingGeometries[aKey];
				mPackingGeometries.Remove(aKey);
			}
			else
			{
				result = null;
			}
			return result;
		}

		private CTrayGeometry RemoveTrayGeometry(string aKey)
		{
			CTrayGeometry result;
			if (mTrayGeometries.Contains(aKey))
			{
				result = (CTrayGeometry)mTrayGeometries[aKey];
				mTrayGeometries.Remove(aKey);
			}
			else
			{
				result = null;
			}
			return result;
		}

		public Collection GetPackingGeometries()
		{
			return mPackingGeometries;
		}

		public Collection GetTrayGeometries()
		{
			return mTrayGeometries;
		}

		public CGeomertyClipboard()
		{
			mPackingGeometries = new Collection();
			mTrayGeometries = new Collection();
		}

		protected override void Finalize()
		{
			mPackingGeometries = null;
			mTrayGeometries = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadCollection("PackingGeometries", mPackingGeometries);
			cXmlSerializer.ReadCollection("TrayGeometries", mTrayGeometries);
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
			cXmlSerializer.WriteCollection("PackingGeometries", mPackingGeometries);
			cXmlSerializer.WriteCollection("TrayGeometries", mTrayGeometries);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
