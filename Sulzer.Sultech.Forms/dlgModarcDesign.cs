using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My.Resources;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class dlgModarcDesign : Form
	{
		private IContainer components;

		[AccessedThroughProperty("txtMaxWidthBottom")]
		private TextBox _txtMaxWidthBottom;

		[AccessedThroughProperty("txtMaxWidthTop")]
		private TextBox _txtMaxWidthTop;

		[AccessedThroughProperty("txtL3Top")]
		private TextBox _txtL3Top;

		[AccessedThroughProperty("txtL3Bottom")]
		private TextBox _txtL3Bottom;

		[AccessedThroughProperty("txtMinWidthBottom")]
		private TextBox _txtMinWidthBottom;

		[AccessedThroughProperty("txtL2Bottom")]
		private TextBox _txtL2Bottom;

		[AccessedThroughProperty("txtL1Bottom")]
		private TextBox _txtL1Bottom;

		[AccessedThroughProperty("txtMinWidthTop")]
		private TextBox _txtMinWidthTop;

		[AccessedThroughProperty("txtL2Top")]
		private TextBox _txtL2Top;

		[AccessedThroughProperty("txtL1Top")]
		private TextBox _txtL1Top;

		[AccessedThroughProperty("lblL3")]
		private Label _lblL3;

		[AccessedThroughProperty("lblTop")]
		private Label _lblTop;

		[AccessedThroughProperty("lblMaxWidth")]
		private Label _lblMaxWidth;

		[AccessedThroughProperty("lblMinWidth")]
		private Label _lblMinWidth;

		[AccessedThroughProperty("lblL1")]
		private Label _lblL1;

		[AccessedThroughProperty("lblL2")]
		private Label _lblL2;

		[AccessedThroughProperty("lblSide")]
		private Label _lblSide;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("lblBottom")]
		private Label _lblBottom;

		[AccessedThroughProperty("lblBottom2")]
		private Label _lblBottom2;

		[AccessedThroughProperty("lblTop2")]
		private Label _lblTop2;

		[AccessedThroughProperty("txtDcAreaBottom")]
		private TextBox _txtDcAreaBottom;

		[AccessedThroughProperty("txtDcAreaTop")]
		private TextBox _txtDcAreaTop;

		[AccessedThroughProperty("lblDcArea")]
		private Label _lblDcArea;

		[AccessedThroughProperty("txtOutletWeirPicketing")]
		private TextBox _txtOutletWeirPicketing;

		[AccessedThroughProperty("lblOutletWeirLength")]
		private Label _lblOutletWeirLength;

		[AccessedThroughProperty("txtFlowPathLengthA")]
		private TextBox _txtFlowPathLengthA;

		[AccessedThroughProperty("lblFlowPathLength")]
		private Label _lblFlowPathLength;

		[AccessedThroughProperty("txtActiveAreaA")]
		private TextBox _txtActiveAreaA;

		[AccessedThroughProperty("lblActiveArea")]
		private Label _lblActiveArea;

		[AccessedThroughProperty("txtActiveAreaB")]
		private TextBox _txtActiveAreaB;

		[AccessedThroughProperty("txtFlowPathLengthB")]
		private TextBox _txtFlowPathLengthB;

		[AccessedThroughProperty("picModarc")]
		private PictureBox _picModarc;

		[AccessedThroughProperty("txtMinDistanceBottom")]
		private TextBox _txtMinDistanceBottom;

		[AccessedThroughProperty("txtMinDistanceTop")]
		private TextBox _txtMinDistanceTop;

		[AccessedThroughProperty("lblMinDistance")]
		private Label _lblMinDistance;

		[AccessedThroughProperty("txtActiveAreaC")]
		private TextBox _txtActiveAreaC;

		[AccessedThroughProperty("txtFlowPathLengthC")]
		private TextBox _txtFlowPathLengthC;

		[AccessedThroughProperty("txtClearanceLength")]
		private TextBox _txtClearanceLength;

		[AccessedThroughProperty("lblClearanceLength")]
		private Label _lblClearanceLength;

		[AccessedThroughProperty("lblA")]
		private Label _lblA;

		[AccessedThroughProperty("lblB")]
		private Label _lblB;

		[AccessedThroughProperty("lblC")]
		private Label _lblC;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CModarcData mData;

		private CBoolValue mCancel;

		private bool mInitializing;

		private IErrorHandlerStrategy mErrorHandler;

		private CGUIValue mMinWidthTopGui;

		private CGUIValue mMaxWidthTopGui;

		private CGUIValue mL1TopGui;

		private CGUIValue mL2TopGui;

		private CGUIValue mL3TopGui;

		private CGUIValue mMinDistanceTopGui;

		private CGUIValue mDcAreaTopGui;

		private CGUIValue mMinWidthBottomGui;

		private CGUIValue mMaxWidthBottomGui;

		private CGUIValue mL1BottomGui;

		private CGUIValue mL2BottomGui;

		private CGUIValue mL3BottomGui;

		private CGUIValue mMinDistanceBottomGui;

		private CGUIValue mDcAreaBottomGui;

		private CGUIValue mOutletWeirPicketingGui;

		private CGUIValue mClearanceLengthGui;

		private CGUIValue mFlowPathLengthAGui;

		private CGUIValue mActiveAreaAGui;

		private CGUIValue mFlowPathLengthBGui;

		private CGUIValue mActiveAreaBGui;

		private CGUIValue mFlowPathLengthCGui;

		private CGUIValue mActiveAreaCGui;

		public virtual TextBox txtMaxWidthBottom
		{
			get
			{
				return _txtMaxWidthBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMaxWidthBottom = value;
			}
		}

		public virtual TextBox txtMaxWidthTop
		{
			get
			{
				return _txtMaxWidthTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMaxWidthTop = value;
			}
		}

		public virtual TextBox txtL3Top
		{
			get
			{
				return _txtL3Top;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL3Top = value;
			}
		}

		public virtual TextBox txtL3Bottom
		{
			get
			{
				return _txtL3Bottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL3Bottom = value;
			}
		}

		public virtual TextBox txtMinWidthBottom
		{
			get
			{
				return _txtMinWidthBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMinWidthBottom = value;
			}
		}

		public virtual TextBox txtL2Bottom
		{
			get
			{
				return _txtL2Bottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL2Bottom = value;
			}
		}

		public virtual TextBox txtL1Bottom
		{
			get
			{
				return _txtL1Bottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL1Bottom = value;
			}
		}

		public virtual TextBox txtMinWidthTop
		{
			get
			{
				return _txtMinWidthTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMinWidthTop = value;
			}
		}

		public virtual TextBox txtL2Top
		{
			get
			{
				return _txtL2Top;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL2Top = value;
			}
		}

		public virtual TextBox txtL1Top
		{
			get
			{
				return _txtL1Top;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtL1Top = value;
			}
		}

		public virtual Label lblL3
		{
			get
			{
				return _lblL3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblL3 = value;
			}
		}

		public virtual Label lblTop
		{
			get
			{
				return _lblTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTop = value;
			}
		}

		public virtual Label lblMaxWidth
		{
			get
			{
				return _lblMaxWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMaxWidth = value;
			}
		}

		public virtual Label lblMinWidth
		{
			get
			{
				return _lblMinWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMinWidth = value;
			}
		}

		public virtual Label lblL1
		{
			get
			{
				return _lblL1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblL1 = value;
			}
		}

		public virtual Label lblL2
		{
			get
			{
				return _lblL2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblL2 = value;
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

		internal virtual Button cmdCancel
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

		internal virtual Button cmdOk
		{
			get
			{
				return _cmdOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk != null)
				{
					_cmdOk.Click -= value2;
				}
				_cmdOk = value;
				if (_cmdOk != null)
				{
					_cmdOk.Click += value2;
				}
			}
		}

		public virtual Label lblBottom
		{
			get
			{
				return _lblBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBottom = value;
			}
		}

		public virtual Label lblBottom2
		{
			get
			{
				return _lblBottom2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblBottom2 = value;
			}
		}

		public virtual Label lblTop2
		{
			get
			{
				return _lblTop2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTop2 = value;
			}
		}

		public virtual TextBox txtDcAreaBottom
		{
			get
			{
				return _txtDcAreaBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDcAreaBottom = value;
			}
		}

		public virtual TextBox txtDcAreaTop
		{
			get
			{
				return _txtDcAreaTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDcAreaTop = value;
			}
		}

		public virtual Label lblDcArea
		{
			get
			{
				return _lblDcArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDcArea = value;
			}
		}

		public virtual TextBox txtOutletWeirPicketing
		{
			get
			{
				return _txtOutletWeirPicketing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOutletWeirPicketing = value;
			}
		}

		public virtual Label lblOutletWeirLength
		{
			get
			{
				return _lblOutletWeirLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOutletWeirLength = value;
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

		internal virtual PictureBox picModarc
		{
			get
			{
				return _picModarc;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_picModarc = value;
			}
		}

		public virtual TextBox txtMinDistanceBottom
		{
			get
			{
				return _txtMinDistanceBottom;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMinDistanceBottom = value;
			}
		}

		public virtual TextBox txtMinDistanceTop
		{
			get
			{
				return _txtMinDistanceTop;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtMinDistanceTop = value;
			}
		}

		public virtual Label lblMinDistance
		{
			get
			{
				return _lblMinDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMinDistance = value;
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

		public virtual TextBox txtClearanceLength
		{
			get
			{
				return _txtClearanceLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtClearanceLength = value;
			}
		}

		public virtual Label lblClearanceLength
		{
			get
			{
				return _lblClearanceLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblClearanceLength = value;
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
			this.txtMaxWidthBottom = new System.Windows.Forms.TextBox();
			this.txtMaxWidthTop = new System.Windows.Forms.TextBox();
			this.txtL3Top = new System.Windows.Forms.TextBox();
			this.txtL3Bottom = new System.Windows.Forms.TextBox();
			this.txtMinWidthBottom = new System.Windows.Forms.TextBox();
			this.txtL2Bottom = new System.Windows.Forms.TextBox();
			this.txtL1Bottom = new System.Windows.Forms.TextBox();
			this.txtMinWidthTop = new System.Windows.Forms.TextBox();
			this.txtL2Top = new System.Windows.Forms.TextBox();
			this.txtL1Top = new System.Windows.Forms.TextBox();
			this.lblL3 = new System.Windows.Forms.Label();
			this.lblTop = new System.Windows.Forms.Label();
			this.lblMaxWidth = new System.Windows.Forms.Label();
			this.lblMinWidth = new System.Windows.Forms.Label();
			this.lblL1 = new System.Windows.Forms.Label();
			this.lblL2 = new System.Windows.Forms.Label();
			this.lblSide = new System.Windows.Forms.Label();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOk = new System.Windows.Forms.Button();
			this.lblBottom = new System.Windows.Forms.Label();
			this.lblBottom2 = new System.Windows.Forms.Label();
			this.lblTop2 = new System.Windows.Forms.Label();
			this.txtDcAreaBottom = new System.Windows.Forms.TextBox();
			this.txtDcAreaTop = new System.Windows.Forms.TextBox();
			this.lblDcArea = new System.Windows.Forms.Label();
			this.txtOutletWeirPicketing = new System.Windows.Forms.TextBox();
			this.lblOutletWeirLength = new System.Windows.Forms.Label();
			this.txtFlowPathLengthA = new System.Windows.Forms.TextBox();
			this.lblFlowPathLength = new System.Windows.Forms.Label();
			this.txtActiveAreaA = new System.Windows.Forms.TextBox();
			this.lblActiveArea = new System.Windows.Forms.Label();
			this.txtActiveAreaB = new System.Windows.Forms.TextBox();
			this.txtFlowPathLengthB = new System.Windows.Forms.TextBox();
			this.picModarc = new System.Windows.Forms.PictureBox();
			this.txtMinDistanceBottom = new System.Windows.Forms.TextBox();
			this.txtMinDistanceTop = new System.Windows.Forms.TextBox();
			this.lblMinDistance = new System.Windows.Forms.Label();
			this.txtActiveAreaC = new System.Windows.Forms.TextBox();
			this.txtFlowPathLengthC = new System.Windows.Forms.TextBox();
			this.txtClearanceLength = new System.Windows.Forms.TextBox();
			this.lblClearanceLength = new System.Windows.Forms.Label();
			this.lblA = new System.Windows.Forms.Label();
			this.lblB = new System.Windows.Forms.Label();
			this.lblC = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			((System.ComponentModel.ISupportInitialize)this.picModarc).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.txtMaxWidthBottom.AcceptsReturn = true;
			this.txtMaxWidthBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtMaxWidthBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMaxWidthBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtMaxWidthBottom.Location = new System.Drawing.Point(165, 318));
			this.txtMaxWidthBottom.MaxLength = 20;
			this.txtMaxWidthBottom.Name = "txtMaxWidthBottom";
			this.txtMaxWidthBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtMaxWidthBottom.Size = new System.Drawing.Size(50, 20));
			this.txtMaxWidthBottom.TabIndex = 22;
			this.txtMaxWidthBottom.Tag = "DN_CT_BTM_WIDTH";
			this.txtMaxWidthBottom.Text = "N/A";
			this.txtMaxWidthTop.AcceptsReturn = true;
			this.txtMaxWidthTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtMaxWidthTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMaxWidthTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMaxWidthTop.Location = new System.Drawing.Point(115, 318));
			this.txtMaxWidthTop.MaxLength = 20;
			this.txtMaxWidthTop.Name = "txtMaxWidthTop";
			this.txtMaxWidthTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMaxWidthTop.Size = new System.Drawing.Size(50, 20));
			this.txtMaxWidthTop.TabIndex = 21;
			this.txtMaxWidthTop.Tag = "DN_SD_BTM_WIDTH";
			this.txtMaxWidthTop.Text = "N/A";
			this.txtL3Top.AcceptsReturn = true;
			this.txtL3Top.BackColor = System.Drawing.SystemColors.Window;
			this.txtL3Top.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL3Top.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL3Top.Location = new System.Drawing.Point(115, 375));
			this.txtL3Top.MaxLength = 20;
			this.txtL3Top.Name = "txtL3Top";
			this.txtL3Top.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL3Top.Size = new System.Drawing.Size(50, 20));
			this.txtL3Top.TabIndex = 25;
			this.txtL3Top.Tag = "DN_SD_OUT_WIER_HT";
			this.txtL3Top.Text = "N/A";
			this.txtL3Bottom.AcceptsReturn = true;
			this.txtL3Bottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtL3Bottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL3Bottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL3Bottom.Location = new System.Drawing.Point(165, 375));
			this.txtL3Bottom.MaxLength = 20;
			this.txtL3Bottom.Name = "txtL3Bottom";
			this.txtL3Bottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL3Bottom.Size = new System.Drawing.Size(50, 20));
			this.txtL3Bottom.TabIndex = 26;
			this.txtL3Bottom.Tag = "DN_CT_OUT_WIER_HT";
			this.txtL3Bottom.Text = "N/A";
			this.txtMinWidthBottom.AcceptsReturn = true;
			this.txtMinWidthBottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtMinWidthBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMinWidthBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMinWidthBottom.Location = new System.Drawing.Point(165, 299));
			this.txtMinWidthBottom.MaxLength = 20;
			this.txtMinWidthBottom.Name = "txtMinWidthBottom";
			this.txtMinWidthBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMinWidthBottom.Size = new System.Drawing.Size(50, 20));
			this.txtMinWidthBottom.TabIndex = 20;
			this.txtMinWidthBottom.Tag = "DN_CT_TOP_WIDTH";
			this.txtMinWidthBottom.Text = "N/A";
			this.txtL2Bottom.AcceptsReturn = true;
			this.txtL2Bottom.BackColor = System.Drawing.SystemColors.Control;
			this.txtL2Bottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL2Bottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL2Bottom.Location = new System.Drawing.Point(165, 356));
			this.txtL2Bottom.MaxLength = 20;
			this.txtL2Bottom.Name = "txtL2Bottom";
			this.txtL2Bottom.ReadOnly = true;
			this.txtL2Bottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL2Bottom.Size = new System.Drawing.Size(50, 20));
			this.txtL2Bottom.TabIndex = 30;
			this.txtL2Bottom.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtL2Bottom.Text = "N/A";
			this.txtL1Bottom.AcceptsReturn = true;
			this.txtL1Bottom.BackColor = System.Drawing.SystemColors.Window;
			this.txtL1Bottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL1Bottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL1Bottom.Location = new System.Drawing.Point(165, 337));
			this.txtL1Bottom.MaxLength = 20;
			this.txtL1Bottom.Name = "txtL1Bottom";
			this.txtL1Bottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL1Bottom.Size = new System.Drawing.Size(50, 20));
			this.txtL1Bottom.TabIndex = 24;
			this.txtL1Bottom.Tag = "DN_CT_OUT_WIER_HT";
			this.txtL1Bottom.Text = "N/A";
			this.txtMinWidthTop.AcceptsReturn = true;
			this.txtMinWidthTop.BackColor = System.Drawing.SystemColors.Window;
			this.txtMinWidthTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMinWidthTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMinWidthTop.Location = new System.Drawing.Point(115, 299));
			this.txtMinWidthTop.MaxLength = 20;
			this.txtMinWidthTop.Name = "txtMinWidthTop";
			this.txtMinWidthTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMinWidthTop.Size = new System.Drawing.Size(50, 20));
			this.txtMinWidthTop.TabIndex = 19;
			this.txtMinWidthTop.Tag = "DN_SD_TOP_WIDTH";
			this.txtMinWidthTop.Text = "N/A";
			this.txtL2Top.AcceptsReturn = true;
			this.txtL2Top.BackColor = System.Drawing.SystemColors.Control;
			this.txtL2Top.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL2Top.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL2Top.Location = new System.Drawing.Point(115, 356));
			this.txtL2Top.MaxLength = 20;
			this.txtL2Top.Name = "txtL2Top";
			this.txtL2Top.ReadOnly = true;
			this.txtL2Top.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL2Top.Size = new System.Drawing.Size(50, 20));
			this.txtL2Top.TabIndex = 29;
			this.txtL2Top.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtL2Top.Text = "N/A";
			this.txtL1Top.AcceptsReturn = true;
			this.txtL1Top.BackColor = System.Drawing.SystemColors.Window;
			this.txtL1Top.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtL1Top.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtL1Top.Location = new System.Drawing.Point(115, 337));
			this.txtL1Top.MaxLength = 20;
			this.txtL1Top.Name = "txtL1Top";
			this.txtL1Top.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtL1Top.Size = new System.Drawing.Size(50, 20));
			this.txtL1Top.TabIndex = 23;
			this.txtL1Top.Tag = "DN_SD_OUT_WIER_HT";
			this.txtL1Top.Text = "N/A";
			this.lblL3.AutoSize = true;
			this.lblL3.BackColor = System.Drawing.SystemColors.Control;
			this.lblL3.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblL3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblL3.Location = new System.Drawing.Point(12, 378));
			this.lblL3.Name = "lblL3";
			this.lblL3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblL3.Size = new System.Drawing.Size(40, 13));
			this.lblL3.TabIndex = 7;
			this.lblL3.Tag = "LBL_TRAY_INPUT";
			this.lblL3.Text = "L3 [...]:";
			this.lblTop.AutoSize = true;
			this.lblTop.BackColor = System.Drawing.SystemColors.Control;
			this.lblTop.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTop.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTop.Location = new System.Drawing.Point(131, 282));
			this.lblTop.Name = "lblTop";
			this.lblTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTop.Size = new System.Drawing.Size(22, 13));
			this.lblTop.TabIndex = 1;
			this.lblTop.Text = "top";
			this.lblMaxWidth.AutoSize = true;
			this.lblMaxWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblMaxWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMaxWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMaxWidth.Location = new System.Drawing.Point(12, 321));
			this.lblMaxWidth.Name = "lblMaxWidth";
			this.lblMaxWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMaxWidth.Size = new System.Drawing.Size(79, 13));
			this.lblMaxWidth.TabIndex = 4;
			this.lblMaxWidth.Tag = "LBL_TRAY_INPUT";
			this.lblMaxWidth.Text = "Max Width [...]:";
			this.lblMinWidth.AutoSize = true;
			this.lblMinWidth.BackColor = System.Drawing.SystemColors.Control;
			this.lblMinWidth.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMinWidth.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMinWidth.Location = new System.Drawing.Point(12, 302));
			this.lblMinWidth.Name = "lblMinWidth";
			this.lblMinWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMinWidth.Size = new System.Drawing.Size(76, 13));
			this.lblMinWidth.TabIndex = 3;
			this.lblMinWidth.Tag = "LBL_TRAY_INPUT";
			this.lblMinWidth.Text = "Min Width [...]:";
			this.lblL1.AutoSize = true;
			this.lblL1.BackColor = System.Drawing.SystemColors.Control;
			this.lblL1.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblL1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblL1.Location = new System.Drawing.Point(12, 340));
			this.lblL1.Name = "lblL1";
			this.lblL1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblL1.Size = new System.Drawing.Size(40, 13));
			this.lblL1.TabIndex = 5;
			this.lblL1.Tag = "LBL_TRAY_INPUT";
			this.lblL1.Text = "L1 [...]:";
			this.lblL2.AutoSize = true;
			this.lblL2.BackColor = System.Drawing.SystemColors.Control;
			this.lblL2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblL2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblL2.Location = new System.Drawing.Point(12, 359));
			this.lblL2.Name = "lblL2";
			this.lblL2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblL2.Size = new System.Drawing.Size(40, 13));
			this.lblL2.TabIndex = 6;
			this.lblL2.Tag = "LBL_TRAY_INPUT";
			this.lblL2.Text = "L2 [...]:";
			this.lblSide.AutoSize = true;
			this.lblSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSide.Location = new System.Drawing.Point(145, 269));
			this.lblSide.Name = "lblSide";
			this.lblSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSide.Size = new System.Drawing.Size(46, 13));
			this.lblSide.TabIndex = 0;
			this.lblSide.Text = "Side DC";
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(314, 420));
			this.cmdCancel.Name = "cmdCancel";
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(89, 23));
			this.cmdCancel.TabIndex = 27;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(409, 420));
			this.cmdOk.Name = "cmdOk";
			size2 = (this.cmdOk.Size = new System.Drawing.Size(89, 23));
			this.cmdOk.TabIndex = 28;
			this.cmdOk.Text = "Ok";
			this.cmdOk.UseVisualStyleBackColor = true;
			this.lblBottom.AutoSize = true;
			this.lblBottom.BackColor = System.Drawing.SystemColors.Control;
			this.lblBottom.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBottom.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBottom.Location = new System.Drawing.Point(169, 282));
			this.lblBottom.Name = "lblBottom";
			this.lblBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBottom.Size = new System.Drawing.Size(39, 13));
			this.lblBottom.TabIndex = 2;
			this.lblBottom.Text = "bottom";
			this.lblBottom2.AutoSize = true;
			this.lblBottom2.BackColor = System.Drawing.SystemColors.Control;
			this.lblBottom2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblBottom2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblBottom2.Location = new System.Drawing.Point(430, 284));
			this.lblBottom2.Name = "lblBottom2";
			this.lblBottom2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblBottom2.Size = new System.Drawing.Size(39, 13));
			this.lblBottom2.TabIndex = 10;
			this.lblBottom2.Text = "bottom";
			this.lblTop2.AutoSize = true;
			this.lblTop2.BackColor = System.Drawing.SystemColors.Control;
			this.lblTop2.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTop2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTop2.Location = new System.Drawing.Point(389, 284));
			this.lblTop2.Name = "lblTop2";
			this.lblTop2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTop2.Size = new System.Drawing.Size(22, 13));
			this.lblTop2.TabIndex = 9;
			this.lblTop2.Text = "top";
			this.txtDcAreaBottom.AcceptsReturn = true;
			this.txtDcAreaBottom.BackColor = System.Drawing.SystemColors.Control;
			this.txtDcAreaBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDcAreaBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDcAreaBottom.Location = new System.Drawing.Point(425, 300));
			this.txtDcAreaBottom.MaxLength = 20;
			this.txtDcAreaBottom.Name = "txtDcAreaBottom";
			this.txtDcAreaBottom.ReadOnly = true;
			this.txtDcAreaBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDcAreaBottom.Size = new System.Drawing.Size(50, 20));
			this.txtDcAreaBottom.TabIndex = 34;
			this.txtDcAreaBottom.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtDcAreaBottom.Text = "N/A";
			this.txtDcAreaTop.AcceptsReturn = true;
			this.txtDcAreaTop.BackColor = System.Drawing.SystemColors.Control;
			this.txtDcAreaTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDcAreaTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDcAreaTop.Location = new System.Drawing.Point(376, 300));
			this.txtDcAreaTop.MaxLength = 20;
			this.txtDcAreaTop.Name = "txtDcAreaTop";
			this.txtDcAreaTop.ReadOnly = true;
			this.txtDcAreaTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDcAreaTop.Size = new System.Drawing.Size(50, 20));
			this.txtDcAreaTop.TabIndex = 33;
			this.txtDcAreaTop.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtDcAreaTop.Text = "N/A";
			this.lblDcArea.AutoSize = true;
			this.lblDcArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblDcArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDcArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDcArea.Location = new System.Drawing.Point(229, 303));
			this.lblDcArea.Name = "lblDcArea";
			this.lblDcArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDcArea.Size = new System.Drawing.Size(50, 13));
			this.lblDcArea.TabIndex = 11;
			this.lblDcArea.Tag = "LBL_TRAY_INPUT";
			this.lblDcArea.Text = "Area [...]:";
			this.txtOutletWeirPicketing.AcceptsReturn = true;
			this.txtOutletWeirPicketing.BackColor = System.Drawing.SystemColors.Control;
			this.txtOutletWeirPicketing.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtOutletWeirPicketing.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtOutletWeirPicketing.Location = new System.Drawing.Point(399, 319));
			this.txtOutletWeirPicketing.MaxLength = 20;
			this.txtOutletWeirPicketing.Name = "txtOutletWeirPicketing";
			this.txtOutletWeirPicketing.ReadOnly = true;
			this.txtOutletWeirPicketing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtOutletWeirPicketing.Size = new System.Drawing.Size(50, 20));
			this.txtOutletWeirPicketing.TabIndex = 35;
			this.txtOutletWeirPicketing.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtOutletWeirPicketing.Text = "N/A";
			this.lblOutletWeirLength.AutoSize = true;
			this.lblOutletWeirLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblOutletWeirLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblOutletWeirLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblOutletWeirLength.Location = new System.Drawing.Point(229, 322));
			this.lblOutletWeirLength.Name = "lblOutletWeirLength";
			this.lblOutletWeirLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblOutletWeirLength.Size = new System.Drawing.Size(117, 13));
			this.lblOutletWeirLength.TabIndex = 12;
			this.lblOutletWeirLength.Tag = "LBL_TRAY_INPUT";
			this.lblOutletWeirLength.Text = "Outlet Weir Length [...]:";
			this.txtFlowPathLengthA.AcceptsReturn = true;
			this.txtFlowPathLengthA.BackColor = System.Drawing.SystemColors.Control;
			this.txtFlowPathLengthA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthA.Location = new System.Drawing.Point(350, 375));
			this.txtFlowPathLengthA.MaxLength = 20;
			this.txtFlowPathLengthA.Name = "txtFlowPathLengthA";
			this.txtFlowPathLengthA.ReadOnly = true;
			this.txtFlowPathLengthA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthA.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthA.TabIndex = 37;
			this.txtFlowPathLengthA.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtFlowPathLengthA.Text = "N/A";
			this.lblFlowPathLength.AutoSize = true;
			this.lblFlowPathLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowPathLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowPathLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFlowPathLength.Location = new System.Drawing.Point(229, 378));
			this.lblFlowPathLength.Name = "lblFlowPathLength";
			this.lblFlowPathLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowPathLength.Size = new System.Drawing.Size(111, 13));
			this.lblFlowPathLength.TabIndex = 14;
			this.lblFlowPathLength.Tag = "LBL_TRAY_INPUT";
			this.lblFlowPathLength.Text = "Flow Path Length [...]:";
			this.txtActiveAreaA.AcceptsReturn = true;
			this.txtActiveAreaA.BackColor = System.Drawing.SystemColors.Control;
			this.txtActiveAreaA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaA.Location = new System.Drawing.Point(350, 394));
			this.txtActiveAreaA.MaxLength = 20;
			this.txtActiveAreaA.Name = "txtActiveAreaA";
			this.txtActiveAreaA.ReadOnly = true;
			this.txtActiveAreaA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaA.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaA.TabIndex = 40;
			this.txtActiveAreaA.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtActiveAreaA.Text = "N/A";
			this.lblActiveArea.AutoSize = true;
			this.lblActiveArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblActiveArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblActiveArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblActiveArea.Location = new System.Drawing.Point(229, 397));
			this.lblActiveArea.Name = "lblActiveArea";
			this.lblActiveArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblActiveArea.Size = new System.Drawing.Size(83, 13));
			this.lblActiveArea.TabIndex = 15;
			this.lblActiveArea.Tag = "LBL_TRAY_INPUT";
			this.lblActiveArea.Text = "Active Area [...]:";
			this.txtActiveAreaB.AcceptsReturn = true;
			this.txtActiveAreaB.BackColor = System.Drawing.SystemColors.Control;
			this.txtActiveAreaB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaB.Location = new System.Drawing.Point(399, 394));
			this.txtActiveAreaB.MaxLength = 20;
			this.txtActiveAreaB.Name = "txtActiveAreaB";
			this.txtActiveAreaB.ReadOnly = true;
			this.txtActiveAreaB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaB.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaB.TabIndex = 41;
			this.txtActiveAreaB.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtActiveAreaB.Text = "N/A";
			this.txtFlowPathLengthB.AcceptsReturn = true;
			this.txtFlowPathLengthB.BackColor = System.Drawing.SystemColors.Control;
			this.txtFlowPathLengthB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthB.Location = new System.Drawing.Point(399, 375));
			this.txtFlowPathLengthB.MaxLength = 20;
			this.txtFlowPathLengthB.Name = "txtFlowPathLengthB";
			this.txtFlowPathLengthB.ReadOnly = true;
			this.txtFlowPathLengthB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthB.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthB.TabIndex = 38;
			this.txtFlowPathLengthB.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtFlowPathLengthB.Text = "N/A";
			this.picModarc.Image = Sulzer.Sultech.My.Resources.Resources.Modarc;
			point2 = (this.picModarc.Location = new System.Drawing.Point(3, 3));
			this.picModarc.Name = "picModarc";
			size2 = (this.picModarc.Size = new System.Drawing.Size(500, 260));
			this.picModarc.TabIndex = 194;
			this.picModarc.TabStop = false;
			this.txtMinDistanceBottom.AcceptsReturn = true;
			this.txtMinDistanceBottom.BackColor = System.Drawing.SystemColors.Control;
			this.txtMinDistanceBottom.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMinDistanceBottom.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMinDistanceBottom.Location = new System.Drawing.Point(165, 394));
			this.txtMinDistanceBottom.MaxLength = 20;
			this.txtMinDistanceBottom.Name = "txtMinDistanceBottom";
			this.txtMinDistanceBottom.ReadOnly = true;
			this.txtMinDistanceBottom.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMinDistanceBottom.Size = new System.Drawing.Size(50, 20));
			this.txtMinDistanceBottom.TabIndex = 32;
			this.txtMinDistanceBottom.Tag = "DN_CT_UNDRFLOW_CLR";
			this.txtMinDistanceBottom.Text = "N/A";
			this.txtMinDistanceTop.AcceptsReturn = true;
			this.txtMinDistanceTop.BackColor = System.Drawing.SystemColors.Control;
			this.txtMinDistanceTop.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMinDistanceTop.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMinDistanceTop.Location = new System.Drawing.Point(115, 394));
			this.txtMinDistanceTop.MaxLength = 20;
			this.txtMinDistanceTop.Name = "txtMinDistanceTop";
			this.txtMinDistanceTop.ReadOnly = true;
			this.txtMinDistanceTop.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMinDistanceTop.Size = new System.Drawing.Size(50, 20));
			this.txtMinDistanceTop.TabIndex = 31;
			this.txtMinDistanceTop.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtMinDistanceTop.Text = "N/A";
			this.lblMinDistance.AutoSize = true;
			this.lblMinDistance.BackColor = System.Drawing.SystemColors.Control;
			this.lblMinDistance.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMinDistance.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMinDistance.Location = new System.Drawing.Point(12, 397));
			this.lblMinDistance.Name = "lblMinDistance";
			this.lblMinDistance.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMinDistance.Size = new System.Drawing.Size(90, 13));
			this.lblMinDistance.TabIndex = 8;
			this.lblMinDistance.Tag = "LBL_TRAY_INPUT";
			this.lblMinDistance.Text = "Min Distance [...]:";
			this.txtActiveAreaC.AcceptsReturn = true;
			this.txtActiveAreaC.BackColor = System.Drawing.SystemColors.Control;
			this.txtActiveAreaC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtActiveAreaC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtActiveAreaC.Location = new System.Drawing.Point(448, 394));
			this.txtActiveAreaC.MaxLength = 20;
			this.txtActiveAreaC.Name = "txtActiveAreaC";
			this.txtActiveAreaC.ReadOnly = true;
			this.txtActiveAreaC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtActiveAreaC.Size = new System.Drawing.Size(50, 20));
			this.txtActiveAreaC.TabIndex = 42;
			this.txtActiveAreaC.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtActiveAreaC.Text = "N/A";
			this.txtFlowPathLengthC.AcceptsReturn = true;
			this.txtFlowPathLengthC.BackColor = System.Drawing.SystemColors.Control;
			this.txtFlowPathLengthC.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowPathLengthC.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowPathLengthC.Location = new System.Drawing.Point(448, 375));
			this.txtFlowPathLengthC.MaxLength = 20;
			this.txtFlowPathLengthC.Name = "txtFlowPathLengthC";
			this.txtFlowPathLengthC.ReadOnly = true;
			this.txtFlowPathLengthC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowPathLengthC.Size = new System.Drawing.Size(50, 20));
			this.txtFlowPathLengthC.TabIndex = 39;
			this.txtFlowPathLengthC.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtFlowPathLengthC.Text = "N/A";
			this.txtClearanceLength.AcceptsReturn = true;
			this.txtClearanceLength.BackColor = System.Drawing.SystemColors.Control;
			this.txtClearanceLength.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtClearanceLength.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtClearanceLength.Location = new System.Drawing.Point(399, 336));
			this.txtClearanceLength.MaxLength = 20;
			this.txtClearanceLength.Name = "txtClearanceLength";
			this.txtClearanceLength.ReadOnly = true;
			this.txtClearanceLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtClearanceLength.Size = new System.Drawing.Size(50, 20));
			this.txtClearanceLength.TabIndex = 36;
			this.txtClearanceLength.Tag = "DN_SD_UNDRFLOW_CLR";
			this.txtClearanceLength.Text = "N/A";
			this.lblClearanceLength.AutoSize = true;
			this.lblClearanceLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblClearanceLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblClearanceLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblClearanceLength.Location = new System.Drawing.Point(229, 339));
			this.lblClearanceLength.Name = "lblClearanceLength";
			this.lblClearanceLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblClearanceLength.Size = new System.Drawing.Size(112, 13));
			this.lblClearanceLength.TabIndex = 13;
			this.lblClearanceLength.Tag = "LBL_TRAY_INPUT";
			this.lblClearanceLength.Text = "Clearance Length [...]:";
			this.lblA.AutoSize = true;
			this.lblA.BackColor = System.Drawing.SystemColors.Control;
			this.lblA.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblA.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblA.Location = new System.Drawing.Point(366, 358));
			this.lblA.Name = "lblA";
			this.lblA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblA.Size = new System.Drawing.Size(14, 13));
			this.lblA.TabIndex = 16;
			this.lblA.Text = "A";
			this.lblB.AutoSize = true;
			this.lblB.BackColor = System.Drawing.SystemColors.Control;
			this.lblB.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblB.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblB.Location = new System.Drawing.Point(411, 358));
			this.lblB.Name = "lblB";
			this.lblB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblB.Size = new System.Drawing.Size(14, 13));
			this.lblB.TabIndex = 17;
			this.lblB.Text = "B";
			this.lblC.AutoSize = true;
			this.lblC.BackColor = System.Drawing.SystemColors.Control;
			this.lblC.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblC.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblC.Location = new System.Drawing.Point(464, 358));
			this.lblC.Name = "lblC";
			this.lblC.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblC.Size = new System.Drawing.Size(14, 13));
			this.lblC.TabIndex = 18;
			this.lblC.Text = "C";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.AcceptButton = this.cmdOk;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(505, 457));
			this.ControlBox = false;
			this.Controls.Add(this.picModarc);
			this.Controls.Add(this.cmdOk);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.txtActiveAreaC);
			this.Controls.Add(this.txtActiveAreaB);
			this.Controls.Add(this.txtActiveAreaA);
			this.Controls.Add(this.lblActiveArea);
			this.Controls.Add(this.txtFlowPathLengthC);
			this.Controls.Add(this.txtFlowPathLengthB);
			this.Controls.Add(this.txtFlowPathLengthA);
			this.Controls.Add(this.lblFlowPathLength);
			this.Controls.Add(this.lblC);
			this.Controls.Add(this.lblB);
			this.Controls.Add(this.lblA);
			this.Controls.Add(this.txtClearanceLength);
			this.Controls.Add(this.lblClearanceLength);
			this.Controls.Add(this.txtOutletWeirPicketing);
			this.Controls.Add(this.lblOutletWeirLength);
			this.Controls.Add(this.txtDcAreaBottom);
			this.Controls.Add(this.txtDcAreaTop);
			this.Controls.Add(this.lblDcArea);
			this.Controls.Add(this.lblBottom2);
			this.Controls.Add(this.lblTop2);
			this.Controls.Add(this.txtMinDistanceBottom);
			this.Controls.Add(this.txtMinDistanceTop);
			this.Controls.Add(this.lblMinDistance);
			this.Controls.Add(this.txtL3Bottom);
			this.Controls.Add(this.txtL3Top);
			this.Controls.Add(this.lblL3);
			this.Controls.Add(this.txtL2Bottom);
			this.Controls.Add(this.txtL2Top);
			this.Controls.Add(this.lblL2);
			this.Controls.Add(this.txtL1Bottom);
			this.Controls.Add(this.txtL1Top);
			this.Controls.Add(this.lblL1);
			this.Controls.Add(this.txtMaxWidthBottom);
			this.Controls.Add(this.txtMaxWidthTop);
			this.Controls.Add(this.lblMaxWidth);
			this.Controls.Add(this.txtMinWidthBottom);
			this.Controls.Add(this.txtMinWidthTop);
			this.Controls.Add(this.lblMinWidth);
			this.Controls.Add(this.lblBottom);
			this.Controls.Add(this.lblTop);
			this.Controls.Add(this.lblSide);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Name = "dlgModarcDesign";
			this.ShowIcon = false;
			this.Text = "Custom Modarc Design";
			((System.ComponentModel.ISupportInitialize)this.picModarc).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public dlgModarcDesign(CModarcData aDataclass, CBoolValue aCancel)
		{
			base.FormClosed += dlgModarcDesign_FormClosed;
			base.Shown += dlgModarcDesign_Shown;
			mInitializing = true;
			InitializeComponent();
			mData = aDataclass;
			mCancel = aCancel;
			mCancel.RawValue = true;
			InitComponents();
			InitAccess();
			txtMinWidthTop.Focus();
		}

		private void InitAccess()
		{
		}

		private void InitComponents()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			mMinWidthTopGui = new CGUIValue();
			mMaxWidthTopGui = new CGUIValue();
			mL1TopGui = new CGUIValue();
			mL2TopGui = new CGUIValue();
			mL3TopGui = new CGUIValue();
			mMinDistanceTopGui = new CGUIValue();
			mDcAreaTopGui = new CGUIValue();
			mMinWidthBottomGui = new CGUIValue();
			mMaxWidthBottomGui = new CGUIValue();
			mL1BottomGui = new CGUIValue();
			mL2BottomGui = new CGUIValue();
			mL3BottomGui = new CGUIValue();
			mMinDistanceBottomGui = new CGUIValue();
			mDcAreaBottomGui = new CGUIValue();
			mOutletWeirPicketingGui = new CGUIValue();
			mClearanceLengthGui = new CGUIValue();
			mFlowPathLengthAGui = new CGUIValue();
			mActiveAreaAGui = new CGUIValue();
			mFlowPathLengthBGui = new CGUIValue();
			mActiveAreaBGui = new CGUIValue();
			mFlowPathLengthCGui = new CGUIValue();
			mActiveAreaCGui = new CGUIValue();
			CModarcData cModarcData = mData;
			mMinWidthTopGui.Init(cModarcData.MinWidthTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMinWidthTop, TextBox_Leave).ConnectUnitTypeLabel(lblMinWidth);
			mMinWidthBottomGui.Init(cModarcData.MinWidthBottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMinWidthBottom, TextBox_Leave);
			mMaxWidthTopGui.Init(cModarcData.MaxWidthTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMaxWidthTop, TextBox_Leave).ConnectUnitTypeLabel(lblMaxWidth);
			mMaxWidthBottomGui.Init(cModarcData.MaxWidthBottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMaxWidthBottom, TextBox_Leave);
			mL1TopGui.Init(cModarcData.L1Top, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL1Top, TextBox_Leave).ConnectUnitTypeLabel(lblL1);
			mL1BottomGui.Init(cModarcData.L1Bottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL1Bottom, TextBox_Leave);
			mL2TopGui.Init(cModarcData.L2Top, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL2Top).ConnectUnitTypeLabel(lblL2);
			mL2BottomGui.Init(cModarcData.L2Bottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL2Bottom);
			mL3TopGui.Init(cModarcData.L3Top, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL3Top, TextBox_Leave).ConnectUnitTypeLabel(lblL3);
			mL3BottomGui.Init(cModarcData.L3Bottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtL3Bottom, TextBox_Leave);
			mMinDistanceTopGui.Init(cModarcData.MinDistanceTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMinDistanceTop).ConnectUnitTypeLabel(lblMinDistance);
			mMinDistanceTopGui.ShowErrorsWhenDisabled = true;
			mMinDistanceBottomGui.Init(cModarcData.MinDistanceBottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMinDistanceBottom);
			mMinDistanceBottomGui.ShowErrorsWhenDisabled = true;
			mDcAreaTopGui.Init(cModarcData.DcAreaTop, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDcAreaTop).ConnectUnitTypeLabel(lblDcArea);
			mDcAreaBottomGui.Init(cModarcData.DcAreaBottom, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDcAreaBottom);
			mOutletWeirPicketingGui.Init(cModarcData.OutletWeirPicketing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtOutletWeirPicketing).ConnectUnitTypeLabel(lblOutletWeirLength);
			mClearanceLengthGui.Init(cModarcData.ClearanceBlanking, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtClearanceLength).ConnectUnitTypeLabel(lblClearanceLength);
			mFlowPathLengthAGui.Init(cModarcData.FlowPathLengthA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthA, TextBox_Leave).ConnectUnitTypeLabel(lblFlowPathLength);
			mActiveAreaAGui.Init(cModarcData.ActiveAreaA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaA, TextBox_Leave).ConnectUnitTypeLabel(lblActiveArea);
			mFlowPathLengthBGui.Init(cModarcData.FlowPathLengthB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthB, TextBox_Leave);
			mActiveAreaBGui.Init(cModarcData.ActiveAreaB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaB, TextBox_Leave);
			mFlowPathLengthCGui.Init(cModarcData.FlowPathLengthC, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtFlowPathLengthC, TextBox_Leave);
			mActiveAreaCGui.Init(cModarcData.ActiveAreaC, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtActiveAreaC, TextBox_Leave);
			cModarcData = null;
			TextBox_Leave(null, null);
		}

		private void TextBox_Leave(object aSender, EventArgs aE)
		{
			cmdOk.Enabled = mData.MandatoryDataOk();
		}

		private void cmdCancel_Click(object sender, EventArgs e)
		{
			mCancel.RawValue = true;
		}

		private void cmdOk_Click(object sender, EventArgs e)
		{
			cmdOk.Focus();
			mCancel.RawValue = false;
		}

		private void dlgModarcDesign_FormClosed(object sender, FormClosedEventArgs e)
		{
			mData = null;
			DisposeGuiElements();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void DisposeGuiElements()
		{
			ClassExtensions.DisposeIfNotNothing(mMinWidthTopGui);
			ClassExtensions.DisposeIfNotNothing(mMaxWidthTopGui);
			ClassExtensions.DisposeIfNotNothing(mL1TopGui);
			ClassExtensions.DisposeIfNotNothing(mL2TopGui);
			ClassExtensions.DisposeIfNotNothing(mL3TopGui);
			ClassExtensions.DisposeIfNotNothing(mMinDistanceTopGui);
			ClassExtensions.DisposeIfNotNothing(mDcAreaTopGui);
			ClassExtensions.DisposeIfNotNothing(mMinWidthBottomGui);
			ClassExtensions.DisposeIfNotNothing(mMaxWidthBottomGui);
			ClassExtensions.DisposeIfNotNothing(mL1BottomGui);
			ClassExtensions.DisposeIfNotNothing(mL2BottomGui);
			ClassExtensions.DisposeIfNotNothing(mL3BottomGui);
			ClassExtensions.DisposeIfNotNothing(mMinDistanceBottomGui);
			ClassExtensions.DisposeIfNotNothing(mDcAreaBottomGui);
			ClassExtensions.DisposeIfNotNothing(mOutletWeirPicketingGui);
			ClassExtensions.DisposeIfNotNothing(mClearanceLengthGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthAGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaAGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthBGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaBGui);
			ClassExtensions.DisposeIfNotNothing(mFlowPathLengthCGui);
			ClassExtensions.DisposeIfNotNothing(mActiveAreaCGui);
			mMinWidthTopGui = null;
			mMaxWidthTopGui = null;
			mL1TopGui = null;
			mL2TopGui = null;
			mL3TopGui = null;
			mMinDistanceTopGui = null;
			mDcAreaTopGui = null;
			mMinWidthBottomGui = null;
			mMaxWidthBottomGui = null;
			mL1BottomGui = null;
			mL2BottomGui = null;
			mL3BottomGui = null;
			mMinDistanceBottomGui = null;
			mDcAreaBottomGui = null;
			mOutletWeirPicketingGui = null;
			mClearanceLengthGui = null;
			mFlowPathLengthAGui = null;
			mActiveAreaAGui = null;
			mFlowPathLengthBGui = null;
			mActiveAreaBGui = null;
			mFlowPathLengthCGui = null;
			mActiveAreaCGui = null;
		}

		private void dlgModarcDesign_Shown(object sender, EventArgs e)
		{
			mMinDistanceBottomGui.DisplayErrorOrWarning();
			mMinDistanceTopGui.DisplayErrorOrWarning();
			mMinWidthTopGui.DisplayErrorOrWarning();
			mMaxWidthTopGui.DisplayErrorOrWarning();
			mL1TopGui.DisplayErrorOrWarning();
			mL2TopGui.DisplayErrorOrWarning();
			mL3TopGui.DisplayErrorOrWarning();
			mDcAreaTopGui.DisplayErrorOrWarning();
			mMinWidthBottomGui.DisplayErrorOrWarning();
			mMaxWidthBottomGui.DisplayErrorOrWarning();
			mL1BottomGui.DisplayErrorOrWarning();
			mL2BottomGui.DisplayErrorOrWarning();
			mL3BottomGui.DisplayErrorOrWarning();
			mDcAreaBottomGui.DisplayErrorOrWarning();
			mOutletWeirPicketingGui.DisplayErrorOrWarning();
			mClearanceLengthGui.DisplayErrorOrWarning();
			mFlowPathLengthAGui.DisplayErrorOrWarning();
			mActiveAreaAGui.DisplayErrorOrWarning();
			mFlowPathLengthBGui.DisplayErrorOrWarning();
			mActiveAreaBGui.DisplayErrorOrWarning();
			mFlowPathLengthCGui.DisplayErrorOrWarning();
			mActiveAreaCGui.DisplayErrorOrWarning();
		}
	}
}
