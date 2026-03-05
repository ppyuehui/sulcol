using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class dlgDowncomerDesign : Form
	{
		private IContainer components;

		[AccessedThroughProperty("btnOk")]
		private Button _btnOk;

		[AccessedThroughProperty("btnCancel")]
		private Button _btnCancel;

		[AccessedThroughProperty("lblC")]
		private Label _lblC;

		[AccessedThroughProperty("lblD")]
		private Label _lblD;

		[AccessedThroughProperty("lblA")]
		private Label _lblA;

		[AccessedThroughProperty("lblB")]
		private Label _lblB;

		[AccessedThroughProperty("txtOffCenterBottomArea")]
		private TextBox _txtOffCenterBottomArea;

		[AccessedThroughProperty("txtSideBottomArea")]
		private TextBox _txtSideBottomArea;

		[AccessedThroughProperty("txtCenterBottomArea")]
		private TextBox _txtCenterBottomArea;

		[AccessedThroughProperty("lblBottomArea")]
		private Label _lblBottomArea;

		[AccessedThroughProperty("txtOffCenterTopArea")]
		private TextBox _txtOffCenterTopArea;

		[AccessedThroughProperty("txtSideTopArea")]
		private TextBox _txtSideTopArea;

		[AccessedThroughProperty("txtCenterTopArea")]
		private TextBox _txtCenterTopArea;

		[AccessedThroughProperty("lblTopArea")]
		private Label _lblTopArea;

		[AccessedThroughProperty("txtActiveAreaC")]
		private TextBox _txtActiveAreaC;

		[AccessedThroughProperty("txtActiveAreaD")]
		private TextBox _txtActiveAreaD;

		[AccessedThroughProperty("txtActiveAreaA")]
		private TextBox _txtActiveAreaA;

		[AccessedThroughProperty("txtActiveAreaB")]
		private TextBox _txtActiveAreaB;

		[AccessedThroughProperty("lblActiveArea")]
		private Label _lblActiveArea;

		[AccessedThroughProperty("txtFlowPathLengthC")]
		private TextBox _txtFlowPathLengthC;

		[AccessedThroughProperty("txtFlowPathLengthD")]
		private TextBox _txtFlowPathLengthD;

		[AccessedThroughProperty("txtFlowPathLengthA")]
		private TextBox _txtFlowPathLengthA;

		[AccessedThroughProperty("txtFlowPathLengthB")]
		private TextBox _txtFlowPathLengthB;

		[AccessedThroughProperty("lblFlowPathLength")]
		private Label _lblFlowPathLength;

		[AccessedThroughProperty("lblTrayPanels")]
		private Label _lblTrayPanels;

		[AccessedThroughProperty("lblDowncomer")]
		private Label _lblDowncomer;

		[AccessedThroughProperty("lblSide")]
		private Label _lblSide;

		[AccessedThroughProperty("lblCenter")]
		private Label _lblCenter;

		[AccessedThroughProperty("lblOffCenter")]
		private Label _lblOffCenter;

		[AccessedThroughProperty("txtOffCenterClearanceInboard")]
		private TextBox _txtOffCenterClearanceInboard;

		[AccessedThroughProperty("txtSideClearance")]
		private TextBox _txtSideClearance;

		[AccessedThroughProperty("txtCenterClearance")]
		private TextBox _txtCenterClearance;

		[AccessedThroughProperty("lblClearance")]
		private Label _lblClearance;

		[AccessedThroughProperty("txtOffCenterOutletWeirInboard")]
		private TextBox _txtOffCenterOutletWeirInboard;

		[AccessedThroughProperty("txtSideOutletWeir")]
		private TextBox _txtSideOutletWeir;

		[AccessedThroughProperty("txtCenterOutletWeir")]
		private TextBox _txtCenterOutletWeir;

		[AccessedThroughProperty("lblOutletWeir")]
		private Label _lblOutletWeir;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		[AccessedThroughProperty("txtOffCenterOutletWeirOutboard")]
		private TextBox _txtOffCenterOutletWeirOutboard;

		[AccessedThroughProperty("lblOut")]
		private Label _lblOut;

		[AccessedThroughProperty("lblIn")]
		private Label _lblIn;

		[AccessedThroughProperty("txtOffCenterClearanceOutboard")]
		private TextBox _txtOffCenterClearanceOutboard;

		private CustomDowncomerDesignInputData mData;

		private bool mInitializing;

		private IErrorHandlerStrategy mErrorHandler;

		private CGUIValue mSideDcTopAreaGui;

		private CGUIValue mSideDcBottomAreaGui;

		private CGUIValue mSideDcOutletWeirPicketingGui;

		private CGUIValue mSideDcClearanceLengthGui;

		private CGUIValue mCenterDcTopAreaGui;

		private CGUIValue mCenterDcBottomAreaGui;

		private CGUIValue mCenterDcOutletWeirPicketingGui;

		private CGUIValue mCenterDcClearanceLengthGui;

		private CGUIValue mOffCenterDcTopAreaGui;

		private CGUIValue mOffCenterDcBottomAreaGui;

		private CGUIValue mOffCenterDcOutletWeirPicketingInboardGui;

		private CGUIValue mOffCenterDcOutletWeirPicketingOutboardGui;

		private CGUIValue mOffCenterDcClearanceLengthInboardGui;

		private CGUIValue mOffCenterDcClearanceLengthOutboardGui;

		private CGUIValue mFlowPathLengthAGui;

		private CGUIValue mActiveAreaAGui;

		private CGUIValue mFlowPathLengthBGui;

		private CGUIValue mActiveAreaBGui;

		private CGUIValue mFlowPathLengthCGui;

		private CGUIValue mActiveAreaCGui;

		private CGUIValue mFlowPathLengthDGui;

		private CGUIValue mActiveAreaDGui;

		internal virtual Button btnOk
		{
			get
			{
				return _btnOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = btnOk_Click;
				if (_btnOk != null)
				{
					_btnOk.Click -= value2;
				}
				_btnOk = value;
				if (_btnOk != null)
				{
					_btnOk.Click += value2;
				}
			}
		}

		internal virtual Button btnCancel
		{
			get
			{
				return _btnCancel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = btnCancel_Click;
				if (_btnCancel != null)
				{
					_btnCancel.Click -= value2;
				}
				_btnCancel = value;
				if (_btnCancel != null)
				{
					_btnCancel.Click += value2;
				}
			}
		}

		public virtual Label lblC
		{
			get
			{
				return _lblC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblC = value;
			}
		}

		public virtual Label lblD
		{
			get
			{
				return _lblD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblD = value;
			}
		}

		public virtual Label lblA
		{
			get
			{
				return _lblA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblA = value;
			}
		}

		public virtual Label lblB
		{
			get
			{
				return _lblB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblB = value;
			}
		}

		public virtual TextBox txtOffCenterBottomArea
		{
			get
			{
				return _txtOffCenterBottomArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterBottomArea = value;
			}
		}

		public virtual TextBox txtSideBottomArea
		{
			get
			{
				return _txtSideBottomArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSideBottomArea = value;
			}
		}

		public virtual TextBox txtCenterBottomArea
		{
			get
			{
				return _txtCenterBottomArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCenterBottomArea = value;
			}
		}

		public virtual Label lblBottomArea
		{
			get
			{
				return _lblBottomArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBottomArea = value;
			}
		}

		public virtual TextBox txtOffCenterTopArea
		{
			get
			{
				return _txtOffCenterTopArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterTopArea = value;
			}
		}

		public virtual TextBox txtSideTopArea
		{
			get
			{
				return _txtSideTopArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSideTopArea = value;
			}
		}

		public virtual TextBox txtCenterTopArea
		{
			get
			{
				return _txtCenterTopArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCenterTopArea = value;
			}
		}

		public virtual Label lblTopArea
		{
			get
			{
				return _lblTopArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTopArea = value;
			}
		}

		public virtual TextBox txtActiveAreaC
		{
			get
			{
				return _txtActiveAreaC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtActiveAreaC = value;
			}
		}

		public virtual TextBox txtActiveAreaD
		{
			get
			{
				return _txtActiveAreaD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtActiveAreaD = value;
			}
		}

		public virtual TextBox txtActiveAreaA
		{
			get
			{
				return _txtActiveAreaA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtActiveAreaA = value;
			}
		}

		public virtual TextBox txtActiveAreaB
		{
			get
			{
				return _txtActiveAreaB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtActiveAreaB = value;
			}
		}

		public virtual Label lblActiveArea
		{
			get
			{
				return _lblActiveArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblActiveArea = value;
			}
		}

		public virtual TextBox txtFlowPathLengthC
		{
			get
			{
				return _txtFlowPathLengthC;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlowPathLengthC = value;
			}
		}

		public virtual TextBox txtFlowPathLengthD
		{
			get
			{
				return _txtFlowPathLengthD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlowPathLengthD = value;
			}
		}

		public virtual TextBox txtFlowPathLengthA
		{
			get
			{
				return _txtFlowPathLengthA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlowPathLengthA = value;
			}
		}

		public virtual TextBox txtFlowPathLengthB
		{
			get
			{
				return _txtFlowPathLengthB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtFlowPathLengthB = value;
			}
		}

		public virtual Label lblFlowPathLength
		{
			get
			{
				return _lblFlowPathLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlowPathLength = value;
			}
		}

		public virtual Label lblTrayPanels
		{
			get
			{
				return _lblTrayPanels;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTrayPanels = value;
			}
		}

		public virtual Label lblDowncomer
		{
			get
			{
				return _lblDowncomer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDowncomer = value;
			}
		}

		public virtual Label lblSide
		{
			get
			{
				return _lblSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSide = value;
			}
		}

		public virtual Label lblCenter
		{
			get
			{
				return _lblCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCenter = value;
			}
		}

		public virtual Label lblOffCenter
		{
			get
			{
				return _lblOffCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOffCenter = value;
			}
		}

		public virtual TextBox txtOffCenterClearanceInboard
		{
			get
			{
				return _txtOffCenterClearanceInboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterClearanceInboard = value;
			}
		}

		public virtual TextBox txtSideClearance
		{
			get
			{
				return _txtSideClearance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSideClearance = value;
			}
		}

		public virtual TextBox txtCenterClearance
		{
			get
			{
				return _txtCenterClearance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCenterClearance = value;
			}
		}

		public virtual Label lblClearance
		{
			get
			{
				return _lblClearance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblClearance = value;
			}
		}

		public virtual TextBox txtOffCenterOutletWeirInboard
		{
			get
			{
				return _txtOffCenterOutletWeirInboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterOutletWeirInboard = value;
			}
		}

		public virtual TextBox txtSideOutletWeir
		{
			get
			{
				return _txtSideOutletWeir;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSideOutletWeir = value;
			}
		}

		public virtual TextBox txtCenterOutletWeir
		{
			get
			{
				return _txtCenterOutletWeir;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCenterOutletWeir = value;
			}
		}

		public virtual Label lblOutletWeir
		{
			get
			{
				return _lblOutletWeir;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOutletWeir = value;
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

		public virtual TextBox txtOffCenterOutletWeirOutboard
		{
			get
			{
				return _txtOffCenterOutletWeirOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterOutletWeirOutboard = value;
			}
		}

		internal virtual Label lblOut
		{
			get
			{
				return _lblOut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOut = value;
			}
		}

		internal virtual Label lblIn
		{
			get
			{
				return _lblIn;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblIn = value;
			}
		}

		public virtual TextBox txtOffCenterClearanceOutboard
		{
			get
			{
				return _txtOffCenterClearanceOutboard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOffCenterClearanceOutboard = value;
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.lblC = new System.Windows.Forms.Label();
			this.lblD = new System.Windows.Forms.Label();
			this.lblA = new System.Windows.Forms.Label();
			this.lblB = new System.Windows.Forms.Label();
			this.txtOffCenterBottomArea = new System.Windows.Forms.TextBox();
			this.txtSideBottomArea = new System.Windows.Forms.TextBox();
			this.txtCenterBottomArea = new System.Windows.Forms.TextBox();
			this.lblBottomArea = new System.Windows.Forms.Label();
			this.txtOffCenterTopArea = new System.Windows.Forms.TextBox();
			this.txtSideTopArea = new System.Windows.Forms.TextBox();
			this.txtCenterTopArea = new System.Windows.Forms.TextBox();
			this.lblTopArea = new System.Windows.Forms.Label();
			this.txtActiveAreaC = new System.Windows.Forms.TextBox();
			this.txtActiveAreaD = new System.Windows.Forms.TextBox();
			this.txtActiveAreaA = new System.Windows.Forms.TextBox();
			this.txtActiveAreaB = new System.Windows.Forms.TextBox();
			this.lblActiveArea = new System.Windows.Forms.Label();
			this.txtFlowPathLengthC = new System.Windows.Forms.TextBox();
			this.txtFlowPathLengthD = new System.Windows.Forms.TextBox();
			this.txtFlowPathLengthA = new System.Windows.Forms.TextBox();
			this.txtFlowPathLengthB = new System.Windows.Forms.TextBox();
			this.lblFlowPathLength = new System.Windows.Forms.Label();
			this.lblTrayPanels = new System.Windows.Forms.Label();
			this.lblDowncomer = new System.Windows.Forms.Label();
			this.lblSide = new System.Windows.Forms.Label();
			this.lblCenter = new System.Windows.Forms.Label();
			this.lblOffCenter = new System.Windows.Forms.Label();
			this.txtOffCenterClearanceInboard = new System.Windows.Forms.TextBox();
			this.txtSideClearance = new System.Windows.Forms.TextBox();
			this.txtCenterClearance = new System.Windows.Forms.TextBox();
			this.lblClearance = new System.Windows.Forms.Label();
			this.txtOffCenterOutletWeirInboard = new System.Windows.Forms.TextBox();
			this.txtSideOutletWeir = new System.Windows.Forms.TextBox();
			this.txtCenterOutletWeir = new System.Windows.Forms.TextBox();
			this.lblOutletWeir = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.txtOffCenterOutletWeirOutboard = new System.Windows.Forms.TextBox();
			this.lblIn = new System.Windows.Forms.Label();
			this.lblOut = new System.Windows.Forms.Label();
			this.txtOffCenterClearanceOutboard = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			System.Drawing.Point point2 = (this.btnOk.Location = new System.Drawing.Point(265, 189));
			this.btnOk.Name = "btnOk";
			System.Drawing.Size size2 = (this.btnOk.Size = new System.Drawing.Size(89, 23));
			this.btnOk.TabIndex = 40;
			this.btnOk.Text = "Ok";
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			point2 = (this.btnCancel.Location = new System.Drawing.Point(170, 189));
			this.btnCancel.Name = "btnCancel";
			size2 = (this.btnCancel.Size = new System.Drawing.Size(89, 23));
			this.btnCancel.TabIndex = 39;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.lblC.AutoSize = true;
			this.lblC.BackColor = System.Drawing.SystemColors.Control;
			this.lblC.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblC.Location = new System.Drawing.Point(270, 127));
			this.lblC.Name = "lblC";
			this.lblC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblC.Size = new System.Drawing.Size(14, 13));
			this.lblC.TabIndex = 33;
			this.lblC.Text = "C";
			this.lblD.AutoSize = true;
			this.lblD.BackColor = System.Drawing.SystemColors.Control;
			this.lblD.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblD.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblD.Location = new System.Drawing.Point(317, 127));
			this.lblD.Name = "lblD";
			this.lblD.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblD.Size = new System.Drawing.Size(15, 13));
			this.lblD.TabIndex = 34;
			this.lblD.Text = "D";
			this.lblA.AutoSize = true;
			this.lblA.BackColor = System.Drawing.SystemColors.Control;
			this.lblA.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblA.Location = new System.Drawing.Point(173, 127));
			this.lblA.Name = "lblA";
			this.lblA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblA.Size = new System.Drawing.Size(14, 13));
			this.lblA.TabIndex = 14;
			this.lblA.Text = "A";
			this.lblB.AutoSize = true;
			this.lblB.BackColor = System.Drawing.SystemColors.Control;
			this.lblB.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblB.Location = new System.Drawing.Point(220, 127));
			this.lblB.Name = "lblB";
			this.lblB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblB.Size = new System.Drawing.Size(14, 13));
			this.lblB.TabIndex = 22;
			this.lblB.Text = "B";
			this.txtOffCenterBottomArea.AcceptsReturn = true;
			this.txtOffCenterBottomArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterBottomArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterBottomArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterBottomArea.Location = new System.Drawing.Point(283, 65));
			this.txtOffCenterBottomArea.MaxLength = 20;
			this.txtOffCenterBottomArea.Name = "txtOffCenterBottomArea";
			this.txtOffCenterBottomArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterBottomArea.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterBottomArea.TabIndex = 28;
			this.txtOffCenterBottomArea.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterBottomArea.Text = "N/A";
			this.txtSideBottomArea.AcceptsReturn = true;
			this.txtSideBottomArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtSideBottomArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSideBottomArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSideBottomArea.Location = new System.Drawing.Point(158, 65));
			this.txtSideBottomArea.MaxLength = 20;
			this.txtSideBottomArea.Name = "txtSideBottomArea";
			this.txtSideBottomArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSideBottomArea.Size = new System.Drawing.Size(50, 20));
			this.txtSideBottomArea.TabIndex = 11;
			this.txtSideBottomArea.Tag = "DN_SD_OUT_WIER_HT";
			this.txtSideBottomArea.Text = "N/A";
			this.txtCenterBottomArea.AcceptsReturn = true;
			this.txtCenterBottomArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtCenterBottomArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCenterBottomArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCenterBottomArea.Location = new System.Drawing.Point(207, 65));
			this.txtCenterBottomArea.MaxLength = 20;
			this.txtCenterBottomArea.Name = "txtCenterBottomArea";
			this.txtCenterBottomArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCenterBottomArea.Size = new System.Drawing.Size(50, 20));
			this.txtCenterBottomArea.TabIndex = 19;
			this.txtCenterBottomArea.Tag = "DN_CT_OUT_WIER_HT";
			this.txtCenterBottomArea.Text = "N/A";
			this.lblBottomArea.AutoSize = true;
			this.lblBottomArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblBottomArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBottomArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBottomArea.Location = new System.Drawing.Point(12, 68));
			this.lblBottomArea.Name = "lblBottomArea";
			this.lblBottomArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBottomArea.Size = new System.Drawing.Size(104, 13));
			this.lblBottomArea.TabIndex = 3;
			this.lblBottomArea.Tag = "LBL_TRAY_INPUT";
			this.lblBottomArea.Text = "DC Bottom Area [...]:";
			this.txtOffCenterTopArea.AcceptsReturn = true;
			this.txtOffCenterTopArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterTopArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterTopArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterTopArea.Location = new System.Drawing.Point(283, 46));
			this.txtOffCenterTopArea.MaxLength = 20;
			this.txtOffCenterTopArea.Name = "txtOffCenterTopArea";
			this.txtOffCenterTopArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterTopArea.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterTopArea.TabIndex = 27;
			this.txtOffCenterTopArea.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterTopArea.Text = "N/A";
			this.txtSideTopArea.AcceptsReturn = true;
			this.txtSideTopArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtSideTopArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSideTopArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSideTopArea.Location = new System.Drawing.Point(158, 46));
			this.txtSideTopArea.MaxLength = 20;
			this.txtSideTopArea.Name = "txtSideTopArea";
			this.txtSideTopArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSideTopArea.Size = new System.Drawing.Size(50, 20));
			this.txtSideTopArea.TabIndex = 10;
			this.txtSideTopArea.Tag = "DN_SD_OUT_WIER_HT";
			this.txtSideTopArea.Text = "N/A";
			this.txtCenterTopArea.AcceptsReturn = true;
			this.txtCenterTopArea.BackColor = System.Drawing.SystemColors.Window;
			this.txtCenterTopArea.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCenterTopArea.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCenterTopArea.Location = new System.Drawing.Point(207, 46));
			this.txtCenterTopArea.MaxLength = 20;
			this.txtCenterTopArea.Name = "txtCenterTopArea";
			this.txtCenterTopArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCenterTopArea.Size = new System.Drawing.Size(50, 20));
			this.txtCenterTopArea.TabIndex = 18;
			this.txtCenterTopArea.Tag = "DN_CT_OUT_WIER_HT";
			this.txtCenterTopArea.Text = "N/A";
			this.lblTopArea.AutoSize = true;
			this.lblTopArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblTopArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTopArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTopArea.Location = new System.Drawing.Point(12, 49));
			this.lblTopArea.Name = "lblTopArea";
			this.lblTopArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTopArea.Size = new System.Drawing.Size(90, 13));
			this.lblTopArea.TabIndex = 2;
			this.lblTopArea.Tag = "LBL_TRAY_INPUT";
			this.lblTopArea.Text = "DC Top Area [...]:";
			this.txtActiveAreaC.AcceptsReturn = true;
			this.txtActiveAreaC.BackColor = System.Drawing.SystemColors.Window;
			this.txtActiveAreaC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaC.Location = new System.Drawing.Point(256, 163));
			this.txtActiveAreaC.MaxLength = 20;
			this.txtActiveAreaC.Name = "txtActiveAreaC";
			this.txtActiveAreaC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaC.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaC.TabIndex = 37;
			this.txtActiveAreaC.Tag = "DN_OC_OUT_WIER_HT";
			this.txtActiveAreaC.Text = "N/A";
			this.txtActiveAreaD.AcceptsReturn = true;
			this.txtActiveAreaD.BackColor = System.Drawing.SystemColors.Window;
			this.txtActiveAreaD.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaD.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaD.Location = new System.Drawing.Point(305, 163));
			this.txtActiveAreaD.MaxLength = 0;
			this.txtActiveAreaD.Name = "txtActiveAreaD";
			this.txtActiveAreaD.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaD.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaD.TabIndex = 38;
			this.txtActiveAreaD.Text = "N/A";
			this.txtActiveAreaA.AcceptsReturn = true;
			this.txtActiveAreaA.BackColor = System.Drawing.SystemColors.Window;
			this.txtActiveAreaA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaA.Location = new System.Drawing.Point(158, 163));
			this.txtActiveAreaA.MaxLength = 20;
			this.txtActiveAreaA.Name = "txtActiveAreaA";
			this.txtActiveAreaA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaA.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaA.TabIndex = 16;
			this.txtActiveAreaA.Tag = "DN_SD_OUT_WIER_HT";
			this.txtActiveAreaA.Text = "N/A";
			this.txtActiveAreaB.AcceptsReturn = true;
			this.txtActiveAreaB.BackColor = System.Drawing.SystemColors.Window;
			this.txtActiveAreaB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaB.Location = new System.Drawing.Point(207, 163));
			this.txtActiveAreaB.MaxLength = 20;
			this.txtActiveAreaB.Name = "txtActiveAreaB";
			this.txtActiveAreaB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaB.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaB.TabIndex = 24;
			this.txtActiveAreaB.Tag = "DN_CT_OUT_WIER_HT";
			this.txtActiveAreaB.Text = "N/A";
			this.lblActiveArea.AutoSize = true;
			this.lblActiveArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblActiveArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblActiveArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblActiveArea.Location = new System.Drawing.Point(12, 166));
			this.lblActiveArea.Name = "lblActiveArea";
			this.lblActiveArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblActiveArea.Size = new System.Drawing.Size(83, 13));
			this.lblActiveArea.TabIndex = 8;
			this.lblActiveArea.Tag = "LBL_TRAY_INPUT";
			this.lblActiveArea.Text = "Active Area [...]:";
			this.txtFlowPathLengthC.AcceptsReturn = true;
			this.txtFlowPathLengthC.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowPathLengthC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthC.Location = new System.Drawing.Point(256, 144));
			this.txtFlowPathLengthC.MaxLength = 20;
			this.txtFlowPathLengthC.Name = "txtFlowPathLengthC";
			this.txtFlowPathLengthC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthC.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthC.TabIndex = 35;
			this.txtFlowPathLengthC.Tag = "DN_OC_OUT_WIER_HT";
			this.txtFlowPathLengthC.Text = "N/A";
			this.txtFlowPathLengthD.AcceptsReturn = true;
			this.txtFlowPathLengthD.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowPathLengthD.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthD.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthD.Location = new System.Drawing.Point(305, 144));
			this.txtFlowPathLengthD.MaxLength = 0;
			this.txtFlowPathLengthD.Name = "txtFlowPathLengthD";
			this.txtFlowPathLengthD.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthD.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthD.TabIndex = 36;
			this.txtFlowPathLengthD.Text = "N/A";
			this.txtFlowPathLengthA.AcceptsReturn = true;
			this.txtFlowPathLengthA.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowPathLengthA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthA.Location = new System.Drawing.Point(158, 144));
			this.txtFlowPathLengthA.MaxLength = 20;
			this.txtFlowPathLengthA.Name = "txtFlowPathLengthA";
			this.txtFlowPathLengthA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthA.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthA.TabIndex = 15;
			this.txtFlowPathLengthA.Tag = "DN_SD_OUT_WIER_HT";
			this.txtFlowPathLengthA.Text = "N/A";
			this.txtFlowPathLengthB.AcceptsReturn = true;
			this.txtFlowPathLengthB.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowPathLengthB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthB.Location = new System.Drawing.Point(207, 144));
			this.txtFlowPathLengthB.MaxLength = 20;
			this.txtFlowPathLengthB.Name = "txtFlowPathLengthB";
			this.txtFlowPathLengthB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthB.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthB.TabIndex = 23;
			this.txtFlowPathLengthB.Tag = "DN_CT_OUT_WIER_HT";
			this.txtFlowPathLengthB.Text = "N/A";
			this.lblFlowPathLength.AutoSize = true;
			this.lblFlowPathLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowPathLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowPathLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFlowPathLength.Location = new System.Drawing.Point(12, 147));
			this.lblFlowPathLength.Name = "lblFlowPathLength";
			this.lblFlowPathLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowPathLength.Size = new System.Drawing.Size(111, 13));
			this.lblFlowPathLength.TabIndex = 7;
			this.lblFlowPathLength.Tag = "LBL_TRAY_INPUT";
			this.lblFlowPathLength.Text = "Flow Path Length [...]:";
			this.lblTrayPanels.AutoSize = true;
			this.lblTrayPanels.BackColor = System.Drawing.SystemColors.Control;
			this.lblTrayPanels.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTrayPanels.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblTrayPanels.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTrayPanels.Location = new System.Drawing.Point(8, 128));
			this.lblTrayPanels.Name = "lblTrayPanels";
			this.lblTrayPanels.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTrayPanels.Size = new System.Drawing.Size(78, 13));
			this.lblTrayPanels.TabIndex = 6;
			this.lblTrayPanels.Text = "Tray Panels:";
			this.lblDowncomer.AutoSize = true;
			this.lblDowncomer.BackColor = System.Drawing.SystemColors.Control;
			this.lblDowncomer.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDowncomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblDowncomer.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDowncomer.Location = new System.Drawing.Point(8, 30));
			this.lblDowncomer.Name = "lblDowncomer";
			this.lblDowncomer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDowncomer.Size = new System.Drawing.Size(83, 13));
			this.lblDowncomer.TabIndex = 1;
			this.lblDowncomer.Tag = "LBL_TRAY_INPUT";
			this.lblDowncomer.Text = "Downcomers:";
			this.lblSide.AutoSize = true;
			this.lblSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSide.Location = new System.Drawing.Point(161, 30));
			this.lblSide.Name = "lblSide";
			this.lblSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSide.Size = new System.Drawing.Size(28, 13));
			this.lblSide.TabIndex = 9;
			this.lblSide.Text = "Side";
			this.lblCenter.AutoSize = true;
			this.lblCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblCenter.Location = new System.Drawing.Point(200, 30));
			this.lblCenter.Name = "lblCenter";
			this.lblCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCenter.Size = new System.Drawing.Size(38, 13));
			this.lblCenter.TabIndex = 17;
			this.lblCenter.Text = "Center";
			this.lblOffCenter.AutoSize = true;
			this.lblOffCenter.BackColor = System.Drawing.SystemColors.Control;
			this.lblOffCenter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOffCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblOffCenter.Location = new System.Drawing.Point(286, 15));
			this.lblOffCenter.Name = "lblOffCenter";
			this.lblOffCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOffCenter.Size = new System.Drawing.Size(43, 13));
			this.lblOffCenter.TabIndex = 0;
			this.lblOffCenter.Text = "Off-Cntr";
			this.lblOffCenter.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.txtOffCenterClearanceInboard.AcceptsReturn = true;
			this.txtOffCenterClearanceInboard.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterClearanceInboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterClearanceInboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterClearanceInboard.Location = new System.Drawing.Point(256, 103));
			this.txtOffCenterClearanceInboard.MaxLength = 20;
			this.txtOffCenterClearanceInboard.Name = "txtOffCenterClearanceInboard";
			this.txtOffCenterClearanceInboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterClearanceInboard.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterClearanceInboard.TabIndex = 31;
			this.txtOffCenterClearanceInboard.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterClearanceInboard.Text = "N/A";
			this.txtSideClearance.AcceptsReturn = true;
			this.txtSideClearance.BackColor = System.Drawing.SystemColors.Window;
			this.txtSideClearance.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSideClearance.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSideClearance.Location = new System.Drawing.Point(158, 103));
			this.txtSideClearance.MaxLength = 20;
			this.txtSideClearance.Name = "txtSideClearance";
			this.txtSideClearance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSideClearance.Size = new System.Drawing.Size(50, 20));
			this.txtSideClearance.TabIndex = 13;
			this.txtSideClearance.Tag = "DN_SD_OUT_WIER_HT";
			this.txtSideClearance.Text = "N/A";
			this.txtCenterClearance.AcceptsReturn = true;
			this.txtCenterClearance.BackColor = System.Drawing.SystemColors.Window;
			this.txtCenterClearance.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCenterClearance.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCenterClearance.Location = new System.Drawing.Point(207, 103));
			this.txtCenterClearance.MaxLength = 20;
			this.txtCenterClearance.Name = "txtCenterClearance";
			this.txtCenterClearance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCenterClearance.Size = new System.Drawing.Size(50, 20));
			this.txtCenterClearance.TabIndex = 21;
			this.txtCenterClearance.Tag = "DN_CT_OUT_WIER_HT";
			this.txtCenterClearance.Text = "N/A";
			this.lblClearance.AutoSize = true;
			this.lblClearance.BackColor = System.Drawing.SystemColors.Control;
			this.lblClearance.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblClearance.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblClearance.Location = new System.Drawing.Point(12, 106));
			this.lblClearance.Name = "lblClearance";
			this.lblClearance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblClearance.Size = new System.Drawing.Size(112, 13));
			this.lblClearance.TabIndex = 5;
			this.lblClearance.Tag = "LBL_TRAY_INPUT";
			this.lblClearance.Text = "Clearance Length [...]:";
			this.txtOffCenterOutletWeirInboard.AcceptsReturn = true;
			this.txtOffCenterOutletWeirInboard.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterOutletWeirInboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterOutletWeirInboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterOutletWeirInboard.Location = new System.Drawing.Point(256, 84));
			this.txtOffCenterOutletWeirInboard.MaxLength = 20;
			this.txtOffCenterOutletWeirInboard.Name = "txtOffCenterOutletWeirInboard";
			this.txtOffCenterOutletWeirInboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterOutletWeirInboard.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterOutletWeirInboard.TabIndex = 29;
			this.txtOffCenterOutletWeirInboard.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterOutletWeirInboard.Text = "N/A";
			this.txtSideOutletWeir.AcceptsReturn = true;
			this.txtSideOutletWeir.BackColor = System.Drawing.SystemColors.Window;
			this.txtSideOutletWeir.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSideOutletWeir.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSideOutletWeir.Location = new System.Drawing.Point(158, 84));
			this.txtSideOutletWeir.MaxLength = 20;
			this.txtSideOutletWeir.Name = "txtSideOutletWeir";
			this.txtSideOutletWeir.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSideOutletWeir.Size = new System.Drawing.Size(50, 20));
			this.txtSideOutletWeir.TabIndex = 12;
			this.txtSideOutletWeir.Tag = "DN_SD_OUT_WIER_HT";
			this.txtSideOutletWeir.Text = "N/A";
			this.txtCenterOutletWeir.AcceptsReturn = true;
			this.txtCenterOutletWeir.BackColor = System.Drawing.SystemColors.Window;
			this.txtCenterOutletWeir.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCenterOutletWeir.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCenterOutletWeir.Location = new System.Drawing.Point(207, 84));
			this.txtCenterOutletWeir.MaxLength = 20;
			this.txtCenterOutletWeir.Name = "txtCenterOutletWeir";
			this.txtCenterOutletWeir.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCenterOutletWeir.Size = new System.Drawing.Size(50, 20));
			this.txtCenterOutletWeir.TabIndex = 20;
			this.txtCenterOutletWeir.Tag = "DN_CT_OUT_WIER_HT";
			this.txtCenterOutletWeir.Text = "N/A";
			this.lblOutletWeir.AutoSize = true;
			this.lblOutletWeir.BackColor = System.Drawing.SystemColors.Control;
			this.lblOutletWeir.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOutletWeir.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOutletWeir.Location = new System.Drawing.Point(12, 87));
			this.lblOutletWeir.Name = "lblOutletWeir";
			this.lblOutletWeir.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOutletWeir.Size = new System.Drawing.Size(117, 13));
			this.lblOutletWeir.TabIndex = 4;
			this.lblOutletWeir.Tag = "LBL_TRAY_INPUT";
			this.lblOutletWeir.Text = "Outlet Weir Length [...]:";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.txtOffCenterOutletWeirOutboard.AcceptsReturn = true;
			this.txtOffCenterOutletWeirOutboard.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterOutletWeirOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterOutletWeirOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterOutletWeirOutboard.Location = new System.Drawing.Point(305, 84));
			this.txtOffCenterOutletWeirOutboard.MaxLength = 20;
			this.txtOffCenterOutletWeirOutboard.Name = "txtOffCenterOutletWeirOutboard";
			this.txtOffCenterOutletWeirOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterOutletWeirOutboard.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterOutletWeirOutboard.TabIndex = 30;
			this.txtOffCenterOutletWeirOutboard.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterOutletWeirOutboard.Text = "N/A";
			this.lblIn.AutoSize = true;
			point2 = (this.lblIn.Location = new System.Drawing.Point(270, 30));
			this.lblIn.Name = "lblIn";
			size2 = (this.lblIn.Size = new System.Drawing.Size(16, 13));
			this.lblIn.TabIndex = 25;
			this.lblIn.Text = "In";
			this.lblOut.AutoSize = true;
			point2 = (this.lblOut.Location = new System.Drawing.Point(317, 30));
			this.lblOut.Name = "lblOut";
			size2 = (this.lblOut.Size = new System.Drawing.Size(24, 13));
			this.lblOut.TabIndex = 26;
			this.lblOut.Text = "Out";
			this.txtOffCenterClearanceOutboard.AcceptsReturn = true;
			this.txtOffCenterClearanceOutboard.BackColor = System.Drawing.SystemColors.Window;
			this.txtOffCenterClearanceOutboard.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOffCenterClearanceOutboard.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOffCenterClearanceOutboard.Location = new System.Drawing.Point(305, 103));
			this.txtOffCenterClearanceOutboard.MaxLength = 20;
			this.txtOffCenterClearanceOutboard.Name = "txtOffCenterClearanceOutboard";
			this.txtOffCenterClearanceOutboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOffCenterClearanceOutboard.Size = new System.Drawing.Size(50, 20));
			this.txtOffCenterClearanceOutboard.TabIndex = 32;
			this.txtOffCenterClearanceOutboard.Tag = "DN_OC_OUT_WIER_HT";
			this.txtOffCenterClearanceOutboard.Text = "N/A";
			this.AcceptButton = this.btnOk;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(366, 229));
			this.ControlBox = false;
			this.Controls.Add(this.txtOffCenterClearanceOutboard);
			this.Controls.Add(this.txtOffCenterOutletWeirOutboard);
			this.Controls.Add(this.txtOffCenterClearanceInboard);
			this.Controls.Add(this.txtSideClearance);
			this.Controls.Add(this.txtCenterClearance);
			this.Controls.Add(this.lblClearance);
			this.Controls.Add(this.txtOffCenterOutletWeirInboard);
			this.Controls.Add(this.txtSideOutletWeir);
			this.Controls.Add(this.txtCenterOutletWeir);
			this.Controls.Add(this.lblOutletWeir);
			this.Controls.Add(this.btnOk);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.lblC);
			this.Controls.Add(this.lblD);
			this.Controls.Add(this.lblA);
			this.Controls.Add(this.lblB);
			this.Controls.Add(this.txtOffCenterBottomArea);
			this.Controls.Add(this.txtSideBottomArea);
			this.Controls.Add(this.txtCenterBottomArea);
			this.Controls.Add(this.lblBottomArea);
			this.Controls.Add(this.txtOffCenterTopArea);
			this.Controls.Add(this.txtSideTopArea);
			this.Controls.Add(this.txtCenterTopArea);
			this.Controls.Add(this.lblTopArea);
			this.Controls.Add(this.txtActiveAreaC);
			this.Controls.Add(this.txtActiveAreaD);
			this.Controls.Add(this.txtActiveAreaA);
			this.Controls.Add(this.txtActiveAreaB);
			this.Controls.Add(this.lblActiveArea);
			this.Controls.Add(this.txtFlowPathLengthC);
			this.Controls.Add(this.txtFlowPathLengthD);
			this.Controls.Add(this.txtFlowPathLengthA);
			this.Controls.Add(this.txtFlowPathLengthB);
			this.Controls.Add(this.lblFlowPathLength);
			this.Controls.Add(this.lblTrayPanels);
			this.Controls.Add(this.lblDowncomer);
			this.Controls.Add(this.lblSide);
			this.Controls.Add(this.lblCenter);
			this.Controls.Add(this.lblOffCenter);
			this.Controls.Add(this.lblIn);
			this.Controls.Add(this.lblOut);
			this.Name = "dlgDowncomerDesign";
			this.ShowIcon = false;
			this.Text = "Custom Downcomer Design";
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public dlgDowncomerDesign(CustomDowncomerDesignInputData aData)
		{
			base.FormClosed += dlgDowncomerDesign_FormClosed;
			mInitializing = true;
			InitializeComponent();
			mData = aData;
			InitComponents();
			InitAccess();
			AssertDataForOk(null, null);
		}

		private void InitComponents()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mSideDcTopAreaGui = new CGUIValue();
			mSideDcBottomAreaGui = new CGUIValue();
			mSideDcOutletWeirPicketingGui = new CGUIValue();
			mSideDcClearanceLengthGui = new CGUIValue();
			mCenterDcTopAreaGui = new CGUIValue();
			mCenterDcBottomAreaGui = new CGUIValue();
			mCenterDcOutletWeirPicketingGui = new CGUIValue();
			mCenterDcClearanceLengthGui = new CGUIValue();
			mOffCenterDcTopAreaGui = new CGUIValue();
			mOffCenterDcBottomAreaGui = new CGUIValue();
			mOffCenterDcOutletWeirPicketingInboardGui = new CGUIValue();
			mOffCenterDcOutletWeirPicketingOutboardGui = new CGUIValue();
			mOffCenterDcClearanceLengthInboardGui = new CGUIValue();
			mOffCenterDcClearanceLengthOutboardGui = new CGUIValue();
			mFlowPathLengthAGui = new CGUIValue();
			mActiveAreaAGui = new CGUIValue();
			mFlowPathLengthBGui = new CGUIValue();
			mActiveAreaBGui = new CGUIValue();
			mFlowPathLengthCGui = new CGUIValue();
			mActiveAreaCGui = new CGUIValue();
			mFlowPathLengthDGui = new CGUIValue();
			mActiveAreaDGui = new CGUIValue();
			CustomDowncomerDesignInputData customDowncomerDesignInputData = mData;
			mSideDcTopAreaGui.Init(customDowncomerDesignInputData.SideDcTopArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSideTopArea, AssertDataForOk).ConnectUnitTypeLabel(lblTopArea);
			mSideDcBottomAreaGui.Init(customDowncomerDesignInputData.SideDcBottomArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSideBottomArea, AssertDataForOk).ConnectUnitTypeLabel(lblBottomArea);
			mSideDcOutletWeirPicketingGui.Init(customDowncomerDesignInputData.SideDcOutletWeirPicketing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSideOutletWeir, AssertDataForOk).ConnectUnitTypeLabel(lblOutletWeir);
			mSideDcClearanceLengthGui.Init(customDowncomerDesignInputData.SideDcClearanceLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSideClearance, AssertDataForOk).ConnectUnitTypeLabel(lblClearance);
			mCenterDcTopAreaGui.Init(customDowncomerDesignInputData.CenterDcTopArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCenterTopArea, AssertDataForOk);
			mCenterDcBottomAreaGui.Init(customDowncomerDesignInputData.CenterDcBottomArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCenterBottomArea, AssertDataForOk);
			mCenterDcOutletWeirPicketingGui.Init(customDowncomerDesignInputData.CenterDcOutletWeirPicketing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCenterOutletWeir, AssertDataForOk);
			mCenterDcClearanceLengthGui.Init(customDowncomerDesignInputData.CenterDcClearanceLength, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtCenterClearance, AssertDataForOk);
			mOffCenterDcTopAreaGui.Init(customDowncomerDesignInputData.OffCenterDcTopArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterTopArea, AssertDataForOk);
			mOffCenterDcBottomAreaGui.Init(customDowncomerDesignInputData.OffCenterDcBottomArea, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterBottomArea, AssertDataForOk);
			mOffCenterDcOutletWeirPicketingInboardGui.Init(customDowncomerDesignInputData.OffCenterDcOutletWeirPicketingInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterOutletWeirInboard, AssertDataForOk);
			mOffCenterDcOutletWeirPicketingOutboardGui.Init(customDowncomerDesignInputData.OffCenterDcOutletWeirPicketingOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterOutletWeirOutboard, AssertDataForOk);
			mOffCenterDcClearanceLengthInboardGui.Init(customDowncomerDesignInputData.OffCenterDcClearanceLengthInboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterClearanceInboard, AssertDataForOk);
			mOffCenterDcClearanceLengthOutboardGui.Init(customDowncomerDesignInputData.OffCenterDcClearanceLengthOutboard, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOffCenterClearanceOutboard, AssertDataForOk);
			mFlowPathLengthAGui.Init(customDowncomerDesignInputData.FlowPathLengthA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthA, AssertDataForOk).ConnectUnitTypeLabel(lblFlowPathLength);
			mActiveAreaAGui.Init(customDowncomerDesignInputData.ActiveAreaA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaA, AssertDataForOk).ConnectUnitTypeLabel(lblActiveArea);
			mFlowPathLengthBGui.Init(customDowncomerDesignInputData.FlowPathLengthB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthB, AssertDataForOk);
			mActiveAreaBGui.Init(customDowncomerDesignInputData.ActiveAreaB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaB, AssertDataForOk);
			mFlowPathLengthCGui.Init(customDowncomerDesignInputData.FlowPathLengthC, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthC, AssertDataForOk);
			mActiveAreaCGui.Init(customDowncomerDesignInputData.ActiveAreaC, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaC, AssertDataForOk);
			mFlowPathLengthDGui.Init(customDowncomerDesignInputData.FlowPathLengthD, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthD, AssertDataForOk);
			mActiveAreaDGui.Init(customDowncomerDesignInputData.ActiveAreaD, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaD, AssertDataForOk);
			customDowncomerDesignInputData = null;
		}

		private void InitAccess()
		{
			CustomDowncomerDesignInputData customDowncomerDesignInputData = mData;
			txtCenterTopArea.Enabled = customDowncomerDesignInputData.CenterDcNeeded;
			txtCenterBottomArea.Enabled = customDowncomerDesignInputData.CenterDcNeeded;
			txtCenterOutletWeir.Enabled = customDowncomerDesignInputData.CenterDcNeeded;
			txtCenterClearance.Enabled = customDowncomerDesignInputData.CenterDcNeeded;
			txtOffCenterTopArea.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtOffCenterBottomArea.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtOffCenterOutletWeirInboard.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtOffCenterOutletWeirOutboard.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtOffCenterClearanceInboard.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtOffCenterClearanceOutboard.Enabled = customDowncomerDesignInputData.OffCenterDcNeeded;
			txtFlowPathLengthB.Enabled = customDowncomerDesignInputData.PanelBNeeded;
			txtActiveAreaB.Enabled = customDowncomerDesignInputData.PanelBNeeded;
			txtFlowPathLengthC.Enabled = customDowncomerDesignInputData.PanelCNeeded;
			txtActiveAreaC.Enabled = customDowncomerDesignInputData.PanelCNeeded;
			txtFlowPathLengthD.Enabled = customDowncomerDesignInputData.PanelDNeeded;
			txtActiveAreaD.Enabled = customDowncomerDesignInputData.PanelDNeeded;
			customDowncomerDesignInputData = null;
		}

		private void AssertDataForOk(object sender, EventArgs e)
		{
			bool enabled = true;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Control control = (Control)enumerator.Current;
					if (control is TextBox && control.Enabled && (!double.TryParse(control.Text, out var result) || result <= 0.0))
					{
						enabled = false;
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
			btnOk.Enabled = enabled;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			mData.Canceled = true;
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			btnOk.Focus();
			mData.Canceled = false;
		}

		private void dlgDowncomerDesign_FormClosed(object sender, FormClosedEventArgs e)
		{
			mData = null;
			DisposeGuiElements();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void DisposeGuiElements()
		{
			ClassExtensions.DisposeIfNotNothing(mSideDcTopAreaGui);
			ClassExtensions.DisposeIfNotNothing(mSideDcBottomAreaGui);
			ClassExtensions.DisposeIfNotNothing(mSideDcOutletWeirPicketingGui);
			ClassExtensions.DisposeIfNotNothing(mSideDcClearanceLengthGui);
			ClassExtensions.DisposeIfNotNothing(mCenterDcTopAreaGui);
			ClassExtensions.DisposeIfNotNothing(mCenterDcBottomAreaGui);
			ClassExtensions.DisposeIfNotNothing(mCenterDcOutletWeirPicketingGui);
			ClassExtensions.DisposeIfNotNothing(mCenterDcClearanceLengthGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcTopAreaGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcBottomAreaGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcOutletWeirPicketingInboardGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcOutletWeirPicketingOutboardGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcClearanceLengthInboardGui);
			ClassExtensions.DisposeIfNotNothing(mOffCenterDcClearanceLengthOutboardGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthAGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaAGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthBGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaBGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthCGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaCGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthDGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaDGui);
			mSideDcTopAreaGui = null;
			mSideDcBottomAreaGui = null;
			mSideDcOutletWeirPicketingGui = null;
			mSideDcClearanceLengthGui = null;
			mCenterDcTopAreaGui = null;
			mCenterDcBottomAreaGui = null;
			mCenterDcOutletWeirPicketingGui = null;
			mCenterDcClearanceLengthGui = null;
			mOffCenterDcTopAreaGui = null;
			mOffCenterDcBottomAreaGui = null;
			mOffCenterDcOutletWeirPicketingInboardGui = null;
			mOffCenterDcOutletWeirPicketingOutboardGui = null;
			mOffCenterDcClearanceLengthInboardGui = null;
			mOffCenterDcClearanceLengthOutboardGui = null;
			mFlowPathLengthAGui = null;
			mActiveAreaAGui = null;
			mFlowPathLengthBGui = null;
			mActiveAreaBGui = null;
			mFlowPathLengthCGui = null;
			mActiveAreaCGui = null;
			mFlowPathLengthDGui = null;
			mActiveAreaDGui = null;
		}
	}
}
