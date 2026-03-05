using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CZBar : ISerializable
	{
		private CTrayGeometry mTrayGeometry;

		private CBoolValue mZBarSet;

		private CValue mOldDCTopWidthSide;

		private CValue mOldDCTopWidthCenter;

		private CValue mOldDCTopWidthOffCenter;

		private CValue mOldDCBtmWidthSide;

		private CValue mOldDCBtmWidthCenter;

		private CValue mOldDCBtmWidthOffCenter;

		private CValue mOldDCOutletWeirHeightSide;

		private CValue mOldDCOutletWeirHeightCenter;

		private CValue mOldDCOutletWeirHeightOffCenter;

		private CValue mOldDCClearanceSide;

		private CValue mOldDCClearanceCenter;

		private CValue mOldDCClearanceOffCenter;

		private CValue mBoltBarLengthSide;

		private CValue mBoltBarLengthCenter;

		private CValue mBoltBarLengthOffCenterIn;

		private CValue mBoltBarLengthOffCenterOut;

		private CValue mBoltBarLengthSideBtm;

		private CValue mBoltBarLengthCenterBtm;

		private CValue mBoltBarLengthOffCenterInBtm;

		private CValue mBoltBarLengthOffCenterOutBtm;

		private CValue mOldDCCenterLineToWall;

		private CValue mASide;

		private CValue mACenter;

		private CValue mAOffCenterIn;

		private CValue mAOffCenterOut;

		private CValue mASideBtm;

		private CValue mACenterBtm;

		private CValue mAOffCenterInBtm;

		private CValue mAOffCenterOutBtm;

		private CValue mBSide;

		private CValue mBCenter;

		private CValue mBOffCenterIn;

		private CValue mBOffCenterOut;

		private CValue mBSideBtm;

		private CValue mBCenterBtm;

		private CValue mBOffCenterInBtm;

		private CValue mBOffCenterOutBtm;

		private CValue mCSide;

		private CValue mCCenter;

		private CValue mCOffCenterIn;

		private CValue mCOffCenterOut;

		public CTrayGeometry TrayGeometry
		{
			get
			{
				return mTrayGeometry;
			}
			set
			{
				mTrayGeometry = value;
			}
		}

		public CBoolValue ZBarSet => mZBarSet;

		public CValue OldDCTopWidth
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mOldDCTopWidthSide;
					break;
				case "Center":
					result = mOldDCTopWidthCenter;
					break;
				case "OffCenter":
				case "Inboard":
				case "Outboard":
					result = mOldDCTopWidthOffCenter;
					break;
				}
				return result;
			}
		}

		public CValue OldDCTopWidthSide => mOldDCTopWidthSide;

		public CValue OldDCTopWidthCenter => mOldDCTopWidthCenter;

		public CValue OldDCTopWidthOffCenter => mOldDCTopWidthOffCenter;

		public CValue OldDCBtmWidth
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mOldDCBtmWidthSide;
					break;
				case "Center":
					result = mOldDCBtmWidthCenter;
					break;
				case "OffCenter":
				case "Inboard":
				case "Outboard":
					result = mOldDCBtmWidthOffCenter;
					break;
				}
				return result;
			}
		}

		public CValue OldDCBtmWidthSide => mOldDCBtmWidthSide;

		public CValue OldDCBtmWidthCenter => mOldDCBtmWidthCenter;

		public CValue OldDCBtmWidthOffCenter => mOldDCBtmWidthOffCenter;

		public CValue OldDCOutletWeirHeight
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mOldDCOutletWeirHeightSide;
					break;
				case "Center":
					result = mOldDCOutletWeirHeightCenter;
					break;
				case "OffCenter":
				case "Inboard":
				case "Outboard":
					result = mOldDCOutletWeirHeightOffCenter;
					break;
				}
				return result;
			}
		}

		public CValue OldDCOutletWeirHeightSide => mOldDCOutletWeirHeightSide;

		public CValue OldDCOutletWeirHeightCenter => mOldDCOutletWeirHeightCenter;

		public CValue OldDCOutletWeirHeightOffCenter => mOldDCOutletWeirHeightOffCenter;

		public CValue OldDCClearance
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mOldDCClearanceSide;
					break;
				case "Center":
					result = mOldDCClearanceCenter;
					break;
				case "OffCenter":
				case "Inboard":
				case "Outboard":
					result = mOldDCClearanceOffCenter;
					break;
				}
				return result;
			}
		}

		public CValue OldDCClearanceSide => mOldDCClearanceSide;

		public CValue OldDCClearanceCenter => mOldDCClearanceCenter;

		public CValue OldDCClearanceOffCenter => mOldDCClearanceOffCenter;

		public CValue BoltBarLength
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mBoltBarLengthSide;
					break;
				case "Center":
					result = mBoltBarLengthCenter;
					break;
				case "OffCenter":
				case "Inboard":
					result = mBoltBarLengthOffCenterIn;
					break;
				case "Outboard":
					result = mBoltBarLengthOffCenterOut;
					break;
				}
				return result;
			}
		}

		public CValue BoltBarLengthBtm
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mBoltBarLengthSideBtm;
					break;
				case "Center":
					result = mBoltBarLengthCenterBtm;
					break;
				case "OffCenter":
				case "Inboard":
					result = mBoltBarLengthOffCenterInBtm;
					break;
				case "Outboard":
					result = mBoltBarLengthOffCenterOutBtm;
					break;
				}
				return result;
			}
		}

		public CValue BoltBarLengthSide => mBoltBarLengthSide;

		public CValue BoltBarLengthSideBtm => mBoltBarLengthSideBtm;

		public CValue BoltBarLengthCenter => mBoltBarLengthCenter;

		public CValue BoltBarLengthCenterBtm => mBoltBarLengthCenterBtm;

		public CValue BoltBarLengthOffCenterIn => mBoltBarLengthOffCenterIn;

		public CValue BoltBarLengthOffCenterInBtm => mBoltBarLengthOffCenterInBtm;

		public CValue BoltBarLengthOffCenterOut => mBoltBarLengthOffCenterOut;

		public CValue BoltBarLengthOffCenterOutBtm => mBoltBarLengthOffCenterOutBtm;

		public CValue OldDCCenterLineToWall => mOldDCCenterLineToWall;

		public CValue A
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mASide;
					break;
				case "Center":
					result = mACenter;
					break;
				case "OffCenter":
				case "Inboard":
					result = mAOffCenterIn;
					break;
				case "Outboard":
					result = mAOffCenterOut;
					break;
				}
				return result;
			}
		}

		public CValue ABtm
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mASideBtm;
					break;
				case "Center":
					result = mACenterBtm;
					break;
				case "OffCenter":
				case "Inboard":
					result = mAOffCenterInBtm;
					break;
				case "Outboard":
					result = mAOffCenterOutBtm;
					break;
				}
				return result;
			}
		}

		public CValue ASide => mASide;

		public CValue ASideBtm => mASideBtm;

		public CValue ACenter => mACenter;

		public CValue ACenterBtm => mACenterBtm;

		public CValue AOffCenterIn => mAOffCenterIn;

		public CValue AOffCenterInBtm => mAOffCenterInBtm;

		public CValue AOffCenterOut => mAOffCenterOut;

		public CValue AOffCenterOutBtm => mAOffCenterOutBtm;

		public CValue B
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mBSide;
					break;
				case "Center":
					result = mBCenter;
					break;
				case "OffCenter":
				case "Inboard":
					result = mBOffCenterIn;
					break;
				case "Outboard":
					result = mBOffCenterOut;
					break;
				}
				return result;
			}
		}

		public CValue BBtm
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mBSideBtm;
					break;
				case "Center":
					result = mBCenterBtm;
					break;
				case "OffCenter":
				case "Inboard":
					result = mBOffCenterInBtm;
					break;
				case "Outboard":
					result = mBOffCenterOutBtm;
					break;
				}
				return result;
			}
		}

		public CValue BSide => mBSide;

		public CValue BSideBtm => mBSideBtm;

		public CValue BCenter => mBCenter;

		public CValue BCenterBtm => mBCenterBtm;

		public CValue BOffCenterIn => mBOffCenterIn;

		public CValue BOffCenterInBtm => mBOffCenterInBtm;

		public CValue BOffCenterOut => mBOffCenterOut;

		public CValue BOffCenterOutBtm => mBOffCenterOutBtm;

		public CValue C
		{
			get
			{
				CValue result = null;
				switch (aAlignment)
				{
				case "Side":
					result = mCSide;
					break;
				case "Center":
					result = mCCenter;
					break;
				case "OffCenter":
				case "Inboard":
					result = mCOffCenterIn;
					break;
				case "Outboard":
					result = mCOffCenterOut;
					break;
				}
				return result;
			}
		}

		public CValue CSide => mCSide;

		public CValue CCenter => mCCenter;

		public CValue COffCenterIn => mCOffCenterIn;

		public CValue COffCenterOut => mCOffCenterOut;

		private void ClassInitialize()
		{
			mZBarSet = new CBoolValue();
			mOldDCTopWidthSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Top width__", "Side DC Top width__");
			mOldDCTopWidthCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Top width__", "Center DC Top width__");
			mOldDCTopWidthOffCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Top width__", "Off Center DC Top width__");
			mOldDCBtmWidthSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Bottom width__", "Side DC Bottom width__");
			mOldDCBtmWidthCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Bottom width__", "Center DC Bottom width__");
			mOldDCBtmWidthOffCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Bottom width__", "Off Center DC Bottom width__");
			mOldDCClearanceSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Clearance height__", "Side DC Clearance height__");
			mOldDCClearanceCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Clearance height__", "Center DC Clearance height__");
			mOldDCClearanceOffCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Clearance height__", "Off Center DC Clearance height__");
			mOldDCOutletWeirHeightSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Outlet Weir height__", "Side DC Outlet Weir height__");
			mOldDCOutletWeirHeightCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Outlet Weir height__", "Center DC Outlet Weir height__");
			mOldDCOutletWeirHeightOffCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Outlet Weir height__", "Off Center DC Outlet Weir height__");
			mBoltBarLengthSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Bolt bar length__", "Side DC Bolt bar length__");
			mBoltBarLengthCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Bolt bar length__", "Center DC Bolt bar length__");
			mBoltBarLengthOffCenterIn = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Bolt bar length inboard__", "Off Center DC Bolt bar length inboard__");
			mBoltBarLengthOffCenterOut = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Bolt bar length outboard__", "Off Center DC Bolt bar length outboard__");
			mBoltBarLengthSideBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC Bolt bar length__", "Side DC Bolt bar length__");
			mBoltBarLengthCenterBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC Bolt bar length__", "Center DC Bolt bar length__");
			mBoltBarLengthOffCenterInBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Bolt bar length inboard__", "Off Center DC Bolt bar length inboard__");
			mBoltBarLengthOffCenterOutBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC Bolt bar length outboard__", "Off Center DC Bolt bar length outboard__");
			mOldDCCenterLineToWall = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Distance Centerline to wall__", "Distance Centerline to wall__");
			mASide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC A__", "Side DC A__");
			mASideBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC A__", "Side DC A__");
			mACenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC A__", "Center DC A__");
			mACenterBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC A__", "Center DC A__");
			mAOffCenterIn = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC inboard A__", "Off Center DC inboard A__");
			mAOffCenterInBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC inboard A__", "Off Center DC inboard A__");
			mAOffCenterOut = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC outboard A__", "Off Center DC outboard A__");
			mAOffCenterOutBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC outboard A__", "Off Center DC outboard A__");
			mBSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC B__", "Side DC B__");
			mBSideBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC B__", "Side DC B__");
			mBCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC B__", "Center DC B__");
			mBCenterBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC B__", "Center DC B__");
			mBOffCenterIn = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC inboard B__", "Off Center DC inboard B__");
			mBOffCenterInBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC inboard B__", "Off Center DC inboard B__");
			mBOffCenterOut = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC outboard B__", "Off Center DC outboard B__");
			mBOffCenterOutBtm = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC outboard B__", "Off Center DC outboard B__");
			mCSide = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Side DC C__", "Side DC C__");
			mCCenter = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Center DC C__", "Center DC C__");
			mCOffCenterIn = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC inboard C__", "Off Center DC inboard C__");
			mCOffCenterOut = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.0", "#0.0", "Off Center DC outboard C__", "Off Center DC outboard C__");
			SetDefaultValues();
		}

		public CZBar()
		{
			ClassInitialize();
		}

		private void SetDefaultValues()
		{
		}

		private void ClassTerminate()
		{
			mZBarSet = null;
			mOldDCTopWidthSide = null;
			mOldDCTopWidthCenter = null;
			mOldDCTopWidthOffCenter = null;
			mOldDCBtmWidthSide = null;
			mOldDCBtmWidthCenter = null;
			mOldDCBtmWidthOffCenter = null;
			mOldDCOutletWeirHeightSide = null;
			mOldDCOutletWeirHeightCenter = null;
			mOldDCOutletWeirHeightOffCenter = null;
			mOldDCClearanceSide = null;
			mOldDCClearanceCenter = null;
			mOldDCClearanceOffCenter = null;
			mBoltBarLengthSide = null;
			mBoltBarLengthCenter = null;
			mBoltBarLengthOffCenterIn = null;
			mBoltBarLengthOffCenterOut = null;
			mBoltBarLengthSideBtm = null;
			mBoltBarLengthCenterBtm = null;
			mBoltBarLengthOffCenterInBtm = null;
			mBoltBarLengthOffCenterOutBtm = null;
			mOldDCCenterLineToWall = null;
			mASide = null;
			mACenter = null;
			mAOffCenterIn = null;
			mAOffCenterOut = null;
			mASideBtm = null;
			mACenterBtm = null;
			mAOffCenterInBtm = null;
			mAOffCenterOutBtm = null;
			mBSide = null;
			mBCenter = null;
			mBOffCenterIn = null;
			mBOffCenterOut = null;
			mBSideBtm = null;
			mBCenterBtm = null;
			mBOffCenterInBtm = null;
			mBOffCenterOutBtm = null;
			mCSide = null;
			mCCenter = null;
			mCOffCenterIn = null;
			mCOffCenterOut = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("ZBarSet", mZBarSet);
			cXmlSerializer.ReadSerializable("OldDCTopWidthSide", mOldDCTopWidthSide);
			cXmlSerializer.ReadSerializable("OldDCTopWidthCenter", mOldDCTopWidthCenter);
			cXmlSerializer.ReadSerializable("OldDCTopWidthOffCenter", mOldDCTopWidthOffCenter);
			cXmlSerializer.ReadSerializable("OldDCBtnWidthSide", mOldDCBtmWidthSide);
			cXmlSerializer.ReadSerializable("OldDCBtnWidthCenter", mOldDCBtmWidthCenter);
			cXmlSerializer.ReadSerializable("OldDCBtnWidthOffCenter", mOldDCBtmWidthOffCenter);
			cXmlSerializer.ReadSerializable("OldDCOutletWeirHeightSide", mOldDCOutletWeirHeightSide);
			cXmlSerializer.ReadSerializable("OldDCOutletWeirHeightCenter", mOldDCOutletWeirHeightCenter);
			cXmlSerializer.ReadSerializable("OldDCOutletWeirHeightOffCenter", mOldDCOutletWeirHeightOffCenter);
			cXmlSerializer.ReadSerializable("OldDCClearanceSide", mOldDCClearanceSide);
			cXmlSerializer.ReadSerializable("OldDCClearanceCenter", mOldDCClearanceCenter);
			cXmlSerializer.ReadSerializable("OldDCClearanceOffCenter", mOldDCClearanceOffCenter);
			cXmlSerializer.ReadSerializable("BoltBarLengthSide", mBoltBarLengthSide);
			cXmlSerializer.ReadSerializable("BoltBarLengthCenter", mBoltBarLengthCenter);
			cXmlSerializer.ReadSerializable("BoltBarLengthOffCenterIn", mBoltBarLengthOffCenterIn);
			cXmlSerializer.ReadSerializable("BoltBarLengthOffCenterOut", mBoltBarLengthOffCenterOut);
			cXmlSerializer.ReadSerializable("OldDCCenterLineToWall", mOldDCCenterLineToWall);
			cXmlSerializer.ReadSerializable("ASide", mASide);
			cXmlSerializer.ReadSerializable("ACenter", mACenter);
			cXmlSerializer.ReadSerializable("AOffCenterIn", mAOffCenterIn);
			cXmlSerializer.ReadSerializable("AOffCenterOut", mAOffCenterOut);
			cXmlSerializer.ReadSerializable("BSide", mBSide);
			cXmlSerializer.ReadSerializable("BCenter", mBCenter);
			cXmlSerializer.ReadSerializable("BOffCenterIn", mBOffCenterIn);
			cXmlSerializer.ReadSerializable("BOffCenterOut", mBOffCenterOut);
			cXmlSerializer.ReadSerializable("CSide", mCSide);
			cXmlSerializer.ReadSerializable("CCenter", mCCenter);
			cXmlSerializer.ReadSerializable("COffCenterIn", mCOffCenterIn);
			cXmlSerializer.ReadSerializable("COffCenterOut", mCOffCenterOut);
			if (((double)aXmlSerializer.FileVersion < Conversions.ToDouble("7019") && aXmlSerializer.FileVersion > 6000) || (double)aXmlSerializer.FileVersion < Conversions.ToDouble("3101"))
			{
				mBoltBarLengthSideBtm = mBoltBarLengthSide;
				mBoltBarLengthCenterBtm = mBoltBarLengthCenter;
				mBoltBarLengthOffCenterInBtm = mBoltBarLengthOffCenterIn;
				mBoltBarLengthOffCenterOutBtm = mBoltBarLengthOffCenterOut;
				mASideBtm = mASide;
				mACenterBtm = mACenter;
				mAOffCenterInBtm = mAOffCenterIn;
				mAOffCenterOutBtm = mAOffCenterOut;
				mBSideBtm = mBSide;
				mBCenterBtm = mBCenter;
				mBOffCenterInBtm = mBOffCenterIn;
				mBOffCenterOutBtm = mBOffCenterOut;
				RecalculateABC("Side");
				RecalculateABC("Center");
				RecalculateABC("OffCenter");
			}
			else
			{
				cXmlSerializer.ReadSerializable("BoltBarLengthSideBtm", mBoltBarLengthSideBtm);
				cXmlSerializer.ReadSerializable("BoltBarLengthCenterBtm", mBoltBarLengthCenterBtm);
				cXmlSerializer.ReadSerializable("BoltBarLengthOffCenterInBtm", mBoltBarLengthOffCenterInBtm);
				cXmlSerializer.ReadSerializable("BoltBarLengthOffCenterOutBtm", mBoltBarLengthOffCenterOutBtm);
				cXmlSerializer.ReadSerializable("ASideBtm", mASideBtm);
				cXmlSerializer.ReadSerializable("ACenterBtm", mACenterBtm);
				cXmlSerializer.ReadSerializable("AOffCenterInBtm", mAOffCenterInBtm);
				cXmlSerializer.ReadSerializable("AOffCenterOutBtm", mAOffCenterOutBtm);
				cXmlSerializer.ReadSerializable("BSideBtm", mBSideBtm);
				cXmlSerializer.ReadSerializable("BCenterBtm", mBCenterBtm);
				cXmlSerializer.ReadSerializable("BOffCenterInBtm", mBOffCenterInBtm);
				cXmlSerializer.ReadSerializable("BOffCenterOutBtm", mBOffCenterOutBtm);
			}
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
			cXmlSerializer.WriteSerializable("ZBarSet", mZBarSet);
			cXmlSerializer.WriteSerializable("OldDCTopWidthSide", mOldDCTopWidthSide);
			cXmlSerializer.WriteSerializable("OldDCTopWidthCenter", mOldDCTopWidthCenter);
			cXmlSerializer.WriteSerializable("OldDCTopWidthOffCenter", mOldDCTopWidthOffCenter);
			cXmlSerializer.WriteSerializable("OldDCBtnWidthSide", mOldDCBtmWidthSide);
			cXmlSerializer.WriteSerializable("OldDCBtnWidthCenter", mOldDCBtmWidthCenter);
			cXmlSerializer.WriteSerializable("OldDCBtnWidthOffCenter", mOldDCBtmWidthOffCenter);
			cXmlSerializer.WriteSerializable("OldDCOutletWeirHeightSide", mOldDCOutletWeirHeightSide);
			cXmlSerializer.WriteSerializable("OldDCOutletWeirHeightCenter", mOldDCOutletWeirHeightCenter);
			cXmlSerializer.WriteSerializable("OldDCOutletWeirHeightOffCenter", mOldDCOutletWeirHeightOffCenter);
			cXmlSerializer.WriteSerializable("OldDCClearanceSide", mOldDCClearanceSide);
			cXmlSerializer.WriteSerializable("OldDCClearanceCenter", mOldDCClearanceCenter);
			cXmlSerializer.WriteSerializable("OldDCClearanceOffCenter", mOldDCClearanceOffCenter);
			cXmlSerializer.WriteSerializable("BoltBarLengthSide", mBoltBarLengthSide);
			cXmlSerializer.WriteSerializable("BoltBarLengthCenter", mBoltBarLengthCenter);
			cXmlSerializer.WriteSerializable("BoltBarLengthOffCenterIn", mBoltBarLengthOffCenterIn);
			cXmlSerializer.WriteSerializable("BoltBarLengthOffCenterOut", mBoltBarLengthOffCenterOut);
			cXmlSerializer.WriteSerializable("OldDCCenterLineToWall", mOldDCCenterLineToWall);
			cXmlSerializer.WriteSerializable("ASide", mASide);
			cXmlSerializer.WriteSerializable("ACenter", mACenter);
			cXmlSerializer.WriteSerializable("AOffCenterIn", mAOffCenterIn);
			cXmlSerializer.WriteSerializable("AOffCenterOut", mAOffCenterOut);
			cXmlSerializer.WriteSerializable("BSide", mBSide);
			cXmlSerializer.WriteSerializable("BCenter", mBCenter);
			cXmlSerializer.WriteSerializable("BOffCenterIn", mBOffCenterIn);
			cXmlSerializer.WriteSerializable("BOffCenterOut", mBOffCenterOut);
			cXmlSerializer.WriteSerializable("CSide", mCSide);
			cXmlSerializer.WriteSerializable("CCenter", mCCenter);
			cXmlSerializer.WriteSerializable("COffCenterIn", mCOffCenterIn);
			cXmlSerializer.WriteSerializable("COffCenterOut", mCOffCenterOut);
			cXmlSerializer.WriteSerializable("BoltBarLengthSideBtm", mBoltBarLengthSideBtm);
			cXmlSerializer.WriteSerializable("BoltBarLengthCenterBtm", mBoltBarLengthCenterBtm);
			cXmlSerializer.WriteSerializable("BoltBarLengthOffCenterInBtm", mBoltBarLengthOffCenterInBtm);
			cXmlSerializer.WriteSerializable("BoltBarLengthOffCenterOutBtm", mBoltBarLengthOffCenterOutBtm);
			cXmlSerializer.WriteSerializable("ASideBtm", mASideBtm);
			cXmlSerializer.WriteSerializable("ACenterBtm", mACenterBtm);
			cXmlSerializer.WriteSerializable("AOffCenterInBtm", mAOffCenterInBtm);
			cXmlSerializer.WriteSerializable("AOffCenterOutBtm", mAOffCenterOutBtm);
			cXmlSerializer.WriteSerializable("BSideBtm", mBSideBtm);
			cXmlSerializer.WriteSerializable("BCenterBtm", mBCenterBtm);
			cXmlSerializer.WriteSerializable("BOffCenterInBtm", mBOffCenterInBtm);
			cXmlSerializer.WriteSerializable("BOffCenterOutBtm", mBOffCenterOutBtm);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void GetDataFromTemplateZBar(CZBar aSource)
		{
			TrayGeometry = aSource.TrayGeometry;
			ZBarSet.RawValue = aSource.ZBarSet.RawValue;
			OldDCTopWidthSide.SI = aSource.OldDCTopWidthSide.SI;
			OldDCTopWidthCenter.SI = aSource.OldDCTopWidthCenter.SI;
			OldDCTopWidthOffCenter.SI = aSource.OldDCTopWidthOffCenter.SI;
			OldDCBtmWidthSide.SI = aSource.OldDCBtmWidthSide.SI;
			OldDCBtmWidthCenter.SI = aSource.OldDCBtmWidthCenter.SI;
			OldDCBtmWidthOffCenter.SI = aSource.OldDCBtmWidthOffCenter.SI;
			OldDCOutletWeirHeightSide.SI = aSource.OldDCOutletWeirHeightSide.SI;
			OldDCOutletWeirHeightCenter.SI = aSource.OldDCOutletWeirHeightCenter.SI;
			OldDCOutletWeirHeightOffCenter.SI = aSource.OldDCOutletWeirHeightOffCenter.SI;
			OldDCClearanceSide.SI = aSource.OldDCClearanceSide.SI;
			OldDCClearanceCenter.SI = aSource.OldDCClearanceCenter.SI;
			OldDCClearanceOffCenter.SI = aSource.OldDCClearanceOffCenter.SI;
			BoltBarLengthSide.SI = aSource.BoltBarLengthSide.SI;
			BoltBarLengthCenter.SI = aSource.BoltBarLengthCenter.SI;
			BoltBarLengthOffCenterIn.SI = aSource.BoltBarLengthOffCenterIn.SI;
			BoltBarLengthOffCenterOut.SI = aSource.BoltBarLengthOffCenterOut.SI;
			BoltBarLengthSideBtm.SI = aSource.BoltBarLengthSideBtm.SI;
			BoltBarLengthCenterBtm.SI = aSource.BoltBarLengthCenterBtm.SI;
			BoltBarLengthOffCenterInBtm.SI = aSource.BoltBarLengthOffCenterInBtm.SI;
			BoltBarLengthOffCenterOutBtm.SI = aSource.BoltBarLengthOffCenterOutBtm.SI;
			OldDCCenterLineToWall.SI = aSource.OldDCCenterLineToWall.SI;
			ASide.SI = aSource.ASide.SI;
			ACenter.SI = aSource.ACenter.SI;
			AOffCenterIn.SI = aSource.AOffCenterIn.SI;
			AOffCenterOut.SI = aSource.AOffCenterOut.SI;
			ASideBtm.SI = aSource.ASideBtm.SI;
			ACenterBtm.SI = aSource.ACenterBtm.SI;
			AOffCenterInBtm.SI = aSource.AOffCenterInBtm.SI;
			AOffCenterOutBtm.SI = aSource.AOffCenterOutBtm.SI;
			BSide.SI = aSource.BSide.SI;
			BCenter.SI = aSource.BCenter.SI;
			BOffCenterIn.SI = aSource.BOffCenterIn.SI;
			BOffCenterOut.SI = aSource.BOffCenterOut.SI;
			BSideBtm.SI = aSource.BSideBtm.SI;
			BCenterBtm.SI = aSource.BCenterBtm.SI;
			BOffCenterInBtm.SI = aSource.BOffCenterInBtm.SI;
			BOffCenterOutBtm.SI = aSource.BOffCenterOutBtm.SI;
			CSide.SI = aSource.CSide.SI;
			CCenter.SI = aSource.CCenter.SI;
			COffCenterIn.SI = aSource.COffCenterIn.SI;
			COffCenterOut.SI = aSource.COffCenterOut.SI;
		}

		public bool ValidateMandatoryData(short aNumberOfPasses)
		{
			bool flag = true;
			flag &= OldDCTopWidthSide.US > 0.0;
			flag &= BoltBarLengthSide.US > 0.0;
			flag &= BoltBarLengthSideBtm.US > 0.0;
			if (aNumberOfPasses == 2 || aNumberOfPasses == 4)
			{
				flag &= OldDCTopWidthCenter.US > 0.0;
				flag &= BoltBarLengthCenter.US > 0.0;
				flag &= BoltBarLengthCenterBtm.US > 0.0;
			}
			if (aNumberOfPasses == 3 || aNumberOfPasses == 4)
			{
				flag &= OldDCTopWidthOffCenter.US > 0.0;
				flag &= BoltBarLengthOffCenterIn.US > 0.0;
				flag &= BoltBarLengthOffCenterOut.US > 0.0;
				flag &= BoltBarLengthOffCenterInBtm.US > 0.0;
				flag &= BoltBarLengthOffCenterOutBtm.US > 0.0;
				flag &= OldDCCenterLineToWall.US > 0.0;
			}
			return flag;
		}

		public void RecalculateABC(string aAlignment)
		{
			if (TrayGeometry == null)
			{
				Interaction.MsgBox("DEBUG: RecalculateABC in CZBar: TrayGeometry is not set");
				return;
			}
			this.get_A(aAlignment).SI = Conversions.ToDouble(Interaction.IIf(this.get_BoltBarLength(aAlignment).SI > 0.0, this.get_BoltBarLength(aAlignment).SI + 5.0 + 15.0, 0));
			this.get_ABtm(aAlignment).SI = Conversions.ToDouble(Interaction.IIf(this.get_BoltBarLengthBtm(aAlignment).SI > 0.0, this.get_BoltBarLengthBtm(aAlignment).SI + 5.0 + 15.0, 0));
			double num = TrayGeometry.Diameter.US / 2.0;
			mdlSulcolGlobals.eDowncomerSide aDowncomerSide = default(mdlSulcolGlobals.eDowncomerSide);
			short num2 = default(short);
			double num3 = default(double);
			switch (aAlignment)
			{
			case "Side":
			{
				aDowncomerSide = mdlSulcolGlobals.eDowncomerSide.dcsSide;
				num3 = mdlMath.ChordLength(num, OldDCTopWidthSide.US);
				double num4 = mdlMath.ChordLength(num, OldDCBtmWidthSide.US);
				break;
			}
			case "Center":
			{
				aDowncomerSide = mdlSulcolGlobals.eDowncomerSide.dcsCenter;
				num3 = mdlMath.ChordLength(num, num - OldDCTopWidthCenter.US / 2.0);
				double num4 = mdlMath.ChordLength(num, num - OldDCBtmWidthCenter.US / 2.0);
				break;
			}
			case "OffCenter":
			case "Inboard":
				num2 = 1;
				break;
			case "Outboard":
				num2 = -1;
				break;
			}
			switch (aAlignment)
			{
			case "Side":
				this.get_B(aAlignment).US = Conversions.ToDouble(Interaction.IIf(this.get_OldDCTopWidth(aAlignment).US > 0.0, Math.Abs(TrayGeometry.get_downcomer(aDowncomerSide).TopWidth.US - this.get_OldDCTopWidth(aAlignment).US), 0));
				this.get_BBtm(aAlignment).US = Conversions.ToDouble(Interaction.IIf(this.get_OldDCBtmWidth(aAlignment).US > 0.0, Math.Abs(TrayGeometry.get_downcomer(aDowncomerSide).BottomWidth.US - this.get_OldDCBtmWidth(aAlignment).US), 0));
				break;
			case "Center":
				this.get_B(aAlignment).US = Conversions.ToDouble(Operators.DivideObject(Interaction.IIf(this.get_OldDCTopWidth(aAlignment).US > 0.0, Math.Abs(TrayGeometry.get_downcomer(aDowncomerSide).TopWidth.US - this.get_OldDCTopWidth(aAlignment).US), 0), 2));
				this.get_BBtm(aAlignment).US = Conversions.ToDouble(Operators.DivideObject(Interaction.IIf(this.get_OldDCBtmWidth(aAlignment).US > 0.0, Math.Abs(TrayGeometry.get_downcomer(aDowncomerSide).BottomWidth.US - this.get_OldDCBtmWidth(aAlignment).US), 0), 2));
				break;
			case "OffCenter":
			case "Inboard":
			case "Outboard":
				if ((this.get_OldDCTopWidth(aAlignment).US > 0.0) & (OldDCCenterLineToWall.US > 0.0))
				{
					this.get_B(aAlignment).US = Math.Abs(TrayGeometry.OffCenterDistanceTop.US + (double)num2 * TrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.US / 2.0 - (OldDCCenterLineToWall.US + (double)num2 * OldDCTopWidthOffCenter.US / 2.0));
				}
				else
				{
					this.get_B(aAlignment).US = 0.0;
				}
				if ((this.get_OldDCBtmWidth(aAlignment).US > 0.0) & (OldDCCenterLineToWall.US > 0.0))
				{
					this.get_BBtm(aAlignment).US = Math.Abs(TrayGeometry.OffCenterDistanceBtm.US + (double)num2 * TrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.US / 2.0 - (OldDCCenterLineToWall.US + (double)num2 * OldDCBtmWidthOffCenter.US / 2.0));
				}
				else
				{
					this.get_BBtm(aAlignment).US = 0.0;
				}
				if ((OldDCCenterLineToWall.US > 0.0) & (OldDCTopWidthOffCenter.US > 0.0))
				{
					double aDistanceFromWall = OldDCCenterLineToWall.US + (double)num2 * OldDCTopWidthOffCenter.US / 2.0;
					num3 = mdlMath.ChordLength(num, aDistanceFromWall);
				}
				else
				{
					num3 = 0.0;
				}
				if ((OldDCCenterLineToWall.US > 0.0) & (OldDCBtmWidthOffCenter.US > 0.0))
				{
					double aDistanceFromWall = OldDCCenterLineToWall.US + (double)num2 * OldDCBtmWidthOffCenter.US / 2.0;
					num3 = mdlMath.ChordLength(num, aDistanceFromWall);
				}
				else
				{
					num3 = 0.0;
				}
				break;
			}
			this.get_C(aAlignment).US = Conversions.ToDouble(Interaction.IIf(this.get_A(aAlignment).US > 0.0 && num3 > 0.0, num3 - 2.0 * this.get_A(aAlignment).US, 0));
			if (Operators.CompareString(aAlignment, "OffCenter", TextCompare: false) == 0)
			{
				RecalculateABC("Outboard");
			}
		}

		public void SetBoltingBarDefaults(CTrayGeometry aTrayGeometry, bool aSetAlways = false)
		{
			short num = aTrayGeometry.NumberOfPasses.get_RawValue(aForceThrough: false);
			double aDiameterUnified = aTrayGeometry.Diameter.get_UnifiedValue(aForceThrough: false);
			SetBoltingBarDefaultsSide(aSetAlways, aTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide), aDiameterUnified);
			if (num == 2 || num == 4)
			{
				SetBoltingBarDefaultsCenter(aSetAlways, aTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter), aDiameterUnified);
			}
			if (num == 3 || num == 4)
			{
				SetBoltingBarDefaultsOffCenterIn(aSetAlways, aTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter), aDiameterUnified, aTrayGeometry.OffCenterDistanceTop.get_UnifiedValue(aForceThrough: false));
				SetBoltingBarDefaultsOffCenterOut(aSetAlways, aTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter), aDiameterUnified, aTrayGeometry.OffCenterDistanceTop.get_UnifiedValue(aForceThrough: false));
			}
		}

		private void SetBoltingBarDefaultsSide(bool aSetAlways, CDowncomer aDowncomer, double aDiameterUnified)
		{
			double num = aDowncomer.TopWidth.get_UnifiedValue(aForceThrough: false);
			double num2 = aDowncomer.BottomWidth.get_UnifiedValue(aForceThrough: false);
			double num3 = CalcSlopedSideDowncomerBoltBarDefault(aDiameterUnified, num, num2);
			if (aSetAlways || BoltBarLengthSide.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					BoltBarLengthSide.set_UnifiedValue(aForceThrough: false, num3);
				}
				else
				{
					BoltBarLengthSide.set_UnifiedValue(aForceThrough: false, CalcStraightSideDowncomerBoltBarDefault(aDiameterUnified, num));
				}
			}
			if (aSetAlways || BoltBarLengthSideBtm.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					double num4 = mdlMath.ChordLength(aDiameterUnified / 2.0, num);
					double num5 = mdlMath.ChordLength(aDiameterUnified / 2.0, num2);
					BoltBarLengthSideBtm.set_UnifiedValue(aForceThrough: false, num3 - (num4 - num5) / 2.0);
				}
				else
				{
					BoltBarLengthSideBtm.US = BoltBarLengthSide.US;
				}
			}
		}

		private void SetBoltingBarDefaultsCenter(bool aSetAlways, CDowncomer aDowncomer, double aDiameterUnified)
		{
			double num = aDowncomer.TopWidth.get_UnifiedValue(aForceThrough: false);
			double num2 = aDowncomer.BottomWidth.get_UnifiedValue(aForceThrough: false);
			double num3 = CalcSlopedCenterDowncomerBoltBarDefault(aDiameterUnified, num, num2);
			if (aSetAlways || BoltBarLengthCenter.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					double num4 = mdlMath.ChordLength(aDiameterUnified / 2.0, (aDiameterUnified - num) / 2.0);
					double num5 = mdlMath.ChordLength(aDiameterUnified / 2.0, (aDiameterUnified - num2) / 2.0);
					BoltBarLengthCenter.set_UnifiedValue(aForceThrough: false, num3 - (num5 - num4) / 2.0);
				}
				else
				{
					BoltBarLengthCenter.set_UnifiedValue(aForceThrough: false, CalcStraightCenterDowncomerBoltBarDefault(aDiameterUnified, num));
				}
			}
			if (aSetAlways || BoltBarLengthCenterBtm.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					BoltBarLengthCenterBtm.set_UnifiedValue(aForceThrough: false, num3);
				}
				else
				{
					BoltBarLengthCenterBtm.US = BoltBarLengthCenter.US;
				}
			}
		}

		private void SetBoltingBarDefaultsOffCenterIn(bool aSetAlways, CDowncomer aDowncomer, double aDiameterUnified, double aOffCenterDistanceUnified)
		{
			double num = aDowncomer.TopWidth.get_UnifiedValue(aForceThrough: false);
			double num2 = aDowncomer.BottomWidth.get_UnifiedValue(aForceThrough: false);
			double num3 = CalcSlopedOffCenterInDowncmrBoltBarDefault(aDiameterUnified, num, num2, aOffCenterDistanceUnified);
			if (aSetAlways || BoltBarLengthOffCenterIn.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					BoltBarLengthOffCenterIn.set_UnifiedValue(aForceThrough: false, num3);
				}
				else
				{
					BoltBarLengthOffCenterIn.set_UnifiedValue(aForceThrough: false, CalcStraightOffCenterInDowncmrBoltBarDefault(aDiameterUnified, num, aOffCenterDistanceUnified));
				}
			}
			if (aSetAlways || BoltBarLengthOffCenterInBtm.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				double num4 = mdlMath.ChordLength(aDiameterUnified / 2.0, aOffCenterDistanceUnified + num / 2.0);
				double num5 = mdlMath.ChordLength(aDiameterUnified / 2.0, aOffCenterDistanceUnified + num2 / 2.0);
				if (num != num2)
				{
					BoltBarLengthOffCenterInBtm.set_UnifiedValue(aForceThrough: false, num3 - (num4 - num5) / 2.0);
				}
				else
				{
					BoltBarLengthOffCenterInBtm.US = BoltBarLengthOffCenterIn.US;
				}
			}
		}

		private void SetBoltingBarDefaultsOffCenterOut(bool aSetAlways, CDowncomer aDowncomer, double aDiameterUnified, double aOffCenterDistanceUnified)
		{
			double num = aDowncomer.TopWidth.get_UnifiedValue(aForceThrough: false);
			double num2 = aDowncomer.BottomWidth.get_UnifiedValue(aForceThrough: false);
			double num3 = CalcSlopedOffCenterOutDowncmrBoltBarDefault(aDiameterUnified, num, num2, aOffCenterDistanceUnified);
			if (aSetAlways || BoltBarLengthOffCenterOut.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					double num4 = mdlMath.ChordLength(aDiameterUnified / 2.0, aOffCenterDistanceUnified - num / 2.0);
					double num5 = mdlMath.ChordLength(aDiameterUnified / 2.0, aOffCenterDistanceUnified - num2 / 2.0);
					BoltBarLengthOffCenterOut.set_UnifiedValue(aForceThrough: false, num3 - (num5 - num4) / 2.0);
				}
				else
				{
					BoltBarLengthOffCenterOut.set_UnifiedValue(aForceThrough: false, CalcStraightOffCenteroutDowncmrBoltBarDefault(aDiameterUnified, num, aOffCenterDistanceUnified));
				}
			}
			if (aSetAlways || BoltBarLengthOffCenterOutBtm.get_UnifiedValue(aForceThrough: false) == 0.0)
			{
				if (num != num2)
				{
					BoltBarLengthOffCenterOutBtm.set_UnifiedValue(aForceThrough: false, num3);
				}
				else
				{
					BoltBarLengthOffCenterOutBtm.US = BoltBarLengthOffCenterOut.US;
				}
			}
		}

		private double CalcSlopedSideDowncomerBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double aDowncomerBottomWidth)
		{
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			double a = CalcStraightSideDowncomerBoltBarDefault(aDiameter, aDowncomerTopWidth);
			double b = boltingBarOverlap + boltingBarGapSize + mdlMath.Cathetus(aDiameter / 2.0, aDiameter / 2.0 - aDowncomerTopWidth) - mdlMath.Cathetus(aDiameter / 2.0, aDiameter / 2.0 - aDowncomerBottomWidth);
			return mdlSupport.Max(a, b);
		}

		private double CalcStraightSideDowncomerBoltBarDefault(double aDiameter, double aDowncomerTopWidth)
		{
			double supportringWidth = GetSupportringWidth(aDiameter);
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			return boltingBarOverlap + boltingBarGapSize + mdlMath.Cathetus(aDiameter / 2.0, aDiameter / 2.0 - aDowncomerTopWidth) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aDiameter / 2.0 - aDowncomerTopWidth) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aDiameter / 2.0 - aDowncomerTopWidth - GetA()) + mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aDiameter / 2.0 - aDowncomerTopWidth);
		}

		private double CalcSlopedCenterDowncomerBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double aDowncomerBottomWidth)
		{
			return CalcStraightCenterDowncomerBoltBarDefault(aDiameter, aDowncomerTopWidth);
		}

		private double CalcStraightCenterDowncomerBoltBarDefault(double aDiameter, double aDowncomerTopWidth)
		{
			double supportringWidth = GetSupportringWidth(aDiameter);
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			return boltingBarOverlap + boltingBarGapSize + mdlMath.Cathetus(aDiameter / 2.0, aDowncomerTopWidth / 2.0) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aDowncomerTopWidth / 2.0);
		}

		private double CalcSlopedOffCenterInDowncmrBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double aDowncomerBottomWidth, double aOffCenterOffset)
		{
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			double a = CalcStraightOffCenterInDowncmrBoltBarDefault(aDiameter, aDowncomerTopWidth, aOffCenterOffset);
			double b = mdlMath.Cathetus(aDiameter / 2.0, aOffCenterOffset - aDowncomerTopWidth / 2.0) - mdlMath.Cathetus(aDiameter / 2.0, aOffCenterOffset - aDowncomerBottomWidth / 2.0);
			return mdlSupport.Max(a, b);
		}

		private double CalcStraightOffCenterInDowncmrBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double aOffCenterOffset)
		{
			double supportringWidth = GetSupportringWidth(aDiameter);
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			return boltingBarOverlap + boltingBarGapSize + mdlMath.Cathetus(aDiameter / 2.0, aOffCenterOffset - aDowncomerTopWidth / 2.0) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aOffCenterOffset - aDowncomerTopWidth / 2.0) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aOffCenterOffset - aDowncomerTopWidth / 2.0 - GetA()) + mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aOffCenterOffset - aDowncomerTopWidth / 2.0);
		}

		private double CalcSlopedOffCenterOutDowncmrBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double downcomerBottomWidth, double aOffCenterOffset)
		{
			return CalcStraightOffCenteroutDowncmrBoltBarDefault(aDiameter, aDowncomerTopWidth, aOffCenterOffset);
		}

		private double CalcStraightOffCenteroutDowncmrBoltBarDefault(double aDiameter, double aDowncomerTopWidth, double aOffCenterOffset)
		{
			double supportringWidth = GetSupportringWidth(aDiameter);
			double boltingBarOverlap = GetBoltingBarOverlap(aDiameter);
			double boltingBarGapSize = GetBoltingBarGapSize(aDiameter);
			return boltingBarOverlap + boltingBarGapSize + mdlMath.Cathetus(aDiameter / 2.0, aOffCenterOffset + aDowncomerTopWidth / 2.0) - mdlMath.Cathetus((aDiameter - 2.0 * supportringWidth) / 2.0, aOffCenterOffset + aDowncomerTopWidth / 2.0);
		}

		private double GetA()
		{
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				return 5.0;
			}
			return 0.1875;
		}

		private double GetSupportringWidth(double aDiameter)
		{
			double num = 0.0;
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				if (aDiameter <= 800.0)
				{
					return 40.0;
				}
				if (aDiameter <= 2500.0)
				{
					return 50.0;
				}
				if (aDiameter <= 3500.0)
				{
					return 60.0;
				}
				if (aDiameter <= 5000.0)
				{
					return 75.0;
				}
				if (aDiameter <= 7000.0)
				{
					return 85.0;
				}
				if (aDiameter <= 9000.0)
				{
					return 90.0;
				}
				return 100.0;
			}
			if (aDiameter <= 42.0)
			{
				return 1.5;
			}
			if (aDiameter <= 100.0)
			{
				return 2.0;
			}
			if (aDiameter <= 180.0)
			{
				return 2.5;
			}
			if (aDiameter <= 210.0)
			{
				return 3.0;
			}
			return 3.5;
		}

		private double GetBoltingBarOverlap(double aDiameter)
		{
			double num = 0.0;
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				if (aDiameter <= 3000.0)
				{
					return 50.0;
				}
				if (aDiameter <= 4500.0)
				{
					return 55.0;
				}
				return 60.0;
			}
			if (aDiameter <= 120.0)
			{
				return 2.0;
			}
			if (aDiameter <= 180.0)
			{
				return 2.1875;
			}
			return 2.375;
		}

		private double GetBoltingBarGapSize(double aDiameter)
		{
			double num = 0.0;
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.SI)
			{
				if (aDiameter <= 3000.0)
				{
					return 20.0;
				}
				if (aDiameter <= 4500.0)
				{
					return 25.0;
				}
				return 30.0;
			}
			if (aDiameter <= 120.0)
			{
				return 0.75;
			}
			if (aDiameter <= 180.0)
			{
				return 1.0;
			}
			return 1.1875;
		}

		public void RecalculateAbcForPasses(short aNumberOfPasses)
		{
			RecalculateABC("Side");
			if (aNumberOfPasses == 2 || aNumberOfPasses == 4)
			{
				RecalculateABC("Center");
			}
			if (aNumberOfPasses == 3 || aNumberOfPasses == 4)
			{
				RecalculateABC("OffCenter");
			}
		}
	}
}
