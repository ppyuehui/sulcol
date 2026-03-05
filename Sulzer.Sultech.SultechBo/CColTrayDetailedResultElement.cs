using System.Collections;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CColTrayDetailedResultElement : ISerializable, IEnumerable
	{
		private Collection mCol;

		public CTrayDetailedResultElement this[string aKey] => (CTrayDetailedResultElement)mCol[aKey];

		public CTrayDetailedResultElement this[int aIndex] => (CTrayDetailedResultElement)mCol[aIndex];

		public int Count => mCol.Count;

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mCol = new Collection();
			cXmlSerializer.ReadCollection("Col", mCol);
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
			cXmlSerializer.WriteCollection("Col", mCol);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Add(CTrayDetailedResultElement objMember, string sKey = "")
		{
			if (Strings.Len(sKey) == 0)
			{
				mCol.Add(objMember);
				return;
			}
			objMember.Identifier = sKey;
			mCol.Add(objMember, sKey);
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

		public void Remove(string aKey)
		{
			mCol.Remove(aKey);
		}

		public CColTrayDetailedResultElement()
		{
			mCol = new Collection();
		}

		protected override void Finalize()
		{
			mCol = null;
			base.Finalize();
		}
	}
}
