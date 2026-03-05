using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CTrayDetailedResult : ISerializable
	{
		private CColTrayDetailedResultElement mDetailedElements;

		private CColTrayPanelResultElement mTrayPanels;

		private CValue mOCVTFlow;

		private CValue mOpenValves;

		public CValue OCVTFlow => mOCVTFlow;

		public CValue OpenValves => mOpenValves;

		public CColTrayPanelResultElement TrayPanels => mTrayPanels;

		public CColTrayDetailedResultElement DetailedElements => mDetailedElements;

		public CTrayPanelResultElement trayPanelResultElement => mTrayPanels[aTrayPanel];

		public CTrayDetailedResultElement trayDetailedResultElement => mDetailedElements[aDetailedResultSide];

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		public CTrayDetailedResult()
		{
			mDetailedElements = new CColTrayDetailedResultElement();
			mTrayPanels = new CColTrayPanelResultElement();
			mOCVTFlow = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "OC VT Flow__", "OC VT Flow__");
			mOpenValves = ValueFactory.CreatePercentValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Open Valves__", "Open Valves__");
			mDetailedElements.Add(new CTrayDetailedResultElement(), "Side");
			mDetailedElements.Add(new CTrayDetailedResultElement(), "Center");
			mDetailedElements.Add(new CTrayDetailedResultElement(), "OffCenter");
			mTrayPanels.Add(new CTrayPanelResultElement(), "A");
			mTrayPanels.Add(new CTrayPanelResultElement(), "B");
			mTrayPanels.Add(new CTrayPanelResultElement(), "C");
			mTrayPanels.Add(new CTrayPanelResultElement(), "D");
		}

		protected override void Finalize()
		{
			mDetailedElements = null;
			mTrayPanels = null;
			mOCVTFlow = null;
			mOpenValves = null;
			base.Finalize();
		}
	}
}
