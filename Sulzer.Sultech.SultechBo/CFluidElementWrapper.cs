using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechBo
{
	public class CFluidElementWrapper
	{
		private CFluidElement mFluidElement;

		private bool mIsValid;

		private string mReplacementString;

		public string ReplacementString => mReplacementString;

		public CFluidElement FluidElement => mFluidElement;

		public bool IsValid => mIsValid;

		public void Init(CFluidElement aFluidElement, string aIsValid, ref string aReplacementString = "")
		{
			mFluidElement = aFluidElement;
			mIsValid = Conversions.ToBoolean(aIsValid);
			if (Conversions.ToBoolean(aIsValid))
			{
				mReplacementString = string.Empty;
			}
			else
			{
				mReplacementString = aReplacementString;
			}
		}

		protected override void Finalize()
		{
			mFluidElement = null;
			base.Finalize();
		}
	}
}
