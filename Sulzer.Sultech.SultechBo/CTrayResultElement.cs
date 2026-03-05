using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayResultElement : ISerializable
	{
		private CValue mFlowParameter;

		private CValue mUsefulCapacity;

		private CValue mFlood;

		private CValue mSystemlimit;

		private CValue mWeirLoading;

		private CValue mDryDrop;

		private CValue mDryDropHotLiquid;

		private CValue mPressureDrop;

		private CValue mOpenArea;

		private CValue mDistributionRatio;

		private CValue mDCFrothBackup;

		private CValue mDCFrothBackupInPercent;

		private CValue mDCHeadLoss;

		private CValue mDCVelocityInPercent;

		private CValue mDCVelocity;

		private CValue mDCVelocityOldInPercent;

		private CValue mBiggerDCVelocityInPercent;

		private CValue mSmallerDCVelocityInPercent;

		private CValue mDCClearLiquid;

		private CValue mDCClearLiquidPercent;

		private CValue mVSFProVSFMin;

		private CValue mMinFlowPath;

		private CValue mStability;

		private CValue mHF_PerTSRatioInPercent;

		private CValue mSprayFactor;

		private CValue mWeeping;

		private CTrayDetailedResult mDetailedResult;

		private CValue mCrestOverWeir;

		private CValue mEntrainmentFri;

		private CValue mEntrainmentEv518;

		private CValue mSieveVibrationFactor;

		private CValue mAerationFactor;

		private CValue mGasHeadPressureDrop;

		private CValue mHoldUp;

		private CValue mResidenceTime;

		private CValue mDeckHoldUp;

		private CValue mHydrostaticHead;

		private CValue mFRIFlood;

		private CValue mTR138Flood;

		private CValue mGlitschFlood;

		private CValue mShellFlood;

		private CValue mLimitFlood;

		private CValue mDryDropOld;

		private CValue mDryDropOldHotLiquid;

		private CValue mDCMaxGlitschVelocity;

		private CValue mDCAerationFactor;

		private CValue mDCExitFrothDensity;

		private CValue mSideDCExitFrothDensity;

		private CValue mCenterDCExitFrothDensity;

		private CValue mOffCenterDCExitFrothDensity;

		private CValue mDCExitVelocity;

		private CValue mDCMaxResTime;

		private CValue mDCHoldup;

		private CValue mChokingFloodPercent;

		private CValue mCapacityFactorBasedOnTowerArea;

		private CValue mCapacityFactorBasedOnFreeArea;

		private CValue mCapacityFactorBasedOnBubblingArea;

		private CValue mClearLiquidHeight;

		private CValue mFractionThroughHoles;

		public CValue CapacityFactorBasedOnFreeArea => mCapacityFactorBasedOnFreeArea;

		public CValue CapacityFactorBasedOnTowerArea => mCapacityFactorBasedOnTowerArea;

		public CValue CapacityFactorBasedOnBubblingArea => mCapacityFactorBasedOnBubblingArea;

		public CValue HydrostaticHead => mHydrostaticHead;

		public CValue ClearLiquidHeight => mClearLiquidHeight;

		public CValue CrestOverWeir => mCrestOverWeir;

		public CValue EntrainmentFri => mEntrainmentFri;

		public CValue EntrainmentEv518 => mEntrainmentEv518;

		public CValue SieveVibrationFactor => mSieveVibrationFactor;

		public CValue AerationFactor => mAerationFactor;

		public CValue GasHeadPressureDrop => mGasHeadPressureDrop;

		public CValue HoldUp => mHoldUp;

		public CValue ResidenceTime => mResidenceTime;

		public CValue DeckHoldUp => mDeckHoldUp;

		public CValue FractionThroughHoles => mFractionThroughHoles;

		public CValue FRIFlood => mFRIFlood;

		public CValue DryDropOld => mDryDropOld;

		public CValue DryDropOldHotLiquid => mDryDropOldHotLiquid;

		public CValue TR138Flood => mTR138Flood;

		public CValue GlitschFlood => mGlitschFlood;

		public CValue ShellFlood => mShellFlood;

		public CValue LimitFlood => mLimitFlood;

		public CValue DCMaxGlitschVelocity => mDCMaxGlitschVelocity;

		public CValue DCAerationFactor => mDCAerationFactor;

		public CValue DCExitFrothDensity => mDCExitFrothDensity;

		public CValue SideDCExitFrothDensity => mSideDCExitFrothDensity;

		public CValue CenterDCExitFrothDensity => mCenterDCExitFrothDensity;

		public CValue OffCenterDCExitFrothDensity => mOffCenterDCExitFrothDensity;

		public CValue DCExitVelocity => mDCExitVelocity;

		public CValue DCMaxResTime => mDCMaxResTime;

		public CValue DCHoldup => mDCHoldup;

		public CValue DCClearLiquidPercent => mDCClearLiquidPercent;

		public CValue DCClearLiquid => mDCClearLiquid;

		public CTrayDetailedResult DetailedResult => mDetailedResult;

		public CValue Weeping => mWeeping;

		public CValue SprayFactor => mSprayFactor;

		public CValue HF_PerTSRatioInPercent => mHF_PerTSRatioInPercent;

		public CValue Stability => mStability;

		public CValue MinFlowPath => mMinFlowPath;

		public CValue VSFProVSFMin => mVSFProVSFMin;

		public CValue DCVelocityOldInPercent => mDCVelocityOldInPercent;

		public CValue DCVelocity => mDCVelocity;

		public CValue DCVelocityInPercent => mDCVelocityInPercent;

		public CValue BiggerDCVelocityInPercent => mBiggerDCVelocityInPercent;

		public CValue SmallerDCVelocityInPercent => mSmallerDCVelocityInPercent;

		public CValue DCHeadLoss => mDCHeadLoss;

		public CValue DCFrothBackup => mDCFrothBackup;

		public CValue DCFrothBackupInPercent => mDCFrothBackupInPercent;

		public CValue DistributionRatio => mDistributionRatio;

		public CValue openArea => mOpenArea;

		public CValue PressureDrop => mPressureDrop;

		public CValue DryDrop => mDryDrop;

		public CValue DryDropHotLiquid => mDryDropHotLiquid;

		public CValue WeirLoading => mWeirLoading;

		public CValue Systemlimit => mSystemlimit;

		public CValue Flood => mFlood;

		public CValue UsefulCapacity => mUsefulCapacity;

		public CValue FlowParameter => mFlowParameter;

		public CValue PercentChokingFlood => mChokingFloodPercent;

		public CTrayResultElement()
		{
			mFlowParameter = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "Flow Parameter__", "Flow Parameter__");
			mUsefulCapacity = ValueFactory.CreatePercentValue(0.0, 10.0, 95.0, "#0.0", "#0.0", "Useful Capacity (L/V=c)__", "Useful Capacity (L/V=c)__");
			CValue cValue = mUsefulCapacity;
			cValue.Max_Warning_Message = "Useful Capacity too high";
			cValue.set_Max_Warning_Response((short)1, "Increase Bubbling Area");
			cValue.set_Max_Warning_Response((short)2, string.Empty);
			cValue.set_Max_Warning_Response((short)3, string.Empty);
			cValue.Min_Warning_Message = "Useful Capacity too low";
			cValue.set_Min_Warning_Response((short)1, "Tray is extremely underloaded");
			cValue.set_Min_Warning_Response((short)2, string.Empty);
			cValue.set_Min_Warning_Response((short)3, string.Empty);
			cValue = null;
			mFlood = ValueFactory.CreatePercentValue(0.0, 10.0, 85.0, "#0", "#0", "Flood (L=c)__", "Flood (L=c)__");
			CValue cValue2 = mFlood;
			cValue2.Max_Warning_Message = "Jet Flood too high";
			cValue2.set_Max_Warning_Response((short)1, "Increase Bubbling Area");
			cValue2.set_Max_Warning_Response((short)2, string.Empty);
			cValue2.set_Max_Warning_Response((short)3, string.Empty);
			cValue2.Min_Warning_Message = "Jet Flood too low";
			cValue2.set_Min_Warning_Response((short)1, "Tray is extremely underloaded");
			cValue2.set_Min_Warning_Response((short)2, string.Empty);
			cValue2.set_Min_Warning_Response((short)3, string.Empty);
			cValue2 = null;
			mSystemlimit = ValueFactory.CreatePercentValue(0.0, 0.0, 90.0, "fixed", "fixed", "System Limit__", "System Limit__");
			CValue cValue3 = mSystemlimit;
			cValue3.Max_Warning_Message = "System Limit too high";
			cValue3.set_Max_Warning_Response((short)1, "Increase Tower Area");
			cValue3.set_Max_Warning_Response((short)2, string.Empty);
			cValue3.set_Max_Warning_Response((short)3, string.Empty);
			cValue3.Min_Warning_Message = string.Empty;
			cValue3.set_Min_Warning_Response((short)1, string.Empty);
			cValue3.set_Min_Warning_Response((short)2, string.Empty);
			cValue3.set_Min_Warning_Response((short)3, string.Empty);
			cValue3 = null;
			mWeirLoading = ValueFactory.CreateLoadingValue(0.0, 0.6, 13.0, "fixed", "fixed", "Weir Loading__", "Weir Loading__");
			CValue cValue4 = mWeirLoading;
			cValue4.Max_Warning_Message = "Weir Loading to too high";
			cValue4.set_Max_Warning_Response((short)1, "Increase DC Top Width");
			cValue4.set_Max_Warning_Response((short)2, "Increase number of liquid passes");
			cValue4.set_Max_Warning_Response((short)3, string.Empty);
			cValue4.Min_Warning_Message = "Weir Loading too low";
			cValue4.set_Min_Warning_Response((short)1, "Consider Picket Fence Weirs");
			cValue4.set_Min_Warning_Response((short)2, string.Empty);
			cValue4.set_Min_Warning_Response((short)3, string.Empty);
			cValue4 = null;
			mDryDrop = ValueFactory.CreateDryDropValue(0.0, 0.3, Limit.CALCULATED, "fixed", "fixed", "DryDrop__", "DryDrop__");
			CValue cValue5 = mDryDrop;
			cValue5.Max_Warning_Message = "Dry Drop too high";
			cValue5.set_Max_Warning_Response((short)1, "Increase Open Area or Valve Lift");
			cValue5.set_Max_Warning_Response((short)2, string.Empty);
			cValue5.set_Max_Warning_Response((short)3, string.Empty);
			cValue5.Min_Warning_Message = "Dry Drop too low";
			cValue5.set_Min_Warning_Response((short)1, "Decrease Open Area or Valve Lift");
			cValue5.set_Min_Warning_Response((short)2, string.Empty);
			cValue5.set_Min_Warning_Response((short)3, string.Empty);
			cValue5 = null;
			mDryDropHotLiquid = ValueFactory.CreateDryDropHotLiquidValue(0.0, Limit.CALCULATED, Limit.CALCULATED, "fixed", "fixed", "DryDrop__", "DryDrop__");
			mPressureDrop = ValueFactory.CreatePressureValue(0.0, 0.0, 15.0, "fixed", "fixed", "Pressure Drop__", "Pressure Drop__");
			CValue cValue6 = mPressureDrop;
			cValue6.Max_Warning_Message = "Pressure Drop too high";
			cValue6.set_Max_Warning_Response((short)1, "Increase Open Area or Valve Lift");
			cValue6.set_Max_Warning_Response((short)2, "Decrease Weir Height");
			cValue6.set_Max_Warning_Response((short)3, "Increase Active Area");
			cValue6.Min_Warning_Message = "Pressure Drop too low";
			cValue6.set_Min_Warning_Response((short)1, "Decrease Open Area or Valve Lift");
			cValue6.set_Min_Warning_Response((short)2, string.Empty);
			cValue6.set_Min_Warning_Response((short)3, string.Empty);
			cValue6 = null;
			mOpenArea = ValueFactory.CreatePercentValue(0.0, 0.0, 100.0, "fixed", "fixed", "Open Area__", "Open Area__");
			mDistributionRatio = ValueFactory.CreatePercentValue(0.0, 1.0, 2.0, "fixed", "fixed", "Distribution Ratio__", "Distribution Ratio__");
			CValue cValue7 = mDistributionRatio;
			cValue7.Max_Warning_Message = "Distribution Ratio too high";
			cValue7.set_Max_Warning_Response((short)1, "Rebalance Multipass Design");
			cValue7.set_Max_Warning_Response((short)2, string.Empty);
			cValue7.set_Max_Warning_Response((short)3, string.Empty);
			cValue7.Min_Warning_Message = string.Empty;
			cValue7.set_Min_Warning_Response((short)1, string.Empty);
			cValue7.set_Min_Warning_Response((short)2, string.Empty);
			cValue7.set_Min_Warning_Response((short)3, string.Empty);
			cValue7 = null;
			mDCFrothBackupInPercent = ValueFactory.CreatePercentValue(0.0, 5.0, 90.0, "#0", "#0", "D.C. Froth Backup__", "D.C. Froth Backup__");
			CValue cValue8 = mDCFrothBackupInPercent;
			cValue8.Max_Warning_Message = "Froth Backup too high";
			cValue8.set_Max_Warning_Response((short)1, "Increase Tray Spacing");
			cValue8.set_Max_Warning_Response((short)2, "Decrase DC Head Loss");
			cValue8.set_Max_Warning_Response((short)3, "Reduce Tray Pressure Drop");
			cValue8.Min_Warning_Message = "Froth Backup too low";
			cValue8.set_Min_Warning_Response((short)1, "Increase DC Head Loss");
			cValue8.set_Min_Warning_Response((short)2, "Increase Weir Height");
			cValue8.set_Min_Warning_Response((short)3, "Use an Inlet Weir");
			cValue8 = null;
			mDCHeadLoss = ValueFactory.CreateLengthValue(0.0, Limit.CALCULATED, 1.5, "fixed", "fixed", "D.C. Head Loss__", "D.C. Head Loss__");
			CValue cValue9 = mDCHeadLoss;
			cValue9.Max_Warning_Message = "DC Head Loss too high";
			cValue9.set_Max_Warning_Response((short)1, "Increase DC Clearance or Spout Area");
			cValue9.set_Max_Warning_Response((short)2, string.Empty);
			cValue9.set_Max_Warning_Response((short)3, string.Empty);
			cValue9.Min_Warning_Message = "DC Head Loss too low";
			cValue9.set_Min_Warning_Response((short)1, "Decrease DC Clearance or Spout Area");
			cValue9.set_Min_Warning_Response((short)2, string.Empty);
			cValue9.set_Min_Warning_Response((short)3, string.Empty);
			cValue9 = null;
			mDCClearLiquid = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
			mDCClearLiquidPercent = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
			mDCVelocityInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 80.0, "#0", "#0", "D.C. Flood__", "D.C. Flood__");
			mBiggerDCVelocityInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 80.0, "#0", "#0", "D.C. Velocity__", "D.C. Velocity__");
			mSmallerDCVelocityInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 80.0, "#0", "#0", "D.C. Velocity__", "D.C. Velocity__");
			mDCVelocity = ValueFactory.CreateVelocityValue(0.0, 0.0, 0.45, "#0.000", "#0.000", "D.C. Velocity__", "D.C. Velocity__");
			CValue cValue10 = mDCVelocity;
			cValue10.Max_Warning_Message = "DC Velocity too high";
			cValue10.set_Max_Warning_Response((short)1, "Increase DC Width");
			cValue10.set_Max_Warning_Response((short)2, string.Empty);
			cValue10.set_Max_Warning_Response((short)3, string.Empty);
			cValue10.Min_Warning_Message = string.Empty;
			cValue10.set_Min_Warning_Response((short)1, string.Empty);
			cValue10.set_Min_Warning_Response((short)2, string.Empty);
			cValue10.set_Min_Warning_Response((short)3, string.Empty);
			cValue10 = null;
			mDCVelocityOldInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 80.0, "#0", "#0", "D.C. Velocity (old)__", "D.C. Velocity (old)__");
			mVSFProVSFMin = ValueFactory.CreateDimensionlessValue(0.0, Limit.CALCULATED, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "VSF/VSF Min__", "VSF/VSF Min__");
			CValue cValue11 = mVSFProVSFMin;
			cValue11.Max_Warning_Message = string.Empty;
			cValue11.set_Max_Warning_Response((short)1, string.Empty);
			cValue11.set_Max_Warning_Response((short)2, string.Empty);
			cValue11.set_Max_Warning_Response((short)3, string.Empty);
			cValue11.Min_Warning_Message = "VSF/VSFmin too low";
			cValue11.set_Min_Warning_Response((short)1, "Decrease Open Area");
			cValue11.set_Min_Warning_Response((short)2, string.Empty);
			cValue11.set_Min_Warning_Response((short)3, string.Empty);
			cValue11 = null;
			mMinFlowPath = ValueFactory.CreateLengthValue(0.0, Limit.CALCULATED, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Flow Path Length__", "Flow Path Length__");
			CValue cValue12 = mMinFlowPath;
			cValue12.Max_Warning_Message = string.Empty;
			cValue12.set_Max_Warning_Response((short)1, string.Empty);
			cValue12.set_Max_Warning_Response((short)2, string.Empty);
			cValue12.set_Max_Warning_Response((short)3, string.Empty);
			cValue12.Min_Warning_Message = "Flow Path Length too low";
			cValue12.set_Min_Warning_Response((short)1, "Reduce Downcomer Width");
			cValue12.set_Min_Warning_Response((short)2, "Reduce Number of Tray Passes");
			cValue12.set_Min_Warning_Response((short)3, string.Empty);
			cValue12 = null;
			mStability = ValueFactory.CreateDimensionlessValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Stability__", "Stability__");
			CValue cValue13 = mStability;
			cValue13.Max_Warning_Message = string.Empty;
			cValue13.set_Max_Warning_Response((short)1, string.Empty);
			cValue13.set_Max_Warning_Response((short)2, string.Empty);
			cValue13.set_Max_Warning_Response((short)3, string.Empty);
			cValue13.Min_Warning_Message = "Stability Factor too low";
			cValue13.set_Min_Warning_Response((short)1, "Decrease Open Area");
			cValue13.set_Min_Warning_Response((short)2, string.Empty);
			cValue13.set_Min_Warning_Response((short)3, string.Empty);
			cValue13 = null;
			mHF_PerTSRatioInPercent = ValueFactory.CreatePercentValue(0.0, 5.0, 90.0, "#0.0", "#0.0", "HF/TS Ratio__", "HF/TS Ratio__");
			CValue cValue14 = mHF_PerTSRatioInPercent;
			cValue14.Max_Warning_Message = "Froth Height/Tray Spacing too high";
			cValue14.set_Max_Warning_Response((short)1, "Decrease Weir Loading");
			cValue14.set_Max_Warning_Response((short)2, "Increase Tray Spacing");
			cValue14.set_Max_Warning_Response((short)3, "Reduce Weir Height");
			cValue14.Min_Warning_Message = "Deck Froth height too low";
			cValue14.set_Min_Warning_Response((short)1, "Increase Weir Height");
			cValue14.set_Min_Warning_Response((short)2, string.Empty);
			cValue14.set_Min_Warning_Response((short)3, string.Empty);
			cValue14 = null;
			mSprayFactor = ValueFactory.CreateDimensionlessValue(0.0, 2.78, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Spray Factor__", "Spray Factor__");
			CValue cValue15 = mSprayFactor;
			cValue15.Max_Warning_Message = "A";
			cValue15.set_Max_Warning_Response((short)1, string.Empty);
			cValue15.set_Max_Warning_Response((short)2, string.Empty);
			cValue15.set_Max_Warning_Response((short)3, string.Empty);
			cValue15.Min_Warning_Message = "Spray Factor too low";
			cValue15.set_Min_Warning_Response((short)1, "Add Picket Fence Weirs");
			cValue15.set_Min_Warning_Response((short)2, "Increase Weir Height");
			cValue15.set_Min_Warning_Response((short)3, "Reduce opening size");
			cValue15 = null;
			mWeeping = ValueFactory.CreatePercentValue(0.0, Limit.CALCULATED, Limit.CALCULATED, "#0.00", "#0.00", "Weeping__", "Weeping__");
			CValue cValue16 = mWeeping;
			cValue16.Max_Warning_Message = "Weeping too high";
			cValue16.set_Max_Warning_Response((short)1, "Decrease Open Area");
			cValue16.set_Max_Warning_Response((short)2, string.Empty);
			cValue16.set_Max_Warning_Response((short)3, string.Empty);
			cValue16.Min_Warning_Message = string.Empty;
			cValue16.set_Min_Warning_Response((short)1, string.Empty);
			cValue16.set_Min_Warning_Response((short)2, string.Empty);
			cValue16.set_Min_Warning_Response((short)3, string.Empty);
			cValue16 = null;
			mCrestOverWeir = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mEntrainmentFri = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mEntrainmentEv518 = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mSieveVibrationFactor = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mAerationFactor = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", string.Empty, string.Empty);
			mGasHeadPressureDrop = ValueFactory.CreatePressureValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mHoldUp = ValueFactory.CreateHoldupValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mResidenceTime = ValueFactory.CreateTimeValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", string.Empty, string.Empty);
			mDeckHoldUp = ValueFactory.CreateHoldupValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCFrothBackup = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0", string.Empty, string.Empty);
			mHydrostaticHead = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.0", string.Empty, string.Empty);
			mFRIFlood = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", string.Empty, string.Empty);
			mTR138Flood = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", string.Empty, string.Empty);
			mGlitschFlood = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", string.Empty, string.Empty);
			mShellFlood = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mLimitFlood = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mChokingFloodPercent = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Perc Choking Flood__", "Perc Choking Flood__");
			mDryDropOldHotLiquid = ValueFactory.CreateDryDropHotLiquidValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDryDropOld = ValueFactory.CreateDryDropValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCMaxGlitschVelocity = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCAerationFactor = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", string.Empty, string.Empty);
			mDCExitFrothDensity = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mSideDCExitFrothDensity = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mCenterDCExitFrothDensity = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mOffCenterDCExitFrothDensity = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCExitVelocity = ValueFactory.CreateVelocityValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCMaxResTime = ValueFactory.CreateTimeValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mDCHoldup = ValueFactory.CreateHoldupValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", string.Empty, string.Empty);
			mCapacityFactorBasedOnFreeArea = ValueFactory.CreateVelocityValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", string.Empty, string.Empty);
			mCapacityFactorBasedOnBubblingArea = ValueFactory.CreateVelocityValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", string.Empty, string.Empty);
			mCapacityFactorBasedOnTowerArea = ValueFactory.CreateVelocityValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", string.Empty, string.Empty);
			mClearLiquidHeight = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Clear liquid height__", "Clear liquid height__");
			mFractionThroughHoles = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 1.0, "#0.000", "#0.000", "Fraction through holes__", "Fraction through holes__");
			mDetailedResult = new CTrayDetailedResult();
		}

		protected override void Finalize()
		{
			ClassExtensions.DisposeIfNotNothing(mFlowParameter);
			mFlowParameter = null;
			ClassExtensions.DisposeIfNotNothing(mUsefulCapacity);
			mUsefulCapacity = null;
			ClassExtensions.DisposeIfNotNothing(mFlood);
			mFlood = null;
			ClassExtensions.DisposeIfNotNothing(mSystemlimit);
			mSystemlimit = null;
			ClassExtensions.DisposeIfNotNothing(mWeirLoading);
			mWeirLoading = null;
			ClassExtensions.DisposeIfNotNothing(mDryDrop);
			mDryDrop = null;
			ClassExtensions.DisposeIfNotNothing(mDryDropHotLiquid);
			mDryDropHotLiquid = null;
			ClassExtensions.DisposeIfNotNothing(mPressureDrop);
			mPressureDrop = null;
			ClassExtensions.DisposeIfNotNothing(mOpenArea);
			mOpenArea = null;
			ClassExtensions.DisposeIfNotNothing(mDistributionRatio);
			mDistributionRatio = null;
			ClassExtensions.DisposeIfNotNothing(mDCFrothBackup);
			mDCFrothBackup = null;
			ClassExtensions.DisposeIfNotNothing(mDCFrothBackupInPercent);
			mDCFrothBackupInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mDCHeadLoss);
			mDCHeadLoss = null;
			ClassExtensions.DisposeIfNotNothing(mDCVelocityInPercent);
			mDCVelocityInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mDCVelocity);
			mDCVelocity = null;
			ClassExtensions.DisposeIfNotNothing(mDCVelocityOldInPercent);
			mDCVelocityOldInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mBiggerDCVelocityInPercent);
			mBiggerDCVelocityInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mSmallerDCVelocityInPercent);
			mSmallerDCVelocityInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mDCClearLiquid);
			mDCClearLiquid = null;
			ClassExtensions.DisposeIfNotNothing(mDCClearLiquidPercent);
			mDCClearLiquidPercent = null;
			ClassExtensions.DisposeIfNotNothing(mVSFProVSFMin);
			mVSFProVSFMin = null;
			ClassExtensions.DisposeIfNotNothing(mMinFlowPath);
			mMinFlowPath = null;
			ClassExtensions.DisposeIfNotNothing(mStability);
			mStability = null;
			ClassExtensions.DisposeIfNotNothing(mHF_PerTSRatioInPercent);
			mHF_PerTSRatioInPercent = null;
			ClassExtensions.DisposeIfNotNothing(mSprayFactor);
			mSprayFactor = null;
			ClassExtensions.DisposeIfNotNothing(mWeeping);
			mWeeping = null;
			mDetailedResult = null;
			ClassExtensions.DisposeIfNotNothing(mCrestOverWeir);
			mCrestOverWeir = null;
			ClassExtensions.DisposeIfNotNothing(mEntrainmentFri);
			mEntrainmentFri = null;
			ClassExtensions.DisposeIfNotNothing(mEntrainmentEv518);
			mEntrainmentEv518 = null;
			ClassExtensions.DisposeIfNotNothing(mSieveVibrationFactor);
			mSieveVibrationFactor = null;
			ClassExtensions.DisposeIfNotNothing(mAerationFactor);
			mAerationFactor = null;
			ClassExtensions.DisposeIfNotNothing(mGasHeadPressureDrop);
			mGasHeadPressureDrop = null;
			ClassExtensions.DisposeIfNotNothing(mHoldUp);
			mHoldUp = null;
			ClassExtensions.DisposeIfNotNothing(mResidenceTime);
			mResidenceTime = null;
			ClassExtensions.DisposeIfNotNothing(mDeckHoldUp);
			mDeckHoldUp = null;
			ClassExtensions.DisposeIfNotNothing(mHydrostaticHead);
			mHydrostaticHead = null;
			ClassExtensions.DisposeIfNotNothing(mFRIFlood);
			mFRIFlood = null;
			ClassExtensions.DisposeIfNotNothing(mTR138Flood);
			mTR138Flood = null;
			ClassExtensions.DisposeIfNotNothing(mGlitschFlood);
			mGlitschFlood = null;
			ClassExtensions.DisposeIfNotNothing(mShellFlood);
			mShellFlood = null;
			ClassExtensions.DisposeIfNotNothing(mLimitFlood);
			mLimitFlood = null;
			ClassExtensions.DisposeIfNotNothing(mDryDropOld);
			mDryDropOld = null;
			ClassExtensions.DisposeIfNotNothing(mDryDropOldHotLiquid);
			mDryDropOldHotLiquid = null;
			ClassExtensions.DisposeIfNotNothing(mDCMaxGlitschVelocity);
			mDCMaxGlitschVelocity = null;
			ClassExtensions.DisposeIfNotNothing(mDCAerationFactor);
			mDCAerationFactor = null;
			ClassExtensions.DisposeIfNotNothing(mDCExitFrothDensity);
			mDCExitFrothDensity = null;
			ClassExtensions.DisposeIfNotNothing(mSideDCExitFrothDensity);
			mSideDCExitFrothDensity = null;
			ClassExtensions.DisposeIfNotNothing(mCenterDCExitFrothDensity);
			mCenterDCExitFrothDensity = null;
			ClassExtensions.DisposeIfNotNothing(mOffCenterDCExitFrothDensity);
			mOffCenterDCExitFrothDensity = null;
			ClassExtensions.DisposeIfNotNothing(mDCExitVelocity);
			mDCExitVelocity = null;
			ClassExtensions.DisposeIfNotNothing(mDCMaxResTime);
			mDCMaxResTime = null;
			ClassExtensions.DisposeIfNotNothing(mDCHoldup);
			mDCHoldup = null;
			ClassExtensions.DisposeIfNotNothing(mChokingFloodPercent);
			mChokingFloodPercent = null;
			ClassExtensions.DisposeIfNotNothing(mCapacityFactorBasedOnFreeArea);
			mCapacityFactorBasedOnFreeArea = null;
			ClassExtensions.DisposeIfNotNothing(mCapacityFactorBasedOnBubblingArea);
			mCapacityFactorBasedOnBubblingArea = null;
			ClassExtensions.DisposeIfNotNothing(mCapacityFactorBasedOnTowerArea);
			mCapacityFactorBasedOnTowerArea = null;
			ClassExtensions.DisposeIfNotNothing(mClearLiquidHeight);
			mClearLiquidHeight = null;
			ClassExtensions.DisposeIfNotNothing(mFractionThroughHoles);
			mFractionThroughHoles = null;
			base.Finalize();
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mUsefulCapacity);
			collection.Add(mFlowParameter);
			collection.Add(mFlood);
			collection.Add(mSystemlimit);
			collection.Add(mWeirLoading);
			collection.Add(mDryDrop);
			collection.Add(mDryDropHotLiquid);
			collection.Add(mPressureDrop);
			collection.Add(mOpenArea);
			collection.Add(mDistributionRatio);
			collection.Add(mDCFrothBackup);
			collection.Add(mDCHeadLoss);
			collection.Add(mDCVelocityInPercent);
			collection.Add(mBiggerDCVelocityInPercent);
			collection.Add(mSmallerDCVelocityInPercent);
			collection.Add(mDCVelocity);
			collection.Add(mDCVelocityOldInPercent);
			collection.Add(mVSFProVSFMin);
			collection.Add(mMinFlowPath);
			collection.Add(mStability);
			collection.Add(mHF_PerTSRatioInPercent);
			collection.Add(mSprayFactor);
			collection.Add(mWeeping);
			collection.Add(mDCClearLiquid);
			collection.Add(mDCClearLiquidPercent);
			collection.Add(mCrestOverWeir);
			collection.Add(mEntrainmentFri);
			collection.Add(mEntrainmentEv518);
			collection.Add(mSieveVibrationFactor);
			collection.Add(mAerationFactor);
			collection.Add(mGasHeadPressureDrop);
			collection.Add(mHoldUp);
			collection.Add(mResidenceTime);
			collection.Add(mDeckHoldUp);
			collection.Add(mHydrostaticHead);
			collection.Add(mFRIFlood);
			collection.Add(mTR138Flood);
			collection.Add(mGlitschFlood);
			collection.Add(mShellFlood);
			collection.Add(mLimitFlood);
			collection.Add(mDryDropOld);
			collection.Add(mDryDropOldHotLiquid);
			collection.Add(mDCMaxGlitschVelocity);
			collection.Add(mDCAerationFactor);
			collection.Add(mDCExitFrothDensity);
			collection.Add(mSideDCExitFrothDensity);
			collection.Add(mCenterDCExitFrothDensity);
			collection.Add(mOffCenterDCExitFrothDensity);
			collection.Add(mDCExitVelocity);
			collection.Add(mDCMaxResTime);
			collection.Add(mDCHoldup);
			collection.Add(mChokingFloodPercent);
			return collection;
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("UsefulCapacity", mUsefulCapacity);
			cXmlSerializer.ReadSerializable("FlowParameter", mFlowParameter);
			cXmlSerializer.ReadSerializable("Flood", mFlood);
			cXmlSerializer.ReadSerializable("Systemlimit", mSystemlimit);
			cXmlSerializer.ReadSerializable("Weirloading", mWeirLoading);
			cXmlSerializer.ReadSerializable("DryDrop", mDryDrop);
			cXmlSerializer.ReadSerializable("DryDropHotLiquid", mDryDropHotLiquid);
			cXmlSerializer.ReadSerializable("PressureDrop", mPressureDrop);
			cXmlSerializer.ReadSerializable("OpenArea", mOpenArea);
			cXmlSerializer.ReadSerializable("DistributionRatio", mDistributionRatio);
			cXmlSerializer.ReadSerializable("DCFrothBackup", mDCFrothBackup);
			cXmlSerializer.ReadSerializable("DCFrothBackupInPercent", mDCFrothBackupInPercent);
			cXmlSerializer.ReadSerializable("DCHeadLoss", mDCHeadLoss);
			cXmlSerializer.ReadSerializable("DCVelocityInPercent", mDCVelocityInPercent);
			cXmlSerializer.ReadSerializable("DCVelocity", mDCVelocity);
			cXmlSerializer.ReadSerializable("DCVelocityOldInPercent", mDCVelocityOldInPercent);
			cXmlSerializer.ReadSerializable("BiggerDCVelocityInPercent", mBiggerDCVelocityInPercent);
			cXmlSerializer.ReadSerializable("SmallerDCVelocityInPercent", mSmallerDCVelocityInPercent);
			cXmlSerializer.ReadSerializable("VSFProVSFMin", mVSFProVSFMin);
			cXmlSerializer.ReadSerializable("MinFlowPath", mMinFlowPath);
			cXmlSerializer.ReadSerializable("Stability", mStability);
			cXmlSerializer.ReadSerializable("HF_PerTSRatioInPercent", mHF_PerTSRatioInPercent);
			cXmlSerializer.ReadSerializable("SprayFactor", mSprayFactor);
			cXmlSerializer.ReadSerializable("Weeping", mWeeping);
			cXmlSerializer.ReadSerializable("DetailedResult", mDetailedResult);
			cXmlSerializer.ReadSerializable("DCClearLiquid", mDCClearLiquid);
			cXmlSerializer.ReadSerializable("DCClearLiquidPercent", mDCClearLiquidPercent);
			cXmlSerializer.ReadSerializable("CrestOverWeir", mCrestOverWeir);
			cXmlSerializer.ReadSerializable("Entrainment", mEntrainmentFri);
			cXmlSerializer.ReadSerializable("Entrainment_EV518", mEntrainmentEv518);
			cXmlSerializer.ReadSerializable("SieveVibrationFactor", mSieveVibrationFactor);
			cXmlSerializer.ReadSerializable("AerationFactor", mAerationFactor);
			cXmlSerializer.ReadSerializable("GasHeadPressureDrop", mGasHeadPressureDrop);
			cXmlSerializer.ReadSerializable("Holdup", mHoldUp);
			cXmlSerializer.ReadSerializable("ResidenceTime", mResidenceTime);
			cXmlSerializer.ReadSerializable("DeckHoldUp", mDeckHoldUp);
			cXmlSerializer.ReadSerializable("HydrostaticHead", mHydrostaticHead);
			cXmlSerializer.ReadSerializable("FRIFlood", mFRIFlood);
			cXmlSerializer.ReadSerializable("TR138Flood", mTR138Flood);
			cXmlSerializer.ReadSerializable("GlitschFlood", mGlitschFlood);
			cXmlSerializer.ReadSerializable("ShellFlood", mShellFlood);
			cXmlSerializer.ReadSerializable("LimitFlood", mLimitFlood);
			cXmlSerializer.ReadSerializable("ChokingFlood", mChokingFloodPercent);
			cXmlSerializer.ReadSerializable("DCMaxGlitschVelocity", mDCMaxGlitschVelocity);
			cXmlSerializer.ReadSerializable("DCAerationFactor", mDCAerationFactor);
			cXmlSerializer.ReadSerializable("DCExitFrothDensity", mDCExitFrothDensity);
			cXmlSerializer.ReadSerializable("SideDCExitFrothDensity", mSideDCExitFrothDensity);
			cXmlSerializer.ReadSerializable("CenterDCExitFrothDensity", mCenterDCExitFrothDensity);
			cXmlSerializer.ReadSerializable("OffCenterDCExitFrothDensity", mOffCenterDCExitFrothDensity);
			cXmlSerializer.ReadSerializable("DCExitVelocity", mDCExitVelocity);
			cXmlSerializer.ReadSerializable("DCMaxResTime", mDCMaxResTime);
			cXmlSerializer.ReadSerializable("DCHoldup", mDCHoldup);
			cXmlSerializer.ReadSerializable("CapacityFactorBasedOnTowerArea", mCapacityFactorBasedOnTowerArea);
			cXmlSerializer.ReadSerializable("CapacityFactorBasedOnFreeArea", mCapacityFactorBasedOnFreeArea);
			cXmlSerializer.ReadSerializable("CapacityFactorBasedOnBubblingArea", mCapacityFactorBasedOnBubblingArea);
			cXmlSerializer.ReadSerializable("BaffleClearLiquidHeight", mClearLiquidHeight);
			cXmlSerializer.ReadSerializable("ShowerDeckFractionThroughHoles", mFractionThroughHoles);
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
			cXmlSerializer.WriteSerializable("UsefulCapacity", mUsefulCapacity);
			cXmlSerializer.WriteSerializable("FlowParameter", mFlowParameter);
			cXmlSerializer.WriteSerializable("Flood", mFlood);
			cXmlSerializer.WriteSerializable("Systemlimit", mSystemlimit);
			cXmlSerializer.WriteSerializable("Weirloading", mWeirLoading);
			cXmlSerializer.WriteSerializable("DryDrop", mDryDrop);
			cXmlSerializer.WriteSerializable("DryDropHotLiquid", mDryDropHotLiquid);
			cXmlSerializer.WriteSerializable("PressureDrop", mPressureDrop);
			cXmlSerializer.WriteSerializable("OpenArea", mOpenArea);
			cXmlSerializer.WriteSerializable("DistributionRatio", mDistributionRatio);
			cXmlSerializer.WriteSerializable("DCFrothBackup", mDCFrothBackup);
			cXmlSerializer.WriteSerializable("DCFrothBackupInPercent", mDCFrothBackupInPercent);
			cXmlSerializer.WriteSerializable("DCHeadLoss", mDCHeadLoss);
			cXmlSerializer.WriteSerializable("DCVelocityInPercent", mDCVelocityInPercent);
			cXmlSerializer.WriteSerializable("BiggerDCVelocityInPercent", mBiggerDCVelocityInPercent);
			cXmlSerializer.WriteSerializable("SmallerDCVelocityInPercent", mSmallerDCVelocityInPercent);
			cXmlSerializer.WriteSerializable("DCVelocity", mDCVelocity);
			cXmlSerializer.WriteSerializable("DCVelocityOldInPercent", mDCVelocityOldInPercent);
			cXmlSerializer.WriteSerializable("VSFProVSFMin", mVSFProVSFMin);
			cXmlSerializer.WriteSerializable("MinFlowPath", mMinFlowPath);
			cXmlSerializer.WriteSerializable("Stability", mStability);
			cXmlSerializer.WriteSerializable("HF_PerTSRatioInPercent", mHF_PerTSRatioInPercent);
			cXmlSerializer.WriteSerializable("SprayFactor", mSprayFactor);
			cXmlSerializer.WriteSerializable("Weeping", mWeeping);
			cXmlSerializer.WriteSerializable("DetailedResult", mDetailedResult);
			cXmlSerializer.WriteSerializable("DCClearLiquid", mDCClearLiquid);
			cXmlSerializer.WriteSerializable("DCClearLiquidPercent", mDCClearLiquidPercent);
			cXmlSerializer.WriteSerializable("CrestOverWeir", mCrestOverWeir);
			cXmlSerializer.WriteSerializable("Entrainment", mEntrainmentFri);
			cXmlSerializer.WriteSerializable("Entrainment_EV518", mEntrainmentEv518);
			cXmlSerializer.WriteSerializable("SieveVibrationFactor", mSieveVibrationFactor);
			cXmlSerializer.WriteSerializable("AerationFactor", mAerationFactor);
			cXmlSerializer.WriteSerializable("GasHeadPressureDrop", mGasHeadPressureDrop);
			cXmlSerializer.WriteSerializable("Holdup", mHoldUp);
			cXmlSerializer.WriteSerializable("ResidenceTime", mResidenceTime);
			cXmlSerializer.WriteSerializable("DeckHoldUp", mDeckHoldUp);
			cXmlSerializer.WriteSerializable("HydrostaticHead", mHydrostaticHead);
			cXmlSerializer.WriteSerializable("FRIFlood", mFRIFlood);
			cXmlSerializer.WriteSerializable("TR138Flood", mTR138Flood);
			cXmlSerializer.WriteSerializable("GlitschFlood", mGlitschFlood);
			cXmlSerializer.WriteSerializable("ShellFlood", mShellFlood);
			cXmlSerializer.WriteSerializable("LimitFlood", mLimitFlood);
			cXmlSerializer.WriteSerializable("ChokingFlood", mChokingFloodPercent);
			cXmlSerializer.WriteSerializable("DCMaxGlitschVelocity", mDCMaxGlitschVelocity);
			cXmlSerializer.WriteSerializable("DCAerationFactor", mDCAerationFactor);
			cXmlSerializer.WriteSerializable("DCExitFrothDensity", mDCExitFrothDensity);
			cXmlSerializer.WriteSerializable("SideDCExitFrothDensity", mSideDCExitFrothDensity);
			cXmlSerializer.WriteSerializable("CenterDCExitFrothDensity", mCenterDCExitFrothDensity);
			cXmlSerializer.WriteSerializable("OffCenterDCExitFrothDensity", mOffCenterDCExitFrothDensity);
			cXmlSerializer.WriteSerializable("DCExitVelocity", mDCExitVelocity);
			cXmlSerializer.WriteSerializable("DCMaxResTime", mDCMaxResTime);
			cXmlSerializer.WriteSerializable("DCHoldup", mDCHoldup);
			cXmlSerializer.WriteSerializable("CapacityFactorBasedOnTowerArea", mCapacityFactorBasedOnTowerArea);
			cXmlSerializer.WriteSerializable("CapacityFactorBasedOnFreeArea", mCapacityFactorBasedOnFreeArea);
			cXmlSerializer.WriteSerializable("CapacityFactorBasedOnBubblingArea", mCapacityFactorBasedOnBubblingArea);
			cXmlSerializer.WriteSerializable("BaffleClearLiquidHeight", mClearLiquidHeight);
			cXmlSerializer.WriteSerializable("ShowerDeckFractionThroughHoles", mFractionThroughHoles);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void GetDataFromTemplateObject(CTrayResultElement aTemplate)
		{
			CTrayResultElement cTrayResultElement = aTemplate;
			mAerationFactor.US = cTrayResultElement.AerationFactor.US;
			mBiggerDCVelocityInPercent.US = cTrayResultElement.BiggerDCVelocityInPercent.US;
			mCapacityFactorBasedOnBubblingArea.US = cTrayResultElement.CapacityFactorBasedOnBubblingArea.US;
			mCapacityFactorBasedOnFreeArea.US = cTrayResultElement.CapacityFactorBasedOnFreeArea.US;
			mCapacityFactorBasedOnTowerArea.US = cTrayResultElement.CapacityFactorBasedOnTowerArea.US;
			mCenterDCExitFrothDensity.US = cTrayResultElement.CenterDCExitFrothDensity.US;
			mChokingFloodPercent.US = cTrayResultElement.PercentChokingFlood.US;
			mCrestOverWeir.US = cTrayResultElement.CrestOverWeir.US;
			mDCAerationFactor.US = cTrayResultElement.DCAerationFactor.US;
			mDCClearLiquid.US = cTrayResultElement.DCClearLiquid.US;
			mDCClearLiquidPercent.US = cTrayResultElement.DCClearLiquidPercent.US;
			mDCExitFrothDensity.US = cTrayResultElement.DCExitFrothDensity.US;
			mDCExitVelocity.US = cTrayResultElement.DCExitVelocity.US;
			mDCFrothBackup.US = cTrayResultElement.DCFrothBackup.US;
			mDCFrothBackupInPercent.US = cTrayResultElement.DCFrothBackupInPercent.US;
			mDCHeadLoss.US = cTrayResultElement.DCHeadLoss.US;
			mDCHoldup.US = cTrayResultElement.DCHoldup.US;
			mDCMaxGlitschVelocity.US = cTrayResultElement.DCMaxGlitschVelocity.US;
			mDCMaxResTime.US = cTrayResultElement.DCMaxResTime.US;
			mDCVelocity.US = cTrayResultElement.DCVelocity.US;
			mDCVelocityInPercent.US = cTrayResultElement.DCVelocityInPercent.US;
			mDCVelocityOldInPercent.US = cTrayResultElement.DCVelocityOldInPercent.US;
			mDeckHoldUp.US = cTrayResultElement.DeckHoldUp.US;
			mDistributionRatio.US = cTrayResultElement.DistributionRatio.US;
			mDryDrop.US = cTrayResultElement.DryDrop.US;
			mDryDropHotLiquid.US = cTrayResultElement.DryDropHotLiquid.US;
			mDryDropOld.US = cTrayResultElement.DryDropOld.US;
			mDryDropOldHotLiquid.US = cTrayResultElement.DryDropOldHotLiquid.US;
			mEntrainmentEv518.US = cTrayResultElement.EntrainmentEv518.US;
			mEntrainmentFri.US = cTrayResultElement.EntrainmentFri.US;
			mFlood.US = cTrayResultElement.Flood.US;
			mFlowParameter.US = cTrayResultElement.FlowParameter.US;
			mFRIFlood.US = cTrayResultElement.FRIFlood.US;
			mGasHeadPressureDrop.US = cTrayResultElement.GasHeadPressureDrop.US;
			mGlitschFlood.US = cTrayResultElement.GlitschFlood.US;
			mHF_PerTSRatioInPercent.US = cTrayResultElement.HF_PerTSRatioInPercent.US;
			mHoldUp.US = cTrayResultElement.HoldUp.US;
			mHydrostaticHead.US = cTrayResultElement.HydrostaticHead.US;
			mLimitFlood.US = cTrayResultElement.LimitFlood.US;
			mMinFlowPath.US = cTrayResultElement.MinFlowPath.US;
			mOffCenterDCExitFrothDensity.US = cTrayResultElement.OffCenterDCExitFrothDensity.US;
			mOpenArea.US = cTrayResultElement.openArea.US;
			mPressureDrop.US = cTrayResultElement.PressureDrop.US;
			mResidenceTime.US = cTrayResultElement.ResidenceTime.US;
			mShellFlood.US = cTrayResultElement.ShellFlood.US;
			mSideDCExitFrothDensity.US = cTrayResultElement.SideDCExitFrothDensity.US;
			mSieveVibrationFactor.US = cTrayResultElement.SieveVibrationFactor.US;
			mSmallerDCVelocityInPercent.US = cTrayResultElement.SmallerDCVelocityInPercent.US;
			mSprayFactor.US = cTrayResultElement.SprayFactor.US;
			mStability.US = cTrayResultElement.Stability.US;
			mSystemlimit.US = cTrayResultElement.Systemlimit.US;
			mTR138Flood.US = cTrayResultElement.TR138Flood.US;
			mUsefulCapacity.US = cTrayResultElement.UsefulCapacity.US;
			mVSFProVSFMin.US = cTrayResultElement.VSFProVSFMin.US;
			mWeeping.US = cTrayResultElement.Weeping.US;
			mWeirLoading.US = cTrayResultElement.WeirLoading.US;
			cTrayResultElement = null;
		}
	}
}
