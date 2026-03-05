using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Import_Export
{
	public class CPro2FluidElements
	{
		private CFluidElement mFluidElementVTLF;

		private CFluidElement mFluidElementVFLT;

		public CFluidElement FluidElementVTLF => mFluidElementVTLF;

		public CFluidElement FluidElementVFLT => mFluidElementVFLT;

		public void Init(CFluidElement aFluidElementVTLF, CFluidElement aFluidElementVFLT)
		{
			if (aFluidElementVFLT != null)
			{
				mFluidElementVFLT = aFluidElementVFLT;
			}
			else
			{
				mFluidElementVFLT = aFluidElementVTLF;
			}
			if (aFluidElementVTLF != null)
			{
				mFluidElementVTLF = aFluidElementVTLF;
			}
			else
			{
				mFluidElementVTLF = aFluidElementVFLT;
			}
		}
	}
}
