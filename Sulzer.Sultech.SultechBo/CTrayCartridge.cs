using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayCartridge
	{
		private short mIndex;

		private CValue mDiameterMax;

		private CValue mDiameterMin;

		private CValue mDowncomerWidth;

		private CValue mWeirLength;

		private CValue mBubblingArea;

		private CValue mDowncomerArea;

		private CValue mVGridMax;

		private CValue mVGridMin;

		private CValue mVGridDefault;

		private CValue mValvesMax;

		private CValue mValvesMin;

		private CValue mValvesDefault;

		public CValue DowncomerArea => mDowncomerArea;

		public CValue BubblingArea => mBubblingArea;

		public CValue WeirLength => mWeirLength;

		public CValue DowncomerWidth => mDowncomerWidth;

		public CValue DiameterMin => mDiameterMin;

		public CValue DiameterMax => mDiameterMax;

		public CValue SVG_Max => mVGridMax;

		public CValue SVG_Min => mVGridMin;

		public CValue SVG_Default => mVGridDefault;

		public CValue BDH_Max => mValvesMax;

		public CValue BDH_Min => mValvesMin;

		public CValue BDH_Default => mValvesDefault;

		public short Index
		{
			get
			{
				return mIndex;
			}
			set
			{
				mIndex = value;
			}
		}

		private void ClassInitialize()
		{
			mDiameterMax = ValueFactory.CreateLengthValue(0.0, 0.0, 10000000.0, "#0.0", "#0.0", "Maximum diameter", "Maximum diameter");
			mDiameterMin = ValueFactory.CreateLengthValue(0.0, 0.0, 10000000.0, "#0.0", "#0.0", "Minimum diameter", "Minimum diameter");
			mDowncomerWidth = ValueFactory.CreateLengthValue(0.0, 0.0, 10000000.0, "#0.0", "#0.0", "Downcomer width", "Downcomer width");
			mWeirLength = ValueFactory.CreateLengthValue(0.0, 0.0, 10000000.0, "#0.0", "#0.0", "Weir length", "Weir length");
			mBubblingArea = ValueFactory.CreateAreaValue(0.0, 0.0, 100.0, "#0.00", "#0.00", "Bubbling area", "Bubbling area");
			mDowncomerArea = ValueFactory.CreateAreaValue(0.0, 0.0, 100.0, "#0.00", "#0.00", "Downcomer area", "Downcomer area");
			mVGridMax = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Max valves for SVG", "Max valves for SVG");
			mVGridMin = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Min valves for SVG", "Min valves for SVG");
			mVGridDefault = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Default valves for SVG", "Default valves for SVG");
			mValvesMax = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Max valves for BDH", "Max valves for BDH");
			mValvesMin = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Min valves for BDH", "Min valves for BDH");
			mValvesDefault = ValueFactory.CreateDimensionlessValue(0.0, 0.0, 10000000.0, "#0", "#0", "Default valves for BDH", "Default valves for BDH");
		}

		public CTrayCartridge()
		{
			mDiameterMax = new CValue();
			mDiameterMin = new CValue();
			mDowncomerWidth = new CValue();
			mWeirLength = new CValue();
			mBubblingArea = new CValue();
			mDowncomerArea = new CValue();
			mVGridMax = new CValue();
			mVGridMin = new CValue();
			mVGridDefault = new CValue();
			mValvesMax = new CValue();
			mValvesMin = new CValue();
			mValvesDefault = new CValue();
			ClassInitialize();
		}
	}
}
