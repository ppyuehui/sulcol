using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayCartridgeFactory
	{
		public enum eCartridgeVersion
		{
			Version1_0
		}

		private CColTrayCartridge mCartridges;

		private eCartridgeVersion mCurrentVersion;

		public CColTrayCartridge Cartridges
		{
			get
			{
				mCurrentVersion = aVersion;
				if (aVersion == eCartridgeVersion.Version1_0)
				{
					CreateCartridgesV1_0();
				}
				return mCartridges;
			}
		}

		public CTrayCartridgeFactory()
		{
			mCartridges = new CColTrayCartridge();
		}

		private void CreateCartridgesV1_0()
		{
			if ((mCurrentVersion != eCartridgeVersion.Version1_0) & (mCartridges.Count > 0))
			{
				mCartridges = null;
				mCartridges = new CColTrayCartridge();
			}
			if (mCartridges.Count != 38)
			{
				AddElement(new CTrayCartridge(), 1, 12.0, 13.0, 2.375, 5.0, 4.0, 3.0, 4.0, 5.0, 3.0, 5.0, 0.07, 0.366);
				AddElement(new CTrayCartridge(), 2, 14.5, 15.5, 3.5, 8.0, 5.0, 3.0, 5.0, 6.0, 3.0, 6.0, 0.168, 0.437);
				AddElement(new CTrayCartridge(), 3, 14.5, 15.5, 3.0, 10.375, 5.0, 3.0, 5.0, 6.0, 3.0, 6.0, 0.14, 0.565);
				AddElement(new CTrayCartridge(), 4, 14.5, 15.5, 2.375, 9.5, 8.0, 4.0, 8.0, 10.0, 4.0, 10.0, 0.107, 0.667);
				AddElement(new CTrayCartridge(), 5, 14.5, 15.5, 2.0, 9.0, 8.0, 4.0, 8.0, 10.0, 4.0, 10.0, 0.081, 0.725);
				AddElement(new CTrayCartridge(), 6, 14.5, 15.5, 1.5, 7.875, 8.0, 4.0, 8.0, 10.0, 4.0, 10.0, 0.053, 0.814);
				AddElement(new CTrayCartridge(), 7, 16.5, 17.5, 4.125, 9.25, 6.0, 4.0, 6.0, 7.0, 4.0, 7.0, 0.23, 0.61);
				AddElement(new CTrayCartridge(), 8, 16.5, 17.5, 3.375, 12.0, 10.0, 4.0, 10.0, 12.0, 4.0, 12.0, 0.199, 0.708);
				AddElement(new CTrayCartridge(), 9, 16.75, 17.75, 3.0, 9.25, 10.0, 4.0, 10.0, 12.0, 4.0, 12.0, 0.158, 0.856);
				AddElement(new CTrayCartridge(), 10, 16.75, 17.75, 2.5, 10.875, 10.0, 4.0, 10.0, 12.0, 4.0, 12.0, 0.131, 0.94);
				AddElement(new CTrayCartridge(), 11, 16.75, 17.75, 2.0, 9.625, 14.0, 4.0, 14.0, 16.0, 4.0, 16.0, 0.095, 1.118);
				AddElement(new CTrayCartridge(), 12, 18.5, 19.5, 4.25, 14.125, 12.0, 4.0, 12.0, 12.0, 4.0, 12.0, 0.297, 0.932);
				AddElement(new CTrayCartridge(), 13, 18.5, 19.5, 3.5, 13.25, 12.0, 4.0, 12.0, 14.0, 4.0, 14.0, 0.226, 1.112);
				AddElement(new CTrayCartridge(), 14, 18.5, 19.5, 2.75, 12.125, 16.0, 4.0, 16.0, 19.0, 4.0, 19.0, 0.16, 1.283);
				AddElement(new CTrayCartridge(), 15, 18.5, 19.5, 2.0, 10.625, 17.0, 4.0, 17.0, 19.0, 4.0, 19.0, 0.101, 1.444);
				AddElement(new CTrayCartridge(), 16, 18.5, 19.5, 1.375, 9.0, 20.0, 4.0, 20.0, 24.0, 4.0, 24.0, 0.058, 1.569);
				AddElement(new CTrayCartridge(), 17, 21.5, 22.5, 2.5, 12.75, 28.0, 4.0, 28.0, 32.0, 4.0, 34.0, 0.152, 1.783);
				AddElement(new CTrayCartridge(), 18, 22.75, 23.75, 7.0, 13.0, 8.0, 4.0, 8.0, 9.0, 4.0, 9.0, 0.576, 0.831);
				AddElement(new CTrayCartridge(), 19, 22.75, 23.75, 7.0, 13.0, 16.0, 4.0, 16.0, 18.0, 4.0, 18.0, 0.576, 1.216);
				AddElement(new CTrayCartridge(), 20, 22.75, 23.75, 5.125, 13.0, 16.0, 4.0, 16.0, 18.0, 4.0, 18.0, 0.395, 1.452);
				AddElement(new CTrayCartridge(), 21, 22.75, 23.75, 5.125, 13.0, 21.0, 4.0, 21.0, 25.0, 4.0, 25.0, 0.407, 1.618);
				AddElement(new CTrayCartridge(), 22, 22.75, 23.75, 4.125, 13.0, 24.0, 4.0, 24.0, 27.0, 4.0, 27.0, 0.305, 1.743);
				AddElement(new CTrayCartridge(), 23, 22.75, 23.75, 3.5, 15.25, 24.0, 4.0, 24.0, 27.0, 4.0, 27.0, 0.26, 1.915);
				AddElement(new CTrayCartridge(), 24, 22.75, 23.75, 2.0, 14.25, 28.0, 4.0, 28.0, 32.0, 4.0, 32.0, 0.205, 2.409);
				AddElement(new CTrayCartridge(), 25, 22.75, 23.75, 2.5, 13.25, 28.0, 4.0, 28.0, 32.0, 4.0, 32.0, 0.17, 2.179);
				AddElement(new CTrayCartridge(), 26, 28.0, 29.0, 3.0, 16.125, 47.0, 4.0, 47.0, 52.0, 4.0, 52.0, 0.231, 3.11);
				AddElement(new CTrayCartridge(), 27, 28.0, 29.0, 2.0, 13.5, 52.0, 4.0, 52.0, 58.0, 4.0, 58.0, 0.127, 3.64);
				AddElement(new CTrayCartridge(), 28, 28.5, 29.5, 6.0, 17.0, 40.0, 4.0, 40.0, 44.0, 4.0, 44.0, 0.629, 2.32);
				AddElement(new CTrayCartridge(), 29, 28.5, 29.5, 5.5, 20.875, 40.0, 4.0, 40.0, 44.0, 4.0, 44.0, 0.556, 2.445);
				AddElement(new CTrayCartridge(), 30, 28.5, 29.5, 5.0, 20.125, 40.0, 4.0, 40.0, 44.0, 4.0, 44.0, 0.485, 2.56);
				AddElement(new CTrayCartridge(), 31, 28.5, 29.5, 4.5, 19.375, 40.0, 4.0, 40.0, 44.0, 4.0, 44.0, 0.42, 2.79);
				AddElement(new CTrayCartridge(), 32, 28.5, 29.5, 4.0, 18.5, 47.0, 4.0, 47.0, 52.0, 4.0, 52.0, 0.352, 2.95);
				AddElement(new CTrayCartridge(), 33, 28.5, 29.5, 3.5, 17.5, 47.0, 4.0, 47.0, 52.0, 4.0, 52.0, 0.29, 3.11);
				AddElement(new CTrayCartridge(), 34, 28.5, 29.5, 3.0, 16.375, 47.0, 4.0, 47.0, 52.0, 4.0, 52.0, 0.232, 3.24);
				AddElement(new CTrayCartridge(), 35, 28.5, 29.5, 2.5, 15.125, 54.0, 4.0, 54.0, 60.0, 4.0, 60.0, 0.177, 3.42);
				AddElement(new CTrayCartridge(), 36, 28.5, 29.5, 2.0, 13.625, 54.0, 4.0, 54.0, 60.0, 4.0, 60.0, 0.128, 3.54);
				AddElement(new CTrayCartridge(), 37, 29.0, 30.0, 4.5, 19.5, 51.0, 4.0, 51.0, 56.0, 4.0, 56.0, 0.424, 2.96);
				AddElement(new CTrayCartridge(), 38, 30.25, 30.75, 3.0, 16.875, 47.0, 4.0, 47.0, 52.0, 4.0, 52.0, 0.24, 3.625);
			}
		}

		private void AddElement(CTrayCartridge c, short aIndex, double aMinDia, double aMaxDia, double aDCW, double aWeirLength, double aSVG_Max, double aSVG_Min, double aSVG_Def, double aBDHMax, double aBDHMin, double aBDHDefault, double aDCArea, double aBubblingArea)
		{
			c.Index = aIndex;
			c.DiameterMin.US = aMinDia;
			c.DiameterMax.US = aMaxDia;
			c.DowncomerWidth.US = aDCW;
			c.WeirLength.US = aWeirLength;
			c.SVG_Max.US = aSVG_Max;
			c.SVG_Min.US = aSVG_Min;
			c.SVG_Default.US = aSVG_Def;
			c.SVG_Default.ConstraintValueMaxUs = aSVG_Max;
			c.SVG_Default.ConstraintValueMinUs = aSVG_Min;
			c.BDH_Max.US = aBDHMax;
			c.BDH_Min.US = aBDHMin;
			c.BDH_Default.US = aBDHDefault;
			c.BDH_Default.ConstraintValueMaxUs = aBDHMax;
			c.BDH_Default.ConstraintValueMinUs = aBDHMin;
			c.DowncomerArea.US = aDCArea;
			c.BubblingArea.US = aBubblingArea;
			mCartridges.Add(c, Conversions.ToString((int)aIndex));
		}
	}
}
