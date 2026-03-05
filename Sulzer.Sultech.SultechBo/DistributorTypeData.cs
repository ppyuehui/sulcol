namespace Sulzer.Sultech.SultechBo
{
	public class DistributorTypeData
	{
		public readonly int Index;

		public readonly string Name;

		public readonly double MaxDiameter;

		public readonly double MinDiameter;

		public readonly double MaxFFactor;

		public readonly int MaxIndexWidthsAArmKanal;

		public readonly double[] WidthsAArmKanal;

		public readonly double HeightMainChannel;

		public readonly double DistanceArmKanal;

		public readonly double Height;

		public readonly short HelpContextId;

		public readonly string Family;

		public DistributorTypeData(int aIndex, string aName, short aHelpcontextId, double aMaxDiameter, double aMinDiameter, double aMaxFFactor, int aMaxBreitenAArmkanalIndex, double[] aBreitenArmKanal, double aHoeheHauptkanal, double aDistanceArmkanal, double aHoehe, string aFamily)
		{
			Index = aIndex;
			Name = aName;
			HelpContextId = aHelpcontextId;
			MaxDiameter = aMaxDiameter;
			MinDiameter = aMinDiameter;
			MaxFFactor = aMaxFFactor;
			MaxIndexWidthsAArmKanal = aMaxBreitenAArmkanalIndex;
			WidthsAArmKanal = (double[])aBreitenArmKanal.Clone();
			HeightMainChannel = aHoeheHauptkanal;
			DistanceArmKanal = aDistanceArmkanal;
			Height = aHoehe;
			Family = aFamily;
		}
	}
}
