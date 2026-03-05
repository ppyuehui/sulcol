namespace Sulzer.Sultech.SultechBo
{
	public class CMaterial
	{
		private short mTheId;

		private string mAisiDescription;

		private string mDinDescription;

		private CMaterialProvider.eMaterialMode mMode;

		public CMaterialProvider.eMaterialMode Mode
		{
			set
			{
				mMode = value;
			}
		}

		public string Description
		{
			get
			{
				string empty = string.Empty;
				if (aMode == CMaterialProvider.eMaterialMode.UNDEF)
				{
					aMode = mMode;
				}
				switch (aMode)
				{
				case CMaterialProvider.eMaterialMode.AISI:
					empty = mAisiDescription;
					break;
				case CMaterialProvider.eMaterialMode.DIN:
					empty = mDinDescription;
					break;
				}
				return empty;
			}
		}

		public short Id => mTheId;

		public void Init(short aId, string aAisiDescription, string aDinDescription)
		{
			mTheId = aId;
			mAisiDescription = aAisiDescription;
			mDinDescription = aDinDescription;
		}
	}
}
