using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.Output;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmExportRTF : Form
	{
		public enum ShowType
		{
			stSections = 0,
			stIntern = 3
		}

		private IContainer components;

		[AccessedThroughProperty("chkEngineering")]
		private CheckBox _chkEngineering;

		[AccessedThroughProperty("optOnePackingMinMax")]
		private RadioButton _optOnePackingMinMax;

		[AccessedThroughProperty("optPackingsGroupedInThrees")]
		private RadioButton _optPackingsGroupedInThrees;

		[AccessedThroughProperty("pnlPackingGrouping")]
		private Panel _pnlPackingGrouping;

		[AccessedThroughProperty("optSectionsCustomer")]
		private RadioButton _optSectionsCustomer;

		[AccessedThroughProperty("chkPrintInternals")]
		private CheckBox _chkPrintInternals;

		[AccessedThroughProperty("optSectionsIntern")]
		private RadioButton _optSectionsIntern;

		[AccessedThroughProperty("fraPrintProperties")]
		private GroupBox _fraPrintProperties;

		[AccessedThroughProperty("cmdPrintAll")]
		private Button _cmdPrintAll;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdPrint")]
		private Button _cmdPrint;

		[AccessedThroughProperty("cboCollection")]
		private ComboBox _cboCollection;

		public SaveFileDialog CommonDialog1Save;

		[AccessedThroughProperty("rtbExport")]
		private RichTextBox _rtbExport;

		[AccessedThroughProperty("imgLogo")]
		private PictureBox _imgLogo;

		[AccessedThroughProperty("lblDescription")]
		private Label _lblDescription;

		[AccessedThroughProperty("pnlTypeSelect")]
		private Panel _pnlTypeSelect;

		[AccessedThroughProperty("pnlTop")]
		private Panel _pnlTop;

		[AccessedThroughProperty("pnlPageselection")]
		private Panel _pnlPageselection;

		[AccessedThroughProperty("pnlBottom")]
		private Panel _pnlBottom;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("chkPrintSummary")]
		private CheckBox _chkPrintSummary;

		private bool mDontDraw;

		private Collection mCollection;

		private int mLineWidth;

		private const int WM_USER = 1024;

		private const int EM_SETTARGETDEVICE = 1096;

		private const int PHYSICALOFFSETX = 112;

		private const int MARGIN_LEFT = 1152;

		private const int MARGIN_RIGHT = 720;

		private const int MARGIN_TOP = 432;

		private const int MARGIN_BOTTOM = 288;

		private const int A4_PAPER_WIDTH = 11907;

		private const int A4_PAPER_HEIGHT = 16840;

		private const int LETTER_PAPER_WIDTH = 12242;

		private const int LETTER_PAPER_HEIGHT = 15842;

		private string mTempFileName;

		private bool mInitializing;

		[SpecialName]
		private bool _0024STATIC_0024Dispose_002420112_0024fTerminateCalled;

		public virtual CheckBox chkEngineering
		{
			get
			{
				return _chkEngineering;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkEngineering_CheckStateChanged;
				if (_chkEngineering != null)
				{
					_chkEngineering.CheckStateChanged -= value2;
				}
				_chkEngineering = value;
				if (_chkEngineering != null)
				{
					_chkEngineering.CheckStateChanged += value2;
				}
			}
		}

		public virtual RadioButton optOnePackingMinMax
		{
			get
			{
				return _optOnePackingMinMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_optOnePackingMinMax = value;
			}
		}

		public virtual RadioButton optPackingsGroupedInThrees
		{
			get
			{
				return _optPackingsGroupedInThrees;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optPackingsGroupedInThrees_CheckedChanged;
				if (_optPackingsGroupedInThrees != null)
				{
					_optPackingsGroupedInThrees.CheckedChanged -= value2;
				}
				_optPackingsGroupedInThrees = value;
				if (_optPackingsGroupedInThrees != null)
				{
					_optPackingsGroupedInThrees.CheckedChanged += value2;
				}
			}
		}

		public virtual Panel pnlPackingGrouping
		{
			get
			{
				return _pnlPackingGrouping;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlPackingGrouping = value;
			}
		}

		public virtual RadioButton optSectionsCustomer
		{
			get
			{
				return _optSectionsCustomer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optSectionsCustomer_CheckedChanged;
				if (_optSectionsCustomer != null)
				{
					_optSectionsCustomer.CheckedChanged -= value2;
				}
				_optSectionsCustomer = value;
				if (_optSectionsCustomer != null)
				{
					_optSectionsCustomer.CheckedChanged += value2;
				}
			}
		}

		public virtual CheckBox chkPrintInternals
		{
			get
			{
				return _chkPrintInternals;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkPrintInternals_CheckStateChanged;
				if (_chkPrintInternals != null)
				{
					_chkPrintInternals.CheckStateChanged -= value2;
				}
				_chkPrintInternals = value;
				if (_chkPrintInternals != null)
				{
					_chkPrintInternals.CheckStateChanged += value2;
				}
			}
		}

		public virtual RadioButton optSectionsIntern
		{
			get
			{
				return _optSectionsIntern;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optSectionsIntern_CheckedChanged;
				if (_optSectionsIntern != null)
				{
					_optSectionsIntern.CheckedChanged -= value2;
				}
				_optSectionsIntern = value;
				if (_optSectionsIntern != null)
				{
					_optSectionsIntern.CheckedChanged += value2;
				}
			}
		}

		public virtual GroupBox fraPrintProperties
		{
			get
			{
				return _fraPrintProperties;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraPrintProperties = value;
			}
		}

		public virtual Button cmdPrintAll
		{
			get
			{
				return _cmdPrintAll;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPrintAll_Click;
				if (_cmdPrintAll != null)
				{
					_cmdPrintAll.Click -= value2;
				}
				_cmdPrintAll = value;
				if (_cmdPrintAll != null)
				{
					_cmdPrintAll.Click += value2;
				}
			}
		}

		public virtual Button cmdCancel
		{
			get
			{
				return _cmdCancel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCancel_Click;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click -= value2;
				}
				_cmdCancel = value;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click += value2;
				}
			}
		}

		public virtual Button cmdPrint
		{
			get
			{
				return _cmdPrint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPrint_Click;
				if (_cmdPrint != null)
				{
					_cmdPrint.Click -= value2;
				}
				_cmdPrint = value;
				if (_cmdPrint != null)
				{
					_cmdPrint.Click += value2;
				}
			}
		}

		public virtual ComboBox cboCollection
		{
			get
			{
				return _cboCollection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboCollection_SelectedIndexChanged;
				if (_cboCollection != null)
				{
					_cboCollection.SelectedIndexChanged -= value2;
				}
				_cboCollection = value;
				if (_cboCollection != null)
				{
					_cboCollection.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual RichTextBox rtbExport
		{
			get
			{
				return _rtbExport;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_rtbExport = value;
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

		public virtual Label lblDescription
		{
			get
			{
				return _lblDescription;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDescription = value;
			}
		}

		internal virtual Panel pnlTypeSelect
		{
			get
			{
				return _pnlTypeSelect;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlTypeSelect = value;
			}
		}

		internal virtual Panel pnlTop
		{
			get
			{
				return _pnlTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlTop = value;
			}
		}

		internal virtual Panel pnlPageselection
		{
			get
			{
				return _pnlPageselection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlPageselection = value;
			}
		}

		internal virtual Panel pnlBottom
		{
			get
			{
				return _pnlBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pnlBottom = value;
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

		public virtual CheckBox chkPrintSummary
		{
			get
			{
				return _chkPrintSummary;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkPrintSummary_CheckedChanged;
				if (_chkPrintSummary != null)
				{
					_chkPrintSummary.CheckedChanged -= value2;
				}
				_chkPrintSummary = value;
				if (_chkPrintSummary != null)
				{
					_chkPrintSummary.CheckedChanged += value2;
				}
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_0024STATIC_0024Dispose_002420112_0024fTerminateCalled)
				{
					Form_Dispose();
					_0024STATIC_0024Dispose_002420112_0024fTerminateCalled = true;
				}
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmExportRTF));
			this.fraPrintProperties = new System.Windows.Forms.GroupBox();
			this.pnlPackingGrouping = new System.Windows.Forms.Panel();
			this.optOnePackingMinMax = new System.Windows.Forms.RadioButton();
			this.optPackingsGroupedInThrees = new System.Windows.Forms.RadioButton();
			this.pnlTypeSelect = new System.Windows.Forms.Panel();
			this.chkPrintSummary = new System.Windows.Forms.CheckBox();
			this.chkEngineering = new System.Windows.Forms.CheckBox();
			this.optSectionsCustomer = new System.Windows.Forms.RadioButton();
			this.chkPrintInternals = new System.Windows.Forms.CheckBox();
			this.optSectionsIntern = new System.Windows.Forms.RadioButton();
			this.cmdPrintAll = new System.Windows.Forms.Button();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdPrint = new System.Windows.Forms.Button();
			this.cboCollection = new System.Windows.Forms.ComboBox();
			this.CommonDialog1Save = new System.Windows.Forms.SaveFileDialog();
			this.rtbExport = new System.Windows.Forms.RichTextBox();
			this.imgLogo = new System.Windows.Forms.PictureBox();
			this.lblDescription = new System.Windows.Forms.Label();
			this.pnlTop = new System.Windows.Forms.Panel();
			this.pnlPageselection = new System.Windows.Forms.Panel();
			this.pnlBottom = new System.Windows.Forms.Panel();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraPrintProperties.SuspendLayout();
			this.pnlPackingGrouping.SuspendLayout();
			this.pnlTypeSelect.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.imgLogo).BeginInit();
			this.pnlTop.SuspendLayout();
			this.pnlPageselection.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			this.SuspendLayout();
			this.fraPrintProperties.BackColor = System.Drawing.SystemColors.Control;
			this.fraPrintProperties.Controls.Add(this.pnlPackingGrouping);
			this.fraPrintProperties.Controls.Add(this.pnlTypeSelect);
			this.fraPrintProperties.Dock = System.Windows.Forms.DockStyle.Left;
			this.fraPrintProperties.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.fraPrintProperties.Location = new System.Drawing.Point(0, 0));
			this.fraPrintProperties.Name = "fraPrintProperties";
			System.Windows.Forms.Padding padding2 = (this.fraPrintProperties.Padding = new System.Windows.Forms.Padding(0));
			this.fraPrintProperties.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.fraPrintProperties.Size = new System.Drawing.Size(416, 76));
			this.fraPrintProperties.TabIndex = 6;
			this.fraPrintProperties.TabStop = false;
			this.fraPrintProperties.Text = "Print properties";
			this.pnlPackingGrouping.BackColor = System.Drawing.SystemColors.Control;
			this.pnlPackingGrouping.Controls.Add(this.optOnePackingMinMax);
			this.pnlPackingGrouping.Controls.Add(this.optPackingsGroupedInThrees);
			this.pnlPackingGrouping.Cursor = System.Windows.Forms.Cursors.Default;
			this.pnlPackingGrouping.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlPackingGrouping.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.pnlPackingGrouping.Location = new System.Drawing.Point(180, 13));
			this.pnlPackingGrouping.Name = "pnlPackingGrouping";
			padding2 = (this.pnlPackingGrouping.Padding = new System.Windows.Forms.Padding(3));
			this.pnlPackingGrouping.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.pnlPackingGrouping.Size = new System.Drawing.Size(233, 63));
			this.pnlPackingGrouping.TabIndex = 11;
			this.pnlPackingGrouping.Text = "Frame1";
			this.optOnePackingMinMax.AutoSize = true;
			this.optOnePackingMinMax.BackColor = System.Drawing.SystemColors.Control;
			this.optOnePackingMinMax.Cursor = System.Windows.Forms.Cursors.Default;
			this.optOnePackingMinMax.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optOnePackingMinMax.Location = new System.Drawing.Point(5, 25));
			this.optOnePackingMinMax.Name = "optOnePackingMinMax";
			this.optOnePackingMinMax.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optOnePackingMinMax.Size = new System.Drawing.Size(223, 17));
			this.optOnePackingMinMax.TabIndex = 13;
			this.optOnePackingMinMax.TabStop = true;
			this.optOnePackingMinMax.Text = "1 Packing / Detailp. (incl. Min-/Max-Load)";
			this.optOnePackingMinMax.UseVisualStyleBackColor = false;
			this.optPackingsGroupedInThrees.AutoSize = true;
			this.optPackingsGroupedInThrees.BackColor = System.Drawing.SystemColors.Control;
			this.optPackingsGroupedInThrees.Cursor = System.Windows.Forms.Cursors.Default;
			this.optPackingsGroupedInThrees.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optPackingsGroupedInThrees.Location = new System.Drawing.Point(5, 6));
			this.optPackingsGroupedInThrees.Name = "optPackingsGroupedInThrees";
			this.optPackingsGroupedInThrees.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optPackingsGroupedInThrees.Size = new System.Drawing.Size(140, 17));
			this.optPackingsGroupedInThrees.TabIndex = 12;
			this.optPackingsGroupedInThrees.TabStop = true;
			this.optPackingsGroupedInThrees.Text = "3 Packings / Detailpage";
			this.optPackingsGroupedInThrees.UseVisualStyleBackColor = false;
			this.pnlTypeSelect.Controls.Add(this.chkPrintSummary);
			this.pnlTypeSelect.Controls.Add(this.chkEngineering);
			this.pnlTypeSelect.Controls.Add(this.optSectionsCustomer);
			this.pnlTypeSelect.Controls.Add(this.chkPrintInternals);
			this.pnlTypeSelect.Controls.Add(this.optSectionsIntern);
			this.pnlTypeSelect.Dock = System.Windows.Forms.DockStyle.Left;
			point2 = (this.pnlTypeSelect.Location = new System.Drawing.Point(0, 13));
			this.pnlTypeSelect.Name = "pnlTypeSelect";
			padding2 = (this.pnlTypeSelect.Padding = new System.Windows.Forms.Padding(3));
			size2 = (this.pnlTypeSelect.Size = new System.Drawing.Size(180, 63));
			this.pnlTypeSelect.TabIndex = 15;
			this.chkPrintSummary.AutoSize = true;
			this.chkPrintSummary.BackColor = System.Drawing.SystemColors.Control;
			this.chkPrintSummary.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPrintSummary.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkPrintSummary.Location = new System.Drawing.Point(84, 45));
			this.chkPrintSummary.Name = "chkPrintSummary";
			this.chkPrintSummary.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkPrintSummary.Size = new System.Drawing.Size(93, 17));
			this.chkPrintSummary.TabIndex = 15;
			this.chkPrintSummary.Text = "Print Summary";
			this.chkPrintSummary.UseVisualStyleBackColor = false;
			this.chkEngineering.AutoSize = true;
			this.chkEngineering.BackColor = System.Drawing.SystemColors.Control;
			this.chkEngineering.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkEngineering.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkEngineering.Location = new System.Drawing.Point(84, 26));
			this.chkEngineering.Name = "chkEngineering";
			this.chkEngineering.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkEngineering.Size = new System.Drawing.Size(82, 17));
			this.chkEngineering.TabIndex = 14;
			this.chkEngineering.Text = "Engineering";
			this.chkEngineering.UseVisualStyleBackColor = false;
			this.optSectionsCustomer.AutoSize = true;
			this.optSectionsCustomer.BackColor = System.Drawing.SystemColors.Control;
			this.optSectionsCustomer.Cursor = System.Windows.Forms.Cursors.Default;
			this.optSectionsCustomer.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optSectionsCustomer.Location = new System.Drawing.Point(6, 25));
			this.optSectionsCustomer.Name = "optSectionsCustomer";
			this.optSectionsCustomer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optSectionsCustomer.Size = new System.Drawing.Size(69, 17));
			this.optSectionsCustomer.TabIndex = 10;
			this.optSectionsCustomer.TabStop = true;
			this.optSectionsCustomer.Text = "Customer";
			this.optSectionsCustomer.UseVisualStyleBackColor = false;
			this.chkPrintInternals.AutoSize = true;
			this.chkPrintInternals.BackColor = System.Drawing.SystemColors.Control;
			this.chkPrintInternals.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkPrintInternals.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkPrintInternals.Location = new System.Drawing.Point(84, 7));
			this.chkPrintInternals.Name = "chkPrintInternals";
			this.chkPrintInternals.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkPrintInternals.Size = new System.Drawing.Size(90, 17));
			this.chkPrintInternals.TabIndex = 9;
			this.chkPrintInternals.Text = "Print Internals";
			this.chkPrintInternals.UseVisualStyleBackColor = false;
			this.optSectionsIntern.AutoSize = true;
			this.optSectionsIntern.BackColor = System.Drawing.SystemColors.Control;
			this.optSectionsIntern.Cursor = System.Windows.Forms.Cursors.Default;
			this.optSectionsIntern.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optSectionsIntern.Location = new System.Drawing.Point(6, 6));
			this.optSectionsIntern.Name = "optSectionsIntern";
			this.optSectionsIntern.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optSectionsIntern.Size = new System.Drawing.Size(66, 17));
			this.optSectionsIntern.TabIndex = 7;
			this.optSectionsIntern.TabStop = true;
			this.optSectionsIntern.Text = "In-house";
			this.optSectionsIntern.UseVisualStyleBackColor = false;
			this.cmdPrintAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmdPrintAll.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPrintAll.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPrintAll.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPrintAll.Location = new System.Drawing.Point(448, 6));
			this.cmdPrintAll.Name = "cmdPrintAll";
			this.cmdPrintAll.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPrintAll.Size = new System.Drawing.Size(91, 25));
			this.cmdPrintAll.TabIndex = 4;
			this.cmdPrintAll.Text = "Print All";
			this.cmdPrintAll.UseVisualStyleBackColor = false;
			this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(642, 6));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(91, 25));
			this.cmdCancel.TabIndex = 3;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdPrint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmdPrint.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPrint.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPrint.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPrint.Location = new System.Drawing.Point(545, 6));
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPrint.Size = new System.Drawing.Size(91, 25));
			this.cmdPrint.TabIndex = 2;
			this.cmdPrint.Text = "Print Selected";
			this.cmdPrint.UseVisualStyleBackColor = false;
			this.cboCollection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.cboCollection.BackColor = System.Drawing.SystemColors.Window;
			this.cboCollection.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboCollection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCollection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboCollection.Location = new System.Drawing.Point(15, 28));
			this.cboCollection.Name = "cboCollection";
			this.cboCollection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboCollection.Size = new System.Drawing.Size(302, 21));
			this.cboCollection.TabIndex = 1;
			this.rtbExport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.rtbExport.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.rtbExport.Location = new System.Drawing.Point(0, 76));
			this.rtbExport.Name = "rtbExport";
			this.rtbExport.ReadOnly = true;
			size2 = (this.rtbExport.Size = new System.Drawing.Size(745, 444));
			this.rtbExport.TabIndex = 0;
			this.rtbExport.TabStop = false;
			this.rtbExport.Text = "";
			this.rtbExport.WordWrap = false;
			this.imgLogo.Cursor = System.Windows.Forms.Cursors.Default;
			this.imgLogo.Image = (System.Drawing.Image)resources.GetObject("imgLogo.Image");
			point2 = (this.imgLogo.Location = new System.Drawing.Point(3, 2));
			this.imgLogo.Name = "imgLogo";
			size2 = (this.imgLogo.Size = new System.Drawing.Size(150, 26));
			this.imgLogo.TabIndex = 16;
			this.imgLogo.TabStop = false;
			this.imgLogo.Visible = false;
			this.lblDescription.BackColor = System.Drawing.SystemColors.Control;
			this.lblDescription.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDescription.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDescription.Location = new System.Drawing.Point(12, 9));
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDescription.Size = new System.Drawing.Size(33, 17));
			this.lblDescription.TabIndex = 5;
			this.lblDescription.Text = "Page: ";
			this.pnlTop.Controls.Add(this.pnlPageselection);
			this.pnlTop.Controls.Add(this.fraPrintProperties);
			this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
			point2 = (this.pnlTop.Location = new System.Drawing.Point(0, 0));
			this.pnlTop.Name = "pnlTop";
			size2 = (this.pnlTop.Size = new System.Drawing.Size(745, 76));
			this.pnlTop.TabIndex = 17;
			this.pnlPageselection.Controls.Add(this.lblDescription);
			this.pnlPageselection.Controls.Add(this.cboCollection);
			this.pnlPageselection.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.pnlPageselection.Location = new System.Drawing.Point(416, 0));
			this.pnlPageselection.Name = "pnlPageselection";
			size2 = (this.pnlPageselection.Size = new System.Drawing.Size(329, 76));
			this.pnlPageselection.TabIndex = 7;
			this.pnlBottom.Controls.Add(this.cmdPrintAll);
			this.pnlBottom.Controls.Add(this.cmdPrint);
			this.pnlBottom.Controls.Add(this.cmdCancel);
			this.pnlBottom.Controls.Add(this.imgLogo);
			this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			point2 = (this.pnlBottom.Location = new System.Drawing.Point(0, 520));
			this.pnlBottom.Name = "pnlBottom";
			size2 = (this.pnlBottom.Size = new System.Drawing.Size(745, 38));
			this.pnlBottom.TabIndex = 18;
			this.AcceptButton = this.cmdPrint;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(745, 558));
			this.Controls.Add(this.rtbExport);
			this.Controls.Add(this.pnlBottom);
			this.Controls.Add(this.pnlTop);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(4, 23));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmExportRTF";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Print Preview";
			this.fraPrintProperties.ResumeLayout(false);
			this.pnlPackingGrouping.ResumeLayout(false);
			this.pnlPackingGrouping.PerformLayout();
			this.pnlTypeSelect.ResumeLayout(false);
			this.pnlTypeSelect.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.imgLogo).EndInit();
			this.pnlTop.ResumeLayout(false);
			this.pnlPageselection.ResumeLayout(false);
			this.pnlBottom.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		[DllImport("gdi32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int GetDeviceCaps(int hdc, int nIndex);

		[DllImport("gdi32", CharSet = CharSet.Ansi, EntryPoint = "CreateDCA", ExactSpelling = true, SetLastError = true)]
		private static extern int CreateDC([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDriverName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDeviceName, int lpOutput, int lpInitData);

		public frmExportRTF()
		{
			base.FormClosing += frmExportRTF_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			CreateTempFilename();
			Button button = cmdPrint;
			button.Visible = true;
			button.Enabled = true;
			button.Text = "Print Selected";
			button.BackColor = SystemColors.Control;
			button = null;
			Button button2 = cmdPrintAll;
			button2.Visible = true;
			button2.Enabled = true;
			button2.Text = "Print All";
			button2.BackColor = SystemColors.Control;
			button2 = null;
			Button button3 = cmdCancel;
			button3.Visible = true;
			button3.Enabled = true;
			button3.Text = "Close";
			button3.BackColor = SystemColors.Control;
			button3 = null;
			rtbExport.SelectionFont = new Font("Arial", 10f);
			mLineWidth = GetLineWidthInTwips(1152, 720);
			checked
			{
				mLineWidth = (int)Math.Round((double)mLineWidth / 67.5);
				mDontDraw = true;
				mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithInternals").ConnectControl(chkPrintInternals);
				mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithEngineering").ConnectControl(chkEngineering);
				mdlSulcolGlobals.Properties.get_Prop("PrintSummary").ConnectControl(chkPrintSummary);
				mdlSulcolGlobals.Properties.get_Prop("PrintPackingsGroupedInThrees").ConnectControl(optPackingsGroupedInThrees);
				if (mdlSulcolGlobals.Properties.get_Prop("PrintPackingsGroupedInThrees").IsChecked())
				{
					optPackingsGroupedInThrees.Checked = true;
				}
				else
				{
					optOnePackingMinMax.Checked = true;
				}
				fraPrintProperties.Width = pnlPackingGrouping.Width + fraPrintProperties.Margin.Left + fraPrintProperties.Margin.Right + fraPrintProperties.Padding.Left + fraPrintProperties.Padding.Right;
				pnlTypeSelect.Visible = false;
				pnlPackingGrouping.Left = pnlTypeSelect.Left;
				Icon = Icon.FromHandle(((Bitmap)FormAccess.FormMain().imgListToolbar.Images["Sulcol.bmp"]).GetHicon());
				mDontDraw = false;
				mInitializing = false;
				HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			}
		}

		private void CreateTempFilename()
		{
			string text = ReduceStringToSaveChars(mdlSulcolGlobals.gProject.Info.Reference);
			if (string.IsNullOrEmpty(text))
			{
				mTempFileName = Path.GetTempPath() + "SulcolProject.rtf";
			}
			else
			{
				mTempFileName = Path.GetTempPath() + text + ".rtf";
			}
			string aPath = Path.GetTempPath() + Path.GetFileNameWithoutExtension(mTempFileName) + "*" + Path.GetExtension(mTempFileName);
			try
			{
				DoWildcardDelete(aPath);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				string path = mTempFileName;
				bool flag = false;
				int num = 0;
				while (!flag)
				{
					flag = !File.Exists(mTempFileName);
					if (!flag)
					{
						num = checked(num + 1);
						mTempFileName = Path.GetTempPath() + Path.GetFileNameWithoutExtension(path) + num + Path.GetExtension(path);
					}
				}
				ProjectData.ClearProjectError();
			}
		}

		private void DoWildcardDelete(string aPath)
		{
			bool flag = true;
			string[] files = Directory.GetFiles(Path.GetDirectoryName(aPath), Path.GetFileName(aPath));
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					File.Delete(path);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					flag = false;
					ProjectData.ClearProjectError();
				}
			}
			if (!flag)
			{
				throw new ApplicationException("Not all Files based on «" + aPath + "could be deleted.");
			}
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		private void cboCollection_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mDontDraw)
			{
				SheetBase sheetBase = (SheetBase)mCollection[checked(cboCollection.SelectedIndex + 1)];
				sheetBase.Clear(rtbExport);
				sheetBase.DoRender(rtbExport, imgLogo, mLineWidth, 1, 1);
				rtbExport.SelectionStart = 0;
			}
		}

		private void chkEngineering_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithEngineering").SetChecked(chkEngineering.Checked);
				RefreshSheetCollection();
			}
		}

		private void chkPrintSummary_CheckedChanged(object sender, EventArgs e)
		{
			if (!mInitializing)
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintSummary").SetChecked(chkPrintSummary.Checked);
				RefreshSheetCollection();
			}
		}

		private void RefreshSheetCollection()
		{
			switch (Conversions.ToShort(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value))
			{
			case 0:
				ShowSections(aIntern: false, aEngineering: false, chkPrintSummary.CheckState == CheckState.Checked);
				break;
			case 3:
				ShowSections(aIntern: true, chkEngineering.CheckState == CheckState.Checked, chkPrintSummary.CheckState == CheckState.Checked);
				break;
			case 1:
			case 2:
				break;
			}
		}

		private void chkPrintInternals_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintSectionsWithInternals").SetChecked(chkPrintInternals.Checked);
				RefreshSheetCollection();
			}
		}

		private void cmdPrintAll_Click(object eventSender, EventArgs eventArgs)
		{
			if (mdlSupport.IsComponentInstalled("Word.Application"))
			{
				Hide();
				PrintCollection();
				Close();
			}
		}

		public void PrintCollection(Collection aCollection = null, string aPrinterToUse = "")
		{
			if (aCollection != null)
			{
				mCollection = aCollection;
			}
			CreateTempFilename();
			SaveCollection(mCollection, mTempFileName);
			PrintFileOverWord(mTempFileName, aPrinterToUse);
		}

		private string ReduceStringToSaveChars(string aTemplate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string empty = string.Empty;
			while (!string.IsNullOrEmpty(aTemplate))
			{
				string text = aTemplate.Substring(0, 1);
				aTemplate = aTemplate.Substring(1);
				string text2 = text;
				if ((Operators.CompareString(text2, "A", TextCompare: false) < 0 || Operators.CompareString(text2, "Z", TextCompare: false) > 0) && (Operators.CompareString(text2, "a", TextCompare: false) < 0 || Operators.CompareString(text2, "z", TextCompare: false) > 0) && (Operators.CompareString(text2, "1", TextCompare: false) < 0 || Operators.CompareString(text2, "9", TextCompare: false) > 0))
				{
					switch (text2)
					{
					default:
						text = "_";
						break;
					case "_":
					case "(":
					case ")":
					case "[":
					case "]":
					case "{":
					case "}":
					case "-":
					case "+":
					case "~":
						break;
					}
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		public void PrintSheet(SheetBase aSheet)
		{
			aSheet.DoRender(rtbExport, imgLogo, mLineWidth, 1, 1);
			cmdPrint_Click(cmdPrint, new EventArgs());
		}

		public void ShowCollection(Collection aCollection)
		{
			mCollection = aCollection;
			cboCollection.Visible = true;
			cboCollection.Items.Clear();
			checked
			{
				short num = (short)aCollection.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					SheetBase sheetBase = (SheetBase)aCollection[num2];
					cboCollection.Items.Add(sheetBase.Name);
				}
				if (cboCollection.Items.Count > 0)
				{
					cboCollection.SelectedIndex = 0;
				}
				if (!Visible)
				{
					Show();
				}
			}
		}

		private void PrintPreliminaryDesignMessage()
		{
			RichTextBox richTextBox = rtbExport;
			float sizeInPoints = richTextBox.SelectionFont.SizeInPoints;
			richTextBox.SelectionFont = mdlSupport.ChangeFontsize(richTextBox.SelectionFont, 10f);
			richTextBox.SelectionFont = mdlSupport.ChangeFontstyleBold(richTextBox.SelectionFont, aSetBold: true);
			if (mdlSulcolGlobals.gProject.Info.FinalDesign)
			{
				richTextBox.SelectedText = "FINAL DESIGN";
			}
			else
			{
				richTextBox.SelectedText = "PRELIMINARY DESIGN - IT WILL BE OPTIMIZED IN CASE OF ORDER";
			}
			richTextBox.SelectionFont = mdlSupport.ChangeFontstyleBold(richTextBox.SelectionFont, aSetBold: false);
			richTextBox.SelectionFont = mdlSupport.ChangeFontsize(richTextBox.SelectionFont, sizeInPoints);
			richTextBox.SelectedText = "\r\n";
			richTextBox = null;
		}

		public void SaveCollection(Collection aCollection, string aFileName = "")
		{
			rtbExport.SelectionStart = 0;
			rtbExport.Clear();
			PrintPreliminaryDesignMessage();
			checked
			{
				short num = (short)aCollection.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					SheetBase sheetBase = (SheetBase)aCollection[num2];
					if ((num2 > 1) & (num2 <= aCollection.Count))
					{
						rtbExport.SelectedText = "\\_PAGE_BREAK_\\";
						PrintPreliminaryDesignMessage();
					}
					sheetBase.DoRender(rtbExport, imgLogo, mLineWidth, num2, (short)aCollection.Count);
				}
				if (!string.IsNullOrEmpty(aFileName))
				{
					SaveDataToFile(aFileName, Overwrite: true);
				}
				else
				{
					SaveData();
				}
			}
		}

		private void cmdPrint_Click(object eventSender, EventArgs eventArgs)
		{
			if (mdlSupport.IsComponentInstalled("Word.Application"))
			{
				CreateTempFilename();
				SaveDataToFile(mTempFileName, Overwrite: true);
				PrintFileOverWord(mTempFileName);
			}
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		public bool SaveData()
		{
			bool result = false;
			SaveFileDialog commonDialog1Save = CommonDialog1Save;
			commonDialog1Save.FileName = string.Empty;
			commonDialog1Save.Title = "Save as RTF-file";
			commonDialog1Save.Filter = "RTF Files (*.rtf)|*.rtf|All Files (*.*)|*.*";
			commonDialog1Save.FilterIndex = 1;
			commonDialog1Save.DefaultExt = "rtf";
			commonDialog1Save.AddExtension = true;
			commonDialog1Save.CheckPathExists = true;
			if (commonDialog1Save.ShowDialog() == DialogResult.OK)
			{
				string fileName = commonDialog1Save.FileName;
				commonDialog1Save = null;
				result = SaveDataToFile(fileName, Overwrite: true);
			}
			return result;
		}

		private bool SaveDataToFile(string aFileName, bool Overwrite = false)
		{
			Printer printer = new Printer();
			string text = ((1 != printer.PaperSize) ? ("\\paperw" + Conversions.ToString(11907) + "\\paperh" + Conversions.ToString(16840)) : ("\\paperw" + Conversions.ToString(12242) + "\\paperh" + Conversions.ToString(15842)));
			text = text + "\\margl" + Conversions.ToString(1152) + "\\margr" + Conversions.ToString(720);
			text = text + "\\margt" + Conversions.ToString(432) + "\\margb" + Conversions.ToString(288);
			if (Strings.Len(Strings.Trim(aFileName)) > 0)
			{
				if (!Overwrite & File.Exists(aFileName))
				{
					switch (Interaction.MsgBox("The File " + aFileName + " allready exists. \r\nDo you want to overwrite it?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Question | MsgBoxStyle.SystemModal, MyProject.Application.Info.Title))
					{
					case MsgBoxResult.Yes:
					{
						FileSystem.FileOpen(1, aFileName, OpenMode.Output);
						string expression = Strings.Replace(rtbExport.Rtf, "\\viewkind", text + " \\viewkind");
						expression = Strings.Replace(expression, "\\\\_PAGE_BREAK_\\\\", "\\page ");
						FileSystem.PrintLine(1, expression);
						FileSystem.FileClose(1);
						break;
					}
					case MsgBoxResult.No:
						SaveData();
						break;
					case MsgBoxResult.Cancel:
					{
						bool result = default(bool);
						return result;
					}
					}
				}
				else
				{
					FileSystem.FileOpen(1, aFileName, OpenMode.Output);
					string expression = Strings.Replace(rtbExport.Rtf, "\\viewkind", text + " \\viewkind");
					expression = Strings.Replace(expression, "\\\\_PAGE_BREAK_\\\\", "\\page ");
					FileSystem.PrintLine(1, expression);
					FileSystem.FileClose(1);
				}
			}
			return true;
		}

		private void PrintFileOverWord(string aFileName, string aPrinterToUse = "")
		{
			object obj = null;
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Word.Application"));
				if (obj != null)
				{
					NewLateBinding.LateSet(obj, null, "Visible", new object[1] { false }, null, null);
					if (Operators.CompareString(aPrinterToUse, "", TextCompare: false) != 0)
					{
						NewLateBinding.LateSet(obj, null, "ActivePrinter", new object[1] { aPrinterToUse }, null, null);
					}
					object instance = NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null);
					object[] array = new object[11]
					{
						aFileName,
						false,
						false,
						false,
						string.Empty,
						string.Empty,
						false,
						string.Empty,
						string.Empty,
						(short)3,
						string.Empty
					};
					object[] arguments = array;
					bool[] array2 = new bool[11]
					{
						true, false, false, false, false, false, false, false, false, false,
						false
					};
					object instance2 = NewLateBinding.LateGet(instance, null, "Open", arguments, null, null, array2);
					if (array2[0])
					{
						aFileName = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
					}
					NewLateBinding.LateCall(instance2, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "WholeStory", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Arial" }, null, null, OptimisticSet: false, RValueBase: true);
					object instance3 = obj;
					object[] array3 = new object[2] { false, aFileName };
					object[] arguments2 = array3;
					string[] argumentNames = new string[2] { "Background", "FileName" };
					array2 = new bool[2] { false, true };
					NewLateBinding.LateCall(instance3, null, "PrintOut", arguments2, argumentNames, null, array2, IgnoreReturn: true);
					if (array2[1])
					{
						aFileName = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(string));
					}
				}
				else
				{
					Interaction.MsgBox("Can not print. Is Word installed?");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(string.Format("Error while communicating with Word{0}Errormessage: {1}{0}Inner Exception: {2}", Environment.NewLine, ex2.Message, ex2.InnerException.Message));
				ProjectData.ClearProjectError();
			}
			DateTime t = DateAndTime.Now.AddSeconds(8.0);
			while (DateTime.Compare(DateAndTime.Now, t) < 0)
			{
				Application.DoEvents();
			}
			if (obj != null)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(obj, null, "NormalTemplate", new object[0], null, null, null), null, "Saved", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(obj, null, "Quit", new object[1] { true }, null, null, null, IgnoreReturn: true);
				obj = null;
			}
			t = DateAndTime.Now.AddSeconds(2.0);
			while (DateTime.Compare(DateAndTime.Now, t) < 0)
			{
				Application.DoEvents();
			}
			File.Delete(aFileName);
		}

		public int GetLineWidthInTwips(int LeftMarginWidth, int RightMarginWidth)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			PrintDocument printDocument = default(PrintDocument);
			int num2 = default(int);
			int num3 = default(int);
			int num5 = default(int);
			PaperSize paperSize = default(PaperSize);
			int num6 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						printDocument = new PrintDocument();
						goto IL_0009;
					case 169:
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
									goto IL_0009;
								case 3:
									goto IL_0018;
								case 4:
									goto end_IL_0000_2;
								case 5:
									num = 5;
									Interaction.MsgBox("Printer Error.", MsgBoxStyle.Exclamation, MyProject.Application.Info.Title);
									goto case 6;
								case 6:
									num = 6;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 7:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0018:
						num = 3;
						num5 = checked((int)Math.Round((double)paperSize.Width * 14.4 - (double)LeftMarginWidth - (double)RightMarginWidth));
						break;
						IL_0009:
						num = 2;
						paperSize = printDocument.DefaultPageSettings.PaperSize;
						goto IL_0018;
						end_IL_0000_2:
						break;
					}
					num = 4;
					num6 = num5;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 169;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			int result = num6;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		private void frmExportRTF_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = eventArgs.Cancel;
			CloseReason closeReason = eventArgs.CloseReason;
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			eventArgs.Cancel = cancel;
		}

		private void Form_Dispose()
		{
			mCollection = null;
		}

		private void optPackingsGroupedInThrees_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintPackingsGroupedInThrees").SetChecked(optPackingsGroupedInThrees.Checked);
				RefreshSheetCollection();
			}
		}

		private void optSectionsCustomer_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				ShowSections(aIntern: false, aEngineering: false, chkPrintSummary.CheckState == CheckState.Checked);
				SetPrintInternalsEnabled();
			}
		}

		private void optSectionsIntern_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				ShowSections(aIntern: true, chkEngineering.CheckState != CheckState.Unchecked, chkPrintSummary.CheckState == CheckState.Checked);
				SetPrintInternalsEnabled();
			}
		}

		private void SetPrintInternalsEnabled()
		{
			switch (Conversions.ToShort(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value))
			{
			case 0:
				chkPrintInternals.Enabled = false;
				chkEngineering.Enabled = false;
				break;
			case 3:
				chkPrintInternals.Enabled = true;
				chkEngineering.Enabled = true;
				break;
			case 1:
			case 2:
				break;
			}
		}

		public void ShowSections(bool aIntern = false, bool aEngineering = false, bool aIncludeSummaries = true)
		{
			if (aIntern)
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value = Conversions.ToString(3);
			}
			else
			{
				mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value = Conversions.ToString(0);
			}
			CColDataSheet cColDataSheet = new CColDataSheet();
			cColDataSheet.load(mdlSulcolGlobals.gProject.SectionController.sections, aIntern, aEngineering, aIncludeSummaries);
			lblDescription.Text = "Page:";
			ShowCollection(cColDataSheet.GetCollection());
			cColDataSheet = null;
		}

		public void ShowLast()
		{
			switch (Conversions.ToShort(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value))
			{
			case 0:
				optSectionsCustomer.Checked = true;
				break;
			case 3:
				optSectionsIntern.Checked = true;
				break;
			default:
				optSectionsCustomer.Checked = true;
				break;
			}
			Visible = true;
			Show();
			BringToFront();
		}
	}
}
