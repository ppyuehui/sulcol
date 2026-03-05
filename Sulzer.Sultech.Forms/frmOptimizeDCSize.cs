using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmOptimizeDCSize : Form
	{
		public delegate void DCSizeOptimizedEventHandler(CSection aSection);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdCalculate")]
		private Button _cmdCalculate;

		[AccessedThroughProperty("txtDCTopVelCenter")]
		private TextBox _txtDCTopVelCenter;

		[AccessedThroughProperty("optEqualBubblingArea")]
		private RadioButton _optEqualBubblingArea;

		[AccessedThroughProperty("optEqualFlowPathLength")]
		private RadioButton _optEqualFlowPathLength;

		[AccessedThroughProperty("txtDCRatio")]
		private TextBox _txtDCRatio;

		[AccessedThroughProperty("txtDCTopVelSide")]
		private TextBox _txtDCTopVelSide;

		[AccessedThroughProperty("txtDCSlopingSide")]
		private TextBox _txtDCSlopingSide;

		[AccessedThroughProperty("lblUnitCenterVelocity")]
		private Label _lblUnitCenterVelocity;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("lblSide")]
		private Label _lblSide;

		[AccessedThroughProperty("lblEqualBubblingArea")]
		private Label _lblEqualBubblingArea;

		[AccessedThroughProperty("lblEqualFlowPathLength")]
		private Label _lblEqualFlowPathLength;

		[AccessedThroughProperty("lblRatio")]
		private Label _lblRatio;

		[AccessedThroughProperty("lblUnitsTopVelocity")]
		private Label _lblUnitsTopVelocity;

		[AccessedThroughProperty("Label43")]
		private Label _Label43;

		[AccessedThroughProperty("Label42")]
		private Label _Label42;

		[AccessedThroughProperty("lblDCSide")]
		private Label _lblDCSide;

		[AccessedThroughProperty("Frame1")]
		private GroupBox _Frame1;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private float tmpNumberofPasses;

		private double Vol_dc;

		private double DIA;

		private double vel_dc;

		private double Side_Center_Partition;

		private double Liqrate;

		private double slopingside;

		private double sloping;

		private double pcnt;

		private double Rhol1;

		private short sweptback;

		private double sa;

		private double ss;

		private double sb;

		private float tol;

		private double cwt;

		private double swt;

		private double swb;

		private double cwb;

		private double owb;

		private double owt;

		private double odav;

		private double clt;

		private double clt_pic;

		private double olb_out_pic;

		private double olt_out_pic;

		private double dist;

		private double side;

		private double Area1;

		private double oc2;

		private double ocl;

		private double ocarea;

		private CUnitTypeModel mUnitTypeModel;

		private DCSizeOptimizedEventHandler DCSizeOptimizedEvent;

		private CSection mSection;

		private CTrayCase mTrayCase;

		private CValue mDCTopVelSideValue;

		private CValue mDCTopVelCenterValue;

		private bool mInitializing;

		private bool mClosing;

		public virtual Button cmdCalculate
		{
			get
			{
				return _cmdCalculate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCalculate_Click;
				if (_cmdCalculate != null)
				{
					_cmdCalculate.Click -= value2;
				}
				_cmdCalculate = value;
				if (_cmdCalculate != null)
				{
					_cmdCalculate.Click += value2;
				}
			}
		}

		public virtual TextBox txtDCTopVelCenter
		{
			get
			{
				return _txtDCTopVelCenter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtDCTopVelCenter_Leave;
				KeyEventHandler value3 = Textbox_KeyDown;
				KeyPressEventHandler value4 = Textbox_KeyPress;
				EventHandler value5 = Textbox_Enter;
				if (_txtDCTopVelCenter != null)
				{
					_txtDCTopVelCenter.Leave -= value2;
					_txtDCTopVelCenter.KeyDown -= value3;
					_txtDCTopVelCenter.KeyPress -= value4;
					_txtDCTopVelCenter.Enter -= value5;
				}
				_txtDCTopVelCenter = value;
				if (_txtDCTopVelCenter != null)
				{
					_txtDCTopVelCenter.Leave += value2;
					_txtDCTopVelCenter.KeyDown += value3;
					_txtDCTopVelCenter.KeyPress += value4;
					_txtDCTopVelCenter.Enter += value5;
				}
			}
		}

		public virtual RadioButton optEqualBubblingArea
		{
			get
			{
				return _optEqualBubblingArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optEqualBubblingArea_CheckedChanged;
				if (_optEqualBubblingArea != null)
				{
					_optEqualBubblingArea.CheckedChanged -= value2;
				}
				_optEqualBubblingArea = value;
				if (_optEqualBubblingArea != null)
				{
					_optEqualBubblingArea.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optEqualFlowPathLength
		{
			get
			{
				return _optEqualFlowPathLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optEqualFlowPathLength_CheckedChanged;
				if (_optEqualFlowPathLength != null)
				{
					_optEqualFlowPathLength.CheckedChanged -= value2;
				}
				_optEqualFlowPathLength = value;
				if (_optEqualFlowPathLength != null)
				{
					_optEqualFlowPathLength.CheckedChanged += value2;
				}
			}
		}

		public virtual TextBox txtDCRatio
		{
			get
			{
				return _txtDCRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtDCRatio_Leave;
				KeyEventHandler value3 = Textbox_KeyDown;
				KeyPressEventHandler value4 = Textbox_KeyPress;
				EventHandler value5 = Textbox_Enter;
				if (_txtDCRatio != null)
				{
					_txtDCRatio.Leave -= value2;
					_txtDCRatio.KeyDown -= value3;
					_txtDCRatio.KeyPress -= value4;
					_txtDCRatio.Enter -= value5;
				}
				_txtDCRatio = value;
				if (_txtDCRatio != null)
				{
					_txtDCRatio.Leave += value2;
					_txtDCRatio.KeyDown += value3;
					_txtDCRatio.KeyPress += value4;
					_txtDCRatio.Enter += value5;
				}
			}
		}

		public virtual TextBox txtDCTopVelSide
		{
			get
			{
				return _txtDCTopVelSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtDCTopVelSide_Leave;
				KeyEventHandler value3 = Textbox_KeyDown;
				KeyPressEventHandler value4 = Textbox_KeyPress;
				EventHandler value5 = Textbox_Enter;
				if (_txtDCTopVelSide != null)
				{
					_txtDCTopVelSide.Leave -= value2;
					_txtDCTopVelSide.KeyDown -= value3;
					_txtDCTopVelSide.KeyPress -= value4;
					_txtDCTopVelSide.Enter -= value5;
				}
				_txtDCTopVelSide = value;
				if (_txtDCTopVelSide != null)
				{
					_txtDCTopVelSide.Leave += value2;
					_txtDCTopVelSide.KeyDown += value3;
					_txtDCTopVelSide.KeyPress += value4;
					_txtDCTopVelSide.Enter += value5;
				}
			}
		}

		public virtual TextBox txtDCSlopingSide
		{
			get
			{
				return _txtDCSlopingSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtDCSlopingSide_Leave;
				KeyEventHandler value3 = Textbox_KeyDown;
				KeyPressEventHandler value4 = Textbox_KeyPress;
				EventHandler value5 = Textbox_Enter;
				if (_txtDCSlopingSide != null)
				{
					_txtDCSlopingSide.Leave -= value2;
					_txtDCSlopingSide.KeyDown -= value3;
					_txtDCSlopingSide.KeyPress -= value4;
					_txtDCSlopingSide.Enter -= value5;
				}
				_txtDCSlopingSide = value;
				if (_txtDCSlopingSide != null)
				{
					_txtDCSlopingSide.Leave += value2;
					_txtDCSlopingSide.KeyDown += value3;
					_txtDCSlopingSide.KeyPress += value4;
					_txtDCSlopingSide.Enter += value5;
				}
			}
		}

		public virtual Label lblUnitCenterVelocity
		{
			get
			{
				return _lblUnitCenterVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblUnitCenterVelocity = value;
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

		public virtual Label lblEqualBubblingArea
		{
			get
			{
				return _lblEqualBubblingArea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEqualBubblingArea = value;
			}
		}

		public virtual Label lblEqualFlowPathLength
		{
			get
			{
				return _lblEqualFlowPathLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEqualFlowPathLength = value;
			}
		}

		public virtual Label lblRatio
		{
			get
			{
				return _lblRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRatio = value;
			}
		}

		public virtual Label lblUnitsTopVelocity
		{
			get
			{
				return _lblUnitsTopVelocity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblUnitsTopVelocity = value;
			}
		}

		public virtual Label Label43
		{
			get
			{
				return _Label43;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label43 = value;
			}
		}

		public virtual Label Label42
		{
			get
			{
				return _Label42;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label42 = value;
			}
		}

		public virtual Label lblDCSide
		{
			get
			{
				return _lblDCSide;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDCSide = value;
			}
		}

		public virtual GroupBox Frame1
		{
			get
			{
				return _Frame1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame1 = value;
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

		public event DCSizeOptimizedEventHandler DCSizeOptimized
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				DCSizeOptimizedEvent = (DCSizeOptimizedEventHandler)Delegate.Combine(DCSizeOptimizedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				DCSizeOptimizedEvent = (DCSizeOptimizedEventHandler)Delegate.Remove(DCSizeOptimizedEvent, value);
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
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.txtDCTopVelCenter = new System.Windows.Forms.TextBox();
			this.txtDCRatio = new System.Windows.Forms.TextBox();
			this.txtDCTopVelSide = new System.Windows.Forms.TextBox();
			this.cmdCalculate = new System.Windows.Forms.Button();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.optEqualBubblingArea = new System.Windows.Forms.RadioButton();
			this.optEqualFlowPathLength = new System.Windows.Forms.RadioButton();
			this.txtDCSlopingSide = new System.Windows.Forms.TextBox();
			this.lblUnitCenterVelocity = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.lblSide = new System.Windows.Forms.Label();
			this.lblEqualBubblingArea = new System.Windows.Forms.Label();
			this.lblEqualFlowPathLength = new System.Windows.Forms.Label();
			this.lblRatio = new System.Windows.Forms.Label();
			this.lblUnitsTopVelocity = new System.Windows.Forms.Label();
			this.Label43 = new System.Windows.Forms.Label();
			this.Label42 = new System.Windows.Forms.Label();
			this.lblDCSide = new System.Windows.Forms.Label();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.Frame1.SuspendLayout();
			this.SuspendLayout();
			this.txtDCTopVelCenter.AcceptsReturn = true;
			this.txtDCTopVelCenter.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopVelCenter.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopVelCenter.Enabled = false;
			this.txtDCTopVelCenter.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtDCTopVelCenter.Location = new System.Drawing.Point(140, 40));
			this.txtDCTopVelCenter.MaxLength = 5;
			this.txtDCTopVelCenter.Name = "txtDCTopVelCenter";
			this.txtDCTopVelCenter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtDCTopVelCenter.Size = new System.Drawing.Size(44, 20));
			this.txtDCTopVelCenter.TabIndex = 6;
			this.txtDCTopVelCenter.Text = " ";
			this.ToolTip1.SetToolTip(this.txtDCTopVelCenter, "Area is based on the given maximum downcomer inlet velocity, ft/sec.");
			this.txtDCTopVelCenter.Visible = false;
			this.txtDCRatio.AcceptsReturn = true;
			this.txtDCRatio.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCRatio.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCRatio.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCRatio.Location = new System.Drawing.Point(142, 58));
			this.txtDCRatio.MaxLength = 5;
			this.txtDCRatio.Name = "txtDCRatio";
			this.txtDCRatio.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCRatio.Size = new System.Drawing.Size(44, 20));
			this.txtDCRatio.TabIndex = 9;
			this.txtDCRatio.Text = " ";
			this.ToolTip1.SetToolTip(this.txtDCRatio, "Enter the Downcomer Bottom area as a Percentage of the Top area.");
			this.txtDCTopVelSide.AcceptsReturn = true;
			this.txtDCTopVelSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCTopVelSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCTopVelSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCTopVelSide.Location = new System.Drawing.Point(140, 16));
			this.txtDCTopVelSide.MaxLength = 5;
			this.txtDCTopVelSide.Name = "txtDCTopVelSide";
			this.txtDCTopVelSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCTopVelSide.Size = new System.Drawing.Size(44, 20));
			this.txtDCTopVelSide.TabIndex = 3;
			this.txtDCTopVelSide.Text = " ";
			this.ToolTip1.SetToolTip(this.txtDCTopVelSide, "The area is based on the given maximum downcomer inlet velocity");
			this.cmdCalculate.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCalculate.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCalculate.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCalculate.Location = new System.Drawing.Point(152, 176));
			this.cmdCalculate.Name = "cmdCalculate";
			this.cmdCalculate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCalculate.Size = new System.Drawing.Size(86, 25));
			this.cmdCalculate.TabIndex = 18;
			this.cmdCalculate.Text = "Calculate";
			this.cmdCalculate.UseVisualStyleBackColor = false;
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.Controls.Add(this.txtDCTopVelCenter);
			this.Frame1.Controls.Add(this.optEqualBubblingArea);
			this.Frame1.Controls.Add(this.optEqualFlowPathLength);
			this.Frame1.Controls.Add(this.txtDCRatio);
			this.Frame1.Controls.Add(this.txtDCTopVelSide);
			this.Frame1.Controls.Add(this.txtDCSlopingSide);
			this.Frame1.Controls.Add(this.lblUnitCenterVelocity);
			this.Frame1.Controls.Add(this.Label2);
			this.Frame1.Controls.Add(this.Label1);
			this.Frame1.Controls.Add(this.lblSide);
			this.Frame1.Controls.Add(this.lblEqualBubblingArea);
			this.Frame1.Controls.Add(this.lblEqualFlowPathLength);
			this.Frame1.Controls.Add(this.lblRatio);
			this.Frame1.Controls.Add(this.lblUnitsTopVelocity);
			this.Frame1.Controls.Add(this.Label43);
			this.Frame1.Controls.Add(this.Label42);
			this.Frame1.Controls.Add(this.lblDCSide);
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(6, 0));
			this.Frame1.Name = "Frame1";
			System.Windows.Forms.Padding padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(233, 169));
			this.Frame1.TabIndex = 0;
			this.Frame1.TabStop = false;
			this.optEqualBubblingArea.BackColor = System.Drawing.SystemColors.Control;
			this.optEqualBubblingArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.optEqualBubblingArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optEqualBubblingArea.Location = new System.Drawing.Point(144, 144));
			this.optEqualBubblingArea.Name = "optEqualBubblingArea";
			this.optEqualBubblingArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optEqualBubblingArea.Size = new System.Drawing.Size(17, 17));
			this.optEqualBubblingArea.TabIndex = 17;
			this.optEqualBubblingArea.TabStop = true;
			this.optEqualBubblingArea.Text = "Equal Bubbling Area";
			this.optEqualBubblingArea.UseVisualStyleBackColor = false;
			this.optEqualFlowPathLength.BackColor = System.Drawing.SystemColors.Control;
			this.optEqualFlowPathLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.optEqualFlowPathLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optEqualFlowPathLength.Location = new System.Drawing.Point(144, 120));
			this.optEqualFlowPathLength.Name = "optEqualFlowPathLength";
			this.optEqualFlowPathLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optEqualFlowPathLength.Size = new System.Drawing.Size(17, 17));
			this.optEqualFlowPathLength.TabIndex = 15;
			this.optEqualFlowPathLength.TabStop = true;
			this.optEqualFlowPathLength.Text = "Equal Flow Path Length";
			this.optEqualFlowPathLength.UseVisualStyleBackColor = false;
			this.txtDCSlopingSide.AcceptsReturn = true;
			this.txtDCSlopingSide.BackColor = System.Drawing.SystemColors.Window;
			this.txtDCSlopingSide.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDCSlopingSide.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDCSlopingSide.Location = new System.Drawing.Point(140, 85));
			this.txtDCSlopingSide.MaxLength = 5;
			this.txtDCSlopingSide.Name = "txtDCSlopingSide";
			this.txtDCSlopingSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDCSlopingSide.Size = new System.Drawing.Size(44, 20));
			this.txtDCSlopingSide.TabIndex = 12;
			this.lblUnitCenterVelocity.AutoSize = true;
			this.lblUnitCenterVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.lblUnitCenterVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblUnitCenterVelocity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblUnitCenterVelocity.Location = new System.Drawing.Point(192, 42));
			this.lblUnitCenterVelocity.Name = "lblUnitCenterVelocity";
			this.lblUnitCenterVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblUnitCenterVelocity.Size = new System.Drawing.Size(38, 13));
			this.lblUnitCenterVelocity.TabIndex = 7;
			this.lblUnitCenterVelocity.Text = "Ft/sec";
			this.lblUnitCenterVelocity.Visible = false;
			this.Label2.AutoSize = true;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Label2.Location = new System.Drawing.Point(192, 88));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(21, 13));
			this.Label2.TabIndex = 13;
			this.Label2.Text = "[%]";
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(12, 32));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(65, 17));
			this.Label1.TabIndex = 5;
			this.Label1.Text = "Center/OffC.";
			this.Label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.Label1.Visible = false;
			this.lblSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSide.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblSide.Location = new System.Drawing.Point(99, 18));
			this.lblSide.Name = "lblSide";
			this.lblSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSide.Size = new System.Drawing.Size(36, 17));
			this.lblSide.TabIndex = 2;
			this.lblSide.Text = "Side";
			this.lblSide.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblSide.Visible = false;
			this.lblEqualBubblingArea.BackColor = System.Drawing.SystemColors.Control;
			this.lblEqualBubblingArea.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEqualBubblingArea.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblEqualBubblingArea.Location = new System.Drawing.Point(6, 146));
			this.lblEqualBubblingArea.Name = "lblEqualBubblingArea";
			this.lblEqualBubblingArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEqualBubblingArea.Size = new System.Drawing.Size(123, 14));
			this.lblEqualBubblingArea.TabIndex = 16;
			this.lblEqualBubblingArea.Text = "Equal Bubbling Area:";
			this.lblEqualFlowPathLength.AutoSize = true;
			this.lblEqualFlowPathLength.BackColor = System.Drawing.SystemColors.Control;
			this.lblEqualFlowPathLength.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEqualFlowPathLength.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblEqualFlowPathLength.Location = new System.Drawing.Point(6, 122));
			this.lblEqualFlowPathLength.Name = "lblEqualFlowPathLength";
			this.lblEqualFlowPathLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEqualFlowPathLength.Size = new System.Drawing.Size(123, 13));
			this.lblEqualFlowPathLength.TabIndex = 14;
			this.lblEqualFlowPathLength.Text = "Equal Flow Path Length:";
			this.lblRatio.AutoSize = true;
			this.lblRatio.BackColor = System.Drawing.SystemColors.Control;
			this.lblRatio.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRatio.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRatio.Location = new System.Drawing.Point(192, 56));
			this.lblRatio.Name = "lblRatio";
			this.lblRatio.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRatio.Size = new System.Drawing.Size(15, 13));
			this.lblRatio.TabIndex = 10;
			this.lblRatio.Text = "%";
			this.lblUnitsTopVelocity.AutoSize = true;
			this.lblUnitsTopVelocity.BackColor = System.Drawing.SystemColors.Control;
			this.lblUnitsTopVelocity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblUnitsTopVelocity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblUnitsTopVelocity.Location = new System.Drawing.Point(192, 18));
			this.lblUnitsTopVelocity.Name = "lblUnitsTopVelocity";
			this.lblUnitsTopVelocity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblUnitsTopVelocity.Size = new System.Drawing.Size(38, 13));
			this.lblUnitsTopVelocity.TabIndex = 4;
			this.lblUnitsTopVelocity.Text = "Ft/sec";
			this.Label43.BackColor = System.Drawing.SystemColors.Control;
			this.Label43.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label43.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label43.Location = new System.Drawing.Point(6, 18));
			this.Label43.Name = "Label43";
			this.Label43.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label43.Size = new System.Drawing.Size(75, 14));
			this.Label43.TabIndex = 1;
			this.Label43.Text = "D.C. Velocity:";
			this.Label42.BackColor = System.Drawing.SystemColors.Control;
			this.Label42.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label42.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label42.Location = new System.Drawing.Point(6, 49));
			this.Label42.Name = "Label42";
			this.Label42.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label42.Size = new System.Drawing.Size(107, 26));
			this.Label42.TabIndex = 8;
			this.Label42.Text = "D.C. Bottom Area/      D.C. Top Area: ";
			this.lblDCSide.BackColor = System.Drawing.SystemColors.Control;
			this.lblDCSide.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDCSide.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDCSide.Location = new System.Drawing.Point(6, 80));
			this.lblDCSide.Name = "lblDCSide";
			this.lblDCSide.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDCSide.Size = new System.Drawing.Size(134, 30));
			this.lblDCSide.TabIndex = 11;
			this.lblDCSide.Text = "Side D.C. Bottom Area / Side D.C. Top Area:";
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(244, 202));
			this.Controls.Add(this.cmdCalculate);
			this.Controls.Add(this.Frame1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 22));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmOptimizeDCSize";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Optimize D.C.";
			this.Frame1.ResumeLayout(false);
			this.Frame1.PerformLayout();
			this.ResumeLayout(false);
		}

		public frmOptimizeDCSize(CSection aSection, CTrayCase aTrayCase)
		{
			base.Deactivate += frmOptimizeDCSize_Deactivate;
			base.LostFocus += frmOptimizeDCSize_LostFocus;
			base.FormClosed += frmOptimizeDCSize_FormClosed;
			base.FormClosing += frmOptimizeDCSize_FormClosing;
			mInitializing = true;
			mClosing = false;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			InitForm();
			mSection = aSection;
			mTrayCase = aTrayCase;
			mDCTopVelSideValue.set_UnifiedValue(aForceThrough: false, aTrayCase.ResultElement.DCVelocity.ConstraintValueMax);
			mDCTopVelCenterValue.set_UnifiedValue(aForceThrough: false, mDCTopVelSideValue.get_UnifiedValue(aForceThrough: false));
			if (Operators.CompareString(mSection.TrayGeometryData.DowncomerDesign.RawValue, "Equal Bubbling Area", TextCompare: false) == 0)
			{
				optEqualBubblingArea.Checked = true;
			}
			else
			{
				optEqualFlowPathLength.Checked = true;
			}
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			checked
			{
				Top = (int)Math.Round((double)FormAccess.FormMain().Top + (double)FormAccess.FormMain().Height / 2.0 - (double)Height / 2.0);
				Left = (int)Math.Round((double)FormAccess.FormMain().Left + (double)FormAccess.FormMain().Width / 2.0 - (double)Width / 2.0);
				SetData();
				SetControlsVisibility();
				HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
				mInitializing = false;
			}
		}

		internal new void Show()
		{
			mInitializing = true;
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			SetControlsVisibility();
			base.Show();
			mInitializing = false;
		}

		private void SetData()
		{
			txtDCTopVelSide.Text = mDCTopVelSideValue.ValueAsString;
			txtDCTopVelCenter.Text = mDCTopVelCenterValue.ValueAsString;
			txtDCRatio.Text = Conversions.ToString(100.0);
			txtDCSlopingSide.Text = Conversions.ToString(100.0);
			lblUnitsTopVelocity.Text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCVelocity", new object[0], null, null, null), null, "Label", new object[0], null, null, null));
			lblUnitCenterVelocity.Text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DCVelocity", new object[0], null, null, null), null, "Label", new object[0], null, null, null));
			lblRatio.Text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(mSection.trayCases[1], null, "ResultElement", new object[0], null, null, null), null, "DistributionRatio", new object[0], null, null, null), null, "Label", new object[0], null, null, null));
			tmpNumberofPasses = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false);
		}

		private void SetControlsVisibility()
		{
			if (Operators.CompareString(mSection.TrayGeometryData.TrayType.RawValue, "VGMD", TextCompare: false) != 0)
			{
				if (checked((short)Math.Round(tmpNumberofPasses)) <= 3)
				{
					lblEqualBubblingArea.Visible = false;
					optEqualFlowPathLength.Visible = false;
					lblEqualFlowPathLength.Visible = false;
					optEqualBubblingArea.Visible = false;
					txtDCSlopingSide.Visible = false;
					lblDCSide.Visible = false;
					Label2.Visible = false;
				}
				else
				{
					lblEqualBubblingArea.Visible = true;
					optEqualFlowPathLength.Visible = true;
					optEqualFlowPathLength.Checked = true;
					lblEqualFlowPathLength.Visible = true;
					optEqualBubblingArea.Visible = true;
					optEqualBubblingArea.Checked = false;
					txtDCSlopingSide.Visible = true;
					lblDCSide.Visible = true;
				}
			}
		}

		private void InitForm()
		{
			mDCTopVelSideValue = ValueFactory.CreateVelocityValue(0.25, 0.0, 0.45, "#0.000", "#0.000", "D.C. Velocity__", "D.C. Velocity__");
			mDCTopVelCenterValue = ValueFactory.CreateVelocityValue(0.25, 0.0, 0.45, "#0.000", "#0.000", "D.C. Velocity__", "D.C. Velocity__");
		}

		private void frmOptimizeDCSize_Deactivate(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				Close();
			}
		}

		private void frmOptimizeDCSize_LostFocus(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				Close();
			}
		}

		private void frmOptimizeDCSize_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
			mSection = null;
		}

		private void cmdCalculate_Click(object eventSender, EventArgs eventArgs)
		{
			if (tmpNumberofPasses > 3f && Conversions.ToDouble(txtDCSlopingSide.Text) < Conversions.ToDouble(txtDCRatio.Text))
			{
				Interaction.MsgBox("Percentage of DC side sloping must be bigger or equal to DC sloping!", MsgBoxStyle.Information);
				mdlSupport.MarkAndFocus(txtDCSlopingSide);
			}
			else
			{
				CalculateOptimize();
				DCSizeOptimizedEvent?.Invoke(mSection);
			}
		}

		private void Textbox_Enter(object eventSender, EventArgs eventArgs)
		{
			mdlSupport.MarkAndFocus((Control)eventSender, aFocus: false);
		}

		private void Textbox_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short aKeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			mdlSupport.FilterKeys(ref aKeyAscii, 6, (TextBox)eventSender);
			eventArgs.KeyChar = Strings.Chr(aKeyAscii);
			if (aKeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void Textbox_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			short num;
			checked
			{
				num = (short)eventArgs.KeyCode;
				short num2 = (short)unchecked((int)eventArgs.KeyData / 65536);
			}
			if (num == 40 || num == 13)
			{
				SendKeys.Send("{TAB}");
			}
		}

		private void txtDCRatio_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				HandleLeaveEvent(txtDCRatio);
				pcnt = Conversions.ToDouble(txtDCRatio.Text);
				if (Strings.Len(txtDCRatio.Text) == 0)
				{
					pcnt = 0.0;
				}
				if ((pcnt <= 0.0) | (pcnt > 100.0))
				{
					txtDCRatio.Text = Conversions.ToString(100);
					pcnt = 100.0;
				}
				else if (pcnt <= 1.0)
				{
					pcnt *= 100.0;
					txtDCRatio.Text = Conversions.ToString(pcnt);
				}
			}
		}

		private void txtDCTopVelCenter_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				HandleLeaveEvent(txtDCTopVelCenter);
				Test_txtDCTopVelCenter();
			}
		}

		private void txtDCTopVelSide_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				HandleLeaveEvent(txtDCTopVelSide);
				Test_txtDCTopVelSide();
			}
		}

		private void txtDCSlopingSide_Leave(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !mClosing)
			{
				HandleLeaveEvent(txtDCSlopingSide);
				double num = Conversions.ToDouble(txtDCSlopingSide.Text);
				if (Strings.Len(txtDCSlopingSide.Text) == 0)
				{
					num = 0.0;
				}
				if (num <= 0.0 || num > 100.0)
				{
					txtDCSlopingSide.Text = Conversions.ToString(100);
					num = 100.0;
				}
				else if (num <= 1.0)
				{
					num *= 100.0;
					txtDCSlopingSide.Text = Conversions.ToString(num);
				}
			}
		}

		private void HandleLeaveEvent(TextBox aInputField)
		{
			if (!mdlSupport.IsReallyNumeric(aInputField.Text))
			{
				aInputField.Focus();
			}
		}

		private void optEqualBubblingArea_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				txtDCSlopingSide.Visible = false;
				lblDCSide.Visible = false;
				Label2.Visible = false;
			}
		}

		private void optEqualFlowPathLength_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				bool visible = mSection.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false) == 4;
				txtDCSlopingSide.Visible = visible;
				lblDCSide.Visible = visible;
				Label2.Visible = visible;
			}
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			SetData();
		}

		private void Test_txtDCTopVelCenter()
		{
			mDCTopVelCenterValue.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(txtDCTopVelSide.Text));
			txtDCTopVelSide.Focus();
		}

		private void Test_txtDCTopVelSide()
		{
			mDCTopVelSideValue.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(txtDCTopVelSide.Text));
			mdlCoreCorrelations.AD = (double)mTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0 * mTrayCase.fluidElement.FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) / (mTrayCase.fluidElement.RhoL.get_RawValue(mdlSulcolGlobals.UnitType.US) * 3600.0) / mDCTopVelSideValue.get_RawValue(mdlSulcolGlobals.UnitType.US);
			cmdCalculate.Enabled = true;
			if (mdlCoreCorrelations.AD > mSection.TrayGeometryData.TowerArea.get_RawValue(mdlSulcolGlobals.UnitType.US) * 0.35)
			{
				txtDCTopVelSide.ForeColor = ColorTranslator.FromOle(255);
				txtDCTopVelSide.Font = mdlSupport.ChangeFontstyleBold(txtDCTopVelSide.Font, aSetBold: true);
				cmdCalculate.Enabled = false;
			}
			else if (mdlCoreCorrelations.AD < 0.005 * mSection.TrayGeometryData.TowerArea.get_RawValue(mdlSulcolGlobals.UnitType.US))
			{
				txtDCTopVelSide.ForeColor = ColorTranslator.FromOle(8421376);
				txtDCTopVelSide.Font = mdlSupport.ChangeFontstyleBold(txtDCTopVelSide.Font, aSetBold: true);
				cmdCalculate.Enabled = false;
			}
			else
			{
				txtDCTopVelSide.ForeColor = ColorTranslator.FromOle(0);
				txtDCTopVelSide.Font = mdlSupport.ChangeFontstyleBold(txtDCTopVelSide.Font, aSetBold: false);
				cmdCalculate.Enabled = true;
			}
		}

		private void CalculateOptimize()
		{
			Liqrate = mTrayCase.fluidElement.FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) * (double)mTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			Rhol1 = mTrayCase.fluidElement.RhoL.get_RawValue(mdlSulcolGlobals.UnitType.US);
			mdlCoreCorrelations.AD = Liqrate / (Rhol1 * 3600.0) / mDCTopVelSideValue.get_RawValue(mdlSulcolGlobals.UnitType.US);
			mdlCoreCorrelations.diam = mSection.TrayGeometryData.Diameter.get_RawValue(mdlSulcolGlobals.UnitType.US);
			pcnt = Conversions.ToDouble(txtDCRatio.Text);
			sweptback = Conversions.ToShort(Interaction.IIf(mSection.TrayGeometryData.IsSweptBack, 1, 0));
			if (sweptback == 1)
			{
				ss = mSection.TrayGeometryData.SweptBackS.get_RawValue(mdlSulcolGlobals.UnitType.US);
				sa = mSection.TrayGeometryData.SweptBackA.get_RawValue(mdlSulcolGlobals.UnitType.US);
				sb = mSection.TrayGeometryData.SweptBackB.get_RawValue(mdlSulcolGlobals.UnitType.US);
			}
			CDowncomer cDowncomer = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide);
			CDowncomer cDowncomer2 = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter);
			CDowncomer cDowncomer3 = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter);
			float num = tmpNumberofPasses;
			checked
			{
				double BW = default(double);
				double Design_Weir_Length = default(double);
				if (num == 1f)
				{
					side = mdlCoreCorrelations.AD / (double)tmpNumberofPasses;
					sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
					side *= pcnt / 100.0;
					double value = mdlCoreCorrelations.diam / 2.0 - dist;
					sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
					double value2 = mdlCoreCorrelations.diam / 2.0 - dist;
					cDowncomer.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value2);
					cDowncomer.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value);
				}
				else if (num == 2f)
				{
					side = mdlCoreCorrelations.AD / (double)tmpNumberofPasses;
					sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
					side *= pcnt / 100.0;
					double value = mdlCoreCorrelations.diam / 2.0 - dist;
					sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
					double value2 = mdlCoreCorrelations.diam / 2.0 - dist;
					double num2 = mdlCoreCorrelations.AD / (double)tmpNumberofPasses;
					CENTERa(mdlCoreCorrelations.diam, num2, ref dist, ref BW);
					num2 *= pcnt / 100.0;
					double value3 = dist * 2.0;
					CENTERa(mdlCoreCorrelations.diam, num2, ref dist, ref BW);
					double value4 = dist * 2.0;
					cDowncomer.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value2);
					cDowncomer.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value);
					cDowncomer2.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value3);
					cDowncomer2.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value4);
				}
				else if (num == 3f)
				{
					mdlCoreCorrelations.AT = Math.PI * Math.Pow(mdlCoreCorrelations.diam / 2.0, 2.0) / 144.0;
					double num3 = mdlCoreCorrelations.AD / 3.0;
					double num4 = 2.0 * num3;
					double num5 = pcnt / 100.0 * mdlCoreCorrelations.AD;
					double num6 = (mdlCoreCorrelations.AT - mdlCoreCorrelations.AD - num5) / 3.0;
					double num7 = num6;
					double num8 = num6;
					short num9 = 1;
					double Design_Downcomer_Width = default(double);
					double Design_Downcomer_Width2 = default(double);
					double Design_Downcomer_Width3 = default(double);
					double Design_Weir_Length2 = default(double);
					double Design_Downcomer_Width4 = default(double);
					double Design_Weir_Length3 = default(double);
					double Design_Downcomer_Width5 = default(double);
					double Design_Weir_Length4 = default(double);
					double Design_Downcomer_Width6 = default(double);
					double Design_Weir_Length5 = default(double);
					double value5;
					do
					{
						double num10 = pcnt / 100.0 * num3;
						double num11 = pcnt / 100.0 * num4;
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width, num3, ref Design_Weir_Length);
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width2, num10, ref BW);
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width3, num10 + num7, ref Design_Weir_Length2);
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width4, num10 + num7 + num4, ref Design_Weir_Length3);
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width5, num3 + num6, ref Design_Weir_Length4);
						mdlCoreCorrelations.Dist_Weir(mdlCoreCorrelations.diam, ref Design_Downcomer_Width6, num3 + num6 + num11, ref Design_Weir_Length5);
						value5 = Design_Downcomer_Width3 + (Design_Downcomer_Width4 - Design_Downcomer_Width3) / 2.0;
						double num12 = Design_Weir_Length3 / (Design_Weir_Length + Design_Weir_Length3);
						double num13 = mdlCoreCorrelations.AD * (1.0 - 1.0 / (2.0 - num12));
						double num14 = Math.Abs(1.0 - num13 / num3);
						if (num14 < 1E-06)
						{
							break;
						}
						num3 *= Math.Pow(num13 / num3, 0.25);
						num4 = mdlCoreCorrelations.AD - num3;
						num9 = (short)(num9 + 1);
					}
					while (num9 <= 200);
					double value2 = Design_Downcomer_Width2;
					double value = Design_Downcomer_Width;
					double value6 = Design_Downcomer_Width4 - Design_Downcomer_Width3;
					double value7 = Design_Downcomer_Width6 - Design_Downcomer_Width5;
					cDowncomer.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value2);
					cDowncomer.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value);
					cDowncomer3.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value6);
					cDowncomer3.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value7);
					mSection.TrayGeometryData.OffCenterDistanceTop.set_RawValue(mdlSulcolGlobals.UnitType.US, value5);
				}
				else
				{
					if (num != 4f)
					{
						return;
					}
					if (optEqualBubblingArea.Checked)
					{
						side = mdlCoreCorrelations.AD / (double)tmpNumberofPasses;
						sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
						side *= pcnt / 100.0;
						double value = mdlCoreCorrelations.diam / 2.0 - dist;
						sidea(mdlCoreCorrelations.diam, side, ref dist, ref BW);
						double value2 = mdlCoreCorrelations.diam / 2.0 - dist;
						double num2 = mdlCoreCorrelations.AD / (double)tmpNumberofPasses;
						CENTERa(mdlCoreCorrelations.diam, num2, ref dist, ref BW);
						num2 *= pcnt / 100.0;
						double value3 = dist * 2.0;
						CENTERa(mdlCoreCorrelations.diam, num2, ref dist, ref BW);
						double value4 = dist * 2.0;
						short num15 = 0;
						ocl = (mdlCoreCorrelations.diam - 2.0 * value - value3) / 4.0 + value3 / 2.0;
						double value6 = default(double);
						double area = default(double);
						double area2 = default(double);
						double value7 = default(double);
						double area3 = default(double);
						double area4 = default(double);
						double a = default(double);
						short Sign = default(short);
						double num14;
						do
						{
							num15 = (short)(num15 + 1);
							if (num15 == 1)
							{
								oc2 = value3 / 2.0;
							}
							else
							{
								oc2 = value6 / 2.0;
							}
							ocarea = mdlCoreCorrelations.AD / (double)(tmpNumberofPasses / 2f);
							oCENTER(mdlCoreCorrelations.diam, ocarea, ocl, ref oc2, ref BW);
							value6 = oc2 * 2.0;
							mdlCoreCorrelations.area(mdlCoreCorrelations.diam, ocl + oc2, mdlCoreCorrelations.diam / 2.0 - value2, ref area, ref BW);
							mdlCoreCorrelations.area(mdlCoreCorrelations.diam, value4 / 2.0, ocl - oc2, ref area2, ref BW);
							ocarea = ocarea * pcnt / 100.0;
							if (num15 == 1)
							{
								oc2 *= pcnt / 100.0;
							}
							else
							{
								oc2 = value7 / 2.0;
							}
							oCENTER(mdlCoreCorrelations.diam, ocarea, ocl, ref oc2, ref BW);
							value7 = oc2 * 2.0;
							mdlCoreCorrelations.area(mdlCoreCorrelations.diam, ocl + oc2, mdlCoreCorrelations.diam / 2.0 - value, ref area3, ref BW);
							mdlCoreCorrelations.area(mdlCoreCorrelations.diam, value3 / 2.0, ocl - oc2, ref area4, ref BW);
							mdlCoreCorrelations.Area2(mdlCoreCorrelations.diam, mdlCoreCorrelations.diam / 2.0 - value, ref a, ref Sign, ref Design_Weir_Length, ref BW);
							num14 = Math.Abs(1.0 - area3 / area4 * (area / area2));
							if (num15 > 200)
							{
								break;
							}
							ocl *= Math.Pow(area3 / area4 * (area / area2), 0.15);
						}
						while (!(num14 < 1E-05));
						Design_Weir_Length *= 2.0;
						cDowncomer.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value2);
						cDowncomer.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value);
						cDowncomer2.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value3);
						cDowncomer2.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value4);
						cDowncomer3.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value6);
						cDowncomer3.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, value7);
						mSection.TrayGeometryData.OffCenterDistanceTop.set_RawValue(mdlSulcolGlobals.UnitType.US, value + mdlCoreCorrelations.diam / 2.0 - value - (ocl + value7 / 2.0) + value7 / 2.0);
						cDowncomer2.OutletWeirPicketing.set_RawValue(mdlSulcolGlobals.UnitType.US, Design_Weir_Length);
						cDowncomer3.OutletWeirPicketingOutboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
						cDowncomer3.ClearanceBlankingOutboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
						cDowncomer3.ClearanceBlankingInboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
						cDowncomer3.OutletWeirPicketingInboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
					}
					else
					{
						FindOptimum();
						cDowncomer.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, swb * 12.0);
						cDowncomer.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, swt * 12.0);
						cDowncomer2.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, cwt * 12.0);
						cDowncomer2.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, cwb * 12.0);
						cDowncomer3.TopWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, owt * 12.0);
						cDowncomer3.BottomWidth.set_RawValue(mdlSulcolGlobals.UnitType.US, owb * 12.0);
						mSection.TrayGeometryData.OffCenterDistanceTop.set_RawValue(mdlSulcolGlobals.UnitType.US, odav * 12.0);
						cDowncomer2.OutletWeirPicketing.set_RawValue(mdlSulcolGlobals.UnitType.US, 2.0 * clt_pic * 12.0);
						cDowncomer3.OutletWeirPicketingOutboard.set_RawValue(mdlSulcolGlobals.UnitType.US, olt_out_pic * 12.0);
						cDowncomer3.ClearanceBlankingOutboard.set_RawValue(mdlSulcolGlobals.UnitType.US, olb_out_pic * 12.0);
						cDowncomer3.ClearanceBlankingInboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
						cDowncomer3.OutletWeirPicketingInboard.set_RawValue(mdlSulcolGlobals.UnitType.US, 0.0);
					}
				}
			}
		}

		private void FindOptimum()
		{
			DIA = mdlCoreCorrelations.diam / 12.0;
			vel_dc = mDCTopVelSideValue.get_RawValue(mdlSulcolGlobals.UnitType.US);
			Vol_dc = Liqrate / Rhol1;
			sloping = Conversions.ToDouble(txtDCRatio.Text) / 100.0;
			slopingside = Conversions.ToDouble(txtDCSlopingSide.Text) / 100.0;
			if (sweptback == 1)
			{
				ss /= 12.0;
				sa /= 12.0;
				sb /= 12.0;
			}
			else
			{
				ss = 0.0;
				sa = 0.0;
				sb = 0.0;
			}
			Side_Center_Partition = 0.01;
			fourpasslayout();
			double num = Side_Center_Partition;
			double num2 = tol;
			Side_Center_Partition = 0.99;
			fourpasslayout();
			double num3 = Side_Center_Partition;
			do
			{
				double num4 = (Side_Center_Partition = (num + num3) / 2.0);
				fourpasslayout();
				double num5 = tol;
				if (Math.Abs(num5) < 0.0001)
				{
					Side_Center_Partition = num4;
					return;
				}
				if (num5 * num2 < 0.0)
				{
					num3 = num4;
				}
				else
				{
					num = num4;
					num2 = num5;
				}
				if ((clt_pic > clt) & (sweptback == 1))
				{
					Interaction.MsgBox("lower s-value");
					return;
				}
			}
			while (!(Math.Abs(num - num3) < 0.0001));
			Side_Center_Partition = num;
		}

		private void fourpasslayout()
		{
			double num = DIA / 2.0;
			double num2 = Vol_dc / vel_dc / 3600.0;
			double num3 = Side_Center_Partition / (1.0 + 2.0 * Side_Center_Partition) * num2;
			double num4 = invers(num3 / Math.Pow(num, 2.0));
			swt = num - num * Math.Cos(num4 / 2.0);
			double num5 = 2.0 * Math.Pow(Math.Pow(num, 2.0) - Math.Pow(num - swt, 2.0), 0.5);
			double num6 = num3 * slopingside;
			double num7 = invers(num6 / Math.Pow(num, 2.0));
			swb = num - num * Math.Cos(num7 / 2.0);
			double num8 = num - swt - ss;
			double num9 = 2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num8, 2.0));
			double num10 = 2.0 * Math.Atan(num9 / 2.0 / num8);
			double num11 = 0.5 * Math.Pow(num, 2.0) * (num10 - Math.Sin(num10) - (num4 - Math.Sin(num4))) - (num5 - 2.0 * sa + num9 - 2.0 * sb) / 2.0 * ss;
			double num12 = 1.0 / (1.0 + 2.0 * Side_Center_Partition) * num2;
			double num13 = invers(1.57075 - 0.5 * num12 / Math.Pow(num, 2.0));
			cwt = num * Math.Cos(num13 / 2.0) * 2.0;
			clt = 2.0 * Math.Pow(Math.Pow(num, 2.0) - Math.Pow(0.5 * cwt, 2.0), 0.5);
			double num14 = num12 * sloping;
			double num15 = invers(1.57075 - 0.5 * num14 / Math.Pow(num, 2.0));
			cwb = num * Math.Cos(num15 / 2.0) * 2.0;
			double num16 = (num - swb - 0.5 * cwb) / 2.0 + 0.5 * cwb;
			double num17 = (num - swt - 0.5 * cwt) / 2.0 + 0.5 * cwt;
			num16 = 0.5 * (num16 + num17);
			num17 = num16;
			double num18 = num2 / 2.0 * sloping;
			owb = num18 / (2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num16, 2.0)));
			double num19 = 2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num16 - owb / 2.0, 2.0));
			double num20 = 2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num16 + owb / 2.0, 2.0));
			double num21 = num16 + owb / 2.0;
			double num22 = num16 - owb / 2.0;
			double num23 = 2.0 * Math.Atan(num20 / 2.0 / num21);
			double num24 = 2.0 * Math.Atan(num19 / 2.0 / num22);
			double num25 = num2 / 2.0;
			owt = num25 / (2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num17, 2.0)));
			double num26 = 2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num17 - owt / 2.0, 2.0));
			double num27 = 2.0 * Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num17 + owt / 2.0, 2.0));
			double num28 = num17 + owt / 2.0;
			double num29 = num17 - owt / 2.0;
			double num30 = 2.0 * Math.Atan(num27 / 2.0 / num28);
			double num31 = 2.0 * Math.Atan(num26 / 2.0 / num29);
			double num32 = 0.5 * Math.Pow(num, 2.0) * (num23 - Math.Sin(num23) - (num4 - Math.Sin(num4)));
			if (sweptback == 1)
			{
				num32 -= num11;
			}
			double num33 = 0.5 * Math.Pow(num, 2.0) * (num13 - Math.Sin(num13) - (num24 - Math.Sin(num24)));
			double num34 = 0.5 * Math.Pow(num, 2.0) * (num30 - Math.Sin(num30) - (num7 - Math.Sin(num7)));
			double num35 = 0.5 * Math.Pow(num, 2.0) * (num15 - Math.Sin(num15) - (num31 - Math.Sin(num31)));
			double num36 = num32 + num33 + num34 + num35;
			double num37 = num32 / num36 * Vol_dc / num3;
			double num38 = 2.0 * num33 / num36 * Vol_dc / num12;
			tol = (float)(num37 - num38);
			olb_out_pic = num19 * num32 / num33;
			olt_out_pic = num26 * num32 / num33;
			double num39 = 0.0;
			double num40 = ((sweptback != 1) ? num5 : num9);
			clt_pic = num40 * num33 / num32;
			odav = num - (num17 + num16) / 2.0;
		}

		private double invers(double a)
		{
			if (a > Math.PI / 2.0)
			{
				return Math.PI / 2.0;
			}
			if (a < 0.0)
			{
				return 0.0;
			}
			double num = Math.PI / 4.0;
			short num2 = 1;
			checked
			{
				double b;
				do
				{
					double num3 = 0.5 * (num - Math.Sin(num));
					double num4 = 0.5 * (1.0 - Math.Cos(num));
					double num5 = (a - num3) / num4;
					b = num + num5;
					b = mdlSupport.Min(Math.PI, b);
					if (Math.Abs(b - num) < 0.0001)
					{
						break;
					}
					num = b;
					num2 = (short)unchecked(num2 + 1);
				}
				while (num2 <= 100);
				return b;
			}
		}

		private void CENTERa(double diam, double center, ref double dist, ref double BW)
		{
			double d = 0.0;
			dist = 5.0;
			short num = 0;
			double pdc = default(double);
			while (true)
			{
				mdlCoreCorrelations.area(diam, d, dist, ref Area1, ref pdc);
				num = checked((short)(num + 1));
				tol = (float)Math.Abs(1.0 - center / Area1);
				if ((double)tol < 1E-05 || num > 80)
				{
					break;
				}
				dist *= Math.Pow(center / Area1, 0.5);
			}
			BW = 0.3333333432674408 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(dist, 2.0));
		}

		private void oCENTER(double diam, double ocarea, double ocl, ref double oc2, ref double BW)
		{
			short num = 0;
			double d;
			double num2;
			double area = default(double);
			double pdc = default(double);
			while (true)
			{
				d = ocl - oc2;
				num2 = ocl + oc2;
				mdlCoreCorrelations.area(diam, d, num2, ref area, ref pdc);
				num = checked((short)(num + 1));
				tol = (float)Math.Abs(1.0 - ocarea / area);
				if ((double)tol < 0.0001 || num > 85)
				{
					break;
				}
				oc2 *= Math.Pow(ocarea / area, 0.5);
			}
			BW = 2.0 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(d, 2.0));
			if (diam / 2.0 > num2)
			{
				BW += 2.0 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(num2, 2.0));
			}
			BW /= 12.0;
		}

		private void sidea(double diam, double side, ref double dist, ref double BW)
		{
			double d = diam / 2.0;
			dist = diam / 4.0;
			short num = 0;
			double num2 = -0.05;
			double pdc = default(double);
			while (true)
			{
				mdlCoreCorrelations.area(diam, d, dist, ref Area1, ref pdc);
				num = checked((short)(num + 1));
				tol = (float)Math.Abs(1.0 - side / Area1);
				if ((double)tol < 1E-05 || num > 180)
				{
					break;
				}
				if (num == 60)
				{
					num2 /= 2.0;
				}
				if (num == 120)
				{
					num2 /= 2.0;
				}
				double num3 = dist;
				while (true)
				{
					dist = num3 * Math.Pow(side / Area1, num2);
					if (!(dist > diam / 2.0))
					{
						break;
					}
					num2 /= 2.0;
				}
			}
			BW = 0.1666666716337204 * Math.Sqrt(Math.Pow(diam / 2.0, 2.0) - Math.Pow(dist, 2.0));
		}

		private void frmOptimizeDCSize_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
			else
			{
				mClosing = true;
			}
		}
	}
}
