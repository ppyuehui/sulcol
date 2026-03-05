using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Import_Export;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CProject : ISerializable
	{
		private CSectionController mSectionController;

		private static CKeyProvider mKeyProvider;

		private CProjektInfo mInfo;

		private string mFileName;

		private bool mModified;

		private CUnitTypeModel mUnitTypeModel;

		private Printer mPrinter;

		private CColumn mColumn;

		private CMaterialProvider mMaterialProvider;

		private CPro2FluidElements mDragDropClipboard;

		private bool mZipped;

		public bool Zipped
		{
			get
			{
				return mZipped;
			}
			set
			{
				mZipped = value;
			}
		}

		public CMaterialProvider MaterialProvider => mMaterialProvider;

		public CPro2FluidElements DragDropPro2FluidClipboard
		{
			get
			{
				return mDragDropClipboard;
			}
			set
			{
				mDragDropClipboard = value;
			}
		}

		public CColumn Column => mColumn;

		public Printer AppPrinter
		{
			get
			{
				return mPrinter;
			}
			set
			{
				mPrinter = value;
			}
		}

		public bool Modified
		{
			get
			{
				return mModified;
			}
			set
			{
				mModified = value;
			}
		}

		public string FileName
		{
			get
			{
				return mFileName;
			}
			set
			{
				mFileName = value;
			}
		}

		public CSectionController SectionController => mSectionController;

		public CProjektInfo Info => mInfo;

		public static CKeyProvider KeyProvider
		{
			get
			{
				if (mKeyProvider == null)
				{
					mKeyProvider = new CKeyProvider();
				}
				return mKeyProvider;
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("SectionController", mSectionController);
			cXmlSerializer.ReadSerializable("KeyProvider", mKeyProvider);
			cXmlSerializer.ReadSerializable("UnitTypeModel", mUnitTypeModel);
			cXmlSerializer.ReadSerializable("Info", mInfo);
			cXmlSerializer.ReadSerializable("Column", mColumn);
			cXmlSerializer.ReadSerializable("MaterialProvider", mMaterialProvider);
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
			cXmlSerializer.WriteSerializable("SectionController", mSectionController);
			cXmlSerializer.WriteSerializable("KeyProvider", mKeyProvider);
			cXmlSerializer.WriteSerializable("Info", mInfo);
			cXmlSerializer.WriteSerializable("UnitTypeModel", mUnitTypeModel);
			cXmlSerializer.WriteSerializable("Column", mColumn);
			cXmlSerializer.WriteSerializable("MaterialProvider", mMaterialProvider);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mSectionController = new CSectionController();
			mInfo = new CProjektInfo();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mColumn = new CColumn();
			mMaterialProvider = new CMaterialProvider();
		}

		public CProject()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mSectionController = null;
			mKeyProvider = null;
			mInfo = null;
			mColumn = null;
			mMaterialProvider = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
