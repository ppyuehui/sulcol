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
	public class frmProjektInfo : Form
	{
		private IContainer components;

		[AccessedThroughProperty("optFinalDesign")]
		private RadioButton _optFinalDesign;

		[AccessedThroughProperty("optPreliminaryDesign")]
		private RadioButton _optPreliminaryDesign;

		[AccessedThroughProperty("fraDesign")]
		private GroupBox _fraDesign;

		[AccessedThroughProperty("txtColumnNumber")]
		private TextBox _txtColumnNumber;

		[AccessedThroughProperty("txtProjectNumber")]
		private TextBox _txtProjectNumber;

		[AccessedThroughProperty("txtCustomer")]
		private TextBox _txtCustomer;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("txtReference")]
		private TextBox _txtReference;

		[AccessedThroughProperty("txtRevision")]
		private TextBox _txtRevision;

		[AccessedThroughProperty("txtEngineer")]
		private TextBox _txtEngineer;

		[AccessedThroughProperty("txtService")]
		private TextBox _txtService;

		[AccessedThroughProperty("txtItem")]
		private TextBox _txtItem;

		[AccessedThroughProperty("txtDateRun")]
		private TextBox _txtDateRun;

		[AccessedThroughProperty("txtNotes")]
		private TextBox _txtNotes;

		[AccessedThroughProperty("lblColumnNumber")]
		private Label _lblColumnNumber;

		[AccessedThroughProperty("lblProjectNumber")]
		private Label _lblProjectNumber;

		[AccessedThroughProperty("lblCompany")]
		private Label _lblCompany;

		[AccessedThroughProperty("lblNotes")]
		private Label _lblNotes;

		[AccessedThroughProperty("lblDateRun")]
		private Label _lblDateRun;

		[AccessedThroughProperty("lblItem")]
		private Label _lblItem;

		[AccessedThroughProperty("lblService")]
		private Label _lblService;

		[AccessedThroughProperty("lblEngineer")]
		private Label _lblEngineer;

		[AccessedThroughProperty("lblRevision")]
		private Label _lblRevision;

		[AccessedThroughProperty("lblReference")]
		private Label _lblReference;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CProjektInfo mProjektInfo;

		public virtual RadioButton optFinalDesign
		{
			get
			{
				return _optFinalDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_optFinalDesign = value;
			}
		}

		public virtual RadioButton optPreliminaryDesign
		{
			get
			{
				return _optPreliminaryDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_optPreliminaryDesign = value;
			}
		}

		public virtual GroupBox fraDesign
		{
			get
			{
				return _fraDesign;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraDesign = value;
			}
		}

		public virtual TextBox txtColumnNumber
		{
			get
			{
				return _txtColumnNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = txtColumnNumber_KeyPress;
				if (_txtColumnNumber != null)
				{
					_txtColumnNumber.KeyPress -= value2;
				}
				_txtColumnNumber = value;
				if (_txtColumnNumber != null)
				{
					_txtColumnNumber.KeyPress += value2;
				}
			}
		}

		public virtual TextBox txtProjectNumber
		{
			get
			{
				return _txtProjectNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtProjectNumber = value;
			}
		}

		public virtual TextBox txtCustomer
		{
			get
			{
				return _txtCustomer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtCustomer = value;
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

		public virtual Button cmdOk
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

		public virtual TextBox txtReference
		{
			get
			{
				return _txtReference;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtReference = value;
			}
		}

		public virtual TextBox txtRevision
		{
			get
			{
				return _txtRevision;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = txtRevision_KeyPress;
				if (_txtRevision != null)
				{
					_txtRevision.KeyPress -= value2;
				}
				_txtRevision = value;
				if (_txtRevision != null)
				{
					_txtRevision.KeyPress += value2;
				}
			}
		}

		public virtual TextBox txtEngineer
		{
			get
			{
				return _txtEngineer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtEngineer = value;
			}
		}

		public virtual TextBox txtService
		{
			get
			{
				return _txtService;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtService = value;
			}
		}

		public virtual TextBox txtItem
		{
			get
			{
				return _txtItem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtItem = value;
			}
		}

		public virtual TextBox txtDateRun
		{
			get
			{
				return _txtDateRun;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDateRun = value;
			}
		}

		public virtual TextBox txtNotes
		{
			get
			{
				return _txtNotes;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtNotes = value;
			}
		}

		public virtual Label lblColumnNumber
		{
			get
			{
				return _lblColumnNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblColumnNumber = value;
			}
		}

		public virtual Label lblProjectNumber
		{
			get
			{
				return _lblProjectNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblProjectNumber = value;
			}
		}

		public virtual Label lblCompany
		{
			get
			{
				return _lblCompany;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblCompany = value;
			}
		}

		public virtual Label lblNotes
		{
			get
			{
				return _lblNotes;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblNotes = value;
			}
		}

		public virtual Label lblDateRun
		{
			get
			{
				return _lblDateRun;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDateRun = value;
			}
		}

		public virtual Label lblItem
		{
			get
			{
				return _lblItem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblItem = value;
			}
		}

		public virtual Label lblService
		{
			get
			{
				return _lblService;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblService = value;
			}
		}

		public virtual Label lblEngineer
		{
			get
			{
				return _lblEngineer;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblEngineer = value;
			}
		}

		public virtual Label lblRevision
		{
			get
			{
				return _lblRevision;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblRevision = value;
			}
		}

		public virtual Label lblReference
		{
			get
			{
				return _lblReference;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblReference = value;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmProjektInfo));
			this.fraDesign = new System.Windows.Forms.GroupBox();
			this.optFinalDesign = new System.Windows.Forms.RadioButton();
			this.optPreliminaryDesign = new System.Windows.Forms.RadioButton();
			this.txtColumnNumber = new System.Windows.Forms.TextBox();
			this.txtProjectNumber = new System.Windows.Forms.TextBox();
			this.txtCustomer = new System.Windows.Forms.TextBox();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOk = new System.Windows.Forms.Button();
			this.txtReference = new System.Windows.Forms.TextBox();
			this.txtRevision = new System.Windows.Forms.TextBox();
			this.txtEngineer = new System.Windows.Forms.TextBox();
			this.txtService = new System.Windows.Forms.TextBox();
			this.txtItem = new System.Windows.Forms.TextBox();
			this.txtDateRun = new System.Windows.Forms.TextBox();
			this.txtNotes = new System.Windows.Forms.TextBox();
			this.lblColumnNumber = new System.Windows.Forms.Label();
			this.lblProjectNumber = new System.Windows.Forms.Label();
			this.lblCompany = new System.Windows.Forms.Label();
			this.lblNotes = new System.Windows.Forms.Label();
			this.lblDateRun = new System.Windows.Forms.Label();
			this.lblItem = new System.Windows.Forms.Label();
			this.lblService = new System.Windows.Forms.Label();
			this.lblEngineer = new System.Windows.Forms.Label();
			this.lblRevision = new System.Windows.Forms.Label();
			this.lblReference = new System.Windows.Forms.Label();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraDesign.SuspendLayout();
			this.SuspendLayout();
			this.fraDesign.BackColor = System.Drawing.SystemColors.Control;
			this.fraDesign.Controls.Add(this.optFinalDesign);
			this.fraDesign.Controls.Add(this.optPreliminaryDesign);
			this.fraDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.fraDesign.Location = new System.Drawing.Point(8, 240));
			this.fraDesign.Name = "fraDesign";
			System.Windows.Forms.Padding padding2 = (this.fraDesign.Padding = new System.Windows.Forms.Padding(0));
			this.fraDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.fraDesign.Size = new System.Drawing.Size(113, 65));
			this.fraDesign.TabIndex = 22;
			this.fraDesign.TabStop = false;
			this.fraDesign.Text = "Design";
			this.optFinalDesign.BackColor = System.Drawing.SystemColors.Control;
			this.optFinalDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.optFinalDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optFinalDesign.Location = new System.Drawing.Point(16, 40));
			this.optFinalDesign.Name = "optFinalDesign";
			this.optFinalDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optFinalDesign.Size = new System.Drawing.Size(57, 17));
			this.optFinalDesign.TabIndex = 24;
			this.optFinalDesign.TabStop = true;
			this.optFinalDesign.Text = "Final";
			this.optFinalDesign.UseVisualStyleBackColor = false;
			this.optPreliminaryDesign.BackColor = System.Drawing.SystemColors.Control;
			this.optPreliminaryDesign.Cursor = System.Windows.Forms.Cursors.Default;
			this.optPreliminaryDesign.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optPreliminaryDesign.Location = new System.Drawing.Point(16, 16));
			this.optPreliminaryDesign.Name = "optPreliminaryDesign";
			this.optPreliminaryDesign.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optPreliminaryDesign.Size = new System.Drawing.Size(81, 17));
			this.optPreliminaryDesign.TabIndex = 23;
			this.optPreliminaryDesign.TabStop = true;
			this.optPreliminaryDesign.Text = "Preliminary";
			this.optPreliminaryDesign.UseVisualStyleBackColor = false;
			this.txtColumnNumber.AcceptsReturn = true;
			this.txtColumnNumber.BackColor = System.Drawing.SystemColors.Window;
			this.txtColumnNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtColumnNumber.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtColumnNumber.Location = new System.Drawing.Point(88, 80));
			this.txtColumnNumber.MaxLength = 2;
			this.txtColumnNumber.Name = "txtColumnNumber";
			this.txtColumnNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtColumnNumber.Size = new System.Drawing.Size(217, 20));
			this.txtColumnNumber.TabIndex = 3;
			this.txtProjectNumber.AcceptsReturn = true;
			this.txtProjectNumber.BackColor = System.Drawing.SystemColors.Window;
			this.txtProjectNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtProjectNumber.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtProjectNumber.Location = new System.Drawing.Point(88, 8));
			this.txtProjectNumber.MaxLength = 9;
			this.txtProjectNumber.Name = "txtProjectNumber";
			this.txtProjectNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtProjectNumber.Size = new System.Drawing.Size(217, 20));
			this.txtProjectNumber.TabIndex = 0;
			this.txtCustomer.AcceptsReturn = true;
			this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
			this.txtCustomer.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtCustomer.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtCustomer.Location = new System.Drawing.Point(88, 56));
			this.txtCustomer.MaxLength = 45;
			this.txtCustomer.Name = "txtCustomer";
			this.txtCustomer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtCustomer.Size = new System.Drawing.Size(217, 20));
			this.txtCustomer.TabIndex = 2;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(224, 264));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(82, 22));
			this.cmdCancel.TabIndex = 11;
			this.cmdCancel.Text = "&Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdOk.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(136, 264));
			this.cmdOk.Name = "cmdOk";
			this.cmdOk.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk.Size = new System.Drawing.Size(82, 22));
			this.cmdOk.TabIndex = 10;
			this.cmdOk.Text = "&OK";
			this.cmdOk.UseVisualStyleBackColor = false;
			this.txtReference.AcceptsReturn = true;
			this.txtReference.BackColor = System.Drawing.SystemColors.Window;
			this.txtReference.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtReference.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtReference.Location = new System.Drawing.Point(88, 32));
			this.txtReference.MaxLength = 45;
			this.txtReference.Name = "txtReference";
			this.txtReference.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtReference.Size = new System.Drawing.Size(217, 20));
			this.txtReference.TabIndex = 1;
			this.txtRevision.AcceptsReturn = true;
			this.txtRevision.BackColor = System.Drawing.SystemColors.Window;
			this.txtRevision.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtRevision.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtRevision.Location = new System.Drawing.Point(88, 240));
			this.txtRevision.MaxLength = 45;
			this.txtRevision.Name = "txtRevision";
			this.txtRevision.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtRevision.Size = new System.Drawing.Size(217, 20));
			this.txtRevision.TabIndex = 9;
			this.txtRevision.Visible = false;
			this.txtEngineer.AcceptsReturn = true;
			this.txtEngineer.BackColor = System.Drawing.SystemColors.Window;
			this.txtEngineer.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtEngineer.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtEngineer.Location = new System.Drawing.Point(88, 152));
			this.txtEngineer.MaxLength = 45;
			this.txtEngineer.Name = "txtEngineer";
			this.txtEngineer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtEngineer.Size = new System.Drawing.Size(217, 20));
			this.txtEngineer.TabIndex = 6;
			this.txtService.AcceptsReturn = true;
			this.txtService.BackColor = System.Drawing.SystemColors.Window;
			this.txtService.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtService.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtService.Location = new System.Drawing.Point(88, 128));
			this.txtService.MaxLength = 45;
			this.txtService.Name = "txtService";
			this.txtService.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtService.Size = new System.Drawing.Size(217, 20));
			this.txtService.TabIndex = 5;
			this.txtItem.AcceptsReturn = true;
			this.txtItem.BackColor = System.Drawing.SystemColors.Window;
			this.txtItem.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtItem.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtItem.Location = new System.Drawing.Point(88, 104));
			this.txtItem.MaxLength = 45;
			this.txtItem.Name = "txtItem";
			this.txtItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtItem.Size = new System.Drawing.Size(217, 20));
			this.txtItem.TabIndex = 4;
			this.txtDateRun.AcceptsReturn = true;
			this.txtDateRun.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDateRun.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDateRun.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDateRun.Location = new System.Drawing.Point(88, 176));
			this.txtDateRun.MaxLength = 45;
			this.txtDateRun.Name = "txtDateRun";
			this.txtDateRun.ReadOnly = true;
			this.txtDateRun.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDateRun.Size = new System.Drawing.Size(217, 20));
			this.txtDateRun.TabIndex = 7;
			this.txtDateRun.TabStop = false;
			this.txtNotes.AcceptsReturn = true;
			this.txtNotes.BackColor = System.Drawing.SystemColors.Window;
			this.txtNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNotes.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtNotes.Location = new System.Drawing.Point(88, 200));
			this.txtNotes.MaxLength = 100;
			this.txtNotes.Multiline = true;
			this.txtNotes.Name = "txtNotes";
			this.txtNotes.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtNotes.Size = new System.Drawing.Size(217, 33));
			this.txtNotes.TabIndex = 8;
			this.lblColumnNumber.BackColor = System.Drawing.SystemColors.Control;
			this.lblColumnNumber.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblColumnNumber.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblColumnNumber.Location = new System.Drawing.Point(8, 80));
			this.lblColumnNumber.Name = "lblColumnNumber";
			this.lblColumnNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblColumnNumber.Size = new System.Drawing.Size(73, 17));
			this.lblColumnNumber.TabIndex = 21;
			this.lblColumnNumber.Text = "Column Nr.:";
			this.lblProjectNumber.BackColor = System.Drawing.SystemColors.Control;
			this.lblProjectNumber.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblProjectNumber.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblProjectNumber.Location = new System.Drawing.Point(8, 8));
			this.lblProjectNumber.Name = "lblProjectNumber";
			this.lblProjectNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblProjectNumber.Size = new System.Drawing.Size(73, 17));
			this.lblProjectNumber.TabIndex = 20;
			this.lblProjectNumber.Text = "Project Nr.:";
			this.lblCompany.BackColor = System.Drawing.SystemColors.Control;
			this.lblCompany.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblCompany.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblCompany.Location = new System.Drawing.Point(8, 56));
			this.lblCompany.Name = "lblCompany";
			this.lblCompany.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblCompany.Size = new System.Drawing.Size(73, 17));
			this.lblCompany.TabIndex = 19;
			this.lblCompany.Text = "Company:";
			this.lblNotes.BackColor = System.Drawing.SystemColors.Control;
			this.lblNotes.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblNotes.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblNotes.Location = new System.Drawing.Point(8, 200));
			this.lblNotes.Name = "lblNotes";
			this.lblNotes.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblNotes.Size = new System.Drawing.Size(73, 17));
			this.lblNotes.TabIndex = 18;
			this.lblNotes.Text = "Notes:";
			this.lblDateRun.BackColor = System.Drawing.SystemColors.Control;
			this.lblDateRun.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDateRun.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDateRun.Location = new System.Drawing.Point(8, 176));
			this.lblDateRun.Name = "lblDateRun";
			this.lblDateRun.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDateRun.Size = new System.Drawing.Size(73, 17));
			this.lblDateRun.TabIndex = 17;
			this.lblDateRun.Text = "Date Run:";
			this.lblItem.BackColor = System.Drawing.SystemColors.Control;
			this.lblItem.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblItem.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblItem.Location = new System.Drawing.Point(8, 104));
			this.lblItem.Name = "lblItem";
			this.lblItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblItem.Size = new System.Drawing.Size(73, 17));
			this.lblItem.TabIndex = 16;
			this.lblItem.Text = "Item:";
			this.lblService.BackColor = System.Drawing.SystemColors.Control;
			this.lblService.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblService.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblService.Location = new System.Drawing.Point(8, 128));
			this.lblService.Name = "lblService";
			this.lblService.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblService.Size = new System.Drawing.Size(73, 17));
			this.lblService.TabIndex = 15;
			this.lblService.Text = "Service:";
			this.lblEngineer.BackColor = System.Drawing.SystemColors.Control;
			this.lblEngineer.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblEngineer.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblEngineer.Location = new System.Drawing.Point(8, 152));
			this.lblEngineer.Name = "lblEngineer";
			this.lblEngineer.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblEngineer.Size = new System.Drawing.Size(73, 17));
			this.lblEngineer.TabIndex = 14;
			this.lblEngineer.Text = "Engineer:";
			this.lblRevision.BackColor = System.Drawing.SystemColors.Control;
			this.lblRevision.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblRevision.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblRevision.Location = new System.Drawing.Point(8, 240));
			this.lblRevision.Name = "lblRevision";
			this.lblRevision.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblRevision.Size = new System.Drawing.Size(73, 17));
			this.lblRevision.TabIndex = 13;
			this.lblRevision.Text = "Revision:";
			this.lblRevision.Visible = false;
			this.lblReference.BackColor = System.Drawing.SystemColors.Control;
			this.lblReference.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblReference.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblReference.Location = new System.Drawing.Point(8, 32));
			this.lblReference.Name = "lblReference";
			this.lblReference.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblReference.Size = new System.Drawing.Size(73, 17));
			this.lblReference.TabIndex = 12;
			this.lblReference.Text = "Reference:";
			this.AcceptButton = this.cmdOk;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(312, 312));
			this.Controls.Add(this.fraDesign);
			this.Controls.Add(this.txtColumnNumber);
			this.Controls.Add(this.txtProjectNumber);
			this.Controls.Add(this.txtCustomer);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOk);
			this.Controls.Add(this.txtReference);
			this.Controls.Add(this.txtRevision);
			this.Controls.Add(this.txtEngineer);
			this.Controls.Add(this.txtService);
			this.Controls.Add(this.txtItem);
			this.Controls.Add(this.txtDateRun);
			this.Controls.Add(this.txtNotes);
			this.Controls.Add(this.lblColumnNumber);
			this.Controls.Add(this.lblProjectNumber);
			this.Controls.Add(this.lblCompany);
			this.Controls.Add(this.lblNotes);
			this.Controls.Add(this.lblDateRun);
			this.Controls.Add(this.lblItem);
			this.Controls.Add(this.lblService);
			this.Controls.Add(this.lblEngineer);
			this.Controls.Add(this.lblRevision);
			this.Controls.Add(this.lblReference);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Project Information");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmProjektInfo";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Projectinfo";
			this.fraDesign.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public void ShowDialogExpanded(CProjektInfo aProjektInfo)
		{
			mProjektInfo = aProjektInfo;
			DisplayData();
			ShowDialog();
			Close();
		}

		private void DisplayData()
		{
			txtEngineer.Text = mProjektInfo.EngineerName;
			txtItem.Text = mProjektInfo.Item;
			txtNotes.Text = mProjektInfo.Notes;
			txtReference.Text = mProjektInfo.Reference;
			txtProjectNumber.Text = mProjektInfo.ProjectNumber;
			txtColumnNumber.Text = mProjektInfo.ColumnNumber;
			txtRevision.Text = mProjektInfo.VersionNumber;
			txtService.Text = mProjektInfo.ServiceName;
			txtCustomer.Text = mProjektInfo.Customer;
			txtDateRun.Text = mProjektInfo.DateModified;
			optPreliminaryDesign.Checked = !mProjektInfo.FinalDesign;
			optFinalDesign.Checked = mProjektInfo.FinalDesign;
		}

		private bool ValidateInput()
		{
			return true;
		}

		private void RetrieveData()
		{
			CProjektInfo cProjektInfo = mProjektInfo;
			cProjektInfo.Reference = txtReference.Text;
			cProjektInfo.ProjectNumber = txtProjectNumber.Text;
			cProjektInfo.ColumnNumber = txtColumnNumber.Text;
			cProjektInfo.EngineerName = txtEngineer.Text;
			cProjektInfo.Item = txtItem.Text;
			cProjektInfo.Notes = txtNotes.Text;
			cProjektInfo.AppName = txtReference.Text;
			cProjektInfo.VersionNumber = txtRevision.Text;
			cProjektInfo.ServiceName = txtService.Text;
			cProjektInfo.DateModified = txtDateRun.Text;
			cProjektInfo.Customer = txtCustomer.Text;
			cProjektInfo.FinalDesign = optFinalDesign.Checked;
			cProjektInfo = null;
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Hide();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			if (ValidateInput())
			{
				RetrieveData();
				Hide();
			}
		}

		private void frmProjektInfo_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			mProjektInfo = null;
		}

		private void txtColumnNumber_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short aKeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			mdlSupport.FilterKeys(ref aKeyAscii, 5, txtColumnNumber);
			eventArgs.KeyChar = Strings.Chr(aKeyAscii);
			if (aKeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void txtRevision_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short aKeyAscii = checked((short)Strings.Asc(eventArgs.KeyChar));
			mdlSupport.FilterKeys(ref aKeyAscii, 6, txtRevision);
			eventArgs.KeyChar = Strings.Chr(aKeyAscii);
			if (aKeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		public frmProjektInfo()
		{
			base.FormClosed += frmProjektInfo_FormClosed;
			base.FormClosing += frmProjektInfo_FormClosing;
			InitializeComponent();
			lblProjectNumber.Visible = false;
			txtProjectNumber.Visible = false;
			lblColumnNumber.Visible = false;
			txtColumnNumber.Visible = false;
			lblNotes.Top = lblEngineer.Top;
			txtNotes.Top = txtEngineer.Top;
			lblDateRun.Top = lblService.Top;
			txtDateRun.Top = txtService.Top;
			lblEngineer.Top = lblItem.Top;
			txtEngineer.Top = txtItem.Top;
			lblService.Top = lblColumnNumber.Top;
			txtService.Top = txtColumnNumber.Top;
			lblItem.Top = lblCompany.Top;
			txtItem.Top = txtCustomer.Top;
			lblCompany.Top = lblReference.Top;
			txtCustomer.Top = txtReference.Top;
			lblReference.Top = lblProjectNumber.Top;
			txtReference.Top = txtProjectNumber.Top;
			txtRevision.Top = txtColumnNumber.Top;
			checked
			{
				fraDesign.Top = txtNotes.Top + txtNotes.Height;
				cmdOk.Top = txtNotes.Top + txtNotes.Height;
				cmdCancel.Top = cmdOk.Top;
				Height = cmdOk.Bottom + 40;
				fraDesign.Visible = false;
				HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			}
		}

		private void frmProjektInfo_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}
	}
}
