using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Import_Export;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.My.Resources;
using Sulzer.Sultech.Output;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmMain : Form
	{
		private IContainer components;

		[AccessedThroughProperty("mnuFileNew")]
		private ToolStripMenuItem _mnuFileNew;

		[AccessedThroughProperty("mnuFileOpen")]
		private ToolStripMenuItem _mnuFileOpen;

		[AccessedThroughProperty("mnuFileClose")]
		private ToolStripMenuItem _mnuFileClose;

		[AccessedThroughProperty("mnuFileSep1")]
		private ToolStripSeparator _mnuFileSep1;

		[AccessedThroughProperty("mnuFileSave")]
		private ToolStripMenuItem _mnuFileSave;

		[AccessedThroughProperty("mnuFileSaveZipped")]
		private ToolStripMenuItem _mnuFileSaveZipped;

		[AccessedThroughProperty("mnuFileSaveAs")]
		private ToolStripMenuItem _mnuFileSaveAs;

		[AccessedThroughProperty("mnuFileSaveZippedAs")]
		private ToolStripMenuItem _mnuFileSaveZippedAs;

		[AccessedThroughProperty("mnuFileSep2")]
		private ToolStripSeparator _mnuFileSep2;

		[AccessedThroughProperty("mnuFileOpenPro2File")]
		private ToolStripMenuItem _mnuFileOpenPro2File;

		[AccessedThroughProperty("mnuFileImportSultrayFileStd")]
		private ToolStripMenuItem _mnuFileImportSultrayFileStd;

		[AccessedThroughProperty("mnuFileImportSultrayFileRev")]
		private ToolStripMenuItem _mnuFileImportSultrayFileRev;

		[AccessedThroughProperty("mnuFileImportSultrayFile")]
		private ToolStripMenuItem _mnuFileImportSultrayFile;

		[AccessedThroughProperty("mnuFileImportExcelFile")]
		private ToolStripMenuItem _mnuFileImportExcelFile;

		[AccessedThroughProperty("mnuFileImportAspen")]
		private ToolStripMenuItem _mnuFileImportAspen;

		[AccessedThroughProperty("mnuFileImportPro2")]
		private ToolStripMenuItem _mnuFileImportPro2;

		[AccessedThroughProperty("mnuFileImportSultech")]
		private ToolStripMenuItem _mnuFileImportSultech;

		[AccessedThroughProperty("mnuFileImport")]
		private ToolStripMenuItem _mnuFileImport;

		[AccessedThroughProperty("mnuFileExportRTFExport")]
		private ToolStripMenuItem _mnuFileExportRTFExport;

		[AccessedThroughProperty("mnuFileExportXMLExport")]
		private ToolStripMenuItem _mnuFileExportXMLExport;

		[AccessedThroughProperty("mnuFileExportExcelExport")]
		private ToolStripMenuItem _mnuFileExportExcelExport;

		[AccessedThroughProperty("mnuFileSultechOutput")]
		private ToolStripMenuItem _mnuFileSultechOutput;

		[AccessedThroughProperty("mnuFileExportTRK0035")]
		private ToolStripMenuItem _mnuFileExportTRK0035;

		[AccessedThroughProperty("mnuFileExport")]
		private ToolStripMenuItem _mnuFileExport;

		[AccessedThroughProperty("mnuFileSep6")]
		private ToolStripSeparator _mnuFileSep6;

		[AccessedThroughProperty("mnuFilePreferences")]
		private ToolStripMenuItem _mnuFilePreferences;

		[AccessedThroughProperty("mnuFileSep3")]
		private ToolStripSeparator _mnuFileSep3;

		[AccessedThroughProperty("mnuFileSketch")]
		private ToolStripMenuItem _mnuFileSketch;

		[AccessedThroughProperty("mnuPrintSetup")]
		private ToolStripMenuItem _mnuPrintSetup;

		[AccessedThroughProperty("mnuFilePrintPreview")]
		private ToolStripMenuItem _mnuFilePrintPreview;

		[AccessedThroughProperty("mnuFilePrint")]
		private ToolStripMenuItem _mnuFilePrint;

		[AccessedThroughProperty("mnuFileSep5")]
		private ToolStripSeparator _mnuFileSep5;

		[AccessedThroughProperty("mnuFileExit")]
		private ToolStripMenuItem _mnuFileExit;

		[AccessedThroughProperty("mnuFile")]
		private ToolStripMenuItem _mnuFile;

		[AccessedThroughProperty("mnuEditAddTray")]
		private ToolStripMenuItem _mnuEditAddTray;

		[AccessedThroughProperty("mnuEditInsertTray")]
		private ToolStripMenuItem _mnuEditInsertTray;

		[AccessedThroughProperty("mnuEditAddPacking")]
		private ToolStripMenuItem _mnuEditAddPacking;

		[AccessedThroughProperty("mnuEditInsertPacking")]
		private ToolStripMenuItem _mnuEditInsertPacking;

		[AccessedThroughProperty("mnuEditSep3")]
		private ToolStripSeparator _mnuEditSep3;

		[AccessedThroughProperty("mnuEditCopySection")]
		private ToolStripMenuItem _mnuEditCopySection;

		[AccessedThroughProperty("mnuEditPasteSection")]
		private ToolStripMenuItem _mnuEditPasteSection;

		[AccessedThroughProperty("mnuEditAppendSection")]
		private ToolStripMenuItem _mnuEditAppendSection;

		[AccessedThroughProperty("mnuEditSep2")]
		private ToolStripSeparator _mnuEditSep2;

		[AccessedThroughProperty("mnuEditDeleteSection")]
		private ToolStripMenuItem _mnuEditDeleteSection;

		[AccessedThroughProperty("mnuEditDeleteNotUsedFluidData")]
		private ToolStripMenuItem _mnuEditDeleteNotUsedFluidData;

		[AccessedThroughProperty("mnuEditDeleteNotUsedGeomData")]
		private ToolStripMenuItem _mnuEditDeleteNotUsedGeomData;

		[AccessedThroughProperty("mnuEditSep1")]
		private ToolStripSeparator _mnuEditSep1;

		[AccessedThroughProperty("mnuEditCopy")]
		private ToolStripMenuItem _mnuEditCopy;

		[AccessedThroughProperty("mnuEditPaste")]
		private ToolStripMenuItem _mnuEditPaste;

		[AccessedThroughProperty("mnuEditText")]
		private ToolStripMenuItem _mnuEditText;

		[AccessedThroughProperty("mnuEditSeparator2")]
		private ToolStripSeparator _mnuEditSeparator2;

		[AccessedThroughProperty("mnuEditPumparound")]
		private ToolStripMenuItem _mnuEditPumparound;

		[AccessedThroughProperty("mnuEditTrayStreams")]
		private ToolStripMenuItem _mnuEditTrayStreams;

		[AccessedThroughProperty("mnuEdit")]
		private ToolStripMenuItem _mnuEdit;

		[AccessedThroughProperty("mnuProjectCalculate")]
		private ToolStripMenuItem _mnuProjectCalculate;

		[AccessedThroughProperty("mnuOptionSep1")]
		private ToolStripSeparator _mnuOptionSep1;

		[AccessedThroughProperty("mnuProjectTrayInitialDesign")]
		private ToolStripMenuItem _mnuProjectTrayInitialDesign;

		[AccessedThroughProperty("mnuProjectTrayPerformanceDiagram")]
		private ToolStripMenuItem _mnuProjectTrayPerformanceDiagram;

		[AccessedThroughProperty("mnuProjectTrayOptimizeDowncomerSize")]
		private ToolStripMenuItem _mnuProjectTrayOptimizeDowncomerSize;

		[AccessedThroughProperty("mnuProjectTrayCartridgeTrayParameterTable")]
		private ToolStripMenuItem _mnuProjectTrayCartridgeTrayParameterTable;

		[AccessedThroughProperty("mnuProjectTray")]
		private ToolStripMenuItem _mnuProjectTray;

		[AccessedThroughProperty("mnuProjectPackingPumparound")]
		private ToolStripMenuItem _mnuProjectPackingPumparound;

		[AccessedThroughProperty("mnuProjectPackingSketch")]
		private ToolStripMenuItem _mnuProjectPackingSketch;

		[AccessedThroughProperty("mnuProjectPacking")]
		private ToolStripMenuItem _mnuProjectPacking;

		[AccessedThroughProperty("mnuProjectSep1")]
		private ToolStripSeparator _mnuProjectSep1;

		[AccessedThroughProperty("mnuProjectProjectInformation")]
		private ToolStripMenuItem _mnuProjectProjectInformation;

		[AccessedThroughProperty("mnuProject")]
		private ToolStripMenuItem _mnuProject;

		[AccessedThroughProperty("mnuProjectInformation")]
		private ToolStripMenuItem _mnuProjectInformation;

		[AccessedThroughProperty("mnuWindow")]
		private ToolStripMenuItem _mnuWindow;

		[AccessedThroughProperty("mnuHelpContents")]
		private ToolStripMenuItem _mnuHelpContents;

		[AccessedThroughProperty("mnuHelpSep1")]
		private ToolStripSeparator _mnuHelpSep1;

		[AccessedThroughProperty("mnuHelpSulzerChemtechHomepage")]
		private ToolStripMenuItem _mnuHelpSulzerChemtechHomepage;

		[AccessedThroughProperty("mnuHelpContactSulzerChemtech")]
		private ToolStripMenuItem _mnuHelpContactSulzerChemtech;

		[AccessedThroughProperty("mnuHelpSulcolDownload")]
		private ToolStripMenuItem _mnuHelpSulcolDownload;

		[AccessedThroughProperty("mnuHelpSulzerChemtechWebsite")]
		private ToolStripMenuItem _mnuHelpSulzerChemtechWebsite;

		[AccessedThroughProperty("mnuHelpAboutWhatsNew")]
		private ToolStripMenuItem _mnuHelpAboutWhatsNew;

		[AccessedThroughProperty("mnuHelpBar1")]
		private ToolStripSeparator _mnuHelpBar1;

		[AccessedThroughProperty("mnuHelpAboutSulcol")]
		private ToolStripMenuItem _mnuHelpAboutSulcol;

		[AccessedThroughProperty("mnuHelp")]
		private ToolStripMenuItem _mnuHelp;

		[AccessedThroughProperty("MainMenu1")]
		private MenuStrip _MainMenu1;

		[AccessedThroughProperty("lblUnitType")]
		private ToolStripLabel _lblUnitType;

		[AccessedThroughProperty("cmbCurrentUnitType")]
		private ToolStripComboBox _cmbCurrentUnitType;

		[AccessedThroughProperty("tlbStandard")]
		private ToolStrip _tlbStandard;

		[AccessedThroughProperty("imgListToolbar")]
		private ImageList _imgListToolbar;

		[AccessedThroughProperty("mnuGeometryPopup")]
		private ContextMenuStrip _mnuGeometryPopup;

		[AccessedThroughProperty("mnuGeometryPopupNew")]
		private ToolStripMenuItem _mnuGeometryPopupNew;

		[AccessedThroughProperty("mnuGeometryPopupRename")]
		private ToolStripMenuItem _mnuGeometryPopupRename;

		[AccessedThroughProperty("mnuFluidPopup")]
		private ContextMenuStrip _mnuFluidPopup;

		[AccessedThroughProperty("mnuFluidPopupNew")]
		private ToolStripMenuItem _mnuFluidPopupNew;

		[AccessedThroughProperty("mnuFluidPopupRename")]
		private ToolStripMenuItem _mnuFluidPopupRename;

		[AccessedThroughProperty("StatusStrip1")]
		private StatusStrip _StatusStrip1;

		[AccessedThroughProperty("StatusLabelSulzer")]
		private ToolStripStatusLabel _StatusLabelSulzer;

		[AccessedThroughProperty("StatusLabelCapsLock")]
		private ToolStripStatusLabel _StatusLabelCapsLock;

		[AccessedThroughProperty("StatusLabelNumLock")]
		private ToolStripStatusLabel _StatusLabelNumLock;

		[AccessedThroughProperty("mnuFileSep7")]
		private ToolStripSeparator _mnuFileSep7;

		[AccessedThroughProperty("mnuFileRecentDocuments")]
		private ToolStripMenuItem _mnuFileRecentDocuments;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("ToolStripSeparator1")]
		private ToolStripSeparator _ToolStripSeparator1;

		[AccessedThroughProperty("ToolStripButtonNoNtsHetp")]
		private ToolStripButton _ToolStripButtonNoNtsHetp;

		private CUnitTypeModel mUnitTypeModel;

		private CRegistry mRegistry;

		[AccessedThroughProperty("mMRUMenu")]
		private CMRUMenu _mMRUMenu;

		private CCommandLineArguments mCommandLineArguments;

		private frmPreferences mFrmPreferences;

		[AccessedThroughProperty("mFrmAbout")]
		private frmAbout _mFrmAbout;

		private bool mInitializing;

		private string mHelpfile;

		public virtual ToolStripMenuItem mnuFileNew
		{
			get
			{
				return _mnuFileNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileNew_Click;
				if (_mnuFileNew != null)
				{
					_mnuFileNew.Click -= value2;
				}
				_mnuFileNew = value;
				if (_mnuFileNew != null)
				{
					_mnuFileNew.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileOpen
		{
			get
			{
				return _mnuFileOpen;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileOpen_Click;
				if (_mnuFileOpen != null)
				{
					_mnuFileOpen.Click -= value2;
				}
				_mnuFileOpen = value;
				if (_mnuFileOpen != null)
				{
					_mnuFileOpen.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileClose
		{
			get
			{
				return _mnuFileClose;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileClose_Click;
				if (_mnuFileClose != null)
				{
					_mnuFileClose.Click -= value2;
				}
				_mnuFileClose = value;
				if (_mnuFileClose != null)
				{
					_mnuFileClose.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuFileSep1
		{
			get
			{
				return _mnuFileSep1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileSave
		{
			get
			{
				return _mnuFileSave;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSave_Click;
				if (_mnuFileSave != null)
				{
					_mnuFileSave.Click -= value2;
				}
				_mnuFileSave = value;
				if (_mnuFileSave != null)
				{
					_mnuFileSave.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileSaveZipped
		{
			get
			{
				return _mnuFileSaveZipped;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSaveZipped_Click;
				if (_mnuFileSaveZipped != null)
				{
					_mnuFileSaveZipped.Click -= value2;
				}
				_mnuFileSaveZipped = value;
				if (_mnuFileSaveZipped != null)
				{
					_mnuFileSaveZipped.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileSaveAs
		{
			get
			{
				return _mnuFileSaveAs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSaveAs_Click;
				if (_mnuFileSaveAs != null)
				{
					_mnuFileSaveAs.Click -= value2;
				}
				_mnuFileSaveAs = value;
				if (_mnuFileSaveAs != null)
				{
					_mnuFileSaveAs.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileSaveZippedAs
		{
			get
			{
				return _mnuFileSaveZippedAs;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSaveZippedAs_Click;
				if (_mnuFileSaveZippedAs != null)
				{
					_mnuFileSaveZippedAs.Click -= value2;
				}
				_mnuFileSaveZippedAs = value;
				if (_mnuFileSaveZippedAs != null)
				{
					_mnuFileSaveZippedAs.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuFileSep2
		{
			get
			{
				return _mnuFileSep2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep2 = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileOpenPro2File
		{
			get
			{
				return _mnuFileOpenPro2File;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileOpenPro2File_Click;
				if (_mnuFileOpenPro2File != null)
				{
					_mnuFileOpenPro2File.Click -= value2;
				}
				_mnuFileOpenPro2File = value;
				if (_mnuFileOpenPro2File != null)
				{
					_mnuFileOpenPro2File.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportSultrayFileStd
		{
			get
			{
				return _mnuFileImportSultrayFileStd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportSultrayFileStd_Click;
				if (_mnuFileImportSultrayFileStd != null)
				{
					_mnuFileImportSultrayFileStd.Click -= value2;
				}
				_mnuFileImportSultrayFileStd = value;
				if (_mnuFileImportSultrayFileStd != null)
				{
					_mnuFileImportSultrayFileStd.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportSultrayFileRev
		{
			get
			{
				return _mnuFileImportSultrayFileRev;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportSultrayFileRev_Click;
				if (_mnuFileImportSultrayFileRev != null)
				{
					_mnuFileImportSultrayFileRev.Click -= value2;
				}
				_mnuFileImportSultrayFileRev = value;
				if (_mnuFileImportSultrayFileRev != null)
				{
					_mnuFileImportSultrayFileRev.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportSultrayFile
		{
			get
			{
				return _mnuFileImportSultrayFile;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileImportSultrayFile = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileImportExcelFile
		{
			get
			{
				return _mnuFileImportExcelFile;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportExcelFile_Click;
				if (_mnuFileImportExcelFile != null)
				{
					_mnuFileImportExcelFile.Click -= value2;
				}
				_mnuFileImportExcelFile = value;
				if (_mnuFileImportExcelFile != null)
				{
					_mnuFileImportExcelFile.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportAspen
		{
			get
			{
				return _mnuFileImportAspen;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportAspen_Click;
				if (_mnuFileImportAspen != null)
				{
					_mnuFileImportAspen.Click -= value2;
				}
				_mnuFileImportAspen = value;
				if (_mnuFileImportAspen != null)
				{
					_mnuFileImportAspen.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportPro2
		{
			get
			{
				return _mnuFileImportPro2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportPro2_Click;
				if (_mnuFileImportPro2 != null)
				{
					_mnuFileImportPro2.Click -= value2;
				}
				_mnuFileImportPro2 = value;
				if (_mnuFileImportPro2 != null)
				{
					_mnuFileImportPro2.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImportSultech
		{
			get
			{
				return _mnuFileImportSultech;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileImportSultech_Click;
				if (_mnuFileImportSultech != null)
				{
					_mnuFileImportSultech.Click -= value2;
				}
				_mnuFileImportSultech = value;
				if (_mnuFileImportSultech != null)
				{
					_mnuFileImportSultech.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileImport
		{
			get
			{
				return _mnuFileImport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileImport = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileExportRTFExport
		{
			get
			{
				return _mnuFileExportRTFExport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileExportRTFExport_Click;
				if (_mnuFileExportRTFExport != null)
				{
					_mnuFileExportRTFExport.Click -= value2;
				}
				_mnuFileExportRTFExport = value;
				if (_mnuFileExportRTFExport != null)
				{
					_mnuFileExportRTFExport.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileExportXMLExport
		{
			get
			{
				return _mnuFileExportXMLExport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileExportXMLExport_Click;
				if (_mnuFileExportXMLExport != null)
				{
					_mnuFileExportXMLExport.Click -= value2;
				}
				_mnuFileExportXMLExport = value;
				if (_mnuFileExportXMLExport != null)
				{
					_mnuFileExportXMLExport.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileExportExcelExport
		{
			get
			{
				return _mnuFileExportExcelExport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileExportExcelExport_Click;
				if (_mnuFileExportExcelExport != null)
				{
					_mnuFileExportExcelExport.Click -= value2;
				}
				_mnuFileExportExcelExport = value;
				if (_mnuFileExportExcelExport != null)
				{
					_mnuFileExportExcelExport.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileSultechOutput
		{
			get
			{
				return _mnuFileSultechOutput;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSultechOutput_Click;
				if (_mnuFileSultechOutput != null)
				{
					_mnuFileSultechOutput.Click -= value2;
				}
				_mnuFileSultechOutput = value;
				if (_mnuFileSultechOutput != null)
				{
					_mnuFileSultechOutput.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileExportTRK0035
		{
			get
			{
				return _mnuFileExportTRK0035;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileExportTRK0035_Click;
				if (_mnuFileExportTRK0035 != null)
				{
					_mnuFileExportTRK0035.Click -= value2;
				}
				_mnuFileExportTRK0035 = value;
				if (_mnuFileExportTRK0035 != null)
				{
					_mnuFileExportTRK0035.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFileExport
		{
			get
			{
				return _mnuFileExport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileExport = value;
			}
		}

		public virtual ToolStripSeparator mnuFileSep6
		{
			get
			{
				return _mnuFileSep6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep6 = value;
			}
		}

		public virtual ToolStripMenuItem mnuFilePreferences
		{
			get
			{
				return _mnuFilePreferences;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFilePreferences_Click;
				if (_mnuFilePreferences != null)
				{
					_mnuFilePreferences.Click -= value2;
				}
				_mnuFilePreferences = value;
				if (_mnuFilePreferences != null)
				{
					_mnuFilePreferences.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuFileSep3
		{
			get
			{
				return _mnuFileSep3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep3 = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileSketch
		{
			get
			{
				return _mnuFileSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileSketch_Click;
				if (_mnuFileSketch != null)
				{
					_mnuFileSketch.Click -= value2;
				}
				_mnuFileSketch = value;
				if (_mnuFileSketch != null)
				{
					_mnuFileSketch.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuPrintSetup
		{
			get
			{
				return _mnuPrintSetup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuPrintSetup = value;
			}
		}

		public virtual ToolStripMenuItem mnuFilePrintPreview
		{
			get
			{
				return _mnuFilePrintPreview;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFilePrintPreview_Click;
				if (_mnuFilePrintPreview != null)
				{
					_mnuFilePrintPreview.Click -= value2;
				}
				_mnuFilePrintPreview = value;
				if (_mnuFilePrintPreview != null)
				{
					_mnuFilePrintPreview.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFilePrint
		{
			get
			{
				return _mnuFilePrint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFilePrint_Click;
				if (_mnuFilePrint != null)
				{
					_mnuFilePrint.Click -= value2;
				}
				_mnuFilePrint = value;
				if (_mnuFilePrint != null)
				{
					_mnuFilePrint.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuFileSep5
		{
			get
			{
				return _mnuFileSep5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep5 = value;
			}
		}

		public virtual ToolStripMenuItem mnuFileExit
		{
			get
			{
				return _mnuFileExit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuFileExit_Click;
				if (_mnuFileExit != null)
				{
					_mnuFileExit.Click -= value2;
				}
				_mnuFileExit = value;
				if (_mnuFileExit != null)
				{
					_mnuFileExit.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuFile
		{
			get
			{
				return _mnuFile;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFile = value;
			}
		}

		public virtual ToolStripMenuItem mnuEditAddTray
		{
			get
			{
				return _mnuEditAddTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditAddTray_Click;
				if (_mnuEditAddTray != null)
				{
					_mnuEditAddTray.Click -= value2;
				}
				_mnuEditAddTray = value;
				if (_mnuEditAddTray != null)
				{
					_mnuEditAddTray.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditInsertTray
		{
			get
			{
				return _mnuEditInsertTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditInsertTray_Click;
				if (_mnuEditInsertTray != null)
				{
					_mnuEditInsertTray.Click -= value2;
				}
				_mnuEditInsertTray = value;
				if (_mnuEditInsertTray != null)
				{
					_mnuEditInsertTray.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditAddPacking
		{
			get
			{
				return _mnuEditAddPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditAddPacking_Click;
				if (_mnuEditAddPacking != null)
				{
					_mnuEditAddPacking.Click -= value2;
				}
				_mnuEditAddPacking = value;
				if (_mnuEditAddPacking != null)
				{
					_mnuEditAddPacking.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditInsertPacking
		{
			get
			{
				return _mnuEditInsertPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditInsertPacking_Click;
				if (_mnuEditInsertPacking != null)
				{
					_mnuEditInsertPacking.Click -= value2;
				}
				_mnuEditInsertPacking = value;
				if (_mnuEditInsertPacking != null)
				{
					_mnuEditInsertPacking.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuEditSep3
		{
			get
			{
				return _mnuEditSep3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEditSep3 = value;
			}
		}

		public virtual ToolStripMenuItem mnuEditCopySection
		{
			get
			{
				return _mnuEditCopySection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditCopySection_Click;
				if (_mnuEditCopySection != null)
				{
					_mnuEditCopySection.Click -= value2;
				}
				_mnuEditCopySection = value;
				if (_mnuEditCopySection != null)
				{
					_mnuEditCopySection.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditPasteSection
		{
			get
			{
				return _mnuEditPasteSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditPasteSection_Click;
				if (_mnuEditPasteSection != null)
				{
					_mnuEditPasteSection.Click -= value2;
				}
				_mnuEditPasteSection = value;
				if (_mnuEditPasteSection != null)
				{
					_mnuEditPasteSection.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditAppendSection
		{
			get
			{
				return _mnuEditAppendSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditAppendSection_Click;
				if (_mnuEditAppendSection != null)
				{
					_mnuEditAppendSection.Click -= value2;
				}
				_mnuEditAppendSection = value;
				if (_mnuEditAppendSection != null)
				{
					_mnuEditAppendSection.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuEditSep2
		{
			get
			{
				return _mnuEditSep2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEditSep2 = value;
			}
		}

		public virtual ToolStripMenuItem mnuEditDeleteSection
		{
			get
			{
				return _mnuEditDeleteSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditDeleteSection_Click;
				if (_mnuEditDeleteSection != null)
				{
					_mnuEditDeleteSection.Click -= value2;
				}
				_mnuEditDeleteSection = value;
				if (_mnuEditDeleteSection != null)
				{
					_mnuEditDeleteSection.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditDeleteNotUsedFluidData
		{
			get
			{
				return _mnuEditDeleteNotUsedFluidData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditDeleteNotUsedFluidData_Click;
				if (_mnuEditDeleteNotUsedFluidData != null)
				{
					_mnuEditDeleteNotUsedFluidData.Click -= value2;
				}
				_mnuEditDeleteNotUsedFluidData = value;
				if (_mnuEditDeleteNotUsedFluidData != null)
				{
					_mnuEditDeleteNotUsedFluidData.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditDeleteNotUsedGeomData
		{
			get
			{
				return _mnuEditDeleteNotUsedGeomData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditDeleteNotUsedGeomData_Click;
				if (_mnuEditDeleteNotUsedGeomData != null)
				{
					_mnuEditDeleteNotUsedGeomData.Click -= value2;
				}
				_mnuEditDeleteNotUsedGeomData = value;
				if (_mnuEditDeleteNotUsedGeomData != null)
				{
					_mnuEditDeleteNotUsedGeomData.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuEditSep1
		{
			get
			{
				return _mnuEditSep1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEditSep1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuEditCopy
		{
			get
			{
				return _mnuEditCopy;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditCopy_Click;
				if (_mnuEditCopy != null)
				{
					_mnuEditCopy.Click -= value2;
				}
				_mnuEditCopy = value;
				if (_mnuEditCopy != null)
				{
					_mnuEditCopy.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditPaste
		{
			get
			{
				return _mnuEditPaste;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditPaste_Click;
				if (_mnuEditPaste != null)
				{
					_mnuEditPaste.Click -= value2;
				}
				_mnuEditPaste = value;
				if (_mnuEditPaste != null)
				{
					_mnuEditPaste.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditText
		{
			get
			{
				return _mnuEditText;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEditText = value;
			}
		}

		public virtual ToolStripSeparator mnuEditSeparator2
		{
			get
			{
				return _mnuEditSeparator2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEditSeparator2 = value;
			}
		}

		public virtual ToolStripMenuItem mnuEditPumparound
		{
			get
			{
				return _mnuEditPumparound;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditPumparound_Click;
				if (_mnuEditPumparound != null)
				{
					_mnuEditPumparound.Click -= value2;
				}
				_mnuEditPumparound = value;
				if (_mnuEditPumparound != null)
				{
					_mnuEditPumparound.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEditTrayStreams
		{
			get
			{
				return _mnuEditTrayStreams;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuEditTrayStreams_Click;
				if (_mnuEditTrayStreams != null)
				{
					_mnuEditTrayStreams.Click -= value2;
				}
				_mnuEditTrayStreams = value;
				if (_mnuEditTrayStreams != null)
				{
					_mnuEditTrayStreams.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuEdit
		{
			get
			{
				return _mnuEdit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuEdit = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectCalculate
		{
			get
			{
				return _mnuProjectCalculate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuProjectCalculate_Click;
				if (_mnuProjectCalculate != null)
				{
					_mnuProjectCalculate.Click -= value2;
				}
				_mnuProjectCalculate = value;
				if (_mnuProjectCalculate != null)
				{
					_mnuProjectCalculate.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuOptionSep1
		{
			get
			{
				return _mnuOptionSep1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuOptionSep1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectTrayInitialDesign
		{
			get
			{
				return _mnuProjectTrayInitialDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectTrayInitialDesign = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectTrayPerformanceDiagram
		{
			get
			{
				return _mnuProjectTrayPerformanceDiagram;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectTrayPerformanceDiagram = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectTrayOptimizeDowncomerSize
		{
			get
			{
				return _mnuProjectTrayOptimizeDowncomerSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectTrayOptimizeDowncomerSize = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectTrayCartridgeTrayParameterTable
		{
			get
			{
				return _mnuProjectTrayCartridgeTrayParameterTable;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectTrayCartridgeTrayParameterTable = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectTray
		{
			get
			{
				return _mnuProjectTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectTray = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectPackingPumparound
		{
			get
			{
				return _mnuProjectPackingPumparound;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuProjectPackingPumparound_Click;
				if (_mnuProjectPackingPumparound != null)
				{
					_mnuProjectPackingPumparound.Click -= value2;
				}
				_mnuProjectPackingPumparound = value;
				if (_mnuProjectPackingPumparound != null)
				{
					_mnuProjectPackingPumparound.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuProjectPackingSketch
		{
			get
			{
				return _mnuProjectPackingSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuProjectPackingSketch_Click;
				if (_mnuProjectPackingSketch != null)
				{
					_mnuProjectPackingSketch.Click -= value2;
				}
				_mnuProjectPackingSketch = value;
				if (_mnuProjectPackingSketch != null)
				{
					_mnuProjectPackingSketch.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuProjectPacking
		{
			get
			{
				return _mnuProjectPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectPacking = value;
			}
		}

		public virtual ToolStripSeparator mnuProjectSep1
		{
			get
			{
				return _mnuProjectSep1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProjectSep1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectProjectInformation
		{
			get
			{
				return _mnuProjectProjectInformation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuProjectProjectInformation_Click;
				if (_mnuProjectProjectInformation != null)
				{
					_mnuProjectProjectInformation.Click -= value2;
				}
				_mnuProjectProjectInformation = value;
				if (_mnuProjectProjectInformation != null)
				{
					_mnuProjectProjectInformation.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuProject
		{
			get
			{
				return _mnuProject;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuProject = value;
			}
		}

		public virtual ToolStripMenuItem mnuProjectInformation
		{
			get
			{
				return _mnuProjectInformation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuProjectInformation_Click;
				if (_mnuProjectInformation != null)
				{
					_mnuProjectInformation.Click -= value2;
				}
				_mnuProjectInformation = value;
				if (_mnuProjectInformation != null)
				{
					_mnuProjectInformation.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuWindow
		{
			get
			{
				return _mnuWindow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuWindow = value;
			}
		}

		public virtual ToolStripMenuItem mnuHelpContents
		{
			get
			{
				return _mnuHelpContents;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpContents_Click;
				if (_mnuHelpContents != null)
				{
					_mnuHelpContents.Click -= value2;
				}
				_mnuHelpContents = value;
				if (_mnuHelpContents != null)
				{
					_mnuHelpContents.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuHelpSep1
		{
			get
			{
				return _mnuHelpSep1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuHelpSep1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuHelpSulzerChemtechHomepage
		{
			get
			{
				return _mnuHelpSulzerChemtechHomepage;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpSulzerChemtechHomepage_Click;
				if (_mnuHelpSulzerChemtechHomepage != null)
				{
					_mnuHelpSulzerChemtechHomepage.Click -= value2;
				}
				_mnuHelpSulzerChemtechHomepage = value;
				if (_mnuHelpSulzerChemtechHomepage != null)
				{
					_mnuHelpSulzerChemtechHomepage.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuHelpContactSulzerChemtech
		{
			get
			{
				return _mnuHelpContactSulzerChemtech;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpContactSulzerChemtech_Click;
				if (_mnuHelpContactSulzerChemtech != null)
				{
					_mnuHelpContactSulzerChemtech.Click -= value2;
				}
				_mnuHelpContactSulzerChemtech = value;
				if (_mnuHelpContactSulzerChemtech != null)
				{
					_mnuHelpContactSulzerChemtech.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuHelpSulcolDownload
		{
			get
			{
				return _mnuHelpSulcolDownload;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpSulcolDownload_Click;
				if (_mnuHelpSulcolDownload != null)
				{
					_mnuHelpSulcolDownload.Click -= value2;
				}
				_mnuHelpSulcolDownload = value;
				if (_mnuHelpSulcolDownload != null)
				{
					_mnuHelpSulcolDownload.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuHelpSulzerChemtechWebsite
		{
			get
			{
				return _mnuHelpSulzerChemtechWebsite;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuHelpSulzerChemtechWebsite = value;
			}
		}

		public virtual ToolStripMenuItem mnuHelpAboutWhatsNew
		{
			get
			{
				return _mnuHelpAboutWhatsNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpAboutWhatsNew_Click;
				if (_mnuHelpAboutWhatsNew != null)
				{
					_mnuHelpAboutWhatsNew.Click -= value2;
				}
				_mnuHelpAboutWhatsNew = value;
				if (_mnuHelpAboutWhatsNew != null)
				{
					_mnuHelpAboutWhatsNew.Click += value2;
				}
			}
		}

		public virtual ToolStripSeparator mnuHelpBar1
		{
			get
			{
				return _mnuHelpBar1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuHelpBar1 = value;
			}
		}

		public virtual ToolStripMenuItem mnuHelpAboutSulcol
		{
			get
			{
				return _mnuHelpAboutSulcol;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mnuHelpAboutSulcol_Click;
				if (_mnuHelpAboutSulcol != null)
				{
					_mnuHelpAboutSulcol.Click -= value2;
				}
				_mnuHelpAboutSulcol = value;
				if (_mnuHelpAboutSulcol != null)
				{
					_mnuHelpAboutSulcol.Click += value2;
				}
			}
		}

		public virtual ToolStripMenuItem mnuHelp
		{
			get
			{
				return _mnuHelp;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuHelp = value;
			}
		}

		public virtual MenuStrip MainMenu1
		{
			get
			{
				return _MainMenu1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_MainMenu1 = value;
			}
		}

		internal virtual ToolStripLabel lblUnitType
		{
			get
			{
				return _lblUnitType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblUnitType = value;
			}
		}

		internal virtual ToolStripComboBox cmbCurrentUnitType
		{
			get
			{
				return _cmbCurrentUnitType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmbCurrentUnitType_SelectedIndexChanged;
				if (_cmbCurrentUnitType != null)
				{
					_cmbCurrentUnitType.SelectedIndexChanged -= value2;
				}
				_cmbCurrentUnitType = value;
				if (_cmbCurrentUnitType != null)
				{
					_cmbCurrentUnitType.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual ToolStrip tlbStandard
		{
			get
			{
				return _tlbStandard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolStripItemClickedEventHandler value2 = tlbStandard_ButtonClick;
				if (_tlbStandard != null)
				{
					_tlbStandard.ItemClicked -= value2;
				}
				_tlbStandard = value;
				if (_tlbStandard != null)
				{
					_tlbStandard.ItemClicked += value2;
				}
			}
		}

		internal virtual ImageList imgListToolbar
		{
			get
			{
				return _imgListToolbar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgListToolbar = value;
			}
		}

		internal virtual ContextMenuStrip mnuGeometryPopup
		{
			get
			{
				return _mnuGeometryPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuGeometryPopup = value;
			}
		}

		internal virtual ToolStripMenuItem mnuGeometryPopupNew
		{
			get
			{
				return _mnuGeometryPopupNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuGeometryPopupNew = value;
			}
		}

		internal virtual ToolStripMenuItem mnuGeometryPopupRename
		{
			get
			{
				return _mnuGeometryPopupRename;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuGeometryPopupRename = value;
			}
		}

		internal virtual ContextMenuStrip mnuFluidPopup
		{
			get
			{
				return _mnuFluidPopup;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFluidPopup = value;
			}
		}

		internal virtual ToolStripMenuItem mnuFluidPopupNew
		{
			get
			{
				return _mnuFluidPopupNew;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFluidPopupNew = value;
			}
		}

		internal virtual ToolStripMenuItem mnuFluidPopupRename
		{
			get
			{
				return _mnuFluidPopupRename;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFluidPopupRename = value;
			}
		}

		internal virtual StatusStrip StatusStrip1
		{
			get
			{
				return _StatusStrip1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_StatusStrip1 = value;
			}
		}

		internal virtual ToolStripStatusLabel StatusLabelSulzer
		{
			get
			{
				return _StatusLabelSulzer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_StatusLabelSulzer = value;
			}
		}

		internal virtual ToolStripStatusLabel StatusLabelCapsLock
		{
			get
			{
				return _StatusLabelCapsLock;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_StatusLabelCapsLock = value;
			}
		}

		internal virtual ToolStripStatusLabel StatusLabelNumLock
		{
			get
			{
				return _StatusLabelNumLock;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_StatusLabelNumLock = value;
			}
		}

		internal virtual ToolStripSeparator mnuFileSep7
		{
			get
			{
				return _mnuFileSep7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileSep7 = value;
			}
		}

		internal virtual ToolStripMenuItem mnuFileRecentDocuments
		{
			get
			{
				return _mnuFileRecentDocuments;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mnuFileRecentDocuments = value;
			}
		}

		internal virtual HelpProvider HelpProvider
		{
			get
			{
				return _HelpProvider;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_HelpProvider = value;
			}
		}

		internal virtual ToolStripSeparator ToolStripSeparator1
		{
			get
			{
				return _ToolStripSeparator1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ToolStripSeparator1 = value;
			}
		}

		internal virtual ToolStripButton ToolStripButtonNoNtsHetp
		{
			get
			{
				return _ToolStripButtonNoNtsHetp;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = ToolStripButtonNoNtsHetp_Click;
				if (_ToolStripButtonNoNtsHetp != null)
				{
					_ToolStripButtonNoNtsHetp.Click -= value2;
				}
				_ToolStripButtonNoNtsHetp = value;
				if (_ToolStripButtonNoNtsHetp != null)
				{
					_ToolStripButtonNoNtsHetp.Click += value2;
				}
			}
		}

		private virtual CMRUMenu mMRUMenu
		{
			get
			{
				return _mMRUMenu;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CMRUMenu.ClickEventHandler obj = mMRUMenu_Click;
				if (_mMRUMenu != null)
				{
					_mMRUMenu.Click -= obj;
				}
				_mMRUMenu = value;
				if (_mMRUMenu != null)
				{
					_mMRUMenu.Click += obj;
				}
			}
		}

		private virtual frmAbout mFrmAbout
		{
			get
			{
				return _mFrmAbout;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				FormClosedEventHandler value2 = mFrmAbout_FormClosed;
				if (_mFrmAbout != null)
				{
					_mFrmAbout.FormClosed -= value2;
				}
				_mFrmAbout = value;
				if (_mFrmAbout != null)
				{
					_mFrmAbout.FormClosed += value2;
				}
			}
		}

		public string Helpfile => mHelpfile;

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmMain));
			this.MainMenu1 = new System.Windows.Forms.MenuStrip();
			this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileClose = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFileSave = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSaveZipped = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSaveZippedAs = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep2 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFileOpenPro2File = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImport = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportSultrayFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportSultrayFileStd = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportSultrayFileRev = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportExcelFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportAspen = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportPro2 = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileImportSultech = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileExport = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileExportRTFExport = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileExportXMLExport = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileExportExcelExport = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSultechOutput = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileExportTRK0035 = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep6 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFilePreferences = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep3 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFileSketch = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuPrintSetup = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFilePrintPreview = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFilePrint = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep5 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFileRecentDocuments = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFileSep7 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditAddTray = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditInsertTray = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditAddPacking = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditInsertPacking = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditSep3 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuEditCopySection = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditPasteSection = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditAppendSection = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditSep2 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuEditDeleteSection = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditDeleteNotUsedFluidData = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditDeleteNotUsedGeomData = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuEditText = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuEditPumparound = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuEditTrayStreams = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProject = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectCalculate = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuOptionSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuProjectTray = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectTrayInitialDesign = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectTrayPerformanceDiagram = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectTrayOptimizeDowncomerSize = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectTrayCartridgeTrayParameterTable = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectPacking = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectPackingPumparound = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectPackingSketch = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuProjectProjectInformation = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuProjectInformation = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpContents = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuHelpSulzerChemtechWebsite = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpSulzerChemtechHomepage = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpContactSulzerChemtech = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpSulcolDownload = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpAboutWhatsNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelpBar1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuHelpAboutSulcol = new System.Windows.Forms.ToolStripMenuItem();
			this.lblUnitType = new System.Windows.Forms.ToolStripLabel();
			this.cmbCurrentUnitType = new System.Windows.Forms.ToolStripComboBox();
			this.tlbStandard = new System.Windows.Forms.ToolStrip();
			this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.ToolStripButtonNoNtsHetp = new System.Windows.Forms.ToolStripButton();
			this.imgListToolbar = new System.Windows.Forms.ImageList(this.components);
			this.mnuGeometryPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuGeometryPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuGeometryPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuFluidPopupNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuFluidPopupRename = new System.Windows.Forms.ToolStripMenuItem();
			this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
			this.StatusLabelSulzer = new System.Windows.Forms.ToolStripStatusLabel();
			this.StatusLabelNumLock = new System.Windows.Forms.ToolStripStatusLabel();
			this.StatusLabelCapsLock = new System.Windows.Forms.ToolStripStatusLabel();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.MainMenu1.SuspendLayout();
			this.tlbStandard.SuspendLayout();
			this.mnuGeometryPopup.SuspendLayout();
			this.mnuFluidPopup.SuspendLayout();
			this.StatusStrip1.SuspendLayout();
			this.SuspendLayout();
			this.MainMenu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuFile, this.mnuEdit, this.mnuProject, this.mnuProjectInformation, this.mnuWindow, this.mnuHelp });
			System.Drawing.Point point2 = (this.MainMenu1.Location = new System.Drawing.Point(0, 0));
			this.MainMenu1.MdiWindowListItem = this.mnuWindow;
			this.MainMenu1.Name = "MainMenu1";
			this.MainMenu1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			System.Drawing.Size size2 = (this.MainMenu1.Size = new System.Drawing.Size(765, 24));
			this.MainMenu1.TabIndex = 4;
			this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[23]
			{
				this.mnuFileNew, this.mnuFileOpen, this.mnuFileClose, this.mnuFileSep1, this.mnuFileSave, this.mnuFileSaveZipped, this.mnuFileSaveAs, this.mnuFileSaveZippedAs, this.mnuFileSep2, this.mnuFileOpenPro2File,
				this.mnuFileImport, this.mnuFileExport, this.mnuFileSep6, this.mnuFilePreferences, this.mnuFileSep3, this.mnuFileSketch, this.mnuPrintSetup, this.mnuFilePrintPreview, this.mnuFilePrint, this.mnuFileSep5,
				this.mnuFileRecentDocuments, this.mnuFileSep7, this.mnuFileExit
			});
			this.mnuFile.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuFile.Name = "mnuFile";
			size2 = (this.mnuFile.Size = new System.Drawing.Size(35, 20));
			this.mnuFile.Text = "&File";
			this.mnuFileNew.Name = "mnuFileNew";
			this.mnuFileNew.ShortcutKeys = System.Windows.Forms.Keys.W | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuFileNew.Size = new System.Drawing.Size(164, 22));
			this.mnuFileNew.Text = "&New";
			this.mnuFileOpen.Name = "mnuFileOpen";
			this.mnuFileOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuFileOpen.Size = new System.Drawing.Size(164, 22));
			this.mnuFileOpen.Text = "&Open";
			this.mnuFileClose.Name = "mnuFileClose";
			size2 = (this.mnuFileClose.Size = new System.Drawing.Size(164, 22));
			this.mnuFileClose.Text = "&Close";
			this.mnuFileSep1.Name = "mnuFileSep1";
			size2 = (this.mnuFileSep1.Size = new System.Drawing.Size(161, 6));
			this.mnuFileSave.Name = "mnuFileSave";
			this.mnuFileSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuFileSave.Size = new System.Drawing.Size(164, 22));
			this.mnuFileSave.Text = "&Save";
			this.mnuFileSaveZipped.Name = "mnuFileSaveZipped";
			size2 = (this.mnuFileSaveZipped.Size = new System.Drawing.Size(164, 22));
			this.mnuFileSaveZipped.Text = "Save &Zipped";
			this.mnuFileSaveZipped.Visible = false;
			this.mnuFileSaveAs.Name = "mnuFileSaveAs";
			this.mnuFileSaveAs.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuFileSaveAs.Size = new System.Drawing.Size(164, 22));
			this.mnuFileSaveAs.Text = "Save &As...";
			this.mnuFileSaveZippedAs.Name = "mnuFileSaveZippedAs";
			size2 = (this.mnuFileSaveZippedAs.Size = new System.Drawing.Size(164, 22));
			this.mnuFileSaveZippedAs.Text = "Save Zipped As...";
			this.mnuFileSep2.Name = "mnuFileSep2";
			size2 = (this.mnuFileSep2.Size = new System.Drawing.Size(161, 6));
			this.mnuFileOpenPro2File.Name = "mnuFileOpenPro2File";
			size2 = (this.mnuFileOpenPro2File.Size = new System.Drawing.Size(164, 22));
			this.mnuFileOpenPro2File.Text = "Open Pro/II File";
			this.mnuFileImport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.mnuFileImportSultrayFile, this.mnuFileImportExcelFile, this.mnuFileImportAspen, this.mnuFileImportPro2, this.mnuFileImportSultech });
			this.mnuFileImport.Name = "mnuFileImport";
			size2 = (this.mnuFileImport.Size = new System.Drawing.Size(164, 22));
			this.mnuFileImport.Text = "&Import";
			this.mnuFileImportSultrayFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuFileImportSultrayFileStd, this.mnuFileImportSultrayFileRev });
			this.mnuFileImportSultrayFile.Name = "mnuFileImportSultrayFile";
			size2 = (this.mnuFileImportSultrayFile.Size = new System.Drawing.Size(182, 22));
			this.mnuFileImportSultrayFile.Text = "Import Sul&Tray File";
			this.mnuFileImportSultrayFileStd.Name = "mnuFileImportSultrayFileStd";
			size2 = (this.mnuFileImportSultrayFileStd.Size = new System.Drawing.Size(197, 22));
			this.mnuFileImportSultrayFileStd.Text = "Case 1 -> Top Section";
			this.mnuFileImportSultrayFileRev.Name = "mnuFileImportSultrayFileRev";
			size2 = (this.mnuFileImportSultrayFileRev.Size = new System.Drawing.Size(197, 22));
			this.mnuFileImportSultrayFileRev.Text = "Case 1 -> Bottom Section";
			this.mnuFileImportExcelFile.Name = "mnuFileImportExcelFile";
			size2 = (this.mnuFileImportExcelFile.Size = new System.Drawing.Size(182, 22));
			this.mnuFileImportExcelFile.Text = "Import &Excel File";
			this.mnuFileImportAspen.Name = "mnuFileImportAspen";
			size2 = (this.mnuFileImportAspen.Size = new System.Drawing.Size(182, 22));
			this.mnuFileImportAspen.Text = "Import &Aspen File";
			this.mnuFileImportPro2.Name = "mnuFileImportPro2";
			size2 = (this.mnuFileImportPro2.Size = new System.Drawing.Size(182, 22));
			this.mnuFileImportPro2.Text = "Import &Pro/II File";
			this.mnuFileImportSultech.Name = "mnuFileImportSultech";
			size2 = (this.mnuFileImportSultech.Size = new System.Drawing.Size(182, 22));
			this.mnuFileImportSultech.Text = "Import Sulte&ch 5.5 File";
			this.mnuFileExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.mnuFileExportRTFExport, this.mnuFileExportXMLExport, this.mnuFileExportExcelExport, this.mnuFileSultechOutput, this.mnuFileExportTRK0035 });
			this.mnuFileExport.Name = "mnuFileExport";
			size2 = (this.mnuFileExport.Size = new System.Drawing.Size(164, 22));
			this.mnuFileExport.Text = "&Export";
			this.mnuFileExportRTFExport.Name = "mnuFileExportRTFExport";
			size2 = (this.mnuFileExportRTFExport.Size = new System.Drawing.Size(146, 22));
			this.mnuFileExportRTFExport.Text = "&RTF Export";
			this.mnuFileExportXMLExport.Name = "mnuFileExportXMLExport";
			size2 = (this.mnuFileExportXMLExport.Size = new System.Drawing.Size(146, 22));
			this.mnuFileExportXMLExport.Text = "&XML Export";
			this.mnuFileExportExcelExport.Name = "mnuFileExportExcelExport";
			size2 = (this.mnuFileExportExcelExport.Size = new System.Drawing.Size(146, 22));
			this.mnuFileExportExcelExport.Text = "&Excel Export";
			this.mnuFileSultechOutput.Name = "mnuFileSultechOutput";
			size2 = (this.mnuFileSultechOutput.Size = new System.Drawing.Size(146, 22));
			this.mnuFileSultechOutput.Text = "&Sultech Output";
			this.mnuFileExportTRK0035.Name = "mnuFileExportTRK0035";
			size2 = (this.mnuFileExportTRK0035.Size = new System.Drawing.Size(146, 22));
			this.mnuFileExportTRK0035.Text = "&TRK0035";
			this.mnuFileSep6.Name = "mnuFileSep6";
			size2 = (this.mnuFileSep6.Size = new System.Drawing.Size(161, 6));
			this.mnuFilePreferences.Name = "mnuFilePreferences";
			size2 = (this.mnuFilePreferences.Size = new System.Drawing.Size(164, 22));
			this.mnuFilePreferences.Text = "P&references";
			this.mnuFileSep3.Name = "mnuFileSep3";
			size2 = (this.mnuFileSep3.Size = new System.Drawing.Size(161, 6));
			this.mnuFileSketch.Name = "mnuFileSketch";
			size2 = (this.mnuFileSketch.Size = new System.Drawing.Size(164, 22));
			this.mnuFileSketch.Text = "S&ketch";
			this.mnuPrintSetup.Name = "mnuPrintSetup";
			size2 = (this.mnuPrintSetup.Size = new System.Drawing.Size(164, 22));
			this.mnuPrintSetup.Text = "Print Setup ...";
			this.mnuPrintSetup.Visible = false;
			this.mnuFilePrintPreview.Name = "mnuFilePrintPreview";
			size2 = (this.mnuFilePrintPreview.Size = new System.Drawing.Size(164, 22));
			this.mnuFilePrintPreview.Text = "Print Pre&view";
			this.mnuFilePrint.Name = "mnuFilePrint";
			this.mnuFilePrint.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuFilePrint.Size = new System.Drawing.Size(164, 22));
			this.mnuFilePrint.Text = "&Print ...";
			this.mnuFileSep5.Name = "mnuFileSep5";
			size2 = (this.mnuFileSep5.Size = new System.Drawing.Size(161, 6));
			this.mnuFileRecentDocuments.Name = "mnuFileRecentDocuments";
			size2 = (this.mnuFileRecentDocuments.Size = new System.Drawing.Size(164, 22));
			this.mnuFileRecentDocuments.Text = "Recent &Documents";
			this.mnuFileSep7.Name = "mnuFileSep7";
			size2 = (this.mnuFileSep7.Size = new System.Drawing.Size(161, 6));
			this.mnuFileExit.Name = "mnuFileExit";
			size2 = (this.mnuFileExit.Size = new System.Drawing.Size(164, 22));
			this.mnuFileExit.Text = "E&xit";
			this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[17]
			{
				this.mnuEditAddTray, this.mnuEditInsertTray, this.mnuEditAddPacking, this.mnuEditInsertPacking, this.mnuEditSep3, this.mnuEditCopySection, this.mnuEditPasteSection, this.mnuEditAppendSection, this.mnuEditSep2, this.mnuEditDeleteSection,
				this.mnuEditDeleteNotUsedFluidData, this.mnuEditDeleteNotUsedGeomData, this.mnuEditSep1, this.mnuEditText, this.mnuEditSeparator2, this.mnuEditPumparound, this.mnuEditTrayStreams
			});
			this.mnuEdit.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuEdit.Name = "mnuEdit";
			size2 = (this.mnuEdit.Size = new System.Drawing.Size(37, 20));
			this.mnuEdit.Text = "&Edit";
			this.mnuEditAddTray.Name = "mnuEditAddTray";
			this.mnuEditAddTray.ShortcutKeys = System.Windows.Forms.Keys.F7;
			size2 = (this.mnuEditAddTray.Size = new System.Drawing.Size(227, 22));
			this.mnuEditAddTray.Text = "Add &Tray";
			this.mnuEditInsertTray.Name = "mnuEditInsertTray";
			size2 = (this.mnuEditInsertTray.Size = new System.Drawing.Size(227, 22));
			this.mnuEditInsertTray.Text = "Inse&rt Tray";
			this.mnuEditAddPacking.Name = "mnuEditAddPacking";
			this.mnuEditAddPacking.ShortcutKeys = System.Windows.Forms.Keys.F8;
			size2 = (this.mnuEditAddPacking.Size = new System.Drawing.Size(227, 22));
			this.mnuEditAddPacking.Text = "Add &Packing";
			this.mnuEditInsertPacking.Name = "mnuEditInsertPacking";
			size2 = (this.mnuEditInsertPacking.Size = new System.Drawing.Size(227, 22));
			this.mnuEditInsertPacking.Text = "I&nsert Packing";
			this.mnuEditSep3.Name = "mnuEditSep3";
			size2 = (this.mnuEditSep3.Size = new System.Drawing.Size(224, 6));
			this.mnuEditCopySection.Name = "mnuEditCopySection";
			this.mnuEditCopySection.ShortcutKeys = System.Windows.Forms.Keys.Insert | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuEditCopySection.Size = new System.Drawing.Size(227, 22));
			this.mnuEditCopySection.Text = "&Copy Section";
			this.mnuEditPasteSection.Name = "mnuEditPasteSection";
			this.mnuEditPasteSection.ShortcutKeys = System.Windows.Forms.Keys.Insert | System.Windows.Forms.Keys.Shift;
			size2 = (this.mnuEditPasteSection.Size = new System.Drawing.Size(227, 22));
			this.mnuEditPasteSection.Text = "Pa&ste Section";
			this.mnuEditAppendSection.Name = "mnuEditAppendSection";
			this.mnuEditAppendSection.ShortcutKeys = System.Windows.Forms.Keys.Y | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuEditAppendSection.Size = new System.Drawing.Size(227, 22));
			this.mnuEditAppendSection.Text = "&Append Section";
			this.mnuEditSep2.Name = "mnuEditSep2";
			size2 = (this.mnuEditSep2.Size = new System.Drawing.Size(224, 6));
			this.mnuEditDeleteSection.Name = "mnuEditDeleteSection";
			this.mnuEditDeleteSection.ShortcutKeys = System.Windows.Forms.Keys.Delete | System.Windows.Forms.Keys.Shift;
			size2 = (this.mnuEditDeleteSection.Size = new System.Drawing.Size(227, 22));
			this.mnuEditDeleteSection.Text = "&Delete Section";
			this.mnuEditDeleteNotUsedFluidData.Name = "mnuEditDeleteNotUsedFluidData";
			this.mnuEditDeleteNotUsedFluidData.ShortcutKeys = System.Windows.Forms.Keys.F3;
			size2 = (this.mnuEditDeleteNotUsedFluidData.Size = new System.Drawing.Size(227, 22));
			this.mnuEditDeleteNotUsedFluidData.Text = "Delete Not Used Fluid Data";
			this.mnuEditDeleteNotUsedGeomData.Name = "mnuEditDeleteNotUsedGeomData";
			this.mnuEditDeleteNotUsedGeomData.ShortcutKeys = System.Windows.Forms.Keys.F4;
			size2 = (this.mnuEditDeleteNotUsedGeomData.Size = new System.Drawing.Size(227, 22));
			this.mnuEditDeleteNotUsedGeomData.Text = "Delete Not Used Geom Data";
			this.mnuEditSep1.Name = "mnuEditSep1";
			size2 = (this.mnuEditSep1.Size = new System.Drawing.Size(224, 6));
			this.mnuEditText.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuEditCopy, this.mnuEditPaste });
			this.mnuEditText.Name = "mnuEditText";
			size2 = (this.mnuEditText.Size = new System.Drawing.Size(227, 22));
			this.mnuEditText.Text = "Text";
			this.mnuEditCopy.Name = "mnuEditCopy";
			this.mnuEditCopy.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuEditCopy.Size = new System.Drawing.Size(139, 22));
			this.mnuEditCopy.Text = "&Copy";
			this.mnuEditPaste.Name = "mnuEditPaste";
			this.mnuEditPaste.ShortcutKeys = System.Windows.Forms.Keys.V | System.Windows.Forms.Keys.Control;
			size2 = (this.mnuEditPaste.Size = new System.Drawing.Size(139, 22));
			this.mnuEditPaste.Text = "&Paste";
			this.mnuEditSeparator2.Name = "mnuEditSeparator2";
			size2 = (this.mnuEditSeparator2.Size = new System.Drawing.Size(224, 6));
			this.mnuEditPumparound.Name = "mnuEditPumparound";
			size2 = (this.mnuEditPumparound.Size = new System.Drawing.Size(227, 22));
			this.mnuEditPumparound.Text = "Pumparound";
			this.mnuEditTrayStreams.Name = "mnuEditTrayStreams";
			size2 = (this.mnuEditTrayStreams.Size = new System.Drawing.Size(227, 22));
			this.mnuEditTrayStreams.Text = "&Tray Streams";
			this.mnuProject.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuProjectCalculate, this.mnuOptionSep1, this.mnuProjectTray, this.mnuProjectPacking, this.mnuProjectSep1, this.mnuProjectProjectInformation });
			this.mnuProject.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuProject.Name = "mnuProject";
			size2 = (this.mnuProject.Size = new System.Drawing.Size(53, 20));
			this.mnuProject.Text = "&Project";
			this.mnuProject.Visible = false;
			this.mnuProjectCalculate.Checked = true;
			this.mnuProjectCalculate.CheckState = System.Windows.Forms.CheckState.Checked;
			this.mnuProjectCalculate.Name = "mnuProjectCalculate";
			size2 = (this.mnuProjectCalculate.Size = new System.Drawing.Size(167, 22));
			this.mnuProjectCalculate.Text = "&Calculate";
			this.mnuProjectCalculate.Visible = false;
			this.mnuOptionSep1.Name = "mnuOptionSep1";
			size2 = (this.mnuOptionSep1.Size = new System.Drawing.Size(164, 6));
			this.mnuOptionSep1.Visible = false;
			this.mnuProjectTray.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuProjectTrayInitialDesign, this.mnuProjectTrayPerformanceDiagram, this.mnuProjectTrayOptimizeDowncomerSize, this.mnuProjectTrayCartridgeTrayParameterTable });
			this.mnuProjectTray.Name = "mnuProjectTray";
			size2 = (this.mnuProjectTray.Size = new System.Drawing.Size(167, 22));
			this.mnuProjectTray.Text = "&Tray";
			this.mnuProjectTray.Visible = false;
			this.mnuProjectTrayInitialDesign.Name = "mnuProjectTrayInitialDesign";
			size2 = (this.mnuProjectTrayInitialDesign.Size = new System.Drawing.Size(226, 22));
			this.mnuProjectTrayInitialDesign.Text = "&Initial Design";
			this.mnuProjectTrayPerformanceDiagram.Name = "mnuProjectTrayPerformanceDiagram";
			size2 = (this.mnuProjectTrayPerformanceDiagram.Size = new System.Drawing.Size(226, 22));
			this.mnuProjectTrayPerformanceDiagram.Text = "?&Performance Diagram?";
			this.mnuProjectTrayOptimizeDowncomerSize.Name = "mnuProjectTrayOptimizeDowncomerSize";
			size2 = (this.mnuProjectTrayOptimizeDowncomerSize.Size = new System.Drawing.Size(226, 22));
			this.mnuProjectTrayOptimizeDowncomerSize.Text = "&Optimize Downcomer Size";
			this.mnuProjectTrayCartridgeTrayParameterTable.Name = "mnuProjectTrayCartridgeTrayParameterTable";
			size2 = (this.mnuProjectTrayCartridgeTrayParameterTable.Size = new System.Drawing.Size(226, 22));
			this.mnuProjectTrayCartridgeTrayParameterTable.Text = "&Cartridge Tray Parameter Table";
			this.mnuProjectPacking.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuProjectPackingPumparound, this.mnuProjectPackingSketch });
			this.mnuProjectPacking.Name = "mnuProjectPacking";
			size2 = (this.mnuProjectPacking.Size = new System.Drawing.Size(167, 22));
			this.mnuProjectPacking.Text = "&Packing";
			this.mnuProjectPacking.Visible = false;
			this.mnuProjectPackingPumparound.Name = "mnuProjectPackingPumparound";
			size2 = (this.mnuProjectPackingPumparound.Size = new System.Drawing.Size(144, 22));
			this.mnuProjectPackingPumparound.Text = "?&Pumparound?";
			this.mnuProjectPackingSketch.Name = "mnuProjectPackingSketch";
			size2 = (this.mnuProjectPackingSketch.Size = new System.Drawing.Size(144, 22));
			this.mnuProjectPackingSketch.Text = "?&Sketch?";
			this.mnuProjectSep1.Name = "mnuProjectSep1";
			size2 = (this.mnuProjectSep1.Size = new System.Drawing.Size(164, 6));
			this.mnuProjectSep1.Visible = false;
			this.mnuProjectProjectInformation.Name = "mnuProjectProjectInformation";
			size2 = (this.mnuProjectProjectInformation.Size = new System.Drawing.Size(167, 22));
			this.mnuProjectProjectInformation.Text = "Project &Information";
			this.mnuProjectInformation.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuProjectInformation.Name = "mnuProjectInformation";
			size2 = (this.mnuProjectInformation.Size = new System.Drawing.Size(53, 20));
			this.mnuProjectInformation.Text = "&Project";
			this.mnuWindow.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuWindow.Name = "mnuWindow";
			size2 = (this.mnuWindow.Size = new System.Drawing.Size(57, 20));
			this.mnuWindow.Text = "&Window";
			this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuHelpContents, this.mnuHelpSep1, this.mnuHelpSulzerChemtechWebsite, this.mnuHelpAboutWhatsNew, this.mnuHelpBar1, this.mnuHelpAboutSulcol });
			this.mnuHelp.MergeAction = System.Windows.Forms.MergeAction.Remove;
			this.mnuHelp.Name = "mnuHelp";
			size2 = (this.mnuHelp.Size = new System.Drawing.Size(40, 20));
			this.mnuHelp.Text = "&Help";
			this.mnuHelpContents.Name = "mnuHelpContents";
			size2 = (this.mnuHelpContents.Size = new System.Drawing.Size(196, 22));
			this.mnuHelpContents.Text = "&Contents";
			this.mnuHelpSep1.Name = "mnuHelpSep1";
			size2 = (this.mnuHelpSep1.Size = new System.Drawing.Size(193, 6));
			this.mnuHelpSulzerChemtechWebsite.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.mnuHelpSulzerChemtechHomepage, this.mnuHelpContactSulzerChemtech, this.mnuHelpSulcolDownload });
			this.mnuHelpSulzerChemtechWebsite.Name = "mnuHelpSulzerChemtechWebsite";
			size2 = (this.mnuHelpSulzerChemtechWebsite.Size = new System.Drawing.Size(196, 22));
			this.mnuHelpSulzerChemtechWebsite.Text = "Sulzer Chemtech &Website";
			this.mnuHelpSulzerChemtechHomepage.Name = "mnuHelpSulzerChemtechHomepage";
			size2 = (this.mnuHelpSulzerChemtechHomepage.Size = new System.Drawing.Size(208, 22));
			this.mnuHelpSulzerChemtechHomepage.Text = "Sulzer Chemtech &Homepage";
			this.mnuHelpContactSulzerChemtech.Name = "mnuHelpContactSulzerChemtech";
			size2 = (this.mnuHelpContactSulzerChemtech.Size = new System.Drawing.Size(208, 22));
			this.mnuHelpContactSulzerChemtech.Text = "&Contact Sulzer Chemtech";
			this.mnuHelpSulcolDownload.Name = "mnuHelpSulcolDownload";
			size2 = (this.mnuHelpSulcolDownload.Size = new System.Drawing.Size(208, 22));
			this.mnuHelpSulcolDownload.Text = "SULCOL &Download";
			this.mnuHelpAboutWhatsNew.Name = "mnuHelpAboutWhatsNew";
			size2 = (this.mnuHelpAboutWhatsNew.Size = new System.Drawing.Size(196, 22));
			this.mnuHelpAboutWhatsNew.Text = "What's &new?";
			this.mnuHelpBar1.Name = "mnuHelpBar1";
			size2 = (this.mnuHelpBar1.Size = new System.Drawing.Size(193, 6));
			this.mnuHelpAboutSulcol.Name = "mnuHelpAboutSulcol";
			size2 = (this.mnuHelpAboutSulcol.Size = new System.Drawing.Size(196, 22));
			this.mnuHelpAboutSulcol.Text = "&About SULCOL...";
			this.lblUnitType.BackColor = System.Drawing.SystemColors.Control;
			this.lblUnitType.Name = "lblUnitType";
			size2 = (this.lblUnitType.Size = new System.Drawing.Size(57, 22));
			this.lblUnitType.Text = "Unit Type:";
			this.cmbCurrentUnitType.AutoSize = false;
			this.cmbCurrentUnitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCurrentUnitType.Items.AddRange(new object[2] { "US", "SI" });
			this.cmbCurrentUnitType.Name = "cmbCurrentUnitType";
			size2 = (this.cmbCurrentUnitType.Size = new System.Drawing.Size(50, 21));
			this.tlbStandard.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.lblUnitType, this.cmbCurrentUnitType, this.ToolStripSeparator1, this.ToolStripButtonNoNtsHetp });
			point2 = (this.tlbStandard.Location = new System.Drawing.Point(0, 24));
			this.tlbStandard.Name = "tlbStandard";
			this.tlbStandard.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			size2 = (this.tlbStandard.Size = new System.Drawing.Size(765, 25));
			this.tlbStandard.TabIndex = 6;
			this.tlbStandard.Text = "ToolStrip1";
			this.ToolStripSeparator1.Name = "ToolStripSeparator1";
			size2 = (this.ToolStripSeparator1.Size = new System.Drawing.Size(6, 25));
			this.ToolStripButtonNoNtsHetp.CheckOnClick = true;
			this.ToolStripButtonNoNtsHetp.Image = Sulzer.Sultech.My.Resources.Resources.unchecked16x16;
			this.ToolStripButtonNoNtsHetp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.ToolStripButtonNoNtsHetp.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.ToolStripButtonNoNtsHetp.Name = "ToolStripButtonNoNtsHetp";
			size2 = (this.ToolStripButtonNoNtsHetp.Size = new System.Drawing.Size(91, 22));
			this.ToolStripButtonNoNtsHetp.Text = "No NTS/HETP";
			this.imgListToolbar.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imgListToolbar.ImageStream");
			this.imgListToolbar.TransparentColor = System.Drawing.Color.Transparent;
			this.imgListToolbar.Images.SetKeyName(0, "New.bmp");
			this.imgListToolbar.Images.SetKeyName(1, "Open.bmp");
			this.imgListToolbar.Images.SetKeyName(2, "Save.bmp");
			this.imgListToolbar.Images.SetKeyName(3, "Print.bmp");
			this.imgListToolbar.Images.SetKeyName(4, "PrintPreview.bmp");
			this.imgListToolbar.Images.SetKeyName(5, "Cut.bmp");
			this.imgListToolbar.Images.SetKeyName(6, "Copy.bmp");
			this.imgListToolbar.Images.SetKeyName(7, "Paste.bmp");
			this.imgListToolbar.Images.SetKeyName(8, "Settings.bmp");
			this.imgListToolbar.Images.SetKeyName(9, "Forward.bmp");
			this.imgListToolbar.Images.SetKeyName(10, "Back.bmp");
			this.imgListToolbar.Images.SetKeyName(11, "Notizblock.bmp");
			this.imgListToolbar.Images.SetKeyName(12, "Book.bmp");
			this.imgListToolbar.Images.SetKeyName(13, "Computer.bmp");
			this.imgListToolbar.Images.SetKeyName(14, "Globus.bmp");
			this.imgListToolbar.Images.SetKeyName(15, "Help.bmp");
			this.imgListToolbar.Images.SetKeyName(16, "Diagram.bmp");
			this.imgListToolbar.Images.SetKeyName(17, "Hammer.bmp");
			this.imgListToolbar.Images.SetKeyName(18, "sketch.ico");
			this.imgListToolbar.Images.SetKeyName(19, "pumparound.ico");
			this.imgListToolbar.Images.SetKeyName(20, "TrayNozzleOverview.ico");
			this.imgListToolbar.Images.SetKeyName(21, "Pro2.ico");
			this.imgListToolbar.Images.SetKeyName(22, "Sulcol.bmp");
			this.imgListToolbar.Images.SetKeyName(23, "checked16x16.bmp");
			this.imgListToolbar.Images.SetKeyName(24, "unchecked16x16.bmp");
			this.mnuGeometryPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuGeometryPopupNew, this.mnuGeometryPopupRename });
			this.mnuGeometryPopup.Name = "mnuGeometryPopup";
			size2 = (this.mnuGeometryPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuGeometryPopupNew.Name = "mnuGeometryPopupNew";
			size2 = (this.mnuGeometryPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupNew.Text = "New (copy)";
			this.mnuGeometryPopupRename.Name = "mnuGeometryPopupRename";
			size2 = (this.mnuGeometryPopupRename.Size = new System.Drawing.Size(129, 22));
			this.mnuGeometryPopupRename.Text = "Rename";
			this.mnuFluidPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuFluidPopupNew, this.mnuFluidPopupRename });
			this.mnuFluidPopup.Name = "mnuFluidPopup";
			size2 = (this.mnuFluidPopup.Size = new System.Drawing.Size(130, 48));
			this.mnuFluidPopupNew.Name = "mnuFluidPopupNew";
			size2 = (this.mnuFluidPopupNew.Size = new System.Drawing.Size(129, 22));
			this.mnuFluidPopupNew.Text = "New (copy)";
			this.mnuFluidPopupRename.Name = "mnuFluidPopupRename";
			size2 = (this.mnuFluidPopupRename.Size = new System.Drawing.Size(129, 22));
			this.mnuFluidPopupRename.Text = "Rename";
			this.StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.StatusLabelSulzer, this.StatusLabelNumLock, this.StatusLabelCapsLock });
			point2 = (this.StatusStrip1.Location = new System.Drawing.Point(0, 640));
			this.StatusStrip1.Name = "StatusStrip1";
			size2 = (this.StatusStrip1.Size = new System.Drawing.Size(765, 22));
			this.StatusStrip1.TabIndex = 8;
			this.StatusStrip1.Text = "StatusStrip1";
			this.StatusLabelSulzer.AutoSize = false;
			this.StatusLabelSulzer.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.StatusLabelSulzer.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.StatusLabelSulzer.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
			this.StatusLabelSulzer.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold);
			this.StatusLabelSulzer.Image = (System.Drawing.Image)resources.GetObject("StatusLabelSulzer.Image");
			this.StatusLabelSulzer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.StatusLabelSulzer.Name = "StatusLabelSulzer";
			size2 = (this.StatusLabelSulzer.Size = new System.Drawing.Size(100, 17));
			this.StatusLabelSulzer.Text = "Sulzer";
			this.StatusLabelNumLock.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.StatusLabelNumLock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.StatusLabelNumLock.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
			this.StatusLabelNumLock.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.StatusLabelNumLock.Name = "StatusLabelNumLock";
			size2 = (this.StatusLabelNumLock.Size = new System.Drawing.Size(54, 17));
			this.StatusLabelNumLock.Text = "NUM ON";
			this.StatusLabelCapsLock.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.StatusLabelCapsLock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.StatusLabelCapsLock.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
			this.StatusLabelCapsLock.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.StatusLabelCapsLock.Name = "StatusLabelCapsLock";
			size2 = (this.StatusLabelCapsLock.Size = new System.Drawing.Size(58, 17));
			this.StatusLabelCapsLock.Text = "CAPS ON";
			this.BackColor = System.Drawing.SystemColors.AppWorkspace;
			size2 = (this.ClientSize = new System.Drawing.Size(765, 662));
			this.Controls.Add(this.tlbStandard);
			this.Controls.Add(this.MainMenu1);
			this.Controls.Add(this.StatusStrip1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.IsMdiContainer = true;
			this.KeyPreview = true;
			point2 = (this.Location = new System.Drawing.Point(309, 157));
			this.Name = "frmMain";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "SULCOL 7.0";
			this.MainMenu1.ResumeLayout(false);
			this.MainMenu1.PerformLayout();
			this.tlbStandard.ResumeLayout(false);
			this.tlbStandard.PerformLayout();
			this.mnuGeometryPopup.ResumeLayout(false);
			this.mnuFluidPopup.ResumeLayout(false);
			this.StatusStrip1.ResumeLayout(false);
			this.StatusStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmMain()
		{
			base.Activated += frmMain_Activated;
			base.KeyUp += frmMain_KeyUp;
			base.Shown += frmMain_Shown;
			base.Load += frmMain_Load;
			base.FormClosed += frmMain_FormClosed;
			base.Disposed += frmMain_Disposed;
			base.FormClosing += frmMain_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			SetApplicationSpecificTexts();
			mRegistry = new CRegistry("HKCU", "Software\\Sulzer\\" + mdlGLOBAL.APPLICATION_TITLE + "\\" + mdlGLOBAL.APPLICATION_VERSION);
			mnuFileImportSultrayFile.Visible = false;
			mnuHelpAboutWhatsNew.Visible = false;
			Icon = Icon.FromHandle(Resources.Sulcol.GetHicon());
			mHelpfile = MyProject.Application.Info.DirectoryPath + "\\SulcolHelp.chm";
			HelpProvider.HelpNamespace = mHelpfile;
			mdlSulcolGlobals.Properties.Init(mRegistry, "Options");
			InitializeProperties();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DefaultUnitType").Value, "optDefaultUnitTypeSI", TextCompare: false) == 0)
			{
				mUnitTypeModel.unitType = mdlSulcolGlobals.UnitType.SI;
			}
			else
			{
				mUnitTypeModel.unitType = mdlSulcolGlobals.UnitType.US;
			}
			SetAutoCalcInformation();
			Cursor.Current = Cursors.Default;
			Visible = true;
			mInitializing = false;
		}

		private void cmbCurrentUnitType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mUnitTypeModel.unitType = (mdlSulcolGlobals.UnitType)checked(cmbCurrentUnitType.SelectedIndex + 1);
			}
		}

		public void mnuEditAddPacking_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormColConfigurator().AddNewPacking();
		}

		public void mnuEditAddTray_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormColConfigurator().AddNewTray();
		}

		public void mnuEditAppendSection_Click(object eventSender, EventArgs eventArgs)
		{
			CSection sectionClipboard = mdlSulcolGlobals.gProject.SectionController.SectionClipboard;
			if (sectionClipboard != null)
			{
				mdlSulcolGlobals.gProject.SectionController.AddSection(sectionClipboard);
				switch (sectionClipboard.SectionType)
				{
				case CSection.eSectionType.stPacking:
					FormAccess.FormColConfigurator().AddPacking(sectionClipboard);
					break;
				case CSection.eSectionType.stTRAY:
					FormAccess.FormColConfigurator().AddTray(sectionClipboard);
					break;
				}
				sectionClipboard.CopyToClipboard();
			}
		}

		public void mnuEditCopySection_Click(object eventSender, EventArgs eventArgs)
		{
			if (FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("Please select a section to copy!", MsgBoxStyle.Information, "No section selected.");
			}
			else
			{
				((IClassWithSection)FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl()).Section.CopyToClipboard();
			}
		}

		public void mnuEditDeleteNotUsedFluidData_Click(object eventSender, EventArgs eventArgs)
		{
			switch (Interaction.MsgBox("Do you realy want to delete all not used fluid data?", MsgBoxStyle.YesNo | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title))
			{
			case MsgBoxResult.Yes:
				Cursor.Current = Cursors.WaitCursor;
				mdlSulcolGlobals.gProject.SectionController.RemoveUnusedFluidData();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true);
				break;
			}
			Cursor.Current = Cursors.Default;
		}

		private void UnloadAllFormsWithGeomCombos()
		{
			CFormsFactory.Instance.Remove("frmTrayGeomDetails");
			CFormsFactory.Instance.Remove("frmPackingGeomDetails");
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = MDIChildForms().GetEnumerator();
				while (enumerator.MoveNext())
				{
					Form form = (Form)enumerator.Current;
					if (form is frmTrayResult)
					{
						form.Visible = false;
						form.Close();
						form = null;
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
		}

		public void mnuEditDeleteNotUsedGeomData_Click(object eventSender, EventArgs eventArgs)
		{
			switch (Interaction.MsgBox("Do you realy want to delete all not used geometry data?", MsgBoxStyle.YesNo | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title))
			{
			case MsgBoxResult.Yes:
				Cursor.Current = Cursors.WaitCursor;
				UnloadAllFormsWithGeomCombos();
				mdlSulcolGlobals.gProject.SectionController.RemoveUnusedGeometryData();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true);
				break;
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuEditDeleteSection_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormColConfigurator().DeleteSection();
		}

		public void mnuEditInsertPacking_Click(object eventSender, EventArgs eventArgs)
		{
			if (FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("Please select a section where the new packing has to be inserted before!", MsgBoxStyle.Information, "No section selected.");
			}
			else
			{
				FormAccess.FormColConfigurator().AddNewPacking(aInsert: true);
			}
		}

		public void mnuEditPasteSection_Click(object eventSender, EventArgs eventArgs)
		{
			CSection sectionClipboard = mdlSulcolGlobals.gProject.SectionController.SectionClipboard;
			if (sectionClipboard == null)
			{
				return;
			}
			if (FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("Please select a section where the copied section has to be inserted before!", MsgBoxStyle.Information, "No section selected.");
				return;
			}
			mdlSulcolGlobals.gProject.SectionController.InsertSectionBefore(sectionClipboard, ((IClassWithSection)FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl()).Section.SectionId);
			switch (sectionClipboard.SectionType)
			{
			case CSection.eSectionType.stPacking:
				FormAccess.FormColConfigurator().AddPacking(sectionClipboard, aInsert: true);
				break;
			case CSection.eSectionType.stTRAY:
				FormAccess.FormColConfigurator().AddTray(sectionClipboard, aInsert: true);
				break;
			}
			sectionClipboard.CopyToClipboard();
		}

		public void mnuEditPumparound_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormPumparound().Show();
			FormAccess.FormPumparound().BringToFront();
		}

		public void mnuEditTrayStreams_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormTrayStreamsOverview().Init();
			FormAccess.FormTrayStreamsOverview().Show();
			FormAccess.FormTrayStreamsOverview().BringToFront();
		}

		public void mnuFileExportExcelExport_Click(object eventSender, EventArgs eventArgs)
		{
			if (mdlSulcolGlobals.gProject.SectionController.Packings.Count < 1)
			{
				Interaction.MsgBox("There are no packings in this column. Please define some and try to export again.", MsgBoxStyle.Information, "Error");
			}
			else
			{
				if (!mdlSupport.IsComponentInstalled("Excel.Application"))
				{
					return;
				}
				if (!mdlSupport.ArePrinterInstalled())
				{
					MsgBoxResult msgBoxResult = mdlSulcolGlobals.AskForContinueWithoutPrinter();
					if (msgBoxResult == MsgBoxResult.No)
					{
						return;
					}
				}
				Cursor.Current = Cursors.WaitCursor;
				string saveFilename = GetSaveFilename("Export Excel File", "Excel-Files (*.xls)|*.xls", 1, "xls");
				if (Strings.Len(saveFilename) != 0)
				{
					CExporter cExporter = new CExporter();
					if (cExporter.ExportExcelFile(saveFilename))
					{
						Process process = new Process();
						process.StartInfo.FileName = "\"" + saveFilename + "\"";
						process.Start();
						process = null;
					}
					cExporter = null;
				}
				Cursor.Current = Cursors.Default;
			}
		}

		public void mnuFileExportRTFExport_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
				return;
			}
			DoExport();
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileExportTRK0035_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSupport.IsComponentInstalled("Excel.Application"))
			{
				return;
			}
			if (!mdlSupport.ArePrinterInstalled())
			{
				MsgBoxResult msgBoxResult = mdlSulcolGlobals.AskForContinueWithoutPrinter();
				if (msgBoxResult == MsgBoxResult.No)
				{
					return;
				}
			}
			Cursor.Current = Cursors.WaitCursor;
			string saveFilename = GetSaveFilename("Sultech TRK0035 Export", "Excel-Files (*.xls)|*.xls", 1, "xls");
			if (Strings.Len(saveFilename) != 0)
			{
				CExporter cExporter = new CExporter();
				if (cExporter.TRK0035Export(saveFilename))
				{
					Process process = new Process();
					process.StartInfo.FileName = "\"" + saveFilename + "\"";
					process.Start();
					process = null;
				}
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileExportXMLExport_Click(object eventSender, EventArgs eventArgs)
		{
			CXmlSerializer cXmlSerializer = new CXmlSerializer();
			string saveFilename = GetSaveFilename("Export Project", "All Files (*.*)|*.*| " + mdlGLOBAL.APPLICATION_TITLE + "-Dateien (*.sulcol)|*.sulcol|XML-Dateien (*.xml) |*.xml", 2, "sulcol");
			if (Strings.Len(saveFilename) != 0)
			{
				if (File.Exists(saveFilename))
				{
					switch (Interaction.MsgBox("The File " + saveFilename + " allready exists. \r\nDo you want to overwrite it?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title))
					{
					case MsgBoxResult.Yes:
						Application.DoEvents();
						Cursor.Current = Cursors.WaitCursor;
						break;
					case MsgBoxResult.No:
						mnuFileExportXMLExport_Click(mnuFileExportXMLExport, new EventArgs());
						break;
					case MsgBoxResult.Cancel:
						return;
					}
				}
				Cursor.Current = Cursors.WaitCursor;
				cXmlSerializer.Init(saveFilename, aNewFile: true);
				mdlSulcolGlobals.gExportType = mdlSulcolGlobals.ExportType.All;
				mdlSulcolGlobals.gProject.Serialize(cXmlSerializer);
				cXmlSerializer.Save();
			}
			cXmlSerializer = null;
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileImportAspen_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				frmImport frmImport2 = new frmImport(frmImport.eImportFormat.ifAspen);
				if (Interaction.MsgBox(" Would you like to keep existing geometry data?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Keep geometry data") == MsgBoxResult.Yes)
				{
					frmImport2.SetGeometryData(mdlSulcolGlobals.gProject.SectionController.sections);
				}
				ClearEnvironment();
				Cursor.Current = Cursors.Default;
				frmImport2.Show();
			}
			else
			{
				Cursor.Current = Cursors.Default;
			}
		}

		public void mnuFileImportExcelFile_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				string aTitle = "Import Excel-File";
				string aFilter = "All Files (*.*)|*.*| Excel-Files (*.xls)|*.xls";
				string text = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter, 2);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				ClearEnvironment();
				SuspendLayout();
				DoImportExcelFile(text);
				AddToMRU(text);
			}
			ResumeLayout();
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileImportPro2_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				frmImport frmImport2 = new frmImport(frmImport.eImportFormat.ifPro2);
				if (Interaction.MsgBox(" Would you like to keep existing geometry data?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Keep geometry data") == MsgBoxResult.Yes)
				{
					frmImport2.SetGeometryData(mdlSulcolGlobals.gProject.SectionController.sections);
				}
				ClearEnvironment(keepProjektinfo: true);
				Cursor.Current = Cursors.Default;
				frmImport2.Show();
			}
			else
			{
				Cursor.Current = Cursors.Default;
			}
		}

		public void mnuFileImportSultech_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				string aTitle = "Import Sultech 5.5-File";
				string aFilter = "All Files (*.*)|*.*| Sultray-Files (*.sul)|*.sul";
				string text = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter, 2);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				ClearEnvironment();
				DoImportSultechFile(text);
				FormAccess.FormColConfigurator().ctlColDataSummary.CalculateTotalPressureDrop();
				AddToMRU(text);
			}
			Cursor.Current = Cursors.Default;
		}

		private void ImportSultrayFile(bool aReverse)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				string aTitle = "Import Sultray-File";
				string aFilter = "All Files (*.*)|*.*| Sultray-Files (*.STF)|*.STF";
				string text = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter, 2);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				ClearEnvironment();
				DoImportSultrayFile(text, aReverse);
				FormAccess.FormColConfigurator().ctlColDataSummary.CalculateTotalPressureDrop();
				AddToMRU(Conversions.ToString(Operators.ConcatenateObject(text, Interaction.IIf(aReverse, "_r", ""))));
			}
			Cursor.Current = Cursors.Default;
		}

		private void DoImportSultrayFile(string aFileName, bool aReverse)
		{
			CImporter cImporter = new CImporter();
			FormAccess.FormColConfigurator().SuspendLayout();
			mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: false);
			cImporter.ImportSultrayFile(aFileName, aReverse);
			FormAccess.FormColConfigurator().ctlControlList.SetFirstAsCurrent();
			mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: true);
			FormAccess.FormColConfigurator().ResumeLayout();
			cImporter = null;
		}

		private void DoImportExcelFile(string aFileName)
		{
			CImporter cImporter = new CImporter();
			SuspendLayout();
			cImporter.ImportExcelFile(aFileName);
			FormAccess.FormColConfigurator().ctlControlList.SetFirstAsCurrent();
			ResumeLayout();
			cImporter = null;
		}

		private void DoImportSultechFile(string aFileName)
		{
			CImporter cImporter = new CImporter();
			SuspendLayout();
			cImporter.ImportSultechFile(aFileName, mdlSulcolGlobals.gProject.Column.SketchParams);
			FormAccess.FormColConfigurator().ctlControlList.SetFirstAsCurrent();
			ResumeLayout();
			cImporter = null;
		}

		public void mnuFileImportSultrayFileRev_Click(object eventSender, EventArgs eventArgs)
		{
			ImportSultrayFile(aReverse: true);
		}

		public void mnuFileImportSultrayFileStd_Click(object eventSender, EventArgs eventArgs)
		{
			ImportSultrayFile(aReverse: false);
		}

		public void mMRUMenu_Click(object eventSender, MruClickedEventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				DoOpenFromMRU(eventArgs.AssociatedFilename);
			}
			Cursor.Current = Cursors.Default;
		}

		public bool DoOpenFromMRU(string aFileName)
		{
			bool result = true;
			string extension = Path.GetExtension(aFileName);
			switch (Strings.LCase(Strings.Trim(extension)))
			{
			case ".sult":
			case ".sulcol":
				DoOpen(aFileName);
				break;
			case ".sultz":
				DoOpen(aFileName);
				break;
			case ".stf":
				ClearEnvironment();
				DoImportSultrayFile(aFileName, aReverse: false);
				break;
			case ".stf_r":
				ClearEnvironment();
				DoImportSultrayFile(Strings.Left(aFileName, checked(Strings.Len(aFileName) - 2)), aReverse: true);
				break;
			case ".sul":
				ClearEnvironment();
				DoImportSultechFile(aFileName);
				break;
			case ".xls":
				ClearEnvironment();
				DoImportExcelFile(aFileName);
				break;
			default:
				Interaction.MsgBox("The fileformat " + extension + " is unknown.");
				result = false;
				break;
			}
			CImporter cImporter = null;
			return result;
		}

		public void mnuFileOpenPro2File_Click(object eventSender, EventArgs eventArgs)
		{
			frmPro2 frmPro3 = new frmPro2();
			frmPro3.Show();
			frmPro3.BringToFront();
		}

		public void mnuFilePreferences_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormPreferences().Show();
			FormAccess.FormPreferences().BringToFront();
		}

		public void mnuFileSaveZipped_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (Strings.Len(mdlSulcolGlobals.gProject.FileName) != 0)
			{
				if (File.Exists(mdlSulcolGlobals.gProject.FileName + "Z"))
				{
					MsgBoxResult msgBoxResult = Interaction.MsgBox("The File " + mdlSulcolGlobals.gProject.FileName + " allready exists. \r\nDo you want to overwrite it?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title);
					if (msgBoxResult != MsgBoxResult.Yes)
					{
						return;
					}
					Application.DoEvents();
					Cursor.Current = Cursors.WaitCursor;
				}
				DoSave(mdlSulcolGlobals.gProject.FileName, aZipped: true);
			}
			else
			{
				mnuFileSaveZippedAs_Click(mnuFileSaveZippedAs, new EventArgs());
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileSaveZippedAs_Click(object eventSender, EventArgs eventArgs)
		{
			DoSaveAs(aZipped: true);
		}

		public void mnuFileSketch_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				short num = checked((short)Interaction.MsgBox("Please switch autocalculate on to show the sketch.\r\nShould this be done for you?", MsgBoxStyle.YesNo, "View sketch not possible."));
				if (num != 6)
				{
					return;
				}
				mnuProjectCalculate_Click(mnuProjectCalculate, new EventArgs());
			}
			if (mdlSketch.IsDrawPossible())
			{
				FormAccess.FormSketch().Show();
				FormAccess.FormSketch().BringToFront();
			}
		}

		public void mnuFileSultechOutput_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			string saveFilename = GetSaveFilename("Sultech Output File", "Sultech Output files (*.out)|*.out", 1, "out");
			if (Strings.Len(saveFilename) != 0)
			{
				CExporter cExporter = new CExporter();
				if (cExporter.SultechOutput(CExporter.eOutputType.otIntern, saveFilename))
				{
					try
					{
						Process process = new Process();
						process.StartInfo.FileName = "\"" + saveFilename + "\"";
						process.Start();
						process.WaitForExit();
						process.Dispose();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuHelpAboutWhatsNew_Click(object eventSender, EventArgs eventArgs)
		{
			string text = MyProject.Application.Info.DirectoryPath + "\\WhatsNew.html";
			if (!File.Exists(text))
			{
				MessageBox.Show("What's new can not be shown, since the file is missing.", "What's new is missing", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				Internet(text);
			}
		}

		public void mnuHelpContactSulzerChemtech_Click(object eventSender, EventArgs eventArgs)
		{
			Internet("http://www.sulzerchemtech.com/desktopdefault.aspx/tabid-3166/");
		}

		public void mnuHelpSulcolDownload_Click(object eventSender, EventArgs eventArgs)
		{
			Internet("http://www.sulzerchemtech.com/desktopdefault.aspx/tabid-147/");
		}

		public void mnuHelpSulzerChemtechHomepage_Click(object eventSender, EventArgs eventArgs)
		{
			Internet("http://www.sulzerchemtech.com");
		}

		public void mnuFilePrint_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
			}
			else if (mdlSupport.IsComponentInstalled("Word.Application"))
			{
				Cursor.Current = Cursors.WaitCursor;
				PrintDialog printDialog = new PrintDialog();
				PrintDialog printDialog2 = printDialog;
				printDialog2.AllowSelection = false;
				printDialog2.AllowPrintToFile = false;
				if (printDialog2.ShowDialog() == DialogResult.OK)
				{
					DoPrint(printDialog.PrinterSettings.PrinterName);
				}
				printDialog2 = null;
				Cursor.Current = Cursors.Default;
			}
		}

		private void DoPrint(string aPrinterToUse = "")
		{
			Cursor.Current = Cursors.WaitCursor;
			SuspendLayout();
			FormAccess.FormExportRTF().Visible = false;
			CColDataSheet cColDataSheet = new CColDataSheet();
			switch (Conversions.ToShort(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value))
			{
			case 0:
				cColDataSheet.load(mdlSulcolGlobals.gProject.SectionController.sections, aIntern: false, aEngineering: false, mdlSulcolGlobals.Properties.get_Prop("PrintSummary").IsChecked());
				break;
			case 3:
				cColDataSheet.load(mdlSulcolGlobals.gProject.SectionController.sections, aIntern: true, mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithEngineering").IsChecked(), mdlSulcolGlobals.Properties.get_Prop("PrintSummary").IsChecked());
				break;
			}
			ResumeLayout();
			FormAccess.FormExportRTF().PrintCollection(cColDataSheet.GetCollection(), aPrinterToUse);
			CFormsFactory.Instance.Remove("frmExportRTF");
			Cursor.Current = Cursors.Default;
		}

		private void DoExport()
		{
			Cursor.Current = Cursors.WaitCursor;
			SuspendLayout();
			FormAccess.FormExportRTF().Visible = false;
			CColDataSheet cColDataSheet = new CColDataSheet();
			switch (Conversions.ToShort(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value))
			{
			case 0:
				cColDataSheet.load(mdlSulcolGlobals.gProject.SectionController.sections, aIntern: false, aEngineering: false, mdlSulcolGlobals.Properties.get_Prop("PrintSummary").IsChecked());
				break;
			case 3:
				cColDataSheet.load(mdlSulcolGlobals.gProject.SectionController.sections, aIntern: true, mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithEngineering").IsChecked(), mdlSulcolGlobals.Properties.get_Prop("PrintSummary").IsChecked());
				break;
			}
			ResumeLayout();
			FormAccess.FormExportRTF().SaveCollection(cColDataSheet.GetCollection());
			Application.DoEvents();
			CFormsFactory.Instance.Remove("frmExportRTF");
			Cursor.Current = Cursors.Default;
		}

		public void mnuFilePrintPreview_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
				return;
			}
			FormAccess.FormExportRTF().ShowLast();
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileSave_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (Strings.Len(mdlSulcolGlobals.gProject.FileName) != 0)
			{
				DoSave(mdlSulcolGlobals.gProject.FileName);
			}
			else
			{
				mnuFileSaveAs_Click(mnuFileSaveAs, new EventArgs());
			}
			Cursor.Current = Cursors.Default;
		}

		private void Internet(string anURL)
		{
			if (Strings.Len(anURL) == 0)
			{
				anURL = "http://www.sulzerchemtech.com";
			}
			int hWnd = Handle.ToInt32();
			string lpOperation = "open";
			string lpParameters = string.Empty;
			string lpDirectory = string.Empty;
			mdlGLOBAL.ShellExecute(hWnd, ref lpOperation, ref anURL, ref lpParameters, ref lpDirectory, 1);
		}

		private void SetApplicationSpecificTexts()
		{
			mdlSulcolGlobals.VERSION_STRING = mdlGLOBAL.APPLICATION_TITLE + " " + mdlGLOBAL.APPLICATION_VERSION;
			Text = mdlGLOBAL.APPLICATION_TITLE + " " + mdlGLOBAL.APPLICATION_VERSION_LONG;
			mnuHelpAboutSulcol.Text = "About " + mdlGLOBAL.APPLICATION_TITLE;
		}

		private void frmMain_Activated(object sender, EventArgs e)
		{
			SetStatusLabels();
		}

		private void frmMain_KeyUp(object sender, KeyEventArgs e)
		{
			SetStatusLabels();
		}

		private void InitializeProperties()
		{
			tlbStandard.ImageList = imgListToolbar;
			mdlSulcolGlobals.Properties.Add("New", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileNew).ConnectButton(AddToolbarButton("New", Resources._New));
			mdlSulcolGlobals.Properties.Add("Open", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileOpen).ConnectButton(AddToolbarButton("Open", Resources.Open));
			mdlSulcolGlobals.Properties.Add("Save", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileSave).ConnectButton(AddToolbarButton("Save", Resources.Save));
			mdlSulcolGlobals.Properties.Add("Print", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFilePrint).ConnectButton(AddToolbarButton("Print", Resources.Print));
			mdlSulcolGlobals.Properties.Add("PrintPreview", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFilePrintPreview).ConnectButton(AddToolbarButton("PrintPreview", Resources.PrintPreview, "Print Preview"))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("Copy", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditCopy).ConnectButton(AddToolbarButton("Copy", Resources.Copy));
			mdlSulcolGlobals.Properties.Add("Paste", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditPaste).ConnectButton(AddToolbarButton("Paste", Resources.Paste))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("SulzerChemtechHomepage", CProperty.eVisibility.vCustomer).ConnectMenuItem(mnuHelpSulzerChemtechHomepage).ConnectButton(AddToolbarButton("SulzerChemtechHomepage", Resources.Globus, "Sulzer Chemtech Homepage"))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("OpenPro2File", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuFileOpenPro2File).ConnectButton(AddToolbarButton("Open Pro/II File", Resources.Pro2))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("Calculate", CProperty.eVisibility.vAll, "1");
			mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: true);
			mdlSulcolGlobals.Properties.Add("Sketch", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuFileSketch).ConnectButton(AddToolbarButton("Sketch", Resources.Sketch))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("Pumparound", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuEditPumparound).ConnectButton(AddToolbarButton("Pumparound", Resources.Pumparound));
			mdlSulcolGlobals.Properties.Add("TrayStreams", CProperty.eVisibility.vVersion61).ConnectMenuItem(mnuEditTrayStreams).ConnectButton(AddToolbarButton("Tray Streams", Resources.nozzleOverview))
				.ConnectSeparator(AddToolbarSeparator());
			mdlSulcolGlobals.Properties.Add("Close", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileClose);
			mdlSulcolGlobals.Properties.Add("SaveAs", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileSaveAs);
			mdlSulcolGlobals.Properties.Add("Export", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileExport);
			mdlSulcolGlobals.Properties.Add("SultechOutput", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuFileSultechOutput);
			mdlSulcolGlobals.Properties.Add("Exit", CProperty.eVisibility.vAll).ConnectMenuItem(mnuFileExit);
			mdlSulcolGlobals.Properties.Add("AddTray", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditAddTray);
			mdlSulcolGlobals.Properties.Add("InsertTray", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditInsertTray);
			mdlSulcolGlobals.Properties.Add("AddPacking", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditAddPacking);
			mdlSulcolGlobals.Properties.Add("InsertPacking", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditInsertPacking);
			mdlSulcolGlobals.Properties.Add("DeleteSection", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditDeleteSection);
			mdlSulcolGlobals.Properties.Add("CopySection", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditCopySection);
			mdlSulcolGlobals.Properties.Add("PasteSection", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditPasteSection);
			mdlSulcolGlobals.Properties.Add("AppendSection", CProperty.eVisibility.vAll).ConnectMenuItem(mnuEditAppendSection);
			mdlSulcolGlobals.Properties.Add("CartridgeTrayParameterTable", CProperty.eVisibility.vAll).ConnectMenuItem(mnuProjectTrayCartridgeTrayParameterTable);
			mdlSulcolGlobals.Properties.Add("ProjectInformation", CProperty.eVisibility.vAll).ConnectMenuItem(mnuProjectProjectInformation);
			mdlSulcolGlobals.Properties.Add("DefaultFlowMultiplierGasMax", CProperty.eVisibility.vAll, "1");
			mdlSulcolGlobals.Properties.Add("DefaultFlowMultiplierGasMin", CProperty.eVisibility.vAll, Strings.Format(0.8, "0.0"));
			mdlSulcolGlobals.Properties.Add("DefaultFlowMultiplierLiquidMax", CProperty.eVisibility.vAll, "1");
			mdlSulcolGlobals.Properties.Add("DefaultFlowMultiplierLiquidMin", CProperty.eVisibility.vAll, Strings.Format(0.8, "0.0"));
			mdlSulcolGlobals.Properties.Add("PrintPreviewShowType", CProperty.eVisibility.vAll, Conversions.ToString(0));
			mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value = Conversions.ToString(0);
			mdlSulcolGlobals.Properties.Add("PrintSectionsWithInternals", CProperty.eVisibility.vProfessional, "1");
			mdlSulcolGlobals.Properties.Add("PrintSectionsWithEngineering", CProperty.eVisibility.vProfessional, "1");
			mdlSulcolGlobals.Properties.Add("PrintSummary", CProperty.eVisibility.vProfessional, "1");
			mdlSulcolGlobals.Properties.Add("PrintPackingsGroupedInThrees", CProperty.eVisibility.vAll, "1");
			mdlSulcolGlobals.Properties.Add("Pro2ViewMode", CProperty.eVisibility.vProfessional, "0");
			mdlSulcolGlobals.Properties.Add("NumberOfMRUFiles", CProperty.eVisibility.vAll, "6");
			if (mdlSulcolGlobals.Properties.get_Prop("NumberOfMRUFiles").IsChecked())
			{
				mMRUMenu = new CMRUMenu();
				mMRUMenu.Init(mnuFileRecentDocuments, mRegistry);
				mMRUMenu.Max = Conversions.ToInteger(mdlSulcolGlobals.Properties.get_Prop("NumberOfMRUFiles").Value);
			}
			mdlSulcolGlobals.Properties.Add("DefaultUnitType", CProperty.eVisibility.vAll, "optDefaultUnitTypeSI");
			mdlSulcolGlobals.Properties.Add("Printorder", CProperty.eVisibility.vProfessional, "optPrintorderAscending");
			mdlSulcolGlobals.Properties.Add("NTSMHETP", CProperty.eVisibility.vAll, "optHETP");
			mdlSulcolGlobals.Properties.Add("DefaultMaterialDescription", CProperty.eVisibility.vAll, "optMaterialDescriptionAISI");
			mdlSulcolGlobals.Properties.Add("DryDropUnit", CProperty.eVisibility.vAll, "optDryTrayDpUnitMmIn");
			mdlSulcolGlobals.Properties.Add("Company", CProperty.eVisibility.vAll);
			mdlSulcolGlobals.Properties.Add("Department", CProperty.eVisibility.vAll);
			mdlSulcolGlobals.Properties.Add("Location", CProperty.eVisibility.vAll);
			mdlSulcolGlobals.Properties.Add("Name", CProperty.eVisibility.vAll);
			mdlSulcolGlobals.Properties.Add("ImportSultechFile", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuFileImportSultech);
			mdlSulcolGlobals.Properties.Add("ExportTRK0035", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuFileExportTRK0035);
			mdlSulcolGlobals.Properties.Add("HelpWatsNew", CProperty.eVisibility.vProfessional).ConnectMenuItem(mnuHelpAboutWhatsNew);
			mdlSulcolGlobals.Properties.Add("HideRowHeader", CProperty.eVisibility.vAll, "0");
		}

		private ToolStripButton AddToolbarButton(string aKey, Image aImage, string oTooltip = "")
		{
			ToolStripButton toolStripButton = new ToolStripButton(aKey, aImage);
			toolStripButton.ToolTipText = Conversions.ToString(Interaction.IIf(Strings.Len(oTooltip) == 0, aKey, oTooltip));
			toolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			toolStripButton.ImageTransparentColor = Color.Magenta;
			tlbStandard.Items.Insert(GetIndexOfUnitTypeLabel(), toolStripButton);
			return toolStripButton;
		}

		private ToolStripSeparator AddToolbarSeparator()
		{
			ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
			tlbStandard.Items.Insert(GetIndexOfUnitTypeLabel(), toolStripSeparator);
			return toolStripSeparator;
		}

		private int GetIndexOfUnitTypeLabel()
		{
			checked
			{
				int num = tlbStandard.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (tlbStandard.Items[i] == lblUnitType)
					{
						return i;
					}
				}
				int result = default(int);
				return result;
			}
		}

		private void frmMain_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = true;
			if (eventArgs.CloseReason == CloseReason.UserClosing)
			{
				DoExit();
			}
			eventArgs.Cancel = cancel;
		}

		public void mnuEditInsertTray_Click(object eventSender, EventArgs eventArgs)
		{
			if (FormAccess.FormColConfigurator().ctlControlList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("Please select a section where the new tray has to be inserted before!", MsgBoxStyle.Information, "No section selected.");
			}
			else
			{
				FormAccess.FormColConfigurator().AddNewTray(aInsert: true);
			}
		}

		public void mnuFileNew_Click(object eventSender, EventArgs eventArgs)
		{
			DoNew();
		}

		private void DoNew(bool dontAskForSave = false)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (dontAskForSave || SaveIfModifiedAndUserWantsToSave())
			{
				ClearEnvironment();
				FormAccess.FormColConfigurator().Show();
				FormAccess.FormColConfigurator().ClearSections();
				FormAccess.FormColConfigurator().AddNewPacking();
				FormAccess.FormColConfigurator().AddNewTray();
				FormAccess.FormColConfigurator().ctlControlList.SetFirstAsCurrent();
				mdlSulcolGlobals.gProject.Modified = false;
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuHelpAboutSulcol_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (mFrmAbout == null)
			{
				mFrmAbout = new frmAbout();
				mFrmAbout.MdiParent = this;
				mFrmAbout.Show();
			}
			mFrmAbout.BringToFront();
			Cursor.Current = Cursors.Default;
		}

		public void mnuHelpContents_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.ShowHelp("");
		}

		public void mnuEditCopy_Click(object eventSender, EventArgs eventArgs)
		{
			string left = string.Empty;
			Cursor.Current = Cursors.WaitCursor;
			if (ActiveMdiChild.ActiveControl is ctlControlList)
			{
				left = FormAccess.FormColConfigurator().ctlControlList.GetSelectedText();
			}
			else if (ActiveMdiChild.ActiveControl is TextBox)
			{
				left = ((TextBox)ActiveMdiChild.ActiveControl).SelectedText;
			}
			if (Operators.CompareString(left, string.Empty, TextCompare: false) != 0)
			{
				MyProject.Computer.Clipboard.SetText(left);
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuEditPaste_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (ActiveMdiChild.ActiveControl is ctlControlList)
			{
				FormAccess.FormColConfigurator().ctlControlList.SetSelectedText(MyProject.Computer.Clipboard.GetText());
			}
			else if (ActiveMdiChild.ActiveControl is TextBox && ActiveMdiChild.ActiveControl.Enabled)
			{
				ActiveMdiChild.ActiveControl.Text = MyProject.Computer.Clipboard.GetText();
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileOpen_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				string aTitle = "Open Project";
				string aFilter = "All Files (*.*)|*.*|" + mdlGLOBAL.APPLICATION_TITLE + "-Files (*.sulcol)|*.sulcol|Sultech/Sulcol-Files (*.sulcol; *.sulcol)|*.sulcol; *.sulcol|Sulcol-Files (*.sulcol)|*.sulcol";
				string text = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter, 3);
				if (!string.IsNullOrEmpty(text))
				{
					DoOpen(text);
					Cursor.Current = Cursors.Default;
				}
			}
			else
			{
				if ((Information.Err().Number != 32755) & (Information.Err().Number != 0))
				{
					modErrorHandling.ShowErrorMessage(Information.Err().Number, "FileOpen_Click", Information.Err().Description);
				}
				Cursor.Current = Cursors.Default;
			}
		}

		private void DoOpen(string aXmlPath)
		{
			CXmlSerializer cXmlSerializer = new CXmlSerializer();
			string empty = string.Empty;
			cmbCurrentUnitType.Focus();
			checked
			{
				if (aXmlPath[0] == '"' || aXmlPath[0] == '\'')
				{
					aXmlPath = aXmlPath.Substring(1, aXmlPath.Length - 1);
				}
				if (aXmlPath[aXmlPath.Length - 1] == '"' || aXmlPath[aXmlPath.Length - 1] == '\'')
				{
					aXmlPath = aXmlPath.Substring(0, aXmlPath.Length - 1);
				}
				if (Strings.Len(aXmlPath) != 0)
				{
					if (File.Exists(aXmlPath))
					{
						Cursor.Current = Cursors.WaitCursor;
						ClearEnvironment();
						FormAccess.FormColConfigurator().ClearSections();
						if (!cXmlSerializer.Init(aXmlPath))
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("The file has not the correct format!");
							stringBuilder.Append("Either it is not a .");
							stringBuilder.Append("sulcol");
							stringBuilder.AppendLine(" file,");
							stringBuilder.AppendLine("or the structure of the file got corrupted.");
							stringBuilder.Append("Please choose a correct file to open.");
							Interaction.MsgBox(stringBuilder.ToString());
							Cursor.Current = Cursors.Default;
							return;
						}
						SuspendLayout();
						mdlSulcolGlobals.gProject.Deserialize(cXmlSerializer);
						mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: false);
						IEnumerator enumerator = default(IEnumerator);
						try
						{
							enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
							while (enumerator.MoveNext())
							{
								CSection cSection = (CSection)enumerator.Current;
								switch (cSection.SectionType)
								{
								case CSection.eSectionType.stPacking:
									FormAccess.FormColConfigurator().AddPacking(cSection, aInsert: false, aRefresh: false);
									break;
								case CSection.eSectionType.stTRAY:
									FormAccess.FormColConfigurator().AddTray(cSection, aInsert: false, aRefresh: false);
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
						FormAccess.FormColConfigurator().RefreshAll(refreshControls: true);
						FormAccess.FormColConfigurator().ctlControlList.SetFirstAsCurrent();
						mdlSulcolGlobals.gProject.Column.GetMaxDiameter(aResetScalesIfNeeded: false);
						mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: true);
						mdlSulcolGlobals.gProject.FileName = aXmlPath;
						FormAccess.FormColConfigurator().SetFormTitle();
						FormAccess.FormColConfigurator().ctlColDataSummary.CalculateTotalPressureDrop();
						mdlInternalsCalc.CalculateAllInternals();
						AddToMRU(aXmlPath);
						mdlSulcolGlobals.gProject.Modified = false;
					}
					else
					{
						Interaction.MsgBox("File " + aXmlPath + " not found.", MsgBoxStyle.Exclamation, string.Empty);
					}
				}
				if (mdlSulcolGlobals.gProject.Zipped)
				{
					if (File.Exists(aXmlPath))
					{
						File.Delete(aXmlPath);
					}
					cXmlSerializer.XmlPath = empty;
					mdlSulcolGlobals.gProject.FileName = empty;
					FormAccess.FormColConfigurator().SetFormTitle();
				}
				ResumeLayout();
				Cursor.Current = Cursors.Default;
				cXmlSerializer = null;
			}
		}

		private string UnPackZippedSultechFile(string aFileName, ref string aXmlOriginalPath)
		{
			string text = Path.GetTempFileName() + ".sult";
			aXmlOriginalPath = aFileName;
			ZipInputStream zipInputStream = new ZipInputStream(new FileStream(aFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
			ZipEntry nextEntry = zipInputStream.GetNextEntry();
			if (nextEntry != null && nextEntry.IsFile)
			{
				if (File.Exists(text))
				{
					if (MessageBox.Show("There is an existing File with the same name. Delete?", "File exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						File.Delete(text);
					}
					else
					{
						text = string.Empty;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
					StreamWriter streamWriter = new StreamWriter(fileStream);
					for (int num = zipInputStream.ReadByte(); num != -1; num = zipInputStream.ReadByte())
					{
						streamWriter.Write(Strings.ChrW(num));
					}
					streamWriter.Flush();
					streamWriter.Close();
					zipInputStream.Close();
					fileStream.Close();
				}
				return text;
			}
			throw new IOException("The file has no valid data!");
		}

		private void AddToMRU(string aFileName)
		{
			if (mMRUMenu != null)
			{
				mMRUMenu.Add(Conversions.ToString(Operators.ConcatenateObject(aFileName, Interaction.IIf(mdlSulcolGlobals.gProject.Zipped, "Z", ""))));
			}
		}

		public void mnuFileClose_Click(object eventSender, EventArgs eventArgs)
		{
			Cursor.Current = Cursors.WaitCursor;
			if (SaveIfModifiedAndUserWantsToSave())
			{
				ClearEnvironment();
				FormAccess.FormColConfigurator().RefreshAll(refreshControls: true);
				mdlSulcolGlobals.gProject.Modified = false;
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileSaveAs_Click(object eventSender, EventArgs eventArgs)
		{
			DoSaveAs();
		}

		private void DoSaveAs(bool aZipped = false)
		{
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				string text = ((!aZipped) ? GetSaveFilename("SaveProject", "All Files (*.*)|*.*| " + mdlGLOBAL.APPLICATION_TITLE + "-Files (*.sulcol)|*.sulcol", 2, "sulcol") : GetSaveFilename("SaveProject", "All Files (*.*)|*.*| " + mdlGLOBAL.APPLICATION_TITLE + "-Files (*.sulcolZ)|*.sulcolZ", 2, "sulcolZ"));
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				if (File.Exists(text))
				{
					switch (Interaction.MsgBox("The File " + text + " allready exists. \r\nDo you want to overwrite it?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title))
					{
					case MsgBoxResult.Yes:
						DoSave(text);
						break;
					case MsgBoxResult.No:
						DoSaveAs();
						break;
					case MsgBoxResult.Cancel:
						break;
					case MsgBoxResult.Abort:
					case MsgBoxResult.Retry:
					case MsgBoxResult.Ignore:
						break;
					}
				}
				else
				{
					DoSave(text, aZipped);
				}
			}
			finally
			{
				Cursor.Current = Cursors.Default;
			}
		}

		private bool SaveIfModifiedAndUserWantsToSave()
		{
			bool result = false;
			switch (mdlSulcolGlobals.gProject.Modified ? Interaction.MsgBox(" Would you like to save this File?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Question, "Save File") : MsgBoxResult.No)
			{
			case MsgBoxResult.Yes:
				try
				{
					DoSave(mdlSulcolGlobals.gProject.FileName);
					return true;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					result = false;
					ProjectData.ClearProjectError();
					return result;
				}
			case MsgBoxResult.No:
				result = true;
				break;
			}
			return result;
		}

		private string GetSaveFilename(string aTitle, string aFilterlist, int aFilterindex, string aDefaultextension)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			SaveFileDialog saveFileDialog2 = saveFileDialog;
			string fileName = mdlSulcolGlobals.gProject.FileName;
			if (Strings.Len(fileName) > 0)
			{
				saveFileDialog2.InitialDirectory = Path.GetDirectoryName(fileName);
				saveFileDialog2.FileName = Strings.Left(fileName, checked(Strings.InStr(1, fileName, Path.GetExtension(fileName)) - 1));
			}
			saveFileDialog2.Title = aTitle;
			saveFileDialog2.Filter = aFilterlist;
			saveFileDialog2.FilterIndex = aFilterindex;
			saveFileDialog2.DefaultExt = aDefaultextension;
			saveFileDialog2.AddExtension = true;
			saveFileDialog2.CheckPathExists = true;
			if (saveFileDialog2.ShowDialog() == DialogResult.OK)
			{
				return saveFileDialog2.FileName;
			}
			return string.Empty;
		}

		private void DoSave(string aXmlPath, bool aZipped = false)
		{
			CXmlSerializer cXmlSerializer = new CXmlSerializer();
			string text = Path.GetTempFileName() + ".sult";
			if (Strings.Len(aXmlPath) != 0)
			{
				Application.DoEvents();
				Cursor.Current = Cursors.WaitCursor;
				mdlSulcolGlobals.gProject.Info.DateModified = Conversions.ToString(DateAndTime.Now);
				cXmlSerializer.Init(Conversions.ToString(Interaction.IIf(aZipped, text, aXmlPath)), aNewFile: true);
				mdlSulcolGlobals.gExportType = mdlSulcolGlobals.ExportType.WithoutResults;
				mdlSulcolGlobals.gProject.Serialize(cXmlSerializer);
				cXmlSerializer.Save();
				if (aZipped | mdlSulcolGlobals.gProject.Zipped)
				{
					File.Delete(aXmlPath);
					FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					FileStream baseOutputStream = new FileStream(aXmlPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
					ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
					byte[] array = new byte[checked((int)(fileStream.Length - 1) + 1)];
					fileStream.Read(array, 0, array.Length);
					ZipEntry zipEntry = new ZipEntry(Path.GetFileName(aXmlPath));
					zipEntry.DateTime = DateTime.Now;
					zipEntry.Size = fileStream.Length;
					fileStream.Close();
					zipOutputStream.PutNextEntry(zipEntry);
					zipOutputStream.Write(array, 0, array.Length);
					zipOutputStream.Finish();
					zipOutputStream.Close();
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					mdlSulcolGlobals.gProject.Zipped = true;
				}
				AddToMRU(aXmlPath);
				mdlSulcolGlobals.gProject.FileName = aXmlPath;
				FormAccess.FormColConfigurator().SetFormTitle();
				mdlSulcolGlobals.gProject.Modified = false;
			}
			else
			{
				DoSaveAs(aZipped);
			}
			cXmlSerializer = null;
			Cursor.Current = Cursors.Default;
		}

		public void mnuFileExit_Click(object eventSender, EventArgs eventArgs)
		{
			DoExit();
		}

		public void DoExit()
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			Cursor.Current = Cursors.WaitCursor;
			switch (Interaction.MsgBox(" Would you like to quit " + mdlGLOBAL.APPLICATION_TITLE + "?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Quit"))
			{
			case MsgBoxResult.Yes:
				if (SaveIfModifiedAndUserWantsToSave())
				{
					if (mMRUMenu != null)
					{
						mMRUMenu.StoreMRUs();
					}
					FormAccess.CloseAllSubForms();
					Dispose();
					ProjectData.EndApp();
				}
				break;
			}
			Cursor.Current = Cursors.Default;
		}

		public void mnuProjectCalculate_Click(object eventSender, EventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.get_Prop("Calculate").Toggle();
			SetAutoCalcInformation();
		}

		private void SetAutoCalcInformation()
		{
		}

		private void SetStatusLabels()
		{
			StatusLabelNumLock.Text = Conversions.ToString(Interaction.IIf(MyProject.Computer.Keyboard.NumLock, "Num On", "Num Off"));
			StatusLabelCapsLock.Text = Conversions.ToString(Interaction.IIf(MyProject.Computer.Keyboard.CapsLock, "Caps On", "Caps Off"));
		}

		public void mnuProjectInformation_Click(object eventSender, EventArgs eventArgs)
		{
			mnuProjectProjectInformation_Click(mnuProjectProjectInformation, new EventArgs());
		}

		public void mnuProjectPackingPumparound_Click(object eventSender, EventArgs eventArgs)
		{
			Interaction.MsgBox("Please implement Pumparound.");
		}

		public void mnuProjectPackingSketch_Click(object eventSender, EventArgs eventArgs)
		{
			Interaction.MsgBox("Please implement Sketch.");
		}

		public void mnuProjectProjectInformation_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormProjectInfo().ShowDialogExpanded(mdlSulcolGlobals.gProject.Info);
		}

		private void DoHowToUseSulcol()
		{
			mdlSulcolGlobals.ShowHelp("");
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			cmbCurrentUnitType.SelectedIndex = (int)checked(mUnitTypeModel.unitType - 1);
		}

		private void tlbStandard_ButtonClick(object eventSender, ToolStripItemClickedEventArgs eventArgs)
		{
			switch (eventArgs.ClickedItem.Text)
			{
			case "New":
				mnuFileNew_Click(mnuFileNew, new EventArgs());
				break;
			case "Open":
				mnuFileOpen_Click(mnuFileOpen, new EventArgs());
				break;
			case "Save":
				mnuFileSave_Click(mnuFileSave, new EventArgs());
				break;
			case "SaveAs":
				mnuFileSaveAs_Click(mnuFileSaveAs, new EventArgs());
				break;
			case "Print":
				if (!mdlSupport.ArePrinterInstalled())
				{
					mdlSulcolGlobals.ShowNoPrinterError();
				}
				else if (mdlSupport.IsComponentInstalled("Word.Application"))
				{
					DoPrint();
				}
				break;
			case "PrintPreview":
				mnuFilePrintPreview_Click(mnuFilePrintPreview, new EventArgs());
				break;
			case "Copy":
				mnuEditCopy_Click(mnuEditCopy, new EventArgs());
				break;
			case "Paste":
				mnuEditPaste_Click(mnuEditPaste, new EventArgs());
				break;
			case "SulzerChemtechHomepage":
				mnuHelpSulzerChemtechHomepage_Click(mnuHelpSulzerChemtechHomepage, new EventArgs());
				break;
			case "HowToUseSulcol":
				DoHowToUseSulcol();
				break;
			case "Autocalculate On/Off":
				mnuProjectCalculate_Click(mnuProjectCalculate, new EventArgs());
				break;
			case "Sketch":
				mnuFileSketch_Click(mnuFileSketch, new EventArgs());
				break;
			case "Pumparound":
				mnuEditPumparound_Click(mnuEditPumparound, new EventArgs());
				break;
			case "Tray Streams":
				mnuEditTrayStreams_Click(mnuEditTrayStreams, new EventArgs());
				break;
			case "Open Pro/II File":
				mnuFileOpenPro2File_Click(mnuFileOpenPro2File, new EventArgs());
				break;
			}
		}

		private void ClearEnvironment(bool keepProjektinfo = false)
		{
			try
			{
				Application.DoEvents();
				FormAccess.CloseAllSubForms(aKeepSectionControlList: true);
				FormAccess.FormColConfigurator().Show();
				FormAccess.FormColConfigurator().ClearSections();
				mdlSulcolGlobals.gProject.FileName = string.Empty;
				FormAccess.FormColConfigurator().SetFormTitle();
				if (!keepProjektinfo)
				{
					CProjektInfo info = mdlSulcolGlobals.gProject.Info;
					info.TopPressure.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
					info.ProjectNumber = string.Empty;
					info.Item = string.Empty;
					info.Notes = string.Empty;
					info.Notes2 = string.Empty;
					info.Reference = string.Empty;
					info.ServiceName = string.Empty;
					info.EngineerName = mdlSulcolGlobals.Properties.get_Prop("Name").Value;
					info.Customer = mdlSulcolGlobals.Properties.get_Prop("Company").Value;
					info.NoNTS_HETP.RawValue = false;
					info.UnitSelector.set_RawValue(aForceThrough: false, (short)0);
					info = null;
				}
				mdlSulcolGlobals.gProject.Zipped = false;
				mdlSulcolGlobals.gProject.MaterialProvider.Mode = CMaterialProvider.GetMaterialMode(mdlSulcolGlobals.Properties.get_Prop("DefaultMaterialDescription").Value);
				mdlSulcolGlobals.gProject.Column.TraySpacingController.Clear();
				CProject.KeyProvider.Reset();
				mdlSulcolGlobals.gProject.Column.Reset();
				CFormsFactory.Instance.Remove("frmPumparound");
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		public Collection MDIChildForms()
		{
			Collection collection = new Collection();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = Application.OpenForms.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Form form = (Form)enumerator.Current;
					if (form == form && form.MdiParent != null)
					{
						collection.Add(form, form.Name);
					}
				}
				return collection;
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		public void test()
		{
			string aXmlPath = Path.GetTempFileName() + ".sult";
			mnuFileNew_Click(mnuFileNew, new EventArgs());
			mnuEditAddPacking_Click(mnuEditAddPacking, new EventArgs());
			mnuEditInsertPacking_Click(mnuEditInsertPacking, new EventArgs());
			mnuEditAddTray_Click(mnuEditAddTray, new EventArgs());
			mnuEditInsertTray_Click(mnuEditInsertTray, new EventArgs());
			mnuEditDeleteSection_Click(mnuEditDeleteSection, new EventArgs());
			DoSave(aXmlPath);
			mnuFileClose_Click(mnuFileClose, new EventArgs());
			DoOpen(aXmlPath);
			cmbCurrentUnitType_SelectedIndexChanged(cmbCurrentUnitType, new EventArgs());
			mnuFilePreferences_Click(mnuFilePreferences, new EventArgs());
			mnuFileClose_Click(mnuFileClose, new EventArgs());
			mnuEditAddPacking_Click(mnuEditAddPacking, new EventArgs());
			mnuEditAddPacking_Click(mnuEditAddPacking, new EventArgs());
			mnuFileSketch_Click(mnuFileSketch, new EventArgs());
			mnuFileSketch_Click(mnuFileSketch, new EventArgs());
			mnuFileSketch_Click(mnuFileSketch, new EventArgs());
			mnuEditPumparound_Click(mnuEditPumparound, new EventArgs());
			mnuHelpAboutWhatsNew_Click(mnuHelpAboutWhatsNew, new EventArgs());
			mnuHelpContactSulzerChemtech_Click(mnuHelpContactSulzerChemtech, new EventArgs());
			mnuHelpSulcolDownload_Click(mnuHelpSulcolDownload, new EventArgs());
			mnuHelpSulzerChemtechHomepage_Click(mnuHelpSulzerChemtechHomepage, new EventArgs());
			mnuFileExportRTFExport_Click(mnuFileExportRTFExport, new EventArgs());
			mnuFileExportTRK0035_Click(mnuFileExportTRK0035, new EventArgs());
			mnuFileExportXMLExport_Click(mnuFileExportXMLExport, new EventArgs());
			mnuFileSultechOutput_Click(mnuFileSultechOutput, new EventArgs());
			Internet("http://www.google.ch");
			mnuFilePrintPreview_Click(mnuFilePrintPreview, new EventArgs());
		}

		private void frmMain_Shown(object sender, EventArgs e)
		{
			FormAccess.FormPreferences().Visible = false;
			bool @checked = mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked();
			mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(aChecked: true);
			mCommandLineArguments = new CCommandLineArguments();
			if (mCommandLineArguments.Count > 0)
			{
				DoOpen(Strings.Trim(mCommandLineArguments[0]));
			}
			else
			{
				DoNew(dontAskForSave: true);
				mdlSulcolGlobals.gProject.Modified = false;
			}
			mdlSulcolGlobals.Properties.get_Prop("Calculate").SetChecked(@checked);
			SetAutoCalcInformation();
			SetStatusLabels();
		}

		private void mFrmAbout_FormClosed(object sender, FormClosedEventArgs e)
		{
			mFrmAbout.Dispose();
			mFrmAbout = null;
		}

		private void frmMain_Load(object sender, EventArgs e)
		{
			Height = checked((int)Math.Round((double)Screen.PrimaryScreen.Bounds.Height * 0.85));
			Width = Screen.PrimaryScreen.Bounds.Width;
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
		}

		private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		internal void ToolStripButtonNoNtsHetp_Click(object sender, EventArgs e)
		{
			if (ToolStripButtonNoNtsHetp.Checked)
			{
				ToolStripButtonNoNtsHetp.ImageIndex = 23;
				if (!mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue)
				{
					mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue = true;
				}
			}
			else
			{
				ToolStripButtonNoNtsHetp.ImageIndex = 24;
				if (mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue)
				{
					mdlSulcolGlobals.gProject.Info.NoNTS_HETP.RawValue = false;
				}
			}
			ToolStripButtonNoNtsHetp.ImageTransparentColor = Color.Red;
			ToolStripButtonNoNtsHetp.ImageTransparentColor = Color.Magenta;
		}

		private void frmMain_Disposed(object sender, EventArgs e)
		{
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
		}
	}
}
