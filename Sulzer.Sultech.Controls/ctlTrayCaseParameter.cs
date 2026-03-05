using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlTrayCaseParameter : UserControl
	{
		public delegate void PartClickedEventHandler(object Sender, EventArgs e);

		public delegate void CalculationRequiredEventHandler(object Sender, EventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtFlowMultiplierLiquid")]
		private TextBox _txtFlowMultiplierLiquid;

		[AccessedThroughProperty("txtFlowMultiplierGas")]
		private TextBox _txtFlowMultiplierGas;

		[AccessedThroughProperty("lblDescription")]
		private Label _lblDescription;

		[AccessedThroughProperty("lblGasFlow")]
		private Label _lblGasFlow;

		[AccessedThroughProperty("lblLiquidFlow")]
		private Label _lblLiquidFlow;

		private CTrayCase mTrayCase;

		private CStringGuiValue mDescriptionGui;

		private CIntegerGuiValue mFlowmultiplierGasGui;

		private CIntegerGuiValue mFlowMultiplierLiquidGui;

		private CGUIValue mGasFlowGui;

		private CGUIValue mLiquidFlowGui;

		[AccessedThroughProperty("mGasFlow")]
		private CValue _mGasFlow;

		[AccessedThroughProperty("mLiquidFlow")]
		private CValue _mLiquidFlow;

		private IErrorHandlerStrategy mErrorHandler;

		private PartClickedEventHandler PartClickedEvent;

		private CalculationRequiredEventHandler CalculationRequiredEvent;

		internal virtual TextBox txtFlowMultiplierLiquid
		{
			get
			{
				return _txtFlowMultiplierLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtFlowMultiplierLiquid_Enter;
				if (_txtFlowMultiplierLiquid != null)
				{
					_txtFlowMultiplierLiquid.Enter -= value2;
				}
				_txtFlowMultiplierLiquid = value;
				if (_txtFlowMultiplierLiquid != null)
				{
					_txtFlowMultiplierLiquid.Enter += value2;
				}
			}
		}

		internal virtual TextBox txtFlowMultiplierGas
		{
			get
			{
				return _txtFlowMultiplierGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtFlowMultiplierGas_Enter;
				if (_txtFlowMultiplierGas != null)
				{
					_txtFlowMultiplierGas.Enter -= value2;
				}
				_txtFlowMultiplierGas = value;
				if (_txtFlowMultiplierGas != null)
				{
					_txtFlowMultiplierGas.Enter += value2;
				}
			}
		}

		internal virtual Label lblDescription
		{
			get
			{
				return _lblDescription;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = lblDescription_DoubleClick;
				EventHandler value3 = lblDescription_Click;
				if (_lblDescription != null)
				{
					_lblDescription.DoubleClick -= value2;
					_lblDescription.Click -= value3;
				}
				_lblDescription = value;
				if (_lblDescription != null)
				{
					_lblDescription.DoubleClick += value2;
					_lblDescription.Click += value3;
				}
			}
		}

		internal virtual Label lblGasFlow
		{
			get
			{
				return _lblGasFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = lblGasFlow_Click;
				if (_lblGasFlow != null)
				{
					_lblGasFlow.Click -= value2;
				}
				_lblGasFlow = value;
				if (_lblGasFlow != null)
				{
					_lblGasFlow.Click += value2;
				}
			}
		}

		internal virtual Label lblLiquidFlow
		{
			get
			{
				return _lblLiquidFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = lblLiquidFlow_Click;
				if (_lblLiquidFlow != null)
				{
					_lblLiquidFlow.Click -= value2;
				}
				_lblLiquidFlow = value;
				if (_lblLiquidFlow != null)
				{
					_lblLiquidFlow.Click += value2;
				}
			}
		}

		private virtual CValue mGasFlow
		{
			get
			{
				return _mGasFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = delegate
				{
					Flow_Changed();
				};
				if (_mGasFlow != null)
				{
					_mGasFlow.Changed -= obj;
				}
				_mGasFlow = value;
				if (_mGasFlow != null)
				{
					_mGasFlow.Changed += obj;
				}
			}
		}

		private virtual CValue mLiquidFlow
		{
			get
			{
				return _mLiquidFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				IUnifiedValue.ChangedEventHandler obj = delegate
				{
					Flow_Changed();
				};
				if (_mLiquidFlow != null)
				{
					_mLiquidFlow.Changed -= obj;
				}
				_mLiquidFlow = value;
				if (_mLiquidFlow != null)
				{
					_mLiquidFlow.Changed += obj;
				}
			}
		}

		public event PartClickedEventHandler PartClicked
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				PartClickedEvent = (PartClickedEventHandler)Delegate.Combine(PartClickedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				PartClickedEvent = (PartClickedEventHandler)Delegate.Remove(PartClickedEvent, value);
			}
		}

		public event CalculationRequiredEventHandler CalculationRequired
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				CalculationRequiredEvent = (CalculationRequiredEventHandler)Delegate.Combine(CalculationRequiredEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				CalculationRequiredEvent = (CalculationRequiredEventHandler)Delegate.Remove(CalculationRequiredEvent, value);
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
			this.lblDescription = new System.Windows.Forms.Label();
			this.txtFlowMultiplierLiquid = new System.Windows.Forms.TextBox();
			this.txtFlowMultiplierGas = new System.Windows.Forms.TextBox();
			this.lblGasFlow = new System.Windows.Forms.Label();
			this.lblLiquidFlow = new System.Windows.Forms.Label();
			this.SuspendLayout();
			this.lblDescription.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDescription.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDescription.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.lblDescription.Location = new System.Drawing.Point(0, 0));
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.lblDescription.Size = new System.Drawing.Size(60, 19));
			this.lblDescription.TabIndex = 4;
			this.ToolTip1.SetToolTip(this.lblDescription, "Doubleclick to take over case to flow data as 100/100 Case");
			this.txtFlowMultiplierLiquid.AcceptsReturn = true;
			this.txtFlowMultiplierLiquid.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowMultiplierLiquid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFlowMultiplierLiquid.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowMultiplierLiquid.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowMultiplierLiquid.Location = new System.Drawing.Point(0, 37));
			this.txtFlowMultiplierLiquid.MaxLength = 0;
			this.txtFlowMultiplierLiquid.Name = "txtFlowMultiplierLiquid";
			this.txtFlowMultiplierLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowMultiplierLiquid.Size = new System.Drawing.Size(60, 20));
			this.txtFlowMultiplierLiquid.TabIndex = 1;
			this.txtFlowMultiplierGas.AcceptsReturn = true;
			this.txtFlowMultiplierGas.BackColor = System.Drawing.SystemColors.Window;
			this.txtFlowMultiplierGas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFlowMultiplierGas.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFlowMultiplierGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtFlowMultiplierGas.Location = new System.Drawing.Point(0, 18));
			this.txtFlowMultiplierGas.MaxLength = 0;
			this.txtFlowMultiplierGas.Name = "txtFlowMultiplierGas";
			this.txtFlowMultiplierGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtFlowMultiplierGas.Size = new System.Drawing.Size(60, 20));
			this.txtFlowMultiplierGas.TabIndex = 0;
			this.lblGasFlow.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblGasFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblGasFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasFlow.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasFlow.Location = new System.Drawing.Point(0, 56));
			this.lblGasFlow.Name = "lblGasFlow";
			this.lblGasFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasFlow.Size = new System.Drawing.Size(60, 20));
			this.lblGasFlow.TabIndex = 3;
			this.lblLiquidFlow.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.lblLiquidFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblLiquidFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFlow.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFlow.Location = new System.Drawing.Point(0, 75));
			this.lblLiquidFlow.Name = "lblLiquidFlow";
			this.lblLiquidFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFlow.Size = new System.Drawing.Size(60, 20));
			this.lblLiquidFlow.TabIndex = 2;
			this.Controls.Add(this.txtFlowMultiplierLiquid);
			this.Controls.Add(this.txtFlowMultiplierGas);
			this.Controls.Add(this.lblDescription);
			this.Controls.Add(this.lblGasFlow);
			this.Controls.Add(this.lblLiquidFlow);
			this.Name = "ctlTrayCaseParameter";
			size2 = (this.Size = new System.Drawing.Size(61, 95));
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public ctlTrayCaseParameter()
		{
			base.Disposed += ctlTrayCaseParameter_Disposed;
			InitializeComponent();
		}

		public void Init(CTrayCase aTrayCase, IErrorHandlerStrategy aErrorHandler)
		{
			if (!aTrayCase.Equals(mTrayCase))
			{
				mTrayCase = aTrayCase;
				ClassExtensions.DisposeIfNotNothing(mErrorHandler);
				mErrorHandler = aErrorHandler;
				Visible = true;
				InitComponent();
			}
		}

		public void SetBgColor(Color aColor)
		{
			lblDescription.BackColor = aColor;
			lblGasFlow.BackColor = aColor;
			lblLiquidFlow.BackColor = aColor;
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mDescriptionGui = new CStringGuiValue();
			mFlowmultiplierGasGui = new CIntegerGuiValue();
			mFlowMultiplierLiquidGui = new CIntegerGuiValue();
			mGasFlowGui = new CGUIValue();
			mLiquidFlowGui = new CGUIValue();
			mDescriptionGui.Init(mTrayCase.fluidElement.Description, mErrorHandler).ConnectLabel(lblDescription);
			mFlowmultiplierGasGui.Init(mTrayCase.FlowMultiplierGas, mErrorHandler).ConnectTextBox(txtFlowMultiplierGas);
			mFlowMultiplierLiquidGui.Init(mTrayCase.FlowMultiplierLiquid, mErrorHandler).ConnectTextBox(txtFlowMultiplierLiquid);
			mGasFlowGui.Init(mTrayCase.gasFlow, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblGasFlow);
			mLiquidFlowGui.Init(mTrayCase.liquidFlow, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(lblLiquidFlow);
			mGasFlow = mTrayCase.gasFlow;
			mLiquidFlow = mTrayCase.liquidFlow;
		}

		private void lblDescription_Click(object eventSender, EventArgs eventArgs)
		{
			PartClickedEvent?.Invoke(this, null);
		}

		private void lblDescription_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			CTrayCase cTrayCase = mTrayCase;
			cTrayCase.fluidElement.FlowG.US = cTrayCase.fluidElement.FlowG.US * (double)cTrayCase.FlowMultiplierGas.get_RawValue(aForceThrough: false) / 100.0;
			cTrayCase.fluidElement.FlowL.US = cTrayCase.fluidElement.FlowL.US * (double)cTrayCase.FlowMultiplierLiquid.get_RawValue(aForceThrough: false) / 100.0;
			cTrayCase.FlowMultiplierGas.set_RawValue(aForceThrough: false, (short)100);
			cTrayCase.FlowMultiplierLiquid.set_RawValue(aForceThrough: false, (short)100);
			cTrayCase = null;
		}

		private void lblGasFlow_Click(object eventSender, EventArgs eventArgs)
		{
			PartClickedEvent?.Invoke(this, null);
		}

		private void lblLiquidFlow_Click(object eventSender, EventArgs eventArgs)
		{
			PartClickedEvent?.Invoke(this, null);
		}

		private void Flow_Changed()
		{
			DoCalculation();
		}

		private void txtFlowMultiplierGas_Enter(object eventSender, EventArgs eventArgs)
		{
			PartClickedEvent?.Invoke(this, null);
		}

		private void txtFlowMultiplierLiquid_Enter(object eventSender, EventArgs eventArgs)
		{
			PartClickedEvent?.Invoke(this, null);
		}

		private void DoDisposing()
		{
			DisposeGuiValues();
			mTrayCase = null;
			mGasFlow = null;
			mLiquidFlow = null;
			mErrorHandler = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mDescriptionGui);
			mDescriptionGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowmultiplierGasGui);
			mFlowmultiplierGasGui = null;
			ClassExtensions.DisposeIfNotNothing(mFlowMultiplierLiquidGui);
			mFlowMultiplierLiquidGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasFlowGui);
			mGasFlowGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFlowGui);
			mLiquidFlowGui = null;
		}

		private void DoCalculation()
		{
			CalculationRequiredEvent?.Invoke(this, EventArgs.Empty);
		}

		private void ctlTrayCaseParameter_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
