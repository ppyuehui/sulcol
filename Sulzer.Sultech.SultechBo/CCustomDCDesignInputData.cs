using System;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CCustomDCDesignInputData : IDisposable, ISerializable
	{
		private CValue mSideDCTopArea;

		private CValue mSideDCBottomArea;

		private CValue mSideDCWeirLength;

		private CValue mSideDCClearanceLength;

		private CValue mPanelAActiveArea;

		private CValue mPanelAFreeArea;

		private CValue mPanelAFlowPathLength;

		private CValue mCenterDCTopArea;

		private CValue mCenterDCBottomArea;

		private CValue mCenterDCWeirLength;

		private CValue mCenterDCClearanceLength;

		private CValue mPanelBActiveArea;

		private CValue mPanelBFreeArea;

		private CValue mPanelBFlowPathLength;

		private bool disposedValue;

		public CValue SideDCTopArea => mSideDCTopArea;

		public CValue SideDCBottomArea => mSideDCBottomArea;

		public CValue SideDCWeirLength => mSideDCWeirLength;

		public CValue SideDCClearanceLength => mSideDCClearanceLength;

		public CValue PanelAActiveArea => mPanelAActiveArea;

		public CValue PanelAFreeArea => mPanelAFreeArea;

		public CValue PanelAFlowPathLength => mPanelAFlowPathLength;

		public CValue CenterDCTopArea => mCenterDCTopArea;

		public CValue CenterDCBottomArea => mCenterDCBottomArea;

		public CValue CenterDCWeirLength => mCenterDCWeirLength;

		public CValue CenterDCClearanceLength => mCenterDCClearanceLength;

		public CValue PanelBActiveArea => mPanelBActiveArea;

		public CValue PanelBFreeArea => mPanelBFreeArea;

		public CValue PanelBFlowPathLength => mPanelBFlowPathLength;

		public CCustomDCDesignInputData()
		{
			disposedValue = false;
			mSideDCTopArea = ValueFactory.CreateAreaValue();
			mSideDCBottomArea = ValueFactory.CreateAreaValue();
			mSideDCWeirLength = ValueFactory.CreateLengthValue();
			mSideDCClearanceLength = ValueFactory.CreateLengthValue();
			mPanelAActiveArea = ValueFactory.CreateAreaValue();
			mPanelAFreeArea = ValueFactory.CreateAreaValue();
			mPanelAFlowPathLength = ValueFactory.CreateLengthValue();
			mCenterDCTopArea = ValueFactory.CreateAreaValue();
			mCenterDCBottomArea = ValueFactory.CreateAreaValue();
			mCenterDCWeirLength = ValueFactory.CreateLengthValue();
			mCenterDCClearanceLength = ValueFactory.CreateLengthValue();
			mPanelBActiveArea = ValueFactory.CreateAreaValue();
			mPanelBFreeArea = ValueFactory.CreateAreaValue();
			mPanelBFlowPathLength = ValueFactory.CreateLengthValue();
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			throw new NotImplementedException();
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			throw new NotImplementedException();
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				mSideDCTopArea = null;
				mSideDCBottomArea = null;
				mSideDCWeirLength = null;
				mSideDCClearanceLength = null;
				mPanelAActiveArea = null;
				mPanelAFreeArea = null;
				mPanelAFlowPathLength = null;
				mCenterDCTopArea = null;
				mCenterDCBottomArea = null;
				mCenterDCWeirLength = null;
				mCenterDCClearanceLength = null;
				mPanelBActiveArea = null;
				mPanelBFreeArea = null;
				mPanelBFlowPathLength = null;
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
