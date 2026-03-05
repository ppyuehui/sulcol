using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayDetailedResultElement : ISerializable
	{
		private string mIdentifier;

		private CValue mWeirLengthProDC;

		private CValue mDCTopVelocity;

		private CValue mDCHeadLoss;

		private CValue mDCFrothBackup;

		private CValue mDCFrothBackupInPercent;

		private CValue mDCTopAreaInPercent;

		private CValue mDCTopArea;

		private CValue mDCBottomArea;

		private CValue mDCBottomTopAreaRatio;

		private CValue mDCBottomVelocity;

		private CValue mDCAreaInPercent;

		private CValue mDCArea;

		private CValue mDCClearLiquid;

		public CValue DCClearLiquid => mDCClearLiquid;

		public CValue DCBottomVelocity => mDCBottomVelocity;

		public CValue WeirLengthProDC => mWeirLengthProDC;

		public CValue DCBottomTopAreaRatio => mDCBottomTopAreaRatio;

		public CValue DCTopArea => mDCTopArea;

		public CValue DCBottomArea => mDCBottomArea;

		public CValue DCAreaInPercent => mDCAreaInPercent;

		public CValue DCArea => mDCArea;

		public CValue DCTopAreaInPercent => mDCTopAreaInPercent;

		public CValue DCFrothBackupInPercent => mDCFrothBackupInPercent;

		public CValue DCFrothBackup => mDCFrothBackup;

		public CValue DCHeadLoss => mDCHeadLoss;

		public CValue DCTopVelocity => mDCTopVelocity;

		public string Identifier
		{
			get
			{
				return mIdentifier;
			}
			set
			{
				mIdentifier = value;
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mIdentifier = Conversions.ToString(cXmlSerializer.ReadField("Identifier"));
			cXmlSerializer.ReadSerializable("DCTopVelocity", mDCTopVelocity);
			cXmlSerializer.ReadSerializable("DCHeadLoss", mDCHeadLoss);
			cXmlSerializer.ReadSerializable("DCFrothBackup", mDCFrothBackup);
			cXmlSerializer.ReadSerializable("DCFrothBackupInPercent", mDCFrothBackupInPercent);
			cXmlSerializer.ReadSerializable("DCTopArea", mDCTopArea);
			cXmlSerializer.ReadSerializable("DCBottomTopAreaRatio", mDCBottomTopAreaRatio);
			cXmlSerializer.ReadSerializable("WeirLengthProDC", mWeirLengthProDC);
			cXmlSerializer.ReadSerializable("DCBottomVelocity", mDCBottomVelocity);
			cXmlSerializer.ReadSerializable("DCBottomArea", mDCBottomArea);
			cXmlSerializer.ReadSerializable("DCAreaInPercent", mDCAreaInPercent);
			cXmlSerializer.ReadSerializable("DCTopAreaInPercent", mDCTopAreaInPercent);
			cXmlSerializer.ReadSerializable("DCArea", mDCArea);
			cXmlSerializer.ReadSerializable("DCClearLiquid", mDCClearLiquid);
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
			cXmlSerializer.WriteField("Identifier", mIdentifier);
			cXmlSerializer.WriteSerializable("DCTopVelocity", mDCTopVelocity);
			cXmlSerializer.WriteSerializable("DCHeadLoss", mDCHeadLoss);
			cXmlSerializer.WriteSerializable("DCFrothBackup", mDCFrothBackup);
			cXmlSerializer.WriteSerializable("DCFrothBackupInPercent", mDCFrothBackupInPercent);
			cXmlSerializer.WriteSerializable("DCTopArea", mDCTopArea);
			cXmlSerializer.WriteSerializable("DCBottomTopAreaRatio", mDCBottomTopAreaRatio);
			cXmlSerializer.WriteSerializable("WeirLengthProDC", mWeirLengthProDC);
			cXmlSerializer.WriteSerializable("DCBottomVelocity", mDCBottomVelocity);
			cXmlSerializer.WriteSerializable("DCBottomArea", mDCBottomArea);
			cXmlSerializer.WriteSerializable("DCAreaInPercent", mDCAreaInPercent);
			cXmlSerializer.WriteSerializable("DCTopAreaInPercent", mDCTopAreaInPercent);
			cXmlSerializer.WriteSerializable("DCArea", mDCArea);
			cXmlSerializer.WriteSerializable("DCClearLiquid", mDCClearLiquid);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public CTrayDetailedResultElement()
		{
			mIdentifier = "NA";
			mDCTopVelocity = ValueFactory.CreateVelocityValue(0.0, 0.0, 0.45, "#0.000", "#0.000", "D.C. Top Velocity__", "D.C. Top Velocity__");
			mDCHeadLoss = ValueFactory.CreateLengthValue(0.0, Limit.CALCULATED, 1.5, "#0.00", "#0.00", "D.C. Head Loss__", "D.C. Head Loss__");
			mDCFrothBackup = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0.000", "#0.000", "D.C. Froth Backup__", "D.C. Froth Backup__");
			mDCFrothBackupInPercent = ValueFactory.CreatePercentValue(0.0, 5.0, 90.0, "#0", "#0", "D.C.Froth Backup__", "D.C. Froth Backup__");
			mDCTopArea = ValueFactory.CreateAreaValue(0.0, 0.0, 35.0, "fixed", "fixed", "D.C. Top Area", "D.C. Top Area");
			mDCBottomArea = ValueFactory.CreateAreaValue(0.0, 0.0, 35.0, "fixed", "fixed", "D.C. Bottom Area", "D.C. Bottom Area");
			mDCBottomTopAreaRatio = ValueFactory.CreatePercentValue(0.0, 50.0, 100.0, "fixed", "fixed", "D.C. Btm/Top Area Ratio__", "D.C. Btm/Top Area Ratio__");
			mWeirLengthProDC = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0", "Weir Length/DC__", "Weir Length/DC__");
			mDCBottomVelocity = ValueFactory.CreateVelocityValue(0.0, 0.0, 1.75, "#0.000", "#0.000", "D.C. Bottom Velocity__", "D.C. Bottom Velocity__");
			mDCAreaInPercent = ValueFactory.CreatePercentValue(0.0, 0.0, 100.0, "#0.00", "#0.00", "D.C. Area__", "D.C. Area__");
			mDCTopAreaInPercent = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, 35.0, "#0.00", "#0.00", "D.C. Top Area__", "D.C. Top Area__");
			mDCArea = ValueFactory.CreateAreaValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "D.C. Area__", "D.C. Area__");
			mDCClearLiquid = ValueFactory.CreateLengthValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "D.C. Clear Liquid__", "D.C. Clear Liquid__");
		}

		protected override void Finalize()
		{
			mWeirLengthProDC = null;
			mDCTopVelocity = null;
			mDCHeadLoss = null;
			mDCFrothBackup = null;
			mDCFrothBackupInPercent = null;
			mDCTopAreaInPercent = null;
			mDCTopArea = null;
			mDCBottomArea = null;
			mDCBottomTopAreaRatio = null;
			mDCBottomVelocity = null;
			mDCAreaInPercent = null;
			mDCArea = null;
			mDCClearLiquid = null;
			base.Finalize();
		}
	}
}
