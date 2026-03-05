using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmPumparound : Form
	{
		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("lstWarnings")]
		private ListBox _lstWarnings;

		[AccessedThroughProperty("imgWarning")]
		private PictureBox _imgWarning;

		[AccessedThroughProperty("fraWarnings")]
		private Panel _fraWarnings;

		[AccessedThroughProperty("tmrLoadExisting")]
		private Timer _tmrLoadExisting;

		[AccessedThroughProperty("ctlPumparoundList")]
		private ctlControlList _ctlPumparoundList;

		[AccessedThroughProperty("cmdRemove")]
		private Button _cmdRemove;

		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		[AccessedThroughProperty("cmdAdd")]
		private Button _cmdAdd;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private bool mInitializing;

		public virtual ListBox lstWarnings
		{
			get
			{
				return _lstWarnings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = lstWarnings_MouseMove;
				if (_lstWarnings != null)
				{
					_lstWarnings.MouseMove -= value2;
				}
				_lstWarnings = value;
				if (_lstWarnings != null)
				{
					_lstWarnings.MouseMove += value2;
				}
			}
		}

		public virtual PictureBox imgWarning
		{
			get
			{
				return _imgWarning;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_imgWarning = value;
			}
		}

		public virtual Panel fraWarnings
		{
			get
			{
				return _fraWarnings;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraWarnings = value;
			}
		}

		public virtual Timer tmrLoadExisting
		{
			get
			{
				return _tmrLoadExisting;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = tmrLoadExisting_Tick;
				if (_tmrLoadExisting != null)
				{
					_tmrLoadExisting.Tick -= value2;
				}
				_tmrLoadExisting = value;
				if (_tmrLoadExisting != null)
				{
					_tmrLoadExisting.Tick += value2;
				}
			}
		}

		public virtual ctlControlList ctlPumparoundList
		{
			get
			{
				return _ctlPumparoundList;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlPumparoundList = value;
			}
		}

		public virtual Button cmdRemove
		{
			get
			{
				return _cmdRemove;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdRemove_Click;
				if (_cmdRemove != null)
				{
					_cmdRemove.Click -= value2;
				}
				_cmdRemove = value;
				if (_cmdRemove != null)
				{
					_cmdRemove.Click += value2;
				}
			}
		}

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

		public virtual Button cmdAdd
		{
			get
			{
				return _cmdAdd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAdd_Click;
				if (_cmdAdd != null)
				{
					_cmdAdd.Click -= value2;
				}
				_cmdAdd = value;
				if (_cmdAdd != null)
				{
					_cmdAdd.Click += value2;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmPumparound));
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.fraWarnings = new System.Windows.Forms.Panel();
			this.lstWarnings = new System.Windows.Forms.ListBox();
			this.imgWarning = new System.Windows.Forms.PictureBox();
			this.tmrLoadExisting = new System.Windows.Forms.Timer(this.components);
			this.cmdRemove = new System.Windows.Forms.Button();
			this.cmdClose = new System.Windows.Forms.Button();
			this.cmdAdd = new System.Windows.Forms.Button();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.ctlPumparoundList = new Sulzer.Sultech.Controls.ctlControlList();
			this.fraWarnings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.imgWarning).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.fraWarnings.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.fraWarnings.BackColor = System.Drawing.SystemColors.Control;
			this.fraWarnings.Controls.Add(this.lstWarnings);
			this.fraWarnings.Controls.Add(this.imgWarning);
			this.fraWarnings.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraWarnings.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.fraWarnings.Location = new System.Drawing.Point(0, 304));
			this.fraWarnings.Name = "fraWarnings";
			this.fraWarnings.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.fraWarnings.Size = new System.Drawing.Size(322, 49));
			this.fraWarnings.TabIndex = 6;
			this.fraWarnings.Text = "Frame1";
			this.fraWarnings.Visible = false;
			this.lstWarnings.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lstWarnings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lstWarnings.Cursor = System.Windows.Forms.Cursors.Default;
			this.lstWarnings.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lstWarnings.Location = new System.Drawing.Point(40, 0));
			this.lstWarnings.Name = "lstWarnings";
			this.lstWarnings.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lstWarnings.Size = new System.Drawing.Size(279, 41));
			this.lstWarnings.TabIndex = 7;
			this.imgWarning.Cursor = System.Windows.Forms.Cursors.Default;
			this.imgWarning.Image = (System.Drawing.Image)resources.GetObject("imgWarning.Image");
			point2 = (this.imgWarning.Location = new System.Drawing.Point(0, 0));
			this.imgWarning.Name = "imgWarning";
			size2 = (this.imgWarning.Size = new System.Drawing.Size(41, 41));
			this.imgWarning.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.imgWarning.TabIndex = 8;
			this.imgWarning.TabStop = false;
			this.tmrLoadExisting.Interval = 20;
			this.cmdRemove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdRemove.BackColor = System.Drawing.SystemColors.Control;
			this.cmdRemove.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdRemove.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdRemove.Location = new System.Drawing.Point(416, 314));
			this.cmdRemove.Name = "cmdRemove";
			this.cmdRemove.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdRemove.Size = new System.Drawing.Size(81, 25));
			this.cmdRemove.TabIndex = 1;
			this.cmdRemove.Text = "Remove";
			this.cmdRemove.UseVisualStyleBackColor = false;
			this.cmdClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdClose.BackColor = System.Drawing.SystemColors.Control;
			this.cmdClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdClose.Location = new System.Drawing.Point(504, 314));
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdClose.Size = new System.Drawing.Size(81, 25));
			this.cmdClose.TabIndex = 2;
			this.cmdClose.Text = "Close";
			this.cmdClose.UseVisualStyleBackColor = false;
			this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.cmdAdd.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAdd.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAdd.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAdd.Location = new System.Drawing.Point(328, 314));
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAdd.Size = new System.Drawing.Size(81, 25));
			this.cmdAdd.TabIndex = 0;
			this.cmdAdd.Text = "Add";
			this.cmdAdd.UseVisualStyleBackColor = false;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			this.ctlPumparoundList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.ctlPumparoundList.BackColor = System.Drawing.SystemColors.Control;
			this.HelpProvider.SetHelpKeyword(this.ctlPumparoundList, "");
			point2 = (this.ctlPumparoundList.Location = new System.Drawing.Point(0, -2));
			this.ctlPumparoundList.Name = "ctlPumparoundList";
			this.HelpProvider.SetShowHelp(this.ctlPumparoundList, true);
			size2 = (this.ctlPumparoundList.Size = new System.Drawing.Size(593, 300));
			this.ctlPumparoundList.TabIndex = 3;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(590, 350));
			this.Controls.Add(this.fraWarnings);
			this.Controls.Add(this.ctlPumparoundList);
			this.Controls.Add(this.cmdRemove);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdAdd);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(4, 23));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmPumparound";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Pumparounds";
			this.fraWarnings.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.imgWarning).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public frmPumparound()
		{
			base.FormClosing += frmPumparound_FormClosing;
			base.FormClosed += frmPumparound_FormClosed;
			base.Activated += frmPumparound_Activated;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			tmrLoadExisting.Enabled = true;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		private void cmdAdd_Click(object eventSender, EventArgs eventArgs)
		{
			AddNewPumparound();
		}

		private void AddNewPumparound()
		{
			string newKey = CProject.KeyProvider.GetNewKey("PA");
			CPumparound cPumparound = new CPumparound();
			cPumparound.Id = newKey;
			CPumparoundResult aPumparoundResult = new CPumparoundResult();
			aPumparoundResult.Id = newKey;
			mdlSulcolGlobals.gProject.Column.AddPumparound(cPumparound, ref aPumparoundResult);
			AddPumparound(cPumparound, aPumparoundResult);
			mdlPumparound.CalculateAllPumparounds();
		}

		private void AddPumparound(CPumparound aPumparound, CPumparoundResult aPumparoundResult)
		{
			ctlPumparound ctlPumparound = new ctlPumparound();
			ctlPumparound.Init(aPumparound, aPumparoundResult);
			short value = checked((short)(ctlPumparoundList.Count + 1));
			ctlPumparoundList.Add(ctlPumparound, aPumparound.Id);
			ctlPumparound.PumparoundNumber.set_RawValue(aForceThrough: false, value);
			ctlPumparound.PumparoundId = aPumparound.Id;
		}

		private void RemovePumparound()
		{
			SuspendLayout();
			if (ctlPumparoundList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("No Pumparound selected to delete!", MsgBoxStyle.Exclamation, MyProject.Application.Info.Title);
			}
			else
			{
				mdlSulcolGlobals.gProject.Column.RemovePumparound(((ctlPumparound)ctlPumparoundList.GetCurrentControl()).PumparoundId);
				ctlPumparoundList.Remove(((ctlPumparound)ctlPumparoundList.GetCurrentControl()).PumparoundId);
				RenumeratePumparounds();
			}
			ResumeLayout();
		}

		private void RenumeratePumparounds()
		{
			int num = 0;
			checked
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = ctlPumparoundList.ControlColl.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ctlPumparound ctlPumparound = (ctlPumparound)enumerator.Current;
						ctlPumparound.PumparoundNumber.set_RawValue(aForceThrough: false, (short)(num + 1));
						num++;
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
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			DoClose();
		}

		private void cmdRemove_Click(object eventSender, EventArgs eventArgs)
		{
			RemovePumparound();
		}

		private void frmPumparound_Activated(object eventSender, EventArgs eventArgs)
		{
			mdlPumparound.CalculateAllPumparounds();
		}

		private void AddExistingPumparounds()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.Pumparounds.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPumparound cPumparound = (CPumparound)enumerator.Current;
					AddPumparound(cPumparound, mdlSulcolGlobals.gProject.Column.GetPumparoundResult(cPumparound.Id));
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			mdlPumparound.CalculateAllPumparounds();
		}

		private void frmPumparound_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = eventArgs.Cancel;
			CloseReason closeReason = eventArgs.CloseReason;
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			if (closeReason == CloseReason.None)
			{
				cancel = true;
			}
			DoClose();
			eventArgs.Cancel = cancel;
		}

		private void DoClose()
		{
			Hide();
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
		}

		private void frmPumparound_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
		}

		private void tmrLoadExisting_Tick(object eventSender, EventArgs eventArgs)
		{
			tmrLoadExisting.Enabled = false;
			AddExistingPumparounds();
		}

		public void UpdateWarnings()
		{
			//Discarded unreachable code: IL_00cb
			if (mdlSulcolGlobals.Properties == null || !mdlSulcolGlobals.Properties.get_Prop("Calculate").IsChecked())
			{
				return;
			}
			fraWarnings.Visible = false;
			mdlSulcolGlobals.gProject.Column.ClearWarnings();
			CheckPumparoundWarnings();
			lstWarnings.Items.Clear();
			IEnumerator enumerator = default(IEnumerator);
			if (mdlSulcolGlobals.gProject.Column.Warnings.Count > 0)
			{
				try
				{
					enumerator = mdlSulcolGlobals.gProject.Column.Warnings.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CWarning cWarning = (CWarning)enumerator.Current;
						lstWarnings.Items.Add(cWarning.Message);
						fraWarnings.Visible = true;
					}
					return;
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			fraWarnings.Visible = false;
		}

		private void CheckPumparoundWarnings()
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.Column.PumparoundResults.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CPumparoundResult cPumparoundResult = (CPumparoundResult)enumerator.Current;
					if (cPumparoundResult.KReqPerKCalc.get_RawValue(mdlSulcolGlobals.UnitType.US) > 1.0)
					{
						mdlSulcolGlobals.gProject.Column.AddWarning(5001, "Heat transfer limitation, contact refinery expert");
					}
					if (cPumparoundResult.HeightTooSmall.RawValue)
					{
						mdlSulcolGlobals.gProject.Column.AddWarning(5002, "Bed height below minimum, contact refinery expert");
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

		private void lstWarnings_MouseMove(object eventSender, MouseEventArgs eventArgs)
		{
			ToolTip1.SetToolTip(lstWarnings, mdlSulcolGlobals.GetListItemText(lstWarnings, eventArgs.Y));
		}
	}
}
