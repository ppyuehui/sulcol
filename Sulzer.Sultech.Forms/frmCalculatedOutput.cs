using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class frmCalculatedOutput : Form
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtConstrictionFactorBottom")]
		private Label _txtConstrictionFactorBottom;

		[AccessedThroughProperty("txtConstrictionFactorTop")]
		private Label _txtConstrictionFactorTop;

		[AccessedThroughProperty("txtOCVTFlow")]
		private Label _txtOCVTFlow;

		[AccessedThroughProperty("txtOpenValves")]
		private Label _txtOpenValves;

		[AccessedThroughProperty("lblOpenValves")]
		private Label _lblOpenValves;

		[AccessedThroughProperty("lblOCVTFlow")]
		private Label _lblOCVTFlow;

		[AccessedThroughProperty("lblConstrictionFactorBottom")]
		private Label _lblConstrictionFactorBottom;

		[AccessedThroughProperty("lblConstrictionFactorTop")]
		private Label _lblConstrictionFactorTop;

		[AccessedThroughProperty("FrameOtherData")]
		private GroupBox _FrameOtherData;

		[AccessedThroughProperty("txtCase")]
		private TextBox _txtCase;

		[AccessedThroughProperty("txtSection")]
		private TextBox _txtSection;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("FrameSectionInfo")]
		private GroupBox _FrameSectionInfo;

		[AccessedThroughProperty("FrameDowncomers")]
		private GroupBox _FrameDowncomers;

		[AccessedThroughProperty("FrameTrayPanels")]
		private GroupBox _FrameTrayPanels;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("ctlCalcResDc")]
		private GridViewAsFPSpread _ctlCalcResDc;

		[AccessedThroughProperty("ctlCalcResPanels")]
		private GridViewAsFPSpread _ctlCalcResPanels;

		[AccessedThroughProperty("colSideDC")]
		private DataGridViewTextBoxColumn _colSideDC;

		[AccessedThroughProperty("colCenterDC")]
		private DataGridViewTextBoxColumn _colCenterDC;

		[AccessedThroughProperty("colOffCenterDC")]
		private DataGridViewTextBoxColumn _colOffCenterDC;

		[AccessedThroughProperty("colPaneA")]
		private DataGridViewTextBoxColumn _colPaneA;

		[AccessedThroughProperty("colPaneB")]
		private DataGridViewTextBoxColumn _colPaneB;

		[AccessedThroughProperty("colPaneC")]
		private DataGridViewTextBoxColumn _colPaneC;

		[AccessedThroughProperty("colPaneD")]
		private DataGridViewTextBoxColumn _colPaneD;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CUnitTypeModel mUnitTypeModel;

		private CSection mSection;

		private CTrayResultElement mTrayResult;

		private CTrayDetailedResult mDetailedResult;

		private CGUIValue mOCVTFlowGui;

		private CGUIValue mOpenValvesGui;

		private CGUIValue mConstrictionFactorTopGui;

		private CGUIValue mConstrictionFactorBottomGui;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mHasVaporTunnel")]
		private CBoolValue _mHasVaporTunnel;

		[AccessedThroughProperty("mTrayType")]
		private CStringValue _mTrayType;

		private bool mShellType;

		private bool mIgnoreEvents;

		public virtual Label txtConstrictionFactorBottom
		{
			get
			{
				return _txtConstrictionFactorBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtConstrictionFactorBottom = value;
			}
		}

		public virtual Label txtConstrictionFactorTop
		{
			get
			{
				return _txtConstrictionFactorTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtConstrictionFactorTop = value;
			}
		}

		public virtual Label txtOCVTFlow
		{
			get
			{
				return _txtOCVTFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOCVTFlow = value;
			}
		}

		public virtual Label txtOpenValves
		{
			get
			{
				return _txtOpenValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOpenValves = value;
			}
		}

		public virtual Label lblOpenValves
		{
			get
			{
				return _lblOpenValves;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOpenValves = value;
			}
		}

		public virtual Label lblOCVTFlow
		{
			get
			{
				return _lblOCVTFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOCVTFlow = value;
			}
		}

		public virtual Label lblConstrictionFactorBottom
		{
			get
			{
				return _lblConstrictionFactorBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblConstrictionFactorBottom = value;
			}
		}

		public virtual Label lblConstrictionFactorTop
		{
			get
			{
				return _lblConstrictionFactorTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblConstrictionFactorTop = value;
			}
		}

		public virtual GroupBox FrameOtherData
		{
			get
			{
				return _FrameOtherData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_FrameOtherData = value;
			}
		}

		public virtual TextBox txtCase
		{
			get
			{
				return _txtCase;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCase = value;
			}
		}

		public virtual TextBox txtSection
		{
			get
			{
				return _txtSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSection = value;
			}
		}

		public virtual Label Label1
		{
			get
			{
				return _Label1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label1 = value;
			}
		}

		public virtual Label Label2
		{
			get
			{
				return _Label2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label2 = value;
			}
		}

		public virtual GroupBox FrameSectionInfo
		{
			get
			{
				return _FrameSectionInfo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_FrameSectionInfo = value;
			}
		}

		public virtual GroupBox FrameDowncomers
		{
			get
			{
				return _FrameDowncomers;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_FrameDowncomers = value;
			}
		}

		public virtual GroupBox FrameTrayPanels
		{
			get
			{
				return _FrameTrayPanels;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_FrameTrayPanels = value;
			}
		}

		internal virtual ErrorProvider epError
		{
			get
			{
				return _epError;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epError = value;
			}
		}

		internal virtual ErrorProvider epWarning
		{
			get
			{
				return _epWarning;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epWarning = value;
			}
		}

		internal virtual GridViewAsFPSpread ctlCalcResDc
		{
			get
			{
				return _ctlCalcResDc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = ctlCalcResTray_MouseMoveEvent;
				if (_ctlCalcResDc != null)
				{
					_ctlCalcResDc.MouseMove -= value2;
				}
				_ctlCalcResDc = value;
				if (_ctlCalcResDc != null)
				{
					_ctlCalcResDc.MouseMove += value2;
				}
			}
		}

		internal virtual GridViewAsFPSpread ctlCalcResPanels
		{
			get
			{
				return _ctlCalcResPanels;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = ctlCalcResColumn_MouseMoveEvent;
				if (_ctlCalcResPanels != null)
				{
					_ctlCalcResPanels.MouseMove -= value2;
				}
				_ctlCalcResPanels = value;
				if (_ctlCalcResPanels != null)
				{
					_ctlCalcResPanels.MouseMove += value2;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn colSideDC
		{
			get
			{
				return _colSideDC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colSideDC = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colCenterDC
		{
			get
			{
				return _colCenterDC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colCenterDC = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colOffCenterDC
		{
			get
			{
				return _colOffCenterDC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colOffCenterDC = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colPaneA
		{
			get
			{
				return _colPaneA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colPaneA = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colPaneB
		{
			get
			{
				return _colPaneB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colPaneB = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colPaneC
		{
			get
			{
				return _colPaneC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colPaneC = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn colPaneD
		{
			get
			{
				return _colPaneD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_colPaneD = value;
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

		private virtual CBoolValue mHasVaporTunnel
		{
			get
			{
				return _mHasVaporTunnel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolValue.ChangedEventHandler obj = mHasVaporTunnel_Changed;
				if (_mHasVaporTunnel != null)
				{
					_mHasVaporTunnel.Changed -= obj;
				}
				_mHasVaporTunnel = value;
				if (_mHasVaporTunnel != null)
				{
					_mHasVaporTunnel.Changed += obj;
				}
			}
		}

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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmCalculatedOutput));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.FrameOtherData = new System.Windows.Forms.GroupBox();
			this.txtConstrictionFactorBottom = new System.Windows.Forms.Label();
			this.txtConstrictionFactorTop = new System.Windows.Forms.Label();
			this.txtOCVTFlow = new System.Windows.Forms.Label();
			this.txtOpenValves = new System.Windows.Forms.Label();
			this.lblOpenValves = new System.Windows.Forms.Label();
			this.lblOCVTFlow = new System.Windows.Forms.Label();
			this.lblConstrictionFactorBottom = new System.Windows.Forms.Label();
			this.lblConstrictionFactorTop = new System.Windows.Forms.Label();
			this.FrameSectionInfo = new System.Windows.Forms.GroupBox();
			this.txtCase = new System.Windows.Forms.TextBox();
			this.txtSection = new System.Windows.Forms.TextBox();
			this.Label1 = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.FrameDowncomers = new System.Windows.Forms.GroupBox();
			this.ctlCalcResDc = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colSideDC = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colCenterDC = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colOffCenterDC = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.FrameTrayPanels = new System.Windows.Forms.GroupBox();
			this.ctlCalcResPanels = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.colPaneA = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPaneB = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPaneC = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPaneD = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.FrameOtherData.SuspendLayout();
			this.FrameSectionInfo.SuspendLayout();
			this.FrameDowncomers.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.ctlCalcResDc).BeginInit();
			this.FrameTrayPanels.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.ctlCalcResPanels).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.FrameOtherData.BackColor = System.Drawing.SystemColors.Control;
			this.FrameOtherData.Controls.Add(this.txtConstrictionFactorBottom);
			this.FrameOtherData.Controls.Add(this.txtConstrictionFactorTop);
			this.FrameOtherData.Controls.Add(this.txtOCVTFlow);
			this.FrameOtherData.Controls.Add(this.txtOpenValves);
			this.FrameOtherData.Controls.Add(this.lblOpenValves);
			this.FrameOtherData.Controls.Add(this.lblOCVTFlow);
			this.FrameOtherData.Controls.Add(this.lblConstrictionFactorBottom);
			this.FrameOtherData.Controls.Add(this.lblConstrictionFactorTop);
			this.FrameOtherData.Dock = System.Windows.Forms.DockStyle.Fill;
			this.FrameOtherData.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.FrameOtherData.Location = new System.Drawing.Point(0, 480));
			this.FrameOtherData.Name = "FrameOtherData";
			System.Windows.Forms.Padding padding2 = (this.FrameOtherData.Padding = new System.Windows.Forms.Padding(0));
			this.FrameOtherData.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.FrameOtherData.Size = new System.Drawing.Size(412, 101));
			this.FrameOtherData.TabIndex = 10;
			this.FrameOtherData.TabStop = false;
			this.FrameOtherData.Text = "Other";
			this.txtConstrictionFactorBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtConstrictionFactorBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtConstrictionFactorBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtConstrictionFactorBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtConstrictionFactorBottom.Location = new System.Drawing.Point(264, 24));
			this.txtConstrictionFactorBottom.Name = "txtConstrictionFactorBottom";
			this.txtConstrictionFactorBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtConstrictionFactorBottom.Size = new System.Drawing.Size(54, 20));
			this.txtConstrictionFactorBottom.TabIndex = 19;
			this.txtConstrictionFactorTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtConstrictionFactorTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtConstrictionFactorTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtConstrictionFactorTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtConstrictionFactorTop.Location = new System.Drawing.Point(144, 24));
			this.txtConstrictionFactorTop.Name = "txtConstrictionFactorTop";
			this.txtConstrictionFactorTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtConstrictionFactorTop.Size = new System.Drawing.Size(54, 20));
			this.txtConstrictionFactorTop.TabIndex = 18;
			this.txtOCVTFlow.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtOCVTFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOCVTFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtOCVTFlow.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOCVTFlow.Location = new System.Drawing.Point(144, 72));
			this.txtOCVTFlow.Name = "txtOCVTFlow";
			this.txtOCVTFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOCVTFlow.Size = new System.Drawing.Size(54, 20));
			this.txtOCVTFlow.TabIndex = 17;
			this.txtOCVTFlow.Visible = false;
			this.txtOpenValves.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtOpenValves.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOpenValves.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtOpenValves.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOpenValves.Location = new System.Drawing.Point(144, 48));
			this.txtOpenValves.Name = "txtOpenValves";
			this.txtOpenValves.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOpenValves.Size = new System.Drawing.Size(54, 20));
			this.txtOpenValves.TabIndex = 16;
			this.txtOpenValves.Visible = false;
			this.lblOpenValves.BackColor = System.Drawing.SystemColors.Control;
			this.lblOpenValves.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOpenValves.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOpenValves.Location = new System.Drawing.Point(8, 48));
			this.lblOpenValves.Name = "lblOpenValves";
			this.lblOpenValves.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOpenValves.Size = new System.Drawing.Size(134, 17));
			this.lblOpenValves.TabIndex = 15;
			this.lblOpenValves.Text = "Open Valves [...]:";
			this.lblOpenValves.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblOpenValves.Visible = false;
			this.lblOCVTFlow.BackColor = System.Drawing.SystemColors.Control;
			this.lblOCVTFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOCVTFlow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOCVTFlow.Location = new System.Drawing.Point(8, 72));
			this.lblOCVTFlow.Name = "lblOCVTFlow";
			this.lblOCVTFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOCVTFlow.Size = new System.Drawing.Size(134, 17));
			this.lblOCVTFlow.TabIndex = 13;
			this.lblOCVTFlow.Text = "OC VT Flow [...]:";
			this.lblOCVTFlow.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblOCVTFlow.Visible = false;
			this.lblConstrictionFactorBottom.BackColor = System.Drawing.SystemColors.Control;
			this.lblConstrictionFactorBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblConstrictionFactorBottom.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblConstrictionFactorBottom.Location = new System.Drawing.Point(216, 24));
			this.lblConstrictionFactorBottom.Name = "lblConstrictionFactorBottom";
			this.lblConstrictionFactorBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblConstrictionFactorBottom.Size = new System.Drawing.Size(41, 17));
			this.lblConstrictionFactorBottom.TabIndex = 12;
			this.lblConstrictionFactorBottom.Text = "btm:";
			this.lblConstrictionFactorBottom.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblConstrictionFactorTop.BackColor = System.Drawing.SystemColors.Control;
			this.lblConstrictionFactorTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblConstrictionFactorTop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblConstrictionFactorTop.Location = new System.Drawing.Point(8, 24));
			this.lblConstrictionFactorTop.Name = "lblConstrictionFactorTop";
			this.lblConstrictionFactorTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblConstrictionFactorTop.Size = new System.Drawing.Size(134, 17));
			this.lblConstrictionFactorTop.TabIndex = 11;
			this.lblConstrictionFactorTop.Text = "Constriction factor top:";
			this.lblConstrictionFactorTop.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.FrameSectionInfo.BackColor = System.Drawing.SystemColors.Control;
			this.FrameSectionInfo.Controls.Add(this.txtCase);
			this.FrameSectionInfo.Controls.Add(this.txtSection);
			this.FrameSectionInfo.Controls.Add(this.Label1);
			this.FrameSectionInfo.Controls.Add(this.Label2);
			this.FrameSectionInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this.FrameSectionInfo.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.FrameSectionInfo.Location = new System.Drawing.Point(0, 0));
			this.FrameSectionInfo.Name = "FrameSectionInfo";
			padding2 = (this.FrameSectionInfo.Padding = new System.Windows.Forms.Padding(0));
			this.FrameSectionInfo.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.FrameSectionInfo.Size = new System.Drawing.Size(412, 81));
			this.FrameSectionInfo.TabIndex = 5;
			this.FrameSectionInfo.TabStop = false;
			this.FrameSectionInfo.Text = "Section Information";
			this.txtCase.AcceptsReturn = true;
			this.txtCase.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtCase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCase.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCase.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCase.Location = new System.Drawing.Point(109, 48));
			this.txtCase.MaxLength = 0;
			this.txtCase.Name = "txtCase";
			this.txtCase.ReadOnly = true;
			this.txtCase.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCase.Size = new System.Drawing.Size(126, 20));
			this.txtCase.TabIndex = 9;
			this.txtCase.TabStop = false;
			this.txtCase.Text = "Design top";
			this.txtSection.AcceptsReturn = true;
			this.txtSection.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSection.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSection.Location = new System.Drawing.Point(109, 24));
			this.txtSection.MaxLength = 0;
			this.txtSection.Name = "txtSection";
			this.txtSection.ReadOnly = true;
			this.txtSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSection.Size = new System.Drawing.Size(235, 20));
			this.txtSection.TabIndex = 7;
			this.txtSection.TabStop = false;
			this.txtSection.Text = "TRAY";
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(0, 48));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(108, 20));
			this.Label1.TabIndex = 8;
			this.Label1.Text = "Case:";
			this.Label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label2.Location = new System.Drawing.Point(0, 24));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(108, 20));
			this.Label2.TabIndex = 6;
			this.Label2.Text = "Section Remark:";
			this.Label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.FrameDowncomers.BackColor = System.Drawing.SystemColors.Control;
			this.FrameDowncomers.Controls.Add(this.ctlCalcResDc);
			this.FrameDowncomers.Dock = System.Windows.Forms.DockStyle.Top;
			this.FrameDowncomers.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.FrameDowncomers.Location = new System.Drawing.Point(0, 81));
			this.FrameDowncomers.Name = "FrameDowncomers";
			padding2 = (this.FrameDowncomers.Padding = new System.Windows.Forms.Padding(0));
			this.FrameDowncomers.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.FrameDowncomers.Size = new System.Drawing.Size(412, 190));
			this.FrameDowncomers.TabIndex = 3;
			this.FrameDowncomers.TabStop = false;
			this.FrameDowncomers.Text = "Downcomers";
			this.ctlCalcResDc.AllowUserToAddRows = false;
			this.ctlCalcResDc.AllowUserToDeleteRows = false;
			this.ctlCalcResDc.AllowUserToResizeColumns = false;
			this.ctlCalcResDc.AllowUserToResizeRows = false;
			this.ctlCalcResDc.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.ctlCalcResDc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.ctlCalcResDc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.ctlCalcResDc.Columns.AddRange(this.colSideDC, this.colCenterDC, this.colOffCenterDC);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.ctlCalcResDc.DefaultCellStyle = dataGridViewCellStyle2;
			this.ctlCalcResDc.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.ctlCalcResDc.Location = new System.Drawing.Point(0, 13));
			this.ctlCalcResDc.Name = "ctlCalcResDc";
			this.ctlCalcResDc.ReadOnly = true;
			this.ctlCalcResDc.RowHeadersWidth = 230;
			this.ctlCalcResDc.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.ctlCalcResDc.RowTemplate.Height = 19;
			this.ctlCalcResDc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.ctlCalcResDc.ShowCellToolTips = false;
			size2 = (this.ctlCalcResDc.Size = new System.Drawing.Size(412, 177));
			this.ctlCalcResDc.TabIndex = 5;
			this.ctlCalcResDc.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.ctlCalcResDc.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.ctlCalcResDc.WrapperCol = 1;
			this.ctlCalcResDc.WrapperMaxCols = 3;
			this.ctlCalcResDc.WrapperMaxRows = 8;
			this.ctlCalcResDc.WrapperRow = 1;
			this.ctlCalcResDc.WrapperRowHidden = false;
			this.ctlCalcResDc.WrapperValue = null;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.colSideDC.DefaultCellStyle = dataGridViewCellStyle3;
			this.colSideDC.HeaderText = "A";
			this.colSideDC.Name = "colSideDC";
			this.colSideDC.ReadOnly = true;
			this.colSideDC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colSideDC.Width = 60;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
			this.colCenterDC.DefaultCellStyle = dataGridViewCellStyle4;
			this.colCenterDC.HeaderText = "B";
			this.colCenterDC.Name = "colCenterDC";
			this.colCenterDC.ReadOnly = true;
			this.colCenterDC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colCenterDC.Width = 60;
			dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.colOffCenterDC.DefaultCellStyle = dataGridViewCellStyle5;
			this.colOffCenterDC.HeaderText = "C";
			this.colOffCenterDC.Name = "colOffCenterDC";
			this.colOffCenterDC.ReadOnly = true;
			this.colOffCenterDC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colOffCenterDC.Width = 60;
			this.FrameTrayPanels.BackColor = System.Drawing.SystemColors.Control;
			this.FrameTrayPanels.Controls.Add(this.ctlCalcResPanels);
			this.FrameTrayPanels.Dock = System.Windows.Forms.DockStyle.Top;
			this.FrameTrayPanels.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.FrameTrayPanels.Location = new System.Drawing.Point(0, 271));
			this.FrameTrayPanels.Name = "FrameTrayPanels";
			padding2 = (this.FrameTrayPanels.Padding = new System.Windows.Forms.Padding(0));
			this.FrameTrayPanels.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.FrameTrayPanels.Size = new System.Drawing.Size(412, 209));
			this.FrameTrayPanels.TabIndex = 1;
			this.FrameTrayPanels.TabStop = false;
			this.FrameTrayPanels.Text = "Tray Panels";
			this.ctlCalcResPanels.AllowUserToAddRows = false;
			this.ctlCalcResPanels.AllowUserToDeleteRows = false;
			this.ctlCalcResPanels.AllowUserToResizeColumns = false;
			this.ctlCalcResPanels.AllowUserToResizeRows = false;
			this.ctlCalcResPanels.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
			dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.ctlCalcResPanels.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
			this.ctlCalcResPanels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.ctlCalcResPanels.Columns.AddRange(this.colPaneA, this.colPaneB, this.colPaneC, this.colPaneD);
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.ctlCalcResPanels.DefaultCellStyle = dataGridViewCellStyle7;
			this.ctlCalcResPanels.Dock = System.Windows.Forms.DockStyle.Fill;
			point2 = (this.ctlCalcResPanels.Location = new System.Drawing.Point(0, 13));
			this.ctlCalcResPanels.Name = "ctlCalcResPanels";
			this.ctlCalcResPanels.ReadOnly = true;
			this.ctlCalcResPanels.RowHeadersWidth = 170;
			this.ctlCalcResPanels.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.ctlCalcResPanels.RowTemplate.Height = 19;
			this.ctlCalcResPanels.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.ctlCalcResPanels.ShowCellToolTips = false;
			size2 = (this.ctlCalcResPanels.Size = new System.Drawing.Size(412, 196));
			this.ctlCalcResPanels.TabIndex = 3;
			this.ctlCalcResPanels.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.ctlCalcResPanels.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.ctlCalcResPanels.WrapperCol = 1;
			this.ctlCalcResPanels.WrapperMaxCols = 4;
			this.ctlCalcResPanels.WrapperMaxRows = 9;
			this.ctlCalcResPanels.WrapperRow = 1;
			this.ctlCalcResPanels.WrapperRowHidden = false;
			this.ctlCalcResPanels.WrapperValue = null;
			this.colPaneA.HeaderText = "A";
			this.colPaneA.Name = "colPaneA";
			this.colPaneA.ReadOnly = true;
			this.colPaneA.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colPaneA.Width = 60;
			this.colPaneB.HeaderText = "B";
			this.colPaneB.Name = "colPaneB";
			this.colPaneB.ReadOnly = true;
			this.colPaneB.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colPaneB.Width = 60;
			this.colPaneC.HeaderText = "C";
			this.colPaneC.Name = "colPaneC";
			this.colPaneC.ReadOnly = true;
			this.colPaneC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colPaneC.Width = 60;
			this.colPaneD.HeaderText = "D";
			this.colPaneD.Name = "colPaneD";
			this.colPaneD.ReadOnly = true;
			this.colPaneD.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.colPaneD.Width = 60;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(412, 581));
			this.Controls.Add(this.FrameOtherData);
			this.Controls.Add(this.FrameTrayPanels);
			this.Controls.Add(this.FrameDowncomers);
			this.Controls.Add(this.FrameSectionInfo);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Tray Geometry Details");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(831, 22));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmCalculatedOutput";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Detailed Calculated Output";
			this.FrameOtherData.ResumeLayout(false);
			this.FrameSectionInfo.ResumeLayout(false);
			this.FrameSectionInfo.PerformLayout();
			this.FrameDowncomers.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.ctlCalcResDc).EndInit();
			this.FrameTrayPanels.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.ctlCalcResPanels).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public frmCalculatedOutput()
		{
			base.Disposed += frmCalculatedOutput_Disposed;
			base.FormClosing += frmCalculatedOutput_FormClosing;
			mShellType = false;
			mIgnoreEvents = false;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			ctlCalcResDc.WrapperMaxRows = 8;
			ctlCalcResPanels.WrapperMaxRows = 9;
			ctlCalcResDc.WrapperRow = 8;
			ctlCalcResDc.WrapperRowHidden = true;
			ctlCalcResPanels.WrapperRow = 8;
			ctlCalcResPanels.WrapperRowHidden = true;
			ctlCalcResPanels.WrapperRow = 9;
			ctlCalcResPanels.WrapperRowHidden = true;
		}

		public void ReInitComponent()
		{
			DisposeGuiValues();
			InitGuiValues();
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mConstrictionFactorTopGui);
			mConstrictionFactorTopGui = null;
			ClassExtensions.DisposeIfNotNothing(mConstrictionFactorBottomGui);
			mConstrictionFactorBottomGui = null;
			ClassExtensions.DisposeIfNotNothing(mOCVTFlowGui);
			mOCVTFlowGui = null;
			ClassExtensions.DisposeIfNotNothing(mOpenValvesGui);
			mOpenValvesGui = null;
		}

		private void InitGuiValues()
		{
			mConstrictionFactorTopGui = new CGUIValue();
			mConstrictionFactorTopGui.Init(mSection.TrayGeometryData.ConstrictionFactorTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtConstrictionFactorTop);
			mConstrictionFactorBottomGui = new CGUIValue();
			mConstrictionFactorBottomGui.Init(mSection.TrayGeometryData.ConstrictionFactorBottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtConstrictionFactorBottom);
			mOCVTFlowGui = new CGUIValue();
			mOCVTFlowGui.Init(mDetailedResult.OCVTFlow, mErrorHandler).ConnectLabel(txtOCVTFlow).ConnectUnitTypeLabel(lblOCVTFlow);
			mOpenValvesGui = new CGUIValue();
			mOpenValvesGui.Init(mDetailedResult.OpenValves, mErrorHandler).ConnectLabel(txtOpenValves).ConnectUnitTypeLabel(lblOpenValves);
		}

		public void SetData(CSection aSection, CTrayResultElement aTrayResult, string aInfoString)
		{
			mSection = aSection;
			mTrayResult = aTrayResult;
			mDetailedResult = aTrayResult.DetailedResult;
			mHasVaporTunnel = mSection.TrayGeometryData.HasVaporTunnel;
			mTrayType = mSection.TrayGeometryData.TrayType;
			mShellType = mSection.TrayGeometryData.IsShellCsDesign;
			ReInitComponent();
			ShowVaporTunnelData();
			txtSection.Text = mSection.sectionRemark.ValueAsString;
			txtCase.Text = aInfoString;
			ShowData();
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
			base.Show();
		}

		private void ShowData()
		{
			if (!mIgnoreEvents && ctlCalcResDc.Columns.Count >= 3)
			{
				ctlCalcResPanels.SuspendLayout();
				ctlCalcResDc.SuspendLayout();
				if (mShellType)
				{
					ctlCalcResDc.Columns[0].HeaderText = "CS";
					ctlCalcResDc.Columns[1].HeaderText = "";
					ctlCalcResDc.Columns[2].HeaderText = "";
					ctlCalcResPanels.Columns[0].HeaderText = "CS";
					ctlCalcResPanels.Columns[1].HeaderText = "";
					ctlCalcResPanels.Columns[2].HeaderText = "";
					ctlCalcResPanels.Columns[3].HeaderText = "";
				}
				else
				{
					ctlCalcResDc.Columns[0].HeaderText = "Side";
					ctlCalcResDc.Columns[1].HeaderText = "Center";
					ctlCalcResDc.Columns[2].HeaderText = "Off-Cntr";
					ctlCalcResPanels.Columns[0].HeaderText = "A";
					ctlCalcResPanels.Columns[1].HeaderText = "B";
					ctlCalcResPanels.Columns[2].HeaderText = "C";
					ctlCalcResPanels.Columns[3].HeaderText = "D";
				}
				FillRowHeader();
				ctlCalcResDc.BackColor = Color.FromArgb(255, 255, 192);
				ShowDCDetailedResult(1, mDetailedResult.get_trayDetailedResultElement("Side"));
				ShowDCDetailedResult(2, mDetailedResult.get_trayDetailedResultElement("Center"));
				ShowDCDetailedResult(3, mDetailedResult.get_trayDetailedResultElement("OffCenter"));
				SetDcResultTooltipInformation(1);
				ctlCalcResPanels.BackColor = Color.FromArgb(255, 255, 192);
				ShowTrayPanelResult(1, mDetailedResult.get_trayPanelResultElement("A"));
				ShowTrayPanelResult(2, mDetailedResult.get_trayPanelResultElement("B"));
				ShowTrayPanelResult(3, mDetailedResult.get_trayPanelResultElement("C"));
				ShowTrayPanelResult(4, mDetailedResult.get_trayPanelResultElement("D"));
				SetPanelResultToolTipInformation(1);
				HandleNumberOfPasses();
				ctlCalcResPanels.ResumeLayout();
				ctlCalcResDc.ResumeLayout();
			}
		}

		private void HandleNumberOfPasses()
		{
			int num = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
			if (mShellType)
			{
				num = 1;
			}
			switch (num)
			{
			case 1:
				HandleNotApplicableColumn(ctlCalcResDc, 2, 8);
				HandleNotApplicableColumn(ctlCalcResDc, 3, 8);
				HandleNotApplicableColumn(ctlCalcResPanels, 2, 9);
				HandleNotApplicableColumn(ctlCalcResPanels, 3, 9);
				HandleNotApplicableColumn(ctlCalcResPanels, 4, 9);
				break;
			case 2:
				HandleNotApplicableColumn(ctlCalcResDc, 3, 7);
				HandleNotApplicableColumn(ctlCalcResPanels, 3, 9);
				HandleNotApplicableColumn(ctlCalcResPanels, 4, 9);
				break;
			case 3:
				HandleNotApplicableColumn(ctlCalcResDc, 2, 7);
				HandleNotApplicableColumn(ctlCalcResPanels, 4, 9);
				break;
			}
			ctlCalcResPanels.WrapperRow = 7;
			ctlCalcResPanels.WrapperRowHidden = true;
		}

		private void HandleNotApplicableColumn(GridViewAsFPSpread aGridCtl, int aColumn, int aMaxRow)
		{
			GridViewAsFPSpread gridViewAsFPSpread = aGridCtl;
			gridViewAsFPSpread.PushCurrentCell();
			gridViewAsFPSpread.WrapperCol = aColumn;
			for (int i = 1; i <= aMaxRow; i = checked(i + 1))
			{
				gridViewAsFPSpread.WrapperRow = i;
				gridViewAsFPSpread.WrapperCellForeColor = SystemColors.WindowText;
				gridViewAsFPSpread.WrapperFontBold(bold: false);
				gridViewAsFPSpread.Text = "N/A";
			}
			gridViewAsFPSpread.PopCurrentCell();
			gridViewAsFPSpread = null;
		}

		private void FillRowHeader()
		{
			CTrayDetailedResultElement cTrayDetailedResultElement = mDetailedResult.get_trayDetailedResultElement("Side");
			CTrayPanelResultElement cTrayPanelResultElement = mDetailedResult.get_trayPanelResultElement("A");
			GridViewAsFPSpread gridViewAsFPSpread = ctlCalcResDc;
			gridViewAsFPSpread.WrapperCol = 0;
			gridViewAsFPSpread.WrapperRow = 1;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCTopVelocity.ToolTipInformation} {cTrayDetailedResultElement.DCTopVelocity.Label}";
			gridViewAsFPSpread.WrapperRow = 2;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCBottomVelocity.ToolTipInformation} {cTrayDetailedResultElement.DCBottomVelocity.Label}";
			gridViewAsFPSpread.WrapperRow = 3;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCHeadLoss.ToolTipInformation} {cTrayDetailedResultElement.DCHeadLoss.Label}";
			gridViewAsFPSpread.WrapperRow = 4;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCClearLiquid.ToolTipInformation} {cTrayDetailedResultElement.DCClearLiquid.Label}";
			gridViewAsFPSpread.WrapperRow = 5;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCFrothBackupInPercent.ToolTipInformation} {cTrayDetailedResultElement.DCFrothBackupInPercent.Label}";
			gridViewAsFPSpread.WrapperRow = 6;
			if (mShellType)
			{
				gridViewAsFPSpread.Text = mSection.TrayGeometryData.CalmingSection.ActualCsaPercent.ToolTipInformation + " " + mSection.TrayGeometryData.CalmingSection.ActualCsaPercent.Label;
			}
			else
			{
				gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCTopAreaInPercent.ToolTipInformation} {cTrayDetailedResultElement.DCTopAreaInPercent.Label}";
			}
			gridViewAsFPSpread.WrapperRow = 7;
			gridViewAsFPSpread.Text = $"{cTrayDetailedResultElement.DCBottomTopAreaRatio.ToolTipInformation} {cTrayDetailedResultElement.DCBottomTopAreaRatio.Label}";
			if (mShellType)
			{
				gridViewAsFPSpread.WrapperRow = 8;
				gridViewAsFPSpread.Text = $"{mTrayResult.PercentChokingFlood.ToolTipInformation} {mTrayResult.PercentChokingFlood.Label}";
			}
			gridViewAsFPSpread = null;
			GridViewAsFPSpread gridViewAsFPSpread2 = ctlCalcResPanels;
			gridViewAsFPSpread2.WrapperCol = 0;
			gridViewAsFPSpread2.WrapperRow = 1;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.Weirloading.ToolTipInformation + " " + cTrayPanelResultElement.Weirloading.Label;
			gridViewAsFPSpread2.WrapperRow = 2;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.FlowPathLength.ToolTipInformation + " " + cTrayPanelResultElement.FlowPathLength.Label;
			gridViewAsFPSpread2.WrapperRow = 3;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.DeckArea.ToolTipInformation + " " + cTrayPanelResultElement.DeckArea.Label;
			gridViewAsFPSpread2.WrapperRow = 4;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.FrothHeight.ToolTipInformation + " " + cTrayPanelResultElement.FrothHeight.Label;
			gridViewAsFPSpread2.WrapperRow = 5;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.PressureDrop.ToolTipInformation + " " + cTrayPanelResultElement.PressureDrop.Label;
			gridViewAsFPSpread2.WrapperRow = 6;
			gridViewAsFPSpread2.Text = cTrayPanelResultElement.ClearLiquidHeight.ToolTipInformation + " " + cTrayPanelResultElement.ClearLiquidHeight.Label;
			gridViewAsFPSpread2 = null;
		}

		private void ShowDCDetailedResult(int outputCol, CTrayDetailedResultElement elem)
		{
			checked
			{
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 1, elem.DCTopVelocity, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 2, elem.DCBottomVelocity, isCalculated: true);
				if (mShellType)
				{
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 3, mTrayResult.DCHeadLoss, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 4, mTrayResult.DCClearLiquid, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 5, mTrayResult.DCFrothBackupInPercent, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 6, mSection.TrayGeometryData.CalmingSection.ActualCsaPercent, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 7, mSection.TrayGeometryData.CalmingSection.BottomToTopAreaRatio, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 8, mTrayResult.PercentChokingFlood, isCalculated: true);
				}
				else
				{
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 3, elem.DCHeadLoss, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 4, elem.DCClearLiquid, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 5, elem.DCFrothBackupInPercent, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 6, elem.DCTopAreaInPercent, isCalculated: true);
					mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResDc, (short)outputCol, 7, elem.DCBottomTopAreaRatio, isCalculated: true);
				}
			}
		}

		private void ShowTrayPanelResult(int aColumn, CTrayPanelResultElement aElement)
		{
			ctlCalcResPanels.PushCurrentCell();
			checked
			{
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 1, aElement.Weirloading, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 2, aElement.FlowPathLength, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 3, aElement.DeckArea, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 4, aElement.FrothHeight, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 5, aElement.PressureDrop, isCalculated: true);
				mdlSulcolGlobals.ValueHandler.SetCellValue(ctlCalcResPanels, (short)aColumn, 6, aElement.ClearLiquidHeight, isCalculated: true);
				ctlCalcResPanels.PopCurrentCell();
			}
		}

		private void SetPanelResultToolTipInformation(int aCurrentRow)
		{
			if (!mIgnoreEvents)
			{
				CTrayPanelResultElement cTrayPanelResultElement = mDetailedResult.get_trayPanelResultElement("A");
				CValue cValue = null;
				switch (aCurrentRow)
				{
				case 0:
					cValue = cTrayPanelResultElement.Weirloading;
					break;
				case 1:
					cValue = cTrayPanelResultElement.FlowPathLength;
					break;
				case 2:
					cValue = cTrayPanelResultElement.DeckArea;
					break;
				case 3:
					cValue = cTrayPanelResultElement.FrothHeight;
					break;
				case 4:
					cValue = cTrayPanelResultElement.PressureDrop;
					break;
				case 5:
					cValue = cTrayPanelResultElement.ClearLiquidHeight;
					break;
				}
				if (ToolTip1 != null && cValue != null)
				{
					ToolTip1.SetToolTip(ctlCalcResPanels, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
				}
			}
		}

		private void SetDcResultTooltipInformation(int aCurrentRow)
		{
			if (mIgnoreEvents)
			{
				return;
			}
			CTrayDetailedResultElement cTrayDetailedResultElement = mDetailedResult.get_trayDetailedResultElement("Side");
			CValue cValue = null;
			switch (aCurrentRow)
			{
			case 0:
				cValue = cTrayDetailedResultElement.DCTopVelocity;
				break;
			case 1:
				cValue = cTrayDetailedResultElement.DCBottomVelocity;
				break;
			case 2:
				cValue = ((!mShellType) ? cTrayDetailedResultElement.DCHeadLoss : mTrayResult.DCHeadLoss);
				break;
			case 3:
				cValue = ((!mShellType) ? cTrayDetailedResultElement.DCClearLiquid : mTrayResult.DCClearLiquid);
				break;
			case 4:
				cValue = ((!mShellType) ? cTrayDetailedResultElement.DCFrothBackupInPercent : mTrayResult.DCFrothBackupInPercent);
				break;
			case 5:
				cValue = ((!mShellType) ? cTrayDetailedResultElement.DCTopAreaInPercent : mSection.TrayGeometryData.CalmingSection.ActualCsaPercent);
				break;
			case 6:
				cValue = ((!mShellType) ? mSection.TrayGeometryData.CalmingSection.BottomToTopAreaRatio : cTrayDetailedResultElement.DCBottomTopAreaRatio);
				break;
			case 7:
				if (mShellType)
				{
					cValue = mTrayResult.PercentChokingFlood;
				}
				break;
			}
			if (ToolTip1 != null && cValue != null)
			{
				ToolTip1.SetToolTip(ctlCalcResDc, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
			}
			cValue = null;
			cTrayDetailedResultElement = null;
		}

		private void ShowVaporTunnelData()
		{
			string rawValue = mSection.TrayGeometryData.DowncomerType.RawValue;
			if (Operators.CompareString(rawValue, "CS HIFI", TextCompare: false) == 0 || Operators.CompareString(rawValue, "CS NORMAL", TextCompare: false) == 0)
			{
				FrameOtherData.Visible = false;
			}
			else
			{
				FrameOtherData.Visible = true;
			}
			if (mSection.TrayGeometryData.HasVaporTunnel.RawValue)
			{
				lblOCVTFlow.Visible = true;
				txtOCVTFlow.Visible = true;
			}
			else
			{
				lblOCVTFlow.Visible = false;
				txtOCVTFlow.Visible = false;
			}
			checked
			{
				switch (mSection.TrayGeometryData.TrayType.RawValue)
				{
				case "BDH":
				case "BDP":
				case "Snap-in":
				case "RV-1":
				case "RV-4":
				case "RC-1":
				case "RC-4":
					lblOpenValves.Visible = true;
					txtOpenValves.Visible = true;
					if (mSection.TrayGeometryData.HasVaporTunnel.RawValue)
					{
						lblOCVTFlow.Top = lblOpenValves.Bottom + 7;
						txtOCVTFlow.Top = txtOpenValves.Bottom + 4;
					}
					break;
				default:
					lblOCVTFlow.Top = lblOpenValves.Top;
					txtOCVTFlow.Top = txtOpenValves.Top;
					lblOpenValves.Visible = false;
					txtOpenValves.Visible = false;
					break;
				}
			}
		}

		private void ctlCalcResColumn_MouseMoveEvent(object eventSender, MouseEventArgs eventArgs)
		{
			int outColumnIndex = default(int);
			int outRowIndex = default(int);
			ctlCalcResPanels.WrapperGetCellFromScreenCoord(ref outColumnIndex, ref outRowIndex, eventArgs.X, eventArgs.Y);
			if (outRowIndex >= 0)
			{
				SetPanelResultToolTipInformation(outRowIndex);
			}
		}

		private void ctlCalcResTray_MouseMoveEvent(object eventSender, MouseEventArgs eventArgs)
		{
			int outColumnIndex = default(int);
			int outRowIndex = default(int);
			ctlCalcResDc.WrapperGetCellFromScreenCoord(ref outColumnIndex, ref outRowIndex, eventArgs.X, eventArgs.Y);
			if (outRowIndex >= 0)
			{
				SetDcResultTooltipInformation(outRowIndex);
			}
		}

		private void mHasVaporTunnel_Changed(object aSender, EventArgs aArgs)
		{
			ShowVaporTunnelData();
		}

		private void mTrayType_Changed(object aSender, ValueChangedEventArgs<string> aArgs)
		{
			ShowVaporTunnelData();
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			ShowData();
		}

		private void frmCalculatedOutput_Disposed(object sender, EventArgs e)
		{
			DisposeGuiValues();
			if (mUnitTypeModel != null)
			{
				mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
				mUnitTypeModel = null;
			}
			mHasVaporTunnel = null;
			mTrayType = null;
			mSection = null;
			mTrayResult = null;
			mDetailedResult = null;
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void frmCalculatedOutput_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
			else
			{
				mIgnoreEvents = true;
			}
		}
	}
}
