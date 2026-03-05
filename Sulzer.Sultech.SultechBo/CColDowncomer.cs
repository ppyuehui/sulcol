using System.Collections;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CColDowncomer : ISerializable, IEnumerable
	{
		private Collection mCol;

		public CDowncomer this[string aKey] => (CDowncomer)mCol[aKey];

		public bool Contains => mCol.Contains(aKey);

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

		public void Add(CDowncomer objNewMember, string sKey = "")
		{
			if (Strings.Len(sKey) == 0)
			{
				mCol.Add(objNewMember);
			}
			else
			{
				mCol.Add(objNewMember, sKey);
			}
		}

		public void SetItem(string aKey, CDowncomer aDowncomer)
		{
			mCol.Remove(aKey);
			mCol.Add(aDowncomer, aKey);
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

		public CColDowncomer()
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
