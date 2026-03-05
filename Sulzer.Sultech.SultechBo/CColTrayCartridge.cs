using System;
using System.Collections;
using Microsoft.VisualBasic;

namespace Sulzer.Sultech.SultechBo
{
	public class CColTrayCartridge : IEnumerable
	{
		private Collection mCol;

		public CTrayCartridge this[string aKey] => (CTrayCartridge)mCol[aKey];

		public CTrayCartridge this[int aIndex] => (CTrayCartridge)mCol[aIndex];

		public int Count => mCol.Count;

		public void Add(CTrayCartridge anElement, string sKey = "")
		{
			if (Strings.Len(sKey) == 0)
			{
				mCol.Add(anElement);
			}
			else
			{
				mCol.Add(anElement, sKey);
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

		public void Remove(string aKey)
		{
			mCol.Remove(aKey);
		}

		public short FindIndex(double aDiameter, double aRange = 0.0)
		{
			short result = -1;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mCol.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCartridge cTrayCartridge = (CTrayCartridge)enumerator.Current;
					CTrayCartridge cTrayCartridge2 = cTrayCartridge;
					if ((aDiameter >= cTrayCartridge2.DiameterMin.US - aRange) & (aDiameter <= cTrayCartridge2.DiameterMax.US + aRange))
					{
						return cTrayCartridge2.Index;
					}
					cTrayCartridge2 = null;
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

		public CColTrayCartridge()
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
