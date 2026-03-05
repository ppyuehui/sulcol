using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My.Resources;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;
using Sulzer.Sultech.Upgradesupport;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmSketch : Form
	{
		[Flags]
		private enum ManholeColumns
		{
			None = 0,
			Name = 1,
			Diameter = 2,
			Label = 4,
			Position = 8,
			Visible = 0x10
		}

		[Flags]
		private enum NozzleColumns
		{
			None = 0,
			Nozzle = 1,
			Diam = 2,
			Remark = 4,
			Position = 8
		}

		[Flags]
		private enum BedColumns
		{
			None = 0,
			Name = 1,
			Position = 2,
			CustPos = 4,
			ConePos = 8,
			ConeHgt = 0x10
		}

		[Flags]
		private enum FlangeColumns
		{
			None = 0,
			Name = 1,
			Position = 2
		}

		private IContainer components;

		[AccessedThroughProperty("_statusBar_Panel1")]
		private ToolStripStatusLabel __statusBar_Panel1;

		[AccessedThroughProperty("_statusBar_Panel2")]
		private ToolStripStatusLabel __statusBar_Panel2;

		[AccessedThroughProperty("statusBar")]
		private StatusStrip _statusBar;

		[AccessedThroughProperty("imgLstSketch")]
		private ImageList _imgLstSketch;

		[AccessedThroughProperty("chkEnableHandles")]
		private CheckBox _chkEnableHandles;

		[AccessedThroughProperty("chkOffsetPacking")]
		private CheckBox _chkOffsetPacking;

		[AccessedThroughProperty("optColumnTypeWelded")]
		private RadioButton _optColumnTypeWelded;

		[AccessedThroughProperty("optColumnTypeFlanged")]
		private RadioButton _optColumnTypeFlanged;

		[AccessedThroughProperty("fraColumnType")]
		private GroupBox _fraColumnType;

		[AccessedThroughProperty("chkPessimisticDesign")]
		private CheckBox _chkPessimisticDesign;

		[AccessedThroughProperty("chkLegendVisible")]
		private CheckBox _chkLegendVisible;

		[AccessedThroughProperty("chkDescriptionIntern")]
		private CheckBox _chkDescriptionIntern;

		[AccessedThroughProperty("chkMeasurementIntern")]
		private CheckBox _chkMeasurementIntern;

		[AccessedThroughProperty("chkDescriptionOn")]
		private CheckBox _chkDescriptionOn;

		[AccessedThroughProperty("chkMeasurementOn")]
		private CheckBox _chkMeasurementOn;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("fraOptions")]
		private GroupBox _fraOptions;

		[AccessedThroughProperty("tlbSave")]
		private ToolStripButton _tlbSave;

		[AccessedThroughProperty("tlbPrint")]
		private ToolStripButton _tlbPrint;

		[AccessedThroughProperty("tlbRefresh")]
		private ToolStripButton _tlbRefresh;

		[AccessedThroughProperty("tlbReset")]
		private ToolStripButton _tlbReset;

		[AccessedThroughProperty("tlbManageColumn")]
		private ToolStripButton _tlbManageColumn;

		[AccessedThroughProperty("tlbNozzles")]
		private ToolStripButton _tlbNozzles;

		[AccessedThroughProperty("tlbManholes")]
		private ToolStripButton _tlbManholes;

		[AccessedThroughProperty("tlbFlanges")]
		private ToolStripButton _tlbFlanges;

		[AccessedThroughProperty("tlbSketch")]
		private ToolStrip _tlbSketch;

		[AccessedThroughProperty("imgLogo")]
		private PictureBox _imgLogo;

		[AccessedThroughProperty("pnlOptions")]
		private Panel _pnlOptions;

		[AccessedThroughProperty("ToolStripSeparator1")]
		private ToolStripSeparator _ToolStripSeparator1;

		[AccessedThroughProperty("ToolStripSeparator2")]
		private ToolStripSeparator _ToolStripSeparator2;

		[AccessedThroughProperty("ToolStripSeparator3")]
		private ToolStripSeparator _ToolStripSeparator3;

		[AccessedThroughProperty("pnlPic")]
		private Panel _pnlPic;

		[AccessedThroughProperty("extPictureBox")]
		private ResizablePictureBox _extPictureBox;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("chkReverseTrayNumbers")]
		private CheckBox _chkReverseTrayNumbers;

		[AccessedThroughProperty("mNozzleTableForm")]
		private frmGrid _mNozzleTableForm;

		[AccessedThroughProperty("mManholeTableForm")]
		private frmGrid _mManholeTableForm;

		[AccessedThroughProperty("mFlangeTableForm")]
		private frmGrid _mFlangeTableForm;

		[AccessedThroughProperty("mBedTableForm")]
		private frmGrid _mBedTableForm;

		private CVB6GraphicsObject mCanvas;

		private BasicScaler mScaler;

		private CBoolGuiValue mMesurementOnGui;

		private CBoolGuiValue mDescriptionOnGui;

		private CBoolGuiValue mMesurementInternGui;

		private CBoolGuiValue mDescriptionInternGui;

		private CBoolGuiValue mPessimisticDesignGui;

		private CBoolGuiValue mLegendVisibleGui;

		private CBoolGuiValue mOffsetPacking;

		private CBoolGuiValue mReverseTrayNumbers;

		private bool mShowHandles;

		private bool mInitializing;

		[AccessedThroughProperty("mPrintdocument")]
		private PrintDocument _mPrintdocument;

		[SpecialName]
		private bool _0024STATIC_0024DrawFlansch_0024201112836C_0024drawFlansch1;

		[SpecialName]
		private short _0024STATIC_0024SetTrayLineWidth_002420112_0024saveDrawWidth;

		public virtual ToolStripStatusLabel _statusBar_Panel1
		{
			get
			{
				return __statusBar_Panel1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__statusBar_Panel1 = value;
			}
		}

		public virtual ToolStripStatusLabel _statusBar_Panel2
		{
			get
			{
				return __statusBar_Panel2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__statusBar_Panel2 = value;
			}
		}

		public virtual StatusStrip statusBar
		{
			get
			{
				return _statusBar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_statusBar = value;
			}
		}

		public virtual ImageList imgLstSketch
		{
			get
			{
				return _imgLstSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgLstSketch = value;
			}
		}

		public virtual CheckBox chkEnableHandles
		{
			get
			{
				return _chkEnableHandles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Checkbox_CheckStateChanged;
				if (_chkEnableHandles != null)
				{
					_chkEnableHandles.CheckStateChanged -= value2;
				}
				_chkEnableHandles = value;
				if (_chkEnableHandles != null)
				{
					_chkEnableHandles.CheckStateChanged += value2;
				}
			}
		}

		public virtual CheckBox chkOffsetPacking
		{
			get
			{
				return _chkOffsetPacking;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				if (_chkOffsetPacking != null)
				{
					_chkOffsetPacking.MouseUp -= value2;
				}
				_chkOffsetPacking = value;
				if (_chkOffsetPacking != null)
				{
					_chkOffsetPacking.MouseUp += value2;
				}
			}
		}

		public virtual RadioButton optColumnTypeWelded
		{
			get
			{
				return _optColumnTypeWelded;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optColumnTypeWelded_CheckedChanged;
				if (_optColumnTypeWelded != null)
				{
					_optColumnTypeWelded.CheckedChanged -= value2;
				}
				_optColumnTypeWelded = value;
				if (_optColumnTypeWelded != null)
				{
					_optColumnTypeWelded.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optColumnTypeFlanged
		{
			get
			{
				return _optColumnTypeFlanged;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optColumnTypeFlanged_CheckedChanged;
				if (_optColumnTypeFlanged != null)
				{
					_optColumnTypeFlanged.CheckedChanged -= value2;
				}
				_optColumnTypeFlanged = value;
				if (_optColumnTypeFlanged != null)
				{
					_optColumnTypeFlanged.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraColumnType
		{
			get
			{
				return _fraColumnType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraColumnType = value;
			}
		}

		public virtual CheckBox chkPessimisticDesign
		{
			get
			{
				return _chkPessimisticDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				if (_chkPessimisticDesign != null)
				{
					_chkPessimisticDesign.MouseUp -= value2;
				}
				_chkPessimisticDesign = value;
				if (_chkPessimisticDesign != null)
				{
					_chkPessimisticDesign.MouseUp += value2;
				}
			}
		}

		public virtual CheckBox chkLegendVisible
		{
			get
			{
				return _chkLegendVisible;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Checkbox_CheckStateChanged;
				if (_chkLegendVisible != null)
				{
					_chkLegendVisible.CheckStateChanged -= value2;
				}
				_chkLegendVisible = value;
				if (_chkLegendVisible != null)
				{
					_chkLegendVisible.CheckStateChanged += value2;
				}
			}
		}

		public virtual CheckBox chkDescriptionIntern
		{
			get
			{
				return _chkDescriptionIntern;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				if (_chkDescriptionIntern != null)
				{
					_chkDescriptionIntern.MouseUp -= value2;
				}
				_chkDescriptionIntern = value;
				if (_chkDescriptionIntern != null)
				{
					_chkDescriptionIntern.MouseUp += value2;
				}
			}
		}

		public virtual CheckBox chkMeasurementIntern
		{
			get
			{
				return _chkMeasurementIntern;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				EventHandler value3 = Checkbox_CheckStateChanged;
				if (_chkMeasurementIntern != null)
				{
					_chkMeasurementIntern.MouseUp -= value2;
					_chkMeasurementIntern.CheckStateChanged -= value3;
				}
				_chkMeasurementIntern = value;
				if (_chkMeasurementIntern != null)
				{
					_chkMeasurementIntern.MouseUp += value2;
					_chkMeasurementIntern.CheckStateChanged += value3;
				}
			}
		}

		public virtual CheckBox chkDescriptionOn
		{
			get
			{
				return _chkDescriptionOn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				EventHandler value3 = chkDescriptionOn_CheckStateChanged;
				if (_chkDescriptionOn != null)
				{
					_chkDescriptionOn.MouseUp -= value2;
					_chkDescriptionOn.CheckStateChanged -= value3;
				}
				_chkDescriptionOn = value;
				if (_chkDescriptionOn != null)
				{
					_chkDescriptionOn.MouseUp += value2;
					_chkDescriptionOn.CheckStateChanged += value3;
				}
			}
		}

		public virtual CheckBox chkMeasurementOn
		{
			get
			{
				return _chkMeasurementOn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				EventHandler value3 = chkMeasurementOn_CheckStateChanged;
				if (_chkMeasurementOn != null)
				{
					_chkMeasurementOn.MouseUp -= value2;
					_chkMeasurementOn.CheckStateChanged -= value3;
				}
				_chkMeasurementOn = value;
				if (_chkMeasurementOn != null)
				{
					_chkMeasurementOn.MouseUp += value2;
					_chkMeasurementOn.CheckStateChanged += value3;
				}
			}
		}

		public virtual Label Label3
		{
			get
			{
				return _Label3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label3 = value;
			}
		}

		public virtual GroupBox fraOptions
		{
			get
			{
				return _fraOptions;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraOptions = value;
			}
		}

		public virtual ToolStripButton tlbSave
		{
			get
			{
				return _tlbSave;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbSave != null)
				{
					_tlbSave.Click -= value2;
				}
				_tlbSave = value;
				if (_tlbSave != null)
				{
					_tlbSave.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbPrint
		{
			get
			{
				return _tlbPrint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbPrint != null)
				{
					_tlbPrint.Click -= value2;
				}
				_tlbPrint = value;
				if (_tlbPrint != null)
				{
					_tlbPrint.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbRefresh
		{
			get
			{
				return _tlbRefresh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbRefresh != null)
				{
					_tlbRefresh.Click -= value2;
				}
				_tlbRefresh = value;
				if (_tlbRefresh != null)
				{
					_tlbRefresh.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbReset
		{
			get
			{
				return _tlbReset;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbReset != null)
				{
					_tlbReset.Click -= value2;
				}
				_tlbReset = value;
				if (_tlbReset != null)
				{
					_tlbReset.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbManageColumn
		{
			get
			{
				return _tlbManageColumn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbManageColumn != null)
				{
					_tlbManageColumn.Click -= value2;
				}
				_tlbManageColumn = value;
				if (_tlbManageColumn != null)
				{
					_tlbManageColumn.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbNozzles
		{
			get
			{
				return _tlbNozzles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbNozzles != null)
				{
					_tlbNozzles.Click -= value2;
				}
				_tlbNozzles = value;
				if (_tlbNozzles != null)
				{
					_tlbNozzles.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbManholes
		{
			get
			{
				return _tlbManholes;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbManholes != null)
				{
					_tlbManholes.Click -= value2;
				}
				_tlbManholes = value;
				if (_tlbManholes != null)
				{
					_tlbManholes.Click += value2;
				}
			}
		}

		public virtual ToolStripButton tlbFlanges
		{
			get
			{
				return _tlbFlanges;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Toolbarbutton_Click;
				if (_tlbFlanges != null)
				{
					_tlbFlanges.Click -= value2;
				}
				_tlbFlanges = value;
				if (_tlbFlanges != null)
				{
					_tlbFlanges.Click += value2;
				}
			}
		}

		public virtual ToolStrip tlbSketch
		{
			get
			{
				return _tlbSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_tlbSketch = value;
			}
		}

		public virtual PictureBox imgLogo
		{
			get
			{
				return _imgLogo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgLogo = value;
			}
		}

		internal virtual Panel pnlOptions
		{
			get
			{
				return _pnlOptions;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlOptions = value;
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

		internal virtual ToolStripSeparator ToolStripSeparator2
		{
			get
			{
				return _ToolStripSeparator2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ToolStripSeparator2 = value;
			}
		}

		internal virtual ToolStripSeparator ToolStripSeparator3
		{
			get
			{
				return _ToolStripSeparator3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ToolStripSeparator3 = value;
			}
		}

		internal virtual Panel pnlPic
		{
			get
			{
				return _pnlPic;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlPic = value;
			}
		}

		public virtual ResizablePictureBox extPictureBox
		{
			get
			{
				return _extPictureBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler<HandleSizeChangedEventArgs> obj = extPictureBox_SizeChangedEvent;
				PaintEventHandler value2 = extPictureBox_Paint;
				MouseEventHandler value3 = extPictureBox_MouseMove;
				MouseEventHandler value4 = extPictureBox_MouseDown;
				if (_extPictureBox != null)
				{
					_extPictureBox.SizeChangedEvent -= obj;
					_extPictureBox.Paint -= value2;
					_extPictureBox.MouseMove -= value3;
					_extPictureBox.MouseDown -= value4;
				}
				_extPictureBox = value;
				if (_extPictureBox != null)
				{
					_extPictureBox.SizeChangedEvent += obj;
					_extPictureBox.Paint += value2;
					_extPictureBox.MouseMove += value3;
					_extPictureBox.MouseDown += value4;
				}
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

		public virtual CheckBox chkReverseTrayNumbers
		{
			get
			{
				return _chkReverseTrayNumbers;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = Checkbox_MouseUp;
				if (_chkReverseTrayNumbers != null)
				{
					_chkReverseTrayNumbers.MouseUp -= value2;
				}
				_chkReverseTrayNumbers = value;
				if (_chkReverseTrayNumbers != null)
				{
					_chkReverseTrayNumbers.MouseUp += value2;
				}
			}
		}

		private virtual frmGrid mNozzleTableForm
		{
			get
			{
				return _mNozzleTableForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmGrid.ResotreDefaultsEventHandler obj = mNozzleTableForm_ResotreDefaults;
				FormClosedEventHandler value2 = mNozzleTableForm_FormClosed;
				frmGrid.ChangedEventHandler obj2 = mNozzleTableForm_Changed;
				if (_mNozzleTableForm != null)
				{
					_mNozzleTableForm.ResotreDefaults -= obj;
					_mNozzleTableForm.FormClosed -= value2;
					_mNozzleTableForm.Changed -= obj2;
				}
				_mNozzleTableForm = value;
				if (_mNozzleTableForm != null)
				{
					_mNozzleTableForm.ResotreDefaults += obj;
					_mNozzleTableForm.FormClosed += value2;
					_mNozzleTableForm.Changed += obj2;
				}
			}
		}

		private virtual frmGrid mManholeTableForm
		{
			get
			{
				return _mManholeTableForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmGrid.ResotreDefaultsEventHandler obj = mManholeTableForm_ResotreDefaults;
				frmGrid.RemoveEventHandler obj2 = delegate(Array a0)
				{
					mManholeTableForm_Remove((Dictionary<string, string>[])a0);
				};
				FormClosedEventHandler value2 = mManholeTableForm_FormClosed;
				frmGrid.ChangedEventHandler obj3 = delegate(Array a0)
				{
					mManholeTableForm_Changed((Dictionary<string, string>[])a0);
				};
				frmGrid.AddNewEventHandler obj4 = mManholeTableForm_AddNew;
				if (_mManholeTableForm != null)
				{
					_mManholeTableForm.ResotreDefaults -= obj;
					_mManholeTableForm.Remove -= obj2;
					_mManholeTableForm.FormClosed -= value2;
					_mManholeTableForm.Changed -= obj3;
					_mManholeTableForm.AddNew -= obj4;
				}
				_mManholeTableForm = value;
				if (_mManholeTableForm != null)
				{
					_mManholeTableForm.ResotreDefaults += obj;
					_mManholeTableForm.Remove += obj2;
					_mManholeTableForm.FormClosed += value2;
					_mManholeTableForm.Changed += obj3;
					_mManholeTableForm.AddNew += obj4;
				}
			}
		}

		private virtual frmGrid mFlangeTableForm
		{
			get
			{
				return _mFlangeTableForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmGrid.ResotreDefaultsEventHandler obj = mFlangeTableForm_ResotreDefaults;
				frmGrid.RemoveEventHandler obj2 = delegate(Array a0)
				{
					mFlangeTableForm_Remove((Dictionary<string, string>[])a0);
				};
				FormClosedEventHandler value2 = mFlangeTableForm_FormClosed;
				frmGrid.ChangedEventHandler obj3 = delegate(Array a0)
				{
					mFlangeTableForm_Changed((Dictionary<string, string>[])a0);
				};
				frmGrid.AddNewEventHandler obj4 = mFlangeTableForm_AddNew;
				if (_mFlangeTableForm != null)
				{
					_mFlangeTableForm.ResotreDefaults -= obj;
					_mFlangeTableForm.Remove -= obj2;
					_mFlangeTableForm.FormClosed -= value2;
					_mFlangeTableForm.Changed -= obj3;
					_mFlangeTableForm.AddNew -= obj4;
				}
				_mFlangeTableForm = value;
				if (_mFlangeTableForm != null)
				{
					_mFlangeTableForm.ResotreDefaults += obj;
					_mFlangeTableForm.Remove += obj2;
					_mFlangeTableForm.FormClosed += value2;
					_mFlangeTableForm.Changed += obj3;
					_mFlangeTableForm.AddNew += obj4;
				}
			}
		}

		private virtual frmGrid mBedTableForm
		{
			get
			{
				return _mBedTableForm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				frmGrid.ResotreDefaultsEventHandler obj = mBedTableForm_ResotreDefaults;
				FormClosedEventHandler value2 = mBedTableForm_FormClosed;
				frmGrid.ChangedEventHandler obj2 = delegate(Array a0)
				{
					mBedTableForm_Changed((Dictionary<string, string>[])a0);
				};
				if (_mBedTableForm != null)
				{
					_mBedTableForm.ResotreDefaults -= obj;
					_mBedTableForm.FormClosed -= value2;
					_mBedTableForm.Changed -= obj2;
				}
				_mBedTableForm = value;
				if (_mBedTableForm != null)
				{
					_mBedTableForm.ResotreDefaults += obj;
					_mBedTableForm.FormClosed += value2;
					_mBedTableForm.Changed += obj2;
				}
			}
		}

		private virtual PrintDocument mPrintdocument
		{
			get
			{
				return _mPrintdocument;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PrintPageEventHandler value2 = mPrintdocument_PrintPage;
				if (_mPrintdocument != null)
				{
					_mPrintdocument.PrintPage -= value2;
				}
				_mPrintdocument = value;
				if (_mPrintdocument != null)
				{
					_mPrintdocument.PrintPage += value2;
				}
			}
		}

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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmSketch));
			this.statusBar = new System.Windows.Forms.StatusStrip();
			this._statusBar_Panel1 = new System.Windows.Forms.ToolStripStatusLabel();
			this._statusBar_Panel2 = new System.Windows.Forms.ToolStripStatusLabel();
			this.imgLstSketch = new System.Windows.Forms.ImageList(this.components);
			this.fraOptions = new System.Windows.Forms.GroupBox();
			this.chkEnableHandles = new System.Windows.Forms.CheckBox();
			this.chkOffsetPacking = new System.Windows.Forms.CheckBox();
			this.fraColumnType = new System.Windows.Forms.GroupBox();
			this.optColumnTypeWelded = new System.Windows.Forms.RadioButton();
			this.optColumnTypeFlanged = new System.Windows.Forms.RadioButton();
			this.chkPessimisticDesign = new System.Windows.Forms.CheckBox();
			this.chkLegendVisible = new System.Windows.Forms.CheckBox();
			this.chkDescriptionIntern = new System.Windows.Forms.CheckBox();
			this.chkMeasurementIntern = new System.Windows.Forms.CheckBox();
			this.chkDescriptionOn = new System.Windows.Forms.CheckBox();
			this.chkMeasurementOn = new System.Windows.Forms.CheckBox();
			this.Label3 = new System.Windows.Forms.Label();
			this.tlbSketch = new System.Windows.Forms.ToolStrip();
			this.tlbSave = new System.Windows.Forms.ToolStripButton();
			this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.tlbPrint = new System.Windows.Forms.ToolStripButton();
			this.ToolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.tlbRefresh = new System.Windows.Forms.ToolStripButton();
			this.tlbReset = new System.Windows.Forms.ToolStripButton();
			this.ToolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.tlbManageColumn = new System.Windows.Forms.ToolStripButton();
			this.tlbNozzles = new System.Windows.Forms.ToolStripButton();
			this.tlbManholes = new System.Windows.Forms.ToolStripButton();
			this.tlbFlanges = new System.Windows.Forms.ToolStripButton();
			this.imgLogo = new System.Windows.Forms.PictureBox();
			this.pnlOptions = new System.Windows.Forms.Panel();
			this.pnlPic = new System.Windows.Forms.Panel();
			this.extPictureBox = new Sulzer.Sultech.Controls.ResizablePictureBox();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.chkReverseTrayNumbers = new System.Windows.Forms.CheckBox();
			this.statusBar.SuspendLayout();
			this.fraOptions.SuspendLayout();
			this.fraColumnType.SuspendLayout();
			this.tlbSketch.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.imgLogo).BeginInit();
			this.pnlOptions.SuspendLayout();
			this.pnlPic.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.extPictureBox).BeginInit();
			this.SuspendLayout();
			this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._statusBar_Panel1, this._statusBar_Panel2 });
			System.Drawing.Point point2 = (this.statusBar.Location = new System.Drawing.Point(0, 464));
			this.statusBar.Name = "statusBar";
			System.Drawing.Size size2 = (this.statusBar.Size = new System.Drawing.Size(632, 22));
			this.statusBar.TabIndex = 13;
			this._statusBar_Panel1.AutoSize = false;
			this._statusBar_Panel1.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this._statusBar_Panel1.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
			System.Windows.Forms.Padding padding2 = (this._statusBar_Panel1.Margin = new System.Windows.Forms.Padding(0));
			this._statusBar_Panel1.Name = "_statusBar_Panel1";
			size2 = (this._statusBar_Panel1.Size = new System.Drawing.Size(96, 22));
			this._statusBar_Panel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this._statusBar_Panel2.AutoSize = false;
			this._statusBar_Panel2.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this._statusBar_Panel2.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
			padding2 = (this._statusBar_Panel2.Margin = new System.Windows.Forms.Padding(0));
			this._statusBar_Panel2.Name = "_statusBar_Panel2";
			size2 = (this._statusBar_Panel2.Size = new System.Drawing.Size(96, 22));
			this._statusBar_Panel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.imgLstSketch.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imgLstSketch.ImageStream");
			this.imgLstSketch.TransparentColor = System.Drawing.Color.FromArgb(192, 192, 192);
			this.imgLstSketch.Images.SetKeyName(0, "");
			this.imgLstSketch.Images.SetKeyName(1, "");
			this.imgLstSketch.Images.SetKeyName(2, "");
			this.imgLstSketch.Images.SetKeyName(3, "");
			this.imgLstSketch.Images.SetKeyName(4, "");
			this.imgLstSketch.Images.SetKeyName(5, "");
			this.imgLstSketch.Images.SetKeyName(6, "");
			this.imgLstSketch.Images.SetKeyName(7, "");
			this.imgLstSketch.Images.SetKeyName(8, "");
			this.imgLstSketch.Images.SetKeyName(9, "");
			this.imgLstSketch.Images.SetKeyName(10, "");
			this.fraOptions.BackColor = System.Drawing.SystemColors.Control;
			this.fraOptions.Controls.Add(this.chkReverseTrayNumbers);
			this.fraOptions.Controls.Add(this.chkEnableHandles);
			this.fraOptions.Controls.Add(this.chkOffsetPacking);
			this.fraOptions.Controls.Add(this.fraColumnType);
			this.fraOptions.Controls.Add(this.chkPessimisticDesign);
			this.fraOptions.Controls.Add(this.chkLegendVisible);
			this.fraOptions.Controls.Add(this.chkDescriptionIntern);
			this.fraOptions.Controls.Add(this.chkMeasurementIntern);
			this.fraOptions.Controls.Add(this.chkDescriptionOn);
			this.fraOptions.Controls.Add(this.chkMeasurementOn);
			this.fraOptions.Controls.Add(this.Label3);
			this.fraOptions.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraOptions.Location = new System.Drawing.Point(3, 3));
			this.fraOptions.Name = "fraOptions";
			padding2 = (this.fraOptions.Padding = new System.Windows.Forms.Padding(0));
			this.fraOptions.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraOptions.Size = new System.Drawing.Size(209, 273));
			this.fraOptions.TabIndex = 1;
			this.fraOptions.TabStop = false;
			this.fraOptions.Text = "Options";
			this.chkEnableHandles.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.chkEnableHandles.AutoSize = true;
			this.chkEnableHandles.BackColor = System.Drawing.SystemColors.Control;
			this.chkEnableHandles.Checked = true;
			this.chkEnableHandles.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkEnableHandles.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkEnableHandles.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkEnableHandles.Location = new System.Drawing.Point(8, 197));
			this.chkEnableHandles.Name = "chkEnableHandles";
			this.chkEnableHandles.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkEnableHandles.Size = new System.Drawing.Size(99, 17));
			this.chkEnableHandles.TabIndex = 15;
			this.chkEnableHandles.Text = "Enable handles";
			this.chkEnableHandles.UseVisualStyleBackColor = false;
			this.chkOffsetPacking.AutoSize = true;
			this.chkOffsetPacking.BackColor = System.Drawing.SystemColors.Control;
			this.chkOffsetPacking.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkOffsetPacking.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkOffsetPacking.Location = new System.Drawing.Point(8, 128));
			this.chkOffsetPacking.Name = "chkOffsetPacking";
			this.chkOffsetPacking.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkOffsetPacking.Size = new System.Drawing.Size(147, 17));
			this.chkOffsetPacking.TabIndex = 14;
			this.chkOffsetPacking.Text = "Offset product description";
			this.chkOffsetPacking.UseVisualStyleBackColor = false;
			this.fraColumnType.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.fraColumnType.BackColor = System.Drawing.SystemColors.Control;
			this.fraColumnType.Controls.Add(this.optColumnTypeWelded);
			this.fraColumnType.Controls.Add(this.optColumnTypeFlanged);
			this.fraColumnType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraColumnType.Location = new System.Drawing.Point(8, 221));
			this.fraColumnType.Name = "fraColumnType";
			padding2 = (this.fraColumnType.Padding = new System.Windows.Forms.Padding(0));
			this.fraColumnType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraColumnType.Size = new System.Drawing.Size(185, 49));
			this.fraColumnType.TabIndex = 9;
			this.fraColumnType.TabStop = false;
			this.fraColumnType.Text = "Column type";
			this.optColumnTypeWelded.AutoSize = true;
			this.optColumnTypeWelded.BackColor = System.Drawing.SystemColors.Control;
			this.optColumnTypeWelded.Cursor = System.Windows.Forms.Cursors.Default;
			this.optColumnTypeWelded.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optColumnTypeWelded.Location = new System.Drawing.Point(96, 24));
			this.optColumnTypeWelded.Name = "optColumnTypeWelded";
			this.optColumnTypeWelded.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optColumnTypeWelded.Size = new System.Drawing.Size(62, 17));
			this.optColumnTypeWelded.TabIndex = 11;
			this.optColumnTypeWelded.TabStop = true;
			this.optColumnTypeWelded.Text = "Welded";
			this.optColumnTypeWelded.UseVisualStyleBackColor = false;
			this.optColumnTypeFlanged.AutoSize = true;
			this.optColumnTypeFlanged.BackColor = System.Drawing.SystemColors.Control;
			this.optColumnTypeFlanged.Cursor = System.Windows.Forms.Cursors.Default;
			this.optColumnTypeFlanged.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optColumnTypeFlanged.Location = new System.Drawing.Point(8, 24));
			this.optColumnTypeFlanged.Name = "optColumnTypeFlanged";
			this.optColumnTypeFlanged.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optColumnTypeFlanged.Size = new System.Drawing.Size(63, 17));
			this.optColumnTypeFlanged.TabIndex = 10;
			this.optColumnTypeFlanged.TabStop = true;
			this.optColumnTypeFlanged.Text = "Flanged";
			this.optColumnTypeFlanged.UseVisualStyleBackColor = false;
			this.chkPessimisticDesign.AutoSize = true;
			this.chkPessimisticDesign.BackColor = System.Drawing.SystemColors.Control;
			this.chkPessimisticDesign.Checked = true;
			this.chkPessimisticDesign.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkPessimisticDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPessimisticDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkPessimisticDesign.Location = new System.Drawing.Point(8, 104));
			this.chkPessimisticDesign.Name = "chkPessimisticDesign";
			this.chkPessimisticDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkPessimisticDesign.Size = new System.Drawing.Size(101, 17));
			this.chkPessimisticDesign.TabIndex = 8;
			this.chkPessimisticDesign.Text = "Standard height";
			this.chkPessimisticDesign.UseVisualStyleBackColor = false;
			this.chkLegendVisible.AutoSize = true;
			this.chkLegendVisible.BackColor = System.Drawing.SystemColors.Control;
			this.chkLegendVisible.Checked = true;
			this.chkLegendVisible.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkLegendVisible.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkLegendVisible.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkLegendVisible.Location = new System.Drawing.Point(8, 80));
			this.chkLegendVisible.Name = "chkLegendVisible";
			this.chkLegendVisible.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkLegendVisible.Size = new System.Drawing.Size(94, 17));
			this.chkLegendVisible.TabIndex = 7;
			this.chkLegendVisible.Text = "Legend visible";
			this.chkLegendVisible.UseVisualStyleBackColor = false;
			this.chkDescriptionIntern.BackColor = System.Drawing.SystemColors.Control;
			this.chkDescriptionIntern.Checked = true;
			this.chkDescriptionIntern.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkDescriptionIntern.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkDescriptionIntern.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkDescriptionIntern.Location = new System.Drawing.Point(178, 56));
			this.chkDescriptionIntern.Name = "chkDescriptionIntern";
			this.chkDescriptionIntern.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkDescriptionIntern.Size = new System.Drawing.Size(17, 13));
			this.chkDescriptionIntern.TabIndex = 6;
			this.chkDescriptionIntern.Text = "Check4";
			this.chkDescriptionIntern.UseVisualStyleBackColor = false;
			this.chkMeasurementIntern.BackColor = System.Drawing.SystemColors.Control;
			this.chkMeasurementIntern.Checked = true;
			this.chkMeasurementIntern.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkMeasurementIntern.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMeasurementIntern.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMeasurementIntern.Location = new System.Drawing.Point(178, 32));
			this.chkMeasurementIntern.Name = "chkMeasurementIntern";
			this.chkMeasurementIntern.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMeasurementIntern.Size = new System.Drawing.Size(17, 17));
			this.chkMeasurementIntern.TabIndex = 5;
			this.chkMeasurementIntern.Text = "Check3";
			this.chkMeasurementIntern.UseVisualStyleBackColor = false;
			this.chkDescriptionOn.AutoSize = true;
			this.chkDescriptionOn.BackColor = System.Drawing.SystemColors.Control;
			this.chkDescriptionOn.Checked = true;
			this.chkDescriptionOn.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkDescriptionOn.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkDescriptionOn.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkDescriptionOn.Location = new System.Drawing.Point(8, 56));
			this.chkDescriptionOn.Name = "chkDescriptionOn";
			this.chkDescriptionOn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkDescriptionOn.Size = new System.Drawing.Size(94, 17));
			this.chkDescriptionOn.TabIndex = 3;
			this.chkDescriptionOn.TabStop = false;
			this.chkDescriptionOn.Text = "Description on";
			this.chkDescriptionOn.UseVisualStyleBackColor = false;
			this.chkMeasurementOn.AutoSize = true;
			this.chkMeasurementOn.BackColor = System.Drawing.SystemColors.Control;
			this.chkMeasurementOn.Checked = true;
			this.chkMeasurementOn.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkMeasurementOn.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMeasurementOn.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMeasurementOn.Location = new System.Drawing.Point(8, 32));
			this.chkMeasurementOn.Name = "chkMeasurementOn";
			this.chkMeasurementOn.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMeasurementOn.Size = new System.Drawing.Size(105, 17));
			this.chkMeasurementOn.TabIndex = 2;
			this.chkMeasurementOn.TabStop = false;
			this.chkMeasurementOn.Text = "Measurement on";
			this.chkMeasurementOn.UseVisualStyleBackColor = false;
			this.Label3.AutoSize = true;
			this.Label3.BackColor = System.Drawing.SystemColors.Control;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label3.Location = new System.Drawing.Point(170, 16));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(34, 13));
			this.Label3.TabIndex = 4;
			this.Label3.Text = "Intern";
			this.tlbSketch.ImageList = this.imgLstSketch;
			this.tlbSketch.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
			{
				this.tlbSave, this.ToolStripSeparator1, this.tlbPrint, this.ToolStripSeparator2, this.tlbRefresh, this.tlbReset, this.ToolStripSeparator3, this.tlbManageColumn, this.tlbNozzles, this.tlbManholes,
				this.tlbFlanges
			});
			point2 = (this.tlbSketch.Location = new System.Drawing.Point(0, 0));
			this.tlbSketch.Name = "tlbSketch";
			size2 = (this.tlbSketch.Size = new System.Drawing.Size(632, 25));
			this.tlbSketch.TabIndex = 12;
			this.tlbSave.AutoSize = false;
			this.tlbSave.Image = Sulzer.Sultech.My.Resources.Resources.Save;
			this.tlbSave.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbSave.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbSave.Name = "tlbSave";
			size2 = (this.tlbSave.Size = new System.Drawing.Size(24, 22));
			this.tlbSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbSave.ToolTipText = "Save to PNG...";
			this.ToolStripSeparator1.Name = "ToolStripSeparator1";
			size2 = (this.ToolStripSeparator1.Size = new System.Drawing.Size(6, 25));
			this.tlbPrint.AutoSize = false;
			this.tlbPrint.Image = Sulzer.Sultech.My.Resources.Resources.Print;
			this.tlbPrint.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbPrint.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbPrint.Name = "tlbPrint";
			size2 = (this.tlbPrint.Size = new System.Drawing.Size(24, 22));
			this.tlbPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbPrint.ToolTipText = "Print sketch";
			this.ToolStripSeparator2.Name = "ToolStripSeparator2";
			size2 = (this.ToolStripSeparator2.Size = new System.Drawing.Size(6, 25));
			this.tlbRefresh.AutoSize = false;
			this.tlbRefresh.Image = Sulzer.Sultech.My.Resources.Resources.resetsketch;
			this.tlbRefresh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbRefresh.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbRefresh.Name = "tlbRefresh";
			size2 = (this.tlbRefresh.Size = new System.Drawing.Size(24, 22));
			this.tlbRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbRefresh.ToolTipText = "Refresh";
			this.tlbReset.AutoSize = false;
			this.tlbReset.Image = Sulzer.Sultech.My.Resources.Resources.RefreshSketch;
			this.tlbReset.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbReset.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbReset.Name = "tlbReset";
			size2 = (this.tlbReset.Size = new System.Drawing.Size(24, 22));
			this.tlbReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbReset.ToolTipText = "Reset";
			this.ToolStripSeparator3.Name = "ToolStripSeparator3";
			size2 = (this.ToolStripSeparator3.Size = new System.Drawing.Size(6, 25));
			this.tlbManageColumn.AutoSize = false;
			this.tlbManageColumn.Image = Sulzer.Sultech.My.Resources.Resources.ManageColumns;
			this.tlbManageColumn.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbManageColumn.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbManageColumn.Name = "tlbManageColumn";
			size2 = (this.tlbManageColumn.Size = new System.Drawing.Size(24, 22));
			this.tlbManageColumn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbManageColumn.ToolTipText = "Manage Column";
			this.tlbNozzles.AutoSize = false;
			this.tlbNozzles.Image = Sulzer.Sultech.My.Resources.Resources.nozzleOverview;
			this.tlbNozzles.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbNozzles.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbNozzles.Name = "tlbNozzles";
			size2 = (this.tlbNozzles.Size = new System.Drawing.Size(24, 22));
			this.tlbNozzles.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbNozzles.ToolTipText = "Nozzles...";
			this.tlbManholes.AutoSize = false;
			this.tlbManholes.Image = Sulzer.Sultech.My.Resources.Resources.manhole;
			this.tlbManholes.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbManholes.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbManholes.Name = "tlbManholes";
			size2 = (this.tlbManholes.Size = new System.Drawing.Size(24, 22));
			this.tlbManholes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbManholes.ToolTipText = "Manage Manholes";
			this.tlbFlanges.AutoSize = false;
			this.tlbFlanges.Image = Sulzer.Sultech.My.Resources.Resources.flange;
			this.tlbFlanges.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tlbFlanges.ImageTransparentColor = System.Drawing.Color.Fuchsia;
			this.tlbFlanges.Name = "tlbFlanges";
			size2 = (this.tlbFlanges.Size = new System.Drawing.Size(24, 22));
			this.tlbFlanges.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tlbFlanges.ToolTipText = "Manage Flanges";
			this.imgLogo.Cursor = System.Windows.Forms.Cursors.Default;
			this.imgLogo.Image = (System.Drawing.Image)resources.GetObject("imgLogo.Image");
			point2 = (this.imgLogo.Location = new System.Drawing.Point(6, 299));
			this.imgLogo.Name = "imgLogo";
			size2 = (this.imgLogo.Size = new System.Drawing.Size(150, 26));
			this.imgLogo.TabIndex = 17;
			this.imgLogo.TabStop = false;
			this.imgLogo.Visible = false;
			this.pnlOptions.Controls.Add(this.fraOptions);
			this.pnlOptions.Controls.Add(this.imgLogo);
			this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Right;
			point2 = (this.pnlOptions.Location = new System.Drawing.Point(414, 25));
			this.pnlOptions.Name = "pnlOptions";
			size2 = (this.pnlOptions.Size = new System.Drawing.Size(218, 439));
			this.pnlOptions.TabIndex = 18;
			this.pnlPic.Controls.Add(this.extPictureBox);
			this.pnlPic.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.pnlPic.Location = new System.Drawing.Point(0, 25));
			this.pnlPic.Name = "pnlPic";
			size2 = (this.pnlPic.Size = new System.Drawing.Size(414, 439));
			this.pnlPic.TabIndex = 19;
			this.extPictureBox.BackColor = System.Drawing.SystemColors.Window;
			point2 = (this.extPictureBox.Location = new System.Drawing.Point(0, 0));
			this.extPictureBox.Name = "extPictureBox";
			size2 = (this.extPictureBox.Size = new System.Drawing.Size(414, 439));
			this.extPictureBox.TabIndex = 0;
			this.extPictureBox.TabStop = false;
			this.chkReverseTrayNumbers.AutoSize = true;
			this.chkReverseTrayNumbers.BackColor = System.Drawing.SystemColors.Control;
			this.chkReverseTrayNumbers.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkReverseTrayNumbers.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkReverseTrayNumbers.Location = new System.Drawing.Point(8, 162));
			this.chkReverseTrayNumbers.Name = "chkReverseTrayNumbers";
			this.chkReverseTrayNumbers.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkReverseTrayNumbers.Size = new System.Drawing.Size(138, 17));
			this.chkReverseTrayNumbers.TabIndex = 16;
			this.chkReverseTrayNumbers.Text = "Reverse tray numbering";
			this.chkReverseTrayNumbers.UseVisualStyleBackColor = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(632, 486));
			this.Controls.Add(this.pnlPic);
			this.Controls.Add(this.pnlOptions);
			this.Controls.Add(this.statusBar);
			this.Controls.Add(this.tlbSketch);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.ForeColor = System.Drawing.SystemColors.WindowText;
			this.HelpProvider.SetHelpKeyword(this, "Sketch");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(44, 146));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			size2 = (this.MinimumSize = new System.Drawing.Size(400, 325));
			this.Name = "frmSketch";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Sketch";
			this.statusBar.ResumeLayout(false);
			this.statusBar.PerformLayout();
			this.fraOptions.ResumeLayout(false);
			this.fraOptions.PerformLayout();
			this.fraColumnType.ResumeLayout(false);
			this.fraColumnType.PerformLayout();
			this.tlbSketch.ResumeLayout(false);
			this.tlbSketch.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.imgLogo).EndInit();
			this.pnlOptions.ResumeLayout(false);
			this.pnlPic.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.extPictureBox).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmSketch()
		{
			base.FormClosing += frmSketch_FormClosing;
			base.Resize += frmSketch_Resize;
			base.Paint += frmSketch_Paint;
			base.Disposed += frmSketch_Disposed;
			base.FormClosed += frmSketch_FormClosed;
			mShowHandles = true;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			Text = "Sketch   " + mdlSulcolGlobals.gProject.FileName;
			mScaler = new BasicScaler();
			SetCanvas(new CVB6GraphicsObject(extPictureBox.CreateGraphicsObject(), mScaler), "extPictureBox");
			InitComponent();
			mNozzleTableForm = new frmGrid();
			mManholeTableForm = new frmGrid();
			mFlangeTableForm = new frmGrid();
			mBedTableForm = new frmGrid();
			mdlSulcolGlobals.UnitTypeModel.UnitTypeChanged += UnitTypeModel_UnitTypeChanged;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		public new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		private void InitComponent()
		{
			DisposeGuiElements();
			CSketchParams sketchParams = mdlSulcolGlobals.gProject.Column.SketchParams;
			mMesurementOnGui = new CBoolGuiValue();
			mMesurementOnGui.Init(sketchParams.select_meas).ConnectCheckBox(chkMeasurementOn);
			mDescriptionOnGui = new CBoolGuiValue();
			mDescriptionOnGui.Init(sketchParams.select_descr).ConnectCheckBox(chkDescriptionOn);
			mMesurementInternGui = new CBoolGuiValue();
			mMesurementInternGui.Init(sketchParams.meas_intern).ConnectCheckBox(chkMeasurementIntern);
			mDescriptionInternGui = new CBoolGuiValue();
			mDescriptionInternGui.Init(sketchParams.descr_intern).ConnectCheckBox(chkDescriptionIntern);
			mPessimisticDesignGui = new CBoolGuiValue();
			mPessimisticDesignGui.Init(sketchParams.pessimistic_design).ConnectCheckBox(chkPessimisticDesign);
			mLegendVisibleGui = new CBoolGuiValue();
			mLegendVisibleGui.Init(sketchParams.nozzletab).ConnectCheckBox(chkLegendVisible);
			mOffsetPacking = new CBoolGuiValue();
			mOffsetPacking.Init(sketchParams.offsetpacking).ConnectCheckBox(chkOffsetPacking);
			mReverseTrayNumbers = new CBoolGuiValue();
			mReverseTrayNumbers.Init(sketchParams.reverseTrayNumbers).ConnectCheckBox(chkReverseTrayNumbers);
			sketchParams = null;
		}

		private void SetCanvas(CVB6GraphicsObject aCanvas, string aMarker)
		{
			if (mCanvas != null)
			{
				mCanvas.Dispose();
			}
			mCanvas = aCanvas;
			mdlSulcolGlobals.gProject.Column.SketchParams.direc_object = aMarker;
		}

		private void DoPrint()
		{
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
				return;
			}
			mPrintdocument = new PrintDocument();
			mPrintdocument.Print();
		}

		private Bitmap DrawToNewSketchBitmap()
		{
			Bitmap bitmap = new Bitmap(896, 1267);
			SetCanvas(new CVB6GraphicsObject(bitmap, mScaler), "pictout");
			mCanvas.Cls();
			zeichnen();
			return bitmap;
		}

		private void E_Beschriftung(string aText)
		{
			mCanvas.Print(Strings.Trim(aText));
		}

		private void E_Bemassung(double masszahl, short eng_unit_mode = 0)
		{
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				switch (eng_unit_mode)
				{
				case 0:
					masszahl = mass_mm2inch(masszahl);
					break;
				case 1:
					masszahl = Conversions.ToDouble(mass_mm2ft(masszahl));
					break;
				case 2:
					masszahl = mdlInternalsCalc.mass_mm2nozzle_normsizes(ref masszahl);
					break;
				}
				E_Beschriftung(Strings.Format(masszahl, "#0") + "\"");
			}
			else
			{
				E_Beschriftung(Strings.Format(masszahl, "#0"));
			}
		}

		private void DrawDimensioning(CValue aValue)
		{
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				E_Beschriftung(Strings.Format(Conversions.ToDouble(aValue.ValueAsString), "#0.00") + "\"");
			}
			else
			{
				E_Beschriftung(Strings.Format(Conversions.ToDouble(aValue.ValueAsString), "#0"));
			}
		}

		private void DrawFlansch(CInternalVars iv)
		{
			if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
			{
				return;
			}
			_0024STATIC_0024DrawFlansch_0024201112836C_0024drawFlansch1 = (iv.sec == iv.maxsec) & (Operators.CompareString(iv.sm_txt_f, "SK", TextCompare: false) != 0) & (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0) & !_0024STATIC_0024DrawFlansch_0024201112836C_0024drawFlansch1;
			double num;
			double num2;
			if (_0024STATIC_0024DrawFlansch_0024201112836C_0024drawFlansch1)
			{
				num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0;
				num2 = iv.get_posy_E((short)3) + iv.get_hgt_E((short)3);
				DrawLineRegardingElements(num, num + iv.diam, num2);
			}
			else
			{
				if (iv.mixbed_f)
				{
					return;
				}
				num = iv.get_posx_E((short)15);
				num2 = iv.get_posy_E((short)15);
				DrawLineRegardingElements(iv.NextSec().get_posx_E((short)15), iv.NextSec().get_posx_E((short)15) + iv.diam_alt, iv.NextSec().get_posy_E((short)15));
			}
			double num3;
			double num4;
			if (iv.diam >= 0.8)
			{
				num3 = 0.06;
				num4 = 0.03;
			}
			else
			{
				num3 = 0.03;
				num4 = 0.015;
			}
			mCanvas.Line((float)num, (float)(num2 + num4), (float)(0.0 - num3), (float)(-2.0 * num4), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(0f, (float)num4, (float)num3, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(num + iv.diam), (float)num2, (float)num3, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, (float)num4, (float)(0.0 - num3), (float)(-2.0 * num4), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			if (iv.sec == 1)
			{
				DrawLineRegardingElements(num, num + iv.diam, num2);
			}
		}

		private void DrawAdditionalFlansches()
		{
			CInternalVars cInternalVars = null;
			IEnumerator enumerator = default(IEnumerator);
			CSection cSection;
			IColumnElement columnElement;
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.Flanges.GetEnumerator();
				IEnumerator enumerator2 = default(IEnumerator);
				double num = default(double);
				while (enumerator.MoveNext())
				{
					columnElement = (IColumnElement)enumerator.Current;
					try
					{
						enumerator2 = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							cSection = (CSection)enumerator2.Current;
							cInternalVars = cSection.GetInternalVars();
							if (cInternalVars.maxsec == 1)
							{
								num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diamf / 2.0;
								cInternalVars.diam = cInternalVars.diamf;
								break;
							}
							if ((cInternalVars.sec == 1) & (columnElement.Position.SI / 1000.0 >= cInternalVars.FirstSec().get_posy_E((short)16) - mdlSulcolGlobals.gProject.Column.SketchParams.strty))
							{
								num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diamf / 2.0;
								cInternalVars.diam = cInternalVars.diamf;
								break;
							}
							if ((cInternalVars.sec == cInternalVars.maxsec) & (columnElement.Position.SI / 1000.0 <= cInternalVars.LastSec().get_posy_E((short)15)))
							{
								num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diamf / 2.0;
								cInternalVars.diam = cInternalVars.diamf;
								break;
							}
							if (columnElement.Position.SI / 1000.0 >= cInternalVars.get_posy_E((short)10) - mdlSulcolGlobals.gProject.Column.SketchParams.strty)
							{
								num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diamf / 2.0;
								break;
							}
						}
					}
					finally
					{
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					if (num == 0.0)
					{
						num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.FirstSec().diamf / 2.0;
						cInternalVars.diam = cInternalVars.FirstSec().diamf;
					}
					double num2 = columnElement.Position.SI / 1000.0 + mdlSulcolGlobals.gProject.Column.SketchParams.strty;
					double num3 = 0.06;
					double num4 = 0.03;
					mCanvas.Line((float)num, (float)(num2 + num4), (float)(0.0 - num3), (float)(-2.0 * num4), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line(0f, (float)num4, (float)num3, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(num + cInternalVars.diam), (float)num2, (float)num3, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)num4, (float)(0.0 - num3), (float)(-2.0 * num4), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cSection = null;
			columnElement = null;
			cInternalVars = null;
		}

		private double mass_mm2inch(double number)
		{
			return number / 25.4;
		}

		private void ColumnDimensioning()
		{
			CInternalVars cInternalVars = new CInternalVars();
			checked
			{
				CSection aSection;
				if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
				{
					for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
					{
						cInternalVars.diam = cInternalVars.diamf;
						aSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num];
						cInternalVars.Init(aSection);
						if (num == cInternalVars.maxsec)
						{
							mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.LastSec().get_posy_E((short)1) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
							cInternalVars.LastSec().set_colhgt_bm((short)1, 0.0);
							E_Bemassung(0.0, 0);
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diam / 2.0), (float)cInternalVars.LastSec().get_posy_E((short)1), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)cInternalVars.LastSec().get_posy_E((short)1));
						}
						mCanvas.Line((float)cInternalVars.get_posx_E((short)10), (float)cInternalVars.get_posy_E((short)10), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)cInternalVars.get_posy_E((short)10));
						mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)10) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
						if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
						{
							CInternalVars cInternalVars2 = cInternalVars;
							CInternalVars cInternalVars3 = cInternalVars;
							CInternalVars cInternalVars4 = cInternalVars3;
							int num2 = 10;
							double zahl = cInternalVars4.get_posy_E((short)num2);
							int num3 = mdlInternalsCalc.format_colhgt(ref zahl);
							cInternalVars3.set_posy_E((short)num2, zahl);
							cInternalVars2.set_colhgt_bm((short)10, (double)num3);
						}
						E_Bemassung(cInternalVars.get_colhgt_bm((short)10), 0);
						if (cInternalVars.isNutterRing)
						{
							if (!cInternalVars.mixbed_f)
							{
								mCanvas.Line((float)cInternalVars.get_posx_E((short)11), (float)(cInternalVars.get_posy_E((short)11) - 0.04), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)11) - 0.04));
								mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)11) - 0.04 + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
								if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
								{
									CInternalVars cInternalVars5 = cInternalVars;
									double zahl = cInternalVars.get_posy_E((short)11) - 0.04;
									cInternalVars5.set_colhgt_bm((short)11, (double)mdlInternalsCalc.format_colhgt(ref zahl));
								}
								E_Bemassung(cInternalVars.get_colhgt_bm((short)11), 0);
							}
						}
						else
						{
							mCanvas.Line((float)cInternalVars.get_posx_E((short)11), (float)cInternalVars.get_posy_E((short)11), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)cInternalVars.get_posy_E((short)11));
							mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)11) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
							if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
							{
								CInternalVars cInternalVars6 = cInternalVars;
								CInternalVars cInternalVars3 = cInternalVars;
								CInternalVars cInternalVars7 = cInternalVars3;
								int num2 = 11;
								double zahl = cInternalVars7.get_posy_E((short)num2);
								int num4 = mdlInternalsCalc.format_colhgt(ref zahl);
								cInternalVars3.set_posy_E((short)num2, zahl);
								cInternalVars6.set_colhgt_bm((short)11, (double)num4);
							}
							E_Bemassung(cInternalVars.get_colhgt_bm((short)11), 0);
						}
						if (cInternalVars.GetSection().SectionType == CSection.eSectionType.stPacking)
						{
							switch (cInternalVars.vt_txt_f)
							{
							default:
								if ((Operators.CompareString(cInternalVars.vt_txt_f, "VSI", TextCompare: false) == 0) & (cInternalVars.diamf < 0.65))
								{
									if (mdlSulcolGlobals.gProject.Column.SketchParams.meas_intern.RawValue)
									{
										mCanvas.Line((float)cInternalVars.get_posx_E((short)15), (float)cInternalVars.get_posy_E((short)15), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)cInternalVars.get_posy_E((short)15));
										mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)15) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
										if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
										{
											CInternalVars cInternalVars8 = cInternalVars;
											CInternalVars cInternalVars3 = cInternalVars;
											CInternalVars cInternalVars9 = cInternalVars3;
											int num2 = 15;
											double zahl = cInternalVars9.get_posy_E((short)num2);
											int num5 = mdlInternalsCalc.format_colhgt(ref zahl);
											cInternalVars3.set_posy_E((short)num2, zahl);
											cInternalVars8.set_colhgt_bm((short)15, (double)num5);
										}
										E_Bemassung(cInternalVars.get_colhgt_bm((short)15), 0);
									}
								}
								else if (mdlSulcolGlobals.gProject.Column.SketchParams.meas_intern.RawValue)
								{
									mCanvas.Line((float)cInternalVars.get_posx_E((short)12), (float)(cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12)), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12)));
									mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
									if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
									{
										CInternalVars cInternalVars10 = cInternalVars;
										double zahl = cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12);
										cInternalVars10.set_colhgt_bm((short)12, (double)mdlInternalsCalc.format_colhgt(ref zahl));
									}
									E_Bemassung(cInternalVars.get_colhgt_bm((short)12), 0);
								}
								break;
							case "NONE":
							case "VRD":
							case "VRZ":
							case "VRGS":
								break;
							}
						}
						if (mdlSulcolGlobals.gProject.Column.SketchParams.pa_totalview_flag == -1)
						{
							CInternalVars cInternalVars11 = cInternalVars;
							CInternalVars cInternalVars3 = cInternalVars;
							CInternalVars cInternalVars12 = cInternalVars3;
							int num2 = 16;
							double zahl = cInternalVars12.get_posy_E((short)num2);
							int num6 = mdlInternalsCalc.format_colhgt(ref zahl);
							cInternalVars3.set_posy_E((short)num2, zahl);
							cInternalVars11.set_colhgt_bm((short)16, (double)num6);
						}
						if (num == 1)
						{
							mCanvas.Line((float)cInternalVars.get_posx_E((short)16), (float)cInternalVars.get_posy_E((short)16), (float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)cInternalVars.get_posy_E((short)16));
							mCanvas.PSet((float)(21.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(cInternalVars.get_posy_E((short)16) + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
							E_Bemassung(cInternalVars.get_colhgt_bm((short)16), 0);
						}
						cInternalVars.WriteBack();
					}
				}
				aSection = null;
				cInternalVars = null;
			}
		}

		private void DoColumnDescriptionTraySpacingNozzles(CSection aSection)
		{
			if (!aSection.TotalView)
			{
				return;
			}
			CColumn column = mdlSulcolGlobals.gProject.Column;
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(aSection.GetInternalVars().diam / 2.0);
			double num = aSection.GetInternalVars().get_posy_E((short)10);
			double x = column.SketchParams.strtx - aSection.GetInternalVars().diam / 2.0 - nozzleLength;
			double x2 = column.SketchParams.strtx + aSection.GetInternalVars().diam / 2.0 + nozzleLength;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = column.TraySpacingController.GetTraySpacingsBySection(aSection).GetEnumerator();
				while (enumerator.MoveNext())
				{
					CTraySpacing cTraySpacing = (CTraySpacing)enumerator.Current;
					mdlSketch.NozzleType aNozzleType = mdlSketch.NozzleType.ntTraySpacingNozzle;
					IColumnElement noozleDescription = column.GetNoozleDescription(aNozzleType, checked((short)aSection.SectionNumber), cTraySpacing.id);
					double num2 = num + column.TraySpacingController.GetRelativeNozzlePosition(cTraySpacing) / 1000.0;
					DrawTraySpacingNozzles(num2, aSection.GetInternalVars(), cTraySpacing);
					if (mdlSulcolGlobals.gProject.Column.SketchParams.select_descr.RawValue)
					{
						switch (cTraySpacing.StreamType)
						{
						case CTraySpacing.eStreamType.stFeedLiquid:
							arrow(x, num2, -5.0 * column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", noozleDescription.Name, "rein", aSection.GetInternalVars());
							break;
						case CTraySpacing.eStreamType.stDrawOffLiquid:
							arrow(x, num2, -5.0 * column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", noozleDescription.Name, "raus", aSection.GetInternalVars());
							break;
						case CTraySpacing.eStreamType.stDrawOffGas:
							arrow(x2, num2, 5.0 * column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", noozleDescription.Name, "raus", aSection.GetInternalVars());
							break;
						case CTraySpacing.eStreamType.stFeedGas:
							arrow(x2, num2, 5.0 * column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", noozleDescription.Name, "rein", aSection.GetInternalVars());
							break;
						}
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

		private void DoColumnDescription()
		{
			string text = string.Empty;
			CInternalVars cInternalVars = new CInternalVars();
			CColumn column = mdlSulcolGlobals.gProject.Column;
			if (column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0) != null)
			{
				cInternalVars.Init(mdlSulcolGlobals.gProject.SectionController.Last);
				arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx, mdlSulcolGlobals.gProject.Column.SketchParams.strty - cInternalVars.get_hgt_E((short)1), 0.0, -3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy, 30.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0).Name, "raus", cInternalVars);
			}
			checked
			{
				if (column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(mdlSulcolGlobals.gProject.SectionController.sections.Count + 1)) != null)
				{
					cInternalVars.Init(mdlSulcolGlobals.gProject.SectionController.Last);
					arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx, cInternalVars.get_posy_E((short)16) + cInternalVars.get_hgt_E((short)16), 0.0, 5.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 30.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(cInternalVars.maxsec + 1)).Name, "raus", cInternalVars);
				}
				CSection aSection;
				for (short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					aSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num];
					cInternalVars.Init(aSection);
					if (column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, cInternalVars.sec) != null)
					{
						arrow(cInternalVars.get_posx_E_arr((short)2), cInternalVars.get_posy_E_arr((short)2), -15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, cInternalVars.sec).Name, "rein", cInternalVars);
					}
					if (cInternalVars.GetSection().SectionType == CSection.eSectionType.stTRAY)
					{
						if (cInternalVars.GetSection().TrayGeometryData.HasManhole.RawValue)
						{
							DoColumnDescriptionManhole(cInternalVars, column);
						}
					}
					else
					{
						DoColumnDescriptionManhole(cInternalVars, column);
					}
					if (column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, cInternalVars.sec) != null)
					{
						arrow(cInternalVars.get_posx_E_arr((short)3), cInternalVars.get_posy_E_arr((short)3), -5.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, cInternalVars.sec).Name, "raus", cInternalVars);
					}
					if (column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, cInternalVars.sec) != null)
					{
						arrow(cInternalVars.get_posx_E_arr((short)6), cInternalVars.get_posy_E_arr((short)6), -10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, cInternalVars.sec).Name, "raus", cInternalVars);
					}
					if (column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, cInternalVars.sec) != null)
					{
						arrow(cInternalVars.get_posx_E_arr((short)7), cInternalVars.get_posy_E_arr((short)7), -5.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, cInternalVars.sec).Name, "rein", cInternalVars);
					}
					switch (cInternalVars.vt_txt_f)
					{
					case "VRZ":
					case "VRGS":
					case "VRD":
					{
						string name = column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, cInternalVars.sec).Name;
						arrow(cInternalVars.get_posx_E_arr((short)13), cInternalVars.get_posy_E_arr((short)13), -5.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Feed", name, "rein", cInternalVars);
						break;
					}
					default:
						if (column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, cInternalVars.sec) != null)
						{
							double num2 = 0.0;
							if ((cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12) + 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy >= cInternalVars.get_posy_E_arr((short)13)) & !((Operators.CompareString(cInternalVars.vt_txt_f, "VST", TextCompare: false) == 0) & (cInternalVars.sec != 1)))
							{
								find_posy_beschr(cInternalVars.get_posy_E((short)12) + cInternalVars.get_hgt_E((short)12) + 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy, cInternalVars.get_posy_E_arr((short)13), num2);
							}
							arrow(cInternalVars.get_posx_E_arr((short)13), cInternalVars.get_posy_E_arr((short)13), -5.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, (0.0 - num2) / 2.0, num2, "Feed", column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, cInternalVars.sec).Name, "rein", cInternalVars);
						}
						break;
					}
					if (cInternalVars.get_hgt_E((short)6) != 0.0)
					{
						arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diam / 2.0, cInternalVars.get_posy_E((short)6) + cInternalVars.get_hgt_E((short)6) / 2.0, 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Collector", cInternalVars.sm_txt_f, "rein", cInternalVars);
					}
					if ((cInternalVars.get_hgt_E((short)9) != 0.0) & (cInternalVars.GetSection().SectionType == CSection.eSectionType.stPacking))
					{
						arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diam / 2.0, cInternalVars.get_posy_E((short)9) + cInternalVars.get_hgt_E((short)9) / 2.0, 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 12.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, "Grid", cInternalVars.rt_txt_f, "rein", cInternalVars);
					}
					unchecked
					{
						switch (cInternalVars.GetSection().SectionType)
						{
						case CSection.eSectionType.stPacking:
							if (cInternalVars.get_hgt_E((short)10) != 0.0)
							{
								PackingType packingType = mdlPackingCalc.Packtxt2PackObject(cInternalVars.packtype_txtf);
								if (packingType != null)
								{
									text = packingType.SimplyfiedType;
								}
								string art = text;
								double y = ((!cInternalVars.pa_totalview) ? (cInternalVars.get_posy_E((short)10) + 10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy) : (cInternalVars.get_posy_E((short)10) + cInternalVars.get_hgt_E((short)10) / 2.0));
								arrow(aText: "Bed " + Conversions.ToString((int)((Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("Printorder").Value, mdlSulcolGlobals.Printorder.optPrintorderDescending.ToString(), TextCompare: false) == 0) ? checked((short)((short)unchecked(cInternalVars.maxsec - cInternalVars.sec) + 1)) : cInternalVars.sec)), X1: mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diam / 2.0, y1: y, x2_st: -15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, y2_st: 0.0, x3_st: 0.0, y3_st: 0.0, Art: "Bed " + Conversions.ToString((int)cInternalVars.sec), current: "rein", iv: cInternalVars);
								string text2 = cInternalVars.packtype_txtf;
								short num3 = numberOfPackingElements(cInternalVars);
								if (num3 != -1)
								{
									text2 = text2 + " (" + Conversions.ToString((int)num3) + ")";
								}
								arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diam / 2.0, y, mdlSulcolGlobals.gProject.Column.SketchParams.pack_label_offset * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, art, text2, "rein", cInternalVars);
							}
							break;
						case CSection.eSectionType.stTRAY:
						{
							double y = cInternalVars.get_posy_E((short)10) + cInternalVars.get_hgt_E((short)10) / 2.0;
							arrow(aText: "Sec. " + Conversions.ToString((int)((Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("Printorder").Value, mdlSulcolGlobals.Printorder.optPrintorderDescending.ToString(), TextCompare: false) == 0) ? checked((short)((short)unchecked(cInternalVars.maxsec - cInternalVars.sec) + 1)) : cInternalVars.sec)), X1: mdlSulcolGlobals.gProject.Column.SketchParams.strtx - cInternalVars.diam / 2.0, y1: y, x2_st: -15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, y2_st: 0.0, x3_st: 0.0, y3_st: 0.0, Art: "Sec. " + Conversions.ToString((int)cInternalVars.sec), current: "rein", iv: cInternalVars);
							arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diam / 2.0, y, mdlSulcolGlobals.gProject.Column.SketchParams.pack_label_offset * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Tray", cInternalVars.GetSection().TrayGeometryData.NumberOfTrays.ValueAsString + " " + cInternalVars.GetSection().TrayGeometryData.TrayType.ValueAsString + " (" + cInternalVars.GetSection().TrayGeometryData.NumberOfPasses.ValueAsString + ") TS: " + cInternalVars.GetSection().TrayGeometryData.TraySpacing.ValueAsString, "rein", cInternalVars);
							break;
						}
						}
						if ((cInternalVars.get_hgt_E((short)12) != 0.0) & (Operators.CompareString(cInternalVars.vt_txt_f, "NONE", TextCompare: false) != 0))
						{
							arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diam / 2.0, cInternalVars.get_posy_E_arr((short)12), 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, -3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy, 12.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, "Distributor", cInternalVars.vt_txt_f, "rein", cInternalVars);
						}
					}
				}
				aSection = null;
				column = null;
				cInternalVars = null;
			}
		}

		private void DoColumnDescriptionManhole(CInternalVars iv, CColumn aColumn)
		{
			if (aColumn.GetManholeDescription(iv.sec) != null && aColumn.GetManholeDescription(iv.sec).Visible)
			{
				arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0 + 0.45, iv.get_posy_E((short)14) + iv.mannl_diam_f / 2000.0, 10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Mannloch", aColumn.GetManholeDescription(iv.sec).Name, "rein", iv);
			}
		}

		private void DescribeElement(string aDescription, double aPosY, double aHeight)
		{
			mCanvas.CurrentX = (float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx;
			mCanvas.CurrentY = (float)(aPosY + aHeight / 2.0 + 1.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy);
			mCanvas.Print(aDescription);
		}

		private void NumberTrays()
		{
			short num;
			int num2;
			if (mdlSulcolGlobals.gProject.Column.SketchParams.reverseTrayNumbers.RawValue)
			{
				num = 1;
				num2 = -1;
			}
			else
			{
				num = mdlSulcolGlobals.gProject.SectionController.GetMaxTrayNumber();
				num2 = 1;
			}
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.Trays.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					double aPosY = cSection.SketchInfo.PosY + cSection.SketchInfo.Height + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
					WriteTrayNumber(aPosY, Conversions.ToString((int)num), cSection);
					checked
					{
						num = (short)Math.Round((double)num - (double)num2 * cSection.TrayGeometryData.NumberOfTrays.get_RawValue(mdlSulcolGlobals.UnitType.US));
						aPosY = cSection.SketchInfo.PosY + 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
						WriteTrayNumber(aPosY, Conversions.ToString(num + num2), cSection);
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

		private void ShowNozzleTable()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			mNozzleTableForm.Init("Nozzle table", new string[4] { "Nozzle", "Diam", "Remark", "Position" }, new string[4] { "String", "String", "String", "String" });
			CInternalVars cInternalVars = new CInternalVars();
			mNozzleTableForm.BeginAddData();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.nozzles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IColumnElement columnElement = (IColumnElement)enumerator.Current;
					IColumnElement columnElement2 = columnElement;
					CNozzle cNozzle = (CNozzle)columnElement;
					short aEditableMask = (short)((cNozzle.NozzleType != mdlSketch.NozzleType.ntGasFeed) ? ((!((columnElement2.SectionNumber > 1) & (cNozzle.NozzleType == mdlSketch.NozzleType.ntDistributorLiquidFeed))) ? ((cNozzle.NozzleType != 0) ? ((!((columnElement2.SectionNumber > 0) & (columnElement2.SectionNumber <= mdlSulcolGlobals.gProject.SectionController.sections.Count) & ((cNozzle.NozzleType == mdlSketch.NozzleType.ntGasDrawoff) | (cNozzle.NozzleType == mdlSketch.NozzleType.ntLiquidDrawoff)))) ? 7 : 5) : 5) : 5) : 13);
					mNozzleTableForm.AddRow(new object[4] { columnElement2.Name, columnElement2.Size, columnElement2.Remark, columnElement2.Position }, aEditableMask);
					columnElement2 = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mNozzleTableForm.EndAddData();
			column = null;
			mNozzleTableForm.Visible = true;
		}

		private void ShowManholeTable()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			mManholeTableForm.Init("Manhole table", new string[5] { "Name", "Diameter", "Label", "Position", "Visible" }, new string[5] { "String", "String", "String", "String", "Boolean" }, aEditable: true);
			CInternalVars cInternalVars = new CInternalVars();
			mManholeTableForm.BeginAddData();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.Manholes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IColumnElement columnElement = (IColumnElement)enumerator.Current;
					IColumnElement columnElement2 = columnElement;
					short aEditableMask = 31;
					mManholeTableForm.AddRow(new object[5] { columnElement2.Name, columnElement2.Size, columnElement2.Remark, columnElement2.Position, columnElement2.Visible }, aEditableMask);
					columnElement2 = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mManholeTableForm.EndAddData();
			column = null;
			mManholeTableForm.Visible = true;
		}

		private void ShowFlangeTable()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			mFlangeTableForm.Init("Flange table", new string[2] { "Name", "Position" }, new string[2] { "String", "String" }, aEditable: true);
			CInternalVars cInternalVars = new CInternalVars();
			mFlangeTableForm.BeginAddData();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.Flanges.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IColumnElement columnElement = (IColumnElement)enumerator.Current;
					IColumnElement columnElement2 = columnElement;
					short aEditableMask = 3;
					mFlangeTableForm.AddRow(new object[2] { columnElement2.Name, columnElement2.Position }, aEditableMask);
					columnElement2 = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mFlangeTableForm.EndAddData();
			column = null;
			mFlangeTableForm.Visible = true;
		}

		private void ShowBedTable()
		{
			mBedTableForm.Init("Column shape", new string[5] { "Name", "Position", "CustPos", "ConePos", "ConeHgt" }, new string[5] { "String", "String", "Boolean", "String", "String" });
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					CSection cSection2 = cSection;
					if ((cSection2.SketchInfo.CustomPosY == 0.0) | !cSection2.SketchInfo.CustomizedPosition)
					{
						cSection2.SketchInfo.CustomPosY = cSection2.SketchInfo.ColHeight;
					}
					if (cSection.IsLast())
					{
						mBedTableForm.AddRow(new object[5]
						{
							"Bed " + Conversions.ToString(cSection2.SectionNumber),
							cSection2.SketchInfo.CustomPosY,
							cSection2.SketchInfo.CustomizedPosition,
							"",
							""
						}, Conversions.ToShort(Operators.OrObject(BedColumns.CustPos, Interaction.IIf(cSection2.SketchInfo.CustomizedPosition, BedColumns.Position, BedColumns.None))));
					}
					else
					{
						mBedTableForm.AddRow(new object[5]
						{
							"Bed " + Conversions.ToString(cSection2.SectionNumber),
							cSection2.SketchInfo.CustomPosY,
							cSection2.SketchInfo.CustomizedPosition,
							cSection2.SectionInternals.ManholeConeSketchInfo.CustomPosY * 1000.0,
							cSection2.SectionInternals.ConicalSegmentSketchInfo.CustomPosY * 1000.0
						}, Conversions.ToShort(Interaction.IIf(cSection2.SketchInfo.CustomizedPosition, BedColumns.Position | BedColumns.CustPos | BedColumns.ConePos | BedColumns.ConeHgt, BedColumns.CustPos | BedColumns.ConePos | BedColumns.ConeHgt)));
					}
					cSection2 = null;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mBedTableForm.Visible = true;
		}

		private void Legende()
		{
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.select_descr.RawValue || !mdlSulcolGlobals.gProject.Column.SketchParams.nozzletab.RawValue)
			{
				return;
			}
			mCanvas.Scale(0f, 30f, 21f, 0f);
			double num = 1.8;
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
			{
				mCanvas.Line(13.8f, 1.9f, 4.2f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			else
			{
				mCanvas.Line(13.8f, 1.9f, 5.7f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			mCanvas.Line(13.8f, 1.9f, 0f, 0.4f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(14.8f, 1.9f, 0f, 0.4f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(15.8f, 1.9f, 0f, 0.4f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(18f, 1.9f, 0f, 0.4f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
			{
				mCanvas.Line(19.5f, 1.9f, 0f, 0.4f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			double abst_r_y = 2.3;
			CColumn column = mdlSulcolGlobals.gProject.Column;
			IEnumerator enumerator = default(IEnumerator);
			IColumnElement columnElement;
			try
			{
				enumerator = column.Manholes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					columnElement = (IColumnElement)enumerator.Current;
					if (columnElement.Visible)
					{
						IColumnElement columnElement2 = columnElement;
						num += 0.5;
						mCanvas.PSet(13.95f, (float)num, Color.White);
						E_Beschriftung(columnElement2.Name + " :");
						mCanvas.PSet(14.9f, (float)num, Color.White);
						DrawDimensioning(columnElement2.Size);
						mCanvas.PSet(15.95f, (float)num, Color.White);
						E_Beschriftung(columnElement2.Remark);
						if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
						{
							mCanvas.PSet(18.1f, (float)num, Color.White);
							DrawDimensioning(columnElement2.Position);
						}
						columnElement2 = null;
						next_zeile(ref abst_r_y);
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
			IEnumerator enumerator2 = default(IEnumerator);
			IColumnElement columnElement3;
			try
			{
				enumerator2 = column.nozzles.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					columnElement3 = (IColumnElement)enumerator2.Current;
					num += 0.5;
					AddNozzleToLegende(num, columnElement3);
					if (!columnElement3.Equals(RuntimeHelpers.GetObjectValue(column.nozzles[column.nozzles.Count])))
					{
						next_zeile(ref abst_r_y);
					}
				}
			}
			finally
			{
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
			{
				mCanvas.Line(13.8f, (float)abst_r_y, 4.2f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			else
			{
				mCanvas.Line(13.8f, (float)abst_r_y, 5.7f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			abst_r_y += 0.45;
			mCanvas.PSet(13.85f, (float)abst_r_y, Color.White);
			E_Beschriftung("Nozzle");
			mCanvas.PSet(15f, (float)abst_r_y, Color.White);
			E_Beschriftung("Size");
			mCanvas.PSet(16.3f, (float)abst_r_y, Color.White);
			E_Beschriftung("Remarks");
			mCanvas.PSet(18.15f, (float)abst_r_y, Color.White);
			if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
			{
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					E_Beschriftung("Position");
				}
				else
				{
					E_Beschriftung("Pos.[mm]");
				}
			}
			column = null;
			columnElement = null;
			columnElement3 = null;
		}

		private void AddNozzleToLegende(double aAbst_Y, IColumnElement aNozzle)
		{
			mCanvas.PSet(13.95f, (float)aAbst_Y, Color.White);
			E_Beschriftung(aNozzle.Name + " :");
			mCanvas.PSet(14.9f, (float)aAbst_Y, Color.White);
			DrawDimensioning(aNozzle.Size);
			mCanvas.PSet(15.95f, (float)aAbst_Y, Color.White);
			E_Beschriftung(aNozzle.Remark);
			mCanvas.PSet(18.1f, (float)aAbst_Y, Color.White);
			if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue & (aNozzle.Position.SI != 0.0))
			{
				DrawDimensioning(aNozzle.Position);
			}
		}

		private void DrawDistributorNozzle(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			double posY = default(double);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double aNozzleDiam = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						posY = iv.get_posy_E((short)13);
						goto IL_000c;
					case 287:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_000c;
								case 3:
									goto IL_0018;
								case 4:
									goto IL_0031;
								case 6:
								case 8:
									goto IL_0057;
								case 10:
								case 11:
									goto IL_006f;
								case 13:
								case 14:
									goto end_IL_0000_2;
								case 17:
									num = 17;
									modErrorHandling.ErrorHandler("frmSketch.liquidinlet");
									goto case 18;
								case 18:
									num = 18;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 5:
								case 9:
								case 12:
								case 15:
								case 16:
								case 19:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0057:
						num = 8;
						DrawCollectorNozzle(num5, num5, posY, aNozzleDiam, iv);
						goto end_IL_0000_3;
						IL_000c:
						num = 2;
						num5 = iv.get_posx_E((short)13);
						goto IL_0018;
						IL_0018:
						num = 3;
						aNozzleDiam = iv.PrevSec().liqfeed_diam_f / 1000.0;
						goto IL_0031;
						IL_0031:
						num = 4;
						switch (iv.PrevSec().liqfeed_index_f)
						{
						case 1:
							break;
						case 2:
							goto IL_006f;
						case 3:
							goto end_IL_0000_2;
						default:
							goto end_IL_0000_3;
						}
						goto IL_0057;
						IL_006f:
						num = 11;
						DrawDistributorLiquidInlet(num5, posY, aNozzleDiam, iv);
						goto end_IL_0000_3;
						end_IL_0000_2:
						break;
					}
					num = 14;
					DrawSKCollectorLiquidInlet(num5, num5, posY, aNozzleDiam, iv);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 287;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void DrawSKCollectorLiquidInlet(double posx1, double posx2, double PosY, double aNozzleDiam, CInternalVars iv)
		{
			if (aNozzleDiam == 0.0)
			{
				return;
			}
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(iv.diam);
			short vt_index_f = iv.vt_index_f;
			bool flag = default(bool);
			if (vt_index_f == 13 || vt_index_f == 14 || vt_index_f == 15 || vt_index_f == 35)
			{
				flag = true;
			}
			switch (iv.sm_txt_f)
			{
			case "SK":
			case "SKT":
			case "SGO":
			case "SGP":
				flag = true;
				break;
			}
			if (flag)
			{
				DrawNozzle(posx1, posx2, PosY, aNozzleDiam, nozzleLength, iv);
				double num;
				if (posx1 > posx2)
				{
					num = 2.0 * (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - posx1);
					mCanvas.Line((float)posx1, (float)PosY, (float)(num - aNozzleDiam), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				}
				else
				{
					num = 2.0 * (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - posx2);
					mCanvas.Line((float)posx1, (float)PosY, (float)posx2, (float)PosY);
					mCanvas.Line(0f, 0f, (float)(num - aNozzleDiam), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				mCanvas.Circle(0f, (float)(aNozzleDiam / 2.0), (float)(aNozzleDiam / 2.0), aCenterIsRelativeToCurrentLoc: true);
				mCanvas.Circle((float)(0.0 - num + 2.0 * aNozzleDiam), 0f, (float)(aNozzleDiam / 2.0), aCenterIsRelativeToCurrentLoc: true);
				mCanvas.Line((float)(num - 2.0 * aNozzleDiam), (float)(aNozzleDiam / 2.0), (float)posx2, (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
				mCanvas.LineDashed((float)((posx1 + posx2) / 2.0 - nozzleLength - aNozzleDiam), (float)(PosY + aNozzleDiam / 2.0), (float)(2.0 * aNozzleDiam + nozzleLength + num), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private void manhole(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf | iv.mixbed_f)
						{
							goto end_IL_0000;
						}
						goto IL_0028;
					case 943:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_0028;
								case 5:
									goto IL_0039;
								case 7:
								case 8:
								case 9:
									goto IL_0058;
								case 10:
									goto IL_0065;
								case 11:
									goto IL_0072;
								case 12:
									goto IL_0087;
								case 13:
									goto IL_009a;
								case 14:
									goto IL_00b8;
								case 15:
									goto IL_00db;
								case 16:
									goto IL_00ed;
								case 17:
									goto IL_0120;
								case 18:
								case 19:
									goto IL_0158;
								case 20:
									goto IL_017e;
								case 21:
									goto IL_01b0;
								case 22:
									goto IL_01d6;
								case 23:
									goto IL_0232;
								case 25:
									goto IL_028e;
								case 26:
									goto IL_0292;
								case 29:
									goto IL_02ba;
								case 30:
									goto end_IL_0000_3;
								case 33:
									num = 33;
									modErrorHandling.ErrorHandler("frmSketch.mannloch");
									goto case 34;
								case 34:
									num = 34;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 6:
								case 24:
								case 27:
								case 28:
								case 31:
								case 32:
								case 35:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_02ba:
						num = 29;
						break;
						IL_0028:
						num = 4;
						if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
						{
							goto IL_0039;
						}
						goto IL_0058;
						IL_0039:
						num = 5;
						if (!iv.GetSection().TrayGeometryData.HasManhole.RawValue)
						{
							goto end_IL_0000;
						}
						goto IL_0058;
						IL_0058:
						num = 9;
						num5 = iv.get_posy_E((short)14);
						goto IL_0065;
						IL_0065:
						num = 10;
						num6 = iv.get_posx_E((short)14);
						goto IL_0072;
						IL_0072:
						num = 11;
						num7 = iv.mannl_diam_f / 1000.0;
						goto IL_0087;
						IL_0087:
						num = 12;
						mCanvas.PSet((float)num6, (float)num5);
						goto IL_009a;
						IL_009a:
						num = 13;
						if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec) != null)
						{
							goto IL_00b8;
						}
						goto IL_02ba;
						IL_00b8:
						num = 14;
						if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(iv.sec).Visible)
						{
							goto IL_00db;
						}
						goto IL_028e;
						IL_00db:
						num = 15;
						if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
						{
							goto IL_00ed;
						}
						goto IL_0158;
						IL_00ed:
						num = 16;
						mCanvas.Line(0f, 0f, 0f, (float)((0.0 - iv.h_HK_vtf) / 1000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_0120;
						IL_0120:
						num = 17;
						mCanvas.PSet(mCanvas.CurrentX, (float)((double)mCanvas.CurrentY + iv.h_HK_vtf / 1000.0));
						goto IL_0158;
						IL_0158:
						num = 19;
						mCanvas.Line(0f, 0f, 0.3f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_017e;
						IL_017e:
						num = 20;
						mCanvas.Line(0f, -0.1f, 0.1f, (float)(num7 + 0.2), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_01b0;
						IL_01b0:
						num = 21;
						mCanvas.Line(-0.1f, -0.1f, -0.3f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_01d6;
						IL_01d6:
						num = 22;
						mCanvas.Circle(0f, (float)((0.0 - num7) / 2.0), (float)(num7 / 4.0 / (0.7 / mdlSulcolGlobals.gProject.Column.SketchParams.scx_scale)), aCenterIsRelativeToCurrentLoc: true, (float)Math.PI / 2f, 4.712389f, 2f);
						goto IL_0232;
						IL_0232:
						num = 23;
						mCanvas.LineDashed((float)((0.0 - num7) / 4.0 - 0.1), 0f, (float)(num7 / 4.0 + 0.1 + 0.5), 0f, Color.Red, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto end_IL_0000;
						IL_028e:
						num = 25;
						goto IL_0292;
						IL_0292:
						num = 26;
						mCanvas.Line(0f, 0f, 0f, (float)num7, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto end_IL_0000;
						end_IL_0000_3:
						break;
					}
					num = 30;
					mCanvas.Line(0f, 0f, 0f, (float)num7, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 943;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void DrawAndDescribeAdditionalManholes()
		{
			if (!mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
			{
				return;
			}
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.GetAdditionalManholes().GetEnumerator();
				while (enumerator.MoveNext())
				{
					IColumnElement columnElement = (IColumnElement)enumerator.Current;
					if (columnElement.Visible)
					{
						DrawAndDescribeManhole(columnElement);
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

		private void DrawAndDescribeManhole(IColumnElement aManhole)
		{
			CInternalVars cInternalVars = null;
			double num = aManhole.Position.SI / 1000.0 + mdlSulcolGlobals.gProject.Column.SketchParams.strty;
			double num2 = aManhole.Size.SI / 1000.0;
			IEnumerator enumerator = default(IEnumerator);
			double diamf = default(double);
			double num3 = default(double);
			CSection cSection;
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cSection = (CSection)enumerator.Current;
					cInternalVars = cSection.GetInternalVars();
					diamf = cInternalVars.diamf;
					if (cSection.isFirst() & (num <= cInternalVars.get_posy_E((short)16)) & (num >= cInternalVars.get_posy_E((short)20)))
					{
						num3 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diamf / 2.0;
						break;
					}
					if (cSection.IsLast() & (num <= cInternalVars.PrevSec().get_posy_E((short)20)))
					{
						num3 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diamf / 2.0;
						break;
					}
					if ((num <= cInternalVars.PrevSec().get_posy_E((short)20)) & (num >= cInternalVars.get_posy_E((short)20)))
					{
						num3 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + cInternalVars.diamf / 2.0;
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
			mCanvas.PSet((float)num3, (float)(num - num2 / 2.0));
			mCanvas.Line(0f, 0f, 0.3f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.1f, 0.1f, (float)(num2 + 0.2), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(-0.1f, -0.1f, -0.3f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.DrawStyle = DashStyle.Solid;
			if (mdlSulcolGlobals.gProject.Column.SketchParams.select_descr.RawValue)
			{
				arrow(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + diamf / 2.0 + 0.45, num + num2 / 2000.0, 10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, 0.0, 0.0, 0.0, "Mannloch", aManhole.Name, "rein", cInternalVars);
			}
			cSection = null;
			cInternalVars = null;
		}

		private bool DoReset()
		{
			CSketchParams sketchParams = mdlSulcolGlobals.gProject.Column.SketchParams;
			sketchParams.scx_scale = 0.0;
			sketchParams.scy_scale = 0.0;
			sketchParams.strtx = 0.0;
			sketchParams.strty = 0.0;
			sketchParams.scx = 0.0;
			sketchParams.scy = 0.0;
			sketchParams = null;
			mdlInternalsCalc.CalculateAllPositionAndHeights();
			zeichnen();
			return true;
		}

		private void find_posy_beschr(double posy_bm, double posy_beschr, double stepy_bschr)
		{
			stepy_bschr = 0.0;
			while (!(posy_beschr + stepy_bschr > posy_bm))
			{
				stepy_bschr += 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
			}
		}

		private double arccosDeg(double X)
		{
			return 180.0 / Math.PI * Math.Acos(X);
		}

		private double arcsinDeg(double X)
		{
			return 180.0 / Math.PI * Math.Asin(X);
		}

		private void arrow(double X1, double y1, double x2_st, double y2_st, double x3_st, double y3_st, string Art, string aText, string current, CInternalVars iv)
		{
			mCanvas.Line((float)X1, (float)y1, (float)x2_st, (float)y2_st, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)x3_st, (float)y3_st, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			if (Operators.CompareString(current, "rein", TextCompare: false) == 0)
			{
				if (x2_st > 0.0 && y2_st == 0.0)
				{
					mCanvas.Line((float)X1, (float)y1, (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)(-1.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (x2_st < 0.0 && y2_st == 0.0)
				{
					mCanvas.Line((float)X1, (float)y1, (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)(-1.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (x2_st == 0.0 && y2_st < 0.0)
				{
					mCanvas.Line((float)X1, (float)y1, (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(0.0 - mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (x2_st == 0.0 && y2_st > 0.0)
				{
					mCanvas.Line((float)X1, (float)y1, (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(0.0 - mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else
				{
					double num2 = default(double);
					double num3 = default(double);
					if (x2_st > 0.0 && y2_st > 0.0)
					{
						double num = arccosDeg(x2_st / Math.Sqrt(Math.Pow(x2_st, 2.0) + Math.Pow(y2_st, 2.0))) - 90.0;
						num = Math.Sqrt(Math.Pow(num, 2.0));
						num2 = Math.Sin(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
						num3 = -1.0 * Math.Cos(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					}
					else if (x2_st > 0.0 && y2_st < 0.0)
					{
						double num = arcsinDeg(y2_st / Math.Sqrt(Math.Pow(x2_st, 2.0) + Math.Pow(y2_st, 2.0))) + 90.0;
						num = Math.Sqrt(Math.Pow(num, 2.0));
						num2 = Math.Sin(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
						num3 = Math.Cos(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					}
					else if (x2_st < 0.0 && y2_st > 0.0)
					{
						double num = arccosDeg(x2_st / Math.Sqrt(Math.Pow(x2_st, 2.0) + Math.Pow(y2_st, 2.0))) - 90.0;
						num = Math.Sqrt(Math.Pow(num, 2.0));
						num2 = -1.0 * Math.Sin(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
						num3 = -1.0 * Math.Cos(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					}
					else if (x2_st < 0.0 && y2_st < 0.0)
					{
						double num = arccosDeg(x2_st / Math.Sqrt(Math.Pow(x2_st, 2.0) + Math.Pow(y2_st, 2.0))) - 180.0;
						num = Math.Sqrt(Math.Pow(num, 2.0));
						num2 = -1.0 * Math.Sin(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
						num3 = Math.Cos(num * Math.PI / 180.0) * 0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					}
					double num4 = 1.0 / (Math.Sqrt(Math.Pow(x2_st, 2.0) + Math.Pow(y2_st, 2.0)) / (2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx));
					double num5 = x2_st * num4 + X1 + num3;
					double num6 = y2_st * num4 + y1 + num2;
					double num7 = x2_st * num4 + X1 - num3;
					double num8 = y2_st * num4 + y1 - num2;
					mCanvas.Line((float)X1, (float)y1, (float)num5, (float)num6);
					mCanvas.Line((float)X1, (float)y1, (float)num7, (float)num8);
				}
			}
			else if (Operators.CompareString(current, "raus", TextCompare: false) == 0)
			{
				if (x3_st > 0.0 || x2_st > 0.0)
				{
					mCanvas.Line((float)(X1 + x2_st + x3_st), (float)(y1 + y2_st + y3_st), (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)(0.0 - mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (x3_st < 0.0 || x2_st < 0.0)
				{
					mCanvas.Line((float)(X1 + x2_st + x3_st), (float)(y1 + y2_st + y3_st), (float)(2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)(0.0 - mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(-2.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(0.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
			}
			double stepx_circ = default(double);
			double stepy_circ = default(double);
			double stepx_beschr = default(double);
			double stepy_beschr = default(double);
			double r_circ = default(double);
			switch (Art)
			{
			case "Feed":
			case "Mannloch":
				pos_Beschriftung(Art, aText, x2_st, y2_st, x3_st, y3_st, ref stepx_circ, ref stepy_circ, ref stepx_beschr, ref stepy_beschr, ref r_circ);
				mCanvas.PSet((float)(X1 + x2_st + x3_st), (float)(y1 + y2_st + y3_st), Color.White);
				mCanvas.Circle((float)stepx_circ, (float)stepy_circ, (float)r_circ, aCenterIsRelativeToCurrentLoc: true);
				mCanvas.PSet((float)(X1 + x2_st + x3_st + stepx_beschr), (float)(y1 + y2_st + y3_st + stepy_beschr), Color.White);
				mCanvas.Print(aText);
				return;
			case "Reserve hgt":
				if (y2_st < 0.0)
				{
					mCanvas.PSet((float)(X1 + 2.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(y1 + y2_st / 2.0 + mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
					E_Beschriftung(aText);
				}
				return;
			}
			string aText2 = Art;
			if (mdlSulcolGlobals.gProject.Column.SketchParams.descr_intern.RawValue)
			{
				aText2 = aText;
			}
			pos_Beschriftung(Art, aText2, x2_st, y2_st, x3_st, y3_st, ref stepx_circ, ref stepy_circ, ref stepx_beschr, ref stepy_beschr, ref r_circ);
			mCanvas.PSet((float)(X1 + x2_st + x3_st + stepx_beschr), (float)(y1 + y2_st + y3_st + stepy_beschr), Color.White);
			E_Beschriftung(aText2);
			switch (Art)
			{
			case "Grid":
				return;
			case "Distributor":
				return;
			case "Collector":
				return;
			}
			if (Operators.CompareString(Art, "Bed " + Conversions.ToString((int)iv.sec), TextCompare: false) != 0 && Operators.CompareString(Art, "Sec. " + Conversions.ToString((int)iv.sec), TextCompare: false) != 0)
			{
				mCanvas.PSet((float)(X1 + x2_st + x3_st + stepx_beschr), (float)(y1 + y2_st + y3_st + stepy_beschr - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
				aText2 = ((mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US) ? ("ID " + mass_mm2ft(iv.diam * 1000.0)) : ("ID " + Conversions.ToString(Conversions.ToDouble(Strings.Format(iv.diamf, "#0.0##")) * 1000.0) + " mm"));
				double num9 = pack_toleranz(iv);
				if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					num9 = Conversions.ToDouble(Strings.Format(mass_mm2inch(num9), "#0.00"));
				}
				E_Beschriftung(aText2 + "  ± " + Conversions.ToString(num9));
			}
		}

		private void DrawGasDrawoff(CInternalVars iv, double aPosX = 0.0, double aPosY = 0.0, double aNozzleDiam = 0.0, string aDrawOffType = "", bool aIsTraySpacing = false, string aPosition = "right")
		{
			if (!aIsTraySpacing && (iv.NextSec().mixbed_f | (Operators.CompareString(iv.gasdroff_type_f, "NONE", TextCompare: false) == 0)))
			{
				return;
			}
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double num = ((aPosX != 0.0) ? aPosX : iv.get_posx_E((short)3));
			double num2 = ((aPosY != 0.0) ? aPosY : iv.get_posy_E((short)3));
			double num3 = ((aNozzleDiam != 0.0) ? aNozzleDiam : (iv.gasdroff_diam_f / 1000.0));
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(iv.diam);
			string text = ((Operators.CompareString(aDrawOffType, "", TextCompare: false) == 0) ? iv.gasdroff_type_f : aDrawOffType);
			mCanvas.Line((float)num, (float)(num2 + iv.drawoff_abst_E_G), (float)((double)multipleFaktor * (0.0 - nozzleLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(num3 + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * nozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			checked
			{
				switch (text)
				{
				case "Type1":
				case "GOS":
				case "GO":
					mCanvas.Line(0f, (float)(0.0 - num3), (float)((double)multipleFaktor * (iv.diam_alt / 2.0 - num3)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (2.0 * num3)), (float)num3, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * ((0.0 - iv.diam_alt) / 2.0 - num3)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.LineDashed((float)(num - (double)multipleFaktor * (1.5 * nozzleLength)), (float)(num2 + iv.drawoff_abst_E_G + 0.5 * num3), (float)((double)multipleFaktor * (1.5 * nozzleLength + iv.diam_alt / 2.0 - num3)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					break;
				case "Type2":
				case "GOD":
				case "GOG":
				{
					mCanvas.Line(0f, (float)(0.25 * num3), (float)((double)multipleFaktor * iv.diam_alt), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, (float)(-1.5 * num3), (float)((double)multipleFaktor * (0.0 - iv.diam_alt)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)((double)multipleFaktor * (0.1 * iv.diam_alt)), 0f, 0f, (float)(1.5 * num3), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					short num4 = 1;
					do
					{
						mCanvas.Line((float)((double)multipleFaktor * (0.1 * iv.diam_alt)), (float)(-1.5 * num3), 0f, (float)(1.5 * num3), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						num4 = (short)unchecked(num4 + 1);
					}
					while (num4 <= 8);
					mCanvas.LineDashed((float)(num - (double)multipleFaktor * (1.5 * nozzleLength)), (float)(num2 + iv.drawoff_abst_E_G + num3 / 2.0), (float)((double)multipleFaktor * (1.5 * nozzleLength + 0.1 * iv.diam_alt)), 0f, Color.Red);
					break;
				}
				}
			}
		}

		private void DrawLineRegardingElements(double aBeginPosX, double aEndPosX, double aPosY)
		{
			mCanvas.Line((float)aBeginPosX, (float)aPosY, (float)aEndPosX, (float)aPosY);
		}

		private double GetPosXOfVerticalLine(double aPosX, double aPosY, bool aDraw)
		{
			string direc_object = mdlSulcolGlobals.gProject.Column.SketchParams.direc_object;
			double result;
			double num;
			if (Operators.CompareString(direc_object, "printer", TextCompare: false) == 0)
			{
				if (mCanvas.Point((float)aPosX, (float)aPosY) == Color.Lime)
				{
					result = aPosX;
					goto IL_00e7;
				}
			}
			else
			{
				num = 0f - mCanvas.ScaleFactorY();
				double num2 = 0.0 - num;
				double num3 = 2.0 * num;
				double limit = num;
				double num4 = num2;
				while (ObjectFlowControl.ForLoopControl.ForNextCheckR8(num4, limit, num3))
				{
					if (!(mCanvas.Point((float)aPosX, (float)(aPosY + num4)) == Color.Black))
					{
						num4 += num3;
						continue;
					}
					goto IL_0089;
				}
			}
			result = 0.0;
			goto IL_00e7;
			IL_0089:
			result = ((!aDraw) ? (aPosX + num) : aPosX);
			if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "pictout", TextCompare: false) == 0)
			{
				mCanvas.PSet((float)aPosX, (float)aPosY, Color.Lime);
			}
			goto IL_00e7;
			IL_00e7:
			return result;
		}

		private void Supply(short supply_value)
		{
			if (Math.Abs(supply_value) == 1 && Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0)
			{
				mCanvas.DrawWidth = 1.5f;
			}
			else
			{
				mCanvas.DrawWidth = 1f;
			}
		}

		private void träger_slmt(double posx_tr, double posy_tr, CInternalVars iv)
		{
			mCanvas.Line((float)(posx_tr + iv.rt_b_T_sk / 2.0), (float)posy_tr, 0f, (float)iv.rt_s_T_sk, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((0.0 - (iv.rt_b_T_sk - iv.rt_s_T_sk)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(iv.rt_ht_T_sk - 2.0 * iv.rt_s_T_sk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((iv.rt_b_T_sk - iv.rt_s_T_sk) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)iv.rt_s_T_sk, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)(0.0 - iv.rt_b_T_sk), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.rt_s_T_sk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((iv.rt_b_T_sk - iv.rt_s_T_sk) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.rt_ht_T_sk - 2.0 * iv.rt_s_T_sk)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((0.0 - (iv.rt_b_T_sk - iv.rt_s_T_sk)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.rt_s_T_sk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
		}

		private void zeichneZikZak(double X, double w, double Y, double h, double zw, double spacing = 0.0)
		{
			checked
			{
				short num = (short)Math.Round(Conversion.Int(w / zw));
				double num2 = (w - (double)num * zw) / 2.0;
				double num3 = ((spacing == 0.0) ? 0.0 : (zw / 8.0));
				mCanvas.PSet((float)(X + num2), (float)Y, Color.White);
				short num4 = num;
				for (short num5 = 1; num5 <= num4; num5 = (short)unchecked(num5 + 1))
				{
					mCanvas.Line((float)num3, 0f, (float)((zw - 2.0 * num3) / 2.0), (float)h, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)((zw - 2.0 * num3) / 2.0), (float)(0.0 - h), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.PSet((float)((double)mCanvas.CurrentX + num3), mCanvas.CurrentY, Color.White);
				}
			}
		}

		private void frmSketch_Disposed(object sender, EventArgs e)
		{
			DisposeGuiElements();
			mdlSulcolGlobals.UnitTypeModel.UnitTypeChanged -= UnitTypeModel_UnitTypeChanged;
		}

		private void frmSketch_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (mNozzleTableForm != null)
			{
				mNozzleTableForm.Close();
			}
			if (mManholeTableForm != null)
			{
				mManholeTableForm.Close();
			}
			if (mFlangeTableForm != null)
			{
				mFlangeTableForm.Close();
			}
			if (mBedTableForm != null)
			{
				mBedTableForm.Close();
			}
			mNozzleTableForm = null;
			mManholeTableForm = null;
			mFlangeTableForm = null;
			mBedTableForm = null;
			mCanvas = null;
			DisposeGuiElements();
		}

		private void DrawGasFeed(CInternalVars iv)
		{
			if (((iv.sec == iv.maxsec) & !mdlSulcolGlobals.gProject.Column.SketchParams.inlet_visible) || (iv.NextSec().mixbed_f | ((Operators.CompareString(iv.gasfeed_type_f, "NONE", TextCompare: false) == 0) & (iv.sec != iv.maxsec))))
			{
				return;
			}
			double num = ((iv.sec != iv.maxsec) ? iv.diam_alt : iv.diam);
			double num2 = iv.get_posx_E((short)2);
			double num3 = iv.get_posy_E((short)2);
			double num4 = iv.DiamG / 1000.0;
			string gasfeed_type_f = iv.gasfeed_type_f;
			if (iv.sec == iv.maxsec)
			{
				gasfeed_type_f = iv.LastSec().gasfeed_type_f;
			}
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(num);
			switch (gasfeed_type_f)
			{
			case "GD":
				mCanvas.PSet((float)num2, (float)(num3 + iv.feed_abst_E_G));
				mCanvas.Line(0f, 0f, (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, -0.025f, -0.02f, (float)(num4 + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0.02f, -0.025f, (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.LineDashed((float)(num2 - 1.5 * nozzleLength), (float)(num3 + iv.feed_abst_E_G + 0.5 * num4), (float)(2.5 * nozzleLength), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				break;
			case "GDP":
			case "GDPH":
				mCanvas.PSet((float)num2, (float)(num3 + iv.feed_abst_E_G));
				mCanvas.Line(0f, 0f, (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, -0.025f, -0.02f, (float)(num4 + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0.02f, -0.025f, (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, (float)(1.0 / 12.0 * num4), (float)(2.0 / 3.0 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(-1.1666666666666667 * num4), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(1.0 / 6.0 * num4), (float)(1.1666666666666667 * num4), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line((float)(-1.0 / 6.0 * num4), (float)(-1.1666666666666667 * num4), (float)(-2.0 / 3.0 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.LineDashed((float)(num2 - 1.5 * nozzleLength), (float)(num3 + iv.feed_abst_E_G + 0.5 * num4), (float)(2.0 * nozzleLength), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				break;
			case "GIO":
				mCanvas.PSet((float)num2, (float)(num3 + iv.feed_abst_E_G));
				mCanvas.Line(0f, 0f, (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, -0.025f, -0.02f, (float)(num4 + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0.02f, -0.025f, (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, (float)(0.0 - num4), (float)(num / 2.0 - num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.5 * num4), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(1.5 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(-0.5 * num4), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(0.3 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)num4, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(-0.5 * num4 - 0.5 * num - 0.3 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.LineDashed((float)(num2 - 1.5 * nozzleLength), (float)(num3 + iv.feed_abst_E_G + 0.5 * num4), (float)(1.5 * nozzleLength + num / 2.0 - num4), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				break;
			case "GIV":
			{
				mCanvas.PSet((float)num2, (float)(num3 + iv.feed_abst_E_G));
				double num5 = mCanvas.CurrentX;
				mCanvas.Line(0f, 0f, (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, -0.025f, -0.02f, (float)(num4 + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0.02f, -0.025f, (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				double num6 = mCanvas.CurrentY;
				mCanvas.PSet((float)num5, (float)num6, Color.White);
				mCanvas.Line(0f, 0f, (float)(num / 8.0 * 7.0), (float)(0.0 - num4), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.PSet((float)num5, (float)num6, Color.White);
				double num7 = 0.25;
				double num8;
				for (num8 = num7; num8 < num / 8.0 * 7.0; num8 += num7)
				{
					mCanvas.PSet((float)((double)mCanvas.CurrentX + num7), mCanvas.CurrentY, Color.White);
					mCanvas.Line(0f, 0f, 0f, (float)(0.0 - num4), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.PSet(mCanvas.CurrentX, (float)((double)mCanvas.CurrentY + num4), Color.White);
				}
				mCanvas.PSet((float)((double)mCanvas.CurrentX - (num8 - num7)), mCanvas.CurrentY, Color.White);
				mCanvas.PSet((float)num5, mCanvas.CurrentY, Color.White);
				mCanvas.LineDashed((float)(num2 - 1.5 * nozzleLength), (float)(num3 + iv.feed_abst_E_G + 0.5 * num4), (float)(1.5 * nozzleLength + num / 8.0 * 7.0), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				break;
			}
			}
		}

		private void I_träger(double PosX, double PosY, CInternalVars iv)
		{
			double num = 0.02;
			mCanvas.Line((float)PosX, (float)PosY, (float)((0.0 - iv.b_beam) / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)num, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((iv.b_beam - num) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(iv.h_beam - 2.0 * num), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((0.0 - (iv.b_beam - num)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)num, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)iv.b_beam, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - num), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((0.0 - (iv.b_beam - num)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.h_beam - 2.0 * num)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((iv.b_beam - num) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - num), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((0.0 - iv.b_beam) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
		}

		private string mass_mm2ft(double number)
		{
			double num = number / 25.4;
			return Strings.Format(num, "0.0") + "\"";
		}

		private void kopf(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			Color aColor = default(Color);
			Color color = default(Color);
			double num5 = default(double);
			double num6 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					object obj;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (iv.sec != 1)
						{
							goto end_IL_0000;
						}
						goto IL_0011;
					case 766:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_0011;
								case 5:
									goto IL_001d;
								case 6:
									goto IL_0029;
								case 7:
									goto IL_0045;
								case 8:
									goto IL_0066;
								case 9:
									goto IL_00ac;
								case 10:
									goto IL_00ec;
								case 11:
									goto IL_014d;
								case 13:
									goto IL_019e;
								case 14:
									goto IL_01bb;
								case 15:
									goto end_IL_0000_3;
								case 18:
									num = 18;
									modErrorHandling.ErrorHandler("Skizze.Kopf");
									goto case 19;
								case 19:
									num = 19;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 12:
								case 16:
								case 17:
								case 20:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_01bb:
						num = 14;
						obj = Interaction.IIf(Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0, Color.Black, Color.Lime);
						aColor = ((obj != null) ? ((Color)obj) : color);
						break;
						IL_0011:
						num = 4;
						num5 = iv.get_posy_E((short)16);
						goto IL_001d;
						IL_001d:
						num = 5;
						num6 = iv.get_posx_E((short)16);
						goto IL_0029;
						IL_0029:
						num = 6;
						if (mdlSulcolGlobals.gProject.Column.SketchParams.kopf_visible)
						{
							goto IL_0045;
						}
						goto IL_019e;
						IL_0045:
						num = 7;
						mCanvas.Line((float)num6, (float)num5, (float)iv.diam, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_0066;
						IL_0066:
						num = 8;
						mCanvas.Circle((float)((0.0 - iv.diam) / 2.0), 0f, (float)(iv.diam / 2.0), aCenterIsRelativeToCurrentLoc: true, 0f, (float)Math.PI, 0.5f);
						goto IL_00ac;
						IL_00ac:
						num = 9;
						mCanvas.Line((float)(iv.stO_diam / 2.0), (float)iv.ellipse_y_kopf, 0f, (float)(iv.stO_diam / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_00ec;
						IL_00ec:
						num = 10;
						mCanvas.Line((float)(iv.stO_diam / 7.0), 0f, (float)(0.0 - (2.0 * iv.stO_diam / 7.0 + iv.stO_diam)), (float)(iv.stO_diam / 9.0), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_014d;
						IL_014d:
						num = 11;
						mCanvas.Line((float)(iv.stO_diam / 7.0), (float)((0.0 - iv.stO_diam) / 9.0), 0f, (float)((0.0 - iv.stO_diam) / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto end_IL_0000;
						IL_019e:
						num = 13;
						if (mdlSulcolGlobals.gProject.Column.SketchParams.kopf_visible)
						{
							goto end_IL_0000;
						}
						goto IL_01bb;
						end_IL_0000_3:
						break;
					}
					num = 15;
					mCanvas.LineDashed((float)(num6 - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)num5, (float)(iv.diamf + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, aColor, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					break;
					end_IL_0000_2:;
				}
				catch (object obj2) when (obj2 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj2);
					try0000_dispatch = 766;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void DrawCollectorNozzle(double posx1, double posx2, double PosY, double aNozzleDiam, CInternalVars iv, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(iv.diam);
			DrawNozzle(posx1, posx2, PosY, aNozzleDiam, nozzleLength, iv, aPosition);
			mCanvas.LineDashed((float)((posx1 + posx2) / 2.0 - (double)multipleFaktor * (nozzleLength - aNozzleDiam)), (float)(PosY + aNozzleDiam / 2.0), (float)((double)multipleFaktor * (2.0 * nozzleLength + aNozzleDiam)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void DrawNozzle(double posx1, double posx2, double PosY, double aNozzleDiam, double aNozzleLength, CInternalVars iv, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			if (posx1 > posx2)
			{
				mCanvas.Line((float)posx1, (float)PosY, (float)posx2, (float)PosY);
				mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
			else
			{
				mCanvas.Line((float)posx1, (float)PosY, (float)(posx1 - (double)multipleFaktor * aNozzleLength), (float)PosY);
			}
			mCanvas.Line(0f, -0.015f, (float)((double)multipleFaktor * -0.015), (float)(aNozzleDiam + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.015), -0.015f, (float)((double)multipleFaktor * aNozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)posx2, (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
		}

		private void DrawNozzleRightSide(double posx1, double posx2, double PosY, double aNozzleDiam, double aNozzleLenght)
		{
			mCanvas.Line((float)posx1, (float)PosY, (float)aNozzleLenght, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.015f, 0.015f, (float)(aNozzleDiam + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(-0.015f, -0.015f, (float)(0.0 - aNozzleLenght), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)posx1, (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
		}

		private void DrawDistributorLiquidInlet(double PosX, double PosY, double aNozzleDiam, CInternalVars iv)
		{
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(iv.diam);
			double num = ((!(iv.diamf < 0.5)) ? 0.01 : 0.005);
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				mCanvas.Line((float)(PosX - 0.1), (float)(PosY + aNozzleDiam), 0.04f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam * 0.85 - num), (float)PosY, aPt1RelativeToCurrentLoc: true);
				mCanvas.Line(0f, 0f, 0f, (float)aNozzleDiam, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(PosX - nozzleLength + 0.05), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
				mCanvas.LineDashed((float)(PosX - 0.1 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam * 0.8 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
			}
			else
			{
				if (iv.PrevSec().liqfeed_index_f != 2)
				{
					return;
				}
				if (Operators.CompareString(mdlInternalsCalc.L_direc, "links", TextCompare: false) == 0)
				{
					if ((Operators.CompareString(iv.vt_txt_f, "VST", TextCompare: false) == 0) & (Operators.CompareString(iv.L_design, "Stutzen", TextCompare: false) == 0))
					{
						mCanvas.Line((float)PosX, (float)(PosY - aNozzleDiam / 2.0), (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line((float)PosX, (float)(PosY + 1.5 * aNozzleDiam), (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0.015f, (float)(0.0 - num), (float)(-2.0 * aNozzleDiam - 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)(0.0 - num), (float)(2.0 * aNozzleDiam + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, (float)((0.0 - aNozzleDiam) / 2.0 - 0.015), -0.05f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)(0.0 - num), (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line((float)(PosX - nozzleLength), (float)PosY, (float)(PosX + iv.diam / 2.0 + aNozzleDiam), (float)(PosY + aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
						mCanvas.LineDashed((float)(PosX - 0.2 - 3.0 * num - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam / 2.0 + 1.5 * aNozzleDiam), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
					else if ((Operators.CompareString(iv.vt_txt_f, "VST", TextCompare: false) == 0) & (Operators.CompareString(iv.L_design, "geschweisst", TextCompare: false) == 0))
					{
						mCanvas.Line((float)(PosX - 0.1), (float)(PosY + aNozzleDiam), 0.04f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam / 2.0 + aNozzleDiam), (float)(PosY + aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: false, aBox: true);
						mCanvas.LineDashed((float)(PosX - 0.1 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam / 2.0 + 1.5 * aNozzleDiam), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
					else if (Operators.CompareString(iv.L_design, "Stutzen", TextCompare: false) == 0)
					{
						mCanvas.Line((float)PosX, (float)(PosY - aNozzleDiam / 2.0), (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line((float)PosX, (float)(PosY + 1.5 * aNozzleDiam), (float)(0.0 - nozzleLength), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0.015f, (float)(0.0 - num), (float)(-2.0 * aNozzleDiam - 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)(0.0 - num), (float)(2.0 * aNozzleDiam + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, (float)((0.0 - aNozzleDiam) / 2.0 - 0.015), -0.05f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)(0.0 - num), (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line((float)(PosX - nozzleLength), (float)(PosY + aNozzleDiam), (float)(PosX + iv.diam / 4.0 - num), (float)(PosY + aNozzleDiam));
						mCanvas.Line((float)(PosX - nozzleLength), (float)PosY, (float)(PosX + iv.diam / 4.0 - num), (float)PosY);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.02f, (float)(PosX + iv.diam / 2.0 - aNozzleDiam / 2.0), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(iv.get_posy_E((short)12) + iv.get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)aNozzleDiam, 0f, (float)(PosX + iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam / 4.0 + num), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(-2.0 * num), 0f, (float)(PosX - nozzleLength), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.LineDashed((float)(PosX - 0.2 - 3.0 * num - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
					else if ((Operators.CompareString(iv.L_design, "geschweisst", TextCompare: false) == 0) & (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "BI", TextCompare: false) == 0) & (Operators.CompareString(iv.PrevSec().liqfeed_type_f, "LV", TextCompare: false) == 0) & ((iv.vt_index_f == 14) | (iv.vt_index_f == 35)) & (Operators.CompareString(iv.sm_txt_f, "NONE", TextCompare: false) == 0))
					{
						mCanvas.Line((float)(PosX - 0.1), (float)(PosY + aNozzleDiam), 0.04f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam / 4.0 - num), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam * 0.7), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, 0f, (float)aNozzleDiam, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam / 4.0 + num), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(-2.0 * num), 0f, (float)(PosX - (0.1 - 2.0 * num - 0.04)), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.LineDashed((float)(PosX - 0.1 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam * 0.7), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
					else if (Operators.CompareString(iv.L_design, "geschweisst", TextCompare: false) == 0)
					{
						mCanvas.Line((float)(PosX - 0.1), (float)(PosY + aNozzleDiam), 0.04f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam / 4.0 - num), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam / 2.0 - aNozzleDiam / 2.0), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(iv.get_posy_E((short)12) + iv.get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)aNozzleDiam, 0f, (float)(PosX + iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam / 4.0 + num), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(-2.0 * num), 0f, (float)(PosX - (0.1 - 2.0 * num - 0.04)), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.LineDashed((float)(PosX - 0.1 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
				}
				else if (Operators.CompareString(mdlInternalsCalc.L_direc, "rechts", TextCompare: false) == 0)
				{
					if (Operators.CompareString(iv.L_design, "Stutzen", TextCompare: false) == 0)
					{
						mCanvas.Line((float)(PosX + iv.diam), (float)(PosY - aNozzleDiam / 2.0), (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line((float)(PosX + iv.diam), (float)(PosY + 1.5 * aNozzleDiam), (float)nozzleLength, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0.015f, (float)num, (float)(-2.0 * aNozzleDiam - 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)num, (float)(2.0 * aNozzleDiam + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, (float)((0.0 - aNozzleDiam) / 2.0 - 0.015), 0.05f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)num, (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line((float)(PosX + iv.diam + nozzleLength), (float)(PosY + aNozzleDiam), (float)(PosX + iv.diam - iv.diam / 4.0 + num), (float)(PosY + aNozzleDiam));
						mCanvas.Line((float)(PosX + iv.diam + nozzleLength), (float)PosY, (float)(PosX + iv.diam - iv.diam / 4.0 + num), (float)PosY);
						mCanvas.Line(0f, -0.01f, (float)(0.0 - num), (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)(0.0 - num), (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.02f, (float)(PosX + iv.diam - iv.diam / 2.0 + aNozzleDiam / 2.0), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam - iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(iv.get_posy_E((short)12) + iv.get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(0.0 - aNozzleDiam), 0f, (float)(PosX + iv.diam - iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam - iv.diam / 4.0 - num), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(2.0 * num), 0f, (float)(PosX + iv.diam + nozzleLength), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.LineDashed((float)(PosX + iv.diam + 0.2 + 3.0 * num + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam - iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
					else if (Operators.CompareString(iv.L_design, "geschweisst", TextCompare: false) == 0)
					{
						mCanvas.Line((float)(PosX + iv.diam + 0.1), (float)(PosY + aNozzleDiam), -0.04f, (float)(0.0 - aNozzleDiam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, -0.01f, (float)(0.0 - num), (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)(0.0 - num), (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam - iv.diam / 4.0 + num), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, -0.01f, (float)(0.0 - num), (float)(aNozzleDiam + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0f, (float)(0.0 - num), (float)(0.0 - aNozzleDiam - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0f, 0.01f, (float)(PosX + iv.diam - iv.diam / 2.0 + aNozzleDiam / 2.0), (float)PosY, aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam - iv.diam / 2.0 + aNozzleDiam / 2.0), (float)(iv.get_posy_E((short)12) + iv.get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(0.0 - aNozzleDiam), 0f, (float)(PosX + iv.diam - iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line(0f, 0f, (float)(PosX + iv.diam - iv.diam / 4.0 - num), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.Line((float)(2.0 * num), 0f, (float)(PosX + iv.diam + (0.1 - 2.0 * num - 0.04)), (float)(PosY + aNozzleDiam), aPt1RelativeToCurrentLoc: true);
						mCanvas.LineDashed((float)(PosX + iv.diam + 0.1 + aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), (float)(PosX + iv.diam - iv.diam / 2.0 - aNozzleDiam / 2.0), (float)(PosY + aNozzleDiam / 2.0), Color.Red);
					}
				}
			}
			Supply(0);
		}

		private void next_zeile(ref double abst_r_y)
		{
			mCanvas.Line(13.8f, (float)abst_r_y, 0f, 0.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(14.8f, (float)abst_r_y, 0f, 0.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(15.8f, (float)abst_r_y, 0f, 0.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(18f, (float)abst_r_y, 0f, 0.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
			{
				mCanvas.Line(19.5f, (float)abst_r_y, 0f, 0.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
			abst_r_y += 0.5;
		}

		private void SetAllSectionsTotalView()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					cSection.TotalView = true;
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

		private double pack_toleranz(CInternalVars iv)
		{
			string packtype_f = iv.packtype_f;
			double num = ((Operators.CompareString(packtype_f, Conversions.ToString(14), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(20), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(21), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(22), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(42), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(13), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(12), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(33), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(48), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(49), TextCompare: false) != 0 && Operators.CompareString(packtype_f, Conversions.ToString(61), TextCompare: false) != 0) ? (iv.diamf * 1000.0 * 0.005) : (iv.diamf * 1000.0 * 0.003));
			if (num - Conversion.Int(num) > 0.0)
			{
				return Conversion.Int(num) + 1.0;
			}
			return Conversion.Int(num);
		}

		private void packung(CInternalVars iv)
		{
			double num = iv.get_hgt_E((short)10);
			double num2 = iv.get_posy_E((short)10);
			double num3 = iv.get_posx_E((short)10);
			Supply((short)(0 - (iv.supply_pack_f ? 1 : 0)));
			if (iv.pa_totalview)
			{
				mCanvas.Line((float)num3, (float)num2, (float)iv.diam, (float)num, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				if (iv.isNutterRing)
				{
					mCanvas.Line(0f, -0.04f, (float)(0.0 - iv.diam), (float)(0.0 - (num - 0.04)), Color.Blue, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)iv.diam, 0f, (float)(0.0 - iv.diam), (float)(num - 0.04), Color.Blue, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else
				{
					mCanvas.Line(0f, 0f, (float)(0.0 - iv.diam), (float)(0.0 - num), Color.Blue, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)iv.diam, 0f, (float)(0.0 - iv.diam), (float)num, Color.Blue, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				Supply(0);
				return;
			}
			double a = Math.Atan(15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy / iv.diam);
			double num4 = 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy / Math.Tan(a);
			mCanvas.Line((float)num3, (float)num2, (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num3, (float)num2, 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(num3 + iv.diam), (float)num2, 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num3, (float)num2, (float)num4, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(num3 + iv.diam), (float)num2, (float)(0.0 - num4), (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num3, (float)(num2 + 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			if (iv.isNutterRing)
			{
				mCanvas.Line((float)num3, (float)(num2 + 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)iv.diam, 0.04f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			}
			mCanvas.Line((float)num3, (float)(num2 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(num3 + iv.diam), (float)(num2 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num3, (float)(num2 + 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)num4, (float)(0.0 - 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(num3 + iv.diam), (float)(num2 + 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(0.0 - num4), (float)(0.0 - 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			Supply(0);
			mCanvas.LineDashed((float)(num3 - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(num2 + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(iv.diam + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, Color.Lime, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(num3 - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(num2 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(iv.diam + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, Color.Lime, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void tray(CInternalVars iv)
		{
			short num = checked((short)Math.Round(iv.GetSection().TrayGeometryData.NumberOfTrays.get_RawValue(mdlSulcolGlobals.UnitType.US)));
			double sI = iv.GetSection().TrayGeometryData.TraySpacing.SI;
			double num2 = iv.get_hgt_E((short)10);
			double num3 = 0.0;
			double num4 = iv.get_posy_E((short)10);
			double num5 = iv.get_posx_E((short)10);
			Supply((short)(0 - (iv.supply_pack_f ? 1 : 0)));
			checked
			{
				if (iv.pa_totalview)
				{
					mCanvas.Line((float)num5, (float)num4, 0f, (float)num2, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(num5 + iv.diam), (float)num4, 0f, (float)num2, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					SetTrayLineWidth();
					if (num > 1)
					{
						short num6 = num;
						double num8 = default(double);
						for (short num7 = 1; num7 <= num6; num7 = (short)unchecked(num7 + 1))
						{
							if (num7 > 1)
							{
								num3 = ((!(num8 > 0.0)) ? (num3 + sI / 1000.0) : (num3 + num8));
							}
							mCanvas.Line((float)num5, (float)(num4 + num3), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							num8 = mdlSulcolGlobals.gProject.Column.TraySpacingController.GetMaxTraySpacingBySectionAndRelativeTrayNumber(iv.GetSection(), num7) / 1000.0;
						}
					}
					else
					{
						mCanvas.Line((float)num5, (float)(num4 + num2), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					}
					SetTrayLineWidth(aReset: true);
				}
				else
				{
					mCanvas.Line((float)num5, (float)num4, (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)num5, (float)num4, 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(num5 + iv.diam), (float)num4, 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)num5, (float)(num4 + 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)num5, (float)(num4 + 15.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)num5, (float)(num4 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(num5 + iv.diam), (float)(num4 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), 0f, (float)(6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)num5, (float)(num4 + 12.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)iv.diam, 0f, Color.Blue, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.LineDashed((float)(num5 - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(num4 + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(iv.diam + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, Color.Lime, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.LineDashed((float)(num5 - 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(num4 + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), (float)(iv.diam + 6.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, Color.Lime, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				}
				Supply(0);
			}
		}

		private void SetTrayLineWidth(bool aReset = false)
		{
			if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0)
			{
				if (!aReset)
				{
					_0024STATIC_0024SetTrayLineWidth_002420112_0024saveDrawWidth = checked((short)Math.Round(mCanvas.DrawWidth));
					mCanvas.DrawWidth = 1.5f;
				}
				else
				{
					mCanvas.DrawWidth = _0024STATIC_0024SetTrayLineWidth_002420112_0024saveDrawWidth;
				}
			}
		}

		private void pos_Beschriftung(string Art, string aText, double x2_st, double y2_st, double x3_st, double y3_st, ref double stepx_circ, ref double stepy_circ, ref double stepx_beschr, ref double stepy_beschr, ref double r_circ)
		{
			if ((Operators.CompareString(Art, "Feed", TextCompare: false) == 0) | (Operators.CompareString(Art, "Mannloch", TextCompare: false) == 0))
			{
				double num = Strings.Len(aText);
				double num2 = 2.5 + 0.5 * num;
				r_circ = (2.0 + 0.5 * mdlSupport.Min(4.0, num)) * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
				if ((x3_st == 0.0 && x2_st > 0.0) || x3_st > 0.0)
				{
					stepx_circ = num2 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_circ = 0.0;
					stepx_beschr = 1.8 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_beschr = 1.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((x3_st == 0.0 && x2_st < 0.0) || x3_st < 0.0)
				{
					stepx_circ = (0.0 - num2) * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_circ = 0.0;
					stepx_beschr = (0.0 - num2) * mdlSulcolGlobals.gProject.Column.SketchParams.mmx - r_circ + 1.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_beschr = 1.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((y3_st == 0.0 && y2_st > 0.0) || y3_st > 0.0)
				{
					stepx_circ = 0.0;
					stepy_circ = num2 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
					stepx_beschr = 0.0 - r_circ + 1.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_beschr = (num2 + 1.0) * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((y3_st == 0.0 && y2_st < 0.0) || y3_st < 0.0)
				{
					stepx_circ = 0.0;
					stepy_circ = (0.0 - num2) * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
					stepx_beschr = 0.0 - r_circ + 1.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_beschr = (0.0 - num2 + 1.0) * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
			}
			else
			{
				double num = Strings.Len(aText);
				if ((x3_st == 0.0 && x2_st > 0.0) || x3_st > 0.0)
				{
					stepx_beschr = mdlSulcolGlobals.gProject.Column.SketchParams.mmx;
					stepy_beschr = 1.5 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((x3_st == 0.0 && x2_st < 0.0) || x3_st < 0.0)
				{
					stepx_beschr = 0.0;
					stepy_beschr = 3.4 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((y3_st == 0.0 && y2_st > 0.0) || y3_st > 0.0)
				{
					stepx_beschr = (0.0 - num) * mdlSulcolGlobals.gProject.Column.SketchParams.mmx / 2.0;
					stepy_beschr = 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
				else if ((y3_st == 0.0 && y2_st < 0.0) || y3_st < 0.0)
				{
					stepx_beschr = (0.0 - num) * mdlSulcolGlobals.gProject.Column.SketchParams.mmx / 2.0;
					stepy_beschr = 0.0 - mdlSulcolGlobals.gProject.Column.SketchParams.mmy;
				}
			}
		}

		private void reservehgt(CInternalVars iv)
		{
			if (iv.get_hgt_E((short)11) != 0.0)
			{
				double num = iv.get_posy_E((short)11);
				double num2 = iv.get_posx_E((short)11);
				mCanvas.Line((float)(num2 + iv.diam), (float)(num + iv.get_hgt_E((short)11)), (float)(10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line((float)(num2 + iv.diam), (float)num, (float)(10.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				arrow(num2 + iv.diam + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, num + iv.get_hgt_E((short)11), 0.0, 0.0 - iv.get_hgt_E((short)11), 0.0, 0.0, "Reserve hgt", "Res.height " + Conversions.ToString(iv.pa_rehgt_f) + " m", "rein", iv);
				arrow(num2 + iv.diam + 9.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx, num, 0.0, mdlSulcolGlobals.gProject.Column.SketchParams.mmy, 0.0, 0.0, "Reserve hgt", "Res.height " + Conversions.ToString(iv.pa_rehgt_f) + " m", "rein", iv);
			}
		}

		private void sammler(CInternalVars iv)
		{
			double PosY = iv.get_posy_E((short)6);
			double num = iv.get_posx_E((short)6);
			double num2 = iv.get_posx2_E((short)6);
			double num3 = num2 - num;
			if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
			{
				switch (iv.sm_txt_f)
				{
				case "SK":
					Draw_SK(iv, num, PosY, num2);
					Draw_Abflussrohr(iv, 0.0, num3, num, PosY);
					break;
				case "SKT":
					Draw_SKT(iv, num, ref PosY, num2);
					Draw_Abflussrohr(iv, 0.0, num3, num, PosY);
					break;
				default:
					DrawTransition(iv, num, PosY);
					break;
				}
				return;
			}
			if (iv.NextSec().mixbed_f)
			{
				Draw_Sammler(iv);
				return;
			}
			double aDiamK = default(double);
			if ((Operators.CompareString(iv.sm_mat_txt_f, "GRP", TextCompare: false) == 0) & ((Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLRT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) == 0)))
			{
				Draw_SLRT_SLMT(iv, num3, num, PosY);
				aDiamK = num3 - 0.3;
				Draw_Abflussrohr(iv, aDiamK, num3, num, PosY);
				return;
			}
			switch (iv.sm_index_f)
			{
			case 0:
			case 8:
				aDiamK = num3 * 0.85;
				Draw_SLRT_SLRTD(iv, num3, num, PosY);
				break;
			case 1:
			case 9:
				aDiamK = num3 * 0.85;
				Draw_SLMT_SLMTD(iv, num3, num, PosY);
				break;
			case 2:
			case 3:
				aDiamK = num3 * 0.85;
				Draw_SLR_SLM(iv, num3, num, PosY);
				break;
			case 4:
				aDiamK = 0.0;
				Draw_SK(iv, num, PosY, num2);
				break;
			case 5:
				aDiamK = num3 * 0.8;
				Draw_SKT(iv, num, ref PosY, num2);
				break;
			case 7:
				aDiamK = num3 * 0.8;
				Draw_SKP(iv, num, PosY, num2);
				break;
			}
			Draw_Abflussrohr(iv, aDiamK, num3, num, PosY);
		}

		private void DrawColumnWallsAndNozzlesUnderCollector(CInternalVars iv)
		{
			if (iv.NextSec().mixbed_f & !iv.GetSection().isFirst())
			{
				return;
			}
			double num = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam_alt / 2.0;
			double num2 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0;
			double num3 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam_alt / 2.0;
			double num4 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0;
			extPictureBox.ForeColor = Color.Black;
			if (iv.NextSec().mixbed_f & iv.GetSection().isFirst())
			{
				DrawColumnWallsUnderTop(num2, num4, iv);
				return;
			}
			if (iv.sec == iv.maxsec)
			{
				mCanvas.Line((float)num2, (float)iv.get_posy_E((short)1), (float)num2, (float)iv.get_posy_E((short)10));
				mCanvas.Line((float)num4, (float)iv.get_posy_E((short)1), (float)num4, (float)(iv.get_posy_E((short)2) + iv.feed_abst_E_G));
				if (!mdlSulcolGlobals.gProject.Column.SketchParams.inlet_visible)
				{
					mCanvas.Line((float)num4, (float)iv.get_posy_E((short)1), (float)num4, (float)(iv.get_posy_E((short)5) + iv.get_hgt_E((short)5)));
				}
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2) - iv.feed_abst_G_E), (float)num4, (float)iv.get_posy_E((short)3));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)3) + iv.get_hgt_E((short)3) - iv.drawoff_abst_G_E), (float)num4, (float)iv.get_posy_E((short)23));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)23) + iv.get_hgt_E((short)23)), (float)num4, (float)iv.get_posy_E((short)7));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)7) + iv.get_hgt_E((short)7)), (float)num4, (float)iv.get_posy_E((short)10));
				if (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0)
				{
					DrawSKCollectorLiquidInlet(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
				}
				else if (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) == 0)
				{
					DrawCollectorNozzle(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
				}
				if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
				{
					DrawCollectorNozzle(num4, num4, iv.get_posy_E((short)23), iv.liqdroff_diam_f / 1000.0, iv);
				}
			}
			else if (iv.diam == iv.diam_alt)
			{
				if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
				{
					mCanvas.Line((float)num2, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num2, (float)iv.NextSec().get_posy_E((short)14));
					if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY && !iv.NextSec().GetSection().TrayGeometryData.HasManhole.RawValue)
					{
						mCanvas.Line((float)num2, (float)iv.NextSec().get_posy_E((short)14), (float)num2, (float)iv.get_posy_E((short)10));
					}
					mCanvas.Line((float)num2, (float)(iv.NextSec().get_posy_E((short)14) + iv.NextSec().mannl_diam_f / 1000.0), (float)num2, (float)iv.get_posy_E((short)10));
				}
				else
				{
					mCanvas.Line((float)num2, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num2, (float)iv.get_posy_E((short)10));
				}
				mCanvas.Line((float)num4, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num4, (float)iv.NextSec().get_posy_E((short)13));
				if ((Operators.CompareString(iv.liqfeed_type_f, "NONE", TextCompare: false) != 0) & (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) != 0) & (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) != 0))
				{
					mCanvas.Line((float)num4, (float)(iv.NextSec().get_posy_E((short)13) + iv.liqfeed_diam_f / 1000.0), (float)num4, (float)(iv.get_posy_E((short)2) + iv.feed_abst_E_G));
				}
				else
				{
					mCanvas.Line((float)num4, (float)iv.NextSec().get_posy_E((short)13), (float)num4, (float)(iv.get_posy_E((short)2) + iv.feed_abst_E_G));
				}
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2) - iv.feed_abst_G_E), (float)num4, (float)(iv.get_posy_E((short)3) + iv.drawoff_abst_E_G));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)3) + iv.get_hgt_E((short)3) - iv.drawoff_abst_G_E), (float)num4, (float)iv.get_posy_E((short)23));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)23) + iv.get_hgt_E((short)23)), (float)num4, (float)iv.get_posy_E((short)7));
				mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)7) + iv.get_hgt_E((short)7)), (float)num4, (float)iv.get_posy_E((short)10));
				if (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0)
				{
					DrawSKCollectorLiquidInlet(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
				}
				else if (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) == 0)
				{
					DrawCollectorNozzle(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
				}
				if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
				{
					DrawCollectorNozzle(num4, num4, iv.get_posy_E((short)23), iv.liqdroff_diam_f / 1000.0, iv);
				}
			}
			else if (iv.diam != iv.diam_alt)
			{
				if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
				{
					if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY)
					{
						mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + 0.025), (float)(0.0 - iv.diam_alt), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + 0.025), (float)num, (float)iv.NextSec().get_posy_E((short)14));
					}
					else
					{
						mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num, (float)iv.NextSec().get_posy_E((short)14));
					}
					if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY)
					{
						if (!iv.NextSec().GetSection().TrayGeometryData.HasManhole.RawValue)
						{
							mCanvas.Line((float)num, (float)iv.NextSec().get_posy_E((short)14), (float)num, (float)iv.get_posy_E((short)4));
						}
						else
						{
							mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)14) + iv.NextSec().mannl_diam_f / 1000.0), (float)num, (float)iv.get_posy_E((short)4));
						}
					}
					else
					{
						mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)14) + iv.NextSec().mannl_diam_f / 1000.0), (float)num, (float)iv.get_posy_E((short)4));
					}
				}
				else
				{
					mCanvas.Line((float)num, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num, (float)iv.get_posy_E((short)4));
				}
				mCanvas.Line(0f, 0f, (float)num2, (float)(iv.get_posy_E((short)4) + iv.dy_konus), aPt1RelativeToCurrentLoc: true);
				mCanvas.Line(0f, 0f, (float)num2, (float)mdlSupport.Max(iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)6) + iv.get_hgt_E((short)6)), aPt1RelativeToCurrentLoc: true);
				mCanvas.Line((float)num2, (float)(iv.get_posy_E((short)4) + iv.dy_konus), (float)num2, (float)iv.get_posy_E((short)10));
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					mCanvas.Line((float)num2, (float)(iv.get_posy_E((short)10) - 0.025), (float)(0.0 - iv.diam), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				}
				if (iv.NextSec().GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					mCanvas.Line((float)num3, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10) + 0.025), (float)num3, (float)iv.NextSec().get_posy_E((short)13));
				}
				else
				{
					mCanvas.Line((float)num3, (float)(iv.NextSec().get_posy_E((short)10) + iv.NextSec().get_hgt_E((short)10)), (float)num3, (float)iv.NextSec().get_posy_E((short)13));
				}
				if ((Operators.CompareString(iv.liqfeed_type_f, "NONE", TextCompare: false) != 0) & (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) != 0) & (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) != 0))
				{
					mCanvas.Line((float)num3, (float)(iv.NextSec().get_posy_E((short)13) + iv.liqfeed_diam_f / 1000.0), (float)num3, (float)(iv.get_posy_E((short)2) + iv.feed_abst_E_G));
				}
				else
				{
					mCanvas.Line((float)num3, (float)iv.NextSec().get_posy_E((short)13), (float)num3, (float)(iv.get_posy_E((short)2) + iv.feed_abst_E_G));
				}
				if (iv.get_hgt_E((short)3) != 0.0)
				{
					mCanvas.Line((float)num3, (float)(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2) - iv.feed_abst_G_E), (float)num3, (float)(iv.get_posy_E((short)3) + iv.drawoff_abst_E_G));
				}
				else
				{
					mCanvas.Line((float)num3, (float)(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2) - iv.feed_abst_G_E), (float)num3, (float)iv.get_posy_E((short)3));
				}
				mCanvas.Line((float)num3, (float)mdlSupport.Max(iv.get_posy_E((short)2) + iv.get_hgt_E((short)2), iv.get_posy_E((short)3) + iv.get_hgt_E((short)3) - iv.drawoff_abst_G_E), (float)num3, (float)iv.get_posy_E((short)4));
				if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
				{
					double a = FindIntersectionX(num3, iv.get_posy_E((short)4), num4, iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)6));
					double a2 = FindIntersectionX(num3, iv.get_posy_E((short)4), num4, iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)6) + iv.liqdroff_diam_f / 1000.0);
					if (num3 < num4)
					{
						a = mdlSupport.Min(a, num4);
						a2 = mdlSupport.Min(a2, num4);
					}
					else
					{
						a = mdlSupport.Max(a, num4);
						a2 = mdlSupport.Max(a2, num4);
					}
					mCanvas.Line(0f, 0f, (float)a, (float)mdlSupport.Min(iv.get_posy_E((short)6), iv.get_posy_E((short)4) + iv.dy_konus), aPt1RelativeToCurrentLoc: true);
					if (iv.get_posy_E((short)4) + iv.dy_konus > iv.get_posy_E((short)6) + iv.liqdroff_diam_f / 1000.0)
					{
						mCanvas.Line((float)a2, (float)(iv.get_posy_E((short)6) + iv.liqdroff_diam_f / 1000.0), (float)num4, (float)(iv.get_posy_E((short)4) + iv.dy_konus));
					}
					else if (iv.get_posy_E((short)4) + iv.dy_konus < iv.get_posy_E((short)6))
					{
						mCanvas.Line((float)num4, (float)(iv.get_posy_E((short)4) + iv.dy_konus), (float)num4, (float)iv.get_posy_E((short)6));
					}
					mCanvas.Line((float)num4, (float)mdlSupport.Max(iv.get_posy_E((short)6) + iv.liqdroff_diam_f / 1000.0, iv.get_posy_E((short)4) + iv.dy_konus), (float)num4, (float)(iv.get_posy_E((short)4) + iv.get_hgt_E((short)4)));
					if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
					{
						DrawCollectorNozzle(a, a2, iv.get_posy_E((short)6), iv.liqdroff_diam_f / 1000.0, iv);
					}
					mCanvas.Line((float)num4, (float)mdlSupport.Max(mdlSupport.Max(iv.get_posy_E((short)4) + iv.dy_konus, Conversions.ToDouble(Interaction.IIf(iv.get_hgt_E((short)7) > 0.0, iv.get_posy_E((short)7) + iv.get_hgt_E((short)7), 0))), iv.get_posy_E((short)23) + iv.get_hgt_E((short)23)), (float)num4, (float)iv.get_posy_E((short)10));
				}
				else if ((Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) == 0) | (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0))
				{
					if (Operators.CompareString(iv.liqfeed_type_f, "LR", TextCompare: false) == 0)
					{
						DrawCollectorNozzle(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
					}
					else if (Operators.CompareString(iv.liqfeed_type_f, "LS", TextCompare: false) == 0)
					{
						DrawSKCollectorLiquidInlet(num4, num4, iv.get_posy_E((short)7), iv.get_hgt_E((short)7), iv);
					}
					double a = FindIntersectionX(num3, iv.get_posy_E((short)4), num4, iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)7));
					double a2 = FindIntersectionX(num3, iv.get_posy_E((short)4), num4, iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)7) + iv.liqfeed_diam_f / 1000.0);
					if (num3 < num4)
					{
						a = mdlSupport.Min(a, num4);
						a2 = mdlSupport.Min(a2, num4);
					}
					else
					{
						a = mdlSupport.Max(a, num4);
						a2 = mdlSupport.Max(a2, num4);
					}
					if (iv.get_posy_E((short)4) + iv.dy_konus > iv.get_posy_E((short)7) + iv.liqfeed_diam_f / 1000.0)
					{
						mCanvas.Line((float)num3, (float)iv.get_posy_E((short)4), (float)a, (float)mdlSupport.Min(iv.get_posy_E((short)7), iv.get_posy_E((short)4) + iv.dy_konus));
						mCanvas.Line((float)a2, (float)(iv.get_posy_E((short)7) + iv.get_hgt_E((short)7)), (float)num4, (float)(iv.get_posy_E((short)4) + iv.dy_konus));
					}
					else if (iv.get_posy_E((short)4) + iv.dy_konus < iv.get_posy_E((short)7))
					{
						mCanvas.Line((float)num3, (float)iv.get_posy_E((short)4), (float)a, (float)(iv.get_posy_E((short)4) + iv.dy_konus));
						mCanvas.Line(0f, 0f, (float)a, (float)iv.get_posy_E((short)7), aPt1RelativeToCurrentLoc: true);
					}
					else
					{
						mCanvas.Line((float)num3, (float)iv.get_posy_E((short)4), (float)a, (float)mdlSupport.Min(iv.get_posy_E((short)7), iv.get_posy_E((short)4) + iv.dy_konus));
					}
					mCanvas.Line((float)num4, (float)mdlSupport.Max(iv.get_posy_E((short)4) + iv.dy_konus, iv.get_posy_E((short)7) + iv.get_hgt_E((short)7)), (float)num4, (float)iv.get_posy_E((short)10));
				}
				else
				{
					mCanvas.Line(0f, 0f, (float)num4, (float)(iv.get_posy_E((short)4) + iv.dy_konus), aPt1RelativeToCurrentLoc: true);
					mCanvas.Line(0f, 0f, (float)num4, (float)iv.get_posy_E((short)10), aPt1RelativeToCurrentLoc: true);
				}
			}
			DrawColumnWallsUnderTop(num2, num4, iv);
			extPictureBox.ForeColor = Color.Black;
		}

		private void DrawColumnWallsUnderTop(double xr, double xl, CInternalVars iv)
		{
			if (iv.sec != 1)
			{
				return;
			}
			if (mdlSulcolGlobals.gProject.Column.SketchParams.type_colf)
			{
				if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
				{
					if (!iv.GetSection().TrayGeometryData.HasManhole.RawValue)
					{
						mCanvas.Line((float)xr, (float)(iv.get_posy_E((short)10) + iv.get_hgt_E((short)10)), (float)xr, (float)iv.get_posy_E((short)16));
					}
					else
					{
						mCanvas.Line((float)xr, (float)(iv.get_posy_E((short)10) + iv.get_hgt_E((short)10)), (float)xr, (float)iv.get_posy_E((short)14));
						mCanvas.Line((float)xr, (float)(iv.get_posy_E((short)14) + iv.mannl_diam_f / 1000.0), (float)xr, (float)iv.get_posy_E((short)16));
					}
				}
				else
				{
					mCanvas.Line((float)xr, (float)(iv.get_posy_E((short)10) + iv.get_hgt_E((short)10)), (float)xr, (float)iv.get_posy_E((short)14));
					mCanvas.Line((float)xr, (float)(iv.get_posy_E((short)14) + iv.mannl_diam_f / 1000.0), (float)xr, (float)iv.get_posy_E((short)16));
				}
			}
			else
			{
				mCanvas.Line((float)xr, (float)iv.get_posy_E((short)10), (float)xr, (float)iv.get_posy_E((short)16));
			}
			mCanvas.Line((float)xl, (float)(iv.get_posy_E((short)10) + iv.get_hgt_E((short)10)), (float)xl, (float)iv.get_posy_E((short)13));
			mCanvas.Line((float)xl, (float)(iv.get_posy_E((short)13) + iv.PrevSec().liqfeed_diam_f / 1000.0), (float)xl, (float)iv.get_posy_E((short)16));
		}

		private void DrawTraySpacingNozzles(double aPosY, CInternalVars iv, CTraySpacing aTraySpacing)
		{
			double nozzleLength = mdlInternalsCalc.GetNozzleLength(iv.diam);
			double num = aTraySpacing.Stream.NozzleDiameter.SI / 1000.0;
			double num2 = aPosY - aTraySpacing.Stream.NozzleDiameter.SI / 2000.0;
			switch (aTraySpacing.StreamType)
			{
			case CTraySpacing.eStreamType.stFeedLiquid:
			case CTraySpacing.eStreamType.stDrawOffLiquid:
				DrawWhiteLine(iv.get_posx_E((short)10), num2, aTraySpacing.Stream.NozzleDiameter.SI / 1000.0);
				DrawNozzle(iv.get_posx_E((short)10), iv.get_posx_E((short)10), num2, aTraySpacing.Stream.NozzleDiameter.SI / 1000.0, nozzleLength, iv);
				break;
			case CTraySpacing.eStreamType.stFeedGas:
			case CTraySpacing.eStreamType.stDrawOffGas:
				DrawWhiteLine(iv.get_posx_E((short)10) + iv.diam, num2, aTraySpacing.Stream.NozzleDiameter.SI / 1000.0);
				DrawNozzleRightSide(iv.get_posx_E((short)10) + iv.diam, iv.get_posx_E((short)10) + iv.diam, num2, aTraySpacing.Stream.NozzleDiameter.SI / 1000.0, nozzleLength);
				break;
			}
		}

		private void DrawTraySpacingGasFeed(double aPosY, double aPosX, double aDiam, double aFeedLenght, string aGasFeedType, CInternalVars iv)
		{
			switch (aGasFeedType)
			{
			case "NONE":
				return;
			case "":
				return;
			}
			DrawWhiteLine(aPosX, aPosY, aDiam);
			DrawNozzle(aPosX, aPosX, aPosY, aDiam, aFeedLenght, iv);
			mCanvas.Line((float)(aPosX - aFeedLenght), (float)(aPosY + aDiam / 2.0), 0.1f, 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void DrawTraySpacingLiquidFeed(double aPosY, double aPosX, double aDiam, double aFeedLenght, string aLiquidFeedType, CInternalVars iv)
		{
			if (Operators.CompareString(aLiquidFeedType, "NONE", TextCompare: false) != 0)
			{
				DrawWhiteLine(aPosX, aPosY, aDiam);
				DrawNozzle(aPosX, aPosX, aPosY - aDiam, aDiam, aFeedLenght, iv);
				mCanvas.Line((float)(aPosX - aFeedLenght), (float)(aPosY - aDiam / 2.0), 0.1f, 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private void DrawTraySpacingGasDrawOff(double aPosY, double aPosX, double aDiam, double aDrawOffLenght, string aGasDrawOffType, CInternalVars iv)
		{
			if (Operators.CompareString(aGasDrawOffType, "NONE", TextCompare: false) != 0)
			{
				DrawWhiteLine(aPosX, aPosY, aDiam);
				DrawNozzleRightSide(aPosX, aPosX, aPosY, aDiam, aDrawOffLenght);
				mCanvas.Line((float)(aPosX + aDrawOffLenght), (float)(aPosY + aDiam / 2.0), -0.1f, 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private void DrawTraySpacingLiquidDrawOff(double aPosY, double aPosX, double aDiam, double aDrawOffLenght, string aLiquidDrawOffType, CInternalVars iv)
		{
			if (Operators.CompareString(aLiquidDrawOffType, "NONE", TextCompare: false) != 0)
			{
				DrawWhiteLine(aPosX, aPosY, aDiam);
				DrawNozzleRightSide(aPosX, aPosX, aPosY - aDiam, aDiam, aDrawOffLenght);
				mCanvas.Line((float)(aPosX + aDrawOffLenght), (float)(aPosY - aDiam / 2.0), -0.1f, 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private void DrawWhiteLine(double aPosX, double aStartY, double aHeight)
		{
			Supply(1);
			mCanvas.Line((float)aPosX, (float)aStartY, 0f, (float)aHeight, Color.White, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			Supply(0);
		}

		private void DrawTransition(CInternalVars iv, double PosX, double PosY)
		{
			CCollectorResult cCollectorResult = (CCollectorResult)iv.GetSection().SectionInternals.InternalResults[Conversions.ToString(1)];
			_IInternalResult iInternalResult = cCollectorResult;
			double num = iInternalResult.Height.SI / 1000.0;
		}

		private void Draw_SKT(CInternalVars iv, double PosX, ref double PosY, double posx2)
		{
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				PosY = iv.get_posy_E((short)6);
			}
			double num = iv.get_posx3_E((short)6);
			if (num == 0.0)
			{
				num = PosX;
			}
			double num2 = posx2 - num;
			double num4;
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				double num3 = 0.0;
				num4 = 0.0;
			}
			else
			{
				double num3 = iv.liqdroff_diam_f / 1000.0;
				num4 = num3;
			}
			double num5 = num4;
			double num6 = num4;
			double ablaufkanal_hgt = iv.ablaufkanal_hgt;
			double num7 = iv.sk_hgtbm_f / 1000.0;
			double num8 = default(double);
			if (0.06 < num4)
			{
				num8 = 0.06;
			}
			if (0.06 >= num4)
			{
				num8 = num4 / 2.0;
			}
			double a;
			double num9;
			if (iv.diam_alt < iv.diam)
			{
				a = iv.diam - (iv.diam - iv.diam_alt) * (1.0 - (PosY - iv.get_posy_E((short)4) + ablaufkanal_hgt) / iv.dy_konus);
				a = mdlSupport.Min(a, iv.diam);
				num9 = (num2 - a) / 2.0;
			}
			else
			{
				a = num2;
				num9 = 0.0;
			}
			double num10 = checked((a - (double)(iv.sk_anzbm_f + 2) * num4) / (double)(2 * iv.sk_anzbm_f));
			Supply(iv.supply_sm_f);
			if ((iv.sec == iv.maxsec) | (iv.diam == iv.diam_alt))
			{
				mCanvas.Line((float)PosX, (float)PosY, (float)num6, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
			else if (iv.diam != iv.diam_alt)
			{
				mCanvas.Line((float)PosX, (float)PosY, (float)num6, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
			Supply(0);
			Supply(iv.supply_sm_f);
			mCanvas.Line((float)(PosX + num9 + num6), (float)(PosY + ablaufkanal_hgt), (float)num10, (float)iv.h_kamin, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(0f, 0f, (float)(0.0 - num10), (float)(Math.Tan(Math.PI / 90.0) * num10), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num10, (float)(Math.Tan(Math.PI / 90.0) * (0.0 - num10) - iv.h_kamin), 0f, (float)(0.0 - num5), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)num4, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)num5, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)((0.0 - (num4 + num8)) / 2.0), (float)(0.0 - num5), (float)num8, (float)num7, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			double num11 = iv.sk_anzbm_f;
			for (double num12 = 1.0; num12 <= num11 && num12 != (double)iv.sk_anzbm_f; num12 += 1.0)
			{
				mCanvas.Line((float)((num4 - num8) / 2.0), (float)(0.0 - num7 + num5), (float)(2.0 * num10), (float)iv.h_kamin, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0f, 0f, (float)(-2.0 * num10), (float)(Math.Tan(Math.PI / 90.0) * 2.0 * num10), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, (float)(Math.Tan(Math.PI / 90.0) * 2.0 * (0.0 - num10)), (float)(2.0 * num10), (float)(Math.Tan(Math.PI / 90.0) * 2.0 * num10), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, (float)(Math.Tan(Math.PI / 90.0) * 2.0 * (0.0 - num10) - iv.h_kamin), 0f, (float)(0.0 - num5), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)num4, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)num5, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line((float)((0.0 - (num4 + num8)) / 2.0), (float)(0.0 - num5), (float)num8, (float)num7, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			}
			mCanvas.Line((float)((num4 - num8) / 2.0), (float)(0.0 - num7 + num5), (float)num10, (float)iv.h_kamin, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(0f, (float)(Math.Tan(Math.PI / 90.0) * num10), (float)(0.0 - num10), (float)(Math.Tan(Math.PI / 90.0) * (0.0 - num10)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			if ((iv.sec == iv.maxsec) & ((Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0) | (Operators.CompareString(iv.liqdroff_type_f, "Partial", TextCompare: false) == 0)))
			{
				mCanvas.Line((float)num10, (float)(0.0 - iv.h_kamin), (float)(PosX + num2 - num4), (float)iv.LastSec().get_posy_E((short)2), aPt1RelativeToCurrentLoc: true);
			}
			else
			{
				mCanvas.Line((float)num10, (float)(0.0 - iv.h_kamin), (float)num4, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
		}

		private void Draw_SK(CInternalVars iv, double PosX, double PosY, double posx2)
		{
			double num = iv.get_posx3_E((short)6);
			if (num == 0.0)
			{
				num = PosX;
			}
			double num2 = posx2 - num;
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0)
			{
				double num3 = 0.0;
			}
			else
			{
				double num3 = iv.liqdroff_diam_f / 1000.0;
			}
			checked
			{
				double num4 = num2 / (double)(2 * iv.n_Ka_skf + 1);
				Supply(iv.supply_sm_f);
				if ((iv.sec == iv.maxsec) | (iv.diam == iv.diam_alt))
				{
					mCanvas.Line((float)PosX, (float)PosY, (float)(num4 / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)iv.ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)(num2 - 1.5 * num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (iv.diam != iv.diam_alt)
				{
					mCanvas.Line((float)PosX, (float)PosY, (float)(num4 / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)iv.ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)iv.get_posx4_E((short)6), (float)(PosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
				}
				mCanvas.PSet((float)(PosX + num4), (float)(PosY + iv.ablaufkanal_hgt), Color.White);
				short n_Ka_skf = iv.n_Ka_skf;
				for (short num5 = 1; num5 <= n_Ka_skf; num5 = (short)unchecked(num5 + 1))
				{
					mCanvas.Line(0f, 0f, 0f, (float)iv.h_kamin, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(-0.3 * num4), (float)(0.25 * iv.b_Kaf), (float)(0.6 * num4 + num4), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(-0.3 * num4), (float)(-0.25 * iv.b_Kaf), 0f, (float)(0.0 - iv.h_kamin), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					if ((num5 == iv.n_Ka_skf) & (iv.sec == iv.maxsec) & ((Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0) | (Operators.CompareString(iv.liqdroff_type_f, "Partial", TextCompare: false) == 0)))
					{
						mCanvas.Line(0f, 0f, (float)(PosX + num2 - num4), (float)iv.get_posy_E((short)2), aPt1RelativeToCurrentLoc: true);
					}
					else
					{
						mCanvas.Line(0f, 0f, (float)num4, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					}
				}
				Supply(0);
			}
		}

		private void Draw_SKP(CInternalVars iv, double aPosX, double aPosY, double aPosX2)
		{
			double num = iv.get_posx3_E((short)6);
			if (num == 0.0)
			{
				num = aPosX;
			}
			double num2 = aPosX2 - num;
			double diam = iv.diam;
			double num3 = num2 * 0.8;
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				double num4 = iv.liqdroff_diam_f / 1000.0;
			}
			double num5 = 0.2 * num2 / 2.0;
			double num6 = 0.8 * num2;
			Supply(iv.supply_sm_f);
			if (iv.diam == iv.diam_alt)
			{
				mCanvas.Line((float)aPosX, (float)aPosY, (float)num5, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)iv.ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				if (iv.anz_abflr_sm == 0)
				{
					mCanvas.Line(0f, 0f, (float)num6, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				else if (iv.anz_abflr_sm == 1)
				{
					mCanvas.Line(0f, 0f, (float)(num6 / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
			}
			else
			{
				mCanvas.Line((float)aPosX, (float)aPosY, (float)(num5 / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)iv.ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)iv.get_posx4_E((short)6), (float)(aPosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
			}
			Supply(0);
			mCanvas.PSet((float)(aPosX + num5), (float)(aPosY + iv.ablaufkanal_hgt), Color.White);
			Supply(iv.supply_sm_f);
			mCanvas.Line(0f, 0f, 0f, 0.15f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)num6, 0f, 0f, -0.15f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0.02f, (float)(0.15 + num6 / 4.0), (float)(0.0 - num6 - 0.04), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)(num6 / 2.0 + 0.02), (float)(num6 / 2.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)(num6 / 2.0 + 0.02), (float)((0.0 - num6) / 2.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.CurrentX = (float)((double)mCanvas.CurrentX - 0.02);
			mCanvas.CurrentY = (float)((double)mCanvas.CurrentY - 0.15 - num6 / 4.0);
			if ((iv.sec == iv.maxsec) & ((Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) == 0) | (Operators.CompareString(iv.liqdroff_type_f, "Partial", TextCompare: false) == 0)))
			{
				mCanvas.Line(0f, 0f, (float)(aPosX + num2 - num5), (float)iv.LastSec().get_posy_E((short)2), aPt1RelativeToCurrentLoc: true);
			}
			else
			{
				mCanvas.Line(0f, 0f, (float)num5, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
		}

		private void Draw_Bottom_SL(CInternalVars iv, double aDiamU, double aPosX, double aPosY, double aDiamK = 0.0)
		{
			double num = ((aDiamK != 0.0) ? aDiamK : (aDiamU * 0.85));
			double num2 = iv.get_posx4_E((short)6) - iv.get_posx3_E((short)6);
			mCanvas.Line((float)aPosX, (float)aPosY, (float)((aDiamU - num) / 4.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)iv.ablaufkanal_hgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((aDiamU - num) / 4.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			switch (iv.anz_abflr_sm)
			{
			case 1:
				mCanvas.Line((float)(aPosX + (aDiamU - num) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt));
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num2 / 2.0 - (aDiamU - num) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num2 / 2.0), (float)(aPosY + iv.ablaufkanal_hgt));
				break;
			case 2:
				mCanvas.Line(0f, 0f, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
				mCanvas.Line((float)num, 0f, (float)((aDiamU - num) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				break;
			case 0:
				mCanvas.Line((float)(aPosX + (aDiamU - num) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num2 / 2.0), (float)(aPosY + iv.ablaufkanal_hgt));
				break;
			}
		}

		private void Draw_SLRT_SLMT(CInternalVars iv, double aDiamU, double aPosX, double aPosY)
		{
			double num = iv.diam - 0.04;
			double num2 = aDiamU - 0.3;
			double num3 = num - 0.3;
			double num4 = iv.get_posx4_E((short)6) - iv.get_posx3_E((short)6);
			if (num2 > 0.85 * iv.diam)
			{
				num2 = 0.85 * iv.diam;
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				double num5 = iv.liqdroff_diam_f / 1000.0;
			}
			Draw_Bottom_SL(iv, aDiamU, aPosX, aPosY, aDiamU - 0.3);
			if (iv.sm_anztr_GFK == 0.0)
			{
				mCanvas.Line((float)(aPosX + (aDiamU - num2) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), 0f, (float)iv.h_ringk, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)num2, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.h_ringk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				Supply(iv.supply_sm_f);
				mCanvas.Line((float)(aPosX + (aDiamU - num3) / 2.0), (float)(aPosY + iv.h_ringk + iv.ablaufkanal_hgt), (float)num3, (float)iv.lam_wehrhgt, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line(0f, 0f, 0f, (float)(iv.lam_hgt - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line((float)(0.0 - num3), (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), 0f, (float)(iv.lam_hgt - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)((0.0 - (num - num3)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(iv.lamgr_hgt - iv.lam_hgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)num, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.lamgr_hgt + iv.lam_hgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)((0.0 - (num - num3)) / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				Supply(0);
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0), (float)(aPosY + iv.get_hgt_E((short)6) - (iv.lamgr_hgt - iv.lam_hgt) + iv.ablaufkanal_hgt), (float)iv.b_ring, (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0), (float)(aPosY + iv.get_hgt_E((short)6) - (iv.lamgr_hgt - iv.lam_hgt) + iv.ablaufkanal_hgt), (float)(0.0 - iv.b_ring), (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				return;
			}
			double num6 = num / (iv.sm_anztr_GFK + 1.0);
			double num7 = num6 - 0.2;
			mCanvas.PSet((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 + 0.03), (float)(aPosY + iv.get_hgt_E((short)6)), Color.White);
			Supply(iv.supply_sm_f);
			checked
			{
				short num8 = (short)Math.Round(iv.sm_anztr_GFK + 1.0);
				for (short num9 = 1; num9 <= num8; num9 = (short)unchecked(num9 + 1))
				{
					mCanvas.Line(0f, 0f, (float)num6, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.lamgr_hgt - iv.lam_hgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, -0.1f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)(0.0 - num7), (float)(0.0 - iv.lam_wehrhgt), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line(0f, (float)iv.lam_wehrhgt, 0f, (float)(iv.lam_hgt - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, -0.1f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(iv.lamgr_hgt - iv.lam_hgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					if ((double)num9 < iv.sm_anztr_GFK + 1.0)
					{
						Supply(0);
						mCanvas.Line((float)(num6 - 0.15), (float)(0.0 - iv.lamgr_hgt), 0f, -0.1f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, 0.3f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, 0f, 0.1f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						Supply(iv.supply_sm_f);
						mCanvas.Line(0f, -0.1f, -0.3f, 0.01f, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0.145f, -0.01f, 0.01f, (float)(0.1 + iv.lam_hgt), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.Line(0.095f, 0f, -0.2f, -0.01f, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						mCanvas.PSet((float)((double)mCanvas.CurrentX + 0.1), (float)((double)mCanvas.CurrentY + 0.01 + (iv.lamgr_hgt - iv.lam_hgt)), Color.White);
					}
				}
				Supply(0);
				mCanvas.Line((float)(aPosX + (aDiamU - num2) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), 0f, (float)iv.h_ringk, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line((float)num2, 0f, 0f, (float)(0.0 - iv.h_ringk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0), (float)(aPosY + iv.get_hgt_E((short)6) - (iv.lamgr_hgt - iv.lam_hgt)), (float)iv.b_ring, (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0), (float)(aPosY + iv.get_hgt_E((short)6) - (iv.lamgr_hgt - iv.lam_hgt)), (float)(0.0 - iv.b_ring), (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			}
		}

		private void Draw_SLRT_SLRTD(CInternalVars iv, double aDiamU, double aPosX, double aPosY)
		{
			double num = 0.95 * iv.diam;
			double num2 = aDiamU * 0.85;
			double num3 = iv.get_posx4_E((short)6) - iv.get_posx3_E((short)6);
			if (num2 > 0.85 * iv.diam)
			{
				num2 = 0.85 * iv.diam;
			}
			Draw_Bottom_SL(iv, aDiamU, aPosX, aPosY);
			mCanvas.Line((float)(aPosX + (aDiamU - num2) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), 0f, (float)iv.h_ringk, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)num2, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.h_ringk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			Supply(iv.supply_sm_f);
			mCanvas.Line((float)(aPosX + (aDiamU - num2) / 2.0), (float)(aPosY + iv.h_ringk + iv.ablaufkanal_hgt), (float)num2, (float)iv.lam_wehrhgt, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line(0f, 0f, (float)(0.0 - num2), (float)(iv.lam_hgt - iv.lam_wehrhgt), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((0.0 - (num - num2)) / 2.0), 0f, (float)num, (float)(iv.lamgr_hgt - iv.lam_hgt), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			Supply(0);
			mCanvas.Line((float)((0.0 - (num - num2)) / 4.0), (float)(0.0 - (iv.lamgr_hgt - iv.lam_hgt)), (float)((iv.diam - num) / 2.0 + (num - num2) / 4.0), (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)(0.0 - iv.diam), 0f, (float)((iv.diam - num) / 2.0 + (num - num2) / 4.0), (float)iv.h_ring, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
		}

		private void Draw_SLMT_SLMTD(CInternalVars iv, double aDiamU, double aPosX, double aPosY)
		{
			double num = 0.95 * iv.diam;
			double num2 = aDiamU * 0.85;
			double num3 = iv.get_posx4_E((short)6) - iv.get_posx3_E((short)6);
			if (num2 > 0.85 * iv.diam)
			{
				num2 = 0.85 * iv.diam;
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				double num4 = iv.liqdroff_diam_f / 1000.0;
			}
			Draw_Bottom_SL(iv, aDiamU, aPosX, aPosY);
			mCanvas.Line((float)(aPosX + aDiamU - (aDiamU - num2) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), 0f, (float)(iv.h_ringk + (iv.rt_ht_T_sk - iv.lam_hgt)), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			double num5 = iv.rt_anztr_f;
			if (num5 < 1.0)
			{
				num5 = 1.0;
			}
			double num6 = iv.rt_b_T_sk + 0.4 * iv.rt_b_T_sk;
			double num7 = (num2 - num5 * num6) / (num5 + 1.0);
			checked
			{
				short num8 = (short)Math.Round(num5);
				for (short num9 = 1; num9 <= num8; num9 = (short)unchecked(num9 + 1))
				{
					mCanvas.Line(0f, 0f, (float)(0.0 - num7), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.rt_ht_T_sk - iv.lam_hgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)(0.0 - num6), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(iv.rt_ht_T_sk - iv.lam_hgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				}
				mCanvas.Line(0f, 0f, (float)(0.0 - num7), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (iv.h_ringk + (iv.rt_ht_T_sk - iv.lam_hgt))), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				Supply(iv.supply_sm_f);
				mCanvas.CurrentY = (float)((double)mCanvas.CurrentY + iv.h_ringk + (iv.rt_ht_T_sk - iv.lam_hgt));
				short num10 = (short)Math.Round(num5 + 1.0);
				for (short num9 = 1; num9 <= num10; num9 = (short)unchecked(num9 + 1))
				{
					mCanvas.Line(0f, 0f, (float)num7, (float)iv.lam_wehrhgt, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line(0f, 0f, (float)(0.0 - num7), (float)(iv.lam_hgt - iv.lam_wehrhgt), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.CurrentX = (float)((double)mCanvas.CurrentX + num7 + num6);
					mCanvas.CurrentY = (float)((double)mCanvas.CurrentY - iv.lam_hgt);
				}
				mCanvas.CurrentX = (float)((double)mCanvas.CurrentX - num6);
				mCanvas.CurrentY = (float)((double)mCanvas.CurrentY + iv.lam_hgt);
				mCanvas.Line((float)((num - num2) / 2.0), 0f, (float)(0.0 - (num7 + num6 / 3.0 + (num - num2) / 2.0)), (float)(iv.lamgr_hgt - iv.rt_ht_T_sk), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				short num11 = (short)Math.Round(num5 - 1.0);
				for (short num9 = 1; num9 <= num11; num9 = (short)unchecked(num9 + 1))
				{
					mCanvas.Line((float)((0.0 - num6) / 3.0), (float)(0.0 - (iv.lamgr_hgt - iv.rt_ht_T_sk)), (float)(0.0 - num7 - num6 / 3.0 * 2.0), (float)(iv.lamgr_hgt - iv.rt_ht_T_sk), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				}
				mCanvas.Line((float)((0.0 - num6) / 3.0), (float)(0.0 - (iv.lamgr_hgt - iv.rt_ht_T_sk)), (float)(0.0 - (num7 + num6 / 3.0 + (num - num2) / 2.0)), (float)(iv.lamgr_hgt - iv.rt_ht_T_sk), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				short num12 = (short)Math.Round(num5);
				for (short num9 = 1; num9 <= num12; num9 = (short)unchecked(num9 + 1))
				{
					träger_slmt(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num2 / 2.0 - (num7 + num6) * (double)num9 + num6 / 2.0, aPosY + iv.h_ringk + iv.ablaufkanal_hgt, iv);
				}
				Supply(0);
				double num13 = (iv.diam - num) / 2.0 + (iv.diam - num) / 6.0;
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0), (float)(aPosY + iv.h_ringk + iv.rt_ht_T_sk + iv.ablaufkanal_hgt), (float)(0.0 - num13), (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0), (float)(aPosY + iv.h_ringk + iv.rt_ht_T_sk + iv.ablaufkanal_hgt), (float)num13, (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
			}
		}

		private void Draw_SLR_SLM(CInternalVars iv, double aDiamU, double aPosX, double aPosY)
		{
			double diam = iv.diam;
			double num = aDiamU * 0.85;
			double num2 = iv.get_posx4_E((short)6) - iv.get_posx3_E((short)6);
			if (num > 0.85 * iv.diam)
			{
				num = 0.85 * iv.diam;
			}
			if (Operators.CompareString(iv.liqdroff_type_f, "NONE", TextCompare: false) != 0)
			{
				double num3 = iv.liqdroff_diam_f / 1000.0;
			}
			Draw_Bottom_SL(iv, aDiamU, aPosX, aPosY);
			mCanvas.Line((float)(aPosX + (aDiamU - num) / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), 0f, (float)iv.h_ringk, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)num, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.h_ringk), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			Supply(iv.supply_sm_f);
			mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num / 2.0 - 0.02), (float)(aPosY + iv.h_ringk + iv.lam_hgt - 0.02 + iv.ablaufkanal_hgt), 0.02f, 0.02f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			if (iv.lam_abst < 2.0 * (mdlSulcolGlobals.gProject.Column.SketchParams.scx / 200.0))
			{
				double num4 = iv.lam_br / iv.lam_abst;
				iv.lam_abst = 2.0 * (mdlSulcolGlobals.gProject.Column.SketchParams.scx / 200.0);
				iv.lam_br = num4 * 2.0 * (mdlSulcolGlobals.gProject.Column.SketchParams.scx / 200.0);
			}
			mCanvas.Line(0f, 0f, (float)(iv.lam_abst - iv.lam_br), (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)iv.lam_br, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)iv.lam_wehrhgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			double num5 = iv.lam_abst + (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num / 2.0);
			double num6;
			for (num6 = num5; num6 < mdlSulcolGlobals.gProject.Column.SketchParams.strtx - (iv.lam_abst + iv.lam_abst / 2.0); num6 += iv.lam_abst)
			{
				mCanvas.Line(-0.02f, (float)(iv.lam_hgt - iv.lam_wehrhgt - 0.02), 0.02f, 0.02f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(iv.lam_abst - iv.lam_br), (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)iv.lam_br, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)iv.lam_wehrhgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
			mCanvas.Line(0f, (float)((iv.lam_hgt - iv.lam_wehrhgt) / 2.0), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num6), (float)(3.0 * (iv.lam_hgt - iv.lam_wehrhgt) / 4.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num / 2.0 + 0.02), (float)(aPosY + iv.h_ringk + iv.lam_hgt - 0.02 + iv.ablaufkanal_hgt), -0.02f, 0.02f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)(0.0 - (iv.lam_abst - iv.lam_br)), (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)(0.0 - iv.lam_br), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)iv.lam_wehrhgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			num5 = mdlSulcolGlobals.gProject.Column.SketchParams.strtx + num / 2.0 - iv.lam_abst;
			for (num6 = num5; num6 > mdlSulcolGlobals.gProject.Column.SketchParams.strtx + (iv.lam_abst + iv.lam_abst / 2.0); num6 -= iv.lam_abst)
			{
				mCanvas.Line(0.02f, (float)(iv.lam_hgt - iv.lam_wehrhgt - 0.02), 0.02f, 0.02f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(0.0 - (iv.lam_abst - iv.lam_br)), (float)(0.0 - (iv.lam_hgt - iv.lam_wehrhgt)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(0.0 - iv.lam_wehrhgt), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, (float)(0.0 - iv.lam_br), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)iv.lam_wehrhgt, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			}
			mCanvas.Line(0f, (float)((iv.lam_hgt - iv.lam_wehrhgt) / 2.0), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num6), (float)(3.0 * (iv.lam_hgt - iv.lam_wehrhgt) / 4.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			Supply(0);
		}

		private void Draw_Sammler(CInternalVars iv)
		{
			if ((iv.diam != iv.diam_alt) & (iv.sec != iv.maxsec))
			{
				DrawLineRegardingElements(iv.NextSec().get_posx_E((short)10), iv.NextSec().get_posx_E((short)10) + iv.diam_alt, iv.get_posy_E((short)4));
				if (Operators.CompareString(iv.rt_txt_f, "NONE", TextCompare: false) != 0)
				{
					DrawLineRegardingElements(iv.get_posx_E((short)4), iv.get_posx_E((short)4) + iv.diam, iv.get_posy_E((short)4) + iv.dy_konus);
				}
			}
		}

		private void Draw_Abflussrohr(CInternalVars iv, double aDiamK, double aDiamU, double aPosX, double aPosY)
		{
			float num = (float)Math.Tan(Math.PI / 60.0);
			float num2 = (float)Math.Sin(Math.PI / 60.0);
			float num3 = (float)Math.Tan(1.6231562043547265);
			float num4 = (float)Math.Sin(1.6231562043547265);
			float num5 = (float)Math.Cos(1.6231562043547265);
			Supply(0);
			if ((iv.sm_index_f == 6) | ((short)(0 - (iv.NextSec().mixbed_f ? 1 : 0)) == 1) | (iv.anz_abflr_sm == 0))
			{
				Draw_Sammler(iv);
			}
			else if ((iv.sm_index_f < 4) | (iv.sm_index_f > 7) | ((Operators.CompareString(iv.sm_txt_f, "SKP", TextCompare: false) == 0) & (iv.anz_abflr_sm != 0)))
			{
				if (iv.sec < iv.maxsec)
				{
					mCanvas.LineDashed((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + aDiamK / 2.0), (float)(aPosY + iv.ablaufkanal_hgt + 0.5 * iv.d_abfl_sm), (float)((0.0 - aDiamK) / 2.0), (float)(0.0 - (double)num * aDiamK / 2.0), Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + aDiamK / 2.0), (float)(aPosY + iv.ablaufkanal_hgt + iv.d_abfl_sm), (float)(-0.5 * (aDiamK / 2.0 + iv.d_abfl_sm / 2.0)), (float)(-0.5 * ((double)num * (aDiamK / 2.0 + iv.d_abfl_sm / 2.0))), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)((0.0 - iv.d_abfl_sm) / 40.0), (float)((double)num3 * (0.0 - iv.d_abfl_sm) / 40.0), (float)(2.0 * iv.d_abfl_sm / 40.0 - (double)num5 * iv.d_abfl_sm), (float)((double)(2f * num3) * iv.d_abfl_sm / 40.0 - (double)num4 * iv.d_abfl_sm), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)((0.0 - iv.d_abfl_sm) / 5.0), (float)((double)(0f - num2) * (iv.d_abfl_sm / 5.0)), (float)(-2.0 * iv.d_abfl_sm / 40.0 + (double)num5 * iv.d_abfl_sm), (float)((double)(-2f * num3) * iv.d_abfl_sm / 40.0 + (double)num4 * iv.d_abfl_sm), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(iv.d_abfl_sm / 40.0), (float)((double)num3 * iv.d_abfl_sm / 40.0), (float)(-0.5 * (aDiamK / 2.0 + iv.d_abfl_sm / 2.0) + iv.d_abfl_sm / 5.0), (float)(-0.5 * ((double)num * (aDiamK / 2.0 + iv.d_abfl_sm / 2.0)) + (double)num2 * (iv.d_abfl_sm / 5.0)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
					switch (iv.vt_index_f)
					{
					case 0:
					case 1:
					case 8:
					case 9:
					case 10:
					case 20:
					case 25:
					case 28:
					case 33:
					case 34:
						mCanvas.DrawStyle = DashStyle.Dot;
						mCanvas.Line(0f, 0f, 0f, (float)((0.0 - iv.h_HK_vtf) / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, (float)iv.d_abfl_sm, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, 0f, (float)(iv.h_HK_vtf / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.DrawStyle = DashStyle.Solid;
						break;
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 18:
					case 19:
					case 22:
					case 23:
					case 24:
					case 26:
					case 27:
					case 29:
					case 30:
					case 31:
					case 32:
						mCanvas.DrawStyle = DashStyle.Dot;
						mCanvas.Line(0f, 0f, 0f, (float)((0.0 - iv.h_AK_vtf) / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, (float)iv.d_abfl_sm, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.Line(0f, 0f, 0f, (float)(iv.h_AK_vtf / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						mCanvas.DrawStyle = DashStyle.Solid;
						break;
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 21:
					case 35:
						mCanvas.Line(0f, 0f, (float)iv.d_abfl_sm, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						break;
					}
					mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + aDiamK / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(0.0 - (aDiamK / 2.0 - iv.d_abfl_sm / 2.0)), (float)(0.0 - (double)num * (aDiamK / 2.0 - iv.d_abfl_sm / 2.0)), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)(0.0 - iv.d_abfl_sm), (float)iv.d_abfl_sm, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line((float)iv.d_abfl_sm, (float)(0.0 - iv.d_abfl_sm), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.d_abfl_sm / 2.0), (float)(iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)), aPt1RelativeToCurrentLoc: true);
				}
				if (iv.anz_abflr_sm == 2)
				{
					mCanvas.Line((float)(aPosX + (aDiamU / 2.0 - aDiamK / 2.0)), (float)(aPosY + iv.ablaufkanal_hgt + iv.d_abfl_sm), (float)(aDiamK / 2.0 - iv.d_abfl_sm / 2.0), (float)(0.0 - (double)num * (aDiamK / 2.0 - iv.d_abfl_sm / 2.0)), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.Line((float)(aPosX + (aDiamU / 2.0 - aDiamK / 2.0)), (float)(aPosY + iv.ablaufkanal_hgt), (float)(aDiamK / 2.0 - iv.d_abfl_sm / 2.0), (float)(0.0 - (double)num * (aDiamK / 2.0 - iv.d_abfl_sm / 2.0)), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					mCanvas.LineDashed((float)(aPosX + (aDiamU / 2.0 - aDiamK / 2.0)), (float)(aPosY + iv.ablaufkanal_hgt + iv.d_abfl_sm / 2.0), (float)(aDiamK / 2.0 - iv.d_abfl_sm / 2.0), (float)(0.0 - (double)num * (aDiamK / 2.0 - iv.d_abfl_sm / 2.0)), Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				}
			}
			else
			{
				if (iv.sec == iv.maxsec || iv.anz_abflr_sm != 1)
				{
					return;
				}
				Supply(iv.supply_sm_f);
				if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
				{
					if (iv.sk_anzbm_f % 2 == 0)
					{
						mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)));
					}
					else
					{
						mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)));
					}
				}
				else
				{
					mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.d_abfl_sm / 2.0), (float)(iv.NextSec().get_posy_E((short)12) + iv.NextSec().get_hgt_E((short)12)));
				}
				switch (iv.NextSec().vt_index_f)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 18:
				case 19:
				case 20:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
					mCanvas.DrawStyle = DashStyle.Dot;
					mCanvas.Line(0f, 0f, 0f, (float)((0.0 - iv.NextSec().h_HK_vtf) / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)iv.d_abfl_sm, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(iv.NextSec().h_HK_vtf / 2000.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.DrawStyle = DashStyle.Solid;
					break;
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 21:
				case 35:
					mCanvas.Line(0f, 0f, (float)iv.d_abfl_sm, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					break;
				}
				if (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) == 0)
				{
					if (iv.sk_anzbm_f % 2 == 0)
					{
						mCanvas.Line(0f, 0f, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
					}
					else
					{
						mCanvas.Line(0f, 0f, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
					}
				}
				else
				{
					mCanvas.CurrentX = (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.d_abfl_sm / 2.0);
					mCanvas.Line(0f, 0f, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.d_abfl_sm / 2.0), (float)(aPosY + iv.ablaufkanal_hgt), aPt1RelativeToCurrentLoc: true);
				}
			}
		}

		private void Draw_GasFeeds(CInternalVars iv, double aPosY, double aDiam, string aGasFeedType, string aPosition = "right")
		{
			if (Operators.CompareString(aGasFeedType, "NONE", TextCompare: false) != 0)
			{
				double num = ((iv.sec != iv.maxsec) ? iv.diam_alt : iv.diam);
				double aPosX = ((Operators.CompareString(aPosition, "left", TextCompare: false) != 0) ? (mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0) : (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0));
				double nozzleLength = mdlInternalsCalc.GetNozzleLength(num);
				switch (aGasFeedType)
				{
				case "GD":
					Draw_GD(iv, aPosX, aPosY, nozzleLength, aDiam, aPosition);
					break;
				case "GDP":
				case "GDPH":
					Draw_GDP(iv, aPosX, aPosY, nozzleLength, aDiam, aPosition);
					break;
				case "GIO":
					Draw_GIO(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "GIG":
					Draw_GIG(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "GIV":
					Draw_GIV(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				}
			}
		}

		private void Draw_LiquidFeeds(CInternalVars iv, double aPosY, double aDiam, string aLiquidFeedType, string aPosition = "left")
		{
			if (Operators.CompareString(aLiquidFeedType, "NONE", TextCompare: false) != 0)
			{
				double num = ((iv.sec != iv.maxsec) ? iv.diam_alt : iv.diam);
				double aPosX = ((iv.sec == iv.maxsec) ? (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0) : ((iv.diam != iv.diam_alt) ? (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam_alt / 2.0) : (mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0)));
				double nozzleLength = mdlInternalsCalc.GetNozzleLength(num);
				switch (aLiquidFeedType)
				{
				case "LD":
					Draw_LD(iv, aPosX, aPosY, nozzleLength, aDiam, aPosition);
					break;
				case "LTE":
					Draw_LTE(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "LDP":
					Draw_LDP(iv, aPosX, aPosY, nozzleLength, aDiam, aPosition);
					break;
				case "LTT":
					Draw_LTT(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "LTH":
					Draw_LTH(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "LTS":
					Draw_LTS(iv, aPosX, aPosY, nozzleLength, aDiam, num, aPosition);
					break;
				case "False DC":
					break;
				}
			}
		}

		private void Draw_LiquidDrawOffs(CInternalVars iv, double aPosX1, double aPosX2, double aPosY, double aDiam, string aDrawOffType, string aPosition = "left")
		{
			if (Operators.CompareString(aDrawOffType, "NONE", TextCompare: false) != 0)
			{
				DrawCollectorNozzle(aPosX1, aPosX2, aPosY, aDiam, iv, aPosition);
			}
		}

		private void Draw_GasDrawOffs(CInternalVars iv, double aPosX, double aPosY, double aNozzleDiam, string aDrawOffType, string aPosition = "right")
		{
			if (Operators.CompareString(aDrawOffType, "NONE", TextCompare: false) != 0)
			{
				DrawGasDrawoff(iv, aPosX, aPosY, aNozzleDiam, aDrawOffType, aIsTraySpacing: true, aPosition);
			}
		}

		private void Draw_GD(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, string aPosition = "right")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (2.5 * aLength)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_GDP(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, string aPosition = "right")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, (float)(1.0 / 12.0 * aDiam), (float)((double)multipleFaktor * (2.0 / 3.0 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(-1.1666666666666667 * aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (1.0 / 6.0 * aDiam)), (float)(1.1666666666666667 * aDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * (-1.0 / 6.0 * aDiam)), (float)(-1.1666666666666667 * aDiam), (float)((double)multipleFaktor * (-2.0 / 3.0 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, (float)(1.0833333333333333 * aDiam), 0f, (float)iv.feed_abst_G_E, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (2.0 * aLength)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_GIG(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, double aColumnDiam, string aPosition = "right")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double num = (aColumnDiam - 0.36) / 21.0;
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * ((aColumnDiam - 0.02) / 8.0)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			double num2 = mCanvas.CurrentY;
			double num3 = mCanvas.CurrentX;
			mCanvas.Line(0f, 0.025f, (float)((double)multipleFaktor * 0.02), (float)(0.0 - (aDiam + 0.05)), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * -0.02), 0.025f, (float)aPosX, (float)(aPosY + iv.feed_abst_E_G), aPt1RelativeToCurrentLoc: true);
			mCanvas.PSet((float)(num3 + (double)multipleFaktor * 0.02), (float)num2, Color.Black);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * ((aColumnDiam - 0.02) / 24.0)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			num2 = mCanvas.CurrentY;
			num3 = mCanvas.CurrentX;
			mCanvas.Line(0f, (float)(0.0 - aDiam), (float)((double)multipleFaktor * (0.0 - (aColumnDiam - 0.02) / 24.0)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.PSet((float)num3, (float)(num2 + 0.03), Color.Black);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (aColumnDiam / 3.0)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (aDiam + 0.06)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			short num4 = 1;
			checked
			{
				do
				{
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - num)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, 0.02f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * -0.02), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, -0.02f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					num4 = (short)unchecked(num4 + 1);
				}
				while (num4 <= 6);
				mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - num)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.Line(0f, 0f, 0f, (float)(aDiam + 0.06), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (2.5 * aLength)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private void Draw_GIO(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, double aColumnDiam, string aPosition = "right")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, (float)(0.0 - aDiam), (float)((double)multipleFaktor * (aColumnDiam / 2.0 - aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.5 * aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (1.5 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(-0.5 * aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.3 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)aDiam, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (-0.5 * aDiam - 0.5 * aColumnDiam - 0.3 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (1.5 * aLength + aColumnDiam / 2.0 - aDiam)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_GIV(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, double aColumnDiam, string aPosition = "right")
		{
			double num = 0.25;
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			double num2 = mCanvas.CurrentY;
			mCanvas.PSet((float)aPosX, (float)num2, Color.White);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (aColumnDiam / 8.0 * 7.0)), (float)(0.0 - aDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.PSet((float)aPosX, (float)num2, Color.White);
			for (; num < aColumnDiam / 8.0 * 7.0; num += 0.25)
			{
				mCanvas.Line((float)((double)multipleFaktor * 0.25), 0f, 0f, (float)(0.0 - aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
				mCanvas.PSet(mCanvas.CurrentX, (float)((double)mCanvas.CurrentY + aDiam), Color.White);
			}
			mCanvas.PSet((float)aPosX, mCanvas.CurrentY, Color.White);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (1.5 * aLength + aColumnDiam / 8.0 * 7.0)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_LD(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (2.5 * aLength)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_LTE(CInternalVars iv, double aPosX, double aPosY, double aNozzleLength, double aDiam, double aColumnDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double num = aPosY + iv.feed_abst_E_G;
			mCanvas.Line((float)(aPosX + (double)multipleFaktor * (0.8 * aColumnDiam - aDiam)), (float)(aPosY + iv.feed_abst_E_G), (float)(aPosX - (double)multipleFaktor * aNozzleLength), (float)(aPosY + iv.feed_abst_E_G));
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)(aPosX + (double)multipleFaktor * (0.8 * aColumnDiam)), (float)(num + aDiam), aPt1RelativeToCurrentLoc: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - (aDiam + aNozzleLength)), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)aNozzleLength, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aNozzleLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (aColumnDiam * 0.8)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_LTT(CInternalVars iv, double aPosX, double aPosY, double aNozzleLength, double aDiam, double aColumnDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double num = aPosY + iv.feed_abst_E_G;
			mCanvas.Line((float)aPosX, (float)num, (float)((double)multipleFaktor * (0.0 - aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aNozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.8 * aColumnDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			double num2 = mCanvas.CurrentX;
			double num3 = mCanvas.CurrentY;
			mCanvas.Line(0f, 0.025f, (float)((double)multipleFaktor * 0.02), (float)(0.0 - (aDiam + 0.05)), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)(num2 + (double)multipleFaktor * 0.02), (float)(num3 - (double)multipleFaktor * (aNozzleLength + aDiam / 2.0)), 0f, 0f, aPt1RelativeToCurrentLoc: true);
			mCanvas.Line(0f, (float)(0.0 - aDiam), (float)((double)multipleFaktor * (0.0 - (aNozzleLength + aDiam / 2.0))), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(-0.02f, 0f, (float)aPosX, (float)(aPosY + iv.feed_abst_E_G), aPt1RelativeToCurrentLoc: true);
			mCanvas.PSet((float)(num2 + (double)multipleFaktor * (0.02 + aNozzleLength + aDiam / 2.0)), (float)(num3 - aDiam / 2.0), Color.White);
			mCanvas.Circle(mCanvas.CurrentX, mCanvas.CurrentY, (float)(aDiam / 2.0));
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aNozzleLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (0.8 * aColumnDiam)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_LTH(CInternalVars iv, double aPosX, double aPosY, double aNozzleLength, double aDiam, double aColumnDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			double num = aPosY + iv.feed_abst_E_G;
			mCanvas.Line((float)aPosX, (float)num, (float)((double)multipleFaktor * (0.0 - aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aNozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.4 * aColumnDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			double num2 = mCanvas.CurrentX;
			double num3 = mCanvas.CurrentY;
			mCanvas.Line(0f, 0.05f, (float)((double)multipleFaktor * 0.02), (float)(0.0 - (aDiam + 0.1)), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.PSet((float)num2, (float)num3);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), 0.025f, (float)((double)multipleFaktor * (0.4 * aColumnDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			num2 = mCanvas.CurrentX;
			num3 = mCanvas.CurrentY;
			mCanvas.Line(0f, 0.025f, (float)((double)multipleFaktor * 0.02), (float)(0.0 - (aDiam + 0.1)), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.PSet((float)num2, (float)num3);
			mCanvas.Line(0f, (float)(0.0 - (aDiam + 0.05)), (float)((double)multipleFaktor * (0.0 - 3.0 * aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line((float)((double)multipleFaktor * -0.02), 0.025f, (float)aPosX, (float)num, aPt1RelativeToCurrentLoc: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aNozzleLength)), (float)(num + 0.5 * aDiam), (float)((double)multipleFaktor * (0.4 * aColumnDiam)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void Draw_LTS(CInternalVars iv, double aPosX, double aPosY, double aNozzleLength, double aDiam, double aColumnDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G), (float)((double)multipleFaktor * (0.0 - aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, -0.025f, (float)((double)multipleFaktor * -0.02), (float)(aDiam + 0.05), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * 0.02), -0.025f, (float)((double)multipleFaktor * aNozzleLength), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.8 * aColumnDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(0.0 - aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			short num = 1;
			checked
			{
				do
				{
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - 1.0 / 3.0 * aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(1.0 / 3.0 * aNozzleLength), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (0.0 - 1.0 / 3.0 * aNozzleLength)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					mCanvas.Line(0f, 0f, 0f, (float)(0.0 - 1.0 / 3.0 * aNozzleLength), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				mCanvas.Line(0f, 0f, (float)aPosX, (float)(aPosY + iv.feed_abst_E_G), aPt1RelativeToCurrentLoc: true);
				mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aNozzleLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (0.6 * aColumnDiam)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			}
		}

		private short GetMultipleFaktor(string aPosition)
		{
			if (Operators.CompareString(aPosition, "right", TextCompare: false) == 0)
			{
				return -1;
			}
			return 1;
		}

		private void sumpf(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			Color aColor = default(Color);
			Color color = default(Color);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					object obj;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (iv.sec != iv.maxsec)
						{
							goto end_IL_0000;
						}
						goto IL_0016;
					case 1287:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_0016;
								case 5:
									goto IL_0025;
								case 6:
									goto IL_0041;
								case 7:
									goto IL_00d0;
								case 8:
									goto IL_0127;
								case 9:
									goto IL_017e;
								case 10:
									goto IL_01d0;
								case 11:
									goto IL_0223;
								case 12:
									goto IL_027d;
								case 13:
									goto IL_02e8;
								case 14:
									goto IL_0343;
								case 16:
									goto IL_0393;
								case 17:
									goto IL_03b0;
								case 18:
									goto end_IL_0000_3;
								case 21:
									num = 21;
									modErrorHandling.ErrorHandler("frmSketch.Sumpf");
									goto case 22;
								case 22:
									num = 22;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 15:
								case 19:
								case 20:
								case 23:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_03b0:
						num = 17;
						obj = Interaction.IIf(Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0, Color.Black, Color.Lime);
						aColor = ((obj != null) ? ((Color)obj) : color);
						break;
						IL_0016:
						num = 4;
						mCanvas.DrawStyle = DashStyle.Solid;
						goto IL_0025;
						IL_0025:
						num = 5;
						if (mdlSulcolGlobals.gProject.Column.SketchParams.sumpf_visible)
						{
							goto IL_0041;
						}
						goto IL_0393;
						IL_0041:
						num = 6;
						mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 0.005 * mdlSulcolGlobals.gProject.Column.SketchParams.scx), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strty - 1.0 / 270.0 * mdlSulcolGlobals.gProject.Column.SketchParams.scy), (float)(0.425 * iv.diam), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_00d0;
						IL_00d0:
						num = 7;
						mCanvas.Line((float)(-0.075 * iv.diam), (float)(-1.0 / 270.0 * mdlSulcolGlobals.gProject.Column.SketchParams.scy), (float)(-0.3 * iv.diam), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_0127;
						IL_0127:
						num = 8;
						mCanvas.Line((float)(0.05 * iv.diam), (float)(-1.0 / 270.0 * mdlSulcolGlobals.gProject.Column.SketchParams.scy), (float)(0.175 * iv.diam), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_017e;
						IL_017e:
						num = 9;
						mCanvas.Line((float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)mdlSulcolGlobals.gProject.Column.SketchParams.strty, (float)(iv.diam / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_01d0;
						IL_01d0:
						num = 10;
						mCanvas.Line((float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)mdlSulcolGlobals.gProject.Column.SketchParams.strty, (float)((0.0 - iv.diam) / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_0223;
						IL_0223:
						num = 11;
						mCanvas.Circle((float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)mdlSulcolGlobals.gProject.Column.SketchParams.strty, (float)(iv.diam / 2.0), aCenterIsRelativeToCurrentLoc: false, 0f, -(float)Math.PI, 0.5f);
						goto IL_027d;
						IL_027d:
						num = 12;
						mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.stU_diam / 2.0), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strty - iv.ellipse_y_sumpf), 0f, (float)((0.0 - iv.stU_diam) * 0.7), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_02e8;
						IL_02e8:
						num = 13;
						mCanvas.Line((float)((0.0 - iv.stU_diam) / 3.0), 0f, (float)(5.0 * iv.stU_diam / 3.0), (float)((0.0 - iv.stU_diam) / 10.0), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_0343;
						IL_0343:
						num = 14;
						mCanvas.Line((float)((0.0 - iv.stU_diam) / 3.0), (float)(iv.stU_diam / 10.0), 0f, (float)(iv.stU_diam * 0.7), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto end_IL_0000;
						IL_0393:
						num = 16;
						if (mdlSulcolGlobals.gProject.Column.SketchParams.sumpf_visible)
						{
							goto end_IL_0000;
						}
						goto IL_03b0;
						end_IL_0000_3:
						break;
					}
					num = 18;
					mCanvas.LineDashed((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diamf / 2.0), (float)iv.get_posy_E((short)1), (float)(iv.diamf + 3.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), 0f, aColor, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
					break;
					end_IL_0000_2:;
				}
				catch (object obj2) when (obj2 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj2);
					try0000_dispatch = 1287;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void träger(CInternalVars iv)
		{
			iv.h_beam = iv.get_hgt_E((short)8);
			double num = iv.get_posy_E((short)8);
			double num2 = iv.get_posx_E((short)8);
			if (!((iv.anz_beam != 0) & (Operators.CompareString(iv.sm_txt_f, "SKT", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(iv.sm_txt_f, 4), "SLMT", TextCompare: false) != 0)))
			{
				return;
			}
			Supply(iv.supply_rb_f);
			if ((Operators.CompareString(iv.rt_txt_f, "TEC", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "TEG", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "TGK", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "TSK", TextCompare: false) == 0))
			{
				if (iv.anz_beam == 1)
				{
					mCanvas.Line((float)(num2 + iv.diam / 2.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				}
				else if (iv.anz_beam == 2)
				{
					mCanvas.Line((float)(num2 + iv.diam / 3.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 2.0 / 3.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				}
				else if (iv.anz_beam == 3)
				{
					mCanvas.Line((float)(num2 + iv.diam / 4.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 2.0 / 4.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 3.0 / 4.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				}
				else if (iv.anz_beam == 4)
				{
					mCanvas.Line((float)(num2 + iv.diam / 5.0 - 0.015), (float)num, 0.03f, (float)(0.0 - iv.h_beam), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 2.0 / 5.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 3.0 / 5.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
					mCanvas.Line((float)(num2 + iv.diam * 4.0 / 5.0 - 0.015), (float)num, 0.03f, (float)iv.h_beam, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
				}
			}
			else if (iv.anz_beam == 1)
			{
				I_träger(num2 + iv.diam / 2.0, num, iv);
			}
			else if (iv.anz_beam == 2)
			{
				I_träger(num2 + iv.diam / 3.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 3.0, num, iv);
			}
			else if (iv.anz_beam == 3)
			{
				I_träger(num2 + iv.diam / 4.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 4.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 4.0, num, iv);
			}
			else if (iv.anz_beam == 4)
			{
				I_träger(num2 + iv.diam / 5.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 5.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 5.0, num, iv);
				I_träger(num2 + iv.diam * 4.0 / 5.0, num, iv);
			}
			else if (iv.anz_beam == 5)
			{
				I_träger(num2 + iv.diam / 6.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 6.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 6.0, num, iv);
				I_träger(num2 + iv.diam * 4.0 / 6.0, num, iv);
				I_träger(num2 + iv.diam * 5.0 / 6.0, num, iv);
			}
			else if (iv.anz_beam == 6)
			{
				I_träger(num2 + iv.diam / 7.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 7.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 7.0, num, iv);
				I_träger(num2 + iv.diam * 4.0 / 7.0, num, iv);
				I_träger(num2 + iv.diam * 5.0 / 7.0, num, iv);
				I_träger(num2 + iv.diam * 6.0 / 7.0, num, iv);
			}
			else if (iv.anz_beam == 7)
			{
				I_träger(num2 + iv.diam / 8.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 8.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 8.0, num, iv);
				I_träger(num2 + iv.diam * 4.0 / 8.0, num, iv);
				I_träger(num2 + iv.diam * 5.0 / 8.0, num, iv);
				I_träger(num2 + iv.diam * 6.0 / 8.0, num, iv);
				I_träger(num2 + iv.diam * 7.0 / 8.0, num, iv);
			}
			else if (iv.anz_beam == 8)
			{
				I_träger(num2 + iv.diam / 4.0, num, iv);
				I_träger(num2 + iv.diam * 2.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 3.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 4.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 5.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 6.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 7.0 / 9.0, num, iv);
				I_träger(num2 + iv.diam * 8.0 / 9.0, num, iv);
			}
			Supply(0);
		}

		private void tragrost(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double num6 = default(double);
			double num7 = default(double);
			string rt_txt_f = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						if (iv.rt_index_f == 4)
						{
							goto end_IL_0000;
						}
						goto IL_0011;
					case 2155:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000_2;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 3:
								case 4:
									goto IL_0011;
								case 5:
									goto IL_001d;
								case 6:
									goto IL_0031;
								case 7:
									goto IL_0057;
								case 8:
									goto IL_008e;
								case 9:
									goto IL_00d3;
								case 11:
									goto IL_011a;
								case 12:
									goto IL_011e;
								case 13:
									goto IL_015a;
								case 10:
								case 14:
								case 15:
									goto IL_019e;
								case 17:
									goto IL_01ae;
								case 18:
									goto IL_01b2;
								case 19:
									goto IL_01ea;
								case 20:
									goto IL_0230;
								case 21:
									goto IL_0272;
								case 22:
									goto IL_0289;
								case 24:
									goto IL_02cb;
								case 25:
									goto IL_02cf;
								case 26:
									goto IL_02fb;
								case 29:
									goto IL_0344;
								case 30:
									goto IL_0348;
								case 31:
									goto IL_0384;
								case 32:
									goto IL_03c8;
								case 23:
								case 27:
								case 28:
								case 33:
								case 34:
									goto IL_03f8;
								case 16:
								case 35:
								case 36:
									goto IL_0403;
								case 37:
									goto IL_0418;
								case 39:
								case 40:
									goto IL_0423;
								case 41:
									goto IL_0459;
								case 42:
									goto IL_049f;
								case 43:
									goto IL_04cd;
								case 44:
									goto IL_04fb;
								case 45:
									goto IL_0528;
								case 46:
									goto IL_0567;
								case 47:
									goto IL_0594;
								case 48:
									goto IL_05c2;
								case 50:
									goto IL_05f4;
								case 51:
									goto IL_0607;
								case 52:
									goto IL_063c;
								case 54:
									goto IL_0678;
								case 55:
									goto IL_068b;
								case 57:
								case 58:
									goto IL_06c4;
								case 38:
								case 49:
								case 53:
								case 56:
								case 59:
								case 60:
									goto end_IL_0000_3;
								case 62:
									num = 62;
									modErrorHandling.ErrorHandler("frmSketch.tragrost");
									goto case 63;
								case 63:
									num = 63;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000_2;
								case 2:
								case 61:
								case 64:
									goto end_IL_0000;
								}
								break;
							}
							goto default;
						}
						IL_05c2:
						num = 48;
						mCanvas.Line(0f, 0f, 0f, (float)(num5 / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						break;
						IL_0011:
						num = 4;
						num6 = iv.get_hgt_E((short)9);
						goto IL_001d;
						IL_001d:
						num = 5;
						num5 = iv.heightrtf / 1000.0;
						goto IL_0031;
						IL_0031:
						num = 6;
						if ((iv.rt_index_f == 0) & (iv.diam <= 0.5))
						{
							goto IL_0057;
						}
						goto IL_01ae;
						IL_0057:
						num = 7;
						if ((Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) == 0))
						{
							goto IL_008e;
						}
						goto IL_011a;
						IL_008e:
						num = 8;
						mCanvas.Line((float)iv.get_posx_E((short)9), (float)(iv.get_posy_E((short)9) + num6 - 1.0 / 3.0 * num5), (float)iv.b_lug, (float)(0.0 - iv.h_lug), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_00d3;
						IL_00d3:
						num = 9;
						mCanvas.Line((float)(iv.diam - 2.0 * iv.b_lug), 0f, (float)iv.b_lug, (float)iv.h_lug, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_019e;
						IL_011a:
						num = 11;
						goto IL_011e;
						IL_011e:
						num = 12;
						mCanvas.Line((float)iv.get_posx_E((short)9), (float)(iv.get_posy_E((short)9) + num6 - num5), (float)iv.b_lug, (float)(0.0 - iv.h_lug), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_015a;
						IL_015a:
						num = 13;
						mCanvas.Line((float)(iv.diam - 2.0 * iv.b_lug), 0f, (float)(0.0 - iv.b_lug), (float)(0.0 - iv.h_lug), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_019e;
						IL_019e:
						num = 15;
						num7 = iv.b_lug;
						goto IL_0403;
						IL_01ae:
						num = 17;
						goto IL_01b2;
						IL_01b2:
						num = 18;
						if ((Operators.CompareString(Strings.Left(iv.rt_txt_f, 3), "TSB", TextCompare: false) == 0) | (Operators.CompareString(iv.rt_txt_f, "TEB", TextCompare: false) == 0))
						{
							goto IL_01ea;
						}
						goto IL_0344;
						IL_01ea:
						num = 19;
						mCanvas.Line((float)iv.get_posx_E((short)9), (float)(iv.get_posy_E((short)9) + num6 - 1.0 / 3.0 * num5), (float)iv.b_ring, (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_0230;
						IL_0230:
						num = 20;
						mCanvas.Line((float)(iv.diam - 2.0 * iv.b_ring), 0f, (float)iv.b_ring, (float)iv.h_ring, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
						goto IL_0272;
						IL_0272:
						num = 21;
						if (iv.h_ring > 2.0 / 3.0 * num5)
						{
							goto IL_0289;
						}
						goto IL_02cb;
						IL_0289:
						num = 22;
						mCanvas.Line(0f, (float)(0.0 - iv.h_ring), (float)(0.0 - iv.diam + 2.0 * iv.b_ring), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_03f8;
						IL_02cb:
						num = 24;
						goto IL_02cf;
						IL_02cf:
						num = 25;
						mCanvas.Line((float)(0.0 - iv.b_ring), (float)(0.0 - iv.h_ring), -0.02f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_02fb;
						IL_02fb:
						num = 26;
						mCanvas.Line((float)(0.0 - iv.diam + 2.0 * iv.b_ring + 0.02), 0f, 0.02f, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_03f8;
						IL_0344:
						num = 29;
						goto IL_0348;
						IL_0348:
						num = 30;
						mCanvas.Line((float)iv.get_posx_E((short)9), (float)(iv.get_posy_E((short)9) + num6 - num5), (float)iv.b_ring, (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_0384;
						IL_0384:
						num = 31;
						mCanvas.Line((float)(iv.get_posx_E((short)9) + iv.diam), (float)(iv.get_posy_E((short)9) + num6 - num5), (float)(0.0 - iv.b_ring), (float)(0.0 - iv.h_ring), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_03c8;
						IL_03c8:
						num = 32;
						DrawLineRegardingElements(iv.get_posx_E((short)9) + iv.b_ring, iv.get_posx_E((short)9) + iv.diam, iv.get_posy_E((short)9));
						goto IL_03f8;
						IL_03f8:
						num = 34;
						num7 = iv.b_ring;
						goto IL_0403;
						IL_0403:
						num = 36;
						Supply(Math.Abs(iv.supply_rt_f));
						goto IL_0418;
						IL_0418:
						num = 37;
						rt_txt_f = iv.rt_txt_f;
						goto IL_0423;
						IL_0423:
						num = 40;
						switch (rt_txt_f)
						{
						case "TEB":
						case "TSB":
						case "TSBD":
							break;
						default:
							goto IL_05f4;
						}
						goto IL_0459;
						IL_05f4:
						num = 50;
						if (Operators.CompareString(rt_txt_f, "EMS", TextCompare: false) == 0)
						{
							goto IL_0607;
						}
						goto IL_0678;
						IL_0607:
						num = 51;
						mCanvas.Line((float)iv.get_posx_E((short)9), (float)(iv.get_posy_E((short)9) + num6), (float)iv.diam, (float)(0.0 - num5), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						goto IL_063c;
						IL_063c:
						num = 52;
						zeichneZikZak(iv.get_posx_E((short)9), iv.diam, iv.get_posy_E((short)9) + num6 - num5, num5, 0.1);
						break;
						IL_0678:
						num = 54;
						if (Operators.CompareString(rt_txt_f, "GIS", TextCompare: false) == 0)
						{
							goto IL_068b;
						}
						goto IL_06c4;
						IL_068b:
						num = 55;
						zeichneZikZak(iv.get_posx_E((short)9), iv.diam, iv.get_posy_E((short)9) + num6 - num5, num5, 0.3, -1.0);
						break;
						IL_06c4:
						num = 58;
						mCanvas.Line((float)(iv.get_posx_E((short)9) + iv.diam / 28.0), (float)(iv.get_posy_E((short)9) + num6), (float)(iv.diam * 26.0 / 28.0), (float)(0.0 - num5), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
						break;
						IL_0459:
						num = 41;
						mCanvas.Line((float)(iv.get_posx_E((short)9) + 0.01), (float)(iv.get_posy_E((short)9) + num6), (float)(iv.diam - 0.02), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
						goto IL_049f;
						IL_049f:
						num = 42;
						mCanvas.Line(0f, 0f, 0f, (float)((0.0 - num5) / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_04cd;
						IL_04cd:
						num = 43;
						mCanvas.Line(0f, 0f, (float)(0.0 - num7 - 0.01), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_04fb;
						IL_04fb:
						num = 44;
						mCanvas.Line(0f, 0f, 0f, (float)(-2.0 / 3.0 * num5), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_0528;
						IL_0528:
						num = 45;
						mCanvas.Line(0f, 0f, (float)(0.0 - iv.diam + 2.0 * num7 + 0.04), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_0567;
						IL_0567:
						num = 46;
						mCanvas.Line(0f, 0f, 0f, (float)(2.0 / 3.0 * num5), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_0594;
						IL_0594:
						num = 47;
						mCanvas.Line(0f, 0f, (float)(0.0 - num7 - 0.01), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
						goto IL_05c2;
						end_IL_0000_3:
						break;
					}
					num = 60;
					Supply(0);
					break;
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 2155;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void verteiler(CInternalVars iv)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			double num6 = default(double);
			int num2 = default(int);
			int num3 = default(int);
			double num5 = default(double);
			double h_vt_fuss = default(double);
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num14 = default(double);
			double num15 = default(double);
			short vt_anzrohre_f = default(short);
			short num16 = default(short);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			double num20 = default(double);
			float num21 = default(float);
			float aY = default(float);
			short num22 = default(short);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			double num32 = default(double);
			short num33 = default(short);
			double num34 = default(double);
			double num35 = default(double);
			short num36 = default(short);
			double num37 = default(double);
			double num38 = default(double);
			double num39 = default(double);
			double num40 = default(double);
			double b_beam = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							num6 = iv.get_posy_E((short)12);
							goto IL_000d;
						case 13488:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
									case 376:
										break;
									case 2:
										goto IL_000d;
									case 3:
										goto IL_001a;
									case 4:
										goto IL_002e;
									case 5:
										goto IL_003f;
									case 6:
										goto IL_0050;
									case 8:
										goto IL_005f;
									case 9:
										goto IL_0062;
									case 12:
										goto IL_0077;
									case 13:
										goto IL_007b;
									case 7:
									case 10:
									case 11:
									case 14:
									case 15:
										goto IL_0089;
									case 16:
										goto IL_0096;
									case 17:
										goto IL_00a8;
									case 18:
									case 19:
									case 20:
										goto IL_00b3;
									case 21:
										goto IL_010b;
									case 22:
										goto IL_013a;
									case 25:
										goto IL_016f;
									case 26:
										goto IL_0173;
									case 27:
										goto IL_0181;
									case 28:
										goto IL_0191;
									case 30:
									case 32:
										goto IL_0245;
									case 33:
										goto IL_025b;
									case 34:
										goto IL_0271;
									case 35:
										goto IL_027d;
									case 36:
										goto IL_028f;
									case 37:
										goto IL_02c3;
									case 38:
										goto IL_02fa;
									case 39:
										goto IL_033f;
									case 40:
										goto IL_0364;
									case 41:
										goto IL_0375;
									case 42:
									case 43:
										goto IL_0384;
									case 44:
										goto IL_0391;
									case 45:
									case 46:
										goto IL_03a7;
									case 47:
										goto IL_0415;
									case 48:
										goto IL_0420;
									case 49:
										goto IL_0435;
									case 52:
									case 53:
										goto IL_0445;
									case 54:
										goto IL_045b;
									case 55:
										goto IL_0467;
									case 56:
										goto IL_0479;
									case 57:
										goto IL_0489;
									case 58:
										goto IL_04a9;
									case 59:
										goto IL_04d4;
									case 60:
										goto IL_04e6;
									case 61:
										goto IL_04fb;
									case 62:
									case 63:
										goto IL_050a;
									case 64:
										goto IL_051f;
									case 65:
									case 66:
										goto IL_052e;
									case 67:
										goto IL_0543;
									case 68:
									case 69:
										goto IL_0568;
									case 70:
										goto IL_057d;
									case 71:
									case 72:
										goto IL_05a2;
									case 73:
									case 74:
									case 75:
										goto IL_05b4;
									case 76:
										goto IL_05e8;
									case 77:
										goto IL_061f;
									case 78:
										goto IL_0664;
									case 79:
										goto IL_0674;
									case 80:
										goto IL_0694;
									case 81:
										goto IL_06e8;
									case 82:
										goto IL_073c;
									case 83:
										goto IL_0787;
									case 84:
										goto IL_07d3;
									case 85:
										goto IL_07f7;
									case 86:
										goto IL_081b;
									case 87:
									case 88:
									case 89:
										goto IL_0840;
									case 90:
										goto IL_084b;
									case 91:
										goto IL_0860;
									case 94:
									case 95:
										goto IL_0870;
									case 96:
										goto IL_087c;
									case 97:
										goto IL_0899;
									case 98:
										goto IL_08a5;
									case 99:
										goto IL_08b7;
									case 100:
										goto IL_08d7;
									case 101:
										goto IL_08ef;
									case 102:
										goto IL_08f6;
									case 103:
										goto IL_090b;
									case 105:
										goto IL_091c;
									case 106:
										goto IL_0920;
									case 104:
									case 107:
									case 108:
										goto IL_092f;
									case 109:
										goto IL_0954;
									case 110:
										goto IL_0963;
									case 112:
										goto IL_0974;
									case 113:
										goto IL_0978;
									case 114:
										goto IL_097f;
									case 115:
										goto IL_098e;
									case 116:
										goto IL_09b3;
									case 117:
										goto IL_09c2;
									case 111:
									case 118:
									case 119:
										goto IL_09d1;
									case 120:
										goto IL_0a16;
									case 121:
										goto IL_0a26;
									case 122:
										goto IL_0a5c;
									case 123:
										goto IL_0a89;
									case 124:
										goto IL_0ad7;
									case 125:
										goto IL_0b08;
									case 127:
										goto IL_0b5e;
									case 128:
										goto IL_0b62;
									case 126:
									case 129:
									case 130:
										goto IL_0b93;
									case 131:
										goto IL_0baa;
									case 132:
										goto IL_0be1;
									case 133:
										goto IL_0c1b;
									case 134:
										goto IL_0c63;
									case 135:
										goto IL_0cab;
									case 136:
										goto IL_0cb9;
									case 137:
										goto IL_0ccc;
									case 138:
										goto IL_0d1c;
									case 139:
										goto IL_0d54;
									case 140:
										goto IL_0d88;
									case 141:
										goto IL_0da6;
									case 142:
										goto IL_0e0f;
									case 143:
									case 144:
										goto IL_0e48;
									case 145:
										goto IL_0e56;
									case 146:
										goto IL_0e6e;
									case 149:
									case 150:
										goto IL_0e81;
									case 151:
										goto IL_0e9a;
									case 152:
										goto IL_0eaa;
									case 154:
										goto IL_0eca;
									case 155:
										goto IL_0ed1;
									case 153:
									case 156:
									case 157:
										goto IL_0ee0;
									case 158:
										goto IL_0ef8;
									case 160:
										goto IL_0f0c;
									case 161:
										goto IL_0f13;
									case 159:
									case 162:
									case 163:
										goto IL_0f25;
									case 164:
										goto IL_0f5b;
									case 165:
										goto IL_0f8f;
									case 166:
										goto IL_0fc4;
									case 167:
										goto IL_0ff1;
									case 168:
										goto IL_102c;
									case 169:
										goto IL_1060;
									case 170:
										goto IL_1095;
									case 171:
										goto IL_10da;
									case 172:
										goto IL_1102;
									case 173:
										goto IL_1129;
									case 174:
										goto IL_1153;
									case 175:
										goto IL_118f;
									case 177:
									case 178:
										goto IL_11a2;
									case 179:
										goto IL_11bb;
									case 180:
										goto IL_11cb;
									case 182:
										goto IL_11eb;
									case 183:
										goto IL_11f2;
									case 181:
									case 184:
									case 185:
										goto IL_1201;
									case 186:
										goto IL_1210;
									case 187:
										goto IL_1228;
									case 189:
										goto IL_123c;
									case 190:
										goto IL_1243;
									case 188:
									case 191:
									case 192:
										goto IL_1255;
									case 193:
										goto IL_128b;
									case 194:
										goto IL_12bf;
									case 195:
										goto IL_12f4;
									case 196:
										goto IL_1335;
									case 197:
										goto IL_1371;
									case 198:
										goto IL_13a6;
									case 199:
										goto IL_13eb;
									case 200:
										goto IL_141d;
									case 201:
										goto IL_144c;
									case 202:
										goto IL_1488;
									case 203:
										goto IL_1502;
									case 204:
										goto IL_1537;
									case 205:
										goto IL_1580;
									case 206:
										goto IL_15e2;
									case 207:
										goto IL_1655;
									case 209:
									case 210:
										goto IL_1668;
									case 211:
										goto IL_1685;
									case 212:
										goto IL_1696;
									case 213:
										goto IL_16b1;
									case 214:
										goto IL_16e6;
									case 215:
										goto IL_170c;
									case 216:
										goto IL_171e;
									case 217:
										goto IL_1739;
									case 218:
										goto IL_174a;
									case 219:
										goto IL_1762;
									case 220:
										goto IL_1776;
									case 223:
										goto IL_17ac;
									case 224:
										goto IL_17c4;
									case 225:
										goto IL_17f9;
									case 226:
										goto IL_181f;
									case 228:
										goto IL_1836;
									case 229:
										goto IL_184e;
									case 230:
										goto IL_1883;
									case 231:
										goto IL_18a9;
									case 221:
									case 222:
									case 227:
									case 232:
									case 233:
										goto IL_18bb;
									case 234:
										goto IL_18d3;
									case 235:
										goto IL_191e;
									case 237:
										goto IL_1951;
									case 238:
										goto IL_196c;
									case 239:
										goto IL_19c8;
									case 240:
										goto IL_19f6;
									case 241:
										goto IL_1a52;
									case 236:
									case 242:
									case 243:
										goto IL_1a80;
									case 244:
										goto IL_1a98;
									case 246:
										goto IL_1ae3;
									case 247:
										goto IL_1aea;
									case 245:
									case 248:
									case 249:
										goto IL_1b18;
									case 250:
										goto IL_1b30;
									case 251:
										goto IL_1b5e;
									case 252:
									case 253:
										goto IL_1b99;
									case 254:
										goto IL_1bab;
									case 255:
										goto IL_1c12;
									case 256:
										goto IL_1c3b;
									case 258:
										goto IL_1c9a;
									case 259:
										goto IL_1ca1;
									case 257:
									case 260:
									case 261:
										goto IL_1cfe;
									case 262:
										goto IL_1d19;
									case 263:
										goto IL_1d95;
									case 264:
										goto IL_1da7;
									case 265:
										goto IL_1e20;
									case 266:
										goto IL_1e44;
									case 267:
										goto IL_1e5b;
									case 269:
										goto IL_1ec5;
									case 270:
										goto IL_1ecc;
									case 271:
										goto IL_1ee4;
									case 272:
										goto IL_1f0f;
									case 273:
										goto IL_1f41;
									case 274:
										goto IL_1f6f;
									case 276:
										goto IL_1f9b;
									case 277:
										goto IL_1fa2;
									case 275:
									case 278:
									case 279:
										goto IL_1fcc;
									case 280:
										goto IL_1fde;
									case 281:
										goto IL_1feb;
									case 282:
										goto IL_201b;
									case 284:
										goto IL_2067;
									case 285:
										goto IL_206e;
									case 288:
										goto IL_20b4;
									case 289:
										goto IL_20bb;
									case 290:
										goto IL_20c8;
									case 283:
									case 286:
									case 287:
									case 291:
									case 292:
									case 293:
										goto IL_20f9;
									case 268:
									case 294:
									case 295:
										goto IL_2110;
									case 296:
										goto IL_2183;
									case 297:
										goto IL_219b;
									case 299:
										goto IL_21af;
									case 300:
										goto IL_21b6;
									case 298:
									case 301:
									case 302:
										goto IL_21c8;
									case 303:
										goto IL_221f;
									case 304:
										goto IL_225f;
									case 305:
										goto IL_22b6;
									case 306:
										goto IL_22f5;
									case 307:
									case 308:
										goto IL_2363;
									case 309:
										goto IL_2376;
									case 310:
										goto IL_23b5;
									case 311:
										goto IL_23ce;
									case 312:
										goto IL_23d9;
									case 313:
										goto IL_23ee;
									case 314:
										goto IL_2409;
									case 315:
										goto IL_241d;
									case 316:
										goto IL_243f;
									case 317:
										goto IL_249d;
									case 318:
										goto IL_24fb;
									case 319:
										goto IL_254e;
									case 320:
										goto IL_2596;
									case 321:
										goto IL_25d8;
									case 322:
									case 323:
									case 324:
										goto IL_2611;
									case 325:
										goto IL_261f;
									case 326:
										goto IL_2645;
									case 327:
									case 328:
										goto IL_2653;
									case 329:
										goto IL_266b;
									case 330:
										goto IL_267b;
									case 331:
										goto IL_2694;
									case 334:
										goto IL_26a4;
									case 335:
										goto IL_26ab;
									case 339:
									case 340:
										goto IL_26be;
									case 341:
										goto IL_26cd;
									case 342:
										goto IL_26dc;
									case 343:
										goto IL_26fe;
									case 344:
										goto IL_2734;
									case 345:
										goto IL_2768;
									case 346:
										goto IL_279d;
									case 347:
										goto IL_27d4;
									case 348:
										goto IL_2812;
									case 349:
										goto IL_2848;
									case 350:
										goto IL_288a;
									case 351:
										goto IL_28d2;
									case 352:
										goto IL_28e9;
									case 353:
										goto IL_2922;
									case 354:
										goto IL_2933;
									case 355:
									case 356:
										goto IL_2964;
									case 357:
										goto IL_297b;
									case 359:
									case 360:
										goto IL_298e;
									case 361:
										goto IL_29a7;
									case 362:
										goto IL_29b9;
									case 363:
										goto IL_29c8;
									case 364:
										goto IL_29da;
									case 365:
										goto IL_2a11;
									case 366:
										goto IL_2a4b;
									case 367:
										goto IL_2a97;
									case 368:
										goto IL_2ad7;
									case 369:
										goto IL_2aea;
									case 370:
										goto IL_2b51;
									case 371:
										goto IL_2b92;
									case 372:
										goto IL_2bbe;
									case 373:
									case 374:
										goto IL_2c00;
									case 375:
										goto IL_2c0e;
									case 377:
										goto IL_2c23;
									case 378:
										goto IL_2c2a;
									case 379:
									case 380:
										goto IL_2c4e;
									case 381:
										goto IL_2c83;
									case 382:
										goto IL_2c98;
									case 385:
									case 386:
										goto IL_2ca8;
									case 387:
										goto IL_2cb6;
									case 388:
										goto IL_2ccb;
									case 29:
									case 50:
									case 51:
									case 92:
									case 93:
									case 147:
									case 148:
									case 176:
									case 208:
									case 332:
									case 333:
									case 336:
									case 337:
									case 338:
									case 358:
									case 383:
									case 384:
									case 389:
									case 390:
									case 391:
										goto IL_2cd9;
									case 392:
										goto IL_2d25;
									case 393:
										goto IL_2d37;
									case 394:
										goto IL_2d54;
									case 395:
										goto IL_2d63;
									case 396:
										goto IL_2d80;
									case 397:
										goto IL_2d93;
									case 398:
										goto IL_2dbc;
									case 399:
										goto IL_2def;
									case 400:
										goto end_IL_0000_2;
									case 405:
										num = 405;
										modErrorHandling.ErrorHandler("frmSketch.verteiler");
										goto case 406;
									case 406:
										num = 406;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 23:
									case 24:
									case 401:
									case 402:
									case 403:
									case 404:
									case 407:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_2d93:
							num = 397;
							I_träger(num5 + iv.diam / 4.0, num6 + h_vt_fuss + num7, iv);
							goto IL_2dbc;
							IL_000d:
							num = 2;
							num8 = iv.get_hgt_E((short)12);
							goto IL_001a;
							IL_001a:
							num = 3;
							if (iv.GetSection().SectionType == CSection.eSectionType.stTRAY)
							{
								goto IL_002e;
							}
							goto IL_016f;
							IL_002e:
							num = 4;
							if (iv.sec != iv.maxsec)
							{
								goto IL_003f;
							}
							goto IL_0077;
							IL_003f:
							num = 5;
							if (iv.diam == iv.diam_alt)
							{
								goto IL_0050;
							}
							goto IL_005f;
							IL_0050:
							num = 6;
							num5 = iv.get_posx_E((short)12);
							goto IL_0089;
							IL_005f:
							num = 8;
							goto IL_0062;
							IL_0062:
							num = 9;
							num5 = iv.NextSec().get_posx_E((short)12);
							goto IL_0089;
							IL_0077:
							num = 12;
							goto IL_007b;
							IL_007b:
							num = 13;
							num5 = iv.get_posx_E((short)12);
							goto IL_0089;
							IL_0089:
							num = 15;
							if (iv.sec == 1)
							{
								goto IL_0096;
							}
							goto IL_00b3;
							IL_0096:
							num = 16;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_00a8;
							}
							goto IL_00b3;
							IL_00a8:
							num = 17;
							DrawDistributorNozzle(iv);
							goto IL_00b3;
							IL_00b3:
							num = 20;
							if (Operators.CompareString(iv.PrevSec().liqfeed_type_f, "NONE", TextCompare: false) == 0 || Operators.CompareString(iv.PrevSec().liqfeed_type_f, "LS", TextCompare: false) == 0 || Operators.CompareString(iv.PrevSec().liqfeed_type_f, "LR", TextCompare: false) == 0)
							{
								goto end_IL_0000_3;
							}
							goto IL_010b;
							IL_2dbc:
							num = 398;
							I_träger(num5 + iv.diam * 3.0 / 4.0, num6 + h_vt_fuss + num7, iv);
							goto IL_2def;
							IL_2def:
							num = 399;
							Supply(0);
							break;
							IL_010b:
							num = 21;
							DrawWhiteLine(iv.get_posy_E((short)13), iv.get_posy_E((short)13), iv.PrevSec().liqfeed_diam_f / 1000.0);
							goto IL_013a;
							IL_013a:
							num = 22;
							DrawDistributorLiquidInlet(iv.get_posx_E((short)13), iv.get_posy_E((short)13), iv.PrevSec().liqfeed_diam_f / 1000.0, iv);
							goto end_IL_0000_3;
							IL_016f:
							num = 25;
							goto IL_0173;
							IL_0173:
							num = 26;
							num5 = iv.get_posx_E((short)12);
							goto IL_0181;
							IL_0181:
							num = 27;
							Supply(iv.supply_vt_f);
							goto IL_0191;
							IL_0191:
							num = 28;
							switch (iv.vt_index_f)
							{
							case 0:
							case 1:
							case 8:
							case 20:
							case 25:
							case 28:
							case 33:
							case 34:
							case 36:
							case 38:
								break;
							case 2:
							case 3:
							case 4:
							case 5:
							case 6:
							case 7:
							case 18:
							case 19:
							case 22:
							case 23:
							case 24:
							case 26:
							case 27:
							case 29:
							case 30:
							case 31:
							case 32:
							case 39:
								goto IL_0445;
							case 9:
							case 10:
								goto IL_0870;
							case 11:
								goto IL_0e81;
							case 12:
								goto IL_11a2;
							case 13:
							case 14:
							case 15:
							case 35:
								goto IL_1668;
							case 16:
								goto IL_26be;
							case 21:
								goto IL_298e;
							case 17:
								goto IL_2ca8;
							default:
								goto IL_2cd9;
							}
							goto IL_0245;
							IL_2ca8:
							num = 386;
							Supply(0);
							goto IL_2cb6;
							IL_2cb6:
							num = 387;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_2ccb;
							}
							goto IL_2cd9;
							IL_2ccb:
							num = 388;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_298e:
							num = 360;
							num9 = iv.height_vtf / 1000.0;
							goto IL_29a7;
							IL_29a7:
							num = 361;
							num10 = 0.2;
							goto IL_29b9;
							IL_29b9:
							num = 362;
							h_vt_fuss = iv.h_vt_fuss;
							goto IL_29c8;
							IL_29c8:
							num = 363;
							num11 = 0.03;
							goto IL_29da;
							IL_29da:
							num = 364;
							mCanvas.Line((float)(num5 + 0.125 * iv.diam), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2a11;
							IL_2a11:
							num = 365;
							mCanvas.Line((float)(num5 + 0.875 * iv.diam - num11), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2a4b;
							IL_2a4b:
							num = 366;
							mCanvas.Line((float)(num5 + iv.diam * 0.05), (float)(num6 + iv.abst_pack_vt), (float)(0.9 * iv.diam), (float)num9, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2a97;
							IL_2a97:
							num = 367;
							mCanvas.Line(0f, (float)(-1.0 * (num9 - num10)), (float)(-0.9 * iv.diam), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_2ad7;
							IL_2ad7:
							num = 368;
							if (iv.sec != 1)
							{
								goto IL_2aea;
							}
							goto IL_2c00;
							IL_2aea:
							num = 369;
							mCanvas.Line((float)(num5 + 0.05 * iv.diam + 0.03), (float)(num6 + iv.abst_pack_vt + num9 + iv.abst_vst_tropfr), (float)(0.9 * iv.diam - 0.06), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_2b51;
							IL_2b51:
							num = 370;
							mCanvas.Line(0f, 0f, (float)(0.03 + 0.05 * iv.diam), (float)iv.h_tropfr, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_2b92;
							IL_2b92:
							num = 371;
							mCanvas.Line(0f, 0f, (float)(0.0 - iv.diam), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_2bbe;
							IL_2bbe:
							num = 372;
							mCanvas.Line(0f, 0f, (float)(0.05 * iv.diam + 0.03), (float)(0.0 - iv.h_tropfr), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_2c00;
							IL_2c00:
							num = 374;
							Supply(0);
							goto IL_2c0e;
							IL_2c0e:
							num = 375;
							if (iv.PrevSec().liqfeed_index_f != 2)
							{
								goto IL_2c23;
							}
							goto IL_2c4e;
							IL_2c23:
							num = 377;
							goto IL_2c2a;
							IL_2c2a:
							num = 378;
							mCanvas.Line((float)num5, (float)num6, (float)num5, (float)(num6 + num8));
							goto IL_2c4e;
							IL_2c4e:
							num = 380;
							mCanvas.Line((float)(num5 + iv.diam), (float)num6, (float)(num5 + iv.diam), (float)iv.get_posy_E((short)15));
							goto IL_2c83;
							IL_2c83:
							num = 381;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_2c98;
							}
							goto IL_2cd9;
							IL_2c98:
							num = 382;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_26be:
							num = 340;
							num12 = iv.vt_diam_rohr_f;
							goto IL_26cd;
							IL_26cd:
							num = 341;
							num13 = iv.vt_diam_srohre_f;
							goto IL_26dc;
							IL_26dc:
							num = 342;
							num14 = (iv.diam - 0.34) / (double)(iv.vt_anzrohre_f - 1);
							goto IL_26fe;
							IL_26fe:
							num = 343;
							mCanvas.Line((float)(num5 - 0.1), (float)(num6 + num8), 0.04f, (float)(0.0 - num12), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2734;
							IL_2734:
							num = 344;
							mCanvas.Line(0f, -0.03f, (float)num15, (float)(num12 + 0.06), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2768;
							IL_2768:
							num = 345;
							mCanvas.Line(0f, 0f, (float)num15, (float)(0.0 - num12 - 0.06), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_279d;
							IL_279d:
							num = 346;
							mCanvas.Line(0f, 0.03f, (float)(num5 + 0.04), (float)(num6 + num8), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: false, aBox: true);
							goto IL_27d4;
							IL_27d4:
							num = 347;
							mCanvas.Line(0f, (float)(-0.03 - num12), 0.02f, (float)(0.06 + num12), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2812;
							IL_2812:
							num = 348;
							mCanvas.Line(0f, 0f, 0.02f, (float)(-0.06 - num12), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2848;
							IL_2848:
							num = 349;
							mCanvas.Line(0f, 0.03f, (float)(iv.diam - 0.12 - 0.08), (float)num12, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_288a;
							IL_288a:
							num = 350;
							mCanvas.PSet((float)((double)mCanvas.CurrentX - 0.05), (float)((double)mCanvas.CurrentY - num12 / 2.0), Color.White);
							goto IL_28d2;
							IL_28d2:
							num = 351;
							vt_anzrohre_f = iv.vt_anzrohre_f;
							num16 = 1;
							goto IL_2972;
							IL_2972:
							if (num16 <= vt_anzrohre_f)
							{
								goto IL_28e9;
							}
							goto IL_297b;
							IL_297b:
							num = 357;
							Supply(0);
							goto IL_2cd9;
							IL_28e9:
							num = 352;
							mCanvas.Circle(0f, 0f, (float)(num13 / 2.0), aCenterIsRelativeToCurrentLoc: true);
							goto IL_2922;
							IL_2922:
							num = 353;
							if (num16 != iv.vt_anzrohre_f)
							{
								goto IL_2933;
							}
							goto IL_2964;
							IL_2933:
							num = 354;
							mCanvas.PSet((float)((double)mCanvas.CurrentX - num14), mCanvas.CurrentY, Color.White);
							goto IL_2964;
							IL_2964:
							num = 356;
							num16 = (short)unchecked(num16 + 1);
							goto IL_2972;
							IL_1668:
							num = 210;
							iv.h_kamin = iv.height_vtf / 1000.0;
							goto IL_1685;
							IL_1685:
							num = 211;
							num17 = 0.06;
							goto IL_1696;
							IL_1696:
							num = 212;
							if (iv.diam < 1.0)
							{
								goto IL_16b1;
							}
							goto IL_17ac;
							IL_16b1:
							num = 213;
							num18 = mdlSupport.Max(Conversion.Int((iv.diam - 0.1) / 0.185), 1.0);
							goto IL_16e6;
							IL_16e6:
							num = 214;
							num19 = (iv.diam - 0.065 * num18 - 0.1) / num18;
							goto IL_170c;
							IL_170c:
							num = 215;
							num20 = 0.065;
							goto IL_171e;
							IL_171e:
							num = 216;
							if (iv.diam < 0.65)
							{
								goto IL_1739;
							}
							goto IL_18bb;
							IL_1739:
							num = 217;
							num18 = 1.0;
							goto IL_174a;
							IL_174a:
							num = 218;
							num20 = 0.65 * mdlCoreCorrelations.diam;
							goto IL_1762;
							IL_1762:
							num = 219;
							num19 = num20 / 2.0;
							goto IL_1776;
							IL_1776:
							num = 220;
							iv.h_kamin = iv.height_vtf / 1000.0 + 0.15 + 0.04;
							goto IL_18bb;
							IL_17ac:
							num = 223;
							if (iv.diam < 3.0)
							{
								goto IL_17c4;
							}
							goto IL_1836;
							IL_17c4:
							num = 224;
							num18 = mdlSupport.Max(Conversion.Int((iv.diam - 0.1) / 0.275), 1.0);
							goto IL_17f9;
							IL_17f9:
							num = 225;
							num19 = (iv.diam - 0.095 * num18 - 0.1) / num18;
							goto IL_181f;
							IL_181f:
							num = 226;
							num20 = 0.095;
							goto IL_18bb;
							IL_1836:
							num = 228;
							if (iv.diam >= 3.0)
							{
								goto IL_184e;
							}
							goto IL_18bb;
							IL_184e:
							num = 229;
							num18 = mdlSupport.Max(Conversion.Int((iv.diam - 0.1) / 0.365), 1.0);
							goto IL_1883;
							IL_1883:
							num = 230;
							num19 = (iv.diam - 0.125 * num18 - 0.1) / num18;
							goto IL_18a9;
							IL_18a9:
							num = 231;
							num20 = 0.125;
							goto IL_18bb;
							IL_18bb:
							num = 233;
							if (iv.vt_anztr_f == 1.0)
							{
								goto IL_18d3;
							}
							goto IL_1951;
							IL_18d3:
							num = 234;
							mCanvas.Line((float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)(num6 + iv.abst_pack_vt), 0f, (float)((0.0 - iv.vt_beam_hgt_f) / 1000.0), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_191e;
							IL_191e:
							num = 235;
							mCanvas.Line((float)((0.0 - num19) / 2.0), 0f, (float)num19, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1a80;
							IL_1951:
							num = 237;
							if (iv.vt_anztr_f == 2.0)
							{
								goto IL_196c;
							}
							goto IL_1a80;
							IL_196c:
							num = 238;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 4.0), (float)(num6 + iv.abst_pack_vt), 0f, (float)((0.0 - iv.vt_beam_hgt_f) / 1000.0), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_19c8;
							IL_19c8:
							num = 239;
							mCanvas.Line((float)((0.0 - num19) / 2.0), 0f, (float)num19, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_19f6;
							IL_19f6:
							num = 240;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 4.0), (float)(num6 + iv.abst_pack_vt), 0f, (float)((0.0 - iv.vt_beam_hgt_f) / 1000.0), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_1a52;
							IL_1a52:
							num = 241;
							mCanvas.Line((float)((0.0 - num19) / 2.0), 0f, (float)num19, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1a80;
							IL_1a80:
							num = 243;
							if (iv.diam < 0.65)
							{
								goto IL_1a98;
							}
							goto IL_1ae3;
							IL_1a98:
							num = 244;
							mCanvas.Line((float)(num5 + 0.175 * iv.diam), (float)(num6 + iv.abst_pack_vt), (float)(0.65 * iv.diam), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_1b18;
							IL_1ae3:
							num = 246;
							goto IL_1aea;
							IL_1aea:
							num = 247;
							mCanvas.Line((float)num5, (float)(num6 + iv.abst_pack_vt), (float)iv.diam, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_1b18;
							IL_1b18:
							num = 249;
							if (iv.diam >= 0.65)
							{
								goto IL_1b30;
							}
							goto IL_1b99;
							IL_1b30:
							num = 250;
							mCanvas.Line(0f, 0f, -0.06f, -0.03f, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1b5e;
							IL_1b5e:
							num = 251;
							mCanvas.Line((float)(0.0 - iv.diam + 0.06), 0f, 0.06f, 0.03f, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1b99;
							IL_1b99:
							num = 253;
							if (iv.vt_pipe_f)
							{
								goto IL_1bab;
							}
							goto IL_1c9a;
							IL_1bab:
							num = 254;
							mCanvas.PSet((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 + (0.05 + num19 / 2.0) / 2.0), (float)(num6 + iv.abst_pack_vt), Color.White);
							goto IL_1c12;
							IL_1c12:
							num = 255;
							mCanvas.Line(0f, 0f, 0f, -0.15f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1c3b;
							IL_1c3b:
							num = 256;
							mCanvas.PSet((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 + 0.05 + num19 / 2.0), (float)(num6 + iv.abst_pack_vt), Color.White);
							goto IL_1cfe;
							IL_1c9a:
							num = 258;
							goto IL_1ca1;
							IL_1ca1:
							num = 259;
							mCanvas.PSet((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 + 0.05 + num19 / 2.0), (float)(num6 + iv.abst_pack_vt), Color.White);
							goto IL_1cfe;
							IL_1cfe:
							num = 261;
							if (iv.diam < 0.65)
							{
								goto IL_1d19;
							}
							goto IL_1ec5;
							IL_1d19:
							num = 262;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - 0.325 * iv.diam), (float)(num6 + iv.abst_pack_vt), (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 0.325 * iv.diam), (float)(num6 + iv.abst_pack_vt + iv.h_kamin), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
							goto IL_1d95;
							IL_1d95:
							num = 263;
							num21 = (float)iv.get_posy_E((short)15);
							goto IL_1da7;
							IL_1da7:
							num = 264;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - 0.5 * iv.diam - 0.03), num21, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 0.51 * iv.diam + 0.03), num21);
							goto IL_1e20;
							IL_1e20:
							num = 265;
							num21 = (float)(num6 + iv.abst_pack_vt + iv.height_vtf / 1000.0);
							goto IL_1e44;
							IL_1e44:
							num = 266;
							aY = (float)((double)num21 + 0.1);
							goto IL_1e5b;
							IL_1e5b:
							num = 267;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - 0.2 * iv.diam), num21, (float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 0.2 * iv.diam), aY, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
							goto IL_2110;
							IL_1ec5:
							num = 269;
							goto IL_1ecc;
							IL_1ecc:
							num = 270;
							num22 = (short)Math.Round(num18);
							num16 = 1;
							goto IL_2107;
							IL_2107:
							if (num16 <= num22)
							{
								goto IL_1ee4;
							}
							goto IL_2110;
							IL_2110:
							num = 295;
							if ((Operators.CompareString(iv.LastSec().liqfeed_type_f, "LR", TextCompare: false) == 0) & (Operators.CompareString(iv.LastSec().sm_txt_f, "NONE", TextCompare: false) == 0) & ((Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "P", TextCompare: false) == 0) | (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "R", TextCompare: false) == 0)))
							{
								goto IL_2183;
							}
							goto IL_2363;
							IL_2183:
							num = 296;
							if (iv.diam <= 2000.0)
							{
								goto IL_219b;
							}
							goto IL_21af;
							IL_219b:
							num = 297;
							num23 = 0.3;
							goto IL_21c8;
							IL_21af:
							num = 299;
							goto IL_21b6;
							IL_21b6:
							num = 300;
							num23 = 0.5;
							goto IL_21c8;
							IL_21c8:
							num = 302;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 * 0.8), (float)iv.get_posy_E((short)15), 0f, (float)(0.0 - num23), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_221f;
							IL_221f:
							num = 303;
							mCanvas.Line(0f, 0f, (float)((0.0 - iv.diam / 2.0) * 0.2), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_225f;
							IL_225f:
							num = 304;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0 * 0.8), (float)iv.get_posy_E((short)15), 0f, (float)(0.0 - num23), aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_22b6;
							IL_22b6:
							num = 305;
							mCanvas.Line(0f, 0f, (float)(iv.diam / 2.0 * 0.2), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_22f5;
							IL_22f5:
							num = 306;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0 * 0.8), (float)iv.get_posy_E((short)15), (float)(iv.diam / 2.0 * 1.6), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_2363;
							IL_2363:
							num = 308;
							if (iv.sec != 1)
							{
								goto IL_2376;
							}
							goto IL_2611;
							IL_2376:
							num = 309;
							if ((Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "BI", TextCompare: false) == 0) & (Operators.CompareString(iv.LastSec().liqfeed_type_f, "LV", TextCompare: false) == 0))
							{
								goto IL_23b5;
							}
							goto IL_2611;
							IL_23b5:
							num = 310;
							num24 = iv.diam * 0.6;
							goto IL_23ce;
							IL_23ce:
							num = 311;
							num25 = num24;
							goto IL_23d9;
							IL_23d9:
							num = 312;
							num26 = 1.0 / 18.0 * num25;
							goto IL_23ee;
							IL_23ee:
							num = 313;
							num27 = num6 + h_vt_fuss + num7 + iv.abst_pack_vt + num26;
							goto IL_2409;
							IL_2409:
							num = 314;
							num28 = iv.get_posy_E((short)13) - num27;
							goto IL_241d;
							IL_241d:
							num = 315;
							num29 = num24 - 2.0 * num28 / 3.0;
							goto IL_243f;
							IL_243f:
							num = 316;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - 5.0 * num25 / 18.0), (float)(num6 + h_vt_fuss + num7 + iv.abst_pack_vt), 0.01f, (float)num26, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_249d;
							IL_249d:
							num = 317;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 5.0 * num25 / 18.0), (float)(num6 + h_vt_fuss + num7 + iv.abst_pack_vt), -0.01f, (float)num26, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_24fb;
							IL_24fb:
							num = 318;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num25 / 2.0), (float)(num27 + num28), (float)num24, (float)((0.0 - num28) / 3.0), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_254e;
							IL_254e:
							num = 319;
							mCanvas.Line((float)((0.0 - num28) / 3.0), (float)((0.0 - num28) / 3.0), (float)(0.0 - num29), (float)((0.0 - num28) / 3.0), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_2596;
							IL_2596:
							num = 320;
							mCanvas.Line(0f, (float)(num28 / 3.0), (float)((0.0 - num28) / 3.0), (float)(num28 / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_25d8;
							IL_25d8:
							num = 321;
							mCanvas.Line((float)num24, 0f, (float)((0.0 - num28) / 3.0), (float)((0.0 - num28) / 3.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_2611;
							IL_2611:
							num = 324;
							Supply(0);
							goto IL_261f;
							IL_261f:
							num = 325;
							if ((iv.PrevSec().liqfeed_index_f == 1) | (iv.PrevSec().liqfeed_index_f == 2))
							{
								goto IL_2645;
							}
							goto IL_2653;
							IL_2645:
							num = 326;
							DrawDistributorNozzle(iv);
							goto IL_2653;
							IL_2653:
							num = 328;
							if (iv.PrevSec().liqfeed_index_f == 3)
							{
								goto IL_266b;
							}
							goto IL_2cd9;
							IL_266b:
							num = 329;
							if (iv.sec > 1)
							{
								goto IL_267b;
							}
							goto IL_26a4;
							IL_267b:
							num = 330;
							if (!mdlInternalsCalc.smIsSK(ref iv.PrevSec().sm_index_f))
							{
								goto IL_2694;
							}
							goto IL_2cd9;
							IL_2694:
							num = 331;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_26a4:
							num = 334;
							goto IL_26ab;
							IL_26ab:
							num = 335;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_1ee4:
							num = 271;
							mCanvas.Line(0f, 0f, 0f, (float)iv.h_kamin, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1f0f;
							IL_1f0f:
							num = 272;
							if ((Operators.CompareString(iv.vs_design_f, "C (chimney cap)", TextCompare: false) == 0) | (Operators.CompareString(iv.vs_design_f, "F (flat cover)", TextCompare: false) == 0))
							{
								goto IL_1f41;
							}
							goto IL_1f9b;
							IL_1f41:
							num = 273;
							mCanvas.Line(-0.015f, (float)num17, (float)(num20 + 0.03), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1f6f;
							IL_1f6f:
							num = 274;
							mCanvas.Line(-0.015f, (float)(0.0 - num17), 0f, (float)(0.0 - iv.h_kamin), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1fcc;
							IL_1f9b:
							num = 276;
							goto IL_1fa2;
							IL_1fa2:
							num = 277;
							mCanvas.Line((float)num20, 0f, 0f, (float)(0.0 - iv.h_kamin), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1fcc;
							IL_1fcc:
							num = 279;
							if (iv.vt_pipe_f)
							{
								goto IL_1fde;
							}
							goto IL_20b4;
							IL_1fde:
							num = 280;
							if ((double)num16 != num18)
							{
								goto IL_1feb;
							}
							goto IL_2067;
							IL_1feb:
							num = 281;
							mCanvas.Line((float)(num19 / 2.0), 0f, 0f, -0.15f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_201b;
							IL_201b:
							num = 282;
							mCanvas.PSet((float)((double)mCanvas.CurrentX + num19 / 2.0), (float)((double)mCanvas.CurrentY + 0.15), Color.White);
							goto IL_20f9;
							IL_2067:
							num = 284;
							goto IL_206e;
							IL_206e:
							num = 285;
							mCanvas.Line((float)((num19 / 2.0 + 0.05) / 2.0), 0f, 0f, -0.15f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_20f9;
							IL_20b4:
							num = 288;
							goto IL_20bb;
							IL_20bb:
							num = 289;
							if ((double)num16 != num18)
							{
								goto IL_20c8;
							}
							goto IL_20f9;
							IL_20c8:
							num = 290;
							mCanvas.PSet((float)((double)mCanvas.CurrentX + num19), mCanvas.CurrentY, Color.White);
							goto IL_20f9;
							IL_20f9:
							num = 293;
							num16 = (short)unchecked(num16 + 1);
							goto IL_2107;
							IL_11a2:
							num = 178;
							num30 = iv.height_vtf / 1000.0;
							goto IL_11bb;
							IL_11bb:
							num = 179;
							if (iv.sec == 1)
							{
								goto IL_11cb;
							}
							goto IL_11eb;
							IL_11cb:
							num = 180;
							num12 = iv.PrevSec().liqfeed_diam_f / 1000.0;
							goto IL_1201;
							IL_11eb:
							num = 182;
							goto IL_11f2;
							IL_11f2:
							num = 183;
							num12 = iv.vt_diam_rohr_f;
							goto IL_1201;
							IL_1201:
							num = 185;
							num13 = iv.vt_diam_srohre_f;
							goto IL_1210;
							IL_1210:
							num = 186;
							if (iv.diamf < 0.5)
							{
								goto IL_1228;
							}
							goto IL_123c;
							IL_1228:
							num = 187;
							num15 = 0.005;
							goto IL_1255;
							IL_123c:
							num = 189;
							goto IL_1243;
							IL_1243:
							num = 190;
							num15 = 0.01;
							goto IL_1255;
							IL_1255:
							num = 192;
							mCanvas.Line((float)(num5 - 0.1), (float)(num6 + num8), 0.04f, (float)(0.0 - num12), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_128b;
							IL_128b:
							num = 193;
							mCanvas.Line(0f, -0.01f, (float)num15, (float)(num12 + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_12bf;
							IL_12bf:
							num = 194;
							mCanvas.Line(0f, 0f, (float)num15, (float)(0.0 - num12 - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_12f4;
							IL_12f4:
							num = 195;
							mCanvas.Line(0f, 0.01f, (float)(num5 + iv.diam / 4.0 - num15), (float)(num6 + num8), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: false, aBox: true);
							goto IL_1335;
							IL_1335:
							num = 196;
							mCanvas.Line(0f, (float)(-0.01 - num12), (float)num15, (float)(num12 + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1371;
							IL_1371:
							num = 197;
							mCanvas.Line(0f, 0f, (float)num15, (float)(0.0 - num12 - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_13a6;
							IL_13a6:
							num = 198;
							mCanvas.Line(0f, 0.01f, (float)(iv.diam / 4.0 - num15 - num12 / 2.0), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_13eb;
							IL_13eb:
							num = 199;
							mCanvas.Line(0f, 0f, 0f, (float)((0.0 - num12) / 2.0), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_141d;
							IL_141d:
							num = 200;
							mCanvas.Line((float)num12, 0f, (float)(1.5 * num12), 0f, aPt1RelativeToCurrentLoc: true);
							goto IL_144c;
							IL_144c:
							num = 201;
							mCanvas.Line(0f, 0f, (float)(0.0 - num12 - iv.diam / 4.0 + num15), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1488;
							IL_1488:
							num = 202;
							mCanvas.Line((float)(num5 + iv.diam / 2.0 - 0.75 * num12), (float)(num6 + iv.abst_pack_vt + num30 + num12 / 2.0), (float)(num12 * 6.0 / 4.0), (float)((0.0 - num12) / 2.0), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1502;
							IL_1502:
							num = 203;
							mCanvas.Line((float)((0.0 - num12) / 4.0), 0f, (float)(0.0 - num12), (float)(0.0 - num30), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1537;
							IL_1537:
							num = 204;
							mCanvas.Circle((float)(num12 / 2.0), (float)(num13 / 2.0), (float)(num13 / 2.0), aCenterIsRelativeToCurrentLoc: true);
							goto IL_1580;
							IL_1580:
							num = 205;
							mCanvas.Line((float)((0.0 - num12) / 2.0), (float)((0.0 - num13) / 2.0), (float)((0.0 - iv.diam) * 13.0 / 28.0 + num12 / 2.0), (float)num13, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_15e2;
							IL_15e2:
							num = 206;
							mCanvas.Line((float)(iv.diam * 13.0 / 28.0 + num12 / 2.0), 0f, (float)(iv.diam * 13.0 / 28.0 - num12 / 2.0), (float)(0.0 - num13), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1655;
							IL_1655:
							num = 207;
							Supply(0);
							goto IL_2cd9;
							IL_0e81:
							num = 150;
							num30 = iv.height_vtf / 1000.0;
							goto IL_0e9a;
							IL_0e9a:
							num = 151;
							if (iv.sec == 1)
							{
								goto IL_0eaa;
							}
							goto IL_0eca;
							IL_0eaa:
							num = 152;
							num12 = iv.PrevSec().liqfeed_diam_f / 1000.0;
							goto IL_0ee0;
							IL_0eca:
							num = 154;
							goto IL_0ed1;
							IL_0ed1:
							num = 155;
							num12 = iv.vt_diam_rohr_f;
							goto IL_0ee0;
							IL_0ee0:
							num = 157;
							if (iv.diamf < 0.5)
							{
								goto IL_0ef8;
							}
							goto IL_0f0c;
							IL_0ef8:
							num = 158;
							num15 = 0.005;
							goto IL_0f25;
							IL_0f0c:
							num = 160;
							goto IL_0f13;
							IL_0f13:
							num = 161;
							num15 = 0.01;
							goto IL_0f25;
							IL_0f25:
							num = 163;
							mCanvas.Line((float)(num5 - 0.1), (float)(num6 + num8), 0.04f, (float)(0.0 - num12), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0f5b;
							IL_0f5b:
							num = 164;
							mCanvas.Line(0f, -0.01f, (float)num15, (float)(num12 + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0f8f;
							IL_0f8f:
							num = 165;
							mCanvas.Line(0f, 0f, (float)num15, (float)(0.0 - num12 - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0fc4;
							IL_0fc4:
							num = 166;
							mCanvas.Line(0f, 0.01f, (float)num5, (float)(num6 + num8), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: false, aBox: true);
							goto IL_0ff1;
							IL_0ff1:
							num = 167;
							mCanvas.Line((float)num5, (float)(num6 + num8), (float)(iv.diam / 4.0 - num15), (float)(0.0 - num12), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_102c;
							IL_102c:
							num = 168;
							mCanvas.Line(0f, -0.01f, (float)num15, (float)(num12 + 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1060;
							IL_1060:
							num = 169;
							mCanvas.Line(0f, 0f, (float)num15, (float)(0.0 - num12 - 0.02), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_1095;
							IL_1095:
							num = 170;
							mCanvas.Line(0f, 0.01f, (float)(iv.diam / 4.0 - num15 - num12 / 2.0), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_10da;
							IL_10da:
							num = 171;
							mCanvas.Line(0f, 0f, 0f, (float)(0.0 - num30), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1102;
							IL_1102:
							num = 172;
							mCanvas.Line(0f, 0f, (float)num12, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1129;
							IL_1129:
							num = 173;
							mCanvas.Line(0f, 0f, 0f, (float)(num30 + num12), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_1153;
							IL_1153:
							num = 174;
							mCanvas.Line(0f, 0f, (float)(0.0 - num12 - iv.diam / 4.0 - num15), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_118f;
							IL_118f:
							num = 175;
							Supply(0);
							goto IL_2cd9;
							IL_0870:
							num = 95;
							num7 = iv.vt_diam_rohr_f;
							goto IL_087c;
							IL_087c:
							num = 96;
							num31 = iv.height_vtf / 1000.0 - iv.vt_diam_rohr_f;
							goto IL_0899;
							IL_0899:
							num = 97;
							h_vt_fuss = iv.h_vt_fuss;
							goto IL_08a5;
							IL_08a5:
							num = 98;
							num13 = num7 / 2.0;
							goto IL_08b7;
							IL_08b7:
							num = 99;
							num32 = 0.2 * iv.height_vtf / 1000.0;
							goto IL_08d7;
							IL_08d7:
							num = 100;
							if (iv.diamf <= 1.5)
							{
								goto IL_08ef;
							}
							goto IL_0974;
							IL_08ef:
							num = 101;
							num33 = 3;
							goto IL_08f6;
							IL_08f6:
							num = 102;
							if (iv.diamf < 0.7)
							{
								goto IL_090b;
							}
							goto IL_091c;
							IL_090b:
							num = 103;
							num15 = 0.005;
							goto IL_092f;
							IL_091c:
							num = 105;
							goto IL_0920;
							IL_0920:
							num = 106;
							num15 = 0.01;
							goto IL_092f;
							IL_092f:
							num = 108;
							num14 = (13.0 / 14.0 * iv.diam - 0.1) / (double)(num33 - 1);
							goto IL_0954;
							IL_0954:
							num = 109;
							num34 = 1.0;
							goto IL_0963;
							IL_0963:
							num = 110;
							num35 = 2.0;
							goto IL_09d1;
							IL_0974:
							num = 112;
							goto IL_0978;
							IL_0978:
							num = 113;
							num33 = 7;
							goto IL_097f;
							IL_097f:
							num = 114;
							num15 = 0.02;
							goto IL_098e;
							IL_098e:
							num = 115;
							num14 = (13.0 / 14.0 * iv.diam - 0.1) / (double)(num33 - 1);
							goto IL_09b3;
							IL_09b3:
							num = 116;
							num34 = 2.0;
							goto IL_09c2;
							IL_09c2:
							num = 117;
							num35 = 5.0;
							goto IL_09d1;
							IL_09d1:
							num = 119;
							mCanvas.PSet((float)(num5 + iv.diam / 28.0 + 0.05), (float)(num6 + h_vt_fuss + num7 / 2.0), Color.White);
							goto IL_0a16;
							IL_0a16:
							num = 120;
							num36 = num33;
							num16 = 1;
							goto IL_0ba1;
							IL_0ba1:
							if (num16 <= num36)
							{
								goto IL_0a26;
							}
							goto IL_0baa;
							IL_0baa:
							num = 131;
							mCanvas.Line((float)(num5 + 0.125 * iv.diam), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0be1;
							IL_0be1:
							num = 132;
							mCanvas.Line((float)(num5 + 0.875 * iv.diam - num11), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0c1b;
							IL_0c1b:
							num = 133;
							mCanvas.Line((float)(num5 + iv.diam / 28.0), (float)(num6 + h_vt_fuss), (float)(13.0 / 14.0 * iv.diam), (float)num7, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0c63;
							IL_0c63:
							num = 134;
							mCanvas.Line((float)(num5 + (iv.diam - iv.vt_diam_rohr_f) / 2.0), (float)(num6 + h_vt_fuss + num7), (float)iv.vt_diam_rohr_f, (float)num31, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0cab;
							IL_0cab:
							num = 135;
							Supply(0);
							goto IL_0cb9;
							IL_0cb9:
							num = 136;
							Supply(iv.supply_sm_f);
							goto IL_0ccc;
							IL_0ccc:
							num = 137;
							mCanvas.Line((float)(num5 + (iv.diam - iv.vt_diam_rohr_f) / 2.0), (float)(num6 + h_vt_fuss + num7 + num31), (float)(-0.3 * iv.vt_diam_rohr_f), (float)num32, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
							goto IL_0d1c;
							IL_0d1c:
							num = 138;
							mCanvas.Line(0f, 0f, (float)(0.6 * iv.vt_diam_rohr_f + num7), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_0d54;
							IL_0d54:
							num = 139;
							mCanvas.Line(0f, 0f, (float)(-0.3 * iv.vt_diam_rohr_f), (float)(0.0 - num32), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_0d88;
							IL_0d88:
							num = 140;
							if (Operators.CompareString(iv.vt_txt_f, "VRGF", TextCompare: false) == 0)
							{
								goto IL_0da6;
							}
							goto IL_0e48;
							IL_0da6:
							num = 141;
							mCanvas.Line((float)(num5 + (iv.diam + iv.vt_diam_rohr_f) / 2.0 - 0.03), (float)(num6 + h_vt_fuss + num31 / 2.0 - num15), (float)(0.06 + iv.vt_diam_rohr_f), (float)num15, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0e0f;
							IL_0e0f:
							num = 142;
							mCanvas.Line(0f, 0f, (float)(0.0 - iv.vt_diam_rohr_f + 0.06), (float)num15, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0e48;
							IL_0e48:
							num = 144;
							Supply(0);
							goto IL_0e56;
							IL_0e56:
							num = 145;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_0e6e;
							}
							goto IL_2cd9;
							IL_0e6e:
							num = 146;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_0a26:
							num = 121;
							mCanvas.Circle(0f, 0f, (float)(num13 / 2.0), aCenterIsRelativeToCurrentLoc: true);
							goto IL_0a5c;
							IL_0a5c:
							num = 122;
							if (unchecked(Operators.CompareString(iv.vt_txt_f, "VRGF", TextCompare: false) == 0 && ((double)num16 == num34 || (double)num16 == num35)))
							{
								goto IL_0a89;
							}
							goto IL_0b5e;
							IL_0a89:
							num = 123;
							mCanvas.Line((float)(num14 / 2.0 - num15), (float)(num7 / 2.0 + 0.015), (float)num15, (float)(0.0 - num7 - 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0ad7;
							IL_0ad7:
							num = 124;
							mCanvas.Line(0f, 0f, (float)num15, (float)(num7 + 0.03), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0b08;
							IL_0b08:
							num = 125;
							mCanvas.PSet((float)((double)mCanvas.CurrentX - num15 + num14 / 2.0), (float)((double)mCanvas.CurrentY - num7 / 2.0 - 0.015), Color.White);
							goto IL_0b93;
							IL_0b5e:
							num = 127;
							goto IL_0b62;
							IL_0b62:
							num = 128;
							mCanvas.PSet((float)((double)mCanvas.CurrentX + num14), mCanvas.CurrentY, Color.White);
							goto IL_0b93;
							IL_0b93:
							num = 130;
							num16 = (short)unchecked(num16 + 1);
							goto IL_0ba1;
							IL_0445:
							num = 53;
							num7 = iv.h_AK_vtf / 1000.0;
							goto IL_045b;
							IL_045b:
							num = 54;
							h_vt_fuss = iv.h_vt_fuss;
							goto IL_0467;
							IL_0467:
							num = 55;
							num11 = h_vt_fuss / 2.0;
							goto IL_0479;
							IL_0479:
							num = 56;
							if (iv.sec != 1)
							{
								goto IL_0489;
							}
							goto IL_05b4;
							IL_0489:
							num = 57;
							if (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "BI", TextCompare: false) == 0)
							{
								goto IL_04a9;
							}
							goto IL_05b4;
							IL_04a9:
							num = 58;
							num25 = Math.Sqrt(Conversions.ToDouble(iv.PrevSec().Liqfeed_fltype_f) / 100.0) * mdlCoreCorrelations.diam;
							goto IL_04d4;
							IL_04d4:
							num = 59;
							num26 = 0.125 * num25;
							goto IL_04e6;
							IL_04e6:
							num = 60;
							if (iv.diam >= 1.0)
							{
								goto IL_04fb;
							}
							goto IL_050a;
							IL_04fb:
							num = 61;
							num28 = 0.4;
							goto IL_050a;
							IL_050a:
							num = 63;
							if (iv.diam < 1.0)
							{
								goto IL_051f;
							}
							goto IL_052e;
							IL_051f:
							num = 64;
							num28 = 0.2;
							goto IL_052e;
							IL_052e:
							num = 66;
							if (iv.diam < 0.5)
							{
								goto IL_0543;
							}
							goto IL_0568;
							IL_0543:
							num = 67;
							num37 = 0.03 + iv.PrevSec().liqfeed_diam_f / 4000.0;
							goto IL_0568;
							IL_0568:
							num = 69;
							if (iv.diam >= 0.5)
							{
								goto IL_057d;
							}
							goto IL_05a2;
							IL_057d:
							num = 70;
							num37 = 0.06 + iv.PrevSec().liqfeed_diam_f / 4000.0;
							goto IL_05a2;
							IL_05a2:
							num = 72;
							num38 = num25 / 3.0;
							goto IL_05b4;
							IL_05b4:
							num = 75;
							mCanvas.Line((float)(num5 + 0.125 * iv.diam), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_05e8;
							IL_05e8:
							num = 76;
							mCanvas.Line((float)(num5 + 0.875 * iv.diam - num11), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_061f;
							IL_061f:
							num = 77;
							mCanvas.Line((float)(num5 + iv.diam / 28.0), (float)(num6 + h_vt_fuss), (float)(13.0 / 14.0 * iv.diam), (float)num7, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0664;
							IL_0664:
							num = 78;
							if (iv.sec != 1)
							{
								goto IL_0674;
							}
							goto IL_0840;
							IL_0674:
							num = 79;
							if (Operators.CompareString(iv.PrevSec().Liqfeed_fltype_f, "BI", TextCompare: false) == 0)
							{
								goto IL_0694;
							}
							goto IL_0840;
							IL_0694:
							num = 80;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - 5.0 * num25 / 12.0), (float)(num6 + h_vt_fuss + num7), 0.01f, (float)num26, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_06e8;
							IL_06e8:
							num = 81;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + 5.0 * num25 / 12.0), (float)(num6 + h_vt_fuss + num7), -0.01f, (float)num26, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_073c;
							IL_073c:
							num = 82;
							mCanvas.Line((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num25 / 2.0), (float)(num6 + h_vt_fuss + num7 + num26), (float)num25, (float)num28, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_0787;
							IL_0787:
							num = 83;
							mCanvas.PSet((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - num38 / 2.0), (float)(num6 + h_vt_fuss + num7 + num26 + 0.1), Color.White);
							goto IL_07d3;
							IL_07d3:
							num = 84;
							mCanvas.Line(0f, 0f, 0f, (float)num37, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_07f7;
							IL_07f7:
							num = 85;
							mCanvas.Line(0f, 0f, (float)num38, 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_081b;
							IL_081b:
							num = 86;
							mCanvas.Line(0f, 0f, 0f, (float)(0.0 - num37), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
							goto IL_0840;
							IL_0840:
							num = 89;
							Supply(0);
							goto IL_084b;
							IL_084b:
							num = 90;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_0860;
							}
							goto IL_2cd9;
							IL_0860:
							num = 91;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_0245:
							num = 32;
							num7 = iv.h_AK_vtf / 1000.0;
							goto IL_025b;
							IL_025b:
							num = 33;
							num39 = iv.h_HK_vtf / 1000.0;
							goto IL_0271;
							IL_0271:
							num = 34;
							h_vt_fuss = iv.h_vt_fuss;
							goto IL_027d;
							IL_027d:
							num = 35;
							num11 = h_vt_fuss / 2.0;
							goto IL_028f;
							IL_028f:
							num = 36;
							mCanvas.Line((float)(num5 + 0.125 * iv.diam), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_02c3;
							IL_02c3:
							num = 37;
							mCanvas.Line((float)(num5 + 0.875 * iv.diam - num11), (float)num6, (float)num11, (float)h_vt_fuss, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_02fa;
							IL_02fa:
							num = 38;
							mCanvas.Line((float)(num5 + iv.diam / 28.0), (float)(num6 + h_vt_fuss), (float)(13.0 / 14.0 * iv.diam), (float)num7, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true, aBox: true);
							goto IL_033f;
							IL_033f:
							num = 39;
							num40 = iv.PrevSec().liqfeed_diam_f / 1000.0 * 2.0;
							goto IL_0364;
							IL_0364:
							num = 40;
							if (num40 < 0.25)
							{
								goto IL_0375;
							}
							goto IL_0384;
							IL_0375:
							num = 41;
							num40 = 0.25;
							goto IL_0384;
							IL_0384:
							num = 43;
							if (iv.n_HK_vtf > 1)
							{
								goto IL_0391;
							}
							goto IL_03a7;
							IL_0391:
							num = 44;
							num40 = iv.diam / 2.0;
							goto IL_03a7;
							IL_03a7:
							num = 46;
							mCanvas.Line((float)(num5 + iv.diam / 2.0 - num40 / 2.0), (float)(num6 + h_vt_fuss + num7), (float)(num5 + iv.diam / 2.0 + num40 / 2.0), (float)(num6 + h_vt_fuss + num7 + num39), Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
							goto IL_0415;
							IL_0415:
							num = 47;
							Supply(0);
							goto IL_0420;
							IL_0420:
							num = 48;
							if (iv.PrevSec().liqfeed_index_f == 2)
							{
								goto IL_0435;
							}
							goto IL_2cd9;
							IL_0435:
							num = 49;
							DrawDistributorNozzle(iv);
							goto IL_2cd9;
							IL_2cd9:
							num = 391;
							if (!((iv.vt_index_f == 25) | ((Operators.CompareString(Strings.Left(iv.vt_txt_f, 2), "VK", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(iv.vt_txt_f, 2), "VE", TextCompare: false) == 0))))
							{
								goto end_IL_0000_3;
							}
							goto IL_2d25;
							IL_2d25:
							num = 392;
							if (!iv.isNutterRing)
							{
								goto end_IL_0000_3;
							}
							goto IL_2d37;
							IL_2d37:
							num = 393;
							iv.h_beam = iv.diam / 10.0;
							goto IL_2d54;
							IL_2d54:
							num = 394;
							b_beam = iv.b_beam;
							goto IL_2d63;
							IL_2d63:
							num = 395;
							iv.b_beam = iv.h_beam / 4.0;
							goto IL_2d80;
							IL_2d80:
							num = 396;
							Supply(iv.supply_vt_f);
							goto IL_2d93;
							end_IL_0000_2:
							break;
						}
						num = 400;
						iv.b_beam = b_beam;
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 13488;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void Zeichenkopf()
		{
			mCanvas.Scale(0f, 0f, 21f, 30f);
			if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "extPictureBox", TextCompare: false) == 0)
			{
				mCanvas.Line(2f, 1f, 20f, 3f, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
				mCanvas.Line(2f, 3.1f, 20f, 28.5f, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
				mCanvas.Line(7f, 1f, 0f, 2f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(13.5f, 1f, 0f, 2f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(7f, 1.9f, 6.5f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.PSet(15f, 1f, Color.White);
				mCanvas.FontSize = (float)((double)extPictureBox.Height / 50.0);
				mCanvas.Print("SULZER");
				mCanvas.FontSize = 7f;
				mCanvas.PSet(2.3f, 1.85f, Color.White);
				mCanvas.Scale(0f, (float)mdlSulcolGlobals.gProject.Column.SketchParams.scy, (float)mdlSulcolGlobals.gProject.Column.SketchParams.scx, 0f);
			}
			else if ((Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0) | (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "pictout", TextCompare: false) == 0))
			{
				mCanvas.Line(2f, 3.1f, 19.7f, 28.5f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
				mCanvas.Line(2f, 0.7f, 19.7f, 2.7f, Color.Black, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: false, aBox: true);
				mCanvas.Line(8.5f, 0.7f, 0f, 2f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(15.5f, 0.7f, 0f, 2f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.Line(8.5f, 1.6f, 7f, 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
				mCanvas.FontSize = 20f;
				mCanvas.FontBold = true;
				mCanvas.PaintPicture(imgLogo.Image, 15.7f, 0.9f, 3.8f, 0.657f);
				mCanvas.PSet(15.7f, 2f, Color.White);
				mCanvas.FontSize = 10f;
				mCanvas.FontBold = false;
				mCanvas.Print("Sulzer Chemtech Ltd");
				mCanvas.FontSize = 16f;
				mCanvas.FontBold = true;
				mCanvas.PSet(9.5f, 0.85f, Color.White);
				mCanvas.Print("COLUMN SKETCH");
				mCanvas.FontBold = false;
				mCanvas.FontSize = 7f;
				mCanvas.PSet(8.6f, 1.7f, Color.White);
				mCanvas.Print("This specification is entrusted to the recipient personally,");
				mCanvas.PSet(8.6f, 1.93f, Color.White);
				mCanvas.Print("but the copyright remains with us. It must not be copied,");
				mCanvas.PSet(8.6f, 2.16f, Color.White);
				mCanvas.Print("reproduced in any way, communicated or made accessible");
				mCanvas.PSet(8.6f, 2.39f, Color.White);
				mCanvas.Print("to third parties without our written consent.");
				mCanvas.FontSize = 10f;
				mCanvas.PSet(2.2f, 0.8f, Color.White);
				mCanvas.Print("Project :");
				mCanvas.PSet(4.2f, 0.8f, Color.White);
				mCanvas.Print(mdlSulcolGlobals.gProject.Info.ProjectNumber + "   " + mdlSulcolGlobals.gProject.Info.Reference);
				mCanvas.PSet(2.2f, 1.15f, Color.White);
				mCanvas.Print("Customer :");
				mCanvas.PSet(4.2f, 1.15f, Color.White);
				mCanvas.Print(mdlSulcolGlobals.gProject.Info.Customer);
				mCanvas.PSet(2.2f, 1.5f, Color.White);
				mCanvas.Print("Column :");
				mCanvas.PSet(4.2f, 1.5f, Color.White);
				mCanvas.Print(mdlSulcolGlobals.gProject.Info.Item);
				mCanvas.PSet(2.2f, 1.85f, Color.White);
				mCanvas.Print("Service :");
				mCanvas.PSet(4.2f, 1.85f, Color.White);
				mCanvas.Print(mdlSulcolGlobals.gProject.Info.ServiceName);
				mCanvas.PSet(2.2f, 2.25f, Color.White);
				mCanvas.Print("Date :");
				mCanvas.PSet(3.8f, 2.25f, Color.White);
				if (Strings.Len(mdlSulcolGlobals.gProject.Info.EngineerName) == 0)
				{
					mCanvas.Print(Conversions.ToString(DateAndTime.Today) + "        ");
				}
				else
				{
					mCanvas.Print(Conversions.ToString(DateAndTime.Today) + "        " + mdlSulcolGlobals.gProject.Info.EngineerName);
				}
				mCanvas.PSet(15.4f, 3.5f);
				mCanvas.Line(0f, 0f, 4f, 0.7f, Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
				mCanvas.FontSize = 12f;
				mCanvas.PSet(15.5f, 3.6f, Color.White);
				if (mdlSulcolGlobals.gProject.Info.FinalDesign)
				{
					mCanvas.Print("      Final design");
				}
				else
				{
					mCanvas.Print("Preliminary design");
				}
				mCanvas.FontSize = 10f;
				if (mdlSulcolGlobals.gProject.Column.SketchParams.scx_scale != 0.7)
				{
					mCanvas.PSet(15.5f, 4.5f, Color.White);
					mCanvas.Print("Not to scale");
				}
				mCanvas.Scale(0f, 0f, 210f, 296f);
				mdlSketch.pr_version_filename(mCanvas);
				SetCanvas(null, string.Empty);
			}
		}

		private void zeichnen()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			CSection cSection = default(CSection);
			CInternalVars cInternalVars = default(CInternalVars);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							if (mInitializing)
							{
								goto end_IL_0000;
							}
							goto IL_0010;
						case 1999:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_0010;
									case 5:
										goto IL_0015;
									case 6:
										goto IL_001e;
									case 7:
										goto IL_0029;
									case 8:
									case 9:
										goto IL_004d;
									case 10:
										goto IL_0059;
									case 12:
									case 13:
										goto IL_0068;
									case 14:
										goto IL_0071;
									case 15:
										goto IL_0085;
									case 16:
										goto IL_00ab;
									case 17:
										goto IL_00bf;
									case 19:
										goto IL_00d8;
									case 20:
										goto IL_00fe;
									case 21:
										goto IL_010d;
									case 22:
										goto IL_0121;
									case 24:
										goto IL_0137;
									case 25:
										goto IL_013b;
									case 26:
										goto IL_014a;
									case 27:
										goto IL_015e;
									case 18:
									case 23:
									case 28:
									case 29:
										goto IL_0172;
									case 30:
										goto IL_01b5;
									case 31:
										goto IL_01d4;
									case 32:
										goto IL_01f3;
									case 33:
										goto IL_01fe;
									case 34:
										goto IL_0209;
									case 35:
										goto IL_0214;
									case 36:
										goto IL_0245;
									case 37:
										goto IL_0257;
									case 38:
									case 39:
										goto IL_0262;
									case 40:
										goto IL_026d;
									case 41:
										goto IL_0278;
									case 42:
										goto IL_028a;
									case 43:
										goto IL_0295;
									case 44:
										goto IL_02a0;
									case 45:
										goto IL_02ab;
									case 47:
										goto IL_02b8;
									case 48:
										goto IL_02bc;
									case 46:
									case 49:
									case 50:
										goto IL_02c7;
									case 51:
										goto IL_02d2;
									case 52:
										goto IL_02dd;
									case 53:
										goto IL_02e8;
									case 54:
										goto IL_02f3;
									case 55:
										goto IL_0305;
									case 56:
									case 57:
										goto IL_0315;
									case 58:
										goto IL_0325;
									case 59:
										goto IL_0330;
									case 60:
										goto IL_033a;
									case 61:
										goto IL_03c4;
									case 62:
										goto IL_03e3;
									case 63:
									case 64:
										goto IL_03ed;
									case 65:
										goto IL_03f7;
									case 66:
										goto IL_0416;
									case 67:
									case 68:
										goto IL_0420;
									case 69:
										goto IL_042a;
									case 70:
										goto IL_0434;
									case 71:
										goto IL_043e;
									case 72:
										goto IL_0467;
									case 73:
										goto IL_047b;
									case 74:
										goto IL_04cd;
									case 76:
									case 78:
										goto IL_04ef;
									case 80:
									case 81:
										goto IL_054b;
									case 75:
									case 79:
									case 82:
									case 83:
										goto IL_059b;
									case 84:
										goto IL_05af;
									case 85:
									case 86:
										goto IL_05b9;
									case 87:
										goto end_IL_0000_3;
									case 89:
										num = 89;
										Interaction.MsgBox("Sketch could not be painted. Please try to refresh the sketch.\r\n[Error " + Conversions.ToString(Information.Err().Number) + ": " + Information.Err().Description + "]", MsgBoxStyle.Information, "Sketch: Paint error");
										goto case 90;
									case 90:
										num = 90;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 11:
									case 88:
									case 91:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_0315:
							num = 57;
							num5 = (short)unchecked(num5 + -1);
							goto IL_031e;
							IL_0010:
							num = 4;
							cSection = null;
							goto IL_0015;
							IL_0015:
							num = 5;
							cInternalVars = new CInternalVars();
							goto IL_001e;
							IL_001e:
							num = 6;
							if (mCanvas == null)
							{
								goto IL_0029;
							}
							goto IL_004d;
							IL_0029:
							num = 7;
							SetCanvas(new CVB6GraphicsObject(extPictureBox.CreateGraphicsObject(), mScaler), "extPictureBox");
							goto IL_004d;
							IL_004d:
							num = 9;
							if (!mdlSketch.IsDrawPossible(aShowMessage: false))
							{
								goto IL_0059;
							}
							goto IL_0068;
							IL_0059:
							num = 10;
							Close();
							goto end_IL_0000;
							IL_0068:
							num = 13;
							mdlInternalsCalc.CalculateAllPositionAndHeights();
							goto IL_0071;
							IL_0071:
							num = 14;
							mCanvas.BackColor = Color.White;
							goto IL_0085;
							IL_0085:
							num = 15;
							if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "printer", TextCompare: false) == 0)
							{
								goto IL_00ab;
							}
							goto IL_00d8;
							IL_00ab:
							num = 16;
							mCanvas.FontName = "Arial";
							goto IL_00bf;
							IL_00bf:
							num = 17;
							mCanvas.FontSize = 8f;
							goto IL_0172;
							IL_00d8:
							num = 19;
							if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "pictout", TextCompare: false) == 0)
							{
								goto IL_00fe;
							}
							goto IL_0137;
							IL_00fe:
							num = 20;
							mCanvas.Cls();
							goto IL_010d;
							IL_010d:
							num = 21;
							mCanvas.FontName = "Arial";
							goto IL_0121;
							IL_0121:
							num = 22;
							mCanvas.FontSize = 8f;
							goto IL_0172;
							IL_0137:
							num = 24;
							goto IL_013b;
							IL_013b:
							num = 25;
							mCanvas.Cls();
							goto IL_014a;
							IL_014a:
							num = 26;
							mCanvas.FontName = "Arial";
							goto IL_015e;
							IL_015e:
							num = 27;
							mCanvas.FontSize = 7f;
							goto IL_0172;
							IL_0172:
							num = 29;
							mCanvas.Scale(0f, (float)mdlSulcolGlobals.gProject.Column.SketchParams.scy, (float)mdlSulcolGlobals.gProject.Column.SketchParams.scx, 0f);
							goto IL_01b5;
							IL_01b5:
							num = 30;
							num5 = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
							goto IL_031e;
							IL_031e:
							if (num5 >= 1)
							{
								goto IL_01d4;
							}
							goto IL_0325;
							IL_0325:
							num = 58;
							cInternalVars.Init(cSection);
							goto IL_0330;
							IL_0330:
							num = 59;
							DrawAdditionalFlansches();
							goto IL_033a;
							IL_033a:
							num = 60;
							mCanvas.LineDashed((float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)(cInternalVars.LastSec().get_posy_E((short)1) - cInternalVars.LastSec().get_hgt_E((short)1) - 0.2), (float)mdlSulcolGlobals.gProject.Column.SketchParams.strtx, (float)(cInternalVars.FirstSec().get_posy_E((short)16) + cInternalVars.FirstSec().get_hgt_E((short)16) + 0.2), Color.Red);
							goto IL_03c4;
							IL_03c4:
							num = 61;
							if (mdlSulcolGlobals.gProject.Column.SketchParams.select_descr.RawValue)
							{
								goto IL_03e3;
							}
							goto IL_03ed;
							IL_03e3:
							num = 62;
							DoColumnDescription();
							goto IL_03ed;
							IL_03ed:
							num = 64;
							NumberTrays();
							goto IL_03f7;
							IL_03f7:
							num = 65;
							if (mdlSulcolGlobals.gProject.Column.SketchParams.select_meas.RawValue)
							{
								goto IL_0416;
							}
							goto IL_0420;
							IL_0416:
							num = 66;
							ColumnDimensioning();
							goto IL_0420;
							IL_0420:
							num = 68;
							DrawAndDescribeAdditionalManholes();
							goto IL_042a;
							IL_042a:
							num = 69;
							Legende();
							goto IL_0434;
							IL_0434:
							num = 70;
							Zeichenkopf();
							goto IL_043e;
							IL_043e:
							num = 71;
							if (Operators.CompareString(mdlSulcolGlobals.gProject.Column.SketchParams.direc_object, "extPictureBox", TextCompare: false) == 0)
							{
								goto IL_0467;
							}
							goto IL_05b9;
							IL_0467:
							num = 72;
							mCanvas.FontSize = 10f;
							goto IL_047b;
							IL_047b:
							num = 73;
							mCanvas.PSet((float)(130.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmx), (float)(260.0 * mdlSulcolGlobals.gProject.Column.SketchParams.mmy), Color.White);
							goto IL_04cd;
							IL_04cd:
							num = 74;
							switch (mdlSulcolGlobals.UnitTypeModel.unitType)
							{
							case mdlSulcolGlobals.UnitType.US:
								break;
							case mdlSulcolGlobals.UnitType.SI:
								goto IL_054b;
							default:
								goto IL_059b;
							}
							goto IL_04ef;
							IL_054b:
							num = 81;
							mCanvas.Print("Height:  " + Strings.Format(mdlSulcolGlobals.gProject.Column.SketchElements.Top.ColHeight / 1000.0, "#0.0#") + " m");
							goto IL_059b;
							IL_04ef:
							num = 78;
							mCanvas.Print("Height:  " + Strings.Format(mdlSulcolGlobals.gProject.Column.SketchElements.Top.ColHeight / 1000.0 / 0.3048, "#0.0#") + " ft");
							goto IL_059b;
							IL_059b:
							num = 83;
							mCanvas.FontSize = 7f;
							goto IL_05af;
							IL_05af:
							num = 84;
							RefreshColumnType();
							goto IL_05b9;
							IL_05b9:
							num = 86;
							SetHandles(cInternalVars);
							break;
							IL_01d4:
							num = 31;
							cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num5];
							goto IL_01f3;
							IL_01f3:
							num = 32;
							cInternalVars = cSection.GetInternalVars();
							goto IL_01fe;
							IL_01fe:
							num = 33;
							sumpf(cInternalVars);
							goto IL_0209;
							IL_0209:
							num = 34;
							DrawGasFeed(cInternalVars);
							goto IL_0214;
							IL_0214:
							num = 35;
							DrawGasDrawoff(cInternalVars, 0.0, 0.0, 0.0, "", aIsTraySpacing: false, "left");
							goto IL_0245;
							IL_0245:
							num = 36;
							if (cInternalVars.sec == cInternalVars.maxsec)
							{
								goto IL_0257;
							}
							goto IL_0262;
							IL_0257:
							num = 37;
							DrawFlansch(cInternalVars);
							goto IL_0262;
							IL_0262:
							num = 39;
							DrawColumnWallsAndNozzlesUnderCollector(cInternalVars);
							goto IL_026d;
							IL_026d:
							num = 40;
							sammler(cInternalVars);
							goto IL_0278;
							IL_0278:
							num = 41;
							if (cInternalVars.GetSection().SectionType == CSection.eSectionType.stPacking)
							{
								goto IL_028a;
							}
							goto IL_02b8;
							IL_028a:
							num = 42;
							träger(cInternalVars);
							goto IL_0295;
							IL_0295:
							num = 43;
							tragrost(cInternalVars);
							goto IL_02a0;
							IL_02a0:
							num = 44;
							packung(cInternalVars);
							goto IL_02ab;
							IL_02ab:
							num = 45;
							reservehgt(cInternalVars);
							goto IL_02c7;
							IL_02b8:
							num = 47;
							goto IL_02bc;
							IL_02bc:
							num = 48;
							tray(cInternalVars);
							goto IL_02c7;
							IL_02c7:
							num = 50;
							verteiler(cInternalVars);
							goto IL_02d2;
							IL_02d2:
							num = 51;
							manhole(cInternalVars);
							goto IL_02dd;
							IL_02dd:
							num = 52;
							DrawFlansch(cInternalVars);
							goto IL_02e8;
							IL_02e8:
							num = 53;
							kopf(cInternalVars);
							goto IL_02f3;
							IL_02f3:
							num = 54;
							if (cInternalVars.GetSection().SectionType == CSection.eSectionType.stTRAY)
							{
								goto IL_0305;
							}
							goto IL_0315;
							IL_0305:
							num = 55;
							DoColumnDescriptionTraySpacingNozzles(cInternalVars.GetSection());
							goto IL_0315;
							end_IL_0000_3:
							break;
						}
						num = 87;
						extPictureBox.Refresh();
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1999;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void SetHandles(CInternalVars iv)
		{
			checked
			{
				if (mShowHandles)
				{
					BasicScaler basicScaler = mScaler;
					float num = basicScaler.ScaleLengthX((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx - iv.diam / 2.0), aConserveSign: false) - 6f;
					float num2 = basicScaler.ScaleLengthX((float)(mdlSulcolGlobals.gProject.Column.SketchParams.strtx + iv.diam / 2.0), aConserveSign: false) + 6f;
					float num3 = (float)extPictureBox.Height - basicScaler.ScaleLengthY((float)(iv.get_posy_E((short)16) + iv.get_hgt_E((short)16)), aConserveSign: false) - 6f;
					float num4 = (float)extPictureBox.Height - basicScaler.ScaleLengthY((float)(iv.get_posy_E((short)1) - iv.get_hgt_E((short)1)), aConserveSign: false) + 6f;
					Point aTopLeft = new Point((int)Math.Round(num), (int)Math.Round(num3));
					Point aBottomRight = new Point((int)Math.Round(num2), (int)Math.Round(num4));
					extPictureBox.InitializeHandles(aTopLeft, aBottomRight);
					basicScaler = null;
				}
				else
				{
					extPictureBox.ClearHandles();
				}
			}
		}

		private void RefreshColumnType()
		{
			fraColumnType.Visible = !mdlSulcolGlobals.gProject.Column.HasVSTDistributor();
			CSketchParams sketchParams = mdlSulcolGlobals.gProject.Column.SketchParams;
			if (sketchParams.ForcedColumnType == CSketchParams.eColumnType.ctNone)
			{
				if (sketchParams.type_colf)
				{
					sketchParams.ForcedColumnType = CSketchParams.eColumnType.ctManhole;
				}
				else
				{
					sketchParams.ForcedColumnType = CSketchParams.eColumnType.ctFlansch;
				}
			}
			if (sketchParams.ForcedColumnType == CSketchParams.eColumnType.ctManhole)
			{
				optColumnTypeWelded.Checked = true;
			}
			else
			{
				optColumnTypeFlanged.Checked = true;
			}
			tlbManholes.Visible = sketchParams.type_colf;
			tlbFlanges.Visible = !sketchParams.type_colf;
			sketchParams = null;
		}

		private double FindIntersectionX(double aBeginPointX, double aBeginPointY, double aEndPointX, double aEndPointY, double aYPosition)
		{
			double num = (aEndPointX - aBeginPointX) / (aEndPointY - aBeginPointY);
			double num2 = (aYPosition - aBeginPointY) * num;
			return aBeginPointX + num2;
		}

		private void WriteTrayNumber(double aPosY, string aText, CSection section)
		{
			mCanvas.CurrentX = (float)(section.SketchInfo.PosX + 0.1);
			mCanvas.CurrentY = (float)aPosY;
			mCanvas.Print(aText);
		}

		private short numberOfPackingElements(CInternalVars iv)
		{
			double num = mdlPackingCalc.ElementHeight(Conversions.ToShort(iv.packtype_f), iv.mat_packf);
			if (!(iv.isNutterRing | iv.halfhgt_f))
			{
				return checked((short)Math.Round(iv.hgtf / num));
			}
			return -1;
		}

		private void Checkbox_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.nozzletab.RawValue = chkLegendVisible.CheckState == CheckState.Checked;
				mShowHandles = chkEnableHandles.Checked;
				zeichnen();
			}
		}

		private void chkMeasurementOn_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				chkMeasurementIntern.Visible = chkMeasurementOn.CheckState != CheckState.Unchecked;
			}
		}

		private void chkDescriptionOn_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			chkDescriptionIntern.Visible = chkDescriptionOn.CheckState != CheckState.Unchecked;
		}

		private void optColumnTypeFlanged_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && mdlSulcolGlobals.gProject.Column.SketchParams.ForcedColumnType != CSketchParams.eColumnType.ctFlansch)
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.ForcedColumnType = CSketchParams.eColumnType.ctFlansch;
				SetAllSectionsTotalView();
				SetCanvas(new CVB6GraphicsObject(extPictureBox.CreateGraphicsObject(), mScaler), "extPictureBox");
				zeichnen();
			}
		}

		private void optColumnTypeWelded_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && mdlSulcolGlobals.gProject.Column.SketchParams.ForcedColumnType != CSketchParams.eColumnType.ctManhole)
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.ForcedColumnType = CSketchParams.eColumnType.ctManhole;
				SetAllSectionsTotalView();
				SetCanvas(new CVB6GraphicsObject(extPictureBox.CreateGraphicsObject(), mScaler), "extPictureBox");
				zeichnen();
			}
		}

		private void Checkbox_MouseUp(object eventSender, MouseEventArgs eventArgs)
		{
			zeichnen();
		}

		private void Draw_LDP(CInternalVars iv, double aPosX, double aPosY, double aLength, double aDiam, string aPosition = "left")
		{
			short multipleFaktor = GetMultipleFaktor(aPosition);
			Draw_LD(iv, aPosX, aPosY, aLength, aDiam, aPosition);
			mCanvas.Line((float)aPosX, (float)(aPosY + iv.feed_abst_E_G + 1.0833333333333333 * aDiam), (float)((double)multipleFaktor * (2.0 / 3.0 * aDiam)), 0f, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, 0f, (float)(-1.1666666666666667 * aDiam), aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.Line(0f, 0f, (float)((double)multipleFaktor * (1.0 / 6.0 * aDiam)), (float)(1.1666666666666667 * aDiam), Color.Black, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true, aBox: true);
			mCanvas.Line((float)((double)multipleFaktor * (-1.0 / 6.0 * aDiam)), (float)(-1.1666666666666667 * aDiam), (float)((double)multipleFaktor * (-2.0 / 3.0 * aDiam)), 0f, aPt1RelativeToCurrentLoc: true, aPt2RelativeToPt1: true);
			mCanvas.LineDashed((float)(aPosX - (double)multipleFaktor * (1.5 * aLength)), (float)(aPosY + iv.feed_abst_E_G + 0.5 * aDiam), (float)((double)multipleFaktor * (2.0 * aLength)), 0f, Color.Red, aPt1RelativeToCurrentLoc: false, aPt2RelativeToPt1: true);
		}

		private void frmSketch_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void frmSketch_Resize(object eventSender, EventArgs eventArgs)
		{
			checked
			{
				if ((double)pnlPic.Width > (double)pnlPic.Height * 0.7)
				{
					extPictureBox.Width = (int)Math.Round((double)pnlPic.Height * 0.7);
					extPictureBox.Height = pnlPic.Height;
				}
				else
				{
					extPictureBox.Width = pnlPic.Width;
					extPictureBox.Height = (int)Math.Round((double)pnlPic.Width / 0.7);
				}
			}
		}

		private void frmSketch_Paint(object sender, PaintEventArgs e)
		{
			zeichnen();
			SetCanvas(null, string.Empty);
		}

		private void mBedTableForm_Changed(Dictionary<string, string>[] aNewValues)
		{
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				CSection cSection;
				Dictionary<string, string> dictionary;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num2];
					dictionary = aNewValues[num2 - 1];
					CSection cSection2 = cSection;
					cSection2.SketchInfo.CustomPosY = Conversion.Val(dictionary["Position"]);
					cSection2.SectionInternals.ManholeConeSketchInfo.CustomPosY = Conversion.Val(dictionary["ConePos"]) / 1000.0;
					cSection2.SectionInternals.ConicalSegmentSketchInfo.CustomPosY = Conversion.Val(dictionary["ConeHgt"]) / 1000.0;
					if (cSection2.SketchInfo.CustomizedPosition != Conversions.ToBoolean(dictionary["CustPos"]))
					{
						cSection2.SketchInfo.CustomizedPosition = Conversions.ToBoolean(dictionary["CustPos"]);
						if (!cSection2.SketchInfo.CustomizedPosition)
						{
							cSection2.SketchInfo.CustomPosY = 0.0;
							zeichnen();
							cSection2.SketchInfo.CustomPosY = cSection2.SketchInfo.ColHeight;
						}
						mBedTableForm.SetRowData((short)(num2 - 1), new object[5]
						{
							"Bed " + Conversions.ToString(cSection2.SectionNumber),
							cSection2.SketchInfo.CustomPosY,
							cSection2.SketchInfo.CustomizedPosition,
							cSection2.SectionInternals.ManholeConeSketchInfo.CustomPosY * 1000.0,
							cSection2.SectionInternals.ConicalSegmentSketchInfo.CustomPosY * 1000.0
						}, Conversions.ToShort(Interaction.IIf(cSection2.SketchInfo.CustomizedPosition, 30, 28)));
					}
					else
					{
						zeichnen();
					}
					cSection2 = null;
				}
				cSection = null;
				dictionary = null;
			}
		}

		private void mBedTableForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			mBedTableForm = new frmGrid();
		}

		private void mBedTableForm_ResotreDefaults()
		{
			checked
			{
				short num = (short)mdlSulcolGlobals.gProject.SectionController.sections.Count;
				CSection cSection;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num2];
					CSection cSection2 = cSection;
					if (!cSection2.SketchInfo.CustomizedPosition)
					{
						cSection2.SketchInfo.CustomPosY = 0.0;
					}
					cSection2.SectionInternals.ManholeConeSketchInfo.CustomPosY = 0.0;
					cSection2.SectionInternals.ConicalSegmentSketchInfo.CustomPosY = 0.0;
					cSection2 = null;
				}
				zeichnen();
				ShowBedTable();
				cSection = null;
			}
		}

		private void UnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			if (mNozzleTableForm != null)
			{
				mNozzleTableForm.Close();
			}
			if (mManholeTableForm != null)
			{
				mManholeTableForm.Close();
			}
			if (mFlangeTableForm != null)
			{
				mFlangeTableForm.Close();
			}
			if (mBedTableForm != null)
			{
				mBedTableForm.Close();
			}
			if (Visible)
			{
				zeichnen();
			}
		}

		private void Toolbarbutton_Click(object eventSender, EventArgs eventArgs)
		{
			ToolStripItem toolStripItem = (ToolStripItem)eventSender;
			switch (toolStripItem.ToolTipText)
			{
			case "Save to PNG...":
				mnuSavePNG_Click();
				break;
			case "Refresh":
				zeichnen();
				break;
			case "Reset":
				DoReset();
				break;
			case "Print sketch":
				DoPrint();
				break;
			case "Nozzles...":
				ShowNozzleTable();
				mNozzleTableForm.BringToFront();
				break;
			case "Manage Manholes":
				ShowManholeTable();
				mManholeTableForm.BringToFront();
				break;
			case "Manage Flanges":
				ShowFlangeTable();
				mFlangeTableForm.BringToFront();
				break;
			case "Manage Column":
				ShowBedTable();
				mBedTableForm.BringToFront();
				break;
			}
		}

		private void mFlangeTableForm_AddNew()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			column.AddFlanschDescription();
			zeichnen();
			ShowFlangeTable();
			column = null;
		}

		private void mFlangeTableForm_Changed(Dictionary<string, string>[] aNewValues)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			checked
			{
				short num = (short)(column.Flanges.Count - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Dictionary<string, string> dictionary = aNewValues[num2];
					if (Operators.CompareString(dictionary["Name"], "", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(column.Flanges[num2 + 1], null, "Name", new object[1] { dictionary["Name"] }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.Flanges[num2 + 1], null, "Position", new object[0], null, null, null), null, "UnifiedValue", new object[1] { Conversion.Val(dictionary["Position"]) }, null, null, OptimisticSet: false, RValueBase: true);
				}
				zeichnen();
				column = null;
			}
		}

		private void mFlangeTableForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			mFlangeTableForm = new frmGrid();
		}

		private void mFlangeTableForm_Remove(Dictionary<string, string>[] aValuesToRemove)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			checked
			{
				short num = (short)Information.UBound(aValuesToRemove);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Dictionary<string, string> dictionary = aValuesToRemove[num2];
					short num3 = (short)column.Flanges.Count;
					for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
					{
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(column.Flanges[num4], null, "Name", new object[0], null, null, null), dictionary["Name"], TextCompare: false))
						{
							column.Flanges.Remove(num4);
							break;
						}
					}
				}
				zeichnen();
				ShowFlangeTable();
				column = null;
			}
		}

		private void mFlangeTableForm_ResotreDefaults()
		{
			while (mdlSulcolGlobals.gProject.Column.Flanges.Count != 0)
			{
				mdlSulcolGlobals.gProject.Column.Flanges.Remove(1);
			}
			CProject.KeyProvider.ResetCounter("Flange");
			zeichnen();
			ShowFlangeTable();
		}

		private void mManholeTableForm_AddNew()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			column.AddManholeDescription("M", "Manhole", 0, 0.0, 600.0, aVisible: true);
			zeichnen();
			ShowManholeTable();
			column = null;
		}

		private void mManholeTableForm_Changed(Dictionary<string, string>[] aNewValues)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			checked
			{
				short num = (short)(column.Manholes.Count - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Dictionary<string, string> dictionary = aNewValues[num2];
					if (Operators.CompareString(dictionary["Name"], "", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(column.Manholes[num2 + 1], null, "Name", new object[1] { dictionary["Name"] }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.Manholes[num2 + 1], null, "Size", new object[0], null, null, null), null, "UnifiedValue", new object[1] { Conversion.Val(dictionary["Diameter"]) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(column.Manholes[num2 + 1], null, "Remark", new object[1] { dictionary["Label"] }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(column.Manholes[num2 + 1], null, "Position", new object[0], null, null, null), null, "UnifiedValue", new object[0], null, null, null), Conversion.Val(dictionary["Position"]), TextCompare: false))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.Manholes[num2 + 1], null, "SketchInfo", new object[0], null, null, null), null, "CustomPosY", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.Manholes[num2 + 1], null, "Position", new object[0], null, null, null), null, "UnifiedValue", new object[1] { Conversion.Val(dictionary["Position"]) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(column.Manholes[num2 + 1], null, "Visible", new object[1] { dictionary["Visible"] }, null, null, OptimisticSet: false, RValueBase: true);
				}
				zeichnen();
				column = null;
			}
		}

		private void mManholeTableForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			mManholeTableForm = new frmGrid();
		}

		private void mManholeTableForm_Remove(Dictionary<string, string>[] aValuesToRemove)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			checked
			{
				short num = (short)Information.UBound(aValuesToRemove);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Dictionary<string, string> dictionary = aValuesToRemove[num2];
					short num3 = (short)column.Manholes.Count;
					for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
					{
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(column.Manholes[num4], null, "Name", new object[0], null, null, null), dictionary["Name"], TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(column.Manholes[num4], null, "SectionNumber", new object[0], null, null, null), 0, TextCompare: false))
							{
								Interaction.MsgBox("This manhole can not be removed!");
								return;
							}
							column.Manholes.Remove(num4);
							break;
						}
					}
				}
				zeichnen();
				ShowManholeTable();
				column = null;
			}
		}

		private void mManholeTableForm_ResotreDefaults()
		{
			while (mdlSulcolGlobals.gProject.Column.Manholes.Count != 0)
			{
				mdlSulcolGlobals.gProject.Column.Manholes.Remove(1);
			}
			SetAllSectionsTotalView();
			zeichnen();
			ShowManholeTable();
		}

		private void mNozzleTableForm_Changed(Array aNewValues)
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			checked
			{
				short num = (short)(column.nozzles.Count - 1);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					Dictionary<string, string> dictionary = (Dictionary<string, string>)NewLateBinding.LateIndexGet(aNewValues, new object[1] { num2 }, null);
					if (Operators.CompareString(dictionary["Nozzle"], "", TextCompare: false) != 0)
					{
						NewLateBinding.LateSetComplex(column.nozzles[num2 + 1], null, "Name", new object[1] { dictionary["Nozzle"] }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.nozzles[num2 + 1], null, "Size", new object[0], null, null, null), null, "UnifiedValue", new object[1] { Conversion.Val(dictionary["Diam"]) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(column.nozzles[num2 + 1], null, "Remark", new object[1] { dictionary["Remark"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(column.nozzles[num2 + 1], null, "Position", new object[0], null, null, null), null, "UnifiedValue", new object[1] { Conversion.Val(dictionary["Position"]) }, null, null, OptimisticSet: false, RValueBase: true);
				}
				zeichnen();
				column = null;
			}
		}

		private void mNozzleTableForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			mNozzleTableForm = new frmGrid();
		}

		private void mNozzleTableForm_ResotreDefaults()
		{
			while (mdlSulcolGlobals.gProject.Column.nozzles.Count != 0)
			{
				mdlSulcolGlobals.gProject.Column.nozzles.Remove(1);
			}
			mdlSulcolGlobals.gProject.Column.TraySpacingController.AddAllTraySpacingNozzleLabelsAndRemarks();
			SetAllSectionsTotalView();
			zeichnen();
			ShowNozzleTable();
		}

		private void mPrintdocument_PrintPage(object sender, PrintPageEventArgs e)
		{
			SetCanvas(new CVB6GraphicsObject(e.Graphics, mScaler), "printer");
			zeichnen();
			SetCanvas(null, string.Empty);
		}

		private void mnuSavePNG_Click()
		{
			string text = string.Empty;
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			Cursor.Current = Cursors.WaitCursor;
			SaveFileDialog saveFileDialog2 = saveFileDialog;
			saveFileDialog2.Title = "Save Sketch as PNG";
			saveFileDialog2.Filter = "All Files (*.*)|*.*|PNG-Files (*.png)|*.png";
			saveFileDialog2.FilterIndex = 2;
			if (saveFileDialog2.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog2.FileName;
			}
			if (!string.IsNullOrEmpty(text))
			{
				saveFileDialog2 = null;
				DrawToNewSketchBitmap().Save(text);
			}
			Cursor.Current = Cursors.Default;
		}

		private void extPictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			CInternalVars internalVars = mdlSulcolGlobals.gProject.SectionController.Last.GetInternalVars();
			float num = mScaler.UndoXPointScaling(e.X);
			float num2 = mScaler.UndoYPointScaling(e.Y);
			if (((double)num2 >= internalVars.get_posy_E((short)1)) & ((double)num2 <= internalVars.get_posy_E((short)5) + internalVars.get_hgt_E((short)5)) & ((double)num >= mdlSulcolGlobals.gProject.Column.SketchParams.strtx - internalVars.diamf / 2.0) & ((double)num <= mdlSulcolGlobals.gProject.Column.SketchParams.strtx + internalVars.diamf / 2.0))
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.inlet_visible = !mdlSulcolGlobals.gProject.Column.SketchParams.inlet_visible;
			}
			if (((double)num2 <= internalVars.get_posy_E((short)1)) & ((double)num >= mdlSulcolGlobals.gProject.Column.SketchParams.strtx - internalVars.diamf / 2.0) & ((double)num <= mdlSulcolGlobals.gProject.Column.SketchParams.strtx + internalVars.diamf / 2.0))
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.sumpf_visible = !mdlSulcolGlobals.gProject.Column.SketchParams.sumpf_visible;
			}
			internalVars = mdlSulcolGlobals.gProject.SectionController.first.GetInternalVars();
			if (((double)num2 >= internalVars.get_posy_E((short)16)) & ((double)num2 <= internalVars.get_posy_E((short)16) + internalVars.get_hgt_E((short)16)) & ((double)num >= mdlSulcolGlobals.gProject.Column.SketchParams.strtx - internalVars.diamf / 2.0) & ((double)num <= mdlSulcolGlobals.gProject.Column.SketchParams.strtx + internalVars.diamf / 2.0))
			{
				mdlSulcolGlobals.gProject.Column.SketchParams.kopf_visible = !mdlSulcolGlobals.gProject.Column.SketchParams.kopf_visible;
			}
			IEnumerator enumerator = default(IEnumerator);
			CSection cSection;
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					cSection = (CSection)enumerator.Current;
					internalVars = cSection.GetInternalVars();
					if (((double)num2 >= internalVars.get_posy_E((short)10)) & ((double)num2 <= internalVars.get_posy_E((short)10) + internalVars.get_hgt_E((short)10)) & ((double)num >= mdlSulcolGlobals.gProject.Column.SketchParams.strtx - internalVars.diamf / 2.0) & ((double)num <= mdlSulcolGlobals.gProject.Column.SketchParams.strtx + internalVars.diamf / 2.0))
					{
						internalVars.pa_totalview = !internalVars.pa_totalview;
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
			internalVars.WriteBack();
			zeichnen();
			cSection = null;
			internalVars = null;
		}

		private void extPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			double num = ((double)mScaler.UndoXPointScaling(e.X) - mdlSulcolGlobals.gProject.Column.SketchParams.strtx) * 1000.0;
			double num2 = ((double)mScaler.UndoYPointScaling(e.Y) - mdlSulcolGlobals.gProject.Column.SketchParams.strty) * 1000.0;
			statusBar.Items[0].Text = "X: " + Strings.Format(num, "#0");
			statusBar.Items[1].Text = "Y: " + Strings.Format(num2, "#0");
		}

		private void extPictureBox_Paint(object sender, PaintEventArgs e)
		{
		}

		private void extPictureBox_SizeChangedEvent(object sender, HandleSizeChangedEventArgs e)
		{
			float num = Conversions.ToSingle(Interaction.IIf(e.DeltaX == 0f, 0, e.DeltaX / mScaler.ScaleFactorX()));
			float num2 = Conversions.ToSingle(Interaction.IIf(e.DeltaY == 0f, 0, e.DeltaY / mScaler.ScaleFactorY()));
			float num3 = Conversions.ToSingle(Interaction.IIf(e.DeltaWidth == 0f, 0, e.DeltaWidth / mScaler.ScaleFactorX()));
			float num4 = Conversions.ToSingle(Interaction.IIf(e.DeltaHeight == 0f, 0, e.DeltaHeight / mScaler.ScaleFactorY()));
			CColumn column = mdlSulcolGlobals.gProject.Column;
			double num5 = column.SketchElements.Top.PosY + column.SketchElements.Top.Height - (column.SketchElements.Sump.PosY - column.SketchElements.Sump.Height);
			double maxDiameter = column.GetMaxDiameter();
			CSketchParams sketchParams = column.SketchParams;
			double num6 = maxDiameter / (maxDiameter + (double)num3);
			double num7 = num5 / (num5 + (double)num4);
			if (num3 != 0f)
			{
				sketchParams.scx *= num6;
				if (num == 0f)
				{
					sketchParams.strtx = sketchParams.strtx * num6 + (double)(num3 / 2f) * num6;
				}
				else
				{
					sketchParams.strtx = sketchParams.strtx * num6 + (double)(num / 2f) * num6;
				}
			}
			if (num2 != 0f)
			{
				sketchParams.scy *= num7;
				sketchParams.strty *= num7;
			}
			if (num4 != 0f && num2 == 0f)
			{
				sketchParams.scy *= num7;
				sketchParams.strty = sketchParams.strty * num7 - (double)num4 * num7;
			}
			if (num3 == 0f && num != 0f)
			{
				sketchParams.strtx = sketchParams.strtx * num6 + (double)num * num6;
			}
			if (num4 == 0f && num2 != 0f)
			{
				sketchParams.strty = sketchParams.strty * num7 - (double)num2 * num7;
			}
			sketchParams.scx_scale = sketchParams.scx / sketchParams.scy;
			sketchParams.scy_scale = sketchParams.scy / sketchParams.scx;
			sketchParams.mmx = sketchParams.scx / 210.0;
			sketchParams.mmy = sketchParams.scy / 300.0;
			sketchParams = null;
			column = null;
			zeichnen();
		}

		private void DisposeGuiElements()
		{
			ClassExtensions.DisposeIfNotNothing(mMesurementOnGui);
			mMesurementOnGui = null;
			ClassExtensions.DisposeIfNotNothing(mDescriptionOnGui);
			mDescriptionOnGui = null;
			ClassExtensions.DisposeIfNotNothing(mMesurementInternGui);
			mMesurementInternGui = null;
			ClassExtensions.DisposeIfNotNothing(mDescriptionInternGui);
			mDescriptionInternGui = null;
			ClassExtensions.DisposeIfNotNothing(mPessimisticDesignGui);
			mPessimisticDesignGui = null;
			ClassExtensions.DisposeIfNotNothing(mLegendVisibleGui);
			mLegendVisibleGui = null;
			ClassExtensions.DisposeIfNotNothing(mOffsetPacking);
			mOffsetPacking = null;
			ClassExtensions.DisposeIfNotNothing(mReverseTrayNumbers);
			mReverseTrayNumbers = null;
		}
	}
}
