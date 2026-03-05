using System;
using System.Runtime.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CModarcData : IDisposable, ISerializable
	{
		[AccessedThroughProperty("mMinWidthTop")]
		private CValue _mMinWidthTop;

		[AccessedThroughProperty("mMaxWidthTop")]
		private CValue _mMaxWidthTop;

		[AccessedThroughProperty("mL1Top")]
		private CValue _mL1Top;

		private CValue mL2Top;

		[AccessedThroughProperty("mL3Top")]
		private CValue _mL3Top;

		private CValue mMinDistanceTop;

		[AccessedThroughProperty("mMinWidthBottom")]
		private CValue _mMinWidthBottom;

		[AccessedThroughProperty("mMaxWidthBottom")]
		private CValue _mMaxWidthBottom;

		[AccessedThroughProperty("mL1Bottom")]
		private CValue _mL1Bottom;

		private CValue mL2Bottom;

		[AccessedThroughProperty("mL3Bottom")]
		private CValue _mL3Bottom;

		private CValue mMinDistanceBottom;

		private CTrayGeometry mTrayGeometry;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		[AccessedThroughProperty("mNumberOfPasses")]
		private CIntegerValue _mNumberOfPasses;

		private CValue mSideDcAreaTop;

		private CValue mSideDcAreaBottom;

		private CValue mSideDcOutletWeirPicketing;

		private CValue mSideClearanceBlanking;

		private CValue mFlowPathLengthA;

		private CValue mFlowPathLengthB;

		private CValue mFlowPathLengthC;

		private CValue mFlowPathLengthD;

		private CValue mActiveAreaA;

		private CValue mActiveAreaB;

		private CValue mActiveAreaC;

		private CValue mActiveAreaD;

		private bool mSuppressCalculation;

		private virtual CValue mMinWidthTop
		{
			get
			{
				return _mMinWidthTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mMinWidthTop != null)
				{
					_mMinWidthTop.Changed -= obj;
				}
				_mMinWidthTop = value;
				if (_mMinWidthTop != null)
				{
					_mMinWidthTop.Changed += obj;
				}
			}
		}

		private virtual CValue mMaxWidthTop
		{
			get
			{
				return _mMaxWidthTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mMaxWidthTop != null)
				{
					_mMaxWidthTop.Changed -= obj;
				}
				_mMaxWidthTop = value;
				if (_mMaxWidthTop != null)
				{
					_mMaxWidthTop.Changed += obj;
				}
			}
		}

		private virtual CValue mL1Top
		{
			get
			{
				return _mL1Top;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mL1Top != null)
				{
					_mL1Top.Changed -= obj;
				}
				_mL1Top = value;
				if (_mL1Top != null)
				{
					_mL1Top.Changed += obj;
				}
			}
		}

		private virtual CValue mL3Top
		{
			get
			{
				return _mL3Top;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mL3Top != null)
				{
					_mL3Top.Changed -= obj;
				}
				_mL3Top = value;
				if (_mL3Top != null)
				{
					_mL3Top.Changed += obj;
				}
			}
		}

		private virtual CValue mMinWidthBottom
		{
			get
			{
				return _mMinWidthBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mMinWidthBottom != null)
				{
					_mMinWidthBottom.Changed -= obj;
				}
				_mMinWidthBottom = value;
				if (_mMinWidthBottom != null)
				{
					_mMinWidthBottom.Changed += obj;
				}
			}
		}

		private virtual CValue mMaxWidthBottom
		{
			get
			{
				return _mMaxWidthBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mMaxWidthBottom != null)
				{
					_mMaxWidthBottom.Changed -= obj;
				}
				_mMaxWidthBottom = value;
				if (_mMaxWidthBottom != null)
				{
					_mMaxWidthBottom.Changed += obj;
				}
			}
		}

		private virtual CValue mL1Bottom
		{
			get
			{
				return _mL1Bottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mL1Bottom != null)
				{
					_mL1Bottom.Changed -= obj;
				}
				_mL1Bottom = value;
				if (_mL1Bottom != null)
				{
					_mL1Bottom.Changed += obj;
				}
			}
		}

		private virtual CValue mL3Bottom
		{
			get
			{
				return _mL3Bottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mL3Bottom != null)
				{
					_mL3Bottom.Changed -= obj;
				}
				_mL3Bottom = value;
				if (_mL3Bottom != null)
				{
					_mL3Bottom.Changed += obj;
				}
			}
		}

		private virtual CValue mDiameter
		{
			get
			{
				return _mDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = ValueChanged;
				if (_mDiameter != null)
				{
					_mDiameter.Changed -= obj;
				}
				_mDiameter = value;
				if (_mDiameter != null)
				{
					_mDiameter.Changed += obj;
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
				CIntegerValue.ChangedEventHandler obj = ValueChanged;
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

		public CTrayGeometry TrayGeometry
		{
			get
			{
				return mTrayGeometry;
			}
			set
			{
				mTrayGeometry = value;
				mDiameter = mTrayGeometry.Diameter;
				mNumberOfPasses = mTrayGeometry.NumberOfPasses;
				Calculate();
			}
		}

		public CValue MinWidthTop => mMinWidthTop;

		public CValue MinWidthBottom => mMinWidthBottom;

		public CValue MaxWidthTop => mMaxWidthTop;

		public CValue MaxWidthBottom => mMaxWidthBottom;

		public CValue L1Top => mL1Top;

		public CValue L1Bottom => mL1Bottom;

		public CValue L2Top => mL2Top;

		public CValue L2Bottom => mL2Bottom;

		public CValue L3Top => mL3Top;

		public CValue L3Bottom => mL3Bottom;

		public CValue MinDistanceTop => mMinDistanceTop;

		public CValue MinDistanceBottom => mMinDistanceBottom;

		public CValue DcAreaTop => mSideDcAreaTop;

		public CValue DcAreaBottom => mSideDcAreaBottom;

		public CValue OutletWeirPicketing => mSideDcOutletWeirPicketing;

		public CValue ClearanceBlanking => mSideClearanceBlanking;

		public CValue FlowPathLengthA => mFlowPathLengthA;

		public CValue FlowPathLengthB => mFlowPathLengthB;

		public CValue FlowPathLengthC => mFlowPathLengthC;

		public CValue FlowPathLengthD => mFlowPathLengthD;

		public CValue ActiveAreaA => mActiveAreaA;

		public CValue ActiveAreaB => mActiveAreaB;

		public CValue ActiveAreaC => mActiveAreaC;

		public CValue ActiveAreaD => mActiveAreaD;

		public CModarcData()
		{
			mSuppressCalculation = false;
			ClassInitialize();
		}

		private void ClassInitialize()
		{
			mMinWidthTop = ValueFactory.CreateLengthValue(8.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Minimal width top__", "Minimal width top__");
			mMinWidthBottom = ValueFactory.CreateLengthValue(8.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Minimal width bottom__", "Minimal width bottom__");
			mMaxWidthTop = ValueFactory.CreateLengthValue(20.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Maximal width top__", "Maximal width top__");
			mMaxWidthBottom = ValueFactory.CreateLengthValue(20.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Maximal width bottom__", "Maximal width bottom__");
			mL1Top = ValueFactory.CreateLengthValue(5.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L1 top__", "L1 top__");
			mL1Bottom = ValueFactory.CreateLengthValue(5.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L1 bottom__", "L1 bottom__");
			mL2Top = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L2 top__", "L2 top__");
			mL2Bottom = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L2 bottom__", "L2 bottom__");
			mL3Top = ValueFactory.CreateLengthValue(25.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L3 top__", "L3 top__");
			mL3Bottom = ValueFactory.CreateLengthValue(25.0, 0.0, 100000000.0, "#0.00##", "#0.0", "L3 bottom__", "L3 bottom__");
			mMinDistanceTop = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Min distance to tower wall top__", "Min distance to tower wall top__");
			mMinDistanceTop.WarnConstraintValueMinUs = 6.0;
			mMinDistanceTop.ConstraintValueMinUs = 0.0;
			mMinDistanceBottom = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Min distance to tower wall bottom__", "Min distance to tower wall bottom__");
			mMinDistanceBottom.WarnConstraintValueMinUs = 6.0;
			mMinDistanceBottom.ConstraintValueMinUs = 0.0;
			mSideDcAreaTop = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "DC area top__", "DC area top__");
			mSideDcAreaBottom = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "DC area bottom__", "DC area bottom__");
			mSideDcOutletWeirPicketing = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Outlet weir length__", "Outlet weir length__");
			mSideClearanceBlanking = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Clearance length__", "Clearance length__");
			mFlowPathLengthA = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Flow path length panel A__", "Flow path length panel A__");
			mFlowPathLengthB = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Flow path length panel B__", "Flow path length panel B__");
			mFlowPathLengthC = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Flow path length panel C__", "Flow path length panel C__");
			mFlowPathLengthD = ValueFactory.CreateLengthValue(0.0, 0.0, 100000000.0, "#0.00##", "#0.0", "Flow path length panel D__", "Flow path length panel D__");
			mActiveAreaA = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "Active area panel A__", "Active area panel A__");
			mActiveAreaB = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "Active area panel B__", "Active area panel B__");
			mActiveAreaC = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "Active area panel C__", "Active area panel C__");
			mActiveAreaD = ValueFactory.CreateAreaValue(0.0, 0.0, 1000.0, "#0.00", "#0.00", "Active area panel D__", "Active area panel D__");
		}

		private void ValueChanged(object aSender, EventArgs aArgs)
		{
			Calculate();
		}

		internal void Calculate()
		{
			if (!mSuppressCalculation)
			{
				double num = mDiameter.US / 2.0;
				double num2 = mdlMath.ChordLength(num, mMaxWidthTop.US);
				double num3 = mdlMath.ChordLength(num, mMaxWidthBottom.US);
				double a = mdlMath.ChordLength(num, mMinWidthTop.US);
				double a2 = mdlMath.ChordLength(num, mMinWidthBottom.US);
				mMaxWidthTop.ConstraintValueMaxUs = num;
				mMaxWidthTop.WarnConstraintValueMinUs = mMinWidthTop.US;
				mMaxWidthBottom.ConstraintValueMaxUs = num;
				mMaxWidthBottom.WarnConstraintValueMinUs = mMinWidthBottom.US;
				mL1Top.WarnConstraintValueMaxUs = num2 / 2.0;
				mL3Top.WarnConstraintValueMaxUs = mdlSupport.Min(a, num2 - 2.0 * L1Top.US);
				mL1Bottom.WarnConstraintValueMaxUs = num3 / 2.0;
				mL3Bottom.WarnConstraintValueMaxUs = mdlSupport.Min(a2, num2 - 2.0 * L1Bottom.US);
				mL2Top.US = mdlMath.Hypothenuse(mMaxWidthTop.US - mMinWidthTop.US, (num2 - 2.0 * mL1Top.US - mL3Top.US) / 2.0);
				mL2Bottom.US = mdlMath.Hypothenuse(mMaxWidthBottom.US - mMinWidthBottom.US, (num3 - 2.0 * mL1Bottom.US - mL3Bottom.US) / 2.0);
				mMinDistanceTop.US = num - mdlMath.Hypothenuse(num - mMinWidthTop.US, mL3Top.US / 2.0);
				mMinDistanceBottom.US = num - mdlMath.Hypothenuse(num - mMinWidthBottom.US, mL3Bottom.US / 2.0);
				mSideDcOutletWeirPicketing.US = (2.0 * mL1Top.US + 2.0 * mL2Top.US + mL3Top.US) * 0.85 + num2 * 0.15;
				mSideClearanceBlanking.US = 2.0 * mL1Bottom.US + 2.0 * mL2Bottom.US + mL3Bottom.US;
				mSideDcAreaTop.US = mdlMath.Segment(num, num2) / 144.0 - (mMaxWidthTop.US - mMinWidthTop.US) * (num2 - 2.0 * mL1Top.US + mL3Top.US) / 2.0 / 144.0;
				mSideDcAreaBottom.US = mdlMath.Segment(num, num3) / 144.0 - (mMaxWidthBottom.US - mMinWidthBottom.US) * (num3 - 2.0 * mL1Bottom.US + mL3Bottom.US) / 2.0 / 144.0;
				double num4 = mdlMath.CircleArea(num) / 144.0;
				switch (mNumberOfPasses.get_RawValue(aForceThrough: false))
				{
				case 1:
					mFlowPathLengthB.ValueIsNA = true;
					mActiveAreaB.ValueIsNA = true;
					mFlowPathLengthC.ValueIsNA = true;
					mActiveAreaC.ValueIsNA = true;
					mFlowPathLengthD.ValueIsNA = true;
					mActiveAreaD.ValueIsNA = true;
					mFlowPathLengthA.US = mDiameter.US - mMinWidthTop.US - mMinWidthBottom.US;
					mActiveAreaA.US = num4 - mSideDcAreaTop.US - mSideDcAreaBottom.US;
					break;
				case 2:
				{
					mFlowPathLengthC.ValueIsNA = true;
					mActiveAreaC.ValueIsNA = true;
					mFlowPathLengthD.ValueIsNA = true;
					mActiveAreaD.ValueIsNA = true;
					CDowncomer cDowncomer4 = mTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
					mFlowPathLengthA.US = (mDiameter.US - 2.0 * mMinWidthTop.US - cDowncomer4.BottomWidth.US) / 2.0;
					mFlowPathLengthB.US = (mDiameter.US - 2.0 * mMinWidthBottom.US - cDowncomer4.TopWidth.US) / 2.0;
					mActiveAreaA.US = (num4 - 2.0 * mSideDcAreaTop.US - cDowncomer4.BottomArea.US) / 2.0;
					mActiveAreaB.US = (num4 - 2.0 * mSideDcAreaBottom.US - cDowncomer4.TopArea.US) / 2.0;
					break;
				}
				case 3:
				{
					mFlowPathLengthD.ValueIsNA = true;
					mActiveAreaD.ValueIsNA = true;
					CDowncomer cDowncomer3 = mTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
					mFlowPathLengthA.US = mTrayGeometry.OffCenterDistanceBtm.US - cDowncomer3.BottomWidth.US / 2.0 - mMinWidthTop.US;
					mFlowPathLengthB.US = mTrayGeometry.OffCenterDistanceTop.US - cDowncomer3.TopWidth.US / 2.0 - mMinWidthBottom.US;
					mFlowPathLengthC.US = mDiameter.US - mTrayGeometry.OffCenterDistanceTop.US - mTrayGeometry.OffCenterDistanceBtm.US - cDowncomer3.TopWidth.US / 2.0 - cDowncomer3.BottomWidth.US / 2.0;
					mActiveAreaA.US = mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceBtm.US - cDowncomer3.BottomWidth.US / 2.0) / 144.0 - mSideDcAreaTop.US;
					mActiveAreaB.US = mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceTop.US - cDowncomer3.TopWidth.US / 2.0) / 144.0 - mSideDcAreaBottom.US;
					mActiveAreaC.US = num4 - mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceTop.US + cDowncomer3.TopWidth.US / 2.0) / 144.0 - mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceBtm.US + cDowncomer3.BottomWidth.US / 2.0) / 144.0;
					break;
				}
				case 4:
				{
					CDowncomer cDowncomer = mTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
					CDowncomer cDowncomer2 = mTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
					mFlowPathLengthA.US = mTrayGeometry.OffCenterDistanceBtm.US - cDowncomer2.BottomWidth.US / 2.0 - mMinWidthTop.US;
					mFlowPathLengthB.US = num - cDowncomer.TopWidth.US / 2.0 - cDowncomer2.BottomWidth.US / 2.0 - mTrayGeometry.OffCenterDistanceBtm.US;
					mFlowPathLengthC.US = mTrayGeometry.OffCenterDistanceTop.US - cDowncomer2.TopWidth.US / 2.0 - mMinWidthBottom.US;
					mFlowPathLengthD.US = num - cDowncomer.BottomWidth.US / 2.0 - cDowncomer2.TopWidth.US / 2.0 - mTrayGeometry.OffCenterDistanceTop.US;
					mActiveAreaA.US = mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceBtm.US - cDowncomer2.BottomWidth.US / 2.0) / 144.0 - mSideDcAreaTop.US;
					mActiveAreaB.US = mdlMath.SegmentFromHeight(num, num - cDowncomer.TopWidth.US / 2.0) / 144.0 - mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceBtm.US + cDowncomer2.BottomWidth.US / 2.0) / 144.0;
					mActiveAreaC.US = mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceTop.US - cDowncomer2.TopWidth.US / 2.0) / 144.0 - mSideDcAreaBottom.US;
					mActiveAreaD.US = mdlMath.SegmentFromHeight(num, num - cDowncomer.BottomWidth.US / 2.0) / 144.0 - mdlMath.SegmentFromHeight(num, mTrayGeometry.OffCenterDistanceTop.US + cDowncomer2.TopWidth.US / 2.0) / 144.0;
					break;
				}
				}
			}
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteSerializable("ModarcMinWidthTop", mMinWidthTop);
			cXmlSerializer.WriteSerializable("ModarcMinWidthBottom", mMinWidthBottom);
			cXmlSerializer.WriteSerializable("ModarcMaxWidthTop", mMaxWidthTop);
			cXmlSerializer.WriteSerializable("ModarcMaxWidthBottom", mMaxWidthBottom);
			cXmlSerializer.WriteSerializable("ModarcL1Top", mL1Top);
			cXmlSerializer.WriteSerializable("ModarcL1Bottom", mL1Bottom);
			cXmlSerializer.WriteSerializable("ModarcL2Top", mL2Top);
			cXmlSerializer.WriteSerializable("ModarcL2Bottom", mL2Bottom);
			cXmlSerializer.WriteSerializable("ModarcL3Top", mL3Top);
			cXmlSerializer.WriteSerializable("ModarcL3Bottom", mL3Bottom);
			cXmlSerializer.WriteSerializable("ModarcMinDistanceTop", mMinDistanceTop);
			cXmlSerializer.WriteSerializable("ModarcMinDistanceBottom", mMinDistanceBottom);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			mSuppressCalculation = true;
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("ModarcMinWidthTop", mMinWidthTop);
			cXmlSerializer.ReadSerializable("ModarcMinWidthBottom", mMinWidthBottom);
			cXmlSerializer.ReadSerializable("ModarcMaxWidthTop", mMaxWidthTop);
			cXmlSerializer.ReadSerializable("ModarcMaxWidthBottom", mMaxWidthBottom);
			cXmlSerializer.ReadSerializable("ModarcL1Top", mL1Top);
			cXmlSerializer.ReadSerializable("ModarcL1Bottom", mL1Bottom);
			cXmlSerializer.ReadSerializable("ModarcL3Top", mL3Top);
			cXmlSerializer.ReadSerializable("ModarcL3Bottom", mL3Bottom);
			cXmlSerializer.ReadSerializable("ModarcMinDistanceTop", mMinDistanceTop);
			cXmlSerializer.ReadSerializable("ModarcMinDistanceBottom", mMinDistanceBottom);
			cXmlSerializer = null;
			mSuppressCalculation = false;
			Calculate();
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Dispose()
		{
			mMinWidthTop = null;
			mMaxWidthTop = null;
			mL1Top = null;
			mL2Top = null;
			mL3Top = null;
			mMinDistanceTop = null;
			mMinWidthBottom = null;
			mMaxWidthBottom = null;
			mL1Bottom = null;
			mL2Bottom = null;
			mL3Bottom = null;
			mMinDistanceBottom = null;
			mTrayGeometry = null;
			mDiameter = null;
			mNumberOfPasses = null;
			mSideDcAreaTop = null;
			mSideDcAreaBottom = null;
			mSideDcOutletWeirPicketing = null;
			mSideClearanceBlanking = null;
			mFlowPathLengthA = null;
			mFlowPathLengthB = null;
			mFlowPathLengthC = null;
			mFlowPathLengthD = null;
			mActiveAreaA = null;
			mActiveAreaB = null;
			mActiveAreaC = null;
			mActiveAreaD = null;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}

		public void GetValuesFromModarcData(CModarcData aSource, CTrayGeometry aTrayGeometry = null)
		{
			if (aTrayGeometry != null)
			{
				TrayGeometry = aTrayGeometry;
			}
			mSuppressCalculation = true;
			try
			{
				CModarcData cModarcData = aSource;
				MinWidthTop.US = cModarcData.MinWidthTop.US;
				MinWidthBottom.US = cModarcData.MinWidthBottom.US;
				MaxWidthTop.US = cModarcData.MaxWidthTop.US;
				MaxWidthBottom.US = cModarcData.MaxWidthBottom.US;
				L1Top.US = cModarcData.L1Top.US;
				L1Bottom.US = cModarcData.L1Bottom.US;
				L3Top.US = cModarcData.L3Top.US;
				L3Bottom.US = cModarcData.L3Bottom.US;
				cModarcData = null;
			}
			finally
			{
				mSuppressCalculation = false;
			}
			Calculate();
			CopyDependentDataToGeometry(TrayGeometry);
		}

		public void CopyDependentDataToGeometry(CTrayGeometry aGeometry = null)
		{
			if (aGeometry == null)
			{
				aGeometry = TrayGeometry;
			}
			if (aGeometry != null)
			{
				CTrayGeometry cTrayGeometry = aGeometry;
				cTrayGeometry.FlowpathLengthA.SetRawValue(FlowPathLengthA.US);
				cTrayGeometry.FlowpathLengthB.SetRawValue(FlowPathLengthB.US);
				cTrayGeometry.FlowpathLengthC.SetRawValue(FlowPathLengthC.US);
				cTrayGeometry.FlowpathLengthD.SetRawValue(FlowPathLengthD.US);
				cTrayGeometry.ActiveAreaA.SetRawValue(ActiveAreaA.US);
				cTrayGeometry.ActiveAreaB.SetRawValue(ActiveAreaB.US);
				cTrayGeometry.ActiveAreaC.SetRawValue(ActiveAreaC.US);
				cTrayGeometry.ActiveAreaD.SetRawValue(ActiveAreaD.US);
				CDowncomer cDowncomer = cTrayGeometry.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
				cDowncomer.TopArea.SetRawValue(DcAreaTop.US);
				cDowncomer.BottomArea.SetRawValue(DcAreaBottom.US);
				cDowncomer.OutletWeirPicketing.SetRawValue(OutletWeirPicketing.US);
				cDowncomer.ClearanceBlanking.SetRawValue(ClearanceBlanking.US);
				cTrayGeometry = null;
			}
		}

		public bool MandatoryDataOk()
		{
			bool flag = ((((((((((((((((((((((((((((((((((((true && mMinWidthTop.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mMinWidthBottom.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mMaxWidthTop.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mMaxWidthBottom.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mL1Top.US > 0.0) ? true : false) && mL1Bottom.US > 0.0) ? true : false) && mL2Top.US > 0.0) ? true : false) && mL2Bottom.US > 0.0) ? true : false) && mL3Top.US > 0.0) ? true : false) && mL3Bottom.US > 0.0) ? true : false) && mMinDistanceTop.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mMinDistanceBottom.US > 0.0 && mMinWidthTop.State < ErrorState.esError) ? true : false) && mSideDcAreaTop.US > 0.0) ? true : false) && mSideDcAreaBottom.US > 0.0) ? true : false) && mSideDcOutletWeirPicketing.US > 0.0) ? true : false) && mSideClearanceBlanking.US > 0.0) ? true : false) && mFlowPathLengthA.US > 0.0) ? true : false) && mActiveAreaA.US > 0.0) ? true : false);
			if (mNumberOfPasses.get_RawValue(aForceThrough: false) > 1)
			{
				flag = ((((flag && mFlowPathLengthB.US > 0.0) ? true : false) && mActiveAreaB.US > 0.0) ? true : false);
			}
			if (mNumberOfPasses.get_RawValue(aForceThrough: false) > 2)
			{
				flag = ((((flag && mFlowPathLengthC.US > 0.0) ? true : false) && mActiveAreaC.US > 0.0) ? true : false);
			}
			if (mNumberOfPasses.get_RawValue(aForceThrough: false) > 3)
			{
				flag = ((((flag && mFlowPathLengthD.US > 0.0) ? true : false) && mActiveAreaD.US > 0.0) ? true : false);
			}
			return flag;
		}
	}
}
