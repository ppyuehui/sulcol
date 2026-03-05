using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlMultiplierLblAbove : UserControl
	{
		public delegate void ChangedEventHandler(object Sender, EventArgs e);

		public delegate void MaxButtonClickEventHandler(object Sender, EventArgs e);

		public delegate void MinButtonClickEventHandler(object Sender, EventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdBtnMin")]
		private Button _cmdBtnMin;

		[AccessedThroughProperty("cmdBtnMax")]
		private Button _cmdBtnMax;

		[AccessedThroughProperty("chkLinked")]
		private CheckBox _chkLinked;

		[AccessedThroughProperty("lblLiquid")]
		private Label _lblLiquid;

		[AccessedThroughProperty("lblGas")]
		private Label _lblGas;

		[AccessedThroughProperty("lblMin")]
		private Label _lblMin;

		[AccessedThroughProperty("lblMax")]
		private Label _lblMax;

		[AccessedThroughProperty("nudCapacityGasMax")]
		private NumericUpDown _nudCapacityGasMax;

		[AccessedThroughProperty("nudCapacityLiquidMax")]
		private NumericUpDown _nudCapacityLiquidMax;

		[AccessedThroughProperty("nudCapacityGasMin")]
		private NumericUpDown _nudCapacityGasMin;

		[AccessedThroughProperty("nudCapacityLiquidMin")]
		private NumericUpDown _nudCapacityLiquidMin;

		private CFlowMultiplier mFlowMultiplier;

		private bool mIsInitializing;

		private bool mInitializing;

		private ChangedEventHandler ChangedEvent;

		private MaxButtonClickEventHandler MaxButtonClickEvent;

		private MinButtonClickEventHandler MinButtonClickEvent;

		internal virtual Button cmdBtnMin
		{
			get
			{
				return _cmdBtnMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdBtnMin_Click;
				if (_cmdBtnMin != null)
				{
					_cmdBtnMin.Click -= value2;
				}
				_cmdBtnMin = value;
				if (_cmdBtnMin != null)
				{
					_cmdBtnMin.Click += value2;
				}
			}
		}

		internal virtual Button cmdBtnMax
		{
			get
			{
				return _cmdBtnMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdBtnMax_Click;
				if (_cmdBtnMax != null)
				{
					_cmdBtnMax.Click -= value2;
				}
				_cmdBtnMax = value;
				if (_cmdBtnMax != null)
				{
					_cmdBtnMax.Click += value2;
				}
			}
		}

		internal virtual CheckBox chkLinked
		{
			get
			{
				return _chkLinked;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = chkLinked_CheckStateChanged;
				if (_chkLinked != null)
				{
					_chkLinked.CheckStateChanged -= value2;
				}
				_chkLinked = value;
				if (_chkLinked != null)
				{
					_chkLinked.CheckStateChanged += value2;
				}
			}
		}

		internal virtual Label lblLiquid
		{
			get
			{
				return _lblLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquid = value;
			}
		}

		internal virtual Label lblGas
		{
			get
			{
				return _lblGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGas = value;
			}
		}

		internal virtual Label lblMin
		{
			get
			{
				return _lblMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMin = value;
			}
		}

		internal virtual Label lblMax
		{
			get
			{
				return _lblMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblMax = value;
			}
		}

		internal virtual NumericUpDown nudCapacityGasMax
		{
			get
			{
				return _nudCapacityGasMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = nudCapacityGasMax_ValueChanged;
				if (_nudCapacityGasMax != null)
				{
					_nudCapacityGasMax.ValueChanged -= value2;
				}
				_nudCapacityGasMax = value;
				if (_nudCapacityGasMax != null)
				{
					_nudCapacityGasMax.ValueChanged += value2;
				}
			}
		}

		internal virtual NumericUpDown nudCapacityLiquidMax
		{
			get
			{
				return _nudCapacityLiquidMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = nudCapacityLiquidMax_ValueChanged;
				if (_nudCapacityLiquidMax != null)
				{
					_nudCapacityLiquidMax.ValueChanged -= value2;
				}
				_nudCapacityLiquidMax = value;
				if (_nudCapacityLiquidMax != null)
				{
					_nudCapacityLiquidMax.ValueChanged += value2;
				}
			}
		}

		internal virtual NumericUpDown nudCapacityGasMin
		{
			get
			{
				return _nudCapacityGasMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = nudCapacityGasMin_ValueChanged;
				if (_nudCapacityGasMin != null)
				{
					_nudCapacityGasMin.ValueChanged -= value2;
				}
				_nudCapacityGasMin = value;
				if (_nudCapacityGasMin != null)
				{
					_nudCapacityGasMin.ValueChanged += value2;
				}
			}
		}

		internal virtual NumericUpDown nudCapacityLiquidMin
		{
			get
			{
				return _nudCapacityLiquidMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = nudCapacityLiquidMin_ValueChanged;
				if (_nudCapacityLiquidMin != null)
				{
					_nudCapacityLiquidMin.ValueChanged -= value2;
				}
				_nudCapacityLiquidMin = value;
				if (_nudCapacityLiquidMin != null)
				{
					_nudCapacityLiquidMin.ValueChanged += value2;
				}
			}
		}

		public CFlowMultiplier FlowMultiplier
		{
			get
			{
				return mFlowMultiplier;
			}
			set
			{
				mIsInitializing = true;
				mFlowMultiplier = value;
				InitialiseSpinControls();
				CheckLinked();
				mIsInitializing = false;
			}
		}

		private bool IsLinked => chkLinked.CheckState != CheckState.Unchecked;

		private double GasMaxInPercent => mFlowMultiplier.GasMaxInPercent;

		public double GasMaxAsFactor => mFlowMultiplier.GasMax;

		private double GasMinInPercent => mFlowMultiplier.GasMinInPercent;

		public double GasMinAsFactor => mFlowMultiplier.GasMin;

		private double LiquidMaxInPercent => mFlowMultiplier.LiquidMaxInPercent;

		public double LiquidMaxAsFactor => mFlowMultiplier.LiquidMax;

		private double LiquidMinInPercent => mFlowMultiplier.LiquidMinInPercent;

		public double LiquidMinAsFactor => mFlowMultiplier.LiquidMin;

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

		public event MaxButtonClickEventHandler MaxButtonClick
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				MaxButtonClickEvent = (MaxButtonClickEventHandler)Delegate.Combine(MaxButtonClickEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				MaxButtonClickEvent = (MaxButtonClickEventHandler)Delegate.Remove(MaxButtonClickEvent, value);
			}
		}

		public event MinButtonClickEventHandler MinButtonClick
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				MinButtonClickEvent = (MinButtonClickEventHandler)Delegate.Combine(MinButtonClickEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				MinButtonClickEvent = (MinButtonClickEventHandler)Delegate.Remove(MinButtonClickEvent, value);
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
			this.cmdBtnMin = new System.Windows.Forms.Button();
			this.cmdBtnMax = new System.Windows.Forms.Button();
			this.chkLinked = new System.Windows.Forms.CheckBox();
			this.lblLiquid = new System.Windows.Forms.Label();
			this.lblGas = new System.Windows.Forms.Label();
			this.lblMin = new System.Windows.Forms.Label();
			this.lblMax = new System.Windows.Forms.Label();
			this.nudCapacityGasMax = new System.Windows.Forms.NumericUpDown();
			this.nudCapacityLiquidMax = new System.Windows.Forms.NumericUpDown();
			this.nudCapacityGasMin = new System.Windows.Forms.NumericUpDown();
			this.nudCapacityLiquidMin = new System.Windows.Forms.NumericUpDown();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityGasMax).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityLiquidMax).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityGasMin).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityLiquidMin).BeginInit();
			this.SuspendLayout();
			this.cmdBtnMin.BackColor = System.Drawing.SystemColors.Control;
			this.cmdBtnMin.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdBtnMin.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdBtnMin.Location = new System.Drawing.Point(152, 43));
			this.cmdBtnMin.Name = "cmdBtnMin";
			this.cmdBtnMin.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdBtnMin.Size = new System.Drawing.Size(33, 22));
			this.cmdBtnMin.TabIndex = 14;
			this.cmdBtnMin.Text = ">>";
			this.ToolTip1.SetToolTip(this.cmdBtnMin, "Take over Min Case as Design Case");
			this.cmdBtnMin.UseVisualStyleBackColor = false;
			this.cmdBtnMin.Visible = false;
			this.cmdBtnMax.BackColor = System.Drawing.SystemColors.Control;
			this.cmdBtnMax.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdBtnMax.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdBtnMax.Location = new System.Drawing.Point(152, 22));
			this.cmdBtnMax.Name = "cmdBtnMax";
			this.cmdBtnMax.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdBtnMax.Size = new System.Drawing.Size(33, 22));
			this.cmdBtnMax.TabIndex = 13;
			this.cmdBtnMax.Text = ">>";
			this.ToolTip1.SetToolTip(this.cmdBtnMax, "Take over Max Case as Design Case");
			this.cmdBtnMax.UseVisualStyleBackColor = false;
			this.cmdBtnMax.Visible = false;
			this.chkLinked.AutoSize = true;
			this.chkLinked.BackColor = System.Drawing.SystemColors.Control;
			this.chkLinked.Checked = true;
			this.chkLinked.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkLinked.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkLinked.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkLinked.Location = new System.Drawing.Point(65, 68));
			this.chkLinked.Name = "chkLinked";
			this.chkLinked.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkLinked.Size = new System.Drawing.Size(54, 17));
			this.chkLinked.TabIndex = 4;
			this.chkLinked.Text = "linked";
			this.chkLinked.UseVisualStyleBackColor = false;
			this.lblLiquid.AutoSize = true;
			this.lblLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquid.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblLiquid.Location = new System.Drawing.Point(96, 3));
			this.lblLiquid.Name = "lblLiquid";
			this.lblLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquid.Size = new System.Drawing.Size(52, 13));
			this.lblLiquid.TabIndex = 11;
			this.lblLiquid.Text = "Liquid [%]";
			this.lblGas.AutoSize = true;
			this.lblGas.BackColor = System.Drawing.SystemColors.Control;
			this.lblGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGas.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblGas.Location = new System.Drawing.Point(27, 3));
			this.lblGas.Name = "lblGas";
			this.lblGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGas.Size = new System.Drawing.Size(43, 13));
			this.lblGas.TabIndex = 12;
			this.lblGas.Text = "Gas [%]";
			this.lblMin.BackColor = System.Drawing.SystemColors.Control;
			this.lblMin.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMin.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMin.Location = new System.Drawing.Point(0, 45));
			this.lblMin.Name = "lblMin";
			this.lblMin.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMin.Size = new System.Drawing.Size(30, 19));
			this.lblMin.TabIndex = 9;
			this.lblMin.Text = "Min";
			this.lblMax.BackColor = System.Drawing.SystemColors.Control;
			this.lblMax.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblMax.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblMax.Location = new System.Drawing.Point(0, 24));
			this.lblMax.Name = "lblMax";
			this.lblMax.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblMax.Size = new System.Drawing.Size(30, 19));
			this.lblMax.TabIndex = 10;
			this.lblMax.Text = "Max";
			point2 = (this.nudCapacityGasMax.Location = new System.Drawing.Point(42, 23));
			decimal num2 = (this.nudCapacityGasMax.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
			this.nudCapacityGasMax.Name = "nudCapacityGasMax";
			size2 = (this.nudCapacityGasMax.Size = new System.Drawing.Size(48, 20));
			this.nudCapacityGasMax.TabIndex = 15;
			num2 = (this.nudCapacityGasMax.Value = new decimal(new int[4] { 100, 0, 0, 0 }));
			point2 = (this.nudCapacityLiquidMax.Location = new System.Drawing.Point(98, 23));
			num2 = (this.nudCapacityLiquidMax.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
			this.nudCapacityLiquidMax.Name = "nudCapacityLiquidMax";
			size2 = (this.nudCapacityLiquidMax.Size = new System.Drawing.Size(48, 20));
			this.nudCapacityLiquidMax.TabIndex = 16;
			num2 = (this.nudCapacityLiquidMax.Value = new decimal(new int[4] { 100, 0, 0, 0 }));
			point2 = (this.nudCapacityGasMin.Location = new System.Drawing.Point(42, 44));
			num2 = (this.nudCapacityGasMin.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
			this.nudCapacityGasMin.Name = "nudCapacityGasMin";
			size2 = (this.nudCapacityGasMin.Size = new System.Drawing.Size(48, 20));
			this.nudCapacityGasMin.TabIndex = 17;
			num2 = (this.nudCapacityGasMin.Value = new decimal(new int[4] { 100, 0, 0, 0 }));
			point2 = (this.nudCapacityLiquidMin.Location = new System.Drawing.Point(98, 44));
			num2 = (this.nudCapacityLiquidMin.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
			this.nudCapacityLiquidMin.Name = "nudCapacityLiquidMin";
			size2 = (this.nudCapacityLiquidMin.Size = new System.Drawing.Size(48, 20));
			this.nudCapacityLiquidMin.TabIndex = 18;
			num2 = (this.nudCapacityLiquidMin.Value = new decimal(new int[4] { 100, 0, 0, 0 }));
			this.Controls.Add(this.nudCapacityLiquidMin);
			this.Controls.Add(this.nudCapacityGasMin);
			this.Controls.Add(this.nudCapacityLiquidMax);
			this.Controls.Add(this.nudCapacityGasMax);
			this.Controls.Add(this.cmdBtnMin);
			this.Controls.Add(this.cmdBtnMax);
			this.Controls.Add(this.chkLinked);
			this.Controls.Add(this.lblLiquid);
			this.Controls.Add(this.lblGas);
			this.Controls.Add(this.lblMin);
			this.Controls.Add(this.lblMax);
			this.Name = "ctlMultiplierLblAbove";
			size2 = (this.Size = new System.Drawing.Size(206, 88));
			((System.ComponentModel.ISupportInitialize)this.nudCapacityGasMax).EndInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityLiquidMax).EndInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityGasMin).EndInit();
			((System.ComponentModel.ISupportInitialize)this.nudCapacityLiquidMin).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public ctlMultiplierLblAbove()
		{
			base.Disposed += ctlMultiplierLblAbove_Disposed;
			mIsInitializing = true;
			InitializeComponent();
			if (mFlowMultiplier == null)
			{
				mFlowMultiplier = new CFlowMultiplier();
			}
			CheckLinked();
			mIsInitializing = false;
		}

		public void ShowCommands(bool aBoolean)
		{
			cmdBtnMax.Visible = aBoolean;
			cmdBtnMin.Visible = aBoolean;
		}

		private void cmdBtnMax_Click(object eventSender, EventArgs eventArgs)
		{
			MaxButtonClickEvent?.Invoke(this, null);
		}

		private void cmdBtnMin_Click(object eventSender, EventArgs eventArgs)
		{
			MinButtonClickEvent?.Invoke(this, null);
		}

		private void CheckLinked()
		{
			if ((mFlowMultiplier.GasMax == mFlowMultiplier.LiquidMax) & (mFlowMultiplier.GasMin == mFlowMultiplier.LiquidMin))
			{
				chkLinked.CheckState = CheckState.Checked;
			}
			else
			{
				chkLinked.CheckState = CheckState.Unchecked;
			}
			EnableLiquidMultiplier(IsLinked);
		}

		private void chkLinked_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				EnableLiquidMultiplier(IsLinked);
				if (IsLinked)
				{
					SyncronizeLiquidValues();
				}
			}
		}

		private void InitialiseSpinControls()
		{
			if (mFlowMultiplier != null)
			{
				nudCapacityGasMax.Value = new decimal(mFlowMultiplier.GasMaxInPercent);
				nudCapacityGasMin.Value = new decimal(mFlowMultiplier.GasMinInPercent);
				nudCapacityLiquidMax.Value = new decimal(mFlowMultiplier.LiquidMaxInPercent);
				nudCapacityLiquidMin.Value = new decimal(mFlowMultiplier.LiquidMinInPercent);
			}
		}

		private void EnableLiquidMultiplier(bool bIsLinkedMode)
		{
			nudCapacityLiquidMax.Enabled = !bIsLinkedMode;
			nudCapacityLiquidMin.Enabled = !bIsLinkedMode;
			nudCapacityLiquidMax.ReadOnly = bIsLinkedMode;
			nudCapacityLiquidMin.ReadOnly = bIsLinkedMode;
			nudCapacityLiquidMax.TabStop = !bIsLinkedMode;
			nudCapacityLiquidMin.TabStop = !bIsLinkedMode;
			if (bIsLinkedMode)
			{
				nudCapacityLiquidMax.BackColor = SystemColors.GrayText;
				nudCapacityLiquidMin.BackColor = SystemColors.GrayText;
			}
			else
			{
				nudCapacityLiquidMax.BackColor = SystemColors.Window;
				nudCapacityLiquidMin.BackColor = SystemColors.Window;
			}
		}

		private void SyncronizeLiquidValues()
		{
			nudCapacityLiquidMax.Value = nudCapacityGasMax.Value;
			nudCapacityLiquidMin.Value = nudCapacityGasMin.Value;
			SyncronizeFlowMultiplier();
		}

		private void SyncronizeFlowMultiplier()
		{
			if (!mIsInitializing)
			{
				CFlowMultiplier cFlowMultiplier = mFlowMultiplier;
				cFlowMultiplier.GasMax = Convert.ToDouble(decimal.Divide(nudCapacityGasMax.Value, new decimal(100L)));
				cFlowMultiplier.GasMin = Convert.ToDouble(decimal.Divide(nudCapacityGasMin.Value, new decimal(100L)));
				cFlowMultiplier.LiquidMax = Convert.ToDouble(decimal.Divide(nudCapacityLiquidMax.Value, new decimal(100L)));
				cFlowMultiplier.LiquidMin = Convert.ToDouble(decimal.Divide(nudCapacityLiquidMin.Value, new decimal(100L)));
				cFlowMultiplier = null;
				ChangedEvent?.Invoke(this, null);
			}
		}

		private void nudCapacityGasMax_ValueChanged(object sender, EventArgs e)
		{
			if (IsLinked)
			{
				SyncronizeLiquidValues();
			}
			SyncronizeFlowMultiplier();
		}

		private void nudCapacityGasMin_ValueChanged(object sender, EventArgs e)
		{
			if (IsLinked)
			{
				SyncronizeLiquidValues();
			}
			SyncronizeFlowMultiplier();
		}

		private void nudCapacityLiquidMax_ValueChanged(object sender, EventArgs e)
		{
			SyncronizeFlowMultiplier();
		}

		private void nudCapacityLiquidMin_ValueChanged(object sender, EventArgs e)
		{
			SyncronizeFlowMultiplier();
		}

		private void DoDisposing()
		{
			mFlowMultiplier = null;
		}

		private void ctlMultiplierLblAbove_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
