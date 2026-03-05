using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFlowEnhancers : ISerializable
	{
		private CBoolValue mAntiJumpBaffleCenterSet;

		private CBoolValue mAntiJumpBaffleOffCenterSet;

		private CBoolValue mBaffleBarSet;

		private CStringValue mPushValveType;

		private CValue mPushValveLift;

		private CIntegerValue[] mPushValvesPanelA;

		private CIntegerValue[] mPushValvesPanelB;

		private CIntegerValue[] mPushValvesPanelC;

		private CIntegerValue[] mPushValvesPanelD;

		private CStringValue mZone3PvArrangement;

		private CBoolValue[] mZoneActive;

		public CBoolValue AntiJumpBaffleCenterSet => mAntiJumpBaffleCenterSet;

		public CBoolValue AntiJumpBaffleOffCenterSet => mAntiJumpBaffleOffCenterSet;

		public CBoolValue BaffleBarSet => mBaffleBarSet;

		public CStringValue PushValveType => mPushValveType;

		public CValue PushValveLift => mPushValveLift;

		public CIntegerValue PushValvesPanelA => mPushValvesPanelA[aZone];

		public CIntegerValue PushValvesPanelB => mPushValvesPanelB[aZone];

		public CIntegerValue PushValvesPanelC => mPushValvesPanelC[aZone];

		public CIntegerValue PushValvesPanelD => mPushValvesPanelD[aZone];

		public CBoolValue ZoneActive => mZoneActive[aIndex];

		public CStringValue Zone3PvArrangement => mZone3PvArrangement;

		public CFlowEnhancers()
		{
			mPushValvesPanelA = new CIntegerValue[7];
			mPushValvesPanelB = new CIntegerValue[7];
			mPushValvesPanelC = new CIntegerValue[7];
			mPushValvesPanelD = new CIntegerValue[7];
			mZoneActive = new CBoolValue[7];
			mAntiJumpBaffleCenterSet = new CBoolValue();
			mAntiJumpBaffleOffCenterSet = new CBoolValue();
			mBaffleBarSet = new CBoolValue();
			mPushValveType = new CStringValue();
			mPushValveLift = ValueFactory.CreateLengthValue(0.0, 0.0, 1000.0, "#0.0000", "#0.0", "Valve lift__", "Valve lift__");
			short num = 1;
			checked
			{
				do
				{
					mPushValvesPanelA[num] = new CIntegerValue();
					mPushValvesPanelB[num] = new CIntegerValue();
					mPushValvesPanelC[num] = new CIntegerValue();
					mPushValvesPanelD[num] = new CIntegerValue();
					mZoneActive[num] = new CBoolValue();
					mZoneActive[num].Changed += ZoneActiveChanged;
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				mZoneActive[2].RawValue = true;
				mZoneActive[4].RawValue = true;
				mZoneActive[6].RawValue = true;
				mZone3PvArrangement = new CStringValue();
				mZone3PvArrangement.RawValue = "Area";
				SetPushValvesNone();
			}
		}

		protected override void Finalize()
		{
			mAntiJumpBaffleCenterSet = null;
			mAntiJumpBaffleOffCenterSet = null;
			mBaffleBarSet = null;
			mPushValveType = null;
			mPushValveLift = null;
			short num = 1;
			checked
			{
				do
				{
					mPushValvesPanelA[num] = null;
					mPushValvesPanelB[num] = null;
					mPushValvesPanelC[num] = null;
					mPushValvesPanelD[num] = null;
					mZoneActive[num].Changed -= ZoneActiveChanged;
					mZoneActive[num] = null;
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				mZone3PvArrangement = null;
				base.Finalize();
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("AntiJumpBaffleCenterSet", mAntiJumpBaffleCenterSet);
			cXmlSerializer.ReadSerializable("AntiJumpBaffleOffCenterSet", mAntiJumpBaffleOffCenterSet);
			cXmlSerializer.ReadSerializable("BaffleBarSet", mBaffleBarSet);
			CStringValue cStringValue = new CStringValue();
			cXmlSerializer.ReadSerializable("PushValveType", cStringValue);
			if (((cXmlSerializer.FileVersion < 7300) & (cXmlSerializer.FileVersion > 6000)) || cXmlSerializer.FileVersion < 3030)
			{
				string rawValue = cStringValue.RawValue;
				if (Operators.CompareString(rawValue, "NONE", TextCompare: false) == 0)
				{
					mPushValveType.RawValue = "NONE";
				}
				else if (Operators.CompareString(rawValue, "MPV", TextCompare: false) == 0)
				{
					mPushValveType.RawValue = "MMPV";
				}
				else
				{
					mPushValveType.RawValue = "MPV";
				}
			}
			else
			{
				mPushValveType.RawValue = cStringValue.RawValue;
			}
			cXmlSerializer.ReadSerializable("PushValveLift", mPushValveLift);
			short num = 1;
			checked
			{
				do
				{
					cXmlSerializer.ReadSerializable("PushValvesPanelAZone" + num.ToString().Trim(), mPushValvesPanelA[num]);
					cXmlSerializer.ReadSerializable("PushValvesPanelBZone" + num.ToString().Trim(), mPushValvesPanelB[num]);
					cXmlSerializer.ReadSerializable("PushValvesPanelCZone" + num.ToString().Trim(), mPushValvesPanelC[num]);
					cXmlSerializer.ReadSerializable("PushValvesPanelDZone" + num.ToString().Trim(), mPushValvesPanelD[num]);
					cXmlSerializer.ReadSerializable("PushValvesActiveZone" + num.ToString().Trim(), mZoneActive[num]);
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				cXmlSerializer.ReadSerializable("Zone3PushValveArrangement", mZone3PvArrangement);
				cXmlSerializer = null;
			}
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
			cXmlSerializer.WriteSerializable("AntiJumpBaffleCenterSet", mAntiJumpBaffleCenterSet);
			cXmlSerializer.WriteSerializable("AntiJumpBaffleOffCenterSet", mAntiJumpBaffleOffCenterSet);
			cXmlSerializer.WriteSerializable("BaffleBarSet", mBaffleBarSet);
			cXmlSerializer.WriteSerializable("PushValveType", mPushValveType);
			cXmlSerializer.WriteSerializable("PushValveLift", mPushValveLift);
			short num = 1;
			checked
			{
				do
				{
					cXmlSerializer.WriteSerializable("PushValvesPanelAZone" + num.ToString().Trim(), mPushValvesPanelA[num]);
					cXmlSerializer.WriteSerializable("PushValvesPanelBZone" + num.ToString().Trim(), mPushValvesPanelB[num]);
					cXmlSerializer.WriteSerializable("PushValvesPanelCZone" + num.ToString().Trim(), mPushValvesPanelC[num]);
					cXmlSerializer.WriteSerializable("PushValvesPanelDZone" + num.ToString().Trim(), mPushValvesPanelD[num]);
					cXmlSerializer.WriteSerializable("PushValvesActiveZone" + num.ToString().Trim(), mZoneActive[num]);
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				cXmlSerializer.WriteSerializable("Zone3PushValveArrangement", mZone3PvArrangement);
				cXmlSerializer = null;
			}
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void AdaptForNumberOfPasses(int aNumberOfPasses)
		{
			short num = 1;
			do
			{
				if (aNumberOfPasses < 2)
				{
					this.get_PushValvesPanelB((int)num).IsUserInput = false;
				}
				if (aNumberOfPasses < 3)
				{
					this.get_PushValvesPanelC((int)num).IsUserInput = false;
				}
				if (aNumberOfPasses < 4)
				{
					this.get_PushValvesPanelD((int)num).IsUserInput = false;
				}
				checked
				{
					num = (short)unchecked(num + 1);
				}
			}
			while (num <= 6);
		}

		public void ClearIsUserInputOfValvecounts()
		{
			short num = 1;
			do
			{
				this.get_PushValvesPanelA((int)num).IsUserInput = false;
				this.get_PushValvesPanelB((int)num).IsUserInput = false;
				this.get_PushValvesPanelC((int)num).IsUserInput = false;
				this.get_PushValvesPanelD((int)num).IsUserInput = false;
				checked
				{
					num = (short)unchecked(num + 1);
				}
			}
			while (num <= 6);
		}

		public void ClearPushValveCount()
		{
			short num = 1;
			checked
			{
				do
				{
					mPushValvesPanelA[num].set_RawValue(aForceThrough: false, (short)0);
					mPushValvesPanelB[num].set_RawValue(aForceThrough: false, (short)0);
					mPushValvesPanelC[num].set_RawValue(aForceThrough: false, (short)0);
					mPushValvesPanelD[num].set_RawValue(aForceThrough: false, (short)0);
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
			}
		}

		public double DensityFactorForLinearZones()
		{
			return PushValveType.RawValue switch
			{
				"NONE" => 0.0, 
				"MMPV" => 7.0, 
				"SPV" => 3.0, 
				_ => 5.0, 
			};
		}

		public void GetDataFromTemplateFlowEnhancers(CFlowEnhancers aSource)
		{
			AntiJumpBaffleCenterSet.RawValue = aSource.AntiJumpBaffleCenterSet.RawValue;
			AntiJumpBaffleOffCenterSet.RawValue = aSource.AntiJumpBaffleOffCenterSet.RawValue;
			BaffleBarSet.RawValue = aSource.BaffleBarSet.RawValue;
			PushValveType.RawValue = aSource.PushValveType.RawValue;
			PushValveLift.US = aSource.PushValveLift.US;
			short num = 1;
			do
			{
				this.get_PushValvesPanelA((int)num).set_RawValue(aForceThrough: true, aSource.get_PushValvesPanelA((int)num).get_RawValue(aForceThrough: false));
				this.get_PushValvesPanelB((int)num).set_RawValue(aForceThrough: true, aSource.get_PushValvesPanelB((int)num).get_RawValue(aForceThrough: false));
				this.get_PushValvesPanelC((int)num).set_RawValue(aForceThrough: true, aSource.get_PushValvesPanelC((int)num).get_RawValue(aForceThrough: false));
				this.get_PushValvesPanelD((int)num).set_RawValue(aForceThrough: true, aSource.get_PushValvesPanelD((int)num).get_RawValue(aForceThrough: false));
				this.get_PushValvesPanelA((int)num).IsUserInput = aSource.get_PushValvesPanelA((int)num).IsUserInput;
				this.get_PushValvesPanelB((int)num).IsUserInput = aSource.get_PushValvesPanelB((int)num).IsUserInput;
				this.get_PushValvesPanelC((int)num).IsUserInput = aSource.get_PushValvesPanelC((int)num).IsUserInput;
				this.get_PushValvesPanelD((int)num).IsUserInput = aSource.get_PushValvesPanelD((int)num).IsUserInput;
				this.get_ZoneActive((int)num).RawValue = aSource.get_ZoneActive((int)num).RawValue;
				checked
				{
					num = (short)unchecked(num + 1);
				}
			}
			while (num <= 6);
			Zone3PvArrangement.RawValue = aSource.Zone3PvArrangement.RawValue;
		}

		public void SetDefaultLiftForValveType(string aPushValveType)
		{
			switch (Strings.UCase(aPushValveType))
			{
			case "NONE":
				PushValveLift.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
				break;
			case "MPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, 0.3543);
				}
				else
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(Strings.Format(9.0, "0.#")));
				}
				break;
			case "MMPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, 0.2343);
				}
				else
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(Strings.Format(6, "0.#")));
				}
				break;
			case "SPV":
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, 0.5);
				}
				else
				{
					PushValveLift.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(Strings.Format(12.7, "0.#")));
				}
				break;
			}
		}

		public void SetDefaultPvForTrayType(string aTrayType)
		{
			switch (aTrayType)
			{
			case "MVG":
				PushValveType.RawValue = "MPV";
				break;
			case "MMVG":
				PushValveType.RawValue = "MMPV";
				break;
			case "SVG":
				PushValveType.RawValue = "SPV";
				break;
			default:
				PushValveType.RawValue = "MPV";
				break;
			}
		}

		public void SetDefaultZoneActivity(CTrayGeometry aGeometry)
		{
			double num = aGeometry.FlowpathLengthA.SI;
			if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 1)
			{
				num = Math.Max(num, aGeometry.FlowpathLengthB.SI);
			}
			if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 2)
			{
				num = Math.Max(num, aGeometry.FlowpathLengthC.SI);
			}
			if (aGeometry.NumberOfPasses.get_RawValue(aForceThrough: false) > 3)
			{
				num = Math.Max(num, aGeometry.FlowpathLengthD.SI);
			}
			this.get_ZoneActive(1).RawValue = false;
			this.get_ZoneActive(2).RawValue = aGeometry.ConstrictionFactorBottom.SI < 0.7;
			this.get_ZoneActive(3).RawValue = false;
			this.get_ZoneActive(4).RawValue = aGeometry.ConstrictionFactorBottom.SI < 0.7;
			this.get_ZoneActive(5).RawValue = false;
			this.get_ZoneActive(6).RawValue = num > 1500.0;
		}

		public double ValveAreaSI()
		{
			return PushValveType.RawValue switch
			{
				"NONE" => 0.0, 
				"MMPV" => (13.33 + PushValveLift.SI) * PushValveLift.SI, 
				"SPV" => (30.0 + PushValveLift.SI) * PushValveLift.SI, 
				_ => (20.0 + PushValveLift.SI) * PushValveLift.SI, 
			};
		}

		private void SetPushValvesNone()
		{
			mPushValveType.RawValue = "NONE";
			mPushValveLift.US = 0.0;
			ClearPushValveCount();
		}

		private void ZoneActiveChanged(object aSender, ValueChangedEventArgs<bool> aEventArgs)
		{
			short num = 1;
			checked
			{
				do
				{
					if (aSender.Equals(mZoneActive[num]) && !mZoneActive[num].RawValue)
					{
						mPushValvesPanelA[num].IsUserInput = false;
						mPushValvesPanelB[num].IsUserInput = false;
						mPushValvesPanelC[num].IsUserInput = false;
						mPushValvesPanelD[num].IsUserInput = false;
					}
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
			}
		}
	}
}
