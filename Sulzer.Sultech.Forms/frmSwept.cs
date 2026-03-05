using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.Output;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmSwept : Form
	{
		public delegate void ChangedEventHandler();

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		[AccessedThroughProperty("cmdSetDefaults")]
		private Button _cmdSetDefaults;

		[AccessedThroughProperty("cmdPrint")]
		private Button _cmdPrint;

		[AccessedThroughProperty("txtDBW")]
		private TextBox _txtDBW;

		[AccessedThroughProperty("txtRad")]
		private TextBox _txtRad;

		[AccessedThroughProperty("txtSweptA")]
		private TextBox _txtSweptA;

		[AccessedThroughProperty("txtSweptS")]
		private TextBox _txtSweptS;

		[AccessedThroughProperty("txtSweptB")]
		private TextBox _txtSweptB;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("lblDBW")]
		private Label _lblDBW;

		[AccessedThroughProperty("lblRad")]
		private Label _lblRad;

		[AccessedThroughProperty("lblSweptA")]
		private Label _lblSweptA;

		[AccessedThroughProperty("lblSweptS")]
		private Label _lblSweptS;

		[AccessedThroughProperty("lblSweptB")]
		private Label _lblSweptB;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("pctSwept")]
		private Panel _pctSwept;

		[AccessedThroughProperty("tmrDoDelayedCalculation")]
		private Timer _tmrDoDelayedCalculation;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private const string Title = "Swept Back Weir Dimensional Input for Geometry ";

		private CSection mSection;

		[AccessedThroughProperty("mDiameter")]
		private CValue _mDiameter;

		[AccessedThroughProperty("mTopWidth")]
		private CValue _mTopWidth;

		[AccessedThroughProperty("mSweptA")]
		private CValue _mSweptA;

		private CValue mRad;

		private CGUIValue mSweptAGui;

		private CGUIValue mSweptBGui;

		private CGUIValue mSweptSGui;

		private CGUIValue mRadGui;

		private CGUIValue mDBWGui;

		private IErrorHandlerStrategy mErrorHandler;

		private ChangedEventHandler ChangedEvent;

		public virtual Button cmdClose
		{
			get
			{
				return _cmdClose;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdClose_Click;
				if (_cmdClose != null)
				{
					_cmdClose.Click -= value2;
				}
				_cmdClose = value;
				if (_cmdClose != null)
				{
					_cmdClose.Click += value2;
				}
			}
		}

		public virtual Button cmdSetDefaults
		{
			get
			{
				return _cmdSetDefaults;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSetDefaults_Click;
				if (_cmdSetDefaults != null)
				{
					_cmdSetDefaults.Click -= value2;
				}
				_cmdSetDefaults = value;
				if (_cmdSetDefaults != null)
				{
					_cmdSetDefaults.Click += value2;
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

		public virtual TextBox txtDBW
		{
			get
			{
				return _txtDBW;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDBW = value;
			}
		}

		public virtual TextBox txtRad
		{
			get
			{
				return _txtRad;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtRad = value;
			}
		}

		public virtual TextBox txtSweptA
		{
			get
			{
				return _txtSweptA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSweptA = value;
			}
		}

		public virtual TextBox txtSweptS
		{
			get
			{
				return _txtSweptS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSweptS = value;
			}
		}

		public virtual TextBox txtSweptB
		{
			get
			{
				return _txtSweptB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtSweptB = value;
			}
		}

		public virtual Label Label4
		{
			get
			{
				return _Label4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label4 = value;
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

		public virtual Label lblDBW
		{
			get
			{
				return _lblDBW;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDBW = value;
			}
		}

		public virtual Label lblRad
		{
			get
			{
				return _lblRad;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRad = value;
			}
		}

		public virtual Label lblSweptA
		{
			get
			{
				return _lblSweptA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSweptA = value;
			}
		}

		public virtual Label lblSweptS
		{
			get
			{
				return _lblSweptS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSweptS = value;
			}
		}

		public virtual Label lblSweptB
		{
			get
			{
				return _lblSweptB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblSweptB = value;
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

		public virtual Panel pctSwept
		{
			get
			{
				return _pctSwept;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_pctSwept = value;
			}
		}

		internal virtual Timer tmrDoDelayedCalculation
		{
			get
			{
				return _tmrDoDelayedCalculation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = tmrDoDelayedCalculation_Tick;
				if (_tmrDoDelayedCalculation != null)
				{
					_tmrDoDelayedCalculation.Tick -= value2;
				}
				_tmrDoDelayedCalculation = value;
				if (_tmrDoDelayedCalculation != null)
				{
					_tmrDoDelayedCalculation.Tick += value2;
				}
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

		private virtual CValue mDiameter
		{
			get
			{
				return _mDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mDiameter_Changed;
				if (_mDiameter != null)
				{
					_mDiameter.Changed -= obj;
				}
				_mDiameter = value;
				if (_mDiameter != null)
				{
					_mDiameter.Changed += obj;
				}
			}
		}

		private virtual CValue mTopWidth
		{
			get
			{
				return _mTopWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mDiameter_Changed;
				if (_mTopWidth != null)
				{
					_mTopWidth.Changed -= obj;
				}
				_mTopWidth = value;
				if (_mTopWidth != null)
				{
					_mTopWidth.Changed += obj;
				}
			}
		}

		private virtual CValue mSweptA
		{
			get
			{
				return _mSweptA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = mSweptA_Changed;
				if (_mSweptA != null)
				{
					_mSweptA.Changed -= obj;
				}
				_mSweptA = value;
				if (_mSweptA != null)
				{
					_mSweptA.Changed += obj;
				}
			}
		}

		public CSection section
		{
			set
			{
				mSection = value;
				mDiameter = mSection.TrayGeometryData.Diameter;
				mTopWidth = mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth;
				mSweptA = mSection.TrayGeometryData.SweptBackA;
				Text = "Swept Back Weir Dimensional Input for Geometry " + mSection.TrayGeometryData.GeometryName;
				InitComponents();
			}
		}

		public event ChangedEventHandler Changed
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Combine(ChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChangedEvent = (ChangedEventHandler)Delegate.Remove(ChangedEvent, value);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmSwept));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdSetDefaults = new System.Windows.Forms.Button();
			this.cmdPrint = new System.Windows.Forms.Button();
			this.cmdClose = new System.Windows.Forms.Button();
			this.pctSwept = new System.Windows.Forms.Panel();
			this.txtDBW = new System.Windows.Forms.TextBox();
			this.txtRad = new System.Windows.Forms.TextBox();
			this.txtSweptA = new System.Windows.Forms.TextBox();
			this.txtSweptS = new System.Windows.Forms.TextBox();
			this.txtSweptB = new System.Windows.Forms.TextBox();
			this.Label4 = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.lblDBW = new System.Windows.Forms.Label();
			this.lblRad = new System.Windows.Forms.Label();
			this.lblSweptA = new System.Windows.Forms.Label();
			this.lblSweptS = new System.Windows.Forms.Label();
			this.lblSweptB = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.tmrDoDelayedCalculation = new System.Windows.Forms.Timer(this.components);
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.pctSwept.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdSetDefaults.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSetDefaults.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSetDefaults.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdSetDefaults.Location = new System.Drawing.Point(328, 304));
			this.cmdSetDefaults.Name = "cmdSetDefaults";
			this.cmdSetDefaults.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdSetDefaults.Size = new System.Drawing.Size(81, 25));
			this.cmdSetDefaults.TabIndex = 4;
			this.cmdSetDefaults.Text = "Set &Defaults";
			this.ToolTip1.SetToolTip(this.cmdSetDefaults, "Optimize for Tower Diameter");
			this.cmdSetDefaults.UseVisualStyleBackColor = false;
			this.cmdPrint.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPrint.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPrint.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPrint.Location = new System.Drawing.Point(416, 304));
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPrint.Size = new System.Drawing.Size(81, 25));
			this.cmdPrint.TabIndex = 3;
			this.cmdPrint.Text = "&Print";
			this.ToolTip1.SetToolTip(this.cmdPrint, "Optimize for Tower Diameter");
			this.cmdPrint.UseVisualStyleBackColor = false;
			this.cmdClose.BackColor = System.Drawing.SystemColors.Control;
			this.cmdClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdClose.Location = new System.Drawing.Point(504, 304));
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdClose.Size = new System.Drawing.Size(81, 25));
			this.cmdClose.TabIndex = 17;
			this.cmdClose.Text = "&Ok";
			this.cmdClose.UseVisualStyleBackColor = false;
			this.pctSwept.BackColor = System.Drawing.SystemColors.Control;
			this.pctSwept.BackgroundImage = (System.Drawing.Image)resources.GetObject("pctSwept.BackgroundImage");
			this.pctSwept.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.pctSwept.Controls.Add(this.txtDBW);
			this.pctSwept.Controls.Add(this.txtRad);
			this.pctSwept.Controls.Add(this.txtSweptA);
			this.pctSwept.Controls.Add(this.txtSweptS);
			this.pctSwept.Controls.Add(this.txtSweptB);
			this.pctSwept.Controls.Add(this.Label4);
			this.pctSwept.Controls.Add(this.Label3);
			this.pctSwept.Controls.Add(this.Label1);
			this.pctSwept.Controls.Add(this.lblDBW);
			this.pctSwept.Controls.Add(this.lblRad);
			this.pctSwept.Controls.Add(this.lblSweptA);
			this.pctSwept.Controls.Add(this.lblSweptS);
			this.pctSwept.Controls.Add(this.lblSweptB);
			this.pctSwept.Controls.Add(this.Label2);
			this.pctSwept.Cursor = System.Windows.Forms.Cursors.Default;
			this.pctSwept.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.pctSwept.Location = new System.Drawing.Point(-1, 0));
			this.pctSwept.Name = "pctSwept";
			this.pctSwept.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.pctSwept.Size = new System.Drawing.Size(590, 300));
			this.pctSwept.TabIndex = 7;
			this.txtDBW.AcceptsReturn = true;
			this.txtDBW.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDBW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDBW.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDBW.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDBW.Location = new System.Drawing.Point(229, 222));
			this.txtDBW.MaxLength = 0;
			this.txtDBW.Name = "txtDBW";
			this.txtDBW.ReadOnly = true;
			this.txtDBW.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDBW.Size = new System.Drawing.Size(52, 20));
			this.txtDBW.TabIndex = 6;
			this.txtDBW.TabStop = false;
			this.txtRad.AcceptsReturn = true;
			this.txtRad.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtRad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRad.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRad.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRad.Location = new System.Drawing.Point(234, 116));
			this.txtRad.MaxLength = 0;
			this.txtRad.Name = "txtRad";
			this.txtRad.ReadOnly = true;
			this.txtRad.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRad.Size = new System.Drawing.Size(52, 20));
			this.txtRad.TabIndex = 5;
			this.txtRad.TabStop = false;
			this.txtSweptA.AcceptsReturn = true;
			this.txtSweptA.BackColor = System.Drawing.SystemColors.Window;
			this.txtSweptA.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSweptA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSweptA.Location = new System.Drawing.Point(424, 248));
			this.txtSweptA.MaxLength = 0;
			this.txtSweptA.Name = "txtSweptA";
			this.txtSweptA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSweptA.Size = new System.Drawing.Size(52, 20));
			this.txtSweptA.TabIndex = 2;
			this.txtSweptS.AcceptsReturn = true;
			this.txtSweptS.BackColor = System.Drawing.SystemColors.Window;
			this.txtSweptS.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSweptS.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSweptS.Location = new System.Drawing.Point(488, 162));
			this.txtSweptS.MaxLength = 0;
			this.txtSweptS.Name = "txtSweptS";
			this.txtSweptS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSweptS.Size = new System.Drawing.Size(52, 20));
			this.txtSweptS.TabIndex = 1;
			this.txtSweptB.AcceptsReturn = true;
			this.txtSweptB.BackColor = System.Drawing.SystemColors.Window;
			this.txtSweptB.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSweptB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSweptB.Location = new System.Drawing.Point(402, 82));
			this.txtSweptB.MaxLength = 0;
			this.txtSweptB.Name = "txtSweptB";
			this.txtSweptB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSweptB.Size = new System.Drawing.Size(52, 20));
			this.txtSweptB.TabIndex = 0;
			this.Label4.BackColor = System.Drawing.Color.Transparent;
			this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label4.Location = new System.Drawing.Point(467, 165));
			this.Label4.Name = "Label4";
			this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label4.Size = new System.Drawing.Size(9, 16));
			this.Label4.TabIndex = 16;
			this.Label4.Text = "S";
			this.Label3.BackColor = System.Drawing.Color.Transparent;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label3.Location = new System.Drawing.Point(379, 85));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(17, 18));
			this.Label3.TabIndex = 15;
			this.Label3.Text = "B";
			this.Label1.BackColor = System.Drawing.Color.Transparent;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(399, 251));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(17, 18));
			this.Label1.TabIndex = 14;
			this.Label1.Text = "A";
			this.lblDBW.AutoSize = true;
			this.lblDBW.BackColor = System.Drawing.Color.Transparent;
			this.lblDBW.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDBW.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDBW.Location = new System.Drawing.Point(299, 224));
			this.lblDBW.Name = "lblDBW";
			this.lblDBW.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDBW.Size = new System.Drawing.Size(22, 13));
			this.lblDBW.TabIndex = 13;
			this.lblDBW.Text = "[...]";
			this.lblRad.AutoSize = true;
			this.lblRad.BackColor = System.Drawing.Color.Transparent;
			this.lblRad.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRad.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblRad.Location = new System.Drawing.Point(292, 118));
			this.lblRad.Name = "lblRad";
			this.lblRad.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRad.Size = new System.Drawing.Size(22, 13));
			this.lblRad.TabIndex = 12;
			this.lblRad.Text = "[...]";
			this.lblSweptA.AutoSize = true;
			this.lblSweptA.BackColor = System.Drawing.Color.Transparent;
			this.lblSweptA.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSweptA.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSweptA.Location = new System.Drawing.Point(482, 251));
			this.lblSweptA.Name = "lblSweptA";
			this.lblSweptA.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSweptA.Size = new System.Drawing.Size(22, 13));
			this.lblSweptA.TabIndex = 11;
			this.lblSweptA.Text = "[...]";
			this.lblSweptS.AutoSize = true;
			this.lblSweptS.BackColor = System.Drawing.Color.Transparent;
			this.lblSweptS.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSweptS.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSweptS.Location = new System.Drawing.Point(546, 165));
			this.lblSweptS.Name = "lblSweptS";
			this.lblSweptS.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSweptS.Size = new System.Drawing.Size(22, 13));
			this.lblSweptS.TabIndex = 10;
			this.lblSweptS.Text = "[...]";
			this.lblSweptB.AutoSize = true;
			this.lblSweptB.BackColor = System.Drawing.Color.Transparent;
			this.lblSweptB.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblSweptB.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblSweptB.Location = new System.Drawing.Point(474, 85));
			this.lblSweptB.Name = "lblSweptB";
			this.lblSweptB.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblSweptB.Size = new System.Drawing.Size(22, 13));
			this.lblSweptB.TabIndex = 9;
			this.lblSweptB.Text = "[...]";
			this.Label2.BackColor = System.Drawing.Color.Transparent;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label2.Location = new System.Drawing.Point(92, 224));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(122, 19));
			this.Label2.TabIndex = 8;
			this.Label2.Text = "Downcomer Top Width:";
			this.tmrDoDelayedCalculation.Interval = 2;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(590, 333));
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdSetDefaults);
			this.Controls.Add(this.cmdPrint);
			this.Controls.Add(this.pctSwept);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.HelpProvider.SetHelpKeyword(this, "Tray Geometry");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.KeyPreview = true;
			point2 = (this.Location = new System.Drawing.Point(2, 18));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmSwept";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Swept Back Weir Dimensional Input for Geometry ";
			this.pctSwept.ResumeLayout(false);
			this.pctSwept.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Hide();
		}

		private void cmdSetDefaults_Click(object eventSender, EventArgs eventArgs)
		{
			mSection.TrayGeometryData.SetDefaultsForSweptBackWeir();
			DoDelayedCalculation();
			mErrorHandler.ResetErrors(new Control[3] { txtSweptA, txtSweptB, txtSweptS });
		}

		private void DoCalculation()
		{
			mdlSulcolGlobals.Calculate(mSection);
			ChangedEvent?.Invoke();
		}

		private void DoDelayedCalculation()
		{
			tmrDoDelayedCalculation.Enabled = true;
		}

		private void InitComponents()
		{
			DisposeGuiValues();
			mRad = ValueFactory.CreateLengthValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "#0");
			mSweptAGui = new CGUIValue();
			mSweptAGui.Init(mSection.TrayGeometryData.SweptBackA, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSweptA, txtSweptA_Leave).ConnectUnitTypeLabel(lblSweptA);
			mSweptBGui = new CGUIValue();
			mSweptBGui.Init(mSection.TrayGeometryData.SweptBackB, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSweptB, txtSweptB_Leave).ConnectUnitTypeLabel(lblSweptB);
			mSweptSGui = new CGUIValue();
			mSweptSGui.Init(mSection.TrayGeometryData.SweptBackS, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtSweptS, txtSweptS_Leave).ConnectUnitTypeLabel(lblSweptS);
			CalculateRad();
			mRadGui = new CGUIValue();
			mRadGui.Init(mRad, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtRad).ConnectUnitTypeLabel(lblRad);
			mDBWGui = new CGUIValue();
			mDBWGui.Init(mSection.TrayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtDBW).ConnectUnitTypeLabel(lblDBW);
			SetSweptBConstraint();
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mSweptAGui);
			mSweptAGui = null;
			ClassExtensions.DisposeIfNotNothing(mSweptBGui);
			mSweptBGui = null;
			ClassExtensions.DisposeIfNotNothing(mSweptSGui);
			mSweptSGui = null;
			ClassExtensions.DisposeIfNotNothing(mRadGui);
			mRadGui = null;
			ClassExtensions.DisposeIfNotNothing(mDBWGui);
			mDBWGui = null;
		}

		private void CalculateRad()
		{
			CTrayGeometry trayGeometryData = mSection.TrayGeometryData;
			mRad.set_RawValue(mdlSulcolGlobals.UnitType.US, mDiameter.get_RawValue(mdlSulcolGlobals.UnitType.US) / 2.0 - trayGeometryData.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.get_RawValue(mdlSulcolGlobals.UnitType.US));
			trayGeometryData = null;
		}

		private void cmdPrint_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
				return;
			}
			try
			{
				CSweptDiagram cSweptDiagram = new CSweptDiagram();
				cSweptDiagram.Section = mSection;
				cSweptDiagram.Picture = pctSwept.BackgroundImage;
				FormAccess.FormExportRTF().Visible = false;
				FormAccess.FormExportRTF().PrintSheet(cSweptDiagram);
				CFormsFactory.Instance.Remove("frmExportRTF");
			}
			finally
			{
				Cursor.Current = Cursors.Default;
			}
		}

		private void frmSwept_Disposed(object sender, EventArgs e)
		{
			DisposeGuiValues();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			mSection = null;
			mDiameter = null;
			mTopWidth = null;
			mSweptA = null;
			mRad = null;
		}

		private void frmSwept_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
		}

		private void mDiameter_Changed(object aSender, EventArgs aArgs)
		{
			CalculateRad();
		}

		private void mSweptA_Changed(object aSender, EventArgs aArgs)
		{
			SetSweptBConstraint();
		}

		private void SetSweptBConstraint()
		{
		}

		private void txtSweptA_Leave(object eventSender, EventArgs eventArgs)
		{
			DoDelayedCalculation();
		}

		private void txtSweptB_Leave(object eventSender, EventArgs eventArgs)
		{
			DoDelayedCalculation();
		}

		private void txtSweptS_Leave(object eventSender, EventArgs eventArgs)
		{
			DoDelayedCalculation();
		}

		public frmSwept()
		{
			base.Disposed += frmSwept_Disposed;
			base.FormClosing += frmSwept_FormClosing;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		internal new void Show()
		{
			base.Show();
		}

		private void tmrDoDelayedCalculation_Tick(object sender, EventArgs e)
		{
			tmrDoDelayedCalculation.Enabled = false;
			DoCalculation();
		}
	}
}
