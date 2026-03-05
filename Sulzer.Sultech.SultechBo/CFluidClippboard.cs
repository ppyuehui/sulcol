using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFluidClippboard : ISerializable
	{
		private Collection mFluids;

		public bool Add(CFluidData aFluid)
		{
			if (!mFluids.Contains(aFluid.FluidId))
			{
				mFluids.Add(aFluid, aFluid.FluidId);
				return true;
			}
			return false;
		}

		public CFluidData Remove(string aKey)
		{
			CFluidData result;
			if (mFluids.Contains(aKey))
			{
				result = (CFluidData)mFluids[aKey];
				mFluids.Remove(aKey);
			}
			else
			{
				result = null;
			}
			return result;
		}

		public void Clear()
		{
			mFluids.Clear();
		}

		public Collection GetFluids()
		{
			return mFluids;
		}

		public CFluidClippboard()
		{
			mFluids = new Collection();
		}

		protected override void Finalize()
		{
			mFluids = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.ReadCollection("Fluids", mFluids);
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
			cXmlSerializer.WriteCollection("Fluids", mFluids);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
