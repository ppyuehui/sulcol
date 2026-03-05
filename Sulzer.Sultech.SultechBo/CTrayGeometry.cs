using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayGeometry : ISerializable, IGeometry
	{
		private string mGeometryName;

		private CValue mNTSReq;

		private CValue mDiameter;

		private CValue mThickness;

		private CValue mEfficency;

		private CValue mNumberOfTrays;

		[AccessedThroughProperty("mTrayType")]
		private CStringValue _mTrayType;

		[AccessedThroughProperty("mNumberOfPasses")]
		private CIntegerValue _mNumberOfPasses;

		[AccessedThroughProperty("mTraySpacing")]
		private CValue _mTraySpacing;

		private CValue mNumberOfPerforations;

		private CValue mOpenArea;

		[AccessedThroughProperty("mValveLift")]
		private CValue _mValveLift;

		private CValue mValveThickness;

		private CValue mValveThicknessLightValves;

		private CValue mValveRatioHeavyValves;

		[AccessedThroughProperty("mDowncomerType")]
		private CStringValue _mDowncomerType;

		private CValue mDCSpoutArea;

		private CValue mDCSpoutAreaSide;

		private CValue mDCSpoutAreaCenter;

		private CValue mDCSpoutAreaOffCenter;

		private CValue mMaxSpoutVelocity;

		private CStringValue mSpoutLoadCaseName;

		private CStringValue mSideDowncomerSpoutDesign;

		private CStringValue mCenterDowncomerSpoutDesign;

		private CStringValue mOffCenterDowncomerSpoutDesign;

		private CStringValue mProcessRequirements;

		private CStringValue mMaterialType;

		private string mGeometryId;

		private bool mIsSweptBack;

		private CStringValue mWeirType;

		private CValue mSweptBackA;

		private CValue mSweptBackB;

		private CValue mSweptBackS;

		private bool mHasFlowEnhancer;

		private CBoolValue mHasVaporTunnel;

		private CValue mOffCenterDistanceTop;

		private CValue mOffCenterDistanceBtm;

		private CColDowncomer mColDowncomer;

		private CIntegerValue mCartridgeIndex;

		private CValue mValveDensity;

		private CValue mBubblingArea;

		private CValue mSlotArea;

		private CValue mSlotAreaOne;

		private CValue mRiserArea;

		private CBoolValue mFPAsInput;

		private CBoolValue mNTSAsInput;

		private CValue mTowerArea;

		private CValue mConstrictionFactorTop;

		private CValue mConstrictionFactorBottom;

		private CValue mFlowpathLengthA;

		private CValue mFlowpathLengthB;

		private CValue mFlowpathLengthC;

		private CValue mFlowpathLengthD;

		private CValue mActiveAreaA;

		private CValue mActiveAreaB;

		private CValue mActiveAreaC;

		private CValue mActiveAreaD;

		private CBoolValue mHasManhole;

		private CStringValue mDowncomerDesign;

		private CFlowEnhancers mFlowEnhancers;

		private CZBar mZBar;

		private CModarcData mModarcData;

		private CalmingSection mCalmingSection;

		private BaffleTray mBaffleTray;

		public bool calculateMaxSpoutVelocity;

		private virtual CStringValue mTrayType
		{
			get
			{
				return _mTrayType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringValue.ChangedEventHandler obj = mTrayType_Changed;
				if (_mTrayType != null)
				{
					_mTrayType.Changed -= obj;
				}
				_mTrayType = value;
				if (_mTrayType != null)
				{
					_mTrayType.Changed += obj;
				}
			}
		}

		private virtual CIntegerValue mNumberOfPasses
		{
			get
			{
				return _mNumberOfPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mNumberOfPasses_Changed;
				if (_mNumberOfPasses != null)
				{
					_mNumberOfPasses.Changed -= obj;
				}
				_mNumberOfPasses = value;
				if (_mNumberOfPasses != null)
				{
					_mNumberOfPasses.Changed += obj;
				}
			}
		}

		private virtual CValue mTraySpacing
		{
			get
			{
				return _mTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mTraySpacing_Changed;
				if (_mTraySpacing != null)
				{
					_mTraySpacing.Changed -= obj;
				}
				_mTraySpacing = value;
				if (_mTraySpacing != null)
				{
					_mTraySpacing.Changed += obj;
				}
			}
		}

		private virtual CValue mValveLift
		{
			get
			{
				return _mValveLift;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mValveLift_Changed;
				if (_mValveLift != null)
				{
					_mValveLift.Changed -= obj;
				}
				_mValveLift = value;
				if (_mValveLift != null)
				{
					_mValveLift.Changed += obj;
				}
			}
		}

		private virtual CStringValue mDowncomerType
		{
			get
			{
				return _mDowncomerType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringValue.ChangedEventHandler obj = mDowncomerType_Changed;
				if (_mDowncomerType != null)
				{
					_mDowncomerType.Changed -= obj;
				}
				_mDowncomerType = value;
				if (_mDowncomerType != null)
				{
					_mDowncomerType.Changed += obj;
				}
			}
		}

		public CFlowEnhancers FlowEnhancers => mFlowEnhancers;

		public CZBar zBar => mZBar;

		public CStringValue DowncomerDesign => mDowncomerDesign;

		public CModarcData ModarcData => mModarcData;

		internal CalmingSection CalmingSection => mCalmingSection;

		internal BaffleTray BaffleTray => mBaffleTray;

		public CValue BubblingAreaInPercent
		{
			get
			{
				CValue cValue = ValueFactory.CreatePercentValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "__", "__");
				cValue.US = mBubblingArea.US / mTowerArea.US * 100.0;
				return cValue;
			}
		}

		public CValue TowerArea => mTowerArea;

		public CBoolValue FractionalPerforationAsInput => mFPAsInput;

		public CBoolValue NTSAsInput => mNTSAsInput;

		public CColDowncomer Downcomers => mColDowncomer;

		public CDowncomer downcomer
		{
			get
			{
				if (mColDowncomer.get_Contains(Conversions.ToString((int)aDowncomerSide)))
				{
					return mColDowncomer[Conversions.ToString((int)aDowncomerSide)];
				}
				return null;
			}
		}

		public CIntegerValue CartridgeIndex => mCartridgeIndex;

		public CValue OffCenterDistanceTop => mOffCenterDistanceTop;

		public CValue OffCenterDistanceBtm => mOffCenterDistanceBtm;

		public CBoolValue HasVaporTunnel => mHasVaporTunnel;

		public bool IsCustomDcDesign
		{
			get
			{
				string rawValue = mDowncomerType.RawValue;
				if (Operators.CompareString(rawValue, "CUSTOM", TextCompare: false) == 0)
				{
					return true;
				}
				return false;
			}
		}

		public bool IsModarcDcDesign
		{
			get
			{
				string rawValue = mDowncomerType.RawValue;
				if (Operators.CompareString(rawValue, "MODARC", TextCompare: false) == 0)
				{
					return true;
				}
				return false;
			}
		}

		public bool IsShellCsDesign
		{
			get
			{
				string rawValue = mDowncomerType.RawValue;
				if (Operators.CompareString(rawValue, "CS NORMAL", TextCompare: false) == 0 || Operators.CompareString(rawValue, "CS HIFI", TextCompare: false) == 0)
				{
					return true;
				}
				return false;
			}
		}

		public bool IsBaffleTrayDesign
		{
			get
			{
				switch (mTrayType.RawValue)
				{
				case "Baffle Tray":
				case "DiDo Tray":
				case "Dualflow":
				case "Showerdeck":
					return true;
				default:
					return false;
				}
			}
		}

		[Obsolete("This Property is not used any more, use FlowEnhancers.XxxxxxxSet")]
		public bool HasFlowEnhancer
		{
			get
			{
				return mHasFlowEnhancer;
			}
			set
			{
				mHasFlowEnhancer = value;
			}
		}

		public CBoolValue HasManhole
		{
			get
			{
				return mHasManhole;
			}
			set
			{
				mHasManhole = value;
			}
		}

		public CValue SweptBackS => mSweptBackS;

		public CValue SweptBackB => mSweptBackB;

		public CValue SweptBackA => mSweptBackA;

		public CStringValue WeirType => mWeirType;

		public bool IsSweptBack => Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(mWeirType.ValueAsString, "Swept Back", TextCompare: false) == 0, true, false));

		public bool IsShowerTray
		{
			get
			{
				string rawValue = mTrayType.RawValue;
				if (Operators.CompareString(rawValue, "Showerdeck", TextCompare: false) == 0)
				{
					return true;
				}
				return false;
			}
		}

		public string GeometryId
		{
			get
			{
				return mGeometryId;
			}
			set
			{
				mGeometryId = value;
			}
		}

		public CStringValue MaterialType => mMaterialType;

		public CValue DCSpoutArea
		{
			get
			{
				return mDCSpoutArea;
			}
			set
			{
				mDCSpoutArea = value;
			}
		}

		public CValue DCSpoutAreaSide
		{
			get
			{
				return mDCSpoutAreaSide;
			}
			set
			{
				mDCSpoutAreaSide = value;
				this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).SpoutArea.US = value.US;
			}
		}

		public CValue DCSpoutAreaCenter
		{
			get
			{
				return mDCSpoutAreaCenter;
			}
			set
			{
				mDCSpoutAreaCenter = value;
				this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).SpoutArea.US = value.US;
			}
		}

		public CValue DCSpoutAreaOffCenter
		{
			get
			{
				return mDCSpoutAreaOffCenter;
			}
			set
			{
				mDCSpoutAreaOffCenter = value;
				this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).SpoutArea.US = value.US;
			}
		}

		public CValue MaxSpoutVelocity => mMaxSpoutVelocity;

		public CStringValue SpoutLoadCaseName => mSpoutLoadCaseName;

		public CFluidElement SpoutFluidElement
		{
			get
			{
				CFluidElement cFluidElement = null;
				CSection sectionByGeometry = mdlSulcolGlobals.gProject.SectionController.GetSectionByGeometry(this);
				if (sectionByGeometry != null)
				{
					IEnumerator enumerator = default(IEnumerator);
					try
					{
						enumerator = sectionByGeometry.fluidData.fluidElements.GetEnumerator();
						while (enumerator.MoveNext())
						{
							CFluidElement cFluidElement2 = (CFluidElement)enumerator.Current;
							if (Operators.CompareString(cFluidElement2.Description.RawValue, SpoutLoadCaseName.RawValue, TextCompare: false) == 0)
							{
								cFluidElement = cFluidElement2;
								break;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					if (cFluidElement == null)
					{
						cFluidElement = sectionByGeometry.fluidData.GetFlowMaxLiq();
						SpoutLoadCaseName.RawValue = cFluidElement.Description.RawValue;
					}
				}
				return cFluidElement;
			}
		}

		public CStringValue SideDowncomerSpoutDesign => mSideDowncomerSpoutDesign;

		public CStringValue CenterDowncomerSpoutDesign => mCenterDowncomerSpoutDesign;

		public CStringValue OffCenterDowncomerSpoutDesign => mOffCenterDowncomerSpoutDesign;

		public CStringValue ProcessRequirements => mProcessRequirements;

		public CValue FlowpathLengthA => mFlowpathLengthA;

		public CValue FlowpathLengthB => mFlowpathLengthB;

		public CValue FlowpathLengthC => mFlowpathLengthC;

		public CValue FlowpathLengthD => mFlowpathLengthD;

		public CValue ActiveAreaA => mActiveAreaA;

		public CValue ActiveAreaB => mActiveAreaB;

		public CValue ActiveAreaC => mActiveAreaC;

		public CValue ActiveAreaD => mActiveAreaD;

		public CStringValue DowncomerType => mDowncomerType;

		public CValue ValveThickness => mValveThickness;

		public CValue ValveThicknessLightValves => mValveThicknessLightValves;

		public CValue ValveRatioHeavyValves => mValveRatioHeavyValves;

		public CValue ValveLift => mValveLift;

		public CValue NumberOfPerforations => mNumberOfPerforations;

		public CValue TraySpacing => mTraySpacing;

		public CIntegerValue NumberOfPasses => mNumberOfPasses;

		public CStringValue TrayType => mTrayType;

		public CValue NumberOfTrays => mNumberOfTrays;

		public CValue Efficency => mEfficency;

		public CValue Thickness => mThickness;

		public CValue Diameter
		{
			get
			{
				SetOffCenterDistanceConstraints();
				return mDiameter;
			}
		}

		public CValue NTSReq => mNTSReq;

		public string GeometryName
		{
			get
			{
				return mGeometryName;
			}
			set
			{
				mGeometryName = value;
			}
		}

		public double FractionalPerforation
		{
			get
			{
				return mOpenArea.US / 100.0;
			}
			set
			{
				mOpenArea.US = value * 100.0;
			}
		}

		public CValue ValveDensity => mValveDensity;

		public CValue OpenArea => mOpenArea;

		public CValue BubblingArea => mBubblingArea;

		public CValue SlotArea => mSlotArea;

		public CValue SlotAreaOne => mSlotAreaOne;

		public CValue RiserArea => mRiserArea;

		public CValue ConstrictionFactorTop => mConstrictionFactorTop;

		public CValue ConstrictionFactorBottom => mConstrictionFactorBottom;

		private string ValveType
		{
			get
			{
				string result = string.Empty;
				switch (mDowncomerType.RawValue)
				{
				case "STANDARD":
				case "CUSTOM":
					result = mTrayType.RawValue;
					break;
				case "TRUNCATED":
					result = mTrayType.RawValue + "T";
					break;
				case "CARTRIDGE":
					result = mTrayType.RawValue + "C";
					break;
				case "MODARC":
					result = mTrayType.RawValue + "M";
					break;
				case "CS NORMAL":
				case "CS HIFI":
					result = "S" + mTrayType.RawValue;
					break;
				}
				return result;
			}
		}

		private string GeneralTrayType
		{
			get
			{
				string result = string.Empty;
				switch (mDowncomerType.RawValue)
				{
				case "STANDARD":
				case "CUSTOM":
					result = "Conventional";
					break;
				case "TRUNCATED":
					result = "VGPlus";
					break;
				case "CARTRIDGE":
					result = "Cartridge";
					break;
				case "MODARC":
					result = "Modarc";
					break;
				case "CS NORMAL":
				case "CS HIFI":
					result = "Shell";
					break;
				}
				return result;
			}
		}

		public void SetDowncomer(mdlSulcolGlobals.eDowncomerSide aDowncomerSide, CDowncomer aDc)
		{
			mColDowncomer.SetItem(Conversions.ToString((int)aDowncomerSide), aDc);
		}

		public IGeometry Copy()
		{
			CTrayGeometry cTrayGeometry = new CTrayGeometry();
			string newKey = CProject.KeyProvider.GetNewKey("Tray");
			cTrayGeometry.Init(newKey, newKey);
			CTrayGeometry cTrayGeometry2 = cTrayGeometry;
			cTrayGeometry2.BubblingArea.US = BubblingArea.US;
			cTrayGeometry2.CartridgeIndex.set_RawValue(aForceThrough: false, CartridgeIndex.get_RawValue(aForceThrough: false));
			cTrayGeometry2.CenterDowncomerSpoutDesign.RawValue = CenterDowncomerSpoutDesign.RawValue;
			cTrayGeometry2.ConstrictionFactorBottom.US = ConstrictionFactorBottom.US;
			cTrayGeometry2.ConstrictionFactorTop.US = ConstrictionFactorTop.US;
			cTrayGeometry2.DCSpoutArea.US = DCSpoutArea.US;
			cTrayGeometry2.DCSpoutArea.IsUserInput = DCSpoutArea.IsUserInput;
			cTrayGeometry2.DCSpoutAreaSide.US = DCSpoutAreaSide.US;
			cTrayGeometry2.DCSpoutAreaSide.IsUserInput = DCSpoutAreaSide.IsUserInput;
			cTrayGeometry2.DCSpoutAreaCenter.US = DCSpoutAreaCenter.US;
			cTrayGeometry2.DCSpoutAreaCenter.IsUserInput = DCSpoutAreaCenter.IsUserInput;
			cTrayGeometry2.DCSpoutAreaOffCenter.US = DCSpoutAreaOffCenter.US;
			cTrayGeometry2.DCSpoutAreaOffCenter.IsUserInput = DCSpoutAreaOffCenter.IsUserInput;
			cTrayGeometry2.Diameter.US = Diameter.US;
			cTrayGeometry2.DowncomerDesign.RawValue = DowncomerDesign.RawValue;
			cTrayGeometry2.DowncomerType.RawValue = string.Empty;
			cTrayGeometry2.DowncomerType.RawValue = DowncomerType.RawValue;
			cTrayGeometry2.Efficency.US = Efficency.US;
			cTrayGeometry2.FractionalPerforation = FractionalPerforation;
			cTrayGeometry2.FractionalPerforationAsInput.RawValue = FractionalPerforationAsInput.RawValue;
			cTrayGeometry2.HasManhole.RawValue = HasManhole.RawValue;
			cTrayGeometry2.HasVaporTunnel.RawValue = HasVaporTunnel.RawValue;
			cTrayGeometry2.WeirType.RawValue = WeirType.RawValue;
			cTrayGeometry2.MaterialType.RawValue = MaterialType.RawValue;
			cTrayGeometry2.MaxSpoutVelocity.US = MaxSpoutVelocity.US;
			cTrayGeometry2.NTSAsInput.RawValue = NTSAsInput.RawValue;
			cTrayGeometry2.NTSReq.US = NTSReq.US;
			cTrayGeometry2.NumberOfPasses.set_RawValue(aForceThrough: false, NumberOfPasses.get_RawValue(aForceThrough: false));
			cTrayGeometry2.NumberOfPerforations.US = NumberOfPerforations.US;
			cTrayGeometry2.NumberOfTrays.US = NumberOfTrays.US;
			cTrayGeometry2.OffCenterDistanceBtm.US = OffCenterDistanceBtm.US;
			cTrayGeometry2.OffCenterDistanceTop.US = OffCenterDistanceTop.US;
			cTrayGeometry2.OffCenterDowncomerSpoutDesign.RawValue = OffCenterDowncomerSpoutDesign.RawValue;
			cTrayGeometry2.OpenArea.US = OpenArea.US;
			cTrayGeometry2.ProcessRequirements.RawValue = ProcessRequirements.RawValue;
			cTrayGeometry2.RiserArea.US = RiserArea.US;
			cTrayGeometry2.SideDowncomerSpoutDesign.RawValue = SideDowncomerSpoutDesign.RawValue;
			cTrayGeometry2.SlotArea.US = SlotArea.US;
			cTrayGeometry2.SlotAreaOne.US = SlotAreaOne.US;
			cTrayGeometry2.SpoutLoadCaseName.RawValue = SpoutLoadCaseName.RawValue;
			cTrayGeometry2.SweptBackA.US = SweptBackA.US;
			cTrayGeometry2.SweptBackB.US = SweptBackB.US;
			cTrayGeometry2.SweptBackS.US = SweptBackS.US;
			cTrayGeometry2.Thickness.US = Thickness.US;
			cTrayGeometry2.TowerArea.US = TowerArea.US;
			cTrayGeometry2.TraySpacing.US = TraySpacing.US;
			cTrayGeometry2.TrayType.RawValue = TrayType.RawValue;
			cTrayGeometry2.ValveDensity.US = ValveDensity.US;
			cTrayGeometry2.ValveLift.US = ValveLift.US;
			cTrayGeometry2.ValveThickness.US = ValveThickness.US;
			cTrayGeometry2.WeirType.RawValue = WeirType.RawValue;
			cTrayGeometry2.FlowpathLengthA.set_RawValue(mdlSulcolGlobals.UnitType.US, FlowpathLengthA.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.ActiveAreaA.set_RawValue(mdlSulcolGlobals.UnitType.US, ActiveAreaA.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.FlowpathLengthB.set_RawValue(mdlSulcolGlobals.UnitType.US, FlowpathLengthB.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.ActiveAreaB.set_RawValue(mdlSulcolGlobals.UnitType.US, ActiveAreaB.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.FlowpathLengthC.set_RawValue(mdlSulcolGlobals.UnitType.US, FlowpathLengthC.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.ActiveAreaC.set_RawValue(mdlSulcolGlobals.UnitType.US, ActiveAreaC.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.FlowpathLengthD.set_RawValue(mdlSulcolGlobals.UnitType.US, FlowpathLengthD.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.ActiveAreaD.set_RawValue(mdlSulcolGlobals.UnitType.US, ActiveAreaD.get_RawValue(mdlSulcolGlobals.UnitType.US));
			cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).GetDataFromTemplateDowncomer(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide));
			cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).GetDataFromTemplateDowncomer(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter));
			cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).GetDataFromTemplateDowncomer(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter));
			cTrayGeometry2.zBar.GetDataFromTemplateZBar(zBar);
			cTrayGeometry2.FlowEnhancers.GetDataFromTemplateFlowEnhancers(FlowEnhancers);
			switch (cTrayGeometry2.DowncomerType.RawValue)
			{
			case "MODARC":
				cTrayGeometry2.ModarcData.GetValuesFromModarcData(ModarcData, cTrayGeometry);
				break;
			case "CS HIFI":
			case "CS NORMAL":
				cTrayGeometry2.CalmingSection.GetDataFromTemplateCalmingSection(CalmingSection);
				break;
			}
			cTrayGeometry2.BaffleTray.GetDataFromTemplateBaffleTray(BaffleTray);
			cTrayGeometry2 = null;
			return cTrayGeometry;
		}

		IGeometry IGeometry.Copy()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Copy
			return this.Copy();
		}

		public Collection Values()
		{
			Collection collection = new Collection();
			collection.Add(mDiameter);
			collection.Add(mNTSReq);
			collection.Add(mNumberOfTrays);
			collection.Add(mThickness);
			collection.Add(mEfficency);
			collection.Add(mTraySpacing);
			collection.Add(mNumberOfPerforations);
			collection.Add(mOpenArea);
			collection.Add(mValveLift);
			collection.Add(mValveThickness);
			collection.Add(mValveThicknessLightValves);
			collection.Add(mValveRatioHeavyValves);
			collection.Add(mDCSpoutArea);
			collection.Add(mDCSpoutAreaSide);
			collection.Add(mDCSpoutAreaCenter);
			collection.Add(mDCSpoutAreaOffCenter);
			collection.Add(mMaxSpoutVelocity);
			collection.Add(mSweptBackA);
			collection.Add(mSweptBackB);
			collection.Add(mSweptBackS);
			collection.Add(mOffCenterDistanceBtm);
			collection.Add(mOffCenterDistanceTop);
			collection.Add(mValveDensity);
			collection.Add(mBubblingArea);
			collection.Add(mSlotArea);
			collection.Add(mSlotAreaOne);
			collection.Add(mRiserArea);
			collection.Add(mConstrictionFactorTop);
			collection.Add(mConstrictionFactorBottom);
			collection.Add(mTowerArea);
			collection.Add(mFlowpathLengthA);
			collection.Add(mFlowpathLengthB);
			collection.Add(mFlowpathLengthC);
			collection.Add(mFlowpathLengthD);
			collection.Add(mActiveAreaA);
			collection.Add(mActiveAreaB);
			collection.Add(mActiveAreaC);
			collection.Add(mActiveAreaD);
			return collection;
		}

		public void Init(string aGeometryName, string aGeometryId)
		{
			mGeometryName = aGeometryName;
			mGeometryId = aGeometryId;
		}

		void IGeometry.Init(string aGeometryName, string aGeometryId)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Init
			this.Init(aGeometryName, aGeometryId);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			short fileVersion = aXmlSerializer.FileVersion;
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			if (Operators.CompareString(Strings.Left(aXmlSerializer.FileRevision, 1), "1", TextCompare: false) == 0)
			{
				mTrayType.RawValue = Conversions.ToString(cXmlSerializer.ReadField("TrayType"));
				mNumberOfPasses.set_RawValue(aForceThrough: false, Conversions.ToShort(cXmlSerializer.ReadField("NumberOfPasses")));
				switch (Conversions.ToShort(cXmlSerializer.ReadField("DowncomerType")))
				{
				case 1:
					mDowncomerType.RawValue = "STANDARD";
					break;
				case 2:
					mDowncomerType.RawValue = "TRUNCATED";
					break;
				case 3:
					mDowncomerType.RawValue = "CARTRIDGE";
					break;
				}
				mMaterialType.RawValue = Conversions.ToString(cXmlSerializer.ReadField("MaterialType"));
				mCartridgeIndex.set_RawValue(aForceThrough: false, Conversions.ToShort(cXmlSerializer.ReadField("CartridgeIndex")));
			}
			else
			{
				cXmlSerializer.ReadSerializable("TrayType", mTrayType);
				cXmlSerializer.ReadSerializable("NumberOfPasses", mNumberOfPasses);
				cXmlSerializer.ReadSerializable("DowncomerType", mDowncomerType);
				cXmlSerializer.ReadSerializable("MaterialType", mMaterialType);
				if (fileVersion < 6206 && (fileVersion < 2030 || fileVersion >= 5000))
				{
					if (fileVersion < 2000)
					{
						mWeirType.RawValue = Conversions.ToString(Interaction.IIf(Conversions.ToBoolean(cXmlSerializer.ReadField("IsSweptBack")), "Swept Back", "Normal"));
					}
					else
					{
						CBoolValue cBoolValue = new CBoolValue();
						cXmlSerializer.ReadSerializable("IsSweptBack", cBoolValue);
						mWeirType.RawValue = Conversions.ToString(Interaction.IIf(cBoolValue.RawValue, "Swept Back", "Normal"));
					}
				}
				else
				{
					cXmlSerializer.ReadSerializable("WeirType", mWeirType);
				}
				cXmlSerializer.ReadSerializable("CartridgeIndex", mCartridgeIndex);
			}
			mGeometryName = Conversions.ToString(cXmlSerializer.ReadField("GeometryName"));
			mGeometryId = Conversions.ToString(cXmlSerializer.ReadField("GeometryId"));
			if (fileVersion < 6206)
			{
				mHasVaporTunnel = new CBoolValue();
				mHasVaporTunnel.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("HasVaporTunnel"));
				mNTSAsInput.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("NTSAsInput"));
				mFPAsInput.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("FPAsInput"));
			}
			else
			{
				cXmlSerializer.ReadSerializable("HasVaporTunnel", mHasVaporTunnel);
			}
			mHasFlowEnhancer = Conversions.ToBoolean(cXmlSerializer.ReadField("HasFlowEnhancer"));
			cXmlSerializer.ReadSerializable("FPAsInput", mFPAsInput);
			cXmlSerializer.ReadSerializable("NTSAsInput", mNTSAsInput);
			cXmlSerializer.ReadSerializable("NTSReq", mNTSReq);
			cXmlSerializer.ReadSerializable("NumberOfTrays", mNumberOfTrays);
			cXmlSerializer.ReadSerializable("OpenArea", mOpenArea);
			cXmlSerializer.ReadSerializable("Diameter", mDiameter);
			cXmlSerializer.ReadSerializable("Thickness", mThickness);
			cXmlSerializer.ReadSerializable("Efficency", mEfficency);
			cXmlSerializer.ReadSerializable("TraySpacing", mTraySpacing);
			cXmlSerializer.ReadSerializable("NumberOfPerforations", mNumberOfPerforations);
			cXmlSerializer.ReadSerializable("ValveLift", mValveLift);
			cXmlSerializer.ReadSerializable("ValveThickness", mValveThickness);
			if (((double)aXmlSerializer.FileVersion < Conversions.ToDouble("7019") && aXmlSerializer.FileVersion > 6000) || (double)aXmlSerializer.FileVersion < Conversions.ToDouble("3101"))
			{
				mValveThicknessLightValves.US = mValveThickness.US;
				mValveRatioHeavyValves.US = 100.0;
			}
			else
			{
				cXmlSerializer.ReadSerializable("ValveThicknessLightValves", mValveThicknessLightValves);
				cXmlSerializer.ReadSerializable("ValveRatioHeavyValves", mValveRatioHeavyValves);
			}
			cXmlSerializer.ReadSerializable("DCSpoutArea", mDCSpoutArea);
			if (fileVersion < 6300)
			{
				mDCSpoutAreaSide.US = mDCSpoutArea.US;
				mDCSpoutAreaCenter.US = mDCSpoutArea.US;
				mDCSpoutAreaOffCenter.US = mDCSpoutArea.US;
				calculateMaxSpoutVelocity = true;
				mMaxSpoutVelocity.SI = 0.5;
				mSideDowncomerSpoutDesign.RawValue = "Multi Bridge";
				mCenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
				mOffCenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
				mProcessRequirements.RawValue = "Standard";
			}
			else
			{
				cXmlSerializer.ReadSerializable("DCSpoutAreaSide", mDCSpoutAreaSide);
				cXmlSerializer.ReadSerializable("DCSpoutAreaCenter", mDCSpoutAreaCenter);
				cXmlSerializer.ReadSerializable("DCSpoutAreaOffCenter", mDCSpoutAreaOffCenter);
				cXmlSerializer.ReadSerializable("MaxSpoutVelocity", mMaxSpoutVelocity);
				cXmlSerializer.ReadSerializable("SpoutLoadCaseName", mSpoutLoadCaseName);
				cXmlSerializer.ReadSerializable("SideDowncomerSpoutDesign", mSideDowncomerSpoutDesign);
				if (fileVersion < 6317)
				{
					mCenterDowncomerSpoutDesign.RawValue = mSideDowncomerSpoutDesign.RawValue;
					mOffCenterDowncomerSpoutDesign.RawValue = mSideDowncomerSpoutDesign.RawValue;
				}
				else
				{
					cXmlSerializer.ReadSerializable("CenterDowncomerSpoutDesign", mCenterDowncomerSpoutDesign);
					cXmlSerializer.ReadSerializable("OffCenterDowncomerSpoutDesign", mOffCenterDowncomerSpoutDesign);
				}
				cXmlSerializer.ReadSerializable("ProcessRequirements", mProcessRequirements);
			}
			cXmlSerializer.ReadSerializable("SweptBackA", mSweptBackA);
			cXmlSerializer.ReadSerializable("SweptBackB", mSweptBackB);
			cXmlSerializer.ReadSerializable("SweptBackS", mSweptBackS);
			if (fileVersion < 6206 && (fileVersion < 2030 || fileVersion >= 5000))
			{
				cXmlSerializer.ReadSerializable("OffCenterDistance", mOffCenterDistanceTop);
				mOffCenterDistanceBtm = mOffCenterDistanceTop;
			}
			else
			{
				cXmlSerializer.ReadSerializable("OffCenterDistanceTop", mOffCenterDistanceTop);
				cXmlSerializer.ReadSerializable("OffCenterDistanceBtm", mOffCenterDistanceBtm);
			}
			cXmlSerializer.ReadSerializable("ColDownComer", mColDowncomer);
			cXmlSerializer.ReadSerializable("ValveDensity", mValveDensity);
			cXmlSerializer.ReadSerializable("BubblingArea", mBubblingArea);
			cXmlSerializer.ReadSerializable("SlotArea", mSlotArea);
			cXmlSerializer.ReadSerializable("SlotAreaOne", mSlotAreaOne);
			cXmlSerializer.ReadSerializable("RiserArea", mRiserArea);
			cXmlSerializer.ReadSerializable("ConstrictionFactorTop", mConstrictionFactorTop);
			cXmlSerializer.ReadSerializable("ConstrictionFactorBottom", mConstrictionFactorBottom);
			cXmlSerializer.ReadSerializable("TowerArea", mTowerArea);
			cXmlSerializer.ReadSerializable("DowncomerDesign", mDowncomerDesign);
			cXmlSerializer.ReadSerializable("HasManhole", mHasManhole);
			cXmlSerializer.ReadSerializable("ZBar", mZBar);
			cXmlSerializer.ReadSerializable("FlowEnhancers", mFlowEnhancers);
			if (fileVersion > 7018)
			{
				cXmlSerializer.ReadSerializable("FlowpathLengthPanelA", mFlowpathLengthA);
				cXmlSerializer.ReadSerializable("FlowpathLengthPanelB", mFlowpathLengthB);
				cXmlSerializer.ReadSerializable("FlowpathLengthPanelC", mFlowpathLengthC);
				cXmlSerializer.ReadSerializable("FlowpathLengthPanelD", mFlowpathLengthD);
				cXmlSerializer.ReadSerializable("ActiveAreaPanelA", mActiveAreaA);
				cXmlSerializer.ReadSerializable("ActiveAreaPanelB", mActiveAreaB);
				cXmlSerializer.ReadSerializable("ActiveAreaPanelC", mActiveAreaC);
				cXmlSerializer.ReadSerializable("ActiveAreaPanelD", mActiveAreaD);
				cXmlSerializer.ReadSerializable("ModarcData", mModarcData);
				cXmlSerializer.ReadSerializable("ShellCalmingSection", mCalmingSection);
				if (IsBaffleTrayDesign)
				{
					cXmlSerializer.ReadSerializable("BaffleTray", mBaffleTray);
				}
			}
			cXmlSerializer = null;
			SetRecPanDepthConstraints();
			SetValveDensityConstraints();
			SetValveLiftConstraints();
			SetOffCenterDistanceConstraints();
			SetValuesNaAccordingToType();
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
			cXmlSerializer.WriteField("GeometryName", mGeometryName);
			cXmlSerializer.WriteSerializable("NTSReq", mNTSReq);
			cXmlSerializer.WriteSerializable("NumberOfTrays", mNumberOfTrays);
			cXmlSerializer.WriteField("GeometryId", mGeometryId);
			cXmlSerializer.WriteSerializable("HasVaporTunnel", mHasVaporTunnel);
			cXmlSerializer.WriteField("HasFlowEnhancer", mHasFlowEnhancer);
			cXmlSerializer.WriteSerializable("FPAsInput", mFPAsInput);
			cXmlSerializer.WriteSerializable("NTSAsInput", mNTSAsInput);
			cXmlSerializer.WriteSerializable("CartridgeIndex", mCartridgeIndex);
			cXmlSerializer.WriteSerializable("TrayType", mTrayType);
			cXmlSerializer.WriteSerializable("NumberOfPasses", mNumberOfPasses);
			cXmlSerializer.WriteSerializable("DowncomerType", mDowncomerType);
			cXmlSerializer.WriteSerializable("MaterialType", mMaterialType);
			cXmlSerializer.WriteSerializable("WeirType", mWeirType);
			cXmlSerializer.WriteSerializable("NTSReq", mNTSReq);
			cXmlSerializer.WriteSerializable("NumberOfTrays", mNumberOfTrays);
			cXmlSerializer.WriteSerializable("Diameter", mDiameter);
			cXmlSerializer.WriteSerializable("Thickness", mThickness);
			cXmlSerializer.WriteSerializable("Efficency", mEfficency);
			cXmlSerializer.WriteSerializable("TraySpacing", mTraySpacing);
			cXmlSerializer.WriteSerializable("NumberOfPerforations", mNumberOfPerforations);
			cXmlSerializer.WriteSerializable("OpenArea", mOpenArea);
			cXmlSerializer.WriteSerializable("ValveLift", mValveLift);
			cXmlSerializer.WriteSerializable("ValveThickness", mValveThickness);
			cXmlSerializer.WriteSerializable("ValveThicknessLightValves", mValveThicknessLightValves);
			cXmlSerializer.WriteSerializable("ValveRatioHeavyValves", mValveRatioHeavyValves);
			cXmlSerializer.WriteSerializable("DCSpoutArea", mDCSpoutArea);
			cXmlSerializer.WriteSerializable("DCSpoutAreaSide", mDCSpoutAreaSide);
			cXmlSerializer.WriteSerializable("DCSpoutAreaCenter", mDCSpoutAreaCenter);
			cXmlSerializer.WriteSerializable("DCSpoutAreaOffCenter", mDCSpoutAreaOffCenter);
			cXmlSerializer.WriteSerializable("MaxSpoutVelocity", mMaxSpoutVelocity);
			cXmlSerializer.WriteSerializable("SpoutLoadCaseName", mSpoutLoadCaseName);
			cXmlSerializer.WriteSerializable("SideDowncomerSpoutDesign", mSideDowncomerSpoutDesign);
			cXmlSerializer.WriteSerializable("CenterDowncomerSpoutDesign", mCenterDowncomerSpoutDesign);
			cXmlSerializer.WriteSerializable("OffCenterDowncomerSpoutDesign", mOffCenterDowncomerSpoutDesign);
			cXmlSerializer.WriteSerializable("ProcessRequirements", mProcessRequirements);
			cXmlSerializer.WriteSerializable("SweptBackA", mSweptBackA);
			cXmlSerializer.WriteSerializable("SweptBackB", mSweptBackB);
			cXmlSerializer.WriteSerializable("SweptBackS", mSweptBackS);
			cXmlSerializer.WriteSerializable("OffCenterDistanceTop", mOffCenterDistanceTop);
			cXmlSerializer.WriteSerializable("OffCenterDistanceBtm", mOffCenterDistanceBtm);
			cXmlSerializer.WriteSerializable("ColDownComer", mColDowncomer);
			cXmlSerializer.WriteSerializable("ValveDensity", mValveDensity);
			cXmlSerializer.WriteSerializable("BubblingArea", mBubblingArea);
			cXmlSerializer.WriteSerializable("SlotArea", mSlotArea);
			cXmlSerializer.WriteSerializable("SlotAreaOne", mSlotAreaOne);
			cXmlSerializer.WriteSerializable("RiserArea", mRiserArea);
			cXmlSerializer.WriteSerializable("ConstrictionFactorTop", mConstrictionFactorTop);
			cXmlSerializer.WriteSerializable("ConstrictionFactorBottom", mConstrictionFactorBottom);
			cXmlSerializer.WriteSerializable("TowerArea", mTowerArea);
			cXmlSerializer.WriteSerializable("DowncomerDesign", mDowncomerDesign);
			cXmlSerializer.WriteSerializable("HasManhole", mHasManhole);
			cXmlSerializer.WriteField("ValveType", ValveType);
			cXmlSerializer.WriteField("GeneralTrayType", GeneralTrayType);
			cXmlSerializer.WriteSerializable("ZBar", mZBar);
			cXmlSerializer.WriteSerializable("FlowEnhancers", mFlowEnhancers);
			cXmlSerializer.WriteSerializable("FlowpathLengthPanelA", mFlowpathLengthA);
			cXmlSerializer.WriteSerializable("FlowpathLengthPanelB", mFlowpathLengthB);
			cXmlSerializer.WriteSerializable("FlowpathLengthPanelC", mFlowpathLengthC);
			cXmlSerializer.WriteSerializable("FlowpathLengthPanelD", mFlowpathLengthD);
			cXmlSerializer.WriteSerializable("ActiveAreaPanelA", mActiveAreaA);
			cXmlSerializer.WriteSerializable("ActiveAreaPanelB", mActiveAreaB);
			cXmlSerializer.WriteSerializable("ActiveAreaPanelC", mActiveAreaC);
			cXmlSerializer.WriteSerializable("ActiveAreaPanelD", mActiveAreaD);
			cXmlSerializer.WriteSerializable("ModarcData", mModarcData);
			cXmlSerializer.WriteSerializable("ShellCalmingSection", mCalmingSection);
			if (IsBaffleTrayDesign)
			{
				cXmlSerializer.WriteSerializable("BaffleTray", mBaffleTray);
			}
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void SetOffCenterDistanceConstraints()
		{
			mOffCenterDistanceBtm.ConstraintValueMaxUs = mDiameter.US / 2.0;
			mOffCenterDistanceTop.ConstraintValueMaxUs = mDiameter.US / 2.0;
			mOffCenterDistanceBtm.WarnConstraintValueMaxUs = mDiameter.US / 2.0;
			mOffCenterDistanceTop.WarnConstraintValueMaxUs = mDiameter.US / 2.0;
		}

		private void SetValveLiftConstraints()
		{
			if (mValveLift != null)
			{
				double constraintValueMaxUs = mValveLift.ConstraintValueMaxUs;
				double constraintValueMinUs = mValveLift.ConstraintValueMinUs;
				switch (Strings.UCase(TrayType.RawValue))
				{
				case "LVG":
				case "MVG":
				case "MVGT":
				case "MMVG":
				case "SVG":
					constraintValueMaxUs = 3.0;
					constraintValueMinUs = 0.1;
					break;
				case "SIEVE":
					constraintValueMaxUs = 2.0;
					constraintValueMinUs = 0.08;
					break;
				default:
					constraintValueMaxUs = Limit.BIGGEST_DOUBLE_VALUE;
					constraintValueMinUs = 0.0;
					break;
				}
				mValveLift.ConstraintValueMaxUs = constraintValueMaxUs;
				mValveLift.WarnConstraintValueMaxUs = constraintValueMaxUs;
				mValveLift.ConstraintValueMinUs = constraintValueMinUs;
				mValveLift.WarnConstraintValueMinUs = constraintValueMinUs;
			}
		}

		private void SetValveDensityConstraints()
		{
			if (mValveDensity == null)
			{
				return;
			}
			double num = mValveDensity.ConstraintValueMaxUs;
			double num2 = mValveDensity.ConstraintValueMinUs;
			switch (Strings.UCase(TrayType.RawValue))
			{
			case "LVG":
				num = 6.0;
				num2 = 3.0;
				break;
			case "BDP":
				num = 6.0;
				num2 = 3.0;
				break;
			case "SVG":
				num = 12.0;
				num2 = 6.0;
				break;
			case "BDH":
				num = 12.0;
				num2 = 6.0;
				break;
			case "MVG":
				num = 32.0;
				num2 = 17.0;
				break;
			case "MVGT":
				num = 32.0;
				num2 = 28.0;
				break;
			case "MMVG":
				num = 76.0;
				num2 = 38.0;
				break;
			case "SIEVE":
				num = 10000.0;
				num2 = 0.0;
				break;
			case "RV-1":
				num = 13.0;
				num2 = 6.0;
				break;
			case "RV-4":
				num = 13.0;
				num2 = 6.0;
				break;
			case "RC-1":
				num = 13.0;
				num2 = 6.0;
				break;
			case "RC-4":
				num = 13.0;
				num2 = 6.0;
				break;
			case "SNAP-IN":
				num = 15.0;
				num2 = 5.0;
				break;
			case "BUBCAP":
				switch (mValveLift.ValueAsString)
				{
				case "3.0000":
				case "76.2":
					num2 = 5.8;
					num = 10.3;
					break;
				case "4.0000":
				case "101.6":
					num2 = 4.0;
					num = 6.7;
					break;
				default:
					num2 = 2.0;
					num = 2.9;
					break;
				}
				break;
			}
			mValveDensity.ConstraintValueMaxUs = num;
			mValveDensity.WarnConstraintValueMaxUs = num;
			mValveDensity.ConstraintValueMinUs = num2;
			mValveDensity.WarnConstraintValueMinUs = num2;
		}

		private void SetValveDefaults(string aTrayType)
		{
			switch (aTrayType.Substring(0, 3).ToUpper())
			{
			case "BDP":
			case "BDH":
			case "RC-":
			case "RV-":
				if (mValveRatioHeavyValves != null)
				{
					mValveRatioHeavyValves.US = mdlSulcolGlobals.GetDefaultRatioHeavyValves(aTrayType);
					mValveThicknessLightValves.SI = mdlSulcolGlobals.GetDefaultValveThicknessLightSI(aTrayType);
					mValveThickness.SI = mdlSulcolGlobals.GetDefaultValveThicknessHeavySI(aTrayType);
				}
				break;
			}
		}

		public void SetDefaultsForSweptBackWeir()
		{
			if (Diameter.US > 0.0)
			{
				mSweptBackB.US = Diameter.US / 18.0;
				mSweptBackS.US = Diameter.US / 10.3;
				mSweptBackA.US = Diameter.US / 12.0;
			}
		}

		private void ClassInitialize()
		{
			mCartridgeIndex = new CIntegerValue();
			mCartridgeIndex.set_RawValue(aForceThrough: false, (short)0);
			mFPAsInput = new CBoolValue();
			mFPAsInput.RawValue = true;
			mNTSAsInput = new CBoolValue();
			mGeometryName = "DefaultTray";
			mNumberOfPasses = new CIntegerValue();
			mNumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
			mTrayType = new CStringValue();
			mTrayType.RawValue = "MVG";
			mMaterialType = new CStringValue();
			mMaterialType.RawValue = "1.4301";
			mWeirType = new CStringValue();
			mWeirType.RawValue = "Normal";
			mDowncomerType = new CStringValue();
			mDowncomerType.RawValue = "STANDARD";
			mHasVaporTunnel = new CBoolValue();
			mOpenArea = ValueFactory.CreatePercentValue(14.01, 0.0, 100.0, "fixed", "fixed", "Open Area", "Open Area");
			mOpenArea.WarnConstraintValueMaxUs = 15.0;
			mOpenArea.WarnConstraintValueMinUs = 4.0;
			CValue cValue = mOpenArea;
			cValue.Max_Warning_Message = "Open Area too high";
			cValue.set_Max_Warning_Response((short)1, "Decrease number of Openings");
			cValue.set_Max_Warning_Response((short)2, string.Empty);
			cValue.set_Max_Warning_Response((short)3, string.Empty);
			cValue.Min_Warning_Message = "Open Area too low";
			cValue.set_Min_Warning_Response((short)1, "Increase number of Openings");
			cValue.set_Min_Warning_Response((short)2, string.Empty);
			cValue.set_Min_Warning_Response((short)3, string.Empty);
			cValue = null;
			mTowerArea = ValueFactory.CreateAreaValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "__", "__");
			mNTSReq = ValueFactory.CreateDimensionlessValue(0.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Number of theoretical stages", "Number of theoretical stages", string.Empty, string.Empty);
			mNumberOfTrays = ValueFactory.CreateDimensionlessValue(10.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Number of Trays", "Number of Trays", string.Empty, string.Empty);
			mDiameter = ValueFactory.CreateLengthValue(120.0, 1.0, 1000.0, "#0.00", "#0", "Tray diameter__", "Tray diameter__");
			mThickness = ValueFactory.CreateThicknessValue(0.07874, 0.001, 3.0, "#0.0000", "#0.00", "Tray", "Tray");
			mEfficency = ValueFactory.CreatePercentValue(0.0, 0.0, 250.0, "#0", "#0", "Efficiency", "Efficiency");
			mTraySpacing = ValueFactory.CreateLengthValue(24.0, 1.0, 48.0, "#0.00", "#0", "Trayspacing", "Trayspacing");
			mNumberOfPerforations = ValueFactory.CreateDimensionlessValue(1920.0, 1.0, 10000000.0, "#", "#", "Number of perforations", "Number of perforations ", "#", "#");
			mValveLift = ValueFactory.CreateLengthValue(0.3125, 0.1, 3.0, "#0.0000", "#0.0", "Valve lift__", "Valve lift__");
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				mValveLift.set_UnifiedValue(aForceThrough: false, 0.3543);
			}
			else
			{
				mValveLift.set_UnifiedValue(aForceThrough: false, mdlSulcolGlobals.ValveLift_TrayThickeness_UnitConversion("MVG", 0.3543, checked((short)mdlSulcolGlobals.UnitTypeModel.unitType)));
			}
			mValveThickness = ValueFactory.CreateThicknessValue(0.05905, 0.0359, 0.178, "#0.0000", "#0.0000", "Valve", "Valve");
			mValveThicknessLightValves = ValueFactory.CreateThicknessValue(0.05905, 0.0359, 0.178, "#0.0000", "#0.0000", "Valve", "Valve");
			mValveRatioHeavyValves = ValueFactory.CreatePercentValue(100.0);
			mDCSpoutArea = ValueFactory.CreateAreaValue(0.8, 0.0, 50.0, "#0.0000", "#0.0000", "Spout", "Spout");
			mDCSpoutAreaSide = ValueFactory.CreateAreaValue(0.8, 0.0, 50.0, "#0.0000", "#0.0000", "Spout", "Spout");
			mDCSpoutAreaCenter = ValueFactory.CreateAreaValue(0.0, 0.0, 50.0, "#0.0000", "#0.0000", "Spout", "Spout");
			mDCSpoutAreaOffCenter = ValueFactory.CreateAreaValue(0.0, 0.0, 50.0, "#0.0000", "#0.0000", "Spout", "Spout");
			mMaxSpoutVelocity = ValueFactory.CreateVelocityValue(1.64, 0.0, 6.56, "fixed", "fixed", "Max. Spout Velocity__", "Max. Spout Velocity__");
			mSpoutLoadCaseName = new CStringValue();
			mSpoutLoadCaseName.RawValue = "";
			mSideDowncomerSpoutDesign = new CStringValue();
			mSideDowncomerSpoutDesign.RawValue = "Multi Bridge";
			mCenterDowncomerSpoutDesign = new CStringValue();
			mCenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
			mOffCenterDowncomerSpoutDesign = new CStringValue();
			mOffCenterDowncomerSpoutDesign.RawValue = "Multi Bridge";
			mProcessRequirements = new CStringValue();
			mProcessRequirements.RawValue = "Standard";
			mFlowpathLengthA = ValueFactory.CreateLengthValue();
			mFlowpathLengthB = ValueFactory.CreateLengthValue();
			mFlowpathLengthC = ValueFactory.CreateLengthValue();
			mFlowpathLengthD = ValueFactory.CreateLengthValue();
			mActiveAreaA = ValueFactory.CreateAreaValue();
			mActiveAreaB = ValueFactory.CreateAreaValue();
			mActiveAreaC = ValueFactory.CreateAreaValue();
			mActiveAreaD = ValueFactory.CreateAreaValue();
			mSweptBackA = ValueFactory.CreateLengthValue(1.0, Limit.GREATER_ZERO, 500.0, "fixed", "#0", "Swept Back A__", "Swept Back A__");
			mSweptBackA.US = mDiameter.US / 12.0;
			mSweptBackB = ValueFactory.CreateLengthValue(1.0, Limit.GREATER_ZERO, 500.0, "fixed", "#0", "Swept Back B__", "Swept Back B__");
			mSweptBackB.US = mDiameter.US / 18.0;
			mSweptBackS = ValueFactory.CreateLengthValue(1.0, Limit.GREATER_ZERO, 100000000.0, "fixed", "#0", "Swept Back S__", "Swept Back S__");
			mSweptBackS.US = mDiameter.US / 10.3;
			mOffCenterDistanceBtm = ValueFactory.CreateLengthValue(36.0, 0.0, Limit.CALCULATED, "fixed", "fixed", "Offcenter distance btm__", "Offcenter distance btm__");
			mOffCenterDistanceTop = ValueFactory.CreateLengthValue(36.0, 0.0, Limit.CALCULATED, "fixed", "fixed", "Offcenter distance top__", "Offcenter distance top__");
			mValveDensity = ValueFactory.CreateNumberPerAreaValue(0.0, Limit.CALCULATED, Limit.CALCULATED, "#0.0", "#0.0", "Valve", "Valve");
			CValue cValue2 = mValveDensity;
			cValue2.Max_Warning_Message = "Valve Density too high";
			cValue2.set_Min_Warning_Response((short)1, "Decrease number of valves");
			cValue2.set_Max_Warning_Response((short)2, "Increase valve lift");
			cValue2.set_Max_Warning_Response((short)3, string.Empty);
			cValue2.Min_Warning_Message = "Valve Density too low";
			cValue2.set_Min_Warning_Response((short)1, "Increase Number of valves");
			cValue2.set_Min_Warning_Response((short)2, "Decrease valve lift");
			cValue2.set_Min_Warning_Response((short)3, string.Empty);
			cValue2 = null;
			mBubblingArea = ValueFactory.CreateAreaValue(1.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0.000", "Bubbling", "Bubbling");
			mSlotArea = ValueFactory.CreateAreaValue(1.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0.000", "Slot", "Slot");
			mSlotAreaOne = ValueFactory.CreateAreaValue(1.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0.000", "Slot one", "Slot one");
			mRiserArea = ValueFactory.CreateAreaValue(1.0, Limit.SMALLEST_DOUBLE_VALUE, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0.000", "Riser", "Riser");
			mColDowncomer = new CColDowncomer();
			mColDowncomer.Add(new CDowncomer(), Conversions.ToString(1));
			mColDowncomer.Add(new CDowncomer(), Conversions.ToString(2));
			mColDowncomer.Add(new CDowncomer(), Conversions.ToString(3));
			CDowncomer cDowncomer = this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
			cDowncomer.BottomWidth.US = 15.0;
			cDowncomer.TopWidth.US = 15.0;
			cDowncomer.ClearanceHeight.US = 1.6;
			cDowncomer.HasRadiusTips.RawValue = false;
			cDowncomer.InletWeirHeight.US = 0.0;
			cDowncomer.OutletWeirHeight.US = 2.0;
			cDowncomer.RecessedPanDepth.US = 0.0;
			cDowncomer.RecessedPanWidth.US = 0.0;
			cDowncomer.OutletWeirLength.US = 0.0;
			cDowncomer.SpoutArea.US = 0.8;
			cDowncomer = null;
			CDowncomer cDowncomer2 = this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
			cDowncomer2.BottomWidth.US = 8.0;
			cDowncomer2.TopWidth.US = 8.0;
			cDowncomer2.RecessedPanDepth.US = 0.0;
			cDowncomer2.RecessedPanWidth.US = 0.0;
			cDowncomer2.OutletWeirHeight.US = 2.0;
			cDowncomer2.InletWeirHeight.US = 0.0;
			cDowncomer2.OutletWeirLength.US = 0.0;
			cDowncomer2.HasRadiusTips.RawValue = false;
			cDowncomer2.ClearanceHeight.US = 1.6;
			cDowncomer2.SpoutArea.US = 0.0;
			cDowncomer2 = null;
			CDowncomer cDowncomer3 = this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
			cDowncomer3.BottomWidth.US = 9.0;
			cDowncomer3.TopWidth.US = 9.0;
			cDowncomer3.RecessedPanDepth.US = 0.0;
			cDowncomer3.RecessedPanWidth.US = 0.0;
			cDowncomer3.OutletWeirHeight.US = 2.0;
			cDowncomer3.InletWeirHeight.US = 0.0;
			cDowncomer3.OutletWeirLength.US = 0.0;
			cDowncomer3.HasRadiusTips.RawValue = false;
			cDowncomer3.ClearanceHeight.US = 1.6;
			cDowncomer3.SpoutArea.US = 0.0;
			cDowncomer3 = null;
			SetRecPanDepthConstraints();
			mConstrictionFactorTop = ValueFactory.CreateDimensionlessValue(0.0, Limit.GREATER_ZERO, 1.0, "#0.000", "#0.000", "Constriction Factor Top__", "Constriction Factor Top__");
			mConstrictionFactorTop.WarningMessage = "Redirecting devices required";
			mConstrictionFactorBottom = ValueFactory.CreateDimensionlessValue(0.0, Limit.GREATER_ZERO, 1.0, "#0.000", "#0.000", "Constriction Factor Bottom__", "Constriction Factor Bottom__");
			mConstrictionFactorBottom.WarningMessage = "Redirecting devices required";
			mHasManhole = new CBoolValue();
			mHasManhole.RawValue = true;
			mDowncomerDesign = new CStringValue();
			mZBar = new CZBar();
			mZBar.TrayGeometry = this;
			mFlowEnhancers = new CFlowEnhancers();
			mModarcData = new CModarcData();
			mModarcData.TrayGeometry = this;
			mCalmingSection = new CalmingSection(this);
			mBaffleTray = new BaffleTray(this);
			SetRecPanDepthConstraints();
			SetValveDensityConstraints();
			SetValveLiftConstraints();
			SetOffCenterDistanceConstraints();
		}

		public CTrayGeometry()
		{
			ClassInitialize();
		}

		protected override void Finalize()
		{
			mNTSReq = null;
			mDiameter = null;
			mThickness = null;
			mEfficency = null;
			mNumberOfTrays = null;
			mTrayType = null;
			mNumberOfPasses = null;
			mTraySpacing = null;
			mNumberOfPerforations = null;
			mOpenArea = null;
			mValveLift = null;
			mValveThickness = null;
			mValveThicknessLightValves = null;
			mValveRatioHeavyValves = null;
			mDowncomerType = null;
			mDCSpoutArea = null;
			mDCSpoutAreaSide = null;
			mDCSpoutAreaCenter = null;
			mDCSpoutAreaOffCenter = null;
			mMaxSpoutVelocity = null;
			mSpoutLoadCaseName = null;
			mSideDowncomerSpoutDesign = null;
			mCenterDowncomerSpoutDesign = null;
			mOffCenterDowncomerSpoutDesign = null;
			mProcessRequirements = null;
			mMaterialType = null;
			mWeirType = null;
			mSweptBackA = null;
			mSweptBackB = null;
			mSweptBackS = null;
			mOffCenterDistanceBtm = null;
			mOffCenterDistanceTop = null;
			mColDowncomer = null;
			mCartridgeIndex = null;
			mValveDensity = null;
			mBubblingArea = null;
			mSlotArea = null;
			mSlotAreaOne = null;
			mRiserArea = null;
			mTowerArea = null;
			mConstrictionFactorTop = null;
			mConstrictionFactorBottom = null;
			mHasManhole = null;
			mDowncomerDesign = null;
			mHasVaporTunnel = null;
			mFlowpathLengthA = null;
			mFlowpathLengthB = null;
			mFlowpathLengthC = null;
			mFlowpathLengthD = null;
			mActiveAreaA = null;
			mActiveAreaB = null;
			mActiveAreaC = null;
			mActiveAreaD = null;
			ClassExtensions.DisposeIfNotNothing(mCalmingSection);
			mCalmingSection = null;
			ClassExtensions.DisposeIfNotNothing(mBaffleTray);
			mBaffleTray = null;
			base.Finalize();
		}

		private void mDowncomerType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			if (mColDowncomer == null)
			{
				return;
			}
			switch (mDowncomerType.RawValue)
			{
			case "STANDARD":
			case "TRUNCATED":
				if (mColDowncomer[Conversions.ToString(1)].BottomWidth.US == 0.0)
				{
					mColDowncomer[Conversions.ToString(1)].BottomWidth.US = 15.0;
				}
				if (mColDowncomer[Conversions.ToString(1)].TopWidth.US == 0.0)
				{
					mColDowncomer[Conversions.ToString(1)].TopWidth.US = 15.0;
				}
				break;
			case "CS NORMAL":
			case "CS HIFI":
			{
				string oldRawValue = aArgs.OldRawValue;
				if (Operators.CompareString(oldRawValue, "CS NORMAL", TextCompare: false) != 0 && Operators.CompareString(oldRawValue, "CS HIFI", TextCompare: false) != 0 && Operators.CompareString(oldRawValue, string.Empty, TextCompare: false) != 0)
				{
					mCalmingSection.CalculateInitialDesign(aKeepDiameter: true);
				}
				break;
			}
			}
			if (Operators.CompareString(mDowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0 && Operators.CompareString(aArgs.OldRawValue, "TRUNCATED", TextCompare: false) != 0)
			{
				mdlSulcolGlobals.eDowncomerSide[] array = new mdlSulcolGlobals.eDowncomerSide[3]
				{
					mdlSulcolGlobals.eDowncomerSide.dcsSide,
					mdlSulcolGlobals.eDowncomerSide.dcsCenter,
					mdlSulcolGlobals.eDowncomerSide.dcsOffCenter
				};
				foreach (mdlSulcolGlobals.eDowncomerSide eDowncomerSide in array)
				{
					CDowncomer cDowncomer = mColDowncomer[Conversions.ToString((int)eDowncomerSide)];
					cDowncomer.InletWeirHeight.US = 0.0;
					cDowncomer.RecessedPanDepth.US = 0.0;
					cDowncomer.RecessedPanWidth.US = 0.0;
					cDowncomer.HasRadiusTips.RawValue = false;
				}
			}
		}

		private void mTraySpacing_Changed(object aSender, EventArgs aArgs)
		{
			SetRecPanDepthConstraints();
		}

		private void SetRecPanDepthConstraints()
		{
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.ConstraintValueMaxUs = 0.25 * TraySpacing.US;
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.WarnConstraintValueMaxUs = 0.25 * TraySpacing.US;
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth.ConstraintValueMaxUs = 0.25 * TraySpacing.US;
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth.WarnConstraintValueMaxUs = 0.25 * TraySpacing.US;
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth.ConstraintValueMaxUs = 0.25 * TraySpacing.US;
			this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth.WarnConstraintValueMaxUs = 0.25 * TraySpacing.US;
		}

		private void mTrayType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			if (Operators.CompareString(aArgs.OldRawValue, string.Empty, TextCompare: false) != 0)
			{
				SetValuesNaAccordingToType();
				AlignNumberOfPassesWithTraytype();
			}
			if (IsBaffleTrayDesign && Operators.CompareString(aArgs.OldRawValue, string.Empty, TextCompare: false) != 0 && Operators.CompareString(aArgs.OldRawValue, mTrayType.RawValue, TextCompare: false) != 0)
			{
				BaffleTray.SetDefaults(mTrayType.RawValue, 100.0, aKeepPassnumber: false);
			}
			SetValveDensityConstraints();
			SetValveLiftConstraints();
			SetValveDefaults(mTrayType.RawValue);
		}

		public void SetValuesNaAccordingToType()
		{
			CSection sectionByGeometry = mdlSulcolGlobals.gProject.SectionController.GetSectionByGeometry(this);
			if (sectionByGeometry == null)
			{
				return;
			}
			bool isBaffleTrayDesign = IsBaffleTrayDesign;
			mDowncomerType.ValueIsNA = isBaffleTrayDesign;
			mNumberOfPasses.ValueIsNA = ((isBaffleTrayDesign && Operators.CompareString(mTrayType.RawValue, "Baffle Tray", TextCompare: false) != 0 && Operators.CompareString(mTrayType.RawValue, "Showerdeck", TextCompare: false) != 0) ? true : false);
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = sectionByGeometry.trayCases.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTrayCase cTrayCase = (CTrayCase)enumerator.Current;
					CTrayResultElement resultElement = cTrayCase.ResultElement;
					resultElement.WeirLoading.ValueIsNA = isBaffleTrayDesign;
					cTrayCase.ResultElement.DryDrop.ValueIsNA = isBaffleTrayDesign;
					cTrayCase.ResultElement.DryDropHotLiquid.ValueIsNA = isBaffleTrayDesign;
					cTrayCase.ResultElement.DCVelocity.ValueIsNA = isBaffleTrayDesign;
					cTrayCase.ResultElement.DCFrothBackupInPercent.ValueIsNA = isBaffleTrayDesign;
					resultElement = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		private void AlignNumberOfPassesWithTraytype()
		{
			if (IsBaffleTrayDesign)
			{
				switch (mNumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
				case 2:
				case 4:
				case 6:
				case 8:
					return;
				}
				mNumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
			}
			else
			{
				switch (mNumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
				case 2:
				case 3:
				case 4:
					return;
				}
				mNumberOfPasses.set_RawValue(aForceThrough: false, (short)1);
			}
		}

		private void mValveLift_Changed(object aSender, EventArgs aArgs)
		{
			SetValveDensityConstraints();
		}

		public double GetConfacLengthNarrowTop(double aStandard, mdlSulcolGlobals.UnitType aType)
		{
			if (zBar.ZBarSet.RawValue & (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.US > 0.0))
			{
				aStandard = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.get_RawValue(aType));
			}
			double b = default(double);
			if (IsSweptBack)
			{
				b = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.get_RawValue(aType) + SweptBackS.get_RawValue(aType));
			}
			return mdlSupport.Max(aStandard, b);
		}

		public double GetConfacLengthWideTop(double aStandard, mdlSulcolGlobals.UnitType aType)
		{
			double b = default(double);
			switch (NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				return aStandard;
			case 2:
				if (zBar.ZBarSet.RawValue & (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.US > 0.0))
				{
					aStandard = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, (Diameter.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.get_RawValue(aType)) / 2.0);
				}
				if ((this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).InletWeirHeight.US > 0.0) | (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth.US > 0.0))
				{
					b = mdlMath.ChordLength(aDistanceFromWall: (!(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth.US > 0.0)) ? ((Diameter.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.get_RawValue(aType)) / 2.0 - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.get_RawValue(aType)) : ((Diameter.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth.get_RawValue(aType)) / 2.0), aRadius: Diameter.get_RawValue(aType) / 2.0);
				}
				return mdlSupport.Max(aStandard, b);
			case 3:
			case 4:
				if (zBar.ZBarSet.RawValue & (OffCenterDistanceBtm.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.US / 2.0 > 0.0))
				{
					aStandard = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, OffCenterDistanceBtm.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.get_RawValue(aType) / 2.0);
				}
				if ((this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).InletWeirHeight.US > 0.0) | (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth.US > 0.0))
				{
					b = mdlMath.ChordLength(aDistanceFromWall: (!(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth.US > 0.0)) ? (OffCenterDistanceBtm.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.get_RawValue(aType) / 2.0 - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.get_RawValue(aType)) : (OffCenterDistanceBtm.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth.get_RawValue(aType) / 2.0), aRadius: Diameter.get_RawValue(aType) / 2.0);
				}
				return mdlSupport.Max(aStandard, b);
			default:
			{
				double result = default(double);
				return result;
			}
			}
		}

		public double GetConfacLengthNarrowBtm(double aStandard, mdlSulcolGlobals.UnitType aType)
		{
			if (zBar.ZBarSet.RawValue & (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.US > 0.0))
			{
				aStandard = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.get_RawValue(aType));
			}
			double b = default(double);
			if ((this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.US > 0.0) | (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.US > 0.0))
			{
				b = mdlMath.ChordLength(aDistanceFromWall: (!(this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth.US > 0.0)) ? (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.get_RawValue(aType) + this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.get_RawValue(aType)) : this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth.get_RawValue(aType), aRadius: Diameter.get_RawValue(aType) / 2.0);
			}
			return mdlSupport.Max(aStandard, b);
		}

		public double GetConfacLengthWideBtm(double aStandard, mdlSulcolGlobals.UnitType aType)
		{
			double result = aStandard;
			switch (NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
				result = aStandard;
				break;
			case 2:
				if (zBar.ZBarSet.RawValue & (this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.US > 0.0))
				{
					result = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, (Diameter.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.get_RawValue(aType)) / 2.0);
				}
				break;
			case 3:
			case 4:
				if (zBar.ZBarSet.RawValue & (OffCenterDistanceTop.US - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.US / 2.0 > 0.0))
				{
					result = mdlMath.ChordLength(Diameter.get_RawValue(aType) / 2.0, OffCenterDistanceTop.get_RawValue(aType) - this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.get_RawValue(aType) / 2.0);
				}
				break;
			}
			return result;
		}

		public void CalculateCustomDcDataIfModarc()
		{
			if (IsModarcDcDesign)
			{
				ModarcData.Calculate();
				FlowpathLengthA.US = ModarcData.FlowPathLengthA.US;
				FlowpathLengthB.US = ModarcData.FlowPathLengthB.US;
				FlowpathLengthC.US = ModarcData.FlowPathLengthC.US;
				FlowpathLengthD.US = ModarcData.FlowPathLengthD.US;
				ActiveAreaA.US = ModarcData.ActiveAreaA.US;
				ActiveAreaB.US = ModarcData.ActiveAreaB.US;
				ActiveAreaC.US = ModarcData.ActiveAreaC.US;
				ActiveAreaD.US = ModarcData.ActiveAreaD.US;
				CalculateCenterOffCenterDcStandardIntoMissingInputVariables(aCalcAreasAlways: false);
			}
		}

		internal void CalculateCenterOffCenterDcStandardIntoMissingInputVariables(bool aCalcAreasAlways = true)
		{
			CDowncomer cDowncomer = this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
			double num = mDiameter.US / 2.0;
			double num2 = mdlMath.CircleArea(num) / 144.0;
			if (aCalcAreasAlways || cDowncomer.TopArea.US == 0.0)
			{
				cDowncomer.TopArea.US = num2 - 2.0 * mdlMath.SegmentFromHeight(num, num - cDowncomer.TopWidth.US / 2.0) / 144.0;
			}
			if (aCalcAreasAlways || cDowncomer.BottomArea.US == 0.0)
			{
				cDowncomer.BottomArea.US = num2 - 2.0 * mdlMath.SegmentFromHeight(num, num - cDowncomer.BottomWidth.US / 2.0) / 144.0;
			}
			if (cDowncomer.OutletWeirPicketing.US == 0.0)
			{
				cDowncomer.OutletWeirPicketing.US = cDowncomer.OutletWeirLength.US;
			}
			if (cDowncomer.OutletWeirPicketing.US == 0.0)
			{
				cDowncomer.OutletWeirPicketing.US = 2.0 * mdlMath.ChordLength(num, num - cDowncomer.TopWidth.US / 2.0);
			}
			if (cDowncomer.ClearanceBlanking.US == 0.0)
			{
				cDowncomer.ClearanceBlanking.US = cDowncomer.ClearanceLength.US;
			}
			if (cDowncomer.ClearanceBlanking.US == 0.0)
			{
				cDowncomer.ClearanceBlanking.US = 2.0 * mdlMath.ChordLength(num, num - cDowncomer.BottomWidth.US / 2.0);
			}
			CDowncomer cDowncomer2 = this.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
			double num3 = OffCenterDistanceTop.US + cDowncomer2.TopWidth.US / 2.0;
			double num4 = OffCenterDistanceTop.US - cDowncomer2.TopWidth.US / 2.0;
			double num5 = OffCenterDistanceBtm.US + cDowncomer2.BottomWidth.US / 2.0;
			double num6 = OffCenterDistanceBtm.US - cDowncomer2.BottomWidth.US / 2.0;
			if (aCalcAreasAlways || cDowncomer2.TopArea.US == 0.0)
			{
				cDowncomer2.TopArea.US = (mdlMath.SegmentFromHeight(num, num3) - mdlMath.SegmentFromHeight(num, num4)) / 144.0;
			}
			if (aCalcAreasAlways || cDowncomer2.TopArea.US == 0.0)
			{
				cDowncomer2.BottomArea.US = (mdlMath.SegmentFromHeight(num, num5) - mdlMath.SegmentFromHeight(num, num6)) / 144.0;
			}
			if (cDowncomer2.OutletWeirPicketingInboard.US == 0.0)
			{
				cDowncomer2.OutletWeirPicketingInboard.US = cDowncomer2.OutletWeirLengthInboard.US;
			}
			if (cDowncomer2.OutletWeirPicketingInboard.US == 0.0)
			{
				cDowncomer2.OutletWeirPicketingInboard.US = mdlMath.ChordLength(num, num3);
			}
			if (cDowncomer2.OutletWeirPicketingOutboard.US == 0.0)
			{
				cDowncomer2.OutletWeirPicketingOutboard.US = cDowncomer2.OutletWeirLengthOutboard.US;
			}
			if (cDowncomer2.OutletWeirPicketingOutboard.US == 0.0)
			{
				cDowncomer2.OutletWeirPicketingOutboard.US = mdlMath.ChordLength(num, num4);
			}
			if (cDowncomer2.ClearanceBlankingInboard.US == 0.0)
			{
				cDowncomer2.ClearanceBlankingInboard.US = cDowncomer2.ClearanceLengthInboard.US;
			}
			if (cDowncomer2.ClearanceBlankingInboard.US == 0.0)
			{
				cDowncomer2.ClearanceBlankingInboard.US = mdlMath.ChordLength(num, num5);
			}
			if (cDowncomer2.ClearanceBlankingOutboard.US == 0.0)
			{
				cDowncomer2.ClearanceBlankingOutboard.US = cDowncomer2.ClearanceLengthOutboard.US;
			}
			if (cDowncomer2.ClearanceBlankingOutboard.US == 0.0)
			{
				cDowncomer2.ClearanceBlankingOutboard.US = mdlMath.ChordLength(num, num6);
			}
		}

		private void mNumberOfPasses_Changed(object aSender, ValueChangedEventArgs<short> aArgs)
		{
			if (aArgs.OldRawValue != 0 && aArgs.OldRawValue != mNumberOfPasses.get_RawValue(aForceThrough: false))
			{
				string rawValue = mTrayType.RawValue;
				if (Operators.CompareString(rawValue, "Baffle Tray", TextCompare: false) == 0 || Operators.CompareString(rawValue, "Showerdeck", TextCompare: false) == 0)
				{
					mBaffleTray.SetDefaults(mTrayType.RawValue, 100.0, aKeepPassnumber: true);
				}
				if (mFlowEnhancers != null)
				{
					mFlowEnhancers.AdaptForNumberOfPasses(mNumberOfPasses.get_RawValue(aForceThrough: false));
				}
			}
		}
	}
}
