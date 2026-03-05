using System;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class CPerformancDiagramParameters : IDisposable
	{
		private CValue mFrothBackup;

		private CValue mFlood;

		private CValue mWeeping;

		private CValue mDryDrop;

		private CValue mDCVelocity;

		private CValue mSpray;

		private CValue mClearLiquidBackup;

		private CValue mMaxDryDrop;

		private CValue mPressureDrop;

		private CValue mWeirLoading;

		private CValue mMinWeirLoading;

		private CValue mMaxDCVelocity;

		private bool disposedValue;

		public CValue FrothBackup => mFrothBackup;

		public CValue Flood => mFlood;

		public CValue Weeping => mWeeping;

		public CValue DryDrop => mDryDrop;

		public CValue DCVelocity => mDCVelocity;

		public CValue Spray => mSpray;

		public CValue ClearLiquidBackup => mClearLiquidBackup;

		public CValue MaxDryDrop => mMaxDryDrop;

		public CValue PressureDrop => mPressureDrop;

		public CValue WeirLoading => mWeirLoading;

		public CValue MinWeirLoading => mMinWeirLoading;

		public CValue MaxDCVelocity => mMaxDCVelocity;

		public void InitOnce(CTrayCase aTrayCase)
		{
			CTrayResultElement resultElement = aTrayCase.ResultElement;
			mFrothBackup.set_UnifiedValue(aForceThrough: false, resultElement.DCFrothBackupInPercent.ConstraintValueMax);
			mFlood.set_UnifiedValue(aForceThrough: false, resultElement.Flood.ConstraintValueMax);
			mDryDrop.set_UnifiedValue(aForceThrough: false, resultElement.DryDrop.ConstraintValueMin);
			mDCVelocity.set_UnifiedValue(aForceThrough: false, resultElement.DCVelocityInPercent.ConstraintValueMax);
			mSpray.set_UnifiedValue(aForceThrough: false, resultElement.SprayFactor.ConstraintValueMin);
			mClearLiquidBackup.US = 50.0;
			mMaxDryDrop.US = 16.0;
			mPressureDrop.set_UnifiedValue(aForceThrough: false, resultElement.PressureDrop.ConstraintValueMax);
			mWeirLoading.set_UnifiedValue(aForceThrough: false, resultElement.WeirLoading.ConstraintValueMax);
			mMinWeirLoading.set_UnifiedValue(aForceThrough: false, resultElement.WeirLoading.ConstraintValueMin);
			mMaxDCVelocity.set_UnifiedValue(aForceThrough: false, resultElement.DCVelocity.ConstraintValueMax);
			resultElement = null;
		}

		public void InitAlways(CTrayCase aTrayCase)
		{
		}

		private void ClassInitialize()
		{
			mFrothBackup = ValueFactory.CreatePercentValue(85.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "__", "__");
			mFlood = ValueFactory.CreatePercentValue(85.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "__", "__");
			mWeeping = ValueFactory.CreatePercentValue(0.9, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
			mDryDrop = ValueFactory.CreateDryDropH2OValue(0.45, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.000", "__", "__");
			mDCVelocity = ValueFactory.CreatePercentValue(80.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "__", "__");
			mSpray = ValueFactory.CreateDimensionlessValue(2.75, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
			mClearLiquidBackup = ValueFactory.CreatePercentValue(50.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "__", "__");
			mMaxDryDrop = ValueFactory.CreatePercentValue(16.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
			mWeirLoading = ValueFactory.CreateLoadingValue(13.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.0000", "__", "__");
			mMinWeirLoading = ValueFactory.CreateLoadingValue(0.6, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.00000", "__", "__");
			mPressureDrop = ValueFactory.CreatePressureValue(15.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.000", "__", "__");
			mMaxDCVelocity = ValueFactory.CreateVelocityValue(0.45, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00000", "__", "__");
		}

		public CPerformancDiagramParameters()
		{
			disposedValue = false;
			ClassInitialize();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				mFrothBackup = null;
				mFlood = null;
				mWeeping = null;
				mDryDrop = null;
				mDCVelocity = null;
				mSpray = null;
				mClearLiquidBackup = null;
				mMaxDryDrop = null;
				mWeirLoading = null;
				mMinWeirLoading = null;
				mPressureDrop = null;
				mMaxDCVelocity = null;
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}
	}
}
