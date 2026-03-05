using System.Collections;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CColTrayPanelResultElement : ISerializable, IEnumerable
	{
		private Collection mCol;

		public CTrayPanelResultElement this[string aKey] => (CTrayPanelResultElement)mCol[aKey];

		public CTrayPanelResultElement this[int aIndex] => (CTrayPanelResultElement)mCol[aIndex];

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

		public void Serialize(CXmlSerializer aXmlSerializer)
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

		public void Add(CTrayPanelResultElement objNewMember, string sKey = "")
		{
			if (Strings.Len(sKey) == 0)
			{
				mCol.Add(objNewMember);
				return;
			}
			objNewMember.Identifier = sKey;
			mCol.Add(objNewMember, sKey);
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

		public CColTrayPanelResultElement()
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
